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




    // AgeRestrictionsGetRequest — Retrieves age restriction settings for a country
    // GET /iam/v3/public/namespaces/{namespace}/agerestrictions/countries/{countryCode}
    public class AgeRestrictionsGetRequest
    {
        // Required
        public string CountryCode { get; }

        // Optional
        public string Namespace { get; set; }

        public AgeRestrictionsGetRequest(string countryCode)
        {
            CountryCode = countryCode;
        }
    }


    // AgeRestrictionsResource — public-scoped age-restrictions operations.
    public class AgeRestrictionsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AgeRestrictionsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves age restriction settings for a country</summary>
        /// <remarks>
        /// <para>Get age restriction by country code. It will always get by publisher namespace</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>countryCode: ISO 3166-1 alpha-2 country code to look up age restrictions for.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves age restriction settings for a country
        // GET /iam/v3/public/namespaces/{namespace}/agerestrictions/countries/{countryCode}
        public async Task<IamModels.ModelCountryV3Response> GetAsync(
            AgeRestrictionsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/agerestrictions/countries/{countryCode}")
                .WithPathParam("countryCode", req.CountryCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelCountryV3Response>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminAgeRestrictionsListRequest — Retrieves age restriction status for a namespace
    // GET /iam/v3/admin/namespaces/{namespace}/agerestrictions
    public class AdminAgeRestrictionsListRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminAgeRestrictionsListRequest()
        {
        }
    }

    // AdminAgeRestrictionsUpdateRequest — Updates age restriction configuration for a namespace
    // PATCH /iam/v3/admin/namespaces/{namespace}/agerestrictions
    public class AdminAgeRestrictionsUpdateRequest
    {
        // Required
        public IamModels.ModelAgeRestrictionRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminAgeRestrictionsUpdateRequest(IamModels.ModelAgeRestrictionRequest body)
        {
            Body = body;
        }
    }

    // AdminAgeRestrictionsListCountriesRequest — Lists country age restrictions for a namespace
    // GET /iam/v3/admin/namespaces/{namespace}/agerestrictions/countries
    public class AdminAgeRestrictionsListCountriesRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminAgeRestrictionsListCountriesRequest()
        {
        }
    }

    // AdminAgeRestrictionsUpdateCountryRequest — Updates age restriction for a specific country
    // PATCH /iam/v3/admin/namespaces/{namespace}/agerestrictions/countries/{countryCode}
    public class AdminAgeRestrictionsUpdateCountryRequest
    {
        // Required
        public string CountryCode { get; }
        public IamModels.ModelCountryAgeRestrictionV3Request Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminAgeRestrictionsUpdateCountryRequest(string countryCode, IamModels.ModelCountryAgeRestrictionV3Request body)
        {
            CountryCode = countryCode;
            Body = body;
        }
    }


    // AdminAgeRestrictionsResource — admin-scoped age-restrictions operations.
    public class AdminAgeRestrictionsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminAgeRestrictionsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves age restriction status for a namespace</summary>
        /// <remarks>
        /// <para>Returns the age restriction configuration for the specified namespace, including whether age restriction is active and the minimum age threshold.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:AGERESTRICTION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // List — Retrieves age restriction status for a namespace
        // GET /iam/v3/admin/namespaces/{namespace}/agerestrictions
        public async Task<IamModels.ModelAgeRestrictionResponse> ListAsync(
            AdminAgeRestrictionsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/agerestrictions")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelAgeRestrictionResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates age restriction configuration for a namespace</summary>
        /// <remarks>
        /// <para>Updates the age restriction configuration for the specified namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:AGERESTRICTION [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates age restriction configuration for a namespace
        // PATCH /iam/v3/admin/namespaces/{namespace}/agerestrictions
        public async Task<IamModels.ModelAgeRestrictionResponse> UpdateAsync(
            AdminAgeRestrictionsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/agerestrictions")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelAgeRestrictionResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists country age restrictions for a namespace</summary>
        /// <remarks>
        /// <para>Returns the age restriction settings for each country in the specified namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:AGERESTRICTION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ListCountries — Lists country age restrictions for a namespace
        // GET /iam/v3/admin/namespaces/{namespace}/agerestrictions/countries
        public async Task<List<IamModels.ModelCountryV3Response>> ListCountriesAsync(
            AdminAgeRestrictionsListCountriesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/agerestrictions/countries")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<IamModels.ModelCountryV3Response>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates age restriction for a specific country</summary>
        /// <remarks>
        /// <para>Updates the age restriction setting for a specific country in the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:AGERESTRICTION [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>countryCode: ISO 3166-1 alpha-2 country code.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateCountry — Updates age restriction for a specific country
        // PATCH /iam/v3/admin/namespaces/{namespace}/agerestrictions/countries/{countryCode}
        public async Task<IamModels.ModelCountryV3Response> UpdateCountryAsync(
            AdminAgeRestrictionsUpdateCountryRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/agerestrictions/countries/{countryCode}")
                .WithPathParam("countryCode", req.CountryCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelCountryV3Response>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}