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
using SessionModels = AccelByte.SDK.Services.Session.Models;

namespace AccelByte.SDK.Services.Session
{





    // AdminAlertsGetRequest — Retrieves the alerts configuration for the namespace
    // GET /session/v1/admin/namespaces/{namespace}/alerts-configuration
    public class AdminAlertsGetRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminAlertsGetRequest()
        {
        }
    }

    // AdminAlertsUpdateRequest — Updates the alerts configuration for the namespace
    // PUT /session/v1/admin/namespaces/{namespace}/alerts-configuration
    public class AdminAlertsUpdateRequest
    {
        // Required
        public SessionModels.ApimodelsConfigAlertRequestCreate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminAlertsUpdateRequest(SessionModels.ApimodelsConfigAlertRequestCreate body)
        {
            Body = body;
        }
    }

    // AdminAlertsCreateRequest — Creates an alerts configuration for the namespace
    // POST /session/v1/admin/namespaces/{namespace}/alerts-configuration
    public class AdminAlertsCreateRequest
    {
        // Required
        public SessionModels.ApimodelsConfigAlertRequestCreate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminAlertsCreateRequest(SessionModels.ApimodelsConfigAlertRequestCreate body)
        {
            Body = body;
        }
    }

    // AdminAlertsDeleteRequest — Deletes the alerts configuration for the namespace
    // DELETE /session/v1/admin/namespaces/{namespace}/alerts-configuration
    public class AdminAlertsDeleteRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminAlertsDeleteRequest()
        {
        }
    }


    // AdminAlertsResource — admin-scoped alerts operations.
    public class AdminAlertsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminAlertsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves the alerts configuration for the namespace</summary>
        /// <remarks>
        /// <para>Returns the current alerts configuration for the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:CONFIGURATION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves the alerts configuration for the namespace
        // GET /session/v1/admin/namespaces/{namespace}/alerts-configuration
        public async Task<SessionModels.ApimodelsConfigAlertResponse> GetAsync(
            AdminAlertsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/session/v1/admin/namespaces/{namespace}/alerts-configuration")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsConfigAlertResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the alerts configuration for the namespace</summary>
        /// <remarks>
        /// <para>Updates the alerts configuration for the namespace. Required fields: namespace and durationDays (must be greater than 0).</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:CONFIGURATION [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates the alerts configuration for the namespace
        // PUT /session/v1/admin/namespaces/{namespace}/alerts-configuration
        public async Task<SessionModels.ApimodelsConfigAlertResponse> UpdateAsync(
            AdminAlertsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/session/v1/admin/namespaces/{namespace}/alerts-configuration")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsConfigAlertResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates an alerts configuration for the namespace</summary>
        /// <remarks>
        /// <para>Creates an alerts configuration for the namespace. Required fields: namespace and durationDays (must be greater than 0).</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:CONFIGURATION [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates an alerts configuration for the namespace
        // POST /session/v1/admin/namespaces/{namespace}/alerts-configuration
        public async Task<SessionModels.ApimodelsConfigAlertResponse> CreateAsync(
            AdminAlertsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/session/v1/admin/namespaces/{namespace}/alerts-configuration")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsConfigAlertResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes the alerts configuration for the namespace</summary>
        /// <remarks>
        /// <para>Permanently removes the alerts configuration for the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:CONFIGURATION [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes the alerts configuration for the namespace
        // DELETE /session/v1/admin/namespaces/{namespace}/alerts-configuration
        public async Task DeleteAsync(
            AdminAlertsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/session/v1/admin/namespaces/{namespace}/alerts-configuration")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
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