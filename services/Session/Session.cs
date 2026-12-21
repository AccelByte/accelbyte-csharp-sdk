// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System.Collections.Generic;
using System.Threading.Tasks;
using AccelByte.SDK;
using SessionModels = AccelByte.SDK.Services.Session.Models;

namespace AccelByte.SDK.Services.Session
{




    public class Session : IAccelByteService
    {
        private readonly IAccelByteInstance _sdk;

        // Use the sdk.Session() extension method to obtain an instance.
        internal Session(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public SessionConfigAccessor Config
        {
            get { return new SessionConfigAccessor(_sdk); }
        }

        public SessionAlertsAccessor Alerts
        {
            get { return new SessionAlertsAccessor(_sdk); }
        }

        public SessionTemplatesAccessor Templates
        {
            get { return new SessionTemplatesAccessor(_sdk); }
        }

        public SessionGameSessionsAccessor GameSessions
        {
            get { return new SessionGameSessionsAccessor(_sdk); }
        }

        public SessionPartiesAccessor Parties
        {
            get { return new SessionPartiesAccessor(_sdk); }
        }

        public SessionStorageAccessor Storage
        {
            get { return new SessionStorageAccessor(_sdk); }
        }

        public SessionPlatformCredentialsAccessor PlatformCredentials
        {
            get { return new SessionPlatformCredentialsAccessor(_sdk); }
        }

        public SessionRecentUsersAccessor RecentUsers
        {
            get { return new SessionRecentUsersAccessor(_sdk); }
        }

        public SessionUsersAccessor Users
        {
            get { return new SessionUsersAccessor(_sdk); }
        }

    }


    public class SessionConfigAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SessionConfigAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public SessionConfigAdminAccessor Admin
        {
            get { return new SessionConfigAdminAccessor(_sdk); }
        }

    }

