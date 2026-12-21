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
    /// <summary>Token fields from the grant response reach TokenData and the persisted refresh expiry.</summary>
    [TestFixture]
    public class StoredRefreshLoginTests
    {
        private class MemStorage : ITokenStorage
        {
            public readonly Dictionary<string, StoredTokenData> Store = new Dictionary<string, StoredTokenData>();
            public void Save(string key, StoredTokenData data) => Store[key] = data;
            public StoredTokenData Load(string key) => Store.TryGetValue(key, out var d) ? d : null;
            public void Delete(string key) => Store.Remove(key);
        }

        private class FixedDevice : IDeviceIdProvider { public string GetDeviceId() => "dev-1"; }

        private class RoutingHttp : IHttpClient
        {
            public string Jwks = "";
            public string Token = "";
            public readonly List<string> Bodies = new List<string>();
            public event Action<HttpRequest, Exception> OnNetworkError;
            public event Action<HttpRequest, HttpResponse> OnServerError;
            public Task<HttpResponse> SendAsync(HttpRequest req, CancellationToken ct)
            {
                var url = req.URL ?? "";
                string json = url.Contains("jwks") ? Jwks : url.Contains("/oauth/token") ? Token : "{}";
                if (req.Body != null) Bodies.Add(Encoding.UTF8.GetString(req.Body));
                return Task.FromResult(new HttpResponse { StatusCode = 200, Body = Encoding.UTF8.GetBytes(json) });
            }
        }

        private static string B64(byte[] b) => Convert.ToBase64String(b).TrimEnd('=').Replace('+', '-').Replace('/', '_');

        private static string SignJwt(RSA rsa, string kid)
        {
            long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            var header = B64(Encoding.UTF8.GetBytes("{\"alg\":\"RS256\",\"typ\":\"JWT\",\"kid\":\"" + kid + "\"}"));
            var payload = B64(Encoding.UTF8.GetBytes("{\"exp\":" + (now + 3600) + ",\"iat\":" + (now - 1) + "}"));
            var sig = rsa.SignData(Encoding.ASCII.GetBytes(header + "." + payload),
                HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            return header + "." + payload + "." + B64(sig);
        }

        [Test]
        public void RefreshLogin_StoresRefreshExpiryTokenTypeAndBans_AndPersistsRefreshLifetime()
        {
            using var rsa = RSA.Create(2048);
            var p = rsa.ExportParameters(false);
            var http = new RoutingHttp
            {
                Jwks = "{\"keys\":[{\"kty\":\"RSA\",\"use\":\"sig\",\"kid\":\"k1\",\"n\":\"" + B64(p.Modulus) + "\",\"e\":\"" + B64(p.Exponent) + "\"}]}",
            };
            var banEnd = DateTime.UtcNow.AddMinutes(10).ToString("o");
            http.Token = "{\"access_token\":\"" + SignJwt(rsa, "k1") + "\",\"refresh_token\":\"r2\",\"expires_in\":3600,"
                + "\"refresh_expires_in\":86400,\"token_type\":\"Bearer\",\"user_id\":\"u1\","
                + "\"bans\":[{\"ban\":\"CHAT_SEND\",\"enabled\":true,\"endDate\":\"" + banEnd + "\"}]}";

            var storage = new MemStorage();
            var sdk = new AccelByteInstance(new AccelByteConfig()
                .WithBaseURL("https://test.accelbyte.io").WithClientID("c").WithClientSecret("s").WithNamespace("ns")
                .WithHttpClient(http).WithTokenStorage(storage).WithDeviceIdProvider(new FixedDevice()));

            Async.Run(() => new OAuth2Service(sdk).LoginWithRefreshTokenAsync("r1"));

            var tok = sdk.Credentials.GetCurrentToken();
            Assert.AreEqual(86400, tok.RefreshExpiresIn);
            Assert.AreEqual("Bearer", tok.TokenType);
            Assert.AreEqual(1, tok.Bans.Count);
            Assert.AreEqual("CHAT_SEND", tok.Bans[0].Ban);
            Assert.IsNotNull(tok.Bans[0].EndDate);
            Assert.AreEqual(3600, tok.ExpiresIn, "a ban does not change the access token lifetime (the services read the ban end date from the token)");

            // Stored refresh token must outlive the access token: well past 1 hour.
            Assert.AreEqual(1, storage.Store.Count);
            StoredTokenData stored = null;
            foreach (var v in storage.Store.Values) stored = v;
            Assert.Greater(stored.ExpiresAt, DateTime.UtcNow.AddHours(20));
        }
    }
}
