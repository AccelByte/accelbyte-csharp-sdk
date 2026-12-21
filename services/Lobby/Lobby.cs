// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System.Collections.Generic;
using System.Threading.Tasks;
using AccelByte.SDK;
using LobbyModels = AccelByte.SDK.Services.Lobby.Models;

namespace AccelByte.SDK.Services.Lobby
{




    public class Lobby : IAccelByteService
    {
        private readonly IAccelByteInstance _sdk;

        // Use the sdk.Lobby() extension method to obtain an instance.
        internal Lobby(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public LobbyFriendsAccessor Friends
        {
            get { return new LobbyFriendsAccessor(_sdk); }
        }

        public LobbyBlocksAccessor Blocks
        {
            get { return new LobbyBlocksAccessor(_sdk); }
        }

        public LobbyConfigAccessor Config
        {
            get { return new LobbyConfigAccessor(_sdk); }
        }

        public LobbyNotificationsAccessor Notifications
        {
            get { return new LobbyNotificationsAccessor(_sdk); }
        }

        public LobbyUsersAccessor Users
        {
            get { return new LobbyUsersAccessor(_sdk); }
        }

        public LobbyServiceMessagesAccessor ServiceMessages
        {
            get { return new LobbyServiceMessagesAccessor(_sdk); }
        }

        public LobbyPresenceAccessor Presence
        {
            get { return new LobbyPresenceAccessor(_sdk); }
        }

    }


    public class LobbyFriendsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal LobbyFriendsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public LobbyFriendsAdminAccessor Admin
        {
            get { return new LobbyFriendsAdminAccessor(_sdk); }
        }

        public Task<LobbyModels.ModelGetUserFriendsResponse> ListAsync(
            FriendsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new FriendsResource(_sdk).ListAsync(req, ct);
        }

        public Task<LobbyModels.ModelGetUserIncomingFriendsResponse> ListMyIncomingRequestsAsync(
            FriendsListMyIncomingRequestsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new FriendsResource(_sdk).ListMyIncomingRequestsAsync(req, ct);
        }

        public Task<LobbyModels.ModelLoadIncomingFriendsWithTimeResponse> ListMyIncomingRequestsWithTimeAsync(
            FriendsListMyIncomingRequestsWithTimeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new FriendsResource(_sdk).ListMyIncomingRequestsWithTimeAsync(req, ct);
        }

        public Task<LobbyModels.ModelGetUserOutgoingFriendsResponse> ListMyOutgoingRequestsAsync(
            FriendsListMyOutgoingRequestsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new FriendsResource(_sdk).ListMyOutgoingRequestsAsync(req, ct);
        }

        public Task<LobbyModels.ModelLoadOutgoingFriendsWithTimeResponse> ListMyOutgoingRequestsWithTimeAsync(
            FriendsListMyOutgoingRequestsWithTimeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new FriendsResource(_sdk).ListMyOutgoingRequestsWithTimeAsync(req, ct);
        }

        public Task<LobbyModels.ModelListBulkUserPlatformsResponse> ListMyPlatformAsync(
            FriendsListMyPlatformRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new FriendsResource(_sdk).ListMyPlatformAsync(req, ct);
        }

        public Task SendMyRequestAsync(
            FriendsSendMyRequestRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new FriendsResource(_sdk).SendMyRequestAsync(req, ct);
        }

        public Task AcceptRequestAsync(
            FriendsAcceptRequestRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new FriendsResource(_sdk).AcceptRequestAsync(req, ct);
        }

        public Task CancelRequestAsync(
            FriendsCancelRequestRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new FriendsResource(_sdk).CancelRequestAsync(req, ct);
        }

        public Task RejectMyRequestAsync(
            FriendsRejectMyRequestRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new FriendsResource(_sdk).RejectMyRequestAsync(req, ct);
        }

        public Task<LobbyModels.ModelUserGetFriendshipStatusResponse> GetStatusAsync(
            FriendsGetStatusRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new FriendsResource(_sdk).GetStatusAsync(req, ct);
        }

