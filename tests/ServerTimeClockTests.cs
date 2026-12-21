// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// com.AccelByte.SDKv2/Tests/EditMode/ServerTimeClockTests.cs
using System;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using AccelByte.SDK;

namespace AccelByte.SDK.Tests.EditMode
{
    [TestFixture]
    public class ServerTimeClockTests
    {
        [Test]
        public void NoOpServerTimeClock_AlwaysReturnsUtcNow()
        {
            var clock = new NoOpServerTimeClock();
            var before = DateTime.UtcNow;
            var result = clock.Now();
            var after  = DateTime.UtcNow;

            Assert.GreaterOrEqual(result, before);
            Assert.LessOrEqual(result, after);
        }

        [Test]
        public void NoOpServerTimeClock_IsSyncedAlwaysFalse()
        {
            var clock = new NoOpServerTimeClock();
            Assert.IsFalse(clock.IsSynced);
            Assert.IsNull(clock.LastSyncedAt);
        }

        [Test]
        public void NoOpServerTimeClock_SyncAsyncReturnsUtcNow()
        {
            var clock = new NoOpServerTimeClock();
            var before = DateTime.UtcNow;
            var result = Async.Run(() => clock.SyncAsync(CancellationToken.None));
            var after  = DateTime.UtcNow;

            Assert.GreaterOrEqual(result, before);
            Assert.LessOrEqual(result, after);
        }

        // ── helpers used by DefaultServerTimeClock tests ──────────────────────────

        private static IHttpClient MakeTimeClient(string isoTime, int statusCode = 200)
        {
            return new RoutingHttpClient(new System.Collections.Generic.Dictionary<string, System.Func<HttpRequest, HttpResponse>>
            {
                ["/basic/v1/public/misc/time"] = _ => new HttpResponse
                {
                    StatusCode = statusCode,
                    Body = statusCode == 200
                        ? System.Text.Encoding.UTF8.GetBytes($"{{\"currentTime\":\"{isoTime}\"}}")
                        : System.Text.Encoding.UTF8.GetBytes("{\"errorCode\":500,\"errorMessage\":\"error\"}")
                }
            });
        }

        private static AccelByteInstance MakeSdk(IHttpClient http)
            => new AccelByteInstance(
                new AccelByteConfig()
                    .WithBaseURL("https://example.com")
                    .WithClientID("cid")
                    .WithNamespace("testns")
                    .WithHttpClient(http)
            );

        // ── DefaultServerTimeClock tests ──────────────────────────────────────────

        [Test]
        public void Now_BeforeSync_ReturnsUtcNow()
        {
            var http  = MakeTimeClient("2025-01-15T10:00:00.000Z");
            var sdk   = MakeSdk(http);
            var clock = new DefaultServerTimeClock(sdk.HttpClient, sdk.Config, sdk.Debugger);

            var before = DateTime.UtcNow;
            var result = clock.Now();
            var after  = DateTime.UtcNow;

            Assert.IsFalse(clock.IsSynced);
            Assert.GreaterOrEqual(result, before);
            Assert.LessOrEqual(result, after);
        }

        [Test]
        public void Now_UnsyncedRepeatedCalls_WarnsExactlyOnce()
        {
            var warningLog = new System.Collections.Generic.List<string>();
            var http  = MakeTimeClient("", statusCode: 500); // sync keeps failing, stays unsynced
            var sdk   = new AccelByteInstance(
                new AccelByteConfig()
                    .WithBaseURL("https://example.com")
                    .WithClientID("cid")
                    .WithNamespace("testns")
                    .WithHttpClient(http)
                    .WithDebugger(new CapturingDebugger(warningLog))
            );
            var clock = new DefaultServerTimeClock(sdk.HttpClient, sdk.Config, sdk.Debugger);

            clock.Now();
            clock.Now();
            clock.Now();

            Assert.AreEqual(1, CountUnsyncedWarnings(warningLog));
        }

        [Test]
        public void Now_AfterSync_DoesNotEmitUnsyncedWarning()
        {
            var warningLog = new System.Collections.Generic.List<string>();
            var http  = MakeTimeClient("2025-01-15T10:00:00.000Z");
            var sdk   = new AccelByteInstance(
                new AccelByteConfig()
                    .WithBaseURL("https://example.com")
                    .WithClientID("cid")
                    .WithNamespace("testns")
                    .WithHttpClient(http)
                    .WithDebugger(new CapturingDebugger(warningLog))
            );
            var clock = new DefaultServerTimeClock(sdk.HttpClient, sdk.Config, sdk.Debugger);

            clock.Now(); // unsynced: exactly one warning
            Async.RunOffContext(async () => await clock.SyncAsync());
            clock.Now();
            clock.Now();

            Assert.IsTrue(clock.IsSynced);
            Assert.AreEqual(1, CountUnsyncedWarnings(warningLog), "No further unsynced warnings once synced");
        }

