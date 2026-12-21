// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System.Collections.Generic;
using System.Threading.Tasks;
using AccelByte.SDK;
using ChatModels = AccelByte.SDK.Services.Chat.Models;

namespace AccelByte.SDK.Services.Chat
{




    public class Chat : IAccelByteService
    {
        private readonly IAccelByteInstance _sdk;

        // Use the sdk.Chat() extension method to obtain an instance.
        internal Chat(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public ChatTopicsAccessor Topics
        {
            get { return new ChatTopicsAccessor(_sdk); }
        }

        public ChatConfigAccessor Config
        {
            get { return new ChatConfigAccessor(_sdk); }
        }

        public ChatInboxAccessor Inbox
        {
            get { return new ChatInboxAccessor(_sdk); }
        }

        public ChatModerationAccessor Moderation
        {
            get { return new ChatModerationAccessor(_sdk); }
        }

        public ChatProfanityAccessor Profanity
        {
            get { return new ChatProfanityAccessor(_sdk); }
        }

        public ChatServiceMessagesAccessor ServiceMessages
        {
            get { return new ChatServiceMessagesAccessor(_sdk); }
        }

    }


    public class ChatTopicsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal ChatTopicsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public ChatTopicsAdminAccessor Admin
        {
            get { return new ChatTopicsAdminAccessor(_sdk); }
        }

        public Task<List<ChatModels.ApiMutedTopicResponse>> ListMutedAsync(
            TopicsListMutedRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new TopicsResource(_sdk).ListMutedAsync(req, ct);
        }

        public Task<List<ChatModels.ModelsChatMessageResponse>> ListAsync(
            TopicsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new TopicsResource(_sdk).ListAsync(req, ct);
        }

        public Task<ChatModels.ModelsPublicBanTopicMembersResponse> BanMembersAsync(
            TopicsBanMembersRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new TopicsResource(_sdk).BanMembersAsync(req, ct);
        }

        public Task<List<ChatModels.ModelsChatMessageResponse>> GetHistoryAsync(
            TopicsGetHistoryRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new TopicsResource(_sdk).GetHistoryAsync(req, ct);
        }

        public Task DeleteAsync(
            TopicsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new TopicsResource(_sdk).DeleteAsync(req, ct);
        }

        public Task MuteMemberAsync(
            TopicsMuteMemberRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new TopicsResource(_sdk).MuteMemberAsync(req, ct);
        }

        public Task<ChatModels.ModelsPublicUnbanTopicMembersResponse> UnbanMembersAsync(
            TopicsUnbanMembersRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new TopicsResource(_sdk).UnbanMembersAsync(req, ct);
        }

        public Task UnmuteMemberAsync(
            TopicsUnmuteMemberRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new TopicsResource(_sdk).UnmuteMemberAsync(req, ct);
        }

    }

    public class ChatTopicsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal ChatTopicsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<ChatModels.ModelsMessageResultWithAttributes> FilterMessageAsync(
            AdminTopicsFilterMessageRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTopicsResource(_sdk).FilterMessageAsync(req, ct);
        }

        public Task<ChatModels.ModelsChatMessageWithPaginationResponse> GetHistoryAsync(
            AdminTopicsGetHistoryRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTopicsResource(_sdk).GetHistoryAsync(req, ct);
        }

        public Task<ChatModels.ApiCreateTopicResponse> CreateNamespaceAsync(
            AdminTopicsCreateNamespaceRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTopicsResource(_sdk).CreateNamespaceAsync(req, ct);
        }

        public Task<List<ChatModels.ModelsTopicResponse>> GetAsync(
            AdminTopicsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTopicsResource(_sdk).GetAsync(req, ct);
        }

        public Task<ChatModels.ApiCreateTopicResponse> CreateAsync(
            AdminTopicsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTopicsResource(_sdk).CreateAsync(req, ct);
        }

        public Task<ChatModels.ModelsChannelTopicWithPaginationResponse> ListChannelsAsync(
            AdminTopicsListChannelsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTopicsResource(_sdk).ListChannelsAsync(req, ct);
        }

        public Task<ChatModels.ModelsChannelTopicSummaryResponse> GetChannelSummaryAsync(
            AdminTopicsGetChannelSummaryRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTopicsResource(_sdk).GetChannelSummaryAsync(req, ct);
        }

        public Task<ChatModels.ModelsTopicLogWithPaginationResponse> SearchLogAsync(
            AdminTopicsSearchLogRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTopicsResource(_sdk).SearchLogAsync(req, ct);
        }

        public Task<ChatModels.ApiCreateTopicResponse> UpdateAsync(
            AdminTopicsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTopicsResource(_sdk).UpdateAsync(req, ct);
        }

