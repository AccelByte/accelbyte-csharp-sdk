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




    // PaymentStationGetUrlRequest — Retrieves a payment URL for a payment order
    // POST /platform/public/namespaces/{namespace}/payment/link
    public class PaymentStationGetUrlRequest
    {
        // Required
        public PlatformModels.PaymentUrlCreate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public PaymentStationGetUrlRequest(PlatformModels.PaymentUrlCreate body)
        {
            Body = body;
        }
    }

    // PaymentStationGetMethodsRequest — Retrieves available payment methods for a payment order
    // GET /platform/public/namespaces/{namespace}/payment/methods
    public class PaymentStationGetMethodsRequest
    {
        // Required
        public string PaymentOrderNo { get; }

        // Optional
        public string Namespace { get; set; }

        public PaymentStationGetMethodsRequest(string paymentOrderNo)
        {
            PaymentOrderNo = paymentOrderNo;
        }
    }

    // PaymentStationGetUnpaidRequest — Retrieves payment order information
    // GET /platform/public/namespaces/{namespace}/payment/orders/{paymentOrderNo}/info
    public class PaymentStationGetUnpaidRequest
    {
        // Required
        public string PaymentOrderNo { get; }

        // Optional
        public string Namespace { get; set; }

        public PaymentStationGetUnpaidRequest(string paymentOrderNo)
        {
            PaymentOrderNo = paymentOrderNo;
        }
    }

    // PaymentStationPayRequest — Submits payment for a payment order
    // POST /platform/public/namespaces/{namespace}/payment/orders/{paymentOrderNo}/pay
    public class PaymentStationPayRequest
    {
        // Required
        public string PaymentOrderNo { get; }
        public PlatformModels.PaymentToken Body { get; }

        // Optional
        public string Namespace { get; set; }
        public string PaymentProvider { get; set; }
        public string ZipCode { get; set; }

        public PaymentStationPayRequest(string paymentOrderNo, PlatformModels.PaymentToken body)
        {
            PaymentOrderNo = paymentOrderNo;
            Body = body;
        }
    }

    // PaymentStationCheckPaidRequest — Checks the paid status of a payment order
    // GET /platform/public/namespaces/{namespace}/payment/orders/{paymentOrderNo}/status
    public class PaymentStationCheckPaidRequest
    {
        // Required
        public string PaymentOrderNo { get; }

        // Optional
        public string Namespace { get; set; }

        public PaymentStationCheckPaidRequest(string paymentOrderNo)
        {
            PaymentOrderNo = paymentOrderNo;
        }
    }

    // PaymentStationGetPublicConfigRequest — Retrieves the public configuration for a payment provider
    // GET /platform/public/namespaces/{namespace}/payment/publicconfig
    public class PaymentStationGetPublicConfigRequest
    {
        // Required
        public string PaymentProvider { get; }
        public string Region { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? Sandbox { get; set; }

        public PaymentStationGetPublicConfigRequest(string paymentProvider, string region)
        {
            PaymentProvider = paymentProvider;
            Region = region;
        }
    }

    // PaymentStationGetQrCodeRequest — Retrieves a QR code for a payment
    // GET /platform/public/namespaces/{namespace}/payment/qrcode
    public class PaymentStationGetQrCodeRequest
    {
        // Required
        public string Code { get; }

        // Optional
        public string Namespace { get; set; }

        public PaymentStationGetQrCodeRequest(string code)
        {
            Code = code;
        }
    }

    // PaymentStationNormalizedReturnUrlRequest — Normalizes a payment provider return URL after payment
    // GET /platform/public/namespaces/{namespace}/payment/returnurl
    public class PaymentStationNormalizedReturnUrlRequest
    {
        // Required
        public string OrderNo { get; }
        public string PaymentOrderNo { get; }
        public string PaymentProvider { get; }
        public string ReturnUrl { get; }

        // Optional
        public string Namespace { get; set; }
        public string PayerID { get; set; }
        public string Foreinginvoice { get; set; }
        public string InvoiceId { get; set; }
        public string Payload { get; set; }
        public string RedirectResult { get; set; }
        public string ResultCode { get; set; }
        public string SessionId { get; set; }
        public string Status { get; set; }
        public string Token { get; set; }
        public string Type { get; set; }
        public string UserId { get; set; }

        public PaymentStationNormalizedReturnUrlRequest(string orderNo, string paymentOrderNo, string paymentProvider, string returnUrl)
        {
            OrderNo = orderNo;
            PaymentOrderNo = paymentOrderNo;
            PaymentProvider = paymentProvider;
            ReturnUrl = returnUrl;
        }
    }

    // PaymentStationGetTaxRequest — Retrieves the tax calculation result for a payment order
    // GET /platform/public/namespaces/{namespace}/payment/tax
    public class PaymentStationGetTaxRequest
    {
        // Required
        public string PaymentOrderNo { get; }
        public string PaymentProvider { get; }

        // Optional
        public string Namespace { get; set; }
        public string ZipCode { get; set; }

        public PaymentStationGetTaxRequest(string paymentOrderNo, string paymentProvider)
        {
            PaymentOrderNo = paymentOrderNo;
            PaymentProvider = paymentProvider;
        }
    }


    // PaymentStationResource — public-scoped payment-station operations.
    public class PaymentStationResource
    {
        private readonly IAccelByteInstance _sdk;

        public PaymentStationResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves a payment URL for a payment order</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Retrieves a payment URL for a payment order. For Neon Pay, the neonPayConfig field sets separate success and cancel URLs; if absent, returnUrl applies to both.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetUrl — Retrieves a payment URL for a payment order
        // POST /platform/public/namespaces/{namespace}/payment/link
        public async Task<PlatformModels.PaymentUrl> GetUrlAsync(
            PaymentStationGetUrlRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/payment/link")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PaymentUrl>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves available payment methods for a payment order</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Get payment methods. Other detail info: Returns: Payment method list</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>paymentOrderNo: Payment order number to retrieve methods for.</description></item>
        /// </list>
        /// </remarks>
        // GetMethods — Retrieves available payment methods for a payment order
        // GET /platform/public/namespaces/{namespace}/payment/methods
        public async Task<List<PlatformModels.PaymentMethod>> GetMethodsAsync(
            PaymentStationGetMethodsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/payment/methods")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                
                .WithQueryParam("paymentOrderNo", req.PaymentOrderNo)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.PaymentMethod>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves payment order information</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Get payment order info. Other detail info: Returns: Payment order details</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>paymentOrderNo: Payment order number.</description></item>
        /// </list>
        /// </remarks>
        // GetUnpaid — Retrieves payment order information
        // GET /platform/public/namespaces/{namespace}/payment/orders/{paymentOrderNo}/info
        public async Task<PlatformModels.PaymentOrderDetails> GetUnpaidAsync(
            PaymentStationGetUnpaidRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/payment/orders/{paymentOrderNo}/info")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("paymentOrderNo", req.PaymentOrderNo)
                
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PaymentOrderDetails>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Submits payment for a payment order</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Do payment(For now, this only support checkout.com). Other detail info: Returns: Payment process result</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>paymentOrderNo: Payment order number to pay.</description></item>
        /// <item><description>paymentProvider: Payment provider to use for the transaction.</description></item>
        /// <item><description>zipCode: Billing ZIP code, used for tax calculation.</description></item>
        /// </list>
        /// </remarks>
        // Pay — Submits payment for a payment order
        // POST /platform/public/namespaces/{namespace}/payment/orders/{paymentOrderNo}/pay
        public async Task<PlatformModels.PaymentProcessResult> PayAsync(
            PaymentStationPayRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/payment/orders/{paymentOrderNo}/pay")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("paymentOrderNo", req.PaymentOrderNo)
                
                .WithQueryParamOptional("paymentProvider", req.PaymentProvider)
                .WithQueryParamOptional("zipCode", req.ZipCode)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PaymentProcessResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Checks the paid status of a payment order</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Check payment order paid status. Other detail info: Returns: Payment order paid result</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>paymentOrderNo: Payment order number.</description></item>
        /// </list>
        /// </remarks>
        // CheckPaid — Checks the paid status of a payment order
        // GET /platform/public/namespaces/{namespace}/payment/orders/{paymentOrderNo}/status
        public async Task<PlatformModels.PaymentOrderPaidResult> CheckPaidAsync(
            PaymentStationCheckPaidRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/payment/orders/{paymentOrderNo}/status")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("paymentOrderNo", req.PaymentOrderNo)
                
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PaymentOrderPaidResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves the public configuration for a payment provider</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Get payment provider public config, at current only Strip provide public config. Other detail info: Returns: Public config</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>sandbox: When true, returns the sandbox environment configuration.</description></item>
        /// <item><description>paymentProvider: Payment provider to retrieve the public configuration for.</description></item>
        /// <item><description>region: Region code for retrieving region-specific public configuration.</description></item>
        /// </list>
        /// </remarks>
        // GetPublicConfig — Retrieves the public configuration for a payment provider
        // GET /platform/public/namespaces/{namespace}/payment/publicconfig
        public async Task<Dictionary<string, object>> GetPublicConfigAsync(
            PaymentStationGetPublicConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/payment/publicconfig")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                
                .WithQueryParam("paymentProvider", req.PaymentProvider)
                .WithQueryParam("region", req.Region)
                .WithQueryParamOptional("sandbox", req.Sandbox?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<Dictionary<string, object>>(Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a QR code for a payment</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Get qrcode. Other detail info: Returns: QRCode image stream</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>code: QR code value from the payment provider.</description></item>
        /// </list>
        /// </remarks>
        // GetQrCode — Retrieves a QR code for a payment
        // GET /platform/public/namespaces/{namespace}/payment/qrcode
        public async Task<byte[]> GetQrCodeAsync(
            PaymentStationGetQrCodeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/payment/qrcode")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                
                .WithQueryParam("code", req.Code)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return resp.Body;
        }

        /// <summary>Normalizes a payment provider return URL after payment</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Normalizes the return URL after a payment provider redirect. Payment status values: DONE (payment completed), CANCELLED (cancelled before completion), PENDING (awaiting completion). Redirects to the configured return URL with payment result parameters appended.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>PayerID: PayPal payer id</description></item>
        /// <item><description>foreinginvoice: Alipay foreign invoice reference.</description></item>
        /// <item><description>invoice_id: Alipay invoice identifier.</description></item>
        /// <item><description>payload: Adyen redirect session data for checkout sdk</description></item>
        /// <item><description>redirectResult: Adyen redirect session data for drop in</description></item>
        /// <item><description>resultCode: Adyen redirect resultCode from checkout sdk</description></item>
        /// <item><description>sessionId: Adyen redirect session Id for drop in</description></item>
        /// <item><description>status: Paypal and xsolla will return this</description></item>
        /// <item><description>token: PayPal token</description></item>
        /// <item><description>type: Payment result type from the payment provider.</description></item>
        /// <item><description>user_id: User identifier from the payment provider.</description></item>
        /// <item><description>orderNo: Platform order no</description></item>
        /// <item><description>paymentOrderNo: Platform payment order no</description></item>
        /// <item><description>paymentProvider: Platform payment provider</description></item>
        /// <item><description>returnUrl: URL to redirect to after payment processing.</description></item>
        /// </list>
        /// </remarks>
        // NormalizedReturnUrl — Normalizes a payment provider return URL after payment
        // GET /platform/public/namespaces/{namespace}/payment/returnurl
        public async Task NormalizedReturnUrlAsync(
            PaymentStationNormalizedReturnUrlRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/payment/returnurl")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                
                .WithQueryParam("orderNo", req.OrderNo)
                .WithQueryParam("paymentOrderNo", req.PaymentOrderNo)
                .WithQueryParam("paymentProvider", req.PaymentProvider)
                .WithQueryParam("returnUrl", req.ReturnUrl)
                .WithQueryParamOptional("PayerID", req.PayerID)
                .WithQueryParamOptional("foreinginvoice", req.Foreinginvoice)
                .WithQueryParamOptional("invoice_id", req.InvoiceId)
                .WithQueryParamOptional("payload", req.Payload)
                .WithQueryParamOptional("redirectResult", req.RedirectResult)
                .WithQueryParamOptional("resultCode", req.ResultCode)
                .WithQueryParamOptional("sessionId", req.SessionId)
                .WithQueryParamOptional("status", req.Status)
                .WithQueryParamOptional("token", req.Token)
                .WithQueryParamOptional("type", req.Type)
                .WithQueryParamOptional("user_id", req.UserId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves the tax calculation result for a payment order</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Check and get a payment order's should pay tax. Other detail info: Returns: tax result</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>zipCode: Billing ZIP code for tax calculation.</description></item>
        /// <item><description>paymentOrderNo: Payment order number to calculate tax for.</description></item>
        /// <item><description>paymentProvider: Payment provider to use for tax calculation.</description></item>
        /// </list>
        /// </remarks>
        // GetTax — Retrieves the tax calculation result for a payment order
        // GET /platform/public/namespaces/{namespace}/payment/tax
        public async Task<PlatformModels.TaxResult> GetTaxAsync(
            PaymentStationGetTaxRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/payment/tax")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                
                .WithQueryParam("paymentOrderNo", req.PaymentOrderNo)
                .WithQueryParam("paymentProvider", req.PaymentProvider)
                .WithQueryParamOptional("zipCode", req.ZipCode)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.TaxResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

}