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




    // StatCyclesListRequest — Lists stat cycles
    // GET /social/v1/public/namespaces/{namespace}/statCycles
    public class StatCyclesListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string CycleType { get; set; }
        public int? Limit { get; set; }
        public string Name { get; set; }
        public int? Offset { get; set; }
        public string SortBy { get; set; }
        public string Status { get; set; }

        public StatCyclesListRequest()
        {
        }
    }

    // StatCyclesBulkGetRequest — Retrieves stat cycles in bulk
    // POST /social/v1/public/namespaces/{namespace}/statCycles/bulk
    public class StatCyclesBulkGetRequest
    {
        // Required
        public SocialModels.BulkStatCycleRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public StatCyclesBulkGetRequest(SocialModels.BulkStatCycleRequest body)
        {
            Body = body;
        }
    }

    // StatCyclesGetRequest — Retrieves a stat cycle
    // GET /social/v1/public/namespaces/{namespace}/statCycles/{cycleId}
    public class StatCyclesGetRequest
    {
        // Required
        public string CycleId { get; }

        // Optional
        public string Namespace { get; set; }

        public StatCyclesGetRequest(string cycleId)
        {
            CycleId = cycleId;
        }
    }


    // StatCyclesResource — public-scoped stat-cycles operations.
    public class StatCyclesResource
    {
        private readonly IAccelByteInstance _sdk;

        public StatCyclesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists stat cycles</summary>
        /// <remarks>
        /// <para>Lists stat cycles by pagination.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:STAT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>cycleType: Filters results by cycle type.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>name: Filters results by the stat cycle name.</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Sort order for results. Allowed values: `start`, `start:asc`, `start:desc`, `createdAt`, `createdAt:asc`, `createdAt:desc`, `updatedAt`, `updatedAt:asc`, `updatedAt:desc`. Sort fields combine with commas. Defaults to unsorted.</description></item>
        /// <item><description>status: Filters results by cycle status.</description></item>
        /// </list>
        /// </remarks>
        // List — Lists stat cycles
        // GET /social/v1/public/namespaces/{namespace}/statCycles
        public async Task<SocialModels.StatCyclePagingSlicedResult> ListAsync(
            StatCyclesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/social/v1/public/namespaces/{namespace}/statCycles")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("cycleType", req.CycleType)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("name", req.Name)
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .WithQueryParamOptional("status", req.Status)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SocialModels.StatCyclePagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves stat cycles in bulk</summary>
        /// <remarks>
        /// <para>Retrieves stat cycles by their IDs.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:STAT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkGet — Retrieves stat cycles in bulk
        // POST /social/v1/public/namespaces/{namespace}/statCycles/bulk
        public async Task<SocialModels.BulkStatCycleResult> BulkGetAsync(
            StatCyclesBulkGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/social/v1/public/namespaces/{namespace}/statCycles/bulk")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SocialModels.BulkStatCycleResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a stat cycle</summary>
        /// <remarks>
        /// <para>Retrieves a stat cycle by its ID.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:STAT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>cycleId: The unique identifier of the stat cycle.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a stat cycle
        // GET /social/v1/public/namespaces/{namespace}/statCycles/{cycleId}
        public async Task<SocialModels.StatCycleInfo> GetAsync(
            StatCyclesGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/social/v1/public/namespaces/{namespace}/statCycles/{cycleId}")
                .WithPathParam("cycleId", req.CycleId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SocialModels.StatCycleInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminStatCyclesListRequest — Lists stat cycles
    // GET /social/v1/admin/namespaces/{namespace}/statCycles
    public class AdminStatCyclesListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string CycleType { get; set; }
        public int? Limit { get; set; }
        public string Name { get; set; }
        public int? Offset { get; set; }
        public string SortBy { get; set; }
        public string Status { get; set; }

        public AdminStatCyclesListRequest()
        {
        }
    }

    // AdminStatCyclesCreateRequest — Creates a stat cycle
    // POST /social/v1/admin/namespaces/{namespace}/statCycles
    public class AdminStatCyclesCreateRequest
    {
        // Required
        public SocialModels.StatCycleCreate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminStatCyclesCreateRequest(SocialModels.StatCycleCreate body)
        {
            Body = body;
        }
    }

    // AdminStatCyclesBulkGetRequest — Retrieves stat cycles in bulk
    // POST /social/v1/admin/namespaces/{namespace}/statCycles/bulk
    public class AdminStatCyclesBulkGetRequest
    {
        // Required
        public SocialModels.BulkStatCycleRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminStatCyclesBulkGetRequest(SocialModels.BulkStatCycleRequest body)
        {
            Body = body;
        }
    }

    // AdminStatCyclesExportRequest — Exports all stat cycle configurations
    // GET /social/v1/admin/namespaces/{namespace}/statCycles/export
    public class AdminStatCyclesExportRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminStatCyclesExportRequest()
        {
        }
    }

    // AdminStatCyclesImportRequest — Imports stat cycle configurations
    // POST /social/v1/admin/namespaces/{namespace}/statCycles/import
    public class AdminStatCyclesImportRequest
    {
        // Optional
        public string Namespace { get; set; }
        public bool? ReplaceExisting { get; set; }
        public System.IO.Stream File { get; set; }

        public AdminStatCyclesImportRequest()
        {
        }
    }

    // AdminStatCyclesGetRequest — Retrieves a stat cycle
    // GET /social/v1/admin/namespaces/{namespace}/statCycles/{cycleId}
    public class AdminStatCyclesGetRequest
    {
        // Required
        public string CycleId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminStatCyclesGetRequest(string cycleId)
        {
            CycleId = cycleId;
        }
    }

    // AdminStatCyclesUpdateRequest — Updates a stat cycle
    // PUT /social/v1/admin/namespaces/{namespace}/statCycles/{cycleId}
    public class AdminStatCyclesUpdateRequest
    {
        // Required
        public string CycleId { get; }
        public SocialModels.StatCycleUpdate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminStatCyclesUpdateRequest(string cycleId, SocialModels.StatCycleUpdate body)
        {
            CycleId = cycleId;
            Body = body;
        }
    }

    // AdminStatCyclesDeleteRequest — Deletes stat cycle
    // DELETE /social/v1/admin/namespaces/{namespace}/statCycles/{cycleId}
    public class AdminStatCyclesDeleteRequest
    {
        // Required
        public string CycleId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminStatCyclesDeleteRequest(string cycleId)
        {
            CycleId = cycleId;
        }
    }

    // AdminStatCyclesResetRequest — Reset stat cycle
    // POST /social/v1/admin/namespaces/{namespace}/statCycles/{cycleId}/reset
    public class AdminStatCyclesResetRequest
    {
        // Required
        public string CycleId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminStatCyclesResetRequest(string cycleId)
        {
            CycleId = cycleId;
        }
    }

    // AdminStatCyclesBulkAddRequest — Adds a stat cycle to stats in bulk
    // POST /social/v1/admin/namespaces/{namespace}/statCycles/{cycleId}/stats/add/bulk
    public class AdminStatCyclesBulkAddRequest
    {
        // Required
        public string CycleId { get; }
        public SocialModels.BulkCycleStatsAdd Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminStatCyclesBulkAddRequest(string cycleId, SocialModels.BulkCycleStatsAdd body)
        {
            CycleId = cycleId;
            Body = body;
        }
    }

    // AdminStatCyclesStopRequest — Stops a stat cycle
    // PUT /social/v1/admin/namespaces/{namespace}/statCycles/{cycleId}/stop
    public class AdminStatCyclesStopRequest
    {
        // Required
        public string CycleId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminStatCyclesStopRequest(string cycleId)
        {
            CycleId = cycleId;
        }
    }


    // AdminStatCyclesResource — admin-scoped stat-cycles operations.
    public class AdminStatCyclesResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminStatCyclesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists stat cycles</summary>
        /// <remarks>
        /// <para>Lists stat cycles by pagination.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STAT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>cycleType: Filters results by cycle type.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>name: Filters results by the stat cycle name.</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Sort order for results. Allowed values: `start`, `start:asc`, `start:desc`, `createdAt`, `createdAt:asc`, `createdAt:desc`, `updatedAt`, `updatedAt:asc`, `updatedAt:desc`. Sort fields combine with commas, e.g. `start:asc,createdAt:desc`. Defaults to unsorted.</description></item>
        /// <item><description>status: Filters results by cycle status.</description></item>
        /// </list>
        /// </remarks>
        // List — Lists stat cycles
        // GET /social/v1/admin/namespaces/{namespace}/statCycles
        public async Task<SocialModels.StatCyclePagingSlicedResult> ListAsync(
            AdminStatCyclesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/social/v1/admin/namespaces/{namespace}/statCycles")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("cycleType", req.CycleType)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("name", req.Name)
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .WithQueryParamOptional("status", req.Status)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SocialModels.StatCyclePagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a stat cycle</summary>
        /// <remarks>
        /// <para>Creates a stat cycle. The `id` field accepts alphanumeric characters up to 32 characters; if omitted, the system generates one automatically. The `name` field must not exceed 128 characters. The `resetTime` field must be in HH:mm 24-hour format. The `resetDay` field follows ISO-8601 day numbering (1=Monday, 7=Sunday); `WEEKLY` cycles require it. The `resetDate` field (1–31) is mandatory for `MONTHLY` and `ANNUALLY` cycles. The `resetMonth` field (1–12) is mandatory for `ANNUALLY` cycles. The `seasonPeriod` field specifies the period in days (at least 1); `SEASONAL` cycles require it. The `start` and `end` fields must be RFC 3339 timestamps; `start` must be present.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STAT [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a stat cycle
        // POST /social/v1/admin/namespaces/{namespace}/statCycles
        public async Task<SocialModels.StatCycleInfo> CreateAsync(
            AdminStatCyclesCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/social/v1/admin/namespaces/{namespace}/statCycles")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SocialModels.StatCycleInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves stat cycles in bulk</summary>
        /// <remarks>
        /// <para>Retrieves stat cycles by their IDs.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STAT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkGet — Retrieves stat cycles in bulk
        // POST /social/v1/admin/namespaces/{namespace}/statCycles/bulk
        public async Task<SocialModels.BulkStatCycleResult> BulkGetAsync(
            AdminStatCyclesBulkGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/social/v1/admin/namespaces/{namespace}/statCycles/bulk")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SocialModels.BulkStatCycleResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Exports all stat cycle configurations</summary>
        /// <remarks>
        /// <para>Exports all stat cycle configurations for the namespace to a file. The operation supports only JSON format.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STAT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Export — Exports all stat cycle configurations
        // GET /social/v1/admin/namespaces/{namespace}/statCycles/export
        public async Task<System.IO.Stream> ExportAsync(
            AdminStatCyclesExportRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/social/v1/admin/namespaces/{namespace}/statCycles/export")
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

        /// <summary>Imports stat cycle configurations</summary>
        /// <remarks>
        /// <para>Imports stat cycle configurations for the namespace from a file. The operation supports only JSON format.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STAT [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>replaceExisting: Whether to replace existing stat cycles with the same ID. Defaults to false.</description></item>
        /// <item><description>file: JSON file containing stat cycle configurations to import.</description></item>
        /// </list>
        /// </remarks>
        // Import — Imports stat cycle configurations
        // POST /social/v1/admin/namespaces/{namespace}/statCycles/import
        public async Task<SocialModels.StatImportInfo> ImportAsync(
            AdminStatCyclesImportRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/social/v1/admin/namespaces/{namespace}/statCycles/import")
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

        /// <summary>Retrieves a stat cycle</summary>
        /// <remarks>
        /// <para>Retrieves a stat cycle by its ID.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STAT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>cycleId: The unique identifier of the stat cycle.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a stat cycle
        // GET /social/v1/admin/namespaces/{namespace}/statCycles/{cycleId}
        public async Task<SocialModels.StatCycleInfo> GetAsync(
            AdminStatCyclesGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/social/v1/admin/namespaces/{namespace}/statCycles/{cycleId}")
                .WithPathParam("cycleId", req.CycleId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SocialModels.StatCycleInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a stat cycle</summary>
        /// <remarks>
        /// <para>Updates the configuration of an existing stat cycle.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STAT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>cycleId: The unique identifier of the stat cycle to update.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a stat cycle
        // PUT /social/v1/admin/namespaces/{namespace}/statCycles/{cycleId}
        public async Task<SocialModels.StatCycleInfo> UpdateAsync(
            AdminStatCyclesUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/social/v1/admin/namespaces/{namespace}/statCycles/{cycleId}")
                .WithPathParam("cycleId", req.CycleId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SocialModels.StatCycleInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes stat cycle</summary>
        /// <remarks>
        /// <para>Deletes the stat cycle.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STAT [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>cycleId: The unique identifier of the stat cycle.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes stat cycle
        // DELETE /social/v1/admin/namespaces/{namespace}/statCycles/{cycleId}
        public async Task DeleteAsync(
            AdminStatCyclesDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/social/v1/admin/namespaces/{namespace}/statCycles/{cycleId}")
                .WithPathParam("cycleId", req.CycleId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Reset stat cycle</summary>
        /// <remarks>
        /// <para>Reset stat cycle.&lt;br&gt;Other detail info:&lt;ul&gt;&lt;li&gt;This endpoint will reset the cycle immediately&lt;/li&gt;&lt;/ul&gt;</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STAT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>cycleId: cycle id</description></item>
        /// <item><description>namespace: namespace</description></item>
        /// </list>
        /// </remarks>
        // Reset — Reset stat cycle
        // POST /social/v1/admin/namespaces/{namespace}/statCycles/{cycleId}/reset
        public async Task ResetAsync(
            AdminStatCyclesResetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/social/v1/admin/namespaces/{namespace}/statCycles/{cycleId}/reset")
                .WithPathParam("cycleId", req.CycleId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Adds a stat cycle to stats in bulk</summary>
        /// <remarks>
        /// <para>Adds a stat cycle to stats in bulk.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STAT [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>cycleId: The unique identifier of the stat cycle.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkAdd — Adds a stat cycle to stats in bulk
        // POST /social/v1/admin/namespaces/{namespace}/statCycles/{cycleId}/stats/add/bulk
        public async Task<List<SocialModels.BulkStatCycleOperationResult>> BulkAddAsync(
            AdminStatCyclesBulkAddRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/social/v1/admin/namespaces/{namespace}/statCycles/{cycleId}/stats/add/bulk")
                .WithPathParam("cycleId", req.CycleId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<SocialModels.BulkStatCycleOperationResult>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Stops a stat cycle</summary>
        /// <remarks>
        /// <para>Stops the stat cycle, transitioning it to a stopped state.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STAT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>cycleId: The unique identifier of the stat cycle to stop.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Stop — Stops a stat cycle
        // PUT /social/v1/admin/namespaces/{namespace}/statCycles/{cycleId}/stop
        public async Task<SocialModels.StatCycleInfo> StopAsync(
            AdminStatCyclesStopRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/social/v1/admin/namespaces/{namespace}/statCycles/{cycleId}/stop")
                .WithPathParam("cycleId", req.CycleId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SocialModels.StatCycleInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}