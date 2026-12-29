# Copyright (c) .NET Foundation and Contributors
# See LICENSE file in the project root for full license information.

"Updating dependency at nf-Visual-Studio-extension" | Write-Host

# compute authorization header in format "AUTHORIZATION: basic 'encoded token'"
# 'encoded token' is the Base64 of the string "nfbot:personal-token"
$auth = "basic $([System.Convert]::ToBase64String([System.Text.Encoding]::UTF8.GetBytes("nfbot:$env:GITHUB_TOKEN")))"

# init/reset these
$newBranchName = "develop-nfbot/update-dependencies/" + [guid]::NewGuid().ToString()
$packageName = "nanoframework.corelibrary"

# get the target version: provided by the pipeline, otherwise from the tag name
$packageTargetVersion = $env:PACKAGE_TARGET_VERSION

# anything else than a version number (empty, unexpanded macro or branch ref) counts as not provided
if ($packageTargetVersion -notmatch '^\d+\.\d+\.\d+(-[0-9A-Za-z\.-]+)?$') {
    if ($env:Build_SourceBranch -notlike "refs/tags/v*") {
        throw "No package version provided and '$env:Build_SourceBranch' is not a version tag."
    }

    $packageTargetVersion = $env:Build_SourceBranch -replace "^refs/tags/v", ""
}

# preview versions go to develop, stable ones to main
$isPreview = $packageTargetVersion.Contains("-")
$repoBranch = if ($isPreview) { "develop" } else { "main" }

# check if nuget package is already available from nuget.org
$nugetApiUrl = "https://api.nuget.org/v3-flatcontainer/$packageName/index.json"

function Test-NugetVersionAvailable {
    param (
        [string] $Url,
        [string] $Version
    )

    try {
        # -contains is case-insensitive
        return @((Invoke-RestMethod -Uri $Url -Method Get).versions) -contains $Version
    }
    catch {
        Write-Warning "Error querying NuGet API: $_"
        return $false
    }
}

function Test-BuildCanceled {
    if ([string]::IsNullOrEmpty($env:SYSTEM_ACCESSTOKEN)) {
        return $false
    }

    try {
        $buildUrl = "$($env:SYSTEM_COLLECTIONURI.TrimEnd('/'))/$($env:SYSTEM_TEAMPROJECTID)/_apis/build/builds/$($env:BUILD_BUILDID)?api-version=7.1"
        $build = Invoke-RestMethod -Uri $buildUrl -Method Get -Headers @{ Authorization = "Bearer $env:SYSTEM_ACCESSTOKEN" }

        return ($build.status -eq "cancelling") -or ($build.result -eq "canceled")
    }
    catch {
        Write-Warning "Error checking build status: $_"
        return $false
    }
}

while (-not (Test-NugetVersionAvailable -Url $nugetApiUrl -Version $packageTargetVersion)) {
    Write-Host "Version $packageTargetVersion still not available from nuget.org feed. Waiting 5 minutes..."
    Start-Sleep -Seconds 300

    if (Test-BuildCanceled) {
        Write-Host "Build was canceled. Exiting wait loop."
        exit 0
    }
}

Write-Host "Version $packageTargetVersion available from nuget.org feed. Proceeding with update."

# working directory is agent temp directory
Set-Location "$env:Agent_TempDirectory" | Out-Null

git clone --depth 1 --branch $repoBranch https://github.com/nanoframework/nf-Visual-Studio-extension repo
if ($LASTEXITCODE -ne 0) {
    throw "Failed to clone branch '$repoBranch' of nf-Visual-Studio-extension."
}

Set-Location repo | Out-Null
git config --global gc.auto 0
git config --global user.name nfbot
git config --global user.email nanoframework@outlook.com
git config --global core.autocrlf true

