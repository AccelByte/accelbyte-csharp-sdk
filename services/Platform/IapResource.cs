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




    // IapGetItemMappingRequest — Retrieves the IAP item mapping for a platform
    // GET /platform/public/namespaces/{namespace}/iap/item/mapping
    public class IapGetItemMappingRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string Platform { get; set; }

        public IapGetItemMappingRequest()
        {
        }
    }


    // IapResource — public-scoped iap operations.
    public class IapResource
    {
        private readonly IAccelByteInstance _sdk;

        public IapResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves the IAP item mapping for a platform</summary>
        /// <remarks>
        /// <para>Get iap item mapping.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platform: Third-party platform identifier to retrieve the IAP mapping for.</description></item>
        /// </list>
        /// </remarks>
        // GetItemMapping — Retrieves the IAP item mapping for a platform
        // GET /platform/public/namespaces/{namespace}/iap/item/mapping
        public async Task<PlatformModels.IAPItemMappingInfo> GetItemMappingAsync(
            IapGetItemMappingRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/iap/item/mapping")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("platform", req.Platform)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.IAPItemMappingInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminIapGetItemConfigRequest — Retrieves the IAP item configuration
    // GET /platform/admin/namespaces/{namespace}/iap/config/item
    public class AdminIapGetItemConfigRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminIapGetItemConfigRequest()
        {
        }
    }

    // AdminIapUpdateItemConfigRequest — Updates the IAP item configuration
    // PUT /platform/admin/namespaces/{namespace}/iap/config/item
    public class AdminIapUpdateItemConfigRequest
    {
        // Required
        public PlatformModels.IAPItemConfigUpdate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminIapUpdateItemConfigRequest(PlatformModels.IAPItemConfigUpdate body)
        {
            Body = body;
        }
    }

    // AdminIapDeleteItemRequest — Deletes an IAP item configuration
    // DELETE /platform/admin/namespaces/{namespace}/iap/config/item
    public class AdminIapDeleteItemRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminIapDeleteItemRequest()
        {
        }
    }

    // AdminIapRefundRequest — Refunds a Steam IAP order
    // PUT /platform/admin/namespaces/{namespace}/iap/steam/orders/{iapOrderNo}/refund
    public class AdminIapRefundRequest
    {
        // Required
        public string IapOrderNo { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminIapRefundRequest(string iapOrderNo)
        {
            IapOrderNo = iapOrderNo;
        }
    }

    // AdminIapGetOrderDetailsRequest — Retrieves IAP order consumption details by order number
    // GET /platform/admin/namespaces/{namespace}/iap/{iapOrderNo}/consumedetails
    public class AdminIapGetOrderDetailsRequest
    {
        // Required
        public string IapOrderNo { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminIapGetOrderDetailsRequest(string iapOrderNo)
        {
            IapOrderNo = iapOrderNo;
        }
    }

    // AdminIapListRequest — Queries IAP orders for a user
    // GET /platform/admin/namespaces/{namespace}/users/{userId}/iap
    public class AdminIapListRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public string EndTime { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public string ProductId { get; set; }
        public string StartTime { get; set; }
        public string Status { get; set; }
        public string Type { get; set; }

        public AdminIapListRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminIapListAllRequest — Queries all IAP orders for a user
    // GET /platform/admin/namespaces/{namespace}/users/{userId}/iap/all
    public class AdminIapListAllRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminIapListAllRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminIapGetConsumeHistoryRequest — Queries IAP consumption history for a user
    // GET /platform/admin/namespaces/{namespace}/users/{userId}/iap/consume/history
    public class AdminIapGetConsumeHistoryRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public string EndTime { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public string StartTime { get; set; }
        public string Status { get; set; }
        public string Type { get; set; }

        public AdminIapGetConsumeHistoryRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminIapMockGrantRequest — Mocks IAP item fulfillment without receipt validation
    // PUT /platform/admin/namespaces/{namespace}/users/{userId}/iap/mock/receipt
    public class AdminIapMockGrantRequest
    {
        // Required
        public string UserId { get; }
        public PlatformModels.MockIAPReceipt Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminIapMockGrantRequest(string userId, PlatformModels.MockIAPReceipt body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminIapListOrderLineItemsRequest — Queries line items for an IAP order
    // GET /platform/admin/namespaces/{namespace}/users/{userId}/iap/orders/{iapOrderNo}/line_items
    public class AdminIapListOrderLineItemsRequest
    {
        // Required
        public string IapOrderNo { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminIapListOrderLineItemsRequest(string iapOrderNo, string userId)
        {
            IapOrderNo = iapOrderNo;
            UserId = userId;
        }
    }


    // AdminIapResource — admin-scoped iap operations.
    public class AdminIapResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminIapResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves the IAP item configuration</summary>
        /// <remarks>
        /// <para>Get iap item config.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:IAP:CONFIG [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetItemConfig — Retrieves the IAP item configuration
        // GET /platform/admin/namespaces/{namespace}/iap/config/item
        public async Task<PlatformModels.IAPItemConfigInfo> GetItemConfigAsync(
            AdminIapGetItemConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/config/item")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.IAPItemConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the IAP item configuration</summary>
        /// <remarks>
        /// <para>Update iap item config. Other detail info: Returns: updated iap item config</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:IAP:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateItemConfig — Updates the IAP item configuration
        // PUT /platform/admin/namespaces/{namespace}/iap/config/item
        public async Task<PlatformModels.IAPItemConfigInfo> UpdateItemConfigAsync(
            AdminIapUpdateItemConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/config/item")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.IAPItemConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes an IAP item configuration</summary>
        /// <remarks>
        /// <para>Delete a iap item config.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:IAP:CONFIG [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // DeleteItem — Deletes an IAP item configuration
        // DELETE /platform/admin/namespaces/{namespace}/iap/config/item
        public async Task DeleteItemAsync(
            AdminIapDeleteItemRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/config/item")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Refunds a Steam IAP order</summary>
        /// <remarks>
        /// <para>Only support steam transaction mode</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:IAP</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>iapOrderNo: IAP order number to refund.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Refund — Refunds a Steam IAP order
        // PUT /platform/admin/namespaces/{namespace}/iap/steam/orders/{iapOrderNo}/refund
        public async Task<PlatformModels.IAPOrderInfo> RefundAsync(
            AdminIapRefundRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/steam/orders/{iapOrderNo}/refund")
                .WithPathParam("iapOrderNo", req.IapOrderNo)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.IAPOrderInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves IAP order consumption details by order number</summary>
        /// <remarks>
        /// <para>Get IAP Order Consume Details by IAP Order Number.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:INTEGRATION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>iapOrderNo: IAP order number to retrieve consumption details for.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetOrderDetails — Retrieves IAP order consumption details by order number
        // GET /platform/admin/namespaces/{namespace}/iap/{iapOrderNo}/consumedetails
        public async Task<List<PlatformModels.IAPOrderConsumeDetailInfo>> GetOrderDetailsAsync(
            AdminIapGetOrderDetailsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/{iapOrderNo}/consumedetails")
                .WithPathParam("iapOrderNo", req.IapOrderNo)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.IAPOrderConsumeDetailInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Queries IAP orders for a user</summary>
        /// <remarks>
        /// <para>Query IAP orders. Other detail info: Returns: paginated iap orders</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:IAP [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>endTime: End time is exclusive, using ISO 8601 format e.g. yyyy-MM-dd'T'HH:mm:ssZZ</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>productId: Filter by product identifier.</description></item>
        /// <item><description>startTime: Start time is inclusive, using ISO 8601 format e.g. yyyy-MM-dd'T'HH:mm:ssZZ</description></item>
        /// <item><description>status: Filter by IAP order status.</description></item>
        /// <item><description>type: Filter by IAP provider type.</description></item>
        /// </list>
        /// </remarks>
        // List — Queries IAP orders for a user
        // GET /platform/admin/namespaces/{namespace}/users/{userId}/iap
        public async Task<PlatformModels.IAPOrderPagingSlicedResult> ListAsync(
            AdminIapListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/iap")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("endTime", req.EndTime)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("productId", req.ProductId)
                .WithQueryParamOptional("startTime", req.StartTime)
                .WithQueryParamOptional("status", req.Status)
                .WithQueryParamOptional("type", req.Type)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.IAPOrderPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Queries all IAP orders for a user</summary>
        /// <remarks>
        /// <para>Query all user IAP orders. Other detail info: Returns: list of iap orders</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:IAP [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // ListAll — Queries all IAP orders for a user
        // GET /platform/admin/namespaces/{namespace}/users/{userId}/iap/all
        public async Task<PlatformModels.IAPOrderPagingSlicedResult> ListAllAsync(
            AdminIapListAllRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/iap/all")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.IAPOrderPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Queries IAP consumption history for a user</summary>
        /// <remarks>
        /// <para>Query IAP consume history. Other detail info: Returns: paginated iap consume history</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:IAP [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>endTime: End time is exclusive, using ISO 8601 format e.g. yyyy-MM-dd'T'HH:mm:ssZZ</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>startTime: Start time is inclusive, using ISO 8601 format e.g. yyyy-MM-dd'T'HH:mm:ssZZ</description></item>
        /// <item><description>status: Filter by consumption status.</description></item>
        /// <item><description>type: Filter by IAP provider type.</description></item>
        /// </list>
        /// </remarks>
        // GetConsumeHistory — Queries IAP consumption history for a user
        // GET /platform/admin/namespaces/{namespace}/users/{userId}/iap/consume/history
        public async Task<PlatformModels.IAPConsumeHistoryPagingSlicedResult> GetConsumeHistoryAsync(
            AdminIapGetConsumeHistoryRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/iap/consume/history")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("endTime", req.EndTime)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("startTime", req.StartTime)
                .WithQueryParamOptional("status", req.Status)
                .WithQueryParamOptional("type", req.Type)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.IAPConsumeHistoryPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Mocks IAP item fulfillment without receipt validation</summary>
        /// <remarks>
        /// <para>[TEST FACILITY ONLY] Mocks IAP item fulfillment without receipt validation. For test use only; forbidden in live environments.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:IAP [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // MockGrant — Mocks IAP item fulfillment without receipt validation
        // PUT /platform/admin/namespaces/{namespace}/users/{userId}/iap/mock/receipt
        public async Task MockGrantAsync(
            AdminIapMockGrantRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/iap/mock/receipt")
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

        /// <summary>Queries line items for an IAP order</summary>
        /// <remarks>
        /// <para>Query IAP order ine items. Other detail info: Returns: paginated iap orders</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:IAP [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>iapOrderNo: IAP order number to retrieve line items for.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // ListOrderLineItems — Queries line items for an IAP order
        // GET /platform/admin/namespaces/{namespace}/users/{userId}/iap/orders/{iapOrderNo}/line_items
        public async Task<List<PlatformModels.IAPOrderLineItemInfo>> ListOrderLineItemsAsync(
            AdminIapListOrderLineItemsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/iap/orders/{iapOrderNo}/line_items")
                .WithPathParam("iapOrderNo", req.IapOrderNo)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.IAPOrderLineItemInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}