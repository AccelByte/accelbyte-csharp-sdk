// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.



using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using AccelByte.SDK.WsUtil;

namespace AccelByte.SDK.Services.Lobby
{
    /// <summary>
    /// Manages the WebSocket connection to AccelByte Lobby.
    /// Wire format: AwesomeFormat (text key-value framing).
    /// </summary>
    public class LobbyWsService : IAccelByteManagedService
    {
        private readonly AccelByteInstance    sdk;
        private readonly IWebSocketConnection conn;
        private readonly AwesomeIdGen         idGen = new AwesomeIdGen();
        private readonly object               pendingLock = new object();
        private readonly Dictionary<long, TaskCompletionSource<AwesomeMessage>> pending
            = new Dictionary<long, TaskCompletionSource<AwesomeMessage>>();

        private readonly object sessionLock = new object();
        private string sessionId;

        private static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(10);

        // ── Lifecycle buses ────────────────────────────────────────────────────
        public EventBus<Unit>     OnConnect    { get; } = new EventBus<Unit>();
        public EventBus<Unit>     OnDisconnect { get; } = new EventBus<Unit>();

        // ── Notification buses ─────────────────────────────────────────────────
        public EventBus<Expected<AcceptFriendsNotif>> OnAcceptFriendsNotif { get; } = new EventBus<Expected<AcceptFriendsNotif>>();
        public EventBus<Expected<BlockPlayerNotif>> OnBlockPlayerNotif { get; } = new EventBus<Expected<BlockPlayerNotif>>();
        public EventBus<Expected<CancelFriendsNotif>> OnCancelFriendsNotif { get; } = new EventBus<Expected<CancelFriendsNotif>>();
        public EventBus<Expected<ChannelChatNotif>> OnChannelChatNotif { get; } = new EventBus<Expected<ChannelChatNotif>>();
        public EventBus<Expected<ConnectNotif>> OnConnectNotif { get; } = new EventBus<Expected<ConnectNotif>>();
        public EventBus<Expected<DisconnectNotif>> OnDisconnectNotif { get; } = new EventBus<Expected<DisconnectNotif>>();
        public EventBus<Expected<DsNotif>> OnDsNotif { get; } = new EventBus<Expected<DsNotif>>();
        public EventBus<Expected<ErrorNotif>> OnErrorNotif { get; } = new EventBus<Expected<ErrorNotif>>();
        public EventBus<Expected<Heartbeat>> OnHeartbeat { get; } = new EventBus<Expected<Heartbeat>>();
        public EventBus<Expected<MatchmakingNotif>> OnMatchmakingNotif { get; } = new EventBus<Expected<MatchmakingNotif>>();
        public EventBus<Expected<MessageNotif>> OnMessageNotif { get; } = new EventBus<Expected<MessageNotif>>();
        public EventBus<Expected<MessageSessionNotif>> OnMessageSessionNotif { get; } = new EventBus<Expected<MessageSessionNotif>>();
        public EventBus<Expected<PartyChatNotif>> OnPartyChatNotif { get; } = new EventBus<Expected<PartyChatNotif>>();
        public EventBus<Expected<PartyConnectNotif>> OnPartyConnectNotif { get; } = new EventBus<Expected<PartyConnectNotif>>();
        public EventBus<Expected<PartyDataUpdateNotif>> OnPartyDataUpdateNotif { get; } = new EventBus<Expected<PartyDataUpdateNotif>>();
        public EventBus<Expected<PartyDisconnectNotif>> OnPartyDisconnectNotif { get; } = new EventBus<Expected<PartyDisconnectNotif>>();
        public EventBus<Expected<PartyGetInvitedNotif>> OnPartyGetInvitedNotif { get; } = new EventBus<Expected<PartyGetInvitedNotif>>();
        public EventBus<Expected<PartyInviteNotif>> OnPartyInviteNotif { get; } = new EventBus<Expected<PartyInviteNotif>>();
        public EventBus<Expected<PartyJoinNotif>> OnPartyJoinNotif { get; } = new EventBus<Expected<PartyJoinNotif>>();
        public EventBus<Expected<PartyKickNotif>> OnPartyKickNotif { get; } = new EventBus<Expected<PartyKickNotif>>();
        public EventBus<Expected<PartyLeaveNotif>> OnPartyLeaveNotif { get; } = new EventBus<Expected<PartyLeaveNotif>>();
        public EventBus<Expected<PartyNotif>> OnPartyNotif { get; } = new EventBus<Expected<PartyNotif>>();
        public EventBus<Expected<PartyRejectNotif>> OnPartyRejectNotif { get; } = new EventBus<Expected<PartyRejectNotif>>();
        public EventBus<Expected<PersonalChatNotif>> OnPersonalChatNotif { get; } = new EventBus<Expected<PersonalChatNotif>>();
        public EventBus<Expected<RejectFriendsNotif>> OnRejectFriendsNotif { get; } = new EventBus<Expected<RejectFriendsNotif>>();
        public EventBus<Expected<RematchmakingNotif>> OnRematchmakingNotif { get; } = new EventBus<Expected<RematchmakingNotif>>();
        public EventBus<Expected<RequestFriendsNotif>> OnRequestFriendsNotif { get; } = new EventBus<Expected<RequestFriendsNotif>>();
        public EventBus<Expected<SetReadyConsentNotif>> OnSetReadyConsentNotif { get; } = new EventBus<Expected<SetReadyConsentNotif>>();
        public EventBus<Expected<SetRejectConsentNotif>> OnSetRejectConsentNotif { get; } = new EventBus<Expected<SetRejectConsentNotif>>();
        public EventBus<Expected<ShutdownNotif>> OnShutdownNotif { get; } = new EventBus<Expected<ShutdownNotif>>();
        public EventBus<Expected<SignalingP2PNotif>> OnSignalingP2PNotif { get; } = new EventBus<Expected<SignalingP2PNotif>>();
        public EventBus<Expected<SystemComponentsStatus>> OnSystemComponentsStatus { get; } = new EventBus<Expected<SystemComponentsStatus>>();
        public EventBus<Expected<UnblockPlayerNotif>> OnUnblockPlayerNotif { get; } = new EventBus<Expected<UnblockPlayerNotif>>();
        public EventBus<Expected<UnfriendNotif>> OnUnfriendNotif { get; } = new EventBus<Expected<UnfriendNotif>>();
        public EventBus<Expected<UserBannedNotification>> OnUserBannedNotification { get; } = new EventBus<Expected<UserBannedNotification>>();
        public EventBus<Expected<UserStatusNotif>> OnUserStatusNotif { get; } = new EventBus<Expected<UserStatusNotif>>();
        public EventBus<Expected<UserUnbannedNotification>> OnUserUnbannedNotification { get; } = new EventBus<Expected<UserUnbannedNotification>>();
        // ── Session V2 notification buses (dispatched from messageSessionNotif) ─
        public EventBus<Expected<SessionV2PartyInvited>> OnSessionV2PartyInvited { get; } = new EventBus<Expected<SessionV2PartyInvited>>();
        public EventBus<Expected<SessionV2PartyJoined>> OnSessionV2PartyJoined { get; } = new EventBus<Expected<SessionV2PartyJoined>>();
        public EventBus<Expected<SessionV2PartyMembersChanged>> OnSessionV2PartyMembersChanged { get; } = new EventBus<Expected<SessionV2PartyMembersChanged>>();
        public EventBus<Expected<SessionV2PartyRejected>> OnSessionV2PartyRejected { get; } = new EventBus<Expected<SessionV2PartyRejected>>();
        public EventBus<Expected<SessionV2PartyCancelled>> OnSessionV2PartyCancelled { get; } = new EventBus<Expected<SessionV2PartyCancelled>>();
        public EventBus<Expected<SessionV2PartyKicked>> OnSessionV2PartyKicked { get; } = new EventBus<Expected<SessionV2PartyKicked>>();
        public EventBus<Expected<SessionV2PartyUpdated>> OnSessionV2PartyUpdated { get; } = new EventBus<Expected<SessionV2PartyUpdated>>();
        public EventBus<Expected<SessionV2GameInvited>> OnSessionV2GameInvited { get; } = new EventBus<Expected<SessionV2GameInvited>>();
        public EventBus<Expected<SessionV2GameJoined>> OnSessionV2GameJoined { get; } = new EventBus<Expected<SessionV2GameJoined>>();
        public EventBus<Expected<SessionV2GameKicked>> OnSessionV2GameKicked { get; } = new EventBus<Expected<SessionV2GameKicked>>();
        public EventBus<Expected<SessionV2GameRejected>> OnSessionV2GameRejected { get; } = new EventBus<Expected<SessionV2GameRejected>>();
        public EventBus<Expected<SessionV2GameMembersChanged>> OnSessionV2GameMembersChanged { get; } = new EventBus<Expected<SessionV2GameMembersChanged>>();
        public EventBus<Expected<SessionV2GameUpdated>> OnSessionV2GameUpdated { get; } = new EventBus<Expected<SessionV2GameUpdated>>();
        public EventBus<Expected<SessionV2GameEnded>> OnSessionV2GameEnded { get; } = new EventBus<Expected<SessionV2GameEnded>>();

        public LobbyWsService(AccelByteInstance sdkInstance, IWebSocketConnection wsConn)
        {
            sdk  = sdkInstance;
            conn = wsConn;
            conn.AddMessageListener("lobby", msg =>
            {
                if (msg.IsBinary) return;
                Dispatch(msg.Text);
            });
        }

        /// <summary>Creates the service on its own connection (one connection per service). Does not touch the obsolete shared <c>sdk.WebSocket</c>.</summary>
        public static LobbyWsService Create(AccelByteInstance sdkInstance)
            => new LobbyWsService(sdkInstance, new DefaultWebSocketConnection());

        // ── Lifecycle ──────────────────────────────────────────────────────────

        /// <summary>Opens the WebSocket connection with auth and session headers.</summary>
        /// <param name="ct">Cancellation token.</param>
        /// <param name="extraHeaders">
        /// Optional additional headers merged into the WS handshake (e.g. "Entitlement" token).
        /// Caller-supplied values override SDK-built headers with the same key.
        /// </param>
        public async Task ConnectAsync(CancellationToken ct = default, Dictionary<string, string> extraHeaders = null)
        {
            string token = await sdk.Credentials.GetValidTokenAsync(ct).ConfigureAwait(false);
            var headers = new Dictionary<string, string>
            {
                ["Authorization"] = "Bearer " + token,
            };
            string sid;
            lock (sessionLock) sid = sessionId;
            if (!string.IsNullOrEmpty(sid))
                headers["X-Ab-LobbySessionId"] = sid;
            if (extraHeaders != null)
                foreach (var kv in extraHeaders)
                    headers[kv.Key] = kv.Value;
            string wsUrl = BuildWsUrl("/lobby/");
            await conn.ConnectAsync(wsUrl, headers, ct).ConfigureAwait(false);
            OnConnect.Publish(Unit.Value);
        }

        /// <summary>Performs a graceful WebSocket close.</summary>
        public async Task DisconnectAsync()
        {
            await conn.CloseAsync(default).ConfigureAwait(false);
            OnDisconnect.Publish(Unit.Value);
        }

        /// <summary>Session ID received from the server after connect (if any).</summary>
        public string SessionId { get { lock (sessionLock) return sessionId; } }

        // ── Dispatcher ─────────────────────────────────────────────────────────

