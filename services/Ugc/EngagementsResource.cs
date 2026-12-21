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




    // EngagementsListContentFollowedRequest — Lists contents from followed creators
    // GET /ugc/v1/public/namespaces/{namespace}/contents/followed
    public class EngagementsListContentFollowedRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public EngagementsListContentFollowedRequest()
        {
        }
    }

    // EngagementsListLikedRequest — Lists liked contents
    // GET /ugc/v1/public/namespaces/{namespace}/contents/liked
    public class EngagementsListLikedRequest
    {
        // Optional
        public string Namespace { get; set; }
        public bool? Isofficial { get; set; }
        public long? Limit { get; set; }
        public string Name { get; set; }
        public long? Offset { get; set; }
        public string Orderby { get; set; }
        public string Sortby { get; set; }
        public string Subtype { get; set; }
        public List<string> Tags { get; set; }
        public string Type { get; set; }

        public EngagementsListLikedRequest()
        {
        }
    }

    // EngagementsSetDownloadCountV1Request — Adds a unique download count to a content entry
    // POST /ugc/v1/public/namespaces/{namespace}/contents/{contentId}/downloadcount
    public class EngagementsSetDownloadCountV1Request
    {
        // Required
        public string ContentId { get; }

        // Optional
        public string Namespace { get; set; }

        public EngagementsSetDownloadCountV1Request(string contentId)
        {
            ContentId = contentId;
        }
    }

    // EngagementsLikeV1Request — Updates the like status for a content entry
    // PUT /ugc/v1/public/namespaces/{namespace}/contents/{contentId}/like
    public class EngagementsLikeV1Request
    {
        // Required
        public string ContentId { get; }
        public UgcModels.ModelsContentLikeRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public EngagementsLikeV1Request(string contentId, UgcModels.ModelsContentLikeRequest body)
        {
            ContentId = contentId;
            Body = body;
        }
    }

    // EngagementsListCreatorsFollowedRequest — Lists followed creators
    // GET /ugc/v1/public/namespaces/{namespace}/users/followed
    public class EngagementsListCreatorsFollowedRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public EngagementsListCreatorsFollowedRequest()
        {
        }
    }

    // EngagementsFollowRequest — Updates the follow status for a user
    // PUT /ugc/v1/public/namespaces/{namespace}/users/{userId}/follow
    public class EngagementsFollowRequest
    {
        // Required
        public string UserId { get; }
        public UgcModels.ModelsUserFollowRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public EngagementsFollowRequest(string userId, UgcModels.ModelsUserFollowRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // EngagementsListFollowersRequest — Lists followers of a user
    // GET /ugc/v1/public/namespaces/{namespace}/users/{userId}/followers
    public class EngagementsListFollowersRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public EngagementsListFollowersRequest(string userId)
        {
            UserId = userId;
        }
    }

    // EngagementsListFollowedRequest — Lists users followed by a user
    // GET /ugc/v1/public/namespaces/{namespace}/users/{userId}/following
    public class EngagementsListFollowedRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public EngagementsListFollowedRequest(string userId)
        {
            UserId = userId;
        }
    }

    // EngagementsSetDownloadCountRequest — Adds a download count to a content entry
    // POST /ugc/v2/public/namespaces/{namespace}/contents/{contentId}/downloadcount
    public class EngagementsSetDownloadCountRequest
    {
        // Required
        public string ContentId { get; }

        // Optional
        public string Namespace { get; set; }

        public EngagementsSetDownloadCountRequest(string contentId)
        {
            ContentId = contentId;
        }
    }

    // EngagementsListDownloadersRequest — Lists users who downloaded a content entry
    // GET /ugc/v2/public/namespaces/{namespace}/contents/{contentId}/downloader
    public class EngagementsListDownloadersRequest
    {
        // Required
        public string ContentId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string SortBy { get; set; }
        public string UserId { get; set; }

        public EngagementsListDownloadersRequest(string contentId)
        {
            ContentId = contentId;
        }
    }

    // EngagementsListLikersRequest — Lists users who have liked a content entry
    // GET /ugc/v2/public/namespaces/{namespace}/contents/{contentId}/like
    public class EngagementsListLikersRequest
    {
        // Required
        public string ContentId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string SortBy { get; set; }

        public EngagementsListLikersRequest(string contentId)
        {
            ContentId = contentId;
        }
    }

    // EngagementsLikeRequest — Updates the like status for a content entry
    // PUT /ugc/v2/public/namespaces/{namespace}/contents/{contentId}/like
    public class EngagementsLikeRequest
    {
        // Required
        public string ContentId { get; }
        public UgcModels.ModelsContentLikeRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public EngagementsLikeRequest(string contentId, UgcModels.ModelsContentLikeRequest body)
        {
            ContentId = contentId;
            Body = body;
        }
    }


    // EngagementsResource — public-scoped engagements operations.
    public class EngagementsResource
    {
        private readonly IAccelByteInstance _sdk;

        public EngagementsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists contents from followed creators</summary>
        /// <remarks>
        /// <para>Lists content from users the current user follows. Use `limit` and `offset` to paginate results.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListContentFollowed — Lists contents from followed creators
        // GET /ugc/v1/public/namespaces/{namespace}/contents/followed
        public async Task<UgcModels.ModelsPaginatedContentDownloadResponseV1> ListContentFollowedAsync(
            EngagementsListContentFollowedRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v1/public/namespaces/{namespace}/contents/followed")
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

        /// <summary>Lists liked contents</summary>
        /// <remarks>
        /// <para>Lists UGC content liked by the current user. Supports advanced tag filtering with `&amp;` (AND) and `|` (OR) operators and parentheses for priority; for example, `tags=red&amp;(animal|wild)`. AND takes precedence over OR when parentheses are absent. Operands may be alphanumeric, underscore `_`, or dash `-`; operators are `&amp;`, `|`, `(`, `)`. Tag values must be URL-encoded. Use `limit` and `offset` to paginate results.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>isofficial: Filter content by official or community</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>name: Content name</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>orderby: Sorting order: asc, desc. default=desc</description></item>
        /// <item><description>sortby: Sorting criteria: name,download,like,date. default=date</description></item>
        /// <item><description>subtype: Content subtype to filter by.</description></item>
        /// <item><description>tags: Content tags to filter by.</description></item>
        /// <item><description>type: Content type to filter by.</description></item>
        /// </list>
        /// </remarks>
        // ListLiked — Lists liked contents
        // GET /ugc/v1/public/namespaces/{namespace}/contents/liked
        public async Task<UgcModels.ModelsPaginatedContentDownloadResponseV1> ListLikedAsync(
            EngagementsListLikedRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v1/public/namespaces/{namespace}/contents/liked")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("isofficial", req.Isofficial?.ToString().ToLower())
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("name", req.Name)
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("orderby", req.Orderby)
                .WithQueryParamOptional("sortby", req.Sortby)
                .WithQueryParamOptional("subtype", req.Subtype)
                .WithQueryParamOptional("tags", req.Tags)
                .WithQueryParamOptional("type", req.Type)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsPaginatedContentDownloadResponseV1>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Adds a unique download count to a content entry</summary>
        /// <remarks>
        /// <para>Records a unique download event for the specified content.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>contentId: Unique identifier of the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use SetDownloadCountAsync() instead. This is API v1, an older version kept for compatibility.")]
        // SetDownloadCountV1 — Adds a unique download count to a content entry
        // POST /ugc/v1/public/namespaces/{namespace}/contents/{contentId}/downloadcount
        public async Task<UgcModels.ModelsAddDownloadCountResponse> SetDownloadCountV1Async(
            EngagementsSetDownloadCountV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/ugc/v1/public/namespaces/{namespace}/contents/{contentId}/downloadcount")
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsAddDownloadCountResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the like status for a content entry</summary>
        /// <remarks>
        /// <para>Updates the like or unlike state for the specified content.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>contentId: Unique identifier of the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use LikeAsync() instead. This is API v1, an older version kept for compatibility.")]
        // LikeV1 — Updates the like status for a content entry
        // PUT /ugc/v1/public/namespaces/{namespace}/contents/{contentId}/like
        public async Task<UgcModels.ModelsContentLikeResponse> LikeV1Async(
            EngagementsLikeV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/ugc/v1/public/namespaces/{namespace}/contents/{contentId}/like")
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

            return JsonConvert.DeserializeObject<UgcModels.ModelsContentLikeResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists followed creators</summary>
        /// <remarks>
        /// <para>Lists users followed by the current user. Use `limit` and `offset` to paginate results.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListCreatorsFollowed — Lists followed creators
        // GET /ugc/v1/public/namespaces/{namespace}/users/followed
        public async Task<UgcModels.ModelsPaginatedCreatorOverviewResponse> ListCreatorsFollowedAsync(
            EngagementsListCreatorsFollowedRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v1/public/namespaces/{namespace}/users/followed")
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

            return JsonConvert.DeserializeObject<UgcModels.ModelsPaginatedCreatorOverviewResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the follow status for a user</summary>
        /// <remarks>
        /// <para>Requires valid user token</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Follow — Updates the follow status for a user
        // PUT /ugc/v1/public/namespaces/{namespace}/users/{userId}/follow
        public async Task<UgcModels.ModelsUserFollowResponse> FollowAsync(
            EngagementsFollowRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/ugc/v1/public/namespaces/{namespace}/users/{userId}/follow")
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

            return JsonConvert.DeserializeObject<UgcModels.ModelsUserFollowResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists followers of a user</summary>
        /// <remarks>
        /// <para>Lists users who follow the specified creator. Supports offset-based pagination using the offset and limit parameters.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListFollowers — Lists followers of a user
        // GET /ugc/v1/public/namespaces/{namespace}/users/{userId}/followers
        public async Task<UgcModels.ModelsPaginatedCreatorOverviewResponse> ListFollowersAsync(
            EngagementsListFollowersRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v1/public/namespaces/{namespace}/users/{userId}/followers")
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

            return JsonConvert.DeserializeObject<UgcModels.ModelsPaginatedCreatorOverviewResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists users followed by a user</summary>
        /// <remarks>
        /// <para>Lists users that the specified user follows. Supports offset-based pagination using the offset and limit parameters.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListFollowed — Lists users followed by a user
        // GET /ugc/v1/public/namespaces/{namespace}/users/{userId}/following
        public async Task<UgcModels.ModelsPaginatedCreatorOverviewResponse> ListFollowedAsync(
            EngagementsListFollowedRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v1/public/namespaces/{namespace}/users/{userId}/following")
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

            return JsonConvert.DeserializeObject<UgcModels.ModelsPaginatedCreatorOverviewResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Adds a download count to a content entry</summary>
        /// <remarks>
        /// <para>Increments the download count for a content entry.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>contentId: Unique identifier for the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // SetDownloadCount — Adds a download count to a content entry
        // POST /ugc/v2/public/namespaces/{namespace}/contents/{contentId}/downloadcount
        public async Task<UgcModels.ModelsAddDownloadCountResponse> SetDownloadCountAsync(
            EngagementsSetDownloadCountRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/ugc/v2/public/namespaces/{namespace}/contents/{contentId}/downloadcount")
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsAddDownloadCountResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists users who downloaded a content entry</summary>
        /// <remarks>
        /// <para>Lists users who have downloaded the content using the v2 operation. Supports offset-based pagination using the offset and limit parameters.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>contentId: Unique identifier for the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Sort the result.    available value: - *createdTime* - *createdTime:desc* - *createdTime:asc*</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // ListDownloaders — Lists users who downloaded a content entry
        // GET /ugc/v2/public/namespaces/{namespace}/contents/{contentId}/downloader
        public async Task<UgcModels.ModelsPaginatedContentDownloaderResponse> ListDownloadersAsync(
            EngagementsListDownloadersRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v2/public/namespaces/{namespace}/contents/{contentId}/downloader")
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .WithQueryParamOptional("userId", req.UserId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<UgcModels.ModelsPaginatedContentDownloaderResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists users who have liked a content entry</summary>
        /// <remarks>
        /// <para>Lists users who have liked the content using the v2 operation. Supports offset-based pagination using the offset and limit parameters.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>contentId: Unique identifier for the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Sort order of query result available value:  - *createdTime* - *createdTime:desc* - *createdTime:asc*</description></item>
        /// </list>
        /// </remarks>
        // ListLikers — Lists users who have liked a content entry
        // GET /ugc/v2/public/namespaces/{namespace}/contents/{contentId}/like
        public async Task<UgcModels.ModelsPaginatedContentLikersResponse> ListLikersAsync(
            EngagementsListLikersRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ugc/v2/public/namespaces/{namespace}/contents/{contentId}/like")
                .WithPathParam("contentId", req.ContentId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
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

            return JsonConvert.DeserializeObject<UgcModels.ModelsPaginatedContentLikersResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the like status for a content entry</summary>
        /// <remarks>
        /// <para>Updates the like status for a content entry. Set to true to like or false to unlike.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>contentId: Unique identifier for the content.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Like — Updates the like status for a content entry
        // PUT /ugc/v2/public/namespaces/{namespace}/contents/{contentId}/like
        public async Task<UgcModels.ModelsContentLikeResponse> LikeAsync(
            EngagementsLikeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/ugc/v2/public/namespaces/{namespace}/contents/{contentId}/like")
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

            return JsonConvert.DeserializeObject<UgcModels.ModelsContentLikeResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

}