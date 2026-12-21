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
using SessionHistoryModels = AccelByte.SDK.Services.SessionHistory.Models;

namespace AccelByte.SDK.Services.SessionHistory
{





    // AdminPartiesListRequest — Get all parties history.
    // GET /sessionhistory/v1/admin/namespaces/{namespace}/parties
    public class AdminPartiesListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string ConfigurationName { get; set; }
        public string EndDate { get; set; }
        public string Joinability { get; set; }
        public string LeaderID { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string Order { get; set; }
        public string OrderBy { get; set; }
        public string PartyID { get; set; }
        public string StartDate { get; set; }
        public string UserID { get; set; }

        public AdminPartiesListRequest()
        {
        }
    }

    // AdminPartiesGetRequest — Get party detail.
    // GET /sessionhistory/v1/admin/namespaces/{namespace}/parties/{sessionId}
    public class AdminPartiesGetRequest
    {
        // Required
        public string SessionId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPartiesGetRequest(string sessionId)
        {
            SessionId = sessionId;
        }
    }


    // AdminPartiesResource — admin-scoped parties operations.
    public class AdminPartiesResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminPartiesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Get all parties history.</summary>
        /// <remarks>
        /// <para>Get all parties.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:HISTORY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>configurationName: Configuration Name</description></item>
        /// <item><description>endDate: End date time in RFC 3339 format: 2026-10-15T19:11:42Z</description></item>
        /// <item><description>joinability: joinability of the party</description></item>
        /// <item><description>leaderID: leader ID</description></item>
        /// <item><description>limit: Pagination limit</description></item>
        /// <item><description>offset: Pagination offset</description></item>
        /// <item><description>order: Order of the result. Supported: desc (default), asc</description></item>
        /// <item><description>orderBy: Order result by specific attribute. Supported: created_at (default), updated_at</description></item>
        /// <item><description>partyID: party ID</description></item>
        /// <item><description>startDate: Start date time in RFC 3339 format: 2026-10-15T19:11:42Z</description></item>
        /// <item><description>userID: user ID</description></item>
        /// </list>
        /// </remarks>
        // List — Get all parties history.
        // GET /sessionhistory/v1/admin/namespaces/{namespace}/parties
        public async Task<SessionHistoryModels.ApimodelsPartyDetailQueryResponse> ListAsync(
            AdminPartiesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/sessionhistory/v1/admin/namespaces/{namespace}/parties")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("configurationName", req.ConfigurationName)
                .WithQueryParamOptional("endDate", req.EndDate)
                .WithQueryParamOptional("joinability", req.Joinability)
                .WithQueryParamOptional("leaderID", req.LeaderID)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("order", req.Order)
                .WithQueryParamOptional("orderBy", req.OrderBy)
                .WithQueryParamOptional("partyID", req.PartyID)
                .WithQueryParamOptional("startDate", req.StartDate)
                .WithQueryParamOptional("userID", req.UserID)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionHistoryModels.ApimodelsPartyDetailQueryResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Get party detail.</summary>
        /// <remarks>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:HISTORY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>sessionId: session ID</description></item>
        /// </list>
        /// </remarks>
        // Get — Get party detail.
        // GET /sessionhistory/v1/admin/namespaces/{namespace}/parties/{sessionId}
        public async Task<SessionHistoryModels.ApimodelsPartyDetail> GetAsync(
            AdminPartiesGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/sessionhistory/v1/admin/namespaces/{namespace}/parties/{sessionId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("sessionId", req.SessionId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionHistoryModels.ApimodelsPartyDetail>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}