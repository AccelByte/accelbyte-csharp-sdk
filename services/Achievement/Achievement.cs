// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System.Collections.Generic;
using System.Threading.Tasks;
using AccelByte.SDK;
using AchievementModels = AccelByte.SDK.Services.Achievement.Models;

namespace AccelByte.SDK.Services.Achievement
{




    public class Achievement : IAccelByteService
    {
        private readonly IAccelByteInstance _sdk;

        // Use the sdk.Achievement() extension method to obtain an instance.
        internal Achievement(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public AchievementAchievementsAccessor Achievements
        {
            get { return new AchievementAchievementsAccessor(_sdk); }
        }

        public AchievementCollaborativeProgressAccessor CollaborativeProgress
        {
            get { return new AchievementCollaborativeProgressAccessor(_sdk); }
        }

        public AchievementPlatformAchievementsAccessor PlatformAchievements
        {
            get { return new AchievementPlatformAchievementsAccessor(_sdk); }
        }

        public AchievementTagsAccessor Tags
        {
            get { return new AchievementTagsAccessor(_sdk); }
        }

        public AchievementUserProgressAccessor UserProgress
        {
            get { return new AchievementUserProgressAccessor(_sdk); }
        }

    }


    public class AchievementAchievementsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal AchievementAchievementsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public AchievementAchievementsAdminAccessor Admin
        {
            get { return new AchievementAchievementsAdminAccessor(_sdk); }
        }

        public Task<AchievementModels.ModelsPublicAchievementsResponse> ListAsync(
            AchievementsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AchievementsResource(_sdk).ListAsync(req, ct);
        }

        public Task<AchievementModels.ModelsPublicAchievementResponse> GetAsync(
            AchievementsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AchievementsResource(_sdk).GetAsync(req, ct);
        }

    }

    public class AchievementAchievementsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal AchievementAchievementsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<AchievementModels.ModelsPaginatedAchievementResponse> ListAsync(
            AdminAchievementsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAchievementsResource(_sdk).ListAsync(req, ct);
        }

        public Task<AchievementModels.ModelsAchievementResponse> CreateAsync(
            AdminAchievementsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAchievementsResource(_sdk).CreateAsync(req, ct);
        }

        public Task<System.IO.Stream> ExportAsync(
            AdminAchievementsExportRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAchievementsResource(_sdk).ExportAsync(req, ct);
        }

        public Task<AchievementModels.ServiceImportConfigResponse> ImportAsync(
            AdminAchievementsImportRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAchievementsResource(_sdk).ImportAsync(req, ct);
        }

        public Task<AchievementModels.ModelsAchievementResponse> GetAsync(
            AdminAchievementsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAchievementsResource(_sdk).GetAsync(req, ct);
        }

        public Task<AchievementModels.ModelsAchievementResponse> UpdateAsync(
            AdminAchievementsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAchievementsResource(_sdk).UpdateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminAchievementsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAchievementsResource(_sdk).DeleteAsync(req, ct);
        }

