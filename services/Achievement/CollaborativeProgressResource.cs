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
using AchievementModels = AccelByte.SDK.Services.Achievement.Models;

namespace AccelByte.SDK.Services.Achievement
{




    // CollaborativeProgressListRequest — Lists global achievements
    // GET /achievement/v1/public/namespaces/{namespace}/global/achievements
    public class CollaborativeProgressListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string AchievementCodes { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string SortBy { get; set; }
        public string Status { get; set; }
        public List<string> Tags { get; set; }

        public CollaborativeProgressListRequest()
        {
        }
    }

    // CollaborativeProgressListContributorsRequest — Lists global achievement contributors
    // GET /achievement/v1/public/namespaces/{namespace}/global/achievements/{achievementCode}/contributors
    public class CollaborativeProgressListContributorsRequest
    {
        // Required
        public string AchievementCode { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string SortBy { get; set; }

        public CollaborativeProgressListContributorsRequest(string achievementCode)
        {
            AchievementCode = achievementCode;
        }
    }

    // CollaborativeProgressListContributionsRequest — Lists user global achievement contributions
    // GET /achievement/v1/public/namespaces/{namespace}/users/{userId}/global/achievements
    public class CollaborativeProgressListContributionsRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public string AchievementCodes { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string SortBy { get; set; }
        public List<string> Tags { get; set; }

        public CollaborativeProgressListContributionsRequest(string userId)
        {
            UserId = userId;
        }
    }

    // CollaborativeProgressClaimRewardRequest — Claims a global achievement reward
    // POST /achievement/v1/public/namespaces/{namespace}/users/{userId}/global/achievements/{achievementCode}/claim
    public class CollaborativeProgressClaimRewardRequest
    {
        // Required
        public string AchievementCode { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public CollaborativeProgressClaimRewardRequest(string achievementCode, string userId)
        {
            AchievementCode = achievementCode;
            UserId = userId;
        }
    }


    // CollaborativeProgressResource — public-scoped collaborative-progress operations.
    public class CollaborativeProgressResource
    {
        private readonly IAccelByteInstance _sdk;

