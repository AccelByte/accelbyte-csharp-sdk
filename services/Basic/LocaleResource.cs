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




    // LocaleGetTimeRequest — Retrieves server time
    // GET /basic/v1/public/misc/time
    public class LocaleGetTimeRequest
    {
        // Optional
        public string Namespace { get; set; }

        public LocaleGetTimeRequest()
        {
        }
    }

    // LocaleListLanguagesRequest — Lists languages
    // GET /basic/v1/public/namespaces/{namespace}/misc/languages
    public class LocaleListLanguagesRequest
    {
        // Optional
        public string Namespace { get; set; }

        public LocaleListLanguagesRequest()
        {
        }
    }

    // LocaleListTimeZonesRequest — Lists time zones
    // GET /basic/v1/public/namespaces/{namespace}/misc/timezones
    public class LocaleListTimeZonesRequest
    {
        // Optional
        public string Namespace { get; set; }

        public LocaleListTimeZonesRequest()
        {
        }
    }


    // LocaleResource — public-scoped locale operations.
    public class LocaleResource
    {
        private readonly IAccelByteInstance _sdk;

        public LocaleResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves server time</summary>
        /// <remarks>
        /// <para>Returns the current server time as an ISO 8601 timestamp. Useful for clock synchronisation and validating time-sensitive operations.</para>
        /// </remarks>
        // GetTime — Retrieves server time
        // GET /basic/v1/public/misc/time
        public async Task<BasicModels.RetrieveTimeResponse> GetTimeAsync(
            LocaleGetTimeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/basic/v1/public/misc/time")
                
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<BasicModels.RetrieveTimeResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists languages</summary>
        /// <remarks>
        /// <para>Lists all supported languages available in the namespace.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ListLanguages — Lists languages
        // GET /basic/v1/public/namespaces/{namespace}/misc/languages
        public async Task<Dictionary<string, object>> ListLanguagesAsync(
            LocaleListLanguagesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/basic/v1/public/namespaces/{namespace}/misc/languages")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<Dictionary<string, object>>(Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists time zones</summary>
        /// <remarks>
        /// <para>Lists all supported time zones available in the namespace.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ListTimeZones — Lists time zones
        // GET /basic/v1/public/namespaces/{namespace}/misc/timezones
        public async Task<List<string>> ListTimeZonesAsync(
            LocaleListTimeZonesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/basic/v1/public/namespaces/{namespace}/misc/timezones")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<string>>(Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminLocaleListCountryGroupsRequest — Lists country groups
    // GET /basic/v1/admin/namespaces/{namespace}/misc/countrygroups
    public class AdminLocaleListCountryGroupsRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string GroupCode { get; set; }

        public AdminLocaleListCountryGroupsRequest()
        {
        }
    }

    // AdminLocaleAddCountryGroupRequest — Adds a country group
    // POST /basic/v1/admin/namespaces/{namespace}/misc/countrygroups
    public class AdminLocaleAddCountryGroupRequest
    {
        // Required
        public BasicModels.AddCountryGroupRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminLocaleAddCountryGroupRequest(BasicModels.AddCountryGroupRequest body)
        {
            Body = body;
        }
    }

    // AdminLocaleUpdateCountryGroupRequest — Updates a country group
    // PUT /basic/v1/admin/namespaces/{namespace}/misc/countrygroups/{countryGroupCode}
    public class AdminLocaleUpdateCountryGroupRequest
    {
        // Required
        public string CountryGroupCode { get; }
        public BasicModels.UpdateCountryGroupRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminLocaleUpdateCountryGroupRequest(string countryGroupCode, BasicModels.UpdateCountryGroupRequest body)
        {
            CountryGroupCode = countryGroupCode;
            Body = body;
        }
    }

    // AdminLocaleDeleteCountryGroupRequest — Deletes a country group
    // DELETE /basic/v1/admin/namespaces/{namespace}/misc/countrygroups/{countryGroupCode}
    public class AdminLocaleDeleteCountryGroupRequest
    {
        // Required
        public string CountryGroupCode { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminLocaleDeleteCountryGroupRequest(string countryGroupCode)
        {
            CountryGroupCode = countryGroupCode;
        }
    }

    // AdminLocaleListLanguagesRequest — Lists languages
    // GET /basic/v1/admin/namespaces/{namespace}/misc/languages
    public class AdminLocaleListLanguagesRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminLocaleListLanguagesRequest()
        {
        }
    }

    // AdminLocaleListTimeZonesRequest — Lists time zones
    // GET /basic/v1/admin/namespaces/{namespace}/misc/timezones
    public class AdminLocaleListTimeZonesRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminLocaleListTimeZonesRequest()
        {
        }
    }


    // AdminLocaleResource — admin-scoped locale operations.
    public class AdminLocaleResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminLocaleResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists country groups</summary>
        /// <remarks>
        /// <para>Lists country groups in the namespace. Returns all country groups if `groupCode` is not specified.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:MISC [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>groupCode: GroupCode, only accept alphabet and whitespace</description></item>
        /// </list>
        /// </remarks>
        // ListCountryGroups — Lists country groups
        // GET /basic/v1/admin/namespaces/{namespace}/misc/countrygroups
        public async Task<List<BasicModels.RetrieveCountryGroupResponse>> ListCountryGroupsAsync(
            AdminLocaleListCountryGroupsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/basic/v1/admin/namespaces/{namespace}/misc/countrygroups")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("groupCode", req.GroupCode)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<BasicModels.RetrieveCountryGroupResponse>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Adds a country group</summary>
        /// <remarks>
        /// <para>Adds a new country group to the namespace. Country codes must follow ISO 3166-1 alpha-2.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:MISC [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // AddCountryGroup — Adds a country group
        // POST /basic/v1/admin/namespaces/{namespace}/misc/countrygroups
        public async Task<BasicModels.AddCountryGroupResponse> AddCountryGroupAsync(
            AdminLocaleAddCountryGroupRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/basic/v1/admin/namespaces/{namespace}/misc/countrygroups")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<BasicModels.AddCountryGroupResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a country group</summary>
        /// <remarks>
        /// <para>Updates a country group. The group identified by `countryGroupCode` must already exist. To update only `countryGroupName`, omit `countries` or pass an empty array. To update only `countries`, omit `countryGroupName` or pass a blank value.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:MISC [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>countryGroupCode: GroupCode, only accept alphabet and whitespace</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateCountryGroup — Updates a country group
        // PUT /basic/v1/admin/namespaces/{namespace}/misc/countrygroups/{countryGroupCode}
        public async Task<BasicModels.CountryGroupObject> UpdateCountryGroupAsync(
            AdminLocaleUpdateCountryGroupRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/basic/v1/admin/namespaces/{namespace}/misc/countrygroups/{countryGroupCode}")
                .WithPathParam("countryGroupCode", req.CountryGroupCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<BasicModels.CountryGroupObject>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a country group</summary>
        /// <remarks>
        /// <para>Deletes a country group by its country group code. Typically used to remove test data.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:MISC [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>countryGroupCode: GroupCode, only accept alphabet and whitespace</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // DeleteCountryGroup — Deletes a country group
        // DELETE /basic/v1/admin/namespaces/{namespace}/misc/countrygroups/{countryGroupCode}
        public async Task DeleteCountryGroupAsync(
            AdminLocaleDeleteCountryGroupRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/basic/v1/admin/namespaces/{namespace}/misc/countrygroups/{countryGroupCode}")
                .WithPathParam("countryGroupCode", req.CountryGroupCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Lists languages</summary>
        /// <remarks>
        /// <para>Lists all supported languages available in the namespace.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ListLanguages — Lists languages
        // GET /basic/v1/admin/namespaces/{namespace}/misc/languages
        public async Task<Dictionary<string, string>> ListLanguagesAsync(
            AdminLocaleListLanguagesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/basic/v1/admin/namespaces/{namespace}/misc/languages")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<Dictionary<string, string>>(Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists time zones</summary>
        /// <remarks>
        /// <para>Lists all supported time zones available in the namespace.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ListTimeZones — Lists time zones
        // GET /basic/v1/admin/namespaces/{namespace}/misc/timezones
        public async Task<List<string>> ListTimeZonesAsync(
            AdminLocaleListTimeZonesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/basic/v1/admin/namespaces/{namespace}/misc/timezones")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<string>>(Encoding.UTF8.GetString(resp.Body));
        }

    }
}