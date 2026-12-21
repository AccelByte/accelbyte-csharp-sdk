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





    // AdminSecurityAssessmentListRequest — Lists security assessment requests for Extend apps in a game namespace
    // GET /csm/v1/admin/namespaces/{namespace}/pentestings
    public class AdminSecurityAssessmentListRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminSecurityAssessmentListRequest()
        {
        }
    }

    // AdminSecurityAssessmentCreateRequest — Creates a new security assessment request for an Extend app
    // POST /csm/v1/admin/namespaces/{namespace}/pentestings
    public class AdminSecurityAssessmentCreateRequest
    {
        // Required
        public CsmModels.ApimodelCreatePentestRequestBody Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminSecurityAssessmentCreateRequest(CsmModels.ApimodelCreatePentestRequestBody body)
        {
            Body = body;
        }
    }

    // AdminSecurityAssessmentGetAppEndpointsRequest — Gets the testable endpoints and required permissions for a Service Extension app
    // GET /csm/v1/admin/namespaces/{namespace}/pentestings/apps/{appName}/endpoints
    public class AdminSecurityAssessmentGetAppEndpointsRequest
    {
        // Required
        public string AppName { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminSecurityAssessmentGetAppEndpointsRequest(string appName)
        {
            AppName = appName;
        }
    }

    // AdminSecurityAssessmentGetReportRequest — Downloads a completed security assessment report
    // GET /csm/v1/admin/namespaces/{namespace}/pentestings/{engagementId}/report
    public class AdminSecurityAssessmentGetReportRequest
    {
        // Required
        public string EngagementId { get; }

        // Optional
        public string Namespace { get; set; }
        public string Format { get; set; }

        public AdminSecurityAssessmentGetReportRequest(string engagementId)
        {
            EngagementId = engagementId;
        }
    }


    // AdminSecurityAssessmentResource — admin-scoped security-assessment operations.
    public class AdminSecurityAssessmentResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminSecurityAssessmentResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists security assessment requests for Extend apps in a game namespace</summary>
        /// <remarks>
        /// <para>Required permission : &amp;lt;code&amp;gt;ADMIN:NAMESPACE:{namespace}:EXTEND:SECURITYASSESSMENT [READ]&amp;lt;/code&amp;gt;</para>
        /// <para>Lists security assessment requests submitted for Extend Apps in this game namespace. This is a live</para>
        /// <para>proxy over ASA&amp;#39;s engagement list -- status and findings always reflect ASA&amp;#39;s current state.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game Namespace</description></item>
        /// </list>
        /// </remarks>
        // List — Lists security assessment requests for Extend apps in a game namespace
        // GET /csm/v1/admin/namespaces/{namespace}/pentestings
        public async Task<CsmModels.ApimodelPentestingListResponse> ListAsync(
            AdminSecurityAssessmentListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/csm/v1/admin/namespaces/{namespace}/pentestings")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelPentestingListResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a new security assessment request for an Extend app</summary>
        /// <remarks>
        /// <para>Required permission : &amp;lt;code&amp;gt;ADMIN:NAMESPACE:{namespace}:EXTEND:SECURITYASSESSMENT [CREATE]&amp;lt;/code&amp;gt;</para>
        /// <para>Requests a security assessment engagement for an existing, running Extend App. CSM prepares</para>
        /// <para>dedicated IAM test credentials and submits the engagement to ASA (AGS Security Agent)</para>
        /// <para>synchronously; only one active engagement per app is allowed at a time.</para>
        /// <para>Rejected with &amp;lt;code&amp;gt;409 Conflict&amp;lt;/code&amp;gt; when another security assessment session is already active</para>
        /// <para>for this app. Rejected with &amp;lt;code&amp;gt;400 Bad Request&amp;lt;/code&amp;gt; when the app is not running, a</para>
        /// <para>submitted endpoint is not present in the app&amp;#39;s OpenAPI spec, or a submitted/discovered</para>
        /// <para>endpoint permission is invalid.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game Namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a new security assessment request for an Extend app
        // POST /csm/v1/admin/namespaces/{namespace}/pentestings
        public async Task<CsmModels.DomainEngagement> CreateAsync(
            AdminSecurityAssessmentCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/csm/v1/admin/namespaces/{namespace}/pentestings")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.DomainEngagement>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Gets the testable endpoints and required permissions for a Service Extension app</summary>
        /// <remarks>
        /// <para>Required permission : &amp;lt;code&amp;gt;ADMIN:NAMESPACE:{namespace}:EXTEND:APP [READ]&amp;lt;/code&amp;gt;</para>
        /// <para>Returns the endpoint list of a Service Extension app&amp;#39;s exposed API, with each endpoint&amp;#39;s required</para>
        /// <para>permission auto-discovered from the app&amp;#39;s OpenAPI spec (x-required-permission) or, as a fallback,</para>
        /// <para>gRPC server reflection. Used to populate the security assessment request form.</para>
        /// <para>Rejected with &amp;lt;code&amp;gt;404 Not Found&amp;lt;/code&amp;gt; when the app doesn&amp;#39;t exist in this namespace. When</para>
        /// <para>the app is not running, or has no reachable OpenAPI spec, discovery is skipped and this</para>
        /// <para>still returns &amp;lt;code&amp;gt;200 OK&amp;lt;/code&amp;gt;, with isAppRunning/hasAPISpec reflecting that state rather</para>
        /// <para>than erroring.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>appName: App Name. Expected format: (^[A-Za-z](?:[A-Za-z0-9\-]*[A-Za-z0-9])?$)</description></item>
        /// <item><description>namespace: Game Namespace</description></item>
        /// </list>
        /// </remarks>
        // GetAppEndpoints — Gets the testable endpoints and required permissions for a Service Extension app
        // GET /csm/v1/admin/namespaces/{namespace}/pentestings/apps/{appName}/endpoints
        public async Task<CsmModels.DomainEndpointInfoResult> GetAppEndpointsAsync(
            AdminSecurityAssessmentGetAppEndpointsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/csm/v1/admin/namespaces/{namespace}/pentestings/apps/{appName}/endpoints")
                .WithPathParam("appName", req.AppName)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.DomainEndpointInfoResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Downloads a completed security assessment report</summary>
        /// <remarks>
        /// <para>Required permission : &amp;lt;code&amp;gt;ADMIN:NAMESPACE:{namespace}:EXTEND:SECURITYASSESSMENT [READ]&amp;lt;/code&amp;gt;</para>
        /// <para>Returns a pre-signed URL (1 hour expiry) to download the completed security assessment report, as</para>
        /// <para>PDF or Markdown depending on the &amp;#34;format&amp;#34; query parameter (&amp;#34;pdf&amp;#34; by default, or &amp;#34;md&amp;#34;).</para>
        /// <para>Rejected with &amp;lt;code&amp;gt;400 Bad Request&amp;lt;/code&amp;gt; for an unsupported &amp;#34;format&amp;#34; value, and</para>
        /// <para>&amp;lt;code&amp;gt;404 Not Found&amp;lt;/code&amp;gt; when the engagement doesn&amp;#39;t exist or doesn&amp;#39;t belong to the</para>
        /// <para>caller&amp;#39;s namespace/studio. The report is only available once the engagement&amp;#39;s status is</para>
        /// <para>COMPLETED.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>engagementId: Numeric engagement ID, as returned by the create or list endpoints. Expected format: digits only, e.g. "12345"</description></item>
        /// <item><description>namespace: Game Namespace</description></item>
        /// <item><description>format: Report file format: 'pdf' (default) or 'md' for Markdown</description></item>
        /// </list>
        /// </remarks>
        // GetReport — Downloads a completed security assessment report
        // GET /csm/v1/admin/namespaces/{namespace}/pentestings/{engagementId}/report
        public async Task<CsmModels.ApimodelReportResponse> GetReportAsync(
            AdminSecurityAssessmentGetReportRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/csm/v1/admin/namespaces/{namespace}/pentestings/{engagementId}/report")
                .WithPathParam("engagementId", req.EngagementId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("format", req.Format)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelReportResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}