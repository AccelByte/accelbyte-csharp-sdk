// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System.Collections.Generic;
using System.Threading.Tasks;
using AccelByte.SDK;
using BasicModels = AccelByte.SDK.Services.Basic.Models;

namespace AccelByte.SDK.Services.Basic
{




    public class Basic : IAccelByteService
    {
        private readonly IAccelByteInstance _sdk;

        // Use the sdk.Basic() extension method to obtain an instance.
        internal Basic(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public BasicNamespacesAccessor Namespaces
        {
            get { return new BasicNamespacesAccessor(_sdk); }
        }

        public BasicConfigAccessor Config
        {
            get { return new BasicConfigAccessor(_sdk); }
        }

        public BasicFilesAccessor Files
        {
            get { return new BasicFilesAccessor(_sdk); }
        }

        public BasicLocaleAccessor Locale
        {
            get { return new BasicLocaleAccessor(_sdk); }
        }

        public BasicProfilesAccessor Profiles
        {
            get { return new BasicProfilesAccessor(_sdk); }
        }

    }


    public class BasicNamespacesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal BasicNamespacesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public BasicNamespacesAdminAccessor Admin
        {
            get { return new BasicNamespacesAdminAccessor(_sdk); }
        }

        public Task<List<BasicModels.NamespaceInfo>> ListAsync(
            NamespacesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new NamespacesResource(_sdk).ListAsync(req, ct);
        }

        public Task<BasicModels.NamespaceSimpleInfo> GetAsync(
            NamespacesGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new NamespacesResource(_sdk).GetAsync(req, ct);
        }

        public Task<BasicModels.NamespacePublisherInfo> ListPublisherAsync(
            NamespacesListPublisherRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new NamespacesResource(_sdk).ListPublisherAsync(req, ct);
        }

    }

    public class BasicNamespacesAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal BasicNamespacesAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<List<BasicModels.NamespaceInfo>> ListAsync(
            AdminNamespacesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNamespacesResource(_sdk).ListAsync(req, ct);
        }

        public Task<BasicModels.NamespaceInfo> CreateAsync(
            AdminNamespacesCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNamespacesResource(_sdk).CreateAsync(req, ct);
        }

        public Task<BasicModels.NamespaceInfo> GetAsync(
            AdminNamespacesGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNamespacesResource(_sdk).GetAsync(req, ct);
        }

        public Task<BasicModels.NamespaceInfo> DeleteAsync(
            AdminNamespacesDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNamespacesResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<BasicModels.NamespaceInfo> UpdateAsync(
            AdminNamespacesUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNamespacesResource(_sdk).UpdateAsync(req, ct);
        }

        public Task<List<BasicModels.NamespaceInfo>> ListChildrenAsync(
            AdminNamespacesListChildrenRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNamespacesResource(_sdk).ListChildrenAsync(req, ct);
        }

        public Task<BasicModels.NamespaceContext> GetContextAsync(
            AdminNamespacesGetContextRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNamespacesResource(_sdk).GetContextAsync(req, ct);
        }

        public Task<List<BasicModels.NamespaceInfo>> ListGamesAsync(
            AdminNamespacesListGamesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNamespacesResource(_sdk).ListGamesAsync(req, ct);
        }

        public Task<BasicModels.NamespacePublisherInfo> ListPublisherAsync(
            AdminNamespacesListPublisherRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNamespacesResource(_sdk).ListPublisherAsync(req, ct);
        }

        public Task<BasicModels.NamespaceInfo> UpdateStatusAsync(
            AdminNamespacesUpdateStatusRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNamespacesResource(_sdk).UpdateStatusAsync(req, ct);
        }

        public Task<BasicModels.NamespaceInfo> UpdateTestingFlagAsync(
            AdminNamespacesUpdateTestingFlagRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNamespacesResource(_sdk).UpdateTestingFlagAsync(req, ct);
        }

    }


