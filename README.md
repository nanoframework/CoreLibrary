[![.NET nanoFramework, supported by the .NET Foundation](https://raw.githubusercontent.com/nanoframework/.github/main/nf-readme-header.png)](https://nanoframework.net/?ref=readme)

# nanoFramework.CoreLibrary

The Base Class Library (`mscorlib`) for .NET nanoFramework: the core types and APIs every nanoFramework application builds on, with or without the reflection APIs.

[![Quality Gate](https://sonarcloud.io/api/project_badges/measure?project=nanoframework_lib-CoreLibrary&metric=alert_status)](https://sonarcloud.io/dashboard?id=nanoframework_lib-CoreLibrary) [![Reliability](https://sonarcloud.io/api/project_badges/measure?project=nanoframework_lib-CoreLibrary&metric=reliability_rating)](https://sonarcloud.io/dashboard?id=nanoframework_lib-CoreLibrary) [![NuGet downloads](https://img.shields.io/nuget/dt/nanoFramework.CoreLibrary?label=downloads)](https://www.nuget.org/packages/nanoFramework.CoreLibrary/) [![Discord](https://img.shields.io/discord/478725473862549535?logo=discord&logoColor=white&label=discord&color=7289DA)](https://discord.gg/gCyBu8T)

**[Documentation](https://docs.nanoframework.net/)** · [Report an issue](https://github.com/nanoframework/Home/issues/new/choose)

## Packages

| Package | What it's for | Stable (main) | Preview (develop) |
|:--|:--|:--|:--|
| [nanoFramework.CoreLibrary](https://www.nuget.org/packages/nanoFramework.CoreLibrary/) | Full BCL, includes reflection APIs | [![NuGet](https://img.shields.io/nuget/v/nanoFramework.CoreLibrary?label=)](https://www.nuget.org/packages/nanoFramework.CoreLibrary/) [![Build](https://dev.azure.com/nanoframework/CoreLibrary/_apis/build/status/nanoframework.CoreLibrary?repoName=nanoframework%2FCoreLibrary&branchName=main)](https://dev.azure.com/nanoframework/CoreLibrary/_build/latest?definitionId=24&repoName=nanoframework%2FCoreLibrary&branchName=main) | [![NuGet](https://img.shields.io/nuget/vpre/nanoFramework.CoreLibrary?label=&color=orange)](https://www.nuget.org/packages/nanoFramework.CoreLibrary/absoluteLatest) [![Build](https://dev.azure.com/nanoframework/CoreLibrary/_apis/build/status/nanoframework.CoreLibrary?repoName=nanoframework%2FCoreLibrary&branchName=develop)](https://dev.azure.com/nanoframework/CoreLibrary/_build/latest?definitionId=24&repoName=nanoframework%2FCoreLibrary&branchName=develop) |
| [nanoFramework.CoreLibrary.NoReflection](https://www.nuget.org/packages/nanoFramework.CoreLibrary.NoReflection/) | Smaller footprint, omits reflection APIs | [![NuGet](https://img.shields.io/nuget/v/nanoFramework.CoreLibrary.NoReflection?label=)](https://www.nuget.org/packages/nanoFramework.CoreLibrary.NoReflection/) [![Build](https://dev.azure.com/nanoframework/CoreLibrary/_apis/build/status/nanoframework.CoreLibrary?repoName=nanoframework%2FCoreLibrary&branchName=main)](https://dev.azure.com/nanoframework/CoreLibrary/_build/latest?definitionId=24&repoName=nanoframework%2FCoreLibrary&branchName=main) | [![NuGet](https://img.shields.io/nuget/vpre/nanoFramework.CoreLibrary.NoReflection?label=&color=orange)](https://www.nuget.org/packages/nanoFramework.CoreLibrary.NoReflection/absoluteLatest) [![Build](https://dev.azure.com/nanoframework/CoreLibrary/_apis/build/status/nanoframework.CoreLibrary?repoName=nanoframework%2FCoreLibrary&branchName=develop)](https://dev.azure.com/nanoframework/CoreLibrary/_build/latest?definitionId=24&repoName=nanoframework%2FCoreLibrary&branchName=develop) |

## Choosing a flavour

Both packages produce an assembly named `mscorlib`. NoReflection omits the reflection APIs (such as `MethodBase` and `ParameterInfo`) to save flash, but keeps basic `System.Reflection` types like `Assembly` and `AssemblyVersionAttribute`. Each package requires firmware with a matching `mscorlib` native contract hash.

[//]: # (BEGIN nf-footer: managed centrally, do not edit in this repo)
---

## Test structure and project reference

All the projects are referenced based and to be able to run the tests in the pipeline, in command line and in Visual Studio, it does require a specific structure:

- The `nanoFramework.TestAdapter` project must be present and untouched. It does contains the core elements needed to have the nanoCLR Win32 application present.
- You need to have a `nano.runsettings` file in each sub directory you want to run the tests on from Visual Studio
- If you want to run the tests in command line you have to use the `Developer Command Prompt for VS 2019` then you can use from the home cloned lib-CoreLibrary directory a command line like this one:

```cmd
vstest.console.exe .\Tests\NFUnitTestBitConverter\bin\Release\netnano1.0\NFUnitTest.dll  /Settings:.\.runsettings /TestAdapterPath:.\nanoFramework.TestFramework\source\TestAdapter\bin\Debug\net48 /Diag:.\log.txt /Logger:trx
```

*Notes*:

- You have to build the TestAdapter from the source in this case. You can use the path to the NuGet as well, this will have the same effect.
- you have full diagnostic enabled in this case.

## Feedback and support

Ask questions and share what you're building on [Discord](https://discord.gg/gCyBu8T). Report bugs and request features in the [issue tracker](https://github.com/nanoframework/Home/issues/new/choose). For commercial support, talk to one of our [engineering partners](https://nanoframework.net/partner-program/?ref=readme).

## Contributing

Contributions are welcome, including first-timers. Start with the [contributing guide](https://docs.nanoframework.net/content/contributing/index.html). Everyone who has contributed is listed in [CONTRIBUTORS](https://github.com/nanoframework/Home/blob/main/CONTRIBUTORS.md).

## Support the project

.NET nanoFramework is maintained by a small team and its community. If it helps you or your company, please consider [sponsoring the project](https://nanoframework.net/support-nanoframework/?ref=readme).

## License

Licensed under the [MIT license](https://github.com/nanoframework/CoreLibrary/blob/main/LICENSE.md).

## .NET Foundation and Code of Conduct

This project is supported by the [.NET Foundation](https://dotnetfoundation.org) and follows its [Code of Conduct](https://dotnetfoundation.org/code-of-conduct), based on the Contributor Covenant.

[//]: # (END nf-footer)
