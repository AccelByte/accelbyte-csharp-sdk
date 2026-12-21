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




    // PoliciesListCountriesRequest — Retrieves countries that have active legal policies
    // GET /agreement/public/policies/countries/list
    public class PoliciesListCountriesRequest
    {
        // Optional
        public string Namespace { get; set; }

        public PoliciesListCountriesRequest()
        {
        }
    }

    // PoliciesListAllRequest — Retrieves the latest active policies for a country
    // GET /agreement/public/policies/countries/{countryCode}
    public class PoliciesListAllRequest
    {
        // Required
        public string CountryCode { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? DefaultOnEmpty { get; set; }
        public string PolicyType { get; set; }
        public string Tags { get; set; }
        public bool? VisibleOnly { get; set; }

        public PoliciesListAllRequest(string countryCode)
        {
            CountryCode = countryCode;
        }
    }

    // PoliciesListMyCountryRequest — Retrieves the latest active policies for a namespace and country
    // GET /agreement/public/policies/namespaces/{namespace}
    public class PoliciesListMyCountryRequest
    {
        // Optional
        public string Namespace { get; set; }
        public bool? AlwaysIncludeDefault { get; set; }
        public bool? DefaultOnEmpty { get; set; }
        public string PolicyType { get; set; }
        public string Tags { get; set; }
        public bool? VisibleOnly { get; set; }

        public PoliciesListMyCountryRequest()
        {
        }
    }

    // PoliciesListV1Request — Retrieves the latest active policies for a namespace and country
    // GET /agreement/public/policies/namespaces/{namespace}/countries/{countryCode}
    public class PoliciesListV1Request
    {
        // Required
        public string CountryCode { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? AlwaysIncludeDefault { get; set; }
        public bool? DefaultOnEmpty { get; set; }
        public string PolicyType { get; set; }
        public string Tags { get; set; }
        public bool? VisibleOnly { get; set; }

        public PoliciesListV1Request(string countryCode)
        {
            CountryCode = countryCode;
        }
    }

    // PoliciesListRequest — Retrieves the latest active policies for a namespace and country (v2)
    // GET /agreement/v2/public/policies/namespaces/{namespace}/countries/{countryCode}
    public class PoliciesListRequest
    {
        // Required
        public string CountryCode { get; }
        public string ClientId { get; }

        // Optional
        public string Namespace { get; set; }

        public PoliciesListRequest(string countryCode, string clientId)
        {
            CountryCode = countryCode;
            ClientId = clientId;
        }
    }


    // PoliciesResource — public-scoped policies operations.
    public class PoliciesResource
    {
        private readonly IAccelByteInstance _sdk;

        public PoliciesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves countries that have active legal policies</summary>
        /// <remarks>
        /// <para>Retrieve List of Countries that have Active and Visible Legal Policies.</para>
        /// </remarks>
        // ListCountries — Retrieves countries that have active legal policies
        // GET /agreement/public/policies/countries/list
        public async Task<List<string>> ListCountriesAsync(
            PoliciesListCountriesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/agreement/public/policies/countries/list")
                
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<string>>(Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves the latest active policies for a country</summary>
        /// <remarks>
        /// <para>Retrieves the active latest policies for a country. Filter results by policy type or tags; set defaultOnEmpty to true to fall back to the default country-specific policy when the requested country has no active policies.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>countryCode: ISO 3166-1 alpha-2 country code.</description></item>
        /// <item><description>defaultOnEmpty: If true, returns the default country-specific policy when no active policies exist for the requested country.</description></item>
        /// <item><description>policyType: Filters results by policy type. Omit to return all policy types.</description></item>
        /// <item><description>tags: Comma-separated list of tags to filter policies by.</description></item>
        /// <item><description>visibleOnly: If true, returns only policies visible to end users.</description></item>
        /// </list>
        /// </remarks>
        // ListAll — Retrieves the latest active policies for a country
        // GET /agreement/public/policies/countries/{countryCode}
        public async Task<List<LegalModels.RetrievePolicyPublicResponse>> ListAllAsync(
            PoliciesListAllRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/agreement/public/policies/countries/{countryCode}")
                .WithPathParam("countryCode", req.CountryCode)
                
                .WithQueryParamOptional("defaultOnEmpty", req.DefaultOnEmpty?.ToString().ToLower())
                .WithQueryParamOptional("policyType", req.PolicyType)
                .WithQueryParamOptional("tags", req.Tags)
                .WithQueryParamOptional("visibleOnly", req.VisibleOnly?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<LegalModels.RetrievePolicyPublicResponse>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves the latest active policies for a namespace and country</summary>
        /// <remarks>
        /// <para>Retrieves active latest policies for the namespace, using the country from the user token. Filter by policy type or tags; set defaultOnEmpty to true to fall back to the default country-specific policy. Set alwaysIncludeDefault to true to always include default policies alongside country-specific ones.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>alwaysIncludeDefault: If true, always includes default policies alongside country-specific ones in the response.</description></item>
        /// <item><description>defaultOnEmpty: If true, returns the default country-specific policy when no active policies exist for the user's country.</description></item>
        /// <item><description>policyType: Filters results by policy type. Omit to return all policy types.</description></item>
        /// <item><description>tags: Comma-separated list of tags to filter policies by.</description></item>
        /// <item><description>visibleOnly: If true, returns only policies visible to end users.</description></item>
        /// </list>
        /// </remarks>
        // ListMyCountry — Retrieves the latest active policies for a namespace and country
        // GET /agreement/public/policies/namespaces/{namespace}
        public async Task<List<LegalModels.RetrievePolicyPublicResponse>> ListMyCountryAsync(
            PoliciesListMyCountryRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/agreement/public/policies/namespaces/{namespace}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("alwaysIncludeDefault", req.AlwaysIncludeDefault?.ToString().ToLower())
                .WithQueryParamOptional("defaultOnEmpty", req.DefaultOnEmpty?.ToString().ToLower())
                .WithQueryParamOptional("policyType", req.PolicyType)
                .WithQueryParamOptional("tags", req.Tags)
                .WithQueryParamOptional("visibleOnly", req.VisibleOnly?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<LegalModels.RetrievePolicyPublicResponse>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves the latest active policies for a namespace and country</summary>
        /// <remarks>
        /// <para>Retrieves active latest policies for the specified namespace and country. Filter by policy type or tags; set defaultOnEmpty to true to fall back to the default country-specific policy. Set alwaysIncludeDefault to true to always include default policies alongside country-specific ones.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>countryCode: ISO 3166-1 alpha-2 country code.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>alwaysIncludeDefault: If true, always includes default policies alongside country-specific ones in the response.</description></item>
        /// <item><description>defaultOnEmpty: If true, returns the default country-specific policy when no active policies exist for the requested country.</description></item>
        /// <item><description>policyType: Filters results by policy type. Omit to return all policy types.</description></item>
        /// <item><description>tags: Comma-separated list of tags to filter policies by.</description></item>
        /// <item><description>visibleOnly: If true, returns only policies visible to end users.</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use ListAsync() instead. This is API v1, an older version kept for compatibility.")]
        // ListV1 — Retrieves the latest active policies for a namespace and country
        // GET /agreement/public/policies/namespaces/{namespace}/countries/{countryCode}
        public async Task<List<LegalModels.RetrievePolicyPublicResponse>> ListV1Async(
            PoliciesListV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/agreement/public/policies/namespaces/{namespace}/countries/{countryCode}")
                .WithPathParam("countryCode", req.CountryCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                
                .WithQueryParamOptional("alwaysIncludeDefault", req.AlwaysIncludeDefault?.ToString().ToLower())
                .WithQueryParamOptional("defaultOnEmpty", req.DefaultOnEmpty?.ToString().ToLower())
                .WithQueryParamOptional("policyType", req.PolicyType)
                .WithQueryParamOptional("tags", req.Tags)
                .WithQueryParamOptional("visibleOnly", req.VisibleOnly?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<LegalModels.RetrievePolicyPublicResponse>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves the latest active policies for a namespace and country (v2)</summary>
        /// <remarks>
        /// <para>Lists all active policies for the registration page, including both optional and mandatory documents, filtered by namespace, country, and client. The service resolves results per-client and includes country-specific and default policies based on the configuration.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>countryCode: ISO 3166-1 alpha-2 country code.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>clientId: OAuth client ID</description></item>
        /// </list>
        /// </remarks>
        // List — Retrieves the latest active policies for a namespace and country (v2)
        // GET /agreement/v2/public/policies/namespaces/{namespace}/countries/{countryCode}
        public async Task<List<LegalModels.RetrieveSimplePolicyPublicResponse>> ListAsync(
            PoliciesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/agreement/v2/public/policies/namespaces/{namespace}/countries/{countryCode}")
                .WithPathParam("countryCode", req.CountryCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                
                .WithQueryParam("clientId", req.ClientId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<LegalModels.RetrieveSimplePolicyPublicResponse>>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminPoliciesDeleteRequest — Deletes a country-specific policy
    // DELETE /agreement/admin/namespaces/{namespace}/policies/{policyId}
    public class AdminPoliciesDeleteRequest
    {
        // Required
        public string PolicyId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPoliciesDeleteRequest(string policyId)
        {
            PolicyId = policyId;
        }
    }

    // AdminPoliciesUpdateRequest — Updates a country-specific policy
    // PATCH /agreement/admin/namespaces/{namespace}/policies/{policyId}
    public class AdminPoliciesUpdateRequest
    {
        // Required
        public string PolicyId { get; }
        public LegalModels.UpdatePolicyRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPoliciesUpdateRequest(string policyId, LegalModels.UpdatePolicyRequest body)
        {
            PolicyId = policyId;
            Body = body;
        }
    }

    // AdminPoliciesSetDefaultRequest — Sets a policy as the default
    // PATCH /agreement/admin/namespaces/{namespace}/policies/{policyId}/default
    public class AdminPoliciesSetDefaultRequest
    {
        // Required
        public string PolicyId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPoliciesSetDefaultRequest(string policyId)
        {
            PolicyId = policyId;
        }
    }


    // AdminPoliciesResource — admin-scoped policies operations.
    public class AdminPoliciesResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminPoliciesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Deletes a country-specific policy</summary>
        /// <remarks>
        /// <para>Deletes a policy. Deletion succeeds only if the policy is not the default and no user has accepted any version under it.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEGAL [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>policyId: ID of the policy to delete.</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a country-specific policy
        // DELETE /agreement/admin/namespaces/{namespace}/policies/{policyId}
        public async Task DeleteAsync(
            AdminPoliciesDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/agreement/admin/namespaces/{namespace}/policies/{policyId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("policyId", req.PolicyId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Updates a country-specific policy</summary>
        /// <remarks>
        /// <para>Update country-specific and country-group policy.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEGAL [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>policyId: ID of the policy to update.</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a country-specific policy
        // PATCH /agreement/admin/namespaces/{namespace}/policies/{policyId}
        public async Task UpdateAsync(
            AdminPoliciesUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/agreement/admin/namespaces/{namespace}/policies/{policyId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("policyId", req.PolicyId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Sets a policy as the default</summary>
        /// <remarks>
        /// <para>Update a policy to be the default.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEGAL [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>policyId: ID of the policy to set as default.</description></item>
        /// </list>
        /// </remarks>
        // SetDefault — Sets a policy as the default
        // PATCH /agreement/admin/namespaces/{namespace}/policies/{policyId}/default
        public async Task SetDefaultAsync(
            AdminPoliciesSetDefaultRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/agreement/admin/namespaces/{namespace}/policies/{policyId}/default")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("policyId", req.PolicyId)
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

    }
}