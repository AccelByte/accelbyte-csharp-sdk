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




    // IapGoogleGrantRequest — Verifies a Google IAP receipt and fulfills the item
    // PUT /platform/public/namespaces/{namespace}/users/{userId}/iap/google/receipt
    public class IapGoogleGrantRequest
    {
        // Required
        public string UserId { get; }
        public PlatformModels.GoogleIAPReceipt Body { get; }

        // Optional
        public string Namespace { get; set; }

        public IapGoogleGrantRequest(string userId, PlatformModels.GoogleIAPReceipt body)
        {
            UserId = userId;
            Body = body;
        }
    }


    // IapGoogleResource — public-scoped iap-google operations.
    public class IapGoogleResource
    {
        private readonly IAccelByteInstance _sdk;

        public IapGoogleResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Verifies a Google IAP receipt and fulfills the item</summary>
        /// <remarks>
        /// <para>Verifies a Google Play IAP receipt and fulfills the corresponding item.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:IAP [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Grant — Verifies a Google IAP receipt and fulfills the item
        // PUT /platform/public/namespaces/{namespace}/users/{userId}/iap/google/receipt
        public async Task<PlatformModels.GoogleReceiptResolveResult> GrantAsync(
            IapGoogleGrantRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/iap/google/receipt")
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

            return JsonConvert.DeserializeObject<PlatformModels.GoogleReceiptResolveResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminIapGoogleGetConfigRequest — Retrieves the Google IAP configuration
    // GET /platform/admin/namespaces/{namespace}/iap/config/google
    public class AdminIapGoogleGetConfigRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminIapGoogleGetConfigRequest()
        {
        }
    }

    // AdminIapGoogleUpdateConfigRequest — Updates the Google IAP configuration
    // PUT /platform/admin/namespaces/{namespace}/iap/config/google
    public class AdminIapGoogleUpdateConfigRequest
    {
        // Required
        public PlatformModels.GoogleIAPConfigRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminIapGoogleUpdateConfigRequest(PlatformModels.GoogleIAPConfigRequest body)
        {
            Body = body;
        }
    }

    // AdminIapGoogleDeleteConfigRequest — Deletes the Google IAP configuration
    // DELETE /platform/admin/namespaces/{namespace}/iap/config/google
    public class AdminIapGoogleDeleteConfigRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminIapGoogleDeleteConfigRequest()
        {
        }
    }

    // AdminIapGoogleUploadCertificateRequest — Uploads a Google Play p12 certificate file
    // PUT /platform/admin/namespaces/{namespace}/iap/config/google/cert
    public class AdminIapGoogleUploadCertificateRequest
    {
        // Optional
        public string Namespace { get; set; }
        public System.IO.Stream File { get; set; }

        public AdminIapGoogleUploadCertificateRequest()
        {
        }
    }


    // AdminIapGoogleResource — admin-scoped iap-google operations.
    public class AdminIapGoogleResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminIapGoogleResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves the Google IAP configuration</summary>
        /// <remarks>
        /// <para>Get google iap config. Other detail info: Returns: google iap config</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:IAP:CONFIG [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetConfig — Retrieves the Google IAP configuration
        // GET /platform/admin/namespaces/{namespace}/iap/config/google
        public async Task<PlatformModels.GoogleIAPConfigInfo> GetConfigAsync(
            AdminIapGoogleGetConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/config/google")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.GoogleIAPConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the Google IAP configuration</summary>
        /// <remarks>
        /// <para>Update google iap config. Other detail info: Returns: updated google iap config</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:IAP:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateConfig — Updates the Google IAP configuration
        // PUT /platform/admin/namespaces/{namespace}/iap/config/google
        public async Task<PlatformModels.GoogleIAPConfigInfo> UpdateConfigAsync(
            AdminIapGoogleUpdateConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/config/google")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.GoogleIAPConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes the Google IAP configuration</summary>
        /// <remarks>
        /// <para>Delete google iap config.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:IAP:CONFIG [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // DeleteConfig — Deletes the Google IAP configuration
        // DELETE /platform/admin/namespaces/{namespace}/iap/config/google
        public async Task DeleteConfigAsync(
            AdminIapGoogleDeleteConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/config/google")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Uploads a Google Play p12 certificate file</summary>
        /// <remarks>
        /// <para>Upload google play p12 file. Other detail info: Returns: updated google iap config</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:IAP:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>file: The p12 certificate file to upload.</description></item>
        /// </list>
        /// </remarks>
        // UploadCertificate — Uploads a Google Play p12 certificate file
        // PUT /platform/admin/namespaces/{namespace}/iap/config/google/cert
        public async Task<PlatformModels.GoogleIAPConfigInfo> UploadCertificateAsync(
            AdminIapGoogleUploadCertificateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/config/google/cert")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithMultipartFile("file", req.File, "file")
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.GoogleIAPConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}