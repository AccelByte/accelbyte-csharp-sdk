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




    // RolesListV1Request — Lists member roles
    // GET /group/v1/public/namespaces/{namespace}/roles
    public class RolesListV1Request
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public RolesListV1Request()
        {
        }
    }

    // RolesUpdateV1Request — Assigns a role to a group member
    // POST /group/v1/public/namespaces/{namespace}/roles/{memberRoleId}/members
    public class RolesUpdateV1Request
    {
        // Required
        public string MemberRoleId { get; }
        public GroupModels.ModelsAssignRoleToMemberRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public RolesUpdateV1Request(string memberRoleId, GroupModels.ModelsAssignRoleToMemberRequest body)
        {
            MemberRoleId = memberRoleId;
            Body = body;
        }
    }

    // RolesDeleteV1Request — Removes a role from a group member
    // DELETE /group/v1/public/namespaces/{namespace}/roles/{memberRoleId}/members
    public class RolesDeleteV1Request
    {
        // Required
        public string MemberRoleId { get; }
        public GroupModels.ModelsRemoveRoleFromMemberRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public RolesDeleteV1Request(string memberRoleId, GroupModels.ModelsRemoveRoleFromMemberRequest body)
        {
            MemberRoleId = memberRoleId;
            Body = body;
        }
    }

    // RolesListRequest — Lists member roles
    // GET /group/v2/public/namespaces/{namespace}/roles
    public class RolesListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public RolesListRequest()
        {
        }
    }

    // RolesUpdateRequest — Assigns a role to a group member
    // POST /group/v2/public/namespaces/{namespace}/roles/{memberRoleId}/groups/{groupId}/members
    public class RolesUpdateRequest
    {
        // Required
        public string GroupId { get; }
        public string MemberRoleId { get; }
        public GroupModels.ModelsAssignRoleToMemberRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public RolesUpdateRequest(string groupId, string memberRoleId, GroupModels.ModelsAssignRoleToMemberRequest body)
        {
            GroupId = groupId;
            MemberRoleId = memberRoleId;
            Body = body;
        }
    }

    // RolesDeleteRequest — Removes a role from a group member
    // DELETE /group/v2/public/namespaces/{namespace}/roles/{memberRoleId}/groups/{groupId}/members
    public class RolesDeleteRequest
    {
        // Required
        public string GroupId { get; }
        public string MemberRoleId { get; }
        public GroupModels.ModelsRemoveRoleFromMemberRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public RolesDeleteRequest(string groupId, string memberRoleId, GroupModels.ModelsRemoveRoleFromMemberRequest body)
        {
            GroupId = groupId;
            MemberRoleId = memberRoleId;
            Body = body;
        }
    }


    // RolesResource — public-scoped roles operations.
    public class RolesResource
    {
        private readonly IAccelByteInstance _sdk;

        public RolesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists member roles</summary>
        /// <remarks>
        /// <para>Lists all member roles in the namespace. Requires the GROUP:ROLE [READ] member role permission. Supports pagination via the limit and offset query parameters.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use ListAsync() instead. This is API v1, an older version kept for compatibility.")]
        // ListV1 — Lists member roles
        // GET /group/v1/public/namespaces/{namespace}/roles
        public async Task<GroupModels.ModelsGetMemberRolesListResponse> ListV1Async(
            RolesListV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/group/v1/public/namespaces/{namespace}/roles")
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

            return JsonConvert.DeserializeObject<GroupModels.ModelsGetMemberRolesListResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Assigns a role to a group member</summary>
        /// <remarks>
        /// <para>Assigns a member role to a group member. Requires the GROUP:ROLE [UPDATE] member role permission.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>memberRoleId: Unique identifier for the member role to assign.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use UpdateAsync() instead. This is API v1, an older version kept for compatibility.")]
        // UpdateV1 — Assigns a role to a group member
        // POST /group/v1/public/namespaces/{namespace}/roles/{memberRoleId}/members
        public async Task<GroupModels.ModelsGetUserGroupInformationResponse> UpdateV1Async(
            RolesUpdateV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/group/v1/public/namespaces/{namespace}/roles/{memberRoleId}/members")
                .WithPathParam("memberRoleId", req.MemberRoleId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GroupModels.ModelsGetUserGroupInformationResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Removes a role from a group member</summary>
        /// <remarks>
        /// <para>Removes a member role from a group member. Requires the GROUP:ROLE [UPDATE] member role permission.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>memberRoleId: Unique identifier for the member role to remove.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use DeleteAsync() instead. This is API v1, an older version kept for compatibility.")]
        // DeleteV1 — Removes a role from a group member
        // DELETE /group/v1/public/namespaces/{namespace}/roles/{memberRoleId}/members
        public async Task DeleteV1Async(
            RolesDeleteV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/group/v1/public/namespaces/{namespace}/roles/{memberRoleId}/members")
                .WithPathParam("memberRoleId", req.MemberRoleId)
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

        /// <summary>Lists member roles</summary>
        /// <remarks>
        /// <para>Lists all member roles in the namespace. Supports pagination via the limit and offset query parameters.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // List — Lists member roles
        // GET /group/v2/public/namespaces/{namespace}/roles
        public async Task<GroupModels.ModelsGetMemberRolesListResponse> ListAsync(
            RolesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/group/v2/public/namespaces/{namespace}/roles")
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

            return JsonConvert.DeserializeObject<GroupModels.ModelsGetMemberRolesListResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Assigns a role to a group member</summary>
        /// <remarks>
        /// <para>Assigns a member role to a group member. Requires the GROUP:ROLE [UPDATE] member role permission.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier for the group.</description></item>
        /// <item><description>memberRoleId: Unique identifier for the member role to assign.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Assigns a role to a group member
        // POST /group/v2/public/namespaces/{namespace}/roles/{memberRoleId}/groups/{groupId}/members
        public async Task<GroupModels.ModelsGetUserGroupInformationResponse> UpdateAsync(
            RolesUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/group/v2/public/namespaces/{namespace}/roles/{memberRoleId}/groups/{groupId}/members")
                .WithPathParam("groupId", req.GroupId)
                .WithPathParam("memberRoleId", req.MemberRoleId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GroupModels.ModelsGetUserGroupInformationResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Removes a role from a group member</summary>
        /// <remarks>
        /// <para>Removes a member role from a group member. Requires the GROUP:ROLE [UPDATE] member role permission.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier for the group.</description></item>
        /// <item><description>memberRoleId: Unique identifier for the member role to remove.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Delete — Removes a role from a group member
        // DELETE /group/v2/public/namespaces/{namespace}/roles/{memberRoleId}/groups/{groupId}/members
        public async Task DeleteAsync(
            RolesDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/group/v2/public/namespaces/{namespace}/roles/{memberRoleId}/groups/{groupId}/members")
                .WithPathParam("groupId", req.GroupId)
                .WithPathParam("memberRoleId", req.MemberRoleId)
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

    // AdminRolesListRequest — Lists member roles
    // GET /group/v1/admin/namespaces/{namespace}/roles
    public class AdminRolesListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminRolesListRequest()
        {
        }
    }

    // AdminRolesCreateRequest — Creates a new member role
    // POST /group/v1/admin/namespaces/{namespace}/roles
    public class AdminRolesCreateRequest
    {
        // Required
        public GroupModels.ModelsCreateMemberRoleRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRolesCreateRequest(GroupModels.ModelsCreateMemberRoleRequest body)
        {
            Body = body;
        }
    }

    // AdminRolesGetRequest — Retrieves a member role
    // GET /group/v1/admin/namespaces/{namespace}/roles/{memberRoleId}
    public class AdminRolesGetRequest
    {
        // Required
        public string MemberRoleId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRolesGetRequest(string memberRoleId)
        {
            MemberRoleId = memberRoleId;
        }
    }

    // AdminRolesDeleteRequest — Deletes a member role
    // DELETE /group/v1/admin/namespaces/{namespace}/roles/{memberRoleId}
    public class AdminRolesDeleteRequest
    {
        // Required
        public string MemberRoleId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRolesDeleteRequest(string memberRoleId)
        {
            MemberRoleId = memberRoleId;
        }
    }

    // AdminRolesUpdateRequest — Updates a member role
    // PATCH /group/v1/admin/namespaces/{namespace}/roles/{memberRoleId}
    public class AdminRolesUpdateRequest
    {
        // Required
        public string MemberRoleId { get; }
        public GroupModels.ModelsUpdateMemberRoleRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRolesUpdateRequest(string memberRoleId, GroupModels.ModelsUpdateMemberRoleRequest body)
        {
            MemberRoleId = memberRoleId;
            Body = body;
        }
    }

    // AdminRolesUpdatePermissionsRequest — Updates permissions for a member role
    // PUT /group/v1/admin/namespaces/{namespace}/roles/{memberRoleId}/permissions
    public class AdminRolesUpdatePermissionsRequest
    {
        // Required
        public string MemberRoleId { get; }
        public GroupModels.ModelsUpdateMemberRolePermissionsRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRolesUpdatePermissionsRequest(string memberRoleId, GroupModels.ModelsUpdateMemberRolePermissionsRequest body)
        {
            MemberRoleId = memberRoleId;
            Body = body;
        }
    }


    // AdminRolesResource — admin-scoped roles operations.
    public class AdminRolesResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminRolesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists member roles</summary>
        /// <remarks>
        /// <para>Lists all member roles in the namespace. Supports pagination via the limit and offset query parameters.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:GROUP:ROLE [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // List — Lists member roles
        // GET /group/v1/admin/namespaces/{namespace}/roles
        public async Task<GroupModels.ModelsGetMemberRolesListResponse> ListAsync(
            AdminRolesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/group/v1/admin/namespaces/{namespace}/roles")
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

            return JsonConvert.DeserializeObject<GroupModels.ModelsGetMemberRolesListResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a new member role</summary>
        /// <remarks>
        /// <para>With the specified permissions. For example, setting action 1 on GROUP:ROLE grants users with this role permission to create roles for group members.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:GROUP:ROLE [CREATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a new member role
        // POST /group/v1/admin/namespaces/{namespace}/roles
        public async Task<GroupModels.ModelsMemberRoleResponse> CreateAsync(
            AdminRolesCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/group/v1/admin/namespaces/{namespace}/roles")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GroupModels.ModelsMemberRoleResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a member role</summary>
        /// <remarks>
        /// <para>By its ID.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:GROUP:ROLE [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>memberRoleId: Unique identifier for the member role.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a member role
        // GET /group/v1/admin/namespaces/{namespace}/roles/{memberRoleId}
        public async Task<GroupModels.ModelsMemberRoleResponse> GetAsync(
            AdminRolesGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/group/v1/admin/namespaces/{namespace}/roles/{memberRoleId}")
                .WithPathParam("memberRoleId", req.MemberRoleId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GroupModels.ModelsMemberRoleResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a member role</summary>
        /// <remarks>
        /// <para>By its ID. Deletion fails if the role is currently assigned to a configuration as the admin or member role.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:GROUP:ROLE [DELETE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>memberRoleId: Unique identifier for the member role to delete.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a member role
        // DELETE /group/v1/admin/namespaces/{namespace}/roles/{memberRoleId}
        public async Task DeleteAsync(
            AdminRolesDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/group/v1/admin/namespaces/{namespace}/roles/{memberRoleId}")
                .WithPathParam("memberRoleId", req.MemberRoleId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Updates a member role</summary>
        /// <remarks>
        /// <para>'s name by its ID.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:GROUP:ROLE [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>memberRoleId: Unique identifier for the member role to update.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a member role
        // PATCH /group/v1/admin/namespaces/{namespace}/roles/{memberRoleId}
        public async Task<GroupModels.ModelsMemberRoleResponse> UpdateAsync(
            AdminRolesUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/group/v1/admin/namespaces/{namespace}/roles/{memberRoleId}")
                .WithPathParam("memberRoleId", req.MemberRoleId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GroupModels.ModelsMemberRoleResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates permissions for a member role</summary>
        /// <remarks>
        /// <para>Replaces all permissions for a member role. For example, setting action 2 on GROUP:ROLE grants users with this role permission to read the roles of other members.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:GROUP:ROLE [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>memberRoleId: Unique identifier for the member role.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdatePermissions — Updates permissions for a member role
        // PUT /group/v1/admin/namespaces/{namespace}/roles/{memberRoleId}/permissions
        public async Task<GroupModels.ModelsMemberRoleResponse> UpdatePermissionsAsync(
            AdminRolesUpdatePermissionsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/group/v1/admin/namespaces/{namespace}/roles/{memberRoleId}/permissions")
                .WithPathParam("memberRoleId", req.MemberRoleId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GroupModels.ModelsMemberRoleResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}