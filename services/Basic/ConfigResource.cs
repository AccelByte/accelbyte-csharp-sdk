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
using BasicModels = AccelByte.SDK.Services.Basic.Models;

namespace AccelByte.SDK.Services.Basic
{





    // AdminConfigCreateRequest — Creates a config
    // POST /basic/v1/admin/namespaces/{namespace}/configs
    public class AdminConfigCreateRequest
    {
        // Required
        public BasicModels.ConfigCreate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminConfigCreateRequest(BasicModels.ConfigCreate body)
        {
            Body = body;
        }
    }

    // AdminConfigGetRequest — Retrieves a config
    // GET /basic/v1/admin/namespaces/{namespace}/configs/{configKey}
    public class AdminConfigGetRequest
    {
        // Required
        public string ConfigKey { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminConfigGetRequest(string configKey)
        {
            ConfigKey = configKey;
        }
    }

    // AdminConfigDeleteRequest — Deletes a config
    // DELETE /basic/v1/admin/namespaces/{namespace}/configs/{configKey}
    public class AdminConfigDeleteRequest
    {
        // Required
        public string ConfigKey { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminConfigDeleteRequest(string configKey)
        {
            ConfigKey = configKey;
        }
    }

    // AdminConfigUpdateRequest — Updates a config
    // PATCH /basic/v1/admin/namespaces/{namespace}/configs/{configKey}
    public class AdminConfigUpdateRequest
    {
        // Required
        public string ConfigKey { get; }
        public BasicModels.ConfigUpdate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminConfigUpdateRequest(string configKey, BasicModels.ConfigUpdate body)
        {
            ConfigKey = configKey;
            Body = body;
        }
    }

    // AdminConfigGetPublisherRequest — Retrieves a publisher config
    // GET /basic/v1/admin/namespaces/{namespace}/publisher/configs/{configKey}
    public class AdminConfigGetPublisherRequest
    {
        // Required
        public string ConfigKey { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminConfigGetPublisherRequest(string configKey)
        {
            ConfigKey = configKey;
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

        /// <summary>Creates a config</summary>
        /// <remarks>
        /// <para>Creates a namespace configuration entry with a key-value pair.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:BASIC:CONFIG [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a config
        // POST /basic/v1/admin/namespaces/{namespace}/configs
        public async Task<BasicModels.ConfigInfo> CreateAsync(
            AdminConfigCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/basic/v1/admin/namespaces/{namespace}/configs")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<BasicModels.ConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a config</summary>
        /// <remarks>
        /// <para>Retrieves a configuration entry by key from the specified namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:BASIC:CONFIG [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>configKey: Configuration key to retrieve.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a config
        // GET /basic/v1/admin/namespaces/{namespace}/configs/{configKey}
        public async Task<BasicModels.ConfigInfo> GetAsync(
            AdminConfigGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/basic/v1/admin/namespaces/{namespace}/configs/{configKey}")
                .WithPathParam("configKey", req.ConfigKey)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<BasicModels.ConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a config</summary>
        /// <remarks>
        /// <para>Deletes the specified configuration entry from the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:BASIC:CONFIG [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>configKey: Configuration key to delete.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a config
        // DELETE /basic/v1/admin/namespaces/{namespace}/configs/{configKey}
        public async Task DeleteAsync(
            AdminConfigDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/basic/v1/admin/namespaces/{namespace}/configs/{configKey}")
                .WithPathParam("configKey", req.ConfigKey)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Updates a config</summary>
        /// <remarks>
        /// <para>Updates the value of the specified configuration entry in the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:BASIC:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>configKey: Configuration key to update.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a config
        // PATCH /basic/v1/admin/namespaces/{namespace}/configs/{configKey}
        public async Task<BasicModels.ConfigInfo> UpdateAsync(
            AdminConfigUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/basic/v1/admin/namespaces/{namespace}/configs/{configKey}")
                .WithPathParam("configKey", req.ConfigKey)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<BasicModels.ConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a publisher config</summary>
        /// <remarks>
        /// <para>Retrieves a configuration entry from the publisher namespace by key.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:BASIC:CONFIG [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>configKey: Configuration key to retrieve.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetPublisher — Retrieves a publisher config
        // GET /basic/v1/admin/namespaces/{namespace}/publisher/configs/{configKey}
        public async Task<BasicModels.ConfigInfo> GetPublisherAsync(
            AdminConfigGetPublisherRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/basic/v1/admin/namespaces/{namespace}/publisher/configs/{configKey}")
                .WithPathParam("configKey", req.ConfigKey)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<BasicModels.ConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}