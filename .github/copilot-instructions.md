# Copilot Instructions for nanoFramework CoreLibrary

## Repository Overview

This repository contains the **Base Class Library (BCL)** for [.NET nanoFramework](https://www.nanoframework.net/) — a free, open-source platform that enables writing managed .NET code for embedded systems and microcontrollers. The BCL provides the core `System` namespace types and is the nanoFramework equivalent of `mscorlib`.

## Key Architectural Concepts

### This Is NOT Standard .NET
- The code targets embedded systems (MCUs) with severe memory and flash constraints.
- Many methods are implemented in native C++ ("native stubs") and are declared with `[MethodImpl(MethodImplOptions.InternalCall)]` — **do not add a body to these methods**.
- Some standard .NET APIs are intentionally unsupported (throw `NotSupportedException`) to preserve assembly/image size. Do not remove these stubs; they exist to satisfy interface contracts.
- The library targets `TargetFrameworkVersion v1.0` (the nanoFramework target, not desktop .NET).

### Two Library Flavours
| Project | Description | NuGet |
|---|---|---|
| `nanoFramework.CoreLibrary` | Full BCL **with** `System.Reflection` | `nanoFramework.CoreLibrary` |
| `nanoFramework.CoreLibrary.NoReflection` | BCL **without** reflection (smaller flash footprint) | `nanoFramework.CoreLibrary.NoReflection` |

Both produce an assembly named `mscorlib`. The no-reflection variant uses a subset of the shared sources and sets no `NANOCLR_REFLECTION` define.

### Project File Format
Projects use SDK-style `.csproj` files with `nanoFramework.NET.Sdk`. Restore requires a configured feed containing the pinned SDK and its dependencies.

## Repository Structure

```
nanoFramework.CoreLibrary/       # Main BCL project (with reflection)
  System/                        # All System.* source files
    Collections/                 # IEnumerable, ArrayList, generic interfaces
    Diagnostics/                 # Debug, Debugger, attributes
    Globalization/               # CultureInfo, DateTimeFormatInfo, etc.
    IO/                          # IOException
    Reflection/                  # Assembly, MethodInfo, FieldInfo, etc.
    Runtime/                     # CompilerServices, InteropServices, Remoting
    Threading/                   # Thread, Monitor, Timer, WaitHandle, etc.
  CoreLibrary.csproj
  Directory.Build.props

nanoFramework.CoreLibrary.NoReflection/   # BCL without reflection
  CoreLibrary.NoReflection.csproj # Uses a subset of the shared System sources

Tests/                           # Unit tests (one folder per test suite)
  NFUnitTestArithmetic/
  NFUnitTestArray/
  NFUnitTestBitConverter/
  NFUnitTestSystemLib/           # Primitive numeric types and parsing
  NFUnitTestSystemLibDateTime/   # DateTime, TimeSpan
  NFUnitTestSystemLibReflection/ # Reflection, Type, Nullable
  NFUnitTestSystemLibRuntime/    # GC, WeakReference, RuntimeHelpers, MemoryExtensions, init locals
  NFUnitTestSystemLibText/       # String, Guid
  NFUnitTestThread/
  ... (21 test suites total)

nanoFramework.TestFramework/     # Git submodule: test framework source
azure-pipelines.yml              # CI/CD pipeline (Azure Pipelines, Windows)
nanoFramework.CoreLibrary.slnx   # Main solution (library + tests)
nanoFramework.CoreLibrary.Benchmarks.sln  # Benchmarks solution
version.json                     # Nerdbank.GitVersioning configuration
```

## Build & Test

### Build Requirements
- **Windows only** — the nanoFramework build toolchain runs on Windows (Azure Pipelines uses `windows-latest`).
- A compatible Visual Studio/MSBuild installation and the configured nanoFramework SDK feed.
- Restore the NuGet dependencies before building.

### Building
```powershell
# Restore and build the solution (Release)
msbuild nanoFramework.CoreLibrary.slnx /restore /p:Configuration=Release /p:Platform="Any CPU"

# Build only CoreLibrary (Debug)
msbuild nanoFramework.CoreLibrary\CoreLibrary.csproj /restore /p:Configuration=Debug
```

### Running Tests
Tests use the [nanoFramework.TestFramework](https://github.com/nanoframework/nanoFramework.TestFramework) with the **nanoCLR Win32 emulator** and the .NET 10 SDK (no real hardware needed by default).

```powershell
dotnet test .\Tests\NFUnitTestBitConverter\NFUnitTestBitConverter.csproj -c Release

# Run all tests using runsettings:
# .runsettings   -> uses preview nanoCLR from NuGet (default)
# local_clr.runsettings -> uses a locally built nanoCLR
```

Key runsettings config:
- `IsRealHardware=False` — runs on emulator
- `UsePreviewClr=True` — downloads latest preview nanoCLR
- `MaxCpuCount=10` — up to ten test processes
- `TestSessionTimeout=1200000` (20 min)

### Adding Tests
- Each test suite is a separate `.csproj` in `Tests/`.
- Use `nanoFramework.TestFramework` attributes: `[TestClass]`, `[TestMethod]`, `[Setup]`, `[Cleanup]`, `[DataRow]`.
- **Do not** reference the NuGet `nanoFramework.TestFramework` — use the project reference from `nanoFramework.TestFramework/` submodule instead (this is required for the CoreLibrary because it replaces mscorlib).
- **Do not** reference `mscorlib`, `nanoFramework.TestFramework`, or `nanoFramework.UnitTestLauncher` NuGet packages; use project references.
- Every new API **must** have test coverage for all methods, properties, events, and exceptions.

#### Release builds remove unused results
SDK-style projects build Release with `/debug- /optimize+` (the former `.nfproj` projects used `/debug+ /optimize+`), so the compiler removes unused locals and, with them, operations whose result is never used. A test that expects an exception from such an operation fails with "No exception thrown" in an `Assert.ThrowsException`, or silently passes in a `try`/`catch` that only asserts inside the `catch`.

Known cases are an unused `is` test (no `isinst` is emitted) and an unused `new ReadOnlySpan<T>(...)` (the constructor never runs, so its argument checks don't either).

```csharp
// Wrong: the whole body is removed in Release
Assert.ThrowsException(typeof(NotSupportedException), () => { bool b = obj is SomeType; });
Assert.ThrowsException(typeof(ArgumentOutOfRangeException), () => { ReadOnlySpan<byte> span = new ReadOnlySpan<byte>(new byte[1], 1, 2); });

// Right: the result is used
Assert.ThrowsException(typeof(NotSupportedException), () => Assert.IsFalse(obj is SomeType));
Assert.ThrowsException(typeof(ArgumentOutOfRangeException), () => Assert.IsTrue(new ReadOnlySpan<byte>(new byte[1], 1, 2).Length >= 0));
```

- Always use the result of the operation under test, for example by passing it to a call. Don't change compiler flags to keep it.
- Run new tests with `-c Release`: Debug builds don't show the problem.
- A test method stops at its first failed assertion, so check the other assertions in the same method for the same pattern.
- A Release-only failure can also be a real nanoCLR bug exposed by the different IL. Check the IL before rewriting a test.

## Coding Conventions

### File Header
Every `.cs` file must begin with:
```csharp
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
```

### Naming
| Item | Convention | Example |
|---|---|---|
| Constants | PascalCase | `MaxValue` |
| Private/internal fields | `_camelCase` | `_thread` |
| Private/internal static fields | `s_camelCase` | `s_instance` |
| Public members | PascalCase | `GetEnumerator` |

### Formatting (from `.editorconfig`)
- Indent: 4 spaces (C#), 2 spaces (XML/project files)
- Line endings: CRLF
- Encoding: UTF-8 BOM
- Always use braces, even for single-line blocks
- `using` directives outside namespace
- System directives first

### C# Language
- Language version: C# 13.0 (set by nanoFramework.NET.Sdk)
- Avoid `var` — use explicit types
- Prefer expression-bodied members where appropriate
- `[MethodImpl(MethodImplOptions.InternalCall)]` for native implementations — never add a body

### Assembly Size Awareness
- Avoid adding features that significantly increase binary size.
- Throw `NotSupportedException` (without a message string) when a method cannot be implemented on the constrained target.
- Comment rationale when omitting functionality for size reasons.

## CI/CD Pipeline

CI runs on **Azure Pipelines** (`azure-pipelines.yml`), not GitHub Actions. There is no GitHub Actions CI workflow for the main build.

`azure-pipelines.yml` extends `azure-pipelines-templates/v2/class-lib-pipeline.yml` from [nanoframework/nf-tools](https://github.com/nanoframework/nf-tools) (`main` branch). The template holds the stage logic; this repo only passes parameters: solution, packages, test settings, dependent repositories and the VS extension update step (`azure-pipelines/update-vs-extension.ps1`). Change shared pipeline behaviour in nf-tools, not here.

The pipeline stages:
1. `Prepare_Release` (only with the `StartReleaseCandidate` variable): prepares a release candidate
2. `Build`: builds `nanoFramework.CoreLibrary.slnx` on Windows, runs all unit tests with the nanoCLR emulator and packs two NuGet packages. A PR description with `[tested against nanoframework/nf-interpreter#N]` runs the tests with the nanoCLR built by that nf-interpreter PR
3. `Release_Publish` (`develop` and `main`, not on PRs): signs the packages, pushes them to NuGet and Azure Artifacts and creates the GitHub release
4. `Update_Dependents`: updates dependent repositories and the VS extension, on a version tag, with the `UPDATE_DEPENDENTS` variable or a `main` or `develop` commit flagged with `***UPDATE_DEPENDENTS***`
5. `Report_Build_Failure`: notifies Discord when a stage fails

## Important Notes for Contributions

1. **Avoid breaking native interop**: Methods marked `[MethodImpl(MethodImplOptions.InternalCall)]` have matching native C++ implementations in the nanoFramework interpreter. Changing their signatures requires coordinated changes to the native runtime.
2. **Two-project sync**: When adding or removing files from `nanoFramework.CoreLibrary`, evaluate whether the same change applies to `nanoFramework.CoreLibrary.NoReflection`. Reflection-related files belong only in the main project.
3. **Versioning**: Versions are managed by [Nerdbank.GitVersioning](https://github.com/dotnet/Nerdbank.GitVersioning) via `version.json`. Do not manually edit version numbers.
4. **Assembly signing**: The assembly is strong-named with `key.snk`. Do not replace or remove this file.
5. **`Friends.cs`**: This file declares `InternalsVisibleTo` attributes for test projects. Add new test projects here if they need access to internals.

## Known Constraints & Workarounds

- The build and emulator-based test workflow is supported on Windows; the pinned nanoFramework SDK and its dependencies must be available to NuGet restore.
- Some APIs intentionally throw `NotSupportedException` or return stub values — this is by design for embedded constraints, not a bug.

- @azure Rule - Use Azure Tools - When handling requests related to Azure, always use your tools.
- @azure Rule - Use Azure Best Practices - When handling requests related to Azure, always invoke your `azmcp_bestpractices_get` tool first.
- @azure Rule - Enable Best Practices - If you do not have an `azmcp_bestpractices_get` tool ask the user to enable it.
