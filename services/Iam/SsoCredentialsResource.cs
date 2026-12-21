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
using IamModels = AccelByte.SDK.Services.Iam.Models;

namespace AccelByte.SDK.Services.Iam
{





    // AdminSsoCredentialsListRequest — Lists all SSO platform credentials
    // GET /iam/v3/admin/namespaces/{namespace}/platforms/sso
    public class AdminSsoCredentialsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminSsoCredentialsListRequest()
        {
        }
    }

    // AdminSsoCredentialsGetRequest — Retrieves SSO platform credentials
    // GET /iam/v3/admin/namespaces/{namespace}/platforms/{platformId}/sso
    public class AdminSsoCredentialsGetRequest
    {
        // Required
        public string PlatformId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminSsoCredentialsGetRequest(string platformId)
        {
            PlatformId = platformId;
        }
    }

    // AdminSsoCredentialsCreateRequest — Adds SSO platform credentials
    // POST /iam/v3/admin/namespaces/{namespace}/platforms/{platformId}/sso
    public class AdminSsoCredentialsCreateRequest
    {
        // Required
        public string PlatformId { get; }
        public IamModels.ModelSSOPlatformCredentialRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminSsoCredentialsCreateRequest(string platformId, IamModels.ModelSSOPlatformCredentialRequest body)
        {
            PlatformId = platformId;
            Body = body;
        }
    }

    // AdminSsoCredentialsDeleteRequest — Deletes SSO platform credentials
    // DELETE /iam/v3/admin/namespaces/{namespace}/platforms/{platformId}/sso
    public class AdminSsoCredentialsDeleteRequest
    {
        // Required
        public string PlatformId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminSsoCredentialsDeleteRequest(string platformId)
        {
            PlatformId = platformId;
        }
    }

    // AdminSsoCredentialsUpdateRequest — Updates SSO platform credentials
    // PATCH /iam/v3/admin/namespaces/{namespace}/platforms/{platformId}/sso
    public class AdminSsoCredentialsUpdateRequest
    {
        // Required
        public string PlatformId { get; }
        public IamModels.ModelSSOPlatformCredentialRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminSsoCredentialsUpdateRequest(string platformId, IamModels.ModelSSOPlatformCredentialRequest body)
        {
            PlatformId = platformId;
            Body = body;
        }
    }


    // AdminSsoCredentialsResource — admin-scoped sso-credentials operations.
    public class AdminSsoCredentialsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminSsoCredentialsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists all SSO platform credentials</summary>
        /// <remarks>
        /// <para>Returns all active SSO platform credentials. Supports offset-based pagination using the limit and offset parameters.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:PLATFORM:*:SSO [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // List — Lists all SSO platform credentials
        // GET /iam/v3/admin/namespaces/{namespace}/platforms/sso
        public async Task<List<IamModels.ModelSSOPlatformCredentialResponse>> ListAsync(
            AdminSsoCredentialsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/platforms/sso")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<IamModels.ModelSSOPlatformCredentialResponse>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves SSO platform credentials</summary>
        /// <remarks>
        /// <para>This is the API to Get SSO Platform Credential.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:PLATFORM:{platformId}:SSO [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves SSO platform credentials
        // GET /iam/v3/admin/namespaces/{namespace}/platforms/{platformId}/sso
        public async Task<IamModels.ModelSSOPlatformCredentialResponse> GetAsync(
            AdminSsoCredentialsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/platforms/{platformId}/sso")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("platformId", req.PlatformId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelSSOPlatformCredentialResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Adds SSO platform credentials</summary>
        /// <remarks>
        /// <para>Adds SSO platform credentials for the specified namespace and platform.</para>
        /// <para>## Supported platforms:</para>
        /// <para>- **discourse**: The ssoUrl is the discourse forum URL. Example: https://forum.example.com</para>
        /// <para>- **azure with SAML**: **appId** is the application identifier in the IdP (EntityID in Azure). **acsUrl** is the service provider URL where the identity provider redirects with its authentication response. **federationMetadataUrl** is the IdP metadata URL used to establish a trust relationship.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:PLATFORM:{platformId}:SSO [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// </list>
        /// </remarks>
        // Create — Adds SSO platform credentials
        // POST /iam/v3/admin/namespaces/{namespace}/platforms/{platformId}/sso
        public async Task<IamModels.ModelSSOPlatformCredentialResponse> CreateAsync(
            AdminSsoCredentialsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/platforms/{platformId}/sso")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("platformId", req.PlatformId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelSSOPlatformCredentialResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes SSO platform credentials</summary>
        /// <remarks>
        /// <para>This is the API to Delete SSO Platform Credential.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:PLATFORM:{platformId}:SSO [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes SSO platform credentials
        // DELETE /iam/v3/admin/namespaces/{namespace}/platforms/{platformId}/sso
        public async Task DeleteAsync(
            AdminSsoCredentialsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/platforms/{platformId}/sso")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("platformId", req.PlatformId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Updates SSO platform credentials</summary>
        /// <remarks>
        /// <para>This is the API to Delete SSO Platform Credential.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:PLATFORM:{platformId}:SSO [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates SSO platform credentials
        // PATCH /iam/v3/admin/namespaces/{namespace}/platforms/{platformId}/sso
        public async Task<IamModels.ModelSSOPlatformCredentialResponse> UpdateAsync(
            AdminSsoCredentialsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/platforms/{platformId}/sso")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("platformId", req.PlatformId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelSSOPlatformCredentialResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}