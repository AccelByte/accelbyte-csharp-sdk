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





    // AdminDeploymentsCreateRequest — Create new deployment for an extend app (v5)
    // POST /csm/v5/admin/namespaces/{namespace}/apps/{app}/deployments
    public class AdminDeploymentsCreateRequest
    {
        // Required
        public string App { get; }
        public CsmModels.ApimodelCreateDeploymentV5Request Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminDeploymentsCreateRequest(string app, CsmModels.ApimodelCreateDeploymentV5Request body)
        {
            App = app;
            Body = body;
        }
    }

    // AdminDeploymentsListRequest — Fetches the list of deployments (v5)
    // POST /csm/v5/admin/namespaces/{namespace}/deployments
    public class AdminDeploymentsListRequest
    {
        // Required
        public CsmModels.ApimodelListDeploymentsV5Request Body { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminDeploymentsListRequest(CsmModels.ApimodelListDeploymentsV5Request body)
        {
            Body = body;
        }
    }

    // AdminDeploymentsGetRequest — Get deployment by deployment ID (v5)
    // GET /csm/v5/admin/namespaces/{namespace}/deployments/{deploymentId}
    public class AdminDeploymentsGetRequest
    {
        // Required
        public string DeploymentId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminDeploymentsGetRequest(string deploymentId)
        {
            DeploymentId = deploymentId;
        }
    }

    // AdminDeploymentsDeleteRequest — Delete deployment by deployment ID (v5)
    // DELETE /csm/v5/admin/namespaces/{namespace}/deployments/{deploymentId}
    public class AdminDeploymentsDeleteRequest
    {
        // Required
        public string DeploymentId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminDeploymentsDeleteRequest(string deploymentId)
        {
            DeploymentId = deploymentId;
        }
    }


    // AdminDeploymentsResource — admin-scoped deployments operations.
    public class AdminDeploymentsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminDeploymentsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Create new deployment for an extend app (v5)</summary>
        /// <remarks>
        /// <para>Required permission : &amp;lt;code&amp;gt;ADMIN:NAMESPACE:{namespace}:EXTEND:DEPLOYMENT [CREATE]&amp;lt;/code&amp;gt;</para>
        /// <para>Creates a new deployment for the given app + game namespace using the</para>
        /// <para>specified imageTag. The image tag MUST already exist in the app&amp;#39;s ECR</para>
        /// <para>repository.</para>
        /// <para>Async behavior: the helm release install + status polling happen via</para>
        /// <para>the saga workflow &amp;#34;csmv5_createDeployment&amp;#34;. v5 does NOT enqueue the v2-era Redis worker</para>
        /// <para>message — both endpoints coexist; pick one per client.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Create new deployment for an extend app (v5)
        // POST /csm/v5/admin/namespaces/{namespace}/apps/{app}/deployments
        public async Task<CsmModels.ApimodelCreateDeploymentV5Response> CreateAsync(
            AdminDeploymentsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/csm/v5/admin/namespaces/{namespace}/apps/{app}/deployments")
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

            return JsonConvert.DeserializeObject<CsmModels.ApimodelCreateDeploymentV5Response>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Fetches the list of deployments (v5)</summary>
        /// <remarks>
        /// <para>Required permission : &amp;lt;code&amp;gt;ADMIN:NAMESPACE:{namespace}:EXTEND:DEPLOYMENT [READ]&amp;lt;/code&amp;gt;</para>
        /// <para>Filters the list of deployments for the given namespace.</para>
        /// <para>Request body: appIds, deploymentIds, statuses</para>
        /// <para>(deployment-in-progress, deployment-failed, deployment-timeout,</para>
        /// <para>deployment-running, deployment-down).</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Limit</description></item>
        /// <item><description>offset: Offset</description></item>
        /// </list>
        /// </remarks>
        // List — Fetches the list of deployments (v5)
        // POST /csm/v5/admin/namespaces/{namespace}/deployments
        public async Task<CsmModels.ApimodelListDeploymentsV5Response> ListAsync(
            AdminDeploymentsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/csm/v5/admin/namespaces/{namespace}/deployments")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelListDeploymentsV5Response>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Get deployment by deployment ID (v5)</summary>
        /// <remarks>
        /// <para>Required permission : &amp;lt;code&amp;gt;ADMIN:NAMESPACE:{namespace}:EXTEND:DEPLOYMENT [READ]&amp;lt;/code&amp;gt;</para>
        /// <para>Get deployment information by the given deploymentID.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>deploymentId: Deployment ID</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Get deployment by deployment ID (v5)
        // GET /csm/v5/admin/namespaces/{namespace}/deployments/{deploymentId}
        public async Task<CsmModels.ApimodelDeploymentV5DataItem> GetAsync(
            AdminDeploymentsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/csm/v5/admin/namespaces/{namespace}/deployments/{deploymentId}")
                .WithPathParam("deploymentId", req.DeploymentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelDeploymentV5DataItem>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Delete deployment by deployment ID (v5)</summary>
        /// <remarks>
        /// <para>Required permission : &amp;lt;code&amp;gt;ADMIN:NAMESPACE:{namespace}:EXTEND:DEPLOYMENT [DELETE]&amp;lt;/code&amp;gt;</para>
        /// <para>Deletes the helm release for the deployment in the cluster,</para>
        /// <para>removes the stored release manifest, and deletes the deployment</para>
        /// <para>record. Deployments in deployment-in-progress state cannot be</para>
        /// <para>deleted (400).</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>deploymentId: Deployment ID</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Delete — Delete deployment by deployment ID (v5)
        // DELETE /csm/v5/admin/namespaces/{namespace}/deployments/{deploymentId}
        public async Task DeleteAsync(
            AdminDeploymentsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/csm/v5/admin/namespaces/{namespace}/deployments/{deploymentId}")
                .WithPathParam("deploymentId", req.DeploymentId)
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