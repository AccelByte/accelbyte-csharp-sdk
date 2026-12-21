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





    // AdminRetentionGetRequest — Gets the retention settings of a namespace
    // GET /challenge/v1/admin/namespaces/{namespace}/retention
    public class AdminRetentionGetRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminRetentionGetRequest()
        {
        }
    }

    // AdminRetentionUpdateRequest — Sets the retention cleanup mode of a namespace
    // PUT /challenge/v1/admin/namespaces/{namespace}/retention
    public class AdminRetentionUpdateRequest
    {
        // Required
        public ChallengeModels.ModelUpdateRetentionSettingsRequest Body { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? AllowNew { get; set; }

        public AdminRetentionUpdateRequest(ChallengeModels.ModelUpdateRetentionSettingsRequest body)
        {
            Body = body;
        }
    }


    // AdminRetentionResource — admin-scoped retention operations.
    public class AdminRetentionResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminRetentionResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Gets the retention settings of a namespace</summary>
        /// <remarks>
        /// <para>- Required permission: ADMIN:NAMESPACE:{namespace}:CHALLENGE:RETENTION [READ]</para>
        /// <para>Returns the effective retention settings of the namespace. source is default when the namespace has no stored settings (the service default cleanup mode applies) and stored otherwise.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Gets the retention settings of a namespace
        // GET /challenge/v1/admin/namespaces/{namespace}/retention
        public async Task<ChallengeModels.ModelRetentionSettingsResponse> GetAsync(
            AdminRetentionGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/challenge/v1/admin/namespaces/{namespace}/retention")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChallengeModels.ModelRetentionSettingsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Sets the retention cleanup mode of a namespace</summary>
        /// <remarks>
        /// <para>- Required permission: ADMIN:NAMESPACE:{namespace}:CHALLENGE:RETENTION [UPDATE]</para>
        /// <para>Sets cleanupMode (off, report or delete) of the namespace; readFilter follows the mode (off turns it off unless rows were already deleted, then it stays on and a warning is returned). Needs a user token and a valid RETENTION_RELEASE_DATE on the service.</para>
        /// <para>The namespace must have at least one challenge unless allowNew=true. If the settings changed between the read and the write the call fails with 409: read them again and retry.</para>
        /// <para>A change is effective on all pods within about 30 seconds; the cleanup job uses the setting from its next run.</para>
        /// <para>#### Request body:</para>
        /// <para>- cleanupMode: one of off, report, delete. No other field is accepted.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>allowNew: Allow creating settings for a namespace without any challenge</description></item>
        /// </list>
        /// </remarks>
        // Update — Sets the retention cleanup mode of a namespace
        // PUT /challenge/v1/admin/namespaces/{namespace}/retention
        public async Task<ChallengeModels.ModelRetentionSettingsResponse> UpdateAsync(
            AdminRetentionUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/challenge/v1/admin/namespaces/{namespace}/retention")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("allowNew", req.AllowNew?.ToString().ToLower())
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChallengeModels.ModelRetentionSettingsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}