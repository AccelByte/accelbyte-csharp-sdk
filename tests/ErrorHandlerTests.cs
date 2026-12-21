// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using AccelByte.SDK;
using NUnit.Framework;

namespace AccelByte.SDK.Tests.EditMode
{
    [TestFixture]
    public class ErrorHandlerTests
    {
        [Test]
        public void IErrorContext_HasAllRequiredFields()
        {
            // Compile-time check — if IErrorContext is missing any field this won't compile
            IErrorContext ctx = new StubErrorContext();
            Assert.IsNotNull(ctx.Source.ToString());
            Assert.IsNotNull(ctx.SdkVersion);
            Assert.IsNotNull(ctx.Timestamp);
            // HTTP fields
            Assert.IsNull(ctx.Request);
            Assert.IsNull(ctx.Response);
            Assert.AreEqual("", ctx.AgsCode);
            // WS fields
            Assert.IsNull(ctx.WsServiceName);
            Assert.IsNull(ctx.WsMessageType);
            Assert.IsNull(ctx.WsCloseCode);
        }

        [Test]
        public void WithErrorHandler_StoresHandler()
        {
            var handler = new CapturingErrorHandler();
            var cfg = new AccelByteConfig()
                .WithBaseURL("https://test.accelbyte.io")
                .WithClientID("client-abc")
                .WithNamespace("mygame")
                .WithErrorHandler(handler);

            // AccelByteInstance should not throw
            var sdk = new AccelByteInstance(cfg);
            Assert.IsNotNull(sdk);
        }

        [Test]
        public void WithErrorHandler_AcceptsNull_NoThrow()
        {
            var cfg = new AccelByteConfig()
                .WithBaseURL("https://test.accelbyte.io")
                .WithClientID("client-abc")
                .WithNamespace("mygame")
                .WithErrorHandler(null);

            Assert.DoesNotThrow(() => new AccelByteInstance(cfg));
        }

        [Test]
        public void HttpErrorContext_NetworkError_HasCorrectFields()
        {
            var req = new HttpRequest { Method = "GET", URL = "https://test.io/v1/foo" };
            var ex  = new System.Net.Http.HttpRequestException("connection refused");
            var ctx = HttpErrorContext.ForNetworkError(req, ex, TimeSpan.FromMilliseconds(250));

            Assert.AreEqual(ErrorSource.Http,             ctx.Source);
            Assert.AreEqual(ErrorKind.NetworkUnreachable, ctx.Kind);
            Assert.AreEqual(ex,                           ctx.Cause);
            Assert.AreEqual("connection refused", ctx.Message);   // Porting Guide 12: underlying error string
            Assert.IsNotNull(ctx.SdkVersion);
            Assert.IsNotNull(ctx.Timestamp);
            Assert.AreEqual(TimeSpan.FromMilliseconds(250), ctx.Duration);
            Assert.IsNull(ctx.Response);
            Assert.AreEqual("", ctx.AgsCode);
            Assert.IsNull(ctx.WsServiceName);
        }

        [Test]
        public void HttpErrorContext_ServerError_ExtractsAgsCode()
        {
            var req  = new HttpRequest { Method = "POST", URL = "https://test.io/v1/bar" };
            var body = System.Text.Encoding.UTF8.GetBytes("{\"errorCode\":20003,\"errorMessage\":\"unauthorized\"}");
            var resp = new HttpResponse
            {
                StatusCode = 401,
                Body       = body,
                Headers    = new System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<string>>
                {
                    ["X-Ab-TraceID"] = new System.Collections.Generic.List<string> { "trace-abc-123" }
                }
            };
            var ctx = HttpErrorContext.ForServerError(req, resp, TimeSpan.FromMilliseconds(100));

            Assert.AreEqual(ErrorSource.Http,    ctx.Source);
            Assert.AreEqual(ErrorKind.AuthError, ctx.Kind);
            Assert.AreEqual("20003",             ctx.AgsCode);
            Assert.AreEqual("trace-abc-123",     ctx.RequestId);
            Assert.IsNotNull(ctx.Response);
        }

        [Test]
        public void ErrorHandler_ServerError_AgsCodeExtracted()
        {
            // Verify AgsCode is populated from JSON body on server errors
            var req  = new HttpRequest { Method = "GET", URL = "https://test.io/v1/x" };
            var body = System.Text.Encoding.UTF8.GetBytes(
                "{\"errorCode\":20003,\"errorMessage\":\"token expired\"}");
            var resp = new HttpResponse
            {
                StatusCode = 401,
                Body       = body,
                Headers    = new System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<string>>()
            };

            var ctx = HttpErrorContext.ForServerError(req, resp, TimeSpan.FromMilliseconds(50));
            Assert.AreEqual("20003", ctx.AgsCode);
            Assert.AreEqual(ErrorKind.AuthError, ctx.Kind);
        }

        [Test]
        public void ErrorHandler_ServerError_RequestIdExtracted()
        {
            var req  = new HttpRequest { Method = "GET", URL = "https://test.io/v1/x" };
            var resp = new HttpResponse
            {
                StatusCode = 500,
                Body       = null,
                Headers    = new System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<string>>
                {
                    ["X-Ab-TraceID"] = new System.Collections.Generic.List<string> { "trace-xyz-999" }
                }
            };

            var ctx = HttpErrorContext.ForServerError(req, resp, TimeSpan.FromMilliseconds(80));
            Assert.AreEqual("trace-xyz-999", ctx.RequestId);
            Assert.AreEqual(ErrorSource.Http, ctx.Source);
        }

