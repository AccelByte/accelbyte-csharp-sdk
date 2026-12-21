// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace AccelByte.SDK.Auth
{
    /// <summary>Fetches the permissions of a role. Failures fault the task (or throw). Must not block its calling thread.</summary>
    public interface IRolePermissionProvider
    {
        /// <summary>The global role (used for namespace "*").</summary>
        Task<IReadOnlyList<Permission>> GetRoleAsync(ProviderContext ctx, string roleId, CancellationToken ct);

        /// <summary>The role as configured in a namespace (a trailing "-" is already stripped).</summary>
        Task<IReadOnlyList<Permission>> GetRoleOverrideAsync(ProviderContext ctx, string ns, string roleId, CancellationToken ct);
    }
}
