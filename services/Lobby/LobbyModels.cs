// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace AccelByte.SDK.Services.Lobby.Models
{
    /// <summary>Aggregated presence counts by availability status and individual presence records for a set of queried users.</summary>
    public class HandlersGetUsersPresenceResponse
    {
        /// <summary>Number of users with away availability status.</summary>
        [JsonProperty("away")]
        public int Away { get; set; }
        /// <summary>Number of users with busy availability status.</summary>
        [JsonProperty("busy")]
        public int Busy { get; set; }
        /// <summary>Individual presence records for each queried user.</summary>
        [JsonProperty("data")]
        public List<HandlersUserPresence> Data { get; set; }
        /// <summary>Number of users with invisible availability status.</summary>
        [JsonProperty("invisible")]
        public int Invisible { get; set; }
        /// <summary>Number of users with offline availability status.</summary>
        [JsonProperty("offline")]
        public int Offline { get; set; }
        /// <summary>Number of users with online availability status.</summary>
        [JsonProperty("online")]
        public int Online { get; set; }
    }

    /// <summary>Presence record for a single user, including current availability, activity, platform, and last seen time.</summary>
    public class HandlersUserPresence
    {
        /// <summary>User-defined activity string, such as the current in-game activity or status text.</summary>
        [JsonProperty("activity")]
        public string Activity { get; set; }
        /// <summary>Availability status of the user, such as online, offline, away, busy, or invisible.</summary>
        [JsonProperty("availability")]
        public string Availability { get; set; }
        /// <summary>Timestamp when the user was last seen online. Format: ISO 8601.</summary>
        [JsonProperty("lastSeenAt")]
        public string LastSeenAt { get; set; }
        /// <summary>Namespace the user belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Platform the user is currently active on, such as steam, psn, or xbox.</summary>
        [JsonProperty("platform")]
        public string Platform { get; set; }
        /// <summary>Unique identifier for the user.</summary>
        [JsonProperty("userID")]
        public string UserID { get; set; }
    }

    /// <summary>Declares a loggable application message with its code, section, service, and attribute metadata.</summary>
    public class LogAppMessageDeclaration
    {
        /// <summary>List of attribute keys associated with this message.</summary>
        [JsonProperty("Attributes")]
        public List<string> Attributes { get; set; }
        /// <summary>Code identifying this message type.</summary>
        [JsonProperty("Code")]
        public string Code { get; set; }
        /// <summary>Human-readable name for the message code.</summary>
        [JsonProperty("CodeName")]
        public string CodeName { get; set; }
        /// <summary>Application section that emits this message.</summary>
        [JsonProperty("Section")]
        public string Section { get; set; }
        /// <summary>Service name that emits this message.</summary>
        [JsonProperty("Service")]
        public string Service { get; set; }
        /// <summary>Message text template.</summary>
        [JsonProperty("Text")]
        public string Text { get; set; }
    }

    /// <summary>Log configuration for the service, controlling log level, database log level, slow query threshold, and socket logging.</summary>
    public class LogconfigConfiguration
    {
        /// <summary>Log level for the application.</summary>
        [JsonProperty("logLevel")]
        public LogconfigConfigurationLogLevel? LogLevel { get; set; }
        /// <summary>Log level for database queries.</summary>
        [JsonProperty("logLevelDB")]
        public LogconfigConfigurationLogLevelDB? LogLevelDB { get; set; }
        /// <summary>Threshold in milliseconds above which the system marks database queries as slow.</summary>
        [JsonProperty("slowQueryThreshold")]
        public long? SlowQueryThreshold { get; set; }
        /// <summary>Whether socket-level logging is active.</summary>
        [JsonProperty("socketLogEnabled")]
        public bool? SocketLogEnabled { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum LogconfigConfigurationLogLevel
    {
        [EnumMember(Value = "debug")]
        Debug,
        [EnumMember(Value = "error")]
        Error,
        [EnumMember(Value = "fatal")]
        Fatal,
        [EnumMember(Value = "info")]
        Info,
        [EnumMember(Value = "panic")]
        Panic,
        [EnumMember(Value = "trace")]
        Trace,
        [EnumMember(Value = "warning")]
        Warning
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum LogconfigConfigurationLogLevelDB
    {
        [EnumMember(Value = "debug")]
        Debug,
        [EnumMember(Value = "error")]
        Error,
        [EnumMember(Value = "fatal")]
        Fatal,
        [EnumMember(Value = "info")]
        Info,
        [EnumMember(Value = "panic")]
        Panic,
        [EnumMember(Value = "trace")]
        Trace,
        [EnumMember(Value = "warning")]
        Warning
    }

    /// <summary>List of friend user IDs for a bulk friend operation.</summary>
    public class ModelBulkFriendsRequest
    {
        /// <summary>User IDs of the friends to add or remove in bulk.</summary>
        [JsonProperty("friendIds")]
        public List<string> FriendIds { get; set; }
    }

    /// <summary>Result of a bulk friend operation indicating how many records the operation affected.</summary>
    public class ModelBulkFriendsResponse
    {
        /// <summary>Number of friend records created or deleted.</summary>
        [JsonProperty("rowsAffected")]
        public int RowsAffected { get; set; }
    }

    /// <summary>Request to send a freeform notification message to a list of users.</summary>
    public class ModelBulkUsersFreeFormNotificationRequest
    {
        /// <summary>Free form message</summary>
        [JsonProperty("message")]
        public string Message { get; set; }
        /// <summary>Topic name used to target the notification.</summary>
        [JsonProperty("topicName")]
        public string TopicName { get; set; }
        /// <summary>User IDs of the notification recipients.</summary>
        [JsonProperty("userIds")]
        public List<string> UserIds { get; set; }
    }

    /// <summary>Request to create a new notification template with content, language, and identifier.</summary>
    public class ModelCreateTemplateRequest
    {
        /// <summary>Template content, use handle bar {{key}} for replaceable context</summary>
        [JsonProperty("templateContent")]
        public string TemplateContent { get; set; }
        /// <summary>Template language, follows IETF BCP 47 standard</summary>
        [JsonProperty("templateLanguage")]
        public string TemplateLanguage { get; set; }
        /// <summary>Template identifier; accepts only alphabetic characters and hyphens.</summary>
        [JsonProperty("templateSlug")]
        public string TemplateSlug { get; set; }
    }

    /// <summary>Request to create a new notification topic with a name and description.</summary>
    public class ModelCreateTopicRequest
    {
        /// <summary>Topic description</summary>
        [JsonProperty("description")]
        public string Description { get; set; }
        /// <summary>Topic name, should be alphabets, no special char except underscore, uppercase and no spacing</summary>
        [JsonProperty("topic")]
        public string Topic { get; set; }
    }

    /// <summary>Request to create a new notification topic with a name and description.</summary>
    public class ModelCreateTopicRequestV1
    {
        /// <summary>Topic description</summary>
        [JsonProperty("description")]
        public string Description { get; set; }
        /// <summary>Topic name, should be alphabets, no special char except underscore, uppercase and no spacing</summary>
        [JsonProperty("topicName")]
        public string TopicName { get; set; }
    }

    /// <summary>Request to send a freeform notification to all connected users in a namespace.</summary>
    public class ModelFreeFormNotificationRequest
    {
        /// <summary>Free form message</summary>
        [JsonProperty("message")]
        public string Message { get; set; }
        /// <summary>Topic name used to target the notification.</summary>
        [JsonProperty("topic")]
        public string Topic { get; set; }
    }

    /// <summary>Request to send a freeform notification to all connected users in a namespace.</summary>
    public class ModelFreeFormNotificationRequestV1
    {
        /// <summary>Free form message</summary>
        [JsonProperty("message")]
        public string Message { get; set; }
        /// <summary>Topic name used to target the notification.</summary>
        [JsonProperty("topicName")]
        public string TopicName { get; set; }
    }

    /// <summary>Friendship connection record linking a friend to the subject user.</summary>
    public class ModelFriendshipConnection
    {
        /// <summary>AccelByte user ID of the friend.</summary>
        [JsonProperty("friendId")]
        public string FriendId { get; set; }
        /// <summary>AccelByte user ID of the subject (the user who has the friend).</summary>
        [JsonProperty("subjectId")]
        public string SubjectId { get; set; }
    }

    /// <summary>Paginated list of friendship connections for a user.</summary>
    public class ModelFriendshipConnectionResponse
    {
        /// <summary>List of friendship connection records.</summary>
        [JsonProperty("data")]
        public List<ModelFriendshipConnection> Data { get; set; }
        [JsonProperty("paging")]
        public ModelPagination Paging { get; set; }
    }

    /// <summary>Friend record linking a user to their platform identifier.</summary>
    public class ModelFriendWithPlatform
    {
        /// <summary>Third-party platform identifier.</summary>
        [JsonProperty("platformId")]
        public string PlatformId { get; set; }
        /// <summary>AccelByte user ID of the friend.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Paginated list of notification template localizations for a given template slug.</summary>
    public class ModelGetAllNotificationTemplateSlugResp
    {
        /// <summary>List of template localization records.</summary>
        [JsonProperty("data")]
        public List<ModelLocalization> Data { get; set; }
        [JsonProperty("paging")]
        public ModelPagination Paging { get; set; }
    }

    /// <summary>Paginated list of notification topics in a namespace.</summary>
    public class ModelGetAllNotificationTopicsResponse
    {
        /// <summary>List of notification topic records.</summary>
        [JsonProperty("data")]
        public List<ModelNotificationTopicResponseV1> Data { get; set; }
        [JsonProperty("paging")]
        public ModelPagination Paging { get; set; }
    }

    /// <summary>Paginated list of a user's friends, including platform information and friendship timestamps.</summary>
    public class ModelGetFriendsResponse
    {
        /// <summary>AccelByte user IDs of the friends.</summary>
        [JsonProperty("friendIDs")]
        public List<string> FriendIDs { get; set; }
        /// <summary>Friend records including platform information.</summary>
        [JsonProperty("friends")]
        public List<ModelFriendWithPlatform>? Friends { get; set; }
        /// <summary>Timestamps indicating when each friendship began. Format: ISO 8601.</summary>
        [JsonProperty("friendsSinceTimes")]
        public List<DateTime> FriendsSinceTimes { get; set; }
        [JsonProperty("paging")]
        public ModelPagination Paging { get; set; }
    }

    /// <summary>Paginated list of a user's friends, including platform information.</summary>
    public class ModelGetUserFriendsResponse
    {
        /// <summary>AccelByte user IDs of the friends.</summary>
        [JsonProperty("friendIDs")]
        public List<string> FriendIDs { get; set; }
        /// <summary>Friend records including platform information.</summary>
        [JsonProperty("friends")]
        public List<ModelFriendWithPlatform>? Friends { get; set; }
        [JsonProperty("paging")]
        public ModelPagination Paging { get; set; }
    }

    /// <summary>Paginated list of pending incoming friend requests for the current user.</summary>
    public class ModelGetUserIncomingFriendsResponse
    {
        /// <summary>AccelByte user IDs of users who sent friend requests.</summary>
        [JsonProperty("friendIDs")]
        public List<string> FriendIDs { get; set; }
        [JsonProperty("paging")]
        public ModelPagination Paging { get; set; }
    }

    /// <summary>Paginated list of a user's pending outgoing friend requests.</summary>
    public class ModelGetUserOutgoingFriendsResponse
    {
        /// <summary>AccelByte user IDs of users who received friend requests.</summary>
        [JsonProperty("friendIDs")]
        public List<string> FriendIDs { get; set; }
        [JsonProperty("paging")]
        public ModelPagination Paging { get; set; }
    }

    /// <summary>Incoming friend request record with the requester's user ID and request timestamp.</summary>
    public class ModelIncomingFriendsWithTimeData
    {
        /// <summary>AccelByte user ID of the user who sent the friend request.</summary>
        [JsonProperty("friendId")]
        public string FriendId { get; set; }
        /// <summary>Timestamp when the sender submitted the friend request. Format: ISO 8601.</summary>
        [JsonProperty("requestedAt")]
        public string RequestedAt { get; set; }
    }

    /// <summary>List of friends with their associated platform information.</summary>
    public class ModelListBulkUserPlatformsResponse
    {
        /// <summary>Friend records including platform information.</summary>
        [JsonProperty("data")]
        public List<ModelUserWithPlatformInfo> Data { get; set; }
    }

    /// <summary>Paginated list of incoming friend requests with request timestamps.</summary>
    public class ModelLoadIncomingFriendsWithTimeResponse
    {
        /// <summary>List of incoming friend request records.</summary>
        [JsonProperty("data")]
        public List<ModelIncomingFriendsWithTimeData> Data { get; set; }
        [JsonProperty("paging")]
        public ModelPagination Paging { get; set; }
    }

    /// <summary>Paginated list of outgoing friend requests with request timestamps.</summary>
    public class ModelLoadOutgoingFriendsWithTimeResponse
    {
        /// <summary>List of outgoing friend request records.</summary>
        [JsonProperty("data")]
        public List<ModelOutgoingFriendsWithTimeData> Data { get; set; }
        [JsonProperty("paging")]
        public ModelPagination Paging { get; set; }
    }

    /// <summary>Notification template localization record for a specific language, including draft and publish timestamps.</summary>
    public class ModelLocalization
    {
        /// <summary>Timestamp when the template localization was last saved as a draft. Format: ISO 8601.</summary>
        [JsonProperty("lastDraftAt")]
        public string LastDraftAt { get; set; }
        /// <summary>Timestamp when the template localization was last published. Format: ISO 8601.</summary>
        [JsonProperty("lastPublishedAt")]
        public string LastPublishedAt { get; set; }
        [JsonProperty("templateContent")]
        public ModelTemplateContent TemplateContent { get; set; }
        /// <summary>Language code for this localization, following IETF BCP 47.</summary>
        [JsonProperty("templateLanguage")]
        public string TemplateLanguage { get; set; }
    }

    /// <summary>Request to sync native platform friends with AccelByte friends.</summary>
    public class ModelNativeFriendRequest
    {
        /// <summary>Whether the sync runs at login.</summary>
        [JsonProperty("isLogin")]
        public bool IsLogin { get; set; }
        /// <summary>Third-party platform identifier.</summary>
        [JsonProperty("platformId")]
        public string PlatformId { get; set; }
        /// <summary>Access token from the native platform used to retrieve the friend list.</summary>
        [JsonProperty("platformToken")]
        public string? PlatformToken { get; set; }
        /// <summary>PlayStation Network environment. Required for PSN platforms; use prod for production or np for the test environment.</summary>
        [JsonProperty("psnEnv")]
        public string? PsnEnv { get; set; }
        /// <summary>Whether to remove AccelByte friends who are no longer friends on the native platform.</summary>
        [JsonProperty("syncDeletedFriend")]
        public bool? SyncDeletedFriend { get; set; }
    }

    /// <summary>Result of a native platform friend sync operation for a single platform.</summary>
    public class ModelNativeFriendSyncResponse
    {
        /// <summary>Detail about the sync result, such as an error message.</summary>
        [JsonProperty("detail")]
        public string? Detail { get; set; }
        /// <summary>Third-party platform identifier.</summary>
        [JsonProperty("platformId")]
        public string PlatformId { get; set; }
        /// <summary>Status of the sync operation.</summary>
        [JsonProperty("status")]
        public string Status { get; set; }
    }

    /// <summary>Request to sync native platform blocked users with AccelByte.</summary>
    public class ModelNativeUserBlockRequest
    {
        /// <summary>Third-party platform identifier.</summary>
        [JsonProperty("platformId")]
        public string PlatformId { get; set; }
        /// <summary>PlayStation Network environment. Required for PSN platforms; use prod for production or np for the test environment.</summary>
        [JsonProperty("psnEnv")]
        public string? PsnEnv { get; set; }
    }

    /// <summary>Result of a native platform blocked user sync operation for a single platform.</summary>
    public class ModelNativeUserBlockResponse
    {
        /// <summary>Detail about the block result, such as an error message.</summary>
        [JsonProperty("detail")]
        public string? Detail { get; set; }
        /// <summary>Third-party platform identifier.</summary>
        [JsonProperty("platformId")]
        public string PlatformId { get; set; }
        /// <summary>Status of the blocked user sync operation.</summary>
        [JsonProperty("status")]
        public string Status { get; set; }
    }

    /// <summary>Notification message delivered to a user or party.</summary>
    public class ModelNotification
    {
        /// <summary>Sender's user ID or service identifier.</summary>
        [JsonProperty("from")]
        public string? From { get; set; }
        /// <summary>Notification content as a JSON-encoded string.</summary>
        [JsonProperty("payload")]
        public string? Payload { get; set; }
        /// <summary>Timestamp when the service sent the notification, in milliseconds since epoch.</summary>
        [JsonProperty("sentAtMs")]
        public long? SentAtMs { get; set; }
        /// <summary>Recipient's user ID.</summary>
        [JsonProperty("to")]
        public string? To { get; set; }
        /// <summary>Topic name associated with this notification.</summary>
        [JsonProperty("topic")]
        public string? Topic { get; set; }
        /// <summary>Notification type identifier.</summary>
        [JsonProperty("type")]
        public string Type { get; set; }
    }

    /// <summary>Notification record with metadata for tracking and display.</summary>
    public class ModelNotificationResponse
    {
        /// <summary>Sender's user ID or service identifier.</summary>
        [JsonProperty("from")]
        public string? From { get; set; }
        /// <summary>Unique identifier for the notification.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }
        /// <summary>Lobby session ID associated with this notification.</summary>
        [JsonProperty("lobbySessionID")]
        public string? LobbySessionID { get; set; }
        /// <summary>Login category of the session that received the notification.</summary>
        [JsonProperty("loginType")]
        public string? LoginType { get; set; }
        /// <summary>Notification content as a JSON-encoded string.</summary>
        [JsonProperty("payload")]
        public string? Payload { get; set; }
        /// <summary>Disconnect code that triggered a reconnect, if applicable.</summary>
        [JsonProperty("reconnectFromCode")]
        public int? ReconnectFromCode { get; set; }
        /// <summary>Timestamp when the service sent the notification. Format: ISO 8601.</summary>
        [JsonProperty("sentAt")]
        public string? SentAt { get; set; }
        /// <summary>Unique sequence identifier for deduplication and ordering.</summary>
        [JsonProperty("sequenceID")]
        public int SequenceID { get; set; }
        /// <summary>Incremental sequence number within the current session.</summary>
        [JsonProperty("sequenceNumber")]
        public int SequenceNumber { get; set; }
        /// <summary>Recipient's user ID.</summary>
        [JsonProperty("to")]
        public string? To { get; set; }
        /// <summary>Topic name associated with this notification.</summary>
        [JsonProperty("topic")]
        public string? Topic { get; set; }
        /// <summary>Notification type identifier.</summary>
        [JsonProperty("type")]
        public string Type { get; set; }
    }

    /// <summary>List of notification messages.</summary>
    public class ModelNotificationsResponse
    {
        /// <summary>Notification records.</summary>
        [JsonProperty("data")]
        public List<ModelNotification> Data { get; set; }
    }

    /// <summary>Notification template with its localizations grouped by slug.</summary>
    public class ModelNotificationTemplateResponse
    {
        /// <summary>List of localizations for this template, one per language.</summary>
        [JsonProperty("templateLocalizations")]
        public List<ModelLocalization> TemplateLocalizations { get; set; }
        /// <summary>Unique identifier for the template.</summary>
        [JsonProperty("templateSlug")]
        public string TemplateSlug { get; set; }
    }

    /// <summary>Notification topic record with its name, namespace, and description.</summary>
    public class ModelNotificationTopicResponse
    {
        /// <summary>Timestamp when the system created the topic, in seconds since epoch.</summary>
        [JsonProperty("createdAt")]
        public long CreatedAt { get; set; }
        [JsonProperty("description")]
        public string Description { get; set; }
        /// <summary>Namespace the topic belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Topic name, should be alphabets, no special char except underscore, uppercase and no spacing</summary>
        [JsonProperty("topic")]
        public string Topic { get; set; }
    }

    /// <summary>Notification topic record with its name, namespace, and description.</summary>
    public class ModelNotificationTopicResponseV1
    {
        /// <summary>Timestamp when the system created the topic, in seconds since epoch.</summary>
        [JsonProperty("createdAt")]
        public long CreatedAt { get; set; }
        [JsonProperty("description")]
        public string Description { get; set; }
        /// <summary>Namespace the topic belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Topic name, should be alphabets, no special char except underscore, uppercase and no spacing</summary>
        [JsonProperty("topicName")]
        public string TopicName { get; set; }
    }

    /// <summary>Request to send a templated notification to a party or user.</summary>
    public class ModelNotificationWithTemplateRequest
    {
        /// <summary>Key-value map providing values for each template variable in the template.</summary>
        [JsonProperty("templateContext")]
        public Dictionary<string, string> TemplateContext { get; set; }
        /// <summary>Language code of the template localization to use, following IETF BCP 47.</summary>
        [JsonProperty("templateLanguage")]
        public string TemplateLanguage { get; set; }
        /// <summary>Identifier of the template to use. Publish the template before use.</summary>
        [JsonProperty("templateSlug")]
        public string TemplateSlug { get; set; }
        /// <summary>Topic name used to target the notification.</summary>
        [JsonProperty("topic")]
        public string Topic { get; set; }
    }

    /// <summary>Request to send a templated notification to a party or user.</summary>
    public class ModelNotificationWithTemplateRequestV1
    {
        /// <summary>Key-value map providing values for each template variable in the template.</summary>
        [JsonProperty("templateContext")]
        public Dictionary<string, string> TemplateContext { get; set; }
        /// <summary>Language code of the template localization to use, following IETF BCP 47.</summary>
        [JsonProperty("templateLanguage")]
        public string TemplateLanguage { get; set; }
        /// <summary>Identifier of the template to use. Publish the template before use.</summary>
        [JsonProperty("templateSlug")]
        public string TemplateSlug { get; set; }
        /// <summary>Topic name used to target the notification.</summary>
        [JsonProperty("topicName")]
        public string TopicName { get; set; }
    }

    /// <summary>Outgoing friend request record with the recipient's user ID and request timestamp.</summary>
    public class ModelOutgoingFriendsWithTimeData
    {
        /// <summary>AccelByte user ID of the user who received the friend request.</summary>
        [JsonProperty("friendId")]
        public string FriendId { get; set; }
        /// <summary>Timestamp when the user sent the friend request. Format: ISO 8601.</summary>
        [JsonProperty("requestedAt")]
        public string RequestedAt { get; set; }
    }

    /// <summary>Pagination cursor URLs for navigating result sets.</summary>
    public class ModelPagination
    {
        /// <summary>URL for the first page of results.</summary>
        [JsonProperty("first")]
        public string First { get; set; }
        /// <summary>URL for the last page of results.</summary>
        [JsonProperty("last")]
        public string Last { get; set; }
        /// <summary>URL for the next page of results.</summary>
        [JsonProperty("next")]
        public string Next { get; set; }
        /// <summary>URL for the previous page of results.</summary>
        [JsonProperty("previous")]
        public string Previous { get; set; }
    }

    /// <summary>Request to query presence status for a list of users.</summary>
    public class ModelRequestUserPresence
    {
        /// <summary>AccelByte user IDs to query presence for.</summary>
        [JsonProperty("userIDs")]
        public List<string>? UserIDs { get; set; }
    }

    /// <summary>Draft and published content versions of a notification template localization.</summary>
    public class ModelTemplateContent
    {
        /// <summary>Draft content of the template, not yet published.</summary>
        [JsonProperty("draft")]
        public string Draft { get; set; }
        /// <summary>Published content of the template currently in use.</summary>
        [JsonProperty("published")]
        public string Published { get; set; }
    }

    /// <summary>Paginated list of notification topics in a namespace.</summary>
    public class ModelTopicByNamespacesResponse
    {
        /// <summary>URL for the first page of results.</summary>
        [JsonProperty("first")]
        public string First { get; set; }
        /// <summary>URL for the last page of results.</summary>
        [JsonProperty("last")]
        public string Last { get; set; }
        /// <summary>URL for the next page of results.</summary>
        [JsonProperty("next")]
        public string Next { get; set; }
        /// <summary>URL for the previous page of results.</summary>
        [JsonProperty("previous")]
        public string Previous { get; set; }
        /// <summary>List of notification topic records.</summary>
        [JsonProperty("topics")]
        public List<ModelNotificationTopicResponse> Topics { get; set; }
    }

    /// <summary>Request to update the content of a notification template localization.</summary>
    public class ModelUpdateTemplateRequest
    {
        /// <summary>New template content, using handlebar syntax for dynamic values.</summary>
        [JsonProperty("templateContent")]
        public string TemplateContent { get; set; }
    }

    /// <summary>Request to update the description of a notification topic.</summary>
    public class ModelUpdateTopicRequest
    {
        /// <summary>Topic description</summary>
        [JsonProperty("description")]
        public string Description { get; set; }
    }

    /// <summary>Request to accept a pending incoming friend request.</summary>
    public class ModelUserAcceptFriendRequest
    {
        /// <summary>AccelByte user ID of the user whose friend request to accept.</summary>
        [JsonProperty("friendId")]
        public string FriendId { get; set; }
    }

    /// <summary>Request to cancel a pending outgoing friend request.</summary>
    public class ModelUserCancelFriendRequest
    {
        /// <summary>AccelByte user ID of the user whose friend request to cancel.</summary>
        [JsonProperty("friendId")]
        public string FriendId { get; set; }
    }

    /// <summary>Friendship status between the current user and another user.</summary>
    public class ModelUserGetFriendshipStatusResponse
    {
        /// <summary>Numeric code representing the friendship status.</summary>
        [JsonProperty("code")]
        public int Code { get; set; }
        /// <summary>Human-readable label for the friendship status, such as friend, outgoing, or incoming.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
    }

    /// <summary>Platform information for a user on a third-party platform.</summary>
    public class ModelUserPlatformInfo
    {
        /// <summary>Display name of the user on the platform.</summary>
        [JsonProperty("platformDisplayName")]
        public string PlatformDisplayName { get; set; }
        /// <summary>Name of the third-party platform.</summary>
        [JsonProperty("platformName")]
        public string PlatformName { get; set; }
        /// <summary>User identifier on the third-party platform.</summary>
        [JsonProperty("platformUserId")]
        public string PlatformUserId { get; set; }
    }

    /// <summary>Request to reject a pending incoming friend request.</summary>
    public class ModelUserRejectFriendRequest
    {
        /// <summary>AccelByte user ID of the user whose friend request to reject.</summary>
        [JsonProperty("friendId")]
        public string FriendId { get; set; }
    }

    /// <summary>Request to send a friend request to another user.</summary>
    public class ModelUserRequestFriendRequest
    {
        /// <summary>AccelByte user ID of the user to send a friend request to.</summary>
        [JsonProperty("friendId")]
        public string? FriendId { get; set; }
        /// <summary>Public ID of the user to send a friend request to. Used as an alternative to friendId.</summary>
        [JsonProperty("friendPublicId")]
        public string? FriendPublicId { get; set; }
        /// <summary>Optional key-value metadata attached to the friend request.</summary>
        [JsonProperty("metadata")]
        public Dictionary<string, string>? Metadata { get; set; }
    }

    /// <summary>Request to remove an existing friend.</summary>
    public class ModelUserUnfriendRequest
    {
        /// <summary>AccelByte user ID of the friend to remove.</summary>
        [JsonProperty("friendId")]
        public string FriendId { get; set; }
    }

    /// <summary>User profile with display information and linked platform accounts.</summary>
    public class ModelUserWithPlatformInfo
    {
        /// <summary>URL of the user's avatar image.</summary>
        [JsonProperty("avatarUrl")]
        public string AvatarUrl { get; set; }
        /// <summary>User-facing display name.</summary>
        [JsonProperty("displayName")]
        public string DisplayName { get; set; }
        /// <summary>List of linked third-party platform accounts.</summary>
        [JsonProperty("platformInfos")]
        public List<ModelUserPlatformInfo> PlatformInfos { get; set; }
        /// <summary>AccelByte user ID.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
        /// <summary>Unique username for the user.</summary>
        [JsonProperty("username")]
        public string? Username { get; set; }
    }

    /// <summary>Record of a player who has blocked the current user.</summary>
    public class ModelsBlockedByPlayerData
    {
        /// <summary>Timestamp when the block took effect. Format: ISO 8601.</summary>
        [JsonProperty("blockedAt")]
        public string BlockedAt { get; set; }
        /// <summary>AccelByte user ID of the player who blocked the current user.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Record of a player that the current user has blocked.</summary>
    public class ModelsBlockedPlayerData
    {
        /// <summary>Timestamp when the block took effect. Format: ISO 8601.</summary>
        [JsonProperty("blockedAt")]
        public string BlockedAt { get; set; }
        /// <summary>AccelByte user ID of the blocked player.</summary>
        [JsonProperty("blockedUserId")]
        public string BlockedUserId { get; set; }
    }

    /// <summary>Request to block a player by user ID.</summary>
    public class ModelsBlockPlayerRequest
    {
        /// <summary>AccelByte user ID of the player to block.</summary>
        [JsonProperty("blockedUserId")]
        public string BlockedUserId { get; set; }
    }

    /// <summary>Lobby service configuration for a namespace, controlling connection behavior, rate limits, party settings, and feature flags.</summary>
    public class ModelsConfig
    {
        /// <summary>Whether users who are not connected to the lobby can receive party invitations.</summary>
        [JsonProperty("allowInviteNonConnectedUser")]
        public bool? AllowInviteNonConnectedUser { get; set; }
        /// <summary>Whether users can join a party while matchmaking is in progress.</summary>
        [JsonProperty("allowJoinPartyDuringMatchmaking")]
        public bool? AllowJoinPartyDuringMatchmaking { get; set; }
        /// <summary>Whether users are automatically removed from their party when they disconnect.</summary>
        [JsonProperty("autoKickOnDisconnect")]
        public bool? AutoKickOnDisconnect { get; set; }
        /// <summary>Delay in milliseconds before the server removes a disconnected user from their party.</summary>
        [JsonProperty("autoKickOnDisconnectDelay")]
        public long? AutoKickOnDisconnectDelay { get; set; }
        /// <summary>Whether the server cancels matchmaking tickets when the user disconnects.</summary>
        [JsonProperty("cancelTicketOnDisconnect")]
        public bool? CancelTicketOnDisconnect { get; set; }
        /// <summary>Number of chat messages allowed in a burst before rate limiting applies.</summary>
        [JsonProperty("chatRateLimitBurst")]
        public int? ChatRateLimitBurst { get; set; }
        /// <summary>Duration in nanoseconds for measuring the chat rate limit burst.</summary>
        [JsonProperty("chatRateLimitDuration")]
        public long? ChatRateLimitDuration { get; set; }
        /// <summary>Number of concurrent connected users allowed for this namespace.</summary>
        [JsonProperty("concurrentUsersLimit")]
        public int? ConcurrentUsersLimit { get; set; }
        /// <summary>Whether joining a party disables party invitations.</summary>
        [JsonProperty("disableInvitationOnJoinParty")]
        public bool? DisableInvitationOnJoinParty { get; set; }
        /// <summary>Whether the server retains the old socket connection when a user reconnects instead of removing it.</summary>
        [JsonProperty("disableRemoveSocketOldConnection")]
        public bool? DisableRemoveSocketOldConnection { get; set; }
        /// <summary>Whether in-lobby chat is active for this namespace.</summary>
        [JsonProperty("enableChat")]
        public bool? EnableChat { get; set; }
        /// <summary>Whether users must pass entitlement verification before connecting to the lobby.</summary>
        [JsonProperty("entitlementCheck")]
        public bool? EntitlementCheck { get; set; }
        /// <summary>Item ID of the entitlement users must hold when entitlement check is active.</summary>
        [JsonProperty("entitlementItemID")]
        public string? EntitlementItemID { get; set; }
        /// <summary>Number of general lobby requests allowed in a burst before rate limiting applies.</summary>
        [JsonProperty("generalRateLimitBurst")]
        public int? GeneralRateLimitBurst { get; set; }
        /// <summary>Duration in nanoseconds for measuring the general rate limit burst.</summary>
        [JsonProperty("generalRateLimitDuration")]
        public long? GeneralRateLimitDuration { get; set; }
        /// <summary>Whether the user's presence activity persists after disconnecting.</summary>
        [JsonProperty("keepPresenceActivityOnDisconnect")]
        public bool? KeepPresenceActivityOnDisconnect { get; set; }
        /// <summary>Time in seconds to wait for a dedicated server to become available.</summary>
        [JsonProperty("maxDSWaitTime")]
        public long MaxDSWaitTime { get; set; }
        /// <summary>Number of friends a user can have in this namespace.</summary>
        [JsonProperty("maxFriendsLimit")]
        public int? MaxFriendsLimit { get; set; }
        /// <summary>Number of members allowed in a party.</summary>
        [JsonProperty("maxPartyMember")]
        public int? MaxPartyMember { get; set; }
        /// <summary>Namespace this configuration applies to.</summary>
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        /// <summary>Whether profanity filtering is active for chat messages.</summary>
        [JsonProperty("profanityFilter")]
        public bool? ProfanityFilter { get; set; }
        /// <summary>Timeout in seconds for players to confirm readiness before the server cancels the match.</summary>
        [JsonProperty("readyConsentTimeout")]
        public long? ReadyConsentTimeout { get; set; }
        /// <summary>Size in bytes of request metadata attached to matchmaking tickets.</summary>
        [JsonProperty("requestMetadataMaxSize")]
        public int? RequestMetadataMaxSize { get; set; }
        /// <summary>Delay in seconds before a disconnected user's session is fully unregistered.</summary>
        [JsonProperty("unregisterDelay")]
        public long UnregisterDelay { get; set; }
        [JsonProperty("wsReadTimeout")]
        public long? WsReadTimeout { get; set; }
    }

    /// <summary>List of lobby service configurations across namespaces.</summary>
    public class ModelsConfigList
    {
        /// <summary>Lobby configuration records.</summary>
        [JsonProperty("configs")]
        public List<ModelsConfig> Configs { get; set; }
    }

    /// <summary>Request to create or update the lobby service configuration for a namespace.</summary>
    public class ModelsConfigReq
    {
        /// <summary>Whether users who are not connected to the lobby can receive party invitations.</summary>
        [JsonProperty("allowInviteNonConnectedUser")]
        public bool? AllowInviteNonConnectedUser { get; set; }
        /// <summary>Whether users can join a party while matchmaking is in progress.</summary>
        [JsonProperty("allowJoinPartyDuringMatchmaking")]
        public bool? AllowJoinPartyDuringMatchmaking { get; set; }
        /// <summary>Whether users are automatically removed from their party when they disconnect.</summary>
        [JsonProperty("autoKickOnDisconnect")]
        public bool? AutoKickOnDisconnect { get; set; }
        /// <summary>Delay in milliseconds before the server removes a disconnected user from their party.</summary>
        [JsonProperty("autoKickOnDisconnectDelay")]
        public long? AutoKickOnDisconnectDelay { get; set; }
        /// <summary>Whether the server cancels matchmaking tickets when the user disconnects.</summary>
        [JsonProperty("cancelTicketOnDisconnect")]
        public bool? CancelTicketOnDisconnect { get; set; }
        /// <summary>Number of chat messages allowed in a burst before rate limiting applies.</summary>
        [JsonProperty("chatRateLimitBurst")]
        public int? ChatRateLimitBurst { get; set; }
        /// <summary>Duration in nanoseconds for measuring the chat rate limit burst.</summary>
        [JsonProperty("chatRateLimitDuration")]
        public long? ChatRateLimitDuration { get; set; }
        /// <summary>Number of concurrent connected users allowed for this namespace.</summary>
        [JsonProperty("concurrentUsersLimit")]
        public int? ConcurrentUsersLimit { get; set; }
        /// <summary>Whether joining a party disables party invitations.</summary>
        [JsonProperty("disableInvitationOnJoinParty")]
        public bool? DisableInvitationOnJoinParty { get; set; }
        /// <summary>Whether in-lobby chat is active for this namespace.</summary>
        [JsonProperty("enableChat")]
        public bool? EnableChat { get; set; }
        /// <summary>Whether users must pass entitlement verification before connecting to the lobby.</summary>
        [JsonProperty("entitlementCheck")]
        public bool? EntitlementCheck { get; set; }
        /// <summary>Item ID of the entitlement users must hold when entitlement check is active.</summary>
        [JsonProperty("entitlementItemID")]
        public string? EntitlementItemID { get; set; }
        /// <summary>Number of general lobby requests allowed in a burst before rate limiting applies.</summary>
        [JsonProperty("generalRateLimitBurst")]
        public int? GeneralRateLimitBurst { get; set; }
        /// <summary>Duration in nanoseconds for measuring the general rate limit burst.</summary>
        [JsonProperty("generalRateLimitDuration")]
        public long? GeneralRateLimitDuration { get; set; }
        /// <summary>Whether the user's presence activity persists after disconnecting.</summary>
        [JsonProperty("keepPresenceActivityOnDisconnect")]
        public bool? KeepPresenceActivityOnDisconnect { get; set; }
        /// <summary>Time in seconds to wait for a dedicated server to become available.</summary>
        [JsonProperty("maxDSWaitTime")]
        public long? MaxDSWaitTime { get; set; }
        /// <summary>Number of friends a user can have in this namespace.</summary>
        [JsonProperty("maxFriendsLimit")]
        public int? MaxFriendsLimit { get; set; }
        /// <summary>Number of members allowed in a party.</summary>
        [JsonProperty("maxPartyMember")]
        public int? MaxPartyMember { get; set; }
        /// <summary>Whether profanity filtering is active for chat messages.</summary>
        [JsonProperty("profanityFilter")]
        public bool? ProfanityFilter { get; set; }
        /// <summary>Timeout in seconds for players to confirm readiness before the server cancels the match.</summary>
        [JsonProperty("readyConsentTimeout")]
        public long? ReadyConsentTimeout { get; set; }
        /// <summary>Size in bytes of request metadata attached to matchmaking tickets.</summary>
        [JsonProperty("requestMetadataMaxSize")]
        public int? RequestMetadataMaxSize { get; set; }
        /// <summary>Delay in seconds before a disconnected user's session is fully unregistered.</summary>
        [JsonProperty("unregisterDelay")]
        public long? UnregisterDelay { get; set; }
        [JsonProperty("wsReadTimeout")]
        public long? WsReadTimeout { get; set; }
    }

    /// <summary>List of players who have blocked the specified user.</summary>
    public class ModelsGetAllPlayerBlockedByUsersResponse
    {
        /// <summary>Records of players who have blocked this user.</summary>
        [JsonProperty("data")]
        public List<ModelsBlockedByPlayerData> Data { get; set; }
    }

    /// <summary>List of players blocked by the specified user.</summary>
    public class ModelsGetAllPlayerBlockedUsersResponse
    {
        /// <summary>Records of players blocked by this user.</summary>
        [JsonProperty("data")]
        public List<ModelsBlockedPlayerData> Data { get; set; }
    }

    /// <summary>Request to retrieve blocked player lists for users in bulk.</summary>
    public class ModelsGetBulkAllPlayerBlockedUsersRequest
    {
        /// <summary>AccelByte user IDs to retrieve blocked player lists for.</summary>
        [JsonProperty("listBlockedUserId")]
        public List<string> ListBlockedUserId { get; set; }
    }

    /// <summary>Map of user IDs to their respective blocked player lists.</summary>
    public class ModelsGetBulkAllPlayerBlockedUsersResponse
    {
        /// <summary>Map of user ID to list of blocked player records.</summary>
        [JsonProperty("data")]
        public Dictionary<string, List<ModelsBlockedPlayerData>> Data { get; set; }
    }

    /// <summary>Current number of players connected to the lobby.</summary>
    public class ModelsGetLobbyCcuResponse
    {
        /// <summary>Number of players currently connected to the lobby.</summary>
        [JsonProperty("countCurrentUsers")]
        public int CountCurrentUsers { get; set; }
    }

    /// <summary>Result of a configuration import operation, categorizing each namespace config by outcome.</summary>
    public class ModelsImportConfigResponse
    {
        /// <summary>Namespace names whose configuration import failed due to errors.</summary>
        [JsonProperty("failedConfigs")]
        public List<string> FailedConfigs { get; set; }
        /// <summary>Namespace names the importer skipped because the configurations had no changes.</summary>
        [JsonProperty("ignoredConfigs")]
        public List<string> IgnoredConfigs { get; set; }
        /// <summary>Namespace names for which the importer created new configurations.</summary>
        [JsonProperty("newConfigs")]
        public List<string> NewConfigs { get; set; }
        /// <summary>Namespace names whose existing configurations the importer replaced.</summary>
        [JsonProperty("replacedConfigs")]
        public List<string> ReplacedConfigs { get; set; }
    }

    /// <summary>Request to block players in a single operation.</summary>
    public class ModelsListBlockedPlayerRequest
    {
        /// <summary>AccelByte user IDs of the players to block.</summary>
        [JsonProperty("listBlockedUserId")]
        public List<string> ListBlockedUserId { get; set; }
    }

    /// <summary>Request to unblock players in a single operation.</summary>
    public class ModelsListUnblockPlayerRequest
    {
        /// <summary>AccelByte user IDs of the players to unblock.</summary>
        [JsonProperty("listUnblockUserId")]
        public List<string> ListUnblockUserId { get; set; }
    }

    /// <summary>Request to unblock a blocked player.</summary>
    public class ModelsUnblockPlayerRequest
    {
        /// <summary>AccelByte user ID of the player to unblock.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Standard error response containing an error code and message.</summary>
    public class ResponseError
    {
        /// <summary>Numeric error code identifying the specific error condition.</summary>
        [JsonProperty("errorCode")]
        public int ErrorCode { get; set; }
        /// <summary>Human-readable description of the error.</summary>
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
    }

    /// <summary>Standard error response containing an error code and message.</summary>
    public class RestapiErrorResponse
    {
        /// <summary>Numeric error code identifying the specific error condition.</summary>
        [JsonProperty("errorCode")]
        public int ErrorCode { get; set; }
        /// <summary>Human-readable description of the error.</summary>
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
    }

    /// <summary>Standard error response containing an error code and message.</summary>
    public class RestapiErrorResponseBody
    {
        /// <summary>Numeric error code identifying the specific error condition.</summary>
        [JsonProperty("ErrorCode")]
        public int ErrorCode { get; set; }
        /// <summary>Human-readable description of the error.</summary>
        [JsonProperty("ErrorMessage")]
        public string ErrorMessage { get; set; }
    }

}