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




    // CountriesListRequest — Retrieves the list of countries
    // GET /iam/v3/public/namespaces/{namespace}/countries
    public class CountriesListRequest
    {
        // Optional
        public string Namespace { get; set; }

        public CountriesListRequest()
        {
        }
    }


    // CountriesResource — public-scoped countries operations.
    public class CountriesResource
    {
        private readonly IAccelByteInstance _sdk;

        public CountriesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves the list of countries</summary>
        /// <remarks>
        /// <para>Public get country list, will filter out countries in black list</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // List — Retrieves the list of countries
        // GET /iam/v3/public/namespaces/{namespace}/countries
        public async Task<List<IamModels.ModelCountryResponse>> ListAsync(
            CountriesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/countries")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<IamModels.ModelCountryResponse>>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminCountriesListRequest — Lists available countries
    // GET /iam/v3/admin/namespaces/{namespace}/countries
    public class AdminCountriesListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public bool? FilterBlacklist { get; set; }

        public AdminCountriesListRequest()
        {
        }
    }

    // AdminCountriesGetDenyListRequest — Retrieves the country blacklist
    // GET /iam/v3/admin/namespaces/{namespace}/countries/blacklist
    public class AdminCountriesGetDenyListRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminCountriesGetDenyListRequest()
        {
        }
    }

    // AdminCountriesUpdateDenyListRequest — Updates the country blacklist
    // POST /iam/v3/admin/namespaces/{namespace}/countries/blacklist
    public class AdminCountriesUpdateDenyListRequest
    {
        // Required
        public IamModels.ModelCountryBlacklistRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminCountriesUpdateDenyListRequest(IamModels.ModelCountryBlacklistRequest body)
        {
            Body = body;
        }
    }


    // AdminCountriesResource — admin-scoped countries operations.
    public class AdminCountriesResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminCountriesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists available countries</summary>
        /// <remarks>
        /// <para>Admin get country list</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>filterBlacklist: Filter black list</description></item>
        /// </list>
        /// </remarks>
        // List — Lists available countries
        // GET /iam/v3/admin/namespaces/{namespace}/countries
        public async Task<List<IamModels.ModelCountryResponse>> ListAsync(
            AdminCountriesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/countries")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("filterBlacklist", req.FilterBlacklist?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<IamModels.ModelCountryResponse>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves the country blacklist</summary>
        /// <remarks>
        /// <para>Admin get country blacklist</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:MISC [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetDenyList — Retrieves the country blacklist
        // GET /iam/v3/admin/namespaces/{namespace}/countries/blacklist
        public async Task<IamModels.ModelCountryBlacklistResponse> GetDenyListAsync(
            AdminCountriesGetDenyListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/countries/blacklist")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelCountryBlacklistResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the country blacklist</summary>
        /// <remarks>
        /// <para>Admin update country blacklist</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:MISC [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateDenyList — Updates the country blacklist
        // POST /iam/v3/admin/namespaces/{namespace}/countries/blacklist
        public async Task UpdateDenyListAsync(
            AdminCountriesUpdateDenyListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/countries/blacklist")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

    }
}