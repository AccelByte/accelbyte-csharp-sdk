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





    // AdminAppsGetReleaseInfoRequest — Gets the Latest Release Version info of this App
    // GET /csm/v1/admin/namespaces/{namespace}/apps/{app}/release
    public class AdminAppsGetReleaseInfoRequest
    {
        // Required
        public string App { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminAppsGetReleaseInfoRequest(string app)
        {
            App = app;
        }
    }

    // AdminAppsGetStatusProgressV4Request — Get in-progress long-running operation steps for the extend app (stepper)
    // GET /csm/v4/admin/namespaces/{namespace}/apps/{app}/status-progress
    public class AdminAppsGetStatusProgressV4Request
    {
        // Required
        public string App { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminAppsGetStatusProgressV4Request(string app)
        {
            App = app;
        }
    }

    // AdminAppsListRequest — Get list of extend apps on a given game namespace (v5)
    // POST /csm/v5/admin/namespaces/{namespace}/apps
    public class AdminAppsListRequest
    {
        // Required
        public CsmModels.ApimodelListAppsV5Request Body { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminAppsListRequest(CsmModels.ApimodelListAppsV5Request body)
        {
            Body = body;
        }
    }

    // AdminAppsGetRequest — Get extend app by name (v5)
    // GET /csm/v5/admin/namespaces/{namespace}/apps/{app}
    public class AdminAppsGetRequest
    {
        // Required
        public string App { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminAppsGetRequest(string app)
        {
            App = app;
        }
    }

    // AdminAppsCreateRequest — Create new extend app (v5)
    // POST /csm/v5/admin/namespaces/{namespace}/apps/{app}
    public class AdminAppsCreateRequest
    {
        // Required
        public string App { get; }
        public CsmModels.ApimodelCreateAppV5Request Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminAppsCreateRequest(string app, CsmModels.ApimodelCreateAppV5Request body)
        {
            App = app;
            Body = body;
        }
    }

    // AdminAppsDeleteRequest — Delete an extend app and all of its resources (v5)
    // DELETE /csm/v5/admin/namespaces/{namespace}/apps/{app}
    public class AdminAppsDeleteRequest
    {
        // Required
        public string App { get; }

        // Optional
        public string Namespace { get; set; }
        public string Forced { get; set; }

        public AdminAppsDeleteRequest(string app)
        {
            App = app;
        }
    }

    // AdminAppsUpdateRequest — Update extend app (v5)
    // PATCH /csm/v5/admin/namespaces/{namespace}/apps/{app}
    public class AdminAppsUpdateRequest
    {
        // Required
        public string App { get; }
        public CsmModels.ApimodelUpdateAppV5Request Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminAppsUpdateRequest(string app, CsmModels.ApimodelUpdateAppV5Request body)
        {
            App = app;
            Body = body;
        }
    }

    // AdminAppsApplyRequest — Declaratively create or update an extend app from a spec (v5)
    // POST /csm/v5/admin/namespaces/{namespace}/apps/{app}/apply
    public class AdminAppsApplyRequest
    {
        // Required
        public string App { get; }
        public CsmModels.ApimodelApplyAppConfigV5Request Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminAppsApplyRequest(string app, CsmModels.ApimodelApplyAppConfigV5Request body)
        {
            App = app;
            Body = body;
        }
    }

    // AdminAppsUpdateResourceRequest — Update extend app resources (v5)
    // PATCH /csm/v5/admin/namespaces/{namespace}/apps/{app}/resources
    public class AdminAppsUpdateResourceRequest
    {
        // Required
        public string App { get; }
        public CsmModels.ApimodelUpdateAppResourcesV5Request Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminAppsUpdateResourceRequest(string app, CsmModels.ApimodelUpdateAppResourcesV5Request body)
        {
            App = app;
            Body = body;
        }
    }

    // AdminAppsRequestResourceLimitIncreaseRequest — Request an extend app replica-limit increase (v5)
    // POST /csm/v5/admin/namespaces/{namespace}/apps/{app}/resources/form
    public class AdminAppsRequestResourceLimitIncreaseRequest
    {
        // Required
        public string App { get; }
        public CsmModels.ApimodelIncreaseLimitFormV5Request Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminAppsRequestResourceLimitIncreaseRequest(string app, CsmModels.ApimodelIncreaseLimitFormV5Request body)
        {
            App = app;
            Body = body;
        }
    }

    // AdminAppsGetResourceRecommendationRequest — Get a CPU/memory sizing recommendation for an extend app (v5)
    // GET /csm/v5/admin/namespaces/{namespace}/apps/{app}/resources/recommendation
    public class AdminAppsGetResourceRecommendationRequest
    {
        // Required
        public string App { get; }

        // Optional
        public string Namespace { get; set; }
        public string TargetHpaCpuPct { get; set; }

        public AdminAppsGetResourceRecommendationRequest(string app)
        {
            App = app;
        }
    }

    // AdminAppsStartRequest — Start an extend app from its latest deployment (v5)
    // PUT /csm/v5/admin/namespaces/{namespace}/apps/{app}/start
    public class AdminAppsStartRequest
    {
        // Required
        public string App { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminAppsStartRequest(string app)
        {
            App = app;
        }
    }

    // AdminAppsGetStatusProgressRequest — Get in-progress long-running operation steps for the extend app (stepper)
    // GET /csm/v5/admin/namespaces/{namespace}/apps/{app}/status-progress
    public class AdminAppsGetStatusProgressRequest
    {
        // Required
        public string App { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminAppsGetStatusProgressRequest(string app)
        {
            App = app;
        }
    }

    // AdminAppsStopRequest — Stop a running extend app (v5)
    // PUT /csm/v5/admin/namespaces/{namespace}/apps/{app}/stop
    public class AdminAppsStopRequest
    {
        // Required
        public string App { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminAppsStopRequest(string app)
        {
            App = app;
        }
    }


    // AdminAppsResource — admin-scoped apps operations.
    public class AdminAppsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminAppsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Gets the Latest Release Version info of this App</summary>
        /// <remarks>
        /// <para>Required permission : `ADMIN:NAMESPACE:{namespace}:EXTEND:APP [READ]`</para>
        /// <para>Gets the Latest Release Version info of this App</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetReleaseInfo — Gets the Latest Release Version info of this App
        // GET /csm/v1/admin/namespaces/{namespace}/apps/{app}/release
        public async Task<CsmModels.GeneratedGetAppReleaseV1Response> GetReleaseInfoAsync(
            AdminAppsGetReleaseInfoRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/csm/v1/admin/namespaces/{namespace}/apps/{app}/release")
                .WithPathParam("app", req.App)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.GeneratedGetAppReleaseV1Response>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Get in-progress long-running operation steps for the extend app (stepper)</summary>
        /// <remarks>
        /// <para>Returns step rows for the current or last tracked operation.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:EXTEND:APP [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use GetStatusProgressAsync() instead. This is API v4, an older version kept for compatibility.")]
        // GetStatusProgressV4 — Get in-progress long-running operation steps for the extend app (stepper)
        // GET /csm/v4/admin/namespaces/{namespace}/apps/{app}/status-progress
        public async Task<CsmModels.ApimodelGetAppStatusProgressResponse> GetStatusProgressV4Async(
            AdminAppsGetStatusProgressV4Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/csm/v4/admin/namespaces/{namespace}/apps/{app}/status-progress")
                .WithPathParam("app", req.App)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelGetAppStatusProgressResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Get list of extend apps on a given game namespace (v5)</summary>
        /// <remarks>
        /// <para>Required permission : &amp;lt;code&amp;gt;ADMIN:NAMESPACE:{namespace}:EXTEND:APP [READ]&amp;lt;/code&amp;gt;</para>
        /// <para>Available scenario:</para>
        /// <para>- scenario 1: &amp;lt;code&amp;gt;function-override&amp;lt;/code&amp;gt;</para>
        /// <para>- scenario 2: &amp;lt;code&amp;gt;service-extension&amp;lt;/code&amp;gt;</para>
        /// <para>- scenario 3: &amp;lt;code&amp;gt;event-handler&amp;lt;/code&amp;gt;</para>
        /// <para>Available app status:</para>
        /// <para>- &amp;lt;code&amp;gt;app-creating&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;app-creation-failed&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;app-creation-timeout&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;app-undeployed&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;deployment-in-progress&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;deployment-failed&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;deployment-timeout&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;deployment-running&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;deployment-down&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;app-stopping&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;app-stop-failed&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;app-stop-timeout&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;app-stopped&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;app-removing&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;app-removed&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;app-remove-timeout&amp;lt;/code&amp;gt;</para>
        /// <para>Put empty object {} for no filter</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Limit</description></item>
        /// <item><description>offset: Offset</description></item>
        /// </list>
        /// </remarks>
        // List — Get list of extend apps on a given game namespace (v5)
        // POST /csm/v5/admin/namespaces/{namespace}/apps
        public async Task<CsmModels.ApimodelListAppsV5Response> ListAsync(
            AdminAppsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/csm/v5/admin/namespaces/{namespace}/apps")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelListAppsV5Response>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Get extend app by name (v5)</summary>
        /// <remarks>
        /// <para>Required permission : &amp;lt;code&amp;gt;ADMIN:NAMESPACE:{namespace}:EXTEND:APP [READ]&amp;lt;/code&amp;gt;</para>
        /// <para>Get extend app by name</para>
        /// <para>Available scenario:</para>
        /// <para>- scenario 3: &amp;lt;code&amp;gt;event-handler&amp;lt;/code&amp;gt;</para>
        /// <para>- scenario 1: &amp;lt;code&amp;gt;function-override&amp;lt;/code&amp;gt;</para>
        /// <para>- scenario 2: &amp;lt;code&amp;gt;service-extension&amp;lt;/code&amp;gt;</para>
        /// <para>Available app status:</para>
        /// <para>- &amp;lt;code&amp;gt;app-creating&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;app-creation-failed&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;app-creation-timeout&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;app-undeployed&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;deployment-in-progress&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;deployment-failed&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;deployment-timeout&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;deployment-running&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;deployment-down&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;app-stopping&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;app-stop-failed&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;app-stop-timeout&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;app-stopped&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;app-removing&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;app-removed&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;app-remove-timeout&amp;lt;/code&amp;gt;</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Get extend app by name (v5)
        // GET /csm/v5/admin/namespaces/{namespace}/apps/{app}
        public async Task<CsmModels.ApimodelAppItem> GetAsync(
            AdminAppsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/csm/v5/admin/namespaces/{namespace}/apps/{app}")
                .WithPathParam("app", req.App)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelAppItem>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Create new extend app (v5)</summary>
        /// <remarks>
        /// <para>Required permission : &amp;lt;code&amp;gt;ADMIN:NAMESPACE:{namespace}:EXTEND:APP [CREATE]&amp;lt;/code&amp;gt;</para>
        /// <para>Create new extend app with name provided by {app} path parameter and specified scenario type</para>
        /// <para>Available scenario:</para>
        /// <para>- scenario 1: &amp;lt;code&amp;gt;function-override&amp;lt;/code&amp;gt;</para>
        /// <para>- scenario 2: &amp;lt;code&amp;gt;service-extension&amp;lt;/code&amp;gt;</para>
        /// <para>- scenario 3: &amp;lt;code&amp;gt;event-handler&amp;lt;/code&amp;gt;</para>
        /// <para>Available app status:</para>
        /// <para>- &amp;lt;code&amp;gt;app-creating&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;app-creation-failed&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;app-creation-timeout&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;app-undeployed&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;deployment-in-progress&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;deployment-failed&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;deployment-timeout&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;deployment-running&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;deployment-down&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;app-stopping&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;app-stop-failed&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;app-stop-timeout&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;app-stopped&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;app-removing&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;app-removed&amp;lt;/code&amp;gt;</para>
        /// <para>- &amp;lt;code&amp;gt;app-remove-timeout&amp;lt;/code&amp;gt;</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name. Expected format: (^[A-Za-z](?:[A-Za-z0-9\-]*[A-Za-z0-9])?$)</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Create new extend app (v5)
        // POST /csm/v5/admin/namespaces/{namespace}/apps/{app}
        public async Task<CsmModels.ApimodelAppItem> CreateAsync(
            AdminAppsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/csm/v5/admin/namespaces/{namespace}/apps/{app}")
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

        /// <summary>Delete an extend app and all of its resources (v5)</summary>
        /// <remarks>
        /// <para>Required permission : &amp;lt;code&amp;gt;ADMIN:NAMESPACE:{namespace}:EXTEND:APP [DELETE]&amp;lt;/code&amp;gt;</para>
        /// <para>Removes the app&amp;#39;s deployments, helm releases, stored manifests,</para>
        /// <para>secrets, ECR repository, configuration (DB + SSM), and — when the</para>
        /// <para>last app of a game namespace or studio is removed — the namespace</para>
        /// <para>and provisioner infrastructure. The cascade runs asynchronously;</para>
        /// <para>the app row transitions app-removing and is deleted on completion</para>
        /// <para>(app-remove-timeout after 1 hour).</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>forced: Force deletion (true|false) — bypasses the status guard only</description></item>
        /// </list>
        /// </remarks>
        // Delete — Delete an extend app and all of its resources (v5)
        // DELETE /csm/v5/admin/namespaces/{namespace}/apps/{app}
        public async Task DeleteAsync(
            AdminAppsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/csm/v5/admin/namespaces/{namespace}/apps/{app}")
                .WithPathParam("app", req.App)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("forced", req.Forced)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Update extend app (v5)</summary>
        /// <remarks>
        /// <para>Required permission : &amp;lt;code&amp;gt;ADMIN:NAMESPACE:{namespace}:EXTEND:APP [UPDATE]&amp;lt;/code&amp;gt;</para>
        /// <para>Updates the app description. The enableDebugMode field is accepted</para>
        /// <para>for compatibility but ignored — use the debug-mode endpoint instead.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Update extend app (v5)
        // PATCH /csm/v5/admin/namespaces/{namespace}/apps/{app}
        public async Task<CsmModels.ApimodelAppItem> UpdateAsync(
            AdminAppsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/csm/v5/admin/namespaces/{namespace}/apps/{app}")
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

        /// <summary>Declaratively create or update an extend app from a spec (v5)</summary>
        /// <remarks>
        /// <para>Required permission : &amp;lt;code&amp;gt;ADMIN:NAMESPACE:{namespace}:EXTEND:APP []&amp;lt;/code&amp;gt;</para>
        /// <para>Idempotent endpoint that creates or updates an Extend app from a declarative spec.</para>
        /// <para>Uses three-way merge semantics (kubectl apply) for variables, secrets, and permissions.</para>
        /// <para>Note: preferred_k8s_namespace is only used on the initial create call; it is ignored on subsequent apply calls.</para>
        /// <para>On the first apply after creation the deletion phase is skipped (no prior apply state recorded).</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name. Expected format: (^[A-Za-z](?:[A-Za-z0-9\-]*[A-Za-z0-9])?$)</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Apply — Declaratively create or update an extend app from a spec (v5)
        // POST /csm/v5/admin/namespaces/{namespace}/apps/{app}/apply
        public async Task<CsmModels.ApimodelAppItem> ApplyAsync(
            AdminAppsApplyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/csm/v5/admin/namespaces/{namespace}/apps/{app}/apply")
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

        /// <summary>Update extend app resources (v5)</summary>
        /// <remarks>
        /// <para>Required permission : &amp;lt;code&amp;gt;ADMIN:NAMESPACE:{namespace}:EXTEND:APP [UPDATE]&amp;lt;/code&amp;gt;</para>
        /// <para>Updates the app&amp;#39;s requested cpu/memory/replica/autoscaling values</para>
        /// <para>and VM sharing configuration. When the app is currently running, a</para>
        /// <para>redeploy is triggered automatically to apply the new values.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateResource — Update extend app resources (v5)
        // PATCH /csm/v5/admin/namespaces/{namespace}/apps/{app}/resources
        public async Task<CsmModels.ApimodelAppItem> UpdateResourceAsync(
            AdminAppsUpdateResourceRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/csm/v5/admin/namespaces/{namespace}/apps/{app}/resources")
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

        /// <summary>Request an extend app replica-limit increase (v5)</summary>
        /// <remarks>
        /// <para>Required permission : &amp;lt;code&amp;gt;ADMIN:NAMESPACE:{namespace}:EXTEND:APP [UPDATE]&amp;lt;/code&amp;gt;</para>
        /// <para>Sends an email to the ops team with the app details and requested</para>
        /// <para>replica limit. Response is 204 No Content on success; the request</para>
        /// <para>is best-effort — no DB record is created.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // RequestResourceLimitIncrease — Request an extend app replica-limit increase (v5)
        // POST /csm/v5/admin/namespaces/{namespace}/apps/{app}/resources/form
        public async Task RequestResourceLimitIncreaseAsync(
            AdminAppsRequestResourceLimitIncreaseRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/csm/v5/admin/namespaces/{namespace}/apps/{app}/resources/form")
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

            
        }

        /// <summary>Get a CPU/memory sizing recommendation for an extend app (v5)</summary>
        /// <remarks>
        /// <para>Required permission : &amp;lt;code&amp;gt;ADMIN:NAMESPACE:{namespace}:EXTEND:APP [READ]&amp;lt;/code&amp;gt;</para>
        /// <para>Returns a deterministic, Prometheus/Mimir-backed CPU/memory sizing</para>
        /// <para>recommendation: current values, observed usage, the recommendation</para>
        /// <para>itself, confidence/reasoning/warnings, and a single-app cost</para>
        /// <para>impact estimate. Sparse or unmatched usage data never fails the</para>
        /// <para>request — it lowers Confidence to Low and adds a warning instead.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>target_hpa_cpu_pct: Override the app's deployed HPA target CPU utilization percent (10-500) for the CPU formula</description></item>
        /// </list>
        /// </remarks>
        // GetResourceRecommendation — Get a CPU/memory sizing recommendation for an extend app (v5)
        // GET /csm/v5/admin/namespaces/{namespace}/apps/{app}/resources/recommendation
        public async Task<CsmModels.ApimodelAppResourceRecommendationV5Response> GetResourceRecommendationAsync(
            AdminAppsGetResourceRecommendationRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/csm/v5/admin/namespaces/{namespace}/apps/{app}/resources/recommendation")
                .WithPathParam("app", req.App)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("target_hpa_cpu_pct", req.TargetHpaCpuPct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelAppResourceRecommendationV5Response>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Start an extend app from its latest deployment (v5)</summary>
        /// <remarks>
        /// <para>Required permission : &amp;lt;code&amp;gt;ADMIN:NAMESPACE:{namespace}:EXTEND:APP [UPDATE]&amp;lt;/code&amp;gt;</para>
        /// <para>Re-applies the helm release of the app&amp;#39;s latest deployment (no</para>
        /// <para>re-render — configuration changes require a redeploy) and</para>
        /// <para>transitions to deployment-in-progress; the async workflow completes</para>
        /// <para>the start (deployment-running) or times out after 1 hour. Apps in</para>
        /// <para>creating/stopping/removing states cannot be started (400).</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Start — Start an extend app from its latest deployment (v5)
        // PUT /csm/v5/admin/namespaces/{namespace}/apps/{app}/start
        public async Task StartAsync(
            AdminAppsStartRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/csm/v5/admin/namespaces/{namespace}/apps/{app}/start")
                .WithPathParam("app", req.App)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Get in-progress long-running operation steps for the extend app (stepper)</summary>
        /// <remarks>
        /// <para>Returns step rows for the current or last tracked operation.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:EXTEND:APP [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetStatusProgress — Get in-progress long-running operation steps for the extend app (stepper)
        // GET /csm/v5/admin/namespaces/{namespace}/apps/{app}/status-progress
        public async Task<CsmModels.ApimodelGetAppStatusProgressResponse> GetStatusProgressAsync(
            AdminAppsGetStatusProgressRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/csm/v5/admin/namespaces/{namespace}/apps/{app}/status-progress")
                .WithPathParam("app", req.App)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelGetAppStatusProgressResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Stop a running extend app (v5)</summary>
        /// <remarks>
        /// <para>Required permission : &amp;lt;code&amp;gt;ADMIN:NAMESPACE:{namespace}:EXTEND:APP [UPDATE]&amp;lt;/code&amp;gt;</para>
        /// <para>Uninstalls the helm release of the app&amp;#39;s latest deployment and</para>
        /// <para>transitions the app to app-stopping; the async workflow completes</para>
        /// <para>the stop (app-stopped) or times out after 1 hour (app-stop-timeout).</para>
        /// <para>Apps must be in deployment-running, deployment-down, or</para>
        /// <para>deployment-in-progress state (400 otherwise).</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Stop — Stop a running extend app (v5)
        // PUT /csm/v5/admin/namespaces/{namespace}/apps/{app}/stop
        public async Task StopAsync(
            AdminAppsStopRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/csm/v5/admin/namespaces/{namespace}/apps/{app}/stop")
                .WithPathParam("app", req.App)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

    }
}