        private static int CountUnsyncedWarnings(System.Collections.Generic.List<string> log)
        {
            int n = 0;
            foreach (var m in log)
                if (m == "Server time not synced — telemetry timestamps and TOTP will be inaccurate") n++;
            return n;
        }

        [Test]
        public void SyncAsync_SetsIsSyncedTrue()
        {
            var http  = MakeTimeClient("2025-01-15T10:00:00.000Z");
            var sdk   = MakeSdk(http);
            var clock = new DefaultServerTimeClock(sdk.HttpClient, sdk.Config, sdk.Debugger);

            Async.RunOffContext(async () => await clock.SyncAsync());

            Assert.IsTrue(clock.IsSynced);
            Assert.IsNotNull(clock.LastSyncedAt);
        }

        [Test]
        public void SyncAsync_ParsesCurrentTimeFromResponse()
        {
            var expectedTime = new DateTime(2025, 1, 15, 10, 0, 0, DateTimeKind.Utc);
            var http  = MakeTimeClient("2025-01-15T10:00:00.000Z");
            var sdk   = MakeSdk(http);
            var clock = new DefaultServerTimeClock(sdk.HttpClient, sdk.Config, sdk.Debugger);

            Async.RunOffContext(async () => await clock.SyncAsync());

            // Now() should be at or after expectedTime (stopwatch adds small elapsed)
            Assert.GreaterOrEqual(clock.Now(), expectedTime);
            Assert.Less(clock.Now(), expectedTime.AddSeconds(5));
        }

        [Test]
        public void Now_AfterSync_ReturnsServerCorrectedTime()
        {
            // Server time is far in the future — proves we're not just returning UtcNow
            var serverTime = new DateTime(2030, 6, 15, 12, 0, 0, DateTimeKind.Utc);
            var http  = MakeTimeClient("2030-06-15T12:00:00.000Z");
            var sdk   = MakeSdk(http);
            var clock = new DefaultServerTimeClock(sdk.HttpClient, sdk.Config, sdk.Debugger);

            Async.RunOffContext(async () => await clock.SyncAsync());

            var result = clock.Now();
            Assert.GreaterOrEqual(result, serverTime);
            Assert.Less(result, serverTime.AddSeconds(5)); // within 5s of sync
        }

        [Test]
        public void Now_DriftTracking_ElapsedAdded()
        {
            var serverTime = new DateTime(2030, 6, 15, 12, 0, 0, DateTimeKind.Utc);
            var http  = MakeTimeClient("2030-06-15T12:00:00.000Z");
            var sdk   = MakeSdk(http);
            var clock = new DefaultServerTimeClock(sdk.HttpClient, sdk.Config, sdk.Debugger);

            Async.RunOffContext(async () => await clock.SyncAsync());

            // Wait 100ms and verify elapsed time is reflected.
            // Use 100ms sleep with a 40ms lower bound to absorb OS scheduler jitter
            // (Thread.Sleep(N) may wake up slightly before N ms have elapsed).
            System.Threading.Thread.Sleep(100);
            var result = clock.Now();

            Assert.GreaterOrEqual(result, serverTime.AddMilliseconds(40));
            Assert.Less(result, serverTime.AddSeconds(2));
        }

        [Test]
        public void SyncAsync_ConcurrentCalls_OnlyOneNetworkRequest()
        {
            int callCount = 0;
            var innerHttp = MakeTimeClient("2025-01-15T10:00:00.000Z");
            var countingHttp = new CountingHttpClient(innerHttp, () => System.Threading.Interlocked.Increment(ref callCount));
            var sdk   = MakeSdk(countingHttp);
            var clock = new DefaultServerTimeClock(sdk.HttpClient, sdk.Config, sdk.Debugger);

            Async.RunOffContext(async () =>
            {
                var t1 = clock.SyncAsync();
                var t2 = clock.SyncAsync();
                await System.Threading.Tasks.Task.WhenAll(t1, t2);
            });

            Assert.AreEqual(1, callCount, "Only one network request should have been made");
        }

        [Test]
        public void SyncAsync_WithinTTL_SkipsNetworkCall()
        {
            int callCount = 0;
            var innerHttp = MakeTimeClient("2025-01-15T10:00:00.000Z");
            var countingHttp = new CountingHttpClient(innerHttp, () => System.Threading.Interlocked.Increment(ref callCount));
            var sdk   = MakeSdk(countingHttp);
            var clock = new DefaultServerTimeClock(sdk.HttpClient, sdk.Config, sdk.Debugger);

            // First sync
            Async.RunOffContext(async () => await clock.SyncAsync());
            Assert.AreEqual(1, callCount);

            // Second sync immediately after — should skip (within TTL)
            Async.RunOffContext(async () => await clock.SyncAsync());
            Assert.AreEqual(1, callCount, "Second call within TTL should skip network");
        }

