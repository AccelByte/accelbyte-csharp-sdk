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




    // IapSubscriptionsListPlatformRequest — Retrieves a user's IAP subscriptions for a platform
    // GET /platform/public/namespaces/{namespace}/users/{userId}/iap/subscriptions/platforms/{platform}
    public class IapSubscriptionsListPlatformRequest
    {
        // Required
        public string Platform { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? ActiveOnly { get; set; }
        public string GroupId { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public string ProductId { get; set; }

        public IapSubscriptionsListPlatformRequest(string platform, string userId)
        {
            Platform = platform;
            UserId = userId;
        }
    }


    // IapSubscriptionsResource — public-scoped iap-subscriptions operations.
    public class IapSubscriptionsResource
    {
        private readonly IAccelByteInstance _sdk;

        public IapSubscriptionsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves a user's IAP subscriptions for a platform</summary>
        /// <remarks>
        /// <para>Retrieves IAP subscriptions for a user on a specific platform, sorted by updatedAt by default. Returns paginated results using offset and limit.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:IAP [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platform: IAP platform to query subscriptions for.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>activeOnly: Filters to only return active subscriptions.</description></item>
        /// <item><description>groupId: If platform is Google, please pass google subscription product id. if platform is Apple, please pass apple subscription group id</description></item>
        /// <item><description>limit: Number of results to return.</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>productId: If platform is Google, please pass google subscription plan id. if platform is Apple, please pass apple subscription product id</description></item>
        /// </list>
        /// </remarks>
        // ListPlatform — Retrieves a user's IAP subscriptions for a platform
        // GET /platform/public/namespaces/{namespace}/users/{userId}/iap/subscriptions/platforms/{platform}
        public async Task<PlatformModels.ThirdPartyUserSubscriptionPagingSlicedResult> ListPlatformAsync(
            IapSubscriptionsListPlatformRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/iap/subscriptions/platforms/{platform}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("platform", req.Platform)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("activeOnly", req.ActiveOnly?.ToString().ToLower())
                .WithQueryParamOptional("groupId", req.GroupId)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("productId", req.ProductId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.ThirdPartyUserSubscriptionPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminIapSubscriptionsListOculusGroupsRequest — Lists all Meta Quest subscription groups
    // GET /platform/admin/namespaces/{namespace}/iap/config/oculus/subscription/group
    public class AdminIapSubscriptionsListOculusGroupsRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminIapSubscriptionsListOculusGroupsRequest()
        {
        }
    }

    // AdminIapSubscriptionsCreateOculusGroupRequest — Creates a Meta Quest subscription group
    // POST /platform/admin/namespaces/{namespace}/iap/config/oculus/subscription/group
    public class AdminIapSubscriptionsCreateOculusGroupRequest
    {
        // Required
        public PlatformModels.ThirdPartySubscriptionGroupCreate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminIapSubscriptionsCreateOculusGroupRequest(PlatformModels.ThirdPartySubscriptionGroupCreate body)
        {
            Body = body;
        }
    }

    // AdminIapSubscriptionsDeleteOculusGroupRequest — Deletes a Meta Quest subscription group
    // DELETE /platform/admin/namespaces/{namespace}/iap/config/oculus/subscription/group/{sku}
    public class AdminIapSubscriptionsDeleteOculusGroupRequest
    {
        // Required
        public string Sku { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminIapSubscriptionsDeleteOculusGroupRequest(string sku)
        {
            Sku = sku;
        }
    }

    // AdminIapSubscriptionsListOculusTiersRequest — Lists all tiers for a Meta Quest subscription group
    // GET /platform/admin/namespaces/{namespace}/iap/config/oculus/subscription/group/{sku}/tiers
    public class AdminIapSubscriptionsListOculusTiersRequest
    {
        // Required
        public string Sku { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminIapSubscriptionsListOculusTiersRequest(string sku)
        {
            Sku = sku;
        }
    }

    // AdminIapSubscriptionsCreateOculusTierRequest — Creates a Meta Quest subscription tier
    // POST /platform/admin/namespaces/{namespace}/iap/config/oculus/subscription/tier
    public class AdminIapSubscriptionsCreateOculusTierRequest
    {
        // Required
        public PlatformModels.ThirdPartySubscriptionTierCreate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminIapSubscriptionsCreateOculusTierRequest(PlatformModels.ThirdPartySubscriptionTierCreate body)
        {
            Body = body;
        }
    }

    // AdminIapSubscriptionsDeleteOculusTierRequest — Deletes a Meta Quest subscription tier
    // DELETE /platform/admin/namespaces/{namespace}/iap/config/oculus/subscription/tier/{sku}
    public class AdminIapSubscriptionsDeleteOculusTierRequest
    {
        // Required
        public string Sku { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminIapSubscriptionsDeleteOculusTierRequest(string sku)
        {
            Sku = sku;
        }
    }

    // AdminIapSubscriptionsListAllRequest — Queries IAP subscriptions
    // GET /platform/admin/namespaces/{namespace}/iap/subscriptions
    public class AdminIapSubscriptionsListAllRequest
    {
        // Optional
        public string Namespace { get; set; }
        public bool? ActiveOnly { get; set; }
        public string GroupId { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public string Platform { get; set; }
        public string ProductId { get; set; }
        public string UserId { get; set; }

        public AdminIapSubscriptionsListAllRequest()
        {
        }
    }

    // AdminIapSubscriptionsListRequest — Queries user subscriptions
    // GET /platform/admin/namespaces/{namespace}/users/{userId}/iap/subscriptions
    public class AdminIapSubscriptionsListRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? ActiveOnly { get; set; }
        public string GroupId { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public string Platform { get; set; }
        public string ProductId { get; set; }

        public AdminIapSubscriptionsListRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminIapSubscriptionsCheckOwnershipByGroupIdRequest — Retrieves user subscription ownership by subscription group ID
    // GET /platform/admin/namespaces/{namespace}/users/{userId}/iap/subscriptions/platforms/{platform}/ownership/byGroupId
    public class AdminIapSubscriptionsCheckOwnershipByGroupIdRequest
    {
        // Required
        public string Platform { get; }
        public string UserId { get; }
        public string GroupId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminIapSubscriptionsCheckOwnershipByGroupIdRequest(string platform, string userId, string groupId)
        {
            Platform = platform;
            UserId = userId;
            GroupId = groupId;
        }
    }

    // AdminIapSubscriptionsCheckOwnershipByProductIdRequest — Retrieves user subscription ownership by subscription product ID
    // GET /platform/admin/namespaces/{namespace}/users/{userId}/iap/subscriptions/platforms/{platform}/ownership/byProductId
    public class AdminIapSubscriptionsCheckOwnershipByProductIdRequest
    {
        // Required
        public string Platform { get; }
        public string UserId { get; }
        public string ProductId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminIapSubscriptionsCheckOwnershipByProductIdRequest(string platform, string userId, string productId)
        {
            Platform = platform;
            UserId = userId;
            ProductId = productId;
        }
    }

    // AdminIapSubscriptionsListStransactionsRequest — Queries subscription transactions for a user
    // GET /platform/admin/namespaces/{namespace}/users/{userId}/iap/subscriptions/transactions
    public class AdminIapSubscriptionsListStransactionsRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? ActiveOnly { get; set; }
        public string GroupId { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public string Platform { get; set; }
        public string ProductId { get; set; }

        public AdminIapSubscriptionsListStransactionsRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminIapSubscriptionsGetTransactionRequest — Retrieves details of a user subscription transaction
    // GET /platform/admin/namespaces/{namespace}/users/{userId}/iap/subscriptions/transactions/{id}
    public class AdminIapSubscriptionsGetTransactionRequest
    {
        // Required
        public string Id { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminIapSubscriptionsGetTransactionRequest(string id, string userId)
        {
            Id = id;
            UserId = userId;
        }
    }

    // AdminIapSubscriptionsGetTransactionHistoryRequest — Retrieves subscription transaction update history
    // GET /platform/admin/namespaces/{namespace}/users/{userId}/iap/subscriptions/transactions/{id}/histories
    public class AdminIapSubscriptionsGetTransactionHistoryRequest
    {
        // Required
        public string Id { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }

        public AdminIapSubscriptionsGetTransactionHistoryRequest(string id, string userId)
        {
            Id = id;
            UserId = userId;
        }
    }

    // AdminIapSubscriptionsSyncTransactionRequest — Syncs a subscription transaction
    // PUT /platform/admin/namespaces/{namespace}/users/{userId}/iap/subscriptions/transactions/{id}/sync
    public class AdminIapSubscriptionsSyncTransactionRequest
    {
        // Required
        public string Id { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminIapSubscriptionsSyncTransactionRequest(string id, string userId)
        {
            Id = id;
            UserId = userId;
        }
    }

    // AdminIapSubscriptionsGetRequest — Retrieves user subscription details
    // GET /platform/admin/namespaces/{namespace}/users/{userId}/iap/subscriptions/{id}
    public class AdminIapSubscriptionsGetRequest
    {
        // Required
        public string Id { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminIapSubscriptionsGetRequest(string id, string userId)
        {
            Id = id;
            UserId = userId;
        }
    }

    // AdminIapSubscriptionsSyncRequest — Syncs subscription status for a user
    // PUT /platform/admin/namespaces/{namespace}/users/{userId}/iap/subscriptions/{id}/sync
    public class AdminIapSubscriptionsSyncRequest
    {
        // Required
        public string Id { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminIapSubscriptionsSyncRequest(string id, string userId)
        {
            Id = id;
            UserId = userId;
        }
    }


    // AdminIapSubscriptionsResource — admin-scoped iap-subscriptions operations.
    public class AdminIapSubscriptionsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminIapSubscriptionsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists all Meta Quest subscription groups</summary>
        /// <remarks>
        /// <para>List Meta Quest(Oculus) subscriptions group</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:INTEGRATION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ListOculusGroups — Lists all Meta Quest subscription groups
        // GET /platform/admin/namespaces/{namespace}/iap/config/oculus/subscription/group
        public async Task<List<PlatformModels.ThirdPartySubscriptionGroupInfo>> ListOculusGroupsAsync(
            AdminIapSubscriptionsListOculusGroupsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/config/oculus/subscription/group")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.ThirdPartySubscriptionGroupInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a Meta Quest subscription group</summary>
        /// <remarks>
        /// <para>Create subscriptions group</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:INTEGRATION [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // CreateOculusGroup — Creates a Meta Quest subscription group
        // POST /platform/admin/namespaces/{namespace}/iap/config/oculus/subscription/group
        public async Task<PlatformModels.ThirdPartySubscriptionGroupInfo> CreateOculusGroupAsync(
            AdminIapSubscriptionsCreateOculusGroupRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/config/oculus/subscription/group")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.ThirdPartySubscriptionGroupInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a Meta Quest subscription group</summary>
        /// <remarks>
        /// <para>Deletes a Meta Quest subscription group. The group must not be in use.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:INTEGRATION [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>sku: SKU identifier of the subscription group to delete.</description></item>
        /// </list>
        /// </remarks>
        // DeleteOculusGroup — Deletes a Meta Quest subscription group
        // DELETE /platform/admin/namespaces/{namespace}/iap/config/oculus/subscription/group/{sku}
        public async Task DeleteOculusGroupAsync(
            AdminIapSubscriptionsDeleteOculusGroupRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/config/oculus/subscription/group/{sku}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("sku", req.Sku)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Lists all tiers for a Meta Quest subscription group</summary>
        /// <remarks>
        /// <para>List All Tier of AGS Meta Quest(Oculus) subscriptions group</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:INTEGRATION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>sku: SKU identifier of the subscription group whose tiers to list.</description></item>
        /// </list>
        /// </remarks>
        // ListOculusTiers — Lists all tiers for a Meta Quest subscription group
        // GET /platform/admin/namespaces/{namespace}/iap/config/oculus/subscription/group/{sku}/tiers
        public async Task<List<PlatformModels.ThirdPartySubscriptionTierInfo>> ListOculusTiersAsync(
            AdminIapSubscriptionsListOculusTiersRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/config/oculus/subscription/group/{sku}/tiers")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("sku", req.Sku)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.ThirdPartySubscriptionTierInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a Meta Quest subscription tier</summary>
        /// <remarks>
        /// <para>Create Meta Quest(Oculus) subscriptions tier</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:INTEGRATION [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // CreateOculusTier — Creates a Meta Quest subscription tier
        // POST /platform/admin/namespaces/{namespace}/iap/config/oculus/subscription/tier
        public async Task<PlatformModels.ThirdPartySubscriptionTierInfo> CreateOculusTierAsync(
            AdminIapSubscriptionsCreateOculusTierRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/config/oculus/subscription/tier")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.ThirdPartySubscriptionTierInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a Meta Quest subscription tier</summary>
        /// <remarks>
        /// <para>Deletes a Meta Quest subscription tier by its SKU identifier.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:INTEGRATION [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>sku: SKU identifier of the subscription tier to delete.</description></item>
        /// </list>
        /// </remarks>
        // DeleteOculusTier — Deletes a Meta Quest subscription tier
        // DELETE /platform/admin/namespaces/{namespace}/iap/config/oculus/subscription/tier/{sku}
        public async Task DeleteOculusTierAsync(
            AdminIapSubscriptionsDeleteOculusTierRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/config/oculus/subscription/tier/{sku}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("sku", req.Sku)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Queries IAP subscriptions</summary>
        /// <remarks>
        /// <para>Lists IAP subscriptions, sorted by last update time. Returns paginated results using offset and limit.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:INTEGRATION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>activeOnly: Filters results to active subscriptions only when true.</description></item>
        /// <item><description>groupId: If platform is Google, please pass google subscription product id. if platform is Apple, please pass apple subscription group id</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>platform: Platform to filter subscriptions by.</description></item>
        /// <item><description>productId: If platform is Google, please pass google subscription plan id. if platform is Apple, please pass apple subscription product id</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // ListAll — Queries IAP subscriptions
        // GET /platform/admin/namespaces/{namespace}/iap/subscriptions
        public async Task<PlatformModels.ThirdPartyUserSubscriptionPagingSlicedResult> ListAllAsync(
            AdminIapSubscriptionsListAllRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/subscriptions")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("activeOnly", req.ActiveOnly?.ToString().ToLower())
                .WithQueryParamOptional("groupId", req.GroupId)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("platform", req.Platform)
                .WithQueryParamOptional("productId", req.ProductId)
                .WithQueryParamOptional("userId", req.UserId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.ThirdPartyUserSubscriptionPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Queries user subscriptions</summary>
        /// <remarks>
        /// <para>Queries user subscriptions, sorted by updatedAt by default. Returns paginated results using offset and limit.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:IAP [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>activeOnly: Filter to return only active subscriptions.</description></item>
        /// <item><description>groupId: If platform is Google, please pass google subscription product id. if platform is Apple, please pass apple subscription group id</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>platform: Filter by third-party IAP platform.</description></item>
        /// <item><description>productId: If platform is Google, please pass google subscription plan id. if platform is Apple, please pass apple subscription product id</description></item>
        /// </list>
        /// </remarks>
        // List — Queries user subscriptions
        // GET /platform/admin/namespaces/{namespace}/users/{userId}/iap/subscriptions
        public async Task<PlatformModels.ThirdPartyUserSubscriptionPagingSlicedResult> ListAsync(
            AdminIapSubscriptionsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/iap/subscriptions")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("activeOnly", req.ActiveOnly?.ToString().ToLower())
                .WithQueryParamOptional("groupId", req.GroupId)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("platform", req.Platform)
                .WithQueryParamOptional("productId", req.ProductId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.ThirdPartyUserSubscriptionPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves user subscription ownership by subscription group ID</summary>
        /// <remarks>
        /// <para>Get user third party subscription by subscription group id.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:IAP[READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platform: Third-party IAP platform identifier.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>groupId: If platform is Google, please pass google subscription product id. if platform is Apple, please pass apple subscription group id</description></item>
        /// </list>
        /// </remarks>
        // CheckOwnershipByGroupId — Retrieves user subscription ownership by subscription group ID
        // GET /platform/admin/namespaces/{namespace}/users/{userId}/iap/subscriptions/platforms/{platform}/ownership/byGroupId
        public async Task<PlatformModels.ThirdPartySubscriptionOwnership> CheckOwnershipByGroupIdAsync(
            AdminIapSubscriptionsCheckOwnershipByGroupIdRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/iap/subscriptions/platforms/{platform}/ownership/byGroupId")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("platform", req.Platform)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParam("groupId", req.GroupId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.ThirdPartySubscriptionOwnership>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves user subscription ownership by subscription product ID</summary>
        /// <remarks>
        /// <para>Get user third party subscription by subscription product id.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:IAP[READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platform: Third-party IAP platform identifier.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>productId: If platform is Google, please pass google subscription plan id. if platform is Apple, please pass apple subscription product id</description></item>
        /// </list>
        /// </remarks>
        // CheckOwnershipByProductId — Retrieves user subscription ownership by subscription product ID
        // GET /platform/admin/namespaces/{namespace}/users/{userId}/iap/subscriptions/platforms/{platform}/ownership/byProductId
        public async Task<PlatformModels.ThirdPartySubscriptionOwnership> CheckOwnershipByProductIdAsync(
            AdminIapSubscriptionsCheckOwnershipByProductIdRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/iap/subscriptions/platforms/{platform}/ownership/byProductId")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("platform", req.Platform)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParam("productId", req.ProductId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.ThirdPartySubscriptionOwnership>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Queries subscription transactions for a user</summary>
        /// <remarks>
        /// <para>Queries subscription transactions for a user, sorted by startAt by default. Returns paginated results using offset and limit.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:IAP [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>activeOnly: Filter to return only active subscriptions.</description></item>
        /// <item><description>groupId: If platform is Google, please pass google subscription product id. if platform is Apple, please pass apple subscription group id</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>platform: Filter by third-party IAP platform.</description></item>
        /// <item><description>productId: If platform is Google, please pass google subscription plan id. if platform is Apple, please pass apple subscription product id</description></item>
        /// </list>
        /// </remarks>
        // ListStransactions — Queries subscription transactions for a user
        // GET /platform/admin/namespaces/{namespace}/users/{userId}/iap/subscriptions/transactions
        public async Task<PlatformModels.ThirdPartySubscriptionTransactionPagingSlicedResult> ListStransactionsAsync(
            AdminIapSubscriptionsListStransactionsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/iap/subscriptions/transactions")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("activeOnly", req.ActiveOnly?.ToString().ToLower())
                .WithQueryParamOptional("groupId", req.GroupId)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("platform", req.Platform)
                .WithQueryParamOptional("productId", req.ProductId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.ThirdPartySubscriptionTransactionPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves details of a user subscription transaction</summary>
        /// <remarks>
        /// <para>Returns the details of a third-party subscription transaction for the specified user.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:IAP [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>id: Subscription transaction identifier.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GetTransaction — Retrieves details of a user subscription transaction
        // GET /platform/admin/namespaces/{namespace}/users/{userId}/iap/subscriptions/transactions/{id}
        public async Task<PlatformModels.ThirdPartySubscriptionTransactionInfo> GetTransactionAsync(
            AdminIapSubscriptionsGetTransactionRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/iap/subscriptions/transactions/{id}")
                .WithPathParam("id", req.Id)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.ThirdPartySubscriptionTransactionInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves subscription transaction update history</summary>
        /// <remarks>
        /// <para>Retrieves the update history for a user subscription transaction. Returns paginated results using offset and limit.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:IAP[READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>id: Subscription transaction identifier.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // GetTransactionHistory — Retrieves subscription transaction update history
        // GET /platform/admin/namespaces/{namespace}/users/{userId}/iap/subscriptions/transactions/{id}/histories
        public async Task<PlatformModels.ThirdPartySubscriptionTransactionHistoryPagingSlicedResult> GetTransactionHistoryAsync(
            AdminIapSubscriptionsGetTransactionHistoryRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/iap/subscriptions/transactions/{id}/histories")
                .WithPathParam("id", req.Id)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.ThirdPartySubscriptionTransactionHistoryPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Syncs a subscription transaction</summary>
        /// <remarks>
        /// <para>Sync Subscription Status</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:IAP[UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>id: Subscription transaction identifier.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // SyncTransaction — Syncs a subscription transaction
        // PUT /platform/admin/namespaces/{namespace}/users/{userId}/iap/subscriptions/transactions/{id}/sync
        public async Task<PlatformModels.ThirdPartySubscriptionTransactionInfo> SyncTransactionAsync(
            AdminIapSubscriptionsSyncTransactionRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/iap/subscriptions/transactions/{id}/sync")
                .WithPathParam("id", req.Id)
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

            return JsonConvert.DeserializeObject<PlatformModels.ThirdPartySubscriptionTransactionInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves user subscription details</summary>
        /// <remarks>
        /// <para>Retrieves details for a user subscription.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:IAP [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>id: Subscription identifier.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves user subscription details
        // GET /platform/admin/namespaces/{namespace}/users/{userId}/iap/subscriptions/{id}
        public async Task<PlatformModels.ThirdPartyUserSubscriptionInfo> GetAsync(
            AdminIapSubscriptionsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/iap/subscriptions/{id}")
                .WithPathParam("id", req.Id)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.ThirdPartyUserSubscriptionInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Syncs subscription status for a user</summary>
        /// <remarks>
        /// <para>Sync Subscription Status</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:IAP[UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>id: Subscription identifier.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Sync — Syncs subscription status for a user
        // PUT /platform/admin/namespaces/{namespace}/users/{userId}/iap/subscriptions/{id}/sync
        public async Task<PlatformModels.ThirdPartyUserSubscriptionInfo> SyncAsync(
            AdminIapSubscriptionsSyncRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/iap/subscriptions/{id}/sync")
                .WithPathParam("id", req.Id)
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

            return JsonConvert.DeserializeObject<PlatformModels.ThirdPartyUserSubscriptionInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}