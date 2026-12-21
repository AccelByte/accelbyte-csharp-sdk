// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Pass-through managed wrapper for DshubWsService (Porting Guide 6a). Handwritten layer.
// Boilerplate produced by tools/gen_managed_ws.py from services/dshub/DshubWsService.cs; re-run after regenerating services/.
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using AccelByte.SDK.WsUtil;

namespace AccelByte.SDK.Services.Dshub
{
    /// <summary>Caller-facing contract for the managed Dshub WebSocket service. Obtain via <c>sdk.GetDshub()</c>.</summary>
    public interface IWsDshubService : IAccelByteManagedService, IWsReconnectEvents
    {
        /// <summary>True while <see cref="State"/> is <c>Connected</c>.</summary>
        bool IsConnected { get; }
        /// <summary>Disconnected, Connecting (also while a reconnect is pending), Connected or Disconnecting.</summary>
        WSState State { get; }
        /// <summary>Session id reported by the underlying <see cref="DshubWsService"/>.</summary>
        string SessionId { get; }
        /// <summary>Event bus of the underlying service's <c>OnDisconnect</c>.</summary>
        EventBus<Unit> OnDisconnect { get; }
        /// <summary>Event bus for incoming <see cref="ConnectedNotif"/> messages.</summary>
        EventBus<Expected<ConnectedNotif>> OnConnectedNotif { get; }
        /// <summary>Event bus for incoming <see cref="DisconnectedNotif"/> messages.</summary>
        EventBus<Expected<DisconnectedNotif>> OnDisconnectedNotif { get; }
        /// <summary>Event bus for incoming <see cref="ServerClaimedNotif"/> messages.</summary>
        EventBus<Expected<ServerClaimedNotif>> OnServerClaimedNotif { get; }
        /// <summary>Event bus for incoming <see cref="BackfillProposalNotif"/> messages.</summary>
        EventBus<Expected<BackfillProposalNotif>> OnBackfillProposalNotif { get; }
        /// <summary>Event bus for incoming <see cref="SessionMemberChangedNotif"/> messages.</summary>
        EventBus<Expected<SessionMemberChangedNotif>> OnSessionMemberChangedNotif { get; }
        /// <summary>Event bus for incoming <see cref="SessionEndedNotif"/> messages.</summary>
        EventBus<Expected<SessionEndedNotif>> OnSessionEndedNotif { get; }
        /// <summary>Event bus for incoming <see cref="SessionServerSecretNotif"/> messages.</summary>
        EventBus<Expected<SessionServerSecretNotif>> OnSessionServerSecretNotif { get; }
        /// <summary>Event bus for incoming <see cref="BackfillTicketExpireNotif"/> messages.</summary>
        EventBus<Expected<BackfillTicketExpireNotif>> OnBackfillTicketExpireNotif { get; }
        /// <summary>Sets the server id on the underlying service.</summary>
        /// <param name="id">Server id.</param>
        /// <returns>This service, for chaining.</returns>
        IWsDshubService WithServerID(string id);
    }

    /// <summary>Pass-through to <see cref="DshubWsService"/> over a reconnecting connection.</summary>
    public sealed class ManagedDshubService : IWsDshubService, IDisposable, IAsyncDisposable
    {
        private int disposed;
        private readonly DshubWsService inner;
        private readonly WsResilientConnection conn;

        /// <summary>Creates the service with its own reconnecting connection. Usually obtained through <c>sdk.GetDshub()</c> instead.</summary>
        /// <param name="sdk">Owning instance (credentials, scheduler, debugger).</param>
        /// <param name="socket">Optional custom transport for this service; defaults to a new <see cref="DefaultWebSocketConnection"/>.</param>
        /// <param name="policy">Reconnect policy; defaults to <see cref="WsReconnectPolicies.ServerDefault(SdkSettings)"/>.</param>
        public ManagedDshubService(AccelByteInstance sdk, IWebSocketConnection? socket = null, WsReconnectPolicy? policy = null)
        {
            conn = ManagedWsSupport.CreateConnection(sdk, socket, policy ?? WsReconnectPolicies.ServerDefault(sdk.Settings));
            inner = new DshubWsService(sdk, conn);
        }

