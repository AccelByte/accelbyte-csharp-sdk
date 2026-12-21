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




    // CurrenciesListRequest — Lists available currencies
    // GET /platform/public/namespaces/{namespace}/currencies
    public class CurrenciesListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string CurrencyType { get; set; }

        public CurrenciesListRequest()
        {
        }
    }


    // CurrenciesResource — public-scoped currencies operations.
    public class CurrenciesResource
    {
        private readonly IAccelByteInstance _sdk;

        public CurrenciesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists available currencies</summary>
        /// <remarks>
        /// <para>List currencies of a namespace. Other detail info: Returns: Currency List</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>currencyType: Filters results by currency type (e.g., REAL or VIRTUAL).</description></item>
        /// </list>
        /// </remarks>
        // List — Lists available currencies
        // GET /platform/public/namespaces/{namespace}/currencies
        public async Task<List<PlatformModels.CurrencyInfo>> ListAsync(
            CurrenciesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/currencies")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                
                .WithQueryParamOptional("currencyType", req.CurrencyType)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.CurrencyInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminCurrenciesListRequest — Lists currencies
    // GET /platform/admin/namespaces/{namespace}/currencies
    public class AdminCurrenciesListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string CurrencyType { get; set; }

        public AdminCurrenciesListRequest()
        {
        }
    }

    // AdminCurrenciesCreateRequest — Creates a currency
    // POST /platform/admin/namespaces/{namespace}/currencies
    public class AdminCurrenciesCreateRequest
    {
        // Required
        public PlatformModels.CurrencyCreate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminCurrenciesCreateRequest(PlatformModels.CurrencyCreate body)
        {
            Body = body;
        }
    }

    // AdminCurrenciesUpdateRequest — Updates a currency
    // PUT /platform/admin/namespaces/{namespace}/currencies/{currencyCode}
    public class AdminCurrenciesUpdateRequest
    {
        // Required
        public string CurrencyCode { get; }
        public PlatformModels.CurrencyUpdate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminCurrenciesUpdateRequest(string currencyCode, PlatformModels.CurrencyUpdate body)
        {
            CurrencyCode = currencyCode;
            Body = body;
        }
    }

    // AdminCurrenciesDeleteRequest — Deletes a currency
    // DELETE /platform/admin/namespaces/{namespace}/currencies/{currencyCode}
    public class AdminCurrenciesDeleteRequest
    {
        // Required
        public string CurrencyCode { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminCurrenciesDeleteRequest(string currencyCode)
        {
            CurrencyCode = currencyCode;
        }
    }

    // AdminCurrenciesGetConfigRequest — Retrieves the configuration for a specific currency
    // GET /platform/admin/namespaces/{namespace}/currencies/{currencyCode}/config
    public class AdminCurrenciesGetConfigRequest
    {
        // Required
        public string CurrencyCode { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminCurrenciesGetConfigRequest(string currencyCode)
        {
            CurrencyCode = currencyCode;
        }
    }

    // AdminCurrenciesGetSummaryRequest — Retrieves a summary of a specific currency
    // GET /platform/admin/namespaces/{namespace}/currencies/{currencyCode}/summary
    public class AdminCurrenciesGetSummaryRequest
    {
        // Required
        public string CurrencyCode { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminCurrenciesGetSummaryRequest(string currencyCode)
        {
            CurrencyCode = currencyCode;
        }
    }


    // AdminCurrenciesResource — admin-scoped currencies operations.
    public class AdminCurrenciesResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminCurrenciesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists currencies</summary>
        /// <remarks>
        /// <para>List currencies of a namespace. Other detail info: Returns: Currency List</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CURRENCY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>currencyType: Currency type to filter by. Valid values: REAL (real money), VIRTUAL (in-game currency).</description></item>
        /// </list>
        /// </remarks>
        // List — Lists currencies
        // GET /platform/admin/namespaces/{namespace}/currencies
        public async Task<List<PlatformModels.CurrencyInfo>> ListAsync(
            AdminCurrenciesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/currencies")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("currencyType", req.CurrencyType)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.CurrencyInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a currency</summary>
        /// <remarks>
        /// <para>Create a currency. Other detail info: Returns: created currency</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CURRENCY [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a currency
        // POST /platform/admin/namespaces/{namespace}/currencies
        public async Task<PlatformModels.CurrencyInfo> CreateAsync(
            AdminCurrenciesCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/currencies")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.CurrencyInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a currency</summary>
        /// <remarks>
        /// <para>Update a currency by currency code. Other detail info: Returns: updated currency</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CURRENCY [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>currencyCode: Currency code identifying the currency to update.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a currency
        // PUT /platform/admin/namespaces/{namespace}/currencies/{currencyCode}
        public async Task<PlatformModels.CurrencyInfo> UpdateAsync(
            AdminCurrenciesUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/currencies/{currencyCode}")
                .WithPathParam("currencyCode", req.CurrencyCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.CurrencyInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a currency</summary>
        /// <remarks>
        /// <para>Deletes a currency by its currency code.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CURRENCY [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>currencyCode: Currency code identifying the currency to delete.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a currency
        // DELETE /platform/admin/namespaces/{namespace}/currencies/{currencyCode}
        public async Task<PlatformModels.CurrencyInfo> DeleteAsync(
            AdminCurrenciesDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/currencies/{currencyCode}")
                .WithPathParam("currencyCode", req.CurrencyCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.CurrencyInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves the configuration for a specific currency</summary>
        /// <remarks>
        /// <para>[SERVICE COMMUNICATION ONLY] Get currency config by code. Other detail info: Returns: simplified Currency</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CURRENCY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>currencyCode: Currency code identifying the currency whose configuration to retrieve.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetConfig — Retrieves the configuration for a specific currency
        // GET /platform/admin/namespaces/{namespace}/currencies/{currencyCode}/config
        public async Task<PlatformModels.CurrencyConfig> GetConfigAsync(
            AdminCurrenciesGetConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/currencies/{currencyCode}/config")
                .WithPathParam("currencyCode", req.CurrencyCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.CurrencyConfig>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a summary of a specific currency</summary>
        /// <remarks>
        /// <para>Get currency summary by code. Other detail info: Returns: simplified Currency</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CURRENCY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>currencyCode: Currency code identifying the currency to summarise.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetSummary — Retrieves a summary of a specific currency
        // GET /platform/admin/namespaces/{namespace}/currencies/{currencyCode}/summary
        public async Task<PlatformModels.CurrencySummary> GetSummaryAsync(
            AdminCurrenciesGetSummaryRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/currencies/{currencyCode}/summary")
                .WithPathParam("currencyCode", req.CurrencyCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.CurrencySummary>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}