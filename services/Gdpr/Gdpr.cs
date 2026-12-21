// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System.Collections.Generic;
using System.Threading.Tasks;
using AccelByte.SDK;
using GdprModels = AccelByte.SDK.Services.Gdpr.Models;

namespace AccelByte.SDK.Services.Gdpr
{




    public class Gdpr : IAccelByteService
    {
        private readonly IAccelByteInstance _sdk;

        // Use the sdk.Gdpr() extension method to obtain an instance.
        internal Gdpr(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public GdprUserDeletionRequestsAccessor UserDeletionRequests
        {
            get { return new GdprUserDeletionRequestsAccessor(_sdk); }
        }

        public GdprConfigAccessor Config
        {
            get { return new GdprConfigAccessor(_sdk); }
        }

        public GdprPlatformClosureAccessor PlatformClosure
        {
            get { return new GdprPlatformClosureAccessor(_sdk); }
        }

        public GdprUserAccessRequestsAccessor UserAccessRequests
        {
            get { return new GdprUserAccessRequestsAccessor(_sdk); }
        }

        public GdprUserDeletionRequestsS2sAccessor UserDeletionRequestsS2s
        {
            get { return new GdprUserDeletionRequestsS2sAccessor(_sdk); }
        }

        public GdprUserAccessRequestsS2sAccessor UserAccessRequestsS2s
        {
            get { return new GdprUserAccessRequestsS2sAccessor(_sdk); }
        }

    }


    public class GdprUserDeletionRequestsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal GdprUserDeletionRequestsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public GdprUserDeletionRequestsAdminAccessor Admin
        {
            get { return new GdprUserDeletionRequestsAdminAccessor(_sdk); }
        }

        public Task<GdprModels.ModelsRequestDeleteResponse> SubmitAsync(
            UserDeletionRequestsSubmitRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserDeletionRequestsResource(_sdk).SubmitAsync(req, ct);
        }

        public Task CancelAllAsync(
            UserDeletionRequestsCancelAllRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserDeletionRequestsResource(_sdk).CancelAllAsync(req, ct);
        }

        public Task<GdprModels.ModelsDeletionStatus> GetAsync(
            UserDeletionRequestsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserDeletionRequestsResource(_sdk).GetAsync(req, ct);
        }

        public Task<GdprModels.ModelsRequestDeleteResponse> SubmitMyAsync(
            UserDeletionRequestsSubmitMyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserDeletionRequestsResource(_sdk).SubmitMyAsync(req, ct);
        }

        public Task CancelAllMyAsync(
            UserDeletionRequestsCancelAllMyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserDeletionRequestsResource(_sdk).CancelAllMyAsync(req, ct);
        }

        public Task<GdprModels.ModelsDeletionStatus> GetMyAsync(
            UserDeletionRequestsGetMyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserDeletionRequestsResource(_sdk).GetMyAsync(req, ct);
        }

        public Task<GdprModels.ModelsRequestDeleteResponse> SubmitHeadlessMyAsync(
            UserDeletionRequestsSubmitHeadlessMyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserDeletionRequestsResource(_sdk).SubmitHeadlessMyAsync(req, ct);
        }

    }

    public class GdprUserDeletionRequestsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal GdprUserDeletionRequestsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<GdprModels.ModelsListDeletionDataResponse> ListAllAsync(
            AdminUserDeletionRequestsListAllRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserDeletionRequestsResource(_sdk).ListAllAsync(req, ct);
        }

        public Task<GdprModels.ModelsDeletionData> GetAsync(
            AdminUserDeletionRequestsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserDeletionRequestsResource(_sdk).GetAsync(req, ct);
        }

        public Task<GdprModels.ModelsRequestDeleteResponse> SubmitAsync(
            AdminUserDeletionRequestsSubmitRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserDeletionRequestsResource(_sdk).SubmitAsync(req, ct);
        }