        private void Dispatch(string raw)
        {
            AwesomeMessage msg;
            try { msg = AwesomeFormat.Parse(raw); }
            catch (System.Exception ex)
            {
                OnAcceptFriendsNotif.Publish(Expected<AcceptFriendsNotif>.Fail(new WsError(ex.Message)));
                OnBlockPlayerNotif.Publish(Expected<BlockPlayerNotif>.Fail(new WsError(ex.Message)));
                OnCancelFriendsNotif.Publish(Expected<CancelFriendsNotif>.Fail(new WsError(ex.Message)));
                OnChannelChatNotif.Publish(Expected<ChannelChatNotif>.Fail(new WsError(ex.Message)));
                OnConnectNotif.Publish(Expected<ConnectNotif>.Fail(new WsError(ex.Message)));
                OnDisconnectNotif.Publish(Expected<DisconnectNotif>.Fail(new WsError(ex.Message)));
                OnDsNotif.Publish(Expected<DsNotif>.Fail(new WsError(ex.Message)));
                OnErrorNotif.Publish(Expected<ErrorNotif>.Fail(new WsError(ex.Message)));
                OnHeartbeat.Publish(Expected<Heartbeat>.Fail(new WsError(ex.Message)));
                OnMatchmakingNotif.Publish(Expected<MatchmakingNotif>.Fail(new WsError(ex.Message)));
                OnMessageNotif.Publish(Expected<MessageNotif>.Fail(new WsError(ex.Message)));
                OnMessageSessionNotif.Publish(Expected<MessageSessionNotif>.Fail(new WsError(ex.Message)));
                OnPartyChatNotif.Publish(Expected<PartyChatNotif>.Fail(new WsError(ex.Message)));
                OnPartyConnectNotif.Publish(Expected<PartyConnectNotif>.Fail(new WsError(ex.Message)));
                OnPartyDataUpdateNotif.Publish(Expected<PartyDataUpdateNotif>.Fail(new WsError(ex.Message)));
                OnPartyDisconnectNotif.Publish(Expected<PartyDisconnectNotif>.Fail(new WsError(ex.Message)));
                OnPartyGetInvitedNotif.Publish(Expected<PartyGetInvitedNotif>.Fail(new WsError(ex.Message)));
                OnPartyInviteNotif.Publish(Expected<PartyInviteNotif>.Fail(new WsError(ex.Message)));
                OnPartyJoinNotif.Publish(Expected<PartyJoinNotif>.Fail(new WsError(ex.Message)));
                OnPartyKickNotif.Publish(Expected<PartyKickNotif>.Fail(new WsError(ex.Message)));
                OnPartyLeaveNotif.Publish(Expected<PartyLeaveNotif>.Fail(new WsError(ex.Message)));
                OnPartyNotif.Publish(Expected<PartyNotif>.Fail(new WsError(ex.Message)));
                OnPartyRejectNotif.Publish(Expected<PartyRejectNotif>.Fail(new WsError(ex.Message)));
                OnPersonalChatNotif.Publish(Expected<PersonalChatNotif>.Fail(new WsError(ex.Message)));
                OnRejectFriendsNotif.Publish(Expected<RejectFriendsNotif>.Fail(new WsError(ex.Message)));
                OnRematchmakingNotif.Publish(Expected<RematchmakingNotif>.Fail(new WsError(ex.Message)));
                OnRequestFriendsNotif.Publish(Expected<RequestFriendsNotif>.Fail(new WsError(ex.Message)));
                OnSetReadyConsentNotif.Publish(Expected<SetReadyConsentNotif>.Fail(new WsError(ex.Message)));
                OnSetRejectConsentNotif.Publish(Expected<SetRejectConsentNotif>.Fail(new WsError(ex.Message)));
                OnShutdownNotif.Publish(Expected<ShutdownNotif>.Fail(new WsError(ex.Message)));
                OnSignalingP2PNotif.Publish(Expected<SignalingP2PNotif>.Fail(new WsError(ex.Message)));
                OnSystemComponentsStatus.Publish(Expected<SystemComponentsStatus>.Fail(new WsError(ex.Message)));
                OnUnblockPlayerNotif.Publish(Expected<UnblockPlayerNotif>.Fail(new WsError(ex.Message)));
                OnUnfriendNotif.Publish(Expected<UnfriendNotif>.Fail(new WsError(ex.Message)));
                OnUserBannedNotification.Publish(Expected<UserBannedNotification>.Fail(new WsError(ex.Message)));
                OnUserStatusNotif.Publish(Expected<UserStatusNotif>.Fail(new WsError(ex.Message)));
                OnUserUnbannedNotification.Publish(Expected<UserUnbannedNotification>.Fail(new WsError(ex.Message)));
                return;
            }

            // Route to pending TCS if this is a response.
            if (msg.Id >= 0)
            {
                TaskCompletionSource<AwesomeMessage> tcs;
                lock (pendingLock) pending.TryGetValue(msg.Id, out tcs);
                if (tcs != null) { tcs.TrySetResult(msg); return; }
            }

            // Server-pushed notification — dispatch by type string.
            switch (msg.Type)
            {
case "acceptFriendsNotif":
                    OnAcceptFriendsNotif.Publish(Expected<AcceptFriendsNotif>.Ok(ParseAwesomeFields<AcceptFriendsNotif>(msg.Fields)));
                    break;
case "blockPlayerNotif":
                    OnBlockPlayerNotif.Publish(Expected<BlockPlayerNotif>.Ok(ParseAwesomeFields<BlockPlayerNotif>(msg.Fields)));
                    break;
case "cancelFriendsNotif":
                    OnCancelFriendsNotif.Publish(Expected<CancelFriendsNotif>.Ok(ParseAwesomeFields<CancelFriendsNotif>(msg.Fields)));
                    break;
case "channelChatNotif":
                    OnChannelChatNotif.Publish(Expected<ChannelChatNotif>.Ok(ParseAwesomeFields<ChannelChatNotif>(msg.Fields)));
                    break;
case "connectNotif":
                    var notif5 = ParseAwesomeFields<ConnectNotif>(msg.Fields);
                    if (!string.IsNullOrEmpty(notif5.LobbySessionID))
                        lock (sessionLock) sessionId = notif5.LobbySessionID;
                    OnConnectNotif.Publish(Expected<ConnectNotif>.Ok(notif5));
                    break;
case "disconnectNotif":
                    OnDisconnectNotif.Publish(Expected<DisconnectNotif>.Ok(ParseAwesomeFields<DisconnectNotif>(msg.Fields)));
                    break;
case "dsNotif":
                    OnDsNotif.Publish(Expected<DsNotif>.Ok(new DsNotif
                    {
                        AlternateIPs = AwesomeFormat.DecodeArray(msg.Fields.GetValueOrDefault("alternateIPs")),
                        CustomAttribute = msg.Fields.GetValueOrDefault("customAttribute"),
                        Deployment = msg.Fields.GetValueOrDefault("deployment"),
                        ServerVersion = msg.Fields.GetValueOrDefault("serverVersion"),
                        ImageVersion = msg.Fields.GetValueOrDefault("imageVersion"),
                        Ip = msg.Fields.GetValueOrDefault("ip"),
                        IsOK = bool.TryParse(msg.Fields.GetValueOrDefault("isOK"), out var IsOKOut) ? (bool?)IsOKOut : null,
                        IsOverrideGameVersion = bool.TryParse(msg.Fields.GetValueOrDefault("isOverrideGameVersion"), out var IsOverrideGameVersionOut) ? (bool?)IsOverrideGameVersionOut : null,
                        LastUpdate = msg.Fields.GetValueOrDefault("lastUpdate"),
                        MatchId = msg.Fields.GetValueOrDefault("matchId"),
                        Message = msg.Fields.GetValueOrDefault("message"),
                        Namespace = msg.Fields.GetValueOrDefault("namespace"),
                        PodName = msg.Fields.GetValueOrDefault("podName"),
                        Port = long.TryParse(msg.Fields.GetValueOrDefault("port"), out var PortOut) ? (long?)PortOut : null,
                        Ports = AwesomeFormat.DecodeDict<Dictionary<string, long>>(msg.Fields.GetValueOrDefault("ports")),
                        Protocol = msg.Fields.GetValueOrDefault("protocol"),
                        Provider = msg.Fields.GetValueOrDefault("provider"),
                        Region = msg.Fields.GetValueOrDefault("region"),
                        SessionId = msg.Fields.GetValueOrDefault("sessionId"),
                        Status = msg.Fields.GetValueOrDefault("status"),
                    }));
                    break;
case "errorNotif":
                    OnErrorNotif.Publish(Expected<ErrorNotif>.Ok(ParseAwesomeFields<ErrorNotif>(msg.Fields)));
                    break;
case "heartbeat":
                    OnHeartbeat.Publish(Expected<Heartbeat>.Ok(ParseAwesomeFields<Heartbeat>(msg.Fields)));
                    break;
case "matchmakingNotif":
                    OnMatchmakingNotif.Publish(Expected<MatchmakingNotif>.Ok(new MatchmakingNotif
                    {
                        CounterPartyMember = AwesomeFormat.DecodeArray(msg.Fields.GetValueOrDefault("counterPartyMember")),
                        MatchId = msg.Fields.GetValueOrDefault("matchId"),
                        Message = msg.Fields.GetValueOrDefault("message"),
                        PartyMember = AwesomeFormat.DecodeArray(msg.Fields.GetValueOrDefault("partyMember")),
                        Duration = long.TryParse(msg.Fields.GetValueOrDefault("duration"), out var DurationOut) ? (long?)DurationOut : null,
                        Status = msg.Fields.GetValueOrDefault("status"),
                        TicketId = msg.Fields.GetValueOrDefault("ticketId"),
                        GameMode = msg.Fields.GetValueOrDefault("gameMode"),
                        Deployment = msg.Fields.GetValueOrDefault("deployment"),
                        ClientVersion = msg.Fields.GetValueOrDefault("clientVersion"),
                        Joinable = bool.TryParse(msg.Fields.GetValueOrDefault("joinable"), out var JoinableOut) ? (bool?)JoinableOut : null,
                        MatchingAllies = AwesomeFormat.DecodeDict<Dictionary<string, object>>(msg.Fields.GetValueOrDefault("matchingAllies")),
                        Region = msg.Fields.GetValueOrDefault("region"),
                        ErrorCode = long.TryParse(msg.Fields.GetValueOrDefault("errorCode"), out var ErrorCodeOut) ? (long?)ErrorCodeOut : null,
                    }));
                    break;
case "messageNotif":
                    OnMessageNotif.Publish(Expected<MessageNotif>.Ok(ParseAwesomeFields<MessageNotif>(msg.Fields)));
                    break;
case "messageSessionNotif":
                    var msn12 = ParseAwesomeFields<MessageSessionNotif>(msg.Fields);
                    OnMessageSessionNotif.Publish(Expected<MessageSessionNotif>.Ok(msn12));
                    DispatchSessionV2Notif(msn12);
                    break;
case "partyChatNotif":
                    OnPartyChatNotif.Publish(Expected<PartyChatNotif>.Ok(ParseAwesomeFields<PartyChatNotif>(msg.Fields)));
                    break;
case "partyConnectNotif":
                    OnPartyConnectNotif.Publish(Expected<PartyConnectNotif>.Ok(ParseAwesomeFields<PartyConnectNotif>(msg.Fields)));
                    break;
case "partyDataUpdateNotif":
                    OnPartyDataUpdateNotif.Publish(Expected<PartyDataUpdateNotif>.Ok(new PartyDataUpdateNotif
                    {
                        CustomAttribute = AwesomeFormat.DecodeDict<Dictionary<string, object>>(msg.Fields.GetValueOrDefault("custom_attribute")),
                        Invitees = AwesomeFormat.DecodeArray(msg.Fields.GetValueOrDefault("invitees")),
                        Leader = msg.Fields.GetValueOrDefault("leader"),
                        Members = AwesomeFormat.DecodeArray(msg.Fields.GetValueOrDefault("members")),
                        Namespace = msg.Fields.GetValueOrDefault("namespace"),
                        PartyId = msg.Fields.GetValueOrDefault("partyId"),
                        UpdatedAt = long.TryParse(msg.Fields.GetValueOrDefault("updatedAt"), out var UpdatedAtOut) ? (long?)UpdatedAtOut : null,
                    }));
                    break;
case "partyDisconnectNotif":
                    OnPartyDisconnectNotif.Publish(Expected<PartyDisconnectNotif>.Ok(ParseAwesomeFields<PartyDisconnectNotif>(msg.Fields)));
                    break;
case "partyGetInvitedNotif":
                    OnPartyGetInvitedNotif.Publish(Expected<PartyGetInvitedNotif>.Ok(ParseAwesomeFields<PartyGetInvitedNotif>(msg.Fields)));
                    break;
case "partyInviteNotif":
                    OnPartyInviteNotif.Publish(Expected<PartyInviteNotif>.Ok(ParseAwesomeFields<PartyInviteNotif>(msg.Fields)));
                    break;
case "partyJoinNotif":
                    OnPartyJoinNotif.Publish(Expected<PartyJoinNotif>.Ok(ParseAwesomeFields<PartyJoinNotif>(msg.Fields)));
                    break;
case "partyKickNotif":
                    OnPartyKickNotif.Publish(Expected<PartyKickNotif>.Ok(ParseAwesomeFields<PartyKickNotif>(msg.Fields)));
                    break;
case "partyLeaveNotif":
                    OnPartyLeaveNotif.Publish(Expected<PartyLeaveNotif>.Ok(ParseAwesomeFields<PartyLeaveNotif>(msg.Fields)));
                    break;
case "partyNotif":
                    OnPartyNotif.Publish(Expected<PartyNotif>.Ok(ParseAwesomeFields<PartyNotif>(msg.Fields)));
                    break;
case "partyRejectNotif":
                    OnPartyRejectNotif.Publish(Expected<PartyRejectNotif>.Ok(ParseAwesomeFields<PartyRejectNotif>(msg.Fields)));
                    break;
case "personalChatNotif":
                    OnPersonalChatNotif.Publish(Expected<PersonalChatNotif>.Ok(ParseAwesomeFields<PersonalChatNotif>(msg.Fields)));
                    break;
case "rejectFriendsNotif":
                    OnRejectFriendsNotif.Publish(Expected<RejectFriendsNotif>.Ok(ParseAwesomeFields<RejectFriendsNotif>(msg.Fields)));
                    break;
case "rematchmakingNotif":
                    OnRematchmakingNotif.Publish(Expected<RematchmakingNotif>.Ok(ParseAwesomeFields<RematchmakingNotif>(msg.Fields)));
                    break;
case "requestFriendsNotif":
                    OnRequestFriendsNotif.Publish(Expected<RequestFriendsNotif>.Ok(ParseAwesomeFields<RequestFriendsNotif>(msg.Fields)));
                    break;
case "setReadyConsentNotif":
                    OnSetReadyConsentNotif.Publish(Expected<SetReadyConsentNotif>.Ok(ParseAwesomeFields<SetReadyConsentNotif>(msg.Fields)));
                    break;
case "setRejectConsentNotif":
                    OnSetRejectConsentNotif.Publish(Expected<SetRejectConsentNotif>.Ok(ParseAwesomeFields<SetRejectConsentNotif>(msg.Fields)));
                    break;
case "shutdownNotif":
                    OnShutdownNotif.Publish(Expected<ShutdownNotif>.Ok(ParseAwesomeFields<ShutdownNotif>(msg.Fields)));
                    break;
case "signalingP2PNotif":
                    OnSignalingP2PNotif.Publish(Expected<SignalingP2PNotif>.Ok(ParseAwesomeFields<SignalingP2PNotif>(msg.Fields)));
                    break;
case "systemComponentsStatus":
                    OnSystemComponentsStatus.Publish(Expected<SystemComponentsStatus>.Ok(ParseAwesomeFields<SystemComponentsStatus>(msg.Fields)));
                    break;
case "unblockPlayerNotif":
                    OnUnblockPlayerNotif.Publish(Expected<UnblockPlayerNotif>.Ok(ParseAwesomeFields<UnblockPlayerNotif>(msg.Fields)));
                    break;
case "unfriendNotif":
                    OnUnfriendNotif.Publish(Expected<UnfriendNotif>.Ok(ParseAwesomeFields<UnfriendNotif>(msg.Fields)));
                    break;
case "userBannedNotification":
                    OnUserBannedNotification.Publish(Expected<UserBannedNotification>.Ok(ParseAwesomeFields<UserBannedNotification>(msg.Fields)));
                    break;
case "userStatusNotif":
                    OnUserStatusNotif.Publish(Expected<UserStatusNotif>.Ok(ParseAwesomeFields<UserStatusNotif>(msg.Fields)));
                    break;
case "userUnbannedNotification":
                    OnUserUnbannedNotification.Publish(Expected<UserUnbannedNotification>.Ok(ParseAwesomeFields<UserUnbannedNotification>(msg.Fields)));
                    break;
                default:
                    sdk.Debugger.Warn($"[LobbyWs] unknown message type: {msg.Type}");
                    break;
            }
        }

