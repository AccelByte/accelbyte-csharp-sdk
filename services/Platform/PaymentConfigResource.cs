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





    // AdminPaymentConfigGetDomainAllowListRequest — Retrieves the payment domain whitelist config for a namespace
    // GET /platform/admin/namespaces/{namespace}/payment/config/domains
    public class AdminPaymentConfigGetDomainAllowListRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminPaymentConfigGetDomainAllowListRequest()
        {
        }
    }

    // AdminPaymentConfigUpdateDomainAllowListRequest — Updates the payment domain whitelist config for a namespace
    // PUT /platform/admin/namespaces/{namespace}/payment/config/domains
    public class AdminPaymentConfigUpdateDomainAllowListRequest
    {
        // Required
        public PlatformModels.PaymentDomainWhitelistConfigEdit Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPaymentConfigUpdateDomainAllowListRequest(PlatformModels.PaymentDomainWhitelistConfigEdit body)
        {
            Body = body;
        }
    }

    // AdminPaymentConfigCheckAdyenRequest — Tests the Adyen payment provider configuration
    // POST /platform/admin/payment/config/merchant/adyenconfig/test
    public class AdminPaymentConfigCheckAdyenRequest
    {
        // Required
        public PlatformModels.AdyenConfig Body { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? Sandbox { get; set; }

        public AdminPaymentConfigCheckAdyenRequest(PlatformModels.AdyenConfig body)
        {
            Body = body;
        }
    }

    // AdminPaymentConfigCheckAlipayRequest — Tests the Alipay payment provider configuration
    // POST /platform/admin/payment/config/merchant/alipayconfig/test
    public class AdminPaymentConfigCheckAlipayRequest
    {
        // Required
        public PlatformModels.AliPayConfig Body { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? Sandbox { get; set; }

        public AdminPaymentConfigCheckAlipayRequest(PlatformModels.AliPayConfig body)
        {
            Body = body;
        }
    }

    // AdminPaymentConfigCheckCheckoutRequest — Tests the Checkout.com payment provider configuration
    // POST /platform/admin/payment/config/merchant/checkoutconfig/test
    public class AdminPaymentConfigCheckCheckoutRequest
    {
        // Required
        public PlatformModels.CheckoutConfig Body { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? Sandbox { get; set; }

        public AdminPaymentConfigCheckCheckoutRequest(PlatformModels.CheckoutConfig body)
        {
            Body = body;
        }
    }

    // AdminPaymentConfigGetMatchedMerchantRequest — Retrieves the matched payment merchant configuration for a region
    // GET /platform/admin/payment/config/merchant/matched
    public class AdminPaymentConfigGetMatchedMerchantRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string Region { get; set; }

        public AdminPaymentConfigGetMatchedMerchantRequest()
        {
        }
    }

    // AdminPaymentConfigCheckNeonpayRequest — Tests the Neon Pay payment provider configuration
    // POST /platform/admin/payment/config/merchant/neonpayconfig/test
    public class AdminPaymentConfigCheckNeonpayRequest
    {
        // Required
        public PlatformModels.NeonPayConfig Body { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? Sandbox { get; set; }

        public AdminPaymentConfigCheckNeonpayRequest(PlatformModels.NeonPayConfig body)
        {
            Body = body;
        }
    }

    // AdminPaymentConfigCheckPaypalRequest — Tests the PayPal payment provider configuration
    // POST /platform/admin/payment/config/merchant/paypalconfig/test
    public class AdminPaymentConfigCheckPaypalRequest
    {
        // Required
        public PlatformModels.PayPalConfig Body { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? Sandbox { get; set; }

        public AdminPaymentConfigCheckPaypalRequest(PlatformModels.PayPalConfig body)
        {
            Body = body;
        }
    }

    // AdminPaymentConfigCheckStripeRequest — Tests the Stripe payment provider configuration
    // POST /platform/admin/payment/config/merchant/stripeconfig/test
    public class AdminPaymentConfigCheckStripeRequest
    {
        // Required
        public PlatformModels.StripeConfig Body { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? Sandbox { get; set; }

        public AdminPaymentConfigCheckStripeRequest(PlatformModels.StripeConfig body)
        {
            Body = body;
        }
    }

    // AdminPaymentConfigCheckWxpayRequest — Tests the WxPay payment provider configuration
    // POST /platform/admin/payment/config/merchant/wxpayconfig/test
    public class AdminPaymentConfigCheckWxpayRequest
    {
        // Required
        public PlatformModels.WxPayConfigRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPaymentConfigCheckWxpayRequest(PlatformModels.WxPayConfigRequest body)
        {
            Body = body;
        }
    }

    // AdminPaymentConfigCheckXsollaRequest — Tests the Xsolla payment provider configuration
    // POST /platform/admin/payment/config/merchant/xsollaconfig/test
    public class AdminPaymentConfigCheckXsollaRequest
    {
        // Required
        public PlatformModels.XsollaConfig Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPaymentConfigCheckXsollaRequest(PlatformModels.XsollaConfig body)
        {
            Body = body;
        }
    }

    // AdminPaymentConfigGetMerchantRequest — Retrieves a payment merchant configuration
    // GET /platform/admin/payment/config/merchant/{id}
    public class AdminPaymentConfigGetMerchantRequest
    {
        // Required
        public string Id { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPaymentConfigGetMerchantRequest(string id)
        {
            Id = id;
        }
    }

    // AdminPaymentConfigUpdateAdyenRequest — Updates the Adyen configuration for a payment merchant
    // PUT /platform/admin/payment/config/merchant/{id}/adyenconfig
    public class AdminPaymentConfigUpdateAdyenRequest
    {
        // Required
        public string Id { get; }
        public PlatformModels.AdyenConfig Body { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? Sandbox { get; set; }
        public bool? Validate { get; set; }

        public AdminPaymentConfigUpdateAdyenRequest(string id, PlatformModels.AdyenConfig body)
        {
            Id = id;
            Body = body;
        }
    }

    // AdminPaymentConfigCheckAdyenByIdRequest — Tests the Adyen configuration for a payment merchant
    // GET /platform/admin/payment/config/merchant/{id}/adyenconfig/test
    public class AdminPaymentConfigCheckAdyenByIdRequest
    {
        // Required
        public string Id { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? Sandbox { get; set; }

        public AdminPaymentConfigCheckAdyenByIdRequest(string id)
        {
            Id = id;
        }
    }

    // AdminPaymentConfigUpdateAlipayRequest — Updates the Alipay configuration for a payment merchant
    // PUT /platform/admin/payment/config/merchant/{id}/alipayconfig
    public class AdminPaymentConfigUpdateAlipayRequest
    {
        // Required
        public string Id { get; }
        public PlatformModels.AliPayConfig Body { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? Sandbox { get; set; }
        public bool? Validate { get; set; }

        public AdminPaymentConfigUpdateAlipayRequest(string id, PlatformModels.AliPayConfig body)
        {
            Id = id;
            Body = body;
        }
    }

    // AdminPaymentConfigCheckAlipayByIdRequest — Tests the Alipay configuration for a payment merchant
    // GET /platform/admin/payment/config/merchant/{id}/alipayconfig/test
    public class AdminPaymentConfigCheckAlipayByIdRequest
    {
        // Required
        public string Id { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? Sandbox { get; set; }

        public AdminPaymentConfigCheckAlipayByIdRequest(string id)
        {
            Id = id;
        }
    }

    // AdminPaymentConfigUpdateCheckoutRequest — Updates the Checkout.com configuration for a payment merchant
    // PUT /platform/admin/payment/config/merchant/{id}/checkoutconfig
    public class AdminPaymentConfigUpdateCheckoutRequest
    {
        // Required
        public string Id { get; }
        public PlatformModels.CheckoutConfig Body { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? Sandbox { get; set; }
        public bool? Validate { get; set; }

        public AdminPaymentConfigUpdateCheckoutRequest(string id, PlatformModels.CheckoutConfig body)
        {
            Id = id;
            Body = body;
        }
    }

    // AdminPaymentConfigCheckCheckoutByIdRequest — Tests the Checkout.com configuration for a payment merchant
    // GET /platform/admin/payment/config/merchant/{id}/checkoutconfig/test
    public class AdminPaymentConfigCheckCheckoutByIdRequest
    {
        // Required
        public string Id { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? Sandbox { get; set; }

        public AdminPaymentConfigCheckCheckoutByIdRequest(string id)
        {
            Id = id;
        }
    }

    // AdminPaymentConfigUpdateNeonpayRequest — Updates the Neon Pay configuration for a payment merchant
    // PUT /platform/admin/payment/config/merchant/{id}/neonpayconfig
    public class AdminPaymentConfigUpdateNeonpayRequest
    {
        // Required
        public string Id { get; }
        public PlatformModels.NeonPayConfig Body { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? Sandbox { get; set; }
        public bool? Validate { get; set; }

        public AdminPaymentConfigUpdateNeonpayRequest(string id, PlatformModels.NeonPayConfig body)
        {
            Id = id;
            Body = body;
        }
    }

    // AdminPaymentConfigCheckNeonpayByIdRequest — Tests the Neon Pay configuration for a payment merchant
    // GET /platform/admin/payment/config/merchant/{id}/neonpayconfig/test
    public class AdminPaymentConfigCheckNeonpayByIdRequest
    {
        // Required
        public string Id { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? Sandbox { get; set; }

        public AdminPaymentConfigCheckNeonpayByIdRequest(string id)
        {
            Id = id;
        }
    }

    // AdminPaymentConfigUpdatePaypalRequest — Updates the PayPal configuration for a payment merchant
    // PUT /platform/admin/payment/config/merchant/{id}/paypalconfig
    public class AdminPaymentConfigUpdatePaypalRequest
    {
        // Required
        public string Id { get; }
        public PlatformModels.PayPalConfig Body { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? Sandbox { get; set; }
        public bool? Validate { get; set; }

        public AdminPaymentConfigUpdatePaypalRequest(string id, PlatformModels.PayPalConfig body)
        {
            Id = id;
            Body = body;
        }
    }

    // AdminPaymentConfigCheckPaypalByIdRequest — Tests the PayPal configuration for a payment merchant
    // GET /platform/admin/payment/config/merchant/{id}/paypalconfig/test
    public class AdminPaymentConfigCheckPaypalByIdRequest
    {
        // Required
        public string Id { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? Sandbox { get; set; }

        public AdminPaymentConfigCheckPaypalByIdRequest(string id)
        {
            Id = id;
        }
    }

    // AdminPaymentConfigUpdateStripeRequest — Updates the Stripe configuration for a payment merchant
    // PUT /platform/admin/payment/config/merchant/{id}/stripeconfig
    public class AdminPaymentConfigUpdateStripeRequest
    {
        // Required
        public string Id { get; }
        public PlatformModels.StripeConfig Body { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? Sandbox { get; set; }
        public bool? Validate { get; set; }

        public AdminPaymentConfigUpdateStripeRequest(string id, PlatformModels.StripeConfig body)
        {
            Id = id;
            Body = body;
        }
    }

    // AdminPaymentConfigCheckStripeByIdRequest — Tests the Stripe configuration for a payment merchant
    // GET /platform/admin/payment/config/merchant/{id}/stripeconfig/test
    public class AdminPaymentConfigCheckStripeByIdRequest
    {
        // Required
        public string Id { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? Sandbox { get; set; }

        public AdminPaymentConfigCheckStripeByIdRequest(string id)
        {
            Id = id;
        }
    }

    // AdminPaymentConfigUpdateWxpayRequest — Updates the WxPay configuration for a payment merchant
    // PUT /platform/admin/payment/config/merchant/{id}/wxpayconfig
    public class AdminPaymentConfigUpdateWxpayRequest
    {
        // Required
        public string Id { get; }
        public PlatformModels.WxPayConfigRequest Body { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? Validate { get; set; }

        public AdminPaymentConfigUpdateWxpayRequest(string id, PlatformModels.WxPayConfigRequest body)
        {
            Id = id;
            Body = body;
        }
    }

    // AdminPaymentConfigUpdateWxpayCertificateRequest — Uploads the WxPay certificate file for a payment merchant
    // PUT /platform/admin/payment/config/merchant/{id}/wxpayconfig/cert
    public class AdminPaymentConfigUpdateWxpayCertificateRequest
    {
        // Required
        public string Id { get; }

        // Optional
        public string Namespace { get; set; }
        public System.IO.Stream File { get; set; }

        public AdminPaymentConfigUpdateWxpayCertificateRequest(string id)
        {
            Id = id;
        }
    }

    // AdminPaymentConfigCheckWxpayByIdRequest — Tests the WxPay configuration for a payment merchant
    // GET /platform/admin/payment/config/merchant/{id}/wxpayconfig/test
    public class AdminPaymentConfigCheckWxpayByIdRequest
    {
        // Required
        public string Id { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPaymentConfigCheckWxpayByIdRequest(string id)
        {
            Id = id;
        }
    }

    // AdminPaymentConfigUpdateXsollaRequest — Updates the Xsolla configuration for a payment merchant
    // PUT /platform/admin/payment/config/merchant/{id}/xsollaconfig
    public class AdminPaymentConfigUpdateXsollaRequest
    {
        // Required
        public string Id { get; }
        public PlatformModels.XsollaConfig Body { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? Validate { get; set; }

        public AdminPaymentConfigUpdateXsollaRequest(string id, PlatformModels.XsollaConfig body)
        {
            Id = id;
            Body = body;
        }
    }

    // AdminPaymentConfigCheckXsollaByIdRequest — Tests the Xsolla configuration for a payment merchant
    // GET /platform/admin/payment/config/merchant/{id}/xsollaconfig/test
    public class AdminPaymentConfigCheckXsollaByIdRequest
    {
        // Required
        public string Id { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPaymentConfigCheckXsollaByIdRequest(string id)
        {
            Id = id;
        }
    }

    // AdminPaymentConfigUpdateXsollaUiRequest — Updates the Xsolla UI configuration for a payment merchant
    // PUT /platform/admin/payment/config/merchant/{id}/xsollauiconfig
    public class AdminPaymentConfigUpdateXsollaUiRequest
    {
        // Required
        public string Id { get; }
        public PlatformModels.XsollaPaywallConfigRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPaymentConfigUpdateXsollaUiRequest(string id, PlatformModels.XsollaPaywallConfigRequest body)
        {
            Id = id;
            Body = body;
        }
    }

    // AdminPaymentConfigListProvidersRequest — Queries payment provider configurations
    // GET /platform/admin/payment/config/provider
    public class AdminPaymentConfigListProvidersRequest
    {
        // Optional
        public string Namespace { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public string Region { get; set; }

        public AdminPaymentConfigListProvidersRequest()
        {
        }
    }

    // AdminPaymentConfigCreateProviderRequest — Creates a payment provider configuration
    // POST /platform/admin/payment/config/provider
    public class AdminPaymentConfigCreateProviderRequest
    {
        // Required
        public PlatformModels.PaymentProviderConfigEdit Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPaymentConfigCreateProviderRequest(PlatformModels.PaymentProviderConfigEdit body)
        {
            Body = body;
        }
    }

    // AdminPaymentConfigListAggregateProvidersRequest — Retrieves available aggregate payment providers
    // GET /platform/admin/payment/config/provider/aggregate
    public class AdminPaymentConfigListAggregateProvidersRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminPaymentConfigListAggregateProvidersRequest()
        {
        }
    }

    // AdminPaymentConfigGetMatchedProviderRequest — Retrieves the matched payment provider configuration for a namespace and region
    // GET /platform/admin/payment/config/provider/matched
    public class AdminPaymentConfigGetMatchedProviderRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string Region { get; set; }

        public AdminPaymentConfigGetMatchedProviderRequest()
        {
        }
    }

    // AdminPaymentConfigListSpecialProvidersRequest — Retrieves available special payment providers
    // GET /platform/admin/payment/config/provider/special
    public class AdminPaymentConfigListSpecialProvidersRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminPaymentConfigListSpecialProvidersRequest()
        {
        }
    }

    // AdminPaymentConfigUpdateProviderRequest — Updates a payment provider configuration
    // PUT /platform/admin/payment/config/provider/{id}
    public class AdminPaymentConfigUpdateProviderRequest
    {
        // Required
        public string Id { get; }
        public PlatformModels.PaymentProviderConfigEdit Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPaymentConfigUpdateProviderRequest(string id, PlatformModels.PaymentProviderConfigEdit body)
        {
            Id = id;
            Body = body;
        }
    }

    // AdminPaymentConfigDeleteProviderRequest — Deletes a payment provider configuration
    // DELETE /platform/admin/payment/config/provider/{id}
    public class AdminPaymentConfigDeleteProviderRequest
    {
        // Required
        public string Id { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPaymentConfigDeleteProviderRequest(string id)
        {
            Id = id;
        }
    }

    // AdminPaymentConfigGetTaxRequest — Retrieves the global payment tax configuration
    // GET /platform/admin/payment/config/tax
    public class AdminPaymentConfigGetTaxRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminPaymentConfigGetTaxRequest()
        {
        }
    }

    // AdminPaymentConfigUpdateTaxRequest — Updates the global payment tax configuration
    // PUT /platform/admin/payment/config/tax
    public class AdminPaymentConfigUpdateTaxRequest
    {
        // Required
        public PlatformModels.PaymentTaxConfigEdit Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPaymentConfigUpdateTaxRequest(PlatformModels.PaymentTaxConfigEdit body)
        {
            Body = body;
        }
    }


    // AdminPaymentConfigResource — admin-scoped payment-config operations.
    public class AdminPaymentConfigResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminPaymentConfigResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves the payment domain whitelist config for a namespace</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Get payment domain whitelist config by namespace. Other detail info: Returns: payment domain whitelist config info</para>
        /// <para>Required permission: ADMIN:PAYMENT:CONFIG [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetDomainAllowList — Retrieves the payment domain whitelist config for a namespace
        // GET /platform/admin/namespaces/{namespace}/payment/config/domains
        public async Task<PlatformModels.PaymentDomainWhitelistConfigInfo> GetDomainAllowListAsync(
            AdminPaymentConfigGetDomainAllowListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/payment/config/domains")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PaymentDomainWhitelistConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the payment domain whitelist config for a namespace</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Updates the payment domain whitelist for a namespace. Domains must include the protocol (http/https), but validation checks only the host portion of the URL.</para>
        /// <para>Required permission: ADMIN:PAYMENT:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateDomainAllowList — Updates the payment domain whitelist config for a namespace
        // PUT /platform/admin/namespaces/{namespace}/payment/config/domains
        public async Task<PlatformModels.PaymentDomainWhitelistConfigInfo> UpdateDomainAllowListAsync(
            AdminPaymentConfigUpdateDomainAllowListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/payment/config/domains")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PaymentDomainWhitelistConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Tests the Adyen payment provider configuration</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Tests the Adyen configuration. Required fields: apiKey, merchantAccount. Optional fields: notificationHmacKey, notificationUsername, notificationPassword, liveEndpointUrlPrefix, allowedPaymentMethods, blockedPaymentMethods, settings.</para>
        /// <para>Required permission: ADMIN:PAYMENT:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>sandbox: When true, tests against the Adyen sandbox environment instead of production.</description></item>
        /// </list>
        /// </remarks>
        // CheckAdyen — Tests the Adyen payment provider configuration
        // POST /platform/admin/payment/config/merchant/adyenconfig/test
        public async Task<PlatformModels.TestResult> CheckAdyenAsync(
            AdminPaymentConfigCheckAdyenRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/payment/config/merchant/adyenconfig/test")
                .WithBearerToken(ct)
                .WithQueryParamOptional("sandbox", req.Sandbox?.ToString().ToLower())
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.TestResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Tests the Alipay payment provider configuration</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Test AliPay configuration.Reference: Alipay Document. Other detail info: Returns: test result</para>
        /// <para>Required permission: ADMIN:PAYMENT:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>sandbox: When true, tests against the Alipay sandbox environment instead of production.</description></item>
        /// </list>
        /// </remarks>
        // CheckAlipay — Tests the Alipay payment provider configuration
        // POST /platform/admin/payment/config/merchant/alipayconfig/test
        public async Task<PlatformModels.TestResult> CheckAlipayAsync(
            AdminPaymentConfigCheckAlipayRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/payment/config/merchant/alipayconfig/test")
                .WithBearerToken(ct)
                .WithQueryParamOptional("sandbox", req.Sandbox?.ToString().ToLower())
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.TestResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Tests the Checkout.com payment provider configuration</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Tests the Checkout.com configuration. Required fields: publicKey, secretKey.</para>
        /// <para>Required permission: ADMIN:PAYMENT:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>sandbox: When true, tests against the Checkout.com sandbox environment instead of production.</description></item>
        /// </list>
        /// </remarks>
        // CheckCheckout — Tests the Checkout.com payment provider configuration
        // POST /platform/admin/payment/config/merchant/checkoutconfig/test
        public async Task<PlatformModels.TestResult> CheckCheckoutAsync(
            AdminPaymentConfigCheckCheckoutRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/payment/config/merchant/checkoutconfig/test")
                .WithBearerToken(ct)
                .WithQueryParamOptional("sandbox", req.Sandbox?.ToString().ToLower())
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.TestResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves the matched payment merchant configuration for a region</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Debug matched payment merchant config. Other detail info: Returns: payment merchant config info</para>
        /// <para>Required permission: ADMIN:PAYMENT:CONFIG [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>region: Region code to match the payment merchant configuration against.</description></item>
        /// </list>
        /// </remarks>
        // GetMatchedMerchant — Retrieves the matched payment merchant configuration for a region
        // GET /platform/admin/payment/config/merchant/matched
        public async Task<PlatformModels.PaymentMerchantConfigInfo> GetMatchedMerchantAsync(
            AdminPaymentConfigGetMatchedMerchantRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/payment/config/merchant/matched")
                .WithBearerToken(ct)
                .WithQueryParamOptional("namespace", req.Namespace)
                .WithQueryParamOptional("region", req.Region)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PaymentMerchantConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Tests the Neon Pay payment provider configuration</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Tests the Neon Pay configuration. Required fields: apiKey, webhookSecretKey.</para>
        /// <para>Required permission: ADMIN:PAYMENT:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>sandbox: When true, tests against the Neon Pay sandbox environment instead of production.</description></item>
        /// </list>
        /// </remarks>
        // CheckNeonpay — Tests the Neon Pay payment provider configuration
        // POST /platform/admin/payment/config/merchant/neonpayconfig/test
        public async Task<PlatformModels.TestResult> CheckNeonpayAsync(
            AdminPaymentConfigCheckNeonpayRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/payment/config/merchant/neonpayconfig/test")
                .WithBearerToken(ct)
                .WithQueryParamOptional("sandbox", req.Sandbox?.ToString().ToLower())
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.TestResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Tests the PayPal payment provider configuration</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Tests the PayPal configuration. Required fields: clientID, clientSecret. Optional fields: webHookId.</para>
        /// <para>Required permission: ADMIN:PAYMENT:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>sandbox: When true, tests against the PayPal sandbox environment instead of production.</description></item>
        /// </list>
        /// </remarks>
        // CheckPaypal — Tests the PayPal payment provider configuration
        // POST /platform/admin/payment/config/merchant/paypalconfig/test
        public async Task<PlatformModels.TestResult> CheckPaypalAsync(
            AdminPaymentConfigCheckPaypalRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/payment/config/merchant/paypalconfig/test")
                .WithBearerToken(ct)
                .WithQueryParamOptional("sandbox", req.Sandbox?.ToString().ToLower())
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.TestResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Tests the Stripe payment provider configuration</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Tests the Stripe configuration. Required fields: secretKey, allowedPaymentMethodTypes. Optional fields: publishableKey, webhookSecret.</para>
        /// <para>Required permission: ADMIN:PAYMENT:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>sandbox: When true, tests against the Stripe sandbox environment instead of production.</description></item>
        /// </list>
        /// </remarks>
        // CheckStripe — Tests the Stripe payment provider configuration
        // POST /platform/admin/payment/config/merchant/stripeconfig/test
        public async Task<PlatformModels.TestResult> CheckStripeAsync(
            AdminPaymentConfigCheckStripeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/payment/config/merchant/stripeconfig/test")
                .WithBearerToken(ct)
                .WithQueryParamOptional("sandbox", req.Sandbox?.ToString().ToLower())
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.TestResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Tests the WxPay payment provider configuration</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Tests the WxPay payment provider configuration.</para>
        /// <para>Required permission: ADMIN:PAYMENT:CONFIG [UPDATE]</para>
        /// </remarks>
        // CheckWxpay — Tests the WxPay payment provider configuration
        // POST /platform/admin/payment/config/merchant/wxpayconfig/test
        public async Task<PlatformModels.TestResult> CheckWxpayAsync(
            AdminPaymentConfigCheckWxpayRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/payment/config/merchant/wxpayconfig/test")
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.TestResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Tests the Xsolla payment provider configuration</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Tests the Xsolla payment configuration. Required fields: merchantId, projectId, apiKey. Optional: projectSecretKey.</para>
        /// <para>Required permission: ADMIN:PAYMENT:CONFIG [UPDATE]</para>
        /// </remarks>
        // CheckXsolla — Tests the Xsolla payment provider configuration
        // POST /platform/admin/payment/config/merchant/xsollaconfig/test
        public async Task<PlatformModels.TestResult> CheckXsollaAsync(
            AdminPaymentConfigCheckXsollaRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/payment/config/merchant/xsollaconfig/test")
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.TestResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a payment merchant configuration</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Get payment merchant config by id. Other detail info: Returns: payment merchant config info</para>
        /// <para>Required permission: ADMIN:PAYMENT:CONFIG [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>id: Payment merchant configuration identifier.</description></item>
        /// </list>
        /// </remarks>
        // GetMerchant — Retrieves a payment merchant configuration
        // GET /platform/admin/payment/config/merchant/{id}
        public async Task<PlatformModels.PaymentMerchantConfigInfo> GetMerchantAsync(
            AdminPaymentConfigGetMerchantRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/payment/config/merchant/{id}")
                .WithPathParam("id", req.Id)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PaymentMerchantConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the Adyen configuration for a payment merchant</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Update adyen config. Other detail info: Returns: updated payment merchant config</para>
        /// <para>Required permission: ADMIN:PAYMENT:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>id: Payment merchant configuration identifier.</description></item>
        /// <item><description>sandbox: When true, targets the Adyen sandbox environment instead of production.</description></item>
        /// <item><description>validate: When true, validates the configuration before saving.</description></item>
        /// </list>
        /// </remarks>
        // UpdateAdyen — Updates the Adyen configuration for a payment merchant
        // PUT /platform/admin/payment/config/merchant/{id}/adyenconfig
        public async Task<PlatformModels.PaymentMerchantConfigInfo> UpdateAdyenAsync(
            AdminPaymentConfigUpdateAdyenRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/payment/config/merchant/{id}/adyenconfig")
                .WithPathParam("id", req.Id)
                .WithBearerToken(ct)
                .WithQueryParamOptional("sandbox", req.Sandbox?.ToString().ToLower())
                .WithQueryParamOptional("validate", req.Validate?.ToString().ToLower())
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PaymentMerchantConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Tests the Adyen configuration for a payment merchant</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Test adyen configuration in payment merchant config. Other detail info: Returns: test adyen config</para>
        /// <para>Required permission: ADMIN:PAYMENT:CONFIG [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>id: Payment merchant configuration identifier.</description></item>
        /// <item><description>sandbox: When true, tests against the Adyen sandbox environment instead of production.</description></item>
        /// </list>
        /// </remarks>
        // CheckAdyenById — Tests the Adyen configuration for a payment merchant
        // GET /platform/admin/payment/config/merchant/{id}/adyenconfig/test
        public async Task<PlatformModels.TestResult> CheckAdyenByIdAsync(
            AdminPaymentConfigCheckAdyenByIdRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/payment/config/merchant/{id}/adyenconfig/test")
                .WithPathParam("id", req.Id)
                .WithBearerToken(ct)
                .WithQueryParamOptional("sandbox", req.Sandbox?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.TestResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the Alipay configuration for a payment merchant</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Update alipay configuration. Other detail info: Returns: updated payment merchant config</para>
        /// <para>Required permission: ADMIN:PAYMENT:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>id: Payment merchant configuration identifier.</description></item>
        /// <item><description>sandbox: When true, targets the Alipay sandbox environment instead of production.</description></item>
        /// <item><description>validate: When true, validates the configuration before saving.</description></item>
        /// </list>
        /// </remarks>
        // UpdateAlipay — Updates the Alipay configuration for a payment merchant
        // PUT /platform/admin/payment/config/merchant/{id}/alipayconfig
        public async Task<PlatformModels.PaymentMerchantConfigInfo> UpdateAlipayAsync(
            AdminPaymentConfigUpdateAlipayRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/payment/config/merchant/{id}/alipayconfig")
                .WithPathParam("id", req.Id)
                .WithBearerToken(ct)
                .WithQueryParamOptional("sandbox", req.Sandbox?.ToString().ToLower())
                .WithQueryParamOptional("validate", req.Validate?.ToString().ToLower())
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PaymentMerchantConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Tests the Alipay configuration for a payment merchant</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Test AliPay configuration in payment merchant config. Reference: Alipay Document. Other detail info: Returns: test alipay config</para>
        /// <para>Required permission: ADMIN:PAYMENT:CONFIG [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>id: Payment merchant configuration identifier.</description></item>
        /// <item><description>sandbox: When true, tests against the Alipay sandbox environment instead of production.</description></item>
        /// </list>
        /// </remarks>
        // CheckAlipayById — Tests the Alipay configuration for a payment merchant
        // GET /platform/admin/payment/config/merchant/{id}/alipayconfig/test
        public async Task<PlatformModels.TestResult> CheckAlipayByIdAsync(
            AdminPaymentConfigCheckAlipayByIdRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/payment/config/merchant/{id}/alipayconfig/test")
                .WithPathParam("id", req.Id)
                .WithBearerToken(ct)
                .WithQueryParamOptional("sandbox", req.Sandbox?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.TestResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the Checkout.com configuration for a payment merchant</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Update checkout.com config. Other detail info: Returns: updated payment merchant config</para>
        /// <para>Required permission: ADMIN:PAYMENT:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>id: Payment merchant configuration identifier.</description></item>
        /// <item><description>sandbox: When true, targets the Checkout.com sandbox environment instead of production.</description></item>
        /// <item><description>validate: When true, validates the configuration before saving.</description></item>
        /// </list>
        /// </remarks>
        // UpdateCheckout — Updates the Checkout.com configuration for a payment merchant
        // PUT /platform/admin/payment/config/merchant/{id}/checkoutconfig
        public async Task<PlatformModels.PaymentMerchantConfigInfo> UpdateCheckoutAsync(
            AdminPaymentConfigUpdateCheckoutRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/payment/config/merchant/{id}/checkoutconfig")
                .WithPathParam("id", req.Id)
                .WithBearerToken(ct)
                .WithQueryParamOptional("sandbox", req.Sandbox?.ToString().ToLower())
                .WithQueryParamOptional("validate", req.Validate?.ToString().ToLower())
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PaymentMerchantConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Tests the Checkout.com configuration for a payment merchant</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Test checkout.com configuration in payment merchant config. Other detail info: Returns: test result</para>
        /// <para>Required permission: ADMIN:PAYMENT:CONFIG [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>id: Payment merchant configuration identifier.</description></item>
        /// <item><description>sandbox: When true, tests against the Checkout.com sandbox environment instead of production.</description></item>
        /// </list>
        /// </remarks>
        // CheckCheckoutById — Tests the Checkout.com configuration for a payment merchant
        // GET /platform/admin/payment/config/merchant/{id}/checkoutconfig/test
        public async Task<PlatformModels.TestResult> CheckCheckoutByIdAsync(
            AdminPaymentConfigCheckCheckoutByIdRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/payment/config/merchant/{id}/checkoutconfig/test")
                .WithPathParam("id", req.Id)
                .WithBearerToken(ct)
                .WithQueryParamOptional("sandbox", req.Sandbox?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.TestResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the Neon Pay configuration for a payment merchant</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Update Neon Pay config. Other detail info: Returns: updated payment merchant config</para>
        /// <para>Required permission: ADMIN:PAYMENT:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>id: Payment merchant configuration identifier.</description></item>
        /// <item><description>sandbox: When true, targets the Neon Pay sandbox environment instead of production.</description></item>
        /// <item><description>validate: When true, validates the configuration before saving.</description></item>
        /// </list>
        /// </remarks>
        // UpdateNeonpay — Updates the Neon Pay configuration for a payment merchant
        // PUT /platform/admin/payment/config/merchant/{id}/neonpayconfig
        public async Task<PlatformModels.PaymentMerchantConfigInfo> UpdateNeonpayAsync(
            AdminPaymentConfigUpdateNeonpayRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/payment/config/merchant/{id}/neonpayconfig")
                .WithPathParam("id", req.Id)
                .WithBearerToken(ct)
                .WithQueryParamOptional("sandbox", req.Sandbox?.ToString().ToLower())
                .WithQueryParamOptional("validate", req.Validate?.ToString().ToLower())
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PaymentMerchantConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Tests the Neon Pay configuration for a payment merchant</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Test Neon Pay configuration in payment merchant config. Other detail info: Returns: test result</para>
        /// <para>Required permission: ADMIN:PAYMENT:CONFIG [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>id: Payment merchant configuration identifier.</description></item>
        /// <item><description>sandbox: When true, tests against the Neon Pay sandbox environment instead of production.</description></item>
        /// </list>
        /// </remarks>
        // CheckNeonpayById — Tests the Neon Pay configuration for a payment merchant
        // GET /platform/admin/payment/config/merchant/{id}/neonpayconfig/test
        public async Task<PlatformModels.TestResult> CheckNeonpayByIdAsync(
            AdminPaymentConfigCheckNeonpayByIdRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/payment/config/merchant/{id}/neonpayconfig/test")
                .WithPathParam("id", req.Id)
                .WithBearerToken(ct)
                .WithQueryParamOptional("sandbox", req.Sandbox?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.TestResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the PayPal configuration for a payment merchant</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Update PayPal config. Other detail info: Returns: updated payment merchant config</para>
        /// <para>Required permission: ADMIN:PAYMENT:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>id: Payment merchant configuration identifier.</description></item>
        /// <item><description>sandbox: When true, targets the PayPal sandbox environment instead of production.</description></item>
        /// <item><description>validate: When true, validates the configuration before saving.</description></item>
        /// </list>
        /// </remarks>
        // UpdatePaypal — Updates the PayPal configuration for a payment merchant
        // PUT /platform/admin/payment/config/merchant/{id}/paypalconfig
        public async Task<PlatformModels.PaymentMerchantConfigInfo> UpdatePaypalAsync(
            AdminPaymentConfigUpdatePaypalRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/payment/config/merchant/{id}/paypalconfig")
                .WithPathParam("id", req.Id)
                .WithBearerToken(ct)
                .WithQueryParamOptional("sandbox", req.Sandbox?.ToString().ToLower())
                .WithQueryParamOptional("validate", req.Validate?.ToString().ToLower())
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PaymentMerchantConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Tests the PayPal configuration for a payment merchant</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Test PayPal configuration in payment merchant config. Other detail info: Returns: test result</para>
        /// <para>Required permission: ADMIN:PAYMENT:CONFIG [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>id: Payment merchant configuration identifier.</description></item>
        /// <item><description>sandbox: When true, tests against the PayPal sandbox environment instead of production.</description></item>
        /// </list>
        /// </remarks>
        // CheckPaypalById — Tests the PayPal configuration for a payment merchant
        // GET /platform/admin/payment/config/merchant/{id}/paypalconfig/test
        public async Task<PlatformModels.TestResult> CheckPaypalByIdAsync(
            AdminPaymentConfigCheckPaypalByIdRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/payment/config/merchant/{id}/paypalconfig/test")
                .WithPathParam("id", req.Id)
                .WithBearerToken(ct)
                .WithQueryParamOptional("sandbox", req.Sandbox?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.TestResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the Stripe configuration for a payment merchant</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Update stripe config. Other detail info: Returns: updated payment merchant config</para>
        /// <para>Required permission: ADMIN:PAYMENT:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>id: Payment merchant configuration identifier.</description></item>
        /// <item><description>sandbox: When true, targets the Stripe sandbox environment instead of production.</description></item>
        /// <item><description>validate: When true, validates the configuration before saving.</description></item>
        /// </list>
        /// </remarks>
        // UpdateStripe — Updates the Stripe configuration for a payment merchant
        // PUT /platform/admin/payment/config/merchant/{id}/stripeconfig
        public async Task<PlatformModels.PaymentMerchantConfigInfo> UpdateStripeAsync(
            AdminPaymentConfigUpdateStripeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/payment/config/merchant/{id}/stripeconfig")
                .WithPathParam("id", req.Id)
                .WithBearerToken(ct)
                .WithQueryParamOptional("sandbox", req.Sandbox?.ToString().ToLower())
                .WithQueryParamOptional("validate", req.Validate?.ToString().ToLower())
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PaymentMerchantConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Tests the Stripe configuration for a payment merchant</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Test stripe configuration in payment merchant config. Other detail info: Returns: test adyen config</para>
        /// <para>Required permission: ADMIN:PAYMENT:CONFIG [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>id: Payment merchant configuration identifier.</description></item>
        /// <item><description>sandbox: When true, tests against the Stripe sandbox environment instead of production.</description></item>
        /// </list>
        /// </remarks>
        // CheckStripeById — Tests the Stripe configuration for a payment merchant
        // GET /platform/admin/payment/config/merchant/{id}/stripeconfig/test
        public async Task<PlatformModels.TestResult> CheckStripeByIdAsync(
            AdminPaymentConfigCheckStripeByIdRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/payment/config/merchant/{id}/stripeconfig/test")
                .WithPathParam("id", req.Id)
                .WithBearerToken(ct)
                .WithQueryParamOptional("sandbox", req.Sandbox?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.TestResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the WxPay configuration for a payment merchant</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Update wxpay configuration. Other detail info: Returns: updated payment merchant config</para>
        /// <para>Required permission: ADMIN:PAYMENT:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>id: Payment merchant configuration identifier.</description></item>
        /// <item><description>validate: When true, validates the configuration before saving.</description></item>
        /// </list>
        /// </remarks>
        // UpdateWxpay — Updates the WxPay configuration for a payment merchant
        // PUT /platform/admin/payment/config/merchant/{id}/wxpayconfig
        public async Task<PlatformModels.PaymentMerchantConfigInfo> UpdateWxpayAsync(
            AdminPaymentConfigUpdateWxpayRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/payment/config/merchant/{id}/wxpayconfig")
                .WithPathParam("id", req.Id)
                .WithBearerToken(ct)
                .WithQueryParamOptional("validate", req.Validate?.ToString().ToLower())
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PaymentMerchantConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Uploads the WxPay certificate file for a payment merchant</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Upload wxpay cert file. Other detail info: Returns: updated payment merchant config</para>
        /// <para>Required permission: ADMIN:PAYMENT:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>id: Payment merchant configuration identifier.</description></item>
        /// <item><description>file: WxPay certificate file to upload.</description></item>
        /// </list>
        /// </remarks>
        // UpdateWxpayCertificate — Uploads the WxPay certificate file for a payment merchant
        // PUT /platform/admin/payment/config/merchant/{id}/wxpayconfig/cert
        public async Task<PlatformModels.PaymentMerchantConfigInfo> UpdateWxpayCertificateAsync(
            AdminPaymentConfigUpdateWxpayCertificateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/payment/config/merchant/{id}/wxpayconfig/cert")
                .WithPathParam("id", req.Id)
                .WithBearerToken(ct)
                .WithMultipartFile("file", req.File, "file")
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PaymentMerchantConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Tests the WxPay configuration for a payment merchant</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Tests the WxPay configuration for the specified payment merchant.</para>
        /// <para>Required permission: ADMIN:PAYMENT:CONFIG [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>id: Payment merchant configuration identifier.</description></item>
        /// </list>
        /// </remarks>
        // CheckWxpayById — Tests the WxPay configuration for a payment merchant
        // GET /platform/admin/payment/config/merchant/{id}/wxpayconfig/test
        public async Task<PlatformModels.TestResult> CheckWxpayByIdAsync(
            AdminPaymentConfigCheckWxpayByIdRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/payment/config/merchant/{id}/wxpayconfig/test")
                .WithPathParam("id", req.Id)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.TestResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the Xsolla configuration for a payment merchant</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Update xsolla configuration. Reference: Xsolla Document. Other detail info: Returns: updated payment merchant config</para>
        /// <para>Required permission: ADMIN:PAYMENT:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>id: Payment merchant configuration identifier.</description></item>
        /// <item><description>validate: When true, validates the configuration before saving.</description></item>
        /// </list>
        /// </remarks>
        // UpdateXsolla — Updates the Xsolla configuration for a payment merchant
        // PUT /platform/admin/payment/config/merchant/{id}/xsollaconfig
        public async Task<PlatformModels.PaymentMerchantConfigInfo> UpdateXsollaAsync(
            AdminPaymentConfigUpdateXsollaRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/payment/config/merchant/{id}/xsollaconfig")
                .WithPathParam("id", req.Id)
                .WithBearerToken(ct)
                .WithQueryParamOptional("validate", req.Validate?.ToString().ToLower())
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PaymentMerchantConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Tests the Xsolla configuration for a payment merchant</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Test xsolla configuration in payment merchant config. Reference: Xsolla Document. Other detail info: Returns: test xsolla config</para>
        /// <para>Required permission: ADMIN:PAYMENT:CONFIG [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>id: Payment merchant configuration identifier.</description></item>
        /// </list>
        /// </remarks>
        // CheckXsollaById — Tests the Xsolla configuration for a payment merchant
        // GET /platform/admin/payment/config/merchant/{id}/xsollaconfig/test
        public async Task<PlatformModels.TestResult> CheckXsollaByIdAsync(
            AdminPaymentConfigCheckXsollaByIdRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/payment/config/merchant/{id}/xsollaconfig/test")
                .WithPathParam("id", req.Id)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.TestResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the Xsolla UI configuration for a payment merchant</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Update xsolla UI configuration.Reference: Xsolla Document. Other detail info: Returns: updated payment merchant config</para>
        /// <para>Required permission: ADMIN:PAYMENT:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>id: Payment merchant configuration identifier.</description></item>
        /// </list>
        /// </remarks>
        // UpdateXsollaUi — Updates the Xsolla UI configuration for a payment merchant
        // PUT /platform/admin/payment/config/merchant/{id}/xsollauiconfig
        public async Task<PlatformModels.PaymentMerchantConfigInfo> UpdateXsollaUiAsync(
            AdminPaymentConfigUpdateXsollaUiRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/payment/config/merchant/{id}/xsollauiconfig")
                .WithPathParam("id", req.Id)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PaymentMerchantConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Queries payment provider configurations</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Queries payment provider configurations. Returns paginated results using offset and limit.</para>
        /// <para>Required permission: ADMIN:PAYMENT:CONFIG [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>region: Region code to filter configurations by.</description></item>
        /// </list>
        /// </remarks>
        // ListProviders — Queries payment provider configurations
        // GET /platform/admin/payment/config/provider
        public async Task<PlatformModels.PaymentProviderConfigPagingSlicedResult> ListProvidersAsync(
            AdminPaymentConfigListProvidersRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/payment/config/provider")
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("namespace", req.Namespace)
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("region", req.Region)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PaymentProviderConfigPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a payment provider configuration</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Creates a payment provider configuration for a namespace and region. Provider priority order: exact namespace+region match, then namespace-only match, then region-only match, then wildcard match.</para>
        /// <para>Required permission: ADMIN:PAYMENT:CONFIG [CREATE]</para>
        /// </remarks>
        // CreateProvider — Creates a payment provider configuration
        // POST /platform/admin/payment/config/provider
        public async Task<PlatformModels.PaymentProviderConfigInfo> CreateProviderAsync(
            AdminPaymentConfigCreateProviderRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/payment/config/provider")
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PaymentProviderConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves available aggregate payment providers</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Retrieves available aggregate payment providers such as XSOLLA and ADYEN.</para>
        /// <para>Required permission: ADMIN:PAYMENT:CONFIG [READ]</para>
        /// </remarks>
        // ListAggregateProviders — Retrieves available aggregate payment providers
        // GET /platform/admin/payment/config/provider/aggregate
        public async Task<List<string>> ListAggregateProvidersAsync(
            AdminPaymentConfigListAggregateProvidersRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/payment/config/provider/aggregate")
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<string>>(Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves the matched payment provider configuration for a namespace and region</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Debug matched payment provider config. Other detail info: Returns: payment provider config</para>
        /// <para>Required permission: ADMIN:PAYMENT:CONFIG [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>region: Region code to match the payment provider configuration against.</description></item>
        /// </list>
        /// </remarks>
        // GetMatchedProvider — Retrieves the matched payment provider configuration for a namespace and region
        // GET /platform/admin/payment/config/provider/matched
        public async Task<PlatformModels.PaymentProviderConfigInfo> GetMatchedProviderAsync(
            AdminPaymentConfigGetMatchedProviderRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/payment/config/provider/matched")
                .WithBearerToken(ct)
                .WithQueryParamOptional("namespace", req.Namespace)
                .WithQueryParamOptional("region", req.Region)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PaymentProviderConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves available special payment providers</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Get special payment providers, such as ALIPAY, WXPAY. Other detail info: Returns: payment provider list</para>
        /// <para>Required permission: ADMIN:PAYMENT:CONFIG [READ]</para>
        /// </remarks>
        // ListSpecialProviders — Retrieves available special payment providers
        // GET /platform/admin/payment/config/provider/special
        public async Task<List<string>> ListSpecialProvidersAsync(
            AdminPaymentConfigListSpecialProvidersRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/payment/config/provider/special")
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<string>>(Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a payment provider configuration</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Updates a payment provider configuration.</para>
        /// <para>Required permission: ADMIN:PAYMENT:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>id: Payment provider configuration identifier.</description></item>
        /// </list>
        /// </remarks>
        // UpdateProvider — Updates a payment provider configuration
        // PUT /platform/admin/payment/config/provider/{id}
        public async Task<PlatformModels.PaymentProviderConfigInfo> UpdateProviderAsync(
            AdminPaymentConfigUpdateProviderRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/payment/config/provider/{id}")
                .WithPathParam("id", req.Id)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PaymentProviderConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a payment provider configuration</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Delete payment provider config. Other detail info: Returns: payment provider config</para>
        /// <para>Required permission: ADMIN:PAYMENT:CONFIG [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>id: Payment provider configuration identifier.</description></item>
        /// </list>
        /// </remarks>
        // DeleteProvider — Deletes a payment provider configuration
        // DELETE /platform/admin/payment/config/provider/{id}
        public async Task DeleteProviderAsync(
            AdminPaymentConfigDeleteProviderRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/platform/admin/payment/config/provider/{id}")
                .WithPathParam("id", req.Id)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves the global payment tax configuration</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Get payment global tax config. Other detail info: Returns: payment provider list</para>
        /// <para>Required permission: ADMIN:PAYMENT:CONFIG [READ]</para>
        /// </remarks>
        // GetTax — Retrieves the global payment tax configuration
        // GET /platform/admin/payment/config/tax
        public async Task<PlatformModels.PaymentTaxConfigInfo> GetTaxAsync(
            AdminPaymentConfigGetTaxRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/payment/config/tax")
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PaymentTaxConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the global payment tax configuration</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Updates the payment tax configuration for the namespace.</para>
        /// <para>Required permission: ADMIN:PAYMENT:CONFIG [UPDATE]</para>
        /// </remarks>
        // UpdateTax — Updates the global payment tax configuration
        // PUT /platform/admin/payment/config/tax
        public async Task<PlatformModels.PaymentTaxConfigInfo> UpdateTaxAsync(
            AdminPaymentConfigUpdateTaxRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/payment/config/tax")
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PaymentTaxConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}