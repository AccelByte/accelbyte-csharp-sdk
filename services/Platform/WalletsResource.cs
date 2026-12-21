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




    // WalletsGetMyByCurrencyRequest — Retrieves the current user's wallet for a currency
    // GET /platform/public/namespaces/{namespace}/users/me/wallets/{currencyCode}
    public class WalletsGetMyByCurrencyRequest
    {
        // Required
        public string CurrencyCode { get; }

        // Optional
        public string Namespace { get; set; }

        public WalletsGetMyByCurrencyRequest(string currencyCode)
        {
            CurrencyCode = currencyCode;
        }
    }

    // WalletsGetRequest — Retrieves a wallet by currency code
    // GET /platform/public/namespaces/{namespace}/users/{userId}/wallets/{currencyCode}
    public class WalletsGetRequest
    {
        // Required
        public string CurrencyCode { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public WalletsGetRequest(string currencyCode, string userId)
        {
            CurrencyCode = currencyCode;
            UserId = userId;
        }
    }

    // WalletsListTransactionsRequest — Lists wallet transactions for a currency code
    // GET /platform/public/namespaces/{namespace}/users/{userId}/wallets/{currencyCode}/transactions
    public class WalletsListTransactionsRequest
    {
        // Required
        public string CurrencyCode { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public string BalanceSource { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }

        public WalletsListTransactionsRequest(string currencyCode, string userId)
        {
            CurrencyCode = currencyCode;
            UserId = userId;
        }
    }


    // WalletsResource — public-scoped wallets operations.
    public class WalletsResource
    {
        private readonly IAccelByteInstance _sdk;

        public WalletsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves the current user's wallet for a currency</summary>
        /// <remarks>
        /// <para>Retrieves the current user's wallet for the specified currency. The namespace can be the publisher namespace to retrieve the wallet in a publisher context.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:WALLET [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>currencyCode: Currency code of the wallet to retrieve.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetMyByCurrency — Retrieves the current user's wallet for a currency
        // GET /platform/public/namespaces/{namespace}/users/me/wallets/{currencyCode}
        public async Task<PlatformModels.PlatformWallet> GetMyByCurrencyAsync(
            WalletsGetMyByCurrencyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/me/wallets/{currencyCode}")
                .WithPathParam("currencyCode", req.CurrencyCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PlatformWallet>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a wallet by currency code</summary>
        /// <remarks>
        /// <para>Get a wallet by currency code. Other detail info: Returns: wallet info</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:WALLET [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>currencyCode: Currency code of the wallet.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a wallet by currency code
        // GET /platform/public/namespaces/{namespace}/users/{userId}/wallets/{currencyCode}
        public async Task<PlatformModels.PlatformWallet> GetAsync(
            WalletsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/wallets/{currencyCode}")
                .WithPathParam("currencyCode", req.CurrencyCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PlatformWallet>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists wallet transactions for a currency code</summary>
        /// <remarks>
        /// <para>Lists wallet transactions for a currency code, ordered by creation time descending. Returns paginated results using offset and limit.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:WALLET [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>currencyCode: Currency code of the wallet.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>balanceSource: balanceSource</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListTransactions — Lists wallet transactions for a currency code
        // GET /platform/public/namespaces/{namespace}/users/{userId}/wallets/{currencyCode}/transactions
        public async Task<PlatformModels.WalletTransactionPagingSlicedResult> ListTransactionsAsync(
            WalletsListTransactionsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/wallets/{currencyCode}/transactions")
                .WithPathParam("currencyCode", req.CurrencyCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("balanceSource", req.BalanceSource)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.WalletTransactionPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminWalletsGetPlatformConfigRequest — Retrieves the platform wallet config list
    // GET /platform/admin/namespaces/{namespace}/platforms/{platform}/wallet/config
    public class AdminWalletsGetPlatformConfigRequest
    {
        // Required
        public string Platform { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminWalletsGetPlatformConfigRequest(string platform)
        {
            Platform = platform;
        }
    }

    // AdminWalletsUpdatePlatformConfigRequest — Updates the platform wallet config
    // PUT /platform/admin/namespaces/{namespace}/platforms/{platform}/wallet/config
    public class AdminWalletsUpdatePlatformConfigRequest
    {
        // Required
        public string Platform { get; }
        public PlatformModels.PlatformWalletConfigUpdate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminWalletsUpdatePlatformConfigRequest(string platform, PlatformModels.PlatformWalletConfigUpdate body)
        {
            Platform = platform;
            Body = body;
        }
    }

    // AdminWalletsResetPlatformConfigRequest — Resets the platform wallet config to defaults
    // PUT /platform/admin/namespaces/{namespace}/platforms/{platform}/wallet/config/reset
    public class AdminWalletsResetPlatformConfigRequest
    {
        // Required
        public string Platform { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminWalletsResetPlatformConfigRequest(string platform)
        {
            Platform = platform;
        }
    }

    // AdminWalletsGetCurrencySummaryRequest — Retrieves currency wallet summary for a user
    // GET /platform/admin/namespaces/{namespace}/users/{userId}/wallets/currencies/summary
    public class AdminWalletsGetCurrencySummaryRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminWalletsGetCurrencySummaryRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminWalletsDebitCurrencyRequest — Debits a user wallet by currency code
    // PUT /platform/admin/namespaces/{namespace}/users/{userId}/wallets/currencies/{currencyCode}/debit
    public class AdminWalletsDebitCurrencyRequest
    {
        // Required
        public string CurrencyCode { get; }
        public string UserId { get; }
        public PlatformModels.DebitByCurrencyCodeRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminWalletsDebitCurrencyRequest(string currencyCode, string userId, PlatformModels.DebitByCurrencyCodeRequest body)
        {
            CurrencyCode = currencyCode;
            UserId = userId;
            Body = body;
        }
    }

    // AdminWalletsListTransactionsByCurrencyRequest — Lists currency transactions for a user
    // GET /platform/admin/namespaces/{namespace}/users/{userId}/wallets/currencies/{currencyCode}/transactions
    public class AdminWalletsListTransactionsByCurrencyRequest
    {
        // Required
        public string CurrencyCode { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }

        public AdminWalletsListTransactionsByCurrencyRequest(string currencyCode, string userId)
        {
            CurrencyCode = currencyCode;
            UserId = userId;
        }
    }

    // AdminWalletsGetBalanceRequest — Checks if a user has sufficient wallet balance
    // POST /platform/admin/namespaces/{namespace}/users/{userId}/wallets/{currencyCode}/balanceCheck
    public class AdminWalletsGetBalanceRequest
    {
        // Required
        public string CurrencyCode { get; }
        public string UserId { get; }
        public PlatformModels.DebitByWalletPlatformRequest Request { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminWalletsGetBalanceRequest(string currencyCode, string userId, PlatformModels.DebitByWalletPlatformRequest request)
        {
            CurrencyCode = currencyCode;
            UserId = userId;
            Request = request;
        }
    }

    // AdminWalletsCreditRequest — Credits a user wallet by currency code and balance origin
    // PUT /platform/admin/namespaces/{namespace}/users/{userId}/wallets/{currencyCode}/credit
    public class AdminWalletsCreditRequest
    {
        // Required
        public string CurrencyCode { get; }
        public string UserId { get; }
        public PlatformModels.CreditRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminWalletsCreditRequest(string currencyCode, string userId, PlatformModels.CreditRequest body)
        {
            CurrencyCode = currencyCode;
            UserId = userId;
            Body = body;
        }
    }

    // AdminWalletsDebitPlatformRequest — Debits a user wallet by currency code and client platform
    // PUT /platform/admin/namespaces/{namespace}/users/{userId}/wallets/{currencyCode}/debitByWalletPlatform
    public class AdminWalletsDebitPlatformRequest
    {
        // Required
        public string CurrencyCode { get; }
        public string UserId { get; }
        public PlatformModels.DebitByWalletPlatformRequest Request { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminWalletsDebitPlatformRequest(string currencyCode, string userId, PlatformModels.DebitByWalletPlatformRequest request)
        {
            CurrencyCode = currencyCode;
            UserId = userId;
            Request = request;
        }
    }

    // AdminWalletsPayRequest — Pays with a user wallet by currency code and client platform
    // PUT /platform/admin/namespaces/{namespace}/users/{userId}/wallets/{currencyCode}/payment
    public class AdminWalletsPayRequest
    {
        // Required
        public string CurrencyCode { get; }
        public string UserId { get; }
        public PlatformModels.PaymentRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminWalletsPayRequest(string currencyCode, string userId, PlatformModels.PaymentRequest body)
        {
            CurrencyCode = currencyCode;
            UserId = userId;
            Body = body;
        }
    }

    // AdminWalletsGetConfigRequest — Retrieves the wallet configuration for a namespace
    // GET /platform/admin/namespaces/{namespace}/wallet/config
    public class AdminWalletsGetConfigRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminWalletsGetConfigRequest()
        {
        }
    }

    // AdminWalletsUpdateConfigRequest — Updates the wallet configuration for a namespace
    // PUT /platform/admin/namespaces/{namespace}/wallet/config
    public class AdminWalletsUpdateConfigRequest
    {
        // Required
        public PlatformModels.WalletConfigUpdate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminWalletsUpdateConfigRequest(PlatformModels.WalletConfigUpdate body)
        {
            Body = body;
        }
    }

    // AdminWalletsBulkCreditRequest — Credits multiple users' wallets in bulk
    // POST /platform/admin/namespaces/{namespace}/wallets/credit
    public class AdminWalletsBulkCreditRequest
    {
        // Required
        public List<PlatformModels.BulkCreditRequest> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminWalletsBulkCreditRequest(List<PlatformModels.BulkCreditRequest> body)
        {
            Body = body;
        }
    }

    // AdminWalletsBulkDebitRequest — Debits multiple users' wallets in bulk
    // POST /platform/admin/namespaces/{namespace}/wallets/debit
    public class AdminWalletsBulkDebitRequest
    {
        // Required
        public List<PlatformModels.BulkDebitRequest> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminWalletsBulkDebitRequest(List<PlatformModels.BulkDebitRequest> body)
        {
            Body = body;
        }
    }


    // AdminWalletsResource — admin-scoped wallets operations.
    public class AdminWalletsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminWalletsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves the platform wallet config list</summary>
        /// <remarks>
        /// <para>Get platform wallet config list. Other detail info: Returns: wallet info</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:WALLET:CONFIG [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platform: Platform identifier.</description></item>
        /// </list>
        /// </remarks>
        // GetPlatformConfig — Retrieves the platform wallet config list
        // GET /platform/admin/namespaces/{namespace}/platforms/{platform}/wallet/config
        public async Task<PlatformModels.PlatformWalletConfigInfo> GetPlatformConfigAsync(
            AdminWalletsGetPlatformConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/platforms/{platform}/wallet/config")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("platform", req.Platform)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PlatformWalletConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the platform wallet config</summary>
        /// <remarks>
        /// <para>Update platform wallet config. Other detail info: Returns: platform wallet config</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:WALLET:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platform: Platform identifier to update the config for.</description></item>
        /// </list>
        /// </remarks>
        // UpdatePlatformConfig — Updates the platform wallet config
        // PUT /platform/admin/namespaces/{namespace}/platforms/{platform}/wallet/config
        public async Task<PlatformModels.PlatformWalletConfigInfo> UpdatePlatformConfigAsync(
            AdminWalletsUpdatePlatformConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/platforms/{platform}/wallet/config")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("platform", req.Platform)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PlatformWalletConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Resets the platform wallet config to defaults</summary>
        /// <remarks>
        /// <para>Reset platform wallet config to default config. Other detail info: Returns: platform wallet config</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:WALLET:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platform: Platform identifier to reset the config for.</description></item>
        /// </list>
        /// </remarks>
        // ResetPlatformConfig — Resets the platform wallet config to defaults
        // PUT /platform/admin/namespaces/{namespace}/platforms/{platform}/wallet/config/reset
        public async Task<PlatformModels.PlatformWalletConfigInfo> ResetPlatformConfigAsync(
            AdminWalletsResetPlatformConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/platforms/{platform}/wallet/config/reset")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("platform", req.Platform)
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PlatformWalletConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves currency wallet summary for a user</summary>
        /// <remarks>
        /// <para>Get user currency wallet summary. Other detail info: (READ) Returns: currency wallet summary</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:WALLET [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GetCurrencySummary — Retrieves currency wallet summary for a user
        // GET /platform/admin/namespaces/{namespace}/users/{userId}/wallets/currencies/summary
        public async Task<List<PlatformModels.CurrencyWallet>> GetCurrencySummaryAsync(
            AdminWalletsGetCurrencySummaryRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/wallets/currencies/summary")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.CurrencyWallet>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Debits a user wallet by currency code</summary>
        /// <remarks>
        /// <para>Debit a user wallet by currency code, default is debit system wallet.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:WALLET [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>currencyCode: Currency code of the wallet to debit.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // DebitCurrency — Debits a user wallet by currency code
        // PUT /platform/admin/namespaces/{namespace}/users/{userId}/wallets/currencies/{currencyCode}/debit
        public async Task<PlatformModels.WalletInfo> DebitCurrencyAsync(
            AdminWalletsDebitCurrencyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/wallets/currencies/{currencyCode}/debit")
                .WithPathParam("currencyCode", req.CurrencyCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.WalletInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists currency transactions for a user</summary>
        /// <remarks>
        /// <para>Lists currency transactions for a user, ordered by creation time descending. Returns paginated results using offset and limit.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:WALLET [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>currencyCode: Currency code to filter transactions by.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListTransactionsByCurrency — Lists currency transactions for a user
        // GET /platform/admin/namespaces/{namespace}/users/{userId}/wallets/currencies/{currencyCode}/transactions
        public async Task<PlatformModels.WalletTransactionPagingSlicedResult> ListTransactionsByCurrencyAsync(
            AdminWalletsListTransactionsByCurrencyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/wallets/currencies/{currencyCode}/transactions")
                .WithPathParam("currencyCode", req.CurrencyCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.WalletTransactionPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Checks if a user has sufficient wallet balance</summary>
        /// <remarks>
        /// <para>Checks if the user has enough balance based on the provided criteria. Other detail info: Returns: boolean value indicating if the user has enough balance</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:WALLET [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>currencyCode: Currency code of the wallet to check.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GetBalance — Checks if a user has sufficient wallet balance
        // POST /platform/admin/namespaces/{namespace}/users/{userId}/wallets/{currencyCode}/balanceCheck
        public async Task<PlatformModels.CheckBalanceResponse> GetBalanceAsync(
            AdminWalletsGetBalanceRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/wallets/{currencyCode}/balanceCheck")
                .WithPathParam("currencyCode", req.CurrencyCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Request)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.CheckBalanceResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Credits a user wallet by currency code and balance origin</summary>
        /// <remarks>
        /// <para>Credit a user wallet by currency code and balance origin, if wallet not exists, it will create a new wallet. Other detail info: (UPDATE)</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:WALLET [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>currencyCode: Currency code of the wallet to credit.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Credit — Credits a user wallet by currency code and balance origin
        // PUT /platform/admin/namespaces/{namespace}/users/{userId}/wallets/{currencyCode}/credit
        public async Task<PlatformModels.WalletInfo> CreditAsync(
            AdminWalletsCreditRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/wallets/{currencyCode}/credit")
                .WithPathParam("currencyCode", req.CurrencyCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.WalletInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Debits a user wallet by currency code and client platform</summary>
        /// <remarks>
        /// <para>Debits a user's wallet by currency code and client platform. Metadata key names cannot start with '$' or contain '.'.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:WALLET [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>currencyCode: Currency code of the wallet to debit.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // DebitPlatform — Debits a user wallet by currency code and client platform
        // PUT /platform/admin/namespaces/{namespace}/users/{userId}/wallets/{currencyCode}/debitByWalletPlatform
        public async Task<PlatformModels.PlatformWallet> DebitPlatformAsync(
            AdminWalletsDebitPlatformRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/wallets/{currencyCode}/debitByWalletPlatform")
                .WithPathParam("currencyCode", req.CurrencyCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Request)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PlatformWallet>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Pays with a user wallet by currency code and client platform</summary>
        /// <remarks>
        /// <para>Pay with user wallet by currency code and client platform.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:WALLET [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>currencyCode: Currency code of the wallet to charge.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Pay — Pays with a user wallet by currency code and client platform
        // PUT /platform/admin/namespaces/{namespace}/users/{userId}/wallets/{currencyCode}/payment
        public async Task<PlatformModels.PlatformWallet> PayAsync(
            AdminWalletsPayRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/wallets/{currencyCode}/payment")
                .WithPathParam("currencyCode", req.CurrencyCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PlatformWallet>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves the wallet configuration for a namespace</summary>
        /// <remarks>
        /// <para>Get wallet config</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:WALLET:CONFIG [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetConfig — Retrieves the wallet configuration for a namespace
        // GET /platform/admin/namespaces/{namespace}/wallet/config
        public async Task<PlatformModels.WalletConfigInfo> GetConfigAsync(
            AdminWalletsGetConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/wallet/config")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.WalletConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the wallet configuration for a namespace</summary>
        /// <remarks>
        /// <para>Update wallet config of a namespace</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:WALLET:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateConfig — Updates the wallet configuration for a namespace
        // PUT /platform/admin/namespaces/{namespace}/wallet/config
        public async Task<PlatformModels.WalletConfigInfo> UpdateConfigAsync(
            AdminWalletsUpdateConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/wallet/config")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.WalletConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Credits multiple users' wallets in bulk</summary>
        /// <remarks>
        /// <para>Credit different users' wallets. Other detail info: Returns: bulk credit result</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:WALLET [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkCredit — Credits multiple users' wallets in bulk
        // POST /platform/admin/namespaces/{namespace}/wallets/credit
        public async Task<PlatformModels.BulkCreditResult> BulkCreditAsync(
            AdminWalletsBulkCreditRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/wallets/credit")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.BulkCreditResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Debits multiple users' wallets in bulk</summary>
        /// <remarks>
        /// <para>Debit different users' wallets. Other detail info: Returns: bulk credit result</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:WALLET [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkDebit — Debits multiple users' wallets in bulk
        // POST /platform/admin/namespaces/{namespace}/wallets/debit
        public async Task<PlatformModels.BulkDebitResult> BulkDebitAsync(
            AdminWalletsBulkDebitRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/wallets/debit")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.BulkDebitResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}