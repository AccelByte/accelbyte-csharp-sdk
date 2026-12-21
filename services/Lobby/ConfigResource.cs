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
using LobbyModels = AccelByte.SDK.Services.Lobby.Models;

namespace AccelByte.SDK.Services.Lobby
{





    // AdminConfigListRequest — Retrieves configuration for all namespaces
    // GET /lobby/v1/admin/config
    public class AdminConfigListRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminConfigListRequest()
        {
        }
    }

    // AdminConfigGetLogRequest — Retrieves the current log configuration
    // GET /lobby/v1/admin/config/log
    public class AdminConfigGetLogRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminConfigGetLogRequest()
        {
        }
    }

    // AdminConfigUpdateLogRequest — Updates the log configuration
    // PATCH /lobby/v1/admin/config/log
    public class AdminConfigUpdateLogRequest
    {
        // Required
        public LobbyModels.LogconfigConfiguration Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminConfigUpdateLogRequest(LobbyModels.LogconfigConfiguration body)
        {
            Body = body;
        }
    }

    // AdminConfigGetRequest — Retrieves the configuration for a specified namespace
    // GET /lobby/v1/admin/config/namespaces/{namespace}
    public class AdminConfigGetRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminConfigGetRequest()
        {
        }
    }

    // AdminConfigUpdateRequest — Updates the configuration for a specified namespace
    // PUT /lobby/v1/admin/config/namespaces/{namespace}
    public class AdminConfigUpdateRequest
    {
        // Required
        public LobbyModels.ModelsConfigReq Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminConfigUpdateRequest(LobbyModels.ModelsConfigReq body)
        {
            Body = body;
        }
    }

    // AdminConfigExportRequest — Exports the lobby configuration to a JSON file
    // GET /lobby/v1/admin/config/namespaces/{namespace}/export
    public class AdminConfigExportRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminConfigExportRequest()
        {
        }
    }

    // AdminConfigImportRequest — Imports lobby configuration from a JSON file
    // POST /lobby/v1/admin/config/namespaces/{namespace}/import
    public class AdminConfigImportRequest
    {
        // Optional
        public string Namespace { get; set; }
        public System.IO.Stream File { get; set; }

        public AdminConfigImportRequest()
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

        /// <summary>Retrieves configuration for all namespaces</summary>
        /// <remarks>
        /// <para>Get lobby config of all namespaces. default MaxDSWaitTime is 120 (second)</para>
        /// <para>Required permission: ADMIN:NAMESPACE:*:LOBBY:CONFIG [READ]</para>
        /// </remarks>
        // List — Retrieves configuration for all namespaces
        // GET /lobby/v1/admin/config
        public async Task<LobbyModels.ModelsConfigList> ListAsync(
            AdminConfigListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/lobby/v1/admin/config")
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LobbyModels.ModelsConfigList>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves the current log configuration</summary>
        /// <remarks>
        /// <para>Get Log Configuration</para>
        /// <para>			logLevel use for logging in service, the value can use is trace|debug|info|warning|error|fatal|panic</para>
        /// <para>			socketLogEnabled is use for enable socket log</para>
        /// <para>			logLevelDB use for logging in DB, the value can use is trace|debug|info|warning|error|fatal|panic</para>
        /// <para>			slowQueryThreshold use for logging slow threshold in time measure is nano second</para>
        /// <para>Required permission: ADMIN:CONFIG:LOG [READ]</para>
        /// </remarks>
        // GetLog — Retrieves the current log configuration
        // GET /lobby/v1/admin/config/log
        public async Task<LobbyModels.LogconfigConfiguration> GetLogAsync(
            AdminConfigGetLogRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/lobby/v1/admin/config/log")
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LobbyModels.LogconfigConfiguration>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the log configuration</summary>
        /// <remarks>
        /// <para>Update Log Configuration</para>
        /// <para>				logLevel use for logging in service, the value can use is trace|debug|info|warning|error|fatal|panic</para>
        /// <para>				socketLogEnabled is use for enable socket log</para>
        /// <para>				logLevelDB use for logging in DB, the value can use is trace|debug|info|warning|error|fatal|panic</para>
        /// <para>				slowQueryThreshold use for logging slow threshold in time measure is nano second</para>
        /// <para>Required permission: ADMIN:CONFIG:LOG [UPDATE]</para>
        /// </remarks>
        // UpdateLog — Updates the log configuration
        // PATCH /lobby/v1/admin/config/log
        public async Task<LobbyModels.LogconfigConfiguration> UpdateLogAsync(
            AdminConfigUpdateLogRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/lobby/v1/admin/config/log")
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LobbyModels.LogconfigConfiguration>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves the configuration for a specified namespace</summary>
        /// <remarks>
        /// <para>Get lobby config of a namespace. default MaxDSWaitTime is 120 (second)</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LOBBY:CONFIG [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves the configuration for a specified namespace
        // GET /lobby/v1/admin/config/namespaces/{namespace}
        public async Task<LobbyModels.ModelsConfigReq> GetAsync(
            AdminConfigGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/lobby/v1/admin/config/namespaces/{namespace}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LobbyModels.ModelsConfigReq>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the configuration for a specified namespace</summary>
        /// <remarks>
        /// <para>Updates the lobby configuration for a namespace. MaxDSWaitTime must not be less than 1; if null, it defaults to 120 seconds.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LOBBY:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates the configuration for a specified namespace
        // PUT /lobby/v1/admin/config/namespaces/{namespace}
        public async Task<LobbyModels.ModelsConfigReq> UpdateAsync(
            AdminConfigUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/lobby/v1/admin/config/namespaces/{namespace}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LobbyModels.ModelsConfigReq>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Exports the lobby configuration to a JSON file</summary>
        /// <remarks>
        /// <para>Exports the lobby configuration for the namespace to a JSON file. The exported file can be re-imported using the import operation.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LOBBY:CONFIG [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Export — Exports the lobby configuration to a JSON file
        // GET /lobby/v1/admin/config/namespaces/{namespace}/export
        public async Task<System.IO.Stream> ExportAsync(
            AdminConfigExportRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/lobby/v1/admin/config/namespaces/{namespace}/export")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return new System.IO.MemoryStream(resp.Body);
        }

        /// <summary>Imports lobby configuration from a JSON file</summary>
        /// <remarks>
        /// <para>Imports lobby configuration from a JSON file, replacing the existing configuration. Use the export operation to generate the import file. The `MaxDSWaitTime` value must be at least 1; if omitted, it defaults to 120 seconds.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LOBBY:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>file: Configuration JSON file to import.</description></item>
        /// </list>
        /// </remarks>
        // Import — Imports lobby configuration from a JSON file
        // POST /lobby/v1/admin/config/namespaces/{namespace}/import
        public async Task<LobbyModels.ModelsImportConfigResponse> ImportAsync(
            AdminConfigImportRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/lobby/v1/admin/config/namespaces/{namespace}/import")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithMultipartFile("file", req.File, "file")
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LobbyModels.ModelsImportConfigResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}