// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.
using System;

namespace AccelByte.SDK
{
    /// <summary>
    /// A single game telemetry event. Pass to sdk.Telemetry().Send().
    ///
    /// EventName and Payload are required.
    /// EventNamespace auto-fills from sdk.Config.Namespace() if null.
    /// ClientTimestamp auto-fills to DateTime.UtcNow at Send() time if null.
    /// </summary>
    public class TelemetryEvent
    {
        /// <summary>Required. Event name. Allowed characters: A-Z a-z 0-9 _ . -</summary>
        public string EventName { get; }

        /// <summary>Required. Arbitrary JSON-serializable payload. Max 1 MB.</summary>
        public object Payload { get; }

        /// <summary>
        /// Optional. Defaults to sdk.Config.Namespace() at Send() time.
        /// Set explicitly to override for cross-namespace events.
        /// </summary>
        public string EventNamespace { get; set; }

        /// <summary>
        /// Optional. When the event occurred. Defaults to DateTime.UtcNow at Send() time.
        /// Override to attach a specific past timestamp.
        /// </summary>
        public DateTime? ClientTimestamp { get; set; }

        public TelemetryEvent(string eventName, object payload)
        {
            EventName = eventName;
            Payload   = payload;
        }
    }
}
