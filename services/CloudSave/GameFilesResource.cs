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




    // GameFilesListRequest — Lists game binary records
    // GET /cloudsave/v1/namespaces/{namespace}/binaries
    public class GameFilesListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string Query { get; set; }
        public List<string> Tags { get; set; }

        public GameFilesListRequest()
        {
        }
    }

    // GameFilesCreateRequest — Creates a game binary record
    // POST /cloudsave/v1/namespaces/{namespace}/binaries
    public class GameFilesCreateRequest
    {
        // Required
        public CloudSaveModels.ModelsPublicGameBinaryRecordCreate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public GameFilesCreateRequest(CloudSaveModels.ModelsPublicGameBinaryRecordCreate body)
        {
            Body = body;
        }
    }

    // GameFilesBulkGetRequest — Retrieves game binary records in bulk
    // POST /cloudsave/v1/namespaces/{namespace}/binaries/bulk
    public class GameFilesBulkGetRequest
    {
        // Required
        public CloudSaveModels.ModelsBulkGetGameRecordRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public GameFilesBulkGetRequest(CloudSaveModels.ModelsBulkGetGameRecordRequest body)
        {
            Body = body;
        }
    }

    // GameFilesGetRequest — Retrieves a game binary record
    // GET /cloudsave/v1/namespaces/{namespace}/binaries/{key}
    public class GameFilesGetRequest
    {
        // Required
        public string Key { get; }

        // Optional
        public string Namespace { get; set; }

        public GameFilesGetRequest(string key)
        {
            Key = key;
        }
    }

    // GameFilesUpdateRequest — Updates a game binary record file
    // PUT /cloudsave/v1/namespaces/{namespace}/binaries/{key}
    public class GameFilesUpdateRequest
    {
        // Required
        public string Key { get; }
        public CloudSaveModels.ModelsBinaryRecordRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public GameFilesUpdateRequest(string key, CloudSaveModels.ModelsBinaryRecordRequest body)
        {
            Key = key;
            Body = body;
        }
    }

    // GameFilesDeleteRequest — Deletes a game binary record
    // DELETE /cloudsave/v1/namespaces/{namespace}/binaries/{key}
    public class GameFilesDeleteRequest
    {
        // Required
        public string Key { get; }

        // Optional
        public string Namespace { get; set; }

        public GameFilesDeleteRequest(string key)
        {
            Key = key;
        }
    }

    // GameFilesGenerateUploadUrlRequest — Generates a presigned URL for uploading a game binary record
    // POST /cloudsave/v1/namespaces/{namespace}/binaries/{key}/presigned
    public class GameFilesGenerateUploadUrlRequest
    {
        // Required
        public string Key { get; }
        public CloudSaveModels.ModelsUploadBinaryRecordRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public GameFilesGenerateUploadUrlRequest(string key, CloudSaveModels.ModelsUploadBinaryRecordRequest body)
        {
            Key = key;
            Body = body;
        }
    }


    // GameFilesResource — public-scoped game-files operations.
    public class GameFilesResource
    {
        private readonly IAccelByteInstance _sdk;

        public GameFilesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists game binary records</summary>
        /// <remarks>
        /// <para>Lists game binary records in the namespace. Supports pagination using `offset` and `limit`, and filtering by tag or key substring using `tags` and `query`.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:CLOUDSAVE:RECORD [READ]</para>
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
        // List — Lists game binary records
        // GET /cloudsave/v1/namespaces/{namespace}/binaries
        public async Task<CloudSaveModels.ModelsListGameBinaryRecordsResponse> ListAsync(
            GameFilesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/cloudsave/v1/namespaces/{namespace}/binaries")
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsListGameBinaryRecordsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a game binary record</summary>
        /// <remarks>
        /// <para>Creates a game binary record with an associated file. The `key` must start and end with a letter or number, may contain hyphens, underscores, and dots as separators (not consecutive), and must not contain spaces. Supported file types: jpeg, jpg, png, bmp, gif, mp3, webp, and bin.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:CLOUDSAVE:RECORD [CREATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a game binary record
        // POST /cloudsave/v1/namespaces/{namespace}/binaries
        public async Task<CloudSaveModels.ModelsUploadBinaryRecordResponse> CreateAsync(
            GameFilesCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/cloudsave/v1/namespaces/{namespace}/binaries")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsUploadBinaryRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves game binary records in bulk</summary>
        /// <remarks>
        /// <para>Retrieves up to 20 game binary records by key in a single request.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkGet — Retrieves game binary records in bulk
        // POST /cloudsave/v1/namespaces/{namespace}/binaries/bulk
        public async Task<CloudSaveModels.ModelsBulkGetGameBinaryRecordResponse> BulkGetAsync(
            GameFilesBulkGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/cloudsave/v1/namespaces/{namespace}/binaries/bulk")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsBulkGetGameBinaryRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a game binary record</summary>
        /// <remarks>
        /// <para>Get a game binary record by its key.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:CLOUDSAVE:RECORD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the binary record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a game binary record
        // GET /cloudsave/v1/namespaces/{namespace}/binaries/{key}
        public async Task<CloudSaveModels.ModelsGameBinaryRecordResponse> GetAsync(
            GameFilesGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/cloudsave/v1/namespaces/{namespace}/binaries/{key}")
                .WithPathParam("key", req.Key)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsGameBinaryRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a game binary record file</summary>
        /// <remarks>
        /// <para>Updates a game binary record file by its key.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:CLOUDSAVE:RECORD [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the binary record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a game binary record file
        // PUT /cloudsave/v1/namespaces/{namespace}/binaries/{key}
        public async Task<CloudSaveModels.ModelsGameBinaryRecordResponse> UpdateAsync(
            GameFilesUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/cloudsave/v1/namespaces/{namespace}/binaries/{key}")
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsGameBinaryRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a game binary record</summary>
        /// <remarks>
        /// <para>Delete a game binary record.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:CLOUDSAVE:RECORD [DELETE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the binary record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a game binary record
        // DELETE /cloudsave/v1/namespaces/{namespace}/binaries/{key}
        public async Task DeleteAsync(
            GameFilesDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/cloudsave/v1/namespaces/{namespace}/binaries/{key}")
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

        /// <summary>Generates a presigned URL for uploading a game binary record</summary>
        /// <remarks>
        /// <para>Request presigned URL to upload the binary record to s3.</para>
        /// <para>Other detail info:</para>
        /// <para>Supported file types: jpeg, jpg, png, bmp, gif, mp3, webp, and bin.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:CLOUDSAVE:RECORD [CREATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the binary record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GenerateUploadUrl — Generates a presigned URL for uploading a game binary record
        // POST /cloudsave/v1/namespaces/{namespace}/binaries/{key}/presigned
        public async Task<CloudSaveModels.ModelsUploadBinaryRecordResponse> GenerateUploadUrlAsync(
            GameFilesGenerateUploadUrlRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/cloudsave/v1/namespaces/{namespace}/binaries/{key}/presigned")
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsUploadBinaryRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminGameFilesListRequest — Lists game binary records
    // GET /cloudsave/v1/admin/namespaces/{namespace}/binaries
    public class AdminGameFilesListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string Query { get; set; }
        public List<string> Tags { get; set; }

        public AdminGameFilesListRequest()
        {
        }
    }

    // AdminGameFilesCreateRequest — Creates a game binary record
    // POST /cloudsave/v1/admin/namespaces/{namespace}/binaries
    public class AdminGameFilesCreateRequest
    {
        // Required
        public CloudSaveModels.ModelsGameBinaryRecordCreate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGameFilesCreateRequest(CloudSaveModels.ModelsGameBinaryRecordCreate body)
        {
            Body = body;
        }
    }

    // AdminGameFilesGetRequest — Retrieves a game binary record by key
    // GET /cloudsave/v1/admin/namespaces/{namespace}/binaries/{key}
    public class AdminGameFilesGetRequest
    {
        // Required
        public string Key { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGameFilesGetRequest(string key)
        {
            Key = key;
        }
    }

    // AdminGameFilesUpdateRequest — Updates a game binary record file
    // PUT /cloudsave/v1/admin/namespaces/{namespace}/binaries/{key}
    public class AdminGameFilesUpdateRequest
    {
        // Required
        public string Key { get; }
        public CloudSaveModels.ModelsBinaryRecordRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGameFilesUpdateRequest(string key, CloudSaveModels.ModelsBinaryRecordRequest body)
        {
            Key = key;
            Body = body;
        }
    }

    // AdminGameFilesDeleteRequest — Deletes a game binary record
    // DELETE /cloudsave/v1/admin/namespaces/{namespace}/binaries/{key}
    public class AdminGameFilesDeleteRequest
    {
        // Required
        public string Key { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGameFilesDeleteRequest(string key)
        {
            Key = key;
        }
    }

    // AdminGameFilesUpdateMetadataRequest — Updates game binary record metadata
    // PUT /cloudsave/v1/admin/namespaces/{namespace}/binaries/{key}/metadata
    public class AdminGameFilesUpdateMetadataRequest
    {
        // Required
        public string Key { get; }
        public CloudSaveModels.ModelsGameBinaryRecordMetadataRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGameFilesUpdateMetadataRequest(string key, CloudSaveModels.ModelsGameBinaryRecordMetadataRequest body)
        {
            Key = key;
            Body = body;
        }
    }

    // AdminGameFilesGenerateUploadUrlRequest — Generates a presigned URL for uploading a game binary record
    // POST /cloudsave/v1/admin/namespaces/{namespace}/binaries/{key}/presigned
    public class AdminGameFilesGenerateUploadUrlRequest
    {
        // Required
        public string Key { get; }
        public CloudSaveModels.ModelsUploadBinaryRecordRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGameFilesGenerateUploadUrlRequest(string key, CloudSaveModels.ModelsUploadBinaryRecordRequest body)
        {
            Key = key;
            Body = body;
        }
    }

    // AdminGameFilesDeleteTtlRequest — Deletes the TTL configuration for a game binary record
    // DELETE /cloudsave/v1/admin/namespaces/{namespace}/binaries/{key}/ttl
    public class AdminGameFilesDeleteTtlRequest
    {
        // Required
        public string Key { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGameFilesDeleteTtlRequest(string key)
        {
            Key = key;
        }
    }


    // AdminGameFilesResource — admin-scoped game-files operations.
    public class AdminGameFilesResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminGameFilesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists game binary records</summary>
        /// <remarks>
        /// <para>Lists game binary records for the specified namespace. Supports pagination using the `limit` and `offset` query parameters.</para>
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
        // List — Lists game binary records
        // GET /cloudsave/v1/admin/namespaces/{namespace}/binaries
        public async Task<CloudSaveModels.ModelsListGameBinaryRecordsAdminResponse> ListAsync(
            AdminGameFilesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/binaries")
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsListGameBinaryRecordsAdminResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a game binary record</summary>
        /// <remarks>
        /// <para>Creates a game binary record for the specified namespace.</para>
        /// <para>The record key must start and end with a letter or number, may contain letters, numbers, hyphens (`-`), underscores (`_`), and dots (`.`), and must not contain spaces or consecutive separators.</para>
        /// <para>Supported file types: jpeg, jpg, png, bmp, gif, mp3, webp, and bin.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLOUDSAVE:RECORD [CREATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a game binary record
        // POST /cloudsave/v1/admin/namespaces/{namespace}/binaries
        public async Task<CloudSaveModels.ModelsUploadBinaryRecordResponse> CreateAsync(
            AdminGameFilesCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/binaries")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsUploadBinaryRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a game binary record by key</summary>
        /// <remarks>
        /// <para>Get a game binary record by its key.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLOUDSAVE:RECORD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the game binary record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a game binary record by key
        // GET /cloudsave/v1/admin/namespaces/{namespace}/binaries/{key}
        public async Task<CloudSaveModels.ModelsGameBinaryRecordAdminResponse> GetAsync(
            AdminGameFilesGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/binaries/{key}")
                .WithPathParam("key", req.Key)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsGameBinaryRecordAdminResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a game binary record file</summary>
        /// <remarks>
        /// <para>Updates a game binary record file by its key.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLOUDSAVE:RECORD [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the game binary record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a game binary record file
        // PUT /cloudsave/v1/admin/namespaces/{namespace}/binaries/{key}
        public async Task<CloudSaveModels.ModelsGameBinaryRecordAdminResponse> UpdateAsync(
            AdminGameFilesUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/binaries/{key}")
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsGameBinaryRecordAdminResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a game binary record</summary>
        /// <remarks>
        /// <para>Delete a game binary record.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLOUDSAVE:RECORD [DELETE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the game binary record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a game binary record
        // DELETE /cloudsave/v1/admin/namespaces/{namespace}/binaries/{key}
        public async Task DeleteAsync(
            AdminGameFilesDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/binaries/{key}")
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

        /// <summary>Updates game binary record metadata</summary>
        /// <remarks>
        /// <para>Updates a game binary record's metadata by its key.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLOUDSAVE:RECORD [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the game binary record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateMetadata — Updates game binary record metadata
        // PUT /cloudsave/v1/admin/namespaces/{namespace}/binaries/{key}/metadata
        public async Task<CloudSaveModels.ModelsGameBinaryRecordAdminResponse> UpdateMetadataAsync(
            AdminGameFilesUpdateMetadataRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/binaries/{key}/metadata")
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsGameBinaryRecordAdminResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Generates a presigned URL for uploading a game binary record</summary>
        /// <remarks>
        /// <para>Request presigned URL to upload the binary record to s3.</para>
        /// <para>Other detail info:</para>
        /// <para>Supported file types: jpeg, jpg, png, bmp, gif, mp3, webp, and bin.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLOUDSAVE:RECORD [CREATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the game binary record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GenerateUploadUrl — Generates a presigned URL for uploading a game binary record
        // POST /cloudsave/v1/admin/namespaces/{namespace}/binaries/{key}/presigned
        public async Task<CloudSaveModels.ModelsUploadBinaryRecordResponse> GenerateUploadUrlAsync(
            AdminGameFilesGenerateUploadUrlRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/binaries/{key}/presigned")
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsUploadBinaryRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes the TTL configuration for a game binary record</summary>
        /// <remarks>
        /// <para>Removes the TTL configuration for the specified game binary record. Once removed, the record will no longer expire automatically.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLOUDSAVE:RECORD [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the game binary record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // DeleteTtl — Deletes the TTL configuration for a game binary record
        // DELETE /cloudsave/v1/admin/namespaces/{namespace}/binaries/{key}/ttl
        public async Task DeleteTtlAsync(
            AdminGameFilesDeleteTtlRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/binaries/{key}/ttl")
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