# the version references are replaced in place, to preserve the remaining package metadata
# (GeneratePathProperty, IncludeAssets) and because the templates aren't projects
function Update-CoreLibraryVersion {
    param (
        [string] $FilePath,
        [string] $NewVersion
    )

    $patterns = @(
        # package file name: VSIX content and assets
        '(?<=nanoFramework\.CoreLibrary\.)\d+\.\d+\.\d+(-[0-9A-Za-z\.-]+?)?(?=\.nupkg)',
        # project templates
        '(?<=id="nanoFramework\.CoreLibrary" version=")[^"]+',
        # package reference, version as attribute
        '(?<=Include="nanoFramework\.CoreLibrary" Version=")[^"]+',
        # package reference, version as element
        '(?<=Include="nanoFramework\.CoreLibrary"[^>]*(?<!/)>\s*<Version>)[^<]+'
    )

    $path = Convert-Path -LiteralPath $FilePath
    $bytes = [System.IO.File]::ReadAllBytes($path)
    $hasBom = $bytes.Length -ge 3 -and $bytes[0] -eq 0xEF -and $bytes[1] -eq 0xBB -and $bytes[2] -eq 0xBF
    $content = [System.IO.File]::ReadAllText($path)
    $found = 0

    foreach ($pattern in $patterns) {
        $found += [regex]::Matches($content, $pattern).Count
        $content = $content -replace $pattern, $NewVersion
    }

    # fail instead of opening a PR with stale references
    if ($found -eq 0) {
        throw "No nanoFramework.CoreLibrary reference found in '$FilePath'."
    }

    [System.IO.File]::WriteAllText($path, $content, [System.Text.UTF8Encoding]::new($hasBom))
    Write-Host "$FilePath : $found reference(s)"
}

# VS2019 is no longer updated with preview versions
$vsVersions = if ($isPreview) { @("2022") } else { @("2019", "2022") }

"Updating nanoFramework.CoreLibrary to $packageTargetVersion for VS $($vsVersions -join ' & ') in $repoBranch branch..." | Write-Host -ForegroundColor Cyan

foreach ($vs in $vsVersions) {
    @(
        "VisualStudio.Extension-$vs/VisualStudio.Extension-vs$vs.csproj",
        "VisualStudio.Extension-$vs/source.extension.vsixmanifest",
        "CSharp.BlankApplication/CS.BlankApplication-vs$vs.vstemplate",
        "CSharp.ClassLibrary/CS.ClassLibrary-vs$vs.vstemplate",
        "CSharp.TestApplication/CS.TestApplication-vs$vs.vstemplate"
    ) | ForEach-Object { Update-CoreLibraryVersion -FilePath $_ -NewVersion $packageTargetVersion }
}

# check if anything was changed
$repoStatus = "$(git status --short --porcelain)"
if ($LASTEXITCODE -ne 0) {
    throw "Failed to get the status of the repository."
}

if ($repoStatus -eq "") {
    Write-Host "Nothing to update in Visual-Studio-extension"
    exit 0
}

# update the lock files
nuget restore -uselockfile
if ($LASTEXITCODE -ne 0) {
    throw "NuGet restore failed."
}

# build PR title and commit message
$prTitle = "Bumps nanoFramework.CoreLibrary to $packageTargetVersion"
$commitMessage = "Bumps nanoFramework.CoreLibrary to $packageTargetVersion.`n"

# need this line so nfbot flags the PR appropriately
$commitMessage += "`n[version update]`n`n"

# better add this warning line
$commitMessage += "### :warning: This is an automated update. Merge only after all tests pass. :warning:`n"

git checkout -b $newBranchName
git add -A > $null
git commit -m "$prTitle ***NO_CI***" -m "$commitMessage" > $null
git -c http.extraheader="AUTHORIZATION: $auth" push --set-upstream origin $newBranchName > $null
if ($LASTEXITCODE -ne 0) {
    throw "Failed to push branch '$newBranchName'."
}

# start PR against the branch that was updated
$prRequestBody = @{title = "$prTitle"; body = "$commitMessage"; head = "$newBranchName"; base = "$repoBranch" } | ConvertTo-Json
$githubApiEndpoint = "https://api.github.com/repos/nanoframework/nf-Visual-Studio-extension/pulls"
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12

$headers = @{
    "Authorization" = "$auth"
    "Accept"        = "application/vnd.github+json"
}

try {
    $result = Invoke-RestMethod -Method Post -Uri $githubApiEndpoint -Headers $headers -ContentType "application/json" -Body $prRequestBody
}
catch {
    throw "Error starting PR: $($_.Exception.Message) $($_.ErrorDetails.Message)"
}

'Started PR with dependencies update...OK' | Write-Host -ForegroundColor Green

# add labels to PR
foreach ($vs in $vsVersions) {
    gh pr edit $result.number --add-label "VS$vs"
}
