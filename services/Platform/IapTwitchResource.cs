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




    // IapTwitchSyncMyDropsRequest — Syncs Twitch drop entitlements for the current user
    // PUT /platform/public/namespaces/{namespace}/users/me/iap/twitch/sync
    public class IapTwitchSyncMyDropsRequest
    {
        // Required
        public PlatformModels.TwitchSyncRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public IapTwitchSyncMyDropsRequest(PlatformModels.TwitchSyncRequest body)
        {
            Body = body;
        }
    }

    // IapTwitchSyncDropsRequest — Syncs Twitch Drops entitlements for a user
    // PUT /platform/public/namespaces/{namespace}/users/{userId}/iap/twitch/sync
    public class IapTwitchSyncDropsRequest
    {
        // Required
        public string UserId { get; }
        public PlatformModels.TwitchSyncRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public IapTwitchSyncDropsRequest(string userId, PlatformModels.TwitchSyncRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }


    // IapTwitchResource — public-scoped iap-twitch operations.
    public class IapTwitchResource
    {
        private readonly IAccelByteInstance _sdk;

        public IapTwitchResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Syncs Twitch drop entitlements for the current user</summary>
        /// <remarks>
        /// <para>Sync my game twitch drops entitlements.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:IAP[UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // SyncMyDrops — Syncs Twitch drop entitlements for the current user
        // PUT /platform/public/namespaces/{namespace}/users/me/iap/twitch/sync
        public async Task<List<PlatformModels.TwitchSyncResult>> SyncMyDropsAsync(
            IapTwitchSyncMyDropsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/me/iap/twitch/sync")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.TwitchSyncResult>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Syncs Twitch Drops entitlements for a user</summary>
        /// <remarks>
        /// <para>Syncs Twitch Drops entitlements and fulfills any unmapped items.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:IAP [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // SyncDrops — Syncs Twitch Drops entitlements for a user
        // PUT /platform/public/namespaces/{namespace}/users/{userId}/iap/twitch/sync
        public async Task SyncDropsAsync(
            IapTwitchSyncDropsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/iap/twitch/sync")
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

    // AdminIapTwitchGetConfigRequest — Retrieves the Twitch IAP configuration
    // GET /platform/admin/namespaces/{namespace}/iap/config/twitch
    public class AdminIapTwitchGetConfigRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminIapTwitchGetConfigRequest()
        {
        }
    }

    // AdminIapTwitchUpdateConfigRequest — Updates the Twitch IAP configuration
    // PUT /platform/admin/namespaces/{namespace}/iap/config/twitch
    public class AdminIapTwitchUpdateConfigRequest
    {
        // Required
        public PlatformModels.TwitchIAPConfigRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminIapTwitchUpdateConfigRequest(PlatformModels.TwitchIAPConfigRequest body)
        {
            Body = body;
        }
    }

    // AdminIapTwitchDeleteConfigRequest — Deletes the Twitch IAP configuration
    // DELETE /platform/admin/namespaces/{namespace}/iap/config/twitch
    public class AdminIapTwitchDeleteConfigRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminIapTwitchDeleteConfigRequest()
        {
        }
    }

    // AdminIapTwitchSyncDropsRequest — Sync twitch drops entitlements with App Token.
    // PUT /platform/admin/namespaces/{namespace}/users/{userId}/iap/twitch/sync
    public class AdminIapTwitchSyncDropsRequest
    {
        // Required
        public string UserId { get; }
        public PlatformModels.TwitchSyncRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminIapTwitchSyncDropsRequest(string userId, PlatformModels.TwitchSyncRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }


    // AdminIapTwitchResource — admin-scoped iap-twitch operations.
    public class AdminIapTwitchResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminIapTwitchResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves the Twitch IAP configuration</summary>
        /// <remarks>
        /// <para>Get twitch iap config. Other detail info: Returns: twitch iap config</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:IAP:CONFIG [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetConfig — Retrieves the Twitch IAP configuration
        // GET /platform/admin/namespaces/{namespace}/iap/config/twitch
        public async Task<PlatformModels.TwitchIAPConfigInfo> GetConfigAsync(
            AdminIapTwitchGetConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/config/twitch")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.TwitchIAPConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the Twitch IAP configuration</summary>
        /// <remarks>
        /// <para>Update twitch iap config. Other detail info: Returns: updated twitch iap config</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:IAP:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateConfig — Updates the Twitch IAP configuration
        // PUT /platform/admin/namespaces/{namespace}/iap/config/twitch
        public async Task<PlatformModels.TwitchIAPConfigInfo> UpdateConfigAsync(
            AdminIapTwitchUpdateConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/config/twitch")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.TwitchIAPConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes the Twitch IAP configuration</summary>
        /// <remarks>
        /// <para>Delete twitch iap config.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:IAP:CONFIG [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // DeleteConfig — Deletes the Twitch IAP configuration
        // DELETE /platform/admin/namespaces/{namespace}/iap/config/twitch
        public async Task DeleteConfigAsync(
            AdminIapTwitchDeleteConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/config/twitch")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Sync twitch drops entitlements with App Token.</summary>
        /// <remarks>
        /// <para>Sync twitch drops entitlements. &amp;lt;b&amp;gt;rate limit: 800 req/minutes. &amp;lt;/b&amp;gt;&amp;lt;p&amp;gt;&amp;lt;li&amp;gt;&amp;lt;i&amp;gt;Returns&amp;lt;/i&amp;gt;: &amp;lt;/li&amp;gt;&amp;lt;/ul&amp;gt;</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:IAP [UPDATE]</para>
        /// </remarks>
        // SyncDrops — Sync twitch drops entitlements with App Token.
        // PUT /platform/admin/namespaces/{namespace}/users/{userId}/iap/twitch/sync
        public async Task SyncDropsAsync(
            AdminIapTwitchSyncDropsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/iap/twitch/sync")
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
}