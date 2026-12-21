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




    // UtilityCheckReadinessRequest — Checks whether legal data is ready
    // GET /agreement/public/readiness
    public class UtilityCheckReadinessRequest
    {
        // Optional
        public string Namespace { get; set; }

        public UtilityCheckReadinessRequest()
        {
        }
    }


    // UtilityResource — public-scoped utility operations.
    public class UtilityResource
    {
        private readonly IAccelByteInstance _sdk;

        public UtilityResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Checks whether legal data is ready</summary>
        /// <remarks>
        /// <para>Readiness status defined as at least one legal base policy is present and having an active base policy.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:LEGAL [READ]</para>
        /// </remarks>
        // CheckReadiness — Checks whether legal data is ready
        // GET /agreement/public/readiness
        public async Task<LegalModels.LegalReadinessStatusResponse> CheckReadinessAsync(
            UtilityCheckReadinessRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/agreement/public/readiness")
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LegalModels.LegalReadinessStatusResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

}