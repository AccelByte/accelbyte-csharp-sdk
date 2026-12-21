// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using AccelByte.SDK;
using AccelByte.SDK.Services.Watchdog;

namespace AccelByte.SDK.Tests.EditMode
{
    /// <summary>SDK-V2-WRAPPER-SPEC sections 2 and 3: shared parity cases (server policy settings, outage time, watchdog orders, one per instance).</summary>
    public class WsParityChecksTests
    {
        private static SdkSettings LoadEnv(Dictionary<string, string> env)
            => SettingsLoader.Load(new SettingsLoadOptions
            {
                SearchDirs = new List<string>(),
                ReadFile = _ => null,
                GetEnv = n => env.TryGetValue(n, out var v) ? v : null,
                Args = new string[0],
                Validate = false,
            });

        private static AccelByteInstance Sdk(Dictionary<string, string>? env, ManualScheduler sched)
        {
            var cfg = new AccelByteConfig().WithBaseURL("https://test.accelbyte.io").WithNamespace("ns").WithCredentialManager(new StubCredentialManager { Token = "tok" }).WithScheduler(sched);
            if (env != null) cfg.WithSettings(LoadEnv(env));
            return new AccelByteInstance(cfg);
        }

        // item 1: explicit ws_reconnect_* apply to the server policy

        [Test]
        public void ExplicitWsReconnectSettings_ApplyToServerPolicy()
        {
            var unset = WsReconnectPolicies.ServerDefault(LoadEnv(new Dictionary<string, string>()));
            Assert.AreEqual(10, unset.MaxAttempts, "unset is the default 10 attempts");

            var s = LoadEnv(new Dictionary<string, string>
            {
                ["AB_WS_RECONNECT_MAX_ATTEMPTS"] = "3",
                ["AB_WS_RECONNECT_BASE_DELAY_MS"] = "250",
                ["AB_WS_RECONNECT_MAX_DELAY_MS"] = "2000",
            });
            var p = WsReconnectPolicies.ServerDefault(s);
            Assert.AreEqual(3, p.MaxAttempts);
            Assert.AreEqual(250, p.InitialDelay.TotalMilliseconds);
            Assert.AreEqual(2000, p.MaxDelay.TotalMilliseconds);
            Assert.AreEqual(0, p.StopOnCloseCodes.Length);
        }

        private static int AttemptsUntilGaveUp(Func<Task> connect, EventBus<WsReconnectAttempt> att, EventBus<Unit> gave,
            ManualScheduler sched, StubWebSocketConnection sock)
        {
            int attempts = 0, gaveUp = 0;
            att.Subscribe(_ => attempts++);
            gave.Subscribe(_ => gaveUp++);
            Async.Run(connect);
            sock.ServerClose(1006);
            sock.FailConnects = true;
            for (int i = 0; i < 12 && gaveUp == 0; i++)
            {
                SpinWait.SpinUntil(() => sched.Once.Count > 0 || gaveUp > 0, 1000);
                if (gaveUp > 0 || sched.Once.Count == 0) break;
                sched.FireOldest(0);
                Thread.Sleep(20);
            }
            SpinWait.SpinUntil(() => gaveUp > 0, 1000);
            Assert.AreEqual(1, gaveUp, "gave up");
            return attempts;
        }

        [Test]
        public void ExplicitMaxAttempts3_ServerServices_Dshub_GivesThreeAttempts()
        {
            var sched = new ManualScheduler(); var sock = new StubWebSocketConnection();
            var sdk = Sdk(new Dictionary<string, string> { ["AB_WS_RECONNECT_MAX_ATTEMPTS"] = "3" }, sched);
            var d = sdk.GetDshub(sock);
            Assert.AreEqual(3, AttemptsUntilGaveUp(() => d.ConnectAsync(), d.OnReconnectAttempt, d.OnGaveUp, sched, sock));
        }

        [Test]
        public void ExplicitMaxAttempts3_ServerServices_Watchdog_GivesThreeAttempts()
        {
            var sched = new ManualScheduler(); var sock = new StubWebSocketConnection();
            var sdk = Sdk(new Dictionary<string, string> { ["AB_WS_RECONNECT_MAX_ATTEMPTS"] = "3" }, sched);
            var d = sdk.GetWatchdog(sock);
            Assert.AreEqual(3, AttemptsUntilGaveUp(() => d.ConnectAsync(), d.OnReconnectAttempt, d.OnGaveUp, sched, sock));
        }

        // item 2: OnMassiveOutage gives the measured outage

