// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using AccelByte.SDK;
using AccelByte.SDK.Services.IAM;
using AccelByte.SDK.Services.Iam;
using NUnit.Framework;
using System.Threading;
using System.Threading.Tasks;

namespace AccelByte.SDK.Tests.EditMode
{
    /// <summary>
    /// Unit tests for the wrapper layer (src-wrappers/).
    /// No real HTTP — tests cover construction, accessor wiring, and credential-clear logic.
    /// </summary>
    [TestFixture]
    public class WrapperLayerTests
    {
        private static AccelByteInstance MakeSdk() =>
            new AccelByteInstance(
                new AccelByteConfig()
                    .WithBaseURL("https://test.accelbyte.io")
                    .WithClientID("client-abc")
                    .WithClientSecret("secret-xyz")
                    .WithNamespace("mygame"));

        // ── IamAccessor construction ─────────────────────────────────────────

        [Test]
        public void IamAccessor_Constructs_WithoutError()
        {
            var sdk = MakeSdk();
            Assert.DoesNotThrow(() => new IamAccessor(sdk));
        }

        [Test]
        public void IamAccessor_OAuth2_ReturnsNonNull()
        {
            var accessor = new IamAccessor(MakeSdk());
            Assert.IsNotNull(accessor.OAuth2());
        }

        [Test]
        public void IamAccessor_Users_ReturnsNonNull()
        {
            var accessor = new IamAccessor(MakeSdk());
            Assert.IsNotNull(accessor.Users());
        }

        [Test]
        public void IamAccessor_Countries_ReturnsNonNull()
        {
            var accessor = new IamAccessor(MakeSdk());
            Assert.IsNotNull(accessor.Countries());
        }

        [Test]
        public void IamAccessor_Roles_ReturnsNonNull()
        {
            var accessor = new IamAccessor(MakeSdk());
            Assert.IsNotNull(accessor.Roles());
        }

        [Test]
        public void IamAccessor_Admin_ReturnsNonNull()
        {
            var accessor = new IamAccessor(MakeSdk());
            Assert.IsNotNull(accessor.Admin());
        }

        // ── IamAdminAccessor ─────────────────────────────────────────────────

        [Test]
        public void IamAdminAccessor_Users_ReturnsNonNull()
        {
            var admin = new IamAdminAccessor(MakeSdk());
            Assert.IsNotNull(admin.Users());
        }

        [Test]
        public void IamAdminAccessor_Bans_ReturnsNonNull()
        {
            var admin = new IamAdminAccessor(MakeSdk());
            Assert.IsNotNull(admin.Bans());
        }

        [Test]
        public void IamAdminAccessor_Roles_ReturnsNonNull()
        {
            var admin = new IamAdminAccessor(MakeSdk());
            Assert.IsNotNull(admin.Roles());
        }

        [Test]
        public void IamAdminAccessor_Allowlist_ReturnsNonNull()
        {
            var admin = new IamAdminAccessor(MakeSdk());
            Assert.IsNotNull(admin.Allowlist());
        }

        // ── sdk.IAM() extension ──────────────────────────────────────────────

        [Test]
        public void SdkIAMExtension_ReturnsIamAccessor()
        {
            var sdk = MakeSdk();
            var accessor = sdk.IAM();
            Assert.IsInstanceOf<IamAccessor>(accessor);
        }

        [Test]
        public void SdkIAMExtension_CalledTwice_ReturnsDifferentInstances()
        {
            // IamAccessor is not cached — it's a lightweight façade, new instance per call.
            var sdk = MakeSdk();
            var a = sdk.IAM();
            var b = sdk.IAM();
            Assert.AreNotSame(a, b);
        }

        [Test]
        public void SdkIAMExtension_TwoSdkInstances_AreIndependent()
        {
            var sdkA = new AccelByteInstance(
                new AccelByteConfig()
                    .WithBaseURL("https://a.accelbyte.io")
                    .WithClientID("client-a")
                    .WithNamespace("game-a"));

            var sdkB = new AccelByteInstance(
                new AccelByteConfig()
                    .WithBaseURL("https://b.accelbyte.io")
                    .WithClientID("client-b")
                    .WithNamespace("game-b"));

            Assert.AreNotSame(sdkA.IAM(), sdkB.IAM());
        }

        // ── OAuth2Service ────────────────────────────────────────────────────

        [Test]
        public void OAuth2Service_Constructs_WithoutError()
        {
            Assert.DoesNotThrow(() => new OAuth2Service(MakeSdk()));
        }

        [Test]
        public void Instance_UsesDefaultDeviceIdProvider_WhenNoneConfigured()
        {
            // No WithDeviceIdProvider() call — the instance falls back to DefaultDeviceIdProvider (stable, non-empty).
            var sdk = MakeSdk();
            Assert.IsInstanceOf<DefaultDeviceIdProvider>(sdk.DeviceIdProvider);
            Assert.IsNotEmpty(sdk.DeviceIdProvider.GetDeviceId());
            Assert.AreEqual(sdk.DeviceIdProvider.GetDeviceId(), sdk.DeviceIdProvider.GetDeviceId());
        }

        [Test]
        public async Task OAuth2Service_LogoutAsync_DoesNotThrow_WhenNotLoggedIn()
        {
            // No stored token — LogoutAsync should silently skip server-side revocation.
            var svc = new OAuth2Service(MakeSdk());
            Assert.DoesNotThrowAsync(async () => await svc.LogoutAsync(CancellationToken.None));
        }

