// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;

namespace AccelByte.SDK
{
    /// <summary>
    /// Background token refresh tuning (Settings-Spec group 7). Defaults match the spec:
    /// refresh at 80% of lifetime, up to 10 retries, 30 s doubling to 1 h.
    /// </summary>
    public sealed class TokenRefreshOptions
    {
        /// <summary>Refresh when elapsed/lifetime reaches this fraction (<c>token_refresh_threshold</c>).</summary>
        public double Threshold { get; set; } = 0.8;
        /// <summary><c>token_refresh_max_retries</c>.</summary>
        public int MaxRetries { get; set; } = 10;
        /// <summary><c>token_refresh_base_delay_ms</c>.</summary>
        public TimeSpan BaseDelay { get; set; } = TimeSpan.FromSeconds(30);
        /// <summary><c>token_refresh_max_delay_ms</c>.</summary>
        public TimeSpan MaxDelay { get; set; } = TimeSpan.FromSeconds(3600);

        public static TokenRefreshOptions From(SdkSettings s)
        {
            if (s == null) return new TokenRefreshOptions();
            return new TokenRefreshOptions
            {
                Threshold  = s.TokenRefreshThreshold,
                MaxRetries = s.TokenRefreshMaxRetries,
                BaseDelay  = TimeSpan.FromMilliseconds(s.TokenRefreshBaseDelayMs),
                MaxDelay   = TimeSpan.FromMilliseconds(s.TokenRefreshMaxDelayMs),
            };
        }
    }
}
