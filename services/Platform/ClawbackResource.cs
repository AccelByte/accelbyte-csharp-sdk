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





    // AdminClawbackGetHistoryRequest — Queries IAP clawback history
    // GET /platform/admin/namespaces/{namespace}/iap/clawback/histories
    public class AdminClawbackGetHistoryRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string EndTime { get; set; }
        public string EventType { get; set; }
        public string ExternalOrderId { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public string StartTime { get; set; }
        public string Status { get; set; }
        public string UserId { get; set; }

        public AdminClawbackGetHistoryRequest()
        {
        }
    }

    // AdminClawbackMockPlaystationEventRequest — Simulates a PlayStation clawback event for testing
    // POST /platform/admin/namespaces/{namespace}/iap/clawback/playstation/mock
    public class AdminClawbackMockPlaystationEventRequest
    {
        // Required
        public PlatformModels.StreamEvent Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminClawbackMockPlaystationEventRequest(PlatformModels.StreamEvent body)
        {
            Body = body;
        }
    }

    // AdminClawbackMockXboxEventRequest — Simulates an Xbox clawback event for testing
    // POST /platform/admin/namespaces/{namespace}/iap/clawback/xbl/mock
    public class AdminClawbackMockXboxEventRequest
    {
        // Required
        public PlatformModels.XblClawbackEvent Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminClawbackMockXboxEventRequest(PlatformModels.XblClawbackEvent body)
        {
            Body = body;
        }
    }


    // AdminClawbackResource — admin-scoped clawback operations.
    public class AdminClawbackResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminClawbackResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Queries IAP clawback history</summary>
        /// <remarks>
        /// <para>Query clawback history. Other detail info: Returns: paginated clawback history</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:IAP:CLAWBACK[READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>endTime: End time is exclusive, using ISO 8601 format e.g. yyyy-MM-dd'T'HH:mm:ssZZ</description></item>
        /// <item><description>eventType: IAP event type to filter clawback history by.</description></item>
        /// <item><description>externalOrderId: Third party order id</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>startTime: Start time is inclusive, using ISO 8601 format e.g. yyyy-MM-dd'T'HH:mm:ssZZ</description></item>
        /// <item><description>status: Clawback status to filter results by.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GetHistory — Queries IAP clawback history
        // GET /platform/admin/namespaces/{namespace}/iap/clawback/histories
        public async Task<PlatformModels.IAPClawbackPagingSlicedResult> GetHistoryAsync(
            AdminClawbackGetHistoryRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/clawback/histories")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("endTime", req.EndTime)
                .WithQueryParamOptional("eventType", req.EventType)
                .WithQueryParamOptional("externalOrderId", req.ExternalOrderId)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("startTime", req.StartTime)
                .WithQueryParamOptional("status", req.Status)
                .WithQueryParamOptional("userId", req.UserId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.IAPClawbackPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Simulates a PlayStation clawback event for testing</summary>
        /// <remarks>
        /// <para>Mock Sync PlayStation Clawback event..</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:IAP:CLAWBACK[CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // MockPlaystationEvent — Simulates a PlayStation clawback event for testing
        // POST /platform/admin/namespaces/{namespace}/iap/clawback/playstation/mock
        public async Task<PlatformModels.ClawbackInfo> MockPlaystationEventAsync(
            AdminClawbackMockPlaystationEventRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/clawback/playstation/mock")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.ClawbackInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Simulates an Xbox clawback event for testing</summary>
        /// <remarks>
        /// <para>Mock Sync XBox Clawback event.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:IAP:CLAWBACK[CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // MockXboxEvent — Simulates an Xbox clawback event for testing
        // POST /platform/admin/namespaces/{namespace}/iap/clawback/xbl/mock
        public async Task<PlatformModels.ClawbackInfo> MockXboxEventAsync(
            AdminClawbackMockXboxEventRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/clawback/xbl/mock")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.ClawbackInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}