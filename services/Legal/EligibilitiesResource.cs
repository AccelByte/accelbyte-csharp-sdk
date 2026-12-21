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




    // EligibilitiesListRequest — Checks the current user's legal eligibility
    // GET /agreement/public/eligibilities/namespaces/{namespace}
    public class EligibilitiesListRequest
    {
        // Optional
        public string Namespace { get; set; }

        public EligibilitiesListRequest()
        {
        }
    }

    // EligibilitiesGetRequest — Checks legal eligibility for a specific user
    // GET /agreement/public/eligibilities/namespaces/{namespace}/countries/{countryCode}/clients/{clientId}/users/{userId}
    public class EligibilitiesGetRequest
    {
        // Required
        public string ClientId { get; }
        public string CountryCode { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public EligibilitiesGetRequest(string clientId, string countryCode, string userId)
        {
            ClientId = clientId;
            CountryCode = countryCode;
            UserId = userId;
        }
    }


    // EligibilitiesResource — public-scoped eligibilities operations.
    public class EligibilitiesResource
    {
        private readonly IAccelByteInstance _sdk;

        public EligibilitiesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Checks the current user's legal eligibility</summary>
        /// <remarks>
        /// <para>Retrieves active policies and their compliance status for the current user. Supports cross-namespace checking: if the user has already accepted a policy in another namespace, that acceptance counts as eligible.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // List — Checks the current user's legal eligibility
        // GET /agreement/public/eligibilities/namespaces/{namespace}
        public async Task<List<LegalModels.RetrieveUserEligibilitiesResponse>> ListAsync(
            EligibilitiesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/agreement/public/eligibilities/namespaces/{namespace}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<LegalModels.RetrieveUserEligibilitiesResponse>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Checks legal eligibility for a specific user</summary>
        /// <remarks>
        /// <para>Retrieves active policies and their compliance status for a specific user. Supports cross-namespace checking between the game namespace and publisher namespace: if the user has accepted a policy in the publisher namespace, it also counts as eligible in non-publisher namespaces.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>clientId: OAuth client ID</description></item>
        /// <item><description>countryCode: ISO 3166-1 alpha-2 country code.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Get — Checks legal eligibility for a specific user
        // GET /agreement/public/eligibilities/namespaces/{namespace}/countries/{countryCode}/clients/{clientId}/users/{userId}
        public async Task<LegalModels.RetrieveUserEligibilitiesIndirectResponse> GetAsync(
            EligibilitiesGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/agreement/public/eligibilities/namespaces/{namespace}/countries/{countryCode}/clients/{clientId}/users/{userId}")
                .WithPathParam("clientId", req.ClientId)
                .WithPathParam("countryCode", req.CountryCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LegalModels.RetrieveUserEligibilitiesIndirectResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminEligibilitiesGetOnBehalfRequest — Checks a user's legal eligibility against active policies
    // GET /agreement/admin/namespaces/{namespace}/users/{userId}/eligibilities
    public class AdminEligibilitiesGetOnBehalfRequest
    {
        // Required
        public string UserId { get; }
        public string ClientId { get; }
        public string CountryCode { get; }

        // Optional
        public string Namespace { get; set; }
        public string PublisherUserId { get; set; }

        public AdminEligibilitiesGetOnBehalfRequest(string userId, string clientId, string countryCode)
        {
            UserId = userId;
            ClientId = clientId;
            CountryCode = countryCode;
        }
    }


    // AdminEligibilitiesResource — admin-scoped eligibilities operations.
    public class AdminEligibilitiesResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminEligibilitiesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Checks a user's legal eligibility against active policies</summary>
        /// <remarks>
        /// <para>Retrieves active policies and their conformance status for a user. The service supports cross-namespace checking between the game namespace and publisher namespace: if an active policy also exists in the publisher namespace, the service checks conformance there.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:LEGAL [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>publisherUserId: AccelByte user ID of the publisher account, used for publisher legal scenarios.</description></item>
        /// <item><description>clientId: OAuth client ID</description></item>
        /// <item><description>countryCode: ISO 3166-1 alpha-2 country code to scope the eligibility check.</description></item>
        /// </list>
        /// </remarks>
        // GetOnBehalf — Checks a user's legal eligibility against active policies
        // GET /agreement/admin/namespaces/{namespace}/users/{userId}/eligibilities
        public async Task<LegalModels.RetrieveUserEligibilitiesIndirectResponse> GetOnBehalfAsync(
            AdminEligibilitiesGetOnBehalfRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/agreement/admin/namespaces/{namespace}/users/{userId}/eligibilities")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParam("clientId", req.ClientId)
                .WithQueryParam("countryCode", req.CountryCode)
                .WithQueryParamOptional("publisherUserId", req.PublisherUserId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LegalModels.RetrieveUserEligibilitiesIndirectResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}