    public class SessionConfigAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SessionConfigAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<SessionModels.LogconfigConfiguration> GetLogAsync(
            AdminConfigGetLogRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).GetLogAsync(req, ct);
        }

        public Task<SessionModels.LogconfigConfiguration> UpdateLogAsync(
            AdminConfigUpdateLogRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).UpdateLogAsync(req, ct);
        }

        public Task<SessionModels.ApimodelsEnvironmentVariableListResponse> ListEnvironmentVariablesAsync(
            AdminConfigListEnvironmentVariablesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).ListEnvironmentVariablesAsync(req, ct);
        }

        public Task<SessionModels.ApimodelsGlobalConfigurationResponse> ListAsync(
            AdminConfigListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).ListAsync(req, ct);
        }

        public Task<SessionModels.ApimodelsGlobalConfigurationResponse> UpdateAsync(
            AdminConfigUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).UpdateAsync(req, ct);
        }

        public Task<string> DeleteAsync(
            AdminConfigDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).DeleteAsync(req, ct);
        }

    }


    public class SessionAlertsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SessionAlertsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public SessionAlertsAdminAccessor Admin
        {
            get { return new SessionAlertsAdminAccessor(_sdk); }
        }

    }

    public class SessionAlertsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SessionAlertsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<SessionModels.ApimodelsConfigAlertResponse> GetAsync(
            AdminAlertsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAlertsResource(_sdk).GetAsync(req, ct);
        }

        public Task<SessionModels.ApimodelsConfigAlertResponse> UpdateAsync(
            AdminAlertsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAlertsResource(_sdk).UpdateAsync(req, ct);
        }

        public Task<SessionModels.ApimodelsConfigAlertResponse> CreateAsync(
            AdminAlertsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAlertsResource(_sdk).CreateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminAlertsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAlertsResource(_sdk).DeleteAsync(req, ct);
        }

    }


    public class SessionTemplatesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SessionTemplatesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public SessionTemplatesAdminAccessor Admin
        {
            get { return new SessionTemplatesAdminAccessor(_sdk); }
        }

    }

    public class SessionTemplatesAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SessionTemplatesAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<SessionModels.ApimodelsConfigurationTemplateResponse> CreateAsync(
            AdminTemplatesCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTemplatesResource(_sdk).CreateAsync(req, ct);
        }

        public Task<SessionModels.ApimodelsConfigurationTemplatesResponse> ListAsync(
            AdminTemplatesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTemplatesResource(_sdk).ListAsync(req, ct);
        }

        public Task<SessionModels.ApimodelsConfigurationTemplateResponse> GetAsync(
            AdminTemplatesGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTemplatesResource(_sdk).GetAsync(req, ct);
        }

        public Task<SessionModels.ApimodelsConfigurationTemplateResponse> UpdateAsync(
            AdminTemplatesUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTemplatesResource(_sdk).UpdateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminTemplatesDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTemplatesResource(_sdk).DeleteAsync(req, ct);
        }

    }


    public class SessionGameSessionsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SessionGameSessionsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public SessionGameSessionsAdminAccessor Admin
        {
            get { return new SessionGameSessionsAdminAccessor(_sdk); }
        }

        public Task<SessionModels.ApimodelsGameSessionResponse> CreateAsync(
            GameSessionsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GameSessionsResource(_sdk).CreateAsync(req, ct);
        }

        public Task<SessionModels.ApimodelsGameSessionQueryResponse> ListFilteredAsync(
            GameSessionsListFilteredRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GameSessionsResource(_sdk).ListFilteredAsync(req, ct);
        }

        public Task<SessionModels.ApimodelsGameSessionResponse> JoinByCodeAsync(
            GameSessionsJoinByCodeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GameSessionsResource(_sdk).JoinByCodeAsync(req, ct);
        }

        public Task<SessionModels.ApimodelsGameSessionResponse> GetPodAsync(
            GameSessionsGetPodRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GameSessionsResource(_sdk).GetPodAsync(req, ct);
        }

        public Task<SessionModels.ApimodelsGameSessionResponse> GetAsync(
            GameSessionsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GameSessionsResource(_sdk).GetAsync(req, ct);
        }

        public Task<SessionModels.ApimodelsGameSessionResponse> SetAsync(
            GameSessionsSetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GameSessionsResource(_sdk).SetAsync(req, ct);
        }

        public Task DeleteAsync(
            GameSessionsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GameSessionsResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<SessionModels.ApimodelsGameSessionResponse> UpdateAsync(
            GameSessionsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GameSessionsResource(_sdk).UpdateAsync(req, ct);
        }

        public Task<SessionModels.ApimodelsGameSessionResponse> UpdateBackfillAsync(
            GameSessionsUpdateBackfillRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GameSessionsResource(_sdk).UpdateBackfillAsync(req, ct);
        }

        public Task<SessionModels.ApimodelsGameSessionResponse> GenerateCodeAsync(
            GameSessionsGenerateCodeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GameSessionsResource(_sdk).GenerateCodeAsync(req, ct);
        }

        public Task RevokeCodeAsync(
            GameSessionsRevokeCodeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GameSessionsResource(_sdk).RevokeCodeAsync(req, ct);
        }

        public Task InviteAsync(
            GameSessionsInviteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GameSessionsResource(_sdk).InviteAsync(req, ct);
        }

        public Task<SessionModels.ApimodelsGameSessionResponse> JoinAsync(
            GameSessionsJoinRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GameSessionsResource(_sdk).JoinAsync(req, ct);
        }

        public Task<SessionModels.ApimodelsGameSessionResponse> SetLeaderAsync(
            GameSessionsSetLeaderRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GameSessionsResource(_sdk).SetLeaderAsync(req, ct);
        }

        public Task LeaveAsync(
            GameSessionsLeaveRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GameSessionsResource(_sdk).LeaveAsync(req, ct);
        }

        public Task KickAsync(
            GameSessionsKickRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GameSessionsResource(_sdk).KickAsync(req, ct);
        }

        public Task<SessionModels.ApimodelsGetPasswordResponse> GetPasswordAsync(
            GameSessionsGetPasswordRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GameSessionsResource(_sdk).GetPasswordAsync(req, ct);
        }

        public Task UpdatePasswordAsync(
            GameSessionsUpdatePasswordRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GameSessionsResource(_sdk).UpdatePasswordAsync(req, ct);
        }

        public Task RejectInvitationAsync(
            GameSessionsRejectInvitationRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GameSessionsResource(_sdk).RejectInvitationAsync(req, ct);
        }

        public Task<SessionModels.ApimodelsServerSecret> GetDedicatedServerSecretAsync(
            GameSessionsGetDedicatedServerSecretRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GameSessionsResource(_sdk).GetDedicatedServerSecretAsync(req, ct);
        }

        public Task CancelInvitationAsync(
            GameSessionsCancelInvitationRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GameSessionsResource(_sdk).CancelInvitationAsync(req, ct);
        }

        public Task<SessionModels.ApimodelsGameSessionQueryResponse> ListMyAsync(
            GameSessionsListMyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GameSessionsResource(_sdk).ListMyAsync(req, ct);
        }

    }

    public class SessionGameSessionsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SessionGameSessionsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<SessionModels.ModelsMemberActiveSession> GetActiveAsync(
            AdminGameSessionsGetActiveRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGameSessionsResource(_sdk).GetActiveAsync(req, ct);
        }

        public Task ReconcileActiveCountAsync(
            AdminGameSessionsReconcileActiveCountRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGameSessionsResource(_sdk).ReconcileActiveCountAsync(req, ct);
        }

        public Task<SessionModels.ApimodelsGameSessionQueryResponse> ListAsync(
            AdminGameSessionsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGameSessionsResource(_sdk).ListAsync(req, ct);
        }

        public Task<SessionModels.ApimodelsGameSessionQueryResponse> ListFilteredAsync(
            AdminGameSessionsListFilteredRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGameSessionsResource(_sdk).ListFilteredAsync(req, ct);
        }

        public Task<SessionModels.ApimodelsDeleteBulkGameSessionsAPIResponse> BulkDeleteAsync(
            AdminGameSessionsBulkDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGameSessionsResource(_sdk).BulkDeleteAsync(req, ct);
        }

        public Task SetDedicatedServerReadyAsync(
            AdminGameSessionsSetDedicatedServerReadyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGameSessionsResource(_sdk).SetDedicatedServerReadyAsync(req, ct);
        }

        public Task UpdateDedicatedServerAsync(
            AdminGameSessionsUpdateDedicatedServerRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGameSessionsResource(_sdk).UpdateDedicatedServerAsync(req, ct);
        }

        public Task KickAsync(
            AdminGameSessionsKickRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGameSessionsResource(_sdk).KickAsync(req, ct);
        }

        public Task<SessionModels.ApimodelsUpdateGameSessionMemberStatusResponse> UpdateMemberAsync(
            AdminGameSessionsUpdateMemberRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGameSessionsResource(_sdk).UpdateMemberAsync(req, ct);
        }

        public Task<SessionModels.ApimodelsNativeSessionPagingResponse> ListNativeAsync(
            AdminGameSessionsListNativeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGameSessionsResource(_sdk).ListNativeAsync(req, ct);
        }

    }


    public class SessionPartiesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SessionPartiesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public SessionPartiesAdminAccessor Admin
        {
            get { return new SessionPartiesAdminAccessor(_sdk); }
        }

        public Task<SessionModels.ApimodelsPartySessionResponse> JoinByCodeAsync(
            PartiesJoinByCodeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new PartiesResource(_sdk).JoinByCodeAsync(req, ct);
        }

        public Task<SessionModels.ApimodelsPartySessionResponse> GetAsync(
            PartiesGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new PartiesResource(_sdk).GetAsync(req, ct);
        }

        public Task<SessionModels.ApimodelsPartySessionResponse> SetAsync(
            PartiesSetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new PartiesResource(_sdk).SetAsync(req, ct);
        }

        public Task<SessionModels.ApimodelsPartySessionResponse> UpdateAsync(
            PartiesUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new PartiesResource(_sdk).UpdateAsync(req, ct);
        }

        public Task<SessionModels.ApimodelsPartySessionResponse> GenerateCodeAsync(
            PartiesGenerateCodeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new PartiesResource(_sdk).GenerateCodeAsync(req, ct);
        }

        public Task RevokeCodeAsync(
            PartiesRevokeCodeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new PartiesResource(_sdk).RevokeCodeAsync(req, ct);
        }

        public Task<SessionModels.ApimodelsSessionInviteResponse> InviteAsync(
            PartiesInviteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new PartiesResource(_sdk).InviteAsync(req, ct);
        }

        public Task<SessionModels.ApimodelsPartySessionResponse> SetLeaderAsync(
            PartiesSetLeaderRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new PartiesResource(_sdk).SetLeaderAsync(req, ct);
        }

        public Task<SessionModels.ApimodelsGetPasswordResponse> GetPasswordAsync(
            PartiesGetPasswordRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new PartiesResource(_sdk).GetPasswordAsync(req, ct);
        }

        public Task UpdatePasswordAsync(
            PartiesUpdatePasswordRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new PartiesResource(_sdk).UpdatePasswordAsync(req, ct);
        }

        public Task<SessionModels.ApimodelsPartySessionResponse> JoinAsync(
            PartiesJoinRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new PartiesResource(_sdk).JoinAsync(req, ct);
        }

        public Task LeaveAsync(
            PartiesLeaveRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new PartiesResource(_sdk).LeaveAsync(req, ct);
        }

        public Task RejectInvitationAsync(
            PartiesRejectInvitationRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new PartiesResource(_sdk).RejectInvitationAsync(req, ct);
        }

        public Task CancelInvitationAsync(
            PartiesCancelInvitationRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new PartiesResource(_sdk).CancelInvitationAsync(req, ct);
        }

        public Task<SessionModels.ApimodelsKickResponse> KickAsync(
            PartiesKickRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new PartiesResource(_sdk).KickAsync(req, ct);
        }

        public Task<SessionModels.ApimodelsPartySessionResponse> CreateAsync(
            PartiesCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new PartiesResource(_sdk).CreateAsync(req, ct);
        }

        public Task<SessionModels.ApimodelsPartyQueryResponse> ListMyAsync(
            PartiesListMyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new PartiesResource(_sdk).ListMyAsync(req, ct);
        }

    }

    public class SessionPartiesAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SessionPartiesAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<SessionModels.ApimodelsPartyQueryResponse> SearchAsync(
            AdminPartiesSearchRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPartiesResource(_sdk).SearchAsync(req, ct);
        }

        public Task<SessionModels.ApimodelsDeleteBulkPartySessionsAPIResponse> BulkDeleteAsync(
            AdminPartiesBulkDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPartiesResource(_sdk).BulkDeleteAsync(req, ct);
        }

        public Task SyncNativeAsync(
            AdminPartiesSyncNativeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPartiesResource(_sdk).SyncNativeAsync(req, ct);
        }

    }


    public class SessionStorageAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SessionStorageAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public SessionStorageAdminAccessor Admin
        {
            get { return new SessionStorageAdminAccessor(_sdk); }
        }

        public Task<Dictionary<string, object>> GetPartyAsync(
            StorageGetPartyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new StorageResource(_sdk).GetPartyAsync(req, ct);
        }

        public Task<Dictionary<string, object>> UpsertPartyAsync(
            StorageUpsertPartyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new StorageResource(_sdk).UpsertPartyAsync(req, ct);
        }

        public Task<Dictionary<string, object>> UpsertPartyReservedAsync(
            StorageUpsertPartyReservedRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new StorageResource(_sdk).UpsertPartyReservedAsync(req, ct);
        }

        [System.Obsolete("Deprecated: use UpsertLeaderAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<Dictionary<string, object>> UpsertLeaderV1Async(
            StorageUpsertLeaderV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new StorageResource(_sdk).UpsertLeaderV1Async(req, ct);
        }

        public Task<Dictionary<string, object>> UpsertAsync(
            StorageUpsertRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new StorageResource(_sdk).UpsertAsync(req, ct);
        }

        public Task<Dictionary<string, object>> UpdateLeaderAsync(
            StorageUpdateLeaderRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new StorageResource(_sdk).UpdateLeaderAsync(req, ct);
        }

        public Task<Dictionary<string, object>> UpsertLeaderAsync(
            StorageUpsertLeaderRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new StorageResource(_sdk).UpsertLeaderAsync(req, ct);
        }

        public Task<Dictionary<string, object>> UpdateUserAsync(
            StorageUpdateUserRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new StorageResource(_sdk).UpdateUserAsync(req, ct);
        }

        public Task<Dictionary<string, object>> UpsertUserAsync(
            StorageUpsertUserRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new StorageResource(_sdk).UpsertUserAsync(req, ct);
        }

    }

    public class SessionStorageAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SessionStorageAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<Dictionary<string, object>> GetPartyAsync(
            AdminStorageGetPartyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStorageResource(_sdk).GetPartyAsync(req, ct);
        }

        public Task<Dictionary<string, object>> GetAsync(
            AdminStorageGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStorageResource(_sdk).GetAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminStorageDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStorageResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<Dictionary<string, object>> GetUserAsync(
            AdminStorageGetUserRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStorageResource(_sdk).GetUserAsync(req, ct);
        }

    }


    public class SessionPlatformCredentialsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SessionPlatformCredentialsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public SessionPlatformCredentialsAdminAccessor Admin
        {
            get { return new SessionPlatformCredentialsAdminAccessor(_sdk); }
        }

    }

    public class SessionPlatformCredentialsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SessionPlatformCredentialsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<SessionModels.ModelsPlatformCredentials> ListAsync(
            AdminPlatformCredentialsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPlatformCredentialsResource(_sdk).ListAsync(req, ct);
        }

        public Task<SessionModels.ModelsPlatformCredentials> UpdateAsync(
            AdminPlatformCredentialsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPlatformCredentialsResource(_sdk).UpdateAsync(req, ct);
        }

        public Task DeleteAllAsync(
            AdminPlatformCredentialsDeleteAllRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPlatformCredentialsResource(_sdk).DeleteAllAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminPlatformCredentialsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPlatformCredentialsResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<SessionModels.ApimodelsXblCertificateResponseBody> SyncAsync(
            AdminPlatformCredentialsSyncRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPlatformCredentialsResource(_sdk).SyncAsync(req, ct);
        }

        public Task UploadAsync(
            AdminPlatformCredentialsUploadRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPlatformCredentialsResource(_sdk).UploadAsync(req, ct);
        }

    }


    public class SessionRecentUsersAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SessionRecentUsersAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public SessionRecentUsersAdminAccessor Admin
        {
            get { return new SessionRecentUsersAdminAccessor(_sdk); }
        }

        public Task<SessionModels.ModelsRecentPlayerQueryResponse> GetAsync(
            RecentUsersGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new RecentUsersResource(_sdk).GetAsync(req, ct);
        }

        public Task<SessionModels.ModelsRecentPlayerQueryResponse> GetTeamAsync(
            RecentUsersGetTeamRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new RecentUsersResource(_sdk).GetTeamAsync(req, ct);
        }

    }

    public class SessionRecentUsersAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SessionRecentUsersAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<SessionModels.ModelsRecentPlayerQueryResponse> GetAsync(
            AdminRecentUsersGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRecentUsersResource(_sdk).GetAsync(req, ct);
        }

        public Task<SessionModels.ModelsRecentPlayerQueryResponse> GetTeamAsync(
            AdminRecentUsersGetTeamRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRecentUsersResource(_sdk).GetTeamAsync(req, ct);
        }

    }


    public class SessionUsersAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SessionUsersAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public SessionUsersAdminAccessor Admin
        {
            get { return new SessionUsersAdminAccessor(_sdk); }
        }

        public Task<SessionModels.ApimodelsPlayersCurrentPlatformResponse> BulkGetPlatformsAsync(
            UsersBulkGetPlatformsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).BulkGetPlatformsAsync(req, ct);
        }

        public Task<SessionModels.ApimodelsPlayerAttributesResponseBody> ListMyAttributesAsync(
            UsersListMyAttributesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).ListMyAttributesAsync(req, ct);
        }

        public Task<SessionModels.ApimodelsPlayerAttributesResponseBody> CreateMyAttributesAsync(
            UsersCreateMyAttributesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).CreateMyAttributesAsync(req, ct);
        }

        public Task DeleteAttributesAsync(
            UsersDeleteAttributesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).DeleteAttributesAsync(req, ct);
        }

    }

    public class SessionUsersAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SessionUsersAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<List<SessionModels.ApimodelsPlayerAttributesResponseBody>> BulkGetAttributesAsync(
            AdminUsersBulkGetAttributesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).BulkGetAttributesAsync(req, ct);
        }

        public Task<SessionModels.ApimodelsPlayerAttributesResponseBody> ListAttributesAsync(
            AdminUsersListAttributesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).ListAttributesAsync(req, ct);
        }

    }


    public static class SessionExtensions
    {
        public static Session Session(this IAccelByteInstance sdk)
        {
            sdk.RegisterService<Session>((s) => new Session(s));
            return sdk.Get<Session>();
        }
    }
}