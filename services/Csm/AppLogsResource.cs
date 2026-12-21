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





    // AdminAppLogsGetLiveStreamRequest — Stream live logs from an extend app
    // GET /csm/v4/admin/namespaces/{namespace}/apps/{app}/logs
    public class AdminAppLogsGetLiveStreamRequest
    {
        // Required
        public string App { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? Follow { get; set; }
        public long? Pods { get; set; }
        public bool? Previous { get; set; }
        public long? SinceSeconds { get; set; }
        public long? TailLines { get; set; }

        public AdminAppLogsGetLiveStreamRequest(string app)
        {
            App = app;
        }
    }

    // AdminAppLogsStartExportRequest — Start an async historical log export
    // POST /csm/v4/admin/namespaces/{namespace}/apps/{app}/logs/export
    public class AdminAppLogsStartExportRequest
    {
        // Required
        public string App { get; }
        public CsmModels.ApimodelStartAppLogExportRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminAppLogsStartExportRequest(string app, CsmModels.ApimodelStartAppLogExportRequest body)
        {
            App = app;
            Body = body;
        }
    }

    // AdminAppLogsGetExportRequest — Get one historical log export
    // GET /csm/v4/admin/namespaces/{namespace}/apps/{app}/logs/export/{exportId}
    public class AdminAppLogsGetExportRequest
    {
        // Required
        public string App { get; }
        public string ExportId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminAppLogsGetExportRequest(string app, string exportId)
        {
            App = app;
            ExportId = exportId;
        }
    }

    // AdminAppLogsListExportsRequest — List historical log exports for an app
    // GET /csm/v4/admin/namespaces/{namespace}/apps/{app}/logs/exports
    public class AdminAppLogsListExportsRequest
    {
        // Required
        public string App { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminAppLogsListExportsRequest(string app)
        {
            App = app;
        }
    }


    // AdminAppLogsResource — admin-scoped app-logs operations.
    public class AdminAppLogsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminAppLogsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Stream live logs from an extend app</summary>
        /// <remarks>
        /// <para>Required permission : &amp;lt;code&amp;gt;ADMIN:NAMESPACE:{namespace}:EXTEND:APP [READ]&amp;lt;/code&amp;gt;</para>
        /// <para>Streams logs from the extend app pods over Server-Sent Events (SSE).</para>
        /// <para>By default only the &amp;lt;code&amp;gt;service&amp;lt;/code&amp;gt; container is streamed.</para>
        /// <para>Individual log lines larger than 256KiB are not streamed; that pod source</para>
        /// <para>ends with a pod-done error for the oversized line.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name. Expected format: (^[A-Za-z](?:[A-Za-z0-9\-]*[A-Za-z0-9])?$)</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>follow: Stream continuously</description></item>
        /// <item><description>pods: Number of newest running replicas to stream (default: 1; max from CSM_LOG_STREAM_MAX_PODS_PER_REQUEST; soft-capped to available Running pods)</description></item>
        /// <item><description>previous: Previously terminated containers</description></item>
        /// <item><description>sinceSeconds: Logs newer than N seconds</description></item>
        /// <item><description>tailLines: Lines per container before following</description></item>
        /// </list>
        /// </remarks>
        // GetLiveStream — Stream live logs from an extend app
        // GET /csm/v4/admin/namespaces/{namespace}/apps/{app}/logs
        public async Task GetLiveStreamAsync(
            AdminAppLogsGetLiveStreamRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/csm/v4/admin/namespaces/{namespace}/apps/{app}/logs")
                .WithPathParam("app", req.App)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("follow", req.Follow?.ToString().ToLower())
                .WithQueryParamOptional("pods", req.Pods?.ToString())
                .WithQueryParamOptional("previous", req.Previous?.ToString().ToLower())
                .WithQueryParamOptional("sinceSeconds", req.SinceSeconds?.ToString())
                .WithQueryParamOptional("tailLines", req.TailLines?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Start an async historical log export</summary>
        /// <remarks>
        /// <para>Required permission : &amp;lt;code&amp;gt;ADMIN:NAMESPACE:{namespace}:EXTEND:APP [CREATE]&amp;lt;/code&amp;gt;</para>
        /// <para>Starts an asynchronous export of the app&amp;#39;s logs for the requested</para>
        /// <para>time range. The response is immediate (202 Accepted) with an</para>
        /// <para>&amp;lt;code&amp;gt;exportId&amp;lt;/code&amp;gt; the caller polls via</para>
        /// <para>&amp;lt;code&amp;gt;GET /logs/export/{exportId}&amp;lt;/code&amp;gt;.</para>
        /// <para>The time range must be RFC3339 UTC with a trailing &amp;lt;code&amp;gt;Z&amp;lt;/code&amp;gt;,</para>
        /// <para>must satisfy &amp;lt;code&amp;gt;endTime &amp;amp;gt; startTime&amp;lt;/code&amp;gt;, cannot start in</para>
        /// <para>the future, and cannot exceed the configured max range (default</para>
        /// <para>7 days). An &amp;lt;code&amp;gt;endTime&amp;lt;/code&amp;gt; after now is clamped to now.</para>
        /// <para>Included lines are those whose &amp;lt;code&amp;gt;timeUnixNano&amp;lt;/code&amp;gt; is in</para>
        /// <para>the half-open interval &amp;lt;code&amp;gt;[startTime, endTime)&amp;lt;/code&amp;gt; from</para>
        /// <para>the app&amp;#39;s &amp;lt;code&amp;gt;service&amp;lt;/code&amp;gt; container only (same scope as</para>
        /// <para>live stream; sidecar and init containers are not exported).</para>
        /// <para>Glue &amp;lt;code&amp;gt;datehour&amp;lt;/code&amp;gt; is only a partition prune. Quotas:</para>
        /// <para>&amp;lt;ul&amp;gt;</para>
        /// <para>&amp;lt;li&amp;gt;Per-user quota per UTC day (default: 10)&amp;lt;/li&amp;gt;</para>
        /// <para>&amp;lt;li&amp;gt;Concurrent preparing exports per namespace (default: 3)&amp;lt;/li&amp;gt;</para>
        /// <para>&amp;lt;/ul&amp;gt;</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name. Expected format: (^[A-Za-z](?:[A-Za-z0-9\-]*[A-Za-z0-9])?$)</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // StartExport — Start an async historical log export
        // POST /csm/v4/admin/namespaces/{namespace}/apps/{app}/logs/export
        public async Task<CsmModels.ApimodelStartAppLogExportResponse> StartExportAsync(
            AdminAppLogsStartExportRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/csm/v4/admin/namespaces/{namespace}/apps/{app}/logs/export")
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

            return JsonConvert.DeserializeObject<CsmModels.ApimodelStartAppLogExportResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Get one historical log export</summary>
        /// <remarks>
        /// <para>Required permission : &amp;lt;code&amp;gt;ADMIN:NAMESPACE:{namespace}:EXTEND:APP [READ]&amp;lt;/code&amp;gt;</para>
        /// <para>Returns the current status of an export job. On &amp;lt;code&amp;gt;ready&amp;lt;/code&amp;gt;</para>
        /// <para>and within the retention window, the response includes a</para>
        /// <para>presigned &amp;lt;code&amp;gt;downloadUrl&amp;lt;/code&amp;gt;. On &amp;lt;code&amp;gt;failed&amp;lt;/code&amp;gt;, a</para>
        /// <para>short &amp;lt;code&amp;gt;message&amp;lt;/code&amp;gt; is included. There is no</para>
        /// <para>&amp;lt;code&amp;gt;expired&amp;lt;/code&amp;gt; status; compare &amp;lt;code&amp;gt;expiresAt&amp;lt;/code&amp;gt; to</para>
        /// <para>the current time. Poll until &amp;lt;code&amp;gt;status&amp;lt;/code&amp;gt; is</para>
        /// <para>&amp;lt;code&amp;gt;ready&amp;lt;/code&amp;gt; or &amp;lt;code&amp;gt;failed&amp;lt;/code&amp;gt;.</para>
        /// <para>&amp;lt;code&amp;gt;downloadUrl&amp;lt;/code&amp;gt; is short-lived (default 15 minutes) and is</para>
        /// <para>issued once. The first successful call sets &amp;lt;code&amp;gt;downloadedAt&amp;lt;/code&amp;gt;.</para>
        /// <para>Later calls omit &amp;lt;code&amp;gt;downloadUrl&amp;lt;/code&amp;gt;. &amp;lt;code&amp;gt;expiresAt&amp;lt;/code&amp;gt;</para>
        /// <para>is how long the export stays downloadable before that first call</para>
        /// <para>(default 24 hours from the POST), not the lifetime of the URL.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name. Expected format: (^[A-Za-z](?:[A-Za-z0-9\-]*[A-Za-z0-9])?$)</description></item>
        /// <item><description>exportId: Export job id returned by the POST endpoint</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetExport — Get one historical log export
        // GET /csm/v4/admin/namespaces/{namespace}/apps/{app}/logs/export/{exportId}
        public async Task<CsmModels.ApimodelGetAppLogExportResponse> GetExportAsync(
            AdminAppLogsGetExportRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/csm/v4/admin/namespaces/{namespace}/apps/{app}/logs/export/{exportId}")
                .WithPathParam("app", req.App)
                .WithPathParam("exportId", req.ExportId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelGetAppLogExportResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>List historical log exports for an app</summary>
        /// <remarks>
        /// <para>Required permission : &amp;lt;code&amp;gt;ADMIN:NAMESPACE:{namespace}:EXTEND:APP [READ]&amp;lt;/code&amp;gt;</para>
        /// <para>Returns one page of export jobs for the app, newest first.</para>
        /// <para>Default page size is 5 (&amp;lt;code&amp;gt;?limit=5&amp;amp;amp;offset=0&amp;lt;/code&amp;gt;);</para>
        /// <para>the hard cap is 20. The &amp;lt;code&amp;gt;paging&amp;lt;/code&amp;gt; object uses the</para>
        /// <para>same first/last/next/previous shape as other CSM lists.</para>
        /// <para>The response does not include a &amp;lt;code&amp;gt;downloadUrl&amp;lt;/code&amp;gt;.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name. Expected format: (^[A-Za-z](?:[A-Za-z0-9\-]*[A-Za-z0-9])?$)</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Page size. Default 5, max 20.</description></item>
        /// <item><description>offset: Number of rows to skip. Default 0.</description></item>
        /// </list>
        /// </remarks>
        // ListExports — List historical log exports for an app
        // GET /csm/v4/admin/namespaces/{namespace}/apps/{app}/logs/exports
        public async Task<CsmModels.ApimodelListAppLogExportResponse> ListExportsAsync(
            AdminAppLogsListExportsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/csm/v4/admin/namespaces/{namespace}/apps/{app}/logs/exports")
                .WithPathParam("app", req.App)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelListAppLogExportResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}