// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.



using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using AccelByte.SDK.WsUtil;

namespace AccelByte.SDK.Services.Chat
{
    /// <summary>
    /// Manages the WebSocket connection to AccelByte Chat.
    /// Wire format: JSON-RPC 2.0 with CaSr/CaEd fragment framing.
    /// </summary>
    public class ChatWsService : IAccelByteManagedService
    {
        private readonly AccelByteInstance    sdk;
        private readonly IWebSocketConnection conn;
        private readonly FragmentAssembler    assembler;
        private readonly object               pendingLock = new object();
        private readonly Dictionary<string, TaskCompletionSource<JToken>> pending
            = new Dictionary<string, TaskCompletionSource<JToken>>();

        private readonly object sessionLock = new object();
        private string sessionId;

        private static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(10);

        // ── Lifecycle buses ────────────────────────────────────────────────────
        public EventBus<Unit>     OnConnect    { get; } = new EventBus<Unit>();
        public EventBus<Unit>     OnDisconnect { get; } = new EventBus<Unit>();

        // ── Notification buses ─────────────────────────────────────────────────
        public EventBus<Expected<ConnectedNotif>> OnConnectedNotif { get; } = new EventBus<Expected<ConnectedNotif>>();
        public EventBus<Expected<DisconnectedNotif>> OnDisconnectedNotif { get; } = new EventBus<Expected<DisconnectedNotif>>();
        public EventBus<Expected<AddedToTopicNotif>> OnAddedToTopicNotif { get; } = new EventBus<Expected<AddedToTopicNotif>>();
        public EventBus<Expected<RemovedFromTopicNotif>> OnRemovedFromTopicNotif { get; } = new EventBus<Expected<RemovedFromTopicNotif>>();
        public EventBus<Expected<TopicDeletedNotif>> OnTopicDeletedNotif { get; } = new EventBus<Expected<TopicDeletedNotif>>();
        public EventBus<Expected<NewChatNotif>> OnNewChatNotif { get; } = new EventBus<Expected<NewChatNotif>>();
        public EventBus<Expected<ReadChatNotif>> OnReadChatNotif { get; } = new EventBus<Expected<ReadChatNotif>>();
        public EventBus<Expected<BanChatNotif>> OnBanChatNotif { get; } = new EventBus<Expected<BanChatNotif>>();
        public EventBus<Expected<UnbanChatNotif>> OnUnbanChatNotif { get; } = new EventBus<Expected<UnbanChatNotif>>();
        public EventBus<Expected<TopicBanChatNotif>> OnTopicBanChatNotif { get; } = new EventBus<Expected<TopicBanChatNotif>>();
        public EventBus<Expected<TopicUnbanChatNotif>> OnTopicUnbanChatNotif { get; } = new EventBus<Expected<TopicUnbanChatNotif>>();
        public EventBus<Expected<TopicUpdatedNotif>> OnTopicUpdatedNotif { get; } = new EventBus<Expected<TopicUpdatedNotif>>();
        public EventBus<Expected<UserMutedNotif>> OnUserMutedNotif { get; } = new EventBus<Expected<UserMutedNotif>>();
        public EventBus<Expected<UserUnmutedNotif>> OnUserUnmutedNotif { get; } = new EventBus<Expected<UserUnmutedNotif>>();
        public EventBus<Expected<NewSystemMessageNotif>> OnNewSystemMessageNotif { get; } = new EventBus<Expected<NewSystemMessageNotif>>();
        public EventBus<Expected<ServerShutdownNotif>> OnServerShutdownNotif { get; } = new EventBus<Expected<ServerShutdownNotif>>();

        public ChatWsService(AccelByteInstance sdkInstance, IWebSocketConnection wsConn)
        {
            sdk  = sdkInstance;
            conn = wsConn;
            assembler = new FragmentAssembler(JsonRpcFrame.Start, JsonRpcFrame.End);
            conn.AddMessageListener("chat", msg =>
            {
                if (msg.IsBinary) return;
                var (payload, complete) = assembler.Process(msg.Text);
                if (complete) Dispatch(payload);
            });
        }

        /// <summary>Creates the service on its own connection (one connection per service). Does not touch the obsolete shared <c>sdk.WebSocket</c>.</summary>
        public static ChatWsService Create(AccelByteInstance sdkInstance)
            => new ChatWsService(sdkInstance, new DefaultWebSocketConnection());

        // ── Lifecycle ──────────────────────────────────────────────────────────

