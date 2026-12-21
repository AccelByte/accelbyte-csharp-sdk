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
using SocialModels = AccelByte.SDK.Services.Social.Models;

namespace AccelByte.SDK.Services.Social
{




    // UserStatCyclesListMyRequest — Lists the current user's stat cycle items for a cycle
    // GET /social/v1/public/namespaces/{namespace}/users/me/statCycles/{cycleId}/statCycleitems
    public class UserStatCyclesListMyRequest
    {
        // Required
        public string CycleId { get; }

        // Optional
        public string Namespace { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public string SortBy { get; set; }
        public List<string> StatCodes { get; set; }

        public UserStatCyclesListMyRequest(string cycleId)
        {
            CycleId = cycleId;
        }
    }

    // UserStatCyclesListRequest — Lists a user's stat cycle items for a cycle
    // GET /social/v1/public/namespaces/{namespace}/users/{userId}/statCycles/{cycleId}/statCycleitems
    public class UserStatCyclesListRequest
    {
        // Required
        public string CycleId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public string SortBy { get; set; }
        public string StatCodes { get; set; }

        public UserStatCyclesListRequest(string cycleId, string userId)
        {
            CycleId = cycleId;
            UserId = userId;
        }
    }


    // UserStatCyclesResource — public-scoped user-stat-cycles operations.
    public class UserStatCyclesResource
    {
        private readonly IAccelByteInstance _sdk;

        public UserStatCyclesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists the current user's stat cycle items for a cycle</summary>
        /// <remarks>
        /// <para>Lists stat cycle items for the current user in the specified cycle. Supports pagination, filtering by stat code, and sorting.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:STATITEM [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>cycleId: The unique identifier of the stat cycle.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Sort order for results. Allowed values: `statCode`, `statCode:asc`, `statCode:desc`, `createdAt`, `createdAt:asc`, `createdAt:desc`, `updatedAt`, `updatedAt:asc`, `updatedAt:desc`. Sort fields combine with commas. Defaults to unsorted.</description></item>
        /// <item><description>statCodes: Filters results to the specified stat codes.</description></item>
        /// </list>
        /// </remarks>
        // ListMy — Lists the current user's stat cycle items for a cycle
        // GET /social/v1/public/namespaces/{namespace}/users/me/statCycles/{cycleId}/statCycleitems
        public async Task<SocialModels.UserStatCycleItemPagingSlicedResult> ListMyAsync(
            UserStatCyclesListMyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/social/v1/public/namespaces/{namespace}/users/me/statCycles/{cycleId}/statCycleitems")
                .WithPathParam("cycleId", req.CycleId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .WithQueryParamOptional("statCodes", req.StatCodes)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SocialModels.UserStatCycleItemPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists a user's stat cycle items for a cycle</summary>
        /// <remarks>
        /// <para>Lists stat cycle items for the specified user in the specified cycle. Supports pagination, filtering by stat code, and sorting.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:STATITEM [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>cycleId: The unique identifier of the stat cycle.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Sort order for results. Allowed values: `statCode`, `statCode:asc`, `statCode:desc`, `createdAt`, `createdAt:asc`, `createdAt:desc`, `updatedAt`, `updatedAt:asc`, `updatedAt:desc`. Sort fields combine with commas. Defaults to unsorted.</description></item>
        /// <item><description>statCodes: Comma separated stat codes</description></item>
        /// </list>
        /// </remarks>
        // List — Lists a user's stat cycle items for a cycle
        // GET /social/v1/public/namespaces/{namespace}/users/{userId}/statCycles/{cycleId}/statCycleitems
        public async Task<SocialModels.UserStatCycleItemPagingSlicedResult> ListAsync(
            UserStatCyclesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/social/v1/public/namespaces/{namespace}/users/{userId}/statCycles/{cycleId}/statCycleitems")
                .WithPathParam("cycleId", req.CycleId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .WithQueryParamOptional("statCodes", req.StatCodes)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SocialModels.UserStatCycleItemPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminUserStatCyclesListRequest — Lists a user's stat cycle items for a stat cycle
    // GET /social/v1/admin/namespaces/{namespace}/users/{userId}/statCycles/{cycleId}/statCycleitems
    public class AdminUserStatCyclesListRequest
    {
        // Required
        public string CycleId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? IsPublic { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public string SortBy { get; set; }
        public string StatCodes { get; set; }

        public AdminUserStatCyclesListRequest(string cycleId, string userId)
        {
            CycleId = cycleId;
            UserId = userId;
        }
    }


    // AdminUserStatCyclesResource — admin-scoped user-stat-cycles operations.
    public class AdminUserStatCyclesResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminUserStatCyclesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists a user's stat cycle items for a stat cycle</summary>
        /// <remarks>
        /// <para>Lists a user's stat cycle items for the specified stat cycle, returning paginated results. Use `limit` and `offset` to navigate pages.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:STATITEM [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>cycleId: The unique identifier of the stat cycle.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>isPublic: Filters results by visibility. When omitted, returns all stat items. Set to `false` to return only private stat items; set to `true` to return only public stat items.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Sort order for results. Allowed values: `statCode`, `statCode:asc`, `statCode:desc`, `createdAt`, `createdAt:asc`, `createdAt:desc`, `updatedAt`, `updatedAt:asc`, `updatedAt:desc`. Sort fields combine with commas. Defaults to unsorted.</description></item>
        /// <item><description>statCodes: Comma separated stat codes</description></item>
        /// </list>
        /// </remarks>
        // List — Lists a user's stat cycle items for a stat cycle
        // GET /social/v1/admin/namespaces/{namespace}/users/{userId}/statCycles/{cycleId}/statCycleitems
        public async Task<SocialModels.UserStatCycleItemPagingSlicedResult> ListAsync(
            AdminUserStatCyclesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/social/v1/admin/namespaces/{namespace}/users/{userId}/statCycles/{cycleId}/statCycleitems")
                .WithPathParam("cycleId", req.CycleId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("isPublic", req.IsPublic?.ToString().ToLower())
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .WithQueryParamOptional("statCodes", req.StatCodes)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SocialModels.UserStatCycleItemPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}