// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Collections.Generic;
using System.Threading;
using NUnit.Framework;
using AccelByte.SDK;

namespace AccelByte.SDK.Tests.EditMode
{
    /// <summary>Jitter, OnReconnectAttempt, total reconnect timeout and OnMassiveOutage (Core-Requirements 3).</summary>
    public class WsResilienceTests
    {
        private StubWebSocketConnection sock = null!;
        private ManualScheduler sched = null!;
        private DateTime now;

        [SetUp]
        public void Setup()
        {
            sock = new StubWebSocketConnection();
            sched = new ManualScheduler();
            now = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        }

        private WsResilientConnection Make(WsReconnectPolicy policy)
            => new WsResilientConnection(sock, policy, sched, null, null, () => now, () => 0.5);

        private static WsReconnectPolicy Policy(double? jitter = null, TimeSpan? total = null, TimeSpan? outage = null)
            => new WsReconnectPolicy(TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(30), 10, new int[0], TimeSpan.Zero,
                jitter, total, outage ?? TimeSpan.Zero);

        private class RecordingDebugger : IDebugger
        {
            public readonly List<(LogLevel Level, string Msg)> Entries = new List<(LogLevel, string)>();
            public LogLevel Level() => LogLevel.Trace;
            public void SetLevel(LogLevel level) { }
            public void EnableBodyLogging(bool enable) { }
            public bool IsBodyLoggingEnabled() => false;
            public void Trace(string msg, params LogField[] fields) => Entries.Add((LogLevel.Trace, msg));
            public void Debug(string msg, params LogField[] fields) => Entries.Add((LogLevel.Debug, msg));
            public void Info(string msg, params LogField[] fields) => Entries.Add((LogLevel.Info, msg));
            public void Warn(string msg, params LogField[] fields) => Entries.Add((LogLevel.Warn, msg));
            public void Error(string msg, params LogField[] fields) => Entries.Add((LogLevel.Error, msg));
        }

        [Test]
        public void ReconnectAttempt_LogsWarnWithAttemptMaxDelayAndCloseCode()
        {
            var log = new RecordingDebugger();
            var conn = new WsResilientConnection(sock, Policy(), sched, null, log, () => now, () => 0.5);
            Async.Run(() => conn.ConnectAsync("wss://x", new Dictionary<string, string>()));
            sock.ServerClose(1006);

            var warn = log.Entries.FindAll(e => e.Level == LogLevel.Warn);
            Assert.AreEqual(1, warn.Count, "one WARN per scheduled reconnect attempt");
            StringAssert.Contains("attempt 1 of 10", warn[0].Msg);
            StringAssert.Contains("1.0s", warn[0].Msg, "delay before the retry");
            StringAssert.Contains("1006", warn[0].Msg, "close code");
        }

        [Test]
        public void ConnectLog_RedactsQueryString()
        {
            var log = new RecordingDebugger();
            var conn = new WsResilientConnection(sock, Policy(), sched, null, log, () => now, () => 0.5);
            Async.Run(() => conn.ConnectAsync("wss://x.io/lobby/?access_token=SECRET123", new Dictionary<string, string>()));

            Assert.IsTrue(log.Entries.Exists(e => e.Msg.Contains("wss://x.io/lobby/")), "scheme, host and path are logged");
            Assert.IsFalse(log.Entries.Exists(e => e.Msg.Contains("SECRET123")), "query string (token) is never logged");
        }

        [Test]
        public void GiveUp_LogsWarn()
        {
            var log = new RecordingDebugger();
            var conn = new WsResilientConnection(sock, Policy(total: TimeSpan.FromSeconds(10)), sched, null, log, () => now, () => 0.5);
            Async.Run(() => conn.ConnectAsync("wss://x", new Dictionary<string, string>()));
            sock.ServerClose(1006);
            sock.FailConnects = true;
            now = now.AddSeconds(11);
            sched.FireOldest(1);
            SpinWait.SpinUntil(() => log.Entries.Exists(e => e.Msg.Contains("Giving up")), 2000);
            Assert.IsTrue(log.Entries.Exists(e => e.Level == LogLevel.Warn && e.Msg.Contains("Giving up")));
        }

