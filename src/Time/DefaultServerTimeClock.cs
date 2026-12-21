// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.
using System;
using System.Diagnostics;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace AccelByte.SDK
{
    /// <summary>
    /// Fetches AGS server time from GET /basic/v1/public/misc/time (no auth required).
    /// Tracks drift via Stopwatch. Re-syncs every hour automatically.
    ///
    /// Now() is always safe — falls back to DateTime.UtcNow with a warning if not synced.
    /// SyncAsync() rethrows on failure (explicit callers can handle it).
    /// Background syncs (login trigger, lazy Now() trigger) swallow errors and log a warning.
    /// </summary>
    public class DefaultServerTimeClock : IServerTimeClock
    {
        protected virtual TimeSpan Ttl => TimeSpan.FromHours(1);

        private readonly IHttpClient     http;
        private readonly IConfigProvider config;
        private readonly IDebugger       debugger;
        private readonly SemaphoreSlim   syncLock = new SemaphoreSlim(1, 1);

        private DateTime? serverTime;     // server-reported UTC time at sync moment
        private Stopwatch stopwatch       = new Stopwatch();
        private DateTime? lastSyncedAt;   // wall-clock UTC when sync completed
        private int syncInFlight; // 0 = idle, 1 = in-flight; accessed via Interlocked
        private int unsyncedWarned; // 0 = not warned this unsynced period, 1 = warned; accessed via Interlocked

        internal const string UnsyncedWarning =
            "Server time not synced — telemetry timestamps and TOTP will be inaccurate";

        public bool      IsSynced     => lastSyncedAt.HasValue;
        public DateTime? LastSyncedAt => lastSyncedAt;

        public DefaultServerTimeClock(IHttpClient http, IConfigProvider config, IDebugger debugger)
        {
            this.http     = http;
            this.config   = config;
            this.debugger = debugger;
        }

        /// <summary>
        /// Returns server-corrected UTC time if synced; DateTime.UtcNow otherwise.
        /// Triggers a background lazy sync if not yet synced.
        /// Never throws.
        /// </summary>
        public DateTime Now()
        {
            if (!IsSynced)
            {
                if (Interlocked.CompareExchange(ref unsyncedWarned, 1, 0) == 0)
                    debugger.Warn(UnsyncedWarning);
                TryTriggerLazySync();
                return DateTime.UtcNow;
            }

            // Re-sync in background if TTL expired — return current value immediately
            if (DateTime.UtcNow - lastSyncedAt >= Ttl)
                TryTriggerLazySync();

            return serverTime!.Value + stopwatch.Elapsed;
        }

        /// <summary>
        /// Fetches server time explicitly. Rethrows AccelByteServiceException on failure.
        /// Idempotent within the TTL window.
        /// </summary>
        public Task<DateTime> SyncAsync(CancellationToken ct = default)
            => SyncInternalAsync(rethrowOnFailure: true, ct: ct);

        /// <summary>
        /// Internal sync — called by both public SyncAsync (rethrowOnFailure=true)
        /// and fire-and-forget paths (rethrowOnFailure=false).
        /// </summary>
        internal async Task<DateTime> SyncInternalAsync(
            bool rethrowOnFailure = true,
            CancellationToken ct  = default)
        {
            await syncLock.WaitAsync(ct).ConfigureAwait(false);
            try
            {
                // Within TTL — skip network
                if (lastSyncedAt.HasValue && DateTime.UtcNow - lastSyncedAt < Ttl)
                {
                    debugger.Debug("[ServerTime] Within TTL — skipping sync");
                    return Now();
                }

                var resp = await new HttpRequestBuilder(http, null)
                    .WithServiceUrls(config)
                    .Get(config.BaseURL() + "/basic/v1/public/misc/time")
                    .Accepts("application/json")
                    .ExecuteAsync(ct)
                    .ConfigureAwait(false);

                if (resp.StatusCode >= 400)
                    throw new AccelByteServiceException(resp);

                var body = JsonConvert.DeserializeObject<TimeResponse>(
                    Encoding.UTF8.GetString(resp.Body));

                if (!DateTime.TryParse(body?.CurrentTime,
                        null,
                        System.Globalization.DateTimeStyles.RoundtripKind,
                        out var parsed))
                    throw new AccelByteServiceException(
                        $"ServerTimeClock: could not parse currentTime '{body?.CurrentTime}'");

                serverTime   = DateTime.SpecifyKind(parsed, DateTimeKind.Utc);
                lastSyncedAt = DateTime.UtcNow;
                stopwatch.Restart();
                Interlocked.Exchange(ref unsyncedWarned, 0); // next unsynced period may warn again
                debugger.Info($"[ServerTime] Synced — server UTC: {serverTime:O}");

                return Now();
            }
            catch (Exception ex) when (!(ex is OperationCanceledException))
            {
                debugger.Warn(
                    $"[ServerTime] Sync failed: {ex.Message}. Falling back to system clock " +
                    "(DateTime.UtcNow). Telemetry timestamps and TOTP may be inaccurate " +
                    "on devices with misconfigured system clocks.");

                if (rethrowOnFailure) throw;
                return DateTime.UtcNow;
            }
            finally
            {
                syncLock.Release();
            }
        }

        private void TryTriggerLazySync()
        {
            if (Interlocked.CompareExchange(ref syncInFlight, 1, 0) != 0) return;
            _ = Task.Run(async () =>
            {
                try   { await SyncInternalAsync(rethrowOnFailure: false).ConfigureAwait(false); }
                finally { Interlocked.Exchange(ref syncInFlight, 0); }
            });
        }

        private class TimeResponse
        {
            [JsonProperty("currentTime")]
            public string CurrentTime { get; set; }
        }
    }
}
