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




    // SteamPlaytimeGetRequest — Retrieves a player's total Steam playtime for a specific game
    // GET /game-telemetry/v1/protected/steamIds/{steamId}/playtime
    public class SteamPlaytimeGetRequest
    {
        // Required
        public string SteamId { get; }

        // Optional
        public string Namespace { get; set; }

        public SteamPlaytimeGetRequest(string steamId)
        {
            SteamId = steamId;
        }
    }

    // SteamPlaytimeUpdateRequest — Updates a player's cached Steam playtime for a specific game
    // PUT /game-telemetry/v1/protected/steamIds/{steamId}/playtime/{playtime}
    public class SteamPlaytimeUpdateRequest
    {
        // Required
        public string Playtime { get; }
        public string SteamId { get; }

        // Optional
        public string Namespace { get; set; }

        public SteamPlaytimeUpdateRequest(string playtime, string steamId)
        {
            Playtime = playtime;
            SteamId = steamId;
        }
    }


    // SteamPlaytimeResource — public-scoped steam-playtime operations.
    public class SteamPlaytimeResource
    {
        private readonly IAccelByteInstance _sdk;

        public SteamPlaytimeResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves a player's total Steam playtime for a specific game</summary>
        /// <remarks>
        /// <para>Retrieves the player's total Steam playtime for a specific game (AppId) and caches the result. The player's Steam account must be public for the service to access their playtime data.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>steamId: Steam account ID of the player.</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a player's total Steam playtime for a specific game
        // GET /game-telemetry/v1/protected/steamIds/{steamId}/playtime
        public async Task<GameTelemetryModels.PlayTimeResponse> GetAsync(
            SteamPlaytimeGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/game-telemetry/v1/protected/steamIds/{steamId}/playtime")
                .WithPathParam("steamId", req.SteamId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GameTelemetryModels.PlayTimeResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a player's cached Steam playtime for a specific game</summary>
        /// <remarks>
        /// <para>Updates the player's total Steam playtime in the cache for a specific game (AppId).</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>playtime: Total playtime value to set, in minutes.</description></item>
        /// <item><description>steamId: Steam account ID of the player.</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a player's cached Steam playtime for a specific game
        // PUT /game-telemetry/v1/protected/steamIds/{steamId}/playtime/{playtime}
        public async Task<GameTelemetryModels.PlayTimeResponse> UpdateAsync(
            SteamPlaytimeUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/game-telemetry/v1/protected/steamIds/{steamId}/playtime/{playtime}")
                .WithPathParam("playtime", req.Playtime)
                .WithPathParam("steamId", req.SteamId)
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GameTelemetryModels.PlayTimeResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

}