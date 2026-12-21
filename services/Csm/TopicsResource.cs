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





    // AdminTopicsSubscribeRequest — Subscribes the app to the specified async messaging topics
    // POST /csm/v2/admin/namespaces/{namespace}/apps/{app}/asyncmessaging/topics/subscriptions
    public class AdminTopicsSubscribeRequest
    {
        // Required
        public string App { get; }
        public CsmModels.ApimodelCreateSubscriptionRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTopicsSubscribeRequest(string app, CsmModels.ApimodelCreateSubscriptionRequest body)
        {
            App = app;
            Body = body;
        }
    }

    // AdminTopicsUnsubscribeRequest — Unsubscribes the app from an async messaging topic
    // DELETE /csm/v2/admin/namespaces/{namespace}/apps/{app}/asyncmessaging/topics/{topicName}/subscriptions
    public class AdminTopicsUnsubscribeRequest
    {
        // Required
        public string App { get; }
        public string TopicName { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTopicsUnsubscribeRequest(string app, string topicName)
        {
            App = app;
            TopicName = topicName;
        }
    }

    // AdminTopicsListRequest — Lists async messaging topics
    // GET /csm/v2/admin/namespaces/{namespace}/asyncmessaging/topics
    public class AdminTopicsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string FuzzyTopicName { get; set; }
        public string IsSubscribedByAppName { get; set; }
        public string IsUnsubscribedByAppName { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminTopicsListRequest()
        {
        }
    }

    // AdminTopicsCreateRequest — Creates an async messaging topic
    // POST /csm/v2/admin/namespaces/{namespace}/asyncmessaging/topics
    public class AdminTopicsCreateRequest
    {
        // Required
        public CsmModels.ApimodelCreateTopicRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTopicsCreateRequest(CsmModels.ApimodelCreateTopicRequest body)
        {
            Body = body;
        }
    }

    // AdminTopicsDeleteRequest — Deletes an async messaging topic
    // DELETE /csm/v2/admin/namespaces/{namespace}/asyncmessaging/topics/{topicName}
    public class AdminTopicsDeleteRequest
    {
        // Required
        public string TopicName { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTopicsDeleteRequest(string topicName)
        {
            TopicName = topicName;
        }
    }


    // AdminTopicsResource — admin-scoped topics operations.
    public class AdminTopicsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminTopicsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Subscribes the app to the specified async messaging topics</summary>
        /// <remarks>
        /// <para>Required permission : `ADMIN:NAMESPACE:{namespace}:EXTEND:ASYNCMESSAGING:SUBSCRIPTIONS [CREATE]`</para>
        /// <para>Subscribe App queue to given Topic name list inside a game namespace.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Subscribe — Subscribes the app to the specified async messaging topics
        // POST /csm/v2/admin/namespaces/{namespace}/apps/{app}/asyncmessaging/topics/subscriptions
        public async Task<CsmModels.ApimodelCreateSubscriptionResponse> SubscribeAsync(
            AdminTopicsSubscribeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/csm/v2/admin/namespaces/{namespace}/apps/{app}/asyncmessaging/topics/subscriptions")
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

            return JsonConvert.DeserializeObject<CsmModels.ApimodelCreateSubscriptionResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Unsubscribes the app from an async messaging topic</summary>
        /// <remarks>
        /// <para>Required permission : `ADMIN:NAMESPACE:{namespace}:EXTEND:ASYNCMESSAGING:SUBSCRIPTIONS [DELETE]`</para>
        /// <para>Unsubscribe App queue from a topic by Topic Name.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>topicName: Name of the topic to unsubscribe from.</description></item>
        /// </list>
        /// </remarks>
        // Unsubscribe — Unsubscribes the app from an async messaging topic
        // DELETE /csm/v2/admin/namespaces/{namespace}/apps/{app}/asyncmessaging/topics/{topicName}/subscriptions
        public async Task<CsmModels.ApimodelTopicSubscription> UnsubscribeAsync(
            AdminTopicsUnsubscribeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/csm/v2/admin/namespaces/{namespace}/apps/{app}/asyncmessaging/topics/{topicName}/subscriptions")
                .WithPathParam("app", req.App)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("topicName", req.TopicName)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelTopicSubscription>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists async messaging topics</summary>
        /// <remarks>
        /// <para>Lists all async messaging topics in the game namespace. Supports offset/limit pagination.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:EXTEND:ASYNCMESSAGING:TOPICS [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>fuzzyTopicName: Fuzzy search for topic name</description></item>
        /// <item><description>isSubscribedByAppName: Filter to get only topics subscribed by given app name</description></item>
        /// <item><description>isUnsubscribedByAppName: Filter to get only topics unsubscribed by given app name</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // List — Lists async messaging topics
        // GET /csm/v2/admin/namespaces/{namespace}/asyncmessaging/topics
        public async Task<CsmModels.ApimodelListTopicsResponse> ListAsync(
            AdminTopicsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/csm/v2/admin/namespaces/{namespace}/asyncmessaging/topics")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("fuzzyTopicName", req.FuzzyTopicName)
                .WithQueryParamOptional("isSubscribedByAppName", req.IsSubscribedByAppName)
                .WithQueryParamOptional("isUnsubscribedByAppName", req.IsUnsubscribedByAppName)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelListTopicsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates an async messaging topic</summary>
        /// <remarks>
        /// <para>Required permission : `ADMIN:NAMESPACE:{namespace}:EXTEND:ASYNCMESSAGING:TOPICS [CREATE]`</para>
        /// <para>Create New Async Messaging Topic, the topic name is unique inside a game namespace.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates an async messaging topic
        // POST /csm/v2/admin/namespaces/{namespace}/asyncmessaging/topics
        public async Task<CsmModels.ApimodelTopicResponse> CreateAsync(
            AdminTopicsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/csm/v2/admin/namespaces/{namespace}/asyncmessaging/topics")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelTopicResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes an async messaging topic</summary>
        /// <remarks>
        /// <para>Required permission : `ADMIN:NAMESPACE:{namespace}:EXTEND:ASYNCMESSAGING:TOPICS [DELETE]`</para>
        /// <para>Delete Async Messaging Topic inside a game namespace given its topic name.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>topicName: Name of the topic to delete.</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes an async messaging topic
        // DELETE /csm/v2/admin/namespaces/{namespace}/asyncmessaging/topics/{topicName}
        public async Task<CsmModels.ApimodelTopicResponse> DeleteAsync(
            AdminTopicsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/csm/v2/admin/namespaces/{namespace}/asyncmessaging/topics/{topicName}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("topicName", req.TopicName)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelTopicResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}