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





    // AdminTradesCommitRequest — Commits a chain of trade operations
    // POST /platform/admin/namespaces/{namespace}/trade/commit
    public class AdminTradesCommitRequest
    {
        // Required
        public PlatformModels.TradeChainedActionCommitRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTradesCommitRequest(PlatformModels.TradeChainedActionCommitRequest body)
        {
            Body = body;
        }
    }

    // AdminTradesGetHistoryByCriteriaRequest — Retrieves trade history by criteria
    // GET /platform/admin/namespaces/{namespace}/trade/history/byCriteria
    public class AdminTradesGetHistoryByCriteriaRequest
    {
        // Optional
        public string Namespace { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public string Status { get; set; }
        public string Type { get; set; }
        public string UserId { get; set; }

        public AdminTradesGetHistoryByCriteriaRequest()
        {
        }
    }

    // AdminTradesGetHistoryByTransactionIdRequest — Retrieves trade history by transaction ID
    // GET /platform/admin/namespaces/{namespace}/trade/{transactionId}
    public class AdminTradesGetHistoryByTransactionIdRequest
    {
        // Required
        public string TransactionId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTradesGetHistoryByTransactionIdRequest(string transactionId)
        {
            TransactionId = transactionId;
        }
    }


    // AdminTradesResource — admin-scoped trades operations.
    public class AdminTradesResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminTradesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Commits a chain of trade operations</summary>
        /// <remarks>
        /// <para>Commits a chain of trade operations atomically. Supports FULFILL_ITEM actions.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:TRADE [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Commit — Commits a chain of trade operations
        // POST /platform/admin/namespaces/{namespace}/trade/commit
        public async Task<PlatformModels.TradeChainActionHistoryInfo> CommitAsync(
            AdminTradesCommitRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/trade/commit")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.TradeChainActionHistoryInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves trade history by criteria</summary>
        /// <remarks>
        /// <para>Retrieves trade history based on the provided criteria. Returns paginated results using offset and limit.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:TRADE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>status: Status of the trade (SUCCESS/FAIL)</description></item>
        /// <item><description>type: Trade type filter.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GetHistoryByCriteria — Retrieves trade history by criteria
        // GET /platform/admin/namespaces/{namespace}/trade/history/byCriteria
        public async Task<PlatformModels.TradeActionPagingSlicedResult> GetHistoryByCriteriaAsync(
            AdminTradesGetHistoryByCriteriaRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/trade/history/byCriteria")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("status", req.Status)
                .WithQueryParamOptional("type", req.Type)
                .WithQueryParamOptional("userId", req.UserId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.TradeActionPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves trade history by transaction ID</summary>
        /// <remarks>
        /// <para>Retrieves the trade history entry for the specified transaction.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:TRADE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>transactionId: Transaction ID to query the trade history</description></item>
        /// </list>
        /// </remarks>
        // GetHistoryByTransactionId — Retrieves trade history by transaction ID
        // GET /platform/admin/namespaces/{namespace}/trade/{transactionId}
        public async Task<PlatformModels.TradeChainActionHistoryInfo> GetHistoryByTransactionIdAsync(
            AdminTradesGetHistoryByTransactionIdRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/trade/{transactionId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("transactionId", req.TransactionId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.TradeChainActionHistoryInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}