        /// <summary>Opens the WebSocket connection with auth and session headers.</summary>
        /// <param name="ct">Cancellation token.</param>
        /// <param name="extraHeaders">
        /// Optional additional headers merged into the WS handshake (e.g. "Entitlement" token).
        /// Caller-supplied values override SDK-built headers with the same key.
        /// </param>
        public async Task ConnectAsync(CancellationToken ct = default, Dictionary<string, string> extraHeaders = null)
        {
            string token = await sdk.Credentials.GetValidTokenAsync(ct).ConfigureAwait(false);
            var headers = new Dictionary<string, string>
            {
                ["Authorization"] = "Bearer " + token,
            };
            string sid;
            lock (sessionLock) sid = sessionId;
            if (!string.IsNullOrEmpty(sid))
                headers["X-Ab-LobbySessionId"] = sid;
            headers["X-Ab-RpcEnvelopeStart"] = JsonRpcFrame.Start;
            headers["X-Ab-RpcEnvelopeEnd"]   = JsonRpcFrame.End;
            if (extraHeaders != null)
                foreach (var kv in extraHeaders)
                    headers[kv.Key] = kv.Value;
            string wsUrl = BuildWsUrl("/chat/");
            await conn.ConnectAsync(wsUrl, headers, ct).ConfigureAwait(false);
            OnConnect.Publish(Unit.Value);
        }

        /// <summary>Performs a graceful WebSocket close.</summary>
        public async Task DisconnectAsync()
        {
            await conn.CloseAsync(default).ConfigureAwait(false);
            OnDisconnect.Publish(Unit.Value);
        }

        /// <summary>Session ID received from the server after connect (if any).</summary>
        public string SessionId { get { lock (sessionLock) return sessionId; } }

        // ── Dispatcher ─────────────────────────────────────────────────────────