        public Task ReorderAsync(
            AdminAchievementsReorderRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAchievementsResource(_sdk).ReorderAsync(req, ct);
        }

    }


    public class AchievementCollaborativeProgressAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal AchievementCollaborativeProgressAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public AchievementCollaborativeProgressAdminAccessor Admin
        {
            get { return new AchievementCollaborativeProgressAdminAccessor(_sdk); }
        }

        public Task<AchievementModels.ModelsPaginatedGlobalAchievementResponse> ListAsync(
            CollaborativeProgressListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new CollaborativeProgressResource(_sdk).ListAsync(req, ct);
        }

        public Task<AchievementModels.ModelsPaginatedContributorResponse> ListContributorsAsync(
            CollaborativeProgressListContributorsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new CollaborativeProgressResource(_sdk).ListContributorsAsync(req, ct);
        }

        public Task<AchievementModels.ModelsPaginatedUserContributionResponse> ListContributionsAsync(
            CollaborativeProgressListContributionsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new CollaborativeProgressResource(_sdk).ListContributionsAsync(req, ct);
        }

        public Task ClaimRewardAsync(
            CollaborativeProgressClaimRewardRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new CollaborativeProgressResource(_sdk).ClaimRewardAsync(req, ct);
        }

    }

    public class AchievementCollaborativeProgressAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal AchievementCollaborativeProgressAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<AchievementModels.ModelsPaginatedGlobalAchievementResponse> ListAsync(
            AdminCollaborativeProgressListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCollaborativeProgressResource(_sdk).ListAsync(req, ct);
        }

        public Task<AchievementModels.ModelsPaginatedContributorResponse> ListContributorsAsync(
            AdminCollaborativeProgressListContributorsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCollaborativeProgressResource(_sdk).ListContributorsAsync(req, ct);
        }

        public Task ResetAsync(
            AdminCollaborativeProgressResetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCollaborativeProgressResource(_sdk).ResetAsync(req, ct);
        }

        public Task<AchievementModels.ModelsPaginatedUserContributionResponse> ListContributionsAsync(
            AdminCollaborativeProgressListContributionsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCollaborativeProgressResource(_sdk).ListContributionsAsync(req, ct);
        }

    }


    public class AchievementPlatformAchievementsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal AchievementPlatformAchievementsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public AchievementPlatformAchievementsAdminAccessor Admin
        {
            get { return new AchievementPlatformAchievementsAdminAccessor(_sdk); }
        }

    }

    public class AchievementPlatformAchievementsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal AchievementPlatformAchievementsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<AchievementModels.ModelsBulkCreatePSNEventResponse> BulkCreatePlaystationEventAsync(
            AdminPlatformAchievementsBulkCreatePlaystationEventRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPlatformAchievementsResource(_sdk).BulkCreatePlaystationEventAsync(req, ct);
        }

    }


    public class AchievementTagsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal AchievementTagsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public AchievementTagsAdminAccessor Admin
        {
            get { return new AchievementTagsAdminAccessor(_sdk); }
        }

        public Task<AchievementModels.ModelsPaginatedTagResponse> ListAsync(
            TagsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new TagsResource(_sdk).ListAsync(req, ct);
        }

    }

    public class AchievementTagsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal AchievementTagsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<AchievementModels.ModelsPaginatedTagResponse> ListAsync(
            AdminTagsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTagsResource(_sdk).ListAsync(req, ct);
        }

    }


    public class AchievementUserProgressAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal AchievementUserProgressAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public AchievementUserProgressAdminAccessor Admin
        {
            get { return new AchievementUserProgressAdminAccessor(_sdk); }
        }

        public Task<AchievementModels.ModelsPaginatedUserAchievementResponse> ListAsync(
            UserProgressListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserProgressResource(_sdk).ListAsync(req, ct);
        }

        public Task<List<AchievementModels.ModelsBulkUnlockAchievementResponse>> BulkUnlockAsync(
            UserProgressBulkUnlockRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserProgressResource(_sdk).BulkUnlockAsync(req, ct);
        }

        public Task UnlockAsync(
            UserProgressUnlockRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserProgressResource(_sdk).UnlockAsync(req, ct);
        }

    }

    public class AchievementUserProgressAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal AchievementUserProgressAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<AchievementModels.ModelsPaginatedUserAchievementResponse> ListAsync(
            AdminUserProgressListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserProgressResource(_sdk).ListAsync(req, ct);
        }

        public Task<List<AchievementModels.ModelsUserAchievementResponse>> BatchQueryAsync(
            AdminUserProgressBatchQueryRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserProgressResource(_sdk).BatchQueryAsync(req, ct);
        }

        public Task<List<AchievementModels.ModelsBulkUnlockAchievementResponse>> BulkUnlockAsync(
            AdminUserProgressBulkUnlockRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserProgressResource(_sdk).BulkUnlockAsync(req, ct);
        }

        public Task ResetAsync(
            AdminUserProgressResetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserProgressResource(_sdk).ResetAsync(req, ct);
        }

        public Task UnlockAsync(
            AdminUserProgressUnlockRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserProgressResource(_sdk).UnlockAsync(req, ct);
        }

    }


    public static class AchievementExtensions
    {
        public static Achievement Achievement(this IAccelByteInstance sdk)
        {
            sdk.RegisterService<Achievement>((s) => new Achievement(s));
            return sdk.Get<Achievement>();
        }
    }
}