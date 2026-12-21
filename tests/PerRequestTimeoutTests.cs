// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Reflection;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using AccelByte.SDK;

namespace AccelByte.SDK.Tests.EditMode
{
    public class PerRequestTimeoutTests
    {
        // Answers 200 after Delay; honors the token, so a timeout or caller cancel interrupts it like a real transport.
        private class SlowHandler : HttpMessageHandler
        {
            public TimeSpan Delay { get; set; }
            public int Calls;

            protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
            {
                Interlocked.Increment(ref Calls);
                await Task.Delay(Delay, ct).ConfigureAwait(false);
                return new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(new byte[0]) };
            }
        }

        private const string Url = "https://x.example.com/a";

        private static HttpRequestBuilder Builder(IHttpClient http, IHttpRetry retry = null)
        {
            var b = new HttpRequestBuilder(http, new StubCredentialManager());
            if (retry != null) b.WithRetry(retry);
            return b;
        }

        private static ExponentialRetry Fast() => new ExponentialRetry(3, 1, 5, 2.0, 0.25);

        private static ErrorKind KindOf(Exception ex) => ErrorContext.Of(ex).Kind;

        [Test]
        public void WithTimeout_SlowStub_FailsWithTimeoutKind()
        {
            var handler = new SlowHandler { Delay = TimeSpan.FromSeconds(5) };
            var http = new DefaultHttpClient(handler, TimeSpan.FromSeconds(30));
            var ex = Assert.Throws<TaskCanceledException>(() =>
                Async.Run(() => Builder(http).Get(Url).WithTimeout(TimeSpan.FromMilliseconds(50)).ExecuteAsync(CancellationToken.None)));
            Assert.AreEqual(ErrorKind.Timeout, KindOf(ex));
            Assert.IsInstanceOf<TimeoutException>(ex.InnerException);
            Assert.AreEqual(1, handler.Calls);
        }

        [Test]
        public void WithTimeout_Retried_GetsFullTimeoutPerAttempt()
        {
            var handler = new SlowHandler { Delay = TimeSpan.FromSeconds(5) };
            var http = new DefaultHttpClient(handler, TimeSpan.FromSeconds(30));
            var sw = Stopwatch.StartNew();
            var ex = Assert.Throws<TaskCanceledException>(() =>
                Async.Run(() => Builder(http, Fast()).Get(Url).WithTimeout(TimeSpan.FromMilliseconds(50)).ExecuteAsync(CancellationToken.None)));
            sw.Stop();
            Assert.AreEqual(ErrorKind.Timeout, KindOf(ex));
            Assert.AreEqual(4, handler.Calls, "first try + 3 retries, each timed out");
            // Each attempt waited its own 50 ms: the total is at least 4 x 50 ms, not one shared 50 ms.
            Assert.GreaterOrEqual(sw.ElapsedMilliseconds, 190);
            Assert.Less(sw.ElapsedMilliseconds, 5000);
        }

