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
using LobbyModels = AccelByte.SDK.Services.Lobby.Models;

namespace AccelByte.SDK.Services.Lobby
{




    // NotificationsListMyRequest — Lists notifications for the current user
    // GET /notification/namespaces/{namespace}/me
    public class NotificationsListMyRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? EndTime { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public long? StartTime { get; set; }

        public NotificationsListMyRequest()
        {
        }
    }

    // NotificationsListMyOfflineRequest — Lists offline notifications for the current user
    // GET /notification/namespaces/{namespace}/notification/offline/me
    public class NotificationsListMyOfflineRequest
    {
        // Optional
        public string Namespace { get; set; }

        public NotificationsListMyOfflineRequest()
        {
        }
    }

    // NotificationsListTopicsRequest — Lists notification topics in the namespace
    // GET /notification/namespaces/{namespace}/topics
    public class NotificationsListTopicsRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string After { get; set; }
        public string Before { get; set; }
        public long? Limit { get; set; }

        public NotificationsListTopicsRequest()
        {
        }
    }

    // NotificationsCreateTopicRequest — Creates a new notification topic
    // POST /notification/namespaces/{namespace}/topics
    public class NotificationsCreateTopicRequest
    {
        // Required
        public LobbyModels.ModelCreateTopicRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public NotificationsCreateTopicRequest(LobbyModels.ModelCreateTopicRequest body)
        {
            Body = body;
        }
    }

    // NotificationsGetTopicRequest — Retrieves information about a notification topic
    // GET /notification/namespaces/{namespace}/topics/{topic}
    public class NotificationsGetTopicRequest
    {
        // Required
        public string Topic { get; }

        // Optional
        public string Namespace { get; set; }

        public NotificationsGetTopicRequest(string topic)
        {
            Topic = topic;
        }
    }

    // NotificationsUpdateTopicRequest — Updates information for a notification topic
    // PUT /notification/namespaces/{namespace}/topics/{topic}
    public class NotificationsUpdateTopicRequest
    {
        // Required
        public string Topic { get; }
        public LobbyModels.ModelUpdateTopicRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public NotificationsUpdateTopicRequest(string topic, LobbyModels.ModelUpdateTopicRequest body)
        {
            Topic = topic;
            Body = body;
        }
    }

    // NotificationsDeleteTopicRequest — Deletes a notification topic
    // DELETE /notification/namespaces/{namespace}/topics/{topic}
    public class NotificationsDeleteTopicRequest
    {
        // Required
        public string Topic { get; }

        // Optional
        public string Namespace { get; set; }

        public NotificationsDeleteTopicRequest(string topic)
        {
            Topic = topic;
        }
    }

    // NotificationsSendRequest — Sends a freeform notification to a user
    // POST /notification/namespaces/{namespace}/users/{userId}/freeform
    public class NotificationsSendRequest
    {
        // Required
        public string UserId { get; }
        public LobbyModels.ModelFreeFormNotificationRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public NotificationsSendRequest(string userId, LobbyModels.ModelFreeFormNotificationRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // NotificationsSendTemplatedRequest — Sends a templated notification to a user
    // POST /notification/namespaces/{namespace}/users/{userId}/templated
    public class NotificationsSendTemplatedRequest
    {
        // Required
        public string UserId { get; }
        public LobbyModels.ModelNotificationWithTemplateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public NotificationsSendTemplatedRequest(string userId, LobbyModels.ModelNotificationWithTemplateRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }


    // NotificationsResource — public-scoped notifications operations.
    public class NotificationsResource
    {
        private readonly IAccelByteInstance _sdk;

        public NotificationsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists notifications for the current user</summary>
        /// <remarks>
        /// <para>Lists notifications in the current user's namespace. Use the `startTime` and `endTime` query parameters to filter by time range; both accept the `sequenceID` value (epoch timestamp) from a previous notification result. Supports offset/limit pagination via the `limit` and `offset` query parameters.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:TOPIC [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>endTime: Filter data until a certain end time (sequenceID) value in the notification</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>startTime: Filter data starting from a certain start time (sequenceID) value in the notification</description></item>
        /// </list>
        /// </remarks>
        // ListMy — Lists notifications for the current user
        // GET /notification/namespaces/{namespace}/me
        public async Task<LobbyModels.ModelNotificationResponse> ListMyAsync(
            NotificationsListMyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/notification/namespaces/{namespace}/me")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("endTime", req.EndTime?.ToString())
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("startTime", req.StartTime?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LobbyModels.ModelNotificationResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists offline notifications for the current user</summary>
        /// <remarks>
        /// <para>Get list of user's offline notifications in a namespace.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ListMyOffline — Lists offline notifications for the current user
        // GET /notification/namespaces/{namespace}/notification/offline/me
        public async Task<LobbyModels.ModelNotificationsResponse> ListMyOfflineAsync(
            NotificationsListMyOfflineRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/notification/namespaces/{namespace}/notification/offline/me")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LobbyModels.ModelNotificationsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists notification topics in the namespace</summary>
        /// <remarks>
        /// <para>Get topic by namespace.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:TOPIC [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>after: Cursor for forward pagination</description></item>
        /// <item><description>before: Cursor for backward pagination</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// </list>
        /// </remarks>
        // ListTopics — Lists notification topics in the namespace
        // GET /notification/namespaces/{namespace}/topics
        public async Task<LobbyModels.ModelTopicByNamespacesResponse> ListTopicsAsync(
            NotificationsListTopicsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/notification/namespaces/{namespace}/topics")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("after", req.After)
                .WithQueryParamOptional("before", req.Before)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LobbyModels.ModelTopicByNamespacesResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a new notification topic</summary>
        /// <remarks>
        /// <para>Creates a new notification topic. Topic names must consist of uppercase letters and underscores only (e.g., `TOPIC_TEST`). Creating a duplicate topic name is not allowed.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:TOPIC [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // CreateTopic — Creates a new notification topic
        // POST /notification/namespaces/{namespace}/topics
        public async Task CreateTopicAsync(
            NotificationsCreateTopicRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/notification/namespaces/{namespace}/topics")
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

        /// <summary>Retrieves information about a notification topic</summary>
        /// <remarks>
        /// <para>Get topic information by topic name.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:TOPIC [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>topic: Topic name</description></item>
        /// </list>
        /// </remarks>
        // GetTopic — Retrieves information about a notification topic
        // GET /notification/namespaces/{namespace}/topics/{topic}
        public async Task<LobbyModels.ModelNotificationTopicResponse> GetTopicAsync(
            NotificationsGetTopicRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/notification/namespaces/{namespace}/topics/{topic}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("topic", req.Topic)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LobbyModels.ModelNotificationTopicResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates information for a notification topic</summary>
        /// <remarks>
        /// <para>Updates information for the specified notification topic. Topic names must consist of uppercase letters and underscores only.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:TOPIC [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>topic: Topic name</description></item>
        /// </list>
        /// </remarks>
        // UpdateTopic — Updates information for a notification topic
        // PUT /notification/namespaces/{namespace}/topics/{topic}
        public async Task UpdateTopicAsync(
            NotificationsUpdateTopicRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/notification/namespaces/{namespace}/topics/{topic}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("topic", req.Topic)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Deletes a notification topic</summary>
        /// <remarks>
        /// <para>Deletes the specified notification topic. Topic names must consist of uppercase letters and underscores only.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:TOPIC [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>topic: Topic name</description></item>
        /// </list>
        /// </remarks>
        // DeleteTopic — Deletes a notification topic
        // DELETE /notification/namespaces/{namespace}/topics/{topic}
        public async Task DeleteTopicAsync(
            NotificationsDeleteTopicRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/notification/namespaces/{namespace}/topics/{topic}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("topic", req.Topic)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Sends a freeform notification to a user</summary>
        /// <remarks>
        /// <para>Sends notification to a user.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:NOTIFICATION [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Send — Sends a freeform notification to a user
        // POST /notification/namespaces/{namespace}/users/{userId}/freeform
        public async Task SendAsync(
            NotificationsSendRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/notification/namespaces/{namespace}/users/{userId}/freeform")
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

        /// <summary>Sends a templated notification to a user</summary>
        /// <remarks>
        /// <para>Sends a notification to a user using a predefined template. Specify the template slug and language in the request. Use the context map to provide values for each template variable. Publish the template before use.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:NOTIFICATION [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // SendTemplated — Sends a templated notification to a user
        // POST /notification/namespaces/{namespace}/users/{userId}/templated
        public async Task SendTemplatedAsync(
            NotificationsSendTemplatedRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/notification/namespaces/{namespace}/users/{userId}/templated")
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

    }

    // AdminNotificationsBulkSendRequest — Sends a freeform notification to a list of users
    // POST /lobby/v1/admin/notification/namespaces/{namespace}/bulkUsers/freeform/notify
    public class AdminNotificationsBulkSendRequest
    {
        // Required
        public LobbyModels.ModelBulkUsersFreeFormNotificationRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminNotificationsBulkSendRequest(LobbyModels.ModelBulkUsersFreeFormNotificationRequest body)
        {
            Body = body;
        }
    }

    // AdminNotificationsSendActiveRequest — Sends a freeform notification to all connected users
    // POST /lobby/v1/admin/notification/namespaces/{namespace}/freeform/notify
    public class AdminNotificationsSendActiveRequest
    {
        // Required
        public LobbyModels.ModelFreeFormNotificationRequestV1 Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminNotificationsSendActiveRequest(LobbyModels.ModelFreeFormNotificationRequestV1 body)
        {
            Body = body;
        }
    }

    // AdminNotificationsListTemplatesRequest — Lists all notification templates in the namespace
    // GET /lobby/v1/admin/notification/namespaces/{namespace}/templates
    public class AdminNotificationsListTemplatesRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminNotificationsListTemplatesRequest()
        {
        }
    }

    // AdminNotificationsCreateTemplateRequest — Creates a new notification template
    // POST /lobby/v1/admin/notification/namespaces/{namespace}/templates
    public class AdminNotificationsCreateTemplateRequest
    {
        // Required
        public LobbyModels.ModelCreateTemplateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminNotificationsCreateTemplateRequest(LobbyModels.ModelCreateTemplateRequest body)
        {
            Body = body;
        }
    }

    // AdminNotificationsSendActiveTemplatedRequest — Sends a templated notification to all connected users
    // POST /lobby/v1/admin/notification/namespaces/{namespace}/templates/notify
    public class AdminNotificationsSendActiveTemplatedRequest
    {
        // Required
        public LobbyModels.ModelNotificationWithTemplateRequestV1 Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminNotificationsSendActiveTemplatedRequest(LobbyModels.ModelNotificationWithTemplateRequestV1 body)
        {
            Body = body;
        }
    }

    // AdminNotificationsListTemplateLocalizationsRequest — Lists all localisations for a notification template
    // GET /lobby/v1/admin/notification/namespaces/{namespace}/templates/{templateSlug}
    public class AdminNotificationsListTemplateLocalizationsRequest
    {
        // Required
        public string TemplateSlug { get; }

        // Optional
        public string Namespace { get; set; }
        public string After { get; set; }
        public string Before { get; set; }
        public long? Limit { get; set; }

        public AdminNotificationsListTemplateLocalizationsRequest(string templateSlug)
        {
            TemplateSlug = templateSlug;
        }
    }

    // AdminNotificationsDeleteTemplateRequest — Deletes a notification template and all its localisations
    // DELETE /lobby/v1/admin/notification/namespaces/{namespace}/templates/{templateSlug}
    public class AdminNotificationsDeleteTemplateRequest
    {
        // Required
        public string TemplateSlug { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminNotificationsDeleteTemplateRequest(string templateSlug)
        {
            TemplateSlug = templateSlug;
        }
    }

    // AdminNotificationsGetTemplateLocalizationRequest — Retrieves a notification template localisation
    // GET /lobby/v1/admin/notification/namespaces/{namespace}/templates/{templateSlug}/languages/{templateLanguage}
    public class AdminNotificationsGetTemplateLocalizationRequest
    {
        // Required
        public string TemplateLanguage { get; }
        public string TemplateSlug { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminNotificationsGetTemplateLocalizationRequest(string templateLanguage, string templateSlug)
        {
            TemplateLanguage = templateLanguage;
            TemplateSlug = templateSlug;
        }
    }

    // AdminNotificationsUpdateTemplateLocalizationRequest — Updates a notification template localisation
    // PUT /lobby/v1/admin/notification/namespaces/{namespace}/templates/{templateSlug}/languages/{templateLanguage}
    public class AdminNotificationsUpdateTemplateLocalizationRequest
    {
        // Required
        public string TemplateLanguage { get; }
        public string TemplateSlug { get; }
        public LobbyModels.ModelUpdateTemplateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminNotificationsUpdateTemplateLocalizationRequest(string templateLanguage, string templateSlug, LobbyModels.ModelUpdateTemplateRequest body)
        {
            TemplateLanguage = templateLanguage;
            TemplateSlug = templateSlug;
            Body = body;
        }
    }

    // AdminNotificationsDeleteTemplateLocalizationRequest — Deletes a notification template localisation
    // DELETE /lobby/v1/admin/notification/namespaces/{namespace}/templates/{templateSlug}/languages/{templateLanguage}
    public class AdminNotificationsDeleteTemplateLocalizationRequest
    {
        // Required
        public string TemplateLanguage { get; }
        public string TemplateSlug { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminNotificationsDeleteTemplateLocalizationRequest(string templateLanguage, string templateSlug)
        {
            TemplateLanguage = templateLanguage;
            TemplateSlug = templateSlug;
        }
    }

    // AdminNotificationsPublishTemplateLocalizationRequest — Publishes a notification template localisation draft
    // POST /lobby/v1/admin/notification/namespaces/{namespace}/templates/{templateSlug}/languages/{templateLanguage}/publish
    public class AdminNotificationsPublishTemplateLocalizationRequest
    {
        // Required
        public string TemplateLanguage { get; }
        public string TemplateSlug { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminNotificationsPublishTemplateLocalizationRequest(string templateLanguage, string templateSlug)
        {
            TemplateLanguage = templateLanguage;
            TemplateSlug = templateSlug;
        }
    }

    // AdminNotificationsListTopicsRequest — Lists notification topics in the namespace
    // GET /lobby/v1/admin/notification/namespaces/{namespace}/topics
    public class AdminNotificationsListTopicsRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string After { get; set; }
        public string Before { get; set; }
        public long? Limit { get; set; }

        public AdminNotificationsListTopicsRequest()
        {
        }
    }

    // AdminNotificationsCreateTopicRequest — Creates a new notification topic
    // POST /lobby/v1/admin/notification/namespaces/{namespace}/topics
    public class AdminNotificationsCreateTopicRequest
    {
        // Required
        public LobbyModels.ModelCreateTopicRequestV1 Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminNotificationsCreateTopicRequest(LobbyModels.ModelCreateTopicRequestV1 body)
        {
            Body = body;
        }
    }

    // AdminNotificationsGetTopicRequest — Retrieves information about a notification topic
    // GET /lobby/v1/admin/notification/namespaces/{namespace}/topics/{topicName}
    public class AdminNotificationsGetTopicRequest
    {
        // Required
        public string TopicName { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminNotificationsGetTopicRequest(string topicName)
        {
            TopicName = topicName;
        }
    }

    // AdminNotificationsUpdateTopicRequest — Updates information for a notification topic
    // PUT /lobby/v1/admin/notification/namespaces/{namespace}/topics/{topicName}
    public class AdminNotificationsUpdateTopicRequest
    {
        // Required
        public string TopicName { get; }
        public LobbyModels.ModelUpdateTopicRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminNotificationsUpdateTopicRequest(string topicName, LobbyModels.ModelUpdateTopicRequest body)
        {
            TopicName = topicName;
            Body = body;
        }
    }

    // AdminNotificationsDeleteTopicRequest — Deletes a notification topic
    // DELETE /lobby/v1/admin/notification/namespaces/{namespace}/topics/{topicName}
    public class AdminNotificationsDeleteTopicRequest
    {
        // Required
        public string TopicName { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminNotificationsDeleteTopicRequest(string topicName)
        {
            TopicName = topicName;
        }
    }

    // AdminNotificationsSendRequest — Sends a freeform notification to a specific user
    // POST /lobby/v1/admin/notification/namespaces/{namespace}/users/{userId}/freeform/notify
    public class AdminNotificationsSendRequest
    {
        // Required
        public string UserId { get; }
        public LobbyModels.ModelFreeFormNotificationRequestV1 Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminNotificationsSendRequest(string userId, LobbyModels.ModelFreeFormNotificationRequestV1 body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminNotificationsSendTemplatedRequest — Sends a templated notification to a specific user
    // POST /lobby/v1/admin/notification/namespaces/{namespace}/users/{userId}/templates/notify
    public class AdminNotificationsSendTemplatedRequest
    {
        // Required
        public string UserId { get; }
        public LobbyModels.ModelNotificationWithTemplateRequestV1 Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminNotificationsSendTemplatedRequest(string userId, LobbyModels.ModelNotificationWithTemplateRequestV1 body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminNotificationsSendConnectedRequest — Sends a freeform notification to a user
    // POST /notification/namespaces/{namespace}/freeform
    public class AdminNotificationsSendConnectedRequest
    {
        // Required
        public LobbyModels.ModelFreeFormNotificationRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminNotificationsSendConnectedRequest(LobbyModels.ModelFreeFormNotificationRequest body)
        {
            Body = body;
        }
    }

    // AdminNotificationsSendConnectedTemplatedRequest — Sends a templated notification to a user
    // POST /notification/namespaces/{namespace}/templated
    public class AdminNotificationsSendConnectedTemplatedRequest
    {
        // Required
        public LobbyModels.ModelNotificationWithTemplateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminNotificationsSendConnectedTemplatedRequest(LobbyModels.ModelNotificationWithTemplateRequest body)
        {
            Body = body;
        }
    }

    // AdminNotificationsUpdateLocalizedTemplateRequest — Updates a notification template draft
    // PUT /notification/namespaces/{namespace}/templates/{templateSlug}/languages/{templateLanguage}
    public class AdminNotificationsUpdateLocalizedTemplateRequest
    {
        // Required
        public string TemplateLanguage { get; }
        public string TemplateSlug { get; }
        public LobbyModels.ModelUpdateTemplateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminNotificationsUpdateLocalizedTemplateRequest(string templateLanguage, string templateSlug, LobbyModels.ModelUpdateTemplateRequest body)
        {
            TemplateLanguage = templateLanguage;
            TemplateSlug = templateSlug;
            Body = body;
        }
    }

    // AdminNotificationsPublishTemplateRequest — Publishes a notification template draft
    // POST /notification/namespaces/{namespace}/templates/{templateSlug}/languages/{templateLanguage}/publish
    public class AdminNotificationsPublishTemplateRequest
    {
        // Required
        public string TemplateLanguage { get; }
        public string TemplateSlug { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminNotificationsPublishTemplateRequest(string templateLanguage, string templateSlug)
        {
            TemplateLanguage = templateLanguage;
            TemplateSlug = templateSlug;
        }
    }


    // AdminNotificationsResource — admin-scoped notifications operations.
    public class AdminNotificationsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminNotificationsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Sends a freeform notification to a list of users</summary>
        /// <remarks>
        /// <para>Sends a freeform notification to a list of users in the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:NOTIFICATION [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkSend — Sends a freeform notification to a list of users
        // POST /lobby/v1/admin/notification/namespaces/{namespace}/bulkUsers/freeform/notify
        public async Task BulkSendAsync(
            AdminNotificationsBulkSendRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/lobby/v1/admin/notification/namespaces/{namespace}/bulkUsers/freeform/notify")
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

        /// <summary>Sends a freeform notification to all connected users</summary>
        /// <remarks>
        /// <para>Sends a freeform notification to all currently connected users in the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:NOTIFICATION [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // SendActive — Sends a freeform notification to all connected users
        // POST /lobby/v1/admin/notification/namespaces/{namespace}/freeform/notify
        public async Task SendActiveAsync(
            AdminNotificationsSendActiveRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/lobby/v1/admin/notification/namespaces/{namespace}/freeform/notify")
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

        /// <summary>Lists all notification templates in the namespace</summary>
        /// <remarks>
        /// <para>Lists all notification templates in the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:NOTIFICATION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ListTemplates — Lists all notification templates in the namespace
        // GET /lobby/v1/admin/notification/namespaces/{namespace}/templates
        public async Task<List<LobbyModels.ModelNotificationTemplateResponse>> ListTemplatesAsync(
            AdminNotificationsListTemplatesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/lobby/v1/admin/notification/namespaces/{namespace}/templates")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<LobbyModels.ModelNotificationTemplateResponse>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a new notification template</summary>
        /// <remarks>
        /// <para>Creates a new notification template. Use `{{key}}` placeholders in the template body for values to substitute when sending. A slug and language uniquely identify each template; creating a duplicate slug/language combination is not allowed.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:NOTIFICATION [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // CreateTemplate — Creates a new notification template
        // POST /lobby/v1/admin/notification/namespaces/{namespace}/templates
        public async Task CreateTemplateAsync(
            AdminNotificationsCreateTemplateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/lobby/v1/admin/notification/namespaces/{namespace}/templates")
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

        /// <summary>Sends a templated notification to all connected users</summary>
        /// <remarks>
        /// <para>Sends a notification to all connected users using a predefined template. Specify the template slug and language in the request. Use the context map to provide values for each template variable defined in the template. Publish the template before use.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:NOTIFICATION [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // SendActiveTemplated — Sends a templated notification to all connected users
        // POST /lobby/v1/admin/notification/namespaces/{namespace}/templates/notify
        public async Task SendActiveTemplatedAsync(
            AdminNotificationsSendActiveTemplatedRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/lobby/v1/admin/notification/namespaces/{namespace}/templates/notify")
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

        /// <summary>Lists all localisations for a notification template</summary>
        /// <remarks>
        /// <para>Lists all language localisations for the specified notification template.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:NOTIFICATION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>templateSlug: Identifier of the notification template to retrieve localisations for.</description></item>
        /// <item><description>after: Cursor for forward pagination</description></item>
        /// <item><description>before: Cursor for backward pagination</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// </list>
        /// </remarks>
        // ListTemplateLocalizations — Lists all localisations for a notification template
        // GET /lobby/v1/admin/notification/namespaces/{namespace}/templates/{templateSlug}
        public async Task<LobbyModels.ModelGetAllNotificationTemplateSlugResp> ListTemplateLocalizationsAsync(
            AdminNotificationsListTemplateLocalizationsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/lobby/v1/admin/notification/namespaces/{namespace}/templates/{templateSlug}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("templateSlug", req.TemplateSlug)
                .WithBearerToken(ct)
                .WithQueryParamOptional("after", req.After)
                .WithQueryParamOptional("before", req.Before)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LobbyModels.ModelGetAllNotificationTemplateSlugResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a notification template and all its localisations</summary>
        /// <remarks>
        /// <para>Deletes the specified notification template and all associated language localisations.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:NOTIFICATION [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>templateSlug: Identifier of the notification template to delete.</description></item>
        /// </list>
        /// </remarks>
        // DeleteTemplate — Deletes a notification template and all its localisations
        // DELETE /lobby/v1/admin/notification/namespaces/{namespace}/templates/{templateSlug}
        public async Task DeleteTemplateAsync(
            AdminNotificationsDeleteTemplateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/lobby/v1/admin/notification/namespaces/{namespace}/templates/{templateSlug}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("templateSlug", req.TemplateSlug)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves a notification template localisation</summary>
        /// <remarks>
        /// <para>Retrieves the specified language localisation for a notification template.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:NOTIFICATION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>templateLanguage: Template language, follows IETF BCP 47 standard</description></item>
        /// <item><description>templateSlug: Template slug. Accepts only alphabetical characters and hyphens.</description></item>
        /// </list>
        /// </remarks>
        // GetTemplateLocalization — Retrieves a notification template localisation
        // GET /lobby/v1/admin/notification/namespaces/{namespace}/templates/{templateSlug}/languages/{templateLanguage}
        public async Task<LobbyModels.ModelLocalization> GetTemplateLocalizationAsync(
            AdminNotificationsGetTemplateLocalizationRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/lobby/v1/admin/notification/namespaces/{namespace}/templates/{templateSlug}/languages/{templateLanguage}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("templateLanguage", req.TemplateLanguage)
                .WithPathParam("templateSlug", req.TemplateSlug)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LobbyModels.ModelLocalization>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a notification template localisation</summary>
        /// <remarks>
        /// <para>Updates the specified language localisation for a notification template.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:NOTIFICATION [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>templateLanguage: Template language, follows IETF BCP 47 standard</description></item>
        /// <item><description>templateSlug: Template slug. Accepts only alphabetical characters and hyphens.</description></item>
        /// </list>
        /// </remarks>
        // UpdateTemplateLocalization — Updates a notification template localisation
        // PUT /lobby/v1/admin/notification/namespaces/{namespace}/templates/{templateSlug}/languages/{templateLanguage}
        public async Task UpdateTemplateLocalizationAsync(
            AdminNotificationsUpdateTemplateLocalizationRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/lobby/v1/admin/notification/namespaces/{namespace}/templates/{templateSlug}/languages/{templateLanguage}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("templateLanguage", req.TemplateLanguage)
                .WithPathParam("templateSlug", req.TemplateSlug)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Deletes a notification template localisation</summary>
        /// <remarks>
        /// <para>Deletes the specified language localisation from a notification template.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:NOTIFICATION [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>templateLanguage: Template language, follows IETF BCP 47 standard</description></item>
        /// <item><description>templateSlug: Template slug. Accepts only alphabetical characters and hyphens.</description></item>
        /// </list>
        /// </remarks>
        // DeleteTemplateLocalization — Deletes a notification template localisation
        // DELETE /lobby/v1/admin/notification/namespaces/{namespace}/templates/{templateSlug}/languages/{templateLanguage}
        public async Task DeleteTemplateLocalizationAsync(
            AdminNotificationsDeleteTemplateLocalizationRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/lobby/v1/admin/notification/namespaces/{namespace}/templates/{templateSlug}/languages/{templateLanguage}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("templateLanguage", req.TemplateLanguage)
                .WithPathParam("templateSlug", req.TemplateSlug)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Publishes a notification template localisation draft</summary>
        /// <remarks>
        /// <para>Publishes the notification template localisation draft. An empty draft will fail to publish.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:NOTIFICATION [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>templateLanguage: Template language, follows IETF BCP 47 standard</description></item>
        /// <item><description>templateSlug: Template slug. Accepts only alphabetical characters and hyphens.</description></item>
        /// </list>
        /// </remarks>
        // PublishTemplateLocalization — Publishes a notification template localisation draft
        // POST /lobby/v1/admin/notification/namespaces/{namespace}/templates/{templateSlug}/languages/{templateLanguage}/publish
        public async Task PublishTemplateLocalizationAsync(
            AdminNotificationsPublishTemplateLocalizationRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/lobby/v1/admin/notification/namespaces/{namespace}/templates/{templateSlug}/languages/{templateLanguage}/publish")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("templateLanguage", req.TemplateLanguage)
                .WithPathParam("templateSlug", req.TemplateSlug)
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Lists notification topics in the namespace</summary>
        /// <remarks>
        /// <para>Lists notification topics in the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:NOTIFICATION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>after: Cursor for forward pagination</description></item>
        /// <item><description>before: Cursor for backward pagination</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// </list>
        /// </remarks>
        // ListTopics — Lists notification topics in the namespace
        // GET /lobby/v1/admin/notification/namespaces/{namespace}/topics
        public async Task<LobbyModels.ModelGetAllNotificationTopicsResponse> ListTopicsAsync(
            AdminNotificationsListTopicsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/lobby/v1/admin/notification/namespaces/{namespace}/topics")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("after", req.After)
                .WithQueryParamOptional("before", req.Before)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LobbyModels.ModelGetAllNotificationTopicsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a new notification topic</summary>
        /// <remarks>
        /// <para>Creates a new notification topic. Topic names must consist of uppercase letters and underscores only (e.g., `TOPIC_TEST`). Creating a duplicate topic name is not allowed.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:NOTIFICATION [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // CreateTopic — Creates a new notification topic
        // POST /lobby/v1/admin/notification/namespaces/{namespace}/topics
        public async Task CreateTopicAsync(
            AdminNotificationsCreateTopicRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/lobby/v1/admin/notification/namespaces/{namespace}/topics")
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

        /// <summary>Retrieves information about a notification topic</summary>
        /// <remarks>
        /// <para>Retrieves information about the specified notification topic.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:NOTIFICATION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>topicName: Name of the notification topic to retrieve.</description></item>
        /// </list>
        /// </remarks>
        // GetTopic — Retrieves information about a notification topic
        // GET /lobby/v1/admin/notification/namespaces/{namespace}/topics/{topicName}
        public async Task<LobbyModels.ModelNotificationTopicResponseV1> GetTopicAsync(
            AdminNotificationsGetTopicRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/lobby/v1/admin/notification/namespaces/{namespace}/topics/{topicName}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("topicName", req.TopicName)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LobbyModels.ModelNotificationTopicResponseV1>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates information for a notification topic</summary>
        /// <remarks>
        /// <para>Updates information for the specified notification topic. Topic names must consist of uppercase letters and underscores only.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:NOTIFICATION [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Name of the notification topic to update.</description></item>
        /// <item><description>topicName: Name of the topic to update. Must consist of uppercase letters and underscores only.</description></item>
        /// </list>
        /// </remarks>
        // UpdateTopic — Updates information for a notification topic
        // PUT /lobby/v1/admin/notification/namespaces/{namespace}/topics/{topicName}
        public async Task UpdateTopicAsync(
            AdminNotificationsUpdateTopicRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/lobby/v1/admin/notification/namespaces/{namespace}/topics/{topicName}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("topicName", req.TopicName)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Deletes a notification topic</summary>
        /// <remarks>
        /// <para>Deletes the specified notification topic. Topic names must consist of uppercase letters and underscores only.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:NOTIFICATION [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>topicName: Name of the notification topic to delete.</description></item>
        /// </list>
        /// </remarks>
        // DeleteTopic — Deletes a notification topic
        // DELETE /lobby/v1/admin/notification/namespaces/{namespace}/topics/{topicName}
        public async Task DeleteTopicAsync(
            AdminNotificationsDeleteTopicRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/lobby/v1/admin/notification/namespaces/{namespace}/topics/{topicName}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("topicName", req.TopicName)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Sends a freeform notification to a specific user</summary>
        /// <remarks>
        /// <para>Sends a freeform notification to the specified user.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:NOTIFICATION [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Send — Sends a freeform notification to a specific user
        // POST /lobby/v1/admin/notification/namespaces/{namespace}/users/{userId}/freeform/notify
        public async Task SendAsync(
            AdminNotificationsSendRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/lobby/v1/admin/notification/namespaces/{namespace}/users/{userId}/freeform/notify")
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

        /// <summary>Sends a templated notification to a specific user</summary>
        /// <remarks>
        /// <para>Sends a notification to the specified user using a predefined template. Specify the template slug and language in the request. Use the context map to provide values for each template variable. Publish the template before use.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:NOTIFICATION [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // SendTemplated — Sends a templated notification to a specific user
        // POST /lobby/v1/admin/notification/namespaces/{namespace}/users/{userId}/templates/notify
        public async Task SendTemplatedAsync(
            AdminNotificationsSendTemplatedRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/lobby/v1/admin/notification/namespaces/{namespace}/users/{userId}/templates/notify")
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

        /// <summary>Sends a freeform notification to a user</summary>
        /// <remarks>
        /// <para>Sends notification to all connected users in a namespace.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:NOTIFICATION [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // SendConnected — Sends a freeform notification to a user
        // POST /notification/namespaces/{namespace}/freeform
        public async Task SendConnectedAsync(
            AdminNotificationsSendConnectedRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/notification/namespaces/{namespace}/freeform")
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

        /// <summary>Sends a templated notification to a user</summary>
        /// <remarks>
        /// <para>Sends a notification to a user using a predefined template. Specify the template slug and language in the request. Use the context map to provide values for each template variable. Publish the template before use.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:NOTIFICATION [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // SendConnectedTemplated — Sends a templated notification to a user
        // POST /notification/namespaces/{namespace}/templated
        public async Task SendConnectedTemplatedAsync(
            AdminNotificationsSendConnectedTemplatedRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/notification/namespaces/{namespace}/templated")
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

        /// <summary>Updates a notification template draft</summary>
        /// <remarks>
        /// <para>Modifies the draft for the specified notification template localisation.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:TEMPLATE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>templateLanguage: Language of the draft to update.</description></item>
        /// <item><description>templateSlug: Identifier of the notification template.</description></item>
        /// </list>
        /// </remarks>
        // UpdateLocalizedTemplate — Updates a notification template draft
        // PUT /notification/namespaces/{namespace}/templates/{templateSlug}/languages/{templateLanguage}
        public async Task UpdateLocalizedTemplateAsync(
            AdminNotificationsUpdateLocalizedTemplateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/notification/namespaces/{namespace}/templates/{templateSlug}/languages/{templateLanguage}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("templateLanguage", req.TemplateLanguage)
                .WithPathParam("templateSlug", req.TemplateSlug)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Publishes a notification template draft</summary>
        /// <remarks>
        /// <para>Publishes the notification template localisation draft. An empty draft will fail to publish.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:TEMPLATE [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>templateLanguage: Language of the draft to publish.</description></item>
        /// <item><description>templateSlug: Identifier of the notification template.</description></item>
        /// </list>
        /// </remarks>
        // PublishTemplate — Publishes a notification template draft
        // POST /notification/namespaces/{namespace}/templates/{templateSlug}/languages/{templateLanguage}/publish
        public async Task PublishTemplateAsync(
            AdminNotificationsPublishTemplateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/notification/namespaces/{namespace}/templates/{templateSlug}/languages/{templateLanguage}/publish")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("templateLanguage", req.TemplateLanguage)
                .WithPathParam("templateSlug", req.TemplateSlug)
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

    }
}