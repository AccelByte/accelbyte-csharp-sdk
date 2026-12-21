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




    // IapSteamSyncInventoryRequest — Syncs Steam inventory items for a user
    // PUT /platform/public/namespaces/{namespace}/users/{userId}/iap/steam/sync
    public class IapSteamSyncInventoryRequest
    {
        // Required
        public string UserId { get; }
        public PlatformModels.SteamSyncRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public IapSteamSyncInventoryRequest(string userId, PlatformModels.SteamSyncRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // IapSteamSyncAbnormalTransactionsRequest — Syncs abnormal Steam transactions when sync mode is TRANSACTION
    // PUT /platform/public/namespaces/{namespace}/users/{userId}/iap/steam/syncAbnormalTransaction
    public class IapSteamSyncAbnormalTransactionsRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public IapSteamSyncAbnormalTransactionsRequest(string userId)
        {
            UserId = userId;
        }
    }

    // IapSteamSyncTransactionRequest — Syncs a Steam in-app purchase by transaction ID
    // PUT /platform/public/namespaces/{namespace}/users/{userId}/iap/steam/syncByTransaction
    public class IapSteamSyncTransactionRequest
    {
        // Required
        public string UserId { get; }
        public PlatformModels.SteamSyncByTransactionRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public IapSteamSyncTransactionRequest(string userId, PlatformModels.SteamSyncByTransactionRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }


    // IapSteamResource — public-scoped iap-steam operations.
    public class IapSteamResource
    {
        private readonly IAccelByteInstance _sdk;

        public IapSteamResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Syncs Steam inventory items for a user</summary>
        /// <remarks>
        /// <para>Syncs Steam inventory items and fulfills any unmapped entitlements.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:IAP [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // SyncInventory — Syncs Steam inventory items for a user
        // PUT /platform/public/namespaces/{namespace}/users/{userId}/iap/steam/sync
        public async Task SyncInventoryAsync(
            IapSteamSyncInventoryRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/iap/steam/sync")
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

        /// <summary>Syncs abnormal Steam transactions when sync mode is TRANSACTION</summary>
        /// <remarks>
        /// <para>Syncs Steam orders that have abnormal transaction states. This operation only functions when the Steam IAP configuration uses TRANSACTION sync mode.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:IAP [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // SyncAbnormalTransactions — Syncs abnormal Steam transactions when sync mode is TRANSACTION
        // PUT /platform/public/namespaces/{namespace}/users/{userId}/iap/steam/syncAbnormalTransaction
        public async Task<PlatformModels.IAPOrderShortInfo> SyncAbnormalTransactionsAsync(
            IapSteamSyncAbnormalTransactionsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/iap/steam/syncAbnormalTransaction")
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

            return JsonConvert.DeserializeObject<PlatformModels.IAPOrderShortInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Syncs a Steam in-app purchase by transaction ID</summary>
        /// <remarks>
        /// <para>Syncs a Steam in-app purchase by transaction ID and fulfills the corresponding item.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:IAP [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // SyncTransaction — Syncs a Steam in-app purchase by transaction ID
        // PUT /platform/public/namespaces/{namespace}/users/{userId}/iap/steam/syncByTransaction
        public async Task<PlatformModels.IAPOrderShortInfo> SyncTransactionAsync(
            IapSteamSyncTransactionRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/iap/steam/syncByTransaction")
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

            return JsonConvert.DeserializeObject<PlatformModels.IAPOrderShortInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminIapSteamGetConfigRequest — Retrieves the Steam IAP configuration
    // GET /platform/admin/namespaces/{namespace}/iap/config/steam
    public class AdminIapSteamGetConfigRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminIapSteamGetConfigRequest()
        {
        }
    }

    // AdminIapSteamUpdateConfigRequest — Updates the Steam IAP configuration
    // PUT /platform/admin/namespaces/{namespace}/iap/config/steam
    public class AdminIapSteamUpdateConfigRequest
    {
        // Required
        public PlatformModels.SteamIAPConfigRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminIapSteamUpdateConfigRequest(PlatformModels.SteamIAPConfigRequest body)
        {
            Body = body;
        }
    }

    // AdminIapSteamDeleteConfigRequest — Deletes the Steam IAP configuration
    // DELETE /platform/admin/namespaces/{namespace}/iap/config/steam
    public class AdminIapSteamDeleteConfigRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminIapSteamDeleteConfigRequest()
        {
        }
    }

    // AdminIapSteamListAbnormalTransactionsRequest — Queries Steam IAP transactions flagged as abnormal
    // GET /platform/admin/namespaces/{namespace}/iap/steam/abnormal_transactions
    public class AdminIapSteamListAbnormalTransactionsRequest
    {
        // Optional
        public string Namespace { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public string OrderId { get; set; }
        public string SteamId { get; set; }

        public AdminIapSteamListAbnormalTransactionsRequest()
        {
        }
    }

    // AdminIapSteamGetJobRequest — Retrieves Steam report job information
    // GET /platform/admin/namespaces/{namespace}/iap/steam/job
    public class AdminIapSteamGetJobRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminIapSteamGetJobRequest()
        {
        }
    }

    // AdminIapSteamResetJobRequest — Resets the Steam report job to a specified time
    // PUT /platform/admin/namespaces/{namespace}/iap/steam/job/reset
    public class AdminIapSteamResetJobRequest
    {
        // Required
        public PlatformModels.ResetJobRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminIapSteamResetJobRequest(PlatformModels.ResetJobRequest body)
        {
            Body = body;
        }
    }

    // AdminIapSteamGetHistoryRequest — Retrieves Steam IAP report processing histories
    // GET /platform/admin/namespaces/{namespace}/iap/steam/report/histories
    public class AdminIapSteamGetHistoryRequest
    {
        // Optional
        public string Namespace { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public string OrderId { get; set; }
        public string ProcessStatus { get; set; }
        public string SteamId { get; set; }

        public AdminIapSteamGetHistoryRequest()
        {
        }
    }

    // AdminIapSteamSyncAbnormalTransactionsRequest — Syncs abnormal Steam transactions by transaction ID
    // PUT /platform/admin/namespaces/{namespace}/users/{userId}/iap/steam/syncAbnormalTransaction
    public class AdminIapSteamSyncAbnormalTransactionsRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminIapSteamSyncAbnormalTransactionsRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminIapSteamSyncTransactionRequest — Manually syncs a Steam transaction by ID
    // PUT /platform/admin/namespaces/{namespace}/users/{userId}/iap/steam/syncByTransaction
    public class AdminIapSteamSyncTransactionRequest
    {
        // Required
        public string UserId { get; }
        public PlatformModels.SteamSyncByTransactionRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminIapSteamSyncTransactionRequest(string userId, PlatformModels.SteamSyncByTransactionRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }


    // AdminIapSteamResource — admin-scoped iap-steam operations.
    public class AdminIapSteamResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminIapSteamResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves the Steam IAP configuration</summary>
        /// <remarks>
        /// <para>Get steam iap config. Other detail info: Returns: steam iap config</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:IAP:CONFIG [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetConfig — Retrieves the Steam IAP configuration
        // GET /platform/admin/namespaces/{namespace}/iap/config/steam
        public async Task<PlatformModels.SteamIAPConfig> GetConfigAsync(
            AdminIapSteamGetConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/config/steam")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.SteamIAPConfig>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the Steam IAP configuration</summary>
        /// <remarks>
        /// <para>Update steam iap config. Other detail info: Returns: updated steam iap config</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:IAP:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateConfig — Updates the Steam IAP configuration
        // PUT /platform/admin/namespaces/{namespace}/iap/config/steam
        public async Task<PlatformModels.SteamIAPConfigInfo> UpdateConfigAsync(
            AdminIapSteamUpdateConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/config/steam")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.SteamIAPConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes the Steam IAP configuration</summary>
        /// <remarks>
        /// <para>Delete steam iap config.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:IAP:CONFIG [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // DeleteConfig — Deletes the Steam IAP configuration
        // DELETE /platform/admin/namespaces/{namespace}/iap/config/steam
        public async Task DeleteConfigAsync(
            AdminIapSteamDeleteConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/config/steam")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Queries Steam IAP transactions flagged as abnormal</summary>
        /// <remarks>
        /// <para>Lists Steam IAP transactions that Steam flagged as abnormal. Returns paginated results using offset and limit.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:INTEGRATION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>orderId: Steam order identifier to filter results by.</description></item>
        /// <item><description>steamId: Steam user identifier to filter results by.</description></item>
        /// </list>
        /// </remarks>
        // ListAbnormalTransactions — Queries Steam IAP transactions flagged as abnormal
        // GET /platform/admin/namespaces/{namespace}/iap/steam/abnormal_transactions
        public async Task<PlatformModels.SteamAbnormalTransactionPagingSlicedResult> ListAbnormalTransactionsAsync(
            AdminIapSteamListAbnormalTransactionsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/steam/abnormal_transactions")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("orderId", req.OrderId)
                .WithQueryParamOptional("steamId", req.SteamId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.SteamAbnormalTransactionPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves Steam report job information</summary>
        /// <remarks>
        /// <para>Query steam report info</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:IAP [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetJob — Retrieves Steam report job information
        // GET /platform/admin/namespaces/{namespace}/iap/steam/job
        public async Task<List<PlatformModels.SteamReportJobInfo>> GetJobAsync(
            AdminIapSteamGetJobRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/steam/job")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.SteamReportJobInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Resets the Steam report job to a specified time</summary>
        /// <remarks>
        /// <para>Resets the Steam IAP report processing job to start from a specified timestamp.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:IAP [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ResetJob — Resets the Steam report job to a specified time
        // PUT /platform/admin/namespaces/{namespace}/iap/steam/job/reset
        public async Task<PlatformModels.SteamReportJobInfo> ResetJobAsync(
            AdminIapSteamResetJobRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/steam/job/reset")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.SteamReportJobInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves Steam IAP report processing histories</summary>
        /// <remarks>
        /// <para>Lists Steam IAP report processing histories, sorted by creation time. Returns paginated results using offset and limit.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:INTEGRATION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>orderId: Steam order identifier to filter results by.</description></item>
        /// <item><description>processStatus: Processing status to filter results by.</description></item>
        /// <item><description>steamId: Steam user identifier to filter results by.</description></item>
        /// </list>
        /// </remarks>
        // GetHistory — Retrieves Steam IAP report processing histories
        // GET /platform/admin/namespaces/{namespace}/iap/steam/report/histories
        public async Task<PlatformModels.SteamReportInfoPagingSlicedResult> GetHistoryAsync(
            AdminIapSteamGetHistoryRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/steam/report/histories")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("orderId", req.OrderId)
                .WithQueryParamOptional("processStatus", req.ProcessStatus)
                .WithQueryParamOptional("steamId", req.SteamId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.SteamReportInfoPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Syncs abnormal Steam transactions by transaction ID</summary>
        /// <remarks>
        /// <para>Syncs abnormal Steam orders by transaction ID. Only works when Steam sync mode is TRANSACTION.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:IAP [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // SyncAbnormalTransactions — Syncs abnormal Steam transactions by transaction ID
        // PUT /platform/admin/namespaces/{namespace}/users/{userId}/iap/steam/syncAbnormalTransaction
        public async Task<PlatformModels.IAPOrderShortInfo> SyncAbnormalTransactionsAsync(
            AdminIapSteamSyncAbnormalTransactionsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/iap/steam/syncAbnormalTransaction")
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

            return JsonConvert.DeserializeObject<PlatformModels.IAPOrderShortInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Manually syncs a Steam transaction by ID</summary>
        /// <remarks>
        /// <para>Manually syncs a Steam order by transaction ID. Only works when Steam sync mode is TRANSACTION.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:IAP [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // SyncTransaction — Manually syncs a Steam transaction by ID
        // PUT /platform/admin/namespaces/{namespace}/users/{userId}/iap/steam/syncByTransaction
        public async Task<PlatformModels.IAPOrderShortInfo> SyncTransactionAsync(
            AdminIapSteamSyncTransactionRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/iap/steam/syncByTransaction")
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

            return JsonConvert.DeserializeObject<PlatformModels.IAPOrderShortInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}