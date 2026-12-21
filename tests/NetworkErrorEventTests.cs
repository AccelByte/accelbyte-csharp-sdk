// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using AccelByte.SDK;

namespace AccelByte.SDK.Tests.EditMode
{
    public class NetworkErrorEventTests
    {
        // ── helpers ──────────────────────────────────────────────────────────

        private static HttpRequestBuilder Builder(IHttpClient http)
            => new HttpRequestBuilder(http, new StubCredentialManager());

        // IHttpRetry that always says "don't retry" — forces immediate exhaustion
        private class NoRetry : IHttpRetry
        {
            public (bool retry, TimeSpan delay) ShouldRetry(HttpRequest req, int attempt, HttpResponse resp, Exception err)
                => (false, TimeSpan.Zero);
        }

        // IHttpRetry that retries exactly once then stops
        private class RetryOnce : IHttpRetry
        {
            public (bool retry, TimeSpan delay) ShouldRetry(HttpRequest req, int attempt, HttpResponse resp, Exception err)
                => attempt == 1 ? (true, TimeSpan.Zero) : (false, TimeSpan.Zero);
        }

        // ── IHttpClient event surface ────────────────────────────────────────

        [Test]
        public void IHttpClient_HasOnNetworkErrorEvent()
        {
            // IHttpClient must expose an event that fires on network-level failures
            IHttpClient client = new StubHttpClient();
            bool fired = false;
            client.OnNetworkError += (req, ex) => fired = true;

            // we're just checking the event exists and can be subscribed — don't need to fire it here
            Assert.IsFalse(fired); // subscription didn't throw
        }

        [Test]
        public void IHttpClient_HasOnServerErrorEvent()
        {
            IHttpClient client = new StubHttpClient();
            bool fired = false;
            client.OnServerError += (req, resp) => fired = true;

            Assert.IsFalse(fired);
        }

        // ── DefaultHttpClient — OnNetworkError fires after final retry ───────

        [Test]
        public void DefaultHttpClient_OnNetworkError_FiresAfterExceptionAndNoRetry()
        {
            // Arrange
            var inner = new StubHttpClient { ErrorToThrow = new Exception("connection refused") };
            // wrap StubHttpClient in DefaultHttpClient-compatible: we need DefaultHttpClient
            // to fire the event, so we test via HttpRequestBuilder which calls _http.SendAsync.
            // Since DefaultHttpClient wraps System.Net.Http — use EventFiringHttpClient instead.
            var client = new EventFiringHttpClient(inner);

            Exception capturedEx = null;
            HttpRequest capturedReq = null;
            client.OnNetworkError += (req, ex) => { capturedReq = req; capturedEx = ex; };

            // Act — no retry policy, so exception = final failure
            Assert.Throws<Exception>(() =>
                Async.Run(() => Builder(client).Get("https://example.com").ExecuteAsync(CancellationToken.None)));

            // Assert
            Assert.IsNotNull(capturedEx);
            Assert.AreEqual("connection refused", capturedEx.Message);
            Assert.IsNotNull(capturedReq);
        }

        [Test]
        public void DefaultHttpClient_OnNetworkError_DoesNotFireOnSuccess()
        {
            var inner = new StubHttpClient { ResponseToReturn = new HttpResponse { StatusCode = 200 } };
            var client = new EventFiringHttpClient(inner);

            bool fired = false;
            client.OnNetworkError += (_, __) => fired = true;

            Async.Run(() => Builder(client).Get("https://example.com").ExecuteAsync(CancellationToken.None));

            Assert.IsFalse(fired);
        }

        [Test]
        public void DefaultHttpClient_OnNetworkError_FiresAfterRetryExhaustion()
        {
            // Retries once, then fails — event should fire exactly once (after final attempt)
            int errorEventCount = 0;
            var inner = new StubHttpClient { ErrorToThrow = new Exception("timeout") };
            var client = new EventFiringHttpClient(inner);
            client.OnNetworkError += (_, __) => errorEventCount++;

            Assert.Throws<Exception>(() =>
                Async.Run(() => new HttpRequestBuilder(client, new StubCredentialManager())
                    .WithRetry(new RetryOnce())
                    .Get("https://example.com")
                    .ExecuteAsync(CancellationToken.None)));

            Assert.AreEqual(1, errorEventCount);
        }

        // ── DefaultHttpClient — OnServerError fires on 5xx ───────────────────

