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





    // AdminUserAccessRequestsS2sListFinishedRequest — Lists finished personal data requests within a time range
    // GET /gdpr/s2s/namespaces/{namespace}/requests/finished
    public class AdminUserAccessRequestsS2sListFinishedRequest
    {
        // Required
        public DateTime End { get; }
        public DateTime Start { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserAccessRequestsS2sListFinishedRequest(DateTime end, DateTime start)
        {
            End = end;
            Start = start;
        }
    }

    // AdminUserAccessRequestsS2sGetRequest — Retrieves a personal data request by its ID
    // GET /gdpr/s2s/namespaces/{namespace}/requests/{requestId}
    public class AdminUserAccessRequestsS2sGetRequest
    {
        // Required
        public string RequestId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserAccessRequestsS2sGetRequest(string requestId)
        {
            RequestId = requestId;
        }
    }

    // AdminUserAccessRequestsS2sSubmitRequest — Submits a personal data retrieval request via server-to-server
    // POST /gdpr/s2s/namespaces/{namespace}/users/{userId}/requests
    public class AdminUserAccessRequestsS2sSubmitRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserAccessRequestsS2sSubmitRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminUserAccessRequestsS2sGenerateDownloadUrlRequest — Generates a personal data download URL via server-to-server
    // POST /gdpr/s2s/namespaces/{namespace}/users/{userId}/requests/{requestDate}/generate
    public class AdminUserAccessRequestsS2sGenerateDownloadUrlRequest
    {
        // Required
        public DateTime RequestDate { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserAccessRequestsS2sGenerateDownloadUrlRequest(DateTime requestDate, string userId)
        {
            RequestDate = requestDate;
            UserId = userId;
        }
    }


    // AdminUserAccessRequestsS2sResource — admin-scoped user-access-requests-s2s operations.
    public class AdminUserAccessRequestsS2sResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminUserAccessRequestsS2sResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists finished personal data requests within a time range</summary>
        /// <remarks>
        /// <para>Lists finished personal data requests based on the specified time interval. The response excludes requests with status Pending, In-Progress, or Canceled.</para>
        /// <para>For deleted accounts, the system anonymizes the user ID in the response.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:S2S:INFORMATION:USER [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>end: Finished end time (RFC3339 format, example: 2024-01-01T01:30:59.12Z). Cannot exceed current time. End time is exclusive</description></item>
        /// <item><description>start: Finished start time (RFC3339 format, example: 2024-01-01T01:30:59.12Z). Start time is inclusive</description></item>
        /// </list>
        /// </remarks>
        // ListFinished — Lists finished personal data requests within a time range
        // GET /gdpr/s2s/namespaces/{namespace}/requests/finished
        public async Task<GdprModels.DtoListFinishedDataRequests> ListFinishedAsync(
            AdminUserAccessRequestsS2sListFinishedRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/gdpr/s2s/namespaces/{namespace}/requests/finished")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("end", req.End.ToString())
                .WithQueryParam("start", req.Start.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GdprModels.DtoListFinishedDataRequests>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a personal data request by its ID</summary>
        /// <remarks>
        /// <para>Retrieves a personal data request by its ID. When the request is complete, returns a download URL for the data package.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:S2S:INFORMATION:USER [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>requestId: Unique identifier of the personal data request.</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a personal data request by its ID
        // GET /gdpr/s2s/namespaces/{namespace}/requests/{requestId}
        public async Task<GdprModels.DtoS2SDataRequestSummary> GetAsync(
            AdminUserAccessRequestsS2sGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/gdpr/s2s/namespaces/{namespace}/requests/{requestId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("requestId", req.RequestId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GdprModels.DtoS2SDataRequestSummary>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Submits a personal data retrieval request via server-to-server</summary>
        /// <remarks>
        /// <para>Submits a personal data retrieval request for the specified user. The service accepts only publisher user IDs, not game user IDs.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:S2S:INFORMATION:USER [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Submit — Submits a personal data retrieval request via server-to-server
        // POST /gdpr/s2s/namespaces/{namespace}/users/{userId}/requests
        public async Task<GdprModels.ModelsS2SDataRetrievalResponse> SubmitAsync(
            AdminUserAccessRequestsS2sSubmitRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/gdpr/s2s/namespaces/{namespace}/users/{userId}/requests")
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

            return JsonConvert.DeserializeObject<GdprModels.ModelsS2SDataRetrievalResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Generates a personal data download URL via server-to-server</summary>
        /// <remarks>
        /// <para>Generates a download URL for the requested personal data. The service accepts only publisher user IDs, not game user IDs.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:S2S:INFORMATION:USER [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>requestDate: Request date in RFC3339 format</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GenerateDownloadUrl — Generates a personal data download URL via server-to-server
        // POST /gdpr/s2s/namespaces/{namespace}/users/{userId}/requests/{requestDate}/generate
        public async Task<GdprModels.ModelsS2SUserDataURL> GenerateDownloadUrlAsync(
            AdminUserAccessRequestsS2sGenerateDownloadUrlRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/gdpr/s2s/namespaces/{namespace}/users/{userId}/requests/{requestDate}/generate")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("requestDate", req.RequestDate.ToString())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GdprModels.ModelsS2SUserDataURL>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}