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
using ReportingModels = AccelByte.SDK.Services.Reporting.Models;

namespace AccelByte.SDK.Services.Reporting
{





    // AdminExtensionsListActionsRequest — Retrieves all auto moderation actions
    // GET /reporting/v1/admin/extensionActions
    public class AdminExtensionsListActionsRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminExtensionsListActionsRequest()
        {
        }
    }

    // AdminExtensionsCreateActionRequest — Creates an auto moderation action
    // POST /reporting/v1/admin/extensionActions
    public class AdminExtensionsCreateActionRequest
    {
        // Required
        public ReportingModels.RestapiActionApiRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminExtensionsCreateActionRequest(ReportingModels.RestapiActionApiRequest body)
        {
            Body = body;
        }
    }

    // AdminExtensionsListCategoriesRequest — Retrieves all extension categories
    // GET /reporting/v1/admin/extensionCategories
    public class AdminExtensionsListCategoriesRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string Order { get; set; }
        public string SortBy { get; set; }

        public AdminExtensionsListCategoriesRequest()
        {
        }
    }

    // AdminExtensionsCreateCategoryRequest — Creates an extension category
    // POST /reporting/v1/admin/extensionCategories
    public class AdminExtensionsCreateCategoryRequest
    {
        // Required
        public ReportingModels.RestapiExtensionCategoryApiRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminExtensionsCreateCategoryRequest(ReportingModels.RestapiExtensionCategoryApiRequest body)
        {
            Body = body;
        }
    }


    // AdminExtensionsResource — admin-scoped extensions operations.
    public class AdminExtensionsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminExtensionsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves all auto moderation actions</summary>
        /// <remarks>
        /// <para>Returns all auto moderation actions available in the system.</para>
        /// <para>Required permission: ADMIN:REPORTINGCONFIG [READ]</para>
        /// </remarks>
        // ListActions — Retrieves all auto moderation actions
        // GET /reporting/v1/admin/extensionActions
        public async Task<ReportingModels.RestapiActionListApiResponse> ListActionsAsync(
            AdminExtensionsListActionsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/reporting/v1/admin/extensionActions")
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ReportingModels.RestapiActionListApiResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates an auto moderation action</summary>
        /// <remarks>
        /// <para>Creates a new auto moderation action in the system.</para>
        /// <para>Required permission: ADMIN:REPORTINGCONFIG [CREATE]</para>
        /// </remarks>
        // CreateAction — Creates an auto moderation action
        // POST /reporting/v1/admin/extensionActions
        public async Task<ReportingModels.RestapiActionApiResponse> CreateActionAsync(
            AdminExtensionsCreateActionRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/reporting/v1/admin/extensionActions")
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ReportingModels.RestapiActionApiResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves all extension categories</summary>
        /// <remarks>
        /// <para>Returns all extension categories, optionally filtered by name.</para>
        /// <para>Required permission: ADMIN:REPORTINGCONFIG [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>order: Sort order for results. Valid values: asc or desc. Defaults to asc.</description></item>
        /// <item><description>sortBy: Sort field for results. Valid values: extensionCategory or extensionCategoryName. Defaults to extensionCategory.</description></item>
        /// </list>
        /// </remarks>
        // ListCategories — Retrieves all extension categories
        // GET /reporting/v1/admin/extensionCategories
        public async Task<ReportingModels.RestapiExtensionCategoryListApiResponse> ListCategoriesAsync(
            AdminExtensionsListCategoriesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/reporting/v1/admin/extensionCategories")
                .WithBearerToken(ct)
                .WithQueryParamOptional("order", req.Order)
                .WithQueryParamOptional("sortBy", req.SortBy)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ReportingModels.RestapiExtensionCategoryListApiResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates an extension category</summary>
        /// <remarks>
        /// <para>Creates a new extension category in the system.</para>
        /// <para>Required permission: ADMIN:REPORTINGCONFIG [CREATE]</para>
        /// </remarks>
        // CreateCategory — Creates an extension category
        // POST /reporting/v1/admin/extensionCategories
        public async Task<ReportingModels.RestapiExtensionCategoryApiResponse> CreateCategoryAsync(
            AdminExtensionsCreateCategoryRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/reporting/v1/admin/extensionCategories")
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ReportingModels.RestapiExtensionCategoryApiResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}