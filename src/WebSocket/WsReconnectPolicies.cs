// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.
using System;

namespace AccelByte.SDK
{
    public static class WsReconnectPolicies
    {
        /// <summary>
        /// For Lobby and Chat. Stops on auth-related close codes (4001–4004).
        /// Max 10 attempts and 60 s in total, 1s→30s exponential backoff.
        /// Keepalive is handled by the transport (ClientWebSocket.Options.KeepAliveInterval),
        /// not by an application-level heartbeat.
        /// </summary>
        public static WsReconnectPolicy ClientDefault() => new WsReconnectPolicy(
            initialDelay:      TimeSpan.FromSeconds(1),
            maxDelay:          TimeSpan.FromSeconds(30),
            maxAttempts:       WsReconnectPolicy.DefaultMaxAttempts,
            stopOnCloseCodes:  new[] { 4001, 4002, 4003, 4004 },
            heartbeatInterval: TimeSpan.Zero,
            totalTimeout:      WsReconnectPolicy.DefaultTotalTimeout
        );

        /// <summary>ClientDefault with any explicitly configured ws_reconnect_* / ws_ping_interval_ms applied.</summary>
        public static WsReconnectPolicy ClientDefault(SdkSettings settings) => Overlay(ClientDefault(), settings);

        /// <summary>
        /// ServerDefault with any explicitly configured ws_reconnect_* / ws_ping_interval_ms applied.
        /// All WebSocket services share ws_reconnect_total_timeout_secs.
        /// </summary>
        public static WsReconnectPolicy ServerDefault(SdkSettings settings)
            => Overlay(ServerDefault(), settings);

        // The settings defaults equal the preset defaults (10 attempts, 60 s), so the settings value is applied as is.
        private static WsReconnectPolicy Overlay(WsReconnectPolicy p, SdkSettings s)
        {
            if (s == null) return p;

            return new WsReconnectPolicy(
                initialDelay:      s.IsExplicit("ws_reconnect_base_delay_ms") ? TimeSpan.FromMilliseconds(s.WsReconnectBaseDelayMs) : p.InitialDelay,
                maxDelay:          s.IsExplicit("ws_reconnect_max_delay_ms")  ? TimeSpan.FromMilliseconds(s.WsReconnectMaxDelayMs)  : p.MaxDelay,
                maxAttempts:       s.WsReconnectMaxAttempts,
                stopOnCloseCodes:  p.StopOnCloseCodes,
                heartbeatInterval: s.IsExplicit("ws_ping_interval_ms") ? TimeSpan.FromMilliseconds(s.WsPingIntervalMs) : p.HeartbeatInterval,
                jitterFactor:      p.JitterFactor,
                totalTimeout:      TimeSpan.FromSeconds(s.WsReconnectTotalTimeoutSecs),
                massiveOutageThreshold: s.IsExplicit("ws_massive_outage_threshold_secs") ? TimeSpan.FromSeconds(s.WsMassiveOutageThresholdSecs) : p.MassiveOutageThreshold);
        }

        /// <summary>
        /// For DSHub and Watchdog. Reconnects on all close codes, 10 attempts and 60 s in total,
        /// 1s→30s exponential backoff.
        /// Keepalive is handled by the transport (ClientWebSocket.Options.KeepAliveInterval).
        /// </summary>
        public static WsReconnectPolicy ServerDefault() => new WsReconnectPolicy(
            initialDelay:      TimeSpan.FromSeconds(1),
            maxDelay:          TimeSpan.FromSeconds(30),
            maxAttempts:       WsReconnectPolicy.DefaultMaxAttempts,
            stopOnCloseCodes:  Array.Empty<int>(),
            heartbeatInterval: TimeSpan.Zero,
            totalTimeout:      WsReconnectPolicy.DefaultTotalTimeout
        );
    }
}
