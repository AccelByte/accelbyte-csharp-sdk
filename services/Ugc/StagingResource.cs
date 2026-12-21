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




    // StagingListRequest — Lists staging content for a user
    // GET /ugc/v2/public/namespaces/{namespace}/users/{userId}/staging-contents
    public class StagingListRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string SortBy { get; set; }
        public string Status { get; set; }

        public StagingListRequest(string userId)
        {
            UserId = userId;
        }
    }

    // StagingGetRequest — Retrieves a staging content entry by ID
    // GET /ugc/v2/public/namespaces/{namespace}/users/{userId}/staging-contents/{contentId}
    public class StagingGetRequest
    {
        // Required
        public string ContentId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public StagingGetRequest(string contentId, string userId)
        {
            ContentId = contentId;
            UserId = userId;
        }
    }

    // StagingUpdateRequest — Updates a staging content entry
    // PUT /ugc/v2/public/namespaces/{namespace}/users/{userId}/staging-contents/{contentId}
    public class StagingUpdateRequest
    {
        // Required
        public string ContentId { get; }
        public string UserId { get; }
        public UgcModels.ModelsUpdateStagingContentRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public StagingUpdateRequest(string contentId, string userId, UgcModels.ModelsUpdateStagingContentRequest body)
        {
            ContentId = contentId;
            UserId = userId;
            Body = body;
        }
    }

    // StagingDeleteRequest — Deletes a user staging content entry by ID
    // DELETE /ugc/v2/public/namespaces/{namespace}/users/{userId}/staging-contents/{contentId}
    public class StagingDeleteRequest
    {
        // Required
        public string ContentId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public StagingDeleteRequest(string contentId, string userId)
        {
            ContentId = contentId;
            UserId = userId;
        }
    }


    // StagingResource — public-scoped staging operations.
    public class StagingResource
    {
        private readonly IAccelByteInstance _sdk;

        public StagingResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists staging content for a user</summary>
        /// <remarks>
        /// <para>Lists staging content for a user. Supports offset-based pagination using the offset and limit parameters.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CONTENT [READ]</para>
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
        // List — Lists staging content for a user
        // GET /ugc/v2/public/namespaces/{namespace}/users/{userId}/staging-contents
        public async Task<UgcModels.ModelsPaginatedListStagingContentResponse> ListAsync(
            StagingListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v2/public/namespaces/{namespace}/users/{userId}/staging-contents")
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

        /// <summary>Retrieves a staging content entry by ID</summary>
        /// <remarks>
        /// <para>Get user staging content by ID</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CONTENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>contentId: Unique identifier for the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a staging content entry by ID
        // GET /ugc/v2/public/namespaces/{namespace}/users/{userId}/staging-contents/{contentId}
        public async Task<UgcModels.ModelsStagingContentResponse> GetAsync(
            StagingGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v2/public/namespaces/{namespace}/users/{userId}/staging-contents/{contentId}")
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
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

        /// <summary>Updates a staging content entry</summary>
        /// <remarks>
        /// <para>Update staging content</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CONTENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>contentId: Unique identifier for the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a staging content entry
        // PUT /ugc/v2/public/namespaces/{namespace}/users/{userId}/staging-contents/{contentId}
        public async Task<UgcModels.ModelsStagingContentResponse> UpdateAsync(
            StagingUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/ugc/v2/public/namespaces/{namespace}/users/{userId}/staging-contents/{contentId}")
                .WithPathParam("contentId", req.ContentId)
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

            return JsonConvert.DeserializeObject<UgcModels.ModelsStagingContentResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a user staging content entry by ID</summary>
        /// <remarks>
        /// <para>Delete user staging content by ID</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CONTENT [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>contentId: Unique identifier for the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a user staging content entry by ID
        // DELETE /ugc/v2/public/namespaces/{namespace}/users/{userId}/staging-contents/{contentId}
        public async Task DeleteAsync(
            StagingDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/ugc/v2/public/namespaces/{namespace}/users/{userId}/staging-contents/{contentId}")
                .WithPathParam("contentId", req.ContentId)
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

    }

}