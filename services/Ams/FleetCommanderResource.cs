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
using AmsModels = AccelByte.SDK.Services.Ams.Models;

namespace AccelByte.SDK.Services.Ams
{




    // FleetCommanderCheckAuthRequest — Checks if fleet commander can auth with AMS
    // GET /ams/auth
    public class FleetCommanderCheckAuthRequest
    {
        // Optional
        public string Namespace { get; set; }

        public FleetCommanderCheckAuthRequest()
        {
        }
    }

    // FleetCommanderGetVersionRequest — Retrieves version info
    // GET /ams/version
    public class FleetCommanderGetVersionRequest
    {
        // Optional
        public string Namespace { get; set; }

        public FleetCommanderGetVersionRequest()
        {
        }
    }


    // FleetCommanderResource — public-scoped fleet-commander operations.
    public class FleetCommanderResource
    {
        private readonly IAccelByteInstance _sdk;

        public FleetCommanderResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Checks if fleet commander can auth with AMS</summary>
        /// <remarks>
        /// <para>Checks whether Fleet Commander can communicate with AMS using the current IAM credentials.</para>
        /// </remarks>
        // CheckAuth — Checks if fleet commander can auth with AMS
        // GET /ams/auth
        public async Task CheckAuthAsync(
            FleetCommanderCheckAuthRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ams/auth")
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves version info</summary>
        /// <remarks>
        /// <para>Returns version information for the AMS service.</para>
        /// </remarks>
        // GetVersion — Retrieves version info
        // GET /ams/version
        public async Task GetVersionAsync(
            FleetCommanderGetVersionRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ams/version")
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

    }

}