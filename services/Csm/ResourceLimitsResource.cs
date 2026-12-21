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
using CsmModels = AccelByte.SDK.Services.Csm.Models;

namespace AccelByte.SDK.Services.Csm
{





    // AdminResourceLimitsListRequest — Get Extend App configurable limits (v5)
    // GET /csm/v5/admin/namespaces/{namespace}/resources/limits
    public class AdminResourceLimitsListRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminResourceLimitsListRequest()
        {
        }
    }


    // AdminResourceLimitsResource — admin-scoped resource-limits operations.
    public class AdminResourceLimitsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminResourceLimitsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Get Extend App configurable limits (v5)</summary>
        /// <remarks>
        /// <para>Returns the Extend App configurable limits used by the AB Portal for</para>
        /// <para>pre-create validation (replica limit, cpu/memory limits, autoscaling</para>
        /// <para>bounds, max notification subscribers). No permission required — auth</para>
        /// <para>is valid token + valid audience + validated studio only.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // List — Get Extend App configurable limits (v5)
        // GET /csm/v5/admin/namespaces/{namespace}/resources/limits
        public async Task<CsmModels.ApimodelCSMAppLimitsV5Response> ListAsync(
            AdminResourceLimitsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/csm/v5/admin/namespaces/{namespace}/resources/limits")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelCSMAppLimitsV5Response>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}