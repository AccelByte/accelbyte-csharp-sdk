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
using SessionModels = AccelByte.SDK.Services.Session.Models;

namespace AccelByte.SDK.Services.Session
{




    // GameSessionsCreateRequest — Creates a game session
    // POST /session/v1/public/namespaces/{namespace}/gamesession
    public class GameSessionsCreateRequest
    {
        // Required
        public SessionModels.ApimodelsCreateGameSessionRequest Body { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? ResolveMaxActiveSession { get; set; }

        public GameSessionsCreateRequest(SessionModels.ApimodelsCreateGameSessionRequest body)
        {
            Body = body;
        }
    }

    // GameSessionsListFilteredRequest — Queries game sessions using attribute filters
    // POST /session/v1/public/namespaces/{namespace}/gamesessions
    public class GameSessionsListFilteredRequest
    {
        // Required
        public Dictionary<string, object> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public GameSessionsListFilteredRequest(Dictionary<string, object> body)
        {
            Body = body;
        }
    }

    // GameSessionsJoinByCodeRequest — Joins a game session using an invite code
    // POST /session/v1/public/namespaces/{namespace}/gamesessions/join/code
    public class GameSessionsJoinByCodeRequest
    {
        // Required
        public SessionModels.ApimodelsJoinByCodeRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public GameSessionsJoinByCodeRequest(SessionModels.ApimodelsJoinByCodeRequest body)
        {
            Body = body;
        }
    }

    // GameSessionsGetPodRequest — Retrieves a game session by server pod name
    // GET /session/v1/public/namespaces/{namespace}/gamesessions/servers/{podName}
    public class GameSessionsGetPodRequest
    {
        // Required
        public string PodName { get; }

        // Optional
        public string Namespace { get; set; }

        public GameSessionsGetPodRequest(string podName)
        {
            PodName = podName;
        }
    }

    // GameSessionsGetRequest — Retrieves a game session
    // GET /session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}
    public class GameSessionsGetRequest
    {
        // Required
        public string SessionId { get; }

        // Optional
        public string Namespace { get; set; }

        public GameSessionsGetRequest(string sessionId)
        {
            SessionId = sessionId;
        }
    }

    // GameSessionsSetRequest — Updates a game session
    // PUT /session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}
    public class GameSessionsSetRequest
    {
        // Required
        public string SessionId { get; }
        public SessionModels.ApimodelsUpdateGameSessionRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public GameSessionsSetRequest(string sessionId, SessionModels.ApimodelsUpdateGameSessionRequest body)
        {
            SessionId = sessionId;
            Body = body;
        }
    }

    // GameSessionsDeleteRequest — Deletes a game session
    // DELETE /session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}
    public class GameSessionsDeleteRequest
    {
        // Required
        public string SessionId { get; }

        // Optional
        public string Namespace { get; set; }

        public GameSessionsDeleteRequest(string sessionId)
        {
            SessionId = sessionId;
        }
    }

    // GameSessionsUpdateRequest — Applies partial field updates to the specified game session
    // PATCH /session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}
    public class GameSessionsUpdateRequest
    {
        // Required
        public string SessionId { get; }
        public SessionModels.ApimodelsUpdateGameSessionRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public GameSessionsUpdateRequest(string sessionId, SessionModels.ApimodelsUpdateGameSessionRequest body)
        {
            SessionId = sessionId;
            Body = body;
        }
    }

    // GameSessionsUpdateBackfillRequest — Updates the backfill ticket ID for a game session
    // PUT /session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}/backfill
    public class GameSessionsUpdateBackfillRequest
    {
        // Required
        public string SessionId { get; }
        public SessionModels.ApimodelsUpdateGameSessionBackfillRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public GameSessionsUpdateBackfillRequest(string sessionId, SessionModels.ApimodelsUpdateGameSessionBackfillRequest body)
        {
            SessionId = sessionId;
            Body = body;
        }
    }

    // GameSessionsGenerateCodeRequest — Generates an invite code for a game session
    // POST /session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}/code
    public class GameSessionsGenerateCodeRequest
    {
        // Required
        public string SessionId { get; }

        // Optional
        public string Namespace { get; set; }

        public GameSessionsGenerateCodeRequest(string sessionId)
        {
            SessionId = sessionId;
        }
    }

    // GameSessionsRevokeCodeRequest — Revokes the game session invite code
    // DELETE /session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}/code
    public class GameSessionsRevokeCodeRequest
    {
        // Required
        public string SessionId { get; }

        // Optional
        public string Namespace { get; set; }

        public GameSessionsRevokeCodeRequest(string sessionId)
        {
            SessionId = sessionId;
        }
    }

    // GameSessionsInviteRequest — Invites a user to a game session
    // POST /session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}/invite
    public class GameSessionsInviteRequest
    {
        // Required
        public string SessionId { get; }
        public SessionModels.ApimodelsSessionInviteRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public GameSessionsInviteRequest(string sessionId, SessionModels.ApimodelsSessionInviteRequest body)
        {
            SessionId = sessionId;
            Body = body;
        }
    }

    // GameSessionsJoinRequest — Joins a game session
    // POST /session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}/join
    public class GameSessionsJoinRequest
    {
        // Required
        public string SessionId { get; }
        public SessionModels.ApimodelsJoinSessionRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public GameSessionsJoinRequest(string sessionId, SessionModels.ApimodelsJoinSessionRequest body)
        {
            SessionId = sessionId;
            Body = body;
        }
    }

    // GameSessionsSetLeaderRequest — Promotes a member to game session leader
    // POST /session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}/leader
    public class GameSessionsSetLeaderRequest
    {
        // Required
        public string SessionId { get; }
        public SessionModels.ApimodelsPromoteLeaderRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public GameSessionsSetLeaderRequest(string sessionId, SessionModels.ApimodelsPromoteLeaderRequest body)
        {
            SessionId = sessionId;
            Body = body;
        }
    }

    // GameSessionsLeaveRequest — Leaves a game session
    // DELETE /session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}/leave
    public class GameSessionsLeaveRequest
    {
        // Required
        public string SessionId { get; }

        // Optional
        public string Namespace { get; set; }

        public GameSessionsLeaveRequest(string sessionId)
        {
            SessionId = sessionId;
        }
    }

    // GameSessionsKickRequest — Kicks a member from a game session (leader only)
    // DELETE /session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}/members/{memberId}/kick
    public class GameSessionsKickRequest
    {
        // Required
        public string MemberId { get; }
        public string SessionId { get; }

