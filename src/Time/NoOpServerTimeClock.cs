// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.
using System;
using System.Threading;
using System.Threading.Tasks;

namespace AccelByte.SDK
{
    /// <summary>
    /// Always returns DateTime.UtcNow. Use via WithServerTimeClock(new NoOpServerTimeClock())
    /// to explicitly opt out of server time synchronization.
    /// </summary>
    public class NoOpServerTimeClock : IServerTimeClock
    {
        public DateTime Now() => DateTime.UtcNow;
        public Task<DateTime> SyncAsync(CancellationToken ct = default)
            => Task.FromResult(DateTime.UtcNow);
        public bool IsSynced => false;
        public DateTime? LastSyncedAt => null;
    }
}
