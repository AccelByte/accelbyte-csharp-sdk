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




    // IapPlaystationSyncStoreEntitlementsRequest — Syncs a user's PSN Store entitlements
    // PUT /platform/public/namespaces/{namespace}/users/{userId}/iap/psn/sync
    public class IapPlaystationSyncStoreEntitlementsRequest
    {
        // Required
        public string UserId { get; }
        public PlatformModels.PlayStationReconcileRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public IapPlaystationSyncStoreEntitlementsRequest(string userId, PlatformModels.PlayStationReconcileRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // IapPlaystationSyncStoreEntitlementsMultiRequest — Syncs PSN Store entitlements across multiple service labels
    // PUT /platform/public/namespaces/{namespace}/users/{userId}/iap/psn/sync/multiServiceLabels
    public class IapPlaystationSyncStoreEntitlementsMultiRequest
    {
        // Required
        public string UserId { get; }
        public PlatformModels.PlayStationMultiServiceLabelsReconcileRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public IapPlaystationSyncStoreEntitlementsMultiRequest(string userId, PlatformModels.PlayStationMultiServiceLabelsReconcileRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }


    // IapPlaystationResource — public-scoped iap-playstation operations.
    public class IapPlaystationResource
    {
        private readonly IAccelByteInstance _sdk;

        public IapPlaystationResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Syncs a user's PSN Store entitlements</summary>
        /// <remarks>
        /// <para>Syncs entitlements from the PlayStation Store and fulfills any unmapped items.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:IAP [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // SyncStoreEntitlements — Syncs a user's PSN Store entitlements
        // PUT /platform/public/namespaces/{namespace}/users/{userId}/iap/psn/sync
        public async Task<List<PlatformModels.PlayStationReconcileResult>> SyncStoreEntitlementsAsync(
            IapPlaystationSyncStoreEntitlementsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/iap/psn/sync")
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

            return JsonConvert.DeserializeObject<List<PlatformModels.PlayStationReconcileResult>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Syncs PSN Store entitlements across multiple service labels</summary>
        /// <remarks>
        /// <para>Syncs entitlements from the PlayStation Store across multiple service labels and fulfills any unmapped items.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:IAP [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // SyncStoreEntitlementsMulti — Syncs PSN Store entitlements across multiple service labels
        // PUT /platform/public/namespaces/{namespace}/users/{userId}/iap/psn/sync/multiServiceLabels
        public async Task<List<PlatformModels.PlayStationReconcileResult>> SyncStoreEntitlementsMultiAsync(
            IapPlaystationSyncStoreEntitlementsMultiRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/iap/psn/sync/multiServiceLabels")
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

            return JsonConvert.DeserializeObject<List<PlatformModels.PlayStationReconcileResult>>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminIapPlaystationGetConfigRequest — Retrieves the PlayStation IAP configuration
    // GET /platform/admin/namespaces/{namespace}/iap/config/playstation
    public class AdminIapPlaystationGetConfigRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminIapPlaystationGetConfigRequest()
        {
        }
    }

    // AdminIapPlaystationUpdateConfigRequest — Updates the PlayStation IAP configuration
    // PUT /platform/admin/namespaces/{namespace}/iap/config/playstation
    public class AdminIapPlaystationUpdateConfigRequest
    {
        // Required
        public PlatformModels.PlaystationIAPConfigRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminIapPlaystationUpdateConfigRequest(PlatformModels.PlaystationIAPConfigRequest body)
        {
            Body = body;
        }
    }

    // AdminIapPlaystationDeleteConfigRequest — Deletes the PlayStation IAP configuration
    // DELETE /platform/admin/namespaces/{namespace}/iap/config/playstation
    public class AdminIapPlaystationDeleteConfigRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminIapPlaystationDeleteConfigRequest()
        {
        }
    }

    // AdminIapPlaystationValidateExistingConfigRequest — Validates the existing PlayStation IAP configuration
    // GET /platform/admin/namespaces/{namespace}/iap/config/playstation/validate
    public class AdminIapPlaystationValidateExistingConfigRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminIapPlaystationValidateExistingConfigRequest()
        {
        }
    }

    // AdminIapPlaystationValidateConfigRequest — Validates a PlayStation IAP configuration
    // PUT /platform/admin/namespaces/{namespace}/iap/config/playstation/validate
    public class AdminIapPlaystationValidateConfigRequest
    {
        // Required
        public PlatformModels.PlaystationIAPConfigRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminIapPlaystationValidateConfigRequest(PlatformModels.PlaystationIAPConfigRequest body)
        {
            Body = body;
        }
    }


    // AdminIapPlaystationResource — admin-scoped iap-playstation operations.
    public class AdminIapPlaystationResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminIapPlaystationResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves the PlayStation IAP configuration</summary>
        /// <remarks>
        /// <para>Get playstation iap config. Other detail info: Returns: playstation iap config</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:IAP:CONFIG [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetConfig — Retrieves the PlayStation IAP configuration
        // GET /platform/admin/namespaces/{namespace}/iap/config/playstation
        public async Task<PlatformModels.PlayStationIAPConfigInfo> GetConfigAsync(
            AdminIapPlaystationGetConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/config/playstation")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PlayStationIAPConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the PlayStation IAP configuration</summary>
        /// <remarks>
        /// <para>Update playstation iap config. Other detail info: Returns: updated playstation iap config</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:IAP:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateConfig — Updates the PlayStation IAP configuration
        // PUT /platform/admin/namespaces/{namespace}/iap/config/playstation
        public async Task<PlatformModels.PlayStationIAPConfigInfo> UpdateConfigAsync(
            AdminIapPlaystationUpdateConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/config/playstation")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PlayStationIAPConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes the PlayStation IAP configuration</summary>
        /// <remarks>
        /// <para>Delete playstation iap config.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:IAP:CONFIG [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // DeleteConfig — Deletes the PlayStation IAP configuration
        // DELETE /platform/admin/namespaces/{namespace}/iap/config/playstation
        public async Task DeleteConfigAsync(
            AdminIapPlaystationDeleteConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/config/playstation")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Validates the existing PlayStation IAP configuration</summary>
        /// <remarks>
        /// <para>Validates the currently saved PlayStation IAP configuration and returns test results.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:IAP:CONFIG [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ValidateExistingConfig — Validates the existing PlayStation IAP configuration
        // GET /platform/admin/namespaces/{namespace}/iap/config/playstation/validate
        public async Task<PlatformModels.TestResult> ValidateExistingConfigAsync(
            AdminIapPlaystationValidateExistingConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/config/playstation/validate")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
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

        /// <summary>Validates a PlayStation IAP configuration</summary>
        /// <remarks>
        /// <para>Validates the provided PlayStation IAP configuration and returns test results.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:IAP:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ValidateConfig — Validates a PlayStation IAP configuration
        // PUT /platform/admin/namespaces/{namespace}/iap/config/playstation/validate
        public async Task<PlatformModels.TestResult> ValidateConfigAsync(
            AdminIapPlaystationValidateConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/config/playstation/validate")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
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

    }
}