// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System.Collections.Generic;
using System.Threading.Tasks;
using AccelByte.SDK;
using LegalModels = AccelByte.SDK.Services.Legal.Models;

namespace AccelByte.SDK.Services.Legal
{




    public class Legal : IAccelByteService
    {
        private readonly IAccelByteInstance _sdk;

        // Use the sdk.Legal() extension method to obtain an instance.
        internal Legal(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public LegalAgreementsAccessor Agreements
        {
            get { return new LegalAgreementsAccessor(_sdk); }
        }

        public LegalBasePoliciesAccessor BasePolicies
        {
            get { return new LegalBasePoliciesAccessor(_sdk); }
        }

        public LegalLocalizedVersionsAccessor LocalizedVersions
        {
            get { return new LegalLocalizedVersionsAccessor(_sdk); }
        }

        public LegalVersionsAccessor Versions
        {
            get { return new LegalVersionsAccessor(_sdk); }
        }

        public LegalPoliciesAccessor Policies
        {
            get { return new LegalPoliciesAccessor(_sdk); }
        }

        public LegalEligibilitiesAccessor Eligibilities
        {
            get { return new LegalEligibilitiesAccessor(_sdk); }
        }

        public LegalUtilityAccessor Utility
        {
            get { return new LegalUtilityAccessor(_sdk); }
        }

    }


    public class LegalAgreementsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal LegalAgreementsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public LegalAgreementsAdminAccessor Admin
        {
            get { return new LegalAgreementsAdminAccessor(_sdk); }
        }

        public Task UpdateConsentAsync(
            AgreementsUpdateConsentRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AgreementsResource(_sdk).UpdateConsentAsync(req, ct);
        }

        public Task AcceptAsync(
            AgreementsAcceptRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AgreementsResource(_sdk).AcceptAsync(req, ct);
        }

        public Task<List<LegalModels.RetrieveAcceptedAgreementResponse>> ListMyAcceptedAsync(
            AgreementsListMyAcceptedRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AgreementsResource(_sdk).ListMyAcceptedAsync(req, ct);
        }

        public Task<LegalModels.AcceptAgreementResponse> BulkAcceptAsync(
            AgreementsBulkAcceptRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AgreementsResource(_sdk).BulkAcceptAsync(req, ct);
        }

    }

    public class LegalAgreementsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal LegalAgreementsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task UpdateConsentAsync(
            AdminAgreementsUpdateConsentRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAgreementsResource(_sdk).UpdateConsentAsync(req, ct);
        }

        public Task<List<LegalModels.UserAgreementsResponse>> BulkGetAcceptedAsync(
            AdminAgreementsBulkGetAcceptedRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAgreementsResource(_sdk).BulkGetAcceptedAsync(req, ct);
        }

        public Task<List<LegalModels.RetrieveAcceptedAgreementResponse>> ListAcceptedAsync(
            AdminAgreementsListAcceptedRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAgreementsResource(_sdk).ListAcceptedAsync(req, ct);
        }

        public Task<LegalModels.PagedRetrieveUserAcceptedAgreementResponse> ListUsersByVersionAsync(
            AdminAgreementsListUsersByVersionRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAgreementsResource(_sdk).ListUsersByVersionAsync(req, ct);
        }

        public Task<LegalModels.DownloadExportedAgreementsInCSVResponse> GenerateExportedCsvDownloadUrlAsync(
            AdminAgreementsGenerateExportedCsvDownloadUrlRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAgreementsResource(_sdk).GenerateExportedCsvDownloadUrlAsync(req, ct);
        }

        public Task<LegalModels.InitiateExportAgreementsToCSVResponse> StartCsvExportAsync(
            AdminAgreementsStartCsvExportRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAgreementsResource(_sdk).StartCsvExportAsync(req, ct);
        }

