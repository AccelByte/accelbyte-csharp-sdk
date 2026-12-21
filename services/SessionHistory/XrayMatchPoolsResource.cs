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
using SessionHistoryModels = AccelByte.SDK.Services.SessionHistory.Models;

namespace AccelByte.SDK.Services.SessionHistory
{





    // AdminXrayMatchPoolsGetRequest — Query xray match pool
    // GET /sessionhistory/v2/admin/namespaces/{namespace}/xray/match-pools/{poolName}
    public class AdminXrayMatchPoolsGetRequest
    {
        // Required
        public List<string> PoolName { get; }
        public string EndDate { get; }
        public string StartDate { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminXrayMatchPoolsGetRequest(List<string> poolName, string endDate, string startDate)
        {
            PoolName = poolName;
            EndDate = endDate;
            StartDate = startDate;
        }
    }

    // AdminXrayMatchPoolsListTicksRequest — Query xray match pool ticks
    // GET /sessionhistory/v2/admin/namespaces/{namespace}/xray/match-pools/{poolName}/pods/{podName}/ticks
    public class AdminXrayMatchPoolsListTicksRequest
    {
        // Required
        public string PodName { get; }
        public string PoolName { get; }
        public string EndDate { get; }
        public string StartDate { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? All { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminXrayMatchPoolsListTicksRequest(string podName, string poolName, string endDate, string startDate)
        {
            PodName = podName;
            PoolName = poolName;
            EndDate = endDate;
            StartDate = startDate;
        }
    }

    // AdminXrayMatchPoolsListTickMatchesRequest — Query xray match pool tick matches by tick id
    // GET /sessionhistory/v2/admin/namespaces/{namespace}/xray/match-pools/{poolName}/pods/{podName}/ticks/{tickId}/matches
    public class AdminXrayMatchPoolsListTickMatchesRequest
    {
        // Required
        public string PodName { get; }
        public string PoolName { get; }
        public string TickId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminXrayMatchPoolsListTickMatchesRequest(string podName, string poolName, string tickId)
        {
            PodName = podName;
            PoolName = poolName;
            TickId = tickId;
        }
    }

    // AdminXrayMatchPoolsListTickTicketsRequest — Query xray match pool tick tickets by tick id
    // GET /sessionhistory/v2/admin/namespaces/{namespace}/xray/match-pools/{poolName}/pods/{podName}/ticks/{tickId}/tickets
    public class AdminXrayMatchPoolsListTickTicketsRequest
    {
        // Required
        public string PodName { get; }
        public string PoolName { get; }
        public string TickId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminXrayMatchPoolsListTickTicketsRequest(string podName, string poolName, string tickId)
        {
            PodName = podName;
            PoolName = poolName;
            TickId = tickId;
        }
    }


    // AdminXrayMatchPoolsResource — admin-scoped xray-match-pools operations.
    public class AdminXrayMatchPoolsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminXrayMatchPoolsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Query xray match pool</summary>
        /// <remarks>
        /// <para>Query xray match pool.</para>
        /// <para>query can using matchpool array with separate &amp;#34;,&amp;#34;</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:HISTORY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>poolName: match pool names</description></item>
        /// <item><description>endDate: End date time: 2026-10-15T19:11:42Z</description></item>
        /// <item><description>startDate: Start date time. Format: 2026-10-15T19:11:42Z</description></item>
        /// </list>
        /// </remarks>
        // Get — Query xray match pool
        // GET /sessionhistory/v2/admin/namespaces/{namespace}/xray/match-pools/{poolName}
        public async Task<SessionHistoryModels.ApimodelsXRayMatchPoolQueryResponse> GetAsync(
            AdminXrayMatchPoolsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/sessionhistory/v2/admin/namespaces/{namespace}/xray/match-pools/{poolName}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("poolName", req.PoolName.ToString())
                .WithBearerToken(ct)
                .WithQueryParam("endDate", req.EndDate)
                .WithQueryParam("startDate", req.StartDate)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionHistoryModels.ApimodelsXRayMatchPoolQueryResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Query xray match pool ticks</summary>
        /// <remarks>
        /// <para>Query xray match pool ticks.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:HISTORY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>podName: pod name</description></item>
        /// <item><description>poolName: match pool name</description></item>
        /// <item><description>all: Set value to 'true' to get all record, included with 0 value</description></item>
        /// <item><description>limit: Pagination limit</description></item>
        /// <item><description>offset: Pagination offset</description></item>
        /// <item><description>endDate: End date time: 2026-10-15T19:11:42Z</description></item>
        /// <item><description>startDate: Start date time. Format: 2026-10-15T19:11:42Z</description></item>
        /// </list>
        /// </remarks>
        // ListTicks — Query xray match pool ticks
        // GET /sessionhistory/v2/admin/namespaces/{namespace}/xray/match-pools/{poolName}/pods/{podName}/ticks
        public async Task<SessionHistoryModels.ApimodelsXRayMatchPoolPodTickQueryResponse> ListTicksAsync(
            AdminXrayMatchPoolsListTicksRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/sessionhistory/v2/admin/namespaces/{namespace}/xray/match-pools/{poolName}/pods/{podName}/ticks")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("podName", req.PodName)
                .WithPathParam("poolName", req.PoolName)
                .WithBearerToken(ct)
                .WithQueryParam("endDate", req.EndDate)
                .WithQueryParam("startDate", req.StartDate)
                .WithQueryParamOptional("all", req.All?.ToString().ToLower())
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionHistoryModels.ApimodelsXRayMatchPoolPodTickQueryResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Query xray match pool tick matches by tick id</summary>
        /// <remarks>
        /// <para>Query xray match pool tick matches by tick id.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:HISTORY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>podName: pod name</description></item>
        /// <item><description>poolName: match pool name</description></item>
        /// <item><description>tickId: tick id</description></item>
        /// </list>
        /// </remarks>
        // ListTickMatches — Query xray match pool tick matches by tick id
        // GET /sessionhistory/v2/admin/namespaces/{namespace}/xray/match-pools/{poolName}/pods/{podName}/ticks/{tickId}/matches
        public async Task<SessionHistoryModels.ApimodelsXRayMatchPoolPodTickMatchResponse> ListTickMatchesAsync(
            AdminXrayMatchPoolsListTickMatchesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/sessionhistory/v2/admin/namespaces/{namespace}/xray/match-pools/{poolName}/pods/{podName}/ticks/{tickId}/matches")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("podName", req.PodName)
                .WithPathParam("poolName", req.PoolName)
                .WithPathParam("tickId", req.TickId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionHistoryModels.ApimodelsXRayMatchPoolPodTickMatchResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Query xray match pool tick tickets by tick id</summary>
        /// <remarks>
        /// <para>Query xray match pool tick tickets detail by tick id.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:HISTORY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>podName: pod name</description></item>
        /// <item><description>poolName: match pool name</description></item>
        /// <item><description>tickId: tick id</description></item>
        /// </list>
        /// </remarks>
        // ListTickTickets — Query xray match pool tick tickets by tick id
        // GET /sessionhistory/v2/admin/namespaces/{namespace}/xray/match-pools/{poolName}/pods/{podName}/ticks/{tickId}/tickets
        public async Task<SessionHistoryModels.ApimodelsXRayMatchPoolPodTickTicketResponse> ListTickTicketsAsync(
            AdminXrayMatchPoolsListTickTicketsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/sessionhistory/v2/admin/namespaces/{namespace}/xray/match-pools/{poolName}/pods/{podName}/ticks/{tickId}/tickets")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("podName", req.PodName)
                .WithPathParam("poolName", req.PoolName)
                .WithPathParam("tickId", req.TickId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionHistoryModels.ApimodelsXRayMatchPoolPodTickTicketResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}