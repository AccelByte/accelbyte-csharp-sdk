// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System.Text;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using Newtonsoft.Json;
using AccelByte.SDK;
using AccelByte.SDK.Auth;
using AccelByte.SDK.Auth.Models;
using AccelByte.SDK.Tests.EditMode;

namespace AccelByte.SDK.Tests.EditMode.Auth
{
    public class JwksCacheTests
    {
        // Minimal mock IHttpClient that returns a fixed JWKS JSON body
        private class MockHttpClient : IHttpClient
        {
            public int CallCount { get; private set; }

            private string _responseJson;
            public void SetBody(string json) { _responseJson = json; }
            public MockHttpClient(string responseJson) { _responseJson = responseJson; }

#pragma warning disable 67
            public event System.Action<HttpRequest, System.Exception> OnNetworkError;
            public event System.Action<HttpRequest, HttpResponse> OnServerError;
#pragma warning restore 67

            public Task<HttpResponse> SendAsync(HttpRequest req, CancellationToken ct)
            {
                CallCount++;
                return Task.FromResult(new HttpResponse
                {
                    StatusCode = 200,
                    Body = Encoding.UTF8.GetBytes(_responseJson),
                });
            }
        }

        private static string MakeJwksJson(params string[] kids)
        {
            var keyObjs = new System.Collections.Generic.List<object>();
            foreach (var kid in kids)
                keyObjs.Add(new { kty = "RSA", use = "sig", kid, n = "modulus", e = "AQAB" });
            return JsonConvert.SerializeObject(new { keys = keyObjs });
        }

        private static IConfigProvider MakeConfig() =>
            new InMemorySettings("https://test.example.com", "client", "secret", "ns");

        [Test]
        public void GetKeyAsync_FirstCall_FetchesFromHttp()
        {
            var mock = new MockHttpClient(MakeJwksJson("kid-1"));
            var cache = new JwksCache(mock, MakeConfig());

            var key = Async.Run(() => cache.GetKeyAsync("kid-1", CancellationToken.None));

            Assert.AreEqual(1, mock.CallCount);
            Assert.AreEqual("kid-1", key.Kid);
        }

        [Test]
        public void GetKeyAsync_SecondCallSameKid_NoDuplicateFetch()
        {
            var mock = new MockHttpClient(MakeJwksJson("kid-1"));
            var cache = new JwksCache(mock, MakeConfig());

            Async.Run(() => cache.GetKeyAsync("kid-1", CancellationToken.None));
            Async.Run(() => cache.GetKeyAsync("kid-1", CancellationToken.None));

            Assert.AreEqual(1, mock.CallCount, "JWKS should be fetched only once");
        }

        [Test]
        public void GetKeyAsync_KidMiss_RefetchesOnce_ThenThrows()
        {
            // JWKS contains kid-1, but we ask for kid-999
            var mock = new MockHttpClient(MakeJwksJson("kid-1"));
            var cache = new JwksCache(mock, MakeConfig());

            Assert.Throws<AccelByteServiceException>(() =>
                Async.Run(() => cache.GetKeyAsync("kid-999", CancellationToken.None)));

            // Should have fetched exactly twice: initial + one retry
            Assert.AreEqual(2, mock.CallCount, "Should refetch once on kid miss before throwing");
        }

        // Records what the cache logs, so the test can assert an attacker-controlled kid never reaches Warn/Error.
        private sealed class RecordingDebugger : NoOpDebugger, IDebugger
        {
            public readonly System.Collections.Generic.List<string> Warnings = new System.Collections.Generic.List<string>();
            public readonly System.Collections.Generic.List<string> Messages = new System.Collections.Generic.List<string>();
            public new void Warn(string msg, params LogField[] fields) { Warnings.Add(msg); Messages.Add(msg); }
            public new void Error(string msg, params LogField[] fields) { Warnings.Add(msg); Messages.Add(msg); }
            public new void Debug(string msg, params LogField[] fields) { Messages.Add(msg); }
        }

        [Test]
        public void GetKeyAsync_UnknownKidFlood_MakesAtMostTwoFetches()
        {
            var mock = new MockHttpClient(MakeJwksJson("kid-1"));
            var cache = new JwksCache(mock, MakeConfig());

            for (int i = 0; i < 100; i++)
            {
                var id = "fake-" + i;
                Assert.Throws<AccelByteServiceException>(() => Async.Run(() => cache.GetKeyAsync(id, CancellationToken.None)));
            }

            Assert.LessOrEqual(mock.CallCount, 2);
        }

