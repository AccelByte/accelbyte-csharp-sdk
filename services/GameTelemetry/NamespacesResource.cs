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
using GameTelemetryModels = AccelByte.SDK.Services.GameTelemetry.Models;

namespace AccelByte.SDK.Services.GameTelemetry
{





    // AdminNamespacesListRequest — Retrieves all game telemetry namespaces available to the caller
    // GET /game-telemetry/v1/admin/namespaces
    public class AdminNamespacesListRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminNamespacesListRequest()
        {
        }
    }


    // AdminNamespacesResource — admin-scoped namespaces operations.
    public class AdminNamespacesResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminNamespacesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves all game telemetry namespaces available to the caller</summary>
        /// <remarks>
        /// <para>Retrieves the list of game telemetry namespaces available to the caller.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:*:TELEMETRY [READ]</para>
        /// </remarks>
        // List — Retrieves all game telemetry namespaces available to the caller
        // GET /game-telemetry/v1/admin/namespaces
        public async Task<GameTelemetryModels.ListBaseResponseStr> ListAsync(
            AdminNamespacesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/game-telemetry/v1/admin/namespaces")
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GameTelemetryModels.ListBaseResponseStr>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}