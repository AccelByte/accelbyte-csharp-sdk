# Architecture

The SDK is modular. Core and every service are separate assemblies and NuGet packages, so you ship only what you use.

| Package | Path | What it is |
|---|---|---|
| `AccelByte.Sdk.Core` | `src/` | Auth, HTTP, WebSocket primitives, config, caching. No service code. |
| `AccelByte.Sdk.Api.<Svc>` (26) | `services/<svc>/` | One generated service client each, e.g. `AccelByte.Sdk.Api.Iam`, `AccelByte.Sdk.Api.Platform`. Depends on Core only. |
| `AccelByte.Sdk.Wrappers` | `src-wrappers/` | Convenience layer (IAM OAuth2 login, managed Lobby/Chat/Dshub/Watchdog WebSocket services). Depends on Core, `Iam`, `LoginQueue`, `Lobby`, `Chat`, `Dshub`, `Watchdog`. |
| `AccelByte.Sdk` | `src-umbrella/` | Meta package with no code: Core + all services + Wrappers. One reference for consumers that do not want to pick services. |

Namespaces did not change: `AccelByte.SDK.Services.<Svc>` lives in `AccelByte.SDK.<Svc>.dll`. Migrating from the old single `AccelByte.SDK.Core` package is one reference: use `AccelByte.SDK`, or reference Core plus the services you call.

Services never reference each other.

