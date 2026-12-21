// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Threading;
using System.Threading.Tasks;

namespace AccelByte.SDK
{
    /// <summary>
    /// Decorator around any IHttpClient that routes errors to IErrorHandler after retry exhaustion.
    /// HttpRequestBuilder calls FireNetworkError / FireServerError — the handler receives a
    /// structured IErrorContext and may suppress the default SDK log by returning true.
    /// Legacy OnNetworkError / OnServerError events are preserved for backward compatibility.
    /// </summary>
    public class EventFiringHttpClient : IHttpClient
    {
        private readonly IHttpClient   _inner;
        private readonly IDebugger     _debugger;
        private readonly IErrorHandler _handler;

        public EventFiringHttpClient(IHttpClient inner, IDebugger debugger = null, IErrorHandler handler = null)
        {
            _inner    = inner ?? throw new ArgumentNullException(nameof(inner));
            _debugger = debugger;
            _handler  = handler;
        }

        // Legacy event surface — preserved for backward compatibility.
        // Events fire for network errors (always) and server errors (5xx only).
        public event Action<HttpRequest, Exception>    OnNetworkError;
        public event Action<HttpRequest, HttpResponse> OnServerError;

        /// <summary>
        /// Called after network-level failure. Fires legacy event, then routes to IErrorHandler.
        /// Returns true if the handler suppresses default SDK logging.
        /// </summary>
        internal bool FireNetworkError(HttpRequest req, Exception ex, TimeSpan duration, bool? callerCancelled = null)
        {
            OnNetworkError?.Invoke(req, ex);
            var ctx      = HttpErrorContext.ForNetworkError(req, ex, duration, callerCancelled);
            bool suppress = _handler?.OnError(ctx) ?? false;
            if (!suppress)
                _debugger?.Error($"[HTTP] Network error {req.Method} {LogRedactor.RedactUrl(req.URL)} — {LogRedactor.RedactText(ex.Message)}");
            return suppress;
        }

        /// <summary>
        /// Called after a server error response (4xx or 5xx).
        /// Legacy OnServerError event fires only for 5xx (backward compat).
        /// IErrorHandler receives all 4xx and 5xx.
        /// </summary>
        internal bool FireServerError(HttpRequest req, HttpResponse resp, TimeSpan duration)
        {
            // Legacy event: 5xx only (preserves existing behavior)
            if (resp.StatusCode >= 500)
                OnServerError?.Invoke(req, resp);

            // IErrorHandler: 4xx and 5xx
            var ctx      = HttpErrorContext.ForServerError(req, resp, duration);
            bool suppress = _handler?.OnError(ctx) ?? false;
            if (!suppress)
                _debugger?.Error($"[HTTP] Server error {resp.StatusCode} {req.Method} {LogRedactor.RedactUrl(req.URL)}");
            return suppress;
        }

        /// <summary>
        /// Routes a failure that happened before any HTTP attempt (token fetch, URL or body build) to the
        /// IErrorHandler. Legacy events do not fire: no request went out.
        /// </summary>
        internal bool FirePreflightError(IErrorContext ctx)
        {
            bool suppress = _handler?.OnError(ctx) ?? false;
            if (!suppress)
                _debugger?.Error($"[HTTP] Preflight {ctx.Kind} {ctx.Request?.Method} — {LogRedactor.RedactText(ctx.Message)}");
            return suppress;
        }

        // Legacy no-duration overloads — kept so callers compiled against old signatures still work.
        internal void FireNetworkError(HttpRequest req, Exception ex)
            => FireNetworkError(req, ex, TimeSpan.Zero);

        internal void FireServerError(HttpRequest req, HttpResponse resp)
            => FireServerError(req, resp, TimeSpan.Zero);

        public Task<HttpResponse> SendAsync(HttpRequest req, CancellationToken ct)
            => _inner.SendAsync(req, ct);
    }
}
