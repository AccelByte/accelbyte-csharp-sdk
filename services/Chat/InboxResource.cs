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
using ChatModels = AccelByte.SDK.Services.Chat.Models;

namespace AccelByte.SDK.Services.Chat
{





    // AdminInboxListCategoriesRequest — Retrieves inbox categories for a namespace
    // GET /chat/v1/admin/inbox/namespaces/{namespace}/categories
    public class AdminInboxListCategoriesRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminInboxListCategoriesRequest()
        {
        }
    }

    // AdminInboxCreateCategoryRequest — Adds an inbox category
    // POST /chat/v1/admin/inbox/namespaces/{namespace}/categories
    public class AdminInboxCreateCategoryRequest
    {
        // Required
        public ChatModels.ModelsAddInboxCategoryRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminInboxCreateCategoryRequest(ChatModels.ModelsAddInboxCategoryRequest body)
        {
            Body = body;
        }
    }

    // AdminInboxDeleteCategoryRequest — Deletes an inbox category
    // DELETE /chat/v1/admin/inbox/namespaces/{namespace}/categories/{category}
    public class AdminInboxDeleteCategoryRequest
    {
        // Required
        public string Category { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminInboxDeleteCategoryRequest(string category)
        {
            Category = category;
        }
    }

    // AdminInboxUpdateCategoryRequest — Updates an inbox category
    // PATCH /chat/v1/admin/inbox/namespaces/{namespace}/categories/{category}
    public class AdminInboxUpdateCategoryRequest
    {
        // Required
        public string Category { get; }
        public ChatModels.ModelsUpdateInboxCategoryRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminInboxUpdateCategoryRequest(string category, ChatModels.ModelsUpdateInboxCategoryRequest body)
        {
            Category = category;
            Body = body;
        }
    }

    // AdminInboxGetCategorySchemaRequest — Retrieves the schema for an inbox category
    // GET /chat/v1/admin/inbox/namespaces/{namespace}/categories/{category}/schema.json
    public class AdminInboxGetCategorySchemaRequest
    {
        // Required
        public string Category { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminInboxGetCategorySchemaRequest(string category)
        {
            Category = category;
        }
    }

    // AdminInboxListKafkaTopicsRequest — Lists Kafka topics for inbox notifications
    // GET /chat/v1/admin/inbox/namespaces/{namespace}/list/topic/kafka
    public class AdminInboxListKafkaTopicsRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminInboxListKafkaTopicsRequest()
        {
        }
    }

    // AdminInboxDeleteMessageRequest — Deletes an inbox message
    // DELETE /chat/v1/admin/inbox/namespaces/{namespace}/message/{messageId}
    public class AdminInboxDeleteMessageRequest
    {
        // Required
        public string MessageId { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? Force { get; set; }

        public AdminInboxDeleteMessageRequest(string messageId)
        {
            MessageId = messageId;
        }
    }

    // AdminInboxListMessagesRequest — Lists inbox messages for a namespace
    // GET /chat/v1/admin/inbox/namespaces/{namespace}/messages
    public class AdminInboxListMessagesRequest
    {
        // Optional
        public string Namespace { get; set; }
        public bool? ActiveOnly { get; set; }
        public long? EndCreatedAt { get; set; }
        public long? Limit { get; set; }
        public List<string> MessageId { get; set; }
        public long? Offset { get; set; }
        public string Order { get; set; }
        public string Scope { get; set; }
        public long? StartCreatedAt { get; set; }
        public string Status { get; set; }
        public bool? Transient { get; set; }

        public AdminInboxListMessagesRequest()
        {
        }
    }

    // AdminInboxCreateMessageRequest — Creates an inbox message
    // POST /chat/v1/admin/inbox/namespaces/{namespace}/messages
    public class AdminInboxCreateMessageRequest
    {
        // Required
        public ChatModels.ModelsSaveInboxMessageRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminInboxCreateMessageRequest(ChatModels.ModelsSaveInboxMessageRequest body)
        {
            Body = body;
        }
    }

    // AdminInboxUnsendMessageRequest — Retracts an inbox message from specified recipients
    // POST /chat/v1/admin/inbox/namespaces/{namespace}/messages/{inbox}/unsend
    public class AdminInboxUnsendMessageRequest
    {
        // Required
        public string Inbox { get; }
        public ChatModels.ModelsUnsendInboxMessageRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminInboxUnsendMessageRequest(string inbox, ChatModels.ModelsUnsendInboxMessageRequest body)
        {
            Inbox = inbox;
            Body = body;
        }
    }

    // AdminInboxListUsersRequest — Lists users who received an inbox message
    // GET /chat/v1/admin/inbox/namespaces/{namespace}/messages/{inbox}/users
    public class AdminInboxListUsersRequest
    {
        // Required
        public string Inbox { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string Status { get; set; }
        public string UserId { get; set; }

        public AdminInboxListUsersRequest(string inbox)
        {
            Inbox = inbox;
        }
    }

    // AdminInboxUpdateMessageRequest — Updates an inbox message
    // PATCH /chat/v1/admin/inbox/namespaces/{namespace}/messages/{messageId}
    public class AdminInboxUpdateMessageRequest
    {
        // Required
        public string MessageId { get; }
        public ChatModels.ModelsUpdateInboxMessageRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminInboxUpdateMessageRequest(string messageId, ChatModels.ModelsUpdateInboxMessageRequest body)
        {
            MessageId = messageId;
            Body = body;
        }
    }

    // AdminInboxSendMessageRequest — Sends an inbox message to its recipients
    // POST /chat/v1/admin/inbox/namespaces/{namespace}/messages/{messageId}/send
    public class AdminInboxSendMessageRequest
    {
        // Required
        public string MessageId { get; }
        public ChatModels.ModelsSendInboxMessageRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminInboxSendMessageRequest(string messageId, ChatModels.ModelsSendInboxMessageRequest body)
        {
            MessageId = messageId;
            Body = body;
        }
    }

    // AdminInboxListStatsRequest — Retrieves inbox statistics for specified messages
    // GET /chat/v1/admin/inbox/namespaces/{namespace}/stats
    public class AdminInboxListStatsRequest
    {
        // Optional
        public string Namespace { get; set; }
        public List<string> MessageId { get; set; }

        public AdminInboxListStatsRequest()
        {
        }
    }


    // AdminInboxResource — admin-scoped inbox operations.
    public class AdminInboxResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminInboxResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves inbox categories for a namespace</summary>
        /// <remarks>
        /// <para>Returns all inbox message categories configured for the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:CATEGORY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ListCategories — Retrieves inbox categories for a namespace
        // GET /chat/v1/admin/inbox/namespaces/{namespace}/categories
        public async Task<List<ChatModels.ModelsGetInboxCategoriesResponseItem>> ListCategoriesAsync(
            AdminInboxListCategoriesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/chat/v1/admin/inbox/namespaces/{namespace}/categories")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<ChatModels.ModelsGetInboxCategoriesResponseItem>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Adds an inbox category</summary>
        /// <remarks>
        /// <para>Add inbox category.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:CATEGORY [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // CreateCategory — Adds an inbox category
        // POST /chat/v1/admin/inbox/namespaces/{namespace}/categories
        public async Task<ChatModels.ModelsAddInboxCategoryResponse> CreateCategoryAsync(
            AdminInboxCreateCategoryRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/chat/v1/admin/inbox/namespaces/{namespace}/categories")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChatModels.ModelsAddInboxCategoryResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes an inbox category</summary>
        /// <remarks>
        /// <para>Permanently removes the specified inbox category from the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:CATEGORY [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>category: Name of the category to delete.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // DeleteCategory — Deletes an inbox category
        // DELETE /chat/v1/admin/inbox/namespaces/{namespace}/categories/{category}
        public async Task DeleteCategoryAsync(
            AdminInboxDeleteCategoryRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/chat/v1/admin/inbox/namespaces/{namespace}/categories/{category}")
                .WithPathParam("category", req.Category)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Updates an inbox category</summary>
        /// <remarks>
        /// <para>Update inbox category</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:CATEGORY [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>category: Name of the category to update.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateCategory — Updates an inbox category
        // PATCH /chat/v1/admin/inbox/namespaces/{namespace}/categories/{category}
        public async Task UpdateCategoryAsync(
            AdminInboxUpdateCategoryRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/chat/v1/admin/inbox/namespaces/{namespace}/categories/{category}")
                .WithPathParam("category", req.Category)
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

        /// <summary>Retrieves the schema for an inbox category</summary>
        /// <remarks>
        /// <para>Get category schema.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:CATEGORY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>category: Name of the category.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetCategorySchema — Retrieves the schema for an inbox category
        // GET /chat/v1/admin/inbox/namespaces/{namespace}/categories/{category}/schema.json
        public async Task<ChatModels.ModelsJSONSchemaType> GetCategorySchemaAsync(
            AdminInboxGetCategorySchemaRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/chat/v1/admin/inbox/namespaces/{namespace}/categories/{category}/schema.json")
                .WithPathParam("category", req.Category)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChatModels.ModelsJSONSchemaType>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists Kafka topics for inbox notifications</summary>
        /// <remarks>
        /// <para>Get list kafka topic. example result chat,sessionNotification</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:CATEGORY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ListKafkaTopics — Lists Kafka topics for inbox notifications
        // GET /chat/v1/admin/inbox/namespaces/{namespace}/list/topic/kafka
        public async Task<ChatModels.ModelsGetListTopicKafkaResponse> ListKafkaTopicsAsync(
            AdminInboxListKafkaTopicsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/chat/v1/admin/inbox/namespaces/{namespace}/list/topic/kafka")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChatModels.ModelsGetListTopicKafkaResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes an inbox message</summary>
        /// <remarks>
        /// <para>Delete inbox message</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:INBOX [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>messageId: Unique identifier of the inbox message.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>force: Only for testing purposes, to force delete data</description></item>
        /// </list>
        /// </remarks>
        // DeleteMessage — Deletes an inbox message
        // DELETE /chat/v1/admin/inbox/namespaces/{namespace}/message/{messageId}
        public async Task DeleteMessageAsync(
            AdminInboxDeleteMessageRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/chat/v1/admin/inbox/namespaces/{namespace}/message/{messageId}")
                .WithPathParam("messageId", req.MessageId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("force", req.Force?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Lists inbox messages for a namespace</summary>
        /// <remarks>
        /// <para>Lists inbox messages for a namespace. Supports offset/limit pagination.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:INBOX [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>activeOnly: When true, returns only active messages.</description></item>
        /// <item><description>endCreatedAt: Upper bound for the message creation timestamp (Unix epoch).</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>messageId: Filters results to the specified message IDs.</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>order: Sort order for results. Valid values: createdAt:asc, createdAt:desc.</description></item>
        /// <item><description>scope: Message scope</description></item>
        /// <item><description>startCreatedAt: Lower bound for the message creation timestamp (Unix epoch).</description></item>
        /// <item><description>status: Message status</description></item>
        /// <item><description>transient: Transient message filter</description></item>
        /// </list>
        /// </remarks>
        // ListMessages — Lists inbox messages for a namespace
        // GET /chat/v1/admin/inbox/namespaces/{namespace}/messages
        public async Task<ChatModels.ModelsGetInboxMessagesResponse> ListMessagesAsync(
            AdminInboxListMessagesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/chat/v1/admin/inbox/namespaces/{namespace}/messages")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("activeOnly", req.ActiveOnly?.ToString().ToLower())
                .WithQueryParamOptional("endCreatedAt", req.EndCreatedAt?.ToString())
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("messageId", req.MessageId)
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("order", req.Order)
                .WithQueryParamOptional("scope", req.Scope)
                .WithQueryParamOptional("startCreatedAt", req.StartCreatedAt?.ToString())
                .WithQueryParamOptional("status", req.Status)
                .WithQueryParamOptional("transient", req.Transient?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChatModels.ModelsGetInboxMessagesResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates an inbox message</summary>
        /// <remarks>
        /// <para>Save inbox message</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:INBOX [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // CreateMessage — Creates an inbox message
        // POST /chat/v1/admin/inbox/namespaces/{namespace}/messages
        public async Task<ChatModels.ModelsSaveInboxMessageResponse> CreateMessageAsync(
            AdminInboxCreateMessageRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/chat/v1/admin/inbox/namespaces/{namespace}/messages")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChatModels.ModelsSaveInboxMessageResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retracts an inbox message from specified recipients</summary>
        /// <remarks>
        /// <para>Unsend inbox message</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:INBOX [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>inbox: Message</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UnsendMessage — Retracts an inbox message from specified recipients
        // POST /chat/v1/admin/inbox/namespaces/{namespace}/messages/{inbox}/unsend
        public async Task<ChatModels.ModelsUnsendInboxMessageResponse> UnsendMessageAsync(
            AdminInboxUnsendMessageRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/chat/v1/admin/inbox/namespaces/{namespace}/messages/{inbox}/unsend")
                .WithPathParam("inbox", req.Inbox)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChatModels.ModelsUnsendInboxMessageResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists users who received an inbox message</summary>
        /// <remarks>
        /// <para>Lists users who received an inbox message. Supports offset/limit pagination.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:INBOX [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>inbox: Message id</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>status: Message status</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // ListUsers — Lists users who received an inbox message
        // GET /chat/v1/admin/inbox/namespaces/{namespace}/messages/{inbox}/users
        public async Task<ChatModels.ModelsGetInboxUsersResponse> ListUsersAsync(
            AdminInboxListUsersRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/chat/v1/admin/inbox/namespaces/{namespace}/messages/{inbox}/users")
                .WithPathParam("inbox", req.Inbox)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("status", req.Status)
                .WithQueryParamOptional("userId", req.UserId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChatModels.ModelsGetInboxUsersResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates an inbox message</summary>
        /// <remarks>
        /// <para>Update inbox message</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:INBOX [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>messageId: Unique identifier of the inbox message.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateMessage — Updates an inbox message
        // PATCH /chat/v1/admin/inbox/namespaces/{namespace}/messages/{messageId}
        public async Task UpdateMessageAsync(
            AdminInboxUpdateMessageRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/chat/v1/admin/inbox/namespaces/{namespace}/messages/{messageId}")
                .WithPathParam("messageId", req.MessageId)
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

        /// <summary>Sends an inbox message to its recipients</summary>
        /// <remarks>
        /// <para>Send inbox message</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:INBOX [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>messageId: Unique identifier of the inbox message to send.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // SendMessage — Sends an inbox message to its recipients
        // POST /chat/v1/admin/inbox/namespaces/{namespace}/messages/{messageId}/send
        public async Task<ChatModels.ModelsSendInboxMessageResponse> SendMessageAsync(
            AdminInboxSendMessageRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/chat/v1/admin/inbox/namespaces/{namespace}/messages/{messageId}/send")
                .WithPathParam("messageId", req.MessageId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChatModels.ModelsSendInboxMessageResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves inbox statistics for specified messages</summary>
        /// <remarks>
        /// <para>Get inbox stats</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:INBOX [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>messageId: Filters stats to the specified message IDs.</description></item>
        /// </list>
        /// </remarks>
        // ListStats — Retrieves inbox statistics for specified messages
        // GET /chat/v1/admin/inbox/namespaces/{namespace}/stats
        public async Task<ChatModels.ModelsGetInboxStatsResponse> ListStatsAsync(
            AdminInboxListStatsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/chat/v1/admin/inbox/namespaces/{namespace}/stats")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("messageId", req.MessageId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChatModels.ModelsGetInboxStatsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}