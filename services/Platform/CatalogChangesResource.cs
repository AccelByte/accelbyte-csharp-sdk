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
using PlatformModels = AccelByte.SDK.Services.Platform.Models;

namespace AccelByte.SDK.Services.Platform
{





    // AdminCatalogChangesListRequest — Queries catalog changes
    // GET /platform/admin/namespaces/{namespace}/stores/{storeId}/catalogChanges/byCriteria
    public class AdminCatalogChangesListRequest
    {
        // Required
        public string StoreId { get; }

        // Optional
        public string Namespace { get; set; }
        public string Action { get; set; }
        public string ItemSku { get; set; }
        public string ItemType { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public bool? Selected { get; set; }
        public List<string> SortBy { get; set; }
        public string Status { get; set; }
        public string Type { get; set; }
        public string UpdatedAtEnd { get; set; }
        public string UpdatedAtStart { get; set; }
        public bool? WithTotal { get; set; }

        public AdminCatalogChangesListRequest(string storeId)
        {
            StoreId = storeId;
        }
    }

    // AdminCatalogChangesPublishAllRequest — Publishes all unpublished changes
    // PUT /platform/admin/namespaces/{namespace}/stores/{storeId}/catalogChanges/publishAll
    public class AdminCatalogChangesPublishAllRequest
    {
        // Required
        public string StoreId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminCatalogChangesPublishAllRequest(string storeId)
        {
            StoreId = storeId;
        }
    }

    // AdminCatalogChangesPublishSelectedRequest — Publishes selected unpublished changes
    // PUT /platform/admin/namespaces/{namespace}/stores/{storeId}/catalogChanges/publishSelected
    public class AdminCatalogChangesPublishSelectedRequest
    {
        // Required
        public string StoreId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminCatalogChangesPublishSelectedRequest(string storeId)
        {
            StoreId = storeId;
        }
    }

    // AdminCatalogChangesSelectAllRequest — Selects all catalog changes
    // PUT /platform/admin/namespaces/{namespace}/stores/{storeId}/catalogChanges/selectAll
    public class AdminCatalogChangesSelectAllRequest
    {
        // Required
        public string StoreId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminCatalogChangesSelectAllRequest(string storeId)
        {
            StoreId = storeId;
        }
    }

    // AdminCatalogChangesSelectAllByCriteriaRequest — Selects all catalog changes matching criteria
    // PUT /platform/admin/namespaces/{namespace}/stores/{storeId}/catalogChanges/selectAllByCriteria
    public class AdminCatalogChangesSelectAllByCriteriaRequest
    {
        // Required
        public string StoreId { get; }

        // Optional
        public string Namespace { get; set; }
        public string Action { get; set; }
        public string ItemSku { get; set; }
        public string ItemType { get; set; }
        public bool? Selected { get; set; }
        public string Type { get; set; }
        public string UpdatedAtEnd { get; set; }
        public string UpdatedAtStart { get; set; }

        public AdminCatalogChangesSelectAllByCriteriaRequest(string storeId)
        {
            StoreId = storeId;
        }
    }

    // AdminCatalogChangesGetStatisticsRequest — Retrieves catalog changes statistics
    // GET /platform/admin/namespaces/{namespace}/stores/{storeId}/catalogChanges/statistics
    public class AdminCatalogChangesGetStatisticsRequest
    {
        // Required
        public string StoreId { get; }

        // Optional
        public string Namespace { get; set; }
        public string Action { get; set; }
        public string ItemSku { get; set; }
        public string ItemType { get; set; }
        public string Type { get; set; }
        public string UpdatedAtEnd { get; set; }
        public string UpdatedAtStart { get; set; }

        public AdminCatalogChangesGetStatisticsRequest(string storeId)
        {
            StoreId = storeId;
        }
    }

    // AdminCatalogChangesUnselectAllRequest — Unselects all catalog changes
    // PUT /platform/admin/namespaces/{namespace}/stores/{storeId}/catalogChanges/unselectAll
    public class AdminCatalogChangesUnselectAllRequest
    {
        // Required
        public string StoreId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminCatalogChangesUnselectAllRequest(string storeId)
        {
            StoreId = storeId;
        }
    }

    // AdminCatalogChangesSelectRequest — Selects a catalog change for partial publish
    // PUT /platform/admin/namespaces/{namespace}/stores/{storeId}/catalogChanges/{changeId}/select
    public class AdminCatalogChangesSelectRequest
    {
        // Required
        public string ChangeId { get; }
        public string StoreId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminCatalogChangesSelectRequest(string changeId, string storeId)
        {
            ChangeId = changeId;
            StoreId = storeId;
        }
    }

    // AdminCatalogChangesUnselectRequest — Unselects a catalog change
    // PUT /platform/admin/namespaces/{namespace}/stores/{storeId}/catalogChanges/{changeId}/unselect
    public class AdminCatalogChangesUnselectRequest
    {
        // Required
        public string ChangeId { get; }
        public string StoreId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminCatalogChangesUnselectRequest(string changeId, string storeId)
        {
            ChangeId = changeId;
            StoreId = storeId;
        }
    }


