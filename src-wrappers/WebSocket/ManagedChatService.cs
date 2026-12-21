// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Pass-through managed wrapper for ChatWsService (Porting Guide 6a). Handwritten layer.
// Boilerplate produced by tools/gen_managed_ws.py from services/chat/ChatWsService.cs; re-run after regenerating services/.
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using AccelByte.SDK.WsUtil;

namespace AccelByte.SDK.Services.Chat
{
    /// <summary>Caller-facing contract for the managed Chat WebSocket service. Obtain via <c>sdk.GetChat()</c>.</summary>
    public interface IWsChatService : IAccelByteManagedService, IWsReconnectEvents
    {
        /// <summary>True while <see cref="State"/> is <c>Connected</c>.</summary>
        bool IsConnected { get; }
        /// <summary>Disconnected, Connecting (also while a reconnect is pending), Connected or Disconnecting.</summary>
        WSState State { get; }
        /// <summary>Session id reported by the underlying <see cref="ChatWsService"/>.</summary>
        string SessionId { get; }
        /// <summary>Event bus of the underlying service's <c>OnDisconnect</c>.</summary>
        EventBus<Unit> OnDisconnect { get; }
        /// <summary>Event bus for incoming <see cref="ConnectedNotif"/> messages.</summary>
        EventBus<Expected<ConnectedNotif>> OnConnectedNotif { get; }
        /// <summary>Event bus for incoming <see cref="DisconnectedNotif"/> messages.</summary>
        EventBus<Expected<DisconnectedNotif>> OnDisconnectedNotif { get; }
        /// <summary>Event bus for incoming <see cref="AddedToTopicNotif"/> messages.</summary>
        EventBus<Expected<AddedToTopicNotif>> OnAddedToTopicNotif { get; }
        /// <summary>Event bus for incoming <see cref="RemovedFromTopicNotif"/> messages.</summary>
        EventBus<Expected<RemovedFromTopicNotif>> OnRemovedFromTopicNotif { get; }
        /// <summary>Event bus for incoming <see cref="TopicDeletedNotif"/> messages.</summary>
        EventBus<Expected<TopicDeletedNotif>> OnTopicDeletedNotif { get; }
        /// <summary>Event bus for incoming <see cref="NewChatNotif"/> messages.</summary>
        EventBus<Expected<NewChatNotif>> OnNewChatNotif { get; }
        /// <summary>Event bus for incoming <see cref="ReadChatNotif"/> messages.</summary>
        EventBus<Expected<ReadChatNotif>> OnReadChatNotif { get; }
        /// <summary>Event bus for incoming <see cref="BanChatNotif"/> messages.</summary>
        EventBus<Expected<BanChatNotif>> OnBanChatNotif { get; }
        /// <summary>Event bus for incoming <see cref="UnbanChatNotif"/> messages.</summary>
        EventBus<Expected<UnbanChatNotif>> OnUnbanChatNotif { get; }
        /// <summary>Event bus for incoming <see cref="TopicBanChatNotif"/> messages.</summary>
        EventBus<Expected<TopicBanChatNotif>> OnTopicBanChatNotif { get; }
        /// <summary>Event bus for incoming <see cref="TopicUnbanChatNotif"/> messages.</summary>
        EventBus<Expected<TopicUnbanChatNotif>> OnTopicUnbanChatNotif { get; }
        /// <summary>Event bus for incoming <see cref="TopicUpdatedNotif"/> messages.</summary>
        EventBus<Expected<TopicUpdatedNotif>> OnTopicUpdatedNotif { get; }
        /// <summary>Event bus for incoming <see cref="UserMutedNotif"/> messages.</summary>
        EventBus<Expected<UserMutedNotif>> OnUserMutedNotif { get; }
        /// <summary>Event bus for incoming <see cref="UserUnmutedNotif"/> messages.</summary>
        EventBus<Expected<UserUnmutedNotif>> OnUserUnmutedNotif { get; }
        /// <summary>Event bus for incoming <see cref="NewSystemMessageNotif"/> messages.</summary>
        EventBus<Expected<NewSystemMessageNotif>> OnNewSystemMessageNotif { get; }
        /// <summary>Event bus for incoming <see cref="ServerShutdownNotif"/> messages.</summary>
        EventBus<Expected<ServerShutdownNotif>> OnServerShutdownNotif { get; }
        /// <summary>Sends a <c>RefreshToken</c> request over the WebSocket and returns its response.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<RefreshTokenResponse> RefreshTokenAsync(WsRefreshTokenRequest req, CancellationToken ct = default);
        /// <summary>Sends a <c>GetUserConfig</c> request over the WebSocket and returns its response.</summary>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<GetUserConfigResponse> GetUserConfigAsync(CancellationToken ct = default);
        /// <summary>Sends a <c>SetUserConfig</c> request over the WebSocket and returns its response.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<SetUserConfigResponse> SetUserConfigAsync(WsSetUserConfigRequest req, CancellationToken ct = default);
        /// <summary>Sends a <c>CreateTopic</c> request over the WebSocket and returns its response.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<CreateTopicResponse> CreateTopicAsync(WsCreateTopicRequest req, CancellationToken ct = default);
        /// <summary>Sends a <c>JoinTopic</c> request over the WebSocket and returns its response.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<JoinTopicResponse> JoinTopicAsync(WsJoinTopicRequest req, CancellationToken ct = default);
        /// <summary>Sends a <c>QuitTopic</c> request over the WebSocket and returns its response.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<QuitTopicResponse> QuitTopicAsync(WsQuitTopicRequest req, CancellationToken ct = default);
        /// <summary>Sends a <c>DeleteTopic</c> request over the WebSocket and returns its response.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<DeleteTopicResponse> DeleteTopicAsync(WsDeleteTopicRequest req, CancellationToken ct = default);
        /// <summary>Sends a <c>QueryGroupTopic</c> request over the WebSocket and returns its response.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<QueryGroupTopicResponse> QueryGroupTopicAsync(WsQueryGroupTopicRequest req, CancellationToken ct = default);
        /// <summary>Sends a <c>QueryPersonalTopic</c> request over the WebSocket and returns its response.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<QueryPersonalTopicResponse> QueryPersonalTopicAsync(WsQueryPersonalTopicRequest req, CancellationToken ct = default);
        /// <summary>Sends a <c>QueryTopic</c> request over the WebSocket and returns its response.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<QueryTopicResponse> QueryTopicAsync(WsQueryTopicRequest req, CancellationToken ct = default);
        /// <summary>Sends a <c>QueryTopicById</c> request over the WebSocket and returns its response.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<QueryTopicByIdResponse> QueryTopicByIdAsync(WsQueryTopicByIdRequest req, CancellationToken ct = default);
        /// <summary>Sends a <c>SendChat</c> request over the WebSocket and returns its response.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<SendChatResponse> SendChatAsync(WsSendChatRequest req, CancellationToken ct = default);
        /// <summary>Sends a <c>QueryChat</c> request over the WebSocket and returns its response.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<QueryChatResponse> QueryChatAsync(WsQueryChatRequest req, CancellationToken ct = default);
        /// <summary>Sends a <c>ReadChat</c> request over the WebSocket and returns its response.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<ReadChatResponse> ReadChatAsync(WsReadChatRequest req, CancellationToken ct = default);
        /// <summary>Sends a <c>BlockUser</c> request over the WebSocket and returns its response.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<BlockUserResponse> BlockUserAsync(WsBlockUserRequest req, CancellationToken ct = default);
        /// <summary>Sends an <c>UnblockUser</c> request over the WebSocket and returns its response.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<UnblockUserResponse> UnblockUserAsync(WsUnblockUserRequest req, CancellationToken ct = default);
        /// <summary>Sends a <c>QuerySystemMessage</c> request over the WebSocket and returns its response.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<QuerySystemMessageResponse> QuerySystemMessageAsync(WsQuerySystemMessageRequest req, CancellationToken ct = default);
        /// <summary>Sends an <c>UpdateSystemMessages</c> request over the WebSocket and returns its response.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<UpdateSystemMessagesResponse> UpdateSystemMessagesAsync(WsUpdateSystemMessagesRequest req, CancellationToken ct = default);
        /// <summary>Sends a <c>DeleteSystemMessages</c> request over the WebSocket and returns its response.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<DeleteSystemMessagesResponse> DeleteSystemMessagesAsync(WsDeleteSystemMessagesRequest req, CancellationToken ct = default);
        /// <summary>Sends a <c>GetSystemMessageStats</c> request over the WebSocket and returns its response.</summary>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<GetSystemMessageStatsResponse> GetSystemMessageStatsAsync(CancellationToken ct = default);
    }

