// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Pass-through managed wrapper for LobbyWsService (Porting Guide 6a). Handwritten layer.
// Boilerplate produced by tools/gen_managed_ws.py from services/lobby/LobbyWsService.cs; re-run after regenerating services/.
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using AccelByte.SDK.WsUtil;

namespace AccelByte.SDK.Services.Lobby
{
    /// <summary>Caller-facing contract for the managed Lobby WebSocket service. Obtain via <c>sdk.GetLobby()</c>.</summary>
    public interface IWsLobbyService : IAccelByteManagedService, IWsReconnectEvents
    {
        /// <summary>True while <see cref="State"/> is <c>Connected</c>.</summary>
        bool IsConnected { get; }
        /// <summary>Disconnected, Connecting (also while a reconnect is pending), Connected or Disconnecting.</summary>
        WSState State { get; }
        /// <summary>Session id reported by the underlying <see cref="LobbyWsService"/>.</summary>
        string SessionId { get; }
        /// <summary>Event bus of the underlying service's <c>OnDisconnect</c>.</summary>
        EventBus<Unit> OnDisconnect { get; }
        /// <summary>Event bus for incoming <see cref="AcceptFriendsNotif"/> messages.</summary>
        EventBus<Expected<AcceptFriendsNotif>> OnAcceptFriendsNotif { get; }
        /// <summary>Event bus for incoming <see cref="BlockPlayerNotif"/> messages.</summary>
        EventBus<Expected<BlockPlayerNotif>> OnBlockPlayerNotif { get; }
        /// <summary>Event bus for incoming <see cref="CancelFriendsNotif"/> messages.</summary>
        EventBus<Expected<CancelFriendsNotif>> OnCancelFriendsNotif { get; }
        /// <summary>Event bus for incoming <see cref="ChannelChatNotif"/> messages.</summary>
        EventBus<Expected<ChannelChatNotif>> OnChannelChatNotif { get; }
        /// <summary>Event bus for incoming <see cref="ConnectNotif"/> messages.</summary>
        EventBus<Expected<ConnectNotif>> OnConnectNotif { get; }
        /// <summary>Event bus for incoming <see cref="DisconnectNotif"/> messages.</summary>
        EventBus<Expected<DisconnectNotif>> OnDisconnectNotif { get; }
        /// <summary>Event bus for incoming <see cref="DsNotif"/> messages.</summary>
        EventBus<Expected<DsNotif>> OnDsNotif { get; }
        /// <summary>Event bus for incoming <see cref="ErrorNotif"/> messages.</summary>
        EventBus<Expected<ErrorNotif>> OnErrorNotif { get; }
        /// <summary>Event bus for incoming <see cref="MatchmakingNotif"/> messages.</summary>
        EventBus<Expected<MatchmakingNotif>> OnMatchmakingNotif { get; }
        /// <summary>Event bus for incoming <see cref="MessageNotif"/> messages.</summary>
        EventBus<Expected<MessageNotif>> OnMessageNotif { get; }
        /// <summary>Event bus for incoming <see cref="MessageSessionNotif"/> messages.</summary>
        EventBus<Expected<MessageSessionNotif>> OnMessageSessionNotif { get; }
        /// <summary>Event bus for incoming <see cref="PartyChatNotif"/> messages.</summary>
        EventBus<Expected<PartyChatNotif>> OnPartyChatNotif { get; }
        /// <summary>Event bus for incoming <see cref="PartyDataUpdateNotif"/> messages.</summary>
        EventBus<Expected<PartyDataUpdateNotif>> OnPartyDataUpdateNotif { get; }
        /// <summary>Event bus for incoming <see cref="PartyGetInvitedNotif"/> messages.</summary>
        EventBus<Expected<PartyGetInvitedNotif>> OnPartyGetInvitedNotif { get; }
        /// <summary>Event bus for incoming <see cref="PartyInviteNotif"/> messages.</summary>
        EventBus<Expected<PartyInviteNotif>> OnPartyInviteNotif { get; }
        /// <summary>Event bus for incoming <see cref="PartyJoinNotif"/> messages.</summary>
        EventBus<Expected<PartyJoinNotif>> OnPartyJoinNotif { get; }
        /// <summary>Event bus for incoming <see cref="PartyKickNotif"/> messages.</summary>
        EventBus<Expected<PartyKickNotif>> OnPartyKickNotif { get; }
        /// <summary>Event bus for incoming <see cref="PartyLeaveNotif"/> messages.</summary>
        EventBus<Expected<PartyLeaveNotif>> OnPartyLeaveNotif { get; }
        /// <summary>Event bus for incoming <see cref="PartyRejectNotif"/> messages.</summary>
        EventBus<Expected<PartyRejectNotif>> OnPartyRejectNotif { get; }
        /// <summary>Event bus for incoming <see cref="PersonalChatNotif"/> messages.</summary>
        EventBus<Expected<PersonalChatNotif>> OnPersonalChatNotif { get; }
        /// <summary>Event bus for incoming <see cref="RejectFriendsNotif"/> messages.</summary>
        EventBus<Expected<RejectFriendsNotif>> OnRejectFriendsNotif { get; }
        /// <summary>Event bus for incoming <see cref="RematchmakingNotif"/> messages.</summary>
        EventBus<Expected<RematchmakingNotif>> OnRematchmakingNotif { get; }
        /// <summary>Event bus for incoming <see cref="RequestFriendsNotif"/> messages.</summary>
        EventBus<Expected<RequestFriendsNotif>> OnRequestFriendsNotif { get; }
        /// <summary>Event bus for incoming <see cref="SetReadyConsentNotif"/> messages.</summary>
        EventBus<Expected<SetReadyConsentNotif>> OnSetReadyConsentNotif { get; }
        /// <summary>Event bus for incoming <see cref="ShutdownNotif"/> messages.</summary>
        EventBus<Expected<ShutdownNotif>> OnShutdownNotif { get; }
        /// <summary>Event bus for incoming <see cref="SignalingP2PNotif"/> messages.</summary>
        EventBus<Expected<SignalingP2PNotif>> OnSignalingP2PNotif { get; }
        /// <summary>Event bus for incoming <see cref="UnblockPlayerNotif"/> messages.</summary>
        EventBus<Expected<UnblockPlayerNotif>> OnUnblockPlayerNotif { get; }
        /// <summary>Event bus for incoming <see cref="UnfriendNotif"/> messages.</summary>
        EventBus<Expected<UnfriendNotif>> OnUnfriendNotif { get; }
        /// <summary>Event bus for incoming <see cref="UserStatusNotif"/> messages.</summary>
        EventBus<Expected<UserStatusNotif>> OnUserStatusNotif { get; }
        /// <summary>Event bus for incoming <see cref="SessionV2PartyInvited"/> messages.</summary>
        EventBus<Expected<SessionV2PartyInvited>> OnSessionV2PartyInvited { get; }
        /// <summary>Event bus for incoming <see cref="SessionV2PartyJoined"/> messages.</summary>
        EventBus<Expected<SessionV2PartyJoined>> OnSessionV2PartyJoined { get; }
        /// <summary>Event bus for incoming <see cref="SessionV2PartyMembersChanged"/> messages.</summary>
        EventBus<Expected<SessionV2PartyMembersChanged>> OnSessionV2PartyMembersChanged { get; }
        /// <summary>Event bus for incoming <see cref="SessionV2PartyRejected"/> messages.</summary>
        EventBus<Expected<SessionV2PartyRejected>> OnSessionV2PartyRejected { get; }
        /// <summary>Event bus for incoming <see cref="SessionV2PartyCancelled"/> messages.</summary>
        EventBus<Expected<SessionV2PartyCancelled>> OnSessionV2PartyCancelled { get; }
        /// <summary>Event bus for incoming <see cref="SessionV2PartyKicked"/> messages.</summary>
        EventBus<Expected<SessionV2PartyKicked>> OnSessionV2PartyKicked { get; }
        /// <summary>Event bus for incoming <see cref="SessionV2PartyUpdated"/> messages.</summary>
        EventBus<Expected<SessionV2PartyUpdated>> OnSessionV2PartyUpdated { get; }
        /// <summary>Event bus for incoming <see cref="SessionV2GameInvited"/> messages.</summary>
        EventBus<Expected<SessionV2GameInvited>> OnSessionV2GameInvited { get; }
        /// <summary>Event bus for incoming <see cref="SessionV2GameJoined"/> messages.</summary>
        EventBus<Expected<SessionV2GameJoined>> OnSessionV2GameJoined { get; }
        /// <summary>Event bus for incoming <see cref="SessionV2GameKicked"/> messages.</summary>
        EventBus<Expected<SessionV2GameKicked>> OnSessionV2GameKicked { get; }
        /// <summary>Event bus for incoming <see cref="SessionV2GameRejected"/> messages.</summary>
        EventBus<Expected<SessionV2GameRejected>> OnSessionV2GameRejected { get; }
        /// <summary>Event bus for incoming <see cref="SessionV2GameMembersChanged"/> messages.</summary>
        EventBus<Expected<SessionV2GameMembersChanged>> OnSessionV2GameMembersChanged { get; }
        /// <summary>Event bus for incoming <see cref="SessionV2GameUpdated"/> messages.</summary>
        EventBus<Expected<SessionV2GameUpdated>> OnSessionV2GameUpdated { get; }
        /// <summary>Event bus for incoming <see cref="SessionV2GameEnded"/> messages.</summary>
        EventBus<Expected<SessionV2GameEnded>> OnSessionV2GameEnded { get; }
        /// <summary>Sends an <c>AcceptFriends</c> request over the WebSocket and returns its response.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<AcceptFriendsResponse> AcceptFriendsAsync(WsAcceptFriendsRequest req, CancellationToken ct = default);
        /// <summary>Sends a <c>BlockPlayer</c> request over the WebSocket and returns its response.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<BlockPlayerResponse> BlockPlayerAsync(WsBlockPlayerRequest req, CancellationToken ct = default);
        /// <summary>Sends a <c>CancelFriends</c> request over the WebSocket and returns its response.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<CancelFriendsResponse> CancelFriendsAsync(WsCancelFriendsRequest req, CancellationToken ct = default);
        /// <summary>Sends a <c>CancelMatchmaking</c> request over the WebSocket and returns its response.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<CancelMatchmakingResponse> CancelMatchmakingAsync(WsCancelMatchmakingRequest req, CancellationToken ct = default);
        /// <summary>Sends a <c>FriendsStatus</c> request over the WebSocket and returns its response.</summary>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<FriendsStatusResponse> FriendsStatusAsync(CancellationToken ct = default);
        /// <summary>Sends a <c>GetAllSessionAttribute</c> request over the WebSocket and returns its response.</summary>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<GetAllSessionAttributeResponse> GetAllSessionAttributeAsync(CancellationToken ct = default);
        /// <summary>Sends a <c>GetFriendshipStatus</c> request over the WebSocket and returns its response.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<GetFriendshipStatusResponse> GetFriendshipStatusAsync(WsGetFriendshipStatusRequest req, CancellationToken ct = default);
        /// <summary>Sends a <c>GetSessionAttribute</c> request over the WebSocket and returns its response.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<GetSessionAttributeResponse> GetSessionAttributeAsync(WsGetSessionAttributeRequest req, CancellationToken ct = default);
        /// <summary>Sends a <c>JoinDefaultChannel</c> request over the WebSocket and returns its response.</summary>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<JoinDefaultChannelResponse> JoinDefaultChannelAsync(CancellationToken ct = default);
        /// <summary>Sends a <c>ListIncomingFriends</c> request over the WebSocket and returns its response.</summary>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<ListIncomingFriendsResponse> ListIncomingFriendsAsync(CancellationToken ct = default);
        /// <summary>Sends a <c>ListOfFriends</c> request over the WebSocket and returns its response.</summary>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<ListOfFriendsResponse> ListOfFriendsAsync(CancellationToken ct = default);
        /// <summary>Sends a <c>ListOutgoingFriends</c> request over the WebSocket and returns its response.</summary>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<ListOutgoingFriendsResponse> ListOutgoingFriendsAsync(CancellationToken ct = default);
        /// <summary>Sends an <c>OfflineNotification</c> request over the WebSocket and returns its response.</summary>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<OfflineNotificationResponse> OfflineNotificationAsync(CancellationToken ct = default);
        /// <summary>Sends a <c>PartyChat</c> request over the WebSocket and returns its response.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<PartyChatResponse> PartyChatAsync(WsPartyChatRequest req, CancellationToken ct = default);
        /// <summary>Sends a <c>PartyCreate</c> request over the WebSocket and returns its response.</summary>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<PartyCreateResponse> PartyCreateAsync(CancellationToken ct = default);
        /// <summary>Sends a <c>PartyInfo</c> request over the WebSocket and returns its response.</summary>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<PartyInfoResponse> PartyInfoAsync(CancellationToken ct = default);
        /// <summary>Sends a <c>PartyInvite</c> request over the WebSocket and returns its response.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<PartyInviteResponse> PartyInviteAsync(WsPartyInviteRequest req, CancellationToken ct = default);
        /// <summary>Sends a <c>PartyJoin</c> request over the WebSocket and returns its response.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<PartyJoinResponse> PartyJoinAsync(WsPartyJoinRequest req, CancellationToken ct = default);
        /// <summary>Sends a <c>PartyKick</c> request over the WebSocket and returns its response.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<PartyKickResponse> PartyKickAsync(WsPartyKickRequest req, CancellationToken ct = default);
        /// <summary>Sends a <c>PartyLeave</c> request over the WebSocket and returns its response.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<PartyLeaveResponse> PartyLeaveAsync(WsPartyLeaveRequest req, CancellationToken ct = default);
        /// <summary>Sends a <c>PartyPromoteLeader</c> request over the WebSocket and returns its response.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<PartyPromoteLeaderResponse> PartyPromoteLeaderAsync(WsPartyPromoteLeaderRequest req, CancellationToken ct = default);
        /// <summary>Sends a <c>PartyReject</c> request over the WebSocket and returns its response.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<PartyRejectResponse> PartyRejectAsync(WsPartyRejectRequest req, CancellationToken ct = default);
        /// <summary>Sends a <c>PersonalChatHistory</c> request over the WebSocket and returns its response.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<PersonalChatHistoryResponse> PersonalChatHistoryAsync(WsPersonalChatHistoryRequest req, CancellationToken ct = default);
        /// <summary>Sends a <c>PersonalChat</c> request over the WebSocket and returns its response.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<PersonalChatResponse> PersonalChatAsync(WsPersonalChatRequest req, CancellationToken ct = default);
        /// <summary>Sends a <c>RefreshToken</c> request over the WebSocket and returns its response.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<RefreshTokenResponse> RefreshTokenAsync(WsRefreshTokenRequest req, CancellationToken ct = default);
        /// <summary>Sends a <c>RejectFriends</c> request over the WebSocket and returns its response.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<RejectFriendsResponse> RejectFriendsAsync(WsRejectFriendsRequest req, CancellationToken ct = default);
        /// <summary>Sends a <c>RequestFriends</c> request over the WebSocket and returns its response.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<RequestFriendsResponse> RequestFriendsAsync(WsRequestFriendsRequest req, CancellationToken ct = default);
        /// <summary>Sends a <c>SendChannelChat</c> request over the WebSocket and returns its response.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<SendChannelChatResponse> SendChannelChatAsync(WsSendChannelChatRequest req, CancellationToken ct = default);
        /// <summary>Sends a <c>SetReadyConsent</c> request over the WebSocket and returns its response.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<SetReadyConsentResponse> SetReadyConsentAsync(WsSetReadyConsentRequest req, CancellationToken ct = default);
        /// <summary>Sends a <c>SetSessionAttribute</c> request over the WebSocket and returns its response.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<SetSessionAttributeResponse> SetSessionAttributeAsync(WsSetSessionAttributeRequest req, CancellationToken ct = default);
        /// <summary>Sends a <c>SetUserStatus</c> request over the WebSocket and returns its response.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<SetUserStatusResponse> SetUserStatusAsync(WsSetUserStatusRequest req, CancellationToken ct = default);
        /// <summary>Sends a <c>StartMatchmaking</c> request over the WebSocket and returns its response.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<StartMatchmakingResponse> StartMatchmakingAsync(WsStartMatchmakingRequest req, CancellationToken ct = default);
        /// <summary>Sends an <c>UnblockPlayer</c> request over the WebSocket and returns its response.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<UnblockPlayerResponse> UnblockPlayerAsync(WsUnblockPlayerRequest req, CancellationToken ct = default);
        /// <summary>Sends an <c>Unfriend</c> request over the WebSocket and returns its response.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<UnfriendResponse> UnfriendAsync(WsUnfriendRequest req, CancellationToken ct = default);
        /// <summary>Sends a <c>UserMetric</c> request over the WebSocket and returns its response.</summary>
        /// <param name="ct">Cancels the wait for the response.</param>
        Task<UserMetricResponse> UserMetricAsync(CancellationToken ct = default);
    }

