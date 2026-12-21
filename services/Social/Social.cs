// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System.Collections.Generic;
using System.Threading.Tasks;
using AccelByte.SDK;
using SocialModels = AccelByte.SDK.Services.Social.Models;

namespace AccelByte.SDK.Services.Social
{




    public class Social : IAccelByteService
    {
        private readonly IAccelByteInstance _sdk;

        // Use the sdk.Social() extension method to obtain an instance.
        internal Social(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public SocialGlobalStatValuesAccessor GlobalStatValues
        {
            get { return new SocialGlobalStatValuesAccessor(_sdk); }
        }

        public SocialStatCyclesAccessor StatCycles
        {
            get { return new SocialStatCyclesAccessor(_sdk); }
        }

        public SocialUserStatValuesAccessor UserStatValues
        {
            get { return new SocialUserStatValuesAccessor(_sdk); }
        }

        public SocialStatDefinitionsAccessor StatDefinitions
        {
            get { return new SocialStatDefinitionsAccessor(_sdk); }
        }

        public SocialUserStatCyclesAccessor UserStatCycles
        {
            get { return new SocialUserStatCyclesAccessor(_sdk); }
        }

    }


    public class SocialGlobalStatValuesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SocialGlobalStatValuesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public SocialGlobalStatValuesAdminAccessor Admin
        {
            get { return new SocialGlobalStatValuesAdminAccessor(_sdk); }
        }

        public Task<SocialModels.GlobalStatItemPagingSlicedResult> ListAsync(
            GlobalStatValuesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GlobalStatValuesResource(_sdk).ListAsync(req, ct);
        }

        public Task<SocialModels.GlobalStatItemInfo> GetAsync(
            GlobalStatValuesGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GlobalStatValuesResource(_sdk).GetAsync(req, ct);
        }

    }

    public class SocialGlobalStatValuesAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SocialGlobalStatValuesAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<SocialModels.GlobalStatItemPagingSlicedResult> ListAsync(
            AdminGlobalStatValuesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGlobalStatValuesResource(_sdk).ListAsync(req, ct);
        }

