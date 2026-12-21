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




    // SubscriptionsListRequest — Lists a user's subscriptions
    // GET /platform/public/namespaces/{namespace}/users/{userId}/subscriptions
    public class SubscriptionsListRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public string ChargeStatus { get; set; }
        public string ItemId { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public string Sku { get; set; }
        public string Status { get; set; }
        public string SubscribedBy { get; set; }

        public SubscriptionsListRequest(string userId)
        {
            UserId = userId;
        }
    }

    // SubscriptionsCreateRequest — Creates a subscription for a user
    // POST /platform/public/namespaces/{namespace}/users/{userId}/subscriptions
    public class SubscriptionsCreateRequest
    {
        // Required
        public string UserId { get; }
        public PlatformModels.SubscribeRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public SubscriptionsCreateRequest(string userId, PlatformModels.SubscribeRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // SubscriptionsCheckSubscribableItemRequest — Checks whether a user can subscribe to an item
    // GET /platform/public/namespaces/{namespace}/users/{userId}/subscriptions/subscribable/byItemId
    public class SubscriptionsCheckSubscribableItemRequest
    {
        // Required
        public string UserId { get; }
        public string ItemId { get; }

        // Optional
        public string Namespace { get; set; }

        public SubscriptionsCheckSubscribableItemRequest(string userId, string itemId)
        {
            UserId = userId;
            ItemId = itemId;
        }
    }

    // SubscriptionsGetRequest — Retrieves a user subscription by ID
    // GET /platform/public/namespaces/{namespace}/users/{userId}/subscriptions/{subscriptionId}
    public class SubscriptionsGetRequest
    {
        // Required
        public string SubscriptionId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public SubscriptionsGetRequest(string subscriptionId, string userId)
        {
            SubscriptionId = subscriptionId;
            UserId = userId;
        }
    }

    // SubscriptionsUpdateBillingAccountRequest — Requests a billing account change for a subscription
    // PUT /platform/public/namespaces/{namespace}/users/{userId}/subscriptions/{subscriptionId}/billingAccount
    public class SubscriptionsUpdateBillingAccountRequest
    {
        // Required
        public string SubscriptionId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public SubscriptionsUpdateBillingAccountRequest(string subscriptionId, string userId)
        {
            SubscriptionId = subscriptionId;
            UserId = userId;
        }
    }

    // SubscriptionsCancelRequest — Cancels a subscription
    // PUT /platform/public/namespaces/{namespace}/users/{userId}/subscriptions/{subscriptionId}/cancel
    public class SubscriptionsCancelRequest
    {
        // Required
        public string SubscriptionId { get; }
        public string UserId { get; }
        public PlatformModels.CancelRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public SubscriptionsCancelRequest(string subscriptionId, string userId, PlatformModels.CancelRequest body)
        {
            SubscriptionId = subscriptionId;
            UserId = userId;
            Body = body;
        }
    }

    // SubscriptionsGetBillingHistoryRequest — Retrieves billing history for a subscription
    // GET /platform/public/namespaces/{namespace}/users/{userId}/subscriptions/{subscriptionId}/history
    public class SubscriptionsGetBillingHistoryRequest
    {
        // Required
        public string SubscriptionId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? ExcludeFree { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }

        public SubscriptionsGetBillingHistoryRequest(string subscriptionId, string userId)
        {
            SubscriptionId = subscriptionId;
            UserId = userId;
        }
    }


    // SubscriptionsResource — public-scoped subscriptions operations.
    public class SubscriptionsResource
    {
        private readonly IAccelByteInstance _sdk;

        public SubscriptionsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists a user's subscriptions</summary>
        /// <remarks>
        /// <para>Query user subscriptions. Other detail info: Returns: paginated subscription</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:SUBSCRIPTION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>chargeStatus: Charge status to filter subscriptions by.</description></item>
        /// <item><description>itemId: Item ID to filter subscriptions by.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sku: Item SKU to filter subscriptions by.</description></item>
        /// <item><description>status: Subscription status to filter by.</description></item>
        /// <item><description>subscribedBy: Indicates who initiated the subscription (USER or PLATFORM).</description></item>
        /// </list>
        /// </remarks>
        // List — Lists a user's subscriptions
        // GET /platform/public/namespaces/{namespace}/users/{userId}/subscriptions
        public async Task<PlatformModels.SubscriptionPagingSlicedResult> ListAsync(
            SubscriptionsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/subscriptions")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("chargeStatus", req.ChargeStatus)
                .WithQueryParamOptional("itemId", req.ItemId)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sku", req.Sku)
                .WithQueryParamOptional("status", req.Status)
                .WithQueryParamOptional("subscribedBy", req.SubscribedBy)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.SubscriptionPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a subscription for a user</summary>
        /// <remarks>
        /// <para>Creates a subscription for a user. Supports both real and virtual payment. Use the checkout link returned in the response to complete the payment flow.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:SUBSCRIPTION [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a subscription for a user
        // POST /platform/public/namespaces/{namespace}/users/{userId}/subscriptions
        public async Task CreateAsync(
            SubscriptionsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/subscriptions")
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

            
        }

        /// <summary>Checks whether a user can subscribe to an item</summary>
        /// <remarks>
        /// <para>Check user subscription subscribable by itemId, ACTIVE USER subscription can't do subscribe again. Other detail info: Returns: subscribable info</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:SUBSCRIPTION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>itemId: Item ID to check subscription eligibility for.</description></item>
        /// </list>
        /// </remarks>
        // CheckSubscribableItem — Checks whether a user can subscribe to an item
        // GET /platform/public/namespaces/{namespace}/users/{userId}/subscriptions/subscribable/byItemId
        public async Task<PlatformModels.Subscribable> CheckSubscribableItemAsync(
            SubscriptionsCheckSubscribableItemRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/subscriptions/subscribable/byItemId")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParam("itemId", req.ItemId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.Subscribable>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a user subscription by ID</summary>
        /// <remarks>
        /// <para>Get user subscription. Other detail info: Returns: subscription</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:SUBSCRIPTION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>subscriptionId: Subscription ID.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a user subscription by ID
        // GET /platform/public/namespaces/{namespace}/users/{userId}/subscriptions/{subscriptionId}
        public async Task<PlatformModels.SubscriptionInfo> GetAsync(
            SubscriptionsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/subscriptions/{subscriptionId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("subscriptionId", req.SubscriptionId)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.SubscriptionInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Requests a billing account change for a subscription</summary>
        /// <remarks>
        /// <para>Initiates a billing account change for a subscription and returns a payment station URL. The change takes effect when the system receives the first successful payment notification. Only active subscriptions support this operation.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:SUBSCRIPTION [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>subscriptionId: Subscription ID.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // UpdateBillingAccount — Requests a billing account change for a subscription
        // PUT /platform/public/namespaces/{namespace}/users/{userId}/subscriptions/{subscriptionId}/billingAccount
        public async Task<PlatformModels.SubscriptionInfo> UpdateBillingAccountAsync(
            SubscriptionsUpdateBillingAccountRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/subscriptions/{subscriptionId}/billingAccount")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("subscriptionId", req.SubscriptionId)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.SubscriptionInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Cancels a subscription</summary>
        /// <remarks>
        /// <para>Cancels a subscription. Only ACTIVE subscriptions support cancellation. For billing safety, cancel at least one day before the current period ends. Set immediateCancel to true to cancel immediately without waiting for the period to end.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:SUBSCRIPTION [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>subscriptionId: Subscription ID.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Cancel — Cancels a subscription
        // PUT /platform/public/namespaces/{namespace}/users/{userId}/subscriptions/{subscriptionId}/cancel
        public async Task<PlatformModels.SubscriptionInfo> CancelAsync(
            SubscriptionsCancelRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/subscriptions/{subscriptionId}/cancel")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("subscriptionId", req.SubscriptionId)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.SubscriptionInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves billing history for a subscription</summary>
        /// <remarks>
        /// <para>Get user subscription billing histories. Other detail info: Returns: paginated subscription history</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:SUBSCRIPTION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>subscriptionId: Subscription ID.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>excludeFree: Whether to exclude free billing records from the history.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // GetBillingHistory — Retrieves billing history for a subscription
        // GET /platform/public/namespaces/{namespace}/users/{userId}/subscriptions/{subscriptionId}/history
        public async Task<PlatformModels.BillingHistoryPagingSlicedResult> GetBillingHistoryAsync(
            SubscriptionsGetBillingHistoryRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/subscriptions/{subscriptionId}/history")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("subscriptionId", req.SubscriptionId)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("excludeFree", req.ExcludeFree?.ToString().ToLower())
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.BillingHistoryPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminSubscriptionsListAllRequest — Queries subscriptions
    // GET /platform/admin/namespaces/{namespace}/subscriptions
    public class AdminSubscriptionsListAllRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string ChargeStatus { get; set; }
        public string ItemId { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public string Sku { get; set; }
        public string Status { get; set; }
        public string SubscribedBy { get; set; }
        public string UserId { get; set; }

        public AdminSubscriptionsListAllRequest()
        {
        }
    }

    // AdminSubscriptionsChargeRecurringRequest — Triggers a recurring charge for a subscription
    // PUT /platform/admin/namespaces/{namespace}/subscriptions/{subscriptionId}/recurring
    public class AdminSubscriptionsChargeRecurringRequest
    {
        // Required
        public string SubscriptionId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminSubscriptionsChargeRecurringRequest(string subscriptionId)
        {
            SubscriptionId = subscriptionId;
        }
    }

    // AdminSubscriptionsListRequest — Queries subscriptions for a user
    // GET /platform/admin/namespaces/{namespace}/users/{userId}/subscriptions
    public class AdminSubscriptionsListRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public string ChargeStatus { get; set; }
        public string ItemId { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public string Sku { get; set; }
        public string Status { get; set; }
        public string SubscribedBy { get; set; }

        public AdminSubscriptionsListRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminSubscriptionsListActivitiesRequest — Retrieves subscription activity for a user
    // GET /platform/admin/namespaces/{namespace}/users/{userId}/subscriptions/activities
    public class AdminSubscriptionsListActivitiesRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? ExcludeSystem { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public string SubscriptionId { get; set; }

        public AdminSubscriptionsListActivitiesRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminSubscriptionsCreateRequest — Subscribes a user for free via a platform
    // POST /platform/admin/namespaces/{namespace}/users/{userId}/subscriptions/platformSubscribe
    public class AdminSubscriptionsCreateRequest
    {
        // Required
        public string UserId { get; }
        public PlatformModels.PlatformSubscribeRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminSubscriptionsCreateRequest(string userId, PlatformModels.PlatformSubscribeRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminSubscriptionsCheckSubscribableItemRequest — Checks if a user can subscribe to an item
    // GET /platform/admin/namespaces/{namespace}/users/{userId}/subscriptions/subscribable/byItemId
    public class AdminSubscriptionsCheckSubscribableItemRequest
    {
        // Required
        public string UserId { get; }
        public string ItemId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminSubscriptionsCheckSubscribableItemRequest(string userId, string itemId)
        {
            UserId = userId;
            ItemId = itemId;
        }
    }

    // AdminSubscriptionsGetRequest — Retrieves a user subscription
    // GET /platform/admin/namespaces/{namespace}/users/{userId}/subscriptions/{subscriptionId}
    public class AdminSubscriptionsGetRequest
    {
        // Required
        public string SubscriptionId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminSubscriptionsGetRequest(string subscriptionId, string userId)
        {
            SubscriptionId = subscriptionId;
            UserId = userId;
        }
    }

    // AdminSubscriptionsDeleteRequest — Deletes a user subscription
    // DELETE /platform/admin/namespaces/{namespace}/users/{userId}/subscriptions/{subscriptionId}
    public class AdminSubscriptionsDeleteRequest
    {
        // Required
        public string SubscriptionId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminSubscriptionsDeleteRequest(string subscriptionId, string userId)
        {
            SubscriptionId = subscriptionId;
            UserId = userId;
        }
    }

    // AdminSubscriptionsCancelRequest — Cancels a user subscription
    // PUT /platform/admin/namespaces/{namespace}/users/{userId}/subscriptions/{subscriptionId}/cancel
    public class AdminSubscriptionsCancelRequest
    {
        // Required
        public string SubscriptionId { get; }
        public string UserId { get; }
        public PlatformModels.CancelRequest Body { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? Force { get; set; }

        public AdminSubscriptionsCancelRequest(string subscriptionId, string userId, PlatformModels.CancelRequest body)
        {
            SubscriptionId = subscriptionId;
            UserId = userId;
            Body = body;
        }
    }

    // AdminSubscriptionsGrantDaysRequest — Grants additional days to a subscription
    // PUT /platform/admin/namespaces/{namespace}/users/{userId}/subscriptions/{subscriptionId}/grant
    public class AdminSubscriptionsGrantDaysRequest
    {
        // Required
        public string SubscriptionId { get; }
        public string UserId { get; }
        public PlatformModels.GrantSubscriptionDaysRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminSubscriptionsGrantDaysRequest(string subscriptionId, string userId, PlatformModels.GrantSubscriptionDaysRequest body)
        {
            SubscriptionId = subscriptionId;
            UserId = userId;
            Body = body;
        }
    }

    // AdminSubscriptionsGetBillingHistoryRequest — Retrieves subscription billing history for a user
    // GET /platform/admin/namespaces/{namespace}/users/{userId}/subscriptions/{subscriptionId}/history
    public class AdminSubscriptionsGetBillingHistoryRequest
    {
        // Required
        public string SubscriptionId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? ExcludeFree { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }

        public AdminSubscriptionsGetBillingHistoryRequest(string subscriptionId, string userId)
        {
            SubscriptionId = subscriptionId;
            UserId = userId;
        }
    }

    // AdminSubscriptionsProcessNotificationRequest — Processes a subscription payment notification webhook
    // POST /platform/admin/namespaces/{namespace}/users/{userId}/subscriptions/{subscriptionId}/notifications
    public class AdminSubscriptionsProcessNotificationRequest
    {
        // Required
        public string SubscriptionId { get; }
        public string UserId { get; }
        public PlatformModels.TradeNotification Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminSubscriptionsProcessNotificationRequest(string subscriptionId, string userId, PlatformModels.TradeNotification body)
        {
            SubscriptionId = subscriptionId;
            UserId = userId;
            Body = body;
        }
    }


    // AdminSubscriptionsResource — admin-scoped subscriptions operations.
    public class AdminSubscriptionsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminSubscriptionsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Queries subscriptions</summary>
        /// <remarks>
        /// <para>Query subscriptions. Other detail info: Returns: paginated subscriptions</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SUBSCRIPTION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>chargeStatus: Subscription charge status filter.</description></item>
        /// <item><description>itemId: Item identifier filter.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sku: Item SKU filter.</description></item>
        /// <item><description>status: Subscription status filter.</description></item>
        /// <item><description>subscribedBy: Filter by who initiated the subscription.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // ListAll — Queries subscriptions
        // GET /platform/admin/namespaces/{namespace}/subscriptions
        public async Task<PlatformModels.SubscriptionPagingSlicedResult> ListAllAsync(
            AdminSubscriptionsListAllRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/subscriptions")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("chargeStatus", req.ChargeStatus)
                .WithQueryParamOptional("itemId", req.ItemId)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sku", req.Sku)
                .WithQueryParamOptional("status", req.Status)
                .WithQueryParamOptional("subscribedBy", req.SubscribedBy)
                .WithQueryParamOptional("userId", req.UserId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.SubscriptionPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Triggers a recurring charge for a subscription</summary>
        /// <remarks>
        /// <para>[TEST FACILITY ONLY] Forbidden in live environment. Recurring charge subscription, it will trigger recurring charge if the USER subscription status is ACTIVE, nextBillingDate is before now and no fail recurring charge within X(default 12) hours. Other detail info: Returns: recurring charge result</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SUBSCRIPTION [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>subscriptionId: Subscription identifier to charge.</description></item>
        /// </list>
        /// </remarks>
        // ChargeRecurring — Triggers a recurring charge for a subscription
        // PUT /platform/admin/namespaces/{namespace}/subscriptions/{subscriptionId}/recurring
        public async Task<PlatformModels.RecurringChargeResult> ChargeRecurringAsync(
            AdminSubscriptionsChargeRecurringRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/subscriptions/{subscriptionId}/recurring")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("subscriptionId", req.SubscriptionId)
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.RecurringChargeResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Queries subscriptions for a user</summary>
        /// <remarks>
        /// <para>Query user subscriptions. Other detail info: Returns: paginated subscription</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:SUBSCRIPTION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>chargeStatus: Filter by subscription charge status.</description></item>
        /// <item><description>itemId: Filter by item identifier.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sku: Filter by SKU.</description></item>
        /// <item><description>status: Filter by subscription status.</description></item>
        /// <item><description>subscribedBy: Filters results by the subscription initiation method.</description></item>
        /// </list>
        /// </remarks>
        // List — Queries subscriptions for a user
        // GET /platform/admin/namespaces/{namespace}/users/{userId}/subscriptions
        public async Task<PlatformModels.SubscriptionPagingSlicedResult> ListAsync(
            AdminSubscriptionsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/subscriptions")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("chargeStatus", req.ChargeStatus)
                .WithQueryParamOptional("itemId", req.ItemId)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sku", req.Sku)
                .WithQueryParamOptional("status", req.Status)
                .WithQueryParamOptional("subscribedBy", req.SubscribedBy)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.SubscriptionPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves subscription activity for a user</summary>
        /// <remarks>
        /// <para>Get user subscription activity. Other detail info: Returns: paginated subscription activity</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:SUBSCRIPTION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>excludeSystem: Exclude system-generated activities from results.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>subscriptionId: Filter by subscription identifier.</description></item>
        /// </list>
        /// </remarks>
        // ListActivities — Retrieves subscription activity for a user
        // GET /platform/admin/namespaces/{namespace}/users/{userId}/subscriptions/activities
        public async Task<PlatformModels.SubscriptionActivityPagingSlicedResult> ListActivitiesAsync(
            AdminSubscriptionsListActivitiesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/subscriptions/activities")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("excludeSystem", req.ExcludeSystem?.ToString().ToLower())
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("subscriptionId", req.SubscriptionId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.SubscriptionActivityPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Subscribes a user for free via a platform</summary>
        /// <remarks>
        /// <para>Free subscribe by platform, can used by other justice service to redeem/reward the subscription. Other detail info: Returns: result subscription</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:SUBSCRIPTION [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Create — Subscribes a user for free via a platform
        // POST /platform/admin/namespaces/{namespace}/users/{userId}/subscriptions/platformSubscribe
        public async Task<PlatformModels.SubscriptionInfo> CreateAsync(
            AdminSubscriptionsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/subscriptions/platformSubscribe")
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

            return JsonConvert.DeserializeObject<PlatformModels.SubscriptionInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Checks if a user can subscribe to an item</summary>
        /// <remarks>
        /// <para>Check user subscription subscribable by itemId, ACTIVE USER subscription can't do subscribe again. Other detail info: Returns: subscribable info</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:SUBSCRIPTION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>itemId: Item identifier to check subscribability for.</description></item>
        /// </list>
        /// </remarks>
        // CheckSubscribableItem — Checks if a user can subscribe to an item
        // GET /platform/admin/namespaces/{namespace}/users/{userId}/subscriptions/subscribable/byItemId
        public async Task<PlatformModels.Subscribable> CheckSubscribableItemAsync(
            AdminSubscriptionsCheckSubscribableItemRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/subscriptions/subscribable/byItemId")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParam("itemId", req.ItemId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.Subscribable>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a user subscription</summary>
        /// <remarks>
        /// <para>Get user subscription. Other detail info: Returns: subscription</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:SUBSCRIPTION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>subscriptionId: Subscription identifier to retrieve.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a user subscription
        // GET /platform/admin/namespaces/{namespace}/users/{userId}/subscriptions/{subscriptionId}
        public async Task<PlatformModels.SubscriptionInfo> GetAsync(
            AdminSubscriptionsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/subscriptions/{subscriptionId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("subscriptionId", req.SubscriptionId)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.SubscriptionInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a user subscription</summary>
        /// <remarks>
        /// <para>&amp;lt;b&amp;gt;[TEST FACILITY ONLY] Forbidden in live environment. &amp;lt;/b&amp;gt; Delete user subscription.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:SUBSCRIPTION [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>subscriptionId: Subscription identifier to delete.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a user subscription
        // DELETE /platform/admin/namespaces/{namespace}/users/{userId}/subscriptions/{subscriptionId}
        public async Task DeleteAsync(
            AdminSubscriptionsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/subscriptions/{subscriptionId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("subscriptionId", req.SubscriptionId)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Cancels a user subscription</summary>
        /// <remarks>
        /// <para>Cancels an active subscription. Cancel at least one day before the billing period ends to avoid charges. When immediate is true, the subscription ends immediately; otherwise it continues until the end of the billing cycle. When force is true, the service ignores recurring charging errors.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:SUBSCRIPTION [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>subscriptionId: Subscription identifier to cancel.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>force: If true, ignores errors during recurring charging.</description></item>
        /// </list>
        /// </remarks>
        // Cancel — Cancels a user subscription
        // PUT /platform/admin/namespaces/{namespace}/users/{userId}/subscriptions/{subscriptionId}/cancel
        public async Task<PlatformModels.SubscriptionInfo> CancelAsync(
            AdminSubscriptionsCancelRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/subscriptions/{subscriptionId}/cancel")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("subscriptionId", req.SubscriptionId)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("force", req.Force?.ToString().ToLower())
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.SubscriptionInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Grants additional days to a subscription</summary>
        /// <remarks>
        /// <para>Grant days to a subscription, if grantDays is positive, it will add free days and push the next billing date by the amount of day. if the grantDays is negative or zero, it only apply to active/cancelled subscription, remove days will decrease current period end, and move the next billing date closer. Other detail info: Returns: updated subscription</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:SUBSCRIPTION [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>subscriptionId: Subscription identifier to grant days to.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GrantDays — Grants additional days to a subscription
        // PUT /platform/admin/namespaces/{namespace}/users/{userId}/subscriptions/{subscriptionId}/grant
        public async Task<PlatformModels.SubscriptionInfo> GrantDaysAsync(
            AdminSubscriptionsGrantDaysRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/subscriptions/{subscriptionId}/grant")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("subscriptionId", req.SubscriptionId)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.SubscriptionInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves subscription billing history for a user</summary>
        /// <remarks>
        /// <para>Get user subscription billing histories. Other detail info: Returns: paginated subscription billing history</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:SUBSCRIPTION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>subscriptionId: Subscription identifier to retrieve billing history for.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>excludeFree: Exclude free billing records from results.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // GetBillingHistory — Retrieves subscription billing history for a user
        // GET /platform/admin/namespaces/{namespace}/users/{userId}/subscriptions/{subscriptionId}/history
        public async Task<PlatformModels.BillingHistoryPagingSlicedResult> GetBillingHistoryAsync(
            AdminSubscriptionsGetBillingHistoryRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/subscriptions/{subscriptionId}/history")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("subscriptionId", req.SubscriptionId)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("excludeFree", req.ExcludeFree?.ToString().ToLower())
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.BillingHistoryPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Processes a subscription payment notification webhook</summary>
        /// <remarks>
        /// <para>[SERVICE COMMUNICATION ONLY] Receives subscription payment notification webhooks from the justice payment service. Intended for internal service communication only.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:SUBSCRIPTION [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>subscriptionId: Subscription identifier associated with the notification.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // ProcessNotification — Processes a subscription payment notification webhook
        // POST /platform/admin/namespaces/{namespace}/users/{userId}/subscriptions/{subscriptionId}/notifications
        public async Task ProcessNotificationAsync(
            AdminSubscriptionsProcessNotificationRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/subscriptions/{subscriptionId}/notifications")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("subscriptionId", req.SubscriptionId)
                .WithPathParam("userId", req.UserId)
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