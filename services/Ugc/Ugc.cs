// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System.Collections.Generic;
using System.Threading.Tasks;
using AccelByte.SDK;
using UgcModels = AccelByte.SDK.Services.Ugc.Models;

namespace AccelByte.SDK.Services.Ugc
{




    public class Ugc : IAccelByteService
    {
        private readonly IAccelByteInstance _sdk;

        // Use the sdk.Ugc() extension method to obtain an instance.
        internal Ugc(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public UgcChannelsAccessor Channels
        {
            get { return new UgcChannelsAccessor(_sdk); }
        }

        public UgcContentAccessor Content
        {
            get { return new UgcContentAccessor(_sdk); }
        }

        public UgcGroupsAccessor Groups
        {
            get { return new UgcGroupsAccessor(_sdk); }
        }

        public UgcTagsAccessor Tags
        {
            get { return new UgcTagsAccessor(_sdk); }
        }

        public UgcTypesAccessor Types
        {
            get { return new UgcTypesAccessor(_sdk); }
        }

        public UgcEngagementsAccessor Engagements
        {
            get { return new UgcEngagementsAccessor(_sdk); }
        }

        public UgcCreatorsAccessor Creators
        {
            get { return new UgcCreatorsAccessor(_sdk); }
        }

        public UgcConfigAccessor Config
        {
            get { return new UgcConfigAccessor(_sdk); }
        }

        public UgcStagingContentAccessor StagingContent
        {
            get { return new UgcStagingContentAccessor(_sdk); }
        }

        public UgcStagingAccessor Staging
        {
            get { return new UgcStagingAccessor(_sdk); }
        }

    }


    public class UgcChannelsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal UgcChannelsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public UgcChannelsAdminAccessor Admin
        {
            get { return new UgcChannelsAdminAccessor(_sdk); }
        }

        public Task<UgcModels.ModelsPaginatedGetChannelResponse> ListAsync(
            ChannelsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ChannelsResource(_sdk).ListAsync(req, ct);
        }

        public Task<UgcModels.ModelsChannelResponse> CreateAsync(
            ChannelsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ChannelsResource(_sdk).CreateAsync(req, ct);
        }

        public Task<UgcModels.ModelsChannelResponse> UpdateAsync(
            ChannelsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ChannelsResource(_sdk).UpdateAsync(req, ct);
        }

        public Task DeleteAsync(
            ChannelsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ChannelsResource(_sdk).DeleteAsync(req, ct);
        }

    }

    public class UgcChannelsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal UgcChannelsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<UgcModels.ModelsPaginatedGetChannelResponse> ListAsync(
            AdminChannelsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminChannelsResource(_sdk).ListAsync(req, ct);
        }

        public Task<UgcModels.ModelsChannelResponse> CreateAsync(
            AdminChannelsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminChannelsResource(_sdk).CreateAsync(req, ct);
        }

        public Task<UgcModels.ModelsChannelResponse> UpdateAsync(
            AdminChannelsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminChannelsResource(_sdk).UpdateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminChannelsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminChannelsResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<UgcModels.ModelsPaginatedGetChannelResponse> ListUserAsync(
            AdminChannelsListUserRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminChannelsResource(_sdk).ListUserAsync(req, ct);
        }

        public Task<UgcModels.ModelsChannelResponse> UpdateUserAsync(
            AdminChannelsUpdateUserRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminChannelsResource(_sdk).UpdateUserAsync(req, ct);
        }

        public Task DeleteUserAsync(
            AdminChannelsDeleteUserRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminChannelsResource(_sdk).DeleteUserAsync(req, ct);
        }

    }


    public class UgcContentAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal UgcContentAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public UgcContentAdminAccessor Admin
        {
            get { return new UgcContentAdminAccessor(_sdk); }
        }

