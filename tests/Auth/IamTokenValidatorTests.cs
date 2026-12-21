// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using AccelByte.SDK.Auth;
using AccelByte.SDK.Services.IAM;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

#pragma warning disable 67
namespace AccelByte.SDK.Tests.EditMode.Auth
{
    /// <summary>The IAM token validator wrapper over a fake AGS HTTP server.</summary>
    [TestFixture]
    public class IamTokenValidatorTests
    {
        private sealed class Seen
        {
            public string Method = "", Url = "", Body = "";
            public Dictionary<string, string> Headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            public string Auth => Headers.TryGetValue("Authorization", out var a) ? a : "";
            public string Path => new Uri(Url).AbsolutePath;
        }

        /// <summary>Fake IAM/Basic: JWKS (fixture key + a login key), token grant, revocation list, roles, overrides, context.</summary>
        private sealed class FakeAgs : IHttpClient
        {
            public readonly RSA Rsa = RSA.Create(2048);
            public readonly List<Seen> Requests = new List<Seen>();
            public int Grants;
            private int jti;

            /// <summary>Per-path override of the response (path = absolute path). Return null to fall through.</summary>
            public volatile Func<Seen, Task<HttpResponse>> Hook;
            public volatile Task GrantGate;
            public volatile Task JwksGate;
            public volatile Exception TransportError;

            public volatile string RevocationBody = "{\"revoked_tokens\":{\"m\":64,\"k\":3,\"bits\":[0]},\"revoked_users\":[]}";
            public volatile string RoleBody = "{\"permissions\":[{\"resource\":\"A\",\"action\":2}]}";
            public volatile string ContextBody = "{\"namespace\":\"ns\",\"type\":\"Game\",\"publisherNamespace\":\"pub\",\"studioNamespace\":\"std\"}";
            public volatile JObject Fixture;   // when set, serve revocation/role/context from this fixture token

            public event Action<HttpRequest, Exception> OnNetworkError;
            public event Action<HttpRequest, HttpResponse> OnServerError;

            private static string B64(byte[] b) => Convert.ToBase64String(b).TrimEnd('=').Replace('+', '-').Replace('/', '_');

            private string Jwks()
            {
                var p = Rsa.ExportParameters(false);
                var set = JObject.Parse(Fixtures.JwksJson());
                ((JArray)set["keys"]).Add(JObject.FromObject(new { kty = "RSA", use = "sig", kid = "login-k", n = B64(p.Modulus), e = B64(p.Exponent) }));
                return set.ToString(Newtonsoft.Json.Formatting.None);
            }

            private string LoginJwt(int id)
            {
                long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                var header = B64(Encoding.UTF8.GetBytes("{\"alg\":\"RS256\",\"typ\":\"JWT\",\"kid\":\"login-k\"}"));
                var payload = B64(Encoding.UTF8.GetBytes("{\"exp\":" + (now + 3600) + ",\"iat\":" + (now - 1) + ",\"jti\":\"" + id + "\"}"));
                var sig = Rsa.SignData(Encoding.ASCII.GetBytes(header + "." + payload), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
                return header + "." + payload + "." + B64(sig);
            }

            public static HttpResponse Json(int status, string body) => new HttpResponse { StatusCode = status, Body = Encoding.UTF8.GetBytes(body) };

            public IEnumerable<Seen> To(string pathContains)
            {
                lock (Requests) return Requests.Where(r => r.Path.Contains(pathContains)).ToList();
            }

            public async Task<HttpResponse> SendAsync(HttpRequest req, CancellationToken ct)
            {
                var seen = new Seen { Method = req.Method, Url = req.URL, Body = req.Body == null ? "" : Encoding.UTF8.GetString(req.Body) };
                foreach (var kv in req.Headers) seen.Headers[kv.Key] = kv.Value;
                lock (Requests) Requests.Add(seen);
                if (TransportError != null) throw TransportError;
                var hook = Hook;
                if (hook != null)
                {
                    var r = await hook(seen);
                    if (r != null) return r;
                }
                var path = seen.Path;
                if (path.EndsWith("/oauth/jwks"))
                {
                    var g = JwksGate; if (g != null) await g;
                    return Json(200, Jwks());
                }
                if (path.EndsWith("/oauth/token"))
                {
                    var g = GrantGate; if (g != null) await g;
                    Interlocked.Increment(ref Grants);
                    return Json(200, "{\"access_token\":\"" + LoginJwt(Interlocked.Increment(ref jti)) + "\",\"expires_in\":3600,\"token_type\":\"Bearer\",\"user_id\":\"\"}");
                }
                if (path.EndsWith("/oauth/revocationlist")) return Json(200, Fixture != null ? FixtureRevocation(Fixture) : RevocationBody);
                if (path.Contains("/roleoverride/"))
                {
                    if (Fixture == null) return Json(200, RoleBody);
                    var parts = path.Split('/');   // /iam/v3/admin/namespaces/{ns}/roleoverride/{roleId}/permissions
                    return FixtureRole(Fixture, "override", Uri.UnescapeDataString(parts[5]), Uri.UnescapeDataString(parts[7]));
                }
                if (path.Contains("/iam/v3/admin/roles/"))
                {
                    if (Fixture == null) return Json(200, RoleBody);
                    return FixtureRole(Fixture, "role", "", Uri.UnescapeDataString(path.Substring(path.LastIndexOf('/') + 1)));
                }
                if (path.EndsWith("/context"))
                {
                    if (Fixture == null) return Json(200, ContextBody);
                    var ns = path.Split('/')[5];
                    foreach (var c in Fixture["namespaceContexts"])
                        if ((string)c["namespace"] == ns)
                            return Json(200, new JObject { ["namespace"] = c["namespace"], ["type"] = c["type"], ["publisherNamespace"] = c["publisherNamespace"], ["studioNamespace"] = c["studioNamespace"] }.ToString());
                    return Json(404, "{}");
                }
                return Json(404, "{}");
            }

            private static string FixtureRevocation(JObject tok)
            {
                var rl = tok["revocationList"];
                var bloom = rl["bloom"];
                var t = new JObject { ["k"] = bloom["k"], ["bits"] = bloom["bits"] };
                if (bloom["m"] != null && bloom["m"].Type != JTokenType.Null) t["m"] = bloom["m"];
                var users = new JArray();
                foreach (var u in rl["revokedUsers"])
                    users.Add(new JObject
                    {
                        ["id"] = u["id"],
                        // RFC 3339 with fractional seconds: the production wire form.
                        ["revoked_at"] = DateTimeOffset.FromUnixTimeSeconds((long)u["revokedAt"]).ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'", System.Globalization.CultureInfo.InvariantCulture),
                    });
                return new JObject { ["revoked_tokens"] = t, ["revoked_users"] = users }.ToString();
            }

            private static HttpResponse FixtureRole(JObject tok, string kind, string ns, string roleId)
            {
                foreach (var r in tok["rolePermissions"])
                    if ((string)r["kind"] == kind && (string)r["roleId"] == roleId && (kind == "role" || Fixtures.Text(r, "namespace") == ns))
                        return Json(200, new JObject { ["permissions"] = r["permissions"] }.ToString());
                return Json(404, "{}");
            }
        }

