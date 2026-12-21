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
using SocialModels = AccelByte.SDK.Services.Social.Models;

namespace AccelByte.SDK.Services.Social
{




    // UserStatValuesBulkGetForUsersRequest — Retrieves stat item values for users in bulk
    // GET /social/v1/public/namespaces/{namespace}/statitems/bulk
    public class UserStatValuesBulkGetForUsersRequest
    {
        // Required
        public string StatCode { get; }
        public string UserIds { get; }

        // Optional
        public string Namespace { get; set; }

        public UserStatValuesBulkGetForUsersRequest(string statCode, string userIds)
        {
            StatCode = statCode;
            UserIds = userIds;
        }
    }

    // UserStatValuesBulkSetForUsersRequest — Replaces stat item values for users in bulk
    // PUT /social/v1/public/namespaces/{namespace}/statitems/value/bulk
    public class UserStatValuesBulkSetForUsersRequest
    {
        // Required
        public List<SocialModels.BulkUserStatItemInc> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UserStatValuesBulkSetForUsersRequest(List<SocialModels.BulkUserStatItemInc> body)
        {
            Body = body;
        }
    }

    // UserStatValuesBulkUpdateForUsersV1Request — Updates stat item values for users in bulk
    // PATCH /social/v1/public/namespaces/{namespace}/statitems/value/bulk
    public class UserStatValuesBulkUpdateForUsersV1Request
    {
        // Required
        public List<SocialModels.BulkUserStatItemInc> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UserStatValuesBulkUpdateForUsersV1Request(List<SocialModels.BulkUserStatItemInc> body)
        {
            Body = body;
        }
    }

    // UserStatValuesBulkResetForUsersRequest — Resets stat item values for users in bulk
    // PUT /social/v1/public/namespaces/{namespace}/statitems/value/reset/bulk
    public class UserStatValuesBulkResetForUsersRequest
    {
        // Required
        public List<SocialModels.BulkUserStatItemReset> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UserStatValuesBulkResetForUsersRequest(List<SocialModels.BulkUserStatItemReset> body)
        {
            Body = body;
        }
    }

    // UserStatValuesListMyRequest — Lists the current user's stat items
    // GET /social/v1/public/namespaces/{namespace}/users/me/statitems
    public class UserStatValuesListMyRequest
    {
        // Optional
        public string Namespace { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public string SortBy { get; set; }
        public List<string> StatCodes { get; set; }
        public List<string> Tags { get; set; }

        public UserStatValuesListMyRequest()
        {
        }
    }

    // UserStatValuesBulkGetMyRequest — Lists the current user's stat item values in bulk
    // GET /social/v1/public/namespaces/{namespace}/users/me/statitems/value/bulk
    public class UserStatValuesBulkGetMyRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string AdditionalKey { get; set; }
        public List<string> StatCodes { get; set; }
        public List<string> Tags { get; set; }

        public UserStatValuesBulkGetMyRequest()
        {
        }
    }

    // UserStatValuesListRequest — Lists a user's stat items
    // GET /social/v1/public/namespaces/{namespace}/users/{userId}/statitems
    public class UserStatValuesListRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public string SortBy { get; set; }
        public string StatCodes { get; set; }
        public string Tags { get; set; }

