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




    // FriendsListRequest — Lists friends in the current user's namespace
    // GET /friends/namespaces/{namespace}/me
    public class FriendsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public FriendsListRequest()
        {
        }
    }

    // FriendsListMyIncomingRequestsRequest — Lists incoming friend requests for the current user
    // GET /friends/namespaces/{namespace}/me/incoming
    public class FriendsListMyIncomingRequestsRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public FriendsListMyIncomingRequestsRequest()
        {
        }
    }

    // FriendsListMyIncomingRequestsWithTimeRequest — Lists incoming friend requests with timestamp data for the current user
    // GET /friends/namespaces/{namespace}/me/incoming-time
    public class FriendsListMyIncomingRequestsWithTimeRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public FriendsListMyIncomingRequestsWithTimeRequest()
        {
        }
    }

    // FriendsListMyOutgoingRequestsRequest — Lists outgoing friend requests sent by the current user
    // GET /friends/namespaces/{namespace}/me/outgoing
    public class FriendsListMyOutgoingRequestsRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public FriendsListMyOutgoingRequestsRequest()
        {
        }
    }

    // FriendsListMyOutgoingRequestsWithTimeRequest — Lists outgoing friend requests with timestamp data for the current user
    // GET /friends/namespaces/{namespace}/me/outgoing-time
    public class FriendsListMyOutgoingRequestsWithTimeRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public FriendsListMyOutgoingRequestsWithTimeRequest()
        {
        }
    }

    // FriendsListMyPlatformRequest — Lists friends with linked platform account data for the current user
    // GET /friends/namespaces/{namespace}/me/platforms
    public class FriendsListMyPlatformRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public FriendsListMyPlatformRequest()
        {
        }
    }

    // FriendsSendMyRequestRequest — Sends a friend request to another user
    // POST /friends/namespaces/{namespace}/me/request
    public class FriendsSendMyRequestRequest
    {
        // Required
        public LobbyModels.ModelUserRequestFriendRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public FriendsSendMyRequestRequest(LobbyModels.ModelUserRequestFriendRequest body)
        {
            Body = body;
        }
    }

    // FriendsAcceptRequestRequest — Accepts a pending incoming friend request
    // POST /friends/namespaces/{namespace}/me/request/accept
    public class FriendsAcceptRequestRequest
    {
        // Required
        public LobbyModels.ModelUserAcceptFriendRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public FriendsAcceptRequestRequest(LobbyModels.ModelUserAcceptFriendRequest body)
        {
            Body = body;
        }
    }

    // FriendsCancelRequestRequest — Cancels an outgoing friend request
    // POST /friends/namespaces/{namespace}/me/request/cancel
    public class FriendsCancelRequestRequest
    {
        // Required
        public LobbyModels.ModelUserCancelFriendRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public FriendsCancelRequestRequest(LobbyModels.ModelUserCancelFriendRequest body)
        {
            Body = body;
        }
    }

    // FriendsRejectMyRequestRequest — Rejects an incoming friend request
    // POST /friends/namespaces/{namespace}/me/request/reject
    public class FriendsRejectMyRequestRequest
    {
        // Required
        public LobbyModels.ModelUserRejectFriendRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public FriendsRejectMyRequestRequest(LobbyModels.ModelUserRejectFriendRequest body)
        {
            Body = body;
        }
    }

    // FriendsGetStatusRequest — Retrieves the friendship status with a specified user
    // GET /friends/namespaces/{namespace}/me/status/{friendId}
    public class FriendsGetStatusRequest
    {
        // Required
        public string FriendId { get; }

        // Optional
        public string Namespace { get; set; }

        public FriendsGetStatusRequest(string friendId)
        {
            FriendId = friendId;
        }
    }

    // FriendsUnfriendMyRequest — Removes a user from the current user's friend list
    // POST /friends/namespaces/{namespace}/me/unfriend
    public class FriendsUnfriendMyRequest
    {
        // Required
        public LobbyModels.ModelUserUnfriendRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public FriendsUnfriendMyRequest(LobbyModels.ModelUserUnfriendRequest body)
        {
            Body = body;
        }
    }

    // FriendsBulkAddRequest — Adds users as friends in bulk without requiring confirmation
    // POST /friends/namespaces/{namespace}/users/{userId}/add/bulk
    public class FriendsBulkAddRequest
    {
        // Required
        public string UserId { get; }
        public LobbyModels.ModelBulkFriendsRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public FriendsBulkAddRequest(string userId, LobbyModels.ModelBulkFriendsRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // FriendsBulkRemoveRequest — Deletes friends and removes related friend requests in bulk
    // POST /friends/namespaces/{namespace}/users/{userId}/delete/bulk
    public class FriendsBulkRemoveRequest
    {
        // Required
        public string UserId { get; }
        public LobbyModels.ModelBulkFriendsRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public FriendsBulkRemoveRequest(string userId, LobbyModels.ModelBulkFriendsRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // FriendsSyncMyRequest — Syncs the current user's friend list with linked native first-party platform accounts
    // PATCH /friends/sync/namespaces/{namespace}/me
    public class FriendsSyncMyRequest
    {
        // Required
        public List<LobbyModels.ModelNativeFriendRequest> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public FriendsSyncMyRequest(List<LobbyModels.ModelNativeFriendRequest> body)
        {
            Body = body;
        }
    }


    // FriendsResource — public-scoped friends operations.
    public class FriendsResource
    {
        private readonly IAccelByteInstance _sdk;

        public FriendsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists friends in the current user's namespace</summary>
        /// <remarks>
        /// <para>Lists friends in the current user's namespace. Supports offset/limit pagination via the `limit` and `offset` query parameters.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // List — Lists friends in the current user's namespace
        // GET /friends/namespaces/{namespace}/me
        public async Task<LobbyModels.ModelGetUserFriendsResponse> ListAsync(
            FriendsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/friends/namespaces/{namespace}/me")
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

            return JsonConvert.DeserializeObject<LobbyModels.ModelGetUserFriendsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists incoming friend requests for the current user</summary>
        /// <remarks>
        /// <para>Lists pending incoming friend requests for the current user in the namespace. Supports offset/limit pagination via the `limit` and `offset` query parameters.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListMyIncomingRequests — Lists incoming friend requests for the current user
        // GET /friends/namespaces/{namespace}/me/incoming
        public async Task<LobbyModels.ModelGetUserIncomingFriendsResponse> ListMyIncomingRequestsAsync(
            FriendsListMyIncomingRequestsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/friends/namespaces/{namespace}/me/incoming")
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

            return JsonConvert.DeserializeObject<LobbyModels.ModelGetUserIncomingFriendsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists incoming friend requests with timestamp data for the current user</summary>
        /// <remarks>
        /// <para>Lists pending incoming friend requests for the current user, including the timestamp when the sender submitted each request. Supports offset/limit pagination via the `limit` and `offset` query parameters.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListMyIncomingRequestsWithTime — Lists incoming friend requests with timestamp data for the current user
        // GET /friends/namespaces/{namespace}/me/incoming-time
        public async Task<LobbyModels.ModelLoadIncomingFriendsWithTimeResponse> ListMyIncomingRequestsWithTimeAsync(
            FriendsListMyIncomingRequestsWithTimeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/friends/namespaces/{namespace}/me/incoming-time")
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

            return JsonConvert.DeserializeObject<LobbyModels.ModelLoadIncomingFriendsWithTimeResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists outgoing friend requests sent by the current user</summary>
        /// <remarks>
        /// <para>Lists pending outgoing friend requests sent by the current user. Supports offset/limit pagination via the `limit` and `offset` query parameters.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListMyOutgoingRequests — Lists outgoing friend requests sent by the current user
        // GET /friends/namespaces/{namespace}/me/outgoing
        public async Task<LobbyModels.ModelGetUserOutgoingFriendsResponse> ListMyOutgoingRequestsAsync(
            FriendsListMyOutgoingRequestsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/friends/namespaces/{namespace}/me/outgoing")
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

            return JsonConvert.DeserializeObject<LobbyModels.ModelGetUserOutgoingFriendsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists outgoing friend requests with timestamp data for the current user</summary>
        /// <remarks>
        /// <para>Lists pending outgoing friend requests the current user sent, including the timestamp when each request was submitted. Supports offset/limit pagination via the `limit` and `offset` query parameters.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListMyOutgoingRequestsWithTime — Lists outgoing friend requests with timestamp data for the current user
        // GET /friends/namespaces/{namespace}/me/outgoing-time
        public async Task<LobbyModels.ModelLoadOutgoingFriendsWithTimeResponse> ListMyOutgoingRequestsWithTimeAsync(
            FriendsListMyOutgoingRequestsWithTimeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/friends/namespaces/{namespace}/me/outgoing-time")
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

            return JsonConvert.DeserializeObject<LobbyModels.ModelLoadOutgoingFriendsWithTimeResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists friends with linked platform account data for the current user</summary>
        /// <remarks>
        /// <para>Lists the current user's friends along with their linked third-party platform accounts. Supports offset/limit pagination via the `limit` and `offset` query parameters.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListMyPlatform — Lists friends with linked platform account data for the current user
        // GET /friends/namespaces/{namespace}/me/platforms
        public async Task<LobbyModels.ModelListBulkUserPlatformsResponse> ListMyPlatformAsync(
            FriendsListMyPlatformRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/friends/namespaces/{namespace}/me/platforms")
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

            return JsonConvert.DeserializeObject<LobbyModels.ModelListBulkUserPlatformsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Sends a friend request to another user</summary>
        /// <remarks>
        /// <para>Sends a friend request to the specified user. Provide either `friendID` or `friendPublicID`; if both are present, `friendID` takes precedence. The request remains pending until accepted or rejected. Optionally include metadata, which is delivered in the friend request notification.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // SendMyRequest — Sends a friend request to another user
        // POST /friends/namespaces/{namespace}/me/request
        public async Task SendMyRequestAsync(
            FriendsSendMyRequestRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/friends/namespaces/{namespace}/me/request")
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

        /// <summary>Accepts a pending incoming friend request</summary>
        /// <remarks>
        /// <para>Accepts a pending incoming friend request from another user.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // AcceptRequest — Accepts a pending incoming friend request
        // POST /friends/namespaces/{namespace}/me/request/accept
        public async Task AcceptRequestAsync(
            FriendsAcceptRequestRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/friends/namespaces/{namespace}/me/request/accept")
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

        /// <summary>Cancels an outgoing friend request</summary>
        /// <remarks>
        /// <para>Cancels a previously sent outgoing friend request.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // CancelRequest — Cancels an outgoing friend request
        // POST /friends/namespaces/{namespace}/me/request/cancel
        public async Task CancelRequestAsync(
            FriendsCancelRequestRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/friends/namespaces/{namespace}/me/request/cancel")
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

        /// <summary>Rejects an incoming friend request</summary>
        /// <remarks>
        /// <para>Rejects a pending incoming friend request from another user.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // RejectMyRequest — Rejects an incoming friend request
        // POST /friends/namespaces/{namespace}/me/request/reject
        public async Task RejectMyRequestAsync(
            FriendsRejectMyRequestRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/friends/namespaces/{namespace}/me/request/reject")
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

        /// <summary>Retrieves the friendship status with a specified user</summary>
        /// <remarks>
        /// <para>Returns the friendship status between the current user and the specified user.</para>
        /// <para>Status codes:</para>
        /// <para>- `0` — not friends</para>
        /// <para>- `1` — outgoing request sent</para>
        /// <para>- `2` — incoming request received</para>
        /// <para>- `3` — friends</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>friendId: AccelByte user ID of the friend whose relationship status to retrieve.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetStatus — Retrieves the friendship status with a specified user
        // GET /friends/namespaces/{namespace}/me/status/{friendId}
        public async Task<LobbyModels.ModelUserGetFriendshipStatusResponse> GetStatusAsync(
            FriendsGetStatusRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/friends/namespaces/{namespace}/me/status/{friendId}")
                .WithPathParam("friendId", req.FriendId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LobbyModels.ModelUserGetFriendshipStatusResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Removes a user from the current user's friend list</summary>
        /// <remarks>
        /// <para>Removes the specified user from the current user's friend list.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UnfriendMy — Removes a user from the current user's friend list
        // POST /friends/namespaces/{namespace}/me/unfriend
        public async Task UnfriendMyAsync(
            FriendsUnfriendMyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/friends/namespaces/{namespace}/me/unfriend")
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

        /// <summary>Adds users as friends in bulk without requiring confirmation</summary>
        /// <remarks>
        /// <para>Adds one or more users as friends in bulk without requiring confirmation from the target users.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:FRIENDS [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // BulkAdd — Adds users as friends in bulk without requiring confirmation
        // POST /friends/namespaces/{namespace}/users/{userId}/add/bulk
        public async Task BulkAddAsync(
            FriendsBulkAddRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/friends/namespaces/{namespace}/users/{userId}/add/bulk")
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

        /// <summary>Deletes friends and removes related friend requests in bulk</summary>
        /// <remarks>
        /// <para>Removes one or more users from the friend list and deletes any related pending friend requests in bulk.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:FRIENDS [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // BulkRemove — Deletes friends and removes related friend requests in bulk
        // POST /friends/namespaces/{namespace}/users/{userId}/delete/bulk
        public async Task<LobbyModels.ModelBulkFriendsResponse> BulkRemoveAsync(
            FriendsBulkRemoveRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/friends/namespaces/{namespace}/users/{userId}/delete/bulk")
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

            return JsonConvert.DeserializeObject<LobbyModels.ModelBulkFriendsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Syncs the current user's friend list with linked native first-party platform accounts</summary>
        /// <remarks>
        /// <para>Syncs the current user's friend list with their linked native first-party platform accounts. Supported platforms: steam (uses a binary platform ticket), ps4, ps5, and pspc (use an authorization code from Sony OAuth).</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // SyncMy — Syncs the current user's friend list with linked native first-party platform accounts
        // PATCH /friends/sync/namespaces/{namespace}/me
        public async Task<List<LobbyModels.ModelNativeFriendSyncResponse>> SyncMyAsync(
            FriendsSyncMyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/friends/sync/namespaces/{namespace}/me")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<LobbyModels.ModelNativeFriendSyncResponse>>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminFriendsListRequest — Lists friends for a specified user
    // GET /lobby/v1/admin/friend/namespaces/{namespace}/users/{userId}
    public class AdminFriendsListRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public string FriendId { get; set; }
        public List<string> FriendIds { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminFriendsListRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminFriendsListIncomingRequestsRequest — Lists incoming friend requests for a specified user
    // GET /lobby/v1/admin/friend/namespaces/{namespace}/users/{userId}/incoming
    public class AdminFriendsListIncomingRequestsRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public string FriendId { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminFriendsListIncomingRequestsRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminFriendsListFriendsOfFriendsRequest — Lists friends and friends of friends for a specified user
    // GET /lobby/v1/admin/friend/namespaces/{namespace}/users/{userId}/of-friends
    public class AdminFriendsListFriendsOfFriendsRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public string FriendId { get; set; }
        public long? Limit { get; set; }
        public bool? Nopaging { get; set; }
        public long? Offset { get; set; }

        public AdminFriendsListFriendsOfFriendsRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminFriendsListOutgoingRequestsRequest — Lists outgoing friend requests for a specified user
    // GET /lobby/v1/admin/friend/namespaces/{namespace}/users/{userId}/outgoing
    public class AdminFriendsListOutgoingRequestsRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminFriendsListOutgoingRequestsRequest(string userId)
        {
            UserId = userId;
        }
    }


    // AdminFriendsResource — admin-scoped friends operations.
    public class AdminFriendsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminFriendsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists friends for a specified user</summary>
        /// <remarks>
        /// <para>Lists friends for the specified user in the namespace. Supports offset/limit pagination via the `limit` and `offset` query parameters.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:FRIENDS [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>friendId: Friend userId</description></item>
        /// <item><description>friendIds: Friend userIds</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // List — Lists friends for a specified user
        // GET /lobby/v1/admin/friend/namespaces/{namespace}/users/{userId}
        public async Task<LobbyModels.ModelGetFriendsResponse> ListAsync(
            AdminFriendsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/lobby/v1/admin/friend/namespaces/{namespace}/users/{userId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("friendId", req.FriendId)
                .WithQueryParamOptional("friendIds", req.FriendIds)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LobbyModels.ModelGetFriendsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists incoming friend requests for a specified user</summary>
        /// <remarks>
        /// <para>Lists pending incoming friend requests for the specified user. Supports offset/limit pagination via the `limit` and `offset` query parameters.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:FRIENDS [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>friendId: Friend userId</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListIncomingRequests — Lists incoming friend requests for a specified user
        // GET /lobby/v1/admin/friend/namespaces/{namespace}/users/{userId}/incoming
        public async Task<LobbyModels.ModelLoadIncomingFriendsWithTimeResponse> ListIncomingRequestsAsync(
            AdminFriendsListIncomingRequestsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/lobby/v1/admin/friend/namespaces/{namespace}/users/{userId}/incoming")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("friendId", req.FriendId)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LobbyModels.ModelLoadIncomingFriendsWithTimeResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists friends and friends of friends for a specified user</summary>
        /// <remarks>
        /// <para>Lists the friends and friends-of-friends for the specified user in the namespace. Supports offset/limit pagination. The `subjectId` in the response may differ from the requested `userId` when the user is not a direct friend.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:FRIENDS [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>friendId: Friend userId to check if the user is friend of friend</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>nopaging: No paging for faster performance, next will always empty regardless of the data</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListFriendsOfFriends — Lists friends and friends of friends for a specified user
        // GET /lobby/v1/admin/friend/namespaces/{namespace}/users/{userId}/of-friends
        public async Task<LobbyModels.ModelFriendshipConnectionResponse> ListFriendsOfFriendsAsync(
            AdminFriendsListFriendsOfFriendsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/lobby/v1/admin/friend/namespaces/{namespace}/users/{userId}/of-friends")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("friendId", req.FriendId)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("nopaging", req.Nopaging?.ToString().ToLower())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LobbyModels.ModelFriendshipConnectionResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists outgoing friend requests for a specified user</summary>
        /// <remarks>
        /// <para>Lists pending outgoing friend requests for the specified user. Supports offset/limit pagination via the `limit` and `offset` query parameters.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:FRIENDS [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListOutgoingRequests — Lists outgoing friend requests for a specified user
        // GET /lobby/v1/admin/friend/namespaces/{namespace}/users/{userId}/outgoing
        public async Task<LobbyModels.ModelLoadOutgoingFriendsWithTimeResponse> ListOutgoingRequestsAsync(
            AdminFriendsListOutgoingRequestsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/lobby/v1/admin/friend/namespaces/{namespace}/users/{userId}/outgoing")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LobbyModels.ModelLoadOutgoingFriendsWithTimeResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}