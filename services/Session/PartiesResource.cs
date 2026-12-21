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




    // PartiesJoinByCodeRequest — Joins a party using an invite code
    // POST /session/v1/public/namespaces/{namespace}/parties/users/me/join/code
    public class PartiesJoinByCodeRequest
    {
        // Required
        public SessionModels.ApimodelsJoinByCodeRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public PartiesJoinByCodeRequest(SessionModels.ApimodelsJoinByCodeRequest body)
        {
            Body = body;
        }
    }

    // PartiesGetRequest — Retrieves party details
    // GET /session/v1/public/namespaces/{namespace}/parties/{partyId}
    public class PartiesGetRequest
    {
        // Required
        public string PartyId { get; }

        // Optional
        public string Namespace { get; set; }

        public PartiesGetRequest(string partyId)
        {
            PartyId = partyId;
        }
    }

    // PartiesSetRequest — Updates a party
    // PUT /session/v1/public/namespaces/{namespace}/parties/{partyId}
    public class PartiesSetRequest
    {
        // Required
        public string PartyId { get; }
        public SessionModels.ApimodelsUpdatePartyRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public PartiesSetRequest(string partyId, SessionModels.ApimodelsUpdatePartyRequest body)
        {
            PartyId = partyId;
            Body = body;
        }
    }

    // PartiesUpdateRequest — Applies partial field updates to the specified party
    // PATCH /session/v1/public/namespaces/{namespace}/parties/{partyId}
    public class PartiesUpdateRequest
    {
        // Required
        public string PartyId { get; }
        public SessionModels.ApimodelsUpdatePartyRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public PartiesUpdateRequest(string partyId, SessionModels.ApimodelsUpdatePartyRequest body)
        {
            PartyId = partyId;
            Body = body;
        }
    }

    // PartiesGenerateCodeRequest — Generates an invite code for a party
    // POST /session/v1/public/namespaces/{namespace}/parties/{partyId}/code
    public class PartiesGenerateCodeRequest
    {
        // Required
        public string PartyId { get; }

        // Optional
        public string Namespace { get; set; }

        public PartiesGenerateCodeRequest(string partyId)
        {
            PartyId = partyId;
        }
    }

    // PartiesRevokeCodeRequest — Revokes the party invite code
    // DELETE /session/v1/public/namespaces/{namespace}/parties/{partyId}/code
    public class PartiesRevokeCodeRequest
    {
        // Required
        public string PartyId { get; }

        // Optional
        public string Namespace { get; set; }

        public PartiesRevokeCodeRequest(string partyId)
        {
            PartyId = partyId;
        }
    }

    // PartiesInviteRequest — Invites a user to a party
    // POST /session/v1/public/namespaces/{namespace}/parties/{partyId}/invite
    public class PartiesInviteRequest
    {
        // Required
        public string PartyId { get; }
        public SessionModels.ApimodelsSessionInviteRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public PartiesInviteRequest(string partyId, SessionModels.ApimodelsSessionInviteRequest body)
        {
            PartyId = partyId;
            Body = body;
        }
    }

    // PartiesSetLeaderRequest — Promotes a new party leader for the specified party
    // POST /session/v1/public/namespaces/{namespace}/parties/{partyId}/leader
    public class PartiesSetLeaderRequest
    {
        // Required
        public string PartyId { get; }
        public SessionModels.ApimodelsPromoteLeaderRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public PartiesSetLeaderRequest(string partyId, SessionModels.ApimodelsPromoteLeaderRequest body)
        {
            PartyId = partyId;
            Body = body;
        }
    }

    // PartiesGetPasswordRequest — Get password of a password-protected party.
    // GET /session/v1/public/namespaces/{namespace}/parties/{partyId}/password
    public class PartiesGetPasswordRequest
    {
        // Required
        public string PartyId { get; }

        // Optional
        public string Namespace { get; set; }

        public PartiesGetPasswordRequest(string partyId)
        {
            PartyId = partyId;
        }
    }

    // PartiesUpdatePasswordRequest — Update password of a password-protected party.
    // PUT /session/v1/public/namespaces/{namespace}/parties/{partyId}/password
    public class PartiesUpdatePasswordRequest
    {
        // Required
        public string PartyId { get; }
        public SessionModels.ApimodelsUpdatePasswordRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public PartiesUpdatePasswordRequest(string partyId, SessionModels.ApimodelsUpdatePasswordRequest body)
        {
            PartyId = partyId;
            Body = body;
        }
    }

    // PartiesJoinRequest — Joins a party by invitation or open joinability
    // POST /session/v1/public/namespaces/{namespace}/parties/{partyId}/users/me/join
    public class PartiesJoinRequest
    {
        // Required
        public string PartyId { get; }
        public SessionModels.ApimodelsJoinSessionRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public PartiesJoinRequest(string partyId, SessionModels.ApimodelsJoinSessionRequest body)
        {
            PartyId = partyId;
            Body = body;
        }
    }

    // PartiesLeaveRequest — Leaves the specified party
    // DELETE /session/v1/public/namespaces/{namespace}/parties/{partyId}/users/me/leave
    public class PartiesLeaveRequest
    {
        // Required
        public string PartyId { get; }

        // Optional
        public string Namespace { get; set; }

        public PartiesLeaveRequest(string partyId)
        {
            PartyId = partyId;
        }
    }

    // PartiesRejectInvitationRequest — Rejects an invitation to the specified party
    // DELETE /session/v1/public/namespaces/{namespace}/parties/{partyId}/users/me/reject
    public class PartiesRejectInvitationRequest
    {
        // Required
        public string PartyId { get; }

        // Optional
        public string Namespace { get; set; }

        public PartiesRejectInvitationRequest(string partyId)
        {
            PartyId = partyId;
        }
    }

    // PartiesCancelInvitationRequest — Cancels a pending invitation for the specified user
    // DELETE /session/v1/public/namespaces/{namespace}/parties/{partyId}/users/{userId}/cancel
    public class PartiesCancelInvitationRequest
    {
        // Required
        public string PartyId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public PartiesCancelInvitationRequest(string partyId, string userId)
        {
            PartyId = partyId;
            UserId = userId;
        }
    }

    // PartiesKickRequest — Kicks the specified player from the party
    // DELETE /session/v1/public/namespaces/{namespace}/parties/{partyId}/users/{userId}/kick
    public class PartiesKickRequest
    {
        // Required
        public string PartyId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public PartiesKickRequest(string partyId, string userId)
        {
            PartyId = partyId;
            UserId = userId;
        }
    }

    // PartiesCreateRequest — Creates a new party and adds the requester as leader
    // POST /session/v1/public/namespaces/{namespace}/party
    public class PartiesCreateRequest
    {
        // Required
        public SessionModels.ApimodelsCreatePartyRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public PartiesCreateRequest(SessionModels.ApimodelsCreatePartyRequest body)
        {
            Body = body;
        }
    }

    // PartiesListMyRequest — Retrieves a list of the current user's parties
    // GET /session/v1/public/namespaces/{namespace}/users/me/parties
    public class PartiesListMyRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string Order { get; set; }
        public string OrderBy { get; set; }
        public string Status { get; set; }

        public PartiesListMyRequest()
        {
        }
    }


    // PartiesResource — public-scoped parties operations.
    public class PartiesResource
    {
        private readonly IAccelByteInstance _sdk;

        public PartiesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Joins a party using an invite code</summary>
        /// <remarks>
        /// <para>Join a party by code. The user can join a party as long as the code is valid</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:PARTY:PLAYER [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // JoinByCode — Joins a party using an invite code
        // POST /session/v1/public/namespaces/{namespace}/parties/users/me/join/code
        public async Task<SessionModels.ApimodelsPartySessionResponse> JoinByCodeAsync(
            PartiesJoinByCodeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/parties/users/me/join/code")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsPartySessionResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves party details</summary>
        /// <remarks>
        /// <para>Returns details for the specified party, including members and configuration.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:PARTY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>partyId: Party ID to retrieve.</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves party details
        // GET /session/v1/public/namespaces/{namespace}/parties/{partyId}
        public async Task<SessionModels.ApimodelsPartySessionResponse> GetAsync(
            PartiesGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/parties/{partyId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("partyId", req.PartyId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsPartySessionResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a party</summary>
        /// <remarks>
        /// <para>Updates party data, this operation overwrites the stored party data.</para>
        /// <para>Only the party's leader can update the join type.</para>
        /// <para>To update only specified fields, please use the Patch Party operation:</para>
        /// <para>method: PATCH</para>
        /// <para>Reserved attributes key:</para>
        /// <para>1. preference: used to store preference of the leader and this is non-replaceable to keep the initial behavior of</para>
        /// <para>the session regardless the leader changes.</para>
        /// <para>2. NATIVESESSIONTITLE: used for session sync, to define name of session displayed on PlayStation system UI.</para>
        /// <para>- ttlHours is how long the session will active, max value is 168 hours</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:PARTY [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>partyId: Party ID to update.</description></item>
        /// </list>
        /// </remarks>
        // Set — Updates a party
        // PUT /session/v1/public/namespaces/{namespace}/parties/{partyId}
        public async Task<SessionModels.ApimodelsPartySessionResponse> SetAsync(
            PartiesSetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/parties/{partyId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("partyId", req.PartyId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsPartySessionResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Applies partial field updates to the specified party</summary>
        /// <remarks>
        /// <para>Update specified fields from party data. Note: Only the party's leader can update the join type.</para>
        /// <para>Reserved attributes key:</para>
        /// <para>1. preference: used to store preference of the leader and this is non-replaceable to keep the initial behavior of</para>
        /// <para>the session regardless the leader changes.</para>
        /// <para>2. NATIVESESSIONTITLE: used for session sync, to define name of session displayed on PlayStation system UI.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:PARTY [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>partyId: Party ID to update.</description></item>
        /// </list>
        /// </remarks>
        // Update — Applies partial field updates to the specified party
        // PATCH /session/v1/public/namespaces/{namespace}/parties/{partyId}
        public async Task<SessionModels.ApimodelsPartySessionResponse> UpdateAsync(
            PartiesUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/parties/{partyId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("partyId", req.PartyId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsPartySessionResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Generates an invite code for a party</summary>
        /// <remarks>
        /// <para>Generate a new code for the party. Only leader can generate a code.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:PARTY [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>partyId: Party ID to generate invite code for.</description></item>
        /// </list>
        /// </remarks>
        // GenerateCode — Generates an invite code for a party
        // POST /session/v1/public/namespaces/{namespace}/parties/{partyId}/code
        public async Task<SessionModels.ApimodelsPartySessionResponse> GenerateCodeAsync(
            PartiesGenerateCodeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/parties/{partyId}/code")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("partyId", req.PartyId)
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsPartySessionResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Revokes the party invite code</summary>
        /// <remarks>
        /// <para>Revoke code of the party. Only leader can revoke a code.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:PARTY [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>partyId: Party ID to revoke invite code for.</description></item>
        /// </list>
        /// </remarks>
        // RevokeCode — Revokes the party invite code
        // DELETE /session/v1/public/namespaces/{namespace}/parties/{partyId}/code
        public async Task RevokeCodeAsync(
            PartiesRevokeCodeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/parties/{partyId}/code")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("partyId", req.PartyId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Invites a user to a party</summary>
        /// <remarks>
        /// <para>Invite a user to a party.</para>
        /// <para>platformID represents the native platform of the invitee. returns the corresponding native platform user ID.</para>
        /// <para>supported platforms:</para>
        /// <para>- STEAM</para>
        /// <para>- XBOX</para>
        /// <para>- PSN</para>
        /// <para>Metadata is optional parameter sent with the invitation notification but not permanently stored in the party.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:PARTY:PLAYER [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>partyId: Party ID to invite the user to.</description></item>
        /// </list>
        /// </remarks>
        // Invite — Invites a user to a party
        // POST /session/v1/public/namespaces/{namespace}/parties/{partyId}/invite
        public async Task<SessionModels.ApimodelsSessionInviteResponse> InviteAsync(
            PartiesInviteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/parties/{partyId}/invite")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("partyId", req.PartyId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsSessionInviteResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Promotes a new party leader for the specified party</summary>
        /// <remarks>
        /// <para>Promotes a party member to be a party leader. Only leader can promote a new leader.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:PARTY [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>partyId: Unique identifier of the party, in UUID format.</description></item>
        /// </list>
        /// </remarks>
        // SetLeader — Promotes a new party leader for the specified party
        // POST /session/v1/public/namespaces/{namespace}/parties/{partyId}/leader
        public async Task<SessionModels.ApimodelsPartySessionResponse> SetLeaderAsync(
            PartiesSetLeaderRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/parties/{partyId}/leader")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("partyId", req.PartyId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsPartySessionResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Get password of a password-protected party.</summary>
        /// <remarks>
        /// <para>Get the plaintext password of a PASSWORD_PROTECTED party. Only active members of the party may call this endpoint.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:PARTY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Namespace</description></item>
        /// <item><description>partyId: Party ID</description></item>
        /// </list>
        /// </remarks>
        // GetPassword — Get password of a password-protected party.
        // GET /session/v1/public/namespaces/{namespace}/parties/{partyId}/password
        public async Task<SessionModels.ApimodelsGetPasswordResponse> GetPasswordAsync(
            PartiesGetPasswordRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/parties/{partyId}/password")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("partyId", req.PartyId)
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

        /// <summary>Update password of a password-protected party.</summary>
        /// <remarks>
        /// <para>Update the password of a PASSWORD_PROTECTED party. Only the party leader may call this endpoint.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:PARTY [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Namespace</description></item>
        /// <item><description>partyId: Party ID</description></item>
        /// </list>
        /// </remarks>
        // UpdatePassword — Update password of a password-protected party.
        // PUT /session/v1/public/namespaces/{namespace}/parties/{partyId}/password
        public async Task UpdatePasswordAsync(
            PartiesUpdatePasswordRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/parties/{partyId}/password")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("partyId", req.PartyId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Joins a party by invitation or open joinability</summary>
        /// <remarks>
        /// <para>Join a party. The user can join a party by accepting an invitation, or join any party with an "open" joinable setting.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:PARTY:PLAYER [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>partyId: Unique identifier of the party, in UUID format.</description></item>
        /// </list>
        /// </remarks>
        // Join — Joins a party by invitation or open joinability
        // POST /session/v1/public/namespaces/{namespace}/parties/{partyId}/users/me/join
        public async Task<SessionModels.ApimodelsPartySessionResponse> JoinAsync(
            PartiesJoinRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/parties/{partyId}/users/me/join")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("partyId", req.PartyId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsPartySessionResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Leaves the specified party</summary>
        /// <remarks>
        /// <para>Removes the current user from the specified party.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:PARTY:PLAYER [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>partyId: Unique identifier of the party, in UUID format.</description></item>
        /// </list>
        /// </remarks>
        // Leave — Leaves the specified party
        // DELETE /session/v1/public/namespaces/{namespace}/parties/{partyId}/users/me/leave
        public async Task LeaveAsync(
            PartiesLeaveRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/parties/{partyId}/users/me/leave")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("partyId", req.PartyId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Rejects an invitation to the specified party</summary>
        /// <remarks>
        /// <para>Rejects a pending invitation to the specified party for the current user.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:PARTY:PLAYER [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>partyId: Unique identifier of the party, in UUID format.</description></item>
        /// </list>
        /// </remarks>
        // RejectInvitation — Rejects an invitation to the specified party
        // DELETE /session/v1/public/namespaces/{namespace}/parties/{partyId}/users/me/reject
        public async Task RejectInvitationAsync(
            PartiesRejectInvitationRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/parties/{partyId}/users/me/reject")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("partyId", req.PartyId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Cancels a pending invitation for the specified user</summary>
        /// <remarks>
        /// <para>Cancels a pending party invitation for the specified user.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:PARTY:PLAYER [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>partyId: Unique identifier of the party, in UUID format.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // CancelInvitation — Cancels a pending invitation for the specified user
        // DELETE /session/v1/public/namespaces/{namespace}/parties/{partyId}/users/{userId}/cancel
        public async Task CancelInvitationAsync(
            PartiesCancelInvitationRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/parties/{partyId}/users/{userId}/cancel")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("partyId", req.PartyId)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Kicks the specified player from the party</summary>
        /// <remarks>
        /// <para>Kick a player from a party. Requires invoker to be the party leader.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:PARTY:PLAYER [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>partyId: Unique identifier of the party, in UUID format.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Kick — Kicks the specified player from the party
        // DELETE /session/v1/public/namespaces/{namespace}/parties/{partyId}/users/{userId}/kick
        public async Task<SessionModels.ApimodelsKickResponse> KickAsync(
            PartiesKickRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/parties/{partyId}/users/{userId}/kick")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("partyId", req.PartyId)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsKickResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a new party and adds the requester as leader</summary>
        /// <remarks>
        /// <para>The service generates a join code automatically when the party is joinable.</para>
        /// <para>A user can be in 1 party at a time, so the service removes the requester from their previous party (if any) and adds them to this newly created party as leader.</para>
        /// <para>Session configuration name is optional.</para>
        /// <para>Default configuration name if empty:</para>
        /// <para>{</para>
        /// <para>"name": "default",</para>
        /// <para>"type": "NONE",</para>
        /// <para>"joinability": "OPEN",</para>
        /// <para>"minPlayers": 1,</para>
        /// <para>"maxPlayers": 8,</para>
        /// <para>"inviteTimeout": 60,</para>
        /// <para>"inactiveTimeout": 60,</para>
        /// <para>"textChat": false</para>
        /// <para>}</para>
        /// <para>When the caller provides a session configuration name, the service refers to the template for these empty fields:</para>
        /// <para>- textChat</para>
        /// <para>- minPlayers</para>
        /// <para>- maxPlayers</para>
        /// <para>- inviteTimeout</para>
        /// <para>- inactiveTimeout</para>
        /// <para>- type</para>
        /// <para>- joinability</para>
        /// <para>- configurationName</para>
        /// <para>- attributes</para>
        /// <para>Supported platforms:</para>
        /// <para>1. STEAM</para>
        /// <para>2. PSN</para>
        /// <para>3. XBOX</para>
        /// <para>Reserved attributes key:</para>
        /// <para>1. preference: used to store preference of the leader and this is non-replaceable and keeps the initial behavior of</para>
        /// <para>the session regardless the leader changes.</para>
        /// <para>2. NATIVESESSIONTITLE: used for session sync, to define name of session displayed on PlayStation system UI.</para>
        /// <para>Session has 2 fields for user status: "status" and "statusV2". The "status" is there for backward-compatibility, therefore we encourage to just rely on "statusV2" for the more updated statuses.</para>
        /// <para>User statuses:</para>
        /// <para>1. INVITED: by default, to join a session (except session with OPEN joinability or if session configuration has "autoJoin" sets to True) a user will receive an invite. The invitee will have the chance to respond within "inviteTimeout" which you can configure through session configuration.</para>
        /// <para>2. TIMEOUT: when a user is invited to a session, they will receive an invite. Unless "disableResendInvite" sets to True in the session configuration, the user will also receive invite reminder every 30s until they respond to the invite.</para>
        /// <para>3. REJECTED: when a user rejects an invite. To rejoin an INVITE_ONLY session, they will need to be re-invited and accept the invite.</para>
        /// <para>4. JOINED: there are few ways of a user to join a session, by invite, direct join (depends on session joinability) or join by code. upon invite, once a user accepts an invite, their status will be changed to JOINED.</para>
        /// <para>5. LEFT: user can leave a session. in case of party, a user can only be in 1 party at a time. therefore when they decide to create or join another party, they will be automatically removed from their initial party and their status will be changed to LEFT.</para>
        /// <para>6. KICKED: only party leader can kick a member.</para>
        /// <para>7. DISCONNECTED: if user still have reserved seat in the session and they disconnect lobby websocket, their status in the session will be changed to DISCONNECTED and field "members.previousStatus" of that user will contains the initial status before they disconnect lobby websocket. the user will be given chance to reconnect within "inactiveTimeout" which you can configure through session configuration.</para>
        /// <para>8. CONNECTED: when a user reconnect their lobby websocket, their status will change from DISCONNECTED to CONNECTED, only if they previously JOINED session. if they were on INVITED state before the disconnect happened, the user's status will return back to INVITED after they reconnect.</para>
        /// <para>9. DROPPED: when "inactiveTimeout" is due and user never re-establish their websocket connection, we will drop them from the session.</para>
        /// <para>10. TERMINATED: only applies to game session. If a game session (match) is ended, DS will end/delete the session and we will mark all remaining users' status to be TERMINATED.</para>
        /// <para>11. CANCELLED: when a session joinability changes to CLOSED, any remaining invites will be canceled.</para>
        /// <para>User is considered as active if they're present in the session, which their status either CONNECTED or JOINED.</para>
        /// <para>User has a reserved seat in the session if their status either INVITED, JOINED, CONNECTED, DISCONNECTED. When user's' status change to other than these mentioned statuses, we will release the seat for other players to occupy.</para>
        /// <para>Managing the relation between session and lobby websocket connection:</para>
        /// <para>- Session relies on lobby to consider player's connection health to our backend. therefore a disruption to lobby websocket will be reflected in the user's status in all of their session(s).</para>
        /// <para>- If user still have a reserved seat in the session and they disconnect lobby websocket, their status in session(s) will be changed to DISCONNECTED and field "members.previousStatus" of that user will contains the initial status before they disconnect lobby websocket. This "members.previousStatus" used to track user's previous status before they disconnect websocket, since we still reserve a seat for them, therefore this field will be empty again after they websocket.</para>
        /// <para>- If the disconnected user is the leader of the session they're disconnected from, we will wait until "leaderElectionGracePeriod" is due, to promote the next oldest member as the new leader of the session. You can configure "leaderElectionGracePeriod" through session configuration.</para>
        /// <para>- The user will be given chance to reconnect within "inactiveTimeout" which you can configure through session configuration. If until "inactiveTimeout" is due and the user doesn't reconnect their websocket, they will be removed from session and their status will change to DROPPED. If the dropped user was the leader of the session, we will promote the next oldest member as leader.</para>
        /// <para>- By default, we will update user's status to what it was before disconnect, when the user reconnects lobby websocket, unless "manualRejoin" sets to True in the session configuration. When "manualRejoin" is enabled, after lobby websocket reconnect, the game client will need to manually invoke join session again to rejoin the session.</para>
        /// <para>- If the user was on INVITED state before the disconnect happened, the user's status will return back to INVITED after they reconnect.</para>
        /// <para>- ttlHours is how long the session will active, max value is 168 hours</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:PARTY [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a new party and adds the requester as leader
        // POST /session/v1/public/namespaces/{namespace}/party
        public async Task<SessionModels.ApimodelsPartySessionResponse> CreateAsync(
            PartiesCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/party")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsPartySessionResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a list of the current user's parties</summary>
        /// <remarks>
        /// <para>Query user's parties. By default, API will return a list of user's active parties.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>order: Order of the result. Supported: desc (default), asc</description></item>
        /// <item><description>orderBy: Order result by specific attribute. Supported: createdAt (default), updatedAt</description></item>
        /// <item><description>status: User status to filter. supported status: INVITED,JOINED,CONNECTED,DISCONNECT</description></item>
        /// </list>
        /// </remarks>
        // ListMy — Retrieves a list of the current user's parties
        // GET /session/v1/public/namespaces/{namespace}/users/me/parties
        public async Task<SessionModels.ApimodelsPartyQueryResponse> ListMyAsync(
            PartiesListMyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/users/me/parties")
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

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsPartyQueryResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminPartiesSearchRequest — Queries parties in the namespace
    // GET /session/v1/admin/namespaces/{namespace}/parties
    public class AdminPartiesSearchRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string ConfigurationName { get; set; }
        public DateTime? FromTime { get; set; }
        public string IsSoftDeleted { get; set; }
        public string Joinability { get; set; }
        public string Key { get; set; }
        public string LeaderID { get; set; }
        public long? Limit { get; set; }
        public string MemberID { get; set; }
        public string MemberStatus { get; set; }
        public long? Offset { get; set; }
        public string Order { get; set; }
        public string OrderBy { get; set; }
        public string PartyID { get; set; }
        public DateTime? ToTime { get; set; }
        public string Value { get; set; }

        public AdminPartiesSearchRequest()
        {
        }
    }

    // AdminPartiesBulkDeleteRequest — Deletes parties in bulk
    // DELETE /session/v1/admin/namespaces/{namespace}/parties/bulk
    public class AdminPartiesBulkDeleteRequest
    {
        // Required
        public SessionModels.ApimodelsDeleteBulkPartySessionRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPartiesBulkDeleteRequest(SessionModels.ApimodelsDeleteBulkPartySessionRequest body)
        {
            Body = body;
        }
    }

    // AdminPartiesSyncNativeRequest — Syncs the user's active party session to the native platform
    // POST /session/v1/admin/namespaces/{namespace}/users/{userId}/native-sync
    public class AdminPartiesSyncNativeRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPartiesSyncNativeRequest(string userId)
        {
            UserId = userId;
        }
    }


    // AdminPartiesResource — admin-scoped parties operations.
    public class AdminPartiesResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminPartiesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Queries parties in the namespace</summary>
        /// <remarks>
        /// <para>Returns parties in the namespace matching the specified criteria. Use offset and limit parameters to paginate results.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:PARTY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>configurationName: Configuration template name</description></item>
        /// <item><description>fromTime: Beginning of party creation time range in RFC 3339 format e.g. 2022-10-21T07:20:50Z</description></item>
        /// <item><description>isSoftDeleted: Game session is soft deleted. supported: TRUE, FALSE</description></item>
        /// <item><description>joinability: Game session joinability to filter. joinability types: OPEN,CLOSED,INVITE_ONLY,FRIENDS_OF_MEMBERS,FRIENDS_OF_LEADER,FRIENDS_OF_FRIENDS</description></item>
        /// <item><description>key: Attribute key</description></item>
        /// <item><description>leaderID: User ID of the party leader to filter by.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>memberID: User ID of the party member to filter by.</description></item>
        /// <item><description>memberStatus: Member status to filter by.</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>order: Order of the result. Supported: desc (default), asc</description></item>
        /// <item><description>orderBy: Order result by specific attribute. Supported: createdAt (default), updatedAt</description></item>
        /// <item><description>partyID: Party ID to filter results by.</description></item>
        /// <item><description>toTime: End of party creation time range in RFC 3339 format e.g. 2022-10-21T07:20:50Z</description></item>
        /// <item><description>value: Attribute value</description></item>
        /// </list>
        /// </remarks>
        // Search — Queries parties in the namespace
        // GET /session/v1/admin/namespaces/{namespace}/parties
        public async Task<SessionModels.ApimodelsPartyQueryResponse> SearchAsync(
            AdminPartiesSearchRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/session/v1/admin/namespaces/{namespace}/parties")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("configurationName", req.ConfigurationName)
                .WithQueryParamOptional("fromTime", req.FromTime?.ToString())
                .WithQueryParamOptional("isSoftDeleted", req.IsSoftDeleted)
                .WithQueryParamOptional("joinability", req.Joinability)
                .WithQueryParamOptional("key", req.Key)
                .WithQueryParamOptional("leaderID", req.LeaderID)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("memberID", req.MemberID)
                .WithQueryParamOptional("memberStatus", req.MemberStatus)
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("order", req.Order)
                .WithQueryParamOptional("orderBy", req.OrderBy)
                .WithQueryParamOptional("partyID", req.PartyID)
                .WithQueryParamOptional("toTime", req.ToTime?.ToString())
                .WithQueryParamOptional("value", req.Value)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsPartyQueryResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes parties in bulk</summary>
        /// <remarks>
        /// <para>Permanently removes multiple parties in a single request.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:PARTY [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkDelete — Deletes parties in bulk
        // DELETE /session/v1/admin/namespaces/{namespace}/parties/bulk
        public async Task<SessionModels.ApimodelsDeleteBulkPartySessionsAPIResponse> BulkDeleteAsync(
            AdminPartiesBulkDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/session/v1/admin/namespaces/{namespace}/parties/bulk")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsDeleteBulkPartySessionsAPIResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Syncs the user's active party session to the native platform</summary>
        /// <remarks>
        /// <para>Trigger user's active party session to native platform.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:NATIVE:SYNC [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // SyncNative — Syncs the user's active party session to the native platform
        // POST /session/v1/admin/namespaces/{namespace}/users/{userId}/native-sync
        public async Task SyncNativeAsync(
            AdminPartiesSyncNativeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/session/v1/admin/namespaces/{namespace}/users/{userId}/native-sync")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

    }
}