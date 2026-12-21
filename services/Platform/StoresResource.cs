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




    // StoresListRequest — Lists all stores in a namespace
    // GET /platform/public/namespaces/{namespace}/stores
    public class StoresListRequest
    {
        // Optional
        public string Namespace { get; set; }

        public StoresListRequest()
        {
        }
    }


    // StoresResource — public-scoped stores operations.
    public class StoresResource
    {
        private readonly IAccelByteInstance _sdk;

        public StoresResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists all stores in a namespace</summary>
        /// <remarks>
        /// <para>Lists all stores in the namespace. Users with PREVIEW or SANDBOX permissions can view draft stores.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // List — Lists all stores in a namespace
        // GET /platform/public/namespaces/{namespace}/stores
        public async Task<List<PlatformModels.StoreInfo>> ListAsync(
            StoresListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/stores")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.StoreInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminStoresGetCatalogConfigRequest — Retrieves the catalog configuration
    // GET /platform/admin/namespaces/{namespace}/catalog/configs
    public class AdminStoresGetCatalogConfigRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminStoresGetCatalogConfigRequest()
        {
        }
    }

    // AdminStoresUpdateCatalogConfigRequest — Updates the catalog configuration
    // PUT /platform/admin/namespaces/{namespace}/catalog/configs
    public class AdminStoresUpdateCatalogConfigRequest
    {
        // Required
        public PlatformModels.CatalogConfigUpdate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminStoresUpdateCatalogConfigRequest(PlatformModels.CatalogConfigUpdate body)
        {
            Body = body;
        }
    }

    // AdminStoresListRequest — Lists stores in a namespace
    // GET /platform/admin/namespaces/{namespace}/stores
    public class AdminStoresListRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminStoresListRequest()
        {
        }
    }

    // AdminStoresCreateRequest — Creates a store
    // POST /platform/admin/namespaces/{namespace}/stores
    public class AdminStoresCreateRequest
    {
        // Required
        public PlatformModels.StoreCreate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminStoresCreateRequest(PlatformModels.StoreCreate body)
        {
            Body = body;
        }
    }

    // AdminStoresGetCatalogDefinitionRequest — Retrieves the catalog definition
    // GET /platform/admin/namespaces/{namespace}/stores/catalogDefinition
    public class AdminStoresGetCatalogDefinitionRequest
    {
        // Required
        public string CatalogType { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminStoresGetCatalogDefinitionRequest(string catalogType)
        {
            CatalogType = catalogType;
        }
    }

    // AdminStoresDownloadTemplateRequest — Downloads CSV templates for store import
    // GET /platform/admin/namespaces/{namespace}/stores/downloadCSVTemplates
    public class AdminStoresDownloadTemplateRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminStoresDownloadTemplateRequest()
        {
        }
    }

    // AdminStoresExportCsvRequest — Exports a store to CSV format
    // POST /platform/admin/namespaces/{namespace}/stores/exportByCSV
    public class AdminStoresExportCsvRequest
    {
        // Required
        public PlatformModels.ExportStoreToCSVRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminStoresExportCsvRequest(PlatformModels.ExportStoreToCSVRequest body)
        {
            Body = body;
        }
    }

    // AdminStoresGetPublishedRequest — Retrieves the published store
    // GET /platform/admin/namespaces/{namespace}/stores/published
    public class AdminStoresGetPublishedRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminStoresGetPublishedRequest()
        {
        }
    }

    // AdminStoresDeletePublishedRequest — Deletes the published store
    // DELETE /platform/admin/namespaces/{namespace}/stores/published
    public class AdminStoresDeletePublishedRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminStoresDeletePublishedRequest()
        {
        }
    }

    // AdminStoresGetBackupRequest — Retrieves the published store's backup
    // GET /platform/admin/namespaces/{namespace}/stores/published/backup
    public class AdminStoresGetBackupRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminStoresGetBackupRequest()
        {
        }
    }

    // AdminStoresRollbackRequest — Rolls back the published store
    // PUT /platform/admin/namespaces/{namespace}/stores/published/rollback
    public class AdminStoresRollbackRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminStoresRollbackRequest()
        {
        }
    }

    // AdminStoresGetRequest — Retrieves a store
    // GET /platform/admin/namespaces/{namespace}/stores/{storeId}
    public class AdminStoresGetRequest
    {
        // Required
        public string StoreId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminStoresGetRequest(string storeId)
        {
            StoreId = storeId;
        }
    }

    // AdminStoresUpdateRequest — Updates a store
    // PUT /platform/admin/namespaces/{namespace}/stores/{storeId}
    public class AdminStoresUpdateRequest
    {
        // Required
        public string StoreId { get; }
        public PlatformModels.StoreUpdate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminStoresUpdateRequest(string storeId, PlatformModels.StoreUpdate body)
        {
            StoreId = storeId;
            Body = body;
        }
    }

    // AdminStoresDeleteRequest — Deletes a store
    // DELETE /platform/admin/namespaces/{namespace}/stores/{storeId}
    public class AdminStoresDeleteRequest
    {
        // Required
        public string StoreId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminStoresDeleteRequest(string storeId)
        {
            StoreId = storeId;
        }
    }

    // AdminStoresCloneRequest — Clones a store
    // PUT /platform/admin/namespaces/{namespace}/stores/{storeId}/clone
    public class AdminStoresCloneRequest
    {
        // Required
        public string StoreId { get; }

        // Optional
        public string Namespace { get; set; }
        public string TargetStoreId { get; set; }

        public AdminStoresCloneRequest(string storeId)
        {
            StoreId = storeId;
        }
    }

    // AdminStoresGetImportHistoryRequest — Queries store import history
    // GET /platform/admin/namespaces/{namespace}/stores/{storeId}/import/history
    public class AdminStoresGetImportHistoryRequest
    {
        // Required
        public string StoreId { get; }

        // Optional
        public string Namespace { get; set; }
        public string End { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public string SortBy { get; set; }
        public string Start { get; set; }
        public bool? Success { get; set; }

        public AdminStoresGetImportHistoryRequest(string storeId)
        {
            StoreId = storeId;
        }
    }

    // AdminStoresImportCsvRequest — Imports a store from CSV format
    // POST /platform/admin/namespaces/{namespace}/stores/{storeId}/importByCSV
    public class AdminStoresImportCsvRequest
    {
        // Required
        public string StoreId { get; }

        // Optional
        public string Namespace { get; set; }
        public System.IO.Stream Category { get; set; }
        public System.IO.Stream Display { get; set; }
        public System.IO.Stream Item { get; set; }
        public string Notes { get; set; }
        public System.IO.Stream Section { get; set; }

        public AdminStoresImportCsvRequest(string storeId)
        {
            StoreId = storeId;
        }
    }

    // AdminStoresImportRequest — Imports a store from a file
    // PUT /platform/v2/admin/namespaces/{namespace}/stores/import
    public class AdminStoresImportRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string StoreId { get; set; }
        public bool? StrictMode { get; set; }
        public System.IO.Stream File { get; set; }

        public AdminStoresImportRequest()
        {
        }
    }

    // AdminStoresExportRequest — Exports a store's items
    // POST /platform/v2/admin/namespaces/{namespace}/stores/{storeId}/export
    public class AdminStoresExportRequest
    {
        // Required
        public string StoreId { get; }
        public PlatformModels.ExportStoreRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminStoresExportRequest(string storeId, PlatformModels.ExportStoreRequest body)
        {
            StoreId = storeId;
            Body = body;
        }
    }


    // AdminStoresResource — admin-scoped stores operations.
    public class AdminStoresResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminStoresResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves the catalog configuration</summary>
        /// <remarks>
        /// <para>Get catalog config.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STORE[READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetCatalogConfig — Retrieves the catalog configuration
        // GET /platform/admin/namespaces/{namespace}/catalog/configs
        public async Task<PlatformModels.CatalogConfigInfo> GetCatalogConfigAsync(
            AdminStoresGetCatalogConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/catalog/configs")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.CatalogConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the catalog configuration</summary>
        /// <remarks>
        /// <para>Update catalog config. Other detail info: Returns: updated catalog config</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STORE[UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateCatalogConfig — Updates the catalog configuration
        // PUT /platform/admin/namespaces/{namespace}/catalog/configs
        public async Task<PlatformModels.CatalogConfigInfo> UpdateCatalogConfigAsync(
            AdminStoresUpdateCatalogConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/catalog/configs")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.CatalogConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists stores in a namespace</summary>
        /// <remarks>
        /// <para>Lists all stores available in the specified namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STORE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // List — Lists stores in a namespace
        // GET /platform/admin/namespaces/{namespace}/stores
        public async Task<List<PlatformModels.StoreInfo>> ListAsync(
            AdminStoresListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/stores")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.StoreInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a store</summary>
        /// <remarks>
        /// <para>Creates a new unpublished store in the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STORE [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a store
        // POST /platform/admin/namespaces/{namespace}/stores
        public async Task<PlatformModels.StoreInfo> CreateAsync(
            AdminStoresCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/stores")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.StoreInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves the catalog definition</summary>
        /// <remarks>
        /// <para>Retrieves the catalog definition used for importing and exporting store data by CSV.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STORE[READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>catalogType: Catalog type to retrieve the definition for.</description></item>
        /// </list>
        /// </remarks>
        // GetCatalogDefinition — Retrieves the catalog definition
        // GET /platform/admin/namespaces/{namespace}/stores/catalogDefinition
        public async Task<List<PlatformModels.CatalogDefinitionInfo>> GetCatalogDefinitionAsync(
            AdminStoresGetCatalogDefinitionRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/stores/catalogDefinition")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("catalogType", req.CatalogType)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.CatalogDefinitionInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Downloads CSV templates for store import</summary>
        /// <remarks>
        /// <para>Downloads CSV templates used for importing store data.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STORE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // DownloadTemplate — Downloads CSV templates for store import
        // GET /platform/admin/namespaces/{namespace}/stores/downloadCSVTemplates
        public async Task<System.IO.Stream> DownloadTemplateAsync(
            AdminStoresDownloadTemplateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/stores/downloadCSVTemplates")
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

        /// <summary>Exports a store to CSV format</summary>
        /// <remarks>
        /// <para>Exports store catalog data to CSV format.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STORE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ExportCsv — Exports a store to CSV format
        // POST /platform/admin/namespaces/{namespace}/stores/exportByCSV
        public async Task<System.IO.Stream> ExportCsvAsync(
            AdminStoresExportCsvRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/stores/exportByCSV")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return new System.IO.MemoryStream(resp.Body);
        }

        /// <summary>Retrieves the published store</summary>
        /// <remarks>
        /// <para>Retrieves basic information for the published store, excluding category and item details.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STORE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetPublished — Retrieves the published store
        // GET /platform/admin/namespaces/{namespace}/stores/published
        public async Task<PlatformModels.StoreInfo> GetPublishedAsync(
            AdminStoresGetPublishedRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/stores/published")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.StoreInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes the published store</summary>
        /// <remarks>
        /// <para>Deletes the published store, including all categories and items. Do not call this operation after the store launches publicly.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STORE [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // DeletePublished — Deletes the published store
        // DELETE /platform/admin/namespaces/{namespace}/stores/published
        public async Task<PlatformModels.StoreInfo> DeletePublishedAsync(
            AdminStoresDeletePublishedRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/stores/published")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.StoreInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves the published store's backup</summary>
        /// <remarks>
        /// <para>Retrieves the backup snapshot for the published store.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STORE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetBackup — Retrieves the published store's backup
        // GET /platform/admin/namespaces/{namespace}/stores/published/backup
        public async Task<PlatformModels.StoreBackupInfo> GetBackupAsync(
            AdminStoresGetBackupRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/stores/published/backup")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.StoreBackupInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Rolls back the published store</summary>
        /// <remarks>
        /// <para>Rolls back the published store to its previous backup state.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STORE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Rollback — Rolls back the published store
        // PUT /platform/admin/namespaces/{namespace}/stores/published/rollback
        public async Task<PlatformModels.StoreInfo> RollbackAsync(
            AdminStoresRollbackRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/stores/published/rollback")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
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

        /// <summary>Retrieves a store</summary>
        /// <remarks>
        /// <para>Retrieves data for the specified store.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STORE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>storeId: Store identifier to retrieve.</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a store
        // GET /platform/admin/namespaces/{namespace}/stores/{storeId}
        public async Task<PlatformModels.StoreInfo> GetAsync(
            AdminStoresGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/stores/{storeId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("storeId", req.StoreId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.StoreInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a store</summary>
        /// <remarks>
        /// <para>Updates basic information for the specified store.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STORE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>storeId: Store identifier to update.</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a store
        // PUT /platform/admin/namespaces/{namespace}/stores/{storeId}
        public async Task<PlatformModels.StoreInfo> UpdateAsync(
            AdminStoresUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/stores/{storeId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("storeId", req.StoreId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.StoreInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a store</summary>
        /// <remarks>
        /// <para>Deletes a store. Unpublish the store before deleting it.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STORE [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>storeId: Store identifier to delete.</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a store
        // DELETE /platform/admin/namespaces/{namespace}/stores/{storeId}
        public async Task<PlatformModels.StoreInfo> DeleteAsync(
            AdminStoresDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/stores/{storeId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("storeId", req.StoreId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.StoreInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Clones a store</summary>
        /// <remarks>
        /// <para>Clones a store, typically to copy draft changes into the published store.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STORE [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>storeId: Store identifier to clone from.</description></item>
        /// <item><description>targetStoreId: Store identifier to clone into. Defaults to the published store.</description></item>
        /// </list>
        /// </remarks>
        // Clone — Clones a store
        // PUT /platform/admin/namespaces/{namespace}/stores/{storeId}/clone
        public async Task<PlatformModels.StoreInfo> CloneAsync(
            AdminStoresCloneRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/stores/{storeId}/clone")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("storeId", req.StoreId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("targetStoreId", req.TargetStoreId)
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

        /// <summary>Queries store import history</summary>
        /// <remarks>
        /// <para>Queries the import history for the specified store. Returns paginated results using offset and limit.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STORE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>storeId: Store identifier to query import history for.</description></item>
        /// <item><description>end: End of the date range filter (ISO 8601 timestamp).</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Default createdAt:desc. Allowed values: [createdAt:asc, createdAt:desc]</description></item>
        /// <item><description>start: Start of the date range filter (ISO 8601 timestamp).</description></item>
        /// <item><description>success: When true, returns only successful imports.</description></item>
        /// </list>
        /// </remarks>
        // GetImportHistory — Queries store import history
        // GET /platform/admin/namespaces/{namespace}/stores/{storeId}/import/history
        public async Task<PlatformModels.ImportStoreHistoryPagingResult> GetImportHistoryAsync(
            AdminStoresGetImportHistoryRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/stores/{storeId}/import/history")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("storeId", req.StoreId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("end", req.End)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .WithQueryParamOptional("start", req.Start)
                .WithQueryParamOptional("success", req.Success?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.ImportStoreHistoryPagingResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Imports a store from CSV format</summary>
        /// <remarks>
        /// <para>Imports store data from a CSV file. The import must include at least one of: item, section, display, or category.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STORE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>storeId: Store identifier to import into.</description></item>
        /// <item><description>category: Include category data from the CSV file.</description></item>
        /// <item><description>display: Include display data from the CSV file.</description></item>
        /// <item><description>item: Include item data from the CSV file.</description></item>
        /// <item><description>notes: Notes for this import operation.</description></item>
        /// <item><description>section: Include section data from the CSV file.</description></item>
        /// </list>
        /// </remarks>
        // ImportCsv — Imports a store from CSV format
        // POST /platform/admin/namespaces/{namespace}/stores/{storeId}/importByCSV
        public async Task<PlatformModels.ImportStoreResult> ImportCsvAsync(
            AdminStoresImportCsvRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/stores/{storeId}/importByCSV")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("storeId", req.StoreId)
                .WithBearerToken(ct)
                .WithMultipartFile("category", req.Category, "category")
                .WithMultipartFile("display", req.Display, "display")
                .WithMultipartFile("item", req.Item, "item")
                .WithFormParamOptional("notes", req.Notes)
                .WithMultipartFile("section", req.Section, "section")
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.ImportStoreResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Imports a store from a file</summary>
        /// <remarks>
        /// <para>Imports a store from a file.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STORE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>storeId: Default we will use published store id,and will create published store if it dose not exist</description></item>
        /// <item><description>strictMode: Default strict mode is true, if strict mode is false, will not do any validation.</description></item>
        /// <item><description>file: Store export file to import.</description></item>
        /// </list>
        /// </remarks>
        // Import — Imports a store from a file
        // PUT /platform/v2/admin/namespaces/{namespace}/stores/import
        public async Task<PlatformModels.ImportStoreResult> ImportAsync(
            AdminStoresImportRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/v2/admin/namespaces/{namespace}/stores/import")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("storeId", req.StoreId)
                .WithQueryParamOptional("strictMode", req.StrictMode?.ToString().ToLower())
                .WithMultipartFile("file", req.File, "file")
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.ImportStoreResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Exports a store's items</summary>
        /// <remarks>
        /// <para>Exports all or a selected subset of items from a store.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STORE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>storeId: Store ID.</description></item>
        /// </list>
        /// </remarks>
        // Export — Exports a store's items
        // POST /platform/v2/admin/namespaces/{namespace}/stores/{storeId}/export
        public async Task<System.IO.Stream> ExportAsync(
            AdminStoresExportRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/v2/admin/namespaces/{namespace}/stores/{storeId}/export")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("storeId", req.StoreId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return new System.IO.MemoryStream(resp.Body);
        }

    }
}