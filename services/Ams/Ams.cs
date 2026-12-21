// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System.Collections.Generic;
using System.Threading.Tasks;
using AccelByte.SDK;
using AmsModels = AccelByte.SDK.Services.Ams.Models;

namespace AccelByte.SDK.Services.Ams
{




    public class Ams : IAccelByteService
    {
        private readonly IAccelByteInstance _sdk;

        // Use the sdk.Ams() extension method to obtain an instance.
        internal Ams(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public AmsFleetCommanderAccessor FleetCommander
        {
            get { return new AmsFleetCommanderAccessor(_sdk); }
        }

        public AmsAccountAccessor Account
        {
            get { return new AmsAccountAccessor(_sdk); }
        }

        public AmsArtifactsAccessor Artifacts
        {
            get { return new AmsArtifactsAccessor(_sdk); }
        }

        public AmsDevServerConfigAccessor DevServerConfig
        {
            get { return new AmsDevServerConfigAccessor(_sdk); }
        }

        public AmsFleetsAccessor Fleets
        {
            get { return new AmsFleetsAccessor(_sdk); }
        }

        public AmsDedicatedServersAccessor DedicatedServers
        {
            get { return new AmsDedicatedServersAccessor(_sdk); }
        }

        public AmsImagesAccessor Images
        {
            get { return new AmsImagesAccessor(_sdk); }
        }

        public AmsQosAccessor Qos
        {
            get { return new AmsQosAccessor(_sdk); }
        }

        public AmsInfoAccessor Info
        {
            get { return new AmsInfoAccessor(_sdk); }
        }

        public AmsWatchdogsAccessor Watchdogs
        {
            get { return new AmsWatchdogsAccessor(_sdk); }
        }

    }


    public class AmsFleetCommanderAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal AmsFleetCommanderAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task CheckAuthAsync(
            FleetCommanderCheckAuthRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new FleetCommanderResource(_sdk).CheckAuthAsync(req, ct);
        }

        public Task GetVersionAsync(
            FleetCommanderGetVersionRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new FleetCommanderResource(_sdk).GetVersionAsync(req, ct);
        }

    }


    public class AmsAccountAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal AmsAccountAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public AmsAccountAdminAccessor Admin
        {
            get { return new AmsAccountAdminAccessor(_sdk); }
        }

