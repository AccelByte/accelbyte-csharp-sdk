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




    // UserProgressListRequest — Lists user achievements
    // GET /achievement/v1/public/namespaces/{namespace}/users/{userId}/achievements
    public class UserProgressListRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public bool? PreferUnlocked { get; set; }
        public string SortBy { get; set; }
        public List<string> Tags { get; set; }

        public UserProgressListRequest(string userId)
        {
            UserId = userId;
        }
    }

    // UserProgressBulkUnlockRequest — Unlocks achievements in bulk
    // PUT /achievement/v1/public/namespaces/{namespace}/users/{userId}/achievements/bulkUnlock
    public class UserProgressBulkUnlockRequest
    {
        // Required
        public string UserId { get; }
        public AchievementModels.ModelsBulkUnlockAchievementRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UserProgressBulkUnlockRequest(string userId, AchievementModels.ModelsBulkUnlockAchievementRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // UserProgressUnlockRequest — Unlocks an achievement
    // PUT /achievement/v1/public/namespaces/{namespace}/users/{userId}/achievements/{achievementCode}/unlock
    public class UserProgressUnlockRequest
    {
        // Required
        public string AchievementCode { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public UserProgressUnlockRequest(string achievementCode, string userId)
        {
            AchievementCode = achievementCode;
            UserId = userId;
        }
    }


    // UserProgressResource — public-scoped user-progress operations.
    public class UserProgressResource
    {
        private readonly IAccelByteInstance _sdk;

        public UserProgressResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists user achievements</summary>
        /// <remarks>
        /// <para>Lists achievements for the user in the namespace, including achievements that are in progress or unlocked. Supports offset-based pagination with the `limit` and `offset` query parameters.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:ACHIEVEMENT [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>preferUnlocked: Prefer to query achieved</description></item>
        /// <item><description>sortBy: Sort field and direction. Valid values: `achievedAt`, `achievedAt:asc`, `achievedAt:desc`, `createdAt`, `createdAt:asc`, `createdAt:desc`.</description></item>
        /// <item><description>tags: Tags used to filter user achievements.</description></item>
        /// </list>
        /// </remarks>
        // List — Lists user achievements
        // GET /achievement/v1/public/namespaces/{namespace}/users/{userId}/achievements
        public async Task<AchievementModels.ModelsPaginatedUserAchievementResponse> ListAsync(
            UserProgressListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/achievement/v1/public/namespaces/{namespace}/users/{userId}/achievements")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("preferUnlocked", req.PreferUnlocked?.ToString().ToLower())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .WithQueryParamOptional("tags", req.Tags)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AchievementModels.ModelsPaginatedUserAchievementResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Unlocks achievements in bulk</summary>
        /// <remarks>
        /// <para>Unlocks achievements for the user in the namespace in a single request.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:ACHIEVEMENT [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // BulkUnlock — Unlocks achievements in bulk
        // PUT /achievement/v1/public/namespaces/{namespace}/users/{userId}/achievements/bulkUnlock
        public async Task<List<AchievementModels.ModelsBulkUnlockAchievementResponse>> BulkUnlockAsync(
            UserProgressBulkUnlockRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/achievement/v1/public/namespaces/{namespace}/users/{userId}/achievements/bulkUnlock")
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

            return JsonConvert.DeserializeObject<List<AchievementModels.ModelsBulkUnlockAchievementResponse>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Unlocks an achievement</summary>
        /// <remarks>
        /// <para>Unlocks the achievement for the user in the namespace.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:ACHIEVEMENT [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>achievementCode: Achievement code to unlock.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Unlock — Unlocks an achievement
        // PUT /achievement/v1/public/namespaces/{namespace}/users/{userId}/achievements/{achievementCode}/unlock
        public async Task UnlockAsync(
            UserProgressUnlockRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/achievement/v1/public/namespaces/{namespace}/users/{userId}/achievements/{achievementCode}/unlock")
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

    // AdminUserProgressListRequest — Lists user achievements
    // GET /achievement/v1/admin/namespaces/{namespace}/users/{userId}/achievements
    public class AdminUserProgressListRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public bool? PreferUnlocked { get; set; }
        public string SortBy { get; set; }
        public List<string> Tags { get; set; }

        public AdminUserProgressListRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminUserProgressBatchQueryRequest — Batch Query user achievements
    // POST /achievement/v1/admin/namespaces/{namespace}/users/{userId}/achievements/batchQuery
    public class AdminUserProgressBatchQueryRequest
    {
        // Required
        public string UserId { get; }
        public AchievementModels.ModelsBatchQueryUserAchievementRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserProgressBatchQueryRequest(string userId, AchievementModels.ModelsBatchQueryUserAchievementRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminUserProgressBulkUnlockRequest — Unlocks achievements in bulk
    // PUT /achievement/v1/admin/namespaces/{namespace}/users/{userId}/achievements/bulkUnlock
    public class AdminUserProgressBulkUnlockRequest
    {
        // Required
        public string UserId { get; }
        public AchievementModels.ModelsBulkUnlockAchievementRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserProgressBulkUnlockRequest(string userId, AchievementModels.ModelsBulkUnlockAchievementRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminUserProgressResetRequest — Resets an achievement
    // DELETE /achievement/v1/admin/namespaces/{namespace}/users/{userId}/achievements/{achievementCode}/reset
    public class AdminUserProgressResetRequest
    {
        // Required
        public string AchievementCode { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserProgressResetRequest(string achievementCode, string userId)
        {
            AchievementCode = achievementCode;
            UserId = userId;
        }
    }

    // AdminUserProgressUnlockRequest — Unlocks an achievement
    // PUT /achievement/v1/admin/namespaces/{namespace}/users/{userId}/achievements/{achievementCode}/unlock
    public class AdminUserProgressUnlockRequest
    {
        // Required
        public string AchievementCode { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserProgressUnlockRequest(string achievementCode, string userId)
        {
            AchievementCode = achievementCode;
            UserId = userId;
        }
    }


    // AdminUserProgressResource — admin-scoped user-progress operations.
    public class AdminUserProgressResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminUserProgressResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists user achievements</summary>
        /// <remarks>
        /// <para>Lists achievements for the user in the namespace, including achievements that are in progress or unlocked. Supports offset-based pagination with the `limit` and `offset` query parameters.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:ACHIEVEMENT [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>preferUnlocked: Prefer to query achieved</description></item>
        /// <item><description>sortBy: Sort field and direction. Valid values: `achievedAt`, `achievedAt:asc`, `achievedAt:desc`, `createdAt`, `createdAt:asc`, `createdAt:desc`.</description></item>
        /// <item><description>tags: Tags used to filter user achievements.</description></item>
        /// </list>
        /// </remarks>
        // List — Lists user achievements
        // GET /achievement/v1/admin/namespaces/{namespace}/users/{userId}/achievements
        public async Task<AchievementModels.ModelsPaginatedUserAchievementResponse> ListAsync(
            AdminUserProgressListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/achievement/v1/admin/namespaces/{namespace}/users/{userId}/achievements")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("preferUnlocked", req.PreferUnlocked?.ToString().ToLower())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .WithQueryParamOptional("tags", req.Tags)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AchievementModels.ModelsPaginatedUserAchievementResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Batch Query user achievements</summary>
        /// <remarks>
        /// <para>&amp;lt;p&amp;gt;Required permission </para>
        /// <para>			&amp;lt;code&amp;gt;ADMIN:NAMESPACE:{namespace}:USER:{userId}:ACHIEVEMENT [READ]&amp;lt;/code&amp;gt; and scope &amp;lt;code&amp;gt;social&amp;lt;/code&amp;gt;&amp;lt;/p&amp;gt;</para>
        /// <para>			&amp;lt;p&amp;gt;Note:&amp;lt;/p&amp;gt;</para>
        /// <para>			&amp;lt;p&amp;gt; User Achievement status value mean: &amp;lt;code&amp;gt;status = 1 (in progress)&amp;lt;/code&amp;gt; and &amp;lt;code&amp;gt;status = 2 (unlocked)&amp;lt;/code&amp;gt;&amp;lt;/p&amp;gt;</para>
        /// <para>			&amp;lt;p&amp;gt; &amp;lt;code&amp;gt;achievedAt&amp;lt;/code&amp;gt; value will return default value: &amp;lt;code&amp;gt;0001-01-01T00:00:00Z&amp;lt;/code&amp;gt; for user achievement that locked or in progress&amp;lt;/p&amp;gt;</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: user id</description></item>
        /// </list>
        /// </remarks>
        // BatchQuery — Batch Query user achievements
        // POST /achievement/v1/admin/namespaces/{namespace}/users/{userId}/achievements/batchQuery
        public async Task<List<AchievementModels.ModelsUserAchievementResponse>> BatchQueryAsync(
            AdminUserProgressBatchQueryRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/achievement/v1/admin/namespaces/{namespace}/users/{userId}/achievements/batchQuery")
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

            return JsonConvert.DeserializeObject<List<AchievementModels.ModelsUserAchievementResponse>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Unlocks achievements in bulk</summary>
        /// <remarks>
        /// <para>Unlocks achievements for the user in the namespace in a single request.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:ACHIEVEMENT [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // BulkUnlock — Unlocks achievements in bulk
        // PUT /achievement/v1/admin/namespaces/{namespace}/users/{userId}/achievements/bulkUnlock
        public async Task<List<AchievementModels.ModelsBulkUnlockAchievementResponse>> BulkUnlockAsync(
            AdminUserProgressBulkUnlockRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/achievement/v1/admin/namespaces/{namespace}/users/{userId}/achievements/bulkUnlock")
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

            return JsonConvert.DeserializeObject<List<AchievementModels.ModelsBulkUnlockAchievementResponse>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Resets an achievement</summary>
        /// <remarks>
        /// <para>[TEST FACILITY ONLY] Resets the user's progress for the achievement in the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:ACHIEVEMENT [DELETE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>achievementCode: Achievement code to reset.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Reset — Resets an achievement
        // DELETE /achievement/v1/admin/namespaces/{namespace}/users/{userId}/achievements/{achievementCode}/reset
        public async Task ResetAsync(
            AdminUserProgressResetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/achievement/v1/admin/namespaces/{namespace}/users/{userId}/achievements/{achievementCode}/reset")
                .WithPathParam("achievementCode", req.AchievementCode)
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

        /// <summary>Unlocks an achievement</summary>
        /// <remarks>
        /// <para>Unlocks the achievement for the user in the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:ACHIEVEMENT [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>achievementCode: Achievement code to unlock.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Unlock — Unlocks an achievement
        // PUT /achievement/v1/admin/namespaces/{namespace}/users/{userId}/achievements/{achievementCode}/unlock
        public async Task UnlockAsync(
            AdminUserProgressUnlockRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/achievement/v1/admin/namespaces/{namespace}/users/{userId}/achievements/{achievementCode}/unlock")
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
}