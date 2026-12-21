// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using AccelByte.SDK;

namespace AccelByte.SDK.Tests.EditMode
{
    public class HttpCacheIsolationTests
    {
        private class TokenCreds : StubCredentialManagerBase
        {
            public string Token = "token-a";
            public override Task<string> GetValidTokenAsync(CancellationToken ct = default) => Task.FromResult(Token);
        }

        private class CountingHttp : IHttpClient
        {
            public int Sent;

            public event Action<HttpRequest, Exception> OnNetworkError;
            public event Action<HttpRequest, HttpResponse> OnServerError;

            public Task<HttpResponse> SendAsync(HttpRequest req, CancellationToken ct)
            {
                Sent++;
                return Task.FromResult(new HttpResponse
                {
                    StatusCode = 200,
                    Body = System.Text.Encoding.UTF8.GetBytes("body"),
                    Headers = new Dictionary<string, List<string>> { ["Cache-Control"] = new List<string> { "max-age=60" } },
                });
            }
        }

        [Test]
        public void ACachedResponseIsNeverServedToAnotherUser()
        {
            var http = new CountingHttp();
            var cache = new InMemoryCache();
            var creds = new TokenCreds();

            var first = new HttpRequestBuilder(http, creds, cache).Get("https://x.io/profile").WithBearerToken(CancellationToken.None)
                .ExecuteAsync(CancellationToken.None).GetAwaiter().GetResult();
            Assert.AreEqual(1, http.Sent);

            // The same user is served from the cache: the transport is not hit again.
            new HttpRequestBuilder(http, creds, cache).Get("https://x.io/profile").WithBearerToken(CancellationToken.None)
                .ExecuteAsync(CancellationToken.None).GetAwaiter().GetResult();
            Assert.AreEqual(1, http.Sent);

            // Another user asks for the same URL: a cache miss, the request goes out.
            creds.Token = "token-b";
            new HttpRequestBuilder(http, creds, cache).Get("https://x.io/profile").WithBearerToken(CancellationToken.None)
                .ExecuteAsync(CancellationToken.None).GetAwaiter().GetResult();
            Assert.AreEqual(2, http.Sent);
        }
    }

    public class InMemoryCacheBoundTests
    {
        [Test]
        public void TheLeastRecentlyUsedEntryIsEvictedFirst()
        {
            var cache = new InMemoryCache(maxEntries: 3);
            cache.Set("a", new byte[] { 1 }, TimeSpan.FromMinutes(1));
            cache.Set("b", new byte[] { 2 }, TimeSpan.FromMinutes(1));
            cache.Set("c", new byte[] { 3 }, TimeSpan.FromMinutes(1));
            Assert.IsNotNull(cache.Get("a")); // a is now the most recently used

            cache.Set("d", new byte[] { 4 }, TimeSpan.FromMinutes(1));

            Assert.AreEqual(3, cache.Size());
            Assert.IsNull(cache.Get("b"));    // b was the least recently used
            Assert.IsNotNull(cache.Get("a"));
            Assert.IsNotNull(cache.Get("c"));
            Assert.IsNotNull(cache.Get("d"));
        }

        [Test]
        public void OverwritingAKeyDoesNotGrowTheCache()
        {
            var cache = new InMemoryCache(maxEntries: 2);
            for (int i = 0; i < 10; i++) cache.Set("k", new byte[] { (byte)i }, TimeSpan.FromMinutes(1));
            Assert.AreEqual(1, cache.Size());
            Assert.AreEqual((byte)9, cache.Get("k")[0]);
        }
    }
}
