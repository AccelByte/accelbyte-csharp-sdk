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





    // AdminTagsListRequest — Queries account identifier tags
    // GET /iam/v3/admin/namespaces/{namespace}/tags
    public class AdminTagsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string TagName { get; set; }

        public AdminTagsListRequest()
        {
        }
    }

    // AdminTagsCreateRequest — Creates an account identifier tag
    // POST /iam/v3/admin/namespaces/{namespace}/tags
    public class AdminTagsCreateRequest
    {
        // Required
        public IamModels.ModelTagCreateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTagsCreateRequest(IamModels.ModelTagCreateRequest body)
        {
            Body = body;
        }
    }

    // AdminTagsUpdateRequest — Updates an account identifier tag
    // PUT /iam/v3/admin/namespaces/{namespace}/tags/{tagId}
    public class AdminTagsUpdateRequest
    {
        // Required
        public string TagId { get; }
        public IamModels.ModelTagUpdateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTagsUpdateRequest(string tagId, IamModels.ModelTagUpdateRequest body)
        {
            TagId = tagId;
            Body = body;
        }
    }

    // AdminTagsDeleteRequest — Deletes an account identifier tag
    // DELETE /iam/v3/admin/namespaces/{namespace}/tags/{tagId}
    public class AdminTagsDeleteRequest
    {
        // Required
        public string TagId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTagsDeleteRequest(string tagId)
        {
            TagId = tagId;
        }
    }


    // AdminTagsResource — admin-scoped tags operations.
    public class AdminTagsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminTagsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Queries account identifier tags</summary>
        /// <remarks>
        /// <para>Retrieves account identifier tags for the namespace. Filter results by tag name using partial matching. Supports offset-based pagination using the limit and offset parameters.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ACCOUNT:TAGS [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>tagName: Tag name to filter by. Supports partial matching.</description></item>
        /// </list>
        /// </remarks>
        // List — Queries account identifier tags
        // GET /iam/v3/admin/namespaces/{namespace}/tags
        public async Task<IamModels.AccountcommonTagsGetResponse> ListAsync(
            AdminTagsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/tags")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("tagName", req.TagName)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.AccountcommonTagsGetResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates an account identifier tag</summary>
        /// <remarks>
        /// <para>Creates a new account identifier tag for identifying and categorizing user accounts.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ACCOUNT:TAGS [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates an account identifier tag
        // POST /iam/v3/admin/namespaces/{namespace}/tags
        public async Task<IamModels.AccountcommonTagResponse> CreateAsync(
            AdminTagsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/tags")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.AccountcommonTagResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates an account identifier tag</summary>
        /// <remarks>
        /// <para>Updates the details of the specified account identifier tag.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ACCOUNT:TAGS [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>tagId: Tag ID, should follow UUID version 4 without hyphen</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates an account identifier tag
        // PUT /iam/v3/admin/namespaces/{namespace}/tags/{tagId}
        public async Task<IamModels.AccountcommonTagResponse> UpdateAsync(
            AdminTagsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/tags/{tagId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("tagId", req.TagId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.AccountcommonTagResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes an account identifier tag</summary>
        /// <remarks>
        /// <para>Deletes the specified account identifier tag.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ACCOUNT:TAGS [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>tagId: Tag ID, should follow UUID version 4 without hyphen</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes an account identifier tag
        // DELETE /iam/v3/admin/namespaces/{namespace}/tags/{tagId}
        public async Task DeleteAsync(
            AdminTagsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/tags/{tagId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("tagId", req.TagId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

    }
}