        [Test]
        public void ErrorHandler_CalledOnce_PerFailure()
        {
            var handler = new CapturingErrorHandler();
            var failing = new AlwaysFailingHttpClient();
            var sdk = new AccelByteInstance(
                new AccelByteConfig()
                    .WithBaseURL("https://test.accelbyte.io")
                    .WithClientID("client-abc")
                    .WithNamespace("mygame")
                    .WithHttpClient(failing)
                    .WithErrorHandler(handler));

            // Two separate failing calls
            Assert.ThrowsAsync<System.Net.Http.HttpRequestException>(() =>
                sdk.Raw().Get("https://test.accelbyte.io/v1/a").ExecuteAsync(default));
            Assert.ThrowsAsync<System.Net.Http.HttpRequestException>(() =>
                sdk.Raw().Get("https://test.accelbyte.io/v1/b").ExecuteAsync(default));

            Assert.AreEqual(2, handler.CallCount);
        }
    }

    internal class StubErrorContext : IErrorContext
    {
        public RequestInfo   Request        => null;
        public ResponseInfo  Response       => null;
        public TimeSpan?     Duration       => null;
        public ErrorKind     Kind           => ErrorKind.Unknown;
        public string        AgsCode        => "";
        public bool          IsRetryable    => false;
        public string        Message        => "stub";
        public Exception     Cause          => null;
        public ErrorSource   Source         => ErrorSource.Http;
        public string        SdkVersion     => "0.0.0";
        public string        RequestId      => null;
        public DateTime      Timestamp      => DateTime.UtcNow;
        public string        WsServiceName  => null;
        public string        WsMessageType  => null;
        public WsCloseCode?  WsCloseCode    => null;
    }

    internal class CapturingErrorHandler : IErrorHandler
    {
        public IErrorContext LastError { get; private set; }
        public int CallCount { get; private set; }
        public bool Suppress { get; set; }

        public bool OnError(IErrorContext ctx)
        {
            LastError = ctx;
            CallCount++;
            return Suppress;
        }
    }

    internal class AlwaysFailingHttpClient : IHttpClient
    {
#pragma warning disable 67
        public event System.Action<HttpRequest, System.Exception>   OnNetworkError;
        public event System.Action<HttpRequest, HttpResponse>       OnServerError;
#pragma warning restore 67

        public System.Threading.Tasks.Task<HttpResponse> SendAsync(
            HttpRequest req, System.Threading.CancellationToken ct)
            => throw new System.Net.Http.HttpRequestException("simulated network failure");
    }

    [TestFixture]
    public class ErrorHandlerWiringTests
    {
        [Test]
        public void ErrorHandler_InvokedOnNetworkError()
        {
            var handler = new CapturingErrorHandler();
            var failing = new AlwaysFailingHttpClient();
            var sdk = new AccelByteInstance(
                new AccelByteConfig()
                    .WithBaseURL("https://test.accelbyte.io")
                    .WithClientID("client-abc")
                    .WithNamespace("mygame")
                    .WithHttpClient(failing)
                    .WithErrorHandler(handler));

            Assert.ThrowsAsync<System.Net.Http.HttpRequestException>(() =>
                sdk.Raw().Get("https://test.accelbyte.io/v1/test").ExecuteAsync(default));

            Assert.AreEqual(1, handler.CallCount);
            Assert.AreEqual(ErrorSource.Http, handler.LastError.Source);
            Assert.AreEqual(ErrorKind.NetworkUnreachable, handler.LastError.Kind);
        }

        [Test]
        public void ErrorHandler_SuppressTrue_ExceptionStillPropagates()
        {
            // Suppression controls SDK logging only — the exception still propagates to caller
            var handler = new CapturingErrorHandler { Suppress = true };
            var failing = new AlwaysFailingHttpClient();
            var sdk = new AccelByteInstance(
                new AccelByteConfig()
                    .WithBaseURL("https://test.accelbyte.io")
                    .WithClientID("client-abc")
                    .WithNamespace("mygame")
                    .WithHttpClient(failing)
                    .WithErrorHandler(handler));

            // Even with Suppress=true the exception propagates — suppression only stops SDK logging
            Assert.ThrowsAsync<System.Net.Http.HttpRequestException>(() =>
                sdk.Raw().Get("https://test.accelbyte.io/v1/test").ExecuteAsync(default));

            Assert.AreEqual(1, handler.CallCount);
        }

        [Test]
        public void ErrorHandler_NullHandler_NoThrow()
        {
            // No handler registered — SDK logs as before, no exception from handler path
            var failing = new AlwaysFailingHttpClient();
            var sdk = new AccelByteInstance(
                new AccelByteConfig()
                    .WithBaseURL("https://test.accelbyte.io")
                    .WithClientID("client-abc")
                    .WithNamespace("mygame")
                    .WithHttpClient(failing));

            Assert.ThrowsAsync<System.Net.Http.HttpRequestException>(() =>
                sdk.Raw().Get("https://test.accelbyte.io/v1/test").ExecuteAsync(default));
        }
    }
}
