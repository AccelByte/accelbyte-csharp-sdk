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
using ChatModels = AccelByte.SDK.Services.Chat.Models;

namespace AccelByte.SDK.Services.Chat
{





    // AdminProfanityQueryRequest — Queries the profanity word dictionary
    // GET /chat/v1/admin/profanity/namespaces/{namespace}/dictionary
    public class AdminProfanityQueryRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string FilterMask { get; set; }
        public bool? IncludeChildren { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string ParentId { get; set; }
        public string StartWith { get; set; }
        public string WordType { get; set; }

        public AdminProfanityQueryRequest()
        {
        }
    }

    // AdminProfanityCreateRequest — Adds a profanity word to the namespace dictionary
    // POST /chat/v1/admin/profanity/namespaces/{namespace}/dictionary
    public class AdminProfanityCreateRequest
    {
        // Required
        public ChatModels.ModelsDictionaryInsertRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminProfanityCreateRequest(ChatModels.ModelsDictionaryInsertRequest body)
        {
            Body = body;
        }
    }

    // AdminProfanityBulkCreateRequest — Adds profanity words to the namespace dictionary in bulk
    // POST /chat/v1/admin/profanity/namespaces/{namespace}/dictionary/bulk
    public class AdminProfanityBulkCreateRequest
    {
        // Required
        public ChatModels.ModelsDictionaryInsertBulkRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminProfanityBulkCreateRequest(ChatModels.ModelsDictionaryInsertBulkRequest body)
        {
            Body = body;
        }
    }

