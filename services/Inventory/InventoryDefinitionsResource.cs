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




    // InventoryDefinitionsListRequest — Lists inventory configurations
    // GET /inventory/v1/public/namespaces/{namespace}/inventoryConfigurations
    public class InventoryDefinitionsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string Code { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string SortBy { get; set; }

        public InventoryDefinitionsListRequest()
        {
        }
    }


    // InventoryDefinitionsResource — public-scoped inventory-definitions operations.
    public class InventoryDefinitionsResource
    {
        private readonly IAccelByteInstance _sdk;

        public InventoryDefinitionsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists inventory configurations</summary>
        /// <remarks>
        /// <para>Lists inventory configurations in the namespace. The response uses the standard paginated format.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:INVENTORY:CONFIGURATION [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>code: Will partially match inventoryConfigurationCode</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Field and direction used to sort the returned inventory configurations. Defaults to `createdAt`.</description></item>
        /// </list>
        /// </remarks>
        // List — Lists inventory configurations
        // GET /inventory/v1/public/namespaces/{namespace}/inventoryConfigurations
        public async Task<InventoryModels.ApimodelsListInventoryConfigurationsResp> ListAsync(
            InventoryDefinitionsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/inventory/v1/public/namespaces/{namespace}/inventoryConfigurations")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("code", req.Code)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<InventoryModels.ApimodelsListInventoryConfigurationsResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminInventoryDefinitionsListRequest — Lists inventory configurations
    // GET /inventory/v1/admin/namespaces/{namespace}/inventoryConfigurations
    public class AdminInventoryDefinitionsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string Code { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string SortBy { get; set; }

        public AdminInventoryDefinitionsListRequest()
        {
        }
    }

    // AdminInventoryDefinitionsCreateRequest — Creates an inventory configuration
    // POST /inventory/v1/admin/namespaces/{namespace}/inventoryConfigurations
    public class AdminInventoryDefinitionsCreateRequest
    {
        // Required
        public InventoryModels.ApimodelsCreateInventoryConfigurationReq Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminInventoryDefinitionsCreateRequest(InventoryModels.ApimodelsCreateInventoryConfigurationReq body)
        {
            Body = body;
        }
    }

    // AdminInventoryDefinitionsGetRequest — Retrieves an inventory configuration
    // GET /inventory/v1/admin/namespaces/{namespace}/inventoryConfigurations/{inventoryConfigurationId}
    public class AdminInventoryDefinitionsGetRequest
    {
        // Required
        public string InventoryConfigurationId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminInventoryDefinitionsGetRequest(string inventoryConfigurationId)
        {
            InventoryConfigurationId = inventoryConfigurationId;
        }
    }

    // AdminInventoryDefinitionsUpdateRequest — Updates an inventory configuration
    // PUT /inventory/v1/admin/namespaces/{namespace}/inventoryConfigurations/{inventoryConfigurationId}
    public class AdminInventoryDefinitionsUpdateRequest
    {
        // Required
        public string InventoryConfigurationId { get; }
        public InventoryModels.ApimodelsInventoryConfigurationReq Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminInventoryDefinitionsUpdateRequest(string inventoryConfigurationId, InventoryModels.ApimodelsInventoryConfigurationReq body)
        {
            InventoryConfigurationId = inventoryConfigurationId;
            Body = body;
        }
    }

    // AdminInventoryDefinitionsDeleteRequest — Deletes an inventory configuration
    // DELETE /inventory/v1/admin/namespaces/{namespace}/inventoryConfigurations/{inventoryConfigurationId}
    public class AdminInventoryDefinitionsDeleteRequest
    {
        // Required
        public string InventoryConfigurationId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminInventoryDefinitionsDeleteRequest(string inventoryConfigurationId)
        {
            InventoryConfigurationId = inventoryConfigurationId;
        }
    }


    // AdminInventoryDefinitionsResource — admin-scoped inventory-definitions operations.
    public class AdminInventoryDefinitionsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminInventoryDefinitionsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists inventory configurations</summary>
        /// <remarks>
        /// <para>Lists inventory configurations in the namespace. Results use standard offset-based pagination. You can filter them by configuration code.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:INVENTORY:CONFIGURATION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>code: Configuration code filter. Matches inventory configurations whose code contains the provided value.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Sort order for the results. Valid values are `code`, `code:asc`, `code:desc`, `createdAt`, `createdAt:asc`, `createdAt:desc`, `updatedAt`, `updatedAt:asc`, and `updatedAt:desc`. Defaults to `createdAt`.</description></item>
        /// </list>
        /// </remarks>
        // List — Lists inventory configurations
        // GET /inventory/v1/admin/namespaces/{namespace}/inventoryConfigurations
        public async Task<InventoryModels.ApimodelsListInventoryConfigurationsResp> ListAsync(
            AdminInventoryDefinitionsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/inventory/v1/admin/namespaces/{namespace}/inventoryConfigurations")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("code", req.Code)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<InventoryModels.ApimodelsListInventoryConfigurationsResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates an inventory configuration</summary>
        /// <remarks>
        /// <para>Creates an inventory configuration in the namespace. Each namespace can have only one configuration with a given code.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:INVENTORY:CONFIGURATION [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates an inventory configuration
        // POST /inventory/v1/admin/namespaces/{namespace}/inventoryConfigurations
        public async Task<InventoryModels.ApimodelsInventoryConfigurationResp> CreateAsync(
            AdminInventoryDefinitionsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/inventory/v1/admin/namespaces/{namespace}/inventoryConfigurations")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<InventoryModels.ApimodelsInventoryConfigurationResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves an inventory configuration</summary>
        /// <remarks>
        /// <para>Retrieves the specified inventory configuration in the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:INVENTORY:CONFIGURATION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>inventoryConfigurationId: Unique identifier for the inventory configuration to retrieve.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves an inventory configuration
        // GET /inventory/v1/admin/namespaces/{namespace}/inventoryConfigurations/{inventoryConfigurationId}
        public async Task<InventoryModels.ApimodelsInventoryConfigurationResp> GetAsync(
            AdminInventoryDefinitionsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/inventory/v1/admin/namespaces/{namespace}/inventoryConfigurations/{inventoryConfigurationId}")
                .WithPathParam("inventoryConfigurationId", req.InventoryConfigurationId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<InventoryModels.ApimodelsInventoryConfigurationResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates an inventory configuration</summary>
        /// <remarks>
        /// <para>Updates an inventory configuration in the namespace. Each namespace can have only one configuration with a given code.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:INVENTORY:CONFIGURATION [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>inventoryConfigurationId: Unique identifier for the inventory configuration to update.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates an inventory configuration
        // PUT /inventory/v1/admin/namespaces/{namespace}/inventoryConfigurations/{inventoryConfigurationId}
        public async Task<InventoryModels.ApimodelsInventoryConfigurationResp> UpdateAsync(
            AdminInventoryDefinitionsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/inventory/v1/admin/namespaces/{namespace}/inventoryConfigurations/{inventoryConfigurationId}")
                .WithPathParam("inventoryConfigurationId", req.InventoryConfigurationId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<InventoryModels.ApimodelsInventoryConfigurationResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes an inventory configuration</summary>
        /// <remarks>
        /// <para>Deletes an inventory configuration from the namespace. You cannot delete a configuration while any inventory still references it, such as when its status is `TIED`.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:INVENTORY:CONFIGURATION [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>inventoryConfigurationId: Unique identifier for the inventory configuration to delete.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes an inventory configuration
        // DELETE /inventory/v1/admin/namespaces/{namespace}/inventoryConfigurations/{inventoryConfigurationId}
        public async Task DeleteAsync(
            AdminInventoryDefinitionsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/inventory/v1/admin/namespaces/{namespace}/inventoryConfigurations/{inventoryConfigurationId}")
                .WithPathParam("inventoryConfigurationId", req.InventoryConfigurationId)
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