    public class BasicConfigAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal BasicConfigAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public BasicConfigAdminAccessor Admin
        {
            get { return new BasicConfigAdminAccessor(_sdk); }
        }

    }

    public class BasicConfigAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal BasicConfigAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<BasicModels.ConfigInfo> CreateAsync(
            AdminConfigCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).CreateAsync(req, ct);
        }

        public Task<BasicModels.ConfigInfo> GetAsync(
            AdminConfigGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).GetAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminConfigDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<BasicModels.ConfigInfo> UpdateAsync(
            AdminConfigUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).UpdateAsync(req, ct);
        }

        public Task<BasicModels.ConfigInfo> GetPublisherAsync(
            AdminConfigGetPublisherRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).GetPublisherAsync(req, ct);
        }

    }


    public class BasicFilesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal BasicFilesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public BasicFilesAdminAccessor Admin
        {
            get { return new BasicFilesAdminAccessor(_sdk); }
        }

        public Task<BasicModels.FileUploadUrlInfo> GenerateUploadUrlAsync(
            FilesGenerateUploadUrlRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new FilesResource(_sdk).GenerateUploadUrlAsync(req, ct);
        }

        public Task<BasicModels.FileUploadUrlInfo> GenerateUserUploadUrlAsync(
            FilesGenerateUserUploadUrlRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new FilesResource(_sdk).GenerateUserUploadUrlAsync(req, ct);
        }

    }

    public class BasicFilesAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal BasicFilesAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<BasicModels.FileUploadUrlInfo> GenerateUploadUrlAsync(
            AdminFilesGenerateUploadUrlRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminFilesResource(_sdk).GenerateUploadUrlAsync(req, ct);
        }

        public Task<BasicModels.FileUploadUrlInfo> GenerateUserUploadUrlAsync(
            AdminFilesGenerateUserUploadUrlRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminFilesResource(_sdk).GenerateUserUploadUrlAsync(req, ct);
        }

    }


    public class BasicLocaleAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal BasicLocaleAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public BasicLocaleAdminAccessor Admin
        {
            get { return new BasicLocaleAdminAccessor(_sdk); }
        }

        public Task<BasicModels.RetrieveTimeResponse> GetTimeAsync(
            LocaleGetTimeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new LocaleResource(_sdk).GetTimeAsync(req, ct);
        }

        public Task<Dictionary<string, object>> ListLanguagesAsync(
            LocaleListLanguagesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new LocaleResource(_sdk).ListLanguagesAsync(req, ct);
        }

        public Task<List<string>> ListTimeZonesAsync(
            LocaleListTimeZonesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new LocaleResource(_sdk).ListTimeZonesAsync(req, ct);
        }

    }

    public class BasicLocaleAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal BasicLocaleAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<List<BasicModels.RetrieveCountryGroupResponse>> ListCountryGroupsAsync(
            AdminLocaleListCountryGroupsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminLocaleResource(_sdk).ListCountryGroupsAsync(req, ct);
        }

        public Task<BasicModels.AddCountryGroupResponse> AddCountryGroupAsync(
            AdminLocaleAddCountryGroupRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminLocaleResource(_sdk).AddCountryGroupAsync(req, ct);
        }

        public Task<BasicModels.CountryGroupObject> UpdateCountryGroupAsync(
            AdminLocaleUpdateCountryGroupRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminLocaleResource(_sdk).UpdateCountryGroupAsync(req, ct);
        }

        public Task DeleteCountryGroupAsync(
            AdminLocaleDeleteCountryGroupRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminLocaleResource(_sdk).DeleteCountryGroupAsync(req, ct);
        }

        public Task<Dictionary<string, string>> ListLanguagesAsync(
            AdminLocaleListLanguagesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminLocaleResource(_sdk).ListLanguagesAsync(req, ct);
        }

        public Task<List<string>> ListTimeZonesAsync(
            AdminLocaleListTimeZonesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminLocaleResource(_sdk).ListTimeZonesAsync(req, ct);
        }

    }


    public class BasicProfilesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal BasicProfilesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public BasicProfilesAdminAccessor Admin
        {
            get { return new BasicProfilesAdminAccessor(_sdk); }
        }

        public Task<List<BasicModels.UserProfilePublicInfo>> BulkGetPublicByUserIdsAsync(
            ProfilesBulkGetPublicByUserIdsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ProfilesResource(_sdk).BulkGetPublicByUserIdsAsync(req, ct);
        }

        public Task<List<BasicModels.UserProfilePublicInfo>> BulkGetPublicAsync(
            ProfilesBulkGetPublicRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ProfilesResource(_sdk).BulkGetPublicAsync(req, ct);
        }

        public Task<BasicModels.UserProfilePublicInfo> GetByPublicIdAsync(
            ProfilesGetByPublicIdRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ProfilesResource(_sdk).GetByPublicIdAsync(req, ct);
        }

        public Task<BasicModels.UserProfilePrivateInfo> GetMyAsync(
            ProfilesGetMyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ProfilesResource(_sdk).GetMyAsync(req, ct);
        }

        public Task<BasicModels.UserProfilePrivateInfo> UpdateMyAsync(
            ProfilesUpdateMyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ProfilesResource(_sdk).UpdateMyAsync(req, ct);
        }

        public Task<BasicModels.UserProfilePrivateInfo> CreateMyAsync(
            ProfilesCreateMyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ProfilesResource(_sdk).CreateMyAsync(req, ct);
        }

        public Task<Dictionary<string, object>> GetMyPrivateCustomAttributesAsync(
            ProfilesGetMyPrivateCustomAttributesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ProfilesResource(_sdk).GetMyPrivateCustomAttributesAsync(req, ct);
        }

        public Task<Dictionary<string, object>> UpdateMyPrivateCustomAttributesAsync(
            ProfilesUpdateMyPrivateCustomAttributesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ProfilesResource(_sdk).UpdateMyPrivateCustomAttributesAsync(req, ct);
        }

        public Task<BasicModels.UserZipCode> GetMyZipCodeAsync(
            ProfilesGetMyZipCodeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ProfilesResource(_sdk).GetMyZipCodeAsync(req, ct);
        }

        public Task<BasicModels.UserZipCode> UpdateMyZipCodeAsync(
            ProfilesUpdateMyZipCodeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ProfilesResource(_sdk).UpdateMyZipCodeAsync(req, ct);
        }

        public Task<BasicModels.UserProfileInfo> GetAsync(
            ProfilesGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ProfilesResource(_sdk).GetAsync(req, ct);
        }

        public Task<BasicModels.UserProfileInfo> UpdateAsync(
            ProfilesUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ProfilesResource(_sdk).UpdateAsync(req, ct);
        }

        public Task<BasicModels.UserProfileInfo> CreateAsync(
            ProfilesCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ProfilesResource(_sdk).CreateAsync(req, ct);
        }

        public Task<Dictionary<string, object>> GetCustomAttributesAsync(
            ProfilesGetCustomAttributesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ProfilesResource(_sdk).GetCustomAttributesAsync(req, ct);
        }

        public Task<Dictionary<string, object>> UpdateCustomAttributesAsync(
            ProfilesUpdateCustomAttributesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ProfilesResource(_sdk).UpdateCustomAttributesAsync(req, ct);
        }

        public Task<BasicModels.UserProfilePublicInfo> GetPublicAsync(
            ProfilesGetPublicRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ProfilesResource(_sdk).GetPublicAsync(req, ct);
        }

        public Task<BasicModels.UserProfileInfo> UpdateStatusAsync(
            ProfilesUpdateStatusRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ProfilesResource(_sdk).UpdateStatusAsync(req, ct);
        }

    }

    public class BasicProfilesAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal BasicProfilesAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<BasicModels.UserProfileInfo> GetByPublicIdAsync(
            AdminProfilesGetByPublicIdRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminProfilesResource(_sdk).GetByPublicIdAsync(req, ct);
        }

        public Task<List<BasicModels.UserProfilePublicInfo>> BulkGetPublicAsync(
            AdminProfilesBulkGetPublicRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminProfilesResource(_sdk).BulkGetPublicAsync(req, ct);
        }

        public Task<BasicModels.UserProfilePrivateInfo> GetAsync(
            AdminProfilesGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminProfilesResource(_sdk).GetAsync(req, ct);
        }

        public Task<BasicModels.UserProfilePrivateInfo> UpdateAsync(
            AdminProfilesUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminProfilesResource(_sdk).UpdateAsync(req, ct);
        }

        public Task<BasicModels.UserProfilePrivateInfo> DeleteAsync(
            AdminProfilesDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminProfilesResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<Dictionary<string, object>> GetCustomAttributesAsync(
            AdminProfilesGetCustomAttributesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminProfilesResource(_sdk).GetCustomAttributesAsync(req, ct);
        }

        public Task<Dictionary<string, object>> UpdateCustomAttributesAsync(
            AdminProfilesUpdateCustomAttributesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminProfilesResource(_sdk).UpdateCustomAttributesAsync(req, ct);
        }

        public Task<Dictionary<string, object>> GetPrivateCustomAttributesAsync(
            AdminProfilesGetPrivateCustomAttributesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminProfilesResource(_sdk).GetPrivateCustomAttributesAsync(req, ct);
        }

        public Task<Dictionary<string, object>> UpdatePrivateCustomAttributesAsync(
            AdminProfilesUpdatePrivateCustomAttributesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminProfilesResource(_sdk).UpdatePrivateCustomAttributesAsync(req, ct);
        }

        public Task<BasicModels.UserProfilePrivateInfo> UpdateStatusAsync(
            AdminProfilesUpdateStatusRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminProfilesResource(_sdk).UpdateStatusAsync(req, ct);
        }

    }


    public static class BasicExtensions
    {
        public static Basic Basic(this IAccelByteInstance sdk)
        {
            sdk.RegisterService<Basic>((s) => new Basic(s));
            return sdk.Get<Basic>();
        }
    }
}