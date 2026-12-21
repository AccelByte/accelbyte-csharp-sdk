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
using SocialModels = AccelByte.SDK.Services.Social.Models;

namespace AccelByte.SDK.Services.Social
{




    // GlobalStatValuesListRequest — Lists global stat items
    // GET /social/v1/public/namespaces/{namespace}/globalstatitems
    public class GlobalStatValuesListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public string StatCodes { get; set; }

        public GlobalStatValuesListRequest()
        {
        }
    }

    // GlobalStatValuesGetRequest — Retrieves a global stat item by stat code
    // GET /social/v1/public/namespaces/{namespace}/globalstatitems/{statCode}
    public class GlobalStatValuesGetRequest
    {
        // Required
        public string StatCode { get; }

        // Optional
        public string Namespace { get; set; }

        public GlobalStatValuesGetRequest(string statCode)
        {
            StatCode = statCode;
        }
    }


    // GlobalStatValuesResource — public-scoped global-stat-values operations.
    public class GlobalStatValuesResource
    {
        private readonly IAccelByteInstance _sdk;

        public GlobalStatValuesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists global stat items</summary>
        /// <remarks>
        /// <para>Lists global stat items by pagination.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:STATITEM [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>statCodes: Comma separated stat codes</description></item>
        /// </list>
        /// </remarks>
        // List — Lists global stat items
        // GET /social/v1/public/namespaces/{namespace}/globalstatitems
        public async Task<SocialModels.GlobalStatItemPagingSlicedResult> ListAsync(
            GlobalStatValuesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/social/v1/public/namespaces/{namespace}/globalstatitems")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("statCodes", req.StatCodes)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SocialModels.GlobalStatItemPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a global stat item by stat code</summary>
        /// <remarks>
        /// <para>Retrieves a global stat item by its stat code.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:STATITEM [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>statCode: The unique code identifying the global stat item.</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a global stat item by stat code
        // GET /social/v1/public/namespaces/{namespace}/globalstatitems/{statCode}
        public async Task<SocialModels.GlobalStatItemInfo> GetAsync(
            GlobalStatValuesGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/social/v1/public/namespaces/{namespace}/globalstatitems/{statCode}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("statCode", req.StatCode)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SocialModels.GlobalStatItemInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminGlobalStatValuesListRequest — Lists global stat items
    // GET /social/v1/admin/namespaces/{namespace}/globalstatitems
    public class AdminGlobalStatValuesListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public string StatCodes { get; set; }

        public AdminGlobalStatValuesListRequest()
        {
        }
    }

    // AdminGlobalStatValuesGetRequest — Retrieves a global stat item by stat code
    // GET /social/v1/admin/namespaces/{namespace}/globalstatitems/{statCode}
    public class AdminGlobalStatValuesGetRequest
    {
        // Required
        public string StatCode { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGlobalStatValuesGetRequest(string statCode)
        {
            StatCode = statCode;
        }
    }


    // AdminGlobalStatValuesResource — admin-scoped global-stat-values operations.
    public class AdminGlobalStatValuesResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminGlobalStatValuesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists global stat items</summary>
        /// <remarks>
        /// <para>Lists global stat items by pagination.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STATITEM [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>statCodes: Comma separated stat codes</description></item>
        /// </list>
        /// </remarks>
        // List — Lists global stat items
        // GET /social/v1/admin/namespaces/{namespace}/globalstatitems
        public async Task<SocialModels.GlobalStatItemPagingSlicedResult> ListAsync(
            AdminGlobalStatValuesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/social/v1/admin/namespaces/{namespace}/globalstatitems")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("statCodes", req.StatCodes)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SocialModels.GlobalStatItemPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a global stat item by stat code</summary>
        /// <remarks>
        /// <para>Retrieves a global stat item by its stat code.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STATITEM [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>statCode: The unique code identifying the global stat item.</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a global stat item by stat code
        // GET /social/v1/admin/namespaces/{namespace}/globalstatitems/{statCode}
        public async Task<SocialModels.GlobalStatItemInfo> GetAsync(
            AdminGlobalStatValuesGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/social/v1/admin/namespaces/{namespace}/globalstatitems/{statCode}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("statCode", req.StatCode)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SocialModels.GlobalStatItemInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}