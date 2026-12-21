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
using CloudSaveModels = AccelByte.SDK.Services.CloudSave.Models;

namespace AccelByte.SDK.Services.CloudSave
{




    // UserRecordsBulkGetPublicByKeyRequest — Retrieves public records for players in bulk
    // POST /cloudsave/v1/namespaces/{namespace}/users/bulk/records/{key}/public
    public class UserRecordsBulkGetPublicByKeyRequest
    {
        // Required
        public string Key { get; }
        public CloudSaveModels.ModelsBulkUserIDsRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UserRecordsBulkGetPublicByKeyRequest(string key, CloudSaveModels.ModelsBulkUserIDsRequest body)
        {
            Key = key;
            Body = body;
        }
    }

    // UserRecordsListMyRequest — Lists the current user's record keys
    // GET /cloudsave/v1/namespaces/{namespace}/users/me/records
    public class UserRecordsListMyRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public List<string> Tags { get; set; }

        public UserRecordsListMyRequest()
        {
        }
    }

    // UserRecordsBulkGetMyRequest — Retrieves records for the current user in bulk
    // POST /cloudsave/v1/namespaces/{namespace}/users/me/records/bulk
    public class UserRecordsBulkGetMyRequest
    {
        // Required
        public CloudSaveModels.ModelsBulkGetPlayerRecordsRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UserRecordsBulkGetMyRequest(CloudSaveModels.ModelsBulkGetPlayerRecordsRequest body)
        {
            Body = body;
        }
    }

    // UserRecordsDeletePublicRequest — Deletes a player public record
    // DELETE /cloudsave/v1/namespaces/{namespace}/users/me/records/{key}/public
    public class UserRecordsDeletePublicRequest
    {
        // Required
        public string Key { get; }

        // Optional
        public string Namespace { get; set; }

        public UserRecordsDeletePublicRequest(string key)
        {
            Key = key;
        }
    }

    // UserRecordsUpdateConcurrentRequest — Creates or replaces a player record with optimistic concurrency control
    // PUT /cloudsave/v1/namespaces/{namespace}/users/{userId}/concurrent/records/{key}
    public class UserRecordsUpdateConcurrentRequest
    {
        // Required
        public string Key { get; }
        public string UserId { get; }
        public CloudSaveModels.ModelsConcurrentRecordRequest Body { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? ResponseBody { get; set; }

        public UserRecordsUpdateConcurrentRequest(string key, string userId, CloudSaveModels.ModelsConcurrentRecordRequest body)
        {
            Key = key;
            UserId = userId;
            Body = body;
        }
    }

    // UserRecordsUpdateConcurrentPublicRequest — Creates or replaces a public player record with optimistic concurrency control
    // PUT /cloudsave/v1/namespaces/{namespace}/users/{userId}/concurrent/records/{key}/public
    public class UserRecordsUpdateConcurrentPublicRequest
    {
        // Required
        public string Key { get; }
        public string UserId { get; }
        public CloudSaveModels.ModelsConcurrentRecordRequest Body { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? ResponseBody { get; set; }

        public UserRecordsUpdateConcurrentPublicRequest(string key, string userId, CloudSaveModels.ModelsConcurrentRecordRequest body)
        {
            Key = key;
            UserId = userId;
            Body = body;
        }
    }

    // UserRecordsListPublicRequest — Lists public record keys for a player
    // GET /cloudsave/v1/namespaces/{namespace}/users/{userId}/records/public
    public class UserRecordsListPublicRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public List<string> Tags { get; set; }

        public UserRecordsListPublicRequest(string userId)
        {
            UserId = userId;
        }
    }

    // UserRecordsBulkGetPublicRequest — Retrieves public records for a player in bulk
    // POST /cloudsave/v1/namespaces/{namespace}/users/{userId}/records/public/bulk
    public class UserRecordsBulkGetPublicRequest
    {
        // Required
        public string UserId { get; }
        public CloudSaveModels.ModelsBulkGetPlayerRecordsRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UserRecordsBulkGetPublicRequest(string userId, CloudSaveModels.ModelsBulkGetPlayerRecordsRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // UserRecordsGetRequest — Retrieves a player record
    // GET /cloudsave/v1/namespaces/{namespace}/users/{userId}/records/{key}
    public class UserRecordsGetRequest
    {
        // Required
        public string Key { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public UserRecordsGetRequest(string key, string userId)
        {
            Key = key;
            UserId = userId;
        }
    }

    // UserRecordsUpdateRequest — Creates or replaces a player record
    // PUT /cloudsave/v1/namespaces/{namespace}/users/{userId}/records/{key}
    public class UserRecordsUpdateRequest
    {
        // Required
        public string Key { get; }
        public string UserId { get; }
        public CloudSaveModels.ModelsPlayerRecordRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UserRecordsUpdateRequest(string key, string userId, CloudSaveModels.ModelsPlayerRecordRequest body)
        {
            Key = key;
            UserId = userId;
            Body = body;
        }
    }

    // UserRecordsCreateRequest — Creates or appends to a player record
    // POST /cloudsave/v1/namespaces/{namespace}/users/{userId}/records/{key}
    public class UserRecordsCreateRequest
    {
        // Required
        public string Key { get; }
        public string UserId { get; }
        public CloudSaveModels.ModelsPlayerRecordRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UserRecordsCreateRequest(string key, string userId, CloudSaveModels.ModelsPlayerRecordRequest body)
        {
            Key = key;
            UserId = userId;
            Body = body;
        }
    }

    // UserRecordsDeleteRequest — Deletes a player record
    // DELETE /cloudsave/v1/namespaces/{namespace}/users/{userId}/records/{key}
    public class UserRecordsDeleteRequest
    {
        // Required
        public string Key { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public UserRecordsDeleteRequest(string key, string userId)
        {
            Key = key;
            UserId = userId;
        }
    }

    // UserRecordsGetPublicRequest — Retrieves a player's public record
    // GET /cloudsave/v1/namespaces/{namespace}/users/{userId}/records/{key}/public
    public class UserRecordsGetPublicRequest
    {
        // Required
        public string Key { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public UserRecordsGetPublicRequest(string key, string userId)
        {
            Key = key;
            UserId = userId;
        }
    }

    // UserRecordsUpdatePublicRequest — Creates or replaces a public player record
    // PUT /cloudsave/v1/namespaces/{namespace}/users/{userId}/records/{key}/public
    public class UserRecordsUpdatePublicRequest
    {
        // Required
        public string Key { get; }
        public string UserId { get; }
        public CloudSaveModels.ModelsPlayerRecordRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UserRecordsUpdatePublicRequest(string key, string userId, CloudSaveModels.ModelsPlayerRecordRequest body)
        {
            Key = key;
            UserId = userId;
            Body = body;
        }
    }

    // UserRecordsCreatePublicRequest — Creates or appends to a public player record
    // POST /cloudsave/v1/namespaces/{namespace}/users/{userId}/records/{key}/public
    public class UserRecordsCreatePublicRequest
    {
        // Required
        public string Key { get; }
        public string UserId { get; }
        public CloudSaveModels.ModelsPlayerRecordRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UserRecordsCreatePublicRequest(string key, string userId, CloudSaveModels.ModelsPlayerRecordRequest body)
        {
            Key = key;
            UserId = userId;
            Body = body;
        }
    }


    // UserRecordsResource — public-scoped user-records operations.
    public class UserRecordsResource
    {
        private readonly IAccelByteInstance _sdk;

        public UserRecordsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves public records for players in bulk</summary>
        /// <remarks>
        /// <para>Retrieves a public player record for up to 20 players by user ID. The response includes only records with `is_public=true`.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:PUBLIC:CLOUDSAVE:RECORD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the player record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkGetPublicByKey — Retrieves public records for players in bulk
        // POST /cloudsave/v1/namespaces/{namespace}/users/bulk/records/{key}/public
        public async Task<CloudSaveModels.ModelsBulkGetPlayerRecordResponse> BulkGetPublicByKeyAsync(
            UserRecordsBulkGetPublicByKeyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/cloudsave/v1/namespaces/{namespace}/users/bulk/records/{key}/public")
                .WithPathParam("key", req.Key)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsBulkGetPlayerRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists the current user's record keys</summary>
        /// <remarks>
        /// <para>Lists record keys belonging to the current user in the namespace. Supports pagination using `offset` and `limit`.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>tags: Filter list by tags, max 5 tags per request</description></item>
        /// </list>
        /// </remarks>
        // ListMy — Lists the current user's record keys
        // GET /cloudsave/v1/namespaces/{namespace}/users/me/records
        public async Task<CloudSaveModels.ModelsListPlayerRecordKeysResponse> ListMyAsync(
            UserRecordsListMyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/cloudsave/v1/namespaces/{namespace}/users/me/records")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("tags", req.Tags)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsListPlayerRecordKeysResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves records for the current user in bulk</summary>
        /// <remarks>
        /// <para>Retrieves up to 20 records for the current user by key in a single request.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkGetMy — Retrieves records for the current user in bulk
        // POST /cloudsave/v1/namespaces/{namespace}/users/me/records/bulk
        public async Task<CloudSaveModels.ModelsBulkGetPlayerRecordResponse> BulkGetMyAsync(
            UserRecordsBulkGetMyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/cloudsave/v1/namespaces/{namespace}/users/me/records/bulk")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsBulkGetPlayerRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a player public record</summary>
        /// <remarks>
        /// <para>Deletes a player public record. Deprecated. Use the POST or PUT player record operations with `__META` instead.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the player record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // DeletePublic — Deletes a player public record
        // DELETE /cloudsave/v1/namespaces/{namespace}/users/me/records/{key}/public
        public async Task DeletePublicAsync(
            UserRecordsDeletePublicRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/cloudsave/v1/namespaces/{namespace}/users/me/records/{key}/public")
                .WithPathParam("key", req.Key)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Creates or replaces a player record with optimistic concurrency control</summary>
        /// <remarks>
        /// <para>Creates a new player record or replaces an existing one. Replace behavior overwrites the entire record with the new JSON. Uses optimistic concurrency control: include `updatedAt` from the current record; the server returns 412 if the record has changed since the last fetch. `__META` is a reserved field; the server ignores it if included. For optimal performance, keep the record under 250 KB.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CLOUDSAVE:RECORD [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the player record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>responseBody: Flag to tell the service to return non empty response</description></item>
        /// </list>
        /// </remarks>
        // UpdateConcurrent — Creates or replaces a player record with optimistic concurrency control
        // PUT /cloudsave/v1/namespaces/{namespace}/users/{userId}/concurrent/records/{key}
        public async Task<CloudSaveModels.ModelsPlayerRecordConcurrentUpdateResponse> UpdateConcurrentAsync(
            UserRecordsUpdateConcurrentRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/cloudsave/v1/namespaces/{namespace}/users/{userId}/concurrent/records/{key}")
                .WithPathParam("key", req.Key)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("responseBody", req.ResponseBody?.ToString().ToLower())
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsPlayerRecordConcurrentUpdateResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates or replaces a public player record with optimistic concurrency control</summary>
        /// <remarks>
        /// <para>Creates a new public player record or replaces an existing one. Replace behavior overwrites the entire record with the new JSON. Uses optimistic concurrency control: include `updatedAt` from the current record; the server returns 412 if the record has changed since the last fetch. `__META` is a reserved field; the server ignores it if included. For optimal performance, keep the record under 250 KB.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:PUBLIC:CLOUDSAVE:RECORD [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the player record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>responseBody: Flag to tell the service to return non empty response</description></item>
        /// </list>
        /// </remarks>
        // UpdateConcurrentPublic — Creates or replaces a public player record with optimistic concurrency control
        // PUT /cloudsave/v1/namespaces/{namespace}/users/{userId}/concurrent/records/{key}/public
        public async Task<CloudSaveModels.ModelsPlayerRecordConcurrentUpdateResponse> UpdateConcurrentPublicAsync(
            UserRecordsUpdateConcurrentPublicRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/cloudsave/v1/namespaces/{namespace}/users/{userId}/concurrent/records/{key}/public")
                .WithPathParam("key", req.Key)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("responseBody", req.ResponseBody?.ToString().ToLower())
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsPlayerRecordConcurrentUpdateResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists public record keys for a player</summary>
        /// <remarks>
        /// <para>Lists public record keys for the specified player. Supports offset-based pagination using the `limit` and `offset` parameters. Use the `tags` parameter to filter results (up to 5 tags per request).</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:*:PUBLIC:CLOUDSAVE:RECORD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>tags: Filter list by tags, max 5 tags per request</description></item>
        /// </list>
        /// </remarks>
        // ListPublic — Lists public record keys for a player
        // GET /cloudsave/v1/namespaces/{namespace}/users/{userId}/records/public
        public async Task<CloudSaveModels.ModelsListPlayerRecordKeysResponse> ListPublicAsync(
            UserRecordsListPublicRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/cloudsave/v1/namespaces/{namespace}/users/{userId}/records/public")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("tags", req.Tags)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsListPlayerRecordKeysResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves public records for a player in bulk</summary>
        /// <remarks>
        /// <para>Retrieves public record keys and payloads for the specified player in bulk. Each call supports up to 20 keys.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:*:PUBLIC:CLOUDSAVE:RECORD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // BulkGetPublic — Retrieves public records for a player in bulk
        // POST /cloudsave/v1/namespaces/{namespace}/users/{userId}/records/public/bulk
        public async Task<CloudSaveModels.ModelsBulkGetPlayerRecordResponse> BulkGetPublicAsync(
            UserRecordsBulkGetPublicRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/cloudsave/v1/namespaces/{namespace}/users/{userId}/records/public/bulk")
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsBulkGetPlayerRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a player record</summary>
        /// <remarks>
        /// <para>Returns a player record by its key.</para>
        /// <para>**Private Record**: Only the user who owns the record can retrieve it.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CLOUDSAVE:RECORD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the player record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a player record
        // GET /cloudsave/v1/namespaces/{namespace}/users/{userId}/records/{key}
        public async Task<CloudSaveModels.ModelsPlayerRecordResponse> GetAsync(
            UserRecordsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/cloudsave/v1/namespaces/{namespace}/users/{userId}/records/{key}")
                .WithPathParam("key", req.Key)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsPlayerRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates or replaces a player record</summary>
        /// <remarks>
        /// <para>Creates a new player record or replaces an existing one. Replace behavior overwrites the entire record with the new JSON. Only the record owner can update an existing record. The `__META` field controls visibility: set `is_public` to `true` to make the record publicly readable (default: `false`). For optimal performance, keep the record under 250 KB.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CLOUDSAVE:RECORD [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the player record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Update — Creates or replaces a player record
        // PUT /cloudsave/v1/namespaces/{namespace}/users/{userId}/records/{key}
        public async Task<CloudSaveModels.ModelsPlayerRecordResponse> UpdateAsync(
            UserRecordsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/cloudsave/v1/namespaces/{namespace}/users/{userId}/records/{key}")
                .WithPathParam("key", req.Key)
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsPlayerRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates or appends to a player record</summary>
        /// <remarks>
        /// <para>Creates a new player record or appends fields to an existing one. Append merges new JSON into the existing record recursively — the merge preserves existing fields. Only the record owner can update an existing record. The `__META` field controls visibility: set `is_public` to `true` to make the record publicly readable (default: `false`). For optimal performance, keep the record under 250 KB.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CLOUDSAVE:RECORD [CREATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the player record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates or appends to a player record
        // POST /cloudsave/v1/namespaces/{namespace}/users/{userId}/records/{key}
        public async Task<CloudSaveModels.ModelsPlayerRecordResponse> CreateAsync(
            UserRecordsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/cloudsave/v1/namespaces/{namespace}/users/{userId}/records/{key}")
                .WithPathParam("key", req.Key)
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsPlayerRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a player record</summary>
        /// <remarks>
        /// <para>Delete player record by its key.</para>
        /// <para>Only user that own the player record could delete it.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CLOUDSAVE:RECORD [DELETE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the player record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a player record
        // DELETE /cloudsave/v1/namespaces/{namespace}/users/{userId}/records/{key}
        public async Task DeleteAsync(
            UserRecordsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/cloudsave/v1/namespaces/{namespace}/users/{userId}/records/{key}")
                .WithPathParam("key", req.Key)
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

        /// <summary>Retrieves a player's public record</summary>
        /// <remarks>
        /// <para>Retrieves a publicly visible record for the specified player. Only records with `is_public` set to `true` are accessible through this operation.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:PUBLIC:CLOUDSAVE:RECORD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the player record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GetPublic — Retrieves a player's public record
        // GET /cloudsave/v1/namespaces/{namespace}/users/{userId}/records/{key}/public
        public async Task<CloudSaveModels.ModelsPlayerRecordResponse> GetPublicAsync(
            UserRecordsGetPublicRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/cloudsave/v1/namespaces/{namespace}/users/{userId}/records/{key}/public")
                .WithPathParam("key", req.Key)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsPlayerRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates or replaces a public player record</summary>
        /// <remarks>
        /// <para>Creates a new public player record or replaces an existing one. Replace behavior overwrites the entire record with the new JSON. `__META` is a reserved field; the server ignores it if included. **Deprecated**: use PUT `/records/{key}` with `__META.is_public: true` instead.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:PUBLIC:CLOUDSAVE:RECORD [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the player record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // UpdatePublic — Creates or replaces a public player record
        // PUT /cloudsave/v1/namespaces/{namespace}/users/{userId}/records/{key}/public
        public async Task<CloudSaveModels.ModelsPlayerRecordResponse> UpdatePublicAsync(
            UserRecordsUpdatePublicRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/cloudsave/v1/namespaces/{namespace}/users/{userId}/records/{key}/public")
                .WithPathParam("key", req.Key)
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsPlayerRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates or appends to a public player record</summary>
        /// <remarks>
        /// <para>Creates a new public player record or appends fields to an existing one. Append merges new JSON into the existing record recursively — the merge preserves existing fields. `__META` is a reserved field; the server ignores it if included. **Deprecated**: use POST or PUT to `/records/{key}` with `__META.is_public: true` instead.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:PUBLIC:CLOUDSAVE:RECORD [CREATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the player record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // CreatePublic — Creates or appends to a public player record
        // POST /cloudsave/v1/namespaces/{namespace}/users/{userId}/records/{key}/public
        public async Task<CloudSaveModels.ModelsPlayerRecordResponse> CreatePublicAsync(
            UserRecordsCreatePublicRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/cloudsave/v1/namespaces/{namespace}/users/{userId}/records/{key}/public")
                .WithPathParam("key", req.Key)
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsPlayerRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminUserRecordsBulkGetSizeRequest — Retrieves player record sizes in bulk
    // POST /cloudsave/v1/admin/namespaces/{namespace}/users/bulk/records/size
    public class AdminUserRecordsBulkGetSizeRequest
    {
        // Required
        public CloudSaveModels.ModelsBulkUserKeyRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserRecordsBulkGetSizeRequest(CloudSaveModels.ModelsBulkUserKeyRequest body)
        {
            Body = body;
        }
    }

    // AdminUserRecordsBulkUpdateByKeyRequest — Creates or replaces player records in bulk
    // PUT /cloudsave/v1/admin/namespaces/{namespace}/users/records/{key}/bulk
    public class AdminUserRecordsBulkUpdateByKeyRequest
    {
        // Required
        public string Key { get; }
        public CloudSaveModels.ModelsBulkUpdatePlayerRecordsByKeyRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserRecordsBulkUpdateByKeyRequest(string key, CloudSaveModels.ModelsBulkUpdatePlayerRecordsByKeyRequest body)
        {
            Key = key;
            Body = body;
        }
    }

    // AdminUserRecordsBulkGetByKeyRequest — Retrieves player records by user IDs in bulk
    // POST /cloudsave/v1/admin/namespaces/{namespace}/users/records/{key}/bulk
    public class AdminUserRecordsBulkGetByKeyRequest
    {
        // Required
        public string Key { get; }
        public CloudSaveModels.ModelsBulkUserIDsRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserRecordsBulkGetByKeyRequest(string key, CloudSaveModels.ModelsBulkUserIDsRequest body)
        {
            Key = key;
            Body = body;
        }
    }

    // AdminUserRecordsUpdateConcurrentRequest — Creates or replaces a player private record with optimistic concurrency control
    // PUT /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/concurrent/records/{key}
    public class AdminUserRecordsUpdateConcurrentRequest
    {
        // Required
        public string Key { get; }
        public string UserId { get; }
        public CloudSaveModels.ModelsAdminConcurrentRecordRequest Body { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? ResponseBody { get; set; }

        public AdminUserRecordsUpdateConcurrentRequest(string key, string userId, CloudSaveModels.ModelsAdminConcurrentRecordRequest body)
        {
            Key = key;
            UserId = userId;
            Body = body;
        }
    }

    // AdminUserRecordsUpdateConcurrentPublicRequest — Creates or replaces a player public record with optimistic concurrency control
    // PUT /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/concurrent/records/{key}/public
    public class AdminUserRecordsUpdateConcurrentPublicRequest
    {
        // Required
        public string Key { get; }
        public string UserId { get; }
        public CloudSaveModels.ModelsAdminConcurrentRecordRequest Body { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? ResponseBody { get; set; }

        public AdminUserRecordsUpdateConcurrentPublicRequest(string key, string userId, CloudSaveModels.ModelsAdminConcurrentRecordRequest body)
        {
            Key = key;
            UserId = userId;
            Body = body;
        }
    }

    // AdminUserRecordsListByUserIdRequest — Lists player record keys
    // GET /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/records
    public class AdminUserRecordsListByUserIdRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string Query { get; set; }
        public List<string> Tags { get; set; }

        public AdminUserRecordsListByUserIdRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminUserRecordsBulkUpdateRequest — Creates or replaces player records in bulk
    // PUT /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/records/bulk
    public class AdminUserRecordsBulkUpdateRequest
    {
        // Required
        public string UserId { get; }
        public CloudSaveModels.ModelsBulkUpdatePlayerRecordsRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserRecordsBulkUpdateRequest(string userId, CloudSaveModels.ModelsBulkUpdatePlayerRecordsRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminUserRecordsBulkGetRequest — Retrieves player records by record keys in bulk
    // POST /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/records/bulk
    public class AdminUserRecordsBulkGetRequest
    {
        // Required
        public string UserId { get; }
        public CloudSaveModels.ModelsBulkGetPlayerRecordsRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserRecordsBulkGetRequest(string userId, CloudSaveModels.ModelsBulkGetPlayerRecordsRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminUserRecordsGetRequest — Retrieves a player record by key
    // GET /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/records/{key}
    public class AdminUserRecordsGetRequest
    {
        // Required
        public string Key { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserRecordsGetRequest(string key, string userId)
        {
            Key = key;
            UserId = userId;
        }
    }

    // AdminUserRecordsUpdateRequest — Creates or replaces a player record
    // PUT /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/records/{key}
    public class AdminUserRecordsUpdateRequest
    {
        // Required
        public string Key { get; }
        public string UserId { get; }
        public CloudSaveModels.ModelsPlayerRecordRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserRecordsUpdateRequest(string key, string userId, CloudSaveModels.ModelsPlayerRecordRequest body)
        {
            Key = key;
            UserId = userId;
            Body = body;
        }
    }

    // AdminUserRecordsCreateRequest — Creates or appends a player record
    // POST /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/records/{key}
    public class AdminUserRecordsCreateRequest
    {
        // Required
        public string Key { get; }
        public string UserId { get; }
        public CloudSaveModels.ModelsPlayerRecordRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserRecordsCreateRequest(string key, string userId, CloudSaveModels.ModelsPlayerRecordRequest body)
        {
            Key = key;
            UserId = userId;
            Body = body;
        }
    }

    // AdminUserRecordsDeleteRequest — Deletes a player record
    // DELETE /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/records/{key}
    public class AdminUserRecordsDeleteRequest
    {
        // Required
        public string Key { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserRecordsDeleteRequest(string key, string userId)
        {
            Key = key;
            UserId = userId;
        }
    }

    // AdminUserRecordsGetPublicRequest — Retrieves a player public record
    // GET /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/records/{key}/public
    public class AdminUserRecordsGetPublicRequest
    {
        // Required
        public string Key { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserRecordsGetPublicRequest(string key, string userId)
        {
            Key = key;
            UserId = userId;
        }
    }

    // AdminUserRecordsUpdatePublicRequest — Creates or replaces a player public record
    // PUT /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/records/{key}/public
    public class AdminUserRecordsUpdatePublicRequest
    {
        // Required
        public string Key { get; }
        public string UserId { get; }
        public CloudSaveModels.ModelsPlayerRecordRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserRecordsUpdatePublicRequest(string key, string userId, CloudSaveModels.ModelsPlayerRecordRequest body)
        {
            Key = key;
            UserId = userId;
            Body = body;
        }
    }

    // AdminUserRecordsCreatePublicRequest — Creates or appends a player public record
    // POST /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/records/{key}/public
    public class AdminUserRecordsCreatePublicRequest
    {
        // Required
        public string Key { get; }
        public string UserId { get; }
        public CloudSaveModels.ModelsPlayerRecordRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserRecordsCreatePublicRequest(string key, string userId, CloudSaveModels.ModelsPlayerRecordRequest body)
        {
            Key = key;
            UserId = userId;
            Body = body;
        }
    }

    // AdminUserRecordsDeletePublicRequest — Deletes a player public record
    // DELETE /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/records/{key}/public
    public class AdminUserRecordsDeletePublicRequest
    {
        // Required
        public string Key { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserRecordsDeletePublicRequest(string key, string userId)
        {
            Key = key;
            UserId = userId;
        }
    }

    // AdminUserRecordsGetSizeRequest — Retrieves the size of a player record
    // GET /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/records/{key}/size
    public class AdminUserRecordsGetSizeRequest
    {
        // Required
        public string Key { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserRecordsGetSizeRequest(string key, string userId)
        {
            Key = key;
            UserId = userId;
        }
    }


    // AdminUserRecordsResource — admin-scoped user-records operations.
    public class AdminUserRecordsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminUserRecordsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves player record sizes in bulk</summary>
        /// <remarks>
        /// <para>Retrieves record sizes for players by user ID and key in bulk, up to 20 entries per request.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLOUDSAVE:RECORD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkGetSize — Retrieves player record sizes in bulk
        // POST /cloudsave/v1/admin/namespaces/{namespace}/users/bulk/records/size
        public async Task<CloudSaveModels.ModelsBulkGetPlayerRecordSizeResponse> BulkGetSizeAsync(
            AdminUserRecordsBulkGetSizeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/users/bulk/records/size")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsBulkGetPlayerRecordSizeResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates or replaces player records in bulk</summary>
        /// <remarks>
        /// <para>Creates new player records or replaces existing ones in bulk for the specified namespace. Accepts up to 10 user IDs per request, with a total request size limit of 5 MB. For optimal performance, keep the request under 250 KB.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLOUDSAVE:RECORD [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the player record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkUpdateByKey — Creates or replaces player records in bulk
        // PUT /cloudsave/v1/admin/namespaces/{namespace}/users/records/{key}/bulk
        public async Task<List<CloudSaveModels.ModelsBulkUpdatePlayerRecordByKeyResponse>> BulkUpdateByKeyAsync(
            AdminUserRecordsBulkUpdateByKeyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/users/records/{key}/bulk")
                .WithPathParam("key", req.Key)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<CloudSaveModels.ModelsBulkUpdatePlayerRecordByKeyResponse>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves player records by user IDs in bulk</summary>
        /// <remarks>
        /// <para>Retrieves player record keys and values in bulk for the specified namespace. Accepts up to 20 user IDs per request.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLOUDSAVE:RECORD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the player record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkGetByKey — Retrieves player records by user IDs in bulk
        // POST /cloudsave/v1/admin/namespaces/{namespace}/users/records/{key}/bulk
        public async Task<CloudSaveModels.ModelsBulkGetPlayerRecordResponse> BulkGetByKeyAsync(
            AdminUserRecordsBulkGetByKeyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/users/records/{key}/bulk")
                .WithPathParam("key", req.Key)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsBulkGetPlayerRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates or replaces a player private record with optimistic concurrency control</summary>
        /// <remarks>
        /// <para>Creates a new player private record or replaces an existing one for the specified user. Uses optimistic concurrency control: include the `updatedAt` timestamp from the latest fetch; if the record has changed since then, the server returns 412 and the client must re-fetch and retry.</para>
        /// <para>The `set_by` field controls which party can update the record: `SERVER` allows only server-side writes; `CLIENT` allows both. Defaults to `CLIENT`.</para>
        /// <para>`__META` is a reserved field name; do not use it in record values.</para>
        /// <para>For optimal performance, keep the record under 250 KB.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CLOUDSAVE:RECORD [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the player record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>responseBody: Flag to tell the service to return non empty response</description></item>
        /// </list>
        /// </remarks>
        // UpdateConcurrent — Creates or replaces a player private record with optimistic concurrency control
        // PUT /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/concurrent/records/{key}
        public async Task<CloudSaveModels.ModelsPlayerRecordConcurrentUpdateResponse> UpdateConcurrentAsync(
            AdminUserRecordsUpdateConcurrentRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/concurrent/records/{key}")
                .WithPathParam("key", req.Key)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("responseBody", req.ResponseBody?.ToString().ToLower())
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsPlayerRecordConcurrentUpdateResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates or replaces a player public record with optimistic concurrency control</summary>
        /// <remarks>
        /// <para>Creates a new player public record or replaces an existing one for the specified user. Uses optimistic concurrency control: include the `updatedAt` timestamp from the latest fetch; if the record has changed since then, the server returns 412 and the client must re-fetch and retry.</para>
        /// <para>The `set_by` field controls which party can update the record: `SERVER` allows only server-side writes; `CLIENT` allows both. Defaults to `CLIENT`.</para>
        /// <para>`__META` is a reserved field name; do not use it in record values.</para>
        /// <para>For optimal performance, keep the record under 250 KB.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:PUBLIC:CLOUDSAVE:RECORD [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the player record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>responseBody: Flag to tell the service to return non empty response</description></item>
        /// </list>
        /// </remarks>
        // UpdateConcurrentPublic — Creates or replaces a player public record with optimistic concurrency control
        // PUT /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/concurrent/records/{key}/public
        public async Task<CloudSaveModels.ModelsPlayerRecordConcurrentUpdateResponse> UpdateConcurrentPublicAsync(
            AdminUserRecordsUpdateConcurrentPublicRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/concurrent/records/{key}/public")
                .WithPathParam("key", req.Key)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("responseBody", req.ResponseBody?.ToString().ToLower())
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsPlayerRecordConcurrentUpdateResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists player record keys</summary>
        /// <remarks>
        /// <para>Lists player record keys for a user in the specified namespace. Supports pagination using the `limit` and `offset` query parameters.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:RECORD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>query: Query, search player records by key</description></item>
        /// <item><description>tags: Filter list by tags, max 5 tags per request</description></item>
        /// </list>
        /// </remarks>
        // ListByUserId — Lists player record keys
        // GET /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/records
        public async Task<CloudSaveModels.ModelsListPlayerRecordKeysResponse> ListByUserIdAsync(
            AdminUserRecordsListByUserIdRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/records")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("query", req.Query)
                .WithQueryParamOptional("tags", req.Tags)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsListPlayerRecordKeysResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates or replaces player records in bulk</summary>
        /// <remarks>
        /// <para>Creates new player records or replaces existing ones in bulk for the specified user. Accepts up to 10 records per request, with a total request size limit of 5 MB. For optimal performance, keep the request under 250 KB.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:*:CLOUDSAVE:RECORD [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // BulkUpdate — Creates or replaces player records in bulk
        // PUT /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/records/bulk
        public async Task<List<CloudSaveModels.ModelsBulkUpdatePlayerRecordResponse>> BulkUpdateAsync(
            AdminUserRecordsBulkUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/records/bulk")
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

            return JsonConvert.DeserializeObject<List<CloudSaveModels.ModelsBulkUpdatePlayerRecordResponse>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves player records by record keys in bulk</summary>
        /// <remarks>
        /// <para>Retrieves player record keys and values in bulk for the specified user. Accepts up to 20 keys per request.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:*:CLOUDSAVE:RECORD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // BulkGet — Retrieves player records by record keys in bulk
        // POST /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/records/bulk
        public async Task<CloudSaveModels.ModelsBulkGetAdminPlayerRecordResponse> BulkGetAsync(
            AdminUserRecordsBulkGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/records/bulk")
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsBulkGetAdminPlayerRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a player record by key</summary>
        /// <remarks>
        /// <para>Get a record in user-level (arbitrary JSON data) by its key.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CLOUDSAVE:RECORD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the player record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a player record by key
        // GET /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/records/{key}
        public async Task<CloudSaveModels.ModelsPlayerRecordResponse> GetAsync(
            AdminUserRecordsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/records/{key}")
                .WithPathParam("key", req.Key)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsPlayerRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates or replaces a player record</summary>
        /// <remarks>
        /// <para>Creates a new player record or replaces an existing one for the specified user. Replace behavior overwrites the entire record with the new JSON.</para>
        /// <para>Include record metadata using the `__META` field in the record object. Supported metadata:</para>
        /// <para>- `set_by`: Controls which party can update the record. `SERVER` allows only server-side writes; `CLIENT` allows both. Defaults to `CLIENT`.</para>
        /// <para>- `is_public`: Whether the record is publicly readable. Defaults to `false`.</para>
        /// <para>- `tags`: Array of strings for categorising the record.</para>
        /// <para>For optimal performance, keep the record under 250 KB.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CLOUDSAVE:RECORD [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the player record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Update — Creates or replaces a player record
        // PUT /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/records/{key}
        public async Task<CloudSaveModels.ModelsPlayerRecordResponse> UpdateAsync(
            AdminUserRecordsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/records/{key}")
                .WithPathParam("key", req.Key)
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsPlayerRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates or appends a player record</summary>
        /// <remarks>
        /// <para>Creates a new player record or appends to an existing one for the specified user. Append behavior merges JSON objects recursively: the merge preserves existing keys and adds new ones.</para>
        /// <para>Include record metadata using the `__META` field in the record object. Supported metadata:</para>
        /// <para>- `set_by`: Controls which party can update the record. `SERVER` allows only server-side writes; `CLIENT` allows both. Defaults to `CLIENT`.</para>
        /// <para>- `is_public`: Whether the record is publicly readable. Defaults to `false`.</para>
        /// <para>- `tags`: Array of strings for categorising the record.</para>
        /// <para>For optimal performance, keep the record under 250 KB.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CLOUDSAVE:RECORD [CREATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the player record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates or appends a player record
        // POST /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/records/{key}
        public async Task<CloudSaveModels.ModelsPlayerRecordResponse> CreateAsync(
            AdminUserRecordsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/records/{key}")
                .WithPathParam("key", req.Key)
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsPlayerRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a player record</summary>
        /// <remarks>
        /// <para>Delete a record (arbitrary JSON data) in user-level with given key.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CLOUDSAVE:RECORD [DELETE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the player record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a player record
        // DELETE /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/records/{key}
        public async Task DeleteAsync(
            AdminUserRecordsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/records/{key}")
                .WithPathParam("key", req.Key)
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

        /// <summary>Retrieves a player public record</summary>
        /// <remarks>
        /// <para>Get a record in user-level (arbitrary JSON data) by its key.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:PUBLIC:CLOUDSAVE:RECORD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the player record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GetPublic — Retrieves a player public record
        // GET /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/records/{key}/public
        public async Task<CloudSaveModels.ModelsPlayerRecordResponse> GetPublicAsync(
            AdminUserRecordsGetPublicRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/records/{key}/public")
                .WithPathParam("key", req.Key)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsPlayerRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates or replaces a player public record</summary>
        /// <remarks>
        /// <para>Creates a new player public record or replaces an existing one. Replace behavior overwrites the entire record with the new JSON. Deprecated. Use the POST or PUT player record operations with `__META` instead.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:PUBLIC:CLOUDSAVE:RECORD [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the player record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // UpdatePublic — Creates or replaces a player public record
        // PUT /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/records/{key}/public
        public async Task<CloudSaveModels.ModelsPlayerRecordResponse> UpdatePublicAsync(
            AdminUserRecordsUpdatePublicRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/records/{key}/public")
                .WithPathParam("key", req.Key)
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsPlayerRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates or appends a player public record</summary>
        /// <remarks>
        /// <para>Creates a new player public record or appends to an existing one. Append behavior merges new JSON keys into the existing record without removing existing keys. Deprecated. Use the POST or PUT player record operations with `__META` instead.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:PUBLIC:CLOUDSAVE:RECORD [CREATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the player record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // CreatePublic — Creates or appends a player public record
        // POST /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/records/{key}/public
        public async Task<CloudSaveModels.ModelsPlayerRecordResponse> CreatePublicAsync(
            AdminUserRecordsCreatePublicRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/records/{key}/public")
                .WithPathParam("key", req.Key)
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsPlayerRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a player public record</summary>
        /// <remarks>
        /// <para>Deletes a player public record. Deprecated. Use the POST or PUT player record operations with `__META` instead.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:PUBLIC:CLOUDSAVE:RECORD [DELETE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the player record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // DeletePublic — Deletes a player public record
        // DELETE /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/records/{key}/public
        public async Task DeletePublicAsync(
            AdminUserRecordsDeletePublicRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/records/{key}/public")
                .WithPathParam("key", req.Key)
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

        /// <summary>Retrieves the size of a player record</summary>
        /// <remarks>
        /// <para>Returns the storage size in bytes of the specified player record. Useful for quota management and storage monitoring.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CLOUDSAVE:RECORD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the player record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GetSize — Retrieves the size of a player record
        // GET /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/records/{key}/size
        public async Task<CloudSaveModels.ModelsPlayerRecordSizeResponse> GetSizeAsync(
            AdminUserRecordsGetSizeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/records/{key}/size")
                .WithPathParam("key", req.Key)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsPlayerRecordSizeResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}