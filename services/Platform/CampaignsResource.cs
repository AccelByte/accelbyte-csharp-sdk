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





    // AdminCampaignsListRequest — Queries campaigns
    // GET /platform/admin/namespaces/{namespace}/campaigns
    public class AdminCampaignsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public int? Limit { get; set; }
        public string Name { get; set; }
        public int? Offset { get; set; }
        public string Tag { get; set; }

        public AdminCampaignsListRequest()
        {
        }
    }

    // AdminCampaignsCreateRequest — Creates a campaign
    // POST /platform/admin/namespaces/{namespace}/campaigns
    public class AdminCampaignsCreateRequest
    {
        // Required
        public PlatformModels.CampaignCreate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminCampaignsCreateRequest(PlatformModels.CampaignCreate body)
        {
            Body = body;
        }
    }

    // AdminCampaignsGetRequest — Retrieves a campaign by ID
    // GET /platform/admin/namespaces/{namespace}/campaigns/{campaignId}
    public class AdminCampaignsGetRequest
    {
        // Required
        public string CampaignId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminCampaignsGetRequest(string campaignId)
        {
            CampaignId = campaignId;
        }
    }

    // AdminCampaignsUpdateRequest — Updates a campaign
    // PUT /platform/admin/namespaces/{namespace}/campaigns/{campaignId}
    public class AdminCampaignsUpdateRequest
    {
        // Required
        public string CampaignId { get; }
        public PlatformModels.CampaignUpdate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminCampaignsUpdateRequest(string campaignId, PlatformModels.CampaignUpdate body)
        {
            CampaignId = campaignId;
            Body = body;
        }
    }

    // AdminCampaignsRenameBatchRequest — Updates the batch name for a campaign
    // PUT /platform/admin/namespaces/{namespace}/campaigns/{campaignId}/batchName
    public class AdminCampaignsRenameBatchRequest
    {
        // Required
        public string CampaignId { get; }
        public PlatformModels.CampaignBatchNameChange Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminCampaignsRenameBatchRequest(string campaignId, PlatformModels.CampaignBatchNameChange body)
        {
            CampaignId = campaignId;
            Body = body;
        }
    }

    // AdminCampaignsListBatchNamesRequest — Queries campaign batch names
    // GET /platform/admin/namespaces/{namespace}/campaigns/{campaignId}/batchNames
    public class AdminCampaignsListBatchNamesRequest
    {
        // Required
        public string CampaignId { get; }

        // Optional
        public string Namespace { get; set; }
        public string BatchName { get; set; }
        public int? Limit { get; set; }

        public AdminCampaignsListBatchNamesRequest(string campaignId)
        {
            CampaignId = campaignId;
        }
    }

    // AdminCampaignsGetStatisticsRequest — Retrieves dynamic campaign statistics
    // GET /platform/admin/namespaces/{namespace}/campaigns/{campaignId}/dynamic
    public class AdminCampaignsGetStatisticsRequest
    {
        // Required
        public string CampaignId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminCampaignsGetStatisticsRequest(string campaignId)
        {
            CampaignId = campaignId;
        }
    }


    // AdminCampaignsResource — admin-scoped campaigns operations.
    public class AdminCampaignsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminCampaignsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Queries campaigns</summary>
        /// <remarks>
        /// <para>Queries campaigns with optional name (fuzzy match) and tag filters. Supports offset/limit pagination.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CAMPAIGN [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>name: Campaign name filter. Supports fuzzy match.</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>tag: Campaign tag filter.</description></item>
        /// </list>
        /// </remarks>
        // List — Queries campaigns
        // GET /platform/admin/namespaces/{namespace}/campaigns
        public async Task<PlatformModels.CampaignPagingSlicedResult> ListAsync(
            AdminCampaignsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/campaigns")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("name", req.Name)
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("tag", req.Tag)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.CampaignPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a campaign</summary>
        /// <remarks>
        /// <para>Create campaign. Other detail info: Returns: created campaign</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CAMPAIGN [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a campaign
        // POST /platform/admin/namespaces/{namespace}/campaigns
        public async Task<PlatformModels.CampaignInfo> CreateAsync(
            AdminCampaignsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/campaigns")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.CampaignInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a campaign by ID</summary>
        /// <remarks>
        /// <para>Get campaign info. Other detail info: Returns: campaign info</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CAMPAIGN [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>campaignId: Campaign ID.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a campaign by ID
        // GET /platform/admin/namespaces/{namespace}/campaigns/{campaignId}
        public async Task<PlatformModels.CampaignInfo> GetAsync(
            AdminCampaignsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/campaigns/{campaignId}")
                .WithPathParam("campaignId", req.CampaignId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.CampaignInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a campaign</summary>
        /// <remarks>
        /// <para>Update campaign. Other detail info: Returns: updated campaign</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CAMPAIGN [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>campaignId: Campaign ID.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a campaign
        // PUT /platform/admin/namespaces/{namespace}/campaigns/{campaignId}
        public async Task<PlatformModels.CampaignInfo> UpdateAsync(
            AdminCampaignsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/campaigns/{campaignId}")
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

            return JsonConvert.DeserializeObject<PlatformModels.CampaignInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the batch name for a campaign</summary>
        /// <remarks>
        /// <para>Change campaign batch name. Other detail info:</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CAMPAIGN [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>campaignId: Campaign ID.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // RenameBatch — Updates the batch name for a campaign
        // PUT /platform/admin/namespaces/{namespace}/campaigns/{campaignId}/batchName
        public async Task RenameBatchAsync(
            AdminCampaignsRenameBatchRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/campaigns/{campaignId}/batchName")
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

            
        }

        /// <summary>Queries campaign batch names</summary>
        /// <remarks>
        /// <para>Query campaign batch name by fuzzy match. Other detail info: Returns: list of campaign batch names</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CAMPAIGN [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>campaignId: Campaign ID.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>batchName: Batch name filter. Supports fuzzy match.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// </list>
        /// </remarks>
        // ListBatchNames — Queries campaign batch names
        // GET /platform/admin/namespaces/{namespace}/campaigns/{campaignId}/batchNames
        public async Task<List<PlatformModels.CampaignBatchNameInfo>> ListBatchNamesAsync(
            AdminCampaignsListBatchNamesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/campaigns/{campaignId}/batchNames")
                .WithPathParam("campaignId", req.CampaignId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("batchName", req.BatchName)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.CampaignBatchNameInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves dynamic campaign statistics</summary>
        /// <remarks>
        /// <para>Get campaign dynamic. Other detail info: Returns: campaign dynamic</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CAMPAIGN [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>campaignId: Campaign ID.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetStatistics — Retrieves dynamic campaign statistics
        // GET /platform/admin/namespaces/{namespace}/campaigns/{campaignId}/dynamic
        public async Task<PlatformModels.CampaignDynamicInfo> GetStatisticsAsync(
            AdminCampaignsGetStatisticsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/campaigns/{campaignId}/dynamic")
                .WithPathParam("campaignId", req.CampaignId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.CampaignDynamicInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}