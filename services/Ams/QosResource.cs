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





    // AdminQosListRegionsRequest — Retrieves available AMS QoS regions
    // GET /ams/v1/admin/namespaces/{namespace}/qos
    public class AdminQosListRegionsRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string Status { get; set; }

        public AdminQosListRegionsRequest()
        {
        }
    }

    // AdminQosUpdateRegionRequest — Updates a QoS region status
    // PATCH /ams/v1/admin/namespaces/{namespace}/qos/{region}
    public class AdminQosUpdateRegionRequest
    {
        // Required
        public string Region { get; }
        public AmsModels.ApiUpdateServerRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminQosUpdateRegionRequest(string region, AmsModels.ApiUpdateServerRequest body)
        {
            Region = region;
            Body = body;
        }
    }


    // AdminQosResource — admin-scoped qos operations.
    public class AdminQosResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminQosResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves available AMS QoS regions</summary>
        /// <remarks>
        /// <para>Lists the available AMS QoS services for each region. Game clients can ping the returned IP and port pairs to measure latency, help players choose a region, or send latency results to matchmaking.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:QOS:SERVER [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>status: QoS status, available value: ACTIVE, INACTIVE</description></item>
        /// </list>
        /// </remarks>
        // ListRegions — Retrieves available AMS QoS regions
        // GET /ams/v1/admin/namespaces/{namespace}/qos
        public async Task<AmsModels.ApiQoSEndpointResponse> ListRegionsAsync(
            AdminQosListRegionsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ams/v1/admin/namespaces/{namespace}/qos")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("status", req.Status)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AmsModels.ApiQoSEndpointResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a QoS region status</summary>
        /// <remarks>
        /// <para>Updates the configurable status for the QoS service registered in the specified region.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:QOS:SERVER [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>region: Region of the QoS</description></item>
        /// </list>
        /// </remarks>
        // UpdateRegion — Updates a QoS region status
        // PATCH /ams/v1/admin/namespaces/{namespace}/qos/{region}
        public async Task UpdateRegionAsync(
            AdminQosUpdateRegionRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/ams/v1/admin/namespaces/{namespace}/qos/{region}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("region", req.Region)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

    }
}