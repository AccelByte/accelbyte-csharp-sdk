// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.

namespace AccelByte.SDK.Services.Lobby
{
    /// <summary>WS message type constants — wire strings used for dispatch.</summary>
    internal static class LobbyMsgTypes
    {
        // ── Requests (client → server) ───────────────────────────────────────
        public const string AcceptFriendsRequest = "acceptFriendsRequest";
        public const string BlockPlayerRequest = "blockPlayerRequest";
        public const string CancelFriendsRequest = "cancelFriendsRequest";
        public const string CancelMatchmakingRequest = "cancelMatchmakingRequest";
        public const string ChangeRegionRequest = "changeRegionRequest";
        public const string ClearPartyMatchmakingRequest = "clearPartyMatchmakingRequest";
        public const string CreateDSRequest = "createDSRequest";
        public const string FriendsStatusRequest = "friendsStatusRequest";
        public const string GetAllSessionAttributeRequest = "getAllSessionAttributeRequest";
        public const string GetBlockedPlayerRequest = "getBlockedPlayerRequest";
        public const string GetFriendshipStatusRequest = "getFriendshipStatusRequest";
        public const string GetSessionAttributeRequest = "getSessionAttributeRequest";
        public const string JoinDefaultChannelRequest = "joinDefaultChannelRequest";
        public const string ListIncomingFriendsRequest = "listIncomingFriendsRequest";
        public const string ListIncomingFriendsWithTimeRequest = "listIncomingFriendsWithTimeRequest";
        public const string ListOfFriendsRequest = "listOfFriendsRequest";
        public const string ListOutgoingFriendsRequest = "listOutgoingFriendsRequest";
        public const string ListOutgoingFriendsWithTimeRequest = "listOutgoingFriendsWithTimeRequest";
        public const string OfflineNotificationRequest = "offlineNotificationRequest";
        public const string PartyChatRequest = "partyChatRequest";
        public const string PartyCreateRequest = "partyCreateRequest";
        public const string PartyDeleteCodeRequest = "partyDeleteCodeRequest";
        public const string PartyGenerateCodeRequest = "partyGenerateCodeRequest";
        public const string PartyGetCodeRequest = "partyGetCodeRequest";
        public const string PartyInfoRequest = "partyInfoRequest";
        public const string PartyInviteRequest = "partyInviteRequest";
        public const string PartyJoinRequest = "partyJoinRequest";
        public const string PartyJoinViaCodeRequest = "partyJoinViaCodeRequest";
        public const string PartyKickRequest = "partyKickRequest";
        public const string PartyLeaveRequest = "partyLeaveRequest";
        public const string PartyPromoteLeaderRequest = "partyPromoteLeaderRequest";
        public const string PartyRejectRequest = "partyRejectRequest";
        public const string PartySendNotifRequest = "partySendNotifRequest";
        public const string PersonalChatHistoryRequest = "personalChatHistoryRequest";
        public const string PersonalChatRequest = "personalChatRequest";
        public const string RefreshTokenRequest = "refreshTokenRequest";
        public const string RejectFriendsRequest = "rejectFriendsRequest";
        public const string RequestFriendsByPublicIDRequest = "requestFriendsByPublicIDRequest";
        public const string RequestFriendsRequest = "requestFriendsRequest";
        public const string SendChannelChatRequest = "sendChannelChatRequest";
        public const string SetReadyConsentRequest = "setReadyConsentRequest";
        public const string SetRejectConsentRequest = "setRejectConsentRequest";
        public const string SetSessionAttributeRequest = "setSessionAttributeRequest";
        public const string SetUserStatusRequest = "setUserStatusRequest";
        public const string StartMatchmakingRequest = "startMatchmakingRequest";
        public const string UnblockPlayerRequest = "unblockPlayerRequest";
        public const string UnfriendRequest = "unfriendRequest";
        public const string UserMetricRequest = "userMetricRequest";

