// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace AccelByte.SDK.Services.Achievement.Models
{
    /// <summary>Request body for updating an achievement's display order.</summary>
    public class ModelsAchievementOrderUpdateRequest
    {
        /// <summary>New list order for the achievement.</summary>
        [JsonProperty("targetOrder")]
        public int TargetOrder { get; set; }
    }

    /// <summary>Request body for creating an achievement, including localized text, progression settings, icons, and tags.</summary>
    public class ModelsAchievementRequest
    {
        /// <summary>Unique code for the achievement.</summary>
        [JsonProperty("achievementCode")]
        public string AchievementCode { get; set; }
        /// <summary>Custom key-value attributes for the achievement.</summary>
        [JsonProperty("customAttributes")]
        public Dictionary<string, object>? CustomAttributes { get; set; }
        /// <summary>Default language used for localized achievement text.</summary>
        [JsonProperty("defaultLanguage")]
        public string DefaultLanguage { get; set; }
        /// <summary>Localized achievement descriptions keyed by language code.</summary>
        [JsonProperty("description")]
        public Dictionary<string, string> Description { get; set; }
        /// <summary>Whether the achievement applies globally across users.</summary>
        [JsonProperty("global")]
        public bool? Global { get; set; }
        /// <summary>Progress value required to unlock the achievement.</summary>
        [JsonProperty("goalValue")]
        public double GoalValue { get; set; }
        /// <summary>Whether the achievement stays hidden until someone reveals it.</summary>
        [JsonProperty("hidden")]
        public bool Hidden { get; set; }
        /// <summary>Whether the service tracks progress toward the achievement incrementally.</summary>
        [JsonProperty("incremental")]
        public bool Incremental { get; set; }
        /// <summary>Icons shown while the achievement is still locked.</summary>
        [JsonProperty("lockedIcons")]
        public List<ModelsIcon> LockedIcons { get; set; }
        /// <summary>Localized achievement names keyed by language code.</summary>
        [JsonProperty("name")]
        public Dictionary<string, string> Name { get; set; }
        /// <summary>Statistic code used to track incremental progress.</summary>
        [JsonProperty("statCode")]
        public string StatCode { get; set; }
        /// <summary>Tags associated with the achievement.</summary>
        [JsonProperty("tags")]
        public List<string> Tags { get; set; }
        /// <summary>Icons shown after someone unlocks the achievement.</summary>
        [JsonProperty("unlockedIcons")]
        public List<ModelsIcon> UnlockedIcons { get; set; }
    }

    /// <summary>Achievement details, including localized text, progression settings, and icon metadata.</summary>
    public class ModelsAchievementResponse
    {
        /// <summary>Unique code for the achievement.</summary>
        [JsonProperty("achievementCode")]
        public string AchievementCode { get; set; }
        /// <summary>Timestamp marking achievement creation. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Custom key-value attributes for the achievement.</summary>
        [JsonProperty("customAttributes")]
        public Dictionary<string, object>? CustomAttributes { get; set; }
        /// <summary>Default language used for localized achievement text.</summary>
        [JsonProperty("defaultLanguage")]
        public string DefaultLanguage { get; set; }
        /// <summary>Localized achievement descriptions keyed by language code.</summary>
        [JsonProperty("description")]
        public Dictionary<string, string> Description { get; set; }
        /// <summary>Whether the achievement applies globally across users.</summary>
        [JsonProperty("global")]
        public bool Global { get; set; }
        /// <summary>Progress value required to unlock the achievement.</summary>
        [JsonProperty("goalValue")]
        public double? GoalValue { get; set; }
        /// <summary>Whether the achievement stays hidden until someone reveals it.</summary>
        [JsonProperty("hidden")]
        public bool Hidden { get; set; }
        /// <summary>Whether the service tracks progress toward the achievement incrementally.</summary>
        [JsonProperty("incremental")]
        public bool Incremental { get; set; }
        /// <summary>Display order of the achievement in achievement lists.</summary>
        [JsonProperty("listOrder")]
        public int ListOrder { get; set; }
        /// <summary>Icons shown while the achievement is still locked.</summary>
        [JsonProperty("lockedIcons")]
        public List<ModelsIcon> LockedIcons { get; set; }
        /// <summary>Localized achievement names keyed by language code.</summary>
        [JsonProperty("name")]
        public Dictionary<string, string> Name { get; set; }
        /// <summary>Namespace the achievement belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Statistic code used to track incremental progress.</summary>
        [JsonProperty("statCode")]
        public string? StatCode { get; set; }
        /// <summary>Achievement progression status.</summary>
        [JsonProperty("status")]
        public ModelsAchievementResponseStatus? Status { get; set; }
        /// <summary>Tags associated with the achievement.</summary>
        [JsonProperty("tags")]
        public List<string> Tags { get; set; }
        /// <summary>Icons shown after someone unlocks the achievement.</summary>
        [JsonProperty("unlockedIcons")]
        public List<ModelsIcon> UnlockedIcons { get; set; }
        /// <summary>Timestamp when the achievement was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsAchievementResponseStatus
    {
        [EnumMember(Value = "INIT")]
        INIT,
        [EnumMember(Value = "TIED")]
        TIED
    }

    /// <summary>Request body for updating an achievement's localized text, progression settings, icons, and tags.</summary>
    public class ModelsAchievementUpdateRequest
    {
        /// <summary>Custom key-value attributes for the achievement.</summary>
        [JsonProperty("customAttributes")]
        public Dictionary<string, object>? CustomAttributes { get; set; }
        /// <summary>Default language used for localized achievement text.</summary>
        [JsonProperty("defaultLanguage")]
        public string DefaultLanguage { get; set; }
        /// <summary>Localized achievement descriptions keyed by language code.</summary>
        [JsonProperty("description")]
        public Dictionary<string, string> Description { get; set; }
        /// <summary>Whether the achievement applies globally across users.</summary>
        [JsonProperty("global")]
        public bool? Global { get; set; }
        /// <summary>Progress value required to unlock the achievement.</summary>
        [JsonProperty("goalValue")]
        public double GoalValue { get; set; }
        /// <summary>Whether the achievement stays hidden until someone reveals it.</summary>
        [JsonProperty("hidden")]
        public bool Hidden { get; set; }
        /// <summary>Whether the service tracks progress toward the achievement incrementally.</summary>
        [JsonProperty("incremental")]
        public bool Incremental { get; set; }
        /// <summary>Icons shown while the achievement is still locked.</summary>
        [JsonProperty("lockedIcons")]
        public List<ModelsIcon> LockedIcons { get; set; }
        /// <summary>Localized achievement names keyed by language code.</summary>
        [JsonProperty("name")]
        public Dictionary<string, string> Name { get; set; }
        /// <summary>Statistic code used to track incremental progress.</summary>
        [JsonProperty("statCode")]
        public string StatCode { get; set; }
        /// <summary>Tags associated with the achievement.</summary>
        [JsonProperty("tags")]
        public List<string> Tags { get; set; }
        /// <summary>Icons shown after someone unlocks the achievement.</summary>
        [JsonProperty("unlockedIcons")]
        public List<ModelsIcon> UnlockedIcons { get; set; }
    }

    /// <summary>Summary counts for achievements in a collection.</summary>
    public class ModelsAdditionalInfo
    {
        /// <summary>Total number of achievements.</summary>
        [JsonProperty("numberOfAchievements")]
        public long NumberOfAchievements { get; set; }
        /// <summary>Number of achievements hidden from view.</summary>
        [JsonProperty("numberOfHiddenAchievements")]
        public long NumberOfHiddenAchievements { get; set; }
        /// <summary>Number of achievements that are visible.</summary>
        [JsonProperty("numberOfVisibleAchievements")]
        public long NumberOfVisibleAchievements { get; set; }
    }

    public class ModelsBatchQueryUserAchievementRequest
    {
        [JsonProperty("codes")]
        public List<string> Codes { get; set; }
        [JsonProperty("status")]
        public int Status { get; set; }
    }

    /// <summary>Result returned for a bulk PSN event creation request.</summary>
    public class ModelsBulkCreatePSNEventResponse
    {
        /// <summary>Results for each PSN event in the bulk request.</summary>
        [JsonProperty("data")]
        public List<ModelsPSNEventResult> Data { get; set; }
    }

    /// <summary>Request body for bulk PSN event creation.</summary>
    public class ModelsBulkCreatePSNEvents
    {
        /// <summary>PSN events to create in the bulk request.</summary>
        [JsonProperty("data")]
        public List<ModelsCreatePSNEvent> Data { get; set; }
    }

    /// <summary>Request body for bulk achievement unlock.</summary>
    public class ModelsBulkUnlockAchievementRequest
    {
        /// <summary>Achievement codes to unlock.</summary>
        [JsonProperty("achievementCodes")]
        public List<string> AchievementCodes { get; set; }
    }

    /// <summary>Result for an individual achievement in a bulk unlock request.</summary>
    public class ModelsBulkUnlockAchievementResponse
    {
        /// <summary>Unique code for the achievement.</summary>
        [JsonProperty("achievementCode")]
        public string AchievementCode { get; set; }
        [JsonProperty("errorDetail")]
        public ModelsErrorDetails? ErrorDetail { get; set; }
        /// <summary>Whether the achievement unlock succeeded.</summary>
        [JsonProperty("success")]
        public bool Success { get; set; }
    }

    /// <summary>Contribution details for a user's progress toward a global achievement.</summary>
    public class ModelsContributorResponse
    {
        /// <summary>Unique code for the contributed global achievement.</summary>
        [JsonProperty("achievementCode")]
        public string AchievementCode { get; set; }
        /// <summary>Amount of progress the user has contributed to the global achievement.</summary>
        [JsonProperty("contributedValue")]
        public double ContributedValue { get; set; }
        /// <summary>Timestamp marking contribution record creation. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Unique identifier for the contribution record.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Namespace the contribution belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Timestamp when the contribution record was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
        /// <summary>Unique identifier for the contributing user.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>PSN event data linked to a game user and third-party user account.</summary>
    public class ModelsCreatePSNEvent
    {
        /// <summary>PSN events to submit for the user.</summary>
        [JsonProperty("events")]
        public List<ModelsPSNEvent> Events { get; set; }
        /// <summary>Third-party user identifier associated with the PSN account.</summary>
        [JsonProperty("thirdPartyUserId")]
        public string ThirdPartyUserId { get; set; }
        /// <summary>Unique identifier for the game user.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Detailed error information returned for a failed operation.</summary>
    public class ModelsErrorDetails
    {
        /// <summary>Numeric error code for the failure.</summary>
        [JsonProperty("errorCode")]
        public int ErrorCode { get; set; }
        /// <summary>Human-readable explanation of the failure.</summary>
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
        /// <summary>Reference identifier returned by the third-party platform.</summary>
        [JsonProperty("thirdPartyReferenceId")]
        public string? ThirdPartyReferenceId { get; set; }
    }

    /// <summary>Global achievement data returned for a user or namespace query.</summary>
    public class ModelsGlobalAchievementResponse
    {
        /// <summary>Timestamp marking when a user completed the global achievement, if available.</summary>
        [JsonProperty("achievedAt")]
        public string? AchievedAt { get; set; }
        /// <summary>Unique code that identifies the global achievement.</summary>
        [JsonProperty("achievementCode")]
        public string AchievementCode { get; set; }
        /// <summary>Timestamp marking global achievement record creation.</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Unique identifier for the global achievement record.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Most recent contribution value recorded toward the global achievement.</summary>
        [JsonProperty("latestValue")]
        public double LatestValue { get; set; }
        /// <summary>Localized display names for the global achievement keyed by language code.</summary>
        [JsonProperty("name")]
        public Dictionary<string, string> Name { get; set; }
        /// <summary>Namespace that owns the global achievement.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Current status of the global achievement.</summary>
        [JsonProperty("status")]
        public int Status { get; set; }
        /// <summary>Timestamp when the global achievement record was last updated, if available.</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
    }

    /// <summary>Icon metadata used to render achievement imagery.</summary>
    public class ModelsIcon
    {
        /// <summary>Identifier for the icon asset.</summary>
        [JsonProperty("slug")]
        public string Slug { get; set; }
        /// <summary>Absolute URL where clients can retrieve the icon asset.</summary>
        [JsonProperty("url")]
        public string Url { get; set; }
    }

    /// <summary>Paginated list of achievement records.</summary>
    public class ModelsPaginatedAchievementResponse
    {
        /// <summary>Achievement records returned for the current page.</summary>
        [JsonProperty("data")]
        public List<ModelsAchievementResponse> Data { get; set; }
        [JsonProperty("paging")]
        public ModelsPagination Paging { get; set; }
    }

    /// <summary>Paginated list of contributor records.</summary>
    public class ModelsPaginatedContributorResponse
    {
        /// <summary>Contributor records returned for the current page.</summary>
        [JsonProperty("data")]
        public List<ModelsContributorResponse> Data { get; set; }
        [JsonProperty("paging")]
        public ModelsPagination Paging { get; set; }
    }

    /// <summary>Paginated list of global achievement records.</summary>
    public class ModelsPaginatedGlobalAchievementResponse
    {
        /// <summary>Global achievement records returned for the current page.</summary>
        [JsonProperty("data")]
        public List<ModelsGlobalAchievementResponse> Data { get; set; }
        [JsonProperty("paging")]
        public ModelsPagination Paging { get; set; }
    }

    /// <summary>Paginated list of tag records.</summary>
    public class ModelsPaginatedTagResponse
    {
        /// <summary>Tag records returned for the current page.</summary>
        [JsonProperty("data")]
        public List<ModelsTagResponse> Data { get; set; }
        [JsonProperty("paging")]
        public ModelsPagination Paging { get; set; }
    }

    /// <summary>Paginated list of user achievement records.</summary>
    public class ModelsPaginatedUserAchievementResponse
    {
        [JsonProperty("countInfo")]
        public ModelsAdditionalInfo CountInfo { get; set; }
        /// <summary>User achievement records returned for the current page.</summary>
        [JsonProperty("data")]
        public List<ModelsUserAchievementResponse> Data { get; set; }
        [JsonProperty("paging")]
        public ModelsPagination Paging { get; set; }
    }

    /// <summary>Paginated list of user contribution records.</summary>
    public class ModelsPaginatedUserContributionResponse
    {
        /// <summary>User contribution records returned for the current page.</summary>
        [JsonProperty("data")]
        public List<ModelsUserContributionResponse> Data { get; set; }
        [JsonProperty("paging")]
        public ModelsPagination Paging { get; set; }
    }

    /// <summary>Pagination cursors for navigating through a result set.</summary>
    public class ModelsPagination
    {
        /// <summary>Cursor or token for retrieving the next page of results.</summary>
        [JsonProperty("next")]
        public string Next { get; set; }
        /// <summary>Cursor or token for retrieving the previous page of results.</summary>
        [JsonProperty("previous")]
        public string Previous { get; set; }
    }

    /// <summary>PlayStation Network event submitted for bulk processing.</summary>
    public class ModelsPSNEvent
    {
        /// <summary>Timestamp when the event occurred.</summary>
        [JsonProperty("dateTime")]
        public string DateTime { get; set; }
        [JsonProperty("eventData")]
        public ModelsPSNEventData EventData { get; set; }
        /// <summary>Unique identifier for the event.</summary>
        [JsonProperty("eventId")]
        public string EventId { get; set; }
        /// <summary>Version of the event data schema.</summary>
        [JsonProperty("version")]
        public string Version { get; set; }
    }

    /// <summary>Payload details attached to a PlayStation Network event.</summary>
    public class ModelsPSNEventData
    {
        /// <summary>Name of the event emitted by the platform.</summary>
        [JsonProperty("eventName")]
        public string EventName { get; set; }
        /// <summary>Event-specific attributes included with the event data.</summary>
        [JsonProperty("properties")]
        public Dictionary<string, object> Properties { get; set; }
    }

    /// <summary>Result returned for an individual PlayStation Network event submission.</summary>
    public class ModelsPSNEventResult
    {
        [JsonProperty("errorDetail")]
        public ModelsErrorDetails? ErrorDetail { get; set; }
        /// <summary>Whether the service processed the event successfully.</summary>
        [JsonProperty("isSuccess")]
        public bool IsSuccess { get; set; }
        /// <summary>Third-party platform identifier for the user associated with the event.</summary>
        [JsonProperty("thirdPartyUserId")]
        public string ThirdPartyUserId { get; set; }
    }

    /// <summary>Public achievement data returned by achievement query endpoints.</summary>
    public class ModelsPublicAchievementResponse
    {
        /// <summary>Unique code that identifies the achievement.</summary>
        [JsonProperty("achievementCode")]
        public string AchievementCode { get; set; }
        /// <summary>Timestamp marking achievement creation.</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Custom metadata attached to the achievement.</summary>
        [JsonProperty("customAttributes")]
        public Dictionary<string, object>? CustomAttributes { get; set; }
        /// <summary>Display description of the achievement.</summary>
        [JsonProperty("description")]
        public string Description { get; set; }
        /// <summary>Whether the achievement applies globally across users.</summary>
        [JsonProperty("global")]
        public bool Global { get; set; }
        /// <summary>Target value required to complete the achievement when incremental progress applies.</summary>
        [JsonProperty("goalValue")]
        public double? GoalValue { get; set; }
        /// <summary>Whether the achievement stays hidden until someone unlocks or reveals it.</summary>
        [JsonProperty("hidden")]
        public bool Hidden { get; set; }
        /// <summary>Whether the service accumulates progress toward the achievement over time.</summary>
        [JsonProperty("incremental")]
        public bool Incremental { get; set; }
        /// <summary>Sort order used when listing achievements.</summary>
        [JsonProperty("listOrder")]
        public int ListOrder { get; set; }
        /// <summary>Icon variants shown while the achievement is still locked.</summary>
        [JsonProperty("lockedIcons")]
        public List<ModelsIcon> LockedIcons { get; set; }
        /// <summary>Display name of the achievement.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Namespace that owns the achievement.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Statistic code used to track progress for the achievement.</summary>
        [JsonProperty("statCode")]
        public string? StatCode { get; set; }
        /// <summary>Achievement progression status.</summary>
        [JsonProperty("status")]
        public ModelsPublicAchievementResponseStatus? Status { get; set; }
        /// <summary>Tags associated with the achievement.</summary>
        [JsonProperty("tags")]
        public List<string> Tags { get; set; }
        /// <summary>Icon variants shown after someone unlocks the achievement.</summary>
        [JsonProperty("unlockedIcons")]
        public List<ModelsIcon> UnlockedIcons { get; set; }
        /// <summary>Timestamp when the achievement was last updated.</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsPublicAchievementResponseStatus
    {
        [EnumMember(Value = "INIT")]
        INIT,
        [EnumMember(Value = "TIED")]
        TIED
    }

    /// <summary>Paginated public achievement response.</summary>
    public class ModelsPublicAchievementsResponse
    {
        /// <summary>Public achievement records returned for the current page.</summary>
        [JsonProperty("data")]
        public List<ModelsPublicAchievementResponse> Data { get; set; }
        [JsonProperty("paging")]
        public ModelsPagination Paging { get; set; }
    }

    /// <summary>Tag metadata returned by tag listing endpoints.</summary>
    public class ModelsTagResponse
    {
        /// <summary>Timestamp marking tag creation.</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Tag name.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Namespace that owns the tag.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
    }

    /// <summary>Achievement progress data for a specific user.</summary>
    public class ModelsUserAchievementResponse
    {
        /// <summary>Timestamp when the user achieved the achievement.</summary>
        [JsonProperty("achievedAt")]
        public string AchievedAt { get; set; }
        /// <summary>Unique code that identifies the achievement.</summary>
        [JsonProperty("achievementCode")]
        public string AchievementCode { get; set; }
        /// <summary>Unique identifier for the user achievement record.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Most recent progress value recorded for the user.</summary>
        [JsonProperty("latestValue")]
        public double LatestValue { get; set; }
        /// <summary>Localized display names for the achievement keyed by language code.</summary>
        [JsonProperty("name")]
        public Dictionary<string, string> Name { get; set; }
        /// <summary>Current status of the user's achievement progress.</summary>
        [JsonProperty("status")]
        public int Status { get; set; }
    }

    /// <summary>Contribution data for a user's progress toward a global achievement.</summary>
    public class ModelsUserContributionResponse
    {
        /// <summary>Unique code that identifies the global achievement.</summary>
        [JsonProperty("achievementCode")]
        public string AchievementCode { get; set; }
        /// <summary>Whether the user can claim the reward for the global achievement.</summary>
        [JsonProperty("canClaimReward")]
        public bool CanClaimReward { get; set; }
        /// <summary>Amount the user has contributed toward the global achievement.</summary>
        [JsonProperty("contributedValue")]
        public double ContributedValue { get; set; }
        /// <summary>Unique identifier for the user contribution record.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Name is achievement name</summary>
        [JsonProperty("name")]
        public Dictionary<string, string> Name { get; set; }
        /// <summary>Namespace that owns the global achievement.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Unique identifier of the user who made the contribution.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Standard error response returned by the service.</summary>
    public class ResponseError
    {
        /// <summary>Numeric error code for the failure.</summary>
        [JsonProperty("errorCode")]
        public int ErrorCode { get; set; }
        /// <summary>Human-readable explanation of the failure.</summary>
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
    }

    /// <summary>Summary of the results from importing achievement configuration data.</summary>
    public class ServiceImportConfigResponse
    {
        /// <summary>Configuration entries that failed to import.</summary>
        [JsonProperty("failedConfigs")]
        public List<string> FailedConfigs { get; set; }
        /// <summary>Configuration entries the import process skipped.</summary>
        [JsonProperty("ignoredConfigs")]
        public List<string> IgnoredConfigs { get; set; }
        /// <summary>Configuration entries created during import.</summary>
        [JsonProperty("newConfigs")]
        public List<string> NewConfigs { get; set; }
        /// <summary>Configuration entries replaced during import.</summary>
        [JsonProperty("replacedConfigs")]
        public List<string> ReplacedConfigs { get; set; }
    }

}