        public Task UnfriendMyAsync(
            FriendsUnfriendMyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new FriendsResource(_sdk).UnfriendMyAsync(req, ct);
        }

        public Task BulkAddAsync(
            FriendsBulkAddRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new FriendsResource(_sdk).BulkAddAsync(req, ct);
        }

        public Task<LobbyModels.ModelBulkFriendsResponse> BulkRemoveAsync(
            FriendsBulkRemoveRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new FriendsResource(_sdk).BulkRemoveAsync(req, ct);
        }

        public Task<List<LobbyModels.ModelNativeFriendSyncResponse>> SyncMyAsync(
            FriendsSyncMyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new FriendsResource(_sdk).SyncMyAsync(req, ct);
        }

    }

    public class LobbyFriendsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal LobbyFriendsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<LobbyModels.ModelGetFriendsResponse> ListAsync(
            AdminFriendsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminFriendsResource(_sdk).ListAsync(req, ct);
        }

        public Task<LobbyModels.ModelLoadIncomingFriendsWithTimeResponse> ListIncomingRequestsAsync(
            AdminFriendsListIncomingRequestsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminFriendsResource(_sdk).ListIncomingRequestsAsync(req, ct);
        }

        public Task<LobbyModels.ModelFriendshipConnectionResponse> ListFriendsOfFriendsAsync(
            AdminFriendsListFriendsOfFriendsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminFriendsResource(_sdk).ListFriendsOfFriendsAsync(req, ct);
        }

