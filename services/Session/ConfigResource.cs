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





    // AdminConfigGetLogRequest — Retrieves the log configuration
    // GET /session/v1/admin/config/log
    public class AdminConfigGetLogRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminConfigGetLogRequest()
        {
        }
    }

    // AdminConfigUpdateLogRequest — Updates the log configuration
    // PATCH /session/v1/admin/config/log
    public class AdminConfigUpdateLogRequest
    {
        // Required
        public SessionModels.LogconfigConfiguration Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminConfigUpdateLogRequest(SessionModels.LogconfigConfiguration body)
        {
            Body = body;
        }
    }

    // AdminConfigListEnvironmentVariablesRequest — Lists environment variables for the session service
    // GET /session/v1/admin/environment-variables
    public class AdminConfigListEnvironmentVariablesRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminConfigListEnvironmentVariablesRequest()
        {
        }
    }

    // AdminConfigListRequest — Retrieves global configuration data
    // GET /session/v1/admin/global-configurations
    public class AdminConfigListRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminConfigListRequest()
        {
        }
    }

    // AdminConfigUpdateRequest — Creates or updates global configuration data
    // PUT /session/v1/admin/global-configurations
    public class AdminConfigUpdateRequest
    {
        // Required
        public SessionModels.ApimodelsPutGlobalConfigurationRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminConfigUpdateRequest(SessionModels.ApimodelsPutGlobalConfigurationRequest body)
        {
            Body = body;
        }
    }

    // AdminConfigDeleteRequest — Deletes global configuration data
    // DELETE /session/v1/admin/global-configurations
    public class AdminConfigDeleteRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminConfigDeleteRequest()
        {
        }
    }


    // AdminConfigResource — admin-scoped config operations.
    public class AdminConfigResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminConfigResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves the log configuration</summary>
        /// <remarks>
        /// <para>Returns the current log level and configuration for the session service.</para>
        /// <para>Required permission: ADMIN:CONFIG:LOG [READ]</para>
        /// </remarks>
        // GetLog — Retrieves the log configuration
        // GET /session/v1/admin/config/log
        public async Task<SessionModels.LogconfigConfiguration> GetLogAsync(
            AdminConfigGetLogRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/session/v1/admin/config/log")
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.LogconfigConfiguration>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the log configuration</summary>
        /// <remarks>
        /// <para>Updates the log level and configuration for the session service.</para>
        /// <para>Required permission: ADMIN:CONFIG:LOG [UPDATE]</para>
        /// </remarks>
        // UpdateLog — Updates the log configuration
        // PATCH /session/v1/admin/config/log
        public async Task<SessionModels.LogconfigConfiguration> UpdateLogAsync(
            AdminConfigUpdateLogRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/session/v1/admin/config/log")
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.LogconfigConfiguration>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists environment variables for the session service</summary>
        /// <remarks>
        /// <para>List of environment variables.</para>
        /// <para>Required permission: ADMIN:SESSION:CONFIGURATION:ENVIRONMENTVARIABLE [READ]</para>
        /// </remarks>
        // ListEnvironmentVariables — Lists environment variables for the session service
        // GET /session/v1/admin/environment-variables
        public async Task<SessionModels.ApimodelsEnvironmentVariableListResponse> ListEnvironmentVariablesAsync(
            AdminConfigListEnvironmentVariablesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/session/v1/admin/environment-variables")
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsEnvironmentVariableListResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves global configuration data</summary>
        /// <remarks>
        /// <para>Record of global configuration data.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:SESSION:CONFIGURATION [READ]</para>
        /// </remarks>
        // List — Retrieves global configuration data
        // GET /session/v1/admin/global-configurations
        public async Task<SessionModels.ApimodelsGlobalConfigurationResponse> ListAsync(
            AdminConfigListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/session/v1/admin/global-configurations")
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsGlobalConfigurationResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates or updates global configuration data</summary>
        /// <remarks>
        /// <para>Creates a new global configuration or replaces the existing one if it already exists.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:SESSION:CONFIGURATION [UPDATE]</para>
        /// </remarks>
        // Update — Creates or updates global configuration data
        // PUT /session/v1/admin/global-configurations
        public async Task<SessionModels.ApimodelsGlobalConfigurationResponse> UpdateAsync(
            AdminConfigUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/session/v1/admin/global-configurations")
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsGlobalConfigurationResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes global configuration data</summary>
        /// <remarks>
        /// <para>Delete of global configuration data.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:SESSION:CONFIGURATION [DELETE]</para>
        /// </remarks>
        // Delete — Deletes global configuration data
        // DELETE /session/v1/admin/global-configurations
        public async Task<string> DeleteAsync(
            AdminConfigDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/session/v1/admin/global-configurations")
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return Encoding.UTF8.GetString(resp.Body);
        }

    }
}