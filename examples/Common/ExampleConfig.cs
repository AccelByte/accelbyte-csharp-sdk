// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace AccelByte.SDK.Examples
{
    /// <summary>
    /// Settings shared by every example. Loaded from config.json in the working directory,
    /// or from the file named by the ACCELBYTE_EXAMPLE_CONFIG environment variable.
    /// config.json holds secrets and is git-ignored: never commit it.
    /// </summary>
    public class ExampleConfig
    {
        public const string EnvVar = "ACCELBYTE_EXAMPLE_CONFIG";

        /// <summary>Your AGS environment, e.g. https://your-env.accelbyte.io.</summary>
        [JsonPropertyName("base_url")]            public string BaseUrl { get; set; } = "";
        /// <summary>Game namespace.</summary>
        [JsonPropertyName("namespace")]           public string Namespace { get; set; } = "";
        /// <summary>IAM client the player logs in with. Usually a public client.</summary>
        [JsonPropertyName("client_id")]           public string ClientId { get; set; } = "";
        /// <summary>Secret of client_id. Leave empty for a public client.</summary>
        [JsonPropertyName("client_secret")]       public string ClientSecret { get; set; } = "";
        /// <summary>Confidential IAM client used for admin calls (create and delete test users).</summary>
        [JsonPropertyName("admin_client_id")]     public string AdminClientId { get; set; } = "";
        [JsonPropertyName("admin_client_secret")] public string AdminClientSecret { get; set; } = "";
        /// <summary>Optional. With a password the admin logs in as this user instead of client credentials.</summary>
        [JsonPropertyName("admin_username")]      public string AdminUsername { get; set; } = "";
        [JsonPropertyName("admin_password")]      public string AdminPassword { get; set; } = "";

        public bool HasAdminUser => AdminUsername.Length > 0 && AdminPassword.Length > 0;

        /// <summary>Loads the config, or prints what is wrong and exits the process with code 1.</summary>
        public static ExampleConfig LoadOrExit()
        {
            var path = Environment.GetEnvironmentVariable(EnvVar);
            if (string.IsNullOrEmpty(path)) path = "config.json";
            path = Path.GetFullPath(path);

            if (!File.Exists(path))
                Fail($"Config file not found: {path}\n" +
                     "Copy examples/config.example.json to config.json (in the working directory) and fill it in,\n" +
                     $"or point {EnvVar} at your config file. config.json is git-ignored: never commit it.");

            ExampleConfig? cfg = null;
            try { cfg = JsonSerializer.Deserialize<ExampleConfig>(File.ReadAllText(path)); }
            catch (JsonException ex) { Fail($"Cannot parse {path}: {ex.Message}"); }
            if (cfg == null) Fail($"Config file is empty: {path}");

            var missing = new List<string>();
            if (string.IsNullOrWhiteSpace(cfg!.BaseUrl))          missing.Add("base_url");
            if (string.IsNullOrWhiteSpace(cfg.Namespace))         missing.Add("namespace");
            if (string.IsNullOrWhiteSpace(cfg.ClientId))          missing.Add("client_id");
            if (string.IsNullOrWhiteSpace(cfg.AdminClientId))     missing.Add("admin_client_id");
            if (string.IsNullOrWhiteSpace(cfg.AdminClientSecret)) missing.Add("admin_client_secret");
            if (missing.Count > 0)
                Fail($"{path}: required field(s) empty or missing: {string.Join(", ", missing)}");
            return cfg;
        }

        private static void Fail(string message)
        {
            Console.Error.WriteLine(message);
            Environment.Exit(1);
        }

        // ── SDK instances ───────────────────────────────────────────────────
        // One AccelByteInstance = one identity (it holds one token). Admin and player
        // therefore get their own instances.

        /// <summary>Instance for the admin: confidential client (id + secret).</summary>
        public AccelByteInstance NewAdminSdk() => new AccelByteInstance(
            new AccelByteConfig()
                .WithBaseURL(BaseUrl)
                .WithNamespace(Namespace)
                .WithClientID(AdminClientId)
                .WithClientSecret(AdminClientSecret));

        /// <summary>Instance for the player: client_id (and client_secret when set).</summary>
        public AccelByteInstance NewPlayerSdk()
        {
            var cfg = new AccelByteConfig()
                .WithBaseURL(BaseUrl)
                .WithNamespace(Namespace)
                .WithClientID(ClientId);
            if (ClientSecret.Length > 0) cfg.WithClientSecret(ClientSecret);
            return new AccelByteInstance(cfg);
        }

        /// <summary>Logs the admin instance in: as the admin user when one is configured, else with client credentials.</summary>
        public async Task<TokenData> LoginAdminAsync(AccelByteInstance adminSdk, CancellationToken ct = default)
        {
            var oauth = adminSdk.IAM().OAuth2();
            return HasAdminUser
                ? await oauth.LoginWithEmailAsync(AdminUsername, AdminPassword, ct: ct)
                : await oauth.LoginClientAsync(ct: ct);
        }
    }
}
