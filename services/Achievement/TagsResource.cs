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




    // TagsListRequest — Lists tags
    // GET /achievement/v1/public/namespaces/{namespace}/tags
    public class TagsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public string Name { get; set; }
        public long? Offset { get; set; }
        public string SortBy { get; set; }

        public TagsListRequest()
        {
        }
    }


    // TagsResource — public-scoped tags operations.
    public class TagsResource
    {
        private readonly IAccelByteInstance _sdk;

        public TagsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists tags</summary>
        /// <remarks>
        /// <para>Lists achievement tags in the namespace. Supports offset-based pagination with the `limit` and `offset` query parameters.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:ACHIEVEMENT [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>name: Tag name filter.</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Sort field and direction. Default: `name:asc`. Valid values: `name`, `name:asc`, `name:desc`, `createdAt`, `createdAt:asc`, `createdAt:desc`.</description></item>
        /// </list>
        /// </remarks>
        // List — Lists tags
        // GET /achievement/v1/public/namespaces/{namespace}/tags
        public async Task<AchievementModels.ModelsPaginatedTagResponse> ListAsync(
            TagsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/achievement/v1/public/namespaces/{namespace}/tags")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("name", req.Name)
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AchievementModels.ModelsPaginatedTagResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminTagsListRequest — Lists tags
    // GET /achievement/v1/admin/namespaces/{namespace}/tags
    public class AdminTagsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public string Name { get; set; }
        public long? Offset { get; set; }
        public string SortBy { get; set; }

        public AdminTagsListRequest()
        {
        }
    }


    // AdminTagsResource — admin-scoped tags operations.
    public class AdminTagsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminTagsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists tags</summary>
        /// <remarks>
        /// <para>Lists achievement tags in the namespace. Supports offset-based pagination with the `limit` and `offset` query parameters.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ACHIEVEMENT [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>name: Tag name filter.</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Sort field and direction. Default: `name:asc`. Valid values: `name`, `name:asc`, `name:desc`, `createdAt`, `createdAt:asc`, `createdAt:desc`.</description></item>
        /// </list>
        /// </remarks>
        // List — Lists tags
        // GET /achievement/v1/admin/namespaces/{namespace}/tags
        public async Task<AchievementModels.ModelsPaginatedTagResponse> ListAsync(
            AdminTagsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/achievement/v1/admin/namespaces/{namespace}/tags")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("name", req.Name)
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AchievementModels.ModelsPaginatedTagResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}