        [Test]
        public void Jitter_StaysWithinFactor_AndNeverExceedsCap()
        {
            var p = Policy(jitter: 0.25);
            Assert.AreEqual(1.0, p.BackoffDelay(0).TotalSeconds, 1e-9, "BackoffDelay stays deterministic");
            Assert.AreEqual(0.75, p.JitteredBackoffDelay(0, () => 0.0).TotalSeconds, 1e-9);
            Assert.AreEqual(1.0, p.JitteredBackoffDelay(0, () => 0.5).TotalSeconds, 1e-9);
            Assert.AreEqual(1.25, p.JitteredBackoffDelay(0, () => 1.0).TotalSeconds, 1e-9);
            Assert.AreEqual(30.0, p.JitteredBackoffDelay(10, () => 1.0).TotalSeconds, 1e-9, "capped at MaxDelay");
            Assert.AreEqual(1.0, Policy(jitter: 0).JitteredBackoffDelay(0, () => 1.0).TotalSeconds, 1e-9, "jitter 0 = off");
        }

        [Test]
        public void ThrowingMessageListener_IsReportedToErrorListeners()
        {
            var conn = Make(Policy());
            var errors = new List<Exception>();
            conn.AddErrorListener("e", errors.Add);
            conn.AddMessageListener("m", _ => throw new FormatException("bad frame"));
            conn.AddMessageListener("ok", _ => { });
            Async.Run(() => conn.ConnectAsync("wss://x", new Dictionary<string, string>()));

            sock.Push("garbage");

            Assert.AreEqual(1, errors.Count, "decode failure must surface, not vanish");
            Assert.IsInstanceOf<FormatException>(errors[0]);
        }

        [Test]
        public void OnReconnectAttempt_CarriesAttemptAndNextDelay()
        {
            var conn = Make(Policy());
            var seen = new List<WsReconnectAttempt>();
            conn.OnReconnectAttempt.Subscribe(seen.Add);
            Async.Run(() => conn.ConnectAsync("wss://x", new Dictionary<string, string>()));

            sock.ServerClose(1006);
            Assert.AreEqual(1, seen.Count);
            Assert.AreEqual(1, seen[0].Attempt);
            Assert.AreEqual(1.0, seen[0].NextDelay.TotalSeconds, 1e-9);

            sock.FailConnects = true;
            sched.FireOldest(1);
            SpinWait.SpinUntil(() => seen.Count == 2, 2000);
            Assert.AreEqual(2, seen[1].Attempt);
            Assert.AreEqual(2.0, seen[1].NextDelay.TotalSeconds, 1e-9);
        }

        [Test]
        public void OnReconnected_FiresAfterASuccessfulReconnect_NotAfterTheFirstConnect()
        {
            var conn = Make(Policy());
            var reconnected = 0;
            conn.OnReconnected.Subscribe(_ => reconnected++);
            Async.Run(() => conn.ConnectAsync("wss://x", new Dictionary<string, string>()));
            Assert.AreEqual(0, reconnected, "first connect is not a reconnect");

            sock.ServerClose(1006);
            sched.FireOldest(1);
            SpinWait.SpinUntil(() => reconnected == 1, 2000);
            Assert.AreEqual(1, reconnected);
        }

        [Test]
        public void OnGaveUp_FiresOncePerOutage_WhenTheTotalTimeoutIsReached()
        {
            var conn = Make(Policy(total: TimeSpan.FromSeconds(10)));
            var gaveUp = 0;
            var closed = 0;
            conn.OnGaveUp.Subscribe(_ => gaveUp++);
            conn.AddCloseListener("t", _ => closed++);
            Async.Run(() => conn.ConnectAsync("wss://x", new Dictionary<string, string>()));

            sock.ServerClose(1006);
            sock.FailConnects = true;
            now = now.AddSeconds(11);
            sched.FireOldest(1);
            SpinWait.SpinUntil(() => gaveUp == 1, 2000);

            Assert.AreEqual(1, gaveUp);
            Assert.AreEqual(1, closed, "close listeners run before the give-up event");
        }