        [Test]
        public void DefaultHttpClient_OnServerError_FiresOn500Response()
        {
            var inner = new StubHttpClient { ResponseToReturn = new HttpResponse { StatusCode = 500 } };
            var client = new EventFiringHttpClient(inner);

            HttpResponse capturedResp = null;
            client.OnServerError += (req, resp) => capturedResp = resp;

            Async.Run(() => Builder(client).Get("https://example.com").ExecuteAsync(CancellationToken.None));

            Assert.IsNotNull(capturedResp);
            Assert.AreEqual(500, capturedResp.StatusCode);
        }

        [Test]
        public void DefaultHttpClient_OnServerError_FiresOn503Response()
        {
            var inner = new StubHttpClient { ResponseToReturn = new HttpResponse { StatusCode = 503 } };
            var client = new EventFiringHttpClient(inner);

            HttpResponse capturedResp = null;
            client.OnServerError += (_, resp) => capturedResp = resp;

            Async.Run(() => Builder(client).Get("https://example.com").ExecuteAsync(CancellationToken.None));

            Assert.IsNotNull(capturedResp);
            Assert.AreEqual(503, capturedResp.StatusCode);
        }

        [Test]
        public void DefaultHttpClient_OnServerError_DoesNotFireOn200()
        {
            var inner = new StubHttpClient { ResponseToReturn = new HttpResponse { StatusCode = 200 } };
            var client = new EventFiringHttpClient(inner);

            bool fired = false;
            client.OnServerError += (_, __) => fired = true;

            Async.Run(() => Builder(client).Get("https://example.com").ExecuteAsync(CancellationToken.None));

            Assert.IsFalse(fired);
        }

        [Test]
        public void DefaultHttpClient_OnServerError_DoesNotFireOn404()
        {
            // 4xx is a client error — not a server error, should not fire
            var inner = new StubHttpClient { ResponseToReturn = new HttpResponse { StatusCode = 404 } };
            var client = new EventFiringHttpClient(inner);

            bool fired = false;
            client.OnServerError += (_, __) => fired = true;

            Async.Run(() => Builder(client).Get("https://example.com").ExecuteAsync(CancellationToken.None));

            Assert.IsFalse(fired);
        }

        [Test]
        public void DefaultHttpClient_OnServerError_FiresAfterRetryExhaustion_ExactlyOnce()
        {
            // Server keeps returning 500 — fires once after final attempt
            int count = 0;
            var inner = new StubHttpClient { ResponseToReturn = new HttpResponse { StatusCode = 500 } };
            var client = new EventFiringHttpClient(inner);
            client.OnServerError += (_, __) => count++;

            Async.Run(() => new HttpRequestBuilder(client, new StubCredentialManager())
                .WithRetry(new RetryOnce())
                .Get("https://example.com")
                .ExecuteAsync(CancellationToken.None));

            Assert.AreEqual(1, count);
        }

        // ── AccelByteConfig.WithNetworkErrorHandler ──────────────────────────

        [Test]
        public void AccelByteConfig_WithNetworkErrorHandler_WiresOnNetworkError()
        {
            bool networkFired = false;
            var inner = new StubHttpClient { ErrorToThrow = new Exception("net fail") };
            var client = new EventFiringHttpClient(inner);

            // WithNetworkErrorHandler should subscribe to OnNetworkError
            new AccelByteConfig().WithNetworkErrorHandler(
                onNetworkError: (req, ex) => networkFired = true,
                onServerError: null,
                httpClient: client);

            Assert.Throws<Exception>(() =>
                Async.Run(() => Builder(client).Get("https://example.com").ExecuteAsync(CancellationToken.None)));

            Assert.IsTrue(networkFired);
        }

        [Test]
        public void AccelByteConfig_WithNetworkErrorHandler_WiresOnServerError()
        {
            bool serverFired = false;
            var inner = new StubHttpClient { ResponseToReturn = new HttpResponse { StatusCode = 502 } };
            var client = new EventFiringHttpClient(inner);

            new AccelByteConfig().WithNetworkErrorHandler(
                onNetworkError: null,
                onServerError: (req, resp) => serverFired = true,
                httpClient: client);

            Async.Run(() => Builder(client).Get("https://example.com").ExecuteAsync(CancellationToken.None));

            Assert.IsTrue(serverFired);
        }
    }
}
