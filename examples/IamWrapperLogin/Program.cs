// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// IamWrapperLogin shows the IAM login wrapper, sdk.IAM().OAuth2():
//
//  1. log in as a confidential IAM client (client credentials) with LoginClientAsync
//  2. create a throw-away user with that admin identity
//  3. log in as that user with LoginWithEmailAsync and read the returned TokenData
//  4. log in again with LoginWithRefreshTokenAsync
//  5. log the user out with LogoutAsync
//
// The wrapper validates the JWT, stores the token in the instance's credential manager,
// keeps it fresh in the background, and handles login queues. The generated
// Oauth2Service (sdk.IAM().RawOauth2()) is the plain endpoint call and stores nothing.
//
// Setup: copy examples/config.example.json to config.json in the working directory and fill it in
// (or set ACCELBYTE_EXAMPLE_CONFIG to the path of your config file).
// config.json holds secrets and is git-ignored: never commit it.
//
// Run from the repo root:
//
//   dotnet run --project examples/IamWrapperLogin
using System;
using System.Linq;
using System.Threading.Tasks;
using AccelByte.SDK;
using AccelByte.SDK.Examples;

internal static class Program
{
    private static async Task<int> Main()
    {
        // ── 0. Read config ──────────────────────────────────────────────────
        // Prints a message and exits with code 1 when the file is missing or incomplete.
        var cfg = ExampleConfig.LoadOrExit();

        // ── 1. Admin: client-credentials login ──────────────────────────────
        //
        // One AccelByteInstance = one identity. A backend service uses a confidential
        // IAM client (id + secret) and logs in with LoginClientAsync.
        var adminSdk = cfg.NewAdminSdk();
        var adminToken = await adminSdk.IAM().OAuth2().LoginClientAsync();
        Console.WriteLine($"1. admin logged in (token expires in {adminToken.ExpiresIn} seconds)");

        TestUser? user = null;
        try
        {
            // ── 2. Create a test user ───────────────────────────────────────
            user = await TestUser.CreateAsync(adminSdk);
            Console.WriteLine($"2. created user {user.UserId}");

            // ── 3. Player: email + password login ───────────────────────────
            //
            // The player gets their own instance, built with the player client (no secret needed).
            var playerSdk = cfg.NewPlayerSdk();
            var oauth     = playerSdk.IAM().OAuth2();

            // Every login method returns the TokenData it stored.
            TokenData token = await oauth.LoginWithEmailAsync(user.Email, user.Password);
            Console.WriteLine($"3. player logged in: user id {token.UserId}, namespace {token.Namespace}");
            Console.WriteLine($"   access token expires in {token.ExpiresIn} s, refresh token in {token.RefreshExpiresIn} s (issued {token.IssuedAt:u})");

            // Bans are null when the response carried no ban info, empty when the user has none.
            var bans = token.Bans ?? new System.Collections.Generic.List<TokenBan>();
            Console.WriteLine($"   active bans: {(bans.Count == 0 ? "none" : string.Join(", ", bans.Select(b => b.Ban)))}");

            // The credential manager holds the same token. This is what every service call sends.
            var current = playerSdk.Credentials.GetCurrentToken();
            Console.WriteLine($"   credential manager holds a token: {current != null}");

            // ── 4. Log in with the refresh token ────────────────────────────
            //
            // Normally not needed: the wrapper refreshes in the background. Use it to resume a
            // session from a refresh token you saved earlier. force: true skips the held-token
            // shortcut, so a fresh grant really happens.
            var refreshed = await oauth.LoginWithRefreshTokenAsync(token.RefreshToken, force: true);
            Console.WriteLine($"4. refreshed: user id {refreshed.UserId}, new token expires in {refreshed.ExpiresIn} s");

            // ── 5. Log out ──────────────────────────────────────────────────
            //
            // Revokes the token on the server, clears the local session and stops background refresh.
            await oauth.LogoutAsync();
            Console.WriteLine($"5. player logged out, token held: {playerSdk.Credentials.GetCurrentToken() != null}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"failed: {ex.Message}");
            return 1;
        }
        finally
        {
            // ── 6. Delete the test user, even when a step above failed ──────
            if (user != null) await user.DeleteAsync(adminSdk);
            await adminSdk.IAM().OAuth2().LogoutAsync();
        }

        Console.WriteLine("done");
        return 0;
    }
}
