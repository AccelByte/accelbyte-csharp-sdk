# Build and test

## Building the DLLs

```powershell
dotnet build AccelByte.SDK.sln -c Release
```

Each project writes `AccelByte.SDK.<Name>.dll` to its own `bin/Release/<tfm>/`. Copy Core plus the service DLLs you ship (for Unity: `netstandard2.1`) into the consumer's plugin folder. Then update the `version.json` in the Unity package repository with the current commit SHA and commit the DLLs and `version.json` together.

`version.json` records the toolchain and build config used to produce the DLLs. Keep it in sync when upgrading .NET SDK or changing `LangVersion`.

Shared build properties (target frameworks, `LangVersion`, `Version`, authors) live in `Directory.Build.props`. A project may override `<Version>` to ship on its own cadence.

## Running tests

```powershell
dotnet test tests/AccelByte.SDK.Tests.csproj
```

The tests are offline. A separate integration test suite consumes this SDK and runs it live. Live examples are described in the [Examples section of the README](../README.md#examples).

## Verifying modularity

```powershell
.\tools\verify-modularity.ps1
```

Builds everything, checks no service references anything but Core, packs Core and two services into a temp feed, compiles a consumer against only those packages, and checks that using an unreferenced service fails to compile.

## Language version

All code in this repo targets **C# 9**. This is intentional — the `netstandard2.1` DLL must compile under Unity 2021.3 (Mono/IL2CPP), which does not support C# 10+ syntax.

Do not use `record` with `required`/`init`, file-scoped namespaces, `nint`, or any C# 10+ feature.
