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
using LeaderboardModels = AccelByte.SDK.Services.Leaderboard.Models;

namespace AccelByte.SDK.Services.Leaderboard
{




    // GlobalRankingsListAllTimeV1Request — Retrieves all-time leaderboard ranking data
    // GET /leaderboard/v1/public/namespaces/{namespace}/leaderboards/{leaderboardCode}/alltime
    public class GlobalRankingsListAllTimeV1Request
    {
        // Required
        public string LeaderboardCode { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public GlobalRankingsListAllTimeV1Request(string leaderboardCode)
        {
            LeaderboardCode = leaderboardCode;
        }
    }

    // GlobalRankingsGetSnapshotUrlRequest — Retrieves signed download URLs for archived all-time leaderboard ranking data
    // GET /leaderboard/v1/public/namespaces/{namespace}/leaderboards/{leaderboardCode}/archived
    public class GlobalRankingsGetSnapshotUrlRequest
    {
        // Required
        public string LeaderboardCode { get; }
        public string LeaderboardCodes { get; }

        // Optional
        public string Namespace { get; set; }
        public string Slug { get; set; }

        public GlobalRankingsGetSnapshotUrlRequest(string leaderboardCode, string leaderboardCodes)
        {
            LeaderboardCode = leaderboardCode;
            LeaderboardCodes = leaderboardCodes;
        }
    }

    // GlobalRankingsListMonthRequest — Retrieves current-month leaderboard ranking data
    // GET /leaderboard/v1/public/namespaces/{namespace}/leaderboards/{leaderboardCode}/month
    public class GlobalRankingsListMonthRequest
    {
        // Required
        public string LeaderboardCode { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public long? PreviousVersion { get; set; }

        public GlobalRankingsListMonthRequest(string leaderboardCode)
        {
            LeaderboardCode = leaderboardCode;
        }
    }

    // GlobalRankingsListSeasonRequest — Retrieves current-season leaderboard ranking data
    // GET /leaderboard/v1/public/namespaces/{namespace}/leaderboards/{leaderboardCode}/season
    public class GlobalRankingsListSeasonRequest
    {
        // Required
        public string LeaderboardCode { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public long? PreviousVersion { get; set; }

        public GlobalRankingsListSeasonRequest(string leaderboardCode)
        {
            LeaderboardCode = leaderboardCode;
        }
    }

    // GlobalRankingsListTodayRequest — Retrieves today's leaderboard ranking data
    // GET /leaderboard/v1/public/namespaces/{namespace}/leaderboards/{leaderboardCode}/today
    public class GlobalRankingsListTodayRequest
    {
        // Required
        public string LeaderboardCode { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public long? PreviousVersion { get; set; }

        public GlobalRankingsListTodayRequest(string leaderboardCode)
        {
            LeaderboardCode = leaderboardCode;
        }
    }

    // GlobalRankingsListWeekRequest — Retrieves current-week leaderboard ranking data
    // GET /leaderboard/v1/public/namespaces/{namespace}/leaderboards/{leaderboardCode}/week
    public class GlobalRankingsListWeekRequest
    {
        // Required
        public string LeaderboardCode { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public long? PreviousVersion { get; set; }

        public GlobalRankingsListWeekRequest(string leaderboardCode)
        {
            LeaderboardCode = leaderboardCode;
        }
    }

    // GlobalRankingsListAllTimeV2Request — Retrieves all-time leaderboard ranking data
    // GET /leaderboard/v2/public/namespaces/{namespace}/leaderboards/{leaderboardCode}/alltime
    public class GlobalRankingsListAllTimeV2Request
    {
        // Required
        public string LeaderboardCode { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public GlobalRankingsListAllTimeV2Request(string leaderboardCode)
        {
            LeaderboardCode = leaderboardCode;
        }
    }

    // GlobalRankingsListAllTimeRequest — Retrieves all-time leaderboard ranking data
    // GET /leaderboard/v3/public/namespaces/{namespace}/leaderboards/{leaderboardCode}/alltime
    public class GlobalRankingsListAllTimeRequest
    {
        // Required
        public string LeaderboardCode { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public GlobalRankingsListAllTimeRequest(string leaderboardCode)
        {
            LeaderboardCode = leaderboardCode;
        }
    }

