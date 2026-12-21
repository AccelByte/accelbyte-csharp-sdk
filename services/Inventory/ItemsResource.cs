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




    // ItemsConsumeMyRequest — Updates the current user's inventory by consuming an item
    // POST /inventory/v1/public/namespaces/{namespace}/users/me/inventories/{inventoryId}/consume
    public class ItemsConsumeMyRequest
    {
        // Required
        public string InventoryId { get; }
        public InventoryModels.ApimodelsConsumeItemReq Body { get; }

        // Optional
        public string Namespace { get; set; }

        public ItemsConsumeMyRequest(string inventoryId, InventoryModels.ApimodelsConsumeItemReq body)
        {
            InventoryId = inventoryId;
            Body = body;
        }
    }

    // ItemsListRequest — Lists items in the current user's inventory
    // GET /inventory/v1/public/namespaces/{namespace}/users/me/inventories/{inventoryId}/items
    public class ItemsListRequest
    {
        // Required
        public string InventoryId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string SortBy { get; set; }
        public string SourceItemId { get; set; }
        public string Tags { get; set; }

        public ItemsListRequest(string inventoryId)
        {
            InventoryId = inventoryId;
        }
    }

    // ItemsBulkUpdateMyRequest — Updates items in the current user's inventory
    // PUT /inventory/v1/public/namespaces/{namespace}/users/me/inventories/{inventoryId}/items
    public class ItemsBulkUpdateMyRequest
    {
        // Required
        public string InventoryId { get; }
        public List<InventoryModels.ApimodelsUpdateItemReq> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public ItemsBulkUpdateMyRequest(string inventoryId, List<InventoryModels.ApimodelsUpdateItemReq> body)
        {
            InventoryId = inventoryId;
            Body = body;
        }
    }

    // ItemsBulkRemoveMyRequest — Removes items from the current user's inventory
    // DELETE /inventory/v1/public/namespaces/{namespace}/users/me/inventories/{inventoryId}/items
    public class ItemsBulkRemoveMyRequest
    {
        // Required
        public string InventoryId { get; }
        public List<InventoryModels.ApimodelsRemoveInventoryItemReq> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public ItemsBulkRemoveMyRequest(string inventoryId, List<InventoryModels.ApimodelsRemoveInventoryItemReq> body)
        {
            InventoryId = inventoryId;
            Body = body;
        }
    }

    // ItemsBulkConsumeMyRequest — Consumes items from the current user's inventory
    // POST /inventory/v1/public/namespaces/{namespace}/users/me/inventories/{inventoryId}/items/consume
    public class ItemsBulkConsumeMyRequest
    {
        // Required
        public string InventoryId { get; }
        public List<InventoryModels.ApimodelsBulkConsumeItemReq> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public ItemsBulkConsumeMyRequest(string inventoryId, List<InventoryModels.ApimodelsBulkConsumeItemReq> body)
        {
            InventoryId = inventoryId;
            Body = body;
        }
    }

    // ItemsMoveMyRequest — Moves items between the current user's inventories
    // POST /inventory/v1/public/namespaces/{namespace}/users/me/inventories/{inventoryId}/items/movement
    public class ItemsMoveMyRequest
    {
        // Required
        public string InventoryId { get; }
        public InventoryModels.ApimodelsMoveItemsReq Body { get; }

        // Optional
        public string Namespace { get; set; }

        public ItemsMoveMyRequest(string inventoryId, InventoryModels.ApimodelsMoveItemsReq body)
        {
            InventoryId = inventoryId;
            Body = body;
        }
    }

    // ItemsGetRequest — Gets an item from the current user's inventory
    // GET /inventory/v1/public/namespaces/{namespace}/users/me/inventories/{inventoryId}/slots/{slotId}/sourceItems/{sourceItemId}
    public class ItemsGetRequest
    {
        // Required
        public string InventoryId { get; }
        public string SlotId { get; }
        public string SourceItemId { get; }

        // Optional
        public string Namespace { get; set; }

        public ItemsGetRequest(string inventoryId, string slotId, string sourceItemId)
        {
            InventoryId = inventoryId;
            SlotId = slotId;
            SourceItemId = sourceItemId;
        }
    }


    // ItemsResource — public-scoped items operations.
    public class ItemsResource
    {
        private readonly IAccelByteInstance _sdk;

        public ItemsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Updates the current user's inventory by consuming an item</summary>
        /// <remarks>
        /// <para>Consumes an item from the current user's inventory. If the item type is `OPTIONBOX`, include the selected item ID in `options`.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:INVENTORY:ITEM [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>inventoryId: Unique identifier for the inventory that contains the item to consume.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ConsumeMy — Updates the current user's inventory by consuming an item
        // POST /inventory/v1/public/namespaces/{namespace}/users/me/inventories/{inventoryId}/consume
        public async Task<InventoryModels.ApimodelsItemResp> ConsumeMyAsync(
            ItemsConsumeMyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/inventory/v1/public/namespaces/{namespace}/users/me/inventories/{inventoryId}/consume")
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

            return JsonConvert.DeserializeObject<InventoryModels.ApimodelsItemResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists items in the current user's inventory</summary>
        /// <remarks>
        /// <para>Lists items owned by the current user in the specified inventory. The response uses the standard paginated format.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:INVENTORY:ITEM [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>inventoryId: Unique identifier for the inventory whose items to list.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Field and direction used to sort the returned inventory items. Defaults to `createdAt`.</description></item>
        /// <item><description>sourceItemId: Source item identifier filter for the returned inventory items.</description></item>
        /// <item><description>tags: Comma-separated tag filter for the returned inventory items.</description></item>
        /// </list>
        /// </remarks>
        // List — Lists items in the current user's inventory
        // GET /inventory/v1/public/namespaces/{namespace}/users/me/inventories/{inventoryId}/items
        public async Task<InventoryModels.ApimodelsListItemResp> ListAsync(
            ItemsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/inventory/v1/public/namespaces/{namespace}/users/me/inventories/{inventoryId}/items")
                .WithPathParam("inventoryId", req.InventoryId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .WithQueryParamOptional("sourceItemId", req.SourceItemId)
                .WithQueryParamOptional("tags", req.Tags)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<InventoryModels.ApimodelsListItemResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates items in the current user's inventory</summary>
        /// <remarks>
        /// <para>Updates one or more items in the current user's inventory in a single request.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:INVENTORY:ITEM [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>inventoryId: Unique identifier for the inventory that contains the items to update.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkUpdateMy — Updates items in the current user's inventory
        // PUT /inventory/v1/public/namespaces/{namespace}/users/me/inventories/{inventoryId}/items
        public async Task<List<InventoryModels.ApimodelsUpdateItemResp>> BulkUpdateMyAsync(
            ItemsBulkUpdateMyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/inventory/v1/public/namespaces/{namespace}/users/me/inventories/{inventoryId}/items")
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

            return JsonConvert.DeserializeObject<List<InventoryModels.ApimodelsUpdateItemResp>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Removes items from the current user's inventory</summary>
        /// <remarks>
        /// <para>Removes one or more items from the current user's inventory in a single request.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:INVENTORY:ITEM [DELETE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>inventoryId: Unique identifier for the inventory that contains the items to remove.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkRemoveMy — Removes items from the current user's inventory
        // DELETE /inventory/v1/public/namespaces/{namespace}/users/me/inventories/{inventoryId}/items
        public async Task<List<InventoryModels.ApimodelsUpdateItemResp>> BulkRemoveMyAsync(
            ItemsBulkRemoveMyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/inventory/v1/public/namespaces/{namespace}/users/me/inventories/{inventoryId}/items")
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

            return JsonConvert.DeserializeObject<List<InventoryModels.ApimodelsUpdateItemResp>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Consumes items from the current user's inventory</summary>
        /// <remarks>
        /// <para>Consumes one or more items from the current user's inventory in a single request. If an item's type is `OPTIONBOX`, include the selected item ID in that item's `options`. This operation is not atomic: each item is consumed independently, so partial success is expected, and items already consumed are not rolled back if another item in the same request fails. Do not retry the entire batch after a timeout or network error without first confirming item state, since already-consumed items would be consumed again. Request parsing and validation failures return HTTP 400 with a single error body before any item is processed; item-level failures (not found, forbidden, insufficient quantity, etc.) are instead reported per item inside the HTTP 200 response body's `errorDetails` field, so the documented HTTP 404 and 500 responses are not expected in practice for this operation. Each successful entry also includes `item`, the inventory item after consumption, with the same fields the single consume endpoint returns; its `qty` is the quantity left, which is 0 when the item was fully consumed and removed from the inventory. `item` is omitted for failed entries, and also when a retry with the same `transactionId` finds that the item was already fully consumed.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>inventoryId: Unique identifier for the inventory that contains the items to consume.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkConsumeMy — Consumes items from the current user's inventory
        // POST /inventory/v1/public/namespaces/{namespace}/users/me/inventories/{inventoryId}/items/consume
        public async Task<List<InventoryModels.ApimodelsBulkConsumeItemResp>> BulkConsumeMyAsync(
            ItemsBulkConsumeMyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/inventory/v1/public/namespaces/{namespace}/users/me/inventories/{inventoryId}/items/consume")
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

            return JsonConvert.DeserializeObject<List<InventoryModels.ApimodelsBulkConsumeItemResp>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Moves items between the current user's inventories</summary>
        /// <remarks>
        /// <para>Moves items between inventories owned by the same user. For `ECOMMERCE` items, `qty` represents the entitlement `useCount`. For example, moving a quantity of 2 moves 2 units of the entitlement use count.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:INVENTORY:ITEM [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>inventoryId: Unique identifier for the source inventory that contains the items to move.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // MoveMy — Moves items between the current user's inventories
        // POST /inventory/v1/public/namespaces/{namespace}/users/me/inventories/{inventoryId}/items/movement
        public async Task<InventoryModels.ApimodelsMoveItemsResp> MoveMyAsync(
            ItemsMoveMyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/inventory/v1/public/namespaces/{namespace}/users/me/inventories/{inventoryId}/items/movement")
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

            return JsonConvert.DeserializeObject<InventoryModels.ApimodelsMoveItemsResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Gets an item from the current user's inventory</summary>
        /// <remarks>
        /// <para>Retrieves details of a specific item in the current user's inventory.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:INVENTORY:ITEM [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>inventoryId: Unique identifier for the inventory that contains the item.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>slotId: Unique identifier for the slot that contains the item.</description></item>
        /// <item><description>sourceItemId: Unique identifier for the source item associated with the inventory item.</description></item>
        /// </list>
        /// </remarks>
        // Get — Gets an item from the current user's inventory
        // GET /inventory/v1/public/namespaces/{namespace}/users/me/inventories/{inventoryId}/slots/{slotId}/sourceItems/{sourceItemId}
        public async Task<InventoryModels.ApimodelsItemResp> GetAsync(
            ItemsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/inventory/v1/public/namespaces/{namespace}/users/me/inventories/{inventoryId}/slots/{slotId}/sourceItems/{sourceItemId}")
                .WithPathParam("inventoryId", req.InventoryId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("slotId", req.SlotId)
                .WithPathParam("sourceItemId", req.SourceItemId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<InventoryModels.ApimodelsItemResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminItemsListRequest — Lists inventory items
    // GET /inventory/v1/admin/namespaces/{namespace}/inventories/{inventoryId}/items
    public class AdminItemsListRequest
    {
        // Required
        public string InventoryId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string SortBy { get; set; }
        public string SourceItemId { get; set; }
        public string Tags { get; set; }

        public AdminItemsListRequest(string inventoryId)
        {
            InventoryId = inventoryId;
        }
    }

    // AdminItemsGetRequest — Retrieves an inventory item
    // GET /inventory/v1/admin/namespaces/{namespace}/inventories/{inventoryId}/slots/{slotId}/sourceItems/{sourceItemId}
    public class AdminItemsGetRequest
    {
        // Required
        public string InventoryId { get; }
        public string SlotId { get; }
        public string SourceItemId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminItemsGetRequest(string inventoryId, string slotId, string sourceItemId)
        {
            InventoryId = inventoryId;
            SlotId = slotId;
            SourceItemId = sourceItemId;
        }
    }

    // AdminItemsConsumeUserRequest — Consumes an item from a user's inventory
    // POST /inventory/v1/admin/namespaces/{namespace}/users/{userId}/inventories/{inventoryId}/consume
    public class AdminItemsConsumeUserRequest
    {
        // Required
        public string InventoryId { get; }
        public string UserId { get; }
        public InventoryModels.ApimodelsConsumeItemReq Body { get; }

        // Optional
        public string Namespace { get; set; }
        public string DateRangeValidation { get; set; }

        public AdminItemsConsumeUserRequest(string inventoryId, string userId, InventoryModels.ApimodelsConsumeItemReq body)
        {
            InventoryId = inventoryId;
            UserId = userId;
            Body = body;
        }
    }

    // AdminItemsBulkUpdateRequest — Updates inventory items
    // PUT /inventory/v1/admin/namespaces/{namespace}/users/{userId}/inventories/{inventoryId}/items
    public class AdminItemsBulkUpdateRequest
    {
        // Required
        public string InventoryId { get; }
        public string UserId { get; }
        public List<InventoryModels.ApimodelsAdminUpdateItemReq> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminItemsBulkUpdateRequest(string inventoryId, string userId, List<InventoryModels.ApimodelsAdminUpdateItemReq> body)
        {
            InventoryId = inventoryId;
            UserId = userId;
            Body = body;
        }
    }

    // AdminItemsAddRequest — Saves items to a specific inventory
    // POST /inventory/v1/admin/namespaces/{namespace}/users/{userId}/inventories/{inventoryId}/items
    public class AdminItemsAddRequest
    {
        // Required
        public string InventoryId { get; }
        public string UserId { get; }
        public InventoryModels.ApimodelsSaveItemToInventoryReq Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminItemsAddRequest(string inventoryId, string userId, InventoryModels.ApimodelsSaveItemToInventoryReq body)
        {
            InventoryId = inventoryId;
            UserId = userId;
            Body = body;
        }
    }

    // AdminItemsBulkRemoveRequest — Removes inventory items
    // DELETE /inventory/v1/admin/namespaces/{namespace}/users/{userId}/inventories/{inventoryId}/items
    public class AdminItemsBulkRemoveRequest
    {
        // Required
        public string InventoryId { get; }
        public string UserId { get; }
        public List<InventoryModels.ApimodelsRemoveInventoryItemReq> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminItemsBulkRemoveRequest(string inventoryId, string userId, List<InventoryModels.ApimodelsRemoveInventoryItemReq> body)
        {
            InventoryId = inventoryId;
            UserId = userId;
            Body = body;
        }
    }

    // AdminItemsBulkAddRequest — Saves items to a specific inventory
    // POST /inventory/v1/admin/namespaces/{namespace}/users/{userId}/inventories/{inventoryId}/items/bulk
    public class AdminItemsBulkAddRequest
    {
        // Required
        public string InventoryId { get; }
        public string UserId { get; }
        public List<InventoryModels.ApimodelsSaveItemToInventoryReq> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminItemsBulkAddRequest(string inventoryId, string userId, List<InventoryModels.ApimodelsSaveItemToInventoryReq> body)
        {
            InventoryId = inventoryId;
            UserId = userId;
            Body = body;
        }
    }

    // AdminItemsBulkConsumeRequest — Consumes items from a user's inventory
    // POST /inventory/v1/admin/namespaces/{namespace}/users/{userId}/inventories/{inventoryId}/items/consume
    public class AdminItemsBulkConsumeRequest
    {
        // Required
        public string InventoryId { get; }
        public string UserId { get; }
        public List<InventoryModels.ApimodelsBulkConsumeItemReq> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminItemsBulkConsumeRequest(string inventoryId, string userId, List<InventoryModels.ApimodelsBulkConsumeItemReq> body)
        {
            InventoryId = inventoryId;
            UserId = userId;
            Body = body;
        }
    }

    // AdminItemsAddUserRequest — Saves an item to the user's inventory
    // POST /inventory/v1/admin/namespaces/{namespace}/users/{userId}/items
    public class AdminItemsAddUserRequest
    {
        // Required
        public string UserId { get; }
        public InventoryModels.ApimodelsSaveItemReq Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminItemsAddUserRequest(string userId, InventoryModels.ApimodelsSaveItemReq body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminItemsBulkAddUserRequest — Saves items to the user's inventory
    // POST /inventory/v1/admin/namespaces/{namespace}/users/{userId}/items/bulk
    public class AdminItemsBulkAddUserRequest
    {
        // Required
        public string UserId { get; }
        public List<InventoryModels.ApimodelsSaveItemReq> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminItemsBulkAddUserRequest(string userId, List<InventoryModels.ApimodelsSaveItemReq> body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminItemsSyncEntitlementsRequest — Updates inventory from user entitlements
    // PUT /inventory/v1/admin/namespaces/{namespace}/users/{userId}/items/entitlements/sync
    public class AdminItemsSyncEntitlementsRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminItemsSyncEntitlementsRequest(string userId)
        {
            UserId = userId;
        }
    }


    // AdminItemsResource — admin-scoped items operations.
    public class AdminItemsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminItemsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists inventory items</summary>
        /// <remarks>
        /// <para>Lists items in the specified inventory. Results use standard offset-based pagination. You can filter them by source item and tags.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:INVENTORY:ITEM [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>inventoryId: Unique identifier for the inventory whose items to list.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Sort order for the results. Valid values are `createdAt`, `createdAt:asc`, `createdAt:desc`, `updatedAt`, `updatedAt:asc`, and `updatedAt:desc`. Defaults to `createdAt`.</description></item>
        /// <item><description>sourceItemId: Source item identifier used to filter the returned inventory items.</description></item>
        /// <item><description>tags: Tag filter applied when listing inventory items.</description></item>
        /// </list>
        /// </remarks>
        // List — Lists inventory items
        // GET /inventory/v1/admin/namespaces/{namespace}/inventories/{inventoryId}/items
        public async Task<InventoryModels.ApimodelsListItemResp> ListAsync(
            AdminItemsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/inventory/v1/admin/namespaces/{namespace}/inventories/{inventoryId}/items")
                .WithPathParam("inventoryId", req.InventoryId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .WithQueryParamOptional("sourceItemId", req.SourceItemId)
                .WithQueryParamOptional("tags", req.Tags)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<InventoryModels.ApimodelsListItemResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves an inventory item</summary>
        /// <remarks>
        /// <para>Retrieves the inventory item that matches the specified inventory, slot, and source item identifiers.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:INVENTORY:ITEM [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>inventoryId: Unique identifier for the inventory that contains the item.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>slotId: Unique identifier for the slot that contains the item.</description></item>
        /// <item><description>sourceItemId: Unique identifier for the source item associated with the inventory item.</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves an inventory item
        // GET /inventory/v1/admin/namespaces/{namespace}/inventories/{inventoryId}/slots/{slotId}/sourceItems/{sourceItemId}
        public async Task<InventoryModels.ApimodelsItemResp> GetAsync(
            AdminItemsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/inventory/v1/admin/namespaces/{namespace}/inventories/{inventoryId}/slots/{slotId}/sourceItems/{sourceItemId}")
                .WithPathParam("inventoryId", req.InventoryId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("slotId", req.SlotId)
                .WithPathParam("sourceItemId", req.SourceItemId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<InventoryModels.ApimodelsItemResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Consumes an item from a user's inventory</summary>
        /// <remarks>
        /// <para>Consumes an item from the user's inventory. If the item type is `OPTIONBOX`, include the selected item ID in `options`.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:INVENTORY:ITEM [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>inventoryId: Unique identifier for the inventory that contains the item to consume.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>dateRangeValidation: Whether to check the item's date-range restrictions. Defaults to `false`.</description></item>
        /// </list>
        /// </remarks>
        // ConsumeUser — Consumes an item from a user's inventory
        // POST /inventory/v1/admin/namespaces/{namespace}/users/{userId}/inventories/{inventoryId}/consume
        public async Task<InventoryModels.ApimodelsItemResp> ConsumeUserAsync(
            AdminItemsConsumeUserRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/inventory/v1/admin/namespaces/{namespace}/users/{userId}/inventories/{inventoryId}/consume")
                .WithPathParam("inventoryId", req.InventoryId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("dateRangeValidation", req.DateRangeValidation)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<InventoryModels.ApimodelsItemResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates inventory items</summary>
        /// <remarks>
        /// <para>Updates items in the user's inventory in a single request. The operation creates referenced tags automatically when needed.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:INVENTORY:ITEM [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>inventoryId: Unique identifier for the inventory that contains the items to update.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // BulkUpdate — Updates inventory items
        // PUT /inventory/v1/admin/namespaces/{namespace}/users/{userId}/inventories/{inventoryId}/items
        public async Task<List<InventoryModels.ApimodelsUpdateItemResp>> BulkUpdateAsync(
            AdminItemsBulkUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/inventory/v1/admin/namespaces/{namespace}/users/{userId}/inventories/{inventoryId}/items")
                .WithPathParam("inventoryId", req.InventoryId)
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

            return JsonConvert.DeserializeObject<List<InventoryModels.ApimodelsUpdateItemResp>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Saves items to a specific inventory</summary>
        /// <remarks>
        /// <para>Saves items to a specific inventory for the user. For `ECOMMERCE` items, store-configured values can override fields such as `slotUsed`, `serverCustomAttributes`, `customAttributes`, and `type`, and the item's configured `useCount` multiplies the stored quantity. For `OTHER` items, you can define the item type directly in the request.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:INVENTORY:ITEM [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>inventoryId: Unique identifier for the inventory that will receive the saved items.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Add — Saves items to a specific inventory
        // POST /inventory/v1/admin/namespaces/{namespace}/users/{userId}/inventories/{inventoryId}/items
        public async Task<InventoryModels.ApimodelsItemResp> AddAsync(
            AdminItemsAddRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/inventory/v1/admin/namespaces/{namespace}/users/{userId}/inventories/{inventoryId}/items")
                .WithPathParam("inventoryId", req.InventoryId)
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

            return JsonConvert.DeserializeObject<InventoryModels.ApimodelsItemResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Removes inventory items</summary>
        /// <remarks>
        /// <para>Removes items from the user's inventory in a single request.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:INVENTORY:ITEM [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>inventoryId: Unique identifier for the inventory that contains the items to remove.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // BulkRemove — Removes inventory items
        // DELETE /inventory/v1/admin/namespaces/{namespace}/users/{userId}/inventories/{inventoryId}/items
        public async Task<List<InventoryModels.ApimodelsUpdateItemResp>> BulkRemoveAsync(
            AdminItemsBulkRemoveRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/inventory/v1/admin/namespaces/{namespace}/users/{userId}/inventories/{inventoryId}/items")
                .WithPathParam("inventoryId", req.InventoryId)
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

            return JsonConvert.DeserializeObject<List<InventoryModels.ApimodelsUpdateItemResp>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Saves items to a specific inventory</summary>
        /// <remarks>
        /// <para>Saves items to a specific inventory for the user in one bulk request. For `ECOMMERCE` items, store-configured values can override fields such as `slotUsed`, `serverCustomAttributes`, `customAttributes`, and `type`, and the item's configured `useCount` multiplies the stored quantity. For `OTHER` items, you can define the item type directly in each request item. A single bulk request can save up to 10 items.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:INVENTORY:ITEM [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>inventoryId: Unique identifier for the inventory that will receive the saved items.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // BulkAdd — Saves items to a specific inventory
        // POST /inventory/v1/admin/namespaces/{namespace}/users/{userId}/inventories/{inventoryId}/items/bulk
        public async Task<List<InventoryModels.ApimodelsBulkSaveItemResp>> BulkAddAsync(
            AdminItemsBulkAddRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/inventory/v1/admin/namespaces/{namespace}/users/{userId}/inventories/{inventoryId}/items/bulk")
                .WithPathParam("inventoryId", req.InventoryId)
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

            return JsonConvert.DeserializeObject<List<InventoryModels.ApimodelsBulkSaveItemResp>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Consumes items from a user's inventory</summary>
        /// <remarks>
        /// <para>Consumes one or more items from the user's inventory in a single request. If an item's type is `OPTIONBOX`, include the selected item ID in that item's `options`. This operation is not atomic: each item is consumed independently, so partial success is expected, and items already consumed are not rolled back if another item in the same request fails. Do not retry the entire batch after a timeout or network error without first confirming item state, since already-consumed items would be consumed again. Request parsing and validation failures return HTTP 400 with a single error body before any item is processed; item-level failures (not found, forbidden, insufficient quantity, etc.) are instead reported per item inside the HTTP 200 response body's `errorDetails` field, so the documented HTTP 404 and 500 responses are not expected in practice for this operation. Each successful entry also includes `item`, the inventory item after consumption, with the same fields the single consume endpoint returns; its `qty` is the quantity left, which is 0 when the item was fully consumed and removed from the inventory. `item` is omitted for failed entries, and also when a retry with the same `transactionId` finds that the item was already fully consumed.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:INVENTORY:ITEM [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>inventoryId: Unique identifier for the inventory that contains the items to consume.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // BulkConsume — Consumes items from a user's inventory
        // POST /inventory/v1/admin/namespaces/{namespace}/users/{userId}/inventories/{inventoryId}/items/consume
        public async Task<List<InventoryModels.ApimodelsBulkConsumeItemResp>> BulkConsumeAsync(
            AdminItemsBulkConsumeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/inventory/v1/admin/namespaces/{namespace}/users/{userId}/inventories/{inventoryId}/items/consume")
                .WithPathParam("inventoryId", req.InventoryId)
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

            return JsonConvert.DeserializeObject<List<InventoryModels.ApimodelsBulkConsumeItemResp>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Saves an item to the user's inventory</summary>
        /// <remarks>
        /// <para>Saves an item to the user's inventory using the provided `inventoryConfigurationCode`. If the user does not already have an inventory for that configuration, the service creates one. If the item already exists, the quantity increases. When an inventory is full, the service checks the user's other inventories in creation order for an available slot. For `ECOMMERCE` items, store-configured values can override fields such as `slotUsed`, `serverCustomAttributes`, `customAttributes`, and `type`, and the item's configured `useCount` multiplies the stored quantity.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:INVENTORY:ITEM [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // AddUser — Saves an item to the user's inventory
        // POST /inventory/v1/admin/namespaces/{namespace}/users/{userId}/items
        public async Task<InventoryModels.ApimodelsItemResp> AddUserAsync(
            AdminItemsAddUserRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/inventory/v1/admin/namespaces/{namespace}/users/{userId}/items")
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

            return JsonConvert.DeserializeObject<InventoryModels.ApimodelsItemResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Saves items to the user's inventory</summary>
        /// <remarks>
        /// <para>Saves items to the user's inventory in a bulk request using the provided `inventoryConfigurationCode` values. If the user does not already have an inventory for a configuration, the service creates one. If an item already exists, the quantity increases. When an inventory is full, the service checks the user's other inventories in creation order for an available slot. For `ECOMMERCE` items, store-configured values can override fields such as `slotUsed`, `serverCustomAttributes`, `customAttributes`, and `type`, and the item's configured `useCount` multiplies the stored quantity. A single bulk request can save up to 10 items.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:INVENTORY:ITEM [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // BulkAddUser — Saves items to the user's inventory
        // POST /inventory/v1/admin/namespaces/{namespace}/users/{userId}/items/bulk
        public async Task<List<InventoryModels.ApimodelsBulkSaveItemResp>> BulkAddUserAsync(
            AdminItemsBulkAddUserRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/inventory/v1/admin/namespaces/{namespace}/users/{userId}/items/bulk")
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

            return JsonConvert.DeserializeObject<List<InventoryModels.ApimodelsBulkSaveItemResp>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates inventory from user entitlements</summary>
        /// <remarks>
        /// <para>Synchronizes entitlements from the e-commerce service into the user's inventory for items that do not already exist there. The operation skips existing inventory items.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:INVENTORY:ITEM [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // SyncEntitlements — Updates inventory from user entitlements
        // PUT /inventory/v1/admin/namespaces/{namespace}/users/{userId}/items/entitlements/sync
        public async Task SyncEntitlementsAsync(
            AdminItemsSyncEntitlementsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/inventory/v1/admin/namespaces/{namespace}/users/{userId}/items/entitlements/sync")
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