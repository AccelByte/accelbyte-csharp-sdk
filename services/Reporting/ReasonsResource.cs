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
using ReportingModels = AccelByte.SDK.Services.Reporting.Models;

namespace AccelByte.SDK.Services.Reporting
{




    // ReasonsListGroupsRequest — Lists reason groups for a namespace
    // GET /reporting/v1/public/namespaces/{namespace}/reasonGroups
    public class ReasonsListGroupsRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public ReasonsListGroupsRequest()
        {
        }
    }

    // ReasonsListRequest — Lists reasons for a namespace
    // GET /reporting/v1/public/namespaces/{namespace}/reasons
    public class ReasonsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string Group { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string Title { get; set; }

        public ReasonsListRequest()
        {
        }
    }


    // ReasonsResource — public-scoped reasons operations.
    public class ReasonsResource
    {
        private readonly IAccelByteInstance _sdk;

        public ReasonsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists reason groups for a namespace</summary>
        /// <remarks>
        /// <para>Lists reason groups by ID and title for the specified namespace. Supports offset/limit pagination.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListGroups — Lists reason groups for a namespace
        // GET /reporting/v1/public/namespaces/{namespace}/reasonGroups
        public async Task<ReportingModels.RestapiReasonGroupListResponse> ListGroupsAsync(
            ReasonsListGroupsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/reporting/v1/public/namespaces/{namespace}/reasonGroups")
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

            return JsonConvert.DeserializeObject<ReportingModels.RestapiReasonGroupListResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists reasons for a namespace</summary>
        /// <remarks>
        /// <para>Lists reasons for the specified namespace, optionally filtered by reason group or title. Supports offset/limit pagination.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>group: Query reasons under specified reason group</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>title: Query reason(s) by title</description></item>
        /// </list>
        /// </remarks>
        // List — Lists reasons for a namespace
        // GET /reporting/v1/public/namespaces/{namespace}/reasons
        public async Task<ReportingModels.RestapiPublicReasonListResponse> ListAsync(
            ReasonsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/reporting/v1/public/namespaces/{namespace}/reasons")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("group", req.Group)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("title", req.Title)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ReportingModels.RestapiPublicReasonListResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminReasonsListGroupsRequest — Lists reason groups in a namespace
    // GET /reporting/v1/admin/namespaces/{namespace}/reasonGroups
    public class AdminReasonsListGroupsRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminReasonsListGroupsRequest()
        {
        }
    }

    // AdminReasonsCreateGroupRequest — Creates a reason group
    // POST /reporting/v1/admin/namespaces/{namespace}/reasonGroups
    public class AdminReasonsCreateGroupRequest
    {
        // Required
        public ReportingModels.RestapiCreateReasonGroupRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminReasonsCreateGroupRequest(ReportingModels.RestapiCreateReasonGroupRequest body)
        {
            Body = body;
        }
    }

    // AdminReasonsGetGroupRequest — Retrieves a reason group by ID
    // GET /reporting/v1/admin/namespaces/{namespace}/reasonGroups/{groupId}
    public class AdminReasonsGetGroupRequest
    {
        // Required
        public string GroupId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminReasonsGetGroupRequest(string groupId)
        {
            GroupId = groupId;
        }
    }

    // AdminReasonsDeleteGroupRequest — Deletes a reason group
    // DELETE /reporting/v1/admin/namespaces/{namespace}/reasonGroups/{groupId}
    public class AdminReasonsDeleteGroupRequest
    {
        // Required
        public string GroupId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminReasonsDeleteGroupRequest(string groupId)
        {
            GroupId = groupId;
        }
    }

    // AdminReasonsUpdateGroupRequest — Updates a reason group
    // PATCH /reporting/v1/admin/namespaces/{namespace}/reasonGroups/{groupId}
    public class AdminReasonsUpdateGroupRequest
    {
        // Required
        public string GroupId { get; }
        public ReportingModels.RestapiUpdateReasonGroupRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminReasonsUpdateGroupRequest(string groupId, ReportingModels.RestapiUpdateReasonGroupRequest body)
        {
            GroupId = groupId;
            Body = body;
        }
    }

    // AdminReasonsListRequest — Lists reasons in a namespace
    // GET /reporting/v1/admin/namespaces/{namespace}/reasons
    public class AdminReasonsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string Group { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string Title { get; set; }

        public AdminReasonsListRequest()
        {
        }
    }

    // AdminReasonsCreateRequest — Creates a report reason
    // POST /reporting/v1/admin/namespaces/{namespace}/reasons
    public class AdminReasonsCreateRequest
    {
        // Required
        public ReportingModels.RestapiCreateReasonRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminReasonsCreateRequest(ReportingModels.RestapiCreateReasonRequest body)
        {
            Body = body;
        }
    }

    // AdminReasonsListAllRequest — Retrieves all reasons without pagination
    // GET /reporting/v1/admin/namespaces/{namespace}/reasons/all
    public class AdminReasonsListAllRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminReasonsListAllRequest()
        {
        }
    }

    // AdminReasonsListUnusedRequest — Lists reasons not used by any moderation rule
    // GET /reporting/v1/admin/namespaces/{namespace}/reasons/unused
    public class AdminReasonsListUnusedRequest
    {
        // Required
        public string Category { get; }

        // Optional
        public string Namespace { get; set; }
        public string ExtensionCategory { get; set; }

        public AdminReasonsListUnusedRequest(string category)
        {
            Category = category;
        }
    }

    // AdminReasonsGetRequest — Retrieves a single report reason
    // GET /reporting/v1/admin/namespaces/{namespace}/reasons/{reasonId}
    public class AdminReasonsGetRequest
    {
        // Required
        public string ReasonId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminReasonsGetRequest(string reasonId)
        {
            ReasonId = reasonId;
        }
    }

    // AdminReasonsDeleteRequest — Deletes a report reason
    // DELETE /reporting/v1/admin/namespaces/{namespace}/reasons/{reasonId}
    public class AdminReasonsDeleteRequest
    {
        // Required
        public string ReasonId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminReasonsDeleteRequest(string reasonId)
        {
            ReasonId = reasonId;
        }
    }

    // AdminReasonsUpdateRequest — Updates a report reason
    // PATCH /reporting/v1/admin/namespaces/{namespace}/reasons/{reasonId}
    public class AdminReasonsUpdateRequest
    {
        // Required
        public string ReasonId { get; }
        public ReportingModels.RestapiCreateReasonRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminReasonsUpdateRequest(string reasonId, ReportingModels.RestapiCreateReasonRequest body)
        {
            ReasonId = reasonId;
            Body = body;
        }
    }


    // AdminReasonsResource — admin-scoped reasons operations.
    public class AdminReasonsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminReasonsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists reason groups in a namespace</summary>
        /// <remarks>
        /// <para>Lists reason groups for a namespace, returning each group's ID and title. Supports offset/limit pagination. To retrieve the reasons within a group, call the get reason group operation.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:REASON [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListGroups — Lists reason groups in a namespace
        // GET /reporting/v1/admin/namespaces/{namespace}/reasonGroups
        public async Task<ReportingModels.RestapiReasonGroupListResponse> ListGroupsAsync(
            AdminReasonsListGroupsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/reporting/v1/admin/namespaces/{namespace}/reasonGroups")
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

            return JsonConvert.DeserializeObject<ReportingModels.RestapiReasonGroupListResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a reason group</summary>
        /// <remarks>
        /// <para>Creates a reason group to make querying reasons easier. Reasons can then be queried by specifying the group title. Group titles are case-insensitive — you cannot create a group titled **reason** if one already exists titled **Reason**.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:REASON [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // CreateGroup — Creates a reason group
        // POST /reporting/v1/admin/namespaces/{namespace}/reasonGroups
        public async Task<ReportingModels.RestapiReasonGroupResponse> CreateGroupAsync(
            AdminReasonsCreateGroupRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/reporting/v1/admin/namespaces/{namespace}/reasonGroups")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ReportingModels.RestapiReasonGroupResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a reason group by ID</summary>
        /// <remarks>
        /// <para>Retrieves a reason group and its associated reasons by ID.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:REASON [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Reason group ID</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetGroup — Retrieves a reason group by ID
        // GET /reporting/v1/admin/namespaces/{namespace}/reasonGroups/{groupId}
        public async Task<ReportingModels.RestapiReasonGroupResponse> GetGroupAsync(
            AdminReasonsGetGroupRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/reporting/v1/admin/namespaces/{namespace}/reasonGroups/{groupId}")
                .WithPathParam("groupId", req.GroupId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ReportingModels.RestapiReasonGroupResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a reason group</summary>
        /// <remarks>
        /// <para>Deletes the reason group with the specified ID from the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:REASON [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Reason group ID</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // DeleteGroup — Deletes a reason group
        // DELETE /reporting/v1/admin/namespaces/{namespace}/reasonGroups/{groupId}
        public async Task DeleteGroupAsync(
            AdminReasonsDeleteGroupRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/reporting/v1/admin/namespaces/{namespace}/reasonGroups/{groupId}")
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

        /// <summary>Updates a reason group</summary>
        /// <remarks>
        /// <para>Reason group titles are case-insensitive: you cannot create a group titled 'reason' if one titled 'Reason' already exists. When updating without reason IDs, the group retains its current reasons.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:REASON [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>groupId: Reason group ID</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateGroup — Updates a reason group
        // PATCH /reporting/v1/admin/namespaces/{namespace}/reasonGroups/{groupId}
        public async Task<ReportingModels.RestapiReasonGroupResponse> UpdateGroupAsync(
            AdminReasonsUpdateGroupRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/reporting/v1/admin/namespaces/{namespace}/reasonGroups/{groupId}")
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

            return JsonConvert.DeserializeObject<ReportingModels.RestapiReasonGroupResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists reasons in a namespace</summary>
        /// <remarks>
        /// <para>Lists reasons for a namespace with offset/limit pagination. Filter results by reason group title or reason title.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:REASON [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>group: Query reasons under specified reason group</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>title: Query reason(s) by title</description></item>
        /// </list>
        /// </remarks>
        // List — Lists reasons in a namespace
        // GET /reporting/v1/admin/namespaces/{namespace}/reasons
        public async Task<ReportingModels.RestapiAdminReasonListResponse> ListAsync(
            AdminReasonsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/reporting/v1/admin/namespaces/{namespace}/reasons")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("group", req.Group)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("title", req.Title)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ReportingModels.RestapiAdminReasonListResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a report reason</summary>
        /// <remarks>
        /// <para>Creates a report reason that users can select when submitting a report.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:REASON [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a report reason
        // POST /reporting/v1/admin/namespaces/{namespace}/reasons
        public async Task<ReportingModels.RestapiAdminReasonResponse> CreateAsync(
            AdminReasonsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/reporting/v1/admin/namespaces/{namespace}/reasons")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ReportingModels.RestapiAdminReasonResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves all reasons without pagination</summary>
        /// <remarks>
        /// <para>Returns all reasons in the namespace in a single response, without pagination.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:REASON [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ListAll — Retrieves all reasons without pagination
        // GET /reporting/v1/admin/namespaces/{namespace}/reasons/all
        public async Task<ReportingModels.RestapiAdminAllReasonsResponse> ListAllAsync(
            AdminReasonsListAllRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/reporting/v1/admin/namespaces/{namespace}/reasons/all")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ReportingModels.RestapiAdminAllReasonsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists reasons not used by any moderation rule</summary>
        /// <remarks>
        /// <para>Lists reasons in the namespace that are not assigned to any moderation rule.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:REASON [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>extensionCategory: Extension category to further filter unused reasons.</description></item>
        /// <item><description>category: Report category to filter unused reasons for.</description></item>
        /// </list>
        /// </remarks>
        // ListUnused — Lists reasons not used by any moderation rule
        // GET /reporting/v1/admin/namespaces/{namespace}/reasons/unused
        public async Task<ReportingModels.RestapiUnusedReasonListResponse> ListUnusedAsync(
            AdminReasonsListUnusedRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/reporting/v1/admin/namespaces/{namespace}/reasons/unused")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("category", req.Category)
                .WithQueryParamOptional("extensionCategory", req.ExtensionCategory)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ReportingModels.RestapiUnusedReasonListResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a single report reason</summary>
        /// <remarks>
        /// <para>Retrieves the report reason with the specified ID.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:REASON [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>reasonId: Report reason ID.</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a single report reason
        // GET /reporting/v1/admin/namespaces/{namespace}/reasons/{reasonId}
        public async Task<ReportingModels.RestapiAdminReasonResponse> GetAsync(
            AdminReasonsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/reporting/v1/admin/namespaces/{namespace}/reasons/{reasonId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("reasonId", req.ReasonId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ReportingModels.RestapiAdminReasonResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a report reason</summary>
        /// <remarks>
        /// <para>Deletes the report reason with the specified ID from the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:REASON [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>reasonId: Report reason ID.</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a report reason
        // DELETE /reporting/v1/admin/namespaces/{namespace}/reasons/{reasonId}
        public async Task DeleteAsync(
            AdminReasonsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/reporting/v1/admin/namespaces/{namespace}/reasons/{reasonId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("reasonId", req.ReasonId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Updates a report reason</summary>
        /// <remarks>
        /// <para>Updates the report reason with the specified ID.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:REASON [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>reasonId: Report reason ID.</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a report reason
        // PATCH /reporting/v1/admin/namespaces/{namespace}/reasons/{reasonId}
        public async Task<ReportingModels.RestapiAdminReasonResponse> UpdateAsync(
            AdminReasonsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/reporting/v1/admin/namespaces/{namespace}/reasons/{reasonId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("reasonId", req.ReasonId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ReportingModels.RestapiAdminReasonResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}