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




    // CreatorsSearchRequest — Searches for creators in a namespace
    // GET /ugc/v1/public/namespaces/{namespace}/users
    public class CreatorsSearchRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string Orderby { get; set; }
        public string Sortby { get; set; }

        public CreatorsSearchRequest()
        {
        }
    }

    // CreatorsGetRequest — Retrieves stats for a creator including likes, followers, and following counts
    // GET /ugc/v1/public/namespaces/{namespace}/users/{userId}
    public class CreatorsGetRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public CreatorsGetRequest(string userId)
        {
            UserId = userId;
        }
    }


    // CreatorsResource — public-scoped creators operations.
    public class CreatorsResource
    {
        private readonly IAccelByteInstance _sdk;

        public CreatorsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Searches for creators in a namespace</summary>
        /// <remarks>
        /// <para>Searches for creators in the namespace. Use `limit` and `offset` to paginate results.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>orderby: Sorting order: asc, desc. default=desc</description></item>
        /// <item><description>sortby: Sorting criteria: followCount, totalLikedContent. default=object id</description></item>
        /// </list>
        /// </remarks>
        // Search — Searches for creators in a namespace
        // GET /ugc/v1/public/namespaces/{namespace}/users
        public async Task<UgcModels.ModelsPaginatedCreatorOverviewResponse> SearchAsync(
            CreatorsSearchRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v1/public/namespaces/{namespace}/users")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("orderby", req.Orderby)
                .WithQueryParamOptional("sortby", req.Sortby)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsPaginatedCreatorOverviewResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves stats for a creator including likes, followers, and following counts</summary>
        /// <remarks>
        /// <para>Public user can access without token or if token specified, requires valid user token</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves stats for a creator including likes, followers, and following counts
        // GET /ugc/v1/public/namespaces/{namespace}/users/{userId}
        public async Task<UgcModels.ModelsCreatorResponse> GetAsync(
            CreatorsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v1/public/namespaces/{namespace}/users/{userId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsCreatorResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

}