        public Task<SocialModels.GlobalStatItemInfo> GetAsync(
            AdminGlobalStatValuesGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGlobalStatValuesResource(_sdk).GetAsync(req, ct);
        }

    }


    public class SocialStatCyclesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SocialStatCyclesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public SocialStatCyclesAdminAccessor Admin
        {
            get { return new SocialStatCyclesAdminAccessor(_sdk); }
        }

        public Task<SocialModels.StatCyclePagingSlicedResult> ListAsync(
            StatCyclesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new StatCyclesResource(_sdk).ListAsync(req, ct);
        }

        public Task<SocialModels.BulkStatCycleResult> BulkGetAsync(
            StatCyclesBulkGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new StatCyclesResource(_sdk).BulkGetAsync(req, ct);
        }

        public Task<SocialModels.StatCycleInfo> GetAsync(
            StatCyclesGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new StatCyclesResource(_sdk).GetAsync(req, ct);
        }

    }

    public class SocialStatCyclesAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SocialStatCyclesAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<SocialModels.StatCyclePagingSlicedResult> ListAsync(
            AdminStatCyclesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStatCyclesResource(_sdk).ListAsync(req, ct);
        }

        public Task<SocialModels.StatCycleInfo> CreateAsync(
            AdminStatCyclesCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStatCyclesResource(_sdk).CreateAsync(req, ct);
        }

        public Task<SocialModels.BulkStatCycleResult> BulkGetAsync(
            AdminStatCyclesBulkGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStatCyclesResource(_sdk).BulkGetAsync(req, ct);
        }

        public Task<System.IO.Stream> ExportAsync(
            AdminStatCyclesExportRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStatCyclesResource(_sdk).ExportAsync(req, ct);
        }

        public Task<SocialModels.StatImportInfo> ImportAsync(
            AdminStatCyclesImportRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStatCyclesResource(_sdk).ImportAsync(req, ct);
        }

        public Task<SocialModels.StatCycleInfo> GetAsync(
            AdminStatCyclesGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStatCyclesResource(_sdk).GetAsync(req, ct);
        }

        public Task<SocialModels.StatCycleInfo> UpdateAsync(
            AdminStatCyclesUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStatCyclesResource(_sdk).UpdateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminStatCyclesDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStatCyclesResource(_sdk).DeleteAsync(req, ct);
        }

        public Task ResetAsync(
            AdminStatCyclesResetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStatCyclesResource(_sdk).ResetAsync(req, ct);
        }

        public Task<List<SocialModels.BulkStatCycleOperationResult>> BulkAddAsync(
            AdminStatCyclesBulkAddRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStatCyclesResource(_sdk).BulkAddAsync(req, ct);
        }

        public Task<SocialModels.StatCycleInfo> StopAsync(
            AdminStatCyclesStopRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStatCyclesResource(_sdk).StopAsync(req, ct);
        }

    }


    public class SocialUserStatValuesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SocialUserStatValuesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public SocialUserStatValuesAdminAccessor Admin
        {
            get { return new SocialUserStatValuesAdminAccessor(_sdk); }
        }

        public Task<List<SocialModels.UserStatItemInfo>> BulkGetForUsersAsync(
            UserStatValuesBulkGetForUsersRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserStatValuesResource(_sdk).BulkGetForUsersAsync(req, ct);
        }

        public Task<List<SocialModels.BulkStatOperationResult>> BulkSetForUsersAsync(
            UserStatValuesBulkSetForUsersRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserStatValuesResource(_sdk).BulkSetForUsersAsync(req, ct);
        }

        [System.Obsolete("Deprecated: use BulkUpdateForUsersAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<List<SocialModels.BulkStatOperationResult>> BulkUpdateForUsersV1Async(
            UserStatValuesBulkUpdateForUsersV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserStatValuesResource(_sdk).BulkUpdateForUsersV1Async(req, ct);
        }

        public Task<List<SocialModels.BulkStatOperationResult>> BulkResetForUsersAsync(
            UserStatValuesBulkResetForUsersRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserStatValuesResource(_sdk).BulkResetForUsersAsync(req, ct);
        }

        public Task<SocialModels.UserStatItemPagingSlicedResult> ListMyAsync(
            UserStatValuesListMyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserStatValuesResource(_sdk).ListMyAsync(req, ct);
        }

        public Task<List<SocialModels.ADTOObjectForUserStatItemValue>> BulkGetMyAsync(
            UserStatValuesBulkGetMyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserStatValuesResource(_sdk).BulkGetMyAsync(req, ct);
        }

        public Task<SocialModels.UserStatItemPagingSlicedResult> ListAsync(
            UserStatValuesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserStatValuesResource(_sdk).ListAsync(req, ct);
        }

        public Task<List<SocialModels.BulkStatOperationResult>> BulkCreateAsync(
            UserStatValuesBulkCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserStatValuesResource(_sdk).BulkCreateAsync(req, ct);
        }

        [System.Obsolete("Deprecated: use BulkGetAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<List<SocialModels.ADTOObjectForUserStatItemValue>> BulkGetV1Async(
            UserStatValuesBulkGetV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserStatValuesResource(_sdk).BulkGetV1Async(req, ct);
        }

        public Task<List<SocialModels.BulkStatOperationResult>> BulkSetAsync(
            UserStatValuesBulkSetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserStatValuesResource(_sdk).BulkSetAsync(req, ct);
        }

        public Task<List<SocialModels.BulkStatOperationResult>> BulkUpdateUserAsync(
            UserStatValuesBulkUpdateUserRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserStatValuesResource(_sdk).BulkUpdateUserAsync(req, ct);
        }

        public Task<List<SocialModels.BulkStatOperationResult>> BulkResetAsync(
            UserStatValuesBulkResetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserStatValuesResource(_sdk).BulkResetAsync(req, ct);
        }

        public Task CreateAsync(
            UserStatValuesCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserStatValuesResource(_sdk).CreateAsync(req, ct);
        }

        public Task DeleteAsync(
            UserStatValuesDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserStatValuesResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<SocialModels.StatItemIncResult> SetAsync(
            UserStatValuesSetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserStatValuesResource(_sdk).SetAsync(req, ct);
        }

        [System.Obsolete("Deprecated: use UpdateAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<SocialModels.StatItemIncResult> UpdateV1Async(
            UserStatValuesUpdateV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserStatValuesResource(_sdk).UpdateV1Async(req, ct);
        }

        public Task<SocialModels.StatItemIncResult> ResetAsync(
            UserStatValuesResetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserStatValuesResource(_sdk).ResetAsync(req, ct);
        }

        public Task<List<SocialModels.BulkStatOperationResult>> BulkUpdateForUsersAsync(
            UserStatValuesBulkUpdateForUsersRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserStatValuesResource(_sdk).BulkUpdateForUsersAsync(req, ct);
        }

        public Task<List<SocialModels.ADTOObjectForUserStatItemValue>> BulkGetAsync(
            UserStatValuesBulkGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserStatValuesResource(_sdk).BulkGetAsync(req, ct);
        }

        public Task<List<SocialModels.BulkStatOperationResult>> BulkUpdateAsync(
            UserStatValuesBulkUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserStatValuesResource(_sdk).BulkUpdateAsync(req, ct);
        }

        public Task<SocialModels.StatItemIncResult> UpdateAsync(
            UserStatValuesUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserStatValuesResource(_sdk).UpdateAsync(req, ct);
        }

    }

    public class SocialUserStatValuesAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SocialUserStatValuesAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<List<SocialModels.UserStatItemInfo>> BulkGetForUsersAsync(
            AdminUserStatValuesBulkGetForUsersRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserStatValuesResource(_sdk).BulkGetForUsersAsync(req, ct);
        }

        public Task<List<SocialModels.BulkStatOperationResult>> BulkSetForUsersAsync(
            AdminUserStatValuesBulkSetForUsersRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserStatValuesResource(_sdk).BulkSetForUsersAsync(req, ct);
        }

        [System.Obsolete("Deprecated: use BulkUpdateForUsersAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<List<SocialModels.BulkStatOperationResult>> BulkUpdateForUsersV1Async(
            AdminUserStatValuesBulkUpdateForUsersV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserStatValuesResource(_sdk).BulkUpdateForUsersV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use BulkGetByCodeAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<List<SocialModels.ADTOObjectForUserStatItemValue>> BulkGetByCodeV1Async(
            AdminUserStatValuesBulkGetByCodeV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserStatValuesResource(_sdk).BulkGetByCodeV1Async(req, ct);
        }

        public Task<List<SocialModels.BulkStatOperationResult>> BulkResetForUsersAsync(
            AdminUserStatValuesBulkResetForUsersRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserStatValuesResource(_sdk).BulkResetForUsersAsync(req, ct);
        }

        public Task<SocialModels.StatItemValuePagingSlicedResult> GetAsync(
            AdminUserStatValuesGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserStatValuesResource(_sdk).GetAsync(req, ct);
        }

        [System.Obsolete("Deprecated: use ListAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<SocialModels.UserStatItemPagingSlicedResult> ListV1Async(
            AdminUserStatValuesListV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserStatValuesResource(_sdk).ListV1Async(req, ct);
        }

        public Task<List<SocialModels.BulkStatOperationResult>> BulkCreateAsync(
            AdminUserStatValuesBulkCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserStatValuesResource(_sdk).BulkCreateAsync(req, ct);
        }

        public Task<List<SocialModels.BulkStatOperationResult>> BulkSetAsync(
            AdminUserStatValuesBulkSetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserStatValuesResource(_sdk).BulkSetAsync(req, ct);
        }

        public Task<List<SocialModels.BulkStatOperationResult>> BulkUpdateUserAsync(
            AdminUserStatValuesBulkUpdateUserRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserStatValuesResource(_sdk).BulkUpdateUserAsync(req, ct);
        }

        [System.Obsolete("Deprecated: use BulkResetAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<List<SocialModels.BulkStatOperationResult>> BulkResetV1Async(
            AdminUserStatValuesBulkResetV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserStatValuesResource(_sdk).BulkResetV1Async(req, ct);
        }

        public Task CreateAsync(
            AdminUserStatValuesCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserStatValuesResource(_sdk).CreateAsync(req, ct);
        }

        [System.Obsolete("Deprecated: use DeleteAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task DeleteV1Async(
            AdminUserStatValuesDeleteV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserStatValuesResource(_sdk).DeleteV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use UpdateAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<SocialModels.StatItemIncResult> UpdateV1Async(
            AdminUserStatValuesUpdateV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserStatValuesResource(_sdk).UpdateV1Async(req, ct);
        }

        public Task<SocialModels.StatItemIncResult> ResetAsync(
            AdminUserStatValuesResetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserStatValuesResource(_sdk).ResetAsync(req, ct);
        }

        public Task<List<SocialModels.BulkStatOperationResult>> BulkUpdateForUsersAsync(
            AdminUserStatValuesBulkUpdateForUsersRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserStatValuesResource(_sdk).BulkUpdateForUsersAsync(req, ct);
        }

        public Task<List<SocialModels.ADTOObjectForUserStatItemValue>> BulkGetByCodeAsync(
            AdminUserStatValuesBulkGetByCodeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserStatValuesResource(_sdk).BulkGetByCodeAsync(req, ct);
        }

        public Task<List<SocialModels.ADTOObjectForUserStatItemValue>> ListAsync(
            AdminUserStatValuesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserStatValuesResource(_sdk).ListAsync(req, ct);
        }

        public Task<List<SocialModels.BulkStatOperationResult>> BulkUpdateAsync(
            AdminUserStatValuesBulkUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserStatValuesResource(_sdk).BulkUpdateAsync(req, ct);
        }

        public Task<List<SocialModels.ADTOObjectForUserStatItemValue>> BulkGetAsync(
            AdminUserStatValuesBulkGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserStatValuesResource(_sdk).BulkGetAsync(req, ct);
        }

        public Task<List<SocialModels.BulkStatOperationResult>> BulkResetAsync(
            AdminUserStatValuesBulkResetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserStatValuesResource(_sdk).BulkResetAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminUserStatValuesDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserStatValuesResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<SocialModels.StatItemIncResult> UpdateAsync(
            AdminUserStatValuesUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserStatValuesResource(_sdk).UpdateAsync(req, ct);
        }

    }


    public class SocialStatDefinitionsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SocialStatDefinitionsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public SocialStatDefinitionsAdminAccessor Admin
        {
            get { return new SocialStatDefinitionsAdminAccessor(_sdk); }
        }

        public Task<SocialModels.StatInfo> CreateAsync(
            StatDefinitionsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new StatDefinitionsResource(_sdk).CreateAsync(req, ct);
        }

    }

    public class SocialStatDefinitionsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SocialStatDefinitionsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<SocialModels.StatPagingSlicedResult> ListAsync(
            AdminStatDefinitionsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStatDefinitionsResource(_sdk).ListAsync(req, ct);
        }

        public Task<SocialModels.StatInfo> CreateAsync(
            AdminStatDefinitionsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStatDefinitionsResource(_sdk).CreateAsync(req, ct);
        }

        public Task<System.IO.Stream> ExportAsync(
            AdminStatDefinitionsExportRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStatDefinitionsResource(_sdk).ExportAsync(req, ct);
        }

        public Task<SocialModels.StatImportInfo> ImportAsync(
            AdminStatDefinitionsImportRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStatDefinitionsResource(_sdk).ImportAsync(req, ct);
        }

        public Task<SocialModels.StatPagingSlicedResult> SearchAsync(
            AdminStatDefinitionsSearchRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStatDefinitionsResource(_sdk).SearchAsync(req, ct);
        }

        public Task<SocialModels.StatInfo> GetAsync(
            AdminStatDefinitionsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStatDefinitionsResource(_sdk).GetAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminStatDefinitionsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStatDefinitionsResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<SocialModels.StatInfo> UpdateAsync(
            AdminStatDefinitionsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStatDefinitionsResource(_sdk).UpdateAsync(req, ct);
        }

        public Task DeleteTiedAsync(
            AdminStatDefinitionsDeleteTiedRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStatDefinitionsResource(_sdk).DeleteTiedAsync(req, ct);
        }

    }


    public class SocialUserStatCyclesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SocialUserStatCyclesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public SocialUserStatCyclesAdminAccessor Admin
        {
            get { return new SocialUserStatCyclesAdminAccessor(_sdk); }
        }

        public Task<SocialModels.UserStatCycleItemPagingSlicedResult> ListMyAsync(
            UserStatCyclesListMyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserStatCyclesResource(_sdk).ListMyAsync(req, ct);
        }

        public Task<SocialModels.UserStatCycleItemPagingSlicedResult> ListAsync(
            UserStatCyclesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserStatCyclesResource(_sdk).ListAsync(req, ct);
        }

    }

    public class SocialUserStatCyclesAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SocialUserStatCyclesAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<SocialModels.UserStatCycleItemPagingSlicedResult> ListAsync(
            AdminUserStatCyclesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserStatCyclesResource(_sdk).ListAsync(req, ct);
        }

    }


    public static class SocialExtensions
    {
        public static Social Social(this IAccelByteInstance sdk)
        {
            sdk.RegisterService<Social>((s) => new Social(s));
            return sdk.Get<Social>();
        }
    }
}