    // AdminProfanityExportRequest — Exports profanity words from the dictionary
    // GET /chat/v1/admin/profanity/namespaces/{namespace}/dictionary/export
    public class AdminProfanityExportRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminProfanityExportRequest()
        {
        }
    }

    // AdminProfanityListGroupsRequest — Lists profanity word groups
    // GET /chat/v1/admin/profanity/namespaces/{namespace}/dictionary/group
    public class AdminProfanityListGroupsRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminProfanityListGroupsRequest()
        {
        }
    }

    // AdminProfanityImportRequest — Imports profanity words from a file
    // POST /chat/v1/admin/profanity/namespaces/{namespace}/dictionary/import
    public class AdminProfanityImportRequest
    {
        // Required
        public System.IO.Stream File { get; }

        // Optional
        public string Namespace { get; set; }
        public string Action { get; set; }
        public bool? ShowResult { get; set; }

        public AdminProfanityImportRequest(System.IO.Stream file)
        {
            File = file;
        }
    }

    // AdminProfanityUpdateRequest — Updates a profanity word in the dictionary
    // PUT /chat/v1/admin/profanity/namespaces/{namespace}/dictionary/{id}
    public class AdminProfanityUpdateRequest
    {
        // Required
        public string Id { get; }
        public ChatModels.ModelsDictionaryUpdateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminProfanityUpdateRequest(string id, ChatModels.ModelsDictionaryUpdateRequest body)
        {
            Id = id;
            Body = body;
        }
    }

    // AdminProfanityDeleteRequest — Deletes a profanity word from the dictionary
    // DELETE /chat/v1/admin/profanity/namespaces/{namespace}/dictionary/{id}
    public class AdminProfanityDeleteRequest
    {
        // Required
        public string Id { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminProfanityDeleteRequest(string id)
        {
            Id = id;
        }
    }


    // AdminProfanityResource — admin-scoped profanity operations.
    public class AdminProfanityResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminProfanityResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Queries the profanity word dictionary</summary>
        /// <remarks>
        /// <para>Queries the profanity word dictionary for a namespace. Supports offset/limit pagination.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:PROFANITY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>filterMask: Glob pattern to filter words by.</description></item>
        /// <item><description>includeChildren: Include false positives and false negatives</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>parentId: Parent ID of the word</description></item>
        /// <item><description>startWith: Word start with</description></item>
        /// <item><description>wordType: The word classification. Valid values: PROFANITY, FALSEPOSITIVE, FALSENEGATIVE.</description></item>
        /// </list>
        /// </remarks>
        // Query — Queries the profanity word dictionary
        // GET /chat/v1/admin/profanity/namespaces/{namespace}/dictionary
        public async Task<ChatModels.ModelsDictionaryQueryResult> QueryAsync(
            AdminProfanityQueryRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/chat/v1/admin/profanity/namespaces/{namespace}/dictionary")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("filterMask", req.FilterMask)
                .WithQueryParamOptional("includeChildren", req.IncludeChildren?.ToString().ToLower())
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("parentId", req.ParentId)
                .WithQueryParamOptional("startWith", req.StartWith)
                .WithQueryParamOptional("wordType", req.WordType)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChatModels.ModelsDictionaryQueryResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Adds a profanity word to the namespace dictionary</summary>
        /// <remarks>
        /// <para>Insert new word for profanity censor</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:PROFANITY [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Adds a profanity word to the namespace dictionary
        // POST /chat/v1/admin/profanity/namespaces/{namespace}/dictionary
        public async Task<ChatModels.ModelsDictionary> CreateAsync(
            AdminProfanityCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/chat/v1/admin/profanity/namespaces/{namespace}/dictionary")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChatModels.ModelsDictionary>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Adds profanity words to the namespace dictionary in bulk</summary>
        /// <remarks>
        /// <para>Bulk insert new word for profanity censor</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:PROFANITY [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkCreate — Adds profanity words to the namespace dictionary in bulk
        // POST /chat/v1/admin/profanity/namespaces/{namespace}/dictionary/bulk
        public async Task BulkCreateAsync(
            AdminProfanityBulkCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/chat/v1/admin/profanity/namespaces/{namespace}/dictionary/bulk")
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

        /// <summary>Exports profanity words from the dictionary</summary>
        /// <remarks>
        /// <para>Export profanity words</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:PROFANITY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Export — Exports profanity words from the dictionary
        // GET /chat/v1/admin/profanity/namespaces/{namespace}/dictionary/export
        public async Task<ChatModels.ModelsDictionaryExport> ExportAsync(
            AdminProfanityExportRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/chat/v1/admin/profanity/namespaces/{namespace}/dictionary/export")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChatModels.ModelsDictionaryExport>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists profanity word groups</summary>
        /// <remarks>
        /// <para>Lists profanity word groups for a namespace. Supports offset/limit pagination.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:PROFANITY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListGroups — Lists profanity word groups
        // GET /chat/v1/admin/profanity/namespaces/{namespace}/dictionary/group
        public async Task<List<ChatModels.ModelsDictionaryGroup>> ListGroupsAsync(
            AdminProfanityListGroupsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/chat/v1/admin/profanity/namespaces/{namespace}/dictionary/group")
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

            return JsonConvert.DeserializeObject<List<ChatModels.ModelsDictionaryGroup>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Imports profanity words from a file</summary>
        /// <remarks>
        /// <para>Import profanity words</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:PROFANITY [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>action: Conflict resolution strategy for duplicate words. Valid values: REPLACE (update existing), FULLREPLACE (replace all and remove non-imported), LEAVEOUT (skip duplicates).</description></item>
        /// <item><description>showResult: When true, returns the list of imported words in the response.</description></item>
        /// <item><description>file: The profanity word list file to import.</description></item>
        /// </list>
        /// </remarks>
        // Import — Imports profanity words from a file
        // POST /chat/v1/admin/profanity/namespaces/{namespace}/dictionary/import
        public async Task<ChatModels.ModelsDictionaryImportResult> ImportAsync(
            AdminProfanityImportRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/chat/v1/admin/profanity/namespaces/{namespace}/dictionary/import")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("action", req.Action)
                .WithQueryParamOptional("showResult", req.ShowResult?.ToString().ToLower())
                .WithMultipartFile("file", req.File, "file")
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChatModels.ModelsDictionaryImportResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a profanity word in the dictionary</summary>
        /// <remarks>
        /// <para>Update profanity word</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:PROFANITY [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>id: Id of the dictionary</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a profanity word in the dictionary
        // PUT /chat/v1/admin/profanity/namespaces/{namespace}/dictionary/{id}
        public async Task<ChatModels.ModelsDictionary> UpdateAsync(
            AdminProfanityUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/chat/v1/admin/profanity/namespaces/{namespace}/dictionary/{id}")
                .WithPathParam("id", req.Id)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChatModels.ModelsDictionary>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a profanity word from the dictionary</summary>
        /// <remarks>
        /// <para>Delete profanity words.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:PROFANITY [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>id: Id of the dictionary</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a profanity word from the dictionary
        // DELETE /chat/v1/admin/profanity/namespaces/{namespace}/dictionary/{id}
        public async Task DeleteAsync(
            AdminProfanityDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/chat/v1/admin/profanity/namespaces/{namespace}/dictionary/{id}")
                .WithPathParam("id", req.Id)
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