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
using UgcModels = AccelByte.SDK.Services.Ugc.Models;

namespace AccelByte.SDK.Services.Ugc
{




    // ChannelsListRequest — Lists channels for a user
    // GET /ugc/v1/public/namespaces/{namespace}/users/{userId}/channels
    public class ChannelsListRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public string Name { get; set; }
        public long? Offset { get; set; }

        public ChannelsListRequest(string userId)
        {
            UserId = userId;
        }
    }

    // ChannelsCreateRequest — Creates a channel for a user
    // POST /ugc/v1/public/namespaces/{namespace}/users/{userId}/channels
    public class ChannelsCreateRequest
    {
        // Required
        public string UserId { get; }
        public UgcModels.ModelsPublicChannelRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public ChannelsCreateRequest(string userId, UgcModels.ModelsPublicChannelRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // ChannelsUpdateRequest — Updates a user's channel
    // PUT /ugc/v1/public/namespaces/{namespace}/users/{userId}/channels/{channelId}
    public class ChannelsUpdateRequest
    {
        // Required
        public string ChannelId { get; }
        public string UserId { get; }
        public UgcModels.ModelsUpdateChannelRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public ChannelsUpdateRequest(string channelId, string userId, UgcModels.ModelsUpdateChannelRequest body)
        {
            ChannelId = channelId;
            UserId = userId;
            Body = body;
        }
    }

    // ChannelsDeleteRequest — Deletes a channel for a user
    // DELETE /ugc/v1/public/namespaces/{namespace}/users/{userId}/channels/{channelId}
    public class ChannelsDeleteRequest
    {
        // Required
        public string ChannelId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public ChannelsDeleteRequest(string channelId, string userId)
        {
            ChannelId = channelId;
            UserId = userId;
        }
    }


    // ChannelsResource — public-scoped channels operations.
    public class ChannelsResource
    {
        private readonly IAccelByteInstance _sdk;

        public ChannelsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists channels for a user</summary>
        /// <remarks>
        /// <para>Get user channel paginated</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CHANNEL [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>name: Likes filter by channel name</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // List — Lists channels for a user
        // GET /ugc/v1/public/namespaces/{namespace}/users/{userId}/channels
        public async Task<UgcModels.ModelsPaginatedGetChannelResponse> ListAsync(
            ChannelsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v1/public/namespaces/{namespace}/users/{userId}/channels")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("name", req.Name)
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsPaginatedGetChannelResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a channel for a user</summary>
        /// <remarks>
        /// <para>Create user channel</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CHANNEL [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a channel for a user
        // POST /ugc/v1/public/namespaces/{namespace}/users/{userId}/channels
        public async Task<UgcModels.ModelsChannelResponse> CreateAsync(
            ChannelsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/ugc/v1/public/namespaces/{namespace}/users/{userId}/channels")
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

            return JsonConvert.DeserializeObject<UgcModels.ModelsChannelResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a user's channel</summary>
        /// <remarks>
        /// <para>Update user channel</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CHANNEL [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>channelId: Unique identifier for the channel.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a user's channel
        // PUT /ugc/v1/public/namespaces/{namespace}/users/{userId}/channels/{channelId}
        public async Task<UgcModels.ModelsChannelResponse> UpdateAsync(
            ChannelsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/ugc/v1/public/namespaces/{namespace}/users/{userId}/channels/{channelId}")
                .WithPathParam("channelId", req.ChannelId)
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

            return JsonConvert.DeserializeObject<UgcModels.ModelsChannelResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a channel for a user</summary>
        /// <remarks>
        /// <para>Delete user channel</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CHANNEL [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>channelId: Unique identifier for the channel.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a channel for a user
        // DELETE /ugc/v1/public/namespaces/{namespace}/users/{userId}/channels/{channelId}
        public async Task DeleteAsync(
            ChannelsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/ugc/v1/public/namespaces/{namespace}/users/{userId}/channels/{channelId}")
                .WithPathParam("channelId", req.ChannelId)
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

    }

    // AdminChannelsListRequest — Lists channels in the namespace
    // GET /ugc/v1/admin/namespaces/{namespace}/channels
    public class AdminChannelsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminChannelsListRequest()
        {
        }
    }

    // AdminChannelsCreateRequest — Creates a channel in the namespace
    // POST /ugc/v1/admin/namespaces/{namespace}/channels
    public class AdminChannelsCreateRequest
    {
        // Required
        public UgcModels.ModelsChannelRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminChannelsCreateRequest(UgcModels.ModelsChannelRequest body)
        {
            Body = body;
        }
    }

    // AdminChannelsUpdateRequest — Updates a channel in the namespace
    // PUT /ugc/v1/admin/namespaces/{namespace}/channels/{channelId}
    public class AdminChannelsUpdateRequest
    {
        // Required
        public string ChannelId { get; }
        public UgcModels.ModelsUpdateChannelRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminChannelsUpdateRequest(string channelId, UgcModels.ModelsUpdateChannelRequest body)
        {
            ChannelId = channelId;
            Body = body;
        }
    }

    // AdminChannelsDeleteRequest — Deletes a channel from the namespace
    // DELETE /ugc/v1/admin/namespaces/{namespace}/channels/{channelId}
    public class AdminChannelsDeleteRequest
    {
        // Required
        public string ChannelId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminChannelsDeleteRequest(string channelId)
        {
            ChannelId = channelId;
        }
    }

    // AdminChannelsListUserRequest — Lists channels for a user
    // GET /ugc/v1/admin/namespaces/{namespace}/users/{userId}/channels
    public class AdminChannelsListUserRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public string Name { get; set; }
        public long? Offset { get; set; }

        public AdminChannelsListUserRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminChannelsUpdateUserRequest — Updates a user's channel
    // PUT /ugc/v1/admin/namespaces/{namespace}/users/{userId}/channels/{channelId}
    public class AdminChannelsUpdateUserRequest
    {
        // Required
        public string ChannelId { get; }
        public string UserId { get; }
        public UgcModels.ModelsUpdateChannelRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminChannelsUpdateUserRequest(string channelId, string userId, UgcModels.ModelsUpdateChannelRequest body)
        {
            ChannelId = channelId;
            UserId = userId;
            Body = body;
        }
    }

    // AdminChannelsDeleteUserRequest — Deletes a channel for a user
    // DELETE /ugc/v1/admin/namespaces/{namespace}/users/{userId}/channels/{channelId}
    public class AdminChannelsDeleteUserRequest
    {
        // Required
        public string ChannelId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminChannelsDeleteUserRequest(string channelId, string userId)
        {
            ChannelId = channelId;
            UserId = userId;
        }
    }


    // AdminChannelsResource — admin-scoped channels operations.
    public class AdminChannelsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminChannelsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists channels in the namespace</summary>
        /// <remarks>
        /// <para>Get official channel paginated</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CHANNEL [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // List — Lists channels in the namespace
        // GET /ugc/v1/admin/namespaces/{namespace}/channels
        public async Task<UgcModels.ModelsPaginatedGetChannelResponse> ListAsync(
            AdminChannelsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/channels")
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

            return JsonConvert.DeserializeObject<UgcModels.ModelsPaginatedGetChannelResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a channel in the namespace</summary>
        /// <remarks>
        /// <para>Create official channel</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CHANNEL [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a channel in the namespace
        // POST /ugc/v1/admin/namespaces/{namespace}/channels
        public async Task<UgcModels.ModelsChannelResponse> CreateAsync(
            AdminChannelsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/channels")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsChannelResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a channel in the namespace</summary>
        /// <remarks>
        /// <para>Update official channel</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CHANNEL [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>channelId: Unique identifier of the channel to update.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a channel in the namespace
        // PUT /ugc/v1/admin/namespaces/{namespace}/channels/{channelId}
        public async Task<UgcModels.ModelsChannelResponse> UpdateAsync(
            AdminChannelsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/channels/{channelId}")
                .WithPathParam("channelId", req.ChannelId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsChannelResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a channel from the namespace</summary>
        /// <remarks>
        /// <para>Delete official channel</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CHANNEL [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>channelId: Unique identifier of the channel to delete.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a channel from the namespace
        // DELETE /ugc/v1/admin/namespaces/{namespace}/channels/{channelId}
        public async Task DeleteAsync(
            AdminChannelsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/channels/{channelId}")
                .WithPathParam("channelId", req.ChannelId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Lists channels for a user</summary>
        /// <remarks>
        /// <para>Get user channel paginated</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CHANNEL [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>name: Likes filter by channel name</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListUser — Lists channels for a user
        // GET /ugc/v1/admin/namespaces/{namespace}/users/{userId}/channels
        public async Task<UgcModels.ModelsPaginatedGetChannelResponse> ListUserAsync(
            AdminChannelsListUserRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/users/{userId}/channels")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("name", req.Name)
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsPaginatedGetChannelResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a user's channel</summary>
        /// <remarks>
        /// <para>Update user channel</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CHANNEL [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>channelId: Unique identifier of the channel to update.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // UpdateUser — Updates a user's channel
        // PUT /ugc/v1/admin/namespaces/{namespace}/users/{userId}/channels/{channelId}
        public async Task<UgcModels.ModelsChannelResponse> UpdateUserAsync(
            AdminChannelsUpdateUserRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/users/{userId}/channels/{channelId}")
                .WithPathParam("channelId", req.ChannelId)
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

            return JsonConvert.DeserializeObject<UgcModels.ModelsChannelResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a channel for a user</summary>
        /// <remarks>
        /// <para>Delete user channel</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CHANNEL [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>channelId: Unique identifier of the channel to delete.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // DeleteUser — Deletes a channel for a user
        // DELETE /ugc/v1/admin/namespaces/{namespace}/users/{userId}/channels/{channelId}
        public async Task DeleteUserAsync(
            AdminChannelsDeleteUserRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/users/{userId}/channels/{channelId}")
                .WithPathParam("channelId", req.ChannelId)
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

    }
}