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




    // EntitlementsCheckMyOwnershipAnyRequest — Exists any my active entitlement
    // GET /platform/public/namespaces/{namespace}/users/me/entitlements/ownership/any
    public class EntitlementsCheckMyOwnershipAnyRequest
    {
        // Optional
        public string Namespace { get; set; }
        public List<string> AppIds { get; set; }
        public List<string> ItemIds { get; set; }
        public List<string> Skus { get; set; }

        public EntitlementsCheckMyOwnershipAnyRequest()
        {
        }
    }

    // EntitlementsCheckMyOwnershipByAppIdRequest — Checks ownership of a specific app entitlement
    // GET /platform/public/namespaces/{namespace}/users/me/entitlements/ownership/byAppId
    public class EntitlementsCheckMyOwnershipByAppIdRequest
    {
        // Required
        public string AppId { get; }

        // Optional
        public string Namespace { get; set; }

        public EntitlementsCheckMyOwnershipByAppIdRequest(string appId)
        {
            AppId = appId;
        }
    }

    // EntitlementsCheckMyOwnershipByItemIdRequest — Checks ownership of a specific item entitlement
    // GET /platform/public/namespaces/{namespace}/users/me/entitlements/ownership/byItemId
    public class EntitlementsCheckMyOwnershipByItemIdRequest
    {
        // Required
        public string ItemId { get; }

        // Optional
        public string Namespace { get; set; }
        public string EntitlementClazz { get; set; }

        public EntitlementsCheckMyOwnershipByItemIdRequest(string itemId)
        {
            ItemId = itemId;
        }
    }

    // EntitlementsCheckMyOwnershipBySkuRequest — Checks ownership of a specific SKU entitlement
    // GET /platform/public/namespaces/{namespace}/users/me/entitlements/ownership/bySku
    public class EntitlementsCheckMyOwnershipBySkuRequest
    {
        // Required
        public string Sku { get; }

        // Optional
        public string Namespace { get; set; }
        public string EntitlementClazz { get; set; }

        public EntitlementsCheckMyOwnershipBySkuRequest(string sku)
        {
            Sku = sku;
        }
    }

    // EntitlementsGetMyOwnershipTokenRequest — Gets an entitlement ownership token
    // GET /platform/public/namespaces/{namespace}/users/me/entitlements/ownershipToken
    public class EntitlementsGetMyOwnershipTokenRequest
    {
        // Optional
        public string Namespace { get; set; }
        public List<string> AppIds { get; set; }
        public List<string> ItemIds { get; set; }
        public List<string> Skus { get; set; }

        public EntitlementsGetMyOwnershipTokenRequest()
        {
        }
    }

    // EntitlementsListRequest — Queries entitlements for a user
    // GET /platform/public/namespaces/{namespace}/users/{userId}/entitlements
    public class EntitlementsListRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public string AppType { get; set; }
        public string EntitlementClazz { get; set; }
        public string EntitlementName { get; set; }
        public List<string> Features { get; set; }
        public List<string> ItemId { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }

        public EntitlementsListRequest(string userId)
        {
            UserId = userId;
        }
    }

    // EntitlementsGetAppRequest — Retrieves a user's app entitlement by app ID
    // GET /platform/public/namespaces/{namespace}/users/{userId}/entitlements/byAppId
    public class EntitlementsGetAppRequest
    {
        // Required
        public string UserId { get; }
        public string AppId { get; }

        // Optional
        public string Namespace { get; set; }

        public EntitlementsGetAppRequest(string userId, string appId)
        {
            UserId = userId;
            AppId = appId;
        }
    }

    // EntitlementsListByAppTypeRequest — Queries a user's app entitlements by application type
    // GET /platform/public/namespaces/{namespace}/users/{userId}/entitlements/byAppType
    public class EntitlementsListByAppTypeRequest
    {
        // Required
        public string UserId { get; }
        public string AppType { get; }

        // Optional
        public string Namespace { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }

        public EntitlementsListByAppTypeRequest(string userId, string appType)
        {
            UserId = userId;
            AppType = appType;
        }
    }

    // EntitlementsBulkGetRequest — Retrieves user entitlements by their identifiers
    // GET /platform/public/namespaces/{namespace}/users/{userId}/entitlements/byIds
    public class EntitlementsBulkGetRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? AvailablePlatformOnly { get; set; }
        public List<string> Ids { get; set; }

        public EntitlementsBulkGetRequest(string userId)
        {
            UserId = userId;
        }
    }

    // EntitlementsGetHistoryRequest — Retrieves entitlement history for a user
    // GET /platform/public/namespaces/{namespace}/users/{userId}/entitlements/history
    public class EntitlementsGetHistoryRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public string EndDate { get; set; }
        public string EntitlementClazz { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public string StartDate { get; set; }

        public EntitlementsGetHistoryRequest(string userId)
        {
            UserId = userId;
        }
    }

    // EntitlementsCheckOwnershipAnyRequest — Exists any user active entitlement
    // GET /platform/public/namespaces/{namespace}/users/{userId}/entitlements/ownership/any
    public class EntitlementsCheckOwnershipAnyRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public List<string> AppIds { get; set; }
        public List<string> ItemIds { get; set; }
        public List<string> Skus { get; set; }

        public EntitlementsCheckOwnershipAnyRequest(string userId)
        {
            UserId = userId;
        }
    }

    // EntitlementsCheckOwnershipByAppIdRequest — Checks a user's ownership of a specific app entitlement
    // GET /platform/public/namespaces/{namespace}/users/{userId}/entitlements/ownership/byAppId
    public class EntitlementsCheckOwnershipByAppIdRequest
    {
        // Required
        public string UserId { get; }
        public string AppId { get; }

        // Optional
        public string Namespace { get; set; }

        public EntitlementsCheckOwnershipByAppIdRequest(string userId, string appId)
        {
            UserId = userId;
            AppId = appId;
        }
    }

    // EntitlementsCheckOwnershipByItemIdRequest — Checks a user's entitlement ownership for a specific item
    // GET /platform/public/namespaces/{namespace}/users/{userId}/entitlements/ownership/byItemId
    public class EntitlementsCheckOwnershipByItemIdRequest
    {
        // Required
        public string UserId { get; }
        public string ItemId { get; }

        // Optional
        public string Namespace { get; set; }
        public string EntitlementClazz { get; set; }

        public EntitlementsCheckOwnershipByItemIdRequest(string userId, string itemId)
        {
            UserId = userId;
            ItemId = itemId;
        }
    }

    // EntitlementsCheckOwnershipByItemIdsRequest — Checks a user's entitlement ownership for multiple items
    // GET /platform/public/namespaces/{namespace}/users/{userId}/entitlements/ownership/byItemIds
    public class EntitlementsCheckOwnershipByItemIdsRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public List<string> Ids { get; set; }

        public EntitlementsCheckOwnershipByItemIdsRequest(string userId)
        {
            UserId = userId;
        }
    }

    // EntitlementsCheckOwnershipBySkuRequest — Checks a user's entitlement ownership for a specific SKU
    // GET /platform/public/namespaces/{namespace}/users/{userId}/entitlements/ownership/bySku
    public class EntitlementsCheckOwnershipBySkuRequest
    {
        // Required
        public string UserId { get; }
        public string Sku { get; }

        // Optional
        public string Namespace { get; set; }
        public string EntitlementClazz { get; set; }

        public EntitlementsCheckOwnershipBySkuRequest(string userId, string sku)
        {
            UserId = userId;
            Sku = sku;
        }
    }

    // EntitlementsGetRequest — Retrieves a user entitlement by ID
    // GET /platform/public/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}
    public class EntitlementsGetRequest
    {
        // Required
        public string EntitlementId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public EntitlementsGetRequest(string entitlementId, string userId)
        {
            EntitlementId = entitlementId;
            UserId = userId;
        }
    }

    // EntitlementsConsumeRequest — Consumes a user entitlement
    // PUT /platform/public/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}/decrement
    public class EntitlementsConsumeRequest
    {
        // Required
        public string EntitlementId { get; }
        public string UserId { get; }
        public PlatformModels.PublicEntitlementDecrement Body { get; }

        // Optional
        public string Namespace { get; set; }

        public EntitlementsConsumeRequest(string entitlementId, string userId, PlatformModels.PublicEntitlementDecrement body)
        {
            EntitlementId = entitlementId;
            UserId = userId;
            Body = body;
        }
    }

    // EntitlementsSellRequest — Sells a user entitlement
    // PUT /platform/public/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}/sell
    public class EntitlementsSellRequest
    {
        // Required
        public string EntitlementId { get; }
        public string UserId { get; }
        public PlatformModels.EntitlementSoldRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public EntitlementsSellRequest(string entitlementId, string userId, PlatformModels.EntitlementSoldRequest body)
        {
            EntitlementId = entitlementId;
            UserId = userId;
            Body = body;
        }
    }

    // EntitlementsSplitRequest — Splits a user entitlement into two
    // PUT /platform/public/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}/split
    public class EntitlementsSplitRequest
    {
        // Required
        public string EntitlementId { get; }
        public string UserId { get; }
        public PlatformModels.EntitlementSplitRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public EntitlementsSplitRequest(string entitlementId, string userId, PlatformModels.EntitlementSplitRequest body)
        {
            EntitlementId = entitlementId;
            UserId = userId;
            Body = body;
        }
    }

    // EntitlementsTransferRequest — Transfers use count from one entitlement to another
    // PUT /platform/public/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}/transfer
    public class EntitlementsTransferRequest
    {
        // Required
        public string EntitlementId { get; }
        public string UserId { get; }
        public PlatformModels.EntitlementTransferRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public EntitlementsTransferRequest(string entitlementId, string userId, PlatformModels.EntitlementTransferRequest body)
        {
            EntitlementId = entitlementId;
            UserId = userId;
            Body = body;
        }
    }


    // EntitlementsResource — public-scoped entitlements operations.
    public class EntitlementsResource
    {
        private readonly IAccelByteInstance _sdk;

        public EntitlementsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Exists any my active entitlement</summary>
        /// <remarks>
        /// <para>Checks whether the current user has any active entitlement for the specified item IDs, SKUs, or app IDs.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:ENTITLEMENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>appIds: Comma-separated list of app IDs to check ownership for.</description></item>
        /// <item><description>itemIds: Comma-separated list of item IDs to check ownership for.</description></item>
        /// <item><description>skus: Comma-separated list of SKUs to check ownership for.</description></item>
        /// </list>
        /// </remarks>
        // CheckMyOwnershipAny — Exists any my active entitlement
        // GET /platform/public/namespaces/{namespace}/users/me/entitlements/ownership/any
        public async Task<PlatformModels.Ownership> CheckMyOwnershipAnyAsync(
            EntitlementsCheckMyOwnershipAnyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/me/entitlements/ownership/any")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("appIds", req.AppIds)
                .WithQueryParamOptional("itemIds", req.ItemIds)
                .WithQueryParamOptional("skus", req.Skus)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.Ownership>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Checks ownership of a specific app entitlement</summary>
        /// <remarks>
        /// <para>Checks the current user's entitlement ownership for a specific app. The namespace can be the publisher namespace to check ownership in a publisher context.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:ENTITLEMENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>appId: Application ID to check ownership for.</description></item>
        /// </list>
        /// </remarks>
        // CheckMyOwnershipByAppId — Checks ownership of a specific app entitlement
        // GET /platform/public/namespaces/{namespace}/users/me/entitlements/ownership/byAppId
        public async Task<PlatformModels.Ownership> CheckMyOwnershipByAppIdAsync(
            EntitlementsCheckMyOwnershipByAppIdRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/me/entitlements/ownership/byAppId")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("appId", req.AppId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.Ownership>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Checks ownership of a specific item entitlement</summary>
        /// <remarks>
        /// <para>Checks the current user's entitlement ownership for a specific item. The namespace can be the publisher namespace to check ownership in a publisher context.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:ENTITLEMENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>entitlementClazz: Entitlement class to filter by (e.g., APP, GAME, DLC, ENTITLEMENT).</description></item>
        /// <item><description>itemId: Item ID to check ownership for.</description></item>
        /// </list>
        /// </remarks>
        // CheckMyOwnershipByItemId — Checks ownership of a specific item entitlement
        // GET /platform/public/namespaces/{namespace}/users/me/entitlements/ownership/byItemId
        public async Task<PlatformModels.TimedOwnership> CheckMyOwnershipByItemIdAsync(
            EntitlementsCheckMyOwnershipByItemIdRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/me/entitlements/ownership/byItemId")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("itemId", req.ItemId)
                .WithQueryParamOptional("entitlementClazz", req.EntitlementClazz)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.TimedOwnership>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Checks ownership of a specific SKU entitlement</summary>
        /// <remarks>
        /// <para>Checks the current user's entitlement ownership for a specific SKU. The namespace can be the publisher namespace to check ownership in a publisher context.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:ENTITLEMENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>entitlementClazz: Entitlement class to filter by (e.g., APP, GAME, DLC, ENTITLEMENT).</description></item>
        /// <item><description>sku: SKU to check ownership for.</description></item>
        /// </list>
        /// </remarks>
        // CheckMyOwnershipBySku — Checks ownership of a specific SKU entitlement
        // GET /platform/public/namespaces/{namespace}/users/me/entitlements/ownership/bySku
        public async Task<PlatformModels.TimedOwnership> CheckMyOwnershipBySkuAsync(
            EntitlementsCheckMyOwnershipBySkuRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/me/entitlements/ownership/bySku")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("sku", req.Sku)
                .WithQueryParamOptional("entitlementClazz", req.EntitlementClazz)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.TimedOwnership>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Gets an entitlement ownership token</summary>
        /// <remarks>
        /// <para>Generates a signed JWT ownership token for the specified item IDs, SKUs, and app IDs. Verify the token using the JWKS operation at /platform/jwks.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:ENTITLEMENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>appIds: Comma-separated list of app IDs to include in the ownership token.</description></item>
        /// <item><description>itemIds: Comma-separated list of item IDs to include in the ownership token.</description></item>
        /// <item><description>skus: Comma-separated list of SKUs to include in the ownership token.</description></item>
        /// </list>
        /// </remarks>
        // GetMyOwnershipToken — Gets an entitlement ownership token
        // GET /platform/public/namespaces/{namespace}/users/me/entitlements/ownershipToken
        public async Task<PlatformModels.OwnershipToken> GetMyOwnershipTokenAsync(
            EntitlementsGetMyOwnershipTokenRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/me/entitlements/ownershipToken")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("appIds", req.AppIds)
                .WithQueryParamOptional("itemIds", req.ItemIds)
                .WithQueryParamOptional("skus", req.Skus)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.OwnershipToken>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Queries entitlements for a user</summary>
        /// <remarks>
        /// <para>Queries entitlements for a user, with optional filtering by app type, entitlement class, name, features, or item. Returns paginated results using offset and limit.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:ENTITLEMENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>appType: Filters entitlements by application type.</description></item>
        /// <item><description>entitlementClazz: Filters entitlements by class (e.g., APP, GAME, DLC, ENTITLEMENT).</description></item>
        /// <item><description>entitlementName: Filters entitlements by name.</description></item>
        /// <item><description>features: Filters entitlements by feature tags.</description></item>
        /// <item><description>itemId: Filters entitlements by item ID.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // List — Queries entitlements for a user
        // GET /platform/public/namespaces/{namespace}/users/{userId}/entitlements
        public async Task<PlatformModels.EntitlementPagingSlicedResult> ListAsync(
            EntitlementsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/entitlements")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("appType", req.AppType)
                .WithQueryParamOptional("entitlementClazz", req.EntitlementClazz)
                .WithQueryParamOptional("entitlementName", req.EntitlementName)
                .WithQueryParamOptional("features", req.Features)
                .WithQueryParamOptional("itemId", req.ItemId)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.EntitlementPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a user's app entitlement by app ID</summary>
        /// <remarks>
        /// <para>Get user app entitlement by appId.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:ENTITLEMENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>appId: Application ID to look up the entitlement for.</description></item>
        /// </list>
        /// </remarks>
        // GetApp — Retrieves a user's app entitlement by app ID
        // GET /platform/public/namespaces/{namespace}/users/{userId}/entitlements/byAppId
        public async Task<PlatformModels.AppEntitlementInfo> GetAppAsync(
            EntitlementsGetAppRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/entitlements/byAppId")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParam("appId", req.AppId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.AppEntitlementInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Queries a user's app entitlements by application type</summary>
        /// <remarks>
        /// <para>Query app entitlements by appType. Other detail info: Returns: app entitlement pagination</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:ENTITLEMENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>appType: Application type to filter entitlements by (e.g., GAME, DLC, SOFTWARE).</description></item>
        /// </list>
        /// </remarks>
        // ListByAppType — Queries a user's app entitlements by application type
        // GET /platform/public/namespaces/{namespace}/users/{userId}/entitlements/byAppType
        public async Task<PlatformModels.AppEntitlementPagingSlicedResult> ListByAppTypeAsync(
            EntitlementsListByAppTypeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/entitlements/byAppType")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParam("appType", req.AppType)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.AppEntitlementPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves user entitlements by their identifiers</summary>
        /// <remarks>
        /// <para>Get user entitlements by ids.. Other detail info: Returns: entitlement list</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:ENTITLEMENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>availablePlatformOnly: When true, returns only entitlements available on the current platform.</description></item>
        /// <item><description>ids: Comma-separated list of entitlement IDs to retrieve.</description></item>
        /// </list>
        /// </remarks>
        // BulkGet — Retrieves user entitlements by their identifiers
        // GET /platform/public/namespaces/{namespace}/users/{userId}/entitlements/byIds
        public async Task<List<PlatformModels.EntitlementInfo>> BulkGetAsync(
            EntitlementsBulkGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/entitlements/byIds")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("availablePlatformOnly", req.AvailablePlatformOnly?.ToString().ToLower())
                .WithQueryParamOptional("ids", req.Ids)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.EntitlementInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves entitlement history for a user</summary>
        /// <remarks>
        /// <para>Retrieves the entitlement history for a user. Returns paginated results using offset and limit.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:ENTITLEMENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>endDate: Allowed format: \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}Z</description></item>
        /// <item><description>entitlementClazz: Filters history by entitlement class (e.g., APP, GAME, DLC, ENTITLEMENT).</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>startDate: Allowed format: \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}Z</description></item>
        /// </list>
        /// </remarks>
        // GetHistory — Retrieves entitlement history for a user
        // GET /platform/public/namespaces/{namespace}/users/{userId}/entitlements/history
        public async Task<List<PlatformModels.UserEntitlementHistoryPagingSlicedResult>> GetHistoryAsync(
            EntitlementsGetHistoryRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/entitlements/history")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("endDate", req.EndDate)
                .WithQueryParamOptional("entitlementClazz", req.EntitlementClazz)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("startDate", req.StartDate)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.UserEntitlementHistoryPagingSlicedResult>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Exists any user active entitlement</summary>
        /// <remarks>
        /// <para>Checks whether a user has any active entitlement for the specified item IDs, SKUs, or app IDs.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:ENTITLEMENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>appIds: Comma-separated list of app IDs to check ownership for.</description></item>
        /// <item><description>itemIds: Comma-separated list of item IDs to check ownership for.</description></item>
        /// <item><description>skus: Comma-separated list of SKUs to check ownership for.</description></item>
        /// </list>
        /// </remarks>
        // CheckOwnershipAny — Exists any user active entitlement
        // GET /platform/public/namespaces/{namespace}/users/{userId}/entitlements/ownership/any
        public async Task<PlatformModels.Ownership> CheckOwnershipAnyAsync(
            EntitlementsCheckOwnershipAnyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/entitlements/ownership/any")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("appIds", req.AppIds)
                .WithQueryParamOptional("itemIds", req.ItemIds)
                .WithQueryParamOptional("skus", req.Skus)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.Ownership>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Checks a user's ownership of a specific app entitlement</summary>
        /// <remarks>
        /// <para>Get user app entitlement ownership by appId.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:ENTITLEMENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>appId: Application ID to check ownership for.</description></item>
        /// </list>
        /// </remarks>
        // CheckOwnershipByAppId — Checks a user's ownership of a specific app entitlement
        // GET /platform/public/namespaces/{namespace}/users/{userId}/entitlements/ownership/byAppId
        public async Task<PlatformModels.Ownership> CheckOwnershipByAppIdAsync(
            EntitlementsCheckOwnershipByAppIdRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/entitlements/ownership/byAppId")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParam("appId", req.AppId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.Ownership>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Checks a user's entitlement ownership for a specific item</summary>
        /// <remarks>
        /// <para>Get user entitlement ownership by itemId.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:ENTITLEMENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>entitlementClazz: Entitlement class to filter by.</description></item>
        /// <item><description>itemId: Item ID to check ownership for.</description></item>
        /// </list>
        /// </remarks>
        // CheckOwnershipByItemId — Checks a user's entitlement ownership for a specific item
        // GET /platform/public/namespaces/{namespace}/users/{userId}/entitlements/ownership/byItemId
        public async Task<PlatformModels.TimedOwnership> CheckOwnershipByItemIdAsync(
            EntitlementsCheckOwnershipByItemIdRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/entitlements/ownership/byItemId")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParam("itemId", req.ItemId)
                .WithQueryParamOptional("entitlementClazz", req.EntitlementClazz)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.TimedOwnership>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Checks a user's entitlement ownership for multiple items</summary>
        /// <remarks>
        /// <para>Get user entitlement ownership by itemIds.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:ENTITLEMENT[READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>ids: Comma-separated list of item IDs to check ownership for.</description></item>
        /// </list>
        /// </remarks>
        // CheckOwnershipByItemIds — Checks a user's entitlement ownership for multiple items
        // GET /platform/public/namespaces/{namespace}/users/{userId}/entitlements/ownership/byItemIds
        public async Task<List<PlatformModels.EntitlementOwnership>> CheckOwnershipByItemIdsAsync(
            EntitlementsCheckOwnershipByItemIdsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/entitlements/ownership/byItemIds")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("ids", req.Ids)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.EntitlementOwnership>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Checks a user's entitlement ownership for a specific SKU</summary>
        /// <remarks>
        /// <para>Get user entitlement ownership by sku.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:ENTITLEMENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>entitlementClazz: Entitlement class to filter by.</description></item>
        /// <item><description>sku: Item SKU to check ownership for.</description></item>
        /// </list>
        /// </remarks>
        // CheckOwnershipBySku — Checks a user's entitlement ownership for a specific SKU
        // GET /platform/public/namespaces/{namespace}/users/{userId}/entitlements/ownership/bySku
        public async Task<PlatformModels.TimedOwnership> CheckOwnershipBySkuAsync(
            EntitlementsCheckOwnershipBySkuRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/entitlements/ownership/bySku")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParam("sku", req.Sku)
                .WithQueryParamOptional("entitlementClazz", req.EntitlementClazz)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.TimedOwnership>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a user entitlement by ID</summary>
        /// <remarks>
        /// <para>Get user entitlement. Other detail info: Returns: entitlement</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:ENTITLEMENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>entitlementId: Entitlement ID.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a user entitlement by ID
        // GET /platform/public/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}
        public async Task<PlatformModels.EntitlementInfo> GetAsync(
            EntitlementsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}")
                .WithPathParam("entitlementId", req.EntitlementId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.EntitlementInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Consumes a user entitlement</summary>
        /// <remarks>
        /// <para>Decrements the use count of a user entitlement. If the use count reaches 0, the entitlement status changes to CONSUMED. For OPTIONBOX entitlements, include the item ID in the request options.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:ENTITLEMENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>entitlementId: Entitlement ID.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Consume — Consumes a user entitlement
        // PUT /platform/public/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}/decrement
        public async Task<PlatformModels.EntitlementDecrementResult> ConsumeAsync(
            EntitlementsConsumeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}/decrement")
                .WithPathParam("entitlementId", req.EntitlementId)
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

            return JsonConvert.DeserializeObject<PlatformModels.EntitlementDecrementResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Sells a user entitlement</summary>
        /// <remarks>
        /// <para>Marks a user entitlement as sold. For consumable entitlements with a use count of 0, the status changes to CONSUMED. For durable entitlements, the status changes to SOLD.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:ENTITLEMENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>entitlementId: Entitlement ID.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Sell — Sells a user entitlement
        // PUT /platform/public/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}/sell
        public async Task<PlatformModels.EntitlementSoldResult> SellAsync(
            EntitlementsSellRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}/sell")
                .WithPathParam("entitlementId", req.EntitlementId)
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

            return JsonConvert.DeserializeObject<PlatformModels.EntitlementSoldResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Splits a user entitlement into two</summary>
        /// <remarks>
        /// <para>Splits a specified use count from an entitlement and creates a new entitlement with the split use count. Returns the updated entitlement.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:ENTITLEMENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>entitlementId: Entitlement ID.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Split — Splits a user entitlement into two
        // PUT /platform/public/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}/split
        public async Task<PlatformModels.EntitlementSplitResult> SplitAsync(
            EntitlementsSplitRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}/split")
                .WithPathParam("entitlementId", req.EntitlementId)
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

            return JsonConvert.DeserializeObject<PlatformModels.EntitlementSplitResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Transfers use count from one entitlement to another</summary>
        /// <remarks>
        /// <para>Transfers a specified use count from one entitlement to another. Returns the updated entitlement.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:ENTITLEMENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>entitlementId: Source entitlement ID.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Transfer — Transfers use count from one entitlement to another
        // PUT /platform/public/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}/transfer
        public async Task<PlatformModels.EntitlementTransferResult> TransferAsync(
            EntitlementsTransferRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}/transfer")
                .WithPathParam("entitlementId", req.EntitlementId)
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

            return JsonConvert.DeserializeObject<PlatformModels.EntitlementTransferResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminEntitlementsListAllRequest — Queries entitlements across the namespace
    // GET /platform/admin/namespaces/{namespace}/entitlements
    public class AdminEntitlementsListAllRequest
    {
        // Optional
        public string Namespace { get; set; }
        public bool? ActiveOnly { get; set; }
        public string AppType { get; set; }
        public string EntitlementClazz { get; set; }
        public string EntitlementName { get; set; }
        public List<string> ItemId { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public string Origin { get; set; }
        public string UserId { get; set; }

        public AdminEntitlementsListAllRequest()
        {
        }
    }

    // AdminEntitlementsListAllByItemIdsRequest — Queries entitlements filtered by item identifiers
    // GET /platform/admin/namespaces/{namespace}/entitlements/byItemIds
    public class AdminEntitlementsListAllByItemIdsRequest
    {
        // Optional
        public string Namespace { get; set; }
        public bool? ActiveOnly { get; set; }
        public List<string> ItemIds { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }

        public AdminEntitlementsListAllByItemIdsRequest()
        {
        }
    }

    // AdminEntitlementsEnableOriginRequest — Enables the entitlement origin tracking feature
    // PUT /platform/admin/namespaces/{namespace}/entitlements/config/entitlementOrigin/enable
    public class AdminEntitlementsEnableOriginRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminEntitlementsEnableOriginRequest()
        {
        }
    }

    // AdminEntitlementsGetConfigInfoRequest — Retrieves entitlement configuration information
    // GET /platform/admin/namespaces/{namespace}/entitlements/config/info
    public class AdminEntitlementsGetConfigInfoRequest
    {
        // Optional
        public string Namespace { get; set; }
        public bool? WithoutCache { get; set; }

        public AdminEntitlementsGetConfigInfoRequest()
        {
        }
    }

    // AdminEntitlementsBulkGrantRequest — Grants entitlements to multiple users in bulk
    // POST /platform/admin/namespaces/{namespace}/entitlements/grant
    public class AdminEntitlementsBulkGrantRequest
    {
        // Required
        public PlatformModels.BulkEntitlementGrantRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminEntitlementsBulkGrantRequest(PlatformModels.BulkEntitlementGrantRequest body)
        {
            Body = body;
        }
    }

    // AdminEntitlementsBulkRevokeRequest — Revokes entitlements in bulk by their identifiers
    // POST /platform/admin/namespaces/{namespace}/entitlements/revoke
    public class AdminEntitlementsBulkRevokeRequest
    {
        // Required
        public List<string> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminEntitlementsBulkRevokeRequest(List<string> body)
        {
            Body = body;
        }
    }

    // AdminEntitlementsGetByIdRequest — Retrieves an entitlement by its identifier
    // GET /platform/admin/namespaces/{namespace}/entitlements/{entitlementId}
    public class AdminEntitlementsGetByIdRequest
    {
        // Required
        public string EntitlementId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminEntitlementsGetByIdRequest(string entitlementId)
        {
            EntitlementId = entitlementId;
        }
    }

    // AdminEntitlementsCheckPlaystationOwnershipRequest — Checks PSN entitlement ownership by entitlement label
    // POST /platform/admin/namespaces/{namespace}/platforms/psn/entitlements/{entitlementLabel}/ownership
    public class AdminEntitlementsCheckPlaystationOwnershipRequest
    {
        // Required
        public string EntitlementLabel { get; }
        public PlatformModels.PsnEntitlementOwnershipRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminEntitlementsCheckPlaystationOwnershipRequest(string entitlementLabel, PlatformModels.PsnEntitlementOwnershipRequest body)
        {
            EntitlementLabel = entitlementLabel;
            Body = body;
        }
    }

    // AdminEntitlementsCheckXboxOwnershipRequest — Checks Xbox entitlement ownership by product SKU
    // POST /platform/admin/namespaces/{namespace}/platforms/xbl/entitlements/{productSku}/ownership
    public class AdminEntitlementsCheckXboxOwnershipRequest
    {
        // Required
        public string ProductSku { get; }
        public PlatformModels.XblEntitlementOwnershipRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminEntitlementsCheckXboxOwnershipRequest(string productSku, PlatformModels.XblEntitlementOwnershipRequest body)
        {
            ProductSku = productSku;
            Body = body;
        }
    }

    // AdminEntitlementsGetConfigRequest — Retrieves the platform entitlement config list
    // GET /platform/admin/namespaces/{namespace}/platforms/{platform}/entitlement/config
    public class AdminEntitlementsGetConfigRequest
    {
        // Required
        public string Platform { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminEntitlementsGetConfigRequest(string platform)
        {
            Platform = platform;
        }
    }

    // AdminEntitlementsUpdateConfigRequest — Updates the platform entitlement config
    // PUT /platform/admin/namespaces/{namespace}/platforms/{platform}/entitlement/config
    public class AdminEntitlementsUpdateConfigRequest
    {
        // Required
        public string Platform { get; }
        public PlatformModels.EntitlementPlatformConfigUpdate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminEntitlementsUpdateConfigRequest(string platform, PlatformModels.EntitlementPlatformConfigUpdate body)
        {
            Platform = platform;
            Body = body;
        }
    }

    // AdminEntitlementsListRequest — Queries user entitlements
    // GET /platform/admin/namespaces/{namespace}/users/{userId}/entitlements
    public class AdminEntitlementsListRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? ActiveOnly { get; set; }
        public string AppType { get; set; }
        public string CollectionId { get; set; }
        public string EntitlementClazz { get; set; }
        public string EntitlementName { get; set; }
        public List<string> Features { get; set; }
        public bool? FuzzyMatchName { get; set; }
        public bool? IgnoreActiveDate { get; set; }
        public List<string> ItemId { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public string Origin { get; set; }

        public AdminEntitlementsListRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminEntitlementsGrantRequest — Grants entitlements to a user
    // POST /platform/admin/namespaces/{namespace}/users/{userId}/entitlements
    public class AdminEntitlementsGrantRequest
    {
        // Required
        public string UserId { get; }
        public List<PlatformModels.EntitlementGrant> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminEntitlementsGrantRequest(string userId, List<PlatformModels.EntitlementGrant> body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminEntitlementsGetAppRequest — Retrieves user app entitlement by app ID
    // GET /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/byAppId
    public class AdminEntitlementsGetAppRequest
    {
        // Required
        public string UserId { get; }
        public string AppId { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? ActiveOnly { get; set; }

        public AdminEntitlementsGetAppRequest(string userId, string appId)
        {
            UserId = userId;
            AppId = appId;
        }
    }

    // AdminEntitlementsListByAppTypeRequest — Queries app entitlements by app type
    // GET /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/byAppType
    public class AdminEntitlementsListByAppTypeRequest
    {
        // Required
        public string UserId { get; }
        public string AppType { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? ActiveOnly { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }

        public AdminEntitlementsListByAppTypeRequest(string userId, string appType)
        {
            UserId = userId;
            AppType = appType;
        }
    }

    // AdminEntitlementsBulkGetRequest — Retrieves user entitlements by IDs
    // GET /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/byIds
    public class AdminEntitlementsBulkGetRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public List<string> Ids { get; set; }

        public AdminEntitlementsBulkGetRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminEntitlementsGetItemRequest — Retrieves user entitlement by item ID
    // GET /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/byItemId
    public class AdminEntitlementsGetItemRequest
    {
        // Required
        public string UserId { get; }
        public string ItemId { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? ActiveOnly { get; set; }
        public string EntitlementClazz { get; set; }
        public string Platform { get; set; }

        public AdminEntitlementsGetItemRequest(string userId, string itemId)
        {
            UserId = userId;
            ItemId = itemId;
        }
    }

    // AdminEntitlementsListItemsRequest — Retrieves user entitlements by item IDs
    // GET /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/byItemIds
    public class AdminEntitlementsListItemsRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public List<string> Ids { get; set; }
        public string Platform { get; set; }

        public AdminEntitlementsListItemsRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminEntitlementsGetSkuRequest — Retrieves user entitlement by SKU
    // GET /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/bySku
    public class AdminEntitlementsGetSkuRequest
    {
        // Required
        public string UserId { get; }
        public string Sku { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? ActiveOnly { get; set; }
        public string EntitlementClazz { get; set; }
        public string Platform { get; set; }

        public AdminEntitlementsGetSkuRequest(string userId, string sku)
        {
            UserId = userId;
            Sku = sku;
        }
    }

    // AdminEntitlementsCheckOwnershipAnyRequest — Exists any user active entitlement
    // GET /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/ownership/any
    public class AdminEntitlementsCheckOwnershipAnyRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public List<string> AppIds { get; set; }
        public List<string> ItemIds { get; set; }
        public string Platform { get; set; }
        public List<string> Skus { get; set; }

        public AdminEntitlementsCheckOwnershipAnyRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminEntitlementsCheckOwnershipAnyItemRequest — Exists any user active entitlement
    // GET /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/ownership/anyOf
    public class AdminEntitlementsCheckOwnershipAnyItemRequest
    {
        // Required
        public string UserId { get; }
        public List<string> ItemIds { get; }

        // Optional
        public string Namespace { get; set; }
        public string Platform { get; set; }

        public AdminEntitlementsCheckOwnershipAnyItemRequest(string userId, List<string> itemIds)
        {
            UserId = userId;
            ItemIds = itemIds;
        }
    }

    // AdminEntitlementsCheckOwnershipByAppIdRequest — Retrieves user app entitlement ownership by app ID
    // GET /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/ownership/byAppId
    public class AdminEntitlementsCheckOwnershipByAppIdRequest
    {
        // Required
        public string UserId { get; }
        public string AppId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminEntitlementsCheckOwnershipByAppIdRequest(string userId, string appId)
        {
            UserId = userId;
            AppId = appId;
        }
    }

    // AdminEntitlementsCheckOwnershipByItemIdRequest — Retrieves user entitlement ownership by item ID
    // GET /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/ownership/byItemId
    public class AdminEntitlementsCheckOwnershipByItemIdRequest
    {
        // Required
        public string UserId { get; }
        public string ItemId { get; }

        // Optional
        public string Namespace { get; set; }
        public string EntitlementClazz { get; set; }
        public string Platform { get; set; }

        public AdminEntitlementsCheckOwnershipByItemIdRequest(string userId, string itemId)
        {
            UserId = userId;
            ItemId = itemId;
        }
    }

    // AdminEntitlementsCheckOwnershipByItemIdsRequest — Retrieves user entitlement ownership by item IDs
    // GET /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/ownership/byItemIds
    public class AdminEntitlementsCheckOwnershipByItemIdsRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public List<string> Ids { get; set; }
        public string Platform { get; set; }

        public AdminEntitlementsCheckOwnershipByItemIdsRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminEntitlementsCheckOwnershipBySkuRequest — Retrieves user entitlement ownership by SKU
    // GET /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/ownership/bySku
    public class AdminEntitlementsCheckOwnershipBySkuRequest
    {
        // Required
        public string UserId { get; }
        public string Sku { get; }

        // Optional
        public string Namespace { get; set; }
        public string EntitlementClazz { get; set; }
        public string Platform { get; set; }

        public AdminEntitlementsCheckOwnershipBySkuRequest(string userId, string sku)
        {
            UserId = userId;
            Sku = sku;
        }
    }

    // AdminEntitlementsRevokeAllRequest — Revokes all entitlements for a user
    // PUT /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/revoke
    public class AdminEntitlementsRevokeAllRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminEntitlementsRevokeAllRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminEntitlementsRevokeByIdsRequest — Revokes user entitlements by IDs
    // PUT /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/revoke/byIds
    public class AdminEntitlementsRevokeByIdsRequest
    {
        // Required
        public string UserId { get; }
        public string EntitlementIds { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminEntitlementsRevokeByIdsRequest(string userId, string entitlementIds)
        {
            UserId = userId;
            EntitlementIds = entitlementIds;
        }
    }

    // AdminEntitlementsGetRequest — Retrieves a user entitlement
    // GET /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}
    public class AdminEntitlementsGetRequest
    {
        // Required
        public string EntitlementId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminEntitlementsGetRequest(string entitlementId, string userId)
        {
            EntitlementId = entitlementId;
            UserId = userId;
        }
    }

    // AdminEntitlementsUpdateRequest — Updates a user entitlement
    // PUT /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}
    public class AdminEntitlementsUpdateRequest
    {
        // Required
        public string EntitlementId { get; }
        public string UserId { get; }
        public PlatformModels.EntitlementUpdate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminEntitlementsUpdateRequest(string entitlementId, string userId, PlatformModels.EntitlementUpdate body)
        {
            EntitlementId = entitlementId;
            UserId = userId;
            Body = body;
        }
    }

    // AdminEntitlementsConsumeRequest — Consumes a user entitlement
    // PUT /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}/decrement
    public class AdminEntitlementsConsumeRequest
    {
        // Required
        public string EntitlementId { get; }
        public string UserId { get; }
        public PlatformModels.AdminEntitlementDecrement Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminEntitlementsConsumeRequest(string entitlementId, string userId, PlatformModels.AdminEntitlementDecrement body)
        {
            EntitlementId = entitlementId;
            UserId = userId;
            Body = body;
        }
    }

    // AdminEntitlementsDisableRequest — Disables a user entitlement
    // PUT /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}/disable
    public class AdminEntitlementsDisableRequest
    {
        // Required
        public string EntitlementId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminEntitlementsDisableRequest(string entitlementId, string userId)
        {
            EntitlementId = entitlementId;
            UserId = userId;
        }
    }

    // AdminEntitlementsEnableRequest — Enables a user entitlement
    // PUT /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}/enable
    public class AdminEntitlementsEnableRequest
    {
        // Required
        public string EntitlementId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminEntitlementsEnableRequest(string entitlementId, string userId)
        {
            EntitlementId = entitlementId;
            UserId = userId;
        }
    }

    // AdminEntitlementsGetHistoryRequest — Retrieves user entitlement history
    // GET /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}/history
    public class AdminEntitlementsGetHistoryRequest
    {
        // Required
        public string EntitlementId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminEntitlementsGetHistoryRequest(string entitlementId, string userId)
        {
            EntitlementId = entitlementId;
            UserId = userId;
        }
    }

    // AdminEntitlementsRevokeRequest — Revokes a user entitlement
    // PUT /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}/revoke
    public class AdminEntitlementsRevokeRequest
    {
        // Required
        public string EntitlementId { get; }
        public string UserId { get; }
        public PlatformModels.EntitlementRevokeRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminEntitlementsRevokeRequest(string entitlementId, string userId, PlatformModels.EntitlementRevokeRequest body)
        {
            EntitlementId = entitlementId;
            UserId = userId;
            Body = body;
        }
    }

    // AdminEntitlementsRevokeByUseCountRequest — Revokes a specified use count of a user entitlement
    // POST /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}/revoke/byUseCount
    public class AdminEntitlementsRevokeByUseCountRequest
    {
        // Required
        public string EntitlementId { get; }
        public string UserId { get; }
        public PlatformModels.RevokeUseCountRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminEntitlementsRevokeByUseCountRequest(string entitlementId, string userId, PlatformModels.RevokeUseCountRequest body)
        {
            EntitlementId = entitlementId;
            UserId = userId;
            Body = body;
        }
    }

    // AdminEntitlementsCheckRevocationRequest — Checks if a user entitlement is eligible for use-count revocation
    // GET /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}/revoke/byUseCount/preCheck
    public class AdminEntitlementsCheckRevocationRequest
    {
        // Required
        public string EntitlementId { get; }
        public string UserId { get; }
        public int Quantity { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminEntitlementsCheckRevocationRequest(string entitlementId, string userId, int quantity)
        {
            EntitlementId = entitlementId;
            UserId = userId;
            Quantity = quantity;
        }
    }

    // AdminEntitlementsSellRequest — Sells a user entitlement
    // PUT /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}/sell
    public class AdminEntitlementsSellRequest
    {
        // Required
        public string EntitlementId { get; }
        public string UserId { get; }
        public PlatformModels.AdminEntitlementSoldRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminEntitlementsSellRequest(string entitlementId, string userId, PlatformModels.AdminEntitlementSoldRequest body)
        {
            EntitlementId = entitlementId;
            UserId = userId;
            Body = body;
        }
    }


    // AdminEntitlementsResource — admin-scoped entitlements operations.
    public class AdminEntitlementsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminEntitlementsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Queries entitlements across the namespace</summary>
        /// <remarks>
        /// <para>Lists entitlements across the namespace. Supports filtering by user, item, entitlement class, and origin. Returns paginated results using offset and limit.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ENTITLEMENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>activeOnly: Filters results to active entitlements only when true.</description></item>
        /// <item><description>appType: Application type to filter entitlements by.</description></item>
        /// <item><description>entitlementClazz: Entitlement class to filter results by.</description></item>
        /// <item><description>entitlementName: Entitlement name to filter results by.</description></item>
        /// <item><description>itemId: Item identifier to filter entitlements by.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>origin: Platform origin to filter entitlements by.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // ListAll — Queries entitlements across the namespace
        // GET /platform/admin/namespaces/{namespace}/entitlements
        public async Task<PlatformModels.EntitlementPagingSlicedResult> ListAllAsync(
            AdminEntitlementsListAllRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/entitlements")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("activeOnly", req.ActiveOnly?.ToString().ToLower())
                .WithQueryParamOptional("appType", req.AppType)
                .WithQueryParamOptional("entitlementClazz", req.EntitlementClazz)
                .WithQueryParamOptional("entitlementName", req.EntitlementName)
                .WithQueryParamOptional("itemId", req.ItemId)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("origin", req.Origin)
                .WithQueryParamOptional("userId", req.UserId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.EntitlementPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Queries entitlements filtered by item identifiers</summary>
        /// <remarks>
        /// <para>Lists entitlements matching one or more item identifiers. Returns paginated results using offset and limit.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ENTITLEMENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>activeOnly: Filters results to active entitlements only when true.</description></item>
        /// <item><description>itemIds: Comma-separated list of item identifiers to filter by.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListAllByItemIds — Queries entitlements filtered by item identifiers
        // GET /platform/admin/namespaces/{namespace}/entitlements/byItemIds
        public async Task<PlatformModels.EntitlementPagingSlicedResult> ListAllByItemIdsAsync(
            AdminEntitlementsListAllByItemIdsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/entitlements/byItemIds")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("activeOnly", req.ActiveOnly?.ToString().ToLower())
                .WithQueryParamOptional("itemIds", req.ItemIds)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.EntitlementPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Enables the entitlement origin tracking feature</summary>
        /// <remarks>
        /// <para>Enable Entitlement origin feature. Other detail info: Returns: entitlement info</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ENTITLEMENT:CONFIG[UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // EnableOrigin — Enables the entitlement origin tracking feature
        // PUT /platform/admin/namespaces/{namespace}/entitlements/config/entitlementOrigin/enable
        public async Task<PlatformModels.EntitlementConfigInfo> EnableOriginAsync(
            AdminEntitlementsEnableOriginRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/entitlements/config/entitlementOrigin/enable")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.EntitlementConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves entitlement configuration information</summary>
        /// <remarks>
        /// <para>Get entitlement config info. Other detail info: Returns: entitlement info</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ENTITLEMENT:CONFIG[READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>withoutCache: When true, bypasses the cache and fetches the latest configuration directly.</description></item>
        /// </list>
        /// </remarks>
        // GetConfigInfo — Retrieves entitlement configuration information
        // GET /platform/admin/namespaces/{namespace}/entitlements/config/info
        public async Task<PlatformModels.EntitlementConfigInfo> GetConfigInfoAsync(
            AdminEntitlementsGetConfigInfoRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/entitlements/config/info")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("withoutCache", req.WithoutCache?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.EntitlementConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Grants entitlements to multiple users in bulk</summary>
        /// <remarks>
        /// <para>Grants entitlements to multiple users in a single request. Any skipped grant counts as a failure. Supports APP, INGAMEITEM, CODE, SUBSCRIPTION, MEDIA, OPTIONBOX, and LOOTBOX item types.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ENTITLEMENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkGrant — Grants entitlements to multiple users in bulk
        // POST /platform/admin/namespaces/{namespace}/entitlements/grant
        public async Task<PlatformModels.BulkEntitlementGrantResult> BulkGrantAsync(
            AdminEntitlementsBulkGrantRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/entitlements/grant")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.BulkEntitlementGrantResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Revokes entitlements in bulk by their identifiers</summary>
        /// <remarks>
        /// <para>Revokes entitlements in bulk by their identifiers. Skipped revocations count as failures.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ENTITLEMENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkRevoke — Revokes entitlements in bulk by their identifiers
        // POST /platform/admin/namespaces/{namespace}/entitlements/revoke
        public async Task<PlatformModels.BulkEntitlementRevokeResult> BulkRevokeAsync(
            AdminEntitlementsBulkRevokeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/entitlements/revoke")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.BulkEntitlementRevokeResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves an entitlement by its identifier</summary>
        /// <remarks>
        /// <para>Get entitlement. Other detail info: Returns: entitlement</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ENTITLEMENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>entitlementId: Entitlement identifier.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetById — Retrieves an entitlement by its identifier
        // GET /platform/admin/namespaces/{namespace}/entitlements/{entitlementId}
        public async Task<PlatformModels.EntitlementInfo> GetByIdAsync(
            AdminEntitlementsGetByIdRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/entitlements/{entitlementId}")
                .WithPathParam("entitlementId", req.EntitlementId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.EntitlementInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Checks PSN entitlement ownership by entitlement label</summary>
        /// <remarks>
        /// <para>Get user psn entitlement ownership by entitlement label.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:INTEGRATION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>entitlementLabel: PSN entitlement label to check ownership for.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // CheckPlaystationOwnership — Checks PSN entitlement ownership by entitlement label
        // POST /platform/admin/namespaces/{namespace}/platforms/psn/entitlements/{entitlementLabel}/ownership
        public async Task<PlatformModels.Ownership> CheckPlaystationOwnershipAsync(
            AdminEntitlementsCheckPlaystationOwnershipRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/platforms/psn/entitlements/{entitlementLabel}/ownership")
                .WithPathParam("entitlementLabel", req.EntitlementLabel)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.Ownership>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Checks Xbox entitlement ownership by product SKU</summary>
        /// <remarks>
        /// <para>Get Xbox entitlement ownership by product sku.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:INTEGRATION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>productSku: Xbox product SKU to check ownership for.</description></item>
        /// </list>
        /// </remarks>
        // CheckXboxOwnership — Checks Xbox entitlement ownership by product SKU
        // POST /platform/admin/namespaces/{namespace}/platforms/xbl/entitlements/{productSku}/ownership
        public async Task<PlatformModels.PlatformOwnership> CheckXboxOwnershipAsync(
            AdminEntitlementsCheckXboxOwnershipRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/platforms/xbl/entitlements/{productSku}/ownership")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("productSku", req.ProductSku)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PlatformOwnership>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves the platform entitlement config list</summary>
        /// <remarks>
        /// <para>Get platform entitlement config list. Other detail info: Returns: entitlement info</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ENTITLEMENT:CONFIG[READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platform: Platform identifier (e.g., Steam, PlayStation, Xbox).</description></item>
        /// </list>
        /// </remarks>
        // GetConfig — Retrieves the platform entitlement config list
        // GET /platform/admin/namespaces/{namespace}/platforms/{platform}/entitlement/config
        public async Task<PlatformModels.EntitlementPlatformConfigInfo> GetConfigAsync(
            AdminEntitlementsGetConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/platforms/{platform}/entitlement/config")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("platform", req.Platform)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.EntitlementPlatformConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the platform entitlement config</summary>
        /// <remarks>
        /// <para>Update platform entitlement config. Other detail info: Returns: platform entitlement config</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ENTITLEMENT:CONFIG[UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platform: Platform identifier to update the config for.</description></item>
        /// </list>
        /// </remarks>
        // UpdateConfig — Updates the platform entitlement config
        // PUT /platform/admin/namespaces/{namespace}/platforms/{platform}/entitlement/config
        public async Task<PlatformModels.EntitlementPlatformConfigInfo> UpdateConfigAsync(
            AdminEntitlementsUpdateConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/platforms/{platform}/entitlement/config")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("platform", req.Platform)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.EntitlementPlatformConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Queries user entitlements</summary>
        /// <remarks>
        /// <para>Queries entitlements for a specific user. Returns paginated results using offset and limit.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:ENTITLEMENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>activeOnly: When true, returns only active entitlements.</description></item>
        /// <item><description>appType: Application type filter.</description></item>
        /// <item><description>collectionId: Collection identifier filter.</description></item>
        /// <item><description>entitlementClazz: Entitlement class filter.</description></item>
        /// <item><description>entitlementName: Entitlement name filter.</description></item>
        /// <item><description>features: Feature tag filter.</description></item>
        /// <item><description>fuzzyMatchName: When true, uses fuzzy matching for the entitlement name.</description></item>
        /// <item><description>ignoreActiveDate: This param will work only with activeOnly=true. When fetching entitlement with active status, this param will ignore the startDate and endDate of an entitlement.</description></item>
        /// <item><description>itemId: Item identifier filter.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>origin: Entitlement origin filter.</description></item>
        /// </list>
        /// </remarks>
        // List — Queries user entitlements
        // GET /platform/admin/namespaces/{namespace}/users/{userId}/entitlements
        public async Task<PlatformModels.EntitlementPagingSlicedResult> ListAsync(
            AdminEntitlementsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/entitlements")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("activeOnly", req.ActiveOnly?.ToString().ToLower())
                .WithQueryParamOptional("appType", req.AppType)
                .WithQueryParamOptional("collectionId", req.CollectionId)
                .WithQueryParamOptional("entitlementClazz", req.EntitlementClazz)
                .WithQueryParamOptional("entitlementName", req.EntitlementName)
                .WithQueryParamOptional("features", req.Features)
                .WithQueryParamOptional("fuzzyMatchName", req.FuzzyMatchName?.ToString().ToLower())
                .WithQueryParamOptional("ignoreActiveDate", req.IgnoreActiveDate?.ToString().ToLower())
                .WithQueryParamOptional("itemId", req.ItemId)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("origin", req.Origin)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.EntitlementPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Grants entitlements to a user</summary>
        /// <remarks>
        /// <para>Grants entitlements to a user for supported item types: APP, INGAMEITEM, CODE, SUBSCRIPTION, MEDIA, OPTIONBOX, and LOOTBOX. The operation skips unsupported item types. Use the fulfillment operation to grant other item types such as COINS.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:ENTITLEMENT [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Grant — Grants entitlements to a user
        // POST /platform/admin/namespaces/{namespace}/users/{userId}/entitlements
        public async Task<List<PlatformModels.StackableEntitlementInfo>> GrantAsync(
            AdminEntitlementsGrantRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/entitlements")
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

            return JsonConvert.DeserializeObject<List<PlatformModels.StackableEntitlementInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves user app entitlement by app ID</summary>
        /// <remarks>
        /// <para>Get user app entitlement by appId.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:ENTITLEMENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>activeOnly: When true, returns only active entitlements.</description></item>
        /// <item><description>appId: Application identifier filter.</description></item>
        /// </list>
        /// </remarks>
        // GetApp — Retrieves user app entitlement by app ID
        // GET /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/byAppId
        public async Task<PlatformModels.AppEntitlementInfo> GetAppAsync(
            AdminEntitlementsGetAppRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/entitlements/byAppId")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParam("appId", req.AppId)
                .WithQueryParamOptional("activeOnly", req.ActiveOnly?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.AppEntitlementInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Queries app entitlements by app type</summary>
        /// <remarks>
        /// <para>Query app entitlements by appType. Other detail info: Returns: app entitlement pagination</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:ENTITLEMENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>activeOnly: When true, returns only active entitlements.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>appType: Application type filter.</description></item>
        /// </list>
        /// </remarks>
        // ListByAppType — Queries app entitlements by app type
        // GET /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/byAppType
        public async Task<PlatformModels.AppEntitlementPagingSlicedResult> ListByAppTypeAsync(
            AdminEntitlementsListByAppTypeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/entitlements/byAppType")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParam("appType", req.AppType)
                .WithQueryParamOptional("activeOnly", req.ActiveOnly?.ToString().ToLower())
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.AppEntitlementPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves user entitlements by IDs</summary>
        /// <remarks>
        /// <para>Get user entitlements by ids. This will return all entitlements regardless of its status Other detail info: Returns: entitlement list</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:ENTITLEMENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>ids: Comma-separated list of entitlement identifiers.</description></item>
        /// </list>
        /// </remarks>
        // BulkGet — Retrieves user entitlements by IDs
        // GET /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/byIds
        public async Task<List<PlatformModels.EntitlementInfo>> BulkGetAsync(
            AdminEntitlementsBulkGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/entitlements/byIds")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("ids", req.Ids)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.EntitlementInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves user entitlement by item ID</summary>
        /// <remarks>
        /// <para>Get user entitlement by itemId.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:ENTITLEMENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>activeOnly: When true, returns only active entitlements.</description></item>
        /// <item><description>entitlementClazz: Entitlement class filter.</description></item>
        /// <item><description>platform: Platform filter.</description></item>
        /// <item><description>itemId: Item identifier filter.</description></item>
        /// </list>
        /// </remarks>
        // GetItem — Retrieves user entitlement by item ID
        // GET /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/byItemId
        public async Task<PlatformModels.EntitlementInfo> GetItemAsync(
            AdminEntitlementsGetItemRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/entitlements/byItemId")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParam("itemId", req.ItemId)
                .WithQueryParamOptional("activeOnly", req.ActiveOnly?.ToString().ToLower())
                .WithQueryParamOptional("entitlementClazz", req.EntitlementClazz)
                .WithQueryParamOptional("platform", req.Platform)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.EntitlementInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves user entitlements by item IDs</summary>
        /// <remarks>
        /// <para>Get user entitlements by itemIds.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:ENTITLEMENT[READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>ids: Comma-separated list of item identifiers.</description></item>
        /// <item><description>platform: Platform filter.</description></item>
        /// </list>
        /// </remarks>
        // ListItems — Retrieves user entitlements by item IDs
        // GET /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/byItemIds
        public async Task<List<PlatformModels.EntitlementInfo>> ListItemsAsync(
            AdminEntitlementsListItemsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/entitlements/byItemIds")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("ids", req.Ids)
                .WithQueryParamOptional("platform", req.Platform)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.EntitlementInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves user entitlement by SKU</summary>
        /// <remarks>
        /// <para>Get user entitlement by sku.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:ENTITLEMENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>activeOnly: When true, returns only active entitlements.</description></item>
        /// <item><description>entitlementClazz: Entitlement class filter.</description></item>
        /// <item><description>platform: Platform filter.</description></item>
        /// <item><description>sku: Item SKU filter.</description></item>
        /// </list>
        /// </remarks>
        // GetSku — Retrieves user entitlement by SKU
        // GET /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/bySku
        public async Task<PlatformModels.EntitlementInfo> GetSkuAsync(
            AdminEntitlementsGetSkuRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/entitlements/bySku")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParam("sku", req.Sku)
                .WithQueryParamOptional("activeOnly", req.ActiveOnly?.ToString().ToLower())
                .WithQueryParamOptional("entitlementClazz", req.EntitlementClazz)
                .WithQueryParamOptional("platform", req.Platform)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.EntitlementInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Exists any user active entitlement</summary>
        /// <remarks>
        /// <para>Exists any user active entitlement of specified itemIds, skus and appIds</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:ENTITLEMENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>appIds: Application identifier filter.</description></item>
        /// <item><description>itemIds: Item identifier filter.</description></item>
        /// <item><description>platform: Platform filter.</description></item>
        /// <item><description>skus: Item SKU filter.</description></item>
        /// </list>
        /// </remarks>
        // CheckOwnershipAny — Exists any user active entitlement
        // GET /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/ownership/any
        public async Task<PlatformModels.Ownership> CheckOwnershipAnyAsync(
            AdminEntitlementsCheckOwnershipAnyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/entitlements/ownership/any")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("appIds", req.AppIds)
                .WithQueryParamOptional("itemIds", req.ItemIds)
                .WithQueryParamOptional("platform", req.Platform)
                .WithQueryParamOptional("skus", req.Skus)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.Ownership>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Exists any user active entitlement</summary>
        /// <remarks>
        /// <para>Exists any user active entitlement of specified items.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:ENTITLEMENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>platform: Platform filter.</description></item>
        /// <item><description>itemIds: Item identifier filter.</description></item>
        /// </list>
        /// </remarks>
        // CheckOwnershipAnyItem — Exists any user active entitlement
        // GET /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/ownership/anyOf
        public async Task<PlatformModels.Ownership> CheckOwnershipAnyItemAsync(
            AdminEntitlementsCheckOwnershipAnyItemRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/entitlements/ownership/anyOf")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParam("itemIds", req.ItemIds.ToString())
                .WithQueryParamOptional("platform", req.Platform)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.Ownership>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves user app entitlement ownership by app ID</summary>
        /// <remarks>
        /// <para>Get user app entitlement ownership by appId.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:ENTITLEMENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>appId: Application identifier.</description></item>
        /// </list>
        /// </remarks>
        // CheckOwnershipByAppId — Retrieves user app entitlement ownership by app ID
        // GET /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/ownership/byAppId
        public async Task<PlatformModels.Ownership> CheckOwnershipByAppIdAsync(
            AdminEntitlementsCheckOwnershipByAppIdRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/entitlements/ownership/byAppId")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParam("appId", req.AppId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.Ownership>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves user entitlement ownership by item ID</summary>
        /// <remarks>
        /// <para>Get user entitlement ownership by itemId.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:ENTITLEMENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>entitlementClazz: Entitlement class filter.</description></item>
        /// <item><description>platform: Platform filter.</description></item>
        /// <item><description>itemId: Item identifier.</description></item>
        /// </list>
        /// </remarks>
        // CheckOwnershipByItemId — Retrieves user entitlement ownership by item ID
        // GET /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/ownership/byItemId
        public async Task<PlatformModels.TimedOwnership> CheckOwnershipByItemIdAsync(
            AdminEntitlementsCheckOwnershipByItemIdRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/entitlements/ownership/byItemId")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParam("itemId", req.ItemId)
                .WithQueryParamOptional("entitlementClazz", req.EntitlementClazz)
                .WithQueryParamOptional("platform", req.Platform)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.TimedOwnership>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves user entitlement ownership by item IDs</summary>
        /// <remarks>
        /// <para>Get user entitlement ownership by itemIds.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:ENTITLEMENT[READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>ids: Comma-separated list of item identifiers.</description></item>
        /// <item><description>platform: Platform filter.</description></item>
        /// </list>
        /// </remarks>
        // CheckOwnershipByItemIds — Retrieves user entitlement ownership by item IDs
        // GET /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/ownership/byItemIds
        public async Task<List<PlatformModels.EntitlementOwnership>> CheckOwnershipByItemIdsAsync(
            AdminEntitlementsCheckOwnershipByItemIdsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/entitlements/ownership/byItemIds")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("ids", req.Ids)
                .WithQueryParamOptional("platform", req.Platform)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.EntitlementOwnership>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves user entitlement ownership by SKU</summary>
        /// <remarks>
        /// <para>Get user entitlement ownership by sku.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:ENTITLEMENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>entitlementClazz: Entitlement class filter.</description></item>
        /// <item><description>platform: Platform filter.</description></item>
        /// <item><description>sku: Item SKU filter.</description></item>
        /// </list>
        /// </remarks>
        // CheckOwnershipBySku — Retrieves user entitlement ownership by SKU
        // GET /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/ownership/bySku
        public async Task<PlatformModels.TimedOwnership> CheckOwnershipBySkuAsync(
            AdminEntitlementsCheckOwnershipBySkuRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/entitlements/ownership/bySku")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParam("sku", req.Sku)
                .WithQueryParamOptional("entitlementClazz", req.EntitlementClazz)
                .WithQueryParamOptional("platform", req.Platform)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.TimedOwnership>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Revokes all entitlements for a user</summary>
        /// <remarks>
        /// <para>Revoke all entitlements of a user (This API is for testing purpose only) Other detail info: Returns: revoked entitlements count</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:ENTITLEMENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // RevokeAll — Revokes all entitlements for a user
        // PUT /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/revoke
        public async Task<PlatformModels.BulkOperationResult> RevokeAllAsync(
            AdminEntitlementsRevokeAllRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/entitlements/revoke")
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

            return JsonConvert.DeserializeObject<PlatformModels.BulkOperationResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Revokes user entitlements by IDs</summary>
        /// <remarks>
        /// <para>Revoke user's entitlements by ids. Other detail info: Returns: revoke entitlements count</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:ENTITLEMENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>entitlementIds: Comma-separated list of entitlement identifiers to revoke.</description></item>
        /// </list>
        /// </remarks>
        // RevokeByIds — Revokes user entitlements by IDs
        // PUT /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/revoke/byIds
        public async Task<PlatformModels.BulkOperationResult> RevokeByIdsAsync(
            AdminEntitlementsRevokeByIdsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/entitlements/revoke/byIds")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParam("entitlementIds", req.EntitlementIds)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.BulkOperationResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a user entitlement</summary>
        /// <remarks>
        /// <para>Get user entitlement. Other detail info: Returns: entitlement</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:ENTITLEMENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>entitlementId: Entitlement identifier to retrieve.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a user entitlement
        // GET /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}
        public async Task<PlatformModels.EntitlementInfo> GetAsync(
            AdminEntitlementsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}")
                .WithPathParam("entitlementId", req.EntitlementId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.EntitlementInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a user entitlement</summary>
        /// <remarks>
        /// <para>Updates a user entitlement. Setting the use count of a CONSUMABLE entitlement to 0 changes its status to CONSUMED.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:ENTITLEMENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>entitlementId: Entitlement identifier to update.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a user entitlement
        // PUT /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}
        public async Task<PlatformModels.EntitlementInfo> UpdateAsync(
            AdminEntitlementsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}")
                .WithPathParam("entitlementId", req.EntitlementId)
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

            return JsonConvert.DeserializeObject<PlatformModels.EntitlementInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Consumes a user entitlement</summary>
        /// <remarks>
        /// <para>Consumes a user entitlement. If the use count reaches 0, the entitlement status changes to CONSUMED.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:ENTITLEMENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>entitlementId: Entitlement identifier to consume.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Consume — Consumes a user entitlement
        // PUT /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}/decrement
        public async Task<PlatformModels.EntitlementDecrementResult> ConsumeAsync(
            AdminEntitlementsConsumeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}/decrement")
                .WithPathParam("entitlementId", req.EntitlementId)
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

            return JsonConvert.DeserializeObject<PlatformModels.EntitlementDecrementResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Disables a user entitlement</summary>
        /// <remarks>
        /// <para>Disable user entitlement if entitlement, only active entitlement can be disable, disabled entitlement can't consume. Like revoke, it will lose the entitlement ownership, except disabled entitlement can enable. Other detail info: Returns: disable entitlement</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:ENTITLEMENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>entitlementId: Entitlement identifier to disable.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Disable — Disables a user entitlement
        // PUT /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}/disable
        public async Task<PlatformModels.EntitlementInfo> DisableAsync(
            AdminEntitlementsDisableRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}/disable")
                .WithPathParam("entitlementId", req.EntitlementId)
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

            return JsonConvert.DeserializeObject<PlatformModels.EntitlementInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Enables a user entitlement</summary>
        /// <remarks>
        /// <para>Enable user entitlement. Other detail info: Returns: enable entitlement</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:ENTITLEMENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>entitlementId: Entitlement identifier to enable.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Enable — Enables a user entitlement
        // PUT /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}/enable
        public async Task<PlatformModels.EntitlementInfo> EnableAsync(
            AdminEntitlementsEnableRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}/enable")
                .WithPathParam("entitlementId", req.EntitlementId)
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

            return JsonConvert.DeserializeObject<PlatformModels.EntitlementInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves user entitlement history</summary>
        /// <remarks>
        /// <para>Get user entitlement histories. Other detail info: Returns: list of entitlement history</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:ENTITLEMENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>entitlementId: Entitlement identifier to retrieve history for.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GetHistory — Retrieves user entitlement history
        // GET /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}/history
        public async Task<List<PlatformModels.EntitlementHistoryInfo>> GetHistoryAsync(
            AdminEntitlementsGetHistoryRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}/history")
                .WithPathParam("entitlementId", req.EntitlementId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.EntitlementHistoryInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Revokes a user entitlement</summary>
        /// <remarks>
        /// <para>Revoke user entitlement. Other detail info: Returns: revoke entitlement</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:ENTITLEMENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>entitlementId: Entitlement identifier to revoke.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Revoke — Revokes a user entitlement
        // PUT /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}/revoke
        public async Task<PlatformModels.EntitlementInfo> RevokeAsync(
            AdminEntitlementsRevokeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}/revoke")
                .WithPathParam("entitlementId", req.EntitlementId)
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

            return JsonConvert.DeserializeObject<PlatformModels.EntitlementInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Revokes a specified use count of a user entitlement</summary>
        /// <remarks>
        /// <para>Revoke specified count of user entitlement. Other detail info: Returns: The revoked entitlement</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:ENTITLEMENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>entitlementId: Entitlement identifier to revoke use count from.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // RevokeByUseCount — Revokes a specified use count of a user entitlement
        // POST /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}/revoke/byUseCount
        public async Task<PlatformModels.EntitlementIfc> RevokeByUseCountAsync(
            AdminEntitlementsRevokeByUseCountRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}/revoke/byUseCount")
                .WithPathParam("entitlementId", req.EntitlementId)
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

            return JsonConvert.DeserializeObject<PlatformModels.EntitlementIfc>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Checks if a user entitlement is eligible for use-count revocation</summary>
        /// <remarks>
        /// <para>Checks whether a specified use count of a user entitlement is eligible for revocation without performing it.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:ENTITLEMENT [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>entitlementId: Entitlement identifier to check revocability for.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>quantity: Number of use counts to check for revocability.</description></item>
        /// </list>
        /// </remarks>
        // CheckRevocation — Checks if a user entitlement is eligible for use-count revocation
        // GET /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}/revoke/byUseCount/preCheck
        public async Task<PlatformModels.EntitlementPrechekResult> CheckRevocationAsync(
            AdminEntitlementsCheckRevocationRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}/revoke/byUseCount/preCheck")
                .WithPathParam("entitlementId", req.EntitlementId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParam("quantity", req.Quantity.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.EntitlementPrechekResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Sells a user entitlement</summary>
        /// <remarks>
        /// <para>Sells a user entitlement. For consumable entitlements with useCount 0, the status transitions to CONSUMED. For durable entitlements, the status transitions to SOLD.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:ENTITLEMENT[UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>entitlementId: Entitlement identifier to sell.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Sell — Sells a user entitlement
        // PUT /platform/admin/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}/sell
        public async Task<PlatformModels.EntitlementSoldResult> SellAsync(
            AdminEntitlementsSellRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/entitlements/{entitlementId}/sell")
                .WithPathParam("entitlementId", req.EntitlementId)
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

            return JsonConvert.DeserializeObject<PlatformModels.EntitlementSoldResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}