        public Task CancelAllAsync(
            AdminUserDeletionRequestsCancelAllRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserDeletionRequestsResource(_sdk).CancelAllAsync(req, ct);
        }

    }


    public class GdprConfigAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal GdprConfigAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public GdprConfigAdminAccessor Admin
        {
            get { return new GdprConfigAdminAccessor(_sdk); }
        }

    }

    public class GdprConfigAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal GdprConfigAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<List<string>> GetAdminEmailAsync(
            AdminConfigGetAdminEmailRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).GetAdminEmailAsync(req, ct);
        }

        public Task UpdateAdminEmailAsync(
            AdminConfigUpdateAdminEmailRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).UpdateAdminEmailAsync(req, ct);
        }

        public Task AddAdminEmailAsync(
            AdminConfigAddAdminEmailRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).AddAdminEmailAsync(req, ct);
        }

        public Task RemoveAdminEmailAsync(
            AdminConfigRemoveAdminEmailRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).RemoveAdminEmailAsync(req, ct);
        }

        public Task<GdprModels.DtoServicesConfigurationResponse> ListServicesAsync(
            AdminConfigListServicesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).ListServicesAsync(req, ct);
        }

        public Task<GdprModels.DtoServiceConfigurationUpdateRequest> UpdateServicesAsync(
            AdminConfigUpdateServicesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).UpdateServicesAsync(req, ct);
        }

        public Task ResetServicesAsync(
            AdminConfigResetServicesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).ResetServicesAsync(req, ct);
        }

    }


    public class GdprPlatformClosureAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal GdprPlatformClosureAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public GdprPlatformClosureAdminAccessor Admin
        {
            get { return new GdprPlatformClosureAdminAccessor(_sdk); }
        }

    }

    public class GdprPlatformClosureAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal GdprPlatformClosureAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<GdprModels.DtoPlatformAccountClosureClientsResponse> ListClientsAsync(
            AdminPlatformClosureListClientsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPlatformClosureResource(_sdk).ListClientsAsync(req, ct);
        }

        public Task<GdprModels.DtoXboxBPCertValidationResponse> ValidateXboxBusinessPartnerCertificateAsync(
            AdminPlatformClosureValidateXboxBusinessPartnerCertificateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPlatformClosureResource(_sdk).ValidateXboxBusinessPartnerCertificateAsync(req, ct);
        }

        public Task<GdprModels.DtoPlatformAccountClosureClientResponse> GetClientAsync(
            AdminPlatformClosureGetClientRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPlatformClosureResource(_sdk).GetClientAsync(req, ct);
        }

        public Task UpdateClientAsync(
            AdminPlatformClosureUpdateClientRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPlatformClosureResource(_sdk).UpdateClientAsync(req, ct);
        }

        public Task DeleteClientAsync(
            AdminPlatformClosureDeleteClientRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPlatformClosureResource(_sdk).DeleteClientAsync(req, ct);
        }

        public Task MockClosureEventAsync(
            AdminPlatformClosureMockClosureEventRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPlatformClosureResource(_sdk).MockClosureEventAsync(req, ct);
        }

        public Task<GdprModels.DtoServicesConfigurationResponse> GetServicesAsync(
            AdminPlatformClosureGetServicesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPlatformClosureResource(_sdk).GetServicesAsync(req, ct);
        }

        public Task<GdprModels.DtoServiceConfigurationUpdateRequest> UpdateServicesAsync(
            AdminPlatformClosureUpdateServicesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPlatformClosureResource(_sdk).UpdateServicesAsync(req, ct);
        }

        public Task ResetServicesAsync(
            AdminPlatformClosureResetServicesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPlatformClosureResource(_sdk).ResetServicesAsync(req, ct);
        }

        public Task<GdprModels.DtoUserPlatformAccountClosureHistoriesResponse> GetHistoryAsync(
            AdminPlatformClosureGetHistoryRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPlatformClosureResource(_sdk).GetHistoryAsync(req, ct);
        }

    }


    public class GdprUserAccessRequestsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal GdprUserAccessRequestsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public GdprUserAccessRequestsAdminAccessor Admin
        {
            get { return new GdprUserAccessRequestsAdminAccessor(_sdk); }
        }

        public Task<GdprModels.ModelsUserPersonalDataResponse> ListAsync(
            UserAccessRequestsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserAccessRequestsResource(_sdk).ListAsync(req, ct);
        }

        public Task<GdprModels.ModelsDataRetrievalResponse> SubmitAsync(
            UserAccessRequestsSubmitRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserAccessRequestsResource(_sdk).SubmitAsync(req, ct);
        }

        public Task CancelAsync(
            UserAccessRequestsCancelRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserAccessRequestsResource(_sdk).CancelAsync(req, ct);
        }

        public Task<GdprModels.ModelsUserDataURL> GenerateDownloadUrlAsync(
            UserAccessRequestsGenerateDownloadUrlRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserAccessRequestsResource(_sdk).GenerateDownloadUrlAsync(req, ct);
        }

        public Task<GdprModels.ModelsDataRetrievalResponse> SubmitHeadlessMyAsync(
            UserAccessRequestsSubmitHeadlessMyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserAccessRequestsResource(_sdk).SubmitHeadlessMyAsync(req, ct);
        }

        public Task<GdprModels.ModelsUserDataURL> GenerateHeadlessDownloadUrlMyAsync(
            UserAccessRequestsGenerateHeadlessDownloadUrlMyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserAccessRequestsResource(_sdk).GenerateHeadlessDownloadUrlMyAsync(req, ct);
        }

        public Task<GdprModels.ModelsUserPersonalDataResponse> ListMyAsync(
            UserAccessRequestsListMyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserAccessRequestsResource(_sdk).ListMyAsync(req, ct);
        }

        public Task<GdprModels.ModelsDataRetrievalResponse> SubmitMyAsync(
            UserAccessRequestsSubmitMyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserAccessRequestsResource(_sdk).SubmitMyAsync(req, ct);
        }

        public Task CancelMyAsync(
            UserAccessRequestsCancelMyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserAccessRequestsResource(_sdk).CancelMyAsync(req, ct);
        }

    }

    public class GdprUserAccessRequestsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal GdprUserAccessRequestsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<GdprModels.ModelsListPersonalDataResponse> ListAllAsync(
            AdminUserAccessRequestsListAllRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserAccessRequestsResource(_sdk).ListAllAsync(req, ct);
        }

        public Task<GdprModels.ModelsUserPersonalDataResponse> ListAsync(
            AdminUserAccessRequestsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserAccessRequestsResource(_sdk).ListAsync(req, ct);
        }

        public Task<GdprModels.ModelsDataRetrievalResponse> SubmitAsync(
            AdminUserAccessRequestsSubmitRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserAccessRequestsResource(_sdk).SubmitAsync(req, ct);
        }

        public Task CancelAsync(
            AdminUserAccessRequestsCancelRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserAccessRequestsResource(_sdk).CancelAsync(req, ct);
        }

        public Task<GdprModels.ModelsUserDataURL> GenerateDownloadUrlAsync(
            AdminUserAccessRequestsGenerateDownloadUrlRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserAccessRequestsResource(_sdk).GenerateDownloadUrlAsync(req, ct);
        }

    }


    public class GdprUserDeletionRequestsS2sAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal GdprUserDeletionRequestsS2sAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public GdprUserDeletionRequestsS2sAdminAccessor Admin
        {
            get { return new GdprUserDeletionRequestsS2sAdminAccessor(_sdk); }
        }

    }

    public class GdprUserDeletionRequestsS2sAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal GdprUserDeletionRequestsS2sAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<GdprModels.DtoListFinishedDataDeletion> ListFinishedAsync(
            AdminUserDeletionRequestsS2sListFinishedRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserDeletionRequestsS2sResource(_sdk).ListFinishedAsync(req, ct);
        }

        public Task<GdprModels.ModelsS2SRequestDeleteResponse> SubmitAsync(
            AdminUserDeletionRequestsS2sSubmitRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserDeletionRequestsS2sResource(_sdk).SubmitAsync(req, ct);
        }

    }


    public class GdprUserAccessRequestsS2sAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal GdprUserAccessRequestsS2sAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public GdprUserAccessRequestsS2sAdminAccessor Admin
        {
            get { return new GdprUserAccessRequestsS2sAdminAccessor(_sdk); }
        }

    }

    public class GdprUserAccessRequestsS2sAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal GdprUserAccessRequestsS2sAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<GdprModels.DtoListFinishedDataRequests> ListFinishedAsync(
            AdminUserAccessRequestsS2sListFinishedRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserAccessRequestsS2sResource(_sdk).ListFinishedAsync(req, ct);
        }

        public Task<GdprModels.DtoS2SDataRequestSummary> GetAsync(
            AdminUserAccessRequestsS2sGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserAccessRequestsS2sResource(_sdk).GetAsync(req, ct);
        }

        public Task<GdprModels.ModelsS2SDataRetrievalResponse> SubmitAsync(
            AdminUserAccessRequestsS2sSubmitRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserAccessRequestsS2sResource(_sdk).SubmitAsync(req, ct);
        }

        public Task<GdprModels.ModelsS2SUserDataURL> GenerateDownloadUrlAsync(
            AdminUserAccessRequestsS2sGenerateDownloadUrlRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserAccessRequestsS2sResource(_sdk).GenerateDownloadUrlAsync(req, ct);
        }

    }


    public static class GdprExtensions
    {
        public static Gdpr Gdpr(this IAccelByteInstance sdk)
        {
            sdk.RegisterService<Gdpr>((s) => new Gdpr(s));
            return sdk.Get<Gdpr>();
        }
    }
}