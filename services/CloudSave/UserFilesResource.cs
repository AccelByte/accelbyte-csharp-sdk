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




    // UserFilesBulkGetPublicByKeyRequest — Retrieves public binary records for players in bulk
    // POST /cloudsave/v1/namespaces/{namespace}/users/bulk/binaries/{key}/public
    public class UserFilesBulkGetPublicByKeyRequest
    {
        // Required
        public string Key { get; }
        public CloudSaveModels.ModelsBulkUserIDsRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UserFilesBulkGetPublicByKeyRequest(string key, CloudSaveModels.ModelsBulkUserIDsRequest body)
        {
            Key = key;
            Body = body;
        }
    }

    // UserFilesListRequest — Lists my binary records
    // GET /cloudsave/v1/namespaces/{namespace}/users/me/binaries
    public class UserFilesListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string Query { get; set; }
        public List<string> Tags { get; set; }

        public UserFilesListRequest()
        {
        }
    }

    // UserFilesBulkGetMyRequest — Retrieves binary records for the current user in bulk
    // POST /cloudsave/v1/namespaces/{namespace}/users/me/binaries/bulk
    public class UserFilesBulkGetMyRequest
    {
        // Required
        public CloudSaveModels.ModelsBulkGetPlayerRecordsRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UserFilesBulkGetMyRequest(CloudSaveModels.ModelsBulkGetPlayerRecordsRequest body)
        {
            Body = body;
        }
    }

    // UserFilesCreateRequest — Creates a player binary record
    // POST /cloudsave/v1/namespaces/{namespace}/users/{userId}/binaries
    public class UserFilesCreateRequest
    {
        // Required
        public string UserId { get; }
        public CloudSaveModels.ModelsPublicPlayerBinaryRecordCreate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UserFilesCreateRequest(string userId, CloudSaveModels.ModelsPublicPlayerBinaryRecordCreate body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // UserFilesListPublicRequest — Lists another player's public binary records
    // GET /cloudsave/v1/namespaces/{namespace}/users/{userId}/binaries/public
    public class UserFilesListPublicRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public List<string> Tags { get; set; }

        public UserFilesListPublicRequest(string userId)
        {
            UserId = userId;
        }
    }

    // UserFilesBulkGetPublicRequest — Retrieves public binary records for a player in bulk
    // POST /cloudsave/v1/namespaces/{namespace}/users/{userId}/binaries/public/bulk
    public class UserFilesBulkGetPublicRequest
    {
        // Required
        public string UserId { get; }
        public CloudSaveModels.ModelsBulkGetPlayerRecordsRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UserFilesBulkGetPublicRequest(string userId, CloudSaveModels.ModelsBulkGetPlayerRecordsRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // UserFilesGetRequest — Retrieves a player binary record
    // GET /cloudsave/v1/namespaces/{namespace}/users/{userId}/binaries/{key}
    public class UserFilesGetRequest
    {
        // Required
        public string Key { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public UserFilesGetRequest(string key, string userId)
        {
            Key = key;
            UserId = userId;
        }
    }

    // UserFilesUpdateRequest — Updates a player binary record file
    // PUT /cloudsave/v1/namespaces/{namespace}/users/{userId}/binaries/{key}
    public class UserFilesUpdateRequest
    {
        // Required
        public string Key { get; }
        public string UserId { get; }
        public CloudSaveModels.ModelsBinaryRecordRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UserFilesUpdateRequest(string key, string userId, CloudSaveModels.ModelsBinaryRecordRequest body)
        {
            Key = key;
            UserId = userId;
            Body = body;
        }
    }

    // UserFilesDeleteRequest — Deletes a player binary record
    // DELETE /cloudsave/v1/namespaces/{namespace}/users/{userId}/binaries/{key}
    public class UserFilesDeleteRequest
    {
        // Required
        public string Key { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public UserFilesDeleteRequest(string key, string userId)
        {
            Key = key;
            UserId = userId;
        }
    }

    // UserFilesUpdateMetadataRequest — Updates the metadata of a player binary record
    // PUT /cloudsave/v1/namespaces/{namespace}/users/{userId}/binaries/{key}/metadata
    public class UserFilesUpdateMetadataRequest
    {
        // Required
        public string Key { get; }
        public string UserId { get; }
        public CloudSaveModels.ModelsPlayerBinaryRecordMetadataPublicRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UserFilesUpdateMetadataRequest(string key, string userId, CloudSaveModels.ModelsPlayerBinaryRecordMetadataPublicRequest body)
        {
            Key = key;
            UserId = userId;
            Body = body;
        }
    }

    // UserFilesGenerateUploadUrlRequest — Generates a presigned URL for uploading a player binary record
    // POST /cloudsave/v1/namespaces/{namespace}/users/{userId}/binaries/{key}/presigned
    public class UserFilesGenerateUploadUrlRequest
    {
        // Required
        public string Key { get; }
        public string UserId { get; }
        public CloudSaveModels.ModelsUploadBinaryRecordRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UserFilesGenerateUploadUrlRequest(string key, string userId, CloudSaveModels.ModelsUploadBinaryRecordRequest body)
        {
            Key = key;
            UserId = userId;
            Body = body;
        }
    }

    // UserFilesGetPublicRequest — Retrieves a player's public binary record
    // GET /cloudsave/v1/namespaces/{namespace}/users/{userId}/binaries/{key}/public
    public class UserFilesGetPublicRequest
    {
        // Required
        public string Key { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public UserFilesGetPublicRequest(string key, string userId)
        {
            Key = key;
            UserId = userId;
        }
    }


    // UserFilesResource — public-scoped user-files operations.
    public class UserFilesResource
    {
        private readonly IAccelByteInstance _sdk;

        public UserFilesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves public binary records for players in bulk</summary>
        /// <remarks>
        /// <para>Retrieves a public binary record for up to 20 players by user ID. The response includes only records with `is_public=true`.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:PUBLIC:CLOUDSAVE:RECORD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the binary record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkGetPublicByKey — Retrieves public binary records for players in bulk
        // POST /cloudsave/v1/namespaces/{namespace}/users/bulk/binaries/{key}/public
        public async Task<CloudSaveModels.ModelsBulkGetPlayerBinaryRecordResponse> BulkGetPublicByKeyAsync(
            UserFilesBulkGetPublicByKeyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/cloudsave/v1/namespaces/{namespace}/users/bulk/binaries/{key}/public")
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsBulkGetPlayerBinaryRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists my binary records</summary>
        /// <remarks>
        /// <para>Lists the current user's binary records in the namespace. Supports pagination using `offset` and `limit`.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>query: Query, search player records by key</description></item>
        /// <item><description>tags: Filter list by tags, max 5 tags per request</description></item>
        /// </list>
        /// </remarks>
        // List — Lists my binary records
        // GET /cloudsave/v1/namespaces/{namespace}/users/me/binaries
        public async Task<CloudSaveModels.ModelsListPlayerBinaryRecordsResponse> ListAsync(
            UserFilesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/cloudsave/v1/namespaces/{namespace}/users/me/binaries")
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsListPlayerBinaryRecordsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves binary records for the current user in bulk</summary>
        /// <remarks>
        /// <para>Retrieves up to 20 binary records for the current user by key in a single request.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkGetMy — Retrieves binary records for the current user in bulk
        // POST /cloudsave/v1/namespaces/{namespace}/users/me/binaries/bulk
        public async Task<CloudSaveModels.ModelsBulkGetPlayerBinaryRecordResponse> BulkGetMyAsync(
            UserFilesBulkGetMyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/cloudsave/v1/namespaces/{namespace}/users/me/binaries/bulk")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsBulkGetPlayerBinaryRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a player binary record</summary>
        /// <remarks>
        /// <para>Creates a player binary record with an associated file. The `key` must start and end with a letter or number, may contain hyphens, underscores, and dots as separators (not consecutive), and must not contain spaces. Supported file types: jpeg, jpg, png, bmp, gif, mp3, webp, and bin.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CLOUDSAVE:RECORD [CREATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a player binary record
        // POST /cloudsave/v1/namespaces/{namespace}/users/{userId}/binaries
        public async Task<CloudSaveModels.ModelsUploadBinaryRecordResponse> CreateAsync(
            UserFilesCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/cloudsave/v1/namespaces/{namespace}/users/{userId}/binaries")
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsUploadBinaryRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists another player's public binary records</summary>
        /// <remarks>
        /// <para>Lists the public binary records of the specified player. The response includes only records with `is_public=true`. Supports pagination using `offset` and `limit`.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:PUBLIC:CLOUDSAVE:RECORD [READ]</para>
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
        // ListPublic — Lists another player's public binary records
        // GET /cloudsave/v1/namespaces/{namespace}/users/{userId}/binaries/public
        public async Task<CloudSaveModels.ModelsListPlayerBinaryRecordsResponse> ListPublicAsync(
            UserFilesListPublicRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/cloudsave/v1/namespaces/{namespace}/users/{userId}/binaries/public")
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsListPlayerBinaryRecordsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves public binary records for a player in bulk</summary>
        /// <remarks>
        /// <para>Retrieves up to 20 public binary records for the specified player by key in a single request.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:PUBLIC:CLOUDSAVE:RECORD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // BulkGetPublic — Retrieves public binary records for a player in bulk
        // POST /cloudsave/v1/namespaces/{namespace}/users/{userId}/binaries/public/bulk
        public async Task<CloudSaveModels.ModelsBulkGetPlayerBinaryRecordResponse> BulkGetPublicAsync(
            UserFilesBulkGetPublicRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/cloudsave/v1/namespaces/{namespace}/users/{userId}/binaries/public/bulk")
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsBulkGetPlayerBinaryRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a player binary record</summary>
        /// <remarks>
        /// <para>Returns a player binary record by its key.</para>
        /// <para>**Private Record**: Only the user who owns the record can retrieve it.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CLOUDSAVE:RECORD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the binary record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a player binary record
        // GET /cloudsave/v1/namespaces/{namespace}/users/{userId}/binaries/{key}
        public async Task<CloudSaveModels.ModelsPlayerBinaryRecordResponse> GetAsync(
            UserFilesGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/cloudsave/v1/namespaces/{namespace}/users/{userId}/binaries/{key}")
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsPlayerBinaryRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a player binary record file</summary>
        /// <remarks>
        /// <para>Updates a player binary record file by its key.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CLOUDSAVE:RECORD [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the binary record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a player binary record file
        // PUT /cloudsave/v1/namespaces/{namespace}/users/{userId}/binaries/{key}
        public async Task<CloudSaveModels.ModelsPlayerBinaryRecordResponse> UpdateAsync(
            UserFilesUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/cloudsave/v1/namespaces/{namespace}/users/{userId}/binaries/{key}")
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsPlayerBinaryRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a player binary record</summary>
        /// <remarks>
        /// <para>Deletes a player binary record by its key. Only the player who owns the record can delete it.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CLOUDSAVE:RECORD [DELETE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the binary record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a player binary record
        // DELETE /cloudsave/v1/namespaces/{namespace}/users/{userId}/binaries/{key}
        public async Task DeleteAsync(
            UserFilesDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/cloudsave/v1/namespaces/{namespace}/users/{userId}/binaries/{key}")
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

        /// <summary>Updates the metadata of a player binary record</summary>
        /// <remarks>
        /// <para>Updates a player binary record's metadata by its key.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CLOUDSAVE:RECORD [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the binary record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // UpdateMetadata — Updates the metadata of a player binary record
        // PUT /cloudsave/v1/namespaces/{namespace}/users/{userId}/binaries/{key}/metadata
        public async Task<CloudSaveModels.ModelsPlayerBinaryRecordResponse> UpdateMetadataAsync(
            UserFilesUpdateMetadataRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/cloudsave/v1/namespaces/{namespace}/users/{userId}/binaries/{key}/metadata")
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsPlayerBinaryRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Generates a presigned URL for uploading a player binary record</summary>
        /// <remarks>
        /// <para>Request presigned URL to upload the binary record to s3.</para>
        /// <para>Other detail info:</para>
        /// <para>Supported file types: jpeg, jpg, png, bmp, gif, mp3, webp, and bin.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CLOUDSAVE:RECORD [CREATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the binary record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GenerateUploadUrl — Generates a presigned URL for uploading a player binary record
        // POST /cloudsave/v1/namespaces/{namespace}/users/{userId}/binaries/{key}/presigned
        public async Task<CloudSaveModels.ModelsUploadBinaryRecordResponse> GenerateUploadUrlAsync(
            UserFilesGenerateUploadUrlRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/cloudsave/v1/namespaces/{namespace}/users/{userId}/binaries/{key}/presigned")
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsUploadBinaryRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a player's public binary record</summary>
        /// <remarks>
        /// <para>Retrieves a single public binary record of the specified player. Only records with `is_public=true` are accessible.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:PUBLIC:CLOUDSAVE:RECORD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the binary record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GetPublic — Retrieves a player's public binary record
        // GET /cloudsave/v1/namespaces/{namespace}/users/{userId}/binaries/{key}/public
        public async Task<CloudSaveModels.ModelsPlayerBinaryRecordResponse> GetPublicAsync(
            UserFilesGetPublicRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/cloudsave/v1/namespaces/{namespace}/users/{userId}/binaries/{key}/public")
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsPlayerBinaryRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminUserFilesListRequest — Lists player binary records
    // GET /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/binaries
    public class AdminUserFilesListRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string Query { get; set; }
        public List<string> Tags { get; set; }

        public AdminUserFilesListRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminUserFilesCreateRequest — Creates a player binary record
    // POST /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/binaries
    public class AdminUserFilesCreateRequest
    {
        // Required
        public string UserId { get; }
        public CloudSaveModels.ModelsPlayerBinaryRecordCreate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserFilesCreateRequest(string userId, CloudSaveModels.ModelsPlayerBinaryRecordCreate body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminUserFilesGetRequest — Retrieves a player binary record by key
    // GET /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/binaries/{key}
    public class AdminUserFilesGetRequest
    {
        // Required
        public string Key { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserFilesGetRequest(string key, string userId)
        {
            Key = key;
            UserId = userId;
        }
    }

    // AdminUserFilesUpdateRequest — Updates a player binary record file
    // PUT /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/binaries/{key}
    public class AdminUserFilesUpdateRequest
    {
        // Required
        public string Key { get; }
        public string UserId { get; }
        public CloudSaveModels.ModelsBinaryRecordRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserFilesUpdateRequest(string key, string userId, CloudSaveModels.ModelsBinaryRecordRequest body)
        {
            Key = key;
            UserId = userId;
            Body = body;
        }
    }

    // AdminUserFilesDeleteRequest — Deletes a player binary record
    // DELETE /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/binaries/{key}
    public class AdminUserFilesDeleteRequest
    {
        // Required
        public string Key { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserFilesDeleteRequest(string key, string userId)
        {
            Key = key;
            UserId = userId;
        }
    }

    // AdminUserFilesUpdateMetadataRequest — Updates player binary record metadata
    // PUT /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/binaries/{key}/metadata
    public class AdminUserFilesUpdateMetadataRequest
    {
        // Required
        public string Key { get; }
        public string UserId { get; }
        public CloudSaveModels.ModelsPlayerBinaryRecordMetadataRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserFilesUpdateMetadataRequest(string key, string userId, CloudSaveModels.ModelsPlayerBinaryRecordMetadataRequest body)
        {
            Key = key;
            UserId = userId;
            Body = body;
        }
    }

    // AdminUserFilesGenerateUploadUrlRequest — Generates a presigned URL for uploading a player binary record
    // POST /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/binaries/{key}/presigned
    public class AdminUserFilesGenerateUploadUrlRequest
    {
        // Required
        public string Key { get; }
        public string UserId { get; }
        public CloudSaveModels.ModelsUploadBinaryRecordRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserFilesGenerateUploadUrlRequest(string key, string userId, CloudSaveModels.ModelsUploadBinaryRecordRequest body)
        {
            Key = key;
            UserId = userId;
            Body = body;
        }
    }


    // AdminUserFilesResource — admin-scoped user-files operations.
    public class AdminUserFilesResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminUserFilesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists player binary records</summary>
        /// <remarks>
        /// <para>Lists player binary records for a user in the specified namespace. Supports pagination using the `limit` and `offset` query parameters.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CLOUDSAVE:RECORD [READ]</para>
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
        // List — Lists player binary records
        // GET /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/binaries
        public async Task<CloudSaveModels.ModelsListPlayerBinaryRecordsResponse> ListAsync(
            AdminUserFilesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/binaries")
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsListPlayerBinaryRecordsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a player binary record</summary>
        /// <remarks>
        /// <para>Creates a player binary record for the specified user.</para>
        /// <para>The record key must start and end with a letter or number, may contain letters, numbers, hyphens (`-`), underscores (`_`), and dots (`.`), and must not contain spaces or consecutive separators.</para>
        /// <para>Supported file types: jpeg, jpg, png, bmp, gif, mp3, webp, and bin.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CLOUDSAVE:RECORD [CREATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a player binary record
        // POST /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/binaries
        public async Task<CloudSaveModels.ModelsUploadBinaryRecordResponse> CreateAsync(
            AdminUserFilesCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/binaries")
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsUploadBinaryRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a player binary record by key</summary>
        /// <remarks>
        /// <para>Get a player binary record by its key.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CLOUDSAVE:RECORD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the player binary record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a player binary record by key
        // GET /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/binaries/{key}
        public async Task<CloudSaveModels.ModelsPlayerBinaryRecordResponse> GetAsync(
            AdminUserFilesGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/binaries/{key}")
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsPlayerBinaryRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a player binary record file</summary>
        /// <remarks>
        /// <para>Updates a player binary record file by its key.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CLOUDSAVE:RECORD [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the player binary record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a player binary record file
        // PUT /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/binaries/{key}
        public async Task<CloudSaveModels.ModelsPlayerBinaryRecordResponse> UpdateAsync(
            AdminUserFilesUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/binaries/{key}")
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsPlayerBinaryRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a player binary record</summary>
        /// <remarks>
        /// <para>Delete a player binary record.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CLOUDSAVE:RECORD [DELETE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the player binary record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a player binary record
        // DELETE /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/binaries/{key}
        public async Task DeleteAsync(
            AdminUserFilesDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/binaries/{key}")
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

        /// <summary>Updates player binary record metadata</summary>
        /// <remarks>
        /// <para>Updates a player binary record's metadata by its key.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CLOUDSAVE:RECORD [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the player binary record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // UpdateMetadata — Updates player binary record metadata
        // PUT /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/binaries/{key}/metadata
        public async Task<CloudSaveModels.ModelsPlayerBinaryRecordResponse> UpdateMetadataAsync(
            AdminUserFilesUpdateMetadataRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/binaries/{key}/metadata")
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsPlayerBinaryRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Generates a presigned URL for uploading a player binary record</summary>
        /// <remarks>
        /// <para>Request presigned URL to upload the binary record to s3.</para>
        /// <para>Other detail info:</para>
        /// <para>Supported file types: jpeg, jpg, png, bmp, gif, mp3, webp, and bin.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CLOUDSAVE:RECORD [CREATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>key: Unique key identifying the player binary record.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GenerateUploadUrl — Generates a presigned URL for uploading a player binary record
        // POST /cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/binaries/{key}/presigned
        public async Task<CloudSaveModels.ModelsUploadBinaryRecordResponse> GenerateUploadUrlAsync(
            AdminUserFilesGenerateUploadUrlRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/users/{userId}/binaries/{key}/presigned")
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

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsUploadBinaryRecordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}