        // Optional
        public string Namespace { get; set; }

        public GameSessionsKickRequest(string memberId, string sessionId)
        {
            MemberId = memberId;
            SessionId = sessionId;
        }
    }

    // GameSessionsGetPasswordRequest — Get password of a password-protected game session.
    // GET /session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}/password
    public class GameSessionsGetPasswordRequest
    {
        // Required
        public string SessionId { get; }

        // Optional
        public string Namespace { get; set; }

        public GameSessionsGetPasswordRequest(string sessionId)
        {
            SessionId = sessionId;
        }
    }

    // GameSessionsUpdatePasswordRequest — Update password of a password-protected game session.
    // PUT /session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}/password
    public class GameSessionsUpdatePasswordRequest
    {
        // Required
        public string SessionId { get; }
        public SessionModels.ApimodelsUpdatePasswordRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public GameSessionsUpdatePasswordRequest(string sessionId, SessionModels.ApimodelsUpdatePasswordRequest body)
        {
            SessionId = sessionId;
            Body = body;
        }
    }

    // GameSessionsRejectInvitationRequest — Rejects a game session invitation
    // DELETE /session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}/reject
    public class GameSessionsRejectInvitationRequest
    {
        // Required
        public string SessionId { get; }

        // Optional
        public string Namespace { get; set; }

        public GameSessionsRejectInvitationRequest(string sessionId)
        {
            SessionId = sessionId;
        }
    }

    // GameSessionsGetDedicatedServerSecretRequest — Retrieves the server secret for a game session
    // GET /session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}/secret
    public class GameSessionsGetDedicatedServerSecretRequest
    {
        // Required
        public string SessionId { get; }

        // Optional
        public string Namespace { get; set; }

        public GameSessionsGetDedicatedServerSecretRequest(string sessionId)
        {
            SessionId = sessionId;
        }
    }

    // GameSessionsCancelInvitationRequest — Cancels a game session invitation
    // DELETE /session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}/users/{userId}/cancel
    public class GameSessionsCancelInvitationRequest
    {
        // Required
        public string SessionId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public GameSessionsCancelInvitationRequest(string sessionId, string userId)
        {
            SessionId = sessionId;
            UserId = userId;
        }
    }

    // GameSessionsListMyRequest — Retrieves a list of the current user's game sessions
    // GET /session/v1/public/namespaces/{namespace}/users/me/gamesessions
    public class GameSessionsListMyRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string Order { get; set; }
        public string OrderBy { get; set; }
        public string Status { get; set; }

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

