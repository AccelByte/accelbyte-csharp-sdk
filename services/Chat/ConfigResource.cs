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
using ChatModels = AccelByte.SDK.Services.Chat.Models;

namespace AccelByte.SDK.Services.Chat
{




    // ConfigGetRequest — Retrieves the public chat configuration for a namespace
    // GET /chat/v1/public/config/namespaces/{namespace}
    public class ConfigGetRequest
    {
        // Optional
        public string Namespace { get; set; }

        public ConfigGetRequest()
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

        /// <summary>Retrieves the public chat configuration for a namespace</summary>
        /// <remarks>
        /// <para>Get chat config of a namespace.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves the public chat configuration for a namespace
        // GET /chat/v1/public/config/namespaces/{namespace}
        public async Task<ChatModels.ModelsPublicConfigResponse> GetAsync(
            ConfigGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/chat/v1/public/config/namespaces/{namespace}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChatModels.ModelsPublicConfigResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminConfigListRequest — Retrieves configuration for all namespaces
    // GET /chat/v1/admin/config
    public class AdminConfigListRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminConfigListRequest()
        {
        }
    }

    // AdminConfigGetLogRequest — Retrieves the log configuration
    // GET /chat/v1/admin/config/log
    public class AdminConfigGetLogRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminConfigGetLogRequest()
        {
        }
    }

    // AdminConfigUpdateLogRequest — Updates the log configuration
    // PATCH /chat/v1/admin/config/log
    public class AdminConfigUpdateLogRequest
    {
        // Required
        public ChatModels.LogconfigConfiguration Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminConfigUpdateLogRequest(ChatModels.LogconfigConfiguration body)
        {
            Body = body;
        }
    }

    // AdminConfigGetRequest — Retrieves the chat configuration for a namespace
    // GET /chat/v1/admin/config/namespaces/{namespace}
    public class AdminConfigGetRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminConfigGetRequest()
        {
        }
    }

    // AdminConfigUpdateRequest — Updates the chat configuration for a namespace
    // PUT /chat/v1/admin/config/namespaces/{namespace}
    public class AdminConfigUpdateRequest
    {
        // Required
        public ChatModels.ModelsConfigResponse Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminConfigUpdateRequest(ChatModels.ModelsConfigResponse body)
        {
            Body = body;
        }
    }

    // AdminConfigExportRequest — Exports the chat configuration to a JSON file
    // GET /chat/v1/admin/config/namespaces/{namespace}/export
    public class AdminConfigExportRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminConfigExportRequest()
        {
        }
    }

    // AdminConfigImportRequest — Imports chat configuration from a JSON file
    // POST /chat/v1/admin/config/namespaces/{namespace}/import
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
        /// <para>Get chat config of all namespaces.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:*:CHAT:CONFIG [READ]</para>
        /// </remarks>
        // List — Retrieves configuration for all namespaces
        // GET /chat/v1/admin/config
        public async Task<ChatModels.ModelsConfigList> ListAsync(
            AdminConfigListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/chat/v1/admin/config")
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChatModels.ModelsConfigList>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves the log configuration</summary>
        /// <remarks>
        /// <para>Returns the current log configuration for the chat service, including log levels, socket logging, and database query logging settings.</para>
        /// <para>Required permission: ADMIN:CONFIG:LOG [READ]</para>
        /// </remarks>
        // GetLog — Retrieves the log configuration
        // GET /chat/v1/admin/config/log
        public async Task<ChatModels.LogconfigConfiguration> GetLogAsync(
            AdminConfigGetLogRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/chat/v1/admin/config/log")
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChatModels.LogconfigConfiguration>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the log configuration</summary>
        /// <remarks>
        /// <para>Updates the log configuration for the chat service. Omit fields to perform a partial update.</para>
        /// <para>Required permission: ADMIN:CONFIG:LOG [UPDATE]</para>
        /// </remarks>
        // UpdateLog — Updates the log configuration
        // PATCH /chat/v1/admin/config/log
        public async Task<ChatModels.LogconfigConfiguration> UpdateLogAsync(
            AdminConfigUpdateLogRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/chat/v1/admin/config/log")
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChatModels.LogconfigConfiguration>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves the chat configuration for a namespace</summary>
        /// <remarks>
        /// <para>Get chat config of a namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:CONFIG [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves the chat configuration for a namespace
        // GET /chat/v1/admin/config/namespaces/{namespace}
        public async Task<ChatModels.ModelsConfigResponse> GetAsync(
            AdminConfigGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/chat/v1/admin/config/namespaces/{namespace}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChatModels.ModelsConfigResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the chat configuration for a namespace</summary>
        /// <remarks>
        /// <para>Update chat config of a namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates the chat configuration for a namespace
        // PUT /chat/v1/admin/config/namespaces/{namespace}
        public async Task<ChatModels.ModelsConfigResponse> UpdateAsync(
            AdminConfigUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/chat/v1/admin/config/namespaces/{namespace}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChatModels.ModelsConfigResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Exports the chat configuration to a JSON file</summary>
        /// <remarks>
        /// <para>Exports the chat configuration for a namespace as a JSON file. The exported file can be re-imported using the import operation.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:CONFIG [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Export — Exports the chat configuration to a JSON file
        // GET /chat/v1/admin/config/namespaces/{namespace}/export
        public async Task<ChatModels.ModelsConfigExport> ExportAsync(
            AdminConfigExportRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/chat/v1/admin/config/namespaces/{namespace}/export")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChatModels.ModelsConfigExport>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Imports chat configuration from a JSON file</summary>
        /// <remarks>
        /// <para>Imports chat configuration from a JSON file, replacing the existing configuration. Use the export operation to download a file in the correct format.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHAT:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>file: The JSON configuration file to import.</description></item>
        /// </list>
        /// </remarks>
        // Import — Imports chat configuration from a JSON file
        // POST /chat/v1/admin/config/namespaces/{namespace}/import
        public async Task<ChatModels.ModelsImportConfigResponse> ImportAsync(
            AdminConfigImportRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/chat/v1/admin/config/namespaces/{namespace}/import")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithMultipartFile("file", req.File, "file")
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChatModels.ModelsImportConfigResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}