        // ── Responses (server → client, correlated by id) ────────────────────
        public const string AcceptFriendsResponse = "acceptFriendsResponse";
        public const string BlockPlayerResponse = "blockPlayerResponse";
        public const string CancelFriendsResponse = "cancelFriendsResponse";
        public const string CancelMatchmakingResponse = "cancelMatchmakingResponse";
        public const string ChangeRegionResponse = "changeRegionResponse";
        public const string ClearMatchmakingResponse = "clearMatchmakingResponse";
        public const string CreateDSResponse = "createDSResponse";
        public const string FriendsStatusResponse = "friendsStatusResponse";
        public const string GetAllSessionAttributeResponse = "getAllSessionAttributeResponse";
        public const string GetBlockedPlayerResponse = "getBlockedPlayerResponse";
        public const string GetFriendshipStatusResponse = "getFriendshipStatusResponse";
        public const string GetSessionAttributeResponse = "getSessionAttributeResponse";
        public const string JoinDefaultChannelResponse = "joinDefaultChannelResponse";
        public const string ListIncomingFriendsResponse = "listIncomingFriendsResponse";
        public const string ListIncomingFriendsWithTimeResponse = "listIncomingFriendsWithTimeResponse";
        public const string ListOfFriendsResponse = "listOfFriendsResponse";
        public const string ListOutgoingFriendsResponse = "listOutgoingFriendsResponse";
        public const string ListOutgoingFriendsWithTimeResponse = "listOutgoingFriendsWithTimeResponse";
        public const string OfflineNotificationResponse = "offlineNotificationResponse";
        public const string PartyChatResponse = "partyChatResponse";
        public const string PartyCreateResponse = "partyCreateResponse";
        public const string PartyDeleteCodeResponse = "partyDeleteCodeResponse";
        public const string PartyGenerateCodeResponse = "partyGenerateCodeResponse";
        public const string PartyGetCodeResponse = "partyGetCodeResponse";
        public const string PartyInfoResponse = "partyInfoResponse";
        public const string PartyInviteResponse = "partyInviteResponse";
        public const string PartyJoinResponse = "partyJoinResponse";
        public const string PartyJoinViaCodeResponse = "partyJoinViaCodeResponse";
        public const string PartyKickResponse = "partyKickResponse";
        public const string PartyLeaveResponse = "partyLeaveResponse";
        public const string PartyPromoteLeaderResponse = "partyPromoteLeaderResponse";
        public const string PartyRejectResponse = "partyRejectResponse";
        public const string PartySendNotifResponse = "partySendNotifResponse";
        public const string PersonalChatHistoryResponse = "personalChatHistoryResponse";
        public const string PersonalChatResponse = "personalChatResponse";
        public const string RefreshTokenResponse = "refreshTokenResponse";
        public const string RejectFriendsResponse = "rejectFriendsResponse";
        public const string RequestFriendsByPublicIDResponse = "requestFriendsByPublicIDResponse";
        public const string RequestFriendsResponse = "requestFriendsResponse";
        public const string SendChannelChatResponse = "sendChannelChatResponse";
        public const string SetReadyConsentResponse = "setReadyConsentResponse";
        public const string SetRejectConsentResponse = "setRejectConsentResponse";
        public const string SetSessionAttributeResponse = "setSessionAttributeResponse";
        public const string SetUserStatusResponse = "setUserStatusResponse";
        public const string StartMatchmakingResponse = "startMatchmakingResponse";
        public const string UnblockPlayerResponse = "unblockPlayerResponse";
        public const string UnfriendResponse = "unfriendResponse";
        public const string UserMetricResponse = "userMetricResponse";

        // ── Notifications (server → client, unsolicited) ─────────────────────
        public const string AcceptFriendsNotif = "acceptFriendsNotif";
        public const string BlockPlayerNotif = "blockPlayerNotif";
        public const string CancelFriendsNotif = "cancelFriendsNotif";
        public const string ChannelChatNotif = "channelChatNotif";
        public const string ConnectNotif = "connectNotif";
        public const string DisconnectNotif = "disconnectNotif";
        public const string DsNotif = "dsNotif";
        public const string ErrorNotif = "errorNotif";
        public const string Heartbeat = "heartbeat";
        public const string MatchmakingNotif = "matchmakingNotif";
        public const string MessageNotif = "messageNotif";
        public const string MessageSessionNotif = "messageSessionNotif";
        public const string PartyChatNotif = "partyChatNotif";
        public const string PartyConnectNotif = "partyConnectNotif";
        public const string PartyDataUpdateNotif = "partyDataUpdateNotif";
        public const string PartyDisconnectNotif = "partyDisconnectNotif";
        public const string PartyGetInvitedNotif = "partyGetInvitedNotif";
        public const string PartyInviteNotif = "partyInviteNotif";
        public const string PartyJoinNotif = "partyJoinNotif";
        public const string PartyKickNotif = "partyKickNotif";
        public const string PartyLeaveNotif = "partyLeaveNotif";
        public const string PartyNotif = "partyNotif";
        public const string PartyRejectNotif = "partyRejectNotif";
        public const string PersonalChatNotif = "personalChatNotif";
        public const string RejectFriendsNotif = "rejectFriendsNotif";
        public const string RematchmakingNotif = "rematchmakingNotif";
        public const string RequestFriendsNotif = "requestFriendsNotif";
        public const string SetReadyConsentNotif = "setReadyConsentNotif";
        public const string SetRejectConsentNotif = "setRejectConsentNotif";
        public const string ShutdownNotif = "shutdownNotif";
        public const string SignalingP2PNotif = "signalingP2PNotif";
        public const string SystemComponentsStatus = "systemComponentsStatus";
        public const string UnblockPlayerNotif = "unblockPlayerNotif";
        public const string UnfriendNotif = "unfriendNotif";
        public const string UserBannedNotification = "userBannedNotification";
        public const string UserStatusNotif = "userStatusNotif";
        public const string UserUnbannedNotification = "userUnbannedNotification";

        // ── Unclassified ─────────────────────────────────────────────────────
        public const string ExitAllChannel = "exitAllChannel";
        public const string SessionV2MemberData = "sessionV2MemberData";
        public const string SessionV2PartyInvited = "OnPartyInvited";
        public const string SessionV2PartyJoined = "OnPartyJoined";
        public const string SessionV2PartyMembersChanged = "OnPartyMembersChanged";
        public const string SessionV2PartyRejected = "OnPartyRejected";
        public const string SessionV2PartyCancelled = "OnPartyCancelled";
        public const string SessionV2PartyKicked = "OnPartyKicked";
        public const string SessionV2PartyUpdated = "OnPartyUpdated";
        public const string SessionV2GameInvited = "OnSessionInvited";
        public const string SessionV2GameJoined = "OnSessionJoined";
        public const string SessionV2GameKicked = "OnSessionKicked";
        public const string SessionV2GameRejected = "OnSessionRejected";
        public const string SessionV2GameMembersChanged = "OnSessionMembersChanged";
        public const string SessionV2GameUpdated = "OnGameSessionUpdated";
        public const string SessionV2GameEnded = "OnSessionEnded";
    }
}