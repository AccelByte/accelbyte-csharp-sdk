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
using CloudSaveModels = AccelByte.SDK.Services.CloudSave.Models;

namespace AccelByte.SDK.Services.CloudSave
{





    // AdminPluginConfigGetRequest — Retrieves the plugin configuration
    // GET /cloudsave/v1/admin/namespaces/{namespace}/plugins
    public class AdminPluginConfigGetRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminPluginConfigGetRequest()
        {
        }
    }

    // AdminPluginConfigCreateRequest — Creates the plugin configuration
    // POST /cloudsave/v1/admin/namespaces/{namespace}/plugins
    public class AdminPluginConfigCreateRequest
    {
        // Required
        public CloudSaveModels.ModelsPluginRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPluginConfigCreateRequest(CloudSaveModels.ModelsPluginRequest body)
        {
            Body = body;
        }
    }

    // AdminPluginConfigDeleteRequest — Deletes the plugin configuration
    // DELETE /cloudsave/v1/admin/namespaces/{namespace}/plugins
    public class AdminPluginConfigDeleteRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminPluginConfigDeleteRequest()
        {
        }
    }

    // AdminPluginConfigUpdateRequest — Updates the plugin configuration
    // PATCH /cloudsave/v1/admin/namespaces/{namespace}/plugins
    public class AdminPluginConfigUpdateRequest
    {
        // Required
        public CloudSaveModels.ModelsPluginRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPluginConfigUpdateRequest(CloudSaveModels.ModelsPluginRequest body)
        {
            Body = body;
        }
    }


    // AdminPluginConfigResource — admin-scoped plugin-config operations.
    public class AdminPluginConfigResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminPluginConfigResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves the plugin configuration</summary>
        /// <remarks>
        /// <para>Returns the gRPC plugin configuration for the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLOUDSAVE:PLUGINS [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves the plugin configuration
        // GET /cloudsave/v1/admin/namespaces/{namespace}/plugins
        public async Task<CloudSaveModels.ModelsPluginResponse> GetAsync(
            AdminPluginConfigGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/plugins")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsPluginResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates the plugin configuration</summary>
        /// <remarks>
        /// <para>Creates a new gRPC plugin configuration for the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLOUDSAVE:PLUGINS [CREATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates the plugin configuration
        // POST /cloudsave/v1/admin/namespaces/{namespace}/plugins
        public async Task<CloudSaveModels.ModelsPluginResponse> CreateAsync(
            AdminPluginConfigCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/plugins")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsPluginResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes the plugin configuration</summary>
        /// <remarks>
        /// <para>Removes the gRPC plugin configuration for the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLOUDSAVE:PLUGINS [DELETE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes the plugin configuration
        // DELETE /cloudsave/v1/admin/namespaces/{namespace}/plugins
        public async Task DeleteAsync(
            AdminPluginConfigDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/plugins")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Updates the plugin configuration</summary>
        /// <remarks>
        /// <para>Updates the gRPC plugin configuration for the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLOUDSAVE:PLUGINS [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates the plugin configuration
        // PATCH /cloudsave/v1/admin/namespaces/{namespace}/plugins
        public async Task<CloudSaveModels.ModelsPluginResponse> UpdateAsync(
            AdminPluginConfigUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/cloudsave/v1/admin/namespaces/{namespace}/plugins")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CloudSaveModels.ModelsPluginResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}