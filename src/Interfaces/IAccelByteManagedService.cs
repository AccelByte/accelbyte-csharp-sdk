// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace AccelByte.SDK
{
    /// <summary>
    /// Marker interface for stateful SDK services — WebSocket-based services
    /// (Lobby, Chat, DSHub, Watchdog) and periodic services (GameTelemetry, QoS).
    /// The SDK does NOT auto-call ConnectAsync — the developer drives the lifecycle.
    /// Accessible via sdk.Get&lt;LobbyWsService&gt;() after registration, same as REST services.
    /// </summary>
    public interface IAccelByteManagedService : IAccelByteService
    {
        Task ConnectAsync(CancellationToken ct = default, Dictionary<string, string> extraHeaders = null);
        Task DisconnectAsync();
    }
}