        [Test]
        public void GetKeyAsync_OverLongKid_MakesNoFetch()
        {
            var mock = new MockHttpClient(MakeJwksJson("kid-1"));
            var cache = new JwksCache(mock, MakeConfig());

            Assert.Throws<AccelByteServiceException>(() =>
                Async.Run(() => cache.GetKeyAsync(new string('k', 257), CancellationToken.None)));

            Assert.AreEqual(0, mock.CallCount);
        }

        [Test]
        public void GetKeyAsync_KidMissAfterLoad_IsOneFetchPerMiss()
        {
            var mock = new MockHttpClient(MakeJwksJson("kid-1"));
            var cache = new JwksCache(mock, MakeConfig());
            Async.Run(() => cache.GetKeyAsync("kid-1", CancellationToken.None));

            Assert.Throws<AccelByteServiceException>(() => Async.Run(() => cache.GetKeyAsync("kid-x", CancellationToken.None)));

            Assert.AreEqual(2, mock.CallCount, "one initial fetch plus exactly one fetch for the miss");
        }

        [Test]
        public void GetKeyAsync_RotatedKid_ResolvesAfterTheMissInterval()
        {
            var mock = new MockHttpClient(MakeJwksJson("kid-1"));
            var now = System.DateTime.UtcNow;
            var cache = new JwksCache(mock, MakeConfig()) { UtcNow = () => now };
            Async.Run(() => cache.GetKeyAsync("kid-1", CancellationToken.None));
            Assert.Throws<AccelByteServiceException>(() => Async.Run(() => cache.GetKeyAsync("kid-2", CancellationToken.None)));
            Assert.AreEqual(2, mock.CallCount);

            mock.SetBody(MakeJwksJson("kid-1", "kid-2")); // key rotated
            Assert.Throws<AccelByteServiceException>(() => Async.Run(() => cache.GetKeyAsync("kid-2", CancellationToken.None)));
            Assert.AreEqual(2, mock.CallCount, "inside the interval: no refetch");

            now = now.AddSeconds(31);
            var key = Async.Run(() => cache.GetKeyAsync("kid-2", CancellationToken.None));
            Assert.AreEqual("kid-2", key.Kid);
            Assert.AreEqual(3, mock.CallCount);
        }

        [Test]
        public void GetKeyAsync_UnknownKid_LogsNothingAboveDebug_AndSanitizesTheKid()
        {
            var mock = new MockHttpClient(MakeJwksJson("kid-1"));
            var dbg = new RecordingDebugger();
            var cache = new JwksCache(mock, MakeConfig(), dbg);
            var evil = "evil\r\nFORGED LOG LINE " + new string('z', 200);

            var ex = Assert.Throws<AccelByteServiceException>(() => Async.Run(() => cache.GetKeyAsync(evil, CancellationToken.None)));

            Assert.IsEmpty(dbg.Warnings, "a forged kid must not be logged at Warn/Error");
            foreach (var m in dbg.Messages) { Assert.IsFalse(m.Contains("\n") || m.Contains("\r")); Assert.Less(m.Length, 200); }
            Assert.IsFalse(ex.Message.Contains("\n") || ex.Message.Contains("\r"));
            Assert.Less(ex.Message.Length, 250);
        }

        [Test]
        public void GetKeyAsync_AfterClear_RefetchesOnNextCall()
        {
            var mock = new MockHttpClient(MakeJwksJson("kid-1"));
            var cache = new JwksCache(mock, MakeConfig());

            Async.Run(() => cache.GetKeyAsync("kid-1", CancellationToken.None));
            cache.Clear();
            Async.Run(() => cache.GetKeyAsync("kid-1", CancellationToken.None));

            Assert.AreEqual(2, mock.CallCount, "Should refetch after Clear()");
        }

        [Test]
        public void GetKeyAsync_ConcurrentFirstCalls_OnlyOneFetch()
        {
            var mock = new MockHttpClient(MakeJwksJson("kid-1"));
            var cache = new JwksCache(mock, MakeConfig());

            // Fire 5 concurrent first calls
            var tasks = new Task<RsaPublicKey>[5];
            for (int i = 0; i < 5; i++)
                tasks[i] = cache.GetKeyAsync("kid-1", CancellationToken.None);
            Task.WaitAll(tasks);

            Assert.AreEqual(1, mock.CallCount, "Concurrent callers must share one fetch");
        }
    }
}
