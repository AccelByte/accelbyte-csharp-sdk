// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using AccelByte.SDK;
using SeasonPassModels = AccelByte.SDK.Services.SeasonPass.Models;

namespace AccelByte.SDK.Services.SeasonPass
{




    // ProgressGetCurrentSeasonRequest — Retrieves the current user's season data
    // GET /seasonpass/public/namespaces/{namespace}/users/{userId}/seasons/current/data
    public class ProgressGetCurrentSeasonRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public ProgressGetCurrentSeasonRequest(string userId)
        {
            UserId = userId;
        }
    }

    // ProgressClaimRewardsRequest — Claims a tier reward
    // POST /seasonpass/public/namespaces/{namespace}/users/{userId}/seasons/current/rewards
    public class ProgressClaimRewardsRequest
    {
        // Required
        public string UserId { get; }
        public SeasonPassModels.UserRewardClaim Body { get; }

        // Optional
        public string Namespace { get; set; }

        public ProgressClaimRewardsRequest(string userId, SeasonPassModels.UserRewardClaim body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // ProgressBulkClaimRewardsRequest — Claims all remaining tier rewards
    // POST /seasonpass/public/namespaces/{namespace}/users/{userId}/seasons/current/rewards/bulk
    public class ProgressBulkClaimRewardsRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public ProgressBulkClaimRewardsRequest(string userId)
        {
            UserId = userId;
        }
    }

    // ProgressGetSeasonRequest — Retrieves a user's data for a specific season
    // GET /seasonpass/public/namespaces/{namespace}/users/{userId}/seasons/{seasonId}/data
    public class ProgressGetSeasonRequest
    {
        // Required
        public string SeasonId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public ProgressGetSeasonRequest(string seasonId, string userId)
        {
            SeasonId = seasonId;
            UserId = userId;
        }
    }


    // ProgressResource — public-scoped progress operations.
    public class ProgressResource
    {
        private readonly IAccelByteInstance _sdk;

        public ProgressResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves the current user's season data</summary>
        /// <remarks>
        /// <para>Retrieves the current season data for the user. Auto-enrolls the user if no active user season exists but a published season is active.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:SEASONPASS [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GetCurrentSeason — Retrieves the current user's season data
        // GET /seasonpass/public/namespaces/{namespace}/users/{userId}/seasons/current/data
        public async Task<SeasonPassModels.ClaimableUserSeasonInfo> GetCurrentSeasonAsync(
            ProgressGetCurrentSeasonRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/seasonpass/public/namespaces/{namespace}/users/{userId}/seasons/current/data")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SeasonPassModels.ClaimableUserSeasonInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Claims a tier reward</summary>
        /// <remarks>
        /// <para>Claims a reward for the specified tier in the current season.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:SEASONPASS [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // ClaimRewards — Claims a tier reward
        // POST /seasonpass/public/namespaces/{namespace}/users/{userId}/seasons/current/rewards
        public async Task<SeasonPassModels.ClaimableRewards> ClaimRewardsAsync(
            ProgressClaimRewardsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/seasonpass/public/namespaces/{namespace}/users/{userId}/seasons/current/rewards")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SeasonPassModels.ClaimableRewards>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Claims all remaining tier rewards</summary>
        /// <remarks>
        /// <para>Claims all unclaimed rewards across all tiers in the current season.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:SEASONPASS [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // BulkClaimRewards — Claims all remaining tier rewards
        // POST /seasonpass/public/namespaces/{namespace}/users/{userId}/seasons/current/rewards/bulk
        public async Task<SeasonPassModels.ClaimableRewards> BulkClaimRewardsAsync(
            ProgressBulkClaimRewardsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/seasonpass/public/namespaces/{namespace}/users/{userId}/seasons/current/rewards/bulk")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SeasonPassModels.ClaimableRewards>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a user's data for a specific season</summary>
        /// <remarks>
        /// <para>Retrieves season data for the specified user and season.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:SEASONPASS [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>seasonId: Unique identifier of the season.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GetSeason — Retrieves a user's data for a specific season
        // GET /seasonpass/public/namespaces/{namespace}/users/{userId}/seasons/{seasonId}/data
        public async Task<SeasonPassModels.ClaimableUserSeasonInfo> GetSeasonAsync(
            ProgressGetSeasonRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/seasonpass/public/namespaces/{namespace}/users/{userId}/seasons/{seasonId}/data")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("seasonId", req.SeasonId)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SeasonPassModels.ClaimableUserSeasonInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminProgressGetBulkRequest — Retrieves current season progression for a batch of users
    // POST /seasonpass/admin/namespaces/{namespace}/seasons/current/users/bulk/progression
    public class AdminProgressGetBulkRequest
    {
        // Required
        public SeasonPassModels.BulkUserProgressionRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminProgressGetBulkRequest(SeasonPassModels.BulkUserProgressionRequest body)
        {
            Body = body;
        }
    }

    // AdminProgressListParticipatedSeasonsRequest — Retrieves a user's participated season data
    // GET /seasonpass/admin/namespaces/{namespace}/users/{userId}/seasons
    public class AdminProgressListParticipatedSeasonsRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }

        public AdminProgressListParticipatedSeasonsRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminProgressGrantExperienceRequest — Grants experience points to a user
    // POST /seasonpass/admin/namespaces/{namespace}/users/{userId}/seasons/current/exp
    public class AdminProgressGrantExperienceRequest
    {
        // Required
        public string UserId { get; }
        public SeasonPassModels.UserExpGrant Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminProgressGrantExperienceRequest(string userId, SeasonPassModels.UserExpGrant body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminProgressCheckSeasonOwnershipRequest — Checks ownership of any season pass
    // GET /seasonpass/admin/namespaces/{namespace}/users/{userId}/seasons/current/passes/ownership/any
    public class AdminProgressCheckSeasonOwnershipRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public List<string> PassCodes { get; set; }

        public AdminProgressCheckSeasonOwnershipRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminProgressGetRequest — Retrieves the current user's season progression
    // GET /seasonpass/admin/namespaces/{namespace}/users/{userId}/seasons/current/progression
    public class AdminProgressGetRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminProgressGetRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminProgressResetRequest — Resets user data in the current season
    // DELETE /seasonpass/admin/namespaces/{namespace}/users/{userId}/seasons/current/reset
    public class AdminProgressResetRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminProgressResetRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminProgressGetExperienceHistoryRequest — Lists a user's season experience acquisition history
    // GET /seasonpass/admin/namespaces/{namespace}/users/{userId}/seasons/exp/history
    public class AdminProgressGetExperienceHistoryRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public string From { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public string SeasonId { get; set; }
        public string Source { get; set; }
        public List<string> Tags { get; set; }
        public string To { get; set; }

        public AdminProgressGetExperienceHistoryRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminProgressListExperienceHistoryTagsRequest — Lists reason tags for a user's experience history
    // GET /seasonpass/admin/namespaces/{namespace}/users/{userId}/seasons/exp/history/tags
    public class AdminProgressListExperienceHistoryTagsRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public string SeasonId { get; set; }

        public AdminProgressListExperienceHistoryTagsRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminProgressGetSeasonRequest — Retrieves a user's data for a specific season
    // GET /seasonpass/admin/namespaces/{namespace}/users/{userId}/seasons/{seasonId}/data
    public class AdminProgressGetSeasonRequest
    {
        // Required
        public string SeasonId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminProgressGetSeasonRequest(string seasonId, string userId)
        {
            SeasonId = seasonId;
            UserId = userId;
        }
    }


    // AdminProgressResource — admin-scoped progress operations.
    public class AdminProgressResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminProgressResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves current season progression for a batch of users</summary>
        /// <remarks>
        /// <para>Retrieves the current season progression for a batch of users. Excludes publisher namespaces.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SEASONPASS [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetBulk — Retrieves current season progression for a batch of users
        // POST /seasonpass/admin/namespaces/{namespace}/seasons/current/users/bulk/progression
        public async Task<List<SeasonPassModels.UserSeasonSummary>> GetBulkAsync(
            AdminProgressGetBulkRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/seasonpass/admin/namespaces/{namespace}/seasons/current/users/bulk/progression")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<SeasonPassModels.UserSeasonSummary>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a user's participated season data</summary>
        /// <remarks>
        /// <para>Retrieves season data for seasons the user has participated in. Excludes publisher namespaces. Supports offset/limit pagination.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:SEASONPASS [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListParticipatedSeasons — Retrieves a user's participated season data
        // GET /seasonpass/admin/namespaces/{namespace}/users/{userId}/seasons
        public async Task<SeasonPassModels.ListUserSeasonInfoPagingSlicedResult> ListParticipatedSeasonsAsync(
            AdminProgressListParticipatedSeasonsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/seasonpass/admin/namespaces/{namespace}/users/{userId}/seasons")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SeasonPassModels.ListUserSeasonInfoPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Grants experience points to a user</summary>
        /// <remarks>
        /// <para>Grants experience points to a user in the current season. Auto-enrolls the user if no active user season exists but a published season is active.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:SEASONPASS [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GrantExperience — Grants experience points to a user
        // POST /seasonpass/admin/namespaces/{namespace}/users/{userId}/seasons/current/exp
        public async Task<SeasonPassModels.UserSeasonSummary> GrantExperienceAsync(
            AdminProgressGrantExperienceRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/seasonpass/admin/namespaces/{namespace}/users/{userId}/seasons/current/exp")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SeasonPassModels.UserSeasonSummary>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Checks ownership of any season pass</summary>
        /// <remarks>
        /// <para>Checks whether the user owns any of the specified pass codes in the current season. Intended for internal service communication only.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:SEASONPASS [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>passCodes: List of pass codes to check ownership for.</description></item>
        /// </list>
        /// </remarks>
        // CheckSeasonOwnership — Checks ownership of any season pass
        // GET /seasonpass/admin/namespaces/{namespace}/users/{userId}/seasons/current/passes/ownership/any
        public async Task<SeasonPassModels.Ownership> CheckSeasonOwnershipAsync(
            AdminProgressCheckSeasonOwnershipRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/seasonpass/admin/namespaces/{namespace}/users/{userId}/seasons/current/passes/ownership/any")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("passCodes", req.PassCodes)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SeasonPassModels.Ownership>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves the current user's season progression</summary>
        /// <remarks>
        /// <para>Retrieves the current season progression for the specified user. Excludes publisher namespaces.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:SEASONPASS [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves the current user's season progression
        // GET /seasonpass/admin/namespaces/{namespace}/users/{userId}/seasons/current/progression
        public async Task<SeasonPassModels.UserSeasonSummary> GetAsync(
            AdminProgressGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/seasonpass/admin/namespaces/{namespace}/users/{userId}/seasons/current/progression")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SeasonPassModels.UserSeasonSummary>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Resets user data in the current season</summary>
        /// <remarks>
        /// <para>Resets a user's data in the current season. Rewarded entitlements are not revoked. Available in test environments only; not permitted in live namespaces.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:SEASONPASS [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Reset — Resets user data in the current season
        // DELETE /seasonpass/admin/namespaces/{namespace}/users/{userId}/seasons/current/reset
        public async Task ResetAsync(
            AdminProgressResetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/seasonpass/admin/namespaces/{namespace}/users/{userId}/seasons/current/reset")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Lists a user's season experience acquisition history</summary>
        /// <remarks>
        /// <para>Lists the user's experience acquisition history. Defaults to the current active season. Excludes publisher namespaces. Supports offset/limit pagination.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:SEASONPASS [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>from: Section active range time start , using ISO 8601 format e.g. yyyy-MM-dd'T'HH:mm:ssZZ</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>seasonId: If not provide, will query current season</description></item>
        /// <item><description>source: Exp grant source</description></item>
        /// <item><description>tags: Exp grant tags</description></item>
        /// <item><description>to: Section active range time end, using ISO 8601 format e.g. yyyy-MM-dd'T'HH:mm:ssZZ</description></item>
        /// </list>
        /// </remarks>
        // GetExperienceHistory — Lists a user's season experience acquisition history
        // GET /seasonpass/admin/namespaces/{namespace}/users/{userId}/seasons/exp/history
        public async Task<SeasonPassModels.ExpGrantHistoryPagingSlicedResult> GetExperienceHistoryAsync(
            AdminProgressGetExperienceHistoryRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/seasonpass/admin/namespaces/{namespace}/users/{userId}/seasons/exp/history")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("from", req.From)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("seasonId", req.SeasonId)
                .WithQueryParamOptional("source", req.Source)
                .WithQueryParamOptional("tags", req.Tags)
                .WithQueryParamOptional("to", req.To)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SeasonPassModels.ExpGrantHistoryPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists reason tags for a user's experience history</summary>
        /// <remarks>
        /// <para>Lists the reason tags used in the user's experience acquisition history. Defaults to the current active season.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:SEASONPASS [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>seasonId: If not provide, will query current season</description></item>
        /// </list>
        /// </remarks>
        // ListExperienceHistoryTags — Lists reason tags for a user's experience history
        // GET /seasonpass/admin/namespaces/{namespace}/users/{userId}/seasons/exp/history/tags
        public async Task<SeasonPassModels.ReasonTagsResult> ListExperienceHistoryTagsAsync(
            AdminProgressListExperienceHistoryTagsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/seasonpass/admin/namespaces/{namespace}/users/{userId}/seasons/exp/history/tags")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("seasonId", req.SeasonId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SeasonPassModels.ReasonTagsResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a user's data for a specific season</summary>
        /// <remarks>
        /// <para>Retrieves season data for the specified user and season. Excludes publisher namespaces.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:SEASONPASS [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>seasonId: Unique identifier of the season.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GetSeason — Retrieves a user's data for a specific season
        // GET /seasonpass/admin/namespaces/{namespace}/users/{userId}/seasons/{seasonId}/data
        public async Task<SeasonPassModels.ClaimableUserSeasonInfo> GetSeasonAsync(
            AdminProgressGetSeasonRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/seasonpass/admin/namespaces/{namespace}/users/{userId}/seasons/{seasonId}/data")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("seasonId", req.SeasonId)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SeasonPassModels.ClaimableUserSeasonInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}