    // GlobalRankingsListCycleRequest — Retrieves ranking data for a leaderboard cycle
    // GET /leaderboard/v3/public/namespaces/{namespace}/leaderboards/{leaderboardCode}/cycles/{cycleId}
    public class GlobalRankingsListCycleRequest
    {
        // Required
        public string CycleId { get; }
        public string LeaderboardCode { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public long? PreviousVersion { get; set; }

        public GlobalRankingsListCycleRequest(string cycleId, string leaderboardCode)
        {
            CycleId = cycleId;
            LeaderboardCode = leaderboardCode;
        }
    }


    // GlobalRankingsResource — public-scoped global-rankings operations.
    public class GlobalRankingsResource
    {
        private readonly IAccelByteInstance _sdk;

        public GlobalRankingsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves all-time leaderboard ranking data</summary>
        /// <remarks>
        /// <para>Retrieves rankings from the all-time leaderboard for the specified code. Use `limit` and `offset` to paginate results.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use ListAllTimeAsync() instead. This is API v1, an older version kept for compatibility.")]
        // ListAllTimeV1 — Retrieves all-time leaderboard ranking data
        // GET /leaderboard/v1/public/namespaces/{namespace}/leaderboards/{leaderboardCode}/alltime
        public async Task<LeaderboardModels.ModelsGetLeaderboardRankingResp> ListAllTimeV1Async(
            GlobalRankingsListAllTimeV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/leaderboard/v1/public/namespaces/{namespace}/leaderboards/{leaderboardCode}/alltime")
                .WithPathParam("leaderboardCode", req.LeaderboardCode)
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

            return JsonConvert.DeserializeObject<LeaderboardModels.ModelsGetLeaderboardRankingResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves signed download URLs for archived all-time leaderboard ranking data</summary>
        /// <remarks>
        /// <para>Retrieves signed download URLs for archived all-time leaderboard ranking data. Accepts leaderboard codes as a comma-separated list.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>slug: Slug variant of the leaderboard to retrieve archived data for.</description></item>
        /// <item><description>leaderboardCodes: List of leaderboard codes split by comma</description></item>
        /// </list>
        /// </remarks>
        // GetSnapshotUrl — Retrieves signed download URLs for archived all-time leaderboard ranking data
        // GET /leaderboard/v1/public/namespaces/{namespace}/leaderboards/{leaderboardCode}/archived
        public async Task<List<LeaderboardModels.ModelsArchiveLeaderboardSignedURLResponse>> GetSnapshotUrlAsync(
            GlobalRankingsGetSnapshotUrlRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/leaderboard/v1/public/namespaces/{namespace}/leaderboards/{leaderboardCode}/archived")
                .WithPathParam("leaderboardCode", req.LeaderboardCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("leaderboardCodes", req.LeaderboardCodes)
                .WithQueryParamOptional("slug", req.Slug)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<LeaderboardModels.ModelsArchiveLeaderboardSignedURLResponse>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves current-month leaderboard ranking data</summary>
        /// <remarks>
        /// <para>Retrieves rankings from the current-month leaderboard for the specified code. Use `limit` and `offset` to paginate results.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>previousVersion: Version of leaderboard data to retrieve. When greater than 0, returns historical data that many versions back (for example, `1` returns the previous version). Currently supports up to 1 previous version. Defaults to `0` for the active leaderboard.</description></item>
        /// </list>
        /// </remarks>
        // ListMonth — Retrieves current-month leaderboard ranking data
        // GET /leaderboard/v1/public/namespaces/{namespace}/leaderboards/{leaderboardCode}/month
        public async Task<LeaderboardModels.ModelsGetLeaderboardRankingResp> ListMonthAsync(
            GlobalRankingsListMonthRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/leaderboard/v1/public/namespaces/{namespace}/leaderboards/{leaderboardCode}/month")
                .WithPathParam("leaderboardCode", req.LeaderboardCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("previousVersion", req.PreviousVersion?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LeaderboardModels.ModelsGetLeaderboardRankingResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves current-season leaderboard ranking data</summary>
        /// <remarks>
        /// <para>Retrieves rankings from the current-season leaderboard for the specified code. Use `limit` and `offset` to paginate results.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>previousVersion: Version of leaderboard data to retrieve. When greater than 0, returns historical data that many versions back (for example, `1` returns the previous version). Currently supports up to 1 previous version. Defaults to `0` for the active leaderboard.</description></item>
        /// </list>
        /// </remarks>
        // ListSeason — Retrieves current-season leaderboard ranking data
        // GET /leaderboard/v1/public/namespaces/{namespace}/leaderboards/{leaderboardCode}/season
        public async Task<LeaderboardModels.ModelsGetLeaderboardRankingResp> ListSeasonAsync(
            GlobalRankingsListSeasonRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/leaderboard/v1/public/namespaces/{namespace}/leaderboards/{leaderboardCode}/season")
                .WithPathParam("leaderboardCode", req.LeaderboardCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("previousVersion", req.PreviousVersion?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LeaderboardModels.ModelsGetLeaderboardRankingResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves today's leaderboard ranking data</summary>
        /// <remarks>
        /// <para>Retrieves rankings from today's leaderboard for the specified code. Use `limit` and `offset` to paginate results.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>previousVersion: Version of leaderboard data to retrieve. When greater than 0, returns historical data that many versions back (for example, `1` returns the previous version). Currently supports up to 1 previous version. Defaults to `0` for the active leaderboard.</description></item>
        /// </list>
        /// </remarks>
        // ListToday — Retrieves today's leaderboard ranking data
        // GET /leaderboard/v1/public/namespaces/{namespace}/leaderboards/{leaderboardCode}/today
        public async Task<LeaderboardModels.ModelsGetLeaderboardRankingResp> ListTodayAsync(
            GlobalRankingsListTodayRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/leaderboard/v1/public/namespaces/{namespace}/leaderboards/{leaderboardCode}/today")
                .WithPathParam("leaderboardCode", req.LeaderboardCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("previousVersion", req.PreviousVersion?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LeaderboardModels.ModelsGetLeaderboardRankingResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves current-week leaderboard ranking data</summary>
        /// <remarks>
        /// <para>Retrieves rankings from the current-week leaderboard for the specified code. Use `limit` and `offset` to paginate results.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>previousVersion: Version of leaderboard data to retrieve. When greater than 0, returns historical data that many versions back (for example, `1` returns the previous version). Currently supports up to 1 previous version. Defaults to `0` for the active leaderboard.</description></item>
        /// </list>
        /// </remarks>
        // ListWeek — Retrieves current-week leaderboard ranking data
        // GET /leaderboard/v1/public/namespaces/{namespace}/leaderboards/{leaderboardCode}/week
        public async Task<LeaderboardModels.ModelsGetLeaderboardRankingResp> ListWeekAsync(
            GlobalRankingsListWeekRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/leaderboard/v1/public/namespaces/{namespace}/leaderboards/{leaderboardCode}/week")
                .WithPathParam("leaderboardCode", req.LeaderboardCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("previousVersion", req.PreviousVersion?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LeaderboardModels.ModelsGetLeaderboardRankingResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves all-time leaderboard ranking data</summary>
        /// <remarks>
        /// <para>Retrieves rankings from the all-time leaderboard for the specified code. Use `limit` and `offset` to paginate results.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use ListAllTimeAsync() instead. This is API v2, an older version kept for compatibility.")]
        // ListAllTimeV2 — Retrieves all-time leaderboard ranking data
        // GET /leaderboard/v2/public/namespaces/{namespace}/leaderboards/{leaderboardCode}/alltime
        public async Task<LeaderboardModels.V2GetPublicLeaderboardRankingResponse> ListAllTimeV2Async(
            GlobalRankingsListAllTimeV2Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/leaderboard/v2/public/namespaces/{namespace}/leaderboards/{leaderboardCode}/alltime")
                .WithPathParam("leaderboardCode", req.LeaderboardCode)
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

            return JsonConvert.DeserializeObject<LeaderboardModels.V2GetPublicLeaderboardRankingResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves all-time leaderboard ranking data</summary>
        /// <remarks>
        /// <para>Retrieves rankings from the all-time leaderboard for the specified code. Use `limit` and `offset` to paginate results.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListAllTime — Retrieves all-time leaderboard ranking data
        // GET /leaderboard/v3/public/namespaces/{namespace}/leaderboards/{leaderboardCode}/alltime
        public async Task<LeaderboardModels.ModelsGetLeaderboardRankingResp> ListAllTimeAsync(
            GlobalRankingsListAllTimeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/leaderboard/v3/public/namespaces/{namespace}/leaderboards/{leaderboardCode}/alltime")
                .WithPathParam("leaderboardCode", req.LeaderboardCode)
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

            return JsonConvert.DeserializeObject<LeaderboardModels.ModelsGetLeaderboardRankingResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves ranking data for a leaderboard cycle</summary>
        /// <remarks>
        /// <para>Retrieves rankings for the specified leaderboard cycle. Use `limit` and `offset` to paginate results.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>cycleId: Unique identifier of the leaderboard cycle.</description></item>
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>previousVersion: Version of leaderboard data to retrieve. When greater than 0, returns historical data that many versions back (for example, `1` returns the previous version). Currently supports up to 1 previous version. Defaults to `0` for the active leaderboard.</description></item>
        /// </list>
        /// </remarks>
        // ListCycle — Retrieves ranking data for a leaderboard cycle
        // GET /leaderboard/v3/public/namespaces/{namespace}/leaderboards/{leaderboardCode}/cycles/{cycleId}
        public async Task<LeaderboardModels.ModelsGetLeaderboardRankingResp> ListCycleAsync(
            GlobalRankingsListCycleRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/leaderboard/v3/public/namespaces/{namespace}/leaderboards/{leaderboardCode}/cycles/{cycleId}")
                .WithPathParam("cycleId", req.CycleId)
                .WithPathParam("leaderboardCode", req.LeaderboardCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("previousVersion", req.PreviousVersion?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LeaderboardModels.ModelsGetLeaderboardRankingResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminGlobalRankingsGetSnapshotUrlRequest — Retrieves signed download URLs for archived all-time leaderboard ranking data
    // GET /leaderboard/v1/admin/namespaces/{namespace}/leaderboards/archived
    public class AdminGlobalRankingsGetSnapshotUrlRequest
    {
        // Required
        public string LeaderboardCodes { get; }

        // Optional
        public string Namespace { get; set; }
        public string Slug { get; set; }

        public AdminGlobalRankingsGetSnapshotUrlRequest(string leaderboardCodes)
        {
            LeaderboardCodes = leaderboardCodes;
        }
    }

    // AdminGlobalRankingsSnapshotRequest — Creates ranking data archives for the specified leaderboards
    // POST /leaderboard/v1/admin/namespaces/{namespace}/leaderboards/archived
    public class AdminGlobalRankingsSnapshotRequest
    {
        // Required
        public LeaderboardModels.ModelsArchiveLeaderboardReq Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGlobalRankingsSnapshotRequest(LeaderboardModels.ModelsArchiveLeaderboardReq body)
        {
            Body = body;
        }
    }

    // AdminGlobalRankingsListAllTimeV1Request — Retrieves all-time leaderboard ranking data
    // GET /leaderboard/v1/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/alltime
    public class AdminGlobalRankingsListAllTimeV1Request
    {
        // Required
        public string LeaderboardCode { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminGlobalRankingsListAllTimeV1Request(string leaderboardCode)
        {
            LeaderboardCode = leaderboardCode;
        }
    }

    // AdminGlobalRankingsListMonthRequest — Retrieves current-month leaderboard ranking data
    // GET /leaderboard/v1/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/month
    public class AdminGlobalRankingsListMonthRequest
    {
        // Required
        public string LeaderboardCode { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public long? PreviousVersion { get; set; }

        public AdminGlobalRankingsListMonthRequest(string leaderboardCode)
        {
            LeaderboardCode = leaderboardCode;
        }
    }

    // AdminGlobalRankingsResetV1Request — Deletes all user rankings for a leaderboard
    // DELETE /leaderboard/v1/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/reset
    public class AdminGlobalRankingsResetV1Request
    {
        // Required
        public string LeaderboardCode { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGlobalRankingsResetV1Request(string leaderboardCode)
        {
            LeaderboardCode = leaderboardCode;
        }
    }

    // AdminGlobalRankingsListSeasonRequest — Retrieves current-season leaderboard ranking data
    // GET /leaderboard/v1/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/season
    public class AdminGlobalRankingsListSeasonRequest
    {
        // Required
        public string LeaderboardCode { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public long? PreviousVersion { get; set; }

        public AdminGlobalRankingsListSeasonRequest(string leaderboardCode)
        {
            LeaderboardCode = leaderboardCode;
        }
    }

    // AdminGlobalRankingsListTodayRequest — Retrieves today's leaderboard ranking data
    // GET /leaderboard/v1/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/today
    public class AdminGlobalRankingsListTodayRequest
    {
        // Required
        public string LeaderboardCode { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public long? PreviousVersion { get; set; }

        public AdminGlobalRankingsListTodayRequest(string leaderboardCode)
        {
            LeaderboardCode = leaderboardCode;
        }
    }

    // AdminGlobalRankingsListWeekRequest — Retrieves current-week leaderboard ranking data
    // GET /leaderboard/v1/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/week
    public class AdminGlobalRankingsListWeekRequest
    {
        // Required
        public string LeaderboardCode { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public long? PreviousVersion { get; set; }

        public AdminGlobalRankingsListWeekRequest(string leaderboardCode)
        {
            LeaderboardCode = leaderboardCode;
        }
    }

    // AdminGlobalRankingsListAllTimeRequest — Retrieves all-time leaderboard ranking data
    // GET /leaderboard/v3/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/alltime
    public class AdminGlobalRankingsListAllTimeRequest
    {
        // Required
        public string LeaderboardCode { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? IncludeHiddenUsers { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminGlobalRankingsListAllTimeRequest(string leaderboardCode)
        {
            LeaderboardCode = leaderboardCode;
        }
    }

    // AdminGlobalRankingsListCycleRequest — Retrieves ranking data for a leaderboard cycle
    // GET /leaderboard/v3/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/cycles/{cycleId}
    public class AdminGlobalRankingsListCycleRequest
    {
        // Required
        public string CycleId { get; }
        public string LeaderboardCode { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? IncludeHiddenUsers { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public long? PreviousVersion { get; set; }

        public AdminGlobalRankingsListCycleRequest(string cycleId, string leaderboardCode)
        {
            CycleId = cycleId;
            LeaderboardCode = leaderboardCode;
        }
    }

    // AdminGlobalRankingsResetCycleRequest — Deletes all user rankings for a leaderboard cycle
    // DELETE /leaderboard/v3/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/cycles/{cycleId}/reset
    public class AdminGlobalRankingsResetCycleRequest
    {
        // Required
        public string CycleId { get; }
        public string LeaderboardCode { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGlobalRankingsResetCycleRequest(string cycleId, string leaderboardCode)
        {
            CycleId = cycleId;
            LeaderboardCode = leaderboardCode;
        }
    }

    // AdminGlobalRankingsResetRequest — Deletes all user rankings for a leaderboard
    // DELETE /leaderboard/v3/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/reset
    public class AdminGlobalRankingsResetRequest
    {
        // Required
        public string LeaderboardCode { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGlobalRankingsResetRequest(string leaderboardCode)
        {
            LeaderboardCode = leaderboardCode;
        }
    }


    // AdminGlobalRankingsResource — admin-scoped global-rankings operations.
    public class AdminGlobalRankingsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminGlobalRankingsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves signed download URLs for archived all-time leaderboard ranking data</summary>
        /// <remarks>
        /// <para>Retrieves signed download URLs for archived all-time leaderboard ranking data. Accepts leaderboard codes as a comma-separated list.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEADERBOARD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>slug: Slug variant of the leaderboard to retrieve archived data for.</description></item>
        /// <item><description>leaderboardCodes: List of leaderboard codes split by comma</description></item>
        /// </list>
        /// </remarks>
        // GetSnapshotUrl — Retrieves signed download URLs for archived all-time leaderboard ranking data
        // GET /leaderboard/v1/admin/namespaces/{namespace}/leaderboards/archived
        public async Task<List<LeaderboardModels.ModelsArchiveLeaderboardSignedURLResponse>> GetSnapshotUrlAsync(
            AdminGlobalRankingsGetSnapshotUrlRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/leaderboard/v1/admin/namespaces/{namespace}/leaderboards/archived")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("leaderboardCodes", req.LeaderboardCodes)
                .WithQueryParamOptional("slug", req.Slug)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<LeaderboardModels.ModelsArchiveLeaderboardSignedURLResponse>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates ranking data archives for the specified leaderboards</summary>
        /// <remarks>
        /// <para>Archives ranking data for the specified leaderboard codes. This is a bulk operation that removes all leaderboard data for each slug, removes the leaderboard code from stat mapping, and removes the leaderboard from the reset queue.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEADERBOARD [CREATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Snapshot — Creates ranking data archives for the specified leaderboards
        // POST /leaderboard/v1/admin/namespaces/{namespace}/leaderboards/archived
        public async Task SnapshotAsync(
            AdminGlobalRankingsSnapshotRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/leaderboard/v1/admin/namespaces/{namespace}/leaderboards/archived")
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

        /// <summary>Retrieves all-time leaderboard ranking data</summary>
        /// <remarks>
        /// <para>Retrieves rankings from the all-time leaderboard for the specified code. Use `limit` and `offset` to paginate results.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEADERBOARD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use ListAllTimeAsync() instead. This is API v1, an older version kept for compatibility.")]
        // ListAllTimeV1 — Retrieves all-time leaderboard ranking data
        // GET /leaderboard/v1/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/alltime
        public async Task<LeaderboardModels.ModelsGetLeaderboardRankingResp> ListAllTimeV1Async(
            AdminGlobalRankingsListAllTimeV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/leaderboard/v1/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/alltime")
                .WithPathParam("leaderboardCode", req.LeaderboardCode)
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

            return JsonConvert.DeserializeObject<LeaderboardModels.ModelsGetLeaderboardRankingResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves current-month leaderboard ranking data</summary>
        /// <remarks>
        /// <para>Retrieves rankings from the current-month leaderboard for the specified code. Use `limit` and `offset` to paginate results.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEADERBOARD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>previousVersion: Version of leaderboard data to retrieve. When greater than 0, returns historical data that many versions back (for example, `1` returns the previous version). Currently supports up to 1 previous version. Defaults to `0` for the active leaderboard.</description></item>
        /// </list>
        /// </remarks>
        // ListMonth — Retrieves current-month leaderboard ranking data
        // GET /leaderboard/v1/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/month
        public async Task<LeaderboardModels.ModelsGetLeaderboardRankingResp> ListMonthAsync(
            AdminGlobalRankingsListMonthRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/leaderboard/v1/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/month")
                .WithPathParam("leaderboardCode", req.LeaderboardCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("previousVersion", req.PreviousVersion?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LeaderboardModels.ModelsGetLeaderboardRankingResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes all user rankings for a leaderboard</summary>
        /// <remarks>
        /// <para>Deletes all user rankings for the specified leaderboard code. Warning: This action permanently deletes all ranking data. Make sure to back up anything important before continuing.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEADERBOARD [DELETE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use ResetAsync() instead. This is API v1, an older version kept for compatibility.")]
        // ResetV1 — Deletes all user rankings for a leaderboard
        // DELETE /leaderboard/v1/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/reset
        public async Task ResetV1Async(
            AdminGlobalRankingsResetV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/leaderboard/v1/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/reset")
                .WithPathParam("leaderboardCode", req.LeaderboardCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves current-season leaderboard ranking data</summary>
        /// <remarks>
        /// <para>Retrieves rankings from the current-season leaderboard for the specified code. Use `limit` and `offset` to paginate results.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEADERBOARD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>previousVersion: Version of leaderboard data to retrieve. When greater than 0, returns historical data that many versions back (for example, `1` returns the previous version). Currently supports up to 1 previous version. Defaults to `0` for the active leaderboard.</description></item>
        /// </list>
        /// </remarks>
        // ListSeason — Retrieves current-season leaderboard ranking data
        // GET /leaderboard/v1/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/season
        public async Task<LeaderboardModels.ModelsGetLeaderboardRankingResp> ListSeasonAsync(
            AdminGlobalRankingsListSeasonRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/leaderboard/v1/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/season")
                .WithPathParam("leaderboardCode", req.LeaderboardCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("previousVersion", req.PreviousVersion?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LeaderboardModels.ModelsGetLeaderboardRankingResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves today's leaderboard ranking data</summary>
        /// <remarks>
        /// <para>Retrieves rankings from today's leaderboard for the specified code. Use `limit` and `offset` to paginate results.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEADERBOARD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>previousVersion: Version of leaderboard data to retrieve. When greater than 0, returns historical data that many versions back (for example, `1` returns the previous version). Currently supports up to 1 previous version. Defaults to `0` for the active leaderboard.</description></item>
        /// </list>
        /// </remarks>
        // ListToday — Retrieves today's leaderboard ranking data
        // GET /leaderboard/v1/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/today
        public async Task<LeaderboardModels.ModelsGetLeaderboardRankingResp> ListTodayAsync(
            AdminGlobalRankingsListTodayRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/leaderboard/v1/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/today")
                .WithPathParam("leaderboardCode", req.LeaderboardCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("previousVersion", req.PreviousVersion?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LeaderboardModels.ModelsGetLeaderboardRankingResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves current-week leaderboard ranking data</summary>
        /// <remarks>
        /// <para>Retrieves rankings from the current-week leaderboard for the specified code. Use `limit` and `offset` to paginate results.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEADERBOARD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>previousVersion: Version of leaderboard data to retrieve. When greater than 0, returns historical data that many versions back (for example, `1` returns the previous version). Currently supports up to 1 previous version. Defaults to `0` for the active leaderboard.</description></item>
        /// </list>
        /// </remarks>
        // ListWeek — Retrieves current-week leaderboard ranking data
        // GET /leaderboard/v1/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/week
        public async Task<LeaderboardModels.ModelsGetLeaderboardRankingResp> ListWeekAsync(
            AdminGlobalRankingsListWeekRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/leaderboard/v1/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/week")
                .WithPathParam("leaderboardCode", req.LeaderboardCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("previousVersion", req.PreviousVersion?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LeaderboardModels.ModelsGetLeaderboardRankingResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves all-time leaderboard ranking data</summary>
        /// <remarks>
        /// <para>Retrieves rankings from the all-time leaderboard for the specified code. Use `limit` and `offset` to paginate results.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEADERBOARD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>includeHiddenUsers: Whether to include hidden users in ranking list. Omit to follow leaderboard config enableServerHiddenFilter, true to always include, false to always exclude.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListAllTime — Retrieves all-time leaderboard ranking data
        // GET /leaderboard/v3/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/alltime
        public async Task<LeaderboardModels.ModelsGetLeaderboardRankingResp> ListAllTimeAsync(
            AdminGlobalRankingsListAllTimeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/leaderboard/v3/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/alltime")
                .WithPathParam("leaderboardCode", req.LeaderboardCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("includeHiddenUsers", req.IncludeHiddenUsers?.ToString().ToLower())
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LeaderboardModels.ModelsGetLeaderboardRankingResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves ranking data for a leaderboard cycle</summary>
        /// <remarks>
        /// <para>Retrieves rankings for the specified leaderboard cycle. Use `limit` and `offset` to paginate results.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEADERBOARD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>cycleId: Unique identifier of the leaderboard cycle.</description></item>
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>includeHiddenUsers: Whether to include hidden users in ranking list. Omit to follow leaderboard config enableServerHiddenFilter, true to always include, false to always exclude.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>previousVersion: Version of leaderboard data to retrieve. When greater than 0, returns historical data that many versions back (for example, `1` returns the previous version). Currently supports up to 1 previous version. Defaults to `0` for the active leaderboard.</description></item>
        /// </list>
        /// </remarks>
        // ListCycle — Retrieves ranking data for a leaderboard cycle
        // GET /leaderboard/v3/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/cycles/{cycleId}
        public async Task<LeaderboardModels.ModelsGetLeaderboardRankingResp> ListCycleAsync(
            AdminGlobalRankingsListCycleRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/leaderboard/v3/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/cycles/{cycleId}")
                .WithPathParam("cycleId", req.CycleId)
                .WithPathParam("leaderboardCode", req.LeaderboardCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("includeHiddenUsers", req.IncludeHiddenUsers?.ToString().ToLower())
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("previousVersion", req.PreviousVersion?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LeaderboardModels.ModelsGetLeaderboardRankingResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes all user rankings for a leaderboard cycle</summary>
        /// <remarks>
        /// <para>Deletes all user rankings for the specified leaderboard cycle. Warning: This action permanently deletes all ranking data. Make sure to back up anything important before continuing.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEADERBOARD [DELETE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>cycleId: human readable unique code to identify cycles.</description></item>
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ResetCycle — Deletes all user rankings for a leaderboard cycle
        // DELETE /leaderboard/v3/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/cycles/{cycleId}/reset
        public async Task ResetCycleAsync(
            AdminGlobalRankingsResetCycleRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/leaderboard/v3/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/cycles/{cycleId}/reset")
                .WithPathParam("cycleId", req.CycleId)
                .WithPathParam("leaderboardCode", req.LeaderboardCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Deletes all user rankings for a leaderboard</summary>
        /// <remarks>
        /// <para>Deletes all user rankings for the specified leaderboard code. Warning: This action permanently deletes all ranking data. Make sure to back up anything important before continuing.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEADERBOARD [DELETE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Reset — Deletes all user rankings for a leaderboard
        // DELETE /leaderboard/v3/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/reset
        public async Task ResetAsync(
            AdminGlobalRankingsResetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/leaderboard/v3/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/reset")
                .WithPathParam("leaderboardCode", req.LeaderboardCode)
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