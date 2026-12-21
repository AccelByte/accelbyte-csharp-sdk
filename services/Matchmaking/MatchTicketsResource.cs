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




    // MatchTicketsCreateRequest — Creates a matchmaking ticket
    // POST /match2/v1/namespaces/{namespace}/match-tickets
    public class MatchTicketsCreateRequest
    {
        // Required
        public MatchmakingModels.ApiMatchTicketRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public MatchTicketsCreateRequest(MatchmakingModels.ApiMatchTicketRequest body)
        {
            Body = body;
        }
    }

    // MatchTicketsGetMyRequest — Retrieves match tickets for the current user
    // GET /match2/v1/namespaces/{namespace}/match-tickets/me
    public class MatchTicketsGetMyRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public string MatchPool { get; set; }
        public long? Offset { get; set; }

        public MatchTicketsGetMyRequest()
        {
        }
    }

    // MatchTicketsGetRequest — Retrieves details for a match ticket
    // GET /match2/v1/namespaces/{namespace}/match-tickets/{ticketid}
    public class MatchTicketsGetRequest
    {
        // Required
        public string Ticketid { get; }

        // Optional
        public string Namespace { get; set; }

        public MatchTicketsGetRequest(string ticketid)
        {
            Ticketid = ticketid;
        }
    }

    // MatchTicketsDeleteRequest — Deletes a matchmaking ticket
    // DELETE /match2/v1/namespaces/{namespace}/match-tickets/{ticketid}
    public class MatchTicketsDeleteRequest
    {
        // Required
        public string Ticketid { get; }

        // Optional
        public string Namespace { get; set; }

        public MatchTicketsDeleteRequest(string ticketid)
        {
            Ticketid = ticketid;
        }
    }


    // MatchTicketsResource — public-scoped match-tickets operations.
    public class MatchTicketsResource
    {
        private readonly IAccelByteInstance _sdk;

        public MatchTicketsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Creates a matchmaking ticket</summary>
        /// <remarks>
        /// <para>Creates a new request for matchmaking.</para>
        /// <para>Cross Platform: Allow player to play game with "all" registered platforms.</para>
        /// <para>1. You can enable Cross Platform through session service or create match ticket.</para>
        /// <para>a. via ticket: specify several cross_platform on create match ticket attributes. **[DEPRECATED]** client should not send from attribute; the backend populates `cross_platform` automatically.</para>
        /// <para>This value will override player attributes in session service. e.g. cross_platform:[xbox,psn,steam]</para>
        /// <para>b. via session service: set player/party cross_platform attributes.</para>
        /// <para>c. Enable match options ruleset with name cross_platform and type "all".</para>
        /// <para>```</para>
        /// <para>{</para>
        /// <para>"name": "co-op",</para>
        /// <para>"data": {</para>
        /// <para>"alliance": {</para>
        /// <para>"min_number": 1,</para>
        /// <para>"max_number": 1,</para>
        /// <para>"player_min_number": 1,</para>
        /// <para>"player_max_number": 4</para>
        /// <para>},</para>
        /// <para>"match_options": {</para>
        /// <para>"options": [</para>
        /// <para>{"name": "cross_platform", "type": "all"}</para>
        /// <para>]</para>
        /// <para>}</para>
        /// <para>}</para>
        /// <para>}</para>
        /// <para>```</para>
        /// <para>2. Cross Platform can be disabled from the matchpool configuration `crossplay_disabled=true`</para>
        /// <para>3. When matchpool `crossplay_disabled=false`</para>
        /// <para>* request attribute cross_platform is empty **[Recommended]**:</para>
        /// <para>* Matchmaking will consider Party leader `crossplayEnabled` preference or Session attribute `crossplayEnabled` preference.</para>
        /// <para>* When `crossplayEnabled=true` matchmaking populates `cross_platforms` attributes from [active login methods](/iam/apidocs/#/Third%20Party%20Credential/RetrieveAllActiveThirdPartyLoginPlatformCredentialPublicV3), otherwise it sets them to the leader's current platform.</para>
        /// <para>* When `crossplayEnabled=false` matchmaking sets `cross_platforms` attributes to the user's currentPlatform.</para>
        /// <para>* request attribute cross_platform is not empty **[Not Recommended]**:</para>
        /// <para>* Cross Platform can be disabled with specify only ONE cross_platform. Current matchmaking use this behavior. e.g. cross_platform:[xbox]</para>
        /// <para>* Multiple cross_platform values is considered to be crossplay enabled</para>
        /// <para>4. This behavior only works for Default Matchmaker. Custom matchmaker (custom gRPC matchmaker) need to consider this on its own implementation.</para>
        /// <para>ExcludedSessions: allow player to list out game sessions that they want to avoid matching, for example a match that they've recently left or get kicked out from.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:MATCHMAKING:TICKET [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a matchmaking ticket
        // POST /match2/v1/namespaces/{namespace}/match-tickets
        public async Task<MatchmakingModels.ApiMatchTicketResponse> CreateAsync(
            MatchTicketsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/match2/v1/namespaces/{namespace}/match-tickets")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<MatchmakingModels.ApiMatchTicketResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves match tickets for the current user</summary>
        /// <remarks>
        /// <para>Retrieves matchmaking tickets belonging to the current user. Pagination is offset-based using the limit and offset query parameters.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:MATCHMAKING:TICKET [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>matchPool: Name of the match pool to filter tickets by.</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // GetMy — Retrieves match tickets for the current user
        // GET /match2/v1/namespaces/{namespace}/match-tickets/me
        public async Task<MatchmakingModels.ApiMatchTicketStatuses> GetMyAsync(
            MatchTicketsGetMyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/match2/v1/namespaces/{namespace}/match-tickets/me")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("matchPool", req.MatchPool)
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<MatchmakingModels.ApiMatchTicketStatuses>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves details for a match ticket</summary>
        /// <remarks>
        /// <para>Returns the details of the specified matchmaking ticket.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:MATCHMAKING:TICKET [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>ticketid: Id of the ticket to get the status of</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves details for a match ticket
        // GET /match2/v1/namespaces/{namespace}/match-tickets/{ticketid}
        public async Task<MatchmakingModels.ApiMatchTicketStatus> GetAsync(
            MatchTicketsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/match2/v1/namespaces/{namespace}/match-tickets/{ticketid}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("ticketid", req.Ticketid)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<MatchmakingModels.ApiMatchTicketStatus>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a matchmaking ticket</summary>
        /// <remarks>
        /// <para>Deletes an existing matchmaking ticket.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:MATCHMAKING:TICKET [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>ticketid: ID of the match ticket</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a matchmaking ticket
        // DELETE /match2/v1/namespaces/{namespace}/match-tickets/{ticketid}
        public async Task DeleteAsync(
            MatchTicketsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/match2/v1/namespaces/{namespace}/match-tickets/{ticketid}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("ticketid", req.Ticketid)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

    }

}