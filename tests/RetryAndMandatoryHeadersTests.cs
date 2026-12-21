// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using AccelByte.SDK;

namespace AccelByte.SDK.Tests.EditMode
{
    public class RetryAndMandatoryHeadersTests
    {
        private class ScriptedHttpClient : IHttpClient
        {
            private readonly Queue<object> script = new Queue<object>();
            public List<HttpRequest> Requests { get; } = new List<HttpRequest>();
            public List<Dictionary<string, string>> HeaderSnapshots { get; } = new List<Dictionary<string, string>>();
            public object Fallback { get; set; } = new HttpResponse { StatusCode = 200, Body = new byte[0] };

            public event Action<HttpRequest, Exception> OnNetworkError;
            public event Action<HttpRequest, HttpResponse> OnServerError;

            public ScriptedHttpClient Then(int status) { script.Enqueue(new HttpResponse { StatusCode = status, Body = new byte[0] }); return this; }
            public ScriptedHttpClient Then(Exception ex) { script.Enqueue(ex); return this; }

            public Task<HttpResponse> SendAsync(HttpRequest req, CancellationToken ct)
            {
                Requests.Add(req);
                HeaderSnapshots.Add(new Dictionary<string, string>(req.Headers));
                var next = script.Count > 0 ? script.Dequeue() : Fallback;
                if (next is Exception ex) throw ex;
                return Task.FromResult((HttpResponse)next);
            }
        }

        private static HttpRequestBuilder Builder(ScriptedHttpClient http, IHttpRetry retry = null)
        {
            var b = new HttpRequestBuilder(http, new StubCredentialManager());
            if (retry != null) b.WithRetry(retry);
            return b;
        }

        private static ExponentialRetry Fast() => new ExponentialRetry(3, 1, 5, 2.0, 0.25);
        private static readonly CancellationToken None = CancellationToken.None;

        private static SettingsLoadOptions Opts(string json)
        {
            return new SettingsLoadOptions
            {
                SearchDirs = new List<string> { "/work" },
                ReadFile = p => p.Replace('\\', '/') == "/work/accelbyte_sdk_config.json" ? json : null,
                GetEnv = n => null,
                Args = new string[0],
                Validate = false,
            };
        }

        private static AccelByteInstance NewInstance(IHttpClient http, string extraJson = "")
        {
            var cfg = AccelByteConfig.FromSettings(Opts("{\"base_url\":\"https://test.accelbyte.io\"" + extraJson + "}")).WithHttpClient(http);
            return new AccelByteInstance(cfg);
        }

        // -- retry policy injected at construction ------------------------------------------

        private class CountingRetry : IHttpRetry
        {
            private readonly int maxRetries;
            public int Calls;
            public CountingRetry(int maxRetries) { this.maxRetries = maxRetries; }
            public (bool retry, TimeSpan delay) ShouldRetry(HttpRequest req, int attempt, HttpResponse resp, Exception err)
            {
                Calls++;
                return (attempt <= maxRetries, TimeSpan.Zero);
            }
        }

        private static AccelByteInstance NewInstanceWithRetry(IHttpClient http, IHttpRetry retry, string extraJson = "")
        {
            var cfg = AccelByteConfig.FromSettings(Opts("{\"base_url\":\"https://test.accelbyte.io\"" + extraJson + "}"))
                .WithHttpClient(http)
                .WithHttpRetry(retry);
            return new AccelByteInstance(cfg);
        }

        [Test]
        public void WithHttpRetry_ReplacesTheDefaultPolicy()
        {
            var http = new ScriptedHttpClient { Fallback = new HttpResponse { StatusCode = 503, Body = new byte[0] } };
            var policy = new CountingRetry(1);
            var sdk = NewInstanceWithRetry(http, policy);
            Async.Run(() => sdk.Raw().Get("https://x.example.com/a").ExecuteAsync(None));
            Assert.AreEqual(2, http.Requests.Count, "first try + 1 retry from the custom policy, not the default 3");
            Assert.AreEqual(2, policy.Calls);
        }

