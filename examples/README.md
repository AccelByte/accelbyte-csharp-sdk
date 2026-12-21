# Examples

Runnable programs against a live AGS environment. They replace the live integration test; a unified integration test lives in a separate repository.

| Example | Shows |
|---|---|
| `IamWrapperLogin` | Wrapper logins on `sdk.IAM().OAuth2()`: `LoginClientAsync`, `LoginWithEmailAsync`, `LoginWithRefreshTokenAsync`, the returned `TokenData` (user id, expiry, bans), `LogoutAsync`. |
| `IamUserLifecycle` | Admin login, create a throw-away user, user login, fetch own account, delete the user in a `finally`, logout. |
| `LobbyConnect` | Managed Lobby WebSocket: `sdk.GetLobby()`, `ConnectAsync`, reconnect events, `State` / `IsConnected`, `DisconnectAsync`. |
| `Common` | Shared `ExampleConfig` (config loading) and `TestUser` helper. |

## Setup

Copy `config.example.json` to `config.json` (in the directory you run from) and fill it in. Or set `ACCELBYTE_EXAMPLE_CONFIG` to the path of your config file.

`config.json` holds secrets and is git-ignored. Never commit it.

Required: `base_url`, `namespace`, `client_id`, `admin_client_id`, `admin_client_secret`. Optional: `client_secret` (only if `client_id` is confidential), `admin_username` + `admin_password` (admin logs in as a user instead of client credentials).

## Run

From the repo root:

```powershell
dotnet build examples/AccelByte.SDK.Examples.sln
dotnet run --project examples/IamWrapperLogin
dotnet run --project examples/IamUserLifecycle
dotnet run --project examples/LobbyConnect
```

A missing or incomplete config prints what is wrong and exits with code 1. The examples have their own solution and are not part of `AccelByte.SDK.sln` or the NuGet packages.