        public CollaborativeProgressResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists global achievements</summary>
        /// <remarks>
        /// <para>Lists global achievements in the namespace, including achievements that are in progress or unlocked. Supports offset-based pagination with the `limit` and `offset` query parameters.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:ACHIEVEMENT [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>achievementCodes: Comma-separated achievement codes to filter by.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Sort field and direction. Valid values: `achievedAt`, `achievedAt:asc`, `achievedAt:desc`, `createdAt`, `createdAt:asc`, `createdAt:desc`.</description></item>
        /// <item><description>status: Filter by achievement status. Valid values: `in_progress`, `unlocked`.</description></item>
        /// <item><description>tags: Tags used to filter global achievements.</description></item>
        /// </list>
        /// </remarks>
        // List — Lists global achievements
        // GET /achievement/v1/public/namespaces/{namespace}/global/achievements
        public async Task<AchievementModels.ModelsPaginatedGlobalAchievementResponse> ListAsync(
            CollaborativeProgressListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/achievement/v1/public/namespaces/{namespace}/global/achievements")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("achievementCodes", req.AchievementCodes)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .WithQueryParamOptional("status", req.Status)
                .WithQueryParamOptional("tags", req.Tags)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AchievementModels.ModelsPaginatedGlobalAchievementResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists global achievement contributors</summary>
        /// <remarks>
        /// <para>Lists contributors for a global achievement in the namespace. Supports offset-based pagination with the `limit` and `offset` query parameters.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:ACHIEVEMENT [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>achievementCode: Achievement code to list contributors for.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Sort field and direction. Default: `contributedValue:desc`. Valid values: `contributedValue`, `contributedValue:asc`, `contributedValue:desc`.</description></item>
        /// </list>
        /// </remarks>
        // ListContributors — Lists global achievement contributors
        // GET /achievement/v1/public/namespaces/{namespace}/global/achievements/{achievementCode}/contributors
        public async Task<AchievementModels.ModelsPaginatedContributorResponse> ListContributorsAsync(
            CollaborativeProgressListContributorsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/achievement/v1/public/namespaces/{namespace}/global/achievements/{achievementCode}/contributors")
                .WithPathParam("achievementCode", req.AchievementCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AchievementModels.ModelsPaginatedContributorResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists user global achievement contributions</summary>
        /// <remarks>
        /// <para>Lists global achievements that the user has contributed to in the namespace. Supports offset-based pagination with the `limit` and `offset` query parameters.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:ACHIEVEMENT [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>achievementCodes: Comma-separated achievement codes to filter by.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Sort field and direction. Default: `contributedValue:desc`. Valid values: `contributedValue`, `contributedValue:asc`, `contributedValue:desc`.</description></item>
        /// <item><description>tags: Tags used to filter contributed global achievements.</description></item>
        /// </list>
        /// </remarks>
        // ListContributions — Lists user global achievement contributions
        // GET /achievement/v1/public/namespaces/{namespace}/users/{userId}/global/achievements
        public async Task<AchievementModels.ModelsPaginatedUserContributionResponse> ListContributionsAsync(
            CollaborativeProgressListContributionsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/achievement/v1/public/namespaces/{namespace}/users/{userId}/global/achievements")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("achievementCodes", req.AchievementCodes)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .WithQueryParamOptional("tags", req.Tags)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AchievementModels.ModelsPaginatedUserContributionResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Claims a global achievement reward</summary>
        /// <remarks>
        /// <para>Claims the reward for a global achievement. The user must unlock the achievement first and must be one of its contributors.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:ACHIEVEMENT [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>achievementCode: Achievement code to claim the reward for.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // ClaimReward — Claims a global achievement reward
        // POST /achievement/v1/public/namespaces/{namespace}/users/{userId}/global/achievements/{achievementCode}/claim
        public async Task ClaimRewardAsync(
            CollaborativeProgressClaimRewardRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/achievement/v1/public/namespaces/{namespace}/users/{userId}/global/achievements/{achievementCode}/claim")
                .WithPathParam("achievementCode", req.AchievementCode)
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

            
        }

    }

    // AdminCollaborativeProgressListRequest — Lists global achievements
    // GET /achievement/v1/admin/namespaces/{namespace}/global/achievements
    public class AdminCollaborativeProgressListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string AchievementCodes { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string SortBy { get; set; }
        public string Status { get; set; }
        public List<string> Tags { get; set; }

        public AdminCollaborativeProgressListRequest()
        {
        }
    }

    // AdminCollaborativeProgressListContributorsRequest — Lists global achievement contributors
    // GET /achievement/v1/admin/namespaces/{namespace}/global/achievements/{achievementCode}/contributors
    public class AdminCollaborativeProgressListContributorsRequest
    {
        // Required
        public string AchievementCode { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string SortBy { get; set; }

        public AdminCollaborativeProgressListContributorsRequest(string achievementCode)
        {
            AchievementCode = achievementCode;
        }
    }

    // AdminCollaborativeProgressResetRequest — Resets a global achievement
    // DELETE /achievement/v1/admin/namespaces/{namespace}/global/achievements/{achievementCode}/reset
    public class AdminCollaborativeProgressResetRequest
    {
        // Required
        public string AchievementCode { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminCollaborativeProgressResetRequest(string achievementCode)
        {
            AchievementCode = achievementCode;
        }
    }

    // AdminCollaborativeProgressListContributionsRequest — Lists user global achievement contributions
    // GET /achievement/v1/admin/namespaces/{namespace}/users/{userId}/global/achievements
    public class AdminCollaborativeProgressListContributionsRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public string AchievementCodes { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string SortBy { get; set; }
        public List<string> Tags { get; set; }

        public AdminCollaborativeProgressListContributionsRequest(string userId)
        {
            UserId = userId;
        }
    }


    // AdminCollaborativeProgressResource — admin-scoped collaborative-progress operations.
    public class AdminCollaborativeProgressResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminCollaborativeProgressResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists global achievements</summary>
        /// <remarks>
        /// <para>Lists global achievements in the namespace, including achievements that are in progress or unlocked. Supports offset-based pagination with the `limit` and `offset` query parameters.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ACHIEVEMENT [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>achievementCodes: Comma-separated achievement codes to filter by.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Sort field and direction. Valid values: `achievedAt`, `achievedAt:asc`, `achievedAt:desc`, `createdAt`, `createdAt:asc`, `createdAt:desc`.</description></item>
        /// <item><description>status: Filter by achievement status. Valid values: `in_progress`, `unlocked`.</description></item>
        /// <item><description>tags: Tags used to filter global achievements.</description></item>
        /// </list>
        /// </remarks>
        // List — Lists global achievements
        // GET /achievement/v1/admin/namespaces/{namespace}/global/achievements
        public async Task<AchievementModels.ModelsPaginatedGlobalAchievementResponse> ListAsync(
            AdminCollaborativeProgressListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/achievement/v1/admin/namespaces/{namespace}/global/achievements")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("achievementCodes", req.AchievementCodes)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .WithQueryParamOptional("status", req.Status)
                .WithQueryParamOptional("tags", req.Tags)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AchievementModels.ModelsPaginatedGlobalAchievementResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists global achievement contributors</summary>
        /// <remarks>
        /// <para>Lists contributors for a global achievement in the namespace. Supports offset-based pagination with the `limit` and `offset` query parameters.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ACHIEVEMENT [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>achievementCode: Achievement code to list contributors for.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Sort field and direction. Default: `contributedValue:desc`. Valid values: `contributedValue`, `contributedValue:asc`, `contributedValue:desc`.</description></item>
        /// </list>
        /// </remarks>
        // ListContributors — Lists global achievement contributors
        // GET /achievement/v1/admin/namespaces/{namespace}/global/achievements/{achievementCode}/contributors
        public async Task<AchievementModels.ModelsPaginatedContributorResponse> ListContributorsAsync(
            AdminCollaborativeProgressListContributorsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/achievement/v1/admin/namespaces/{namespace}/global/achievements/{achievementCode}/contributors")
                .WithPathParam("achievementCode", req.AchievementCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AchievementModels.ModelsPaginatedContributorResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Resets a global achievement</summary>
        /// <remarks>
        /// <para>[TEST FACILITY ONLY] Resets progress for the global achievement in the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ACHIEVEMENT [DELETE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>achievementCode: Achievement code to reset.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Reset — Resets a global achievement
        // DELETE /achievement/v1/admin/namespaces/{namespace}/global/achievements/{achievementCode}/reset
        public async Task ResetAsync(
            AdminCollaborativeProgressResetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/achievement/v1/admin/namespaces/{namespace}/global/achievements/{achievementCode}/reset")
                .WithPathParam("achievementCode", req.AchievementCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Lists user global achievement contributions</summary>
        /// <remarks>
        /// <para>Lists global achievements that the user has contributed to in the namespace. Supports offset-based pagination with the `limit` and `offset` query parameters.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:ACHIEVEMENT [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>achievementCodes: Comma-separated achievement codes to filter by.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Sort field and direction. Default: `contributedValue:desc`. Valid values: `contributedValue`, `contributedValue:asc`, `contributedValue:desc`.</description></item>
        /// <item><description>tags: Tags used to filter contributed global achievements.</description></item>
        /// </list>
        /// </remarks>
        // ListContributions — Lists user global achievement contributions
        // GET /achievement/v1/admin/namespaces/{namespace}/users/{userId}/global/achievements
        public async Task<AchievementModels.ModelsPaginatedUserContributionResponse> ListContributionsAsync(
            AdminCollaborativeProgressListContributionsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/achievement/v1/admin/namespaces/{namespace}/users/{userId}/global/achievements")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("achievementCodes", req.AchievementCodes)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .WithQueryParamOptional("tags", req.Tags)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AchievementModels.ModelsPaginatedUserContributionResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}