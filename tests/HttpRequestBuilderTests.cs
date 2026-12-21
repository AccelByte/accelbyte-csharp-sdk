// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Text;
using System.Threading;
using NUnit.Framework;
using AccelByte.SDK;

namespace AccelByte.SDK.Tests.EditMode
{
    public class HttpRequestBuilderTests
    {
        private StubHttpClient _http;
        private StubCredentialManager _creds;
        private HttpRequestBuilder Builder() => new HttpRequestBuilder(_http, _creds);

        [SetUp]
        public void SetUp()
        {
            _http = new StubHttpClient();
            _creds = new StubCredentialManager();
        }

        private string MultipartBody(Func<HttpRequestBuilder, HttpRequestBuilder> configure)
        {
            Async.Run(() => configure(Builder().Post("https://example.com")).ExecuteAsync(CancellationToken.None));
            return Encoding.UTF8.GetString(_http.LastRequest.Body);
        }

        [Test]
        public void Multipart_FileFieldNameCrlfStripped()
        {
            var body = MultipartBody(b => b.WithMultipartFile("file\r\nX-Injected: evil", new System.IO.MemoryStream(new byte[] { 1 }), "a.bin"));
            Assert.IsFalse(body.Contains("\r\nX-Injected"), "CR/LF must be stripped so no extra header line is injected");
        }

        [Test]
        public void Multipart_FileNameQuoteEscapedAndCrlfStripped()
        {
            var body = MultipartBody(b => b.WithMultipartFile("file", new System.IO.MemoryStream(new byte[] { 1 }), "evil\"name\r\nX-Injected: 1"));
            StringAssert.Contains("filename=\"evil\\\"nameX-Injected: 1\"", body);
            Assert.IsFalse(body.Contains("\r\nX-Injected"));
        }

        [Test]
        public void Multipart_FormParamKeyAndValueCannotInjectPart()
        {
            var body = MultipartBody(b => b
                .WithFormParam("k\"\r\nX-Injected: 1", "v\r\n--boundary\r\nContent-Disposition: form-data; name=\"evil\"")
                .WithMultipartFile("file", new System.IO.MemoryStream(new byte[] { 1 }), "a.bin"));
            Assert.IsFalse(body.Contains("\r\nX-Injected"));
            Assert.IsFalse(body.Contains("\r\n--boundary"));
            StringAssert.Contains("name=\"k\\\"X-Injected: 1\"", body);
        }

        [Test]
        public void Get_SetsMethodAndURL()
        {
            Async.Run(() => Builder().Get("https://example.com/path").ExecuteAsync(CancellationToken.None));
            Assert.AreEqual("GET", _http.LastRequest.Method);
            Assert.AreEqual("https://example.com/path", _http.LastRequest.URL);
        }

        [Test]
        public void Post_SetsMethodAndURL()
        {
            Async.Run(() => Builder().Post("https://example.com/items").ExecuteAsync(CancellationToken.None));
            Assert.AreEqual("POST", _http.LastRequest.Method);
        }

        [Test]
        public void WithHeader_AddsHeader()
        {
            Async.Run(() => Builder().Get("https://example.com").WithHeader("X-Custom", "value").ExecuteAsync(CancellationToken.None));
            Assert.AreEqual("value", _http.LastRequest.Headers["X-Custom"]);
        }

        [Test]
        public void WithBearerToken_AddsAuthorizationHeader()
        {
            Async.Run(() => Builder().Get("https://example.com").WithBearerToken(CancellationToken.None).ExecuteAsync(CancellationToken.None));
            Assert.AreEqual("Bearer stub-bearer-token", _http.LastRequest.Headers["Authorization"]);
        }

        [Test]
        public void WithBasicAuth_AddsBase64Header()
        {
            Async.Run(() => Builder().Get("https://example.com").WithBasicAuth("client", "secret").ExecuteAsync(CancellationToken.None));
            var expected = "Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes("client:secret"));
            Assert.AreEqual(expected, _http.LastRequest.Headers["Authorization"]);
        }

        [Test]
        public void WithBasicAuth_EmptySecret_SendsClientIdWithEmptySecret()
        {
            // Public client: empty client_secret still produces a Basic header of "clientId:" (no crash).
            Async.Run(() => Builder().Get("https://example.com").WithBasicAuth("client", "").ExecuteAsync(CancellationToken.None));
            var expected = "Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes("client:"));
            Assert.AreEqual(expected, _http.LastRequest.Headers["Authorization"]);
        }

        [Test]
        public void WithQueryParam_AppendsToURL()
        {
            Async.Run(() => Builder().Get("https://example.com").WithQueryParam("limit", "20").ExecuteAsync(CancellationToken.None));
            StringAssert.Contains("limit=20", _http.LastRequest.URL);
        }

