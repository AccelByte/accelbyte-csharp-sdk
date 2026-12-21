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
using SessionHistoryModels = AccelByte.SDK.Services.SessionHistory.Models;

namespace AccelByte.SDK.Services.SessionHistory
{





    // AdminXrayTicketsCreateRequest — Creates a ticket observability record
    // POST /sessionhistory/v2/admin/namespaces/{namespace}/xray/tickets
    public class AdminXrayTicketsCreateRequest
    {
        // Required
        public SessionHistoryModels.ApimodelsXRayTicketObservabilityRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminXrayTicketsCreateRequest(SessionHistoryModels.ApimodelsXRayTicketObservabilityRequest body)
        {
            Body = body;
        }
    }

    // AdminXrayTicketsBulkCreateRequest — Creates ticket observability records in bulk
    // POST /sessionhistory/v2/admin/namespaces/{namespace}/xray/tickets/bulk
    public class AdminXrayTicketsBulkCreateRequest
    {
        // Required
        public SessionHistoryModels.ApimodelsXRayBulkTicketObservabilityRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminXrayTicketsBulkCreateRequest(SessionHistoryModels.ApimodelsXRayBulkTicketObservabilityRequest body)
        {
            Body = body;
        }
    }

    // AdminXrayTicketsGetRequest — Query xray timeline
    // GET /sessionhistory/v2/admin/namespaces/{namespace}/xray/tickets/{ticketId}
    public class AdminXrayTicketsGetRequest
    {
        // Required
        public string TicketId { get; }
        public string EndDate { get; }
        public string StartDate { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminXrayTicketsGetRequest(string ticketId, string endDate, string startDate)
        {
            TicketId = ticketId;
            EndDate = endDate;
            StartDate = startDate;
        }
    }

    // AdminXrayTicketsListByUserIdRequest — Query xray timeline
    // GET /sessionhistory/v2/admin/namespaces/{namespace}/xray/users/{userId}/tickets
    public class AdminXrayTicketsListByUserIdRequest
    {
        // Required
        public string UserId { get; }
        public string EndDate { get; }
        public string StartDate { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string Order { get; set; }
        public string OrderBy { get; set; }

        public AdminXrayTicketsListByUserIdRequest(string userId, string endDate, string startDate)
        {
            UserId = userId;
            EndDate = endDate;
            StartDate = startDate;
        }
    }