        [Test]
        public void WithHttpRetry_NoRetry_DisablesRetry()
        {
            var http = new ScriptedHttpClient { Fallback = new HttpResponse { StatusCode = 503, Body = new byte[0] } };
            var sdk = NewInstanceWithRetry(http, new NoRetry());
            Async.Run(() => sdk.Raw().Get("https://x.example.com/a").ExecuteAsync(None));
            Assert.AreEqual(1, http.Requests.Count);
        }

        [Test]
        public void WithHttpRetry_WinsOverHttpRetryMaxZero()
        {
            var http = new ScriptedHttpClient { Fallback = new HttpResponse { StatusCode = 503, Body = new byte[0] } };
            var sdk = NewInstanceWithRetry(http, new CountingRetry(2), ",\"http_retry_max\":0");
            Async.Run(() => sdk.Raw().Get("https://x.example.com/a").ExecuteAsync(None));
            Assert.AreEqual(3, http.Requests.Count, "an explicit policy is used even when the settings disable the default");
        }

        [Test]
        public void WithHttpRetry_Null_KeepsTheSettingsDefault()
        {
            var http = new ScriptedHttpClient { Fallback = new HttpResponse { StatusCode = 503, Body = new byte[0] } };
            var sdk = NewInstanceWithRetry(http, null);
            Async.Run(() => sdk.Raw().Get("https://x.example.com/a").ExecuteAsync(None));
            Assert.AreEqual(4, http.Requests.Count, "no policy given: default 3 retries stay");
        }

        [Test]
        public void PerRequestWithRetry_ReplacesTheInstancePolicy()
        {
            var http = new ScriptedHttpClient { Fallback = new HttpResponse { StatusCode = 503, Body = new byte[0] } };
            var sdk = NewInstanceWithRetry(http, new CountingRetry(5));
            Async.Run(() => sdk.Raw().Get("https://x.example.com/a").WithRetry(new NoRetry()).ExecuteAsync(None));
            Assert.AreEqual(1, http.Requests.Count);
        }

        // -- write gate: the loop enforces it, so no policy can retry a write without the request's opt-in ----

        [TestCase("POST")]
        [TestCase("PATCH")]
        [TestCase("PUT")]
        [TestCase("DELETE")]
        public void WriteGate_CustomPolicyCannotRetryAWriteWithoutOptIn(string method)
        {
            var http = new ScriptedHttpClient { Fallback = new HttpResponse { StatusCode = 503, Body = new byte[0] } };
            var policy = new CountingRetry(3);
            Async.Run(() => For(Builder(http, policy), method, "https://x.example.com/a").ExecuteAsync(None));
            Assert.AreEqual(1, http.Requests.Count, "one send, no retry");
            Assert.AreEqual(0, policy.Calls, "the loop never asks the policy about a gated write");
        }

        [TestCase("POST")]
        [TestCase("DELETE")]
        public void WriteGate_RequestOptInLetsACustomPolicyRetryAWrite(string method)
        {
            var http = new ScriptedHttpClient { Fallback = new HttpResponse { StatusCode = 503, Body = new byte[0] } };
            Async.Run(() => For(Builder(http, new CountingRetry(3)), method, "https://x.example.com/a").WithRetryNonIdempotent().ExecuteAsync(None));
            Assert.AreEqual(4, http.Requests.Count);
        }

        [Test]
        public void WriteGate_InstancePolicyCannotRetryAWriteWithoutOptIn()
        {
            var http = new ScriptedHttpClient { Fallback = new HttpResponse { StatusCode = 503, Body = new byte[0] } };
            var sdk = NewInstanceWithRetry(http, new CountingRetry(3));
            Async.Run(() => sdk.Raw().Post("https://x.example.com/a").ExecuteAsync(None));
            Assert.AreEqual(1, http.Requests.Count);
        }

        // -- retry ------------------------------------------------------------------------

        [Test]
        public void DefaultInstance_HasRetryInstalled_ThreeRetriesOnPersistent5xx()
        {
            var http = new ScriptedHttpClient { Fallback = new HttpResponse { StatusCode = 503, Body = new byte[0] } };
            var sdk = NewInstance(http);
            var resp = Async.Run(() => sdk.Raw().Get("https://x.example.com/a").ExecuteAsync(None));
            Assert.AreEqual(4, http.Requests.Count, "first try + 3 retries");
            Assert.AreEqual(503, resp.StatusCode);
        }

