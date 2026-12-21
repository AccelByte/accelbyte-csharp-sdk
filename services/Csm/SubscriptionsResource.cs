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
using CsmModels = AccelByte.SDK.Services.Csm.Models;

namespace AccelByte.SDK.Services.Csm
{





    // AdminSubscriptionsListSubscribersRequest — Get list of app notification subscribers (v5)
    // GET /csm/v5/admin/namespaces/{namespace}/apps/{app}/subscriptions
    public class AdminSubscriptionsListSubscribersRequest
    {
        // Required
        public string App { get; }
        public string NotificationType { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminSubscriptionsListSubscribersRequest(string app, string notificationType)
        {
            App = app;
            NotificationType = notificationType;
        }
    }

    // AdminSubscriptionsUpdateRequest — Bulk update of users subscribed to an app's notifications (v5)
    // PUT /csm/v5/admin/namespaces/{namespace}/apps/{app}/subscriptions
    public class AdminSubscriptionsUpdateRequest
    {
        // Required
        public string App { get; }
        public CsmModels.ApimodelBulkSubscribeV5Request Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminSubscriptionsUpdateRequest(string app, CsmModels.ApimodelBulkSubscribeV5Request body)
        {
            App = app;
            Body = body;
        }
    }

    // AdminSubscriptionsAddRequest — Subscribe user(s) to an app notification (v5)
    // POST /csm/v5/admin/namespaces/{namespace}/apps/{app}/subscriptions
    public class AdminSubscriptionsAddRequest
    {
        // Required
        public string App { get; }
        public CsmModels.ApimodelSubscribeNotificationV5Request Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminSubscriptionsAddRequest(string app, CsmModels.ApimodelSubscribeNotificationV5Request body)
        {
            App = app;
            Body = body;
        }
    }

    // AdminSubscriptionsDeleteRequest — Remove a user from the notification subscription by user ID or email address (v5)
    // DELETE /csm/v5/admin/namespaces/{namespace}/apps/{app}/subscriptions
    public class AdminSubscriptionsDeleteRequest
    {
        // Required
        public string App { get; }

        // Optional
        public string Namespace { get; set; }
        public string EmailAddress { get; set; }
        public string UserId { get; set; }

        public AdminSubscriptionsDeleteRequest(string app)
        {
            App = app;
        }
    }

    // AdminSubscriptionsGetMyRequest — Get the caller's subscription status for the app (v5)
    // GET /csm/v5/admin/namespaces/{namespace}/apps/{app}/subscriptions/me
    public class AdminSubscriptionsGetMyRequest
    {
        // Required
        public string App { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminSubscriptionsGetMyRequest(string app)
        {
            App = app;
        }
    }

    // AdminSubscriptionsAddMyRequest — Subscribe the caller to an app notification (v5)
    // POST /csm/v5/admin/namespaces/{namespace}/apps/{app}/subscriptions/me
    public class AdminSubscriptionsAddMyRequest
    {
        // Required
        public string App { get; }
        public CsmModels.ApimodelSelfSubscribeNotificationV5Request Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminSubscriptionsAddMyRequest(string app, CsmModels.ApimodelSelfSubscribeNotificationV5Request body)
        {
            App = app;
            Body = body;
        }
    }

