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




    // ItemTypesListRequest — Lists item types
    // GET /inventory/v1/public/namespaces/{namespace}/itemtypes
    public class ItemTypesListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string SortBy { get; set; }

        public ItemTypesListRequest()
        {
        }
    }


    // ItemTypesResource — public-scoped item-types operations.
    public class ItemTypesResource
    {
        private readonly IAccelByteInstance _sdk;

        public ItemTypesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists item types</summary>
        /// <remarks>
        /// <para>Lists item types in the namespace. The response uses the standard paginated format.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:INVENTORY:ITEMTYPE [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Field and direction used to sort the returned item types. Defaults to `createdAt`.</description></item>
        /// </list>
        /// </remarks>
        // List — Lists item types
        // GET /inventory/v1/public/namespaces/{namespace}/itemtypes
        public async Task<InventoryModels.ApimodelsListItemTypesResp> ListAsync(
            ItemTypesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/inventory/v1/public/namespaces/{namespace}/itemtypes")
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

            return JsonConvert.DeserializeObject<InventoryModels.ApimodelsListItemTypesResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminItemTypesListRequest — Lists item types
    // GET /inventory/v1/admin/namespaces/{namespace}/itemtypes
    public class AdminItemTypesListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string SortBy { get; set; }

        public AdminItemTypesListRequest()
        {
        }
    }

    // AdminItemTypesCreateRequest — Creates an item type
    // POST /inventory/v1/admin/namespaces/{namespace}/itemtypes
    public class AdminItemTypesCreateRequest
    {
        // Required
        public InventoryModels.ApimodelsCreateItemTypeReq Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminItemTypesCreateRequest(InventoryModels.ApimodelsCreateItemTypeReq body)
        {
            Body = body;
        }
    }

    // AdminItemTypesDeleteRequest — Deletes an item type
    // DELETE /inventory/v1/admin/namespaces/{namespace}/itemtypes/{itemTypeName}
    public class AdminItemTypesDeleteRequest
    {
        // Required
        public string ItemTypeName { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminItemTypesDeleteRequest(string itemTypeName)
        {
            ItemTypeName = itemTypeName;
        }
    }


    // AdminItemTypesResource — admin-scoped item-types operations.
    public class AdminItemTypesResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminItemTypesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists item types</summary>
        /// <remarks>
        /// <para>Lists item types in the namespace. Results use standard offset-based pagination.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:INVENTORY:ITEMTYPE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Sort order for the results. Valid values are `createdAt`, `createdAt:asc`, `createdAt:desc`, `name`, `name:asc`, and `name:desc`. Defaults to `createdAt`.</description></item>
        /// </list>
        /// </remarks>
        // List — Lists item types
        // GET /inventory/v1/admin/namespaces/{namespace}/itemtypes
        public async Task<InventoryModels.ApimodelsListItemTypesResp> ListAsync(
            AdminItemTypesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/inventory/v1/admin/namespaces/{namespace}/itemtypes")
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

            return JsonConvert.DeserializeObject<InventoryModels.ApimodelsListItemTypesResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates an item type</summary>
        /// <remarks>
        /// <para>Creates a new item type in the namespace. The item type name must be unique within the namespace, and you can call this operation safely even if the item type already exists.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:INVENTORY:ITEMTYPE [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates an item type
        // POST /inventory/v1/admin/namespaces/{namespace}/itemtypes
        public async Task<InventoryModels.ApimodelsCreateItemTypeResp> CreateAsync(
            AdminItemTypesCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/inventory/v1/admin/namespaces/{namespace}/itemtypes")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<InventoryModels.ApimodelsCreateItemTypeResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes an item type</summary>
        /// <remarks>
        /// <para>Deletes the specified item type from the namespace. If the item type does not exist in the namespace, the operation returns `404 Not Found`.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:INVENTORY:ITEMTYPE [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>itemTypeName: Name of the item type to delete.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes an item type
        // DELETE /inventory/v1/admin/namespaces/{namespace}/itemtypes/{itemTypeName}
        public async Task DeleteAsync(
            AdminItemTypesDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/inventory/v1/admin/namespaces/{namespace}/itemtypes/{itemTypeName}")
                .WithPathParam("itemTypeName", req.ItemTypeName)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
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