        private void Dispatch(string raw)
        {
            JsonRpcEnvelope env;
            try { env = JsonRpc.Parse(raw); }
            catch (System.Exception ex)
            {
                OnConnectedNotif.Publish(Expected<ConnectedNotif>.Fail(new WsError(ex.Message)));
                OnDisconnectedNotif.Publish(Expected<DisconnectedNotif>.Fail(new WsError(ex.Message)));
                OnAddedToTopicNotif.Publish(Expected<AddedToTopicNotif>.Fail(new WsError(ex.Message)));
                OnRemovedFromTopicNotif.Publish(Expected<RemovedFromTopicNotif>.Fail(new WsError(ex.Message)));
                OnTopicDeletedNotif.Publish(Expected<TopicDeletedNotif>.Fail(new WsError(ex.Message)));
                OnNewChatNotif.Publish(Expected<NewChatNotif>.Fail(new WsError(ex.Message)));
                OnReadChatNotif.Publish(Expected<ReadChatNotif>.Fail(new WsError(ex.Message)));
                OnBanChatNotif.Publish(Expected<BanChatNotif>.Fail(new WsError(ex.Message)));
                OnUnbanChatNotif.Publish(Expected<UnbanChatNotif>.Fail(new WsError(ex.Message)));
                OnTopicBanChatNotif.Publish(Expected<TopicBanChatNotif>.Fail(new WsError(ex.Message)));
                OnTopicUnbanChatNotif.Publish(Expected<TopicUnbanChatNotif>.Fail(new WsError(ex.Message)));
                OnTopicUpdatedNotif.Publish(Expected<TopicUpdatedNotif>.Fail(new WsError(ex.Message)));
                OnUserMutedNotif.Publish(Expected<UserMutedNotif>.Fail(new WsError(ex.Message)));
                OnUserUnmutedNotif.Publish(Expected<UserUnmutedNotif>.Fail(new WsError(ex.Message)));
                OnNewSystemMessageNotif.Publish(Expected<NewSystemMessageNotif>.Fail(new WsError(ex.Message)));
                OnServerShutdownNotif.Publish(Expected<ServerShutdownNotif>.Fail(new WsError(ex.Message)));
                return;
            }

            // Response (has id) → route to pending TCS.
            if (!string.IsNullOrEmpty(env.Id))
            {
                TaskCompletionSource<JToken> tcs;
                lock (pendingLock) pending.TryGetValue(env.Id, out tcs);
                if (tcs != null)
                {
                    if (env.Error != null && env.Error.Type != JTokenType.Null)
                        tcs.TrySetException(new Exception("Chat RPC error " + env.Error["code"] + ": " + env.Error["message"]));
                    else
                        tcs.TrySetResult(env.Result);
                }
                return;
            }

            // Server-pushed notification — dispatch by method name.
            switch (env.Method)
            {
                case "eventConnected":
                    var cn = env.Params?.ToObject<ConnectedNotif>() ?? new ConnectedNotif();
                    if (!string.IsNullOrEmpty(cn.SessionId))
                        lock (sessionLock) sessionId = cn.SessionId;
                    OnConnectedNotif.Publish(Expected<ConnectedNotif>.Ok(cn));
                    break;
                case "eventDisconnected":
                    OnDisconnectedNotif.Publish(Expected<DisconnectedNotif>.Ok(env.Params?.ToObject<DisconnectedNotif>() ?? new DisconnectedNotif()));
                    break;
                case "eventAddedToTopic":
                    OnAddedToTopicNotif.Publish(Expected<AddedToTopicNotif>.Ok(env.Params?.ToObject<AddedToTopicNotif>() ?? new AddedToTopicNotif()));
                    break;
                case "eventRemovedFromTopic":
                    OnRemovedFromTopicNotif.Publish(Expected<RemovedFromTopicNotif>.Ok(env.Params?.ToObject<RemovedFromTopicNotif>() ?? new RemovedFromTopicNotif()));
                    break;
                case "eventTopicDeleted":
                    OnTopicDeletedNotif.Publish(Expected<TopicDeletedNotif>.Ok(env.Params?.ToObject<TopicDeletedNotif>() ?? new TopicDeletedNotif()));
                    break;
                case "eventNewChat":
                    OnNewChatNotif.Publish(Expected<NewChatNotif>.Ok(env.Params?.ToObject<NewChatNotif>() ?? new NewChatNotif()));
                    break;
                case "eventReadChat":
                    OnReadChatNotif.Publish(Expected<ReadChatNotif>.Ok(env.Params?.ToObject<ReadChatNotif>() ?? new ReadChatNotif()));
                    break;
                case "eventBanChat":
                    OnBanChatNotif.Publish(Expected<BanChatNotif>.Ok(env.Params?.ToObject<BanChatNotif>() ?? new BanChatNotif()));
                    break;
                case "eventUnbanChat":
                    OnUnbanChatNotif.Publish(Expected<UnbanChatNotif>.Ok(env.Params?.ToObject<UnbanChatNotif>() ?? new UnbanChatNotif()));
                    break;
                case "eventTopicBanChat":
                    OnTopicBanChatNotif.Publish(Expected<TopicBanChatNotif>.Ok(env.Params?.ToObject<TopicBanChatNotif>() ?? new TopicBanChatNotif()));
                    break;
                case "eventTopicUnbanChat":
                    OnTopicUnbanChatNotif.Publish(Expected<TopicUnbanChatNotif>.Ok(env.Params?.ToObject<TopicUnbanChatNotif>() ?? new TopicUnbanChatNotif()));
                    break;
                case "eventTopicUpdated":
                    OnTopicUpdatedNotif.Publish(Expected<TopicUpdatedNotif>.Ok(env.Params?.ToObject<TopicUpdatedNotif>() ?? new TopicUpdatedNotif()));
                    break;
                case "eventUserMuted":
                    OnUserMutedNotif.Publish(Expected<UserMutedNotif>.Ok(env.Params?.ToObject<UserMutedNotif>() ?? new UserMutedNotif()));
                    break;
                case "eventUserUnmuted":
                    OnUserUnmutedNotif.Publish(Expected<UserUnmutedNotif>.Ok(env.Params?.ToObject<UserUnmutedNotif>() ?? new UserUnmutedNotif()));
                    break;
                case "eventNewSystemMessage":
                    OnNewSystemMessageNotif.Publish(Expected<NewSystemMessageNotif>.Ok(env.Params?.ToObject<NewSystemMessageNotif>() ?? new NewSystemMessageNotif()));
                    break;
                case "eventServerShutdown":
                    OnServerShutdownNotif.Publish(Expected<ServerShutdownNotif>.Ok(env.Params?.ToObject<ServerShutdownNotif>() ?? new ServerShutdownNotif()));
                    break;
                default:
                    sdk.Debugger.Warn($"[ChatWs] unknown method: {env.Method}");
                    break;
            }
        }

        // ── Send helper (JSON-RPC 2.0) ─────────────────────────────────────────

