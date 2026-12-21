// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using AccelByte.SDK;

namespace AccelByte.SDK.Tests.EditMode
{
    /// <summary>Uniform error model conformance table (owner decisions 2026-10-20).</summary>
    public class ErrorModelConformanceTests
    {
        private StubHttpClient http = null!;
        private StubCredentialManager creds = null!;
        private const string Url = "https://x.io/a";

        [SetUp]
        public void SetUp()
        {
            http = new StubHttpClient();
            creds = new StubCredentialManager();
        }

        private HttpRequestBuilder Builder(string method, string url = Url)
        {
            var b = new HttpRequestBuilder(http, creds);
            switch (method)
            {
                case "GET": return b.Get(url);
                case "POST": return b.Post(url);
                case "HEAD": return b.Head(url);
                default: throw new ArgumentException(method);
            }
        }

        private static HttpResponse Resp(int status, string body = "")
            => new HttpResponse { StatusCode = status, Body = Encoding.UTF8.GetBytes(body) };

        private IErrorContext StatusFailure(string method, int status, string body = "")
        {
            http.ResponseToReturn = Resp(status, body);
            var resp = Async.Run(() => Builder(method).ExecuteAsync(CancellationToken.None));
            return Assert.Throws<AccelByteServiceException>(() => resp.EnsureSuccess())!;
        }

        private IErrorContext TransportFailure(string method, Exception err, CancellationToken ct = default)
        {
            http.ErrorToThrow = err;
            var ex = Assert.CatchAsync(() => Builder(method).ExecuteAsync(ct))!;
            return ErrorContext.Of(ex);
        }

        [TestCase("GET", 500, ErrorKind.ServerError, true)]
        [TestCase("GET", 502, ErrorKind.ServerError, true)]
        [TestCase("GET", 503, ErrorKind.ServerError, true)]
        [TestCase("GET", 504, ErrorKind.ServerError, true)]
        [TestCase("GET", 501, ErrorKind.ServerError, false)]
        [TestCase("GET", 505, ErrorKind.ServerError, false)]
        [TestCase("POST", 503, ErrorKind.ServerError, false)]
        [TestCase("GET", 429, ErrorKind.RateLimited, false)]
        [TestCase("GET", 401, ErrorKind.AuthError, false)]
        [TestCase("GET", 403, ErrorKind.AuthError, false)]
        [TestCase("GET", 400, ErrorKind.ClientError, false)]
        [TestCase("GET", 404, ErrorKind.ClientError, false)]
        [TestCase("GET", 409, ErrorKind.ClientError, false)]
        public void HttpStatus_KindAndRetryable(string method, int status, ErrorKind kind, bool retryable)
        {
            var ctx = StatusFailure(method, status);
            Assert.AreEqual(kind, ctx.Kind);
            Assert.AreEqual(retryable, ctx.IsRetryable);
            Assert.AreEqual(method, ctx.Request.Method);
            Assert.AreEqual(Url, ctx.Request.URL);
            Assert.AreEqual(status, ctx.Response!.Status);
            Assert.IsNotNull(ctx.Duration);
        }

        [TestCase("GET", true)]
        [TestCase("POST", false)]
        public void Timeout_KindAndRetryable(string method, bool retryable)
        {
            var ctx = TransportFailure(method, new TaskCanceledException("HttpClient.Timeout"));
            Assert.AreEqual(ErrorKind.Timeout, ctx.Kind);
            Assert.AreEqual(retryable, ctx.IsRetryable);
            Assert.AreEqual(method, ctx.Request.Method);
            Assert.AreEqual(Url, ctx.Request.URL);
            Assert.IsNotNull(ctx.Duration);
        }

        [TestCase("GET")]
        [TestCase("HEAD")]
        public void ConnectFailure_IsNetworkUnreachable_Retryable(string method)
        {
            var ctx = TransportFailure(method, new System.Net.Http.HttpRequestException("connection refused"));
            Assert.AreEqual(ErrorKind.NetworkUnreachable, ctx.Kind);
            Assert.IsTrue(ctx.IsRetryable);
            Assert.AreEqual(method, ctx.Request.Method);
            Assert.AreEqual(Url, ctx.Request.URL);
            Assert.IsNotNull(ctx.Duration);
        }

