// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace AccelByte.SDK.Services.SeasonPass.Models
{
    /// <summary>Request body for bulk-retrieving current season progression.</summary>
    public class BulkUserProgressionRequest
    {
        /// <summary>List of user IDs to retrieve season progression for.</summary>
        [JsonProperty("userIds")]
        public List<string>? UserIds { get; set; }
    }

    /// <summary>A DTO object for claimable rewards.</summary>
    public class ClaimableRewards
    {
        /// <summary>Claiming rewards, zero based tier index as key, rewards per pass as value</summary>
        [JsonProperty("claimingRewards")]
        public Dictionary<string, object> ClaimingRewards { get; set; }
        /// <summary>To claim rewards, zero based tier index as key, rewards per pass as value</summary>
        [JsonProperty("toClaimRewards")]
        public Dictionary<string, object> ToClaimRewards { get; set; }
    }

    /// <summary>A DTO object for claimable user season data.</summary>
    public class ClaimableUserSeasonInfo
    {
        /// <summary>Claiming rewards, zero based tier index as key, rewards per pass as value</summary>
        [JsonProperty("claimingRewards")]
        public Dictionary<string, object> ClaimingRewards { get; set; }
        /// <summary>Whether cleared all tiers</summary>
        [JsonProperty("cleared")]
        public bool Cleared { get; set; }
        /// <summary>Creation timestamp for the user season record. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Gained exp for current tier</summary>
        [JsonProperty("currentExp")]
        public int CurrentExp { get; set; }
        /// <summary>Current tier index, zero based</summary>
        [JsonProperty("currentTierIndex")]
        public int CurrentTierIndex { get; set; }
        /// <summary>Enroll date time</summary>
        [JsonProperty("enrolledAt")]
        public string EnrolledAt { get; set; }
        /// <summary>List of pass codes the user has enrolled in for this season.</summary>
        [JsonProperty("enrolledPasses")]
        public List<string> EnrolledPasses { get; set; }
        /// <summary>Unique identifier for the user season record.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Last tier index, zero based</summary>
        [JsonProperty("lastTierIndex")]
        public int LastTierIndex { get; set; }
        /// <summary>Namespace the user season belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Required exp for current tier</summary>
        [JsonProperty("requiredExp")]
        public int RequiredExp { get; set; }
        /// <summary>Season summary</summary>
        [JsonProperty("season")]
        public SeasonSummary? Season { get; set; }
        /// <summary>Unique identifier for the season.</summary>
        [JsonProperty("seasonId")]
        public string SeasonId { get; set; }
        /// <summary>To claim rewards, zero based tier index as key, rewards per pass as value</summary>
        [JsonProperty("toClaimRewards")]
        public Dictionary<string, object> ToClaimRewards { get; set; }
        /// <summary>Total experience points earned in the season.</summary>
        [JsonProperty("totalExp")]
        public long? TotalExp { get; set; }
        /// <summary>Total paid-for exp</summary>
        [JsonProperty("totalPaidForExp")]
        public long? TotalPaidForExp { get; set; }
        /// <summary>Total experience points earned through gameplay activity.</summary>
        [JsonProperty("totalSweatExp")]
        public long? TotalSweatExp { get; set; }
        /// <summary>Timestamp when the user season record was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>AccelByte user ID of the season participant.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Error response envelope containing the error code, message, and optional permission information.</summary>
    public class ErrorEntity
    {
        /// <summary>Internal server error stack trace in configured environment</summary>
        [JsonProperty("devStackTrace")]
        public string? DevStackTrace { get; set; }
        /// <summary>Numeric error code</summary>
        [JsonProperty("errorCode")]
        public int ErrorCode { get; set; }
        /// <summary>Human-readable description of the error.</summary>
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
        /// <summary>Key-value pairs substituted into the error message template.</summary>
        [JsonProperty("messageVariables")]
        public Dictionary<string, string>? MessageVariables { get; set; }
        [JsonProperty("requiredPermission")]
        public Permission? RequiredPermission { get; set; }
    }

    /// <summary>Strategy for handling experience points earned beyond the final tier. Defines whether to convert excess EXP to virtual currency or discard it.</summary>
    public class ExcessStrategy
    {
        /// <summary>Virtual currency for grant, required while method is CURRENCY</summary>
        [JsonProperty("currency")]
        public string? Currency { get; set; }
        /// <summary>Method while excess the final tier exp</summary>
        [JsonProperty("method")]
        public ExcessStrategyMethod Method { get; set; }
        /// <summary>Percent per exp, required while method is CURRENCY</summary>
        [JsonProperty("percentPerExp")]
        public int? PercentPerExp { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ExcessStrategyMethod
    {
        [EnumMember(Value = "CURRENCY")]
        CURRENCY,
        [EnumMember(Value = "NONE")]
        NONE
    }

    /// <summary>A DTO object for exp grant history details.</summary>
    public class ExpGrantHistoryInfo
    {
        /// <summary>Acquired at</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Amount of experience points granted.</summary>
        [JsonProperty("grantExp")]
        public long GrantExp { get; set; }
        /// <summary>Unique identifier for the experience grant record.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Namespace the experience grant belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Unique identifier for the season.</summary>
        [JsonProperty("seasonId")]
        public string SeasonId { get; set; }
        /// <summary>Source that triggered the experience grant.</summary>
        [JsonProperty("source")]
        public ExpGrantHistoryInfoSource? Source { get; set; }
        /// <summary>Reason tags associated with the experience grant.</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>AccelByte user ID of the recipient.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ExpGrantHistoryInfoSource
    {
        [EnumMember(Value = "PAID_FOR")]
        PAIDFOR,
        [EnumMember(Value = "SWEAT")]
        SWEAT
    }

    /// <summary>Paginated result containing experience grant history entries.</summary>
    public class ExpGrantHistoryPagingSlicedResult
    {
        /// <summary>List of experience grant history entries.</summary>
        [JsonProperty("data")]
        public List<ExpGrantHistoryInfo> Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
        /// <summary>Total number of experience grant history entries matching the query.</summary>
        [JsonProperty("total")]
        public long? Total { get; set; }
    }

    /// <summary>Validation error for a specific field, including the field name, submitted value, and error details.</summary>
    public class FieldValidationError
    {
        /// <summary>Error code identifying the validation failure category.</summary>
        [JsonProperty("errorCode")]
        public string? ErrorCode { get; set; }
        /// <summary>Name of the field that failed validation.</summary>
        [JsonProperty("errorField")]
        public string? ErrorField { get; set; }
        /// <summary>Human-readable description of the validation error.</summary>
        [JsonProperty("errorMessage")]
        public string? ErrorMessage { get; set; }
        /// <summary>The value submitted for the field that failed validation.</summary>
        [JsonProperty("errorValue")]
        public string? ErrorValue { get; set; }
        /// <summary>Key-value pairs substituted into the error message template.</summary>
        [JsonProperty("messageVariables")]
        public Dictionary<string, string>? MessageVariables { get; set; }
    }

    /// <summary>A DTO object for season full content.</summary>
    public class FullSeasonInfo
    {
        /// <summary>Unique identifier for the season.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Season artwork for display across different resolutions.</summary>
        [JsonProperty("images")]
        public List<Image>? Images { get; set; }
        /// <summary>Localization, {language: localization} map</summary>
        [JsonProperty("localizations")]
        public Dictionary<string, Localization> Localizations { get; set; }
        /// <summary>Name, max length is 127</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Namespace the season belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>List of passes available in the season.</summary>
        [JsonProperty("passes")]
        public List<PassInfo> Passes { get; set; }
        /// <summary>Map of reward definitions available in the season, keyed by reward code.</summary>
        [JsonProperty("rewards")]
        public Dictionary<string, RewardInfo> Rewards { get; set; }
        /// <summary>Ordered list of tier progression levels in the season.</summary>
        [JsonProperty("tiers")]
        public List<Tier> Tiers { get; set; }
    }

    /// <summary>Image asset with dimensions and URLs for standard and small sizes.</summary>
    public class Image
    {
        /// <summary>Image for</summary>
        [JsonProperty("as")]
        public string? As { get; set; }
        /// <summary>Image caption</summary>
        [JsonProperty("caption")]
        public string? Caption { get; set; }
        /// <summary>Image height in pixels.</summary>
        [JsonProperty("height")]
        public int Height { get; set; }
        /// <summary>URL of the full-size image.</summary>
        [JsonProperty("imageUrl")]
        public string ImageUrl { get; set; }
        /// <summary>URL of the small-size image.</summary>
        [JsonProperty("smallImageUrl")]
        public string? SmallImageUrl { get; set; }
        /// <summary>Image width in pixels.</summary>
        [JsonProperty("width")]
        public int Width { get; set; }
    }

    /// <summary>A DTO object for item references.</summary>
    public class ItemReference
    {
        /// <summary>Module or feature area the item belongs to.</summary>
        [JsonProperty("module")]
        public string? Module { get; set; }
        /// <summary>List of item references within the module.</summary>
        [JsonProperty("references")]
        public List<object>? References { get; set; }
    }

    /// <summary>A DTO object for item references info.</summary>
    public class ItemReferenceInfo
    {
        /// <summary>List of item references within this group.</summary>
        [JsonProperty("references")]
        public List<ItemReference>? References { get; set; }
    }

    /// <summary>A DTO object for listing season info.</summary>
    public class ListSeasonInfo
    {
        /// <summary>Season creation timestamp. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Default language, BCP 47 language tag</summary>
        [JsonProperty("defaultLanguage")]
        public string DefaultLanguage { get; set; }
        /// <summary>End date time</summary>
        [JsonProperty("end")]
        public string End { get; set; }
        /// <summary>Unique identifier for the season.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Name, max length is 127</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Namespace the season belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>List of pass codes available in the season.</summary>
        [JsonProperty("passCodes")]
        public List<string>? PassCodes { get; set; }
        /// <summary>Season publication timestamp. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("publishedAt")]
        public string? PublishedAt { get; set; }
        /// <summary>Start date time</summary>
        [JsonProperty("start")]
        public string Start { get; set; }
        /// <summary>Current status of the season. Valid values: DRAFT, PUBLISHED, RETIRED.</summary>
        [JsonProperty("status")]
        public ListSeasonInfoStatus Status { get; set; }
        /// <summary>Identifier of the ecommerce item for tier upgrades.</summary>
        [JsonProperty("tierItemId")]
        public string TierItemId { get; set; }
        /// <summary>Display name of the tier-upgrade ecommerce item.</summary>
        [JsonProperty("tierItemName")]
        public string TierItemName { get; set; }
        /// <summary>Timestamp when the season was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ListSeasonInfoStatus
    {
        [EnumMember(Value = "DRAFT")]
        DRAFT,
        [EnumMember(Value = "PUBLISHED")]
        PUBLISHED,
        [EnumMember(Value = "RETIRED")]
        RETIRED
    }

    /// <summary>Paginated result containing a list of seasons with basic season info.</summary>
    public class ListSeasonInfoPagingSlicedResult
    {
        /// <summary>List of seasons returned by the query.</summary>
        [JsonProperty("data")]
        public List<ListSeasonInfo> Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
    }

    /// <summary>A DTO object for listing user season data.</summary>
    public class ListUserSeasonInfo
    {
        /// <summary>Whether cleared all tiers</summary>
        [JsonProperty("cleared")]
        public bool Cleared { get; set; }
        /// <summary>Current tier index, zero based</summary>
        [JsonProperty("currentTierIndex")]
        public int CurrentTierIndex { get; set; }
        /// <summary>Enroll date time</summary>
        [JsonProperty("enrolledAt")]
        public string EnrolledAt { get; set; }
        /// <summary>Unique identifier for the user season enrollment record.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Last tier index, zero based</summary>
        [JsonProperty("lastTierIndex")]
        public int LastTierIndex { get; set; }
        /// <summary>Namespace the enrollment belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Season summary</summary>
        [JsonProperty("season")]
        public SeasonSummary? Season { get; set; }
        /// <summary>Unique identifier of the season where the user participates.</summary>
        [JsonProperty("seasonId")]
        public string SeasonId { get; set; }
        /// <summary>Unique identifier of the user.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Paginated result containing a list of user season enrollment records.</summary>
    public class ListUserSeasonInfoPagingSlicedResult
    {
        /// <summary>List of user season enrollment records returned by the query.</summary>
        [JsonProperty("data")]
        public List<ListUserSeasonInfo> Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
        /// <summary>Total number of user season enrollment records matching the query.</summary>
        [JsonProperty("total")]
        public long? Total { get; set; }
    }

    /// <summary>Localization data containing a title and description for a single locale.</summary>
    public class Localization
    {
        /// <summary>description info</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Localized display title for the item.</summary>
        [JsonProperty("title")]
        public string? Title { get; set; }
    }

    /// <summary>A DTO object for public user retrieving pass info.</summary>
    public class LocalizedPassInfo
    {
        /// <summary>Whether users are automatically enrolled in this pass.</summary>
        [JsonProperty("autoEnroll")]
        public bool AutoEnroll { get; set; }
        /// <summary>Unique code identifying the pass within the season.</summary>
        [JsonProperty("code")]
        public string Code { get; set; }
        /// <summary>Pass creation timestamp. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>description info</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Display order of the pass within the season.</summary>
        [JsonProperty("displayOrder")]
        public string DisplayOrder { get; set; }
        /// <summary>Images associated with the pass.</summary>
        [JsonProperty("images")]
        public List<Image>? Images { get; set; }
        /// <summary>Language of the localized content. BCP 47 language tag (e.g. en, zh-Hans).</summary>
        [JsonProperty("language")]
        public string Language { get; set; }
        /// <summary>Namespace the pass belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Identifier of the ecommerce item for this pass.</summary>
        [JsonProperty("passItemId")]
        public string PassItemId { get; set; }
        /// <summary>Unique identifier of the season this pass belongs to.</summary>
        [JsonProperty("seasonId")]
        public string SeasonId { get; set; }
        /// <summary>Localized display title for the pass.</summary>
        [JsonProperty("title")]
        public string? Title { get; set; }
        /// <summary>Timestamp when the pass was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    /// <summary>A DTO object for public user retrieving season info.</summary>
    public class LocalizedSeasonInfo
    {
        /// <summary>Whether auto claim rewards</summary>
        [JsonProperty("autoClaim")]
        public bool AutoClaim { get; set; }
        /// <summary>Season creation timestamp. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>description info</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>End date time</summary>
        [JsonProperty("end")]
        public string End { get; set; }
        /// <summary>Unique identifier for the season.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Images associated with the season.</summary>
        [JsonProperty("images")]
        public List<Image>? Images { get; set; }
        /// <summary>Language of the localized content. BCP 47 language tag (e.g. en, zh-Hans).</summary>
        [JsonProperty("language")]
        public string Language { get; set; }
        /// <summary>Name, max length is 127</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Namespace the season belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>List of pass codes available in the season.</summary>
        [JsonProperty("passCodes")]
        public List<string>? PassCodes { get; set; }
        /// <summary>Localized pass details available in the season.</summary>
        [JsonProperty("passes")]
        public List<LocalizedPassInfo> Passes { get; set; }
        /// <summary>Season publication timestamp. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("publishedAt")]
        public string? PublishedAt { get; set; }
        /// <summary>Rewards available in the season, keyed by reward code.</summary>
        [JsonProperty("rewards")]
        public Dictionary<string, RewardInfo> Rewards { get; set; }
        /// <summary>Start date time</summary>
        [JsonProperty("start")]
        public string Start { get; set; }
        /// <summary>Current status of the season. Valid values: DRAFT, PUBLISHED, RETIRED.</summary>
        [JsonProperty("status")]
        public LocalizedSeasonInfoStatus Status { get; set; }
        /// <summary>Identifier of the ecommerce item for tier upgrades.</summary>
        [JsonProperty("tierItemId")]
        public string TierItemId { get; set; }
        /// <summary>Tiers in the season, in ascending order.</summary>
        [JsonProperty("tiers")]
        public List<Tier> Tiers { get; set; }
        /// <summary>Localized display title for the season.</summary>
        [JsonProperty("title")]
        public string? Title { get; set; }
        /// <summary>Timestamp when the season was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum LocalizedSeasonInfoStatus
    {
        [EnumMember(Value = "DRAFT")]
        DRAFT,
        [EnumMember(Value = "PUBLISHED")]
        PUBLISHED,
        [EnumMember(Value = "RETIRED")]
        RETIRED
    }

    /// <summary>Indicates whether a user owns a particular pass.</summary>
    public class Ownership
    {
        /// <summary>Ownership</summary>
        [JsonProperty("owned")]
        public bool Owned { get; set; }
    }

    /// <summary>Cursor-based pagination links for navigating result sets.</summary>
    public class Paging
    {
        /// <summary>Cursor pointing to the next page of results. Absent when no further pages exist.</summary>
        [JsonProperty("next")]
        public string? Next { get; set; }
        /// <summary>Cursor pointing to the previous page of results. Absent when on the first page.</summary>
        [JsonProperty("previous")]
        public string? Previous { get; set; }
    }

    /// <summary>A DTO object for creating pass API call.</summary>
    public class PassCreate
    {
        /// <summary>Whether users are automatically enrolled in this pass. Applies to free passes only. Defaults to false.</summary>
        [JsonProperty("autoEnroll")]
        public bool? AutoEnroll { get; set; }
        /// <summary>Code, allowed characters from a-z0-9_:- and start/end in alphanumeric, max length is 255</summary>
        [JsonProperty("code")]
        public string Code { get; set; }
        /// <summary>DisplayOrder for frontend to arrange the pass</summary>
        [JsonProperty("displayOrder")]
        public int DisplayOrder { get; set; }
        /// <summary>Images associated with the pass.</summary>
        [JsonProperty("images")]
        public List<Image>? Images { get; set; }
        /// <summary>Localization, {language: localization} map</summary>
        [JsonProperty("localizations")]
        public Dictionary<string, Localization> Localizations { get; set; }
        /// <summary>Identifier of the ecommerce item for this pass.</summary>
        [JsonProperty("passItemId")]
        public string PassItemId { get; set; }
    }

    /// <summary>A DTO object for pass info.</summary>
    public class PassInfo
    {
        /// <summary>Whether users are automatically enrolled in this pass.</summary>
        [JsonProperty("autoEnroll")]
        public bool AutoEnroll { get; set; }
        /// <summary>Unique code identifying the pass within the season.</summary>
        [JsonProperty("code")]
        public string Code { get; set; }
        /// <summary>Pass creation timestamp. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Display order of the pass within the season.</summary>
        [JsonProperty("displayOrder")]
        public string DisplayOrder { get; set; }
        /// <summary>Images associated with the pass.</summary>
        [JsonProperty("images")]
        public List<Image>? Images { get; set; }
        /// <summary>Localization, {language: localization} map</summary>
        [JsonProperty("localizations")]
        public Dictionary<string, Localization> Localizations { get; set; }
        /// <summary>Namespace the pass belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Identifier of the ecommerce item for this pass.</summary>
        [JsonProperty("passItemId")]
        public string PassItemId { get; set; }
        /// <summary>Display name of the ecommerce item for this pass.</summary>
        [JsonProperty("passItemName")]
        public string PassItemName { get; set; }
        /// <summary>Unique identifier of the season this pass belongs to.</summary>
        [JsonProperty("seasonId")]
        public string SeasonId { get; set; }
        /// <summary>Timestamp when the pass was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    /// <summary>A DTO object for updating pass API call.</summary>
    public class PassUpdate
    {
        /// <summary>Whether users are automatically enrolled in this pass. Applies to free passes only.</summary>
        [JsonProperty("autoEnroll")]
        public bool? AutoEnroll { get; set; }
        /// <summary>DisplayOrder for frontend to arrange the pass</summary>
        [JsonProperty("displayOrder")]
        public int? DisplayOrder { get; set; }
        /// <summary>Images associated with the pass.</summary>
        [JsonProperty("images")]
        public List<Image>? Images { get; set; }
        /// <summary>Localization, {language: localization} map</summary>
        [JsonProperty("localizations")]
        public Dictionary<string, Localization>? Localizations { get; set; }
        /// <summary>Identifier of the ecommerce item for this pass.</summary>
        [JsonProperty("passItemId")]
        public string? PassItemId { get; set; }
    }

    /// <summary>A permission entry defining access to a resource with a specific action bitmask.</summary>
    public class Permission
    {
        /// <summary>Action bitmask granted on the resource (e.g. 2 = read, 4 = write).</summary>
        [JsonProperty("action")]
        public int? Action { get; set; }
        /// <summary>Resource identifier the permission applies to.</summary>
        [JsonProperty("resource")]
        public string? Resource { get; set; }
    }

    /// <summary>A DTO object for reason tags.</summary>
    public class ReasonTagsResult
    {
        /// <summary>List of reason tags associated with the season pass.</summary>
        [JsonProperty("tags")]
        public List<string> Tags { get; set; }
    }

    /// <summary>A DTO object for creating reward API call.</summary>
    public class RewardCreate
    {
        /// <summary>Code, allowed characters from a-z0-9_:- and start/end in alphanumeric, max length is 255</summary>
        [JsonProperty("code")]
        public string Code { get; set; }
        /// <summary>Currency, required when reward type is CURRENCY</summary>
        [JsonProperty("currency")]
        public RewardCurrency? Currency { get; set; }
        /// <summary>Thumbnail image displayed for the reward.</summary>
        [JsonProperty("image")]
        public Image? Image { get; set; }
        /// <summary>Unique identifier of the item granted as this reward. Required when type is ITEM. The item type must be one of: INGAMEITEM, COINS, BUNDLE.</summary>
        [JsonProperty("itemId")]
        public string? ItemId { get; set; }
        /// <summary>Item quantity or Currency amount, default 1</summary>
        [JsonProperty("quantity")]
        public int? Quantity { get; set; }
        /// <summary>Type, at current only support ITEM</summary>
        [JsonProperty("type")]
        public RewardCreateType Type { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum RewardCreateType
    {
        [EnumMember(Value = "CURRENCY")]
        CURRENCY,
        [EnumMember(Value = "ITEM")]
        ITEM
    }

    /// <summary>A DTO object for reward currency.</summary>
    public class RewardCurrency
    {
        /// <summary>Currency code, alphabet uppercase</summary>
        [JsonProperty("currencyCode")]
        public string CurrencyCode { get; set; }
        /// <summary>Namespace, allowed values: game namespace or publisher namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
    }

    /// <summary>A DTO object for reward info.</summary>
    public class RewardInfo
    {
        /// <summary>Unique code identifying the reward within the season.</summary>
        [JsonProperty("code")]
        public string Code { get; set; }
        /// <summary>Currency, required when reward type is CURRENCY</summary>
        [JsonProperty("currency")]
        public RewardCurrency? Currency { get; set; }
        /// <summary>Thumbnail image displayed for the reward.</summary>
        [JsonProperty("image")]
        public Image? Image { get; set; }
        /// <summary>Unique identifier of the item granted as this reward. Present when type is ITEM.</summary>
        [JsonProperty("itemId")]
        public string? ItemId { get; set; }
        /// <summary>Display name of the item granted as this reward. Present when type is ITEM.</summary>
        [JsonProperty("itemName")]
        public string? ItemName { get; set; }
        /// <summary>SKU of the item granted as this reward. Present when type is ITEM.</summary>
        [JsonProperty("itemSku")]
        public string? ItemSku { get; set; }
        /// <summary>Item category for this reward. Present when type is ITEM.</summary>
        [JsonProperty("itemType")]
        public RewardInfoItemType? ItemType { get; set; }
        /// <summary>Namespace the reward belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Item quantity or Currency amount, default 1</summary>
        [JsonProperty("quantity")]
        public int? Quantity { get; set; }
        /// <summary>Unique identifier of the season this reward belongs to.</summary>
        [JsonProperty("seasonId")]
        public string SeasonId { get; set; }
        /// <summary>Reward category. Valid values: CURRENCY, ITEM.</summary>
        [JsonProperty("type")]
        public RewardInfoType Type { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum RewardInfoItemType
    {
        [EnumMember(Value = "APP")]
        APP,
        [EnumMember(Value = "BUNDLE")]
        BUNDLE,
        [EnumMember(Value = "CODE")]
        CODE,
        [EnumMember(Value = "COINS")]
        COINS,
        [EnumMember(Value = "EXTENSION")]
        EXTENSION,
        [EnumMember(Value = "INGAMEITEM")]
        INGAMEITEM,
        [EnumMember(Value = "LOOTBOX")]
        LOOTBOX,
        [EnumMember(Value = "MEDIA")]
        MEDIA,
        [EnumMember(Value = "OPTIONBOX")]
        OPTIONBOX,
        [EnumMember(Value = "SEASON")]
        SEASON,
        [EnumMember(Value = "SUBSCRIPTION")]
        SUBSCRIPTION
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum RewardInfoType
    {
        [EnumMember(Value = "CURRENCY")]
        CURRENCY,
        [EnumMember(Value = "ITEM")]
        ITEM
    }

    /// <summary>A DTO object for updating reward API call.</summary>
    public class RewardUpdate
    {
        /// <summary>Currency, required when reward type is CURRENCY</summary>
        [JsonProperty("currency")]
        public RewardCurrency? Currency { get; set; }
        /// <summary>Thumbnail image displayed for the reward.</summary>
        [JsonProperty("image")]
        public Image? Image { get; set; }
        /// <summary>Unique identifier of the item granted as this reward. Required when type is ITEM. The item type must be one of: INGAMEITEM, COINS, BUNDLE.</summary>
        [JsonProperty("itemId")]
        public string? ItemId { get; set; }
        /// <summary>List of field names to explicitly set to null in this update.</summary>
        [JsonProperty("nullFields")]
        public List<string>? NullFields { get; set; }
        /// <summary>Item quantity or Currency amount, default 1</summary>
        [JsonProperty("quantity")]
        public int? Quantity { get; set; }
        /// <summary>Type, at current only support ITEM</summary>
        [JsonProperty("type")]
        public RewardUpdateType? Type { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum RewardUpdateType
    {
        [EnumMember(Value = "CURRENCY")]
        CURRENCY,
        [EnumMember(Value = "ITEM")]
        ITEM
    }

    /// <summary>A DTO object for clone season API call.</summary>
    public class SeasonCloneRequest
    {
        /// <summary>End date time</summary>
        [JsonProperty("end")]
        public string End { get; set; }
        /// <summary>Name, max length is 127</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Start date time</summary>
        [JsonProperty("start")]
        public string Start { get; set; }
    }

    /// <summary>A DTO object for creating season API call.</summary>
    public class SeasonCreate
    {
        /// <summary>Whether auto claim rewards, default true</summary>
        [JsonProperty("autoClaim")]
        public bool? AutoClaim { get; set; }
        /// <summary>Default language, BCP 47 language tag, default is en</summary>
        [JsonProperty("defaultLanguage")]
        public string? DefaultLanguage { get; set; }
        /// <summary>Default exp required for a tier</summary>
        [JsonProperty("defaultRequiredExp")]
        public int DefaultRequiredExp { get; set; }
        /// <summary>Unique identifier of the draft store associated with this season.</summary>
        [JsonProperty("draftStoreId")]
        public string DraftStoreId { get; set; }
        /// <summary>End date time</summary>
        [JsonProperty("end")]
        public string End { get; set; }
        /// <summary>Strategy applied when the user's EXP exceeds the final tier threshold. Defaults to NONE.</summary>
        [JsonProperty("excessStrategy")]
        public ExcessStrategy? ExcessStrategy { get; set; }
        /// <summary>Images associated with the season.</summary>
        [JsonProperty("images")]
        public List<Image>? Images { get; set; }
        /// <summary>Localization, {language: localization} map</summary>
        [JsonProperty("localizations")]
        public Dictionary<string, Localization> Localizations { get; set; }
        /// <summary>Name, max length is 127</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Start date time</summary>
        [JsonProperty("start")]
        public string Start { get; set; }
        /// <summary>Identifier of the ecommerce item for tier upgrades.</summary>
        [JsonProperty("tierItemId")]
        public string TierItemId { get; set; }
    }

    /// <summary>A DTO object for season info.</summary>
    public class SeasonInfo
    {
        /// <summary>Whether auto claim rewards</summary>
        [JsonProperty("autoClaim")]
        public bool AutoClaim { get; set; }
        /// <summary>Season creation timestamp. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Default language, BCP 47 language tag</summary>
        [JsonProperty("defaultLanguage")]
        public string DefaultLanguage { get; set; }
        /// <summary>Default required exp for a tier</summary>
        [JsonProperty("defaultRequiredExp")]
        public int DefaultRequiredExp { get; set; }
        /// <summary>Unique identifier of the draft store associated with this season.</summary>
        [JsonProperty("draftStoreId")]
        public string DraftStoreId { get; set; }
        /// <summary>End date time</summary>
        [JsonProperty("end")]
        public string End { get; set; }
        /// <summary>Strategy applied when the user's EXP exceeds the final tier threshold.</summary>
        [JsonProperty("excessStrategy")]
        public ExcessStrategy ExcessStrategy { get; set; }
        /// <summary>Unique identifier for the season.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Images associated with the season.</summary>
        [JsonProperty("images")]
        public List<Image>? Images { get; set; }
        /// <summary>Localization, {language: localization} map</summary>
        [JsonProperty("localizations")]
        public Dictionary<string, Localization> Localizations { get; set; }
        /// <summary>Name, max length is 127</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Namespace the season belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>List of pass codes available in the season.</summary>
        [JsonProperty("passCodes")]
        public List<string>? PassCodes { get; set; }
        /// <summary>Season publication timestamp. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("publishedAt")]
        public string? PublishedAt { get; set; }
        /// <summary>Start date time</summary>
        [JsonProperty("start")]
        public string Start { get; set; }
        /// <summary>Current status of the season. Valid values: DRAFT, PUBLISHED, RETIRED.</summary>
        [JsonProperty("status")]
        public SeasonInfoStatus Status { get; set; }
        /// <summary>Identifier of the ecommerce item for tier upgrades.</summary>
        [JsonProperty("tierItemId")]
        public string TierItemId { get; set; }
        /// <summary>Display name of the tier-upgrade ecommerce item.</summary>
        [JsonProperty("tierItemName")]
        public string TierItemName { get; set; }
        /// <summary>Timestamp when the season was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum SeasonInfoStatus
    {
        [EnumMember(Value = "DRAFT")]
        DRAFT,
        [EnumMember(Value = "PUBLISHED")]
        PUBLISHED,
        [EnumMember(Value = "RETIRED")]
        RETIRED
    }

    /// <summary>A DTO object for season summary.</summary>
    public class SeasonSummary
    {
        /// <summary>End date time</summary>
        [JsonProperty("end")]
        public string End { get; set; }
        /// <summary>Unique identifier for the season.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Name, max length is 127</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Namespace the season belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Season pass codes</summary>
        [JsonProperty("passCodes")]
        public List<string>? PassCodes { get; set; }
        /// <summary>Previous season, only present in some situation</summary>
        [JsonProperty("previous")]
        public SeasonSummary? Previous { get; set; }
        /// <summary>Season publication timestamp. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("publishedAt")]
        public string? PublishedAt { get; set; }
        /// <summary>Start date time</summary>
        [JsonProperty("start")]
        public string Start { get; set; }
        /// <summary>Current status of the season. Valid values: DRAFT, PUBLISHED, RETIRED.</summary>
        [JsonProperty("status")]
        public SeasonSummaryStatus Status { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum SeasonSummaryStatus
    {
        [EnumMember(Value = "DRAFT")]
        DRAFT,
        [EnumMember(Value = "PUBLISHED")]
        PUBLISHED,
        [EnumMember(Value = "RETIRED")]
        RETIRED
    }

    /// <summary>A DTO object for updating season API call.</summary>
    public class SeasonUpdate
    {
        /// <summary>Whether auto claim rewards</summary>
        [JsonProperty("autoClaim")]
        public bool? AutoClaim { get; set; }
        /// <summary>Default language, BCP 47 language tag</summary>
        [JsonProperty("defaultLanguage")]
        public string? DefaultLanguage { get; set; }
        /// <summary>Default exp required for a tier</summary>
        [JsonProperty("defaultRequiredExp")]
        public int? DefaultRequiredExp { get; set; }
        /// <summary>Unique identifier of the draft store associated with this season.</summary>
        [JsonProperty("draftStoreId")]
        public string? DraftStoreId { get; set; }
        /// <summary>End date time</summary>
        [JsonProperty("end")]
        public string? End { get; set; }
        /// <summary>Strategy applied when the user's EXP exceeds the final tier threshold.</summary>
        [JsonProperty("excessStrategy")]
        public ExcessStrategy? ExcessStrategy { get; set; }
        /// <summary>Images associated with the season.</summary>
        [JsonProperty("images")]
        public List<Image>? Images { get; set; }
        /// <summary>Localization, {language: localization} map</summary>
        [JsonProperty("localizations")]
        public Dictionary<string, Localization>? Localizations { get; set; }
        /// <summary>Name, max length is 127</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }
        /// <summary>Start date time</summary>
        [JsonProperty("start")]
        public string? Start { get; set; }
        /// <summary>Identifier of the ecommerce item for tier upgrades.</summary>
        [JsonProperty("tierItemId")]
        public string? TierItemId { get; set; }
    }

    /// <summary>A single tier within a season, defining the required EXP threshold and rewards unlocked at that tier.</summary>
    public class Tier
    {
        /// <summary>Tier id, auto generated.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }
        /// <summary>Required exp for tier, it will automatically use season defaultRequiredExp if not set</summary>
        [JsonProperty("requiredExp")]
        public int? RequiredExp { get; set; }
        /// <summary>Rewards unlocked at this tier, keyed by pass code with a list of reward codes as the value.</summary>
        [JsonProperty("rewards")]
        public Dictionary<string, object>? Rewards { get; set; }
    }

    /// <summary>A DTO object for creating tier API call.</summary>
    public class TierCreate
    {
        /// <summary>Zero-based index position for the new tier. Use -1 to append to the end. Defaults to -1.</summary>
        [JsonProperty("index")]
        public int? Index { get; set; }
        /// <summary>Create tier quantity, default 1</summary>
        [JsonProperty("quantity")]
        public int? Quantity { get; set; }
        /// <summary>Tier content, default null tier</summary>
        [JsonProperty("tier")]
        public TierInput? Tier { get; set; }
    }

    /// <summary>A DTO object for tier input.</summary>
    public class TierInput
    {
        /// <summary>Required exp for tier, it will automatically use season defaultRequiredExp if not set</summary>
        [JsonProperty("requiredExp")]
        public int? RequiredExp { get; set; }
        /// <summary>Rewards for this tier, keyed by pass code with a list of reward codes as the value.</summary>
        [JsonProperty("rewards")]
        public Dictionary<string, object>? Rewards { get; set; }
    }

    /// <summary>Paginated result containing a list of season tiers.</summary>
    public class TierPagingSlicedResult
    {
        /// <summary>List of tiers returned by the query.</summary>
        [JsonProperty("data")]
        public List<Tier> Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
        /// <summary>Total number of tiers in the season.</summary>
        [JsonProperty("total")]
        public long? Total { get; set; }
    }

    /// <summary>Request body for reordering a tier within the season.</summary>
    public class TierReorder
    {
        /// <summary>Target position for the tier after reordering. Zero-based. Use -1 to move the tier to the end.</summary>
        [JsonProperty("newIndex")]
        public int? NewIndex { get; set; }
    }

    /// <summary>A DTO object for granting user exp.</summary>
    public class UserExpGrant
    {
        /// <summary>Exp to grant</summary>
        [JsonProperty("exp")]
        public int? Exp { get; set; }
        /// <summary>Source of the EXP grant. Valid values: PAID_FOR, SWEAT.</summary>
        [JsonProperty("source")]
        public UserExpGrantSource? Source { get; set; }
        /// <summary>Optional tags to associate with this EXP grant for tracking purposes.</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum UserExpGrantSource
    {
        [EnumMember(Value = "PAID_FOR")]
        PAIDFOR,
        [EnumMember(Value = "SWEAT")]
        SWEAT
    }

    /// <summary>A DTO object for granting user pass.</summary>
    public class UserPassGrant
    {
        /// <summary>Pass code, required if passItemId null</summary>
        [JsonProperty("passCode")]
        public string? PassCode { get; set; }
        /// <summary>Unique identifier of the ecommerce item for this pass. Required when pass code is not provided; ignored when pass code is present.</summary>
        [JsonProperty("passItemId")]
        public string? PassItemId { get; set; }
    }

    /// <summary>A DTO object for user purchasable.</summary>
    public class UserPurchasable
    {
        /// <summary>Unique identifier of the ecommerce item linked to this pass.</summary>
        [JsonProperty("passItemId")]
        public string? PassItemId { get; set; }
        /// <summary>Tier item count, default 1</summary>
        [JsonProperty("tierItemCount")]
        public int? TierItemCount { get; set; }
        /// <summary>Identifier of the ecommerce item for tier upgrades.</summary>
        [JsonProperty("tierItemId")]
        public string? TierItemId { get; set; }
    }

    /// <summary>A DTO object for claiming user reward.</summary>
    public class UserRewardClaim
    {
        /// <summary>Code of the pass that unlocks this reward.</summary>
        [JsonProperty("passCode")]
        public string PassCode { get; set; }
        /// <summary>Code of the reward to claim.</summary>
        [JsonProperty("rewardCode")]
        public string RewardCode { get; set; }
        /// <summary>Zero-based index of the tier that unlocked this reward.</summary>
        [JsonProperty("tierIndex")]
        public int TierIndex { get; set; }
    }

    /// <summary>A DTO object for user season summary.</summary>
    public class UserSeasonSummary
    {
        /// <summary>Whether cleared all tiers</summary>
        [JsonProperty("cleared")]
        public bool? Cleared { get; set; }
        /// <summary>User season enrollment creation timestamp. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        /// <summary>Gained exp for current tier</summary>
        [JsonProperty("currentExp")]
        public int? CurrentExp { get; set; }
        /// <summary>Current tier index, zero based</summary>
        [JsonProperty("currentTierIndex")]
        public int? CurrentTierIndex { get; set; }
        /// <summary>Enroll date time</summary>
        [JsonProperty("enrolledAt")]
        public string? EnrolledAt { get; set; }
        /// <summary>Pass codes the user participates in for this season.</summary>
        [JsonProperty("enrolledPasses")]
        public List<string>? EnrolledPasses { get; set; }
        /// <summary>Unique identifier for the user season enrollment record.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }
        /// <summary>Last tier index, zero based</summary>
        [JsonProperty("lastTierIndex")]
        public int? LastTierIndex { get; set; }
        /// <summary>Namespace the enrollment belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Required exp for current tier</summary>
        [JsonProperty("requiredExp")]
        public int? RequiredExp { get; set; }
        /// <summary>Unique identifier of the season where the user participates.</summary>
        [JsonProperty("seasonId")]
        public string? SeasonId { get; set; }
        /// <summary>Timestamp when the enrollment record was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
        /// <summary>Unique identifier of the user.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>A DTO object for granting user tier.</summary>
    public class UserTierGrant
    {
        /// <summary>Count to grant</summary>
        [JsonProperty("count")]
        public int? Count { get; set; }
        /// <summary>Source of the tier grant. Valid values: PAID_FOR, SWEAT.</summary>
        [JsonProperty("source")]
        public UserTierGrantSource? Source { get; set; }
        /// <summary>Optional tags to associate with this tier grant for tracking purposes.</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum UserTierGrantSource
    {
        [EnumMember(Value = "PAID_FOR")]
        PAIDFOR,
        [EnumMember(Value = "SWEAT")]
        SWEAT
    }

    /// <summary>Error response returned when request validation fails.</summary>
    public class ValidationErrorEntity
    {
        /// <summary>Numeric error code</summary>
        [JsonProperty("errorCode")]
        public int ErrorCode { get; set; }
        /// <summary>Human-readable description of the validation error.</summary>
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
        /// <summary>List of field-level validation errors.</summary>
        [JsonProperty("errors")]
        public List<FieldValidationError>? Errors { get; set; }
    }

}