        private async Task<JToken> SendRpcAsync(string method, object parameters, CancellationToken ct = default)
        {
            string id  = JsonRpc.NewId();
            var    tcs = new TaskCompletionSource<JToken>(TaskCreationOptions.RunContinuationsAsynchronously);
            lock (pendingLock) pending[id] = tcs;
            try
            {
                string raw = JsonRpc.Encode(id, method, parameters);
                await conn.SendAsync(raw, ct).ConfigureAwait(false);
                using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
                cts.CancelAfter(DefaultTimeout);
                cts.Token.Register(() => tcs.TrySetCanceled());
                return await tcs.Task.ConfigureAwait(false);
            }
            finally { lock (pendingLock) pending.Remove(id); }
        }

        private async Task<T> SendRpcAsync<T>(string method, object parameters, CancellationToken ct = default)
        {
            var result = await SendRpcAsync(method, parameters, ct).ConfigureAwait(false);
            if (result == null || result.Type == JTokenType.Null) return default;
            return result.ToObject<T>();
        }

        // ── Request methods ────────────────────────────────────────────────────


        // ---- Lifecycle ----

        public Task<RefreshTokenResponse> RefreshTokenAsync(WsRefreshTokenRequest req, CancellationToken ct = default)
            => SendRpcAsync<RefreshTokenResponse>("actionRefreshToken", req, ct);


        // ---- Config ----

        public Task<GetUserConfigResponse> GetUserConfigAsync(CancellationToken ct = default)
            => SendRpcAsync<GetUserConfigResponse>("actionGetUserConfig", null, ct);


        // ---- Config ----

        public Task<SetUserConfigResponse> SetUserConfigAsync(WsSetUserConfigRequest req, CancellationToken ct = default)
            => SendRpcAsync<SetUserConfigResponse>("actionSetUserConfig", req, ct);


        // ---- Topic ----

        public Task<CreateTopicResponse> CreateTopicAsync(WsCreateTopicRequest req, CancellationToken ct = default)
            => SendRpcAsync<CreateTopicResponse>("actionCreateTopic", req, ct);


        // ---- Topic ----

        public Task<JoinTopicResponse> JoinTopicAsync(WsJoinTopicRequest req, CancellationToken ct = default)
            => SendRpcAsync<JoinTopicResponse>("actionJoinTopic", req, ct);


        // ---- Topic ----

        public Task<QuitTopicResponse> QuitTopicAsync(WsQuitTopicRequest req, CancellationToken ct = default)
            => SendRpcAsync<QuitTopicResponse>("actionQuitTopic", req, ct);


        // ---- Topic ----

        public Task<DeleteTopicResponse> DeleteTopicAsync(WsDeleteTopicRequest req, CancellationToken ct = default)
            => SendRpcAsync<DeleteTopicResponse>("actionDeleteTopic", req, ct);


        // ---- Topic ----

        public Task<QueryGroupTopicResponse> QueryGroupTopicAsync(WsQueryGroupTopicRequest req, CancellationToken ct = default)
            => SendRpcAsync<QueryGroupTopicResponse>("actionQueryGroupTopic", req, ct);


        // ---- Topic ----

        public Task<QueryPersonalTopicResponse> QueryPersonalTopicAsync(WsQueryPersonalTopicRequest req, CancellationToken ct = default)
            => SendRpcAsync<QueryPersonalTopicResponse>("actionQueryPersonalTopic", req, ct);


        // ---- Topic ----

        public Task<QueryTopicResponse> QueryTopicAsync(WsQueryTopicRequest req, CancellationToken ct = default)
            => SendRpcAsync<QueryTopicResponse>("actionQueryTopic", req, ct);


        // ---- Topic ----

        public Task<QueryTopicByIdResponse> QueryTopicByIdAsync(WsQueryTopicByIdRequest req, CancellationToken ct = default)
            => SendRpcAsync<QueryTopicByIdResponse>("actionQueryTopicById", req, ct);


        // ---- Chat ----

        public Task<SendChatResponse> SendChatAsync(WsSendChatRequest req, CancellationToken ct = default)
            => SendRpcAsync<SendChatResponse>("sendChat", req, ct);


        // ---- Chat ----

        public Task<QueryChatResponse> QueryChatAsync(WsQueryChatRequest req, CancellationToken ct = default)
            => SendRpcAsync<QueryChatResponse>("queryChat", req, ct);


        // ---- Chat ----

