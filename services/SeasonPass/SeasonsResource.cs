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
using SeasonPassModels = AccelByte.SDK.Services.SeasonPass.Models;

namespace AccelByte.SDK.Services.SeasonPass
{




    // SeasonsGetCurrentRequest — Retrieves the current published season
    // GET /seasonpass/public/namespaces/{namespace}/seasons/current
    public class SeasonsGetCurrentRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string Language { get; set; }

        public SeasonsGetCurrentRequest()
        {
        }
    }


    // SeasonsResource — public-scoped seasons operations.
    public class SeasonsResource
    {
        private readonly IAccelByteInstance _sdk;

        public SeasonsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves the current published season</summary>
        /// <remarks>
        /// <para>Retrieves the current published season for the namespace, with fields localized to the requested language.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>language: BCP 47 language tag for localizing season content. Defaults to the season's default language.</description></item>
        /// </list>
        /// </remarks>
        // GetCurrent — Retrieves the current published season
        // GET /seasonpass/public/namespaces/{namespace}/seasons/current
        public async Task<SeasonPassModels.LocalizedSeasonInfo> GetCurrentAsync(
            SeasonsGetCurrentRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/seasonpass/public/namespaces/{namespace}/seasons/current")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("language", req.Language)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SeasonPassModels.LocalizedSeasonInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminSeasonsExportRequest — Exports season service data
    // GET /seasonpass/admin/namespace/{namespace}/export
    public class AdminSeasonsExportRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminSeasonsExportRequest()
        {
        }
    }

    // AdminSeasonsListRequest — Lists seasons in the namespace
    // GET /seasonpass/admin/namespaces/{namespace}/seasons
    public class AdminSeasonsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public List<string> Status { get; set; }

        public AdminSeasonsListRequest()
        {
        }
    }

    // AdminSeasonsCreateRequest — Creates a season in the namespace
    // POST /seasonpass/admin/namespaces/{namespace}/seasons
    public class AdminSeasonsCreateRequest
    {
        // Required
        public SeasonPassModels.SeasonCreate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminSeasonsCreateRequest(SeasonPassModels.SeasonCreate body)
        {
            Body = body;
        }
    }

    // AdminSeasonsGetCurrentRequest — Retrieves the current published season summary
    // GET /seasonpass/admin/namespaces/{namespace}/seasons/current
    public class AdminSeasonsGetCurrentRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminSeasonsGetCurrentRequest()
        {
        }
    }

    // AdminSeasonsGetRequest — Retrieves a season by ID
    // GET /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}
    public class AdminSeasonsGetRequest
    {
        // Required
        public string SeasonId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminSeasonsGetRequest(string seasonId)
        {
            SeasonId = seasonId;
        }
    }

    // AdminSeasonsDeleteRequest — Deletes a season permanently
    // DELETE /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}
    public class AdminSeasonsDeleteRequest
    {
        // Required
        public string SeasonId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminSeasonsDeleteRequest(string seasonId)
        {
            SeasonId = seasonId;
        }
    }

    // AdminSeasonsUpdateRequest — Updates a season
    // PATCH /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}
    public class AdminSeasonsUpdateRequest
    {
        // Required
        public string SeasonId { get; }
        public SeasonPassModels.SeasonUpdate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminSeasonsUpdateRequest(string seasonId, SeasonPassModels.SeasonUpdate body)
        {
            SeasonId = seasonId;
            Body = body;
        }
    }

    // AdminSeasonsCloneRequest — Clones a season
    // POST /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/clone
    public class AdminSeasonsCloneRequest
    {
        // Required
        public string SeasonId { get; }
        public SeasonPassModels.SeasonCloneRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminSeasonsCloneRequest(string seasonId, SeasonPassModels.SeasonCloneRequest body)
        {
            SeasonId = seasonId;
            Body = body;
        }
    }

    // AdminSeasonsGetFullRequest — Retrieves the full content of a season
    // GET /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/full
    public class AdminSeasonsGetFullRequest
    {
        // Required
        public string SeasonId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminSeasonsGetFullRequest(string seasonId)
        {
            SeasonId = seasonId;
        }
    }

    // AdminSeasonsPublishRequest — Publishes a season
    // PUT /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/publish
    public class AdminSeasonsPublishRequest
    {
        // Required
        public string SeasonId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminSeasonsPublishRequest(string seasonId)
        {
            SeasonId = seasonId;
        }
    }

    // AdminSeasonsRetireRequest — Retires a published season
    // PUT /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/retire
    public class AdminSeasonsRetireRequest
    {
        // Required
        public string SeasonId { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? Force { get; set; }

        public AdminSeasonsRetireRequest(string seasonId)
        {
            SeasonId = seasonId;
        }
    }

    // AdminSeasonsUnpublishRequest — Unpublishes a season
    // PUT /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/unpublish
    public class AdminSeasonsUnpublishRequest
    {
        // Required
        public string SeasonId { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? Force { get; set; }

        public AdminSeasonsUnpublishRequest(string seasonId)
        {
            SeasonId = seasonId;
        }
    }

    // AdminSeasonsCheckPurchaseableRequest — Checks if a pass or tier is purchasable
    // POST /seasonpass/admin/namespaces/{namespace}/users/{userId}/seasons/current/purchasable
    public class AdminSeasonsCheckPurchaseableRequest
    {
        // Required
        public string UserId { get; }
        public SeasonPassModels.UserPurchasable Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminSeasonsCheckPurchaseableRequest(string userId, SeasonPassModels.UserPurchasable body)
        {
            UserId = userId;
            Body = body;
        }
    }


    // AdminSeasonsResource — admin-scoped seasons operations.
    public class AdminSeasonsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminSeasonsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Exports season service data</summary>
        /// <remarks>
        /// <para>Exports all season service data files in CSV format.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SEASONPASS [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Export — Exports season service data
        // GET /seasonpass/admin/namespace/{namespace}/export
        public async Task<System.IO.Stream> ExportAsync(
            AdminSeasonsExportRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/seasonpass/admin/namespace/{namespace}/export")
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

        /// <summary>Lists seasons in the namespace</summary>
        /// <remarks>
        /// <para>Lists seasons in the namespace. Excludes publisher namespaces. Supports offset/limit pagination.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SEASONPASS [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>status: Filters seasons by status. Valid values: DRAFT, PUBLISHED, RETIRED.</description></item>
        /// </list>
        /// </remarks>
        // List — Lists seasons in the namespace
        // GET /seasonpass/admin/namespaces/{namespace}/seasons
        public async Task<SeasonPassModels.ListSeasonInfoPagingSlicedResult> ListAsync(
            AdminSeasonsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/seasonpass/admin/namespaces/{namespace}/seasons")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("status", req.Status)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SeasonPassModels.ListSeasonInfoPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a season in the namespace</summary>
        /// <remarks>
        /// <para>Creates a season. Requires a non-publisher namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SEASONPASS [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a season in the namespace
        // POST /seasonpass/admin/namespaces/{namespace}/seasons
        public async Task<SeasonPassModels.SeasonInfo> CreateAsync(
            AdminSeasonsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/seasonpass/admin/namespaces/{namespace}/seasons")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SeasonPassModels.SeasonInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves the current published season summary</summary>
        /// <remarks>
        /// <para>Retrieves the current published season summary, including the previous season summary if one exists. Excludes publisher namespaces. Intended for internal service communication only.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SEASONPASS [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetCurrent — Retrieves the current published season summary
        // GET /seasonpass/admin/namespaces/{namespace}/seasons/current
        public async Task<SeasonPassModels.SeasonSummary> GetCurrentAsync(
            AdminSeasonsGetCurrentRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/seasonpass/admin/namespaces/{namespace}/seasons/current")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SeasonPassModels.SeasonSummary>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a season by ID</summary>
        /// <remarks>
        /// <para>Retrieves a season by ID. Excludes publisher namespaces.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SEASONPASS [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>seasonId: Unique identifier of the season to retrieve.</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a season by ID
        // GET /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}
        public async Task<SeasonPassModels.SeasonInfo> GetAsync(
            AdminSeasonsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("seasonId", req.SeasonId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SeasonPassModels.SeasonInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a season permanently</summary>
        /// <remarks>
        /// <para>Permanently deletes a season. Requires the season to be in DRAFT status.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SEASONPASS [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>seasonId: Unique identifier of the season to delete.</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a season permanently
        // DELETE /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}
        public async Task DeleteAsync(
            AdminSeasonsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("seasonId", req.SeasonId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Updates a season</summary>
        /// <remarks>
        /// <para>Updates a season. Requires the season to be in DRAFT status.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SEASONPASS [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>seasonId: Unique identifier of the season to update.</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a season
        // PATCH /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}
        public async Task<SeasonPassModels.SeasonInfo> UpdateAsync(
            AdminSeasonsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("seasonId", req.SeasonId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SeasonPassModels.SeasonInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Clones a season</summary>
        /// <remarks>
        /// <para>Creates a copy of an existing season with a new time range.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SEASONPASS [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>seasonId: Unique identifier of the season to clone.</description></item>
        /// </list>
        /// </remarks>
        // Clone — Clones a season
        // POST /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/clone
        public async Task<SeasonPassModels.SeasonInfo> CloneAsync(
            AdminSeasonsCloneRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/clone")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("seasonId", req.SeasonId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SeasonPassModels.SeasonInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves the full content of a season</summary>
        /// <remarks>
        /// <para>Retrieves the full content of a season including passes, rewards, and tiers. Excludes publisher namespaces.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SEASONPASS [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>seasonId: Unique identifier of the season to retrieve.</description></item>
        /// </list>
        /// </remarks>
        // GetFull — Retrieves the full content of a season
        // GET /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/full
        public async Task<SeasonPassModels.FullSeasonInfo> GetFullAsync(
            AdminSeasonsGetFullRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/full")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("seasonId", req.SeasonId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SeasonPassModels.FullSeasonInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Publishes a season</summary>
        /// <remarks>
        /// <para>Publishes a draft season. Each namespace may have at most one published season at a time.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SEASONPASS [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>seasonId: Unique identifier of the season to publish.</description></item>
        /// </list>
        /// </remarks>
        // Publish — Publishes a season
        // PUT /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/publish
        public async Task<SeasonPassModels.SeasonInfo> PublishAsync(
            AdminSeasonsPublishRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/publish")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("seasonId", req.SeasonId)
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SeasonPassModels.SeasonInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retires a published season</summary>
        /// <remarks>
        /// <para>Retires a published season. Fails if the season end date has not passed, unless force is true.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SEASONPASS [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>seasonId: Unique identifier of the season to retire.</description></item>
        /// <item><description>force: When true, retires the season even if it has not ended. Defaults to false.</description></item>
        /// </list>
        /// </remarks>
        // Retire — Retires a published season
        // PUT /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/retire
        public async Task<SeasonPassModels.SeasonInfo> RetireAsync(
            AdminSeasonsRetireRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/retire")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("seasonId", req.SeasonId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("force", req.Force?.ToString().ToLower())
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SeasonPassModels.SeasonInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Unpublishes a season</summary>
        /// <remarks>
        /// <para>Unpublishes a published season. Fails if the season has already started, unless force is true.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SEASONPASS [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>seasonId: Unique identifier of the season to unpublish.</description></item>
        /// <item><description>force: When true, unpublishes the season even if it has already started. Defaults to false.</description></item>
        /// </list>
        /// </remarks>
        // Unpublish — Unpublishes a season
        // PUT /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/unpublish
        public async Task<SeasonPassModels.SeasonInfo> UnpublishAsync(
            AdminSeasonsUnpublishRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/unpublish")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("seasonId", req.SeasonId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("force", req.Force?.ToString().ToLower())
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SeasonPassModels.SeasonInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Checks if a pass or tier is purchasable</summary>
        /// <remarks>
        /// <para>Checks whether the specified pass or tier is purchasable for the user in the current season.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:SEASONPASS [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // CheckPurchaseable — Checks if a pass or tier is purchasable
        // POST /seasonpass/admin/namespaces/{namespace}/users/{userId}/seasons/current/purchasable
        public async Task CheckPurchaseableAsync(
            AdminSeasonsCheckPurchaseableRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/seasonpass/admin/namespaces/{namespace}/users/{userId}/seasons/current/purchasable")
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

            
        }

    }
}