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
using PlatformModels = AccelByte.SDK.Services.Platform.Models;

namespace AccelByte.SDK.Services.Platform
{




    // ItemsGetByAppIdRequest — Retrieves an item by its app ID
    // GET /platform/public/namespaces/{namespace}/items/byAppId
    public class ItemsGetByAppIdRequest
    {
        // Required
        public string AppId { get; }

        // Optional
        public string Namespace { get; set; }
        public string Language { get; set; }
        public string Region { get; set; }
        public string StoreId { get; set; }

        public ItemsGetByAppIdRequest(string appId)
        {
            AppId = appId;
        }
    }

    // ItemsListRequest — Queries store items by criteria
    // GET /platform/public/namespaces/{namespace}/items/byCriteria
    public class ItemsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string AppType { get; set; }
        public bool? AutoCalcEstimatedPrice { get; set; }
        public string BaseAppId { get; set; }
        public string CategoryPath { get; set; }
        public string Features { get; set; }
        public bool? IncludeSubCategoryItem { get; set; }
        public string ItemType { get; set; }
        public string Language { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public string Region { get; set; }
        public List<string> SortBy { get; set; }
        public string StoreId { get; set; }
        public string Tags { get; set; }

        public ItemsListRequest()
        {
        }
    }

    // ItemsGetBySkuRequest — Retrieves an item by its SKU
    // GET /platform/public/namespaces/{namespace}/items/bySku
    public class ItemsGetBySkuRequest
    {
        // Required
        public string Sku { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? AutoCalcEstimatedPrice { get; set; }
        public string Language { get; set; }
        public string Region { get; set; }
        public string StoreId { get; set; }

        public ItemsGetBySkuRequest(string sku)
        {
            Sku = sku;
        }
    }

    // ItemsGetEstimatedPriceRequest — Retrieves estimated prices for items
    // GET /platform/public/namespaces/{namespace}/items/estimatedPrice
    public class ItemsGetEstimatedPriceRequest
    {
        // Required
        public string ItemIds { get; }

        // Optional
        public string Namespace { get; set; }
        public string Region { get; set; }
        public string StoreId { get; set; }

        public ItemsGetEstimatedPriceRequest(string itemIds)
        {
            ItemIds = itemIds;
        }
    }

    // ItemsListLocaleRequest — Retrieves locale-specific item details in bulk
    // GET /platform/public/namespaces/{namespace}/items/locale/byIds
    public class ItemsListLocaleRequest
    {
        // Required
        public string ItemIds { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? AutoCalcEstimatedPrice { get; set; }
        public string Language { get; set; }
        public string Region { get; set; }
        public string StoreId { get; set; }

        public ItemsListLocaleRequest(string itemIds)
        {
            ItemIds = itemIds;
        }
    }

    // ItemsValidatePurchaseConditionRequest — Validates whether a user meets the purchase conditions for items
    // POST /platform/public/namespaces/{namespace}/items/purchase/conditions/validate
    public class ItemsValidatePurchaseConditionRequest
    {
        // Required
        public PlatformModels.ItemPurchaseConditionValidateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public ItemsValidatePurchaseConditionRequest(PlatformModels.ItemPurchaseConditionValidateRequest body)
        {
            Body = body;
        }
    }

