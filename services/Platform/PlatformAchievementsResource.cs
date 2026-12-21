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
using PlatformModels = AccelByte.SDK.Services.Platform.Models;

namespace AccelByte.SDK.Services.Platform
{





    // AdminPlatformAchievementsGetSteamRequest — Unlocks a Steam achievement for a user
    // PUT /platform/admin/namespaces/{namespace}/users/{userId}/achievement/steam
    public class AdminPlatformAchievementsGetSteamRequest
    {
        // Required
        public string UserId { get; }
        public PlatformModels.SteamAchievementUpdateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPlatformAchievementsGetSteamRequest(string userId, PlatformModels.SteamAchievementUpdateRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminPlatformAchievementsGetXboxRequest — Retrieves Xbox Live achievements for a user
    // GET /platform/admin/namespaces/{namespace}/users/{userId}/achievement/xbl
    public class AdminPlatformAchievementsGetXboxRequest
    {
        // Required
        public string UserId { get; }
        public string XboxUserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPlatformAchievementsGetXboxRequest(string userId, string xboxUserId)
        {
            UserId = userId;
            XboxUserId = xboxUserId;
        }
    }

    // AdminPlatformAchievementsUpdateXboxRequest — Updates Xbox Live achievements for a user
    // PUT /platform/admin/namespaces/{namespace}/users/{userId}/achievement/xbl
    public class AdminPlatformAchievementsUpdateXboxRequest
    {
        // Required
        public string UserId { get; }
        public PlatformModels.XblAchievementUpdateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPlatformAchievementsUpdateXboxRequest(string userId, PlatformModels.XblAchievementUpdateRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }


    // AdminPlatformAchievementsResource — admin-scoped platform-achievements operations.
    public class AdminPlatformAchievementsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminPlatformAchievementsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Unlocks a Steam achievement for a user</summary>
        /// <remarks>
        /// <para>Unlocks a Steam achievement for the specified user.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:ACHIEVEMENT[UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GetSteam — Unlocks a Steam achievement for a user
        // PUT /platform/admin/namespaces/{namespace}/users/{userId}/achievement/steam
        public async Task GetSteamAsync(
            AdminPlatformAchievementsGetSteamRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/achievement/steam")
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

            
        }

        /// <summary>Retrieves Xbox Live achievements for a user</summary>
        /// <remarks>
        /// <para>Retrieves Xbox Live achievements for the specified user. For test use only.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:ACHIEVEMENT[READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>xboxUserId: Xbox Live user identifier.</description></item>
        /// </list>
        /// </remarks>
        // GetXbox — Retrieves Xbox Live achievements for a user
        // GET /platform/admin/namespaces/{namespace}/users/{userId}/achievement/xbl
        public async Task<PlatformModels.XblUserAchievements> GetXboxAsync(
            AdminPlatformAchievementsGetXboxRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/achievement/xbl")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParam("xboxUserId", req.XboxUserId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.XblUserAchievements>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates Xbox Live achievements for a user</summary>
        /// <remarks>
        /// <para>Updates Xbox Live achievements for the specified user.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:ACHIEVEMENT[UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // UpdateXbox — Updates Xbox Live achievements for a user
        // PUT /platform/admin/namespaces/{namespace}/users/{userId}/achievement/xbl
        public async Task UpdateXboxAsync(
            AdminPlatformAchievementsUpdateXboxRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/achievement/xbl")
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

            
        }

    }
}