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




    // IapEpicgamesSyncInventoryRequest — Syncs Epic Games inventory items for a user
    // PUT /platform/public/namespaces/{namespace}/users/{userId}/iap/epicgames/sync
    public class IapEpicgamesSyncInventoryRequest
    {
        // Required
        public string UserId { get; }
        public PlatformModels.EpicGamesReconcileRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public IapEpicgamesSyncInventoryRequest(string userId, PlatformModels.EpicGamesReconcileRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }


    // IapEpicgamesResource — public-scoped iap-epicgames operations.
    public class IapEpicgamesResource
    {
        private readonly IAccelByteInstance _sdk;

        public IapEpicgamesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Syncs Epic Games inventory items for a user</summary>
        /// <remarks>
        /// <para>Syncs Epic Games inventory items and fulfills any unmapped entitlements.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:IAP [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // SyncInventory — Syncs Epic Games inventory items for a user
        // PUT /platform/public/namespaces/{namespace}/users/{userId}/iap/epicgames/sync
        public async Task<List<PlatformModels.EpicGamesReconcileResult>> SyncInventoryAsync(
            IapEpicgamesSyncInventoryRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/iap/epicgames/sync")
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

            return JsonConvert.DeserializeObject<List<PlatformModels.EpicGamesReconcileResult>>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminIapEpicgamesGetConfigRequest — Retrieves the Epic Games IAP configuration
    // GET /platform/admin/namespaces/{namespace}/iap/config/epicgames
    public class AdminIapEpicgamesGetConfigRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminIapEpicgamesGetConfigRequest()
        {
        }
    }

    // AdminIapEpicgamesUpdateConfigRequest — Updates the Epic Games IAP configuration
    // PUT /platform/admin/namespaces/{namespace}/iap/config/epicgames
    public class AdminIapEpicgamesUpdateConfigRequest
    {
        // Required
        public PlatformModels.EpicGamesIAPConfigRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminIapEpicgamesUpdateConfigRequest(PlatformModels.EpicGamesIAPConfigRequest body)
        {
            Body = body;
        }
    }

    // AdminIapEpicgamesDeleteConfigRequest — Deletes the Epic Games IAP configuration
    // DELETE /platform/admin/namespaces/{namespace}/iap/config/epicgames
    public class AdminIapEpicgamesDeleteConfigRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminIapEpicgamesDeleteConfigRequest()
        {
        }
    }


    // AdminIapEpicgamesResource — admin-scoped iap-epicgames operations.
    public class AdminIapEpicgamesResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminIapEpicgamesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves the Epic Games IAP configuration</summary>
        /// <remarks>
        /// <para>Get epic games iap config. Other detail info: Returns: epic games iap config</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:IAP:CONFIG[READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetConfig — Retrieves the Epic Games IAP configuration
        // GET /platform/admin/namespaces/{namespace}/iap/config/epicgames
        public async Task<PlatformModels.EpicGamesIAPConfigInfo> GetConfigAsync(
            AdminIapEpicgamesGetConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/config/epicgames")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.EpicGamesIAPConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the Epic Games IAP configuration</summary>
        /// <remarks>
        /// <para>Update epic games iap config. Other detail info: Returns: updated epic games iap config</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:IAP:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateConfig — Updates the Epic Games IAP configuration
        // PUT /platform/admin/namespaces/{namespace}/iap/config/epicgames
        public async Task<PlatformModels.EpicGamesIAPConfigInfo> UpdateConfigAsync(
            AdminIapEpicgamesUpdateConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/config/epicgames")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.EpicGamesIAPConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes the Epic Games IAP configuration</summary>
        /// <remarks>
        /// <para>Delete epic games iap config.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:IAP:CONFIG [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // DeleteConfig — Deletes the Epic Games IAP configuration
        // DELETE /platform/admin/namespaces/{namespace}/iap/config/epicgames
        public async Task DeleteConfigAsync(
            AdminIapEpicgamesDeleteConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/config/epicgames")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

    }
}