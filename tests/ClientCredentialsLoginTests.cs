// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Collections.Generic;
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
    /// <summary>LoginClientAsync: client-credentials grant, no refresh token, refresh repeats the grant.</summary>
    [TestFixture]
    public class ClientCredentialsLoginTests
    {
        private class FakeIam : IHttpClient
        {
            public readonly RSA Rsa = RSA.Create(2048);
            public readonly List<string> GrantBodies = new List<string>();
            private int jti;
            public event Action<HttpRequest, Exception> OnNetworkError;
            public event Action<HttpRequest, HttpResponse> OnServerError;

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

            public Task<HttpResponse> SendAsync(HttpRequest req, CancellationToken ct)
            {
                var url = req.URL ?? "";
                var body = req.Body == null ? "" : Encoding.UTF8.GetString(req.Body);
                if (url.Contains("jwks")) return Task.FromResult(Json(200, Jwks()));
                if (!url.Contains("/oauth/token")) return Task.FromResult(Json(200, "{}"));

                lock (GrantBodies) GrantBodies.Add(body);
                // A client-credentials grant has no refresh token in its response.
                var refresh = body.Contains("grant_type=client_credentials") ? "" : ",\"refresh_token\":\"r\"";
                return Task.FromResult(Json(200, "{\"access_token\":\"" + Jwt(Interlocked.Increment(ref jti)) + "\""
                    + refresh + ",\"expires_in\":3600,\"token_type\":\"Bearer\",\"user_id\":\"\"}"));
            }
        }

        private static AccelByteInstance Sdk(FakeIam http) =>
            new AccelByteInstance(new AccelByteConfig()
                .WithBaseURL("https://test.accelbyte.io").WithClientID("c").WithClientSecret("s").WithNamespace("ns")
                .WithHttpClient(http));

        [Test]
        public async Task LoginClient_StoresToken_AndRefreshRepeatsTheClientGrant()
        {
            var http = new FakeIam(); var sdk = Sdk(http);
            await new OAuth2Service(sdk).LoginClientAsync();

            Assert.AreEqual(1, http.GrantBodies.Count);
            StringAssert.Contains("grant_type=client_credentials", http.GrantBodies[0]);
            Assert.IsFalse(string.IsNullOrEmpty(sdk.Credentials.GetCurrentToken()?.AccessToken));

            await sdk.Credentials.BearerAuthRejectedAsync(CancellationToken.None);

            Assert.AreEqual(2, http.GrantBodies.Count);
            StringAssert.Contains("grant_type=client_credentials", http.GrantBodies[1]);
            StringAssert.DoesNotContain("refresh_token", http.GrantBodies[1]);
        }

        [Test]
        public async Task LoginClient_IsIdempotent_UntilForced()
        {
            var http = new FakeIam(); var sdk = Sdk(http);
            await new OAuth2Service(sdk).LoginClientAsync();
            await new OAuth2Service(sdk).LoginClientAsync();
            Assert.AreEqual(1, http.GrantBodies.Count, "held token satisfies the second login");
            await new OAuth2Service(sdk).LoginClientAsync(force: true);
            Assert.AreEqual(2, http.GrantBodies.Count);
        }

        [Test]
        public async Task Logins_ReturnTheStoredToken()
        {
            var http = new FakeIam(); var sdk = Sdk(http);
            var token = await new OAuth2Service(sdk).LoginClientAsync();
            Assert.IsFalse(string.IsNullOrEmpty(token.AccessToken));
            Assert.AreSame(sdk.Credentials.GetCurrentToken(), token);

            var viaPassword = await new OAuth2Service(sdk).LoginWithEmailAsync("alice", "pw");
            Assert.AreEqual("r", viaPassword.RefreshToken);
        }

        [Test]
        public void StoredRefreshLogin_WithNothingStored_IsAnAuthError()
        {
            var http = new FakeIam(); var sdk = Sdk(http);
            var ex = Assert.CatchAsync<AccelByteServiceException>(async () => await new OAuth2Service(sdk).LoginWithStoredRefreshTokenAsync());
            Assert.AreEqual(ErrorKind.AuthError, ex.Kind);
            Assert.AreEqual(0, http.GrantBodies.Count);
        }

        [Test]
        public async Task ExchangeToken_StoresAndReturnsTheToken()
        {
            var http = new FakeIam(); var sdk = Sdk(http);
            await new OAuth2Service(sdk).LoginClientAsync();   // the exchange endpoint is bearer-protected
            var token = await new OAuth2Service(sdk).ExchangeTokenAsync(new TokenExchangeRequest { Code = "ex-1" });
            Assert.IsFalse(string.IsNullOrEmpty(token.AccessToken));
            Assert.AreSame(sdk.Credentials.GetCurrentToken(), token);
            StringAssert.Contains("code=ex-1", http.GrantBodies[1]);
        }

        [Test]
        public async Task AuthorizationCodeLogin_SendsTheCodeVerifier()
        {
            var http = new FakeIam(); var sdk = Sdk(http);
            await new OAuth2Service(sdk).LoginWithAuthorizationCodeAsync("code-1", codeVerifier: "verifier-1");
            StringAssert.Contains("grant_type=authorization_code", http.GrantBodies[0]);
            StringAssert.Contains("code_verifier=verifier-1", http.GrantBodies[0]);
        }
    }
}
