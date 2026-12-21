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




    // MembershipListRequest — Lists members of a group
    // GET /group/v1/public/namespaces/{namespace}/groups/{groupId}/members
    public class MembershipListRequest
    {
        // Required
        public string GroupId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string Order { get; set; }

        public MembershipListRequest(string groupId)
        {
            GroupId = groupId;
        }
    }

    // MembershipLeaveV1Request — Leaves the current group
    // POST /group/v1/public/namespaces/{namespace}/leave
    public class MembershipLeaveV1Request
    {
        // Optional
        public string Namespace { get; set; }

        public MembershipLeaveV1Request()
        {
        }
    }

    // MembershipGetV1Request — Retrieves group membership information for a user
    // GET /group/v1/public/namespaces/{namespace}/users/{userId}
    public class MembershipGetV1Request
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public MembershipGetV1Request(string userId)
        {
            UserId = userId;
        }
    }

    // MembershipKickV1Request — Kicks a member from a group
    // POST /group/v1/public/namespaces/{namespace}/users/{userId}/kick
    public class MembershipKickV1Request
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public MembershipKickV1Request(string userId)
        {
            UserId = userId;
        }
    }

    // MembershipLeaveRequest — Leaves the current group
    // POST /group/v2/public/namespaces/{namespace}/groups/{groupId}/leave
    public class MembershipLeaveRequest
    {
        // Required
        public string GroupId { get; }

        // Optional
        public string Namespace { get; set; }

        public MembershipLeaveRequest(string groupId)
        {
            GroupId = groupId;
        }
    }

    // MembershipListMyJoinedRequest — Lists groups the current user has joined
    // GET /group/v2/public/namespaces/{namespace}/users/me/groups
    public class MembershipListMyJoinedRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public MembershipListMyJoinedRequest()
        {
        }
    }

    // MembershipKickRequest — Kicks a member from the group
    // POST /group/v2/public/namespaces/{namespace}/users/{userId}/groups/{groupId}/kick
    public class MembershipKickRequest
    {
        // Required
        public string GroupId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public MembershipKickRequest(string groupId, string userId)
        {
            GroupId = groupId;
            UserId = userId;
        }
    }

    // MembershipGetRequest — Retrieves the membership status of a user in a group
    // GET /group/v2/public/namespaces/{namespace}/users/{userId}/groups/{groupId}/status
    public class MembershipGetRequest
    {
        // Required
        public string GroupId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public MembershipGetRequest(string groupId, string userId)
        {
            GroupId = groupId;
            UserId = userId;
        }
    }


    // MembershipResource — public-scoped membership operations.
    public class MembershipResource
    {
        private readonly IAccelByteInstance _sdk;

        public MembershipResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists members of a group</summary>
        /// <remarks>
        /// <para>Lists all members of a group. Supports pagination via the limit, offset, and order query parameters.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier for the group.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>order: Sort group members list by User ID with ascending as default order. Set it 'desc' for descending order</description></item>
        /// </list>
        /// </remarks>
        // List — Lists members of a group
        // GET /group/v1/public/namespaces/{namespace}/groups/{groupId}/members
        public async Task<GroupModels.ModelsGetGroupMemberListResponse> ListAsync(
            MembershipListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/group/v1/public/namespaces/{namespace}/groups/{groupId}/members")
                .WithPathParam("groupId", req.GroupId)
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

            return JsonConvert.DeserializeObject<GroupModels.ModelsGetGroupMemberListResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Leaves the current group</summary>
        /// <remarks>
        /// <para>Leaves a group. Group admins cannot leave their group. Returns 404 if the user does not belong to any group.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use LeaveAsync() instead. This is API v1, an older version kept for compatibility.")]
        // LeaveV1 — Leaves the current group
        // POST /group/v1/public/namespaces/{namespace}/leave
        public async Task<GroupModels.ModelsLeaveGroupResponse> LeaveV1Async(
            MembershipLeaveV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/group/v1/public/namespaces/{namespace}/leave")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GroupModels.ModelsLeaveGroupResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves group membership information for a user</summary>
        /// <remarks>
        /// <para>Returns 404 if the user does not belong to any group.</para>
        /// <para>Group member statuses:</para>
        /// <para>*   JOIN — user has a pending join request</para>
        /// <para>*   INVITE — user has a pending invitation</para>
        /// <para>*   JOINED — user is an active member</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use GetAsync() instead. This is API v1, an older version kept for compatibility.")]
        // GetV1 — Retrieves group membership information for a user
        // GET /group/v1/public/namespaces/{namespace}/users/{userId}
        public async Task<GroupModels.ModelsGetUserGroupInformationResponse> GetV1Async(
            MembershipGetV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/group/v1/public/namespaces/{namespace}/users/{userId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GroupModels.ModelsGetUserGroupInformationResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Kicks a member from a group</summary>
        /// <remarks>
        /// <para>Removes a member from a group. Requires the GROUP:KICK [CREATE] member role permission.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use KickAsync() instead. This is API v1, an older version kept for compatibility.")]
        // KickV1 — Kicks a member from a group
        // POST /group/v1/public/namespaces/{namespace}/users/{userId}/kick
        public async Task<GroupModels.ModelsKickGroupMemberResponse> KickV1Async(
            MembershipKickV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/group/v1/public/namespaces/{namespace}/users/{userId}/kick")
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

            return JsonConvert.DeserializeObject<GroupModels.ModelsKickGroupMemberResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Leaves the current group</summary>
        /// <remarks>
        /// <para>Leaves a group. Group admins cannot leave their group. Returns 404 if the user does not belong to any group.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier for the group to leave.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Leave — Leaves the current group
        // POST /group/v2/public/namespaces/{namespace}/groups/{groupId}/leave
        public async Task<GroupModels.ModelsLeaveGroupResponse> LeaveAsync(
            MembershipLeaveRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/group/v2/public/namespaces/{namespace}/groups/{groupId}/leave")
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

            return JsonConvert.DeserializeObject<GroupModels.ModelsLeaveGroupResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists groups the current user has joined</summary>
        /// <remarks>
        /// <para>Returns a warning status if the user does not belong to any group. Supports pagination via the limit and offset query parameters.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListMyJoined — Lists groups the current user has joined
        // GET /group/v2/public/namespaces/{namespace}/users/me/groups
        public async Task<GroupModels.ModelsGetGroupMemberListResponse> ListMyJoinedAsync(
            MembershipListMyJoinedRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/group/v2/public/namespaces/{namespace}/users/me/groups")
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

            return JsonConvert.DeserializeObject<GroupModels.ModelsGetGroupMemberListResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Kicks a member from the group</summary>
        /// <remarks>
        /// <para>Removes the specified member from the group. Verifies the member's group membership and the caller's role permission before processing.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier for the group.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Kick — Kicks a member from the group
        // POST /group/v2/public/namespaces/{namespace}/users/{userId}/groups/{groupId}/kick
        public async Task<GroupModels.ModelsKickGroupMemberResponse> KickAsync(
            MembershipKickRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/group/v2/public/namespaces/{namespace}/users/{userId}/groups/{groupId}/kick")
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

            return JsonConvert.DeserializeObject<GroupModels.ModelsKickGroupMemberResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves the membership status of a user in a group</summary>
        /// <remarks>
        /// <para>Retrieves the current membership status for the specified user in the group. Verifies the member's group membership and the caller's role permission before returning the result.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier for the group.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves the membership status of a user in a group
        // GET /group/v2/public/namespaces/{namespace}/users/{userId}/groups/{groupId}/status
        public async Task<GroupModels.ModelsGetUserGroupInformationResponse> GetAsync(
            MembershipGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/group/v2/public/namespaces/{namespace}/users/{userId}/groups/{groupId}/status")
                .WithPathParam("groupId", req.GroupId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GroupModels.ModelsGetUserGroupInformationResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminMembershipListRequest — Lists members of a group
    // GET /group/v1/admin/namespaces/{namespace}/groups/{groupId}/members
    public class AdminMembershipListRequest
    {
        // Required
        public string GroupId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string Order { get; set; }

        public AdminMembershipListRequest(string groupId)
        {
            GroupId = groupId;
        }
    }

    // AdminMembershipListJoinedRequest — Lists groups a user has joined
    // GET /group/v2/admin/namespaces/{namespace}/users/{userId}/groups
    public class AdminMembershipListJoinedRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminMembershipListJoinedRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminMembershipGetRequest — Retrieves a user's group membership status
    // GET /group/v2/admin/namespaces/{namespace}/users/{userId}/groups/{groupId}/status
    public class AdminMembershipGetRequest
    {
        // Required
        public string GroupId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminMembershipGetRequest(string groupId, string userId)
        {
            GroupId = groupId;
            UserId = userId;
        }
    }


    // AdminMembershipResource — admin-scoped membership operations.
    public class AdminMembershipResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminMembershipResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists members of a group</summary>
        /// <remarks>
        /// <para>Lists all members of a group. Supports pagination via the limit, offset, and order query parameters.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:GROUP:MEMBER [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier for the group.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>order: Sort group members list by User ID with ascending as default order. Set it 'desc' for descending order</description></item>
        /// </list>
        /// </remarks>
        // List — Lists members of a group
        // GET /group/v1/admin/namespaces/{namespace}/groups/{groupId}/members
        public async Task<GroupModels.ModelsGetGroupMemberListResponse> ListAsync(
            AdminMembershipListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/group/v1/admin/namespaces/{namespace}/groups/{groupId}/members")
                .WithPathParam("groupId", req.GroupId)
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

            return JsonConvert.DeserializeObject<GroupModels.ModelsGetGroupMemberListResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists groups a user has joined</summary>
        /// <remarks>
        /// <para>Lists groups that a user has joined. Returns a warning status if the user does not belong to any group. Supports pagination via the limit and offset query parameters.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListJoined — Lists groups a user has joined
        // GET /group/v2/admin/namespaces/{namespace}/users/{userId}/groups
        public async Task<GroupModels.ModelsGetGroupMemberListResponse> ListJoinedAsync(
            AdminMembershipListJoinedRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/group/v2/admin/namespaces/{namespace}/users/{userId}/groups")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GroupModels.ModelsGetGroupMemberListResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a user's group membership status</summary>
        /// <remarks>
        /// <para>Retrieves the group membership status of a user for a specific group.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier for the group.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a user's group membership status
        // GET /group/v2/admin/namespaces/{namespace}/users/{userId}/groups/{groupId}/status
        public async Task<GroupModels.ModelsGetUserGroupInformationResponse> GetAsync(
            AdminMembershipGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/group/v2/admin/namespaces/{namespace}/users/{userId}/groups/{groupId}/status")
                .WithPathParam("groupId", req.GroupId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GroupModels.ModelsGetUserGroupInformationResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}