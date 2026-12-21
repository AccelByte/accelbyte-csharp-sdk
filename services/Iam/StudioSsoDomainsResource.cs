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





    // AdminStudioSsoDomainsListRequest — Lists studio SSO settings
    // GET /iam/v3/admin/namespaces/{namespace}/sso/domains
    public class AdminStudioSsoDomainsListRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminStudioSsoDomainsListRequest()
        {
        }
    }

    // AdminStudioSsoDomainsCreateRequest — Creates a studio SSO setting
    // POST /iam/v3/admin/namespaces/{namespace}/sso/domains
    public class AdminStudioSsoDomainsCreateRequest
    {
        // Required
        public IamModels.ModelStudioSSODomainCreateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminStudioSsoDomainsCreateRequest(IamModels.ModelStudioSSODomainCreateRequest body)
        {
            Body = body;
        }
    }

    // AdminStudioSsoDomainsDeleteRequest — Deletes a studio SSO setting
    // DELETE /iam/v3/admin/namespaces/{namespace}/sso/domains/{domain}/platforms/{platformId}
    public class AdminStudioSsoDomainsDeleteRequest
    {
        // Required
        public string Domain { get; }
        public string PlatformId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminStudioSsoDomainsDeleteRequest(string domain, string platformId)
        {
            Domain = domain;
            PlatformId = platformId;
        }
    }

    // AdminStudioSsoDomainsUpdateRequest — Updates a studio SSO setting
    // PATCH /iam/v3/admin/namespaces/{namespace}/sso/domains/{domain}/platforms/{platformId}
    public class AdminStudioSsoDomainsUpdateRequest
    {
        // Required
        public string Domain { get; }
        public string PlatformId { get; }
        public IamModels.ModelStudioSSODomainUpdateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminStudioSsoDomainsUpdateRequest(string domain, string platformId, IamModels.ModelStudioSSODomainUpdateRequest body)
        {
            Domain = domain;
            PlatformId = platformId;
            Body = body;
        }
    }


    // AdminStudioSsoDomainsResource — admin-scoped studio-sso-domains operations.
    public class AdminStudioSsoDomainsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminStudioSsoDomainsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists studio SSO settings</summary>
        /// <remarks>
        /// <para>Lists the SSO settings of the studio&amp;#39;s verified domains. Only available in multi-tenant mode, for a Studio Admin of the studio, a Super Admin or an AccelByte View Only admin.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:DOMAIN [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Accepts alphanumeric, with hyphens allowed between segments</description></item>
        /// </list>
        /// </remarks>
        // List — Lists studio SSO settings
        // GET /iam/v3/admin/namespaces/{namespace}/sso/domains
        public async Task<IamModels.AccountcommonStudioSSODomainsResponse> ListAsync(
            AdminStudioSsoDomainsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/sso/domains")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.AccountcommonStudioSSODomainsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a studio SSO setting</summary>
        /// <remarks>
        /// <para>Sets up Admin Portal SSO for a verified domain of the studio and a platform. A person who signs in with that platform and an account on the domain joins the studio with the default role. Only available in multi-tenant mode, for a Studio Admin of the studio or a Super Admin.</para>
        /// <para>The default role is Studio Admin, Game Admin, View Only or none. Its namespaces are the studio namespace, {studio}- or game namespaces of the studio, and the caller must be allowed to assign the role in each of them.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:DOMAIN [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Accepts alphanumeric, with hyphens allowed between segments</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a studio SSO setting
        // POST /iam/v3/admin/namespaces/{namespace}/sso/domains
        public async Task<IamModels.AccountcommonStudioSSODomainResponse> CreateAsync(
            AdminStudioSsoDomainsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/sso/domains")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.AccountcommonStudioSSODomainResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a studio SSO setting</summary>
        /// <remarks>
        /// <para>Turns off SSO for the domain and platform. People who already joined the studio keep their accounts and roles.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:DOMAIN [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>domain: Domain, e.g. example.com. An internationalized domain is in punycode form.</description></item>
        /// <item><description>namespace: Accepts alphanumeric, with hyphens allowed between segments</description></item>
        /// <item><description>platformId: Platform ID of the SSO setting.</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a studio SSO setting
        // DELETE /iam/v3/admin/namespaces/{namespace}/sso/domains/{domain}/platforms/{platformId}
        public async Task DeleteAsync(
            AdminStudioSsoDomainsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/sso/domains/{domain}/platforms/{platformId}")
                .WithPathParam("domain", req.Domain)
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

        /// <summary>Updates a studio SSO setting</summary>
        /// <remarks>
        /// <para>Changes the default role of an SSO setting. The role rules are the same as when creating the setting. People who already joined the studio keep their roles.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:DOMAIN [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>domain: Domain, e.g. example.com. An internationalized domain is in punycode form.</description></item>
        /// <item><description>namespace: Accepts alphanumeric, with hyphens allowed between segments</description></item>
        /// <item><description>platformId: Platform ID of the SSO setting.</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a studio SSO setting
        // PATCH /iam/v3/admin/namespaces/{namespace}/sso/domains/{domain}/platforms/{platformId}
        public async Task<IamModels.AccountcommonStudioSSODomainResponse> UpdateAsync(
            AdminStudioSsoDomainsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/sso/domains/{domain}/platforms/{platformId}")
                .WithPathParam("domain", req.Domain)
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

            return JsonConvert.DeserializeObject<IamModels.AccountcommonStudioSSODomainResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}