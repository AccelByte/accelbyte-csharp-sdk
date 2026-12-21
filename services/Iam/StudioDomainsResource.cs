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





    // AdminStudioDomainsListRequest — Lists studio domains
    // GET /iam/v3/admin/namespaces/{namespace}/domains
    public class AdminStudioDomainsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string Domain { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string Status { get; set; }
        public string StudioNamespace { get; set; }

        public AdminStudioDomainsListRequest()
        {
        }
    }

    // AdminStudioDomainsCreateRequest — Adds a studio domain
    // POST /iam/v3/admin/namespaces/{namespace}/domains
    public class AdminStudioDomainsCreateRequest
    {
        // Required
        public IamModels.ModelStudioDomainCreateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminStudioDomainsCreateRequest(IamModels.ModelStudioDomainCreateRequest body)
        {
            Body = body;
        }
    }

    // AdminStudioDomainsDeleteRequest — Deletes a studio domain
    // DELETE /iam/v3/admin/namespaces/{namespace}/domains/{domain}
    public class AdminStudioDomainsDeleteRequest
    {
        // Required
        public string Domain { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminStudioDomainsDeleteRequest(string domain)
        {
            Domain = domain;
        }
    }

    // AdminStudioDomainsVerifyRequest — Verifies a studio domain
    // POST /iam/v3/admin/namespaces/{namespace}/domains/{domain}/verify
    public class AdminStudioDomainsVerifyRequest
    {
        // Required
        public string Domain { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminStudioDomainsVerifyRequest(string domain)
        {
            Domain = domain;
        }
    }


    // AdminStudioDomainsResource — admin-scoped studio-domains operations.
    public class AdminStudioDomainsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminStudioDomainsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists studio domains</summary>
        /// <remarks>
        /// <para>Lists the domains of the studio with their SSO settings. The code and TXT record are only returned while a domain is pending and its code has not expired.</para>
        /// <para>On the publisher namespace, the domains of all studios are returned, never with the codes.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:DOMAIN [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Accepts alphanumeric, with hyphens allowed between segments</description></item>
        /// <item><description>domain: Part of the domain to filter by.</description></item>
        /// <item><description>limit: Number of results to return.</description></item>
        /// <item><description>offset: Number of results to skip.</description></item>
        /// <item><description>status: Status to filter by.</description></item>
        /// <item><description>studioNamespace: Studio namespace to filter by. Publisher namespace only.</description></item>
        /// </list>
        /// </remarks>
        // List — Lists studio domains
        // GET /iam/v3/admin/namespaces/{namespace}/domains
        public async Task<IamModels.AccountcommonStudioDomainsResponse> ListAsync(
            AdminStudioDomainsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/domains")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("domain", req.Domain)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("status", req.Status)
                .WithQueryParamOptional("studioNamespace", req.StudioNamespace)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.AccountcommonStudioDomainsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Adds a studio domain</summary>
        /// <remarks>
        /// <para>Claims a domain for the studio and returns the DNS TXT record that proves the studio owns it. Only available in multi-tenant mode.</para>
        /// <para>Adding a domain the studio already claims returns the pending claim, or a new code when the old one expired. A domain verified by any studio cannot be added.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:DOMAIN [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Accepts alphanumeric, with hyphens allowed between segments</description></item>
        /// </list>
        /// </remarks>
        // Create — Adds a studio domain
        // POST /iam/v3/admin/namespaces/{namespace}/domains
        public async Task<IamModels.AccountcommonStudioDomainResponse> CreateAsync(
            AdminStudioDomainsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/domains")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.AccountcommonStudioDomainResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a studio domain</summary>
        /// <remarks>
        /// <para>Cancels a pending domain or releases a verified one. The SSO settings of the domain are deleted with it.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:DOMAIN [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>domain: Domain, e.g. example.com. An internationalized domain is in punycode form.</description></item>
        /// <item><description>namespace: Accepts alphanumeric, with hyphens allowed between segments</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a studio domain
        // DELETE /iam/v3/admin/namespaces/{namespace}/domains/{domain}
        public async Task DeleteAsync(
            AdminStudioDomainsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/domains/{domain}")
                .WithPathParam("domain", req.Domain)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Verifies a studio domain</summary>
        /// <remarks>
        /// <para>Looks up the DNS TXT record of a pending domain now, instead of waiting for the periodic check. A studio can verify a domain once every 30 seconds.</para>
        /// <para>When the record is not found yet, the domain stays pending and the response says so; DNS propagation can take up to 72 hours. An expired domain must be added again.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:DOMAIN [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>domain: Domain, e.g. example.com. An internationalized domain is in punycode form.</description></item>
        /// <item><description>namespace: Accepts alphanumeric, with hyphens allowed between segments</description></item>
        /// </list>
        /// </remarks>
        // Verify — Verifies a studio domain
        // POST /iam/v3/admin/namespaces/{namespace}/domains/{domain}/verify
        public async Task<IamModels.AccountcommonStudioDomainResponse> VerifyAsync(
            AdminStudioDomainsVerifyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/domains/{domain}/verify")
                .WithPathParam("domain", req.Domain)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.AccountcommonStudioDomainResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}