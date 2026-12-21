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
using IamModels = AccelByte.SDK.Services.Iam.Models;

namespace AccelByte.SDK.Services.Iam
{





    // AdminDevicesListRequest — Retrieves devices a user has used to log in
    // GET /iam/v4/admin/namespaces/{namespace}/devices
    public class AdminDevicesListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string UserId { get; set; }

        public AdminDevicesListRequest()
        {
        }
    }

    // AdminDevicesListBannedAllRequest — Retrieves banned devices with pagination
    // GET /iam/v4/admin/namespaces/{namespace}/devices/banned
    public class AdminDevicesListBannedAllRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string DeviceType { get; set; }
        public string EndDate { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string StartDate { get; set; }

        public AdminDevicesListBannedAllRequest()
        {
        }
    }

    // AdminDevicesListBannedUserRequest — Retrieves device bans for a user
    // GET /iam/v4/admin/namespaces/{namespace}/devices/bans
    public class AdminDevicesListBannedUserRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminDevicesListBannedUserRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminDevicesBanRequest — Bans a device
    // POST /iam/v4/admin/namespaces/{namespace}/devices/bans
    public class AdminDevicesBanRequest
    {
        // Required
        public IamModels.ModelDeviceBanRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminDevicesBanRequest(IamModels.ModelDeviceBanRequest body)
        {
            Body = body;
        }
    }

    // AdminDevicesGetBannedRequest — Retrieves a device ban configuration
    // GET /iam/v4/admin/namespaces/{namespace}/devices/bans/{banId}
    public class AdminDevicesGetBannedRequest
    {
        // Required
        public string BanId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminDevicesGetBannedRequest(string banId)
        {
            BanId = banId;
        }
    }

    // AdminDevicesUpdateBannedRequest — Updates a device ban configuration
    // PUT /iam/v4/admin/namespaces/{namespace}/devices/bans/{banId}
    public class AdminDevicesUpdateBannedRequest
    {
        // Required
        public string BanId { get; }
        public IamModels.ModelDeviceBanUpdateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminDevicesUpdateBannedRequest(string banId, IamModels.ModelDeviceBanUpdateRequest body)
        {
            BanId = banId;
            Body = body;
        }
    }

    // AdminDevicesGenerateReportRequest — Generates a device activity report
    // GET /iam/v4/admin/namespaces/{namespace}/devices/report
    public class AdminDevicesGenerateReportRequest
    {
        // Required
        public string DeviceType { get; }

        // Optional
        public string Namespace { get; set; }
        public string EndDate { get; set; }
        public string StartDate { get; set; }

        public AdminDevicesGenerateReportRequest(string deviceType)
        {
            DeviceType = deviceType;
        }
    }

    // AdminDevicesListTypesRequest — Retrieves available device types
    // GET /iam/v4/admin/namespaces/{namespace}/devices/types
    public class AdminDevicesListTypesRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminDevicesListTypesRequest()
        {
        }
    }

    // AdminDevicesListBannedRequest — Retrieves ban records for a device
    // GET /iam/v4/admin/namespaces/{namespace}/devices/{deviceId}/bans
    public class AdminDevicesListBannedRequest
    {
        // Required
        public string DeviceId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminDevicesListBannedRequest(string deviceId)
        {
            DeviceId = deviceId;
        }
    }

    // AdminDevicesUnbanRequest — Unbans a device
    // PUT /iam/v4/admin/namespaces/{namespace}/devices/{deviceId}/unban
    public class AdminDevicesUnbanRequest
    {
        // Required
        public string DeviceId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminDevicesUnbanRequest(string deviceId)
        {
            DeviceId = deviceId;
        }
    }

    // AdminDevicesListUsersRequest — Retrieves users who have logged in on a device
    // GET /iam/v4/admin/namespaces/{namespace}/devices/{deviceId}/users
    public class AdminDevicesListUsersRequest
    {
        // Required
        public string DeviceId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminDevicesListUsersRequest(string deviceId)
        {
            DeviceId = deviceId;
        }
    }


    // AdminDevicesResource — admin-scoped devices operations.
    public class AdminDevicesResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminDevicesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves devices a user has used to log in</summary>
        /// <remarks>
        /// <para>Returns the devices a user has used to log in.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:DEVICE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // List — Retrieves devices a user has used to log in
        // GET /iam/v4/admin/namespaces/{namespace}/devices
        public async Task<IamModels.ModelDevicesResponse> ListAsync(
            AdminDevicesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v4/admin/namespaces/{namespace}/devices")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("userId", req.UserId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelDevicesResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves banned devices with pagination</summary>
        /// <remarks>
        /// <para>Returns banned devices. Supports offset/limit pagination and filtering by device type and date range.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:DEVICE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>deviceType: The device type to filter by.</description></item>
        /// <item><description>endDate: Filter bans created on or before this date. Format: ISO 8601.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>startDate: Filter bans created on or after this date. Format: ISO 8601.</description></item>
        /// </list>
        /// </remarks>
        // ListBannedAll — Retrieves banned devices with pagination
        // GET /iam/v4/admin/namespaces/{namespace}/devices/banned
        public async Task<IamModels.ModelDeviceBannedResponse> ListBannedAllAsync(
            AdminDevicesListBannedAllRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v4/admin/namespaces/{namespace}/devices/banned")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("deviceType", req.DeviceType)
                .WithQueryParamOptional("endDate", req.EndDate)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("startDate", req.StartDate)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelDeviceBannedResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves device bans for a user</summary>
        /// <remarks>
        /// <para>Returns device bans for the specified user.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:DEVICE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // ListBannedUser — Retrieves device bans for a user
        // GET /iam/v4/admin/namespaces/{namespace}/devices/bans
        public async Task<IamModels.ModelDeviceBansResponse> ListBannedUserAsync(
            AdminDevicesListBannedUserRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v4/admin/namespaces/{namespace}/devices/bans")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("userId", req.UserId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelDeviceBansResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Bans a device</summary>
        /// <remarks>
        /// <para>Creates a new device ban.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:DEVICE [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Ban — Bans a device
        // POST /iam/v4/admin/namespaces/{namespace}/devices/bans
        public async Task BanAsync(
            AdminDevicesBanRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/admin/namespaces/{namespace}/devices/bans")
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

        /// <summary>Retrieves a device ban configuration</summary>
        /// <remarks>
        /// <para>Returns the device ban configuration.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:DEVICE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>banId: Identifier of the ban record to retrieve.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetBanned — Retrieves a device ban configuration
        // GET /iam/v4/admin/namespaces/{namespace}/devices/bans/{banId}
        public async Task<IamModels.ModelDeviceBanResponse> GetBannedAsync(
            AdminDevicesGetBannedRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v4/admin/namespaces/{namespace}/devices/bans/{banId}")
                .WithPathParam("banId", req.BanId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelDeviceBanResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a device ban configuration</summary>
        /// <remarks>
        /// <para>Updates an existing device ban configuration.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:DEVICE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>banId: Identifier of the ban record to update.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateBanned — Updates a device ban configuration
        // PUT /iam/v4/admin/namespaces/{namespace}/devices/bans/{banId}
        public async Task UpdateBannedAsync(
            AdminDevicesUpdateBannedRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/iam/v4/admin/namespaces/{namespace}/devices/bans/{banId}")
                .WithPathParam("banId", req.BanId)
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

        /// <summary>Generates a device activity report</summary>
        /// <remarks>
        /// <para>Generates a report of device activity, filtered by device type and date range.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:DEVICE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>endDate: Filter activity on or before this date. Format: ISO 8601.</description></item>
        /// <item><description>startDate: Filter activity on or after this date. Format: ISO 8601.</description></item>
        /// <item><description>deviceType: The device type to filter by.</description></item>
        /// </list>
        /// </remarks>
        // GenerateReport — Generates a device activity report
        // GET /iam/v4/admin/namespaces/{namespace}/devices/report
        public async Task GenerateReportAsync(
            AdminDevicesGenerateReportRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v4/admin/namespaces/{namespace}/devices/report")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("deviceType", req.DeviceType)
                .WithQueryParamOptional("endDate", req.EndDate)
                .WithQueryParamOptional("startDate", req.StartDate)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves available device types</summary>
        /// <remarks>
        /// <para>Returns the list of available device types.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:DEVICE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ListTypes — Retrieves available device types
        // GET /iam/v4/admin/namespaces/{namespace}/devices/types
        public async Task<IamModels.ModelDeviceTypesResponse> ListTypesAsync(
            AdminDevicesListTypesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v4/admin/namespaces/{namespace}/devices/types")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelDeviceTypesResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves ban records for a device</summary>
        /// <remarks>
        /// <para>Returns ban records for the specified device.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:DEVICE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>deviceId: Unique identifier for the device.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ListBanned — Retrieves ban records for a device
        // GET /iam/v4/admin/namespaces/{namespace}/devices/{deviceId}/bans
        public async Task<IamModels.ModelDeviceBansResponse> ListBannedAsync(
            AdminDevicesListBannedRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v4/admin/namespaces/{namespace}/devices/{deviceId}/bans")
                .WithPathParam("deviceId", req.DeviceId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelDeviceBansResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Unbans a device</summary>
        /// <remarks>
        /// <para>Removes the ban from the specified device.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:DEVICE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>deviceId: Unique identifier for the device.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Unban — Unbans a device
        // PUT /iam/v4/admin/namespaces/{namespace}/devices/{deviceId}/unban
        public async Task UnbanAsync(
            AdminDevicesUnbanRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/iam/v4/admin/namespaces/{namespace}/devices/{deviceId}/unban")
                .WithPathParam("deviceId", req.DeviceId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves users who have logged in on a device</summary>
        /// <remarks>
        /// <para>Returns users who have logged in on the specified device.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>deviceId: Unique identifier for the device.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ListUsers — Retrieves users who have logged in on a device
        // GET /iam/v4/admin/namespaces/{namespace}/devices/{deviceId}/users
        public async Task<IamModels.ModelDeviceUsersResponse> ListUsersAsync(
            AdminDevicesListUsersRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v4/admin/namespaces/{namespace}/devices/{deviceId}/users")
                .WithPathParam("deviceId", req.DeviceId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelDeviceUsersResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}