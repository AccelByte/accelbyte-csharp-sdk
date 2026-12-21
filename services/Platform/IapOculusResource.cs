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




    // IapOculusSyncSubscriptionsRequest — Syncs a Meta Quest subscription transaction for a user
    // PUT /platform/public/namespaces/{namespace}/users/{userId}/iap/oculus/subscription/sync
    public class IapOculusSyncSubscriptionsRequest
    {
        // Required
        public string UserId { get; }
        public PlatformModels.OculusSubscriptionSyncRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public IapOculusSyncSubscriptionsRequest(string userId, PlatformModels.OculusSubscriptionSyncRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // IapOculusSyncConsumableRequest — Syncs Oculus entitlements for a user
    // PUT /platform/public/namespaces/{namespace}/users/{userId}/iap/oculus/sync
    public class IapOculusSyncConsumableRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public IapOculusSyncConsumableRequest(string userId)
        {
            UserId = userId;
        }
    }


    // IapOculusResource — public-scoped iap-oculus operations.
    public class IapOculusResource
    {
        private readonly IAccelByteInstance _sdk;

        public IapOculusResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Syncs a Meta Quest subscription transaction for a user</summary>
        /// <remarks>
        /// <para>Returns existing subscription transaction information for a Meta Quest subscription.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:IAP [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // SyncSubscriptions — Syncs a Meta Quest subscription transaction for a user
        // PUT /platform/public/namespaces/{namespace}/users/{userId}/iap/oculus/subscription/sync
        public async Task<List<PlatformModels.ThirdPartySubscriptionTransactionInfo>> SyncSubscriptionsAsync(
            IapOculusSyncSubscriptionsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/iap/oculus/subscription/sync")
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

            return JsonConvert.DeserializeObject<List<PlatformModels.ThirdPartySubscriptionTransactionInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Syncs Oculus entitlements for a user</summary>
        /// <remarks>
        /// <para>Syncs Oculus entitlements and fulfills any unmapped items.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:IAP [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // SyncConsumable — Syncs Oculus entitlements for a user
        // PUT /platform/public/namespaces/{namespace}/users/{userId}/iap/oculus/sync
        public async Task<List<PlatformModels.OculusReconcileResult>> SyncConsumableAsync(
            IapOculusSyncConsumableRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/iap/oculus/sync")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.OculusReconcileResult>>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminIapOculusGetConfigRequest — Retrieves the Oculus IAP configuration
    // GET /platform/admin/namespaces/{namespace}/iap/config/oculus
    public class AdminIapOculusGetConfigRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminIapOculusGetConfigRequest()
        {
        }
    }

    // AdminIapOculusUpdateConfigRequest — Updates the Oculus IAP configuration
    // PUT /platform/admin/namespaces/{namespace}/iap/config/oculus
    public class AdminIapOculusUpdateConfigRequest
    {
        // Required
        public PlatformModels.OculusIAPConfigRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminIapOculusUpdateConfigRequest(PlatformModels.OculusIAPConfigRequest body)
        {
            Body = body;
        }
    }

    // AdminIapOculusDeleteConfigRequest — Deletes the Oculus IAP configuration
    // DELETE /platform/admin/namespaces/{namespace}/iap/config/oculus
    public class AdminIapOculusDeleteConfigRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminIapOculusDeleteConfigRequest()
        {
        }
    }

    // AdminIapOculusSyncSubscriptionsRequest — Syncs Meta Quest subscription for a user
    // PUT /platform/admin/namespaces/{namespace}/users/{userId}/iap/oculus/subscription/sync
    public class AdminIapOculusSyncSubscriptionsRequest
    {
        // Required
        public string UserId { get; }
        public PlatformModels.OculusSubscriptionSyncRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminIapOculusSyncSubscriptionsRequest(string userId, PlatformModels.OculusSubscriptionSyncRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }


    // AdminIapOculusResource — admin-scoped iap-oculus operations.
    public class AdminIapOculusResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminIapOculusResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves the Oculus IAP configuration</summary>
        /// <remarks>
        /// <para>Get oculus iap config. Other detail info: Returns: steam iap config</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:IAP:CONFIG [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetConfig — Retrieves the Oculus IAP configuration
        // GET /platform/admin/namespaces/{namespace}/iap/config/oculus
        public async Task<PlatformModels.OculusIAPConfigInfo> GetConfigAsync(
            AdminIapOculusGetConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/config/oculus")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.OculusIAPConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the Oculus IAP configuration</summary>
        /// <remarks>
        /// <para>Update oculus iap config. Other detail info: Returns: updated steam iap config</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:IAP:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateConfig — Updates the Oculus IAP configuration
        // PUT /platform/admin/namespaces/{namespace}/iap/config/oculus
        public async Task<PlatformModels.OculusIAPConfigInfo> UpdateConfigAsync(
            AdminIapOculusUpdateConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/config/oculus")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.OculusIAPConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes the Oculus IAP configuration</summary>
        /// <remarks>
        /// <para>Delete oculus iap config.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:IAP:CONFIG [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // DeleteConfig — Deletes the Oculus IAP configuration
        // DELETE /platform/admin/namespaces/{namespace}/iap/config/oculus
        public async Task DeleteConfigAsync(
            AdminIapOculusDeleteConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/config/oculus")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Syncs Meta Quest subscription for a user</summary>
        /// <remarks>
        /// <para>Returns existing subscription transaction information from Meta Quest.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:IAP [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // SyncSubscriptions — Syncs Meta Quest subscription for a user
        // PUT /platform/admin/namespaces/{namespace}/users/{userId}/iap/oculus/subscription/sync
        public async Task<List<PlatformModels.ThirdPartySubscriptionTransactionInfo>> SyncSubscriptionsAsync(
            AdminIapOculusSyncSubscriptionsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/iap/oculus/subscription/sync")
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

            return JsonConvert.DeserializeObject<List<PlatformModels.ThirdPartySubscriptionTransactionInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}