        [Test]
        public void DefaultInstance_RetryMaxZero_DisablesRetry()
        {
            var http = new ScriptedHttpClient { Fallback = new HttpResponse { StatusCode = 500, Body = new byte[0] } };
            var sdk = NewInstance(http, ",\"http_retry_max\":0");
            Async.Run(() => sdk.Raw().Get("https://x.example.com/a").ExecuteAsync(None));
            Assert.AreEqual(1, http.Requests.Count);
        }

        [Test]
        public void Retry_5xxThenSuccess_SucceedsOnThirdTry()
        {
            var http = new ScriptedHttpClient().Then(500).Then(502);
            var resp = Async.Run(() => Builder(http, Fast()).Get("https://x.example.com/a").ExecuteAsync(None));
            Assert.AreEqual(3, http.Requests.Count);
            Assert.AreEqual(200, resp.StatusCode);
        }

        [Test]
        public void Retry_TransportError_IsRetried()
        {
            var http = new ScriptedHttpClient().Then(new System.Net.Http.HttpRequestException("boom"));
            var resp = Async.Run(() => Builder(http, Fast()).Get("https://x.example.com/a").ExecuteAsync(None));
            Assert.AreEqual(2, http.Requests.Count);
            Assert.AreEqual(200, resp.StatusCode);
        }

        [TestCase(400)]
        [TestCase(401)]
        [TestCase(404)]
        [TestCase(429)]
        [TestCase(501)]
        public void Retry_NotRetriedFor(int status)
        {
            var http = new ScriptedHttpClient().Then(status);
            Async.Run(() => Builder(http, Fast()).Get("https://x.example.com/a").ExecuteAsync(None));
            Assert.AreEqual(1, http.Requests.Count);
        }

        private static HttpRequestBuilder For(HttpRequestBuilder b, string method, string url)
        {
            switch (method)
            {
                case "GET": return b.Get(url);
                case "PUT": return b.Put(url);
                case "DELETE": return b.Delete(url);
                case "POST": return b.Post(url);
                case "PATCH": return b.Patch(url);
                default: throw new ArgumentException(method);
            }
        }

        // The method gate is the loop's (HttpRequestBuilder), not the policy's: the policy classifies outcomes only.
        [TestCase("HEAD", true)]
        [TestCase("POST", false)]
        [TestCase("PATCH", false)]
        [TestCase("PUT", false)]
        [TestCase("DELETE", false)]
        public void Loop_MethodFilter(string method, bool expected)
        {
            var http = new ScriptedHttpClient { Fallback = new HttpResponse { StatusCode = 503, Body = new byte[0] } };
            Async.Run(() => (method == "HEAD" ? Builder(http, Fast()).Head("https://x.example.com/a") : For(Builder(http, Fast()), method, "https://x.example.com/a")).ExecuteAsync(None));
            Assert.AreEqual(expected, http.Requests.Count > 1);
        }

        [TestCase("GET")]


        public void Retry_IdempotentMethods_AreRetried(string method)
        {
            var http = new ScriptedHttpClient().Then(500);
            Async.Run(() => For(Builder(http, Fast()), method, "https://x.example.com/a").ExecuteAsync(None));
            Assert.AreEqual(2, http.Requests.Count);
        }

        [TestCase("PUT")]
        [TestCase("DELETE")]
        [TestCase("POST")]
        [TestCase("PATCH")]
        public void Retry_NonIdempotent_NotRetriedByDefault_RetriedWithOptIn(string method)
        {
            var http = new ScriptedHttpClient().Then(500);
            Async.Run(() => For(Builder(http, Fast()), method, "https://x.example.com/a").ExecuteAsync(None));
            Assert.AreEqual(1, http.Requests.Count, "no retry by default");

            var http2 = new ScriptedHttpClient().Then(500);
            var resp = Async.Run(() => For(Builder(http2, Fast()), method, "https://x.example.com/a").WithRetryNonIdempotent().ExecuteAsync(None));
            Assert.AreEqual(2, http2.Requests.Count, "retried with opt-in");
            Assert.AreEqual(200, resp.StatusCode);
        }

