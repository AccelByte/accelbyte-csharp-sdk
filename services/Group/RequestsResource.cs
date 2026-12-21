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
using GroupModels = AccelByte.SDK.Services.Group.Models;

namespace AccelByte.SDK.Services.Group
{




    // RequestsAcceptInvitationV1Request — Accepts a group invitation
    // POST /group/v1/public/namespaces/{namespace}/groups/{groupId}/invite/accept
    public class RequestsAcceptInvitationV1Request
    {
        // Required
        public string GroupId { get; }

        // Optional
        public string Namespace { get; set; }

        public RequestsAcceptInvitationV1Request(string groupId)
        {
            GroupId = groupId;
        }
    }

    // RequestsRejectInvitationV1Request — Rejects a group invitation
    // POST /group/v1/public/namespaces/{namespace}/groups/{groupId}/invite/reject
    public class RequestsRejectInvitationV1Request
    {
        // Required
        public string GroupId { get; }

        // Optional
        public string Namespace { get; set; }

        public RequestsRejectInvitationV1Request(string groupId)
        {
            GroupId = groupId;
        }
    }

    // RequestsJoinV1Request — Joins a group or submits a join request
    // POST /group/v1/public/namespaces/{namespace}/groups/{groupId}/join
    public class RequestsJoinV1Request
    {
        // Required
        public string GroupId { get; }

        // Optional
        public string Namespace { get; set; }

        public RequestsJoinV1Request(string groupId)
        {
            GroupId = groupId;
        }
    }

    // RequestsCancelInvitationV1Request — Cancels a join request
    // POST /group/v1/public/namespaces/{namespace}/groups/{groupId}/join/cancel
    public class RequestsCancelInvitationV1Request
    {
        // Required
        public string GroupId { get; }

        // Optional
        public string Namespace { get; set; }

        public RequestsCancelInvitationV1Request(string groupId)
        {
            GroupId = groupId;
        }
    }

    // RequestsListJoinsV1Request — Lists join requests for a group
    // GET /group/v1/public/namespaces/{namespace}/groups/{groupId}/join/request
    public class RequestsListJoinsV1Request
    {
        // Required
        public string GroupId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public RequestsListJoinsV1Request(string groupId)
        {
            GroupId = groupId;
        }
    }

