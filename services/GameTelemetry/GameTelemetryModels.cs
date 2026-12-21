// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace AccelByte.SDK.Services.GameTelemetry.Models
{
    /// <summary>Standard error response returned when an operation fails.</summary>
    public class BaseErrorResponse
    {
        /// <summary>Numeric error code identifying the failure reason.</summary>
        [JsonProperty("errorCode")]
        public long ErrorCode { get; set; }
        /// <summary>Human-readable message describing the failure.</summary>
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
    }

    /// <summary>A single telemetry event recorded under a game namespace.</summary>
    public class GetNamespaceEventResponse
    {
        /// <summary>Unique identifier for the event.</summary>
        [JsonProperty("EventId")]
        public string EventId { get; set; }
        /// <summary>Name of the telemetry event, such as player_level_up or match_started.</summary>
        [JsonProperty("EventName")]
        public string EventName { get; set; }
        /// <summary>Namespace of the game that produced the event.</summary>
        [JsonProperty("EventNamespace")]
        public string EventNamespace { get; set; }
        /// <summary>Timestamp marking when the event occurred. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("EventTimestamp")]
        public string EventTimestamp { get; set; }
        /// <summary>Identifier for the flight or session that produced this event.</summary>
        [JsonProperty("FlightId")]
        public string? FlightId { get; set; }
        /// <summary>Arbitrary JSON object containing the event-specific data.</summary>
        [JsonProperty("Payload")]
        public Dictionary<string, object>? Payload { get; set; }
        /// <summary>AccelByte user ID of the player who generated the event.</summary>
        [JsonProperty("UserId")]
        public string? UserId { get; set; }
        /// <summary>Namespace the user belongs to.</summary>
        [JsonProperty("UserNamespace")]
        public string? UserNamespace { get; set; }
    }

    /// <summary>Error response returned when request validation fails.</summary>
    public class HTTPValidationError
    {
        /// <summary>List of individual validation errors describing which fields failed and why.</summary>
        [JsonProperty("detail")]
        public List<ValidationError>? Detail { get; set; }
    }

    /// <summary>Paginated list response wrapping a collection of string values.</summary>
    public class ListBaseResponseStr
    {
        /// <summary>List of string items returned in this response.</summary>
        [JsonProperty("data")]
        public List<string> Data { get; set; }
    }

    /// <summary>Paginated response containing a page of telemetry events and cursor links.</summary>
    public class PagedResponseGetNamespaceEventResponse
    {
        /// <summary>Telemetry events on the current page.</summary>
        [JsonProperty("data")]
        public List<GetNamespaceEventResponse> Data { get; set; }
        [JsonProperty("paging")]
        public Paging Paging { get; set; }
    }

    /// <summary>Cursor links for navigating paginated results.</summary>
    public class Paging
    {
        /// <summary>URL to the next page of results. Empty when there are no further pages.</summary>
        [JsonProperty("next")]
        public string? Next { get; set; }
        /// <summary>URL to the previous page of results. Empty when on the first page.</summary>
        [JsonProperty("previous")]
        public string? Previous { get; set; }
    }

    /// <summary>Total Steam playtime for a player in a specific game.</summary>
    public class PlayTimeResponse
    {
        /// <summary>Total time the player has spent in the game, in minutes.</summary>
        [JsonProperty("total_playtime")]
        public double TotalPlaytime { get; set; }
    }

    /// <summary>A telemetry event submitted by a game client to the streaming pipeline.</summary>
    public class TelemetryBody
    {
        /// <summary>Timestamp recorded by the client SDK when the event occurred. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("ClientTimestamp")]
        public string? ClientTimestamp { get; set; }
        /// <summary>The device the player was using when the event occurred.</summary>
        [JsonProperty("DeviceType")]
        public string? DeviceType { get; set; }
        /// <summary>Deprecated. The server generates its own `EventID` and stores it in the data lake, ignoring any value supplied here.</summary>
        [JsonProperty("EventId")]
        public string? EventId { get; set; }
        /// <summary>Name of the event. Allowed characters: Aa-Zz0-9_.-</summary>
        [JsonProperty("EventName")]
        public string EventName { get; set; }
        /// <summary>Namespace of the relevant game in domain name format. Allowed characters: Aa-Zz0-9_.-</summary>
        [JsonProperty("EventNamespace")]
        public string EventNamespace { get; set; }
        /// <summary>Deprecated. The server generates its own `EventTimestamp` and stores it in the data lake, ignoring any value supplied here. To attach a specific timestamp, use `ClientTimestamp` or add a timestamp subfield to `Payload` instead.</summary>
        [JsonProperty("EventTimestamp")]
        public string? EventTimestamp { get; set; }
        /// <summary>Arbitrary JSON object containing event-specific data. Size limit: 1 MB.</summary>
        [JsonProperty("Payload")]
        public Dictionary<string, object> Payload { get; set; }
    }

    /// <summary>A single field-level validation error describing what failed and where.</summary>
    public class ValidationError
    {
        /// <summary>Path to the field that failed validation, represented as an ordered list of path segments.</summary>
        [JsonProperty("loc")]
        public List<string> Loc { get; set; }
        /// <summary>Human-readable message describing the validation failure.</summary>
        [JsonProperty("msg")]
        public string Msg { get; set; }
        /// <summary>Machine-readable error type identifier for the validation failure.</summary>
        [JsonProperty("type")]
        public string Type { get; set; }
    }

}