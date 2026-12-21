// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System.Collections.Generic;
using System.Threading.Tasks;
using AccelByte.SDK;
using ChallengeModels = AccelByte.SDK.Services.Challenge.Models;

namespace AccelByte.SDK.Services.Challenge
{




    public class Challenge : IAccelByteService
    {
        private readonly IAccelByteInstance _sdk;

        // Use the sdk.Challenge() extension method to obtain an instance.
        internal Challenge(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public ChallengeChallengesAccessor Challenges
        {
            get { return new ChallengeChallengesAccessor(_sdk); }
        }

        public ChallengeUtilitiesAccessor Utilities
        {
            get { return new ChallengeUtilitiesAccessor(_sdk); }
        }

        public ChallengeGoalsAccessor Goals
        {
            get { return new ChallengeGoalsAccessor(_sdk); }
        }

        public ChallengeSchedulesAccessor Schedules
        {
            get { return new ChallengeSchedulesAccessor(_sdk); }
        }

        public ChallengeAssignmentPluginsAccessor AssignmentPlugins
        {
            get { return new ChallengeAssignmentPluginsAccessor(_sdk); }
        }

        public ChallengeProgressAccessor Progress
        {
            get { return new ChallengeProgressAccessor(_sdk); }
        }

        public ChallengeRetentionAccessor Retention
        {
            get { return new ChallengeRetentionAccessor(_sdk); }
        }

    }


    public class ChallengeChallengesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal ChallengeChallengesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public ChallengeChallengesAdminAccessor Admin
        {
            get { return new ChallengeChallengesAdminAccessor(_sdk); }
        }

        public Task<ChallengeModels.ModelListChallengeResponse> ListAsync(
            ChallengesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ChallengesResource(_sdk).ListAsync(req, ct);
        }

    }

    public class ChallengeChallengesAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal ChallengeChallengesAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<ChallengeModels.ModelListChallengeResponse> ListAsync(
            AdminChallengesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminChallengesResource(_sdk).ListAsync(req, ct);
        }

        public Task<ChallengeModels.ModelChallengeResponse> CreateAsync(
            AdminChallengesCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminChallengesResource(_sdk).CreateAsync(req, ct);
        }

        public Task<ChallengeModels.ModelListChallengeResponse> ListActiveAsync(
            AdminChallengesListActiveRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminChallengesResource(_sdk).ListActiveAsync(req, ct);
        }

        public Task<ChallengeModels.ModelChallengeResponse> GetAsync(
            AdminChallengesGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminChallengesResource(_sdk).GetAsync(req, ct);
        }

        public Task<ChallengeModels.ModelChallengeResponse> UpdateAsync(
            AdminChallengesUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminChallengesResource(_sdk).UpdateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminChallengesDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminChallengesResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<ChallengeModels.ModelListPeriodsResponse> ListPeriodsAsync(
            AdminChallengesListPeriodsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminChallengesResource(_sdk).ListPeriodsAsync(req, ct);
        }

        public Task<List<ChallengeModels.ModelSchedule>> RandomizeAsync(
            AdminChallengesRandomizeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminChallengesResource(_sdk).RandomizeAsync(req, ct);
        }

        public Task<ChallengeModels.ModelGetSlotsResponse> GetSlotsAsync(
            AdminChallengesGetSlotsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminChallengesResource(_sdk).GetSlotsAsync(req, ct);
        }

        public Task DeleteTiedAsync(
            AdminChallengesDeleteTiedRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminChallengesResource(_sdk).DeleteTiedAsync(req, ct);
        }

        public Task<ChallengeModels.ModelChallengeResponse> UpdateTiedScheduleAsync(
            AdminChallengesUpdateTiedScheduleRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminChallengesResource(_sdk).UpdateTiedScheduleAsync(req, ct);
        }

    }