    // AdminXrayTicketsResource — admin-scoped xray-tickets operations.
    public class AdminXrayTicketsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminXrayTicketsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Creates a ticket observability record</summary>
        /// <remarks>
        /// <para>Submits a matchmaking observability record for a single ticket in the given namespace.</para>
        /// <para>All body attributes are optional:</para>
        /// <para>- timestamp: submission time for this record.</para>
        /// <para>- action: matchmaking result. Valid values: `matchFound`, `matchNotFound`, `flexed`.</para>
        /// <para>- ticketID: ticket ID.</para>
        /// <para>- matchID: match ID; populated only when matchmaking finds a match.</para>
        /// <para>- namespace: current namespace of the ticket.</para>
        /// <para>- gameMode: current match pool of the ticket.</para>
        /// <para>- activeAllianceRule: current active alliance rule set.</para>
        /// <para>- activeMatchingRule: current active matching rule set.</para>
        /// <para>- function: name of the caller function.</para>
        /// <para>- iteration: total iterations before matchmaking finds a match.</para>
        /// <para>- timeToMatchSec: time to match in seconds; populated only when matchmaking finds a match.</para>
        /// <para>- unmatchReason: reason why matchmaking failed to find a match.</para>
        /// <para>- remainingTickets: remaining tickets when matchmaking fails to find a match.</para>
        /// <para>- remainingPlayersPerTicket: remaining players per ticket when matchmaking fails to find a match.</para>
        /// <para>- unbackfillReason: reason why backfill could not complete.</para>
        /// <para>- isBackfillMatch: true when this is a backfill match rather than a new match.</para>
        /// <para>- isRuleSetFlexed: true when matchmaking flexes the rule set.</para>
        /// <para>- tickID: tick ID for the matchmaking tick.</para>
        /// <para>- sessionTickID: session tick ID to distinguish sessions when matching.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:HISTORY [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a ticket observability record
        // POST /sessionhistory/v2/admin/namespaces/{namespace}/xray/tickets
        public async Task<SessionHistoryModels.ApimodelsXRayTicketObservabilityResponse> CreateAsync(
            AdminXrayTicketsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/sessionhistory/v2/admin/namespaces/{namespace}/xray/tickets")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionHistoryModels.ApimodelsXRayTicketObservabilityResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates ticket observability records in bulk</summary>
        /// <remarks>
        /// <para>Submits matchmaking observability records for a batch of tickets in a single call.</para>
        /// <para>Each entry in `ticketObservabilities` may include the following attributes (all optional):</para>
        /// <para>- timestamp: submission time for this record.</para>
        /// <para>- action: matchmaking result. Valid values: `matchFound`, `matchNotFound`, `flexed`.</para>
        /// <para>- ticketID: ticket ID.</para>
        /// <para>- matchID: match ID; populated only when matchmaking finds a match.</para>
        /// <para>- namespace: current namespace of the ticket.</para>
        /// <para>- gameMode: current match pool of the ticket.</para>
        /// <para>- activeAllianceRule: current active alliance rule set.</para>
        /// <para>- activeMatchingRule: current active matching rule set.</para>
        /// <para>- function: name of the caller function.</para>
        /// <para>- iteration: total iterations before matchmaking finds a match.</para>
        /// <para>- timeToMatchSec: time to match in seconds; populated only when matchmaking finds a match.</para>
        /// <para>- unmatchReason: reason why matchmaking failed to find a match.</para>
        /// <para>- remainingTickets: remaining tickets when matchmaking fails to find a match.</para>
        /// <para>- remainingPlayersPerTicket: remaining players per ticket when matchmaking fails to find a match.</para>
        /// <para>- unbackfillReason: reason why backfill could not complete.</para>
        /// <para>- isBackfillMatch: true when this is a backfill match rather than a new match.</para>
        /// <para>- isRuleSetFlexed: true when matchmaking flexes the rule set.</para>
        /// <para>- tickID: tick ID for the matchmaking tick.</para>
        /// <para>- sessionTickID: session tick ID to distinguish sessions when matching.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:HISTORY [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkCreate — Creates ticket observability records in bulk
        // POST /sessionhistory/v2/admin/namespaces/{namespace}/xray/tickets/bulk
        public async Task<SessionHistoryModels.ApimodelsXRayBulkTicketObservabilityResponse> BulkCreateAsync(
            AdminXrayTicketsBulkCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/sessionhistory/v2/admin/namespaces/{namespace}/xray/tickets/bulk")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionHistoryModels.ApimodelsXRayBulkTicketObservabilityResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Query xray timeline</summary>
        /// <remarks>
        /// <para>Query xray timeline by ticketID</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:HISTORY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>ticketId: ticket ID</description></item>
        /// <item><description>limit: Pagination limit</description></item>
        /// <item><description>offset: Pagination offset</description></item>
        /// <item><description>endDate: End date time: 2026-10-15T19:11:42Z</description></item>
        /// <item><description>startDate: Start date time. Format: 2026-10-15T19:11:42Z</description></item>
        /// </list>
        /// </remarks>
        // Get — Query xray timeline
        // GET /sessionhistory/v2/admin/namespaces/{namespace}/xray/tickets/{ticketId}
        public async Task<SessionHistoryModels.ApimodelsXRayTicketQueryResponse> GetAsync(
            AdminXrayTicketsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/sessionhistory/v2/admin/namespaces/{namespace}/xray/tickets/{ticketId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("ticketId", req.TicketId)
                .WithBearerToken(ct)
                .WithQueryParam("endDate", req.EndDate)
                .WithQueryParam("startDate", req.StartDate)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionHistoryModels.ApimodelsXRayTicketQueryResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Query xray timeline</summary>
        /// <remarks>
        /// <para>Query xray timeline by userID or ticketID</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:HISTORY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: user ID</description></item>
        /// <item><description>limit: Pagination limit</description></item>
        /// <item><description>offset: Pagination offset</description></item>
        /// <item><description>order: Order of the result. Supported: desc (default), asc</description></item>
        /// <item><description>orderBy: Order result by specific attribute. only Supported: created_at (timestamp) default</description></item>
        /// <item><description>endDate: End date time: 2026-10-15T19:11:42Z</description></item>
        /// <item><description>startDate: Start date time. Format: 2026-10-15T19:11:42Z</description></item>
        /// </list>
        /// </remarks>
        // ListByUserId — Query xray timeline
        // GET /sessionhistory/v2/admin/namespaces/{namespace}/xray/users/{userId}/tickets
        public async Task<SessionHistoryModels.ApimodelsXRayTicketQueryResponse> ListByUserIdAsync(
            AdminXrayTicketsListByUserIdRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/sessionhistory/v2/admin/namespaces/{namespace}/xray/users/{userId}/tickets")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParam("endDate", req.EndDate)
                .WithQueryParam("startDate", req.StartDate)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("order", req.Order)
                .WithQueryParamOptional("orderBy", req.OrderBy)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionHistoryModels.ApimodelsXRayTicketQueryResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}