        public Task<LobbyModels.ModelLoadOutgoingFriendsWithTimeResponse> ListOutgoingRequestsAsync(
            AdminFriendsListOutgoingRequestsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminFriendsResource(_sdk).ListOutgoingRequestsAsync(req, ct);
        }

    }


    public class LobbyBlocksAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal LobbyBlocksAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<List<LobbyModels.ModelNativeUserBlockResponse>> SyncAsync(
            BlocksSyncRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new BlocksResource(_sdk).SyncAsync(req, ct);
        }

    }


    public class LobbyConfigAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal LobbyConfigAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public LobbyConfigAdminAccessor Admin
        {
            get { return new LobbyConfigAdminAccessor(_sdk); }
        }

    }

    public class LobbyConfigAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal LobbyConfigAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<LobbyModels.ModelsConfigList> ListAsync(
            AdminConfigListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).ListAsync(req, ct);
        }

        public Task<LobbyModels.LogconfigConfiguration> GetLogAsync(
            AdminConfigGetLogRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).GetLogAsync(req, ct);
        }

        public Task<LobbyModels.LogconfigConfiguration> UpdateLogAsync(
            AdminConfigUpdateLogRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).UpdateLogAsync(req, ct);
        }

        public Task<LobbyModels.ModelsConfigReq> GetAsync(
            AdminConfigGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).GetAsync(req, ct);
        }

        public Task<LobbyModels.ModelsConfigReq> UpdateAsync(
            AdminConfigUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).UpdateAsync(req, ct);
        }

        public Task<System.IO.Stream> ExportAsync(
            AdminConfigExportRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).ExportAsync(req, ct);
        }

        public Task<LobbyModels.ModelsImportConfigResponse> ImportAsync(
            AdminConfigImportRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).ImportAsync(req, ct);
        }

    }


    public class LobbyNotificationsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal LobbyNotificationsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public LobbyNotificationsAdminAccessor Admin
        {
            get { return new LobbyNotificationsAdminAccessor(_sdk); }
        }

        public Task<LobbyModels.ModelNotificationResponse> ListMyAsync(
            NotificationsListMyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new NotificationsResource(_sdk).ListMyAsync(req, ct);
        }

        public Task<LobbyModels.ModelNotificationsResponse> ListMyOfflineAsync(
            NotificationsListMyOfflineRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new NotificationsResource(_sdk).ListMyOfflineAsync(req, ct);
        }

        public Task<LobbyModels.ModelTopicByNamespacesResponse> ListTopicsAsync(
            NotificationsListTopicsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new NotificationsResource(_sdk).ListTopicsAsync(req, ct);
        }

        public Task CreateTopicAsync(
            NotificationsCreateTopicRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new NotificationsResource(_sdk).CreateTopicAsync(req, ct);
        }

        public Task<LobbyModels.ModelNotificationTopicResponse> GetTopicAsync(
            NotificationsGetTopicRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new NotificationsResource(_sdk).GetTopicAsync(req, ct);
        }

        public Task UpdateTopicAsync(
            NotificationsUpdateTopicRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new NotificationsResource(_sdk).UpdateTopicAsync(req, ct);
        }

        public Task DeleteTopicAsync(
            NotificationsDeleteTopicRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new NotificationsResource(_sdk).DeleteTopicAsync(req, ct);
        }

        public Task SendAsync(
            NotificationsSendRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new NotificationsResource(_sdk).SendAsync(req, ct);
        }

        public Task SendTemplatedAsync(
            NotificationsSendTemplatedRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new NotificationsResource(_sdk).SendTemplatedAsync(req, ct);
        }

    }

    public class LobbyNotificationsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal LobbyNotificationsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task BulkSendAsync(
            AdminNotificationsBulkSendRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNotificationsResource(_sdk).BulkSendAsync(req, ct);
        }

        public Task SendActiveAsync(
            AdminNotificationsSendActiveRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNotificationsResource(_sdk).SendActiveAsync(req, ct);
        }

        public Task<List<LobbyModels.ModelNotificationTemplateResponse>> ListTemplatesAsync(
            AdminNotificationsListTemplatesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNotificationsResource(_sdk).ListTemplatesAsync(req, ct);
        }

        public Task CreateTemplateAsync(
            AdminNotificationsCreateTemplateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNotificationsResource(_sdk).CreateTemplateAsync(req, ct);
        }

        public Task SendActiveTemplatedAsync(
            AdminNotificationsSendActiveTemplatedRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNotificationsResource(_sdk).SendActiveTemplatedAsync(req, ct);
        }

        public Task<LobbyModels.ModelGetAllNotificationTemplateSlugResp> ListTemplateLocalizationsAsync(
            AdminNotificationsListTemplateLocalizationsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNotificationsResource(_sdk).ListTemplateLocalizationsAsync(req, ct);
        }

        public Task DeleteTemplateAsync(
            AdminNotificationsDeleteTemplateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNotificationsResource(_sdk).DeleteTemplateAsync(req, ct);
        }

        public Task<LobbyModels.ModelLocalization> GetTemplateLocalizationAsync(
            AdminNotificationsGetTemplateLocalizationRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNotificationsResource(_sdk).GetTemplateLocalizationAsync(req, ct);
        }

        public Task UpdateTemplateLocalizationAsync(
            AdminNotificationsUpdateTemplateLocalizationRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNotificationsResource(_sdk).UpdateTemplateLocalizationAsync(req, ct);
        }

        public Task DeleteTemplateLocalizationAsync(
            AdminNotificationsDeleteTemplateLocalizationRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNotificationsResource(_sdk).DeleteTemplateLocalizationAsync(req, ct);
        }

        public Task PublishTemplateLocalizationAsync(
            AdminNotificationsPublishTemplateLocalizationRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNotificationsResource(_sdk).PublishTemplateLocalizationAsync(req, ct);
        }

        public Task<LobbyModels.ModelGetAllNotificationTopicsResponse> ListTopicsAsync(
            AdminNotificationsListTopicsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNotificationsResource(_sdk).ListTopicsAsync(req, ct);
        }

        public Task CreateTopicAsync(
            AdminNotificationsCreateTopicRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNotificationsResource(_sdk).CreateTopicAsync(req, ct);
        }

        public Task<LobbyModels.ModelNotificationTopicResponseV1> GetTopicAsync(
            AdminNotificationsGetTopicRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNotificationsResource(_sdk).GetTopicAsync(req, ct);
        }

        public Task UpdateTopicAsync(
            AdminNotificationsUpdateTopicRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNotificationsResource(_sdk).UpdateTopicAsync(req, ct);
        }

        public Task DeleteTopicAsync(
            AdminNotificationsDeleteTopicRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNotificationsResource(_sdk).DeleteTopicAsync(req, ct);
        }

        public Task SendAsync(
            AdminNotificationsSendRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNotificationsResource(_sdk).SendAsync(req, ct);
        }

        public Task SendTemplatedAsync(
            AdminNotificationsSendTemplatedRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNotificationsResource(_sdk).SendTemplatedAsync(req, ct);
        }

        public Task SendConnectedAsync(
            AdminNotificationsSendConnectedRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNotificationsResource(_sdk).SendConnectedAsync(req, ct);
        }

        public Task SendConnectedTemplatedAsync(
            AdminNotificationsSendConnectedTemplatedRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNotificationsResource(_sdk).SendConnectedTemplatedAsync(req, ct);
        }

        public Task UpdateLocalizedTemplateAsync(
            AdminNotificationsUpdateLocalizedTemplateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNotificationsResource(_sdk).UpdateLocalizedTemplateAsync(req, ct);
        }

        public Task PublishTemplateAsync(
            AdminNotificationsPublishTemplateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNotificationsResource(_sdk).PublishTemplateAsync(req, ct);
        }

    }


    public class LobbyUsersAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal LobbyUsersAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public LobbyUsersAdminAccessor Admin
        {
            get { return new LobbyUsersAdminAccessor(_sdk); }
        }

        public Task BlockAsync(
            UsersBlockRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).BlockAsync(req, ct);
        }

        public Task<LobbyModels.ModelsGetAllPlayerBlockedUsersResponse> ListBlockedAsync(
            UsersListBlockedRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).ListBlockedAsync(req, ct);
        }

        public Task<LobbyModels.ModelsGetAllPlayerBlockedByUsersResponse> ListBlockedByAsync(
            UsersListBlockedByRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).ListBlockedByAsync(req, ct);
        }

        public Task UnblockAsync(
            UsersUnblockRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).UnblockAsync(req, ct);
        }

    }

    public class LobbyUsersAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal LobbyUsersAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<LobbyModels.ModelsGetLobbyCcuResponse> GetCcuAsync(
            AdminUsersGetCcuRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).GetCcuAsync(req, ct);
        }

        public Task<LobbyModels.ModelsGetBulkAllPlayerBlockedUsersResponse> BulkGetBlockedAsync(
            AdminUsersBulkGetBlockedRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).BulkGetBlockedAsync(req, ct);
        }

        public Task<LobbyModels.ModelsGetAllPlayerBlockedUsersResponse> ListBlockedAsync(
            AdminUsersListBlockedRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).ListBlockedAsync(req, ct);
        }

        public Task<LobbyModels.ModelsGetAllPlayerBlockedByUsersResponse> ListBlockedByAsync(
            AdminUsersListBlockedByRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).ListBlockedByAsync(req, ct);
        }

        public Task BulkBlockAsync(
            AdminUsersBulkBlockRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).BulkBlockAsync(req, ct);
        }

        public Task BulkUnblockAsync(
            AdminUsersBulkUnblockRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).BulkUnblockAsync(req, ct);
        }

    }


    public class LobbyServiceMessagesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal LobbyServiceMessagesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<List<LobbyModels.LogAppMessageDeclaration>> ListAsync(
            ServiceMessagesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ServiceMessagesResource(_sdk).ListAsync(req, ct);
        }

    }


    public class LobbyPresenceAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal LobbyPresenceAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<LobbyModels.HandlersGetUsersPresenceResponse> ListAsync(
            PresenceListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new PresenceResource(_sdk).ListAsync(req, ct);
        }

        public Task<LobbyModels.HandlersGetUsersPresenceResponse> BulkGetAsync(
            PresenceBulkGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new PresenceResource(_sdk).BulkGetAsync(req, ct);
        }

    }


    public static class LobbyExtensions
    {
        public static Lobby Lobby(this IAccelByteInstance sdk)
        {
            sdk.RegisterService<Lobby>((s) => new Lobby(s));
            return sdk.Get<Lobby>();
        }
    }
}