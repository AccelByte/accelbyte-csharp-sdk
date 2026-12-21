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
using AchievementModels = AccelByte.SDK.Services.Achievement.Models;

namespace AccelByte.SDK.Services.Achievement
{




    // AchievementsListRequest — Lists achievements
    // GET /achievement/v1/public/namespaces/{namespace}/achievements
    public class AchievementsListRequest
    {
        // Required
        public string Language { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? Global { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string SortBy { get; set; }
        public List<string> Tags { get; set; }

        public AchievementsListRequest(string language)
        {
            Language = language;
        }
    }

    // AchievementsGetRequest — Retrieves an achievement
    // GET /achievement/v1/public/namespaces/{namespace}/achievements/{achievementCode}
    public class AchievementsGetRequest
    {
        // Required
        public string AchievementCode { get; }
        public string Language { get; }

        // Optional
        public string Namespace { get; set; }

        public AchievementsGetRequest(string achievementCode, string language)
        {
            AchievementCode = achievementCode;
            Language = language;
        }
    }


    // AchievementsResource — public-scoped achievements operations.
    public class AchievementsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AchievementsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists achievements</summary>
        /// <remarks>
        /// <para>Lists achievements in the namespace. Supports offset-based pagination with the `limit` and `offset` query parameters.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:ACHIEVEMENT [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>global: Filter by global achievement flag</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Sort field and direction. Default: `listOrder:asc`. Valid values: `listOrder`, `listOrder:asc`, `listOrder:desc`, `createdAt`, `createdAt:asc`, `createdAt:desc`, `updatedAt`, `updatedAt:asc`, `updatedAt:desc`.</description></item>
        /// <item><description>tags: Tags used to filter achievements.</description></item>
        /// <item><description>language: Language to use for localized achievement fields. Falls back to the default language when unavailable.</description></item>
        /// </list>
        /// </remarks>
        // List — Lists achievements
        // GET /achievement/v1/public/namespaces/{namespace}/achievements
        public async Task<AchievementModels.ModelsPublicAchievementsResponse> ListAsync(
            AchievementsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/achievement/v1/public/namespaces/{namespace}/achievements")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("language", req.Language)
                .WithQueryParamOptional("global", req.Global?.ToString().ToLower())
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .WithQueryParamOptional("tags", req.Tags)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AchievementModels.ModelsPublicAchievementsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves an achievement</summary>
        /// <remarks>
        /// <para>Retrieves an achievement from the namespace.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:ACHIEVEMENT [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>achievementCode: Achievement code to retrieve.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>language: Language to use for localized achievement fields. Falls back to the default language when unavailable.</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves an achievement
        // GET /achievement/v1/public/namespaces/{namespace}/achievements/{achievementCode}
        public async Task<AchievementModels.ModelsPublicAchievementResponse> GetAsync(
            AchievementsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/achievement/v1/public/namespaces/{namespace}/achievements/{achievementCode}")
                .WithPathParam("achievementCode", req.AchievementCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("language", req.Language)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AchievementModels.ModelsPublicAchievementResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminAchievementsListRequest — Lists achievements
    // GET /achievement/v1/admin/namespaces/{namespace}/achievements
    public class AdminAchievementsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public bool? Global { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string SortBy { get; set; }
        public List<string> Tags { get; set; }

        public AdminAchievementsListRequest()
        {
        }
    }

    // AdminAchievementsCreateRequest — Creates a new achievement
    // POST /achievement/v1/admin/namespaces/{namespace}/achievements
    public class AdminAchievementsCreateRequest
    {
        // Required
        public AchievementModels.ModelsAchievementRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminAchievementsCreateRequest(AchievementModels.ModelsAchievementRequest body)
        {
            Body = body;
        }
    }

    // AdminAchievementsExportRequest — Exports achievement configuration
    // GET /achievement/v1/admin/namespaces/{namespace}/achievements/export
    public class AdminAchievementsExportRequest
    {
        // Optional
        public string Namespace { get; set; }
        public List<string> Tags { get; set; }

        public AdminAchievementsExportRequest()
        {
        }
    }

    // AdminAchievementsImportRequest — Imports achievement configuration
    // POST /achievement/v1/admin/namespaces/{namespace}/achievements/import
    public class AdminAchievementsImportRequest
    {
        // Optional
        public string Namespace { get; set; }
        public System.IO.Stream File { get; set; }
        public string Strategy { get; set; }

        public AdminAchievementsImportRequest()
        {
        }
    }

    // AdminAchievementsGetRequest — Retrieves an achievement
    // GET /achievement/v1/admin/namespaces/{namespace}/achievements/{achievementCode}
    public class AdminAchievementsGetRequest
    {
        // Required
        public string AchievementCode { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminAchievementsGetRequest(string achievementCode)
        {
            AchievementCode = achievementCode;
        }
    }

    // AdminAchievementsUpdateRequest — Updates an achievement
    // PUT /achievement/v1/admin/namespaces/{namespace}/achievements/{achievementCode}
    public class AdminAchievementsUpdateRequest
    {
        // Required
        public string AchievementCode { get; }
        public AchievementModels.ModelsAchievementUpdateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminAchievementsUpdateRequest(string achievementCode, AchievementModels.ModelsAchievementUpdateRequest body)
        {
            AchievementCode = achievementCode;
            Body = body;
        }
    }

    // AdminAchievementsDeleteRequest — Deletes an achievement
    // DELETE /achievement/v1/admin/namespaces/{namespace}/achievements/{achievementCode}
    public class AdminAchievementsDeleteRequest
    {
        // Required
        public string AchievementCode { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminAchievementsDeleteRequest(string achievementCode)
        {
            AchievementCode = achievementCode;
        }
    }

    // AdminAchievementsReorderRequest — Updates achievement list order
    // PATCH /achievement/v1/admin/namespaces/{namespace}/achievements/{achievementCode}
    public class AdminAchievementsReorderRequest
    {
        // Required
        public string AchievementCode { get; }
        public AchievementModels.ModelsAchievementOrderUpdateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminAchievementsReorderRequest(string achievementCode, AchievementModels.ModelsAchievementOrderUpdateRequest body)
        {
            AchievementCode = achievementCode;
            Body = body;
        }
    }


    // AdminAchievementsResource — admin-scoped achievements operations.
    public class AdminAchievementsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminAchievementsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists achievements</summary>
        /// <remarks>
        /// <para>Lists achievements in the namespace. Supports offset-based pagination with the `limit` and `offset` query parameters.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ACHIEVEMENT [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>global: Filter by global achievement flag</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Sort field and direction. Default: `listOrder:asc`. Valid values: `listOrder`, `listOrder:asc`, `listOrder:desc`, `createdAt`, `createdAt:asc`, `createdAt:desc`, `updatedAt`, `updatedAt:asc`, `updatedAt:desc`.</description></item>
        /// <item><description>tags: Tags used to filter achievements.</description></item>
        /// </list>
        /// </remarks>
        // List — Lists achievements
        // GET /achievement/v1/admin/namespaces/{namespace}/achievements
        public async Task<AchievementModels.ModelsPaginatedAchievementResponse> ListAsync(
            AdminAchievementsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/achievement/v1/admin/namespaces/{namespace}/achievements")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("global", req.Global?.ToString().ToLower())
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .WithQueryParamOptional("tags", req.Tags)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AchievementModels.ModelsPaginatedAchievementResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a new achievement</summary>
        /// <remarks>
        /// <para>Creates an achievement in the namespace. The request defines the achievement code, localized name and description, progression settings, icons, and related metadata.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ACHIEVEMENT [CREATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a new achievement
        // POST /achievement/v1/admin/namespaces/{namespace}/achievements
        public async Task<AchievementModels.ModelsAchievementResponse> CreateAsync(
            AdminAchievementsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/achievement/v1/admin/namespaces/{namespace}/achievements")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AchievementModels.ModelsAchievementResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Exports achievement configuration</summary>
        /// <remarks>
        /// <para>Exports achievement configuration for the namespace as a JSON file. The response includes a `content-disposition` header with the filename `achievement_&lt;namespace&gt;_config.json`.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ACHIEVEMENT [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>tags: Tags used to filter exported achievements.</description></item>
        /// </list>
        /// </remarks>
        // Export — Exports achievement configuration
        // GET /achievement/v1/admin/namespaces/{namespace}/achievements/export
        public async Task<System.IO.Stream> ExportAsync(
            AdminAchievementsExportRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/achievement/v1/admin/namespaces/{namespace}/achievements/export")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("tags", req.Tags)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return new System.IO.MemoryStream(resp.Body);
        }

        /// <summary>Imports achievement configuration</summary>
        /// <remarks>
        /// <para>Imports achievement configuration from a file and merges it with existing achievements in the namespace. Use `leaveOut` to keep existing achievements with matching keys, or `replace` to overwrite them with the imported configuration.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ACHIEVEMENT [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>file: Achievement configuration file to import.</description></item>
        /// <item><description>strategy: Strategy for import</description></item>
        /// </list>
        /// </remarks>
        // Import — Imports achievement configuration
        // POST /achievement/v1/admin/namespaces/{namespace}/achievements/import
        public async Task<AchievementModels.ServiceImportConfigResponse> ImportAsync(
            AdminAchievementsImportRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/achievement/v1/admin/namespaces/{namespace}/achievements/import")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithMultipartFile("file", req.File, "file")
                .WithFormParamOptional("strategy", req.Strategy)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AchievementModels.ServiceImportConfigResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves an achievement</summary>
        /// <remarks>
        /// <para>Retrieves an achievement from the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ACHIEVEMENT [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>achievementCode: Achievement code to retrieve.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves an achievement
        // GET /achievement/v1/admin/namespaces/{namespace}/achievements/{achievementCode}
        public async Task<AchievementModels.ModelsAchievementResponse> GetAsync(
            AdminAchievementsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/achievement/v1/admin/namespaces/{namespace}/achievements/{achievementCode}")
                .WithPathParam("achievementCode", req.AchievementCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AchievementModels.ModelsAchievementResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates an achievement</summary>
        /// <remarks>
        /// <para>Updates an existing achievement in the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ACHIEVEMENT [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>achievementCode: Achievement code to update.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates an achievement
        // PUT /achievement/v1/admin/namespaces/{namespace}/achievements/{achievementCode}
        public async Task<AchievementModels.ModelsAchievementResponse> UpdateAsync(
            AdminAchievementsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/achievement/v1/admin/namespaces/{namespace}/achievements/{achievementCode}")
                .WithPathParam("achievementCode", req.AchievementCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AchievementModels.ModelsAchievementResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes an achievement</summary>
        /// <remarks>
        /// <para>Deletes an achievement from the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ACHIEVEMENT [DELETE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>achievementCode: Achievement code to delete.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes an achievement
        // DELETE /achievement/v1/admin/namespaces/{namespace}/achievements/{achievementCode}
        public async Task DeleteAsync(
            AdminAchievementsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/achievement/v1/admin/namespaces/{namespace}/achievements/{achievementCode}")
                .WithPathParam("achievementCode", req.AchievementCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Updates achievement list order</summary>
        /// <remarks>
        /// <para>Updates the list order for an achievement in the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ACHIEVEMENT [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>achievementCode: Achievement code to update.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Reorder — Updates achievement list order
        // PATCH /achievement/v1/admin/namespaces/{namespace}/achievements/{achievementCode}
        public async Task ReorderAsync(
            AdminAchievementsReorderRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/achievement/v1/admin/namespaces/{namespace}/achievements/{achievementCode}")
                .WithPathParam("achievementCode", req.AchievementCode)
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