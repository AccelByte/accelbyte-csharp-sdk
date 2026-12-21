// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using AccelByte.SDK;

namespace AccelByte.SDK.Tests.EditMode
{
    /// <summary>SDK-V2-WRAPPER-SPEC section 2 "Reconnect rules". Case names are shared across SDKs.</summary>
    public class WsReconnectRulesTests
    {
        private static readonly int[] StopCodes = { 4001, 4002, 4003, 4004 };

        private static SdkSettings LoadEnv(Dictionary<string, string> env)
            => SettingsLoader.Load(new SettingsLoadOptions
            {
                SearchDirs = new List<string>(),
                ReadFile = _ => null,
                GetEnv = n => env.TryGetValue(n, out var v) ? v : null,
                Args = new string[0],
                Validate = false,
            });

        private static bool Reconnects(WsReconnectPolicy policy, int code)
        {
            var sock = new StubWebSocketConnection();
            var sched = new ManualScheduler();
            var now = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var conn = new WsResilientConnection(sock, policy, sched, null, null, () => now, () => 0.5);
            var gaveUp = 0;
            conn.OnGaveUp.Subscribe(_ => gaveUp++);
            Async.Run(() => conn.ConnectAsync("wss://x", new Dictionary<string, string>()));
            sock.ServerClose(code);
            if (gaveUp > 0) { Assert.AreEqual(0, sched.Once.Count, "nothing scheduled after giving up"); return false; }
            Assert.AreEqual(1, sched.Once.Count, "reconnect scheduled");
            return true;
        }

        [Test]
        public void DefaultClientPolicy_Values()
        {
            var p = WsReconnectPolicies.ClientDefault();
            Assert.AreEqual(10, p.MaxAttempts);
            Assert.AreEqual(60, p.TotalTimeout.TotalSeconds);
            Assert.AreEqual(1000, p.InitialDelay.TotalMilliseconds);
            Assert.AreEqual(30000, p.MaxDelay.TotalMilliseconds);
            Assert.AreEqual(0.25, p.JitterFactor, 1e-9);
            CollectionAssert.AreEquivalent(StopCodes, p.StopOnCloseCodes);
        }

        [Test]
        public void DefaultServerPolicy_Values()
        {
            var p = WsReconnectPolicies.ServerDefault();
            Assert.AreEqual(10, p.MaxAttempts, "server services stop after 10 attempts too");
            Assert.AreEqual(60, p.TotalTimeout.TotalSeconds, "and after 60 s in total");
            Assert.AreEqual(1000, p.InitialDelay.TotalMilliseconds);
            Assert.AreEqual(30000, p.MaxDelay.TotalMilliseconds, "same waits as the client policy");
            Assert.AreEqual(0.25, p.JitterFactor, 1e-9);
            Assert.AreEqual(0, p.StopOnCloseCodes.Length);
        }

        [Test]
        public void SettingsSchema_ReconnectDefaults_Are10AttemptsAnd60Seconds()
        {
            var s = LoadEnv(new Dictionary<string, string>());
            Assert.AreEqual(10, s.WsReconnectMaxAttempts);
            Assert.AreEqual(60, s.WsReconnectTotalTimeoutSecs);
        }

        [TestCase("AB_WS_RECONNECT_MAX_ATTEMPTS", "ws_reconnect_max_attempts")]
        [TestCase("AB_WS_RECONNECT_TOTAL_TIMEOUT_SECS", "ws_reconnect_total_timeout_secs")]
        public void ReconnectKeyBelowOne_IsConfigError(string envName, string key)
        {
            // minimal valid identity, then the reconnect key set to 0 and -1
            foreach (var value in new[] { "0", "-1" })
            {
                var s = LoadEnv(new Dictionary<string, string>
                {
                    ["AB_BASE_URL"] = "https://x.io",
                    ["AB_CLIENT_ID"] = "cid",
                    ["AB_CLIENT_SECRET"] = "sec",
                    [envName] = value,
                });
                var ex = Assert.Throws<ConfigException>(() => s.Validate())!;
                Assert.AreEqual("ConfigError: " + key + " must be at least 1", ex.Message);
                Assert.AreEqual(key, ex.Key);
            }
        }

