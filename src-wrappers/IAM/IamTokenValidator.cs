// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Numerics;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using AccelByte.SDK.Auth;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace AccelByte.SDK.Services.IAM
{
    /// <summary>
    /// Token validator wired to the AGS IAM and Basic services behind an <see cref="AccelByteInstance"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <see cref="Create"/> returns a validator whose JWKS, revocation list, role permissions and namespace context come
    /// from the services behind the instance:
    /// </para>
    /// <list type="bullet">
    /// <item>JWKS and the revocation list use the client credentials of the instance (no token needed). A null client id
    /// or secret fails the call with an <see cref="InvalidOperationException"/> before any request is sent.</item>
    /// <item>Role and namespace-context lookups are admin calls and need a bearer token. When the instance holds none,
    /// the first such call logs in once with <see cref="OAuth2Service.LoginClientAsync"/> (client credentials; concurrent
    /// callers share one login) and proceeds. A failed login fails the call (the validator reports Unavailable, or
    /// InsufficientPermissions under FailOpen) and no admin request is sent. A token the instance already holds is
    /// used as is, never replaced. A held token that has expired is not replaced by a login either: it is refreshed by the
    /// credential manager (or the 401 refresh path of the request, which may store a new token), and if that fails the call
    /// fails (Unavailable) without a re-login. The client credentials need <c>ADMIN:ROLE [READ]</c> and
    /// <c>ADMIN:NAMESPACE:{namespace}:NAMESPACE [READ]</c>.</item>
    /// <item><see cref="ValidateOptions.AdditionalHeaders"/> are sent on every call, JWKS included, except
    /// <c>Authorization</c> (any casing), which is dropped and never overrides the real one.</item>
    /// </list>
    /// <para>
    /// The calls go through the SDK HTTP pipeline directly rather than the generated operations: those cannot carry
    /// per-request headers, and the revocation list needs exact unsigned 64-bit integers (read from the JSON text,
    /// never through a double) and a <c>revoked_at</c> that may be an RFC 3339 string or a number. Providers fault on any
    /// non-2xx status, transport error or undecodable body; they never return an empty success. Their requests never read
    /// or write the instance's HTTP GET cache (<c>http_enable_cache</c>), so a BE <c>Cache-Control: max-age</c> cannot make
    /// a revocation list or role stale beyond the validator's own TTLs. A role body without permissions (<c>{}</c> or
    /// <c>"permissions": null</c>) is an empty set, which grants nothing; a negative action is an error.
    /// </para>
    /// <para>
    /// The JWKS fetch of the core cache takes no arguments, so the headers of the validation in progress travel in an
    /// <see cref="AsyncLocal{T}"/> read by the JWKS HTTP decorator. It is set inside <see cref="ValidateAsync"/> only, so
    /// concurrent validations never see each other's headers and nothing leaks to the caller.
    /// </para>
    /// </remarks>
    public sealed class IamTokenValidator
    {
        private const string JwksPath = "/iam/v3/oauth/jwks";
        private const string RevocationPath = "/iam/v3/oauth/revocationlist";
        private const string RolePath = "/iam/v3/admin/roles/{roleId}";
        private const string OverridePath = "/iam/v3/admin/namespaces/{namespace}/roleoverride/{roleId}/permissions";
        private const string ContextPath = "/basic/v1/admin/namespaces/{namespace}/context";

        /// <summary>Largest response body the providers decode. The HTTP layer returns whole bodies, so this is checked after the read.</summary>
        internal const int MaxBodyBytes = 16 * 1024 * 1024;

        private static readonly AsyncLocal<IReadOnlyDictionary<string, string>> CurrentHeaders = new AsyncLocal<IReadOnlyDictionary<string, string>>();

        private readonly TokenValidator delegateValidator;
        private readonly Api api;

        private IamTokenValidator(TokenValidator validator, Api api)
        {
            delegateValidator = validator;
            this.api = api;
        }

        /// <summary>The providers behind this validator (test hook).</summary>
        internal Providers Providers => api.Providers;

        /// <summary>Builds a validator over the IAM and Basic services behind <paramref name="sdk"/>.</summary>
        /// <param name="sdk">The SDK instance; supplies the HTTP pipeline, config and credential manager.</param>
        /// <param name="options">Validator options; null means the defaults. <see cref="TokenValidatorOptions.RequirePermissionsClaim"/>
        /// is always forced to true: IAM refresh and ID tokens carry no permissions claim and must not pass as access tokens.
        /// A bool cannot tell "unset" from "false", so the wrapper does not let callers turn it off. The object is mutated.</param>
        /// <returns>The validator.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="sdk"/> is null.</exception>
        public static IamTokenValidator Create(AccelByteInstance sdk, TokenValidatorOptions options = null)
        {
            if (sdk == null) throw new ArgumentNullException(nameof(sdk));
            var api = new Api(sdk);
            var jwks = new JwksCache(new HeaderHttpClient(sdk.HttpClient, CurrentHeaders), sdk.Config, sdk.Debugger);
            var opts = options ?? new TokenValidatorOptions();
            opts.RequirePermissionsClaim = true;
            var validator = new TokenValidator(new JwtValidator(), jwks, api.Providers, opts, sdk.Debugger);
            return new IamTokenValidator(validator, api);
        }

        /// <summary>
        /// Validates <paramref name="token"/>: signature and claims, revocation, namespace and (when requested) permission.
        /// </summary>
        /// <param name="token">The access token.</param>
        /// <param name="options">What to check; null means no namespace, user or permission check.</param>
        /// <param name="ct">Cancels the caller's wait only; a fetch shared with other callers continues.</param>
        /// <returns>The outcome. Does not throw for bad input or provider failure; only caller cancellation throws <see cref="OperationCanceledException"/>.</returns>
        public async Task<TokenValidationResult> ValidateAsync(string token, ValidateOptions options = null, CancellationToken ct = default)
        {
            var vo = options ?? new ValidateOptions();
            // Set here, inside an async method: the value flows into the JWKS fetch of this validation only and is
            // restored when this method returns, so it never reaches the caller or a concurrent validation.
            CurrentHeaders.Value = vo.AdditionalHeaders;
            return await delegateValidator.ValidateAsync(token, vo, ct);
        }

        /// <summary>Decodes the claims of <paramref name="token"/> without verifying anything. Never throws.</summary>
        /// <param name="token">The access token.</param>
        /// <returns>The parsed claims or the reason they could not be read.</returns>
        public ClaimsParseResult ParseAccessToken(string token) => Claims.ParseAccessToken(token);

        // ---- JWKS header decorator ----

        /// <summary>Adds the headers of the validation in progress to every request (only the JWKS fetch uses it).</summary>
        private sealed class HeaderHttpClient : IHttpClient
        {
            private readonly IHttpClient inner;
            private readonly AsyncLocal<IReadOnlyDictionary<string, string>> headers;

            public HeaderHttpClient(IHttpClient inner, AsyncLocal<IReadOnlyDictionary<string, string>> headers)
            {
                this.inner = inner;
                this.headers = headers;
            }

            public event Action<HttpRequest, Exception> OnNetworkError
            {
                add { inner.OnNetworkError += value; }
                remove { inner.OnNetworkError -= value; }
            }

            public event Action<HttpRequest, HttpResponse> OnServerError
            {
                add { inner.OnServerError += value; }
                remove { inner.OnServerError -= value; }
            }

            public Task<HttpResponse> SendAsync(HttpRequest req, CancellationToken ct)
            {
                var extra = headers.Value;
                if (extra != null && extra.Count > 0)
                {
                    var merged = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    if (req.Headers != null)
                        foreach (var kv in req.Headers) merged[kv.Key] = kv.Value;
                    merged["Accept"] = "application/json";
                    foreach (var kv in Sanitize(extra)) merged[kv.Key] = kv.Value;
                    req.Headers = new Dictionary<string, string>(merged, StringComparer.OrdinalIgnoreCase);
                }
                return inner.SendAsync(req, ct);
            }
        }

        /// <summary>The additional headers without null entries and without Authorization (any casing).</summary>
        private static Dictionary<string, string> Sanitize(IReadOnlyDictionary<string, string> additional)
        {
            var h = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (additional == null) return h;
            foreach (var kv in additional)
            {
                if (kv.Key == null || kv.Value == null) continue;
                if (string.Equals(kv.Key, "Authorization", StringComparison.OrdinalIgnoreCase)) continue;
                h[kv.Key] = kv.Value;
            }
            return h;
        }

        // ---- HTTP + lazy login ----

        private sealed class Api
        {
            private readonly AccelByteInstance sdk;
            private readonly object loginGate = new object();
            private Task loginFlight;

            public Providers Providers { get; }

            public Api(AccelByteInstance sdk)
            {
                this.sdk = sdk;
                Providers = new Providers(new RevocationProvider(this), new RoleProvider(this), new ContextProvider(this));
            }

            private bool TokenHeld()
            {
                var t = sdk.Credentials.GetCurrentToken();
                return t != null && !string.IsNullOrEmpty(t.AccessToken);
            }

            /// <summary>Makes sure the instance holds a token, logging in once with client credentials if not. Cancelling <paramref name="ct"/> abandons only this caller's wait.</summary>
            private Task EnsureTokenAsync(CancellationToken ct)
            {
                if (TokenHeld()) return Task.CompletedTask;
                Task flight;
                lock (loginGate)
                {
                    // One login in flight at a time; a finished flight is replaced (failures are not cached).
                    if (loginFlight == null || loginFlight.IsCompleted) loginFlight = StartLogin();
                    flight = loginFlight;
                }
                return WaitAsync(flight, ct);
            }

            private Task StartLogin()
            {
                var t = LoginAsync();
                // Callers may all have abandoned their wait: never leave the fault unobserved.
                t.ContinueWith(x => { var ignored = x.Exception; }, CancellationToken.None, TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
                return t;
            }

            private async Task LoginAsync()
            {
                RequireClientCredentials();
                if (TokenHeld()) return;   // re-checked inside the flight: a token stored meanwhile is never replaced
                try
                {
                    // Not tied to any caller's token: other callers share this login. The wrapper joins a same-identity
                    // flight and skips the grant while a valid token is held.
                    await new OAuth2Service(sdk).LoginClientAsync(ct: CancellationToken.None);
                }
                catch (Exception e)
                {
                    throw new InvalidOperationException("token validator: admin token login failed: " + e.Message, e);
                }
                if (!TokenHeld()) throw new InvalidOperationException("token validator: admin token unavailable after login");
            }

            // Waits for t; cancelling ct abandons only this wait, never t itself.
            private static async Task WaitAsync(Task t, CancellationToken ct)
            {
                if (!ct.CanBeCanceled || t.IsCompleted) { await t; return; }
                var cancelled = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                using (ct.Register(s => ((TaskCompletionSource<bool>)s).TrySetResult(true), cancelled))
                {
                    if (await Task.WhenAny(t, cancelled.Task) != t) throw new OperationCanceledException(ct);
                }
                await t;
            }

            private void RequireClientCredentials()
            {
                if (string.IsNullOrEmpty(sdk.Config.ClientID()))
                    throw new InvalidOperationException("token validator: the SDK config has no client id");
                if (sdk.Config.ClientSecret() == null)
                    throw new InvalidOperationException("token validator: the SDK config has no client secret");
            }

            /// <summary>GET <paramref name="path"/> and parse the JSON body. Any failure faults the task.</summary>
            public async Task<JToken> GetJsonAsync(ProviderContext ctx, string path, bool bearer, CancellationToken ct, params string[] pathParams)
            {
                if (bearer) await EnsureTokenAsync(ct);
                else RequireClientCredentials();

                // Never through the instance GET cache: freshness here is governed by the validator's own TTLs, not by a BE max-age.
                var b = sdk.Raw().WithoutCache().Get(sdk.Config.BaseURL().TrimEnd('/') + path);
                for (int i = 0; i + 1 < pathParams.Length; i += 2) b.WithPathParam(pathParams[i], pathParams[i + 1]);
                var h = Sanitize(ctx?.AdditionalHeaders);
                h["Accept"] = "application/json";
                foreach (var kv in h) b.WithHeader(kv.Key, kv.Value);
                // Auth is applied last and Authorization was dropped above, so it cannot be overridden.
                if (bearer) b.WithBearerToken(ct);
                else b.WithBasicAuth(sdk.Config.ClientID(), sdk.Config.ClientSecret());

                var resp = await b.ExecuteAsync(ct);
                if (resp == null) throw new InvalidOperationException("token validator: GET " + path + ": no response");
                if (resp.StatusCode < 200 || resp.StatusCode >= 300) throw new AccelByteServiceException(resp);
                var body = resp.Body ?? new byte[0];
                if (body.Length > MaxBodyBytes)
                    throw new InvalidOperationException("token validator: GET " + path + ": response body larger than " + MaxBodyBytes + " bytes");
                return ParseJson(body, path);
            }
        }

        // ---- JSON helpers ----

        internal static JToken ParseJson(byte[] body, string what)
        {
            try
            {
                using (var sr = new StreamReader(new MemoryStream(body), new UTF8Encoding(false), true))
                using (var reader = new JsonTextReader(sr) { DateParseHandling = DateParseHandling.None, FloatParseHandling = FloatParseHandling.Double, MaxDepth = 64 })
                {
                    var token = JToken.Load(reader);
                    if (reader.Read()) throw new JsonException("trailing content");
                    return token;
                }
            }
            catch (Exception e) when (e is JsonException || e is ArgumentException)
            {
                throw new InvalidOperationException("token validator: " + what + ": response is not JSON: " + e.Message, e);
            }
        }

        private static InvalidOperationException Bad(string message) => new InvalidOperationException("token validator: " + message);

        /// <summary>Property by exact name, then case-insensitively (the BE answers camelCase and PascalCase in places).</summary>
        private static JToken Key(JObject obj, string name)
        {
            if (obj.TryGetValue(name, StringComparison.Ordinal, out var v)) return v;
            if (obj.TryGetValue(name, StringComparison.OrdinalIgnoreCase, out v)) return v;
            return null;
        }

        private static bool Absent(JToken n) => n == null || n.Type == JTokenType.Null || n.Type == JTokenType.Undefined;

        // ---- revocation list ----

        private sealed class RevocationProvider : IRevocationListProvider
        {
            private readonly Api api;
            public RevocationProvider(Api api) { this.api = api; }

            public async Task<RevocationList> GetAsync(ProviderContext ctx, CancellationToken ct)
                => DecodeRevocation(await api.GetJsonAsync(ctx, RevocationPath, false, ct));
        }

        internal static RevocationList DecodeRevocation(JToken body)
        {
            if (!(body is JObject obj)) throw Bad("decode revocation list: not a JSON object");
            var tokens = obj["revoked_tokens"];
            if (Absent(tokens)) throw Bad("decode revocation list: revoked_tokens is missing");
            if (!(tokens is JObject t)) throw Bad("decode revocation list: revoked_tokens is not an object");
            var filter = BloomParamsOf(t);

            var users = new List<RevokedUser>();
            var usersRaw = obj["revoked_users"];
            if (!Absent(usersRaw))
            {
                if (!(usersRaw is JArray arr)) throw Bad("decode revocation list: revoked_users is not a list");
                foreach (var u in arr)
                {
                    var idTok = (u as JObject)?["id"];
                    if (idTok == null || idTok.Type != JTokenType.String || string.IsNullOrEmpty((string)idTok))
                        throw Bad("revoked user without id: " + u);
                    var id = (string)idTok;
                    try { users.Add(new RevokedUser(id, ParseRevokedAt(((JObject)u)["revoked_at"]))); }
                    catch (ArgumentException e) { throw Bad("revoked user '" + id + "': " + e.Message); }
                }
            }
            return new RevocationList(filter, users);
        }

        private static BigInteger U64(JToken n, string what)
        {
            if (n == null || n.Type != JTokenType.Integer) throw Bad(what + " is not an unsigned integer: " + n);
            var v = ((JValue)n).Value;
            BigInteger b = v is BigInteger bi ? bi : new BigInteger(Convert.ToInt64(v, CultureInfo.InvariantCulture));
            if (b.Sign < 0 || b > ulong.MaxValue) throw Bad(what + " is out of range: " + b);
            return b;
        }

        private static BloomParams BloomParamsOf(JObject t)
        {
            long? m = null;
            var mRaw = t["m"];
            if (!Absent(mRaw))
            {
                var mv = U64(mRaw, "revoked_tokens.m");
                if (mv > long.MaxValue) throw Bad("revoked_tokens.m is out of range: " + mv);
                m = (long)mv;
            }
            var kv = U64(t["k"], "revoked_tokens.k");
            if (kv > long.MaxValue) throw Bad("revoked_tokens.k is out of range: " + kv);
            var bitsRaw = t["bits"];
            if (Absent(bitsRaw)) throw Bad("revoked_tokens.bits is missing");
            if (!(bitsRaw is JArray words)) throw Bad("revoked_tokens.bits is not a list");
            var bits = new ulong[words.Count];
            for (int i = 0; i < bits.Length; i++) bits[i] = (ulong)U64(words[i], "revoked_tokens.bits[" + i + "]");
            return new BloomParams(m, (long)kv, bits);
        }

        private static readonly Regex Rfc3339 = new Regex(
            @"^(\d{4})-(\d{2})-(\d{2})[Tt ](\d{2}):(\d{2}):(\d{2})(?:\.\d+)?([Zz]|[+-]\d{2}:?\d{2})$", RegexOptions.CultureInvariant);

        /// <summary>Epoch seconds (floored) from a JSON number, a numeric string or an RFC 3339 string.</summary>
        /// <exception cref="ArgumentException">Missing, null or unparsable: never a value that could mean "not revoked".</exception>
        internal static long ParseRevokedAt(JToken raw)
        {
            if (Absent(raw)) throw new ArgumentException("missing revoked_at");
            if (raw.Type == JTokenType.Integer)
            {
                var v = ((JValue)raw).Value;
                if (v is BigInteger bi)
                {
                    if (bi > long.MaxValue || bi < long.MinValue) throw new ArgumentException("bad revoked_at " + raw);
                    return (long)bi;
                }
                return Convert.ToInt64(v, CultureInfo.InvariantCulture);
            }
            if (raw.Type == JTokenType.Float) return FloorDouble((double)raw, raw.ToString());
            if (raw.Type != JTokenType.String) throw new ArgumentException("bad revoked_at " + raw);

            var text = ((string)raw).Trim();
            if (text.Length == 0) throw new ArgumentException("empty revoked_at");
            var m = Rfc3339.Match(text);
            if (!m.Success)
            {
                if (decimal.TryParse(text, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var d))
                {
                    var f = Math.Floor(d);
                    if (f < long.MinValue || f > long.MaxValue) throw new ArgumentException("bad revoked_at '" + text + "'");
                    return (long)f;
                }
                throw new ArgumentException("bad revoked_at '" + text + "'");
            }
            try
            {
                var zone = m.Groups[7].Value;
                TimeSpan offset;
                if (zone == "Z" || zone == "z") offset = TimeSpan.Zero;
                else
                {
                    var digits = zone.Substring(1).Replace(":", "");
                    var span = new TimeSpan(int.Parse(digits.Substring(0, 2), CultureInfo.InvariantCulture), int.Parse(digits.Substring(2), CultureInfo.InvariantCulture), 0);
                    offset = zone[0] == '-' ? -span : span;
                }
                var dto = new DateTimeOffset(
                    int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture), int.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture),
                    int.Parse(m.Groups[3].Value, CultureInfo.InvariantCulture), int.Parse(m.Groups[4].Value, CultureInfo.InvariantCulture),
                    int.Parse(m.Groups[5].Value, CultureInfo.InvariantCulture), int.Parse(m.Groups[6].Value, CultureInfo.InvariantCulture), offset);
                return dto.ToUnixTimeSeconds();
            }
            catch (ArgumentException e)
            {
                throw new ArgumentException("bad revoked_at '" + text + "': " + e.Message);
            }
        }

        private static long FloorDouble(double v, string shown)
        {
            if (double.IsNaN(v) || double.IsInfinity(v)) throw new ArgumentException("bad revoked_at " + shown);
            var f = Math.Floor(v);
            if (f < -9.2e18 || f > 9.2e18) throw new ArgumentException("bad revoked_at " + shown);
            return (long)f;
        }

        // ---- roles ----

        private sealed class RoleProvider : IRolePermissionProvider
        {
            private readonly Api api;
            public RoleProvider(Api api) { this.api = api; }

            public async Task<IReadOnlyList<Permission>> GetRoleAsync(ProviderContext ctx, string roleId, CancellationToken ct)
                => DecodePermissions(await api.GetJsonAsync(ctx, RolePath, true, ct, "roleId", roleId), "role '" + roleId + "'");

            // The BE answers 200 with the role's own permissions when the namespace has no override.
            public async Task<IReadOnlyList<Permission>> GetRoleOverrideAsync(ProviderContext ctx, string ns, string roleId, CancellationToken ct)
                => DecodePermissions(await api.GetJsonAsync(ctx, OverridePath, true, ct, "namespace", ns, "roleId", roleId),
                    "role override '" + ns + "'/'" + roleId + "'");
        }

        internal static IReadOnlyList<Permission> DecodePermissions(JToken body, string what)
        {
            if (!(body is JObject obj)) throw Bad("decode " + what + ": not a JSON object");
            var items = Key(obj, "permissions");
            var list = new List<Permission>();
            if (Absent(items)) return list;
            if (!(items is JArray arr)) throw Bad("decode " + what + ": permissions is not a list");
            foreach (var item in arr)
            {
                if (!(item is JObject p)) throw Bad("decode " + what + ": permission is not an object");
                var resource = Key(p, "resource");
                var action = Key(p, "action");
                if (resource == null || resource.Type != JTokenType.String || string.IsNullOrEmpty((string)resource))
                    throw Bad("decode " + what + ": permission without resource");
                // Only a JSON integer: a bool, float or string is a malformed role, never a silently coerced action.
                if (action == null || action.Type != JTokenType.Integer || ((JValue)action).Value is BigInteger)
                    throw Bad("decode " + what + ": permission action is not an integer: " + action);
                var actionValue = Convert.ToInt64(((JValue)action).Value, CultureInfo.InvariantCulture);
                if (actionValue < 0) throw Bad("decode " + what + ": permission action is negative: " + actionValue);
                list.Add(new Permission((string)resource, actionValue));
            }
            return list;
        }

        // ---- namespace context ----

        private sealed class ContextProvider : INamespaceContextProvider
        {
            private readonly Api api;
            public ContextProvider(Api api) { this.api = api; }

            public async Task<NamespaceContext> GetAsync(ProviderContext ctx, string ns, CancellationToken ct)
            {
                var b = await api.GetJsonAsync(ctx, ContextPath, true, ct, "namespace", ns);
                if (!(b is JObject obj)) throw Bad("decode namespace context '" + ns + "': not a JSON object");
                return new NamespaceContext(Text(obj, "namespace"), Text(obj, "type"), Text(obj, "publisherNamespace"), Text(obj, "studioNamespace"));
            }

            private static string Text(JObject obj, string name)
            {
                var v = Key(obj, name);
                if (Absent(v)) return "";
                if (v.Type != JTokenType.String) throw Bad("decode namespace context: " + name + " is not a string");
                return (string)v;
            }
        }
    }
}
