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





    // AdminXrayMatchesListHistoriesRequest — Query xray match histories
    // GET /sessionhistory/v2/admin/namespaces/{namespace}/xray/matches/{matchId}/histories
    public class AdminXrayMatchesListHistoriesRequest
    {
        // Required
        public string MatchId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminXrayMatchesListHistoriesRequest(string matchId)
        {
            MatchId = matchId;
        }
    }

    // AdminXrayMatchesListTicketHistoriesRequest — Query xray match ticket histories
    // GET /sessionhistory/v2/admin/namespaces/{namespace}/xray/matches/{matchId}/ticket-histories
    public class AdminXrayMatchesListTicketHistoriesRequest
    {
        // Required
        public string MatchId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminXrayMatchesListTicketHistoriesRequest(string matchId)
        {
            MatchId = matchId;
        }
    }

    // AdminXrayMatchesListTicketsRequest — Query xray timeline by matchID
    // GET /sessionhistory/v2/admin/namespaces/{namespace}/xray/matches/{matchId}/tickets
    public class AdminXrayMatchesListTicketsRequest
    {
        // Required
        public string MatchId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminXrayMatchesListTicketsRequest(string matchId)
        {
            MatchId = matchId;
        }
    }


    // AdminXrayMatchesResource — admin-scoped xray-matches operations.
    public class AdminXrayMatchesResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminXrayMatchesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Query xray match histories</summary>
        /// <remarks>
        /// <para>Query xray match histories.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:HISTORY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>matchId: match id</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Pagination limit</description></item>
        /// <item><description>offset: Pagination offset</description></item>
        /// </list>
        /// </remarks>
        // ListHistories — Query xray match histories
        // GET /sessionhistory/v2/admin/namespaces/{namespace}/xray/matches/{matchId}/histories
        public async Task<SessionHistoryModels.ApimodelsXRayMatchHistorQueryResponse> ListHistoriesAsync(
            AdminXrayMatchesListHistoriesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/sessionhistory/v2/admin/namespaces/{namespace}/xray/matches/{matchId}/histories")
                .WithPathParam("matchId", req.MatchId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionHistoryModels.ApimodelsXRayMatchHistorQueryResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Query xray match ticket histories</summary>
        /// <remarks>
        /// <para>Query xray match ticket histories.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:HISTORY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>matchId: match id</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ListTicketHistories — Query xray match ticket histories
        // GET /sessionhistory/v2/admin/namespaces/{namespace}/xray/matches/{matchId}/ticket-histories
        public async Task<SessionHistoryModels.ApimodelsXRayMatchTicketHistoryQueryResponse> ListTicketHistoriesAsync(
            AdminXrayMatchesListTicketHistoriesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/sessionhistory/v2/admin/namespaces/{namespace}/xray/matches/{matchId}/ticket-histories")
                .WithPathParam("matchId", req.MatchId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionHistoryModels.ApimodelsXRayMatchTicketHistoryQueryResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Query xray timeline by matchID</summary>
        /// <remarks>
        /// <para>Query xray timeline by matchID.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:HISTORY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>matchId: match ID</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ListTickets — Query xray timeline by matchID
        // GET /sessionhistory/v2/admin/namespaces/{namespace}/xray/matches/{matchId}/tickets
        public async Task<SessionHistoryModels.ApimodelsXRayMatchesQueryResponse> ListTicketsAsync(
            AdminXrayMatchesListTicketsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/sessionhistory/v2/admin/namespaces/{namespace}/xray/matches/{matchId}/tickets")
                .WithPathParam("matchId", req.MatchId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionHistoryModels.ApimodelsXRayMatchesQueryResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}