        public UserStatValuesListRequest(string userId)
        {
            UserId = userId;
        }
    }

    // UserStatValuesBulkCreateRequest — Creates stat items for a user in bulk
    // POST /social/v1/public/namespaces/{namespace}/users/{userId}/statitems/bulk
    public class UserStatValuesBulkCreateRequest
    {
        // Required
        public string UserId { get; }
        public List<SocialModels.BulkStatItemCreate> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UserStatValuesBulkCreateRequest(string userId, List<SocialModels.BulkStatItemCreate> body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // UserStatValuesBulkGetV1Request — Lists a user's stat item values in bulk
    // GET /social/v1/public/namespaces/{namespace}/users/{userId}/statitems/value/bulk
    public class UserStatValuesBulkGetV1Request
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public string AdditionalKey { get; set; }
        public List<string> StatCodes { get; set; }
        public List<string> Tags { get; set; }

        public UserStatValuesBulkGetV1Request(string userId)
        {
            UserId = userId;
        }
    }

    // UserStatValuesBulkSetRequest — Replaces a user's stat item values in bulk
    // PUT /social/v1/public/namespaces/{namespace}/users/{userId}/statitems/value/bulk
    public class UserStatValuesBulkSetRequest
    {
        // Required
        public string UserId { get; }
        public List<SocialModels.BulkStatItemInc> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UserStatValuesBulkSetRequest(string userId, List<SocialModels.BulkStatItemInc> body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // UserStatValuesBulkUpdateUserRequest — Updates a user's stat item values in bulk
    // PATCH /social/v1/public/namespaces/{namespace}/users/{userId}/statitems/value/bulk
    public class UserStatValuesBulkUpdateUserRequest
    {
        // Required
        public string UserId { get; }
        public List<SocialModels.BulkStatItemInc> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UserStatValuesBulkUpdateUserRequest(string userId, List<SocialModels.BulkStatItemInc> body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // UserStatValuesBulkResetRequest — Resets a user's stat item values to defaults in bulk
    // PUT /social/v1/public/namespaces/{namespace}/users/{userId}/statitems/value/reset/bulk
    public class UserStatValuesBulkResetRequest
    {
        // Required
        public string UserId { get; }
        public List<SocialModels.BulkStatItemReset> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UserStatValuesBulkResetRequest(string userId, List<SocialModels.BulkStatItemReset> body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // UserStatValuesCreateRequest — Creates a stat item for a user
    // POST /social/v1/public/namespaces/{namespace}/users/{userId}/stats/{statCode}/statitems
    public class UserStatValuesCreateRequest
    {
        // Required
        public string StatCode { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public UserStatValuesCreateRequest(string statCode, string userId)
        {
            StatCode = statCode;
            UserId = userId;
        }
    }

    // UserStatValuesDeleteRequest — Deletes a user's stat item
    // DELETE /social/v1/public/namespaces/{namespace}/users/{userId}/stats/{statCode}/statitems
    public class UserStatValuesDeleteRequest
    {
        // Required
        public string StatCode { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public UserStatValuesDeleteRequest(string statCode, string userId)
        {
            StatCode = statCode;
            UserId = userId;
        }
    }

    // UserStatValuesSetRequest — Replaces a user's stat item value
    // PUT /social/v1/public/namespaces/{namespace}/users/{userId}/stats/{statCode}/statitems/value
    public class UserStatValuesSetRequest
    {
        // Required
        public string StatCode { get; }
        public string UserId { get; }
        public SocialModels.StatItemInc Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UserStatValuesSetRequest(string statCode, string userId, SocialModels.StatItemInc body)
        {
            StatCode = statCode;
            UserId = userId;
            Body = body;
        }
    }

    // UserStatValuesUpdateV1Request — Updates a user's stat item value
    // PATCH /social/v1/public/namespaces/{namespace}/users/{userId}/stats/{statCode}/statitems/value
    public class UserStatValuesUpdateV1Request
    {
        // Required
        public string StatCode { get; }
        public string UserId { get; }
        public SocialModels.StatItemInc Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UserStatValuesUpdateV1Request(string statCode, string userId, SocialModels.StatItemInc body)
        {
            StatCode = statCode;
            UserId = userId;
            Body = body;
        }
    }

    // UserStatValuesResetRequest — Resets a user's stat item to its default value
    // PUT /social/v1/public/namespaces/{namespace}/users/{userId}/stats/{statCode}/statitems/value/reset
    public class UserStatValuesResetRequest
    {
        // Required
        public string StatCode { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public UserStatValuesResetRequest(string statCode, string userId)
        {
            StatCode = statCode;
            UserId = userId;
        }
    }

    // UserStatValuesBulkUpdateForUsersRequest — Updates stat item values for users in bulk
    // PUT /social/v2/public/namespaces/{namespace}/statitems/value/bulk
    public class UserStatValuesBulkUpdateForUsersRequest
    {
        // Required
        public List<SocialModels.BulkUserStatItemUpdate> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UserStatValuesBulkUpdateForUsersRequest(List<SocialModels.BulkUserStatItemUpdate> body)
        {
            Body = body;
        }
    }

    // UserStatValuesBulkGetRequest — Lists a user's stat item values in bulk
    // GET /social/v2/public/namespaces/{namespace}/users/{userId}/statitems/value/bulk
    public class UserStatValuesBulkGetRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public string AdditionalKey { get; set; }
        public List<string> StatCodes { get; set; }
        public List<string> Tags { get; set; }

        public UserStatValuesBulkGetRequest(string userId)
        {
            UserId = userId;
        }
    }

    // UserStatValuesBulkUpdateRequest — Updates a user's stat item values in bulk
    // PUT /social/v2/public/namespaces/{namespace}/users/{userId}/statitems/value/bulk
    public class UserStatValuesBulkUpdateRequest
    {
        // Required
        public string UserId { get; }
        public List<SocialModels.BulkStatItemUpdate> Body { get; }

        // Optional
        public string Namespace { get; set; }
        public string AdditionalKey { get; set; }

        public UserStatValuesBulkUpdateRequest(string userId, List<SocialModels.BulkStatItemUpdate> body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // UserStatValuesUpdateRequest — Updates a user's stat item value
    // PUT /social/v2/public/namespaces/{namespace}/users/{userId}/stats/{statCode}/statitems/value
    public class UserStatValuesUpdateRequest
    {
        // Required
        public string StatCode { get; }
        public string UserId { get; }
        public SocialModels.StatItemUpdate Body { get; }

        // Optional
        public string Namespace { get; set; }
        public string AdditionalKey { get; set; }

        public UserStatValuesUpdateRequest(string statCode, string userId, SocialModels.StatItemUpdate body)
        {
            StatCode = statCode;
            UserId = userId;
            Body = body;
        }
    }


    // UserStatValuesResource — public-scoped user-stat-values operations.
    public class UserStatValuesResource
    {
        private readonly IAccelByteInstance _sdk;

        public UserStatValuesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves stat item values for users in bulk</summary>
        /// <remarks>
        /// <para>Retrieves stat item values for users in a namespace, filtered by a stat code.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:STATITEM [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>statCode: Stat code identifying the stat items to retrieve.</description></item>
        /// <item><description>userIds: Comma separated user Ids</description></item>
        /// </list>
        /// </remarks>
        // BulkGetForUsers — Retrieves stat item values for users in bulk
        // GET /social/v1/public/namespaces/{namespace}/statitems/bulk
        public async Task<List<SocialModels.UserStatItemInfo>> BulkGetForUsersAsync(
            UserStatValuesBulkGetForUsersRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/social/v1/public/namespaces/{namespace}/statitems/bulk")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("statCode", req.StatCode)
                .WithQueryParam("userIds", req.UserIds)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<SocialModels.UserStatItemInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Replaces stat item values for users in bulk</summary>
        /// <remarks>
        /// <para>Replaces stat item values for users in bulk. Each entry specifies the user and the exact stat code value to set.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:STATITEM [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkSetForUsers — Replaces stat item values for users in bulk
        // PUT /social/v1/public/namespaces/{namespace}/statitems/value/bulk
        public async Task<List<SocialModels.BulkStatOperationResult>> BulkSetForUsersAsync(
            UserStatValuesBulkSetForUsersRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/social/v1/public/namespaces/{namespace}/statitems/value/bulk")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<SocialModels.BulkStatOperationResult>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates stat item values for users in bulk</summary>
        /// <remarks>
        /// <para>Updates stat item values for users in bulk. Each entry specifies the user and the stat code value to apply.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:STATITEM [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use BulkUpdateForUsersAsync() instead. This is API v1, an older version kept for compatibility.")]
        // BulkUpdateForUsersV1 — Updates stat item values for users in bulk
        // PATCH /social/v1/public/namespaces/{namespace}/statitems/value/bulk
        public async Task<List<SocialModels.BulkStatOperationResult>> BulkUpdateForUsersV1Async(
            UserStatValuesBulkUpdateForUsersV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/social/v1/public/namespaces/{namespace}/statitems/value/bulk")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<SocialModels.BulkStatOperationResult>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Resets stat item values for users in bulk</summary>
        /// <remarks>
        /// <para>Resets stat item values for users in bulk. Each stat item is reset to its default value as defined in the statistic configuration.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:STATITEM [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkResetForUsers — Resets stat item values for users in bulk
        // PUT /social/v1/public/namespaces/{namespace}/statitems/value/reset/bulk
        public async Task<List<SocialModels.BulkStatOperationResult>> BulkResetForUsersAsync(
            UserStatValuesBulkResetForUsersRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/social/v1/public/namespaces/{namespace}/statitems/value/reset/bulk")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<SocialModels.BulkStatOperationResult>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists the current user's stat items</summary>
        /// <remarks>
        /// <para>Public list all statItems by pagination. Other detail info: Returns: stat items</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:STATITEM [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Sort order for results. Allowed values: `statCode`, `statCode:asc`, `statCode:desc`, `createdAt`, `createdAt:asc`, `createdAt:desc`, `updatedAt`, `updatedAt:asc`, `updatedAt:desc`. Sort fields combine with commas. Defaults to unsorted.</description></item>
        /// <item><description>statCodes: Filters results to the specified stat codes.</description></item>
        /// <item><description>tags: Filters results by the specified tags.</description></item>
        /// </list>
        /// </remarks>
        // ListMy — Lists the current user's stat items
        // GET /social/v1/public/namespaces/{namespace}/users/me/statitems
        public async Task<SocialModels.UserStatItemPagingSlicedResult> ListMyAsync(
            UserStatValuesListMyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/social/v1/public/namespaces/{namespace}/users/me/statitems")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .WithQueryParamOptional("statCodes", req.StatCodes)
                .WithQueryParamOptional("tags", req.Tags)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SocialModels.UserStatItemPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists the current user's stat item values in bulk</summary>
        /// <remarks>
        /// <para>Lists all stat item values for the current user. Unrecognised stat codes are silently ignored. Stat items not yet initialized return their default value.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:STATITEM [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>additionalKey: Secondary identifier for scoping stat item lookups.</description></item>
        /// <item><description>statCodes: Filters results to the specified stat codes.</description></item>
        /// <item><description>tags: Filters results by the specified tags.</description></item>
        /// </list>
        /// </remarks>
        // BulkGetMy — Lists the current user's stat item values in bulk
        // GET /social/v1/public/namespaces/{namespace}/users/me/statitems/value/bulk
        public async Task<List<SocialModels.ADTOObjectForUserStatItemValue>> BulkGetMyAsync(
            UserStatValuesBulkGetMyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/social/v1/public/namespaces/{namespace}/users/me/statitems/value/bulk")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("additionalKey", req.AdditionalKey)
                .WithQueryParamOptional("statCodes", req.StatCodes)
                .WithQueryParamOptional("tags", req.Tags)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<SocialModels.ADTOObjectForUserStatItemValue>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists a user's stat items</summary>
        /// <remarks>
        /// <para>Public list all statItems by pagination. Other detail info: Returns: stat items</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:STATITEM [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Sort order for results. Allowed values: `statCode`, `statCode:asc`, `statCode:desc`, `createdAt`, `createdAt:asc`, `createdAt:desc`, `updatedAt`, `updatedAt:asc`, `updatedAt:desc`. Sort fields combine with commas. Defaults to unsorted.</description></item>
        /// <item><description>statCodes: Filters results to the specified stat codes.</description></item>
        /// <item><description>tags: Filters results by the specified tags.</description></item>
        /// </list>
        /// </remarks>
        // List — Lists a user's stat items
        // GET /social/v1/public/namespaces/{namespace}/users/{userId}/statitems
        public async Task<SocialModels.UserStatItemPagingSlicedResult> ListAsync(
            UserStatValuesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/social/v1/public/namespaces/{namespace}/users/{userId}/statitems")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .WithQueryParamOptional("statCodes", req.StatCodes)
                .WithQueryParamOptional("tags", req.Tags)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SocialModels.UserStatItemPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates stat items for a user in bulk</summary>
        /// <remarks>
        /// <para>Bulk create statItems. Other detail info: Returns: bulk created result</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:STATITEM [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // BulkCreate — Creates stat items for a user in bulk
        // POST /social/v1/public/namespaces/{namespace}/users/{userId}/statitems/bulk
        public async Task<List<SocialModels.BulkStatOperationResult>> BulkCreateAsync(
            UserStatValuesBulkCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/social/v1/public/namespaces/{namespace}/users/{userId}/statitems/bulk")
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

            return JsonConvert.DeserializeObject<List<SocialModels.BulkStatOperationResult>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists a user's stat item values in bulk</summary>
        /// <remarks>
        /// <para>Lists all stat item values for the specified user. Unrecognised stat codes are silently ignored. Stat items not yet initialized return their default value.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:STATITEM [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>additionalKey: Secondary identifier for scoping stat item lookups.</description></item>
        /// <item><description>statCodes: Filters results to the specified stat codes.</description></item>
        /// <item><description>tags: Filters results by the specified tags.</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use BulkGetAsync() instead. This is API v1, an older version kept for compatibility.")]
        // BulkGetV1 — Lists a user's stat item values in bulk
        // GET /social/v1/public/namespaces/{namespace}/users/{userId}/statitems/value/bulk
        public async Task<List<SocialModels.ADTOObjectForUserStatItemValue>> BulkGetV1Async(
            UserStatValuesBulkGetV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/social/v1/public/namespaces/{namespace}/users/{userId}/statitems/value/bulk")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("additionalKey", req.AdditionalKey)
                .WithQueryParamOptional("statCodes", req.StatCodes)
                .WithQueryParamOptional("tags", req.Tags)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<SocialModels.ADTOObjectForUserStatItemValue>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Replaces a user's stat item values in bulk</summary>
        /// <remarks>
        /// <para>Public bulk update user's statitems value. Other detail info: Returns: bulk updated result</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:STATITEM [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // BulkSet — Replaces a user's stat item values in bulk
        // PUT /social/v1/public/namespaces/{namespace}/users/{userId}/statitems/value/bulk
        public async Task<List<SocialModels.BulkStatOperationResult>> BulkSetAsync(
            UserStatValuesBulkSetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/social/v1/public/namespaces/{namespace}/users/{userId}/statitems/value/bulk")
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

            return JsonConvert.DeserializeObject<List<SocialModels.BulkStatOperationResult>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a user's stat item values in bulk</summary>
        /// <remarks>
        /// <para>Public bulk update user's statitems value. Other detail info: Returns: bulk updated result</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:STATITEM [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // BulkUpdateUser — Updates a user's stat item values in bulk
        // PATCH /social/v1/public/namespaces/{namespace}/users/{userId}/statitems/value/bulk
        public async Task<List<SocialModels.BulkStatOperationResult>> BulkUpdateUserAsync(
            UserStatValuesBulkUpdateUserRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/social/v1/public/namespaces/{namespace}/users/{userId}/statitems/value/bulk")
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

            return JsonConvert.DeserializeObject<List<SocialModels.BulkStatOperationResult>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Resets a user's stat item values to defaults in bulk</summary>
        /// <remarks>
        /// <para>Public bulk reset user's statitems value for given namespace and user.</para>
        /// <para>Other detail info:</para>
        /// <para>+ *Returns*: bulk updated result</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:STATITEM [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // BulkReset — Resets a user's stat item values to defaults in bulk
        // PUT /social/v1/public/namespaces/{namespace}/users/{userId}/statitems/value/reset/bulk
        public async Task<List<SocialModels.BulkStatOperationResult>> BulkResetAsync(
            UserStatValuesBulkResetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/social/v1/public/namespaces/{namespace}/users/{userId}/statitems/value/reset/bulk")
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

            return JsonConvert.DeserializeObject<List<SocialModels.BulkStatOperationResult>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a stat item for a user</summary>
        /// <remarks>
        /// <para>Create user's statItem. Other detail info: Returns: created user's statItem</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:STATITEM [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>statCode: The stat code identifying the stat item to create.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a stat item for a user
        // POST /social/v1/public/namespaces/{namespace}/users/{userId}/stats/{statCode}/statitems
        public async Task CreateAsync(
            UserStatValuesCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/social/v1/public/namespaces/{namespace}/users/{userId}/stats/{statCode}/statitems")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("statCode", req.StatCode)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Deletes a user's stat item</summary>
        /// <remarks>
        /// <para>Delete user's statItems given stat code. Other detail info: Returns: no content</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:STATITEM [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>statCode: The stat code identifying the stat item to delete.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a user's stat item
        // DELETE /social/v1/public/namespaces/{namespace}/users/{userId}/stats/{statCode}/statitems
        public async Task DeleteAsync(
            UserStatValuesDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/social/v1/public/namespaces/{namespace}/users/{userId}/stats/{statCode}/statitems")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("statCode", req.StatCode)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Replaces a user's stat item value</summary>
        /// <remarks>
        /// <para>Public update user's statitem value. Other detail info: Returns: updated user's statItem</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:STATITEM [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>statCode: Stat code identifying which stat item to replace.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Set — Replaces a user's stat item value
        // PUT /social/v1/public/namespaces/{namespace}/users/{userId}/stats/{statCode}/statitems/value
        public async Task<SocialModels.StatItemIncResult> SetAsync(
            UserStatValuesSetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/social/v1/public/namespaces/{namespace}/users/{userId}/stats/{statCode}/statitems/value")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("statCode", req.StatCode)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SocialModels.StatItemIncResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a user's stat item value</summary>
        /// <remarks>
        /// <para>Public update user's statitem value. Other detail info: Returns: updated user's statItem</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:STATITEM [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>statCode: Stat code identifying which stat item to update.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use UpdateAsync() instead. This is API v1, an older version kept for compatibility.")]
        // UpdateV1 — Updates a user's stat item value
        // PATCH /social/v1/public/namespaces/{namespace}/users/{userId}/stats/{statCode}/statitems/value
        public async Task<SocialModels.StatItemIncResult> UpdateV1Async(
            UserStatValuesUpdateV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/social/v1/public/namespaces/{namespace}/users/{userId}/stats/{statCode}/statitems/value")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("statCode", req.StatCode)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SocialModels.StatItemIncResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Resets a user's stat item to its default value</summary>
        /// <remarks>
        /// <para>Reset user's statitem value for a given namespace and user.</para>
        /// <para>User's statitem value will be reset to the default value defined in the statistic configuration.</para>
        /// <para>Other detail info:</para>
        /// <para>+ *Returns*: updated user's statItem</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:STATITEM [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>statCode: The stat code identifying the stat item to reset.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Reset — Resets a user's stat item to its default value
        // PUT /social/v1/public/namespaces/{namespace}/users/{userId}/stats/{statCode}/statitems/value/reset
        public async Task<SocialModels.StatItemIncResult> ResetAsync(
            UserStatValuesResetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/social/v1/public/namespaces/{namespace}/users/{userId}/stats/{statCode}/statitems/value/reset")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("statCode", req.StatCode)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SocialModels.StatItemIncResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates stat item values for users in bulk</summary>
        /// <remarks>
        /// <para>Updates stat item values for users in bulk using a specified update strategy. Supported strategies: `OVERRIDE` (set to new value), `INCREMENT` (add the value), `MAX` (set if larger), `MIN` (set if smaller). Each userId + statCode combination in the request must be unique to avoid race conditions; do not include duplicate entries for the same user and stat code with different strategies in the same request.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:STATITEM [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkUpdateForUsers — Updates stat item values for users in bulk
        // PUT /social/v2/public/namespaces/{namespace}/statitems/value/bulk
        public async Task<List<SocialModels.BulkStatOperationResult>> BulkUpdateForUsersAsync(
            UserStatValuesBulkUpdateForUsersRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/social/v2/public/namespaces/{namespace}/statitems/value/bulk")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<SocialModels.BulkStatOperationResult>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists a user's stat item values in bulk</summary>
        /// <remarks>
        /// <para>Lists all stat item values for the specified user. Unrecognised stat codes are silently ignored. Stat items not yet initialized return their default value.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:STATITEM [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>additionalKey: Secondary identifier for scoping stat item queries.</description></item>
        /// <item><description>statCodes: Filters results to the specified stat codes.</description></item>
        /// <item><description>tags: Filters results by the specified tags.</description></item>
        /// </list>
        /// </remarks>
        // BulkGet — Lists a user's stat item values in bulk
        // GET /social/v2/public/namespaces/{namespace}/users/{userId}/statitems/value/bulk
        public async Task<List<SocialModels.ADTOObjectForUserStatItemValue>> BulkGetAsync(
            UserStatValuesBulkGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/social/v2/public/namespaces/{namespace}/users/{userId}/statitems/value/bulk")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("additionalKey", req.AdditionalKey)
                .WithQueryParamOptional("statCodes", req.StatCodes)
                .WithQueryParamOptional("tags", req.Tags)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<SocialModels.ADTOObjectForUserStatItemValue>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a user's stat item values in bulk</summary>
        /// <remarks>
        /// <para>Updates a user's stat item values in bulk using a specified update strategy. Supported strategies: `OVERRIDE` (set to new value), `INCREMENT` (add the value), `MAX` (set if larger), `MIN` (set if smaller). When you specify `additionalKey`, stat items use the key `userId_additionalKey`, enabling character-level stat tracking.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:STATITEM [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>additionalKey: Secondary identifier for scoping stat item updates. When specified, the system stores stat items under the key `userId_additionalKey`.</description></item>
        /// </list>
        /// </remarks>
        // BulkUpdate — Updates a user's stat item values in bulk
        // PUT /social/v2/public/namespaces/{namespace}/users/{userId}/statitems/value/bulk
        public async Task<List<SocialModels.BulkStatOperationResult>> BulkUpdateAsync(
            UserStatValuesBulkUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/social/v2/public/namespaces/{namespace}/users/{userId}/statitems/value/bulk")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("additionalKey", req.AdditionalKey)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<SocialModels.BulkStatOperationResult>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a user's stat item value</summary>
        /// <remarks>
        /// <para>Updates a stat item value for a user using a specified update strategy. Supported strategies: `OVERRIDE` (set to new value), `INCREMENT` (add the value), `MAX` (set if larger), `MIN` (set if smaller). When you specify `additionalKey`, the stat item uses the key `userId_additionalKey`.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:STATITEM [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>statCode: The stat code identifying the stat item to update.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>additionalKey: Secondary identifier for scoping the stat item update. When specified, the stat item uses the key `userId_additionalKey`.</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a user's stat item value
        // PUT /social/v2/public/namespaces/{namespace}/users/{userId}/stats/{statCode}/statitems/value
        public async Task<SocialModels.StatItemIncResult> UpdateAsync(
            UserStatValuesUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/social/v2/public/namespaces/{namespace}/users/{userId}/stats/{statCode}/statitems/value")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("statCode", req.StatCode)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("additionalKey", req.AdditionalKey)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SocialModels.StatItemIncResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminUserStatValuesBulkGetForUsersRequest — Retrieves stat item values for users in bulk
    // GET /social/v1/admin/namespaces/{namespace}/statitems/bulk
    public class AdminUserStatValuesBulkGetForUsersRequest
    {
        // Required
        public string StatCode { get; }
        public string UserIds { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserStatValuesBulkGetForUsersRequest(string statCode, string userIds)
        {
            StatCode = statCode;
            UserIds = userIds;
        }
    }

    // AdminUserStatValuesBulkSetForUsersRequest — Replaces stat item values for users in bulk
    // PUT /social/v1/admin/namespaces/{namespace}/statitems/value/bulk
    public class AdminUserStatValuesBulkSetForUsersRequest
    {
        // Required
        public List<SocialModels.BulkUserStatItemInc> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserStatValuesBulkSetForUsersRequest(List<SocialModels.BulkUserStatItemInc> body)
        {
            Body = body;
        }
    }

    // AdminUserStatValuesBulkUpdateForUsersV1Request — Updates stat item values for users in bulk
    // PATCH /social/v1/admin/namespaces/{namespace}/statitems/value/bulk
    public class AdminUserStatValuesBulkUpdateForUsersV1Request
    {
        // Required
        public List<SocialModels.BulkUserStatItemInc> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserStatValuesBulkUpdateForUsersV1Request(List<SocialModels.BulkUserStatItemInc> body)
        {
            Body = body;
        }
    }

    // AdminUserStatValuesBulkGetByCodeV1Request — Retrieves stat item values for users, returning defaults for missing items
    // GET /social/v1/admin/namespaces/{namespace}/statitems/value/bulk/getOrDefault
    public class AdminUserStatValuesBulkGetByCodeV1Request
    {
        // Required
        public string StatCode { get; }
        public List<string> UserIds { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserStatValuesBulkGetByCodeV1Request(string statCode, List<string> userIds)
        {
            StatCode = statCode;
            UserIds = userIds;
        }
    }

    // AdminUserStatValuesBulkResetForUsersRequest — Resets stat item values to defaults for users in bulk
    // PUT /social/v1/admin/namespaces/{namespace}/statitems/value/reset/bulk
    public class AdminUserStatValuesBulkResetForUsersRequest
    {
        // Required
        public List<SocialModels.BulkUserStatItemReset> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserStatValuesBulkResetForUsersRequest(List<SocialModels.BulkUserStatItemReset> body)
        {
            Body = body;
        }
    }

    // AdminUserStatValuesGetRequest — Retrieves stat item values for users by stat code
    // GET /social/v1/admin/namespaces/{namespace}/stats/{statCode}/statitems
    public class AdminUserStatValuesGetRequest
    {
        // Required
        public string StatCode { get; }

        // Optional
        public string Namespace { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public string SortBy { get; set; }

        public AdminUserStatValuesGetRequest(string statCode)
        {
            StatCode = statCode;
        }
    }

    // AdminUserStatValuesListV1Request — Lists a user's stat items
    // GET /social/v1/admin/namespaces/{namespace}/users/{userId}/statitems
    public class AdminUserStatValuesListV1Request
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? IsPublic { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public string SortBy { get; set; }
        public string StatCodes { get; set; }
        public string Tags { get; set; }

        public AdminUserStatValuesListV1Request(string userId)
        {
            UserId = userId;
        }
    }

    // AdminUserStatValuesBulkCreateRequest — Creates stat items for a user in bulk
    // POST /social/v1/admin/namespaces/{namespace}/users/{userId}/statitems/bulk
    public class AdminUserStatValuesBulkCreateRequest
    {
        // Required
        public string UserId { get; }
        public List<SocialModels.BulkStatItemCreate> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserStatValuesBulkCreateRequest(string userId, List<SocialModels.BulkStatItemCreate> body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminUserStatValuesBulkSetRequest — Replaces a user's stat item values in bulk
    // PUT /social/v1/admin/namespaces/{namespace}/users/{userId}/statitems/value/bulk
    public class AdminUserStatValuesBulkSetRequest
    {
        // Required
        public string UserId { get; }
        public List<SocialModels.BulkStatItemInc> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserStatValuesBulkSetRequest(string userId, List<SocialModels.BulkStatItemInc> body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminUserStatValuesBulkUpdateUserRequest — Updates a user's stat item values in bulk
    // PATCH /social/v1/admin/namespaces/{namespace}/users/{userId}/statitems/value/bulk
    public class AdminUserStatValuesBulkUpdateUserRequest
    {
        // Required
        public string UserId { get; }
        public List<SocialModels.BulkStatItemInc> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserStatValuesBulkUpdateUserRequest(string userId, List<SocialModels.BulkStatItemInc> body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminUserStatValuesBulkResetV1Request — Resets a user's stat item values to defaults in bulk
    // PUT /social/v1/admin/namespaces/{namespace}/users/{userId}/statitems/value/reset/bulk
    public class AdminUserStatValuesBulkResetV1Request
    {
        // Required
        public string UserId { get; }
        public List<SocialModels.BulkStatItemReset> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserStatValuesBulkResetV1Request(string userId, List<SocialModels.BulkStatItemReset> body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminUserStatValuesCreateRequest — Creates a stat item for a user
    // POST /social/v1/admin/namespaces/{namespace}/users/{userId}/stats/{statCode}/statitems
    public class AdminUserStatValuesCreateRequest
    {
        // Required
        public string StatCode { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserStatValuesCreateRequest(string statCode, string userId)
        {
            StatCode = statCode;
            UserId = userId;
        }
    }

    // AdminUserStatValuesDeleteV1Request — Deletes a user's stat items
    // DELETE /social/v1/admin/namespaces/{namespace}/users/{userId}/stats/{statCode}/statitems
    public class AdminUserStatValuesDeleteV1Request
    {
        // Required
        public string StatCode { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserStatValuesDeleteV1Request(string statCode, string userId)
        {
            StatCode = statCode;
            UserId = userId;
        }
    }

    // AdminUserStatValuesUpdateV1Request — Updates a user's stat item value
    // PATCH /social/v1/admin/namespaces/{namespace}/users/{userId}/stats/{statCode}/statitems/value
    public class AdminUserStatValuesUpdateV1Request
    {
        // Required
        public string StatCode { get; }
        public string UserId { get; }
        public SocialModels.StatItemInc Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserStatValuesUpdateV1Request(string statCode, string userId, SocialModels.StatItemInc body)
        {
            StatCode = statCode;
            UserId = userId;
            Body = body;
        }
    }

    // AdminUserStatValuesResetRequest — Resets a user's stat item value to its default
    // PUT /social/v1/admin/namespaces/{namespace}/users/{userId}/stats/{statCode}/statitems/value/reset
    public class AdminUserStatValuesResetRequest
    {
        // Required
        public string StatCode { get; }
        public string UserId { get; }
        public SocialModels.StatResetInfo Body { get; }

        // Optional
        public string Namespace { get; set; }
        public string AdditionalKey { get; set; }

        public AdminUserStatValuesResetRequest(string statCode, string userId, SocialModels.StatResetInfo body)
        {
            StatCode = statCode;
            UserId = userId;
            Body = body;
        }
    }

    // AdminUserStatValuesBulkUpdateForUsersRequest — Updates stat item values for users in bulk
    // PUT /social/v2/admin/namespaces/{namespace}/statitems/value/bulk
    public class AdminUserStatValuesBulkUpdateForUsersRequest
    {
        // Required
        public List<SocialModels.BulkUserStatItemUpdate> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserStatValuesBulkUpdateForUsersRequest(List<SocialModels.BulkUserStatItemUpdate> body)
        {
            Body = body;
        }
    }

    // AdminUserStatValuesBulkGetByCodeRequest — Retrieves stat item values for users in bulk by stat code
    // GET /social/v2/admin/namespaces/{namespace}/statitems/value/bulk/getOrDefault
    public class AdminUserStatValuesBulkGetByCodeRequest
    {
        // Required
        public string StatCode { get; }
        public List<string> UserIds { get; }

        // Optional
        public string Namespace { get; set; }
        public string AdditionalKey { get; set; }

        public AdminUserStatValuesBulkGetByCodeRequest(string statCode, List<string> userIds)
        {
            StatCode = statCode;
            UserIds = userIds;
        }
    }

    // AdminUserStatValuesListRequest — Lists a user's stat item values (legacy)
    // GET /social/v2/admin/namespaces/{namespace}/users/{userId}/statitems/value/bulk
    public class AdminUserStatValuesListRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public string AdditionalKey { get; set; }
        public List<string> StatCodes { get; set; }
        public List<string> Tags { get; set; }

        public AdminUserStatValuesListRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminUserStatValuesBulkUpdateRequest — Updates a user's stat item values in bulk
    // PUT /social/v2/admin/namespaces/{namespace}/users/{userId}/statitems/value/bulk
    public class AdminUserStatValuesBulkUpdateRequest
    {
        // Required
        public string UserId { get; }
        public List<SocialModels.BulkStatItemUpdate> Body { get; }

        // Optional
        public string Namespace { get; set; }
        public string AdditionalKey { get; set; }

        public AdminUserStatValuesBulkUpdateRequest(string userId, List<SocialModels.BulkStatItemUpdate> body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminUserStatValuesBulkGetRequest — Retrieves a user's stat item values in bulk by stat code
    // POST /social/v2/admin/namespaces/{namespace}/users/{userId}/statitems/value/bulk/getOrDefault
    public class AdminUserStatValuesBulkGetRequest
    {
        // Required
        public string UserId { get; }
        public SocialModels.BulkUserStatItemByStatCodes Body { get; }

        // Optional
        public string Namespace { get; set; }
        public string AdditionalKey { get; set; }

        public AdminUserStatValuesBulkGetRequest(string userId, SocialModels.BulkUserStatItemByStatCodes body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminUserStatValuesBulkResetRequest — Resets a user's stat item values to defaults in bulk
    // PUT /social/v2/admin/namespaces/{namespace}/users/{userId}/statitems/value/reset/bulk
    public class AdminUserStatValuesBulkResetRequest
    {
        // Required
        public string UserId { get; }
        public List<SocialModels.ADTOObjectForResettingUserStatItems> Body { get; }

        // Optional
        public string Namespace { get; set; }
        public string AdditionalKey { get; set; }

        public AdminUserStatValuesBulkResetRequest(string userId, List<SocialModels.ADTOObjectForResettingUserStatItems> body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminUserStatValuesDeleteRequest — Deletes stat items for a user
    // DELETE /social/v2/admin/namespaces/{namespace}/users/{userId}/stats/{statCode}/statitems
    public class AdminUserStatValuesDeleteRequest
    {
        // Required
        public string StatCode { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public string AdditionalKey { get; set; }

        public AdminUserStatValuesDeleteRequest(string statCode, string userId)
        {
            StatCode = statCode;
            UserId = userId;
        }
    }

    // AdminUserStatValuesUpdateRequest — Updates a user's stat item value
    // PUT /social/v2/admin/namespaces/{namespace}/users/{userId}/stats/{statCode}/statitems/value
    public class AdminUserStatValuesUpdateRequest
    {
        // Required
        public string StatCode { get; }
        public string UserId { get; }
        public SocialModels.StatItemUpdate Body { get; }

        // Optional
        public string Namespace { get; set; }
        public string AdditionalKey { get; set; }

        public AdminUserStatValuesUpdateRequest(string statCode, string userId, SocialModels.StatItemUpdate body)
        {
            StatCode = statCode;
            UserId = userId;
            Body = body;
        }
    }


    // AdminUserStatValuesResource — admin-scoped user-stat-values operations.
    public class AdminUserStatValuesResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminUserStatValuesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves stat item values for users in bulk</summary>
        /// <remarks>
        /// <para>Retrieves stat item values for users by stat code.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STATITEM [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>statCode: The stat code to filter results by.</description></item>
        /// <item><description>userIds: Comma separated user Ids</description></item>
        /// </list>
        /// </remarks>
        // BulkGetForUsers — Retrieves stat item values for users in bulk
        // GET /social/v1/admin/namespaces/{namespace}/statitems/bulk
        public async Task<List<SocialModels.UserStatItemInfo>> BulkGetForUsersAsync(
            AdminUserStatValuesBulkGetForUsersRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/social/v1/admin/namespaces/{namespace}/statitems/bulk")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("statCode", req.StatCode)
                .WithQueryParam("userIds", req.UserIds)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<SocialModels.UserStatItemInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Replaces stat item values for users in bulk</summary>
        /// <remarks>
        /// <para>Replaces stat item values for users in bulk.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STATITEM [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkSetForUsers — Replaces stat item values for users in bulk
        // PUT /social/v1/admin/namespaces/{namespace}/statitems/value/bulk
        public async Task<List<SocialModels.BulkStatOperationResult>> BulkSetForUsersAsync(
            AdminUserStatValuesBulkSetForUsersRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/social/v1/admin/namespaces/{namespace}/statitems/value/bulk")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<SocialModels.BulkStatOperationResult>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates stat item values for users in bulk</summary>
        /// <remarks>
        /// <para>Updates stat item values for users in bulk.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STATITEM [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use BulkUpdateForUsersAsync() instead. This is API v1, an older version kept for compatibility.")]
        // BulkUpdateForUsersV1 — Updates stat item values for users in bulk
        // PATCH /social/v1/admin/namespaces/{namespace}/statitems/value/bulk
        public async Task<List<SocialModels.BulkStatOperationResult>> BulkUpdateForUsersV1Async(
            AdminUserStatValuesBulkUpdateForUsersV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/social/v1/admin/namespaces/{namespace}/statitems/value/bulk")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<SocialModels.BulkStatOperationResult>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves stat item values for users, returning defaults for missing items</summary>
        /// <remarks>
        /// <para>Retrieves stat item values for users by stat code. Returns the default value for any user who does not have a stat item for the specified stat code.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STATITEM [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>statCode: The stat code to retrieve values for.</description></item>
        /// <item><description>userIds: The list of user IDs to retrieve stat item values for.</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use BulkGetByCodeAsync() instead. This is API v1, an older version kept for compatibility.")]
        // BulkGetByCodeV1 — Retrieves stat item values for users, returning defaults for missing items
        // GET /social/v1/admin/namespaces/{namespace}/statitems/value/bulk/getOrDefault
        public async Task<List<SocialModels.ADTOObjectForUserStatItemValue>> BulkGetByCodeV1Async(
            AdminUserStatValuesBulkGetByCodeV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/social/v1/admin/namespaces/{namespace}/statitems/value/bulk/getOrDefault")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("statCode", req.StatCode)
                .WithQueryParam("userIds", req.UserIds.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<SocialModels.ADTOObjectForUserStatItemValue>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Resets stat item values to defaults for users in bulk</summary>
        /// <remarks>
        /// <para>Resets stat item values for users to the default value defined in the stat configuration.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STATITEM [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkResetForUsers — Resets stat item values to defaults for users in bulk
        // PUT /social/v1/admin/namespaces/{namespace}/statitems/value/reset/bulk
        public async Task<List<SocialModels.BulkStatOperationResult>> BulkResetForUsersAsync(
            AdminUserStatValuesBulkResetForUsersRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/social/v1/admin/namespaces/{namespace}/statitems/value/reset/bulk")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<SocialModels.BulkStatOperationResult>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves stat item values for users by stat code</summary>
        /// <remarks>
        /// <para>Retrieves stat item values for all users by stat code, returning paginated results. Use `limit` and `offset` to navigate pages.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STATITEM [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>statCode: The stat code to retrieve values for.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Default is value:desc, allowed values: [value, value:asc, value:desc]</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves stat item values for users by stat code
        // GET /social/v1/admin/namespaces/{namespace}/stats/{statCode}/statitems
        public async Task<SocialModels.StatItemValuePagingSlicedResult> GetAsync(
            AdminUserStatValuesGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/social/v1/admin/namespaces/{namespace}/stats/{statCode}/statitems")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("statCode", req.StatCode)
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

            return JsonConvert.DeserializeObject<SocialModels.StatItemValuePagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists a user's stat items</summary>
        /// <remarks>
        /// <para>Lists a user's stat items, returning paginated results. Use `limit` and `offset` to navigate pages.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:STATITEM [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>isPublic: Filters results by visibility. When omitted, returns all stat items. Set to `false` to return only private stat items; set to `true` to return only public stat items.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Default is updatedAt:asc, allow values: [statCode, statCode:asc, statCode:desc, createdAt, createdAt:asc, createdAt:desc, updatedAt, updatedAt:asc, updatedAt:desc],and support sort group, eg: sortBy=statCode:asc,createdAt:desc.</description></item>
        /// <item><description>statCodes: Comma-separated stat codes to filter results by.</description></item>
        /// <item><description>tags: Comma-separated tags to filter results by.</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use ListAsync() instead. This is API v1, an older version kept for compatibility.")]
        // ListV1 — Lists a user's stat items
        // GET /social/v1/admin/namespaces/{namespace}/users/{userId}/statitems
        public async Task<SocialModels.UserStatItemPagingSlicedResult> ListV1Async(
            AdminUserStatValuesListV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/social/v1/admin/namespaces/{namespace}/users/{userId}/statitems")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("isPublic", req.IsPublic?.ToString().ToLower())
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .WithQueryParamOptional("statCodes", req.StatCodes)
                .WithQueryParamOptional("tags", req.Tags)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SocialModels.UserStatItemPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates stat items for a user in bulk</summary>
        /// <remarks>
        /// <para>Creates stat items for a user in bulk.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:STATITEM [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // BulkCreate — Creates stat items for a user in bulk
        // POST /social/v1/admin/namespaces/{namespace}/users/{userId}/statitems/bulk
        public async Task<List<SocialModels.BulkStatOperationResult>> BulkCreateAsync(
            AdminUserStatValuesBulkCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/social/v1/admin/namespaces/{namespace}/users/{userId}/statitems/bulk")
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

            return JsonConvert.DeserializeObject<List<SocialModels.BulkStatOperationResult>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Replaces a user's stat item values in bulk</summary>
        /// <remarks>
        /// <para>Replaces a user's stat item values in bulk.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:STATITEM [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // BulkSet — Replaces a user's stat item values in bulk
        // PUT /social/v1/admin/namespaces/{namespace}/users/{userId}/statitems/value/bulk
        public async Task<List<SocialModels.BulkStatOperationResult>> BulkSetAsync(
            AdminUserStatValuesBulkSetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/social/v1/admin/namespaces/{namespace}/users/{userId}/statitems/value/bulk")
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

            return JsonConvert.DeserializeObject<List<SocialModels.BulkStatOperationResult>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a user's stat item values in bulk</summary>
        /// <remarks>
        /// <para>Updates a user's stat item values in bulk.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:STATITEM [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // BulkUpdateUser — Updates a user's stat item values in bulk
        // PATCH /social/v1/admin/namespaces/{namespace}/users/{userId}/statitems/value/bulk
        public async Task<List<SocialModels.BulkStatOperationResult>> BulkUpdateUserAsync(
            AdminUserStatValuesBulkUpdateUserRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/social/v1/admin/namespaces/{namespace}/users/{userId}/statitems/value/bulk")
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

            return JsonConvert.DeserializeObject<List<SocialModels.BulkStatOperationResult>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Resets a user's stat item values to defaults in bulk</summary>
        /// <remarks>
        /// <para>Resets a user's stat item values to their defaults in bulk.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:STATITEM [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use BulkResetAsync() instead. This is API v1, an older version kept for compatibility.")]
        // BulkResetV1 — Resets a user's stat item values to defaults in bulk
        // PUT /social/v1/admin/namespaces/{namespace}/users/{userId}/statitems/value/reset/bulk
        public async Task<List<SocialModels.BulkStatOperationResult>> BulkResetV1Async(
            AdminUserStatValuesBulkResetV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/social/v1/admin/namespaces/{namespace}/users/{userId}/statitems/value/reset/bulk")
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

            return JsonConvert.DeserializeObject<List<SocialModels.BulkStatOperationResult>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a stat item for a user</summary>
        /// <remarks>
        /// <para>Creates a stat item for a user with the specified stat code.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:STATITEM [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>statCode: The stat code of the stat to create a stat item for.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a stat item for a user
        // POST /social/v1/admin/namespaces/{namespace}/users/{userId}/stats/{statCode}/statitems
        public async Task CreateAsync(
            AdminUserStatValuesCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/social/v1/admin/namespaces/{namespace}/users/{userId}/stats/{statCode}/statitems")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("statCode", req.StatCode)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Deletes a user's stat items</summary>
        /// <remarks>
        /// <para>Intended for testing. Use this operation for test cleanup only. Deletes a user's stat items for the specified stat code.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:STATITEM [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>statCode: The stat code of the stat items to delete.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use DeleteAsync() instead. This is API v1, an older version kept for compatibility.")]
        // DeleteV1 — Deletes a user's stat items
        // DELETE /social/v1/admin/namespaces/{namespace}/users/{userId}/stats/{statCode}/statitems
        public async Task DeleteV1Async(
            AdminUserStatValuesDeleteV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/social/v1/admin/namespaces/{namespace}/users/{userId}/stats/{statCode}/statitems")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("statCode", req.StatCode)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Updates a user's stat item value</summary>
        /// <remarks>
        /// <para>Updates a user's stat item value for the specified stat code.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:STATITEM [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>statCode: The stat code of the stat item to update.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use UpdateAsync() instead. This is API v1, an older version kept for compatibility.")]
        // UpdateV1 — Updates a user's stat item value
        // PATCH /social/v1/admin/namespaces/{namespace}/users/{userId}/stats/{statCode}/statitems/value
        public async Task<SocialModels.StatItemIncResult> UpdateV1Async(
            AdminUserStatValuesUpdateV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/social/v1/admin/namespaces/{namespace}/users/{userId}/stats/{statCode}/statitems/value")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("statCode", req.StatCode)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SocialModels.StatItemIncResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Resets a user's stat item value to its default</summary>
        /// <remarks>
        /// <para>Resets a user's stat item value to the default value defined in the stat configuration.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:STATITEM [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>statCode: The stat code of the stat item to reset.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>additionalKey: An optional secondary key for identifying a specific stat item variant to reset.</description></item>
        /// </list>
        /// </remarks>
        // Reset — Resets a user's stat item value to its default
        // PUT /social/v1/admin/namespaces/{namespace}/users/{userId}/stats/{statCode}/statitems/value/reset
        public async Task<SocialModels.StatItemIncResult> ResetAsync(
            AdminUserStatValuesResetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/social/v1/admin/namespaces/{namespace}/users/{userId}/stats/{statCode}/statitems/value/reset")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("statCode", req.StatCode)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("additionalKey", req.AdditionalKey)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SocialModels.StatItemIncResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates stat item values for users in bulk</summary>
        /// <remarks>
        /// <para>Updates stat item values for users in bulk using a specified update strategy. Supported strategies: `OVERRIDE` (set to new value), `INCREMENT` (add the value), `MAX` (set if larger), `MIN` (set if smaller). Each userId + statCode combination in the request must be unique to avoid race conditions; do not include duplicate entries for the same user and stat code with different strategies in the same request.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STATITEM [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkUpdateForUsers — Updates stat item values for users in bulk
        // PUT /social/v2/admin/namespaces/{namespace}/statitems/value/bulk
        public async Task<List<SocialModels.BulkStatOperationResult>> BulkUpdateForUsersAsync(
            AdminUserStatValuesBulkUpdateForUsersRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/social/v2/admin/namespaces/{namespace}/statitems/value/bulk")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<SocialModels.BulkStatOperationResult>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves stat item values for users in bulk by stat code</summary>
        /// <remarks>
        /// <para>Retrieves stat item values for users in a namespace, filtered by a stat code. Returns the default value for users who have not yet initialised the stat item.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STATITEM [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>additionalKey: Secondary identifier for scoping stat item queries.</description></item>
        /// <item><description>statCode: Identifies the stat item to retrieve values for.</description></item>
        /// <item><description>userIds: List of user IDs whose stat item values to retrieve.</description></item>
        /// </list>
        /// </remarks>
        // BulkGetByCode — Retrieves stat item values for users in bulk by stat code
        // GET /social/v2/admin/namespaces/{namespace}/statitems/value/bulk/getOrDefault
        public async Task<List<SocialModels.ADTOObjectForUserStatItemValue>> BulkGetByCodeAsync(
            AdminUserStatValuesBulkGetByCodeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/social/v2/admin/namespaces/{namespace}/statitems/value/bulk/getOrDefault")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("statCode", req.StatCode)
                .WithQueryParam("userIds", req.UserIds.ToString())
                .WithQueryParamOptional("additionalKey", req.AdditionalKey)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<SocialModels.ADTOObjectForUserStatItemValue>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists a user's stat item values (legacy)</summary>
        /// <remarks>
        /// <para>Lists all stat item values for the specified user. Deprecated — use the POST getOrDefault operation instead. Unrecognised stat codes are silently ignored. Stat items not yet initialized return their default value.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:STATITEM [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>additionalKey: Secondary identifier for scoping stat item queries.</description></item>
        /// <item><description>statCodes: Filters results to the specified stat codes.</description></item>
        /// <item><description>tags: Filters results by the specified tags.</description></item>
        /// </list>
        /// </remarks>
        // List — Lists a user's stat item values (legacy)
        // GET /social/v2/admin/namespaces/{namespace}/users/{userId}/statitems/value/bulk
        public async Task<List<SocialModels.ADTOObjectForUserStatItemValue>> ListAsync(
            AdminUserStatValuesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/social/v2/admin/namespaces/{namespace}/users/{userId}/statitems/value/bulk")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("additionalKey", req.AdditionalKey)
                .WithQueryParamOptional("statCodes", req.StatCodes)
                .WithQueryParamOptional("tags", req.Tags)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<SocialModels.ADTOObjectForUserStatItemValue>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a user's stat item values in bulk</summary>
        /// <remarks>
        /// <para>Updates a user's stat item values in bulk using a specified update strategy. Supported strategies: `OVERRIDE` (set to new value), `INCREMENT` (add the value), `MAX` (set if larger), `MIN` (set if smaller). When you specify `additionalKey`, stat items use the key `userId_additionalKey`, enabling character-level stat tracking. Avoid duplicate `statCode` entries with different strategies in the same request.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:STATITEM [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>additionalKey: Secondary identifier for scoping stat item updates. When specified, the system stores stat items under the key `userId_additionalKey`.</description></item>
        /// </list>
        /// </remarks>
        // BulkUpdate — Updates a user's stat item values in bulk
        // PUT /social/v2/admin/namespaces/{namespace}/users/{userId}/statitems/value/bulk
        public async Task<List<SocialModels.BulkStatOperationResult>> BulkUpdateAsync(
            AdminUserStatValuesBulkUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/social/v2/admin/namespaces/{namespace}/users/{userId}/statitems/value/bulk")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("additionalKey", req.AdditionalKey)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<SocialModels.BulkStatOperationResult>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a user's stat item values in bulk by stat code</summary>
        /// <remarks>
        /// <para>Retrieves stat item values for a user by stat code. Returns the default value for stats that the user has not yet initialised. Accepts up to 20 stat codes per request.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:STATITEM [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>additionalKey: Secondary identifier for scoping stat item queries.</description></item>
        /// </list>
        /// </remarks>
        // BulkGet — Retrieves a user's stat item values in bulk by stat code
        // POST /social/v2/admin/namespaces/{namespace}/users/{userId}/statitems/value/bulk/getOrDefault
        public async Task<List<SocialModels.ADTOObjectForUserStatItemValue>> BulkGetAsync(
            AdminUserStatValuesBulkGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/social/v2/admin/namespaces/{namespace}/users/{userId}/statitems/value/bulk/getOrDefault")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("additionalKey", req.AdditionalKey)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<SocialModels.ADTOObjectForUserStatItemValue>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Resets a user's stat item values to defaults in bulk</summary>
        /// <remarks>
        /// <para>Bulk reset user's statitem values for given namespace and user.</para>
        /// <para>Other detail info:</para>
        /// <para>+ *Returns*: bulk updated result</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:STATITEM [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>additionalKey: Secondary identifier for scoping stat item resets.</description></item>
        /// </list>
        /// </remarks>
        // BulkReset — Resets a user's stat item values to defaults in bulk
        // PUT /social/v2/admin/namespaces/{namespace}/users/{userId}/statitems/value/reset/bulk
        public async Task<List<SocialModels.BulkStatOperationResult>> BulkResetAsync(
            AdminUserStatValuesBulkResetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/social/v2/admin/namespaces/{namespace}/users/{userId}/statitems/value/reset/bulk")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("additionalKey", req.AdditionalKey)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<SocialModels.BulkStatOperationResult>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes stat items for a user</summary>
        /// <remarks>
        /// <para>Deletes stat items for a user with the given stat code. When you specify `additionalKey`, the system deletes only stat items matching that key; otherwise it deletes all stat items for the user.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:STATITEM [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>statCode: The stat code identifying the stat items to delete.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>additionalKey: Scopes deletion to stat items matching this key. If omitted, the operation deletes all stat items for the user under the given stat code.</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes stat items for a user
        // DELETE /social/v2/admin/namespaces/{namespace}/users/{userId}/stats/{statCode}/statitems
        public async Task DeleteAsync(
            AdminUserStatValuesDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/social/v2/admin/namespaces/{namespace}/users/{userId}/stats/{statCode}/statitems")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("statCode", req.StatCode)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("additionalKey", req.AdditionalKey)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Updates a user's stat item value</summary>
        /// <remarks>
        /// <para>Updates a stat item value for a user using a specified update strategy. Supported strategies: `OVERRIDE` (set to new value), `INCREMENT` (add the value), `MAX` (set if larger), `MIN` (set if smaller). When you specify `additionalKey`, the stat item uses the key `userId_additionalKey`.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:STATITEM [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>statCode: The stat code identifying the stat item to update.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>additionalKey: Secondary identifier for scoping the stat item update. When specified, the stat item uses the key `userId_additionalKey`.</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a user's stat item value
        // PUT /social/v2/admin/namespaces/{namespace}/users/{userId}/stats/{statCode}/statitems/value
        public async Task<SocialModels.StatItemIncResult> UpdateAsync(
            AdminUserStatValuesUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/social/v2/admin/namespaces/{namespace}/users/{userId}/stats/{statCode}/statitems/value")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("statCode", req.StatCode)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("additionalKey", req.AdditionalKey)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SocialModels.StatItemIncResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}