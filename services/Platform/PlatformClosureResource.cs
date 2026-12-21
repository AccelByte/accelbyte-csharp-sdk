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
using PlatformModels = AccelByte.SDK.Services.Platform.Models;

namespace AccelByte.SDK.Services.Platform
{





    // AdminPlatformClosureGetUserHistoryRequest — Retrieves platform account closure history for a user
    // GET /platform/admin/namespaces/{namespace}/users/{userId}/platform/closure/history
    public class AdminPlatformClosureGetUserHistoryRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPlatformClosureGetUserHistoryRequest(string userId)
        {
            UserId = userId;
        }
    }


    // AdminPlatformClosureResource — admin-scoped platform-closure operations.
    public class AdminPlatformClosureResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminPlatformClosureResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves platform account closure history for a user</summary>
        /// <remarks>
        /// <para>Get user platform account closure history.&amp;lt;br&amp;gt;</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:INTEGRATION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GetUserHistory — Retrieves platform account closure history for a user
        // GET /platform/admin/namespaces/{namespace}/users/{userId}/platform/closure/history
        public async Task<List<PlatformModels.PlatformAccountClosureHistoryInfo>> GetUserHistoryAsync(
            AdminPlatformClosureGetUserHistoryRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/platform/closure/history")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.PlatformAccountClosureHistoryInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}