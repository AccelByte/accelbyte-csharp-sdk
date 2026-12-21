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
using CsmModels = AccelByte.SDK.Services.Csm.Models;

namespace AccelByte.SDK.Services.Csm
{





    // AdminAppUiListRequest — Lists all App UI instances in a namespace
    // GET /csm/v1/admin/namespaces/{namespace}/app-ui
    public class AdminAppUiListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public string Name { get; set; }
        public long? Offset { get; set; }

        public AdminAppUiListRequest()
        {
        }
    }

    // AdminAppUiCreateRequest — Creates an App UI instance
    // POST /csm/v1/admin/namespaces/{namespace}/app-ui
    public class AdminAppUiCreateRequest
    {
        // Required
        public CsmModels.ApimodelCreateAppUIRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminAppUiCreateRequest(CsmModels.ApimodelCreateAppUIRequest body)
        {
            Body = body;
        }
    }

    // AdminAppUiDeleteRequest — Deletes an App UI instance
    // DELETE /csm/v1/admin/namespaces/{namespace}/app-ui/{appUiName}
    public class AdminAppUiDeleteRequest
    {
        // Required
        public string AppUiName { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminAppUiDeleteRequest(string appUiName)
        {
            AppUiName = appUiName;
        }
    }

    // AdminAppUiUploadAssetsRequest — Uploads App UI assets as a ZIP archive
    // POST /csm/v1/admin/namespaces/{namespace}/app-ui/{appUiName}/files/upload
    public class AdminAppUiUploadAssetsRequest
    {
        // Required
        public string AppUiName { get; }
        public System.IO.Stream File { get; }

        // Optional
        public string Namespace { get; set; }
        public string Version { get; set; }

        public AdminAppUiUploadAssetsRequest(string appUiName, System.IO.Stream file)
        {
            AppUiName = appUiName;
            File = file;
        }
    }


    // AdminAppUiResource — admin-scoped app-ui operations.
    public class AdminAppUiResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminAppUiResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists all App UI instances in a namespace</summary>
        /// <remarks>
        /// <para>Retrieves a paginated list of App UI instances. Supports filtering by name and pagination using limit/offset.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:EXTEND:APPUI [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>name: Filter by app UI name</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // List — Lists all App UI instances in a namespace
        // GET /csm/v1/admin/namespaces/{namespace}/app-ui
        public async Task<CsmModels.ApimodelListAppUIResponse> ListAsync(
            AdminAppUiListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/csm/v1/admin/namespaces/{namespace}/app-ui")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("name", req.Name)
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelListAppUIResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates an App UI instance</summary>
        /// <remarks>
        /// <para>Creates a new App UI configuration. The App UI can be hosted by AccelByte (the default) or externally.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:EXTEND:APPUI [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates an App UI instance
        // POST /csm/v1/admin/namespaces/{namespace}/app-ui
        public async Task<CsmModels.ApimodelAppUIResponse> CreateAsync(
            AdminAppUiCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/csm/v1/admin/namespaces/{namespace}/app-ui")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelAppUIResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes an App UI instance</summary>
        /// <remarks>
        /// <para>Permanently deletes an App UI instance and schedules cleanup of associated S3 assets.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:EXTEND:APPUI [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>appUiName: Name of the App UI instance to delete.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes an App UI instance
        // DELETE /csm/v1/admin/namespaces/{namespace}/app-ui/{appUiName}
        public async Task DeleteAsync(
            AdminAppUiDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/csm/v1/admin/namespaces/{namespace}/app-ui/{appUiName}")
                .WithPathParam("appUiName", req.AppUiName)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Uploads App UI assets as a ZIP archive</summary>
        /// <remarks>
        /// <para>Uploads a ZIP archive of App UI static assets (HTML, CSS, JS, and similar). Files are stored in S3 and served with immutable caching.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:EXTEND:APPUI [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>appUiName: Name of the App UI instance the assets belong to.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>version: Version label for the uploaded assets. Defaults to `default` when omitted.</description></item>
        /// <item><description>file: Zip file containing App UI assets</description></item>
        /// </list>
        /// </remarks>
        // UploadAssets — Uploads App UI assets as a ZIP archive
        // POST /csm/v1/admin/namespaces/{namespace}/app-ui/{appUiName}/files/upload
        public async Task<CsmModels.ApimodelUploadFileResponse> UploadAssetsAsync(
            AdminAppUiUploadAssetsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/csm/v1/admin/namespaces/{namespace}/app-ui/{appUiName}/files/upload")
                .WithPathParam("appUiName", req.AppUiName)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("version", req.Version)
                .WithMultipartFile("file", req.File, "file")
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelUploadFileResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}