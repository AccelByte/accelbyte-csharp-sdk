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
using MatchmakingModels = AccelByte.SDK.Services.Matchmaking.Models;

namespace AccelByte.SDK.Services.Matchmaking
{





    // AdminXrayConfigGetRequest — Retrieves the X-Ray configuration for the namespace
    // GET /match2/v1/admin/namespaces/{namespace}/xray/config
    public class AdminXrayConfigGetRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminXrayConfigGetRequest()
        {
        }
    }

    // AdminXrayConfigUpdateRequest — Updates the X-Ray configuration for the namespace
    // POST /match2/v1/admin/namespaces/{namespace}/xray/config
    public class AdminXrayConfigUpdateRequest
    {
        // Required
        public MatchmakingModels.ModelsXRayConfigHttpUpdateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminXrayConfigUpdateRequest(MatchmakingModels.ModelsXRayConfigHttpUpdateRequest body)
        {
            Body = body;
        }
    }


    // AdminXrayConfigResource — admin-scoped xray-config operations.
    public class AdminXrayConfigResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminXrayConfigResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves the X-Ray configuration for the namespace</summary>
        /// <remarks>
        /// <para>Retrieves the X-Ray analytics configuration for the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:MATCHMAKING:XRAY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves the X-Ray configuration for the namespace
        // GET /match2/v1/admin/namespaces/{namespace}/xray/config
        public async Task<MatchmakingModels.ModelsXRayConfigHttpResponse> GetAsync(
            AdminXrayConfigGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/match2/v1/admin/namespaces/{namespace}/xray/config")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<MatchmakingModels.ModelsXRayConfigHttpResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the X-Ray configuration for the namespace</summary>
        /// <remarks>
        /// <para>Updates the X-Ray analytics configuration for the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:MATCHMAKING:XRAY [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates the X-Ray configuration for the namespace
        // POST /match2/v1/admin/namespaces/{namespace}/xray/config
        public async Task UpdateAsync(
            AdminXrayConfigUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/match2/v1/admin/namespaces/{namespace}/xray/config")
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