// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Collections.Generic;

namespace AccelByte.SDK
{
    public class RequestInfo
    {
        public string URL { get; set; }
        public string Method { get; set; }
        public Dictionary<string, string> Headers { get; set; } = new Dictionary<string, string>();
        public byte[] Body { get; set; }
        public DateTime Timestamp { get; set; }
    }

    public class ResponseInfo
    {
        public int Status { get; set; }
        public Dictionary<string, List<string>> Headers { get; set; } = new Dictionary<string, List<string>>();
        public byte[] Body { get; set; }
        public DateTime Timestamp { get; set; }
    }

    public interface IErrorContext
    {
        // ── Always present ────────────────────────────────────────────────────
        ErrorSource Source     { get; }  // Http | WebSocket | Scheduler | Auth
        ErrorKind   Kind       { get; }
        string      Message    { get; }
        Exception   Cause      { get; }  // null for HTTP status failures
        string      SdkVersion { get; }  // e.g. "1.2.3"
        string      RequestId  { get; }  // X-Ab-TraceID from response; null if unavailable
        DateTime    Timestamp  { get; }  // UTC time the error was recorded
        TimeSpan?   Duration   { get; }  // request round-trip; null for WS errors

        // ── HTTP-specific (null for non-HTTP errors) ──────────────────────────
        RequestInfo  Request  { get; }
        ResponseInfo Response { get; }
        string       AgsCode  { get; }  // AGS errorCode / numericErrorCode from response body as a string; "" if absent

        // ── Retry hint ────────────────────────────────────────────────────────
        /// <summary>
        /// True only for GET/HEAD/OPTIONS requests that failed with Timeout, NetworkUnreachable or HTTP 500/502/503/504.
        /// A hint mirroring the default retry policy (ignores a per-request opt-in).
        /// </summary>
        bool         IsRetryable { get; }

        // ── WS-specific (null for non-WS errors) ──────────────────────────────
        string       WsServiceName { get; }  // "lobby", "chat", "dshub"
        string       WsMessageType { get; }  // wire message type that failed; null if N/A
        WsCloseCode? WsCloseCode   { get; }  // close code if connection was closed; null if N/A
    }
}
