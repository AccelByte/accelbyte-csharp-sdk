// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System.Collections.Generic;
using System.Threading.Tasks;
using AccelByte.SDK;
using SeasonPassModels = AccelByte.SDK.Services.SeasonPass.Models;

namespace AccelByte.SDK.Services.SeasonPass
{




    public class SeasonPass : IAccelByteService
    {
        private readonly IAccelByteInstance _sdk;

        // Use the sdk.SeasonPass() extension method to obtain an instance.
        internal SeasonPass(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public SeasonPassSeasonsAccessor Seasons
        {
            get { return new SeasonPassSeasonsAccessor(_sdk); }
        }

        public SeasonPassProgressAccessor Progress
        {
            get { return new SeasonPassProgressAccessor(_sdk); }
        }

        public SeasonPassUtilitiesAccessor Utilities
        {
            get { return new SeasonPassUtilitiesAccessor(_sdk); }
        }

        public SeasonPassPassesAccessor Passes
        {
            get { return new SeasonPassPassesAccessor(_sdk); }
        }

        public SeasonPassRewardsAccessor Rewards
        {
            get { return new SeasonPassRewardsAccessor(_sdk); }
        }

        public SeasonPassTiersAccessor Tiers
        {
            get { return new SeasonPassTiersAccessor(_sdk); }
        }

    }


    public class SeasonPassSeasonsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SeasonPassSeasonsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public SeasonPassSeasonsAdminAccessor Admin
        {
            get { return new SeasonPassSeasonsAdminAccessor(_sdk); }
        }

        public Task<SeasonPassModels.LocalizedSeasonInfo> GetCurrentAsync(
            SeasonsGetCurrentRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new SeasonsResource(_sdk).GetCurrentAsync(req, ct);
        }

    }

    public class SeasonPassSeasonsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SeasonPassSeasonsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<System.IO.Stream> ExportAsync(
            AdminSeasonsExportRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSeasonsResource(_sdk).ExportAsync(req, ct);
        }

        public Task<SeasonPassModels.ListSeasonInfoPagingSlicedResult> ListAsync(
            AdminSeasonsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSeasonsResource(_sdk).ListAsync(req, ct);
        }

        public Task<SeasonPassModels.SeasonInfo> CreateAsync(
            AdminSeasonsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSeasonsResource(_sdk).CreateAsync(req, ct);
        }

        public Task<SeasonPassModels.SeasonSummary> GetCurrentAsync(
            AdminSeasonsGetCurrentRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSeasonsResource(_sdk).GetCurrentAsync(req, ct);
        }

        public Task<SeasonPassModels.SeasonInfo> GetAsync(
            AdminSeasonsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSeasonsResource(_sdk).GetAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminSeasonsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSeasonsResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<SeasonPassModels.SeasonInfo> UpdateAsync(
            AdminSeasonsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSeasonsResource(_sdk).UpdateAsync(req, ct);
        }

        public Task<SeasonPassModels.SeasonInfo> CloneAsync(
            AdminSeasonsCloneRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSeasonsResource(_sdk).CloneAsync(req, ct);
        }

        public Task<SeasonPassModels.FullSeasonInfo> GetFullAsync(
            AdminSeasonsGetFullRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSeasonsResource(_sdk).GetFullAsync(req, ct);
        }

        public Task<SeasonPassModels.SeasonInfo> PublishAsync(
            AdminSeasonsPublishRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSeasonsResource(_sdk).PublishAsync(req, ct);
        }

        public Task<SeasonPassModels.SeasonInfo> RetireAsync(
            AdminSeasonsRetireRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSeasonsResource(_sdk).RetireAsync(req, ct);
        }

        public Task<SeasonPassModels.SeasonInfo> UnpublishAsync(
            AdminSeasonsUnpublishRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSeasonsResource(_sdk).UnpublishAsync(req, ct);
        }

        public Task CheckPurchaseableAsync(
            AdminSeasonsCheckPurchaseableRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSeasonsResource(_sdk).CheckPurchaseableAsync(req, ct);
        }

    }


    public class SeasonPassProgressAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SeasonPassProgressAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public SeasonPassProgressAdminAccessor Admin
        {
            get { return new SeasonPassProgressAdminAccessor(_sdk); }
        }

        public Task<SeasonPassModels.ClaimableUserSeasonInfo> GetCurrentSeasonAsync(
            ProgressGetCurrentSeasonRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ProgressResource(_sdk).GetCurrentSeasonAsync(req, ct);
        }

        public Task<SeasonPassModels.ClaimableRewards> ClaimRewardsAsync(
            ProgressClaimRewardsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ProgressResource(_sdk).ClaimRewardsAsync(req, ct);
        }

        public Task<SeasonPassModels.ClaimableRewards> BulkClaimRewardsAsync(
            ProgressBulkClaimRewardsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ProgressResource(_sdk).BulkClaimRewardsAsync(req, ct);
        }

