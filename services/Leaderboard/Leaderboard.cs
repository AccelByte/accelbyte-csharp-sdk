// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System.Collections.Generic;
using System.Threading.Tasks;
using AccelByte.SDK;
using LeaderboardModels = AccelByte.SDK.Services.Leaderboard.Models;

namespace AccelByte.SDK.Services.Leaderboard
{




    public class Leaderboard : IAccelByteService
    {
        private readonly IAccelByteInstance _sdk;

        // Use the sdk.Leaderboard() extension method to obtain an instance.
        internal Leaderboard(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public LeaderboardLeaderboardsAccessor Leaderboards
        {
            get { return new LeaderboardLeaderboardsAccessor(_sdk); }
        }

        public LeaderboardGlobalRankingsAccessor GlobalRankings
        {
            get { return new LeaderboardGlobalRankingsAccessor(_sdk); }
        }

        public LeaderboardUserRankingsAccessor UserRankings
        {
            get { return new LeaderboardUserRankingsAccessor(_sdk); }
        }

        public LeaderboardVisibilityAccessor Visibility
        {
            get { return new LeaderboardVisibilityAccessor(_sdk); }
        }

    }


    public class LeaderboardLeaderboardsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal LeaderboardLeaderboardsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public LeaderboardLeaderboardsAdminAccessor Admin
        {
            get { return new LeaderboardLeaderboardsAdminAccessor(_sdk); }
        }

        [System.Obsolete("Deprecated: use GetAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<LeaderboardModels.ModelsGetAllLeaderboardConfigsPublicRespV1> GetV1Async(
            LeaderboardsGetV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new LeaderboardsResource(_sdk).GetV1Async(req, ct);
        }

        public Task<LeaderboardModels.ModelsLeaderboardConfigReqV1> CreateAsync(
            LeaderboardsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new LeaderboardsResource(_sdk).CreateAsync(req, ct);
        }

        [System.Obsolete("Deprecated: use GetAsync() instead. This is API v2, an older version kept for compatibility.")]
        public Task<LeaderboardModels.V2GetAllLeaderboardConfigsPublicResp> GetV2Async(
            LeaderboardsGetV2Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new LeaderboardsResource(_sdk).GetV2Async(req, ct);
        }

        public Task<LeaderboardModels.ModelsGetAllLeaderboardConfigsPublicResp> ListAsync(
            LeaderboardsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new LeaderboardsResource(_sdk).ListAsync(req, ct);
        }

        public Task<LeaderboardModels.ModelsGetLeaderboardConfigPublicResp> GetAsync(
            LeaderboardsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new LeaderboardsResource(_sdk).GetAsync(req, ct);
        }

    }

    public class LeaderboardLeaderboardsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal LeaderboardLeaderboardsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        [System.Obsolete("Deprecated: use ListAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<LeaderboardModels.ModelsGetAllLeaderboardConfigsRespV1> ListV1Async(
            AdminLeaderboardsListV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminLeaderboardsResource(_sdk).ListV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use CreateAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<LeaderboardModels.ModelsLeaderboardConfigReqV1> CreateV1Async(
            AdminLeaderboardsCreateV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminLeaderboardsResource(_sdk).CreateV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use BulkDeleteAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<LeaderboardModels.ModelsDeleteBulkLeaderboardsResp> BulkDeleteV1Async(
            AdminLeaderboardsBulkDeleteV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminLeaderboardsResource(_sdk).BulkDeleteV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use GetAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<LeaderboardModels.ModelsGetLeaderboardConfigRespV1> GetV1Async(
            AdminLeaderboardsGetV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminLeaderboardsResource(_sdk).GetV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use UpdateAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<LeaderboardModels.ModelsGetLeaderboardConfigRespV1> UpdateV1Async(
            AdminLeaderboardsUpdateV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminLeaderboardsResource(_sdk).UpdateV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use DeleteAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task DeleteV1Async(
            AdminLeaderboardsDeleteV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminLeaderboardsResource(_sdk).DeleteV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use DeletePermanentAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task DeletePermanentV1Async(
            AdminLeaderboardsDeletePermanentV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminLeaderboardsResource(_sdk).DeletePermanentV1Async(req, ct);
        }

        public Task<LeaderboardModels.ModelsGetAllLeaderboardConfigsResp> ListAsync(
            AdminLeaderboardsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminLeaderboardsResource(_sdk).ListAsync(req, ct);
        }

        public Task<LeaderboardModels.ModelsGetLeaderboardConfigResp> CreateAsync(
            AdminLeaderboardsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminLeaderboardsResource(_sdk).CreateAsync(req, ct);
        }

        public Task<LeaderboardModels.ModelsDeleteBulkLeaderboardsResp> BulkDeleteAsync(
            AdminLeaderboardsBulkDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminLeaderboardsResource(_sdk).BulkDeleteAsync(req, ct);
        }

        public Task<LeaderboardModels.ModelsGetLeaderboardConfigResp> GetAsync(
            AdminLeaderboardsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminLeaderboardsResource(_sdk).GetAsync(req, ct);
        }

        public Task<LeaderboardModels.ModelsGetLeaderboardConfigResp> UpdateAsync(
            AdminLeaderboardsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminLeaderboardsResource(_sdk).UpdateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminLeaderboardsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminLeaderboardsResource(_sdk).DeleteAsync(req, ct);
        }

        public Task DeletePermanentAsync(
            AdminLeaderboardsDeletePermanentRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminLeaderboardsResource(_sdk).DeletePermanentAsync(req, ct);
        }

    }


    public class LeaderboardGlobalRankingsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal LeaderboardGlobalRankingsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public LeaderboardGlobalRankingsAdminAccessor Admin
        {
            get { return new LeaderboardGlobalRankingsAdminAccessor(_sdk); }
        }

        [System.Obsolete("Deprecated: use ListAllTimeAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<LeaderboardModels.ModelsGetLeaderboardRankingResp> ListAllTimeV1Async(
            GlobalRankingsListAllTimeV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new GlobalRankingsResource(_sdk).ListAllTimeV1Async(req, ct);
        }

        public Task<List<LeaderboardModels.ModelsArchiveLeaderboardSignedURLResponse>> GetSnapshotUrlAsync(
            GlobalRankingsGetSnapshotUrlRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GlobalRankingsResource(_sdk).GetSnapshotUrlAsync(req, ct);
        }

        public Task<LeaderboardModels.ModelsGetLeaderboardRankingResp> ListMonthAsync(
            GlobalRankingsListMonthRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GlobalRankingsResource(_sdk).ListMonthAsync(req, ct);
        }

        public Task<LeaderboardModels.ModelsGetLeaderboardRankingResp> ListSeasonAsync(
            GlobalRankingsListSeasonRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GlobalRankingsResource(_sdk).ListSeasonAsync(req, ct);
        }

        public Task<LeaderboardModels.ModelsGetLeaderboardRankingResp> ListTodayAsync(
            GlobalRankingsListTodayRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GlobalRankingsResource(_sdk).ListTodayAsync(req, ct);
        }

        public Task<LeaderboardModels.ModelsGetLeaderboardRankingResp> ListWeekAsync(
            GlobalRankingsListWeekRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GlobalRankingsResource(_sdk).ListWeekAsync(req, ct);
        }

        [System.Obsolete("Deprecated: use ListAllTimeAsync() instead. This is API v2, an older version kept for compatibility.")]
        public Task<LeaderboardModels.V2GetPublicLeaderboardRankingResponse> ListAllTimeV2Async(
            GlobalRankingsListAllTimeV2Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new GlobalRankingsResource(_sdk).ListAllTimeV2Async(req, ct);
        }

        public Task<LeaderboardModels.ModelsGetLeaderboardRankingResp> ListAllTimeAsync(
            GlobalRankingsListAllTimeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GlobalRankingsResource(_sdk).ListAllTimeAsync(req, ct);
        }

        public Task<LeaderboardModels.ModelsGetLeaderboardRankingResp> ListCycleAsync(
            GlobalRankingsListCycleRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GlobalRankingsResource(_sdk).ListCycleAsync(req, ct);
        }

    }

    public class LeaderboardGlobalRankingsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal LeaderboardGlobalRankingsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<List<LeaderboardModels.ModelsArchiveLeaderboardSignedURLResponse>> GetSnapshotUrlAsync(
            AdminGlobalRankingsGetSnapshotUrlRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGlobalRankingsResource(_sdk).GetSnapshotUrlAsync(req, ct);
        }

        public Task SnapshotAsync(
            AdminGlobalRankingsSnapshotRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGlobalRankingsResource(_sdk).SnapshotAsync(req, ct);
        }

        [System.Obsolete("Deprecated: use ListAllTimeAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<LeaderboardModels.ModelsGetLeaderboardRankingResp> ListAllTimeV1Async(
            AdminGlobalRankingsListAllTimeV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGlobalRankingsResource(_sdk).ListAllTimeV1Async(req, ct);
        }

        public Task<LeaderboardModels.ModelsGetLeaderboardRankingResp> ListMonthAsync(
            AdminGlobalRankingsListMonthRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGlobalRankingsResource(_sdk).ListMonthAsync(req, ct);
        }

        [System.Obsolete("Deprecated: use ResetAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task ResetV1Async(
            AdminGlobalRankingsResetV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGlobalRankingsResource(_sdk).ResetV1Async(req, ct);
        }

        public Task<LeaderboardModels.ModelsGetLeaderboardRankingResp> ListSeasonAsync(
            AdminGlobalRankingsListSeasonRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGlobalRankingsResource(_sdk).ListSeasonAsync(req, ct);
        }

        public Task<LeaderboardModels.ModelsGetLeaderboardRankingResp> ListTodayAsync(
            AdminGlobalRankingsListTodayRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGlobalRankingsResource(_sdk).ListTodayAsync(req, ct);
        }

        public Task<LeaderboardModels.ModelsGetLeaderboardRankingResp> ListWeekAsync(
            AdminGlobalRankingsListWeekRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGlobalRankingsResource(_sdk).ListWeekAsync(req, ct);
        }

        public Task<LeaderboardModels.ModelsGetLeaderboardRankingResp> ListAllTimeAsync(
            AdminGlobalRankingsListAllTimeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGlobalRankingsResource(_sdk).ListAllTimeAsync(req, ct);
        }

        public Task<LeaderboardModels.ModelsGetLeaderboardRankingResp> ListCycleAsync(
            AdminGlobalRankingsListCycleRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGlobalRankingsResource(_sdk).ListCycleAsync(req, ct);
        }

        public Task ResetCycleAsync(
            AdminGlobalRankingsResetCycleRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGlobalRankingsResource(_sdk).ResetCycleAsync(req, ct);
        }

        public Task ResetAsync(
            AdminGlobalRankingsResetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGlobalRankingsResource(_sdk).ResetAsync(req, ct);
        }

    }


    public class LeaderboardUserRankingsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal LeaderboardUserRankingsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public LeaderboardUserRankingsAdminAccessor Admin
        {
            get { return new LeaderboardUserRankingsAdminAccessor(_sdk); }
        }

        [System.Obsolete("Deprecated: use ListAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<LeaderboardModels.ModelsUserRankingResponseV1> ListV1Async(
            UserRankingsListV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserRankingsResource(_sdk).ListV1Async(req, ct);
        }

        public Task ResetAsync(
            UserRankingsResetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserRankingsResource(_sdk).ResetAsync(req, ct);
        }

        public Task<LeaderboardModels.ModelsBulkUserRankingResponse> BulkGetAsync(
            UserRankingsBulkGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserRankingsResource(_sdk).BulkGetAsync(req, ct);
        }

        public Task<LeaderboardModels.ModelsUserRankingResponse> ListAsync(
            UserRankingsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserRankingsResource(_sdk).ListAsync(req, ct);
        }

    }

    public class LeaderboardUserRankingsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal LeaderboardUserRankingsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        [System.Obsolete("Deprecated: use ListAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<LeaderboardModels.ModelsUserRankingResponseV1> ListV1Async(
            AdminUserRankingsListV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserRankingsResource(_sdk).ListV1Async(req, ct);
        }

        public Task<LeaderboardModels.ModelsUpdateUserPointAdminV1Response> UpdatePointsAsync(
            AdminUserRankingsUpdatePointsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserRankingsResource(_sdk).UpdatePointsAsync(req, ct);
        }

        [System.Obsolete("Deprecated: use ResetAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task ResetV1Async(
            AdminUserRankingsResetV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserRankingsResource(_sdk).ResetV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use ResetAllAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task ResetAllV1Async(
            AdminUserRankingsResetAllV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserRankingsResource(_sdk).ResetAllV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use ListAllAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<LeaderboardModels.ModelsGetAllUserLeaderboardsRespV1> ListAllV1Async(
            AdminUserRankingsListAllV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserRankingsResource(_sdk).ListAllV1Async(req, ct);
        }

        public Task ResetCycleAsync(
            AdminUserRankingsResetCycleRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserRankingsResource(_sdk).ResetCycleAsync(req, ct);
        }

        public Task<LeaderboardModels.ModelsUserRankingResponse> ListAsync(
            AdminUserRankingsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserRankingsResource(_sdk).ListAsync(req, ct);
        }

        public Task ResetAsync(
            AdminUserRankingsResetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserRankingsResource(_sdk).ResetAsync(req, ct);
        }

        public Task ResetAllAsync(
            AdminUserRankingsResetAllRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserRankingsResource(_sdk).ResetAllAsync(req, ct);
        }

        public Task<LeaderboardModels.ModelsGetAllUserLeaderboardsResp> ListAllAsync(
            AdminUserRankingsListAllRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserRankingsResource(_sdk).ListAllAsync(req, ct);
        }

    }


    public class LeaderboardVisibilityAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal LeaderboardVisibilityAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public LeaderboardVisibilityAdminAccessor Admin
        {
            get { return new LeaderboardVisibilityAdminAccessor(_sdk); }
        }

    }

    public class LeaderboardVisibilityAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal LeaderboardVisibilityAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        [System.Obsolete("Deprecated: use ListHiddenAsync() instead. This is API v2, an older version kept for compatibility.")]
        public Task<LeaderboardModels.ModelsGetHiddenUserResponse> ListHiddenV2Async(
            AdminVisibilityListHiddenV2Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminVisibilityResource(_sdk).ListHiddenV2Async(req, ct);
        }

        [System.Obsolete("Deprecated: use GetUserStatusAsync() instead. This is API v2, an older version kept for compatibility.")]
        public Task<LeaderboardModels.ModelsGetUserVisibilityResponse> GetUserStatusV2Async(
            AdminVisibilityGetUserStatusV2Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminVisibilityResource(_sdk).GetUserStatusV2Async(req, ct);
        }

        [System.Obsolete("Deprecated: use SetUserStatusAsync() instead. This is API v2, an older version kept for compatibility.")]
        public Task<LeaderboardModels.ModelsGetUserVisibilityResponse> SetUserStatusV2Async(
            AdminVisibilitySetUserStatusV2Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminVisibilityResource(_sdk).SetUserStatusV2Async(req, ct);
        }

        [System.Obsolete("Deprecated: use SetUserStatusAllAsync() instead. This is API v2, an older version kept for compatibility.")]
        public Task<LeaderboardModels.ModelsGetUserVisibilityResponse> SetUserStatusAllV2Async(
            AdminVisibilitySetUserStatusAllV2Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminVisibilityResource(_sdk).SetUserStatusAllV2Async(req, ct);
        }

        public Task<LeaderboardModels.ModelsGetHiddenUserResponse> ListHiddenAsync(
            AdminVisibilityListHiddenRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminVisibilityResource(_sdk).ListHiddenAsync(req, ct);
        }

        public Task<LeaderboardModels.ModelsGetUserVisibilityResponse> GetUserStatusAsync(
            AdminVisibilityGetUserStatusRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminVisibilityResource(_sdk).GetUserStatusAsync(req, ct);
        }

        public Task<LeaderboardModels.ModelsGetUserVisibilityResponse> SetUserStatusAsync(
            AdminVisibilitySetUserStatusRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminVisibilityResource(_sdk).SetUserStatusAsync(req, ct);
        }

        public Task<LeaderboardModels.ModelsGetUserVisibilityResponse> SetUserStatusAllAsync(
            AdminVisibilitySetUserStatusAllRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminVisibilityResource(_sdk).SetUserStatusAllAsync(req, ct);
        }

    }


    public static class LeaderboardExtensions
    {
        public static Leaderboard Leaderboard(this IAccelByteInstance sdk)
        {
            sdk.RegisterService<Leaderboard>((s) => new Leaderboard(s));
            return sdk.Get<Leaderboard>();
        }
    }
}