// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// LobbyConnect shows the managed Lobby WebSocket, sdk.GetLobby():
//
//  1. an admin creates a throw-away user, the user logs in (the Lobby needs a user token)
//  2. GetLobby() returns the managed service; the SDK never connects by itself
//  3. subscribe to the reconnect events before connecting
//  4. ConnectAsync, then read State / IsConnected
//  5. DisconnectAsync
//
// The managed service reconnects on its own after a drop (backoff, token refresh). The four
// events tell the app what is going on:
//   OnReconnectAttempt  an attempt is about to run (attempt number, delay)
//   OnReconnected       the connection is back
//   OnGaveUp            the policy ran out of attempts
//   OnMassiveOutage     down for a long time; fires once per outage
//
// Setup: copy examples/config.example.json to config.json in the working directory and fill it in
// (or set ACCELBYTE_EXAMPLE_CONFIG to the path of your config file).
// config.json holds secrets and is git-ignored: never commit it.
//
// Run from the repo root:
//
//   dotnet run --project examples/LobbyConnect
using System;
using System.Threading.Tasks;
using AccelByte.SDK;
using AccelByte.SDK.Examples;

internal static class Program
{
    private static async Task<int> Main()
    {
        var cfg = ExampleConfig.LoadOrExit();

        // ── 1. Admin, test user, user login ─────────────────────────────────
        var adminSdk = cfg.NewAdminSdk();
        TestUser? user = null;
        try
        {
            await cfg.LoginAdminAsync(adminSdk);
            user = await TestUser.CreateAsync(adminSdk);
            Console.WriteLine($"1. created user {user.UserId}");

            var playerSdk = cfg.NewPlayerSdk();
            await playerSdk.IAM().OAuth2().LoginWithEmailAsync(user.Email, user.Password);

            // ── 2. Get the managed Lobby service ────────────────────────────
            //
            // Created on the first call and cached on the instance: calling GetLobby() again
            // returns the same object. Nothing connects yet.
            var lobby = playerSdk.GetLobby();
            Console.WriteLine($"2. lobby state before connect: {lobby.State}");

            // ── 3. Subscribe before connecting ──────────────────────────────
            //
            // Subscribe returns a ScopedSub: dispose it to unsubscribe. Handlers run on SDK threads.
            using var onAttempt = lobby.OnReconnectAttempt.Subscribe(a =>
                Console.WriteLine($"   reconnect attempt {a.Attempt} in {a.NextDelay.TotalSeconds:F1} s"));
            using var onReconnected = lobby.OnReconnected.Subscribe(_ =>
                Console.WriteLine("   reconnected"));
            using var onGaveUp = lobby.OnGaveUp.Subscribe(_ =>
                Console.WriteLine("   gave up reconnecting"));
            using var onOutage = lobby.OnMassiveOutage.Subscribe(o =>
                Console.WriteLine($"   massive outage: down {o.Disconnected.TotalSeconds:F0} s after {o.Attempts} attempts"));

            // ── 4. Connect ──────────────────────────────────────────────────
            //
            // The WebSocket authenticates with the player's current token.
            await lobby.ConnectAsync();
            Console.WriteLine($"4. connected: state {lobby.State}, IsConnected {lobby.IsConnected}, session id {lobby.SessionId}");

            // Stay connected briefly. A real app would handle notifications here, for example
            // lobby.OnPartyInviteNotif.Subscribe(...). Cut the network to see the reconnect events.
            await Task.Delay(TimeSpan.FromSeconds(3));

            // ── 5. Disconnect ───────────────────────────────────────────────
            //
            // A deliberate disconnect never triggers a reconnect.
            await lobby.DisconnectAsync();
            Console.WriteLine($"5. disconnected: state {lobby.State}, IsConnected {lobby.IsConnected}");

            await playerSdk.IAM().OAuth2().LogoutAsync();
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"failed: {ex.Message}");
            return 1;
        }
        finally
        {
            // ── 6. Delete the test user ─────────────────────────────────────
            if (user != null) await user.DeleteAsync(adminSdk);
            await adminSdk.IAM().OAuth2().LogoutAsync();
        }

        Console.WriteLine("done");
        return 0;
    }
}
