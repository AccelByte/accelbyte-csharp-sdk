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
using GameTelemetryModels = AccelByte.SDK.Services.GameTelemetry.Models;

namespace AccelByte.SDK.Services.GameTelemetry
{




    // EventsSaveRequest — Saves telemetry events to the streaming pipeline
    // POST /game-telemetry/v1/protected/events
    public class EventsSaveRequest
    {
        // Required
        public List<GameTelemetryModels.TelemetryBody> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public EventsSaveRequest(List<GameTelemetryModels.TelemetryBody> body)
        {
            Body = body;
        }
    }


    // EventsResource — public-scoped events operations.
    public class EventsResource
    {
        private readonly IAccelByteInstance _sdk;

        public EventsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Saves telemetry events to the streaming pipeline</summary>
        /// <remarks>
        /// <para>Sends one or more telemetry events to the streaming pipeline. Each request may include a single event or a batch.</para>
        /// <para>Format of each event:</para>
        /// <para>- **EventNamespace (required)**: Namespace of the relevant game in domain name format. Allowed characters: Aa-Zz0-9_.-</para>
        /// <para>- **EventName (required)**: Name of the event. Allowed characters: Aa-Zz0-9_.-</para>
        /// <para>- **Payload (required)**: Arbitrary JSON object attached to the event. Maximum size: 1 MB.</para>
        /// <para>- **ClientTimestamp (optional)**: Timestamp recorded by the client SDK.</para>
        /// <para>- **DeviceType (optional)**: Device type of the submitting user..</para>
        /// </remarks>
        // Save — Saves telemetry events to the streaming pipeline
        // POST /game-telemetry/v1/protected/events
        public async Task SaveAsync(
            EventsSaveRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/game-telemetry/v1/protected/events")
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

    // AdminEventsSearchRequest — Retrieves telemetry events for a namespace
    // GET /game-telemetry/v1/admin/namespaces/{namespace}/events
    public class AdminEventsSearchRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string DeviceType { get; set; }
        public DateTime? EndTime { get; set; }
        public string EventId { get; set; }
        public string EventName { get; set; }
        public string EventPayload { get; set; }
        public string FlightId { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public DateTime? StartTime { get; set; }
        public string UserId { get; set; }

        public AdminEventsSearchRequest()
        {
        }
    }


    // AdminEventsResource — admin-scoped events operations.
    public class AdminEventsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminEventsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves telemetry events for a namespace</summary>
        /// <remarks>
        /// <para>Retrieves the paginated list of telemetry events recorded under the specified namespace. Results sort by event timestamp and support offset/limit pagination.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:TELEMETRY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>deviceType: Game telemetry DeviceType.</description></item>
        /// <item><description>endTime: End of the time window to query. Defaults to the current UTC time.</description></item>
        /// <item><description>eventId: Game telemetry EventId.</description></item>
        /// <item><description>eventName: Game telemetry EventName.</description></item>
        /// <item><description>eventPayload: Event data field to filter by. Format: [object].[field]:[keyword], for example player.username:tom*.</description></item>
        /// <item><description>flightId: Game telemetry FlightId.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>startTime: Start of the time window to query. Defaults to one day before the current UTC time.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Search — Retrieves telemetry events for a namespace
        // GET /game-telemetry/v1/admin/namespaces/{namespace}/events
        public async Task<GameTelemetryModels.PagedResponseGetNamespaceEventResponse> SearchAsync(
            AdminEventsSearchRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/game-telemetry/v1/admin/namespaces/{namespace}/events")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("deviceType", req.DeviceType)
                .WithQueryParamOptional("endTime", req.EndTime?.ToString())
                .WithQueryParamOptional("eventId", req.EventId)
                .WithQueryParamOptional("eventName", req.EventName)
                .WithQueryParamOptional("eventPayload", req.EventPayload)
                .WithQueryParamOptional("flightId", req.FlightId)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("startTime", req.StartTime?.ToString())
                .WithQueryParamOptional("userId", req.UserId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GameTelemetryModels.PagedResponseGetNamespaceEventResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}