        public Task<AmsModels.ApiAccountResponse> GetAsync(
            AccountGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AccountResource(_sdk).GetAsync(req, ct);
        }

    }

    public class AmsAccountAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal AmsAccountAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<AmsModels.ApiAccountResponse> GetAsync(
            AdminAccountGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAccountResource(_sdk).GetAsync(req, ct);
        }

        public Task<AmsModels.ApiAccountCreateResponse> CreateAsync(
            AdminAccountCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAccountResource(_sdk).CreateAsync(req, ct);
        }

        public Task<AmsModels.ApiAccountLinkTokenResponse> GetLinkTokenAsync(
            AdminAccountGetLinkTokenRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAccountResource(_sdk).GetLinkTokenAsync(req, ct);
        }

        public Task<AmsModels.ApiAccountLinkResponse> LinkAsync(
            AdminAccountLinkRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAccountResource(_sdk).LinkAsync(req, ct);
        }

    }


    public class AmsArtifactsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal AmsArtifactsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public AmsArtifactsAdminAccessor Admin
        {
            get { return new AmsArtifactsAdminAccessor(_sdk); }
        }

    }

    public class AmsArtifactsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal AmsArtifactsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<AmsModels.ApiArtifactListResponse> GetAsync(
            AdminArtifactsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminArtifactsResource(_sdk).GetAsync(req, ct);
        }

        public Task BulkDeleteAsync(
            AdminArtifactsBulkDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminArtifactsResource(_sdk).BulkDeleteAsync(req, ct);
        }

        public Task<AmsModels.ApiArtifactUsageResponse> GetUsageAsync(
            AdminArtifactsGetUsageRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminArtifactsResource(_sdk).GetUsageAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminArtifactsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminArtifactsResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<AmsModels.ApiArtifactURLResponse> GetDownloadUrlAsync(
            AdminArtifactsGetDownloadUrlRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminArtifactsResource(_sdk).GetDownloadUrlAsync(req, ct);
        }

        public Task<AmsModels.ApiFleetArtifactsSampleRules> GetFleetSamplingRulesAsync(
            AdminArtifactsGetFleetSamplingRulesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminArtifactsResource(_sdk).GetFleetSamplingRulesAsync(req, ct);
        }

        public Task<AmsModels.ApiFleetArtifactsSampleRules> SetFleetSamplingRulesAsync(
            AdminArtifactsSetFleetSamplingRulesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminArtifactsResource(_sdk).SetFleetSamplingRulesAsync(req, ct);
        }

    }


    public class AmsDevServerConfigAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal AmsDevServerConfigAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public AmsDevServerConfigAdminAccessor Admin
        {
            get { return new AmsDevServerConfigAdminAccessor(_sdk); }
        }

    }

    public class AmsDevServerConfigAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal AmsDevServerConfigAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<AmsModels.ApiDevelopmentServerConfigurationListResponse> ListAsync(
            AdminDevServerConfigListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminDevServerConfigResource(_sdk).ListAsync(req, ct);
        }

        public Task<AmsModels.ApiDevelopmentServerConfigurationCreateResponse> CreateAsync(
            AdminDevServerConfigCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminDevServerConfigResource(_sdk).CreateAsync(req, ct);
        }

        public Task<AmsModels.ApiDevelopmentServerConfigurationGetResponse> GetAsync(
            AdminDevServerConfigGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminDevServerConfigResource(_sdk).GetAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminDevServerConfigDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminDevServerConfigResource(_sdk).DeleteAsync(req, ct);
        }

        public Task UpdateAsync(
            AdminDevServerConfigUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminDevServerConfigResource(_sdk).UpdateAsync(req, ct);
        }

    }


    public class AmsFleetsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal AmsFleetsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public AmsFleetsAdminAccessor Admin
        {
            get { return new AmsFleetsAdminAccessor(_sdk); }
        }

    }

    public class AmsFleetsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal AmsFleetsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<AmsModels.ApiFleetListResponse> ListAsync(
            AdminFleetsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminFleetsResource(_sdk).ListAsync(req, ct);
        }

        public Task<AmsModels.ApiFleetCreateResponse> CreateAsync(
            AdminFleetsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminFleetsResource(_sdk).CreateAsync(req, ct);
        }

        public Task<AmsModels.ApiFleetBulkDeleteResponse> BulkDeleteAsync(
            AdminFleetsBulkDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminFleetsResource(_sdk).BulkDeleteAsync(req, ct);
        }

        public Task<AmsModels.ApiFleetGetResponse> GetAsync(
            AdminFleetsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminFleetsResource(_sdk).GetAsync(req, ct);
        }

        public Task UpdateAsync(
            AdminFleetsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminFleetsResource(_sdk).UpdateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminFleetsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminFleetsResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<AmsModels.ApiFleetServersResponse> GetDedicatedServerAsync(
            AdminFleetsGetDedicatedServerRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminFleetsResource(_sdk).GetDedicatedServerAsync(req, ct);
        }

    }


    public class AmsDedicatedServersAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal AmsDedicatedServersAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public AmsDedicatedServersAdminAccessor Admin
        {
            get { return new AmsDedicatedServersAdminAccessor(_sdk); }
        }

        public Task<AmsModels.ApiFleetClaimResponse> ClaimByFleetIdAsync(
            DedicatedServersClaimByFleetIdRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new DedicatedServersResource(_sdk).ClaimByFleetIdAsync(req, ct);
        }

        public Task<AmsModels.ApiFleetClaimResponse> ClaimByKeysAsync(
            DedicatedServersClaimByKeysRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new DedicatedServersResource(_sdk).ClaimByKeysAsync(req, ct);
        }

    }

    public class AmsDedicatedServersAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal AmsDedicatedServersAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<AmsModels.ApiDSHistoryList> GetHistoryByFleetIdAsync(
            AdminDedicatedServersGetHistoryByFleetIdRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminDedicatedServersResource(_sdk).GetHistoryByFleetIdAsync(req, ct);
        }

        public Task<AmsModels.ApiFleetServerInfoResponse> GetInfoAsync(
            AdminDedicatedServersGetInfoRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminDedicatedServersResource(_sdk).GetInfoAsync(req, ct);
        }

        public Task<AmsModels.ApiFleetServerConnectionInfoResponse> GetConnectionInfoAsync(
            AdminDedicatedServersGetConnectionInfoRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminDedicatedServersResource(_sdk).GetConnectionInfoAsync(req, ct);
        }

        public Task<AmsModels.ApiFleetServerHistoryResponse> GetHistoryAsync(
            AdminDedicatedServersGetHistoryRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminDedicatedServersResource(_sdk).GetHistoryAsync(req, ct);
        }

    }


    public class AmsImagesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal AmsImagesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public AmsImagesAdminAccessor Admin
        {
            get { return new AmsImagesAdminAccessor(_sdk); }
        }

    }

    public class AmsImagesAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal AmsImagesAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<AmsModels.ApiImageList> ListAsync(
            AdminImagesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminImagesResource(_sdk).ListAsync(req, ct);
        }

        public Task<AmsModels.ApiImageStorage> GetStorageAsync(
            AdminImagesGetStorageRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminImagesResource(_sdk).GetStorageAsync(req, ct);
        }

        public Task<AmsModels.ApiImageDetails> GetAsync(
            AdminImagesGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminImagesResource(_sdk).GetAsync(req, ct);
        }

        public Task MarkForDeletionAsync(
            AdminImagesMarkForDeletionRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminImagesResource(_sdk).MarkForDeletionAsync(req, ct);
        }

        public Task<AmsModels.ApiImageDetails> UpdateAsync(
            AdminImagesUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminImagesResource(_sdk).UpdateAsync(req, ct);
        }

        public Task UnmarkForDeletionAsync(
            AdminImagesUnmarkForDeletionRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminImagesResource(_sdk).UnmarkForDeletionAsync(req, ct);
        }

    }


    public class AmsQosAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal AmsQosAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public AmsQosAdminAccessor Admin
        {
            get { return new AmsQosAdminAccessor(_sdk); }
        }

    }

    public class AmsQosAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal AmsQosAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<AmsModels.ApiQoSEndpointResponse> ListRegionsAsync(
            AdminQosListRegionsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminQosResource(_sdk).ListRegionsAsync(req, ct);
        }

        public Task UpdateRegionAsync(
            AdminQosUpdateRegionRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminQosResource(_sdk).UpdateRegionAsync(req, ct);
        }

    }


    public class AmsInfoAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal AmsInfoAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public AmsInfoAdminAccessor Admin
        {
            get { return new AmsInfoAdminAccessor(_sdk); }
        }

        public Task GetUploadUrlAsync(
            InfoGetUploadUrlRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new InfoResource(_sdk).GetUploadUrlAsync(req, ct);
        }

    }

    public class AmsInfoAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal AmsInfoAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<AmsModels.ApiAMSRegionsResponse> ListRegionsAsync(
            AdminInfoListRegionsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminInfoResource(_sdk).ListRegionsAsync(req, ct);
        }

        public Task<AmsModels.ApiInstanceTypesResponse> ListSupportedInstancesAsync(
            AdminInfoListSupportedInstancesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminInfoResource(_sdk).ListSupportedInstancesAsync(req, ct);
        }

    }


    public class AmsWatchdogsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal AmsWatchdogsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task ConnectLocalAsync(
            WatchdogsConnectLocalRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new WatchdogsResource(_sdk).ConnectLocalAsync(req, ct);
        }

        public Task ConnectAsync(
            WatchdogsConnectRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new WatchdogsResource(_sdk).ConnectAsync(req, ct);
        }

    }


    public static class AmsExtensions
    {
        public static Ams Ams(this IAccelByteInstance sdk)
        {
            sdk.RegisterService<Ams>((s) => new Ams(s));
            return sdk.Get<Ams>();
        }
    }
}