        [Test]
        public void SyncAsync_FireAndForget_ServerReturns500_LogsWarningDoesNotThrow()
        {
            var warningLog = new System.Collections.Generic.List<string>();
            var capturingDebugger = new CapturingDebugger(warningLog);
            var http  = MakeTimeClient("", statusCode: 500);
            var sdk   = new AccelByteInstance(
                new AccelByteConfig()
                    .WithBaseURL("https://example.com")
                    .WithClientID("cid")
                    .WithNamespace("testns")
                    .WithHttpClient(http)
                    .WithDebugger(capturingDebugger)
            );
            var clock = new DefaultServerTimeClock(sdk.HttpClient, sdk.Config, sdk.Debugger);

            // Fire-and-forget path — use internal method that swallows
            Assert.DoesNotThrow(() =>
                Async.RunOffContext(async () => await clock.SyncInternalAsync(rethrowOnFailure: false))
            );

            Assert.IsFalse(clock.IsSynced);
            Assert.IsTrue(warningLog.Count > 0, "Expected a warning to be logged");
            StringAssert.Contains("sync failed", warningLog[0].ToLowerInvariant());
        }

        [Test]
        public void SyncAsync_ExplicitAwait_ServerReturns500_Rethrows()
        {
            var http  = MakeTimeClient("", statusCode: 500);
            var sdk   = MakeSdk(http);
            var clock = new DefaultServerTimeClock(sdk.HttpClient, sdk.Config, sdk.Debugger);

            Assert.Throws<AccelByteServiceException>(() =>
                Async.RunOffContext(async () => await clock.SyncAsync())
            );

            Assert.IsFalse(clock.IsSynced);
        }

        [Test]
        public void SyncAsync_AfterTTL_RefetchesServerTime()
        {
            int callCount = 0;
            var innerHttp = MakeTimeClient("2025-01-15T10:00:00.000Z");
            var countingHttp = new CountingHttpClient(innerHttp,
                () => System.Threading.Interlocked.Increment(ref callCount));
            var sdk = MakeSdk(countingHttp);

            // Use a subclass with a 1ms TTL so re-sync fires immediately
            var clock = new TinyTtlServerTimeClock(sdk.HttpClient, sdk.Config, sdk.Debugger);

            Async.RunOffContext(async () => await clock.SyncAsync());
            Assert.AreEqual(1, callCount);

            // Small delay to ensure TTL has expired (TTL is 1ms in subclass)
            System.Threading.Thread.Sleep(5);

            // Second sync — TTL expired, should re-fetch
            Async.RunOffContext(async () => await clock.SyncAsync());
            Assert.AreEqual(2, callCount, "Re-sync should have fired after TTL expiry");
        }

        // ── test infrastructure ───────────────────────────────────────────────────

        private class RoutingHttpClient : IHttpClient
        {
            private readonly System.Collections.Generic.Dictionary<string, System.Func<HttpRequest, HttpResponse>> _routes;
            public RoutingHttpClient(System.Collections.Generic.Dictionary<string, System.Func<HttpRequest, HttpResponse>> routes)
                => _routes = routes;

#pragma warning disable 67
            public event System.Action<HttpRequest, System.Exception> OnNetworkError;
            public event System.Action<HttpRequest, HttpResponse> OnServerError;
#pragma warning restore 67

            public System.Threading.Tasks.Task<HttpResponse> SendAsync(HttpRequest req, CancellationToken ct)
            {
                foreach (var kv in _routes)
                    if (req.URL.Contains(kv.Key))
                        return System.Threading.Tasks.Task.FromResult(kv.Value(req));
                return System.Threading.Tasks.Task.FromResult(new HttpResponse { StatusCode = 404, Body = new byte[0] });
            }
        }

        // Subclass with 1ms TTL for testing re-sync without waiting 1 hour
        private class TinyTtlServerTimeClock : DefaultServerTimeClock
        {
            public TinyTtlServerTimeClock(IHttpClient h, IConfigProvider c, IDebugger d)
                : base(h, c, d) { }

            protected override TimeSpan Ttl => TimeSpan.FromMilliseconds(1);
        }

        private class CapturingDebugger : IDebugger
        {
            private readonly System.Collections.Generic.List<string> _warnings;
            public CapturingDebugger(System.Collections.Generic.List<string> warnings) => _warnings = warnings;
            public void Trace(string msg, params LogField[] f) { }
            public void Debug(string msg, params LogField[] f) { }
            public void Info(string msg, params LogField[] f) { }
            public void Warn(string msg, params LogField[] f) => _warnings.Add(msg);
            public void Error(string msg, params LogField[] f) { }
            public void SetLevel(LogLevel level) { }
            public LogLevel Level() => LogLevel.Warn;
            public void EnableBodyLogging(bool enable) { }
            public bool IsBodyLoggingEnabled() => false;
        }
    }
}
