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





    // AdminMatchmakingHistoriesListRequest — Get all matchmaking history.
    // GET /sessionhistory/v1/admin/namespaces/{namespace}/matchmaking
    public class AdminMatchmakingHistoriesListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string GameSessionID { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string Order { get; set; }
        public string OrderBy { get; set; }
        public string TicketID { get; set; }
        public string UserID { get; set; }

        public AdminMatchmakingHistoriesListRequest()
        {
        }
    }

    // AdminMatchmakingHistoriesGetBySessionIdRequest — Get detail matchmaking history by session ID.
    // GET /sessionhistory/v1/admin/namespaces/{namespace}/matchmaking/session/{sessionId}
    public class AdminMatchmakingHistoriesGetBySessionIdRequest
    {
        // Required
        public string SessionId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminMatchmakingHistoriesGetBySessionIdRequest(string sessionId)
        {
            SessionId = sessionId;
        }
    }

    // AdminMatchmakingHistoriesGetByTicketIdRequest — Get detail matchmaking history by ticket ID.
    // GET /sessionhistory/v1/admin/namespaces/{namespace}/matchmaking/ticket/{ticketId}
    public class AdminMatchmakingHistoriesGetByTicketIdRequest
    {
        // Required
        public string TicketId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminMatchmakingHistoriesGetByTicketIdRequest(string ticketId)
        {
            TicketId = ticketId;
        }
    }


    // AdminMatchmakingHistoriesResource — admin-scoped matchmaking-histories operations.
    public class AdminMatchmakingHistoriesResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminMatchmakingHistoriesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Get all matchmaking history.</summary>
        /// <remarks>
        /// <para>Get all matchmaking.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:HISTORY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>gameSessionID: gamesession ID</description></item>
        /// <item><description>limit: Pagination limit</description></item>
        /// <item><description>offset: Pagination offset</description></item>
        /// <item><description>order: Order of the result. Supported: desc (default), asc</description></item>
        /// <item><description>orderBy: Order result by specific attribute. Supported: expiredAt (default)</description></item>
        /// <item><description>ticketID: ticket ID</description></item>
        /// <item><description>userID: user ID</description></item>
        /// </list>
        /// </remarks>
        // List — Get all matchmaking history.
        // GET /sessionhistory/v1/admin/namespaces/{namespace}/matchmaking
        public async Task<SessionHistoryModels.ApimodelsMatchmakingDetailQueryResponse> ListAsync(
            AdminMatchmakingHistoriesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/sessionhistory/v1/admin/namespaces/{namespace}/matchmaking")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("gameSessionID", req.GameSessionID)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("order", req.Order)
                .WithQueryParamOptional("orderBy", req.OrderBy)
                .WithQueryParamOptional("ticketID", req.TicketID)
                .WithQueryParamOptional("userID", req.UserID)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionHistoryModels.ApimodelsMatchmakingDetailQueryResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Get detail matchmaking history by session ID.</summary>
        /// <remarks>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:HISTORY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>sessionId: session ID</description></item>
        /// </list>
        /// </remarks>
        // GetBySessionId — Get detail matchmaking history by session ID.
        // GET /sessionhistory/v1/admin/namespaces/{namespace}/matchmaking/session/{sessionId}
        public async Task<SessionHistoryModels.ApimodelsMatchmakingDetail> GetBySessionIdAsync(
            AdminMatchmakingHistoriesGetBySessionIdRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/sessionhistory/v1/admin/namespaces/{namespace}/matchmaking/session/{sessionId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("sessionId", req.SessionId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionHistoryModels.ApimodelsMatchmakingDetail>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Get detail matchmaking history by ticket ID.</summary>
        /// <remarks>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:HISTORY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>ticketId: ticket ID</description></item>
        /// </list>
        /// </remarks>
        // GetByTicketId — Get detail matchmaking history by ticket ID.
        // GET /sessionhistory/v1/admin/namespaces/{namespace}/matchmaking/ticket/{ticketId}
        public async Task<SessionHistoryModels.ApimodelsMatchmakingDetail> GetByTicketIdAsync(
            AdminMatchmakingHistoriesGetByTicketIdRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/sessionhistory/v1/admin/namespaces/{namespace}/matchmaking/ticket/{ticketId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("ticketId", req.TicketId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionHistoryModels.ApimodelsMatchmakingDetail>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}