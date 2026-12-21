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





    // AdminMatchFunctionsListRequest — Lists match functions in the namespace
    // GET /match2/v1/namespaces/{namespace}/match-functions
    public class AdminMatchFunctionsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminMatchFunctionsListRequest()
        {
        }
    }

    // AdminMatchFunctionsCreateRequest — Creates a match function
    // POST /match2/v1/namespaces/{namespace}/match-functions
    public class AdminMatchFunctionsCreateRequest
    {
        // Required
        public MatchmakingModels.ApiMatchFunctionRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminMatchFunctionsCreateRequest(MatchmakingModels.ApiMatchFunctionRequest body)
        {
            Body = body;
        }
    }

    // AdminMatchFunctionsGetRequest — Retrieves a match function by name
    // GET /match2/v1/namespaces/{namespace}/match-functions/{name}
    public class AdminMatchFunctionsGetRequest
    {
        // Required
        public string Name { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminMatchFunctionsGetRequest(string name)
        {
            Name = name;
        }
    }

    // AdminMatchFunctionsUpdateRequest — Updates a match function
    // PUT /match2/v1/namespaces/{namespace}/match-functions/{name}
    public class AdminMatchFunctionsUpdateRequest
    {
        // Required
        public string Name { get; }
        public MatchmakingModels.ApiMatchFunctionRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminMatchFunctionsUpdateRequest(string name, MatchmakingModels.ApiMatchFunctionRequest body)
        {
            Name = name;
            Body = body;
        }
    }

    // AdminMatchFunctionsDeleteRequest — Deletes a match function
    // DELETE /match2/v1/namespaces/{namespace}/match-functions/{name}
    public class AdminMatchFunctionsDeleteRequest
    {
        // Required
        public string Name { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminMatchFunctionsDeleteRequest(string name)
        {
            Name = name;
        }
    }


    // AdminMatchFunctionsResource — admin-scoped match-functions operations.
    public class AdminMatchFunctionsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminMatchFunctionsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists match functions in the namespace</summary>
        /// <remarks>
        /// <para>Lists match functions registered in the namespace. Pagination is offset-based using the limit and offset query parameters.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:MATCHMAKING:FUNCTIONS [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // List — Lists match functions in the namespace
        // GET /match2/v1/namespaces/{namespace}/match-functions
        public async Task<MatchmakingModels.ApiListMatchFunctionsResponse> ListAsync(
            AdminMatchFunctionsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/match2/v1/namespaces/{namespace}/match-functions")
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

            return JsonConvert.DeserializeObject<MatchmakingModels.ApiListMatchFunctionsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a match function</summary>
        /// <remarks>
        /// <para>Creates a new matchmaking function.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:MATCHMAKING:FUNCTIONS [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a match function
        // POST /match2/v1/namespaces/{namespace}/match-functions
        public async Task CreateAsync(
            AdminMatchFunctionsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/match2/v1/namespaces/{namespace}/match-functions")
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

        /// <summary>Retrieves a match function by name</summary>
        /// <remarks>
        /// <para>Returns a custom match function by its name.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:MATCHMAKING:FUNCTIONS [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>name: Name of the custom match function</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a match function by name
        // GET /match2/v1/namespaces/{namespace}/match-functions/{name}
        public async Task<MatchmakingModels.ApiMatchFunctionConfig> GetAsync(
            AdminMatchFunctionsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/match2/v1/namespaces/{namespace}/match-functions/{name}")
                .WithPathParam("name", req.Name)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<MatchmakingModels.ApiMatchFunctionConfig>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a match function</summary>
        /// <remarks>
        /// <para>Updates an existing matchmaking function.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:MATCHMAKING:FUNCTIONS [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>name: Name of the match function</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a match function
        // PUT /match2/v1/namespaces/{namespace}/match-functions/{name}
        public async Task<MatchmakingModels.ApiMatchFunctionConfig> UpdateAsync(
            AdminMatchFunctionsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/match2/v1/namespaces/{namespace}/match-functions/{name}")
                .WithPathParam("name", req.Name)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<MatchmakingModels.ApiMatchFunctionConfig>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a match function</summary>
        /// <remarks>
        /// <para>Deletes an existing match function.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:MATCHMAKING:FUNCTIONS [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>name: Name of the match function</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a match function
        // DELETE /match2/v1/namespaces/{namespace}/match-functions/{name}
        public async Task DeleteAsync(
            AdminMatchFunctionsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/match2/v1/namespaces/{namespace}/match-functions/{name}")
                .WithPathParam("name", req.Name)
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
}