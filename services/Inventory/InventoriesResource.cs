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




    // InventoriesListRequest — Lists the current user's inventories
    // GET /inventory/v1/public/namespaces/{namespace}/users/me/inventories
    public class InventoriesListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string InventoryConfigurationCode { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string SortBy { get; set; }

        public InventoriesListRequest()
        {
        }
    }


    // InventoriesResource — public-scoped inventories operations.
    public class InventoriesResource
    {
        private readonly IAccelByteInstance _sdk;

        public InventoriesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists the current user's inventories</summary>
        /// <remarks>
        /// <para>Lists the current user's inventories in the namespace. The response uses the standard paginated format.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:INVENTORY [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>inventoryConfigurationCode: Inventory configuration code filter for the returned inventories.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Field and direction used to sort the returned inventories. Defaults to `createdAt`.</description></item>
        /// </list>
        /// </remarks>
        // List — Lists the current user's inventories
        // GET /inventory/v1/public/namespaces/{namespace}/users/me/inventories
        public async Task<InventoryModels.ApimodelsListInventoryResp> ListAsync(
            InventoriesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/inventory/v1/public/namespaces/{namespace}/users/me/inventories")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("inventoryConfigurationCode", req.InventoryConfigurationCode)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<InventoryModels.ApimodelsListInventoryResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminInventoriesListRequest — Lists inventories
    // GET /inventory/v1/admin/namespaces/{namespace}/inventories
    public class AdminInventoriesListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string InventoryConfigurationCode { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string SortBy { get; set; }
        public string UserId { get; set; }

        public AdminInventoriesListRequest()
        {
        }
    }

    // AdminInventoriesCreateRequest — Creates an inventory
    // POST /inventory/v1/admin/namespaces/{namespace}/inventories
    public class AdminInventoriesCreateRequest
    {
        // Required
        public InventoryModels.ApimodelsCreateInventoryReq Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminInventoriesCreateRequest(InventoryModels.ApimodelsCreateInventoryReq body)
        {
            Body = body;
        }
    }

    // AdminInventoriesGetRequest — Retrieves an inventory
    // GET /inventory/v1/admin/namespaces/{namespace}/inventories/{inventoryId}
    public class AdminInventoriesGetRequest
    {
        // Required
        public string InventoryId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminInventoriesGetRequest(string inventoryId)
        {
            InventoryId = inventoryId;
        }
    }

    // AdminInventoriesUpdateRequest — Updates an inventory
    // PUT /inventory/v1/admin/namespaces/{namespace}/inventories/{inventoryId}
    public class AdminInventoriesUpdateRequest
    {
        // Required
        public string InventoryId { get; }
        public InventoryModels.ApimodelsUpdateInventoryReq Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminInventoriesUpdateRequest(string inventoryId, InventoryModels.ApimodelsUpdateInventoryReq body)
        {
            InventoryId = inventoryId;
            Body = body;
        }
    }

    // AdminInventoriesDeleteRequest — Deletes an inventory
    // DELETE /inventory/v1/admin/namespaces/{namespace}/inventories/{inventoryId}
    public class AdminInventoriesDeleteRequest
    {
        // Required
        public string InventoryId { get; }
        public InventoryModels.ApimodelsDeleteInventoryReq Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminInventoriesDeleteRequest(string inventoryId, InventoryModels.ApimodelsDeleteInventoryReq body)
        {
            InventoryId = inventoryId;
            Body = body;
        }
    }

    // AdminInventoriesUpdateUserRequest — Updates user inventories by inventory configuration code
    // PUT /inventory/v1/admin/namespaces/{namespace}/users/{userId}/inventoryConfigurations/{inventoryConfigurationCode}/inventories
    public class AdminInventoriesUpdateUserRequest
    {
        // Required
        public string InventoryConfigurationCode { get; }
        public string UserId { get; }
        public InventoryModels.ApimodelsUpdateInventoryReq Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminInventoriesUpdateUserRequest(string inventoryConfigurationCode, string userId, InventoryModels.ApimodelsUpdateInventoryReq body)
        {
            InventoryConfigurationCode = inventoryConfigurationCode;
            UserId = userId;
            Body = body;
        }
    }

    // AdminInventoriesCheckPurchasableRequest — Checks user inventory capacity for an e-commerce order
    // POST /inventory/v1/admin/namespaces/{namespace}/users/{userId}/purchaseable
    public class AdminInventoriesCheckPurchasableRequest
    {
        // Required
        public string UserId { get; }
        public InventoryModels.ApimodelsPurchaseValidationReq Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminInventoriesCheckPurchasableRequest(string userId, InventoryModels.ApimodelsPurchaseValidationReq body)
        {
            UserId = userId;
            Body = body;
        }
    }


    // AdminInventoriesResource — admin-scoped inventories operations.
    public class AdminInventoriesResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminInventoriesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists inventories</summary>
        /// <remarks>
        /// <para>Lists inventories in the namespace. Results use standard offset-based pagination. You can filter them by inventory configuration, user, and sort order.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:INVENTORY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>inventoryConfigurationCode: Inventory configuration code used to filter the returned inventories.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Sort order for the results. Valid values are `createdAt`, `createdAt:asc`, `createdAt:desc`, `inventoryConfigurationCode`, `inventoryConfigurationCode:asc`, `inventoryConfigurationCode:desc`, `updatedAt`, `updatedAt:asc`, and `updatedAt:desc`. Defaults to `createdAt`.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // List — Lists inventories
        // GET /inventory/v1/admin/namespaces/{namespace}/inventories
        public async Task<InventoryModels.ApimodelsListInventoryResp> ListAsync(
            AdminInventoriesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/inventory/v1/admin/namespaces/{namespace}/inventories")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("inventoryConfigurationCode", req.InventoryConfigurationCode)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .WithQueryParamOptional("userId", req.UserId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<InventoryModels.ApimodelsListInventoryResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates an inventory</summary>
        /// <remarks>
        /// <para>Creates an inventory for a user in the namespace. The referenced inventory configuration must already exist and sets the initial slot and upgrade-slot limits for the new inventory. You can update those limits later with the inventory update operation.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:INVENTORY [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates an inventory
        // POST /inventory/v1/admin/namespaces/{namespace}/inventories
        public async Task<InventoryModels.ApimodelsInventoryResp> CreateAsync(
            AdminInventoriesCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/inventory/v1/admin/namespaces/{namespace}/inventories")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<InventoryModels.ApimodelsInventoryResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves an inventory</summary>
        /// <remarks>
        /// <para>Retrieves inventory details for the specified inventory in the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:INVENTORY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>inventoryId: Unique identifier for the inventory to retrieve.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves an inventory
        // GET /inventory/v1/admin/namespaces/{namespace}/inventories/{inventoryId}
        public async Task<InventoryModels.ApimodelsInventoryResp> GetAsync(
            AdminInventoriesGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/inventory/v1/admin/namespaces/{namespace}/inventories/{inventoryId}")
                .WithPathParam("inventoryId", req.InventoryId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<InventoryModels.ApimodelsInventoryResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates an inventory</summary>
        /// <remarks>
        /// <para>Updates the slot capacity for an inventory. Positive `incMaxSlots` values increase the current slot limit, and negative values reduce it. You cannot switch between limited and unlimited slots through this operation.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:INVENTORY [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>inventoryId: Unique identifier for the inventory to update.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates an inventory
        // PUT /inventory/v1/admin/namespaces/{namespace}/inventories/{inventoryId}
        public async Task<InventoryModels.ApimodelsInventoryResp> UpdateAsync(
            AdminInventoriesUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/inventory/v1/admin/namespaces/{namespace}/inventories/{inventoryId}")
                .WithPathParam("inventoryId", req.InventoryId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<InventoryModels.ApimodelsInventoryResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes an inventory</summary>
        /// <remarks>
        /// <para>Deletes an inventory from the namespace. Remove all items from the inventory before calling this operation.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:INVENTORY [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>inventoryId: Unique identifier for the inventory to delete.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes an inventory
        // DELETE /inventory/v1/admin/namespaces/{namespace}/inventories/{inventoryId}
        public async Task DeleteAsync(
            AdminInventoriesDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/inventory/v1/admin/namespaces/{namespace}/inventories/{inventoryId}")
                .WithPathParam("inventoryId", req.InventoryId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Updates user inventories by inventory configuration code</summary>
        /// <remarks>
        /// <para>Updates the user's inventories that use the specified inventory configuration code. Positive values increase `maxSlots`, negative values decrease it, and you cannot switch between limited and unlimited slot modes with this update.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:INVENTORY [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>inventoryConfigurationCode: Inventory configuration code shared by the user's inventories to update.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // UpdateUser — Updates user inventories by inventory configuration code
        // PUT /inventory/v1/admin/namespaces/{namespace}/users/{userId}/inventoryConfigurations/{inventoryConfigurationCode}/inventories
        public async Task<List<InventoryModels.ApimodelsInventoryResp>> UpdateUserAsync(
            AdminInventoriesUpdateUserRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/inventory/v1/admin/namespaces/{namespace}/users/{userId}/inventoryConfigurations/{inventoryConfigurationCode}/inventories")
                .WithPathParam("inventoryConfigurationCode", req.InventoryConfigurationCode)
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

            return JsonConvert.DeserializeObject<List<InventoryModels.ApimodelsInventoryResp>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Checks user inventory capacity for an e-commerce order</summary>
        /// <remarks>
        /// <para>Checks whether the user's inventory has enough capacity for the requested e-commerce item order.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:INVENTORY [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // CheckPurchasable — Checks user inventory capacity for an e-commerce order
        // POST /inventory/v1/admin/namespaces/{namespace}/users/{userId}/purchaseable
        public async Task CheckPurchasableAsync(
            AdminInventoriesCheckPurchasableRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/inventory/v1/admin/namespaces/{namespace}/users/{userId}/purchaseable")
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

            
        }

    }
}