        [System.Obsolete("Deprecated: use ListChannelAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<UgcModels.ModelsPaginatedContentDownloadResponseV1> ListChannelV1Async(
            ContentListChannelV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new ContentResource(_sdk).ListChannelV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use ListAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<UgcModels.ModelsPaginatedContentDownloadResponseV1> ListV1Async(
            ContentListV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new ContentResource(_sdk).ListV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use BulkGetAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<List<UgcModels.ModelsContentDownloadResponseV1>> BulkGetV1Async(
            ContentBulkGetV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new ContentResource(_sdk).BulkGetV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use BulkGetByShareCodeAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<List<UgcModels.ModelsContentDownloadResponseV1>> BulkGetByShareCodeV1Async(
            ContentBulkGetByShareCodeV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new ContentResource(_sdk).BulkGetByShareCodeV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use GetByShareCodeAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<UgcModels.ModelsContentDownloadResponseV1> GetByShareCodeV1Async(
            ContentGetByShareCodeV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new ContentResource(_sdk).GetByShareCodeV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use GetAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<UgcModels.ModelsContentDownloadResponseV1> GetV1Async(
            ContentGetV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new ContentResource(_sdk).GetV1Async(req, ct);
        }

        public Task<UgcModels.ModelsGetContentPreviewResponse> GetPreviewAsync(
            ContentGetPreviewRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ContentResource(_sdk).GetPreviewAsync(req, ct);
        }

        public Task<UgcModels.ModelsCreateContentResponseV1> CreateS3Async(
            ContentCreateS3Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new ContentResource(_sdk).CreateS3Async(req, ct);
        }

        [System.Obsolete("Deprecated: use UpdateByShareCodeAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<UgcModels.ModelsCreateContentResponseV1> UpdateByShareCodeV1Async(
            ContentUpdateByShareCodeV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new ContentResource(_sdk).UpdateByShareCodeV1Async(req, ct);
        }

        public Task<UgcModels.ModelsCreateContentResponseV1> UpdateFileAsync(
            ContentUpdateFileRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ContentResource(_sdk).UpdateFileAsync(req, ct);
        }

        [System.Obsolete("Deprecated: use DeleteByShareCodeAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task DeleteByShareCodeV1Async(
            ContentDeleteByShareCodeV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new ContentResource(_sdk).DeleteByShareCodeV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use DeleteAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task DeleteV1Async(
            ContentDeleteV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new ContentResource(_sdk).DeleteV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use UpdateShareCodeAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<UgcModels.ModelsCreateContentResponseV1> UpdateShareCodeV1Async(
            ContentUpdateShareCodeV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new ContentResource(_sdk).UpdateShareCodeV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use GetUserAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<UgcModels.ModelsPaginatedContentDownloadResponseV1> GetUserV1Async(
            ContentGetUserV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new ContentResource(_sdk).GetUserV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use UpdateScreenshotsAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<UgcModels.ModelsUpdateScreenshotResponse> UpdateScreenshotsV1Async(
            ContentUpdateScreenshotsV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new ContentResource(_sdk).UpdateScreenshotsV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use GenerateUploadUrlAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<UgcModels.ModelsCreateScreenshotResponse> GenerateUploadUrlV1Async(
            ContentGenerateUploadUrlV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new ContentResource(_sdk).GenerateUploadUrlV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use DeleteScreenshotAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task DeleteScreenshotV1Async(
            ContentDeleteScreenshotV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new ContentResource(_sdk).DeleteScreenshotV1Async(req, ct);
        }

        public Task<UgcModels.ModelsPaginatedContentDownloadResponse> ListChannelAsync(
            ContentListChannelRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ContentResource(_sdk).ListChannelAsync(req, ct);
        }

        public Task<UgcModels.ModelsPaginatedContentDownloadResponse> ListAsync(
            ContentListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ContentResource(_sdk).ListAsync(req, ct);
        }

        public Task<List<UgcModels.ModelsContentDownloadResponse>> BulkGetAsync(
            ContentBulkGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ContentResource(_sdk).BulkGetAsync(req, ct);
        }

        public Task<List<UgcModels.ModelsContentDownloadResponse>> BulkGetByShareCodeAsync(
            ContentBulkGetByShareCodeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ContentResource(_sdk).BulkGetByShareCodeAsync(req, ct);
        }

        public Task<UgcModels.ModelsContentDownloadResponse> GetByShareCodeAsync(
            ContentGetByShareCodeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ContentResource(_sdk).GetByShareCodeAsync(req, ct);
        }

        public Task<UgcModels.ModelsContentDownloadResponse> GetAsync(
            ContentGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ContentResource(_sdk).GetAsync(req, ct);
        }

        public Task<UgcModels.ModelsCreateContentResponse> CreateAsync(
            ContentCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ContentResource(_sdk).CreateAsync(req, ct);
        }

        public Task<UgcModels.ModelsCreateContentResponse> UpdateByShareCodeAsync(
            ContentUpdateByShareCodeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ContentResource(_sdk).UpdateByShareCodeAsync(req, ct);
        }

        public Task DeleteByShareCodeAsync(
            ContentDeleteByShareCodeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ContentResource(_sdk).DeleteByShareCodeAsync(req, ct);
        }

        public Task DeleteAsync(
            ContentDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ContentResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<UgcModels.ModelsUpdateContentResponse> UpdateAsync(
            ContentUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ContentResource(_sdk).UpdateAsync(req, ct);
        }

        public Task<UgcModels.ModelsUpdateContentResponse> UpdateFileLocationAsync(
            ContentUpdateFileLocationRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ContentResource(_sdk).UpdateFileLocationAsync(req, ct);
        }

        public Task<UgcModels.ModelsCreateContentResponse> UpdateShareCodeAsync(
            ContentUpdateShareCodeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ContentResource(_sdk).UpdateShareCodeAsync(req, ct);
        }

        public Task<UgcModels.ModelsGenerateContentUploadURLResponse> GenerateUploadUrlAsync(
            ContentGenerateUploadUrlRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ContentResource(_sdk).GenerateUploadUrlAsync(req, ct);
        }

        public Task<UgcModels.ModelsPaginatedContentDownloadResponse> GetUserAsync(
            ContentGetUserRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ContentResource(_sdk).GetUserAsync(req, ct);
        }

        public Task<UgcModels.ModelsUpdateScreenshotResponse> UpdateScreenshotsAsync(
            ContentUpdateScreenshotsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ContentResource(_sdk).UpdateScreenshotsAsync(req, ct);
        }

        public Task<UgcModels.ModelsCreateScreenshotResponse> GenerateScreenshotUploadUrlAsync(
            ContentGenerateScreenshotUploadUrlRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ContentResource(_sdk).GenerateScreenshotUploadUrlAsync(req, ct);
        }

        public Task DeleteScreenshotAsync(
            ContentDeleteScreenshotRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ContentResource(_sdk).DeleteScreenshotAsync(req, ct);
        }

    }

    public class UgcContentAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal UgcContentAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<UgcModels.ModelsCreateContentResponseV1> GenerateFileUploadUrlAsync(
            AdminContentGenerateFileUploadUrlRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).GenerateFileUploadUrlAsync(req, ct);
        }

        public Task<UgcModels.ModelsCreateContentResponseV1> UpdateFileAsync(
            AdminContentUpdateFileRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).UpdateFileAsync(req, ct);
        }

        public Task<UgcModels.ModelsPaginatedContentDownloadResponseV1> SearchChannelAsync(
            AdminContentSearchChannelRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).SearchChannelAsync(req, ct);
        }

        [System.Obsolete("Deprecated: use DeleteAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task DeleteV1Async(
            AdminContentDeleteV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).DeleteV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use ListAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<UgcModels.ModelsPaginatedContentDownloadResponseV1> ListV1Async(
            AdminContentListV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).ListV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use BulkGetAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<List<UgcModels.ModelsContentDownloadResponseV1>> BulkGetV1Async(
            AdminContentBulkGetV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).BulkGetV1Async(req, ct);
        }

        public Task<UgcModels.ModelsPaginatedContentDownloadResponseV1> SearchAsync(
            AdminContentSearchRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).SearchAsync(req, ct);
        }

        [System.Obsolete("Deprecated: use BulkGetByShareCodeAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<List<UgcModels.ModelsContentDownloadResponseV1>> BulkGetByShareCodeV1Async(
            AdminContentBulkGetByShareCodeV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).BulkGetByShareCodeV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use GetByShareCodeAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<UgcModels.ModelsContentDownloadResponseV1> GetByShareCodeV1Async(
            AdminContentGetByShareCodeV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).GetByShareCodeV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use GetAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<UgcModels.ModelsContentDownloadResponseV1> GetV1Async(
            AdminContentGetV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).GetV1Async(req, ct);
        }

        public Task<UgcModels.ModelsGetContentPreviewResponse> GetPreviewAsync(
            AdminContentGetPreviewRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).GetPreviewAsync(req, ct);
        }

        [System.Obsolete("Deprecated: use RollbackAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<UgcModels.ModelsContentDownloadResponseV1> RollbackV1Async(
            AdminContentRollbackV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).RollbackV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use UpdateScreenshotsAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<UgcModels.ModelsUpdateScreenshotResponse> UpdateScreenshotsV1Async(
            AdminContentUpdateScreenshotsV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).UpdateScreenshotsV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use GenerateScreenshotUploadUrlAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<UgcModels.ModelsCreateScreenshotResponse> GenerateScreenshotUploadUrlV1Async(
            AdminContentGenerateScreenshotUploadUrlV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).GenerateScreenshotUploadUrlV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use DeleteScreenshotAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task DeleteScreenshotV1Async(
            AdminContentDeleteScreenshotV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).DeleteScreenshotV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use ListVersionsAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<UgcModels.ModelsListContentVersionsResponse> ListVersionsV1Async(
            AdminContentListVersionsV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).ListVersionsV1Async(req, ct);
        }

        public Task<UgcModels.ModelsCreateContentResponseV1> UpdateFileByShareCodeAsync(
            AdminContentUpdateFileByShareCodeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).UpdateFileByShareCodeAsync(req, ct);
        }

        public Task<UgcModels.ModelsCreateContentResponseV1> UpdateFileUserAsync(
            AdminContentUpdateFileUserRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).UpdateFileUserAsync(req, ct);
        }

        [System.Obsolete("Deprecated: use DeleteByShareCodeAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task DeleteByShareCodeV1Async(
            AdminContentDeleteByShareCodeV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).DeleteByShareCodeV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use DeleteUserAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task DeleteUserV1Async(
            AdminContentDeleteUserV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).DeleteUserV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use ListUserAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<UgcModels.ModelsPaginatedContentDownloadResponseV1> ListUserV1Async(
            AdminContentListUserV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).ListUserV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use UpdateVisibilityAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<UgcModels.ModelsCreateContentResponseV1> UpdateVisibilityV1Async(
            AdminContentUpdateVisibilityV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).UpdateVisibilityV1Async(req, ct);
        }

        public Task<UgcModels.ModelsPaginatedContentDownloadResponse> ListChannelAsync(
            AdminContentListChannelRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).ListChannelAsync(req, ct);
        }

        public Task<UgcModels.ModelsCreateContentResponse> CreateAsync(
            AdminContentCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).CreateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminContentDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<UgcModels.ModelsUpdateContentResponse> UpdateAsync(
            AdminContentUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).UpdateAsync(req, ct);
        }

        public Task<UgcModels.ModelsContentDownloadResponse> CopyAsync(
            AdminContentCopyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).CopyAsync(req, ct);
        }

        public Task<UgcModels.ModelsUpdateContentResponse> UpdateFileLocationAsync(
            AdminContentUpdateFileLocationRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).UpdateFileLocationAsync(req, ct);
        }

        public Task<UgcModels.ModelsGenerateContentUploadURLResponse> GenerateUploadUrlAsync(
            AdminContentGenerateUploadUrlRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).GenerateUploadUrlAsync(req, ct);
        }

        public Task<UgcModels.ModelsPaginatedContentDownloadResponse> ListAsync(
            AdminContentListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).ListAsync(req, ct);
        }

        public Task<List<UgcModels.ModelsContentDownloadResponse>> BulkGetAsync(
            AdminContentBulkGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).BulkGetAsync(req, ct);
        }

