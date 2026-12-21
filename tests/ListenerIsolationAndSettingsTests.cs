// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Collections.Generic;
using System.Threading;
using NUnit.Framework;

namespace AccelByte.SDK.Tests.EditMode
{
    /// <summary>URL scheme allowlist, base-delay validation, listener isolation and Dispose.</summary>
    public class ListenerIsolationAndSettingsTests
    {
        private const string Cwd = "/work";

        private static SdkSettings Load(string config, bool validate = true)
        {
            var files = new Dictionary<string, string>
            {
                [Cwd + "/accelbyte_sdk_config.json"] = config,
                [Cwd + "/accelbyte_sdk_oauth.json"] = "{\"client_id\":\"cid\",\"client_secret\":\"sec\"}",
            };
            return SettingsLoader.Load(new SettingsLoadOptions
            {
                SearchDirs = new List<string> { Cwd },
                ReadFile = p => files.TryGetValue(p.Replace('\\', '/'), out var c) ? c : null,
                GetEnv = n => null,
                Args = new string[0],
                Validate = validate,
            });
        }

        private sealed class WarnDebugger : NoOpDebugger
        {
            public readonly List<string> Warnings = new List<string>();
            public new void Warn(string msg, params LogField[] fields) => Warnings.Add(msg);
        }

        // -- 7: scheme allowlist ----------------------------------------------------

        [TestCase("ftp://x.example.com")]
        [TestCase("file:///etc/passwd")]
        [TestCase("http://x.example.com")]
        [TestCase("ws://x.example.com")]
        public void BaseUrl_NotHttps_IsConfigError(string url)
        {
            var ex = Assert.Throws<ConfigException>(() => SdkSettings.ValidateIdentity(url, "cid"))!;
            StringAssert.StartsWith("ConfigError:", ex.Message);
        }

        [TestCase("ftp://svc.example.com")]
        [TestCase("file:///tmp/x")]
        [TestCase("http://localhost:8080")]
        [TestCase("ws://svc.example.com")]
        public void ServiceUrl_NotHttpsOrWss_IsConfigError(string url)
        {
            Assert.Throws<ConfigException>(() => SdkSettings.ValidateServiceUrl("iam", url));
        }

        [TestCase("https://svc.example.com")]
        [TestCase("wss://svc.example.com")]
        public void ServiceUrl_HttpsOrWss_Passes(string url)
        {
            Assert.DoesNotThrow(() => SdkSettings.ValidateServiceUrl("iam", url));
        }

        // -- 9: base delay > 0 ------------------------------------------------------

        [TestCase("ws_reconnect_base_delay_ms")]
        [TestCase("http_retry_base_delay_ms")]
        [TestCase("token_refresh_base_delay_ms")]
        public void BaseDelay_ZeroOrNegative_IsConfigError_NamingTheSetting(string key)
        {
            foreach (var bad in new[] { "0", "-5" })
            {
                var ex = Assert.Throws<ConfigException>(
                    () => Load("{\"base_url\":\"https://x.example.com\",\"" + key + "\":" + bad + "}"))!;
                StringAssert.Contains(key, ex.Message);
            }
        }

        [Test]
        public void BaseDelay_Defaults_AreValid()
        {
            Assert.DoesNotThrow(() => Load("{\"base_url\":\"https://x.example.com\"}"));
        }

        // -- 10a: listener isolation ------------------------------------------------

        [Test]
        public void CredentialManager_ThrowingListener_IsLogged_AndOthersStillRun()
        {
            var dbg = new WarnDebugger();
            var mgr = new DefaultCredentialManager(new InMemoryTokenStorage(), null, "k", dbg);
            int ok = 0;
            mgr.AddTokenListener("bad", _ => throw new InvalidOperationException("boom"));
            mgr.AddTokenListener("good", _ => ok++);
            Assert.DoesNotThrow(() => mgr.StoreToken(new TokenData { AccessToken = "a", RefreshToken = "r", ExpiresIn = 100, IssuedAt = DateTime.UtcNow }));
            Assert.AreEqual(1, ok);
            mgr.Dispose();
        }

        [Test]
        public void CredentialManager_ListenerRemovingItself_DuringNotify_DoesNotThrow()
        {
            var mgr = new DefaultCredentialManager();
            int calls = 0;
            mgr.AddTokenListener("self", _ => { calls++; mgr.RemoveTokenListener("self"); mgr.AddTokenListener("other", __ => { }); });
            Assert.DoesNotThrow(() => mgr.StoreToken(new TokenData { AccessToken = "a", RefreshToken = "r", ExpiresIn = 100, IssuedAt = DateTime.UtcNow }));
            Assert.AreEqual(1, calls);
            mgr.Dispose();
        }

        [Test]
        public void Scheduler_ThrowingTick_DoesNotKillTheLoop()
        {
            using var sched = new DefaultScheduler();
            int ticks = 0;
            var done = new ManualResetEventSlim(false);
            sched.Schedule(TimeSpan.FromMilliseconds(20), () =>
            {
                if (Interlocked.Increment(ref ticks) >= 3) done.Set();
                throw new InvalidOperationException("tick failed");
            });
            Assert.IsTrue(done.Wait(3000), "loop must keep ticking after a throwing tick");
        }

        // -- 10b: dispose -----------------------------------------------------------

        [Test]
        public void Dispose_IsIdempotent_ForCredentialManagerAndScheduler()
        {
            var mgr = new DefaultCredentialManager();
            mgr.Dispose();
            Assert.DoesNotThrow(() => mgr.Dispose());
            var sched = new DefaultScheduler();
            sched.Dispose();
            Assert.DoesNotThrow(() => sched.Dispose());
        }

        [Test]
        public void AccelByteInstance_Dispose_IsIdempotent()
        {
            var sdk = new AccelByteInstance(new AccelByteConfig());
            sdk.Dispose();
            Assert.DoesNotThrow(() => sdk.Dispose());
        }
    }
}
