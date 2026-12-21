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




    // FulfillmentsRedeemCodeRequest — Redeems a campaign code for a user
    // POST /platform/public/namespaces/{namespace}/users/{userId}/fulfillment/code
    public class FulfillmentsRedeemCodeRequest
    {
        // Required
        public string UserId { get; }
        public PlatformModels.FulfillCodeRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public FulfillmentsRedeemCodeRequest(string userId, PlatformModels.FulfillCodeRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }


    // FulfillmentsResource — public-scoped fulfillments operations.
    public class FulfillmentsResource
    {
        private readonly IAccelByteInstance _sdk;

        public FulfillmentsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Redeems a campaign code for a user</summary>
        /// <remarks>
        /// <para>Redeem campaign code, this api have rate limit, default: only allow request once per user in 2 seconds Other detail info: Returns: fulfillment result</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:FULFILLMENT [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // RedeemCode — Redeems a campaign code for a user
        // POST /platform/public/namespaces/{namespace}/users/{userId}/fulfillment/code
        public async Task<PlatformModels.FulfillmentResult> RedeemCodeAsync(
            FulfillmentsRedeemCodeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/fulfillment/code")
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

            return JsonConvert.DeserializeObject<PlatformModels.FulfillmentResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminFulfillmentsGetHistoryRequest — Queries fulfillment histories in the namespace
    // GET /platform/admin/namespaces/{namespace}/fulfillment/history
    public class AdminFulfillmentsGetHistoryRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public string Status { get; set; }

        public AdminFulfillmentsGetHistoryRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminFulfillmentsRedeemCodeRequest — Redeems a campaign code for a user
    // POST /platform/admin/namespaces/{namespace}/users/{userId}/fulfillment/code
    public class AdminFulfillmentsRedeemCodeRequest
    {
        // Required
        public string UserId { get; }
        public PlatformModels.FulfillCodeRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminFulfillmentsRedeemCodeRequest(string userId, PlatformModels.FulfillCodeRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminFulfillmentsCheckRequest — Checks fulfillment items before processing
    // POST /platform/admin/namespaces/{namespace}/users/{userId}/fulfillment/preCheck
    public class AdminFulfillmentsCheckRequest
    {
        // Required
        public string UserId { get; }
        public PlatformModels.PreCheckFulfillmentRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminFulfillmentsCheckRequest(string userId, PlatformModels.PreCheckFulfillmentRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminFulfillmentsListRequest — Lists fulfillments in a namespace
    // GET /platform/v2/admin/namespaces/{namespace}/fulfillments
    public class AdminFulfillmentsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string EndTime { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public string StartTime { get; set; }
        public string State { get; set; }
        public string TransactionId { get; set; }
        public string UserId { get; set; }

        public AdminFulfillmentsListRequest()
        {
        }
    }

    // AdminFulfillmentsBulkGrantRequest — Fulfill multiple transactions
    // PUT /platform/v3/admin/namespaces/{namespace}/users/{userId}/fulfillments/bulk
    public class AdminFulfillmentsBulkGrantRequest
    {
        // Required
        public string UserId { get; }
        public List<PlatformModels.FulfillmentV3Request> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminFulfillmentsBulkGrantRequest(string userId, List<PlatformModels.FulfillmentV3Request> body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminFulfillmentsGrantTransactionRequest — Fulfills items for a transaction
    // PUT /platform/v3/admin/namespaces/{namespace}/users/{userId}/fulfillments/{transactionId}
    public class AdminFulfillmentsGrantTransactionRequest
    {
        // Required
        public string TransactionId { get; }
        public string UserId { get; }
        public PlatformModels.FulfillmentV2Request Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminFulfillmentsGrantTransactionRequest(string transactionId, string userId, PlatformModels.FulfillmentV2Request body)
        {
            TransactionId = transactionId;
            UserId = userId;
            Body = body;
        }
    }

    // AdminFulfillmentsGetLatestHistoryRequest — Get latest execution history of a fulfilled transaction
    // GET /platform/v3/admin/namespaces/{namespace}/users/{userId}/fulfillments/{transactionId}/history/latest
    public class AdminFulfillmentsGetLatestHistoryRequest
    {
        // Required
        public string TransactionId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminFulfillmentsGetLatestHistoryRequest(string transactionId, string userId)
        {
            TransactionId = transactionId;
            UserId = userId;
        }
    }

    // AdminFulfillmentsRetryRequest — Retries a fulfillment by transaction ID
    // PUT /platform/v3/admin/namespaces/{namespace}/users/{userId}/fulfillments/{transactionId}/retry
    public class AdminFulfillmentsRetryRequest
    {
        // Required
        public string TransactionId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminFulfillmentsRetryRequest(string transactionId, string userId)
        {
            TransactionId = transactionId;
            UserId = userId;
        }
    }

    // AdminFulfillmentsRevokeRequest — Revokes items for a transaction
    // PUT /platform/v3/admin/namespaces/{namespace}/users/{userId}/fulfillments/{transactionId}/revoke
    public class AdminFulfillmentsRevokeRequest
    {
        // Required
        public string TransactionId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminFulfillmentsRevokeRequest(string transactionId, string userId)
        {
            TransactionId = transactionId;
            UserId = userId;
        }
    }


    // AdminFulfillmentsResource — admin-scoped fulfillments operations.
    public class AdminFulfillmentsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminFulfillmentsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Queries fulfillment histories in the namespace</summary>
        /// <remarks>
        /// <para>Lists fulfillment histories for the namespace. Returns paginated results using offset and limit.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:FULFILLMENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>status: Fulfillment status to filter results by.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GetHistory — Queries fulfillment histories in the namespace
        // GET /platform/admin/namespaces/{namespace}/fulfillment/history
        public async Task<PlatformModels.FulfillmentHistoryPagingSlicedResult> GetHistoryAsync(
            AdminFulfillmentsGetHistoryRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/fulfillment/history")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("userId", req.UserId)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("status", req.Status)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.FulfillmentHistoryPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Redeems a campaign code for a user</summary>
        /// <remarks>
        /// <para>Redeem campaign code. Other detail info: Returns: fulfillment result</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:FULFILLMENT [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // RedeemCode — Redeems a campaign code for a user
        // POST /platform/admin/namespaces/{namespace}/users/{userId}/fulfillment/code
        public async Task<PlatformModels.FulfillmentResult> RedeemCodeAsync(
            AdminFulfillmentsRedeemCodeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/fulfillment/code")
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

            return JsonConvert.DeserializeObject<PlatformModels.FulfillmentResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Checks fulfillment items before processing</summary>
        /// <remarks>
        /// <para>Retrieve and check fulfillment items based on the provided request. Other detail info: Returns: list of fulfillment items</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:FULFILLMENT</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Check — Checks fulfillment items before processing
        // POST /platform/admin/namespaces/{namespace}/users/{userId}/fulfillment/preCheck
        public async Task<List<PlatformModels.FulfillmentItem>> CheckAsync(
            AdminFulfillmentsCheckRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/fulfillment/preCheck")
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

            return JsonConvert.DeserializeObject<List<PlatformModels.FulfillmentItem>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists fulfillments in a namespace</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Lists fulfillments in a namespace within a time range. Returns paginated results using offset and limit.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:FULFILLMENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>endTime: End time is exclusive, using ISO 8601 format e.g. yyyy-MM-dd'T'HH:mm:ssZZ</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>startTime: Start time is inclusive, using ISO 8601 format e.g. yyyy-MM-dd'T'HH:mm:ssZZ</description></item>
        /// <item><description>state: Fulfillment state to filter by.</description></item>
        /// <item><description>transactionId: Transaction ID to filter by.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // List — Lists fulfillments in a namespace
        // GET /platform/v2/admin/namespaces/{namespace}/fulfillments
        public async Task<PlatformModels.FulfillmentPagingSlicedResult> ListAsync(
            AdminFulfillmentsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/v2/admin/namespaces/{namespace}/fulfillments")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("endTime", req.EndTime)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("startTime", req.StartTime)
                .WithQueryParamOptional("state", req.State)
                .WithQueryParamOptional("transactionId", req.TransactionId)
                .WithQueryParamOptional("userId", req.UserId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.FulfillmentPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Fulfill multiple transactions</summary>
        /// <remarks>
        /// <para>Fulfill multiple transactions.&amp;lt;br&amp;gt;Other detail info: &amp;lt;ul&amp;gt;&amp;lt;li&amp;gt;&amp;lt;i&amp;gt;Request body&amp;lt;/i&amp;gt;: list of fulfillment v3 requests. storeId, region, language, and entitlementCollectionId can be ignored.&amp;lt;/li&amp;gt;&amp;lt;li&amp;gt;SUBSCRIPTION, SEASON (Season Pass and Season Tier), and EXTENSION items support fulfillment only; revocation is not currently supported.&amp;lt;/li&amp;gt;&amp;lt;li&amp;gt;&amp;lt;i&amp;gt;Returns&amp;lt;/i&amp;gt;: list of fulfillment v2 results. Each result contains summaries only for grants executed by this invocation, not previous attempts.&amp;lt;/li&amp;gt;&amp;lt;/ul&amp;gt;</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:FULFILLMENT [UPDATE]</para>
        /// </remarks>
        // BulkGrant — Fulfill multiple transactions
        // PUT /platform/v3/admin/namespaces/{namespace}/users/{userId}/fulfillments/bulk
        public async Task<List<PlatformModels.FulfillmentV2Result>> BulkGrantAsync(
            AdminFulfillmentsBulkGrantRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/v3/admin/namespaces/{namespace}/users/{userId}/fulfillments/bulk")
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

            return JsonConvert.DeserializeObject<List<PlatformModels.FulfillmentV2Result>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Fulfills items for a transaction</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Fulfills items for a transaction ID. The storeId, region, language, and entitlementCollectionId fields in the input are not used.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:FULFILLMENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>transactionId: Transaction ID.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GrantTransaction — Fulfills items for a transaction
        // PUT /platform/v3/admin/namespaces/{namespace}/users/{userId}/fulfillments/{transactionId}
        public async Task<PlatformModels.FulfillmentV2Result> GrantTransactionAsync(
            AdminFulfillmentsGrantTransactionRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/v3/admin/namespaces/{namespace}/users/{userId}/fulfillments/{transactionId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("transactionId", req.TransactionId)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.FulfillmentV2Result>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Get latest execution history of a fulfilled transaction</summary>
        /// <remarks>
        /// <para>Returns the history referenced by the latest action of a currently FULFILLED transaction. Does not aggregate previous attempts or return revoked grants. Intended for caller recovery after a no-op retry.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:FULFILLMENT [READ]</para>
        /// </remarks>
        // GetLatestHistory — Get latest execution history of a fulfilled transaction
        // GET /platform/v3/admin/namespaces/{namespace}/users/{userId}/fulfillments/{transactionId}/history/latest
        public async Task<PlatformModels.FulfillmentHistoryInfo> GetLatestHistoryAsync(
            AdminFulfillmentsGetLatestHistoryRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/v3/admin/namespaces/{namespace}/users/{userId}/fulfillments/{transactionId}/history/latest")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("transactionId", req.TransactionId)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.FulfillmentHistoryInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retries a fulfillment by transaction ID</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Retries a fulfillment by transaction ID without resending the original request data.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:FULFILLMENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>transactionId: Transaction ID.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Retry — Retries a fulfillment by transaction ID
        // PUT /platform/v3/admin/namespaces/{namespace}/users/{userId}/fulfillments/{transactionId}/retry
        public async Task<PlatformModels.FulfillmentV2Result> RetryAsync(
            AdminFulfillmentsRetryRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/v3/admin/namespaces/{namespace}/users/{userId}/fulfillments/{transactionId}/retry")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("transactionId", req.TransactionId)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.FulfillmentV2Result>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Revokes items for a transaction</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Revokes items associated with a transaction ID.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:FULFILLMENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>transactionId: Transaction ID.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Revoke — Revokes items for a transaction
        // PUT /platform/v3/admin/namespaces/{namespace}/users/{userId}/fulfillments/{transactionId}/revoke
        public async Task<PlatformModels.RevokeFulfillmentV2Result> RevokeAsync(
            AdminFulfillmentsRevokeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/v3/admin/namespaces/{namespace}/users/{userId}/fulfillments/{transactionId}/revoke")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("transactionId", req.TransactionId)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.RevokeFulfillmentV2Result>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}