        [Test]
        public void ReconnectKeysAtOne_PassValidation()
        {
            var s = LoadEnv(new Dictionary<string, string>
            {
                ["AB_BASE_URL"] = "https://x.io",
                ["AB_CLIENT_ID"] = "cid",
                ["AB_CLIENT_SECRET"] = "sec",
                ["AB_WS_RECONNECT_MAX_ATTEMPTS"] = "1",
                ["AB_WS_RECONNECT_TOTAL_TIMEOUT_SECS"] = "1",
            });
            Assert.DoesNotThrow(() => s.Validate());
        }

        [TestCase(4001)]
        [TestCase(4002)]
        [TestCase(4003)]
        [TestCase(4004)]
        public void ClientPolicy_GivesUpOnStopCode(int code)
            => Assert.IsFalse(Reconnects(WsReconnectPolicies.ClientDefault(), code));

        [TestCase(1006)]
        [TestCase(4000)]
        [TestCase(4005)]
        public void ClientPolicy_ReconnectsOnOtherCode(int code)
            => Assert.IsTrue(Reconnects(WsReconnectPolicies.ClientDefault(), code));

        [TestCase(1006)]
        [TestCase(4000)]
        [TestCase(4001)]
        [TestCase(4002)]
        [TestCase(4003)]
        [TestCase(4004)]
        [TestCase(4005)]
        public void ServerPolicy_ReconnectsOnEveryCode(int code)
            => Assert.IsTrue(Reconnects(WsReconnectPolicies.ServerDefault(), code));

        [Test]
        public void SettingsDefault_ClientPolicyEqualsDefaultClientPolicy()
        {
            var d = WsReconnectPolicies.ClientDefault();
            var p = WsReconnectPolicies.ClientDefault(LoadEnv(new Dictionary<string, string>()));
            Assert.AreEqual(10, p.MaxAttempts, "default settings must not change the attempts");
            Assert.AreEqual(d.MaxAttempts, p.MaxAttempts);
            Assert.AreEqual(d.InitialDelay, p.InitialDelay);
            Assert.AreEqual(d.MaxDelay, p.MaxDelay);
            Assert.AreEqual(d.JitterFactor, p.JitterFactor, 1e-9);
            CollectionAssert.AreEqual(d.StopOnCloseCodes, p.StopOnCloseCodes);
        }

        [Test]
        public void ExplicitMaxAttempts3_Gives3()
        {
            var s = LoadEnv(new Dictionary<string, string> { ["AB_WS_RECONNECT_MAX_ATTEMPTS"] = "3" });
            Assert.AreEqual(3, WsReconnectPolicies.ClientDefault(s).MaxAttempts);
        }

        [Test]
        public void ExplicitMaxAttemptsMinus1_PolicyRejectsIt()
        {
            // Validate() rejects it first (see ReconnectKeyBelowOne_IsConfigError); the policy never accepts -1
            var s = LoadEnv(new Dictionary<string, string> { ["AB_WS_RECONNECT_MAX_ATTEMPTS"] = "-1" });
            Assert.Throws<ArgumentOutOfRangeException>(() => WsReconnectPolicies.ClientDefault(s));
        }

        [Test]
        public void ExplicitBaseAndMaxDelay_Override()
        {
            var s = LoadEnv(new Dictionary<string, string>
            {
                ["AB_WS_RECONNECT_BASE_DELAY_MS"] = "250",
                ["AB_WS_RECONNECT_MAX_DELAY_MS"] = "2000",
            });
            var p = WsReconnectPolicies.ClientDefault(s);
            Assert.AreEqual(250, p.InitialDelay.TotalMilliseconds);
            Assert.AreEqual(2000, p.MaxDelay.TotalMilliseconds);
        }
    }
}
