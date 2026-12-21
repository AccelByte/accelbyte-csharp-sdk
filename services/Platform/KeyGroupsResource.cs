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
using PlatformModels = AccelByte.SDK.Services.Platform.Models;

namespace AccelByte.SDK.Services.Platform
{





    // AdminKeyGroupsListRequest — Queries key groups by name or tag
    // GET /platform/admin/namespaces/{namespace}/keygroups
    public class AdminKeyGroupsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public int? Limit { get; set; }
        public string Name { get; set; }
        public int? Offset { get; set; }
        public string Tag { get; set; }

        public AdminKeyGroupsListRequest()
        {
        }
    }

    // AdminKeyGroupsCreateRequest — Creates a key group
    // POST /platform/admin/namespaces/{namespace}/keygroups
    public class AdminKeyGroupsCreateRequest
    {
        // Required
        public PlatformModels.KeyGroupCreate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminKeyGroupsCreateRequest(PlatformModels.KeyGroupCreate body)
        {
            Body = body;
        }
    }

    // AdminKeyGroupsGetRequest — Retrieves a key group by identifier
    // GET /platform/admin/namespaces/{namespace}/keygroups/{keyGroupId}
    public class AdminKeyGroupsGetRequest
    {
        // Required
        public string KeyGroupId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminKeyGroupsGetRequest(string keyGroupId)
        {
            KeyGroupId = keyGroupId;
        }
    }

    // AdminKeyGroupsUpdateRequest — Updates a key group
    // PUT /platform/admin/namespaces/{namespace}/keygroups/{keyGroupId}
    public class AdminKeyGroupsUpdateRequest
    {
        // Required
        public string KeyGroupId { get; }
        public PlatformModels.KeyGroupUpdate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminKeyGroupsUpdateRequest(string keyGroupId, PlatformModels.KeyGroupUpdate body)
        {
            KeyGroupId = keyGroupId;
            Body = body;
        }
    }

    // AdminKeyGroupsGetDynamicRequest — Retrieves dynamic data for a key group
    // GET /platform/admin/namespaces/{namespace}/keygroups/{keyGroupId}/dynamic
    public class AdminKeyGroupsGetDynamicRequest
    {
        // Required
        public string KeyGroupId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminKeyGroupsGetDynamicRequest(string keyGroupId)
        {
            KeyGroupId = keyGroupId;
        }
    }

    // AdminKeyGroupsListKeysRequest — Lists keys in a key group
    // GET /platform/admin/namespaces/{namespace}/keygroups/{keyGroupId}/keys
    public class AdminKeyGroupsListKeysRequest
    {
        // Required
        public string KeyGroupId { get; }

        // Optional
        public string Namespace { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public string Status { get; set; }

        public AdminKeyGroupsListKeysRequest(string keyGroupId)
        {
            KeyGroupId = keyGroupId;
        }
    }

    // AdminKeyGroupsUploadKeysRequest — Uploads keys from a CSV file to a key group
    // POST /platform/admin/namespaces/{namespace}/keygroups/{keyGroupId}/keys
    public class AdminKeyGroupsUploadKeysRequest
    {
        // Required
        public string KeyGroupId { get; }

        // Optional
        public string Namespace { get; set; }
        public System.IO.Stream File { get; set; }

        public AdminKeyGroupsUploadKeysRequest(string keyGroupId)
        {
            KeyGroupId = keyGroupId;
        }
    }


    // AdminKeyGroupsResource — admin-scoped key-groups operations.
    public class AdminKeyGroupsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminKeyGroupsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Queries key groups by name or tag</summary>
        /// <remarks>
        /// <para>Queries key groups in the namespace. Filters by name (fuzzy match) or tag. Returns paginated results using offset and limit.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:KEYGROUP [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>name: Name filter for fuzzy match search.</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>tag: Tag filter for key group search.</description></item>
        /// </list>
        /// </remarks>
        // List — Queries key groups by name or tag
        // GET /platform/admin/namespaces/{namespace}/keygroups
        public async Task<PlatformModels.KeyGroupPagingSlicedResult> ListAsync(
            AdminKeyGroupsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/keygroups")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("name", req.Name)
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("tag", req.Tag)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.KeyGroupPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a key group</summary>
        /// <remarks>
        /// <para>Create key group. Other detail info: Returns: created key group</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:KEYGROUP [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a key group
        // POST /platform/admin/namespaces/{namespace}/keygroups
        public async Task<PlatformModels.KeyGroupInfo> CreateAsync(
            AdminKeyGroupsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/keygroups")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.KeyGroupInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a key group by identifier</summary>
        /// <remarks>
        /// <para>Get key group. Other detail info: Returns: key group info</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:KEYGROUP [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>keyGroupId: Key group identifier to retrieve.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a key group by identifier
        // GET /platform/admin/namespaces/{namespace}/keygroups/{keyGroupId}
        public async Task<PlatformModels.KeyGroupInfo> GetAsync(
            AdminKeyGroupsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/keygroups/{keyGroupId}")
                .WithPathParam("keyGroupId", req.KeyGroupId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.KeyGroupInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a key group</summary>
        /// <remarks>
        /// <para>Update key group. Other detail info: Returns: updated key group</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:KEYGROUP [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>keyGroupId: Key group identifier to update.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a key group
        // PUT /platform/admin/namespaces/{namespace}/keygroups/{keyGroupId}
        public async Task<PlatformModels.KeyGroupInfo> UpdateAsync(
            AdminKeyGroupsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/keygroups/{keyGroupId}")
                .WithPathParam("keyGroupId", req.KeyGroupId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.KeyGroupInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves dynamic data for a key group</summary>
        /// <remarks>
        /// <para>Get key group dynamic. Other detail info: Returns: key group info</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:KEYGROUP [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>keyGroupId: Key group identifier to retrieve dynamic data for.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetDynamic — Retrieves dynamic data for a key group
        // GET /platform/admin/namespaces/{namespace}/keygroups/{keyGroupId}/dynamic
        public async Task<PlatformModels.KeyGroupDynamicInfo> GetDynamicAsync(
            AdminKeyGroupsGetDynamicRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/keygroups/{keyGroupId}/dynamic")
                .WithPathParam("keyGroupId", req.KeyGroupId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.KeyGroupDynamicInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists keys in a key group</summary>
        /// <remarks>
        /// <para>Lists keys in the key group. Returns paginated results using offset and limit.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:KEYGROUP [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>keyGroupId: Key group identifier to list keys for.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>status: Key status filter (e.g., ACTIVE, ACQUIRED).</description></item>
        /// </list>
        /// </remarks>
        // ListKeys — Lists keys in a key group
        // GET /platform/admin/namespaces/{namespace}/keygroups/{keyGroupId}/keys
        public async Task<PlatformModels.KeyPagingSliceResult> ListKeysAsync(
            AdminKeyGroupsListKeysRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/keygroups/{keyGroupId}/keys")
                .WithPathParam("keyGroupId", req.KeyGroupId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("status", req.Status)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.KeyPagingSliceResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Uploads keys from a CSV file to a key group</summary>
        /// <remarks>
        /// <para>Uploads keys in CSV format to the specified key group.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:KEYGROUP [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>keyGroupId: Key group identifier to upload keys to.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>file: CSV file containing keys to upload.</description></item>
        /// </list>
        /// </remarks>
        // UploadKeys — Uploads keys from a CSV file to a key group
        // POST /platform/admin/namespaces/{namespace}/keygroups/{keyGroupId}/keys
        public async Task<PlatformModels.BulkOperationResult> UploadKeysAsync(
            AdminKeyGroupsUploadKeysRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/keygroups/{keyGroupId}/keys")
                .WithPathParam("keyGroupId", req.KeyGroupId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithMultipartFile("file", req.File, "file")
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.BulkOperationResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}