        [Test]
        public void OnGaveUp_FiresWhenThePolicyDoesNotRetryTheCloseCode()
        {
            var policy = new WsReconnectPolicy(TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(30), 10, new[] { 4001 }, TimeSpan.Zero,
                null, null, TimeSpan.Zero);
            var conn = Make(policy);
            var gaveUp = 0;
            conn.OnGaveUp.Subscribe(_ => gaveUp++);
            Async.Run(() => conn.ConnectAsync("wss://x", new Dictionary<string, string>()));

            sock.ServerClose(4001);

            Assert.AreEqual(1, gaveUp);
            Assert.AreEqual(0, sched.Once.Count, "nothing is scheduled after giving up");
        }

        [Test]
        public void OnGaveUp_DoesNotFireOnAnExplicitClose()
        {
            var conn = Make(Policy());
            var gaveUp = 0;
            conn.OnGaveUp.Subscribe(_ => gaveUp++);
            Async.Run(() => conn.ConnectAsync("wss://x", new Dictionary<string, string>()));
            Async.Run(() => conn.CloseAsync());
            Assert.AreEqual(0, gaveUp);
        }

        [Test]
        public void TotalTimeout_GivesUpAndFiresClose()
        {
            var conn = Make(Policy(total: TimeSpan.FromSeconds(10)));
            WsCloseInfo? closed = null;
            conn.AddCloseListener("t", c => closed = c);
            Async.Run(() => conn.ConnectAsync("wss://x", new Dictionary<string, string>()));

            sock.ServerClose(1006);
            sock.FailConnects = true;
            now = now.AddSeconds(4);
            sched.FireOldest(1);                       // fails, still within 10 s: next attempt scheduled
            Assert.IsNull(closed);
            now = now.AddSeconds(7);                   // 11 s since the drop
            sched.FireOldest(0);                       // fails again: total timeout reached
            SpinWait.SpinUntil(() => closed != null, 2000);
            Assert.IsNotNull(closed, "gave up after the total timeout");
            Assert.AreEqual(0, sched.Once.Count);
        }