        public Task<ReadChatResponse> ReadChatAsync(WsReadChatRequest req, CancellationToken ct = default)
            => SendRpcAsync<ReadChatResponse>("readChat", req, ct);


        // ---- Moderation ----

        public Task<BlockUserResponse> BlockUserAsync(WsBlockUserRequest req, CancellationToken ct = default)
            => SendRpcAsync<BlockUserResponse>("actionBlockUser", req, ct);


        // ---- Moderation ----

        public Task<UnblockUserResponse> UnblockUserAsync(WsUnblockUserRequest req, CancellationToken ct = default)
            => SendRpcAsync<UnblockUserResponse>("actionUnblockUser", req, ct);


        // ---- SystemMessage ----

        public Task<QuerySystemMessageResponse> QuerySystemMessageAsync(WsQuerySystemMessageRequest req, CancellationToken ct = default)
            => SendRpcAsync<QuerySystemMessageResponse>("actionQuerySystemMessage", req, ct);


        // ---- SystemMessage ----

        public Task<UpdateSystemMessagesResponse> UpdateSystemMessagesAsync(WsUpdateSystemMessagesRequest req, CancellationToken ct = default)
            => SendRpcAsync<UpdateSystemMessagesResponse>("actionUpdateSystemMessages", req, ct);


        // ---- SystemMessage ----

        public Task<DeleteSystemMessagesResponse> DeleteSystemMessagesAsync(WsDeleteSystemMessagesRequest req, CancellationToken ct = default)
            => SendRpcAsync<DeleteSystemMessagesResponse>("actionDeleteSystemMessages", req, ct);


        // ---- SystemMessage ----

        public Task<GetSystemMessageStatsResponse> GetSystemMessageStatsAsync(CancellationToken ct = default)
            => SendRpcAsync<GetSystemMessageStatsResponse>("actionGetSystemMessageStats", null, ct);


        // ---- Topic ----

        public Task<UpdateTopicResponse> UpdateTopicAsync(WsUpdateTopicRequest req, CancellationToken ct = default)
            => SendRpcAsync<UpdateTopicResponse>("actionUpdateTopic", req, ct);


        // ---- Topic ----

        public Task<AddUserToTopicResponse> AddUserToTopicAsync(WsAddUserToTopicRequest req, CancellationToken ct = default)
            => SendRpcAsync<AddUserToTopicResponse>("actionAddUserToTopic", req, ct);


        // ---- Topic ----

        public Task<RemoveUserFromTopicResponse> RemoveUserFromTopicAsync(WsRemoveUserFromTopicRequest req, CancellationToken ct = default)
            => SendRpcAsync<RemoveUserFromTopicResponse>("actionRemoveUserFromTopic", req, ct);


        // ---- Topic ----

        public Task<QueryPublicGroupTopicResponse> QueryPublicGroupTopicAsync(WsQueryPublicGroupTopicRequest req, CancellationToken ct = default)
            => SendRpcAsync<QueryPublicGroupTopicResponse>("actionQueryPublicGroupTopic", req, ct);


        // ---- SystemMessage ----

        public Task<SyncSystemMessageResponse> SyncSystemMessageAsync(CancellationToken ct = default)
            => SendRpcAsync<SyncSystemMessageResponse>("actionSyncSystemMessage", null, ct);


        // ---- Lifecycle ----

        public Task<DisconnectResponse> DisconnectRequestAsync(CancellationToken ct = default)
            => SendRpcAsync<DisconnectResponse>("actionDisconnect", null, ct);


        // ── Helpers ────────────────────────────────────────────────────────────

        private string BuildWsUrl(string path)
        {
            // service_urls override (Settings-Spec section 4), http(s) mapped to ws(s).
            return sdk.Config.ResolveServiceUrl(sdk.Config.BaseURL().TrimEnd('/') + path, webSocket: true);
        }
    }

    // ── Request types ──────────────────────────────────────────────────────────

    public class WsRefreshTokenRequest
    {
        [JsonProperty("token")]
        public string Token { get; set; }
    }

    public class WsSetUserConfigRequest
    {
        [JsonProperty("config")]
        public Dictionary<string, object> Config { get; set; }
    }

    public class WsCreateTopicRequest
    {
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        [JsonProperty("type")]
        public string Type { get; set; }
        [JsonProperty("name")]
        public string? Name { get; set; }
        [JsonProperty("members")]
        public List<string> Members { get; set; }
        [JsonProperty("admins")]
        public List<string>? Admins { get; set; }
        [JsonProperty("isJoinable")]
        public bool? IsJoinable { get; set; }
        [JsonProperty("isChannel")]
        public bool? IsChannel { get; set; }
        [JsonProperty("shardLimit")]
        public long? ShardLimit { get; set; }
    }