        [TestCase(500)]
        [TestCase(502)]
        [TestCase(503)]
        [TestCase(504)]
        public void Retry_EachRetryableStatus_IsRetriedToTheLimit(int status)
        {
            var http = new ScriptedHttpClient { Fallback = new HttpResponse { StatusCode = status, Body = new byte[0] } };
            var resp = Async.Run(() => Builder(http, Fast()).Get("https://x.example.com/a").ExecuteAsync(None));
            Assert.AreEqual(4, http.Requests.Count);
            Assert.AreEqual(status, resp.StatusCode);
        }

        [Test]
        public void Retry_408_IsNotRetried()
        {
            var http = new ScriptedHttpClient().Then(408);
            Async.Run(() => Builder(http, Fast()).Get("https://x.example.com/a").ExecuteAsync(None));
            Assert.AreEqual(1, http.Requests.Count);
        }

        [Test]
        public void Policy_DefaultDelaySequence_1s_2s_4s_WithinJitter()
        {
            var p = new ExponentialRetry();
            for (int i = 0; i < 200; i++)
            {
                Assert.That(p.ComputeDelay(1).TotalMilliseconds, Is.InRange(750.0, 1250.0));
                Assert.That(p.ComputeDelay(2).TotalMilliseconds, Is.InRange(1500.0, 2500.0));
                Assert.That(p.ComputeDelay(3).TotalMilliseconds, Is.InRange(3000.0, 5000.0));
                Assert.LessOrEqual(p.ComputeDelay(20).TotalMilliseconds, 30_000);
            }
        }

        [Test]
        public void Loop_MethodGate_IncludesOptions_AndExcludesWrites()
        {
            Assert.IsTrue(RetryClassifier.IsRetryableMethod(new HttpRequest { Method = "OPTIONS" }));
            Assert.IsTrue(RetryClassifier.IsRetryableMethod(new HttpRequest { Method = "GET" }));
            Assert.IsTrue(RetryClassifier.IsRetryableMethod(new HttpRequest { Method = "HEAD" }));
            foreach (var m in new[] { "POST", "PUT", "PATCH", "DELETE" })
                Assert.IsFalse(RetryClassifier.IsRetryableMethod(new HttpRequest { Method = m }), m);
        }

        [Test]
        public void Retry_RetryAfterHeader_IsIgnored_PolicyDelayStillUsed()
        {
            var resp = new HttpResponse { StatusCode = 503, Body = new byte[0] };
            resp.Headers["Retry-After"] = new List<string> { "120" };
            var http = new ScriptedHttpClient { Fallback = resp };
            var sw = System.Diagnostics.Stopwatch.StartNew();
            Async.Run(() => Builder(http, Fast()).Get("https://x.example.com/a").ExecuteAsync(None));
            Assert.AreEqual(4, http.Requests.Count);
            Assert.Less(sw.ElapsedMilliseconds, 10_000, "a 120 s Retry-After must not be waited");
        }

        [Test]
        public void Retry_ExplicitWithRetryOverride_StillWorks()
        {
            var http = new ScriptedHttpClient { Fallback = new HttpResponse { StatusCode = 500, Body = new byte[0] } };
            Async.Run(() => Builder(http, new LinearRetry(2, 1)).Get("https://x.example.com/a").ExecuteAsync(None));
            Assert.AreEqual(3, http.Requests.Count);
        }

        [Test]
        public void Retry_CallerCancellation_IsNotRetried()
        {
            var cts = new CancellationTokenSource();
            var http = new ScriptedHttpClient().Then(new OperationCanceledException(cts.Token));
            cts.Cancel();
            Assert.Catch<OperationCanceledException>(() =>
                Async.Run(() => Builder(http, Fast()).Get("https://x.example.com/a").ExecuteAsync(cts.Token)));
            Assert.AreEqual(1, http.Requests.Count);
        }

        [Test]
        public void Retry_CancelDuringBackoff_AbortsWait()
        {
            var cts = new CancellationTokenSource();
            var http = new ScriptedHttpClient { Fallback = new HttpResponse { StatusCode = 500, Body = new byte[0] } };
            var slow = new ExponentialRetry(3, 60_000, 60_000, 2.0, 0);
            cts.CancelAfter(100);
            var sw = System.Diagnostics.Stopwatch.StartNew();
            Assert.Catch<OperationCanceledException>(() =>
                Async.Run(() => Builder(http, slow).Get("https://x.example.com/a").ExecuteAsync(cts.Token)));
            Assert.Less(sw.ElapsedMilliseconds, 10_000);
            Assert.AreEqual(1, http.Requests.Count);
        }

