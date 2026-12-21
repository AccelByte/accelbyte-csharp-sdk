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




    // UserRankingsListV1Request — Retrieves a user's ranking in a leaderboard
    // GET /leaderboard/v1/public/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/{userId}
    public class UserRankingsListV1Request
    {
        // Required
        public string LeaderboardCode { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? PreviousVersion { get; set; }

        public UserRankingsListV1Request(string leaderboardCode, string userId)
        {
            LeaderboardCode = leaderboardCode;
            UserId = userId;
        }
    }

    // UserRankingsResetRequest — Deletes a user's ranking from a leaderboard
    // DELETE /leaderboard/v1/public/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/{userId}
    public class UserRankingsResetRequest
    {
        // Required
        public string LeaderboardCode { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public UserRankingsResetRequest(string leaderboardCode, string userId)
        {
            LeaderboardCode = leaderboardCode;
            UserId = userId;
        }
    }

    // UserRankingsBulkGetRequest — Retrieves rankings for a set of users in a leaderboard
    // POST /leaderboard/v3/public/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/bulk
    public class UserRankingsBulkGetRequest
    {
        // Required
        public string LeaderboardCode { get; }
        public LeaderboardModels.ModelsBulkUserIDsRequest Body { get; }

        // Optional
        public string Namespace { get; set; }
        public long? PreviousVersion { get; set; }

        public UserRankingsBulkGetRequest(string leaderboardCode, LeaderboardModels.ModelsBulkUserIDsRequest body)
        {
            LeaderboardCode = leaderboardCode;
            Body = body;
        }
    }

    // UserRankingsListRequest — Retrieves a user's ranking in a leaderboard
    // GET /leaderboard/v3/public/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/{userId}
    public class UserRankingsListRequest
    {
        // Required
        public string LeaderboardCode { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? PreviousVersion { get; set; }

        public UserRankingsListRequest(string leaderboardCode, string userId)
        {
            LeaderboardCode = leaderboardCode;
            UserId = userId;
        }
    }


    // UserRankingsResource — public-scoped user-rankings operations.
    public class UserRankingsResource
    {
        private readonly IAccelByteInstance _sdk;

        public UserRankingsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves a user's ranking in a leaderboard</summary>
        /// <remarks>
        /// <para>Returns the user's current rank, score, and position within the specified leaderboard.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>previousVersion: Version of leaderboard data to retrieve. When greater than 0, returns historical data that many versions back (for example, `1` returns the previous version). Currently supports up to 1 previous version. Defaults to `0` for the active leaderboard.</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use ListAsync() instead. This is API v1, an older version kept for compatibility.")]
        // ListV1 — Retrieves a user's ranking in a leaderboard
        // GET /leaderboard/v1/public/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/{userId}
        public async Task<LeaderboardModels.ModelsUserRankingResponseV1> ListV1Async(
            UserRankingsListV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/leaderboard/v1/public/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/{userId}")
                .WithPathParam("leaderboardCode", req.LeaderboardCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("previousVersion", req.PreviousVersion?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LeaderboardModels.ModelsUserRankingResponseV1>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a user's ranking from a leaderboard</summary>
        /// <remarks>
        /// <para>Removes a user's ranking entry from the specified leaderboard. Returns 204 regardless of whether the user had an existing entry.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:LEADERBOARD:USER:{userId} [DELETE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Reset — Deletes a user's ranking from a leaderboard
        // DELETE /leaderboard/v1/public/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/{userId}
        public async Task ResetAsync(
            UserRankingsResetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/leaderboard/v1/public/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/{userId}")
                .WithPathParam("leaderboardCode", req.LeaderboardCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves rankings for a set of users in a leaderboard</summary>
        /// <remarks>
        /// <para>Bulk get users ranking in leaderboard, max allowed 20 userIDs at a time.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>previousVersion: Version of leaderboard data to retrieve. When greater than 0, returns historical data that many versions back (for example, `1` returns the previous version). Currently supports up to 1 previous version. Defaults to `0` for the active leaderboard.</description></item>
        /// </list>
        /// </remarks>
        // BulkGet — Retrieves rankings for a set of users in a leaderboard
        // POST /leaderboard/v3/public/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/bulk
        public async Task<LeaderboardModels.ModelsBulkUserRankingResponse> BulkGetAsync(
            UserRankingsBulkGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/leaderboard/v3/public/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/bulk")
                .WithPathParam("leaderboardCode", req.LeaderboardCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("previousVersion", req.PreviousVersion?.ToString())
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LeaderboardModels.ModelsBulkUserRankingResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a user's ranking in a leaderboard</summary>
        /// <remarks>
        /// <para>Returns the user's current rank, score, and position within the specified leaderboard.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>previousVersion: Version of leaderboard data to retrieve. When greater than 0, returns historical data that many versions back (for example, `1` returns the previous version). Currently supports up to 1 previous version. Defaults to `0` for the active leaderboard.</description></item>
        /// </list>
        /// </remarks>
        // List — Retrieves a user's ranking in a leaderboard
        // GET /leaderboard/v3/public/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/{userId}
        public async Task<LeaderboardModels.ModelsUserRankingResponse> ListAsync(
            UserRankingsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/leaderboard/v3/public/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/{userId}")
                .WithPathParam("leaderboardCode", req.LeaderboardCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("previousVersion", req.PreviousVersion?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LeaderboardModels.ModelsUserRankingResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminUserRankingsListV1Request — Retrieves a user's ranking in a leaderboard
    // GET /leaderboard/v1/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/{userId}
    public class AdminUserRankingsListV1Request
    {
        // Required
        public string LeaderboardCode { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? PreviousVersion { get; set; }

        public AdminUserRankingsListV1Request(string leaderboardCode, string userId)
        {
            LeaderboardCode = leaderboardCode;
            UserId = userId;
        }
    }

    // AdminUserRankingsUpdatePointsRequest — Updates a user's point total in a leaderboard
    // PUT /leaderboard/v1/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/{userId}
    public class AdminUserRankingsUpdatePointsRequest
    {
        // Required
        public string LeaderboardCode { get; }
        public string UserId { get; }
        public LeaderboardModels.ModelsUpdateUserPointAdminV1Request Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserRankingsUpdatePointsRequest(string leaderboardCode, string userId, LeaderboardModels.ModelsUpdateUserPointAdminV1Request body)
        {
            LeaderboardCode = leaderboardCode;
            UserId = userId;
            Body = body;
        }
    }

    // AdminUserRankingsResetV1Request — Deletes a user's ranking from a leaderboard
    // DELETE /leaderboard/v1/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/{userId}
    public class AdminUserRankingsResetV1Request
    {
        // Required
        public string LeaderboardCode { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserRankingsResetV1Request(string leaderboardCode, string userId)
        {
            LeaderboardCode = leaderboardCode;
            UserId = userId;
        }
    }

    // AdminUserRankingsResetAllV1Request — Deletes a user's rankings across all leaderboards
    // DELETE /leaderboard/v1/admin/namespaces/{namespace}/users/{userId}
    public class AdminUserRankingsResetAllV1Request
    {
        // Required
        public string UserId { get; }
        public List<string> LeaderboardCode { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserRankingsResetAllV1Request(string userId, List<string> leaderboardCode)
        {
            UserId = userId;
            LeaderboardCode = leaderboardCode;
        }
    }

    // AdminUserRankingsListAllV1Request — Retrieves a user's rankings across leaderboards
    // GET /leaderboard/v1/admin/namespaces/{namespace}/users/{userId}/leaderboards
    public class AdminUserRankingsListAllV1Request
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public long? PreviousVersion { get; set; }

        public AdminUserRankingsListAllV1Request(string userId)
        {
            UserId = userId;
        }
    }

    // AdminUserRankingsResetCycleRequest — Deletes a user's ranking for a leaderboard cycle
    // DELETE /leaderboard/v3/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/cycles/{cycleId}/users/{userId}
    public class AdminUserRankingsResetCycleRequest
    {
        // Required
        public string CycleId { get; }
        public string LeaderboardCode { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserRankingsResetCycleRequest(string cycleId, string leaderboardCode, string userId)
        {
            CycleId = cycleId;
            LeaderboardCode = leaderboardCode;
            UserId = userId;
        }
    }

    // AdminUserRankingsListRequest — Retrieves a user's ranking in a leaderboard
    // GET /leaderboard/v3/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/{userId}
    public class AdminUserRankingsListRequest
    {
        // Required
        public string LeaderboardCode { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? PreviousVersion { get; set; }

        public AdminUserRankingsListRequest(string leaderboardCode, string userId)
        {
            LeaderboardCode = leaderboardCode;
            UserId = userId;
        }
    }

    // AdminUserRankingsResetRequest — Deletes a user's ranking from a leaderboard
    // DELETE /leaderboard/v3/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/{userId}
    public class AdminUserRankingsResetRequest
    {
        // Required
        public string LeaderboardCode { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserRankingsResetRequest(string leaderboardCode, string userId)
        {
            LeaderboardCode = leaderboardCode;
            UserId = userId;
        }
    }

    // AdminUserRankingsResetAllRequest — Deletes a user's rankings across all leaderboards
    // DELETE /leaderboard/v3/admin/namespaces/{namespace}/users/{userId}
    public class AdminUserRankingsResetAllRequest
    {
        // Required
        public string UserId { get; }
        public List<string> LeaderboardCode { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserRankingsResetAllRequest(string userId, List<string> leaderboardCode)
        {
            UserId = userId;
            LeaderboardCode = leaderboardCode;
        }
    }

    // AdminUserRankingsListAllRequest — Retrieves a user's rankings across leaderboards
    // GET /leaderboard/v3/admin/namespaces/{namespace}/users/{userId}/leaderboards
    public class AdminUserRankingsListAllRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public long? PreviousVersion { get; set; }

        public AdminUserRankingsListAllRequest(string userId)
        {
            UserId = userId;
        }
    }


    // AdminUserRankingsResource — admin-scoped user-rankings operations.
    public class AdminUserRankingsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminUserRankingsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves a user's ranking in a leaderboard</summary>
        /// <remarks>
        /// <para>Returns the user's current rank, score, and position within the specified leaderboard.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:LEADERBOARD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>previousVersion: Version of leaderboard data to retrieve. When greater than 0, returns historical data that many versions back (for example, `1` returns the previous version). Currently supports up to 1 previous version. Defaults to `0` for the active leaderboard.</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use ListAsync() instead. This is API v1, an older version kept for compatibility.")]
        // ListV1 — Retrieves a user's ranking in a leaderboard
        // GET /leaderboard/v1/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/{userId}
        public async Task<LeaderboardModels.ModelsUserRankingResponseV1> ListV1Async(
            AdminUserRankingsListV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/leaderboard/v1/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/{userId}")
                .WithPathParam("leaderboardCode", req.LeaderboardCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("previousVersion", req.PreviousVersion?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LeaderboardModels.ModelsUserRankingResponseV1>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a user's point total in a leaderboard</summary>
        /// <remarks>
        /// <para>Updates a user's point total in a leaderboard. Intended for test utility use only.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEADERBOARD [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // UpdatePoints — Updates a user's point total in a leaderboard
        // PUT /leaderboard/v1/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/{userId}
        public async Task<LeaderboardModels.ModelsUpdateUserPointAdminV1Response> UpdatePointsAsync(
            AdminUserRankingsUpdatePointsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/leaderboard/v1/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/{userId}")
                .WithPathParam("leaderboardCode", req.LeaderboardCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LeaderboardModels.ModelsUpdateUserPointAdminV1Response>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a user's ranking from a leaderboard</summary>
        /// <remarks>
        /// <para>Removes a user's ranking entry from the specified leaderboard. Returns 204 regardless of whether the user had an existing entry.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEADERBOARD:USER [DELETE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use ResetAsync() instead. This is API v1, an older version kept for compatibility.")]
        // ResetV1 — Deletes a user's ranking from a leaderboard
        // DELETE /leaderboard/v1/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/{userId}
        public async Task ResetV1Async(
            AdminUserRankingsResetV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/leaderboard/v1/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/{userId}")
                .WithPathParam("leaderboardCode", req.LeaderboardCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Deletes a user's rankings across all leaderboards</summary>
        /// <remarks>
        /// <para>Removes the specified user's ranking entries from all leaderboards in the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEADERBOARD:USER [DELETE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use ResetAllAsync() instead. This is API v1, an older version kept for compatibility.")]
        // ResetAllV1 — Deletes a user's rankings across all leaderboards
        // DELETE /leaderboard/v1/admin/namespaces/{namespace}/users/{userId}
        public async Task ResetAllV1Async(
            AdminUserRankingsResetAllV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/leaderboard/v1/admin/namespaces/{namespace}/users/{userId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParam("leaderboardCode", req.LeaderboardCode.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves a user's rankings across leaderboards</summary>
        /// <remarks>
        /// <para>Retrieves a user's rankings across all leaderboards in the namespace. Use `limit` and `offset` to paginate results.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:LEADERBOARD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>previousVersion: Version of leaderboard data to retrieve. When greater than 0, returns historical data that many versions back. Currently supports up to 1 previous version. Defaults to `0` for the active leaderboard.</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use ListAllAsync() instead. This is API v1, an older version kept for compatibility.")]
        // ListAllV1 — Retrieves a user's rankings across leaderboards
        // GET /leaderboard/v1/admin/namespaces/{namespace}/users/{userId}/leaderboards
        public async Task<LeaderboardModels.ModelsGetAllUserLeaderboardsRespV1> ListAllV1Async(
            AdminUserRankingsListAllV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/leaderboard/v1/admin/namespaces/{namespace}/users/{userId}/leaderboards")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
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

            return JsonConvert.DeserializeObject<LeaderboardModels.ModelsGetAllUserLeaderboardsRespV1>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a user's ranking for a leaderboard cycle</summary>
        /// <remarks>
        /// <para>Removes a user's ranking entry from the specified leaderboard cycle. Returns 204 regardless of whether the user had an existing entry.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEADERBOARD:USER [DELETE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>cycleId: human readable unique code to identify cycles.</description></item>
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // ResetCycle — Deletes a user's ranking for a leaderboard cycle
        // DELETE /leaderboard/v3/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/cycles/{cycleId}/users/{userId}
        public async Task ResetCycleAsync(
            AdminUserRankingsResetCycleRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/leaderboard/v3/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/cycles/{cycleId}/users/{userId}")
                .WithPathParam("cycleId", req.CycleId)
                .WithPathParam("leaderboardCode", req.LeaderboardCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves a user's ranking in a leaderboard</summary>
        /// <remarks>
        /// <para>Returns the user's current rank, score, and position within the specified leaderboard.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:LEADERBOARD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>previousVersion: Version of leaderboard data to retrieve. When greater than 0, returns historical data that many versions back (for example, `1` returns the previous version). Currently supports up to 1 previous version. Defaults to `0` for the active leaderboard.</description></item>
        /// </list>
        /// </remarks>
        // List — Retrieves a user's ranking in a leaderboard
        // GET /leaderboard/v3/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/{userId}
        public async Task<LeaderboardModels.ModelsUserRankingResponse> ListAsync(
            AdminUserRankingsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/leaderboard/v3/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/{userId}")
                .WithPathParam("leaderboardCode", req.LeaderboardCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("previousVersion", req.PreviousVersion?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LeaderboardModels.ModelsUserRankingResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a user's ranking from a leaderboard</summary>
        /// <remarks>
        /// <para>Removes a user's ranking entry from the specified leaderboard. Returns 204 regardless of whether the user had an existing entry.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEADERBOARD:USER [DELETE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Reset — Deletes a user's ranking from a leaderboard
        // DELETE /leaderboard/v3/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/{userId}
        public async Task ResetAsync(
            AdminUserRankingsResetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/leaderboard/v3/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/{userId}")
                .WithPathParam("leaderboardCode", req.LeaderboardCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Deletes a user's rankings across all leaderboards</summary>
        /// <remarks>
        /// <para>Removes the specified user's ranking entries from all leaderboards in the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEADERBOARD:USER [DELETE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// </list>
        /// </remarks>
        // ResetAll — Deletes a user's rankings across all leaderboards
        // DELETE /leaderboard/v3/admin/namespaces/{namespace}/users/{userId}
        public async Task ResetAllAsync(
            AdminUserRankingsResetAllRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/leaderboard/v3/admin/namespaces/{namespace}/users/{userId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParam("leaderboardCode", req.LeaderboardCode.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves a user's rankings across leaderboards</summary>
        /// <remarks>
        /// <para>Retrieves a user's rankings across all leaderboards in the namespace. Use `limit` and `offset` to paginate results.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:LEADERBOARD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>previousVersion: Version of leaderboard data to retrieve. When greater than 0, returns historical data that many versions back (for example, `1` returns the previous version). Currently supports up to 1 previous version. Defaults to `0` for the active leaderboard.</description></item>
        /// </list>
        /// </remarks>
        // ListAll — Retrieves a user's rankings across leaderboards
        // GET /leaderboard/v3/admin/namespaces/{namespace}/users/{userId}/leaderboards
        public async Task<LeaderboardModels.ModelsGetAllUserLeaderboardsResp> ListAllAsync(
            AdminUserRankingsListAllRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/leaderboard/v3/admin/namespaces/{namespace}/users/{userId}/leaderboards")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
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

            return JsonConvert.DeserializeObject<LeaderboardModels.ModelsGetAllUserLeaderboardsResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}