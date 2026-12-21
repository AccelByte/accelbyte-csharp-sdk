# AccelByte C# SDK v2

Pure C# SDK for AccelByte Game Services (AGS). Zero engine dependency: runs on .NET Standard 2.1 and .NET 8.

## What this is

The SDK is modular. Core and every service are separate assemblies and NuGet packages, so you ship only what you use.

- `AccelByte.Sdk.Core`: auth, HTTP, WebSocket primitives, config, caching. No service code.
- `AccelByte.Sdk.Api.<Svc>` (26 packages): one generated service client each. Depends on Core only.
- `AccelByte.Sdk.Wrappers`: IAM OAuth2 login and managed Lobby, Chat, Dshub and Watchdog WebSocket services.
- `AccelByte.Sdk`: meta package with no code. Core, all services and Wrappers.

NuGet package ids differ from project, assembly and namespace names: the package `AccelByte.Sdk.Api.Iam` contains the assembly `AccelByte.SDK.Iam`. Ids reuse the names published by the earlier SDK line.

Services never reference each other. The module table is in [docs/architecture.md](docs/architecture.md).

## Requirements

- .NET Standard 2.1 or .NET 8
- C# 9 (enforced, see [Language version](docs/build-and-test.md#language-version))
- `Newtonsoft.Json` 13.x

## Install

Add Core plus the services you call:

```powershell
dotnet add package AccelByte.Sdk.Core
dotnet add package AccelByte.Sdk.Api.Iam
dotnet add package AccelByte.Sdk.Wrappers
```

Or `dotnet add package AccelByte.Sdk` for Core, every service and Wrappers in one reference.

## Quick start

### Create the SDK

```csharp
var sdk = new AccelByteInstance(new AccelByteConfig()
    .WithBaseURL("https://demo.accelbyte.io")
    .WithNamespace("mygame")
    .WithClientID("your-client-id")
    .WithClientSecret("your-client-secret"));
```

One `AccelByteInstance` is one identity. Use a second instance for a second user. Base URLs must be `https`; see [docs/configuration.md](docs/configuration.md).

### Log in

Log in through the IAM wrapper, `sdk.IAM().OAuth2()`. Needs `AccelByte.Sdk.Api.Iam` and `AccelByte.Sdk.Wrappers`.

```csharp
var token = await sdk.IAM().OAuth2().LoginWithEmailAsync(email, password);
```

The login returns `TokenData` and stores the token on the instance. The wrapper refreshes it in the background. Other grants and logout: [examples/IamWrapperLogin](examples/IamWrapperLogin/Program.cs).

### Call a service

Each service is an accessor on the instance, and each endpoint is one method. Calls after login send the stored token.

```csharp
using AccelByte.SDK.Services.Iam;   // request types such as UsersGetMyRequest

var me = await sdk.IAM().Users().GetMyAsync(new UsersGetMyRequest());
```

## Examples

Runnable programs against a live AGS environment, in [examples/](examples/). Setup (config file) is in [examples/README.md](examples/README.md). Build with `dotnet build examples/AccelByte.SDK.Examples.sln`, run with `dotnet run --project examples/<name>`.

- `examples/IamWrapperLogin`: wrapper logins on `sdk.IAM().OAuth2()`, the returned `TokenData`, refresh, logout.
- `examples/IamUserLifecycle`: admin creates a throw-away user, the user logs in and fetches its own account, then cleanup.
- `examples/LobbyConnect`: managed Lobby WebSocket: connect, reconnect events, state, disconnect.

## Where to read next

- [docs/configuration.md](docs/configuration.md): base URL rules and the AMS watchdog URL.
- [docs/architecture.md](docs/architecture.md): module table, namespaces, migrating from the single Core package.
- [docs/build-and-test.md](docs/build-and-test.md): building the DLLs, running tests, modularity proof, language version.
- [docs/unity.md](docs/unity.md): using the SDK in Unity.

## Build and test

```powershell
dotnet build AccelByte.SDK.sln -c Release
dotnet test tests/AccelByte.SDK.Tests.csproj
.\tools\verify-modularity.ps1
```

Build the solution, run the offline tests, and prove that Core and the services ship independently. Details in [docs/build-and-test.md](docs/build-and-test.md).

## Codegen

Service clients under `services/<svc>/` are generated from the AGS OpenAPI and WebSocket specs. Do not edit generated files by hand; the workflow is in [docs/architecture.md](docs/architecture.md).

## License

Copyright (c) 2026 AccelByte, Inc. Licensed under the MIT License. See [LICENSE.md](LICENSE.md).