        public Task<LegalModels.AcceptAgreementResponse> BulkAcceptOnBehalfAsync(
            AdminAgreementsBulkAcceptOnBehalfRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAgreementsResource(_sdk).BulkAcceptOnBehalfAsync(req, ct);
        }

    }


    public class LegalBasePoliciesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal LegalBasePoliciesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public LegalBasePoliciesAdminAccessor Admin
        {
            get { return new LegalBasePoliciesAdminAccessor(_sdk); }
        }

    }

    public class LegalBasePoliciesAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal LegalBasePoliciesAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<List<LegalModels.RetrieveBasePolicyResponse>> ListAsync(
            AdminBasePoliciesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminBasePoliciesResource(_sdk).ListAsync(req, ct);
        }

        public Task<LegalModels.CreateBasePolicyResponse> CreateAsync(
            AdminBasePoliciesCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminBasePoliciesResource(_sdk).CreateAsync(req, ct);
        }

        public Task<LegalModels.RetrieveBasePolicyResponse> GetAsync(
            AdminBasePoliciesGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminBasePoliciesResource(_sdk).GetAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminBasePoliciesDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminBasePoliciesResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<LegalModels.UpdateBasePolicyResponse> UpdateAsync(
            AdminBasePoliciesUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminBasePoliciesResource(_sdk).UpdateAsync(req, ct);
        }

        public Task<LegalModels.RetrievePolicyResponse> GetChildAsync(
            AdminBasePoliciesGetChildRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminBasePoliciesResource(_sdk).GetChildAsync(req, ct);
        }

        public Task<List<LegalModels.RetrievePoliciesFromBasePolicyResponse>> ListChildrenAsync(
            AdminBasePoliciesListChildrenRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminBasePoliciesResource(_sdk).ListChildrenAsync(req, ct);
        }

        public Task<LegalModels.CreatePolicyResponse> CreateChildAsync(
            AdminBasePoliciesCreateChildRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminBasePoliciesResource(_sdk).CreateChildAsync(req, ct);
        }

        public Task<List<LegalModels.RetrievePolicyTypeResponse>> ListTypesAsync(
            AdminBasePoliciesListTypesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminBasePoliciesResource(_sdk).ListTypesAsync(req, ct);
        }

    }


    public class LegalLocalizedVersionsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal LegalLocalizedVersionsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public LegalLocalizedVersionsAdminAccessor Admin
        {
            get { return new LegalLocalizedVersionsAdminAccessor(_sdk); }
        }

        public Task<LegalModels.RetrieveLocalizedPolicyVersionPublicResponse> GetGlobalAsync(
            LocalizedVersionsGetGlobalRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new LocalizedVersionsResource(_sdk).GetGlobalAsync(req, ct);
        }

        public Task<LegalModels.RetrieveLocalizedPolicyVersionPublicResponse> GetAsync(
            LocalizedVersionsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new LocalizedVersionsResource(_sdk).GetAsync(req, ct);
        }

    }

    public class LegalLocalizedVersionsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal LegalLocalizedVersionsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task DeleteAsync(
            AdminLocalizedVersionsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminLocalizedVersionsResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<List<LegalModels.RetrieveLocalizedPolicyVersionResponse>> ListAsync(
            AdminLocalizedVersionsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminLocalizedVersionsResource(_sdk).ListAsync(req, ct);
        }

        public Task<LegalModels.CreateLocalizedPolicyVersionResponse> CreateAsync(
            AdminLocalizedVersionsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminLocalizedVersionsResource(_sdk).CreateAsync(req, ct);
        }

        public Task<LegalModels.RetrieveLocalizedPolicyVersionResponse> GetAsync(
            AdminLocalizedVersionsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminLocalizedVersionsResource(_sdk).GetAsync(req, ct);
        }

        public Task<LegalModels.UpdateLocalizedPolicyVersionResponse> UpdateAsync(
            AdminLocalizedVersionsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminLocalizedVersionsResource(_sdk).UpdateAsync(req, ct);
        }

        public Task<LegalModels.UploadLocalizedPolicyVersionAttachmentResponse> GenerateUploadUrlAsync(
            AdminLocalizedVersionsGenerateUploadUrlRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminLocalizedVersionsResource(_sdk).GenerateUploadUrlAsync(req, ct);
        }

        public Task SetDefaultAsync(
            AdminLocalizedVersionsSetDefaultRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminLocalizedVersionsResource(_sdk).SetDefaultAsync(req, ct);
        }

    }


    public class LegalVersionsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal LegalVersionsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public LegalVersionsAdminAccessor Admin
        {
            get { return new LegalVersionsAdminAccessor(_sdk); }
        }

    }

    public class LegalVersionsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal LegalVersionsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task DeleteAsync(
            AdminVersionsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminVersionsResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<LegalModels.UpdatePolicyVersionResponse> UpdateAsync(
            AdminVersionsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminVersionsResource(_sdk).UpdateAsync(req, ct);
        }

        public Task PublishAsync(
            AdminVersionsPublishRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminVersionsResource(_sdk).PublishAsync(req, ct);
        }

        public Task UnpublishAsync(
            AdminVersionsUnpublishRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminVersionsResource(_sdk).UnpublishAsync(req, ct);
        }

        public Task<List<LegalModels.RetrievePolicyVersionResponse>> ListAsync(
            AdminVersionsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminVersionsResource(_sdk).ListAsync(req, ct);
        }

        public Task<LegalModels.CreatePolicyVersionResponse> CreateAsync(
            AdminVersionsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminVersionsResource(_sdk).CreateAsync(req, ct);
        }

    }


    public class LegalPoliciesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal LegalPoliciesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public LegalPoliciesAdminAccessor Admin
        {
            get { return new LegalPoliciesAdminAccessor(_sdk); }
        }

        public Task<List<string>> ListCountriesAsync(
            PoliciesListCountriesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new PoliciesResource(_sdk).ListCountriesAsync(req, ct);
        }

        public Task<List<LegalModels.RetrievePolicyPublicResponse>> ListAllAsync(
            PoliciesListAllRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new PoliciesResource(_sdk).ListAllAsync(req, ct);
        }

        public Task<List<LegalModels.RetrievePolicyPublicResponse>> ListMyCountryAsync(
            PoliciesListMyCountryRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new PoliciesResource(_sdk).ListMyCountryAsync(req, ct);
        }

        [System.Obsolete("Deprecated: use ListAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<List<LegalModels.RetrievePolicyPublicResponse>> ListV1Async(
            PoliciesListV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new PoliciesResource(_sdk).ListV1Async(req, ct);
        }

        public Task<List<LegalModels.RetrieveSimplePolicyPublicResponse>> ListAsync(
            PoliciesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new PoliciesResource(_sdk).ListAsync(req, ct);
        }

    }

    public class LegalPoliciesAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal LegalPoliciesAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task DeleteAsync(
            AdminPoliciesDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPoliciesResource(_sdk).DeleteAsync(req, ct);
        }

        public Task UpdateAsync(
            AdminPoliciesUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPoliciesResource(_sdk).UpdateAsync(req, ct);
        }

        public Task SetDefaultAsync(
            AdminPoliciesSetDefaultRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPoliciesResource(_sdk).SetDefaultAsync(req, ct);
        }

    }


    public class LegalEligibilitiesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal LegalEligibilitiesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public LegalEligibilitiesAdminAccessor Admin
        {
            get { return new LegalEligibilitiesAdminAccessor(_sdk); }
        }

        public Task<List<LegalModels.RetrieveUserEligibilitiesResponse>> ListAsync(
            EligibilitiesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new EligibilitiesResource(_sdk).ListAsync(req, ct);
        }

        public Task<LegalModels.RetrieveUserEligibilitiesIndirectResponse> GetAsync(
            EligibilitiesGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new EligibilitiesResource(_sdk).GetAsync(req, ct);
        }

    }

    public class LegalEligibilitiesAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal LegalEligibilitiesAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<LegalModels.RetrieveUserEligibilitiesIndirectResponse> GetOnBehalfAsync(
            AdminEligibilitiesGetOnBehalfRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminEligibilitiesResource(_sdk).GetOnBehalfAsync(req, ct);
        }

    }


    public class LegalUtilityAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal LegalUtilityAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<LegalModels.LegalReadinessStatusResponse> CheckReadinessAsync(
            UtilityCheckReadinessRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UtilityResource(_sdk).CheckReadinessAsync(req, ct);
        }

    }


    public static class LegalExtensions
    {
        public static Legal Legal(this IAccelByteInstance sdk)
        {
            sdk.RegisterService<Legal>((s) => new Legal(s));
            return sdk.Get<Legal>();
        }
    }
}