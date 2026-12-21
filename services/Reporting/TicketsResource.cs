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





    // AdminTicketsListRequest — Lists report tickets for a namespace
    // GET /reporting/v1/admin/namespaces/{namespace}/tickets
    public class AdminTicketsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string Category { get; set; }
        public string ExtensionCategory { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string Order { get; set; }
        public string ReportedUserId { get; set; }
        public string SortBy { get; set; }
        public string Status { get; set; }

        public AdminTicketsListRequest()
        {
        }
    }

    // AdminTicketsGetStatisticsRequest — Retrieves ticket statistics
    // GET /reporting/v1/admin/namespaces/{namespace}/tickets/statistic
    public class AdminTicketsGetStatisticsRequest
    {
        // Required
        public string Category { get; }

        // Optional
        public string Namespace { get; set; }
        public string ExtensionCategory { get; set; }

        public AdminTicketsGetStatisticsRequest(string category)
        {
            Category = category;
        }
    }

    // AdminTicketsGetRequest — Retrieves a single report ticket
    // GET /reporting/v1/admin/namespaces/{namespace}/tickets/{ticketId}
    public class AdminTicketsGetRequest
    {
        // Required
        public string TicketId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTicketsGetRequest(string ticketId)
        {
            TicketId = ticketId;
        }
    }

    // AdminTicketsDeleteRequest — Deletes a report ticket
    // DELETE /reporting/v1/admin/namespaces/{namespace}/tickets/{ticketId}
    public class AdminTicketsDeleteRequest
    {
        // Required
        public string TicketId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTicketsDeleteRequest(string ticketId)
        {
            TicketId = ticketId;
        }
    }

    // AdminTicketsListReportsRequest — Lists reports for a ticket
    // GET /reporting/v1/admin/namespaces/{namespace}/tickets/{ticketId}/reports
    public class AdminTicketsListReportsRequest
    {
        // Required
        public string TicketId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminTicketsListReportsRequest(string ticketId)
        {
            TicketId = ticketId;
        }
    }

    // AdminTicketsUpdateResolutionRequest — Updates a ticket's resolution status
    // POST /reporting/v1/admin/namespaces/{namespace}/tickets/{ticketId}/resolutions
    public class AdminTicketsUpdateResolutionRequest
    {
        // Required
        public string TicketId { get; }
        public ReportingModels.RestapiUpdateTicketResolutionsRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTicketsUpdateResolutionRequest(string ticketId, ReportingModels.RestapiUpdateTicketResolutionsRequest body)
        {
            TicketId = ticketId;
            Body = body;
        }
    }


    // AdminTicketsResource — admin-scoped tickets operations.
    public class AdminTicketsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminTicketsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists report tickets for a namespace</summary>
        /// <remarks>
        /// <para>Lists report tickets for a namespace with offset/limit pagination. Supports sorting by createdAt, reportsCount, or status.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:TICKET [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>category: Filter tickets by category</description></item>
        /// <item><description>extensionCategory: Filter tickets by extension category</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>order: Sort order for results. Valid values: asc or desc. Defaults to desc.</description></item>
        /// <item><description>reportedUserId: Filter reports by reportedUserId</description></item>
        /// <item><description>sortBy: Sort key for results. Valid values: createdAt, reportsCount, status. Defaults to createdAt.</description></item>
        /// <item><description>status: Filter tickets by status. Valid values: OPEN, AUTO_MODERATED, CLOSED.</description></item>
        /// </list>
        /// </remarks>
        // List — Lists report tickets for a namespace
        // GET /reporting/v1/admin/namespaces/{namespace}/tickets
        public async Task<ReportingModels.RestapiTicketListResponse> ListAsync(
            AdminTicketsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/reporting/v1/admin/namespaces/{namespace}/tickets")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("category", req.Category)
                .WithQueryParamOptional("extensionCategory", req.ExtensionCategory)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("order", req.Order)
                .WithQueryParamOptional("reportedUserId", req.ReportedUserId)
                .WithQueryParamOptional("sortBy", req.SortBy)
                .WithQueryParamOptional("status", req.Status)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ReportingModels.RestapiTicketListResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves ticket statistics</summary>
        /// <remarks>
        /// <para>Retrieves ticket statistics for the namespace, filterable by category and extension category.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:TICKET [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>extensionCategory: Filter statistic by extension category</description></item>
        /// <item><description>category: Filter statistic by category</description></item>
        /// </list>
        /// </remarks>
        // GetStatistics — Retrieves ticket statistics
        // GET /reporting/v1/admin/namespaces/{namespace}/tickets/statistic
        public async Task<ReportingModels.RestapiTicketStatisticResponse> GetStatisticsAsync(
            AdminTicketsGetStatisticsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/reporting/v1/admin/namespaces/{namespace}/tickets/statistic")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("category", req.Category)
                .WithQueryParamOptional("extensionCategory", req.ExtensionCategory)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ReportingModels.RestapiTicketStatisticResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a single report ticket</summary>
        /// <remarks>
        /// <para>Retrieves the ticket details for the specified ticket ID.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:TICKET [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>ticketId: Ticket ID.</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a single report ticket
        // GET /reporting/v1/admin/namespaces/{namespace}/tickets/{ticketId}
        public async Task<ReportingModels.RestapiTicketResponse> GetAsync(
            AdminTicketsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/reporting/v1/admin/namespaces/{namespace}/tickets/{ticketId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("ticketId", req.TicketId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ReportingModels.RestapiTicketResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a report ticket</summary>
        /// <remarks>
        /// <para>Deletes the ticket and all its associated reports.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:TICKET [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>ticketId: Ticket ID.</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a report ticket
        // DELETE /reporting/v1/admin/namespaces/{namespace}/tickets/{ticketId}
        public async Task DeleteAsync(
            AdminTicketsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/reporting/v1/admin/namespaces/{namespace}/tickets/{ticketId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("ticketId", req.TicketId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Lists reports for a ticket</summary>
        /// <remarks>
        /// <para>Lists reports for the specified ticket, ordered by createdAt descending. Supports offset/limit pagination.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:TICKET [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>ticketId: Ticket ID.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListReports — Lists reports for a ticket
        // GET /reporting/v1/admin/namespaces/{namespace}/tickets/{ticketId}/reports
        public async Task<ReportingModels.RestapiReportListResponse> ListReportsAsync(
            AdminTicketsListReportsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/reporting/v1/admin/namespaces/{namespace}/tickets/{ticketId}/reports")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("ticketId", req.TicketId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ReportingModels.RestapiReportListResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a ticket's resolution status</summary>
        /// <remarks>
        /// <para>Updates the resolution status of the specified ticket to OPEN or CLOSED. You must include notes.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:TICKET [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>ticketId: Ticket ID.</description></item>
        /// </list>
        /// </remarks>
        // UpdateResolution — Updates a ticket's resolution status
        // POST /reporting/v1/admin/namespaces/{namespace}/tickets/{ticketId}/resolutions
        public async Task<ReportingModels.RestapiTicketResponse> UpdateResolutionAsync(
            AdminTicketsUpdateResolutionRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/reporting/v1/admin/namespaces/{namespace}/tickets/{ticketId}/resolutions")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("ticketId", req.TicketId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ReportingModels.RestapiTicketResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}