        [Test]
        public void PostConnectFailure_NotRetryable()
        {
            var ctx = TransportFailure("POST", new System.Net.Http.HttpRequestException("reset"));
            Assert.AreEqual(ErrorKind.NetworkUnreachable, ctx.Kind);
            Assert.IsFalse(ctx.IsRetryable);
        }

        [Test]
        public void CallerCancellation_IsCancelled_NotRetryable()
        {
            using var cts = new CancellationTokenSource();
            cts.Cancel();
            var ctx = TransportFailure("GET", new TaskCanceledException(), cts.Token);
            Assert.AreEqual(ErrorKind.Cancelled, ctx.Kind);
            Assert.IsFalse(ctx.IsRetryable);
        }

        [Test]
        public void UnparsableBodyOn200_IsParseError_NotRetryable()
        {
            http.ResponseToReturn = Resp(200, "{ not json");
            var resp = Async.Run(() => Builder("GET").ExecuteAsync(CancellationToken.None));
            var ex = Assert.Catch(() => Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, string>>(Encoding.UTF8.GetString(resp.Body)))!;
            var ctx = ErrorContext.Of(ex);
            Assert.AreEqual(ErrorKind.ParseError, ctx.Kind);
            Assert.IsFalse(ctx.IsRetryable);
        }

        [Test]
        public void InvalidRequestUrl_IsConfigError_NotRetryable()
        {
            var ex = Assert.CatchAsync(() => Builder("GET", "not a url").ExecuteAsync(CancellationToken.None))!;
            var ctx = ErrorContext.Of(ex);
            Assert.AreEqual(ErrorKind.ConfigError, ctx.Kind);
            Assert.IsFalse(ctx.IsRetryable);
            Assert.IsNull(http.LastRequest, "no HTTP attempt was made");
        }

        [Test]
        public void InvalidBaseUrlSetting_IsConfigError_NotRetryable()
        {
            var ex = new ConfigException("ConfigError: base_url must be an absolute URL", "base_url");
            var ctx = ErrorContext.Of(ex);
            Assert.AreEqual(ErrorKind.ConfigError, ctx.Kind);
            Assert.IsFalse(ctx.IsRetryable);
        }

        [Test]
        public void Unclassified_IsUnknown_NotRetryable()
        {
            var ctx = ErrorContext.Of(new InvalidOperationException("???"));
            Assert.AreEqual(ErrorKind.Unknown, ctx.Kind);
            Assert.IsFalse(ctx.IsRetryable);
        }

        // -- AgsCode / Message ---------------------------------------------------------

        [Test]
        public void AgsCode_FromErrorCode_Numeric()
        {
            var ctx = StatusFailure("GET", 404, "{\"errorCode\":20002,\"errorMessage\":\"user not found\"}");
            Assert.AreEqual("20002", ctx.AgsCode);
            Assert.AreEqual("user not found", ctx.Message);
        }

        [Test]
        public void AgsCode_FromErrorCode_String()
        {
            var ctx = StatusFailure("GET", 400, "{\"errorCode\":\"E-77\",\"errorMessage\":\"bad\"}");
            Assert.AreEqual("E-77", ctx.AgsCode);
        }

        [Test]
        public void AgsCode_FromNumericErrorCode()
        {
            var ctx = StatusFailure("GET", 400, "{\"numericErrorCode\":20019,\"errorMessage\":\"bad\"}");
            Assert.AreEqual("20019", ctx.AgsCode);
            Assert.AreEqual("bad", ctx.Message);
        }

        [Test]
        public void AgsCode_Absent_IsEmptyString_AndMessageFallsBackToHttpStatus()
        {
            var ctx = StatusFailure("GET", 502, "<html>bad gateway</html>");
            Assert.AreEqual("", ctx.AgsCode);
            Assert.AreEqual("HTTP 502", ctx.Message);
        }

        [Test]
        public void LegacyErrorCode_Int_Unchanged()
        {
            http.ResponseToReturn = Resp(404, "{\"errorCode\":20002,\"errorMessage\":\"x\"}");
            var resp = Async.Run(() => Builder("GET").ExecuteAsync(CancellationToken.None));
            var ex = Assert.Throws<AccelByteServiceException>(() => resp.EnsureSuccess())!;
            Assert.AreEqual(20002, ex.ErrorCode);
        }
    }
}
