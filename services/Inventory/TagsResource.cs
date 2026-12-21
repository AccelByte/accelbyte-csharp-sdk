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
using InventoryModels = AccelByte.SDK.Services.Inventory.Models;

namespace AccelByte.SDK.Services.Inventory
{




    // TagsListRequest — Lists tags
    // GET /inventory/v1/public/namespaces/{namespace}/tags
    public class TagsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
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
        /// <para>Lists tags in the namespace. The response uses the standard paginated format.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:INVENTORY:TAG [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Field and direction used to sort the returned tags. Defaults to `createdAt`.</description></item>
        /// </list>
        /// </remarks>
        // List — Lists tags
        // GET /inventory/v1/public/namespaces/{namespace}/tags
        public async Task<InventoryModels.ApimodelsListTagsResp> ListAsync(
            TagsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/inventory/v1/public/namespaces/{namespace}/tags")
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

            return JsonConvert.DeserializeObject<InventoryModels.ApimodelsListTagsResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminTagsListRequest — Lists tags
    // GET /inventory/v1/admin/namespaces/{namespace}/tags
    public class AdminTagsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string Owner { get; set; }
        public string SortBy { get; set; }

        public AdminTagsListRequest()
        {
        }
    }

    // AdminTagsCreateRequest — Creates a tag
    // POST /inventory/v1/admin/namespaces/{namespace}/tags
    public class AdminTagsCreateRequest
    {
        // Required
        public InventoryModels.ApimodelsCreateTagReq Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTagsCreateRequest(InventoryModels.ApimodelsCreateTagReq body)
        {
            Body = body;
        }
    }

    // AdminTagsDeleteRequest — Deletes a tag
    // DELETE /inventory/v1/admin/namespaces/{namespace}/tags/{tagName}
    public class AdminTagsDeleteRequest
    {
        // Required
        public string TagName { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTagsDeleteRequest(string tagName)
        {
            TagName = tagName;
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
        /// <para>Lists tags in the namespace. Results use standard offset-based pagination. You can filter them by owner.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:INVENTORY:TAG [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>owner: Owner filter for the returned tags. Valid values are `SERVER` and `CLIENT`.</description></item>
        /// <item><description>sortBy: Sort order for the results. Valid values are `createdAt`, `createdAt:asc`, `createdAt:desc`, `name`, `name:asc`, and `name:desc`. Defaults to `createdAt`.</description></item>
        /// </list>
        /// </remarks>
        // List — Lists tags
        // GET /inventory/v1/admin/namespaces/{namespace}/tags
        public async Task<InventoryModels.ApimodelsListTagsResp> ListAsync(
            AdminTagsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/inventory/v1/admin/namespaces/{namespace}/tags")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("owner", req.Owner)
                .WithQueryParamOptional("sortBy", req.SortBy)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<InventoryModels.ApimodelsListTagsResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a tag</summary>
        /// <remarks>
        /// <para>Creates a new tag in the namespace. The tag name must be unique within the namespace, and you can call this operation safely even if the tag already exists.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:INVENTORY:TAG [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a tag
        // POST /inventory/v1/admin/namespaces/{namespace}/tags
        public async Task<InventoryModels.ApimodelsCreateTagResp> CreateAsync(
            AdminTagsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/inventory/v1/admin/namespaces/{namespace}/tags")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<InventoryModels.ApimodelsCreateTagResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a tag</summary>
        /// <remarks>
        /// <para>Deletes the specified tag from the namespace. If the tag does not exist in the namespace, the operation returns `404 Not Found`.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:INVENTORY:TAG [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>tagName: Name of the tag to delete.</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a tag
        // DELETE /inventory/v1/admin/namespaces/{namespace}/tags/{tagName}
        public async Task DeleteAsync(
            AdminTagsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/inventory/v1/admin/namespaces/{namespace}/tags/{tagName}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("tagName", req.TagName)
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