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





    // AdminPaymentListNotificationsRequest — Queries payment notifications
    // GET /platform/admin/namespaces/{namespace}/payment/notifications
    public class AdminPaymentListNotificationsRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string EndDate { get; set; }
        public string ExternalId { get; set; }
        public int? Limit { get; set; }
        public string NotificationSource { get; set; }
        public string NotificationType { get; set; }
        public int? Offset { get; set; }
        public string PaymentOrderNo { get; set; }
        public string StartDate { get; set; }
        public string Status { get; set; }

        public AdminPaymentListNotificationsRequest()
        {
        }
    }

    // AdminPaymentListOrdersRequest — Queries payment orders
    // GET /platform/admin/namespaces/{namespace}/payment/orders
    public class AdminPaymentListOrdersRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string Channel { get; set; }
        public string ExtTxId { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public string Status { get; set; }

        public AdminPaymentListOrdersRequest()
        {
        }
    }

    // AdminPaymentListOrdersByExternalTransactionIdRequest — Lists payment order numbers by external transaction ID
    // GET /platform/admin/namespaces/{namespace}/payment/orders/byExtTxId
    public class AdminPaymentListOrdersByExternalTransactionIdRequest
    {
        // Required
        public string ExtTxId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPaymentListOrdersByExternalTransactionIdRequest(string extTxId)
        {
            ExtTxId = extTxId;
        }
    }

    // AdminPaymentGetOrderRequest — Retrieves a payment order by order number
    // GET /platform/admin/namespaces/{namespace}/payment/orders/{paymentOrderNo}
    public class AdminPaymentGetOrderRequest
    {
        // Required
        public string PaymentOrderNo { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPaymentGetOrderRequest(string paymentOrderNo)
        {
            PaymentOrderNo = paymentOrderNo;
        }
    }

    // AdminPaymentChargeRequest — Charges a payment order directly without the payment flow
    // PUT /platform/admin/namespaces/{namespace}/payment/orders/{paymentOrderNo}
    public class AdminPaymentChargeRequest
    {
        // Required
        public string PaymentOrderNo { get; }
        public PlatformModels.PaymentOrderChargeRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPaymentChargeRequest(string paymentOrderNo, PlatformModels.PaymentOrderChargeRequest body)
        {
            PaymentOrderNo = paymentOrderNo;
            Body = body;
        }
    }

    // AdminPaymentMockNotificationRequest — Simulates a payment notification for a sandbox order
    // PUT /platform/admin/namespaces/{namespace}/payment/orders/{paymentOrderNo}/simulate-notification
    public class AdminPaymentMockNotificationRequest
    {
        // Required
        public string PaymentOrderNo { get; }
        public PlatformModels.PaymentOrderNotifySimulation Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPaymentMockNotificationRequest(string paymentOrderNo, PlatformModels.PaymentOrderNotifySimulation body)
        {
            PaymentOrderNo = paymentOrderNo;
            Body = body;
        }
    }

    // AdminPaymentGetStatusRequest — Retrieves the charge status of a payment order
    // GET /platform/admin/namespaces/{namespace}/payment/orders/{paymentOrderNo}/status
    public class AdminPaymentGetStatusRequest
    {
        // Required
        public string PaymentOrderNo { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPaymentGetStatusRequest(string paymentOrderNo)
        {
            PaymentOrderNo = paymentOrderNo;
        }
    }

    // AdminPaymentCreateRequest — Creates a payment order for a user
    // POST /platform/admin/namespaces/{namespace}/users/{userId}/payment/orders
    public class AdminPaymentCreateRequest
    {
        // Required
        public string UserId { get; }
        public PlatformModels.PaymentOrderCreate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPaymentCreateRequest(string userId, PlatformModels.PaymentOrderCreate body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminPaymentRefundOrderRequest — Refunds a payment order
    // PUT /platform/admin/namespaces/{namespace}/users/{userId}/payment/orders/{paymentOrderNo}/refund
    public class AdminPaymentRefundOrderRequest
    {
        // Required
        public string PaymentOrderNo { get; }
        public string UserId { get; }
        public PlatformModels.PaymentOrderRefund Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPaymentRefundOrderRequest(string paymentOrderNo, string userId, PlatformModels.PaymentOrderRefund body)
        {
            PaymentOrderNo = paymentOrderNo;
            UserId = userId;
            Body = body;
        }
    }


    // AdminPaymentResource — admin-scoped payment operations.
    public class AdminPaymentResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminPaymentResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Queries payment notifications</summary>
        /// <remarks>
        /// <para>Queries payment notifications in the namespace. Returns paginated results using offset and limit.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:PAYMENT:NOTIFICATION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>endDate: Allowed format: \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}Z</description></item>
        /// <item><description>externalId: External order ID to filter by.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>notificationSource: Payment notification source filter.</description></item>
        /// <item><description>notificationType: Payment notification type filter.</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>paymentOrderNo: Payment order number to filter by.</description></item>
        /// <item><description>startDate: Allowed format: \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}Z</description></item>
        /// <item><description>status: Notification status filter.</description></item>
        /// </list>
        /// </remarks>
        // ListNotifications — Queries payment notifications
        // GET /platform/admin/namespaces/{namespace}/payment/notifications
        public async Task<PlatformModels.PaymentNotificationPagingSlicedResult> ListNotificationsAsync(
            AdminPaymentListNotificationsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/payment/notifications")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("endDate", req.EndDate)
                .WithQueryParamOptional("externalId", req.ExternalId)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("notificationSource", req.NotificationSource)
                .WithQueryParamOptional("notificationType", req.NotificationType)
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("paymentOrderNo", req.PaymentOrderNo)
                .WithQueryParamOptional("startDate", req.StartDate)
                .WithQueryParamOptional("status", req.Status)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PaymentNotificationPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Queries payment orders</summary>
        /// <remarks>
        /// <para>Queries payment orders in the namespace. Returns paginated results using offset and limit.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:PAYMENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>channel: Payment channel filter.</description></item>
        /// <item><description>extTxId: External transaction ID to filter by.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>status: Payment order status filter.</description></item>
        /// </list>
        /// </remarks>
        // ListOrders — Queries payment orders
        // GET /platform/admin/namespaces/{namespace}/payment/orders
        public async Task<PlatformModels.PaymentOrderPagingSlicedResult> ListOrdersAsync(
            AdminPaymentListOrdersRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/payment/orders")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("channel", req.Channel)
                .WithQueryParamOptional("extTxId", req.ExtTxId)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("status", req.Status)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PaymentOrderPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists payment order numbers by external transaction ID</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] List external order No by external transaction id. Other detail info: Returns: payment orders</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:PAYMENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>extTxId: External transaction ID to query payment orders by.</description></item>
        /// </list>
        /// </remarks>
        // ListOrdersByExternalTransactionId — Lists payment order numbers by external transaction ID
        // GET /platform/admin/namespaces/{namespace}/payment/orders/byExtTxId
        public async Task<List<string>> ListOrdersByExternalTransactionIdAsync(
            AdminPaymentListOrdersByExternalTransactionIdRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/payment/orders/byExtTxId")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("extTxId", req.ExtTxId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<string>>(Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a payment order by order number</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Get payment order by paymentOrderNo. Other detail info: Returns: payment order instance</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:PAYMENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>paymentOrderNo: Payment order number to retrieve.</description></item>
        /// </list>
        /// </remarks>
        // GetOrder — Retrieves a payment order by order number
        // GET /platform/admin/namespaces/{namespace}/payment/orders/{paymentOrderNo}
        public async Task<PlatformModels.PaymentOrderInfo> GetOrderAsync(
            AdminPaymentGetOrderRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/payment/orders/{paymentOrderNo}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("paymentOrderNo", req.PaymentOrderNo)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PaymentOrderInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Charges a payment order directly without the payment flow</summary>
        /// <remarks>
        /// <para>Charges an unpaid payment order directly, bypassing the payment flow. For test use only; forbidden in live environments.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:PAYMENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>paymentOrderNo: Payment order number to charge.</description></item>
        /// </list>
        /// </remarks>
        // Charge — Charges a payment order directly without the payment flow
        // PUT /platform/admin/namespaces/{namespace}/payment/orders/{paymentOrderNo}
        public async Task<PlatformModels.PaymentOrderInfo> ChargeAsync(
            AdminPaymentChargeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/payment/orders/{paymentOrderNo}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("paymentOrderNo", req.PaymentOrderNo)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PaymentOrderInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Simulates a payment notification for a sandbox order</summary>
        /// <remarks>
        /// <para>Simulates a payment notification on a sandbox payment order for testing purposes. Forbidden in live environments.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:PAYMENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>paymentOrderNo: Payment order number to simulate the notification for.</description></item>
        /// </list>
        /// </remarks>
        // MockNotification — Simulates a payment notification for a sandbox order
        // PUT /platform/admin/namespaces/{namespace}/payment/orders/{paymentOrderNo}/simulate-notification
        public async Task<PlatformModels.NotificationProcessResult> MockNotificationAsync(
            AdminPaymentMockNotificationRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/payment/orders/{paymentOrderNo}/simulate-notification")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("paymentOrderNo", req.PaymentOrderNo)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.NotificationProcessResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves the charge status of a payment order</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Get payment order charge status. Other detail info: Returns: payment order charge status</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:PAYMENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>paymentOrderNo: Payment order number to check.</description></item>
        /// </list>
        /// </remarks>
        // GetStatus — Retrieves the charge status of a payment order
        // GET /platform/admin/namespaces/{namespace}/payment/orders/{paymentOrderNo}/status
        public async Task<PlatformModels.PaymentOrderChargeStatus> GetStatusAsync(
            AdminPaymentGetStatusRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/payment/orders/{paymentOrderNo}/status")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("paymentOrderNo", req.PaymentOrderNo)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PaymentOrderChargeStatus>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a payment order for a user</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud][SERVICE COMMUNICATION ONLY] Creates a payment order from the justice service. Returns the payment station URL. Intended for internal service communication only.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:PAYMENT [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a payment order for a user
        // POST /platform/admin/namespaces/{namespace}/users/{userId}/payment/orders
        public async Task<PlatformModels.PaymentOrderInfo> CreateAsync(
            AdminPaymentCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/payment/orders")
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

            return JsonConvert.DeserializeObject<PlatformModels.PaymentOrderInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Refunds a payment order</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud][SERVICE COMMUNICATION ONLY] Refunds a payment order by paymentOrderNo from the justice service.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:PAYMENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>paymentOrderNo: Payment order number to refund.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // RefundOrder — Refunds a payment order
        // PUT /platform/admin/namespaces/{namespace}/users/{userId}/payment/orders/{paymentOrderNo}/refund
        public async Task<PlatformModels.PaymentOrderInfo> RefundOrderAsync(
            AdminPaymentRefundOrderRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/payment/orders/{paymentOrderNo}/refund")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("paymentOrderNo", req.PaymentOrderNo)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PaymentOrderInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}