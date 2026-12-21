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





    // AdminSqlCreateCredentialsRequest — Creates a SQL database credential for an Extend app
    // POST /csm/v2/admin/namespaces/{namespace}/apps/{app}/sql/credentials
    public class AdminSqlCreateCredentialsRequest
    {
        // Required
        public string App { get; }
        public CsmModels.ApimodelCreateSQLDatabaseCredentialRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminSqlCreateCredentialsRequest(string app, CsmModels.ApimodelCreateSQLDatabaseCredentialRequest body)
        {
            App = app;
            Body = body;
        }
    }

    // AdminSqlGetRequest — Retrieves the SQL database for an Extend app
    // GET /csm/v2/admin/namespaces/{namespace}/apps/{app}/sql/databases
    public class AdminSqlGetRequest
    {
        // Required
        public string App { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminSqlGetRequest(string app)
        {
            App = app;
        }
    }

    // AdminSqlCreateRequest — Creates SQL Database for Extend App
    // POST /csm/v2/admin/namespaces/{namespace}/apps/{app}/sql/databases
    public class AdminSqlCreateRequest
    {
        // Required
        public string App { get; }
        public CsmModels.ApimodelCreateSQLAppDatabaseRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminSqlCreateRequest(string app, CsmModels.ApimodelCreateSQLAppDatabaseRequest body)
        {
            App = app;
            Body = body;
        }
    }

    // AdminSqlDeleteRequest — Deletes SQL Database for Extend App
    // DELETE /csm/v2/admin/namespaces/{namespace}/apps/{app}/sql/databases
    public class AdminSqlDeleteRequest
    {
        // Required
        public string App { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminSqlDeleteRequest(string app)
        {
            App = app;
        }
    }

    // AdminSqlGetClusterRequest — Retrieves SQL cluster information
    // GET /csm/v2/admin/namespaces/{namespace}/sql/clusters
    public class AdminSqlGetClusterRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminSqlGetClusterRequest()
        {
        }
    }

    // AdminSqlUpdateClusterRequest — Updates SQL cluster configuration
    // PUT /csm/v2/admin/namespaces/{namespace}/sql/clusters
    public class AdminSqlUpdateClusterRequest
    {
        // Required
        public CsmModels.SqlresourceSQLResourceConfiguration Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminSqlUpdateClusterRequest(CsmModels.SqlresourceSQLResourceConfiguration body)
        {
            Body = body;
        }
    }

    // AdminSqlCreateClusterRequest — Creates SQL Cluster
    // POST /csm/v2/admin/namespaces/{namespace}/sql/clusters
    public class AdminSqlCreateClusterRequest
    {
        // Required
        public CsmModels.SqlresourceSQLResourceConfiguration Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminSqlCreateClusterRequest(CsmModels.SqlresourceSQLResourceConfiguration body)
        {
            Body = body;
        }
    }

    // AdminSqlDeleteClusterRequest — Deletes the SQL cluster
    // DELETE /csm/v2/admin/namespaces/{namespace}/sql/clusters
    public class AdminSqlDeleteClusterRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminSqlDeleteClusterRequest()
        {
        }
    }

    // AdminSqlStartClusterRequest — Starts the SQL cluster
    // PUT /csm/v2/admin/namespaces/{namespace}/sql/clusters/start
    public class AdminSqlStartClusterRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminSqlStartClusterRequest()
        {
        }
    }

    // AdminSqlStopClusterRequest — Stops the SQL cluster
    // PUT /csm/v2/admin/namespaces/{namespace}/sql/clusters/stop
    public class AdminSqlStopClusterRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminSqlStopClusterRequest()
        {
        }
    }

    // AdminSqlListAppsRequest — Lists Extend apps using a SQL cluster
    // GET /csm/v2/admin/namespaces/{namespace}/sql/{resourceId}/apps
    public class AdminSqlListAppsRequest
    {
        // Required
        public string ResourceId { get; }

        // Optional
        public string Namespace { get; set; }
        public string AppName { get; set; }
        public string GameNamespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminSqlListAppsRequest(string resourceId)
        {
            ResourceId = resourceId;
        }
    }


    // AdminSqlResource — admin-scoped sql operations.
    public class AdminSqlResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminSqlResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Creates a SQL database credential for an Extend app</summary>
        /// <remarks>
        /// <para>Creates a new database credential for the customer. This will soft-delete the old credential and create a new one.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:EXTEND:SQL:DATABASECREDENTIALS [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // CreateCredentials — Creates a SQL database credential for an Extend app
        // POST /csm/v2/admin/namespaces/{namespace}/apps/{app}/sql/credentials
        public async Task<CsmModels.ApimodelSQLDatabaseCredentialResponse> CreateCredentialsAsync(
            AdminSqlCreateCredentialsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/csm/v2/admin/namespaces/{namespace}/apps/{app}/sql/credentials")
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

            return JsonConvert.DeserializeObject<CsmModels.ApimodelSQLDatabaseCredentialResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves the SQL database for an Extend app</summary>
        /// <remarks>
        /// <para>Returns information about the SQL database associated with the given Extend app.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:EXTEND:SQL:DATABASES [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves the SQL database for an Extend app
        // GET /csm/v2/admin/namespaces/{namespace}/apps/{app}/sql/databases
        public async Task<CsmModels.ApimodelSQLDatabaseResponse> GetAsync(
            AdminSqlGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/csm/v2/admin/namespaces/{namespace}/apps/{app}/sql/databases")
                .WithPathParam("app", req.App)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelSQLDatabaseResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates SQL Database for Extend App</summary>
        /// <remarks>
        /// <para>Creates a SQL database and its credentials for the given Extend app.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:EXTEND:SQL:DATABASES [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates SQL Database for Extend App
        // POST /csm/v2/admin/namespaces/{namespace}/apps/{app}/sql/databases
        public async Task<CsmModels.ApimodelSQLDatabaseResponse> CreateAsync(
            AdminSqlCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/csm/v2/admin/namespaces/{namespace}/apps/{app}/sql/databases")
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

            return JsonConvert.DeserializeObject<CsmModels.ApimodelSQLDatabaseResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes SQL Database for Extend App</summary>
        /// <remarks>
        /// <para>Deletes the SQL database and its credentials for the given Extend app.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:EXTEND:SQL:DATABASES [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes SQL Database for Extend App
        // DELETE /csm/v2/admin/namespaces/{namespace}/apps/{app}/sql/databases
        public async Task<CsmModels.ApimodelSQLDatabaseDeleteResponse> DeleteAsync(
            AdminSqlDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/csm/v2/admin/namespaces/{namespace}/apps/{app}/sql/databases")
                .WithPathParam("app", req.App)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelSQLDatabaseDeleteResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves SQL cluster information</summary>
        /// <remarks>
        /// <para>Returns information about the SQL cluster for the studio or publisher namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:EXTEND:SQL:CLUSTERS [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Studio name</description></item>
        /// </list>
        /// </remarks>
        // GetCluster — Retrieves SQL cluster information
        // GET /csm/v2/admin/namespaces/{namespace}/sql/clusters
        public async Task<CsmModels.ApimodelSQLResourceResponse> GetClusterAsync(
            AdminSqlGetClusterRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/csm/v2/admin/namespaces/{namespace}/sql/clusters")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelSQLResourceResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates SQL cluster configuration</summary>
        /// <remarks>
        /// <para>Update SQL cluster configurations such as min/max ACU (AuroraDB Capacity Units) for the SQL cluster in the given studio/publisher namespace.</para>
        /// <para>The cluster must be in an available state to allow configuration updates.</para>
        /// <para>Configuration update process may take some time to complete, you can check the updated status from the `status` field of the resource response.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:EXTEND:SQL:CLUSTERS [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Studio name</description></item>
        /// </list>
        /// </remarks>
        // UpdateCluster — Updates SQL cluster configuration
        // PUT /csm/v2/admin/namespaces/{namespace}/sql/clusters
        public async Task<CsmModels.ApimodelSQLResourceResponse> UpdateClusterAsync(
            AdminSqlUpdateClusterRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/csm/v2/admin/namespaces/{namespace}/sql/clusters")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelSQLResourceResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates SQL Cluster</summary>
        /// <remarks>
        /// <para>Provisions a SQL database cluster and its instances for use by Extend apps in the game namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:EXTEND:SQL:CLUSTERS [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Studio name</description></item>
        /// </list>
        /// </remarks>
        // CreateCluster — Creates SQL Cluster
        // POST /csm/v2/admin/namespaces/{namespace}/sql/clusters
        public async Task<CsmModels.ApimodelSQLResourceResponse> CreateClusterAsync(
            AdminSqlCreateClusterRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/csm/v2/admin/namespaces/{namespace}/sql/clusters")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelSQLResourceResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes the SQL cluster</summary>
        /// <remarks>
        /// <para>You can only delete the cluster when its status is &amp;#34;available&amp;#34;.</para>
        /// <para>Deleting the cluster will:</para>
        /// <para>- Remove SQL integration.</para>
        /// <para>- Remove all the data from the SQL</para>
        /// <para>- Remove all the credentials, including the Extend App’s credentials.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:EXTEND:SQL:CLUSTERS [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Studio name</description></item>
        /// </list>
        /// </remarks>
        // DeleteCluster — Deletes the SQL cluster
        // DELETE /csm/v2/admin/namespaces/{namespace}/sql/clusters
        public async Task<CsmModels.ApimodelDeleteSQLResourceResponse> DeleteClusterAsync(
            AdminSqlDeleteClusterRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/csm/v2/admin/namespaces/{namespace}/sql/clusters")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelDeleteSQLResourceResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Starts the SQL cluster</summary>
        /// <remarks>
        /// <para>Start SQL cluster.</para>
        /// <para>You can only start the cluster when its status is &amp;#34;stopped&amp;#34;.</para>
        /// <para>Cluster starting process may take some time to complete.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:EXTEND:SQL:CLUSTERS [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Studio name</description></item>
        /// </list>
        /// </remarks>
        // StartCluster — Starts the SQL cluster
        // PUT /csm/v2/admin/namespaces/{namespace}/sql/clusters/start
        public async Task StartClusterAsync(
            AdminSqlStartClusterRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/csm/v2/admin/namespaces/{namespace}/sql/clusters/start")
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

        /// <summary>Stops the SQL cluster</summary>
        /// <remarks>
        /// <para>Stop SQL cluster.</para>
        /// <para>You can only start the cluster when its status is &amp;#34;available&amp;#34;.</para>
        /// <para>Cluster stopping process may take some time to complete.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:EXTEND:SQL:CLUSTERS [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Studio name</description></item>
        /// </list>
        /// </remarks>
        // StopCluster — Stops the SQL cluster
        // PUT /csm/v2/admin/namespaces/{namespace}/sql/clusters/stop
        public async Task StopClusterAsync(
            AdminSqlStopClusterRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/csm/v2/admin/namespaces/{namespace}/sql/clusters/stop")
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

        /// <summary>Lists Extend apps using a SQL cluster</summary>
        /// <remarks>
        /// <para>Lists the Extend apps using a SQL database in the given namespace and SQL cluster. Results are paginated with the limit and offset parameters.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:EXTEND:SQL:CLUSTERS [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Studio name</description></item>
        /// <item><description>resourceId: Identifier of the SQL cluster whose Extend apps are listed.</description></item>
        /// <item><description>appName: Filter by app name.</description></item>
        /// <item><description>gameNamespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListApps — Lists Extend apps using a SQL cluster
        // GET /csm/v2/admin/namespaces/{namespace}/sql/{resourceId}/apps
        public async Task<CsmModels.ApimodelSQLAppListResponse> ListAppsAsync(
            AdminSqlListAppsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/csm/v2/admin/namespaces/{namespace}/sql/{resourceId}/apps")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("resourceId", req.ResourceId)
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

            return JsonConvert.DeserializeObject<CsmModels.ApimodelSQLAppListResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}