// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.

namespace AccelByte.SDK.Services.Chat
{
    /// <summary>WS message type constants — wire strings used for dispatch.</summary>
    internal static class ChatMsgTypes
    {
        // ── Requests (client → server) ───────────────────────────────────────
        public const string RefreshTokenRequest = "actionRefreshToken";
        public const string GetUserConfigRequest = "actionGetUserConfig";
        public const string SetUserConfigRequest = "actionSetUserConfig";
        public const string CreateTopicRequest = "actionCreateTopic";
        public const string JoinTopicRequest = "actionJoinTopic";
        public const string QuitTopicRequest = "actionQuitTopic";
        public const string DeleteTopicRequest = "actionDeleteTopic";
        public const string QueryGroupTopicRequest = "actionQueryGroupTopic";
        public const string QueryPersonalTopicRequest = "actionQueryPersonalTopic";
        public const string QueryTopicRequest = "actionQueryTopic";
        public const string QueryTopicByIdRequest = "actionQueryTopicById";
        public const string SendChatRequest = "sendChat";
        public const string QueryChatRequest = "queryChat";
        public const string ReadChatRequest = "readChat";
        public const string BlockUserRequest = "actionBlockUser";
        public const string UnblockUserRequest = "actionUnblockUser";
        public const string QuerySystemMessageRequest = "actionQuerySystemMessage";
        public const string UpdateSystemMessagesRequest = "actionUpdateSystemMessages";
        public const string DeleteSystemMessagesRequest = "actionDeleteSystemMessages";
        public const string GetSystemMessageStatsRequest = "actionGetSystemMessageStats";
        public const string UpdateTopicRequest = "actionUpdateTopic";
        public const string AddUserToTopicRequest = "actionAddUserToTopic";
        public const string RemoveUserFromTopicRequest = "actionRemoveUserFromTopic";
        public const string QueryPublicGroupTopicRequest = "actionQueryPublicGroupTopic";
        public const string SyncSystemMessageRequest = "actionSyncSystemMessage";
        public const string DisconnectRequest = "actionDisconnect";

        // ── Responses (server → client, correlated by id) ────────────────────
        public const string RefreshTokenResponse = "actionRefreshToken";
        public const string GetUserConfigResponse = "actionGetUserConfig";
        public const string SetUserConfigResponse = "actionSetUserConfig";
        public const string CreateTopicResponse = "actionCreateTopic";
        public const string JoinTopicResponse = "actionJoinTopic";
        public const string QuitTopicResponse = "actionQuitTopic";
        public const string DeleteTopicResponse = "actionDeleteTopic";
        public const string QueryGroupTopicResponse = "actionQueryGroupTopic";
        public const string QueryPersonalTopicResponse = "actionQueryPersonalTopic";
        public const string QueryTopicResponse = "actionQueryTopic";
        public const string QueryTopicByIdResponse = "actionQueryTopicById";
        public const string SendChatResponse = "sendChat";
        public const string QueryChatResponse = "queryChat";
        public const string ReadChatResponse = "readChat";
        public const string BlockUserResponse = "actionBlockUser";
        public const string UnblockUserResponse = "actionUnblockUser";
        public const string QuerySystemMessageResponse = "actionQuerySystemMessage";
        public const string UpdateSystemMessagesResponse = "actionUpdateSystemMessages";
        public const string DeleteSystemMessagesResponse = "actionDeleteSystemMessages";
        public const string GetSystemMessageStatsResponse = "actionGetSystemMessageStats";
        public const string UpdateTopicResponse = "actionUpdateTopic";
        public const string AddUserToTopicResponse = "actionAddUserToTopic";
        public const string RemoveUserFromTopicResponse = "actionRemoveUserFromTopic";
        public const string QueryPublicGroupTopicResponse = "actionQueryPublicGroupTopic";
        public const string SyncSystemMessageResponse = "actionSyncSystemMessage";
        public const string DisconnectResponse = "actionDisconnect";

        // ── Notifications (server → client, unsolicited) ─────────────────────
        public const string ConnectedNotif = "eventConnected";
        public const string DisconnectedNotif = "eventDisconnected";
        public const string AddedToTopicNotif = "eventAddedToTopic";
        public const string RemovedFromTopicNotif = "eventRemovedFromTopic";
        public const string TopicDeletedNotif = "eventTopicDeleted";
        public const string NewChatNotif = "eventNewChat";
        public const string ReadChatNotif = "eventReadChat";
        public const string BanChatNotif = "eventBanChat";
        public const string UnbanChatNotif = "eventUnbanChat";
        public const string TopicBanChatNotif = "eventTopicBanChat";
        public const string TopicUnbanChatNotif = "eventTopicUnbanChat";
        public const string TopicUpdatedNotif = "eventTopicUpdated";
        public const string UserMutedNotif = "eventUserMuted";
        public const string UserUnmutedNotif = "eventUserUnmuted";
        public const string NewSystemMessageNotif = "eventNewSystemMessage";
        public const string ServerShutdownNotif = "eventServerShutdown";
    }
}