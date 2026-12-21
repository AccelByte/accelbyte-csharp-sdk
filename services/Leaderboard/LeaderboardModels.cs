// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace AccelByte.SDK.Services.Leaderboard.Models
{
    /// <summary>Request body for archiving leaderboard ranking data.</summary>
    public class ModelsArchiveLeaderboardReq
    {
        /// <summary>Leaderboard codes identifying the leaderboards to archive.</summary>
        [JsonProperty("leaderboardCodes")]
        public List<string> LeaderboardCodes { get; set; }
        /// <summary>Number of ranking records to archive per leaderboard.</summary>
        [JsonProperty("limit")]
        public long Limit { get; set; }
        /// <summary>Slug identifying the archive destination.</summary>
        [JsonProperty("slug")]
        public string Slug { get; set; }
    }

    /// <summary>Response containing a signed URL for downloading archived leaderboard ranking data.</summary>
    public class ModelsArchiveLeaderboardSignedURLResponse
    {
        /// <summary>Human-readable unique code identifying the leaderboard.</summary>
        [JsonProperty("leaderboardCode")]
        public string LeaderboardCode { get; set; }
        /// <summary>Pre-signed URL for downloading the archived ranking data.</summary>
        [JsonProperty("url")]
        public string Url { get; set; }
    }

    /// <summary>Request body for bulk retrieval of user rankings by user ID.</summary>
    public class ModelsBulkUserIDsRequest
    {
        /// <summary>List of AccelByte user IDs to retrieve rankings for.</summary>
        [JsonProperty("userIds")]
        public List<string> UserIds { get; set; }
    }

    /// <summary>Response containing ranking data for a set of users.</summary>
    public class ModelsBulkUserRankingResponse
    {
        /// <summary>List of user ranking entries.</summary>
        [JsonProperty("data")]
        public List<ModelsUserRankingResponse> Data { get; set; }
    }

    public class ModelsCycleInfo
    {
        [JsonProperty("version")]
        public int Version { get; set; }
    }

    /// <summary>Configuration for the daily leaderboard reset schedule.</summary>
    public class ModelsDailyConfig
    {
        /// <summary>Time of day when the daily leaderboard resets. Format: ISO 8601.</summary>
        [JsonProperty("resetTime")]
        public string ResetTime { get; set; }
    }

    /// <summary>Entry for a leaderboard the bulk delete operation could not remove, with an error reason.</summary>
    public class ModelsDeleteBulkLeaderboardFailedResp
    {
        /// <summary>Error message explaining why the leaderboard deletion failed.</summary>
        [JsonProperty("error")]
        public string Error { get; set; }
        /// <summary>Human-readable unique code identifying the leaderboard the delete operation failed on.</summary>
        [JsonProperty("leaderboardCode")]
        public string LeaderboardCode { get; set; }
    }

    /// <summary>Request body for a bulk leaderboard delete operation.</summary>
    public class ModelsDeleteBulkLeaderboardsReq
    {
        /// <summary>Leaderboard codes identifying the leaderboards to delete.</summary>
        [JsonProperty("leaderboardCodes")]
        public List<string> LeaderboardCodes { get; set; }
    }

    /// <summary>Response from a bulk leaderboard delete operation, listing both successful and failed deletions.</summary>
    public class ModelsDeleteBulkLeaderboardsResp
    {
        /// <summary>Entries for leaderboards the delete operation could not remove, each with a failure reason.</summary>
        [JsonProperty("failed")]
        public List<ModelsDeleteBulkLeaderboardFailedResp> Failed { get; set; }
        /// <summary>Leaderboards that were successfully deleted.</summary>
        [JsonProperty("success")]
        public List<ModelsDeleteBulkLeaderboardSuccessResp> Success { get; set; }
    }

    /// <summary>Details of a leaderboard that was successfully deleted in a bulk delete operation.</summary>
    public class ModelsDeleteBulkLeaderboardSuccessResp
    {
        /// <summary>Human-readable unique code identifying the leaderboard the delete operation removed.</summary>
        [JsonProperty("leaderboardCode")]
        public string LeaderboardCode { get; set; }
    }

    /// <summary>Paginated list of public leaderboard configurations (v3).</summary>
    public class ModelsGetAllLeaderboardConfigsPublicResp
    {
        /// <summary>List of public leaderboard configuration entries.</summary>
        [JsonProperty("data")]
        public List<ModelsGetLeaderboardConfigPublicResp> Data { get; set; }
        [JsonProperty("paging")]
        public ModelsPagination Paging { get; set; }
    }

    /// <summary>Paginated list of public leaderboard configurations.</summary>
    public class ModelsGetAllLeaderboardConfigsPublicRespV1
    {
        /// <summary>List of public leaderboard configuration entries.</summary>
        [JsonProperty("data")]
        public List<ModelsGetLeaderboardConfigPublicRespV1> Data { get; set; }
        [JsonProperty("paging")]
        public ModelsPaginationV1 Paging { get; set; }
    }

    /// <summary>Paginated list of leaderboard configurations (v3).</summary>
    public class ModelsGetAllLeaderboardConfigsResp
    {
        /// <summary>List of leaderboard configuration entries.</summary>
        [JsonProperty("data")]
        public List<ModelsGetLeaderboardConfigResp> Data { get; set; }
        [JsonProperty("paging")]
        public ModelsPagination Paging { get; set; }
    }

    /// <summary>Paginated list of leaderboard configurations.</summary>
    public class ModelsGetAllLeaderboardConfigsRespV1
    {
        /// <summary>List of leaderboard configuration entries.</summary>
        [JsonProperty("data")]
        public List<ModelsGetLeaderboardConfigRespV1> Data { get; set; }
        [JsonProperty("paging")]
        public ModelsPaginationV1 Paging { get; set; }
    }

    /// <summary>Paginated list of a user's rankings across all leaderboards (v3).</summary>
    public class ModelsGetAllUserLeaderboardsResp
    {
        /// <summary>List of the user's ranking entries across leaderboards.</summary>
        [JsonProperty("data")]
        public List<ModelsUserLeaderboardRanking> Data { get; set; }
        [JsonProperty("paging")]
        public ModelsPagination Paging { get; set; }
    }

    /// <summary>Paginated list of a user's rankings across all leaderboards.</summary>
    public class ModelsGetAllUserLeaderboardsRespV1
    {
        /// <summary>List of the user's ranking entries across leaderboards.</summary>
        [JsonProperty("data")]
        public List<ModelsUserLeaderboardRankingV1> Data { get; set; }
        [JsonProperty("paging")]
        public ModelsPaginationV1 Paging { get; set; }
    }

    /// <summary>Paginated list of users hidden from leaderboard rankings.</summary>
    public class ModelsGetHiddenUserResponse
    {
        /// <summary>List of user IDs the leaderboard hides from public rankings.</summary>
        [JsonProperty("data")]
        public List<string> Data { get; set; }
        [JsonProperty("paging")]
        public ModelsPaginationV1 Paging { get; set; }
    }

    /// <summary>Public leaderboard configuration details (v3).</summary>
    public class ModelsGetLeaderboardConfigPublicResp
    {
        /// <summary>Whether the leaderboard tracks all-time rankings.</summary>
        [JsonProperty("allTime")]
        public bool AllTime { get; set; }
        /// <summary>IDs of ranking cycles associated with this leaderboard.</summary>
        [JsonProperty("cycleIds")]
        public List<string> CycleIds { get; set; }
        [JsonProperty("cycleMetadata")]
        public Dictionary<string, ModelsCycleInfo>? CycleMetadata { get; set; }
        /// <summary>URL of the leaderboard icon image.</summary>
        [JsonProperty("iconURL")]
        public string IconURL { get; set; }
        /// <summary>Human-readable unique code identifying the leaderboard.</summary>
        [JsonProperty("leaderboardCode")]
        public string LeaderboardCode { get; set; }
        /// <summary>Display name of the leaderboard.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Stat code used to compute leaderboard rankings.</summary>
        [JsonProperty("statCode")]
        public string StatCode { get; set; }
    }

    /// <summary>Leaderboard configuration fields visible to the public, including the code, name, icon, and stat code.</summary>
    public class ModelsGetLeaderboardConfigPublicRespV1
    {
        /// <summary>URL of the leaderboard icon image.</summary>
        [JsonProperty("iconURL")]
        public string IconURL { get; set; }
        /// <summary>Human-readable unique code identifying the leaderboard.</summary>
        [JsonProperty("leaderboardCode")]
        public string LeaderboardCode { get; set; }
        /// <summary>Display name of the leaderboard.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Stat code used to compute leaderboard rankings.</summary>
        [JsonProperty("statCode")]
        public string StatCode { get; set; }
    }

    /// <summary>Full leaderboard configuration details including schedule, scoring, and cycle settings (v3).</summary>
    public class ModelsGetLeaderboardConfigResp
    {
        /// <summary>Whether the leaderboard tracks all-time rankings.</summary>
        [JsonProperty("allTime")]
        public bool AllTime { get; set; }
        /// <summary>Creation timestamp for the leaderboard configuration. Format: ISO 8601.</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>IDs of ranking cycles associated with this leaderboard.</summary>
        [JsonProperty("cycleIds")]
        public List<string> CycleIds { get; set; }
        [JsonProperty("cycleMetadata")]
        public Dictionary<string, ModelsCycleInfo>? CycleMetadata { get; set; }
        /// <summary>Deletion timestamp for the leaderboard. Null if the leaderboard has not been soft-deleted. Format: ISO 8601.</summary>
        [JsonProperty("deletedAt")]
        public string? DeletedAt { get; set; }
        /// <summary>Whether the leaderboard sorts rankings in descending order (highest score first).</summary>
        [JsonProperty("descending")]
        public bool Descending { get; set; }
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>flag to enable server-side filtering for hidden user</summary>
        [JsonProperty("enableServerHiddenFilter")]
        public bool EnableServerHiddenFilter { get; set; }
        /// <summary>URL of the leaderboard icon image.</summary>
        [JsonProperty("iconURL")]
        public string? IconURL { get; set; }
        /// <summary>Whether the leaderboard has been soft-deleted.</summary>
        [JsonProperty("isDeleted")]
        public bool IsDeleted { get; set; }
        /// <summary>Human-readable unique code identifying the leaderboard.</summary>
        [JsonProperty("leaderboardCode")]
        public string LeaderboardCode { get; set; }
        /// <summary>Display name of the leaderboard.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Stat code used to compute leaderboard rankings.</summary>
        [JsonProperty("statCode")]
        public string StatCode { get; set; }
        /// <summary>Timestamp when the leaderboard configuration was last updated. Format: ISO 8601.</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    /// <summary>Full leaderboard configuration details including schedule and scoring settings.</summary>
    public class ModelsGetLeaderboardConfigRespV1
    {
        [JsonProperty("daily")]
        public ModelsDailyConfig Daily { get; set; }
        /// <summary>Deletion timestamp for the leaderboard. Null if the leaderboard has not been soft-deleted. Format: ISO 8601.</summary>
        [JsonProperty("deletedAt")]
        public string? DeletedAt { get; set; }
        /// <summary>Whether the leaderboard sorts rankings in descending order (highest score first).</summary>
        [JsonProperty("descending")]
        public bool Descending { get; set; }
        /// <summary>URL of the leaderboard icon image.</summary>
        [JsonProperty("iconURL")]
        public string IconURL { get; set; }
        /// <summary>Whether the leaderboard is in an archived state.</summary>
        [JsonProperty("isArchived")]
        public bool IsArchived { get; set; }
        /// <summary>Whether the leaderboard has been soft-deleted.</summary>
        [JsonProperty("isDeleted")]
        public bool IsDeleted { get; set; }
        /// <summary>Human-readable unique code identifying the leaderboard.</summary>
        [JsonProperty("leaderboardCode")]
        public string LeaderboardCode { get; set; }
        [JsonProperty("monthly")]
        public ModelsMonthlyConfig Monthly { get; set; }
        /// <summary>Display name of the leaderboard.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Duration of the season period in days.</summary>
        [JsonProperty("seasonPeriod")]
        public int SeasonPeriod { get; set; }
        /// <summary>Timestamp when the leaderboard became active. Format: ISO 8601.</summary>
        [JsonProperty("startTime")]
        public string StartTime { get; set; }
        /// <summary>Stat code used to compute leaderboard rankings.</summary>
        [JsonProperty("statCode")]
        public string StatCode { get; set; }
        [JsonProperty("weekly")]
        public ModelsWeeklyConfig Weekly { get; set; }
    }

    /// <summary>Paginated leaderboard ranking data.</summary>
    public class ModelsGetLeaderboardRankingResp
    {
        /// <summary>List of user point entries in ranked order.</summary>
        [JsonProperty("data")]
        public List<ModelsUserPoint> Data { get; set; }
        [JsonProperty("paging")]
        public ModelsPaginationV1 Paging { get; set; }
    }

    /// <summary>A user's leaderboard visibility setting.</summary>
    public class ModelsGetUserVisibilityResponse
    {
        /// <summary>Game namespace.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>AccelByte user ID.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
        /// <summary>Whether the user appears on the leaderboard. When false, the leaderboard hides the user's ranking from public views.</summary>
        [JsonProperty("visibility")]
        public bool Visibility { get; set; }
    }

    /// <summary>Request body for creating a leaderboard configuration (v3).</summary>
    public class ModelsLeaderboardConfigReq
    {
        /// <summary>Whether to track all-time rankings for this leaderboard.</summary>
        [JsonProperty("allTime")]
        public bool AllTime { get; set; }
        /// <summary>IDs of ranking cycles to associate with this leaderboard.</summary>
        [JsonProperty("cycleIds")]
        public List<string>? CycleIds { get; set; }
        /// <summary>Whether to sort rankings in descending order (highest score first).</summary>
        [JsonProperty("descending")]
        public bool Descending { get; set; }
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>flag to enable server-side filtering for hidden user.</summary>
        [JsonProperty("enableServerHiddenFilter")]
        public bool? EnableServerHiddenFilter { get; set; }
        /// <summary>URL of the leaderboard icon image.</summary>
        [JsonProperty("iconURL")]
        public string? IconURL { get; set; }
        /// <summary>Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</summary>
        [JsonProperty("leaderboardCode")]
        public string LeaderboardCode { get; set; }
        /// <summary>Display name of the leaderboard.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Stat code used to compute leaderboard rankings.</summary>
        [JsonProperty("statCode")]
        public string StatCode { get; set; }
    }

    /// <summary>Request body for creating a leaderboard configuration.</summary>
    public class ModelsLeaderboardConfigReqV1
    {
        [JsonProperty("daily")]
        public ModelsDailyConfig Daily { get; set; }
        /// <summary>Whether to sort rankings in descending order (highest score first).</summary>
        [JsonProperty("descending")]
        public bool Descending { get; set; }
        /// <summary>URL of the leaderboard icon image.</summary>
        [JsonProperty("iconURL")]
        public string IconURL { get; set; }
        /// <summary>Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</summary>
        [JsonProperty("leaderboardCode")]
        public string LeaderboardCode { get; set; }
        [JsonProperty("monthly")]
        public ModelsMonthlyConfig Monthly { get; set; }
        /// <summary>Display name of the leaderboard.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Duration of the season period in days.</summary>
        [JsonProperty("seasonPeriod")]
        public int SeasonPeriod { get; set; }
        /// <summary>Timestamp when the leaderboard becomes active. Format: ISO 8601.</summary>
        [JsonProperty("startTime")]
        public string StartTime { get; set; }
        /// <summary>Stat code used to compute leaderboard rankings.</summary>
        [JsonProperty("statCode")]
        public string StatCode { get; set; }
        [JsonProperty("weekly")]
        public ModelsWeeklyConfig Weekly { get; set; }
    }

    /// <summary>Configuration for the monthly leaderboard reset schedule.</summary>
    public class ModelsMonthlyConfig
    {
        /// <summary>Day of the month when the monthly leaderboard resets (1–31).</summary>
        [JsonProperty("resetDate")]
        public long ResetDate { get; set; }
        /// <summary>Time of day when the monthly leaderboard resets. Format: ISO 8601.</summary>
        [JsonProperty("resetTime")]
        public string ResetTime { get; set; }
    }

    /// <summary>Cursor-based pagination links for navigating result sets.</summary>
    public class ModelsPagination
    {
        /// <summary>URL of the first page of results.</summary>
        [JsonProperty("first")]
        public string First { get; set; }
        /// <summary>URL of the last page of results.</summary>
        [JsonProperty("last")]
        public string Last { get; set; }
        /// <summary>URL of the next page of results. Empty when on the last page.</summary>
        [JsonProperty("next")]
        public string Next { get; set; }
        /// <summary>URL of the previous page of results. Empty when on the first page.</summary>
        [JsonProperty("previous")]
        public string Previous { get; set; }
    }

    /// <summary>Cursor-based pagination links for navigating result sets.</summary>
    public class ModelsPaginationV1
    {
        /// <summary>URL of the first page of results.</summary>
        [JsonProperty("First")]
        public string First { get; set; }
        /// <summary>URL of the last page of results.</summary>
        [JsonProperty("Last")]
        public string Last { get; set; }
        /// <summary>URL of the next page of results. Empty when on the last page.</summary>
        [JsonProperty("Next")]
        public string Next { get; set; }
        /// <summary>URL of the previous page of results. Empty when on the first page.</summary>
        [JsonProperty("Previous")]
        public string Previous { get; set; }
    }

    /// <summary>Request body for setting a user's leaderboard visibility.</summary>
    public class ModelsSetUserVisibilityRequest
    {
        /// <summary>Whether the user should be visible on the leaderboard. Set to false to hide the user's ranking from public views.</summary>
        [JsonProperty("visibility")]
        public bool Visibility { get; set; }
    }

    /// <summary>Request body for updating a leaderboard configuration (v3).</summary>
    public class ModelsUpdateLeaderboardConfigReq
    {
        /// <summary>Whether to track all-time rankings for this leaderboard.</summary>
        [JsonProperty("allTime")]
        public bool AllTime { get; set; }
        /// <summary>IDs of ranking cycles to associate with this leaderboard.</summary>
        [JsonProperty("cycleIds")]
        public List<string>? CycleIds { get; set; }
        /// <summary>Whether to sort rankings in descending order (highest score first).</summary>
        [JsonProperty("descending")]
        public bool Descending { get; set; }
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>flag to enable server-side filtering for hidden user</summary>
        [JsonProperty("enableServerHiddenFilter")]
        public bool? EnableServerHiddenFilter { get; set; }
        /// <summary>URL of the leaderboard icon image.</summary>
        [JsonProperty("iconURL")]
        public string? IconURL { get; set; }
        /// <summary>Display name of the leaderboard.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
    }

    /// <summary>Request body for updating a leaderboard configuration.</summary>
    public class ModelsUpdateLeaderboardConfigReqV1
    {
        [JsonProperty("daily")]
        public ModelsDailyConfig Daily { get; set; }
        /// <summary>Whether to sort rankings in descending order (highest score first).</summary>
        [JsonProperty("descending")]
        public bool Descending { get; set; }
        /// <summary>URL of the leaderboard icon image.</summary>
        [JsonProperty("iconURL")]
        public string IconURL { get; set; }
        [JsonProperty("monthly")]
        public ModelsMonthlyConfig Monthly { get; set; }
        /// <summary>Display name of the leaderboard.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Duration of the season period in days.</summary>
        [JsonProperty("seasonPeriod")]
        public int SeasonPeriod { get; set; }
        /// <summary>Timestamp when the leaderboard becomes active. Format: ISO 8601.</summary>
        [JsonProperty("startTime")]
        public string StartTime { get; set; }
        /// <summary>Stat code used to compute leaderboard rankings.</summary>
        [JsonProperty("statCode")]
        public string StatCode { get; set; }
        [JsonProperty("weekly")]
        public ModelsWeeklyConfig Weekly { get; set; }
    }

    /// <summary>Request body for updating a user's point total on a leaderboard.</summary>
    public class ModelsUpdateUserPointAdminV1Request
    {
        /// <summary>Amount to add to the user's current point total. Use a negative value to decrease.</summary>
        [JsonProperty("inc")]
        public double Inc { get; set; }
        /// <summary>Absolute point value to set as the user's latest score.</summary>
        [JsonProperty("latestValue")]
        public double LatestValue { get; set; }
    }

    /// <summary>Updated point total for a user on a leaderboard.</summary>
    public class ModelsUpdateUserPointAdminV1Response
    {
        /// <summary>The user's updated point total.</summary>
        [JsonProperty("point")]
        public double Point { get; set; }
        /// <summary>AccelByte user ID.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>A user's ranking details for a specific ranking cycle.</summary>
    public class ModelsUserCycleRankingResponseDetail
    {
        /// <summary>Extra metadata associated with the ranking entry.</summary>
        [JsonProperty("additionalData")]
        public Dictionary<string, object>? AdditionalData { get; set; }
        /// <summary>Unique identifier for the ranking cycle.</summary>
        [JsonProperty("cycleId")]
        public string CycleId { get; set; }
        /// <summary>Whether the leaderboard hides the user's ranking from public views.</summary>
        [JsonProperty("hidden")]
        public bool? Hidden { get; set; }
        /// <summary>The user's point total for this cycle.</summary>
        [JsonProperty("point")]
        public double Point { get; set; }
        /// <summary>The user's position on the leaderboard for this cycle.</summary>
        [JsonProperty("rank")]
        public long Rank { get; set; }
    }

    /// <summary>A user's ranking across all time periods and cycles for a single leaderboard (v3).</summary>
    public class ModelsUserLeaderboardRanking
    {
        [JsonProperty("allTime")]
        public ModelsUserRankingResponseDetail? AllTime { get; set; }
        /// <summary>The user's ranking details for each ranking cycle.</summary>
        [JsonProperty("cycles")]
        public List<ModelsUserCycleRankingResponseDetail> Cycles { get; set; }
        /// <summary>Human-readable unique code identifying the leaderboard.</summary>
        [JsonProperty("leaderboardCode")]
        public string LeaderboardCode { get; set; }
        /// <summary>Display name of the leaderboard.</summary>
        [JsonProperty("leaderboardName")]
        public string LeaderboardName { get; set; }
        /// <summary>AccelByte user ID.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>A user's ranking across all time periods for a single leaderboard.</summary>
    public class ModelsUserLeaderboardRankingV1
    {
        [JsonProperty("allTime")]
        public ModelsUserRankingResponseDetailV1 AllTime { get; set; }
        [JsonProperty("current")]
        public ModelsUserRankingResponseDetailV1 Current { get; set; }
        [JsonProperty("daily")]
        public ModelsUserRankingResponseDetailV1 Daily { get; set; }
        /// <summary>Human-readable unique code identifying the leaderboard.</summary>
        [JsonProperty("leaderboardCode")]
        public string LeaderboardCode { get; set; }
        /// <summary>Display name of the leaderboard.</summary>
        [JsonProperty("leaderboardName")]
        public string LeaderboardName { get; set; }
        [JsonProperty("monthly")]
        public ModelsUserRankingResponseDetailV1 Monthly { get; set; }
        /// <summary>AccelByte user ID.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
        [JsonProperty("weekly")]
        public ModelsUserRankingResponseDetailV1 Weekly { get; set; }
    }

    /// <summary>A user's point total and ranking entry on a leaderboard.</summary>
    public class ModelsUserPoint
    {
        /// <summary>Extra metadata associated with the ranking entry.</summary>
        [JsonProperty("additionalData")]
        public Dictionary<string, object> AdditionalData { get; set; }
        /// <summary>Whether the leaderboard hides the user's ranking from public views.</summary>
        [JsonProperty("hidden")]
        public bool? Hidden { get; set; }
        /// <summary>The user's point total on the leaderboard.</summary>
        [JsonProperty("point")]
        public double Point { get; set; }
        /// <summary>AccelByte user ID.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>A user's ranking across all time periods and cycles on a leaderboard (v3).</summary>
    public class ModelsUserRankingResponse
    {
        [JsonProperty("allTime")]
        public ModelsUserRankingResponseDetail? AllTime { get; set; }
        /// <summary>The user's ranking details for each ranking cycle.</summary>
        [JsonProperty("cycles")]
        public List<ModelsUserCycleRankingResponseDetail> Cycles { get; set; }
        /// <summary>AccelByte user ID.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>A user's ranking details for a specific period on a leaderboard (v3).</summary>
    public class ModelsUserRankingResponseDetail
    {
        /// <summary>Extra metadata associated with the ranking entry.</summary>
        [JsonProperty("additionalData")]
        public Dictionary<string, object>? AdditionalData { get; set; }
        /// <summary>Whether the leaderboard hides the user's ranking from public views.</summary>
        [JsonProperty("hidden")]
        public bool? Hidden { get; set; }
        /// <summary>The user's point total for this period.</summary>
        [JsonProperty("point")]
        public double Point { get; set; }
        /// <summary>The user's position on the leaderboard for this period.</summary>
        [JsonProperty("rank")]
        public long Rank { get; set; }
    }

    /// <summary>A user's ranking details for a specific period on a leaderboard.</summary>
    public class ModelsUserRankingResponseDetailV1
    {
        /// <summary>Extra metadata associated with the ranking entry.</summary>
        [JsonProperty("additionalData")]
        public Dictionary<string, object> AdditionalData { get; set; }
        /// <summary>Whether the leaderboard hides the user's ranking from public views.</summary>
        [JsonProperty("hidden")]
        public bool? Hidden { get; set; }
        /// <summary>The user's point total for this period.</summary>
        [JsonProperty("point")]
        public double Point { get; set; }
        /// <summary>The user's position on the leaderboard for this period.</summary>
        [JsonProperty("rank")]
        public long Rank { get; set; }
    }

    /// <summary>A user's ranking across all time periods on a leaderboard.</summary>
    public class ModelsUserRankingResponseV1
    {
        [JsonProperty("allTime")]
        public ModelsUserRankingResponseDetailV1 AllTime { get; set; }
        [JsonProperty("current")]
        public ModelsUserRankingResponseDetailV1 Current { get; set; }
        [JsonProperty("daily")]
        public ModelsUserRankingResponseDetailV1 Daily { get; set; }
        [JsonProperty("monthly")]
        public ModelsUserRankingResponseDetailV1 Monthly { get; set; }
        /// <summary>AccelByte user ID.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
        [JsonProperty("weekly")]
        public ModelsUserRankingResponseDetailV1 Weekly { get; set; }
    }

    /// <summary>Configuration for the weekly leaderboard reset schedule.</summary>
    public class ModelsWeeklyConfig
    {
        /// <summary>Day of the week when the weekly leaderboard resets (0 = Sunday, 6 = Saturday).</summary>
        [JsonProperty("resetDay")]
        public long ResetDay { get; set; }
        /// <summary>Time of day when the weekly leaderboard resets. Format: ISO 8601.</summary>
        [JsonProperty("resetTime")]
        public string ResetTime { get; set; }
    }

    /// <summary>Standard error response returned when a request fails.</summary>
    public class ResponseErrorResponse
    {
        /// <summary>Numeric error code identifying the specific error condition.</summary>
        [JsonProperty("errorCode")]
        public int ErrorCode { get; set; }
        /// <summary>Human-readable message describing the error.</summary>
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
    }

    /// <summary>A leaderboard ranking entry for a user.</summary>
    public class V2Entry
    {
        /// <summary>Extra metadata associated with the ranking entry.</summary>
        [JsonProperty("additionalData")]
        public Dictionary<string, object>? AdditionalData { get; set; }
        /// <summary>Whether the leaderboard hides the user's ranking from public views.</summary>
        [JsonProperty("hidden")]
        public bool? Hidden { get; set; }
        /// <summary>The user's point total on the leaderboard.</summary>
        [JsonProperty("point")]
        public double Point { get; set; }
    }

    /// <summary>Paginated list of public leaderboard configurations (v2).</summary>
    public class V2GetAllLeaderboardConfigsPublicResp
    {
        /// <summary>List of public leaderboard configuration entries.</summary>
        [JsonProperty("data")]
        public List<V2GetLeaderboardConfigPublicResp> Data { get; set; }
        [JsonProperty("paging")]
        public V2Pagination Paging { get; set; }
    }

    /// <summary>Public leaderboard configuration details (v2).</summary>
    public class V2GetLeaderboardConfigPublicResp
    {
        /// <summary>URL of the leaderboard icon image.</summary>
        [JsonProperty("iconURL")]
        public string IconURL { get; set; }
        /// <summary>Human-readable unique code identifying the leaderboard.</summary>
        [JsonProperty("leaderboardCode")]
        public string LeaderboardCode { get; set; }
        /// <summary>Display name of the leaderboard.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Stat code used to compute leaderboard rankings.</summary>
        [JsonProperty("statCode")]
        public string StatCode { get; set; }
    }

    /// <summary>Paginated leaderboard ranking data (v2).</summary>
    public class V2GetPublicLeaderboardRankingResponse
    {
        /// <summary>List of ranked entries.</summary>
        [JsonProperty("data")]
        public List<V2Entry> Data { get; set; }
        [JsonProperty("paging")]
        public V2Pagination Paging { get; set; }
    }

    /// <summary>Cursor-based pagination links for navigating result sets.</summary>
    public class V2Pagination
    {
        /// <summary>URL of the first page of results.</summary>
        [JsonProperty("first")]
        public string First { get; set; }
        /// <summary>URL of the last page of results.</summary>
        [JsonProperty("last")]
        public string Last { get; set; }
        /// <summary>URL of the next page of results. Empty when on the last page.</summary>
        [JsonProperty("next")]
        public string Next { get; set; }
        /// <summary>URL of the previous page of results. Empty when on the first page.</summary>
        [JsonProperty("previous")]
        public string Previous { get; set; }
    }

}