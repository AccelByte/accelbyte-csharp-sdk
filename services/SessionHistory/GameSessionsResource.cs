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




    // GameSessionsListMyRequest — Get all game sessions history for current user.
    // GET /sessionhistory/v1/public/namespaces/{namespace}/users/me/gamesessions
    public class GameSessionsListMyRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string Order { get; set; }

        public GameSessionsListMyRequest()
        {
        }
    }


    // GameSessionsResource — public-scoped game-sessions operations.
    public class GameSessionsResource
    {
        private readonly IAccelByteInstance _sdk;

        public GameSessionsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Get all game sessions history for current user.</summary>
        /// <remarks>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:HISTORY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Pagination limit</description></item>
        /// <item><description>offset: Pagination offset</description></item>
        /// <item><description>order: Order of the result. Supported: desc (default), asc</description></item>
        /// </list>
        /// </remarks>
        // ListMy — Get all game sessions history for current user.
        // GET /sessionhistory/v1/public/namespaces/{namespace}/users/me/gamesessions
        public async Task<SessionHistoryModels.ApimodelsGameSessionDetailQueryResponse> ListMyAsync(
            GameSessionsListMyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/sessionhistory/v1/public/namespaces/{namespace}/users/me/gamesessions")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("order", req.Order)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionHistoryModels.ApimodelsGameSessionDetailQueryResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminGameSessionsListRequest — Get all game sessions history.
    // GET /sessionhistory/v1/admin/namespaces/{namespace}/gamesessions
    public class AdminGameSessionsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string CompletedOnly { get; set; }
        public string ConfigurationName { get; set; }
        public string DsPodName { get; set; }
        public string EndDate { get; set; }
        public string GameSessionID { get; set; }
        public string IsPersistent { get; set; }
        public string Joinability { get; set; }
        public long? Limit { get; set; }
        public string MatchPool { get; set; }
        public long? Offset { get; set; }
        public string Order { get; set; }
        public string OrderBy { get; set; }
        public string StartDate { get; set; }
        public string StatusV2 { get; set; }
        public string UserID { get; set; }

        public AdminGameSessionsListRequest()
        {
        }
    }

    // AdminGameSessionsGetRequest — Get game session detail.
    // GET /sessionhistory/v1/admin/namespaces/{namespace}/gamesessions/{sessionId}
    public class AdminGameSessionsGetRequest
    {
        // Required
        public string SessionId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGameSessionsGetRequest(string sessionId)
        {
            SessionId = sessionId;
        }
    }


    // AdminGameSessionsResource — admin-scoped game-sessions operations.
    public class AdminGameSessionsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminGameSessionsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Get all game sessions history.</summary>
        /// <remarks>
        /// <para>Get all game sessions.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:HISTORY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>completedOnly: only query for session that already ended. supported: TRUE, FALSE</description></item>
        /// <item><description>configurationName: configuration template name</description></item>
        /// <item><description>dsPodName: pod name of a dedicated server</description></item>
        /// <item><description>endDate: End date time in RFC 3339 format: 2026-10-15T19:11:42Z</description></item>
        /// <item><description>gameSessionID: gamesession ID</description></item>
        /// <item><description>isPersistent: game session is Persistent. supported: TRUE, FALSE</description></item>
        /// <item><description>joinability: game session joinability to filter. joinability types: OPEN,CLOSED,INVITE_ONLY</description></item>
        /// <item><description>limit: Pagination limit</description></item>
        /// <item><description>matchPool: matchmaking pool</description></item>
        /// <item><description>offset: Pagination offset</description></item>
        /// <item><description>order: Order of the result. Supported: desc (default), asc</description></item>
        /// <item><description>orderBy: Order result by specific attribute. Supported: created_at (default), updated_at</description></item>
        /// <item><description>startDate: Start date time in RFC 3339 format: 2026-10-15T19:11:42Z</description></item>
        /// <item><description>statusV2: game session status to filter. supported status: NEED_TO_REQUEST,REQUESTED,AVAILABLE,FAILED_TO_REQUEST,UNKNOWN,ENDED,DS_ERROR,PREPARING</description></item>
        /// <item><description>userID: user ID</description></item>
        /// </list>
        /// </remarks>
        // List — Get all game sessions history.
        // GET /sessionhistory/v1/admin/namespaces/{namespace}/gamesessions
        public async Task<SessionHistoryModels.ApimodelsGameSessionDetailQueryResponse> ListAsync(
            AdminGameSessionsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/sessionhistory/v1/admin/namespaces/{namespace}/gamesessions")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("completedOnly", req.CompletedOnly)
                .WithQueryParamOptional("configurationName", req.ConfigurationName)
                .WithQueryParamOptional("dsPodName", req.DsPodName)
                .WithQueryParamOptional("endDate", req.EndDate)
                .WithQueryParamOptional("gameSessionID", req.GameSessionID)
                .WithQueryParamOptional("isPersistent", req.IsPersistent)
                .WithQueryParamOptional("joinability", req.Joinability)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("matchPool", req.MatchPool)
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("order", req.Order)
                .WithQueryParamOptional("orderBy", req.OrderBy)
                .WithQueryParamOptional("startDate", req.StartDate)
                .WithQueryParamOptional("statusV2", req.StatusV2)
                .WithQueryParamOptional("userID", req.UserID)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionHistoryModels.ApimodelsGameSessionDetailQueryResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Get game session detail.</summary>
        /// <remarks>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:HISTORY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>sessionId: session ID</description></item>
        /// </list>
        /// </remarks>
        // Get — Get game session detail.
        // GET /sessionhistory/v1/admin/namespaces/{namespace}/gamesessions/{sessionId}
        public async Task<SessionHistoryModels.ApimodelsGameSessionDetail> GetAsync(
            AdminGameSessionsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/sessionhistory/v1/admin/namespaces/{namespace}/gamesessions/{sessionId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("sessionId", req.SessionId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionHistoryModels.ApimodelsGameSessionDetail>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}