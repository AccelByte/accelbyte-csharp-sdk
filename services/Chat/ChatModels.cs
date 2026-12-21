// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace AccelByte.SDK.Services.Chat.Models
{
    /// <summary>Parameters for adding a member to a topic.</summary>
    public class ApiAddMemberParams
    {
        /// <summary>Whether the member has admin privileges in the topic. Defaults to false when not specified.</summary>
        [JsonProperty("isAdmin")]
        public bool IsAdmin { get; set; }
    }

    /// <summary>Parameters for creating a namespace group topic.</summary>
    public class ApiCreateNamespaceTopicParams
    {
        /// <summary>Human-readable description of the topic.</summary>
        [JsonProperty("description")]
        public string Description { get; set; }
        /// <summary>Display name of the topic.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
    }

    /// <summary>Parameters for creating a group chat topic.</summary>
    public class ApiCreateTopicParams
    {
        /// <summary>List of user IDs to assign as topic admins.</summary>
        [JsonProperty("admins")]
        public List<string> Admins { get; set; }
        /// <summary>Human-readable description of the topic.</summary>
        [JsonProperty("description")]
        public string Description { get; set; }
        /// <summary>Whether this topic is a channel rather than a direct group. Defaults to false when not specified.</summary>
        [JsonProperty("isChannel")]
        public bool IsChannel { get; set; }
        /// <summary>Whether users can join this topic freely. Defaults to false when not specified.</summary>
        [JsonProperty("isJoinable")]
        public bool IsJoinable { get; set; }
        /// <summary>List of user IDs to add as initial members.</summary>
        [JsonProperty("members")]
        public List<string> Members { get; set; }
        /// <summary>Display name of the topic.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Maximum shards for this topic.</summary>
        [JsonProperty("shardLimit")]
        public int? ShardLimit { get; set; }
        /// <summary>Topic type. Valid values: PERSONAL, GROUP.</summary>
        [JsonProperty("type")]
        public string Type { get; set; }
    }

    /// <summary>Response returned after successfully creating a topic.</summary>
    public class ApiCreateTopicResponse
    {
        /// <summary>Topic creation timestamp. Format: ISO 8601.</summary>
        [JsonProperty("createdAt")]
        public long CreatedAt { get; set; }
        /// <summary>Identifier of the user who created the topic.</summary>
        [JsonProperty("createdBy")]
        public string CreatedBy { get; set; }
        /// <summary>Human-readable description of the topic.</summary>
        [JsonProperty("description")]
        public string Description { get; set; }
        /// <summary>Whether this topic is a channel.</summary>
        [JsonProperty("isChannel")]
        public bool IsChannel { get; set; }
        /// <summary>Whether users can join this topic freely.</summary>
        [JsonProperty("isJoinable")]
        public bool IsJoinable { get; set; }
        /// <summary>Display name of the topic.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Namespace the topic belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Unique identifier for the topic.</summary>
        [JsonProperty("topicId")]
        public string TopicId { get; set; }
        /// <summary>Topic type.</summary>
        [JsonProperty("type")]
        public string Type { get; set; }
    }

    /// <summary>A topic where the current user is muted.</summary>
    public class ApiMutedTopicResponse
    {
        /// <summary>Timestamp when the mute expires. Format: ISO 8601.</summary>
        [JsonProperty("expirationTime")]
        public long ExpirationTime { get; set; }
        /// <summary>Remaining mute duration in seconds.</summary>
        [JsonProperty("remainingTime")]
        public long RemainingTime { get; set; }
        /// <summary>Unique identifier for the topic.</summary>
        [JsonProperty("topicId")]
        public string TopicId { get; set; }
    }

    /// <summary>Request to mute a user in a topic.</summary>
    public class ApiMuteUserRequest
    {
        /// <summary>Mute duration in seconds.</summary>
        [JsonProperty("duration")]
        public int Duration { get; set; }
        /// <summary>Unique identifier for the user to mute.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Parameters for sending a system message to a topic.</summary>
    public class ApiSendChatParams
    {
        /// <summary>Text content of the message.</summary>
        [JsonProperty("message")]
        public string Message { get; set; }
        [JsonProperty("metadata")]
        public List<long> Metadata { get; set; }
    }

    /// <summary>Request to unmute a user in a topic.</summary>
    public class ApiUnmuteUserRequest
    {
        /// <summary>Unique identifier for the user to unmute.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Parameters for updating a group chat topic.</summary>
    public class ApiUpdateTopicParams
    {
        /// <summary>Updated description of the topic.</summary>
        [JsonProperty("description")]
        public string Description { get; set; }
        /// <summary>Whether users can join this topic freely. Defaults to false when not specified.</summary>
        [JsonProperty("isJoinable")]
        public bool IsJoinable { get; set; }
        /// <summary>Updated display name of the topic.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
    }

    /// <summary>Service log message declaration with code and categorisation metadata.</summary>
    public class LogAppMessageDeclaration
    {
        /// <summary>Additional context attributes the log message carries.</summary>
        [JsonProperty("Attributes")]
        public List<string> Attributes { get; set; }
        /// <summary>Numeric code identifying the log message type.</summary>
        [JsonProperty("Code")]
        public string Code { get; set; }
        /// <summary>Human-readable name for the log message code.</summary>
        [JsonProperty("CodeName")]
        public string CodeName { get; set; }
        /// <summary>Log message section or module identifier.</summary>
        [JsonProperty("Section")]
        public string Section { get; set; }
        /// <summary>Service name that generated this log message.</summary>
        [JsonProperty("Service")]
        public string Service { get; set; }
        /// <summary>Human-readable log message text.</summary>
        [JsonProperty("Text")]
        public string Text { get; set; }
    }

    /// <summary>Log configuration settings for the chat service.</summary>
    public class LogconfigConfiguration
    {
        /// <summary>Whether access logging is active for internal operations.</summary>
        [JsonProperty("internalAccessLogEnabled")]
        public bool? InternalAccessLogEnabled { get; set; }
        /// <summary>Log level for the service. Valid values: trace, debug, info, warning, error, fatal, panic.</summary>
        [JsonProperty("logLevel")]
        public LogconfigConfigurationLogLevel? LogLevel { get; set; }
        /// <summary>Log level for database queries. Valid values: trace, debug, info, warning, error, fatal, panic.</summary>
        [JsonProperty("logLevelDB")]
        public LogconfigConfigurationLogLevelDB? LogLevelDB { get; set; }
        /// <summary>Threshold in nanoseconds above which the service logs database queries as slow.</summary>
        [JsonProperty("slowQueryThreshold")]
        public long? SlowQueryThreshold { get; set; }
        /// <summary>Whether socket connection logging is active.</summary>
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

    /// <summary>Result of adding a user to a topic.</summary>
    public class MessageActionAddUserToTopicResult
    {
        /// <summary>Whether the action was successfully processed.</summary>
        [JsonProperty("processed")]
        public long Processed { get; set; }
        /// <summary>Unique identifier for the topic.</summary>
        [JsonProperty("topicId")]
        public string TopicId { get; set; }
        /// <summary>Unique identifier for the user.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Result of deleting a topic.</summary>
    public class MessageActionDeleteTopicResult
    {
        /// <summary>Whether the deletion was successfully processed.</summary>
        [JsonProperty("processed")]
        public long Processed { get; set; }
        /// <summary>Unique identifier for the deleted topic.</summary>
        [JsonProperty("topicId")]
        public string TopicId { get; set; }
    }

    /// <summary>Request to add an inbox category.</summary>
    public class ModelsAddInboxCategoryRequest
    {
        /// <summary>Whether this inbox category is active.</summary>
        [JsonProperty("enabled")]
        public bool Enabled { get; set; }
        /// <summary>Time in nanoseconds after which messages in this category expire (minimum 1s = 1000000000).</summary>
        [JsonProperty("expiresIn")]
        public long ExpiresIn { get; set; }
        [JsonProperty("hook")]
        public ModelsCategoryHook? Hook { get; set; }
        /// <summary>JSON schema for validating message content in this category.</summary>
        [JsonProperty("jsonSchema")]
        public Dictionary<string, object>? JsonSchema { get; set; }
        /// <summary>Display name of the inbox category.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Whether the service saves messages in this category to the inbox.</summary>
        [JsonProperty("saveInbox")]
        public bool SaveInbox { get; set; }
        /// <summary>Whether to send push notifications for messages in this category. Defaults to false when not specified.</summary>
        [JsonProperty("sendNotification")]
        public bool SendNotification { get; set; }
    }

    /// <summary>Response after adding an inbox category.</summary>
    public class ModelsAddInboxCategoryResponse
    {
        /// <summary>Whether this inbox category is active.</summary>
        [JsonProperty("enabled")]
        public bool Enabled { get; set; }
        /// <summary>Time in nanoseconds after which messages in this category expire (minimum 1s = 1000000000).</summary>
        [JsonProperty("expiresIn")]
        public long ExpiresIn { get; set; }
        [JsonProperty("hook")]
        public ModelsCategoryHook? Hook { get; set; }
        /// <summary>JSON schema for validating message content in this category.</summary>
        [JsonProperty("jsonSchema")]
        public Dictionary<string, object>? JsonSchema { get; set; }
        /// <summary>Display name of the inbox category.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Whether the service saves messages in this category to the inbox.</summary>
        [JsonProperty("saveInbox")]
        public bool SaveInbox { get; set; }
        /// <summary>Whether the service sends push notifications for messages in this category.</summary>
        [JsonProperty("sendNotification")]
        public bool SendNotification { get; set; }
    }

    /// <summary>Parameters for banning members from a topic.</summary>
    public class ModelsBanTopicMemberParam
    {
        /// <summary>List of user IDs to ban.</summary>
        [JsonProperty("userIds")]
        public List<string> UserIds { get; set; }
    }

    /// <summary>Result of banning members from a topic.</summary>
    public class ModelsBanTopicMemberResult
    {
        /// <summary>User IDs of members banned from the topic.</summary>
        [JsonProperty("userIds")]
        public List<string> UserIds { get; set; }
    }

    /// <summary>Webhook hook configuration for an inbox category.</summary>
    public class ModelsCategoryHook
    {
        /// <summary>Webhook driver type.</summary>
        [JsonProperty("driver")]
        public string? Driver { get; set; }
        /// <summary>Parameters for the webhook driver.</summary>
        [JsonProperty("params")]
        public Dictionary<string, object>? Params { get; set; }
    }

    /// <summary>Details of a channel-type topic.</summary>
    public class ModelsChannelTopicResponse
    {
        /// <summary>Topic creation timestamp. Format: ISO 8601.</summary>
        [JsonProperty("createdAt")]
        public long CreatedAt { get; set; }
        /// <summary>Identifier of the user who created the topic.</summary>
        [JsonProperty("createdBy")]
        public string CreatedBy { get; set; }
        /// <summary>Human-readable description of the topic.</summary>
        [JsonProperty("description")]
        public string Description { get; set; }
        /// <summary>Whether users can join this topic freely.</summary>
        [JsonProperty("isJoinable")]
        public bool IsJoinable { get; set; }
        /// <summary>Maximum message throughput per minute.</summary>
        [JsonProperty("messagePerMinutes")]
        public double MessagePerMinutes { get; set; }
        /// <summary>Display name of the topic.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Namespace the topic belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Maximum shards for this topic.</summary>
        [JsonProperty("shardLimit")]
        public int ShardLimit { get; set; }
        /// <summary>Current number of shards used by this topic.</summary>
        [JsonProperty("shardNumber")]
        public int ShardNumber { get; set; }
        /// <summary>Unique identifier for the topic.</summary>
        [JsonProperty("topicId")]
        public string TopicId { get; set; }
        /// <summary>Total number of members in this topic.</summary>
        [JsonProperty("totalMember")]
        public int TotalMember { get; set; }
    }

    /// <summary>Summary statistics for channel-type topics.</summary>
    public class ModelsChannelTopicSummaryResponse
    {
        /// <summary>Total number of channel topics.</summary>
        [JsonProperty("totalChannel")]
        public int TotalChannel { get; set; }
        /// <summary>Total number of shards across all channel topics.</summary>
        [JsonProperty("totalShard")]
        public int TotalShard { get; set; }
    }

    /// <summary>Paginated list of channel-type topics.</summary>
    public class ModelsChannelTopicWithPaginationResponse
    {
        /// <summary>List of channel topics.</summary>
        [JsonProperty("data")]
        public List<ModelsChannelTopicResponse> Data { get; set; }
        [JsonProperty("paging")]
        public ModelsPagination Paging { get; set; }
        /// <summary>Total number of channel topics matching the query.</summary>
        [JsonProperty("totalData")]
        public int TotalData { get; set; }
    }

    /// <summary>A single chat message within a topic.</summary>
    public class ModelsChatMessageResponse
    {
        /// <summary>User ID of the message sender.</summary>
        [JsonProperty("from")]
        public string From { get; set; }
        /// <summary>Unique identifier for the chat message.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Text content of the chat message.</summary>
        [JsonProperty("message")]
        public string Message { get; set; }
        [JsonProperty("metadata")]
        public List<long>? Metadata { get; set; }
        /// <summary>Unix timestamp in milliseconds of when the user read the message.</summary>
        [JsonProperty("readAt")]
        public long? ReadAt { get; set; }
        /// <summary>Unix timestamp in milliseconds of when the server received the message.</summary>
        [JsonProperty("receivedAt")]
        public long? ReceivedAt { get; set; }
        /// <summary>Unique identifier of the topic this message belongs to.</summary>
        [JsonProperty("topicId")]
        public string TopicId { get; set; }
    }

    /// <summary>Paginated list of chat messages.</summary>
    public class ModelsChatMessageWithPaginationResponse
    {
        /// <summary>List of chat messages.</summary>
        [JsonProperty("data")]
        public List<ModelsChatMessageResponse> Data { get; set; }
        [JsonProperty("paging")]
        public ModelsPagination Paging { get; set; }
        /// <summary>Total number of messages matching the query.</summary>
        [JsonProperty("totalData")]
        public int TotalData { get; set; }
    }

    /// <summary>A single message entry within a chat snapshot.</summary>
    public class ModelsChatSnapshotMessage
    {
        /// <summary>Unique identifier for the chat message.</summary>
        [JsonProperty("chatId")]
        public string ChatId { get; set; }
        /// <summary>Message creation timestamp. Format: ISO 8601.</summary>
        [JsonProperty("createdAt")]
        public long CreatedAt { get; set; }
        /// <summary>Text content of the chat message.</summary>
        [JsonProperty("message")]
        public string Message { get; set; }
        /// <summary>Unique identifier of the user who sent the message.</summary>
        [JsonProperty("senderId")]
        public string SenderId { get; set; }
    }

    /// <summary>A snapshot of chat activity for a topic, including messages and member information.</summary>
    public class ModelsChatSnapshots
    {
        /// <summary>Unique identifier for the chat message that anchors this snapshot.</summary>
        [JsonProperty("chatId")]
        public string ChatId { get; set; }
        /// <summary>Snapshot creation timestamp. Format: ISO 8601.</summary>
        [JsonProperty("createdAt")]
        public long CreatedAt { get; set; }
        /// <summary>List of topic IDs the sender has joined.</summary>
        [JsonProperty("joinedTopics")]
        public List<string> JoinedTopics { get; set; }
        /// <summary>List of messages captured in this snapshot.</summary>
        [JsonProperty("messages")]
        public List<ModelsChatSnapshotMessage> Messages { get; set; }
        /// <summary>Namespace the snapshot belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Unique identifier of the user who sent the chat.</summary>
        [JsonProperty("senderId")]
        public string SenderId { get; set; }
        /// <summary>Unique identifier for the moderation ticket associated with this snapshot.</summary>
        [JsonProperty("ticketId")]
        public string TicketId { get; set; }
        /// <summary>Unique identifier for the topic this snapshot belongs to.</summary>
        [JsonProperty("topicId")]
        public string TopicId { get; set; }
    }

    /// <summary>Chat service configuration for a namespace.</summary>
    public class ModelsConfig
    {
        /// <summary>Maximum chat messages in a burst before rate limiting applies.</summary>
        [JsonProperty("ChatRateLimitBurst")]
        public int ChatRateLimitBurst { get; set; }
        /// <summary>Duration of the chat rate limit window in milliseconds.</summary>
        [JsonProperty("ChatRateLimitDuration")]
        public long ChatRateLimitDuration { get; set; }
        /// <summary>Maximum concurrent users in the namespace.</summary>
        [JsonProperty("ConcurrentUsersLimit")]
        public int ConcurrentUsersLimit { get; set; }
        /// <summary>Whether users can manually create topics in this namespace.</summary>
        [JsonProperty("EnableManualTopicCreation")]
        public bool? EnableManualTopicCreation { get; set; }
        /// <summary>Whether the profanity filter is active for this namespace.</summary>
        [JsonProperty("EnableProfanityFilter")]
        public bool EnableProfanityFilter { get; set; }
        /// <summary>Name of the external profanity filter application.</summary>
        [JsonProperty("FilterAppName")]
        public string FilterAppName { get; set; }
        /// <summary>Configuration parameter passed to the external profanity filter.</summary>
        [JsonProperty("FilterParam")]
        public string FilterParam { get; set; }
        /// <summary>Profanity filter type.</summary>
        [JsonProperty("FilterType")]
        public string FilterType { get; set; }
        /// <summary>Maximum general requests in a burst before rate limiting applies.</summary>
        [JsonProperty("GeneralRateLimitBurst")]
        public int GeneralRateLimitBurst { get; set; }
        /// <summary>Duration of the general rate limit window in milliseconds.</summary>
        [JsonProperty("GeneralRateLimitDuration")]
        public long GeneralRateLimitDuration { get; set; }
        /// <summary>Namespace the configuration belongs to.</summary>
        [JsonProperty("Namespace")]
        public string Namespace { get; set; }
        /// <summary>Maximum user capacity per shard.</summary>
        [JsonProperty("ShardCapacityLimit")]
        public int ShardCapacityLimit { get; set; }
        /// <summary>Default number of shards created per topic.</summary>
        [JsonProperty("ShardDefaultLimit")]
        public int ShardDefaultLimit { get; set; }
        /// <summary>Maximum shards per topic.</summary>
        [JsonProperty("ShardHardLimit")]
        public int ShardHardLimit { get; set; }
        /// <summary>Maximum messages a user may send before spam detection triggers.</summary>
        [JsonProperty("SpamChatBurst")]
        public int SpamChatBurst { get; set; }
        /// <summary>Duration of the spam detection window in milliseconds.</summary>
        [JsonProperty("SpamChatDuration")]
        public long SpamChatDuration { get; set; }
        /// <summary>Duration in milliseconds the service mutes a user after detecting spam.</summary>
        [JsonProperty("SpamMuteDuration")]
        public long SpamMuteDuration { get; set; }
        /// <summary>Whether the service has loaded the default profanity dictionary for this namespace.</summary>
        [JsonProperty("defaultDictionaryLoaded")]
        public bool? DefaultDictionaryLoaded { get; set; }
        /// <summary>Whether clan chat is active for this namespace.</summary>
        [JsonProperty("enableClanChat")]
        public bool? EnableClanChat { get; set; }
        /// <summary>Whether the platform ID accompanies outgoing private messages.</summary>
        [JsonProperty("enablePmSendPlatformId")]
        public bool? EnablePmSendPlatformId { get; set; }
        /// <summary>Maximum characters per chat message.</summary>
        [JsonProperty("maxChatMessageLength")]
        public int? MaxChatMessageLength { get; set; }
        [JsonProperty("maxChatMetadataSize")]
        public int? MaxChatMetadataSize { get; set; }
        /// <summary>Whether the service uses the default profanity dictionary.</summary>
        [JsonProperty("useDefaultDictionary")]
        public bool? UseDefaultDictionary { get; set; }
    }

    /// <summary>Exported chat service configuration for a namespace.</summary>
    public class ModelsConfigExport
    {
        /// <summary>Maximum chat messages in a burst before rate limiting applies.</summary>
        [JsonProperty("chatRateLimitBurst")]
        public int ChatRateLimitBurst { get; set; }
        /// <summary>Duration of the chat rate limit window in milliseconds.</summary>
        [JsonProperty("chatRateLimitDuration")]
        public long ChatRateLimitDuration { get; set; }
        /// <summary>Maximum concurrent users in the namespace.</summary>
        [JsonProperty("concurrentUsersLimit")]
        public int ConcurrentUsersLimit { get; set; }
        /// <summary>Whether clan chat is active for this namespace.</summary>
        [JsonProperty("enableClanChat")]
        public bool? EnableClanChat { get; set; }
        /// <summary>Whether users can manually create topics in this namespace.</summary>
        [JsonProperty("enableManualTopicCreation")]
        public bool? EnableManualTopicCreation { get; set; }
        /// <summary>Whether the platform ID accompanies outgoing private messages.</summary>
        [JsonProperty("enablePmSendPlatformId")]
        public bool? EnablePmSendPlatformId { get; set; }
        /// <summary>Whether the profanity filter is active for this namespace.</summary>
        [JsonProperty("enableProfanityFilter")]
        public bool? EnableProfanityFilter { get; set; }
        /// <summary>Name of the external profanity filter application.</summary>
        [JsonProperty("filterAppName")]
        public string? FilterAppName { get; set; }
        /// <summary>Configuration parameter passed to the external profanity filter.</summary>
        [JsonProperty("filterParam")]
        public string? FilterParam { get; set; }
        /// <summary>Profanity filter type.</summary>
        [JsonProperty("filterType")]
        public string? FilterType { get; set; }
        /// <summary>Maximum general requests in a burst before rate limiting applies.</summary>
        [JsonProperty("generalRateLimitBurst")]
        public int GeneralRateLimitBurst { get; set; }
        /// <summary>Duration of the general rate limit window in milliseconds.</summary>
        [JsonProperty("generalRateLimitDuration")]
        public long GeneralRateLimitDuration { get; set; }
        /// <summary>Namespace the configuration belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Maximum user capacity per shard.</summary>
        [JsonProperty("shardCapacityLimit")]
        public int? ShardCapacityLimit { get; set; }
        /// <summary>Default number of shards created per topic.</summary>
        [JsonProperty("shardDefaultLimit")]
        public int? ShardDefaultLimit { get; set; }
        /// <summary>Maximum shards per topic.</summary>
        [JsonProperty("shardHardLimit")]
        public int? ShardHardLimit { get; set; }
        /// <summary>Maximum messages a user may send before spam detection triggers.</summary>
        [JsonProperty("spamChatBurst")]
        public int? SpamChatBurst { get; set; }
        /// <summary>Duration of the spam detection window in milliseconds.</summary>
        [JsonProperty("spamChatDuration")]
        public long? SpamChatDuration { get; set; }
        /// <summary>Duration in milliseconds the service mutes a user after detecting spam.</summary>
        [JsonProperty("spamMuteDuration")]
        public long? SpamMuteDuration { get; set; }
    }

    /// <summary>List of chat service configurations across namespaces.</summary>
    public class ModelsConfigList
    {
        /// <summary>List of namespace configurations.</summary>
        [JsonProperty("configs")]
        public List<ModelsConfig> Configs { get; set; }
    }

    /// <summary>Chat service configuration for a namespace.</summary>
    public class ModelsConfigResponse
    {
        /// <summary>Maximum chat messages in a burst before rate limiting applies.</summary>
        [JsonProperty("chatRateLimitBurst")]
        public int? ChatRateLimitBurst { get; set; }
        /// <summary>Duration of the chat rate limit window in milliseconds.</summary>
        [JsonProperty("chatRateLimitDuration")]
        public long? ChatRateLimitDuration { get; set; }
        /// <summary>Maximum concurrent users in the namespace.</summary>
        [JsonProperty("concurrentUsersLimit")]
        public int? ConcurrentUsersLimit { get; set; }
        /// <summary>Whether clan chat is active for this namespace.</summary>
        [JsonProperty("enableClanChat")]
        public bool? EnableClanChat { get; set; }
        /// <summary>Whether users can manually create topics in this namespace.</summary>
        [JsonProperty("enableManualTopicCreation")]
        public bool? EnableManualTopicCreation { get; set; }
        /// <summary>Whether the platform ID accompanies outgoing private messages.</summary>
        [JsonProperty("enablePmSendPlatformId")]
        public bool? EnablePmSendPlatformId { get; set; }
        /// <summary>Whether the profanity filter is active for this namespace.</summary>
        [JsonProperty("enableProfanityFilter")]
        public bool? EnableProfanityFilter { get; set; }
        /// <summary>Name of the external profanity filter application.</summary>
        [JsonProperty("filterAppName")]
        public string? FilterAppName { get; set; }
        /// <summary>Configuration parameter passed to the external profanity filter.</summary>
        [JsonProperty("filterParam")]
        public string? FilterParam { get; set; }
        /// <summary>Profanity filter type.</summary>
        [JsonProperty("filterType")]
        public string? FilterType { get; set; }
        /// <summary>Maximum general requests in a burst before rate limiting applies.</summary>
        [JsonProperty("generalRateLimitBurst")]
        public int? GeneralRateLimitBurst { get; set; }
        /// <summary>Duration of the general rate limit window in milliseconds.</summary>
        [JsonProperty("generalRateLimitDuration")]
        public long? GeneralRateLimitDuration { get; set; }
        /// <summary>Maximum characters per chat message.</summary>
        [JsonProperty("maxChatMessageLength")]
        public int? MaxChatMessageLength { get; set; }
        [JsonProperty("maxChatMetadataSize")]
        public int? MaxChatMetadataSize { get; set; }
        /// <summary>Maximum user capacity per shard.</summary>
        [JsonProperty("shardCapacityLimit")]
        public int? ShardCapacityLimit { get; set; }
        /// <summary>Default number of shards created per topic.</summary>
        [JsonProperty("shardDefaultLimit")]
        public int? ShardDefaultLimit { get; set; }
        /// <summary>Maximum shards per topic.</summary>
        [JsonProperty("shardHardLimit")]
        public int? ShardHardLimit { get; set; }
        /// <summary>Maximum messages a user may send before spam detection triggers.</summary>
        [JsonProperty("spamChatBurst")]
        public int? SpamChatBurst { get; set; }
        /// <summary>Duration of the spam detection window in milliseconds.</summary>
        [JsonProperty("spamChatDuration")]
        public long? SpamChatDuration { get; set; }
        /// <summary>Duration in milliseconds the service mutes a user after detecting spam.</summary>
        [JsonProperty("spamMuteDuration")]
        public long? SpamMuteDuration { get; set; }
    }

    /// <summary>A profanity dictionary entry.</summary>
    public class ModelsDictionary
    {
        /// <summary>Unique identifier for the dictionary entry.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Namespace the dictionary entry belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Identifier of the parent dictionary entry, if this word is a variant.</summary>
        [JsonProperty("parentId")]
        public string? ParentId { get; set; }
        /// <summary>The profanity word or phrase.</summary>
        [JsonProperty("word")]
        public string Word { get; set; }
        /// <summary>Classification of the word within the profanity filter.</summary>
        [JsonProperty("wordType")]
        public string WordType { get; set; }
    }

    /// <summary>A variant or child entry of a profanity dictionary word.</summary>
    public class ModelsDictionaryChild
    {
        /// <summary>Unique identifier for the dictionary child entry.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>The variant word or phrase.</summary>
        [JsonProperty("word")]
        public string Word { get; set; }
    }

    /// <summary>Exported profanity dictionary data.</summary>
    public class ModelsDictionaryExport
    {
        /// <summary>List of exported dictionary entries.</summary>
        [JsonProperty("dictionaries")]
        public List<ModelsDictionaryExportItem> Dictionaries { get; set; }
    }

    /// <summary>A single dictionary entry in the export, including its false-negative and false-positive variants.</summary>
    public class ModelsDictionaryExportItem
    {
        /// <summary>List of words incorrectly excluded by the filter (false negatives).</summary>
        [JsonProperty("falseNegative")]
        public List<string>? FalseNegative { get; set; }
        /// <summary>List of words incorrectly flagged by the filter (false positives).</summary>
        [JsonProperty("falsePositive")]
        public List<string>? FalsePositive { get; set; }
        /// <summary>The profanity word or phrase.</summary>
        [JsonProperty("word")]
        public string Word { get; set; }
    }

    /// <summary>A group of profanity dictionary entries sharing a common word type.</summary>
    public class ModelsDictionaryGroup
    {
        /// <summary>Number of dictionary entries in this group.</summary>
        [JsonProperty("count")]
        public int Count { get; set; }
        /// <summary>Name of the word-type group.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
    }

    /// <summary>Result of a profanity dictionary import operation, listing word changes.</summary>
    public class ModelsDictionaryImportResult
    {
        [JsonProperty("words")]
        public ModelsDictionaryWordChanges Words { get; set; }
    }

    /// <summary>Request to add profanity dictionary entries in bulk.</summary>
    public class ModelsDictionaryInsertBulkRequest
    {
        /// <summary>List of dictionary entries to insert.</summary>
        [JsonProperty("dictionaries")]
        public List<ModelsDictionaryInsertRequest> Dictionaries { get; set; }
    }

    /// <summary>Request to add a single profanity dictionary entry.</summary>
    public class ModelsDictionaryInsertRequest
    {
        /// <summary>List of words to mark as false negatives (incorrectly excluded by the filter).</summary>
        [JsonProperty("falseNegative")]
        public List<string> FalseNegative { get; set; }
        /// <summary>List of words to mark as false positives (incorrectly flagged by the filter).</summary>
        [JsonProperty("falsePositive")]
        public List<string> FalsePositive { get; set; }
        /// <summary>The profanity word or phrase to add.</summary>
        [JsonProperty("word")]
        public string Word { get; set; }
        /// <summary>Classification of the word within the profanity filter.</summary>
        [JsonProperty("wordType")]
        public string WordType { get; set; }
    }

    /// <summary>Paginated query result for profanity dictionary entries.</summary>
    public class ModelsDictionaryQueryResult
    {
        /// <summary>List of dictionary entries matching the query.</summary>
        [JsonProperty("data")]
        public List<ModelsDictionaryWithChildren> Data { get; set; }
        /// <summary>Cursor for forward pagination.</summary>
        [JsonProperty("next")]
        public string Next { get; set; }
        /// <summary>Cursor for backward pagination.</summary>
        [JsonProperty("previous")]
        public string Previous { get; set; }
    }

    /// <summary>Request to update an existing profanity dictionary entry.</summary>
    public class ModelsDictionaryUpdateRequest
    {
        /// <summary>Updated list of words to mark as false negatives.</summary>
        [JsonProperty("falseNegative")]
        public List<string> FalseNegative { get; set; }
        /// <summary>Updated list of words to mark as false positives.</summary>
        [JsonProperty("falsePositive")]
        public List<string> FalsePositive { get; set; }
        /// <summary>Updated profanity word or phrase.</summary>
        [JsonProperty("word")]
        public string Word { get; set; }
        /// <summary>Updated classification of the word within the profanity filter.</summary>
        [JsonProperty("wordType")]
        public string WordType { get; set; }
    }

    /// <summary>A profanity dictionary entry including its false-negative and false-positive variants.</summary>
    public class ModelsDictionaryWithChildren
    {
        /// <summary>List of variant entries marked as false negatives.</summary>
        [JsonProperty("falseNegatives")]
        public List<ModelsDictionaryChild>? FalseNegatives { get; set; }
        /// <summary>List of variant entries marked as false positives.</summary>
        [JsonProperty("falsePositives")]
        public List<ModelsDictionaryChild>? FalsePositives { get; set; }
        /// <summary>Unique identifier for the dictionary entry.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Namespace the dictionary entry belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Identifier of the parent dictionary entry, if this word is a variant.</summary>
        [JsonProperty("parentId")]
        public string? ParentId { get; set; }
        /// <summary>The profanity word or phrase.</summary>
        [JsonProperty("word")]
        public string Word { get; set; }
        /// <summary>Classification of the word within the profanity filter.</summary>
        [JsonProperty("wordType")]
        public string WordType { get; set; }
    }

    /// <summary>Summary of changes made during a profanity dictionary import.</summary>
    public class ModelsDictionaryWordChanges
    {
        /// <summary>Words that were successfully added.</summary>
        [JsonProperty("added")]
        public List<string> Added { get; set; }
        /// <summary>Words the importer could not process due to errors.</summary>
        [JsonProperty("failed")]
        public List<string> Failed { get; set; }
        /// <summary>Words skipped during import.</summary>
        [JsonProperty("ignored")]
        public List<string> Ignored { get; set; }
        /// <summary>Words that replaced existing entries.</summary>
        [JsonProperty("replaced")]
        public List<string> Replaced { get; set; }
        /// <summary>Words that were already present and unchanged.</summary>
        [JsonProperty("unchanged")]
        public List<string> Unchanged { get; set; }
    }

    /// <summary>An inbox category configuration item.</summary>
    public class ModelsGetInboxCategoriesResponseItem
    {
        /// <summary>Whether this inbox category is active.</summary>
        [JsonProperty("enabled")]
        public bool Enabled { get; set; }
        /// <summary>Duration in nanoseconds before inbox messages in this category expire (minimum 1s = 1000000000).</summary>
        [JsonProperty("expiresIn")]
        public long ExpiresIn { get; set; }
        [JsonProperty("hook")]
        public ModelsCategoryHook? Hook { get; set; }
        /// <summary>JSON Schema definition for validating messages in this category.</summary>
        [JsonProperty("jsonSchema")]
        public Dictionary<string, object>? JsonSchema { get; set; }
        /// <summary>Name of the inbox category.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Whether the service saves messages in this category to the user's inbox.</summary>
        [JsonProperty("saveInbox")]
        public bool SaveInbox { get; set; }
        /// <summary>Whether the service sends a notification when a message arrives in this category.</summary>
        [JsonProperty("sendNotification")]
        public bool SendNotification { get; set; }
    }

    /// <summary>Paginated list of inbox messages.</summary>
    public class ModelsGetInboxMessagesResponse
    {
        /// <summary>List of inbox messages.</summary>
        [JsonProperty("data")]
        public List<ModelsGetInboxMessagesResponseData> Data { get; set; }
        /// <summary>Cursor for forward pagination.</summary>
        [JsonProperty("next")]
        public string Next { get; set; }
        /// <summary>Cursor for backward pagination.</summary>
        [JsonProperty("previous")]
        public string Previous { get; set; }
    }

    /// <summary>A single inbox message record.</summary>
    public class ModelsGetInboxMessagesResponseData
    {
        /// <summary>Inbox category the message belongs to.</summary>
        [JsonProperty("category")]
        public string? Category { get; set; }
        /// <summary>Message creation timestamp. Format: ISO 8601.</summary>
        [JsonProperty("createdAt")]
        public long CreatedAt { get; set; }
        /// <summary>Timestamp when the message expires. Format: ISO 8601.</summary>
        [JsonProperty("expiredAt")]
        public long ExpiredAt { get; set; }
        /// <summary>Unique identifier for the inbox message.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Message content object.</summary>
        [JsonProperty("message")]
        public Dictionary<string, object>? Message { get; set; }
        /// <summary>Scope of the message delivery.</summary>
        [JsonProperty("scope")]
        public ModelsGetInboxMessagesResponseDataScope Scope { get; set; }
        /// <summary>Unique identifier of the user or system that sent the message.</summary>
        [JsonProperty("senderId")]
        public string SenderId { get; set; }
        /// <summary>Delivery status of the inbox message.</summary>
        [JsonProperty("status")]
        public ModelsGetInboxMessagesResponseDataStatus Status { get; set; }
        /// <summary>Timestamp when the message was last updated. Format: ISO 8601.</summary>
        [JsonProperty("updatedAt")]
        public long UpdatedAt { get; set; }
        /// <summary>List of user IDs targeted by this message.</summary>
        [JsonProperty("userIds")]
        public List<string>? UserIds { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsGetInboxMessagesResponseDataScope
    {
        [EnumMember(Value = "NAMESPACE")]
        NAMESPACE,
        [EnumMember(Value = "USER")]
        USER
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsGetInboxMessagesResponseDataStatus
    {
        [EnumMember(Value = "DRAFT")]
        DRAFT,
        [EnumMember(Value = "SENT")]
        SENT,
        [EnumMember(Value = "UNSENT")]
        UNSENT
    }

    /// <summary>Statistics for a user's inbox messages.</summary>
    public class ModelsGetInboxStatsResponse
    {
        /// <summary>List of inbox statistics entries.</summary>
        [JsonProperty("data")]
        public List<ModelsMessageStats> Data { get; set; }
    }

    /// <summary>Paginated list of users who received an inbox message.</summary>
    public class ModelsGetInboxUsersResponse
    {
        /// <summary>List of user inbox records.</summary>
        [JsonProperty("data")]
        public List<ModelsUserInbox> Data { get; set; }
        /// <summary>Cursor for forward pagination.</summary>
        [JsonProperty("next")]
        public string Next { get; set; }
        /// <summary>Cursor for backward pagination.</summary>
        [JsonProperty("previous")]
        public string Previous { get; set; }
    }

    /// <summary>List of Kafka topic names used by the inbox system.</summary>
    public class ModelsGetListTopicKafkaResponse
    {
        /// <summary>List of Kafka topic names.</summary>
        [JsonProperty("topicName")]
        public List<string> TopicName { get; set; }
    }

    /// <summary>Result of a chat configuration import operation.</summary>
    public class ModelsImportConfigResponse
    {
        /// <summary>Namespaces whose configuration failed to import.</summary>
        [JsonProperty("failedConfigs")]
        public List<string> FailedConfigs { get; set; }
        /// <summary>Namespaces whose configuration the import skipped.</summary>
        [JsonProperty("ignoredConfigs")]
        public List<string> IgnoredConfigs { get; set; }
        /// <summary>Namespaces that received a new configuration.</summary>
        [JsonProperty("newConfigs")]
        public List<string> NewConfigs { get; set; }
        /// <summary>Namespaces whose existing configuration the import replaced.</summary>
        [JsonProperty("replacedConfigs")]
        public List<string> ReplacedConfigs { get; set; }
    }

    public class ModelsJSONSchemaType { }

    /// <summary>Request to send a chat message to a topic.</summary>
    public class ModelsMessageRequest
    {
        /// <summary>Text content of the chat message.</summary>
        [JsonProperty("message")]
        public string Message { get; set; }
        /// <summary>Message creation Unix timestamp in milliseconds.</summary>
        [JsonProperty("timestamp")]
        public long? Timestamp { get; set; }
        /// <summary>Unique identifier of the topic to send the message to.</summary>
        [JsonProperty("topicId")]
        public string? TopicId { get; set; }
        /// <summary>Topic type.</summary>
        [JsonProperty("topicType")]
        public ModelsMessageRequestTopicType? TopicType { get; set; }
        /// <summary>AccelByte user ID of the message sender.</summary>
        [JsonProperty("userId")]
        public string? UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsMessageRequestTopicType
    {
        [EnumMember(Value = "GROUP")]
        GROUP,
        [EnumMember(Value = "PERSONAL")]
        PERSONAL
    }

    /// <summary>Result of a message processing operation, including profanity filter attributes.</summary>
    public class ModelsMessageResultWithAttributes
    {
        /// <summary>Action taken on the message by the profanity filter.</summary>
        [JsonProperty("action")]
        public string Action { get; set; }
        /// <summary>Additional attributes from the profanity filter.</summary>
        [JsonProperty("attributes")]
        public Dictionary<string, object>? Attributes { get; set; }
        /// <summary>Words censored from the message.</summary>
        [JsonProperty("cencoredWords")]
        public List<string>? CencoredWords { get; set; }
        /// <summary>List of profanity classifications applied to the message.</summary>
        [JsonProperty("classifications")]
        public List<string>? Classifications { get; set; }
        /// <summary>Message text after profanity filtering.</summary>
        [JsonProperty("finalMessage")]
        public string FinalMessage { get; set; }
        /// <summary>Unique identifier for the message.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Reference identifier linking this result to the original message request.</summary>
        [JsonProperty("referenceId")]
        public string? ReferenceId { get; set; }
        /// <summary>Unix timestamp in milliseconds of message processing.</summary>
        [JsonProperty("timestamp")]
        public long Timestamp { get; set; }
    }

    /// <summary>Delivery statistics for an inbox message.</summary>
    public class ModelsMessageStats
    {
        /// <summary>Unique identifier for the inbox message.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Number of users who have read the message.</summary>
        [JsonProperty("messageRead")]
        public int MessageRead { get; set; }
        /// <summary>Number of users whose inbox contains this message.</summary>
        [JsonProperty("messageStored")]
        public int MessageStored { get; set; }
        /// <summary>Number of notifications sent for this message.</summary>
        [JsonProperty("notificationSent")]
        public int NotificationSent { get; set; }
    }

    /// <summary>Pagination cursors for navigating result sets.</summary>
    public class ModelsPagination
    {
        /// <summary>Cursor for forward pagination.</summary>
        [JsonProperty("next")]
        public string Next { get; set; }
        /// <summary>Cursor for backward pagination.</summary>
        [JsonProperty("previous")]
        public string Previous { get; set; }
    }

    /// <summary>Request to ban one or more users from a topic.</summary>
    public class ModelsPublicBanTopicMembersRequest
    {
        /// <summary>List of user IDs to ban from the topic.</summary>
        [JsonProperty("userIDs")]
        public List<string> UserIDs { get; set; }
    }

    /// <summary>Result of a topic member ban operation.</summary>
    public class ModelsPublicBanTopicMembersResponse
    {
        /// <summary>List of user IDs that were successfully banned.</summary>
        [JsonProperty("userIDs")]
        public List<string> UserIDs { get; set; }
    }

    /// <summary>Publicly accessible chat configuration for a namespace.</summary>
    public class ModelsPublicConfigResponse
    {
        /// <summary>Maximum chat messages in a burst before rate limiting applies.</summary>
        [JsonProperty("chatRateLimitBurst")]
        public int ChatRateLimitBurst { get; set; }
        /// <summary>Duration of the chat rate limit window in milliseconds.</summary>
        [JsonProperty("chatRateLimitDuration")]
        public long ChatRateLimitDuration { get; set; }
        /// <summary>Whether the platform ID accompanies outgoing private messages.</summary>
        [JsonProperty("enablePmSendPlatformId")]
        public bool? EnablePmSendPlatformId { get; set; }
        /// <summary>Maximum general requests in a burst before rate limiting applies.</summary>
        [JsonProperty("generalRateLimitBurst")]
        public int GeneralRateLimitBurst { get; set; }
        /// <summary>Duration of the general rate limit window in milliseconds.</summary>
        [JsonProperty("generalRateLimitDuration")]
        public long GeneralRateLimitDuration { get; set; }
        /// <summary>Maximum characters per chat message.</summary>
        [JsonProperty("maxChatMessageLength")]
        public int MaxChatMessageLength { get; set; }
        [JsonProperty("maxChatMetadataSize")]
        public int? MaxChatMetadataSize { get; set; }
        /// <summary>Maximum messages a user may send before spam detection triggers.</summary>
        [JsonProperty("spamChatBurst")]
        public int SpamChatBurst { get; set; }
        /// <summary>Duration of the spam detection window in milliseconds.</summary>
        [JsonProperty("spamChatDuration")]
        public long SpamChatDuration { get; set; }
        /// <summary>Duration in milliseconds the service mutes a user after detecting spam.</summary>
        [JsonProperty("spamMuteDuration")]
        public long SpamMuteDuration { get; set; }
    }

    /// <summary>Request to unban one or more users from a topic.</summary>
    public class ModelsPublicUnbanTopicMembersRequest
    {
        /// <summary>List of user IDs to unban from the topic.</summary>
        [JsonProperty("userIDs")]
        public List<string> UserIDs { get; set; }
    }

    /// <summary>Result of a topic member unban operation.</summary>
    public class ModelsPublicUnbanTopicMembersResponse
    {
        /// <summary>List of user IDs that were successfully unbanned.</summary>
        [JsonProperty("userIDs")]
        public List<string> UserIDs { get; set; }
    }

    /// <summary>Request to create or save an inbox message for delivery.</summary>
    public class ModelsSaveInboxMessageRequest
    {
        /// <summary>Inbox category the message belongs to.</summary>
        [JsonProperty("category")]
        public string? Category { get; set; }
        /// <summary>Unix timestamp (milliseconds) when the message expires.</summary>
        [JsonProperty("expiredAt")]
        public long ExpiredAt { get; set; }
        /// <summary>Message content object.</summary>
        [JsonProperty("message")]
        public Dictionary<string, object> Message { get; set; }
        /// <summary>Delivery scope of the message.</summary>
        [JsonProperty("scope")]
        public ModelsSaveInboxMessageRequestScope Scope { get; set; }
        /// <summary>Current status of the message.</summary>
        [JsonProperty("status")]
        public ModelsSaveInboxMessageRequestStatus Status { get; set; }
        /// <summary>List of user IDs to receive the message.</summary>
        [JsonProperty("userIds")]
        public List<string> UserIds { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsSaveInboxMessageRequestScope
    {
        [EnumMember(Value = "NAMESPACE")]
        NAMESPACE,
        [EnumMember(Value = "USER")]
        USER
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsSaveInboxMessageRequestStatus
    {
        [EnumMember(Value = "DRAFT")]
        DRAFT,
        [EnumMember(Value = "SENT")]
        SENT
    }

    /// <summary>The saved inbox message record.</summary>
    public class ModelsSaveInboxMessageResponse
    {
        /// <summary>Inbox category the message belongs to.</summary>
        [JsonProperty("category")]
        public string? Category { get; set; }
        /// <summary>Unix timestamp (milliseconds) when the message expires.</summary>
        [JsonProperty("expiredAt")]
        public long ExpiredAt { get; set; }
        /// <summary>Unique identifier for the inbox message.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Message content object.</summary>
        [JsonProperty("message")]
        public Dictionary<string, object>? Message { get; set; }
        /// <summary>Delivery scope of the message.</summary>
        [JsonProperty("scope")]
        public ModelsSaveInboxMessageResponseScope Scope { get; set; }
        /// <summary>Current status of the message.</summary>
        [JsonProperty("status")]
        public ModelsSaveInboxMessageResponseStatus Status { get; set; }
        /// <summary>List of user IDs targeted by this message.</summary>
        [JsonProperty("userIDs")]
        public List<string>? UserIDs { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsSaveInboxMessageResponseScope
    {
        [EnumMember(Value = "NAMESPACE")]
        NAMESPACE,
        [EnumMember(Value = "USER")]
        USER
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsSaveInboxMessageResponseStatus
    {
        [EnumMember(Value = "DRAFT")]
        DRAFT,
        [EnumMember(Value = "SENT")]
        SENT,
        [EnumMember(Value = "UNSENT")]
        UNSENT
    }

    public class ModelsSendInboxMessageRequest { }

    public class ModelsSendInboxMessageResponse { }

    /// <summary>Information about a chat topic.</summary>
    public class ModelsTopicInfo
    {
        /// <summary>Topic creation timestamp. Format: ISO 8601.</summary>
        [JsonProperty("createdAt")]
        public long CreatedAt { get; set; }
        /// <summary>Topic deletion timestamp, if applicable. Format: ISO 8601.</summary>
        [JsonProperty("deletedAt")]
        public long? DeletedAt { get; set; }
        /// <summary>Unique identifier for the topic.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>List of user IDs who are members of this topic.</summary>
        [JsonProperty("members")]
        public List<TopicInfoMember>? Members { get; set; }
        /// <summary>Display name of the topic.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Sub-classification of the topic type.</summary>
        [JsonProperty("subType")]
        public string SubType { get; set; }
        /// <summary>Topic type.</summary>
        [JsonProperty("type")]
        public string Type { get; set; }
    }

    /// <summary>A single entry in the topic message log.</summary>
    public class ModelsTopicLogItem
    {
        /// <summary>Log entry creation timestamp. Format: ISO 8601.</summary>
        [JsonProperty("createdAt")]
        public long CreatedAt { get; set; }
        /// <summary>Unique identifier for the log entry.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Text content of the logged message.</summary>
        [JsonProperty("message")]
        public string Message { get; set; }
        /// <summary>Unique identifier of the user who sent the message.</summary>
        [JsonProperty("senderId")]
        public string SenderId { get; set; }
        /// <summary>Unique identifier of the topic this log entry belongs to.</summary>
        [JsonProperty("topicId")]
        public string TopicId { get; set; }
        /// <summary>Log entry type.</summary>
        [JsonProperty("type")]
        public ModelsTopicLogItemType Type { get; set; }
        /// <summary>AccelByte user ID associated with this log entry.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsTopicLogItemType
    {
        [EnumMember(Value = "TOPIC_CREATE")]
        TOPICCREATE,
        [EnumMember(Value = "TOPIC_DELETE")]
        TOPICDELETE,
        [EnumMember(Value = "TOPIC_JOIN")]
        TOPICJOIN,
        [EnumMember(Value = "TOPIC_LEAVE")]
        TOPICLEAVE
    }

    /// <summary>Paginated list of topic log entries.</summary>
    public class ModelsTopicLogWithPaginationResponse
    {
        /// <summary>List of topic log entries.</summary>
        [JsonProperty("data")]
        public List<ModelsTopicLogItem> Data { get; set; }
        [JsonProperty("paging")]
        public ModelsPagination Paging { get; set; }
    }

    /// <summary>Details of a single topic member.</summary>
    public class ModelsTopicMemberResponse
    {
        /// <summary>Whether this member has admin privileges in the topic.</summary>
        [JsonProperty("isAdmin")]
        public bool IsAdmin { get; set; }
        /// <summary>Whether this member is currently banned from the topic.</summary>
        [JsonProperty("isBanned")]
        public bool IsBanned { get; set; }
        /// <summary>Identifier of the shard assigned to this member.</summary>
        [JsonProperty("shardId")]
        public string ShardId { get; set; }
        /// <summary>AccelByte user ID of the topic member.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Paginated list of topic members.</summary>
    public class ModelsTopicMemberWithPaginationResponse
    {
        /// <summary>List of topic members.</summary>
        [JsonProperty("data")]
        public List<ModelsTopicMemberResponse> Data { get; set; }
        [JsonProperty("paging")]
        public ModelsPagination Paging { get; set; }
        /// <summary>Total number of members in the topic.</summary>
        [JsonProperty("totalData")]
        public int TotalData { get; set; }
    }

    /// <summary>Details of a chat topic.</summary>
    public class ModelsTopicResponse
    {
        /// <summary>Topic creation timestamp. Format: ISO 8601.</summary>
        [JsonProperty("createdAt")]
        public long CreatedAt { get; set; }
        /// <summary>Identifier of the user who created the topic.</summary>
        [JsonProperty("createdBy")]
        public string CreatedBy { get; set; }
        /// <summary>Unix timestamp (milliseconds) of the most recent message in this topic.</summary>
        [JsonProperty("lastMessageAt")]
        public long LastMessageAt { get; set; }
        /// <summary>Display name of the topic.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Namespace the topic belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Unique identifier for the topic.</summary>
        [JsonProperty("topicId")]
        public string TopicId { get; set; }
        /// <summary>Topic type.</summary>
        [JsonProperty("type")]
        public string Type { get; set; }
    }

    /// <summary>Parameters for unbanning members from a topic.</summary>
    public class ModelsUnbanTopicMemberParam
    {
        /// <summary>List of user IDs to unban from the topic.</summary>
        [JsonProperty("userIds")]
        public List<string> UserIds { get; set; }
    }

    /// <summary>Result of a topic member unban operation.</summary>
    public class ModelsUnbanTopicMemberResult
    {
        /// <summary>List of user IDs that were successfully unbanned.</summary>
        [JsonProperty("userIds")]
        public List<string> UserIds { get; set; }
    }

    /// <summary>Request to retract a sent inbox message from specific users.</summary>
    public class ModelsUnsendInboxMessageRequest
    {
        /// <summary>User IDs to retract the message from.</summary>
        [JsonProperty("userIds")]
        public List<string> UserIds { get; set; }
    }

    public class ModelsUnsendInboxMessageResponse { }

    /// <summary>Request to update an inbox category configuration.</summary>
    public class ModelsUpdateInboxCategoryRequest
    {
        /// <summary>Whether this inbox category is active.</summary>
        [JsonProperty("enabled")]
        public bool Enabled { get; set; }
        /// <summary>Duration in nanoseconds before inbox messages in this category expire (minimum 1s = 1000000000).</summary>
        [JsonProperty("expiresIn")]
        public long ExpiresIn { get; set; }
        [JsonProperty("hook")]
        public ModelsCategoryHook Hook { get; set; }
        /// <summary>JSON Schema definition for validating messages in this category.</summary>
        [JsonProperty("jsonSchema")]
        public Dictionary<string, object>? JsonSchema { get; set; }
        /// <summary>Whether the service saves messages in this category to the user's inbox.</summary>
        [JsonProperty("saveInbox")]
        public bool SaveInbox { get; set; }
        /// <summary>Whether the service sends a notification when a message arrives in this category.</summary>
        [JsonProperty("sendNotification")]
        public bool SendNotification { get; set; }
    }

    /// <summary>Request to update an existing inbox message.</summary>
    public class ModelsUpdateInboxMessageRequest
    {
        /// <summary>Updated Unix timestamp (milliseconds) when the message expires.</summary>
        [JsonProperty("expiredAt")]
        public long ExpiredAt { get; set; }
        /// <summary>Updated message content object.</summary>
        [JsonProperty("message")]
        public Dictionary<string, object> Message { get; set; }
        /// <summary>Updated delivery scope of the message.</summary>
        [JsonProperty("scope")]
        public ModelsUpdateInboxMessageRequestScope Scope { get; set; }
        /// <summary>Updated list of user IDs to receive the message.</summary>
        [JsonProperty("userIds")]
        public List<string> UserIds { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsUpdateInboxMessageRequestScope
    {
        [EnumMember(Value = "NAMESPACE")]
        NAMESPACE,
        [EnumMember(Value = "USER")]
        USER
    }

    /// <summary>A user's inbox record for a specific message.</summary>
    public class ModelsUserInbox
    {
        /// <summary>Whether the user has marked this message to keep after expiry.</summary>
        [JsonProperty("keep")]
        public bool Keep { get; set; }
        /// <summary>Unix timestamp (milliseconds) when the user read the message.</summary>
        [JsonProperty("readAt")]
        public long ReadAt { get; set; }
        /// <summary>AccelByte user ID of the inbox owner.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>A topic the user is or was a member of.</summary>
    public class ModelsUsersTopic
    {
        /// <summary>Creation time (Unix timestamp).</summary>
        [JsonProperty("createdAt")]
        public long? CreatedAt { get; set; }
        /// <summary>User ID of the creator.</summary>
        [JsonProperty("createdBy")]
        public string? CreatedBy { get; set; }
        /// <summary>Topic ID.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }
        /// <summary>Time the user left the topic; 0 while the user is a member.</summary>
        [JsonProperty("leftAt")]
        public long? LeftAt { get; set; }
        /// <summary>Topic name.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }
        /// <summary>Topic sub type.</summary>
        [JsonProperty("subType")]
        public string? SubType { get; set; }
        /// <summary>Topic type.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }
    }

    /// <summary>Standard error response.</summary>
    public class ResponseError
    {
        /// <summary>AccelByte error code identifying the specific error condition.</summary>
        [JsonProperty("errorCode")]
        public int ErrorCode { get; set; }
        /// <summary>Human-readable description of the error.</summary>
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
    }

    /// <summary>Standard error response.</summary>
    public class RestapiErrorResponseBody
    {
        /// <summary>AccelByte error code identifying the specific error condition.</summary>
        [JsonProperty("ErrorCode")]
        public int ErrorCode { get; set; }
        /// <summary>Human-readable description of the error.</summary>
        [JsonProperty("ErrorMessage")]
        public string ErrorMessage { get; set; }
    }

    /// <summary>Membership record for a user within a topic.</summary>
    public class TopicInfoMember
    {
        /// <summary>Unix timestamp (milliseconds) when the user left the topic.</summary>
        [JsonProperty("leftAt")]
        public long? LeftAt { get; set; }
        /// <summary>AccelByte user ID of the topic member.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

}