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




    // TagsListRequest — Lists available tags in a namespace
    // GET /ugc/v1/public/namespaces/{namespace}/tags
    public class TagsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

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

        /// <summary>Lists available tags in a namespace</summary>
        /// <remarks>
        /// <para>Get available tags paginated</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // List — Lists available tags in a namespace
        // GET /ugc/v1/public/namespaces/{namespace}/tags
        public async Task<UgcModels.ModelsPaginatedGetTagResponse> ListAsync(
            TagsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v1/public/namespaces/{namespace}/tags")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsPaginatedGetTagResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminTagsListRequest — Lists available tags in a namespace
    // GET /ugc/v1/admin/namespaces/{namespace}/tags
    public class AdminTagsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminTagsListRequest()
        {
        }
    }

    // AdminTagsCreateRequest — Creates a tag in the namespace
    // POST /ugc/v1/admin/namespaces/{namespace}/tags
    public class AdminTagsCreateRequest
    {
        // Required
        public UgcModels.ModelsCreateTagRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTagsCreateRequest(UgcModels.ModelsCreateTagRequest body)
        {
            Body = body;
        }
    }

    // AdminTagsUpdateRequest — Updates an existing tag
    // PUT /ugc/v1/admin/namespaces/{namespace}/tags/{tagId}
    public class AdminTagsUpdateRequest
    {
        // Required
        public string TagId { get; }
        public UgcModels.ModelsCreateTagRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTagsUpdateRequest(string tagId, UgcModels.ModelsCreateTagRequest body)
        {
            TagId = tagId;
            Body = body;
        }
    }

    // AdminTagsDeleteRequest — Deletes a tag by ID
    // DELETE /ugc/v1/admin/namespaces/{namespace}/tags/{tagId}
    public class AdminTagsDeleteRequest
    {
        // Required
        public string TagId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTagsDeleteRequest(string tagId)
        {
            TagId = tagId;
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

        /// <summary>Lists available tags in a namespace</summary>
        /// <remarks>
        /// <para>Get available tags paginated</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:UGCCONFIG [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // List — Lists available tags in a namespace
        // GET /ugc/v1/admin/namespaces/{namespace}/tags
        public async Task<UgcModels.ModelsPaginatedGetTagResponse> ListAsync(
            AdminTagsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/tags")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsPaginatedGetTagResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a tag in the namespace</summary>
        /// <remarks>
        /// <para>Creates a new tag</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:UGCCONFIG [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a tag in the namespace
        // POST /ugc/v1/admin/namespaces/{namespace}/tags
        public async Task<UgcModels.ModelsCreateTagResponse> CreateAsync(
            AdminTagsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/tags")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsCreateTagResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates an existing tag</summary>
        /// <remarks>
        /// <para>Update existing tag</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:UGCCONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>tagId: Unique identifier of the tag to update.</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates an existing tag
        // PUT /ugc/v1/admin/namespaces/{namespace}/tags/{tagId}
        public async Task<UgcModels.ModelsCreateTagResponse> UpdateAsync(
            AdminTagsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/tags/{tagId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("tagId", req.TagId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsCreateTagResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a tag by ID</summary>
        /// <remarks>
        /// <para>Delete existing tag</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:UGCCONFIG [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>tagId: Unique identifier of the tag to delete.</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a tag by ID
        // DELETE /ugc/v1/admin/namespaces/{namespace}/tags/{tagId}
        public async Task DeleteAsync(
            AdminTagsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/tags/{tagId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("tagId", req.TagId)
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