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




    // TypesListRequest — Lists available content types in a namespace
    // GET /ugc/v1/public/namespaces/{namespace}/types
    public class TypesListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public TypesListRequest()
        {
        }
    }


    // TypesResource — public-scoped types operations.
    public class TypesResource
    {
        private readonly IAccelByteInstance _sdk;

        public TypesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists available content types in a namespace</summary>
        /// <remarks>
        /// <para>Get available types paginated</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // List — Lists available content types in a namespace
        // GET /ugc/v1/public/namespaces/{namespace}/types
        public async Task<UgcModels.ModelsPaginatedGetTypeResponse> ListAsync(
            TypesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v1/public/namespaces/{namespace}/types")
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

            return JsonConvert.DeserializeObject<UgcModels.ModelsPaginatedGetTypeResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminTypesListRequest — Lists available content types in a namespace
    // GET /ugc/v1/admin/namespaces/{namespace}/types
    public class AdminTypesListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminTypesListRequest()
        {
        }
    }

    // AdminTypesCreateRequest — Creates a type and subtype in the namespace
    // POST /ugc/v1/admin/namespaces/{namespace}/types
    public class AdminTypesCreateRequest
    {
        // Required
        public UgcModels.ModelsCreateTypeRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTypesCreateRequest(UgcModels.ModelsCreateTypeRequest body)
        {
            Body = body;
        }
    }

    // AdminTypesUpdateRequest — Updates a type and its subtypes
    // PUT /ugc/v1/admin/namespaces/{namespace}/types/{typeId}
    public class AdminTypesUpdateRequest
    {
        // Required
        public string TypeId { get; }
        public UgcModels.ModelsCreateTypeRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTypesUpdateRequest(string typeId, UgcModels.ModelsCreateTypeRequest body)
        {
            TypeId = typeId;
            Body = body;
        }
    }

    // AdminTypesDeleteRequest — Deletes a type by ID
    // DELETE /ugc/v1/admin/namespaces/{namespace}/types/{typeId}
    public class AdminTypesDeleteRequest
    {
        // Required
        public string TypeId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTypesDeleteRequest(string typeId)
        {
            TypeId = typeId;
        }
    }


    // AdminTypesResource — admin-scoped types operations.
    public class AdminTypesResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminTypesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists available content types in a namespace</summary>
        /// <remarks>
        /// <para>Get available types paginated</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:UGCCONFIG [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // List — Lists available content types in a namespace
        // GET /ugc/v1/admin/namespaces/{namespace}/types
        public async Task<UgcModels.ModelsPaginatedGetTypeResponse> ListAsync(
            AdminTypesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/types")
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

            return JsonConvert.DeserializeObject<UgcModels.ModelsPaginatedGetTypeResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a type and subtype in the namespace</summary>
        /// <remarks>
        /// <para>Creates a new type and subtype</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:UGCCONFIG [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a type and subtype in the namespace
        // POST /ugc/v1/admin/namespaces/{namespace}/types
        public async Task<UgcModels.ModelsCreateTypeResponse> CreateAsync(
            AdminTypesCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/types")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsCreateTypeResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a type and its subtypes</summary>
        /// <remarks>
        /// <para>Updates a type and subtype</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:UGCCONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>typeId: Unique identifier of the type to update.</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a type and its subtypes
        // PUT /ugc/v1/admin/namespaces/{namespace}/types/{typeId}
        public async Task<UgcModels.ModelsCreateTypeResponse> UpdateAsync(
            AdminTypesUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/types/{typeId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("typeId", req.TypeId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsCreateTypeResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a type by ID</summary>
        /// <remarks>
        /// <para>Delete existing type</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:UGCCONFIG [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>typeId: Unique identifier of the type to delete.</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a type by ID
        // DELETE /ugc/v1/admin/namespaces/{namespace}/types/{typeId}
        public async Task DeleteAsync(
            AdminTypesDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/types/{typeId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("typeId", req.TypeId)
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