        /// <summary>No retries unless a limit is given: then retries 5xx without delay.</summary>
        private sealed class TestRetry : IHttpRetry
        {
            private readonly int max;
            public TestRetry(int max) { this.max = max; }
            public (bool retry, TimeSpan delay) ShouldRetry(HttpRequest req, int attempt, HttpResponse resp, Exception err)
                => (attempt <= max && resp != null && resp.StatusCode >= 500, TimeSpan.Zero);
        }

        private static AccelByteInstance Sdk(FakeAgs http, string clientId = "c", string secret = "s", int retries = 0, ICacheManager cache = null)
        {
            var cfg = new AccelByteConfig()
                .WithBaseURL("https://test.accelbyte.io").WithClientID(clientId).WithClientSecret(secret).WithNamespace("ns")
                .WithHttpClient(http).WithHttpRetry(new TestRetry(retries));
            if (cache != null) cfg.WithCacheManager(cache);
            return new AccelByteInstance(cfg);
        }

        private static ProviderContext Ctx(params string[] kv)
        {
            var d = new Dictionary<string, string>();
            for (int i = 0; i + 1 < kv.Length; i += 2) d[kv[i]] = kv[i + 1];
            return new ProviderContext(d);
        }

        private static Providers P(FakeAgs http, AccelByteInstance sdk = null) => IamTokenValidator.Create(sdk ?? Sdk(http)).Providers;

        private static async Task<RevocationList> Revocation(FakeAgs http, string body)
        {
            http.RevocationBody = body;
            return await P(http).Revocation.GetAsync(ProviderContext.Empty, CancellationToken.None);
        }

        // ---- end to end through the real factory ----

        private static readonly string[] E2eCases =
        {
            "valid", "namespace_role_grant", "revoked_token", "revoked_user", "no_permission", "wildcard_grant",
            "namespace_context_type_game", "namespace_context_type_lowercase",
        };

        [Test]
        public async Task SharedFixtureCasesThroughTheRealFactory()
        {
            int ran = 0;
            var failures = new List<string>();
            foreach (var name in E2eCases)
            {
                var tok = Fixtures.Token(name);
                var http = new FakeAgs { Fixture = tok };
                var sdk = Sdk(http);
                var vo = tok["validatorOptions"];
                var o = new TokenValidatorOptions { ExpectedIssuer = Fixtures.Text(vo, "expectedIssuer"), ExpectedAudience = Fixtures.Text(vo, "expectedAudience"), RequirePermissionsClaim = Fixtures.Flag(vo, "requirePermissionsClaim") };
                var opt = tok["options"];
                Permission perm = null;
                var p = opt["permission"];
                if (p != null && p.Type != JTokenType.Null) perm = new Permission((string)p["resource"], (long)p["action"]);
                var ro = new ValidateOptions { Permission = perm, Namespace = Fixtures.Text(opt, "namespace"), UserId = Fixtures.Text(opt, "userId") };

                var r = await sdk.IAM().TokenValidator(o).ValidateAsync((string)tok["jwt"], ro);
                ran++;
                var want = (string)tok["expected"];
                if (r.Outcome != want) failures.Add(name + ": got " + r.Outcome + " want " + want);
            }
            Assert.That(failures, Is.Empty);
            Assert.AreEqual(E2eCases.Length, ran, "every selected case ran");
        }

