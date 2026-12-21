// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace AccelByte.SDK.Services.Reporting.Models
{
    /// <summary>Request to register a custom auto-moderation action.</summary>
    public class RestapiActionApiRequest
    {
        /// <summary>Auto mod action ID</summary>
        [JsonProperty("actionId")]
        public string ActionId { get; set; }
        /// <summary>Auto mod action display name</summary>
        [JsonProperty("actionName")]
        public string ActionName { get; set; }
        /// <summary>Kafka publish event name</summary>
        [JsonProperty("eventName")]
        public string EventName { get; set; }
    }

    /// <summary>Custom auto-moderation action registered with the service.</summary>
    public class RestapiActionApiResponse
    {
        /// <summary>Unique identifier for the action.</summary>
        [JsonProperty("actionId")]
        public string ActionId { get; set; }
        /// <summary>Display name of the auto-moderation action.</summary>
        [JsonProperty("actionName")]
        public string ActionName { get; set; }
        /// <summary>Event name published when the action triggers.</summary>
        [JsonProperty("eventName")]
        public string EventName { get; set; }
    }

    /// <summary>List of custom auto-moderation actions.</summary>
    public class RestapiActionListApiResponse
    {
        /// <summary>List of action records.</summary>
        [JsonProperty("data")]
        public List<RestapiActionApiResponse> Data { get; set; }
    }

    /// <summary>All reasons for a namespace, returned without pagination.</summary>
    public class RestapiAdminAllReasonsResponse
    {
        /// <summary>List of reasons.</summary>
        [JsonProperty("data")]
        public List<RestapiPublicReasonResponse> Data { get; set; }
    }

    /// <summary>Paginated list of reasons.</summary>
    public class RestapiAdminReasonListResponse
    {
        /// <summary>List of reason records.</summary>
        [JsonProperty("data")]
        public List<RestapiAdminReasonResponse> Data { get; set; }
        [JsonProperty("paging")]
        public RestapiPagination Paging { get; set; }
    }

    /// <summary>Reason record with title, description, and associated groups.</summary>
    public class RestapiAdminReasonResponse
    {
        /// <summary>Creation timestamp for the reason. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Free-text description of the reason.</summary>
        [JsonProperty("description")]
        public string Description { get; set; }
        /// <summary>Reason groups this reason belongs to.</summary>
        [JsonProperty("groups")]
        public List<RestapiPublicReasonGroupResponse>? Groups { get; set; }
        /// <summary>Unique identifier for the reason.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Namespace the reason belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Title of the reason.</summary>
        [JsonProperty("title")]
        public string Title { get; set; }
        /// <summary>Timestamp when the reason was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    /// <summary>Ban account action configuration for a moderation rule.</summary>
    public class RestapiBanAccountActionRequest
    {
        /// <summary>Ban comment</summary>
        [JsonProperty("comment")]
        public string? Comment { get; set; }
        /// <summary>Ban duration in minutes, -1 means unlimited duration</summary>
        [JsonProperty("duration")]
        public int Duration { get; set; }
        /// <summary>Ban reason</summary>
        [JsonProperty("reason")]
        public string Reason { get; set; }
        /// <summary>Skip notification for banned user (e.g. email notification)</summary>
        [JsonProperty("skipNotif")]
        public bool SkipNotif { get; set; }
        /// <summary>Ban type</summary>
        [JsonProperty("type")]
        public string Type { get; set; }
    }

    /// <summary>Ban account action result returned after applying the ban.</summary>
    public class RestapiBanAccountActionResponse
    {
        /// <summary>Ban comment</summary>
        [JsonProperty("comment")]
        public string? Comment { get; set; }
        /// <summary>Ban duration in minutes, -1 means unlimited duration</summary>
        [JsonProperty("duration")]
        public int Duration { get; set; }
        /// <summary>Ban reason</summary>
        [JsonProperty("reason")]
        public string Reason { get; set; }
        /// <summary>Skip notification for banned user (e.g. email notification)</summary>
        [JsonProperty("skipNotif")]
        public bool SkipNotif { get; set; }
        /// <summary>Ban type</summary>
        [JsonProperty("type")]
        public string Type { get; set; }
    }

    /// <summary>Max report count per ticket for a report category.</summary>
    public class RestapiCategoryLimit
    {
        /// <summary>Extension sub-category this limit applies to, if any.</summary>
        [JsonProperty("extensionCategory")]
        public string? ExtensionCategory { get; set; }
        /// <summary>Must between 1 to 2147483647</summary>
        [JsonProperty("maxReportPerTicket")]
        public int MaxReportPerTicket { get; set; }
        /// <summary>Report category name this limit applies to.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
    }

    /// <summary>Reporting service configuration for a namespace.</summary>
    public class RestapiConfigResponse
    {
        /// <summary>Namespace the configuration belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        [JsonProperty("reportingLimit")]
        public RestapiReportingLimit ReportingLimit { get; set; }
        /// <summary>Timestamp when the configuration was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    /// <summary>Request to create a new reason group.</summary>
    public class RestapiCreateReasonGroupRequest
    {
        /// <summary>List of reason IDs to include in the group.</summary>
        [JsonProperty("reasonIds")]
        public List<string>? ReasonIds { get; set; }
        /// <summary>Max 256 chars</summary>
        [JsonProperty("title")]
        public string Title { get; set; }
    }

    /// <summary>Request to create a new report reason.</summary>
    public class RestapiCreateReasonRequest
    {
        /// <summary>Max 280 chars</summary>
        [JsonProperty("description")]
        public string Description { get; set; }
        /// <summary>List of reason group IDs to associate the reason with.</summary>
        [JsonProperty("groupIds")]
        public List<string> GroupIds { get; set; }
        /// <summary>Max 256 chars</summary>
        [JsonProperty("title")]
        public string Title { get; set; }
    }

    /// <summary>Standard error response.</summary>
    public class RestapiErrorResponse
    {
        /// <summary>Numeric error code identifying the specific error.</summary>
        [JsonProperty("errorCode")]
        public int ErrorCode { get; set; }
        /// <summary>Human-readable error message.</summary>
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
    }

    /// <summary>Request to register an extension category for custom reporting sub-categories.</summary>
    public class RestapiExtensionCategoryApiRequest
    {
        /// <summary>Report extension category, consist of custom services sub-category (eg. salesItem,challenge,etc)</summary>
        [JsonProperty("extensionCategory")]
        public string ExtensionCategory { get; set; }
        /// <summary>Report extension category display name)</summary>
        [JsonProperty("extensionCategoryName")]
        public string ExtensionCategoryName { get; set; }
        /// <summary>Extension category service source (e.g. service source 'marketplace' for extension category 'salesItem').</summary>
        [JsonProperty("serviceSource")]
        public string ServiceSource { get; set; }
    }

    /// <summary>Extension category record returned from the service.</summary>
    public class RestapiExtensionCategoryApiResponse
    {
        /// <summary>Extension sub-category identifier.</summary>
        [JsonProperty("extensionCategory")]
        public string ExtensionCategory { get; set; }
        /// <summary>Display name of the extension category.</summary>
        [JsonProperty("extensionCategoryName")]
        public string ExtensionCategoryName { get; set; }
        /// <summary>Service source the extension category belongs to.</summary>
        [JsonProperty("serviceSource")]
        public string ServiceSource { get; set; }
    }

    /// <summary>List of extension categories.</summary>
    public class RestapiExtensionCategoryListApiResponse
    {
        /// <summary>List of extension category records.</summary>
        [JsonProperty("data")]
        public List<RestapiExtensionCategoryApiResponse> Data { get; set; }
    }

    /// <summary>Action configurations to apply when a moderation rule reaches its threshold.</summary>
    public class RestapiModerationRuleActionsRequest
    {
        /// <summary>Enable auto resolve ticket action</summary>
        [JsonProperty("autoResolve")]
        public bool? AutoResolve { get; set; }
        /// <summary>Ban account action configuration</summary>
        [JsonProperty("banAccount")]
        public RestapiBanAccountActionRequest? BanAccount { get; set; }
        /// <summary>Enable delete chat action</summary>
        [JsonProperty("deleteChat")]
        public bool? DeleteChat { get; set; }
        /// <summary>Custom services moderation actions</summary>
        [JsonProperty("extensionActionIds")]
        public List<string>? ExtensionActionIds { get; set; }
        /// <summary>Enable hide content action</summary>
        [JsonProperty("hideContent")]
        public bool? HideContent { get; set; }
    }

    /// <summary>Action configurations returned from a moderation rule.</summary>
    public class RestapiModerationRuleActionsResponse
    {
        /// <summary>Enable auto resolve ticket action</summary>
        [JsonProperty("autoResolve")]
        public bool? AutoResolve { get; set; }
        /// <summary>Ban account action configuration</summary>
        [JsonProperty("banAccount")]
        public RestapiBanAccountActionResponse? BanAccount { get; set; }
        /// <summary>Enable delete chat action</summary>
        [JsonProperty("deleteChat")]
        public bool? DeleteChat { get; set; }
        /// <summary>Custom service mod actions</summary>
        [JsonProperty("extensionActionIds")]
        public List<string>? ExtensionActionIds { get; set; }
        /// <summary>Enable hide content action</summary>
        [JsonProperty("hideContent")]
        public bool? HideContent { get; set; }
    }

    /// <summary>Request to enable or disable a moderation rule.</summary>
    public class RestapiModerationRuleActiveRequest
    {
        /// <summary>Whether the moderation rule is active.</summary>
        [JsonProperty("active")]
        public bool Active { get; set; }
    }

    /// <summary>Request to create or update an auto-moderation rule, specifying the category, reason, threshold, and actions to take.</summary>
    public class RestapiModerationRuleRequest
    {
        /// <summary>GOING TO DEPRECATE, PLEASE DO NOT USE, for replacement use the "actions" field</summary>
        [JsonProperty("action")]
        public RestapiModerationRuleRequestAction? Action { get; set; }
        /// <summary>Action configurations for moderation rule</summary>
        [JsonProperty("actions")]
        public RestapiModerationRuleActionsRequest? Actions { get; set; }
        /// <summary>Status of this rule</summary>
        [JsonProperty("active")]
        public bool Active { get; set; }
        /// <summary>Report category, must select from predefined list.</summary>
        [JsonProperty("category")]
        public RestapiModerationRuleRequestCategory Category { get; set; }
        /// <summary>Report extension category, consisting of custom services sub-category (e.g. salesItem, challenge, etc.).</summary>
        [JsonProperty("extensionCategory")]
        public string? ExtensionCategory { get; set; }
        /// <summary>Reason of report, can select from predefined list, max 128 chars.</summary>
        [JsonProperty("reason")]
        public string Reason { get; set; }
        /// <summary>The threshold to trigger auto moderation</summary>
        [JsonProperty("threshold")]
        public int Threshold { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum RestapiModerationRuleRequestAction
    {
        [EnumMember(Value = "HideContent")]
        HideContent
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum RestapiModerationRuleRequestCategory
    {
        [EnumMember(Value = "CHAT")]
        CHAT,
        [EnumMember(Value = "EXTENSION")]
        EXTENSION,
        [EnumMember(Value = "UGC")]
        UGC,
        [EnumMember(Value = "USER")]
        USER
    }

    /// <summary>Moderation rule configuration including category, reason, threshold, and action settings.</summary>
    public class RestapiModerationRuleResponse
    {
        /// <summary>GOING TO DEPRECATE, PLEASE DO NOT USE, for replacement use the "actions" field</summary>
        [JsonProperty("action")]
        public string? Action { get; set; }
        /// <summary>Action configurations for moderation rule</summary>
        [JsonProperty("actions")]
        public RestapiModerationRuleActionsResponse Actions { get; set; }
        /// <summary>Whether the moderation rule is currently active.</summary>
        [JsonProperty("active")]
        public bool Active { get; set; }
        /// <summary>Report category that triggers the rule. Valid values: CHAT, EXTENSION, UGC, USER.</summary>
        [JsonProperty("category")]
        public RestapiModerationRuleResponseCategory Category { get; set; }
        /// <summary>Creation timestamp for the moderation rule. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Report extension category for custom service sub-categories.</summary>
        [JsonProperty("extensionCategory")]
        public string? ExtensionCategory { get; set; }
        /// <summary>Unique identifier for the moderation rule.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Namespace the moderation rule belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Report reason that triggers the rule.</summary>
        [JsonProperty("reason")]
        public string Reason { get; set; }
        /// <summary>Number of reports required to trigger the rule.</summary>
        [JsonProperty("threshold")]
        public int Threshold { get; set; }
        /// <summary>Timestamp when the moderation rule was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum RestapiModerationRuleResponseCategory
    {
        [EnumMember(Value = "CHAT")]
        CHAT,
        [EnumMember(Value = "EXTENSION")]
        EXTENSION,
        [EnumMember(Value = "UGC")]
        UGC,
        [EnumMember(Value = "USER")]
        USER
    }

    /// <summary>Paginated list of moderation rules.</summary>
    public class RestapiModerationRulesList
    {
        /// <summary>List of moderation rule records.</summary>
        [JsonProperty("data")]
        public List<RestapiModerationRuleResponse> Data { get; set; }
        [JsonProperty("paging")]
        public RestapiPagination Paging { get; set; }
    }

    /// <summary>Pagination cursor links for navigating through paginated results.</summary>
    public class RestapiPagination
    {
        /// <summary>Cursor for the first page.</summary>
        [JsonProperty("first")]
        public string First { get; set; }
        /// <summary>Cursor for the last page.</summary>
        [JsonProperty("last")]
        public string Last { get; set; }
        /// <summary>Cursor for the next page.</summary>
        [JsonProperty("next")]
        public string Next { get; set; }
        /// <summary>Cursor for the previous page.</summary>
        [JsonProperty("previous")]
        public string Previous { get; set; }
    }

    /// <summary>Reason group with its ID and title.</summary>
    public class RestapiPublicReasonGroupResponse
    {
        /// <summary>Unique identifier for the reason group.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Title of the reason group.</summary>
        [JsonProperty("title")]
        public string Title { get; set; }
    }

    /// <summary>Paginated list of publicly visible reasons.</summary>
    public class RestapiPublicReasonListResponse
    {
        /// <summary>List of reason records.</summary>
        [JsonProperty("data")]
        public List<RestapiPublicReasonResponse> Data { get; set; }
        [JsonProperty("paging")]
        public RestapiPagination Paging { get; set; }
    }

    /// <summary>Publicly visible reason with its title and description.</summary>
    public class RestapiPublicReasonResponse
    {
        /// <summary>Free-text description of the reason.</summary>
        [JsonProperty("description")]
        public string Description { get; set; }
        /// <summary>Title of the reason.</summary>
        [JsonProperty("title")]
        public string Title { get; set; }
    }

    /// <summary>Paginated list of reason groups.</summary>
    public class RestapiReasonGroupListResponse
    {
        /// <summary>List of reason group records.</summary>
        [JsonProperty("data")]
        public List<RestapiPublicReasonGroupResponse> Data { get; set; }
        [JsonProperty("paging")]
        public RestapiPagination Paging { get; set; }
    }

    /// <summary>Reason group with its associated reasons.</summary>
    public class RestapiReasonGroupResponse
    {
        /// <summary>Unique identifier for the reason group.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Reasons belonging to this group.</summary>
        [JsonProperty("reasons")]
        public List<RestapiAdminReasonResponse>? Reasons { get; set; }
        /// <summary>Title of the reason group.</summary>
        [JsonProperty("title")]
        public string Title { get; set; }
    }

    /// <summary>Rate limiting configuration for reporting, defining time intervals and max reports per user.</summary>
    public class RestapiReportingLimit
    {
        /// <summary>Per-category report limits within a ticket.</summary>
        [JsonProperty("categoryLimits")]
        public List<RestapiCategoryLimit> CategoryLimits { get; set; }
        /// <summary>The unit is nanoseconds, must between 1 to 6000000 seconds</summary>
        [JsonProperty("timeInterval")]
        public long TimeInterval { get; set; }
        /// <summary>Must between 1 to 2147483647</summary>
        [JsonProperty("userMaxReportPerTimeInterval")]
        public int UserMaxReportPerTimeInterval { get; set; }
    }

    /// <summary>Paginated list of reports.</summary>
    public class RestapiReportListResponse
    {
        /// <summary>List of report records.</summary>
        [JsonProperty("data")]
        public List<RestapiReportResponse> Data { get; set; }
        [JsonProperty("paging")]
        public RestapiPagination Paging { get; set; }
    }

    /// <summary>Individual report submitted by a user against a content object or another user.</summary>
    public class RestapiReportResponse
    {
        /// <summary>Structured information about the reported content, in JSON format.</summary>
        [JsonProperty("additionalInfo")]
        public Dictionary<string, object> AdditionalInfo { get; set; }
        /// <summary>Report category. Valid values: CHAT, EXTENSION, UGC, USER.</summary>
        [JsonProperty("category")]
        public RestapiReportResponseCategory Category { get; set; }
        /// <summary>Optional comment provided by the reporter.</summary>
        [JsonProperty("comment")]
        public string Comment { get; set; }
        /// <summary>Creation timestamp for the report. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Extension sub-category, if the report category is EXTENSION.</summary>
        [JsonProperty("extensionCategory")]
        public string? ExtensionCategory { get; set; }
        /// <summary>Unique identifier for the report.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Namespace the report belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Unique identifier for the reported content object.</summary>
        [JsonProperty("objectId")]
        public string ObjectId { get; set; }
        /// <summary>The reported object's content type.</summary>
        [JsonProperty("objectType")]
        public string ObjectType { get; set; }
        /// <summary>Reason provided for the report.</summary>
        [JsonProperty("reason")]
        public string Reason { get; set; }
        /// <summary>Unique identifier for the user who submitted the report.</summary>
        [JsonProperty("reporterId")]
        public string ReporterId { get; set; }
        /// <summary>Unique identifier for the ticket associated with this report.</summary>
        [JsonProperty("ticketId")]
        public string TicketId { get; set; }
        /// <summary>Timestamp when the report was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>Unique identifier for the reported user.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum RestapiReportResponseCategory
    {
        [EnumMember(Value = "CHAT")]
        CHAT,
        [EnumMember(Value = "EXTENSION")]
        EXTENSION,
        [EnumMember(Value = "UGC")]
        UGC,
        [EnumMember(Value = "USER")]
        USER
    }

    /// <summary>Report submission request with category, reason, and targeted user or content.</summary>
    public class RestapiSubmitReportRequest
    {
        /// <summary>Extra info about the reported user or content, in JSON format.</summary>
        [JsonProperty("additionalInfo")]
        public Dictionary<string, object>? AdditionalInfo { get; set; }
        /// <summary>Report category, must select from predefined list.</summary>
        [JsonProperty("category")]
        public RestapiSubmitReportRequestCategory Category { get; set; }
        /// <summary>Optional comment, max 280 chars.</summary>
        [JsonProperty("comment")]
        public string? Comment { get; set; }
        /// <summary>Report extension category, must select from predefined list.</summary>
        [JsonProperty("extensionCategory")]
        public string? ExtensionCategory { get; set; }
        /// <summary>ID of the reported content, in UUID format. Required for UGC category.</summary>
        [JsonProperty("objectId")]
        public string? ObjectId { get; set; }
        /// <summary>Content category to report, max 64 chars. Required for UGC category.</summary>
        [JsonProperty("objectType")]
        public string? ObjectType { get; set; }
        /// <summary>Reason of report, can select from predefined list, max 128 chars.</summary>
        [JsonProperty("reason")]
        public string Reason { get; set; }
        /// <summary>User ID of the user to report, in UUID4 format.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum RestapiSubmitReportRequestCategory
    {
        [EnumMember(Value = "CHAT")]
        CHAT,
        [EnumMember(Value = "EXTENSION")]
        EXTENSION,
        [EnumMember(Value = "UGC")]
        UGC,
        [EnumMember(Value = "USER")]
        USER
    }

    /// <summary>Report submission result, including the associated ticket details.</summary>
    public class RestapiSubmitReportResponse
    {
        /// <summary>Report category. Valid values: CHAT, EXTENSION, UGC, USER.</summary>
        [JsonProperty("category")]
        public RestapiSubmitReportResponseCategory Category { get; set; }
        /// <summary>Creation timestamp for the report. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Extension sub-category, if the report category is EXTENSION.</summary>
        [JsonProperty("extensionCategory")]
        public string? ExtensionCategory { get; set; }
        /// <summary>Namespace the report belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Unique identifier for the reported content object.</summary>
        [JsonProperty("objectId")]
        public string ObjectId { get; set; }
        /// <summary>The reported object's content type.</summary>
        [JsonProperty("objectType")]
        public string ObjectType { get; set; }
        /// <summary>Current status of the ticket. Valid values: AUTO_MODERATED, CLOSED, OPEN, UNKNOWN.</summary>
        [JsonProperty("status")]
        public RestapiSubmitReportResponseStatus Status { get; set; }
        /// <summary>Unique identifier for the ticket associated with this report.</summary>
        [JsonProperty("ticketId")]
        public string TicketId { get; set; }
        /// <summary>Timestamp when the report was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>Unique identifier for the reported user.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum RestapiSubmitReportResponseCategory
    {
        [EnumMember(Value = "CHAT")]
        CHAT,
        [EnumMember(Value = "EXTENSION")]
        EXTENSION,
        [EnumMember(Value = "UGC")]
        UGC,
        [EnumMember(Value = "USER")]
        USER
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum RestapiSubmitReportResponseStatus
    {
        [EnumMember(Value = "AUTO_MODERATED")]
        AUTOMODERATED,
        [EnumMember(Value = "CLOSED")]
        CLOSED,
        [EnumMember(Value = "OPEN")]
        OPEN,
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN
    }

    /// <summary>Paginated list of tickets.</summary>
    public class RestapiTicketListResponse
    {
        /// <summary>List of ticket records.</summary>
        [JsonProperty("data")]
        public List<RestapiTicketResponse> Data { get; set; }
        [JsonProperty("paging")]
        public RestapiPagination Paging { get; set; }
    }

    /// <summary>Moderation ticket grouping reports for a specific content object or user.</summary>
    public class RestapiTicketResponse
    {
        /// <summary>Report category. Valid values: CHAT, EXTENSION, UGC, USER.</summary>
        [JsonProperty("category")]
        public RestapiTicketResponseCategory Category { get; set; }
        /// <summary>Creation timestamp for the ticket. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Extension sub-category, if the ticket category is EXTENSION.</summary>
        [JsonProperty("extensionCategory")]
        public string? ExtensionCategory { get; set; }
        /// <summary>Unique identifier for the ticket.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Namespace the ticket belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Moderation notes added on ticket resolution.</summary>
        [JsonProperty("notes")]
        public string Notes { get; set; }
        /// <summary>Unique identifier for the reported content object.</summary>
        [JsonProperty("objectId")]
        public string ObjectId { get; set; }
        /// <summary>The reported object's content type.</summary>
        [JsonProperty("objectType")]
        public string ObjectType { get; set; }
        /// <summary>Number of reports associated with this ticket.</summary>
        [JsonProperty("reportsCount")]
        public int ReportsCount { get; set; }
        /// <summary>Current status of the ticket. Valid values: AUTO_MODERATED, CLOSED, OPEN, UNKNOWN.</summary>
        [JsonProperty("status")]
        public RestapiTicketResponseStatus Status { get; set; }
        /// <summary>Timestamp when the ticket was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>Unique identifier for the reported user.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum RestapiTicketResponseCategory
    {
        [EnumMember(Value = "CHAT")]
        CHAT,
        [EnumMember(Value = "EXTENSION")]
        EXTENSION,
        [EnumMember(Value = "UGC")]
        UGC,
        [EnumMember(Value = "USER")]
        USER
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum RestapiTicketResponseStatus
    {
        [EnumMember(Value = "AUTO_MODERATED")]
        AUTOMODERATED,
        [EnumMember(Value = "CLOSED")]
        CLOSED,
        [EnumMember(Value = "OPEN")]
        OPEN,
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN
    }

    /// <summary>Ticket count statistics for a namespace.</summary>
    public class RestapiTicketStatisticResponse
    {
        /// <summary>Number of moderated tickets.</summary>
        [JsonProperty("moderatedCount")]
        public long ModeratedCount { get; set; }
        /// <summary>Number of tickets currently in OPEN status.</summary>
        [JsonProperty("openCount")]
        public long OpenCount { get; set; }
        /// <summary>Total number of tickets.</summary>
        [JsonProperty("totalCount")]
        public long TotalCount { get; set; }
    }

    /// <summary>List of reasons not currently assigned to any reason group.</summary>
    public class RestapiUnusedReasonListResponse
    {
        /// <summary>List of unused reasons.</summary>
        [JsonProperty("reasons")]
        public List<RestapiPublicReasonResponse> Reasons { get; set; }
    }

    /// <summary>Request to update a reason group's title or associated reasons.</summary>
    public class RestapiUpdateReasonGroupRequest
    {
        /// <summary>List of reason IDs to associate with the group.</summary>
        [JsonProperty("reasonIds")]
        public List<string>? ReasonIds { get; set; }
        /// <summary>Max 256 chars</summary>
        [JsonProperty("title")]
        public string Title { get; set; }
    }

    /// <summary>Request to update a ticket's resolution status.</summary>
    public class RestapiUpdateTicketResolutionsRequest
    {
        /// <summary>Notes about the resolution status, max 280 chars.</summary>
        [JsonProperty("notes")]
        public string Notes { get; set; }
        /// <summary>Ticket status is open, closed, auto moderated</summary>
        [JsonProperty("status")]
        public RestapiUpdateTicketResolutionsRequestStatus Status { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum RestapiUpdateTicketResolutionsRequestStatus
    {
        [EnumMember(Value = "AUTO_MODERATED")]
        AUTOMODERATED,
        [EnumMember(Value = "CLOSED")]
        CLOSED,
        [EnumMember(Value = "OPEN")]
        OPEN,
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN
    }

}