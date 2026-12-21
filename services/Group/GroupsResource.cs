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




    // GroupsListRequest — Lists public and open groups
    // GET /group/v1/public/namespaces/{namespace}/groups
    public class GroupsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string GroupName { get; set; }
        public string GroupRegion { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public GroupsListRequest()
        {
        }
    }

    // GroupsCreateV1Request — Creates a new group
    // POST /group/v1/public/namespaces/{namespace}/groups
    public class GroupsCreateV1Request
    {
        // Required
        public GroupModels.ModelsPublicCreateNewGroupRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public GroupsCreateV1Request(GroupModels.ModelsPublicCreateNewGroupRequest body)
        {
            Body = body;
        }
    }

    // GroupsGetRequest — Retrieves group information
    // GET /group/v1/public/namespaces/{namespace}/groups/{groupId}
    public class GroupsGetRequest
    {
        // Required
        public string GroupId { get; }

        // Optional
        public string Namespace { get; set; }

        public GroupsGetRequest(string groupId)
        {
            GroupId = groupId;
        }
    }

    // GroupsSetV1Request — Replaces an existing group
    // PUT /group/v1/public/namespaces/{namespace}/groups/{groupId}
    public class GroupsSetV1Request
    {
        // Required
        public string GroupId { get; }
        public GroupModels.ModelsUpdateGroupRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public GroupsSetV1Request(string groupId, GroupModels.ModelsUpdateGroupRequest body)
        {
            GroupId = groupId;
            Body = body;
        }
    }

    // GroupsDeleteV1Request — Deletes a group
    // DELETE /group/v1/public/namespaces/{namespace}/groups/{groupId}
    public class GroupsDeleteV1Request
    {
        // Required
        public string GroupId { get; }

        // Optional
        public string Namespace { get; set; }

        public GroupsDeleteV1Request(string groupId)
        {
            GroupId = groupId;
        }
    }

    // GroupsUpdateV1Request — Updates an existing group
    // PATCH /group/v1/public/namespaces/{namespace}/groups/{groupId}
    public class GroupsUpdateV1Request
    {
        // Required
        public string GroupId { get; }
        public GroupModels.ModelsUpdateGroupRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public GroupsUpdateV1Request(string groupId, GroupModels.ModelsUpdateGroupRequest body)
        {
            GroupId = groupId;
            Body = body;
        }
    }

    // GroupsUpdateCustomAttributesV1Request — Replaces custom attributes for a group
    // PUT /group/v1/public/namespaces/{namespace}/groups/{groupId}/attributes/custom
    public class GroupsUpdateCustomAttributesV1Request
    {
        // Required
        public string GroupId { get; }
        public GroupModels.ModelsUpdateGroupCustomAttributesRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public GroupsUpdateCustomAttributesV1Request(string groupId, GroupModels.ModelsUpdateGroupCustomAttributesRequest body)
        {
            GroupId = groupId;
            Body = body;
        }
    }

    // GroupsUpdateCustomRuleV1Request — Updates custom rules for a group
    // PUT /group/v1/public/namespaces/{namespace}/groups/{groupId}/rules/custom
    public class GroupsUpdateCustomRuleV1Request
    {
        // Required
        public string GroupId { get; }
        public GroupModels.ModelsUpdateGroupCustomRuleRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public GroupsUpdateCustomRuleV1Request(string groupId, GroupModels.ModelsUpdateGroupCustomRuleRequest body)
        {
            GroupId = groupId;
            Body = body;
        }
    }

    // GroupsUpdatePredefinedRuleV1Request — Updates a predefined rule in a group
    // PUT /group/v1/public/namespaces/{namespace}/groups/{groupId}/rules/defined/{allowedAction}
    public class GroupsUpdatePredefinedRuleV1Request
    {
        // Required
        public string AllowedAction { get; }
        public string GroupId { get; }
        public GroupModels.ModelsUpdateGroupPredefinedRuleRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public GroupsUpdatePredefinedRuleV1Request(string allowedAction, string groupId, GroupModels.ModelsUpdateGroupPredefinedRuleRequest body)
        {
            AllowedAction = allowedAction;
            GroupId = groupId;
            Body = body;
        }
    }

    // GroupsDeletePredefinedRuleV1Request — Deletes a predefined rule from a group
    // DELETE /group/v1/public/namespaces/{namespace}/groups/{groupId}/rules/defined/{allowedAction}
    public class GroupsDeletePredefinedRuleV1Request
    {
        // Required
        public string AllowedAction { get; }
        public string GroupId { get; }

        // Optional
        public string Namespace { get; set; }

        public GroupsDeletePredefinedRuleV1Request(string allowedAction, string groupId)
        {
            AllowedAction = allowedAction;
            GroupId = groupId;
        }
    }

    // GroupsCreateRequest — Creates a new group
    // POST /group/v2/public/namespaces/{namespace}/groups
    public class GroupsCreateRequest
    {
        // Required
        public GroupModels.ModelsPublicCreateNewGroupRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public GroupsCreateRequest(GroupModels.ModelsPublicCreateNewGroupRequest body)
        {
            Body = body;
        }
    }

    // GroupsBulkGetRequest — Retrieves groups by IDs
    // POST /group/v2/public/namespaces/{namespace}/groups/bulk
    public class GroupsBulkGetRequest
    {
        // Required
        public GroupModels.ModelsGetGroupListRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public GroupsBulkGetRequest(GroupModels.ModelsGetGroupListRequest body)
        {
            Body = body;
        }
    }

    // GroupsSetRequest — Replaces an existing group
    // PUT /group/v2/public/namespaces/{namespace}/groups/{groupId}
    public class GroupsSetRequest
    {
        // Required
        public string GroupId { get; }
        public GroupModels.ModelsUpdateGroupRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public GroupsSetRequest(string groupId, GroupModels.ModelsUpdateGroupRequest body)
        {
            GroupId = groupId;
            Body = body;
        }
    }

    // GroupsDeleteRequest — Deletes a group
    // DELETE /group/v2/public/namespaces/{namespace}/groups/{groupId}
    public class GroupsDeleteRequest
    {
        // Required
        public string GroupId { get; }

        // Optional
        public string Namespace { get; set; }

        public GroupsDeleteRequest(string groupId)
        {
            GroupId = groupId;
        }
    }

    // GroupsUpdateRequest — Updates an existing group
    // PATCH /group/v2/public/namespaces/{namespace}/groups/{groupId}
    public class GroupsUpdateRequest
    {
        // Required
        public string GroupId { get; }
        public GroupModels.ModelsUpdateGroupRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public GroupsUpdateRequest(string groupId, GroupModels.ModelsUpdateGroupRequest body)
        {
            GroupId = groupId;
            Body = body;
        }
    }

    // GroupsUpdateCustomAttributesRequest — Replaces custom attributes for a group
    // PUT /group/v2/public/namespaces/{namespace}/groups/{groupId}/attributes/custom
    public class GroupsUpdateCustomAttributesRequest
    {
        // Required
        public string GroupId { get; }
        public GroupModels.ModelsUpdateGroupCustomAttributesRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public GroupsUpdateCustomAttributesRequest(string groupId, GroupModels.ModelsUpdateGroupCustomAttributesRequest body)
        {
            GroupId = groupId;
            Body = body;
        }
    }

    // GroupsUpdateCustomRuleRequest — Updates custom rules for a group
    // PUT /group/v2/public/namespaces/{namespace}/groups/{groupId}/rules/custom
    public class GroupsUpdateCustomRuleRequest
    {
        // Required
        public string GroupId { get; }
        public GroupModels.ModelsUpdateGroupCustomRuleRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public GroupsUpdateCustomRuleRequest(string groupId, GroupModels.ModelsUpdateGroupCustomRuleRequest body)
        {
            GroupId = groupId;
            Body = body;
        }
    }

    // GroupsUpdatePredefinedRuleRequest — Updates a predefined rule in a group
    // PUT /group/v2/public/namespaces/{namespace}/groups/{groupId}/rules/defined/{allowedAction}
    public class GroupsUpdatePredefinedRuleRequest
    {
        // Required
        public string AllowedAction { get; }
        public string GroupId { get; }
        public GroupModels.ModelsUpdateGroupPredefinedRuleRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public GroupsUpdatePredefinedRuleRequest(string allowedAction, string groupId, GroupModels.ModelsUpdateGroupPredefinedRuleRequest body)
        {
            AllowedAction = allowedAction;
            GroupId = groupId;
            Body = body;
        }
    }

    // GroupsDeletePredefinedRuleRequest — Deletes a predefined rule from a group
    // DELETE /group/v2/public/namespaces/{namespace}/groups/{groupId}/rules/defined/{allowedAction}
    public class GroupsDeletePredefinedRuleRequest
    {
        // Required
        public string AllowedAction { get; }
        public string GroupId { get; }

        // Optional
        public string Namespace { get; set; }

        public GroupsDeletePredefinedRuleRequest(string allowedAction, string groupId)
        {
            AllowedAction = allowedAction;
            GroupId = groupId;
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

        /// <summary>Lists public and open groups</summary>
        /// <remarks>
        /// <para>Lists OPEN and PUBLIC groups in the namespace. Supports filtering by group name and region. Use the limit and offset parameters to paginate results.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>groupName: Query Group Name</description></item>
        /// <item><description>groupRegion: Query Group Region</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // List — Lists public and open groups
        // GET /group/v1/public/namespaces/{namespace}/groups
        public async Task<GroupModels.ModelsGetGroupsListResponse> ListAsync(
            GroupsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/group/v1/public/namespaces/{namespace}/groups")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("groupName", req.GroupName)
                .WithQueryParamOptional("groupRegion", req.GroupRegion)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GroupModels.ModelsGetGroupsListResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a new group</summary>
        /// <remarks>
        /// <para>Specify **groupName** and **groupRegion** (required). Optionally include **groupDescription**, **groupIcon**, and **customAttributes**.</para>
        /// <para>Group rules (**groupRules**) can define custom rules and predefined rules scoped to this group:</para>
        /// <para>*   **allowedAction**: available actions — joinGroup or createGroup</para>
        /// <para>*   **ruleAttribute**: player attribute to check</para>
        /// <para>*   **ruleCriteria**: comparison type — EQUAL, MINIMUM, or MAXIMUM</para>
        /// <para>*   **ruleValue**: value to compare against</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use CreateAsync() instead. This is API v1, an older version kept for compatibility.")]
        // CreateV1 — Creates a new group
        // POST /group/v1/public/namespaces/{namespace}/groups
        public async Task<GroupModels.ModelsGroupResponse> CreateV1Async(
            GroupsCreateV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/group/v1/public/namespaces/{namespace}/groups")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GroupModels.ModelsGroupResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves group information</summary>
        /// <remarks>
        /// <para>By its ID.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier for the group.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves group information
        // GET /group/v1/public/namespaces/{namespace}/groups/{groupId}
        public async Task<GroupModels.ModelsGroupResponse> GetAsync(
            GroupsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/group/v1/public/namespaces/{namespace}/groups/{groupId}")
                .WithPathParam("groupId", req.GroupId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GroupModels.ModelsGroupResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Replaces an existing group</summary>
        /// <remarks>
        /// <para>Requires the GROUP [UPDATE] member role permission. Verifies that the requesting user belongs to the specified group.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier for the group to replace.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use SetAsync() instead. This is API v1, an older version kept for compatibility.")]
        // SetV1 — Replaces an existing group
        // PUT /group/v1/public/namespaces/{namespace}/groups/{groupId}
        public async Task<GroupModels.ModelsGroupResponse> SetV1Async(
            GroupsSetV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/group/v1/public/namespaces/{namespace}/groups/{groupId}")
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

            return JsonConvert.DeserializeObject<GroupModels.ModelsGroupResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a group</summary>
        /// <remarks>
        /// <para>Requires the GROUP [DELETE] member role permission. Verifies that the requesting user belongs to the specified group.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier for the group to delete.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use DeleteAsync() instead. This is API v1, an older version kept for compatibility.")]
        // DeleteV1 — Deletes a group
        // DELETE /group/v1/public/namespaces/{namespace}/groups/{groupId}
        public async Task DeleteV1Async(
            GroupsDeleteV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/group/v1/public/namespaces/{namespace}/groups/{groupId}")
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

        /// <summary>Updates an existing group</summary>
        /// <remarks>
        /// <para>Supports partial updates — only the provided fields change. Requires the GROUP [UPDATE] member role permission. Verifies that the requesting user belongs to the specified group.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier for the group to update.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use UpdateAsync() instead. This is API v1, an older version kept for compatibility.")]
        // UpdateV1 — Updates an existing group
        // PATCH /group/v1/public/namespaces/{namespace}/groups/{groupId}
        public async Task<GroupModels.ModelsGroupResponse> UpdateV1Async(
            GroupsUpdateV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/group/v1/public/namespaces/{namespace}/groups/{groupId}")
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

            return JsonConvert.DeserializeObject<GroupModels.ModelsGroupResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Replaces custom attributes for a group</summary>
        /// <remarks>
        /// <para>Replaces all custom attributes for a group. Requires the GROUP [UPDATE] member role permission. Verifies that the requesting user belongs to the specified group.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier for the group.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use UpdateCustomAttributesAsync() instead. This is API v1, an older version kept for compatibility.")]
        // UpdateCustomAttributesV1 — Replaces custom attributes for a group
        // PUT /group/v1/public/namespaces/{namespace}/groups/{groupId}/attributes/custom
        public async Task<GroupModels.ModelsGroupResponse> UpdateCustomAttributesV1Async(
            GroupsUpdateCustomAttributesV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/group/v1/public/namespaces/{namespace}/groups/{groupId}/attributes/custom")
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

            return JsonConvert.DeserializeObject<GroupModels.ModelsGroupResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates custom rules for a group</summary>
        /// <remarks>
        /// <para>Updates the custom rules for a group. Verifies that the requesting user belongs to the specified group.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier for the group.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use UpdateCustomRuleAsync() instead. This is API v1, an older version kept for compatibility.")]
        // UpdateCustomRuleV1 — Updates custom rules for a group
        // PUT /group/v1/public/namespaces/{namespace}/groups/{groupId}/rules/custom
        public async Task<GroupModels.ModelsGroupResponse> UpdateCustomRuleV1Async(
            GroupsUpdateCustomRuleV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/group/v1/public/namespaces/{namespace}/groups/{groupId}/rules/custom")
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

            return JsonConvert.DeserializeObject<GroupModels.ModelsGroupResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a predefined rule in a group</summary>
        /// <remarks>
        /// <para>For the specified allowed action. If the group does not yet define the action, the operation adds it. Requires the GROUP [UPDATE] member role permission. Verifies that the requesting user belongs to the specified group.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>allowedAction: Allowed action, any available action in service</description></item>
        /// <item><description>groupId: Unique identifier for the group.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use UpdatePredefinedRuleAsync() instead. This is API v1, an older version kept for compatibility.")]
        // UpdatePredefinedRuleV1 — Updates a predefined rule in a group
        // PUT /group/v1/public/namespaces/{namespace}/groups/{groupId}/rules/defined/{allowedAction}
        public async Task<GroupModels.ModelsGroupResponse> UpdatePredefinedRuleV1Async(
            GroupsUpdatePredefinedRuleV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/group/v1/public/namespaces/{namespace}/groups/{groupId}/rules/defined/{allowedAction}")
                .WithPathParam("allowedAction", req.AllowedAction)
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

            return JsonConvert.DeserializeObject<GroupModels.ModelsGroupResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a predefined rule from a group</summary>
        /// <remarks>
        /// <para>Based on the allowed action. Requires the GROUP [UPDATE] member role permission. Verifies that the requesting user belongs to the specified group.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>allowedAction: Allowed action, any available action in service</description></item>
        /// <item><description>groupId: Unique identifier for the group.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use DeletePredefinedRuleAsync() instead. This is API v1, an older version kept for compatibility.")]
        // DeletePredefinedRuleV1 — Deletes a predefined rule from a group
        // DELETE /group/v1/public/namespaces/{namespace}/groups/{groupId}/rules/defined/{allowedAction}
        public async Task DeletePredefinedRuleV1Async(
            GroupsDeletePredefinedRuleV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/group/v1/public/namespaces/{namespace}/groups/{groupId}/rules/defined/{allowedAction}")
                .WithPathParam("allowedAction", req.AllowedAction)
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

        /// <summary>Creates a new group</summary>
        /// <remarks>
        /// <para>Required fields: **groupName** and **groupRegion**. Optional fields: **groupDescription**, **groupIcon**, and **customAttributes**.</para>
        /// <para>Group rules (**groupRules**) can define custom rules and predefined rules scoped to this group:</para>
        /// <para>*   **allowedAction**: available actions — joinGroup or inviteGroup</para>
        /// <para>*   **ruleAttribute**: player attribute to check</para>
        /// <para>*   **ruleCriteria**: comparison type — EQUAL, MINIMUM, or MAXIMUM</para>
        /// <para>*   **ruleValue**: value to compare against</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a new group
        // POST /group/v2/public/namespaces/{namespace}/groups
        public async Task<GroupModels.ModelsGroupResponse> CreateAsync(
            GroupsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/group/v2/public/namespaces/{namespace}/groups")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GroupModels.ModelsGroupResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves groups by IDs</summary>
        /// <remarks>
        /// <para>Retrieves a list of groups by their IDs.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkGet — Retrieves groups by IDs
        // POST /group/v2/public/namespaces/{namespace}/groups/bulk
        public async Task<GroupModels.ModelsGetGroupsResponse> BulkGetAsync(
            GroupsBulkGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/group/v2/public/namespaces/{namespace}/groups/bulk")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GroupModels.ModelsGetGroupsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Replaces an existing group</summary>
        /// <remarks>
        /// <para>Requires the GROUP [UPDATE] member role permission. Verifies that the requesting user belongs to the specified group.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier for the group to replace.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Set — Replaces an existing group
        // PUT /group/v2/public/namespaces/{namespace}/groups/{groupId}
        public async Task<GroupModels.ModelsGroupResponse> SetAsync(
            GroupsSetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/group/v2/public/namespaces/{namespace}/groups/{groupId}")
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

            return JsonConvert.DeserializeObject<GroupModels.ModelsGroupResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a group</summary>
        /// <remarks>
        /// <para>Requires the GROUP [DELETE] member role permission. Verifies that the requesting user belongs to the specified group.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier for the group to delete.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a group
        // DELETE /group/v2/public/namespaces/{namespace}/groups/{groupId}
        public async Task DeleteAsync(
            GroupsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/group/v2/public/namespaces/{namespace}/groups/{groupId}")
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

        /// <summary>Updates an existing group</summary>
        /// <remarks>
        /// <para>Supports partial updates — only provided fields take effect. Requires the GROUP [UPDATE] member role permission. Verifies that the requesting user belongs to the specified group.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier for the group to update.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates an existing group
        // PATCH /group/v2/public/namespaces/{namespace}/groups/{groupId}
        public async Task<GroupModels.ModelsGroupResponse> UpdateAsync(
            GroupsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/group/v2/public/namespaces/{namespace}/groups/{groupId}")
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

            return JsonConvert.DeserializeObject<GroupModels.ModelsGroupResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Replaces custom attributes for a group</summary>
        /// <remarks>
        /// <para>Replaces all custom attributes for a group. Requires the GROUP [UPDATE] member role permission. Verifies that the requesting user belongs to the specified group.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier for the group.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateCustomAttributes — Replaces custom attributes for a group
        // PUT /group/v2/public/namespaces/{namespace}/groups/{groupId}/attributes/custom
        public async Task<GroupModels.ModelsGroupResponse> UpdateCustomAttributesAsync(
            GroupsUpdateCustomAttributesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/group/v2/public/namespaces/{namespace}/groups/{groupId}/attributes/custom")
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

            return JsonConvert.DeserializeObject<GroupModels.ModelsGroupResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates custom rules for a group</summary>
        /// <remarks>
        /// <para>Updates the custom rules for a group. Verifies that the requesting user belongs to the specified group.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier for the group.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateCustomRule — Updates custom rules for a group
        // PUT /group/v2/public/namespaces/{namespace}/groups/{groupId}/rules/custom
        public async Task<GroupModels.ModelsGroupResponse> UpdateCustomRuleAsync(
            GroupsUpdateCustomRuleRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/group/v2/public/namespaces/{namespace}/groups/{groupId}/rules/custom")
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

            return JsonConvert.DeserializeObject<GroupModels.ModelsGroupResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a predefined rule in a group</summary>
        /// <remarks>
        /// <para>For the specified allowed action. If the action is not yet defined in the group, the operation adds it. Requires the GROUP [UPDATE] member role permission. Verifies that the requesting user belongs to the specified group.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>allowedAction: Allowed action, any available action in service</description></item>
        /// <item><description>groupId: Unique identifier for the group.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdatePredefinedRule — Updates a predefined rule in a group
        // PUT /group/v2/public/namespaces/{namespace}/groups/{groupId}/rules/defined/{allowedAction}
        public async Task<GroupModels.ModelsGroupResponse> UpdatePredefinedRuleAsync(
            GroupsUpdatePredefinedRuleRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/group/v2/public/namespaces/{namespace}/groups/{groupId}/rules/defined/{allowedAction}")
                .WithPathParam("allowedAction", req.AllowedAction)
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

            return JsonConvert.DeserializeObject<GroupModels.ModelsGroupResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a predefined rule from a group</summary>
        /// <remarks>
        /// <para>Based on the allowed action. Requires the GROUP [UPDATE] member role permission. Verifies that the requesting user belongs to the specified group.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>allowedAction: Allowed action, any available action in service</description></item>
        /// <item><description>groupId: Unique identifier for the group.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // DeletePredefinedRule — Deletes a predefined rule from a group
        // DELETE /group/v2/public/namespaces/{namespace}/groups/{groupId}/rules/defined/{allowedAction}
        public async Task DeletePredefinedRuleAsync(
            GroupsDeletePredefinedRuleRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/group/v2/public/namespaces/{namespace}/groups/{groupId}/rules/defined/{allowedAction}")
                .WithPathParam("allowedAction", req.AllowedAction)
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

    }

    // AdminGroupsListRequest — Lists groups in a namespace
    // GET /group/v1/admin/namespaces/{namespace}/groups
    public class AdminGroupsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string ConfigurationCode { get; set; }
        public string GroupName { get; set; }
        public string GroupRegion { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminGroupsListRequest()
        {
        }
    }

    // AdminGroupsGetRequest — Retrieves a group by ID
    // GET /group/v1/admin/namespaces/{namespace}/groups/{groupId}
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

    // AdminGroupsDeleteRequest — Deletes an existing group
    // DELETE /group/v1/admin/namespaces/{namespace}/groups/{groupId}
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

    // AdminGroupsBulkGetRequest — Retrieves groups by IDs
    // POST /group/v2/admin/namespaces/{namespace}/groups/bulk
    public class AdminGroupsBulkGetRequest
    {
        // Required
        public GroupModels.ModelsGetGroupListRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGroupsBulkGetRequest(GroupModels.ModelsGetGroupListRequest body)
        {
            Body = body;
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

        /// <summary>Lists groups in a namespace</summary>
        /// <remarks>
        /// <para>Lists all groups in the namespace across all configuration types. Supports filtering by configuration code, group name, and region. Use the limit and offset parameters to paginate results.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:GROUP [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>configurationCode: Query Group Configuration Code</description></item>
        /// <item><description>groupName: Query Group Name</description></item>
        /// <item><description>groupRegion: Query Group Region</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // List — Lists groups in a namespace
        // GET /group/v1/admin/namespaces/{namespace}/groups
        public async Task<GroupModels.ModelsGetGroupsListResponse> ListAsync(
            AdminGroupsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/group/v1/admin/namespaces/{namespace}/groups")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("configurationCode", req.ConfigurationCode)
                .WithQueryParamOptional("groupName", req.GroupName)
                .WithQueryParamOptional("groupRegion", req.GroupRegion)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GroupModels.ModelsGetGroupsListResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a group by ID</summary>
        /// <remarks>
        /// <para>Retrieves group information by its ID.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:GROUP [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier for the group.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a group by ID
        // GET /group/v1/admin/namespaces/{namespace}/groups/{groupId}
        public async Task<GroupModels.ModelsGroupResponse> GetAsync(
            AdminGroupsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/group/v1/admin/namespaces/{namespace}/groups/{groupId}")
                .WithPathParam("groupId", req.GroupId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GroupModels.ModelsGroupResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes an existing group</summary>
        /// <remarks>
        /// <para>Deletes a group by its ID. Returns 404 if the group does not exist.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:GROUP:{groupId} [DELETE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Unique identifier for the group to delete.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes an existing group
        // DELETE /group/v1/admin/namespaces/{namespace}/groups/{groupId}
        public async Task DeleteAsync(
            AdminGroupsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/group/v1/admin/namespaces/{namespace}/groups/{groupId}")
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

        /// <summary>Retrieves groups by IDs</summary>
        /// <remarks>
        /// <para>Retrieves a list of groups by their IDs.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:GROUP [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkGet — Retrieves groups by IDs
        // POST /group/v2/admin/namespaces/{namespace}/groups/bulk
        public async Task<GroupModels.ModelsGetGroupsResponse> BulkGetAsync(
            AdminGroupsBulkGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/group/v2/admin/namespaces/{namespace}/groups/bulk")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GroupModels.ModelsGetGroupsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}