    /// <summary>Pass-through to <see cref="ChatWsService"/> over a reconnecting connection.</summary>
    public sealed class ManagedChatService : IWsChatService, IDisposable, IAsyncDisposable
    {
        private int disposed;
        private readonly ChatWsService inner;
        private readonly WsResilientConnection conn;

        /// <summary>Creates the service with its own reconnecting connection. Usually obtained through <c>sdk.GetChat()</c> instead.</summary>
        /// <param name="sdk">Owning instance (credentials, scheduler, debugger).</param>
        /// <param name="socket">Optional custom transport for this service; defaults to a new <see cref="DefaultWebSocketConnection"/>.</param>
        /// <param name="policy">Reconnect policy; defaults to <see cref="WsReconnectPolicies.ClientDefault(SdkSettings)"/>.</param>
        public ManagedChatService(AccelByteInstance sdk, IWebSocketConnection? socket = null, WsReconnectPolicy? policy = null)
        {
            conn = ManagedWsSupport.CreateConnection(sdk, socket, policy ?? WsReconnectPolicies.ClientDefault(sdk.Settings));
            inner = new ChatWsService(sdk, conn);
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
        public EventBus<Expected<AddedToTopicNotif>> OnAddedToTopicNotif => inner.OnAddedToTopicNotif;
        /// <inheritdoc/>
        public EventBus<Expected<RemovedFromTopicNotif>> OnRemovedFromTopicNotif => inner.OnRemovedFromTopicNotif;
        /// <inheritdoc/>
        public EventBus<Expected<TopicDeletedNotif>> OnTopicDeletedNotif => inner.OnTopicDeletedNotif;
        /// <inheritdoc/>
        public EventBus<Expected<NewChatNotif>> OnNewChatNotif => inner.OnNewChatNotif;
        /// <inheritdoc/>
        public EventBus<Expected<ReadChatNotif>> OnReadChatNotif => inner.OnReadChatNotif;
        /// <inheritdoc/>
        public EventBus<Expected<BanChatNotif>> OnBanChatNotif => inner.OnBanChatNotif;
        /// <inheritdoc/>
        public EventBus<Expected<UnbanChatNotif>> OnUnbanChatNotif => inner.OnUnbanChatNotif;
        /// <inheritdoc/>
        public EventBus<Expected<TopicBanChatNotif>> OnTopicBanChatNotif => inner.OnTopicBanChatNotif;
        /// <inheritdoc/>
        public EventBus<Expected<TopicUnbanChatNotif>> OnTopicUnbanChatNotif => inner.OnTopicUnbanChatNotif;
        /// <inheritdoc/>
        public EventBus<Expected<TopicUpdatedNotif>> OnTopicUpdatedNotif => inner.OnTopicUpdatedNotif;
        /// <inheritdoc/>
        public EventBus<Expected<UserMutedNotif>> OnUserMutedNotif => inner.OnUserMutedNotif;
        /// <inheritdoc/>
        public EventBus<Expected<UserUnmutedNotif>> OnUserUnmutedNotif => inner.OnUserUnmutedNotif;
        /// <inheritdoc/>
        public EventBus<Expected<NewSystemMessageNotif>> OnNewSystemMessageNotif => inner.OnNewSystemMessageNotif;
        /// <inheritdoc/>
        public EventBus<Expected<ServerShutdownNotif>> OnServerShutdownNotif => inner.OnServerShutdownNotif;

        /// <inheritdoc/>
        public Task<RefreshTokenResponse> RefreshTokenAsync(WsRefreshTokenRequest req, CancellationToken ct = default)
            => inner.RefreshTokenAsync(req, ct);
        /// <inheritdoc/>
        public Task<GetUserConfigResponse> GetUserConfigAsync(CancellationToken ct = default)
            => inner.GetUserConfigAsync(ct);
        /// <inheritdoc/>
        public Task<SetUserConfigResponse> SetUserConfigAsync(WsSetUserConfigRequest req, CancellationToken ct = default)
            => inner.SetUserConfigAsync(req, ct);
        /// <inheritdoc/>
        public Task<CreateTopicResponse> CreateTopicAsync(WsCreateTopicRequest req, CancellationToken ct = default)
            => inner.CreateTopicAsync(req, ct);
        /// <inheritdoc/>
        public Task<JoinTopicResponse> JoinTopicAsync(WsJoinTopicRequest req, CancellationToken ct = default)
            => inner.JoinTopicAsync(req, ct);
        /// <inheritdoc/>
        public Task<QuitTopicResponse> QuitTopicAsync(WsQuitTopicRequest req, CancellationToken ct = default)
            => inner.QuitTopicAsync(req, ct);
        /// <inheritdoc/>
        public Task<DeleteTopicResponse> DeleteTopicAsync(WsDeleteTopicRequest req, CancellationToken ct = default)
            => inner.DeleteTopicAsync(req, ct);
        /// <inheritdoc/>
        public Task<QueryGroupTopicResponse> QueryGroupTopicAsync(WsQueryGroupTopicRequest req, CancellationToken ct = default)
            => inner.QueryGroupTopicAsync(req, ct);
        /// <inheritdoc/>
        public Task<QueryPersonalTopicResponse> QueryPersonalTopicAsync(WsQueryPersonalTopicRequest req, CancellationToken ct = default)
            => inner.QueryPersonalTopicAsync(req, ct);
        /// <inheritdoc/>
        public Task<QueryTopicResponse> QueryTopicAsync(WsQueryTopicRequest req, CancellationToken ct = default)
            => inner.QueryTopicAsync(req, ct);
        /// <inheritdoc/>
        public Task<QueryTopicByIdResponse> QueryTopicByIdAsync(WsQueryTopicByIdRequest req, CancellationToken ct = default)
            => inner.QueryTopicByIdAsync(req, ct);
        /// <inheritdoc/>
        public Task<SendChatResponse> SendChatAsync(WsSendChatRequest req, CancellationToken ct = default)
            => inner.SendChatAsync(req, ct);
        /// <inheritdoc/>
        public Task<QueryChatResponse> QueryChatAsync(WsQueryChatRequest req, CancellationToken ct = default)
            => inner.QueryChatAsync(req, ct);
        /// <inheritdoc/>
        public Task<ReadChatResponse> ReadChatAsync(WsReadChatRequest req, CancellationToken ct = default)
            => inner.ReadChatAsync(req, ct);
        /// <inheritdoc/>
        public Task<BlockUserResponse> BlockUserAsync(WsBlockUserRequest req, CancellationToken ct = default)
            => inner.BlockUserAsync(req, ct);
        /// <inheritdoc/>
        public Task<UnblockUserResponse> UnblockUserAsync(WsUnblockUserRequest req, CancellationToken ct = default)
            => inner.UnblockUserAsync(req, ct);
        /// <inheritdoc/>
        public Task<QuerySystemMessageResponse> QuerySystemMessageAsync(WsQuerySystemMessageRequest req, CancellationToken ct = default)
            => inner.QuerySystemMessageAsync(req, ct);
        /// <inheritdoc/>
        public Task<UpdateSystemMessagesResponse> UpdateSystemMessagesAsync(WsUpdateSystemMessagesRequest req, CancellationToken ct = default)
            => inner.UpdateSystemMessagesAsync(req, ct);
        /// <inheritdoc/>
        public Task<DeleteSystemMessagesResponse> DeleteSystemMessagesAsync(WsDeleteSystemMessagesRequest req, CancellationToken ct = default)
            => inner.DeleteSystemMessagesAsync(req, ct);
        /// <inheritdoc/>
        public Task<GetSystemMessageStatsResponse> GetSystemMessageStatsAsync(CancellationToken ct = default)
            => inner.GetSystemMessageStatsAsync(ct);
    }
}

namespace AccelByte.SDK
{
    /// <summary>Extension method that exposes the managed Chat WebSocket service on <see cref="AccelByteInstance"/>.</summary>
    public static class ChatExtensions
    {
        /// <summary>
        /// Managed Chat WebSocket service, created and cached on the first call (idempotent).
        /// <paramref name="socket"/> and <paramref name="policy"/> are honoured on the first call only.
        /// The SDK never connects automatically: call <c>ConnectAsync()</c>.
        /// </summary>
        /// <param name="sdk">The SDK instance that owns the service.</param>
        /// <param name="socket">Optional custom transport; used on the first call only.</param>
        /// <param name="policy">Optional reconnect policy; used on the first call only.</param>
        /// <returns>The cached Chat service of this instance.</returns>
        public static AccelByte.SDK.Services.Chat.IWsChatService GetChat(this AccelByteInstance sdk, IWebSocketConnection? socket = null, WsReconnectPolicy? policy = null)
        {
            sdk.RegisterService<AccelByte.SDK.Services.Chat.IWsChatService>(
                s => new AccelByte.SDK.Services.Chat.ManagedChatService(sdk, socket, policy));
            return sdk.Get<AccelByte.SDK.Services.Chat.IWsChatService>();
        }
    }
}
