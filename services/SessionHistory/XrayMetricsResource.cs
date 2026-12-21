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





    // AdminXrayMetricsGetAcquiringDsRequest — Query total success and failed claim DS
    // GET /sessionhistory/v2/admin/namespaces/{namespace}/xray/metrics/acquiring-ds
    public class AdminXrayMetricsGetAcquiringDsRequest
    {
        // Required
        public string EndDate { get; }
        public string StartDate { get; }

        // Optional
        public string Namespace { get; set; }
        public List<string> MatchPool { get; set; }

        public AdminXrayMetricsGetAcquiringDsRequest(string endDate, string startDate)
        {
            EndDate = endDate;
            StartDate = startDate;
        }
    }

    // AdminXrayMetricsGetAcquiringDsWaitTimeAvgRequest — Query acquiring ds wait time average
    // GET /sessionhistory/v2/admin/namespaces/{namespace}/xray/metrics/acquiring-ds-wait-time-avg
    public class AdminXrayMetricsGetAcquiringDsWaitTimeAvgRequest
    {
        // Required
        public string EndDate { get; }
        public string StartDate { get; }

        // Optional
        public string Namespace { get; set; }
        public List<string> MatchPool { get; set; }

        public AdminXrayMetricsGetAcquiringDsWaitTimeAvgRequest(string endDate, string startDate)
        {
            EndDate = endDate;
            StartDate = startDate;
        }
    }

    // AdminXrayMetricsGetMatchLengthDurationAvgRequest — Query match length duration avg
    // GET /sessionhistory/v2/admin/namespaces/{namespace}/xray/metrics/match-length-duration-avg
    public class AdminXrayMetricsGetMatchLengthDurationAvgRequest
    {
        // Required
        public string EndDate { get; }
        public string StartDate { get; }

        // Optional
        public string Namespace { get; set; }
        public List<string> MatchPool { get; set; }

        public AdminXrayMetricsGetMatchLengthDurationAvgRequest(string endDate, string startDate)
        {
            EndDate = endDate;
            StartDate = startDate;
        }
    }

    // AdminXrayMetricsGetMatchLengthDurationP99Request — Query match length duration p99
    // GET /sessionhistory/v2/admin/namespaces/{namespace}/xray/metrics/match-length-duration-p99
    public class AdminXrayMetricsGetMatchLengthDurationP99Request
    {
        // Required
        public string EndDate { get; }
        public string StartDate { get; }

        // Optional
        public string Namespace { get; set; }
        public List<string> MatchPool { get; set; }

        public AdminXrayMetricsGetMatchLengthDurationP99Request(string endDate, string startDate)
        {
            EndDate = endDate;
            StartDate = startDate;
        }
    }

    // AdminXrayMetricsGetTotalActiveSessionsRequest — Query total active session
    // GET /sessionhistory/v2/admin/namespaces/{namespace}/xray/metrics/total-active-session
    public class AdminXrayMetricsGetTotalActiveSessionsRequest
    {
        // Required
        public string EndDate { get; }
        public string StartDate { get; }

        // Optional
        public string Namespace { get; set; }
        public List<string> MatchPool { get; set; }
        public string Region { get; set; }

        public AdminXrayMetricsGetTotalActiveSessionsRequest(string endDate, string startDate)
        {
            EndDate = endDate;
            StartDate = startDate;
        }
    }

    // AdminXrayMetricsGetTotalMatchesRequest — Query total match
    // GET /sessionhistory/v2/admin/namespaces/{namespace}/xray/metrics/total-match
    public class AdminXrayMetricsGetTotalMatchesRequest
    {
        // Required
        public string EndDate { get; }
        public string StartDate { get; }

        // Optional
        public string Namespace { get; set; }
        public List<string> MatchPool { get; set; }

        public AdminXrayMetricsGetTotalMatchesRequest(string endDate, string startDate)
        {
            EndDate = endDate;
            StartDate = startDate;
        }
    }

    // AdminXrayMetricsGetTotalPlayersPerSessionAvgRequest — Query total player persession average
    // GET /sessionhistory/v2/admin/namespaces/{namespace}/xray/metrics/total-player-persession-avg
    public class AdminXrayMetricsGetTotalPlayersPerSessionAvgRequest
    {
        // Required
        public string EndDate { get; }
        public string StartDate { get; }

        // Optional
        public string Namespace { get; set; }
        public List<string> MatchPool { get; set; }

        public AdminXrayMetricsGetTotalPlayersPerSessionAvgRequest(string endDate, string startDate)
        {
            EndDate = endDate;
            StartDate = startDate;
        }
    }

    // AdminXrayMetricsGetTotalTicketsCanceledRequest — Query total ticket canceled
    // GET /sessionhistory/v2/admin/namespaces/{namespace}/xray/metrics/total-ticket-canceled
    public class AdminXrayMetricsGetTotalTicketsCanceledRequest
    {
        // Required
        public string EndDate { get; }
        public string StartDate { get; }

        // Optional
        public string Namespace { get; set; }
        public List<string> MatchPool { get; set; }

        public AdminXrayMetricsGetTotalTicketsCanceledRequest(string endDate, string startDate)
        {
            EndDate = endDate;
            StartDate = startDate;
        }
    }

    // AdminXrayMetricsGetTotalTicketsCreatedRequest — Query total ticket created
    // GET /sessionhistory/v2/admin/namespaces/{namespace}/xray/metrics/total-ticket-created
    public class AdminXrayMetricsGetTotalTicketsCreatedRequest
    {
        // Required
        public string EndDate { get; }
        public string StartDate { get; }

        // Optional
        public string Namespace { get; set; }
        public List<string> MatchPool { get; set; }

        public AdminXrayMetricsGetTotalTicketsCreatedRequest(string endDate, string startDate)
        {
            EndDate = endDate;
            StartDate = startDate;
        }
    }

    // AdminXrayMetricsGetTotalTicketsExpiredRequest — Query total ticket expired
    // GET /sessionhistory/v2/admin/namespaces/{namespace}/xray/metrics/total-ticket-expired
    public class AdminXrayMetricsGetTotalTicketsExpiredRequest
    {
        // Required
        public string EndDate { get; }
        public string StartDate { get; }

        // Optional
        public string Namespace { get; set; }
        public List<string> MatchPool { get; set; }

        public AdminXrayMetricsGetTotalTicketsExpiredRequest(string endDate, string startDate)
        {
            EndDate = endDate;
            StartDate = startDate;
        }
    }

    // AdminXrayMetricsGetTotalTicketsMatchedRequest — Query total ticket match
    // GET /sessionhistory/v2/admin/namespaces/{namespace}/xray/metrics/total-ticket-match
    public class AdminXrayMetricsGetTotalTicketsMatchedRequest
    {
        // Required
        public string EndDate { get; }
        public string StartDate { get; }

        // Optional
        public string Namespace { get; set; }
        public List<string> MatchPool { get; set; }

        public AdminXrayMetricsGetTotalTicketsMatchedRequest(string endDate, string startDate)
        {
            EndDate = endDate;
            StartDate = startDate;
        }
    }


    // AdminXrayMetricsResource — admin-scoped xray-metrics operations.
    public class AdminXrayMetricsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminXrayMetricsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Query total success and failed claim DS</summary>
        /// <remarks>
        /// <para>Query total success and failed claim DS.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:HISTORY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>matchPool: match pool name</description></item>
        /// <item><description>endDate: End date time: 2026-10-15T19:11:42Z</description></item>
        /// <item><description>startDate: Start date time. Format: 2026-10-15T19:11:42Z</description></item>
        /// </list>
        /// </remarks>
        // GetAcquiringDs — Query total success and failed claim DS
        // GET /sessionhistory/v2/admin/namespaces/{namespace}/xray/metrics/acquiring-ds
        public async Task<SessionHistoryModels.ApimodelsXRayAcquiringDsQueryResponse> GetAcquiringDsAsync(
            AdminXrayMetricsGetAcquiringDsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/sessionhistory/v2/admin/namespaces/{namespace}/xray/metrics/acquiring-ds")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("endDate", req.EndDate)
                .WithQueryParam("startDate", req.StartDate)
                .WithQueryParamOptional("matchPool", req.MatchPool)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionHistoryModels.ApimodelsXRayAcquiringDsQueryResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Query acquiring ds wait time average</summary>
        /// <remarks>
        /// <para>Query acquiring ds wait time average. time in seconds</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:HISTORY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>matchPool: match pool name</description></item>
        /// <item><description>endDate: End date time: 2026-10-15T19:11:42Z</description></item>
        /// <item><description>startDate: Start date time. Format: 2026-10-15T19:11:42Z</description></item>
        /// </list>
        /// </remarks>
        // GetAcquiringDsWaitTimeAvg — Query acquiring ds wait time average
        // GET /sessionhistory/v2/admin/namespaces/{namespace}/xray/metrics/acquiring-ds-wait-time-avg
        public async Task<SessionHistoryModels.ApimodelsXRayAcquiringDsWaitTimeQueryResponse> GetAcquiringDsWaitTimeAvgAsync(
            AdminXrayMetricsGetAcquiringDsWaitTimeAvgRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/sessionhistory/v2/admin/namespaces/{namespace}/xray/metrics/acquiring-ds-wait-time-avg")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("endDate", req.EndDate)
                .WithQueryParam("startDate", req.StartDate)
                .WithQueryParamOptional("matchPool", req.MatchPool)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionHistoryModels.ApimodelsXRayAcquiringDsWaitTimeQueryResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Query match length duration avg</summary>
        /// <remarks>
        /// <para>Query match length duration avg. time in seconds</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:HISTORY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>matchPool: match pool name</description></item>
        /// <item><description>endDate: End date time: 2026-10-15T19:11:42Z</description></item>
        /// <item><description>startDate: Start date time. Format: 2026-10-15T19:11:42Z</description></item>
        /// </list>
        /// </remarks>
        // GetMatchLengthDurationAvg — Query match length duration avg
        // GET /sessionhistory/v2/admin/namespaces/{namespace}/xray/metrics/match-length-duration-avg
        public async Task<SessionHistoryModels.ApimodelsXRayMatchLengthDurationQueryResponse> GetMatchLengthDurationAvgAsync(
            AdminXrayMetricsGetMatchLengthDurationAvgRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/sessionhistory/v2/admin/namespaces/{namespace}/xray/metrics/match-length-duration-avg")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("endDate", req.EndDate)
                .WithQueryParam("startDate", req.StartDate)
                .WithQueryParamOptional("matchPool", req.MatchPool)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionHistoryModels.ApimodelsXRayMatchLengthDurationQueryResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Query match length duration p99</summary>
        /// <remarks>
        /// <para>Query match length duration p99. time in seconds</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:HISTORY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>matchPool: match pool name</description></item>
        /// <item><description>endDate: End date time: 2026-10-15T19:11:42Z</description></item>
        /// <item><description>startDate: Start date time. Format: 2026-10-15T19:11:42Z</description></item>
        /// </list>
        /// </remarks>
        // GetMatchLengthDurationP99 — Query match length duration p99
        // GET /sessionhistory/v2/admin/namespaces/{namespace}/xray/metrics/match-length-duration-p99
        public async Task<SessionHistoryModels.ApimodelsXRayMatchLengthDurationQueryResponse> GetMatchLengthDurationP99Async(
            AdminXrayMetricsGetMatchLengthDurationP99Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/sessionhistory/v2/admin/namespaces/{namespace}/xray/metrics/match-length-duration-p99")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("endDate", req.EndDate)
                .WithQueryParam("startDate", req.StartDate)
                .WithQueryParamOptional("matchPool", req.MatchPool)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionHistoryModels.ApimodelsXRayMatchLengthDurationQueryResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Query total active session</summary>
        /// <remarks>
        /// <para>Query total active session.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:HISTORY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>matchPool: match pool name</description></item>
        /// <item><description>region: region name</description></item>
        /// <item><description>endDate: End date time: 2026-10-15T19:11:42Z</description></item>
        /// <item><description>startDate: Start date time. Format: 2026-10-15T19:11:42Z</description></item>
        /// </list>
        /// </remarks>
        // GetTotalActiveSessions — Query total active session
        // GET /sessionhistory/v2/admin/namespaces/{namespace}/xray/metrics/total-active-session
        public async Task<SessionHistoryModels.ApimodelsXRayTotalActiveSessionQueryResponse> GetTotalActiveSessionsAsync(
            AdminXrayMetricsGetTotalActiveSessionsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/sessionhistory/v2/admin/namespaces/{namespace}/xray/metrics/total-active-session")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("endDate", req.EndDate)
                .WithQueryParam("startDate", req.StartDate)
                .WithQueryParamOptional("matchPool", req.MatchPool)
                .WithQueryParamOptional("region", req.Region)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionHistoryModels.ApimodelsXRayTotalActiveSessionQueryResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Query total match</summary>
        /// <remarks>
        /// <para>Query total match.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:HISTORY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>matchPool: match pool name</description></item>
        /// <item><description>endDate: End date time: 2026-10-15T19:11:42Z</description></item>
        /// <item><description>startDate: Start date time. Format: 2026-10-15T19:11:42Z</description></item>
        /// </list>
        /// </remarks>
        // GetTotalMatches — Query total match
        // GET /sessionhistory/v2/admin/namespaces/{namespace}/xray/metrics/total-match
        public async Task<SessionHistoryModels.ApimodelsXRayMatchMatchmakingQueryResponse> GetTotalMatchesAsync(
            AdminXrayMetricsGetTotalMatchesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/sessionhistory/v2/admin/namespaces/{namespace}/xray/metrics/total-match")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("endDate", req.EndDate)
                .WithQueryParam("startDate", req.StartDate)
                .WithQueryParamOptional("matchPool", req.MatchPool)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionHistoryModels.ApimodelsXRayMatchMatchmakingQueryResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Query total player persession average</summary>
        /// <remarks>
        /// <para>Query total player persession average.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:HISTORY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>matchPool: match pool name</description></item>
        /// <item><description>endDate: End date time: 2026-10-15T19:11:42Z</description></item>
        /// <item><description>startDate: Start date time. Format: 2026-10-15T19:11:42Z</description></item>
        /// </list>
        /// </remarks>
        // GetTotalPlayersPerSessionAvg — Query total player persession average
        // GET /sessionhistory/v2/admin/namespaces/{namespace}/xray/metrics/total-player-persession-avg
        public async Task<SessionHistoryModels.ApimodelsXRayTotalPlayerPersessionAVGQueryResponse> GetTotalPlayersPerSessionAvgAsync(
            AdminXrayMetricsGetTotalPlayersPerSessionAvgRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/sessionhistory/v2/admin/namespaces/{namespace}/xray/metrics/total-player-persession-avg")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("endDate", req.EndDate)
                .WithQueryParam("startDate", req.StartDate)
                .WithQueryParamOptional("matchPool", req.MatchPool)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionHistoryModels.ApimodelsXRayTotalPlayerPersessionAVGQueryResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Query total ticket canceled</summary>
        /// <remarks>
        /// <para>Query total ticket canceled.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:HISTORY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>matchPool: match pool name</description></item>
        /// <item><description>endDate: End date time: 2026-10-15T19:11:42Z</description></item>
        /// <item><description>startDate: Start date time. Format: 2026-10-15T19:11:42Z</description></item>
        /// </list>
        /// </remarks>
        // GetTotalTicketsCanceled — Query total ticket canceled
        // GET /sessionhistory/v2/admin/namespaces/{namespace}/xray/metrics/total-ticket-canceled
        public async Task<SessionHistoryModels.ApimodelsXRayCanceledMatchmakingTicketQueryResponse> GetTotalTicketsCanceledAsync(
            AdminXrayMetricsGetTotalTicketsCanceledRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/sessionhistory/v2/admin/namespaces/{namespace}/xray/metrics/total-ticket-canceled")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("endDate", req.EndDate)
                .WithQueryParam("startDate", req.StartDate)
                .WithQueryParamOptional("matchPool", req.MatchPool)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionHistoryModels.ApimodelsXRayCanceledMatchmakingTicketQueryResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Query total ticket created</summary>
        /// <remarks>
        /// <para>Query total ticket created.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:HISTORY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>matchPool: match pool name</description></item>
        /// <item><description>endDate: End date time: 2026-10-15T19:11:42Z</description></item>
        /// <item><description>startDate: Start date time. Format: 2026-10-15T19:11:42Z</description></item>
        /// </list>
        /// </remarks>
        // GetTotalTicketsCreated — Query total ticket created
        // GET /sessionhistory/v2/admin/namespaces/{namespace}/xray/metrics/total-ticket-created
        public async Task<SessionHistoryModels.ApimodelsXRayCreatedMatchmakingTicketQueryResponse> GetTotalTicketsCreatedAsync(
            AdminXrayMetricsGetTotalTicketsCreatedRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/sessionhistory/v2/admin/namespaces/{namespace}/xray/metrics/total-ticket-created")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("endDate", req.EndDate)
                .WithQueryParam("startDate", req.StartDate)
                .WithQueryParamOptional("matchPool", req.MatchPool)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionHistoryModels.ApimodelsXRayCreatedMatchmakingTicketQueryResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Query total ticket expired</summary>
        /// <remarks>
        /// <para>Query total ticket expired.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:HISTORY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>matchPool: match pool name</description></item>
        /// <item><description>endDate: End date time: 2026-10-15T19:11:42Z</description></item>
        /// <item><description>startDate: Start date time. Format: 2026-10-15T19:11:42Z</description></item>
        /// </list>
        /// </remarks>
        // GetTotalTicketsExpired — Query total ticket expired
        // GET /sessionhistory/v2/admin/namespaces/{namespace}/xray/metrics/total-ticket-expired
        public async Task<SessionHistoryModels.ApimodelsXRayExpiredMatchmakingTicketQueryResponse> GetTotalTicketsExpiredAsync(
            AdminXrayMetricsGetTotalTicketsExpiredRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/sessionhistory/v2/admin/namespaces/{namespace}/xray/metrics/total-ticket-expired")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("endDate", req.EndDate)
                .WithQueryParam("startDate", req.StartDate)
                .WithQueryParamOptional("matchPool", req.MatchPool)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionHistoryModels.ApimodelsXRayExpiredMatchmakingTicketQueryResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Query total ticket match</summary>
        /// <remarks>
        /// <para>Query total ticket match.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:HISTORY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>matchPool: match pool name</description></item>
        /// <item><description>endDate: End date time: 2026-10-15T19:11:42Z</description></item>
        /// <item><description>startDate: Start date time. Format: 2026-10-15T19:11:42Z</description></item>
        /// </list>
        /// </remarks>
        // GetTotalTicketsMatched — Query total ticket match
        // GET /sessionhistory/v2/admin/namespaces/{namespace}/xray/metrics/total-ticket-match
        public async Task<SessionHistoryModels.ApimodelsXRayMatchMatchmakingTicketQueryResponse> GetTotalTicketsMatchedAsync(
            AdminXrayMetricsGetTotalTicketsMatchedRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/sessionhistory/v2/admin/namespaces/{namespace}/xray/metrics/total-ticket-match")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("endDate", req.EndDate)
                .WithQueryParam("startDate", req.StartDate)
                .WithQueryParamOptional("matchPool", req.MatchPool)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionHistoryModels.ApimodelsXRayMatchMatchmakingTicketQueryResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}