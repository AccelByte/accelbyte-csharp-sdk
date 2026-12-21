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





    // AdminFleetsListRequest — Lists all fleets in a namespace
    // GET /ams/v1/admin/namespaces/{namespace}/fleets
    public class AdminFleetsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public bool? Active { get; set; }
        public long? Count { get; set; }
        public bool? IncludeInactiveRegions { get; set; }
        public string Name { get; set; }
        public long? Offset { get; set; }
        public string Region { get; set; }
        public string SortBy { get; set; }
        public string SortDirection { get; set; }

        public AdminFleetsListRequest()
        {
        }
    }

    // AdminFleetsCreateRequest — Creates a fleet
    // POST /ams/v1/admin/namespaces/{namespace}/fleets
    public class AdminFleetsCreateRequest
    {
        // Required
        public AmsModels.ApiFleetParameters Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminFleetsCreateRequest(AmsModels.ApiFleetParameters body)
        {
            Body = body;
        }
    }

    // AdminFleetsBulkDeleteRequest — Deletes one or more fleets
    // DELETE /ams/v1/admin/namespaces/{namespace}/fleets
    public class AdminFleetsBulkDeleteRequest
    {
        // Required
        public AmsModels.ApiFleetBulkDeleteRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminFleetsBulkDeleteRequest(AmsModels.ApiFleetBulkDeleteRequest body)
        {
            Body = body;
        }
    }

    // AdminFleetsGetRequest — Retrieves a fleet
    // GET /ams/v1/admin/namespaces/{namespace}/fleets/{fleetID}
    public class AdminFleetsGetRequest
    {
        // Required
        public string FleetID { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? IncludeInactiveRegions { get; set; }

        public AdminFleetsGetRequest(string fleetID)
        {
            FleetID = fleetID;
        }
    }

    // AdminFleetsUpdateRequest — Updates a fleet
    // PUT /ams/v1/admin/namespaces/{namespace}/fleets/{fleetID}
    public class AdminFleetsUpdateRequest
    {
        // Required
        public string FleetID { get; }
        public AmsModels.ApiFleetParameters Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminFleetsUpdateRequest(string fleetID, AmsModels.ApiFleetParameters body)
        {
            FleetID = fleetID;
            Body = body;
        }
    }

    // AdminFleetsDeleteRequest — Deletes a fleet
    // DELETE /ams/v1/admin/namespaces/{namespace}/fleets/{fleetID}
    public class AdminFleetsDeleteRequest
    {
        // Required
        public string FleetID { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminFleetsDeleteRequest(string fleetID)
        {
            FleetID = fleetID;
        }
    }

    // AdminFleetsGetDedicatedServerRequest — Retrieves server details and counts for a fleet
    // GET /ams/v1/admin/namespaces/{namespace}/fleets/{fleetID}/servers
    public class AdminFleetsGetDedicatedServerRequest
    {
        // Required
        public string FleetID { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Count { get; set; }
        public long? Offset { get; set; }
        public string Region { get; set; }
        public string ServerId { get; set; }
        public string SortBy { get; set; }
        public string SortDirection { get; set; }
        public string Status { get; set; }

        public AdminFleetsGetDedicatedServerRequest(string fleetID)
        {
            FleetID = fleetID;
        }
    }


    // AdminFleetsResource — admin-scoped fleets operations.
    public class AdminFleetsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminFleetsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists all fleets in a namespace</summary>
        /// <remarks>
        /// <para>Lists fleets in the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ARMADA:FLEET [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>active: Filter fleets by active status</description></item>
        /// <item><description>count: The number of fleets to return</description></item>
        /// <item><description>includeInactiveRegions: include inactive regions in the response</description></item>
        /// <item><description>name: Filter fleets by name</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>region: Filter fleets by region</description></item>
        /// <item><description>sortBy: Sort fleets by column name</description></item>
        /// <item><description>sortDirection: Sort direction (ascending or descending)</description></item>
        /// </list>
        /// </remarks>
        // List — Lists all fleets in a namespace
        // GET /ams/v1/admin/namespaces/{namespace}/fleets
        public async Task<AmsModels.ApiFleetListResponse> ListAsync(
            AdminFleetsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ams/v1/admin/namespaces/{namespace}/fleets")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("active", req.Active?.ToString().ToLower())
                .WithQueryParamOptional("count", req.Count?.ToString())
                .WithQueryParamOptional("includeInactiveRegions", req.IncludeInactiveRegions?.ToString().ToLower())
                .WithQueryParamOptional("name", req.Name)
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("region", req.Region)
                .WithQueryParamOptional("sortBy", req.SortBy)
                .WithQueryParamOptional("sortDirection", req.SortDirection)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AmsModels.ApiFleetListResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a fleet</summary>
        /// <remarks>
        /// <para>Creates a fleet for the namespace using the provided fleet configuration. You can also include sampling rules for fleet artifacts.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ARMADA:FLEET [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a fleet
        // POST /ams/v1/admin/namespaces/{namespace}/fleets
        public async Task<AmsModels.ApiFleetCreateResponse> CreateAsync(
            AdminFleetsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/ams/v1/admin/namespaces/{namespace}/fleets")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AmsModels.ApiFleetCreateResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes one or more fleets</summary>
        /// <remarks>
        /// <para>Deletes up to 1000 fleets in a single request using the fleet IDs sent with the request.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ARMADA:FLEET [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkDelete — Deletes one or more fleets
        // DELETE /ams/v1/admin/namespaces/{namespace}/fleets
        public async Task<AmsModels.ApiFleetBulkDeleteResponse> BulkDeleteAsync(
            AdminFleetsBulkDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/ams/v1/admin/namespaces/{namespace}/fleets")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AmsModels.ApiFleetBulkDeleteResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a fleet</summary>
        /// <remarks>
        /// <para>Retrieves the specified fleet.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ARMADA:FLEET [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>fleetID: Unique identifier for the fleet to retrieve.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>includeInactiveRegions: include inactive regions in the response</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a fleet
        // GET /ams/v1/admin/namespaces/{namespace}/fleets/{fleetID}
        public async Task<AmsModels.ApiFleetGetResponse> GetAsync(
            AdminFleetsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ams/v1/admin/namespaces/{namespace}/fleets/{fleetID}")
                .WithPathParam("fleetID", req.FleetID)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("includeInactiveRegions", req.IncludeInactiveRegions?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AmsModels.ApiFleetGetResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a fleet</summary>
        /// <remarks>
        /// <para>Updates the fleet configuration and replaces the current fleet settings with the values in the request. You can also update the fleet artifact sampling rules.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ARMADA:FLEET [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>fleetID: Unique identifier for the fleet to update.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a fleet
        // PUT /ams/v1/admin/namespaces/{namespace}/fleets/{fleetID}
        public async Task UpdateAsync(
            AdminFleetsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/ams/v1/admin/namespaces/{namespace}/fleets/{fleetID}")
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

            
        }

        /// <summary>Deletes a fleet</summary>
        /// <remarks>
        /// <para>Deletes the specified fleet.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ARMADA:FLEET [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>fleetID: Unique identifier for the fleet to delete.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a fleet
        // DELETE /ams/v1/admin/namespaces/{namespace}/fleets/{fleetID}
        public async Task DeleteAsync(
            AdminFleetsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/ams/v1/admin/namespaces/{namespace}/fleets/{fleetID}")
                .WithPathParam("fleetID", req.FleetID)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves server details and counts for a fleet</summary>
        /// <remarks>
        /// <para>Retrieves server details and counts for the specified fleet.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ARMADA:FLEET [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>fleetID: Unique identifier for the fleet whose servers to retrieve.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>count: The data limit</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>region: The servers region</description></item>
        /// <item><description>serverId: Unique identifier for the server to filter by.</description></item>
        /// <item><description>sortBy: The field by which to order the data</description></item>
        /// <item><description>sortDirection: The data ordering direction</description></item>
        /// <item><description>status: The servers status</description></item>
        /// </list>
        /// </remarks>
        // GetDedicatedServer — Retrieves server details and counts for a fleet
        // GET /ams/v1/admin/namespaces/{namespace}/fleets/{fleetID}/servers
        public async Task<AmsModels.ApiFleetServersResponse> GetDedicatedServerAsync(
            AdminFleetsGetDedicatedServerRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ams/v1/admin/namespaces/{namespace}/fleets/{fleetID}/servers")
                .WithPathParam("fleetID", req.FleetID)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("count", req.Count?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("region", req.Region)
                .WithQueryParamOptional("serverId", req.ServerId)
                .WithQueryParamOptional("sortBy", req.SortBy)
                .WithQueryParamOptional("sortDirection", req.SortDirection)
                .WithQueryParamOptional("status", req.Status)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AmsModels.ApiFleetServersResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}