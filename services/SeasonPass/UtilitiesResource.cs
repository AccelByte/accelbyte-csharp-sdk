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
using SeasonPassModels = AccelByte.SDK.Services.SeasonPass.Models;

namespace AccelByte.SDK.Services.SeasonPass
{





    // AdminUtilitiesListItemReferencesRequest — Retrieves season pass item references from the ecommerce store
    // GET /seasonpass/admin/namespaces/{namespace}/seasons/item/references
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

        /// <summary>Retrieves season pass item references from the ecommerce store</summary>
        /// <remarks>
        /// <para>Retrieves season pass item references from the ecommerce store.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SEASONPASS [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>itemId: The id of the ecommerce item</description></item>
        /// </list>
        /// </remarks>
        // ListItemReferences — Retrieves season pass item references from the ecommerce store
        // GET /seasonpass/admin/namespaces/{namespace}/seasons/item/references
        public async Task<SeasonPassModels.ItemReferenceInfo> ListItemReferencesAsync(
            AdminUtilitiesListItemReferencesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/seasonpass/admin/namespaces/{namespace}/seasons/item/references")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("itemId", req.ItemId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SeasonPassModels.ItemReferenceInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}