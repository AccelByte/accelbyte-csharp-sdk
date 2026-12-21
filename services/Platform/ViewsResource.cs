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




    // ViewsListRequest — Lists all views for a user
    // GET /platform/public/namespaces/{namespace}/users/{userId}/views
    public class ViewsListRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public string Language { get; set; }
        public string StoreId { get; set; }

        public ViewsListRequest(string userId)
        {
            UserId = userId;
        }
    }


    // ViewsResource — public-scoped views operations.
    public class ViewsResource
    {
        private readonly IAccelByteInstance _sdk;

        public ViewsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists all views for a user</summary>
        /// <remarks>
        /// <para>Lists all store views available to a user. Users with PREVIEW permission can view draft views.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:STORE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>language: Language code for localized content.</description></item>
        /// <item><description>storeId: Store to retrieve views from; defaults to the published store.</description></item>
        /// </list>
        /// </remarks>
        // List — Lists all views for a user
        // GET /platform/public/namespaces/{namespace}/users/{userId}/views
        public async Task<List<PlatformModels.ViewInfo>> ListAsync(
            ViewsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/views")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("language", req.Language)
                .WithQueryParamOptional("storeId", req.StoreId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.ViewInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminViewsListRequest — Lists all views in a store
    // GET /platform/admin/namespaces/{namespace}/views
    public class AdminViewsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string StoreId { get; set; }

        public AdminViewsListRequest()
        {
        }
    }

    // AdminViewsCreateRequest — Creates a view
    // POST /platform/admin/namespaces/{namespace}/views
    public class AdminViewsCreateRequest
    {
        // Required
        public string StoreId { get; }
        public PlatformModels.ViewCreate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminViewsCreateRequest(string storeId, PlatformModels.ViewCreate body)
        {
            StoreId = storeId;
            Body = body;
        }
    }

    // AdminViewsGetRequest — Retrieves a view
    // GET /platform/admin/namespaces/{namespace}/views/{viewId}
    public class AdminViewsGetRequest
    {
        // Required
        public string ViewId { get; }

        // Optional
        public string Namespace { get; set; }
        public string StoreId { get; set; }

        public AdminViewsGetRequest(string viewId)
        {
            ViewId = viewId;
        }
    }

    // AdminViewsUpdateRequest — Updates a view
    // PUT /platform/admin/namespaces/{namespace}/views/{viewId}
    public class AdminViewsUpdateRequest
    {
        // Required
        public string ViewId { get; }
        public string StoreId { get; }
        public PlatformModels.ViewUpdate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminViewsUpdateRequest(string viewId, string storeId, PlatformModels.ViewUpdate body)
        {
            ViewId = viewId;
            StoreId = storeId;
            Body = body;
        }
    }

    // AdminViewsDeleteRequest — Deletes a view
    // DELETE /platform/admin/namespaces/{namespace}/views/{viewId}
    public class AdminViewsDeleteRequest
    {
        // Required
        public string ViewId { get; }
        public string StoreId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminViewsDeleteRequest(string viewId, string storeId)
        {
            ViewId = viewId;
            StoreId = storeId;
        }
    }


    // AdminViewsResource — admin-scoped views operations.
    public class AdminViewsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminViewsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists all views in a store</summary>
        /// <remarks>
        /// <para>Lists all views in the specified store.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STORE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>storeId: Store to query. Defaults to the published store.</description></item>
        /// </list>
        /// </remarks>
        // List — Lists all views in a store
        // GET /platform/admin/namespaces/{namespace}/views
        public async Task<List<PlatformModels.ListViewInfo>> ListAsync(
            AdminViewsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/views")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("storeId", req.StoreId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.ListViewInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a view</summary>
        /// <remarks>
        /// <para>Creates a view in the specified store. Localization key restrictions: keys cannot contain '.' (e.g., 'data.2') or start with '$' (e.g., '$data').</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STORE [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>storeId: Store to add the view to. Defaults to the draft store.</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a view
        // POST /platform/admin/namespaces/{namespace}/views
        public async Task<PlatformModels.FullViewInfo> CreateAsync(
            AdminViewsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/views")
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

            return JsonConvert.DeserializeObject<PlatformModels.FullViewInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a view</summary>
        /// <remarks>
        /// <para>Retrieves a view by its identifier.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STORE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>viewId: View identifier.</description></item>
        /// <item><description>storeId: Store to query. Defaults to the published store.</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a view
        // GET /platform/admin/namespaces/{namespace}/views/{viewId}
        public async Task<PlatformModels.FullViewInfo> GetAsync(
            AdminViewsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/views/{viewId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("viewId", req.ViewId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("storeId", req.StoreId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.FullViewInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a view</summary>
        /// <remarks>
        /// <para>Updates a view. Localization key restrictions: keys cannot contain '.' (e.g., 'data.2') or start with '$' (e.g., '$data').</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STORE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>viewId: View identifier.</description></item>
        /// <item><description>storeId: Store containing the view. Defaults to the draft store.</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a view
        // PUT /platform/admin/namespaces/{namespace}/views/{viewId}
        public async Task<PlatformModels.FullViewInfo> UpdateAsync(
            AdminViewsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/views/{viewId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("viewId", req.ViewId)
                .WithBearerToken(ct)
                .WithQueryParam("storeId", req.StoreId)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.FullViewInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a view</summary>
        /// <remarks>
        /// <para>Deletes a view and all its related sections.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STORE [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>viewId: View identifier.</description></item>
        /// <item><description>storeId: Store containing the view. Defaults to the draft store.</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a view
        // DELETE /platform/admin/namespaces/{namespace}/views/{viewId}
        public async Task DeleteAsync(
            AdminViewsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/views/{viewId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("viewId", req.ViewId)
                .WithBearerToken(ct)
                .WithQueryParam("storeId", req.StoreId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

    }
}