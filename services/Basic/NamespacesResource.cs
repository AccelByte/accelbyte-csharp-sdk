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
using BasicModels = AccelByte.SDK.Services.Basic.Models;

namespace AccelByte.SDK.Services.Basic
{




    // NamespacesListRequest — Retrieves all namespaces
    // GET /basic/v1/public/namespaces
    public class NamespacesListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public bool? ActiveOnly { get; set; }

        public NamespacesListRequest()
        {
        }
    }

    // NamespacesGetRequest — Retrieves namespace info
    // GET /basic/v1/public/namespaces/{namespace}
    public class NamespacesGetRequest
    {
        // Optional
        public string Namespace { get; set; }

        public NamespacesGetRequest()
        {
        }
    }

    // NamespacesListPublisherRequest — Retrieves publisher namespace info for a namespace
    // GET /basic/v1/public/namespaces/{namespace}/publisher
    public class NamespacesListPublisherRequest
    {
        // Optional
        public string Namespace { get; set; }

        public NamespacesListPublisherRequest()
        {
        }
    }


    // NamespacesResource — public-scoped namespaces operations.
    public class NamespacesResource
    {
        private readonly IAccelByteInstance _sdk;

        public NamespacesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves all namespaces</summary>
        /// <remarks>
        /// <para>Retrieves all game namespaces. Use the `activeOnly` query parameter to filter results to active namespaces only.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>activeOnly: Only retrieves active namespaces</description></item>
        /// </list>
        /// </remarks>
        // List — Retrieves all namespaces
        // GET /basic/v1/public/namespaces
        public async Task<List<BasicModels.NamespaceInfo>> ListAsync(
            NamespacesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/basic/v1/public/namespaces")
                .WithBearerToken(ct)
                .WithQueryParamOptional("activeOnly", req.ActiveOnly?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<BasicModels.NamespaceInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves namespace info</summary>
        /// <remarks>
        /// <para>Retrieves information about the specified namespace.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves namespace info
        // GET /basic/v1/public/namespaces/{namespace}
        public async Task<BasicModels.NamespaceSimpleInfo> GetAsync(
            NamespacesGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/basic/v1/public/namespaces/{namespace}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<BasicModels.NamespaceSimpleInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves publisher namespace info for a namespace</summary>
        /// <remarks>
        /// <para>Retrieves information about the publisher namespace associated with the specified namespace.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:NAMESPACE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ListPublisher — Retrieves publisher namespace info for a namespace
        // GET /basic/v1/public/namespaces/{namespace}/publisher
        public async Task<BasicModels.NamespacePublisherInfo> ListPublisherAsync(
            NamespacesListPublisherRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/basic/v1/public/namespaces/{namespace}/publisher")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<BasicModels.NamespacePublisherInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminNamespacesListRequest — Retrieves all namespaces
    // GET /basic/v1/admin/namespaces
    public class AdminNamespacesListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public bool? ActiveOnly { get; set; }
        public bool? IsTesting { get; set; }

        public AdminNamespacesListRequest()
        {
        }
    }

    // AdminNamespacesCreateRequest — Creates a namespace
    // POST /basic/v1/admin/namespaces
    public class AdminNamespacesCreateRequest
    {
        // Required
        public BasicModels.NamespaceCreate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminNamespacesCreateRequest(BasicModels.NamespaceCreate body)
        {
            Body = body;
        }
    }

    // AdminNamespacesGetRequest — Retrieves a namespace
    // GET /basic/v1/admin/namespaces/{namespace}
    public class AdminNamespacesGetRequest
    {
        // Optional
        public string Namespace { get; set; }
        public bool? ActiveOnly { get; set; }

        public AdminNamespacesGetRequest()
        {
        }
    }

    // AdminNamespacesDeleteRequest — Deletes a namespace
    // DELETE /basic/v1/admin/namespaces/{namespace}
    public class AdminNamespacesDeleteRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminNamespacesDeleteRequest()
        {
        }
    }

    // AdminNamespacesUpdateRequest — Updates namespace basic info
    // PATCH /basic/v1/admin/namespaces/{namespace}/basic
    public class AdminNamespacesUpdateRequest
    {
        // Required
        public BasicModels.NamespaceUpdate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminNamespacesUpdateRequest(BasicModels.NamespaceUpdate body)
        {
            Body = body;
        }
    }

    // AdminNamespacesListChildrenRequest — Retrieves child namespaces
    // GET /basic/v1/admin/namespaces/{namespace}/child
    public class AdminNamespacesListChildrenRequest
    {
        // Optional
        public string Namespace { get; set; }
        public bool? ActiveOnly { get; set; }

        public AdminNamespacesListChildrenRequest()
        {
        }
    }

    // AdminNamespacesGetContextRequest — Retrieves context of namespace
    // GET /basic/v1/admin/namespaces/{namespace}/context
    public class AdminNamespacesGetContextRequest
    {
        // Optional
        public string Namespace { get; set; }
        public bool? RefreshOnCacheMiss { get; set; }

        public AdminNamespacesGetContextRequest()
        {
        }
    }

    // AdminNamespacesListGamesRequest — Retrieves game namespaces
    // GET /basic/v1/admin/namespaces/{namespace}/game
    public class AdminNamespacesListGamesRequest
    {
        // Optional
        public string Namespace { get; set; }
        public bool? ActiveOnly { get; set; }

        public AdminNamespacesListGamesRequest()
        {
        }
    }

    // AdminNamespacesListPublisherRequest — Retrieves publisher namespace info for a namespace
    // GET /basic/v1/admin/namespaces/{namespace}/publisher
    public class AdminNamespacesListPublisherRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminNamespacesListPublisherRequest()
        {
        }
    }

    // AdminNamespacesUpdateStatusRequest — Updates the active status of a namespace
    // PATCH /basic/v1/admin/namespaces/{namespace}/status
    public class AdminNamespacesUpdateStatusRequest
    {
        // Required
        public BasicModels.NamespaceStatusUpdate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminNamespacesUpdateStatusRequest(BasicModels.NamespaceStatusUpdate body)
        {
            Body = body;
        }
    }

    // AdminNamespacesUpdateTestingFlagRequest — Update namespace testing flag
    // PATCH /basic/v1/admin/namespaces/{namespace}/testingFlag
    public class AdminNamespacesUpdateTestingFlagRequest
    {
        // Required
        public BasicModels.NamespaceTestingFlagUpdate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminNamespacesUpdateTestingFlagRequest(BasicModels.NamespaceTestingFlagUpdate body)
        {
            Body = body;
        }
    }


    // AdminNamespacesResource — admin-scoped namespaces operations.
    public class AdminNamespacesResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminNamespacesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves all namespaces</summary>
        /// <remarks>
        /// <para>Retrieves all game namespaces. Use the `activeOnly` query parameter to filter results to active namespaces only.</para>
        /// <para>Required permission: ADMIN:NAMESPACE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>activeOnly: Only retrieves active namespaces</description></item>
        /// <item><description>isTesting: filter namespaces by testing flag (true, false, or empty for all)</description></item>
        /// </list>
        /// </remarks>
        // List — Retrieves all namespaces
        // GET /basic/v1/admin/namespaces
        public async Task<List<BasicModels.NamespaceInfo>> ListAsync(
            AdminNamespacesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/basic/v1/admin/namespaces")
                .WithBearerToken(ct)
                .WithQueryParamOptional("activeOnly", req.ActiveOnly?.ToString().ToLower())
                .WithQueryParamOptional("isTesting", req.IsTesting?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<BasicModels.NamespaceInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a namespace</summary>
        /// <remarks>
        /// <para>Creates a new namespace, enabled by default. In multi-tenant mode, AccelByte fills `parentNamespace` automatically: studio or publisher tokens use the requester's namespace, game tokens use the studio namespace. The operation also creates an OAuth client and returns its ID. `displayName` rules: alphanumeric characters (upper and lowercase) and the special characters `'`, `,`, `.`, `-`. Must start and end with an alphanumeric character. Spaces and special characters cannot appear consecutively.</para>
        /// <para>Required permission: ADMIN:NAMESPACE [CREATE]</para>
        /// </remarks>
        // Create — Creates a namespace
        // POST /basic/v1/admin/namespaces
        public async Task<BasicModels.NamespaceInfo> CreateAsync(
            AdminNamespacesCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/basic/v1/admin/namespaces")
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<BasicModels.NamespaceInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a namespace</summary>
        /// <remarks>
        /// <para>Retrieves the specified namespace. In multi-tenant mode, the response includes the `parentNamespace` field.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:NAMESPACE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>activeOnly: Only retrieves active namespaces</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a namespace
        // GET /basic/v1/admin/namespaces/{namespace}
        public async Task<BasicModels.NamespaceInfo> GetAsync(
            AdminNamespacesGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/basic/v1/admin/namespaces/{namespace}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("activeOnly", req.ActiveOnly?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<BasicModels.NamespaceInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a namespace</summary>
        /// <remarks>
        /// <para>Deletes the specified namespace and returns its details.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:NAMESPACE [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a namespace
        // DELETE /basic/v1/admin/namespaces/{namespace}
        public async Task<BasicModels.NamespaceInfo> DeleteAsync(
            AdminNamespacesDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/basic/v1/admin/namespaces/{namespace}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<BasicModels.NamespaceInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates namespace basic info</summary>
        /// <remarks>
        /// <para>Updates the display name of the specified namespace. `displayName` rules: alphanumeric characters (upper and lowercase) and the special characters `'`, `,`, `.`, `-`. Must start and end with an alphanumeric character. Spaces and special characters cannot appear consecutively.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:NAMESPACE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates namespace basic info
        // PATCH /basic/v1/admin/namespaces/{namespace}/basic
        public async Task<BasicModels.NamespaceInfo> UpdateAsync(
            AdminNamespacesUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/basic/v1/admin/namespaces/{namespace}/basic")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<BasicModels.NamespaceInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves child namespaces</summary>
        /// <remarks>
        /// <para>Retrieves the child namespaces of the specified namespace. Publisher namespaces return their studio namespaces; studio namespaces return their game namespaces. Use the `activeOnly` parameter to filter results to active namespaces only.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:NAMESPACE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>activeOnly: Only retrieves active namespaces</description></item>
        /// </list>
        /// </remarks>
        // ListChildren — Retrieves child namespaces
        // GET /basic/v1/admin/namespaces/{namespace}/child
        public async Task<List<BasicModels.NamespaceInfo>> ListChildrenAsync(
            AdminNamespacesListChildrenRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/basic/v1/admin/namespaces/{namespace}/child")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("activeOnly", req.ActiveOnly?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<BasicModels.NamespaceInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves context of namespace</summary>
        /// <remarks>
        /// <para>Retrieves contextual metadata for the specified namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:NAMESPACE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>refreshOnCacheMiss: Whether to refresh the context when absent from the cache.</description></item>
        /// </list>
        /// </remarks>
        // GetContext — Retrieves context of namespace
        // GET /basic/v1/admin/namespaces/{namespace}/context
        public async Task<BasicModels.NamespaceContext> GetContextAsync(
            AdminNamespacesGetContextRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/basic/v1/admin/namespaces/{namespace}/context")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("refreshOnCacheMiss", req.RefreshOnCacheMiss?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<BasicModels.NamespaceContext>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves game namespaces</summary>
        /// <remarks>
        /// <para>Retrieves game namespaces. In multi-tenant mode, a super admin namespace returns all game namespaces across its studio namespaces. Use `activeOnly` to filter results to active namespaces.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:NAMESPACE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>activeOnly: Only retrieves active namespaces</description></item>
        /// </list>
        /// </remarks>
        // ListGames — Retrieves game namespaces
        // GET /basic/v1/admin/namespaces/{namespace}/game
        public async Task<List<BasicModels.NamespaceInfo>> ListGamesAsync(
            AdminNamespacesListGamesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/basic/v1/admin/namespaces/{namespace}/game")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("activeOnly", req.ActiveOnly?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<BasicModels.NamespaceInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves publisher namespace info for a namespace</summary>
        /// <remarks>
        /// <para>Retrieves information about the publisher namespace associated with the specified namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:NAMESPACE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ListPublisher — Retrieves publisher namespace info for a namespace
        // GET /basic/v1/admin/namespaces/{namespace}/publisher
        public async Task<BasicModels.NamespacePublisherInfo> ListPublisherAsync(
            AdminNamespacesListPublisherRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/basic/v1/admin/namespaces/{namespace}/publisher")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<BasicModels.NamespacePublisherInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the active status of a namespace</summary>
        /// <remarks>
        /// <para>Changes the status of the specified namespace to `ACTIVE` or `INACTIVE`.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:NAMESPACE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateStatus — Updates the active status of a namespace
        // PATCH /basic/v1/admin/namespaces/{namespace}/status
        public async Task<BasicModels.NamespaceInfo> UpdateStatusAsync(
            AdminNamespacesUpdateStatusRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/basic/v1/admin/namespaces/{namespace}/status")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<BasicModels.NamespaceInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Update namespace testing flag</summary>
        /// <remarks>
        /// <para>Update namespace testing flag.&amp;lt;br&amp;gt;In multi-tenant mode, this is only applicable for studio namespaces, not game namespaces.&amp;lt;br&amp;gt;Other detail info: &amp;lt;ul&amp;gt;&amp;lt;li&amp;gt;&amp;lt;i&amp;gt;Returns&amp;lt;/i&amp;gt;: updated namespace&amp;lt;/li&amp;gt;&amp;lt;/ul&amp;gt;</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:NAMESPACE:TESTINGFLAG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: namespace, only accept alphabet and numeric</description></item>
        /// </list>
        /// </remarks>
        // UpdateTestingFlag — Update namespace testing flag
        // PATCH /basic/v1/admin/namespaces/{namespace}/testingFlag
        public async Task<BasicModels.NamespaceInfo> UpdateTestingFlagAsync(
            AdminNamespacesUpdateTestingFlagRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/basic/v1/admin/namespaces/{namespace}/testingFlag")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<BasicModels.NamespaceInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}