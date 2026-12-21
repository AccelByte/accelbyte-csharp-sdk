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




    // ModerationGetSnapshotRequest — Retrieves a chat snapshot
    // GET /chat/v1/public/namespaces/{namespace}/topic/{topic}/snapshot/{chatId}
    public class ModerationGetSnapshotRequest
    {
        // Required
        public string ChatId { get; }
        public string Topic { get; }

        // Optional
        public string Namespace { get; set; }

        public ModerationGetSnapshotRequest(string chatId, string topic)
        {
            ChatId = chatId;
            Topic = topic;
        }
    }


    // ModerationResource — public-scoped moderation operations.
    public class ModerationResource
    {
        private readonly IAccelByteInstance _sdk;

        public ModerationResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves a chat snapshot</summary>
        /// <remarks>
        /// <para>Get the chat snapshot</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>chatId: Unique identifier of the chat.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>topic: Unique identifier of the topic.</description></item>
        /// </list>
        /// </remarks>
        // GetSnapshot — Retrieves a chat snapshot
        // GET /chat/v1/public/namespaces/{namespace}/topic/{topic}/snapshot/{chatId}
        public async Task<ChatModels.ModelsChatSnapshots> GetSnapshotAsync(
            ModerationGetSnapshotRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/chat/v1/public/namespaces/{namespace}/topic/{topic}/snapshot/{chatId}")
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

            return JsonConvert.DeserializeObject<ChatModels.ModelsChatSnapshots>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminModerationGetSnapshotRequest — Retrieves a chat snapshot
    // GET /chat/v1/admin/namespaces/{namespace}/snapshot/{chatId}
    public class AdminModerationGetSnapshotRequest
    {
        // Required
        public string ChatId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminModerationGetSnapshotRequest(string chatId)
        {
            ChatId = chatId;
        }
    }

    // AdminModerationDeleteSnapshotRequest — Deletes a chat snapshot
    // DELETE /chat/v1/admin/namespaces/{namespace}/snapshot/{chatId}
    public class AdminModerationDeleteSnapshotRequest
    {
        // Required
        public string ChatId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminModerationDeleteSnapshotRequest(string chatId)
        {
            ChatId = chatId;
        }
    }


    // AdminModerationResource — admin-scoped moderation operations.
    public class AdminModerationResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminModerationResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves a chat snapshot</summary>
        /// <remarks>
        /// <para>Get the chat snapshot</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:TOPIC [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>chatId: Unique identifier of the chat.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetSnapshot — Retrieves a chat snapshot
        // GET /chat/v1/admin/namespaces/{namespace}/snapshot/{chatId}
        public async Task<ChatModels.ModelsChatSnapshots> GetSnapshotAsync(
            AdminModerationGetSnapshotRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/chat/v1/admin/namespaces/{namespace}/snapshot/{chatId}")
                .WithPathParam("chatId", req.ChatId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChatModels.ModelsChatSnapshots>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a chat snapshot</summary>
        /// <remarks>
        /// <para>Delete the chat snapshot</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:TOPIC [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>chatId: Unique identifier of the chat.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // DeleteSnapshot — Deletes a chat snapshot
        // DELETE /chat/v1/admin/namespaces/{namespace}/snapshot/{chatId}
        public async Task DeleteSnapshotAsync(
            AdminModerationDeleteSnapshotRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/chat/v1/admin/namespaces/{namespace}/snapshot/{chatId}")
                .WithPathParam("chatId", req.ChatId)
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