        public Task<SeasonPassModels.ClaimableUserSeasonInfo> GetSeasonAsync(
            ProgressGetSeasonRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ProgressResource(_sdk).GetSeasonAsync(req, ct);
        }

    }

    public class SeasonPassProgressAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SeasonPassProgressAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<List<SeasonPassModels.UserSeasonSummary>> GetBulkAsync(
            AdminProgressGetBulkRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminProgressResource(_sdk).GetBulkAsync(req, ct);
        }

        public Task<SeasonPassModels.ListUserSeasonInfoPagingSlicedResult> ListParticipatedSeasonsAsync(
            AdminProgressListParticipatedSeasonsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminProgressResource(_sdk).ListParticipatedSeasonsAsync(req, ct);
        }

        public Task<SeasonPassModels.UserSeasonSummary> GrantExperienceAsync(
            AdminProgressGrantExperienceRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminProgressResource(_sdk).GrantExperienceAsync(req, ct);
        }

        public Task<SeasonPassModels.Ownership> CheckSeasonOwnershipAsync(
            AdminProgressCheckSeasonOwnershipRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminProgressResource(_sdk).CheckSeasonOwnershipAsync(req, ct);
        }

        public Task<SeasonPassModels.UserSeasonSummary> GetAsync(
            AdminProgressGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminProgressResource(_sdk).GetAsync(req, ct);
        }

        public Task ResetAsync(
            AdminProgressResetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminProgressResource(_sdk).ResetAsync(req, ct);
        }

        public Task<SeasonPassModels.ExpGrantHistoryPagingSlicedResult> GetExperienceHistoryAsync(
            AdminProgressGetExperienceHistoryRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminProgressResource(_sdk).GetExperienceHistoryAsync(req, ct);
        }

        public Task<SeasonPassModels.ReasonTagsResult> ListExperienceHistoryTagsAsync(
            AdminProgressListExperienceHistoryTagsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminProgressResource(_sdk).ListExperienceHistoryTagsAsync(req, ct);
        }

        public Task<SeasonPassModels.ClaimableUserSeasonInfo> GetSeasonAsync(
            AdminProgressGetSeasonRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminProgressResource(_sdk).GetSeasonAsync(req, ct);
        }

    }


    public class SeasonPassUtilitiesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SeasonPassUtilitiesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public SeasonPassUtilitiesAdminAccessor Admin
        {
            get { return new SeasonPassUtilitiesAdminAccessor(_sdk); }
        }

    }

    public class SeasonPassUtilitiesAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SeasonPassUtilitiesAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<SeasonPassModels.ItemReferenceInfo> ListItemReferencesAsync(
            AdminUtilitiesListItemReferencesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUtilitiesResource(_sdk).ListItemReferencesAsync(req, ct);
        }

    }


    public class SeasonPassPassesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SeasonPassPassesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public SeasonPassPassesAdminAccessor Admin
        {
            get { return new SeasonPassPassesAdminAccessor(_sdk); }
        }

    }

    public class SeasonPassPassesAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SeasonPassPassesAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<List<SeasonPassModels.PassInfo>> ListAsync(
            AdminPassesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPassesResource(_sdk).ListAsync(req, ct);
        }

        public Task<SeasonPassModels.PassInfo> CreateAsync(
            AdminPassesCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPassesResource(_sdk).CreateAsync(req, ct);
        }

        public Task<SeasonPassModels.PassInfo> GetAsync(
            AdminPassesGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPassesResource(_sdk).GetAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminPassesDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPassesResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<SeasonPassModels.PassInfo> UpdateAsync(
            AdminPassesUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPassesResource(_sdk).UpdateAsync(req, ct);
        }

        public Task<SeasonPassModels.UserSeasonSummary> GrantAsync(
            AdminPassesGrantRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPassesResource(_sdk).GrantAsync(req, ct);
        }

    }


    public class SeasonPassRewardsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SeasonPassRewardsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public SeasonPassRewardsAdminAccessor Admin
        {
            get { return new SeasonPassRewardsAdminAccessor(_sdk); }
        }

    }

    public class SeasonPassRewardsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SeasonPassRewardsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<List<SeasonPassModels.RewardInfo>> ListAsync(
            AdminRewardsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRewardsResource(_sdk).ListAsync(req, ct);
        }

        public Task<SeasonPassModels.RewardInfo> CreateAsync(
            AdminRewardsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRewardsResource(_sdk).CreateAsync(req, ct);
        }

        public Task<SeasonPassModels.RewardInfo> GetAsync(
            AdminRewardsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRewardsResource(_sdk).GetAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminRewardsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRewardsResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<SeasonPassModels.RewardInfo> UpdateAsync(
            AdminRewardsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRewardsResource(_sdk).UpdateAsync(req, ct);
        }

    }


    public class SeasonPassTiersAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SeasonPassTiersAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public SeasonPassTiersAdminAccessor Admin
        {
            get { return new SeasonPassTiersAdminAccessor(_sdk); }
        }

    }

    public class SeasonPassTiersAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SeasonPassTiersAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<SeasonPassModels.TierPagingSlicedResult> ListAsync(
            AdminTiersListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTiersResource(_sdk).ListAsync(req, ct);
        }

        public Task<List<SeasonPassModels.Tier>> CreateAsync(
            AdminTiersCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTiersResource(_sdk).CreateAsync(req, ct);
        }

        public Task<SeasonPassModels.Tier> UpdateAsync(
            AdminTiersUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTiersResource(_sdk).UpdateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminTiersDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTiersResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<SeasonPassModels.Tier> ReorderAsync(
            AdminTiersReorderRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTiersResource(_sdk).ReorderAsync(req, ct);
        }

        public Task<SeasonPassModels.UserSeasonSummary> GrantAsync(
            AdminTiersGrantRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTiersResource(_sdk).GrantAsync(req, ct);
        }

    }


    public static class SeasonPassExtensions
    {
        public static SeasonPass SeasonPass(this IAccelByteInstance sdk)
        {
            sdk.RegisterService<SeasonPass>((s) => new SeasonPass(s));
            return sdk.Get<SeasonPass>();
        }
    }
}