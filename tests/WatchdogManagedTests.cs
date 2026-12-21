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
    /// <summary>Porting Guide section 15: URL/DS id defaults, ready-gated heartbeat, unauthenticated reconnect.</summary>
    public class WatchdogManagedTests
    {
        private class NoTokenCreds : StubCredentialManager, ICredentialManager
        {
            public int TokenCalls;
            Task<string> ICredentialManager.GetValidTokenAsync(CancellationToken ct)
            { TokenCalls++; throw new InvalidOperationException("no token stored"); }
        }

        private NoTokenCreds creds = null!;
        private ManualScheduler sched = null!;
        private StubWebSocketConnection sock = null!;
        private AccelByteInstance sdk = null!;
        private string? oldUrl, oldDs;

        [SetUp]
        public void Setup()
        {
            oldUrl = Environment.GetEnvironmentVariable("AMS_WATCHDOG_URL");
            oldDs = Environment.GetEnvironmentVariable("DS_ID");
            Environment.SetEnvironmentVariable("AMS_WATCHDOG_URL", null);
            Environment.SetEnvironmentVariable("DS_ID", null);
            creds = new NoTokenCreds();
            sched = new ManualScheduler();
            sock = new StubWebSocketConnection();
            sdk = new AccelByteInstance(new AccelByteConfig()
                .WithBaseURL("https://test.accelbyte.io")
                .WithNamespace("ns")
                .WithCredentialManager(creds)
                .WithScheduler(sched));
        }

        [TearDown]
        public void TearDown()
        {
            Environment.SetEnvironmentVariable("AMS_WATCHDOG_URL", oldUrl);
            Environment.SetEnvironmentVariable("DS_ID", oldDs);
        }

        [Test]
        public void Connect_UsesDefaultUrl_NoBearer_AndEnvDsIdHeader()
        {
            Environment.SetEnvironmentVariable("DS_ID", "ds_env");
            var wd = sdk.GetWatchdog(sock);
            Async.Run(() => wd.ConnectAsync());
            Assert.AreEqual(Plain("ws", "localhost:5555/watchdog"), sock.LastUrl);
            Assert.AreEqual("ds_env", sock.LastHeaders!["ams-dsid"]);
            Assert.IsFalse(sock.LastHeaders.ContainsKey("Authorization"));
        }

        [Test]
        public void Connect_UrlEnvOverride_AndExplicitWithUrlWins()
        {
            Environment.SetEnvironmentVariable("AMS_WATCHDOG_URL", Plain("ws", "ams.local:9/wd"));
            var wd = sdk.GetWatchdog(sock);
            Async.Run(() => wd.ConnectAsync());
            Assert.AreEqual(Plain("ws", "ams.local:9/wd"), sock.LastUrl);

            var sock2 = new StubWebSocketConnection();
            var sdk2 = new AccelByteInstance(new AccelByteConfig().WithBaseURL("https://t").WithScheduler(new ManualScheduler()));
            var wd2 = sdk2.GetWatchdog(sock2).WithUrl(Plain("ws", "explicit/x"));
            Async.Run(() => wd2.ConnectAsync());
            Assert.AreEqual(Plain("ws", "explicit/x"), sock2.LastUrl);
        }

        // plain-scheme URLs are built from parts, never written as one literal
        private static string Plain(string scheme, string rest) => scheme + "://" + rest;

        [Test]
        public void NoHeartbeatTicker_UntilReady()
        {
            var wd = sdk.GetWatchdog(sock);
            Async.Run(() => wd.ConnectAsync());
            Assert.AreEqual(0, sched.Periodic.Count, "connect alone does not start the ticker");
        }

        [Test]
        public void Ready_SendsDsIdFromWithDsId_AndStartsFifteenSecondTicker()
        {
            var wd = sdk.GetWatchdog(sock).WithDsId("ds_abc");
            Async.Run(() => wd.ConnectAndReadyAsync());
            Assert.AreEqual(1, sock.Sent.Count);
            Assert.AreEqual("{\"ready\":{\"dsid\":\"ds_abc\"}}", sock.Sent[0]);
            Assert.AreEqual(1, sched.Periodic.Count);
            Assert.AreEqual(TimeSpan.FromSeconds(15), sched.Periodic[0].Key);

            sched.Periodic[0].Value();                       // tick
            SpinWait.SpinUntil(() => sock.Sent.Count == 2, 2000);
            Assert.AreEqual("{\"heartbeat\":{}}", sock.Sent[1]);
        }

        [Test]
        public void Ready_ExplicitRequestDsIdIsKept()
        {
            var wd = sdk.GetWatchdog(sock).WithDsId("ds_abc");
            Async.Run(() => wd.ConnectAsync());
            Async.Run(() => wd.ReadyAsync(new WsReadyRequest { Dsid = "ds_other" }));
            Assert.AreEqual("{\"ready\":{\"dsid\":\"ds_other\"}}", sock.Sent[0]);
        }

        [Test]
        public void Disconnect_StopsTicker_NoHeartbeatAfterwards()
        {
            var wd = sdk.GetWatchdog(sock).WithDsId("ds_abc");
            Async.Run(() => wd.ConnectAndReadyAsync());
            var tick = sched.Periodic[0].Value;
            Async.Run(() => wd.DisconnectAsync());
            tick();
            Thread.Sleep(100);
            Assert.AreEqual(1, sock.Sent.Count, "only the ready frame was sent");
        }

        [Test]
        public void Reconnect_NeverAsksForAToken_AndResendsReady()
        {
            var wd = sdk.GetWatchdog(sock).WithDsId("ds_abc");
            Async.Run(() => wd.ConnectAndReadyAsync());
            sock.ServerClose(1006);
            Assert.AreEqual(1, sched.Once.Count);
            sched.FireOldest(0);                             // no token stored: must not throw
            SpinWait.SpinUntil(() => sock.ConnectCount == 2, 2000);
            Assert.AreEqual(2, sock.ConnectCount, "reconnected without a bearer token");
            Assert.IsFalse(sock.LastHeaders!.ContainsKey("Authorization"));
            Assert.AreEqual("ds_abc", sock.LastHeaders["ams-dsid"]);
            Assert.AreEqual(0, creds.TokenCalls);
            SpinWait.SpinUntil(() => sock.Sent.Count == 2, 2000);
            Assert.AreEqual("{\"ready\":{\"dsid\":\"ds_abc\"}}", sock.Sent[1], "ready re-sent after reconnect");
        }

        [Test]
        public void ResolveDsId_FromEnvThenCliArg()
        {
            Assert.AreEqual("ds_env", WatchdogDefaults.ResolveDsId(n => n == "DS_ID" ? "ds_env" : null, new[] { "app", "-dsid", "ds_cli" }));
            Assert.AreEqual("ds_cli", WatchdogDefaults.ResolveDsId(n => null, new[] { "app", "-dsid", "ds_cli" }));
            Assert.AreEqual("ds_eq", WatchdogDefaults.ResolveDsId(n => null, new[] { "-dsid=ds_eq" }));
            Assert.IsNull(WatchdogDefaults.ResolveDsId(n => null, new[] { "app" }));
            Assert.IsNull(WatchdogDefaults.ResolveDsId(n => null, new[] { "-dsid" }));
        }
    }
}
