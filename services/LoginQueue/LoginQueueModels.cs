// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace AccelByte.SDK.Services.LoginQueue.Models
{
    /// <summary>Login queue configuration values to create or replace for a namespace.</summary>
    public class ApimodelsConfigurationRequest
    {
        /// <summary>Whether the namespace enforces the login queue.</summary>
        [JsonProperty("enabled")]
        public bool Enabled { get; set; }
        /// <summary>Upper limit on concurrent logged-in users.</summary>
        [JsonProperty("maxConcurrency")]
        public int MaxConcurrency { get; set; }
        /// <summary>Upper limit on how many login attempts the queue can admit per second.</summary>
        [JsonProperty("maxLoginRate")]
        public int MaxLoginRate { get; set; }
        /// <summary>Lower limit on how many seconds the queue stays active once enabled.</summary>
        [JsonProperty("minActivationPeriodInSecond")]
        public int MinActivationPeriodInSecond { get; set; }
        /// <summary>Interval in seconds that clients should wait before polling the queue again.</summary>
        [JsonProperty("playerPollingTimeInSecond")]
        public int PlayerPollingTimeInSecond { get; set; }
        /// <summary>Grace period in seconds for a player to reconnect before losing queue progress.</summary>
        [JsonProperty("playerReconnectGracePeriodInSecond")]
        public int PlayerReconnectGracePeriodInSecond { get; set; }
        /// <summary>Grace period in seconds before the queue stops accepting a reconnecting ticket.</summary>
        [JsonProperty("queueReconnectGracePeriodInSecond")]
        public int QueueReconnectGracePeriodInSecond { get; set; }
        /// <summary>Percentage of capacity reserved as a safety margin when admitting new logins.</summary>
        [JsonProperty("safetyMarginPercentage")]
        public int SafetyMarginPercentage { get; set; }
    }

    /// <summary>Login queue configuration currently applied to a namespace.</summary>
    public class ApimodelsConfigurationResponse
    {
        /// <summary>Whether the namespace enforces the login queue.</summary>
        [JsonProperty("enabled")]
        public bool Enabled { get; set; }
        /// <summary>Upper limit on concurrent logged-in users.</summary>
        [JsonProperty("maxConcurrency")]
        public int MaxConcurrency { get; set; }
        /// <summary>Upper limit on how many login attempts the queue can admit per second.</summary>
        [JsonProperty("maxLoginRate")]
        public int MaxLoginRate { get; set; }
        /// <summary>Lower limit on how many seconds the queue stays active once enabled.</summary>
        [JsonProperty("minActivationPeriodInSecond")]
        public int MinActivationPeriodInSecond { get; set; }
        /// <summary>Namespace the login queue configuration belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Interval in seconds that clients should wait before polling the queue again.</summary>
        [JsonProperty("playerPollingTimeInSecond")]
        public int PlayerPollingTimeInSecond { get; set; }
        /// <summary>Grace period in seconds for a player to reconnect before losing queue progress.</summary>
        [JsonProperty("playerReconnectGracePeriodInSecond")]
        public int PlayerReconnectGracePeriodInSecond { get; set; }
        /// <summary>Grace period in seconds before the queue stops accepting a reconnecting ticket.</summary>
        [JsonProperty("queueReconnectGracePeriodInSecond")]
        public int QueueReconnectGracePeriodInSecond { get; set; }
        /// <summary>Percentage of capacity reserved as a safety margin when admitting new logins.</summary>
        [JsonProperty("safetyMarginPercentage")]
        public int SafetyMarginPercentage { get; set; }
    }

    /// <summary>Hypermedia link for a follow-up login queue action.</summary>
    public class ApimodelsLink
    {
        /// <summary>Action name that identifies what the linked operation does.</summary>
        [JsonProperty("action")]
        public string Action { get; set; }
        /// <summary>URI for the linked operation.</summary>
        [JsonProperty("href")]
        public string Href { get; set; }
    }

    /// <summary>Current login queue activity and capacity metrics for a namespace.</summary>
    public class ApimodelsQueueStatusResponse
    {
        /// <summary>Whether the login queue is currently active for the namespace.</summary>
        [JsonProperty("isActive")]
        public bool IsActive { get; set; }
        /// <summary>Number of users who are currently logged in.</summary>
        [JsonProperty("loggedUserCount")]
        public int LoggedUserCount { get; set; }
        /// <summary>Current login throughput in requests per second.</summary>
        [JsonProperty("loginRPS")]
        public int LoginRPS { get; set; }
        /// <summary>Namespace the queue status belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Number of users currently waiting in the login queue.</summary>
        [JsonProperty("queueCount")]
        public int QueueCount { get; set; }
        /// <summary>Number of distinct users rejected by the unsubscribed-studio login cap in the last 24 hours.</summary>
        [JsonProperty("rejectedLoginCount")]
        public int RejectedLoginCount { get; set; }
    }

    /// <summary>Current position and timing details for a refreshed login queue ticket.</summary>
    public class ApimodelsRefreshTicketResponse
    {
        [JsonProperty("cancel")]
        public ApimodelsLink Cancel { get; set; }
        /// <summary>Estimated number of seconds remaining before the player can log in.</summary>
        [JsonProperty("estimatedWaitingTimeInSeconds")]
        public int EstimatedWaitingTimeInSeconds { get; set; }
        /// <summary>Namespace the refreshed ticket belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Interval in seconds that the client should wait before polling again.</summary>
        [JsonProperty("playerPollingTimeInSeconds")]
        public int PlayerPollingTimeInSeconds { get; set; }
        /// <summary>Current position of the player in the login queue.</summary>
        [JsonProperty("position")]
        public int Position { get; set; }
        /// <summary>Unix timestamp after which the ticket no longer allows reconnection.</summary>
        [JsonProperty("reconnectExpiredAt")]
        public long ReconnectExpiredAt { get; set; }
    }

    /// <summary>Standard error details returned by login queue operations.</summary>
    public class ResponseError
    {
        /// <summary>Error attributes returned for the failure.</summary>
        [JsonProperty("attributes")]
        public Dictionary<string, string>? Attributes { get; set; }
        /// <summary>Numeric error code that identifies the failure type.</summary>
        [JsonProperty("errorCode")]
        public int ErrorCode { get; set; }
        /// <summary>Human-readable explanation of the error condition.</summary>
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
        /// <summary>General message describing the failed request.</summary>
        [JsonProperty("message")]
        public string Message { get; set; }
        /// <summary>Short name of the error category.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
    }

}