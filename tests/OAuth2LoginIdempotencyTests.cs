// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using AccelByte.SDK;
using AccelByte.SDK.Services.IAM;

#pragma warning disable 67
namespace AccelByte.SDK.Tests.EditMode
{
    /// <summary>Login idempotency contract: identity key, held-token shortcut, single flight, force, logout epoch.</summary>
    [TestFixture]
    public class OAuth2LoginIdempotencyTests
    {
        private class FakeIam : IHttpClient
        {
            public readonly RSA Rsa = RSA.Create(2048);
            public readonly List<string> Events = new List<string>();   // "start:<user>" / "end:<user>" per grant
            public readonly SemaphoreSlim Started = new SemaphoreSlim(0);
            public TaskCompletionSource<bool> Hold;                     // grants wait on it when set
            public int FailNext;
            public int ExpiresIn = 3600;
            private int jti;
            public event Action<HttpRequest, Exception> OnNetworkError;
            public event Action<HttpRequest, HttpResponse> OnServerError;

            public int Grants { get { lock (Events) return Events.Count(e => e.StartsWith("start:")); } }

            private static string B64(byte[] b) => Convert.ToBase64String(b).TrimEnd('=').Replace('+', '-').Replace('/', '_');

            private string Jwks()
            {
                var p = Rsa.ExportParameters(false);
                return "{\"keys\":[{\"kty\":\"RSA\",\"use\":\"sig\",\"kid\":\"k1\",\"n\":\"" + B64(p.Modulus) + "\",\"e\":\"" + B64(p.Exponent) + "\"}]}";
            }

            private string Jwt(int id)
            {
                long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                var header = B64(Encoding.UTF8.GetBytes("{\"alg\":\"RS256\",\"typ\":\"JWT\",\"kid\":\"k1\"}"));
                var payload = B64(Encoding.UTF8.GetBytes("{\"exp\":" + (now + 3600) + ",\"iat\":" + (now - 1) + ",\"jti\":\"" + id + "\"}"));
                var sig = Rsa.SignData(Encoding.ASCII.GetBytes(header + "." + payload), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
                return header + "." + payload + "." + B64(sig);
            }

            private static HttpResponse Json(int status, string body)
                => new HttpResponse { StatusCode = status, Body = Encoding.UTF8.GetBytes(body) };

            public async Task<HttpResponse> SendAsync(HttpRequest req, CancellationToken ct)
            {
                var url = req.URL ?? "";
                if (url.Contains("jwks")) return Json(200, Jwks());
                if (!url.Contains("/oauth/token")) return Json(200, "{}");

                var body = req.Body == null ? "" : Encoding.UTF8.GetString(req.Body);
                var user = body.Contains("username=alice") ? "alice" : body.Contains("username=bob") ? "bob" : "other";
                lock (Events) Events.Add("start:" + user);
                Started.Release();
                var hold = Hold;
                if (hold != null) await hold.Task.ConfigureAwait(false);
                lock (Events) Events.Add("end:" + user);
                if (Interlocked.Decrement(ref FailNext) >= 0) return Json(500, "{\"errorCode\":1,\"errorMessage\":\"boom\"}");
                Interlocked.Exchange(ref FailNext, 0);
                return Json(200, "{\"access_token\":\"" + Jwt(Interlocked.Increment(ref jti)) + "\",\"refresh_token\":\"r\",\"expires_in\":"
                    + ExpiresIn + ",\"refresh_expires_in\":86400,\"token_type\":\"Bearer\",\"user_id\":\"u\"}");
            }
        }

        private static AccelByteInstance Sdk(FakeIam http) =>
            new AccelByteInstance(new AccelByteConfig()
                .WithBaseURL("https://test.accelbyte.io").WithClientID("c").WithClientSecret("s").WithNamespace("ns")
                .WithHttpClient(http));

        // sdk.IAM().OAuth2() returns a new service per call: state must be shared per instance.
        private static OAuth2Service Auth(AccelByteInstance sdk) => new OAuth2Service(sdk);

        [Test]
        public async Task A_SameIdentity_WhileValid_NoExtraGrant_SameToken()
        {
            var http = new FakeIam(); var sdk = Sdk(http);
            await Auth(sdk).LoginWithEmailAsync("alice", "pw");
            var first = sdk.Credentials.GetCurrentToken();
            await Auth(sdk).LoginWithEmailAsync("alice", "pw");
            Assert.AreEqual(1, http.Grants);
            Assert.AreSame(first, sdk.Credentials.GetCurrentToken());
        }

        [Test]
        public async Task B_SameIdentity_Force_Grants()
        {
            var http = new FakeIam(); var sdk = Sdk(http);
            await Auth(sdk).LoginWithEmailAsync("alice", "pw");
            var first = sdk.Credentials.GetCurrentToken();
            await Auth(sdk).LoginWithEmailAsync("alice", "pw", force: true);
            Assert.AreEqual(2, http.Grants);
            Assert.AreNotSame(first, sdk.Credentials.GetCurrentToken());
        }

