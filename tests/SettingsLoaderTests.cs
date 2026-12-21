// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Collections.Generic;
using NUnit.Framework;
using AccelByte.SDK;

namespace AccelByte.SDK.Tests.EditMode
{
    public class SettingsLoaderTests
    {
        private const string Cwd = "/work";
        private const string Home = "/home/u/.accelbyte";

        private static SettingsLoadOptions Opts(
            Dictionary<string, string>? files = null,
            Dictionary<string, string>? env = null,
            string[]? args = null,
            bool validate = true)
        {
            files = files ?? new Dictionary<string, string>();
            env = env ?? new Dictionary<string, string>();
            return new SettingsLoadOptions
            {
                SearchDirs = new List<string> { Cwd, Home },
                ReadFile = p => files.TryGetValue(p.Replace('\\', '/'), out var c) ? c : null,
                GetEnv = n => env.TryGetValue(n, out var v) ? v : null,
                Args = args ?? new string[0],
                Validate = validate,
            };
        }

        private static Dictionary<string, string> BasicFiles(string config = "{\"base_url\":\"https://x.example.com\"}",
                                                              string oauth = "{\"client_id\":\"cid\",\"client_secret\":\"sec\"}")
            => new Dictionary<string, string>
            {
                [Cwd + "/accelbyte_sdk_config.json"] = config,
                [Cwd + "/accelbyte_sdk_oauth.json"] = oauth,
            };

        // -- files ---------------------------------------------------------------

        [Test]
        public void LoadsConfigAndOAuthFiles_WithSpecDefaults()
        {
            var s = SettingsLoader.Load(Opts(BasicFiles()));
            Assert.AreEqual("https://x.example.com", s.BaseUrl);
            Assert.AreEqual("cid", s.ClientId);
            Assert.AreEqual("sec", s.ClientSecret);
            Assert.AreEqual(60, s.HttpTimeoutSecs);
            Assert.AreEqual(4000, s.WsPingIntervalMs);
            Assert.AreEqual(0.8, s.TokenRefreshThreshold, 1e-9);
            Assert.AreEqual("Warning", s.LogLevelName);
            Assert.AreEqual("UnknownApp", s.AppName);
            Assert.IsTrue(s.TelemetryEnableCache);
            Assert.IsFalse(string.IsNullOrEmpty(s.FlightId), "flight_id generated at startup");
            Assert.IsTrue(s.Flag("auth.allow_global_role_fetch"));
            Assert.IsFalse(s.IsExplicit("http_timeout_secs"));
            Assert.IsTrue(s.IsExplicit("base_url"));
        }

        [Test]
        public void SearchPath_WorkingDirectoryBeatsHomeDirectory()
        {
            var files = BasicFiles();
            files[Home + "/accelbyte_sdk_config.json"] = "{\"base_url\":\"https://home.example.com\",\"namespace\":\"fromhome\"}";
            var s = SettingsLoader.Load(Opts(files));
            Assert.AreEqual("https://x.example.com", s.BaseUrl);
            Assert.AreEqual("", s.Namespace, "first file found wins; home file is not merged in");
        }

        [Test]
        public void SearchPath_FallsBackToHomeDirectory()
        {
            var files = new Dictionary<string, string>
            {
                [Home + "/accelbyte_sdk_config.json"] = "{\"base_url\":\"https://home.example.com\"}",
                [Home + "/accelbyte_sdk_oauth.json"] = "{\"client_id\":\"h\",\"client_secret\":\"s\"}",
            };
            var s = SettingsLoader.Load(Opts(files));
            Assert.AreEqual("https://home.example.com", s.BaseUrl);
            Assert.AreEqual("h", s.ClientId);
        }

