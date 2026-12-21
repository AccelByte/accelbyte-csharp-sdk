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
using AchievementModels = AccelByte.SDK.Services.Achievement.Models;

namespace AccelByte.SDK.Services.Achievement
{





    // AdminPlatformAchievementsBulkCreatePlaystationEventRequest — Creates PSN UDS events
    // POST /achievement/v1/admin/namespaces/{namespace}/platforms/psn/bulk
    public class AdminPlatformAchievementsBulkCreatePlaystationEventRequest
    {
        // Required
        public AchievementModels.ModelsBulkCreatePSNEvents Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPlatformAchievementsBulkCreatePlaystationEventRequest(AchievementModels.ModelsBulkCreatePSNEvents body)
        {
            Body = body;
        }
    }


    // AdminPlatformAchievementsResource — admin-scoped platform-achievements operations.
    public class AdminPlatformAchievementsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminPlatformAchievementsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Creates PSN UDS events</summary>
        /// <remarks>
        /// <para>Creates PSN UDS events for the namespace. Players must sign in to IAM with a PlayStation token before AccelByte processes these events.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ACHIEVEMENT:PLATFORM [CREATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkCreatePlaystationEvent — Creates PSN UDS events
        // POST /achievement/v1/admin/namespaces/{namespace}/platforms/psn/bulk
        public async Task<AchievementModels.ModelsBulkCreatePSNEventResponse> BulkCreatePlaystationEventAsync(
            AdminPlatformAchievementsBulkCreatePlaystationEventRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/achievement/v1/admin/namespaces/{namespace}/platforms/psn/bulk")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AchievementModels.ModelsBulkCreatePSNEventResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}