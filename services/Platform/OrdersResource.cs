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




    // OrdersListUserRequest — Lists a user's orders
    // GET /platform/public/namespaces/{namespace}/users/{userId}/orders
    public class OrdersListUserRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? Discounted { get; set; }
        public string ItemId { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public string Status { get; set; }

        public OrdersListUserRequest(string userId)
        {
            UserId = userId;
        }
    }

    // OrdersCreateRequest — Creates an order for a user
    // POST /platform/public/namespaces/{namespace}/users/{userId}/orders
    public class OrdersCreateRequest
    {
        // Required
        public string UserId { get; }
        public PlatformModels.OrderCreate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public OrdersCreateRequest(string userId, PlatformModels.OrderCreate body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // OrdersPreviewPriceRequest — Previews an order price after applying a discount code
    // POST /platform/public/namespaces/{namespace}/users/{userId}/orders/discount/preview
    public class OrdersPreviewPriceRequest
    {
        // Required
        public string UserId { get; }
        public PlatformModels.OrderDiscountPreviewRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public OrdersPreviewPriceRequest(string userId, PlatformModels.OrderDiscountPreviewRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // OrdersGetUserRequest — Retrieves a user order by order number
    // GET /platform/public/namespaces/{namespace}/users/{userId}/orders/{orderNo}
    public class OrdersGetUserRequest
    {
        // Required
        public string OrderNo { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public OrdersGetUserRequest(string orderNo, string userId)
        {
            OrderNo = orderNo;
            UserId = userId;
        }
    }

    // OrdersCancelRequest — Cancels a user order
    // PUT /platform/public/namespaces/{namespace}/users/{userId}/orders/{orderNo}/cancel
    public class OrdersCancelRequest
    {
        // Required
        public string OrderNo { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public OrdersCancelRequest(string orderNo, string userId)
        {
            OrderNo = orderNo;
            UserId = userId;
        }
    }

    // OrdersGetHistoryRequest — Retrieves the history of a user order
    // GET /platform/public/namespaces/{namespace}/users/{userId}/orders/{orderNo}/history
    public class OrdersGetHistoryRequest
    {
        // Required
        public string OrderNo { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public OrdersGetHistoryRequest(string orderNo, string userId)
        {
            OrderNo = orderNo;
            UserId = userId;
        }
    }

    // OrdersDownloadReceiptRequest — Downloads the receipt PDF for a user order
    // GET /platform/public/namespaces/{namespace}/users/{userId}/orders/{orderNo}/receipt.pdf
    public class OrdersDownloadReceiptRequest
    {
        // Required
        public string OrderNo { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public OrdersDownloadReceiptRequest(string orderNo, string userId)
        {
            OrderNo = orderNo;
            UserId = userId;
        }
    }


    // OrdersResource — public-scoped orders operations.
    public class OrdersResource
    {
        private readonly IAccelByteInstance _sdk;

        public OrdersResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists a user's orders</summary>
        /// <remarks>
        /// <para>Lists a user's orders sorted by most recent. Returns paginated results using offset and limit.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:ORDER [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>discounted: Filters to only return discounted orders.</description></item>
        /// <item><description>itemId: Item ID to filter orders by.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>status: Order status to filter by.</description></item>
        /// </list>
        /// </remarks>
        // ListUser — Lists a user's orders
        // GET /platform/public/namespaces/{namespace}/users/{userId}/orders
        public async Task<PlatformModels.OrderPagingSlicedResult> ListUserAsync(
            OrdersListUserRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/orders")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("discounted", req.Discounted?.ToString().ToLower())
                .WithQueryParamOptional("itemId", req.ItemId)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("status", req.Status)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.OrderPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates an order for a user</summary>
        /// <remarks>
        /// <para>Creates an order and returns the checkout link and payment token. Users with the SANDBOX permission create sandbox orders, which skip real payment for xsolla and alipay, and skip price validation for wxpay.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:ORDER [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates an order for a user
        // POST /platform/public/namespaces/{namespace}/users/{userId}/orders
        public async Task<PlatformModels.OrderInfo> CreateAsync(
            OrdersCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/orders")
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

            return JsonConvert.DeserializeObject<PlatformModels.OrderInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Previews an order price after applying a discount code</summary>
        /// <remarks>
        /// <para>Calculates the order price after applying a discount code. Does not perform full order validation; only validates the discount code and computes the discounted price.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:ORDER [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // PreviewPrice — Previews an order price after applying a discount code
        // POST /platform/public/namespaces/{namespace}/users/{userId}/orders/discount/preview
        public async Task<PlatformModels.OrderDiscountPreviewResponse> PreviewPriceAsync(
            OrdersPreviewPriceRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/orders/discount/preview")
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

            return JsonConvert.DeserializeObject<PlatformModels.OrderDiscountPreviewResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a user order by order number</summary>
        /// <remarks>
        /// <para>Get user order. Other detail info: Returns: get order</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:ORDER [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>orderNo: Order number.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GetUser — Retrieves a user order by order number
        // GET /platform/public/namespaces/{namespace}/users/{userId}/orders/{orderNo}
        public async Task<PlatformModels.OrderInfo> GetUserAsync(
            OrdersGetUserRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/orders/{orderNo}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("orderNo", req.OrderNo)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.OrderInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Cancels a user order</summary>
        /// <remarks>
        /// <para>Cancel user order. Other detail info: Returns: cancelled order</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:ORDER [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>orderNo: Order number.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Cancel — Cancels a user order
        // PUT /platform/public/namespaces/{namespace}/users/{userId}/orders/{orderNo}/cancel
        public async Task<PlatformModels.OrderInfo> CancelAsync(
            OrdersCancelRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/orders/{orderNo}/cancel")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("orderNo", req.OrderNo)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.OrderInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves the history of a user order</summary>
        /// <remarks>
        /// <para>Get user order histories. Other detail info: Returns: get order history</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:ORDER [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>orderNo: Order number.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GetHistory — Retrieves the history of a user order
        // GET /platform/public/namespaces/{namespace}/users/{userId}/orders/{orderNo}/history
        public async Task<List<PlatformModels.OrderHistoryInfo>> GetHistoryAsync(
            OrdersGetHistoryRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/orders/{orderNo}/history")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("orderNo", req.OrderNo)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.OrderHistoryInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Downloads the receipt PDF for a user order</summary>
        /// <remarks>
        /// <para>Download user order receipt by orderNo. Other detail info: Returns: order receipt pdf</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:ORDER [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>orderNo: Order number.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // DownloadReceipt — Downloads the receipt PDF for a user order
        // GET /platform/public/namespaces/{namespace}/users/{userId}/orders/{orderNo}/receipt.pdf
        public async Task<System.IO.Stream> DownloadReceiptAsync(
            OrdersDownloadReceiptRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/orders/{orderNo}/receipt.pdf")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("orderNo", req.OrderNo)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return new System.IO.MemoryStream(resp.Body);
        }

    }

    // AdminOrdersListRequest — Queries orders in a namespace
    // GET /platform/admin/namespaces/{namespace}/orders
    public class AdminOrdersListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string EndTime { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public List<string> OrderNos { get; set; }
        public string SortBy { get; set; }
        public string StartTime { get; set; }
        public string Status { get; set; }
        public bool? WithTotal { get; set; }

        public AdminOrdersListRequest()
        {
        }
    }

    // AdminOrdersGetStatisticsRequest — Retrieves order statistics for a namespace
    // GET /platform/admin/namespaces/{namespace}/orders/stats
    public class AdminOrdersGetStatisticsRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminOrdersGetStatisticsRequest()
        {
        }
    }

    // AdminOrdersGetRequest — Retrieves an order by order number
    // GET /platform/admin/namespaces/{namespace}/orders/{orderNo}
    public class AdminOrdersGetRequest
    {
        // Required
        public string OrderNo { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminOrdersGetRequest(string orderNo)
        {
            OrderNo = orderNo;
        }
    }

    // AdminOrdersRefundRequest — Refunds an order
    // PUT /platform/admin/namespaces/{namespace}/orders/{orderNo}/refund
    public class AdminOrdersRefundRequest
    {
        // Required
        public string OrderNo { get; }
        public PlatformModels.OrderRefundCreate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminOrdersRefundRequest(string orderNo, PlatformModels.OrderRefundCreate body)
        {
            OrderNo = orderNo;
            Body = body;
        }
    }

    // AdminOrdersListUserRequest — Queries orders for a user
    // GET /platform/admin/namespaces/{namespace}/users/{userId}/orders
    public class AdminOrdersListUserRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? Discounted { get; set; }
        public string ItemId { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public string Status { get; set; }

        public AdminOrdersListUserRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminOrdersCreateRequest — Creates an order for a user
    // POST /platform/admin/namespaces/{namespace}/users/{userId}/orders
    public class AdminOrdersCreateRequest
    {
        // Required
        public string UserId { get; }
        public PlatformModels.AdminOrderCreate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminOrdersCreateRequest(string userId, PlatformModels.AdminOrderCreate body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminOrdersGetItemCountRequest — Retrieves the count of purchased items for a user
    // GET /platform/admin/namespaces/{namespace}/users/{userId}/orders/countOfItem
    public class AdminOrdersGetItemCountRequest
    {
        // Required
        public string UserId { get; }
        public string ItemId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminOrdersGetItemCountRequest(string userId, string itemId)
        {
            UserId = userId;
            ItemId = itemId;
        }
    }

    // AdminOrdersGetUserRequest — Retrieves an order
    // GET /platform/admin/namespaces/{namespace}/users/{userId}/orders/{orderNo}
    public class AdminOrdersGetUserRequest
    {
        // Required
        public string OrderNo { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminOrdersGetUserRequest(string orderNo, string userId)
        {
            OrderNo = orderNo;
            UserId = userId;
        }
    }

    // AdminOrdersUpdateStatusRequest — Updates the status of an order
    // PUT /platform/admin/namespaces/{namespace}/users/{userId}/orders/{orderNo}
    public class AdminOrdersUpdateStatusRequest
    {
        // Required
        public string OrderNo { get; }
        public string UserId { get; }
        public PlatformModels.OrderUpdate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminOrdersUpdateStatusRequest(string orderNo, string userId, PlatformModels.OrderUpdate body)
        {
            OrderNo = orderNo;
            UserId = userId;
            Body = body;
        }
    }

    // AdminOrdersGrantRequest — Fulfills a charged but unfulfilled order
    // PUT /platform/admin/namespaces/{namespace}/users/{userId}/orders/{orderNo}/fulfill
    public class AdminOrdersGrantRequest
    {
        // Required
        public string OrderNo { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminOrdersGrantRequest(string orderNo, string userId)
        {
            OrderNo = orderNo;
            UserId = userId;
        }
    }

    // AdminOrdersGetHistoryRequest — Retrieves order history for a user
    // GET /platform/admin/namespaces/{namespace}/users/{userId}/orders/{orderNo}/history
    public class AdminOrdersGetHistoryRequest
    {
        // Required
        public string OrderNo { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminOrdersGetHistoryRequest(string orderNo, string userId)
        {
            OrderNo = orderNo;
            UserId = userId;
        }
    }

    // AdminOrdersProcessNotificationRequest — Processes a payment notification webhook
    // POST /platform/admin/namespaces/{namespace}/users/{userId}/orders/{orderNo}/notifications
    public class AdminOrdersProcessNotificationRequest
    {
        // Required
        public string OrderNo { get; }
        public string UserId { get; }
        public PlatformModels.TradeNotification Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminOrdersProcessNotificationRequest(string orderNo, string userId, PlatformModels.TradeNotification body)
        {
            OrderNo = orderNo;
            UserId = userId;
            Body = body;
        }
    }

    // AdminOrdersDownloadReceiptRequest — Downloads an order receipt as PDF
    // GET /platform/admin/namespaces/{namespace}/users/{userId}/orders/{orderNo}/receipt.pdf
    public class AdminOrdersDownloadReceiptRequest
    {
        // Required
        public string OrderNo { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminOrdersDownloadReceiptRequest(string orderNo, string userId)
        {
            OrderNo = orderNo;
            UserId = userId;
        }
    }

    // AdminOrdersSyncRequest — Syncs orders within a time range
    // GET /platform/admin/orders
    public class AdminOrdersSyncRequest
    {
        // Required
        public string End { get; }
        public string Start { get; }

        // Optional
        public string Namespace { get; set; }
        public string NextEvaluatedKey { get; set; }

        public AdminOrdersSyncRequest(string end, string start)
        {
            End = end;
            Start = start;
        }
    }


    // AdminOrdersResource — admin-scoped orders operations.
    public class AdminOrdersResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminOrdersResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Queries orders in a namespace</summary>
        /// <remarks>
        /// <para>Queries orders in the namespace. Filters by status, order numbers, and time range. Returns paginated results using offset and limit.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ORDER [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>endTime: End time is exclusive, using ISO 8601 format e.g. yyyy-MM-dd'T'HH:mm:ssZZ</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>orderNos: Comma-separated list of order numbers to filter by.</description></item>
        /// <item><description>sortBy: Default is createdTime:desc, support sort group, e.g. sortBy=status:asc,createdTime:desc</description></item>
        /// <item><description>startTime: Start time is inclusive, using ISO 8601 format e.g. yyyy-MM-dd'T'HH:mm:ssZZ</description></item>
        /// <item><description>status: Order status filter (e.g., INIT, CHARGED, FULFILLED, REFUNDED).</description></item>
        /// <item><description>withTotal: Return total in slice result when true</description></item>
        /// </list>
        /// </remarks>
        // List — Queries orders in a namespace
        // GET /platform/admin/namespaces/{namespace}/orders
        public async Task<PlatformModels.OrderPagingResult> ListAsync(
            AdminOrdersListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/orders")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("endTime", req.EndTime)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("orderNos", req.OrderNos)
                .WithQueryParamOptional("sortBy", req.SortBy)
                .WithQueryParamOptional("startTime", req.StartTime)
                .WithQueryParamOptional("status", req.Status)
                .WithQueryParamOptional("withTotal", req.WithTotal?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.OrderPagingResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves order statistics for a namespace</summary>
        /// <remarks>
        /// <para>Get Order Statistics. Other detail info: Returns: order statistics</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ORDER [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetStatistics — Retrieves order statistics for a namespace
        // GET /platform/admin/namespaces/{namespace}/orders/stats
        public async Task<PlatformModels.OrderStatistics> GetStatisticsAsync(
            AdminOrdersGetStatisticsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/orders/stats")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.OrderStatistics>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves an order by order number</summary>
        /// <remarks>
        /// <para>Get order by orderNo. Other detail info: Returns: order instance</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ORDER [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>orderNo: Order number to retrieve.</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves an order by order number
        // GET /platform/admin/namespaces/{namespace}/orders/{orderNo}
        public async Task<PlatformModels.OrderInfo> GetAsync(
            AdminOrdersGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/orders/{orderNo}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("orderNo", req.OrderNo)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.OrderInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Refunds an order</summary>
        /// <remarks>
        /// <para>Refund order by orderNo.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ORDER [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>orderNo: Order number to refund.</description></item>
        /// </list>
        /// </remarks>
        // Refund — Refunds an order
        // PUT /platform/admin/namespaces/{namespace}/orders/{orderNo}/refund
        public async Task<PlatformModels.OrderInfo> RefundAsync(
            AdminOrdersRefundRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/orders/{orderNo}/refund")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("orderNo", req.OrderNo)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.OrderInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Queries orders for a user</summary>
        /// <remarks>
        /// <para>Queries orders for a user. Returns paginated results using offset and limit.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:ORDER [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>discounted: Filter to return only discounted orders.</description></item>
        /// <item><description>itemId: Filter by item identifier.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>status: Filter by order status.</description></item>
        /// </list>
        /// </remarks>
        // ListUser — Queries orders for a user
        // GET /platform/admin/namespaces/{namespace}/users/{userId}/orders
        public async Task<PlatformModels.OrderPagingSlicedResult> ListUserAsync(
            AdminOrdersListUserRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/orders")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("discounted", req.Discounted?.ToString().ToLower())
                .WithQueryParamOptional("itemId", req.ItemId)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("status", req.Status)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.OrderPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates an order for a user</summary>
        /// <remarks>
        /// <para>Creates an order for a user. Returns the checkout link and payment token. Users with the SANDBOX permission create sandbox orders that bypass real payment for xsolla and alipay, and skip price validation for wxpay.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:ORDER [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates an order for a user
        // POST /platform/admin/namespaces/{namespace}/users/{userId}/orders
        public async Task<PlatformModels.OrderInfo> CreateAsync(
            AdminOrdersCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/orders")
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

            return JsonConvert.DeserializeObject<PlatformModels.OrderInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves the count of purchased items for a user</summary>
        /// <remarks>
        /// <para>Retrieves the number of times a user has purchased an item.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:ORDER [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>itemId: Item identifier to count purchases for.</description></item>
        /// </list>
        /// </remarks>
        // GetItemCount — Retrieves the count of purchased items for a user
        // GET /platform/admin/namespaces/{namespace}/users/{userId}/orders/countOfItem
        public async Task<PlatformModels.PurchasedItemCount> GetItemCountAsync(
            AdminOrdersGetItemCountRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/orders/countOfItem")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParam("itemId", req.ItemId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PurchasedItemCount>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves an order</summary>
        /// <remarks>
        /// <para>Get an order. Other detail info: Returns: get order</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:ORDER [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>orderNo: Order number to retrieve.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GetUser — Retrieves an order
        // GET /platform/admin/namespaces/{namespace}/users/{userId}/orders/{orderNo}
        public async Task<PlatformModels.OrderInfo> GetUserAsync(
            AdminOrdersGetUserRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/orders/{orderNo}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("orderNo", req.OrderNo)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.OrderInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the status of an order</summary>
        /// <remarks>
        /// <para>Update order status. Other detail info: Returns: updated order</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:ORDER [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>orderNo: Order number to update.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // UpdateStatus — Updates the status of an order
        // PUT /platform/admin/namespaces/{namespace}/users/{userId}/orders/{orderNo}
        public async Task<PlatformModels.OrderInfo> UpdateStatusAsync(
            AdminOrdersUpdateStatusRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/orders/{orderNo}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("orderNo", req.OrderNo)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.OrderInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Fulfills a charged but unfulfilled order</summary>
        /// <remarks>
        /// <para>Fulfills a charged order awaiting fulfillment.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:ORDER [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>orderNo: Order number to fulfill.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Grant — Fulfills a charged but unfulfilled order
        // PUT /platform/admin/namespaces/{namespace}/users/{userId}/orders/{orderNo}/fulfill
        public async Task<PlatformModels.OrderInfo> GrantAsync(
            AdminOrdersGrantRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/orders/{orderNo}/fulfill")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("orderNo", req.OrderNo)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.OrderInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves order history for a user</summary>
        /// <remarks>
        /// <para>Get user order history. Other detail info: Returns: get order history</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:ORDER [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>orderNo: Order number to retrieve history for.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GetHistory — Retrieves order history for a user
        // GET /platform/admin/namespaces/{namespace}/users/{userId}/orders/{orderNo}/history
        public async Task<List<PlatformModels.OrderHistoryInfo>> GetHistoryAsync(
            AdminOrdersGetHistoryRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/orders/{orderNo}/history")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("orderNo", req.OrderNo)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.OrderHistoryInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Processes a payment notification webhook</summary>
        /// <remarks>
        /// <para>[SERVICE COMMUNICATION ONLY] Receives payment notification webhooks from the justice payment service. Intended for internal service communication only.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:ORDER [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>orderNo: Order number associated with the notification.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // ProcessNotification — Processes a payment notification webhook
        // POST /platform/admin/namespaces/{namespace}/users/{userId}/orders/{orderNo}/notifications
        public async Task ProcessNotificationAsync(
            AdminOrdersProcessNotificationRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/orders/{orderNo}/notifications")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("orderNo", req.OrderNo)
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

        /// <summary>Downloads an order receipt as PDF</summary>
        /// <remarks>
        /// <para>Download user order receipt by orderNo. Other detail info: Returns: order receipt pdf</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:ORDER [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>orderNo: Order number to download the receipt for.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // DownloadReceipt — Downloads an order receipt as PDF
        // GET /platform/admin/namespaces/{namespace}/users/{userId}/orders/{orderNo}/receipt.pdf
        public async Task<System.IO.Stream> DownloadReceiptAsync(
            AdminOrdersDownloadReceiptRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/orders/{orderNo}/receipt.pdf")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("orderNo", req.OrderNo)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return new System.IO.MemoryStream(resp.Body);
        }

        /// <summary>Syncs orders within a time range</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Sync orders. If response contains nextEvaluatedKey, please use it as query param in the next call to fetch the next batch, a batch has 1000 elements or less. Other detail info: Returns: sync orders</para>
        /// <para>Required permission: ADMIN:ORDER [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>nextEvaluatedKey: Pagination cursor from the previous response for fetching the next page.</description></item>
        /// <item><description>end: Exclude ISODateTimeFormat no millis like yyyy-MM-dd'T'HH:mm:ssZZ</description></item>
        /// <item><description>start: Include ISODateTimeFormat no millis like yyyy-MM-dd'T'HH:mm:ssZZ</description></item>
        /// </list>
        /// </remarks>
        // Sync — Syncs orders within a time range
        // GET /platform/admin/orders
        public async Task<PlatformModels.OrderSyncResult> SyncAsync(
            AdminOrdersSyncRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/orders")
                .WithBearerToken(ct)
                .WithQueryParam("end", req.End)
                .WithQueryParam("start", req.Start)
                .WithQueryParamOptional("nextEvaluatedKey", req.NextEvaluatedKey)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.OrderSyncResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}