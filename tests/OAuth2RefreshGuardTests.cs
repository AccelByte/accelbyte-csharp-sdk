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
    /// <summary>Logout-generation guard on the refresh function a login installs.</summary>
    [TestFixture]
    public class OAuth2RefreshGuardTests
    {
        private class FakeIam : IHttpClient
        {
            public readonly RSA Rsa = RSA.Create(2048);
            public readonly List<string> GrantBodies  = new List<string>();
            public readonly List<string> RevokeBodies = new List<string>();
            public readonly SemaphoreSlim RefreshStarted = new SemaphoreSlim(0);
            public TaskCompletionSource<bool> HoldRefresh;   // refresh grants wait on it when set
            private int jti;
            private int refreshSeq;
            public event Action<HttpRequest, Exception> OnNetworkError;
            public event Action<HttpRequest, HttpResponse> OnServerError;

            public int Grants { get { lock (GrantBodies) return GrantBodies.Count; } }
            public int Revokes { get { lock (RevokeBodies) return RevokeBodies.Count; } }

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
                var body = req.Body == null ? "" : Encoding.UTF8.GetString(req.Body);
                if (url.Contains("jwks")) return Json(200, Jwks());
                if (url.Contains("/oauth/revoke"))
                {
                    lock (RevokeBodies) RevokeBodies.Add(body);
                    return Json(200, "{}");
                }
                if (!url.Contains("/oauth/token")) return Json(200, "{}");

                var isRefresh = body.Contains("grant_type=refresh_token");
                lock (GrantBodies) GrantBodies.Add(body);
                if (isRefresh)
                {
                    RefreshStarted.Release();
                    var hold = HoldRefresh;
                    if (hold != null) await hold.Task.ConfigureAwait(false);
                }
                var rt = isRefresh ? "refresh-" + Interlocked.Increment(ref refreshSeq) : "refresh-0";
                return Json(200, "{\"access_token\":\"" + Jwt(Interlocked.Increment(ref jti)) + "\",\"refresh_token\":\"" + rt
                    + "\",\"expires_in\":3600,\"refresh_expires_in\":86400,\"token_type\":\"Bearer\",\"user_id\":\"u\"}");
            }
        }

        private static AccelByteInstance Sdk(FakeIam http) =>
            new AccelByteInstance(new AccelByteConfig()
                .WithBaseURL("https://test.accelbyte.io").WithClientID("c").WithClientSecret("s").WithNamespace("ns")
                .WithHttpClient(http));

        private static OAuth2Service Auth(AccelByteInstance sdk) => new OAuth2Service(sdk);

        [Test]
        public async Task RefreshStartsAfterLogout_NoServerCall_NoTokenStored()
        {
            var http = new FakeIam(); var sdk = Sdk(http);
            await Auth(sdk).LoginWithEmailAsync("alice", "pw");
            await Auth(sdk).LogoutAsync();
            Assert.AreEqual(1, http.Grants);

            // Forced refresh path (401) still reaches the refresh function installed by the old login.
            var ex = Assert.CatchAsync<AccelByteServiceException>(async () => await sdk.Credentials.BearerAuthRejectedAsync(CancellationToken.None));
            StringAssert.Contains("session ended by logout", ex!.Message);
            Assert.AreEqual(1, http.Grants, "no refresh grant after logout");
            Assert.IsNull(sdk.Credentials.GetCurrentToken());
        }

        [Test]
        public async Task RefreshInFlightDuringLogout_Discarded_NewRefreshTokenRevoked()
        {
            var http = new FakeIam(); var sdk = Sdk(http);
            await Auth(sdk).LoginWithEmailAsync("alice", "pw");
            http.HoldRefresh = new TaskCompletionSource<bool>();

            var refresh = Task.Run(() => sdk.Credentials.BearerAuthRejectedAsync(CancellationToken.None));
            Assert.IsTrue(await http.RefreshStarted.WaitAsync(TimeSpan.FromSeconds(10)));
            await Auth(sdk).LogoutAsync();
            var revokesBefore = http.Revokes;
            http.HoldRefresh.SetResult(true);

            var ex = Assert.CatchAsync<AccelByteServiceException>(async () => await refresh);
            StringAssert.Contains("session ended by logout", ex!.Message);
            Assert.IsNull(sdk.Credentials.GetCurrentToken(), "late token not stored");
            Assert.AreEqual(revokesBefore + 1, http.Revokes);
            StringAssert.Contains("token=refresh-1", http.RevokeBodies.Last());
        }

        [Test]
        public async Task NormalRefresh_StoresNewToken()
        {
            var http = new FakeIam(); var sdk = Sdk(http);
            await Auth(sdk).LoginWithEmailAsync("alice", "pw");
            var first = sdk.Credentials.GetCurrentToken();

            await sdk.Credentials.BearerAuthRejectedAsync(CancellationToken.None);

            var now = sdk.Credentials.GetCurrentToken();
            Assert.AreEqual(2, http.Grants);
            Assert.AreNotSame(first, now);
            Assert.AreEqual("refresh-1", now.RefreshToken);
            Assert.AreEqual(0, http.Revokes);
        }
    }
}
