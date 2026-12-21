// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace AccelByte.SDK.Auth
{
    /// <summary>A user whose tokens issued at or before <see cref="RevokedAt"/> are revoked.</summary>
    public sealed class RevokedUser
    {
        public string Id { get; }
        /// <summary>Epoch seconds.</summary>
        public long RevokedAt { get; }

        public RevokedUser(string id, long revokedAt)
        {
            Id = id ?? "";
            RevokedAt = revokedAt;
        }
    }

    /// <summary>The revoked-token filter plus the revoked users, as a provider returns them.</summary>
    public sealed class RevocationList
    {
        public BloomParams Filter { get; }
        public IReadOnlyList<RevokedUser> RevokedUsers { get; }

        public RevocationList(BloomParams filter, IEnumerable<RevokedUser> revokedUsers)
        {
            Filter = filter;
            RevokedUsers = new List<RevokedUser>(revokedUsers ?? new RevokedUser[0]).AsReadOnly();
        }
    }

    /// <summary>Fetches the revocation list. Failures fault the task (or throw). Must not block its calling thread.</summary>
    public interface IRevocationListProvider
    {
        /// <param name="ctx">Call context (additional headers).</param>
        /// <param name="ct">Cancelled when the fetch times out; not tied to any one caller.</param>
        Task<RevocationList> GetAsync(ProviderContext ctx, CancellationToken ct);
    }
}
