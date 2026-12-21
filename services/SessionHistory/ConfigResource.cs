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
using SessionHistoryModels = AccelByte.SDK.Services.SessionHistory.Models;

namespace AccelByte.SDK.Services.SessionHistory
{





    // AdminConfigGetEnvRequest — Get Runtime Environment Variable Configuration
    // GET /sessionhistory/v1/admin/config/env
    public class AdminConfigGetEnvRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminConfigGetEnvRequest()
        {
        }
    }

    // AdminConfigUpdateEnvRequest — Patch Update Runtime Environment Variable Configuration
    // PATCH /sessionhistory/v1/admin/config/env
    public class AdminConfigUpdateEnvRequest
    {
        // Required
        public SessionHistoryModels.EnvconfigConfiguration Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminConfigUpdateEnvRequest(SessionHistoryModels.EnvconfigConfiguration body)
        {
            Body = body;
        }
    }

    // AdminConfigGetLogRequest — Get Log Configuration
    // GET /sessionhistory/v1/admin/config/log
    public class AdminConfigGetLogRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminConfigGetLogRequest()
        {
        }
    }

    // AdminConfigUpdateLogRequest — Patch Update Log Configuration
    // PATCH /sessionhistory/v1/admin/config/log
    public class AdminConfigUpdateLogRequest
    {
        // Required
        public SessionHistoryModels.LogconfigConfiguration Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminConfigUpdateLogRequest(SessionHistoryModels.LogconfigConfiguration body)
        {
            Body = body;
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

        /// <summary>Get Runtime Environment Variable Configuration</summary>
        /// <remarks>
        /// <para>Get Runtime Environment Configuration.&amp;lt;br&amp;gt;</para>
        /// <para>Required permission: ADMIN:CONFIG:ENV [READ]</para>
        /// </remarks>
        // GetEnv — Get Runtime Environment Variable Configuration
        // GET /sessionhistory/v1/admin/config/env
        public async Task<SessionHistoryModels.EnvconfigConfiguration> GetEnvAsync(
            AdminConfigGetEnvRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/sessionhistory/v1/admin/config/env")
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionHistoryModels.EnvconfigConfiguration>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Patch Update Runtime Environment Variable Configuration</summary>
        /// <remarks>
        /// <para>Update Runtime Environment Variable Configuration.&amp;lt;br&amp;gt;</para>
        /// <para>Required permission: ADMIN:CONFIG:ENV [UPDATE]</para>
        /// </remarks>
        // UpdateEnv — Patch Update Runtime Environment Variable Configuration
        // PATCH /sessionhistory/v1/admin/config/env
        public async Task<SessionHistoryModels.EnvconfigConfiguration> UpdateEnvAsync(
            AdminConfigUpdateEnvRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/sessionhistory/v1/admin/config/env")
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionHistoryModels.EnvconfigConfiguration>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Get Log Configuration</summary>
        /// <remarks>
        /// <para>Get Log Configuration.&amp;lt;br&amp;gt;</para>
        /// <para>Required permission: ADMIN:CONFIG:LOG [READ]</para>
        /// </remarks>
        // GetLog — Get Log Configuration
        // GET /sessionhistory/v1/admin/config/log
        public async Task<SessionHistoryModels.LogconfigConfiguration> GetLogAsync(
            AdminConfigGetLogRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/sessionhistory/v1/admin/config/log")
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionHistoryModels.LogconfigConfiguration>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Patch Update Log Configuration</summary>
        /// <remarks>
        /// <para>Update Log Configuration.&amp;lt;br&amp;gt;</para>
        /// <para>Required permission: ADMIN:CONFIG:LOG [UPDATE]</para>
        /// </remarks>
        // UpdateLog — Patch Update Log Configuration
        // PATCH /sessionhistory/v1/admin/config/log
        public async Task<SessionHistoryModels.LogconfigConfiguration> UpdateLogAsync(
            AdminConfigUpdateLogRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/sessionhistory/v1/admin/config/log")
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionHistoryModels.LogconfigConfiguration>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}