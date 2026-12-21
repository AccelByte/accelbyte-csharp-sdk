// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace AccelByte.SDK.Services.Inventory.Models
{
    /// <summary>Request body for updating inventory item fields in bulk.</summary>
    public class ApimodelsAdminUpdateItemReq
    {
        /// <summary>Custom attributes to store on the updated item.</summary>
        [JsonProperty("customAttributes")]
        public Dictionary<string, object> CustomAttributes { get; set; }
        /// <summary>Server-managed custom attributes to store on the updated item.</summary>
        [JsonProperty("serverCustomAttributes")]
        public Dictionary<string, object> ServerCustomAttributes { get; set; }
        /// <summary>Unique identifier for the slot that contains the item.</summary>
        [JsonProperty("slotId")]
        public string SlotId { get; set; }
        /// <summary>Unique identifier for the source item associated with the inventory item.</summary>
        [JsonProperty("sourceItemId")]
        public string SourceItemId { get; set; }
        /// <summary>Tags to assign to the updated inventory item.</summary>
        [JsonProperty("tags")]
        public List<string> Tags { get; set; }
        /// <summary>Inventory item type to apply when updating the item.</summary>
        [JsonProperty("type")]
        public ApimodelsAdminUpdateItemReqType? Type { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelsAdminUpdateItemReqType
    {
        [EnumMember(Value = "ITEM")]
        ITEM,
        [EnumMember(Value = "STACKABLE")]
        STACKABLE
    }

    public class ApimodelsBulkConsumeItemReq
    {
        /// <summary>Selected item IDs used when consuming an OPTIONBOX item.</summary>
        [JsonProperty("options")]
        public List<string>? Options { get; set; }
        /// <summary>Quantity of the item to consume.</summary>
        [JsonProperty("qty")]
        public int Qty { get; set; }
        /// <summary>Unique identifier for the slot that contains the item to consume.</summary>
        [JsonProperty("slotId")]
        public string SlotId { get; set; }
        /// <summary>Unique identifier for the source item associated with the inventory item to consume.</summary>
        [JsonProperty("sourceItemId")]
        public string SourceItemId { get; set; }
        /// <summary>Optional client-supplied identifier. Retrying this exact item with the same transactionId will not consume it a second time.</summary>
        [JsonProperty("transactionId")]
        public string? TransactionId { get; set; }
    }

    public class ApimodelsBulkConsumeItemResp
    {
        [JsonProperty("errorDetails")]
        public ApimodelsErrorResponse? ErrorDetails { get; set; }
        /// <summary>Inventory item after consumption. Present only when success is true.</summary>
        [JsonProperty("item")]
        public ApimodelsItemResp? Item { get; set; }
        /// <summary>Unique identifier of the slot for the item that was updated.</summary>
        [JsonProperty("slotId")]
        public string SlotId { get; set; }
        /// <summary>Unique identifier of the source item record for the item that was updated.</summary>
        [JsonProperty("sourceItemId")]
        public string SourceItemId { get; set; }
        /// <summary>Whether the requested inventory item update completed successfully.</summary>
        [JsonProperty("success")]
        public bool Success { get; set; }
    }

    /// <summary>Error details for a single item in a bulk save response.</summary>
    public class ApimodelsBulkSaveItemError
    {
        /// <summary>Application-specific error code returned for the failed bulk save item.</summary>
        [JsonProperty("errorCode")]
        public int ErrorCode { get; set; }
        /// <summary>Human-readable explanation of why the bulk save item failed.</summary>
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
        /// <summary>Unique identifier for the slot referenced by the failed bulk save item.</summary>
        [JsonProperty("slotId")]
        public string SlotId { get; set; }
        /// <summary>Unique identifier for the source item referenced by the failed bulk save item.</summary>
        [JsonProperty("sourceItemId")]
        public string SourceItemId { get; set; }
    }

    /// <summary>Result entry for a single item in a bulk save response.</summary>
    public class ApimodelsBulkSaveItemResp
    {
        [JsonProperty("errorDetails")]
        public ApimodelsBulkSaveItemError? ErrorDetails { get; set; }
        [JsonProperty("item")]
        public ApimodelsItemResp? Item { get; set; }
        /// <summary>Whether this bulk save item stores successfully.</summary>
        [JsonProperty("success")]
        public bool Success { get; set; }
    }

    /// <summary>Request body for consuming an item from an inventory.</summary>
    public class ApimodelsConsumeItemReq
    {
        /// <summary>Selected item IDs used when consuming an `OPTIONBOX` item.</summary>
        [JsonProperty("options")]
        public List<string>? Options { get; set; }
        /// <summary>Quantity of the item to consume.</summary>
        [JsonProperty("qty")]
        public int Qty { get; set; }
        /// <summary>Unique identifier for the slot that contains the item to consume.</summary>
        [JsonProperty("slotId")]
        public string SlotId { get; set; }
        /// <summary>Unique identifier for the source item associated with the inventory item to consume.</summary>
        [JsonProperty("sourceItemId")]
        public string SourceItemId { get; set; }
    }

    /// <summary>Request body for creating an inventory integration configuration.</summary>
    public class ApimodelsCreateIntegrationConfigurationReq
    {
        /// <summary>List of item types that the integration configuration maps to the target inventory.</summary>
        [JsonProperty("mapItemType")]
        public List<string>? MapItemType { get; set; }
        /// <summary>Name of the external service used by this integration configuration.</summary>
        [JsonProperty("serviceName")]
        public string ServiceName { get; set; }
        /// <summary>Inventory configuration code that receives items from this integration.</summary>
        [JsonProperty("targetInventoryCode")]
        public string TargetInventoryCode { get; set; }
    }

    /// <summary>Request body for creating an inventory configuration.</summary>
    public class ApimodelsCreateInventoryConfigurationReq
    {
        /// <summary>Unique code that identifies the inventory configuration.</summary>
        [JsonProperty("code")]
        public string Code { get; set; }
        /// <summary>Human-readable description of the inventory configuration.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Initial slot limit for inventories created from this configuration.</summary>
        [JsonProperty("initialMaxSlots")]
        public int InitialMaxSlots { get; set; }
        /// <summary>Inventory limit per user for this configuration.</summary>
        [JsonProperty("maxInstancesPerUser")]
        public int MaxInstancesPerUser { get; set; }
        /// <summary>Upgrade slot limit for inventories created from this configuration.</summary>
        [JsonProperty("maxUpgradeSlots")]
        public int MaxUpgradeSlots { get; set; }
        /// <summary>Human-readable name of the inventory configuration.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }
    }

    /// <summary>Request body for creating an inventory for a user.</summary>
    public class ApimodelsCreateInventoryReq
    {
        /// <summary>Inventory configuration code used to create the inventory.</summary>
        [JsonProperty("inventoryConfigurationCode")]
        public string InventoryConfigurationCode { get; set; }
        /// <summary>Unique identifier for the user who will own the new inventory.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Request body for creating an item type.</summary>
    public class ApimodelsCreateItemTypeReq
    {
        /// <summary>Unique name of the item type to create.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
    }

    /// <summary>Response body returned after creating an item type.</summary>
    public class ApimodelsCreateItemTypeResp
    {
        /// <summary>Timestamp when this item type was created.</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Name of the created item type.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Namespace that owns the created item type.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
    }

    /// <summary>Request body for creating a tag.</summary>
    public class ApimodelsCreateTagReq
    {
        /// <summary>Unique name of the tag to create.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Owner scope of the tag. Valid values are `CLIENT` and `SERVER`.</summary>
        [JsonProperty("owner")]
        public ApimodelsCreateTagReqOwner Owner { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelsCreateTagReqOwner
    {
        [EnumMember(Value = "CLIENT")]
        CLIENT,
        [EnumMember(Value = "SERVER")]
        SERVER
    }

    /// <summary>Response body returned after creating a tag.</summary>
    public class ApimodelsCreateTagResp
    {
        /// <summary>Timestamp when this tag was created.</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Name of the created tag.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Namespace that owns the created tag.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Owner scope of the created tag. Valid values are `CLIENT` and `SERVER`.</summary>
        [JsonProperty("owner")]
        public ApimodelsCreateTagRespOwner Owner { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelsCreateTagRespOwner
    {
        [EnumMember(Value = "CLIENT")]
        CLIENT,
        [EnumMember(Value = "SERVER")]
        SERVER
    }

    /// <summary>Request body for deleting an inventory.</summary>
    public class ApimodelsDeleteInventoryReq
    {
        /// <summary>Reason or audit message recorded for the inventory deletion request.</summary>
        [JsonProperty("message")]
        public string Message { get; set; }
    }

    /// <summary>Standard error response returned when an inventory request fails.</summary>
    public class ApimodelsErrorResponse
    {
        /// <summary>Application-specific numeric error code.</summary>
        [JsonProperty("errorCode")]
        public int ErrorCode { get; set; }
        /// <summary>Human-readable error message describing the failure.</summary>
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
    }

    /// <summary>Response body that describes an inventory integration configuration.</summary>
    public class ApimodelsIntegrationConfigurationResp
    {
        /// <summary>Timestamp when this integration configuration was created.</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Unique identifier for the integration configuration.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Item types mapped by this integration configuration.</summary>
        [JsonProperty("itemTypes")]
        public List<string> ItemTypes { get; set; }
        /// <summary>Namespace that owns the integration configuration.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Name of the external service used by the integration configuration.</summary>
        [JsonProperty("serviceName")]
        public string ServiceName { get; set; }
        /// <summary>Current status of the integration configuration.</summary>
        [JsonProperty("status")]
        public ApimodelsIntegrationConfigurationRespStatus Status { get; set; }
        /// <summary>Inventory configuration code that receives items from this integration.</summary>
        [JsonProperty("targetInventoryCode")]
        public string TargetInventoryCode { get; set; }
        /// <summary>Timestamp when the integration configuration was last updated.</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelsIntegrationConfigurationRespStatus
    {
        [EnumMember(Value = "ACTIVE")]
        ACTIVE,
        [EnumMember(Value = "INACTIVE")]
        INACTIVE
    }

    /// <summary>Inventory configuration details included in purchase validation requests.</summary>
    public class ApimodelsInventoryConfig
    {
        /// <summary>Number of inventory slots used by the item in the referenced inventory configuration.</summary>
        [JsonProperty("slotUsed")]
        public int? SlotUsed { get; set; }
    }

    /// <summary>Request body for updating an inventory configuration.</summary>
    public class ApimodelsInventoryConfigurationReq
    {
        /// <summary>Unique code that identifies the inventory configuration.</summary>
        [JsonProperty("code")]
        public string Code { get; set; }
        /// <summary>Human-readable description of the inventory configuration.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Maximum number of slots available when an inventory of this configuration is first created.</summary>
        [JsonProperty("initialMaxSlots")]
        public int InitialMaxSlots { get; set; }
        /// <summary>Maximum number of inventories of this configuration that a single user can own.</summary>
        [JsonProperty("maxInstancesPerUser")]
        public int MaxInstancesPerUser { get; set; }
        /// <summary>Maximum number of additional slots that inventories of this configuration can gain through upgrades.</summary>
        [JsonProperty("maxUpgradeSlots")]
        public int MaxUpgradeSlots { get; set; }
        /// <summary>Human-readable name of the inventory configuration.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }
    }

    /// <summary>Response body that describes an inventory configuration.</summary>
    public class ApimodelsInventoryConfigurationResp
    {
        /// <summary>Unique code that identifies the inventory configuration.</summary>
        [JsonProperty("code")]
        public string Code { get; set; }
        /// <summary>Timestamp when the inventory configuration was created.</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Human-readable description of the inventory configuration.</summary>
        [JsonProperty("description")]
        public string Description { get; set; }
        /// <summary>Unique identifier for the inventory configuration.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Maximum number of slots available when an inventory of this configuration is first created.</summary>
        [JsonProperty("initialMaxSlots")]
        public int InitialMaxSlots { get; set; }
        /// <summary>Maximum number of inventories of this configuration that a single user can own.</summary>
        [JsonProperty("maxInstancesPerUser")]
        public int MaxInstancesPerUser { get; set; }
        /// <summary>Maximum number of additional slots that inventories of this configuration can gain through upgrades.</summary>
        [JsonProperty("maxUpgradeSlots")]
        public int MaxUpgradeSlots { get; set; }
        /// <summary>Human-readable name of the inventory configuration.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Namespace that owns the inventory configuration.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Current status of the inventory configuration.</summary>
        [JsonProperty("status")]
        public ApimodelsInventoryConfigurationRespStatus Status { get; set; }
        /// <summary>Timestamp when the inventory configuration was last updated.</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelsInventoryConfigurationRespStatus
    {
        [EnumMember(Value = "INIT")]
        INIT,
        [EnumMember(Value = "TIED")]
        TIED
    }

    /// <summary>Response body that describes a user's inventory.</summary>
    public class ApimodelsInventoryResp
    {
        /// <summary>Timestamp when the inventory was created.</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Unique identifier for the inventory.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Inventory configuration code used to create the inventory.</summary>
        [JsonProperty("inventoryConfigurationCode")]
        public string InventoryConfigurationCode { get; set; }
        /// <summary>Unique identifier for the inventory configuration associated with the inventory.</summary>
        [JsonProperty("inventoryConfigurationId")]
        public string InventoryConfigurationId { get; set; }
        /// <summary>Maximum number of slots currently available in the inventory.</summary>
        [JsonProperty("maxSlots")]
        public int MaxSlots { get; set; }
        /// <summary>Maximum number of additional slots that the inventory can gain through upgrades.</summary>
        [JsonProperty("maxUpgradeSlots")]
        public int MaxUpgradeSlots { get; set; }
        /// <summary>Namespace that owns the inventory.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Timestamp when the inventory was last updated.</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>Number of inventory slots currently occupied.</summary>
        [JsonProperty("usedCountSlots")]
        public int UsedCountSlots { get; set; }
        /// <summary>Unique identifier for the user who owns the inventory.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Response body that describes an inventory item.</summary>
    public class ApimodelsItemResp
    {
        /// <summary>Timestamp when the inventory item was created.</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Custom attributes stored on the inventory item.</summary>
        [JsonProperty("customAttributes")]
        public Dictionary<string, object> CustomAttributes { get; set; }
        /// <summary>Unique identifier of the platform entitlement backing this inventory item. Omitted when the item is not linked to an entitlement.</summary>
        [JsonProperty("entitlementId")]
        public string? EntitlementId { get; set; }
        /// <summary>Unique identifier for the inventory item.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Unique identifier for the inventory that contains the item.</summary>
        [JsonProperty("inventoryId")]
        public string InventoryId { get; set; }
        /// <summary>Resolved item metadata associated with the inventory item.</summary>
        [JsonProperty("itemInfo")]
        public Dictionary<string, object> ItemInfo { get; set; }
        /// <summary>Namespace that owns the inventory item.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Whether the inventory item is available on the current platform.</summary>
        [JsonProperty("platformAvailable")]
        public bool? PlatformAvailable { get; set; }
        /// <summary>Current quantity stored for the inventory item.</summary>
        [JsonProperty("qty")]
        public int Qty { get; set; }
        /// <summary>Server-managed custom attributes stored on the inventory item.</summary>
        [JsonProperty("serverCustomAttributes")]
        public Dictionary<string, object> ServerCustomAttributes { get; set; }
        /// <summary>Unique identifier for the slot that contains the item.</summary>
        [JsonProperty("slotId")]
        public string SlotId { get; set; }
        /// <summary>Number of slots consumed by the inventory item.</summary>
        [JsonProperty("slotUsed")]
        public int SlotUsed { get; set; }
        /// <summary>Source system that produced the inventory item.</summary>
        [JsonProperty("source")]
        public string Source { get; set; }
        /// <summary>Unique identifier for the source item associated with the inventory item.</summary>
        [JsonProperty("sourceItemId")]
        public string SourceItemId { get; set; }
        /// <summary>Tags assigned to the inventory item.</summary>
        [JsonProperty("tags")]
        public List<string> Tags { get; set; }
        /// <summary>Inventory item type.</summary>
        [JsonProperty("type")]
        public ApimodelsItemRespType Type { get; set; }
        /// <summary>Timestamp when the inventory item was last updated.</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>Unique identifier for the user who owns the inventory item.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelsItemRespType
    {
        [EnumMember(Value = "ITEM")]
        ITEM,
        [EnumMember(Value = "STACKABLE")]
        STACKABLE
    }

    /// <summary>Paginated response containing integration configurations.</summary>
    public class ApimodelsListIntegrationConfigurationsResp
    {
        /// <summary>List of integration configurations in the current result page.</summary>
        [JsonProperty("data")]
        public List<ApimodelsIntegrationConfigurationResp> Data { get; set; }
        [JsonProperty("paging")]
        public ApimodelsPaging Paging { get; set; }
    }

    /// <summary>Paginated response containing inventory configurations.</summary>
    public class ApimodelsListInventoryConfigurationsResp
    {
        /// <summary>List of inventory configurations in the current result page.</summary>
        [JsonProperty("data")]
        public List<ApimodelsInventoryConfigurationResp> Data { get; set; }
        [JsonProperty("paging")]
        public ApimodelsPaging Paging { get; set; }
    }

    /// <summary>Paginated response containing inventories.</summary>
    public class ApimodelsListInventoryResp
    {
        /// <summary>List of inventories in the current result page.</summary>
        [JsonProperty("data")]
        public List<ApimodelsInventoryResp> Data { get; set; }
        [JsonProperty("paging")]
        public ApimodelsPaging Paging { get; set; }
    }

    /// <summary>Paginated response containing inventory items.</summary>
    public class ApimodelsListItemResp
    {
        /// <summary>List of inventory items in the current result page.</summary>
        [JsonProperty("data")]
        public List<ApimodelsItemResp> Data { get; set; }
        [JsonProperty("paging")]
        public ApimodelsPaging Paging { get; set; }
    }

    /// <summary>Paginated response containing item types.</summary>
    public class ApimodelsListItemTypesResp
    {
        /// <summary>List of item types in the current result page.</summary>
        [JsonProperty("data")]
        public List<ApimodelsCreateItemTypeResp> Data { get; set; }
        [JsonProperty("paging")]
        public ApimodelsPaging Paging { get; set; }
    }

    /// <summary>Paginated response containing tags.</summary>
    public class ApimodelsListTagsResp
    {
        /// <summary>List of tags in the current result page.</summary>
        [JsonProperty("data")]
        public List<ApimodelsCreateTagResp> Data { get; set; }
        [JsonProperty("paging")]
        public ApimodelsPaging Paging { get; set; }
    }

    /// <summary>Request body for moving items from one inventory to another.</summary>
    public class ApimodelsMoveItemsReq
    {
        /// <summary>Items to move from the source inventory to the destination inventory.</summary>
        [JsonProperty("items")]
        public List<ApimodelsTradeItem> Items { get; set; }
        /// <summary>Unique identifier for the source inventory that currently contains the items.</summary>
        [JsonProperty("srcInventoryId")]
        public string SrcInventoryId { get; set; }
    }

    /// <summary>Result of moving items between two inventories.</summary>
    public class ApimodelsMoveItemsResp
    {
        /// <summary>Timestamp when the item move was processed.</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Unique identifier of the destination inventory that received the moved items.</summary>
        [JsonProperty("dstInventoryId")]
        public string DstInventoryId { get; set; }
        /// <summary>List of item records created or updated in the destination inventory as part of the move.</summary>
        [JsonProperty("items")]
        public List<ApimodelsTradeItemResp> Items { get; set; }
        /// <summary>Namespace that owns the inventories involved in the move.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Unique identifier for the source inventory.</summary>
        [JsonProperty("srcInventoryId")]
        public string SrcInventoryId { get; set; }
    }

    /// <summary>Pagination links describing how to navigate between result pages.</summary>
    public class ApimodelsPaging
    {
        /// <summary>Link or cursor reference for the first page of results.</summary>
        [JsonProperty("first")]
        public string First { get; set; }
        /// <summary>Link or cursor reference for the last page of results.</summary>
        [JsonProperty("last")]
        public string Last { get; set; }
        /// <summary>Link or cursor reference for the next page of results, if available.</summary>
        [JsonProperty("next")]
        public string Next { get; set; }
        /// <summary>Link or cursor reference for the previous page of results, if available.</summary>
        [JsonProperty("previous")]
        public string Previous { get; set; }
    }

    /// <summary>Individual inventory item to validate during purchase processing.</summary>
    public class ApimodelsPurchaseValidationItemReq
    {
        /// <summary>Number of units bundled with this purchased item.</summary>
        [JsonProperty("bundledQty")]
        public int BundledQty { get; set; }
        /// <summary>Entitlement category that determines how the purchased item is granted.</summary>
        [JsonProperty("entitlementType")]
        public ApimodelsPurchaseValidationItemReqEntitlementType EntitlementType { get; set; }
        [JsonProperty("inventoryConfig")]
        public ApimodelsInventoryConfig InventoryConfig { get; set; }
        /// <summary>Unique identifier for the catalog item being validated.</summary>
        [JsonProperty("itemId")]
        public string ItemId { get; set; }
        /// <summary>Inventory item type expected for the purchased item.</summary>
        [JsonProperty("itemType")]
        public ApimodelsPurchaseValidationItemReqItemType ItemType { get; set; }
        /// <summary>Store SKU associated with the purchased item entitlement.</summary>
        [JsonProperty("sku")]
        public string Sku { get; set; }
        /// <summary>Whether the granted item can stack with existing inventory entries.</summary>
        [JsonProperty("stackable")]
        public bool Stackable { get; set; }
        /// <summary>Number of uses available when the granted item is consumable.</summary>
        [JsonProperty("useCount")]
        public int? UseCount { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelsPurchaseValidationItemReqEntitlementType
    {
        [EnumMember(Value = "ITEM")]
        ITEM,
        [EnumMember(Value = "STACKABLE")]
        STACKABLE
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelsPurchaseValidationItemReqItemType
    {
        [EnumMember(Value = "ITEM")]
        ITEM,
        [EnumMember(Value = "STACKABLE")]
        STACKABLE
    }

    /// <summary>Request payload for validating whether a purchase can be granted into inventory.</summary>
    public class ApimodelsPurchaseValidationReq
    {
        /// <summary>Entitlement category used to evaluate how the purchase should be granted.</summary>
        [JsonProperty("entitlementType")]
        public ApimodelsPurchaseValidationReqEntitlementType? EntitlementType { get; set; }
        [JsonProperty("inventoryConfig")]
        public ApimodelsInventoryConfig? InventoryConfig { get; set; }
        /// <summary>Unique identifier of the catalog item being purchased.</summary>
        [JsonProperty("itemId")]
        public string ItemId { get; set; }
        /// <summary>Inventory item type expected for the purchased entitlement.</summary>
        [JsonProperty("itemType")]
        public ApimodelsPurchaseValidationReqItemType ItemType { get; set; }
        /// <summary>List of individual item grant entries to validate for this purchase.</summary>
        [JsonProperty("items")]
        public List<ApimodelsPurchaseValidationItemReq>? Items { get; set; }
        /// <summary>Quantity requested for the purchase transaction.</summary>
        [JsonProperty("quantity")]
        public int Quantity { get; set; }
        /// <summary>Store SKU associated with the purchase being validated.</summary>
        [JsonProperty("sku")]
        public string Sku { get; set; }
        /// <summary>Whether the purchased item should stack with an existing inventory entry.</summary>
        [JsonProperty("stackable")]
        public bool? Stackable { get; set; }
        /// <summary>Number of uses to assign when the purchased item is consumable.</summary>
        [JsonProperty("useCount")]
        public int? UseCount { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelsPurchaseValidationReqEntitlementType
    {
        [EnumMember(Value = "ITEM")]
        ITEM,
        [EnumMember(Value = "STACKABLE")]
        STACKABLE
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelsPurchaseValidationReqItemType
    {
        [EnumMember(Value = "ITEM")]
        ITEM,
        [EnumMember(Value = "STACKABLE")]
        STACKABLE
    }

    /// <summary>Request payload identifying a specific inventory item to remove from an inventory.</summary>
    public class ApimodelsRemoveInventoryItemReq
    {
        /// <summary>Unique identifier of the slot holding the item to remove.</summary>
        [JsonProperty("slotId")]
        public string SlotId { get; set; }
        /// <summary>Unique identifier of the source item record to remove.</summary>
        [JsonProperty("sourceItemId")]
        public string SourceItemId { get; set; }
    }

    /// <summary>Request payload for saving an item into a user's inventory using an inventory configuration code.</summary>
    public class ApimodelsSaveItemReq
    {
        /// <summary>Custom item attributes supplied by the caller to store on the saved item.</summary>
        [JsonProperty("customAttributes")]
        public Dictionary<string, object> CustomAttributes { get; set; }
        /// <summary>Inventory configuration code identifying which inventory type should receive the saved item.</summary>
        [JsonProperty("inventoryConfigurationCode")]
        public string InventoryConfigurationCode { get; set; }
        /// <summary>Quantity of the item to save.</summary>
        [JsonProperty("qty")]
        public int Qty { get; set; }
        /// <summary>Server-managed custom attributes to persist alongside the saved item.</summary>
        [JsonProperty("serverCustomAttributes")]
        public Dictionary<string, object> ServerCustomAttributes { get; set; }
        /// <summary>Unique identifier of the slot where the item should be stored.</summary>
        [JsonProperty("slotId")]
        public string SlotId { get; set; }
        /// <summary>Number of inventory slots consumed by the saved item.</summary>
        [JsonProperty("slotUsed")]
        public int SlotUsed { get; set; }
        /// <summary>Origin of the item being saved into inventory.</summary>
        [JsonProperty("source")]
        public ApimodelsSaveItemReqSource Source { get; set; }
        /// <summary>Unique identifier of the source item record associated with this save request.</summary>
        [JsonProperty("sourceItemId")]
        public string SourceItemId { get; set; }
        /// <summary>Tags to associate with the saved inventory item.</summary>
        [JsonProperty("tags")]
        public List<string> Tags { get; set; }
        /// <summary>Inventory item type to assign to the saved item.</summary>
        [JsonProperty("type")]
        public ApimodelsSaveItemReqType Type { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelsSaveItemReqSource
    {
        [EnumMember(Value = "ECOMMERCE")]
        ECOMMERCE,
        [EnumMember(Value = "OTHER")]
        OTHER
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelsSaveItemReqType
    {
        [EnumMember(Value = "ITEM")]
        ITEM,
        [EnumMember(Value = "STACKABLE")]
        STACKABLE
    }

    /// <summary>Request payload for saving an item into a specific inventory.</summary>
    public class ApimodelsSaveItemToInventoryReq
    {
        /// <summary>Custom item attributes supplied by the caller to store on the saved item.</summary>
        [JsonProperty("customAttributes")]
        public Dictionary<string, object> CustomAttributes { get; set; }
        /// <summary>Quantity of the item to save into the target inventory.</summary>
        [JsonProperty("qty")]
        public int Qty { get; set; }
        /// <summary>Server-managed custom attributes to persist alongside the saved item.</summary>
        [JsonProperty("serverCustomAttributes")]
        public Dictionary<string, object> ServerCustomAttributes { get; set; }
        /// <summary>Unique identifier of the slot where the item should be stored.</summary>
        [JsonProperty("slotId")]
        public string SlotId { get; set; }
        /// <summary>Number of inventory slots consumed by the saved item.</summary>
        [JsonProperty("slotUsed")]
        public int SlotUsed { get; set; }
        /// <summary>Origin of the item being saved into inventory.</summary>
        [JsonProperty("source")]
        public ApimodelsSaveItemToInventoryReqSource Source { get; set; }
        /// <summary>Unique identifier of the source item record associated with this save request.</summary>
        [JsonProperty("sourceItemId")]
        public string SourceItemId { get; set; }
        /// <summary>Tags to associate with the saved inventory item.</summary>
        [JsonProperty("tags")]
        public List<string> Tags { get; set; }
        /// <summary>Inventory item type to assign to the saved item.</summary>
        [JsonProperty("type")]
        public ApimodelsSaveItemToInventoryReqType Type { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelsSaveItemToInventoryReqSource
    {
        [EnumMember(Value = "ECOMMERCE")]
        ECOMMERCE,
        [EnumMember(Value = "OTHER")]
        OTHER
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelsSaveItemToInventoryReqType
    {
        [EnumMember(Value = "ITEM")]
        ITEM,
        [EnumMember(Value = "STACKABLE")]
        STACKABLE
    }

    /// <summary>Request payload identifying an item and quantity to trade between inventories.</summary>
    public class ApimodelsTradeItem
    {
        /// <summary>Quantity of the item to include in the trade.</summary>
        [JsonProperty("qty")]
        public int Qty { get; set; }
        /// <summary>Unique identifier of the inventory slot holding the item being traded.</summary>
        [JsonProperty("slotId")]
        public string SlotId { get; set; }
        /// <summary>Unique identifier of the source item record included in the trade.</summary>
        [JsonProperty("sourceItemId")]
        public string SourceItemId { get; set; }
    }

    /// <summary>Response payload describing an item entry produced by an inventory trade.</summary>
    public class ApimodelsTradeItemResp
    {
        /// <summary>Unique identifier of the traded inventory item record.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Quantity of the item represented by this trade response entry.</summary>
        [JsonProperty("qty")]
        public int Qty { get; set; }
        /// <summary>Unique identifier of the inventory slot associated with the traded item.</summary>
        [JsonProperty("slotId")]
        public string SlotId { get; set; }
        /// <summary>Unique identifier of the source item record associated with the traded item.</summary>
        [JsonProperty("sourceItemId")]
        public string SourceItemId { get; set; }
    }

    /// <summary>Request payload for updating an integration configuration.</summary>
    public class ApimodelsUpdateIntegrationConfigurationReq
    {
        /// <summary>List of item types that should be mapped to this integration configuration.</summary>
        [JsonProperty("mapItemType")]
        public List<string>? MapItemType { get; set; }
        /// <summary>External service name associated with the integration configuration.</summary>
        [JsonProperty("serviceName")]
        public string ServiceName { get; set; }
        /// <summary>Inventory configuration code that items from this integration should be routed into.</summary>
        [JsonProperty("targetInventoryCode")]
        public string TargetInventoryCode { get; set; }
    }

    /// <summary>Request payload for updating inventory capacity settings.</summary>
    public class ApimodelsUpdateInventoryReq
    {
        /// <summary>Number of additional item slots to add to the inventory capacity.</summary>
        [JsonProperty("incMaxSlots")]
        public int IncMaxSlots { get; set; }
    }

    /// <summary>Request payload for updating a specific inventory item entry.</summary>
    public class ApimodelsUpdateItemReq
    {
        /// <summary>Custom item attributes supplied by the caller to update on the inventory item.</summary>
        [JsonProperty("customAttributes")]
        public Dictionary<string, object> CustomAttributes { get; set; }
        /// <summary>Unique identifier of the slot containing the item to update.</summary>
        [JsonProperty("slotId")]
        public string SlotId { get; set; }
        /// <summary>Unique identifier of the source item record to update.</summary>
        [JsonProperty("sourceItemId")]
        public string SourceItemId { get; set; }
        /// <summary>Tags to apply to the updated inventory item.</summary>
        [JsonProperty("tags")]
        public List<string> Tags { get; set; }
    }

    /// <summary>Response payload describing the result of an inventory item update attempt.</summary>
    public class ApimodelsUpdateItemResp
    {
        [JsonProperty("errorDetails")]
        public ApimodelsErrorResponse? ErrorDetails { get; set; }
        /// <summary>Unique identifier of the slot for the item that was updated.</summary>
        [JsonProperty("slotId")]
        public string SlotId { get; set; }
        /// <summary>Unique identifier of the source item record for the item that was updated.</summary>
        [JsonProperty("sourceItemId")]
        public string SourceItemId { get; set; }
        /// <summary>Whether the requested inventory item update completed successfully.</summary>
        [JsonProperty("success")]
        public bool Success { get; set; }
    }

    /// <summary>Request payload for updating the status of an integration configuration.</summary>
    public class ApimodelsUpdateStatusIntegrationConfigurationReq
    {
        /// <summary>Target status to assign to the integration configuration.</summary>
        [JsonProperty("status")]
        public ApimodelsUpdateStatusIntegrationConfigurationReqStatus Status { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelsUpdateStatusIntegrationConfigurationReqStatus
    {
        [EnumMember(Value = "INIT")]
        INIT,
        [EnumMember(Value = "TIED")]
        TIED
    }

}