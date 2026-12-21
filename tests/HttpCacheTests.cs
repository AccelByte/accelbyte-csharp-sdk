// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Edit Mode tests for HttpRequestBuilder cache integration.
//
// Two paths:
//   Implicit — server sends Cache-Control header; SDK caches automatically (no developer action)
//   Explicit — developer calls .WithCache(ttl); overrides or supplements server header
//
// no-store from server always wins — blocks both paths.

using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using NUnit.Framework;
using AccelByte.SDK;

namespace AccelByte.SDK.Tests.EditMode
{
    public class HttpCacheTests
    {
        private CountingStubHttpClient _http;
        private StubCredentialManager  _creds;
        private InMemoryCache          _cache;

        private HttpRequestBuilder Builder() => new HttpRequestBuilder(_http, _creds, _cache);

        private static HttpResponse OkResponse(string body, Dictionary<string, List<string>> headers = null)
            => new HttpResponse
            {
                StatusCode = 200,
                Body       = Encoding.UTF8.GetBytes(body),
                Headers    = headers ?? new Dictionary<string, List<string>>()
            };

        private static Dictionary<string, List<string>> CacheControl(string value)
            => new Dictionary<string, List<string>> { ["Cache-Control"] = new List<string> { value } };

        [SetUp]
        public void SetUp()
        {
            _http  = new CountingStubHttpClient();
            _creds = new StubCredentialManager();
            _cache = new InMemoryCache();
        }

        // ══════════════════════════════════════════════════════════════
        // IMPLICIT PATH — server Cache-Control header drives caching
        // ══════════════════════════════════════════════════════════════

        [Test]
        public void Implicit_MaxAge_CachesResponse_AutomaticallyOnSecondCall()
        {
            _http.ResponseToReturn = OkResponse("catalog-data", CacheControl("max-age=60"));

            Async.Run(() => Builder().Get("https://example.com/catalog").ExecuteAsync(CancellationToken.None));
            _http.SendCount = 0;

            var resp = Async.Run(() => Builder().Get("https://example.com/catalog").ExecuteAsync(CancellationToken.None));

            Assert.AreEqual(0, _http.SendCount, "Cache-Control max-age should cache implicitly; second call must not hit network");
            Assert.AreEqual("catalog-data", Encoding.UTF8.GetString(resp.Body));
        }

        [Test]
        public void WithoutCache_NeverReadsOrStores_ButOtherRequestsStillCache()
        {
            _http.ResponseToReturn = OkResponse("v1", CacheControl("max-age=60"));
            Async.Run(() => Builder().Get("https://example.com/fresh").WithoutCache().ExecuteAsync(CancellationToken.None));
            Async.Run(() => Builder().Get("https://example.com/fresh").WithoutCache().ExecuteAsync(CancellationToken.None));
            Assert.AreEqual(2, _http.SendCount, "opt-out requests always hit the network");

            // nothing was stored by the opt-out requests, and an ordinary request does not read what they would have stored
            _http.SendCount = 0;
            Async.Run(() => Builder().Get("https://example.com/fresh").ExecuteAsync(CancellationToken.None));
            Assert.AreEqual(1, _http.SendCount);
            Async.Run(() => Builder().Get("https://example.com/fresh").ExecuteAsync(CancellationToken.None));
            Assert.AreEqual(1, _http.SendCount, "ordinary requests keep caching");
            _http.ResponseToReturn = OkResponse("v2", CacheControl("max-age=60"));
            var r = Async.Run(() => Builder().Get("https://example.com/fresh").WithoutCache().ExecuteAsync(CancellationToken.None));
            Assert.AreEqual("v2", Encoding.UTF8.GetString(r.Body), "opt-out ignores a cached entry");
        }

        [Test]
        public void Implicit_NoHeader_DoesNotCache()
        {
            _http.ResponseToReturn = OkResponse("fresh-data");

            Async.Run(() => Builder().Get("https://example.com/no-header").ExecuteAsync(CancellationToken.None));
            Async.Run(() => Builder().Get("https://example.com/no-header").ExecuteAsync(CancellationToken.None));

            Assert.AreEqual(2, _http.SendCount, "No Cache-Control header means no implicit caching");
        }

        [Test]
        public void Implicit_Immutable_CachesResponse()
        {
            _http.ResponseToReturn = OkResponse("static-asset", CacheControl("immutable"));

            Async.Run(() => Builder().Get("https://example.com/static").ExecuteAsync(CancellationToken.None));
            _http.SendCount = 0;

            Async.Run(() => Builder().Get("https://example.com/static").ExecuteAsync(CancellationToken.None));

            Assert.AreEqual(0, _http.SendCount, "Cache-Control immutable should cache implicitly");
        }

        [Test]
        public void Implicit_NoStore_NeverCaches()
        {
            _http.ResponseToReturn = OkResponse("private-data", CacheControl("no-store"));

            Async.Run(() => Builder().Get("https://example.com/private").ExecuteAsync(CancellationToken.None));
            Async.Run(() => Builder().Get("https://example.com/private").ExecuteAsync(CancellationToken.None));

            Assert.AreEqual(2, _http.SendCount, "Cache-Control no-store must never cache");
        }

        [Test]
        public void Implicit_NoStore_BlocksExplicitWithCacheToo()
        {
            // Even if the developer calls .WithCache(), no-store from server must win.
            _http.ResponseToReturn = OkResponse("protected-data", CacheControl("no-store"));

            Async.Run(() => Builder().Get("https://example.com/protected").WithCache(TimeSpan.FromSeconds(60)).ExecuteAsync(CancellationToken.None));
            Async.Run(() => Builder().Get("https://example.com/protected").WithCache(TimeSpan.FromSeconds(60)).ExecuteAsync(CancellationToken.None));

            Assert.AreEqual(2, _http.SendCount, "no-store must block explicit WithCache — server policy wins");
        }