    // RequestsListInvitationRequest — Lists group invitations for the current user
    // GET /group/v1/public/namespaces/{namespace}/users/me/invite/request
    public class RequestsListInvitationRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public RequestsListInvitationRequest()
        {
        }
    }

    // RequestsInviteV1Request — Invites a user to a group
    // POST /group/v1/public/namespaces/{namespace}/users/{userId}/invite
    public class RequestsInviteV1Request
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public RequestsInviteV1Request(string userId)
        {
            UserId = userId;
        }
    }

    // RequestsAcceptJoinV1Request — Accepts a join request from a user
    // POST /group/v1/public/namespaces/{namespace}/users/{userId}/join/accept
    public class RequestsAcceptJoinV1Request
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public RequestsAcceptJoinV1Request(string userId)
        {
            UserId = userId;
        }
    }

    // RequestsRejectJoinV1Request — Rejects a join request from a user
    // POST /group/v1/public/namespaces/{namespace}/users/{userId}/join/reject
    public class RequestsRejectJoinV1Request
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public RequestsRejectJoinV1Request(string userId)
        {
            UserId = userId;
        }
    }

    // RequestsAcceptInvitationRequest — Accepts a group invitation
    // POST /group/v2/public/namespaces/{namespace}/groups/{groupId}/invite/accept
    public class RequestsAcceptInvitationRequest
    {
        // Required
        public string GroupId { get; }

        // Optional
        public string Namespace { get; set; }

        public RequestsAcceptInvitationRequest(string groupId)
        {
            GroupId = groupId;
        }
    }

    // RequestsRejectInvitationRequest — Rejects a group invitation
    // POST /group/v2/public/namespaces/{namespace}/groups/{groupId}/invite/reject
    public class RequestsRejectInvitationRequest
    {
        // Required
        public string GroupId { get; }

        // Optional
        public string Namespace { get; set; }

        public RequestsRejectInvitationRequest(string groupId)
        {
            GroupId = groupId;
        }
    }

    // RequestsListInvitationsRequest — Lists invite requests for a group
    // GET /group/v2/public/namespaces/{namespace}/groups/{groupId}/invite/request
    public class RequestsListInvitationsRequest
    {
        // Required
        public string GroupId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public RequestsListInvitationsRequest(string groupId)
        {
            GroupId = groupId;
        }
    }

    // RequestsJoinRequest — Joins a group or submits a join request
    // POST /group/v2/public/namespaces/{namespace}/groups/{groupId}/join
    public class RequestsJoinRequest
    {
        // Required
        public string GroupId { get; }

        // Optional
        public string Namespace { get; set; }

        public RequestsJoinRequest(string groupId)
        {
            GroupId = groupId;
        }
    }

    // RequestsListJoinsRequest — Lists join requests for a group
    // GET /group/v2/public/namespaces/{namespace}/groups/{groupId}/join/request
    public class RequestsListJoinsRequest
    {
        // Required
        public string GroupId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public RequestsListJoinsRequest(string groupId)
        {
            GroupId = groupId;
        }
    }

    // RequestsListMyJoinRequestsRequest — Lists the current user's join requests
    // GET /group/v2/public/namespaces/{namespace}/users/me/join/request
    public class RequestsListMyJoinRequestsRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public RequestsListMyJoinRequestsRequest()
        {
        }
    }

    // RequestsInviteRequest — Invites a user to a group
    // POST /group/v2/public/namespaces/{namespace}/users/{userId}/groups/{groupId}/invite
    public class RequestsInviteRequest
    {
        // Required
        public string GroupId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public RequestsInviteRequest(string groupId, string userId)
        {
            GroupId = groupId;
            UserId = userId;
        }
    }

    // RequestsCancelInvitationRequest — Cancels an invitation to a group member
    // POST /group/v2/public/namespaces/{namespace}/users/{userId}/groups/{groupId}/invite/cancel
    public class RequestsCancelInvitationRequest
    {
        // Required
        public string GroupId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public RequestsCancelInvitationRequest(string groupId, string userId)
        {
            GroupId = groupId;
            UserId = userId;
        }
    }

    // RequestsAcceptJoinRequest — Accepts a join request from a user
    // POST /group/v2/public/namespaces/{namespace}/users/{userId}/groups/{groupId}/join/accept
    public class RequestsAcceptJoinRequest
    {
        // Required
        public string GroupId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public RequestsAcceptJoinRequest(string groupId, string userId)
        {
            GroupId = groupId;
            UserId = userId;
        }
    }

    // RequestsRejectJoinRequest — Rejects a join request from a user
    // POST /group/v2/public/namespaces/{namespace}/users/{userId}/groups/{groupId}/join/reject
    public class RequestsRejectJoinRequest
    {
        // Required
        public string GroupId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public RequestsRejectJoinRequest(string groupId, string userId)
        {
            GroupId = groupId;
            UserId = userId;
        }
    }


    // RequestsResource — public-scoped requests operations.
    public class RequestsResource
    {
        private readonly IAccelByteInstance _sdk;

        public RequestsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Accepts a group invitation</summary>
        /// <remarks>
        /// <para>Returns an error if the user has no pending invitation to the group or has already joined another group. Accepting the invitation removes all other pending invitations and join requests for the user. Existing members receive a notification when the new member joins.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier for the group whose invitation to accept.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use AcceptInvitationAsync() instead. This is API v1, an older version kept for compatibility.")]
        // AcceptInvitationV1 — Accepts a group invitation
        // POST /group/v1/public/namespaces/{namespace}/groups/{groupId}/invite/accept
        public async Task<GroupModels.ModelsMemberRequestGroupResponse> AcceptInvitationV1Async(
            RequestsAcceptInvitationV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/group/v1/public/namespaces/{namespace}/groups/{groupId}/invite/accept")
                .WithPathParam("groupId", req.GroupId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GroupModels.ModelsMemberRequestGroupResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Rejects a group invitation</summary>
        /// <remarks>
        /// <para>Returns an error if the user has no pending invitation to the specified group.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier for the group whose invitation to reject.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use RejectInvitationAsync() instead. This is API v1, an older version kept for compatibility.")]
        // RejectInvitationV1 — Rejects a group invitation
        // POST /group/v1/public/namespaces/{namespace}/groups/{groupId}/invite/reject
        public async Task<GroupModels.ModelsMemberRequestGroupResponse> RejectInvitationV1Async(
            RequestsRejectInvitationV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/group/v1/public/namespaces/{namespace}/groups/{groupId}/invite/reject")
                .WithPathParam("groupId", req.GroupId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GroupModels.ModelsMemberRequestGroupResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Joins a group or submits a join request</summary>
        /// <remarks>
        /// <para>Joins a group. The behavior depends on the group type:</para>
        /// <para>*   OPEN — the user becomes a member immediately</para>
        /// <para>*   PUBLIC — creates a join request that requires approval from a privileged member</para>
        /// <para>*   PRIVATE — does not allow joining</para>
        /// <para>Returns a status of JOINED or REQUESTED.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier for the group to join.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use JoinAsync() instead. This is API v1, an older version kept for compatibility.")]
        // JoinV1 — Joins a group or submits a join request
        // POST /group/v1/public/namespaces/{namespace}/groups/{groupId}/join
        public async Task<GroupModels.ModelsJoinGroupResponse> JoinV1Async(
            RequestsJoinV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/group/v1/public/namespaces/{namespace}/groups/{groupId}/join")
                .WithPathParam("groupId", req.GroupId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GroupModels.ModelsJoinGroupResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Cancels a join request</summary>
        /// <remarks>
        /// <para>Cancels a pending request to join a group.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier for the group to cancel the join request for.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use CancelInvitationAsync() instead. This is API v1, an older version kept for compatibility.")]
        // CancelInvitationV1 — Cancels a join request
        // POST /group/v1/public/namespaces/{namespace}/groups/{groupId}/join/cancel
        public async Task<GroupModels.ModelsMemberRequestGroupResponse> CancelInvitationV1Async(
            RequestsCancelInvitationV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/group/v1/public/namespaces/{namespace}/groups/{groupId}/join/cancel")
                .WithPathParam("groupId", req.GroupId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GroupModels.ModelsMemberRequestGroupResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists join requests for a group</summary>
        /// <remarks>
        /// <para>Lists pending join requests for a group. Requires the GROUP:JOIN [READ] member role permission. The requesting user must also be a member of the group. Supports pagination via the limit and offset query parameters.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier for the group.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use ListJoinsAsync() instead. This is API v1, an older version kept for compatibility.")]
        // ListJoinsV1 — Lists join requests for a group
        // GET /group/v1/public/namespaces/{namespace}/groups/{groupId}/join/request
        public async Task<GroupModels.ModelsGetMemberRequestsListResponse> ListJoinsV1Async(
            RequestsListJoinsV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/group/v1/public/namespaces/{namespace}/groups/{groupId}/join/request")
                .WithPathParam("groupId", req.GroupId)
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

            return JsonConvert.DeserializeObject<GroupModels.ModelsGetMemberRequestsListResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists group invitations for the current user</summary>
        /// <remarks>
        /// <para>Lists pending group invitations for the current user. Supports pagination via the limit and offset query parameters.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListInvitation — Lists group invitations for the current user
        // GET /group/v1/public/namespaces/{namespace}/users/me/invite/request
        public async Task<GroupModels.ModelsGetMemberRequestsListResponse> ListInvitationAsync(
            RequestsListInvitationRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/group/v1/public/namespaces/{namespace}/users/me/invite/request")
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

            return JsonConvert.DeserializeObject<GroupModels.ModelsGetMemberRequestsListResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Invites a user to a group</summary>
        /// <remarks>
        /// <para>Requires the GROUP:INVITE [CREATE] member role permission. Returns an error if the user already has a pending join request. The invited user receives a lobby notification. Invited users with action 1 on GROUP:INVITE can also invite others.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use InviteAsync() instead. This is API v1, an older version kept for compatibility.")]
        // InviteV1 — Invites a user to a group
        // POST /group/v1/public/namespaces/{namespace}/users/{userId}/invite
        public async Task<GroupModels.ModelsUserInvitationResponse> InviteV1Async(
            RequestsInviteV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/group/v1/public/namespaces/{namespace}/users/{userId}/invite")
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

            return JsonConvert.DeserializeObject<GroupModels.ModelsUserInvitationResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Accepts a join request from a user</summary>
        /// <remarks>
        /// <para>Requires the GROUP:JOIN [CREATE] member role permission. Returns an error if the user has not requested to join the group or has already joined another group.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use AcceptJoinAsync() instead. This is API v1, an older version kept for compatibility.")]
        // AcceptJoinV1 — Accepts a join request from a user
        // POST /group/v1/public/namespaces/{namespace}/users/{userId}/join/accept
        public async Task<GroupModels.ModelsMemberRequestGroupResponse> AcceptJoinV1Async(
            RequestsAcceptJoinV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/group/v1/public/namespaces/{namespace}/users/{userId}/join/accept")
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

            return JsonConvert.DeserializeObject<GroupModels.ModelsMemberRequestGroupResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Rejects a join request from a user</summary>
        /// <remarks>
        /// <para>Requires the GROUP:JOIN [CREATE] member role permission. Returns an error if the user has not requested to join the group or has already joined another group.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use RejectJoinAsync() instead. This is API v1, an older version kept for compatibility.")]
        // RejectJoinV1 — Rejects a join request from a user
        // POST /group/v1/public/namespaces/{namespace}/users/{userId}/join/reject
        public async Task<GroupModels.ModelsMemberRequestGroupResponse> RejectJoinV1Async(
            RequestsRejectJoinV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/group/v1/public/namespaces/{namespace}/users/{userId}/join/reject")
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

            return JsonConvert.DeserializeObject<GroupModels.ModelsMemberRequestGroupResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Accepts a group invitation</summary>
        /// <remarks>
        /// <para>Returns an error if the user has no pending invitation for the group or has already joined another group. Accepting the invitation removes all other pending invitations and join requests for the user. Existing members receive a notification when the new member joins.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier for the group whose invitation to accept.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // AcceptInvitation — Accepts a group invitation
        // POST /group/v2/public/namespaces/{namespace}/groups/{groupId}/invite/accept
        public async Task<GroupModels.ModelsMemberRequestGroupResponse> AcceptInvitationAsync(
            RequestsAcceptInvitationRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/group/v2/public/namespaces/{namespace}/groups/{groupId}/invite/accept")
                .WithPathParam("groupId", req.GroupId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GroupModels.ModelsMemberRequestGroupResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Rejects a group invitation</summary>
        /// <remarks>
        /// <para>Returns an error if the user has no pending invitation for the specified group.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier for the group whose invitation to reject.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // RejectInvitation — Rejects a group invitation
        // POST /group/v2/public/namespaces/{namespace}/groups/{groupId}/invite/reject
        public async Task<GroupModels.ModelsMemberRequestGroupResponse> RejectInvitationAsync(
            RequestsRejectInvitationRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/group/v2/public/namespaces/{namespace}/groups/{groupId}/invite/reject")
                .WithPathParam("groupId", req.GroupId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GroupModels.ModelsMemberRequestGroupResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists invite requests for a group</summary>
        /// <remarks>
        /// <para>Lists pending invite requests for a group. Requires the GROUP:JOIN [READ] member role permission. The requesting user must also be a member of the group. Supports pagination via the limit and offset query parameters.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier for the group.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListInvitations — Lists invite requests for a group
        // GET /group/v2/public/namespaces/{namespace}/groups/{groupId}/invite/request
        public async Task<GroupModels.ModelsGetMemberRequestsListResponse> ListInvitationsAsync(
            RequestsListInvitationsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/group/v2/public/namespaces/{namespace}/groups/{groupId}/invite/request")
                .WithPathParam("groupId", req.GroupId)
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

            return JsonConvert.DeserializeObject<GroupModels.ModelsGetMemberRequestsListResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Joins a group or submits a join request</summary>
        /// <remarks>
        /// <para>Joins a group. The behavior depends on the group type:</para>
        /// <para>*   OPEN — the user becomes a member immediately</para>
        /// <para>*   PUBLIC — creates a join request that requires approval from a privileged member</para>
        /// <para>*   PRIVATE — the group does not allow joining</para>
        /// <para>Returns a status of JOINED or REQUESTED.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier for the group to join.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Join — Joins a group or submits a join request
        // POST /group/v2/public/namespaces/{namespace}/groups/{groupId}/join
        public async Task<GroupModels.ModelsJoinGroupResponse> JoinAsync(
            RequestsJoinRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/group/v2/public/namespaces/{namespace}/groups/{groupId}/join")
                .WithPathParam("groupId", req.GroupId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GroupModels.ModelsJoinGroupResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists join requests for a group</summary>
        /// <remarks>
        /// <para>Lists pending join requests for a group. Requires the GROUP:JOIN [READ] member role permission. The requesting user must also be a member of the group. Supports pagination via the limit and offset query parameters.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier for the group.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListJoins — Lists join requests for a group
        // GET /group/v2/public/namespaces/{namespace}/groups/{groupId}/join/request
        public async Task<GroupModels.ModelsGetMemberRequestsListResponse> ListJoinsAsync(
            RequestsListJoinsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/group/v2/public/namespaces/{namespace}/groups/{groupId}/join/request")
                .WithPathParam("groupId", req.GroupId)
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

            return JsonConvert.DeserializeObject<GroupModels.ModelsGetMemberRequestsListResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists the current user's join requests</summary>
        /// <remarks>
        /// <para>Lists pending join requests from the current user. Supports pagination via the limit and offset query parameters.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListMyJoinRequests — Lists the current user's join requests
        // GET /group/v2/public/namespaces/{namespace}/users/me/join/request
        public async Task<GroupModels.ModelsGetMemberRequestsListResponse> ListMyJoinRequestsAsync(
            RequestsListMyJoinRequestsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/group/v2/public/namespaces/{namespace}/users/me/join/request")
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

            return JsonConvert.DeserializeObject<GroupModels.ModelsGetMemberRequestsListResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Invites a user to a group</summary>
        /// <remarks>
        /// <para>Requires the GROUP:INVITE [CREATE] member role permission. Returns an error if the user already has a pending join request. The invited user receives a lobby notification.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier for the group.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Invite — Invites a user to a group
        // POST /group/v2/public/namespaces/{namespace}/users/{userId}/groups/{groupId}/invite
        public async Task<GroupModels.ModelsUserInvitationResponse> InviteAsync(
            RequestsInviteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/group/v2/public/namespaces/{namespace}/users/{userId}/groups/{groupId}/invite")
                .WithPathParam("groupId", req.GroupId)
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

            return JsonConvert.DeserializeObject<GroupModels.ModelsUserInvitationResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Cancels an invitation to a group member</summary>
        /// <remarks>
        /// <para>Cancels an invitation sent to a user. Requires the GROUP:INVITE [DELETE] member role permission.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier for the group.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // CancelInvitation — Cancels an invitation to a group member
        // POST /group/v2/public/namespaces/{namespace}/users/{userId}/groups/{groupId}/invite/cancel
        public async Task<GroupModels.ModelsCancelInvitationGroupResponse> CancelInvitationAsync(
            RequestsCancelInvitationRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/group/v2/public/namespaces/{namespace}/users/{userId}/groups/{groupId}/invite/cancel")
                .WithPathParam("groupId", req.GroupId)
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

            return JsonConvert.DeserializeObject<GroupModels.ModelsCancelInvitationGroupResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Accepts a join request from a user</summary>
        /// <remarks>
        /// <para>Requires the GROUP:JOIN [CREATE] member role permission. Returns an error if the user has not requested to join the group or has already joined another group.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier for the group.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // AcceptJoin — Accepts a join request from a user
        // POST /group/v2/public/namespaces/{namespace}/users/{userId}/groups/{groupId}/join/accept
        public async Task<GroupModels.ModelsMemberRequestGroupResponse> AcceptJoinAsync(
            RequestsAcceptJoinRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/group/v2/public/namespaces/{namespace}/users/{userId}/groups/{groupId}/join/accept")
                .WithPathParam("groupId", req.GroupId)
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

            return JsonConvert.DeserializeObject<GroupModels.ModelsMemberRequestGroupResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Rejects a join request from a user</summary>
        /// <remarks>
        /// <para>Returns an error if the requesting user has not asked to join the group or has already joined another group.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier for the group.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // RejectJoin — Rejects a join request from a user
        // POST /group/v2/public/namespaces/{namespace}/users/{userId}/groups/{groupId}/join/reject
        public async Task<GroupModels.ModelsMemberRequestGroupResponse> RejectJoinAsync(
            RequestsRejectJoinRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/group/v2/public/namespaces/{namespace}/users/{userId}/groups/{groupId}/join/reject")
                .WithPathParam("groupId", req.GroupId)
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

            return JsonConvert.DeserializeObject<GroupModels.ModelsMemberRequestGroupResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

}