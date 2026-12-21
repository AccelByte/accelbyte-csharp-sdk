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





    // AdminVisibilityListHiddenV2Request — Retrieves hidden users on a leaderboard
    // GET /leaderboard/v2/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/hidden
    public class AdminVisibilityListHiddenV2Request
    {
        // Required
        public string LeaderboardCode { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminVisibilityListHiddenV2Request(string leaderboardCode)
        {
            LeaderboardCode = leaderboardCode;
        }
    }

    // AdminVisibilityGetUserStatusV2Request — Retrieves a user's visibility status on a leaderboard
    // GET /leaderboard/v2/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/{userId}/visibility
    public class AdminVisibilityGetUserStatusV2Request
    {
        // Required
        public string LeaderboardCode { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminVisibilityGetUserStatusV2Request(string leaderboardCode, string userId)
        {
            LeaderboardCode = leaderboardCode;
            UserId = userId;
        }
    }

    // AdminVisibilitySetUserStatusV2Request — Sets a user's visibility status on a specific leaderboard
    // PUT /leaderboard/v2/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/{userId}/visibility
    public class AdminVisibilitySetUserStatusV2Request
    {
        // Required
        public string LeaderboardCode { get; }
        public string UserId { get; }
        public LeaderboardModels.ModelsSetUserVisibilityRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminVisibilitySetUserStatusV2Request(string leaderboardCode, string userId, LeaderboardModels.ModelsSetUserVisibilityRequest body)
        {
            LeaderboardCode = leaderboardCode;
            UserId = userId;
            Body = body;
        }
    }

    // AdminVisibilitySetUserStatusAllV2Request — Sets a user's visibility status across all leaderboards
    // PUT /leaderboard/v2/admin/namespaces/{namespace}/users/{userId}/visibility
    public class AdminVisibilitySetUserStatusAllV2Request
    {
        // Required
        public string UserId { get; }
        public LeaderboardModels.ModelsSetUserVisibilityRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminVisibilitySetUserStatusAllV2Request(string userId, LeaderboardModels.ModelsSetUserVisibilityRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminVisibilityListHiddenRequest — Retrieves hidden users on a leaderboard
    // GET /leaderboard/v3/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/hidden
    public class AdminVisibilityListHiddenRequest
    {
        // Required
        public string LeaderboardCode { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminVisibilityListHiddenRequest(string leaderboardCode)
        {
            LeaderboardCode = leaderboardCode;
        }
    }

    // AdminVisibilityGetUserStatusRequest — Retrieves a user's visibility status on a leaderboard
    // GET /leaderboard/v3/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/{userId}/visibility
    public class AdminVisibilityGetUserStatusRequest
    {
        // Required
        public string LeaderboardCode { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminVisibilityGetUserStatusRequest(string leaderboardCode, string userId)
        {
            LeaderboardCode = leaderboardCode;
            UserId = userId;
        }
    }

    // AdminVisibilitySetUserStatusRequest — Sets a user's visibility status on a specific leaderboard
    // PUT /leaderboard/v3/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/{userId}/visibility
    public class AdminVisibilitySetUserStatusRequest
    {
        // Required
        public string LeaderboardCode { get; }
        public string UserId { get; }
        public LeaderboardModels.ModelsSetUserVisibilityRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminVisibilitySetUserStatusRequest(string leaderboardCode, string userId, LeaderboardModels.ModelsSetUserVisibilityRequest body)
        {
            LeaderboardCode = leaderboardCode;
            UserId = userId;
            Body = body;
        }
    }

    // AdminVisibilitySetUserStatusAllRequest — Sets a user's visibility status across all leaderboards
    // PUT /leaderboard/v3/admin/namespaces/{namespace}/users/{userId}/visibility
    public class AdminVisibilitySetUserStatusAllRequest
    {
        // Required
        public string UserId { get; }
        public LeaderboardModels.ModelsSetUserVisibilityRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminVisibilitySetUserStatusAllRequest(string userId, LeaderboardModels.ModelsSetUserVisibilityRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }


    // AdminVisibilityResource — admin-scoped visibility operations.
    public class AdminVisibilityResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminVisibilityResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves hidden users on a leaderboard</summary>
        /// <remarks>
        /// <para>Retrieves users with hidden entries on the specified leaderboard. Use `limit` and `offset` to paginate results.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:LEADERBOARD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use ListHiddenAsync() instead. This is API v2, an older version kept for compatibility.")]
        // ListHiddenV2 — Retrieves hidden users on a leaderboard
        // GET /leaderboard/v2/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/hidden
        public async Task<LeaderboardModels.ModelsGetHiddenUserResponse> ListHiddenV2Async(
            AdminVisibilityListHiddenV2Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/leaderboard/v2/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/hidden")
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

            return JsonConvert.DeserializeObject<LeaderboardModels.ModelsGetHiddenUserResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a user's visibility status on a leaderboard</summary>
        /// <remarks>
        /// <para>Returns the user's current visibility status on the leaderboard. When visibility is false, the user's entry has the hidden attribute set to true.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:LEADERBOARD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use GetUserStatusAsync() instead. This is API v2, an older version kept for compatibility.")]
        // GetUserStatusV2 — Retrieves a user's visibility status on a leaderboard
        // GET /leaderboard/v2/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/{userId}/visibility
        public async Task<LeaderboardModels.ModelsGetUserVisibilityResponse> GetUserStatusV2Async(
            AdminVisibilityGetUserStatusV2Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/leaderboard/v2/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/{userId}/visibility")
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

            return JsonConvert.DeserializeObject<LeaderboardModels.ModelsGetUserVisibilityResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Sets a user's visibility status on a specific leaderboard</summary>
        /// <remarks>
        /// <para>Sets the user's visibility status on the specified leaderboard. When set to false, the user's entry has the hidden attribute set to true.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:LEADERBOARD [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use SetUserStatusAsync() instead. This is API v2, an older version kept for compatibility.")]
        // SetUserStatusV2 — Sets a user's visibility status on a specific leaderboard
        // PUT /leaderboard/v2/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/{userId}/visibility
        public async Task<LeaderboardModels.ModelsGetUserVisibilityResponse> SetUserStatusV2Async(
            AdminVisibilitySetUserStatusV2Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/leaderboard/v2/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/{userId}/visibility")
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

            return JsonConvert.DeserializeObject<LeaderboardModels.ModelsGetUserVisibilityResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Sets a user's visibility status across all leaderboards</summary>
        /// <remarks>
        /// <para>Sets the user's visibility status across all leaderboards. When set to false, the user's entries have the hidden attribute set to true.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:LEADERBOARD [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use SetUserStatusAllAsync() instead. This is API v2, an older version kept for compatibility.")]
        // SetUserStatusAllV2 — Sets a user's visibility status across all leaderboards
        // PUT /leaderboard/v2/admin/namespaces/{namespace}/users/{userId}/visibility
        public async Task<LeaderboardModels.ModelsGetUserVisibilityResponse> SetUserStatusAllV2Async(
            AdminVisibilitySetUserStatusAllV2Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/leaderboard/v2/admin/namespaces/{namespace}/users/{userId}/visibility")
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

            return JsonConvert.DeserializeObject<LeaderboardModels.ModelsGetUserVisibilityResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves hidden users on a leaderboard</summary>
        /// <remarks>
        /// <para>Retrieves users with hidden entries on the specified leaderboard. Use `limit` and `offset` to paginate results.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:LEADERBOARD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListHidden — Retrieves hidden users on a leaderboard
        // GET /leaderboard/v3/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/hidden
        public async Task<LeaderboardModels.ModelsGetHiddenUserResponse> ListHiddenAsync(
            AdminVisibilityListHiddenRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/leaderboard/v3/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/hidden")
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

            return JsonConvert.DeserializeObject<LeaderboardModels.ModelsGetHiddenUserResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a user's visibility status on a leaderboard</summary>
        /// <remarks>
        /// <para>Returns the user's current visibility status on the leaderboard. When visibility is false, the user's entry has the hidden attribute set to true.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:LEADERBOARD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GetUserStatus — Retrieves a user's visibility status on a leaderboard
        // GET /leaderboard/v3/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/{userId}/visibility
        public async Task<LeaderboardModels.ModelsGetUserVisibilityResponse> GetUserStatusAsync(
            AdminVisibilityGetUserStatusRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/leaderboard/v3/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/{userId}/visibility")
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

            return JsonConvert.DeserializeObject<LeaderboardModels.ModelsGetUserVisibilityResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Sets a user's visibility status on a specific leaderboard</summary>
        /// <remarks>
        /// <para>Sets the user's visibility status on the specified leaderboard. When set to false, the user's entry has the hidden attribute set to true.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:LEADERBOARD [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // SetUserStatus — Sets a user's visibility status on a specific leaderboard
        // PUT /leaderboard/v3/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/{userId}/visibility
        public async Task<LeaderboardModels.ModelsGetUserVisibilityResponse> SetUserStatusAsync(
            AdminVisibilitySetUserStatusRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/leaderboard/v3/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/users/{userId}/visibility")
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

            return JsonConvert.DeserializeObject<LeaderboardModels.ModelsGetUserVisibilityResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Sets a user's visibility status across all leaderboards</summary>
        /// <remarks>
        /// <para>Sets the user's visibility status across all leaderboards. When set to false, the user's entries have the hidden attribute set to true.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:LEADERBOARD [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // SetUserStatusAll — Sets a user's visibility status across all leaderboards
        // PUT /leaderboard/v3/admin/namespaces/{namespace}/users/{userId}/visibility
        public async Task<LeaderboardModels.ModelsGetUserVisibilityResponse> SetUserStatusAllAsync(
            AdminVisibilitySetUserStatusAllRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/leaderboard/v3/admin/namespaces/{namespace}/users/{userId}/visibility")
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

            return JsonConvert.DeserializeObject<LeaderboardModels.ModelsGetUserVisibilityResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}