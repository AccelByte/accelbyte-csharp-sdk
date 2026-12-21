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
using LegalModels = AccelByte.SDK.Services.Legal.Models;

namespace AccelByte.SDK.Services.Legal
{




    // AgreementsUpdateConsentRequest — Accepts or revokes marketing preference consent
    // PATCH /agreement/public/agreements/localized-policy-versions/preferences
    public class AgreementsUpdateConsentRequest
    {
        // Required
        public List<LegalModels.AcceptAgreementRequest> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AgreementsUpdateConsentRequest(List<LegalModels.AcceptAgreementRequest> body)
        {
            Body = body;
        }
    }

    // AgreementsAcceptRequest — Accepts a localized policy version
    // POST /agreement/public/agreements/localized-policy-versions/{localizedPolicyVersionId}
    public class AgreementsAcceptRequest
    {
        // Required
        public string LocalizedPolicyVersionId { get; }

        // Optional
        public string Namespace { get; set; }

        public AgreementsAcceptRequest(string localizedPolicyVersionId)
        {
            LocalizedPolicyVersionId = localizedPolicyVersionId;
        }
    }

    // AgreementsListMyAcceptedRequest — Retrieves the current user's accepted legal agreements
    // GET /agreement/public/agreements/policies
    public class AgreementsListMyAcceptedRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AgreementsListMyAcceptedRequest()
        {
        }
    }

    // AgreementsBulkAcceptRequest — Accepts policy versions in bulk
    // POST /agreement/public/agreements/policies
    public class AgreementsBulkAcceptRequest
    {
        // Required
        public List<LegalModels.AcceptAgreementRequest> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AgreementsBulkAcceptRequest(List<LegalModels.AcceptAgreementRequest> body)
        {
            Body = body;
        }
    }


    // AgreementsResource — public-scoped agreements operations.
    public class AgreementsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AgreementsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Accepts or revokes marketing preference consent</summary>
        /// <remarks>
        /// <para>Change marketing preference consent.</para>
        /// </remarks>
        // UpdateConsent — Accepts or revokes marketing preference consent
        // PATCH /agreement/public/agreements/localized-policy-versions/preferences
        public async Task UpdateConsentAsync(
            AgreementsUpdateConsentRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/agreement/public/agreements/localized-policy-versions/preferences")
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Accepts a localized policy version</summary>
        /// <remarks>
        /// <para>Accepts a legal policy version. Supply with localized version policy id to accept an agreement</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>localizedPolicyVersionId: ID of the localized policy version to accept.</description></item>
        /// </list>
        /// </remarks>
        // Accept — Accepts a localized policy version
        // POST /agreement/public/agreements/localized-policy-versions/{localizedPolicyVersionId}
        public async Task AcceptAsync(
            AgreementsAcceptRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/agreement/public/agreements/localized-policy-versions/{localizedPolicyVersionId}")
                .WithPathParam("localizedPolicyVersionId", req.LocalizedPolicyVersionId)
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves the current user's accepted legal agreements</summary>
        /// <remarks>
        /// <para>Retrieve accepted Legal Agreements.</para>
        /// </remarks>
        // ListMyAccepted — Retrieves the current user's accepted legal agreements
        // GET /agreement/public/agreements/policies
        public async Task<List<LegalModels.RetrieveAcceptedAgreementResponse>> ListMyAcceptedAsync(
            AgreementsListMyAcceptedRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/agreement/public/agreements/policies")
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<LegalModels.RetrieveAcceptedAgreementResponse>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Accepts policy versions in bulk</summary>
        /// <remarks>
        /// <para>Accepts many legal policy versions all at once. Supply with localized version policy id to accept an agreement.</para>
        /// </remarks>
        // BulkAccept — Accepts policy versions in bulk
        // POST /agreement/public/agreements/policies
        public async Task<LegalModels.AcceptAgreementResponse> BulkAcceptAsync(
            AgreementsBulkAcceptRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/agreement/public/agreements/policies")
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LegalModels.AcceptAgreementResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminAgreementsUpdateConsentRequest — Updates a user's preference consent settings
    // PATCH /agreement/admin/agreements/localized-policy-versions/preferences/namespaces/{namespace}/userId/{userId}
    public class AdminAgreementsUpdateConsentRequest
    {
        // Required
        public string UserId { get; }
        public List<LegalModels.AcceptAgreementRequest> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminAgreementsUpdateConsentRequest(string userId, List<LegalModels.AcceptAgreementRequest> body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminAgreementsBulkGetAcceptedRequest — Retrieves accepted legal agreements for a set of users
    // POST /agreement/admin/namespaces/{namespace}/agreements
    public class AdminAgreementsBulkGetAcceptedRequest
    {
        // Required
        public LegalModels.UsersAgreementsRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminAgreementsBulkGetAcceptedRequest(LegalModels.UsersAgreementsRequest body)
        {
            Body = body;
        }
    }

    // AdminAgreementsListAcceptedRequest — Retrieves accepted legal agreements for a user
    // GET /agreement/admin/namespaces/{namespace}/agreements/policies/users/{userId}
    public class AdminAgreementsListAcceptedRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? ExcludeOtherNamespacesPolicies { get; set; }

        public AdminAgreementsListAcceptedRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminAgreementsListUsersByVersionRequest — Retrieves users who have accepted a specific policy version
    // GET /agreement/admin/namespaces/{namespace}/agreements/policy-versions/users
    public class AdminAgreementsListUsersByVersionRequest
    {
        // Required
        public string PolicyVersionId { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? ConvertGameUserId { get; set; }
        public string Keyword { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }

        public AdminAgreementsListUsersByVersionRequest(string policyVersionId)
        {
            PolicyVersionId = policyVersionId;
        }
    }

    // AdminAgreementsGenerateExportedCsvDownloadUrlRequest — Downloads an exported CSV of users' accepted agreements
    // GET /agreement/admin/namespaces/{namespace}/agreements/policy-versions/users/export-csv/download
    public class AdminAgreementsGenerateExportedCsvDownloadUrlRequest
    {
        // Required
        public string ExportId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminAgreementsGenerateExportedCsvDownloadUrlRequest(string exportId)
        {
            ExportId = exportId;
        }
    }

    // AdminAgreementsStartCsvExportRequest — Starts an export of users' accepted agreements to CSV
    // POST /agreement/admin/namespaces/{namespace}/agreements/policy-versions/users/export-csv/initiate
    public class AdminAgreementsStartCsvExportRequest
    {
        // Required
        public string PolicyVersionId { get; }
        public DateTime Start { get; }

        // Optional
        public string Namespace { get; set; }
        public DateTime? End { get; set; }

        public AdminAgreementsStartCsvExportRequest(string policyVersionId, DateTime start)
        {
            PolicyVersionId = policyVersionId;
            Start = start;
        }
    }

    // AdminAgreementsBulkAcceptOnBehalfRequest — Accepts a set of policy versions on behalf of a user
    // POST /agreement/admin/namespaces/{namespace}/users/{userId}/agreements/policies
    public class AdminAgreementsBulkAcceptOnBehalfRequest
    {
        // Required
        public string UserId { get; }
        public string ClientId { get; }
        public string CountryCode { get; }
        public List<LegalModels.AcceptAgreementRequest> Body { get; }

        // Optional
        public string Namespace { get; set; }
        public string PublisherUserId { get; set; }

        public AdminAgreementsBulkAcceptOnBehalfRequest(string userId, string clientId, string countryCode, List<LegalModels.AcceptAgreementRequest> body)
        {
            UserId = userId;
            ClientId = clientId;
            CountryCode = countryCode;
            Body = body;
        }
    }


    // AdminAgreementsResource — admin-scoped agreements operations.
    public class AdminAgreementsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminAgreementsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Updates a user's preference consent settings</summary>
        /// <remarks>
        /// <para>Will Update Preference Consent</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEGAL [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // UpdateConsent — Updates a user's preference consent settings
        // PATCH /agreement/admin/agreements/localized-policy-versions/preferences/namespaces/{namespace}/userId/{userId}
        public async Task UpdateConsentAsync(
            AdminAgreementsUpdateConsentRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/agreement/admin/agreements/localized-policy-versions/preferences/namespaces/{namespace}/userId/{userId}")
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

            
        }

        /// <summary>Retrieves accepted legal agreements for a set of users</summary>
        /// <remarks>
        /// <para>Returns all accepted legal agreements for each user, including agreements of game users when the publisher user has a corresponding game account.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEGAL [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkGetAccepted — Retrieves accepted legal agreements for a set of users
        // POST /agreement/admin/namespaces/{namespace}/agreements
        public async Task<List<LegalModels.UserAgreementsResponse>> BulkGetAcceptedAsync(
            AdminAgreementsBulkGetAcceptedRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/agreement/admin/namespaces/{namespace}/agreements")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<LegalModels.UserAgreementsResponse>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves accepted legal agreements for a user</summary>
        /// <remarks>
        /// <para>Will return all accepted Legal Agreements for specified user.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEGAL [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>excludeOtherNamespacesPolicies: Whether to restrict the query to policies in this namespace only. Defaults to false.</description></item>
        /// </list>
        /// </remarks>
        // ListAccepted — Retrieves accepted legal agreements for a user
        // GET /agreement/admin/namespaces/{namespace}/agreements/policies/users/{userId}
        public async Task<List<LegalModels.RetrieveAcceptedAgreementResponse>> ListAcceptedAsync(
            AdminAgreementsListAcceptedRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/agreement/admin/namespaces/{namespace}/agreements/policies/users/{userId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("excludeOtherNamespacesPolicies", req.ExcludeOtherNamespacesPolicies?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<LegalModels.RetrieveAcceptedAgreementResponse>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves users who have accepted a specific policy version</summary>
        /// <remarks>
        /// <para>Returns all users who have accepted a specific policy version. Supports offset/limit pagination.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEGAL [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>convertGameUserId: In the publisher legal scenario, whether to return the publisher user ID instead of the game user ID in the response.</description></item>
        /// <item><description>keyword: Display name or email or username</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>policyVersionId: ID of the policy version to filter accepted agreements by.</description></item>
        /// </list>
        /// </remarks>
        // ListUsersByVersion — Retrieves users who have accepted a specific policy version
        // GET /agreement/admin/namespaces/{namespace}/agreements/policy-versions/users
        public async Task<LegalModels.PagedRetrieveUserAcceptedAgreementResponse> ListUsersByVersionAsync(
            AdminAgreementsListUsersByVersionRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/agreement/admin/namespaces/{namespace}/agreements/policy-versions/users")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("policyVersionId", req.PolicyVersionId)
                .WithQueryParamOptional("convertGameUserId", req.ConvertGameUserId?.ToString().ToLower())
                .WithQueryParamOptional("keyword", req.Keyword)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LegalModels.PagedRetrieveUserAcceptedAgreementResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Downloads an exported CSV of users' accepted agreements</summary>
        /// <remarks>
        /// <para>Checks the status of an export process. If the export is complete, returns a download URL for the CSV file.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEGAL [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>exportId: ID of the export job to retrieve.</description></item>
        /// </list>
        /// </remarks>
        // GenerateExportedCsvDownloadUrl — Downloads an exported CSV of users' accepted agreements
        // GET /agreement/admin/namespaces/{namespace}/agreements/policy-versions/users/export-csv/download
        public async Task<LegalModels.DownloadExportedAgreementsInCSVResponse> GenerateExportedCsvDownloadUrlAsync(
            AdminAgreementsGenerateExportedCsvDownloadUrlRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/agreement/admin/namespaces/{namespace}/agreements/policy-versions/users/export-csv/download")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("exportId", req.ExportId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LegalModels.DownloadExportedAgreementsInCSVResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Starts an export of users' accepted agreements to CSV</summary>
        /// <remarks>
        /// <para>Starts an export of users who have accepted a specific policy version into a CSV file. To check export status once started, use the download operation.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEGAL [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>end: End time of signing date to retrieve, will use current time if not specified. Using ISO 8601 format yyyy-MM-dd'T'HH:mm:ss'Z', e.g. 2024-01-01T00:00:00Z</description></item>
        /// <item><description>policyVersionId: ID of the policy version to export accepted agreements for.</description></item>
        /// <item><description>start: Start time of signing date to retrieve. Using ISO 8601 format yyyy-MM-dd'T'HH:mm:ss'Z', e.g. 2024-01-01T00:00:00Z</description></item>
        /// </list>
        /// </remarks>
        // StartCsvExport — Starts an export of users' accepted agreements to CSV
        // POST /agreement/admin/namespaces/{namespace}/agreements/policy-versions/users/export-csv/initiate
        public async Task<LegalModels.InitiateExportAgreementsToCSVResponse> StartCsvExportAsync(
            AdminAgreementsStartCsvExportRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/agreement/admin/namespaces/{namespace}/agreements/policy-versions/users/export-csv/initiate")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("policyVersionId", req.PolicyVersionId)
                .WithQueryParam("start", req.Start.ToString())
                .WithQueryParamOptional("end", req.End?.ToString())
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LegalModels.InitiateExportAgreementsToCSVResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Accepts a set of policy versions on behalf of a user</summary>
        /// <remarks>
        /// <para>Accepts many legal policy versions all at once. Supply with localized version policy id and user ID to accept an agreement.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:LEGAL [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>publisherUserId: AccelByte user ID of the publisher account, used for publisher legal scenarios.</description></item>
        /// <item><description>clientId: OAuth client ID</description></item>
        /// <item><description>countryCode: ISO 3166-1 alpha-2 country code to scope the policy acceptance.</description></item>
        /// </list>
        /// </remarks>
        // BulkAcceptOnBehalf — Accepts a set of policy versions on behalf of a user
        // POST /agreement/admin/namespaces/{namespace}/users/{userId}/agreements/policies
        public async Task<LegalModels.AcceptAgreementResponse> BulkAcceptOnBehalfAsync(
            AdminAgreementsBulkAcceptOnBehalfRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/agreement/admin/namespaces/{namespace}/users/{userId}/agreements/policies")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParam("clientId", req.ClientId)
                .WithQueryParam("countryCode", req.CountryCode)
                .WithQueryParamOptional("publisherUserId", req.PublisherUserId)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LegalModels.AcceptAgreementResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}