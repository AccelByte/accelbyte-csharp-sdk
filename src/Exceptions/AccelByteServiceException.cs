// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Text;

namespace AccelByte.SDK
{
    /// <summary>
    /// Thrown by services and wrappers when a call fails. It IS an <see cref="IErrorContext"/> (via
    /// <see cref="ErrorResponse"/>): <c>Kind</c>, <c>AgsCode</c>, <c>Message</c>, <c>Request</c>, <c>Response</c>
    /// and <c>Duration</c> are populated for HTTP failures. Legacy members (<see cref="StatusCode"/>,
    /// <see cref="ErrorCode"/>, <see cref="ErrorMessage"/>, <see cref="Body"/>) are unchanged.
    /// </summary>
    public class AccelByteServiceException : ErrorResponse
    {
        public int StatusCode    { get; }
        public int ErrorCode     { get; }
        public string ErrorMessage { get; }
        public byte[] Body       { get; }

        public AccelByteServiceException(HttpResponse resp)
            : base(ErrorResponse.FromResponse(resp.Request, resp, resp.Duration))
        {
            StatusCode = resp.StatusCode;
            Body       = resp.Body;
            AgsErrorEnvelope.TryParse(resp.Body, out _, out var envMessage, out var numeric);
            ErrorCode    = numeric;
            ErrorMessage = envMessage ?? "";
        }

        public AccelByteServiceException(string message)
            : this(message, ErrorKind.Unknown, null)
        {
        }

        /// <summary>Failure that did not come from an HTTP status (JWT validation, JWKS fetch, ...).</summary>
        public AccelByteServiceException(string message, ErrorKind kind, Exception cause = null,
            ErrorSource source = ErrorSource.Http)
            : base(new RequestInfo(), null, null, kind, null, message, cause, null, null, default, source)
        {
            StatusCode   = 0;
            ErrorCode    = 0;
            ErrorMessage = "";
            Body         = null;
        }

        /// <summary>Includes the raw response body, which <see cref="Exception.Message"/> no longer carries.</summary>
        public override string ToString()
        {
            var s = base.ToString();
            if (Body != null && Body.Length > 0)
                s += Environment.NewLine + "Response body: " + Encoding.UTF8.GetString(Body);
            return s;
        }
    }
}
