// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using AccelByte.SDK.Auth.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AccelByte.SDK.Auth
{
    public class JwksCache
    {
        // /iam/v3/oauth/jwks is stable for all token versions (v3 + v4).
        // Confirmed by BE AI 2026-06-09: no v4 endpoint exists or is planned.
        private const string JwksPath = "/iam/v3/oauth/jwks";

        private readonly IHttpClient http;
        private readonly IConfigProvider config;
        private readonly IDebugger debugger;
        private readonly SemaphoreSlim syncLock = new SemaphoreSlim(1, 1);

        // kid → RsaPublicKey
        // volatile: ensures the fast-path read outside the lock sees the latest write
        // from any thread. Required for correct double-checked locking on all CPU architectures.
        private volatile Dictionary<string, RsaPublicKey> cache;

        // The kid is read from an untrusted token before its signature is verified, so it is
        // attacker-controlled: bound what a forged kid can cost.
        private const int MaxKidLength = 256;
        private const int MaxLoggedKidLength = 64;
        private static readonly TimeSpan DefaultMissInterval = TimeSpan.FromSeconds(30);

        // At most one kid-miss-triggered refetch per interval (guarded by syncLock).
        private DateTime? lastMissFetchUtc;
        internal TimeSpan MissInterval = DefaultMissInterval;   // tests shrink or grow it
        internal Func<DateTime> UtcNow = () => DateTime.UtcNow; // tests replace it

        public JwksCache(IHttpClient http, IConfigProvider config, IDebugger debugger = null)
        {
            this.http     = http     ?? throw new ArgumentNullException(nameof(http));
            this.config   = config   ?? throw new ArgumentNullException(nameof(config));
            this.debugger = debugger ?? new NoOpDebugger();
        }

        /// <summary>
        /// Returns the key matching <paramref name="kid"/>.
        /// On cache miss: fetches JWKS once more (key may have rotated), at most one such refetch
        /// per 30 s interval, and retries the lookup. Further misses inside the interval are
        /// rejected without a fetch. A kid longer than 256 characters is rejected without a fetch.
        /// If the kid is still unknown: throws AccelByteServiceException.
        /// Thread-safe — concurrent callers share one HTTP fetch.
        /// </summary>
        public async Task<RsaPublicKey> GetKeyAsync(string kid, CancellationToken ct = default)
        {
            if (kid != null && kid.Length > MaxKidLength)
                throw NotFound(kid);

            // Fast path — cache populated and kid present
            if (cache != null && cache.TryGetValue(kid, out var cached))
            {
                debugger.Debug($"[JWKS] Cache hit for kid={SafeKid(kid)}");
                return cached;
            }

            // No ConfigureAwait(false) here — IHttpClient (UnityHttpClient) requires
            // StartCoroutine which must run on Unity's main thread / sync context.
            await syncLock.WaitAsync(ct);
            try
            {
                // Re-check after acquiring lock (another caller may have fetched)
                if (cache != null && cache.TryGetValue(kid, out var hit))
                    return hit;

                if (cache == null)
                {
                    await FetchAndPopulateAsync(ct);
                    if (cache.TryGetValue(kid, out var fetched))
                        return fetched;
                }

                // Kid miss: the key may have rotated. One refetch per interval, one fetch per miss.
                var now = UtcNow();
                if (lastMissFetchUtc.HasValue && now - lastMissFetchUtc.Value < MissInterval)
                    throw NotFound(kid);
                lastMissFetchUtc = now;
                debugger.Debug($"[JWKS] kid={SafeKid(kid)} not in the cached set, refetching (key may have rotated)");
                await FetchAndPopulateAsync(ct);

                if (cache.TryGetValue(kid, out var retried))
                    return retried;
            }
            finally
            {
                syncLock.Release();
            }

            throw NotFound(kid);
        }

        private AccelByteServiceException NotFound(string kid)
        {
            debugger.Debug($"[JWKS] kid={SafeKid(kid)} not found — token invalid or key rotation race");
            return new AccelByteServiceException(
                $"No matching kid '{SafeKid(kid)}' in JWKS — key may have rotated or token is invalid.", ErrorKind.AuthError, null, ErrorSource.Auth);
        }

        /// <summary>The kid for logs and messages: no control characters, at most 64 characters.</summary>
        internal static string SafeKid(string kid)
        {
            if (kid == null) return "";
            var sb = new StringBuilder(Math.Min(kid.Length, MaxLoggedKidLength) + 3);
            foreach (var c in kid)
            {
                if (sb.Length >= MaxLoggedKidLength) { sb.Append("..."); break; }
                sb.Append(char.IsControl(c) || char.IsSurrogate(c) ? '?' : c);
            }
            return sb.ToString();
        }

        /// <summary>Force-clears the cache. Next call re-fetches. Used in tests only.</summary>
        public void Clear()
        {
            syncLock.Wait();
            try { cache = null; lastMissFetchUtc = null; }
            finally { syncLock.Release(); }
        }

        private async Task FetchAndPopulateAsync(CancellationToken ct)
        {
            var url = config.ResolveServiceUrl(config.BaseURL().TrimEnd('/') + JwksPath);
            var req = new HttpRequest { Method = "GET", URL = url };

            HttpResponse resp;
            try { resp = await http.SendAsync(req, ct); }
            catch (Exception ex)
            {
                throw new AccelByteServiceException(
                    $"Failed to fetch JWKS from {JwksPath}: {ex.Message}", ErrorKind.NetworkUnreachable, ex, ErrorSource.Auth);
            }

            if (resp.StatusCode != 200)
                throw new AccelByteServiceException(
                    $"JWKS fetch returned HTTP {resp.StatusCode}");

            JwkSet jwkSet;
            try
            {
                var json = Encoding.UTF8.GetString(resp.Body);
                jwkSet = JsonConvert.DeserializeObject<JwkSet>(json);
            }
            catch (Exception ex)
            {
                throw new AccelByteServiceException(
                    $"Failed to parse JWKS response: {ex.Message}", ErrorKind.ParseError, ex, ErrorSource.Auth);
            }

            if (jwkSet?.Keys == null || jwkSet.Keys.Count == 0)
                throw new AccelByteServiceException("JWKS response contains no keys.");

            // Build kid → RsaPublicKey map. Filter: kty=RSA, use=sig, kid present.
            var map = new Dictionary<string, RsaPublicKey>();
            foreach (var k in jwkSet.Keys)
            {
                if (k.Kty != "RSA" || k.Use != "sig" || string.IsNullOrEmpty(k.Kid)) continue;
                map[k.Kid] = RsaPublicKey.FromJwkKey(k);
            }

            if (map.Count == 0)
                throw new AccelByteServiceException(
                    "JWKS response contains no keys with kty=RSA, use=sig, and a kid.");

            cache = map;
            debugger.Debug($"[JWKS] Fetched {map.Count} key(s) from {JwksPath}");
        }
    }
}