        // ══════════════════════════════════════════════════════════════
        // EXPLICIT PATH — .WithCache(ttl) overrides / supplements
        // ══════════════════════════════════════════════════════════════

        [Test]
        public void Explicit_WithCache_CachesWhenNoServerHeader()
        {
            // Server sends no Cache-Control — explicit WithCache still caches.
            _http.ResponseToReturn = OkResponse("game-data");

            Async.Run(() => Builder().Get("https://example.com/game").WithCache(TimeSpan.FromSeconds(30)).ExecuteAsync(CancellationToken.None));
            _http.SendCount = 0;

            var resp = Async.Run(() => Builder().Get("https://example.com/game").WithCache(TimeSpan.FromSeconds(30)).ExecuteAsync(CancellationToken.None));

            Assert.AreEqual(0, _http.SendCount, "Explicit WithCache must cache even without server header");
            Assert.AreEqual("game-data", Encoding.UTF8.GetString(resp.Body));
        }

        [Test]
        public void Explicit_ZeroTtl_DoesNotCache()
        {
            _http.ResponseToReturn = OkResponse("data");

            Async.Run(() => Builder().Get("https://example.com/data").WithCache(TimeSpan.Zero).ExecuteAsync(CancellationToken.None));
            Async.Run(() => Builder().Get("https://example.com/data").WithCache(TimeSpan.Zero).ExecuteAsync(CancellationToken.None));

            Assert.AreEqual(2, _http.SendCount, "Zero TTL disables explicit caching");
        }

        // ══════════════════════════════════════════════════════════════
        // SHARED BEHAVIOUR
        // ══════════════════════════════════════════════════════════════

        [Test]
        public void CacheHit_Returns200_WithCachedBody()
        {
            _http.ResponseToReturn = OkResponse("cached-body", CacheControl("max-age=60"));

            Async.Run(() => Builder().Get("https://example.com/res").ExecuteAsync(CancellationToken.None));
            _http.SendCount = 0;

            var resp = Async.Run(() => Builder().Get("https://example.com/res").ExecuteAsync(CancellationToken.None));

            Assert.AreEqual(200, resp.StatusCode);
            Assert.AreEqual("cached-body", Encoding.UTF8.GetString(resp.Body));
        }

        [Test]
        public void DifferentQueryParams_CachedSeparately()
        {
            _http.ResponseToReturn = OkResponse("page", CacheControl("max-age=60"));

            Async.Run(() => Builder().Get("https://example.com/q").WithQueryParam("page", "1").ExecuteAsync(CancellationToken.None));
            Async.Run(() => Builder().Get("https://example.com/q").WithQueryParam("page", "2").ExecuteAsync(CancellationToken.None));

            Assert.AreEqual(2, _http.SendCount, "Different query params = different cache keys");
        }

        [Test]
        public void Post_BypassesCache_Always()
        {
            _http.ResponseToReturn = OkResponse("result", CacheControl("max-age=60"));

            Async.Run(() => Builder().Post("https://example.com/items").ExecuteAsync(CancellationToken.None));
            Async.Run(() => Builder().Post("https://example.com/items").ExecuteAsync(CancellationToken.None));

            Assert.AreEqual(2, _http.SendCount, "POST must never be cached regardless of Cache-Control");
        }

        [Test]
        public void ErrorResponse_NotCached()
        {
            _http.ResponseToReturn = new HttpResponse { StatusCode = 500, Body = new byte[0], Headers = CacheControl("max-age=60") };

            Async.Run(() => Builder().Get("https://example.com/fail").ExecuteAsync(CancellationToken.None));

            Assert.IsNull(_cache.Get("https://example.com/fail"), "5xx responses must not be cached");
        }

        [Test]
        public void NullBody_StoredAsSafeEmpty_NoThrow()
        {
            _http.ResponseToReturn = new HttpResponse { StatusCode = 200, Body = null, Headers = CacheControl("max-age=30") };

            Assert.DoesNotThrow(() =>
                Async.Run(() => Builder().Get("https://example.com/null-body").ExecuteAsync(CancellationToken.None)));
        }

        [Test]
        public void NoOpCache_IsPassThrough_NoThrow()
        {
            var builder = new HttpRequestBuilder(_http, _creds, new NoOpCache());
            _http.ResponseToReturn = OkResponse("data", CacheControl("max-age=60"));

            Assert.DoesNotThrow(() =>
                Async.Run(() => builder.Get("https://example.com/noop").ExecuteAsync(CancellationToken.None)));

            Assert.AreEqual(1, _http.SendCount, "NoOpCache must still forward the request");
        }
    }

    // ── Test-local stub — StubHttpClient with send counter ───────────────────────

    internal class CountingStubHttpClient : IHttpClient
    {
        public HttpRequest  LastRequest      { get; private set; }
        public HttpResponse ResponseToReturn { get; set; } = new HttpResponse { StatusCode = 200, Body = new byte[0], Headers = new Dictionary<string, List<string>>() };
        public int          SendCount        { get; set; }

#pragma warning disable 67
        public event System.Action<HttpRequest, System.Exception> OnNetworkError;
        public event System.Action<HttpRequest, HttpResponse> OnServerError;
#pragma warning restore 67

        public System.Threading.Tasks.Task<HttpResponse> SendAsync(HttpRequest req, System.Threading.CancellationToken ct)
        {
            LastRequest = req;
            SendCount++;
            return System.Threading.Tasks.Task.FromResult(ResponseToReturn);
        }
    }
}
