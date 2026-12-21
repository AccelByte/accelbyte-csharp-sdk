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




    // TopicsListMutedRequest — Retrieves topics where the current user is muted
    // GET /chat/public/namespaces/{namespace}/muted
    public class TopicsListMutedRequest
    {
        // Optional
        public string Namespace { get; set; }

        public TopicsListMutedRequest()
        {
        }
    }

    // TopicsListRequest — Lists chat topics in a namespace
    // GET /chat/public/namespaces/{namespace}/topic
    public class TopicsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string TopicType { get; set; }

        public TopicsListRequest()
        {
        }
    }

    // TopicsBanMembersRequest — Bans members from a group topic
    // POST /chat/public/namespaces/{namespace}/topic/{topic}/ban-members
    public class TopicsBanMembersRequest
    {
        // Required
        public string Topic { get; }
        public ChatModels.ModelsPublicBanTopicMembersRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public TopicsBanMembersRequest(string topic, ChatModels.ModelsPublicBanTopicMembersRequest body)
        {
            Topic = topic;
            Body = body;
        }
    }

    // TopicsGetHistoryRequest — Retrieves chat message history for a topic
    // GET /chat/public/namespaces/{namespace}/topic/{topic}/chats
    public class TopicsGetHistoryRequest
    {
        // Required
        public string Topic { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public string Order { get; set; }
        public long? StartCreatedAt { get; set; }

        public TopicsGetHistoryRequest(string topic)
        {
            Topic = topic;
        }
    }

    // TopicsDeleteRequest — Deletes a chat message
    // DELETE /chat/public/namespaces/{namespace}/topic/{topic}/chats/{chatId}
    public class TopicsDeleteRequest
    {
        // Required
        public string ChatId { get; }
        public string Topic { get; }

        // Optional
        public string Namespace { get; set; }

        public TopicsDeleteRequest(string chatId, string topic)
        {
            ChatId = chatId;
            Topic = topic;
        }
    }

    // TopicsMuteMemberRequest — Mutes a topic member for the given duration
    // PUT /chat/public/namespaces/{namespace}/topic/{topic}/mute
    public class TopicsMuteMemberRequest
    {
        // Required
        public string Topic { get; }
        public ChatModels.ApiMuteUserRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public TopicsMuteMemberRequest(string topic, ChatModels.ApiMuteUserRequest body)
        {
            Topic = topic;
            Body = body;
        }
    }

    // TopicsUnbanMembersRequest — Unbans members from a group topic
    // POST /chat/public/namespaces/{namespace}/topic/{topic}/unban-members
    public class TopicsUnbanMembersRequest
    {
        // Required
        public string Topic { get; }
        public ChatModels.ModelsPublicUnbanTopicMembersRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public TopicsUnbanMembersRequest(string topic, ChatModels.ModelsPublicUnbanTopicMembersRequest body)
        {
            Topic = topic;
            Body = body;
        }
    }

    // TopicsUnmuteMemberRequest — Removes the mute from a topic member
    // PUT /chat/public/namespaces/{namespace}/topic/{topic}/unmute
    public class TopicsUnmuteMemberRequest
    {
        // Required
        public string Topic { get; }
        public ChatModels.ApiUnmuteUserRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public TopicsUnmuteMemberRequest(string topic, ChatModels.ApiUnmuteUserRequest body)
        {
            Topic = topic;
            Body = body;
        }
    }


    // TopicsResource — public-scoped topics operations.
    public class TopicsResource
    {
        private readonly IAccelByteInstance _sdk;

        public TopicsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves topics where the current user is muted</summary>
        /// <remarks>
        /// <para>Get chat muted topics in a namespace.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ListMuted — Retrieves topics where the current user is muted
        // GET /chat/public/namespaces/{namespace}/muted
        public async Task<List<ChatModels.ApiMutedTopicResponse>> ListMutedAsync(
            TopicsListMutedRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/chat/public/namespaces/{namespace}/muted")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<ChatModels.ApiMutedTopicResponse>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists chat topics in a namespace</summary>
        /// <remarks>
        /// <para>Lists chat topics in a namespace. Supports offset/limit pagination.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>topicType: PERSONAL or GROUP</description></item>
        /// </list>
        /// </remarks>
        // List — Lists chat topics in a namespace
        // GET /chat/public/namespaces/{namespace}/topic
        public async Task<List<ChatModels.ModelsChatMessageResponse>> ListAsync(
            TopicsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/chat/public/namespaces/{namespace}/topic")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("topicType", req.TopicType)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<ChatModels.ModelsChatMessageResponse>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Bans members from a group topic</summary>
        /// <remarks>
        /// <para>Ban topic members in a group topic.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>topic: Unique identifier of the topic.</description></item>
        /// </list>
        /// </remarks>
        // BanMembers — Bans members from a group topic
        // POST /chat/public/namespaces/{namespace}/topic/{topic}/ban-members
        public async Task<ChatModels.ModelsPublicBanTopicMembersResponse> BanMembersAsync(
            TopicsBanMembersRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/chat/public/namespaces/{namespace}/topic/{topic}/ban-members")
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

            return JsonConvert.DeserializeObject<ChatModels.ModelsPublicBanTopicMembersResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves chat message history for a topic</summary>
        /// <remarks>
        /// <para>Get chat history in a namespace.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>topic: Topic ID that receives the chat</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>order: Sort order for results. Valid values: createdAt:asc, createdAt:desc.</description></item>
        /// <item><description>startCreatedAt: Filters results to messages created at or after this Unix timestamp (milliseconds).</description></item>
        /// </list>
        /// </remarks>
        // GetHistory — Retrieves chat message history for a topic
        // GET /chat/public/namespaces/{namespace}/topic/{topic}/chats
        public async Task<List<ChatModels.ModelsChatMessageResponse>> GetHistoryAsync(
            TopicsGetHistoryRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/chat/public/namespaces/{namespace}/topic/{topic}/chats")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("topic", req.Topic)
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("order", req.Order)
                .WithQueryParamOptional("startCreatedAt", req.StartCreatedAt?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<ChatModels.ModelsChatMessageResponse>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a chat message</summary>
        /// <remarks>
        /// <para>Delete chat.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>chatId: Chat ID od the chat</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>topic: Topic ID of the chat</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a chat message
        // DELETE /chat/public/namespaces/{namespace}/topic/{topic}/chats/{chatId}
        public async Task DeleteAsync(
            TopicsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/chat/public/namespaces/{namespace}/topic/{topic}/chats/{chatId}")
                .WithPathParam("chatId", req.ChatId)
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

        /// <summary>Mutes a topic member for the given duration</summary>
        /// <remarks>
        /// <para>Mute user.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>topic: Unique identifier of the topic.</description></item>
        /// </list>
        /// </remarks>
        // MuteMember — Mutes a topic member for the given duration
        // PUT /chat/public/namespaces/{namespace}/topic/{topic}/mute
        public async Task MuteMemberAsync(
            TopicsMuteMemberRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/chat/public/namespaces/{namespace}/topic/{topic}/mute")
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

        /// <summary>Unbans members from a group topic</summary>
        /// <remarks>
        /// <para>Unban topic members in a group topic.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>topic: Unique identifier of the topic.</description></item>
        /// </list>
        /// </remarks>
        // UnbanMembers — Unbans members from a group topic
        // POST /chat/public/namespaces/{namespace}/topic/{topic}/unban-members
        public async Task<ChatModels.ModelsPublicUnbanTopicMembersResponse> UnbanMembersAsync(
            TopicsUnbanMembersRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/chat/public/namespaces/{namespace}/topic/{topic}/unban-members")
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

            return JsonConvert.DeserializeObject<ChatModels.ModelsPublicUnbanTopicMembersResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Removes the mute from a topic member</summary>
        /// <remarks>
        /// <para>Unmute user.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>topic: Unique identifier of the topic.</description></item>
        /// </list>
        /// </remarks>
        // UnmuteMember — Removes the mute from a topic member
        // PUT /chat/public/namespaces/{namespace}/topic/{topic}/unmute
        public async Task UnmuteMemberAsync(
            TopicsUnmuteMemberRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/chat/public/namespaces/{namespace}/topic/{topic}/unmute")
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

    }

    // AdminTopicsFilterMessageRequest — Returns a filtered chat message with profanity analysis
    // POST /chat/admin/namespaces/{namespace}/chat/filter
    public class AdminTopicsFilterMessageRequest
    {
        // Required
        public ChatModels.ModelsMessageRequest Body { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? Detail { get; set; }

        public AdminTopicsFilterMessageRequest(ChatModels.ModelsMessageRequest body)
        {
            Body = body;
        }
    }

    // AdminTopicsGetHistoryRequest — Retrieves chat message history across all topics in a namespace
    // GET /chat/admin/namespaces/{namespace}/chats
    public class AdminTopicsGetHistoryRequest
    {
        // Optional
        public string Namespace { get; set; }
        public List<string> ChatId { get; set; }
        public long? EndCreatedAt { get; set; }
        public string Keyword { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string Order { get; set; }
        public string SenderUserId { get; set; }
        public string ShardId { get; set; }
        public long? StartCreatedAt { get; set; }
        public List<string> Topic { get; set; }
        public bool? Unfiltered { get; set; }

        public AdminTopicsGetHistoryRequest()
        {
        }
    }

    // AdminTopicsCreateNamespaceRequest — Creates a namespace group topic
    // POST /chat/admin/namespaces/{namespace}/namespace-topic
    public class AdminTopicsCreateNamespaceRequest
    {
        // Required
        public ChatModels.ApiCreateNamespaceTopicParams Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTopicsCreateNamespaceRequest(ChatModels.ApiCreateNamespaceTopicParams body)
        {
            Body = body;
        }
    }

    // AdminTopicsGetRequest — Lists chat topics in a namespace
    // GET /chat/admin/namespaces/{namespace}/topic
    public class AdminTopicsGetRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string TopicType { get; set; }

        public AdminTopicsGetRequest()
        {
        }
    }

    // AdminTopicsCreateRequest — Creates a group chat topic
    // POST /chat/admin/namespaces/{namespace}/topic
    public class AdminTopicsCreateRequest
    {
        // Required
        public ChatModels.ApiCreateTopicParams Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTopicsCreateRequest(ChatModels.ApiCreateTopicParams body)
        {
            Body = body;
        }
    }

    // AdminTopicsListChannelsRequest — Lists channel chat topics in a namespace
    // GET /chat/admin/namespaces/{namespace}/topic/channel
    public class AdminTopicsListChannelsRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string TopicName { get; set; }

        public AdminTopicsListChannelsRequest()
        {
        }
    }

    // AdminTopicsGetChannelSummaryRequest — Retrieves a summary of channel topics in a namespace
    // GET /chat/admin/namespaces/{namespace}/topic/channel/summary
    public class AdminTopicsGetChannelSummaryRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminTopicsGetChannelSummaryRequest()
        {
        }
    }

    // AdminTopicsSearchLogRequest — Queries the topic activity log for a namespace
    // GET /chat/admin/namespaces/{namespace}/topic/log
    public class AdminTopicsSearchLogRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? EndCreatedAt { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string SenderUserId { get; set; }
        public long? StartCreatedAt { get; set; }
        public string TopicId { get; set; }
        public List<string> TopicIds { get; set; }
        public string UserId { get; set; }

        public AdminTopicsSearchLogRequest()
        {
        }
    }

    // AdminTopicsUpdateRequest — Updates group topic information
    // PUT /chat/admin/namespaces/{namespace}/topic/{topic}
    public class AdminTopicsUpdateRequest
    {
        // Required
        public string Topic { get; }
        public ChatModels.ApiUpdateTopicParams Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTopicsUpdateRequest(string topic, ChatModels.ApiUpdateTopicParams body)
        {
            Topic = topic;
            Body = body;
        }
    }

    // AdminTopicsDeleteRequest — Deletes a group chat topic
    // DELETE /chat/admin/namespaces/{namespace}/topic/{topic}
    public class AdminTopicsDeleteRequest
    {
        // Required
        public string Topic { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTopicsDeleteRequest(string topic)
        {
            Topic = topic;
        }
    }

    // AdminTopicsBanMembersRequest — Bans users from a group topic
    // POST /chat/admin/namespaces/{namespace}/topic/{topic}/ban-members
    public class AdminTopicsBanMembersRequest
    {
        // Required
        public string Topic { get; }
        public ChatModels.ModelsBanTopicMemberParam Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTopicsBanMembersRequest(string topic, ChatModels.ModelsBanTopicMemberParam body)
        {
            Topic = topic;
            Body = body;
        }
    }

    // AdminTopicsGetChannelInfoRequest — Retrieves details of a channel topic
    // GET /chat/admin/namespaces/{namespace}/topic/{topic}/channel
    public class AdminTopicsGetChannelInfoRequest
    {
        // Required
        public string Topic { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTopicsGetChannelInfoRequest(string topic)
        {
            Topic = topic;
        }
    }

    // AdminTopicsSendRequest — Sends a system message to a group topic
    // POST /chat/admin/namespaces/{namespace}/topic/{topic}/chats
    public class AdminTopicsSendRequest
    {
        // Required
        public string Topic { get; }
        public ChatModels.ApiSendChatParams Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTopicsSendRequest(string topic, ChatModels.ApiSendChatParams body)
        {
            Topic = topic;
            Body = body;
        }
    }

    // AdminTopicsDeleteMessageRequest — Deletes a chat message from a topic
    // DELETE /chat/admin/namespaces/{namespace}/topic/{topic}/chats/{chatId}
    public class AdminTopicsDeleteMessageRequest
    {
        // Required
        public string ChatId { get; }
        public string Topic { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTopicsDeleteMessageRequest(string chatId, string topic)
        {
            ChatId = chatId;
            Topic = topic;
        }
    }

    // AdminTopicsListMembersRequest — Lists members of a topic
    // GET /chat/admin/namespaces/{namespace}/topic/{topic}/members
    public class AdminTopicsListMembersRequest
    {
        // Required
        public string Topic { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? IsBanned { get; set; }
        public bool? IsModerator { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string ShardId { get; set; }

        public AdminTopicsListMembersRequest(string topic)
        {
            Topic = topic;
        }
    }

    // AdminTopicsListShardsRequest — Lists shards for a topic
    // GET /chat/admin/namespaces/{namespace}/topic/{topic}/shards
    public class AdminTopicsListShardsRequest
    {
        // Required
        public string Topic { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTopicsListShardsRequest(string topic)
        {
            Topic = topic;
        }
    }

    // AdminTopicsUnbanMembersRequest — Unbans users from a group topic
    // POST /chat/admin/namespaces/{namespace}/topic/{topic}/unban-members
    public class AdminTopicsUnbanMembersRequest
    {
        // Required
        public string Topic { get; }
        public ChatModels.ModelsUnbanTopicMemberParam Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTopicsUnbanMembersRequest(string topic, ChatModels.ModelsUnbanTopicMemberParam body)
        {
            Topic = topic;
            Body = body;
        }
    }

    // AdminTopicsAddMemberRequest — Adds a user to a topic
    // POST /chat/admin/namespaces/{namespace}/topic/{topic}/user/{userId}
    public class AdminTopicsAddMemberRequest
    {
        // Required
        public string Topic { get; }
        public string UserId { get; }
        public ChatModels.ApiAddMemberParams Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTopicsAddMemberRequest(string topic, string userId, ChatModels.ApiAddMemberParams body)
        {
            Topic = topic;
            UserId = userId;
            Body = body;
        }
    }

    // AdminTopicsRemoveMemberRequest — Removes a user from a topic
    // DELETE /chat/admin/namespaces/{namespace}/topic/{topic}/user/{userId}
    public class AdminTopicsRemoveMemberRequest
    {
        // Required
        public string Topic { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTopicsRemoveMemberRequest(string topic, string userId)
        {
            Topic = topic;
            UserId = userId;
        }
    }

    // AdminTopicsListRequest — Lists topics in a namespace
    // GET /chat/admin/namespaces/{namespace}/topics
    public class AdminTopicsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public bool? IncludeMembers { get; set; }
        public bool? IncludePastMembers { get; set; }
        public bool? IncludePastTopics { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public List<string> Topic { get; set; }
        public string TopicSubType { get; set; }
        public string TopicType { get; set; }
        public string UserId { get; set; }

        public AdminTopicsListRequest()
        {
        }
    }

    // AdminTopicsListJoinedRequest — Lists topics a user belongs to
    // GET /chat/admin/namespaces/{namespace}/users/{userId}/topics
    public class AdminTopicsListJoinedRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? IncludePastTopics { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string TopicSubType { get; set; }
        public string TopicType { get; set; }

        public AdminTopicsListJoinedRequest(string userId)
        {
            UserId = userId;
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

        /// <summary>Returns a filtered chat message with profanity analysis</summary>
        /// <remarks>
        /// <para>For testing purpose, doesn't send any message to the topic. Always do filter regardless of enableProfanityFilter configuration.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:TOPIC [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>detail: Includes filter driver details in the response when set to true.</description></item>
        /// </list>
        /// </remarks>
        // FilterMessage — Returns a filtered chat message with profanity analysis
        // POST /chat/admin/namespaces/{namespace}/chat/filter
        public async Task<ChatModels.ModelsMessageResultWithAttributes> FilterMessageAsync(
            AdminTopicsFilterMessageRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/chat/admin/namespaces/{namespace}/chat/filter")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("detail", req.Detail?.ToString().ToLower())
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChatModels.ModelsMessageResultWithAttributes>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves chat message history across all topics in a namespace</summary>
        /// <remarks>
        /// <para>Retrieves the message history across all topics in a namespace. Supports offset/limit pagination; use the `next` and `previous` cursor fields in the response to navigate pages.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:TOPIC [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>chatId: Filters results to messages with the specified chat IDs.</description></item>
        /// <item><description>endCreatedAt: End date</description></item>
        /// <item><description>keyword: Keyword containing in message</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>order: Sort order for results. Valid values: createdAt:asc, createdAt:desc.</description></item>
        /// <item><description>senderUserId: Filters results to messages sent by this user.</description></item>
        /// <item><description>shardId: Filters results to messages from the specified shard.</description></item>
        /// <item><description>startCreatedAt: Start date</description></item>
        /// <item><description>topic: Topic ID that receives the chat</description></item>
        /// <item><description>unfiltered: Unfiltered chat messages</description></item>
        /// </list>
        /// </remarks>
        // GetHistory — Retrieves chat message history across all topics in a namespace
        // GET /chat/admin/namespaces/{namespace}/chats
        public async Task<ChatModels.ModelsChatMessageWithPaginationResponse> GetHistoryAsync(
            AdminTopicsGetHistoryRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/chat/admin/namespaces/{namespace}/chats")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("chatId", req.ChatId)
                .WithQueryParamOptional("endCreatedAt", req.EndCreatedAt?.ToString())
                .WithQueryParamOptional("keyword", req.Keyword)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("order", req.Order)
                .WithQueryParamOptional("senderUserId", req.SenderUserId)
                .WithQueryParamOptional("shardId", req.ShardId)
                .WithQueryParamOptional("startCreatedAt", req.StartCreatedAt?.ToString())
                .WithQueryParamOptional("topic", req.Topic)
                .WithQueryParamOptional("unfiltered", req.Unfiltered?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChatModels.ModelsChatMessageWithPaginationResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a namespace group topic</summary>
        /// <remarks>
        /// <para>Create new namespace group topic in a namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:TOPIC [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // CreateNamespace — Creates a namespace group topic
        // POST /chat/admin/namespaces/{namespace}/namespace-topic
        public async Task<ChatModels.ApiCreateTopicResponse> CreateNamespaceAsync(
            AdminTopicsCreateNamespaceRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/chat/admin/namespaces/{namespace}/namespace-topic")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChatModels.ApiCreateTopicResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists chat topics in a namespace</summary>
        /// <remarks>
        /// <para>Lists chat topics in a namespace. Supports offset/limit pagination.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:TOPIC [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>topicType: PERSONAL or GROUP</description></item>
        /// </list>
        /// </remarks>
        // Get — Lists chat topics in a namespace
        // GET /chat/admin/namespaces/{namespace}/topic
        public async Task<List<ChatModels.ModelsTopicResponse>> GetAsync(
            AdminTopicsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/chat/admin/namespaces/{namespace}/topic")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("topicType", req.TopicType)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<ChatModels.ModelsTopicResponse>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a group chat topic</summary>
        /// <remarks>
        /// <para>Create new group topic in a namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:TOPIC [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a group chat topic
        // POST /chat/admin/namespaces/{namespace}/topic
        public async Task<ChatModels.ApiCreateTopicResponse> CreateAsync(
            AdminTopicsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/chat/admin/namespaces/{namespace}/topic")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChatModels.ApiCreateTopicResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists channel chat topics in a namespace</summary>
        /// <remarks>
        /// <para>Lists channel-type chat topics in a namespace. Supports offset/limit pagination.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:TOPIC [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>topicName: Filters results to topics whose name contains this string.</description></item>
        /// </list>
        /// </remarks>
        // ListChannels — Lists channel chat topics in a namespace
        // GET /chat/admin/namespaces/{namespace}/topic/channel
        public async Task<ChatModels.ModelsChannelTopicWithPaginationResponse> ListChannelsAsync(
            AdminTopicsListChannelsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/chat/admin/namespaces/{namespace}/topic/channel")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("topicName", req.TopicName)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChatModels.ModelsChannelTopicWithPaginationResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a summary of channel topics in a namespace</summary>
        /// <remarks>
        /// <para>Returns aggregated statistics and metadata for channel topics in the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:TOPIC [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetChannelSummary — Retrieves a summary of channel topics in a namespace
        // GET /chat/admin/namespaces/{namespace}/topic/channel/summary
        public async Task<ChatModels.ModelsChannelTopicSummaryResponse> GetChannelSummaryAsync(
            AdminTopicsGetChannelSummaryRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/chat/admin/namespaces/{namespace}/topic/channel/summary")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChatModels.ModelsChannelTopicSummaryResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Queries the topic activity log for a namespace</summary>
        /// <remarks>
        /// <para>Queries the topic activity log for a namespace. Supports offset/limit pagination.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:TOPIC [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>endCreatedAt: End date</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>senderUserId: User ID of the message sender to filter results by.</description></item>
        /// <item><description>startCreatedAt: Start date</description></item>
        /// <item><description>topicId: Filters results to the specified topic.</description></item>
        /// <item><description>topicIds: Filters results to the specified topics.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // SearchLog — Queries the topic activity log for a namespace
        // GET /chat/admin/namespaces/{namespace}/topic/log
        public async Task<ChatModels.ModelsTopicLogWithPaginationResponse> SearchLogAsync(
            AdminTopicsSearchLogRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/chat/admin/namespaces/{namespace}/topic/log")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("endCreatedAt", req.EndCreatedAt?.ToString())
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("senderUserId", req.SenderUserId)
                .WithQueryParamOptional("startCreatedAt", req.StartCreatedAt?.ToString())
                .WithQueryParamOptional("topicId", req.TopicId)
                .WithQueryParamOptional("topicIds", req.TopicIds)
                .WithQueryParamOptional("userId", req.UserId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChatModels.ModelsTopicLogWithPaginationResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates group topic information</summary>
        /// <remarks>
        /// <para>Update group topic in a namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:TOPIC [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>topic: Topic ID that receives the chat</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates group topic information
        // PUT /chat/admin/namespaces/{namespace}/topic/{topic}
        public async Task<ChatModels.ApiCreateTopicResponse> UpdateAsync(
            AdminTopicsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/chat/admin/namespaces/{namespace}/topic/{topic}")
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

            return JsonConvert.DeserializeObject<ChatModels.ApiCreateTopicResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a group chat topic</summary>
        /// <remarks>
        /// <para>Delete topic in a namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:TOPIC [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>topic: Topic ID that receives the chat</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a group chat topic
        // DELETE /chat/admin/namespaces/{namespace}/topic/{topic}
        public async Task<ChatModels.MessageActionDeleteTopicResult> DeleteAsync(
            AdminTopicsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/chat/admin/namespaces/{namespace}/topic/{topic}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("topic", req.Topic)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChatModels.MessageActionDeleteTopicResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Bans users from a group topic</summary>
        /// <remarks>
        /// <para>Ban users in some topic. banned user not assigned to shard for channel topic, and cannot send and query chat.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:TOPIC [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>topic: Topic ID that receives the chat</description></item>
        /// </list>
        /// </remarks>
        // BanMembers — Bans users from a group topic
        // POST /chat/admin/namespaces/{namespace}/topic/{topic}/ban-members
        public async Task<ChatModels.ModelsBanTopicMemberResult> BanMembersAsync(
            AdminTopicsBanMembersRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/chat/admin/namespaces/{namespace}/topic/{topic}/ban-members")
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

            return JsonConvert.DeserializeObject<ChatModels.ModelsBanTopicMemberResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves details of a channel topic</summary>
        /// <remarks>
        /// <para>Returns configuration and metadata for the specified channel topic, including its settings and current state.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:TOPIC [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>topic: Unique identifier of the topic.</description></item>
        /// </list>
        /// </remarks>
        // GetChannelInfo — Retrieves details of a channel topic
        // GET /chat/admin/namespaces/{namespace}/topic/{topic}/channel
        public async Task<ChatModels.ModelsChannelTopicResponse> GetChannelInfoAsync(
            AdminTopicsGetChannelInfoRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/chat/admin/namespaces/{namespace}/topic/{topic}/channel")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("topic", req.Topic)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChatModels.ModelsChannelTopicResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Sends a system message to a group topic</summary>
        /// <remarks>
        /// <para>Send message to chat topic as system.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:TOPIC [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>topic: Topic ID that receives the chat</description></item>
        /// </list>
        /// </remarks>
        // Send — Sends a system message to a group topic
        // POST /chat/admin/namespaces/{namespace}/topic/{topic}/chats
        public async Task<ChatModels.ModelsChatMessageResponse> SendAsync(
            AdminTopicsSendRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/chat/admin/namespaces/{namespace}/topic/{topic}/chats")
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

            return JsonConvert.DeserializeObject<ChatModels.ModelsChatMessageResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a chat message from a topic</summary>
        /// <remarks>
        /// <para>Delete chat.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:TOPIC [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>chatId: Chat ID od the chat</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>topic: Topic ID of the chat</description></item>
        /// </list>
        /// </remarks>
        // DeleteMessage — Deletes a chat message from a topic
        // DELETE /chat/admin/namespaces/{namespace}/topic/{topic}/chats/{chatId}
        public async Task DeleteMessageAsync(
            AdminTopicsDeleteMessageRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/chat/admin/namespaces/{namespace}/topic/{topic}/chats/{chatId}")
                .WithPathParam("chatId", req.ChatId)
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

        /// <summary>Lists members of a topic</summary>
        /// <remarks>
        /// <para>Lists members of a topic. Supports offset/limit pagination.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:TOPIC [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>topic: Unique identifier of the topic.</description></item>
        /// <item><description>isBanned: Only show banned member</description></item>
        /// <item><description>isModerator: Only show moderator member</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>shardId: Filters results to members on the specified shard.</description></item>
        /// </list>
        /// </remarks>
        // ListMembers — Lists members of a topic
        // GET /chat/admin/namespaces/{namespace}/topic/{topic}/members
        public async Task<ChatModels.ModelsTopicMemberWithPaginationResponse> ListMembersAsync(
            AdminTopicsListMembersRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/chat/admin/namespaces/{namespace}/topic/{topic}/members")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("topic", req.Topic)
                .WithBearerToken(ct)
                .WithQueryParamOptional("isBanned", req.IsBanned?.ToString().ToLower())
                .WithQueryParamOptional("isModerator", req.IsModerator?.ToString().ToLower())
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("shardId", req.ShardId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChatModels.ModelsTopicMemberWithPaginationResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists shards for a topic</summary>
        /// <remarks>
        /// <para>Get shard list from topic.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:TOPIC [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>topic: Unique identifier of the topic.</description></item>
        /// </list>
        /// </remarks>
        // ListShards — Lists shards for a topic
        // GET /chat/admin/namespaces/{namespace}/topic/{topic}/shards
        public async Task<List<string>> ListShardsAsync(
            AdminTopicsListShardsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/chat/admin/namespaces/{namespace}/topic/{topic}/shards")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("topic", req.Topic)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<string>>(Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Unbans users from a group topic</summary>
        /// <remarks>
        /// <para>Unban users in some topic.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:TOPIC [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>topic: Topic ID that receives the chat</description></item>
        /// </list>
        /// </remarks>
        // UnbanMembers — Unbans users from a group topic
        // POST /chat/admin/namespaces/{namespace}/topic/{topic}/unban-members
        public async Task<ChatModels.ModelsUnbanTopicMemberResult> UnbanMembersAsync(
            AdminTopicsUnbanMembersRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/chat/admin/namespaces/{namespace}/topic/{topic}/unban-members")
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

            return JsonConvert.DeserializeObject<ChatModels.ModelsUnbanTopicMemberResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Adds a user to a topic</summary>
        /// <remarks>
        /// <para>Add new member for topic in a namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:TOPIC [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>topic: Topic ID that will added user to</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // AddMember — Adds a user to a topic
        // POST /chat/admin/namespaces/{namespace}/topic/{topic}/user/{userId}
        public async Task<ChatModels.MessageActionAddUserToTopicResult> AddMemberAsync(
            AdminTopicsAddMemberRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/chat/admin/namespaces/{namespace}/topic/{topic}/user/{userId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("topic", req.Topic)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChatModels.MessageActionAddUserToTopicResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Removes a user from a topic</summary>
        /// <remarks>
        /// <para>Remove member from topic in a namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:TOPIC [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>topic: Topic ID that will removed user from</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // RemoveMember — Removes a user from a topic
        // DELETE /chat/admin/namespaces/{namespace}/topic/{topic}/user/{userId}
        public async Task<ChatModels.MessageActionAddUserToTopicResult> RemoveMemberAsync(
            AdminTopicsRemoveMemberRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/chat/admin/namespaces/{namespace}/topic/{topic}/user/{userId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("topic", req.Topic)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChatModels.MessageActionAddUserToTopicResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists topics in a namespace</summary>
        /// <remarks>
        /// <para>Lists topics in a namespace. Supports offset/limit pagination.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:TOPIC [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>includeMembers: Include topic's members</description></item>
        /// <item><description>includePastMembers: Include past members (user that had left topic)</description></item>
        /// <item><description>includePastTopics: Includes soft-deleted topics in the results.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>topic: Filters results to the specified topic ID.</description></item>
        /// <item><description>topicSubType: Filters results to topics with the specified sub-type.</description></item>
        /// <item><description>topicType: Filters results to topics with the specified type.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // List — Lists topics in a namespace
        // GET /chat/admin/namespaces/{namespace}/topics
        public async Task<List<ChatModels.ModelsTopicInfo>> ListAsync(
            AdminTopicsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/chat/admin/namespaces/{namespace}/topics")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("includeMembers", req.IncludeMembers?.ToString().ToLower())
                .WithQueryParamOptional("includePastMembers", req.IncludePastMembers?.ToString().ToLower())
                .WithQueryParamOptional("includePastTopics", req.IncludePastTopics?.ToString().ToLower())
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("topic", req.Topic)
                .WithQueryParamOptional("topicSubType", req.TopicSubType)
                .WithQueryParamOptional("topicType", req.TopicType)
                .WithQueryParamOptional("userId", req.UserId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<ChatModels.ModelsTopicInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists topics a user belongs to</summary>
        /// <remarks>
        /// <para>Lists topics a user belongs to in a namespace. Supports offset/limit pagination.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:TOPIC [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>includePastTopics: When true will include topics that user already left</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>topicSubType: Filters results to topics with the specified sub-type.</description></item>
        /// <item><description>topicType: Filters results to topics with the specified type.</description></item>
        /// </list>
        /// </remarks>
        // ListJoined — Lists topics a user belongs to
        // GET /chat/admin/namespaces/{namespace}/users/{userId}/topics
        public async Task<List<ChatModels.ModelsUsersTopic>> ListJoinedAsync(
            AdminTopicsListJoinedRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/chat/admin/namespaces/{namespace}/users/{userId}/topics")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("includePastTopics", req.IncludePastTopics?.ToString().ToLower())
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("topicSubType", req.TopicSubType)
                .WithQueryParamOptional("topicType", req.TopicType)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<ChatModels.ModelsUsersTopic>>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}