        [Test]
        public void MassiveOutage_DisconnectedIsMeasuredOutage_NotThreshold()
        {
            var sock = new StubWebSocketConnection();
            var sched = new ManualScheduler();
            var now = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var policy = new WsReconnectPolicy(TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(30), 10, new int[0], TimeSpan.Zero,
                0.0, null, TimeSpan.FromSeconds(60));
            var conn = new WsResilientConnection(sock, policy, sched, null, null, () => now, () => 0.5);
            var fired = new List<WsMassiveOutage>();
            conn.OnMassiveOutage.Subscribe(fired.Add);
            Async.Run(() => conn.ConnectAsync("wss://x", new Dictionary<string, string>()));
            sock.ServerClose(1006);
            sock.FailConnects = true;
            now = now.AddSeconds(75);
            sched.FireOldest(1);
            Assert.AreEqual(1, fired.Count);
            Assert.AreEqual(75, fired[0].Disconnected.TotalSeconds, 1e-6, "measured time down, not the 60 s threshold");
        }

        // item 3: watchdog resolution orders

        private string? oldDs;
        [SetUp] public void SaveEnv() { oldDs = Environment.GetEnvironmentVariable("DS_ID"); Environment.SetEnvironmentVariable("DS_ID", null); }
        [TearDown] public void RestoreEnv() { Environment.SetEnvironmentVariable("DS_ID", oldDs); }

        private static string ReadyMessage(AccelByteInstance sdk, StubWebSocketConnection sock, string? withDsId = null)
        {
            var wd = sdk.GetWatchdog(sock);
            if (withDsId != null) wd.WithDsId(withDsId);
            Async.Run(() => wd.ConnectAndReadyAsync());
            return sock.Sent[0];
        }

        [Test]
        public void DsId_WithDsIdBeatsSettingAndEnv()
        {
            Environment.SetEnvironmentVariable("DS_ID", "ds_env");
            var sock = new StubWebSocketConnection();
            var sdk = Sdk(new Dictionary<string, string> { ["AB_DS_ID"] = "ds_setting" }, new ManualScheduler());
            Assert.AreEqual("{\"ready\":{\"dsid\":\"ds_with\"}}", ReadyMessage(sdk, sock, "ds_with"));
            Assert.AreEqual("ds_with", sock.LastHeaders!["ams-dsid"]);
        }

        [Test]
        public void DsId_SettingBeatsEnv()
        {
            Environment.SetEnvironmentVariable("DS_ID", "ds_env");
            var sock = new StubWebSocketConnection();
            var sdk = Sdk(new Dictionary<string, string> { ["AB_DS_ID"] = "ds_setting" }, new ManualScheduler());
            Assert.AreEqual("{\"ready\":{\"dsid\":\"ds_setting\"}}", ReadyMessage(sdk, sock));
            Assert.AreEqual("ds_setting", sock.LastHeaders!["ams-dsid"]);
        }

        [Test]
        public void DsId_EnvUsedWhenNoSetting()
        {
            Environment.SetEnvironmentVariable("DS_ID", "ds_env");
            var sock = new StubWebSocketConnection();
            Assert.AreEqual("{\"ready\":{\"dsid\":\"ds_env\"}}", ReadyMessage(Sdk(null, new ManualScheduler()), sock));
        }

        [Test]
        public void Heartbeat_SettingBeatsDefault_AndDefaultIs15()
        {
            var sched = new ManualScheduler();
            ReadyMessage(Sdk(new Dictionary<string, string> { ["AB_AMS_HEARTBEAT_INTERVAL_SECS"] = "7" }, sched), new StubWebSocketConnection(), "d");
            Assert.AreEqual(TimeSpan.FromSeconds(7), sched.Periodic[0].Key);

            var sched2 = new ManualScheduler();
            ReadyMessage(Sdk(new Dictionary<string, string>(), sched2), new StubWebSocketConnection(), "d");
            Assert.AreEqual(TimeSpan.FromSeconds(15), sched2.Periodic[0].Key);
        }

        // item 4: one per SDK instance

        [Test]
        public void GetXxx_DifferentInstanceGivesDifferentService()
        {
            var a = Sdk(null, new ManualScheduler());
            var b = Sdk(null, new ManualScheduler());
            Assert.AreSame(a.GetLobby(), a.GetLobby());
            Assert.AreNotSame(a.GetLobby(), b.GetLobby());
            Assert.AreNotSame(a.GetChat(), b.GetChat());
            Assert.AreNotSame(a.GetDshub(), b.GetDshub());
            Assert.AreNotSame(a.GetWatchdog(), b.GetWatchdog());
        }
    }
}