        [Test]
        public void Policy_DelayNeverExceedsCap_AndGrowsExponentially()
        {
            var p = new ExponentialRetry(100, 100, 30_000, 2.0, 0.25);
            for (int attempt = 1; attempt <= 60; attempt++)
                for (int i = 0; i < 50; i++)
                    Assert.LessOrEqual(p.ComputeDelay(attempt).TotalMilliseconds, 30_000, "attempt " + attempt);
            for (int i = 0; i < 200; i++)
            {
                Assert.That(p.ComputeDelay(1).TotalMilliseconds, Is.InRange(75.0, 125.0));
                Assert.That(p.ComputeDelay(2).TotalMilliseconds, Is.InRange(150.0, 250.0));
            }
        }

        [Test]
        public void Policy_DefaultBaseDelayIs1s()
        {
            var p = new ExponentialRetry(3);
            for (int i = 0; i < 200; i++)
                Assert.That(p.ComputeDelay(1).TotalMilliseconds, Is.InRange(750.0, 1250.0));
        }

        [Test]
        public void Policy_MaxRetriesIsRetryCount()
        {
            var p = new ExponentialRetry(3);
            var req = new HttpRequest { Method = "GET" };
            var r500 = new HttpResponse { StatusCode = 500 };
            Assert.IsTrue(p.ShouldRetry(req, 1, r500, null).retry);
            Assert.IsTrue(p.ShouldRetry(req, 3, r500, null).retry);
            Assert.IsFalse(p.ShouldRetry(req, 4, r500, null).retry);
        }

        [Test]
        public void LinearPolicy_ClassificationMatrix()
        {
            var p = new LinearRetry(3, 7);
            var get = new HttpRequest { Method = "GET" };
            var r503 = new HttpResponse { StatusCode = 503 };
            Assert.IsTrue(p.ShouldRetry(get, 1, r503, null).retry);
            Assert.IsFalse(p.ShouldRetry(get, 1, new HttpResponse { StatusCode = 501 }, null).retry);
            Assert.IsFalse(p.ShouldRetry(get, 1, new HttpResponse { StatusCode = 429 }, null).retry);
            var (retry, delay) = p.ShouldRetry(get, 1, null, new Exception("net"));
            Assert.IsTrue(retry);
            Assert.AreEqual(TimeSpan.FromMilliseconds(7), delay);
        }

        [Test]
        public void LinearPolicy_AttemptCapRespected()
        {
            var p = new LinearRetry(3);
            var req = new HttpRequest { Method = "GET" };
            var r500 = new HttpResponse { StatusCode = 500 };
            Assert.IsTrue(p.ShouldRetry(req, 3, r500, null).retry);
            Assert.IsFalse(p.ShouldRetry(req, 4, r500, null).retry);
        }

        // -- mandatory headers --------------------------------------------------------------

        private static readonly Regex TraceShape = new Regex("^Root=1-[0-9a-f]{8}-[0-9a-f]{24}$");
        private static readonly Regex UuidV4 = new Regex("^[0-9a-f]{8}-[0-9a-f]{4}-4[0-9a-f]{3}-[89ab][0-9a-f]{3}-[0-9a-f]{12}$");

        [Test]
        public void Headers_TraceIdAndFlightId_PresentWithRightShape()
        {
            var http = new ScriptedHttpClient();
            var sdk = NewInstance(http);
            var before = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            Async.Run(() => sdk.Raw().Get("https://x.example.com/a").ExecuteAsync(None));
            var h = http.Requests[0].Headers;
            Assert.IsTrue(TraceShape.IsMatch(h["X-Amzn-Trace-Id"]), h["X-Amzn-Trace-Id"]);
            var epoch = Convert.ToInt64(h["X-Amzn-Trace-Id"].Substring(7, 8), 16);
            Assert.That(epoch, Is.InRange(before - 1, before + 5));
            Assert.IsTrue(UuidV4.IsMatch(h["x-flight-id"]), h["x-flight-id"]);
            Assert.AreEqual(sdk.FlightId, h["x-flight-id"]);
        }

