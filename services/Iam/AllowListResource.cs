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
using IamModels = AccelByte.SDK.Services.Iam.Models;

namespace AccelByte.SDK.Services.Iam
{





    // AdminAllowListGetRequest — Retrieves the login allowlist configuration
    // GET /iam/v3/admin/namespaces/{namespace}/loginAllowlist
    public class AdminAllowListGetRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminAllowListGetRequest()
        {
        }
    }

    // AdminAllowListUpdateRequest — Updates the login allowlist configuration
    // PUT /iam/v3/admin/namespaces/{namespace}/loginAllowlist
    public class AdminAllowListUpdateRequest
    {
        // Required
        public IamModels.ModelLoginAllowlistRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminAllowListUpdateRequest(IamModels.ModelLoginAllowlistRequest body)
        {
            Body = body;
        }
    }


    // AdminAllowListResource — admin-scoped allow-list operations.
    public class AdminAllowListResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminAllowListResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves the login allowlist configuration</summary>
        /// <remarks>
        /// <para>Returns the login allowlist configuration for the specified namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LOGINALLOWLIST [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves the login allowlist configuration
        // GET /iam/v3/admin/namespaces/{namespace}/loginAllowlist
        public async Task<IamModels.ModelLoginAllowlistResponse> GetAsync(
            AdminAllowListGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/loginAllowlist")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelLoginAllowlistResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the login allowlist configuration</summary>
        /// <remarks>
        /// <para>Updates the login allowlist configuration for the specified game namespace.</para>
        /// <para>roleIds: list of role IDs allowed to log in.</para>
        /// <para>Note: Only accepts game namespaces.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LOGINALLOWLIST [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates the login allowlist configuration
        // PUT /iam/v3/admin/namespaces/{namespace}/loginAllowlist
        public async Task UpdateAsync(
            AdminAllowListUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/loginAllowlist")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

    }
}