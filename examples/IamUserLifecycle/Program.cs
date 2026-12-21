// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// IamUserLifecycle walks through a full user lifecycle with the generated IAM services:
//
//  1. the admin logs in (client credentials, or admin user + password when configured)
//  2. the admin creates a throw-away test user
//  3. the user logs in with email and password
//  4. the user fetches their own account
//  5. the user logs out
//  6. the test user is deleted (always, in a finally block)
//
// Setup: copy examples/config.example.json to config.json in the working directory and fill it in
// (or set ACCELBYTE_EXAMPLE_CONFIG to the path of your config file).
// Set admin_username and admin_password to log the admin in as a user instead of a client.
// config.json holds secrets and is git-ignored: never commit it.
//
// Run from the repo root:
//
//   dotnet run --project examples/IamUserLifecycle
using System;
using System.Threading.Tasks;
using AccelByte.SDK;
using AccelByte.SDK.Examples;
using AccelByte.SDK.Services.Iam;
using IamModels = AccelByte.SDK.Services.Iam.Models;

internal static class Program
{
    private static async Task<int> Main()
    {
        // ── 0. Read config ──────────────────────────────────────────────────
        var cfg = ExampleConfig.LoadOrExit();

        // The admin and the player are two identities, so two instances.
        var adminSdk  = cfg.NewAdminSdk();
        var playerSdk = cfg.NewPlayerSdk();
        string? createdUserId = null;

        try
        {
            // ── 1. Admin login ──────────────────────────────────────────────
            //
            // The wrapper stores the token; the generated services below pick it up from the
            // instance's credential manager.
            var adminToken = await cfg.LoginAdminAsync(adminSdk);
            Console.WriteLine($"1. admin logged in ({(cfg.HasAdminUser ? "user" : "client credentials")}, expires in {adminToken.ExpiresIn} s)");

            // ── 2. Admin creates a test user ────────────────────────────────
            //
            // sdk.IAM().Admin().Users() is the generated AdminUsersService: one call per endpoint.
            var runId    = Guid.NewGuid().ToString("N").Substring(0, 8);
            var email    = $"sdkexample_{runId}@example.com";
            var password = $"Pw!{Guid.NewGuid():N}";

            var created = await adminSdk.IAM().Admin().Users().CreateAsync(
                new AdminUsersCreateRequest(new IamModels.AccountCreateUserRequest
                {
                    AuthType     = IamModels.AccountCreateUserRequestAuthType.EMAILPASSWD,
                    EmailAddress = email,
                    Password     = password,
                    Username     = $"sdkexample{runId}",
                    Country      = "US",
                    DateOfBirth  = "2000-01-01",
                }));
            createdUserId = created.UserId;
            Console.WriteLine($"2. created user {createdUserId}");

            // ── 3. User login ───────────────────────────────────────────────
            var token = await playerSdk.IAM().OAuth2().LoginWithEmailAsync(email, password);
            Console.WriteLine($"3. user logged in (token user id {token.UserId})");
            if (token.UserId != createdUserId)
                throw new InvalidOperationException("token belongs to a different user than the one created");

            // ── 4. User fetches their own account ───────────────────────────
            //
            // Users().GetMyAsync needs a user token: the player instance holds one.
            var me = await playerSdk.IAM().Users().GetMyAsync(new UsersGetMyRequest());
            Console.WriteLine($"4. own account: {me.UserId} ({me.DisplayName}), email matches: {me.EmailAddress == email}");

            // ── 5. User logout ──────────────────────────────────────────────
            await playerSdk.IAM().OAuth2().LogoutAsync();
            Console.WriteLine($"5. user logged out, token held: {playerSdk.Credentials.GetCurrentToken() != null}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"failed: {ex.Message}");
            return 1;
        }
        finally
        {
            // ── 6. Cleanup: delete the test user, then log the admin out ────
            //
            // Runs even when a step above failed. A failed cleanup is reported, not thrown.
            if (createdUserId != null)
            {
                try
                {
                    await adminSdk.IAM().Admin().Users().DeleteAsync(new AdminUsersDeleteRequest(createdUserId));
                    Console.WriteLine($"6. deleted user {createdUserId}");
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"could not delete user {createdUserId}: {ex.Message}");
                }
            }
            await adminSdk.IAM().OAuth2().LogoutAsync();
        }

        Console.WriteLine("done");
        return 0;
    }
}
