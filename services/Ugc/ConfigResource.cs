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





    // AdminConfigListRequest — Retrieves configuration settings paginated
    // GET /ugc/v2/admin/namespaces/{namespace}/configs
    public class AdminConfigListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminConfigListRequest()
        {
        }
    }

    // AdminConfigUpdateRequest — Updates a configuration value
    // PATCH /ugc/v2/admin/namespaces/{namespace}/configs/{key}
    public class AdminConfigUpdateRequest
    {
        // Required
        public string Key { get; }
        public UgcModels.ModelsUpdateConfigRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminConfigUpdateRequest(string key, UgcModels.ModelsUpdateConfigRequest body)
        {
            Key = key;
            Body = body;
        }
    }


    // AdminConfigResource — admin-scoped config operations.
    public class AdminConfigResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminConfigResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves configuration settings paginated</summary>
        /// <remarks>
        /// <para>Get config paginated</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:UGCCONFIG [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // List — Retrieves configuration settings paginated
        // GET /ugc/v2/admin/namespaces/{namespace}/configs
        public async Task<UgcModels.ModelsPaginatedGetConfigsResponse> ListAsync(
            AdminConfigListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v2/admin/namespaces/{namespace}/configs")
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

            return JsonConvert.DeserializeObject<UgcModels.ModelsPaginatedGetConfigsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a configuration value</summary>
        /// <remarks>
        /// <para>Updates a configuration value, creating the key if it does not exist. Allowed keys: contentReview (values: enabled, disabled).</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:UGCCONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Configuration key to update.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a configuration value
        // PATCH /ugc/v2/admin/namespaces/{namespace}/configs/{key}
        public async Task UpdateAsync(
            AdminConfigUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/ugc/v2/admin/namespaces/{namespace}/configs/{key}")
                .WithPathParam("key", req.Key)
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
}