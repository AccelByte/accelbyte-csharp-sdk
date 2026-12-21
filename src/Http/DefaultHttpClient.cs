// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SysHttpClient = System.Net.Http.HttpClient;
using SysHttpContent = System.Net.Http.ByteArrayContent;
using SysHttpMethod = System.Net.Http.HttpMethod;
using SysHttpRequest = System.Net.Http.HttpRequestMessage;

namespace AccelByte.SDK
{
    /// <summary>
    /// The HTTP transport. Every attempt is limited by ONE rule: <c>request.Timeout</c> (set by
    /// <c>WithTimeout</c>) or, when that is null, the instance timeout (<c>http_timeout_secs</c>). The limit is
    /// enforced by a linked CancellationTokenSource, never by <c>HttpClient.Timeout</c>, so it applies to each attempt.
    /// </summary>
    public class DefaultHttpClient : IHttpClient
    {
        // The one System.Net.Http.HttpClient used for every attempt. Its own Timeout is infinite for an SDK-created
        // client; for an injected client it is whatever the caller set (see the injected constructor).
        private readonly SysHttpClient client;
        // Instance default per attempt (http_timeout_secs), used when a request has no WithTimeout.
        private readonly System.TimeSpan instanceTimeout;

        public DefaultHttpClient() : this(System.TimeSpan.Zero, System.TimeSpan.Zero)
        {
        }

        /// <summary>Per-request total timeout (Settings-Spec <c>http_timeout_secs</c>); zero or less keeps the framework default.</summary>
        public DefaultHttpClient(System.TimeSpan timeout)
            : this(timeout, System.TimeSpan.Zero)
        {
        }
        /// <summary>Total timeout plus connect timeout (<c>http_connect_timeout_secs</c>); the connect timeout applies on net8.0 only.</summary>
        public DefaultHttpClient(System.TimeSpan timeout, System.TimeSpan connectTimeout)
            : this(CreateHandler(connectTimeout), timeout)
        {
        }

        internal DefaultHttpClient(HttpMessageHandler handler, System.TimeSpan timeout)
            : this(new SysHttpClient(handler) { Timeout = System.Threading.Timeout.InfiniteTimeSpan }, EffectiveTimeout(timeout))
        {
        }

        // Framework default for "no timeout configured": 100 s, the value an un-configured HttpClient has.
        private static readonly System.TimeSpan FrameworkDefaultTimeout = System.TimeSpan.FromSeconds(100);

        // Zero or less: the framework default.
        private static System.TimeSpan EffectiveTimeout(System.TimeSpan timeout)
            => timeout > System.TimeSpan.Zero ? timeout : FrameworkDefaultTimeout;

        private static HttpMessageHandler CreateHandler(System.TimeSpan connectTimeout)
        {
#if NET5_0_OR_GREATER
            return connectTimeout > System.TimeSpan.Zero
                ? new SocketsHttpHandler { ConnectTimeout = connectTimeout }
                : new SocketsHttpHandler();
#else
            return new HttpClientHandler();
#endif
        }

        /// <summary>
        /// Wraps a caller's client. The client is not modified. Limits per attempt: <c>WithTimeout</c> when set;
        /// otherwise the client's own <c>Timeout</c> when it is finite, or 100 s (the .NET default) when it is
        /// infinite. This overload receives no SDK settings: to apply <c>http_timeout_secs</c> pass it to
        /// <see cref="DefaultHttpClient(SysHttpClient, System.TimeSpan, IDebugger)"/>.
        /// <para>
        /// A finite <c>Timeout</c> on the client is enforced inside the client, so it caps <c>http_timeout_secs</c>
        /// and <c>WithTimeout</c> too. One Warn is logged at construction in that case. To let the SDK settings
        /// control timeouts, set <c>Timeout = Timeout.InfiniteTimeSpan</c> on the client before passing it in.
        /// </para>
        /// </summary>
        /// <param name="client">The caller's client.</param>
        /// <param name="debugger">Logger for the construction Warn; null uses a <see cref="ConsoleDebugger"/>.</param>
        public DefaultHttpClient(SysHttpClient client, IDebugger debugger = null)
            : this(client, InjectedInstanceTimeout(client, null, debugger))
        {
        }

        /// <summary>
        /// Wraps a caller's client and gives it the instance default timeout explicitly (for example
        /// <c>TimeSpan.FromSeconds(settings.HttpTimeoutSecs)</c>): the limit of every attempt that has no
        /// <c>WithTimeout</c>. The client is not modified. A finite <c>Timeout</c> on the client still caps it
        /// (one Warn is logged), so set <c>Timeout = Timeout.InfiniteTimeSpan</c> on the client for this value to apply.
        /// </summary>
        /// <param name="client">The caller's client.</param>
        /// <param name="timeout">Instance default timeout per attempt; zero or less means the .NET default of 100 s.</param>
        /// <param name="debugger">Logger for the construction Warn; null uses a <see cref="ConsoleDebugger"/>.</param>
        public DefaultHttpClient(SysHttpClient client, System.TimeSpan timeout, IDebugger debugger = null)
            : this(client, InjectedInstanceTimeout(client, timeout, debugger))
        {
        }

