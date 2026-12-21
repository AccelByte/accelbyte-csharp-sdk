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




    // SectionsListActiveRequest — Lists active section contents
    // GET /platform/public/namespaces/{namespace}/users/{userId}/sections
    public class SectionsListActiveRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? AutoCalcEstimatedPrice { get; set; }
        public string Language { get; set; }
        public string Region { get; set; }
        public string StoreId { get; set; }
        public string ViewId { get; set; }

        public SectionsListActiveRequest(string userId)
        {
            UserId = userId;
        }
    }


    // SectionsResource — public-scoped sections operations.
    public class SectionsResource
    {
        private readonly IAccelByteInstance _sdk;

        public SectionsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists active section contents</summary>
        /// <remarks>
        /// <para>Lists active section contents for a user. Users with PREVIEW permission can view draft sections.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:STORE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>autoCalcEstimatedPrice: Whether to include estimated prices for items in the sections.</description></item>
        /// <item><description>language: Language code for localized content.</description></item>
        /// <item><description>region: Region code for regional pricing.</description></item>
        /// <item><description>storeId: Store to retrieve sections from; defaults to the published store.</description></item>
        /// <item><description>viewId: View ID to filter sections by.</description></item>
        /// </list>
        /// </remarks>
        // ListActive — Lists active section contents
        // GET /platform/public/namespaces/{namespace}/users/{userId}/sections
        public async Task<List<PlatformModels.SectionInfo>> ListActiveAsync(
            SectionsListActiveRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/sections")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("autoCalcEstimatedPrice", req.AutoCalcEstimatedPrice?.ToString().ToLower())
                .WithQueryParamOptional("language", req.Language)
                .WithQueryParamOptional("region", req.Region)
                .WithQueryParamOptional("storeId", req.StoreId)
                .WithQueryParamOptional("viewId", req.ViewId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.SectionInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminSectionsListRequest — Lists sections in a namespace
    // GET /platform/admin/namespaces/{namespace}/sections
    public class AdminSectionsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string End { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public string Start { get; set; }
        public string StoreId { get; set; }
        public string ViewId { get; set; }

        public AdminSectionsListRequest()
        {
        }
    }

    // AdminSectionsCreateRequest — Creates a section
    // POST /platform/admin/namespaces/{namespace}/sections
    public class AdminSectionsCreateRequest
    {
        // Required
        public string StoreId { get; }
        public PlatformModels.SectionCreate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminSectionsCreateRequest(string storeId, PlatformModels.SectionCreate body)
        {
            StoreId = storeId;
            Body = body;
        }
    }

    // AdminSectionsDeleteExpiredRequest — Purges expired sections from a store
    // DELETE /platform/admin/namespaces/{namespace}/sections/purge/expired
    public class AdminSectionsDeleteExpiredRequest
    {
        // Required
        public string StoreId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminSectionsDeleteExpiredRequest(string storeId)
        {
            StoreId = storeId;
        }
    }

    // AdminSectionsGetRequest — Retrieves a section by identifier
    // GET /platform/admin/namespaces/{namespace}/sections/{sectionId}
    public class AdminSectionsGetRequest
    {
        // Required
        public string SectionId { get; }

        // Optional
        public string Namespace { get; set; }
        public string StoreId { get; set; }

        public AdminSectionsGetRequest(string sectionId)
        {
            SectionId = sectionId;
        }
    }

    // AdminSectionsUpdateRequest — Updates a section
    // PUT /platform/admin/namespaces/{namespace}/sections/{sectionId}
    public class AdminSectionsUpdateRequest
    {
        // Required
        public string SectionId { get; }
        public string StoreId { get; }
        public PlatformModels.SectionUpdate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminSectionsUpdateRequest(string sectionId, string storeId, PlatformModels.SectionUpdate body)
        {
            SectionId = sectionId;
            StoreId = storeId;
            Body = body;
        }
    }

    // AdminSectionsDeleteRequest — Deletes a section permanently
    // DELETE /platform/admin/namespaces/{namespace}/sections/{sectionId}
    public class AdminSectionsDeleteRequest
    {
        // Required
        public string SectionId { get; }
        public string StoreId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminSectionsDeleteRequest(string sectionId, string storeId)
        {
            SectionId = sectionId;
            StoreId = storeId;
        }
    }


    // AdminSectionsResource — admin-scoped sections operations.
    public class AdminSectionsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminSectionsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists sections in a namespace</summary>
        /// <remarks>
        /// <para>Lists sections in the namespace. Returns paginated results using offset and limit.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STORE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>end: Section active range time end, using ISO 8601 format e.g. yyyy-MM-dd'T'HH:mm:ssZZ</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>start: Section active range time start , using ISO 8601 format e.g. yyyy-MM-dd'T'HH:mm:ssZZ</description></item>
        /// <item><description>storeId: Store identifier to query. Defaults to the published store.</description></item>
        /// <item><description>viewId: View identifier to filter sections by.</description></item>
        /// </list>
        /// </remarks>
        // List — Lists sections in a namespace
        // GET /platform/admin/namespaces/{namespace}/sections
        public async Task<PlatformModels.SectionPagingSlicedResult> ListAsync(
            AdminSectionsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/sections")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("end", req.End)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("start", req.Start)
                .WithQueryParamOptional("storeId", req.StoreId)
                .WithQueryParamOptional("viewId", req.ViewId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.SectionPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a section</summary>
        /// <remarks>
        /// <para>Creates a section in the specified store.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STORE [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>storeId: Store to create the section in. Defaults to the published store.</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a section
        // POST /platform/admin/namespaces/{namespace}/sections
        public async Task<PlatformModels.FullSectionInfo> CreateAsync(
            AdminSectionsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/sections")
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

            return JsonConvert.DeserializeObject<PlatformModels.FullSectionInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Purges expired sections from a store</summary>
        /// <remarks>
        /// <para>Purges all expired sections from the specified store.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STORE [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>storeId: Store identifier to purge expired sections from.</description></item>
        /// </list>
        /// </remarks>
        // DeleteExpired — Purges expired sections from a store
        // DELETE /platform/admin/namespaces/{namespace}/sections/purge/expired
        public async Task DeleteExpiredAsync(
            AdminSectionsDeleteExpiredRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/sections/purge/expired")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("storeId", req.StoreId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves a section by identifier</summary>
        /// <remarks>
        /// <para>Retrieves a section from the specified store.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STORE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>sectionId: Section identifier to retrieve.</description></item>
        /// <item><description>storeId: Store identifier to query. Defaults to the published store.</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a section by identifier
        // GET /platform/admin/namespaces/{namespace}/sections/{sectionId}
        public async Task<PlatformModels.FullSectionInfo> GetAsync(
            AdminSectionsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/sections/{sectionId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("sectionId", req.SectionId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("storeId", req.StoreId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.FullSectionInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a section</summary>
        /// <remarks>
        /// <para>Updates a section in the specified store. Extension and localization keys cannot use '.' in their name or '$' as a prefix.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STORE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>sectionId: Section identifier to update.</description></item>
        /// <item><description>storeId: Store identifier where the section resides.</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a section
        // PUT /platform/admin/namespaces/{namespace}/sections/{sectionId}
        public async Task<PlatformModels.FullSectionInfo> UpdateAsync(
            AdminSectionsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/sections/{sectionId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("sectionId", req.SectionId)
                .WithBearerToken(ct)
                .WithQueryParam("storeId", req.StoreId)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.FullSectionInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a section permanently</summary>
        /// <remarks>
        /// <para>Deletes the specified section permanently.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STORE [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>sectionId: Section identifier to delete.</description></item>
        /// <item><description>storeId: Store identifier where the section resides.</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a section permanently
        // DELETE /platform/admin/namespaces/{namespace}/sections/{sectionId}
        public async Task DeleteAsync(
            AdminSectionsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/sections/{sectionId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("sectionId", req.SectionId)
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