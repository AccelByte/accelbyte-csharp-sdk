// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace AccelByte.SDK.Services.Social.Models
{
    /// <summary>Request body for resetting a stat item to its configured default value.</summary>
    public class ADTOObjectForResettingUserStatItems
    {
        /// <summary>Metadata to include with the stat item reset event.</summary>
        [JsonProperty("additionalData")]
        public Dictionary<string, object>? AdditionalData { get; set; }
        /// <summary>The stat code identifying the stat item to reset.</summary>
        [JsonProperty("statCode")]
        public string StatCode { get; set; }
    }

    /// <summary>Stat item value for a user, including the profile ID, stat code, and current value.</summary>
    public class ADTOObjectForUserStatItemValue
    {
        /// <summary>Unique identifier for the user profile.</summary>
        [JsonProperty("profileId")]
        public string? ProfileId { get; set; }
        /// <summary>The stat code identifying the stat item.</summary>
        [JsonProperty("statCode")]
        public string? StatCode { get; set; }
        /// <summary>The current numeric value of the stat item.</summary>
        [JsonProperty("value")]
        public double? Value { get; set; }
    }

    /// <summary>Request body for adding stats to a stat cycle in bulk.</summary>
    public class BulkCycleStatsAdd
    {
        /// <summary>List of stat codes to add to the cycle.</summary>
        [JsonProperty("statCodes")]
        public List<string> StatCodes { get; set; }
    }

    /// <summary>Result of a single stat cycle operation within a bulk request.</summary>
    public class BulkStatCycleOperationResult
    {
        /// <summary>Unique identifier for the stat cycle.</summary>
        [JsonProperty("cycleId")]
        public string? CycleId { get; set; }
        /// <summary>Error or diagnostic details when the operation fails.</summary>
        [JsonProperty("details")]
        public Dictionary<string, object>? Details { get; set; }
        /// <summary>The stat code associated with this operation.</summary>
        [JsonProperty("statCode")]
        public string? StatCode { get; set; }
        /// <summary>Whether the operation completed successfully.</summary>
        [JsonProperty("success")]
        public bool? Success { get; set; }
    }

    /// <summary>Request body for retrieving stat cycles in bulk.</summary>
    public class BulkStatCycleRequest
    {
        /// <summary>List of unique stat cycle IDs to retrieve.</summary>
        [JsonProperty("cycleIds")]
        public List<string> CycleIds { get; set; }
    }

    /// <summary>Response containing the list of stat cycles returned by a bulk retrieval.</summary>
    public class BulkStatCycleResult
    {
        /// <summary>List of stat cycle details returned by the bulk operation.</summary>
        [JsonProperty("data")]
        public List<StatCycleInfo> Data { get; set; }
    }

    /// <summary>Request body for creating a stat item.</summary>
    public class BulkStatItemCreate
    {
        /// <summary>The stat code for the stat item to create.</summary>
        [JsonProperty("statCode")]
        public string StatCode { get; set; }
    }

    /// <summary>Request body for incrementing a stat item value.</summary>
    public class BulkStatItemInc
    {
        /// <summary>The amount to increment the stat item value by.</summary>
        [JsonProperty("inc")]
        public double? Inc { get; set; }
        /// <summary>The stat code identifying the stat item to increment.</summary>
        [JsonProperty("statCode")]
        public string StatCode { get; set; }
    }

    /// <summary>Request body for resetting a stat item to its default value.</summary>
    public class BulkStatItemReset
    {
        /// <summary>The stat code identifying the stat item to reset.</summary>
        [JsonProperty("statCode")]
        public string StatCode { get; set; }
    }

    /// <summary>Request body for updating a stat item value using a specified update strategy.</summary>
    public class BulkStatItemUpdate
    {
        /// <summary>Metadata to include with the stat item update event.</summary>
        [JsonProperty("additionalData")]
        public Dictionary<string, object>? AdditionalData { get; set; }
        /// <summary>Unique identifier for this update request, used for idempotency.</summary>
        [JsonProperty("requestId")]
        public string? RequestId { get; set; }
        /// <summary>The stat code identifying the stat item to update.</summary>
        [JsonProperty("statCode")]
        public string StatCode { get; set; }
        /// <summary>The update strategy to apply. Valid values: `INCREMENT`, `MAX`, `MIN`, `OVERRIDE`.</summary>
        [JsonProperty("updateStrategy")]
        public BulkStatItemUpdateUpdateStrategy UpdateStrategy { get; set; }
        /// <summary>The value to apply using the specified update strategy.</summary>
        [JsonProperty("value")]
        public double Value { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum BulkStatItemUpdateUpdateStrategy
    {
        [EnumMember(Value = "INCREMENT")]
        INCREMENT,
        [EnumMember(Value = "MAX")]
        MAX,
        [EnumMember(Value = "MIN")]
        MIN,
        [EnumMember(Value = "OVERRIDE")]
        OVERRIDE
    }

    /// <summary>Result of a single stat item operation within a bulk request.</summary>
    public class BulkStatOperationResult
    {
        /// <summary>Error or diagnostic details when the operation fails.</summary>
        [JsonProperty("details")]
        public Dictionary<string, object>? Details { get; set; }
        /// <summary>The request ID from the original update request.</summary>
        [JsonProperty("requestId")]
        public string? RequestId { get; set; }
        /// <summary>The stat code associated with this operation.</summary>
        [JsonProperty("statCode")]
        public string? StatCode { get; set; }
        /// <summary>Whether the operation completed successfully.</summary>
        [JsonProperty("success")]
        public bool? Success { get; set; }
        /// <summary>AccelByte user ID associated with this operation.</summary>
        [JsonProperty("userId")]
        public string? UserId { get; set; }
    }

    /// <summary>Request body for retrieving stat items for a user by stat code.</summary>
    public class BulkUserStatItemByStatCodes
    {
        /// <summary>List of stat codes to retrieve stat items for.</summary>
        [JsonProperty("statCodes")]
        public List<string>? StatCodes { get; set; }
    }

    /// <summary>Request body for incrementing a stat item value for a specific user.</summary>
    public class BulkUserStatItemInc
    {
        /// <summary>Amount to increment the stat item value by.</summary>
        [JsonProperty("inc")]
        public double? Inc { get; set; }
        /// <summary>The stat code associated with this operation.</summary>
        [JsonProperty("statCode")]
        public string StatCode { get; set; }
        /// <summary>AccelByte user ID associated with this operation.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Request body for resetting a stat item value for a specific user.</summary>
    public class BulkUserStatItemReset
    {
        /// <summary>The stat code associated with this operation.</summary>
        [JsonProperty("statCode")]
        public string StatCode { get; set; }
        /// <summary>AccelByte user ID associated with this operation.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Request body for updating a stat item value for a specific user.</summary>
    public class BulkUserStatItemUpdate
    {
        /// <summary>Metadata to include with the update event.</summary>
        [JsonProperty("additionalData")]
        public Dictionary<string, object>? AdditionalData { get; set; }
        /// <summary>Secondary key to distinguish stat items sharing the same stat code, for example a character identifier.</summary>
        [JsonProperty("additionalKey")]
        public string? AdditionalKey { get; set; }
        /// <summary>Client-supplied idempotency key for this update request.</summary>
        [JsonProperty("requestId")]
        public string? RequestId { get; set; }
        /// <summary>The stat code associated with this operation.</summary>
        [JsonProperty("statCode")]
        public string StatCode { get; set; }
        /// <summary>The update strategy to apply. Valid values: `INCREMENT`, `MAX`, `MIN`, `OVERRIDE`.</summary>
        [JsonProperty("updateStrategy")]
        public BulkUserStatItemUpdateUpdateStrategy UpdateStrategy { get; set; }
        /// <summary>AccelByte user ID associated with this operation.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
        /// <summary>The new value to apply according to the chosen update strategy.</summary>
        [JsonProperty("value")]
        public double Value { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum BulkUserStatItemUpdateUpdateStrategy
    {
        [EnumMember(Value = "INCREMENT")]
        INCREMENT,
        [EnumMember(Value = "MAX")]
        MAX,
        [EnumMember(Value = "MIN")]
        MIN,
        [EnumMember(Value = "OVERRIDE")]
        OVERRIDE
    }

    /// <summary>Stat value override bounds for a specific stat cycle.</summary>
    public class CycleOverride
    {
        /// <summary>Unique identifier of the stat cycle these bounds apply to.</summary>
        [JsonProperty("cycleId")]
        public string? CycleId { get; set; }
        /// <summary>Upper bound for the stat value in this cycle.</summary>
        [JsonProperty("maximum")]
        public double? Maximum { get; set; }
        /// <summary>Lower bound for the stat value in this cycle.</summary>
        [JsonProperty("minimum")]
        public double? Minimum { get; set; }
    }

    /// <summary>Request body for overriding stat value bounds on a specific stat cycle.</summary>
    public class CycleOverrideRequest
    {
        /// <summary>Unique identifier of the stat cycle to apply the override to.</summary>
        [JsonProperty("cycleId")]
        public string CycleId { get; set; }
        /// <summary>Upper bound for the stat value in this cycle.</summary>
        [JsonProperty("maximum")]
        public double? Maximum { get; set; }
        /// <summary>Lower bound for the stat value in this cycle.</summary>
        [JsonProperty("minimum")]
        public double? Minimum { get; set; }
    }

    /// <summary>Standard error returned when a request fails.</summary>
    public class ErrorEntity
    {
        /// <summary>Internal server error stack trace in configured environment</summary>
        [JsonProperty("devStackTrace")]
        public string? DevStackTrace { get; set; }
        /// <summary>Numeric error code</summary>
        [JsonProperty("errorCode")]
        public int ErrorCode { get; set; }
        /// <summary>Human-readable description of what went wrong.</summary>
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
        /// <summary>Key-value pairs used to populate placeholders in the error message template.</summary>
        [JsonProperty("messageVariables")]
        public Dictionary<string, string>? MessageVariables { get; set; }
        [JsonProperty("requiredPermission")]
        public Permission? RequiredPermission { get; set; }
    }

    /// <summary>Validation error details for a single request field.</summary>
    public class FieldValidationError
    {
        /// <summary>Numeric code for the validation failure category.</summary>
        [JsonProperty("errorCode")]
        public string? ErrorCode { get; set; }
        /// <summary>Name of the request field that failed validation.</summary>
        [JsonProperty("errorField")]
        public string? ErrorField { get; set; }
        /// <summary>Human-readable description of the validation failure.</summary>
        [JsonProperty("errorMessage")]
        public string? ErrorMessage { get; set; }
        /// <summary>The value that failed validation.</summary>
        [JsonProperty("errorValue")]
        public string? ErrorValue { get; set; }
        /// <summary>Key-value pairs used to populate placeholders in the error message template.</summary>
        [JsonProperty("messageVariables")]
        public Dictionary<string, string>? MessageVariables { get; set; }
    }

    /// <summary>Aggregated stat item value across all users in a namespace.</summary>
    public class GlobalStatItemInfo
    {
        /// <summary>Timestamp when the system created the global stat item. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>How individual user values combine into the global total.</summary>
        [JsonProperty("globalAggregationMethod")]
        public GlobalStatItemInfoGlobalAggregationMethod? GlobalAggregationMethod { get; set; }
        /// <summary>Namespace the global stat item belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>The stat code this global item aggregates.</summary>
        [JsonProperty("statCode")]
        public string StatCode { get; set; }
        /// <summary>Human-readable name of the stat.</summary>
        [JsonProperty("statName")]
        public string StatName { get; set; }
        /// <summary>Tags associated with this stat for filtering or categorization.</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>Timestamp when the global stat item was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>The aggregated stat value across all users.</summary>
        [JsonProperty("value")]
        public double Value { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum GlobalStatItemInfoGlobalAggregationMethod
    {
        [EnumMember(Value = "LAST")]
        LAST,
        [EnumMember(Value = "MAX")]
        MAX,
        [EnumMember(Value = "MIN")]
        MIN,
        [EnumMember(Value = "TOTAL")]
        TOTAL
    }

    /// <summary>Paginated list of global stat items.</summary>
    public class GlobalStatItemPagingSlicedResult
    {
        /// <summary>List of global stat items on this page.</summary>
        [JsonProperty("data")]
        public List<GlobalStatItemInfo> Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
    }

    /// <summary>Cursor-based pagination links for navigating result sets.</summary>
    public class Paging
    {
        /// <summary>Cursor for the next page of results.</summary>
        [JsonProperty("next")]
        public string? Next { get; set; }
        /// <summary>Cursor for the previous page of results.</summary>
        [JsonProperty("previous")]
        public string? Previous { get; set; }
    }

    /// <summary>IAM permission granting access to a resource with a specific action bitmask.</summary>
    public class Permission
    {
        /// <summary>Bitmask encoding the allowed actions (1=Create, 2=Read, 4=Update, 8=Delete).</summary>
        [JsonProperty("action")]
        public int? Action { get; set; }
        /// <summary>Resource string identifying the protected resource.</summary>
        [JsonProperty("resource")]
        public string? Resource { get; set; }
    }

    /// <summary>Request body for creating a new stat definition.</summary>
    public class StatCreate
    {
        /// <summary>Whether reaching a stat cycle's min/max cap blocks further updates. When true, all updates halt if any cycle hits its cap. Defaults to false.</summary>
        [JsonProperty("capCycleOverride")]
        public bool? CapCycleOverride { get; set; }
        /// <summary>List of stat cycle IDs this stat participates in.</summary>
        [JsonProperty("cycleIds")]
        public List<string>? CycleIds { get; set; }
        /// <summary>Per-cycle overrides for the stat's value bounds.</summary>
        [JsonProperty("cycleOverrides")]
        public List<CycleOverrideRequest>? CycleOverrides { get; set; }
        /// <summary>Initial value assigned to a user's stat item when first created.</summary>
        [JsonProperty("defaultValue")]
        public double DefaultValue { get; set; }
        /// <summary>Human-readable description of the stat.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>The aggregation method for global stat, default TOTAL</summary>
        [JsonProperty("globalAggregationMethod")]
        public StatCreateGlobalAggregationMethod? GlobalAggregationMethod { get; set; }
        /// <summary>Whether to discard the extra data when the server rejects a stat update due to the value being out of bounds.</summary>
        [JsonProperty("ignoreAdditionalDataOnValueRejected")]
        public bool? IgnoreAdditionalDataOnValueRejected { get; set; }
        /// <summary>Whether the stat value can only increase, never decrease.</summary>
        [JsonProperty("incrementOnly")]
        public bool? IncrementOnly { get; set; }
        /// <summary>Whether this stat is visible to other users.</summary>
        [JsonProperty("isPublic")]
        public bool? IsPublic { get; set; }
        /// <summary>Default value is 1.7976931348623157e+308</summary>
        [JsonProperty("maximum")]
        public double? Maximum { get; set; }
        /// <summary>Default value is 0.0</summary>
        [JsonProperty("minimum")]
        public double? Minimum { get; set; }
        /// <summary>Human-readable display name of the stat.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Whether to maintain an aggregated global stat item across all users.</summary>
        [JsonProperty("setAsGlobal")]
        public bool? SetAsGlobal { get; set; }
        /// <summary>Who can update this stat. Valid values: `CLIENT`, `SERVER`.</summary>
        [JsonProperty("setBy")]
        public StatCreateSetBy SetBy { get; set; }
        /// <summary>Unique code identifying this stat definition.</summary>
        [JsonProperty("statCode")]
        public string StatCode { get; set; }
        /// <summary>Tags associated with this stat for filtering or categorization.</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>The visibility for a stat, the default SHOWALL</summary>
        [JsonProperty("visibility")]
        public StatCreateVisibility? Visibility { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum StatCreateGlobalAggregationMethod
    {
        [EnumMember(Value = "LAST")]
        LAST,
        [EnumMember(Value = "MAX")]
        MAX,
        [EnumMember(Value = "MIN")]
        MIN,
        [EnumMember(Value = "TOTAL")]
        TOTAL
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum StatCreateSetBy
    {
        [EnumMember(Value = "CLIENT")]
        CLIENT,
        [EnumMember(Value = "SERVER")]
        SERVER
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum StatCreateVisibility
    {
        [EnumMember(Value = "SERVERONLY")]
        SERVERONLY,
        [EnumMember(Value = "SHOWALL")]
        SHOWALL
    }

    /// <summary>Request body for creating a new stat cycle with reset schedule configuration.</summary>
    public class StatCycleCreate
    {
        /// <summary>Frequency at which the cycle resets. Valid values: `DAILY`, `WEEKLY`, `MONTHLY`, `ANNUALLY`, `SEASONAL`.</summary>
        [JsonProperty("cycleType")]
        public StatCycleCreateCycleType CycleType { get; set; }
        /// <summary>Human-readable description of the stat cycle.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>End date time</summary>
        [JsonProperty("end")]
        public string? End { get; set; }
        /// <summary>Cycle id</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }
        /// <summary>Display name of the stat cycle.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Day of the month on which the cycle resets (1–31). Applicable for monthly and annual cycles.</summary>
        [JsonProperty("resetDate")]
        public int? ResetDate { get; set; }
        /// <summary>Reset day of week</summary>
        [JsonProperty("resetDay")]
        public int? ResetDay { get; set; }
        /// <summary>Month of the year on which the cycle resets (1–12). Applicable for annual cycles.</summary>
        [JsonProperty("resetMonth")]
        public int? ResetMonth { get; set; }
        /// <summary>Time of day at which the cycle resets. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("resetTime")]
        public string ResetTime { get; set; }
        /// <summary>Duration of the season in days. Applicable for seasonal cycles.</summary>
        [JsonProperty("seasonPeriod")]
        public int? SeasonPeriod { get; set; }
        /// <summary>Start date time</summary>
        [JsonProperty("start")]
        public string Start { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum StatCycleCreateCycleType
    {
        [EnumMember(Value = "ANNUALLY")]
        ANNUALLY,
        [EnumMember(Value = "DAILY")]
        DAILY,
        [EnumMember(Value = "MONTHLY")]
        MONTHLY,
        [EnumMember(Value = "SEASONAL")]
        SEASONAL,
        [EnumMember(Value = "WEEKLY")]
        WEEKLY
    }

    /// <summary>Stat cycle definition including schedule configuration and current status.</summary>
    public class StatCycleInfo
    {
        /// <summary>Timestamp when the system created the stat cycle. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Monotonically increasing version number incremented on each reset.</summary>
        [JsonProperty("currentVersion")]
        public int CurrentVersion { get; set; }
        /// <summary>Frequency at which the cycle resets. Valid values: `DAILY`, `WEEKLY`, `MONTHLY`, `ANNUALLY`, `SEASONAL`.</summary>
        [JsonProperty("cycleType")]
        public StatCycleInfoCycleType CycleType { get; set; }
        /// <summary>Human-readable description of the stat cycle.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Timestamp when the cycle ends. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("end")]
        public string? End { get; set; }
        /// <summary>Unique identifier for the stat cycle.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Display name of the stat cycle.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Namespace the stat cycle belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Timestamp of the next scheduled reset. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("nextReset")]
        public string? NextReset { get; set; }
        /// <summary>Day of the month on which the cycle resets (1–31). Applicable for monthly and annual cycles.</summary>
        [JsonProperty("resetDate")]
        public int? ResetDate { get; set; }
        /// <summary>Day of the week on which the cycle resets (0=Sunday, 6=Saturday). Applicable for weekly cycles.</summary>
        [JsonProperty("resetDay")]
        public int? ResetDay { get; set; }
        /// <summary>Month of the year on which the cycle resets (1–12). Applicable for annual cycles.</summary>
        [JsonProperty("resetMonth")]
        public int? ResetMonth { get; set; }
        /// <summary>Time of day at which the cycle resets. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("resetTime")]
        public string ResetTime { get; set; }
        /// <summary>Duration of the season in days. Applicable for seasonal cycles.</summary>
        [JsonProperty("seasonPeriod")]
        public int? SeasonPeriod { get; set; }
        /// <summary>Timestamp when the cycle starts. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("start")]
        public string Start { get; set; }
        /// <summary>Current lifecycle state of the cycle. Valid values: `INIT`, `ACTIVE`, `STOPPED`.</summary>
        [JsonProperty("status")]
        public StatCycleInfoStatus Status { get; set; }
        /// <summary>Timestamp when the stat cycle was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum StatCycleInfoCycleType
    {
        [EnumMember(Value = "ANNUALLY")]
        ANNUALLY,
        [EnumMember(Value = "DAILY")]
        DAILY,
        [EnumMember(Value = "MONTHLY")]
        MONTHLY,
        [EnumMember(Value = "SEASONAL")]
        SEASONAL,
        [EnumMember(Value = "WEEKLY")]
        WEEKLY
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum StatCycleInfoStatus
    {
        [EnumMember(Value = "ACTIVE")]
        ACTIVE,
        [EnumMember(Value = "INIT")]
        INIT,
        [EnumMember(Value = "STOPPED")]
        STOPPED
    }

    /// <summary>Paginated list of stat cycles.</summary>
    public class StatCyclePagingSlicedResult
    {
        /// <summary>List of stat cycles on this page.</summary>
        [JsonProperty("data")]
        public List<StatCycleInfo> Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
    }

    /// <summary>Request body for updating an existing stat cycle's schedule configuration.</summary>
    public class StatCycleUpdate
    {
        /// <summary>Frequency at which the cycle resets. Valid values: `DAILY`, `WEEKLY`, `MONTHLY`, `ANNUALLY`, `SEASONAL`.</summary>
        [JsonProperty("cycleType")]
        public StatCycleUpdateCycleType CycleType { get; set; }
        /// <summary>Human-readable description of the stat cycle.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>End date time</summary>
        [JsonProperty("end")]
        public string? End { get; set; }
        /// <summary>Display name of the stat cycle.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Day of the month on which the cycle resets (1–31). Applicable for monthly and annual cycles.</summary>
        [JsonProperty("resetDate")]
        public int? ResetDate { get; set; }
        /// <summary>Reset day of week</summary>
        [JsonProperty("resetDay")]
        public int? ResetDay { get; set; }
        /// <summary>Month of the year on which the cycle resets (1–12). Applicable for annual cycles.</summary>
        [JsonProperty("resetMonth")]
        public int? ResetMonth { get; set; }
        /// <summary>Time of day at which the cycle resets. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("resetTime")]
        public string ResetTime { get; set; }
        /// <summary>Duration of the season in days. Applicable for seasonal cycles.</summary>
        [JsonProperty("seasonPeriod")]
        public int? SeasonPeriod { get; set; }
        /// <summary>Start date time</summary>
        [JsonProperty("start")]
        public string Start { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum StatCycleUpdateCycleType
    {
        [EnumMember(Value = "ANNUALLY")]
        ANNUALLY,
        [EnumMember(Value = "DAILY")]
        DAILY,
        [EnumMember(Value = "MONTHLY")]
        MONTHLY,
        [EnumMember(Value = "SEASONAL")]
        SEASONAL,
        [EnumMember(Value = "WEEKLY")]
        WEEKLY
    }

    /// <summary>Result of a stat configuration import, categorized by outcome.</summary>
    public class StatImportInfo
    {
        /// <summary>Stat configurations that failed to import.</summary>
        [JsonProperty("failedConfigs")]
        public List<string> FailedConfigs { get; set; }
        /// <summary>Stat configurations the import skipped because they already exist.</summary>
        [JsonProperty("ignoredConfigs")]
        public List<string> IgnoredConfigs { get; set; }
        /// <summary>Stat configurations created as new entries during the import.</summary>
        [JsonProperty("newConfigs")]
        public List<string> NewConfigs { get; set; }
        /// <summary>Stat configurations that replaced existing entries.</summary>
        [JsonProperty("replacedConfigs")]
        public List<string> ReplacedConfigs { get; set; }
    }

    /// <summary>Stat definition including value bounds, visibility, update rules, and cycle associations.</summary>
    public class StatInfo
    {
        /// <summary>Whether reaching a stat cycle's min/max cap blocks further updates. When true, all updates halt if any cycle hits its cap.</summary>
        [JsonProperty("capCycleOverride")]
        public bool? CapCycleOverride { get; set; }
        /// <summary>Timestamp when the system created the stat. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>List of stat cycle IDs this stat participates in.</summary>
        [JsonProperty("cycleIds")]
        public List<string>? CycleIds { get; set; }
        /// <summary>Per-cycle overrides for the stat's value bounds.</summary>
        [JsonProperty("cycleOverrides")]
        public List<CycleOverride>? CycleOverrides { get; set; }
        /// <summary>Initial value assigned to a user's stat item when first created.</summary>
        [JsonProperty("defaultValue")]
        public double DefaultValue { get; set; }
        /// <summary>Human-readable description of the stat.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>How individual user values combine into the global total. Valid values: `LAST`, `MAX`, `MIN`, `TOTAL`.</summary>
        [JsonProperty("globalAggregationMethod")]
        public StatInfoGlobalAggregationMethod? GlobalAggregationMethod { get; set; }
        /// <summary>Whether to discard the extra data when the server rejects a stat update due to the value being out of bounds.</summary>
        [JsonProperty("ignoreAdditionalDataOnValueRejected")]
        public bool IgnoreAdditionalDataOnValueRejected { get; set; }
        /// <summary>Whether the stat value can only increase, never decrease.</summary>
        [JsonProperty("incrementOnly")]
        public bool IncrementOnly { get; set; }
        /// <summary>Whether this stat is visible to other users.</summary>
        [JsonProperty("isPublic")]
        public bool IsPublic { get; set; }
        /// <summary>Upper bound for the stat value.</summary>
        [JsonProperty("maximum")]
        public double? Maximum { get; set; }
        /// <summary>Lower bound for the stat value.</summary>
        [JsonProperty("minimum")]
        public double? Minimum { get; set; }
        /// <summary>Human-readable display name of the stat.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Namespace the stat belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Whether to maintain an aggregated global stat item across all users.</summary>
        [JsonProperty("setAsGlobal")]
        public bool SetAsGlobal { get; set; }
        /// <summary>Who can update this stat. Valid values: `CLIENT`, `SERVER`.</summary>
        [JsonProperty("setBy")]
        public StatInfoSetBy SetBy { get; set; }
        /// <summary>Unique code identifying this stat definition.</summary>
        [JsonProperty("statCode")]
        public string StatCode { get; set; }
        /// <summary>Current lifecycle state of the stat. Valid values: `INIT`, `TIED`.</summary>
        [JsonProperty("status")]
        public StatInfoStatus Status { get; set; }
        /// <summary>Tags associated with this stat for filtering or categorization.</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>Timestamp when the stat was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>Controls who can see this stat. Valid values: `SHOWALL`, `SERVERONLY`.</summary>
        [JsonProperty("visibility")]
        public StatInfoVisibility? Visibility { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum StatInfoGlobalAggregationMethod
    {
        [EnumMember(Value = "LAST")]
        LAST,
        [EnumMember(Value = "MAX")]
        MAX,
        [EnumMember(Value = "MIN")]
        MIN,
        [EnumMember(Value = "TOTAL")]
        TOTAL
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum StatInfoSetBy
    {
        [EnumMember(Value = "CLIENT")]
        CLIENT,
        [EnumMember(Value = "SERVER")]
        SERVER
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum StatInfoStatus
    {
        [EnumMember(Value = "INIT")]
        INIT,
        [EnumMember(Value = "TIED")]
        TIED
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum StatInfoVisibility
    {
        [EnumMember(Value = "SERVERONLY")]
        SERVERONLY,
        [EnumMember(Value = "SHOWALL")]
        SHOWALL
    }

    /// <summary>Request body for incrementing a single stat item value.</summary>
    public class StatItemInc
    {
        /// <summary>Amount to increment the stat item value by.</summary>
        [JsonProperty("inc")]
        public double? Inc { get; set; }
    }

    /// <summary>Result of a stat item increment operation.</summary>
    public class StatItemIncResult
    {
        /// <summary>The stat item's value after applying the increment.</summary>
        [JsonProperty("currentValue")]
        public double CurrentValue { get; set; }
    }

    /// <summary>Request body for updating a stat item value using a specified strategy.</summary>
    public class StatItemUpdate
    {
        /// <summary>Metadata to include with the update event.</summary>
        [JsonProperty("additionalData")]
        public Dictionary<string, object>? AdditionalData { get; set; }
        /// <summary>The update strategy to apply. Valid values: `INCREMENT`, `MAX`, `MIN`, `OVERRIDE`.</summary>
        [JsonProperty("updateStrategy")]
        public StatItemUpdateUpdateStrategy UpdateStrategy { get; set; }
        /// <summary>The new value to apply according to the chosen update strategy.</summary>
        [JsonProperty("value")]
        public double Value { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum StatItemUpdateUpdateStrategy
    {
        [EnumMember(Value = "INCREMENT")]
        INCREMENT,
        [EnumMember(Value = "MAX")]
        MAX,
        [EnumMember(Value = "MIN")]
        MIN,
        [EnumMember(Value = "OVERRIDE")]
        OVERRIDE
    }

    /// <summary>Current snapshot of a user's stat item value.</summary>
    public class StatItemValue
    {
        /// <summary>Timestamp when the system created the stat item. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        /// <summary>Timestamp when the stat item was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
        /// <summary>AccelByte user ID who owns this stat item.</summary>
        [JsonProperty("userId")]
        public string? UserId { get; set; }
        /// <summary>The user's current stat item value.</summary>
        [JsonProperty("value")]
        public double? Value { get; set; }
    }

    /// <summary>Paginated list of stat item values.</summary>
    public class StatItemValuePagingSlicedResult
    {
        /// <summary>List of stat item values on this page.</summary>
        [JsonProperty("data")]
        public List<StatItemValue> Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
    }

    /// <summary>Paginated list of stat definitions.</summary>
    public class StatPagingSlicedResult
    {
        /// <summary>List of stat definitions on this page.</summary>
        [JsonProperty("data")]
        public List<StatInfo> Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
    }

    /// <summary>Request body for resetting a stat item, with optional metadata to include in the reset event.</summary>
    public class StatResetInfo
    {
        /// <summary>Metadata to include with the reset event.</summary>
        [JsonProperty("additionalData")]
        public Dictionary<string, object>? AdditionalData { get; set; }
    }

    /// <summary>Request body for updating an existing stat definition.</summary>
    public class StatUpdate
    {
        /// <summary>Whether reaching a stat cycle's min/max cap blocks further updates. When true, all updates halt if any cycle hits its cap.</summary>
        [JsonProperty("capCycleOverride")]
        public bool? CapCycleOverride { get; set; }
        /// <summary>List of stat cycle IDs this stat participates in.</summary>
        [JsonProperty("cycleIds")]
        public List<string>? CycleIds { get; set; }
        /// <summary>Per-cycle overrides for the stat's value bounds.</summary>
        [JsonProperty("cycleOverrides")]
        public List<CycleOverrideRequest>? CycleOverrides { get; set; }
        /// <summary>Initial value assigned to a user's stat item when first created.</summary>
        [JsonProperty("defaultValue")]
        public double? DefaultValue { get; set; }
        /// <summary>Human-readable description of the stat.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>How individual user values combine into the global total. Valid values: `LAST`, `MAX`, `MIN`, `TOTAL`.</summary>
        [JsonProperty("globalAggregationMethod")]
        public StatUpdateGlobalAggregationMethod? GlobalAggregationMethod { get; set; }
        /// <summary>Whether to discard the extra data when the server rejects a stat update due to the value being out of bounds.</summary>
        [JsonProperty("ignoreAdditionalDataOnValueRejected")]
        public bool? IgnoreAdditionalDataOnValueRejected { get; set; }
        /// <summary>Whether the stat value can only increase, never decrease.</summary>
        [JsonProperty("incrementOnly")]
        public bool? IncrementOnly { get; set; }
        /// <summary>Whether this stat is visible to other users.</summary>
        [JsonProperty("isPublic")]
        public bool? IsPublic { get; set; }
        /// <summary>Upper bound for the stat value.</summary>
        [JsonProperty("maximum")]
        public double? Maximum { get; set; }
        /// <summary>Lower bound for the stat value.</summary>
        [JsonProperty("minimum")]
        public double? Minimum { get; set; }
        /// <summary>Human-readable display name of the stat.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }
        /// <summary>Whether to maintain an aggregated global stat item across all users.</summary>
        [JsonProperty("setAsGlobal")]
        public bool? SetAsGlobal { get; set; }
        /// <summary>Who can update this stat. Valid values: `CLIENT`, `SERVER`.</summary>
        [JsonProperty("setBy")]
        public StatUpdateSetBy? SetBy { get; set; }
        /// <summary>Tags associated with this stat for filtering or categorization.</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>Controls who can see this stat. Valid values: `SHOWALL`, `SERVERONLY`.</summary>
        [JsonProperty("visibility")]
        public StatUpdateVisibility? Visibility { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum StatUpdateGlobalAggregationMethod
    {
        [EnumMember(Value = "LAST")]
        LAST,
        [EnumMember(Value = "MAX")]
        MAX,
        [EnumMember(Value = "MIN")]
        MIN,
        [EnumMember(Value = "TOTAL")]
        TOTAL
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum StatUpdateSetBy
    {
        [EnumMember(Value = "CLIENT")]
        CLIENT,
        [EnumMember(Value = "SERVER")]
        SERVER
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum StatUpdateVisibility
    {
        [EnumMember(Value = "SERVERONLY")]
        SERVERONLY,
        [EnumMember(Value = "SHOWALL")]
        SHOWALL
    }

    /// <summary>A user's stat item value within a specific stat cycle, including cycle metadata.</summary>
    public class UserStatCycleItemInfo
    {
        /// <summary>Custom metadata attached to this stat item.</summary>
        [JsonProperty("additionalData")]
        public Dictionary<string, object>? AdditionalData { get; set; }
        /// <summary>Timestamp when the system created the stat cycle item. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Unique identifier of the stat cycle this item belongs to.</summary>
        [JsonProperty("cycleId")]
        public string CycleId { get; set; }
        /// <summary>Display name of the stat cycle.</summary>
        [JsonProperty("cycleName")]
        public string CycleName { get; set; }
        /// <summary>Stat cycle version in effect at item creation.</summary>
        [JsonProperty("cycleVersion")]
        public int CycleVersion { get; set; }
        /// <summary>Namespace the stat cycle item belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>The stat code this cycle item tracks.</summary>
        [JsonProperty("statCode")]
        public string StatCode { get; set; }
        /// <summary>Human-readable name of the stat.</summary>
        [JsonProperty("statName")]
        public string StatName { get; set; }
        /// <summary>Tags associated with this stat for filtering or categorization.</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>Timestamp when the stat cycle item was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>AccelByte user ID who owns this stat cycle item.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
        /// <summary>The user's accumulated stat value for this cycle.</summary>
        [JsonProperty("value")]
        public double Value { get; set; }
    }

    /// <summary>Paginated list of user stat cycle items.</summary>
    public class UserStatCycleItemPagingSlicedResult
    {
        /// <summary>List of user stat cycle items on this page.</summary>
        [JsonProperty("data")]
        public List<UserStatCycleItemInfo> Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
    }

    /// <summary>A user's stat item, including the current value and associated metadata.</summary>
    public class UserStatItemInfo
    {
        /// <summary>Custom metadata attached to this stat item.</summary>
        [JsonProperty("additionalData")]
        public Dictionary<string, object>? AdditionalData { get; set; }
        /// <summary>Timestamp when the system created the stat item. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Namespace the stat item belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>The stat code this item tracks.</summary>
        [JsonProperty("statCode")]
        public string StatCode { get; set; }
        /// <summary>Human-readable name of the stat.</summary>
        [JsonProperty("statName")]
        public string StatName { get; set; }
        /// <summary>Tags associated with this stat for filtering or categorization.</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>Timestamp when the stat item was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>AccelByte user ID who owns this stat item.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
        /// <summary>The user's current stat item value.</summary>
        [JsonProperty("value")]
        public double Value { get; set; }
    }

    /// <summary>Paginated list of user stat items.</summary>
    public class UserStatItemPagingSlicedResult
    {
        /// <summary>List of user stat items on this page.</summary>
        [JsonProperty("data")]
        public List<UserStatItemInfo> Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
    }

    /// <summary>Error returned when request validation fails, listing all field-level errors.</summary>
    public class ValidationErrorEntity
    {
        /// <summary>Numeric error code</summary>
        [JsonProperty("errorCode")]
        public int ErrorCode { get; set; }
        /// <summary>Human-readable summary of what validation failed.</summary>
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
        /// <summary>List of individual field validation errors.</summary>
        [JsonProperty("errors")]
        public List<FieldValidationError>? Errors { get; set; }
    }

}