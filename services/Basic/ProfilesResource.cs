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
using BasicModels = AccelByte.SDK.Services.Basic.Models;

namespace AccelByte.SDK.Services.Basic
{




    // ProfilesBulkGetPublicByUserIdsRequest — Retrieves public user profile info by user IDs
    // GET /basic/v1/public/namespaces/{namespace}/profiles/public
    public class ProfilesBulkGetPublicByUserIdsRequest
    {
        // Required
        public string UserIds { get; }

        // Optional
        public string Namespace { get; set; }

        public ProfilesBulkGetPublicByUserIdsRequest(string userIds)
        {
            UserIds = userIds;
        }
    }

    // ProfilesBulkGetPublicRequest — Retrieves public user profile info in bulk by user IDs
    // POST /basic/v1/public/namespaces/{namespace}/profiles/public
    public class ProfilesBulkGetPublicRequest
    {
        // Required
        public BasicModels.UserProfileBulkRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public ProfilesBulkGetPublicRequest(BasicModels.UserProfileBulkRequest body)
        {
            Body = body;
        }
    }

    // ProfilesGetByPublicIdRequest — Retrieves public user profile by public ID
    // GET /basic/v1/public/namespaces/{namespace}/profiles/public/byPublicId
    public class ProfilesGetByPublicIdRequest
    {
        // Required
        public string PublicId { get; }

        // Optional
        public string Namespace { get; set; }

        public ProfilesGetByPublicIdRequest(string publicId)
        {
            PublicId = publicId;
        }
    }

    // ProfilesGetMyRequest — Retrieves my profile
    // GET /basic/v1/public/namespaces/{namespace}/users/me/profiles
    public class ProfilesGetMyRequest
    {
        // Optional
        public string Namespace { get; set; }

        public ProfilesGetMyRequest()
        {
        }
    }

    // ProfilesUpdateMyRequest — Updates my profile
    // PUT /basic/v1/public/namespaces/{namespace}/users/me/profiles
    public class ProfilesUpdateMyRequest
    {
        // Required
        public BasicModels.UserProfileUpdate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public ProfilesUpdateMyRequest(BasicModels.UserProfileUpdate body)
        {
            Body = body;
        }
    }

    // ProfilesCreateMyRequest — Creates my profile
    // POST /basic/v1/public/namespaces/{namespace}/users/me/profiles
    public class ProfilesCreateMyRequest
    {
        // Required
        public BasicModels.UserProfilePrivateCreate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public ProfilesCreateMyRequest(BasicModels.UserProfilePrivateCreate body)
        {
            Body = body;
        }
    }

    // ProfilesGetMyPrivateCustomAttributesRequest — Retrieves my private custom attributes
    // GET /basic/v1/public/namespaces/{namespace}/users/me/profiles/privateCustomAttributes
    public class ProfilesGetMyPrivateCustomAttributesRequest
    {
        // Optional
        public string Namespace { get; set; }

        public ProfilesGetMyPrivateCustomAttributesRequest()
        {
        }
    }

    // ProfilesUpdateMyPrivateCustomAttributesRequest — Updates my private custom attributes
    // PUT /basic/v1/public/namespaces/{namespace}/users/me/profiles/privateCustomAttributes
    public class ProfilesUpdateMyPrivateCustomAttributesRequest
    {
        // Required
        public Dictionary<string, object> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public ProfilesUpdateMyPrivateCustomAttributesRequest(Dictionary<string, object> body)
        {
            Body = body;
        }
    }

    // ProfilesGetMyZipCodeRequest — Retrieves my zip code
    // GET /basic/v1/public/namespaces/{namespace}/users/me/profiles/zipCode
    public class ProfilesGetMyZipCodeRequest
    {
        // Optional
        public string Namespace { get; set; }

        public ProfilesGetMyZipCodeRequest()
        {
        }
    }

    // ProfilesUpdateMyZipCodeRequest — Updates my zip code
    // PATCH /basic/v1/public/namespaces/{namespace}/users/me/profiles/zipCode
    public class ProfilesUpdateMyZipCodeRequest
    {
        // Required
        public BasicModels.UserZipCodeUpdate UserZipCodeUpdate { get; }

        // Optional
        public string Namespace { get; set; }

        public ProfilesUpdateMyZipCodeRequest(BasicModels.UserZipCodeUpdate userZipCodeUpdate)
        {
            UserZipCodeUpdate = userZipCodeUpdate;
        }
    }

