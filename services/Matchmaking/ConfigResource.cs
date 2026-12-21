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
using MatchmakingModels = AccelByte.SDK.Services.Matchmaking.Models;

namespace AccelByte.SDK.Services.Matchmaking
{




    // ConfigGetVersionRequest — Checks the service version
    // GET /match2/version
    public class ConfigGetVersionRequest
    {
        // Optional
        public string Namespace { get; set; }

        public ConfigGetVersionRequest()
        {
        }
    }


    // ConfigResource — public-scoped config operations.
    public class ConfigResource
    {
        private readonly IAccelByteInstance _sdk;

        public ConfigResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Checks the service version</summary>
        /// <remarks>
        /// <para>Returns the current version of the Match2 service.</para>
        /// </remarks>
        // GetVersion — Checks the service version
        // GET /match2/version
        public async Task GetVersionAsync(
            ConfigGetVersionRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/match2/version")
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

    }

    // AdminConfigGetLogRequest — Retrieves the log configuration
    // GET /match2/v1/admin/config/log
    public class AdminConfigGetLogRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminConfigGetLogRequest()
        {
        }
    }

    // AdminConfigUpdateLogRequest — Updates the log configuration
    // PATCH /match2/v1/admin/config/log
    public class AdminConfigUpdateLogRequest
    {
        // Required
        public MatchmakingModels.LogconfigConfiguration Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminConfigUpdateLogRequest(MatchmakingModels.LogconfigConfiguration body)
        {
            Body = body;
        }
    }

    // AdminConfigListRequest — Lists matchmaking configurations for all namespaces
    // GET /match2/v1/config
    public class AdminConfigListRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminConfigListRequest()
        {
        }
    }

    // AdminConfigGetRequest — Retrieves the matchmaking configuration for the namespace
    // GET /match2/v1/config/namespaces/{namespace}
    public class AdminConfigGetRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminConfigGetRequest()
        {
        }
    }

    // AdminConfigUpdateRequest — Updates the matchmaking configuration for the namespace
    // PATCH /match2/v1/config/namespaces/{namespace}
    public class AdminConfigUpdateRequest
    {
        // Required
        public MatchmakingModels.ApiPatchNamespaceConfigRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminConfigUpdateRequest(MatchmakingModels.ApiPatchNamespaceConfigRequest body)
        {
            Body = body;
        }
    }

    // AdminConfigListEnvironmentVariablesRequest — Lists environment variables
    // GET /match2/v1/environment-variables
    public class AdminConfigListEnvironmentVariablesRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminConfigListEnvironmentVariablesRequest()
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
        /// <para>Returns the log configuration for the service.</para>
        /// <para>Required permission: ADMIN:CONFIG:LOG [READ]</para>
        /// </remarks>
        // GetLog — Retrieves the log configuration
        // GET /match2/v1/admin/config/log
        public async Task<MatchmakingModels.LogconfigConfiguration> GetLogAsync(
            AdminConfigGetLogRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/match2/v1/admin/config/log")
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<MatchmakingModels.LogconfigConfiguration>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the log configuration</summary>
        /// <remarks>
        /// <para>Updates the log configuration for the service.</para>
        /// <para>Required permission: ADMIN:CONFIG:LOG [UPDATE]</para>
        /// </remarks>
        // UpdateLog — Updates the log configuration
        // PATCH /match2/v1/admin/config/log
        public async Task<MatchmakingModels.LogconfigConfiguration> UpdateLogAsync(
            AdminConfigUpdateLogRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/match2/v1/admin/config/log")
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<MatchmakingModels.LogconfigConfiguration>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists matchmaking configurations for all namespaces</summary>
        /// <remarks>
        /// <para>Lists matchmaking configurations across all namespaces. Only includes namespaces with a custom configuration applied.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:*:MATCHMAKING:CONFIG [READ]</para>
        /// </remarks>
        // List — Lists matchmaking configurations for all namespaces
        // GET /match2/v1/config
        public async Task<MatchmakingModels.ApiNamespaceConfigList> ListAsync(
            AdminConfigListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/match2/v1/config")
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<MatchmakingModels.ApiNamespaceConfigList>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves the matchmaking configuration for the namespace</summary>
        /// <remarks>
        /// <para>Returns the matchmaking configuration for the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:MATCHMAKING:CONFIG [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves the matchmaking configuration for the namespace
        // GET /match2/v1/config/namespaces/{namespace}
        public async Task<MatchmakingModels.ConfigmodelsNamespaceConfig> GetAsync(
            AdminConfigGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/match2/v1/config/namespaces/{namespace}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<MatchmakingModels.ConfigmodelsNamespaceConfig>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the matchmaking configuration for the namespace</summary>
        /// <remarks>
        /// <para>Partially updates the matchmaking configuration for the namespace. Only fields included in the update take effect; omitted fields are left unchanged.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:MATCHMAKING:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates the matchmaking configuration for the namespace
        // PATCH /match2/v1/config/namespaces/{namespace}
        public async Task<MatchmakingModels.ConfigmodelsNamespaceConfig> UpdateAsync(
            AdminConfigUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/match2/v1/config/namespaces/{namespace}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<MatchmakingModels.ConfigmodelsNamespaceConfig>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists environment variables</summary>
        /// <remarks>
        /// <para>Lists all environment variables available to the service.</para>
        /// <para>Required permission: ADMIN:MATCHMAKING:CONFIGURATION:ENVIRONMENTVARIABLE [READ]</para>
        /// </remarks>
        // ListEnvironmentVariables — Lists environment variables
        // GET /match2/v1/environment-variables
        public async Task<MatchmakingModels.ApiListEnvironmentVariablesResponse> ListEnvironmentVariablesAsync(
            AdminConfigListEnvironmentVariablesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/match2/v1/environment-variables")
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<MatchmakingModels.ApiListEnvironmentVariablesResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}