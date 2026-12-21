// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.

namespace AccelByte.SDK.Services.Watchdog
{
    /// <summary>WS message type constants — wire strings used for dispatch.</summary>
    internal static class WatchdogMsgTypes
    {
        // ── Requests (client → server) ───────────────────────────────────────
        public const string ReadyRequest = "ready";
        public const string HeartbeatRequest = "heartbeat";
        public const string ClaimRequest = "claim";
        public const string ResetSessionTimeoutRequest = "reset_session_timeout";

        // ── Responses (server → client, correlated by id) ────────────────────

        // ── Notifications (server → client, unsolicited) ─────────────────────
        public const string DrainNotif = "drain";
    }
}