    /// <summary>Pass-through to <see cref="LobbyWsService"/> over a reconnecting connection.</summary>
    public sealed class ManagedLobbyService : IWsLobbyService, IDisposable, IAsyncDisposable
    {
        private int disposed;
        private readonly LobbyWsService inner;
        private readonly WsResilientConnection conn;

        /// <summary>Creates the service with its own reconnecting connection. Usually obtained through <c>sdk.GetLobby()</c> instead.</summary>
        /// <param name="sdk">Owning instance (credentials, scheduler, debugger).</param>
        /// <param name="socket">Optional custom transport for this service; defaults to a new <see cref="DefaultWebSocketConnection"/>.</param>
        /// <param name="policy">Reconnect policy; defaults to <see cref="WsReconnectPolicies.ClientDefault(SdkSettings)"/>.</param>
        public ManagedLobbyService(AccelByteInstance sdk, IWebSocketConnection? socket = null, WsReconnectPolicy? policy = null)
        {
            conn = ManagedWsSupport.CreateConnection(sdk, socket, policy ?? WsReconnectPolicies.ClientDefault(sdk.Settings));
            // LobbyWsService ctor is internal in the generated/handpatched service: reflection until the template makes it public.
            inner = ManagedWsSupport.CreateInternal<LobbyWsService>(sdk, conn);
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
        public EventBus<Expected<AcceptFriendsNotif>> OnAcceptFriendsNotif => inner.OnAcceptFriendsNotif;
        /// <inheritdoc/>
        public EventBus<Expected<BlockPlayerNotif>> OnBlockPlayerNotif => inner.OnBlockPlayerNotif;
        /// <inheritdoc/>
        public EventBus<Expected<CancelFriendsNotif>> OnCancelFriendsNotif => inner.OnCancelFriendsNotif;
        /// <inheritdoc/>
        public EventBus<Expected<ChannelChatNotif>> OnChannelChatNotif => inner.OnChannelChatNotif;
        /// <inheritdoc/>
        public EventBus<Expected<ConnectNotif>> OnConnectNotif => inner.OnConnectNotif;
        /// <inheritdoc/>
        public EventBus<Expected<DisconnectNotif>> OnDisconnectNotif => inner.OnDisconnectNotif;
        /// <inheritdoc/>
        public EventBus<Expected<DsNotif>> OnDsNotif => inner.OnDsNotif;
        /// <inheritdoc/>
        public EventBus<Expected<ErrorNotif>> OnErrorNotif => inner.OnErrorNotif;
        /// <inheritdoc/>
        public EventBus<Expected<MatchmakingNotif>> OnMatchmakingNotif => inner.OnMatchmakingNotif;
        /// <inheritdoc/>
        public EventBus<Expected<MessageNotif>> OnMessageNotif => inner.OnMessageNotif;
        /// <inheritdoc/>
        public EventBus<Expected<MessageSessionNotif>> OnMessageSessionNotif => inner.OnMessageSessionNotif;
        /// <inheritdoc/>
        public EventBus<Expected<PartyChatNotif>> OnPartyChatNotif => inner.OnPartyChatNotif;
        /// <inheritdoc/>
        public EventBus<Expected<PartyDataUpdateNotif>> OnPartyDataUpdateNotif => inner.OnPartyDataUpdateNotif;
        /// <inheritdoc/>
        public EventBus<Expected<PartyGetInvitedNotif>> OnPartyGetInvitedNotif => inner.OnPartyGetInvitedNotif;
        /// <inheritdoc/>
        public EventBus<Expected<PartyInviteNotif>> OnPartyInviteNotif => inner.OnPartyInviteNotif;
        /// <inheritdoc/>
        public EventBus<Expected<PartyJoinNotif>> OnPartyJoinNotif => inner.OnPartyJoinNotif;
        /// <inheritdoc/>
        public EventBus<Expected<PartyKickNotif>> OnPartyKickNotif => inner.OnPartyKickNotif;
        /// <inheritdoc/>
        public EventBus<Expected<PartyLeaveNotif>> OnPartyLeaveNotif => inner.OnPartyLeaveNotif;
        /// <inheritdoc/>
        public EventBus<Expected<PartyRejectNotif>> OnPartyRejectNotif => inner.OnPartyRejectNotif;
        /// <inheritdoc/>
        public EventBus<Expected<PersonalChatNotif>> OnPersonalChatNotif => inner.OnPersonalChatNotif;
        /// <inheritdoc/>
        public EventBus<Expected<RejectFriendsNotif>> OnRejectFriendsNotif => inner.OnRejectFriendsNotif;
        /// <inheritdoc/>
        public EventBus<Expected<RematchmakingNotif>> OnRematchmakingNotif => inner.OnRematchmakingNotif;
        /// <inheritdoc/>
        public EventBus<Expected<RequestFriendsNotif>> OnRequestFriendsNotif => inner.OnRequestFriendsNotif;
        /// <inheritdoc/>
        public EventBus<Expected<SetReadyConsentNotif>> OnSetReadyConsentNotif => inner.OnSetReadyConsentNotif;
        /// <inheritdoc/>
        public EventBus<Expected<ShutdownNotif>> OnShutdownNotif => inner.OnShutdownNotif;
        /// <inheritdoc/>
        public EventBus<Expected<SignalingP2PNotif>> OnSignalingP2PNotif => inner.OnSignalingP2PNotif;
        /// <inheritdoc/>
        public EventBus<Expected<UnblockPlayerNotif>> OnUnblockPlayerNotif => inner.OnUnblockPlayerNotif;
        /// <inheritdoc/>
        public EventBus<Expected<UnfriendNotif>> OnUnfriendNotif => inner.OnUnfriendNotif;
        /// <inheritdoc/>
        public EventBus<Expected<UserStatusNotif>> OnUserStatusNotif => inner.OnUserStatusNotif;
        /// <inheritdoc/>
        public EventBus<Expected<SessionV2PartyInvited>> OnSessionV2PartyInvited => inner.OnSessionV2PartyInvited;
        /// <inheritdoc/>
        public EventBus<Expected<SessionV2PartyJoined>> OnSessionV2PartyJoined => inner.OnSessionV2PartyJoined;
        /// <inheritdoc/>
        public EventBus<Expected<SessionV2PartyMembersChanged>> OnSessionV2PartyMembersChanged => inner.OnSessionV2PartyMembersChanged;
        /// <inheritdoc/>
        public EventBus<Expected<SessionV2PartyRejected>> OnSessionV2PartyRejected => inner.OnSessionV2PartyRejected;
        /// <inheritdoc/>
        public EventBus<Expected<SessionV2PartyCancelled>> OnSessionV2PartyCancelled => inner.OnSessionV2PartyCancelled;
        /// <inheritdoc/>
        public EventBus<Expected<SessionV2PartyKicked>> OnSessionV2PartyKicked => inner.OnSessionV2PartyKicked;
        /// <inheritdoc/>
        public EventBus<Expected<SessionV2PartyUpdated>> OnSessionV2PartyUpdated => inner.OnSessionV2PartyUpdated;
        /// <inheritdoc/>
        public EventBus<Expected<SessionV2GameInvited>> OnSessionV2GameInvited => inner.OnSessionV2GameInvited;
        /// <inheritdoc/>
        public EventBus<Expected<SessionV2GameJoined>> OnSessionV2GameJoined => inner.OnSessionV2GameJoined;
        /// <inheritdoc/>
        public EventBus<Expected<SessionV2GameKicked>> OnSessionV2GameKicked => inner.OnSessionV2GameKicked;
        /// <inheritdoc/>
        public EventBus<Expected<SessionV2GameRejected>> OnSessionV2GameRejected => inner.OnSessionV2GameRejected;
        /// <inheritdoc/>
        public EventBus<Expected<SessionV2GameMembersChanged>> OnSessionV2GameMembersChanged => inner.OnSessionV2GameMembersChanged;
        /// <inheritdoc/>
        public EventBus<Expected<SessionV2GameUpdated>> OnSessionV2GameUpdated => inner.OnSessionV2GameUpdated;
        /// <inheritdoc/>
        public EventBus<Expected<SessionV2GameEnded>> OnSessionV2GameEnded => inner.OnSessionV2GameEnded;

        /// <inheritdoc/>
        public Task<AcceptFriendsResponse> AcceptFriendsAsync(WsAcceptFriendsRequest req, CancellationToken ct = default)
            => inner.AcceptFriendsAsync(req, ct);
        /// <inheritdoc/>
        public Task<BlockPlayerResponse> BlockPlayerAsync(WsBlockPlayerRequest req, CancellationToken ct = default)
            => inner.BlockPlayerAsync(req, ct);
        /// <inheritdoc/>
        public Task<CancelFriendsResponse> CancelFriendsAsync(WsCancelFriendsRequest req, CancellationToken ct = default)
            => inner.CancelFriendsAsync(req, ct);
        /// <inheritdoc/>
        public Task<CancelMatchmakingResponse> CancelMatchmakingAsync(WsCancelMatchmakingRequest req, CancellationToken ct = default)
            => inner.CancelMatchmakingAsync(req, ct);
        /// <inheritdoc/>
        public Task<FriendsStatusResponse> FriendsStatusAsync(CancellationToken ct = default)
            => inner.FriendsStatusAsync(ct);
        /// <inheritdoc/>
        public Task<GetAllSessionAttributeResponse> GetAllSessionAttributeAsync(CancellationToken ct = default)
            => inner.GetAllSessionAttributeAsync(ct);
        /// <inheritdoc/>
        public Task<GetFriendshipStatusResponse> GetFriendshipStatusAsync(WsGetFriendshipStatusRequest req, CancellationToken ct = default)
            => inner.GetFriendshipStatusAsync(req, ct);
        /// <inheritdoc/>
        public Task<GetSessionAttributeResponse> GetSessionAttributeAsync(WsGetSessionAttributeRequest req, CancellationToken ct = default)
            => inner.GetSessionAttributeAsync(req, ct);
        /// <inheritdoc/>
        public Task<JoinDefaultChannelResponse> JoinDefaultChannelAsync(CancellationToken ct = default)
            => inner.JoinDefaultChannelAsync(ct);
        /// <inheritdoc/>
        public Task<ListIncomingFriendsResponse> ListIncomingFriendsAsync(CancellationToken ct = default)
            => inner.ListIncomingFriendsAsync(ct);
        /// <inheritdoc/>
        public Task<ListOfFriendsResponse> ListOfFriendsAsync(CancellationToken ct = default)
            => inner.ListOfFriendsAsync(ct);
        /// <inheritdoc/>
        public Task<ListOutgoingFriendsResponse> ListOutgoingFriendsAsync(CancellationToken ct = default)
            => inner.ListOutgoingFriendsAsync(ct);
        /// <inheritdoc/>
        public Task<OfflineNotificationResponse> OfflineNotificationAsync(CancellationToken ct = default)
            => inner.OfflineNotificationAsync(ct);
        /// <inheritdoc/>
        public Task<PartyChatResponse> PartyChatAsync(WsPartyChatRequest req, CancellationToken ct = default)
            => inner.PartyChatAsync(req, ct);
        /// <inheritdoc/>
        public Task<PartyCreateResponse> PartyCreateAsync(CancellationToken ct = default)
            => inner.PartyCreateAsync(ct);
        /// <inheritdoc/>
        public Task<PartyInfoResponse> PartyInfoAsync(CancellationToken ct = default)
            => inner.PartyInfoAsync(ct);
        /// <inheritdoc/>
        public Task<PartyInviteResponse> PartyInviteAsync(WsPartyInviteRequest req, CancellationToken ct = default)
            => inner.PartyInviteAsync(req, ct);
        /// <inheritdoc/>
        public Task<PartyJoinResponse> PartyJoinAsync(WsPartyJoinRequest req, CancellationToken ct = default)
            => inner.PartyJoinAsync(req, ct);
        /// <inheritdoc/>
        public Task<PartyKickResponse> PartyKickAsync(WsPartyKickRequest req, CancellationToken ct = default)
            => inner.PartyKickAsync(req, ct);
        /// <inheritdoc/>
        public Task<PartyLeaveResponse> PartyLeaveAsync(WsPartyLeaveRequest req, CancellationToken ct = default)
            => inner.PartyLeaveAsync(req, ct);
        /// <inheritdoc/>
        public Task<PartyPromoteLeaderResponse> PartyPromoteLeaderAsync(WsPartyPromoteLeaderRequest req, CancellationToken ct = default)
            => inner.PartyPromoteLeaderAsync(req, ct);
        /// <inheritdoc/>
        public Task<PartyRejectResponse> PartyRejectAsync(WsPartyRejectRequest req, CancellationToken ct = default)
            => inner.PartyRejectAsync(req, ct);
        /// <inheritdoc/>
        public Task<PersonalChatHistoryResponse> PersonalChatHistoryAsync(WsPersonalChatHistoryRequest req, CancellationToken ct = default)
            => inner.PersonalChatHistoryAsync(req, ct);
        /// <inheritdoc/>
        public Task<PersonalChatResponse> PersonalChatAsync(WsPersonalChatRequest req, CancellationToken ct = default)
            => inner.PersonalChatAsync(req, ct);
        /// <inheritdoc/>
        public Task<RefreshTokenResponse> RefreshTokenAsync(WsRefreshTokenRequest req, CancellationToken ct = default)
            => inner.RefreshTokenAsync(req, ct);
        /// <inheritdoc/>
        public Task<RejectFriendsResponse> RejectFriendsAsync(WsRejectFriendsRequest req, CancellationToken ct = default)
            => inner.RejectFriendsAsync(req, ct);
        /// <inheritdoc/>
        public Task<RequestFriendsResponse> RequestFriendsAsync(WsRequestFriendsRequest req, CancellationToken ct = default)
            => inner.RequestFriendsAsync(req, ct);
        /// <inheritdoc/>
        public Task<SendChannelChatResponse> SendChannelChatAsync(WsSendChannelChatRequest req, CancellationToken ct = default)
            => inner.SendChannelChatAsync(req, ct);
        /// <inheritdoc/>
        public Task<SetReadyConsentResponse> SetReadyConsentAsync(WsSetReadyConsentRequest req, CancellationToken ct = default)
            => inner.SetReadyConsentAsync(req, ct);
        /// <inheritdoc/>
        public Task<SetSessionAttributeResponse> SetSessionAttributeAsync(WsSetSessionAttributeRequest req, CancellationToken ct = default)
            => inner.SetSessionAttributeAsync(req, ct);
        /// <inheritdoc/>
        public Task<SetUserStatusResponse> SetUserStatusAsync(WsSetUserStatusRequest req, CancellationToken ct = default)
            => inner.SetUserStatusAsync(req, ct);
        /// <inheritdoc/>
        public Task<StartMatchmakingResponse> StartMatchmakingAsync(WsStartMatchmakingRequest req, CancellationToken ct = default)
            => inner.StartMatchmakingAsync(req, ct);
        /// <inheritdoc/>
        public Task<UnblockPlayerResponse> UnblockPlayerAsync(WsUnblockPlayerRequest req, CancellationToken ct = default)
            => inner.UnblockPlayerAsync(req, ct);
        /// <inheritdoc/>
        public Task<UnfriendResponse> UnfriendAsync(WsUnfriendRequest req, CancellationToken ct = default)
            => inner.UnfriendAsync(req, ct);
        /// <inheritdoc/>
        public Task<UserMetricResponse> UserMetricAsync(CancellationToken ct = default)
            => inner.UserMetricAsync(ct);
    }
}

namespace AccelByte.SDK
{
    /// <summary>Extension method that exposes the managed Lobby WebSocket service on <see cref="AccelByteInstance"/>.</summary>
    public static class LobbyExtensions
    {
        /// <summary>
        /// Managed Lobby WebSocket service, created and cached on the first call (idempotent).
        /// <paramref name="socket"/> and <paramref name="policy"/> are honoured on the first call only.
        /// The SDK never connects automatically: call <c>ConnectAsync()</c>.
        /// </summary>
        /// <param name="sdk">The SDK instance that owns the service.</param>
        /// <param name="socket">Optional custom transport; used on the first call only.</param>
        /// <param name="policy">Optional reconnect policy; used on the first call only.</param>
        /// <returns>The cached Lobby service of this instance.</returns>
        public static AccelByte.SDK.Services.Lobby.IWsLobbyService GetLobby(this AccelByteInstance sdk, IWebSocketConnection? socket = null, WsReconnectPolicy? policy = null)
        {
            sdk.RegisterService<AccelByte.SDK.Services.Lobby.IWsLobbyService>(
                s => new AccelByte.SDK.Services.Lobby.ManagedLobbyService(sdk, socket, policy));
            return sdk.Get<AccelByte.SDK.Services.Lobby.IWsLobbyService>();
        }
    }
}