        // ── Session V2 secondary dispatcher ───────────────────────────────────

        private void DispatchSessionV2Notif(MessageSessionNotif envelope)
        {
            var raw = envelope.Payload;
            if (string.IsNullOrEmpty(raw) || raw == "empty") return;

            string payload;
            try
            {
                var padded = raw.PadRight(raw.Length + (4 - raw.Length % 4) % 4, '=');
                payload = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(padded));
            }
            catch { payload = raw; }

            switch (envelope.Topic)
            {
                case "OnPartyInvited":
                    try
                    {
                        OnSessionV2PartyInvited.Publish(Expected<SessionV2PartyInvited>.Ok(JsonConvert.DeserializeObject<SessionV2PartyInvited>(payload)));
                    }
                    catch (Exception ex)
                    {
                        OnSessionV2PartyInvited.Publish(Expected<SessionV2PartyInvited>.Fail(new WsError(ex.Message)));
                    }
                    break;
                case "OnPartyJoined":
                    try
                    {
                        OnSessionV2PartyJoined.Publish(Expected<SessionV2PartyJoined>.Ok(JsonConvert.DeserializeObject<SessionV2PartyJoined>(payload)));
                    }
                    catch (Exception ex)
                    {
                        OnSessionV2PartyJoined.Publish(Expected<SessionV2PartyJoined>.Fail(new WsError(ex.Message)));
                    }
                    break;
                case "OnPartyMembersChanged":
                    try
                    {
                        OnSessionV2PartyMembersChanged.Publish(Expected<SessionV2PartyMembersChanged>.Ok(JsonConvert.DeserializeObject<SessionV2PartyMembersChanged>(payload)));
                    }
                    catch (Exception ex)
                    {
                        OnSessionV2PartyMembersChanged.Publish(Expected<SessionV2PartyMembersChanged>.Fail(new WsError(ex.Message)));
                    }
                    break;
                case "OnPartyRejected":
                    try
                    {
                        OnSessionV2PartyRejected.Publish(Expected<SessionV2PartyRejected>.Ok(JsonConvert.DeserializeObject<SessionV2PartyRejected>(payload)));
                    }
                    catch (Exception ex)
                    {
                        OnSessionV2PartyRejected.Publish(Expected<SessionV2PartyRejected>.Fail(new WsError(ex.Message)));
                    }
                    break;
                case "OnPartyCancelled":
                    try
                    {
                        OnSessionV2PartyCancelled.Publish(Expected<SessionV2PartyCancelled>.Ok(JsonConvert.DeserializeObject<SessionV2PartyCancelled>(payload)));
                    }
                    catch (Exception ex)
                    {
                        OnSessionV2PartyCancelled.Publish(Expected<SessionV2PartyCancelled>.Fail(new WsError(ex.Message)));
                    }
                    break;
                case "OnPartyKicked":
                    try
                    {
                        OnSessionV2PartyKicked.Publish(Expected<SessionV2PartyKicked>.Ok(JsonConvert.DeserializeObject<SessionV2PartyKicked>(payload)));
                    }
                    catch (Exception ex)
                    {
                        OnSessionV2PartyKicked.Publish(Expected<SessionV2PartyKicked>.Fail(new WsError(ex.Message)));
                    }
                    break;
                case "OnPartyUpdated":
                    try
                    {
                        OnSessionV2PartyUpdated.Publish(Expected<SessionV2PartyUpdated>.Ok(JsonConvert.DeserializeObject<SessionV2PartyUpdated>(payload)));
                    }
                    catch (Exception ex)
                    {
                        OnSessionV2PartyUpdated.Publish(Expected<SessionV2PartyUpdated>.Fail(new WsError(ex.Message)));
                    }
                    break;
                case "OnSessionInvited":
                    try
                    {
                        OnSessionV2GameInvited.Publish(Expected<SessionV2GameInvited>.Ok(JsonConvert.DeserializeObject<SessionV2GameInvited>(payload)));
                    }
                    catch (Exception ex)
                    {
                        OnSessionV2GameInvited.Publish(Expected<SessionV2GameInvited>.Fail(new WsError(ex.Message)));
                    }
                    break;
                case "OnSessionJoined":
                    try
                    {
                        OnSessionV2GameJoined.Publish(Expected<SessionV2GameJoined>.Ok(JsonConvert.DeserializeObject<SessionV2GameJoined>(payload)));
                    }
                    catch (Exception ex)
                    {
                        OnSessionV2GameJoined.Publish(Expected<SessionV2GameJoined>.Fail(new WsError(ex.Message)));
                    }
                    break;
                case "OnSessionKicked":
                    try
                    {
                        OnSessionV2GameKicked.Publish(Expected<SessionV2GameKicked>.Ok(JsonConvert.DeserializeObject<SessionV2GameKicked>(payload)));
                    }
                    catch (Exception ex)
                    {
                        OnSessionV2GameKicked.Publish(Expected<SessionV2GameKicked>.Fail(new WsError(ex.Message)));
                    }
                    break;
                case "OnSessionRejected":
                    try
                    {
                        OnSessionV2GameRejected.Publish(Expected<SessionV2GameRejected>.Ok(JsonConvert.DeserializeObject<SessionV2GameRejected>(payload)));
                    }
                    catch (Exception ex)
                    {
                        OnSessionV2GameRejected.Publish(Expected<SessionV2GameRejected>.Fail(new WsError(ex.Message)));
                    }
                    break;
                case "OnSessionMembersChanged":
                    try
                    {
                        OnSessionV2GameMembersChanged.Publish(Expected<SessionV2GameMembersChanged>.Ok(JsonConvert.DeserializeObject<SessionV2GameMembersChanged>(payload)));
                    }
                    catch (Exception ex)
                    {
                        OnSessionV2GameMembersChanged.Publish(Expected<SessionV2GameMembersChanged>.Fail(new WsError(ex.Message)));
                    }
                    break;
                case "OnGameSessionUpdated":
                    try
                    {
                        OnSessionV2GameUpdated.Publish(Expected<SessionV2GameUpdated>.Ok(JsonConvert.DeserializeObject<SessionV2GameUpdated>(payload)));
                    }
                    catch (Exception ex)
                    {
                        OnSessionV2GameUpdated.Publish(Expected<SessionV2GameUpdated>.Fail(new WsError(ex.Message)));
                    }
                    break;
                case "OnSessionEnded":
                    try
                    {
                        OnSessionV2GameEnded.Publish(Expected<SessionV2GameEnded>.Ok(JsonConvert.DeserializeObject<SessionV2GameEnded>(payload)));
                    }
                    catch (Exception ex)
                    {
                        OnSessionV2GameEnded.Publish(Expected<SessionV2GameEnded>.Fail(new WsError(ex.Message)));
                    }
                    break;
                default:
                    sdk.Debugger.Warn($"[LobbyWs] DispatchSessionV2Notif unknown topic={envelope.Topic}");
                    break;
            }
        }
        // ── Send helper (AwesomeFormat) ────────────────────────────────────────

