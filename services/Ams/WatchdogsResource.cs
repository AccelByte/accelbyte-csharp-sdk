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




    // WatchdogsConnectLocalRequest — Connects a local watchdog
    // GET /ams/v1/namespaces/{namespace}/local/{watchdogID}/connect
    public class WatchdogsConnectLocalRequest
    {
        // Required
        public string WatchdogID { get; }

        // Optional
        public string Namespace { get; set; }

        public WatchdogsConnectLocalRequest(string watchdogID)
        {
            WatchdogID = watchdogID;
        }
    }

    // WatchdogsConnectRequest — Connects a watchdog
    // GET /ams/v1/namespaces/{namespace}/watchdogs/{watchdogID}/connect
    public class WatchdogsConnectRequest
    {
        // Required
        public string WatchdogID { get; }

        // Optional
        public string Namespace { get; set; }

        public WatchdogsConnectRequest(string watchdogID)
        {
            WatchdogID = watchdogID;
        }
    }


    // WatchdogsResource — public-scoped watchdogs operations.
    public class WatchdogsResource
    {
        private readonly IAccelByteInstance _sdk;

        public WatchdogsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Connects a local watchdog</summary>
        /// <remarks>
        /// <para>Supports local dedicated server development scenarios.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:AMS:LOCALDS [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>watchdogID: Identifier for the local watchdog to connect.</description></item>
        /// </list>
        /// </remarks>
        // ConnectLocal — Connects a local watchdog
        // GET /ams/v1/namespaces/{namespace}/local/{watchdogID}/connect
        public async Task ConnectLocalAsync(
            WatchdogsConnectLocalRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ams/v1/namespaces/{namespace}/local/{watchdogID}/connect")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("watchdogID", req.WatchdogID)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Connects a watchdog</summary>
        /// <remarks>
        /// <para>Connects the specified watchdog.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:ARMADA:WATCHDOG [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>watchdogID: Identifier for the watchdog to connect.</description></item>
        /// </list>
        /// </remarks>
        // Connect — Connects a watchdog
        // GET /ams/v1/namespaces/{namespace}/watchdogs/{watchdogID}/connect
        public async Task ConnectAsync(
            WatchdogsConnectRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ams/v1/namespaces/{namespace}/watchdogs/{watchdogID}/connect")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("watchdogID", req.WatchdogID)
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