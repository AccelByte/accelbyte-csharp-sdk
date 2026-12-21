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
using CsmModels = AccelByte.SDK.Services.Csm.Models;

namespace AccelByte.SDK.Services.Csm
{





    // AdminKeyValueCreateCredentialsRequest — Generates a Key-Value credential for an integrated Extend app
    // POST /csm/v2/admin/namespaces/{namespace}/apps/{app}/keyvalue/credentials
    public class AdminKeyValueCreateCredentialsRequest
    {
        // Required
        public string App { get; }
        public CsmModels.ApimodelCreateKeyValueCredentialRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminKeyValueCreateCredentialsRequest(string app, CsmModels.ApimodelCreateKeyValueCredentialRequest body)
        {
            App = app;
            Body = body;
        }
    }

    // AdminKeyValueGetIntegrationRequest — Retrieves an Extend app's Key-Value integration
    // GET /csm/v2/admin/namespaces/{namespace}/apps/{app}/keyvalue/integrations
    public class AdminKeyValueGetIntegrationRequest
    {
        // Required
        public string App { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminKeyValueGetIntegrationRequest(string app)
        {
            App = app;
        }
    }

    // AdminKeyValueCreateIntegrationRequest — Integrates an Extend app with a Key-Value cluster
    // POST /csm/v2/admin/namespaces/{namespace}/apps/{app}/keyvalue/integrations
    public class AdminKeyValueCreateIntegrationRequest
    {
        // Required
        public string App { get; }
        public CsmModels.ApimodelIntegrateAppKeyValueRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminKeyValueCreateIntegrationRequest(string app, CsmModels.ApimodelIntegrateAppKeyValueRequest body)
        {
            App = app;
            Body = body;
        }
    }

    // AdminKeyValueDeleteIntegrationRequest — Removes an Extend app's Key-Value integration
    // DELETE /csm/v2/admin/namespaces/{namespace}/apps/{app}/keyvalue/integrations
    public class AdminKeyValueDeleteIntegrationRequest
    {
        // Required
        public string App { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminKeyValueDeleteIntegrationRequest(string app)
        {
            App = app;
        }
    }

    // AdminKeyValueGetClusterRequest — Retrieves Key-Value cluster information
    // GET /csm/v2/admin/namespaces/{namespace}/keyvalue/cluster/{resourceId}
    public class AdminKeyValueGetClusterRequest
    {
        // Required
        public string ResourceId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminKeyValueGetClusterRequest(string resourceId)
        {
            ResourceId = resourceId;
        }
    }

    // AdminKeyValueListClustersRequest — Lists Key-Value clusters
    // GET /csm/v2/admin/namespaces/{namespace}/keyvalue/clusters
    public class AdminKeyValueListClustersRequest
    {
        // Optional
        public string Namespace { get; set; }
        public bool? Refresh { get; set; }

        public AdminKeyValueListClustersRequest()
        {
        }
    }

    // AdminKeyValueCreateClusterRequest — Creates Key-Value Cluster
    // POST /csm/v2/admin/namespaces/{namespace}/keyvalue/clusters
    public class AdminKeyValueCreateClusterRequest
    {
        // Required
        public CsmModels.DomainKeyValueResourceConfiguration Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminKeyValueCreateClusterRequest(CsmModels.DomainKeyValueResourceConfiguration body)
        {
            Body = body;
        }
    }

    // AdminKeyValueGetLimitConfigRequest — Retrieves Key-Value cluster limit configuration
    // GET /csm/v2/admin/namespaces/{namespace}/keyvalue/clusters/limitconfig
    public class AdminKeyValueGetLimitConfigRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminKeyValueGetLimitConfigRequest()
        {
        }
    }

    // AdminKeyValueUpdateClusterRequest — Updates Key-Value cluster configuration
    // PUT /csm/v2/admin/namespaces/{namespace}/keyvalue/clusters/{resourceId}
    public class AdminKeyValueUpdateClusterRequest
    {
        // Required
        public string ResourceId { get; }
        public CsmModels.DomainKeyValueUpdateConfiguration Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminKeyValueUpdateClusterRequest(string resourceId, CsmModels.DomainKeyValueUpdateConfiguration body)
        {
            ResourceId = resourceId;
            Body = body;
        }
    }

    // AdminKeyValueDeleteClusterRequest — Deletes the Key-Value cluster
    // DELETE /csm/v2/admin/namespaces/{namespace}/keyvalue/clusters/{resourceId}
    public class AdminKeyValueDeleteClusterRequest
    {
        // Required
        public string ResourceId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminKeyValueDeleteClusterRequest(string resourceId)
        {
            ResourceId = resourceId;
        }
    }

