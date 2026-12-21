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
using ReportingModels = AccelByte.SDK.Services.Reporting.Models;

namespace AccelByte.SDK.Services.Reporting
{





    // AdminConfigGetRequest — Retrieves the reporting configuration for a namespace
    // GET /reporting/v1/admin/namespaces/{namespace}/configurations
    public class AdminConfigGetRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string Category { get; set; }

        public AdminConfigGetRequest()
        {
        }
    }

    // AdminConfigUpsertRequest — Creates or updates the reporting configuration for a namespace
    // POST /reporting/v1/admin/namespaces/{namespace}/configurations
    public class AdminConfigUpsertRequest
    {
        // Required
        public ReportingModels.RestapiReportingLimit Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminConfigUpsertRequest(ReportingModels.RestapiReportingLimit body)
        {
            Body = body;
        }
    }


    // AdminConfigResource — admin-scoped config operations.
    public class AdminConfigResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminConfigResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves the reporting configuration for a namespace</summary>
        /// <remarks>
        /// <para>Retrieves the reporting rate-limit configuration for the namespace. Time intervals use nanoseconds. Without a configuration, the response returns service default values.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:REPORTINGCONFIG [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>category: Configuration category flag. 			set this to 'all' to retrieve all category configurations 			set this to 'extension' to retrieve [EXTENSION] category configurations 			leave it blank to retrieve core categories [UGC,USER,CHAT] configurations</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves the reporting configuration for a namespace
        // GET /reporting/v1/admin/namespaces/{namespace}/configurations
        public async Task<ReportingModels.RestapiConfigResponse> GetAsync(
            AdminConfigGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/reporting/v1/admin/namespaces/{namespace}/configurations")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("category", req.Category)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ReportingModels.RestapiConfigResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates or updates the reporting configuration for a namespace</summary>
        /// <remarks>
        /// <para>Creates or updates the reporting rate-limit configuration for the namespace. Time intervals use nanoseconds.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:REPORTINGCONFIG [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Upsert — Creates or updates the reporting configuration for a namespace
        // POST /reporting/v1/admin/namespaces/{namespace}/configurations
        public async Task<ReportingModels.RestapiConfigResponse> UpsertAsync(
            AdminConfigUpsertRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/reporting/v1/admin/namespaces/{namespace}/configurations")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ReportingModels.RestapiConfigResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}