        [Test]
        public async Task AdditionalHeadersReachEveryRequestIncludingJwks_AuthorizationDropped()
        {
            var tok = Fixtures.Token("namespace_role_grant");
            var http = new FakeAgs { Fixture = tok };
            var v = IamTokenValidator.Create(Sdk(http));
            var opt = tok["options"];
            var ro = new ValidateOptions
            {
                Permission = new Permission((string)opt["permission"]["resource"], (long)opt["permission"]["action"]),
                Namespace = "testns", UserId = "user-0001",
                AdditionalHeaders = new Dictionary<string, string> { ["X-Trace"] = "t-1", ["authorization"] = "Bearer evil", ["Authorization"] = "Bearer evil2" },
            };
            var r = await v.ValidateAsync((string)tok["jwt"], ro);
            Assert.AreEqual("Ok", r.Outcome);

            foreach (var path in new[] { "/oauth/jwks", "/oauth/revocationlist", "/roleoverride/", "/context" })
            {
                var seen = http.To(path).Where(s => s.Headers.ContainsKey("X-Trace")).ToList();
                Assert.That(seen, Is.Not.Empty, path);
                foreach (var s in seen) Assert.AreEqual("t-1", s.Headers["X-Trace"], path);
            }
            // the login itself is the SDK's own request, not a provider call
            foreach (var s in http.Requests.Where(s => !s.Path.EndsWith("/oauth/token")))
                StringAssert.DoesNotContain("evil", s.Auth);
            Assert.That(http.To("/roleoverride/").All(s => s.Auth.StartsWith("Bearer ey")), "admin call carries the real bearer token");
            Assert.That(http.To("/revocationlist").All(s => s.Auth.StartsWith("Basic ")));
        }

        [Test]
        public async Task JwksHeadersDoNotLeakBetweenConcurrentValidations()
        {
            var tok = Fixtures.Token("valid");
            var http = new FakeAgs { Fixture = tok };
            var gate = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            http.JwksGate = gate.Task;
            var v = IamTokenValidator.Create(Sdk(http));
            string jwt = (string)tok["jwt"];

            var a = Task.Run(() => v.ValidateAsync(jwt, new ValidateOptions { AdditionalHeaders = new Dictionary<string, string> { ["X-Req"] = "A" } }));
            SpinUntil(() => http.To("/oauth/jwks").Any());
            var b = Task.Run(() => v.ValidateAsync(jwt, new ValidateOptions { AdditionalHeaders = new Dictionary<string, string> { ["X-Req"] = "B" } }));
            Thread.Sleep(100);   // B waits behind A's fetch in the shared cache
            gate.SetResult(true);
            Assert.AreEqual("Ok", (await a).Outcome);
            Assert.AreEqual("Ok", (await b).Outcome);

            var jwks = http.To("/oauth/jwks").ToList();
            Assert.AreEqual(1, jwks.Count, "one shared JWKS fetch");
            Assert.AreEqual("A", jwks[0].Headers["X-Req"], "the fetch carries the headers of the call that made it");

            // An unknown kid forces refetches: each carries only its own call's headers.
            var unknown = (string)Fixtures.Token("unknown_kid")["jwt"];
            http.JwksGate = null;
            await Task.WhenAll(
                Task.Run(() => v.ValidateAsync(unknown, new ValidateOptions { AdditionalHeaders = new Dictionary<string, string> { ["X-Req"] = "C" } })),
                Task.Run(() => v.ValidateAsync(unknown)));
            var later = http.To("/oauth/jwks").Skip(1).ToList();
            Assert.That(later, Is.Not.Empty);
            foreach (var s in later)
                Assert.That(!s.Headers.ContainsKey("X-Req") || s.Headers["X-Req"] == "C", "no header from another call");

            // and nothing stays behind for a later call without headers
            http.Requests.Clear();
            await v.ValidateAsync(unknown);
            foreach (var s in http.To("/oauth/jwks")) CollectionAssert.DoesNotContain(s.Headers.Keys, "X-Req");
        }

        private static void SpinUntil(Func<bool> cond)
        {
            Assert.IsTrue(SpinWait.SpinUntil(cond, TimeSpan.FromSeconds(10)), "condition not reached in 10 s");
        }

        [Test]
        public void ParseAccessTokenDelegatesToTheCore()
        {
            var v = IamTokenValidator.Create(Sdk(new FakeAgs()));
            Assert.IsInstanceOf<ClaimsParseResult.Ok>(v.ParseAccessToken(Fixtures.Jwt("valid")));
            Assert.IsInstanceOf<ClaimsParseResult.Failed>(v.ParseAccessToken("not a token"));
            Assert.Throws<ArgumentNullException>(() => IamTokenValidator.Create(null!));
        }