        public Task<List<UgcModels.ModelsContentDownloadResponse>> BulkGetByShareCodeAsync(
            AdminContentBulkGetByShareCodeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).BulkGetByShareCodeAsync(req, ct);
        }

        public Task<UgcModels.ModelsContentDownloadResponse> GetByShareCodeAsync(
            AdminContentGetByShareCodeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).GetByShareCodeAsync(req, ct);
        }

        public Task<UgcModels.ModelsContentDownloadResponse> GetAsync(
            AdminContentGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).GetAsync(req, ct);
        }

        public Task<UgcModels.ModelsContentDownloadResponseV1> RollbackAsync(
            AdminContentRollbackRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).RollbackAsync(req, ct);
        }

        public Task<UgcModels.ModelsUpdateScreenshotResponse> UpdateScreenshotsAsync(
            AdminContentUpdateScreenshotsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).UpdateScreenshotsAsync(req, ct);
        }

        public Task<UgcModels.ModelsCreateScreenshotResponse> GenerateScreenshotUploadUrlAsync(
            AdminContentGenerateScreenshotUploadUrlRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).GenerateScreenshotUploadUrlAsync(req, ct);
        }

        public Task DeleteScreenshotAsync(
            AdminContentDeleteScreenshotRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).DeleteScreenshotAsync(req, ct);
        }

        public Task<UgcModels.ModelsListContentVersionsResponse> ListVersionsAsync(
            AdminContentListVersionsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).ListVersionsAsync(req, ct);
        }

        public Task<UgcModels.ModelsCreateContentResponse> UpdateByShareCodeAsync(
            AdminContentUpdateByShareCodeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).UpdateByShareCodeAsync(req, ct);
        }

        public Task DeleteByShareCodeAsync(
            AdminContentDeleteByShareCodeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).DeleteByShareCodeAsync(req, ct);
        }

        public Task DeleteUserAsync(
            AdminContentDeleteUserRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).DeleteUserAsync(req, ct);
        }

        public Task<UgcModels.ModelsUpdateContentResponse> UpdateUserAsync(
            AdminContentUpdateUserRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).UpdateUserAsync(req, ct);
        }

        public Task<UgcModels.ModelsUpdateContentResponse> UpdateFileLocationUserAsync(
            AdminContentUpdateFileLocationUserRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).UpdateFileLocationUserAsync(req, ct);
        }

        public Task<UgcModels.ModelsGenerateContentUploadURLResponse> GenerateUserUploadUrlAsync(
            AdminContentGenerateUserUploadUrlRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).GenerateUserUploadUrlAsync(req, ct);
        }

        public Task<UgcModels.ModelsPaginatedContentDownloadResponse> ListUserAsync(
            AdminContentListUserRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).ListUserAsync(req, ct);
        }

        public Task<UgcModels.ModelsCreateContentResponse> UpdateVisibilityAsync(
            AdminContentUpdateVisibilityRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminContentResource(_sdk).UpdateVisibilityAsync(req, ct);
        }

    }


    public class UgcGroupsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal UgcGroupsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public UgcGroupsAdminAccessor Admin
        {
            get { return new UgcGroupsAdminAccessor(_sdk); }
        }

        public Task<UgcModels.ModelsPaginatedGroupResponse> ListAsync(
            GroupsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GroupsResource(_sdk).ListAsync(req, ct);
        }

        public Task<UgcModels.ModelsCreateGroupResponse> CreateAsync(
            GroupsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GroupsResource(_sdk).CreateAsync(req, ct);
        }

        public Task<UgcModels.ModelsCreateGroupResponse> GetAsync(
            GroupsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GroupsResource(_sdk).GetAsync(req, ct);
        }

        public Task<UgcModels.ModelsCreateGroupResponse> UpdateAsync(
            GroupsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GroupsResource(_sdk).UpdateAsync(req, ct);
        }

        public Task DeleteAsync(
            GroupsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GroupsResource(_sdk).DeleteAsync(req, ct);
        }

        [System.Obsolete("Deprecated: use ListContentAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<UgcModels.ModelsPaginatedContentDownloadResponseV1> ListContentV1Async(
            GroupsListContentV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new GroupsResource(_sdk).ListContentV1Async(req, ct);
        }

        public Task<UgcModels.ModelsPaginatedContentDownloadResponse> ListContentAsync(
            GroupsListContentRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GroupsResource(_sdk).ListContentAsync(req, ct);
        }

    }

    public class UgcGroupsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal UgcGroupsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<UgcModels.ModelsPaginatedGroupResponse> ListAsync(
            AdminGroupsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGroupsResource(_sdk).ListAsync(req, ct);
        }

        public Task<UgcModels.ModelsCreateGroupResponse> CreateAsync(
            AdminGroupsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGroupsResource(_sdk).CreateAsync(req, ct);
        }

        public Task<UgcModels.ModelsCreateGroupResponse> GetAsync(
            AdminGroupsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGroupsResource(_sdk).GetAsync(req, ct);
        }

        public Task<UgcModels.ModelsCreateGroupResponse> UpdateAsync(
            AdminGroupsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGroupsResource(_sdk).UpdateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminGroupsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGroupsResource(_sdk).DeleteAsync(req, ct);
        }

        [System.Obsolete("Deprecated: use ListContentAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<UgcModels.ModelsPaginatedContentDownloadResponseV1> ListContentV1Async(
            AdminGroupsListContentV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGroupsResource(_sdk).ListContentV1Async(req, ct);
        }

        public Task<UgcModels.ModelsPaginatedGroupResponse> ListUserAsync(
            AdminGroupsListUserRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGroupsResource(_sdk).ListUserAsync(req, ct);
        }

        public Task<UgcModels.ModelsCreateGroupResponse> GetUserAsync(
            AdminGroupsGetUserRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGroupsResource(_sdk).GetUserAsync(req, ct);
        }

        public Task<UgcModels.ModelsCreateGroupResponse> UpdateUserAsync(
            AdminGroupsUpdateUserRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGroupsResource(_sdk).UpdateUserAsync(req, ct);
        }

        public Task DeleteUserAsync(
            AdminGroupsDeleteUserRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGroupsResource(_sdk).DeleteUserAsync(req, ct);
        }

        public Task<UgcModels.ModelsPaginatedContentDownloadResponseV1> ListContentsUserAsync(
            AdminGroupsListContentsUserRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGroupsResource(_sdk).ListContentsUserAsync(req, ct);
        }

        public Task<UgcModels.ModelsPaginatedContentDownloadResponse> ListContentAsync(
            AdminGroupsListContentRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGroupsResource(_sdk).ListContentAsync(req, ct);
        }

        public Task<UgcModels.ModelsPaginatedContentDownloadResponse> ListContentUserAsync(
            AdminGroupsListContentUserRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGroupsResource(_sdk).ListContentUserAsync(req, ct);
        }

    }


    public class UgcTagsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal UgcTagsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public UgcTagsAdminAccessor Admin
        {
            get { return new UgcTagsAdminAccessor(_sdk); }
        }

        public Task<UgcModels.ModelsPaginatedGetTagResponse> ListAsync(
            TagsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new TagsResource(_sdk).ListAsync(req, ct);
        }

    }

    public class UgcTagsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal UgcTagsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<UgcModels.ModelsPaginatedGetTagResponse> ListAsync(
            AdminTagsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTagsResource(_sdk).ListAsync(req, ct);
        }

        public Task<UgcModels.ModelsCreateTagResponse> CreateAsync(
            AdminTagsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTagsResource(_sdk).CreateAsync(req, ct);
        }

        public Task<UgcModels.ModelsCreateTagResponse> UpdateAsync(
            AdminTagsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTagsResource(_sdk).UpdateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminTagsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTagsResource(_sdk).DeleteAsync(req, ct);
        }

    }


    public class UgcTypesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal UgcTypesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public UgcTypesAdminAccessor Admin
        {
            get { return new UgcTypesAdminAccessor(_sdk); }
        }

        public Task<UgcModels.ModelsPaginatedGetTypeResponse> ListAsync(
            TypesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new TypesResource(_sdk).ListAsync(req, ct);
        }

    }

    public class UgcTypesAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal UgcTypesAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<UgcModels.ModelsPaginatedGetTypeResponse> ListAsync(
            AdminTypesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTypesResource(_sdk).ListAsync(req, ct);
        }

        public Task<UgcModels.ModelsCreateTypeResponse> CreateAsync(
            AdminTypesCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTypesResource(_sdk).CreateAsync(req, ct);
        }

        public Task<UgcModels.ModelsCreateTypeResponse> UpdateAsync(
            AdminTypesUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTypesResource(_sdk).UpdateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminTypesDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTypesResource(_sdk).DeleteAsync(req, ct);
        }

    }


    public class UgcEngagementsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal UgcEngagementsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<UgcModels.ModelsPaginatedContentDownloadResponseV1> ListContentFollowedAsync(
            EngagementsListContentFollowedRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new EngagementsResource(_sdk).ListContentFollowedAsync(req, ct);
        }

        public Task<UgcModels.ModelsPaginatedContentDownloadResponseV1> ListLikedAsync(
            EngagementsListLikedRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new EngagementsResource(_sdk).ListLikedAsync(req, ct);
        }

        [System.Obsolete("Deprecated: use SetDownloadCountAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<UgcModels.ModelsAddDownloadCountResponse> SetDownloadCountV1Async(
            EngagementsSetDownloadCountV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new EngagementsResource(_sdk).SetDownloadCountV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use LikeAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<UgcModels.ModelsContentLikeResponse> LikeV1Async(
            EngagementsLikeV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new EngagementsResource(_sdk).LikeV1Async(req, ct);
        }

        public Task<UgcModels.ModelsPaginatedCreatorOverviewResponse> ListCreatorsFollowedAsync(
            EngagementsListCreatorsFollowedRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new EngagementsResource(_sdk).ListCreatorsFollowedAsync(req, ct);
        }

        public Task<UgcModels.ModelsUserFollowResponse> FollowAsync(
            EngagementsFollowRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new EngagementsResource(_sdk).FollowAsync(req, ct);
        }

        public Task<UgcModels.ModelsPaginatedCreatorOverviewResponse> ListFollowersAsync(
            EngagementsListFollowersRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new EngagementsResource(_sdk).ListFollowersAsync(req, ct);
        }

        public Task<UgcModels.ModelsPaginatedCreatorOverviewResponse> ListFollowedAsync(
            EngagementsListFollowedRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new EngagementsResource(_sdk).ListFollowedAsync(req, ct);
        }

        public Task<UgcModels.ModelsAddDownloadCountResponse> SetDownloadCountAsync(
            EngagementsSetDownloadCountRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new EngagementsResource(_sdk).SetDownloadCountAsync(req, ct);
        }

        public Task<UgcModels.ModelsPaginatedContentDownloaderResponse> ListDownloadersAsync(
            EngagementsListDownloadersRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new EngagementsResource(_sdk).ListDownloadersAsync(req, ct);
        }

        public Task<UgcModels.ModelsPaginatedContentLikersResponse> ListLikersAsync(
            EngagementsListLikersRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new EngagementsResource(_sdk).ListLikersAsync(req, ct);
        }

        public Task<UgcModels.ModelsContentLikeResponse> LikeAsync(
            EngagementsLikeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new EngagementsResource(_sdk).LikeAsync(req, ct);
        }

    }


    public class UgcCreatorsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal UgcCreatorsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<UgcModels.ModelsPaginatedCreatorOverviewResponse> SearchAsync(
            CreatorsSearchRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new CreatorsResource(_sdk).SearchAsync(req, ct);
        }

        public Task<UgcModels.ModelsCreatorResponse> GetAsync(
            CreatorsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new CreatorsResource(_sdk).GetAsync(req, ct);
        }

    }


    public class UgcConfigAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal UgcConfigAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public UgcConfigAdminAccessor Admin
        {
            get { return new UgcConfigAdminAccessor(_sdk); }
        }

    }

    public class UgcConfigAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal UgcConfigAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<UgcModels.ModelsPaginatedGetConfigsResponse> ListAsync(
            AdminConfigListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).ListAsync(req, ct);
        }

        public Task UpdateAsync(
            AdminConfigUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).UpdateAsync(req, ct);
        }

    }


    public class UgcStagingContentAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal UgcStagingContentAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public UgcStagingContentAdminAccessor Admin
        {
            get { return new UgcStagingContentAdminAccessor(_sdk); }
        }

    }

    public class UgcStagingContentAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal UgcStagingContentAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<UgcModels.ModelsPaginatedListStagingContentResponse> ListAsync(
            AdminStagingContentListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStagingContentResource(_sdk).ListAsync(req, ct);
        }

        public Task<UgcModels.ModelsStagingContentResponse> GetAsync(
            AdminStagingContentGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStagingContentResource(_sdk).GetAsync(req, ct);
        }

        public Task<UgcModels.ModelsStagingContentResponse> ApproveAsync(
            AdminStagingContentApproveRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStagingContentResource(_sdk).ApproveAsync(req, ct);
        }

        public Task<UgcModels.ModelsPaginatedListStagingContentResponse> ListUserAsync(
            AdminStagingContentListUserRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStagingContentResource(_sdk).ListUserAsync(req, ct);
        }

    }


    public class UgcStagingAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal UgcStagingAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<UgcModels.ModelsPaginatedListStagingContentResponse> ListAsync(
            StagingListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new StagingResource(_sdk).ListAsync(req, ct);
        }

        public Task<UgcModels.ModelsStagingContentResponse> GetAsync(
            StagingGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new StagingResource(_sdk).GetAsync(req, ct);
        }

        public Task<UgcModels.ModelsStagingContentResponse> UpdateAsync(
            StagingUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new StagingResource(_sdk).UpdateAsync(req, ct);
        }

        public Task DeleteAsync(
            StagingDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new StagingResource(_sdk).DeleteAsync(req, ct);
        }

    }


    public static class UgcExtensions
    {
        public static Ugc Ugc(this IAccelByteInstance sdk)
        {
            sdk.RegisterService<Ugc>((s) => new Ugc(s));
            return sdk.Get<Ugc>();
        }
    }
}