    // ProfilesGetRequest — Retrieves user profile
    // GET /basic/v1/public/namespaces/{namespace}/users/{userId}/profiles
    public class ProfilesGetRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public ProfilesGetRequest(string userId)
        {
            UserId = userId;
        }
    }

    // ProfilesUpdateRequest — Updates user profile
    // PUT /basic/v1/public/namespaces/{namespace}/users/{userId}/profiles
    public class ProfilesUpdateRequest
    {
        // Required
        public string UserId { get; }
        public BasicModels.UserProfileUpdate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public ProfilesUpdateRequest(string userId, BasicModels.UserProfileUpdate body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // ProfilesCreateRequest — Creates user profile
    // POST /basic/v1/public/namespaces/{namespace}/users/{userId}/profiles
    public class ProfilesCreateRequest
    {
        // Required
        public string UserId { get; }
        public BasicModels.UserProfileCreate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public ProfilesCreateRequest(string userId, BasicModels.UserProfileCreate body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // ProfilesGetCustomAttributesRequest — Retrieves user custom attributes
    // GET /basic/v1/public/namespaces/{namespace}/users/{userId}/profiles/customAttributes
    public class ProfilesGetCustomAttributesRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public ProfilesGetCustomAttributesRequest(string userId)
        {
            UserId = userId;
        }
    }

    // ProfilesUpdateCustomAttributesRequest — Updates custom attributes for a user
    // PUT /basic/v1/public/namespaces/{namespace}/users/{userId}/profiles/customAttributes
    public class ProfilesUpdateCustomAttributesRequest
    {
        // Required
        public string UserId { get; }
        public Dictionary<string, object> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public ProfilesUpdateCustomAttributesRequest(string userId, Dictionary<string, object> body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // ProfilesGetPublicRequest — Retrieves public user profile info
    // GET /basic/v1/public/namespaces/{namespace}/users/{userId}/profiles/public
    public class ProfilesGetPublicRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public ProfilesGetPublicRequest(string userId)
        {
            UserId = userId;
        }
    }

    // ProfilesUpdateStatusRequest — Updates user profile status
    // PATCH /basic/v1/public/namespaces/{namespace}/users/{userId}/profiles/status
    public class ProfilesUpdateStatusRequest
    {
        // Required
        public string UserId { get; }
        public BasicModels.UserProfileStatusUpdate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public ProfilesUpdateStatusRequest(string userId, BasicModels.UserProfileStatusUpdate body)
        {
            UserId = userId;
            Body = body;
        }
    }


    // ProfilesResource — public-scoped profiles operations.
    public class ProfilesResource
    {
        private readonly IAccelByteInstance _sdk;

        public ProfilesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves public user profile info by user IDs</summary>
        /// <remarks>
        /// <para>Retrieves public profile information for the specified user IDs.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userIds: User IDs, should follow UUID version 4 without hyphen, separate the IDs using comma</description></item>
        /// </list>
        /// </remarks>
        // BulkGetPublicByUserIds — Retrieves public user profile info by user IDs
        // GET /basic/v1/public/namespaces/{namespace}/profiles/public
        public async Task<List<BasicModels.UserProfilePublicInfo>> BulkGetPublicByUserIdsAsync(
            ProfilesBulkGetPublicByUserIdsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/basic/v1/public/namespaces/{namespace}/profiles/public")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                
                .WithQueryParam("userIds", req.UserIds)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<BasicModels.UserProfilePublicInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves public user profile info in bulk by user IDs</summary>
        /// <remarks>
        /// <para>Retrieves public profile information for a list of user IDs.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkGetPublic — Retrieves public user profile info in bulk by user IDs
        // POST /basic/v1/public/namespaces/{namespace}/profiles/public
        public async Task<List<BasicModels.UserProfilePublicInfo>> BulkGetPublicAsync(
            ProfilesBulkGetPublicRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/basic/v1/public/namespaces/{namespace}/profiles/public")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<BasicModels.UserProfilePublicInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves public user profile by public ID</summary>
        /// <remarks>
        /// <para>Retrieves the public user profile associated with the given public ID.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>publicId: User public id</description></item>
        /// </list>
        /// </remarks>
        // GetByPublicId — Retrieves public user profile by public ID
        // GET /basic/v1/public/namespaces/{namespace}/profiles/public/byPublicId
        public async Task<BasicModels.UserProfilePublicInfo> GetByPublicIdAsync(
            ProfilesGetByPublicIdRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/basic/v1/public/namespaces/{namespace}/profiles/public/byPublicId")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                
                .WithQueryParam("publicId", req.PublicId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<BasicModels.UserProfilePublicInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves my profile</summary>
        /// <remarks>
        /// <para>Retrieves the profile of the authenticated user in the specified namespace. Use the publisher namespace to get the publisher user profile, or the game namespace to get the game user profile. Language format: `en`, `en-US`. Timezone: IANA format, e.g. `Asia/Shanghai`.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:PROFILE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetMy — Retrieves my profile
        // GET /basic/v1/public/namespaces/{namespace}/users/me/profiles
        public async Task<BasicModels.UserProfilePrivateInfo> GetMyAsync(
            ProfilesGetMyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/basic/v1/public/namespaces/{namespace}/users/me/profiles")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<BasicModels.UserProfilePrivateInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates my profile</summary>
        /// <remarks>
        /// <para>Updates the authenticated user's profile in the target namespace. If the token's namespace differs from the target namespace, AccelByte automatically maps the user ID. Language format: `en`, `en-US`. Timezone: IANA format, e.g. `Asia/Shanghai`.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:PROFILE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateMy — Updates my profile
        // PUT /basic/v1/public/namespaces/{namespace}/users/me/profiles
        public async Task<BasicModels.UserProfilePrivateInfo> UpdateMyAsync(
            ProfilesUpdateMyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/basic/v1/public/namespaces/{namespace}/users/me/profiles")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<BasicModels.UserProfilePrivateInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates my profile</summary>
        /// <remarks>
        /// <para>Creates the authenticated user's profile in the specified namespace. Use the publisher namespace to create a publisher user profile, or the game namespace for a game user profile. Language format: `en`, `en-US`. Timezone: IANA format, e.g. `Asia/Shanghai`.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:PROFILE [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // CreateMy — Creates my profile
        // POST /basic/v1/public/namespaces/{namespace}/users/me/profiles
        public async Task<BasicModels.UserProfilePrivateInfo> CreateMyAsync(
            ProfilesCreateMyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/basic/v1/public/namespaces/{namespace}/users/me/profiles")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<BasicModels.UserProfilePrivateInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves my private custom attributes</summary>
        /// <remarks>
        /// <para>Retrieves the private custom attributes of the authenticated user's profile.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:PROFILE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetMyPrivateCustomAttributes — Retrieves my private custom attributes
        // GET /basic/v1/public/namespaces/{namespace}/users/me/profiles/privateCustomAttributes
        public async Task<Dictionary<string, object>> GetMyPrivateCustomAttributesAsync(
            ProfilesGetMyPrivateCustomAttributesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/basic/v1/public/namespaces/{namespace}/users/me/profiles/privateCustomAttributes")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<Dictionary<string, object>>(Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates my private custom attributes</summary>
        /// <remarks>
        /// <para>Updates the private custom attributes of the authenticated user's profile. The body must be a JSON object.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:PROFILE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateMyPrivateCustomAttributes — Updates my private custom attributes
        // PUT /basic/v1/public/namespaces/{namespace}/users/me/profiles/privateCustomAttributes
        public async Task<Dictionary<string, object>> UpdateMyPrivateCustomAttributesAsync(
            ProfilesUpdateMyPrivateCustomAttributesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/basic/v1/public/namespaces/{namespace}/users/me/profiles/privateCustomAttributes")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<Dictionary<string, object>>(Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves my zip code</summary>
        /// <remarks>
        /// <para>Retrieves the zip code from the authenticated user's profile.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:PROFILE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetMyZipCode — Retrieves my zip code
        // GET /basic/v1/public/namespaces/{namespace}/users/me/profiles/zipCode
        public async Task<BasicModels.UserZipCode> GetMyZipCodeAsync(
            ProfilesGetMyZipCodeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/basic/v1/public/namespaces/{namespace}/users/me/profiles/zipCode")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<BasicModels.UserZipCode>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates my zip code</summary>
        /// <remarks>
        /// <para>Updates the zip code in the authenticated user's profile.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:PROFILE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateMyZipCode — Updates my zip code
        // PATCH /basic/v1/public/namespaces/{namespace}/users/me/profiles/zipCode
        public async Task<BasicModels.UserZipCode> UpdateMyZipCodeAsync(
            ProfilesUpdateMyZipCodeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/basic/v1/public/namespaces/{namespace}/users/me/profiles/zipCode")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.UserZipCodeUpdate)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<BasicModels.UserZipCode>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves user profile</summary>
        /// <remarks>
        /// <para>Retrieves the profile of the specified user.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:PROFILE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves user profile
        // GET /basic/v1/public/namespaces/{namespace}/users/{userId}/profiles
        public async Task<BasicModels.UserProfileInfo> GetAsync(
            ProfilesGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/basic/v1/public/namespaces/{namespace}/users/{userId}/profiles")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<BasicModels.UserProfileInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates user profile</summary>
        /// <remarks>
        /// <para>Updates the profile of the specified user. Language format: `en`, `en-US`. Timezone: IANA format, e.g. `Asia/Shanghai`.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:PROFILE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates user profile
        // PUT /basic/v1/public/namespaces/{namespace}/users/{userId}/profiles
        public async Task<BasicModels.UserProfileInfo> UpdateAsync(
            ProfilesUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/basic/v1/public/namespaces/{namespace}/users/{userId}/profiles")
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

            return JsonConvert.DeserializeObject<BasicModels.UserProfileInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates user profile</summary>
        /// <remarks>
        /// <para>Creates a profile for the specified user. Language format: `en`, `en-US`. Timezone: IANA format, e.g. `Asia/Shanghai`.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:PROFILE [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates user profile
        // POST /basic/v1/public/namespaces/{namespace}/users/{userId}/profiles
        public async Task<BasicModels.UserProfileInfo> CreateAsync(
            ProfilesCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/basic/v1/public/namespaces/{namespace}/users/{userId}/profiles")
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

            return JsonConvert.DeserializeObject<BasicModels.UserProfileInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves user custom attributes</summary>
        /// <remarks>
        /// <para>Retrieves the custom attributes of the specified user's profile.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GetCustomAttributes — Retrieves user custom attributes
        // GET /basic/v1/public/namespaces/{namespace}/users/{userId}/profiles/customAttributes
        public async Task<Dictionary<string, object>> GetCustomAttributesAsync(
            ProfilesGetCustomAttributesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/basic/v1/public/namespaces/{namespace}/users/{userId}/profiles/customAttributes")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<Dictionary<string, object>>(Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates custom attributes for a user</summary>
        /// <remarks>
        /// <para>Updates the custom attributes of the specified user's profile. The body must be a JSON object.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:PROFILE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // UpdateCustomAttributes — Updates custom attributes for a user
        // PUT /basic/v1/public/namespaces/{namespace}/users/{userId}/profiles/customAttributes
        public async Task<Dictionary<string, object>> UpdateCustomAttributesAsync(
            ProfilesUpdateCustomAttributesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/basic/v1/public/namespaces/{namespace}/users/{userId}/profiles/customAttributes")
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

            return JsonConvert.DeserializeObject<Dictionary<string, object>>(Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves public user profile info</summary>
        /// <remarks>
        /// <para>Retrieves the public profile of the specified user.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GetPublic — Retrieves public user profile info
        // GET /basic/v1/public/namespaces/{namespace}/users/{userId}/profiles/public
        public async Task<BasicModels.UserProfilePublicInfo> GetPublicAsync(
            ProfilesGetPublicRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/basic/v1/public/namespaces/{namespace}/users/{userId}/profiles/public")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<BasicModels.UserProfilePublicInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates user profile status</summary>
        /// <remarks>
        /// <para>Updates the status of the specified user's profile to `ACTIVE` or `INACTIVE`.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:PROFILE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // UpdateStatus — Updates user profile status
        // PATCH /basic/v1/public/namespaces/{namespace}/users/{userId}/profiles/status
        public async Task<BasicModels.UserProfileInfo> UpdateStatusAsync(
            ProfilesUpdateStatusRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/basic/v1/public/namespaces/{namespace}/users/{userId}/profiles/status")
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

            return JsonConvert.DeserializeObject<BasicModels.UserProfileInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminProfilesGetByPublicIdRequest — Retrieves user profile by public ID
    // GET /basic/v1/admin/namespaces/{namespace}/profiles/byPublicId
    public class AdminProfilesGetByPublicIdRequest
    {
        // Required
        public string PublicId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminProfilesGetByPublicIdRequest(string publicId)
        {
            PublicId = publicId;
        }
    }

    // AdminProfilesBulkGetPublicRequest — Retrieves public user profile info by user IDs
    // POST /basic/v1/admin/namespaces/{namespace}/profiles/public
    public class AdminProfilesBulkGetPublicRequest
    {
        // Required
        public BasicModels.UserProfileBulkRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminProfilesBulkGetPublicRequest(BasicModels.UserProfileBulkRequest body)
        {
            Body = body;
        }
    }

    // AdminProfilesGetRequest — Retrieves user profile
    // GET /basic/v1/admin/namespaces/{namespace}/users/{userId}/profiles
    public class AdminProfilesGetRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminProfilesGetRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminProfilesUpdateRequest — Updates user profile
    // PUT /basic/v1/admin/namespaces/{namespace}/users/{userId}/profiles
    public class AdminProfilesUpdateRequest
    {
        // Required
        public string UserId { get; }
        public BasicModels.UserProfileAdmin Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminProfilesUpdateRequest(string userId, BasicModels.UserProfileAdmin body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminProfilesDeleteRequest — Deletes user profile
    // DELETE /basic/v1/admin/namespaces/{namespace}/users/{userId}/profiles
    public class AdminProfilesDeleteRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminProfilesDeleteRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminProfilesGetCustomAttributesRequest — Retrieves user custom attributes
    // GET /basic/v1/admin/namespaces/{namespace}/users/{userId}/profiles/customAttributes
    public class AdminProfilesGetCustomAttributesRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminProfilesGetCustomAttributesRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminProfilesUpdateCustomAttributesRequest — Updates custom attributes for a user
    // PUT /basic/v1/admin/namespaces/{namespace}/users/{userId}/profiles/customAttributes
    public class AdminProfilesUpdateCustomAttributesRequest
    {
        // Required
        public string UserId { get; }
        public Dictionary<string, object> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminProfilesUpdateCustomAttributesRequest(string userId, Dictionary<string, object> body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminProfilesGetPrivateCustomAttributesRequest — Retrieves user private custom attributes
    // GET /basic/v1/admin/namespaces/{namespace}/users/{userId}/profiles/privateCustomAttributes
    public class AdminProfilesGetPrivateCustomAttributesRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminProfilesGetPrivateCustomAttributesRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminProfilesUpdatePrivateCustomAttributesRequest — Updates private custom attributes for a user
    // PUT /basic/v1/admin/namespaces/{namespace}/users/{userId}/profiles/privateCustomAttributes
    public class AdminProfilesUpdatePrivateCustomAttributesRequest
    {
        // Required
        public string UserId { get; }
        public Dictionary<string, object> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminProfilesUpdatePrivateCustomAttributesRequest(string userId, Dictionary<string, object> body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminProfilesUpdateStatusRequest — Updates user profile status
    // PATCH /basic/v1/admin/namespaces/{namespace}/users/{userId}/profiles/status
    public class AdminProfilesUpdateStatusRequest
    {
        // Required
        public string UserId { get; }
        public BasicModels.UserProfileStatusUpdate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminProfilesUpdateStatusRequest(string userId, BasicModels.UserProfileStatusUpdate body)
        {
            UserId = userId;
            Body = body;
        }
    }


    // AdminProfilesResource — admin-scoped profiles operations.
    public class AdminProfilesResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminProfilesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves user profile by public ID</summary>
        /// <remarks>
        /// <para>Retrieves a user profile by its public ID.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:PROFILE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>publicId: User public id</description></item>
        /// </list>
        /// </remarks>
        // GetByPublicId — Retrieves user profile by public ID
        // GET /basic/v1/admin/namespaces/{namespace}/profiles/byPublicId
        public async Task<BasicModels.UserProfileInfo> GetByPublicIdAsync(
            AdminProfilesGetByPublicIdRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/basic/v1/admin/namespaces/{namespace}/profiles/byPublicId")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("publicId", req.PublicId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<BasicModels.UserProfileInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves public user profile info by user IDs</summary>
        /// <remarks>
        /// <para>Retrieves public user profile information for a list of user IDs. Accepts up to 100 user IDs per request.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkGetPublic — Retrieves public user profile info by user IDs
        // POST /basic/v1/admin/namespaces/{namespace}/profiles/public
        public async Task<List<BasicModels.UserProfilePublicInfo>> BulkGetPublicAsync(
            AdminProfilesBulkGetPublicRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/basic/v1/admin/namespaces/{namespace}/profiles/public")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<BasicModels.UserProfilePublicInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves user profile</summary>
        /// <remarks>
        /// <para>Retrieves the profile of the specified user.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:PROFILE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves user profile
        // GET /basic/v1/admin/namespaces/{namespace}/users/{userId}/profiles
        public async Task<BasicModels.UserProfilePrivateInfo> GetAsync(
            AdminProfilesGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/basic/v1/admin/namespaces/{namespace}/users/{userId}/profiles")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<BasicModels.UserProfilePrivateInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates user profile</summary>
        /// <remarks>
        /// <para>Updates the profile of the specified user.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:PROFILE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates user profile
        // PUT /basic/v1/admin/namespaces/{namespace}/users/{userId}/profiles
        public async Task<BasicModels.UserProfilePrivateInfo> UpdateAsync(
            AdminProfilesUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/basic/v1/admin/namespaces/{namespace}/users/{userId}/profiles")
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

            return JsonConvert.DeserializeObject<BasicModels.UserProfilePrivateInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes user profile</summary>
        /// <remarks>
        /// <para>Deletes the profile of the specified user.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:PROFILE [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes user profile
        // DELETE /basic/v1/admin/namespaces/{namespace}/users/{userId}/profiles
        public async Task<BasicModels.UserProfilePrivateInfo> DeleteAsync(
            AdminProfilesDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/basic/v1/admin/namespaces/{namespace}/users/{userId}/profiles")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<BasicModels.UserProfilePrivateInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves user custom attributes</summary>
        /// <remarks>
        /// <para>Retrieves the custom attributes of the specified user's profile.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:PROFILE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GetCustomAttributes — Retrieves user custom attributes
        // GET /basic/v1/admin/namespaces/{namespace}/users/{userId}/profiles/customAttributes
        public async Task<Dictionary<string, object>> GetCustomAttributesAsync(
            AdminProfilesGetCustomAttributesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/basic/v1/admin/namespaces/{namespace}/users/{userId}/profiles/customAttributes")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<Dictionary<string, object>>(Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates custom attributes for a user</summary>
        /// <remarks>
        /// <para>Updates the custom attributes of the specified user's profile. The body must be a JSON object.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:PROFILE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // UpdateCustomAttributes — Updates custom attributes for a user
        // PUT /basic/v1/admin/namespaces/{namespace}/users/{userId}/profiles/customAttributes
        public async Task<Dictionary<string, object>> UpdateCustomAttributesAsync(
            AdminProfilesUpdateCustomAttributesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/basic/v1/admin/namespaces/{namespace}/users/{userId}/profiles/customAttributes")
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

            return JsonConvert.DeserializeObject<Dictionary<string, object>>(Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves user private custom attributes</summary>
        /// <remarks>
        /// <para>Retrieves the private custom attributes of the specified user's profile.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:PROFILE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GetPrivateCustomAttributes — Retrieves user private custom attributes
        // GET /basic/v1/admin/namespaces/{namespace}/users/{userId}/profiles/privateCustomAttributes
        public async Task<Dictionary<string, object>> GetPrivateCustomAttributesAsync(
            AdminProfilesGetPrivateCustomAttributesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/basic/v1/admin/namespaces/{namespace}/users/{userId}/profiles/privateCustomAttributes")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<Dictionary<string, object>>(Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates private custom attributes for a user</summary>
        /// <remarks>
        /// <para>Updates the private custom attributes of the specified user's profile. The body must be a JSON object.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:PROFILE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // UpdatePrivateCustomAttributes — Updates private custom attributes for a user
        // PUT /basic/v1/admin/namespaces/{namespace}/users/{userId}/profiles/privateCustomAttributes
        public async Task<Dictionary<string, object>> UpdatePrivateCustomAttributesAsync(
            AdminProfilesUpdatePrivateCustomAttributesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/basic/v1/admin/namespaces/{namespace}/users/{userId}/profiles/privateCustomAttributes")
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

            return JsonConvert.DeserializeObject<Dictionary<string, object>>(Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates user profile status</summary>
        /// <remarks>
        /// <para>Updates the status of the specified user's profile to `ACTIVE` or `INACTIVE`.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:PROFILE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // UpdateStatus — Updates user profile status
        // PATCH /basic/v1/admin/namespaces/{namespace}/users/{userId}/profiles/status
        public async Task<BasicModels.UserProfilePrivateInfo> UpdateStatusAsync(
            AdminProfilesUpdateStatusRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/basic/v1/admin/namespaces/{namespace}/users/{userId}/profiles/status")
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

            return JsonConvert.DeserializeObject<BasicModels.UserProfilePrivateInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}