    public class WsJoinTopicRequest
    {
        [JsonProperty("topicId")]
        public string TopicId { get; set; }
    }

    public class WsQuitTopicRequest
    {
        [JsonProperty("topicId")]
        public string TopicId { get; set; }
    }

    public class WsDeleteTopicRequest
    {
        [JsonProperty("topicId")]
        public string TopicId { get; set; }
    }

    public class WsQueryGroupTopicRequest
    {
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        [JsonProperty("keyword")]
        public string? Keyword { get; set; }
        [JsonProperty("offset")]
        public long? Offset { get; set; }
        [JsonProperty("limit")]
        public long? Limit { get; set; }
    }

    public class WsQueryPersonalTopicRequest
    {
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        [JsonProperty("keyword")]
        public string? Keyword { get; set; }
        [JsonProperty("offset")]
        public long? Offset { get; set; }
        [JsonProperty("limit")]
        public long? Limit { get; set; }
    }

    public class WsQueryTopicRequest
    {
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        [JsonProperty("keyword")]
        public string? Keyword { get; set; }
        [JsonProperty("offset")]
        public long? Offset { get; set; }
        [JsonProperty("limit")]
        public long? Limit { get; set; }
    }

    public class WsQueryTopicByIdRequest
    {
        [JsonProperty("topicId")]
        public string TopicId { get; set; }
    }

    public class WsSendChatRequest
    {
        [JsonProperty("topicId")]
        public string TopicId { get; set; }
        [JsonProperty("message")]
        public string Message { get; set; }
        [JsonProperty("metadata")]
        public Dictionary<string, object>? Metadata { get; set; }
    }

    public class WsQueryChatRequest
    {
        [JsonProperty("topicId")]
        public string TopicId { get; set; }
        [JsonProperty("limit")]
        public long? Limit { get; set; }
        [JsonProperty("lastChatCreatedAt")]
        public long? LastChatCreatedAt { get; set; }
    }

    public class WsReadChatRequest
    {
        [JsonProperty("chatIds")]
        public List<string> ChatIds { get; set; }
    }