        [Test]
        public void Headers_IdenticalAcrossRetries_NewTraceIdPerRequest()
        {
            var http = new ScriptedHttpClient().Then(500).Then(500);
            var sdk = NewInstance(http);
            Async.Run(() => sdk.Raw().Get("https://x.example.com/a").WithRetry(Fast()).ExecuteAsync(None));
            Assert.AreEqual(3, http.Requests.Count);
            var t = http.HeaderSnapshots[0]["X-Amzn-Trace-Id"];
            foreach (var snap in http.HeaderSnapshots)
            {
                Assert.AreEqual(t, snap["X-Amzn-Trace-Id"]);
                Assert.AreEqual(sdk.FlightId, snap["x-flight-id"]);
            }
            Async.Run(() => sdk.Raw().Get("https://x.example.com/b").ExecuteAsync(None));
            Assert.AreNotEqual(t, http.Requests[3].Headers["X-Amzn-Trace-Id"]);
        }

        [Test]
        public void Headers_CallerSetValues_ArePreserved_CaseInsensitive()
        {
            var http = new ScriptedHttpClient();
            var sdk = NewInstance(http);
            Async.Run(() => sdk.Raw().Get("https://x.example.com/a")
                .WithHeader("x-amzn-trace-id", "Root=mine").WithHeader("X-Flight-Id", "my-flight").ExecuteAsync(None));
            var h = http.Requests[0].Headers;
            Assert.AreEqual("Root=mine", h["x-amzn-trace-id"]);
            Assert.AreEqual("my-flight", h["X-Flight-Id"]);
            Assert.AreEqual(1, CountIgnoreCase(h, "x-amzn-trace-id"));
            Assert.AreEqual(1, CountIgnoreCase(h, "x-flight-id"));
        }

        private static int CountIgnoreCase(Dictionary<string, string> h, string name)
        {
            int n = 0;
            foreach (var k in h.Keys) if (string.Equals(k, name, StringComparison.OrdinalIgnoreCase)) n++;
            return n;
        }

        [Test]
        public void Headers_TraceIdDisabled_NotSent()
        {
            var http = new ScriptedHttpClient();
            var sdk = NewInstance(http, ",\"trace_id_enabled\":false");
            Async.Run(() => sdk.Raw().Get("https://x.example.com/a").ExecuteAsync(None));
            Assert.IsFalse(http.Requests[0].Headers.ContainsKey("X-Amzn-Trace-Id"));
            Assert.IsTrue(http.Requests[0].Headers.ContainsKey("x-flight-id"));
        }

        [Test]
        public void FlightId_StablePerInstance_DistinctAcrossInstances_AndUpdatable()
        {
            var http = new ScriptedHttpClient();
            var a = NewInstance(http);
            var b = NewInstance(http);
            Async.Run(() => a.Raw().Get("https://x.example.com/1").ExecuteAsync(None));
            Async.Run(() => a.Raw().Get("https://x.example.com/2").ExecuteAsync(None));
            Assert.AreEqual(http.Requests[0].Headers["x-flight-id"], http.Requests[1].Headers["x-flight-id"]);
            Assert.AreNotEqual(a.FlightId, b.FlightId);

            a.SetFlightId("new-flight");
            Async.Run(() => a.Raw().Get("https://x.example.com/3").ExecuteAsync(None));
            Assert.AreEqual("new-flight", http.Requests[2].Headers["x-flight-id"]);
        }

        [Test]
        public void FlightId_FromSettings_IsUsed()
        {
            var http = new ScriptedHttpClient();
            var sdk = NewInstance(http, ",\"flight_id\":\"cfg-flight\"");
            Async.Run(() => sdk.Raw().Get("https://x.example.com/a").ExecuteAsync(None));
            Assert.AreEqual("cfg-flight", http.Requests[0].Headers["x-flight-id"]);
        }

        // -- Namespace header --------------------------------------------------------------

