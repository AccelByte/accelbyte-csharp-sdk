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





    // AdminFeatureFlagsGetRequest — Retrieves the play feature flag for the namespace
    // GET /match2/v1/admin/namespaces/{namespace}/playfeatureflag
    public class AdminFeatureFlagsGetRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminFeatureFlagsGetRequest()
        {
        }
    }

    // AdminFeatureFlagsUpdateRequest — Creates or updates the play feature flag for the namespace
    // POST /match2/v1/admin/namespaces/{namespace}/playfeatureflag
    public class AdminFeatureFlagsUpdateRequest
    {
        // Required
        public MatchmakingModels.ModelsPlayFeatureFlag Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminFeatureFlagsUpdateRequest(MatchmakingModels.ModelsPlayFeatureFlag body)
        {
            Body = body;
        }
    }

    // AdminFeatureFlagsDeleteRequest — Deletes the play feature flag for the namespace
    // DELETE /match2/v1/admin/namespaces/{namespace}/playfeatureflag
    public class AdminFeatureFlagsDeleteRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminFeatureFlagsDeleteRequest()
        {
        }
    }


    // AdminFeatureFlagsResource — admin-scoped feature-flags operations.
    public class AdminFeatureFlagsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminFeatureFlagsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves the play feature flag for the namespace</summary>
        /// <remarks>
        /// <para>Returns the matchmaking play feature flag for the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:MATCHMAKING:PLAYFEATUREFLAG [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves the play feature flag for the namespace
        // GET /match2/v1/admin/namespaces/{namespace}/playfeatureflag
        public async Task<MatchmakingModels.ModelsPlayFeatureFlag> GetAsync(
            AdminFeatureFlagsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/match2/v1/admin/namespaces/{namespace}/playfeatureflag")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<MatchmakingModels.ModelsPlayFeatureFlag>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates or updates the play feature flag for the namespace</summary>
        /// <remarks>
        /// <para>Creates or updates the play feature flag configuration for the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:MATCHMAKING:PLAYFEATUREFLAG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Creates or updates the play feature flag for the namespace
        // POST /match2/v1/admin/namespaces/{namespace}/playfeatureflag
        public async Task<MatchmakingModels.ModelsPlayFeatureFlag> UpdateAsync(
            AdminFeatureFlagsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/match2/v1/admin/namespaces/{namespace}/playfeatureflag")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<MatchmakingModels.ModelsPlayFeatureFlag>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes the play feature flag for the namespace</summary>
        /// <remarks>
        /// <para>Delete matchmaking Play Feature Flag.</para>
        /// <para>Deleting the current namespace's custom config only removes it from the database, the system will then use the environment variable defined in the ConfigMap instead.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:MATCHMAKING:PLAYFEATUREFLAG [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes the play feature flag for the namespace
        // DELETE /match2/v1/admin/namespaces/{namespace}/playfeatureflag
        public async Task DeleteAsync(
            AdminFeatureFlagsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/match2/v1/admin/namespaces/{namespace}/playfeatureflag")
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