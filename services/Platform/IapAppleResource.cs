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




    // IapAppleGetConfigVersionRequest — Retrieves the Apple IAP configuration version
    // GET /platform/public/namespaces/{namespace}/iap/apple/config/version
    public class IapAppleGetConfigVersionRequest
    {
        // Optional
        public string Namespace { get; set; }

        public IapAppleGetConfigVersionRequest()
        {
        }
    }

    // IapAppleGrantV1Request — Verifies an Apple IAP receipt and fulfills the item
    // PUT /platform/public/namespaces/{namespace}/users/{userId}/iap/apple/receipt
    public class IapAppleGrantV1Request
    {
        // Required
        public string UserId { get; }
        public PlatformModels.AppleIAPReceipt Body { get; }

        // Optional
        public string Namespace { get; set; }

        public IapAppleGrantV1Request(string userId, PlatformModels.AppleIAPReceipt body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // IapAppleGrantRequest — Verifies an Apple IAP transaction and fulfills the item
    // PUT /platform/v2/public/namespaces/{namespace}/users/{userId}/iap/apple/receipt
    public class IapAppleGrantRequest
    {
        // Required
        public string UserId { get; }
        public PlatformModels.AppleIAPRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public IapAppleGrantRequest(string userId, PlatformModels.AppleIAPRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }


    // IapAppleResource — public-scoped iap-apple operations.
    public class IapAppleResource
    {
        private readonly IAccelByteInstance _sdk;

        public IapAppleResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves the Apple IAP configuration version</summary>
        /// <remarks>
        /// <para>Get apple config version.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetConfigVersion — Retrieves the Apple IAP configuration version
        // GET /platform/public/namespaces/{namespace}/iap/apple/config/version
        public async Task<PlatformModels.AppleIAPConfigVersionInfo> GetConfigVersionAsync(
            IapAppleGetConfigVersionRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/iap/apple/config/version")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.AppleIAPConfigVersionInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Verifies an Apple IAP receipt and fulfills the item</summary>
        /// <remarks>
        /// <para>Verifies an Apple IAP receipt and fulfills the corresponding item. Subscription purchases are not supported.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:IAP [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use GrantAsync() instead. This is API v1, an older version kept for compatibility.")]
        // GrantV1 — Verifies an Apple IAP receipt and fulfills the item
        // PUT /platform/public/namespaces/{namespace}/users/{userId}/iap/apple/receipt
        public async Task GrantV1Async(
            IapAppleGrantV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/iap/apple/receipt")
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

        /// <summary>Verifies an Apple IAP transaction and fulfills the item</summary>
        /// <remarks>
        /// <para>Verifies an Apple IAP transaction and fulfills the corresponding item, including subscription purchases.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:IAP [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Grant — Verifies an Apple IAP transaction and fulfills the item
        // PUT /platform/v2/public/namespaces/{namespace}/users/{userId}/iap/apple/receipt
        public async Task GrantAsync(
            IapAppleGrantRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/v2/public/namespaces/{namespace}/users/{userId}/iap/apple/receipt")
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

    }

    // AdminIapAppleGetConfigRequest — Retrieves the Apple IAP configuration
    // GET /platform/admin/namespaces/{namespace}/iap/config/apple
    public class AdminIapAppleGetConfigRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminIapAppleGetConfigRequest()
        {
        }
    }

    // AdminIapAppleUpdateConfigRequest — Updates the Apple IAP configuration
    // PUT /platform/admin/namespaces/{namespace}/iap/config/apple
    public class AdminIapAppleUpdateConfigRequest
    {
        // Required
        public PlatformModels.AppleIAPConfigRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminIapAppleUpdateConfigRequest(PlatformModels.AppleIAPConfigRequest body)
        {
            Body = body;
        }
    }

    // AdminIapAppleDeleteConfigRequest — Deletes the Apple IAP configuration
    // DELETE /platform/admin/namespaces/{namespace}/iap/config/apple
    public class AdminIapAppleDeleteConfigRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminIapAppleDeleteConfigRequest()
        {
        }
    }

    // AdminIapAppleUploadCertificateRequest — Uploads an Apple Store p8 certificate file
    // PUT /platform/admin/namespaces/{namespace}/iap/config/apple/cert
    public class AdminIapAppleUploadCertificateRequest
    {
        // Optional
        public string Namespace { get; set; }
        public System.IO.Stream File { get; set; }

        public AdminIapAppleUploadCertificateRequest()
        {
        }
    }


    // AdminIapAppleResource — admin-scoped iap-apple operations.
    public class AdminIapAppleResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminIapAppleResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves the Apple IAP configuration</summary>
        /// <remarks>
        /// <para>Get apple iap config. Other detail info: Returns: apple iap config</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:IAP:CONFIG [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetConfig — Retrieves the Apple IAP configuration
        // GET /platform/admin/namespaces/{namespace}/iap/config/apple
        public async Task<PlatformModels.AppleIAPConfigInfo> GetConfigAsync(
            AdminIapAppleGetConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/config/apple")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.AppleIAPConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the Apple IAP configuration</summary>
        /// <remarks>
        /// <para>Update apple iap config. Other detail info: Returns: updated apple iap config</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:IAP:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateConfig — Updates the Apple IAP configuration
        // PUT /platform/admin/namespaces/{namespace}/iap/config/apple
        public async Task<PlatformModels.AppleIAPConfigInfo> UpdateConfigAsync(
            AdminIapAppleUpdateConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/config/apple")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.AppleIAPConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes the Apple IAP configuration</summary>
        /// <remarks>
        /// <para>Delete apple iap config.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:IAP:CONFIG [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // DeleteConfig — Deletes the Apple IAP configuration
        // DELETE /platform/admin/namespaces/{namespace}/iap/config/apple
        public async Task DeleteConfigAsync(
            AdminIapAppleDeleteConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/config/apple")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Uploads an Apple Store p8 certificate file</summary>
        /// <remarks>
        /// <para>Upload Apple Store p8 file. Other detail info: Returns: updated apple iap config</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:IAP:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>file: The p8 certificate file to upload.</description></item>
        /// </list>
        /// </remarks>
        // UploadCertificate — Uploads an Apple Store p8 certificate file
        // PUT /platform/admin/namespaces/{namespace}/iap/config/apple/cert
        public async Task<PlatformModels.AppleIAPConfigInfo> UploadCertificateAsync(
            AdminIapAppleUploadCertificateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/config/apple/cert")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithMultipartFile("file", req.File, "file")
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.AppleIAPConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}