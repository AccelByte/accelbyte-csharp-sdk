// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Shared support for the token validator tests: fixture loader and fake providers.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using AccelByte.SDK.Auth;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace AccelByte.SDK.Tests.EditMode.Auth
{
    /// <summary>Loads token-validation-fixtures.json (see scripts/token-fixtures/README.md in the test-core repo).</summary>
    internal static class Fixtures
    {
        private static JObject root;
        private static readonly object Lock = new object();

        public static JObject Root
        {
            get
            {
                lock (Lock)
                {
                    if (root == null)
                    {
                        var path = Path.Combine(AppContext.BaseDirectory, "Auth", "testdata", "token-validation-fixtures.json");
                        using var reader = new JsonTextReader(new StreamReader(path, Encoding.UTF8)) { DateParseHandling = DateParseHandling.None };
                        root = JObject.Load(reader);
                    }
                    return root;
                }
            }
        }

        public static JArray Section(string name) => (JArray)Root[name];

        public static JObject Token(string name)
        {
            foreach (var t in Section("tokens"))
                if ((string)t["name"] == name) return (JObject)t;
            throw new InvalidOperationException("fixture token not found: " + name);
        }

        public static string Jwt(string tokenName) => (string)Token(tokenName)["jwt"];

        public static string JwksJson() => Root["jwks"].ToString(Formatting.None);

        /// <summary>Text of a nullable string field, "" when null or absent.</summary>
        public static string Text(JToken n, string field)
        {
            var v = n?[field];
            return v == null || v.Type == JTokenType.Null ? "" : (string)v;
        }

        /// <summary>Boolean field, false when null or absent.</summary>
        public static bool Flag(JToken n, string field)
        {
            var v = n?[field];
            return v != null && v.Type == JTokenType.Boolean && (bool)v;
        }

        /// <summary>Unsigned 64-bit word from a JSON integer, never through a double.</summary>
        public static ulong Word(JToken n) => BloomParams.WordOf(((JValue)n).Value);

        public static ulong[] Words(JToken arr)
        {
            var a = (JArray)arr;
            var o = new ulong[a.Count];
            for (int i = 0; i < o.Length; i++) o[i] = Word(a[i]);
            return o;
        }

        public static long? OptLong(JToken n, string field)
        {
            var v = n[field];
            return v == null || v.Type == JTokenType.Null ? (long?)null : (long)v;
        }

        public static List<Permission> Perms(JToken arr)
        {
            var o = new List<Permission>();
            foreach (var p in arr) o.Add(new Permission((string)p["resource"], (long)p["action"]));
            return o;
        }

        public static NamespaceContext Context(JToken c) =>
            new NamespaceContext(Text(c, "namespace"), Text(c, "type"), Text(c, "publisherNamespace"), Text(c, "studioNamespace"));

        public static BloomParams Bloom(JToken b) => new BloomParams(OptLong(b, "m"), (long)b["k"], Words(b["bits"]));
    }

    /// <summary>Serves a JWKS body to a real JwksCache.</summary>
    internal sealed class JwksHttp : IHttpClient
    {
        private readonly string body;
        public int Calls;

#pragma warning disable 67
        public event Action<HttpRequest, Exception> OnNetworkError;
        public event Action<HttpRequest, HttpResponse> OnServerError;
#pragma warning restore 67

        public JwksHttp(string body) { this.body = body; }

        public Task<HttpResponse> SendAsync(HttpRequest req, CancellationToken ct)
        {
            Interlocked.Increment(ref Calls);
            return Task.FromResult(new HttpResponse { StatusCode = 200, Body = Encoding.UTF8.GetBytes(body) });
        }
    }

    internal sealed class MutableClock
    {
        private long ticks;
        public MutableClock(DateTimeOffset start) { ticks = start.UtcTicks; }
        public void Set(DateTimeOffset t) { Interlocked.Exchange(ref ticks, t.UtcTicks); }
        public DateTimeOffset Now => new DateTimeOffset(Interlocked.Read(ref ticks), TimeSpan.Zero);
        public Func<DateTimeOffset> Func => () => Now;
    }

    /// <summary>Fake providers answering from fixture token data; counts calls.</summary>
    internal sealed class TestEnv : IRevocationListProvider, IRolePermissionProvider, INamespaceContextProvider
    {
        public volatile JObject Tok;
        public volatile string Revocation = "ok";
        public volatile string Role = "ok";
        public volatile string NsContext = "ok";

        public int RevCalls, RoleCalls, CtxCalls;

        /// <summary>When set, every provider call waits for it.</summary>
        public volatile Task Gate;
        public volatile Func<List<Permission>> RoleOverride;
        public volatile BloomParams BloomOverride;
        public volatile IReadOnlyDictionary<string, string> LastHeaders;

        public TestEnv(JObject tok) { Tok = tok; }

        public void Set(JObject tok, string revocation, string role, string nsContext)
        {
            Tok = tok; Revocation = revocation; Role = role; NsContext = nsContext;
        }

        public Providers Providers() => new Providers(this, this, this);

        public static TokenValidator Validator(TestEnv env, TokenValidatorOptions o) => Validator(env.Providers(), o);

        public static TokenValidator Validator(Providers p, TokenValidatorOptions o) =>
            Validator(p, o, Fixtures.JwksJson());

        public static TokenValidator Validator(Providers p, TokenValidatorOptions o, string jwksJson)
        {
            var http = new JwksHttp(jwksJson);
            var jwks = new JwksCache(http, new InMemorySettings("https://test.example.com", "client", "secret", "ns"));
            return new TokenValidator(new JwtValidator(), jwks, p, o);
        }

        private async Task<T> After<T>(Func<T> body)
        {
            var g = Gate;
            if (g != null) await g;
            return body();
        }

        public Task<RevocationList> GetAsync(ProviderContext ctx, CancellationToken ct)
        {
            Interlocked.Increment(ref RevCalls);
            LastHeaders = ctx.AdditionalHeaders;
            return After(() =>
            {
                if (Revocation != "ok") throw new InvalidOperationException("revocation down");
                var rl = Tok["revocationList"];
                var bp = BloomOverride ?? Fixtures.Bloom(rl["bloom"]);
                var users = new List<RevokedUser>();
                foreach (var u in rl["revokedUsers"]) users.Add(new RevokedUser((string)u["id"], (long)u["revokedAt"]));
                return new RevocationList(bp, users);
            });
        }

        public Task<IReadOnlyList<Permission>> GetRoleAsync(ProviderContext ctx, string roleId, CancellationToken ct) =>
            RoleLookup("role", "", roleId);

        public Task<IReadOnlyList<Permission>> GetRoleOverrideAsync(ProviderContext ctx, string ns, string roleId, CancellationToken ct) =>
            RoleLookup("override", ns, roleId);

        private Task<IReadOnlyList<Permission>> RoleLookup(string kind, string ns, string roleId)
        {
            Interlocked.Increment(ref RoleCalls);
            return After<IReadOnlyList<Permission>>(() =>
            {
                var ov = RoleOverride;
                if (ov != null) return ov();
                if (Role != "ok") throw new InvalidOperationException("role down");
                foreach (var r in Tok["rolePermissions"])
                {
                    if ((string)r["kind"] == kind && (string)r["roleId"] == roleId
                        && (kind == "role" || Fixtures.Text(r, "namespace") == ns))
                        return Fixtures.Perms(r["permissions"]);
                }
                throw new InvalidOperationException("role " + ns + "/" + roleId + " not in fixture");
            });
        }

        public Task<NamespaceContext> GetAsync(ProviderContext ctx, string ns, CancellationToken ct)
        {
            Interlocked.Increment(ref CtxCalls);
            return After(() =>
            {
                if (NsContext != "ok") throw new InvalidOperationException("namespace context down");
                foreach (var c in Tok["namespaceContexts"])
                    if ((string)c["namespace"] == ns) return Fixtures.Context(c);
                throw new InvalidOperationException("namespace " + ns + " not in fixture");
            });
        }
    }
}
