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
using LegalModels = AccelByte.SDK.Services.Legal.Models;

namespace AccelByte.SDK.Services.Legal
{





    // AdminBasePoliciesListRequest — Retrieves base legal policies in a namespace
    // GET /agreement/admin/namespaces/{namespace}/base-policies
    public class AdminBasePoliciesListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public bool? VisibleOnly { get; set; }

        public AdminBasePoliciesListRequest()
        {
        }
    }

    // AdminBasePoliciesCreateRequest — Creates a base legal policy
    // POST /agreement/admin/namespaces/{namespace}/base-policies
    public class AdminBasePoliciesCreateRequest
    {
        // Required
        public LegalModels.CreateBasePolicyRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminBasePoliciesCreateRequest(LegalModels.CreateBasePolicyRequest body)
        {
            Body = body;
        }
    }

    // AdminBasePoliciesGetRequest — Retrieves a base legal policy
    // GET /agreement/admin/namespaces/{namespace}/base-policies/{basePolicyId}
    public class AdminBasePoliciesGetRequest
    {
        // Required
        public string BasePolicyId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminBasePoliciesGetRequest(string basePolicyId)
        {
            BasePolicyId = basePolicyId;
        }
    }

    // AdminBasePoliciesDeleteRequest — Deletes a base legal policy
    // DELETE /agreement/admin/namespaces/{namespace}/base-policies/{basePolicyId}
    public class AdminBasePoliciesDeleteRequest
    {
        // Required
        public string BasePolicyId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminBasePoliciesDeleteRequest(string basePolicyId)
        {
            BasePolicyId = basePolicyId;
        }
    }

    // AdminBasePoliciesUpdateRequest — Updates a base legal policy
    // PATCH /agreement/admin/namespaces/{namespace}/base-policies/{basePolicyId}
    public class AdminBasePoliciesUpdateRequest
    {
        // Required
        public string BasePolicyId { get; }
        public LegalModels.UpdateBasePolicyRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminBasePoliciesUpdateRequest(string basePolicyId, LegalModels.UpdateBasePolicyRequest body)
        {
            BasePolicyId = basePolicyId;
            Body = body;
        }
    }

    // AdminBasePoliciesGetChildRequest — Retrieves a base legal policy for a specific country
    // GET /agreement/admin/namespaces/{namespace}/base-policies/{basePolicyId}/countries/{countryCode}
    public class AdminBasePoliciesGetChildRequest
    {
        // Required
        public string BasePolicyId { get; }
        public string CountryCode { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminBasePoliciesGetChildRequest(string basePolicyId, string countryCode)
        {
            BasePolicyId = basePolicyId;
            CountryCode = countryCode;
        }
    }

    // AdminBasePoliciesListChildrenRequest — Retrieves all policies under a base legal policy
    // GET /agreement/admin/namespaces/{namespace}/base-policies/{basePolicyId}/policies
    public class AdminBasePoliciesListChildrenRequest
    {
        // Required
        public string BasePolicyId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminBasePoliciesListChildrenRequest(string basePolicyId)
        {
            BasePolicyId = basePolicyId;
        }
    }

    // AdminBasePoliciesCreateChildRequest — Creates a policy under a base legal policy
    // POST /agreement/admin/namespaces/{namespace}/base-policies/{basePolicyId}/policies
    public class AdminBasePoliciesCreateChildRequest
    {
        // Required
        public string BasePolicyId { get; }
        public LegalModels.CreatePolicyRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminBasePoliciesCreateChildRequest(string basePolicyId, LegalModels.CreatePolicyRequest body)
        {
            BasePolicyId = basePolicyId;
            Body = body;
        }
    }

    // AdminBasePoliciesListTypesRequest — Retrieves all supported policy types
    // GET /agreement/admin/namespaces/{namespace}/policy-types
    public class AdminBasePoliciesListTypesRequest
    {
        // Required
        public int Limit { get; }

        // Optional
        public string Namespace { get; set; }
        public int? Offset { get; set; }

        public AdminBasePoliciesListTypesRequest(int limit)
        {
            Limit = limit;
        }
    }


    // AdminBasePoliciesResource — admin-scoped base-policies operations.
    public class AdminBasePoliciesResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminBasePoliciesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves base legal policies in a namespace</summary>
        /// <remarks>
        /// <para>Retrieve base policies in the namespace. Set `limit = -1` to retrieve all records</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEGAL [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>visibleOnly: Whether to return only visible policies. Defaults to false.</description></item>
        /// </list>
        /// </remarks>
        // List — Retrieves base legal policies in a namespace
        // GET /agreement/admin/namespaces/{namespace}/base-policies
        public async Task<List<LegalModels.RetrieveBasePolicyResponse>> ListAsync(
            AdminBasePoliciesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/agreement/admin/namespaces/{namespace}/base-policies")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("visibleOnly", req.VisibleOnly?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<LegalModels.RetrieveBasePolicyResponse>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a base legal policy</summary>
        /// <remarks>
        /// <para>Creates a legal policy. Note: the `countryType` field only accepts COUNTRY or COUNTRY_GROUP. COUNTRY_GROUP `countryType` requires the caller to supply `countryGroupName` and `affectedCountries` fields. Policies with COUNTRY_GROUP type cover many countries and apply the same policy to each.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEGAL [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a base legal policy
        // POST /agreement/admin/namespaces/{namespace}/base-policies
        public async Task<LegalModels.CreateBasePolicyResponse> CreateAsync(
            AdminBasePoliciesCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/agreement/admin/namespaces/{namespace}/base-policies")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LegalModels.CreateBasePolicyResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a base legal policy</summary>
        /// <remarks>
        /// <para>Retrieve a base policy.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEGAL [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>basePolicyId: BasePolicy Id</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a base legal policy
        // GET /agreement/admin/namespaces/{namespace}/base-policies/{basePolicyId}
        public async Task<LegalModels.RetrieveBasePolicyResponse> GetAsync(
            AdminBasePoliciesGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/agreement/admin/namespaces/{namespace}/base-policies/{basePolicyId}")
                .WithPathParam("basePolicyId", req.BasePolicyId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LegalModels.RetrieveBasePolicyResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a base legal policy</summary>
        /// <remarks>
        /// <para>Deletes a base legal policy. Deletion succeeds only if the policy has no published versions and no user has accepted any version.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEGAL [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>basePolicyId: BasePolicy Id</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a base legal policy
        // DELETE /agreement/admin/namespaces/{namespace}/base-policies/{basePolicyId}
        public async Task DeleteAsync(
            AdminBasePoliciesDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/agreement/admin/namespaces/{namespace}/base-policies/{basePolicyId}")
                .WithPathParam("basePolicyId", req.BasePolicyId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Updates a base legal policy</summary>
        /// <remarks>
        /// <para>Updates an existing base policy. Note: the `countryType` field only accepts COUNTRY or COUNTRY_GROUP. COUNTRY_GROUP `countryType` requires the caller to supply `countryGroupName` and `affectedCountries` fields. Policies with COUNTRY_GROUP type cover many countries and apply the same policy to each.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEGAL [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>basePolicyId: BasePolicy Id</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a base legal policy
        // PATCH /agreement/admin/namespaces/{namespace}/base-policies/{basePolicyId}
        public async Task<LegalModels.UpdateBasePolicyResponse> UpdateAsync(
            AdminBasePoliciesUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/agreement/admin/namespaces/{namespace}/base-policies/{basePolicyId}")
                .WithPathParam("basePolicyId", req.BasePolicyId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LegalModels.UpdateBasePolicyResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a base legal policy for a specific country</summary>
        /// <remarks>
        /// <para>Retrieve a Base Legal Policy based on a Particular Country.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEGAL [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>basePolicyId: BasePolicy Id</description></item>
        /// <item><description>countryCode: ISO 3166-1 alpha-2 country code.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetChild — Retrieves a base legal policy for a specific country
        // GET /agreement/admin/namespaces/{namespace}/base-policies/{basePolicyId}/countries/{countryCode}
        public async Task<LegalModels.RetrievePolicyResponse> GetChildAsync(
            AdminBasePoliciesGetChildRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/agreement/admin/namespaces/{namespace}/base-policies/{basePolicyId}/countries/{countryCode}")
                .WithPathParam("basePolicyId", req.BasePolicyId)
                .WithPathParam("countryCode", req.CountryCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LegalModels.RetrievePolicyResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves all policies under a base legal policy</summary>
        /// <remarks>
        /// <para>Retrieve all policies from Base Legal Policy.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEGAL [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>basePolicyId: BasePolicy Id</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ListChildren — Retrieves all policies under a base legal policy
        // GET /agreement/admin/namespaces/{namespace}/base-policies/{basePolicyId}/policies
        public async Task<List<LegalModels.RetrievePoliciesFromBasePolicyResponse>> ListChildrenAsync(
            AdminBasePoliciesListChildrenRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/agreement/admin/namespaces/{namespace}/base-policies/{basePolicyId}/policies")
                .WithPathParam("basePolicyId", req.BasePolicyId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<LegalModels.RetrievePoliciesFromBasePolicyResponse>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a policy under a base legal policy</summary>
        /// <remarks>
        /// <para>Creates a policy under a base legal policy. Note: the `countryType` field only accepts COUNTRY or COUNTRY_GROUP. COUNTRY_GROUP policy requires the caller to supply `countryGroupName` and `countries` fields. Policies with COUNTRY_GROUP type cover many countries and apply the same policy to each.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEGAL [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>basePolicyId: BasePolicy Id</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // CreateChild — Creates a policy under a base legal policy
        // POST /agreement/admin/namespaces/{namespace}/base-policies/{basePolicyId}/policies
        public async Task<LegalModels.CreatePolicyResponse> CreateChildAsync(
            AdminBasePoliciesCreateChildRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/agreement/admin/namespaces/{namespace}/base-policies/{basePolicyId}/policies")
                .WithPathParam("basePolicyId", req.BasePolicyId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LegalModels.CreatePolicyResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves all supported policy types</summary>
        /// <remarks>
        /// <para>Retrieves all supported policy types. Supports offset/limit pagination.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEGAL [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// </list>
        /// </remarks>
        // ListTypes — Retrieves all supported policy types
        // GET /agreement/admin/namespaces/{namespace}/policy-types
        public async Task<List<LegalModels.RetrievePolicyTypeResponse>> ListTypesAsync(
            AdminBasePoliciesListTypesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/agreement/admin/namespaces/{namespace}/policy-types")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("limit", req.Limit.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<LegalModels.RetrievePolicyTypeResponse>>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}