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




    // DedicatedServersClaimByFleetIdRequest — Claims a dedicated server from a fleet
    // PUT /ams/v1/namespaces/{namespace}/fleets/{fleetID}/claim
    public class DedicatedServersClaimByFleetIdRequest
    {
        // Required
        public string FleetID { get; }
        public AmsModels.ApiFleetClaimReq Body { get; }

        // Optional
        public string Namespace { get; set; }

        public DedicatedServersClaimByFleetIdRequest(string fleetID, AmsModels.ApiFleetClaimReq body)
        {
            FleetID = fleetID;
            Body = body;
        }
    }

    // DedicatedServersClaimByKeysRequest — Claims a dedicated server
    // PUT /ams/v1/namespaces/{namespace}/servers/claim
    public class DedicatedServersClaimByKeysRequest
    {
        // Required
        public AmsModels.ApiFleetClaimByKeysReq Body { get; }

        // Optional
        public string Namespace { get; set; }

        public DedicatedServersClaimByKeysRequest(AmsModels.ApiFleetClaimByKeysReq body)
        {
            Body = body;
        }
    }


    // DedicatedServersResource — public-scoped dedicated-servers operations.
    public class DedicatedServersResource
    {
        private readonly IAccelByteInstance _sdk;

        public DedicatedServersResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Claims a dedicated server from a fleet</summary>
        /// <remarks>
        /// <para>Claims a dedicated server from the specified fleet.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:AMS:SERVER:CLAIM [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>fleetID: Unique identifier for the fleet to claim a dedicated server from.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ClaimByFleetId — Claims a dedicated server from a fleet
        // PUT /ams/v1/namespaces/{namespace}/fleets/{fleetID}/claim
        public async Task<AmsModels.ApiFleetClaimResponse> ClaimByFleetIdAsync(
            DedicatedServersClaimByFleetIdRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/ams/v1/namespaces/{namespace}/fleets/{fleetID}/claim")
                .WithPathParam("fleetID", req.FleetID)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AmsModels.ApiFleetClaimResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Claims a dedicated server</summary>
        /// <remarks>
        /// <para>Claims a dedicated server from fleets with matching claim keys. Claims for regular fleets fail immediately when no server is available, while claims for development fleets can wait briefly for a new server to start before returning `404` if none is ready.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:AMS:SERVER:CLAIM [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ClaimByKeys — Claims a dedicated server
        // PUT /ams/v1/namespaces/{namespace}/servers/claim
        public async Task<AmsModels.ApiFleetClaimResponse> ClaimByKeysAsync(
            DedicatedServersClaimByKeysRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/ams/v1/namespaces/{namespace}/servers/claim")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AmsModels.ApiFleetClaimResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminDedicatedServersGetHistoryByFleetIdRequest — Retrieves history records for a dedicated server in a fleet
    // GET /ams/v1/admin/namespaces/{namespace}/fleets/{fleetID}/servers/history
    public class AdminDedicatedServersGetHistoryByFleetIdRequest
    {
        // Required
        public string FleetID { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Count { get; set; }
        public long? Offset { get; set; }
        public string Reason { get; set; }
        public string Region { get; set; }
        public string ServerId { get; set; }
        public string SortDirection { get; set; }
        public string Status { get; set; }

        public AdminDedicatedServersGetHistoryByFleetIdRequest(string fleetID)
        {
            FleetID = fleetID;
        }
    }

    // AdminDedicatedServersGetInfoRequest — Retrieves dedicated server details
    // GET /ams/v1/admin/namespaces/{namespace}/servers/{serverID}
    public class AdminDedicatedServersGetInfoRequest
    {
        // Required
        public string ServerID { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminDedicatedServersGetInfoRequest(string serverID)
        {
            ServerID = serverID;
        }
    }

    // AdminDedicatedServersGetConnectionInfoRequest — Retrieves dedicated server connection info
    // GET /ams/v1/admin/namespaces/{namespace}/servers/{serverID}/connectioninfo
    public class AdminDedicatedServersGetConnectionInfoRequest
    {
        // Required
        public string ServerID { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminDedicatedServersGetConnectionInfoRequest(string serverID)
        {
            ServerID = serverID;
        }
    }

    // AdminDedicatedServersGetHistoryRequest — Retrieves dedicated server history
    // GET /ams/v1/admin/namespaces/{namespace}/servers/{serverID}/history
    public class AdminDedicatedServersGetHistoryRequest
    {
        // Required
        public string ServerID { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminDedicatedServersGetHistoryRequest(string serverID)
        {
            ServerID = serverID;
        }
    }


    // AdminDedicatedServersResource — admin-scoped dedicated-servers operations.
    public class AdminDedicatedServersResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminDedicatedServersResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves history records for a dedicated server in a fleet</summary>
        /// <remarks>
        /// <para>Retrieves server history records for the specified fleet.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ARMADA:FLEET [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>fleetID: Unique identifier for the fleet whose server history to retrieve.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>count: Defines the largest number of records returned in one page. Defaults to 1000 when not provided.</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>reason: Exit reason</description></item>
        /// <item><description>region: Region to filter the dedicated server history by.</description></item>
        /// <item><description>serverId: Dedicated server ID</description></item>
        /// <item><description>sortDirection: Sort direction for the `createdAt` column. Defaults to `asc` when not provided.</description></item>
        /// <item><description>status: Status of the dedicated server</description></item>
        /// </list>
        /// </remarks>
        // GetHistoryByFleetId — Retrieves history records for a dedicated server in a fleet
        // GET /ams/v1/admin/namespaces/{namespace}/fleets/{fleetID}/servers/history
        public async Task<AmsModels.ApiDSHistoryList> GetHistoryByFleetIdAsync(
            AdminDedicatedServersGetHistoryByFleetIdRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ams/v1/admin/namespaces/{namespace}/fleets/{fleetID}/servers/history")
                .WithPathParam("fleetID", req.FleetID)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("count", req.Count?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("reason", req.Reason)
                .WithQueryParamOptional("region", req.Region)
                .WithQueryParamOptional("serverId", req.ServerId)
                .WithQueryParamOptional("sortDirection", req.SortDirection)
                .WithQueryParamOptional("status", req.Status)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AmsModels.ApiDSHistoryList>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves dedicated server details</summary>
        /// <remarks>
        /// <para>Retrieves details for the specified dedicated server.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ARMADA:FLEET [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>serverID: The id of the dedicated server</description></item>
        /// </list>
        /// </remarks>
        // GetInfo — Retrieves dedicated server details
        // GET /ams/v1/admin/namespaces/{namespace}/servers/{serverID}
        public async Task<AmsModels.ApiFleetServerInfoResponse> GetInfoAsync(
            AdminDedicatedServersGetInfoRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ams/v1/admin/namespaces/{namespace}/servers/{serverID}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("serverID", req.ServerID)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AmsModels.ApiFleetServerInfoResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves dedicated server connection info</summary>
        /// <remarks>
        /// <para>Retrieves connection information for the specified dedicated server.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:AMS:DS:LOGS [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>serverID: The ID of the dedicated server</description></item>
        /// </list>
        /// </remarks>
        // GetConnectionInfo — Retrieves dedicated server connection info
        // GET /ams/v1/admin/namespaces/{namespace}/servers/{serverID}/connectioninfo
        public async Task<AmsModels.ApiFleetServerConnectionInfoResponse> GetConnectionInfoAsync(
            AdminDedicatedServersGetConnectionInfoRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ams/v1/admin/namespaces/{namespace}/servers/{serverID}/connectioninfo")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("serverID", req.ServerID)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AmsModels.ApiFleetServerConnectionInfoResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves dedicated server history</summary>
        /// <remarks>
        /// <para>Retrieves history records for the specified dedicated server.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ARMADA:FLEET [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>serverID: The id of the dedicated server</description></item>
        /// </list>
        /// </remarks>
        // GetHistory — Retrieves dedicated server history
        // GET /ams/v1/admin/namespaces/{namespace}/servers/{serverID}/history
        public async Task<AmsModels.ApiFleetServerHistoryResponse> GetHistoryAsync(
            AdminDedicatedServersGetHistoryRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ams/v1/admin/namespaces/{namespace}/servers/{serverID}/history")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("serverID", req.ServerID)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AmsModels.ApiFleetServerHistoryResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}