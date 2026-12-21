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
using GdprModels = AccelByte.SDK.Services.Gdpr.Models;

namespace AccelByte.SDK.Services.Gdpr
{




    // UserAccessRequestsListRequest — Retrieves personal data requests for the specified user
    // GET /gdpr/public/namespaces/{namespace}/users/{userId}/requests
    public class UserAccessRequestsListRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public UserAccessRequestsListRequest(string userId)
        {
            UserId = userId;
        }
    }

    // UserAccessRequestsSubmitRequest — Submits a personal data retrieval request for the specified user
    // POST /gdpr/public/namespaces/{namespace}/users/{userId}/requests
    public class UserAccessRequestsSubmitRequest
    {
        // Required
        public string UserId { get; }
        public string Password { get; }

        // Optional
        public string Namespace { get; set; }
        public string LanguageTag { get; set; }

        public UserAccessRequestsSubmitRequest(string userId, string password)
        {
            UserId = userId;
            Password = password;
        }
    }

    // UserAccessRequestsCancelRequest — Cancels a user's pending personal data request
    // DELETE /gdpr/public/namespaces/{namespace}/users/{userId}/requests/{requestDate}
    public class UserAccessRequestsCancelRequest
    {
        // Required
        public string RequestDate { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public UserAccessRequestsCancelRequest(string requestDate, string userId)
        {
            RequestDate = requestDate;
            UserId = userId;
        }
    }

    // UserAccessRequestsGenerateDownloadUrlRequest — Generates a personal data download URL for the specified request
    // POST /gdpr/public/namespaces/{namespace}/users/{userId}/requests/{requestDate}/generate
    public class UserAccessRequestsGenerateDownloadUrlRequest
    {
        // Required
        public string RequestDate { get; }
        public string UserId { get; }
        public string Password { get; }

        // Optional
        public string Namespace { get; set; }

        public UserAccessRequestsGenerateDownloadUrlRequest(string requestDate, string userId, string password)
        {
            RequestDate = requestDate;
            UserId = userId;
            Password = password;
        }
    }

    // UserAccessRequestsSubmitHeadlessMyRequest — Submit my headless personal data request
    // POST /gdpr/public/users/me/headless/requests
    public class UserAccessRequestsSubmitHeadlessMyRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string Email { get; set; }
        public string LanguageTag { get; set; }

        public UserAccessRequestsSubmitHeadlessMyRequest()
        {
        }
    }

    // UserAccessRequestsGenerateHeadlessDownloadUrlMyRequest — Generate my headless personal data download url
    // POST /gdpr/public/users/me/headless/requests/{requestDate}/generate
    public class UserAccessRequestsGenerateHeadlessDownloadUrlMyRequest
    {
        // Required
        public string RequestDate { get; }

        // Optional
        public string Namespace { get; set; }

        public UserAccessRequestsGenerateHeadlessDownloadUrlMyRequest(string requestDate)
        {
            RequestDate = requestDate;
        }
    }

    // UserAccessRequestsListMyRequest — Get my personal data requests
    // GET /gdpr/public/users/me/requests
    public class UserAccessRequestsListMyRequest
    {
        // Optional
        public string Namespace { get; set; }

        public UserAccessRequestsListMyRequest()
        {
        }
    }

    // UserAccessRequestsSubmitMyRequest — Submit my personal data request
    // POST /gdpr/public/users/me/requests
    public class UserAccessRequestsSubmitMyRequest
    {
        // Required
        public string PlatformId { get; }
        public string PlatformToken { get; }

        // Optional
        public string Namespace { get; set; }
        public string Email { get; set; }
        public string LanguageTag { get; set; }

        public UserAccessRequestsSubmitMyRequest(string platformId, string platformToken)
        {
            PlatformId = platformId;
            PlatformToken = platformToken;
        }
    }

    // UserAccessRequestsCancelMyRequest — Cancel my personal data request
    // DELETE /gdpr/public/users/me/requests/{requestDate}
    public class UserAccessRequestsCancelMyRequest
    {
        // Required
        public string RequestDate { get; }

        // Optional
        public string Namespace { get; set; }

        public UserAccessRequestsCancelMyRequest(string requestDate)
        {
            RequestDate = requestDate;
        }
    }


    // UserAccessRequestsResource — public-scoped user-access-requests operations.
    public class UserAccessRequestsResource
    {
        private readonly IAccelByteInstance _sdk;

        public UserAccessRequestsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves personal data requests for the specified user</summary>
        /// <remarks>
        /// <para>Lists personal data requests for the specified user. Supports offset-based pagination using the `limit` and `offset` parameters.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // List — Retrieves personal data requests for the specified user
        // GET /gdpr/public/namespaces/{namespace}/users/{userId}/requests
        public async Task<GdprModels.ModelsUserPersonalDataResponse> ListAsync(
            UserAccessRequestsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/gdpr/public/namespaces/{namespace}/users/{userId}/requests")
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

            return JsonConvert.DeserializeObject<GdprModels.ModelsUserPersonalDataResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Submits a personal data retrieval request for the specified user</summary>
        /// <remarks>
        /// <para>Submit personal data retrieval request.</para>
        /// <para>Scope: account</para>
        /// <para>### Request Header: </para>
        /// <para>- **Content-Type: application/x-www-form-urlencoded**</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>languageTag: IETF language tag for the notification email, such as `en` or `fr`.</description></item>
        /// <item><description>password: IAM password of the user</description></item>
        /// </list>
        /// </remarks>
        // Submit — Submits a personal data retrieval request for the specified user
        // POST /gdpr/public/namespaces/{namespace}/users/{userId}/requests
        public async Task<GdprModels.ModelsDataRetrievalResponse> SubmitAsync(
            UserAccessRequestsSubmitRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/gdpr/public/namespaces/{namespace}/users/{userId}/requests")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithFormParamOptional("languageTag", req.LanguageTag)
                .WithFormParam("password", req.Password)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GdprModels.ModelsDataRetrievalResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Cancels a user's pending personal data request</summary>
        /// <remarks>
        /// <para>Cancel user's personal data requests</para>
        /// <para>Requires valid user access token</para>
        /// <para>Scope: account</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>requestDate: Request date in RFC3339 format</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Cancel — Cancels a user's pending personal data request
        // DELETE /gdpr/public/namespaces/{namespace}/users/{userId}/requests/{requestDate}
        public async Task CancelAsync(
            UserAccessRequestsCancelRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/gdpr/public/namespaces/{namespace}/users/{userId}/requests/{requestDate}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("requestDate", req.RequestDate)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Generates a personal data download URL for the specified request</summary>
        /// <remarks>
        /// <para>Generates a download URL for the requested personal data. The caller must be authenticated with a valid user access token.</para>
        /// <para>### Request Header:</para>
        /// <para>- **Content-Type: application/x-www-form-urlencoded**</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>requestDate: Request date in RFC3339 format</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>password: IAM password of the user</description></item>
        /// </list>
        /// </remarks>
        // GenerateDownloadUrl — Generates a personal data download URL for the specified request
        // POST /gdpr/public/namespaces/{namespace}/users/{userId}/requests/{requestDate}/generate
        public async Task<GdprModels.ModelsUserDataURL> GenerateDownloadUrlAsync(
            UserAccessRequestsGenerateDownloadUrlRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/gdpr/public/namespaces/{namespace}/users/{userId}/requests/{requestDate}/generate")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("requestDate", req.RequestDate)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithFormParam("password", req.Password)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GdprModels.ModelsUserDataURL>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Submit my headless personal data request</summary>
        /// <remarks>
        /// <para>Submit a Personal Data Request for headless account scenario (without a password).</para>
        /// <para>**Typically used by web portal** to invoke headless player GDPR using 3rd platform web authentication.</para>
        /// <para>Requires a valid access token and a fresh **gdpr_token** cookie (max-age 5 minutes).</para>
        /// <para>The gdpr_token is issued by the IAM service during 3rd platform web authentication.</para>
        /// <para>If a full account is available, use &amp;lt;code&amp;gt;POST /gdpr/public/namespaces/{namespace}/users/{userId}/requests&amp;lt;/code&amp;gt; instead.</para>
        /// <para>### Request Header:</para>
        /// <para>- **Content-Type: application/x-www-form-urlencoded**</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>email: Email address to receive notifications and download links when the generated data is ready.</description></item>
        /// <item><description>languageTag: Language tag for the notification email</description></item>
        /// </list>
        /// </remarks>
        // SubmitHeadlessMy — Submit my headless personal data request
        // POST /gdpr/public/users/me/headless/requests
        public async Task<GdprModels.ModelsDataRetrievalResponse> SubmitHeadlessMyAsync(
            UserAccessRequestsSubmitHeadlessMyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/gdpr/public/users/me/headless/requests")
                .WithBearerToken(ct)
                .WithFormParamOptional("email", req.Email)
                .WithFormParamOptional("languageTag", req.LanguageTag)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GdprModels.ModelsDataRetrievalResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Generate my headless personal data download url</summary>
        /// <remarks>
        /// <para>Generate a download url for a completed Personal Data Request for headless account scenario (without a password).</para>
        /// <para>**Typically used by web portal** to invoke headless player GDPR using 3rd platform web authentication.</para>
        /// <para>Requires a valid access token and a fresh **gdpr_token** cookie (max-age 5 minutes).</para>
        /// <para>The gdpr_token is issued by the IAM service during 3rd platform web authentication.</para>
        /// <para>If a full account is available, use &amp;lt;code&amp;gt;POST /gdpr/public/namespaces/{namespace}/users/{userId}/requests/{requestDate}/generate&amp;lt;/code&amp;gt; instead.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>requestDate: Request date in RFC3339 format</description></item>
        /// </list>
        /// </remarks>
        // GenerateHeadlessDownloadUrlMy — Generate my headless personal data download url
        // POST /gdpr/public/users/me/headless/requests/{requestDate}/generate
        public async Task<GdprModels.ModelsUserDataURL> GenerateHeadlessDownloadUrlMyAsync(
            UserAccessRequestsGenerateHeadlessDownloadUrlMyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/gdpr/public/users/me/headless/requests/{requestDate}/generate")
                .WithPathParam("requestDate", req.RequestDate)
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GdprModels.ModelsUserDataURL>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Get my personal data requests</summary>
        /// <remarks>
        /// <para>List my personal data requests. Requires a valid access token.</para>
        /// </remarks>
        // ListMy — Get my personal data requests
        // GET /gdpr/public/users/me/requests
        public async Task<GdprModels.ModelsUserPersonalDataResponse> ListMyAsync(
            UserAccessRequestsListMyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/gdpr/public/users/me/requests")
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GdprModels.ModelsUserPersonalDataResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Submit my personal data request</summary>
        /// <remarks>
        /// <para>Submit a Personal Data Request authenticated by a platform token.</para>
        /// <para>Requires a valid access token.</para>
        /// <para>This endpoint is intended for **in-game use** only and requires a valid platformId and platform token.</para>
        /// <para>If a full account is available, use &amp;lt;code&amp;gt;POST /gdpr/public/namespaces/{namespace}/users/{userId}/requests&amp;lt;/code&amp;gt; instead.</para>
        /// <para>### Request Header:</para>
        /// <para>- **Content-Type: application/x-www-form-urlencoded**</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>email: Email address to receive notifications and download links when the generated data is ready.</description></item>
        /// <item><description>languageTag: Language tag for the notification email</description></item>
        /// <item><description>platformId: Platform ID</description></item>
        /// <item><description>platformToken: Platform token</description></item>
        /// </list>
        /// </remarks>
        // SubmitMy — Submit my personal data request
        // POST /gdpr/public/users/me/requests
        public async Task<GdprModels.ModelsDataRetrievalResponse> SubmitMyAsync(
            UserAccessRequestsSubmitMyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/gdpr/public/users/me/requests")
                .WithBearerToken(ct)
                .WithFormParamOptional("email", req.Email)
                .WithFormParamOptional("languageTag", req.LanguageTag)
                .WithFormParam("platformId", req.PlatformId)
                .WithFormParam("platformToken", req.PlatformToken)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GdprModels.ModelsDataRetrievalResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Cancel my personal data request</summary>
        /// <remarks>
        /// <para>Cancel a pending Personal Data Request by its request date. Requires a valid access token.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>requestDate: Request date (RFC3339 format)</description></item>
        /// </list>
        /// </remarks>
        // CancelMy — Cancel my personal data request
        // DELETE /gdpr/public/users/me/requests/{requestDate}
        public async Task CancelMyAsync(
            UserAccessRequestsCancelMyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/gdpr/public/users/me/requests/{requestDate}")
                .WithPathParam("requestDate", req.RequestDate)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

    }

    // AdminUserAccessRequestsListAllRequest — Lists personal data requests across the namespace
    // GET /gdpr/admin/namespaces/{namespace}/requests
    public class AdminUserAccessRequestsListAllRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public DateTime? RequestDate { get; set; }

        public AdminUserAccessRequestsListAllRequest()
        {
        }
    }

    // AdminUserAccessRequestsListRequest — Retrieves personal data requests for a specific user
    // GET /gdpr/admin/namespaces/{namespace}/users/{userId}/requests
    public class AdminUserAccessRequestsListRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminUserAccessRequestsListRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminUserAccessRequestsSubmitRequest — Submits a personal data retrieval request for a user
    // POST /gdpr/admin/namespaces/{namespace}/users/{userId}/requests
    public class AdminUserAccessRequestsSubmitRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public string Password { get; set; }

        public AdminUserAccessRequestsSubmitRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminUserAccessRequestsCancelRequest — Cancels a user's pending personal data request
    // DELETE /gdpr/admin/namespaces/{namespace}/users/{userId}/requests/{requestDate}
    public class AdminUserAccessRequestsCancelRequest
    {
        // Required
        public DateTime RequestDate { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserAccessRequestsCancelRequest(DateTime requestDate, string userId)
        {
            RequestDate = requestDate;
            UserId = userId;
        }
    }

    // AdminUserAccessRequestsGenerateDownloadUrlRequest — Generates a personal data download URL for the specified request
    // POST /gdpr/admin/namespaces/{namespace}/users/{userId}/requests/{requestDate}/generate
    public class AdminUserAccessRequestsGenerateDownloadUrlRequest
    {
        // Required
        public DateTime RequestDate { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public string Password { get; set; }

        public AdminUserAccessRequestsGenerateDownloadUrlRequest(DateTime requestDate, string userId)
        {
            RequestDate = requestDate;
            UserId = userId;
        }
    }


    // AdminUserAccessRequestsResource — admin-scoped user-access-requests operations.
    public class AdminUserAccessRequestsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminUserAccessRequestsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists personal data requests across the namespace</summary>
        /// <remarks>
        /// <para>Lists personal data requests across all users in the namespace for the specified date. Supports offset-based pagination using the `limit` and `offset` parameters.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:INFORMATION:USER [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>requestDate: Request date with format YYYY-MM-DD. Default value today UTC</description></item>
        /// </list>
        /// </remarks>
        // ListAll — Lists personal data requests across the namespace
        // GET /gdpr/admin/namespaces/{namespace}/requests
        public async Task<GdprModels.ModelsListPersonalDataResponse> ListAllAsync(
            AdminUserAccessRequestsListAllRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/gdpr/admin/namespaces/{namespace}/requests")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("requestDate", req.RequestDate?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GdprModels.ModelsListPersonalDataResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves personal data requests for a specific user</summary>
        /// <remarks>
        /// <para>Lists personal data requests for the specified user. Supports offset-based pagination using the `limit` and `offset` parameters.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:INFORMATION:USER:{userId} [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // List — Retrieves personal data requests for a specific user
        // GET /gdpr/admin/namespaces/{namespace}/users/{userId}/requests
        public async Task<GdprModels.ModelsUserPersonalDataResponse> ListAsync(
            AdminUserAccessRequestsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/gdpr/admin/namespaces/{namespace}/users/{userId}/requests")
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

            return JsonConvert.DeserializeObject<GdprModels.ModelsUserPersonalDataResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Submits a personal data retrieval request for a user</summary>
        /// <remarks>
        /// <para>Submits a personal data retrieval request for the specified user.</para>
        /// <para>### Request Header:</para>
        /// <para>- **Content-Type: application/x-www-form-urlencoded**</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:INFORMATION:USER:{userId} [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>password: IAM password of the user, required if admin requests their own data</description></item>
        /// </list>
        /// </remarks>
        // Submit — Submits a personal data retrieval request for a user
        // POST /gdpr/admin/namespaces/{namespace}/users/{userId}/requests
        public async Task<GdprModels.ModelsDataRetrievalResponse> SubmitAsync(
            AdminUserAccessRequestsSubmitRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/gdpr/admin/namespaces/{namespace}/users/{userId}/requests")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithFormParamOptional("password", req.Password)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GdprModels.ModelsDataRetrievalResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Cancels a user's pending personal data request</summary>
        /// <remarks>
        /// <para>Cancel user's personal data requests</para>
        /// <para>Scope: account</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:INFORMATION:USER:{userId} [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>requestDate: Request date in RFC3339 format</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Cancel — Cancels a user's pending personal data request
        // DELETE /gdpr/admin/namespaces/{namespace}/users/{userId}/requests/{requestDate}
        public async Task CancelAsync(
            AdminUserAccessRequestsCancelRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/gdpr/admin/namespaces/{namespace}/users/{userId}/requests/{requestDate}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("requestDate", req.RequestDate.ToString())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Generates a personal data download URL for the specified request</summary>
        /// <remarks>
        /// <para>Generates a download URL for the requested personal data. When the requesting admin is the same user as the target, the admin must provide the password parameter.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:INFORMATION:USER:{userId} [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>requestDate: Request date in RFC3339 format</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>password: Required when the requesting admin is the same user as the target.</description></item>
        /// </list>
        /// </remarks>
        // GenerateDownloadUrl — Generates a personal data download URL for the specified request
        // POST /gdpr/admin/namespaces/{namespace}/users/{userId}/requests/{requestDate}/generate
        public async Task<GdprModels.ModelsUserDataURL> GenerateDownloadUrlAsync(
            AdminUserAccessRequestsGenerateDownloadUrlRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/gdpr/admin/namespaces/{namespace}/users/{userId}/requests/{requestDate}/generate")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("requestDate", req.RequestDate.ToString())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithFormParamOptional("password", req.Password)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GdprModels.ModelsUserDataURL>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}