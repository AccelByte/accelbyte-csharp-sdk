// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Local access token validation: signature and times (JwtValidator), issuer/audience, revocation, namespace and
// permissions. Backend-agnostic: all data comes from the Providers. Safe for concurrent use; caches are lazy and
// TTL-based (no timers); concurrent callers share one in-flight provider fetch per source.
// No ConfigureAwait(false) here: providers (for example a Unity HTTP client) may need the caller's context.
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace AccelByte.SDK.Auth
{
    /// <summary>
    /// Validates access tokens locally. Order: signature/exp/iat, iss/aud (opt-in), revocation (token, then user),
    /// extend_namespace, permission.
    /// </summary>
    public sealed class TokenValidator
    {
        private readonly JwtValidator jwt;
        private readonly JwksCache jwks;
        private readonly Providers providers;
        private readonly IDebugger log;
        private readonly Func<DateTimeOffset> clock;

        private readonly string expectedIssuer;
        private readonly string expectedAudience;
        private readonly TimeSpan revocationTtl;
        private readonly TimeSpan rolePermissionTtl;
        private readonly TimeSpan namespaceContextTtl;
        private readonly TimeSpan staleGrace;
        private readonly TimeSpan fetchTimeout;
        private readonly bool failOpen;
        private readonly bool requirePermissionsClaim;

        private readonly Cell<RevocationState> revocation = new Cell<RevocationState>();
        private readonly ConcurrentDictionary<string, Cell<IReadOnlyList<Permission>>> roles =
            new ConcurrentDictionary<string, Cell<IReadOnlyList<Permission>>>();
        private readonly ConcurrentDictionary<string, Cell<NamespaceContext>> nsContexts =
            new ConcurrentDictionary<string, Cell<NamespaceContext>>();

        /// <param name="jwt">Verifies signature, exp and iat and exposes the verified payload.</param>
        /// <param name="jwks">Key source for <paramref name="jwt"/> (share the SDK's JwksCache when one exists).</param>
        /// <param name="providers">The data sources.</param>
        /// <param name="options">Configuration; null means defaults.</param>
        /// <param name="debugger">Core logger for degraded decisions; null means no logging.</param>
        public TokenValidator(JwtValidator jwt, JwksCache jwks, Providers providers,
            TokenValidatorOptions options = null, IDebugger debugger = null)
        {
            this.jwt = jwt ?? throw new ArgumentNullException(nameof(jwt));
            this.jwks = jwks ?? throw new ArgumentNullException(nameof(jwks));
            this.providers = providers ?? new Providers(null, null, null);
            log = debugger ?? new NoOpDebugger();
            var o = options ?? new TokenValidatorOptions();
            clock = o.Clock ?? (() => DateTimeOffset.UtcNow);
            expectedIssuer = o.ExpectedIssuer ?? "";
            expectedAudience = o.ExpectedAudience ?? "";
            revocationTtl = Positive(o.RevocationTtl, TokenValidatorOptions.DefaultRevocationTtl);
            rolePermissionTtl = Positive(o.RolePermissionTtl, TokenValidatorOptions.DefaultRolePermissionTtl);
            namespaceContextTtl = Positive(o.NamespaceContextTtl, TokenValidatorOptions.DefaultNamespaceContextTtl);
            staleGrace = Positive(o.StaleGrace, TokenValidatorOptions.DefaultStaleGrace);
            fetchTimeout = NormalizeTimeout(o.FetchTimeout);
            failOpen = o.FailurePolicy == FailurePolicy.FailOpen;
            requirePermissionsClaim = o.RequirePermissionsClaim;
        }

        private static TimeSpan Positive(TimeSpan v, TimeSpan dflt) => v <= TimeSpan.Zero ? dflt : v;

        // System.Threading.Timer accepts due times up to uint.MaxValue - 1 ms (about 49.7 days).
        private const double MaxTimerMilliseconds = 4294967294.0;

        /// <summary>Infinite (-1 ms) and TimeSpan.MaxValue mean no timeout; other huge values clamp; non-positive means default.</summary>
        private static TimeSpan NormalizeTimeout(TimeSpan t)
        {
            if (t == Timeout.InfiniteTimeSpan || t == TimeSpan.MaxValue) return Timeout.InfiniteTimeSpan;
            if (t <= TimeSpan.Zero) return TokenValidatorOptions.DefaultFetchTimeout;
            if (t.TotalMilliseconds > MaxTimerMilliseconds) return TimeSpan.FromMilliseconds(MaxTimerMilliseconds);
            return t;
        }

        private DateTimeOffset Now() => clock();

        /// <summary>
        /// Checks <paramref name="token"/>. Bad input and provider failures map to a result and never throw; only
        /// cancellation of <paramref name="ct"/> throws <see cref="OperationCanceledException"/>, and it cancels only this
        /// caller's wait, never a fetch shared with other callers. A shared fetch uses the ProviderContext (additional
        /// headers) of the caller that started it.
        /// </summary>
        public async Task<TokenValidationResult> ValidateAsync(string token, ValidateOptions o, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            var vo = o ?? new ValidateOptions();
            try
            {
                return await ValidateCore(token, vo, ct);
            }
            catch (Exception e) when (!IsCallerCancel(e, ct))
            {
                return new TokenValidationResult.Unavailable("internal error: " + e.Message, e);
            }
        }

        private static bool IsCallerCancel(Exception e, CancellationToken ct) =>
            e is OperationCanceledException && ct.IsCancellationRequested;

        private async Task<TokenValidationResult> ValidateCore(string token, ValidateOptions vo, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(token)) return new TokenValidationResult.Unauthenticated("token is null or empty");
            var ctx = new ProviderContext(vo.AdditionalHeaders);

            string kid = jwt.ExtractKid(token);
            if (string.IsNullOrEmpty(kid)) return new TokenValidationResult.Unauthenticated("malformed token or missing kid");

            Models.RsaPublicKey key;
            try { key = await jwks.GetKeyAsync(kid, ct); }
            catch (Exception e) when (!IsCallerCancel(e, ct))
            {
                return new TokenValidationResult.Unauthenticated("signing key lookup failed: " + e.Message);
            }

            JwtValidationResult verified;
            try { verified = jwt.Validate(token, key); }
            catch (Exception e) when (!IsCallerCancel(e, ct))
            {
                // Whatever Validate throws on a hostile token (Newtonsoft conversions of wrongly typed or
                // oversized exp/iat, or a bug on malformed input) is the token's fault, never an outage.
                return new TokenValidationResult.Unauthenticated("token verification failed: " + e.Message);
            }
            if (!(verified is JwtValidationResult.Ok ok))
                return new TokenValidationResult.Unauthenticated(Describe(verified));
            if (ok.Claims.PayloadJson == null)
                return new TokenValidationResult.Unauthenticated("verified token carries no payload");

            Claims claims;
            try { claims = Claims.FromJson(ok.Claims.PayloadJson); }
            catch (FormatException e) { return new TokenValidationResult.Unauthenticated(e.Message); }

            if (expectedIssuer.Length > 0 && claims.Issuer != expectedIssuer)
                return new TokenValidationResult.Unauthenticated("issuer '" + claims.Issuer + "' does not match the expected issuer");
            if (expectedAudience.Length > 0 && !AudienceContains(claims.Audience, expectedAudience))
                return new TokenValidationResult.Unauthenticated("audience does not contain '" + expectedAudience + "'");
            if (requirePermissionsClaim && !claims.HasPermissionsClaim)
                return new TokenValidationResult.Unauthenticated("token is not an access token (no permissions claim)");

            var revFailure = await CheckRevocation(ctx, token, claims, ct);
            if (revFailure != null) return revFailure;

            if (claims.ExtendNamespace.Length > 0 && vo.Namespace.Length > 0 && claims.ExtendNamespace != vo.Namespace)
                return new TokenValidationResult.NamespaceMismatch("token extend_namespace '" + claims.ExtendNamespace
                    + "' differs from server namespace '" + vo.Namespace + "'");

            if (vo.Permission != null && vo.Permission.Resource.Length > 0)
            {
                var permFailure = await CheckPermission(ctx, claims, vo, ct);
                if (permFailure != null) return permFailure;
            }
            return new TokenValidationResult.Ok(claims);
        }

        private static bool AudienceContains(IReadOnlyList<string> aud, string want)
        {
            foreach (var a in aud) if (a == want) return true;
            return false;
        }

        private static string Describe(JwtValidationResult r)
        {
            switch (r)
            {
                case JwtValidationResult.MalformedJwt m: return "malformed token: " + m.Reason;
                case JwtValidationResult.AlgorithmMismatch a: return "unsupported algorithm " + a.Actual;
                case JwtValidationResult.SignatureMismatch _: return "signature mismatch";
                case JwtValidationResult.TokenExpired e: return "token expired at " + e.ExpiredAt.ToString("o");
                case JwtValidationResult.ClockSkewViolation c: return "iat in the future: " + c.IssuedAt.ToString("o");
                default: return "token rejected";
            }
        }

        // ---- revocation ----------------------------------------------------------------------------------------

        private sealed class RevocationState
        {
            public BloomFilter Filter;
            public Dictionary<string, long> Users;
        }

        /// <summary>Runs <paramref name="f"/> on the thread pool when <paramref name="t"/> completes: never on a captured context.</summary>
        private static Task<TOut> Then<TIn, TOut>(Task<TIn> t, Func<TIn, TOut> f) =>
            t.ContinueWith(prev => f(prev.GetAwaiter().GetResult()), CancellationToken.None,
                TaskContinuationOptions.None, TaskScheduler.Default);

        private Task<RevocationState> FetchRevocation(ProviderContext ctx, CancellationToken ct)
        {
            var p = providers.Revocation ?? throw new InvalidOperationException("no revocation list provider configured");
            var t = p.GetAsync(ctx, ct) ?? throw new InvalidOperationException("revocation list provider returned nothing");
            return Then(t, rl =>
            {
                if (rl == null) throw new InvalidOperationException("revocation list provider returned nothing");
                var filter = BloomFilter.Create(rl.Filter);
                var users = new Dictionary<string, long>();
                foreach (var u in rl.RevokedUsers)
                    users[u.Id] = users.TryGetValue(u.Id, out var prev) && prev > u.RevokedAt ? prev : u.RevokedAt;
                return new RevocationState { Filter = filter, Users = users };
            });
        }

        /// <summary>Null result = continue.</summary>
        private async Task<TokenValidationResult> CheckRevocation(ProviderContext ctx, string token, Claims claims, CancellationToken ct)
        {
            RevocationState st;
            try
            {
                st = await revocation.GetAsync(this, revocationTtl, "revocation list", c => FetchRevocation(ctx, c), ct);
            }
            catch (Exception ex) when (!IsCallerCancel(ex, ct))
            {
                if (failOpen)
                {
                    log.Warn("revocation list unavailable; failing open (token not checked for revocation)",
                        new LogField("error", ex.Message));
                    return null;
                }
                return new TokenValidationResult.Unavailable("revocation list: " + ex.Message, ex);
            }
            if (st.Filter.MightContain(token)) return new TokenValidationResult.TokenRevoked();
            if (claims.Subject.Length > 0 && st.Users.TryGetValue(claims.Subject, out var at) && at >= claims.IssuedAt)
                return new TokenValidationResult.UserRevoked();
            return null;
        }

        // ---- permissions ---------------------------------------------------------------------------------------

        /// <summary>Null result = permission granted.</summary>
        private async Task<TokenValidationResult> CheckPermission(ProviderContext ctx, Claims claims, ValidateOptions vo, CancellationToken ct)
        {
            var want = vo.Permission;
            if (claims.Namespace.Length == 0) return new TokenValidationResult.InsufficientPermissions("token namespace is empty");
            string wanted = PermissionMatcher.ReplaceResource(want.Resource, vo.Namespace, vo.UserId);
            long action = want.Action;
            // The userId option is the only source for {userId} in the requested resource; an unresolved placeholder
            // must never match (not even a grant holding the same text).
            if (wanted.Contains("{userId}"))
                return new TokenValidationResult.InsufficientPermissions(
                    "requested resource " + wanted + " still contains {userId}; no userId option given");

            NamespaceContext nc;
            try { nc = await FetchNamespaceContext(ctx, claims.Namespace, ct); }
            catch (Exception ex) when (!IsCallerCancel(ex, ct))
            {
                if (!failOpen)
                    return new TokenValidationResult.Unavailable("namespace context '" + claims.Namespace + "': " + ex.Message, ex);
                // As in Go v1 a failed context lookup fails the whole permission check; fail-open never grants.
                log.Warn("namespace context unavailable; permission denied (fail-open never grants)",
                    new LogField("namespace", claims.Namespace), new LogField("error", ex.Message));
                return new TokenValidationResult.InsufficientPermissions("namespace context '" + claims.Namespace + "': " + ex.Message);
            }
            var ctxs = new Dictionary<string, NamespaceContext>();
            if (nc != null) ctxs[claims.Namespace] = nc;
            if (PermissionMatcher.Matches(claims.Permissions, wanted, action, ctxs)) return null;
            return await CheckRoles(ctx, claims, wanted, action, ctxs, ct);
        }

        private sealed class RoleRef
        {
            public string LookupNamespace, RoleId, FillNamespace;
        }

        private sealed class LastError
        {
            public Exception Value;
        }

        private async Task<TokenValidationResult> CheckRoles(ProviderContext ctx, Claims claims, string wanted, long action,
            IReadOnlyDictionary<string, NamespaceContext> ctxs, CancellationToken ct)
        {
            var lastErr = new LastError();
            bool granted = false;

            // Entries need a subject (client-credentials tokens have none).
            if (claims.Subject.Length > 0 && claims.NamespaceRoles.Count > 0)
            {
                var refs = new List<RoleRef>();
                foreach (var nr in claims.NamespaceRoles)
                {
                    string ns = nr.Namespace.EndsWith("-", StringComparison.Ordinal) ? nr.Namespace.Substring(0, nr.Namespace.Length - 1) : nr.Namespace;
                    refs.Add(new RoleRef { LookupNamespace = ns, RoleId = nr.RoleId, FillNamespace = nr.Namespace });
                }
                var all = await Collect(ctx, refs, claims, lastErr, ct);
                granted = PermissionMatcher.Matches(all, wanted, action, ctxs);
            }
            if (!granted && claims.Roles.Count > 0)
            {
                var refs = new List<RoleRef>();
                foreach (var id in claims.Roles)
                    refs.Add(new RoleRef { LookupNamespace = claims.Namespace, RoleId = id, FillNamespace = claims.Namespace });
                var all = await Collect(ctx, refs, claims, lastErr, ct);
                granted = PermissionMatcher.Matches(all, wanted, action, ctxs);
            }
            if (granted) return null;
            if (lastErr.Value != null && !failOpen)
                return new TokenValidationResult.Unavailable("role permissions: " + lastErr.Value.Message, lastErr.Value);
            return new TokenValidationResult.InsufficientPermissions("permission " + wanted + " (action " + action + ") not granted");
        }

        private async Task<List<Permission>> Collect(ProviderContext ctx, List<RoleRef> refs, Claims claims, LastError lastErr, CancellationToken ct)
        {
            var acc = new List<Permission>();
            foreach (var r in refs)
            {
                try
                {
                    var perms = await FetchRole(ctx, r.LookupNamespace, r.RoleId, ct);
                    foreach (var p in perms)
                        acc.Add(new Permission(PermissionMatcher.ReplaceResource(p.Resource, r.FillNamespace, claims.Subject), p.Action));
                }
                catch (Exception ex) when (!IsCallerCancel(ex, ct))
                {
                    lastErr.Value = ex;
                    log.Warn("role permissions unavailable; role contributes no grant",
                        new LogField("role", r.RoleId), new LogField("error", ex.Message));
                }
            }
            return acc;
        }

        private Task<IReadOnlyList<Permission>> FetchRole(ProviderContext ctx, string ns, string roleId, CancellationToken ct)
        {
            bool global = ns == "*";
            string key = global ? "role:" + roleId : "override:" + ns + ":" + roleId;
            var cell = roles.GetOrAdd(key, _ => new Cell<IReadOnlyList<Permission>>());
            return cell.GetAsync(this, rolePermissionTtl, "role " + key, c =>
            {
                var p = providers.Roles ?? throw new InvalidOperationException("no role permission provider configured");
                var t = (global ? p.GetRoleAsync(ctx, roleId, c) : p.GetRoleOverrideAsync(ctx, ns, roleId, c))
                    ?? throw new InvalidOperationException("role provider returned nothing");
                return Then(t, l => (IReadOnlyList<Permission>)new List<Permission>(l ?? new Permission[0]).AsReadOnly());
            }, ct);
        }

        private Task<NamespaceContext> FetchNamespaceContext(ProviderContext ctx, string ns, CancellationToken ct)
        {
            var cell = nsContexts.GetOrAdd(ns, _ => new Cell<NamespaceContext>());
            return cell.GetAsync(this, namespaceContextTtl, "namespace context " + ns, c =>
            {
                var p = providers.NamespaceContexts ?? throw new InvalidOperationException("no namespace context provider configured");
                return p.GetAsync(ctx, ns, c) ?? throw new InvalidOperationException("namespace context provider returned nothing");
            }, ct);
        }

        /// <summary>Callers that joined a revocation fetch so far (test observability).</summary>
        internal int RevocationJoined => revocation.Joined;

        // ---- cache cell ----------------------------------------------------------------------------------------

        /// <summary>
        /// Caches one source with a TTL and runs at most one provider fetch at a time: concurrent callers share the
        /// in-flight fetch. Failures are never stored. The fetch is independent of every caller's cancellation and runs
        /// under the fetch timeout; the in-flight slot is always cleared when the fetch finishes or times out, even if
        /// the provider never completes. The flight completes its callers asynchronously, never inline on a timer thread.
        /// </summary>
        private sealed class Cell<T>
        {
            private readonly object gate = new object();
            private T val;
            private bool has;
            private DateTimeOffset fetchedAt;
            private Task<T> inflight;
            private int joined;

            public int Joined => Volatile.Read(ref joined);

            public async Task<T> GetAsync(TokenValidator v, TimeSpan ttl, string what, Func<CancellationToken, Task<T>> fetch, CancellationToken callerCt)
            {
                Task<T> fl;
                TaskCompletionSource<T> mine = null;
                lock (gate)
                {
                    if (has && v.Now() - fetchedAt < ttl) return val;
                    fl = inflight;
                    if (fl == null)
                    {
                        mine = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
                        fl = mine.Task;
                        inflight = fl;
                    }
                }
                Interlocked.Increment(ref joined);
                if (mine != null) Start(v, mine, fetch);

                try
                {
                    return await WaitFor(fl, callerCt);
                }
                catch (Exception ex) when (!(ex is OperationCanceledException && callerCt.IsCancellationRequested))
                {
                    T stale = default;
                    TimeSpan age = TimeSpan.Zero;
                    bool serve = false;
                    lock (gate)
                    {
                        if (has)
                        {
                            age = v.Now() - fetchedAt;
                            if (age < ttl + v.staleGrace)
                            {
                                serve = true;
                                stale = val;
                            }
                        }
                    }
                    if (!serve) throw;
                    v.log.Warn("refresh failed; serving stale cached value", new LogField("source", what),
                        new LogField("ageSeconds", (long)age.TotalSeconds), new LogField("error", ex.Message));
                    return stale;
                }
            }

            /// <summary>Waits for the shared flight; the caller's token cancels only this wait.</summary>
            private static async Task<T> WaitFor(Task<T> t, CancellationToken ct)
            {
                if (!ct.CanBeCanceled || t.IsCompleted) return await t;
                var cancelled = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                using (ct.Register(() => cancelled.TrySetResult(true)))
                {
                    var winner = await Task.WhenAny(t, cancelled.Task);
                    if (winner != t) throw new OperationCanceledException(ct);
                }
                return await t;
            }

            /// <summary>Resources of one flight; released when it settles.</summary>
            private sealed class Flight
            {
                private readonly object l = new object();
                private bool done;
                private Timer timer;
                public readonly CancellationTokenSource Cts = new CancellationTokenSource();

                public void Attach(Timer t)
                {
                    lock (l)
                    {
                        if (!done) { timer = t; return; }
                    }
                    t.Dispose();
                }

                /// <summary>Releases the timer; the token source too unless it was cancelled for a timeout (a provider may still use its token).</summary>
                public void Finish(bool disposeCts)
                {
                    Timer t;
                    lock (l) { done = true; t = timer; timer = null; }
                    if (t != null) { try { t.Dispose(); } catch (Exception) { } }
                    if (disposeCts) { try { Cts.Dispose(); } catch (Exception) { } }
                }
            }

            private void Start(TokenValidator v, TaskCompletionSource<T> tcs, Func<CancellationToken, Task<T>> fetch)
            {
                var flight = new Flight();
                // Arm the timeout first, with a thread-pool callback: it settles the flight even when the provider
                // blocks the calling thread or never returns.
                TimeSpan timeout = v.fetchTimeout;
                if (timeout != Timeout.InfiniteTimeSpan)
                {
                    try
                    {
                        flight.Attach(new Timer(_ =>
                        {
                            if (Settle(v, tcs, flight, default, new TimeoutException("provider fetch timed out after " + timeout), false))
                                ThreadPool.QueueUserWorkItem(__ => { try { flight.Cts.Cancel(); } catch (Exception) { } });
                        }, null, timeout, Timeout.InfiniteTimeSpan));
                    }
                    catch (Exception ex)
                    {
                        Settle(v, tcs, flight, default, ex, true);
                        return;
                    }
                }
                Task<T> p;
                try
                {
                    p = fetch(flight.Cts.Token) ?? throw new InvalidOperationException("provider returned nothing");
                }
                catch (Exception ex)
                {
                    Settle(v, tcs, flight, default, ex, true);
                    return;
                }
                // Never resumes on the caller's context: the continuation runs on the default scheduler.
                p.ContinueWith(t =>
                {
                    if (t.IsFaulted) Settle(v, tcs, flight, default, t.Exception.InnerException ?? t.Exception, true);
                    else if (t.IsCanceled) Settle(v, tcs, flight, default, new TaskCanceledException(t), true);
                    else Settle(v, tcs, flight, t.Result, null, true);
                }, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
            }

            /// <summary>Stores a success, clears the slot, then completes the shared flight. Only the first call counts.</summary>
            private bool Settle(TokenValidator v, TaskCompletionSource<T> tcs, Flight flight, T value, Exception err, bool disposeCts)
            {
                lock (gate)
                {
                    if (!ReferenceEquals(inflight, tcs.Task)) return false;
                    if (err == null)
                    {
                        val = value;
                        has = true;
                        fetchedAt = v.Now();
                    }
                    inflight = null;
                }
                flight.Finish(disposeCts);
                if (err == null) tcs.TrySetResult(value);
                else
                {
                    tcs.TrySetException(err);
                    var observed = tcs.Task.Exception; // nobody may await it (all callers cancelled): never leave it unobserved
                }
                return true;
            }
        }
    }
}