    // ItemsSearchRequest — Searches store items by keyword
    // GET /platform/public/namespaces/{namespace}/items/search
    public class ItemsSearchRequest
    {
        // Required
        public string Keyword { get; }
        public string Language { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? AutoCalcEstimatedPrice { get; set; }
        public string ItemType { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public string Region { get; set; }
        public string StoreId { get; set; }

        public ItemsSearchRequest(string keyword, string language)
        {
            Keyword = keyword;
            Language = language;
        }
    }

    // ItemsGetAppRequest — Retrieves an app item with locale-specific details
    // GET /platform/public/namespaces/{namespace}/items/{itemId}/app/locale
    public class ItemsGetAppRequest
    {
        // Required
        public string ItemId { get; }

        // Optional
        public string Namespace { get; set; }
        public string Language { get; set; }
        public string Region { get; set; }
        public string StoreId { get; set; }

        public ItemsGetAppRequest(string itemId)
        {
            ItemId = itemId;
        }
    }

    // ItemsGetDynamicDataRequest — Retrieves dynamic data for an item
    // GET /platform/public/namespaces/{namespace}/items/{itemId}/dynamic
    public class ItemsGetDynamicDataRequest
    {
        // Required
        public string ItemId { get; }

        // Optional
        public string Namespace { get; set; }

        public ItemsGetDynamicDataRequest(string itemId)
        {
            ItemId = itemId;
        }
    }

    // ItemsGetRequest — Retrieves an item with locale-specific details
    // GET /platform/public/namespaces/{namespace}/items/{itemId}/locale
    public class ItemsGetRequest
    {
        // Required
        public string ItemId { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? AutoCalcEstimatedPrice { get; set; }
        public string Language { get; set; }
        public bool? PopulateBundle { get; set; }
        public string Region { get; set; }
        public string StoreId { get; set; }

        public ItemsGetRequest(string itemId)
        {
            ItemId = itemId;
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

        /// <summary>Retrieves an item by its app ID</summary>
        /// <remarks>
        /// <para>Retrieves an item by its application ID. Users with PREVIEW or SANDBOX permissions can view draft store items.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>language: Language code for localizing item text.</description></item>
        /// <item><description>region: Region code for applying regional pricing.</description></item>
        /// <item><description>storeId: Store to query. Defaults to the published store.</description></item>
        /// <item><description>appId: Application ID to look up.</description></item>
        /// </list>
        /// </remarks>
        // GetByAppId — Retrieves an item by its app ID
        // GET /platform/public/namespaces/{namespace}/items/byAppId
        public async Task<PlatformModels.ItemInfo> GetByAppIdAsync(
            ItemsGetByAppIdRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/items/byAppId")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("appId", req.AppId)
                .WithQueryParamOptional("language", req.Language)
                .WithQueryParamOptional("region", req.Region)
                .WithQueryParamOptional("storeId", req.StoreId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.ItemInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Queries store items by criteria</summary>
        /// <remarks>
        /// <para>Queries items within a store by criteria. Falls back to the default region item if the requested region has no match. Users with PREVIEW or SANDBOX permissions can view draft store items. Returns paginated results using offset and limit.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>appType: Filters items by application type (e.g., GAME, DLC, SOFTWARE).</description></item>
        /// <item><description>autoCalcEstimatedPrice: When true, includes estimated price calculation for items.</description></item>
        /// <item><description>baseAppId: Filters items by base application ID.</description></item>
        /// <item><description>categoryPath: Catalog category path to filter items by. Must match the full path exactly.</description></item>
        /// <item><description>features: Item features to filter by, comma-separated.</description></item>
        /// <item><description>includeSubCategoryItem: When true, returns all items under the specified category path and its subcategories. Defaults to false. Only applies when filtering by category path.</description></item>
        /// <item><description>itemType: Filters items by item type (e.g., APP, COINS, INGAMEITEM, BUNDLE, CODE, SUBSCRIPTION).</description></item>
        /// <item><description>language: Language code for localizing item text.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>region: Region code for applying regional pricing.</description></item>
        /// <item><description>sortBy: Default is name:asc,displayOrder:asc, allow values: [name, name:asc, name:desc, createdAt, createdAt:asc, createdAt:desc, updatedAt, updatedAt:asc, updatedAt:desc, displayOrder, displayOrder:asc, displayOrder:desc],and support sort group, eg: sortBy=name:asc,createdAt:desc. Make sure to always use more than one sort if the first sort is not an unique value for example, if you wish to sort by displayOrder, make sure to include other sort such as name or createdAt after the first sort, eg: displayOrder:asc,name:asc</description></item>
        /// <item><description>storeId: Store to query. Defaults to the published store.</description></item>
        /// <item><description>tags: Tags to filter by, comma-separated.</description></item>
        /// </list>
        /// </remarks>
        // List — Queries store items by criteria
        // GET /platform/public/namespaces/{namespace}/items/byCriteria
        public async Task<PlatformModels.ItemPagingSlicedResult> ListAsync(
            ItemsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/items/byCriteria")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("appType", req.AppType)
                .WithQueryParamOptional("autoCalcEstimatedPrice", req.AutoCalcEstimatedPrice?.ToString().ToLower())
                .WithQueryParamOptional("baseAppId", req.BaseAppId)
                .WithQueryParamOptional("categoryPath", req.CategoryPath)
                .WithQueryParamOptional("features", req.Features)
                .WithQueryParamOptional("includeSubCategoryItem", req.IncludeSubCategoryItem?.ToString().ToLower())
                .WithQueryParamOptional("itemType", req.ItemType)
                .WithQueryParamOptional("language", req.Language)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("region", req.Region)
                .WithQueryParamOptional("sortBy", req.SortBy)
                .WithQueryParamOptional("storeId", req.StoreId)
                .WithQueryParamOptional("tags", req.Tags)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.ItemPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves an item by its SKU</summary>
        /// <remarks>
        /// <para>Retrieves an item by its SKU. Users with PREVIEW or SANDBOX permissions can view draft store items.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>autoCalcEstimatedPrice: When true, includes estimated price calculation for the item.</description></item>
        /// <item><description>language: Language code for localizing item text.</description></item>
        /// <item><description>region: Region code for applying regional pricing.</description></item>
        /// <item><description>storeId: Store to query. Defaults to the published store.</description></item>
        /// <item><description>sku: Item SKU to look up.</description></item>
        /// </list>
        /// </remarks>
        // GetBySku — Retrieves an item by its SKU
        // GET /platform/public/namespaces/{namespace}/items/bySku
        public async Task<PlatformModels.ItemInfo> GetBySkuAsync(
            ItemsGetBySkuRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/items/bySku")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("sku", req.Sku)
                .WithQueryParamOptional("autoCalcEstimatedPrice", req.AutoCalcEstimatedPrice?.ToString().ToLower())
                .WithQueryParamOptional("language", req.Language)
                .WithQueryParamOptional("region", req.Region)
                .WithQueryParamOptional("storeId", req.StoreId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.ItemInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves estimated prices for items</summary>
        /// <remarks>
        /// <para>Retrieves estimated prices for one or more items.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>region: Region code for applying regional pricing.</description></item>
        /// <item><description>storeId: Use published store id by default</description></item>
        /// <item><description>itemIds: Commas separated item ids</description></item>
        /// </list>
        /// </remarks>
        // GetEstimatedPrice — Retrieves estimated prices for items
        // GET /platform/public/namespaces/{namespace}/items/estimatedPrice
        public async Task<List<PlatformModels.EstimatedPriceInfo>> GetEstimatedPriceAsync(
            ItemsGetEstimatedPriceRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/items/estimatedPrice")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("itemIds", req.ItemIds)
                .WithQueryParamOptional("region", req.Region)
                .WithQueryParamOptional("storeId", req.StoreId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.EstimatedPriceInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves locale-specific item details in bulk</summary>
        /// <remarks>
        /// <para>Retrieves locale-specific details for multiple items. Falls back to the default region item if the requested region has no match. Users with PREVIEW or SANDBOX permissions can view draft store items.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>autoCalcEstimatedPrice: When true, includes estimated price calculation for items.</description></item>
        /// <item><description>language: Language code for localizing item text.</description></item>
        /// <item><description>region: Region code for applying regional pricing.</description></item>
        /// <item><description>storeId: Store to query. Defaults to the published store.</description></item>
        /// <item><description>itemIds: Commas separated item ids</description></item>
        /// </list>
        /// </remarks>
        // ListLocale — Retrieves locale-specific item details in bulk
        // GET /platform/public/namespaces/{namespace}/items/locale/byIds
        public async Task<List<PlatformModels.ItemInfo>> ListLocaleAsync(
            ItemsListLocaleRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/items/locale/byIds")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("itemIds", req.ItemIds)
                .WithQueryParamOptional("autoCalcEstimatedPrice", req.AutoCalcEstimatedPrice?.ToString().ToLower())
                .WithQueryParamOptional("language", req.Language)
                .WithQueryParamOptional("region", req.Region)
                .WithQueryParamOptional("storeId", req.StoreId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.ItemInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Validates whether a user meets the purchase conditions for items</summary>
        /// <remarks>
        /// <para>Validates whether a user meets the purchase conditions for the specified items.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ValidatePurchaseCondition — Validates whether a user meets the purchase conditions for items
        // POST /platform/public/namespaces/{namespace}/items/purchase/conditions/validate
        public async Task<List<PlatformModels.ItemPurchaseConditionValidateResult>> ValidatePurchaseConditionAsync(
            ItemsValidatePurchaseConditionRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/items/purchase/conditions/validate")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.ItemPurchaseConditionValidateResult>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Searches store items by keyword</summary>
        /// <remarks>
        /// <para>Searches items by keyword across title, description, and long description. Results are language-constrained and fall back to the default region if the requested region has no match. Users with PREVIEW or SANDBOX permissions can view draft store items. Returns paginated results using offset and limit.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>autoCalcEstimatedPrice: When true, includes estimated price calculation for items.</description></item>
        /// <item><description>itemType: Filters results by item type (e.g., APP, COINS, INGAMEITEM).</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>region: Region code for applying regional pricing and filtering.</description></item>
        /// <item><description>storeId: Store to search. Defaults to the published store.</description></item>
        /// <item><description>keyword: Keyword to search for across item title, description, and long description.</description></item>
        /// <item><description>language: Language code for localizing item text and constraining keyword search.</description></item>
        /// </list>
        /// </remarks>
        // Search — Searches store items by keyword
        // GET /platform/public/namespaces/{namespace}/items/search
        public async Task<PlatformModels.ItemPagingSlicedResult> SearchAsync(
            ItemsSearchRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/items/search")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("keyword", req.Keyword)
                .WithQueryParam("language", req.Language)
                .WithQueryParamOptional("autoCalcEstimatedPrice", req.AutoCalcEstimatedPrice?.ToString().ToLower())
                .WithQueryParamOptional("itemType", req.ItemType)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("region", req.Region)
                .WithQueryParamOptional("storeId", req.StoreId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.ItemPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves an app item with locale-specific details</summary>
        /// <remarks>
        /// <para>Retrieves an app item with locale-specific details. Falls back to the default region if the requested region has no match. Users with PREVIEW or SANDBOX permissions can view draft store apps.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>itemId: Item identifier.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>language: Language code for localizing item text.</description></item>
        /// <item><description>region: Region code for applying regional pricing.</description></item>
        /// <item><description>storeId: Store to query. Defaults to the published store.</description></item>
        /// </list>
        /// </remarks>
        // GetApp — Retrieves an app item with locale-specific details
        // GET /platform/public/namespaces/{namespace}/items/{itemId}/app/locale
        public async Task<PlatformModels.AppInfo> GetAppAsync(
            ItemsGetAppRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/items/{itemId}/app/locale")
                .WithPathParam("itemId", req.ItemId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                
                .WithQueryParamOptional("language", req.Language)
                .WithQueryParamOptional("region", req.Region)
                .WithQueryParamOptional("storeId", req.StoreId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.AppInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves dynamic data for an item</summary>
        /// <remarks>
        /// <para>Get item dynamic data for a published item. Other detail info: Returns: item dynamic data</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>itemId: Item identifier.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetDynamicData — Retrieves dynamic data for an item
        // GET /platform/public/namespaces/{namespace}/items/{itemId}/dynamic
        public async Task<PlatformModels.ItemDynamicDataInfo> GetDynamicDataAsync(
            ItemsGetDynamicDataRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/items/{itemId}/dynamic")
                .WithPathParam("itemId", req.ItemId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.ItemDynamicDataInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves an item with locale-specific details</summary>
        /// <remarks>
        /// <para>Retrieves an item with locale-specific details. Falls back to the default region if the requested region has no match. Users with PREVIEW or SANDBOX permissions can view draft store items.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>itemId: Item identifier.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>autoCalcEstimatedPrice: When true, calculates and includes the estimated price in the response.</description></item>
        /// <item><description>language: Language code for localizing item text.</description></item>
        /// <item><description>populateBundle: Whether populate bundled items if it's a bundle</description></item>
        /// <item><description>region: Region code for applying regional pricing.</description></item>
        /// <item><description>storeId: Store to query. Defaults to the published store.</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves an item with locale-specific details
        // GET /platform/public/namespaces/{namespace}/items/{itemId}/locale
        public async Task<PlatformModels.PopulatedItemInfo> GetAsync(
            ItemsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/items/{itemId}/locale")
                .WithPathParam("itemId", req.ItemId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("autoCalcEstimatedPrice", req.AutoCalcEstimatedPrice?.ToString().ToLower())
                .WithQueryParamOptional("language", req.Language)
                .WithQueryParamOptional("populateBundle", req.PopulateBundle?.ToString().ToLower())
                .WithQueryParamOptional("region", req.Region)
                .WithQueryParamOptional("storeId", req.StoreId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PopulatedItemInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminItemsListTypeConfigRequest — Lists all item type configurations
    // GET /platform/admin/items/configs
    public class AdminItemsListTypeConfigRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminItemsListTypeConfigRequest()
        {
        }
    }

    // AdminItemsCreateTypeConfigRequest — Creates an item type configuration
    // POST /platform/admin/items/configs
    public class AdminItemsCreateTypeConfigRequest
    {
        // Required
        public PlatformModels.ItemTypeConfigCreate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminItemsCreateTypeConfigRequest(PlatformModels.ItemTypeConfigCreate body)
        {
            Body = body;
        }
    }

    // AdminItemsSearchTypeConfigRequest — Searches for an item type configuration by item type and class
    // GET /platform/admin/items/configs/search
    public class AdminItemsSearchTypeConfigRequest
    {
        // Required
        public string ItemType { get; }

        // Optional
        public string Namespace { get; set; }
        public string Clazz { get; set; }

        public AdminItemsSearchTypeConfigRequest(string itemType)
        {
            ItemType = itemType;
        }
    }

    // AdminItemsGetTypeConfigRequest — Retrieves an item type configuration by ID
    // GET /platform/admin/items/configs/{id}
    public class AdminItemsGetTypeConfigRequest
    {
        // Required
        public string Id { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminItemsGetTypeConfigRequest(string id)
        {
            Id = id;
        }
    }

    // AdminItemsUpdateTypeConfigRequest — Updates an item type configuration
    // PUT /platform/admin/items/configs/{id}
    public class AdminItemsUpdateTypeConfigRequest
    {
        // Required
        public string Id { get; }
        public PlatformModels.ItemTypeConfigUpdate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminItemsUpdateTypeConfigRequest(string id, PlatformModels.ItemTypeConfigUpdate body)
        {
            Id = id;
            Body = body;
        }
    }

    // AdminItemsDeleteTypeConfigRequest — Deletes an item type configuration permanently
    // DELETE /platform/admin/items/configs/{id}
    public class AdminItemsDeleteTypeConfigRequest
    {
        // Required
        public string Id { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminItemsDeleteTypeConfigRequest(string id)
        {
            Id = id;
        }
    }

    // AdminItemsSyncInGameRequest — Syncs an in-game item
    // PUT /platform/admin/namespaces/{namespace}/items
    public class AdminItemsSyncInGameRequest
    {
        // Required
        public string StoreId { get; }
        public PlatformModels.InGameItemSync Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminItemsSyncInGameRequest(string storeId, PlatformModels.InGameItemSync body)
        {
            StoreId = storeId;
            Body = body;
        }
    }

    // AdminItemsCreateRequest — Creates an item in the store
    // POST /platform/admin/namespaces/{namespace}/items
    public class AdminItemsCreateRequest
    {
        // Required
        public string StoreId { get; }
        public PlatformModels.ItemCreate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminItemsCreateRequest(string storeId, PlatformModels.ItemCreate body)
        {
            StoreId = storeId;
            Body = body;
        }
    }

    // AdminItemsGetByAppIdRequest — Retrieves an item by its application identifier
    // GET /platform/admin/namespaces/{namespace}/items/byAppId
    public class AdminItemsGetByAppIdRequest
    {
        // Required
        public string AppId { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? ActiveOnly { get; set; }
        public string StoreId { get; set; }

        public AdminItemsGetByAppIdRequest(string appId)
        {
            AppId = appId;
        }
    }

    // AdminItemsListV1Request — Queries items by criteria within a store
    // GET /platform/admin/namespaces/{namespace}/items/byCriteria
    public class AdminItemsListV1Request
    {
        // Optional
        public string Namespace { get; set; }
        public bool? ActiveOnly { get; set; }
        public string AppType { get; set; }
        public string AvailableDate { get; set; }
        public string BaseAppId { get; set; }
        public string CategoryPath { get; set; }
        public string Features { get; set; }
        public bool? IncludeSubCategoryItem { get; set; }
        public string ItemType { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public string Region { get; set; }
        public List<string> SortBy { get; set; }
        public string StoreId { get; set; }
        public string Tags { get; set; }
        public string TargetNamespace { get; set; }

        public AdminItemsListV1Request()
        {
        }
    }

    // AdminItemsListBasicByFeaturesRequest — Lists basic items filtered by features
    // GET /platform/admin/namespaces/{namespace}/items/byFeatures/basic
    public class AdminItemsListBasicByFeaturesRequest
    {
        // Optional
        public string Namespace { get; set; }
        public bool? ActiveOnly { get; set; }
        public List<string> Features { get; set; }

        public AdminItemsListBasicByFeaturesRequest()
        {
        }
    }

    // AdminItemsListByUserIdRequest — Retrieves items by their identifiers
    // GET /platform/admin/namespaces/{namespace}/items/byIds
    public class AdminItemsListByUserIdRequest
    {
        // Required
        public string ItemIds { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? ActiveOnly { get; set; }
        public string StoreId { get; set; }

        public AdminItemsListByUserIdRequest(string itemIds)
        {
            ItemIds = itemIds;
        }
    }

    // AdminItemsGetBySkuRequest — Retrieves an item by its SKU
    // GET /platform/admin/namespaces/{namespace}/items/bySku
    public class AdminItemsGetBySkuRequest
    {
        // Required
        public string Sku { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? ActiveOnly { get; set; }
        public string StoreId { get; set; }

        public AdminItemsGetBySkuRequest(string sku)
        {
            Sku = sku;
        }
    }

    // AdminItemsGetLocaleBySkuRequest — Retrieves an item by SKU with locale-specific content
    // GET /platform/admin/namespaces/{namespace}/items/bySku/locale
    public class AdminItemsGetLocaleBySkuRequest
    {
        // Required
        public string Sku { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? ActiveOnly { get; set; }
        public string Language { get; set; }
        public bool? PopulateBundle { get; set; }
        public string Region { get; set; }
        public string StoreId { get; set; }

        public AdminItemsGetLocaleBySkuRequest(string sku)
        {
            Sku = sku;
        }
    }

    // AdminItemsGetEstimatedPriceRequest — Retrieves estimated prices for flexible pricing bundle items
    // GET /platform/admin/namespaces/{namespace}/items/estimatedPrice
    public class AdminItemsGetEstimatedPriceRequest
    {
        // Required
        public string ItemIds { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public string Platform { get; set; }
        public string Region { get; set; }
        public string StoreId { get; set; }

        public AdminItemsGetEstimatedPriceRequest(string itemIds, string userId)
        {
            ItemIds = itemIds;
            UserId = userId;
        }
    }

    // AdminItemsGetIdBySkuRequest — Retrieves an item identifier by SKU
    // GET /platform/admin/namespaces/{namespace}/items/itemId/bySku
    public class AdminItemsGetIdBySkuRequest
    {
        // Required
        public string Sku { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? ActiveOnly { get; set; }
        public string StoreId { get; set; }

        public AdminItemsGetIdBySkuRequest(string sku)
        {
            Sku = sku;
        }
    }

    // AdminItemsListIdBySkusRequest — Retrieves item IDs for a list of SKUs within a store
    // GET /platform/admin/namespaces/{namespace}/items/itemId/bySkus
    public class AdminItemsListIdBySkusRequest
    {
        // Optional
        public string Namespace { get; set; }
        public List<string> Sku { get; set; }
        public string StoreId { get; set; }

        public AdminItemsListIdBySkusRequest()
        {
        }
    }

    // AdminItemsListLocaleRequest — Retrieves multiple items with localized content for a specific language and region
    // GET /platform/admin/namespaces/{namespace}/items/locale/byIds
    public class AdminItemsListLocaleRequest
    {
        // Required
        public string ItemIds { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? ActiveOnly { get; set; }
        public string Language { get; set; }
        public string Region { get; set; }
        public string StoreId { get; set; }

        public AdminItemsListLocaleRequest(string itemIds)
        {
            ItemIds = itemIds;
        }
    }

    // AdminItemsListPredicateTypesRequest — Retrieves available predicate types for items
    // GET /platform/admin/namespaces/{namespace}/items/predicate/types
    public class AdminItemsListPredicateTypesRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminItemsListPredicateTypesRequest()
        {
        }
    }

    // AdminItemsValidatePurchaseConditionRequest — Validates purchase conditions for a user
    // POST /platform/admin/namespaces/{namespace}/items/purchase/conditions/validate
    public class AdminItemsValidatePurchaseConditionRequest
    {
        // Required
        public string UserId { get; }
        public PlatformModels.ItemPurchaseConditionValidateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }
        public string Platform { get; set; }

        public AdminItemsValidatePurchaseConditionRequest(string userId, PlatformModels.ItemPurchaseConditionValidateRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminItemsBulkUpdateRegionDataRequest — Updates region data for items in bulk
    // PUT /platform/admin/namespaces/{namespace}/items/regiondata
    public class AdminItemsBulkUpdateRegionDataRequest
    {
        // Required
        public string StoreId { get; }
        public PlatformModels.BulkRegionDataChangeRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminItemsBulkUpdateRegionDataRequest(string storeId, PlatformModels.BulkRegionDataChangeRequest body)
        {
            StoreId = storeId;
            Body = body;
        }
    }

    // AdminItemsSearchRequest — Searches items by keyword
    // GET /platform/admin/namespaces/{namespace}/items/search
    public class AdminItemsSearchRequest
    {
        // Required
        public string Keyword { get; }
        public string Language { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? ActiveOnly { get; set; }
        public string ItemType { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public string SortBy { get; set; }
        public string StoreId { get; set; }

        public AdminItemsSearchRequest(string keyword, string language)
        {
            Keyword = keyword;
            Language = language;
        }
    }

    // AdminItemsListUncategorizedRequest — Queries uncategorized items in a store
    // GET /platform/admin/namespaces/{namespace}/items/uncategorized
    public class AdminItemsListUncategorizedRequest
    {
        // Optional
        public string Namespace { get; set; }
        public bool? ActiveOnly { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public List<string> SortBy { get; set; }
        public string StoreId { get; set; }

        public AdminItemsListUncategorizedRequest()
        {
        }
    }

    // AdminItemsGetRequest — Retrieves an item by identifier
    // GET /platform/admin/namespaces/{namespace}/items/{itemId}
    public class AdminItemsGetRequest
    {
        // Required
        public string ItemId { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? ActiveOnly { get; set; }
        public string StoreId { get; set; }

        public AdminItemsGetRequest(string itemId)
        {
            ItemId = itemId;
        }
    }

    // AdminItemsUpdateRequest — Updates an item in the store
    // PUT /platform/admin/namespaces/{namespace}/items/{itemId}
    public class AdminItemsUpdateRequest
    {
        // Required
        public string ItemId { get; }
        public string StoreId { get; }
        public PlatformModels.ItemUpdate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminItemsUpdateRequest(string itemId, string storeId, PlatformModels.ItemUpdate body)
        {
            ItemId = itemId;
            StoreId = storeId;
            Body = body;
        }
    }

    // AdminItemsDeleteRequest — Deletes an item permanently
    // DELETE /platform/admin/namespaces/{namespace}/items/{itemId}
    public class AdminItemsDeleteRequest
    {
        // Required
        public string ItemId { get; }

        // Optional
        public string Namespace { get; set; }
        public List<string> FeaturesToCheck { get; set; }
        public bool? Force { get; set; }
        public string StoreId { get; set; }

        public AdminItemsDeleteRequest(string itemId)
        {
            ItemId = itemId;
        }
    }

    // AdminItemsAcquireRequest — Acquires a published item and decrements its available sale count
    // PUT /platform/admin/namespaces/{namespace}/items/{itemId}/acquire
    public class AdminItemsAcquireRequest
    {
        // Required
        public string ItemId { get; }
        public PlatformModels.ItemAcquireRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminItemsAcquireRequest(string itemId, PlatformModels.ItemAcquireRequest body)
        {
            ItemId = itemId;
            Body = body;
        }
    }

    // AdminItemsGetAppRequest — Retrieves app info for an item
    // GET /platform/admin/namespaces/{namespace}/items/{itemId}/app
    public class AdminItemsGetAppRequest
    {
        // Required
        public string ItemId { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? ActiveOnly { get; set; }
        public string StoreId { get; set; }

        public AdminItemsGetAppRequest(string itemId)
        {
            ItemId = itemId;
        }
    }

    // AdminItemsUpdateAppRequest — Updates app properties for an item
    // PUT /platform/admin/namespaces/{namespace}/items/{itemId}/app
    public class AdminItemsUpdateAppRequest
    {
        // Required
        public string ItemId { get; }
        public string StoreId { get; }
        public PlatformModels.AppUpdate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminItemsUpdateAppRequest(string itemId, string storeId, PlatformModels.AppUpdate body)
        {
            ItemId = itemId;
            StoreId = storeId;
            Body = body;
        }
    }

    // AdminItemsDisableRequest — Disables an item in the store
    // PUT /platform/admin/namespaces/{namespace}/items/{itemId}/disable
    public class AdminItemsDisableRequest
    {
        // Required
        public string ItemId { get; }
        public string StoreId { get; }
        public PlatformModels.ChangeStatusItemRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminItemsDisableRequest(string itemId, string storeId, PlatformModels.ChangeStatusItemRequest body)
        {
            ItemId = itemId;
            StoreId = storeId;
            Body = body;
        }
    }

    // AdminItemsGetDynamicDataRequest — Retrieves dynamic data for a published item
    // GET /platform/admin/namespaces/{namespace}/items/{itemId}/dynamic
    public class AdminItemsGetDynamicDataRequest
    {
        // Required
        public string ItemId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminItemsGetDynamicDataRequest(string itemId)
        {
            ItemId = itemId;
        }
    }

    // AdminItemsEnableRequest — Enables an item in the store
    // PUT /platform/admin/namespaces/{namespace}/items/{itemId}/enable
    public class AdminItemsEnableRequest
    {
        // Required
        public string ItemId { get; }
        public string StoreId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminItemsEnableRequest(string itemId, string storeId)
        {
            ItemId = itemId;
            StoreId = storeId;
        }
    }

    // AdminItemsAddFeatureRequest — Adds a feature tag to an item
    // PUT /platform/admin/namespaces/{namespace}/items/{itemId}/features/{feature}
    public class AdminItemsAddFeatureRequest
    {
        // Required
        public string Feature { get; }
        public string ItemId { get; }
        public string StoreId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminItemsAddFeatureRequest(string feature, string itemId, string storeId)
        {
            Feature = feature;
            ItemId = itemId;
            StoreId = storeId;
        }
    }

    // AdminItemsRemoveFeatureRequest — Removes a feature tag from an item
    // DELETE /platform/admin/namespaces/{namespace}/items/{itemId}/features/{feature}
    public class AdminItemsRemoveFeatureRequest
    {
        // Required
        public string Feature { get; }
        public string ItemId { get; }
        public string StoreId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminItemsRemoveFeatureRequest(string feature, string itemId, string storeId)
        {
            Feature = feature;
            ItemId = itemId;
            StoreId = storeId;
        }
    }

    // AdminItemsGetLocaleRequest — Retrieves an item in the specified locale
    // GET /platform/admin/namespaces/{namespace}/items/{itemId}/locale
    public class AdminItemsGetLocaleRequest
    {
        // Required
        public string ItemId { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? ActiveOnly { get; set; }
        public string Language { get; set; }
        public bool? PopulateBundle { get; set; }
        public string Region { get; set; }
        public string StoreId { get; set; }

        public AdminItemsGetLocaleRequest(string itemId)
        {
            ItemId = itemId;
        }
    }

    // AdminItemsUpdatePurchaseConditionRequest — Updates the purchase condition for an item
    // PUT /platform/admin/namespaces/{namespace}/items/{itemId}/purchase/condition
    public class AdminItemsUpdatePurchaseConditionRequest
    {
        // Required
        public string ItemId { get; }
        public string StoreId { get; }
        public PlatformModels.PurchaseConditionUpdate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminItemsUpdatePurchaseConditionRequest(string itemId, string storeId, PlatformModels.PurchaseConditionUpdate body)
        {
            ItemId = itemId;
            StoreId = storeId;
            Body = body;
        }
    }

    // AdminItemsListReferencesRequest — Retrieves references for an item
    // GET /platform/admin/namespaces/{namespace}/items/{itemId}/references
    public class AdminItemsListReferencesRequest
    {
        // Required
        public string ItemId { get; }

        // Optional
        public string Namespace { get; set; }
        public List<string> FeaturesToCheck { get; set; }
        public string StoreId { get; set; }

        public AdminItemsListReferencesRequest(string itemId)
        {
            ItemId = itemId;
        }
    }

    // AdminItemsReturnRequest — Returns a purchased item and increments its available sale count
    // PUT /platform/admin/namespaces/{namespace}/items/{itemId}/return
    public class AdminItemsReturnRequest
    {
        // Required
        public string ItemId { get; }
        public PlatformModels.ItemReturnRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminItemsReturnRequest(string itemId, PlatformModels.ItemReturnRequest body)
        {
            ItemId = itemId;
            Body = body;
        }
    }

    // AdminItemsListRequest — Queries items by criteria within a store
    // GET /platform/v2/admin/namespaces/{namespace}/items/byCriteria
    public class AdminItemsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string AppType { get; set; }
        public string AvailableDate { get; set; }
        public string BaseAppId { get; set; }
        public string CategoryPath { get; set; }
        public string Features { get; set; }
        public bool? IncludeSubCategoryItem { get; set; }
        public string ItemName { get; set; }
        public string ItemStatus { get; set; }
        public List<string> ItemType { get; set; }
        public string Keyword { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public string Region { get; set; }
        public string SearchBy { get; set; }
        public bool? SectionExclusive { get; set; }
        public List<string> SortBy { get; set; }
        public string StoreId { get; set; }
        public string Tags { get; set; }
        public string TargetNamespace { get; set; }
        public bool? WithTotal { get; set; }

        public AdminItemsListRequest()
        {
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

        /// <summary>Lists all item type configurations</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Retrieves all item type configurations.</para>
        /// <para>Required permission: ADMIN:ITEM:CONFIG [READ]</para>
        /// </remarks>
        // ListTypeConfig — Lists all item type configurations
        // GET /platform/admin/items/configs
        public async Task<List<PlatformModels.ItemTypeConfigInfo>> ListTypeConfigAsync(
            AdminItemsListTypeConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/items/configs")
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.ItemTypeConfigInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates an item type configuration</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Creates an item type configuration.</para>
        /// <para>Required permission: ADMIN:ITEM:CONFIG [CREATE]</para>
        /// </remarks>
        // CreateTypeConfig — Creates an item type configuration
        // POST /platform/admin/items/configs
        public async Task CreateTypeConfigAsync(
            AdminItemsCreateTypeConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/items/configs")
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Searches for an item type configuration by item type and class</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Retrieves an item type configuration matching the specified item type and optional class.</para>
        /// <para>Required permission: ADMIN:ITEM:CONFIG [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>clazz: Custom item class to filter by.</description></item>
        /// <item><description>itemType: Item type to search for. Valid values: APP, BUNDLE, CODE, COINS, EXTENSION, INGAMEITEM, LOOTBOX, MEDIA, OPTIONBOX, SEASON, SUBSCRIPTION.</description></item>
        /// </list>
        /// </remarks>
        // SearchTypeConfig — Searches for an item type configuration by item type and class
        // GET /platform/admin/items/configs/search
        public async Task<PlatformModels.ItemTypeConfigInfo> SearchTypeConfigAsync(
            AdminItemsSearchTypeConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/items/configs/search")
                .WithBearerToken(ct)
                .WithQueryParam("itemType", req.ItemType)
                .WithQueryParamOptional("clazz", req.Clazz)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.ItemTypeConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves an item type configuration by ID</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Retrieves an item type configuration by its ID.</para>
        /// <para>Required permission: ADMIN:ITEM:CONFIG [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>id: Item type configuration ID.</description></item>
        /// </list>
        /// </remarks>
        // GetTypeConfig — Retrieves an item type configuration by ID
        // GET /platform/admin/items/configs/{id}
        public async Task<PlatformModels.ItemTypeConfigInfo> GetTypeConfigAsync(
            AdminItemsGetTypeConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/items/configs/{id}")
                .WithPathParam("id", req.Id)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.ItemTypeConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates an item type configuration</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Updates an item type configuration.</para>
        /// <para>Required permission: ADMIN:ITEM:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>id: Item type configuration ID.</description></item>
        /// </list>
        /// </remarks>
        // UpdateTypeConfig — Updates an item type configuration
        // PUT /platform/admin/items/configs/{id}
        public async Task<PlatformModels.ItemTypeConfigInfo> UpdateTypeConfigAsync(
            AdminItemsUpdateTypeConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/items/configs/{id}")
                .WithPathParam("id", req.Id)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.ItemTypeConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes an item type configuration permanently</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Deletes an item type configuration permanently.</para>
        /// <para>Required permission: ADMIN:ITEM:CONFIG [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>id: Item type configuration ID.</description></item>
        /// </list>
        /// </remarks>
        // DeleteTypeConfig — Deletes an item type configuration permanently
        // DELETE /platform/admin/items/configs/{id}
        public async Task DeleteTypeConfigAsync(
            AdminItemsDeleteTypeConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/platform/admin/items/configs/{id}")
                .WithPathParam("id", req.Id)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Syncs an in-game item</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Syncs an in-game item from a game namespace to the publisher namespace. Supported item types: INGAMEITEM, CODE, COINS, and SEASON. The synced item carries a targetItemId field in addition to targetNamespace and should not be modified manually after syncing.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ITEM [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>storeId: Store to sync the item into. Defaults to the primary store if omitted.</description></item>
        /// </list>
        /// </remarks>
        // SyncInGame — Syncs an in-game item
        // PUT /platform/admin/namespaces/{namespace}/items
        public async Task<PlatformModels.FullItemInfo> SyncInGameAsync(
            AdminItemsSyncInGameRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/items")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("storeId", req.StoreId)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.FullItemInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates an item in the store</summary>
        /// <remarks>
        /// <para>Creates an item in the specified store. APP items can only be created in the publisher namespace. Supported item types: APP, COINS, INGAMEITEM, CODE, BUNDLE, LOOT_BOX, OPTION_BOX, and EXTENSION. At least one region with pricing data is required. Key names in item extension, localization extension, and inventory config custom attributes cannot start with '$' or contain '.'.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ITEM [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>storeId: Store to create the item in. Defaults to the primary store if omitted.</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates an item in the store
        // POST /platform/admin/namespaces/{namespace}/items
        public async Task<PlatformModels.FullItemInfo> CreateAsync(
            AdminItemsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/items")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("storeId", req.StoreId)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.FullItemInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves an item by its application identifier</summary>
        /// <remarks>
        /// <para>Retrieves the item associated with the specified application identifier.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ITEM [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>activeOnly: Filters results to active items only when true.</description></item>
        /// <item><description>storeId: Store identifier to search in. Defaults to the published store.</description></item>
        /// <item><description>appId: Application identifier to look up.</description></item>
        /// </list>
        /// </remarks>
        // GetByAppId — Retrieves an item by its application identifier
        // GET /platform/admin/namespaces/{namespace}/items/byAppId
        public async Task<PlatformModels.FullItemInfo> GetByAppIdAsync(
            AdminItemsGetByAppIdRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/items/byAppId")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("appId", req.AppId)
                .WithQueryParamOptional("activeOnly", req.ActiveOnly?.ToString().ToLower())
                .WithQueryParamOptional("storeId", req.StoreId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.FullItemInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Queries items by criteria within a store</summary>
        /// <remarks>
        /// <para>Queries items by criteria within a store. Supports filtering by category, item type, features, tags, and region. Returns paginated results using offset and limit.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ITEM [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>activeOnly: Filters results to active items only when true.</description></item>
        /// <item><description>appType: Application type to filter items by.</description></item>
        /// <item><description>availableDate: Allowed format: \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}Z , filter date include(purchaseAt, expireAt)</description></item>
        /// <item><description>baseAppId: Base application identifier to filter items by.</description></item>
        /// <item><description>categoryPath: Category path to filter items by.</description></item>
        /// <item><description>features: Comma-separated list of features to filter items by.</description></item>
        /// <item><description>includeSubCategoryItem: When true, includes items from sub-categories. Only available when filtering by category path. Defaults to false.</description></item>
        /// <item><description>itemType: Item type to filter results by.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>region: Exist in region</description></item>
        /// <item><description>sortBy: Default is name:asc,displayOrder:asc, allow values: [name, name:asc, name:desc, createdAt, createdAt:asc, createdAt:desc, updatedAt, updatedAt:asc, updatedAt:desc, displayOrder, displayOrder:asc, displayOrder:desc],and support sort group, eg: sortBy=name:asc,createdAt:desc. Make sure to always use more than one sort if the first sort is not an unique valuefor example, if you wish to sort by displayOrder, make sure to include other sort such as name or createdAt after the first sort, eg: displayOrder:asc,name:asc</description></item>
        /// <item><description>storeId: Store identifier to search in. Defaults to the published store.</description></item>
        /// <item><description>tags: Comma-separated list of tags to filter items by.</description></item>
        /// <item><description>targetNamespace: Target namespace to cross-query items from.</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use ListAsync() instead. This is API v1, an older version kept for compatibility.")]
        // ListV1 — Queries items by criteria within a store
        // GET /platform/admin/namespaces/{namespace}/items/byCriteria
        public async Task<PlatformModels.FullItemPagingSlicedResult> ListV1Async(
            AdminItemsListV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/items/byCriteria")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("activeOnly", req.ActiveOnly?.ToString().ToLower())
                .WithQueryParamOptional("appType", req.AppType)
                .WithQueryParamOptional("availableDate", req.AvailableDate)
                .WithQueryParamOptional("baseAppId", req.BaseAppId)
                .WithQueryParamOptional("categoryPath", req.CategoryPath)
                .WithQueryParamOptional("features", req.Features)
                .WithQueryParamOptional("includeSubCategoryItem", req.IncludeSubCategoryItem?.ToString().ToLower())
                .WithQueryParamOptional("itemType", req.ItemType)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("region", req.Region)
                .WithQueryParamOptional("sortBy", req.SortBy)
                .WithQueryParamOptional("storeId", req.StoreId)
                .WithQueryParamOptional("tags", req.Tags)
                .WithQueryParamOptional("targetNamespace", req.TargetNamespace)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.FullItemPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists basic items filtered by features</summary>
        /// <remarks>
        /// <para>[SERVICE COMMUNICATION ONLY] Lists basic items that match the specified features.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ITEM [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>activeOnly: Filters results to active items only when true.</description></item>
        /// <item><description>features: Comma-separated list of features to filter items by.</description></item>
        /// </list>
        /// </remarks>
        // ListBasicByFeatures — Lists basic items filtered by features
        // GET /platform/admin/namespaces/{namespace}/items/byFeatures/basic
        public async Task<List<PlatformModels.BasicItem>> ListBasicByFeaturesAsync(
            AdminItemsListBasicByFeaturesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/items/byFeatures/basic")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("activeOnly", req.ActiveOnly?.ToString().ToLower())
                .WithQueryParamOptional("features", req.Features)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.BasicItem>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves items by their identifiers</summary>
        /// <remarks>
        /// <para>Retrieves a list of items by their identifiers.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ITEM [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>activeOnly: Filters results to active items only when true.</description></item>
        /// <item><description>storeId: Store identifier to search in. Defaults to the published store.</description></item>
        /// <item><description>itemIds: Commas separated item ids</description></item>
        /// </list>
        /// </remarks>
        // ListByUserId — Retrieves items by their identifiers
        // GET /platform/admin/namespaces/{namespace}/items/byIds
        public async Task<List<PlatformModels.FullItemInfo>> ListByUserIdAsync(
            AdminItemsListByUserIdRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/items/byIds")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("itemIds", req.ItemIds)
                .WithQueryParamOptional("activeOnly", req.ActiveOnly?.ToString().ToLower())
                .WithQueryParamOptional("storeId", req.StoreId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.FullItemInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves an item by its SKU</summary>
        /// <remarks>
        /// <para>Retrieves the item with the specified SKU.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ITEM [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>activeOnly: Filters results to active items only when true.</description></item>
        /// <item><description>storeId: Store identifier to search in. Defaults to the published store.</description></item>
        /// <item><description>sku: Stock keeping unit to look up.</description></item>
        /// </list>
        /// </remarks>
        // GetBySku — Retrieves an item by its SKU
        // GET /platform/admin/namespaces/{namespace}/items/bySku
        public async Task<PlatformModels.FullItemInfo> GetBySkuAsync(
            AdminItemsGetBySkuRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/items/bySku")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("sku", req.Sku)
                .WithQueryParamOptional("activeOnly", req.ActiveOnly?.ToString().ToLower())
                .WithQueryParamOptional("storeId", req.StoreId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.FullItemInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves an item by SKU with locale-specific content</summary>
        /// <remarks>
        /// <para>Retrieves an item by SKU with content localised to the specified language and region. Falls back to the default region if the item does not exist in the requested region.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ITEM [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>activeOnly: Filters results to active items only when true.</description></item>
        /// <item><description>language: Language code for localised content, e.g. en, id.</description></item>
        /// <item><description>populateBundle: Whether populate bundled items if it's a bundle</description></item>
        /// <item><description>region: Region code for locale-specific pricing, e.g. US, ID.</description></item>
        /// <item><description>storeId: Store identifier to search in. Defaults to the published store.</description></item>
        /// <item><description>sku: Stock keeping unit to look up.</description></item>
        /// </list>
        /// </remarks>
        // GetLocaleBySku — Retrieves an item by SKU with locale-specific content
        // GET /platform/admin/namespaces/{namespace}/items/bySku/locale
        public async Task<PlatformModels.PopulatedItemInfo> GetLocaleBySkuAsync(
            AdminItemsGetLocaleBySkuRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/items/bySku/locale")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("sku", req.Sku)
                .WithQueryParamOptional("activeOnly", req.ActiveOnly?.ToString().ToLower())
                .WithQueryParamOptional("language", req.Language)
                .WithQueryParamOptional("populateBundle", req.PopulateBundle?.ToString().ToLower())
                .WithQueryParamOptional("region", req.Region)
                .WithQueryParamOptional("storeId", req.StoreId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PopulatedItemInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves estimated prices for flexible pricing bundle items</summary>
        /// <remarks>
        /// <para>Retrieves estimated prices for items in a flexible pricing bundle, taking into account user-specific pricing and regional rates.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platform: Platform to apply platform-specific pricing for.</description></item>
        /// <item><description>region: Region code to apply regional pricing for.</description></item>
        /// <item><description>storeId: Use published store id by default</description></item>
        /// <item><description>itemIds: Commas separated item ids</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GetEstimatedPrice — Retrieves estimated prices for flexible pricing bundle items
        // GET /platform/admin/namespaces/{namespace}/items/estimatedPrice
        public async Task<List<PlatformModels.EstimatedPriceInfo>> GetEstimatedPriceAsync(
            AdminItemsGetEstimatedPriceRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/items/estimatedPrice")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("itemIds", req.ItemIds)
                .WithQueryParam("userId", req.UserId)
                .WithQueryParamOptional("platform", req.Platform)
                .WithQueryParamOptional("region", req.Region)
                .WithQueryParamOptional("storeId", req.StoreId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.EstimatedPriceInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves an item identifier by SKU</summary>
        /// <remarks>
        /// <para>[SERVICE COMMUNICATION ONLY] Retrieves the item ID for the item matching the specified SKU.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ITEM [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>activeOnly: Filters results to active items only when true.</description></item>
        /// <item><description>storeId: Store identifier to search in. Defaults to the published store.</description></item>
        /// <item><description>sku: Stock keeping unit to look up.</description></item>
        /// </list>
        /// </remarks>
        // GetIdBySku — Retrieves an item identifier by SKU
        // GET /platform/admin/namespaces/{namespace}/items/itemId/bySku
        public async Task<PlatformModels.ItemId> GetIdBySkuAsync(
            AdminItemsGetIdBySkuRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/items/itemId/bySku")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("sku", req.Sku)
                .WithQueryParamOptional("activeOnly", req.ActiveOnly?.ToString().ToLower())
                .WithQueryParamOptional("storeId", req.StoreId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.ItemId>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves item IDs for a list of SKUs within a store</summary>
        /// <remarks>
        /// <para>Retrieves a list of item identifiers for the provided SKUs.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ITEM [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>sku: Comma-separated list of SKUs to look up.</description></item>
        /// <item><description>storeId: Store identifier to search in. Defaults to the published store.</description></item>
        /// </list>
        /// </remarks>
        // ListIdBySkus — Retrieves item IDs for a list of SKUs within a store
        // GET /platform/admin/namespaces/{namespace}/items/itemId/bySkus
        public async Task<List<PlatformModels.ItemId>> ListIdBySkusAsync(
            AdminItemsListIdBySkusRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/items/itemId/bySkus")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("sku", req.Sku)
                .WithQueryParamOptional("storeId", req.StoreId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.ItemId>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves multiple items with localized content for a specific language and region</summary>
        /// <remarks>
        /// <para>Retrieves multiple items with content localized to the specified language and region. Falls back to the default region for items not offered in the requested region.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ITEM [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>activeOnly: Filters results to active items only when true.</description></item>
        /// <item><description>language: Language code for localised content, e.g. en, id.</description></item>
        /// <item><description>region: Region code for locale-specific pricing, e.g. US, ID.</description></item>
        /// <item><description>storeId: Store identifier to search in. Defaults to the published store.</description></item>
        /// <item><description>itemIds: Commas separated item ids</description></item>
        /// </list>
        /// </remarks>
        // ListLocale — Retrieves multiple items with localized content for a specific language and region
        // GET /platform/admin/namespaces/{namespace}/items/locale/byIds
        public async Task<List<PlatformModels.ItemInfo>> ListLocaleAsync(
            AdminItemsListLocaleRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/items/locale/byIds")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("itemIds", req.ItemIds)
                .WithQueryParamOptional("activeOnly", req.ActiveOnly?.ToString().ToLower())
                .WithQueryParamOptional("language", req.Language)
                .WithQueryParamOptional("region", req.Region)
                .WithQueryParamOptional("storeId", req.StoreId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.ItemInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves available predicate types for items</summary>
        /// <remarks>
        /// <para>Get available predicate types. Other detail info: Returns: available predicate types</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ITEM[READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ListPredicateTypes — Retrieves available predicate types for items
        // GET /platform/admin/namespaces/{namespace}/items/predicate/types
        public async Task<List<PlatformModels.AvailablePredicate>> ListPredicateTypesAsync(
            AdminItemsListPredicateTypesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/items/predicate/types")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.AvailablePredicate>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Validates purchase conditions for a user</summary>
        /// <remarks>
        /// <para>Validates whether a user meets the purchase conditions for the specified items.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ITEM[READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platform: The platform to apply when evaluating purchase conditions.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // ValidatePurchaseCondition — Validates purchase conditions for a user
        // POST /platform/admin/namespaces/{namespace}/items/purchase/conditions/validate
        public async Task<List<PlatformModels.ItemPurchaseConditionValidateResult>> ValidatePurchaseConditionAsync(
            AdminItemsValidatePurchaseConditionRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/items/purchase/conditions/validate")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("userId", req.UserId)
                .WithQueryParamOptional("platform", req.Platform)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.ItemPurchaseConditionValidateResult>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates region data for items in bulk</summary>
        /// <remarks>
        /// <para>Updates region pricing and availability data for multiple items in a single request.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ITEM[UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>storeId: Store identifier where the items reside.</description></item>
        /// </list>
        /// </remarks>
        // BulkUpdateRegionData — Updates region data for items in bulk
        // PUT /platform/admin/namespaces/{namespace}/items/regiondata
        public async Task BulkUpdateRegionDataAsync(
            AdminItemsBulkUpdateRegionDataRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/items/regiondata")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("storeId", req.StoreId)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Searches items by keyword</summary>
        /// <remarks>
        /// <para>Searches items by keyword across title, description, and long description within a store. Returns paginated results using offset and limit.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ITEM [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>activeOnly: Filters results to active items only when true.</description></item>
        /// <item><description>itemType: Item type to filter results by.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Default is name:asc,createdAt:asc, allow values: [name, name:asc, name:desc, createdAt, createdAt:asc, createdAt:desc, updatedAt, updatedAt:asc, updatedAt:desc, displayOrder, displayOrder:asc, displayOrder:desc],and support sort group, eg: sortBy=name:asc,createdAt:desc. Make sure to always use more than one sort if the first sort is not an unique valuefor example, if you wish to sort by displayOrder, make sure to include other sort such as name or createdAt after the first sort, eg: displayOrder:asc,name:asc</description></item>
        /// <item><description>storeId: Store identifier to search in. Defaults to the published store.</description></item>
        /// <item><description>keyword: Keyword to search for in item titles, descriptions, and long descriptions.</description></item>
        /// <item><description>language: Language code to search localised content in, e.g. en, id.</description></item>
        /// </list>
        /// </remarks>
        // Search — Searches items by keyword
        // GET /platform/admin/namespaces/{namespace}/items/search
        public async Task<PlatformModels.FullItemPagingSlicedResult> SearchAsync(
            AdminItemsSearchRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/items/search")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("keyword", req.Keyword)
                .WithQueryParam("language", req.Language)
                .WithQueryParamOptional("activeOnly", req.ActiveOnly?.ToString().ToLower())
                .WithQueryParamOptional("itemType", req.ItemType)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .WithQueryParamOptional("storeId", req.StoreId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.FullItemPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Queries uncategorized items in a store</summary>
        /// <remarks>
        /// <para>Lists items that have no category assignment within a store. Returns paginated results using offset and limit.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ITEM [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>activeOnly: Filters results to active items only when true.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Default is name:asc, allow values: [name, name:asc, name:desc, createdAt, createdAt:asc, createdAt:desc, updatedAt, updatedAt:asc, updatedAt:desc, displayOrder, displayOrder:asc, displayOrder:desc],and support sort group, eg: sortBy=name:asc,createdAt:desc Make sure to always use more than one sort if the first sort is not an unique valuefor example, if you wish to sort by displayOrder, make sure to include other sort such as name or createdAt after the first sort, eg: displayOrder:asc,name:asc</description></item>
        /// <item><description>storeId: Store identifier to search in. Defaults to the published store.</description></item>
        /// </list>
        /// </remarks>
        // ListUncategorized — Queries uncategorized items in a store
        // GET /platform/admin/namespaces/{namespace}/items/uncategorized
        public async Task<PlatformModels.FullItemPagingSlicedResult> ListUncategorizedAsync(
            AdminItemsListUncategorizedRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/items/uncategorized")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("activeOnly", req.ActiveOnly?.ToString().ToLower())
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .WithQueryParamOptional("storeId", req.StoreId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.FullItemPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves an item by identifier</summary>
        /// <remarks>
        /// <para>Retrieves a single item from the specified store.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ITEM [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>itemId: Item identifier to retrieve.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>activeOnly: Filters results to return only active items when set to true.</description></item>
        /// <item><description>storeId: Store identifier to query. Defaults to the published store.</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves an item by identifier
        // GET /platform/admin/namespaces/{namespace}/items/{itemId}
        public async Task<PlatformModels.FullItemInfo> GetAsync(
            AdminItemsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/items/{itemId}")
                .WithPathParam("itemId", req.ItemId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("activeOnly", req.ActiveOnly?.ToString().ToLower())
                .WithQueryParamOptional("storeId", req.StoreId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.FullItemInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates an item in the store</summary>
        /// <remarks>
        /// <para>Updates item properties such as category, localizations, pricing, images, and availability. Submit only the fields to change.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ITEM [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>itemId: Item identifier to update.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>storeId: Store identifier where the item resides. Defaults to the published store.</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates an item in the store
        // PUT /platform/admin/namespaces/{namespace}/items/{itemId}
        public async Task<PlatformModels.FullItemInfo> UpdateAsync(
            AdminItemsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/items/{itemId}")
                .WithPathParam("itemId", req.ItemId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("storeId", req.StoreId)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.FullItemInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes an item permanently</summary>
        /// <remarks>
        /// <para>Permanently deletes an item from the store. Set force to true to bypass safety checks.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ITEM [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>itemId: Item identifier to delete.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>featuresToCheck: Default is empty list</description></item>
        /// <item><description>force: Default is false</description></item>
        /// <item><description>storeId: Store identifier where the item resides. Defaults to the published store.</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes an item permanently
        // DELETE /platform/admin/namespaces/{namespace}/items/{itemId}
        public async Task DeleteAsync(
            AdminItemsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/items/{itemId}")
                .WithPathParam("itemId", req.ItemId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("featuresToCheck", req.FeaturesToCheck)
                .WithQueryParamOptional("force", req.Force?.ToString().ToLower())
                .WithQueryParamOptional("storeId", req.StoreId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Acquires a published item and decrements its available sale count</summary>
        /// <remarks>
        /// <para>Acquires a published item that has a maxCount limit, decreasing the available sale count. For internal service use only.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ITEM [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>itemId: Store containing the item to acquire.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Acquire — Acquires a published item and decrements its available sale count
        // PUT /platform/admin/namespaces/{namespace}/items/{itemId}/acquire
        public async Task<PlatformModels.ItemAcquireResult> AcquireAsync(
            AdminItemsAcquireRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/items/{itemId}/acquire")
                .WithPathParam("itemId", req.ItemId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.ItemAcquireResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves app info for an item</summary>
        /// <remarks>
        /// <para>Retrieves the app information associated with the specified item.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ITEM [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>itemId: Item identifier to retrieve app info for.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>activeOnly: Filters results to return only active items when set to true.</description></item>
        /// <item><description>storeId: Store identifier to query. Defaults to the published store.</description></item>
        /// </list>
        /// </remarks>
        // GetApp — Retrieves app info for an item
        // GET /platform/admin/namespaces/{namespace}/items/{itemId}/app
        public async Task<PlatformModels.FullAppInfo> GetAppAsync(
            AdminItemsGetAppRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/items/{itemId}/app")
                .WithPathParam("itemId", req.ItemId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("activeOnly", req.ActiveOnly?.ToString().ToLower())
                .WithQueryParamOptional("storeId", req.StoreId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.FullAppInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates app properties for an item</summary>
        /// <remarks>
        /// <para>Updates app properties for the specified item, including developer info, platform availability, release date, and website URLs.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ITEM [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>itemId: Item identifier to update.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>storeId: Store identifier where the item resides. Defaults to the published store.</description></item>
        /// </list>
        /// </remarks>
        // UpdateApp — Updates app properties for an item
        // PUT /platform/admin/namespaces/{namespace}/items/{itemId}/app
        public async Task<PlatformModels.FullAppInfo> UpdateAppAsync(
            AdminItemsUpdateAppRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/items/{itemId}/app")
                .WithPathParam("itemId", req.ItemId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("storeId", req.StoreId)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.FullAppInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Disables an item in the store</summary>
        /// <remarks>
        /// <para>Disable an item. Other detail info: Returns: updated item</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ITEM [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>itemId: Item identifier to disable.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>storeId: Store identifier where the item resides. Defaults to the published store.</description></item>
        /// </list>
        /// </remarks>
        // Disable — Disables an item in the store
        // PUT /platform/admin/namespaces/{namespace}/items/{itemId}/disable
        public async Task<PlatformModels.FullItemInfo> DisableAsync(
            AdminItemsDisableRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/items/{itemId}/disable")
                .WithPathParam("itemId", req.ItemId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("storeId", req.StoreId)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.FullItemInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves dynamic data for a published item</summary>
        /// <remarks>
        /// <para>Get item dynamic data for published item. Other detail info: Returns: item dynamic data</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ITEM [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>itemId: Item identifier to retrieve dynamic data for.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetDynamicData — Retrieves dynamic data for a published item
        // GET /platform/admin/namespaces/{namespace}/items/{itemId}/dynamic
        public async Task<PlatformModels.ItemDynamicDataInfo> GetDynamicDataAsync(
            AdminItemsGetDynamicDataRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/items/{itemId}/dynamic")
                .WithPathParam("itemId", req.ItemId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.ItemDynamicDataInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Enables an item in the store</summary>
        /// <remarks>
        /// <para>Enable an item. Other detail info: Returns: updated item</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ITEM [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>itemId: Item identifier to enable.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>storeId: Store identifier where the item resides. Defaults to the published store.</description></item>
        /// </list>
        /// </remarks>
        // Enable — Enables an item in the store
        // PUT /platform/admin/namespaces/{namespace}/items/{itemId}/enable
        public async Task<PlatformModels.FullItemInfo> EnableAsync(
            AdminItemsEnableRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/items/{itemId}/enable")
                .WithPathParam("itemId", req.ItemId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("storeId", req.StoreId)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.FullItemInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Adds a feature tag to an item</summary>
        /// <remarks>
        /// <para>Add a feature to an item. Other detail info: Returns: updated item</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ITEM [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>feature: Feature tag to add.</description></item>
        /// <item><description>itemId: Item identifier to add the feature to.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>storeId: Store identifier where the item resides. Defaults to the published store.</description></item>
        /// </list>
        /// </remarks>
        // AddFeature — Adds a feature tag to an item
        // PUT /platform/admin/namespaces/{namespace}/items/{itemId}/features/{feature}
        public async Task<PlatformModels.FullItemInfo> AddFeatureAsync(
            AdminItemsAddFeatureRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/items/{itemId}/features/{feature}")
                .WithPathParam("feature", req.Feature)
                .WithPathParam("itemId", req.ItemId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("storeId", req.StoreId)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.FullItemInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Removes a feature tag from an item</summary>
        /// <remarks>
        /// <para>Remove a feature from an item. Other detail info: Returns: updated item</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ITEM [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>feature: Feature tag to remove.</description></item>
        /// <item><description>itemId: Item identifier to remove the feature from.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>storeId: Store identifier where the item resides. Defaults to the published store.</description></item>
        /// </list>
        /// </remarks>
        // RemoveFeature — Removes a feature tag from an item
        // DELETE /platform/admin/namespaces/{namespace}/items/{itemId}/features/{feature}
        public async Task<PlatformModels.FullItemInfo> RemoveFeatureAsync(
            AdminItemsRemoveFeatureRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/items/{itemId}/features/{feature}")
                .WithPathParam("feature", req.Feature)
                .WithPathParam("itemId", req.ItemId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("storeId", req.StoreId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.FullItemInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves an item in the specified locale</summary>
        /// <remarks>
        /// <para>Retrieves an item in the specified locale. Returns the default region item if the item does not exist in the requested region.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ITEM [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>itemId: Item identifier to retrieve.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>activeOnly: Filters results to return only active items when set to true.</description></item>
        /// <item><description>language: BCP 47 language code for localization (e.g., en, fr, de).</description></item>
        /// <item><description>populateBundle: Whether populate bundled items if it's a bundle</description></item>
        /// <item><description>region: Region code for item localization (e.g., US, EU).</description></item>
        /// <item><description>storeId: Store identifier to query. Defaults to the published store.</description></item>
        /// </list>
        /// </remarks>
        // GetLocale — Retrieves an item in the specified locale
        // GET /platform/admin/namespaces/{namespace}/items/{itemId}/locale
        public async Task<PlatformModels.PopulatedItemInfo> GetLocaleAsync(
            AdminItemsGetLocaleRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/items/{itemId}/locale")
                .WithPathParam("itemId", req.ItemId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("activeOnly", req.ActiveOnly?.ToString().ToLower())
                .WithQueryParamOptional("language", req.Language)
                .WithQueryParamOptional("populateBundle", req.PopulateBundle?.ToString().ToLower())
                .WithQueryParamOptional("region", req.Region)
                .WithQueryParamOptional("storeId", req.StoreId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PopulatedItemInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the purchase condition for an item</summary>
        /// <remarks>
        /// <para>Updates the purchase eligibility condition for the specified item.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ITEM [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>itemId: Item identifier to update.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>storeId: Store identifier where the item resides. Defaults to the published store.</description></item>
        /// </list>
        /// </remarks>
        // UpdatePurchaseCondition — Updates the purchase condition for an item
        // PUT /platform/admin/namespaces/{namespace}/items/{itemId}/purchase/condition
        public async Task<PlatformModels.FullItemInfo> UpdatePurchaseConditionAsync(
            AdminItemsUpdatePurchaseConditionRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/items/{itemId}/purchase/condition")
                .WithPathParam("itemId", req.ItemId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("storeId", req.StoreId)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.FullItemInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves references for an item</summary>
        /// <remarks>
        /// <para>Retrieves all references to the specified item across the store.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ITEM [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>itemId: Item identifier to retrieve references for.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>featuresToCheck: Default is empty list</description></item>
        /// <item><description>storeId: Use published store id by default</description></item>
        /// </list>
        /// </remarks>
        // ListReferences — Retrieves references for an item
        // GET /platform/admin/namespaces/{namespace}/items/{itemId}/references
        public async Task<PlatformModels.ItemDependency> ListReferencesAsync(
            AdminItemsListReferencesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/items/{itemId}/references")
                .WithPathParam("itemId", req.ItemId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("featuresToCheck", req.FeaturesToCheck)
                .WithQueryParamOptional("storeId", req.StoreId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.ItemDependency>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Returns a purchased item and increments its available sale count</summary>
        /// <remarks>
        /// <para>Returns a published item that has a maxCount limit, increasing the available sale count. For internal service use only.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ITEM [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>itemId: Item identifier to return.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Return — Returns a purchased item and increments its available sale count
        // PUT /platform/admin/namespaces/{namespace}/items/{itemId}/return
        public async Task ReturnAsync(
            AdminItemsReturnRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/items/{itemId}/return")
                .WithPathParam("itemId", req.ItemId)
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

        /// <summary>Queries items by criteria within a store</summary>
        /// <remarks>
        /// <para>Queries items by criteria within a store. For itemStatus: true returns only ACTIVE items, false returns only INACTIVE items, and omitting the parameter returns both. Returns paginated results using offset and limit.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ITEM [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>appType: App type to filter items by.</description></item>
        /// <item><description>availableDate: Allowed format: \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}Z , filter date include(purchaseAt, expireAt)</description></item>
        /// <item><description>baseAppId: Base app ID to filter items by.</description></item>
        /// <item><description>categoryPath: Category path to filter items by.</description></item>
        /// <item><description>features: Comma-separated list of feature flags to filter items by.</description></item>
        /// <item><description>includeSubCategoryItem: Whether to include items from subcategories when filtering by category path; defaults to false.</description></item>
        /// <item><description>itemName: ItemName, fuzzy matching</description></item>
        /// <item><description>itemStatus: Item status to filter by (true = ACTIVE, false = INACTIVE).</description></item>
        /// <item><description>itemType: Item type to filter by.</description></item>
        /// <item><description>keyword: keyword matched against the field chosen by searchBy. For NAME, only the first 500 matches are paged</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>region: Exist in region</description></item>
        /// <item><description>searchBy: field the keyword searches, ignored when keyword is not set: NAME (contains, case-insensitive, ranked by relevance), SKU (prefix, case-sensitive) or ITEM_ID (exact)</description></item>
        /// <item><description>sectionExclusive: Whether to exclude items that belong exclusively to a section.</description></item>
        /// <item><description>sortBy: Default is name:asc,displayOrder:asc, allow values: [name, name:asc, name:desc, createdAt, createdAt:asc, createdAt:desc, updatedAt, updatedAt:asc, updatedAt:desc, displayOrder, displayOrder:asc, displayOrder:desc],and support sort group, eg: sortBy=name:asc,createdAt:desc. Make sure to always use more than one sort if the first sort is not an unique valuefor example, if you wish to sort by displayOrder, make sure to include other sort such as name or createdAt after the first sort, eg: displayOrder:asc,name:asc</description></item>
        /// <item><description>storeId: Store to query items from; defaults to the published store.</description></item>
        /// <item><description>tags: Comma-separated list of tags to filter items by.</description></item>
        /// <item><description>targetNamespace: Namespace to search items in.</description></item>
        /// <item><description>withTotal: Whether to include the total item count in the response.</description></item>
        /// </list>
        /// </remarks>
        // List — Queries items by criteria within a store
        // GET /platform/v2/admin/namespaces/{namespace}/items/byCriteria
        public async Task<PlatformModels.FullItemPagingResult> ListAsync(
            AdminItemsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/v2/admin/namespaces/{namespace}/items/byCriteria")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("appType", req.AppType)
                .WithQueryParamOptional("availableDate", req.AvailableDate)
                .WithQueryParamOptional("baseAppId", req.BaseAppId)
                .WithQueryParamOptional("categoryPath", req.CategoryPath)
                .WithQueryParamOptional("features", req.Features)
                .WithQueryParamOptional("includeSubCategoryItem", req.IncludeSubCategoryItem?.ToString().ToLower())
                .WithQueryParamOptional("itemName", req.ItemName)
                .WithQueryParamOptional("itemStatus", req.ItemStatus)
                .WithQueryParamOptional("itemType", req.ItemType)
                .WithQueryParamOptional("keyword", req.Keyword)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("region", req.Region)
                .WithQueryParamOptional("searchBy", req.SearchBy)
                .WithQueryParamOptional("sectionExclusive", req.SectionExclusive?.ToString().ToLower())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .WithQueryParamOptional("storeId", req.StoreId)
                .WithQueryParamOptional("tags", req.Tags)
                .WithQueryParamOptional("targetNamespace", req.TargetNamespace)
                .WithQueryParamOptional("withTotal", req.WithTotal?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.FullItemPagingResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}