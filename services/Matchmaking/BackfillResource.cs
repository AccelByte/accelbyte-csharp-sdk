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
using MatchmakingModels = AccelByte.SDK.Services.Matchmaking.Models;

namespace AccelByte.SDK.Services.Matchmaking
{




    // BackfillCreateRequest — Creates a backfill ticket
    // POST /match2/v1/namespaces/{namespace}/backfill
    public class BackfillCreateRequest
    {
        // Required
        public MatchmakingModels.ApiBackFillCreateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public BackfillCreateRequest(MatchmakingModels.ApiBackFillCreateRequest body)
        {
            Body = body;
        }
    }

    // BackfillGetProposalRequest — Retrieves a backfill proposal for the session
    // GET /match2/v1/namespaces/{namespace}/backfill/proposal
    public class BackfillGetProposalRequest
    {
        // Required
        public string SessionID { get; }

        // Optional
        public string Namespace { get; set; }

        public BackfillGetProposalRequest(string sessionID)
        {
            SessionID = sessionID;
        }
    }

    // BackfillGetRequest — Retrieves a backfill ticket by ID
    // GET /match2/v1/namespaces/{namespace}/backfill/{backfillID}
    public class BackfillGetRequest
    {
        // Required
        public string BackfillID { get; }

        // Optional
        public string Namespace { get; set; }

        public BackfillGetRequest(string backfillID)
        {
            BackfillID = backfillID;
        }
    }

    // BackfillDeleteRequest — Deletes a backfill ticket
    // DELETE /match2/v1/namespaces/{namespace}/backfill/{backfillID}
    public class BackfillDeleteRequest
    {
        // Required
        public string BackfillID { get; }

        // Optional
        public string Namespace { get; set; }

        public BackfillDeleteRequest(string backfillID)
        {
            BackfillID = backfillID;
        }
    }

    // BackfillAcceptRequest — Accepts a backfill proposal
    // PUT /match2/v1/namespaces/{namespace}/backfill/{backfillID}/proposal/accept
    public class BackfillAcceptRequest
    {
        // Required
        public string BackfillID { get; }
        public MatchmakingModels.ApiBackFillAcceptRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public BackfillAcceptRequest(string backfillID, MatchmakingModels.ApiBackFillAcceptRequest body)
        {
            BackfillID = backfillID;
            Body = body;
        }
    }

    // BackfillRejectRequest — Rejects a backfill proposal
    // PUT /match2/v1/namespaces/{namespace}/backfill/{backfillID}/proposal/reject
    public class BackfillRejectRequest
    {
        // Required
        public string BackfillID { get; }
        public MatchmakingModels.ApiBackFillRejectRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public BackfillRejectRequest(string backfillID, MatchmakingModels.ApiBackFillRejectRequest body)
        {
            BackfillID = backfillID;
            Body = body;
        }
    }


    // BackfillResource — public-scoped backfill operations.
    public class BackfillResource
    {
        private readonly IAccelByteInstance _sdk;