        // ---- revocation list ----

        [Test]
        public async Task RevocationBitsAreExactUnsigned64()
        {
            var rl = await Revocation(new FakeAgs(),
                "{\"revoked_tokens\":{\"m\":256,\"k\":13,\"bits\":[9007199254740993,18446744073709551615,0,1]},\"revoked_users\":[]}");
            CollectionAssert.AreEqual(new ulong[] { 9007199254740993UL, ulong.MaxValue, 0, 1 }, rl.Filter.Bits);
            Assert.AreEqual(256, rl.Filter.M);
            Assert.AreEqual(13, rl.Filter.K);
        }

        [Test]
        public async Task RevocationMAbsentIsNotSet()
        {
            var rl = await Revocation(new FakeAgs(), "{\"revoked_tokens\":{\"k\":3,\"bits\":[1]}}");
            Assert.IsNull(rl.Filter.M);
            Assert.IsEmpty(rl.RevokedUsers);
        }

        [TestCase("{\"revoked_tokens\":{\"k\":3,\"bits\":[1.5]}}")]
        [TestCase("{\"revoked_tokens\":{\"k\":3,\"bits\":[1.0]}}")]
        [TestCase("{\"revoked_tokens\":{\"k\":3,\"bits\":[-1]}}")]
        [TestCase("{\"revoked_tokens\":{\"k\":3,\"bits\":[18446744073709551616]}}")]
        [TestCase("{\"revoked_tokens\":{\"k\":3,\"bits\":[\"7\"]}}")]
        [TestCase("{\"revoked_tokens\":{\"k\":3,\"bits\":[true]}}")]
        [TestCase("{\"revoked_tokens\":{\"k\":3,\"bits\":5}}")]
        [TestCase("{\"revoked_tokens\":{\"k\":3}}")]
        [TestCase("{\"revoked_tokens\":{\"bits\":[1]}}")]
        [TestCase("{\"revoked_tokens\":{\"k\":2.5,\"bits\":[1]}}")]
        [TestCase("{\"revoked_tokens\":{\"m\":\"x\",\"k\":3,\"bits\":[1]}}")]
        [TestCase("{\"revoked_users\":[]}")]
        [TestCase("{\"revoked_tokens\":[]}")]
        [TestCase("[]")]
        [TestCase("")]
        [TestCase("not json")]
        [TestCase("{\"revoked_tokens\":{\"k\":3,\"bits\":[1]}} trailing")]
        public void RevocationRejectsBadShapes(string body)
        {
            Assert.CatchAsync(async () => await Revocation(new FakeAgs(), body));
        }

        private static async Task<long> RevokedAt(string literal)
        {
            var rl = await Revocation(new FakeAgs(),
                "{\"revoked_tokens\":{\"k\":3,\"bits\":[1]},\"revoked_users\":[{\"id\":\"u1\",\"revoked_at\":" + literal + "}]}");
            Assert.AreEqual("u1", rl.RevokedUsers[0].Id);
            return rl.RevokedUsers[0].RevokedAt;
        }

        [Test]
        public async Task RevokedAtForms()
        {
            Assert.AreEqual(1700000000L, await RevokedAt("\"2023-11-14T22:13:20Z\""));
            Assert.AreEqual(1700000000L, await RevokedAt("\"2023-11-14T22:13:20.987654321Z\""), "fractional seconds floor");
            Assert.AreEqual(1700000000L, await RevokedAt("\"2023-11-15T05:13:20+07:00\""));
            Assert.AreEqual(1700000000L, await RevokedAt("\"2023-11-14T22:13:20-00:00\""));
            Assert.AreEqual(1700000000L, await RevokedAt("1700000000"));
            Assert.AreEqual(1700000000L, await RevokedAt("1700000000.9"));
            Assert.AreEqual(1700000000L, await RevokedAt("\"1700000000\""));
            Assert.AreEqual(1700000000L, await RevokedAt("\"1700000000.5\""));
        }

        [TestCase("null")]
        [TestCase("\"\"")]
        [TestCase("\"garbage\"")]
        [TestCase("\"2023-13-45T25:00:00Z\"")]
        [TestCase("true")]
        [TestCase("{}")]
        [TestCase("[]")]
        public void RevokedAtErrorsNeverMeanNotRevoked(string literal)
        {
            Assert.CatchAsync(async () => await RevokedAt(literal));
        }

        [Test]
        public void RevokedAtMissingOrUserWithoutIdIsAnError()
        {
            Assert.CatchAsync(async () => await Revocation(new FakeAgs(),
                "{\"revoked_tokens\":{\"k\":3,\"bits\":[1]},\"revoked_users\":[{\"id\":\"u1\"}]}"));
            Assert.CatchAsync(async () => await Revocation(new FakeAgs(),
                "{\"revoked_tokens\":{\"k\":3,\"bits\":[1]},\"revoked_users\":[{\"revoked_at\":1}]}"));
            Assert.CatchAsync(async () => await Revocation(new FakeAgs(),
                "{\"revoked_tokens\":{\"k\":3,\"bits\":[1]},\"revoked_users\":{}}"));
        }