        /// <inheritdoc/>
        public bool IsConnected => conn.State == WSState.Connected;
        /// <inheritdoc/>
        public WSState State => conn.State;
        /// <inheritdoc/>
        public string SessionId => inner.SessionId;
        /// <inheritdoc/>
        public EventBus<WsReconnectAttempt> OnReconnectAttempt => conn.OnReconnectAttempt;
        /// <inheritdoc/>
        public EventBus<WsMassiveOutage> OnMassiveOutage => conn.OnMassiveOutage;
        /// <inheritdoc/>
        public EventBus<Unit> OnReconnected => conn.OnReconnected;
        /// <inheritdoc/>
        public EventBus<Unit> OnGaveUp => conn.OnGaveUp;

        /// <summary>Opens the WebSocket connection. The SDK never connects on its own.</summary>
        /// <param name="ct">Cancels the connect.</param>
        /// <param name="extraHeaders">Extra headers for the connection request, passed to the underlying service.</param>
        public Task ConnectAsync(CancellationToken ct = default, Dictionary<string, string>? extraHeaders = null)
            => inner.ConnectAsync(ct, extraHeaders);
        /// <summary>Stops background work and closes the connection. Idempotent.</summary>
        public void Dispose() => ManagedWsSupport.DisposeBlocking(ref disposed, DisconnectAsync);

        /// <summary>Stops background work and closes the connection. Idempotent.</summary>
        public System.Threading.Tasks.ValueTask DisposeAsync() => ManagedWsSupport.DisposeAsyncCore(ref disposed, DisconnectAsync);

        /// <summary>Closes the WebSocket connection through the underlying service.</summary>
        public Task DisconnectAsync() => inner.DisconnectAsync();

        /// <inheritdoc/>
        public EventBus<Unit> OnDisconnect => inner.OnDisconnect;
        /// <inheritdoc/>
        public EventBus<Expected<ConnectedNotif>> OnConnectedNotif => inner.OnConnectedNotif;
        /// <inheritdoc/>
        public EventBus<Expected<DisconnectedNotif>> OnDisconnectedNotif => inner.OnDisconnectedNotif;
        /// <inheritdoc/>
        public EventBus<Expected<ServerClaimedNotif>> OnServerClaimedNotif => inner.OnServerClaimedNotif;
        /// <inheritdoc/>
        public EventBus<Expected<BackfillProposalNotif>> OnBackfillProposalNotif => inner.OnBackfillProposalNotif;
        /// <inheritdoc/>
        public EventBus<Expected<SessionMemberChangedNotif>> OnSessionMemberChangedNotif => inner.OnSessionMemberChangedNotif;
        /// <inheritdoc/>
        public EventBus<Expected<SessionEndedNotif>> OnSessionEndedNotif => inner.OnSessionEndedNotif;
        /// <inheritdoc/>
        public EventBus<Expected<SessionServerSecretNotif>> OnSessionServerSecretNotif => inner.OnSessionServerSecretNotif;
        /// <inheritdoc/>
        public EventBus<Expected<BackfillTicketExpireNotif>> OnBackfillTicketExpireNotif => inner.OnBackfillTicketExpireNotif;

        /// <inheritdoc/>
        public IWsDshubService WithServerID(string id)
        { inner.WithServerID(id); return this; }
    }
}

namespace AccelByte.SDK
{
    /// <summary>Extension method that exposes the managed Dshub WebSocket service on <see cref="AccelByteInstance"/>.</summary>
    public static class DshubExtensions
    {
        /// <summary>
        /// Managed Dshub WebSocket service, created and cached on the first call (idempotent).
        /// <paramref name="socket"/> and <paramref name="policy"/> are honoured on the first call only.
        /// The SDK never connects automatically: call <c>ConnectAsync()</c>.
        /// </summary>
        /// <param name="sdk">The SDK instance that owns the service.</param>
        /// <param name="socket">Optional custom transport; used on the first call only.</param>
        /// <param name="policy">Optional reconnect policy; used on the first call only.</param>
        /// <returns>The cached Dshub service of this instance.</returns>
        public static AccelByte.SDK.Services.Dshub.IWsDshubService GetDshub(this AccelByteInstance sdk, IWebSocketConnection? socket = null, WsReconnectPolicy? policy = null)
        {
            sdk.RegisterService<AccelByte.SDK.Services.Dshub.IWsDshubService>(
                s => new AccelByte.SDK.Services.Dshub.ManagedDshubService(sdk, socket, policy));
            return sdk.Get<AccelByte.SDK.Services.Dshub.IWsDshubService>();
        }
    }
}