        [Test]
        public void SlotMerge_ActiveSlotOverridesDefault_MapsMergeKeyWise()
        {
            var cfg = @"{
              ""default"": { ""base_url"": ""https://d.example.com"", ""namespace"": ""dns"", ""http_retry_max"": 5,
                             ""service_urls"": { ""iam"": ""https://iam.d/"", ""lobby"": ""wss://lobby.d/"" },
                             ""flags"": { ""mygame.a"": true } },
              ""production"": { ""base_url"": ""https://p.example.com"",
                                ""service_urls"": { ""iam"": ""https://iam.p/"" },
                                ""flags"": { ""mygame.b"": true } }
            }";
            var oauth = @"{ ""default"": {""client_id"":""dc"",""client_secret"":""ds""}, ""production"": {""client_id"":""pc"",""client_secret"":""ps""} }";
            var o = Opts(BasicFiles(cfg, oauth));
            o.Environment = SdkEnvironment.Production;
            var s = SettingsLoader.Load(o);

            Assert.AreEqual(SdkEnvironment.Production, s.Environment);
            Assert.AreEqual("https://p.example.com", s.BaseUrl);
            Assert.AreEqual("dns", s.Namespace, "inherited from default");
            Assert.AreEqual(5, s.HttpRetryMax);
            Assert.AreEqual("pc", s.ClientId);
            Assert.AreEqual("https://iam.p/", s.ServiceUrl("iam"));
            Assert.AreEqual("wss://lobby.d/", s.ServiceUrl("lobby"));
            Assert.IsNull(s.ServiceUrl("chat"));
            Assert.IsTrue(s.Flag("mygame.a"));
            Assert.IsTrue(s.Flag("mygame.b"));
        }

        [Test]
        public void SlotKeys_DefaultSlotUsedWhenNoEnvironmentSelected()
        {
            var cfg = @"{ ""default"": {""base_url"":""https://d""}, ""production"": {""base_url"":""https://p""} }";
            var s = SettingsLoader.Load(Opts(BasicFiles(cfg), null, null, validate: false));
            Assert.AreEqual("https://d", s.BaseUrl);
            Assert.AreEqual(SdkEnvironment.Default, s.Environment);
        }

        [Test]
        public void FileWithoutSlotKeys_IsTreatedAsDefault_EvenWhenSlotSelected()
        {
            var o = Opts(BasicFiles());
            o.Environment = SdkEnvironment.QA;
            var s = SettingsLoader.Load(o);
            Assert.AreEqual("https://x.example.com", s.BaseUrl);
            Assert.AreEqual(SdkEnvironment.QA, s.Environment);
        }

        [Test]
        public void UnknownKeys_AreIgnored_AndCredentialsInConfigFileAreNotRead()
        {
            var cfg = "{\"base_url\":\"https://x\",\"from_the_future\":123,\"client_id\":\"leak\"}";
            var s = SettingsLoader.Load(Opts(BasicFiles(cfg)));
            Assert.AreEqual("cid", s.ClientId);
        }

        [Test]
        public void PlatformOAuthFile_WinsOverPlainOAuthFile()
        {
            var files = BasicFiles();
            files[Cwd + "/accelbyte_sdk_oauth_steam.json"] = "{\"client_id\":\"steam-id\",\"client_secret\":\"steam-sec\"}";
            var o = Opts(files);
            o.Platform = "steam";
            Assert.AreEqual("steam-id", SettingsLoader.Load(o).ClientId);
            o.Platform = "epic";   // no epic file: falls back to the plain one
            Assert.AreEqual("cid", SettingsLoader.Load(o).ClientId);
        }

        [Test]
        public void InvalidJson_IsConfigError()
        {
            var ex = Assert.Throws<ConfigException>(() => SettingsLoader.Load(Opts(BasicFiles("{ nope"))))!;
            StringAssert.StartsWith("ConfigError:", ex.Message);
        }

        // -- override order --------------------------------------------------------

        [Test]
        public void OverrideOrder_Defaults_Json_Env_Cli()
        {
            var files = BasicFiles("{\"base_url\":\"https://file\",\"namespace\":\"file-ns\",\"http_retry_max\":1,\"ws_ping_interval_ms\":1000}");
            var env = new Dictionary<string, string> { ["AB_NAMESPACE"] = "env-ns", ["AB_HTTP_RETRY_MAX"] = "2" };
            var args = new[] { "-ABhttpRetryMax=3" };
            var s = SettingsLoader.Load(Opts(files, env, args));

            Assert.AreEqual("env-ns", s.Namespace, "env beats json");
            Assert.AreEqual(3, s.HttpRetryMax, "cli beats env beats json");
            Assert.AreEqual(1000, s.WsPingIntervalMs, "json beats default");
            Assert.AreEqual(1000, s.HttpRetryBaseDelayMs, "default");
        }

        [Test]
        public void Env_AB_UPPER_SNAKE_ForCredentialsAndBaseUrl()
        {
            var env = new Dictionary<string, string>
            {
                ["AB_BASE_URL"] = "https://env.example.com",
                ["AB_CLIENT_ID"] = "e-id",
                ["AB_CLIENT_SECRET"] = "e-sec",
                ["AB_LOG_LEVEL"] = "debug",
                ["AB_TOKEN_REFRESH_THRESHOLD"] = "0.5",
                ["AB_TELEMETRY_ENABLE_CACHE"] = "false",
            };
            var s = SettingsLoader.Load(Opts(null, env));
            Assert.AreEqual("https://env.example.com", s.BaseUrl);
            Assert.AreEqual("e-id", s.ClientId);
            Assert.AreEqual("Debug", s.LogLevelName, "canonical spelling");
            Assert.AreEqual(LogLevel.Debug, s.LogLevel);
            Assert.AreEqual(0.5, s.TokenRefreshThreshold, 1e-9);
            Assert.IsFalse(s.TelemetryEnableCache);
        }

        [Test]
        public void Cli_AcceptsCamelCaseSnakeCaseAndSpaceForm()
        {
            var args = new[] { "app.exe", "-ABbaseUrl=https://c", "-ABclient_id", "cli-id", "-ABclientSecret=cs", "-ABserverMode=true" };
            var s = SettingsLoader.Load(Opts(null, null, args));
            Assert.AreEqual("https://c", s.BaseUrl);
            Assert.AreEqual("cli-id", s.ClientId);
            Assert.AreEqual("cs", s.ClientSecret);
            Assert.IsTrue(s.ServerMode);
        }

        // -- environment resolution -------------------------------------------------

        [Test]
        public void Environment_FromEnvVar_FromCli_CodeWins()
        {
            var cfg = @"{ ""default"": {""base_url"":""https://d""}, ""production"": {""base_url"":""https://p""}, ""qa"": {""base_url"":""https://q""} }";
            var env = new Dictionary<string, string> { ["AB_ENVIRONMENT"] = "production" };

            Assert.AreEqual("https://p", SettingsLoader.Load(Opts(BasicFiles(cfg), env, null)).BaseUrl);

            var viaCli = SettingsLoader.Load(Opts(BasicFiles(cfg), env, new[] { "-ABenvironment=qa" }));
            Assert.AreEqual("https://q", viaCli.BaseUrl, "cli beats env var, consistent with the override order");

            var o = Opts(BasicFiles(cfg), env, new[] { "-ABenvironment=qa" });
            o.Environment = SdkEnvironment.Default;
            Assert.AreEqual("https://d", SettingsLoader.Load(o).BaseUrl, "code beats both");
        }

        [Test]
        public void Environment_UnknownSlot_IsConfigError()
        {
            var env = new Dictionary<string, string> { ["AB_ENVIRONMENT"] = "moon" };
            var ex = Assert.Throws<ConfigException>(() => SettingsLoader.Load(Opts(BasicFiles(), env)))!;
            StringAssert.StartsWith("ConfigError: environment must be one of:", ex.Message);
        }

        [Test]
        public void Provider_SetEnvironment_ReResolvesSlotAndNotifies()
        {
            var cfg = @"{ ""default"": {""base_url"":""https://d""}, ""production"": {""base_url"":""https://p""} }";
            var oauth = @"{ ""default"": {""client_id"":""c"",""client_secret"":""s""} }";
            var provider = SettingsLoader.CreateProvider(Opts(BasicFiles(cfg, oauth)));
            SdkEnvironment? seen = null;
            provider.AddConfigListener("t", e => seen = e);

            Assert.AreEqual("https://d", provider.BaseURL());
            provider.SetEnvironment(SdkEnvironment.Production);

            Assert.AreEqual("https://p", provider.BaseURL());
            Assert.AreEqual("c", provider.ClientID(), "oauth slot falls back to default");
            Assert.AreEqual(SdkEnvironment.Production, provider.GetEnvironment());
            Assert.AreEqual(SdkEnvironment.Production, seen);
        }

        [Test]
        public void ClientSecret_IsOptional_MissingSecretLoadsAsPublicClient()
        {
            // Settings-Spec: only base_url and client_id are required. Empty client_secret = public client.
            var s = SettingsLoader.Load(Opts(BasicFiles(oauth: "{\"client_id\":\"c\"}")));
            Assert.AreEqual("c", s.ClientId);
            Assert.AreEqual("", s.ClientSecret);
        }

        [Test]
        public void Environment_Integration_FromJsonSlot_MergedOntoDefault()
        {
            var cfg = @"{ ""default"": {""base_url"":""https://d"",""namespace"":""dns""}, ""integration"": {""base_url"":""https://i""} }";
            var env = new Dictionary<string, string> { ["AB_ENVIRONMENT"] = "integration" };
            var s = SettingsLoader.Load(Opts(BasicFiles(cfg), env, null));
            Assert.AreEqual(SdkEnvironment.Integration, s.Environment);
            Assert.AreEqual("https://i", s.BaseUrl, "slot wins over default");
            Assert.AreEqual("dns", s.Namespace, "inherited from default");
        }

        [Test]
        public void Environment_Integration_FromCli()
        {
            var cfg = @"{ ""default"": {""base_url"":""https://d""}, ""integration"": {""base_url"":""https://i""} }";
            var s = SettingsLoader.Load(Opts(BasicFiles(cfg), null, new[] { "-ABenvironment=Integration" }));
            Assert.AreEqual(SdkEnvironment.Integration, s.Environment);
            Assert.AreEqual("https://i", s.BaseUrl);
        }

        [Test]
        public void Environment_SetIntegrationInCode_SwitchesSlot()
        {
            var cfg = @"{ ""default"": {""base_url"":""https://d""}, ""integration"": {""base_url"":""https://i""} }";
            var provider = SettingsLoader.CreateProvider(Opts(BasicFiles(cfg)));
            Assert.AreEqual("https://d", provider.Settings.BaseUrl);
            provider.SetEnvironment(SdkEnvironment.Integration);
            Assert.AreEqual(SdkEnvironment.Integration, provider.GetEnvironment());
            Assert.AreEqual("https://i", provider.Settings.BaseUrl);
        }

        // -- validation ------------------------------------------------------------

        private static void AssertConfigError(string expectedMessage, Dictionary<string, string> files, Dictionary<string, string>? env = null)
        {
            var ex = Assert.Throws<ConfigException>(() => SettingsLoader.Load(Opts(files, env)))!;
            Assert.AreEqual(expectedMessage, ex.Message);
        }

        [Test]
        public void Validation_ExactSpecMessages()
        {
            AssertConfigError("ConfigError: base_url is required", new Dictionary<string, string>());
            AssertConfigError("ConfigError: client_id is required",
                BasicFiles(oauth: "{\"client_secret\":\"s\"}"));
            AssertConfigError("ConfigError: base_url must be an absolute https:// URL",
                BasicFiles("{\"base_url\":\"ftp://x\"}"));
            AssertConfigError("ConfigError: base_url must be an absolute https:// URL",
                BasicFiles("{\"base_url\":\"not a url\"}"));
            AssertConfigError("ConfigError: token_refresh_threshold must be between 0 and 1",
                BasicFiles("{\"base_url\":\"https://x\",\"token_refresh_threshold\":1}"));
            AssertConfigError("ConfigError: token_refresh_threshold must be between 0 and 1",
                BasicFiles("{\"base_url\":\"https://x\",\"token_refresh_threshold\":0}"));
            AssertConfigError("ConfigError: log_level must be one of: Verbose, Debug, Info, Warning, Error, Off",
                BasicFiles("{\"base_url\":\"https://x\",\"log_level\":\"Chatty\"}"));
        }

        [Test]
        public void Validation_OrderFollowsTable_BaseUrlFirst()
        {
            AssertConfigError("ConfigError: base_url is required",
                new Dictionary<string, string> { [Cwd + "/accelbyte_sdk_config.json"] = "{\"log_level\":\"nope\"}" });
        }

        [Test]
        public void MalformedTypedValue_IsConfigError()
        {
            var ex = Assert.Throws<ConfigException>(() =>
                SettingsLoader.Load(Opts(BasicFiles("{\"base_url\":\"https://x\",\"http_retry_max\":\"lots\"}"))))!;
            Assert.AreEqual("ConfigError: http_retry_max must be an integer", ex.Message);
        }

        [Test]
        public void PublisherNamespace_FallsBackToNamespace()
        {
            var s = SettingsLoader.Load(Opts(BasicFiles("{\"base_url\":\"https://x\",\"namespace\":\"game\"}")));
            Assert.AreEqual("game", s.PublisherNamespace);
            var s2 = SettingsLoader.Load(Opts(BasicFiles("{\"base_url\":\"https://x\",\"namespace\":\"game\",\"publisher_namespace\":\"pub\"}")));
            Assert.AreEqual("pub", s2.PublisherNamespace);
        }

        // -- integration with config / instance ----------------------------------------

        [Test]
        public void FromSettings_BuildsConfigAndInstance_WithSettingsWired()
        {
            var files = BasicFiles("{\"base_url\":\"https://x.example.com\",\"namespace\":\"ns\",\"token_refresh_threshold\":0.5,\"log_level\":\"Error\"}");
            var cfg = AccelByteConfig.FromSettings(Opts(files));
            cfg.Validate();
            var sdk = new AccelByteInstance(cfg);

            Assert.AreEqual("https://x.example.com", sdk.Config.BaseURL());
            Assert.AreEqual("cid", sdk.Config.ClientID());
            Assert.AreEqual(0.5, sdk.Settings.TokenRefreshThreshold, 1e-9);
            Assert.AreEqual(LogLevel.Error, sdk.Debugger.Level(), "explicit log_level applied");
            Assert.IsNotEmpty(sdk.Config.SDKVersion());
        }

        [Test]
        public void HttpRetryKeys_WireDefaultRetryIntoRaw_DefaultOnWithRetryMax3()
        {
            var stub = new StubHttpClient { ResponseToReturn = new HttpResponse { StatusCode = 500, Body = new byte[0] } };
            int calls = 0;
            var counting = new CountingHttpClient(stub, () => calls++);

            var cfg = AccelByteConfig.FromSettings(Opts(BasicFiles(
                "{\"base_url\":\"https://x.example.com\",\"http_retry_max\":2,\"http_retry_base_delay_ms\":1,\"http_retry_jitter_factor\":0}")))
                .WithHttpClient(counting);
            var sdk = new AccelByteInstance(cfg);
            Async.Run(() => sdk.Raw().Get("https://x.example.com/a").ExecuteAsync(System.Threading.CancellationToken.None));
            Assert.AreEqual(3, calls, "original + 2 retries");

            calls = 0;
            var plain = new AccelByteInstance(AccelByteConfig.FromSettings(Opts(BasicFiles())).WithHttpClient(counting));
            Async.Run(() => plain.Raw().Get("https://x.example.com/a").ExecuteAsync(System.Threading.CancellationToken.None));
            Assert.AreEqual(4, calls, "retry on by default: original + 3 retries");
        }

        [Test]
        public void HttpCacheKeys_SelectCacheManager()
        {
            var off = new AccelByteInstance(AccelByteConfig.FromSettings(Opts(BasicFiles())));
            Assert.IsInstanceOf<NoOpCache>(off.Cache);
            var on = new AccelByteInstance(AccelByteConfig.FromSettings(Opts(BasicFiles(
                "{\"base_url\":\"https://x.example.com\",\"http_enable_cache\":true,\"http_cache_max_entries\":2}"))));
            Assert.IsInstanceOf<InMemoryCache>(on.Cache);
        }

        [Test]
        public void ExplicitSettings_AreAppliedToReconnectPolicy_DefaultsKeepPresets()
        {
            var plain = SettingsLoader.Load(Opts(BasicFiles()));
            var p0 = WsReconnectPolicies.ClientDefault(plain);
            Assert.AreEqual(10, p0.MaxAttempts, "settings default 10 matches the ClientDefault preset");
            Assert.AreEqual(TimeSpan.FromSeconds(1), p0.InitialDelay);

            var tuned = SettingsLoader.Load(Opts(BasicFiles("{\"base_url\":\"https://x\",\"ws_reconnect_max_attempts\":3,\"ws_reconnect_base_delay_ms\":250,\"ws_reconnect_max_delay_ms\":2000}")));
            var p1 = WsReconnectPolicies.ServerDefault(tuned);
            Assert.AreEqual(3, p1.MaxAttempts);
            Assert.AreEqual(TimeSpan.FromMilliseconds(250), p1.InitialDelay);
            Assert.AreEqual(TimeSpan.FromSeconds(2), p1.MaxDelay);
        }

        [Test]
        public void ConfigValidate_ThrowsForBareConfig_AndPassesWhenComplete()
        {
            var ex = Assert.Throws<ConfigException>(() => new AccelByteConfig().Validate())!;
            Assert.AreEqual("ConfigError: base_url is required", ex.Message);
            Assert.DoesNotThrow(() => new AccelByteConfig().WithBaseURL("https://a").WithClientID("c").WithClientSecret("s").Validate());
        }

        [Test]
        public void SDKVersion_DefaultsToUtilVersion_AndWithSDKVersionOverrides()
        {
            var sdk = new AccelByteInstance(new AccelByteConfig().WithBaseURL("https://a"));
            Assert.AreEqual(SdkVersionUtil.Version, sdk.Config.SDKVersion());
            var provider = new InMemorySettings("https://a", sdkVersion: "9.9.9");
            Assert.AreEqual("9.9.9", provider.SDKVersion());
        }

        [Test]
        public void InMemorySettings_PublisherNamespaceFallsBackToNamespace()
        {
            var p = new InMemorySettings(ns: "game");
            Assert.AreEqual("game", p.PublisherNamespace());
        }

        [Test]
        public void InjectedConfigProvider_IsNotOverriddenByCliArgs()
        {
            var custom = new InMemorySettings("https://custom", "c", "s", "ns");
            var sdk = new AccelByteInstance(new AccelByteConfig().WithConfigProvider(custom));
            Assert.AreSame(custom, sdk.Config);
        }
    }
}