        [Test]
        public async Task C_DifferentIdentity_Grants_ReplacesSnapshot_FirstGrantsAgain()
        {
            var http = new FakeIam(); var sdk = Sdk(http);
            await Auth(sdk).LoginWithEmailAsync("alice", "pw");
            await Auth(sdk).LoginWithEmailAsync("bob", "pw");
            Assert.AreEqual(2, http.Grants);
            await Auth(sdk).LoginWithEmailAsync("bob", "pw");
            Assert.AreEqual(2, http.Grants, "snapshot is now bob");
            await Auth(sdk).LoginWithEmailAsync("alice", "pw");
            Assert.AreEqual(3, http.Grants, "alice no longer held");
        }

        [Test]
        public async Task D_TenConcurrentSameKey_OneGrant()
        {
            var http = new FakeIam { Hold = new TaskCompletionSource<bool>() }; var sdk = Sdk(http);
            var logins = Enumerable.Range(0, 10).Select(_ => Task.Run(() => Auth(sdk).LoginWithEmailAsync("alice", "pw"))).ToArray();
            Assert.IsTrue(await http.Started.WaitAsync(TimeSpan.FromSeconds(10)));
            await Task.Delay(300);
            http.Hold.SetResult(true);
            await Task.WhenAll(logins);
            Assert.AreEqual(1, http.Grants);
            Assert.IsNotNull(sdk.Credentials.GetCurrentToken());
        }

        [Test]
        public async Task E_TwoConcurrentDifferentKeys_Serialized_LastSnapshotWins()
        {
            var http = new FakeIam { Hold = new TaskCompletionSource<bool>() }; var sdk = Sdk(http);
            var t1 = Task.Run(() => Auth(sdk).LoginWithEmailAsync("alice", "pw"));
            Assert.IsTrue(await http.Started.WaitAsync(TimeSpan.FromSeconds(10)));
            var t2 = Task.Run(() => Auth(sdk).LoginWithEmailAsync("bob", "pw"));
            await Task.Delay(300);
            Assert.AreEqual(1, http.Grants, "second login waits for the first");
            http.Hold.SetResult(true);
            await Task.WhenAll(t1, t2);
            Assert.AreEqual(2, http.Grants);
            CollectionAssert.AreEqual(new[] { "start:alice", "end:alice", "start:bob", "end:bob" }, http.Events);
            await Auth(sdk).LoginWithEmailAsync("bob", "pw");
            Assert.AreEqual(2, http.Grants, "final snapshot is the last login");
        }

        [Test]
        public async Task F_TokenWithin30sOfExpiry_Grants()
        {
            var http = new FakeIam { ExpiresIn = 20 }; var sdk = Sdk(http);
            await Auth(sdk).LoginWithEmailAsync("alice", "pw");
            await Auth(sdk).LoginWithEmailAsync("alice", "pw");
            Assert.AreEqual(2, http.Grants);
        }

        [Test]
        public async Task G_FailedLogin_ReleasesSlot()
        {
            var http = new FakeIam { FailNext = 1 }; var sdk = Sdk(http);
            Assert.CatchAsync<Exception>(() => Auth(sdk).LoginWithEmailAsync("alice", "pw"));
            await Auth(sdk).LoginWithEmailAsync("alice", "pw");
            Assert.AreEqual(2, http.Grants);
            Assert.IsNotNull(sdk.Credentials.GetCurrentToken());
        }

        [Test]
        public async Task H_LogoutDuringInFlightLogin_SessionEnded_NothingStored()
        {
            var http = new FakeIam { Hold = new TaskCompletionSource<bool>() }; var sdk = Sdk(http);
            var login = Task.Run(() => Auth(sdk).LoginWithEmailAsync("alice", "pw"));
            Assert.IsTrue(await http.Started.WaitAsync(TimeSpan.FromSeconds(10)));
            await Auth(sdk).LogoutAsync();
            http.Hold.SetResult(true);
            var ex = Assert.CatchAsync<AccelByteServiceException>(async () => await login);
            StringAssert.Contains("session ended by logout", ex!.Message);
            Assert.IsNull(sdk.Credentials.GetCurrentToken());
        }

        [Test]
        public async Task I_AfterLogout_NextLoginGrants()
        {
            var http = new FakeIam(); var sdk = Sdk(http);
            await Auth(sdk).LoginWithEmailAsync("alice", "pw");
            await Auth(sdk).LogoutAsync();
            await Auth(sdk).LoginWithEmailAsync("alice", "pw");
            Assert.AreEqual(2, http.Grants);
            Assert.IsNotNull(sdk.Credentials.GetCurrentToken());
        }

        [Test]
        public async Task WaiterCancellation_AbandonsOnlyItsOwnWait()
        {
            var http = new FakeIam { Hold = new TaskCompletionSource<bool>() }; var sdk = Sdk(http);
            var first = Task.Run(() => Auth(sdk).LoginWithEmailAsync("alice", "pw"));
            Assert.IsTrue(await http.Started.WaitAsync(TimeSpan.FromSeconds(10)));
            using var cts = new CancellationTokenSource();
            var waiter = Task.Run(() => Auth(sdk).LoginWithEmailAsync("bob", "pw", null, cts.Token));
            await Task.Delay(200);
            cts.Cancel();
            Assert.CatchAsync<OperationCanceledException>(async () => await waiter);
            http.Hold.SetResult(true);
            await first;
            Assert.AreEqual(1, http.Grants);
            Assert.IsNotNull(sdk.Credentials.GetCurrentToken());
        }
    }
}
