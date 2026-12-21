// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace AccelByte.SDK
{
    public class DefaultCredentialManager : ICredentialManager, IDisposable
    {
        private volatile TokenData token;
        private RefreshFunc refreshFn;
        private readonly ConcurrentDictionary<string, TokenUpdateListener> listeners = new ConcurrentDictionary<string, TokenUpdateListener>();
        private volatile bool disposed;
        private readonly SemaphoreSlim refreshLock = new SemaphoreSlim(1, 1);
        private volatile CancellationTokenSource bgCts;
        private Task bgTask;
        private readonly ITokenStorage storage;
        private readonly IDeviceIdProvider deviceIdProvider;
        private readonly string storageKey;
        private readonly IDebugger debugger;
        private readonly TokenRefreshOptions refreshOptions;

        public DefaultCredentialManager()
            : this(new InMemoryTokenStorage(), null, "LastLoginUser", null) { }

        public DefaultCredentialManager(ITokenStorage storage, IDeviceIdProvider deviceIdProvider, string storageKey = "LastLoginUser", IDebugger debugger = null, TokenRefreshOptions refreshOptions = null)
        {
            this.refreshOptions = refreshOptions ?? new TokenRefreshOptions();
            this.storage = storage ?? new InMemoryTokenStorage();
            this.deviceIdProvider = deviceIdProvider;
            this.storageKey = storageKey ?? "LastLoginUser";
            this.debugger = debugger ?? new NoOpDebugger();
        }

        public async Task<string> GetValidTokenAsync(CancellationToken ct)
        {
            var tok = token;
            if (tok == null)
                throw new InvalidOperationException("No token stored. Call StoreToken() after login.");

            if (IsExpired(tok))
            {
                await refreshLock.WaitAsync(ct).ConfigureAwait(false);
                try
                {
                    // Re-check after acquiring lock — another caller may have refreshed
                    tok = token;
                    if (IsExpired(tok))
                        await RefreshNowAsync(ct).ConfigureAwait(false);
                }
                finally
                {
                    refreshLock.Release();
                }
            }

            var finalToken = token;
            if (finalToken == null)
                throw new InvalidOperationException("Token unavailable after refresh.");

            // If token is still expired after refresh attempt (e.g. no refresh function set),
            // throw rather than returning a stale token.
            var expiresAt = finalToken.IssuedAt.AddSeconds(finalToken.ExpiresIn);
            if (DateTime.UtcNow >= expiresAt)
                throw new InvalidOperationException("Token is expired and could not be refreshed.");

            return finalToken.AccessToken;
        }

        public async Task<string> BearerAuthRejectedAsync(CancellationToken ct)
        {
            // Capture the current token identity before entering the lock.
            // If another caller already refreshed while we were waiting, we skip
            // the redundant refresh — only one actual refresh fires per 401 event.
            var tokenBefore = token;

            await refreshLock.WaitAsync(ct).ConfigureAwait(false);
            try
            {
                // Re-check: if token changed since we captured tokenBefore,
                // another caller already refreshed — reuse their result.
                if (ReferenceEquals(token, tokenBefore) && refreshFn != null)
                {
                    debugger.Debug("[Auth] Bearer auth rejected (401) — forcing token refresh");
                    var epoch = Volatile.Read(ref tokenEpoch);
                    var newToken = await refreshFn(token?.RefreshToken, ct).ConfigureAwait(false);
                    // Same path as every other store (Save to storage, listeners, background restart);
                    // dropped when a logout or a new login ran meanwhile.
                    if (newToken != null) StoreRefreshed(newToken, epoch);
                }
            }
            finally
            {
                refreshLock.Release();
            }

            return token?.AccessToken
                ?? throw new InvalidOperationException("Token unavailable after bearer-auth rejection refresh.");
        }

        public TokenData GetCurrentToken() => token;

        // Bumped by an explicit StoreToken and by ClearToken: a refresh that started before is stale.
        private int tokenEpoch;
        private readonly object stateLock = new object();

        private void StoreRefreshed(TokenData tokenData, int epoch)
        {
            lock (stateLock)
            {
                if (Volatile.Read(ref tokenEpoch) != epoch)
                {
                    debugger.Debug("[Auth] Refresh result discarded — token changed or cleared while refreshing");
                    return;
                }
                StoreTokenCore(tokenData);
            }
        }

        public void StoreToken(TokenData tokenData)
        {
            lock (stateLock)
            {
                Interlocked.Increment(ref tokenEpoch);
                StoreTokenCore(tokenData);
            }
        }

        private void StoreTokenCore(TokenData tokenData)
        {
            token = tokenData;
            NotifyListeners(tokenData);
            CancelBackground();
            StartBackground(tokenData);

            // Persist refresh token, XOR-obfuscated with the device ID (not encryption), if storage is configured
            if (deviceIdProvider != null && !(storage is NoOpTokenStorage) && !string.IsNullOrEmpty(tokenData.RefreshToken))
            {
                // A provider that has no device id cannot key the cipher: nothing is stored, the login still succeeds.
                var deviceId = deviceIdProvider.GetDeviceId();
                if (!string.IsNullOrEmpty(deviceId))
                {
                    var encoder = new XorTokenEncoder(deviceId);
                    storage.Save(storageKey, new StoredTokenData
                    {
                        EncodedRefreshToken = encoder.Encode(tokenData.RefreshToken),
                        ExpiresAt           = DateTime.UtcNow.AddSeconds(tokenData.RefreshExpiresIn > 0
                                                  ? tokenData.RefreshExpiresIn
                                                  : tokenData.ExpiresIn)
                    });
                }
            }

            debugger.Info("[Auth] Token stored — user authenticated",
                LogField.F("expiresIn", tokenData.ExpiresIn));
        }

        public void ClearToken()
        {
            lock (stateLock)
            {
                Interlocked.Increment(ref tokenEpoch);
                CancelBackground();
                token = null;
                storage.Delete(storageKey);
                NotifyListeners(null);
            }
            debugger.Info("[Auth] Token cleared — user logged out");
        }

        public Task<string> LoadStoredRefreshTokenAsync()
        {
            if (deviceIdProvider == null || storage is NoOpTokenStorage) return Task.FromResult<string>(null);

            var stored = storage.Load(storageKey);
            if (stored == null) return Task.FromResult<string>(null);
            if (DateTime.UtcNow >= stored.ExpiresAt) return Task.FromResult<string>(null);

            try
            {
                var encoder = new XorTokenEncoder(deviceIdProvider.GetDeviceId());
                var plain   = encoder.Decode(stored.EncodedRefreshToken);
                return Task.FromResult(plain);
            }
            catch
            {
                return Task.FromResult<string>(null);
            }
        }

        public async Task<Dictionary<string, string>> GetAuthHeadersAsync(CancellationToken ct = default)
        {
            string tok = await GetValidTokenAsync(ct).ConfigureAwait(false);
            return new Dictionary<string, string>
            {
                ["Authorization"] = "Bearer " + tok
            };
        }

        public void SetRefreshFn(RefreshFunc fn) { refreshFn = fn; }

        public void AddTokenListener(string id, TokenUpdateListener fn) => listeners[id] = fn;
        public void RemoveTokenListener(string id) => listeners.TryRemove(id, out _);

        private bool IsExpired(TokenData tok)
        {
            if (tok == null) return true;
            var expiresAt = tok.IssuedAt.AddSeconds(tok.ExpiresIn);
            return DateTime.UtcNow >= expiresAt;
        }

        private async Task RefreshNowAsync(CancellationToken ct)
        {
            if (refreshFn == null) return;
            var epoch = Volatile.Read(ref tokenEpoch);
            var newToken = await refreshFn(token?.RefreshToken, ct).ConfigureAwait(false);
            if (newToken != null) StoreRefreshed(newToken, epoch);
        }

        private void StartBackground(TokenData tokenData)
        {
            if (refreshFn == null || disposed) return;
            var cts = new CancellationTokenSource();
            bgCts = cts;
            bgTask = RunBackgroundRefreshAsync(tokenData, cts.Token);
        }

        private async Task RunBackgroundRefreshAsync(TokenData tokenData, CancellationToken ct)
        {
            // Wait token_refresh_threshold (default 80%) of the token lifetime before refreshing
            var waitSecs = tokenData.ExpiresIn * refreshOptions.Threshold;
            var elapsed = (DateTime.UtcNow - tokenData.IssuedAt).TotalSeconds;
            var remaining = Math.Max(waitSecs - elapsed, 0);

            debugger.Debug($"[Auth] Background refresh scheduled in {remaining:F0}s");

            try { await Task.Delay(TimeSpan.FromSeconds(remaining), ct).ConfigureAwait(false); }
            catch (OperationCanceledException) { return; }

            // Backoff loop: base (30s) doubling to the cap (1h), at most MaxRetries attempts
            var backoffSecs = refreshOptions.BaseDelay.TotalSeconds;
            for (int attempt = 0; attempt < refreshOptions.MaxRetries; attempt++)
            {
                if (ct.IsCancellationRequested) return;
                try
                {
                    await refreshLock.WaitAsync(ct).ConfigureAwait(false);
                    try { await RefreshNowAsync(ct).ConfigureAwait(false); }
                    finally { refreshLock.Release(); }
                    return; // success — StoreToken restarted the background loop
                }
                catch (OperationCanceledException) { return; }
                catch
                {
                    debugger.Warn($"[Auth] Background refresh attempt {attempt + 1}/{refreshOptions.MaxRetries} failed — backing off {backoffSecs:F0}s");
                    try { await Task.Delay(TimeSpan.FromSeconds(backoffSecs), ct).ConfigureAwait(false); }
                    catch (OperationCanceledException) { return; }
                    backoffSecs = Math.Min(backoffSecs * 2, refreshOptions.MaxDelay.TotalSeconds);
                }
            }
            debugger.Warn($"[Auth] Background refresh gave up after {refreshOptions.MaxRetries} attempts — token may expire");
        }

        private void CancelBackground()
        {
            bgCts?.Cancel();
            bgCts?.Dispose();
            bgCts = null;
        }

        private void NotifyListeners(TokenData tokenData)
        {
            // Snapshot (listeners may add/remove during notify); a throwing listener must not stop the others or the refresh chain.
            foreach (var kv in listeners.ToArray())
            {
                try { kv.Value?.Invoke(tokenData); }
                catch (Exception ex)
                {
                    try { debugger.Warn("[Auth] Token listener " + kv.Key + " threw " + ex.GetType().Name + ": " + LogRedactor.RedactText(ex.Message)); }
                    catch { }
                }
            }
        }

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            CancelBackground();
            refreshLock.Dispose();
        }
    }
}
