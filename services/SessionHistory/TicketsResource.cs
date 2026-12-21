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





    // AdminTicketsListRequest — Get all matchmaking ticket history.
    // GET /sessionhistory/v1/admin/namespaces/{namespace}/tickets
    public class AdminTicketsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string EndDate { get; set; }
        public string GameMode { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string Order { get; set; }
        public string PartyID { get; set; }
        public string Region { get; set; }
        public string StartDate { get; set; }
        public string UserIDs { get; set; }

        public AdminTicketsListRequest()
        {
        }
    }

    // AdminTicketsGetRequest — Get detail matchmaking ticket history by ticket ID.
    // GET /sessionhistory/v1/admin/namespaces/{namespace}/tickets/{ticketId}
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


    // AdminTicketsResource — admin-scoped tickets operations.
    public class AdminTicketsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminTicketsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Get all matchmaking ticket history.</summary>
        /// <remarks>
        /// <para>Get all matchmaking ticket.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:HISTORY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>endDate: End Date 2026-10-15T19:11:42Z</description></item>
        /// <item><description>gameMode: Game Mode</description></item>
        /// <item><description>limit: Pagination limit</description></item>
        /// <item><description>offset: Pagination offset</description></item>
        /// <item><description>order: Order of the result. Supported: desc (default), asc</description></item>
        /// <item><description>partyID: Party ID</description></item>
        /// <item><description>region: Region</description></item>
        /// <item><description>startDate: Start Date 2026-10-15T19:11:42Z</description></item>
        /// <item><description>userIDs: User IDs</description></item>
        /// </list>
        /// </remarks>
        // List — Get all matchmaking ticket history.
        // GET /sessionhistory/v1/admin/namespaces/{namespace}/tickets
        public async Task<SessionHistoryModels.ApimodelsTicketDetailQueryResponse> ListAsync(
            AdminTicketsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/sessionhistory/v1/admin/namespaces/{namespace}/tickets")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("endDate", req.EndDate)
                .WithQueryParamOptional("gameMode", req.GameMode)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("order", req.Order)
                .WithQueryParamOptional("partyID", req.PartyID)
                .WithQueryParamOptional("region", req.Region)
                .WithQueryParamOptional("startDate", req.StartDate)
                .WithQueryParamOptional("userIDs", req.UserIDs)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionHistoryModels.ApimodelsTicketDetailQueryResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Get detail matchmaking ticket history by ticket ID.</summary>
        /// <remarks>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:HISTORY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>ticketId: ticket ID</description></item>
        /// </list>
        /// </remarks>
        // Get — Get detail matchmaking ticket history by ticket ID.
        // GET /sessionhistory/v1/admin/namespaces/{namespace}/tickets/{ticketId}
        public async Task<SessionHistoryModels.ApimodelsTicketObservabilityDetail> GetAsync(
            AdminTicketsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/sessionhistory/v1/admin/namespaces/{namespace}/tickets/{ticketId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("ticketId", req.TicketId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionHistoryModels.ApimodelsTicketObservabilityDetail>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}