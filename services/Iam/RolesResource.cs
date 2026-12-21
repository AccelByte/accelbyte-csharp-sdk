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
using IamModels = AccelByte.SDK.Services.Iam.Models;

namespace AccelByte.SDK.Services.Iam
{




    // RolesListRequest — Retrieves non-admin roles
    // GET /iam/v3/public/roles
    public class RolesListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string After { get; set; }
        public string Before { get; set; }
        public bool? IsWildcard { get; set; }
        public long? Limit { get; set; }

        public RolesListRequest()
        {
        }
    }

    // RolesGetRequest — Retrieves a non-admin role by ID
    // GET /iam/v3/public/roles/{roleId}
    public class RolesGetRequest
    {
        // Required
        public string RoleId { get; }

        // Optional
        public string Namespace { get; set; }

        public RolesGetRequest(string roleId)
        {
            RoleId = roleId;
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

        /// <summary>Retrieves non-admin roles</summary>
        /// <remarks>
        /// <para>Returns all non-admin roles.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>after: Cursor for forward pagination</description></item>
        /// <item><description>before: Cursor for backward pagination</description></item>
        /// <item><description>isWildcard: - true if the expected result should only returns records with wildcard = true - false if the expected result should only returns records with wildcard = false - empty (omitted) if the expected result should returns records with no wildcard filter at all</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// </list>
        /// </remarks>
        // List — Retrieves non-admin roles
        // GET /iam/v3/public/roles
        public async Task<IamModels.ModelRoleNamesResponse> ListAsync(
            RolesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/public/roles")
                .WithBearerToken(ct)
                .WithQueryParamOptional("after", req.After)
                .WithQueryParamOptional("before", req.Before)
                .WithQueryParamOptional("isWildcard", req.IsWildcard?.ToString().ToLower())
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelRoleNamesResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a non-admin role by ID</summary>
        /// <remarks>
        /// <para>Returns the non-admin role for the specified role ID.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>roleId: IAM role ID</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a non-admin role by ID
        // GET /iam/v3/public/roles/{roleId}
        public async Task<IamModels.ModelRoleResponseV1> GetAsync(
            RolesGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/public/roles/{roleId}")
                .WithPathParam("roleId", req.RoleId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelRoleResponseV1>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminRolesListAssignedUsersV3Request — Retrieves admin users assigned to a role
    // GET /iam/v3/admin/namespaces/{namespace}/roles/{roleId}/users
    public class AdminRolesListAssignedUsersV3Request
    {
        // Required
        public string RoleId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? After { get; set; }
        public long? Before { get; set; }
        public long? Limit { get; set; }

        public AdminRolesListAssignedUsersV3Request(string roleId)
        {
            RoleId = roleId;
        }
    }

    // AdminRolesListV3Request — Lists available roles
    // GET /iam/v3/admin/roles
    public class AdminRolesListV3Request
    {
        // Optional
        public string Namespace { get; set; }
        public string After { get; set; }
        public string Before { get; set; }
        public bool? IsWildcard { get; set; }
        public long? Limit { get; set; }

        public AdminRolesListV3Request()
        {
        }
    }

    // AdminRolesCreateV3Request — Creates a new role
    // POST /iam/v3/admin/roles
    public class AdminRolesCreateV3Request
    {
        // Required
        public IamModels.ModelRoleCreateV3Request Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRolesCreateV3Request(IamModels.ModelRoleCreateV3Request body)
        {
            Body = body;
        }
    }

    // AdminRolesGetV3Request — Retrieves a role by ID
    // GET /iam/v3/admin/roles/{roleId}
    public class AdminRolesGetV3Request
    {
        // Required
        public string RoleId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRolesGetV3Request(string roleId)
        {
            RoleId = roleId;
        }
    }

    // AdminRolesDeleteV3Request — Deletes a role
    // DELETE /iam/v3/admin/roles/{roleId}
    public class AdminRolesDeleteV3Request
    {
        // Required
        public string RoleId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRolesDeleteV3Request(string roleId)
        {
            RoleId = roleId;
        }
    }

    // AdminRolesUpdateV3Request — Updates a role
    // PATCH /iam/v3/admin/roles/{roleId}
    public class AdminRolesUpdateV3Request
    {
        // Required
        public string RoleId { get; }
        public IamModels.ModelRoleUpdateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRolesUpdateV3Request(string roleId, IamModels.ModelRoleUpdateRequest body)
        {
            RoleId = roleId;
            Body = body;
        }
    }

    // AdminRolesGetAdminStatusRequest — Retrieves the admin status of a role
    // GET /iam/v3/admin/roles/{roleId}/admin
    public class AdminRolesGetAdminStatusRequest
    {
        // Required
        public string RoleId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRolesGetAdminStatusRequest(string roleId)
        {
            RoleId = roleId;
        }
    }

    // AdminRolesUpdateAdminStatusRequest — Marks a role as an admin role
    // POST /iam/v3/admin/roles/{roleId}/admin
    public class AdminRolesUpdateAdminStatusRequest
    {
        // Required
        public string RoleId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRolesUpdateAdminStatusRequest(string roleId)
        {
            RoleId = roleId;
        }
    }

    // AdminRolesRemoveAdminStatusRequest — Removes the admin status from a role
    // DELETE /iam/v3/admin/roles/{roleId}/admin
    public class AdminRolesRemoveAdminStatusRequest
    {
        // Required
        public string RoleId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRolesRemoveAdminStatusRequest(string roleId)
        {
            RoleId = roleId;
        }
    }

    // AdminRolesListManagersRequest — Lists the managers of a role
    // GET /iam/v3/admin/roles/{roleId}/managers
    public class AdminRolesListManagersRequest
    {
        // Required
        public string RoleId { get; }

        // Optional
        public string Namespace { get; set; }
        public string After { get; set; }
        public string Before { get; set; }
        public long? Limit { get; set; }

        public AdminRolesListManagersRequest(string roleId)
        {
            RoleId = roleId;
        }
    }

    // AdminRolesListMembersRequest — Lists the members of a role
    // GET /iam/v3/admin/roles/{roleId}/members
    public class AdminRolesListMembersRequest
    {
        // Required
        public string RoleId { get; }

        // Optional
        public string Namespace { get; set; }
        public string After { get; set; }
        public string Before { get; set; }
        public long? Limit { get; set; }

        public AdminRolesListMembersRequest(string roleId)
        {
            RoleId = roleId;
        }
    }

    // AdminRolesUpdatePermissionsV3Request — Replaces a role's permissions
    // PUT /iam/v3/admin/roles/{roleId}/permissions
    public class AdminRolesUpdatePermissionsV3Request
    {
        // Required
        public string RoleId { get; }
        public IamModels.AccountcommonPermissions Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRolesUpdatePermissionsV3Request(string roleId, IamModels.AccountcommonPermissions body)
        {
            RoleId = roleId;
            Body = body;
        }
    }

    // AdminRolesAddPermissionsV3Request — Adds permissions to the role
    // POST /iam/v3/admin/roles/{roleId}/permissions
    public class AdminRolesAddPermissionsV3Request
    {
        // Required
        public string RoleId { get; }
        public IamModels.AccountcommonPermissions Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRolesAddPermissionsV3Request(string roleId, IamModels.AccountcommonPermissions body)
        {
            RoleId = roleId;
            Body = body;
        }
    }

    // AdminRolesRemovePermissionsV3Request — Removes permissions from a role
    // DELETE /iam/v3/admin/roles/{roleId}/permissions
    public class AdminRolesRemovePermissionsV3Request
    {
        // Required
        public string RoleId { get; }
        public List<string> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRolesRemovePermissionsV3Request(string roleId, List<string> body)
        {
            RoleId = roleId;
            Body = body;
        }
    }

    // AdminRolesRemovePermissionRequest — Removes a permission from a role
    // DELETE /iam/v3/admin/roles/{roleId}/permissions/{resource}/{action}
    public class AdminRolesRemovePermissionRequest
    {
        // Required
        public long Action { get; }
        public string Resource { get; }
        public string RoleId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRolesRemovePermissionRequest(long action, string resource, string roleId)
        {
            Action = action;
            Resource = resource;
            RoleId = roleId;
        }
    }

    // AdminRolesListRequest — Lists all roles in the namespace
    // GET /iam/v4/admin/roles
    public class AdminRolesListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public bool? AdminRole { get; set; }
        public bool? IsWildcard { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminRolesListRequest()
        {
        }
    }

    // AdminRolesCreateRequest — Creates a new role
    // POST /iam/v4/admin/roles
    public class AdminRolesCreateRequest
    {
        // Required
        public IamModels.ModelRoleV4Request Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRolesCreateRequest(IamModels.ModelRoleV4Request body)
        {
            Body = body;
        }
    }

    // AdminRolesGetRequest — Retrieves a role by ID
    // GET /iam/v4/admin/roles/{roleId}
    public class AdminRolesGetRequest
    {
        // Required
        public string RoleId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRolesGetRequest(string roleId)
        {
            RoleId = roleId;
        }
    }

    // AdminRolesDeleteRequest — Deletes a role
    // DELETE /iam/v4/admin/roles/{roleId}
    public class AdminRolesDeleteRequest
    {
        // Required
        public string RoleId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRolesDeleteRequest(string roleId)
        {
            RoleId = roleId;
        }
    }

    // AdminRolesUpdateRequest — Updates a role
    // PATCH /iam/v4/admin/roles/{roleId}
    public class AdminRolesUpdateRequest
    {
        // Required
        public string RoleId { get; }
        public IamModels.ModelRoleV4Request Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRolesUpdateRequest(string roleId, IamModels.ModelRoleV4Request body)
        {
            RoleId = roleId;
            Body = body;
        }
    }

    // AdminRolesUpdatePermissionsRequest — Replaces all permissions assigned to a role
    // PUT /iam/v4/admin/roles/{roleId}/permissions
    public class AdminRolesUpdatePermissionsRequest
    {
        // Required
        public string RoleId { get; }
        public IamModels.AccountcommonPermissions Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRolesUpdatePermissionsRequest(string roleId, IamModels.AccountcommonPermissions body)
        {
            RoleId = roleId;
            Body = body;
        }
    }

    // AdminRolesAddPermissionsRequest — Adds permissions to a role
    // POST /iam/v4/admin/roles/{roleId}/permissions
    public class AdminRolesAddPermissionsRequest
    {
        // Required
        public string RoleId { get; }
        public IamModels.AccountcommonPermissions Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRolesAddPermissionsRequest(string roleId, IamModels.AccountcommonPermissions body)
        {
            RoleId = roleId;
            Body = body;
        }
    }

    // AdminRolesRemovePermissionsRequest — Removes permissions from a role
    // DELETE /iam/v4/admin/roles/{roleId}/permissions
    public class AdminRolesRemovePermissionsRequest
    {
        // Required
        public string RoleId { get; }
        public List<string> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRolesRemovePermissionsRequest(string roleId, List<string> body)
        {
            RoleId = roleId;
            Body = body;
        }
    }

    // AdminRolesListAssignedUsersRequest — Lists users assigned to a role
    // GET /iam/v4/admin/roles/{roleId}/users
    public class AdminRolesListAssignedUsersRequest
    {
        // Required
        public string RoleId { get; }

        // Optional
        public string Namespace { get; set; }
        public string After { get; set; }
        public string Before { get; set; }
        public long? Limit { get; set; }

        public AdminRolesListAssignedUsersRequest(string roleId)
        {
            RoleId = roleId;
        }
    }

    // AdminRolesAssignUserRequest — Assigns a user to a role
    // POST /iam/v4/admin/roles/{roleId}/users
    public class AdminRolesAssignUserRequest
    {
        // Required
        public string RoleId { get; }
        public IamModels.ModelAssignUserV4Request Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRolesAssignUserRequest(string roleId, IamModels.ModelAssignUserV4Request body)
        {
            RoleId = roleId;
            Body = body;
        }
    }

    // AdminRolesRevokeUsersRequest — Revokes a user from a role
    // DELETE /iam/v4/admin/roles/{roleId}/users
    public class AdminRolesRevokeUsersRequest
    {
        // Required
        public string RoleId { get; }
        public IamModels.ModelRevokeUserV4Request Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRolesRevokeUsersRequest(string roleId, IamModels.ModelRevokeUserV4Request body)
        {
            RoleId = roleId;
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

        /// <summary>Retrieves admin users assigned to a role</summary>
        /// <remarks>
        /// <para>Retrieves admin users assigned to the specified role.</para>
        /// <para>Notes: This operation only accepts admin roles. An admin role has admin status and members.</para>
        /// <para>Use [GET] /roles/{roleId}/admin to check the role status.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>roleId: IAM role ID</description></item>
        /// <item><description>after: Cursor for forward pagination</description></item>
        /// <item><description>before: Cursor for backward pagination</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use ListAssignedUsersAsync() instead. This is API v3, an older version kept for compatibility.")]
        // ListAssignedUsersV3 — Retrieves admin users assigned to a role
        // GET /iam/v3/admin/namespaces/{namespace}/roles/{roleId}/users
        public async Task<IamModels.ModelGetUsersResponseWithPagination> ListAssignedUsersV3Async(
            AdminRolesListAssignedUsersV3Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/roles/{roleId}/users")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("roleId", req.RoleId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("after", req.After?.ToString())
                .WithQueryParamOptional("before", req.Before?.ToString())
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelGetUsersResponseWithPagination>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists available roles</summary>
        /// <remarks>
        /// <para>Returns a paginated list of roles for the namespace.</para>
        /// <para>Required permission: ADMIN:ROLE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>after: Cursor for forward pagination</description></item>
        /// <item><description>before: Cursor for backward pagination</description></item>
        /// <item><description>isWildcard: - true if the expected result should only returns records with wildcard = true - false if the expected result should only returns records with wildcard = false - empty (omitted) if the expected result should returns records with no wildcard filter at all</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use ListAsync() instead. This is API v3, an older version kept for compatibility.")]
        // ListV3 — Lists available roles
        // GET /iam/v3/admin/roles
        public async Task<IamModels.ModelRoleResponseWithManagersAndPagination> ListV3Async(
            AdminRolesListV3Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/roles")
                .WithBearerToken(ct)
                .WithQueryParamOptional("after", req.After)
                .WithQueryParamOptional("before", req.Before)
                .WithQueryParamOptional("isWildcard", req.IsWildcard?.ToString().ToLower())
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelRoleResponseWithManagersAndPagination>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a new role</summary>
        /// <remarks>
        /// <para>Creates a new role with the specified name, permissions, and settings.</para>
        /// <para>- roleName: alphanumeric, no special characters (required).</para>
        /// <para>- permissions: permissions to assign to the role.</para>
        /// <para>- managers: users who manage this role.</para>
        /// <para>- members: users who are members of this role.</para>
        /// <para>- adminRole: whether the role is for admin users (default false).</para>
        /// <para>- isWildcard: whether the role can be assigned to a wildcard (*) namespace (default false).</para>
        /// <para>- `deletable`: whether the role can be deleted (default true).</para>
        /// <para>Required permission: ADMIN:ROLE [CREATE]</para>
        /// </remarks>
        [System.Obsolete("Deprecated: use CreateAsync() instead. This is API v3, an older version kept for compatibility.")]
        // CreateV3 — Creates a new role
        // POST /iam/v3/admin/roles
        public async Task<IamModels.AccountcommonRole> CreateV3Async(
            AdminRolesCreateV3Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/admin/roles")
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.AccountcommonRole>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a role by ID</summary>
        /// <remarks>
        /// <para>Returns the specified role details.</para>
        /// <para>Required permission: ADMIN:ROLE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>roleId: IAM role ID</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use GetAsync() instead. This is API v3, an older version kept for compatibility.")]
        // GetV3 — Retrieves a role by ID
        // GET /iam/v3/admin/roles/{roleId}
        public async Task<IamModels.ModelRoleResponse> GetV3Async(
            AdminRolesGetV3Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/roles/{roleId}")
                .WithPathParam("roleId", req.RoleId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelRoleResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a role</summary>
        /// <remarks>
        /// <para>Deletes the specified role.</para>
        /// <para>Required permission: ADMIN:ROLE [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>roleId: IAM role ID</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use DeleteAsync() instead. This is API v3, an older version kept for compatibility.")]
        // DeleteV3 — Deletes a role
        // DELETE /iam/v3/admin/roles/{roleId}
        public async Task DeleteV3Async(
            AdminRolesDeleteV3Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/iam/v3/admin/roles/{roleId}")
                .WithPathParam("roleId", req.RoleId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Updates a role</summary>
        /// <remarks>
        /// <para>Updates the specified role.</para>
        /// <para>- roleName: alphanumeric, no special characters (required).</para>
        /// <para>- isWildcard: whether the role can be assigned to a wildcard (*) namespace (default false).</para>
        /// <para>- `deletable`: whether the role can be deleted (optional).</para>
        /// <para>Required permission: ADMIN:ROLE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>roleId: IAM role ID</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use UpdateAsync() instead. This is API v3, an older version kept for compatibility.")]
        // UpdateV3 — Updates a role
        // PATCH /iam/v3/admin/roles/{roleId}
        public async Task<IamModels.ModelRoleResponse> UpdateV3Async(
            AdminRolesUpdateV3Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/iam/v3/admin/roles/{roleId}")
                .WithPathParam("roleId", req.RoleId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelRoleResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves the admin status of a role</summary>
        /// <remarks>
        /// <para>Admin roles has its members listed in the role.</para>
        /// <para>Required permission: ADMIN:ROLE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>roleId: IAM role ID</description></item>
        /// </list>
        /// </remarks>
        // GetAdminStatus — Retrieves the admin status of a role
        // GET /iam/v3/admin/roles/{roleId}/admin
        public async Task<IamModels.ModelRoleAdminStatusResponse> GetAdminStatusAsync(
            AdminRolesGetAdminStatusRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/roles/{roleId}/admin")
                .WithPathParam("roleId", req.RoleId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelRoleAdminStatusResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Marks a role as an admin role</summary>
        /// <remarks>
        /// <para>Marks a role as an admin role. Admin roles list their members within the role.</para>
        /// <para>A role becomes an admin role only when it has at least one manager.</para>
        /// <para>Required permission: ADMIN:ROLE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>roleId: IAM role ID</description></item>
        /// </list>
        /// </remarks>
        // UpdateAdminStatus — Marks a role as an admin role
        // POST /iam/v3/admin/roles/{roleId}/admin
        public async Task UpdateAdminStatusAsync(
            AdminRolesUpdateAdminStatusRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/admin/roles/{roleId}/admin")
                .WithPathParam("roleId", req.RoleId)
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Removes the admin status from a role</summary>
        /// <remarks>
        /// <para>Code: 10413</para>
        /// <para>Required permission: ADMIN:ROLE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>roleId: IAM role ID</description></item>
        /// </list>
        /// </remarks>
        // RemoveAdminStatus — Removes the admin status from a role
        // DELETE /iam/v3/admin/roles/{roleId}/admin
        public async Task RemoveAdminStatusAsync(
            AdminRolesRemoveAdminStatusRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/iam/v3/admin/roles/{roleId}/admin")
                .WithPathParam("roleId", req.RoleId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Lists the managers of a role</summary>
        /// <remarks>
        /// <para>Lists users who manage this role. Only the role's manager can assign the role to other users.</para>
        /// <para>Required permission: ADMIN:ROLE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>roleId: IAM role ID</description></item>
        /// <item><description>after: Cursor for forward pagination</description></item>
        /// <item><description>before: Cursor for backward pagination</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// </list>
        /// </remarks>
        // ListManagers — Lists the managers of a role
        // GET /iam/v3/admin/roles/{roleId}/managers
        public async Task<IamModels.ModelRoleManagersResponses> ListManagersAsync(
            AdminRolesListManagersRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/roles/{roleId}/managers")
                .WithPathParam("roleId", req.RoleId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("after", req.After)
                .WithQueryParamOptional("before", req.Before)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelRoleManagersResponses>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists the members of a role</summary>
        /// <remarks>
        /// <para>Admin roles has its members listed in the role.</para>
        /// <para>Required permission: ADMIN:ROLE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>roleId: IAM role ID</description></item>
        /// <item><description>after: Cursor for forward pagination</description></item>
        /// <item><description>before: Cursor for backward pagination</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// </list>
        /// </remarks>
        // ListMembers — Lists the members of a role
        // GET /iam/v3/admin/roles/{roleId}/members
        public async Task<IamModels.ModelRoleMembersResponse> ListMembersAsync(
            AdminRolesListMembersRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/roles/{roleId}/members")
                .WithPathParam("roleId", req.RoleId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("after", req.After)
                .WithQueryParamOptional("before", req.Before)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelRoleMembersResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Replaces a role's permissions</summary>
        /// <remarks>
        /// <para>Replaces the role's permissions with those specified.</para>
        /// <para>Special characters:</para>
        /// <para>1. *: all values in the fields, e.g. * in seconds fields indicates every second</para>
        /// <para>1. /: increments of ranges, e.g. 3-59/15 in the minute field indicate the third minute of the hour and every 15 minutes thereafter</para>
        /// <para>1. ,: separate items of a list, e.g. MON,WED,FRI in day of week</para>
        /// <para>1. -: range, e.g. 2010-2018 indicates every year between 2010 and 2018, inclusive</para>
        /// <para>1. L: last, e.g. When used in the day-of-week field, it allows you to specify constructs such as "the last Friday" (5L) of a given month. In the day-of-month field, it specifies the last day of the month.</para>
        /// <para>1. W: business day, e.g. if you were to specify 15W as the value for the day-of-month field, the meaning is: "the nearest business day to the 15th of the month."</para>
        /// <para>1. #: requires a number between one and five. It allows you to specify constructs such as "the second Friday" of a given month.</para>
        /// <para>Required permission: ADMIN:ROLE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>roleId: IAM role ID</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use UpdatePermissionsAsync() instead. This is API v3, an older version kept for compatibility.")]
        // UpdatePermissionsV3 — Replaces a role's permissions
        // PUT /iam/v3/admin/roles/{roleId}/permissions
        public async Task UpdatePermissionsV3Async(
            AdminRolesUpdatePermissionsV3Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/iam/v3/admin/roles/{roleId}/permissions")
                .WithPathParam("roleId", req.RoleId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Adds permissions to the role</summary>
        /// <remarks>
        /// <para>Adds the specified permissions to the role.</para>
        /// <para>Special characters:</para>
        /// <para>1. *: all values in the fields, e.g. * in seconds fields indicates every second</para>
        /// <para>1. /: increments of ranges, e.g. 3-59/15 in the minute field indicate the third minute of the hour and every 15 minutes thereafter</para>
        /// <para>1. ,: separate items of a list, e.g. MON,WED,FRI in day of week</para>
        /// <para>1. -: range, e.g. 2010-2018 indicates every year between 2010 and 2018, inclusive</para>
        /// <para>1. L: last, e.g. When used in the day-of-week field, it allows you to specify constructs such as "the last Friday" (5L) of a given month. In the day-of-month field, it specifies the last day of the month.</para>
        /// <para>1. W: business day, e.g. if you were to specify 15W as the value for the day-of-month field, the meaning is: "the nearest business day to the 15th of the month."</para>
        /// <para>1. #: requires a number between one and five. It allows you to specify constructs such as "the second Friday" of a given month.</para>
        /// <para>Required permission: ADMIN:ROLE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>roleId: IAM role ID</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use AddPermissionsAsync() instead. This is API v3, an older version kept for compatibility.")]
        // AddPermissionsV3 — Adds permissions to the role
        // POST /iam/v3/admin/roles/{roleId}/permissions
        public async Task AddPermissionsV3Async(
            AdminRolesAddPermissionsV3Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/admin/roles/{roleId}/permissions")
                .WithPathParam("roleId", req.RoleId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Removes permissions from a role</summary>
        /// <remarks>
        /// <para>Removes the specified permissions from a role.</para>
        /// <para>Required permission: ADMIN:ROLE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>roleId: IAM role ID</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use RemovePermissionsAsync() instead. This is API v3, an older version kept for compatibility.")]
        // RemovePermissionsV3 — Removes permissions from a role
        // DELETE /iam/v3/admin/roles/{roleId}/permissions
        public async Task RemovePermissionsV3Async(
            AdminRolesRemovePermissionsV3Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/iam/v3/admin/roles/{roleId}/permissions")
                .WithPathParam("roleId", req.RoleId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Removes a permission from a role</summary>
        /// <remarks>
        /// <para>Deletes a specific permission from the role.</para>
        /// <para>Required permission: ADMIN:ROLE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>action: Action, value must be in range 1-15</description></item>
        /// <item><description>resource: Resource Name</description></item>
        /// <item><description>roleId: IAM role ID</description></item>
        /// </list>
        /// </remarks>
        // RemovePermission — Removes a permission from a role
        // DELETE /iam/v3/admin/roles/{roleId}/permissions/{resource}/{action}
        public async Task RemovePermissionAsync(
            AdminRolesRemovePermissionRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/iam/v3/admin/roles/{roleId}/permissions/{resource}/{action}")
                .WithPathParam("action", req.Action.ToString())
                .WithPathParam("resource", req.Resource)
                .WithPathParam("roleId", req.RoleId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Lists all roles in the namespace</summary>
        /// <remarks>
        /// <para>Lists admin roles available in the system.</para>
        /// <para>Required permission: ADMIN:ROLE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>adminRole: - true if the expected result should only returns records with adminRole = true             - false if the expected result should only returns records with adminRole = false             - empty (omitted) if the expected result should returns records with no wildcard filter at all</description></item>
        /// <item><description>isWildcard: - true if the expected result should only returns records with wildcard = true             - false if the expected result should only returns records with wildcard = false             - empty (omitted) if the expected result should returns records with no wildcard filter at all</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // List — Lists all roles in the namespace
        // GET /iam/v4/admin/roles
        public async Task<IamModels.ModelListRoleV4Response> ListAsync(
            AdminRolesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v4/admin/roles")
                .WithBearerToken(ct)
                .WithQueryParamOptional("adminRole", req.AdminRole?.ToString().ToLower())
                .WithQueryParamOptional("isWildcard", req.IsWildcard?.ToString().ToLower())
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelListRoleV4Response>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a new role</summary>
        /// <remarks>
        /// <para>Creates a role with the specified configuration:</para>
        /// <para>- `roleName`: role name, alphanumeric, no special characters allowed (required)</para>
        /// <para>- `adminRole`: whether the role is for admin users (default false)</para>
        /// <para>- `isWildcard`: whether the role is assignable to a wildcard (*) namespace (default false)</para>
        /// <para>- `deletable`: whether the role is deletable (default true)</para>
        /// <para>Required permission: ADMIN:ROLE [CREATE]</para>
        /// </remarks>
        // Create — Creates a new role
        // POST /iam/v4/admin/roles
        public async Task<IamModels.ModelRoleV4Response> CreateAsync(
            AdminRolesCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/admin/roles")
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelRoleV4Response>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a role by ID</summary>
        /// <remarks>
        /// <para>Retrieves the specified admin role.</para>
        /// <para>Required permission: ADMIN:ROLE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>roleId: IAM role ID</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a role by ID
        // GET /iam/v4/admin/roles/{roleId}
        public async Task<IamModels.ModelRoleV4Response> GetAsync(
            AdminRolesGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v4/admin/roles/{roleId}")
                .WithPathParam("roleId", req.RoleId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelRoleV4Response>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a role</summary>
        /// <remarks>
        /// <para>Removes role ID from user's Roles and NamespaceRoles before deleting the role.</para>
        /// <para>Required permission: ADMIN:ROLE [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>roleId: IAM role ID</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a role
        // DELETE /iam/v4/admin/roles/{roleId}
        public async Task DeleteAsync(
            AdminRolesDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/iam/v4/admin/roles/{roleId}")
                .WithPathParam("roleId", req.RoleId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Updates a role</summary>
        /// <remarks>
        /// <para>Updates a role with the specified configuration:</para>
        /// <para>- `roleName`: role name, alphanumeric, no special characters allowed (required)</para>
        /// <para>- `adminRole`: whether the role is for admin users (default false)</para>
        /// <para>- `isWildcard`: whether the role is assignable to a wildcard (*) namespace (default false)</para>
        /// <para>- `deletable`: whether the role is deletable (optional)</para>
        /// <para>Required permission: ADMIN:ROLE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>roleId: IAM role ID</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a role
        // PATCH /iam/v4/admin/roles/{roleId}
        public async Task<IamModels.ModelRoleV4Response> UpdateAsync(
            AdminRolesUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/iam/v4/admin/roles/{roleId}")
                .WithPathParam("roleId", req.RoleId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelRoleV4Response>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Replaces all permissions assigned to a role</summary>
        /// <remarks>
        /// <para>Replaces the role's current permissions with the provided list. Permissions can include a schedule using quartz-compatible cron syntax.</para>
        /// <para>Required permission: ADMIN:ROLE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>roleId: IAM role ID</description></item>
        /// </list>
        /// </remarks>
        // UpdatePermissions — Replaces all permissions assigned to a role
        // PUT /iam/v4/admin/roles/{roleId}/permissions
        public async Task<IamModels.ModelRoleV4Response> UpdatePermissionsAsync(
            AdminRolesUpdatePermissionsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/iam/v4/admin/roles/{roleId}/permissions")
                .WithPathParam("roleId", req.RoleId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelRoleV4Response>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Adds permissions to a role</summary>
        /// <remarks>
        /// <para>Attaches the specified permissions to a role.</para>
        /// <para>Permissions can include a schedule as a cron string or UTC date range. Both schedule types accept quartz-compatible cron syntax. In a ranged schedule, the first element is the start date and the second is the end date. When a schedule is defined, the action value must be between 1 and 15, inclusive.</para>
        /// <para>Required permission: ADMIN:ROLE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>roleId: IAM role ID</description></item>
        /// </list>
        /// </remarks>
        // AddPermissions — Adds permissions to a role
        // POST /iam/v4/admin/roles/{roleId}/permissions
        public async Task<IamModels.ModelRoleV4Response> AddPermissionsAsync(
            AdminRolesAddPermissionsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/admin/roles/{roleId}/permissions")
                .WithPathParam("roleId", req.RoleId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelRoleV4Response>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Removes permissions from a role</summary>
        /// <remarks>
        /// <para>Removes the specified permissions from the role.</para>
        /// <para>Required permission: ADMIN:ROLE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>roleId: IAM role ID</description></item>
        /// </list>
        /// </remarks>
        // RemovePermissions — Removes permissions from a role
        // DELETE /iam/v4/admin/roles/{roleId}/permissions
        public async Task RemovePermissionsAsync(
            AdminRolesRemovePermissionsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/iam/v4/admin/roles/{roleId}/permissions")
                .WithPathParam("roleId", req.RoleId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Lists users assigned to a role</summary>
        /// <remarks>
        /// <para>Query all users that has the specified role.</para>
        /// <para>Required permission: ADMIN:ROLE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>roleId: IAM role ID</description></item>
        /// <item><description>after: Cursor for forward pagination</description></item>
        /// <item><description>before: Cursor for backward pagination</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// </list>
        /// </remarks>
        // ListAssignedUsers — Lists users assigned to a role
        // GET /iam/v4/admin/roles/{roleId}/users
        public async Task<IamModels.ModelListAssignedUsersV4Response> ListAssignedUsersAsync(
            AdminRolesListAssignedUsersRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v4/admin/roles/{roleId}/users")
                .WithPathParam("roleId", req.RoleId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("after", req.After)
                .WithQueryParamOptional("before", req.Before)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelListAssignedUsersV4Response>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Assigns a user to a role</summary>
        /// <remarks>
        /// <para>Assigns a user to the role.</para>
        /// <para>- **userId** (required): the user's ID</para>
        /// <para>- **namespace** (required): the user's namespace</para>
        /// <para>- **assignedNamespaces** (required): namespaces to assign to the user for this role</para>
        /// <para>Required permission: ADMIN:ROLE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>roleId: IAM role ID</description></item>
        /// </list>
        /// </remarks>
        // AssignUser — Assigns a user to a role
        // POST /iam/v4/admin/roles/{roleId}/users
        public async Task<IamModels.ModelAssignedUserV4Response> AssignUserAsync(
            AdminRolesAssignUserRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/admin/roles/{roleId}/users")
                .WithPathParam("roleId", req.RoleId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelAssignedUserV4Response>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Revokes a user from a role</summary>
        /// <remarks>
        /// <para>Current implementation will revoke user from role in all assigned namespaces.</para>
        /// <para>Parameters:</para>
        /// <para>- userId: string  (required)</para>
        /// <para>- namespace: string (user's namespace)  (required)</para>
        /// <para>Required permission: ADMIN:ROLE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>roleId: IAM role ID</description></item>
        /// </list>
        /// </remarks>
        // RevokeUsers — Revokes a user from a role
        // DELETE /iam/v4/admin/roles/{roleId}/users
        public async Task RevokeUsersAsync(
            AdminRolesRevokeUsersRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/iam/v4/admin/roles/{roleId}/users")
                .WithPathParam("roleId", req.RoleId)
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
}