        [Test]
        public void WithPathParam_SubstitutesPlaceholder()
        {
            Async.Run(() => Builder().Get("https://example.com/users/{userId}/items").WithPathParam("userId", "abc123").ExecuteAsync(CancellationToken.None));
            Assert.AreEqual("https://example.com/users/abc123/items", _http.LastRequest.URL);
        }

        [Test]
        public void Accepts_SetsAcceptHeader()
        {
            Async.Run(() => Builder().Get("https://example.com").Accepts("application/json").ExecuteAsync(CancellationToken.None));
            Assert.AreEqual("application/json", _http.LastRequest.Headers["Accept"]);
        }

        [Test]
        public void WithJSONBody_SetsBodyAndContentType()
        {
            var payload = new { Name = "test", Value = 42 };
            Async.Run(() => Builder().Post("https://example.com").WithJSONBody(payload).ExecuteAsync(CancellationToken.None));
            Assert.IsNotNull(_http.LastRequest.Body);
            Assert.AreEqual("application/json", _http.LastRequest.Headers["Content-Type"]);
        }

        [Test]
        public void WithJSONBody_OmitsNullOptionals_KeepsNonNullIncludingFalse()
        {
            var payload = new { Set = "x", Unset = (string)null, Flag = false, UnsetFlag = (bool?)null };
            Async.Run(() => Builder().Post("https://example.com").WithJSONBody(payload).ExecuteAsync(CancellationToken.None));
            var json = Encoding.UTF8.GetString(_http.LastRequest.Body);
            StringAssert.Contains("\"Set\":\"x\"", json);
            StringAssert.Contains("\"Flag\":false", json);
            StringAssert.DoesNotContain("Unset\"", json);
            StringAssert.DoesNotContain("UnsetFlag", json);
        }

        [Test]
        public void WithFormParam_SetsFormEncodedBodyAndContentType()
        {
            Async.Run(() => Builder().Post("https://example.com")
                .WithFormParam("grant_type", "client_credentials")
                .WithFormParam("client_id", "myid")
                .ExecuteAsync(CancellationToken.None));
            var body = Encoding.UTF8.GetString(_http.LastRequest.Body);
            StringAssert.Contains("grant_type=client_credentials", body);
            StringAssert.Contains("client_id=myid", body);
            Assert.AreEqual("application/x-www-form-urlencoded", _http.LastRequest.Headers["Content-Type"]);
        }

        [Test]
        public void WithRetry_RetriesOn5xx()
        {
            _http.ResponseToReturn = new HttpResponse { StatusCode = 500, Body = new byte[0] };
            int callCount = 0;
            var countingHttp = new CountingHttpClient(_http, () => callCount++);
            var retryPolicy = new LinearRetry(maxAttempts: 2, delayMs: 1);

            var builder = new HttpRequestBuilder(countingHttp, _creds);
            var resp = Async.Run(() => builder.Get("https://example.com").WithRetry(retryPolicy).ExecuteAsync(CancellationToken.None));

            Assert.AreEqual(3, callCount);
            Assert.AreEqual(500, resp.StatusCode);
        }

        [Test]
        public void TraceLog_BodyLoggingOff_BodyAbsentFromLog()
        {
            var dbg = new CapturingTraceDebugger();
            var builder = new HttpRequestBuilder(_http, _creds, null, dbg);
            _http.ResponseToReturn = new HttpResponse { StatusCode = 200, Body = Encoding.UTF8.GetBytes("{\"key\":\"value\"}") };

            Async.Run(() => builder.Post("https://example.com/token")
                .WithFormParam("password", "s3cret")
                .ExecuteAsync(CancellationToken.None));

            Assert.IsFalse(dbg.IsBodyLoggingEnabled(), "Body logging must be off by default");
            foreach (var log in dbg.TraceLogs)
                StringAssert.DoesNotContain("s3cret", log, "Password must not appear in logs when body logging is off");
        }

        [Test]
        public void TraceLog_BodyLoggingOn_BodyPresentInLog()
        {
            var dbg = new CapturingTraceDebugger();
            dbg.EnableBodyLogging(true);
            var builder = new HttpRequestBuilder(_http, _creds, null, dbg);
            _http.ResponseToReturn = new HttpResponse { StatusCode = 200, Body = Encoding.UTF8.GetBytes("response-body") };

            Async.Run(() => builder.Post("https://example.com/echo")
                .WithFormParam("grant_type", "client_credentials")
                .ExecuteAsync(CancellationToken.None));

#if DEBUG || UNITY_EDITOR
            Assert.IsTrue(dbg.IsBodyLoggingEnabled(), "Body logging should be on after EnableBodyLogging(true)");
            Assert.IsTrue(dbg.TraceLogs.Exists(l => l.Contains("body=")),
                "Body field should appear in Trace log when body logging is enabled");
#else
            Assert.IsFalse(dbg.IsBodyLoggingEnabled(), "Body logging must remain off in production builds");
#endif
        }

