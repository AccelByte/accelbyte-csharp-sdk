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





    // AdminUserDeletionRequestsS2sListFinishedRequest — Lists finished account deletion requests within a time range
    // GET /gdpr/s2s/namespaces/{namespace}/deletions/finished
    public class AdminUserDeletionRequestsS2sListFinishedRequest
    {
        // Required
        public DateTime End { get; }
        public DateTime Start { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserDeletionRequestsS2sListFinishedRequest(DateTime end, DateTime start)
        {
            End = end;
            Start = start;
        }
    }

    // AdminUserDeletionRequestsS2sSubmitRequest — Submits a user's account deletion request via server-to-server
    // POST /gdpr/s2s/namespaces/{namespace}/users/{userId}/deletions
    public class AdminUserDeletionRequestsS2sSubmitRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserDeletionRequestsS2sSubmitRequest(string userId)
        {
            UserId = userId;
        }
    }


    // AdminUserDeletionRequestsS2sResource — admin-scoped user-deletion-requests-s2s operations.
    public class AdminUserDeletionRequestsS2sResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminUserDeletionRequestsS2sResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists finished account deletion requests within a time range</summary>
        /// <remarks>
        /// <para>Lists finished account deletion requests based on the specified time interval. The response excludes requests with status Request, Pending, or In-Progress.</para>
        /// <para>For deleted accounts, the system anonymizes the user ID in the response.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:S2S:INFORMATION:USER [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>end: Finished end time (RFC3339 format, example: 2024-01-01T01:30:59.12Z). Cannot exceed current time. End time is exclusive</description></item>
        /// <item><description>start: Finished start time (RFC3339 format, example: 2024-01-01T01:30:59.12Z). Start time is inclusive</description></item>
        /// </list>
        /// </remarks>
        // ListFinished — Lists finished account deletion requests within a time range
        // GET /gdpr/s2s/namespaces/{namespace}/deletions/finished
        public async Task<GdprModels.DtoListFinishedDataDeletion> ListFinishedAsync(
            AdminUserDeletionRequestsS2sListFinishedRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/gdpr/s2s/namespaces/{namespace}/deletions/finished")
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

            return JsonConvert.DeserializeObject<GdprModels.DtoListFinishedDataDeletion>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Submits a user's account deletion request via server-to-server</summary>
        /// <remarks>
        /// <para>Submits an account deletion request for the specified user. The service accepts only publisher user IDs, not game user IDs.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:S2S:INFORMATION:USER [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Submit — Submits a user's account deletion request via server-to-server
        // POST /gdpr/s2s/namespaces/{namespace}/users/{userId}/deletions
        public async Task<GdprModels.ModelsS2SRequestDeleteResponse> SubmitAsync(
            AdminUserDeletionRequestsS2sSubmitRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/gdpr/s2s/namespaces/{namespace}/users/{userId}/deletions")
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

            return JsonConvert.DeserializeObject<GdprModels.ModelsS2SRequestDeleteResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}