        public Task<ChatModels.MessageActionDeleteTopicResult> DeleteAsync(
            AdminTopicsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTopicsResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<ChatModels.ModelsBanTopicMemberResult> BanMembersAsync(
            AdminTopicsBanMembersRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTopicsResource(_sdk).BanMembersAsync(req, ct);
        }

        public Task<ChatModels.ModelsChannelTopicResponse> GetChannelInfoAsync(
            AdminTopicsGetChannelInfoRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTopicsResource(_sdk).GetChannelInfoAsync(req, ct);
        }

        public Task<ChatModels.ModelsChatMessageResponse> SendAsync(
            AdminTopicsSendRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTopicsResource(_sdk).SendAsync(req, ct);
        }

        public Task DeleteMessageAsync(
            AdminTopicsDeleteMessageRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTopicsResource(_sdk).DeleteMessageAsync(req, ct);
        }

        public Task<ChatModels.ModelsTopicMemberWithPaginationResponse> ListMembersAsync(
            AdminTopicsListMembersRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTopicsResource(_sdk).ListMembersAsync(req, ct);
        }

        public Task<List<string>> ListShardsAsync(
            AdminTopicsListShardsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTopicsResource(_sdk).ListShardsAsync(req, ct);
        }

        public Task<ChatModels.ModelsUnbanTopicMemberResult> UnbanMembersAsync(
            AdminTopicsUnbanMembersRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTopicsResource(_sdk).UnbanMembersAsync(req, ct);
        }

        public Task<ChatModels.MessageActionAddUserToTopicResult> AddMemberAsync(
            AdminTopicsAddMemberRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTopicsResource(_sdk).AddMemberAsync(req, ct);
        }

        public Task<ChatModels.MessageActionAddUserToTopicResult> RemoveMemberAsync(
            AdminTopicsRemoveMemberRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTopicsResource(_sdk).RemoveMemberAsync(req, ct);
        }

        public Task<List<ChatModels.ModelsTopicInfo>> ListAsync(
            AdminTopicsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTopicsResource(_sdk).ListAsync(req, ct);
        }

        public Task<List<ChatModels.ModelsUsersTopic>> ListJoinedAsync(
            AdminTopicsListJoinedRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTopicsResource(_sdk).ListJoinedAsync(req, ct);
        }

    }


    public class ChatConfigAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal ChatConfigAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public ChatConfigAdminAccessor Admin
        {
            get { return new ChatConfigAdminAccessor(_sdk); }
        }

