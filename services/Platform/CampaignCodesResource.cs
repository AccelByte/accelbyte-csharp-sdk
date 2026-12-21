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





    // AdminCampaignCodesListRequest — Queries campaign codes
    // GET /platform/admin/namespaces/{namespace}/codes/campaigns/{campaignId}
    public class AdminCampaignCodesListRequest
    {
        // Required
        public string CampaignId { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? ActiveOnly { get; set; }
        public string BatchName { get; set; }
        public List<int> BatchNo { get; set; }
        public string Code { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public bool? WithBatchName { get; set; }

        public AdminCampaignCodesListRequest(string campaignId)
        {
            CampaignId = campaignId;
        }
    }

    // AdminCampaignCodesCreateRequest — Creates campaign codes
    // POST /platform/admin/namespaces/{namespace}/codes/campaigns/{campaignId}
    public class AdminCampaignCodesCreateRequest
    {
        // Required
        public string CampaignId { get; }
        public PlatformModels.CodeCreate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminCampaignCodesCreateRequest(string campaignId, PlatformModels.CodeCreate body)
        {
            CampaignId = campaignId;
            Body = body;
        }
    }

    // AdminCampaignCodesExportRequest — Downloads campaign codes as a CSV file
    // GET /platform/admin/namespaces/{namespace}/codes/campaigns/{campaignId}/codes.csv
    public class AdminCampaignCodesExportRequest
    {
        // Required
        public string CampaignId { get; }

        // Optional
        public string Namespace { get; set; }
        public string BatchName { get; set; }
        public List<int> BatchNo { get; set; }
        public bool? WithBatchName { get; set; }

        public AdminCampaignCodesExportRequest(string campaignId)
        {
            CampaignId = campaignId;
        }
    }

    // AdminCampaignCodesBulkDisableRequest — Disables campaign codes in bulk
    // PUT /platform/admin/namespaces/{namespace}/codes/campaigns/{campaignId}/disable/bulk
    public class AdminCampaignCodesBulkDisableRequest
    {
        // Required
        public string CampaignId { get; }

        // Optional
        public string Namespace { get; set; }
        public string BatchName { get; set; }
        public List<int> BatchNo { get; set; }

        public AdminCampaignCodesBulkDisableRequest(string campaignId)
        {
            CampaignId = campaignId;
        }
    }

    // AdminCampaignCodesBulkEnableRequest — Enables campaign codes in bulk
    // PUT /platform/admin/namespaces/{namespace}/codes/campaigns/{campaignId}/enable/bulk
    public class AdminCampaignCodesBulkEnableRequest
    {
        // Required
        public string CampaignId { get; }

        // Optional
        public string Namespace { get; set; }
        public string BatchName { get; set; }
        public List<int> BatchNo { get; set; }

        public AdminCampaignCodesBulkEnableRequest(string campaignId)
        {
            CampaignId = campaignId;
        }
    }

    // AdminCampaignCodesListRedemptionsRequest — Queries campaign code redemption history
    // GET /platform/admin/namespaces/{namespace}/codes/campaigns/{campaignId}/history
    public class AdminCampaignCodesListRedemptionsRequest
    {
        // Required
        public string CampaignId { get; }

        // Optional
        public string Namespace { get; set; }
        public string Code { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public string UserId { get; set; }

        public AdminCampaignCodesListRedemptionsRequest(string campaignId)
        {
            CampaignId = campaignId;
        }
    }

    // AdminCampaignCodesGetRequest — Retrieves campaign code information
    // GET /platform/admin/namespaces/{namespace}/codes/{code}
    public class AdminCampaignCodesGetRequest
    {
        // Required
        public string Code { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? Redeemable { get; set; }
        public bool? WithBatchName { get; set; }

        public AdminCampaignCodesGetRequest(string code)
        {
            Code = code;
        }
    }

    // AdminCampaignCodesDisableRequest — Disables a campaign code
    // PUT /platform/admin/namespaces/{namespace}/codes/{code}/disable
    public class AdminCampaignCodesDisableRequest
    {
        // Required
        public string Code { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminCampaignCodesDisableRequest(string code)
        {
            Code = code;
        }
    }

    // AdminCampaignCodesEnableRequest — Enables a campaign code
    // PUT /platform/admin/namespaces/{namespace}/codes/{code}/enable
    public class AdminCampaignCodesEnableRequest
    {
        // Required
        public string Code { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminCampaignCodesEnableRequest(string code)
        {
            Code = code;
        }
    }

    // AdminCampaignCodesRedeemRequest — Redeems a campaign code for a user
    // POST /platform/admin/namespaces/{namespace}/users/{userId}/redemption
    public class AdminCampaignCodesRedeemRequest
    {
        // Required
        public string UserId { get; }
        public PlatformModels.RedeemRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminCampaignCodesRedeemRequest(string userId, PlatformModels.RedeemRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }


    // AdminCampaignCodesResource — admin-scoped campaign-codes operations.
    public class AdminCampaignCodesResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminCampaignCodesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Queries campaign codes</summary>
        /// <remarks>
        /// <para>Queries campaign codes with optional filters. Supports offset/limit pagination.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CAMPAIGN [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>campaignId: Campaign ID.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>activeOnly: When true, returns only active (non-redeemed, non-disabled) codes.</description></item>
        /// <item><description>batchName: Filter by batch name.</description></item>
        /// <item><description>batchNo: Batch numbers to filter by.</description></item>
        /// <item><description>code: Filter by code value.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>withBatchName: When true, includes the batch name in each code result.</description></item>
        /// </list>
        /// </remarks>
        // List — Queries campaign codes
        // GET /platform/admin/namespaces/{namespace}/codes/campaigns/{campaignId}
        public async Task<PlatformModels.CodeInfoPagingSlicedResult> ListAsync(
            AdminCampaignCodesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/codes/campaigns/{campaignId}")
                .WithPathParam("campaignId", req.CampaignId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("activeOnly", req.ActiveOnly?.ToString().ToLower())
                .WithQueryParamOptional("batchName", req.BatchName)
                .WithQueryParamOptional("batchNo", req.BatchNo?.ToString())
                .WithQueryParamOptional("code", req.Code)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("withBatchName", req.WithBatchName?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.CodeInfoPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates campaign codes</summary>
        /// <remarks>
        /// <para>Creates campaign codes in a new batch. The batch number increments automatically based on the last creation.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CAMPAIGN [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>campaignId: Campaign ID.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates campaign codes
        // POST /platform/admin/namespaces/{namespace}/codes/campaigns/{campaignId}
        public async Task<PlatformModels.CodeCreateResult> CreateAsync(
            AdminCampaignCodesCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/codes/campaigns/{campaignId}")
                .WithPathParam("campaignId", req.CampaignId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.CodeCreateResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Downloads campaign codes as a CSV file</summary>
        /// <remarks>
        /// <para>Downloads all or a filtered batch of campaign codes as a CSV file.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CAMPAIGN [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>campaignId: Campaign ID.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>batchName: Filter by batch name.</description></item>
        /// <item><description>batchNo: Filter by batch number.</description></item>
        /// <item><description>withBatchName: When true, includes batch names in the CSV output.</description></item>
        /// </list>
        /// </remarks>
        // Export — Downloads campaign codes as a CSV file
        // GET /platform/admin/namespaces/{namespace}/codes/campaigns/{campaignId}/codes.csv
        public async Task<System.IO.Stream> ExportAsync(
            AdminCampaignCodesExportRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/codes/campaigns/{campaignId}/codes.csv")
                .WithPathParam("campaignId", req.CampaignId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("batchName", req.BatchName)
                .WithQueryParamOptional("batchNo", req.BatchNo?.ToString())
                .WithQueryParamOptional("withBatchName", req.WithBatchName?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return new System.IO.MemoryStream(resp.Body);
        }

        /// <summary>Disables campaign codes in bulk</summary>
        /// <remarks>
        /// <para>Disables all campaign codes matching the filter except those already redeemed.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CAMPAIGN [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>campaignId: Campaign ID.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>batchName: Filter by batch name. Matches all batches when not specified.</description></item>
        /// <item><description>batchNo: If not present will match all except 0</description></item>
        /// </list>
        /// </remarks>
        // BulkDisable — Disables campaign codes in bulk
        // PUT /platform/admin/namespaces/{namespace}/codes/campaigns/{campaignId}/disable/bulk
        public async Task<PlatformModels.BulkOperationResult> BulkDisableAsync(
            AdminCampaignCodesBulkDisableRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/codes/campaigns/{campaignId}/disable/bulk")
                .WithPathParam("campaignId", req.CampaignId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("batchName", req.BatchName)
                .WithQueryParamOptional("batchNo", req.BatchNo?.ToString())
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.BulkOperationResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Enables campaign codes in bulk</summary>
        /// <remarks>
        /// <para>Bulk enable campaign codes. Other detail info: Returns: the number of code actually enabled</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CAMPAIGN [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>campaignId: Campaign ID.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>batchName: Filter by batch name. Matches all batches when not specified.</description></item>
        /// <item><description>batchNo: If not present will match all except 0</description></item>
        /// </list>
        /// </remarks>
        // BulkEnable — Enables campaign codes in bulk
        // PUT /platform/admin/namespaces/{namespace}/codes/campaigns/{campaignId}/enable/bulk
        public async Task<PlatformModels.BulkOperationResult> BulkEnableAsync(
            AdminCampaignCodesBulkEnableRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/codes/campaigns/{campaignId}/enable/bulk")
                .WithPathParam("campaignId", req.CampaignId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("batchName", req.BatchName)
                .WithQueryParamOptional("batchNo", req.BatchNo?.ToString())
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.BulkOperationResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Queries campaign code redemption history</summary>
        /// <remarks>
        /// <para>Queries the redemption history for campaign codes with optional filters. Supports offset/limit pagination.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CAMPAIGN [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>campaignId: Campaign ID.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>code: Filter by code value.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // ListRedemptions — Queries campaign code redemption history
        // GET /platform/admin/namespaces/{namespace}/codes/campaigns/{campaignId}/history
        public async Task<PlatformModels.RedeemHistoryPagingSlicedResult> ListRedemptionsAsync(
            AdminCampaignCodesListRedemptionsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/codes/campaigns/{campaignId}/history")
                .WithPathParam("campaignId", req.CampaignId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("code", req.Code)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("userId", req.UserId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.RedeemHistoryPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves campaign code information</summary>
        /// <remarks>
        /// <para>Get campaign code, it will check code whether available to redeem if redeemable true. Other detail info: Returns: code info</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CAMPAIGN [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>code: Campaign code value.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>redeemable: When true, checks whether the code is available to redeem.</description></item>
        /// <item><description>withBatchName: When true, includes the batch name in the response.</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves campaign code information
        // GET /platform/admin/namespaces/{namespace}/codes/{code}
        public async Task<PlatformModels.CodeInfo> GetAsync(
            AdminCampaignCodesGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/codes/{code}")
                .WithPathParam("code", req.Code)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("redeemable", req.Redeemable?.ToString().ToLower())
                .WithQueryParamOptional("withBatchName", req.WithBatchName?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.CodeInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Disables a campaign code</summary>
        /// <remarks>
        /// <para>Disables an active code. The service rejects the request if a user already redeemed it.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CAMPAIGN [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>code: Campaign code value.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Disable — Disables a campaign code
        // PUT /platform/admin/namespaces/{namespace}/codes/{code}/disable
        public async Task<PlatformModels.CodeInfo> DisableAsync(
            AdminCampaignCodesDisableRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/codes/{code}/disable")
                .WithPathParam("code", req.Code)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.CodeInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Enables a campaign code</summary>
        /// <remarks>
        /// <para>Enable code. Other detail info: Returns: enabled code</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CAMPAIGN [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>code: Campaign code value.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Enable — Enables a campaign code
        // PUT /platform/admin/namespaces/{namespace}/codes/{code}/enable
        public async Task<PlatformModels.CodeInfo> EnableAsync(
            AdminCampaignCodesEnableRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/codes/{code}/enable")
                .WithPathParam("code", req.Code)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.CodeInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Redeems a campaign code for a user</summary>
        /// <remarks>
        /// <para>[SERVICE COMMUNICATION ONLY] Redeems a campaign code for a user. A code with ACTIVE status is not redeemable if the campaign itself is inactive.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:REDEMPTION [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Redeem — Redeems a campaign code for a user
        // POST /platform/admin/namespaces/{namespace}/users/{userId}/redemption
        public async Task<PlatformModels.RedeemResult> RedeemAsync(
            AdminCampaignCodesRedeemRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/redemption")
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

            return JsonConvert.DeserializeObject<PlatformModels.RedeemResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}