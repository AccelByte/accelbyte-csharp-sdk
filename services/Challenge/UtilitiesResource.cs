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
using ChallengeModels = AccelByte.SDK.Services.Challenge.Models;

namespace AccelByte.SDK.Services.Challenge
{





    // AdminUtilitiesListItemReferencesRequest — Retrieves challenge references for an ecommerce item
    // GET /challenge/v1/admin/namespaces/{namespace}/challenges/item/references
    public class AdminUtilitiesListItemReferencesRequest
    {
        // Required
        public string ItemId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUtilitiesListItemReferencesRequest(string itemId)
        {
            ItemId = itemId;
        }
    }


    // AdminUtilitiesResource — admin-scoped utilities operations.
    public class AdminUtilitiesResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminUtilitiesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves challenge references for an ecommerce item</summary>
        /// <remarks>
        /// <para>Retrieves challenges that reference a specific ecommerce item by its item ID.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHALLENGE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>itemId: The id of the ecommerce item</description></item>
        /// </list>
        /// </remarks>
        // ListItemReferences — Retrieves challenge references for an ecommerce item
        // GET /challenge/v1/admin/namespaces/{namespace}/challenges/item/references
        public async Task<ChallengeModels.ModelItemReferenceResponse> ListItemReferencesAsync(
            AdminUtilitiesListItemReferencesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/challenge/v1/admin/namespaces/{namespace}/challenges/item/references")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("itemId", req.ItemId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChallengeModels.ModelItemReferenceResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}