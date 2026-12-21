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
using ChallengeModels = AccelByte.SDK.Services.Challenge.Models;

namespace AccelByte.SDK.Services.Challenge
{





    // AdminAssignmentPluginsGetRequest — Retrieves the assignment plugin
    // GET /challenge/v1/admin/namespaces/{namespace}/plugins/assignment
    public class AdminAssignmentPluginsGetRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminAssignmentPluginsGetRequest()
        {
        }
    }

    // AdminAssignmentPluginsUpdateRequest — Updates the assignment plugin
    // PUT /challenge/v1/admin/namespaces/{namespace}/plugins/assignment
    public class AdminAssignmentPluginsUpdateRequest
    {
        // Required
        public ChallengeModels.ModelPluginAssignmentRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminAssignmentPluginsUpdateRequest(ChallengeModels.ModelPluginAssignmentRequest body)
        {
            Body = body;
        }
    }

    // AdminAssignmentPluginsCreateRequest — Creates an assignment plugin
    // POST /challenge/v1/admin/namespaces/{namespace}/plugins/assignment
    public class AdminAssignmentPluginsCreateRequest
    {
        // Required
        public ChallengeModels.ModelPluginAssignmentRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminAssignmentPluginsCreateRequest(ChallengeModels.ModelPluginAssignmentRequest body)
        {
            Body = body;
        }
    }

    // AdminAssignmentPluginsDeleteRequest — Deletes the assignment plugin
    // DELETE /challenge/v1/admin/namespaces/{namespace}/plugins/assignment
    public class AdminAssignmentPluginsDeleteRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminAssignmentPluginsDeleteRequest()
        {
        }
    }


    // AdminAssignmentPluginsResource — admin-scoped assignment-plugins operations.
    public class AdminAssignmentPluginsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminAssignmentPluginsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves the assignment plugin</summary>
        /// <remarks>
        /// <para>Retrieves the assignment plugin configuration for the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHALLENGE:PLUGIN [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves the assignment plugin
        // GET /challenge/v1/admin/namespaces/{namespace}/plugins/assignment
        public async Task<ChallengeModels.ModelPluginAssignmentResponse> GetAsync(
            AdminAssignmentPluginsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/challenge/v1/admin/namespaces/{namespace}/plugins/assignment")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChallengeModels.ModelPluginAssignmentResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the assignment plugin</summary>
        /// <remarks>
        /// <para>Updates the assignment plugin configuration for the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHALLENGE:PLUGIN [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates the assignment plugin
        // PUT /challenge/v1/admin/namespaces/{namespace}/plugins/assignment
        public async Task<ChallengeModels.ModelPluginAssignmentResponse> UpdateAsync(
            AdminAssignmentPluginsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/challenge/v1/admin/namespaces/{namespace}/plugins/assignment")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChallengeModels.ModelPluginAssignmentResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates an assignment plugin</summary>
        /// <remarks>
        /// <para>Creates an assignment plugin configuration for the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHALLENGE:PLUGIN [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates an assignment plugin
        // POST /challenge/v1/admin/namespaces/{namespace}/plugins/assignment
        public async Task<ChallengeModels.ModelPluginAssignmentResponse> CreateAsync(
            AdminAssignmentPluginsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/challenge/v1/admin/namespaces/{namespace}/plugins/assignment")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChallengeModels.ModelPluginAssignmentResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes the assignment plugin</summary>
        /// <remarks>
        /// <para>Deletes the configured assignment plugin for the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHALLENGE:PLUGIN [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes the assignment plugin
        // DELETE /challenge/v1/admin/namespaces/{namespace}/plugins/assignment
        public async Task DeleteAsync(
            AdminAssignmentPluginsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/challenge/v1/admin/namespaces/{namespace}/plugins/assignment")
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