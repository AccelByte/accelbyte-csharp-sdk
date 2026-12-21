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





    // AdminNosqlCreateCredentialsRequest — Creates a NoSQL database credential for an Extend app
    // POST /csm/v2/admin/namespaces/{namespace}/apps/{app}/nosql/credentials
    public class AdminNosqlCreateCredentialsRequest
    {
        // Required
        public string App { get; }
        public CsmModels.ApimodelCreateNoSQLDatabaseCredentialRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminNosqlCreateCredentialsRequest(string app, CsmModels.ApimodelCreateNoSQLDatabaseCredentialRequest body)
        {
            App = app;
            Body = body;
        }
    }

    // AdminNosqlGetRequest — Retrieves the NoSQL database for the extend app
    // GET /csm/v2/admin/namespaces/{namespace}/apps/{app}/nosql/databases
    public class AdminNosqlGetRequest
    {
        // Required
        public string App { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminNosqlGetRequest(string app)
        {
            App = app;
        }
    }

    // AdminNosqlCreateRequest — Creates NoSQL Database for Extend App
    // POST /csm/v2/admin/namespaces/{namespace}/apps/{app}/nosql/databases
    public class AdminNosqlCreateRequest
    {
        // Required
        public string App { get; }
        public CsmModels.ApimodelCreateNoSQLAppDatabaseRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminNosqlCreateRequest(string app, CsmModels.ApimodelCreateNoSQLAppDatabaseRequest body)
        {
            App = app;
            Body = body;
        }
    }

    // AdminNosqlDeleteRequest — Deletes NoSQL Database for Extend App
    // DELETE /csm/v2/admin/namespaces/{namespace}/apps/{app}/nosql/databases
    public class AdminNosqlDeleteRequest
    {
        // Required
        public string App { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminNosqlDeleteRequest(string app)
        {
            App = app;
        }
    }

    // AdminNosqlGetClusterRequest — Retrieves NoSQL cluster information
    // GET /csm/v2/admin/namespaces/{namespace}/nosql/clusters
    public class AdminNosqlGetClusterRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminNosqlGetClusterRequest()
        {
        }
    }

    // AdminNosqlUpdateClusterRequest — Updates the NoSQL cluster configuration
    // PUT /csm/v2/admin/namespaces/{namespace}/nosql/clusters
    public class AdminNosqlUpdateClusterRequest
    {
        // Required
        public CsmModels.NosqlresourceNoSQLResourceConfiguration Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminNosqlUpdateClusterRequest(CsmModels.NosqlresourceNoSQLResourceConfiguration body)
        {
            Body = body;
        }
    }

    // AdminNosqlCreateClusterRequest — Creates NoSQL Cluster
    // POST /csm/v2/admin/namespaces/{namespace}/nosql/clusters
    public class AdminNosqlCreateClusterRequest
    {
        // Required
        public CsmModels.NosqlresourceNoSQLResourceConfiguration Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminNosqlCreateClusterRequest(CsmModels.NosqlresourceNoSQLResourceConfiguration body)
        {
            Body = body;
        }
    }

    // AdminNosqlDeleteClusterRequest — Deletes the NoSQL cluster
    // DELETE /csm/v2/admin/namespaces/{namespace}/nosql/clusters
    public class AdminNosqlDeleteClusterRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminNosqlDeleteClusterRequest()
        {
        }
    }

    // AdminNosqlStartClusterRequest — Starts the NoSQL cluster
    // PUT /csm/v2/admin/namespaces/{namespace}/nosql/clusters/start
    public class AdminNosqlStartClusterRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminNosqlStartClusterRequest()
        {
        }
    }

    // AdminNosqlStopClusterRequest — Stops the NoSQL cluster
    // PUT /csm/v2/admin/namespaces/{namespace}/nosql/clusters/stop
    public class AdminNosqlStopClusterRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminNosqlStopClusterRequest()
        {
        }
    }

    // AdminNosqlGetAccessTunnelRequest — Retrieves the NoSQL access tunnel information
    // GET /csm/v2/admin/namespaces/{namespace}/nosql/tunnels
    public class AdminNosqlGetAccessTunnelRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminNosqlGetAccessTunnelRequest()
        {
        }
    }

    // AdminNosqlListAppsRequest — Lists extend apps using the NoSQL cluster
    // GET /csm/v2/admin/namespaces/{studioName}/nosql/{resourceId}/apps
    public class AdminNosqlListAppsRequest
    {
        // Required
        public string ResourceId { get; }
        public string StudioName { get; }

        // Optional
        public string Namespace { get; set; }
        public string AppName { get; set; }
        public string GameNamespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminNosqlListAppsRequest(string resourceId, string studioName)
        {
            ResourceId = resourceId;
            StudioName = studioName;
        }
    }


    // AdminNosqlResource — admin-scoped nosql operations.
    public class AdminNosqlResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminNosqlResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Creates a NoSQL database credential for an Extend app</summary>
        /// <remarks>
        /// <para>Creates a new database credential for the given Extend app, soft-deleting the previous credential.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:EXTEND:NOSQL:DATABASECREDENTIALS [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // CreateCredentials — Creates a NoSQL database credential for an Extend app
        // POST /csm/v2/admin/namespaces/{namespace}/apps/{app}/nosql/credentials
        public async Task<CsmModels.ApimodelNoSQLDatabaseCredentialResponse> CreateCredentialsAsync(
            AdminNosqlCreateCredentialsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/csm/v2/admin/namespaces/{namespace}/apps/{app}/nosql/credentials")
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

            return JsonConvert.DeserializeObject<CsmModels.ApimodelNoSQLDatabaseCredentialResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves the NoSQL database for the extend app</summary>
        /// <remarks>
        /// <para>Returns NoSQL database details for the given extend app and game namespace. The `resourceStatus` field indicates the current cluster state: `available` (accessible), `creating` (provisioning), `updating` (applying changes), `starting` (resuming), `stopping` (becoming inaccessible), `stopped` (inaccessible), `deleting` (removal in progress), `maintenance` (under maintenance), `failed` (error state), or `unknown`.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:EXTEND:NOSQL:DATABASES [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves the NoSQL database for the extend app
        // GET /csm/v2/admin/namespaces/{namespace}/apps/{app}/nosql/databases
        public async Task<CsmModels.ApimodelNoSQLDatabaseResponse> GetAsync(
            AdminNosqlGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/csm/v2/admin/namespaces/{namespace}/apps/{app}/nosql/databases")
                .WithPathParam("app", req.App)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelNoSQLDatabaseResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates NoSQL Database for Extend App</summary>
        /// <remarks>
        /// <para>Creates a NoSQL database and its credentials for the given extend app, provisioning it in the shared NoSQL cluster.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:EXTEND:NOSQL:DATABASES [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates NoSQL Database for Extend App
        // POST /csm/v2/admin/namespaces/{namespace}/apps/{app}/nosql/databases
        public async Task<CsmModels.ApimodelNoSQLDatabaseResponse> CreateAsync(
            AdminNosqlCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/csm/v2/admin/namespaces/{namespace}/apps/{app}/nosql/databases")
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

            return JsonConvert.DeserializeObject<CsmModels.ApimodelNoSQLDatabaseResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes NoSQL Database for Extend App</summary>
        /// <remarks>
        /// <para>Deletes the NoSQL database and its credentials for the given extend app, removing it from the provisioned NoSQL cluster.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:EXTEND:NOSQL:DATABASES [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes NoSQL Database for Extend App
        // DELETE /csm/v2/admin/namespaces/{namespace}/apps/{app}/nosql/databases
        public async Task<CsmModels.ApimodelNoSQLDatabaseDeleteResponse> DeleteAsync(
            AdminNosqlDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/csm/v2/admin/namespaces/{namespace}/apps/{app}/nosql/databases")
                .WithPathParam("app", req.App)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelNoSQLDatabaseDeleteResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves NoSQL cluster information</summary>
        /// <remarks>
        /// <para>Returns NoSQL cluster details for the studio namespace. The `status` field indicates the current cluster state: `available`, `creating`, `updating`, `starting`, `stopping`, `stopped`, `deleting`, `maintenance`, `failed`, or `unknown`.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:EXTEND:NOSQL:CLUSTERS [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetCluster — Retrieves NoSQL cluster information
        // GET /csm/v2/admin/namespaces/{namespace}/nosql/clusters
        public async Task<CsmModels.ApimodelNoSQLResourceResponse> GetClusterAsync(
            AdminNosqlGetClusterRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/csm/v2/admin/namespaces/{namespace}/nosql/clusters")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelNoSQLResourceResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the NoSQL cluster configuration</summary>
        /// <remarks>
        /// <para>Required permission : `ADMIN:NAMESPACE:{namespace}:EXTEND:NOSQL:CLUSTERS [UPDATE]`</para>
        /// <para>Update NoSQL cluster configurations such as min/max DCU (Database Capacity Units) for the NoSQL cluster in the given studio/publisher namespace.</para>
        /// <para>The cluster must be in an available state to allow configuration updates.</para>
        /// <para>Configuration update process may take some time to complete, you can check the updated status from the `status` field of the resource response.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateCluster — Updates the NoSQL cluster configuration
        // PUT /csm/v2/admin/namespaces/{namespace}/nosql/clusters
        public async Task<CsmModels.ApimodelNoSQLResourceResponse> UpdateClusterAsync(
            AdminNosqlUpdateClusterRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/csm/v2/admin/namespaces/{namespace}/nosql/clusters")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelNoSQLResourceResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates NoSQL Cluster</summary>
        /// <remarks>
        /// <para>Provisions a NoSQL database cluster for use by extend apps in the studio. Only one cluster can be created per studio namespace. The provisioning runs asynchronously; check the `status` field for current state.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:EXTEND:NOSQL:CLUSTERS [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // CreateCluster — Creates NoSQL Cluster
        // POST /csm/v2/admin/namespaces/{namespace}/nosql/clusters
        public async Task<CsmModels.ApimodelNoSQLResourceResponse> CreateClusterAsync(
            AdminNosqlCreateClusterRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/csm/v2/admin/namespaces/{namespace}/nosql/clusters")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelNoSQLResourceResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes the NoSQL cluster</summary>
        /// <remarks>
        /// <para>Required permission : `ADMIN:NAMESPACE:{namespace}:EXTEND:NOSQL:CLUSTERS [DELETE]`</para>
        /// <para>You can only delete the cluster when its status is "available".</para>
        /// <para>Deleting the cluster will:</para>
        /// <para>- Remove NoSQL integration.</para>
        /// <para>- Remove all the data from the NoSQL</para>
        /// <para>- Remove all the credentials, including the Extend App’s credentials.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // DeleteCluster — Deletes the NoSQL cluster
        // DELETE /csm/v2/admin/namespaces/{namespace}/nosql/clusters
        public async Task<CsmModels.ApimodelDeleteNoSQLResourceResponse> DeleteClusterAsync(
            AdminNosqlDeleteClusterRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/csm/v2/admin/namespaces/{namespace}/nosql/clusters")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelDeleteNoSQLResourceResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Starts the NoSQL cluster</summary>
        /// <remarks>
        /// <para>Required permission : `ADMIN:NAMESPACE:{namespace}:EXTEND:NOSQL:CLUSTERS [UPDATE]`</para>
        /// <para>Start NoSQL cluster.</para>
        /// <para>You can only start the cluster when its status is "stopped".</para>
        /// <para>Cluster starting process may take some time to complete.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // StartCluster — Starts the NoSQL cluster
        // PUT /csm/v2/admin/namespaces/{namespace}/nosql/clusters/start
        public async Task StartClusterAsync(
            AdminNosqlStartClusterRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/csm/v2/admin/namespaces/{namespace}/nosql/clusters/start")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Stops the NoSQL cluster</summary>
        /// <remarks>
        /// <para>Required permission : `ADMIN:NAMESPACE:{namespace}:EXTEND:NOSQL:CLUSTERS [UPDATE]`</para>
        /// <para>Stop NoSQL cluster.</para>
        /// <para>You can only start the cluster when its status is "available".</para>
        /// <para>Cluster stopping process may take some time to complete.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // StopCluster — Stops the NoSQL cluster
        // PUT /csm/v2/admin/namespaces/{namespace}/nosql/clusters/stop
        public async Task StopClusterAsync(
            AdminNosqlStopClusterRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/csm/v2/admin/namespaces/{namespace}/nosql/clusters/stop")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves the NoSQL access tunnel information</summary>
        /// <remarks>
        /// <para>Returns the NoSQL access tunnel information for a specified game namespace</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:EXTEND:NOSQL:TUNNELS [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetAccessTunnel — Retrieves the NoSQL access tunnel information
        // GET /csm/v2/admin/namespaces/{namespace}/nosql/tunnels
        public async Task<CsmModels.ApimodelTunnelInfoResponse> GetAccessTunnelAsync(
            AdminNosqlGetAccessTunnelRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/csm/v2/admin/namespaces/{namespace}/nosql/tunnels")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelTunnelInfoResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists extend apps using the NoSQL cluster</summary>
        /// <remarks>
        /// <para>Lists extend apps using the NoSQL cluster in the given studio namespace. Supports offset/limit pagination.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:EXTEND:NOSQL:CLUSTERS [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>resourceId: Unique identifier of the NoSQL cluster resource.</description></item>
        /// <item><description>studioName: Studio name</description></item>
        /// <item><description>appName: Filter by app name.</description></item>
        /// <item><description>gameNamespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListApps — Lists extend apps using the NoSQL cluster
        // GET /csm/v2/admin/namespaces/{studioName}/nosql/{resourceId}/apps
        public async Task<CsmModels.ApimodelNoSQLAppListResponse> ListAppsAsync(
            AdminNosqlListAppsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/csm/v2/admin/namespaces/{studioName}/nosql/{resourceId}/apps")
                .WithPathParam("resourceId", req.ResourceId)
                .WithPathParam("studioName", req.StudioName)
                .WithBearerToken(ct)
                .WithQueryParamOptional("appName", req.AppName)
                .WithQueryParamOptional("gameNamespace", req.GameNamespace)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelNoSQLAppListResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}