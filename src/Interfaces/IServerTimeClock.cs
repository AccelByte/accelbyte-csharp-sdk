// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Threading;
using System.Threading.Tasks;

namespace AccelByte.SDK
{
    /// <summary>
    /// Provides server-corrected UTC time for telemetry timestamps and TOTP generation.
    ///
    /// Now() is always safe — never throws. Falls back to DateTime.UtcNow if not yet synced.
    /// </summary>
    public interface IServerTimeClock
    {
        /// <summary>
        /// Returns server-corrected UTC time if synced; DateTime.UtcNow otherwise.
        /// Never throws.
        /// </summary>
        DateTime Now();

        /// <summary>
        /// Fetches server time from AGS and starts drift tracking.
        /// Idempotent — skips network call if synced within the last hour.
        /// Safe to call concurrently — only one network call will be made.
        /// Throws AccelByteServiceException on failure when explicitly awaited.
        /// </summary>
        Task<DateTime> SyncAsync(CancellationToken ct = default);

        /// <summary>True after at least one successful SyncAsync.</summary>
        bool IsSynced { get; }

        /// <summary>UTC time of the last successful sync. Null if never synced.</summary>
        DateTime? LastSyncedAt { get; }
    }
}
