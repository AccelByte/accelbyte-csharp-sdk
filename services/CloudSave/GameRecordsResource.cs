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




    // GameRecordsUpdateConcurrentRequest — Creates or replaces a game record with optimistic concurrency control
    // PUT /cloudsave/v1/namespaces/{namespace}/concurrent/records/{key}
    public class GameRecordsUpdateConcurrentRequest
    {
        // Required
        public string Key { get; }
        public CloudSaveModels.ModelsConcurrentRecordRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public GameRecordsUpdateConcurrentRequest(string key, CloudSaveModels.ModelsConcurrentRecordRequest body)
        {
            Key = key;
            Body = body;
        }
    }

    // GameRecordsBulkGetRequest — Retrieves game records in bulk
    // POST /cloudsave/v1/namespaces/{namespace}/records/bulk
    public class GameRecordsBulkGetRequest
    {
        // Required
        public CloudSaveModels.ModelsBulkGetGameRecordRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public GameRecordsBulkGetRequest(CloudSaveModels.ModelsBulkGetGameRecordRequest body)
        {
            Body = body;
        }
    }

    // GameRecordsGetRequest — Retrieves a game record
    // GET /cloudsave/v1/namespaces/{namespace}/records/{key}
    public class GameRecordsGetRequest
    {
        // Required
        public string Key { get; }

        // Optional
        public string Namespace { get; set; }

        public GameRecordsGetRequest(string key)
        {
            Key = key;
        }
    }

    // GameRecordsUpdateRequest — Creates or replaces a game record
    // PUT /cloudsave/v1/namespaces/{namespace}/records/{key}
    public class GameRecordsUpdateRequest
    {
        // Required
        public string Key { get; }
        public CloudSaveModels.ModelsGameRecordRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public GameRecordsUpdateRequest(string key, CloudSaveModels.ModelsGameRecordRequest body)
        {
            Key = key;
            Body = body;
        }
    }

    // GameRecordsCreateRequest — Creates or appends a game record
    // POST /cloudsave/v1/namespaces/{namespace}/records/{key}
    public class GameRecordsCreateRequest
    {
        // Required
        public string Key { get; }
        public CloudSaveModels.ModelsGameRecordRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public GameRecordsCreateRequest(string key, CloudSaveModels.ModelsGameRecordRequest body)
        {
            Key = key;
            Body = body;
        }
    }

    // GameRecordsDeleteRequest — Deletes a game record
    // DELETE /cloudsave/v1/namespaces/{namespace}/records/{key}
    public class GameRecordsDeleteRequest
    {
        // Required
        public string Key { get; }

        // Optional
        public string Namespace { get; set; }

        public GameRecordsDeleteRequest(string key)
        {
            Key = key;
        }
    }


    // GameRecordsResource — public-scoped game-records operations.
    public class GameRecordsResource
    {
        private readonly IAccelByteInstance _sdk;

        public GameRecordsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Creates or replaces a game record with optimistic concurrency control</summary>
        /// <remarks>
        /// <para>Creates a new game record or replaces an existing one. Replace behavior overwrites the entire record with the new JSON. Uses optimistic concurrency control: include `updatedAt` from the current record; the server returns 412 if the record has changed since the last fetch. `__META` is a reserved field; the server ignores it if included. For optimal performance, keep the record under 250 KB.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:CLOUDSAVE:RECORD [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the game record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateConcurrent — Creates or replaces a game record with optimistic concurrency control
        // PUT /cloudsave/v1/namespaces/{namespace}/concurrent/records/{key}
        public async Task UpdateConcurrentAsync(
            GameRecordsUpdateConcurrentRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/cloudsave/v1/namespaces/{namespace}/concurrent/records/{key}")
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

        /// <summary>Retrieves game records in bulk</summary>
        /// <remarks>
        /// <para>Retrieves up to 20 game records by key in a single request.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:CLOUDSAVE:RECORD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkGet — Retrieves game records in bulk
        // POST /cloudsave/v1/namespaces/{namespace}/records/bulk
        public async Task<CloudSaveModels.ModelsBulkGetGameRecordResponse> BulkGetAsync(
            GameRecordsBulkGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/cloudsave/v1/namespaces/{namespace}/records/bulk")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsBulkGetGameRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a game record</summary>
        /// <remarks>
        /// <para>Get game record by its key.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:CLOUDSAVE:RECORD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the game record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a game record
        // GET /cloudsave/v1/namespaces/{namespace}/records/{key}
        public async Task<CloudSaveModels.ModelsGameRecordResponse> GetAsync(
            GameRecordsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/cloudsave/v1/namespaces/{namespace}/records/{key}")
                .WithPathParam("key", req.Key)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsGameRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates or replaces a game record</summary>
        /// <remarks>
        /// <para>Creates a new game record or replaces an existing one. Replace behavior overwrites the entire record with the new JSON. `__META` is a reserved field; the server ignores it if included. For optimal performance, keep the record under 250 KB.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:CLOUDSAVE:RECORD [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the game record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Creates or replaces a game record
        // PUT /cloudsave/v1/namespaces/{namespace}/records/{key}
        public async Task<CloudSaveModels.ModelsGameRecordResponse> UpdateAsync(
            GameRecordsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/cloudsave/v1/namespaces/{namespace}/records/{key}")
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsGameRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates or appends a game record</summary>
        /// <remarks>
        /// <para>Creates a new game record or appends to an existing one. Append behavior merges new JSON keys into the existing record without removing existing keys. `__META` is a reserved field; the server ignores it if included. For optimal performance, keep the record under 250 KB.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:CLOUDSAVE:RECORD [CREATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the game record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates or appends a game record
        // POST /cloudsave/v1/namespaces/{namespace}/records/{key}
        public async Task<CloudSaveModels.ModelsGameRecordResponse> CreateAsync(
            GameRecordsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/cloudsave/v1/namespaces/{namespace}/records/{key}")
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsGameRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a game record</summary>
        /// <remarks>
        /// <para>Deletes a game record by its key.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:CLOUDSAVE:RECORD [DELETE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the game record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a game record
        // DELETE /cloudsave/v1/namespaces/{namespace}/records/{key}
        public async Task DeleteAsync(
            GameRecordsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/cloudsave/v1/namespaces/{namespace}/records/{key}")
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

    }

    // AdminGameRecordsUpdateConcurrentRequest — Creates or replaces a game record with optimistic concurrency control
    // PUT /cloudsave/v1/admin/namespaces/{namespace}/concurrent/records/{key}
    public class AdminGameRecordsUpdateConcurrentRequest
    {
        // Required
        public string Key { get; }
        public CloudSaveModels.ModelsAdminConcurrentRecordRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGameRecordsUpdateConcurrentRequest(string key, CloudSaveModels.ModelsAdminConcurrentRecordRequest body)
        {
            Key = key;
            Body = body;
        }
    }

    // AdminGameRecordsListRequest — Lists game record keys
    // GET /cloudsave/v1/admin/namespaces/{namespace}/records
    public class AdminGameRecordsListRequest
    {
        // Required
        public long Limit { get; }
        public long Offset { get; }

        // Optional
        public string Namespace { get; set; }
        public string Query { get; set; }
        public List<string> Tags { get; set; }

        public AdminGameRecordsListRequest(long limit, long offset)
        {
            Limit = limit;
            Offset = offset;
        }
    }

    // AdminGameRecordsGetRequest — Retrieves a game record by key
    // GET /cloudsave/v1/admin/namespaces/{namespace}/records/{key}
    public class AdminGameRecordsGetRequest
    {
        // Required
        public string Key { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGameRecordsGetRequest(string key)
        {
            Key = key;
        }
    }

    // AdminGameRecordsUpdateRequest — Creates or replaces a game record
    // PUT /cloudsave/v1/admin/namespaces/{namespace}/records/{key}
    public class AdminGameRecordsUpdateRequest
    {
        // Required
        public string Key { get; }
        public CloudSaveModels.ModelsGameRecordRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGameRecordsUpdateRequest(string key, CloudSaveModels.ModelsGameRecordRequest body)
        {
            Key = key;
            Body = body;
        }
    }

    // AdminGameRecordsCreateRequest — Creates or appends a game record
    // POST /cloudsave/v1/admin/namespaces/{namespace}/records/{key}
    public class AdminGameRecordsCreateRequest
    {
        // Required
        public string Key { get; }
        public CloudSaveModels.ModelsGameRecordRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGameRecordsCreateRequest(string key, CloudSaveModels.ModelsGameRecordRequest body)
        {
            Key = key;
            Body = body;
        }
    }

    // AdminGameRecordsDeleteRequest — Deletes a game record
    // DELETE /cloudsave/v1/admin/namespaces/{namespace}/records/{key}
    public class AdminGameRecordsDeleteRequest
    {
        // Required
        public string Key { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGameRecordsDeleteRequest(string key)
        {
            Key = key;
        }
    }

    // AdminGameRecordsDeleteTtlRequest — Deletes the TTL configuration for a game record
    // DELETE /cloudsave/v1/admin/namespaces/{namespace}/records/{key}/ttl
    public class AdminGameRecordsDeleteTtlRequest
    {
        // Required
        public string Key { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGameRecordsDeleteTtlRequest(string key)
        {
            Key = key;
        }
    }


    // AdminGameRecordsResource — admin-scoped game-records operations.
    public class AdminGameRecordsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminGameRecordsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Creates or replaces a game record with optimistic concurrency control</summary>
        /// <remarks>
        /// <para>Creates a new game record or replaces an existing one for the specified namespace. Uses optimistic concurrency control: include the `updatedAt` timestamp from the latest fetch; if the record has changed since then, the server returns 412 and the client must re-fetch and retry.</para>
        /// <para>The `set_by` field controls which party can update the record: `SERVER` allows only server-side writes; `CLIENT` allows both client and server writes. Defaults to `CLIENT`.</para>
        /// <para>`__META` is a reserved field name; do not use it in record values.</para>
        /// <para>For optimal performance, keep the record under 250 KB.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLOUDSAVE:RECORD [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the game record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateConcurrent — Creates or replaces a game record with optimistic concurrency control
        // PUT /cloudsave/v1/admin/namespaces/{namespace}/concurrent/records/{key}
        public async Task UpdateConcurrentAsync(
            AdminGameRecordsUpdateConcurrentRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/concurrent/records/{key}")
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

        /// <summary>Lists game record keys</summary>
        /// <remarks>
        /// <para>Lists game record keys for the specified namespace. Supports pagination using the `limit` and `offset` query parameters.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLOUDSAVE:RECORD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>query: Query, search game records by key</description></item>
        /// <item><description>tags: Filter list by tags, max 5 tags per request</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // List — Lists game record keys
        // GET /cloudsave/v1/admin/namespaces/{namespace}/records
        public async Task<CloudSaveModels.ModelsListGameRecordKeysResponse> ListAsync(
            AdminGameRecordsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/records")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("limit", req.Limit.ToString())
                .WithQueryParam("offset", req.Offset.ToString())
                .WithQueryParamOptional("query", req.Query)
                .WithQueryParamOptional("tags", req.Tags)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsListGameRecordKeysResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a game record by key</summary>
        /// <remarks>
        /// <para>Get a record by its key in namespace-level.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLOUDSAVE:RECORD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the game record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a game record by key
        // GET /cloudsave/v1/admin/namespaces/{namespace}/records/{key}
        public async Task<CloudSaveModels.ModelsGameRecordAdminResponse> GetAsync(
            AdminGameRecordsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/records/{key}")
                .WithPathParam("key", req.Key)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsGameRecordAdminResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates or replaces a game record</summary>
        /// <remarks>
        /// <para>Creates a new game record or replaces an existing one for the specified namespace. Replace behavior overwrites the entire record with the new JSON.</para>
        /// <para>Include record metadata using the `__META` field in the record object. Supported metadata:</para>
        /// <para>- `set_by`: Controls which party can update the record. `SERVER` allows only server-side writes; `CLIENT` allows both. Defaults to `CLIENT`.</para>
        /// <para>- `ttl_config`: TTL configuration; set `action` to `DELETE` to remove the record when it expires.</para>
        /// <para>- `tags`: Array of strings for categorising the record.</para>
        /// <para>For optimal performance, keep the record under 250 KB.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLOUDSAVE:RECORD [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the game record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Creates or replaces a game record
        // PUT /cloudsave/v1/admin/namespaces/{namespace}/records/{key}
        public async Task<CloudSaveModels.ModelsGameRecordAdminResponse> UpdateAsync(
            AdminGameRecordsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/records/{key}")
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsGameRecordAdminResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates or appends a game record</summary>
        /// <remarks>
        /// <para>Creates a new game record or appends to an existing one for the specified namespace. Append behavior merges JSON objects recursively: the merge preserves existing keys and adds new ones.</para>
        /// <para>Include record metadata using the `__META` field in the record object. Supported metadata:</para>
        /// <para>- `set_by`: Controls which party can update the record. `SERVER` allows only server-side writes; `CLIENT` allows both. Defaults to `CLIENT`.</para>
        /// <para>- `ttl_config`: TTL configuration; set `action` to `DELETE` to remove the record when it expires.</para>
        /// <para>- `tags`: Array of strings for categorising the record.</para>
        /// <para>For optimal performance, keep the record under 250 KB.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLOUDSAVE:RECORD [CREATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the game record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates or appends a game record
        // POST /cloudsave/v1/admin/namespaces/{namespace}/records/{key}
        public async Task<CloudSaveModels.ModelsGameRecordAdminResponse> CreateAsync(
            AdminGameRecordsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/records/{key}")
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsGameRecordAdminResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a game record</summary>
        /// <remarks>
        /// <para>Permanently deletes the specified game record from the namespace. This action cannot be undone.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLOUDSAVE:RECORD [DELETE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the game record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a game record
        // DELETE /cloudsave/v1/admin/namespaces/{namespace}/records/{key}
        public async Task DeleteAsync(
            AdminGameRecordsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/records/{key}")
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

        /// <summary>Deletes the TTL configuration for a game record</summary>
        /// <remarks>
        /// <para>Removes the TTL configuration for the specified game record. Once removed, the record will no longer expire automatically.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLOUDSAVE:RECORD [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the game record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // DeleteTtl — Deletes the TTL configuration for a game record
        // DELETE /cloudsave/v1/admin/namespaces/{namespace}/records/{key}/ttl
        public async Task DeleteTtlAsync(
            AdminGameRecordsDeleteTtlRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/records/{key}/ttl")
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

    }
}