    // AdminCatalogChangesResource — admin-scoped catalog-changes operations.
    public class AdminCatalogChangesResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminCatalogChangesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Queries catalog changes</summary>
        /// <remarks>
        /// <para>Queries catalog changes by criteria with pagination support.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STORE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>storeId: Store identifier to query.</description></item>
        /// <item><description>action: Action type filter.</description></item>
        /// <item><description>itemSku: Item SKU filter.</description></item>
        /// <item><description>itemType: Item type filter.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>selected: When true, returns only selected changes.</description></item>
        /// <item><description>sortBy: Default is updatedAt:desc, allow values: [createdAt, createdAt:asc, createdAt:desc, updatedAt, updatedAt:asc, updatedAt:desc],and support sort group, eg: sortBy=title:asc,createdAt:desc. Make sure to always use more than one sort if the first sort is not an unique valuefor example, if you wish to sort by title, make sure to include other sort such as sku or createdAt after the first sort, eg: title:asc,updatedAt:desc</description></item>
        /// <item><description>status: Change status filter. Defaults to UNPUBLISHED.</description></item>
        /// <item><description>type: Change type filter.</description></item>
        /// <item><description>updatedAtEnd: Updated at end , using ISO 8601 format e.g. yyyy-MM-dd'T'HH:mm:ssZZ</description></item>
        /// <item><description>updatedAtStart: Updated at start , using ISO 8601 format e.g. yyyy-MM-dd'T'HH:mm:ssZZ</description></item>
        /// <item><description>withTotal: When true, includes the total count of catalog changes in the response.</description></item>
        /// </list>
        /// </remarks>
        // List — Queries catalog changes
        // GET /platform/admin/namespaces/{namespace}/stores/{storeId}/catalogChanges/byCriteria
        public async Task<PlatformModels.CatalogChangePagingResult> ListAsync(
            AdminCatalogChangesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/stores/{storeId}/catalogChanges/byCriteria")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("storeId", req.StoreId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("action", req.Action)
                .WithQueryParamOptional("itemSku", req.ItemSku)
                .WithQueryParamOptional("itemType", req.ItemType)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("selected", req.Selected?.ToString().ToLower())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .WithQueryParamOptional("status", req.Status)
                .WithQueryParamOptional("type", req.Type)
                .WithQueryParamOptional("updatedAtEnd", req.UpdatedAtEnd)
                .WithQueryParamOptional("updatedAtStart", req.UpdatedAtStart)
                .WithQueryParamOptional("withTotal", req.WithTotal?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.CatalogChangePagingResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Publishes all unpublished changes</summary>
        /// <remarks>
        /// <para>Publishes all unpublished catalog changes for the specified store.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STORE [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>storeId: Store identifier whose changes to publish.</description></item>
        /// </list>
        /// </remarks>
        // PublishAll — Publishes all unpublished changes
        // PUT /platform/admin/namespaces/{namespace}/stores/{storeId}/catalogChanges/publishAll
        public async Task<PlatformModels.StoreInfo> PublishAllAsync(
            AdminCatalogChangesPublishAllRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/stores/{storeId}/catalogChanges/publishAll")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("storeId", req.StoreId)
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.StoreInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Publishes selected unpublished changes</summary>
        /// <remarks>
        /// <para>Publishes only the selected unpublished catalog changes.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STORE [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>storeId: Store identifier whose selected changes to publish.</description></item>
        /// </list>
        /// </remarks>
        // PublishSelected — Publishes selected unpublished changes
        // PUT /platform/admin/namespaces/{namespace}/stores/{storeId}/catalogChanges/publishSelected
        public async Task<PlatformModels.StoreInfo> PublishSelectedAsync(
            AdminCatalogChangesPublishSelectedRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/stores/{storeId}/catalogChanges/publishSelected")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("storeId", req.StoreId)
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.StoreInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Selects all catalog changes</summary>
        /// <remarks>
        /// <para>Select all changes.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STORE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>storeId: Store identifier whose changes to select.</description></item>
        /// </list>
        /// </remarks>
        // SelectAll — Selects all catalog changes
        // PUT /platform/admin/namespaces/{namespace}/stores/{storeId}/catalogChanges/selectAll
        public async Task SelectAllAsync(
            AdminCatalogChangesSelectAllRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/stores/{storeId}/catalogChanges/selectAll")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("storeId", req.StoreId)
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Selects all catalog changes matching criteria</summary>
        /// <remarks>
        /// <para>Select all changes by criteria</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STORE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>storeId: Store identifier whose changes to select.</description></item>
        /// <item><description>action: Action type filter.</description></item>
        /// <item><description>itemSku: Item SKU filter.</description></item>
        /// <item><description>itemType: Item type filter.</description></item>
        /// <item><description>selected: When true, returns only selected changes.</description></item>
        /// <item><description>type: Change type filter.</description></item>
        /// <item><description>updatedAtEnd: Updated at end , using ISO 8601 format e.g. yyyy-MM-dd'T'HH:mm:ssZZ</description></item>
        /// <item><description>updatedAtStart: Updated at start , using ISO 8601 format e.g. yyyy-MM-dd'T'HH:mm:ssZZ</description></item>
        /// </list>
        /// </remarks>
        // SelectAllByCriteria — Selects all catalog changes matching criteria
        // PUT /platform/admin/namespaces/{namespace}/stores/{storeId}/catalogChanges/selectAllByCriteria
        public async Task SelectAllByCriteriaAsync(
            AdminCatalogChangesSelectAllByCriteriaRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/stores/{storeId}/catalogChanges/selectAllByCriteria")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("storeId", req.StoreId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("action", req.Action)
                .WithQueryParamOptional("itemSku", req.ItemSku)
                .WithQueryParamOptional("itemType", req.ItemType)
                .WithQueryParamOptional("selected", req.Selected?.ToString().ToLower())
                .WithQueryParamOptional("type", req.Type)
                .WithQueryParamOptional("updatedAtEnd", req.UpdatedAtEnd)
                .WithQueryParamOptional("updatedAtStart", req.UpdatedAtStart)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves catalog changes statistics</summary>
        /// <remarks>
        /// <para>Retrieves statistics for catalog changes matching the specified criteria.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STORE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>storeId: Store identifier to query statistics for.</description></item>
        /// <item><description>action: Action type filter.</description></item>
        /// <item><description>itemSku: Item SKU filter.</description></item>
        /// <item><description>itemType: Item type filter.</description></item>
        /// <item><description>type: Change type filter.</description></item>
        /// <item><description>updatedAtEnd: Updated at end , using ISO 8601 format e.g. yyyy-MM-dd'T'HH:mm:ssZZ</description></item>
        /// <item><description>updatedAtStart: Updated at start , using ISO 8601 format e.g. yyyy-MM-dd'T'HH:mm:ssZZ</description></item>
        /// </list>
        /// </remarks>
        // GetStatistics — Retrieves catalog changes statistics
        // GET /platform/admin/namespaces/{namespace}/stores/{storeId}/catalogChanges/statistics
        public async Task<PlatformModels.CatalogChangeStatistics> GetStatisticsAsync(
            AdminCatalogChangesGetStatisticsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/stores/{storeId}/catalogChanges/statistics")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("storeId", req.StoreId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("action", req.Action)
                .WithQueryParamOptional("itemSku", req.ItemSku)
                .WithQueryParamOptional("itemType", req.ItemType)
                .WithQueryParamOptional("type", req.Type)
                .WithQueryParamOptional("updatedAtEnd", req.UpdatedAtEnd)
                .WithQueryParamOptional("updatedAtStart", req.UpdatedAtStart)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.CatalogChangeStatistics>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Unselects all catalog changes</summary>
        /// <remarks>
        /// <para>Unselect all change.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STORE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>storeId: Store identifier whose changes to unselect.</description></item>
        /// </list>
        /// </remarks>
        // UnselectAll — Unselects all catalog changes
        // PUT /platform/admin/namespaces/{namespace}/stores/{storeId}/catalogChanges/unselectAll
        public async Task UnselectAllAsync(
            AdminCatalogChangesUnselectAllRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/stores/{storeId}/catalogChanges/unselectAll")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("storeId", req.StoreId)
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Selects a catalog change for partial publish</summary>
        /// <remarks>
        /// <para>Selects a catalog change to include it in the next partial publish.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STORE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>changeId: Change identifier to select.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>storeId: Store identifier containing the change.</description></item>
        /// </list>
        /// </remarks>
        // Select — Selects a catalog change for partial publish
        // PUT /platform/admin/namespaces/{namespace}/stores/{storeId}/catalogChanges/{changeId}/select
        public async Task SelectAsync(
            AdminCatalogChangesSelectRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/stores/{storeId}/catalogChanges/{changeId}/select")
                .WithPathParam("changeId", req.ChangeId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("storeId", req.StoreId)
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Unselects a catalog change</summary>
        /// <remarks>
        /// <para>Unselects a catalog change, excluding it from the next partial publish.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STORE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>changeId: Change identifier to unselect.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>storeId: Store identifier containing the change.</description></item>
        /// </list>
        /// </remarks>
        // Unselect — Unselects a catalog change
        // PUT /platform/admin/namespaces/{namespace}/stores/{storeId}/catalogChanges/{changeId}/unselect
        public async Task UnselectAsync(
            AdminCatalogChangesUnselectRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/stores/{storeId}/catalogChanges/{changeId}/unselect")
                .WithPathParam("changeId", req.ChangeId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("storeId", req.StoreId)
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

    }
}