        [Test]
        public async Task OAuth2Service_LogoutAsync_ClearsCredentials()
        {
            var sdk = MakeSdk();
            sdk.Credentials.StoreToken(new TokenData
            {
                AccessToken  = "fake.access.token",
                RefreshToken = "fake-refresh",
                ExpiresIn    = 3600,
                IssuedAt     = System.DateTime.UtcNow,
                UserId       = "user-123",
            });

            var svc = new OAuth2Service(sdk);
            // HTTP revocation will fail (fake host) — LogoutAsync swallows and clears locally.
            try { await svc.LogoutAsync(CancellationToken.None); } catch { }

            // After logout, LoadStoredRefreshTokenAsync should return empty (token cleared).
            var storedRefresh = await sdk.Credentials.LoadStoredRefreshTokenAsync();
            Assert.IsTrue(string.IsNullOrEmpty(storedRefresh));
        }

        private class RecordingHttp : IHttpClient
        {
            public readonly System.Collections.Generic.List<string> Urls = new System.Collections.Generic.List<string>();
            public event System.Action<HttpRequest, System.Exception> OnNetworkError;
            public event System.Action<HttpRequest, HttpResponse> OnServerError;
            public Task<HttpResponse> SendAsync(HttpRequest req, CancellationToken ct)
            {
                lock (Urls) Urls.Add(req.URL ?? "");
                return Task.FromResult(new HttpResponse { StatusCode = 200, Body = System.Text.Encoding.UTF8.GetBytes("{}") });
            }
        }

        [Test]
        public async Task OAuth2Service_LogoutAsync_ClientToken_OnlyRevokesAccessToken_ClearsToken()
        {
            var http = new RecordingHttp();
            var sdk = new AccelByteInstance(new AccelByteConfig()
                .WithBaseURL("https://test.accelbyte.io").WithClientID("c").WithClientSecret("s").WithNamespace("ns")
                .WithHttpClient(http));
            // Client-credentials token: no user id, no refresh token.
            sdk.Credentials.StoreToken(new TokenData { AccessToken = "client.access.token", ExpiresIn = 3600, IssuedAt = System.DateTime.UtcNow });

            await new OAuth2Service(sdk).LogoutAsync(CancellationToken.None);

            Assert.IsFalse(http.Urls.Exists(u => u.Contains("/logout")), "no server logout for a client token");
            Assert.AreEqual(1, http.Urls.FindAll(u => u.Contains("/oauth/revoke")).Count, "access token revoked");
            Assert.IsNull(sdk.Credentials.GetCurrentToken());
        }

        private class BodyRecordingHttp : IHttpClient
        {
            public readonly System.Collections.Generic.List<string> Calls = new System.Collections.Generic.List<string>();
            public event System.Action<HttpRequest, System.Exception> OnNetworkError;
            public event System.Action<HttpRequest, HttpResponse> OnServerError;
            public Task<HttpResponse> SendAsync(HttpRequest req, CancellationToken ct)
            {
                var body = req.Body == null ? "" : System.Text.Encoding.UTF8.GetString(req.Body);
                lock (Calls) Calls.Add((req.URL ?? "") + " " + body);
                return Task.FromResult(new HttpResponse { StatusCode = 500, Body = System.Text.Encoding.UTF8.GetBytes("{}") });
            }
        }

        [Test]
        public async Task OAuth2Service_LogoutAsync_UserToken_LogoutThenRevokeRefreshThenAccess_ErrorsSwallowed()
        {
            var http = new BodyRecordingHttp();
            var sdk = new AccelByteInstance(new AccelByteConfig()
                .WithBaseURL("https://test.accelbyte.io").WithClientID("c").WithClientSecret("s").WithNamespace("ns")
                .WithHttpClient(http));
            sdk.Credentials.StoreToken(new TokenData
            {
                AccessToken = "user.access.token", RefreshToken = "user-refresh", ExpiresIn = 3600,
                IssuedAt = System.DateTime.UtcNow, UserId = "u1",
            });

            await new OAuth2Service(sdk).LogoutAsync(CancellationToken.None);   // every call answers 500

            var calls = http.Calls;
            Assert.AreEqual(3, calls.Count, string.Join(" | ", calls));
            StringAssert.Contains("/logout", calls[0]);
            StringAssert.Contains("/oauth/revoke", calls[1]);
            StringAssert.Contains("user-refresh", calls[1]);
            StringAssert.Contains("/oauth/revoke", calls[2]);
            StringAssert.Contains("user.access.token", calls[2]);
            Assert.IsNull(sdk.Credentials.GetCurrentToken());
        }

        // ── LoginQueueTicket ─────────────────────────────────────────────────

        [Test]
        public void LoginQueueTicket_Fields_AssignCorrectly()
        {
            var ticket = new LoginQueueTicket
            {
                TicketId                      = "ticket-abc",
                Position                      = 42,
                PlayerPollingTimeInSeconds    = 5,
                EstimatedWaitingTimeInSeconds = 210,
                Namespace                     = "mygame",
                ReconnectExpiredAt            = 1234567890L,
            };

            Assert.AreEqual("ticket-abc", ticket.TicketId);
            Assert.AreEqual(42,           ticket.Position);
            Assert.AreEqual(5,            ticket.PlayerPollingTimeInSeconds);
            Assert.AreEqual(210,          ticket.EstimatedWaitingTimeInSeconds);
            Assert.AreEqual("mygame",     ticket.Namespace);
            Assert.AreEqual(1234567890L,  ticket.ReconnectExpiredAt);
        }
    }
}