        private DefaultHttpClient(SysHttpClient client, System.TimeSpan instanceTimeout)
        {
            this.client = client;
            this.instanceTimeout = instanceTimeout;
        }

        private static System.TimeSpan InjectedInstanceTimeout(SysHttpClient client, System.TimeSpan? configured, IDebugger debugger)
        {
            var own = client.Timeout;
            if (own == System.Threading.Timeout.InfiniteTimeSpan)
                return EffectiveTimeout(configured ?? System.TimeSpan.Zero);
            (debugger ?? new ConsoleDebugger()).Warn(
                "[HTTP] Injected HttpClient has its own Timeout of "
                + own.TotalSeconds.ToString(System.Globalization.CultureInfo.InvariantCulture)
                + " s: it caps http_timeout_secs and WithTimeout. Set Timeout = Timeout.InfiniteTimeSpan on it to let the SDK settings control timeouts.");
            return own;
        }

        // Events are fired by HttpRequestBuilder after retry exhaustion, not per-send.
        // Backing fields here satisfy the interface; subscribe via HttpClient.OnNetworkError etc.
#pragma warning disable 67
        public event Action<HttpRequest, Exception> OnNetworkError;
        public event Action<HttpRequest, HttpResponse> OnServerError;
#pragma warning restore 67

        // Headers that belong on HttpContent.Headers, not HttpRequestMessage.Headers.
        // System.Net.Http enforces this split; adding them to the wrong collection is silently ignored.
        private static readonly System.Collections.Generic.HashSet<string> ContentHeaders =
            new System.Collections.Generic.HashSet<string>(System.StringComparer.OrdinalIgnoreCase)
            {
                "Content-Type", "Content-Length", "Content-Encoding", "Content-Language",
                "Content-Location", "Content-MD5", "Content-Range", "Content-Disposition", "Expires", "Last-Modified"
            };

        // One attempt under its limit (request.Timeout ?? instanceTimeout). The linked token fires only for this attempt,
        // so every retry gets the full limit again. An elapsed limit surfaces like HttpClient.Timeout does (TaskCanceledException
        // with a TimeoutException inner), so ErrorResponse maps it to ErrorKind.Timeout. A caller cancel is rethrown unchanged.
        private async Task<System.Net.Http.HttpResponseMessage> SendWithAttemptTimeoutAsync(SysHttpRequest sysReq, System.TimeSpan limit, CancellationToken ct)
        {
            using (var attempt = CancellationTokenSource.CreateLinkedTokenSource(ct))
            {
                attempt.CancelAfter(limit);
                try
                {
                    return await client.SendAsync(sysReq, attempt.Token).ConfigureAwait(false);
                }
                catch (OperationCanceledException) when (!ct.IsCancellationRequested && attempt.IsCancellationRequested)
                {
                    var msg = "The request was canceled due to the configured timeout of " + limit.TotalSeconds + " seconds elapsing.";
                    throw new TaskCanceledException(msg, new TimeoutException(msg));
                }
            }
        }

        public async Task<HttpResponse> SendAsync(HttpRequest req, CancellationToken ct)
        {
            var method = new SysHttpMethod(req.Method);
            var sysReq = new SysHttpRequest(method, req.URL);

            if (req.Body != null && req.Body.Length > 0)
                sysReq.Content = new SysHttpContent(req.Body);

            foreach (var kv in req.Headers)
            {
                if (ContentHeaders.Contains(kv.Key))
                {
                    if (sysReq.Content != null)
                        sysReq.Content.Headers.TryAddWithoutValidation(kv.Key, kv.Value);
                }
                else
                {
                    sysReq.Headers.TryAddWithoutValidation(kv.Key, kv.Value);
                }
            }

            var sysResp = await SendWithAttemptTimeoutAsync(sysReq, req.Timeout ?? instanceTimeout, ct).ConfigureAwait(false);
            var body = await sysResp.Content.ReadAsByteArrayAsync().ConfigureAwait(false);

            var headers = new Dictionary<string, List<string>>();
            foreach (var h in sysResp.Headers)
                headers[h.Key] = new List<string>(h.Value);
            foreach (var h in sysResp.Content.Headers)
                headers[h.Key] = new List<string>(h.Value);

            return new HttpResponse
            {
                StatusCode = (int)sysResp.StatusCode,
                Headers = headers,
                Body = body
            };
        }
    }
}
