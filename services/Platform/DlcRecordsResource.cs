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




    // DlcRecordsSyncEpicgamesRequest — Syncs Epic Games DLC entitlements for a user
    // PUT /platform/public/namespaces/{namespace}/users/{userId}/dlc/epicgames/sync
    public class DlcRecordsSyncEpicgamesRequest
    {
        // Required
        public string UserId { get; }
        public PlatformModels.EpicGamesDLCSyncRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public DlcRecordsSyncEpicgamesRequest(string userId, PlatformModels.EpicGamesDLCSyncRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // DlcRecordsSyncDlcRequest — Syncs Oculus DLC entitlements for a user
    // PUT /platform/public/namespaces/{namespace}/users/{userId}/dlc/oculus/sync
    public class DlcRecordsSyncDlcRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public DlcRecordsSyncDlcRequest(string userId)
        {
            UserId = userId;
        }
    }

    // DlcRecordsSyncPlaystationRequest — Syncs PSN Store DLC entitlements for a user
    // PUT /platform/public/namespaces/{namespace}/users/{userId}/dlc/psn/sync
    public class DlcRecordsSyncPlaystationRequest
    {
        // Required
        public string UserId { get; }
        public PlatformModels.PlayStationDLCSyncRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public DlcRecordsSyncPlaystationRequest(string userId, PlatformModels.PlayStationDLCSyncRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // DlcRecordsSyncPlaystationMultiLabelRequest — Syncs PSN Store DLC entitlements across multiple service labels
    // PUT /platform/public/namespaces/{namespace}/users/{userId}/dlc/psn/sync/multiServiceLabels
    public class DlcRecordsSyncPlaystationMultiLabelRequest
    {
        // Required
        public string UserId { get; }
        public PlatformModels.PlayStationDLCSyncMultiServiceLabelsRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public DlcRecordsSyncPlaystationMultiLabelRequest(string userId, PlatformModels.PlayStationDLCSyncMultiServiceLabelsRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // DlcRecordsSyncSteamRequest — Syncs Steam DLC entitlements for a user
    // PUT /platform/public/namespaces/{namespace}/users/{userId}/dlc/steam/sync
    public class DlcRecordsSyncSteamRequest
    {
        // Required
        public string UserId { get; }
        public PlatformModels.SteamDLCSyncRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public DlcRecordsSyncSteamRequest(string userId, PlatformModels.SteamDLCSyncRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // DlcRecordsSyncXboxRequest — Syncs Xbox DLC entitlements for a user
    // PUT /platform/public/namespaces/{namespace}/users/{userId}/dlc/xbl/sync
    public class DlcRecordsSyncXboxRequest
    {
        // Required
        public string UserId { get; }
        public PlatformModels.XblDLCSyncRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public DlcRecordsSyncXboxRequest(string userId, PlatformModels.XblDLCSyncRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // DlcRecordsListContentRequest — Retrieves DLC reward contents for the current user
    // GET /platform/public/users/me/dlc/content
    public class DlcRecordsListContentRequest
    {
        // Required
        public string Type { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? IncludeAllNamespaces { get; set; }

        public DlcRecordsListContentRequest(string type)
        {
            Type = type;
        }
    }


    // DlcRecordsResource — public-scoped dlc-records operations.
    public class DlcRecordsResource
    {
        private readonly IAccelByteInstance _sdk;

        public DlcRecordsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Syncs Epic Games DLC entitlements for a user</summary>
        /// <remarks>
        /// <para>Sync epic games dlc items</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:DLC[UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // SyncEpicgames — Syncs Epic Games DLC entitlements for a user
        // PUT /platform/public/namespaces/{namespace}/users/{userId}/dlc/epicgames/sync
        public async Task SyncEpicgamesAsync(
            DlcRecordsSyncEpicgamesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/dlc/epicgames/sync")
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

        /// <summary>Syncs Oculus DLC entitlements for a user</summary>
        /// <remarks>
        /// <para>Sync oculus dlc</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:DLC[UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // SyncDlc — Syncs Oculus DLC entitlements for a user
        // PUT /platform/public/namespaces/{namespace}/users/{userId}/dlc/oculus/sync
        public async Task SyncDlcAsync(
            DlcRecordsSyncDlcRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/dlc/oculus/sync")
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

            
        }

        /// <summary>Syncs PSN Store DLC entitlements for a user</summary>
        /// <remarks>
        /// <para>Synchronize with dlc entitlements in PSN Store.Other detail info: Returns: result of synchronization</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:DLC[UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // SyncPlaystation — Syncs PSN Store DLC entitlements for a user
        // PUT /platform/public/namespaces/{namespace}/users/{userId}/dlc/psn/sync
        public async Task SyncPlaystationAsync(
            DlcRecordsSyncPlaystationRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/dlc/psn/sync")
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

        /// <summary>Syncs PSN Store DLC entitlements across multiple service labels</summary>
        /// <remarks>
        /// <para>Syncs PSN Store DLC entitlements for a user across multiple service labels.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:DLC[UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // SyncPlaystationMultiLabel — Syncs PSN Store DLC entitlements across multiple service labels
        // PUT /platform/public/namespaces/{namespace}/users/{userId}/dlc/psn/sync/multiServiceLabels
        public async Task SyncPlaystationMultiLabelAsync(
            DlcRecordsSyncPlaystationMultiLabelRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/dlc/psn/sync/multiServiceLabels")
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

        /// <summary>Syncs Steam DLC entitlements for a user</summary>
        /// <remarks>
        /// <para>Sync steam dlc</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:DLC[UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // SyncSteam — Syncs Steam DLC entitlements for a user
        // PUT /platform/public/namespaces/{namespace}/users/{userId}/dlc/steam/sync
        public async Task SyncSteamAsync(
            DlcRecordsSyncSteamRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/dlc/steam/sync")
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

        /// <summary>Syncs Xbox DLC entitlements for a user</summary>
        /// <remarks>
        /// <para>Sync Xbox inventory's dlc items</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:DLC[UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // SyncXbox — Syncs Xbox DLC entitlements for a user
        // PUT /platform/public/namespaces/{namespace}/users/{userId}/dlc/xbl/sync
        public async Task SyncXboxAsync(
            DlcRecordsSyncXboxRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/dlc/xbl/sync")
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

        /// <summary>Retrieves DLC reward contents for the current user</summary>
        /// <remarks>
        /// <para>Get user dlc reward contents. If includeAllNamespaces is false, will only return the dlc synced from the current namespace Other detail info: Returns: user dlc</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>includeAllNamespaces: Whether to include DLC synced from all namespaces.</description></item>
        /// <item><description>type: DLC type to filter by.</description></item>
        /// </list>
        /// </remarks>
        // ListContent — Retrieves DLC reward contents for the current user
        // GET /platform/public/users/me/dlc/content
        public async Task<PlatformModels.SimpleUserDLCRewardContentsResponse> ListContentAsync(
            DlcRecordsListContentRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/users/me/dlc/content")
                .WithBearerToken(ct)
                .WithQueryParam("type", req.Type)
                .WithQueryParamOptional("includeAllNamespaces", req.IncludeAllNamespaces?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.SimpleUserDLCRewardContentsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminDlcRecordsListByPlatformRequest — Retrieves user DLC by platform
    // GET /platform/admin/namespaces/{namespace}/users/{userId}/dlc
    public class AdminDlcRecordsListByPlatformRequest
    {
        // Required
        public string UserId { get; }
        public string Type { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminDlcRecordsListByPlatformRequest(string userId, string type)
        {
            UserId = userId;
            Type = type;
        }
    }

    // AdminDlcRecordsListRequest — Retrieves user DLC records
    // GET /platform/admin/namespaces/{namespace}/users/{userId}/dlc/records
    public class AdminDlcRecordsListRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? IncludeAllNamespaces { get; set; }
        public string Status { get; set; }
        public string Type { get; set; }

        public AdminDlcRecordsListRequest(string userId)
        {
            UserId = userId;
        }
    }


    // AdminDlcRecordsResource — admin-scoped dlc-records operations.
    public class AdminDlcRecordsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminDlcRecordsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves user DLC by platform</summary>
        /// <remarks>
        /// <para>Get user dlc by platform. Other detail info: Returns: user dlc</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:IAP [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>type: Platform type to filter DLC by.</description></item>
        /// </list>
        /// </remarks>
        // ListByPlatform — Retrieves user DLC by platform
        // GET /platform/admin/namespaces/{namespace}/users/{userId}/dlc
        public async Task<PlatformModels.UserDLC> ListByPlatformAsync(
            AdminDlcRecordsListByPlatformRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/dlc")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParam("type", req.Type)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.UserDLC>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves user DLC records</summary>
        /// <remarks>
        /// <para>Retrieves DLC records for a user. When includeAllNamespaces is true, returns DLC records across all namespaces, which is useful when checking DLC ownership before unlinking a third-party account.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:IAP [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>includeAllNamespaces: When true, returns DLC records from all namespaces.</description></item>
        /// <item><description>status: DLC status filter.</description></item>
        /// <item><description>type: Platform type filter.</description></item>
        /// </list>
        /// </remarks>
        // List — Retrieves user DLC records
        // GET /platform/admin/namespaces/{namespace}/users/{userId}/dlc/records
        public async Task<List<PlatformModels.UserDLCRecord>> ListAsync(
            AdminDlcRecordsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/dlc/records")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("includeAllNamespaces", req.IncludeAllNamespaces?.ToString().ToLower())
                .WithQueryParamOptional("status", req.Status)
                .WithQueryParamOptional("type", req.Type)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.UserDLCRecord>>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}