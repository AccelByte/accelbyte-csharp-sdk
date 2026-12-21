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




    // IapXboxSyncInventoryRequest — Syncs Xbox inventory items for a user
    // PUT /platform/public/namespaces/{namespace}/users/{userId}/iap/xbl/sync
    public class IapXboxSyncInventoryRequest
    {
        // Required
        public string UserId { get; }
        public PlatformModels.XblReconcileRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public IapXboxSyncInventoryRequest(string userId, PlatformModels.XblReconcileRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }


    // IapXboxResource — public-scoped iap-xbox operations.
    public class IapXboxResource
    {
        private readonly IAccelByteInstance _sdk;

        public IapXboxResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Syncs Xbox inventory items for a user</summary>
        /// <remarks>
        /// <para>Syncs Xbox inventory items and fulfills any unmapped entitlements.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:IAP [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // SyncInventory — Syncs Xbox inventory items for a user
        // PUT /platform/public/namespaces/{namespace}/users/{userId}/iap/xbl/sync
        public async Task<List<PlatformModels.XblReconcileResult>> SyncInventoryAsync(
            IapXboxSyncInventoryRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/iap/xbl/sync")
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

            return JsonConvert.DeserializeObject<List<PlatformModels.XblReconcileResult>>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminIapXboxGetConfigRequest — Retrieves the Xbox Live IAP configuration
    // GET /platform/admin/namespaces/{namespace}/iap/config/xbl
    public class AdminIapXboxGetConfigRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminIapXboxGetConfigRequest()
        {
        }
    }

    // AdminIapXboxUpdateConfigRequest — Updates the Xbox Live IAP configuration
    // PUT /platform/admin/namespaces/{namespace}/iap/config/xbl
    public class AdminIapXboxUpdateConfigRequest
    {
        // Required
        public PlatformModels.XblIAPConfigRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminIapXboxUpdateConfigRequest(PlatformModels.XblIAPConfigRequest body)
        {
            Body = body;
        }
    }

    // AdminIapXboxDeleteConfigRequest — Deletes the Xbox Live IAP configuration
    // DELETE /platform/admin/namespaces/{namespace}/iap/config/xbl
    public class AdminIapXboxDeleteConfigRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminIapXboxDeleteConfigRequest()
        {
        }
    }

    // AdminIapXboxUploadCertificateRequest — Uploads an Xbox Live business partner certificate file
    // PUT /platform/admin/namespaces/{namespace}/iap/config/xbl/cert
    public class AdminIapXboxUploadCertificateRequest
    {
        // Optional
        public string Namespace { get; set; }
        public System.IO.Stream File { get; set; }
        public string Password { get; set; }

        public AdminIapXboxUploadCertificateRequest()
        {
        }
    }


    // AdminIapXboxResource — admin-scoped iap-xbox operations.
    public class AdminIapXboxResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminIapXboxResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves the Xbox Live IAP configuration</summary>
        /// <remarks>
        /// <para>Get xbox iap config. Other detail info: Returns: xbox iap config</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:IAP:CONFIG [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetConfig — Retrieves the Xbox Live IAP configuration
        // GET /platform/admin/namespaces/{namespace}/iap/config/xbl
        public async Task<PlatformModels.XblIAPConfigInfo> GetConfigAsync(
            AdminIapXboxGetConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/config/xbl")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.XblIAPConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the Xbox Live IAP configuration</summary>
        /// <remarks>
        /// <para>Update xbl iap config. Other detail info: Returns: updated xbl iap config</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:IAP:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateConfig — Updates the Xbox Live IAP configuration
        // PUT /platform/admin/namespaces/{namespace}/iap/config/xbl
        public async Task<PlatformModels.XblIAPConfigInfo> UpdateConfigAsync(
            AdminIapXboxUpdateConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/config/xbl")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.XblIAPConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes the Xbox Live IAP configuration</summary>
        /// <remarks>
        /// <para>Delete xbl iap config.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:IAP:CONFIG [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // DeleteConfig — Deletes the Xbox Live IAP configuration
        // DELETE /platform/admin/namespaces/{namespace}/iap/config/xbl
        public async Task DeleteConfigAsync(
            AdminIapXboxDeleteConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/config/xbl")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Uploads an Xbox Live business partner certificate file</summary>
        /// <remarks>
        /// <para>Upload xbl business partner cert file. Other detail info: Returns: updated xbl iap config</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:IAP:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>file: The business partner certificate file to upload.</description></item>
        /// <item><description>password: Password for the certificate file.</description></item>
        /// </list>
        /// </remarks>
        // UploadCertificate — Uploads an Xbox Live business partner certificate file
        // PUT /platform/admin/namespaces/{namespace}/iap/config/xbl/cert
        public async Task<PlatformModels.XblIAPConfigInfo> UploadCertificateAsync(
            AdminIapXboxUploadCertificateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/config/xbl/cert")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithMultipartFile("file", req.File, "file")
                .WithFormParamOptional("password", req.Password)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.XblIAPConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}