        [Test]
        public void WithTimeout_CallerCancel_StaysCancelled()
        {
            var handler = new SlowHandler { Delay = TimeSpan.FromSeconds(5) };
            var http = new DefaultHttpClient(handler, TimeSpan.FromSeconds(30));
            var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(50));
            var ex = Assert.CatchAsync<OperationCanceledException>(() =>
                Builder(http).Get(Url).WithTimeout(TimeSpan.FromSeconds(10)).ExecuteAsync(cts.Token));
            Assert.AreEqual(ErrorKind.Cancelled, KindOf(ex));
            Assert.IsNull(ex.InnerException as TimeoutException);
            Assert.AreEqual(1, handler.Calls);
        }

        [Test]
        public void WithTimeout_LongerThanInstanceDefault_OverridesIt()
        {
            // Instance default 50 ms; the request needs 200 ms and asks for 2 s: it must succeed.
            var handler = new SlowHandler { Delay = TimeSpan.FromMilliseconds(200) };
            var http = new DefaultHttpClient(handler, TimeSpan.FromMilliseconds(50));
            var resp = Async.Run(() => Builder(http).Get(Url).WithTimeout(TimeSpan.FromSeconds(2)).ExecuteAsync(CancellationToken.None));
            Assert.AreEqual(200, resp.StatusCode);
        }

        [Test]
        public void NoWithTimeout_KeepsInstanceDefault_Timeout()
        {
            var handler = new SlowHandler { Delay = TimeSpan.FromSeconds(5) };
            var http = new DefaultHttpClient(handler, TimeSpan.FromMilliseconds(50));
            var ex = Assert.Throws<TaskCanceledException>(() =>
                Async.Run(() => Builder(http).Get(Url).ExecuteAsync(CancellationToken.None)));
            Assert.AreEqual(ErrorKind.Timeout, KindOf(ex));
            Assert.AreEqual(1, handler.Calls);
        }

        [Test]
        public void NoWithTimeout_FastResponse_Succeeds()
        {
            var handler = new SlowHandler { Delay = TimeSpan.Zero };
            var http = new DefaultHttpClient(handler, TimeSpan.FromSeconds(30));
            var resp = Async.Run(() => Builder(http).Get(Url).ExecuteAsync(CancellationToken.None));
            Assert.AreEqual(200, resp.StatusCode);
        }

        [Test]
        public void WithTimeout_ZeroOrNegative_Throws()
        {
            var b = Builder(new StubHttpClient());
            Assert.Throws<ArgumentOutOfRangeException>(() => b.WithTimeout(TimeSpan.Zero));
            Assert.Throws<ArgumentOutOfRangeException>(() => b.WithTimeout(TimeSpan.FromMilliseconds(-1)));
        }

        [Test]
        public void WithTimeout_SetsHttpRequestTimeout()
        {
            var stub = new StubHttpClient();
            Async.Run(() => Builder(stub).Get(Url).WithTimeout(TimeSpan.FromSeconds(7)).ExecuteAsync(CancellationToken.None));
            Assert.AreEqual(TimeSpan.FromSeconds(7), stub.LastRequest.Timeout);
        }

        // Records Warn calls; everything else is ignored.
        private class WarnCapture : IDebugger
        {
            public readonly List<string> Warns = new List<string>();
            public void Trace(string msg, params LogField[] fields) { }
            public void Debug(string msg, params LogField[] fields) { }
            public void Info(string msg, params LogField[] fields) { }
            public void Warn(string msg, params LogField[] fields) => Warns.Add(msg);
            public void Error(string msg, params LogField[] fields) { }
            public void SetLevel(LogLevel level) { }
            public LogLevel Level() => LogLevel.Trace;
            public void EnableBodyLogging(bool enable) { }
            public bool IsBodyLoggingEnabled() => false;
        }

        [Test]
        public void InstanceTimeout_EnforcedByCts_NotByHttpClientTimeout()
        {
            var handler = new SlowHandler { Delay = TimeSpan.FromSeconds(5) };
            var http = new DefaultHttpClient(handler, TimeSpan.FromMilliseconds(50));
            // The SDK-created System.Net.Http.HttpClient has no timeout of its own: the 50 ms limit is the CTS.
            var inner = (HttpClient)typeof(DefaultHttpClient)
                .GetField("client", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(http);
            Assert.AreEqual(System.Threading.Timeout.InfiniteTimeSpan, inner.Timeout);

            var sw = Stopwatch.StartNew();
            var ex = Assert.Throws<TaskCanceledException>(() =>
                Async.Run(() => Builder(http).Get(Url).ExecuteAsync(CancellationToken.None)));
            sw.Stop();
            Assert.AreEqual(ErrorKind.Timeout, KindOf(ex));
            Assert.IsInstanceOf<TimeoutException>(ex.InnerException);
            Assert.Less(sw.ElapsedMilliseconds, 2000);
        }

        [Test]
        public void InjectedFiniteTimeout_LogsOneWarn_AtConstruction_AndLeavesClientUnchanged()
        {
            var handler = new SlowHandler { Delay = TimeSpan.Zero };
            var sys = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(30) };
            var warn = new WarnCapture();
            var http = new DefaultHttpClient(sys, warn);

            Assert.AreEqual(1, warn.Warns.Count);
            StringAssert.Contains("30", warn.Warns[0]);
            StringAssert.Contains("http_timeout_secs", warn.Warns[0]);
            StringAssert.Contains("Timeout.InfiniteTimeSpan", warn.Warns[0]);
            Assert.AreEqual(TimeSpan.FromSeconds(30), sys.Timeout, "injected client must not be mutated");

            Async.Run(() => Builder(http).Get(Url).ExecuteAsync(CancellationToken.None));
            Assert.AreEqual(1, warn.Warns.Count, "one Warn only, not per request");
        }

        [Test]
        public void InjectedInfiniteClient_WithExplicitTimeout_AppliesThatTimeout()
        {
            // The overload that takes the instance timeout: an infinite injected client is bounded by it.
            var handler = new SlowHandler { Delay = TimeSpan.FromMilliseconds(600) };
            var sys = new HttpClient(handler) { Timeout = System.Threading.Timeout.InfiniteTimeSpan };
            var warn = new WarnCapture();
            var http = new DefaultHttpClient(sys, TimeSpan.FromMilliseconds(100), warn);
            Assert.AreEqual(0, warn.Warns.Count);
            var sw = System.Diagnostics.Stopwatch.StartNew();
            var ex = Assert.Throws<TaskCanceledException>(() => Async.Run(() => Builder(http).Get(Url).ExecuteAsync(CancellationToken.None)));
            sw.Stop();
            Assert.AreEqual(ErrorKind.Timeout, KindOf(ex));
            Assert.Less(sw.ElapsedMilliseconds, 550, "the explicit 100 ms timeout must end the attempt, not the 600 ms handler delay");
        }

        [Test]
        public void InjectedInfiniteTimeout_NoWarn()
        {
            var handler = new SlowHandler { Delay = TimeSpan.Zero };
            var sys = new HttpClient(handler) { Timeout = System.Threading.Timeout.InfiniteTimeSpan };
            var warn = new WarnCapture();
            var http = new DefaultHttpClient(sys, warn);
            Assert.AreEqual(0, warn.Warns.Count);
            var resp = Async.Run(() => Builder(http).Get(Url).ExecuteAsync(CancellationToken.None));
            Assert.AreEqual(200, resp.StatusCode);
        }
    }
}
