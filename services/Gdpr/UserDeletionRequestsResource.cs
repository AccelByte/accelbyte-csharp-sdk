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




    // UserDeletionRequestsSubmitRequest — Submits an account deletion request for the specified user
    // POST /gdpr/public/namespaces/{namespace}/users/{userId}/deletions
    public class UserDeletionRequestsSubmitRequest
    {
        // Required
        public string UserId { get; }
        public string Password { get; }

        // Optional
        public string Namespace { get; set; }
        public string LanguageTag { get; set; }

        public UserDeletionRequestsSubmitRequest(string userId, string password)
        {
            UserId = userId;
            Password = password;
        }
    }

    // UserDeletionRequestsCancelAllRequest — Cancels a user's pending account deletion request
    // DELETE /gdpr/public/namespaces/{namespace}/users/{userId}/deletions
    public class UserDeletionRequestsCancelAllRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public UserDeletionRequestsCancelAllRequest(string userId)
        {
            UserId = userId;
        }
    }

    // UserDeletionRequestsGetRequest — Retrieves the account deletion status for the specified user
    // GET /gdpr/public/namespaces/{namespace}/users/{userId}/deletions/status
    public class UserDeletionRequestsGetRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public UserDeletionRequestsGetRequest(string userId)
        {
            UserId = userId;
        }
    }

    // UserDeletionRequestsSubmitMyRequest — Submits an account deletion request for the current user
    // POST /gdpr/public/users/me/deletions
    public class UserDeletionRequestsSubmitMyRequest
    {
        // Required
        public string PlatformId { get; }
        public string PlatformToken { get; }

        // Optional
        public string Namespace { get; set; }

        public UserDeletionRequestsSubmitMyRequest(string platformId, string platformToken)
        {
            PlatformId = platformId;
            PlatformToken = platformToken;
        }
    }

    // UserDeletionRequestsCancelAllMyRequest — Cancels the current user's pending account deletion request
    // DELETE /gdpr/public/users/me/deletions
    public class UserDeletionRequestsCancelAllMyRequest
    {
        // Optional
        public string Namespace { get; set; }

        public UserDeletionRequestsCancelAllMyRequest()
        {
        }
    }

    // UserDeletionRequestsGetMyRequest — Retrieves the current user's account deletion status
    // GET /gdpr/public/users/me/deletions/status
    public class UserDeletionRequestsGetMyRequest
    {
        // Optional
        public string Namespace { get; set; }

        public UserDeletionRequestsGetMyRequest()
        {
        }
    }

    // UserDeletionRequestsSubmitHeadlessMyRequest — Submit my headless account deletion request
    // POST /gdpr/public/users/me/headless/deletions
    public class UserDeletionRequestsSubmitHeadlessMyRequest
    {
        // Optional
        public string Namespace { get; set; }

        public UserDeletionRequestsSubmitHeadlessMyRequest()
        {
        }
    }


    // UserDeletionRequestsResource — public-scoped user-deletion-requests operations.
    public class UserDeletionRequestsResource
    {
        private readonly IAccelByteInstance _sdk;

        public UserDeletionRequestsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Submits an account deletion request for the specified user</summary>
        /// <remarks>
        /// <para>Submit user's account deletion request.</para>
        /// <para>Requires valid user access token and password</para>
        /// <para>Scope: account</para>
        /// <para>### Request Header:</para>
        /// <para>- **Content-Type: application/x-www-form-urlencoded**</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>languageTag: IETF language tag for the notification email, such as `en` or `fr`.</description></item>
        /// <item><description>password: IAM password of the user</description></item>
        /// </list>
        /// </remarks>
        // Submit — Submits an account deletion request for the specified user
        // POST /gdpr/public/namespaces/{namespace}/users/{userId}/deletions
        public async Task<GdprModels.ModelsRequestDeleteResponse> SubmitAsync(
            UserDeletionRequestsSubmitRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/gdpr/public/namespaces/{namespace}/users/{userId}/deletions")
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

            return JsonConvert.DeserializeObject<GdprModels.ModelsRequestDeleteResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Cancels a user's pending account deletion request</summary>
        /// <remarks>
        /// <para>Cancel user's account deletion request</para>
        /// <para>Requires valid user access token</para>
        /// <para>Scope: account</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // CancelAll — Cancels a user's pending account deletion request
        // DELETE /gdpr/public/namespaces/{namespace}/users/{userId}/deletions
        public async Task CancelAllAsync(
            UserDeletionRequestsCancelAllRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/gdpr/public/namespaces/{namespace}/users/{userId}/deletions")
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

        /// <summary>Retrieves the account deletion status for the specified user</summary>
        /// <remarks>
        /// <para>Retrieve specific user's account deletion status</para>
        /// <para>Requires valid user access token</para>
        /// <para>Scope: account</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves the account deletion status for the specified user
        // GET /gdpr/public/namespaces/{namespace}/users/{userId}/deletions/status
        public async Task<GdprModels.ModelsDeletionStatus> GetAsync(
            UserDeletionRequestsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/gdpr/public/namespaces/{namespace}/users/{userId}/deletions/status")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GdprModels.ModelsDeletionStatus>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Submits an account deletion request for the current user</summary>
        /// <remarks>
        /// <para>Submits an account deletion request for the current user. Requires a valid platform ID and platform token; for accounts not linked to a third-party platform, use the namespace-scoped deletion operation instead.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// <item><description>platformToken: Platform token of current logged platform</description></item>
        /// </list>
        /// </remarks>
        // SubmitMy — Submits an account deletion request for the current user
        // POST /gdpr/public/users/me/deletions
        public async Task<GdprModels.ModelsRequestDeleteResponse> SubmitMyAsync(
            UserDeletionRequestsSubmitMyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/gdpr/public/users/me/deletions")
                .WithBearerToken(ct)
                .WithFormParam("platformId", req.PlatformId)
                .WithFormParam("platformToken", req.PlatformToken)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GdprModels.ModelsRequestDeleteResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Cancels the current user's pending account deletion request</summary>
        /// <remarks>
        /// <para>Cancel my account deletion request</para>
        /// <para>Requires valid user access token</para>
        /// </remarks>
        // CancelAllMy — Cancels the current user's pending account deletion request
        // DELETE /gdpr/public/users/me/deletions
        public async Task CancelAllMyAsync(
            UserDeletionRequestsCancelAllMyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/gdpr/public/users/me/deletions")
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves the current user's account deletion status</summary>
        /// <remarks>
        /// <para>Retrieve my account deletion status</para>
        /// <para>Requires valid user access token</para>
        /// </remarks>
        // GetMy — Retrieves the current user's account deletion status
        // GET /gdpr/public/users/me/deletions/status
        public async Task<GdprModels.ModelsDeletionStatus> GetMyAsync(
            UserDeletionRequestsGetMyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/gdpr/public/users/me/deletions/status")
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GdprModels.ModelsDeletionStatus>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Submit my headless account deletion request</summary>
        /// <remarks>
        /// <para>Submit an Account Deletion Request for headless account scenario (without a password).</para>
        /// <para>**Typically used by web portal** to invoke headless player GDPR using 3rd platform web authentication.</para>
        /// <para>Requires a valid access token and a fresh **gdpr_token** cookie (max-age 10 seconds).</para>
        /// <para>The gdpr_token is issued by the IAM service during 3rd platform web authentication.</para>
        /// <para>If a full account is available, use &amp;lt;code&amp;gt;POST /gdpr/public/namespaces/{namespace}/users/{userId}/deletions&amp;lt;/code&amp;gt; instead.</para>
        /// </remarks>
        // SubmitHeadlessMy — Submit my headless account deletion request
        // POST /gdpr/public/users/me/headless/deletions
        public async Task<GdprModels.ModelsRequestDeleteResponse> SubmitHeadlessMyAsync(
            UserDeletionRequestsSubmitHeadlessMyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/gdpr/public/users/me/headless/deletions")
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GdprModels.ModelsRequestDeleteResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminUserDeletionRequestsListAllRequest — Retrieves all account deletion requests for a specified date
    // GET /gdpr/admin/namespaces/{namespace}/deletions
    public class AdminUserDeletionRequestsListAllRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string After { get; set; }
        public string Before { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public DateTime? RequestDate { get; set; }

        public AdminUserDeletionRequestsListAllRequest()
        {
        }
    }

    // AdminUserDeletionRequestsGetRequest — Retrieves the account deletion request for a specific user
    // GET /gdpr/admin/namespaces/{namespace}/users/{userId}/deletions
    public class AdminUserDeletionRequestsGetRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserDeletionRequestsGetRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminUserDeletionRequestsSubmitRequest — Submits an account deletion request for a specific user
    // POST /gdpr/admin/namespaces/{namespace}/users/{userId}/deletions
    public class AdminUserDeletionRequestsSubmitRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserDeletionRequestsSubmitRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminUserDeletionRequestsCancelAllRequest — Cancels a user's pending account deletion request
    // DELETE /gdpr/admin/namespaces/{namespace}/users/{userId}/deletions
    public class AdminUserDeletionRequestsCancelAllRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserDeletionRequestsCancelAllRequest(string userId)
        {
            UserId = userId;
        }
    }


    // AdminUserDeletionRequestsResource — admin-scoped user-deletion-requests operations.
    public class AdminUserDeletionRequestsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminUserDeletionRequestsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves all account deletion requests for a specified date</summary>
        /// <remarks>
        /// <para>Lists account deletion requests across all users in the namespace for the specified date. Supports cursor-based pagination via the `after` and `before` query parameters.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:INFORMATION:USER [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>after: Cursor for forward pagination</description></item>
        /// <item><description>before: Cursor for backward pagination</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>requestDate: The day in UTC of the deletion request. format : YYYY-MM-DD. Default : today time in UTC.</description></item>
        /// </list>
        /// </remarks>
        // ListAll — Retrieves all account deletion requests for a specified date
        // GET /gdpr/admin/namespaces/{namespace}/deletions
        public async Task<GdprModels.ModelsListDeletionDataResponse> ListAllAsync(
            AdminUserDeletionRequestsListAllRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/gdpr/admin/namespaces/{namespace}/deletions")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("after", req.After)
                .WithQueryParamOptional("before", req.Before)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("requestDate", req.RequestDate?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GdprModels.ModelsListDeletionDataResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves the account deletion request for a specific user</summary>
        /// <remarks>
        /// <para>Retrieve specific user's account deletion request</para>
        /// <para>Scope: account</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:INFORMATION:USER:{userId} [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves the account deletion request for a specific user
        // GET /gdpr/admin/namespaces/{namespace}/users/{userId}/deletions
        public async Task<GdprModels.ModelsDeletionData> GetAsync(
            AdminUserDeletionRequestsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/gdpr/admin/namespaces/{namespace}/users/{userId}/deletions")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GdprModels.ModelsDeletionData>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Submits an account deletion request for a specific user</summary>
        /// <remarks>
        /// <para>Submit user's account deletion request.</para>
        /// <para>Scope: account</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:INFORMATION:USER:{userId} [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Submit — Submits an account deletion request for a specific user
        // POST /gdpr/admin/namespaces/{namespace}/users/{userId}/deletions
        public async Task<GdprModels.ModelsRequestDeleteResponse> SubmitAsync(
            AdminUserDeletionRequestsSubmitRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/gdpr/admin/namespaces/{namespace}/users/{userId}/deletions")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GdprModels.ModelsRequestDeleteResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Cancels a user's pending account deletion request</summary>
        /// <remarks>
        /// <para>Cancel user's account deletion request</para>
        /// <para>Scope: account</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:INFORMATION:USER:{userId} [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // CancelAll — Cancels a user's pending account deletion request
        // DELETE /gdpr/admin/namespaces/{namespace}/users/{userId}/deletions
        public async Task CancelAllAsync(
            AdminUserDeletionRequestsCancelAllRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/gdpr/admin/namespaces/{namespace}/users/{userId}/deletions")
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

    }
}