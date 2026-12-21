// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.
using System;

namespace AccelByte.SDK
{
    public class WsReconnectPolicy
    {
        /// <summary>Default ±fraction applied to each backoff delay (Settings-Spec jitter convention).</summary>
        public const double DefaultJitterFactor = 0.25;

        /// <summary>Default time disconnected before OnMassiveOutage fires (ws_massive_outage_threshold_secs).</summary>
        public static readonly TimeSpan DefaultMassiveOutageThreshold = TimeSpan.FromSeconds(30);

        /// <summary>Default for both the attempt cap (ws_reconnect_max_attempts) and the total reconnect time (ws_reconnect_total_timeout_secs).</summary>
        public const int DefaultMaxAttempts = 10;
        /// <summary>Default total reconnect time (ws_reconnect_total_timeout_secs; shared by all WebSocket services).</summary>
        public static readonly TimeSpan DefaultTotalTimeout = TimeSpan.FromSeconds(60);

        private static readonly Random SharedRandom = new Random();

        public TimeSpan InitialDelay      { get; }
        public TimeSpan MaxDelay          { get; }
        /// <summary>Reconnect attempts before giving up. Always at least 1.</summary>
        public int      MaxAttempts       { get; }
        public int[]    StopOnCloseCodes  { get; }
        public TimeSpan HeartbeatInterval { get; }

        /// <summary>±fraction of random jitter on each reconnect delay. 0 disables jitter.</summary>
        public double   JitterFactor      { get; }

        /// <summary>Give up reconnecting after being disconnected this long. Always positive.</summary>
        public TimeSpan TotalTimeout      { get; }

        /// <summary>Disconnected this long raises OnMassiveOutage once. <see cref="TimeSpan.Zero"/> = disabled.</summary>
        public TimeSpan MassiveOutageThreshold { get; }

        /// <exception cref="ArgumentOutOfRangeException"><paramref name="maxAttempts"/> below 1, or <paramref name="totalTimeout"/> not positive.</exception>
        public WsReconnectPolicy(
            TimeSpan initialDelay,
            TimeSpan maxDelay,
            int      maxAttempts,
            int[]    stopOnCloseCodes,
            TimeSpan heartbeatInterval,
            double?   jitterFactor           = null,
            TimeSpan? totalTimeout           = null,
            TimeSpan? massiveOutageThreshold = null)
        {
            var total = totalTimeout ?? DefaultTotalTimeout;
            if (maxAttempts < 1)
                throw new ArgumentOutOfRangeException(nameof(maxAttempts), maxAttempts, "must be at least 1");
            if (total <= TimeSpan.Zero)
                throw new ArgumentOutOfRangeException(nameof(totalTimeout), total, "must be positive");

            InitialDelay      = initialDelay;
            MaxDelay          = maxDelay;
            MaxAttempts       = maxAttempts;
            StopOnCloseCodes  = stopOnCloseCodes ?? Array.Empty<int>();
            HeartbeatInterval = heartbeatInterval;
            JitterFactor      = Math.Max(0, jitterFactor ?? DefaultJitterFactor);
            TotalTimeout      = total;
            MassiveOutageThreshold = massiveOutageThreshold ?? DefaultMassiveOutageThreshold;
        }

        public bool ShouldStop(int closeCode)
        {
            foreach (var code in StopOnCloseCodes)
                if (code == closeCode) return true;
            return false;
        }

        /// <summary>Deterministic exponential delay (no jitter), capped at <see cref="MaxDelay"/>.</summary>
        public TimeSpan BackoffDelay(int attempt)
        {
            double seconds = InitialDelay.TotalSeconds * Math.Pow(2, attempt);
            return TimeSpan.FromSeconds(Math.Min(seconds, MaxDelay.TotalSeconds));
        }

        /// <summary>
        /// <see cref="BackoffDelay"/> with ±<see cref="JitterFactor"/> random jitter, never above <see cref="MaxDelay"/>.
        /// <paramref name="nextDouble"/> returns a value in [0,1); defaults to a shared <see cref="Random"/>.
        /// </summary>
        public TimeSpan JitteredBackoffDelay(int attempt, Func<double> nextDouble = null)
        {
            var delay = BackoffDelay(attempt);
            if (JitterFactor <= 0) return delay;
            double r;
            if (nextDouble != null) r = nextDouble();
            else lock (SharedRandom) r = SharedRandom.NextDouble();
            double factor = 1.0 + JitterFactor * (2.0 * r - 1.0);
            double seconds = Math.Min(delay.TotalSeconds * factor, MaxDelay.TotalSeconds);
            return TimeSpan.FromSeconds(Math.Max(0, seconds));
        }
    }

    /// <summary>Raised before each scheduled reconnect (Core-Requirements 3, OnReconnectAttempt).</summary>
    public class WsReconnectAttempt
    {
        /// <summary>1-based number of the reconnect attempt about to be made.</summary>
        public int      Attempt   { get; set; }
        /// <summary>Delay until that attempt runs.</summary>
        public TimeSpan NextDelay { get; set; }
    }

    /// <summary>Raised once per outage when the connection stayed down past the massive-outage threshold.</summary>
    public class WsMassiveOutage
    {
        /// <summary>Time disconnected when the event fired.</summary>
        public TimeSpan Disconnected { get; set; }
        /// <summary>Reconnect attempts made so far in this outage.</summary>
        public int      Attempts     { get; set; }
    }

    /// <summary>Reconnect observability exposed by resilient connections and managed WS services.</summary>
    public interface IWsReconnectEvents
    {
        EventBus<WsReconnectAttempt> OnReconnectAttempt { get; }
        EventBus<WsMassiveOutage>    OnMassiveOutage    { get; }
        /// <summary>Raised each time an automatic reconnect succeeded (not after the first connect).</summary>
        EventBus<Unit>               OnReconnected      { get; }
        /// <summary>Raised once per outage when the policy stops retrying. No automatic reconnect follows.</summary>
        EventBus<Unit>               OnGaveUp           { get; }
    }
}
