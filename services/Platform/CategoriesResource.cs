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




    // CategoriesListRequest — Retrieves root categories
    // GET /platform/public/namespaces/{namespace}/categories
    public class CategoriesListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string Language { get; set; }
        public string StoreId { get; set; }

        public CategoriesListRequest()
        {
        }
    }

    // CategoriesDownloadRequest — Downloads the store's full category structure
    // GET /platform/public/namespaces/{namespace}/categories/download
    public class CategoriesDownloadRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string Language { get; set; }
        public string StoreId { get; set; }

        public CategoriesDownloadRequest()
        {
        }
    }

    // CategoriesGetRequest — Retrieves a category by path
    // GET /platform/public/namespaces/{namespace}/categories/{categoryPath}
    public class CategoriesGetRequest
    {
        // Required
        public string CategoryPath { get; }

        // Optional
        public string Namespace { get; set; }
        public string Language { get; set; }
        public string StoreId { get; set; }

        public CategoriesGetRequest(string categoryPath)
        {
            CategoryPath = categoryPath;
        }
    }

    // CategoriesListChildrenRequest — Retrieves child categories for a given category path
    // GET /platform/public/namespaces/{namespace}/categories/{categoryPath}/children
    public class CategoriesListChildrenRequest
    {
        // Required
        public string CategoryPath { get; }

        // Optional
        public string Namespace { get; set; }
        public string Language { get; set; }
        public string StoreId { get; set; }

        public CategoriesListChildrenRequest(string categoryPath)
        {
            CategoryPath = categoryPath;
        }
    }

    // CategoriesListDescendantsRequest — Retrieves all descendant categories for a given category path
    // GET /platform/public/namespaces/{namespace}/categories/{categoryPath}/descendants
    public class CategoriesListDescendantsRequest
    {
        // Required
        public string CategoryPath { get; }

        // Optional
        public string Namespace { get; set; }
        public string Language { get; set; }
        public string StoreId { get; set; }

        public CategoriesListDescendantsRequest(string categoryPath)
        {
            CategoryPath = categoryPath;
        }
    }


    // CategoriesResource — public-scoped categories operations.
    public class CategoriesResource
    {
        private readonly IAccelByteInstance _sdk;

        public CategoriesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves root categories</summary>
        /// <remarks>
        /// <para>Retrieves root categories from a store. Users with PREVIEW or SANDBOX permissions can view draft store categories.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>language: Language code for localizing category display names.</description></item>
        /// <item><description>storeId: Store to query. Defaults to the published store.</description></item>
        /// </list>
        /// </remarks>
        // List — Retrieves root categories
        // GET /platform/public/namespaces/{namespace}/categories
        public async Task<List<PlatformModels.CategoryInfo>> ListAsync(
            CategoriesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/categories")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                
                .WithQueryParamOptional("language", req.Language)
                .WithQueryParamOptional("storeId", req.StoreId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.CategoryInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Downloads the store's full category structure</summary>
        /// <remarks>
        /// <para>Downloads the store's full category hierarchy. Users with PREVIEW or SANDBOX permissions can view draft store content.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>language: Language code for localizing category display names.</description></item>
        /// <item><description>storeId: Store to query. Defaults to the published store.</description></item>
        /// </list>
        /// </remarks>
        // Download — Downloads the store's full category structure
        // GET /platform/public/namespaces/{namespace}/categories/download
        public async Task<List<PlatformModels.HierarchicalCategoryInfo>> DownloadAsync(
            CategoriesDownloadRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/categories/download")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                
                .WithQueryParamOptional("language", req.Language)
                .WithQueryParamOptional("storeId", req.StoreId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.HierarchicalCategoryInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a category by path</summary>
        /// <remarks>
        /// <para>Retrieves a category by its path. Users with PREVIEW or SANDBOX permissions can view draft store categories.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>categoryPath: URL-encoded category path (e.g., '/electronics/phones').</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>language: Language code for localizing category display names.</description></item>
        /// <item><description>storeId: Store to query. Defaults to the published store.</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a category by path
        // GET /platform/public/namespaces/{namespace}/categories/{categoryPath}
        public async Task<PlatformModels.CategoryInfo> GetAsync(
            CategoriesGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/categories/{categoryPath}")
                .WithPathParam("categoryPath", req.CategoryPath)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                
                .WithQueryParamOptional("language", req.Language)
                .WithQueryParamOptional("storeId", req.StoreId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.CategoryInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves child categories for a given category path</summary>
        /// <remarks>
        /// <para>Retrieves the direct child categories of a given category path. Users with PREVIEW or SANDBOX permissions can view draft store categories.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>categoryPath: URL-encoded category path.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>language: Language code for localizing category display names.</description></item>
        /// <item><description>storeId: Store to query. Defaults to the published store.</description></item>
        /// </list>
        /// </remarks>
        // ListChildren — Retrieves child categories for a given category path
        // GET /platform/public/namespaces/{namespace}/categories/{categoryPath}/children
        public async Task<List<PlatformModels.CategoryInfo>> ListChildrenAsync(
            CategoriesListChildrenRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/categories/{categoryPath}/children")
                .WithPathParam("categoryPath", req.CategoryPath)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                
                .WithQueryParamOptional("language", req.Language)
                .WithQueryParamOptional("storeId", req.StoreId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.CategoryInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves all descendant categories for a given category path</summary>
        /// <remarks>
        /// <para>Retrieves all descendant categories (at any depth) of a given category path. Users with PREVIEW or SANDBOX permissions can view draft store categories.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>categoryPath: URL-encoded category path.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>language: Language code for localizing category display names.</description></item>
        /// <item><description>storeId: Store to query. Defaults to the published store.</description></item>
        /// </list>
        /// </remarks>
        // ListDescendants — Retrieves all descendant categories for a given category path
        // GET /platform/public/namespaces/{namespace}/categories/{categoryPath}/descendants
        public async Task<List<PlatformModels.CategoryInfo>> ListDescendantsAsync(
            CategoriesListDescendantsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/categories/{categoryPath}/descendants")
                .WithPathParam("categoryPath", req.CategoryPath)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                
                .WithQueryParamOptional("language", req.Language)
                .WithQueryParamOptional("storeId", req.StoreId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.CategoryInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminCategoriesListRequest — Retrieves root categories
    // GET /platform/admin/namespaces/{namespace}/categories
    public class AdminCategoriesListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string StoreId { get; set; }

        public AdminCategoriesListRequest()
        {
        }
    }

    // AdminCategoriesCreateRequest — Creates a category
    // POST /platform/admin/namespaces/{namespace}/categories
    public class AdminCategoriesCreateRequest
    {
        // Required
        public string StoreId { get; }
        public PlatformModels.CategoryCreate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminCategoriesCreateRequest(string storeId, PlatformModels.CategoryCreate body)
        {
            StoreId = storeId;
            Body = body;
        }
    }

    // AdminCategoriesListBasicRequest — Lists all categories with basic information
    // GET /platform/admin/namespaces/{namespace}/categories/basic
    public class AdminCategoriesListBasicRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string StoreId { get; set; }

        public AdminCategoriesListBasicRequest()
        {
        }
    }

    // AdminCategoriesGetRequest — Retrieves a category by path
    // GET /platform/admin/namespaces/{namespace}/categories/{categoryPath}
    public class AdminCategoriesGetRequest
    {
        // Required
        public string CategoryPath { get; }

        // Optional
        public string Namespace { get; set; }
        public string StoreId { get; set; }

        public AdminCategoriesGetRequest(string categoryPath)
        {
            CategoryPath = categoryPath;
        }
    }

    // AdminCategoriesUpdateRequest — Updates a category
    // PUT /platform/admin/namespaces/{namespace}/categories/{categoryPath}
    public class AdminCategoriesUpdateRequest
    {
        // Required
        public string CategoryPath { get; }
        public string StoreId { get; }
        public PlatformModels.CategoryUpdate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminCategoriesUpdateRequest(string categoryPath, string storeId, PlatformModels.CategoryUpdate body)
        {
            CategoryPath = categoryPath;
            StoreId = storeId;
            Body = body;
        }
    }

    // AdminCategoriesDeleteRequest — Deletes a category by path
    // DELETE /platform/admin/namespaces/{namespace}/categories/{categoryPath}
    public class AdminCategoriesDeleteRequest
    {
        // Required
        public string CategoryPath { get; }
        public string StoreId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminCategoriesDeleteRequest(string categoryPath, string storeId)
        {
            CategoryPath = categoryPath;
            StoreId = storeId;
        }
    }

    // AdminCategoriesListChildrenRequest — Retrieves child categories by parent path
    // GET /platform/admin/namespaces/{namespace}/categories/{categoryPath}/children
    public class AdminCategoriesListChildrenRequest
    {
        // Required
        public string CategoryPath { get; }

        // Optional
        public string Namespace { get; set; }
        public string StoreId { get; set; }

        public AdminCategoriesListChildrenRequest(string categoryPath)
        {
            CategoryPath = categoryPath;
        }
    }

    // AdminCategoriesListDescendantsRequest — Retrieves all descendant categories by path
    // GET /platform/admin/namespaces/{namespace}/categories/{categoryPath}/descendants
    public class AdminCategoriesListDescendantsRequest
    {
        // Required
        public string CategoryPath { get; }

        // Optional
        public string Namespace { get; set; }
        public string StoreId { get; set; }

        public AdminCategoriesListDescendantsRequest(string categoryPath)
        {
            CategoryPath = categoryPath;
        }
    }


    // AdminCategoriesResource — admin-scoped categories operations.
    public class AdminCategoriesResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminCategoriesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves root categories</summary>
        /// <remarks>
        /// <para>Retrieves root categories for the specified store.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CATEGORY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>storeId: Store ID to query. Defaults to the published store ID when not specified.</description></item>
        /// </list>
        /// </remarks>
        // List — Retrieves root categories
        // GET /platform/admin/namespaces/{namespace}/categories
        public async Task<List<PlatformModels.FullCategoryInfo>> ListAsync(
            AdminCategoriesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/categories")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("storeId", req.StoreId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.FullCategoryInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a category</summary>
        /// <remarks>
        /// <para>Creates a category identified by a slash-delimited path. Categories support localized display names.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CATEGORY [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>storeId: Store ID to add the category to. Defaults to the published store ID when not specified.</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a category
        // POST /platform/admin/namespaces/{namespace}/categories
        public async Task<PlatformModels.FullCategoryInfo> CreateAsync(
            AdminCategoriesCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/categories")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("storeId", req.StoreId)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.FullCategoryInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists all categories with basic information</summary>
        /// <remarks>
        /// <para>Lists all categories in the store ordered by category path.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CATEGORY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>storeId: Store ID to query. Defaults to the published store ID when not specified.</description></item>
        /// </list>
        /// </remarks>
        // ListBasic — Lists all categories with basic information
        // GET /platform/admin/namespaces/{namespace}/categories/basic
        public async Task<List<PlatformModels.BasicCategoryInfo>> ListBasicAsync(
            AdminCategoriesListBasicRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/categories/basic")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("storeId", req.StoreId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.BasicCategoryInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a category by path</summary>
        /// <remarks>
        /// <para>Retrieves a category by its path.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CATEGORY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>categoryPath: URL-encoded category path.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>storeId: Store ID to query. Defaults to the published store ID when not specified.</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a category by path
        // GET /platform/admin/namespaces/{namespace}/categories/{categoryPath}
        public async Task<PlatformModels.FullCategoryInfo> GetAsync(
            AdminCategoriesGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/categories/{categoryPath}")
                .WithPathParam("categoryPath", req.CategoryPath)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("storeId", req.StoreId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.FullCategoryInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a category</summary>
        /// <remarks>
        /// <para>Updates a category's localized display names.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CATEGORY [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>categoryPath: URL-encoded category path.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>storeId: Store ID to update in. Defaults to the published store ID when not specified.</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a category
        // PUT /platform/admin/namespaces/{namespace}/categories/{categoryPath}
        public async Task<PlatformModels.FullCategoryInfo> UpdateAsync(
            AdminCategoriesUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/categories/{categoryPath}")
                .WithPathParam("categoryPath", req.CategoryPath)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("storeId", req.StoreId)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.FullCategoryInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a category by path</summary>
        /// <remarks>
        /// <para>Deletes a category by its path.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CATEGORY [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>categoryPath: URL-encoded category path.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>storeId: Store ID to delete from. Defaults to the published store ID when not specified.</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a category by path
        // DELETE /platform/admin/namespaces/{namespace}/categories/{categoryPath}
        public async Task<PlatformModels.FullCategoryInfo> DeleteAsync(
            AdminCategoriesDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/categories/{categoryPath}")
                .WithPathParam("categoryPath", req.CategoryPath)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("storeId", req.StoreId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.FullCategoryInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves child categories by parent path</summary>
        /// <remarks>
        /// <para>Retrieves direct child categories of the specified parent category path.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CATEGORY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>categoryPath: URL-encoded parent category path.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>storeId: Store ID to query. Defaults to the published store ID when not specified.</description></item>
        /// </list>
        /// </remarks>
        // ListChildren — Retrieves child categories by parent path
        // GET /platform/admin/namespaces/{namespace}/categories/{categoryPath}/children
        public async Task<List<PlatformModels.FullCategoryInfo>> ListChildrenAsync(
            AdminCategoriesListChildrenRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/categories/{categoryPath}/children")
                .WithPathParam("categoryPath", req.CategoryPath)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("storeId", req.StoreId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.FullCategoryInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves all descendant categories by path</summary>
        /// <remarks>
        /// <para>Retrieves all descendant categories of the specified ancestor category path.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CATEGORY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>categoryPath: URL-encoded ancestor category path.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>storeId: Store ID to query. Defaults to the published store ID when not specified.</description></item>
        /// </list>
        /// </remarks>
        // ListDescendants — Retrieves all descendant categories by path
        // GET /platform/admin/namespaces/{namespace}/categories/{categoryPath}/descendants
        public async Task<List<PlatformModels.FullCategoryInfo>> ListDescendantsAsync(
            AdminCategoriesListDescendantsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/categories/{categoryPath}/descendants")
                .WithPathParam("categoryPath", req.CategoryPath)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("storeId", req.StoreId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.FullCategoryInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}