        [Test]
        public void NoOpDebugger_BodyLogging_AlwaysFalse()
        {
            var noop = new NoOpDebugger();
            noop.EnableBodyLogging(true);
            Assert.IsFalse(noop.IsBodyLoggingEnabled(), "NoOpDebugger.IsBodyLoggingEnabled must always return false");
        }

        [Test]
        public void WithBearerToken_On401_RefreshesAndRetries()
        {
            var twoStepHttp = new TwoStepHttpClient(
                first:  new HttpResponse { StatusCode = 401, Body = new byte[0] },
                second: new HttpResponse { StatusCode = 200, Body = new byte[0] }
            );

            int refreshCount = 0;
            var trackingCreds = new TrackingCredentialManager(_creds, onRejected: () => refreshCount++);

            var builder = new HttpRequestBuilder(twoStepHttp, trackingCreds);
            var resp = Async.Run(() =>
                builder.Get("https://example.com")
                       .WithBearerToken(CancellationToken.None)
                       .ExecuteAsync(CancellationToken.None));

            Assert.AreEqual(200, resp.StatusCode);
            Assert.AreEqual(1, refreshCount, "Expected exactly one refresh on 401");
            Assert.AreEqual(2, twoStepHttp.CallCount, "Expected two HTTP sends (original + retry)");
        }
    }

    internal class CapturingTraceDebugger : IDebugger
    {
        private LogLevel _level = LogLevel.Trace;
        private bool _bodyLogging;
        public readonly System.Collections.Generic.List<string> TraceLogs = new System.Collections.Generic.List<string>();

        public void Trace(string msg, params LogField[] fields)
        {
            var sb = new System.Text.StringBuilder(msg);
            foreach (var f in fields) sb.Append($" {f.Key}={f.Value}");
            TraceLogs.Add(sb.ToString());
        }
        public void Debug(string msg, params LogField[] f) { }
        public void Info (string msg, params LogField[] f) { }
        public void Warn (string msg, params LogField[] f) { }
        public void Error(string msg, params LogField[] f) { }
        public void SetLevel(LogLevel level) { _level = level; }
        public LogLevel Level() => _level;

        public void EnableBodyLogging(bool enable)
        {
#if DEBUG || UNITY_EDITOR
            _bodyLogging = enable;
#endif
        }

        public bool IsBodyLoggingEnabled()
        {
#if DEBUG || UNITY_EDITOR
            return _bodyLogging;
#else
            return false;
#endif
        }
    }

    internal class TwoStepHttpClient : IHttpClient
    {
        private readonly HttpResponse _first;
        private readonly HttpResponse _second;
        private int _callCount = 0;
        public int CallCount => _callCount;

        public TwoStepHttpClient(HttpResponse first, HttpResponse second)
        {
            _first  = first;
            _second = second;
        }

#pragma warning disable 67
        public event System.Action<HttpRequest, System.Exception> OnNetworkError;
        public event System.Action<HttpRequest, HttpResponse> OnServerError;
#pragma warning restore 67

        public System.Threading.Tasks.Task<HttpResponse> SendAsync(HttpRequest req, System.Threading.CancellationToken ct)
        {
            var idx = System.Threading.Interlocked.Increment(ref _callCount);
            return System.Threading.Tasks.Task.FromResult(idx == 1 ? _first : _second);
        }
    }

    internal class TrackingCredentialManager : ICredentialManager
    {
        private readonly StubCredentialManager _inner;
        private readonly System.Action _onRejected;

        public TrackingCredentialManager(StubCredentialManager inner, System.Action onRejected)
        {
            _inner      = inner;
            _onRejected = onRejected;
        }

        public System.Threading.Tasks.Task<string> GetValidTokenAsync(System.Threading.CancellationToken ct)
            => _inner.GetValidTokenAsync(ct);

        public TokenData GetCurrentToken() => _inner.GetCurrentToken();

        public void StoreToken(TokenData t)    => _inner.StoreToken(t);
        public void ClearToken()               => _inner.ClearToken();
        public void SetRefreshFn(RefreshFunc fn) => _inner.SetRefreshFn(fn);
        public void AddTokenListener(string id, TokenUpdateListener fn)  => _inner.AddTokenListener(id, fn);
        public void RemoveTokenListener(string id) => _inner.RemoveTokenListener(id);

        public System.Threading.Tasks.Task<string> BearerAuthRejectedAsync(System.Threading.CancellationToken ct)
        {
            _onRejected?.Invoke();
            _inner.Token = "refreshed-token";
            return _inner.BearerAuthRejectedAsync(ct);
        }

        public System.Threading.Tasks.Task<string> LoadStoredRefreshTokenAsync()
            => _inner.LoadStoredRefreshTokenAsync();

        public System.Threading.Tasks.Task<System.Collections.Generic.Dictionary<string, string>> GetAuthHeadersAsync(System.Threading.CancellationToken ct = default)
            => _inner.GetAuthHeadersAsync(ct);
    }
}
