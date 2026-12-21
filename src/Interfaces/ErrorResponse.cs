// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace AccelByte.SDK
{
    /// <summary>
    /// Default immutable <see cref="IErrorContext"/> (Porting Guide 12). Also an <see cref="Exception"/>, so it can be
    /// thrown directly; <see cref="AccelByteServiceException"/> derives from it, which is how every failed service
    /// call carries its context. Use <see cref="ErrorContext.Of"/> to get a context from any caught exception.
    /// </summary>
    public class ErrorResponse : Exception, IErrorContext
    {
        private readonly string message;

        public RequestInfo  Request    { get; }
        public ResponseInfo Response   { get; }
        public TimeSpan?    Duration   { get; }
        public ErrorKind    Kind       { get; }
        /// <summary>AGS <c>errorCode</c> / <c>numericErrorCode</c> from the body as a string; "" when absent.</summary>
        public string       AgsCode    { get; }

        /// <summary>See <see cref="IErrorContext.IsRetryable"/>.</summary>
        public bool IsRetryable
        {
            get
            {
                var m = Request?.Method;
                bool safe = string.Equals(m, "GET", StringComparison.OrdinalIgnoreCase)
                         || string.Equals(m, "HEAD", StringComparison.OrdinalIgnoreCase)
                         || string.Equals(m, "OPTIONS", StringComparison.OrdinalIgnoreCase);
                if (!safe) return false;
                if (Kind == ErrorKind.Timeout || Kind == ErrorKind.NetworkUnreachable) return true;
                var s = Response?.Status ?? 0;
                return s == 500 || s == 502 || s == 503 || s == 504;
            }
        }
        public Exception    Cause      { get; }

        /// <summary>Hides <see cref="Exception.Source"/>: where the failure came from (Http, Auth, ...).</summary>
        public new ErrorSource Source  { get; }

        /// <summary>The AGS <c>errorMessage</c>, else <c>HTTP {status}</c>, else the underlying error text.</summary>
        public override string Message => message;

        public string      SdkVersion    { get; }
        public string      RequestId     { get; }
        public DateTime    Timestamp     { get; }
        public string      WsServiceName => null;
        public string      WsMessageType => null;
        public WsCloseCode? WsCloseCode  => null;

        public ErrorResponse(
            RequestInfo request,
            ResponseInfo response = null,
            TimeSpan? duration = null,
            ErrorKind kind = ErrorKind.Unknown,
            string agsCode = null,
            string message = "",
            Exception cause = null,
            string sdkVersion = null,
            string requestId = null,
            DateTime timestamp = default,
            ErrorSource source = ErrorSource.Http)
            : base(message, cause)
        {
            Request    = request ?? new RequestInfo();
            Response   = response;
            Duration   = duration;
            Kind       = kind;
            AgsCode    = agsCode ?? "";
            this.message = message ?? "";
            Cause      = cause;
            SdkVersion = sdkVersion ?? SdkVersionUtil.Version;
            RequestId  = requestId;
            Timestamp  = timestamp == default ? DateTime.UtcNow : timestamp;
            Source     = source;
        }

        /// <summary>Copy constructor for subclasses that add legacy members on top of a built context.</summary>
        protected ErrorResponse(ErrorResponse t)
            : this(t.Request, t.Response, t.Duration, t.Kind, t.AgsCode, t.message, t.Cause, t.SdkVersion, t.RequestId, t.Timestamp, t.Source)
        {
        }

        // ── Factories ─────────────────────────────────────────────────────────

        /// <summary>Context for an HTTP response with status &gt;= 400 (AGS envelope parsed for AgsCode / Message).</summary>
        public static ErrorResponse FromResponse(HttpRequest req, HttpResponse resp, TimeSpan? duration)
        {
            var ts = DateTime.UtcNow;
            AgsErrorEnvelope.TryParse(resp?.Body, out var code, out var envMessage, out _);
            var status = resp?.StatusCode ?? 0;
            return new ErrorResponse(
                ToRequestInfo(req, ts),
                resp == null ? null : ToResponseInfo(resp, ts),
                duration,
                ClassifyStatus(status),
                code,
                string.IsNullOrEmpty(envMessage) ? "HTTP " + status : envMessage,
                null,
                SdkVersionUtil.Version,
                ExtractHeader(resp, "X-Ab-TraceID"),
                ts);
        }

        /// <summary>
        /// Context for a transport failure. A <see cref="OperationCanceledException"/> is Cancelled when the caller's
        /// token fired (<paramref name="callerCancelled"/> true or unknown) and Timeout when it did not (HttpClient timeout).
        /// </summary>
        public static ErrorResponse FromException(HttpRequest req, Exception ex, TimeSpan? duration, bool? callerCancelled = null)
        {
            var ts = DateTime.UtcNow;
            return new ErrorResponse(
                ToRequestInfo(req, ts), null, duration,
                ClassifyException(ex, callerCancelled), null,
                ex?.Message ?? "", ex, SdkVersionUtil.Version, null, ts);
        }

        /// <summary>
        /// Context for a failure before any HTTP attempt (Porting Guide 12 "Preflight error kinds"):
        /// token fetch failed = AuthError, body serialization = ParseError, URL build = ConfigError.
        /// <paramref name="req"/> may be partial or null.
        /// </summary>
        public static ErrorResponse Preflight(ErrorKind kind, Exception cause, HttpRequest req = null, ErrorSource source = ErrorSource.Http)
        {
            var ts = DateTime.UtcNow;
            return new ErrorResponse(
                ToRequestInfo(req, ts), null, null, kind, null,
                cause?.Message ?? kind.ToString(), cause, SdkVersionUtil.Version, null, ts, source);
        }

        internal static ErrorKind ClassifyStatus(int status)
        {
            if (status == 401 || status == 403) return ErrorKind.AuthError;
            if (status == 429)                  return ErrorKind.RateLimited;
            if (status >= 400 && status < 500)  return ErrorKind.ClientError;
            if (status >= 500)                  return ErrorKind.ServerError;
            return ErrorKind.Unknown;
        }

        internal static ErrorKind ClassifyException(Exception ex, bool? callerCancelled = null)
        {
            if (ex is AggregateException agg && agg.InnerExceptions.Count == 1)
                return ClassifyException(agg.InnerExceptions[0], callerCancelled);
            if (ex is ConfigException || ex is UriFormatException) return ErrorKind.ConfigError;
            if (ex is TimeoutException)           return ErrorKind.Timeout;
            if (ex is OperationCanceledException)
            {
                // HttpClient reports its own timeout as TaskCanceledException while the caller's token is untouched.
                if (callerCancelled == false || ex.InnerException is TimeoutException) return ErrorKind.Timeout;
                return ErrorKind.Cancelled;
            }
            if (ex is JsonException)              return ErrorKind.ParseError;
            if (ex is HttpRequestException || ex is System.Net.Sockets.SocketException || ex is System.Net.WebSockets.WebSocketException)
                return ErrorKind.NetworkUnreachable;
            return ErrorKind.Unknown;
        }

        private static string ExtractHeader(HttpResponse resp, string name)
        {
            if (resp?.Headers == null) return null;
            foreach (var kv in resp.Headers)
                if (string.Equals(kv.Key, name, StringComparison.OrdinalIgnoreCase) && kv.Value?.Count > 0)
                    return kv.Value[0];
            return null;
        }

        private static RequestInfo ToRequestInfo(HttpRequest req, DateTime ts)
        {
            if (req == null) return new RequestInfo { Timestamp = ts };
            return new RequestInfo
            {
                Method    = req.Method,
                URL       = req.URL,
                Headers   = RedactCredentialHeaders(req.Headers),
                Body      = req.Body,
                Timestamp = ts,
            };
        }

        // The captured request travels in error objects, handlers and logs: never carry the real credential
        // (a Basic header is a reversible client_id:client_secret).
        private static Dictionary<string, string> RedactCredentialHeaders(Dictionary<string, string> headers)
        {
            var copy = new Dictionary<string, string>();
            if (headers == null) return copy;
            foreach (var kv in headers)
                copy[kv.Key] = string.Equals(kv.Key, "Authorization", StringComparison.OrdinalIgnoreCase) ? "***" : kv.Value;
            return copy;
        }

        private static ResponseInfo ToResponseInfo(HttpResponse resp, DateTime ts)
        {
            return new ResponseInfo
            {
                Status    = resp.StatusCode,
                Headers   = resp.Headers ?? new Dictionary<string, List<string>>(),
                Body      = resp.Body,
                Timestamp = ts,
            };
        }
    }

    /// <summary>The AGS error envelope <c>{ "errorCode": 20002, "errorMessage": "user not found" }</c>.</summary>
    internal static class AgsErrorEnvelope
    {
        /// <summary>
        /// True when the body is a JSON object carrying <c>errorCode</c> and/or <c>errorMessage</c>.
        /// <paramref name="code"/> is the string form of errorCode ("" when absent).
        /// </summary>
        internal static bool TryParse(byte[] body, out string code, out string message, out int numericCode)
        {
            code = ""; message = null; numericCode = 0;
            if (body == null || body.Length == 0) return false;
            try
            {
                var tok = JToken.Parse(Encoding.UTF8.GetString(body));
                if (!(tok is JObject o)) return false;
                var c = o["errorCode"];
                bool fromNumericField = false;
                if (c == null || c.Type == JTokenType.Null) { c = o["numericErrorCode"]; fromNumericField = true; }
                var m = o["errorMessage"];
                bool hasCode = c != null && c.Type != JTokenType.Null;
                bool hasMsg  = m != null && m.Type == JTokenType.String;
                if (!hasCode && !hasMsg) return false;
                if (hasCode)
                {
                    code = c.Type == JTokenType.String ? (string)c : c.ToString(Formatting.None);
                    if (!fromNumericField) int.TryParse(code, out numericCode);
                }
                if (hasMsg) message = (string)m;
                return true;
            }
            catch (JsonException) { return false; }
        }
    }
}