        [Test]
        public async Task RevocationUsesBasicAuthAndNoLogin()
        {
            var http = new FakeAgs();
            await P(http).Revocation.GetAsync(ProviderContext.Empty, CancellationToken.None);
            var s = http.To("/oauth/revocationlist").Single();
            Assert.AreEqual("GET", s.Method);
            Assert.AreEqual("Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes("c:s")), s.Auth);
            Assert.AreEqual(0, http.Grants);
            Assert.IsEmpty(http.To("/oauth/token"));
        }

        [Test]
        public void NullClientIdOrSecretFailsFastWithoutARequest()
        {
            foreach (var (id, secret) in new (string?, string?)[] { (null, "s"), ("", "s"), ("c", null) })
            {
                var http = new FakeAgs();
                var p = P(http, Sdk(http, id!, secret!));
                var ex = Assert.CatchAsync(async () => await p.Revocation.GetAsync(ProviderContext.Empty, CancellationToken.None));
                StringAssert.Contains("client", ex!.Message);
                ex = Assert.CatchAsync(async () => await p.Roles.GetRoleAsync(ProviderContext.Empty, "r", CancellationToken.None));
                StringAssert.Contains("client", ex!.Message);
                Assert.IsEmpty(http.Requests, "nothing sent");
            }
        }

        // ---- roles and namespace context ----

        [Test]
        public async Task RoleUsesTheRoleEndpointWithBearer_AndOverrideItsOwn()
        {
            var http = new FakeAgs();
            http.RoleBody = "{\"roleId\":\"r1\",\"permissions\":[{\"resource\":\"ADMIN:*\",\"action\":15},{\"resource\":\"X\",\"action\":0}]}";
            var p = P(http);
            var role = await p.Roles.GetRoleAsync(ProviderContext.Empty, "role/1", CancellationToken.None);
            CollectionAssert.AreEqual(new[] { ("ADMIN:*", 15L), ("X", 0L) }, role.Select(x => (x.Resource, x.Action)));
            var s = http.To("/iam/v3/admin/roles/").Single();
            StringAssert.Contains("/iam/v3/admin/roles/role%2F1", s.Url);
            StringAssert.StartsWith("Bearer ", s.Auth);

            var ov = await p.Roles.GetRoleOverrideAsync(ProviderContext.Empty, "testns", "r1", CancellationToken.None);
            Assert.AreEqual(2, ov.Count);
            var o = http.To("/roleoverride/").Single();
            StringAssert.Contains("/iam/v3/admin/namespaces/testns/roleoverride/r1/permissions", o.Url);
            Assert.AreEqual(1, http.Grants, "one lazy login served both");
        }

        [Test]
        public async Task RoleKeyCaseDifferencesAreTolerated()
        {
            var http = new FakeAgs();
            http.RoleBody = "{\"Permissions\":[{\"Resource\":\"R1\",\"Action\":3},{\"resource\":\"R2\",\"Action\":1}]}";
            var role = await P(http).Roles.GetRoleAsync(ProviderContext.Empty, "r", CancellationToken.None);
            CollectionAssert.AreEqual(new[] { ("R1", 3L), ("R2", 1L) }, role.Select(x => (x.Resource, x.Action)));
        }

        [TestCase("true")]
        [TestCase("false")]
        [TestCase("2.0")]
        [TestCase("2.5")]
        [TestCase("\"2\"")]
        [TestCase("null")]
        [TestCase("18446744073709551615")]
        public void PermissionActionMustBeAnInteger(string action)
        {
            var http = new FakeAgs { RoleBody = "{\"permissions\":[{\"resource\":\"R\",\"action\":" + action + "}]}" };
            Assert.CatchAsync(async () => await P(http).Roles.GetRoleAsync(ProviderContext.Empty, "r", CancellationToken.None));
        }

        [TestCase("{\"permissions\":[{\"action\":1}]}")]
        [TestCase("{\"permissions\":[{\"resource\":\"\",\"action\":1}]}")]
        [TestCase("{\"permissions\":[1]}")]
        [TestCase("{\"permissions\":{}}")]
        [TestCase("[]")]
        public void MalformedRolesAreErrors(string body)
        {
            var http = new FakeAgs { RoleBody = body };
            Assert.CatchAsync(async () => await P(http).Roles.GetRoleAsync(ProviderContext.Empty, "r", CancellationToken.None));
        }

        [Test]
        public async Task NamespaceContextPassesThroughBeCasing()
        {
            var http = new FakeAgs();
            http.ContextBody = "{\"namespace\":\"testns\",\"type\":\"Game\",\"publisherNamespace\":\"pub\",\"studioNamespace\":\"std\"}";
            var c = await P(http).NamespaceContexts.GetAsync(ProviderContext.Empty, "testns", CancellationToken.None);
            Assert.AreEqual("Game", c.Type);
            Assert.AreEqual("pub", c.PublisherNamespace);
            Assert.AreEqual("std", c.StudioNamespace);
            StringAssert.Contains("/basic/v1/admin/namespaces/testns/context", http.To("/context").Single().Url);
            StringAssert.StartsWith("Bearer ", http.To("/context").Single().Auth);

            http.ContextBody = "{\"namespace\":\"testns\",\"type\":\"game\"}";
            c = await P(http).NamespaceContexts.GetAsync(ProviderContext.Empty, "testns", CancellationToken.None);
            Assert.AreEqual("game", c.Type);
            Assert.AreEqual("", c.StudioNamespace);
        }

        [Test]
        public async Task EmptyRoleBodiesAreAnEmptySet_NeverAnError()
        {
            foreach (var body in new[] { "{}", "{\"permissions\":null}", "{\"permissions\":[]}" })
            {
                var http = new FakeAgs { RoleBody = body };
                var role = await P(http).Roles.GetRoleAsync(ProviderContext.Empty, "r", CancellationToken.None);
                Assert.IsEmpty(role, body);
            }
        }

        [Test]
        public void NegativeActionIsRejected()
        {
            var http = new FakeAgs { RoleBody = "{\"permissions\":[{\"resource\":\"R\",\"action\":-1}]}" };
            var ex = Assert.CatchAsync(async () => await P(http).Roles.GetRoleAsync(ProviderContext.Empty, "r", CancellationToken.None));
            StringAssert.Contains("negative", ex!.Message);
        }

        private static HttpResponse WithMaxAge(HttpResponse r)
        {
            r.Headers["Cache-Control"] = new List<string> { "max-age=3600" };
            return r;
        }

        [Test]
        public async Task ProviderRequestsBypassTheInstanceHttpCache()
        {
            // http cache on, BE says max-age=3600: the validator must still fetch fresh data each call.
            var http = new FakeAgs();
            var sdk = Sdk(http, cache: new InMemoryCache());
            sdk.Credentials.StoreToken(new TokenData { AccessToken = "held", ExpiresIn = 3600, IssuedAt = DateTime.UtcNow, TokenType = "Bearer" });
            int version = 0;
            http.Hook = req =>
            {
                if (req.Path.EndsWith("/oauth/jwks")) return Task.FromResult<HttpResponse>(null!);
                int v = Interlocked.Increment(ref version);
                var body = req.Path.EndsWith("/revocationlist")
                    ? "{\"revoked_tokens\":{\"k\":3,\"bits\":[" + v + "]}}"
                    : "{\"permissions\":[{\"resource\":\"R" + v + "\",\"action\":1}]}";
                return Task.FromResult(WithMaxAge(FakeAgs.Json(200, body)));
            };
            var p = P(http, sdk);
            var r1 = await p.Revocation.GetAsync(ProviderContext.Empty, CancellationToken.None);
            var r2 = await p.Revocation.GetAsync(ProviderContext.Empty, CancellationToken.None);
            Assert.AreNotEqual(r1.Filter.Bits[0], r2.Filter.Bits[0], "second revocation fetch hit the network");
            var a = await p.Roles.GetRoleAsync(ProviderContext.Empty, "r", CancellationToken.None);
            var b = await p.Roles.GetRoleAsync(ProviderContext.Empty, "r", CancellationToken.None);
            Assert.AreNotEqual(a[0].Resource, b[0].Resource, "second role fetch hit the network");
            Assert.AreEqual(2, http.To("/revocationlist").Count());
            Assert.AreEqual(2, http.To("/iam/v3/admin/roles/").Count());
        }

        [Test]
        public async Task TokenStoredByAnotherPartyDuringAGatedLoginIsNotReplaced()
        {
            var http = new FakeAgs();
            var gate = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            http.GrantGate = gate.Task;
            var sdk = Sdk(http);
            var p = P(http, sdk);
            var call = Task.Run(() => p.Roles.GetRoleAsync(ProviderContext.Empty, "r", CancellationToken.None));
            SpinUntil(() => http.To("/oauth/token").Any());   // the login flight is in flight, blocked at the grant
            sdk.Credentials.StoreToken(new TokenData { AccessToken = "other-party", ExpiresIn = 3600, IssuedAt = DateTime.UtcNow, TokenType = "Bearer" });
            gate.SetResult(true);
            await call;
            // A later caller finds a held token and never starts another grant.
            var before = http.To("/oauth/token").Count();
            await p.NamespaceContexts.GetAsync(ProviderContext.Empty, "ns", CancellationToken.None);
            Assert.AreEqual(before, http.To("/oauth/token").Count(), "no further grant");
            var last = http.To("/context").Single();
            Assert.AreEqual(sdk.Credentials.GetCurrentToken()!.AccessToken, last.Auth.Substring("Bearer ".Length));
        }

        [Test]
        public async Task TokenStoredBeforeTheFlightStartsSkipsTheGrant()
        {
            var http = new FakeAgs();
            var sdk = Sdk(http);
            var p = P(http, sdk);
            sdk.Credentials.StoreToken(new TokenData { AccessToken = "pre", ExpiresIn = 3600, IssuedAt = DateTime.UtcNow, TokenType = "Bearer" });
            await p.Roles.GetRoleAsync(ProviderContext.Empty, "r", CancellationToken.None);
            Assert.AreEqual(0, http.Grants);
            Assert.AreEqual("Bearer pre", http.To("/iam/v3/admin/roles/").Single().Auth);
        }

        [Test]
        public void ServerErrorFaultsAfterRetries()
        {
            var http = new FakeAgs();
            var sdk = Sdk(http, retries: 2);
            http.Hook = req => Task.FromResult(req.Path.EndsWith("/revocationlist") ? FakeAgs.Json(500, "{}") : null!);
            Assert.CatchAsync(async () => await P(http, sdk).Revocation.GetAsync(ProviderContext.Empty, CancellationToken.None));
            Assert.AreEqual(3, http.To("/revocationlist").Count(), "initial attempt plus two retries");
        }

        // ---- lazy login ----

        [Test]
        public async Task LazyLoginHappensOnceUnderRealConcurrency()
        {
            var http = new FakeAgs();
            var gate = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            http.GrantGate = gate.Task;
            var sdk = Sdk(http);
            var p = P(http, sdk);

            const int n = 12;
            using (var start = new ManualResetEventSlim(false))
            {
                var calls = Enumerable.Range(0, n).Select(i => Task.Run(async () =>
                {
                    start.Wait();
                    if (i % 2 == 0) return (await p.Roles.GetRoleAsync(ProviderContext.Empty, "r" + i, CancellationToken.None)).Count;
                    await p.NamespaceContexts.GetAsync(ProviderContext.Empty, "ns", CancellationToken.None);
                    return 1;
                })).ToArray();
                start.Set();
                SpinUntil(() => http.To("/oauth/token").Any());
                Thread.Sleep(300);   // every caller is by now waiting on the one grant
                Assert.AreEqual(1, http.To("/oauth/token").Count(), "one grant request while all callers wait");
                Assert.IsEmpty(http.To("/iam/v3/admin/roles/"), "no admin request before the login finished");
                gate.SetResult(true);
                await Task.WhenAll(calls);
            }
            Assert.AreEqual(1, http.Grants);
            Assert.AreEqual(n / 2, http.To("/iam/v3/admin/roles/").Count());
            Assert.That(http.To("/iam/v3/admin/roles/").All(s => s.Auth.StartsWith("Bearer ey")));
        }

        [Test]
        public async Task HeldTokenIsNeverReplaced()
        {
            var http = new FakeAgs();
            var sdk = Sdk(http);
            sdk.Credentials.StoreToken(new TokenData { AccessToken = "held-token", ExpiresIn = 3600, IssuedAt = DateTime.UtcNow, TokenType = "Bearer" });
            await P(http, sdk).Roles.GetRoleAsync(ProviderContext.Empty, "r", CancellationToken.None);
            Assert.AreEqual(0, http.Grants);
            Assert.AreEqual("Bearer held-token", http.To("/iam/v3/admin/roles/").Single().Auth);
            Assert.IsEmpty(http.To("/oauth/token"));
        }

        [Test]
        public async Task FailedLoginFaultsAndSendsNoAdminRequest_ThenRecovers()
        {
            var http = new FakeAgs();
            int failing = 1;
            http.Hook = req => Task.FromResult(failing == 1 && req.Path.EndsWith("/oauth/token") ? FakeAgs.Json(401, "{\"error\":\"unauthorized_client\"}") : null!);
            var p = P(http);
            var ex = Assert.CatchAsync(async () => await p.Roles.GetRoleAsync(ProviderContext.Empty, "r", CancellationToken.None));
            StringAssert.Contains("login", ex!.Message);
            Assert.CatchAsync(async () => await p.NamespaceContexts.GetAsync(ProviderContext.Empty, "ns", CancellationToken.None));
            Assert.IsEmpty(http.To("/iam/v3/admin/roles/"));
            Assert.IsEmpty(http.To("/context"));

            failing = 0;   // a later call logs in again: failures are not cached
            var role = await p.Roles.GetRoleAsync(ProviderContext.Empty, "r", CancellationToken.None);
            Assert.AreEqual(1, role.Count);
        }

        [Test]
        public async Task CancellingACallerCancelsOnlyItsOwnWait()
        {
            var http = new FakeAgs();
            var gate = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            http.GrantGate = gate.Task;
            var p = P(http);
            using var cts = new CancellationTokenSource();
            var cancelled = Task.Run(() => p.Roles.GetRoleAsync(ProviderContext.Empty, "r", cts.Token));
            var other = Task.Run(() => p.Roles.GetRoleAsync(ProviderContext.Empty, "r", CancellationToken.None));
            SpinUntil(() => http.To("/oauth/token").Any());
            cts.Cancel();
            Assert.CatchAsync<OperationCanceledException>(async () => await cancelled);
            Assert.IsFalse(other.IsCompleted);
            gate.SetResult(true);
            Assert.AreEqual(1, (await other).Count);
            Assert.AreEqual(1, http.Grants, "the shared login was not cancelled");
        }

        // ---- failures never look like success ----

        [TestCase(401)]
        [TestCase(403)]
        [TestCase(404)]
        [TestCase(500)]
        [TestCase(301)]
        public void NonSuccessStatusFaultsEveryProvider(int status)
        {
            var http = new FakeAgs();
            var sdk = Sdk(http);
            sdk.Credentials.StoreToken(new TokenData { AccessToken = "held", ExpiresIn = 3600, IssuedAt = DateTime.UtcNow, TokenType = "Bearer" });
            http.Hook = req => Task.FromResult(req.Path.EndsWith("/oauth/jwks") ? null! : FakeAgs.Json(status, "{\"permissions\":[]}"));
            var p = P(http, sdk);
            Assert.CatchAsync(async () => await p.Revocation.GetAsync(ProviderContext.Empty, CancellationToken.None));
            Assert.CatchAsync(async () => await p.Roles.GetRoleAsync(ProviderContext.Empty, "r", CancellationToken.None));
            Assert.CatchAsync(async () => await p.Roles.GetRoleOverrideAsync(ProviderContext.Empty, "ns", "r", CancellationToken.None));
            Assert.CatchAsync(async () => await p.NamespaceContexts.GetAsync(ProviderContext.Empty, "ns", CancellationToken.None));
        }

        [Test]
        public void TransportErrorFaults()
        {
            var http = new FakeAgs { TransportError = new System.Net.Http.HttpRequestException("boom") };
            var p = P(http);
            Assert.CatchAsync(async () => await p.Revocation.GetAsync(ProviderContext.Empty, CancellationToken.None));
        }

        [Test]
        public void OversizedBodyIsRejected()
        {
            var http = new FakeAgs();
            http.Hook = req => Task.FromResult(req.Path.EndsWith("/revocationlist")
                ? new HttpResponse { StatusCode = 200, Body = new byte[IamTokenValidator_MaxBody() + 1] } : null!);
            var ex = Assert.CatchAsync(async () => await P(http).Revocation.GetAsync(ProviderContext.Empty, CancellationToken.None));
            StringAssert.Contains("larger", ex!.Message);
        }

        private static int IamTokenValidator_MaxBody() => IamTokenValidator_Const.Max;

        private static class IamTokenValidator_Const
        {
            public static readonly int Max = (int)typeof(IamTokenValidator)
                .GetField("MaxBodyBytes", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!.GetRawConstantValue()!;
        }

        [Test]
        public async Task ValidatorReportsUnavailableWhenAProviderFaults()
        {
            var tok = Fixtures.Token("valid");
            var http = new FakeAgs { Fixture = tok };
            http.Hook = req => Task.FromResult(req.Path.EndsWith("/revocationlist") ? FakeAgs.Json(500, "{}") : null!);
            var r = await IamTokenValidator.Create(Sdk(http)).ValidateAsync((string)tok["jwt"], new ValidateOptions { Namespace = "testns" });
            Assert.AreEqual("Unavailable", r.Outcome);
        }

        [Test]
        public async Task PermissionsClaimIsRequiredByTheWrapperAlways()
        {
            var http = new FakeAgs();
            string Sign(string payload)
            {
                var head = B64Url(Encoding.UTF8.GetBytes("{\"alg\":\"RS256\",\"typ\":\"JWT\",\"kid\":\"login-k\"}"));
                var body = B64Url(Encoding.UTF8.GetBytes(payload));
                var sig = http.Rsa.SignData(Encoding.ASCII.GetBytes(head + "." + body), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
                return head + "." + body + "." + B64Url(sig);
            }
            long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            string noPerms = Sign("{\"exp\":" + (now + 600) + ",\"iat\":" + (now - 60) + ",\"sub\":\"u\"}");
            string nullPerms = Sign("{\"exp\":" + (now + 600) + ",\"iat\":" + (now - 60) + ",\"permissions\":null}");

            var r = await IamTokenValidator.Create(Sdk(http)).ValidateAsync(noPerms, new ValidateOptions());
            Assert.AreEqual("Unauthenticated", r.Outcome);
            Assert.AreEqual("token is not an access token (no permissions claim)", ((TokenValidationResult.Unauthenticated)r).Reason);

            // A caller's options object cannot turn the check off through the wrapper.
            var r2 = await IamTokenValidator.Create(Sdk(http), new TokenValidatorOptions()).ValidateAsync(noPerms, new ValidateOptions());
            Assert.AreEqual("Unauthenticated", r2.Outcome);

            Assert.AreEqual("Ok", (await IamTokenValidator.Create(Sdk(http)).ValidateAsync(nullPerms, new ValidateOptions())).Outcome);
        }

        private static string B64Url(byte[] b) => Convert.ToBase64String(b).TrimEnd('=').Replace('+', '-').Replace('/', '_');
    }
}
