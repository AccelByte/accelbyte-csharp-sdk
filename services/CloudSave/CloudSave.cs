// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System.Collections.Generic;
using System.Threading.Tasks;
using AccelByte.SDK;
using CloudSaveModels = AccelByte.SDK.Services.CloudSave.Models;

namespace AccelByte.SDK.Services.CloudSave
{




    public class CloudSave : IAccelByteService
    {
        private readonly IAccelByteInstance _sdk;

        // Use the sdk.CloudSave() extension method to obtain an instance.
        internal CloudSave(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public CloudSaveGameRecordsProtectedAccessor GameRecordsProtected
        {
            get { return new CloudSaveGameRecordsProtectedAccessor(_sdk); }
        }

        public CloudSaveGameFilesAccessor GameFiles
        {
            get { return new CloudSaveGameFilesAccessor(_sdk); }
        }

        public CloudSaveGameRecordsAccessor GameRecords
        {
            get { return new CloudSaveGameRecordsAccessor(_sdk); }
        }

        public CloudSavePluginConfigAccessor PluginConfig
        {
            get { return new CloudSavePluginConfigAccessor(_sdk); }
        }

        public CloudSaveTagsAccessor Tags
        {
            get { return new CloudSaveTagsAccessor(_sdk); }
        }

        public CloudSaveUserRecordsProtectedAccessor UserRecordsProtected
        {
            get { return new CloudSaveUserRecordsProtectedAccessor(_sdk); }
        }

        public CloudSaveUserRecordsAccessor UserRecords
        {
            get { return new CloudSaveUserRecordsAccessor(_sdk); }
        }

        public CloudSaveUserFilesAccessor UserFiles
        {
            get { return new CloudSaveUserFilesAccessor(_sdk); }
        }

    }


    public class CloudSaveGameRecordsProtectedAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CloudSaveGameRecordsProtectedAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public CloudSaveGameRecordsProtectedAdminAccessor Admin
        {
            get { return new CloudSaveGameRecordsProtectedAdminAccessor(_sdk); }
        }

    }

    public class CloudSaveGameRecordsProtectedAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CloudSaveGameRecordsProtectedAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<CloudSaveModels.ModelsListAdminGameRecordKeysResponse> ListAsync(
            AdminGameRecordsProtectedListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGameRecordsProtectedResource(_sdk).ListAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsBulkGetAdminGameRecordResponse> BulkGetAsync(
            AdminGameRecordsProtectedBulkGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGameRecordsProtectedResource(_sdk).BulkGetAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsAdminGameRecordResponse> GetAsync(
            AdminGameRecordsProtectedGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGameRecordsProtectedResource(_sdk).GetAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsAdminGameRecordResponse> UpdateAsync(
            AdminGameRecordsProtectedUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGameRecordsProtectedResource(_sdk).UpdateAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsAdminGameRecordResponse> CreateAsync(
            AdminGameRecordsProtectedCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGameRecordsProtectedResource(_sdk).CreateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminGameRecordsProtectedDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGameRecordsProtectedResource(_sdk).DeleteAsync(req, ct);
        }

        public Task DeleteTtlAsync(
            AdminGameRecordsProtectedDeleteTtlRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGameRecordsProtectedResource(_sdk).DeleteTtlAsync(req, ct);
        }

        public Task UpdateConcurrentAsync(
            AdminGameRecordsProtectedUpdateConcurrentRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGameRecordsProtectedResource(_sdk).UpdateConcurrentAsync(req, ct);
        }

    }


    public class CloudSaveGameFilesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CloudSaveGameFilesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public CloudSaveGameFilesAdminAccessor Admin
        {
            get { return new CloudSaveGameFilesAdminAccessor(_sdk); }
        }

        public Task<CloudSaveModels.ModelsListGameBinaryRecordsResponse> ListAsync(
            GameFilesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GameFilesResource(_sdk).ListAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsUploadBinaryRecordResponse> CreateAsync(
            GameFilesCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GameFilesResource(_sdk).CreateAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsBulkGetGameBinaryRecordResponse> BulkGetAsync(
            GameFilesBulkGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GameFilesResource(_sdk).BulkGetAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsGameBinaryRecordResponse> GetAsync(
            GameFilesGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GameFilesResource(_sdk).GetAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsGameBinaryRecordResponse> UpdateAsync(
            GameFilesUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GameFilesResource(_sdk).UpdateAsync(req, ct);
        }

        public Task DeleteAsync(
            GameFilesDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GameFilesResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsUploadBinaryRecordResponse> GenerateUploadUrlAsync(
            GameFilesGenerateUploadUrlRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GameFilesResource(_sdk).GenerateUploadUrlAsync(req, ct);
        }

    }

    public class CloudSaveGameFilesAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CloudSaveGameFilesAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<CloudSaveModels.ModelsListGameBinaryRecordsAdminResponse> ListAsync(
            AdminGameFilesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGameFilesResource(_sdk).ListAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsUploadBinaryRecordResponse> CreateAsync(
            AdminGameFilesCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGameFilesResource(_sdk).CreateAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsGameBinaryRecordAdminResponse> GetAsync(
            AdminGameFilesGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGameFilesResource(_sdk).GetAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsGameBinaryRecordAdminResponse> UpdateAsync(
            AdminGameFilesUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGameFilesResource(_sdk).UpdateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminGameFilesDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGameFilesResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsGameBinaryRecordAdminResponse> UpdateMetadataAsync(
            AdminGameFilesUpdateMetadataRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGameFilesResource(_sdk).UpdateMetadataAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsUploadBinaryRecordResponse> GenerateUploadUrlAsync(
            AdminGameFilesGenerateUploadUrlRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGameFilesResource(_sdk).GenerateUploadUrlAsync(req, ct);
        }

        public Task DeleteTtlAsync(
            AdminGameFilesDeleteTtlRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGameFilesResource(_sdk).DeleteTtlAsync(req, ct);
        }

    }


    public class CloudSaveGameRecordsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CloudSaveGameRecordsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public CloudSaveGameRecordsAdminAccessor Admin
        {
            get { return new CloudSaveGameRecordsAdminAccessor(_sdk); }
        }

        public Task UpdateConcurrentAsync(
            GameRecordsUpdateConcurrentRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GameRecordsResource(_sdk).UpdateConcurrentAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsBulkGetGameRecordResponse> BulkGetAsync(
            GameRecordsBulkGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GameRecordsResource(_sdk).BulkGetAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsGameRecordResponse> GetAsync(
            GameRecordsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GameRecordsResource(_sdk).GetAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsGameRecordResponse> UpdateAsync(
            GameRecordsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GameRecordsResource(_sdk).UpdateAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsGameRecordResponse> CreateAsync(
            GameRecordsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GameRecordsResource(_sdk).CreateAsync(req, ct);
        }

        public Task DeleteAsync(
            GameRecordsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GameRecordsResource(_sdk).DeleteAsync(req, ct);
        }

    }

    public class CloudSaveGameRecordsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CloudSaveGameRecordsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task UpdateConcurrentAsync(
            AdminGameRecordsUpdateConcurrentRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGameRecordsResource(_sdk).UpdateConcurrentAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsListGameRecordKeysResponse> ListAsync(
            AdminGameRecordsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGameRecordsResource(_sdk).ListAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsGameRecordAdminResponse> GetAsync(
            AdminGameRecordsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGameRecordsResource(_sdk).GetAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsGameRecordAdminResponse> UpdateAsync(
            AdminGameRecordsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGameRecordsResource(_sdk).UpdateAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsGameRecordAdminResponse> CreateAsync(
            AdminGameRecordsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGameRecordsResource(_sdk).CreateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminGameRecordsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGameRecordsResource(_sdk).DeleteAsync(req, ct);
        }

        public Task DeleteTtlAsync(
            AdminGameRecordsDeleteTtlRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGameRecordsResource(_sdk).DeleteTtlAsync(req, ct);
        }

    }


    public class CloudSavePluginConfigAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CloudSavePluginConfigAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public CloudSavePluginConfigAdminAccessor Admin
        {
            get { return new CloudSavePluginConfigAdminAccessor(_sdk); }
        }

    }

    public class CloudSavePluginConfigAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CloudSavePluginConfigAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<CloudSaveModels.ModelsPluginResponse> GetAsync(
            AdminPluginConfigGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPluginConfigResource(_sdk).GetAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsPluginResponse> CreateAsync(
            AdminPluginConfigCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPluginConfigResource(_sdk).CreateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminPluginConfigDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPluginConfigResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsPluginResponse> UpdateAsync(
            AdminPluginConfigUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPluginConfigResource(_sdk).UpdateAsync(req, ct);
        }

    }


    public class CloudSaveTagsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CloudSaveTagsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public CloudSaveTagsAdminAccessor Admin
        {
            get { return new CloudSaveTagsAdminAccessor(_sdk); }
        }

        public Task<CloudSaveModels.ModelsListTagsResponse> ListAsync(
            TagsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new TagsResource(_sdk).ListAsync(req, ct);
        }

    }

    public class CloudSaveTagsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CloudSaveTagsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<CloudSaveModels.ModelsListTagsResponse> ListAsync(
            AdminTagsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTagsResource(_sdk).ListAsync(req, ct);
        }

        public Task CreateAsync(
            AdminTagsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTagsResource(_sdk).CreateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminTagsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTagsResource(_sdk).DeleteAsync(req, ct);
        }

    }


    public class CloudSaveUserRecordsProtectedAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CloudSaveUserRecordsProtectedAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public CloudSaveUserRecordsProtectedAdminAccessor Admin
        {
            get { return new CloudSaveUserRecordsProtectedAdminAccessor(_sdk); }
        }

    }

    public class CloudSaveUserRecordsProtectedAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CloudSaveUserRecordsProtectedAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<CloudSaveModels.ModelsBulkGetAdminPlayerRecordResponse> BulkGetByKeyAsync(
            AdminUserRecordsProtectedBulkGetByKeyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserRecordsProtectedResource(_sdk).BulkGetByKeyAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsListAdminPlayerRecordKeysResponse> ListAsync(
            AdminUserRecordsProtectedListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserRecordsProtectedResource(_sdk).ListAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsBulkGetAdminPlayerRecordResponse> BulkGetAsync(
            AdminUserRecordsProtectedBulkGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserRecordsProtectedResource(_sdk).BulkGetAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsAdminPlayerRecordResponse> GetAsync(
            AdminUserRecordsProtectedGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserRecordsProtectedResource(_sdk).GetAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsAdminPlayerRecordResponse> UpdateAsync(
            AdminUserRecordsProtectedUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserRecordsProtectedResource(_sdk).UpdateAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsAdminPlayerRecordResponse> CreateAsync(
            AdminUserRecordsProtectedCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserRecordsProtectedResource(_sdk).CreateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminUserRecordsProtectedDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserRecordsProtectedResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsPlayerRecordConcurrentUpdateResponse> UpdateConcurrentAsync(
            AdminUserRecordsProtectedUpdateConcurrentRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserRecordsProtectedResource(_sdk).UpdateConcurrentAsync(req, ct);
        }

    }


    public class CloudSaveUserRecordsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CloudSaveUserRecordsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public CloudSaveUserRecordsAdminAccessor Admin
        {
            get { return new CloudSaveUserRecordsAdminAccessor(_sdk); }
        }

        public Task<CloudSaveModels.ModelsBulkGetPlayerRecordResponse> BulkGetPublicByKeyAsync(
            UserRecordsBulkGetPublicByKeyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserRecordsResource(_sdk).BulkGetPublicByKeyAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsListPlayerRecordKeysResponse> ListMyAsync(
            UserRecordsListMyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserRecordsResource(_sdk).ListMyAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsBulkGetPlayerRecordResponse> BulkGetMyAsync(
            UserRecordsBulkGetMyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserRecordsResource(_sdk).BulkGetMyAsync(req, ct);
        }

        public Task DeletePublicAsync(
            UserRecordsDeletePublicRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserRecordsResource(_sdk).DeletePublicAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsPlayerRecordConcurrentUpdateResponse> UpdateConcurrentAsync(
            UserRecordsUpdateConcurrentRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserRecordsResource(_sdk).UpdateConcurrentAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsPlayerRecordConcurrentUpdateResponse> UpdateConcurrentPublicAsync(
            UserRecordsUpdateConcurrentPublicRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserRecordsResource(_sdk).UpdateConcurrentPublicAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsListPlayerRecordKeysResponse> ListPublicAsync(
            UserRecordsListPublicRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserRecordsResource(_sdk).ListPublicAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsBulkGetPlayerRecordResponse> BulkGetPublicAsync(
            UserRecordsBulkGetPublicRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserRecordsResource(_sdk).BulkGetPublicAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsPlayerRecordResponse> GetAsync(
            UserRecordsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserRecordsResource(_sdk).GetAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsPlayerRecordResponse> UpdateAsync(
            UserRecordsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserRecordsResource(_sdk).UpdateAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsPlayerRecordResponse> CreateAsync(
            UserRecordsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserRecordsResource(_sdk).CreateAsync(req, ct);
        }

        public Task DeleteAsync(
            UserRecordsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserRecordsResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsPlayerRecordResponse> GetPublicAsync(
            UserRecordsGetPublicRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserRecordsResource(_sdk).GetPublicAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsPlayerRecordResponse> UpdatePublicAsync(
            UserRecordsUpdatePublicRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserRecordsResource(_sdk).UpdatePublicAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsPlayerRecordResponse> CreatePublicAsync(
            UserRecordsCreatePublicRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserRecordsResource(_sdk).CreatePublicAsync(req, ct);
        }

    }

    public class CloudSaveUserRecordsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CloudSaveUserRecordsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<CloudSaveModels.ModelsBulkGetPlayerRecordSizeResponse> BulkGetSizeAsync(
            AdminUserRecordsBulkGetSizeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserRecordsResource(_sdk).BulkGetSizeAsync(req, ct);
        }

        public Task<List<CloudSaveModels.ModelsBulkUpdatePlayerRecordByKeyResponse>> BulkUpdateByKeyAsync(
            AdminUserRecordsBulkUpdateByKeyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserRecordsResource(_sdk).BulkUpdateByKeyAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsBulkGetPlayerRecordResponse> BulkGetByKeyAsync(
            AdminUserRecordsBulkGetByKeyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserRecordsResource(_sdk).BulkGetByKeyAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsPlayerRecordConcurrentUpdateResponse> UpdateConcurrentAsync(
            AdminUserRecordsUpdateConcurrentRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserRecordsResource(_sdk).UpdateConcurrentAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsPlayerRecordConcurrentUpdateResponse> UpdateConcurrentPublicAsync(
            AdminUserRecordsUpdateConcurrentPublicRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserRecordsResource(_sdk).UpdateConcurrentPublicAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsListPlayerRecordKeysResponse> ListByUserIdAsync(
            AdminUserRecordsListByUserIdRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserRecordsResource(_sdk).ListByUserIdAsync(req, ct);
        }

        public Task<List<CloudSaveModels.ModelsBulkUpdatePlayerRecordResponse>> BulkUpdateAsync(
            AdminUserRecordsBulkUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserRecordsResource(_sdk).BulkUpdateAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsBulkGetAdminPlayerRecordResponse> BulkGetAsync(
            AdminUserRecordsBulkGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserRecordsResource(_sdk).BulkGetAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsPlayerRecordResponse> GetAsync(
            AdminUserRecordsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserRecordsResource(_sdk).GetAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsPlayerRecordResponse> UpdateAsync(
            AdminUserRecordsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserRecordsResource(_sdk).UpdateAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsPlayerRecordResponse> CreateAsync(
            AdminUserRecordsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserRecordsResource(_sdk).CreateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminUserRecordsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserRecordsResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsPlayerRecordResponse> GetPublicAsync(
            AdminUserRecordsGetPublicRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserRecordsResource(_sdk).GetPublicAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsPlayerRecordResponse> UpdatePublicAsync(
            AdminUserRecordsUpdatePublicRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserRecordsResource(_sdk).UpdatePublicAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsPlayerRecordResponse> CreatePublicAsync(
            AdminUserRecordsCreatePublicRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserRecordsResource(_sdk).CreatePublicAsync(req, ct);
        }

        public Task DeletePublicAsync(
            AdminUserRecordsDeletePublicRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserRecordsResource(_sdk).DeletePublicAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsPlayerRecordSizeResponse> GetSizeAsync(
            AdminUserRecordsGetSizeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserRecordsResource(_sdk).GetSizeAsync(req, ct);
        }

    }


    public class CloudSaveUserFilesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CloudSaveUserFilesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public CloudSaveUserFilesAdminAccessor Admin
        {
            get { return new CloudSaveUserFilesAdminAccessor(_sdk); }
        }

        public Task<CloudSaveModels.ModelsBulkGetPlayerBinaryRecordResponse> BulkGetPublicByKeyAsync(
            UserFilesBulkGetPublicByKeyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserFilesResource(_sdk).BulkGetPublicByKeyAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsListPlayerBinaryRecordsResponse> ListAsync(
            UserFilesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserFilesResource(_sdk).ListAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsBulkGetPlayerBinaryRecordResponse> BulkGetMyAsync(
            UserFilesBulkGetMyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserFilesResource(_sdk).BulkGetMyAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsUploadBinaryRecordResponse> CreateAsync(
            UserFilesCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserFilesResource(_sdk).CreateAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsListPlayerBinaryRecordsResponse> ListPublicAsync(
            UserFilesListPublicRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserFilesResource(_sdk).ListPublicAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsBulkGetPlayerBinaryRecordResponse> BulkGetPublicAsync(
            UserFilesBulkGetPublicRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserFilesResource(_sdk).BulkGetPublicAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsPlayerBinaryRecordResponse> GetAsync(
            UserFilesGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserFilesResource(_sdk).GetAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsPlayerBinaryRecordResponse> UpdateAsync(
            UserFilesUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserFilesResource(_sdk).UpdateAsync(req, ct);
        }

        public Task DeleteAsync(
            UserFilesDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserFilesResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsPlayerBinaryRecordResponse> UpdateMetadataAsync(
            UserFilesUpdateMetadataRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserFilesResource(_sdk).UpdateMetadataAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsUploadBinaryRecordResponse> GenerateUploadUrlAsync(
            UserFilesGenerateUploadUrlRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserFilesResource(_sdk).GenerateUploadUrlAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsPlayerBinaryRecordResponse> GetPublicAsync(
            UserFilesGetPublicRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserFilesResource(_sdk).GetPublicAsync(req, ct);
        }

    }

    public class CloudSaveUserFilesAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CloudSaveUserFilesAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<CloudSaveModels.ModelsListPlayerBinaryRecordsResponse> ListAsync(
            AdminUserFilesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserFilesResource(_sdk).ListAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsUploadBinaryRecordResponse> CreateAsync(
            AdminUserFilesCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserFilesResource(_sdk).CreateAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsPlayerBinaryRecordResponse> GetAsync(
            AdminUserFilesGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserFilesResource(_sdk).GetAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsPlayerBinaryRecordResponse> UpdateAsync(
            AdminUserFilesUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserFilesResource(_sdk).UpdateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminUserFilesDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserFilesResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsPlayerBinaryRecordResponse> UpdateMetadataAsync(
            AdminUserFilesUpdateMetadataRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserFilesResource(_sdk).UpdateMetadataAsync(req, ct);
        }

        public Task<CloudSaveModels.ModelsUploadBinaryRecordResponse> GenerateUploadUrlAsync(
            AdminUserFilesGenerateUploadUrlRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserFilesResource(_sdk).GenerateUploadUrlAsync(req, ct);
        }

    }


    public static class CloudSaveExtensions
    {
        public static CloudSave CloudSave(this IAccelByteInstance sdk)
        {
            sdk.RegisterService<CloudSave>((s) => new CloudSave(s));
            return sdk.Get<CloudSave>();
        }
    }
}