    // AdminKeyValueListIntegrationsRequest — Lists Extend apps integrated with a Key-Value cluster
    // GET /csm/v2/admin/namespaces/{namespace}/keyvalue/{resourceId}/integrations
    public class AdminKeyValueListIntegrationsRequest
    {
        // Required
        public string ResourceId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminKeyValueListIntegrationsRequest(string resourceId)
        {
            ResourceId = resourceId;
        }
    }


    // AdminKeyValueResource — admin-scoped key-value operations.
    public class AdminKeyValueResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminKeyValueResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Generates a Key-Value credential for an integrated Extend app</summary>
        /// <remarks>
        /// <para>Generates a new credential for an Extend app that is already integrated with a Key-Value cluster.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:EXTEND:KEYVALUE:CREDENTIALS [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // CreateCredentials — Generates a Key-Value credential for an integrated Extend app
        // POST /csm/v2/admin/namespaces/{namespace}/apps/{app}/keyvalue/credentials
        public async Task<CsmModels.ApimodelCreateKeyValueCredentialResponse> CreateCredentialsAsync(
            AdminKeyValueCreateCredentialsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/csm/v2/admin/namespaces/{namespace}/apps/{app}/keyvalue/credentials")
                .WithPathParam("app", req.App)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelCreateKeyValueCredentialResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves an Extend app's Key-Value integration</summary>
        /// <remarks>
        /// <para>Get integration of an extend app with a cluster.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:EXTEND:KEYVALUE:INTEGRATE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetIntegration — Retrieves an Extend app's Key-Value integration
        // GET /csm/v2/admin/namespaces/{namespace}/apps/{app}/keyvalue/integrations
        public async Task<CsmModels.ApimodelGetIntegrationAppKeyValueResponse> GetIntegrationAsync(
            AdminKeyValueGetIntegrationRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/csm/v2/admin/namespaces/{namespace}/apps/{app}/keyvalue/integrations")
                .WithPathParam("app", req.App)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelGetIntegrationAppKeyValueResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Integrates an Extend app with a Key-Value cluster</summary>
        /// <remarks>
        /// <para>Integrate an Extend App with an existing KeyValue cluster. Injects REDIS_HOST, REDIS_PORT, REDIS_USERNAME, REDIS_PASSWORD to the app config.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:EXTEND:KEYVALUE:INTEGRATE [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // CreateIntegration — Integrates an Extend app with a Key-Value cluster
        // POST /csm/v2/admin/namespaces/{namespace}/apps/{app}/keyvalue/integrations
        public async Task<CsmModels.ApimodelIntegrateAppKeyValueResponse> CreateIntegrationAsync(
            AdminKeyValueCreateIntegrationRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/csm/v2/admin/namespaces/{namespace}/apps/{app}/keyvalue/integrations")
                .WithPathParam("app", req.App)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelIntegrateAppKeyValueResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Removes an Extend app's Key-Value integration</summary>
        /// <remarks>
        /// <para>Remove integration of an extend app with a cluster. Removes key-value env/secret from app, deletes credential and AWS user.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:EXTEND:KEYVALUE:INTEGRATE [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // DeleteIntegration — Removes an Extend app's Key-Value integration
        // DELETE /csm/v2/admin/namespaces/{namespace}/apps/{app}/keyvalue/integrations
        public async Task DeleteIntegrationAsync(
            AdminKeyValueDeleteIntegrationRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/csm/v2/admin/namespaces/{namespace}/apps/{app}/keyvalue/integrations")
                .WithPathParam("app", req.App)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves Key-Value cluster information</summary>
        /// <remarks>
        /// <para>Get Key-Value cluster information returns the Key-Value cluster related information by given studio/publisher namespace.</para>
        /// <para>status field - indicates the Key-Value cluster status.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:EXTEND:KEYVALUE:CLUSTERS [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Studio name</description></item>
        /// <item><description>resourceId: Identifier of the Key-Value cluster to retrieve.</description></item>
        /// </list>
        /// </remarks>
        // GetCluster — Retrieves Key-Value cluster information
        // GET /csm/v2/admin/namespaces/{namespace}/keyvalue/cluster/{resourceId}
        public async Task<CsmModels.ApimodelKeyValueResourceResponse> GetClusterAsync(
            AdminKeyValueGetClusterRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/csm/v2/admin/namespaces/{namespace}/keyvalue/cluster/{resourceId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("resourceId", req.ResourceId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelKeyValueResourceResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists Key-Value clusters</summary>
        /// <remarks>
        /// <para>List Key-Value clusters by studio/publisher namespace.</para>
        /// <para>If `refresh=true`, the service will sync cluster status from the provider (cached).</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:EXTEND:KEYVALUE:CLUSTERS [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Studio name</description></item>
        /// <item><description>refresh: Refresh status from provider</description></item>
        /// </list>
        /// </remarks>
        // ListClusters — Lists Key-Value clusters
        // GET /csm/v2/admin/namespaces/{namespace}/keyvalue/clusters
        public async Task<CsmModels.ApimodelKeyValueResourceListResponse> ListClustersAsync(
            AdminKeyValueListClustersRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/csm/v2/admin/namespaces/{namespace}/keyvalue/clusters")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("refresh", req.Refresh?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelKeyValueResourceListResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates Key-Value Cluster</summary>
        /// <remarks>
        /// <para>Provisions a Key-Value cluster (AWS Valkey Serverless) for use by Extend apps in the game namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:EXTEND:KEYVALUE:CLUSTERS [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Studio name</description></item>
        /// </list>
        /// </remarks>
        // CreateCluster — Creates Key-Value Cluster
        // POST /csm/v2/admin/namespaces/{namespace}/keyvalue/clusters
        public async Task<CsmModels.ApimodelKeyValueResourceResponse> CreateClusterAsync(
            AdminKeyValueCreateClusterRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/csm/v2/admin/namespaces/{namespace}/keyvalue/clusters")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelKeyValueResourceResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves Key-Value cluster limit configuration</summary>
        /// <remarks>
        /// <para>Get Key-Value cluster limit config.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:EXTEND:KEYVALUE:CLUSTERS [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Studio name</description></item>
        /// </list>
        /// </remarks>
        // GetLimitConfig — Retrieves Key-Value cluster limit configuration
        // GET /csm/v2/admin/namespaces/{namespace}/keyvalue/clusters/limitconfig
        public async Task<CsmModels.DomainKeyValueClusterConfig> GetLimitConfigAsync(
            AdminKeyValueGetLimitConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/csm/v2/admin/namespaces/{namespace}/keyvalue/clusters/limitconfig")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.DomainKeyValueClusterConfig>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates Key-Value cluster configuration</summary>
        /// <remarks>
        /// <para>Update Key-Value cluster configuration (maxDataStorageGB, maxECPUPerSecond, profileName).</para>
        /// <para>Only allowed when cluster status is AVAILABLE. Process is asynchronous; poll Get Cluster for updated status.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:EXTEND:KEYVALUE:CLUSTERS [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Studio name</description></item>
        /// <item><description>resourceId: Identifier of the Key-Value cluster to update.</description></item>
        /// </list>
        /// </remarks>
        // UpdateCluster — Updates Key-Value cluster configuration
        // PUT /csm/v2/admin/namespaces/{namespace}/keyvalue/clusters/{resourceId}
        public async Task<CsmModels.ApimodelKeyValueResourceResponse> UpdateClusterAsync(
            AdminKeyValueUpdateClusterRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/csm/v2/admin/namespaces/{namespace}/keyvalue/clusters/{resourceId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("resourceId", req.ResourceId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelKeyValueResourceResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes the Key-Value cluster</summary>
        /// <remarks>
        /// <para>Delete Key-Value cluster. Only allowed when cluster status is AVAILABLE or CREATE-FAILED.</para>
        /// <para>Force-deletes all active integrations. Returns resource with status DELETING.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:EXTEND:KEYVALUE:CLUSTERS [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Studio name</description></item>
        /// <item><description>resourceId: Identifier of the Key-Value cluster to delete.</description></item>
        /// </list>
        /// </remarks>
        // DeleteCluster — Deletes the Key-Value cluster
        // DELETE /csm/v2/admin/namespaces/{namespace}/keyvalue/clusters/{resourceId}
        public async Task<CsmModels.ApimodelKeyValueResourceResponse> DeleteClusterAsync(
            AdminKeyValueDeleteClusterRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/csm/v2/admin/namespaces/{namespace}/keyvalue/clusters/{resourceId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("resourceId", req.ResourceId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelKeyValueResourceResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists Extend apps integrated with a Key-Value cluster</summary>
        /// <remarks>
        /// <para>Lists the Extend apps integrated with a specific Key-Value cluster in the given namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:EXTEND:KEYVALUE:CLUSTERS [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Studio name</description></item>
        /// <item><description>resourceId: Identifier of the Key-Value cluster whose integrated apps are listed.</description></item>
        /// </list>
        /// </remarks>
        // ListIntegrations — Lists Extend apps integrated with a Key-Value cluster
        // GET /csm/v2/admin/namespaces/{namespace}/keyvalue/{resourceId}/integrations
        public async Task<CsmModels.ApimodelListIntegratedAppsKeyValueResponse> ListIntegrationsAsync(
            AdminKeyValueListIntegrationsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/csm/v2/admin/namespaces/{namespace}/keyvalue/{resourceId}/integrations")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("resourceId", req.ResourceId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelListIntegratedAppsKeyValueResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}