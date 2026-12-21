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





    // AdminPlatformSessionsRegisterBoxRequest — Registers or updates an Xbox session for a user
    // PUT /platform/admin/namespaces/{namespace}/users/{userId}/session/xbl
    public class AdminPlatformSessionsRegisterBoxRequest
    {
        // Required
        public string UserId { get; }
        public PlatformModels.XblUserSessionRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPlatformSessionsRegisterBoxRequest(string userId, PlatformModels.XblUserSessionRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }


    // AdminPlatformSessionsResource — admin-scoped platform-sessions operations.
    public class AdminPlatformSessionsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminPlatformSessionsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Registers or updates an Xbox session for a user</summary>
        /// <remarks>
        /// <para>Registers or updates a session on Xbox.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:INTEGRATION[UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // RegisterBox — Registers or updates an Xbox session for a user
        // PUT /platform/admin/namespaces/{namespace}/users/{userId}/session/xbl
        public async Task<Dictionary<string, object>> RegisterBoxAsync(
            AdminPlatformSessionsRegisterBoxRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/session/xbl")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<Dictionary<string, object>>(Encoding.UTF8.GetString(resp.Body));
        }

    }
}