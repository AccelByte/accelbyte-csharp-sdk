// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System.Threading;
using System.Threading.Tasks;

namespace AccelByte.SDK.Auth
{
    /// <summary>Fetches the context of a namespace. Failures fault the task (or throw). Must not block its calling thread.</summary>
    public interface INamespaceContextProvider
    {
        Task<NamespaceContext> GetAsync(ProviderContext ctx, string ns, CancellationToken ct);
    }
}
