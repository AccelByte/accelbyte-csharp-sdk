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
    public class ErrorContextTests
    {
        private StubHttpClient http = null!;
        private StubCredentialManager creds = null!;

        private class FailingCreds : StubCredentialManagerBase
        {
            public override Task<string> GetValidTokenAsync(CancellationToken ct)
                => throw new InvalidOperationException("No token stored. Call StoreToken() after login.");
        }

        private class RecordingHandler : IErrorHandler
        {
            public readonly List<IErrorContext> Seen = new List<IErrorContext>();
            public bool OnError(IErrorContext ctx) { Seen.Add(ctx); return true; }
        }

        [SetUp]
        public void SetUp()
        {
            http = new StubHttpClient();
            creds = new StubCredentialManager();
        }

        private static HttpResponse Resp(int status, string body, params (string k, string v)[] headers)
        {
            var r = new HttpResponse { StatusCode = status, Body = Encoding.UTF8.GetBytes(body) };
            foreach (var (k, v) in headers) r.Headers[k] = new List<string> { v };
            return r;
        }

        // -- HTTP status failures -----------------------------------------------------

        [Test]
        public void ServiceException_IsAnErrorContext_WithFullHttpContext()
        {
            http.ResponseToReturn = Resp(404, "{\"errorCode\":20002,\"errorMessage\":\"user not found\"}", ("X-Ab-TraceID", "trace-1"));
            var resp = Async.Run(() => new HttpRequestBuilder(http, creds)
                .Get("https://x.io/iam/v3/users/1").WithBearerToken(CancellationToken.None).ExecuteAsync(CancellationToken.None));

            var ex = Assert.Throws<AccelByteServiceException>(() => resp.EnsureSuccess())!;
            IErrorContext ctx = ex;

            Assert.AreEqual(ErrorKind.ClientError, ctx.Kind);
            Assert.AreEqual("20002", ctx.AgsCode);
            Assert.AreEqual("user not found", ctx.Message);
            Assert.AreEqual("GET", ctx.Request.Method);
            Assert.AreEqual("https://x.io/iam/v3/users/1", ctx.Request.URL);
            Assert.AreEqual(404, ctx.Response!.Status);
            Assert.IsNotNull(ctx.Duration);
            Assert.AreEqual("trace-1", ctx.RequestId);
            Assert.IsNull(ctx.Cause, "Cause is null for HTTP status failures");
            // legacy surface unchanged
            Assert.AreEqual(404, ex.StatusCode);
            Assert.AreEqual(20002, ex.ErrorCode);
            Assert.AreEqual("user not found", ex.ErrorMessage);
            Assert.IsNotNull(ex.Body);
        }

        [Test]
        public void NonEnvelopeBody_MessageIsHttpStatus_AgsCodeAbsent()
        {
            var ex = new AccelByteServiceException(Resp(500, "<html>boom</html>"));
            Assert.AreEqual("HTTP 500", ex.Message);
            Assert.AreEqual("", ex.AgsCode);
            Assert.AreEqual(ErrorKind.ServerError, ex.Kind);
            StringAssert.Contains("<html>boom</html>", ex.ToString(), "raw body stays visible in logs");
        }

        [Test]
        public void StatusKinds()
        {
            Assert.AreEqual(ErrorKind.AuthError, new AccelByteServiceException(Resp(401, "")).Kind);
            Assert.AreEqual(ErrorKind.AuthError, new AccelByteServiceException(Resp(403, "")).Kind);
            Assert.AreEqual(ErrorKind.RateLimited, new AccelByteServiceException(Resp(429, "")).Kind);
            Assert.AreEqual(ErrorKind.ClientError, new AccelByteServiceException(Resp(400, "")).Kind);
            Assert.AreEqual(ErrorKind.ServerError, new AccelByteServiceException(Resp(503, "")).Kind);
        }

        [Test]
        public void StringErrorCode_IsAccepted()
        {
            var ex = new AccelByteServiceException(Resp(400, "{\"errorCode\":\"E-77\",\"errorMessage\":\"bad\"}"));
            Assert.AreEqual("E-77", ex.AgsCode);
            Assert.AreEqual("bad", ex.Message);
            Assert.AreEqual(0, ex.ErrorCode, "legacy numeric ErrorCode stays 0 for non-numeric codes");
        }

        [Test]
        public void EnsureSuccess_ReturnsResponseBelow400()
        {
            var r = Resp(204, "");
            Assert.AreSame(r, r.EnsureSuccess());
        }

        // -- preflight kinds ----------------------------------------------------------

        [Test]
        public void TokenFetchFailure_IsAuthError_OriginalExceptionRethrown_HandlerNotified()
        {
            var handler = new RecordingHandler();
            var client = new EventFiringHttpClient(http, null, handler);
            var builder = new HttpRequestBuilder(client, new FailingCreds())
                .Get("https://x.io/a").WithBearerToken(CancellationToken.None);

            var ex = Assert.ThrowsAsync<InvalidOperationException>(() => builder.ExecuteAsync(CancellationToken.None))!;

            var ctx = ErrorContext.Of(ex);
            Assert.AreEqual(ErrorKind.AuthError, ctx.Kind);
            Assert.AreEqual(ErrorSource.Auth, ctx.Source);
            Assert.AreSame(ex, ctx.Cause);
            Assert.AreEqual(1, handler.Seen.Count);
            Assert.AreEqual(ErrorKind.AuthError, handler.Seen[0].Kind);
            Assert.IsNull(http.LastRequest, "no HTTP attempt was made");
        }

        [Test]
        public void BodySerializationFailure_IsParseError()
        {
            var cyclic = new Dictionary<string, object>();
            cyclic["self"] = cyclic;
            Exception? thrown = null;
            try { new HttpRequestBuilder(http, creds).Post("https://x.io/a").WithJSONBody(cyclic); }
            catch (Exception e) { thrown = e; }

            Assert.IsNotNull(thrown);
            Assert.AreEqual(ErrorKind.ParseError, ErrorContext.Of(thrown!).Kind);
        }

        [Test]
        public void ConfigException_ClassifiesAsConfigError()
        {
            Assert.AreEqual(ErrorKind.ConfigError, ErrorContext.Of(new ConfigException("ConfigError: base_url is required")).Kind);
        }

        // -- transport failures --------------------------------------------------------

        [Test]
        public void TransportFailure_ContextAttached_AndOriginalExceptionRethrown()
        {
            var boom = new System.Net.Http.HttpRequestException("connection refused");
            http.ErrorToThrow = boom;
            var ex = Assert.ThrowsAsync<System.Net.Http.HttpRequestException>(
                () => new HttpRequestBuilder(http, creds).Get("https://x.io/a").ExecuteAsync(CancellationToken.None))!;
            Assert.AreSame(boom, ex);
            var ctx = ErrorContext.Of(ex);
            Assert.AreEqual(ErrorKind.NetworkUnreachable, ctx.Kind);
            Assert.AreEqual("https://x.io/a", ctx.Request.URL);
            Assert.IsNull(ctx.Response);
            Assert.AreEqual("connection refused", ctx.Message);
        }

        [Test]
        public void HttpClientTimeout_IsTimeout_NotCancelled()
        {
            http.ErrorToThrow = new TaskCanceledException("The request was canceled due to the configured HttpClient.Timeout");
            var ex = Assert.CatchAsync(() => new HttpRequestBuilder(http, creds).Get("https://x.io/a").ExecuteAsync(CancellationToken.None))!;
            Assert.AreEqual(ErrorKind.Timeout, ErrorContext.Of(ex).Kind);
        }

        [Test]
        public void CallerCancellation_IsCancelled()
        {
            using var cts = new CancellationTokenSource();
            cts.Cancel();
            http.ErrorToThrow = new TaskCanceledException();
            var ex = Assert.CatchAsync(() => new HttpRequestBuilder(http, creds).Get("https://x.io/a").ExecuteAsync(cts.Token))!;
            Assert.AreEqual(ErrorKind.Cancelled, ErrorContext.Of(ex).Kind);
        }

        // -- helpers ------------------------------------------------------------------

        [Test]
        public void ErrorContext_Of_UnknownException_IsUnknown_AndNeverNull()
        {
            var ctx = ErrorContext.Of(new ArgumentException("x"));
            Assert.AreEqual(ErrorKind.Unknown, ctx.Kind);
            Assert.IsNotNull(ctx.Request);
        }

        [Test]
        public void Result_Capture_ReturnsValueOrContext_AndRethrowsOriginal()
        {
            var ok = Async.Run(() => Result.CaptureAsync(() => Task.FromResult(5)));
            Assert.IsTrue(ok.IsOk);
            Assert.AreEqual(5, ok.Value);

            var svc = new AccelByteServiceException(Resp(404, "{\"errorCode\":1,\"errorMessage\":\"nope\"}"));
            var failed = Async.Run(() => Result.CaptureAsync<int>(() => throw svc));
            Assert.IsFalse(failed.IsOk);
            Assert.AreEqual("1", failed.Error.AgsCode);
            Assert.AreSame(svc, Assert.Throws<AccelByteServiceException>(() => failed.ThrowIfError()));
        }

        [Test]
        public void Result_Capture_DoesNotSwallowCancellation()
        {
            Assert.CatchAsync<OperationCanceledException>(
                () => Result.CaptureAsync<int>(() => throw new OperationCanceledException()));
        }

        [Test]
        public void JwtFailures_AreAuthErrorFromAuthSource()
        {
            var ex = new AccelByteServiceException("sig", ErrorKind.AuthError, null, ErrorSource.Auth);
            Assert.AreEqual(ErrorKind.AuthError, ex.Kind);
            Assert.AreEqual(ErrorSource.Auth, ex.Source);
        }
    }

    // Minimal base so FailingCreds only overrides what it needs.
    internal abstract class StubCredentialManagerBase : ICredentialManager
    {
        public abstract Task<string> GetValidTokenAsync(CancellationToken ct);
        public TokenData GetCurrentToken() => null!;
        public void StoreToken(TokenData t) { }
        public void ClearToken() { }
        public void SetRefreshFn(RefreshFunc fn) { }
        public void AddTokenListener(string id, TokenUpdateListener fn) { }
        public void RemoveTokenListener(string id) { }
        public Task<string> BearerAuthRejectedAsync(CancellationToken ct) => Task.FromResult("");
        public Task<string> LoadStoredRefreshTokenAsync() => Task.FromResult<string>(null!);
        public Task<Dictionary<string, string>> GetAuthHeadersAsync(CancellationToken ct = default)
            => Task.FromResult(new Dictionary<string, string>());
    }
}
