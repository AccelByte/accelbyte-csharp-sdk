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
using UgcModels = AccelByte.SDK.Services.Ugc.Models;

namespace AccelByte.SDK.Services.Ugc
{





    // AdminStagingContentListRequest — Lists staging content pending approval
    // GET /ugc/v2/admin/namespaces/{namespace}/staging-contents
    public class AdminStagingContentListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string SortBy { get; set; }
        public string Status { get; set; }

        public AdminStagingContentListRequest()
        {
        }
    }

    // AdminStagingContentGetRequest — Retrieves a staging content entry by ID
    // GET /ugc/v2/admin/namespaces/{namespace}/staging-contents/{contentId}
    public class AdminStagingContentGetRequest
    {
        // Required
        public string ContentId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminStagingContentGetRequest(string contentId)
        {
            ContentId = contentId;
        }
    }

    // AdminStagingContentApproveRequest — Approves or rejects a staging content entry
    // POST /ugc/v2/admin/namespaces/{namespace}/staging-contents/{contentId}/approve
    public class AdminStagingContentApproveRequest
    {
        // Required
        public string ContentId { get; }
        public UgcModels.ModelsApproveStagingContentRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminStagingContentApproveRequest(string contentId, UgcModels.ModelsApproveStagingContentRequest body)
        {
            ContentId = contentId;
            Body = body;
        }
    }

    // AdminStagingContentListUserRequest — Lists staging content for a user pending approval
    // GET /ugc/v2/admin/namespaces/{namespace}/users/{userId}/staging-contents
    public class AdminStagingContentListUserRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string SortBy { get; set; }
        public string Status { get; set; }

        public AdminStagingContentListUserRequest(string userId)
        {
            UserId = userId;
        }
    }


    // AdminStagingContentResource — admin-scoped staging-content operations.
    public class AdminStagingContentResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminStagingContentResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists staging content pending approval</summary>
        /// <remarks>
        /// <para>Lists staging content that requires admin approval. Supports offset-based pagination using the offset and limit parameters.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Sort query result available value: - createdTime - createdTime:desc - createdTime:asc - updatedTime - updatedTime:desc - updatedTime:asc</description></item>
        /// <item><description>status: Filter by content status [*PENDING*, *REJECTED*]</description></item>
        /// </list>
        /// </remarks>
        // List — Lists staging content pending approval
        // GET /ugc/v2/admin/namespaces/{namespace}/staging-contents
        public async Task<UgcModels.ModelsPaginatedListStagingContentResponse> ListAsync(
            AdminStagingContentListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v2/admin/namespaces/{namespace}/staging-contents")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .WithQueryParamOptional("status", req.Status)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsPaginatedListStagingContentResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a staging content entry by ID</summary>
        /// <remarks>
        /// <para>Get staging content by ID</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>contentId: Unique identifier for the staging content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a staging content entry by ID
        // GET /ugc/v2/admin/namespaces/{namespace}/staging-contents/{contentId}
        public async Task<UgcModels.ModelsStagingContentResponse> GetAsync(
            AdminStagingContentGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v2/admin/namespaces/{namespace}/staging-contents/{contentId}")
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsStagingContentResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Approves or rejects a staging content entry</summary>
        /// <remarks>
        /// <para>Approves or rejects a staging content entry. Approved content is visible to all players; rejected content remains in the staging area.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CONTENT:APPROVAL [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>contentId: Unique identifier for the staging content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Approve — Approves or rejects a staging content entry
        // POST /ugc/v2/admin/namespaces/{namespace}/staging-contents/{contentId}/approve
        public async Task<UgcModels.ModelsStagingContentResponse> ApproveAsync(
            AdminStagingContentApproveRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/ugc/v2/admin/namespaces/{namespace}/staging-contents/{contentId}/approve")
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsStagingContentResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists staging content for a user pending approval</summary>
        /// <remarks>
        /// <para>Lists a user's staging content that requires admin approval. Supports offset-based pagination using the offset and limit parameters.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Sort query result available value: - createdTime - createdTime:desc - createdTime:asc - updatedTime - updatedTime:desc - updatedTime:asc</description></item>
        /// <item><description>status: Filter by content status [*PENDING*, *REJECTED*]</description></item>
        /// </list>
        /// </remarks>
        // ListUser — Lists staging content for a user pending approval
        // GET /ugc/v2/admin/namespaces/{namespace}/users/{userId}/staging-contents
        public async Task<UgcModels.ModelsPaginatedListStagingContentResponse> ListUserAsync(
            AdminStagingContentListUserRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v2/admin/namespaces/{namespace}/users/{userId}/staging-contents")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .WithQueryParamOptional("status", req.Status)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsPaginatedListStagingContentResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}