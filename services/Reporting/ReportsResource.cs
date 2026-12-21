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




    // ReportsCreateRequest — Submits a report
    // POST /reporting/v1/public/namespaces/{namespace}/reports
    public class ReportsCreateRequest
    {
        // Required
        public ReportingModels.RestapiSubmitReportRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public ReportsCreateRequest(ReportingModels.RestapiSubmitReportRequest body)
        {
            Body = body;
        }
    }


    // ReportsResource — public-scoped reports operations.
    public class ReportsResource
    {
        private readonly IAccelByteInstance _sdk;

        public ReportsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Submits a report</summary>
        /// <remarks>
        /// <para>Submit a report and will return ticket for reported object.</para>
        /// <para>The system creates a new ticket if no OPEN ticket exists for the reported object (based by `objectId` and `objectType`) in a namespace.</para>
        /// <para>User can only submit report once for each different user / object reported in the same OPEN ticket.</para>
        /// <para>Reporting the same user / object in the same OPEN ticket will return HTTP code 409 (conflict).</para>
        /// <para>Fill the 'reason' field with a 'reason title'</para>
        /// <para>Supported category: - UGC - USER - CHAT - EXTENSION</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Submits a report
        // POST /reporting/v1/public/namespaces/{namespace}/reports
        public async Task<ReportingModels.RestapiSubmitReportResponse> CreateAsync(
            ReportsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/reporting/v1/public/namespaces/{namespace}/reports")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ReportingModels.RestapiSubmitReportResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminReportsListRequest — Lists submitted reports for a namespace
    // GET /reporting/v1/admin/namespaces/{namespace}/reports
    public class AdminReportsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string Category { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string ReportedUserId { get; set; }
        public string SortBy { get; set; }

        public AdminReportsListRequest()
        {
        }
    }

    // AdminReportsCreateRequest — Submits a report as an admin
    // POST /reporting/v1/admin/namespaces/{namespace}/reports
    public class AdminReportsCreateRequest
    {
        // Required
        public ReportingModels.RestapiSubmitReportRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminReportsCreateRequest(ReportingModels.RestapiSubmitReportRequest body)
        {
            Body = body;
        }
    }


    // AdminReportsResource — admin-scoped reports operations.
    public class AdminReportsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminReportsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists submitted reports for a namespace</summary>
        /// <remarks>
        /// <para>Lists submitted reports for a namespace with offset/limit pagination. Supports sorting by createdAt or updatedAt.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:TICKET [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>category: Filter reports by category</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>reportedUserId: Filter reports by reportedUserId</description></item>
        /// <item><description>sortBy: Sort field and direction. Valid values: createdAt:asc, createdAt:desc, updatedAt:asc, updatedAt:desc. Defaults to createdAt:desc.</description></item>
        /// </list>
        /// </remarks>
        // List — Lists submitted reports for a namespace
        // GET /reporting/v1/admin/namespaces/{namespace}/reports
        public async Task<ReportingModels.RestapiReportListResponse> ListAsync(
            AdminReportsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/reporting/v1/admin/namespaces/{namespace}/reports")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("category", req.Category)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("reportedUserId", req.ReportedUserId)
                .WithQueryParamOptional("sortBy", req.SortBy)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ReportingModels.RestapiReportListResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Submits a report as an admin</summary>
        /// <remarks>
        /// <para>Submits a report for the specified user or content object and returns the associated ticket. Creates a new ticket if no open ticket exists for the reported object (matched by object ID and type) in the namespace. An admin can submit only one report per distinct user or object per open ticket; reporting the same target on the same open ticket returns a 409 conflict. Set the reason field to a reason title. Supported categories: UGC, USER, CHAT, EXTENSION.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:TICKET [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Submits a report as an admin
        // POST /reporting/v1/admin/namespaces/{namespace}/reports
        public async Task<ReportingModels.RestapiSubmitReportResponse> CreateAsync(
            AdminReportsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/reporting/v1/admin/namespaces/{namespace}/reports")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ReportingModels.RestapiSubmitReportResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}