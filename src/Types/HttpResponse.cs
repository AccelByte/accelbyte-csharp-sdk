// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.
using System.Collections.Generic;

namespace AccelByte.SDK
{
    public class HttpResponse
    {
        public int StatusCode { get; set; }
        public Dictionary<string, List<string>> Headers { get; set; } = new Dictionary<string, List<string>>();
        public byte[] Body { get; set; }

        /// <summary>The request that produced this response (set by HttpRequestBuilder; null for synthetic/cached responses).</summary>
        public HttpRequest Request { get; set; }

        /// <summary>Round-trip time including retries (set by HttpRequestBuilder).</summary>
        public System.TimeSpan? Duration { get; set; }
    }
}