        [Test]
        public void NamespaceHeader_PresentWithConfiguredNamespace()
        {
            var http = new ScriptedHttpClient();
            var sdk = NewInstance(http, ",\"namespace\":\"cfg-ns\"");
            Async.Run(() => sdk.Raw().Get("https://x.example.com/a").ExecuteAsync(None));
            Assert.AreEqual("cfg-ns", http.Requests[0].Headers["Namespace"]);
        }

        [Test]
        public void NamespaceHeader_NamespaceSetThroughTheBuilder_IsSent()
        {
            // AccelByteConfig.WithNamespace builds a config provider that has no SdkSettings: the header must still come from it.
            var http = new ScriptedHttpClient();
            var cfg = new AccelByteConfig().WithBaseURL("https://test.accelbyte.io").WithClientID("c").WithClientSecret("s")
                .WithNamespace("builder-ns").WithHttpClient(http);
            var sdk = new AccelByteInstance(cfg);
            Assert.AreEqual("builder-ns", sdk.Namespace);
            Async.Run(() => sdk.Raw().Get("https://x.example.com/a").ExecuteAsync(None));
            Assert.AreEqual("builder-ns", http.Requests[0].Headers["Namespace"]);
        }

        [Test]
        public void NamespaceHeader_CallerSetWins_CaseInsensitive()
        {
            var http = new ScriptedHttpClient();
            var sdk = NewInstance(http, ",\"namespace\":\"cfg-ns\"");
            Async.Run(() => sdk.Raw().Get("https://x.example.com/a").WithHeader("namespace", "mine").ExecuteAsync(None));
            var h = http.Requests[0].Headers;
            Assert.AreEqual("mine", h["namespace"]);
            Assert.AreEqual(1, CountIgnoreCase(h, "Namespace"));
        }

        [Test]
        public void NamespaceHeader_EmptyNamespace_NoHeader()
        {
            var http = new ScriptedHttpClient();
            var sdk = NewInstance(http);
            Async.Run(() => sdk.Raw().Get("https://x.example.com/a").ExecuteAsync(None));
            Assert.AreEqual(0, CountIgnoreCase(http.Requests[0].Headers, "Namespace"));
        }

        [Test]
        public void NamespaceHeader_TokenStoredWithNamespace_NextRequestCarriesIt()
        {
            var http = new ScriptedHttpClient();
            var sdk = NewInstance(http, ",\"namespace\":\"cfg-ns\"");
            _ = new AccelByte.SDK.Services.IAM.OAuth2Service(sdk); // wrapper registers the token listener
            sdk.Credentials.StoreToken(new TokenData { AccessToken = "t", RefreshToken = "r", ExpiresIn = 3600, RefreshExpiresIn = 7200, Namespace = "other-ns" });
            Async.Run(() => sdk.Raw().Get("https://x.example.com/a").ExecuteAsync(None));
            Assert.AreEqual("other-ns", http.Requests[0].Headers["Namespace"]);

            // A token without a namespace keeps the last value.
            sdk.Credentials.StoreToken(new TokenData { AccessToken = "t2", RefreshToken = "r", ExpiresIn = 3600, RefreshExpiresIn = 7200 });
            Async.Run(() => sdk.Raw().Get("https://x.example.com/b").ExecuteAsync(None));
            Assert.AreEqual("other-ns", http.Requests[1].Headers["Namespace"]);
        }

        [Test]
        public void NamespaceHeader_Logout_RevertsToConfigured()
        {
            var http = new ScriptedHttpClient();
            var sdk = NewInstance(http, ",\"namespace\":\"cfg-ns\"");
            var oauth = new AccelByte.SDK.Services.IAM.OAuth2Service(sdk);
            sdk.Credentials.StoreToken(new TokenData { AccessToken = "t", RefreshToken = "r", ExpiresIn = 3600, RefreshExpiresIn = 7200, Namespace = "other-ns" });
            Assert.AreEqual("other-ns", sdk.Namespace);
            Async.Run(() => oauth.LogoutAsync(None));
            http.Requests.Clear();
            Async.Run(() => sdk.Raw().Get("https://x.example.com/a").ExecuteAsync(None));
            Assert.AreEqual("cfg-ns", http.Requests[0].Headers["Namespace"]);
        }
    }
}
