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





    // AdminPaymentsCreatePlatformOrderRequest — Creates a payment order from a non-Justice service
    // POST /platform/admin/namespaces/{namespace}/payment/orders
    public class AdminPaymentsCreatePlatformOrderRequest
    {
        // Required
        public PlatformModels.ExternalPaymentOrderCreate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPaymentsCreatePlatformOrderRequest(PlatformModels.ExternalPaymentOrderCreate body)
        {
            Body = body;
        }
    }

    // AdminPaymentsRefundPlatformOrderRequest — Refunds a payment order from a non-Justice service
    // PUT /platform/admin/namespaces/{namespace}/payment/orders/{paymentOrderNo}/refund
    public class AdminPaymentsRefundPlatformOrderRequest
    {
        // Required
        public string PaymentOrderNo { get; }
        public PlatformModels.PaymentOrderRefund Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPaymentsRefundPlatformOrderRequest(string paymentOrderNo, PlatformModels.PaymentOrderRefund body)
        {
            PaymentOrderNo = paymentOrderNo;
            Body = body;
        }
    }

    // AdminPaymentsSyncPlatformOrdersRequest — Syncs payment orders within a time range
    // GET /platform/admin/payment/orders
    public class AdminPaymentsSyncPlatformOrdersRequest
    {
        // Required
        public string End { get; }
        public string Start { get; }

        // Optional
        public string Namespace { get; set; }
        public string NextEvaluatedKey { get; set; }

        public AdminPaymentsSyncPlatformOrdersRequest(string end, string start)
        {
            End = end;
            Start = start;
        }
    }


    // AdminPaymentsResource — admin-scoped payments operations.
    public class AdminPaymentsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminPaymentsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Creates a payment order from a non-Justice service</summary>
        /// <remarks>
        /// <para>Creates a payment order from a non-Justice service such as a dedicated server. Returns the payment station URL. Intended for internal service communication only.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:PAYMENT [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // CreatePlatformOrder — Creates a payment order from a non-Justice service
        // POST /platform/admin/namespaces/{namespace}/payment/orders
        public async Task<PlatformModels.PaymentOrderCreateResult> CreatePlatformOrderAsync(
            AdminPaymentsCreatePlatformOrderRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/payment/orders")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PaymentOrderCreateResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Refunds a payment order from a non-Justice service</summary>
        /// <remarks>
        /// <para>Refunds a payment order from a non-Justice service such as a dedicated server. REFUNDED status means the order is already refunded (wallet payments); REFUNDING status means a webhook notification fires once the refund completes (real currency). For internal service use only.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:PAYMENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>paymentOrderNo: Payment order number to refund.</description></item>
        /// </list>
        /// </remarks>
        // RefundPlatformOrder — Refunds a payment order from a non-Justice service
        // PUT /platform/admin/namespaces/{namespace}/payment/orders/{paymentOrderNo}/refund
        public async Task<PlatformModels.PaymentOrderRefundResult> RefundPlatformOrderAsync(
            AdminPaymentsRefundPlatformOrderRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/payment/orders/{paymentOrderNo}/refund")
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

            return JsonConvert.DeserializeObject<PlatformModels.PaymentOrderRefundResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Syncs payment orders within a time range</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Sync payment orders. If response contains nextEvaluatedKey, please use it as query param in the next call to fetch the next batch, a batch has 1000 elements or less. Other detail info: Returns: sync payment orders</para>
        /// <para>Required permission: ADMIN:PAYMENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>nextEvaluatedKey: Pagination cursor from the previous response for fetching the next page.</description></item>
        /// <item><description>end: Exclude ISODateTimeFormat no millis like yyyy-MM-dd'T'HH:mm:ssZZ</description></item>
        /// <item><description>start: Include ISODateTimeFormat no millis like yyyy-MM-dd'T'HH:mm:ssZZ</description></item>
        /// </list>
        /// </remarks>
        // SyncPlatformOrders — Syncs payment orders within a time range
        // GET /platform/admin/payment/orders
        public async Task<PlatformModels.PaymentOrderSyncResult> SyncPlatformOrdersAsync(
            AdminPaymentsSyncPlatformOrdersRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/payment/orders")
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

            return JsonConvert.DeserializeObject<PlatformModels.PaymentOrderSyncResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}