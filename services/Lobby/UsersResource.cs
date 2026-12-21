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
using LobbyModels = AccelByte.SDK.Services.Lobby.Models;

namespace AccelByte.SDK.Services.Lobby
{




    // UsersBlockRequest — Blocks a player by user ID
    // POST /lobby/v1/public/player/namespaces/{namespace}/users/me/block
    public class UsersBlockRequest
    {
        // Required
        public LobbyModels.ModelsBlockPlayerRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersBlockRequest(LobbyModels.ModelsBlockPlayerRequest body)
        {
            Body = body;
        }
    }

    // UsersListBlockedRequest — Lists players blocked by the current user
    // GET /lobby/v1/public/player/namespaces/{namespace}/users/me/blocked
    public class UsersListBlockedRequest
    {
        // Optional
        public string Namespace { get; set; }

        public UsersListBlockedRequest()
        {
        }
    }

    // UsersListBlockedByRequest — Lists players who have blocked the current user
    // GET /lobby/v1/public/player/namespaces/{namespace}/users/me/blocked-by
    public class UsersListBlockedByRequest
    {
        // Optional
        public string Namespace { get; set; }

        public UsersListBlockedByRequest()
        {
        }
    }

    // UsersUnblockRequest — Removes the block on a player by user ID
    // POST /lobby/v1/public/player/namespaces/{namespace}/users/me/unblock
    public class UsersUnblockRequest
    {
        // Required
        public LobbyModels.ModelsUnblockPlayerRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersUnblockRequest(LobbyModels.ModelsUnblockPlayerRequest body)
        {
            Body = body;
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

        /// <summary>Blocks a player by user ID</summary>
        /// <remarks>
        /// <para>Required valid user authorization</para>
        /// <para>add blocked players in a namespace based on user id</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Block — Blocks a player by user ID
        // POST /lobby/v1/public/player/namespaces/{namespace}/users/me/block
        public async Task BlockAsync(
            UsersBlockRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/lobby/v1/public/player/namespaces/{namespace}/users/me/block")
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

        /// <summary>Lists players blocked by the current user</summary>
        /// <remarks>
        /// <para>Lists players blocked by the current user in the namespace.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ListBlocked — Lists players blocked by the current user
        // GET /lobby/v1/public/player/namespaces/{namespace}/users/me/blocked
        public async Task<LobbyModels.ModelsGetAllPlayerBlockedUsersResponse> ListBlockedAsync(
            UsersListBlockedRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/lobby/v1/public/player/namespaces/{namespace}/users/me/blocked")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LobbyModels.ModelsGetAllPlayerBlockedUsersResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists players who have blocked the current user</summary>
        /// <remarks>
        /// <para>Lists players who have blocked the current user in the namespace.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ListBlockedBy — Lists players who have blocked the current user
        // GET /lobby/v1/public/player/namespaces/{namespace}/users/me/blocked-by
        public async Task<LobbyModels.ModelsGetAllPlayerBlockedByUsersResponse> ListBlockedByAsync(
            UsersListBlockedByRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/lobby/v1/public/player/namespaces/{namespace}/users/me/blocked-by")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LobbyModels.ModelsGetAllPlayerBlockedByUsersResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Removes the block on a player by user ID</summary>
        /// <remarks>
        /// <para>Required valid user authorization</para>
        /// <para>unblock player in a namespace based on user id</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Unblock — Removes the block on a player by user ID
        // POST /lobby/v1/public/player/namespaces/{namespace}/users/me/unblock
        public async Task UnblockAsync(
            UsersUnblockRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/lobby/v1/public/player/namespaces/{namespace}/users/me/unblock")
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

    }

    // AdminUsersGetCcuRequest — Retrieves the number of players currently connected to the lobby
    // GET /lobby/v1/admin/player/namespaces/{namespace}/ccu
    public class AdminUsersGetCcuRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminUsersGetCcuRequest()
        {
        }
    }

    // AdminUsersBulkGetBlockedRequest — Retrieves blocked players for a list of users
    // POST /lobby/v1/admin/player/namespaces/{namespace}/users/bulk/blocked
    public class AdminUsersBulkGetBlockedRequest
    {
        // Required
        public LobbyModels.ModelsGetBulkAllPlayerBlockedUsersRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersBulkGetBlockedRequest(LobbyModels.ModelsGetBulkAllPlayerBlockedUsersRequest body)
        {
            Body = body;
        }
    }

    // AdminUsersListBlockedRequest — Retrieves blocked players for a specified user
    // GET /lobby/v1/admin/player/namespaces/{namespace}/users/{userId}/blocked
    public class AdminUsersListBlockedRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersListBlockedRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminUsersListBlockedByRequest — Retrieves players who have blocked a specified user
    // GET /lobby/v1/admin/player/namespaces/{namespace}/users/{userId}/blocked-by
    public class AdminUsersListBlockedByRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersListBlockedByRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminUsersBulkBlockRequest — Blocks players in bulk for a specified user
    // POST /lobby/v1/admin/player/namespaces/{namespace}/users/{userId}/bulk/block
    public class AdminUsersBulkBlockRequest
    {
        // Required
        public string UserId { get; }
        public LobbyModels.ModelsListBlockedPlayerRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersBulkBlockRequest(string userId, LobbyModels.ModelsListBlockedPlayerRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminUsersBulkUnblockRequest — Removes blocked players in bulk for a specified user
    // DELETE /lobby/v1/admin/player/namespaces/{namespace}/users/{userId}/bulk/unblock
    public class AdminUsersBulkUnblockRequest
    {
        // Required
        public string UserId { get; }
        public LobbyModels.ModelsListUnblockPlayerRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersBulkUnblockRequest(string userId, LobbyModels.ModelsListUnblockPlayerRequest body)
        {
            UserId = userId;
            Body = body;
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

        /// <summary>Retrieves the number of players currently connected to the lobby</summary>
        /// <remarks>
        /// <para>Get the number of players connected to the Lobby in the given namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LOBBY:CCU [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetCcu — Retrieves the number of players currently connected to the lobby
        // GET /lobby/v1/admin/player/namespaces/{namespace}/ccu
        public async Task<LobbyModels.ModelsGetLobbyCcuResponse> GetCcuAsync(
            AdminUsersGetCcuRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/lobby/v1/admin/player/namespaces/{namespace}/ccu")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LobbyModels.ModelsGetLobbyCcuResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves blocked players for a list of users</summary>
        /// <remarks>
        /// <para>Get blocked players data by bulk user ids in a namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:PLAYER:BLOCK [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkGetBlocked — Retrieves blocked players for a list of users
        // POST /lobby/v1/admin/player/namespaces/{namespace}/users/bulk/blocked
        public async Task<LobbyModels.ModelsGetBulkAllPlayerBlockedUsersResponse> BulkGetBlockedAsync(
            AdminUsersBulkGetBlockedRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/lobby/v1/admin/player/namespaces/{namespace}/users/bulk/blocked")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LobbyModels.ModelsGetBulkAllPlayerBlockedUsersResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves blocked players for a specified user</summary>
        /// <remarks>
        /// <para>Get blocked players data by user id in a namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:PLAYER:BLOCK [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // ListBlocked — Retrieves blocked players for a specified user
        // GET /lobby/v1/admin/player/namespaces/{namespace}/users/{userId}/blocked
        public async Task<LobbyModels.ModelsGetAllPlayerBlockedUsersResponse> ListBlockedAsync(
            AdminUsersListBlockedRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/lobby/v1/admin/player/namespaces/{namespace}/users/{userId}/blocked")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LobbyModels.ModelsGetAllPlayerBlockedUsersResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves players who have blocked a specified user</summary>
        /// <remarks>
        /// <para>Load get players who blocked this player in a namespace based on user id</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:PLAYER:BLOCK [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // ListBlockedBy — Retrieves players who have blocked a specified user
        // GET /lobby/v1/admin/player/namespaces/{namespace}/users/{userId}/blocked-by
        public async Task<LobbyModels.ModelsGetAllPlayerBlockedByUsersResponse> ListBlockedByAsync(
            AdminUsersListBlockedByRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/lobby/v1/admin/player/namespaces/{namespace}/users/{userId}/blocked-by")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LobbyModels.ModelsGetAllPlayerBlockedByUsersResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Blocks players in bulk for a specified user</summary>
        /// <remarks>
        /// <para>Bulk block player in a namespace by list of user id</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:PLAYER:BLOCK [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // BulkBlock — Blocks players in bulk for a specified user
        // POST /lobby/v1/admin/player/namespaces/{namespace}/users/{userId}/bulk/block
        public async Task BulkBlockAsync(
            AdminUsersBulkBlockRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/lobby/v1/admin/player/namespaces/{namespace}/users/{userId}/bulk/block")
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

        /// <summary>Removes blocked players in bulk for a specified user</summary>
        /// <remarks>
        /// <para>Bulk unblock player in a namespace by list of user id</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:PLAYER:BLOCK [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // BulkUnblock — Removes blocked players in bulk for a specified user
        // DELETE /lobby/v1/admin/player/namespaces/{namespace}/users/{userId}/bulk/unblock
        public async Task BulkUnblockAsync(
            AdminUsersBulkUnblockRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/lobby/v1/admin/player/namespaces/{namespace}/users/{userId}/bulk/unblock")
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