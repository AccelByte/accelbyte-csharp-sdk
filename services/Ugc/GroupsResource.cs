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
using UgcModels = AccelByte.SDK.Services.Ugc.Models;

namespace AccelByte.SDK.Services.Ugc
{




    // GroupsListRequest — Lists all groups for a user
    // GET /ugc/v1/public/namespaces/{namespace}/users/{userId}/groups
    public class GroupsListRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public GroupsListRequest(string userId)
        {
            UserId = userId;
        }
    }

    // GroupsCreateRequest — Creates a content group for a user
    // POST /ugc/v1/public/namespaces/{namespace}/users/{userId}/groups
    public class GroupsCreateRequest
    {
        // Required
        public string UserId { get; }
        public UgcModels.ModelsCreateGroupRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public GroupsCreateRequest(string userId, UgcModels.ModelsCreateGroupRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // GroupsGetRequest — Retrieves a content group for a user
    // GET /ugc/v1/public/namespaces/{namespace}/users/{userId}/groups/{groupId}
    public class GroupsGetRequest
    {
        // Required
        public string GroupId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public GroupsGetRequest(string groupId, string userId)
        {
            GroupId = groupId;
            UserId = userId;
        }
    }

    // GroupsUpdateRequest — Updates a content group for a user
    // PUT /ugc/v1/public/namespaces/{namespace}/users/{userId}/groups/{groupId}
    public class GroupsUpdateRequest
    {
        // Required
        public string GroupId { get; }
        public string UserId { get; }
        public UgcModels.ModelsCreateGroupRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public GroupsUpdateRequest(string groupId, string userId, UgcModels.ModelsCreateGroupRequest body)
        {
            GroupId = groupId;
            UserId = userId;
            Body = body;
        }
    }

    // GroupsDeleteRequest — Deletes a content group for a user
    // DELETE /ugc/v1/public/namespaces/{namespace}/users/{userId}/groups/{groupId}
    public class GroupsDeleteRequest
    {
        // Required
        public string GroupId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public GroupsDeleteRequest(string groupId, string userId)
        {
            GroupId = groupId;
            UserId = userId;
        }
    }

    // GroupsListContentV1Request — Lists content in a group (legacy)
    // GET /ugc/v1/public/namespaces/{namespace}/users/{userId}/groups/{groupId}/contents
    public class GroupsListContentV1Request
    {
        // Required
        public string GroupId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public GroupsListContentV1Request(string groupId, string userId)
        {
            GroupId = groupId;
            UserId = userId;
        }
    }

    // GroupsListContentRequest — Lists content entries belonging to a group
    // GET /ugc/v2/public/namespaces/{namespace}/users/{userId}/groups/{groupId}/contents
    public class GroupsListContentRequest
    {
        // Required
        public string GroupId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public GroupsListContentRequest(string groupId, string userId)
        {
            GroupId = groupId;
            UserId = userId;
        }
    }


    // GroupsResource — public-scoped groups operations.
    public class GroupsResource
    {
        private readonly IAccelByteInstance _sdk;

        public GroupsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists all groups for a user</summary>
        /// <remarks>
        /// <para>Get user groups paginated</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CONTENTGROUP [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // List — Lists all groups for a user
        // GET /ugc/v1/public/namespaces/{namespace}/users/{userId}/groups
        public async Task<UgcModels.ModelsPaginatedGroupResponse> ListAsync(
            GroupsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v1/public/namespaces/{namespace}/users/{userId}/groups")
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

            return JsonConvert.DeserializeObject<UgcModels.ModelsPaginatedGroupResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a content group for a user</summary>
        /// <remarks>
        /// <para>Create group</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CONTENTGROUP [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a content group for a user
        // POST /ugc/v1/public/namespaces/{namespace}/users/{userId}/groups
        public async Task<UgcModels.ModelsCreateGroupResponse> CreateAsync(
            GroupsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/ugc/v1/public/namespaces/{namespace}/users/{userId}/groups")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsCreateGroupResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a content group for a user</summary>
        /// <remarks>
        /// <para>Get user groups by group ID</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CONTENTGROUP [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier for the group.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a content group for a user
        // GET /ugc/v1/public/namespaces/{namespace}/users/{userId}/groups/{groupId}
        public async Task<UgcModels.ModelsCreateGroupResponse> GetAsync(
            GroupsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v1/public/namespaces/{namespace}/users/{userId}/groups/{groupId}")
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

            return JsonConvert.DeserializeObject<UgcModels.ModelsCreateGroupResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a content group for a user</summary>
        /// <remarks>
        /// <para>Replace group name and contents with new ones</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CONTENTGROUP [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier for the group.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a content group for a user
        // PUT /ugc/v1/public/namespaces/{namespace}/users/{userId}/groups/{groupId}
        public async Task<UgcModels.ModelsCreateGroupResponse> UpdateAsync(
            GroupsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/ugc/v1/public/namespaces/{namespace}/users/{userId}/groups/{groupId}")
                .WithPathParam("groupId", req.GroupId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsCreateGroupResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a content group for a user</summary>
        /// <remarks>
        /// <para>Delete user group by group ID</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CONTENTGROUP [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier for the group.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a content group for a user
        // DELETE /ugc/v1/public/namespaces/{namespace}/users/{userId}/groups/{groupId}
        public async Task DeleteAsync(
            GroupsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/ugc/v1/public/namespaces/{namespace}/users/{userId}/groups/{groupId}")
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

            
        }

        /// <summary>Lists content in a group (legacy)</summary>
        /// <remarks>
        /// <para>Lists content entries belonging to a group. Supports offset-based pagination using the offset and limit parameters.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CONTENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier for the group.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use ListContentAsync() instead. This is API v1, an older version kept for compatibility.")]
        // ListContentV1 — Lists content in a group (legacy)
        // GET /ugc/v1/public/namespaces/{namespace}/users/{userId}/groups/{groupId}/contents
        public async Task<UgcModels.ModelsPaginatedContentDownloadResponseV1> ListContentV1Async(
            GroupsListContentV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v1/public/namespaces/{namespace}/users/{userId}/groups/{groupId}/contents")
                .WithPathParam("groupId", req.GroupId)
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

            return JsonConvert.DeserializeObject<UgcModels.ModelsPaginatedContentDownloadResponseV1>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists content entries belonging to a group</summary>
        /// <remarks>
        /// <para>Lists content entries belonging to a group. Supports offset-based pagination using the offset and limit parameters.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CONTENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier for the group.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListContent — Lists content entries belonging to a group
        // GET /ugc/v2/public/namespaces/{namespace}/users/{userId}/groups/{groupId}/contents
        public async Task<UgcModels.ModelsPaginatedContentDownloadResponse> ListContentAsync(
            GroupsListContentRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v2/public/namespaces/{namespace}/users/{userId}/groups/{groupId}/contents")
                .WithPathParam("groupId", req.GroupId)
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

            return JsonConvert.DeserializeObject<UgcModels.ModelsPaginatedContentDownloadResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminGroupsListRequest — Lists all user groups in a namespace
    // GET /ugc/v1/admin/namespaces/{namespace}/groups
    public class AdminGroupsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminGroupsListRequest()
        {
        }
    }

    // AdminGroupsCreateRequest — Creates a group in the namespace
    // POST /ugc/v1/admin/namespaces/{namespace}/groups
    public class AdminGroupsCreateRequest
    {
        // Required
        public UgcModels.ModelsCreateGroupRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGroupsCreateRequest(UgcModels.ModelsCreateGroupRequest body)
        {
            Body = body;
        }
    }

    // AdminGroupsGetRequest — Retrieves a specific user group by ID
    // GET /ugc/v1/admin/namespaces/{namespace}/groups/{groupId}
    public class AdminGroupsGetRequest
    {
        // Required
        public string GroupId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGroupsGetRequest(string groupId)
        {
            GroupId = groupId;
        }
    }

    // AdminGroupsUpdateRequest — Updates a group by replacing its name and contents
    // PUT /ugc/v1/admin/namespaces/{namespace}/groups/{groupId}
    public class AdminGroupsUpdateRequest
    {
        // Required
        public string GroupId { get; }
        public UgcModels.ModelsCreateGroupRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGroupsUpdateRequest(string groupId, UgcModels.ModelsCreateGroupRequest body)
        {
            GroupId = groupId;
            Body = body;
        }
    }

    // AdminGroupsDeleteRequest — Deletes a group by ID
    // DELETE /ugc/v1/admin/namespaces/{namespace}/groups/{groupId}
    public class AdminGroupsDeleteRequest
    {
        // Required
        public string GroupId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGroupsDeleteRequest(string groupId)
        {
            GroupId = groupId;
        }
    }

    // AdminGroupsListContentV1Request — Lists contents belonging to a group (legacy)
    // GET /ugc/v1/admin/namespaces/{namespace}/groups/{groupId}/contents
    public class AdminGroupsListContentV1Request
    {
        // Required
        public string GroupId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminGroupsListContentV1Request(string groupId)
        {
            GroupId = groupId;
        }
    }

    // AdminGroupsListUserRequest — Lists all groups for a user
    // GET /ugc/v1/admin/namespaces/{namespace}/users/{userId}/groups
    public class AdminGroupsListUserRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminGroupsListUserRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminGroupsGetUserRequest — Retrieves a specific group for a user
    // GET /ugc/v1/admin/namespaces/{namespace}/users/{userId}/groups/{groupId}
    public class AdminGroupsGetUserRequest
    {
        // Required
        public string GroupId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGroupsGetUserRequest(string groupId, string userId)
        {
            GroupId = groupId;
            UserId = userId;
        }
    }

    // AdminGroupsUpdateUserRequest — Updates a group for a user
    // PUT /ugc/v1/admin/namespaces/{namespace}/users/{userId}/groups/{groupId}
    public class AdminGroupsUpdateUserRequest
    {
        // Required
        public string GroupId { get; }
        public string UserId { get; }
        public UgcModels.ModelsCreateGroupRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGroupsUpdateUserRequest(string groupId, string userId, UgcModels.ModelsCreateGroupRequest body)
        {
            GroupId = groupId;
            UserId = userId;
            Body = body;
        }
    }

    // AdminGroupsDeleteUserRequest — Deletes a group for a user
    // DELETE /ugc/v1/admin/namespaces/{namespace}/users/{userId}/groups/{groupId}
    public class AdminGroupsDeleteUserRequest
    {
        // Required
        public string GroupId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGroupsDeleteUserRequest(string groupId, string userId)
        {
            GroupId = groupId;
            UserId = userId;
        }
    }

    // AdminGroupsListContentsUserRequest — Lists contents belonging to a group for a user (legacy)
    // GET /ugc/v1/admin/namespaces/{namespace}/users/{userId}/groups/{groupId}/contents
    public class AdminGroupsListContentsUserRequest
    {
        // Required
        public string GroupId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminGroupsListContentsUserRequest(string groupId, string userId)
        {
            GroupId = groupId;
            UserId = userId;
        }
    }

    // AdminGroupsListContentRequest — Lists content in a group
    // GET /ugc/v2/admin/namespaces/{namespace}/groups/{groupId}/contents
    public class AdminGroupsListContentRequest
    {
        // Required
        public string GroupId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminGroupsListContentRequest(string groupId)
        {
            GroupId = groupId;
        }
    }

    // AdminGroupsListContentUserRequest — Lists content in a group for a user
    // GET /ugc/v2/admin/namespaces/{namespace}/users/{userId}/groups/{groupId}/contents
    public class AdminGroupsListContentUserRequest
    {
        // Required
        public string GroupId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminGroupsListContentUserRequest(string groupId, string userId)
        {
            GroupId = groupId;
            UserId = userId;
        }
    }


    // AdminGroupsResource — admin-scoped groups operations.
    public class AdminGroupsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminGroupsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists all user groups in a namespace</summary>
        /// <remarks>
        /// <para>Get user group paginated</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENTGROUP [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // List — Lists all user groups in a namespace
        // GET /ugc/v1/admin/namespaces/{namespace}/groups
        public async Task<UgcModels.ModelsPaginatedGroupResponse> ListAsync(
            AdminGroupsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/groups")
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

            return JsonConvert.DeserializeObject<UgcModels.ModelsPaginatedGroupResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a group in the namespace</summary>
        /// <remarks>
        /// <para>Create group</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENTGROUP [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a group in the namespace
        // POST /ugc/v1/admin/namespaces/{namespace}/groups
        public async Task<UgcModels.ModelsCreateGroupResponse> CreateAsync(
            AdminGroupsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/groups")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsCreateGroupResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a specific user group by ID</summary>
        /// <remarks>
        /// <para>Get user group by group ID</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENTGROUP [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier of the group.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a specific user group by ID
        // GET /ugc/v1/admin/namespaces/{namespace}/groups/{groupId}
        public async Task<UgcModels.ModelsCreateGroupResponse> GetAsync(
            AdminGroupsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/groups/{groupId}")
                .WithPathParam("groupId", req.GroupId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsCreateGroupResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a group by replacing its name and contents</summary>
        /// <remarks>
        /// <para>Replace group name and contents with new ones.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENTGROUP [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier of the group to update.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a group by replacing its name and contents
        // PUT /ugc/v1/admin/namespaces/{namespace}/groups/{groupId}
        public async Task<UgcModels.ModelsCreateGroupResponse> UpdateAsync(
            AdminGroupsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/groups/{groupId}")
                .WithPathParam("groupId", req.GroupId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsCreateGroupResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a group by ID</summary>
        /// <remarks>
        /// <para>Delete group by group ID</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENTGROUP [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier of the group to delete.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a group by ID
        // DELETE /ugc/v1/admin/namespaces/{namespace}/groups/{groupId}
        public async Task DeleteAsync(
            AdminGroupsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/groups/{groupId}")
                .WithPathParam("groupId", req.GroupId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Lists contents belonging to a group (legacy)</summary>
        /// <remarks>
        /// <para>Lists contents belonging to the specified group. Use `limit` and `offset` to paginate results.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier of the group.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use ListContentAsync() instead. This is API v1, an older version kept for compatibility.")]
        // ListContentV1 — Lists contents belonging to a group (legacy)
        // GET /ugc/v1/admin/namespaces/{namespace}/groups/{groupId}/contents
        public async Task<UgcModels.ModelsPaginatedContentDownloadResponseV1> ListContentV1Async(
            AdminGroupsListContentV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/groups/{groupId}/contents")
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

            return JsonConvert.DeserializeObject<UgcModels.ModelsPaginatedContentDownloadResponseV1>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists all groups for a user</summary>
        /// <remarks>
        /// <para>Get user group paginated</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENTGROUP [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListUser — Lists all groups for a user
        // GET /ugc/v1/admin/namespaces/{namespace}/users/{userId}/groups
        public async Task<UgcModels.ModelsPaginatedGroupResponse> ListUserAsync(
            AdminGroupsListUserRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/users/{userId}/groups")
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

            return JsonConvert.DeserializeObject<UgcModels.ModelsPaginatedGroupResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a specific group for a user</summary>
        /// <remarks>
        /// <para>Get user group by group ID</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENTGROUP [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier of the group.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GetUser — Retrieves a specific group for a user
        // GET /ugc/v1/admin/namespaces/{namespace}/users/{userId}/groups/{groupId}
        public async Task<UgcModels.ModelsCreateGroupResponse> GetUserAsync(
            AdminGroupsGetUserRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/users/{userId}/groups/{groupId}")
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

            return JsonConvert.DeserializeObject<UgcModels.ModelsCreateGroupResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a group for a user</summary>
        /// <remarks>
        /// <para>Replace group name and contents with new ones.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENTGROUP [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier of the group to update.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // UpdateUser — Updates a group for a user
        // PUT /ugc/v1/admin/namespaces/{namespace}/users/{userId}/groups/{groupId}
        public async Task<UgcModels.ModelsCreateGroupResponse> UpdateUserAsync(
            AdminGroupsUpdateUserRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/users/{userId}/groups/{groupId}")
                .WithPathParam("groupId", req.GroupId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsCreateGroupResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a group for a user</summary>
        /// <remarks>
        /// <para>Delete group</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENTGROUP [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier of the group to delete.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // DeleteUser — Deletes a group for a user
        // DELETE /ugc/v1/admin/namespaces/{namespace}/users/{userId}/groups/{groupId}
        public async Task DeleteUserAsync(
            AdminGroupsDeleteUserRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/users/{userId}/groups/{groupId}")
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

            
        }

        /// <summary>Lists contents belonging to a group for a user (legacy)</summary>
        /// <remarks>
        /// <para>Lists contents belonging to the specified group for a user. Use `limit` and `offset` to paginate results.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier of the group.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListContentsUser — Lists contents belonging to a group for a user (legacy)
        // GET /ugc/v1/admin/namespaces/{namespace}/users/{userId}/groups/{groupId}/contents
        public async Task<UgcModels.ModelsPaginatedContentDownloadResponseV1> ListContentsUserAsync(
            AdminGroupsListContentsUserRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/users/{userId}/groups/{groupId}/contents")
                .WithPathParam("groupId", req.GroupId)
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

            return JsonConvert.DeserializeObject<UgcModels.ModelsPaginatedContentDownloadResponseV1>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists content in a group</summary>
        /// <remarks>
        /// <para>Lists content entries belonging to a group. Supports offset-based pagination using the offset and limit parameters.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier for the group.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListContent — Lists content in a group
        // GET /ugc/v2/admin/namespaces/{namespace}/groups/{groupId}/contents
        public async Task<UgcModels.ModelsPaginatedContentDownloadResponse> ListContentAsync(
            AdminGroupsListContentRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v2/admin/namespaces/{namespace}/groups/{groupId}/contents")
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

            return JsonConvert.DeserializeObject<UgcModels.ModelsPaginatedContentDownloadResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists content in a group for a user</summary>
        /// <remarks>
        /// <para>Lists content entries belonging to a group. Supports offset-based pagination using the offset and limit parameters.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier for the group.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListContentUser — Lists content in a group for a user
        // GET /ugc/v2/admin/namespaces/{namespace}/users/{userId}/groups/{groupId}/contents
        public async Task<UgcModels.ModelsPaginatedContentDownloadResponse> ListContentUserAsync(
            AdminGroupsListContentUserRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v2/admin/namespaces/{namespace}/users/{userId}/groups/{groupId}/contents")
                .WithPathParam("groupId", req.GroupId)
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

            return JsonConvert.DeserializeObject<UgcModels.ModelsPaginatedContentDownloadResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}