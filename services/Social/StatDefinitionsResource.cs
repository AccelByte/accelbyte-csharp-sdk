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
using SocialModels = AccelByte.SDK.Services.Social.Models;

namespace AccelByte.SDK.Services.Social
{




    // StatDefinitionsCreateRequest — Creates a stat
    // POST /social/v1/public/namespaces/{namespace}/stats
    public class StatDefinitionsCreateRequest
    {
        // Required
        public SocialModels.StatCreate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public StatDefinitionsCreateRequest(SocialModels.StatCreate body)
        {
            Body = body;
        }
    }


    // StatDefinitionsResource — public-scoped stat-definitions operations.
    public class StatDefinitionsResource
    {
        private readonly IAccelByteInstance _sdk;

        public StatDefinitionsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Creates a stat</summary>
        /// <remarks>
        /// <para>Creates a stat template in the specified namespace. The lower bound defaults to 0 and the upper bound to the float ceiling. The `globalAggregationMethod` field has no effect when `setAsGlobal` is false.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:STAT [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a stat
        // POST /social/v1/public/namespaces/{namespace}/stats
        public async Task<SocialModels.StatInfo> CreateAsync(
            StatDefinitionsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/social/v1/public/namespaces/{namespace}/stats")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SocialModels.StatInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminStatDefinitionsListRequest — Lists stats
    // GET /social/v1/admin/namespaces/{namespace}/stats
    public class AdminStatDefinitionsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string CycleIds { get; set; }
        public bool? IsGlobal { get; set; }
        public bool? IsPublic { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }

        public AdminStatDefinitionsListRequest()
        {
        }
    }

    // AdminStatDefinitionsCreateRequest — Creates a stat
    // POST /social/v1/admin/namespaces/{namespace}/stats
    public class AdminStatDefinitionsCreateRequest
    {
        // Required
        public SocialModels.StatCreate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminStatDefinitionsCreateRequest(SocialModels.StatCreate body)
        {
            Body = body;
        }
    }

    // AdminStatDefinitionsExportRequest — Exports all stat configurations
    // GET /social/v1/admin/namespaces/{namespace}/stats/export
    public class AdminStatDefinitionsExportRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminStatDefinitionsExportRequest()
        {
        }
    }

    // AdminStatDefinitionsImportRequest — Imports stat configurations
    // POST /social/v1/admin/namespaces/{namespace}/stats/import
    public class AdminStatDefinitionsImportRequest
    {
        // Optional
        public string Namespace { get; set; }
        public bool? ReplaceExisting { get; set; }
        public System.IO.Stream File { get; set; }

        public AdminStatDefinitionsImportRequest()
        {
        }
    }

    // AdminStatDefinitionsSearchRequest — Searches stats by keyword
    // GET /social/v1/admin/namespaces/{namespace}/stats/search
    public class AdminStatDefinitionsSearchRequest
    {
        // Required
        public string Keyword { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? IsGlobal { get; set; }
        public bool? IsPublic { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }

        public AdminStatDefinitionsSearchRequest(string keyword)
        {
            Keyword = keyword;
        }
    }

    // AdminStatDefinitionsGetRequest — Retrieves a stat by stat code
    // GET /social/v1/admin/namespaces/{namespace}/stats/{statCode}
    public class AdminStatDefinitionsGetRequest
    {
        // Required
        public string StatCode { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminStatDefinitionsGetRequest(string statCode)
        {
            StatCode = statCode;
        }
    }

    // AdminStatDefinitionsDeleteRequest — Deletes stat
    // DELETE /social/v1/admin/namespaces/{namespace}/stats/{statCode}
    public class AdminStatDefinitionsDeleteRequest
    {
        // Required
        public string StatCode { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminStatDefinitionsDeleteRequest(string statCode)
        {
            StatCode = statCode;
        }
    }

    // AdminStatDefinitionsUpdateRequest — Updates a stat
    // PATCH /social/v1/admin/namespaces/{namespace}/stats/{statCode}
    public class AdminStatDefinitionsUpdateRequest
    {
        // Required
        public string StatCode { get; }
        public SocialModels.StatUpdate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminStatDefinitionsUpdateRequest(string statCode, SocialModels.StatUpdate body)
        {
            StatCode = statCode;
            Body = body;
        }
    }

    // AdminStatDefinitionsDeleteTiedRequest — Deletes tied stat
    // DELETE /social/v1/admin/namespaces/{namespace}/stats/{statCode}/tied
    public class AdminStatDefinitionsDeleteTiedRequest
    {
        // Required
        public string StatCode { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminStatDefinitionsDeleteTiedRequest(string statCode)
        {
            StatCode = statCode;
        }
    }


