// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Collections.Generic;

namespace AccelByte.SDK
{
    /// <summary>
    /// Pre-send and post-send hooks (Core Requirements, HTTP client: raw request/response mutation for advanced
    /// consumers). They run on every HTTP attempt: a pre-send hook sees the final request (mandatory headers and
    /// token applied) and may change any part of it; a post-send hook sees the request and may replace the
    /// response. A hook that throws is skipped. Hooks run in registration order.
    /// </summary>
    public sealed class HttpHooks
    {
        private readonly object gate = new object();
        private readonly List<Action<HttpRequest>> pre = new List<Action<HttpRequest>>();
        private readonly List<Func<HttpRequest, HttpResponse, HttpResponse>> post = new List<Func<HttpRequest, HttpResponse, HttpResponse>>();

        public HttpHooks AddPreSend(Action<HttpRequest> hook)
        {
            if (hook == null) throw new ArgumentNullException(nameof(hook));
            lock (gate) pre.Add(hook);
            return this;
        }

        /// <summary>The hook returns the response to use (the same one, or a replacement); null keeps the original.</summary>
        public HttpHooks AddPostSend(Func<HttpRequest, HttpResponse, HttpResponse> hook)
        {
            if (hook == null) throw new ArgumentNullException(nameof(hook));
            lock (gate) post.Add(hook);
            return this;
        }

        internal void RunPreSend(HttpRequest req)
        {
            Action<HttpRequest>[] hooks;
            lock (gate) hooks = pre.ToArray();
            foreach (var hook in hooks)
            {
                try { hook(req); }
                catch { /* a faulty hook must not break the request */ }
            }
        }

        internal HttpResponse RunPostSend(HttpRequest req, HttpResponse resp)
        {
            Func<HttpRequest, HttpResponse, HttpResponse>[] hooks;
            lock (gate) hooks = post.ToArray();
            foreach (var hook in hooks)
            {
                try { resp = hook(req, resp) ?? resp; }
                catch { /* see above */ }
            }
            return resp;
        }
    }
}