        private async Task<AwesomeMessage> SendRequestAsync(
            string msgType, Dictionary<string, string> fields, CancellationToken ct = default)
        {
            long id  = idGen.Next();
            var  tcs = new TaskCompletionSource<AwesomeMessage>(TaskCreationOptions.RunContinuationsAsynchronously);
            lock (pendingLock) pending[id] = tcs;
            try
            {
                string raw = AwesomeFormat.Encode(msgType, id, fields);
                await conn.SendAsync(raw, ct).ConfigureAwait(false);
                using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
                cts.CancelAfter(DefaultTimeout);
                cts.Token.Register(() => tcs.TrySetCanceled());
                return await tcs.Task.ConfigureAwait(false);
            }
            finally { lock (pendingLock) pending.Remove(id); }
        }

        private static T ParseAwesomeFields<T>(Dictionary<string, string> fields) where T : new()
            => JsonConvert.DeserializeObject<T>(JsonConvert.SerializeObject(fields)) ?? new T();

        // ── Request methods ────────────────────────────────────────────────────


        // ---- Friends ----

        public async Task<AcceptFriendsResponse> AcceptFriendsAsync(WsAcceptFriendsRequest req, CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.AcceptFriendsRequest,
                new Dictionary<string, string>
                {
                    ["friendId"] = req.FriendId ?? "",
                }, ct).ConfigureAwait(false);
            return new AcceptFriendsResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
                FriendId = msg.Fields.GetValueOrDefault("friendId"),
            };
        }


        // ---- Friends ----

        public async Task<BlockPlayerResponse> BlockPlayerAsync(WsBlockPlayerRequest req, CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.BlockPlayerRequest,
                new Dictionary<string, string>
                {
                    ["blockedUserId"] = req.BlockedUserId ?? "",
                    ["namespace"] = req.Namespace ?? "",
                }, ct).ConfigureAwait(false);
            return new BlockPlayerResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
                BlockedUserId = msg.Fields.GetValueOrDefault("blockedUserId"),
                Namespace = msg.Fields.GetValueOrDefault("namespace"),
            };
        }


        // ---- Friends ----

        public async Task<CancelFriendsResponse> CancelFriendsAsync(WsCancelFriendsRequest req, CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.CancelFriendsRequest,
                new Dictionary<string, string>
                {
                    ["friendId"] = req.FriendId ?? "",
                }, ct).ConfigureAwait(false);
            return new CancelFriendsResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
                FriendId = msg.Fields.GetValueOrDefault("friendId"),
            };
        }


        // ---- Matchmaking ----

        public async Task<CancelMatchmakingResponse> CancelMatchmakingAsync(WsCancelMatchmakingRequest req, CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.CancelMatchmakingRequest,
                new Dictionary<string, string>
                {
                    ["gameMode"] = req.GameMode ?? "",
                    ["isTempParty"] = req.IsTempParty.ToString().ToLowerInvariant(),
                }, ct).ConfigureAwait(false);
            return new CancelMatchmakingResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
                TicketId = msg.Fields.GetValueOrDefault("ticketId"),
            };
        }


        // ---- Matchmaking ----

        public async Task<ChangeRegionResponse> ChangeRegionAsync(WsChangeRegionRequest req, CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.ChangeRegionRequest,
                new Dictionary<string, string>
                {
                    ["region"] = req.Region ?? "",
                }, ct).ConfigureAwait(false);
            return new ChangeRegionResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
            };
        }


        // ---- Matchmaking ----

        public async Task<ClearMatchmakingResponse> ClearPartyMatchmakingAsync(WsClearPartyMatchmakingRequest req, CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.ClearPartyMatchmakingRequest,
                new Dictionary<string, string>
                {
                    ["partyID"] = req.PartyID ?? "",
                }, ct).ConfigureAwait(false);
            return new ClearMatchmakingResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
            };
        }


        // ---- DSM ----

        public async Task<CreateDSResponse> CreateDSAsync(WsCreateDSRequest req, CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.CreateDSRequest,
                new Dictionary<string, string>
                {
                    ["matchId"] = req.MatchId ?? "",
                    ["gameMode"] = req.GameMode ?? "",
                    ["serverName"] = req.ServerName ?? "",
                    ["clientVersion"] = req.ClientVersion ?? "",
                    ["region"] = req.Region ?? "",
                    ["deployment"] = req.Deployment ?? "",
                }, ct).ConfigureAwait(false);
            return new CreateDSResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
            };
        }


        // ---- Presence ----

        public async Task<FriendsStatusResponse> FriendsStatusAsync(CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.FriendsStatusRequest,
                null, ct).ConfigureAwait(false);
            return new FriendsStatusResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
                Activity = AwesomeFormat.DecodeArray(msg.Fields.GetValueOrDefault("activity")),
                Availability = AwesomeFormat.DecodeArray(msg.Fields.GetValueOrDefault("availability")),
                FriendsId = AwesomeFormat.DecodeArray(msg.Fields.GetValueOrDefault("friendsId")),
                Platform = AwesomeFormat.DecodeArray(msg.Fields.GetValueOrDefault("platform")),
                LastSeenAt = AwesomeFormat.DecodeArray(msg.Fields.GetValueOrDefault("lastSeenAt")),
            };
        }


        // ---- Session Attribute ----

        public async Task<GetAllSessionAttributeResponse> GetAllSessionAttributeAsync(CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.GetAllSessionAttributeRequest,
                null, ct).ConfigureAwait(false);
            return new GetAllSessionAttributeResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
                Attributes = AwesomeFormat.DecodeDict<Dictionary<string, string>>(msg.Fields.GetValueOrDefault("attributes")),
            };
        }


        // ---- Friends ----

        public async Task<GetBlockedPlayerResponse> GetBlockedPlayerAsync(CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.GetBlockedPlayerRequest,
                null, ct).ConfigureAwait(false);
            return new GetBlockedPlayerResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
                BlockedUserIds = AwesomeFormat.DecodeArray(msg.Fields.GetValueOrDefault("blockedUserIds")),
            };
        }


        // ---- Friends ----

        public async Task<GetFriendshipStatusResponse> GetFriendshipStatusAsync(WsGetFriendshipStatusRequest req, CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.GetFriendshipStatusRequest,
                new Dictionary<string, string>
                {
                    ["friendId"] = req.FriendId ?? "",
                }, ct).ConfigureAwait(false);
            return new GetFriendshipStatusResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
                FriendshipStatus = msg.Fields.GetValueOrDefault("friendshipStatus"),
                FriendId = msg.Fields.GetValueOrDefault("friendId"),
            };
        }


        // ---- Session Attribute ----

        public async Task<GetSessionAttributeResponse> GetSessionAttributeAsync(WsGetSessionAttributeRequest req, CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.GetSessionAttributeRequest,
                new Dictionary<string, string>
                {
                    ["key"] = req.Key ?? "",
                }, ct).ConfigureAwait(false);
            return new GetSessionAttributeResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
                Value = msg.Fields.GetValueOrDefault("value"),
            };
        }


        // ---- Channel Chat ----

        public async Task<JoinDefaultChannelResponse> JoinDefaultChannelAsync(CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.JoinDefaultChannelRequest,
                null, ct).ConfigureAwait(false);
            return new JoinDefaultChannelResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
                ChannelSlug = msg.Fields.GetValueOrDefault("channelSlug"),
            };
        }


        // ---- Friends ----

        public async Task<ListIncomingFriendsResponse> ListIncomingFriendsAsync(CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.ListIncomingFriendsRequest,
                null, ct).ConfigureAwait(false);
            return new ListIncomingFriendsResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
                FriendsId = AwesomeFormat.DecodeArray(msg.Fields.GetValueOrDefault("friendsId")),
            };
        }


        // ---- Friends ----

        public async Task<ListIncomingFriendsWithTimeResponse> ListIncomingFriendsWithTimeAsync(CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.ListIncomingFriendsWithTimeRequest,
                null, ct).ConfigureAwait(false);
            return new ListIncomingFriendsWithTimeResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
                Data = AwesomeFormat.DecodeDict<List<object>>(msg.Fields.GetValueOrDefault("data")),
            };
        }


        // ---- Friends ----

        public async Task<ListOfFriendsResponse> ListOfFriendsAsync(CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.ListOfFriendsRequest,
                null, ct).ConfigureAwait(false);
            return new ListOfFriendsResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
                FriendsId = AwesomeFormat.DecodeArray(msg.Fields.GetValueOrDefault("friendsId")),
            };
        }


        // ---- Friends ----

        public async Task<ListOutgoingFriendsResponse> ListOutgoingFriendsAsync(CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.ListOutgoingFriendsRequest,
                null, ct).ConfigureAwait(false);
            return new ListOutgoingFriendsResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
                FriendsId = AwesomeFormat.DecodeArray(msg.Fields.GetValueOrDefault("friendsId")),
            };
        }


        // ---- Friends ----

        public async Task<ListOutgoingFriendsWithTimeResponse> ListOutgoingFriendsWithTimeAsync(CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.ListOutgoingFriendsWithTimeRequest,
                null, ct).ConfigureAwait(false);
            return new ListOutgoingFriendsWithTimeResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
                Data = AwesomeFormat.DecodeDict<List<object>>(msg.Fields.GetValueOrDefault("data")),
            };
        }


        // ---- Notification ----

        public async Task<OfflineNotificationResponse> OfflineNotificationAsync(CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.OfflineNotificationRequest,
                null, ct).ConfigureAwait(false);
            return new OfflineNotificationResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
            };
        }


        // ---- Party ----

        public async Task<PartyChatResponse> PartyChatAsync(WsPartyChatRequest req, CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.PartyChatRequest,
                new Dictionary<string, string>
                {
                    ["from"] = req.From ?? "",
                    ["payload"] = req.Payload ?? "",
                    ["receivedAt"] = req.ReceivedAt.ToString("o"),
                    ["to"] = req.To ?? "",
                }, ct).ConfigureAwait(false);
            return new PartyChatResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
            };
        }


        // ---- Party ----

        public async Task<PartyCreateResponse> PartyCreateAsync(CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.PartyCreateRequest,
                null, ct).ConfigureAwait(false);
            return new PartyCreateResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
                InvitationToken = msg.Fields.GetValueOrDefault("invitationToken"),
                Invitees = AwesomeFormat.DecodeArray(msg.Fields.GetValueOrDefault("invitees")),
                Leader = msg.Fields.GetValueOrDefault("leader"),
                LeaderID = msg.Fields.GetValueOrDefault("leaderID"),
                Members = AwesomeFormat.DecodeArray(msg.Fields.GetValueOrDefault("members")),
                PartyID = msg.Fields.GetValueOrDefault("partyID"),
                PartyCode = msg.Fields.GetValueOrDefault("partyCode"),
            };
        }


        // ---- Party ----

        public async Task<PartyDeleteCodeResponse> PartyDeleteCodeAsync(CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.PartyDeleteCodeRequest,
                null, ct).ConfigureAwait(false);
            return new PartyDeleteCodeResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
            };
        }


        // ---- Party ----

        public async Task<PartyGenerateCodeResponse> PartyGenerateCodeAsync(CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.PartyGenerateCodeRequest,
                null, ct).ConfigureAwait(false);
            return new PartyGenerateCodeResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
                PartyCode = msg.Fields.GetValueOrDefault("partyCode"),
            };
        }


        // ---- Party ----

        public async Task<PartyGetCodeResponse> PartyGetCodeAsync(CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.PartyGetCodeRequest,
                null, ct).ConfigureAwait(false);
            return new PartyGetCodeResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
                PartyCode = msg.Fields.GetValueOrDefault("partyCode"),
            };
        }


        // ---- Party ----

        public async Task<PartyInfoResponse> PartyInfoAsync(CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.PartyInfoRequest,
                null, ct).ConfigureAwait(false);
            return new PartyInfoResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
                CustomAttributes = AwesomeFormat.DecodeDict<Dictionary<string, object>>(msg.Fields.GetValueOrDefault("custom_attributes")),
                InvitationToken = msg.Fields.GetValueOrDefault("invitationToken"),
                Invitees = AwesomeFormat.DecodeArray(msg.Fields.GetValueOrDefault("invitees")),
                Leader = msg.Fields.GetValueOrDefault("leader"),
                LeaderID = msg.Fields.GetValueOrDefault("leaderID"),
                Members = AwesomeFormat.DecodeArray(msg.Fields.GetValueOrDefault("members")),
                PartyID = msg.Fields.GetValueOrDefault("partyID"),
                UpdatedAt = long.TryParse(msg.Fields.GetValueOrDefault("updatedAt"), out var UpdatedAtOut) ? (long?)UpdatedAtOut : null,
            };
        }


        // ---- Party ----

        public async Task<PartyInviteResponse> PartyInviteAsync(WsPartyInviteRequest req, CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.PartyInviteRequest,
                new Dictionary<string, string>
                {
                    ["friendID"] = req.FriendID ?? "",
                }, ct).ConfigureAwait(false);
            return new PartyInviteResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
                InviteeID = msg.Fields.GetValueOrDefault("inviteeID"),
                InviteeIsConnected = bool.TryParse(msg.Fields.GetValueOrDefault("inviteeIsConnected"), out var InviteeIsConnectedOut) ? (bool?)InviteeIsConnectedOut : null,
            };
        }


        // ---- Party ----

        public async Task<PartyJoinResponse> PartyJoinAsync(WsPartyJoinRequest req, CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.PartyJoinRequest,
                new Dictionary<string, string>
                {
                    ["invitationToken"] = req.InvitationToken ?? "",
                    ["partyID"] = req.PartyID ?? "",
                }, ct).ConfigureAwait(false);
            return new PartyJoinResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
                InvitationToken = msg.Fields.GetValueOrDefault("invitationToken"),
                Invitees = AwesomeFormat.DecodeArray(msg.Fields.GetValueOrDefault("invitees")),
                Leader = msg.Fields.GetValueOrDefault("leader"),
                LeaderID = msg.Fields.GetValueOrDefault("leaderID"),
                Members = AwesomeFormat.DecodeArray(msg.Fields.GetValueOrDefault("members")),
                PartyID = msg.Fields.GetValueOrDefault("partyID"),
            };
        }


        // ---- Party ----

        public async Task<PartyJoinViaCodeResponse> PartyJoinViaCodeAsync(WsPartyJoinViaCodeRequest req, CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.PartyJoinViaCodeRequest,
                new Dictionary<string, string>
                {
                    ["partyCode"] = req.PartyCode ?? "",
                }, ct).ConfigureAwait(false);
            return new PartyJoinViaCodeResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
                InvitationToken = msg.Fields.GetValueOrDefault("invitationToken"),
                Invitees = AwesomeFormat.DecodeArray(msg.Fields.GetValueOrDefault("invitees")),
                Leader = msg.Fields.GetValueOrDefault("leader"),
                LeaderID = msg.Fields.GetValueOrDefault("leaderID"),
                Members = AwesomeFormat.DecodeArray(msg.Fields.GetValueOrDefault("members")),
                PartyID = msg.Fields.GetValueOrDefault("partyID"),
            };
        }


        // ---- Party ----

        public async Task<PartyKickResponse> PartyKickAsync(WsPartyKickRequest req, CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.PartyKickRequest,
                new Dictionary<string, string>
                {
                    ["memberID"] = req.MemberID ?? "",
                }, ct).ConfigureAwait(false);
            return new PartyKickResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
                UserID = msg.Fields.GetValueOrDefault("userID"),
            };
        }


        // ---- Party ----

        public async Task<PartyLeaveResponse> PartyLeaveAsync(WsPartyLeaveRequest req, CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.PartyLeaveRequest,
                new Dictionary<string, string>
                {
                    ["ignoreUserRegistry"] = req.IgnoreUserRegistry.ToString().ToLowerInvariant(),
                }, ct).ConfigureAwait(false);
            return new PartyLeaveResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
            };
        }


        // ---- Party ----

        public async Task<PartyPromoteLeaderResponse> PartyPromoteLeaderAsync(WsPartyPromoteLeaderRequest req, CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.PartyPromoteLeaderRequest,
                new Dictionary<string, string>
                {
                    ["newLeaderUserId"] = req.NewLeaderUserId ?? "",
                }, ct).ConfigureAwait(false);
            return new PartyPromoteLeaderResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
                InvitationToken = msg.Fields.GetValueOrDefault("invitationToken"),
                Invitees = AwesomeFormat.DecodeArray(msg.Fields.GetValueOrDefault("invitees")),
                Leader = msg.Fields.GetValueOrDefault("leader"),
                LeaderID = msg.Fields.GetValueOrDefault("leaderID"),
                Members = AwesomeFormat.DecodeArray(msg.Fields.GetValueOrDefault("members")),
                PartyID = msg.Fields.GetValueOrDefault("partyID"),
            };
        }


        // ---- Party ----

        public async Task<PartyRejectResponse> PartyRejectAsync(WsPartyRejectRequest req, CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.PartyRejectRequest,
                new Dictionary<string, string>
                {
                    ["invitationToken"] = req.InvitationToken ?? "",
                    ["partyID"] = req.PartyID ?? "",
                }, ct).ConfigureAwait(false);
            return new PartyRejectResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
                PartyID = msg.Fields.GetValueOrDefault("partyID"),
            };
        }


        // ---- Party ----

        public async Task<PartySendNotifResponse> PartySendNotifAsync(WsPartySendNotifRequest req, CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.PartySendNotifRequest,
                new Dictionary<string, string>
                {
                    ["topic"] = req.Topic ?? "",
                    ["payload"] = req.Payload ?? "",
                }, ct).ConfigureAwait(false);
            return new PartySendNotifResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
            };
        }


        // ---- Party ----

        public async Task<PersonalChatHistoryResponse> PersonalChatHistoryAsync(WsPersonalChatHistoryRequest req, CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.PersonalChatHistoryRequest,
                new Dictionary<string, string>
                {
                    ["friendId"] = req.FriendId ?? "",
                }, ct).ConfigureAwait(false);
            return new PersonalChatHistoryResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
                Chat = msg.Fields.GetValueOrDefault("chat"),
                FriendId = msg.Fields.GetValueOrDefault("friendId"),
            };
        }


        // ---- Party ----

        public async Task<PersonalChatResponse> PersonalChatAsync(WsPersonalChatRequest req, CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.PersonalChatRequest,
                new Dictionary<string, string>
                {
                    ["from"] = req.From ?? "",
                    ["payload"] = req.Payload ?? "",
                    ["receivedAt"] = req.ReceivedAt.ToString("o"),
                    ["to"] = req.To ?? "",
                }, ct).ConfigureAwait(false);
            return new PersonalChatResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
            };
        }


        // ---- Token ----

        public async Task<RefreshTokenResponse> RefreshTokenAsync(WsRefreshTokenRequest req, CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.RefreshTokenRequest,
                new Dictionary<string, string>
                {
                    ["token"] = req.Token ?? "",
                }, ct).ConfigureAwait(false);
            return new RefreshTokenResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
            };
        }


        // ---- Friends ----

        public async Task<RejectFriendsResponse> RejectFriendsAsync(WsRejectFriendsRequest req, CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.RejectFriendsRequest,
                new Dictionary<string, string>
                {
                    ["friendId"] = req.FriendId ?? "",
                }, ct).ConfigureAwait(false);
            return new RejectFriendsResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
                FriendId = msg.Fields.GetValueOrDefault("friendId"),
            };
        }


        // ---- Friends ----

        public async Task<RequestFriendsByPublicIDResponse> RequestFriendsByPublicIDAsync(WsRequestFriendsByPublicIDRequest req, CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.RequestFriendsByPublicIDRequest,
                new Dictionary<string, string>
                {
                    ["friendPublicId"] = req.FriendPublicId ?? "",
                }, ct).ConfigureAwait(false);
            return new RequestFriendsByPublicIDResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
                FriendId = msg.Fields.GetValueOrDefault("friendId"),
            };
        }


        // ---- Friends ----

        public async Task<RequestFriendsResponse> RequestFriendsAsync(WsRequestFriendsRequest req, CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.RequestFriendsRequest,
                new Dictionary<string, string>
                {
                    ["friendId"] = req.FriendId ?? "",
                }, ct).ConfigureAwait(false);
            return new RequestFriendsResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
                FriendId = msg.Fields.GetValueOrDefault("friendId"),
            };
        }


        // ---- Channel Chat ----

        public async Task<SendChannelChatResponse> SendChannelChatAsync(WsSendChannelChatRequest req, CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.SendChannelChatRequest,
                new Dictionary<string, string>
                {
                    ["channelSlug"] = req.ChannelSlug ?? "",
                    ["payload"] = req.Payload ?? "",
                }, ct).ConfigureAwait(false);
            return new SendChannelChatResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
            };
        }


        // ---- Matchmaking ----

        public async Task<SetReadyConsentResponse> SetReadyConsentAsync(WsSetReadyConsentRequest req, CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.SetReadyConsentRequest,
                new Dictionary<string, string>
                {
                    ["matchId"] = req.MatchId ?? "",
                }, ct).ConfigureAwait(false);
            return new SetReadyConsentResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
            };
        }


        // ---- Matchmaking ----

        public async Task<SetRejectConsentResponse> SetRejectConsentAsync(WsSetRejectConsentRequest req, CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.SetRejectConsentRequest,
                new Dictionary<string, string>
                {
                    ["matchId"] = req.MatchId ?? "",
                }, ct).ConfigureAwait(false);
            return new SetRejectConsentResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
            };
        }


        // ---- Session Attribute ----

        public async Task<SetSessionAttributeResponse> SetSessionAttributeAsync(WsSetSessionAttributeRequest req, CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.SetSessionAttributeRequest,
                new Dictionary<string, string>
                {
                    ["key"] = req.Key ?? "",
                    ["namespace"] = req.Namespace ?? "",
                    ["value"] = req.Value ?? "",
                }, ct).ConfigureAwait(false);
            return new SetSessionAttributeResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
            };
        }


        // ---- Presence ----

        public async Task<SetUserStatusResponse> SetUserStatusAsync(WsSetUserStatusRequest req, CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.SetUserStatusRequest,
                new Dictionary<string, string>
                {
                    ["activity"] = req.Activity ?? "",
                    ["availability"] = req.Availability ?? "",
                    ["platform"] = req.Platform ?? "",
                }, ct).ConfigureAwait(false);
            return new SetUserStatusResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
            };
        }


        // ---- Matchmaking ----

        public async Task<StartMatchmakingResponse> StartMatchmakingAsync(WsStartMatchmakingRequest req, CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.StartMatchmakingRequest,
                new Dictionary<string, string>
                {
                    ["extraAttributes"] = req.ExtraAttributes ?? "",
                    ["gameMode"] = req.GameMode ?? "",
                    
                    ["priority"] = req.Priority.ToString(),
                    ["tempParty"] = req.TempParty ?? "",
                    ["ticketId"] = req.TicketId ?? "",
                    ["serverName"] = req.ServerName ?? "",
                    ["clientVersion"] = req.ClientVersion ?? "",
                    ["latencies"] = req.Latencies ?? "",
                }, ct).ConfigureAwait(false);
            return new StartMatchmakingResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
                TicketId = msg.Fields.GetValueOrDefault("ticketId"),
                Message = msg.Fields.GetValueOrDefault("message"),
            };
        }


        // ---- Friends ----

        public async Task<UnblockPlayerResponse> UnblockPlayerAsync(WsUnblockPlayerRequest req, CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.UnblockPlayerRequest,
                new Dictionary<string, string>
                {
                    ["namespace"] = req.Namespace ?? "",
                    ["unblockedUserId"] = req.UnblockedUserId ?? "",
                }, ct).ConfigureAwait(false);
            return new UnblockPlayerResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
                Namespace = msg.Fields.GetValueOrDefault("namespace"),
                UnblockedUserId = msg.Fields.GetValueOrDefault("unblockedUserId"),
            };
        }


        // ---- Friends ----

        public async Task<UnfriendResponse> UnfriendAsync(WsUnfriendRequest req, CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.UnfriendRequest,
                new Dictionary<string, string>
                {
                    ["friendId"] = req.FriendId ?? "",
                }, ct).ConfigureAwait(false);
            return new UnfriendResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
                FriendId = msg.Fields.GetValueOrDefault("friendId"),
            };
        }


        // ---- User Metric ----

        public async Task<UserMetricResponse> UserMetricAsync(CancellationToken ct = default)
        {
            var msg = await SendRequestAsync(LobbyMsgTypes.UserMetricRequest,
                null, ct).ConfigureAwait(false);
            return new UserMetricResponse
            {
                Code = msg.Code,
                Id   = msg.Id.ToString(),
                PlayerCount = long.TryParse(msg.Fields.GetValueOrDefault("playerCount"), out var PlayerCountOut) ? (long?)PlayerCountOut : null,
            };
        }


        // ── Helpers ────────────────────────────────────────────────────────────

        private string BuildWsUrl(string path)
        {
            // service_urls override (Settings-Spec section 4), http(s) mapped to ws(s).
            return sdk.Config.ResolveServiceUrl(sdk.Config.BaseURL().TrimEnd('/') + path, webSocket: true);
        }
    }

    // ── Nested helper types ────────────────────────────────────────────────────

    public class SessionV2MemberData
    {
        [JsonProperty("ID")]
        public string? ID { get; set; }
        [JsonProperty("Status")]
        public string? Status { get; set; }
        [JsonProperty("StatusV2")]
        public string? StatusV2 { get; set; }
        [JsonProperty("UpdatedAt")]
        public DateTime? UpdatedAt { get; set; }
        [JsonProperty("PlatformID")]
        public string? PlatformID { get; set; }
    }

    // ── Request types ──────────────────────────────────────────────────────────

    public class WsAcceptFriendsRequest
    {
        [JsonProperty("friendId")]
        public string FriendId { get; set; }
    }

    public class WsBlockPlayerRequest
    {
        [JsonProperty("blockedUserId")]
        public string BlockedUserId { get; set; }
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
    }

    public class WsCancelFriendsRequest
    {
        [JsonProperty("friendId")]
        public string FriendId { get; set; }
    }

    public class WsCancelMatchmakingRequest
    {
        [JsonProperty("gameMode")]
        public string GameMode { get; set; }
        [JsonProperty("isTempParty")]
        public bool IsTempParty { get; set; }
    }

    public class WsChangeRegionRequest
    {
        [JsonProperty("region")]
        public string? Region { get; set; }
    }

    public class WsClearPartyMatchmakingRequest
    {
        [JsonProperty("partyID")]
        public string? PartyID { get; set; }
    }

    public class WsCreateDSRequest
    {
        [JsonProperty("matchId")]
        public string? MatchId { get; set; }
        [JsonProperty("gameMode")]
        public string? GameMode { get; set; }
        [JsonProperty("serverName")]
        public string? ServerName { get; set; }
        [JsonProperty("clientVersion")]
        public string? ClientVersion { get; set; }
        [JsonProperty("region")]
        public string? Region { get; set; }
        [JsonProperty("deployment")]
        public string? Deployment { get; set; }
    }

    public class WsGetFriendshipStatusRequest
    {
        [JsonProperty("friendId")]
        public string FriendId { get; set; }
    }

    public class WsGetSessionAttributeRequest
    {
        [JsonProperty("key")]
        public string Key { get; set; }
    }

    public class WsPartyChatRequest
    {
        [JsonProperty("from")]
        public string From { get; set; }
        [JsonProperty("payload")]
        public string Payload { get; set; }
        [JsonProperty("receivedAt")]
        public DateTime ReceivedAt { get; set; }
        [JsonProperty("to")]
        public string To { get; set; }
    }

    public class WsPartyInviteRequest
    {
        [JsonProperty("friendID")]
        public string FriendID { get; set; }
    }

    public class WsPartyJoinRequest
    {
        [JsonProperty("invitationToken")]
        public string InvitationToken { get; set; }
        [JsonProperty("partyID")]
        public string PartyID { get; set; }
    }

    public class WsPartyJoinViaCodeRequest
    {
        [JsonProperty("partyCode")]
        public string? PartyCode { get; set; }
    }

    public class WsPartyKickRequest
    {
        [JsonProperty("memberID")]
        public string MemberID { get; set; }
    }

    public class WsPartyLeaveRequest
    {
        [JsonProperty("ignoreUserRegistry")]
        public bool IgnoreUserRegistry { get; set; }
    }

    public class WsPartyPromoteLeaderRequest
    {
        [JsonProperty("newLeaderUserId")]
        public string NewLeaderUserId { get; set; }
    }

    public class WsPartyRejectRequest
    {
        [JsonProperty("invitationToken")]
        public string InvitationToken { get; set; }
        [JsonProperty("partyID")]
        public string PartyID { get; set; }
    }

    public class WsPartySendNotifRequest
    {
        [JsonProperty("topic")]
        public string? Topic { get; set; }
        [JsonProperty("payload")]
        public string? Payload { get; set; }
    }

    public class WsPersonalChatHistoryRequest
    {
        [JsonProperty("friendId")]
        public string FriendId { get; set; }
    }

    public class WsPersonalChatRequest
    {
        [JsonProperty("from")]
        public string From { get; set; }
        [JsonProperty("payload")]
        public string Payload { get; set; }
        [JsonProperty("receivedAt")]
        public DateTime ReceivedAt { get; set; }
        [JsonProperty("to")]
        public string To { get; set; }
    }

    public class WsRefreshTokenRequest
    {
        [JsonProperty("token")]
        public string Token { get; set; }
    }

    public class WsRejectFriendsRequest
    {
        [JsonProperty("friendId")]
        public string FriendId { get; set; }
    }

    public class WsRequestFriendsByPublicIDRequest
    {
        [JsonProperty("friendPublicId")]
        public string FriendPublicId { get; set; }
    }

    public class WsRequestFriendsRequest
    {
        [JsonProperty("friendId")]
        public string FriendId { get; set; }
    }

    public class WsSendChannelChatRequest
    {
        [JsonProperty("channelSlug")]
        public string ChannelSlug { get; set; }
        [JsonProperty("payload")]
        public string Payload { get; set; }
    }

    public class WsSetReadyConsentRequest
    {
        [JsonProperty("matchId")]
        public string MatchId { get; set; }
    }

    public class WsSetRejectConsentRequest
    {
        [JsonProperty("matchId")]
        public string? MatchId { get; set; }
    }

    public class WsSetSessionAttributeRequest
    {
        [JsonProperty("key")]
        public string Key { get; set; }
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        [JsonProperty("value")]
        public string Value { get; set; }
    }

    public class WsSetUserStatusRequest
    {
        [JsonProperty("activity")]
        public string Activity { get; set; }
        [JsonProperty("availability")]
        public string Availability { get; set; }
        [JsonProperty("platform")]
        public string? Platform { get; set; }
    }

    public class WsStartMatchmakingRequest
    {
        [JsonProperty("extraAttributes")]
        public string ExtraAttributes { get; set; }
        [JsonProperty("gameMode")]
        public string GameMode { get; set; }
        [JsonProperty("partyAttributes")]
        public Dictionary<string, object> PartyAttributes { get; set; }
        [JsonProperty("priority")]
        public long Priority { get; set; }
        [JsonProperty("tempParty")]
        public string TempParty { get; set; }
        [JsonProperty("ticketId")]
        public string? TicketId { get; set; }
        [JsonProperty("serverName")]
        public string? ServerName { get; set; }
        [JsonProperty("clientVersion")]
        public string? ClientVersion { get; set; }
        [JsonProperty("latencies")]
        public string? Latencies { get; set; }
    }

    public class WsUnblockPlayerRequest
    {
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        [JsonProperty("unblockedUserId")]
        public string UnblockedUserId { get; set; }
    }

    public class WsUnfriendRequest
    {
        [JsonProperty("friendId")]
        public string FriendId { get; set; }
    }

    // ── Response types ─────────────────────────────────────────────────────────

    public class AcceptFriendsResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
        [JsonProperty("friendId")]
        public string? FriendId { get; set; }
    }

    public class BlockPlayerResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
        [JsonProperty("blockedUserId")]
        public string? BlockedUserId { get; set; }
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
    }

    public class CancelFriendsResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
        [JsonProperty("friendId")]
        public string? FriendId { get; set; }
    }

    public class CancelMatchmakingResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
        [JsonProperty("ticketId")]
        public string? TicketId { get; set; }
    }

    public class ChangeRegionResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
    }

    public class ClearMatchmakingResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
    }

    public class CreateDSResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
    }

    public class FriendsStatusResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
        [JsonProperty("activity")]
        public List<string>? Activity { get; set; }
        [JsonProperty("availability")]
        public List<string>? Availability { get; set; }
        [JsonProperty("friendsId")]
        public List<string>? FriendsId { get; set; }
        [JsonProperty("platform")]
        public List<string>? Platform { get; set; }
        [JsonProperty("lastSeenAt")]
        public List<string>? LastSeenAt { get; set; }
    }

    public class GetAllSessionAttributeResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
        [JsonProperty("attributes")]
        public Dictionary<string, string>? Attributes { get; set; }
    }

    public class GetBlockedPlayerResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
        [JsonProperty("blockedUserIds")]
        public List<string>? BlockedUserIds { get; set; }
    }

    public class GetFriendshipStatusResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
        [JsonProperty("friendshipStatus")]
        public string? FriendshipStatus { get; set; }
        [JsonProperty("friendId")]
        public string? FriendId { get; set; }
    }

    public class GetSessionAttributeResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
        [JsonProperty("value")]
        public string? Value { get; set; }
    }

    public class JoinDefaultChannelResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
        [JsonProperty("channelSlug")]
        public string? ChannelSlug { get; set; }
    }

    public class ListIncomingFriendsResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
        [JsonProperty("friendsId")]
        public List<string>? FriendsId { get; set; }
    }

    public class ListIncomingFriendsWithTimeResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
        [JsonProperty("data")]
        public List<object>? Data { get; set; }
    }

    public class ListOfFriendsResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
        [JsonProperty("friendsId")]
        public List<string>? FriendsId { get; set; }
    }

    public class ListOutgoingFriendsResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
        [JsonProperty("friendsId")]
        public List<string>? FriendsId { get; set; }
    }

    public class ListOutgoingFriendsWithTimeResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
        [JsonProperty("data")]
        public List<object>? Data { get; set; }
    }

    public class OfflineNotificationResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
    }

    public class PartyChatResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
    }

    public class PartyCreateResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
        [JsonProperty("invitationToken")]
        public string? InvitationToken { get; set; }
        [JsonProperty("invitees")]
        public List<string>? Invitees { get; set; }
        [JsonProperty("leader")]
        public string? Leader { get; set; }
        [JsonProperty("leaderID")]
        public string? LeaderID { get; set; }
        [JsonProperty("members")]
        public List<string>? Members { get; set; }
        [JsonProperty("partyID")]
        public string? PartyID { get; set; }
        [JsonProperty("partyCode")]
        public string? PartyCode { get; set; }
    }

    public class PartyDeleteCodeResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
    }

    public class PartyGenerateCodeResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
        [JsonProperty("partyCode")]
        public string? PartyCode { get; set; }
    }

    public class PartyGetCodeResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
        [JsonProperty("partyCode")]
        public string? PartyCode { get; set; }
    }

    public class PartyInfoResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
        [JsonProperty("custom_attributes")]
        public Dictionary<string, object>? CustomAttributes { get; set; }
        [JsonProperty("invitationToken")]
        public string? InvitationToken { get; set; }
        [JsonProperty("invitees")]
        public List<string>? Invitees { get; set; }
        [JsonProperty("leader")]
        public string? Leader { get; set; }
        [JsonProperty("leaderID")]
        public string? LeaderID { get; set; }
        [JsonProperty("members")]
        public List<string>? Members { get; set; }
        [JsonProperty("partyID")]
        public string? PartyID { get; set; }
        [JsonProperty("updatedAt")]
        public long? UpdatedAt { get; set; }
    }

    public class PartyInviteResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
        [JsonProperty("inviteeID")]
        public string? InviteeID { get; set; }
        [JsonProperty("inviteeIsConnected")]
        public bool? InviteeIsConnected { get; set; }
    }

    public class PartyJoinResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
        [JsonProperty("invitationToken")]
        public string? InvitationToken { get; set; }
        [JsonProperty("invitees")]
        public List<string>? Invitees { get; set; }
        [JsonProperty("leader")]
        public string? Leader { get; set; }
        [JsonProperty("leaderID")]
        public string? LeaderID { get; set; }
        [JsonProperty("members")]
        public List<string>? Members { get; set; }
        [JsonProperty("partyID")]
        public string? PartyID { get; set; }
    }

    public class PartyJoinViaCodeResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
        [JsonProperty("invitationToken")]
        public string? InvitationToken { get; set; }
        [JsonProperty("invitees")]
        public List<string>? Invitees { get; set; }
        [JsonProperty("leader")]
        public string? Leader { get; set; }
        [JsonProperty("leaderID")]
        public string? LeaderID { get; set; }
        [JsonProperty("members")]
        public List<string>? Members { get; set; }
        [JsonProperty("partyID")]
        public string? PartyID { get; set; }
    }

    public class PartyKickResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
        [JsonProperty("userID")]
        public string? UserID { get; set; }
    }

    public class PartyLeaveResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
    }

    public class PartyPromoteLeaderResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
        [JsonProperty("invitationToken")]
        public string? InvitationToken { get; set; }
        [JsonProperty("invitees")]
        public List<string>? Invitees { get; set; }
        [JsonProperty("leader")]
        public string? Leader { get; set; }
        [JsonProperty("leaderID")]
        public string? LeaderID { get; set; }
        [JsonProperty("members")]
        public List<string>? Members { get; set; }
        [JsonProperty("partyID")]
        public string? PartyID { get; set; }
    }

    public class PartyRejectResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
        [JsonProperty("partyID")]
        public string? PartyID { get; set; }
    }

    public class PartySendNotifResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
    }

    public class PersonalChatHistoryResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
        [JsonProperty("chat")]
        public string? Chat { get; set; }
        [JsonProperty("friendId")]
        public string? FriendId { get; set; }
    }

    public class PersonalChatResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
    }

    public class RefreshTokenResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
    }

    public class RejectFriendsResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
        [JsonProperty("friendId")]
        public string? FriendId { get; set; }
    }

    public class RequestFriendsByPublicIDResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
        [JsonProperty("friendId")]
        public string? FriendId { get; set; }
    }

    public class RequestFriendsResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
        [JsonProperty("friendId")]
        public string? FriendId { get; set; }
    }

    public class SendChannelChatResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
    }

    public class SetReadyConsentResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
    }

    public class SetRejectConsentResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
    }

    public class SetSessionAttributeResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
    }

    public class SetUserStatusResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
    }

    public class StartMatchmakingResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
        [JsonProperty("ticketId")]
        public string? TicketId { get; set; }
        [JsonProperty("message")]
        public string? Message { get; set; }
    }

    public class UnblockPlayerResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        [JsonProperty("unblockedUserId")]
        public string? UnblockedUserId { get; set; }
    }

    public class UnfriendResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
        [JsonProperty("friendId")]
        public string? FriendId { get; set; }
    }

    public class UserMetricResponse
    {
        public int    Code { get; set; }
        public string Id   { get; set; }
        [JsonProperty("playerCount")]
        public long? PlayerCount { get; set; }
    }

    // ── Notification types ─────────────────────────────────────────────────────


    public class AcceptFriendsNotif
    {
        [JsonProperty("friendId")]
        public string? FriendId { get; set; }
    }


    public class BlockPlayerNotif
    {
        [JsonProperty("blockedUserId")]
        public string? BlockedUserId { get; set; }
        [JsonProperty("userId")]
        public string? UserId { get; set; }
    }


    public class CancelFriendsNotif
    {
        [JsonProperty("userId")]
        public string? UserId { get; set; }
    }


    public class ChannelChatNotif
    {
        [JsonProperty("channelSlug")]
        public string? ChannelSlug { get; set; }
        [JsonProperty("from")]
        public string? From { get; set; }
        [JsonProperty("payload")]
        public string? Payload { get; set; }
        [JsonProperty("sentAt")]
        public DateTime? SentAt { get; set; }
    }


    public class ConnectNotif
    {
        [JsonProperty("lobbySessionID")]
        public string? LobbySessionID { get; set; }
        [JsonProperty("loginType")]
        public string? LoginType { get; set; }
        [JsonProperty("reconnectFromCode")]
        public long? ReconnectFromCode { get; set; }
        [JsonProperty("sequenceID")]
        public long? SequenceID { get; set; }
        [JsonProperty("sequenceNumber")]
        public long? SequenceNumber { get; set; }
    }


    public class DisconnectNotif
    {
        [JsonProperty("connectionId")]
        public string? ConnectionId { get; set; }
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
    }


    public class DsNotif
    {
        [JsonProperty("alternateIPs")]
        public List<string>? AlternateIPs { get; set; }
        [JsonProperty("customAttribute")]
        public string? CustomAttribute { get; set; }
        [JsonProperty("deployment")]
        public string? Deployment { get; set; }
        [JsonProperty("serverVersion")]
        public string? ServerVersion { get; set; }
        [JsonProperty("imageVersion")]
        public string? ImageVersion { get; set; }
        [JsonProperty("ip")]
        public string? Ip { get; set; }
        [JsonProperty("isOK")]
        public bool? IsOK { get; set; }
        [JsonProperty("isOverrideGameVersion")]
        public bool? IsOverrideGameVersion { get; set; }
        [JsonProperty("lastUpdate")]
        public string? LastUpdate { get; set; }
        [JsonProperty("matchId")]
        public string? MatchId { get; set; }
        [JsonProperty("message")]
        public string? Message { get; set; }
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        [JsonProperty("podName")]
        public string? PodName { get; set; }
        [JsonProperty("port")]
        public long? Port { get; set; }
        [JsonProperty("ports")]
        public Dictionary<string, long>? Ports { get; set; }
        [JsonProperty("protocol")]
        public string? Protocol { get; set; }
        [JsonProperty("provider")]
        public string? Provider { get; set; }
        [JsonProperty("region")]
        public string? Region { get; set; }
        [JsonProperty("sessionId")]
        public string? SessionId { get; set; }
        [JsonProperty("status")]
        public string? Status { get; set; }
    }


    public class ErrorNotif
    {
        [JsonProperty("message")]
        public string? Message { get; set; }
        [JsonProperty("requestType")]
        public string? RequestType { get; set; }
    }


    public class Heartbeat
    {
    }


    public class MatchmakingNotif
    {
        [JsonProperty("counterPartyMember")]
        public List<string>? CounterPartyMember { get; set; }
        [JsonProperty("matchId")]
        public string? MatchId { get; set; }
        [JsonProperty("message")]
        public string? Message { get; set; }
        [JsonProperty("partyMember")]
        public List<string>? PartyMember { get; set; }
        [JsonProperty("duration")]
        public long? Duration { get; set; }
        [JsonProperty("status")]
        public string? Status { get; set; }
        [JsonProperty("ticketId")]
        public string? TicketId { get; set; }
        [JsonProperty("gameMode")]
        public string? GameMode { get; set; }
        [JsonProperty("deployment")]
        public string? Deployment { get; set; }
        [JsonProperty("clientVersion")]
        public string? ClientVersion { get; set; }
        [JsonProperty("joinable")]
        public bool? Joinable { get; set; }
        [JsonProperty("matchingAllies")]
        public Dictionary<string, object>? MatchingAllies { get; set; }
        [JsonProperty("region")]
        public string? Region { get; set; }
        [JsonProperty("errorCode")]
        public long? ErrorCode { get; set; }
    }


    public class MessageNotif
    {
        [JsonProperty("from")]
        public string? From { get; set; }
        [JsonProperty("payload")]
        public string? Payload { get; set; }
        [JsonProperty("sentAt")]
        public DateTime? SentAt { get; set; }
        [JsonProperty("sequenceID")]
        public long? SequenceID { get; set; }
        [JsonProperty("sequenceNumber")]
        public long? SequenceNumber { get; set; }
        [JsonProperty("to")]
        public string? To { get; set; }
        [JsonProperty("topic")]
        public string? Topic { get; set; }
    }


    public class MessageSessionNotif
    {
        [JsonProperty("from")]
        public string? From { get; set; }
        [JsonProperty("payload")]
        public string? Payload { get; set; }
        [JsonProperty("sentAt")]
        public DateTime? SentAt { get; set; }
        [JsonProperty("to")]
        public string? To { get; set; }
        [JsonProperty("topic")]
        public string? Topic { get; set; }
        [JsonProperty("sequenceID")]
        public long? SequenceID { get; set; }
        [JsonProperty("sequenceNumber")]
        public long? SequenceNumber { get; set; }
    }


    public class PartyChatNotif
    {
        [JsonProperty("from")]
        public string? From { get; set; }
        [JsonProperty("payload")]
        public string? Payload { get; set; }
        [JsonProperty("receivedAt")]
        public DateTime? ReceivedAt { get; set; }
        [JsonProperty("to")]
        public string? To { get; set; }
    }


    public class PartyConnectNotif
    {
        [JsonProperty("userID")]
        public string? UserID { get; set; }
        [JsonProperty("partyID")]
        public string? PartyID { get; set; }
    }


    public class PartyDataUpdateNotif
    {
        [JsonProperty("custom_attribute")]
        public Dictionary<string, object>? CustomAttribute { get; set; }
        [JsonProperty("invitees")]
        public List<string>? Invitees { get; set; }
        [JsonProperty("leader")]
        public string? Leader { get; set; }
        [JsonProperty("members")]
        public List<string>? Members { get; set; }
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        [JsonProperty("partyId")]
        public string? PartyId { get; set; }
        [JsonProperty("updatedAt")]
        public long? UpdatedAt { get; set; }
    }


    public class PartyDisconnectNotif
    {
        [JsonProperty("userID")]
        public string? UserID { get; set; }
        [JsonProperty("partyID")]
        public string? PartyID { get; set; }
    }


    public class PartyGetInvitedNotif
    {
        [JsonProperty("from")]
        public string? From { get; set; }
        [JsonProperty("invitationToken")]
        public string? InvitationToken { get; set; }
        [JsonProperty("partyID")]
        public string? PartyID { get; set; }
    }


    public class PartyInviteNotif
    {
        [JsonProperty("inviteeID")]
        public string? InviteeID { get; set; }
        [JsonProperty("inviterID")]
        public string? InviterID { get; set; }
        [JsonProperty("inviteeIsConnected")]
        public bool? InviteeIsConnected { get; set; }
    }


    public class PartyJoinNotif
    {
        [JsonProperty("userID")]
        public string? UserID { get; set; }
    }


    public class PartyKickNotif
    {
        [JsonProperty("leaderID")]
        public string? LeaderID { get; set; }
        [JsonProperty("partyID")]
        public string? PartyID { get; set; }
        [JsonProperty("userID")]
        public string? UserID { get; set; }
        [JsonProperty("leader")]
        public string? Leader { get; set; }
    }


    public class PartyLeaveNotif
    {
        [JsonProperty("leaderID")]
        public string? LeaderID { get; set; }
        [JsonProperty("userID")]
        public string? UserID { get; set; }
        [JsonProperty("leader")]
        public string? Leader { get; set; }
        [JsonProperty("partyID")]
        public string? PartyID { get; set; }
    }


    public class PartyNotif
    {
        [JsonProperty("sender")]
        public string? Sender { get; set; }
        [JsonProperty("topic")]
        public string? Topic { get; set; }
        [JsonProperty("payload")]
        public string? Payload { get; set; }
    }


    public class PartyRejectNotif
    {
        [JsonProperty("leaderID")]
        public string? LeaderID { get; set; }
        [JsonProperty("partyID")]
        public string? PartyID { get; set; }
        [JsonProperty("userID")]
        public string? UserID { get; set; }
        [JsonProperty("leader")]
        public string? Leader { get; set; }
    }


    public class PersonalChatNotif
    {
        [JsonProperty("from")]
        public string? From { get; set; }
        [JsonProperty("payload")]
        public string? Payload { get; set; }
        [JsonProperty("receivedAt")]
        public DateTime? ReceivedAt { get; set; }
        [JsonProperty("to")]
        public string? To { get; set; }
    }


    public class RejectFriendsNotif
    {
        [JsonProperty("userId")]
        public string? UserId { get; set; }
    }


    public class RematchmakingNotif
    {
        [JsonProperty("banDuration")]
        public long? BanDuration { get; set; }
    }


    public class RequestFriendsNotif
    {
        [JsonProperty("friendId")]
        public string? FriendId { get; set; }
    }


    public class SetReadyConsentNotif
    {
        [JsonProperty("matchId")]
        public string? MatchId { get; set; }
        [JsonProperty("userId")]
        public string? UserId { get; set; }
    }


    public class SetRejectConsentNotif
    {
        [JsonProperty("matchId")]
        public string? MatchId { get; set; }
        [JsonProperty("userId")]
        public string? UserId { get; set; }
    }


    public class ShutdownNotif
    {
        [JsonProperty("message")]
        public string? Message { get; set; }
    }


    public class SignalingP2PNotif
    {
        [JsonProperty("destinationId")]
        public string? DestinationId { get; set; }
        [JsonProperty("message")]
        public string? Message { get; set; }
    }


    public class SystemComponentsStatus
    {
        [JsonProperty("components")]
        public Dictionary<string, bool>? Components { get; set; }
    }


    public class UnblockPlayerNotif
    {
        [JsonProperty("unblockedUserId")]
        public string? UnblockedUserId { get; set; }
        [JsonProperty("userId")]
        public string? UserId { get; set; }
    }


    public class UnfriendNotif
    {
        [JsonProperty("friendId")]
        public string? FriendId { get; set; }
    }


    public class UserBannedNotification
    {
        [JsonProperty("userId")]
        public string? UserId { get; set; }
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        [JsonProperty("ban")]
        public string? Ban { get; set; }
        [JsonProperty("reason")]
        public string? Reason { get; set; }
        [JsonProperty("endDate")]
        public string? EndDate { get; set; }
        [JsonProperty("enable")]
        public bool? Enable { get; set; }
    }


    public class UserStatusNotif
    {
        [JsonProperty("activity")]
        public string? Activity { get; set; }
        [JsonProperty("availability")]
        public string? Availability { get; set; }
        [JsonProperty("lastSeenAt")]
        public string? LastSeenAt { get; set; }
        [JsonProperty("platform")]
        public string? Platform { get; set; }
        [JsonProperty("userID")]
        public string? UserID { get; set; }
    }


    public class UserUnbannedNotification
    {
        [JsonProperty("userId")]
        public string? UserId { get; set; }
        [JsonProperty("ban")]
        public string? Ban { get; set; }
        [JsonProperty("reason")]
        public string? Reason { get; set; }
        [JsonProperty("endDate")]
        public string? EndDate { get; set; }
        [JsonProperty("enable")]
        public bool? Enable { get; set; }
    }

    // ── Session V2 notification types ─────────────────────────────────────────

    public class SessionV2PartyInvited
    {
        [JsonProperty("PartyID")]
        public string? PartyID { get; set; }
        [JsonProperty("SenderID")]
        public string? SenderID { get; set; }
        [JsonProperty("Code")]
        public string? Code { get; set; }
        [JsonProperty("ExpiredAt")]
        public DateTime? ExpiredAt { get; set; }
        [JsonProperty("Metadata")]
        public Dictionary<string, string>? Metadata { get; set; }
    }

    public class SessionV2PartyJoined
    {
        [JsonProperty("PartyID")]
        public string? PartyID { get; set; }
        [JsonProperty("Members")]
        public List<SessionV2MemberData>? Members { get; set; }
    }

    public class SessionV2PartyMembersChanged
    {
        [JsonProperty("JoinerID")]
        public string? JoinerID { get; set; }
        [JsonProperty("LeaderID")]
        public string? LeaderID { get; set; }
        [JsonProperty("Members")]
        public List<SessionV2MemberData>? Members { get; set; }
    }

    public class SessionV2PartyRejected
    {
        [JsonProperty("PartyID")]
        public string? PartyID { get; set; }
        [JsonProperty("RejectedID")]
        public string? RejectedID { get; set; }
        [JsonProperty("Members")]
        public List<SessionV2MemberData>? Members { get; set; }
    }

    public class SessionV2PartyCancelled
    {
        [JsonProperty("PartyID")]
        public string? PartyID { get; set; }
        [JsonProperty("CancelledUserIDs")]
        public List<string>? CancelledUserIDs { get; set; }
        [JsonProperty("Members")]
        public List<SessionV2MemberData>? Members { get; set; }
    }

    public class SessionV2PartyKicked
    {
        [JsonProperty("PartyID")]
        public string? PartyID { get; set; }
    }

    public class SessionV2PartyUpdated
    {
        [JsonProperty("ID")]
        public string? ID { get; set; }
        [JsonProperty("Namespace")]
        public string? Namespace { get; set; }
        [JsonProperty("LeaderID")]
        public string? LeaderID { get; set; }
        [JsonProperty("ConfigurationName")]
        public string? ConfigurationName { get; set; }
        [JsonProperty("CreatedBy")]
        public string? CreatedBy { get; set; }
        [JsonProperty("Members")]
        public List<SessionV2MemberData>? Members { get; set; }
        [JsonProperty("Attributes")]
        public Dictionary<string, object>? Attributes { get; set; }
        [JsonProperty("CreatedAt")]
        public DateTime? CreatedAt { get; set; }
        [JsonProperty("UpdatedAt")]
        public DateTime? UpdatedAt { get; set; }
        [JsonProperty("Version")]
        public int? Version { get; set; }
    }

    public class SessionV2GameInvited
    {
        [JsonProperty("SessionID")]
        public string? SessionID { get; set; }
        [JsonProperty("SenderID")]
        public string? SenderID { get; set; }
        [JsonProperty("ExpiredAt")]
        public DateTime? ExpiredAt { get; set; }
        [JsonProperty("Metadata")]
        public Dictionary<string, string>? Metadata { get; set; }
    }

    public class SessionV2GameJoined
    {
        [JsonProperty("SessionID")]
        public string? SessionID { get; set; }
        [JsonProperty("Members")]
        public List<SessionV2MemberData>? Members { get; set; }
    }

    public class SessionV2GameKicked
    {
        [JsonProperty("SessionID")]
        public string? SessionID { get; set; }
    }

    public class SessionV2GameRejected
    {
        [JsonProperty("SessionID")]
        public string? SessionID { get; set; }
        [JsonProperty("RejectedID")]
        public string? RejectedID { get; set; }
        [JsonProperty("Members")]
        public List<SessionV2MemberData>? Members { get; set; }
    }

    public class SessionV2GameMembersChanged
    {
        [JsonProperty("JoinerID")]
        public string? JoinerID { get; set; }
        [JsonProperty("LeaderID")]
        public string? LeaderID { get; set; }
        [JsonProperty("Members")]
        public List<SessionV2MemberData>? Members { get; set; }
    }

    public class SessionV2GameUpdated
    {
        [JsonProperty("ID")]
        public string? ID { get; set; }
        [JsonProperty("Namespace")]
        public string? Namespace { get; set; }
        [JsonProperty("LeaderID")]
        public string? LeaderID { get; set; }
        [JsonProperty("Members")]
        public List<SessionV2MemberData>? Members { get; set; }
        [JsonProperty("Attributes")]
        public Dictionary<string, object>? Attributes { get; set; }
        [JsonProperty("CreatedAt")]
        public DateTime? CreatedAt { get; set; }
        [JsonProperty("UpdatedAt")]
        public DateTime? UpdatedAt { get; set; }
        [JsonProperty("Version")]
        public int? Version { get; set; }
    }

    public class SessionV2GameEnded
    {
        [JsonProperty("SessionID")]
        public string? SessionID { get; set; }
    }
}