        [Test]
        public void TotalTimeout_ZeroIsRejected()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => Policy(total: TimeSpan.Zero));
            Assert.Throws<ArgumentOutOfRangeException>(() => Policy(total: TimeSpan.FromSeconds(-1)));
        }

        [Test]
        public void MaxAttempts_BelowOneIsRejected()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new WsReconnectPolicy(TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(30), 0, new int[0], TimeSpan.Zero));
            Assert.Throws<ArgumentOutOfRangeException>(() => new WsReconnectPolicy(TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(30), -1, new int[0], TimeSpan.Zero));
        }

        [Test]
        public void TotalTimeout_GivesUpAfterSixtySecondsByDefault()
        {
            var conn = Make(new WsReconnectPolicy(TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(30), 10, new int[0], TimeSpan.Zero));
            WsCloseInfo? closed = null;
            conn.AddCloseListener("t", c => closed = c);
            Async.Run(() => conn.ConnectAsync("wss://x", new Dictionary<string, string>()));
            sock.ServerClose(1006);
            sock.FailConnects = true;
            now = now.AddSeconds(61);
            sched.FireOldest(1);
            SpinWait.SpinUntil(() => closed != null, 2000);
            Assert.IsNotNull(closed, "default total reconnect time is 60 s");
            Assert.AreEqual(0, sched.Once.Count);
        }

        [Test]
        public void MassiveOutage_FiresOncePerOutage_AndResetsAfterReconnect()
        {
            // the outage runs for 200 s here: a long total keeps the total reconnect time (default 60 s) out of the way
            var conn = Make(Policy(total: TimeSpan.FromHours(1), outage: TimeSpan.FromSeconds(60)));
            var fired = new List<WsMassiveOutage>();
            conn.OnMassiveOutage.Subscribe(fired.Add);
            Async.Run(() => conn.ConnectAsync("wss://x", new Dictionary<string, string>()));

            sock.ServerClose(1006);
            sock.FailConnects = true;
            now = now.AddSeconds(30);
            sched.FireOldest(1);
            Assert.AreEqual(0, fired.Count, "below threshold");
            now = now.AddSeconds(31);                  // 61 s down
            sched.FireOldest(1);
            Assert.AreEqual(1, fired.Count);
            Assert.GreaterOrEqual(fired[0].Disconnected.TotalSeconds, 60);
            now = now.AddSeconds(100);
            sched.FireOldest(1);
            Assert.AreEqual(1, fired.Count, "fires once per outage");

            sock.FailConnects = false;                 // recover
            sched.FireOldest(0);
            SpinWait.SpinUntil(() => sock.ConnectCount == 2, 2000);
            sock.ServerClose(1006);                    // new outage
            sock.FailConnects = true;
            now = now.AddSeconds(61);
            sched.FireOldest(1);
            Assert.AreEqual(2, fired.Count, "re-armed after reconnect");
        }

        [Test]
        public void ReconnectDelay_IsClampedToTheMassiveOutageDeadline()
        {
            var conn = Make(Policy(outage: TimeSpan.FromSeconds(3)));
            var seen = new List<WsReconnectAttempt>();
            conn.OnReconnectAttempt.Subscribe(seen.Add);
            Async.Run(() => conn.ConnectAsync("wss://x", new Dictionary<string, string>()));
            sock.ServerClose(1006);
            sock.FailConnects = true;
            now = now.AddSeconds(1);
            sched.FireOldest(1);                       // next backoff would be 2 s, deadline is 2 s away
            SpinWait.SpinUntil(() => seen.Count == 2, 2000);
            Assert.LessOrEqual(seen[1].NextDelay.TotalSeconds, 2.0 + 1e-9);
        }

        private static SdkSettings Load(Dictionary<string, string> env)
            => SettingsLoader.Load(new SettingsLoadOptions
            {
                SearchDirs = new List<string>(),
                ReadFile = _ => null,
                GetEnv = n => env.TryGetValue(n, out var v) ? v : null,
                Args = new string[0],
                Validate = false,
            });

        [Test]
        public void Policies_ApplyTotalTimeoutAndOutageThresholdSettings()
        {
            var s = Load(new Dictionary<string, string>
            {
                ["AB_WS_RECONNECT_TOTAL_TIMEOUT_SECS"] = "90",
                ["AB_WS_MASSIVE_OUTAGE_THRESHOLD_SECS"] = "20",
            });
            Assert.AreEqual(90, WsReconnectPolicies.ClientDefault(s).TotalTimeout.TotalSeconds);
            Assert.AreEqual(20, WsReconnectPolicies.ClientDefault(s).MassiveOutageThreshold.TotalSeconds);
            Assert.AreEqual(90, WsReconnectPolicies.ServerDefault(s).TotalTimeout.TotalSeconds);
        }

        [Test]
        public void Policies_DefaultsWhenNothingConfigured()
        {
            var p = WsReconnectPolicies.ClientDefault(Load(new Dictionary<string, string>()));
            Assert.AreEqual(TimeSpan.FromSeconds(60), p.TotalTimeout, "default 60 s");
            Assert.AreEqual(10, p.MaxAttempts, "default 10 attempts");
            Assert.AreEqual(30, p.MassiveOutageThreshold.TotalSeconds);
            Assert.AreEqual(0.25, p.JitterFactor, 1e-9);
        }
    }
}
