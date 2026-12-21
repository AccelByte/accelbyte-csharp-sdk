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





    // AdminGameRecordsProtectedListRequest — Lists admin game record keys
    // GET /cloudsave/v1/admin/namespaces/{namespace}/adminrecords
    public class AdminGameRecordsProtectedListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string Query { get; set; }
        public List<string> Tags { get; set; }

        public AdminGameRecordsProtectedListRequest()
        {
        }
    }

    // AdminGameRecordsProtectedBulkGetRequest — Retrieves admin game records by keys in bulk
    // POST /cloudsave/v1/admin/namespaces/{namespace}/adminrecords/bulk
    public class AdminGameRecordsProtectedBulkGetRequest
    {
        // Required
        public CloudSaveModels.ModelsBulkGetAdminGameRecordRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGameRecordsProtectedBulkGetRequest(CloudSaveModels.ModelsBulkGetAdminGameRecordRequest body)
        {
            Body = body;
        }
    }

    // AdminGameRecordsProtectedGetRequest — Retrieves an admin game record by key
    // GET /cloudsave/v1/admin/namespaces/{namespace}/adminrecords/{key}
    public class AdminGameRecordsProtectedGetRequest
    {
        // Required
        public string Key { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGameRecordsProtectedGetRequest(string key)
        {
            Key = key;
        }
    }

    // AdminGameRecordsProtectedUpdateRequest — Creates or replaces an admin game record
    // PUT /cloudsave/v1/admin/namespaces/{namespace}/adminrecords/{key}
    public class AdminGameRecordsProtectedUpdateRequest
    {
        // Required
        public string Key { get; }
        public CloudSaveModels.ModelsAdminGameRecordRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGameRecordsProtectedUpdateRequest(string key, CloudSaveModels.ModelsAdminGameRecordRequest body)
        {
            Key = key;
            Body = body;
        }
    }

    // AdminGameRecordsProtectedCreateRequest — Creates or appends an admin game record
    // POST /cloudsave/v1/admin/namespaces/{namespace}/adminrecords/{key}
    public class AdminGameRecordsProtectedCreateRequest
    {
        // Required
        public string Key { get; }
        public CloudSaveModels.ModelsAdminGameRecordRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGameRecordsProtectedCreateRequest(string key, CloudSaveModels.ModelsAdminGameRecordRequest body)
        {
            Key = key;
            Body = body;
        }
    }

    // AdminGameRecordsProtectedDeleteRequest — Deletes an admin game record
    // DELETE /cloudsave/v1/admin/namespaces/{namespace}/adminrecords/{key}
    public class AdminGameRecordsProtectedDeleteRequest
    {
        // Required
        public string Key { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGameRecordsProtectedDeleteRequest(string key)
        {
            Key = key;
        }
    }

    // AdminGameRecordsProtectedDeleteTtlRequest — Deletes the TTL configuration for an admin game record
    // DELETE /cloudsave/v1/admin/namespaces/{namespace}/adminrecords/{key}/ttl
    public class AdminGameRecordsProtectedDeleteTtlRequest
    {
        // Required
        public string Key { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGameRecordsProtectedDeleteTtlRequest(string key)
        {
            Key = key;
        }
    }

    // AdminGameRecordsProtectedUpdateConcurrentRequest — Creates or replaces an admin game record with optimistic concurrency control
    // PUT /cloudsave/v1/admin/namespaces/{namespace}/concurrent/adminrecords/{key}
    public class AdminGameRecordsProtectedUpdateConcurrentRequest
    {
        // Required
        public string Key { get; }
        public CloudSaveModels.ModelsAdminGameConcurrentRecordRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGameRecordsProtectedUpdateConcurrentRequest(string key, CloudSaveModels.ModelsAdminGameConcurrentRecordRequest body)
        {
            Key = key;
            Body = body;
        }
    }


    // AdminGameRecordsProtectedResource — admin-scoped game-records-protected operations.
    public class AdminGameRecordsProtectedResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminGameRecordsProtectedResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists admin game record keys</summary>
        /// <remarks>
        /// <para>Lists admin game record keys for the specified namespace. Supports pagination using the `limit` and `offset` query parameters.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLOUDSAVE:RECORD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>query: Query, search game records by key</description></item>
        /// <item><description>tags: Filter list by tags, max 5 tags per request</description></item>
        /// </list>
        /// </remarks>
        // List — Lists admin game record keys
        // GET /cloudsave/v1/admin/namespaces/{namespace}/adminrecords
        public async Task<CloudSaveModels.ModelsListAdminGameRecordKeysResponse> ListAsync(
            AdminGameRecordsProtectedListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/adminrecords")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsListAdminGameRecordKeysResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves admin game records by keys in bulk</summary>
        /// <remarks>
        /// <para>Retrieves admin game records by keys in bulk. Accepts up to 20 keys per request.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLOUDSAVE:RECORD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkGet — Retrieves admin game records by keys in bulk
        // POST /cloudsave/v1/admin/namespaces/{namespace}/adminrecords/bulk
        public async Task<CloudSaveModels.ModelsBulkGetAdminGameRecordResponse> BulkGetAsync(
            AdminGameRecordsProtectedBulkGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/adminrecords/bulk")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsBulkGetAdminGameRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves an admin game record by key</summary>
        /// <remarks>
        /// <para>Get a record by its key in namespace-level.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLOUDSAVE:RECORD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the admin game record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves an admin game record by key
        // GET /cloudsave/v1/admin/namespaces/{namespace}/adminrecords/{key}
        public async Task<CloudSaveModels.ModelsAdminGameRecordResponse> GetAsync(
            AdminGameRecordsProtectedGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/adminrecords/{key}")
                .WithPathParam("key", req.Key)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsAdminGameRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates or replaces an admin game record</summary>
        /// <remarks>
        /// <para>Creates a new admin game record or replaces an existing one for the specified namespace. Replace behavior overwrites the entire record with the new JSON.</para>
        /// <para>Include record metadata using the `__META` field in the record object. Supported metadata:</para>
        /// <para>- `tags`: Array of strings for categorising the record.</para>
        /// <para>- `ttl_config`: TTL configuration; set `action` to `DELETE` to remove the record when it expires.</para>
        /// <para>For optimal performance, keep the record under 250 KB.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLOUDSAVE:RECORD [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the admin game record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Creates or replaces an admin game record
        // PUT /cloudsave/v1/admin/namespaces/{namespace}/adminrecords/{key}
        public async Task<CloudSaveModels.ModelsAdminGameRecordResponse> UpdateAsync(
            AdminGameRecordsProtectedUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/adminrecords/{key}")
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsAdminGameRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates or appends an admin game record</summary>
        /// <remarks>
        /// <para>Creates a new admin game record or appends to an existing one for the specified namespace. Append behavior merges JSON objects recursively: the merge preserves existing keys and adds new ones.</para>
        /// <para>Include record metadata using the `__META` field in the record object. Supported metadata:</para>
        /// <para>- `tags`: Array of strings for categorising the record.</para>
        /// <para>- `ttl_config`: TTL configuration; set `action` to `DELETE` to remove the record when it expires.</para>
        /// <para>For optimal performance, keep the record under 250 KB.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLOUDSAVE:RECORD [CREATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the admin game record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates or appends an admin game record
        // POST /cloudsave/v1/admin/namespaces/{namespace}/adminrecords/{key}
        public async Task<CloudSaveModels.ModelsAdminGameRecordResponse> CreateAsync(
            AdminGameRecordsProtectedCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/adminrecords/{key}")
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsAdminGameRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes an admin game record</summary>
        /// <remarks>
        /// <para>Permanently deletes the specified admin game record from the namespace. This action cannot be undone.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLOUDSAVE:RECORD [DELETE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the admin game record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes an admin game record
        // DELETE /cloudsave/v1/admin/namespaces/{namespace}/adminrecords/{key}
        public async Task DeleteAsync(
            AdminGameRecordsProtectedDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/adminrecords/{key}")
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

        /// <summary>Deletes the TTL configuration for an admin game record</summary>
        /// <remarks>
        /// <para>Removes the TTL configuration for the specified admin game record. Once removed, the record will no longer expire automatically.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLOUDSAVE:RECORD [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the admin game record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // DeleteTtl — Deletes the TTL configuration for an admin game record
        // DELETE /cloudsave/v1/admin/namespaces/{namespace}/adminrecords/{key}/ttl
        public async Task DeleteTtlAsync(
            AdminGameRecordsProtectedDeleteTtlRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/adminrecords/{key}/ttl")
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

        /// <summary>Creates or replaces an admin game record with optimistic concurrency control</summary>
        /// <remarks>
        /// <para>Creates a new admin game record or replaces an existing one for the specified namespace. Uses optimistic concurrency control: include the `updatedAt` timestamp from the latest fetch; if the record has changed since then, the server returns 412 and the client must re-fetch and retry.</para>
        /// <para>`__META` is a reserved field name; do not use it in record values.</para>
        /// <para>For optimal performance, keep the record under 250 KB.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLOUDSAVE:RECORD [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the admin game record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateConcurrent — Creates or replaces an admin game record with optimistic concurrency control
        // PUT /cloudsave/v1/admin/namespaces/{namespace}/concurrent/adminrecords/{key}
        public async Task UpdateConcurrentAsync(
            AdminGameRecordsProtectedUpdateConcurrentRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/concurrent/adminrecords/{key}")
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

            
        }

    }
}