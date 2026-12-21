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
using AmsModels = AccelByte.SDK.Services.Ams.Models;

namespace AccelByte.SDK.Services.Ams
{





    // AdminDevServerConfigListRequest — Lists development server configurations with pagination
    // GET /ams/v1/admin/namespaces/{namespace}/development/server-configurations
    public class AdminDevServerConfigListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Count { get; set; }
        public string ImageId { get; set; }
        public string Name { get; set; }
        public long? Offset { get; set; }
        public string SortBy { get; set; }
        public string SortDirection { get; set; }

        public AdminDevServerConfigListRequest()
        {
        }
    }

    // AdminDevServerConfigCreateRequest — Creates a new development server configuration
    // POST /ams/v1/admin/namespaces/{namespace}/development/server-configurations
    public class AdminDevServerConfigCreateRequest
    {
        // Required
        public AmsModels.ApiDevelopmentServerConfigurationCreateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminDevServerConfigCreateRequest(AmsModels.ApiDevelopmentServerConfigurationCreateRequest body)
        {
            Body = body;
        }
    }

    // AdminDevServerConfigGetRequest — Retrieves a development server configuration
    // GET /ams/v1/admin/namespaces/{namespace}/development/server-configurations/{developmentServerConfigID}
    public class AdminDevServerConfigGetRequest
    {
        // Required
        public string DevelopmentServerConfigID { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminDevServerConfigGetRequest(string developmentServerConfigID)
        {
            DevelopmentServerConfigID = developmentServerConfigID;
        }
    }

    // AdminDevServerConfigDeleteRequest — Deletes a development server configuration
    // DELETE /ams/v1/admin/namespaces/{namespace}/development/server-configurations/{developmentServerConfigID}
    public class AdminDevServerConfigDeleteRequest
    {
        // Required
        public string DevelopmentServerConfigID { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminDevServerConfigDeleteRequest(string developmentServerConfigID)
        {
            DevelopmentServerConfigID = developmentServerConfigID;
        }
    }

    // AdminDevServerConfigUpdateRequest — Updates a development server configuration
    // PATCH /ams/v1/admin/namespaces/{namespace}/development/server-configurations/{developmentServerConfigID}
    public class AdminDevServerConfigUpdateRequest
    {
        // Required
        public string DevelopmentServerConfigID { get; }
        public AmsModels.ApiDevelopmentServerConfigurationUpdateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminDevServerConfigUpdateRequest(string developmentServerConfigID, AmsModels.ApiDevelopmentServerConfigurationUpdateRequest body)
        {
            DevelopmentServerConfigID = developmentServerConfigID;
            Body = body;
        }
    }


    // AdminDevServerConfigResource — admin-scoped dev-server-config operations.
    public class AdminDevServerConfigResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminDevServerConfigResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists development server configurations with pagination</summary>
        /// <remarks>
        /// <para>Lists development server configurations for the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ARMADA:FLEET [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>count: Defines the largest number of records returned in one page.</description></item>
        /// <item><description>imageId: Filter by image ID</description></item>
        /// <item><description>name: Filter by config name</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Sort records by the given field</description></item>
        /// <item><description>sortDirection: Sort direction (ascending or descending)</description></item>
        /// </list>
        /// </remarks>
        // List — Lists development server configurations with pagination
        // GET /ams/v1/admin/namespaces/{namespace}/development/server-configurations
        public async Task<AmsModels.ApiDevelopmentServerConfigurationListResponse> ListAsync(
            AdminDevServerConfigListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ams/v1/admin/namespaces/{namespace}/development/server-configurations")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("count", req.Count?.ToString())
                .WithQueryParamOptional("imageId", req.ImageId)
                .WithQueryParamOptional("name", req.Name)
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .WithQueryParamOptional("sortDirection", req.SortDirection)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AmsModels.ApiDevelopmentServerConfigurationListResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a new development server configuration</summary>
        /// <remarks>
        /// <para>Creates a development server configuration for the namespace. Configuration names can be up to 128 characters and must match `^[.a-zA-Z0-9_-]+$`.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ARMADA:FLEET [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a new development server configuration
        // POST /ams/v1/admin/namespaces/{namespace}/development/server-configurations
        public async Task<AmsModels.ApiDevelopmentServerConfigurationCreateResponse> CreateAsync(
            AdminDevServerConfigCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/ams/v1/admin/namespaces/{namespace}/development/server-configurations")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AmsModels.ApiDevelopmentServerConfigurationCreateResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a development server configuration</summary>
        /// <remarks>
        /// <para>Retrieves the specified development server configuration.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ARMADA:FLEET [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>developmentServerConfigID: The name of the development server configuration</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a development server configuration
        // GET /ams/v1/admin/namespaces/{namespace}/development/server-configurations/{developmentServerConfigID}
        public async Task<AmsModels.ApiDevelopmentServerConfigurationGetResponse> GetAsync(
            AdminDevServerConfigGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ams/v1/admin/namespaces/{namespace}/development/server-configurations/{developmentServerConfigID}")
                .WithPathParam("developmentServerConfigID", req.DevelopmentServerConfigID)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AmsModels.ApiDevelopmentServerConfigurationGetResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a development server configuration</summary>
        /// <remarks>
        /// <para>Deletes the specified development server configuration.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ARMADA:FLEET [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>developmentServerConfigID: The name of the development server configuration</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a development server configuration
        // DELETE /ams/v1/admin/namespaces/{namespace}/development/server-configurations/{developmentServerConfigID}
        public async Task DeleteAsync(
            AdminDevServerConfigDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/ams/v1/admin/namespaces/{namespace}/development/server-configurations/{developmentServerConfigID}")
                .WithPathParam("developmentServerConfigID", req.DevelopmentServerConfigID)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Updates a development server configuration</summary>
        /// <remarks>
        /// <para>Updates the specified development server configuration.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ARMADA:FLEET [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>developmentServerConfigID: The name of the development server configuration</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a development server configuration
        // PATCH /ams/v1/admin/namespaces/{namespace}/development/server-configurations/{developmentServerConfigID}
        public async Task UpdateAsync(
            AdminDevServerConfigUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/ams/v1/admin/namespaces/{namespace}/development/server-configurations/{developmentServerConfigID}")
                .WithPathParam("developmentServerConfigID", req.DevelopmentServerConfigID)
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

    }
}