        public Task<ChatModels.ModelsPublicConfigResponse> GetAsync(
            ConfigGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ConfigResource(_sdk).GetAsync(req, ct);
        }

    }

    public class ChatConfigAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal ChatConfigAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<ChatModels.ModelsConfigList> ListAsync(
            AdminConfigListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).ListAsync(req, ct);
        }

        public Task<ChatModels.LogconfigConfiguration> GetLogAsync(
            AdminConfigGetLogRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).GetLogAsync(req, ct);
        }

        public Task<ChatModels.LogconfigConfiguration> UpdateLogAsync(
            AdminConfigUpdateLogRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).UpdateLogAsync(req, ct);
        }

        public Task<ChatModels.ModelsConfigResponse> GetAsync(
            AdminConfigGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).GetAsync(req, ct);
        }

        public Task<ChatModels.ModelsConfigResponse> UpdateAsync(
            AdminConfigUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).UpdateAsync(req, ct);
        }

        public Task<ChatModels.ModelsConfigExport> ExportAsync(
            AdminConfigExportRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).ExportAsync(req, ct);
        }

        public Task<ChatModels.ModelsImportConfigResponse> ImportAsync(
            AdminConfigImportRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).ImportAsync(req, ct);
        }

    }


    public class ChatInboxAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal ChatInboxAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public ChatInboxAdminAccessor Admin
        {
            get { return new ChatInboxAdminAccessor(_sdk); }
        }

    }

    public class ChatInboxAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal ChatInboxAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<List<ChatModels.ModelsGetInboxCategoriesResponseItem>> ListCategoriesAsync(
            AdminInboxListCategoriesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminInboxResource(_sdk).ListCategoriesAsync(req, ct);
        }

        public Task<ChatModels.ModelsAddInboxCategoryResponse> CreateCategoryAsync(
            AdminInboxCreateCategoryRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminInboxResource(_sdk).CreateCategoryAsync(req, ct);
        }

        public Task DeleteCategoryAsync(
            AdminInboxDeleteCategoryRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminInboxResource(_sdk).DeleteCategoryAsync(req, ct);
        }

        public Task UpdateCategoryAsync(
            AdminInboxUpdateCategoryRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminInboxResource(_sdk).UpdateCategoryAsync(req, ct);
        }

        public Task<ChatModels.ModelsJSONSchemaType> GetCategorySchemaAsync(
            AdminInboxGetCategorySchemaRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminInboxResource(_sdk).GetCategorySchemaAsync(req, ct);
        }

        public Task<ChatModels.ModelsGetListTopicKafkaResponse> ListKafkaTopicsAsync(
            AdminInboxListKafkaTopicsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminInboxResource(_sdk).ListKafkaTopicsAsync(req, ct);
        }

        public Task DeleteMessageAsync(
            AdminInboxDeleteMessageRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminInboxResource(_sdk).DeleteMessageAsync(req, ct);
        }

        public Task<ChatModels.ModelsGetInboxMessagesResponse> ListMessagesAsync(
            AdminInboxListMessagesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminInboxResource(_sdk).ListMessagesAsync(req, ct);
        }

        public Task<ChatModels.ModelsSaveInboxMessageResponse> CreateMessageAsync(
            AdminInboxCreateMessageRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminInboxResource(_sdk).CreateMessageAsync(req, ct);
        }

        public Task<ChatModels.ModelsUnsendInboxMessageResponse> UnsendMessageAsync(
            AdminInboxUnsendMessageRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminInboxResource(_sdk).UnsendMessageAsync(req, ct);
        }

        public Task<ChatModels.ModelsGetInboxUsersResponse> ListUsersAsync(
            AdminInboxListUsersRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminInboxResource(_sdk).ListUsersAsync(req, ct);
        }

        public Task UpdateMessageAsync(
            AdminInboxUpdateMessageRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminInboxResource(_sdk).UpdateMessageAsync(req, ct);
        }

        public Task<ChatModels.ModelsSendInboxMessageResponse> SendMessageAsync(
            AdminInboxSendMessageRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminInboxResource(_sdk).SendMessageAsync(req, ct);
        }

        public Task<ChatModels.ModelsGetInboxStatsResponse> ListStatsAsync(
            AdminInboxListStatsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminInboxResource(_sdk).ListStatsAsync(req, ct);
        }

    }


    public class ChatModerationAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal ChatModerationAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public ChatModerationAdminAccessor Admin
        {
            get { return new ChatModerationAdminAccessor(_sdk); }
        }

        public Task<ChatModels.ModelsChatSnapshots> GetSnapshotAsync(
            ModerationGetSnapshotRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ModerationResource(_sdk).GetSnapshotAsync(req, ct);
        }

    }

    public class ChatModerationAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal ChatModerationAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<ChatModels.ModelsChatSnapshots> GetSnapshotAsync(
            AdminModerationGetSnapshotRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminModerationResource(_sdk).GetSnapshotAsync(req, ct);
        }

        public Task DeleteSnapshotAsync(
            AdminModerationDeleteSnapshotRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminModerationResource(_sdk).DeleteSnapshotAsync(req, ct);
        }

    }


    public class ChatProfanityAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal ChatProfanityAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public ChatProfanityAdminAccessor Admin
        {
            get { return new ChatProfanityAdminAccessor(_sdk); }
        }

    }

    public class ChatProfanityAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal ChatProfanityAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<ChatModels.ModelsDictionaryQueryResult> QueryAsync(
            AdminProfanityQueryRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminProfanityResource(_sdk).QueryAsync(req, ct);
        }

        public Task<ChatModels.ModelsDictionary> CreateAsync(
            AdminProfanityCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminProfanityResource(_sdk).CreateAsync(req, ct);
        }

        public Task BulkCreateAsync(
            AdminProfanityBulkCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminProfanityResource(_sdk).BulkCreateAsync(req, ct);
        }

        public Task<ChatModels.ModelsDictionaryExport> ExportAsync(
            AdminProfanityExportRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminProfanityResource(_sdk).ExportAsync(req, ct);
        }

        public Task<List<ChatModels.ModelsDictionaryGroup>> ListGroupsAsync(
            AdminProfanityListGroupsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminProfanityResource(_sdk).ListGroupsAsync(req, ct);
        }

        public Task<ChatModels.ModelsDictionaryImportResult> ImportAsync(
            AdminProfanityImportRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminProfanityResource(_sdk).ImportAsync(req, ct);
        }

        public Task<ChatModels.ModelsDictionary> UpdateAsync(
            AdminProfanityUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminProfanityResource(_sdk).UpdateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminProfanityDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminProfanityResource(_sdk).DeleteAsync(req, ct);
        }

    }


    public class ChatServiceMessagesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal ChatServiceMessagesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<List<ChatModels.LogAppMessageDeclaration>> GetAsync(
            ServiceMessagesGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ServiceMessagesResource(_sdk).GetAsync(req, ct);
        }

    }


    public static class ChatExtensions
    {
        public static Chat Chat(this IAccelByteInstance sdk)
        {
            sdk.RegisterService<Chat>((s) => new Chat(s));
            return sdk.Get<Chat>();
        }
    }
}