    // AdminSubscriptionsRemoveMyRequest — Unsubscribe the caller from all notifications for the app (v5)
    // DELETE /csm/v5/admin/namespaces/{namespace}/apps/{app}/subscriptions/me
    public class AdminSubscriptionsRemoveMyRequest
    {
        // Required
        public string App { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminSubscriptionsRemoveMyRequest(string app)
        {
            App = app;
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

        /// <summary>Get list of app notification subscribers (v5)</summary>
        /// <remarks>
        /// <para>Required permission : &amp;lt;code&amp;gt;ADMIN:NAMESPACE:{namespace}:EXTEND:APP:ALERT:SUBSCRIPTION [READ]&amp;lt;/code&amp;gt;</para>
        /// <para>Query param &amp;#39;notificationType&amp;#39; accepts: all, app-down, critical-vulnerability.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>notificationType: Notification Type (all, app-down, critical-vulnerability)</description></item>
        /// </list>
        /// </remarks>
        // ListSubscribers — Get list of app notification subscribers (v5)
        // GET /csm/v5/admin/namespaces/{namespace}/apps/{app}/subscriptions
        public async Task<CsmModels.ApimodelGetNotificationSubscriberListV5Response> ListSubscribersAsync(
            AdminSubscriptionsListSubscribersRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/csm/v5/admin/namespaces/{namespace}/apps/{app}/subscriptions")
                .WithPathParam("app", req.App)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("notificationType", req.NotificationType)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelGetNotificationSubscriberListV5Response>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Bulk update of users subscribed to an app's notifications (v5)</summary>
        /// <remarks>
        /// <para>Required permission : &amp;lt;code&amp;gt;ADMIN:NAMESPACE:{namespace}:EXTEND:APP:ALERT:SUBSCRIPTION [UPDATE]&amp;lt;/code&amp;gt;</para>
        /// <para>Bulk update — each subscriber&amp;#39;s notificationType map keys the change: true=subscribe, false=unsubscribe.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Bulk update of users subscribed to an app's notifications (v5)
        // PUT /csm/v5/admin/namespaces/{namespace}/apps/{app}/subscriptions
        public async Task<CsmModels.ApimodelBulkSaveNotificationSubscriptionV5Response> UpdateAsync(
            AdminSubscriptionsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/csm/v5/admin/namespaces/{namespace}/apps/{app}/subscriptions")
                .WithPathParam("app", req.App)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelBulkSaveNotificationSubscriptionV5Response>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Subscribe user(s) to an app notification (v5)</summary>
        /// <remarks>
        /// <para>Required permission : &amp;lt;code&amp;gt;ADMIN:NAMESPACE:{namespace}:EXTEND:APP:ALERT:SUBSCRIPTION [CREATE]&amp;lt;/code&amp;gt;</para>
        /// <para>Subscribe user(s) to an app notification. Each subscriber must</para>
        /// <para>provide exactly one of userId or emailAddress. Supported</para>
        /// <para>notificationType values: all, app-down, critical-vulnerability.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Add — Subscribe user(s) to an app notification (v5)
        // POST /csm/v5/admin/namespaces/{namespace}/apps/{app}/subscriptions
        public async Task<CsmModels.ApimodelSubscribeNotificationV5Response> AddAsync(
            AdminSubscriptionsAddRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/csm/v5/admin/namespaces/{namespace}/apps/{app}/subscriptions")
                .WithPathParam("app", req.App)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelSubscribeNotificationV5Response>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Remove a user from the notification subscription by user ID or email address (v5)</summary>
        /// <remarks>
        /// <para>Required permission : &amp;lt;code&amp;gt;ADMIN:NAMESPACE:{namespace}:EXTEND:APP:ALERT:SUBSCRIPTION [DELETE]&amp;lt;/code&amp;gt;</para>
        /// <para>Remove a user from the notification subscription using either user ID</para>
        /// <para>or email address. Only one of them should be provided.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>emailAddress: Email Address</description></item>
        /// <item><description>userId: User ID</description></item>
        /// </list>
        /// </remarks>
        // Delete — Remove a user from the notification subscription by user ID or email address (v5)
        // DELETE /csm/v5/admin/namespaces/{namespace}/apps/{app}/subscriptions
        public async Task DeleteAsync(
            AdminSubscriptionsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/csm/v5/admin/namespaces/{namespace}/apps/{app}/subscriptions")
                .WithPathParam("app", req.App)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("emailAddress", req.EmailAddress)
                .WithQueryParamOptional("userId", req.UserId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Get the caller's subscription status for the app (v5)</summary>
        /// <remarks>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:EXTEND:APP:ALERT:SELF:SUBSCRIPTION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetMy — Get the caller's subscription status for the app (v5)
        // GET /csm/v5/admin/namespaces/{namespace}/apps/{app}/subscriptions/me
        public async Task<CsmModels.ApimodelGetNotificationSubscriberStatusV5Response> GetMyAsync(
            AdminSubscriptionsGetMyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/csm/v5/admin/namespaces/{namespace}/apps/{app}/subscriptions/me")
                .WithPathParam("app", req.App)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelGetNotificationSubscriberStatusV5Response>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Subscribe the caller to an app notification (v5)</summary>
        /// <remarks>
        /// <para>Required permission : &amp;lt;code&amp;gt;ADMIN:NAMESPACE:{namespace}:EXTEND:APP:ALERT:SELF:SUBSCRIPTION [CREATE]&amp;lt;/code&amp;gt;</para>
        /// <para>Supported notificationType values: all, app-down, critical-vulnerability.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // AddMy — Subscribe the caller to an app notification (v5)
        // POST /csm/v5/admin/namespaces/{namespace}/apps/{app}/subscriptions/me
        public async Task AddMyAsync(
            AdminSubscriptionsAddMyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/csm/v5/admin/namespaces/{namespace}/apps/{app}/subscriptions/me")
                .WithPathParam("app", req.App)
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

        /// <summary>Unsubscribe the caller from all notifications for the app (v5)</summary>
        /// <remarks>
        /// <para>Required permission : &amp;lt;code&amp;gt;ADMIN:NAMESPACE:{namespace}:EXTEND:APP:ALERT:SELF:SUBSCRIPTION [DELETE]&amp;lt;/code&amp;gt;</para>
        /// <para>Removes all notification-type rows for the caller on this app.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // RemoveMy — Unsubscribe the caller from all notifications for the app (v5)
        // DELETE /csm/v5/admin/namespaces/{namespace}/apps/{app}/subscriptions/me
        public async Task RemoveMyAsync(
            AdminSubscriptionsRemoveMyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/csm/v5/admin/namespaces/{namespace}/apps/{app}/subscriptions/me")
                .WithPathParam("app", req.App)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

    }
}