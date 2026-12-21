// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System.Threading;
using System.Threading.Tasks;

namespace AccelByte.SDK
{
    /// <summary>
    /// Provides a short-lived token injected into a WebSocket connection header at connect time.
    /// Used for Lobby and Chat WS connections that require an extra "Entitlement" header.
    /// Implementations are expected to cache the token and refresh it near expiry.
    /// </summary>
    public interface ITokenGenerator
    {
        /// <summary>Returns a valid token, fetching/refreshing if necessary.</summary>
        Task<string> GetTokenAsync(CancellationToken ct = default);

        /// <summary>True if the currently-cached token is still valid (not expired).</summary>
        bool IsValid();

        /// <summary>
        /// Invalidates the cached token so the next <see cref="GetTokenAsync"/> fetches a fresh one.
        /// </summary>
        void Invalidate();
    }
}
