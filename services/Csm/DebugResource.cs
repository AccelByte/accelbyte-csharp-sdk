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





    // AdminDebugGetRequest — Get debug info for an extend app
    // GET /csm/v4/admin/namespaces/{namespace}/apps/{app}/debuginfo
    public class AdminDebugGetRequest
    {
        // Required
        public string App { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminDebugGetRequest(string app)
        {
            App = app;
        }
    }

    // AdminDebugUpdateRequest — Enable or disable remote debug mode for an extend app
    // PUT /csm/v4/admin/namespaces/{namespace}/apps/{app}/debugmode
    public class AdminDebugUpdateRequest
    {
        // Required
        public string App { get; }
        public CsmModels.ApimodelUpdateDebugModeRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminDebugUpdateRequest(string app, CsmModels.ApimodelUpdateDebugModeRequest body)
        {
            App = app;
            Body = body;
        }
    }


    // AdminDebugResource — admin-scoped debug operations.
    public class AdminDebugResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminDebugResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Get debug info for an extend app</summary>
        /// <remarks>
        /// <para>Required permission : &amp;lt;code&amp;gt;ADMIN:NAMESPACE:{namespace}:EXTEND:APP [READ]&amp;lt;/code&amp;gt;</para>
        /// <para>Returns the list of debug-ready pods and exposed services for the given extend app.</para>
        /// <para>A pod is included only when it is in &amp;lt;code&amp;gt;Running&amp;lt;/code&amp;gt; phase and has an</para>
        /// <para>&amp;lt;code&amp;gt;extend-proxy-sidecar&amp;lt;/code&amp;gt; container.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name. Expected format: (^[A-Za-z](?:[A-Za-z0-9\-]*[A-Za-z0-9])?$)</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Get debug info for an extend app
        // GET /csm/v4/admin/namespaces/{namespace}/apps/{app}/debuginfo
        public async Task<CsmModels.ApimodelAppDebugInfoResponse> GetAsync(
            AdminDebugGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/csm/v4/admin/namespaces/{namespace}/apps/{app}/debuginfo")
                .WithPathParam("app", req.App)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelAppDebugInfoResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Enable or disable remote debug mode for an extend app</summary>
        /// <remarks>
        /// <para>Required permission : &amp;lt;code&amp;gt;ADMIN:NAMESPACE:{namespace}:EXTEND:APP [UPDATE]&amp;lt;/code&amp;gt;</para>
        /// <para>Enable or disable the remote debug sidecar container for the specified extend app.</para>
        /// <para>When enabled and the app is in &amp;lt;code&amp;gt;deployment-running&amp;lt;/code&amp;gt; status, a new deployment will be</para>
        /// <para>triggered automatically to apply the debug container configuration.</para>
        /// <para>This operation is rejected with &amp;lt;code&amp;gt;409 Conflict&amp;lt;/code&amp;gt; if the app is currently in a</para>
        /// <para>transitional state (app-creating, app-removing, app-stopping).</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name. Expected format: (^[A-Za-z](?:[A-Za-z0-9\-]*[A-Za-z0-9])?$)</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Enable or disable remote debug mode for an extend app
        // PUT /csm/v4/admin/namespaces/{namespace}/apps/{app}/debugmode
        public async Task<CsmModels.ApimodelAppItem> UpdateAsync(
            AdminDebugUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/csm/v4/admin/namespaces/{namespace}/apps/{app}/debugmode")
                .WithPathParam("app", req.App)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelAppItem>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}