    public class ChallengeUtilitiesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal ChallengeUtilitiesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public ChallengeUtilitiesAdminAccessor Admin
        {
            get { return new ChallengeUtilitiesAdminAccessor(_sdk); }
        }

    }

    public class ChallengeUtilitiesAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal ChallengeUtilitiesAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<ChallengeModels.ModelItemReferenceResponse> ListItemReferencesAsync(
            AdminUtilitiesListItemReferencesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUtilitiesResource(_sdk).ListItemReferencesAsync(req, ct);
        }

    }


    public class ChallengeGoalsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal ChallengeGoalsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public ChallengeGoalsAdminAccessor Admin
        {
            get { return new ChallengeGoalsAdminAccessor(_sdk); }
        }

        public Task<ChallengeModels.ModelGetGoalsResponse> ListAsync(
            GoalsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GoalsResource(_sdk).ListAsync(req, ct);
        }

    }

    public class ChallengeGoalsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal ChallengeGoalsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<ChallengeModels.ModelGetGoalsResponse> ListAsync(
            AdminGoalsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGoalsResource(_sdk).ListAsync(req, ct);
        }

        public Task<ChallengeModels.ModelGoalResponse> CreateAsync(
            AdminGoalsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGoalsResource(_sdk).CreateAsync(req, ct);
        }

        public Task<ChallengeModels.ModelGoalResponse> GetAsync(
            AdminGoalsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGoalsResource(_sdk).GetAsync(req, ct);
        }

        public Task<ChallengeModels.ModelGoalResponse> UpdateAsync(
            AdminGoalsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGoalsResource(_sdk).UpdateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminGoalsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGoalsResource(_sdk).DeleteAsync(req, ct);
        }

        public Task MoveToSlotAsync(
            AdminGoalsMoveToSlotRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGoalsResource(_sdk).MoveToSlotAsync(req, ct);
        }

    }


    public class ChallengeSchedulesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal ChallengeSchedulesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public ChallengeSchedulesAdminAccessor Admin
        {
            get { return new ChallengeSchedulesAdminAccessor(_sdk); }
        }

        public Task<ChallengeModels.ModelListScheduleByGoalResponse> ListByGoalAsync(
            SchedulesListByGoalRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new SchedulesResource(_sdk).ListByGoalAsync(req, ct);
        }

        public Task<ChallengeModels.ModelListSchedulesResponse> ListAsync(
            SchedulesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new SchedulesResource(_sdk).ListAsync(req, ct);
        }

    }

    public class ChallengeSchedulesAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal ChallengeSchedulesAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<ChallengeModels.ModelListScheduleByGoalResponse> ListByGoalAsync(
            AdminSchedulesListByGoalRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSchedulesResource(_sdk).ListByGoalAsync(req, ct);
        }

        public Task<ChallengeModels.ModelListSchedulesResponse> ListAsync(
            AdminSchedulesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSchedulesResource(_sdk).ListAsync(req, ct);
        }

    }


    public class ChallengeAssignmentPluginsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal ChallengeAssignmentPluginsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public ChallengeAssignmentPluginsAdminAccessor Admin
        {
            get { return new ChallengeAssignmentPluginsAdminAccessor(_sdk); }
        }

    }

    public class ChallengeAssignmentPluginsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal ChallengeAssignmentPluginsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<ChallengeModels.ModelPluginAssignmentResponse> GetAsync(
            AdminAssignmentPluginsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAssignmentPluginsResource(_sdk).GetAsync(req, ct);
        }

        public Task<ChallengeModels.ModelPluginAssignmentResponse> UpdateAsync(
            AdminAssignmentPluginsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAssignmentPluginsResource(_sdk).UpdateAsync(req, ct);
        }

        public Task<ChallengeModels.ModelPluginAssignmentResponse> CreateAsync(
            AdminAssignmentPluginsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAssignmentPluginsResource(_sdk).CreateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminAssignmentPluginsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAssignmentPluginsResource(_sdk).DeleteAsync(req, ct);
        }

    }


    public class ChallengeProgressAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal ChallengeProgressAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public ChallengeProgressAdminAccessor Admin
        {
            get { return new ChallengeProgressAdminAccessor(_sdk); }
        }

        public Task<ChallengeModels.ModelRecoverCycleResponse> RestoreMyCycleAsync(
            ProgressRestoreMyCycleRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ProgressResource(_sdk).RestoreMyCycleAsync(req, ct);
        }

        public Task<List<ChallengeModels.ModelUserReward>> ClaimMyRewardsByChallengeCodeAsync(
            ProgressClaimMyRewardsByChallengeCodeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ProgressResource(_sdk).ClaimMyRewardsByChallengeCodeAsync(req, ct);
        }

        public Task<ChallengeModels.ModelStreakRestartResponse> ResetMyStreakAsync(
            ProgressResetMyStreakRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ProgressResource(_sdk).ResetMyStreakAsync(req, ct);
        }

        public Task EvaluateAsync(
            ProgressEvaluateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ProgressResource(_sdk).EvaluateAsync(req, ct);
        }

        public Task<ChallengeModels.ModelUserProgressionResponse> ListMyAsync(
            ProgressListMyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ProgressResource(_sdk).ListMyAsync(req, ct);
        }

        public Task<ChallengeModels.ModelUserProgressionResponse> ListPastAsync(
            ProgressListPastRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ProgressResource(_sdk).ListPastAsync(req, ct);
        }

        public Task<ChallengeModels.ModelListUserRewardsResponse> ListMyRewardsAsync(
            ProgressListMyRewardsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ProgressResource(_sdk).ListMyRewardsAsync(req, ct);
        }

        public Task<List<ChallengeModels.ModelUserReward>> ClaimMyRewardsAsync(
            ProgressClaimMyRewardsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ProgressResource(_sdk).ClaimMyRewardsAsync(req, ct);
        }

    }

    public class ChallengeProgressAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal ChallengeProgressAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task EvaluateAsync(
            AdminProgressEvaluateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminProgressResource(_sdk).EvaluateAsync(req, ct);
        }

        public Task<ChallengeModels.ModelListFailedGrantsResponse> ListFailedGrantsAsync(
            AdminProgressListFailedGrantsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminProgressResource(_sdk).ListFailedGrantsAsync(req, ct);
        }

        public Task<List<ChallengeModels.ModelClaimUsersRewardsResponse>> ClaimRewardsByUserIdsAsync(
            AdminProgressClaimRewardsByUserIdsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminProgressResource(_sdk).ClaimRewardsByUserIdsAsync(req, ct);
        }

        public Task<List<ChallengeModels.ModelUserReward>> ClaimRewardsByChallengeCodeAsync(
            AdminProgressClaimRewardsByChallengeCodeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminProgressResource(_sdk).ClaimRewardsByChallengeCodeAsync(req, ct);
        }

        public Task<ChallengeModels.ModelFixStreakResponse> UpdateStreakAsync(
            AdminProgressUpdateStreakRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminProgressResource(_sdk).UpdateStreakAsync(req, ct);
        }

        public Task<ChallengeModels.ModelUserProgressionResponse> ListAsync(
            AdminProgressListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminProgressResource(_sdk).ListAsync(req, ct);
        }

        public Task<ChallengeModels.ModelListUserRewardsResponse> ListUserRewardsAsync(
            AdminProgressListUserRewardsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminProgressResource(_sdk).ListUserRewardsAsync(req, ct);
        }

        public Task<List<ChallengeModels.ModelUserReward>> ClaimRewardsAsync(
            AdminProgressClaimRewardsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminProgressResource(_sdk).ClaimRewardsAsync(req, ct);
        }

        public Task<ChallengeModels.ModelRegrantRewardsResponse> GrantFailedRewardsAsync(
            AdminProgressGrantFailedRewardsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminProgressResource(_sdk).GrantFailedRewardsAsync(req, ct);
        }

        public Task<ChallengeModels.ModelResolveFailedGrantsResponse> CancelFailedRewardsAsync(
            AdminProgressCancelFailedRewardsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminProgressResource(_sdk).CancelFailedRewardsAsync(req, ct);
        }

    }


    public class ChallengeRetentionAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal ChallengeRetentionAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public ChallengeRetentionAdminAccessor Admin
        {
            get { return new ChallengeRetentionAdminAccessor(_sdk); }
        }

    }

    public class ChallengeRetentionAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal ChallengeRetentionAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<ChallengeModels.ModelRetentionSettingsResponse> GetAsync(
            AdminRetentionGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRetentionResource(_sdk).GetAsync(req, ct);
        }

        public Task<ChallengeModels.ModelRetentionSettingsResponse> UpdateAsync(
            AdminRetentionUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRetentionResource(_sdk).UpdateAsync(req, ct);
        }

    }


    public static class ChallengeExtensions
    {
        public static Challenge Challenge(this IAccelByteInstance sdk)
        {
            sdk.RegisterService<Challenge>((s) => new Challenge(s));
            return sdk.Get<Challenge>();
        }
    }
}