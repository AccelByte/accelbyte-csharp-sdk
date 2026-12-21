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





    // AdminUserRecordsProtectedBulkGetByKeyRequest — Retrieves admin player records by user IDs in bulk
    // POST /cloudsave/v1/admin/namespaces/{namespace}/users/adminrecords/{key}/bulk
    public class AdminUserRecordsProtectedBulkGetByKeyRequest
    {
        // Required
        public string Key { get; }
        public CloudSaveModels.ModelsBulkUserIDsRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserRecordsProtectedBulkGetByKeyRequest(string key, CloudSaveModels.ModelsBulkUserIDsRequest body)
        {
            Key = key;
            Body = body;
        }
    }

    // AdminUserRecordsProtectedListRequest — Lists admin player record keys
    // GET /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/adminrecords
    public class AdminUserRecordsProtectedListRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string Query { get; set; }
        public List<string> Tags { get; set; }

        public AdminUserRecordsProtectedListRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminUserRecordsProtectedBulkGetRequest — Retrieves admin player records by key in bulk
    // POST /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/adminrecords/bulk
    public class AdminUserRecordsProtectedBulkGetRequest
    {
        // Required
        public string UserId { get; }
        public CloudSaveModels.ModelsBulkGetAdminPlayerRecordRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserRecordsProtectedBulkGetRequest(string userId, CloudSaveModels.ModelsBulkGetAdminPlayerRecordRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminUserRecordsProtectedGetRequest — Retrieves an admin player record by key
    // GET /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/adminrecords/{key}
    public class AdminUserRecordsProtectedGetRequest
    {
        // Required
        public string Key { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserRecordsProtectedGetRequest(string key, string userId)
        {
            Key = key;
            UserId = userId;
        }
    }

    // AdminUserRecordsProtectedUpdateRequest — Creates or replaces an admin player record
    // PUT /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/adminrecords/{key}
    public class AdminUserRecordsProtectedUpdateRequest
    {
        // Required
        public string Key { get; }
        public string UserId { get; }
        public CloudSaveModels.ModelsAdminPlayerRecordRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserRecordsProtectedUpdateRequest(string key, string userId, CloudSaveModels.ModelsAdminPlayerRecordRequest body)
        {
            Key = key;
            UserId = userId;
            Body = body;
        }
    }

    // AdminUserRecordsProtectedCreateRequest — Creates or appends an admin player record
    // POST /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/adminrecords/{key}
    public class AdminUserRecordsProtectedCreateRequest
    {
        // Required
        public string Key { get; }
        public string UserId { get; }
        public CloudSaveModels.ModelsAdminPlayerRecordRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserRecordsProtectedCreateRequest(string key, string userId, CloudSaveModels.ModelsAdminPlayerRecordRequest body)
        {
            Key = key;
            UserId = userId;
            Body = body;
        }
    }

    // AdminUserRecordsProtectedDeleteRequest — Deletes an admin player record
    // DELETE /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/adminrecords/{key}
    public class AdminUserRecordsProtectedDeleteRequest
    {
        // Required
        public string Key { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserRecordsProtectedDeleteRequest(string key, string userId)
        {
            Key = key;
            UserId = userId;
        }
    }

    // AdminUserRecordsProtectedUpdateConcurrentRequest — Creates or replaces an admin player record with optimistic concurrency control
    // PUT /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/concurrent/adminrecords/{key}
    public class AdminUserRecordsProtectedUpdateConcurrentRequest
    {
        // Required
        public string Key { get; }
        public string UserId { get; }
        public CloudSaveModels.ModelsAdminPlayerConcurrentRecordRequest Body { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? ResponseBody { get; set; }

        public AdminUserRecordsProtectedUpdateConcurrentRequest(string key, string userId, CloudSaveModels.ModelsAdminPlayerConcurrentRecordRequest body)
        {
            Key = key;
            UserId = userId;
            Body = body;
        }
    }


    // AdminUserRecordsProtectedResource — admin-scoped user-records-protected operations.
    public class AdminUserRecordsProtectedResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminUserRecordsProtectedResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves admin player records by user IDs in bulk</summary>
        /// <remarks>
        /// <para>Bulk get admin player record by userIds, max allowed 20 at a time.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLOUDSAVE:RECORD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the admin player record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkGetByKey — Retrieves admin player records by user IDs in bulk
        // POST /cloudsave/v1/admin/namespaces/{namespace}/users/adminrecords/{key}/bulk
        public async Task<CloudSaveModels.ModelsBulkGetAdminPlayerRecordResponse> BulkGetByKeyAsync(
            AdminUserRecordsProtectedBulkGetByKeyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/users/adminrecords/{key}/bulk")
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsBulkGetAdminPlayerRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists admin player record keys</summary>
        /// <remarks>
        /// <para>Lists admin player record keys for a user in the specified namespace. Supports pagination using the `limit` and `offset` query parameters.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CLOUDSAVE:RECORD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>query: Query, search admin player records by key</description></item>
        /// <item><description>tags: Filter list by tags, max 5 tags per request</description></item>
        /// </list>
        /// </remarks>
        // List — Lists admin player record keys
        // GET /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/adminrecords
        public async Task<CloudSaveModels.ModelsListAdminPlayerRecordKeysResponse> ListAsync(
            AdminUserRecordsProtectedListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/adminrecords")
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsListAdminPlayerRecordKeysResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves admin player records by key in bulk</summary>
        /// <remarks>
        /// <para>Retrieves admin player records by key for a user in bulk. Accepts up to 20 keys per request.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CLOUDSAVE:RECORD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // BulkGet — Retrieves admin player records by key in bulk
        // POST /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/adminrecords/bulk
        public async Task<CloudSaveModels.ModelsBulkGetAdminPlayerRecordResponse> BulkGetAsync(
            AdminUserRecordsProtectedBulkGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/adminrecords/bulk")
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

        /// <summary>Retrieves an admin player record by key</summary>
        /// <remarks>
        /// <para>Get a admin record in user-level (arbitrary JSON data) by its key.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CLOUDSAVE:RECORD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the admin player record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves an admin player record by key
        // GET /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/adminrecords/{key}
        public async Task<CloudSaveModels.ModelsAdminPlayerRecordResponse> GetAsync(
            AdminUserRecordsProtectedGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/adminrecords/{key}")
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsAdminPlayerRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates or replaces an admin player record</summary>
        /// <remarks>
        /// <para>Creates a new admin player record or replaces an existing one for the specified user. Replace behavior overwrites the entire record with the new JSON.</para>
        /// <para>Include record metadata using the `__META` field in the record object. Supported metadata:</para>
        /// <para>- `tags`: Array of strings for categorising the record.</para>
        /// <para>- `ttl_config`: TTL configuration; set `action` to `DELETE` to remove the record when it expires.</para>
        /// <para>For optimal performance, keep the record under 250 KB.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CLOUDSAVE:RECORD [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the admin player record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Update — Creates or replaces an admin player record
        // PUT /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/adminrecords/{key}
        public async Task<CloudSaveModels.ModelsAdminPlayerRecordResponse> UpdateAsync(
            AdminUserRecordsProtectedUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/adminrecords/{key}")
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsAdminPlayerRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates or appends an admin player record</summary>
        /// <remarks>
        /// <para>Creates a new admin player record or appends to an existing one for the specified user. Append behavior merges JSON objects recursively: the merge preserves existing keys and adds new ones.</para>
        /// <para>Include record metadata using the `__META` field in the record object. Supported metadata:</para>
        /// <para>- `tags`: Array of strings for categorising the record.</para>
        /// <para>- `ttl_config`: TTL configuration; set `action` to `DELETE` to remove the record when it expires.</para>
        /// <para>For optimal performance, keep the record under 250 KB.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CLOUDSAVE:RECORD [CREATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the admin player record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates or appends an admin player record
        // POST /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/adminrecords/{key}
        public async Task<CloudSaveModels.ModelsAdminPlayerRecordResponse> CreateAsync(
            AdminUserRecordsProtectedCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/adminrecords/{key}")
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsAdminPlayerRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes an admin player record</summary>
        /// <remarks>
        /// <para>Delete a record (arbitrary JSON data) in user-level with given key.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CLOUDSAVE:RECORD [DELETE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the admin player record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes an admin player record
        // DELETE /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/adminrecords/{key}
        public async Task DeleteAsync(
            AdminUserRecordsProtectedDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/adminrecords/{key}")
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

        /// <summary>Creates or replaces an admin player record with optimistic concurrency control</summary>
        /// <remarks>
        /// <para>Creates a new admin player record or replaces an existing one for the specified user. Uses optimistic concurrency control: include the `updatedAt` timestamp from the latest fetch; if the record has changed since then, the server returns 412 and the client must re-fetch and retry.</para>
        /// <para>`__META` is a reserved field name; do not use it in record values.</para>
        /// <para>For optimal performance, keep the record under 250 KB.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CLOUDSAVE:RECORD [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the admin player record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>responseBody: Flag to tell the service to return non empty response</description></item>
        /// </list>
        /// </remarks>
        // UpdateConcurrent — Creates or replaces an admin player record with optimistic concurrency control
        // PUT /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/concurrent/adminrecords/{key}
        public async Task<CloudSaveModels.ModelsPlayerRecordConcurrentUpdateResponse> UpdateConcurrentAsync(
            AdminUserRecordsProtectedUpdateConcurrentRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/concurrent/adminrecords/{key}")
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

    }
}