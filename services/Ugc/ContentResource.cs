// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using AccelByte.SDK;
using UgcModels = AccelByte.SDK.Services.Ugc.Models;

namespace AccelByte.SDK.Services.Ugc
{




    // ContentListChannelV1Request — Searches contents within a channel
    // GET /ugc/v1/public/namespaces/{namespace}/channels/{channelId}/contents
    public class ContentListChannelV1Request
    {
        // Required
        public string ChannelId { get; }

        // Optional
        public string Namespace { get; set; }
        public string Creator { get; set; }
        public string Ishidden { get; set; }
        public string Isofficial { get; set; }
        public long? Limit { get; set; }
        public string Name { get; set; }
        public long? Offset { get; set; }
        public string Orderby { get; set; }
        public string Sortby { get; set; }
        public string Subtype { get; set; }
        public List<string> Tags { get; set; }
        public string Type { get; set; }
        public string UserId { get; set; }

        public ContentListChannelV1Request(string channelId)
        {
            ChannelId = channelId;
        }
    }

    // ContentListV1Request — Searches contents in a namespace
    // GET /ugc/v1/public/namespaces/{namespace}/contents
    public class ContentListV1Request
    {
        // Optional
        public string Namespace { get; set; }
        public string Creator { get; set; }
        public string Ishidden { get; set; }
        public string Isofficial { get; set; }
        public long? Limit { get; set; }
        public string Name { get; set; }
        public long? Offset { get; set; }
        public string Orderby { get; set; }
        public string Sortby { get; set; }
        public string Subtype { get; set; }
        public List<string> Tags { get; set; }
        public string Type { get; set; }
        public string UserId { get; set; }

        public ContentListV1Request()
        {
        }
    }

    // ContentBulkGetV1Request — Retrieves content entries by ID
    // POST /ugc/v1/public/namespaces/{namespace}/contents/bulk
    public class ContentBulkGetV1Request
    {
        // Required
        public UgcModels.ModelsPublicGetContentBulkRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public ContentBulkGetV1Request(UgcModels.ModelsPublicGetContentBulkRequest body)
        {
            Body = body;
        }
    }

    // ContentBulkGetByShareCodeV1Request — Retrieves content entries by share code
    // POST /ugc/v1/public/namespaces/{namespace}/contents/sharecodes/bulk
    public class ContentBulkGetByShareCodeV1Request
    {
        // Required
        public UgcModels.ModelsGetContentBulkByShareCodesRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public ContentBulkGetByShareCodeV1Request(UgcModels.ModelsGetContentBulkByShareCodesRequest body)
        {
            Body = body;
        }
    }

    // ContentGetByShareCodeV1Request — Retrieves a content entry by its sharecode
    // GET /ugc/v1/public/namespaces/{namespace}/contents/sharecodes/{shareCode}
    public class ContentGetByShareCodeV1Request
    {
        // Required
        public string ShareCode { get; }

        // Optional
        public string Namespace { get; set; }

        public ContentGetByShareCodeV1Request(string shareCode)
        {
            ShareCode = shareCode;
        }
    }

    // ContentGetV1Request — Retrieves a content entry by ID
    // GET /ugc/v1/public/namespaces/{namespace}/contents/{contentId}
    public class ContentGetV1Request
    {
        // Required
        public string ContentId { get; }

        // Optional
        public string Namespace { get; set; }

        public ContentGetV1Request(string contentId)
        {
            ContentId = contentId;
        }
    }

    // ContentGetPreviewRequest — Retrieves the preview for a content entry
    // GET /ugc/v1/public/namespaces/{namespace}/contents/{contentId}/preview
    public class ContentGetPreviewRequest
    {
        // Required
        public string ContentId { get; }

        // Optional
        public string Namespace { get; set; }

        public ContentGetPreviewRequest(string contentId)
        {
            ContentId = contentId;
        }
    }

    // ContentCreateS3Request — Uploads UGC content to S3 for a user's channel
    // POST /ugc/v1/public/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/s3
    public class ContentCreateS3Request
    {
        // Required
        public string ChannelId { get; }
        public string UserId { get; }
        public UgcModels.ModelsPublicCreateContentRequestS3 Body { get; }

        // Optional
        public string Namespace { get; set; }

        public ContentCreateS3Request(string channelId, string userId, UgcModels.ModelsPublicCreateContentRequestS3 body)
        {
            ChannelId = channelId;
            UserId = userId;
            Body = body;
        }
    }

    // ContentUpdateByShareCodeV1Request — Updates UGC content in S3 by sharecode
    // PUT /ugc/v1/public/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/s3/sharecodes/{shareCode}
    public class ContentUpdateByShareCodeV1Request
    {
        // Required
        public string ChannelId { get; }
        public string ShareCode { get; }
        public string UserId { get; }
        public UgcModels.ModelsUpdateContentRequestV1 Body { get; }

        // Optional
        public string Namespace { get; set; }

        public ContentUpdateByShareCodeV1Request(string channelId, string shareCode, string userId, UgcModels.ModelsUpdateContentRequestV1 body)
        {
            ChannelId = channelId;
            ShareCode = shareCode;
            UserId = userId;
            Body = body;
        }
    }

    // ContentUpdateFileRequest — Updates UGC content in S3 for a user's channel
    // PUT /ugc/v1/public/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/s3/{contentId}
    public class ContentUpdateFileRequest
    {
        // Required
        public string ChannelId { get; }
        public string ContentId { get; }
        public string UserId { get; }
        public UgcModels.ModelsUpdateContentRequestV1 Body { get; }

        // Optional
        public string Namespace { get; set; }

        public ContentUpdateFileRequest(string channelId, string contentId, string userId, UgcModels.ModelsUpdateContentRequestV1 body)
        {
            ChannelId = channelId;
            ContentId = contentId;
            UserId = userId;
            Body = body;
        }
    }

    // ContentDeleteByShareCodeV1Request — Deletes a content entry by sharecode
    // DELETE /ugc/v1/public/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/sharecodes/{shareCode}
    public class ContentDeleteByShareCodeV1Request
    {
        // Required
        public string ChannelId { get; }
        public string ShareCode { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public ContentDeleteByShareCodeV1Request(string channelId, string shareCode, string userId)
        {
            ChannelId = channelId;
            ShareCode = shareCode;
            UserId = userId;
        }
    }

    // ContentDeleteV1Request — Deletes a content entry for a user
    // DELETE /ugc/v1/public/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/{contentId}
    public class ContentDeleteV1Request
    {
        // Required
        public string ChannelId { get; }
        public string ContentId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public ContentDeleteV1Request(string channelId, string contentId, string userId)
        {
            ChannelId = channelId;
            ContentId = contentId;
            UserId = userId;
        }
    }

    // ContentUpdateShareCodeV1Request — Updates the sharecode for a content entry
    // PATCH /ugc/v1/public/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/{contentId}/sharecode
    public class ContentUpdateShareCodeV1Request
    {
        // Required
        public string ChannelId { get; }
        public string ContentId { get; }
        public string UserId { get; }
        public UgcModels.ModelsUpdateContentShareCodeRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public ContentUpdateShareCodeV1Request(string channelId, string contentId, string userId, UgcModels.ModelsUpdateContentShareCodeRequest body)
        {
            ChannelId = channelId;
            ContentId = contentId;
            UserId = userId;
            Body = body;
        }
    }

    // ContentGetUserV1Request — Lists content created by a user
    // GET /ugc/v1/public/namespaces/{namespace}/users/{userId}/contents
    public class ContentGetUserV1Request
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public ContentGetUserV1Request(string userId)
        {
            UserId = userId;
        }
    }

    // ContentUpdateScreenshotsV1Request — Updates screenshots for a content entry
    // PUT /ugc/v1/public/namespaces/{namespace}/users/{userId}/contents/{contentId}/screenshots
    public class ContentUpdateScreenshotsV1Request
    {
        // Required
        public string ContentId { get; }
        public string UserId { get; }
        public UgcModels.ModelsUpdateScreenshotRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public ContentUpdateScreenshotsV1Request(string contentId, string userId, UgcModels.ModelsUpdateScreenshotRequest body)
        {
            ContentId = contentId;
            UserId = userId;
            Body = body;
        }
    }

    // ContentGenerateUploadUrlV1Request — Uploads screenshots for a content entry
    // POST /ugc/v1/public/namespaces/{namespace}/users/{userId}/contents/{contentId}/screenshots
    public class ContentGenerateUploadUrlV1Request
    {
        // Required
        public string ContentId { get; }
        public string UserId { get; }
        public UgcModels.ModelsCreateScreenshotRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public ContentGenerateUploadUrlV1Request(string contentId, string userId, UgcModels.ModelsCreateScreenshotRequest body)
        {
            ContentId = contentId;
            UserId = userId;
            Body = body;
        }
    }

    // ContentDeleteScreenshotV1Request — Deletes a screenshot from a content entry
    // DELETE /ugc/v1/public/namespaces/{namespace}/users/{userId}/contents/{contentId}/screenshots/{screenshotId}
    public class ContentDeleteScreenshotV1Request
    {
        // Required
        public string ContentId { get; }
        public string ScreenshotId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public ContentDeleteScreenshotV1Request(string contentId, string screenshotId, string userId)
        {
            ContentId = contentId;
            ScreenshotId = screenshotId;
            UserId = userId;
        }
    }

    // ContentListChannelRequest — Lists content in a channel
    // GET /ugc/v2/public/namespaces/{namespace}/channels/{channelId}/contents
    public class ContentListChannelRequest
    {
        // Required
        public string ChannelId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public string Name { get; set; }
        public long? Offset { get; set; }
        public string SortBy { get; set; }

        public ContentListChannelRequest(string channelId)
        {
            ChannelId = channelId;
        }
    }

    // ContentListRequest — Lists public content in the namespace
    // GET /ugc/v2/public/namespaces/{namespace}/contents
    public class ContentListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public bool? IsOfficial { get; set; }
        public long? Limit { get; set; }
        public string Name { get; set; }
        public long? Offset { get; set; }
        public string SortBy { get; set; }
        public string SubType { get; set; }
        public List<string> Tags { get; set; }
        public string Type { get; set; }