    // AdminStatDefinitionsResource — admin-scoped stat-definitions operations.
    public class AdminStatDefinitionsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminStatDefinitionsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists stats</summary>
        /// <remarks>
        /// <para>Lists stats by pagination.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STAT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>cycleIds: Comma separated cycleId</description></item>
        /// <item><description>isGlobal: Flag to filter global statcode</description></item>
        /// <item><description>isPublic: Flag to filter public/private statcode</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // List — Lists stats
        // GET /social/v1/admin/namespaces/{namespace}/stats
        public async Task<SocialModels.StatPagingSlicedResult> ListAsync(
            AdminStatDefinitionsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/social/v1/admin/namespaces/{namespace}/stats")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("cycleIds", req.CycleIds)
                .WithQueryParamOptional("isGlobal", req.IsGlobal?.ToString().ToLower())
                .WithQueryParamOptional("isPublic", req.IsPublic?.ToString().ToLower())
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SocialModels.StatPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a stat</summary>
        /// <remarks>
        /// <para>Creates a stat configuration. The lower bound defaults to 0 and the upper bound to the float64 ceiling. The `globalAggregationMethod` field has no effect when `setAsGlobal` is false.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STAT [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a stat
        // POST /social/v1/admin/namespaces/{namespace}/stats
        public async Task<SocialModels.StatInfo> CreateAsync(
            AdminStatDefinitionsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/social/v1/admin/namespaces/{namespace}/stats")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SocialModels.StatInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Exports all stat configurations</summary>
        /// <remarks>
        /// <para>Exports all stat configurations for the namespace to a file. The operation supports only JSON format.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STAT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Export — Exports all stat configurations
        // GET /social/v1/admin/namespaces/{namespace}/stats/export
        public async Task<System.IO.Stream> ExportAsync(
            AdminStatDefinitionsExportRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/social/v1/admin/namespaces/{namespace}/stats/export")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return new System.IO.MemoryStream(resp.Body);
        }

        /// <summary>Imports stat configurations</summary>
        /// <remarks>
        /// <para>Imports stat configurations for the namespace from a file. The operation supports only JSON format.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STAT [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>replaceExisting: Whether to replace existing stats with the same code. Defaults to false.</description></item>
        /// <item><description>file: JSON file containing stat configurations to import.</description></item>
        /// </list>
        /// </remarks>
        // Import — Imports stat configurations
        // POST /social/v1/admin/namespaces/{namespace}/stats/import
        public async Task<SocialModels.StatImportInfo> ImportAsync(
            AdminStatDefinitionsImportRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/social/v1/admin/namespaces/{namespace}/stats/import")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("replaceExisting", req.ReplaceExisting?.ToString().ToLower())
                .WithMultipartFile("file", req.File, "file")
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SocialModels.StatImportInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Searches stats by keyword</summary>
        /// <remarks>
        /// <para>Searches stats by keyword, returning paginated results. Use `limit` and `offset` to navigate pages.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STAT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>isGlobal: Flag to filter global statcode</description></item>
        /// <item><description>isPublic: Flag to filter public/private statecode</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>keyword: The keyword to search for in stat codes and names.</description></item>
        /// </list>
        /// </remarks>
        // Search — Searches stats by keyword
        // GET /social/v1/admin/namespaces/{namespace}/stats/search
        public async Task<SocialModels.StatPagingSlicedResult> SearchAsync(
            AdminStatDefinitionsSearchRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/social/v1/admin/namespaces/{namespace}/stats/search")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("keyword", req.Keyword)
                .WithQueryParamOptional("isGlobal", req.IsGlobal?.ToString().ToLower())
                .WithQueryParamOptional("isPublic", req.IsPublic?.ToString().ToLower())
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SocialModels.StatPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a stat by stat code</summary>
        /// <remarks>
        /// <para>Retrieves a stat configuration by its stat code.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STAT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>statCode: The unique code identifying the stat.</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a stat by stat code
        // GET /social/v1/admin/namespaces/{namespace}/stats/{statCode}
        public async Task<SocialModels.StatInfo> GetAsync(
            AdminStatDefinitionsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/social/v1/admin/namespaces/{namespace}/stats/{statCode}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("statCode", req.StatCode)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SocialModels.StatInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes stat</summary>
        /// <remarks>
        /// <para>Deletes the stat configuration.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STAT [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>statCode: The stat code of the stat to delete.</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes stat
        // DELETE /social/v1/admin/namespaces/{namespace}/stats/{statCode}
        public async Task DeleteAsync(
            AdminStatDefinitionsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/social/v1/admin/namespaces/{namespace}/stats/{statCode}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("statCode", req.StatCode)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Updates a stat</summary>
        /// <remarks>
        /// <para>Updates a stat configuration. Updating a TIED stat affects existing user data; changes take effect in the next evaluation. The `globalAggregationMethod` field has no effect when the stat is not set as global.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STAT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>statCode: The stat code of the stat to update.</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a stat
        // PATCH /social/v1/admin/namespaces/{namespace}/stats/{statCode}
        public async Task<SocialModels.StatInfo> UpdateAsync(
            AdminStatDefinitionsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/social/v1/admin/namespaces/{namespace}/stats/{statCode}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("statCode", req.StatCode)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SocialModels.StatInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes tied stat</summary>
        /// <remarks>
        /// <para>Deletes stat template.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STAT [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>statCode: The stat code of the tied stat to delete.</description></item>
        /// </list>
        /// </remarks>
        // DeleteTied — Deletes tied stat
        // DELETE /social/v1/admin/namespaces/{namespace}/stats/{statCode}/tied
        public async Task DeleteTiedAsync(
            AdminStatDefinitionsDeleteTiedRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/social/v1/admin/namespaces/{namespace}/stats/{statCode}/tied")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("statCode", req.StatCode)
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