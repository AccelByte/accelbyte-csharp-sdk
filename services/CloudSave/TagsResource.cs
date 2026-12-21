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
using CloudSaveModels = AccelByte.SDK.Services.CloudSave.Models;

namespace AccelByte.SDK.Services.CloudSave
{




    // TagsListRequest — Lists available tags
    // GET /cloudsave/v1/namespaces/{namespace}/tags
    public class TagsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public TagsListRequest()
        {
        }
    }


    // TagsResource — public-scoped tags operations.
    public class TagsResource
    {
        private readonly IAccelByteInstance _sdk;

        public TagsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists available tags</summary>
        /// <remarks>
        /// <para>Lists available record tags in the namespace. Supports pagination using `offset` and `limit`.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:CLOUDSAVE:RECORD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // List — Lists available tags
        // GET /cloudsave/v1/namespaces/{namespace}/tags
        public async Task<CloudSaveModels.ModelsListTagsResponse> ListAsync(
            TagsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/cloudsave/v1/namespaces/{namespace}/tags")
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsListTagsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminTagsListRequest — Lists available tags
    // GET /cloudsave/v1/admin/namespaces/{namespace}/tags
    public class AdminTagsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminTagsListRequest()
        {
        }
    }

    // AdminTagsCreateRequest — Creates a tag
    // POST /cloudsave/v1/admin/namespaces/{namespace}/tags
    public class AdminTagsCreateRequest
    {
        // Required
        public CloudSaveModels.ModelsTagRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTagsCreateRequest(CloudSaveModels.ModelsTagRequest body)
        {
            Body = body;
        }
    }

    // AdminTagsDeleteRequest — Deletes a tag
    // DELETE /cloudsave/v1/admin/namespaces/{namespace}/tags/{tag}
    public class AdminTagsDeleteRequest
    {
        // Required
        public string Tag { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTagsDeleteRequest(string tag)
        {
            Tag = tag;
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

        /// <summary>Lists available tags</summary>
        /// <remarks>
        /// <para>Lists available tags for the specified namespace. Supports pagination using the `limit` and `offset` query parameters.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLOUDSAVE:RECORD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // List — Lists available tags
        // GET /cloudsave/v1/admin/namespaces/{namespace}/tags
        public async Task<CloudSaveModels.ModelsListTagsResponse> ListAsync(
            AdminTagsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/tags")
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsListTagsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a tag</summary>
        /// <remarks>
        /// <para>Creates a new tag for the specified namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLOUDSAVE:RECORD [CREATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a tag
        // POST /cloudsave/v1/admin/namespaces/{namespace}/tags
        public async Task CreateAsync(
            AdminTagsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/tags")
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

        /// <summary>Deletes a tag</summary>
        /// <remarks>
        /// <para>Deletes a tag by name from the specified namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLOUDSAVE:RECORD [DELETE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>tag: Tag name</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a tag
        // DELETE /cloudsave/v1/admin/namespaces/{namespace}/tags/{tag}
        public async Task DeleteAsync(
            AdminTagsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/tags/{tag}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("tag", req.Tag)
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