    public class WsBlockUserRequest
    {
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    public class WsUnblockUserRequest
    {
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    public class WsQuerySystemMessageRequest
    {
        [JsonProperty("unreadOnly")]
        public bool? UnreadOnly { get; set; }
        [JsonProperty("startCreatedAt")]
        public long? StartCreatedAt { get; set; }
        [JsonProperty("endCreatedAt")]
        public long? EndCreatedAt { get; set; }
        [JsonProperty("category")]
        public string? Category { get; set; }
        [JsonProperty("offset")]
        public long? Offset { get; set; }
        [JsonProperty("limit")]
        public long? Limit { get; set; }
    }

    public class WsUpdateSystemMessagesRequest
    {
        [JsonProperty("data")]
        public List<object> Data { get; set; }
    }

    public class WsDeleteSystemMessagesRequest
    {
        [JsonProperty("messageIds")]
        public List<string> MessageIds { get; set; }
    }

    public class WsUpdateTopicRequest
    {
        [JsonProperty("topicId")]
        public string TopicId { get; set; }
        [JsonProperty("name")]
        public string? Name { get; set; }
        [JsonProperty("isJoinable")]
        public bool? IsJoinable { get; set; }
    }

    public class WsAddUserToTopicRequest
    {
        [JsonProperty("topicId")]
        public string TopicId { get; set; }
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    public class WsRemoveUserFromTopicRequest
    {
        [JsonProperty("topicId")]
        public string TopicId { get; set; }
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    public class WsQueryPublicGroupTopicRequest
    {
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        [JsonProperty("keyword")]
        public string? Keyword { get; set; }
        [JsonProperty("offset")]
        public long? Offset { get; set; }
        [JsonProperty("limit")]
        public long? Limit { get; set; }
    }

    // ── Response types ─────────────────────────────────────────────────────────

    public class RefreshTokenResponse
    {
    }

    public class GetUserConfigResponse
    {
        [JsonProperty("processed")]
        public long? Processed { get; set; }
        [JsonProperty("config")]
        public Dictionary<string, object>? Config { get; set; }
    }

    public class SetUserConfigResponse
    {
        [JsonProperty("processed")]
        public long? Processed { get; set; }
    }

    public class CreateTopicResponse
    {
        [JsonProperty("processed")]
        public long? Processed { get; set; }
        [JsonProperty("topicId")]
        public string? TopicId { get; set; }
    }

    public class JoinTopicResponse
    {
        [JsonProperty("processed")]
        public long? Processed { get; set; }
        [JsonProperty("topicId")]
        public string? TopicId { get; set; }
    }

    public class QuitTopicResponse
    {
        [JsonProperty("processed")]
        public long? Processed { get; set; }
        [JsonProperty("topicId")]
        public string? TopicId { get; set; }
    }

    public class DeleteTopicResponse
    {
        [JsonProperty("processed")]
        public long? Processed { get; set; }
        [JsonProperty("topicId")]
        public string? TopicId { get; set; }
    }

    public class QueryGroupTopicResponse
    {
        [JsonProperty("processed")]
        public long? Processed { get; set; }
        [JsonProperty("data")]
        public List<object>? Data { get; set; }
    }

    public class QueryPersonalTopicResponse
    {
        [JsonProperty("processed")]
        public long? Processed { get; set; }
        [JsonProperty("data")]
        public List<object>? Data { get; set; }
    }

    public class QueryTopicResponse
    {
        [JsonProperty("processed")]
        public long? Processed { get; set; }
        [JsonProperty("data")]
        public List<object>? Data { get; set; }
    }

    public class QueryTopicByIdResponse
    {
        [JsonProperty("processed")]
        public long? Processed { get; set; }
        [JsonProperty("data")]
        public Dictionary<string, object>? Data { get; set; }
    }

    public class SendChatResponse
    {
        [JsonProperty("processed")]
        public long? Processed { get; set; }
        [JsonProperty("topicId")]
        public string? TopicId { get; set; }
        [JsonProperty("chatId")]
        public string? ChatId { get; set; }
        [JsonProperty("metadata")]
        public Dictionary<string, object>? Metadata { get; set; }
    }

    public class QueryChatResponse
    {
        [JsonProperty("processed")]
        public long? Processed { get; set; }
        [JsonProperty("data")]
        public List<object>? Data { get; set; }
    }

    public class ReadChatResponse
    {
        [JsonProperty("processed")]
        public long? Processed { get; set; }
    }

    public class BlockUserResponse
    {
        [JsonProperty("processed")]
        public long? Processed { get; set; }
        [JsonProperty("userId")]
        public string? UserId { get; set; }
    }

    public class UnblockUserResponse
    {
        [JsonProperty("processed")]
        public long? Processed { get; set; }
        [JsonProperty("userId")]
        public string? UserId { get; set; }
    }

    public class QuerySystemMessageResponse
    {
        [JsonProperty("data")]
        public List<object>? Data { get; set; }
    }

    public class UpdateSystemMessagesResponse
    {
        [JsonProperty("processed")]
        public long? Processed { get; set; }
    }

    public class DeleteSystemMessagesResponse
    {
        [JsonProperty("processed")]
        public long? Processed { get; set; }
    }

    public class GetSystemMessageStatsResponse
    {
        [JsonProperty("oldestUnread")]
        public long? OldestUnread { get; set; }
        [JsonProperty("unread")]
        public long? Unread { get; set; }
    }

    public class UpdateTopicResponse
    {
        [JsonProperty("processed")]
        public long? Processed { get; set; }
        [JsonProperty("topicId")]
        public string? TopicId { get; set; }
    }

    public class AddUserToTopicResponse
    {
        [JsonProperty("processed")]
        public long? Processed { get; set; }
        [JsonProperty("topicId")]
        public string? TopicId { get; set; }
        [JsonProperty("userId")]
        public string? UserId { get; set; }
    }

    public class RemoveUserFromTopicResponse
    {
        [JsonProperty("processed")]
        public long? Processed { get; set; }
        [JsonProperty("topicId")]
        public string? TopicId { get; set; }
        [JsonProperty("userId")]
        public string? UserId { get; set; }
    }

    public class QueryPublicGroupTopicResponse
    {
        [JsonProperty("processed")]
        public long? Processed { get; set; }
        [JsonProperty("data")]
        public List<object>? Data { get; set; }
    }

    public class SyncSystemMessageResponse
    {
        [JsonProperty("processed")]
        public long? Processed { get; set; }
    }

    public class DisconnectResponse
    {
    }

    // ── Notification types ─────────────────────────────────────────────────────


    public class ConnectedNotif
    {
        [JsonProperty("sessionId")]
        public string? SessionId { get; set; }
    }


    public class DisconnectedNotif
    {
    }


    public class AddedToTopicNotif
    {
        [JsonProperty("type")]
        public string? Type { get; set; }
        [JsonProperty("name")]
        public string? Name { get; set; }
        [JsonProperty("topicId")]
        public string? TopicId { get; set; }
        [JsonProperty("senderId")]
        public string? SenderId { get; set; }
        [JsonProperty("isChannel")]
        public bool? IsChannel { get; set; }
    }


    public class RemovedFromTopicNotif
    {
        [JsonProperty("type")]
        public string? Type { get; set; }
        [JsonProperty("name")]
        public string? Name { get; set; }
        [JsonProperty("topicId")]
        public string? TopicId { get; set; }
        [JsonProperty("senderId")]
        public string? SenderId { get; set; }
        [JsonProperty("isChannel")]
        public bool? IsChannel { get; set; }
    }


    public class TopicDeletedNotif
    {
        [JsonProperty("name")]
        public string? Name { get; set; }
        [JsonProperty("topicId")]
        public string? TopicId { get; set; }
        [JsonProperty("senderId")]
        public string? SenderId { get; set; }
    }


    public class NewChatNotif
    {
        [JsonProperty("chatId")]
        public string? ChatId { get; set; }
        [JsonProperty("message")]
        public string? Message { get; set; }
        [JsonProperty("topicId")]
        public string? TopicId { get; set; }
        [JsonProperty("from")]
        public string? From { get; set; }
        [JsonProperty("createdAt")]
        public long? CreatedAt { get; set; }
    }


    public class ReadChatNotif
    {
        [JsonProperty("readChat")]
        public List<object>? ReadChat { get; set; }
    }


    public class BanChatNotif
    {
        [JsonProperty("userId")]
        public string? UserId { get; set; }
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        [JsonProperty("ban")]
        public string? Ban { get; set; }
        [JsonProperty("endDate")]
        public string? EndDate { get; set; }
        [JsonProperty("reason")]
        public string? Reason { get; set; }
        [JsonProperty("enable")]
        public bool? Enable { get; set; }
    }


    public class UnbanChatNotif
    {
        [JsonProperty("userId")]
        public string? UserId { get; set; }
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        [JsonProperty("ban")]
        public string? Ban { get; set; }
        [JsonProperty("endDate")]
        public string? EndDate { get; set; }
        [JsonProperty("reason")]
        public string? Reason { get; set; }
        [JsonProperty("enable")]
        public bool? Enable { get; set; }
    }


    public class TopicBanChatNotif
    {
        [JsonProperty("userId")]
        public string? UserId { get; set; }
        [JsonProperty("topicId")]
        public string? TopicId { get; set; }
        [JsonProperty("enable")]
        public bool? Enable { get; set; }
    }


    public class TopicUnbanChatNotif
    {
        [JsonProperty("userId")]
        public string? UserId { get; set; }
        [JsonProperty("topicId")]
        public string? TopicId { get; set; }
        [JsonProperty("enable")]
        public bool? Enable { get; set; }
    }


    public class TopicUpdatedNotif
    {
        [JsonProperty("name")]
        public string? Name { get; set; }
        [JsonProperty("topicId")]
        public string? TopicId { get; set; }
        [JsonProperty("senderId")]
        public string? SenderId { get; set; }
    }


    public class UserMutedNotif
    {
        [JsonProperty("topicId")]
        public string? TopicId { get; set; }
        [JsonProperty("remainingTime")]
        public long? RemainingTime { get; set; }
        [JsonProperty("expiredAt")]
        public long? ExpiredAt { get; set; }
    }


    public class UserUnmutedNotif
    {
        [JsonProperty("topicId")]
        public string? TopicId { get; set; }
    }


    public class NewSystemMessageNotif
    {
        [JsonProperty("messageId")]
        public string? MessageId { get; set; }
        [JsonProperty("category")]
        public string? Category { get; set; }
        [JsonProperty("message")]
        public string? Message { get; set; }
        [JsonProperty("createdAt")]
        public long? CreatedAt { get; set; }
        [JsonProperty("expiredAt")]
        public long? ExpiredAt { get; set; }
    }


    public class ServerShutdownNotif
    {
    }

}