        public ContentListRequest()
        {
        }
    }

    // ContentBulkGetRequest — Retrieves content entries by ID
    // POST /ugc/v2/public/namespaces/{namespace}/contents/bulk
    public class ContentBulkGetRequest
    {
        // Required
        public UgcModels.ModelsPublicGetContentBulkRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public ContentBulkGetRequest(UgcModels.ModelsPublicGetContentBulkRequest body)
        {
            Body = body;
        }
    }

    // ContentBulkGetByShareCodeRequest — Retrieves content entries by share code
    // POST /ugc/v2/public/namespaces/{namespace}/contents/sharecodes/bulk
    public class ContentBulkGetByShareCodeRequest
    {
        // Required
        public UgcModels.ModelsGetContentBulkByShareCodesRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public ContentBulkGetByShareCodeRequest(UgcModels.ModelsGetContentBulkByShareCodesRequest body)
        {
            Body = body;
        }
    }

    // ContentGetByShareCodeRequest — Retrieves content by sharecode
    // GET /ugc/v2/public/namespaces/{namespace}/contents/sharecodes/{shareCode}
    public class ContentGetByShareCodeRequest
    {
        // Required
        public string ShareCode { get; }

        // Optional
        public string Namespace { get; set; }

        public ContentGetByShareCodeRequest(string shareCode)
        {
            ShareCode = shareCode;
        }
    }

    // ContentGetRequest — Retrieves a content entry by ID
    // GET /ugc/v2/public/namespaces/{namespace}/contents/{contentId}
    public class ContentGetRequest
    {
        // Required
        public string ContentId { get; }

        // Optional
        public string Namespace { get; set; }

        public ContentGetRequest(string contentId)
        {
            ContentId = contentId;
        }
    }

    // ContentCreateRequest — Creates content in a user's channel
    // POST /ugc/v2/public/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents
    public class ContentCreateRequest
    {
        // Required
        public string ChannelId { get; }
        public string UserId { get; }
        public UgcModels.ModelsContentRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public ContentCreateRequest(string channelId, string userId, UgcModels.ModelsContentRequest body)
        {
            ChannelId = channelId;
            UserId = userId;
            Body = body;
        }
    }

    // ContentUpdateByShareCodeRequest — Updates UGC content in S3 by sharecode
    // PUT /ugc/v2/public/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/s3/sharecodes/{shareCode}
    public class ContentUpdateByShareCodeRequest
    {
        // Required
        public string ChannelId { get; }
        public string ShareCode { get; }
        public string UserId { get; }
        public UgcModels.ModelsUpdateContentRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public ContentUpdateByShareCodeRequest(string channelId, string shareCode, string userId, UgcModels.ModelsUpdateContentRequest body)
        {
            ChannelId = channelId;
            ShareCode = shareCode;
            UserId = userId;
            Body = body;
        }
    }

    // ContentDeleteByShareCodeRequest — Deletes content by sharecode
    // DELETE /ugc/v2/public/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/sharecodes/{shareCode}
    public class ContentDeleteByShareCodeRequest
    {
        // Required
        public string ChannelId { get; }
        public string ShareCode { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public ContentDeleteByShareCodeRequest(string channelId, string shareCode, string userId)
        {
            ChannelId = channelId;
            ShareCode = shareCode;
            UserId = userId;
        }
    }

    // ContentDeleteRequest — Deletes a content entry
    // DELETE /ugc/v2/public/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/{contentId}
    public class ContentDeleteRequest
    {
        // Required
        public string ChannelId { get; }
        public string ContentId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public ContentDeleteRequest(string channelId, string contentId, string userId)
        {
            ChannelId = channelId;
            ContentId = contentId;
            UserId = userId;
        }
    }

    // ContentUpdateRequest — Updates a content entry
    // PATCH /ugc/v2/public/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/{contentId}
    public class ContentUpdateRequest
    {
        // Required
        public string ChannelId { get; }
        public string ContentId { get; }
        public string UserId { get; }
        public UgcModels.ModelsUpdateContentRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public ContentUpdateRequest(string channelId, string contentId, string userId, UgcModels.ModelsUpdateContentRequest body)
        {
            ChannelId = channelId;
            ContentId = contentId;
            UserId = userId;
            Body = body;
        }
    }

    // ContentUpdateFileLocationRequest — Updates the file location for a content entry
    // PATCH /ugc/v2/public/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/{contentId}/fileLocation
    public class ContentUpdateFileLocationRequest
    {
        // Required
        public string ChannelId { get; }
        public string ContentId { get; }
        public string UserId { get; }
        public UgcModels.ModelsUpdateFileLocationRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public ContentUpdateFileLocationRequest(string channelId, string contentId, string userId, UgcModels.ModelsUpdateFileLocationRequest body)
        {
            ChannelId = channelId;
            ContentId = contentId;
            UserId = userId;
            Body = body;
        }
    }

    // ContentUpdateShareCodeRequest — Updates the sharecode for a content entry
    // PATCH /ugc/v2/public/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/{contentId}/sharecode
    public class ContentUpdateShareCodeRequest
    {
        // Required
        public string ChannelId { get; }
        public string ContentId { get; }
        public string UserId { get; }
        public UgcModels.ModelsUpdateContentShareCodeRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public ContentUpdateShareCodeRequest(string channelId, string contentId, string userId, UgcModels.ModelsUpdateContentShareCodeRequest body)
        {
            ChannelId = channelId;
            ContentId = contentId;
            UserId = userId;
            Body = body;
        }
    }

    // ContentGenerateUploadUrlRequest — Generates an upload URL for a content entry
    // PATCH /ugc/v2/public/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/{contentId}/uploadUrl
    public class ContentGenerateUploadUrlRequest
    {
        // Required
        public string ChannelId { get; }
        public string ContentId { get; }
        public string UserId { get; }
        public UgcModels.ModelsGenerateContentUploadURLRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public ContentGenerateUploadUrlRequest(string channelId, string contentId, string userId, UgcModels.ModelsGenerateContentUploadURLRequest body)
        {
            ChannelId = channelId;
            ContentId = contentId;
            UserId = userId;
            Body = body;
        }
    }

    // ContentGetUserRequest — Lists content created by a user
    // GET /ugc/v2/public/namespaces/{namespace}/users/{userId}/contents
    public class ContentGetUserRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string SortBy { get; set; }

        public ContentGetUserRequest(string userId)
        {
            UserId = userId;
        }
    }

    // ContentUpdateScreenshotsRequest — Updates screenshots for a content entry
    // PUT /ugc/v2/public/namespaces/{namespace}/users/{userId}/contents/{contentId}/screenshots
    public class ContentUpdateScreenshotsRequest
    {
        // Required
        public string ContentId { get; }
        public string UserId { get; }
        public UgcModels.ModelsUpdateScreenshotRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public ContentUpdateScreenshotsRequest(string contentId, string userId, UgcModels.ModelsUpdateScreenshotRequest body)
        {
            ContentId = contentId;
            UserId = userId;
            Body = body;
        }
    }

    // ContentGenerateScreenshotUploadUrlRequest — Creates screenshot upload URLs for a content entry
    // POST /ugc/v2/public/namespaces/{namespace}/users/{userId}/contents/{contentId}/screenshots
    public class ContentGenerateScreenshotUploadUrlRequest
    {
        // Required
        public string ContentId { get; }
        public string UserId { get; }
        public UgcModels.ModelsCreateScreenshotRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public ContentGenerateScreenshotUploadUrlRequest(string contentId, string userId, UgcModels.ModelsCreateScreenshotRequest body)
        {
            ContentId = contentId;
            UserId = userId;
            Body = body;
        }
    }

    // ContentDeleteScreenshotRequest — Deletes a screenshot from a content entry
    // DELETE /ugc/v2/public/namespaces/{namespace}/users/{userId}/contents/{contentId}/screenshots/{screenshotId}
    public class ContentDeleteScreenshotRequest
    {
        // Required
        public string ContentId { get; }
        public string ScreenshotId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public ContentDeleteScreenshotRequest(string contentId, string screenshotId, string userId)
        {
            ContentId = contentId;
            ScreenshotId = screenshotId;
            UserId = userId;
        }
    }


    // ContentResource — public-scoped content operations.
    public class ContentResource
    {
        private readonly IAccelByteInstance _sdk;

        public ContentResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Searches contents within a channel</summary>
        /// <remarks>
        /// <para>Lists UGC content in the specified channel. Supports advanced tag filtering with `&amp;` (AND) and `|` (OR) operators and parentheses for priority; for example, `tags=red&amp;(animal|wild)`. AND takes precedence over OR when parentheses are absent. Operands may be alphanumeric, underscore `_`, or dash `-`; operators are `&amp;`, `|`, `(`, `)`. Tag values must be URL-encoded. Use `limit` and `offset` to paginate results.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>channelId: Unique identifier of the channel to search within.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>creator: Creator name</description></item>
        /// <item><description>ishidden: Set to true to list only hidden contents, false to list only non-hidden contents</description></item>
        /// <item><description>isofficial: Filter only official contents (boolean)</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>name: Content name</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>orderby: Sorting order: asc, desc. default=desc</description></item>
        /// <item><description>sortby: Sorting criteria: name,download,like,date,updatedTime. default=date</description></item>
        /// <item><description>subtype: Content subtype</description></item>
        /// <item><description>tags: Content tag. max number of tags: -1 tags (-1 means unlimited).</description></item>
        /// <item><description>type: Content type</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use ListChannelAsync() instead. This is API v1, an older version kept for compatibility.")]
        // ListChannelV1 — Searches contents within a channel
        // GET /ugc/v1/public/namespaces/{namespace}/channels/{channelId}/contents
        public async Task<UgcModels.ModelsPaginatedContentDownloadResponseV1> ListChannelV1Async(
            ContentListChannelV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v1/public/namespaces/{namespace}/channels/{channelId}/contents")
                .WithPathParam("channelId", req.ChannelId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("creator", req.Creator)
                .WithQueryParamOptional("ishidden", req.Ishidden)
                .WithQueryParamOptional("isofficial", req.Isofficial)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("name", req.Name)
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("orderby", req.Orderby)
                .WithQueryParamOptional("sortby", req.Sortby)
                .WithQueryParamOptional("subtype", req.Subtype)
                .WithQueryParamOptional("tags", req.Tags)
                .WithQueryParamOptional("type", req.Type)
                .WithQueryParamOptional("userId", req.UserId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsPaginatedContentDownloadResponseV1>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Searches contents in a namespace</summary>
        /// <remarks>
        /// <para>Lists UGC content in the namespace. Accessible without a token or with a valid user token. Supports advanced tag filtering with `&amp;` (AND) and `|` (OR) operators and parentheses for priority; for example, `tags=red&amp;(animal|wild)`. AND takes precedence over OR when parentheses are absent. Operands may be alphanumeric, underscore `_`, or dash `-`; operators are `&amp;`, `|`, `(`, `)`. Tag values must be URL-encoded. Use `limit` and `offset` to paginate results.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>creator: Creator name</description></item>
        /// <item><description>ishidden: Set to true to list only hidden contents, false to list only non-hidden contents</description></item>
        /// <item><description>isofficial: Filter only official contents (boolean)</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>name: Content name</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>orderby: Sorting order: asc, desc. default=desc</description></item>
        /// <item><description>sortby: Sorting criteria: name,download,like,date,updatedTime. default=date</description></item>
        /// <item><description>subtype: Content subtype</description></item>
        /// <item><description>tags: Content tag. max number of tags: -1 tags (-1 means unlimited).</description></item>
        /// <item><description>type: Content type</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use ListAsync() instead. This is API v1, an older version kept for compatibility.")]
        // ListV1 — Searches contents in a namespace
        // GET /ugc/v1/public/namespaces/{namespace}/contents
        public async Task<UgcModels.ModelsPaginatedContentDownloadResponseV1> ListV1Async(
            ContentListV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v1/public/namespaces/{namespace}/contents")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("creator", req.Creator)
                .WithQueryParamOptional("ishidden", req.Ishidden)
                .WithQueryParamOptional("isofficial", req.Isofficial)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("name", req.Name)
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("orderby", req.Orderby)
                .WithQueryParamOptional("sortby", req.Sortby)
                .WithQueryParamOptional("subtype", req.Subtype)
                .WithQueryParamOptional("tags", req.Tags)
                .WithQueryParamOptional("type", req.Type)
                .WithQueryParamOptional("userId", req.UserId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsPaginatedContentDownloadResponseV1>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves content entries by ID</summary>
        /// <remarks>
        /// <para>Retrieves up to 100 content entries by content ID. Accessible without a token or with a valid user token.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use BulkGetAsync() instead. This is API v1, an older version kept for compatibility.")]
        // BulkGetV1 — Retrieves content entries by ID
        // POST /ugc/v1/public/namespaces/{namespace}/contents/bulk
        public async Task<List<UgcModels.ModelsContentDownloadResponseV1>> BulkGetV1Async(
            ContentBulkGetV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/ugc/v1/public/namespaces/{namespace}/contents/bulk")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<UgcModels.ModelsContentDownloadResponseV1>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves content entries by share code</summary>
        /// <remarks>
        /// <para>Retrieves up to 100 content entries by share code. Requires a valid user token.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use BulkGetByShareCodeAsync() instead. This is API v1, an older version kept for compatibility.")]
        // BulkGetByShareCodeV1 — Retrieves content entries by share code
        // POST /ugc/v1/public/namespaces/{namespace}/contents/sharecodes/bulk
        public async Task<List<UgcModels.ModelsContentDownloadResponseV1>> BulkGetByShareCodeV1Async(
            ContentBulkGetByShareCodeV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/ugc/v1/public/namespaces/{namespace}/contents/sharecodes/bulk")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<UgcModels.ModelsContentDownloadResponseV1>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a content entry by its sharecode</summary>
        /// <remarks>
        /// <para>Public user can access without token or if token specified, requires valid user token</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>shareCode: Content sharecode</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use GetByShareCodeAsync() instead. This is API v1, an older version kept for compatibility.")]
        // GetByShareCodeV1 — Retrieves a content entry by its sharecode
        // GET /ugc/v1/public/namespaces/{namespace}/contents/sharecodes/{shareCode}
        public async Task<UgcModels.ModelsContentDownloadResponseV1> GetByShareCodeV1Async(
            ContentGetByShareCodeV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v1/public/namespaces/{namespace}/contents/sharecodes/{shareCode}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("shareCode", req.ShareCode)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsContentDownloadResponseV1>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a content entry by ID</summary>
        /// <remarks>
        /// <para>Public user can access without token or if token specified, requires valid user token</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>contentId: Unique identifier of the content to retrieve.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use GetAsync() instead. This is API v1, an older version kept for compatibility.")]
        // GetV1 — Retrieves a content entry by ID
        // GET /ugc/v1/public/namespaces/{namespace}/contents/{contentId}
        public async Task<UgcModels.ModelsContentDownloadResponseV1> GetV1Async(
            ContentGetV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v1/public/namespaces/{namespace}/contents/{contentId}")
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsContentDownloadResponseV1>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves the preview for a content entry</summary>
        /// <remarks>
        /// <para>Retrieves the preview for a UGC content entry. Preview is a legacy feature; use Screenshots for a better content preview experience.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>contentId: Unique identifier of the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetPreview — Retrieves the preview for a content entry
        // GET /ugc/v1/public/namespaces/{namespace}/contents/{contentId}/preview
        public async Task<UgcModels.ModelsGetContentPreviewResponse> GetPreviewAsync(
            ContentGetPreviewRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v1/public/namespaces/{namespace}/contents/{contentId}/preview")
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsGetContentPreviewResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Uploads UGC content to S3 for a user's channel</summary>
        /// <remarks>
        /// <para>Uploads UGC content to S3 for a user's channel. All fields except `payload`, `preview`, `tags`, `contentType`, and `customAttributes` are mandatory. The `contentType` field sets the Content-Type header for the S3 pre-signed URL upload; if omitted, the service uses `fileExtension`.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CONTENT [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>channelId: Unique identifier for the channel.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // CreateS3 — Uploads UGC content to S3 for a user's channel
        // POST /ugc/v1/public/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/s3
        public async Task<UgcModels.ModelsCreateContentResponseV1> CreateS3Async(
            ContentCreateS3Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/ugc/v1/public/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/s3")
                .WithPathParam("channelId", req.ChannelId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsCreateContentResponseV1>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates UGC content in S3 by sharecode</summary>
        /// <remarks>
        /// <para>Updates UGC content in S3 for a user's channel, identified by share code. All fields except `payload`, `preview`, `tags`, `contentType`, `updateContentFile`, `customAttributes`, and `shareCode` are mandatory. The `contentType` field sets the Content-Type header for the S3 pre-signed URL upload; if omitted, the service uses `fileExtension`. To update the content file, set `updateContentFile` to `true` and use the URL in `payloadURL.url` from the response.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CONTENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>channelId: Unique identifier for the channel.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>shareCode: Share code identifying the content to update.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use UpdateByShareCodeAsync() instead. This is API v1, an older version kept for compatibility.")]
        // UpdateByShareCodeV1 — Updates UGC content in S3 by sharecode
        // PUT /ugc/v1/public/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/s3/sharecodes/{shareCode}
        public async Task<UgcModels.ModelsCreateContentResponseV1> UpdateByShareCodeV1Async(
            ContentUpdateByShareCodeV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/ugc/v1/public/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/s3/sharecodes/{shareCode}")
                .WithPathParam("channelId", req.ChannelId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("shareCode", req.ShareCode)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsCreateContentResponseV1>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates UGC content in S3 for a user's channel</summary>
        /// <remarks>
        /// <para>Updates UGC content in S3 for a user's channel, identified by content ID. All fields except `payload`, `preview`, `tags`, `contentType`, `updateContentFile`, and `customAttributes` are mandatory. The `contentType` field sets the Content-Type header for the S3 pre-signed URL upload; if omitted, the service uses `fileExtension`. To update the content file, set `updateContentFile` to `true` and use the URL in `payloadURL.url` from the response.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CONTENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>channelId: Unique identifier for the channel.</description></item>
        /// <item><description>contentId: Unique identifier for the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // UpdateFile — Updates UGC content in S3 for a user's channel
        // PUT /ugc/v1/public/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/s3/{contentId}
        public async Task<UgcModels.ModelsCreateContentResponseV1> UpdateFileAsync(
            ContentUpdateFileRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/ugc/v1/public/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/s3/{contentId}")
                .WithPathParam("channelId", req.ChannelId)
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsCreateContentResponseV1>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a content entry by sharecode</summary>
        /// <remarks>
        /// <para>Deletes a content entry for a user, identified by share code.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CONTENT [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>channelId: Unique identifier for the channel.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>shareCode: Share code identifying the content to delete.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use DeleteByShareCodeAsync() instead. This is API v1, an older version kept for compatibility.")]
        // DeleteByShareCodeV1 — Deletes a content entry by sharecode
        // DELETE /ugc/v1/public/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/sharecodes/{shareCode}
        public async Task DeleteByShareCodeV1Async(
            ContentDeleteByShareCodeV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/ugc/v1/public/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/sharecodes/{shareCode}")
                .WithPathParam("channelId", req.ChannelId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("shareCode", req.ShareCode)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Deletes a content entry for a user</summary>
        /// <remarks>
        /// <para>Deletes a content entry for a user, identified by content ID.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CONTENT [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>channelId: Unique identifier for the channel.</description></item>
        /// <item><description>contentId: Unique identifier for the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use DeleteAsync() instead. This is API v1, an older version kept for compatibility.")]
        // DeleteV1 — Deletes a content entry for a user
        // DELETE /ugc/v1/public/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/{contentId}
        public async Task DeleteV1Async(
            ContentDeleteV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/ugc/v1/public/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/{contentId}")
                .WithPathParam("channelId", req.ChannelId)
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Updates the sharecode for a content entry</summary>
        /// <remarks>
        /// <para>Modifies the sharecode of a content entry. The shareCode must be at most 7 characters and may only contain: abcdefhkpqrstuxyz.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CONTENT:SHARECODE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>channelId: Unique identifier for the channel.</description></item>
        /// <item><description>contentId: Unique identifier for the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use UpdateShareCodeAsync() instead. This is API v1, an older version kept for compatibility.")]
        // UpdateShareCodeV1 — Updates the sharecode for a content entry
        // PATCH /ugc/v1/public/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/{contentId}/sharecode
        public async Task<UgcModels.ModelsCreateContentResponseV1> UpdateShareCodeV1Async(
            ContentUpdateShareCodeV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/ugc/v1/public/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/{contentId}/sharecode")
                .WithPathParam("channelId", req.ChannelId)
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsCreateContentResponseV1>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists content created by a user</summary>
        /// <remarks>
        /// <para>Lists UGC contents created by a user. Supports offset-based pagination using the offset and limit parameters. Accessible without a token; authenticated requests require read permission.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use GetUserAsync() instead. This is API v1, an older version kept for compatibility.")]
        // GetUserV1 — Lists content created by a user
        // GET /ugc/v1/public/namespaces/{namespace}/users/{userId}/contents
        public async Task<UgcModels.ModelsPaginatedContentDownloadResponseV1> GetUserV1Async(
            ContentGetUserV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v1/public/namespaces/{namespace}/users/{userId}/contents")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsPaginatedContentDownloadResponseV1>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates screenshots for a content entry</summary>
        /// <remarks>
        /// <para>Updates screenshots for a content entry. Screenshot descriptions must not exceed 1024 characters.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CONTENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>contentId: Unique identifier for the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use UpdateScreenshotsAsync() instead. This is API v1, an older version kept for compatibility.")]
        // UpdateScreenshotsV1 — Updates screenshots for a content entry
        // PUT /ugc/v1/public/namespaces/{namespace}/users/{userId}/contents/{contentId}/screenshots
        public async Task<UgcModels.ModelsUpdateScreenshotResponse> UpdateScreenshotsV1Async(
            ContentUpdateScreenshotsV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/ugc/v1/public/namespaces/{namespace}/users/{userId}/contents/{contentId}/screenshots")
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsUpdateScreenshotResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Uploads screenshots for a content entry</summary>
        /// <remarks>
        /// <para>Uploads screenshots for a content entry. All fields except `contentType` are mandatory. The `contentType` field sets the Content-Type header for the pre-signed URL upload; if omitted, the service uses `fileExtension`. Supported file extensions: `pjp`, `jpg`, `jpeg`, `jfif`, `bmp`, `png`. Screenshot descriptions must not exceed 1024 characters.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CONTENT [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>contentId: Unique identifier for the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use GenerateUploadUrlAsync() instead. This is API v1, an older version kept for compatibility.")]
        // GenerateUploadUrlV1 — Uploads screenshots for a content entry
        // POST /ugc/v1/public/namespaces/{namespace}/users/{userId}/contents/{contentId}/screenshots
        public async Task<UgcModels.ModelsCreateScreenshotResponse> GenerateUploadUrlV1Async(
            ContentGenerateUploadUrlV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/ugc/v1/public/namespaces/{namespace}/users/{userId}/contents/{contentId}/screenshots")
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsCreateScreenshotResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a screenshot from a content entry</summary>
        /// <remarks>
        /// <para>Delete existing screenshot from a content</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CONTENT [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>contentId: Unique identifier for the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>screenshotId: Unique identifier for the screenshot.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use DeleteScreenshotAsync() instead. This is API v1, an older version kept for compatibility.")]
        // DeleteScreenshotV1 — Deletes a screenshot from a content entry
        // DELETE /ugc/v1/public/namespaces/{namespace}/users/{userId}/contents/{contentId}/screenshots/{screenshotId}
        public async Task DeleteScreenshotV1Async(
            ContentDeleteScreenshotV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/ugc/v1/public/namespaces/{namespace}/users/{userId}/contents/{contentId}/screenshots/{screenshotId}")
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("screenshotId", req.ScreenshotId)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Lists content in a channel</summary>
        /// <remarks>
        /// <para>Lists content entries in a channel. Supports offset-based pagination using the offset and limit parameters. Accessible without a token; authenticated requests require a valid user token.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>channelId: Unique identifier for the channel.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>name: Content name</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Available values: 				- *createdTime* 				- *createdTime:desc* 				- *createdTime:asc* 				- *updatedTime* 				- *updatedTime:desc* 				- *updatedTime:asc*</description></item>
        /// </list>
        /// </remarks>
        // ListChannel — Lists content in a channel
        // GET /ugc/v2/public/namespaces/{namespace}/channels/{channelId}/contents
        public async Task<UgcModels.ModelsPaginatedContentDownloadResponse> ListChannelAsync(
            ContentListChannelRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v2/public/namespaces/{namespace}/channels/{channelId}/contents")
                .WithPathParam("channelId", req.ChannelId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("name", req.Name)
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsPaginatedContentDownloadResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists public content in the namespace</summary>
        /// <remarks>
        /// <para>Lists public content across the namespace. Supports offset-based pagination using offset and limit. For advanced tag filtering, use &amp; for AND, | for OR, and ( ) for grouping. Operator precedence: AND &gt; OR. Allowed operand characters: alphanumeric, underscore, and dash. Tag values must be URL-encoded.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>isOfficial: Filter by is official</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>name: Filter by content name</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Sort order of query result available value:  - *createdTime* - *createdTime:desc* - *createdTime:asc* - *download* - *download:desc*  - *download:asc* - *name*  - *name:desc*  - *name:asc* - *updatedTime* - *updatedTime:desc*  - *updatedTime:asc*</description></item>
        /// <item><description>subType: Filter by content subType</description></item>
        /// <item><description>tags: Content tag. max number of tags: -1 tags (-1 means unlimited).</description></item>
        /// <item><description>type: Filter by content type</description></item>
        /// </list>
        /// </remarks>
        // List — Lists public content in the namespace
        // GET /ugc/v2/public/namespaces/{namespace}/contents
        public async Task<UgcModels.ModelsPaginatedContentDownloadResponse> ListAsync(
            ContentListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v2/public/namespaces/{namespace}/contents")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("isOfficial", req.IsOfficial?.ToString().ToLower())
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("name", req.Name)
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .WithQueryParamOptional("subType", req.SubType)
                .WithQueryParamOptional("tags", req.Tags)
                .WithQueryParamOptional("type", req.Type)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsPaginatedContentDownloadResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves content entries by ID</summary>
        /// <remarks>
        /// <para>Retrieves up to 100 content entries per request. Accessible without authentication; authenticated requests require a valid user token.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkGet — Retrieves content entries by ID
        // POST /ugc/v2/public/namespaces/{namespace}/contents/bulk
        public async Task<List<UgcModels.ModelsContentDownloadResponse>> BulkGetAsync(
            ContentBulkGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/ugc/v2/public/namespaces/{namespace}/contents/bulk")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<UgcModels.ModelsContentDownloadResponse>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves content entries by share code</summary>
        /// <remarks>
        /// <para>Retrieves up to 100 content entries by sharecode per request. Requires a valid user token.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkGetByShareCode — Retrieves content entries by share code
        // POST /ugc/v2/public/namespaces/{namespace}/contents/sharecodes/bulk
        public async Task<List<UgcModels.ModelsContentDownloadResponse>> BulkGetByShareCodeAsync(
            ContentBulkGetByShareCodeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/ugc/v2/public/namespaces/{namespace}/contents/sharecodes/bulk")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<UgcModels.ModelsContentDownloadResponse>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves content by sharecode</summary>
        /// <remarks>
        /// <para>Public user can access without token or if token specified, requires valid user token</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>shareCode: Content sharecode</description></item>
        /// </list>
        /// </remarks>
        // GetByShareCode — Retrieves content by sharecode
        // GET /ugc/v2/public/namespaces/{namespace}/contents/sharecodes/{shareCode}
        public async Task<UgcModels.ModelsContentDownloadResponse> GetByShareCodeAsync(
            ContentGetByShareCodeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v2/public/namespaces/{namespace}/contents/sharecodes/{shareCode}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("shareCode", req.ShareCode)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsContentDownloadResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a content entry by ID</summary>
        /// <remarks>
        /// <para>Public user can access without token or if token specified, requires valid user token</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>contentId: Unique identifier for the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a content entry by ID
        // GET /ugc/v2/public/namespaces/{namespace}/contents/{contentId}
        public async Task<UgcModels.ModelsContentDownloadResponse> GetAsync(
            ContentGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v2/public/namespaces/{namespace}/contents/{contentId}")
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsContentDownloadResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates content in a user's channel</summary>
        /// <remarks>
        /// <para>Create a new content</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CONTENT [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>channelId: Unique identifier for the channel.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates content in a user's channel
        // POST /ugc/v2/public/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents
        public async Task<UgcModels.ModelsCreateContentResponse> CreateAsync(
            ContentCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/ugc/v2/public/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents")
                .WithPathParam("channelId", req.ChannelId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsCreateContentResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates UGC content in S3 by sharecode</summary>
        /// <remarks>
        /// <para>Update content by share code</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CONTENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>channelId: Unique identifier for the channel.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>shareCode: Share code identifying the content to update.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // UpdateByShareCode — Updates UGC content in S3 by sharecode
        // PUT /ugc/v2/public/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/s3/sharecodes/{shareCode}
        public async Task<UgcModels.ModelsCreateContentResponse> UpdateByShareCodeAsync(
            ContentUpdateByShareCodeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/ugc/v2/public/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/s3/sharecodes/{shareCode}")
                .WithPathParam("channelId", req.ChannelId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("shareCode", req.ShareCode)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsCreateContentResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes content by sharecode</summary>
        /// <remarks>
        /// <para>Delete existing content by share code</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CONTENT [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>channelId: Unique identifier for the channel.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>shareCode: Share code identifying the content to delete.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // DeleteByShareCode — Deletes content by sharecode
        // DELETE /ugc/v2/public/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/sharecodes/{shareCode}
        public async Task DeleteByShareCodeAsync(
            ContentDeleteByShareCodeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/ugc/v2/public/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/sharecodes/{shareCode}")
                .WithPathParam("channelId", req.ChannelId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("shareCode", req.ShareCode)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Deletes a content entry</summary>
        /// <remarks>
        /// <para>Delete existing content</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CONTENT [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>channelId: Unique identifier for the channel.</description></item>
        /// <item><description>contentId: Unique identifier for the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a content entry
        // DELETE /ugc/v2/public/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/{contentId}
        public async Task DeleteAsync(
            ContentDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/ugc/v2/public/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/{contentId}")
                .WithPathParam("channelId", req.ChannelId)
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Updates a content entry</summary>
        /// <remarks>
        /// <para>Update existing content</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CONTENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>channelId: Unique identifier for the channel.</description></item>
        /// <item><description>contentId: Unique identifier for the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a content entry
        // PATCH /ugc/v2/public/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/{contentId}
        public async Task<UgcModels.ModelsUpdateContentResponse> UpdateAsync(
            ContentUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/ugc/v2/public/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/{contentId}")
                .WithPathParam("channelId", req.ChannelId)
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsUpdateContentResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the file location for a content entry</summary>
        /// <remarks>
        /// <para>Commits the content file upload after generating an upload URL, updating the file location for the content entry.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CONTENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>channelId: Unique identifier for the channel.</description></item>
        /// <item><description>contentId: Unique identifier for the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // UpdateFileLocation — Updates the file location for a content entry
        // PATCH /ugc/v2/public/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/{contentId}/fileLocation
        public async Task<UgcModels.ModelsUpdateContentResponse> UpdateFileLocationAsync(
            ContentUpdateFileLocationRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/ugc/v2/public/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/{contentId}/fileLocation")
                .WithPathParam("channelId", req.ChannelId)
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsUpdateContentResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the sharecode for a content entry</summary>
        /// <remarks>
        /// <para>Modifies the share code for a content entry. The operation requires explicit permission and defaults to disabled. The share code must be at most 7 characters, using only: abcdefhkpqrstuxyz.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CONTENT:SHARECODE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>channelId: Unique identifier for the channel.</description></item>
        /// <item><description>contentId: Unique identifier for the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // UpdateShareCode — Updates the sharecode for a content entry
        // PATCH /ugc/v2/public/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/{contentId}/sharecode
        public async Task<UgcModels.ModelsCreateContentResponse> UpdateShareCodeAsync(
            ContentUpdateShareCodeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/ugc/v2/public/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/{contentId}/sharecode")
                .WithPathParam("channelId", req.ChannelId)
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsCreateContentResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Generates an upload URL for a content entry</summary>
        /// <remarks>
        /// <para>Generate content upload URL</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CONTENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>channelId: Unique identifier for the channel.</description></item>
        /// <item><description>contentId: Unique identifier for the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GenerateUploadUrl — Generates an upload URL for a content entry
        // PATCH /ugc/v2/public/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/{contentId}/uploadUrl
        public async Task<UgcModels.ModelsGenerateContentUploadURLResponse> GenerateUploadUrlAsync(
            ContentGenerateUploadUrlRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/ugc/v2/public/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/{contentId}/uploadUrl")
                .WithPathParam("channelId", req.ChannelId)
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsGenerateContentUploadURLResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists content created by a user</summary>
        /// <remarks>
        /// <para>Lists content created by a user. Accessible without authentication; authenticated requests require a valid user token. Supports offset-based pagination using the offset and limit parameters.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Available values: 			- *createdTime* 			- *createdTime:desc* 			- *createdTime:asc*</description></item>
        /// </list>
        /// </remarks>
        // GetUser — Lists content created by a user
        // GET /ugc/v2/public/namespaces/{namespace}/users/{userId}/contents
        public async Task<UgcModels.ModelsPaginatedContentDownloadResponse> GetUserAsync(
            ContentGetUserRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v2/public/namespaces/{namespace}/users/{userId}/contents")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsPaginatedContentDownloadResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates screenshots for a content entry</summary>
        /// <remarks>
        /// <para>Updates the screenshot metadata for a content entry. The description field accepts up to 1024 characters.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CONTENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>contentId: Unique identifier for the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // UpdateScreenshots — Updates screenshots for a content entry
        // PUT /ugc/v2/public/namespaces/{namespace}/users/{userId}/contents/{contentId}/screenshots
        public async Task<UgcModels.ModelsUpdateScreenshotResponse> UpdateScreenshotsAsync(
            ContentUpdateScreenshotsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/ugc/v2/public/namespaces/{namespace}/users/{userId}/contents/{contentId}/screenshots")
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsUpdateScreenshotResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates screenshot upload URLs for a content entry</summary>
        /// <remarks>
        /// <para>Creates upload URLs for screenshots of a content entry. Omit *contentType* to let *fileExtension* determine the format. Supported extensions: pjp, jpg, jpeg, jfif, bmp, png. The description field accepts up to 1024 characters.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CONTENT [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>contentId: Unique identifier for the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GenerateScreenshotUploadUrl — Creates screenshot upload URLs for a content entry
        // POST /ugc/v2/public/namespaces/{namespace}/users/{userId}/contents/{contentId}/screenshots
        public async Task<UgcModels.ModelsCreateScreenshotResponse> GenerateScreenshotUploadUrlAsync(
            ContentGenerateScreenshotUploadUrlRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/ugc/v2/public/namespaces/{namespace}/users/{userId}/contents/{contentId}/screenshots")
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsCreateScreenshotResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a screenshot from a content entry</summary>
        /// <remarks>
        /// <para>Delete screenshot from a content</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:CONTENT [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>contentId: Unique identifier for the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>screenshotId: Unique identifier for the screenshot.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // DeleteScreenshot — Deletes a screenshot from a content entry
        // DELETE /ugc/v2/public/namespaces/{namespace}/users/{userId}/contents/{contentId}/screenshots/{screenshotId}
        public async Task DeleteScreenshotAsync(
            ContentDeleteScreenshotRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/ugc/v2/public/namespaces/{namespace}/users/{userId}/contents/{contentId}/screenshots/{screenshotId}")
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("screenshotId", req.ScreenshotId)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

    }

    // AdminContentGenerateFileUploadUrlRequest — Uploads UGC content to S3 for a channel
    // POST /ugc/v1/admin/namespaces/{namespace}/channels/{channelId}/contents/s3
    public class AdminContentGenerateFileUploadUrlRequest
    {
        // Required
        public string ChannelId { get; }
        public UgcModels.ModelsCreateContentRequestS3 Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminContentGenerateFileUploadUrlRequest(string channelId, UgcModels.ModelsCreateContentRequestS3 body)
        {
            ChannelId = channelId;
            Body = body;
        }
    }

    // AdminContentUpdateFileRequest — Updates UGC content in S3 for a channel
    // PUT /ugc/v1/admin/namespaces/{namespace}/channels/{channelId}/contents/s3/{contentId}
    public class AdminContentUpdateFileRequest
    {
        // Required
        public string ChannelId { get; }
        public string ContentId { get; }
        public UgcModels.ModelsAdminUpdateContentRequestV1 Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminContentUpdateFileRequest(string channelId, string contentId, UgcModels.ModelsAdminUpdateContentRequestV1 body)
        {
            ChannelId = channelId;
            ContentId = contentId;
            Body = body;
        }
    }

    // AdminContentSearchChannelRequest — Searches contents within a channel
    // GET /ugc/v1/admin/namespaces/{namespace}/channels/{channelId}/contents/search
    public class AdminContentSearchChannelRequest
    {
        // Required
        public string ChannelId { get; }

        // Optional
        public string Namespace { get; set; }
        public string Creator { get; set; }
        public string Ishidden { get; set; }
        public string Isofficial { get; set; }
        public long? Limit { get; set; }
        public string Name { get; set; }
        public long? Offset { get; set; }
        public string Orderby { get; set; }
        public string Sortby { get; set; }
        public string Subtype { get; set; }
        public List<string> Tags { get; set; }
        public string Type { get; set; }
        public string UserId { get; set; }

        public AdminContentSearchChannelRequest(string channelId)
        {
            ChannelId = channelId;
        }
    }

    // AdminContentDeleteV1Request — Deletes a content entry from a channel
    // DELETE /ugc/v1/admin/namespaces/{namespace}/channels/{channelId}/contents/{contentId}
    public class AdminContentDeleteV1Request
    {
        // Required
        public string ChannelId { get; }
        public string ContentId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminContentDeleteV1Request(string channelId, string contentId)
        {
            ChannelId = channelId;
            ContentId = contentId;
        }
    }

    // AdminContentListV1Request — Lists user-generated contents in a namespace
    // GET /ugc/v1/admin/namespaces/{namespace}/contents
    public class AdminContentListV1Request
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminContentListV1Request()
        {
        }
    }

    // AdminContentBulkGetV1Request — Retrieves content entries by ID
    // POST /ugc/v1/admin/namespaces/{namespace}/contents/bulk
    public class AdminContentBulkGetV1Request
    {
        // Required
        public UgcModels.ModelsAdminGetContentBulkRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminContentBulkGetV1Request(UgcModels.ModelsAdminGetContentBulkRequest body)
        {
            Body = body;
        }
    }

    // AdminContentSearchRequest — Searches contents in a namespace
    // GET /ugc/v1/admin/namespaces/{namespace}/contents/search
    public class AdminContentSearchRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string Creator { get; set; }
        public string Ishidden { get; set; }
        public string Isofficial { get; set; }
        public long? Limit { get; set; }
        public string Name { get; set; }
        public long? Offset { get; set; }
        public string Orderby { get; set; }
        public string Sortby { get; set; }
        public string Subtype { get; set; }
        public List<string> Tags { get; set; }
        public string Type { get; set; }
        public string UserId { get; set; }

        public AdminContentSearchRequest()
        {
        }
    }

    // AdminContentBulkGetByShareCodeV1Request — Retrieves content entries by share code
    // POST /ugc/v1/admin/namespaces/{namespace}/contents/sharecodes/bulk
    public class AdminContentBulkGetByShareCodeV1Request
    {
        // Required
        public UgcModels.ModelsGetContentBulkByShareCodesRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminContentBulkGetByShareCodeV1Request(UgcModels.ModelsGetContentBulkByShareCodesRequest body)
        {
            Body = body;
        }
    }

    // AdminContentGetByShareCodeV1Request — Retrieves a content entry by its sharecode
    // GET /ugc/v1/admin/namespaces/{namespace}/contents/sharecodes/{shareCode}
    public class AdminContentGetByShareCodeV1Request
    {
        // Required
        public string ShareCode { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminContentGetByShareCodeV1Request(string shareCode)
        {
            ShareCode = shareCode;
        }
    }

    // AdminContentGetV1Request — Retrieves a content entry by ID
    // GET /ugc/v1/admin/namespaces/{namespace}/contents/{contentId}
    public class AdminContentGetV1Request
    {
        // Required
        public string ContentId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminContentGetV1Request(string contentId)
        {
            ContentId = contentId;
        }
    }

    // AdminContentGetPreviewRequest — Retrieves the preview for a content entry
    // GET /ugc/v1/admin/namespaces/{namespace}/contents/{contentId}/preview
    public class AdminContentGetPreviewRequest
    {
        // Required
        public string ContentId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminContentGetPreviewRequest(string contentId)
        {
            ContentId = contentId;
        }
    }

    // AdminContentRollbackV1Request — Restores a content entry to a previous file version
    // PUT /ugc/v1/admin/namespaces/{namespace}/contents/{contentId}/rollback/{versionId}
    public class AdminContentRollbackV1Request
    {
        // Required
        public string ContentId { get; }
        public string VersionId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminContentRollbackV1Request(string contentId, string versionId)
        {
            ContentId = contentId;
            VersionId = versionId;
        }
    }

    // AdminContentUpdateScreenshotsV1Request — Updates screenshots for a content entry
    // PUT /ugc/v1/admin/namespaces/{namespace}/contents/{contentId}/screenshots
    public class AdminContentUpdateScreenshotsV1Request
    {
        // Required
        public string ContentId { get; }
        public UgcModels.ModelsUpdateScreenshotRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminContentUpdateScreenshotsV1Request(string contentId, UgcModels.ModelsUpdateScreenshotRequest body)
        {
            ContentId = contentId;
            Body = body;
        }
    }

    // AdminContentGenerateScreenshotUploadUrlV1Request — Uploads screenshots for a content entry
    // POST /ugc/v1/admin/namespaces/{namespace}/contents/{contentId}/screenshots
    public class AdminContentGenerateScreenshotUploadUrlV1Request
    {
        // Required
        public string ContentId { get; }
        public UgcModels.ModelsCreateScreenshotRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminContentGenerateScreenshotUploadUrlV1Request(string contentId, UgcModels.ModelsCreateScreenshotRequest body)
        {
            ContentId = contentId;
            Body = body;
        }
    }

    // AdminContentDeleteScreenshotV1Request — Deletes a screenshot from a content entry
    // DELETE /ugc/v1/admin/namespaces/{namespace}/contents/{contentId}/screenshots/{screenshotId}
    public class AdminContentDeleteScreenshotV1Request
    {
        // Required
        public string ContentId { get; }
        public string ScreenshotId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminContentDeleteScreenshotV1Request(string contentId, string screenshotId)
        {
            ContentId = contentId;
            ScreenshotId = screenshotId;
        }
    }

    // AdminContentListVersionsV1Request — Lists file versions for a content entry
    // GET /ugc/v1/admin/namespaces/{namespace}/contents/{contentId}/versions
    public class AdminContentListVersionsV1Request
    {
        // Required
        public string ContentId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminContentListVersionsV1Request(string contentId)
        {
            ContentId = contentId;
        }
    }

    // AdminContentUpdateFileByShareCodeRequest — Updates UGC content in S3 by sharecode
    // PUT /ugc/v1/admin/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/s3/sharecodes/{shareCode}
    public class AdminContentUpdateFileByShareCodeRequest
    {
        // Required
        public string ChannelId { get; }
        public string ShareCode { get; }
        public string UserId { get; }
        public UgcModels.ModelsAdminUpdateContentRequestV1 Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminContentUpdateFileByShareCodeRequest(string channelId, string shareCode, string userId, UgcModels.ModelsAdminUpdateContentRequestV1 body)
        {
            ChannelId = channelId;
            ShareCode = shareCode;
            UserId = userId;
            Body = body;
        }
    }

    // AdminContentUpdateFileUserRequest — Updates UGC content in S3 for a user's channel
    // PUT /ugc/v1/admin/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/s3/{contentId}
    public class AdminContentUpdateFileUserRequest
    {
        // Required
        public string ChannelId { get; }
        public string ContentId { get; }
        public string UserId { get; }
        public UgcModels.ModelsAdminUpdateContentRequestV1 Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminContentUpdateFileUserRequest(string channelId, string contentId, string userId, UgcModels.ModelsAdminUpdateContentRequestV1 body)
        {
            ChannelId = channelId;
            ContentId = contentId;
            UserId = userId;
            Body = body;
        }
    }

    // AdminContentDeleteByShareCodeV1Request — Deletes a content entry by sharecode
    // DELETE /ugc/v1/admin/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/sharecodes/{shareCode}
    public class AdminContentDeleteByShareCodeV1Request
    {
        // Required
        public string ChannelId { get; }
        public string ShareCode { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminContentDeleteByShareCodeV1Request(string channelId, string shareCode, string userId)
        {
            ChannelId = channelId;
            ShareCode = shareCode;
            UserId = userId;
        }
    }

    // AdminContentDeleteUserV1Request — Deletes a content entry by ID
    // DELETE /ugc/v1/admin/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/{contentId}
    public class AdminContentDeleteUserV1Request
    {
        // Required
        public string ChannelId { get; }
        public string ContentId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminContentDeleteUserV1Request(string channelId, string contentId, string userId)
        {
            ChannelId = channelId;
            ContentId = contentId;
            UserId = userId;
        }
    }

    // AdminContentListUserV1Request — Lists user-generated contents for a specific user
    // GET /ugc/v1/admin/namespaces/{namespace}/users/{userId}/contents
    public class AdminContentListUserV1Request
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminContentListUserV1Request(string userId)
        {
            UserId = userId;
        }
    }

    // AdminContentUpdateVisibilityV1Request — Updates the hidden status of a user's content
    // PUT /ugc/v1/admin/namespaces/{namespace}/users/{userId}/contents/{contentId}/hide
    public class AdminContentUpdateVisibilityV1Request
    {
        // Required
        public string ContentId { get; }
        public string UserId { get; }
        public UgcModels.ModelsHideContentRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminContentUpdateVisibilityV1Request(string contentId, string userId, UgcModels.ModelsHideContentRequest body)
        {
            ContentId = contentId;
            UserId = userId;
            Body = body;
        }
    }

    // AdminContentListChannelRequest — Lists official content in a channel
    // GET /ugc/v2/admin/namespaces/{namespace}/channels/{channelId}/contents
    public class AdminContentListChannelRequest
    {
        // Required
        public string ChannelId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public string Name { get; set; }
        public long? Offset { get; set; }
        public string SortBy { get; set; }

        public AdminContentListChannelRequest(string channelId)
        {
            ChannelId = channelId;
        }
    }

    // AdminContentCreateRequest — Creates official content in a channel
    // POST /ugc/v2/admin/namespaces/{namespace}/channels/{channelId}/contents
    public class AdminContentCreateRequest
    {
        // Required
        public string ChannelId { get; }
        public UgcModels.ModelsAdminContentRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminContentCreateRequest(string channelId, UgcModels.ModelsAdminContentRequest body)
        {
            ChannelId = channelId;
            Body = body;
        }
    }

    // AdminContentDeleteRequest — Deletes an official content entry
    // DELETE /ugc/v2/admin/namespaces/{namespace}/channels/{channelId}/contents/{contentId}
    public class AdminContentDeleteRequest
    {
        // Required
        public string ChannelId { get; }
        public string ContentId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminContentDeleteRequest(string channelId, string contentId)
        {
            ChannelId = channelId;
            ContentId = contentId;
        }
    }

    // AdminContentUpdateRequest — Updates an official content entry
    // PATCH /ugc/v2/admin/namespaces/{namespace}/channels/{channelId}/contents/{contentId}
    public class AdminContentUpdateRequest
    {
        // Required
        public string ChannelId { get; }
        public string ContentId { get; }
        public UgcModels.ModelsAdminUpdateContentRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminContentUpdateRequest(string channelId, string contentId, UgcModels.ModelsAdminUpdateContentRequest body)
        {
            ChannelId = channelId;
            ContentId = contentId;
            Body = body;
        }
    }

    // AdminContentCopyRequest — Copies a content entry to another channel
    // POST /ugc/v2/admin/namespaces/{namespace}/channels/{channelId}/contents/{contentId}/copy
    public class AdminContentCopyRequest
    {
        // Required
        public string ChannelId { get; }
        public string ContentId { get; }
        public UgcModels.ModelsCopyContentRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminContentCopyRequest(string channelId, string contentId, UgcModels.ModelsCopyContentRequest body)
        {
            ChannelId = channelId;
            ContentId = contentId;
            Body = body;
        }
    }

    // AdminContentUpdateFileLocationRequest — Updates the file location for an official content entry
    // PATCH /ugc/v2/admin/namespaces/{namespace}/channels/{channelId}/contents/{contentId}/fileLocation
    public class AdminContentUpdateFileLocationRequest
    {
        // Required
        public string ChannelId { get; }
        public string ContentId { get; }
        public UgcModels.ModelsUpdateFileLocationRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminContentUpdateFileLocationRequest(string channelId, string contentId, UgcModels.ModelsUpdateFileLocationRequest body)
        {
            ChannelId = channelId;
            ContentId = contentId;
            Body = body;
        }
    }

    // AdminContentGenerateUploadUrlRequest — Generates an upload URL for an official content entry
    // PATCH /ugc/v2/admin/namespaces/{namespace}/channels/{channelId}/contents/{contentId}/uploadUrl
    public class AdminContentGenerateUploadUrlRequest
    {
        // Required
        public string ChannelId { get; }
        public string ContentId { get; }
        public UgcModels.ModelsGenerateContentUploadURLRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminContentGenerateUploadUrlRequest(string channelId, string contentId, UgcModels.ModelsGenerateContentUploadURLRequest body)
        {
            ChannelId = channelId;
            ContentId = contentId;
            Body = body;
        }
    }

    // AdminContentListRequest — Lists official content in the namespace
    // GET /ugc/v2/admin/namespaces/{namespace}/contents
    public class AdminContentListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public bool? IsOfficial { get; set; }
        public long? Limit { get; set; }
        public string Name { get; set; }
        public long? Offset { get; set; }
        public string SortBy { get; set; }
        public string SubType { get; set; }
        public List<string> Tags { get; set; }
        public string Type { get; set; }

        public AdminContentListRequest()
        {
        }
    }

    // AdminContentBulkGetRequest — Retrieves content entries by ID
    // POST /ugc/v2/admin/namespaces/{namespace}/contents/bulk
    public class AdminContentBulkGetRequest
    {
        // Required
        public UgcModels.ModelsAdminGetContentBulkRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminContentBulkGetRequest(UgcModels.ModelsAdminGetContentBulkRequest body)
        {
            Body = body;
        }
    }

    // AdminContentBulkGetByShareCodeRequest — Retrieves content entries by share code
    // POST /ugc/v2/admin/namespaces/{namespace}/contents/sharecodes/bulk
    public class AdminContentBulkGetByShareCodeRequest
    {
        // Required
        public UgcModels.ModelsGetContentBulkByShareCodesRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminContentBulkGetByShareCodeRequest(UgcModels.ModelsGetContentBulkByShareCodesRequest body)
        {
            Body = body;
        }
    }

    // AdminContentGetByShareCodeRequest — Retrieves content by sharecode
    // GET /ugc/v2/admin/namespaces/{namespace}/contents/sharecodes/{shareCode}
    public class AdminContentGetByShareCodeRequest
    {
        // Required
        public string ShareCode { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminContentGetByShareCodeRequest(string shareCode)
        {
            ShareCode = shareCode;
        }
    }

    // AdminContentGetRequest — Retrieves a content entry by ID
    // GET /ugc/v2/admin/namespaces/{namespace}/contents/{contentId}
    public class AdminContentGetRequest
    {
        // Required
        public string ContentId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminContentGetRequest(string contentId)
        {
            ContentId = contentId;
        }
    }

    // AdminContentRollbackRequest — Restores a content entry to a specific file version
    // PUT /ugc/v2/admin/namespaces/{namespace}/contents/{contentId}/rollback/{versionId}
    public class AdminContentRollbackRequest
    {
        // Required
        public string ContentId { get; }
        public string VersionId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminContentRollbackRequest(string contentId, string versionId)
        {
            ContentId = contentId;
            VersionId = versionId;
        }
    }

    // AdminContentUpdateScreenshotsRequest — Updates screenshots for an official content entry
    // PUT /ugc/v2/admin/namespaces/{namespace}/contents/{contentId}/screenshots
    public class AdminContentUpdateScreenshotsRequest
    {
        // Required
        public string ContentId { get; }
        public UgcModels.ModelsUpdateScreenshotRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminContentUpdateScreenshotsRequest(string contentId, UgcModels.ModelsUpdateScreenshotRequest body)
        {
            ContentId = contentId;
            Body = body;
        }
    }

    // AdminContentGenerateScreenshotUploadUrlRequest — Uploads screenshots for an official content entry
    // POST /ugc/v2/admin/namespaces/{namespace}/contents/{contentId}/screenshots
    public class AdminContentGenerateScreenshotUploadUrlRequest
    {
        // Required
        public string ContentId { get; }
        public UgcModels.ModelsCreateScreenshotRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminContentGenerateScreenshotUploadUrlRequest(string contentId, UgcModels.ModelsCreateScreenshotRequest body)
        {
            ContentId = contentId;
            Body = body;
        }
    }

    // AdminContentDeleteScreenshotRequest — Deletes a screenshot from a content entry
    // DELETE /ugc/v2/admin/namespaces/{namespace}/contents/{contentId}/screenshots/{screenshotId}
    public class AdminContentDeleteScreenshotRequest
    {
        // Required
        public string ContentId { get; }
        public string ScreenshotId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminContentDeleteScreenshotRequest(string contentId, string screenshotId)
        {
            ContentId = contentId;
            ScreenshotId = screenshotId;
        }
    }

    // AdminContentListVersionsRequest — Lists file versions for a content entry
    // GET /ugc/v2/admin/namespaces/{namespace}/contents/{contentId}/versions
    public class AdminContentListVersionsRequest
    {
        // Required
        public string ContentId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminContentListVersionsRequest(string contentId)
        {
            ContentId = contentId;
        }
    }

    // AdminContentUpdateByShareCodeRequest — Updates official content in S3 by sharecode
    // PUT /ugc/v2/admin/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/s3/sharecodes/{shareCode}
    public class AdminContentUpdateByShareCodeRequest
    {
        // Required
        public string ChannelId { get; }
        public string ShareCode { get; }
        public string UserId { get; }
        public UgcModels.ModelsAdminUpdateContentRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminContentUpdateByShareCodeRequest(string channelId, string shareCode, string userId, UgcModels.ModelsAdminUpdateContentRequest body)
        {
            ChannelId = channelId;
            ShareCode = shareCode;
            UserId = userId;
            Body = body;
        }
    }

    // AdminContentDeleteByShareCodeRequest — Deletes an official content entry by sharecode
    // DELETE /ugc/v2/admin/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/sharecodes/{shareCode}
    public class AdminContentDeleteByShareCodeRequest
    {
        // Required
        public string ChannelId { get; }
        public string ShareCode { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminContentDeleteByShareCodeRequest(string channelId, string shareCode, string userId)
        {
            ChannelId = channelId;
            ShareCode = shareCode;
            UserId = userId;
        }
    }

    // AdminContentDeleteUserRequest — Deletes a user content entry
    // DELETE /ugc/v2/admin/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/{contentId}
    public class AdminContentDeleteUserRequest
    {
        // Required
        public string ChannelId { get; }
        public string ContentId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminContentDeleteUserRequest(string channelId, string contentId, string userId)
        {
            ChannelId = channelId;
            ContentId = contentId;
            UserId = userId;
        }
    }

    // AdminContentUpdateUserRequest — Updates a user content entry
    // PATCH /ugc/v2/admin/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/{contentId}
    public class AdminContentUpdateUserRequest
    {
        // Required
        public string ChannelId { get; }
        public string ContentId { get; }
        public string UserId { get; }
        public UgcModels.ModelsAdminUpdateContentRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminContentUpdateUserRequest(string channelId, string contentId, string userId, UgcModels.ModelsAdminUpdateContentRequest body)
        {
            ChannelId = channelId;
            ContentId = contentId;
            UserId = userId;
            Body = body;
        }
    }

    // AdminContentUpdateFileLocationUserRequest — Updates the file location for a user content entry
    // PATCH /ugc/v2/admin/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/{contentId}/fileLocation
    public class AdminContentUpdateFileLocationUserRequest
    {
        // Required
        public string ChannelId { get; }
        public string ContentId { get; }
        public string UserId { get; }
        public UgcModels.ModelsUpdateFileLocationRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminContentUpdateFileLocationUserRequest(string channelId, string contentId, string userId, UgcModels.ModelsUpdateFileLocationRequest body)
        {
            ChannelId = channelId;
            ContentId = contentId;
            UserId = userId;
            Body = body;
        }
    }

    // AdminContentGenerateUserUploadUrlRequest — Generates an upload URL for a user content entry
    // PATCH /ugc/v2/admin/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/{contentId}/uploadUrl
    public class AdminContentGenerateUserUploadUrlRequest
    {
        // Required
        public string ChannelId { get; }
        public string ContentId { get; }
        public string UserId { get; }
        public UgcModels.ModelsGenerateContentUploadURLRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminContentGenerateUserUploadUrlRequest(string channelId, string contentId, string userId, UgcModels.ModelsGenerateContentUploadURLRequest body)
        {
            ChannelId = channelId;
            ContentId = contentId;
            UserId = userId;
            Body = body;
        }
    }

    // AdminContentListUserRequest — Lists content created by a user
    // GET /ugc/v2/admin/namespaces/{namespace}/users/{userId}/contents
    public class AdminContentListUserRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string SortBy { get; set; }

        public AdminContentListUserRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminContentUpdateVisibilityRequest — Sets the visibility of a user content entry
    // PUT /ugc/v2/admin/namespaces/{namespace}/users/{userId}/contents/{contentId}/hide
    public class AdminContentUpdateVisibilityRequest
    {
        // Required
        public string ContentId { get; }
        public string UserId { get; }
        public UgcModels.ModelsHideContentRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminContentUpdateVisibilityRequest(string contentId, string userId, UgcModels.ModelsHideContentRequest body)
        {
            ContentId = contentId;
            UserId = userId;
            Body = body;
        }
    }


    // AdminContentResource — admin-scoped content operations.
    public class AdminContentResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminContentResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Uploads UGC content to S3 for a channel</summary>
        /// <remarks>
        /// <para>Uploads UGC content to S3 for the specified channel and creates the content record. The `contentType` field sets the Content-Type header for the S3 presigned upload URL; if omitted, the service uses `fileExtension` instead. The `shareCode`, if provided, must be 7 characters using only `abcdefhkpqrstuxyz`.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENT [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>channelId: Unique identifier of the channel to upload content to.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GenerateFileUploadUrl — Uploads UGC content to S3 for a channel
        // POST /ugc/v1/admin/namespaces/{namespace}/channels/{channelId}/contents/s3
        public async Task<UgcModels.ModelsCreateContentResponseV1> GenerateFileUploadUrlAsync(
            AdminContentGenerateFileUploadUrlRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/channels/{channelId}/contents/s3")
                .WithPathParam("channelId", req.ChannelId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsCreateContentResponseV1>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates UGC content in S3 for a channel</summary>
        /// <remarks>
        /// <para>Updates UGC content in S3 for the specified channel. To replace the content file, set `updateContentFile` to `true` and upload via the URL in `payloadURL.url`. The `contentType` field sets the Content-Type header for the S3 presigned upload URL; if omitted, the service uses `fileExtension`. The `shareCode`, if provided, must be at most 7 characters using only `abcdefhkpqrstuxyz`.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>channelId: Unique identifier of the channel containing the content.</description></item>
        /// <item><description>contentId: Unique identifier of the content to update.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateFile — Updates UGC content in S3 for a channel
        // PUT /ugc/v1/admin/namespaces/{namespace}/channels/{channelId}/contents/s3/{contentId}
        public async Task<UgcModels.ModelsCreateContentResponseV1> UpdateFileAsync(
            AdminContentUpdateFileRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/channels/{channelId}/contents/s3/{contentId}")
                .WithPathParam("channelId", req.ChannelId)
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsCreateContentResponseV1>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Searches contents within a channel</summary>
        /// <remarks>
        /// <para>Searches UGC content within a channel. Supports advanced tag filtering with `&amp;` (AND) and `|` (OR) operators and parentheses for priority; for example, `tags=red&amp;(animal|wild)`. AND takes precedence over OR when parentheses are absent. Operands may be alphanumeric, underscore `_`, or dash `-`; operators are `&amp;`, `|`, `(`, `)`. Tag values must be URL-encoded. Use `limit` and `offset` to paginate results.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:*:CONTENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>channelId: Unique identifier of the channel to search within.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>creator: Creator name</description></item>
        /// <item><description>ishidden: Set to true to list only hidden contents, false to list only non-hidden contents</description></item>
        /// <item><description>isofficial: Filter only official contents (boolean)</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>name: Content name</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>orderby: Sorting order: asc, desc. default=desc</description></item>
        /// <item><description>sortby: Sorting criteria: name,download,like,date,updatedTime. default=date</description></item>
        /// <item><description>subtype: Content subtype</description></item>
        /// <item><description>tags: Content tag</description></item>
        /// <item><description>type: Content type</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // SearchChannel — Searches contents within a channel
        // GET /ugc/v1/admin/namespaces/{namespace}/channels/{channelId}/contents/search
        public async Task<UgcModels.ModelsPaginatedContentDownloadResponseV1> SearchChannelAsync(
            AdminContentSearchChannelRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/channels/{channelId}/contents/search")
                .WithPathParam("channelId", req.ChannelId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("creator", req.Creator)
                .WithQueryParamOptional("ishidden", req.Ishidden)
                .WithQueryParamOptional("isofficial", req.Isofficial)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("name", req.Name)
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("orderby", req.Orderby)
                .WithQueryParamOptional("sortby", req.Sortby)
                .WithQueryParamOptional("subtype", req.Subtype)
                .WithQueryParamOptional("tags", req.Tags)
                .WithQueryParamOptional("type", req.Type)
                .WithQueryParamOptional("userId", req.UserId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsPaginatedContentDownloadResponseV1>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a content entry from a channel</summary>
        /// <remarks>
        /// <para>Deletes a content entry from the specified channel, including its associated likes.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENT [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>channelId: Unique identifier of the channel containing the content.</description></item>
        /// <item><description>contentId: Unique identifier of the content to delete.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use DeleteAsync() instead. This is API v1, an older version kept for compatibility.")]
        // DeleteV1 — Deletes a content entry from a channel
        // DELETE /ugc/v1/admin/namespaces/{namespace}/channels/{channelId}/contents/{contentId}
        public async Task DeleteV1Async(
            AdminContentDeleteV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/channels/{channelId}/contents/{contentId}")
                .WithPathParam("channelId", req.ChannelId)
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Lists user-generated contents in a namespace</summary>
        /// <remarks>
        /// <para>Lists UGC entries in the namespace. Use `limit` and `offset` to paginate results.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use ListAsync() instead. This is API v1, an older version kept for compatibility.")]
        // ListV1 — Lists user-generated contents in a namespace
        // GET /ugc/v1/admin/namespaces/{namespace}/contents
        public async Task<UgcModels.ModelsPaginatedContentDownloadResponseV1> ListV1Async(
            AdminContentListV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/contents")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsPaginatedContentDownloadResponseV1>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves content entries by ID</summary>
        /// <remarks>
        /// <para>Retrieves up to 100 content entries by their IDs in a single request.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:*:CONTENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use BulkGetAsync() instead. This is API v1, an older version kept for compatibility.")]
        // BulkGetV1 — Retrieves content entries by ID
        // POST /ugc/v1/admin/namespaces/{namespace}/contents/bulk
        public async Task<List<UgcModels.ModelsContentDownloadResponseV1>> BulkGetV1Async(
            AdminContentBulkGetV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/contents/bulk")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<UgcModels.ModelsContentDownloadResponseV1>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Searches contents in a namespace</summary>
        /// <remarks>
        /// <para>Searches UGC content in the namespace. Supports advanced tag filtering with `&amp;` (AND) and `|` (OR) operators and parentheses for priority; for example, `tags=red&amp;(animal|wild)`. AND takes precedence over OR when parentheses are absent. Operands may be alphanumeric, underscore `_`, or dash `-`; operators are `&amp;`, `|`, `(`, `)`. Tag values must be URL-encoded. Use `limit` and `offset` to paginate results.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:*:CONTENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>creator: Creator name</description></item>
        /// <item><description>ishidden: Set to true to list only hidden contents, false to list only non-hidden contents</description></item>
        /// <item><description>isofficial: Filter only official contents  (boolean)</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>name: Content name</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>orderby: Sorting order: asc, desc. default=desc</description></item>
        /// <item><description>sortby: Sorting criteria: name,download,like,date,updatedTime. default=date</description></item>
        /// <item><description>subtype: Content subtype</description></item>
        /// <item><description>tags: Content tag</description></item>
        /// <item><description>type: Content type</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Search — Searches contents in a namespace
        // GET /ugc/v1/admin/namespaces/{namespace}/contents/search
        public async Task<UgcModels.ModelsPaginatedContentDownloadResponseV1> SearchAsync(
            AdminContentSearchRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/contents/search")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("creator", req.Creator)
                .WithQueryParamOptional("ishidden", req.Ishidden)
                .WithQueryParamOptional("isofficial", req.Isofficial)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("name", req.Name)
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("orderby", req.Orderby)
                .WithQueryParamOptional("sortby", req.Sortby)
                .WithQueryParamOptional("subtype", req.Subtype)
                .WithQueryParamOptional("tags", req.Tags)
                .WithQueryParamOptional("type", req.Type)
                .WithQueryParamOptional("userId", req.UserId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsPaginatedContentDownloadResponseV1>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves content entries by share code</summary>
        /// <remarks>
        /// <para>Retrieves up to 100 content entries by their sharecodes in a single request.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:*:CONTENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use BulkGetByShareCodeAsync() instead. This is API v1, an older version kept for compatibility.")]
        // BulkGetByShareCodeV1 — Retrieves content entries by share code
        // POST /ugc/v1/admin/namespaces/{namespace}/contents/sharecodes/bulk
        public async Task<List<UgcModels.ModelsContentDownloadResponseV1>> BulkGetByShareCodeV1Async(
            AdminContentBulkGetByShareCodeV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/contents/sharecodes/bulk")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<UgcModels.ModelsContentDownloadResponseV1>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a content entry by its sharecode</summary>
        /// <remarks>
        /// <para>Retrieves a UGC content entry using its sharecode.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:*:CONTENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>shareCode: Content sharecode</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use GetByShareCodeAsync() instead. This is API v1, an older version kept for compatibility.")]
        // GetByShareCodeV1 — Retrieves a content entry by its sharecode
        // GET /ugc/v1/admin/namespaces/{namespace}/contents/sharecodes/{shareCode}
        public async Task<UgcModels.ModelsContentDownloadResponseV1> GetByShareCodeV1Async(
            AdminContentGetByShareCodeV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/contents/sharecodes/{shareCode}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("shareCode", req.ShareCode)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsContentDownloadResponseV1>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a content entry by ID</summary>
        /// <remarks>
        /// <para>Retrieves a UGC content entry by its ID.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:*:CONTENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>contentId: Unique identifier of the content to retrieve.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use GetAsync() instead. This is API v1, an older version kept for compatibility.")]
        // GetV1 — Retrieves a content entry by ID
        // GET /ugc/v1/admin/namespaces/{namespace}/contents/{contentId}
        public async Task<UgcModels.ModelsContentDownloadResponseV1> GetV1Async(
            AdminContentGetV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/contents/{contentId}")
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsContentDownloadResponseV1>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves the preview for a content entry</summary>
        /// <remarks>
        /// <para>Retrieves the preview for a UGC content entry. Preview is a legacy feature; use Screenshots for a better content preview experience.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:*:CONTENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>contentId: Unique identifier of the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetPreview — Retrieves the preview for a content entry
        // GET /ugc/v1/admin/namespaces/{namespace}/contents/{contentId}/preview
        public async Task<UgcModels.ModelsGetContentPreviewResponse> GetPreviewAsync(
            AdminContentGetPreviewRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/contents/{contentId}/preview")
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsGetContentPreviewResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Restores a content entry to a previous file version</summary>
        /// <remarks>
        /// <para>Rolls back a content entry's file to the specified previous version.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>contentId: Unique identifier of the content to roll back.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>versionId: Unique identifier of the version to restore.</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use RollbackAsync() instead. This is API v1, an older version kept for compatibility.")]
        // RollbackV1 — Restores a content entry to a previous file version
        // PUT /ugc/v1/admin/namespaces/{namespace}/contents/{contentId}/rollback/{versionId}
        public async Task<UgcModels.ModelsContentDownloadResponseV1> RollbackV1Async(
            AdminContentRollbackV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/contents/{contentId}/rollback/{versionId}")
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("versionId", req.VersionId)
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsContentDownloadResponseV1>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates screenshots for a content entry</summary>
        /// <remarks>
        /// <para>Updates screenshots for the specified content. Screenshot descriptions must not exceed 1024 characters.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>contentId: Unique identifier of the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use UpdateScreenshotsAsync() instead. This is API v1, an older version kept for compatibility.")]
        // UpdateScreenshotsV1 — Updates screenshots for a content entry
        // PUT /ugc/v1/admin/namespaces/{namespace}/contents/{contentId}/screenshots
        public async Task<UgcModels.ModelsUpdateScreenshotResponse> UpdateScreenshotsV1Async(
            AdminContentUpdateScreenshotsV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/contents/{contentId}/screenshots")
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsUpdateScreenshotResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Uploads screenshots for a content entry</summary>
        /// <remarks>
        /// <para>Uploads screenshots for the specified content. Provide all fields except `contentType`, which sets the Content-Type header for the presigned upload URL; if omitted, the service uses `fileExtension`. Supported file extensions: `pjp`, `jpg`, `jpeg`, `jfif`, `bmp`, `png`. Screenshot descriptions must not exceed 1024 characters.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENT [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>contentId: Unique identifier of the content to add screenshots to.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use GenerateScreenshotUploadUrlAsync() instead. This is API v1, an older version kept for compatibility.")]
        // GenerateScreenshotUploadUrlV1 — Uploads screenshots for a content entry
        // POST /ugc/v1/admin/namespaces/{namespace}/contents/{contentId}/screenshots
        public async Task<UgcModels.ModelsCreateScreenshotResponse> GenerateScreenshotUploadUrlV1Async(
            AdminContentGenerateScreenshotUploadUrlV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/contents/{contentId}/screenshots")
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsCreateScreenshotResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a screenshot from a content entry</summary>
        /// <remarks>
        /// <para>Delete existing screenshot from a content</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENT [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>contentId: Unique identifier of the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>screenshotId: Unique identifier of the screenshot to delete.</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use DeleteScreenshotAsync() instead. This is API v1, an older version kept for compatibility.")]
        // DeleteScreenshotV1 — Deletes a screenshot from a content entry
        // DELETE /ugc/v1/admin/namespaces/{namespace}/contents/{contentId}/screenshots/{screenshotId}
        public async Task DeleteScreenshotV1Async(
            AdminContentDeleteScreenshotV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/contents/{contentId}/screenshots/{screenshotId}")
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("screenshotId", req.ScreenshotId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Lists file versions for a content entry</summary>
        /// <remarks>
        /// <para>Lists file versions for the specified content. The service creates a version on content creation and on each update where `updateContentFile` is `true`. Returns only the 10 most recent versions.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>contentId: Unique identifier of the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use ListVersionsAsync() instead. This is API v1, an older version kept for compatibility.")]
        // ListVersionsV1 — Lists file versions for a content entry
        // GET /ugc/v1/admin/namespaces/{namespace}/contents/{contentId}/versions
        public async Task<UgcModels.ModelsListContentVersionsResponse> ListVersionsV1Async(
            AdminContentListVersionsV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/contents/{contentId}/versions")
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsListContentVersionsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates UGC content in S3 by sharecode</summary>
        /// <remarks>
        /// <para>Updates UGC content in S3 identified by its share code. To replace the content file, set `updateContentFile` to `true` and upload via the URL in `payloadURL.url`. The `contentType` field sets the Content-Type header for the S3 presigned upload URL; if omitted, the service uses `fileExtension`.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>channelId: Unique identifier of the channel containing the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>shareCode: Sharecode identifying the content to update.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // UpdateFileByShareCode — Updates UGC content in S3 by sharecode
        // PUT /ugc/v1/admin/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/s3/sharecodes/{shareCode}
        public async Task<UgcModels.ModelsCreateContentResponseV1> UpdateFileByShareCodeAsync(
            AdminContentUpdateFileByShareCodeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/s3/sharecodes/{shareCode}")
                .WithPathParam("channelId", req.ChannelId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("shareCode", req.ShareCode)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsCreateContentResponseV1>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates UGC content in S3 for a user's channel</summary>
        /// <remarks>
        /// <para>Updates UGC content in S3 for the specified user's channel. To replace the content file, set `updateContentFile` to `true` and upload via the URL in `payloadURL.url`. The `contentType` field sets the Content-Type header for the S3 presigned upload URL; if omitted, the service uses `fileExtension`. The `shareCode`, if provided, must be at most 7 characters using only `abcdefhkpqrstuxyz`.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>channelId: Unique identifier of the channel containing the content.</description></item>
        /// <item><description>contentId: Unique identifier of the content to update.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // UpdateFileUser — Updates UGC content in S3 for a user's channel
        // PUT /ugc/v1/admin/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/s3/{contentId}
        public async Task<UgcModels.ModelsCreateContentResponseV1> UpdateFileUserAsync(
            AdminContentUpdateFileUserRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/s3/{contentId}")
                .WithPathParam("channelId", req.ChannelId)
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsCreateContentResponseV1>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a content entry by sharecode</summary>
        /// <remarks>
        /// <para>Deletes a content entry identified by its sharecode, including its associated likes.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENT [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>channelId: Unique identifier of the channel containing the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>shareCode: Sharecode of the content to delete.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use DeleteByShareCodeAsync() instead. This is API v1, an older version kept for compatibility.")]
        // DeleteByShareCodeV1 — Deletes a content entry by sharecode
        // DELETE /ugc/v1/admin/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/sharecodes/{shareCode}
        public async Task DeleteByShareCodeV1Async(
            AdminContentDeleteByShareCodeV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/sharecodes/{shareCode}")
                .WithPathParam("channelId", req.ChannelId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("shareCode", req.ShareCode)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Deletes a content entry by ID</summary>
        /// <remarks>
        /// <para>Deletes a content entry by its ID, including its associated likes.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENT [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>channelId: Unique identifier of the channel containing the content.</description></item>
        /// <item><description>contentId: Unique identifier of the content to delete.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use DeleteUserAsync() instead. This is API v1, an older version kept for compatibility.")]
        // DeleteUserV1 — Deletes a content entry by ID
        // DELETE /ugc/v1/admin/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/{contentId}
        public async Task DeleteUserV1Async(
            AdminContentDeleteUserV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/{contentId}")
                .WithPathParam("channelId", req.ChannelId)
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Lists user-generated contents for a specific user</summary>
        /// <remarks>
        /// <para>Lists UGC entries for the specified user. Use `limit` and `offset` to paginate results.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use ListUserAsync() instead. This is API v1, an older version kept for compatibility.")]
        // ListUserV1 — Lists user-generated contents for a specific user
        // GET /ugc/v1/admin/namespaces/{namespace}/users/{userId}/contents
        public async Task<UgcModels.ModelsPaginatedContentDownloadResponseV1> ListUserV1Async(
            AdminContentListUserV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/users/{userId}/contents")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsPaginatedContentDownloadResponseV1>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the hidden status of a user's content</summary>
        /// <remarks>
        /// <para>Updates the hidden status of the specified content, toggling its visibility in listings.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>contentId: Unique identifier of the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use UpdateVisibilityAsync() instead. This is API v1, an older version kept for compatibility.")]
        // UpdateVisibilityV1 — Updates the hidden status of a user's content
        // PUT /ugc/v1/admin/namespaces/{namespace}/users/{userId}/contents/{contentId}/hide
        public async Task<UgcModels.ModelsCreateContentResponseV1> UpdateVisibilityV1Async(
            AdminContentUpdateVisibilityV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/ugc/v1/admin/namespaces/{namespace}/users/{userId}/contents/{contentId}/hide")
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsCreateContentResponseV1>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists official content in a channel</summary>
        /// <remarks>
        /// <para>Lists official content entries in a channel. Supports offset-based pagination using the offset and limit parameters.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>channelId: Unique identifier for the channel.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>name: Content name</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Available values: 				- *createdTime* 				- *createdTime:desc* 				- *createdTime:asc* 				- *updatedTime* 				- *updatedTime:desc* 				- *updatedTime:asc*</description></item>
        /// </list>
        /// </remarks>
        // ListChannel — Lists official content in a channel
        // GET /ugc/v2/admin/namespaces/{namespace}/channels/{channelId}/contents
        public async Task<UgcModels.ModelsPaginatedContentDownloadResponse> ListChannelAsync(
            AdminContentListChannelRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v2/admin/namespaces/{namespace}/channels/{channelId}/contents")
                .WithPathParam("channelId", req.ChannelId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("name", req.Name)
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsPaginatedContentDownloadResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates official content in a channel</summary>
        /// <remarks>
        /// <para>Create official content</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENT [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>channelId: Unique identifier for the channel.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates official content in a channel
        // POST /ugc/v2/admin/namespaces/{namespace}/channels/{channelId}/contents
        public async Task<UgcModels.ModelsCreateContentResponse> CreateAsync(
            AdminContentCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/ugc/v2/admin/namespaces/{namespace}/channels/{channelId}/contents")
                .WithPathParam("channelId", req.ChannelId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsCreateContentResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes an official content entry</summary>
        /// <remarks>
        /// <para>Delete existing official content</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENT [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>channelId: Unique identifier for the channel.</description></item>
        /// <item><description>contentId: Unique identifier for the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes an official content entry
        // DELETE /ugc/v2/admin/namespaces/{namespace}/channels/{channelId}/contents/{contentId}
        public async Task DeleteAsync(
            AdminContentDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/ugc/v2/admin/namespaces/{namespace}/channels/{channelId}/contents/{contentId}")
                .WithPathParam("channelId", req.ChannelId)
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Updates an official content entry</summary>
        /// <remarks>
        /// <para>Update existing official content</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>channelId: Unique identifier for the channel.</description></item>
        /// <item><description>contentId: Unique identifier for the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates an official content entry
        // PATCH /ugc/v2/admin/namespaces/{namespace}/channels/{channelId}/contents/{contentId}
        public async Task<UgcModels.ModelsUpdateContentResponse> UpdateAsync(
            AdminContentUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/ugc/v2/admin/namespaces/{namespace}/channels/{channelId}/contents/{contentId}")
                .WithPathParam("channelId", req.ChannelId)
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsUpdateContentResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Copies a content entry to another channel</summary>
        /// <remarks>
        /// <para>Copy existing content from source channel to target channel.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:*:CONTENT [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>channelId: Source channel id</description></item>
        /// <item><description>contentId: Source content id</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Copy — Copies a content entry to another channel
        // POST /ugc/v2/admin/namespaces/{namespace}/channels/{channelId}/contents/{contentId}/copy
        public async Task<UgcModels.ModelsContentDownloadResponse> CopyAsync(
            AdminContentCopyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/ugc/v2/admin/namespaces/{namespace}/channels/{channelId}/contents/{contentId}/copy")
                .WithPathParam("channelId", req.ChannelId)
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsContentDownloadResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the file location for an official content entry</summary>
        /// <remarks>
        /// <para>Commits the file location for an official content entry after uploading via the generated upload URL.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>channelId: Unique identifier for the channel.</description></item>
        /// <item><description>contentId: Unique identifier for the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateFileLocation — Updates the file location for an official content entry
        // PATCH /ugc/v2/admin/namespaces/{namespace}/channels/{channelId}/contents/{contentId}/fileLocation
        public async Task<UgcModels.ModelsUpdateContentResponse> UpdateFileLocationAsync(
            AdminContentUpdateFileLocationRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/ugc/v2/admin/namespaces/{namespace}/channels/{channelId}/contents/{contentId}/fileLocation")
                .WithPathParam("channelId", req.ChannelId)
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsUpdateContentResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Generates an upload URL for an official content entry</summary>
        /// <remarks>
        /// <para>Generate official content upload URL</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>channelId: Unique identifier for the channel.</description></item>
        /// <item><description>contentId: Unique identifier for the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GenerateUploadUrl — Generates an upload URL for an official content entry
        // PATCH /ugc/v2/admin/namespaces/{namespace}/channels/{channelId}/contents/{contentId}/uploadUrl
        public async Task<UgcModels.ModelsGenerateContentUploadURLResponse> GenerateUploadUrlAsync(
            AdminContentGenerateUploadUrlRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/ugc/v2/admin/namespaces/{namespace}/channels/{channelId}/contents/{contentId}/uploadUrl")
                .WithPathParam("channelId", req.ChannelId)
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsGenerateContentUploadURLResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists official content in the namespace</summary>
        /// <remarks>
        /// <para>Lists all official content across the namespace. Supports offset-based pagination using offset and limit. For advanced tag filtering, use &amp; for AND, | for OR, and ( ) for grouping. Operator precedence: AND &gt; OR. Allowed operand characters: alphanumeric, underscore, and dash. Tag values must be URL-encoded.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>isOfficial: Filter by is official</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>name: Filter by content name</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Sort order of query result available value:  - *createdTime* - *createdTime:desc* - *createdTime:asc* - *download* - *download:desc*  - *download:asc* - *name*  - *name:desc*  - *name:asc* - *updatedTime* - *updatedTime:desc*  - *updatedTime:asc*</description></item>
        /// <item><description>subType: Filter by content subType</description></item>
        /// <item><description>tags: Content tag</description></item>
        /// <item><description>type: Filter by content type</description></item>
        /// </list>
        /// </remarks>
        // List — Lists official content in the namespace
        // GET /ugc/v2/admin/namespaces/{namespace}/contents
        public async Task<UgcModels.ModelsPaginatedContentDownloadResponse> ListAsync(
            AdminContentListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v2/admin/namespaces/{namespace}/contents")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("isOfficial", req.IsOfficial?.ToString().ToLower())
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("name", req.Name)
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .WithQueryParamOptional("subType", req.SubType)
                .WithQueryParamOptional("tags", req.Tags)
                .WithQueryParamOptional("type", req.Type)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsPaginatedContentDownloadResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves content entries by ID</summary>
        /// <remarks>
        /// <para>Retrieves up to 100 content entries per request.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:*:CONTENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkGet — Retrieves content entries by ID
        // POST /ugc/v2/admin/namespaces/{namespace}/contents/bulk
        public async Task<List<UgcModels.ModelsContentDownloadResponse>> BulkGetAsync(
            AdminContentBulkGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/ugc/v2/admin/namespaces/{namespace}/contents/bulk")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<UgcModels.ModelsContentDownloadResponse>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves content entries by share code</summary>
        /// <remarks>
        /// <para>Retrieves up to 100 content entries per request.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:*:CONTENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkGetByShareCode — Retrieves content entries by share code
        // POST /ugc/v2/admin/namespaces/{namespace}/contents/sharecodes/bulk
        public async Task<List<UgcModels.ModelsContentDownloadResponse>> BulkGetByShareCodeAsync(
            AdminContentBulkGetByShareCodeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/ugc/v2/admin/namespaces/{namespace}/contents/sharecodes/bulk")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<UgcModels.ModelsContentDownloadResponse>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves content by sharecode</summary>
        /// <remarks>
        /// <para>Get content by share code</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:*:CONTENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>shareCode: Content sharecode</description></item>
        /// </list>
        /// </remarks>
        // GetByShareCode — Retrieves content by sharecode
        // GET /ugc/v2/admin/namespaces/{namespace}/contents/sharecodes/{shareCode}
        public async Task<UgcModels.ModelsContentDownloadResponse> GetByShareCodeAsync(
            AdminContentGetByShareCodeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v2/admin/namespaces/{namespace}/contents/sharecodes/{shareCode}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("shareCode", req.ShareCode)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsContentDownloadResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a content entry by ID</summary>
        /// <remarks>
        /// <para>Get content by content ID</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:*:CONTENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>contentId: Unique identifier for the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a content entry by ID
        // GET /ugc/v2/admin/namespaces/{namespace}/contents/{contentId}
        public async Task<UgcModels.ModelsContentDownloadResponse> GetAsync(
            AdminContentGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v2/admin/namespaces/{namespace}/contents/{contentId}")
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsContentDownloadResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Restores a content entry to a specific file version</summary>
        /// <remarks>
        /// <para>Restores a content entry to a specified file version.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>contentId: Unique identifier for the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>versionId: Unique identifier for the file version to restore.</description></item>
        /// </list>
        /// </remarks>
        // Rollback — Restores a content entry to a specific file version
        // PUT /ugc/v2/admin/namespaces/{namespace}/contents/{contentId}/rollback/{versionId}
        public async Task<UgcModels.ModelsContentDownloadResponseV1> RollbackAsync(
            AdminContentRollbackRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/ugc/v2/admin/namespaces/{namespace}/contents/{contentId}/rollback/{versionId}")
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("versionId", req.VersionId)
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsContentDownloadResponseV1>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates screenshots for an official content entry</summary>
        /// <remarks>
        /// <para>Updates screenshots for an official content entry. Screenshot descriptions must not exceed 1024 characters.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>contentId: Unique identifier for the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateScreenshots — Updates screenshots for an official content entry
        // PUT /ugc/v2/admin/namespaces/{namespace}/contents/{contentId}/screenshots
        public async Task<UgcModels.ModelsUpdateScreenshotResponse> UpdateScreenshotsAsync(
            AdminContentUpdateScreenshotsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/ugc/v2/admin/namespaces/{namespace}/contents/{contentId}/screenshots")
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsUpdateScreenshotResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Uploads screenshots for an official content entry</summary>
        /// <remarks>
        /// <para>Uploads screenshots for an official content entry. The `contentType` field sets the Content-Type header for upload; if omitted, the service uses `fileExtension`. Supported file extensions: `pjp`, `jpg`, `jpeg`, `jfif`, `bmp`, `png`. Screenshot descriptions must not exceed 1024 characters.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENT [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>contentId: Unique identifier for the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GenerateScreenshotUploadUrl — Uploads screenshots for an official content entry
        // POST /ugc/v2/admin/namespaces/{namespace}/contents/{contentId}/screenshots
        public async Task<UgcModels.ModelsCreateScreenshotResponse> GenerateScreenshotUploadUrlAsync(
            AdminContentGenerateScreenshotUploadUrlRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/ugc/v2/admin/namespaces/{namespace}/contents/{contentId}/screenshots")
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsCreateScreenshotResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a screenshot from a content entry</summary>
        /// <remarks>
        /// <para>Delete screenshot from a content</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENT [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>contentId: Unique identifier for the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>screenshotId: Unique identifier for the screenshot.</description></item>
        /// </list>
        /// </remarks>
        // DeleteScreenshot — Deletes a screenshot from a content entry
        // DELETE /ugc/v2/admin/namespaces/{namespace}/contents/{contentId}/screenshots/{screenshotId}
        public async Task DeleteScreenshotAsync(
            AdminContentDeleteScreenshotRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/ugc/v2/admin/namespaces/{namespace}/contents/{contentId}/screenshots/{screenshotId}")
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("screenshotId", req.ScreenshotId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Lists file versions for a content entry</summary>
        /// <remarks>
        /// <para>Lists file versions for a content entry. The service creates a version each time a user uploads content with `updateContentFile` set to `true`. Returns up to the 10 most recent versions.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>contentId: Unique identifier for the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ListVersions — Lists file versions for a content entry
        // GET /ugc/v2/admin/namespaces/{namespace}/contents/{contentId}/versions
        public async Task<UgcModels.ModelsListContentVersionsResponse> ListVersionsAsync(
            AdminContentListVersionsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v2/admin/namespaces/{namespace}/contents/{contentId}/versions")
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsListContentVersionsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates official content in S3 by sharecode</summary>
        /// <remarks>
        /// <para>*shareCode* format should follows:</para>
        /// <para>"Max length: 7</para>
        /// <para>"Available characters: abcdefhkpqrstuxyz</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>channelId: Unique identifier for the channel.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>shareCode: Share code identifying the content to update.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // UpdateByShareCode — Updates official content in S3 by sharecode
        // PUT /ugc/v2/admin/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/s3/sharecodes/{shareCode}
        public async Task<UgcModels.ModelsCreateContentResponse> UpdateByShareCodeAsync(
            AdminContentUpdateByShareCodeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/ugc/v2/admin/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/s3/sharecodes/{shareCode}")
                .WithPathParam("channelId", req.ChannelId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("shareCode", req.ShareCode)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsCreateContentResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes an official content entry by sharecode</summary>
        /// <remarks>
        /// <para>Delete content by share code</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENT [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>channelId: Unique identifier for the channel.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>shareCode: Share code identifying the content to delete.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // DeleteByShareCode — Deletes an official content entry by sharecode
        // DELETE /ugc/v2/admin/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/sharecodes/{shareCode}
        public async Task DeleteByShareCodeAsync(
            AdminContentDeleteByShareCodeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/ugc/v2/admin/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/sharecodes/{shareCode}")
                .WithPathParam("channelId", req.ChannelId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("shareCode", req.ShareCode)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Deletes a user content entry</summary>
        /// <remarks>
        /// <para>Delete user content by content ID</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENT [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>channelId: Unique identifier for the channel.</description></item>
        /// <item><description>contentId: Unique identifier for the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // DeleteUser — Deletes a user content entry
        // DELETE /ugc/v2/admin/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/{contentId}
        public async Task DeleteUserAsync(
            AdminContentDeleteUserRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/ugc/v2/admin/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/{contentId}")
                .WithPathParam("channelId", req.ChannelId)
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Updates a user content entry</summary>
        /// <remarks>
        /// <para>Update existing user content</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>channelId: Unique identifier for the channel.</description></item>
        /// <item><description>contentId: Unique identifier for the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // UpdateUser — Updates a user content entry
        // PATCH /ugc/v2/admin/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/{contentId}
        public async Task<UgcModels.ModelsUpdateContentResponse> UpdateUserAsync(
            AdminContentUpdateUserRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/ugc/v2/admin/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/{contentId}")
                .WithPathParam("channelId", req.ChannelId)
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsUpdateContentResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the file location for a user content entry</summary>
        /// <remarks>
        /// <para>Commits the file location for a user content entry after uploading via the generated upload URL.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>channelId: Unique identifier for the channel.</description></item>
        /// <item><description>contentId: Unique identifier for the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // UpdateFileLocationUser — Updates the file location for a user content entry
        // PATCH /ugc/v2/admin/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/{contentId}/fileLocation
        public async Task<UgcModels.ModelsUpdateContentResponse> UpdateFileLocationUserAsync(
            AdminContentUpdateFileLocationUserRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/ugc/v2/admin/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/{contentId}/fileLocation")
                .WithPathParam("channelId", req.ChannelId)
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsUpdateContentResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Generates an upload URL for a user content entry</summary>
        /// <remarks>
        /// <para>Generate user content upload URL</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>channelId: Unique identifier for the channel.</description></item>
        /// <item><description>contentId: Unique identifier for the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GenerateUserUploadUrl — Generates an upload URL for a user content entry
        // PATCH /ugc/v2/admin/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/{contentId}/uploadUrl
        public async Task<UgcModels.ModelsGenerateContentUploadURLResponse> GenerateUserUploadUrlAsync(
            AdminContentGenerateUserUploadUrlRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/ugc/v2/admin/namespaces/{namespace}/users/{userId}/channels/{channelId}/contents/{contentId}/uploadUrl")
                .WithPathParam("channelId", req.ChannelId)
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsGenerateContentUploadURLResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists content created by a user</summary>
        /// <remarks>
        /// <para>Lists content entries created by a user. Supports offset-based pagination using the offset and limit parameters.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Available values: 				- *createdTime* 				- *createdTime:desc* 				- *createdTime:asc*</description></item>
        /// </list>
        /// </remarks>
        // ListUser — Lists content created by a user
        // GET /ugc/v2/admin/namespaces/{namespace}/users/{userId}/contents
        public async Task<UgcModels.ModelsPaginatedContentDownloadResponse> ListUserAsync(
            AdminContentListUserRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v2/admin/namespaces/{namespace}/users/{userId}/contents")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsPaginatedContentDownloadResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Sets the visibility of a user content entry</summary>
        /// <remarks>
        /// <para>Hide/Unhide user's generated contents</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CONTENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>contentId: Unique identifier for the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // UpdateVisibility — Sets the visibility of a user content entry
        // PUT /ugc/v2/admin/namespaces/{namespace}/users/{userId}/contents/{contentId}/hide
        public async Task<UgcModels.ModelsCreateContentResponse> UpdateVisibilityAsync(
            AdminContentUpdateVisibilityRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/ugc/v2/admin/namespaces/{namespace}/users/{userId}/contents/{contentId}/hide")
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsCreateContentResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}