        /// <summary>Creates a game session</summary>
        /// <remarks>
        /// <para>Create a game session.</para>
        /// <para>Session configuration "name" is mandatory, the service takes the following values from the session template if not provided in the request:</para>
        /// <para>- type</para>
        /// <para>- joinability</para>
        /// <para>- autoJoin. If enabled (set to true), players provided in the request will automatically joined the initial game session creation. Game session will not send any invite and players dont need to act upon it.</para>
        /// <para>- minPlayers</para>
        /// <para>- maxPlayers</para>
        /// <para>- inviteTimeout</para>
        /// <para>- inactiveTimeout</para>
        /// <para>- attributes</para>
        /// <para>- dsSource</para>
        /// <para>- tieTeamsSessionLifetime</para>
        /// <para>- matchPool</para>
        /// <para>- clientVersion</para>
        /// <para>- deployment</para>
        /// <para>- serverName</para>
        /// <para>- textChat</para>
        /// <para>- autoJoin</para>
        /// <para>- requestedRegions</para>
        /// <para>- preferredClaimKeys</para>
        /// <para>- fallbackClaimKeys</para>
        /// <para>- customURLGRPC</para>
        /// <para>When the tieTeamsSessionLifetime is true, the lifetime of any partyId inside the teams attribute ties to the game session.</para>
        /// <para>Only applies when the teams partyId is a game session.</para>
        /// <para>Session has 2 fields for user status: "status" and "statusV2". The "status" is there for backward-compatibility, so we encourage relying on "statusV2" for the more current statuses.</para>
        /// <para>User statuses:</para>
        /// <para>1. INVITED: by default, to join a session (except session with OPEN joinability or if session configuration has "autoJoin" sets to True) a user will receive an invite. The invitee will have the chance to respond within "inviteTimeout" which you can configure through session configuration.</para>
        /// <para>2. TIMEOUT: when the service invites a user to a session, the user receives a notification. Unless "disableResendInvite" sets to True in the session configuration, the user will also receive invite reminder every 30s until they respond to the invite.</para>
        /// <para>3. REJECTED: when a user rejects an invite. To rejoin an INVITE_ONLY session, they will need to be re-invited and accept the invite.</para>
        /// <para>4. JOINED: there are few ways of a user to join a session, by invite, direct join (depends on session joinability) or join by code. upon invite, once a user accepts an invite, their status changes to JOINED.</para>
        /// <para>5. LEFT: user can leave a session. in case of party, a user can only be in 1 party at a time. therefore when they decide to create or join another party, they will be automatically removed from their initial party and their status will be changed to LEFT.</para>
        /// <para>6. KICKED: only party leader can kick a member.</para>
        /// <para>7. DISCONNECTED: if user still have reserved seat in the session and they disconnect lobby websocket, their status in the session will be changed to DISCONNECTED and field the previousStatus field contains the member's status before they disconnected. the user will be given chance to reconnect within "inactiveTimeout" which you can configure through session configuration.</para>
        /// <para>8. CONNECTED: when a user reconnect their lobby websocket, their status will change from DISCONNECTED to CONNECTED, only if they previously JOINED session. if they were on INVITED state before the disconnect happened, the user's status will return back to INVITED after they reconnect.</para>
        /// <para>9. DROPPED: when "inactiveTimeout" is due and user never re-establish their websocket connection, we will drop them from the session.</para>
        /// <para>10. TERMINATED: only applies to game session. If a game session (match) is ended, DS will end/delete the session and we will mark all remaining users' status to be TERMINATED.</para>
        /// <para>11. CANCELLED: when a session joinability changes to CLOSED, any remaining invites will be canceled.</para>
        /// <para>User is considered as active if they're present in the session, which their status either CONNECTED or JOINED.</para>
        /// <para>User has a reserved seat in the session if their status either INVITED, JOINED, CONNECTED, DISCONNECTED. When user's' status change to other than these mentioned statuses, we will release the seat for other players to occupy.</para>
        /// <para>Managing the relation between session and lobby websocket connection:</para>
        /// <para>- Session relies on lobby to consider player's connection health to our backend. therefore a disruption to lobby websocket will be reflected in the user's status in all of their session(s).</para>
        /// <para>- If user still have a reserved seat in the session and they disconnect lobby websocket, their status in session(s) will be changed to DISCONNECTED and field the previousStatus field contains the member's status before they disconnected. This The previousStatus field tracks the member's status before disconnect; it clears once they reconnect.</para>
        /// <para>- If the disconnected user is the leader of the session they're disconnected from, we will wait until "leaderElectionGracePeriod" is due, to promote the next oldest member as the new leader of the session. You can configure "leaderElectionGracePeriod" through session configuration.</para>
        /// <para>- The user will be given chance to reconnect within "inactiveTimeout" which you can configure through session configuration. If until "inactiveTimeout" is due and the user doesn't reconnect their websocket, they will be removed from session and their status will change to DROPPED. If the dropped user was the leader of the session, we will promote the next oldest member as leader.</para>
        /// <para>- By default, we will update user's status to what it was before disconnect, when the user reconnects lobby websocket, unless "manualRejoin" sets to True in the session configuration. When "manualRejoin" is enabled, after lobby websocket reconnect, the game client will need to manually invoke join session again to rejoin the session.</para>
        /// <para>- If the user was on INVITED state before the disconnect happened, the user's status will return back to INVITED after they reconnect.</para>
        /// <para>When the session type is a DS, a DS creation request will be sent if number of active players reaches session's minPlayers.</para>
        /// <para>Session service has several DSInformation status to track DS request to DS providers:</para>
        /// <para>- NEED_TO_REQUEST: number of active players hasn't reached session's minPlayers therefore DS has not yet requested.</para>
        /// <para>- REQUESTED: DS is being requested to DSMC.</para>
        /// <para>- PREPARING: DS needs to call manual set ready for the game session</para>
        /// <para>- AVAILABLE: DS is ready to use. The DSMC status for this DS is either READY/BUSY.</para>
        /// <para>- FAILED_TO_REQUEST: DSMC fails to spin up a DS for session.</para>
        /// <para>- DS_ERROR: DS provider fails to spin up the DS or the DS itself becomes unreachable</para>
        /// <para>- DS_CANCELLED: when DSMC is preparing the DS, DSMC will give a temporary DS. In this phase, if you delete the game session, the DS request will be canceled.</para>
        /// <para>- ENDED: when a game session (match) has finished and DS has done its job, it will terminate itself.</para>
        /// <para>- UNKNOWN: if any unknown DS status is detected.</para>
        /// <para>DSInformation has 2 fields for DS status: "status" and "statusV2". The "status" is there for backward-compatibility, so we encourage relying on "statusV2" for the more current statuses.</para>
        /// <para>DS Source can be DSMC, AMS or custom. In DSMC, a DS request will be put in queue if they dont have available buffers, and DSMC will let the service knows when they finished spinning it up. While AMS doesn't have a concept of queue. Therefore some "DSInformation.statusV2" only applicable for DSMC.</para>
        /// <para>By default, DS requests are sent to DSMC, but if dsSource is set to "AMS":</para>
        /// <para>- A DS will be requested from AMS instead of DSMC.</para>
        /// <para>- The server will be chosen based on a set of claim keys, in order of preference, to match with fleets.</para>
        /// <para>- The claim key list is built build from the preferredClaimKeys, fallbackClaimKeys, and clientVersion as follows:</para>
        /// <para>[preferredClaimKeys.., clientVersion, fallbackClaimKeys...]</para>
        /// <para>- ttlHours is how long the session will active, only non persistent can use this, max value is 168 hours</para>
        /// <para>for session override, refer to the session customization documentation.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:GAME [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>resolveMaxActiveSession: If true, instead of returning an error when the initial members with status 'JOINED' (AutoJoin) have reached the active session limit, this operation returns success, and those members will become 'INVITED'</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a game session
        // POST /session/v1/public/namespaces/{namespace}/gamesession
        public async Task<SessionModels.ApimodelsGameSessionResponse> CreateAsync(
            GameSessionsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/gamesession")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("resolveMaxActiveSession", req.ResolveMaxActiveSession?.ToString().ToLower())
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsGameSessionResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Queries game sessions using attribute filters</summary>
        /// <remarks>
        /// <para>Query game sessions.</para>
        /// <para>By default, the service returns a list of available game sessions (joinability: open).</para>
        /// <para>Session service tracks DS requests to DS providers using these DSInformation status values:</para>
        /// <para>- NEED_TO_REQUEST: number of active players hasn't reached session's minPlayers, so the service has not yet requested a DS.</para>
        /// <para>- REQUESTED: the service is requesting a DS from DSMC.</para>
        /// <para>- PREPARING: DS needs to call manual set ready for the game session</para>
        /// <para>- AVAILABLE: DS is ready to use. The DSMC status for this DS is either READY/BUSY.</para>
        /// <para>- FAILED_TO_REQUEST: DSMC fails to spin up a DS for session.</para>
        /// <para>- DS_ERROR: DS provider fails to spin up the DS or the DS itself becomes unreachable</para>
        /// <para>- DS_CANCELLED: when DSMC is preparing the DS, DSMC will give a temporary DS. In this phase, deleting the game session cancels the DS request.</para>
        /// <para>- ENDED: when a game session (match) has finished and DS has done its job, it shuts itself down.</para>
        /// <para>- UNKNOWN: if any unknown DS status is detected.</para>
        /// <para>DSInformation has 2 fields for DS status: "status" and "statusV2". The "status" is there for backward-compatibility, therefore we encourage to just rely on "statusV2" for the more updated statuses.</para>
        /// <para>DS Source can be DSMC, AMS or custom. In DSMC, a DS request is queued when no buffers are available, and DSMC notifies the service when the DS is ready. While AMS doesn't have a concept of queue. Therefore some "DSInformation.statusV2" values apply only to DSMC.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ListFiltered — Queries game sessions using attribute filters
        // POST /session/v1/public/namespaces/{namespace}/gamesessions
        public async Task<SessionModels.ApimodelsGameSessionQueryResponse> ListFilteredAsync(
            GameSessionsListFilteredRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/gamesessions")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsGameSessionQueryResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Joins a game session using an invite code</summary>
        /// <remarks>
        /// <para>Join a session by code. The user can join a session as long as the code is valid</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:GAME:PLAYER [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // JoinByCode — Joins a game session using an invite code
        // POST /session/v1/public/namespaces/{namespace}/gamesessions/join/code
        public async Task<SessionModels.ApimodelsGameSessionResponse> JoinByCodeAsync(
            GameSessionsJoinByCodeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/gamesessions/join/code")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsGameSessionResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a game session by server pod name</summary>
        /// <remarks>
        /// <para>Retrieves game session details by pod name.</para>
        /// <para>Session service tracks DS requests to DS providers using these DSInformation status values:</para>
        /// <para>- NEED_TO_REQUEST: number of active players hasn't reached session's minPlayers, so the service has not yet requested a DS.</para>
        /// <para>- REQUESTED: the service is requesting a DS from DSMC.</para>
        /// <para>- PREPARING: DS needs to call manual set ready for the game session</para>
        /// <para>- AVAILABLE: DS is ready to use. The DSMC status for this DS is either READY/BUSY.</para>
        /// <para>- FAILED_TO_REQUEST: DSMC fails to spin up a DS for session.</para>
        /// <para>- DS_ERROR: DS provider fails to spin up the DS or the DS itself becomes unreachable</para>
        /// <para>- DS_CANCELLED: when DSMC is preparing the DS, DSMC will give a temporary DS. In this phase, deleting the game session cancels the DS request.</para>
        /// <para>- ENDED: when a game session (match) has finished and DS has done its job, it shuts itself down.</para>
        /// <para>- UNKNOWN: if any unknown DS status is detected.</para>
        /// <para>DSInformation has 2 fields for DS status: "status" and "statusV2". The "status" is there for backward-compatibility, therefore we encourage to just rely on "statusV2" for the more updated statuses.</para>
        /// <para>DS Source can be DSMC, AMS or custom. In DSMC, a DS request is queued when no buffers are available, and DSMC notifies the service when the DS is ready. While AMS doesn't have a concept of queue. Therefore some "DSInformation.statusV2" values apply only to DSMC.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:GAME [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>podName: Name of the dedicated server pod.</description></item>
        /// </list>
        /// </remarks>
        // GetPod — Retrieves a game session by server pod name
        // GET /session/v1/public/namespaces/{namespace}/gamesessions/servers/{podName}
        public async Task<SessionModels.ApimodelsGameSessionResponse> GetPodAsync(
            GameSessionsGetPodRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/gamesessions/servers/{podName}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("podName", req.PodName)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsGameSessionResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a game session</summary>
        /// <remarks>
        /// <para>Get game session detail.</para>
        /// <para>Session will only be accessible from active players in the session, and client with the permission, except when joinability is OPEN.</para>
        /// <para>Session service tracks DS requests to DS providers using these DSInformation status values:</para>
        /// <para>- NEED_TO_REQUEST: number of active players hasn't reached session's minPlayers, so the service has not yet requested a DS.</para>
        /// <para>- REQUESTED: the service is requesting a DS from DSMC.</para>
        /// <para>- PREPARING: DS needs to call manual set ready for the game session</para>
        /// <para>- AVAILABLE: DS is ready to use. The DSMC status for this DS is either READY/BUSY.</para>
        /// <para>- FAILED_TO_REQUEST: DSMC fails to spin up a DS for session.</para>
        /// <para>- DS_ERROR: DS provider fails to spin up the DS or the DS itself becomes unreachable</para>
        /// <para>- DS_CANCELLED: when DSMC is preparing the DS, DSMC will give a temporary DS. In this phase, deleting the game session cancels the DS request.</para>
        /// <para>- ENDED: when a game session (match) has finished and DS has done its job, it shuts itself down.</para>
        /// <para>- UNKNOWN: if any unknown DS status is detected.</para>
        /// <para>DSInformation has 2 fields for DS status: "status" and "statusV2". The "status" is there for backward-compatibility, therefore we encourage to just rely on "statusV2" for the more updated statuses.</para>
        /// <para>DS Source can be DSMC, AMS or custom. In DSMC, a DS request is queued when no buffers are available, and DSMC notifies the service when the DS is ready. While AMS doesn't have a concept of queue. Therefore some "DSInformation.statusV2" values apply only to DSMC.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:GAME [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>sessionId: Game session ID.</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a game session
        // GET /session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}
        public async Task<SessionModels.ApimodelsGameSessionResponse> GetAsync(
            GameSessionsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("sessionId", req.SessionId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsGameSessionResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a game session</summary>
        /// <remarks>
        /// <para>Updates a game session, this operation overwrites stored game session data.</para>
        /// <para>To update only specified fields, please use the Patch Game Session operation:</para>
        /// <para>method : PATCH</para>
        /// <para>- ttlHours is how long the session remains active, only non persistent can use this, max value is 168 hours</para>
        /// <para>To update DS attributes (clientVersion, deployment, requestedRegions) these take effect only before any DS request; otherwise the service ignores them.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:GAME [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>sessionId: Game session ID.</description></item>
        /// </list>
        /// </remarks>
        // Set — Updates a game session
        // PUT /session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}
        public async Task<SessionModels.ApimodelsGameSessionResponse> SetAsync(
            GameSessionsSetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("sessionId", req.SessionId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsGameSessionResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a game session</summary>
        /// <remarks>
        /// <para>Permanently removes the specified game session.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:GAME [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>sessionId: Game session ID.</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a game session
        // DELETE /session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}
        public async Task DeleteAsync(
            GameSessionsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("sessionId", req.SessionId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Applies partial field updates to the specified game session</summary>
        /// <remarks>
        /// <para>Update specified fields from game session data.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:GAME [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>sessionId: Game session ID.</description></item>
        /// </list>
        /// </remarks>
        // Update — Applies partial field updates to the specified game session
        // PATCH /session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}
        public async Task<SessionModels.ApimodelsGameSessionResponse> UpdateAsync(
            GameSessionsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("sessionId", req.SessionId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsGameSessionResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the backfill ticket ID for a game session</summary>
        /// <remarks>
        /// <para>Update game session backfill ticket id. Will override game session backfill ticket based on given request parameter</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:GAME [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>sessionId: Game session ID.</description></item>
        /// </list>
        /// </remarks>
        // UpdateBackfill — Updates the backfill ticket ID for a game session
        // PUT /session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}/backfill
        public async Task<SessionModels.ApimodelsGameSessionResponse> UpdateBackfillAsync(
            GameSessionsUpdateBackfillRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}/backfill")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("sessionId", req.SessionId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsGameSessionResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Generates an invite code for a game session</summary>
        /// <remarks>
        /// <para>Generate a new code for the game session. Only leader can generate a code.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:GAME [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>sessionId: Game session ID.</description></item>
        /// </list>
        /// </remarks>
        // GenerateCode — Generates an invite code for a game session
        // POST /session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}/code
        public async Task<SessionModels.ApimodelsGameSessionResponse> GenerateCodeAsync(
            GameSessionsGenerateCodeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}/code")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("sessionId", req.SessionId)
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsGameSessionResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Revokes the game session invite code</summary>
        /// <remarks>
        /// <para>Revoke code of the game session. Only leader can revoke a code.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:GAME [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>sessionId: Game session ID.</description></item>
        /// </list>
        /// </remarks>
        // RevokeCode — Revokes the game session invite code
        // DELETE /session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}/code
        public async Task RevokeCodeAsync(
            GameSessionsRevokeCodeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}/code")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("sessionId", req.SessionId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Invites a user to a game session</summary>
        /// <remarks>
        /// <para>Invite a user to a game session.</para>
        /// <para>platformID represents the native platform of the invitee. returns the corresponding native platform user ID.</para>
        /// <para>supported platforms:</para>
        /// <para>- STEAM</para>
        /// <para>- XBOX</para>
        /// <para>- PSN</para>
        /// <para>Metadata is optional parameter sent with the invitation notification but not permanently stored in the game session.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:GAME:PLAYER [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>sessionId: Game session ID.</description></item>
        /// </list>
        /// </remarks>
        // Invite — Invites a user to a game session
        // POST /session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}/invite
        public async Task InviteAsync(
            GameSessionsInviteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}/invite")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("sessionId", req.SessionId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Joins a game session</summary>
        /// <remarks>
        /// <para>Adds the current user to the specified game session.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:GAME:PLAYER [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>sessionId: Game session ID.</description></item>
        /// </list>
        /// </remarks>
        // Join — Joins a game session
        // POST /session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}/join
        public async Task<SessionModels.ApimodelsGameSessionResponse> JoinAsync(
            GameSessionsJoinRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}/join")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("sessionId", req.SessionId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsGameSessionResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Promotes a member to game session leader</summary>
        /// <remarks>
        /// <para>Promote game session member to become the new game session leader.</para>
        /// <para>Supported callers:</para>
        /// <para>- User (game session member) who is the current leader of the game session</para>
        /// <para>- Game Client</para>
        /// <para>- Dedicated Server (DS)</para>
        /// <para>Promotes the leader candidate meeting the following criteria:</para>
        /// <para>- Leader candidate is a member of the game session</para>
        /// <para>- Leader candidate has a "CONNECTED" or "JOINED" status</para>
        /// <para>- If the leader candidate is the current leader, then no promotion occurs</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:GAME [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>sessionId: Game session ID.</description></item>
        /// </list>
        /// </remarks>
        // SetLeader — Promotes a member to game session leader
        // POST /session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}/leader
        public async Task<SessionModels.ApimodelsGameSessionResponse> SetLeaderAsync(
            GameSessionsSetLeaderRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}/leader")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("sessionId", req.SessionId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsGameSessionResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Leaves a game session</summary>
        /// <remarks>
        /// <para>Removes the current user from the specified game session.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:GAME:PLAYER [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>sessionId: Game session ID.</description></item>
        /// </list>
        /// </remarks>
        // Leave — Leaves a game session
        // DELETE /session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}/leave
        public async Task LeaveAsync(
            GameSessionsLeaveRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}/leave")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("sessionId", req.SessionId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Kicks a member from a game session (leader only)</summary>
        /// <remarks>
        /// <para>Kick member from a game session, only leader can kick member.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:GAME:PLAYER [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>memberId: User ID of the member to kick.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>sessionId: Game session ID.</description></item>
        /// </list>
        /// </remarks>
        // Kick — Kicks a member from a game session (leader only)
        // DELETE /session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}/members/{memberId}/kick
        public async Task KickAsync(
            GameSessionsKickRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}/members/{memberId}/kick")
                .WithPathParam("memberId", req.MemberId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("sessionId", req.SessionId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Get password of a password-protected game session.</summary>
        /// <remarks>
        /// <para>Get the plaintext password of a PASSWORD_PROTECTED game session. Only active members of the session may call this endpoint.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:GAME [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Namespace</description></item>
        /// <item><description>sessionId: session ID</description></item>
        /// </list>
        /// </remarks>
        // GetPassword — Get password of a password-protected game session.
        // GET /session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}/password
        public async Task<SessionModels.ApimodelsGetPasswordResponse> GetPasswordAsync(
            GameSessionsGetPasswordRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}/password")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("sessionId", req.SessionId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsGetPasswordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Update password of a password-protected game session.</summary>
        /// <remarks>
        /// <para>Update the password of a PASSWORD_PROTECTED game session. Only the session leader may call this endpoint.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:GAME [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Namespace</description></item>
        /// <item><description>sessionId: session ID</description></item>
        /// </list>
        /// </remarks>
        // UpdatePassword — Update password of a password-protected game session.
        // PUT /session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}/password
        public async Task UpdatePasswordAsync(
            GameSessionsUpdatePasswordRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}/password")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("sessionId", req.SessionId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Rejects a game session invitation</summary>
        /// <remarks>
        /// <para>Reject a game session invitation.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:GAME:PLAYER [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>sessionId: Game session ID.</description></item>
        /// </list>
        /// </remarks>
        // RejectInvitation — Rejects a game session invitation
        // DELETE /session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}/reject
        public async Task RejectInvitationAsync(
            GameSessionsRejectInvitationRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}/reject")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("sessionId", req.SessionId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves the server secret for a game session</summary>
        /// <remarks>
        /// <para>Returns the session secret for use by the game client</para>
        /// <para>constraints</para>
        /// <para>- EnableSecret = true</para>
        /// <para>- Type = "DS"</para>
        /// <para>- the service returns a secret only if enableSecret is true and type is DS</para>
        /// <para>if enableSecret = false</para>
        /// <para>- the service returns an empty secret as 200 OK</para>
        /// <para>Expected caller of this API</para>
        /// <para>- Game Client to get server secret</para>
        /// <para>In the Response you will get following:</para>
        /// <para>200 OK returns the secret string.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:GAME:SECRET [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>sessionId: Game session ID.</description></item>
        /// </list>
        /// </remarks>
        // GetDedicatedServerSecret — Retrieves the server secret for a game session
        // GET /session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}/secret
        public async Task<SessionModels.ApimodelsServerSecret> GetDedicatedServerSecretAsync(
            GameSessionsGetDedicatedServerSecretRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}/secret")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("sessionId", req.SessionId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsServerSecret>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Cancels a game session invitation</summary>
        /// <remarks>
        /// <para>Cancel a game session invitation.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:GAME:PLAYER [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>sessionId: Game session ID.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // CancelInvitation — Cancels a game session invitation
        // DELETE /session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}/users/{userId}/cancel
        public async Task CancelInvitationAsync(
            GameSessionsCancelInvitationRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/gamesessions/{sessionId}/users/{userId}/cancel")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("sessionId", req.SessionId)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves a list of the current user's game sessions</summary>
        /// <remarks>
        /// <para>Query user's game sessions.</para>
        /// <para>By default, the API returns a list of the user's active game sessions (INVITED,JOINED,CONNECTED).</para>
        /// <para>Session service tracks DS requests to DS providers using these DSInformation status values:</para>
        /// <para>- NEED_TO_REQUEST: number of active players hasn't reached session's minPlayers, so the service has not yet requested a DS.</para>
        /// <para>- REQUESTED: the service is requesting a DS from DSMC.</para>
        /// <para>- PREPARING: DS needs to call manual set ready for the game session</para>
        /// <para>- AVAILABLE: DS is ready to use. The DSMC status for this DS is either READY/BUSY.</para>
        /// <para>- FAILED_TO_REQUEST: DSMC fails to spin up a DS for session.</para>
        /// <para>- DS_ERROR: DS provider fails to spin up the DS or the DS itself becomes unreachable</para>
        /// <para>- DS_CANCELLED: when DSMC is preparing the DS, DSMC will give a temporary DS. In this phase, if you delete the game session, the service cancels the DS request.</para>
        /// <para>- ENDED: when a game session (match) has finished and DS has done its job, it will terminate itself.</para>
        /// <para>- UNKNOWN: if any unknown DS status is detected.</para>
        /// <para>DSInformation has 2 fields for DS status: "status" and "statusV2". The "status" is there for backward-compatibility, therefore we encourage to just rely on "statusV2" for the more updated statuses.</para>
        /// <para>DS Source can be DSMC, AMS or custom. In DSMC, a DS request will be put in queue if they dont have available buffers, and DSMC will let the service knows when they finished spinning it up. While AMS doesn't have a concept of queue. Therefore some "DSInformation.statusV2" only applicable for DSMC.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>order: Order of the result. Supported: desc (default), asc</description></item>
        /// <item><description>orderBy: Order result by specific attribute. Supported: createdAt (default), updatedAt</description></item>
        /// <item><description>status: Game session status to filter. supported status: INVITED,JOINED,CONNECTED</description></item>
        /// </list>
        /// </remarks>
        // ListMy — Retrieves a list of the current user's game sessions
        // GET /session/v1/public/namespaces/{namespace}/users/me/gamesessions
        public async Task<SessionModels.ApimodelsGameSessionQueryResponse> ListMyAsync(
            GameSessionsListMyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/users/me/gamesessions")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("order", req.Order)
                .WithQueryParamOptional("orderBy", req.OrderBy)
                .WithQueryParamOptional("status", req.Status)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsGameSessionQueryResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminGameSessionsGetActiveRequest — Retrieves the active session for a member in a configuration
    // GET /session/v1/admin/namespaces/{namespace}/configurations/{name}/memberactivesession/{userId}
    public class AdminGameSessionsGetActiveRequest
    {
        // Required
        public string Name { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGameSessionsGetActiveRequest(string name, string userId)
        {
            Name = name;
            UserId = userId;
        }
    }

    // AdminGameSessionsReconcileActiveCountRequest — Reconciles the max active session count for a configuration template
    // POST /session/v1/admin/namespaces/{namespace}/configurations/{name}/reconcile
    public class AdminGameSessionsReconcileActiveCountRequest
    {
        // Required
        public string Name { get; }
        public SessionModels.ModelsRequestReconcileMaxActiveSession Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGameSessionsReconcileActiveCountRequest(string name, SessionModels.ModelsRequestReconcileMaxActiveSession body)
        {
            Name = name;
            Body = body;
        }
    }

    // AdminGameSessionsListRequest — Lists all game sessions in the namespace
    // GET /session/v1/admin/namespaces/{namespace}/gamesessions
    public class AdminGameSessionsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string ConfigurationName { get; set; }
        public string DsPodName { get; set; }
        public DateTime? FromTime { get; set; }
        public string GameMode { get; set; }
        public string IsPersistent { get; set; }
        public string IsSoftDeleted { get; set; }
        public string Joinability { get; set; }
        public long? Limit { get; set; }
        public string MatchPool { get; set; }
        public string MemberID { get; set; }
        public long? Offset { get; set; }
        public string Order { get; set; }
        public string OrderBy { get; set; }
        public string SessionID { get; set; }
        public string Status { get; set; }
        public string StatusV2 { get; set; }
        public DateTime? ToTime { get; set; }

        public AdminGameSessionsListRequest()
        {
        }
    }

    // AdminGameSessionsListFilteredRequest — Queries game sessions using attribute filters
    // POST /session/v1/admin/namespaces/{namespace}/gamesessions
    public class AdminGameSessionsListFilteredRequest
    {
        // Required
        public Dictionary<string, object> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGameSessionsListFilteredRequest(Dictionary<string, object> body)
        {
            Body = body;
        }
    }

    // AdminGameSessionsBulkDeleteRequest — Deletes game sessions in bulk
    // DELETE /session/v1/admin/namespaces/{namespace}/gamesessions/bulk
    public class AdminGameSessionsBulkDeleteRequest
    {
        // Required
        public SessionModels.ApimodelsDeleteBulkGameSessionRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGameSessionsBulkDeleteRequest(SessionModels.ApimodelsDeleteBulkGameSessionRequest body)
        {
            Body = body;
        }
    }

    // AdminGameSessionsSetDedicatedServerReadyRequest — Sets the DS as ready to accept connections
    // PUT /session/v1/admin/namespaces/{namespace}/gamesessions/{sessionId}/ds
    public class AdminGameSessionsSetDedicatedServerReadyRequest
    {
        // Required
        public string SessionId { get; }
        public SessionModels.ApimodelsSetDSReadyRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGameSessionsSetDedicatedServerReadyRequest(string sessionId, SessionModels.ApimodelsSetDSReadyRequest body)
        {
            SessionId = sessionId;
            Body = body;
        }
    }

    // AdminGameSessionsUpdateDedicatedServerRequest — Updates DS information for a game session asynchronous process
    // PUT /session/v1/admin/namespaces/{namespace}/gamesessions/{sessionId}/dsinformation
    public class AdminGameSessionsUpdateDedicatedServerRequest
    {
        // Required
        public string SessionId { get; }
        public SessionModels.ApimodelsUpdateGamesessionDSInformationRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGameSessionsUpdateDedicatedServerRequest(string sessionId, SessionModels.ApimodelsUpdateGamesessionDSInformationRequest body)
        {
            SessionId = sessionId;
            Body = body;
        }
    }

    // AdminGameSessionsKickRequest — Kicks a member from a game session
    // DELETE /session/v1/admin/namespaces/{namespace}/gamesessions/{sessionId}/members/{memberId}/kick
    public class AdminGameSessionsKickRequest
    {
        // Required
        public string MemberId { get; }
        public string SessionId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGameSessionsKickRequest(string memberId, string sessionId)
        {
            MemberId = memberId;
            SessionId = sessionId;
        }
    }

    // AdminGameSessionsUpdateMemberRequest — Updates the status of a game session member
    // PUT /session/v1/admin/namespaces/{namespace}/gamesessions/{sessionId}/members/{memberId}/status/{statusType}
    public class AdminGameSessionsUpdateMemberRequest
    {
        // Required
        public string MemberId { get; }
        public string SessionId { get; }
        public string StatusType { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGameSessionsUpdateMemberRequest(string memberId, string sessionId, string statusType)
        {
            MemberId = memberId;
            SessionId = sessionId;
            StatusType = statusType;
        }
    }

    // AdminGameSessionsListNativeRequest — Lists native sessions in the namespace
    // GET /session/v1/admin/namespaces/{namespace}/native-sessions
    public class AdminGameSessionsListNativeRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string Order { get; set; }

        public AdminGameSessionsListNativeRequest()
        {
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

        /// <summary>Retrieves the active session for a member in a configuration</summary>
        /// <remarks>
        /// <para>Returns the active session for the specified user in the given configuration template.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:CONFIGURATION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>name: Name of the configuration template.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GetActive — Retrieves the active session for a member in a configuration
        // GET /session/v1/admin/namespaces/{namespace}/configurations/{name}/memberactivesession/{userId}
        public async Task<SessionModels.ModelsMemberActiveSession> GetActiveAsync(
            AdminGameSessionsGetActiveRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/session/v1/admin/namespaces/{namespace}/configurations/{name}/memberactivesession/{userId}")
                .WithPathParam("name", req.Name)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ModelsMemberActiveSession>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Reconciles the max active session count for a configuration template</summary>
        /// <remarks>
        /// <para>Reconciles the max active session count for the given configuration template.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:CONFIGURATION [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>name: Name of the configuration template to reconcile.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ReconcileActiveCount — Reconciles the max active session count for a configuration template
        // POST /session/v1/admin/namespaces/{namespace}/configurations/{name}/reconcile
        public async Task ReconcileActiveCountAsync(
            AdminGameSessionsReconcileActiveCountRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/session/v1/admin/namespaces/{namespace}/configurations/{name}/reconcile")
                .WithPathParam("name", req.Name)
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

        /// <summary>Lists all game sessions in the namespace</summary>
        /// <remarks>
        /// <para>Returns all game sessions in the namespace. Supports filtering by configuration, status, joinability, and member. Use offset and limit parameters to paginate results.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:GAME [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>configurationName: Configuration template name</description></item>
        /// <item><description>dsPodName: Pod name of a dedicated server</description></item>
        /// <item><description>fromTime: Beginning of game session creation time range in RFC 3339 format e.g. 2022-10-21T07:20:50Z</description></item>
        /// <item><description>gameMode: Game mode to filter results by.</description></item>
        /// <item><description>isPersistent: Game session is Persistent. supported: TRUE, FALSE</description></item>
        /// <item><description>isSoftDeleted: Game session is soft deleted. supported: TRUE, FALSE</description></item>
        /// <item><description>joinability: Game session joinability to filter. joinability types: OPEN,CLOSED,INVITE_ONLY,FRIENDS_OF_MEMBERS,FRIENDS_OF_LEADER,FRIENDS_OF_FRIENDS</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>matchPool: Matchmaking pool</description></item>
        /// <item><description>memberID: Member user ID</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>order: Order of the result. Supported: desc (default), asc</description></item>
        /// <item><description>orderBy: Order result by specific attribute. Supported: createdAt (default), updatedAt</description></item>
        /// <item><description>sessionID: Game session ID</description></item>
        /// <item><description>status: Game session status to filter. supported status: NEED_TO_REQUEST,REQUESTED,AVAILABLE,FAILED_TO_REQUEST,DS_ERROR,PREPARING</description></item>
        /// <item><description>statusV2: Game session status to filter. supported status: NEED_TO_REQUEST,REQUESTED,AVAILABLE,FAILED_TO_REQUEST,UNKNOWN,ENDED,DS_ERROR,PREPARING,DS_CANCELLED</description></item>
        /// <item><description>toTime: End of game session creation time range in RFC 3339 format e.g. 2022-10-21T07:20:50Z</description></item>
        /// </list>
        /// </remarks>
        // List — Lists all game sessions in the namespace
        // GET /session/v1/admin/namespaces/{namespace}/gamesessions
        public async Task<SessionModels.ApimodelsGameSessionQueryResponse> ListAsync(
            AdminGameSessionsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/session/v1/admin/namespaces/{namespace}/gamesessions")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("configurationName", req.ConfigurationName)
                .WithQueryParamOptional("dsPodName", req.DsPodName)
                .WithQueryParamOptional("fromTime", req.FromTime?.ToString())
                .WithQueryParamOptional("gameMode", req.GameMode)
                .WithQueryParamOptional("isPersistent", req.IsPersistent)
                .WithQueryParamOptional("isSoftDeleted", req.IsSoftDeleted)
                .WithQueryParamOptional("joinability", req.Joinability)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("matchPool", req.MatchPool)
                .WithQueryParamOptional("memberID", req.MemberID)
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("order", req.Order)
                .WithQueryParamOptional("orderBy", req.OrderBy)
                .WithQueryParamOptional("sessionID", req.SessionID)
                .WithQueryParamOptional("status", req.Status)
                .WithQueryParamOptional("statusV2", req.StatusV2)
                .WithQueryParamOptional("toTime", req.ToTime?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsGameSessionQueryResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Queries game sessions using attribute filters</summary>
        /// <remarks>
        /// <para>Query game sessions by admin.</para>
        /// <para>By default, the service returns a list of available game sessions (joinability: open).</para>
        /// <para>Session service tracks DS requests to DS providers using these DSInformation status values:</para>
        /// <para>- NEED_TO_REQUEST: number of active players hasn't reached session's minPlayers, so the service has not yet requested a DS.</para>
        /// <para>- REQUESTED: the service is requesting a DS from DSMC.</para>
        /// <para>- PREPARING: DS needs to call manual set ready for the game session</para>
        /// <para>- AVAILABLE: DS is ready to use. The DSMC status for this DS is either READY/BUSY.</para>
        /// <para>- FAILED_TO_REQUEST: DSMC fails to spin up a DS for session.</para>
        /// <para>- DS_ERROR: DS provider fails to spin up the DS or the DS itself becomes unreachable</para>
        /// <para>- DS_CANCELLED: when DSMC is preparing the DS, DSMC will give a temporary DS. In this phase, deleting the game session cancels the DS request.</para>
        /// <para>- ENDED: when a game session (match) has finished and DS has done its job, it shuts itself down.</para>
        /// <para>- UNKNOWN: if any unknown DS status is detected.</para>
        /// <para>DSInformation has 2 fields for DS status: "status" and "statusV2". The "status" is there for backward-compatibility, therefore we encourage to just rely on "statusV2" for the more updated statuses.</para>
        /// <para>DS Source can be DSMC, AMS or custom. In DSMC, a DS request is queued when no buffers are available, and DSMC notifies the service when the DS is ready. While AMS doesn't have a concept of queue. Therefore some "DSInformation.statusV2" values apply only to DSMC.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:GAME [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ListFiltered — Queries game sessions using attribute filters
        // POST /session/v1/admin/namespaces/{namespace}/gamesessions
        public async Task<SessionModels.ApimodelsGameSessionQueryResponse> ListFilteredAsync(
            AdminGameSessionsListFilteredRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/session/v1/admin/namespaces/{namespace}/gamesessions")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsGameSessionQueryResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes game sessions in bulk</summary>
        /// <remarks>
        /// <para>Permanently removes multiple game sessions in a single request.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:GAME [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkDelete — Deletes game sessions in bulk
        // DELETE /session/v1/admin/namespaces/{namespace}/gamesessions/bulk
        public async Task<SessionModels.ApimodelsDeleteBulkGameSessionsAPIResponse> BulkDeleteAsync(
            AdminGameSessionsBulkDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/session/v1/admin/namespaces/{namespace}/gamesessions/bulk")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsDeleteBulkGameSessionsAPIResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Sets the DS as ready to accept connections</summary>
        /// <remarks>
        /// <para>When ds_manual_set_ready is true in the session template, the DS must call this operation to notify game clients that it accepts connections.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:GAME [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>sessionId: Game session ID.</description></item>
        /// </list>
        /// </remarks>
        // SetDedicatedServerReady — Sets the DS as ready to accept connections
        // PUT /session/v1/admin/namespaces/{namespace}/gamesessions/{sessionId}/ds
        public async Task SetDedicatedServerReadyAsync(
            AdminGameSessionsSetDedicatedServerReadyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/session/v1/admin/namespaces/{namespace}/gamesessions/{sessionId}/ds")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("sessionId", req.SessionId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Updates DS information for a game session asynchronous process</summary>
        /// <remarks>
        /// <para>Updates DS information for a game session. Used in the custom DS asynchronous flow and called after the service receives a response from the async RPC.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:GAME [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>sessionId: Game session ID.</description></item>
        /// </list>
        /// </remarks>
        // UpdateDedicatedServer — Updates DS information for a game session asynchronous process
        // PUT /session/v1/admin/namespaces/{namespace}/gamesessions/{sessionId}/dsinformation
        public async Task UpdateDedicatedServerAsync(
            AdminGameSessionsUpdateDedicatedServerRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/session/v1/admin/namespaces/{namespace}/gamesessions/{sessionId}/dsinformation")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("sessionId", req.SessionId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Kicks a member from a game session</summary>
        /// <remarks>
        /// <para>Kick member from a game session.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:GAME [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>memberId: User ID of the member to kick.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>sessionId: Game session ID.</description></item>
        /// </list>
        /// </remarks>
        // Kick — Kicks a member from a game session
        // DELETE /session/v1/admin/namespaces/{namespace}/gamesessions/{sessionId}/members/{memberId}/kick
        public async Task KickAsync(
            AdminGameSessionsKickRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/session/v1/admin/namespaces/{namespace}/gamesessions/{sessionId}/members/{memberId}/kick")
                .WithPathParam("memberId", req.MemberId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("sessionId", req.SessionId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Updates the status of a game session member</summary>
        /// <remarks>
        /// <para>Update a game session member status.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:GAME [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>memberId: User ID of the game session member.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>sessionId: Game session ID.</description></item>
        /// <item><description>statusType: Member status to set. Valid values: INVITED, REJECTED, JOINED, LEFT. Lowercase values are automatically converted to uppercase.</description></item>
        /// </list>
        /// </remarks>
        // UpdateMember — Updates the status of a game session member
        // PUT /session/v1/admin/namespaces/{namespace}/gamesessions/{sessionId}/members/{memberId}/status/{statusType}
        public async Task<SessionModels.ApimodelsUpdateGameSessionMemberStatusResponse> UpdateMemberAsync(
            AdminGameSessionsUpdateMemberRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/session/v1/admin/namespaces/{namespace}/gamesessions/{sessionId}/members/{memberId}/status/{statusType}")
                .WithPathParam("memberId", req.MemberId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("sessionId", req.SessionId)
                .WithPathParam("statusType", req.StatusType)
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsUpdateGameSessionMemberStatusResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists native sessions in the namespace</summary>
        /// <remarks>
        /// <para>Returns native platform sessions in the namespace. Use offset and limit parameters to paginate results.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:NATIVE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>order: Order of the result by createdAt. Supported: desc (default), asc</description></item>
        /// </list>
        /// </remarks>
        // ListNative — Lists native sessions in the namespace
        // GET /session/v1/admin/namespaces/{namespace}/native-sessions
        public async Task<SessionModels.ApimodelsNativeSessionPagingResponse> ListNativeAsync(
            AdminGameSessionsListNativeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/session/v1/admin/namespaces/{namespace}/native-sessions")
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

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsNativeSessionPagingResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}