        public BackfillResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Creates a backfill ticket</summary>
        /// <remarks>
        /// <para>Creates a backfill ticket for the specified namespace.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:MATCHMAKING:BACKFILL [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a backfill ticket
        // POST /match2/v1/namespaces/{namespace}/backfill
        public async Task<MatchmakingModels.ApiBackfillCreateResponse> CreateAsync(
            BackfillCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/match2/v1/namespaces/{namespace}/backfill")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<MatchmakingModels.ApiBackfillCreateResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a backfill proposal for the session</summary>
        /// <remarks>
        /// <para>Returns the current backfill proposal for the specified namespace.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:MATCHMAKING:BACKFILL [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>sessionID: Unique identifier of the game session to retrieve a backfill proposal for.</description></item>
        /// </list>
        /// </remarks>
        // GetProposal — Retrieves a backfill proposal for the session
        // GET /match2/v1/namespaces/{namespace}/backfill/proposal
        public async Task<MatchmakingModels.ApiBackfillProposalResponse> GetProposalAsync(
            BackfillGetProposalRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/match2/v1/namespaces/{namespace}/backfill/proposal")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("sessionID", req.SessionID)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<MatchmakingModels.ApiBackfillProposalResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a backfill ticket by ID</summary>
        /// <remarks>
        /// <para>Returns a backfill ticket by its ID.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:MATCHMAKING:BACKFILL [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>backfillID: Unique identifier of the backfill ticket to retrieve.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a backfill ticket by ID
        // GET /match2/v1/namespaces/{namespace}/backfill/{backfillID}
        public async Task<MatchmakingModels.ApiBackfillGetResponse> GetAsync(
            BackfillGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/match2/v1/namespaces/{namespace}/backfill/{backfillID}")
                .WithPathParam("backfillID", req.BackfillID)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<MatchmakingModels.ApiBackfillGetResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a backfill ticket</summary>
        /// <remarks>
        /// <para>Deletes an existing backfill ticket.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:MATCHMAKING:BACKFILL [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>backfillID: Unique identifier of the backfill ticket to delete.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a backfill ticket
        // DELETE /match2/v1/namespaces/{namespace}/backfill/{backfillID}
        public async Task DeleteAsync(
            BackfillDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/match2/v1/namespaces/{namespace}/backfill/{backfillID}")
                .WithPathParam("backfillID", req.BackfillID)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Accepts a backfill proposal</summary>
        /// <remarks>
        /// <para>Accepts a backfill proposal for the specified backfill ticket. Use **acceptedTicketIds** to selectively accept specific tickets; the matchmaker rejects and reactivates any unlisted tickets for future proposals. Omit **acceptedTicketIds** or leave it nil to accept all tickets in the proposal.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:MATCHMAKING:BACKFILL [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>backfillID: Unique identifier of the backfill ticket whose proposal to accept.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Accept — Accepts a backfill proposal
        // PUT /match2/v1/namespaces/{namespace}/backfill/{backfillID}/proposal/accept
        public async Task<MatchmakingModels.ModelsGameSession> AcceptAsync(
            BackfillAcceptRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/match2/v1/namespaces/{namespace}/backfill/{backfillID}/proposal/accept")
                .WithPathParam("backfillID", req.BackfillID)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<MatchmakingModels.ModelsGameSession>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Rejects a backfill proposal</summary>
        /// <remarks>
        /// <para>Rejects the current backfill proposal for the specified namespace.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:MATCHMAKING:BACKFILL [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>backfillID: Unique identifier of the backfill ticket whose proposal to reject.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Reject — Rejects a backfill proposal
        // PUT /match2/v1/namespaces/{namespace}/backfill/{backfillID}/proposal/reject
        public async Task RejectAsync(
            BackfillRejectRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/match2/v1/namespaces/{namespace}/backfill/{backfillID}/proposal/reject")
                .WithPathParam("backfillID", req.BackfillID)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

    }

    // AdminBackfillSearchRequest — Queries backfill tickets in the namespace
    // GET /match2/v1/namespaces/{namespace}/backfill
    public class AdminBackfillSearchRequest
    {
        // Optional
        public string Namespace { get; set; }
        public DateTime? FromTime { get; set; }
        public bool? IsActive { get; set; }
        public long? Limit { get; set; }
        public string MatchPool { get; set; }
        public long? Offset { get; set; }
        public string PlayerID { get; set; }
        public string Region { get; set; }
        public string SessionID { get; set; }
        public DateTime? ToTime { get; set; }

        public AdminBackfillSearchRequest()
        {
        }
    }


    // AdminBackfillResource — admin-scoped backfill operations.
    public class AdminBackfillResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminBackfillResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Queries backfill tickets in the namespace</summary>
        /// <remarks>
        /// <para>Queries backfill tickets in the namespace. Supports filtering by active status, match pool, time range, session ID, player ID, and region. Pagination is offset-based using the limit and offset parameters.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:MATCHMAKING:BACKFILL [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>fromTime: Beginning of backfill ticket creation time range in RFC 3339 format e.g. 2022-10-21T07:20:50Z</description></item>
        /// <item><description>isActive: Whether to filter to only active backfill tickets. Omit to return both active and inactive.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>matchPool: Name of the match pool to filter backfill tickets by.</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>playerID: Player ID of the backfilled session (WARNING: slow)</description></item>
        /// <item><description>region: Preferred region of the backfilled session (WARNING: slow)</description></item>
        /// <item><description>sessionID: Unique identifier of the backfill session to filter by.</description></item>
        /// <item><description>toTime: End of backfill ticket creation time range in RFC 3339 format e.g. 2022-10-21T07:20:50Z</description></item>
        /// </list>
        /// </remarks>
        // Search — Queries backfill tickets in the namespace
        // GET /match2/v1/namespaces/{namespace}/backfill
        public async Task<MatchmakingModels.ApiListBackfillQueryResponse> SearchAsync(
            AdminBackfillSearchRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/match2/v1/namespaces/{namespace}/backfill")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("fromTime", req.FromTime?.ToString())
                .WithQueryParamOptional("isActive", req.IsActive?.ToString().ToLower())
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("matchPool", req.MatchPool)
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("playerID", req.PlayerID)
                .WithQueryParamOptional("region", req.Region)
                .WithQueryParamOptional("sessionID", req.SessionID)
                .WithQueryParamOptional("toTime", req.ToTime?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<MatchmakingModels.ApiListBackfillQueryResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}