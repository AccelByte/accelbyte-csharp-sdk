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
using SessionModels = AccelByte.SDK.Services.Session.Models;

namespace AccelByte.SDK.Services.Session
{




    // RecentUsersGetRequest — Retrieves a list of the user's recent players
    // GET /session/v1/public/namespaces/{namespace}/recent-player
    public class RecentUsersGetRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }

        public RecentUsersGetRequest()
        {
        }
    }

    // RecentUsersGetTeamRequest — Retrieves a list of the user's recent players from the same team
    // GET /session/v1/public/namespaces/{namespace}/recent-team-player
    public class RecentUsersGetTeamRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }

        public RecentUsersGetTeamRequest()
        {
        }
    }


    // RecentUsersResource — public-scoped recent-users operations.
    public class RecentUsersResource
    {
        private readonly IAccelByteInstance _sdk;

        public RecentUsersResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves a list of the user's recent players</summary>
        /// <remarks>
        /// <para>Query user's recent player.</para>
        /// <para>Please set the environment variable "RECENT_PLAYER_ENABLED" to "TRUE" to enable this feature.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:PLAYER [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a list of the user's recent players
        // GET /session/v1/public/namespaces/{namespace}/recent-player
        public async Task<SessionModels.ModelsRecentPlayerQueryResponse> GetAsync(
            RecentUsersGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/recent-player")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ModelsRecentPlayerQueryResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a list of the user's recent players from the same team</summary>
        /// <remarks>
        /// <para>Query user's recent player who were on the same team.</para>
        /// <para>Please set the environment variable "RECENT_TEAM_PLAYER_ENABLED" to "TRUE" to enable this feature.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:PLAYER [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// </list>
        /// </remarks>
        // GetTeam — Retrieves a list of the user's recent players from the same team
        // GET /session/v1/public/namespaces/{namespace}/recent-team-player
        public async Task<SessionModels.ModelsRecentPlayerQueryResponse> GetTeamAsync(
            RecentUsersGetTeamRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/recent-team-player")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ModelsRecentPlayerQueryResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminRecentUsersGetRequest — Queries recent players for a given user
    // GET /session/v1/admin/namespaces/{namespace}/recent-player
    public class AdminRecentUsersGetRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public string UserId { get; set; }

        public AdminRecentUsersGetRequest()
        {
        }
    }

    // AdminRecentUsersGetTeamRequest — Queries recent team players for a given user
    // GET /session/v1/admin/namespaces/{namespace}/recent-team-player
    public class AdminRecentUsersGetTeamRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public string UserId { get; set; }

        public AdminRecentUsersGetTeamRequest()
        {
        }
    }


    // AdminRecentUsersResource — admin-scoped recent-users operations.
    public class AdminRecentUsersResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminRecentUsersResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Queries recent players for a given user</summary>
        /// <remarks>
        /// <para>Query recent player with given user id.</para>
        /// <para>If user id parameter is empty:</para>
        /// <para>1. Using User Token : The service reads the user ID from the token</para>
        /// <para>2. Using client token : the service returns an error</para>
        /// <para>Please set the environment variable RECENT_PLAYER_ENABLED to TRUE to use this feature.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:PLAYER:{userId} [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Get — Queries recent players for a given user
        // GET /session/v1/admin/namespaces/{namespace}/recent-player
        public async Task<SessionModels.ModelsRecentPlayerQueryResponse> GetAsync(
            AdminRecentUsersGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/session/v1/admin/namespaces/{namespace}/recent-player")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("userId", req.UserId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ModelsRecentPlayerQueryResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Queries recent team players for a given user</summary>
        /// <remarks>
        /// <para>Query recent player who were on the same team with given user id.</para>
        /// <para>If user id parameter is empty:</para>
        /// <para>1. Using User Token : The service reads the user ID from the token</para>
        /// <para>2. Using client token : the service returns an error</para>
        /// <para>Please set the environment variable RECENT_TEAM_PLAYER_ENABLED to TRUE to use this feature.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:PLAYER:{userId} [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GetTeam — Queries recent team players for a given user
        // GET /session/v1/admin/namespaces/{namespace}/recent-team-player
        public async Task<SessionModels.ModelsRecentPlayerQueryResponse> GetTeamAsync(
            AdminRecentUsersGetTeamRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/session/v1/admin/namespaces/{namespace}/recent-team-player")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("userId", req.UserId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ModelsRecentPlayerQueryResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}