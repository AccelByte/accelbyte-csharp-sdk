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
using InventoryModels = AccelByte.SDK.Services.Inventory.Models;

namespace AccelByte.SDK.Services.Inventory
{





    // AdminIntegrationsListRequest — Lists integration configurations
    // GET /inventory/v1/admin/namespaces/{namespace}/integrationConfigurations
    public class AdminIntegrationsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string SortBy { get; set; }

        public AdminIntegrationsListRequest()
        {
        }
    }

    // AdminIntegrationsCreateRequest — Creates an integration configuration
    // POST /inventory/v1/admin/namespaces/{namespace}/integrationConfigurations
    public class AdminIntegrationsCreateRequest
    {
        // Required
        public InventoryModels.ApimodelsCreateIntegrationConfigurationReq Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminIntegrationsCreateRequest(InventoryModels.ApimodelsCreateIntegrationConfigurationReq body)
        {
            Body = body;
        }
    }

    // AdminIntegrationsUpdateRequest — Updates an integration configuration
    // PUT /inventory/v1/admin/namespaces/{namespace}/integrationConfigurations/{integrationConfigurationId}
    public class AdminIntegrationsUpdateRequest
    {
        // Required
        public string IntegrationConfigurationId { get; }
        public InventoryModels.ApimodelsUpdateIntegrationConfigurationReq Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminIntegrationsUpdateRequest(string integrationConfigurationId, InventoryModels.ApimodelsUpdateIntegrationConfigurationReq body)
        {
            IntegrationConfigurationId = integrationConfigurationId;
            Body = body;
        }
    }

    // AdminIntegrationsUpdateStatusRequest — Updates integration configuration status
    // PUT /inventory/v1/admin/namespaces/{namespace}/integrationConfigurations/{integrationConfigurationId}/status
    public class AdminIntegrationsUpdateStatusRequest
    {
        // Required
        public string IntegrationConfigurationId { get; }
        public InventoryModels.ApimodelsUpdateStatusIntegrationConfigurationReq Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminIntegrationsUpdateStatusRequest(string integrationConfigurationId, InventoryModels.ApimodelsUpdateStatusIntegrationConfigurationReq body)
        {
            IntegrationConfigurationId = integrationConfigurationId;
            Body = body;
        }
    }


    // AdminIntegrationsResource — admin-scoped integrations operations.
    public class AdminIntegrationsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminIntegrationsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists integration configurations</summary>
        /// <remarks>
        /// <para>Lists integration configurations in the namespace. Results use standard offset-based pagination. You can filter them with `limit`, `offset`, and `sortBy`.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:INVENTORY:INTEGRATIONCONFIGURATION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Sort order for the results. Valid values are `createdAt`, `createdAt:asc`, and `createdAt:desc`. Defaults to `createdAt`.</description></item>
        /// </list>
        /// </remarks>
        // List — Lists integration configurations
        // GET /inventory/v1/admin/namespaces/{namespace}/integrationConfigurations
        public async Task<InventoryModels.ApimodelsListIntegrationConfigurationsResp> ListAsync(
            AdminIntegrationsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/inventory/v1/admin/namespaces/{namespace}/integrationConfigurations")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<InventoryModels.ApimodelsListIntegrationConfigurationsResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates an integration configuration</summary>
        /// <remarks>
        /// <para>Creates an integration configuration in the namespace. Each namespace can have only one configuration for a given `serviceName`.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:INVENTORY:INTEGRATIONCONFIGURATION [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates an integration configuration
        // POST /inventory/v1/admin/namespaces/{namespace}/integrationConfigurations
        public async Task<InventoryModels.ApimodelsIntegrationConfigurationResp> CreateAsync(
            AdminIntegrationsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/inventory/v1/admin/namespaces/{namespace}/integrationConfigurations")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<InventoryModels.ApimodelsIntegrationConfigurationResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates an integration configuration</summary>
        /// <remarks>
        /// <para>Updates an integration configuration in the namespace. Each namespace can have only one configuration for a given `serviceName`.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:INVENTORY:INTEGRATIONCONFIGURATION [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>integrationConfigurationId: Unique identifier for the integration configuration to update.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates an integration configuration
        // PUT /inventory/v1/admin/namespaces/{namespace}/integrationConfigurations/{integrationConfigurationId}
        public async Task<InventoryModels.ApimodelsIntegrationConfigurationResp> UpdateAsync(
            AdminIntegrationsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/inventory/v1/admin/namespaces/{namespace}/integrationConfigurations/{integrationConfigurationId}")
                .WithPathParam("integrationConfigurationId", req.IntegrationConfigurationId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<InventoryModels.ApimodelsIntegrationConfigurationResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates integration configuration status</summary>
        /// <remarks>
        /// <para>Updates the status of an integration configuration in the namespace. Each namespace can have only one configuration for a given `serviceName`.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:INVENTORY:INTEGRATIONCONFIGURATION [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>integrationConfigurationId: Unique identifier for the integration configuration to update.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateStatus — Updates integration configuration status
        // PUT /inventory/v1/admin/namespaces/{namespace}/integrationConfigurations/{integrationConfigurationId}/status
        public async Task<InventoryModels.ApimodelsIntegrationConfigurationResp> UpdateStatusAsync(
            AdminIntegrationsUpdateStatusRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/inventory/v1/admin/namespaces/{namespace}/integrationConfigurations/{integrationConfigurationId}/status")
                .WithPathParam("integrationConfigurationId", req.IntegrationConfigurationId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<InventoryModels.ApimodelsIntegrationConfigurationResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}