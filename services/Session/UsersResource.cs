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




    // UsersBulkGetPlatformsRequest — Retrieves the current platform for a list of players
    // POST /session/v1/public/namespaces/{namespace}/users/bulk/platform
    public class UsersBulkGetPlatformsRequest
    {
        // Required
        public SessionModels.ApimodelsPlayersCurrentPlatformRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersBulkGetPlatformsRequest(SessionModels.ApimodelsPlayersCurrentPlatformRequest body)
        {
            Body = body;
        }
    }

    // UsersListMyAttributesRequest — Retrieves the current user's player attributes
    // GET /session/v1/public/namespaces/{namespace}/users/me/attributes
    public class UsersListMyAttributesRequest
    {
        // Optional
        public string Namespace { get; set; }

        public UsersListMyAttributesRequest()
        {
        }
    }

    // UsersCreateMyAttributesRequest — Saves the current user's player attributes
    // POST /session/v1/public/namespaces/{namespace}/users/me/attributes
    public class UsersCreateMyAttributesRequest
    {
        // Required
        public SessionModels.ApimodelsPlayerAttributesRequestBody Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersCreateMyAttributesRequest(SessionModels.ApimodelsPlayerAttributesRequestBody body)
        {
            Body = body;
        }
    }

    // UsersDeleteAttributesRequest — Removes the current user's player attributes
    // DELETE /session/v1/public/namespaces/{namespace}/users/me/attributes
    public class UsersDeleteAttributesRequest
    {
        // Optional
        public string Namespace { get; set; }

        public UsersDeleteAttributesRequest()
        {
        }
    }


    // UsersResource — public-scoped users operations.
    public class UsersResource
    {
        private readonly IAccelByteInstance _sdk;

        public UsersResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves the current platform for a list of players</summary>
        /// <remarks>
        /// <para>Get bulk players current platform.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:PLAYER [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkGetPlatforms — Retrieves the current platform for a list of players
        // POST /session/v1/public/namespaces/{namespace}/users/bulk/platform
        public async Task<SessionModels.ApimodelsPlayersCurrentPlatformResponse> BulkGetPlatformsAsync(
            UsersBulkGetPlatformsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/users/bulk/platform")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsPlayersCurrentPlatformResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves the current user's player attributes</summary>
        /// <remarks>
        /// <para>Get player attributes.</para>
        /// <para>Field descriptions:</para>
        /// <para>- userID : user who owns the attributes.</para>
        /// <para>- crossplayEnabled : set to true if the player wants to enable crossplay to their session (default: false).</para>
        /// <para>- platforms : list of the player's 3rd party platform account information.</para>
        /// <para>- name : platform name. supported platforms: STEAM, XBOX, PSN</para>
        /// <para>- userID : platform userID</para>
        /// <para>- data : other data that the player wants to store.</para>
        /// <para>- PSN_PUSH_CONTEXT_ID: if provided, session will refer to this when performing session sync with PSN, otherwise will populate from session attributes</para>
        /// <para>- currentPlatform : latest user game platform.</para>
        /// <para>- roles : user role for matchmaking role base support.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:PLAYER [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ListMyAttributes — Retrieves the current user's player attributes
        // GET /session/v1/public/namespaces/{namespace}/users/me/attributes
        public async Task<SessionModels.ApimodelsPlayerAttributesResponseBody> ListMyAttributesAsync(
            UsersListMyAttributesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/users/me/attributes")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsPlayerAttributesResponseBody>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Saves the current user's player attributes</summary>
        /// <remarks>
        /// <para>Behaves to upsert player's attributes.</para>
        /// <para>Field descriptions:</para>
        /// <para>- userID : user who owns the attributes.</para>
        /// <para>- crossplayEnabled : set to true if the player wants to enable crossplay to their session (default: false).</para>
        /// <para>- platforms : list of the player's 3rd party platform account information.</para>
        /// <para>- name : platform name. supported platforms: STEAM, XBOX, PSN</para>
        /// <para>- userID : platform userID</para>
        /// <para>- data : other data that the player wants to store.</para>
        /// <para>- PSN_PUSH_CONTEXT_ID: if provided, session will refer to this when performing session sync with PSN, otherwise will populate from session attributes</para>
        /// <para>- currentPlatform : latest user game platform.</para>
        /// <para>- roles : user role for matchmaking role base support.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:PLAYER [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // CreateMyAttributes — Saves the current user's player attributes
        // POST /session/v1/public/namespaces/{namespace}/users/me/attributes
        public async Task<SessionModels.ApimodelsPlayerAttributesResponseBody> CreateMyAttributesAsync(
            UsersCreateMyAttributesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/users/me/attributes")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsPlayerAttributesResponseBody>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Removes the current user's player attributes</summary>
        /// <remarks>
        /// <para>Removes all player attributes for the current user, resetting them to defaults.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:PLAYER [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // DeleteAttributes — Removes the current user's player attributes
        // DELETE /session/v1/public/namespaces/{namespace}/users/me/attributes
        public async Task DeleteAttributesAsync(
            UsersDeleteAttributesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/users/me/attributes")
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

    // AdminUsersBulkGetAttributesRequest — Retrieves player attributes for a list of users
    // GET /session/v1/admin/namespaces/{namespace}/users/attributes
    public class AdminUsersBulkGetAttributesRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string Users { get; set; }

        public AdminUsersBulkGetAttributesRequest()
        {
        }
    }

    // AdminUsersListAttributesRequest — Retrieves player attributes for a user
    // GET /session/v1/admin/namespaces/{namespace}/users/{userId}/attributes
    public class AdminUsersListAttributesRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersListAttributesRequest(string userId)
        {
            UserId = userId;
        }
    }


    // AdminUsersResource — admin-scoped users operations.
    public class AdminUsersResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminUsersResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves player attributes for a list of users</summary>
        /// <remarks>
        /// <para>Admin get attributes of players.</para>
        /// <para>Field descriptions:</para>
        /// <para>- userID : user who owns the attributes.</para>
        /// <para>- crossplayEnabled : set to true if the player wants to enable crossplay to their session (default: false).</para>
        /// <para>- platforms : list of the player's 3rd party platform account information.</para>
        /// <para>- name : platform name. supported platforms: STEAM, XBOX, PSN</para>
        /// <para>- userID : platform userID</para>
        /// <para>- data : other data that the player wants to store.</para>
        /// <para>- PSN_PUSH_CONTEXT_ID: if provided, session will refer to this when performing session sync with PSN, otherwise will populate from session attributes, otherwise will populate from session attributes</para>
        /// <para>- currentPlatform : latest user game platform.</para>
        /// <para>- roles : user role for matchmaking role base support.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:PLAYER:{userId} [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>users: Comma-separated userIDs</description></item>
        /// </list>
        /// </remarks>
        // BulkGetAttributes — Retrieves player attributes for a list of users
        // GET /session/v1/admin/namespaces/{namespace}/users/attributes
        public async Task<List<SessionModels.ApimodelsPlayerAttributesResponseBody>> BulkGetAttributesAsync(
            AdminUsersBulkGetAttributesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/session/v1/admin/namespaces/{namespace}/users/attributes")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("users", req.Users)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<SessionModels.ApimodelsPlayerAttributesResponseBody>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves player attributes for a user</summary>
        /// <remarks>
        /// <para>Admin get attributes of a player.</para>
        /// <para>Field descriptions:</para>
        /// <para>- userID : user who owns the attributes.</para>
        /// <para>- crossplayEnabled : set to true if the player wants to enable crossplay to their session (default: false).</para>
        /// <para>- platforms : list of the player's 3rd party platform account information.</para>
        /// <para>- name : platform name. supported platforms: STEAM, XBOX, PSN</para>
        /// <para>- userID : platform userID</para>
        /// <para>- data : other data that the player wants to store.</para>
        /// <para>- PSN_PUSH_CONTEXT_ID: if provided, session will refer to this when performing session sync with PSN, otherwise will populate from session attributes</para>
        /// <para>- currentPlatform : latest user game platform.</para>
        /// <para>- roles : user role for matchmaking role base support.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:PLAYER:{userId} [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // ListAttributes — Retrieves player attributes for a user
        // GET /session/v1/admin/namespaces/{namespace}/users/{userId}/attributes
        public async Task<SessionModels.ApimodelsPlayerAttributesResponseBody> ListAttributesAsync(
            AdminUsersListAttributesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/session/v1/admin/namespaces/{namespace}/users/{userId}/attributes")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsPlayerAttributesResponseBody>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}