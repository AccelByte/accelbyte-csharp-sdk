// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.
using System.Collections.Generic;

namespace AccelByte.SDK
{
    public class HttpRequest
    {
        public string Method { get; set; }
        public string URL { get; set; }
        public Dictionary<string, string> Headers { get; set; } = new Dictionary<string, string>();
        public byte[] Body { get; set; }
        /// <summary>Caller opted in to retrying a method not retried by default (PUT, DELETE, POST, PATCH). See <see cref="HttpRequestBuilder.WithRetryNonIdempotent"/>.</summary>
        public bool RetryNonIdempotent { get; set; }
        /// <summary>Per-request timeout (<see cref="HttpRequestBuilder.WithTimeout"/>). Applies to each attempt; null keeps the instance default (<c>http_timeout_secs</c>).</summary>
        public System.TimeSpan? Timeout { get; set; }
    }
}
