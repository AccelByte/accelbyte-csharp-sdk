// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AccelByte.SDK
{
    public class HttpRequestBuilder
    {
        private readonly IHttpClient http;
        private readonly ICredentialManager creds;
        private readonly ICacheManager cache;
        private readonly IDebugger debugger;
        private string userAgent;
        private string sdkVersion;
        private HttpHooks hooks;
        private bool traceEnabled;
        private string traceVersion;
        private string flightId;
        private string namespaceHeader;
        private bool retryNonIdempotent;
        private IConfigProvider serviceUrlConfig;
        private LogRedactor redactor = LogRedactor.Default;

        /// <summary>
        /// Request header that suppresses the SDK's request/response logging for that request (Core Requirements:
        /// log squelch). It is SDK-internal and never sent; a value of "false" or "0" keeps logging on.
        /// </summary>
        public const string LogSquelchHeader = "X-AB-LogSquelch";

        private string method;
        private string url;
        private readonly Dictionary<string, string> headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        private readonly List<KeyValuePair<string, string>> queryParams = new List<KeyValuePair<string, string>>();
        private readonly List<KeyValuePair<string, string>> formParams = new List<KeyValuePair<string, string>>();
        private byte[] body;
        private readonly List<(string Name, byte[] Data, string FileName)> fileParts = new List<(string, byte[], string)>();
        private IHttpRetry retryPolicy;
        private CancellationToken bearerCt;
        private bool bearerPending;
        private TimeSpan cacheTtl;
        private bool cacheDisabled;
        private TimeSpan? timeout;

        public HttpRequestBuilder(IHttpClient http, ICredentialManager creds, ICacheManager cache = null, IDebugger debugger = null)
        {
            this.http     = http;
            this.creds    = creds;
            this.cache    = cache;
            this.debugger = debugger;
        }

        public HttpRequestBuilder Get(string url)    => Method("GET", url);
        public HttpRequestBuilder Head(string url)   => Method("HEAD", url);
        public HttpRequestBuilder Post(string url)   => Method("POST", url);
        public HttpRequestBuilder Put(string url)    => Method("PUT", url);
        public HttpRequestBuilder Patch(string url)  => Method("PATCH", url);
        public HttpRequestBuilder Delete(string url) => Method("DELETE", url);

        private HttpRequestBuilder Method(string method, string url)
        {
            this.method = method;
            this.url = url;
            return this;
        }

        public HttpRequestBuilder WithPathParam(string key, string value)
        {
            url = url.Replace("{" + key + "}", Uri.EscapeDataString(value));
            return this;
        }

        public HttpRequestBuilder WithQueryParam(string key, string value)
        {
            queryParams.Add(new KeyValuePair<string, string>(key, value));
            return this;
        }

        public HttpRequestBuilder WithQueryParamOptional(string key, string value)
        {
            if (value != null)
                queryParams.Add(new KeyValuePair<string, string>(key, value));
            return this;
        }

        // Overload for List<string> array params (e.g. tags) — joins with comma (CSV format)
        public HttpRequestBuilder WithQueryParamOptional(string key, System.Collections.Generic.List<string> values)
        {
            if (values != null && values.Count > 0)
                queryParams.Add(new KeyValuePair<string, string>(key, string.Join(",", values)));
            return this;
        }

        public HttpRequestBuilder WithFormParam(string key, string value)
        {
            formParams.Add(new KeyValuePair<string, string>(key, value));
            return this;
        }

        public HttpRequestBuilder WithFormParamOptional(string key, string value)
        {
            if (value != null)
                formParams.Add(new KeyValuePair<string, string>(key, value));
            return this;
        }

        /// <summary>Adds a file part; the request is then sent as multipart/form-data. A null stream is skipped.</summary>
        public HttpRequestBuilder WithMultipartFile(string name, System.IO.Stream data, string fileName)
        {
            if (data == null)
                return this;
            using (var ms = new System.IO.MemoryStream())
            {
                data.CopyTo(ms);
                fileParts.Add((name, ms.ToArray(), fileName));
            }
            return this;
        }

        public HttpRequestBuilder WithHeader(string key, string value)
        {
            headers[key] = value;
            return this;
        }

        public HttpRequestBuilder WithContentType(string ct) => WithHeader("Content-Type", ct);
        public HttpRequestBuilder Accepts(string mediaType)  => WithHeader("Accept", mediaType);

        public HttpRequestBuilder WithBearerToken(CancellationToken ct)
        {
            bearerCt = ct;
            bearerPending = true;
            return this;
        }

        public HttpRequestBuilder WithBasicAuth(string clientID, string secret)
        {
            var encoded = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{clientID}:{secret}"));
            return WithHeader("Authorization", $"Basic {encoded}");
        }

        // Unset optionals are omitted from request bodies, as the other SDKs do.
        private static readonly JsonSerializerSettings JsonBodySettings = new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore,
        };

        public HttpRequestBuilder WithJSONBody(object v)
        {
            try
            {
                body = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(v, JsonBodySettings));
            }
            catch (Exception ex)
            {
                // Preflight: body serialization failed -> ParseError. Original exception is rethrown unchanged.
                ReportPreflight(ex, ErrorKind.ParseError, ErrorSource.Http);
                throw;
            }
            headers["Content-Type"] = "application/json";
            return this;
        }

        // Attach an IErrorContext to a pre-HTTP failure (reachable via ErrorContext.Of) and notify the error handler.
        private void ReportPreflight(Exception ex, ErrorKind kind, ErrorSource source)
        {
            var partial = new HttpRequest { Method = method, URL = url, Headers = new Dictionary<string, string>() };
            var ctx = ErrorResponse.Preflight(kind, ex, partial, source);
            ErrorContext.Attach(ex, ctx);
            (http as EventFiringHttpClient)?.FirePreflightError(ctx);
        }

        /// <summary>
        /// Default User-Agent (<c>accelbyte-csharp-sdk/&lt;version&gt;</c>), sent unless the request already
        /// carries one. Null or empty sends none.
        /// </summary>
        public HttpRequestBuilder WithDefaultUserAgent(string value)
        {
            userAgent = value;
            return this;
        }

        /// <summary>
        /// SDK version sent in the <c>AccelByte-SDK-Version</c> header (the owning instance's version).
        /// Null or empty keeps <see cref="SdkVersionUtil.Version"/>.
        /// </summary>
        public HttpRequestBuilder WithSdkVersion(string value)
        {
            sdkVersion = value;
            return this;
        }

        /// <summary>Pre-send and post-send hooks of the instance (see <see cref="HttpHooks"/>).</summary>
        public HttpRequestBuilder WithHooks(HttpHooks value)
        {
            hooks = value;
            return this;
        }

        /// <summary>
        /// Overrides <c>http_timeout_secs</c> for this request only. Applies to each attempt: a retried request gets
        /// the full timeout again. An elapsed timeout is reported as <c>ErrorKind.Timeout</c>. Must be greater than zero.
        /// </summary>
        public HttpRequestBuilder WithTimeout(TimeSpan value)
        {
            if (value <= TimeSpan.Zero)
                throw new ArgumentOutOfRangeException(nameof(value), value, "Per-request timeout must be greater than zero.");
            timeout = value;
            return this;
        }

        public HttpRequestBuilder WithRetry(IHttpRetry policy)
        {
            retryPolicy = policy;
            return this;
        }

        /// <summary>
        /// Opt this request in to retries even though its method is not retried by default (PUT, DELETE, POST, PATCH).
        /// The retry loop enforces the gate for every policy (instance-wide, per request or custom): without this, a write is sent once.
        /// </summary>
        public HttpRequestBuilder WithRetryNonIdempotent(bool value = true)
        {
            retryNonIdempotent = value;
            return this;
        }

        /// <summary>Send <c>X-Amzn-Trace-Id: Root=&lt;version&gt;-&lt;epoch hex&gt;-&lt;24 hex&gt;</c>, generated once per request, unless the caller set it.</summary>
        public HttpRequestBuilder WithTraceId(bool enabled, string version)
        {
            traceEnabled = enabled;
            traceVersion = version;
            return this;
        }

        /// <summary>Send <c>x-flight-id</c> unless the caller set it. Null or empty sends none.</summary>
        public HttpRequestBuilder WithFlightId(string id)
        {
            flightId = id;
            return this;
        }

        /// <summary>Send <c>Namespace</c> unless the caller set it. Null or empty sends none.</summary>
        public HttpRequestBuilder WithNamespace(string value)
        {
            namespaceHeader = value;
            return this;
        }

        /// <summary>
        /// Apply the <c>service_urls</c> override of <paramref name="config"/> to the request URL (see
        /// <see cref="ConfigProviderExtensions.ResolveServiceUrl(string,string,System.Func{string,string},bool)"/>).
        /// Done once in <see cref="ExecuteAsync"/>, before the first send, so every retry re-sends the rewritten URL.
        /// </summary>
        public HttpRequestBuilder WithServiceUrls(IConfigProvider config)
        {
            serviceUrlConfig = config;
            return this;
        }

        /// <summary>
        /// Extra body keys to mask in trace logs (<c>log_redact_keys</c>), added to the built-in list. Null or empty adds none.
        /// </summary>
        public HttpRequestBuilder WithLogRedactKeys(IEnumerable<string> keys)
        {
            redactor = new LogRedactor(keys);
            return this;
        }

        private static string GenerateTraceId(string version)
        {
            var epoch = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            var rnd = new byte[12];
            using (var g = System.Security.Cryptography.RandomNumberGenerator.Create()) g.GetBytes(rnd);
            var sb = new StringBuilder("Root=");
            sb.Append(string.IsNullOrEmpty(version) ? "1" : version).Append('-');
            sb.Append(((uint)epoch).ToString("x8")).Append('-');
            foreach (var b in rnd) sb.Append(b.ToString("x2"));
            return sb.ToString();
        }

        /// <summary>
        /// Explicit cache override for this GET request. Overrides the TTL derived from
        /// the server's Cache-Control header. Use when you want a specific client-side TTL
        /// regardless of what the server sends (or when the server sends no Cache-Control).
        /// No-op on non-GET requests, or when no ICacheManager was supplied.
        /// </summary>
        public HttpRequestBuilder WithCache(TimeSpan ttl)
        {
            cacheTtl = ttl;
            return this;
        }

        /// <summary>
        /// Never reads or stores this request in the instance cache, whatever the server's Cache-Control says.
        /// Other requests are unaffected. For callers that run their own freshness rules.
        /// </summary>
        public HttpRequestBuilder WithoutCache()
        {
            cacheDisabled = true;
            return this;
        }

        // Caller-supplied names go inside a quoted Content-Disposition header: strip CR/LF, escape quotes.
        private static string SanitizeMultipartToken(string s)
            => (s ?? "").Replace("\r", "").Replace("\n", "").Replace("\"", "\\\"");

        public async Task<HttpResponse> ExecuteAsync(CancellationToken ct)
        {
            // Resolve bearer token if requested
            if (bearerPending && creds != null)
            {
                try
                {
                    var token = await creds.GetValidTokenAsync(bearerCt == default ? ct : bearerCt).ConfigureAwait(false);
                    headers["Authorization"] = "Bearer " + token;
                }
                catch (Exception ex) when (!(ex is OperationCanceledException))
                {
                    // Preflight: bearer token fetch failed -> AuthError. Original exception is rethrown unchanged.
                    ReportPreflight(ex, ErrorKind.AuthError, ErrorSource.Auth);
                    throw;
                }
            }

            // Build URL with query params
            string finalUrl;
            try
            {
                finalUrl = BuildURL();
                if (serviceUrlConfig != null) finalUrl = serviceUrlConfig.ResolveServiceUrl(finalUrl);
                if (!Uri.TryCreate(finalUrl, UriKind.Absolute, out _))
                    throw ConfigException.For("base_url", "request URL is not an absolute URL: " + finalUrl);
            }
            catch (Exception ex) when (!(ex is OperationCanceledException))
            {
                // Preflight: URL build failed -> ConfigError.
                ReportPreflight(ex, ErrorKind.ConfigError, ErrorSource.Http);
                throw;
            }

            // Cache lookup — GET only; implicit (Cache-Control) + explicit (WithCache) both land here.
            // cacheTtl > Zero means explicit override was set; implicit path activates on store side.
            // The key carries the caller's identity (a hash of the Authorization header), so one user's cached
            // response is never served to another.
            bool cacheActive = cache != null && !cacheDisabled && method == "GET";
            if (cacheActive)
            {
                var cached = cache.Get(CacheKey(finalUrl));
                if (cached != null)
                    return new HttpResponse { StatusCode = 200, Body = cached };
            }

            // Build body — form params take precedence over explicit body
            byte[] requestBody = body;
            if (fileParts.Count > 0)
            {
                var boundary = "----AccelByteSdk" + Guid.NewGuid().ToString("N");
                using (var ms = new System.IO.MemoryStream())
                {
                    void Write(string s) { var b = Encoding.UTF8.GetBytes(s); ms.Write(b, 0, b.Length); }
                    foreach (var kv in formParams)
                        Write("--" + boundary + "\r\nContent-Disposition: form-data; name=\"" + SanitizeMultipartToken(kv.Key) + "\"\r\n\r\n" + (kv.Value ?? "").Replace("\r", "").Replace("\n", "") + "\r\n");
                    foreach (var part in fileParts)
                    {
                        Write("--" + boundary + "\r\nContent-Disposition: form-data; name=\"" + SanitizeMultipartToken(part.Name) + "\"; filename=\"" + SanitizeMultipartToken(part.FileName) + "\"\r\nContent-Type: application/octet-stream\r\n\r\n");
                        ms.Write(part.Data, 0, part.Data.Length);
                        Write("\r\n");
                    }
                    Write("--" + boundary + "--\r\n");
                    requestBody = ms.ToArray();
                }
                headers["Content-Type"] = "multipart/form-data; boundary=" + boundary;
            }
            else if (formParams.Count > 0)
            {
                var parts = new List<string>();
                foreach (var kv in formParams)
                    parts.Add(Uri.EscapeDataString(kv.Key) + "=" + Uri.EscapeDataString(kv.Value));
                requestBody = Encoding.UTF8.GetBytes(string.Join("&", parts));
                headers["Content-Type"] = "application/x-www-form-urlencoded";
            }

            headers[SdkVersionUtil.HeaderName] = string.IsNullOrEmpty(sdkVersion) ? SdkVersionUtil.Version : sdkVersion;
            if (!string.IsNullOrEmpty(userAgent) && !headers.ContainsKey("User-Agent"))
                headers["User-Agent"] = userAgent;
            // Generated once per request: the same value is sent on every retry attempt.
            if (traceEnabled && !headers.ContainsKey("X-Amzn-Trace-Id"))
                headers["X-Amzn-Trace-Id"] = GenerateTraceId(traceVersion);
            if (!string.IsNullOrEmpty(flightId) && !headers.ContainsKey("x-flight-id"))
                headers["x-flight-id"] = flightId;
            if (!string.IsNullOrEmpty(namespaceHeader) && !headers.ContainsKey("Namespace"))
                headers["Namespace"] = namespaceHeader;

            var req = new HttpRequest
            {
                Method = method,
                URL = finalUrl,
                Headers = new Dictionary<string, string>(headers),
                Body = requestBody,
                RetryNonIdempotent = retryNonIdempotent,
                Timeout = timeout
            };

            // X-AB-LogSquelch: log nothing about this request; the header is never sent.
            bool squelched = false;
            foreach (var key in new List<string>(req.Headers.Keys))
            {
                if (!string.Equals(key, LogSquelchHeader, StringComparison.OrdinalIgnoreCase)) continue;
                var value = req.Headers[key];
                if (!string.Equals(value, "false", StringComparison.OrdinalIgnoreCase) && value != "0") squelched = true;
                req.Headers.Remove(key);
            }
            bool logTrace = !squelched && debugger?.Level() <= LogLevel.Trace;

            async Task<HttpResponse> SendOnceAsync()
            {
                hooks?.RunPreSend(req);
                var sent = await http.SendAsync(req, ct).ConfigureAwait(false);
                return hooks != null ? hooks.RunPostSend(req, sent) : sent;
            }

            // Redaction happens here, before the logger: headers, URLs and bodies (see LogRedactor).
            if (logTrace)
            {
                var loggedUrl = LogRedactor.RedactUrl(req.URL);
                var headersText = LogRedactor.RedactHeaders(req.Headers);
                if (debugger.IsBodyLoggingEnabled())
                    debugger.Trace($"[HTTP REQ] {req.Method} {loggedUrl}", LogField.F("headers", headersText),
                        LogField.F("body", redactor.BodyForLog(requestBody, FindHeader(req.Headers, "Content-Type"), req.URL)));
                else
                    debugger.Trace($"[HTTP REQ] {req.Method} {loggedUrl}", LogField.F("headers", headersText));
            }

            HttpResponse resp = null;
            Exception lastErr = null;
            int attempt = 0;
            var reqStart = DateTime.UtcNow;

            while (true)
            {
                attempt++;
                try
                {
                    resp = await SendOnceAsync().ConfigureAwait(false);
                    lastErr = null;
                }
                catch (Exception ex)
                {
                    lastErr = ex;
                    resp = null;
                }

                if (retryPolicy == null) break;
                // Caller cancellation is never retried (a transport timeout surfaced as TaskCanceledException still is).
                if (ct.IsCancellationRequested) break;
                // Write gate: the loop, not the policy, decides it. No policy retries PUT/DELETE/POST/PATCH unless this request opted in.
                if (!RetryClassifier.IsRetryableMethod(req)) break;
                var (retry, delay) = retryPolicy.ShouldRetry(req, attempt, resp, lastErr);
                if (!retry) break;
                if (delay > TimeSpan.Zero)
                    await Task.Delay(delay, ct).ConfigureAwait(false);
            }

            if (logTrace)
            {
                var elapsed = (int)(DateTime.UtcNow - reqStart).TotalMilliseconds;
                var loggedUrl = LogRedactor.RedactUrl(req.URL);
                if (lastErr != null)
                    debugger.Trace($"[HTTP ERR] {req.Method} {loggedUrl} ({elapsed}ms) error={LogRedactor.RedactText(lastErr.Message)}");
                else if (debugger.IsBodyLoggingEnabled())
                    debugger.Trace($"[HTTP RES] {resp.StatusCode} {req.Method} {loggedUrl} ({elapsed}ms)",
                        LogField.F("body", redactor.BodyForLog(resp?.Body, GetHeader(resp, "Content-Type"), req.URL)));
                else
                    debugger.Trace($"[HTTP RES] {resp.StatusCode} {req.Method} {loggedUrl} ({elapsed}ms)");
            }

            // Route errors to IErrorHandler after retry exhaustion
            if (http is EventFiringHttpClient eventClient)
            {
                var duration = DateTime.UtcNow - reqStart;
                if (lastErr != null)
                    eventClient.FireNetworkError(req, lastErr, duration, ct.IsCancellationRequested);
                else if (resp != null && resp.StatusCode >= 400)
                    eventClient.FireServerError(req, resp, duration);
            }

            if (lastErr != null)
            {
                ErrorContext.Attach(lastErr, ErrorResponse.FromException(req, lastErr, DateTime.UtcNow - reqStart, ct.IsCancellationRequested));
                throw lastErr;
            }
            if (resp != null)
            {
                resp.Request  = req;
                resp.Duration = DateTime.UtcNow - reqStart;
            }

            // Cache store — runs for any successful GET when a cache manager is present.
            // Priority: explicit WithCache(ttl) > implicit Cache-Control max-age > no-store blocks both.
            if (cacheActive && resp != null && resp.StatusCode >= 200 && resp.StatusCode < 300)
            {
                var ttl = ResolveCacheTtl(resp);
                if (ttl > TimeSpan.Zero)
                    cache.Set(CacheKey(finalUrl), resp.Body ?? Array.Empty<byte>(), ttl);
            }

            // Bearer-auth rejection handling: if we got a 401 on a bearer-auth request,
            // ask the credential manager to refresh (it serializes concurrent rejections
            // so only one actual refresh fires) then retry exactly once with the new token.
            if (bearerPending && creds != null && resp != null && resp.StatusCode == 401)
            {
                var newToken = await creds.BearerAuthRejectedAsync(ct).ConfigureAwait(false);
                req.Headers["Authorization"] = "Bearer " + newToken;
                try
                {
                    resp    = await SendOnceAsync().ConfigureAwait(false);
                    lastErr = null;
                }
                catch (Exception ex)
                {
                    lastErr = ex;
                    resp    = null;
                }
            }

            if (lastErr != null)
            {
                ErrorContext.Attach(lastErr, ErrorResponse.FromException(req, lastErr, DateTime.UtcNow - reqStart, ct.IsCancellationRequested));
                throw lastErr;
            }
            if (resp != null)
            {
                resp.Request  = req;
                resp.Duration = DateTime.UtcNow - reqStart;
            }
            return resp;
        }

        // Cache key: the URL, plus a hash of the Authorization header when the request has one.
        private string CacheKey(string url)
        {
            if (!headers.TryGetValue("Authorization", out var auth) || string.IsNullOrEmpty(auth)) return url;
            using (var sha = System.Security.Cryptography.SHA256.Create())
            {
                var hash = sha.ComputeHash(Encoding.UTF8.GetBytes(auth));
                var sb = new StringBuilder(url.Length + 17);
                sb.Append(url).Append('|');
                for (int i = 0; i < 8; i++) sb.Append(hash[i].ToString("x2"));
                return sb.ToString();
            }
        }

        // Returns the TTL to use for caching this response.
        // Explicit WithCache(ttl) wins. Falls back to Cache-Control max-age from server.
        // Returns Zero if the response must not be cached (no-store, no header, no explicit ttl).
        private TimeSpan ResolveCacheTtl(HttpResponse resp)
        {
            // no-store always wins — never cache regardless of explicit override
            if (HasCacheControlDirective(resp, "no-store"))
                return TimeSpan.Zero;

            // explicit override wins over server header
            if (cacheTtl > TimeSpan.Zero)
                return cacheTtl;

            // immutable — treat as very long-lived (1 hour cap; server data won't change)
            if (HasCacheControlDirective(resp, "immutable"))
                return TimeSpan.FromHours(1);

            // max-age=N from server
            var maxAge = ExtractMaxAge(resp);
            if (maxAge > 0)
                return TimeSpan.FromSeconds(maxAge);

            return TimeSpan.Zero;
        }

        private static bool HasCacheControlDirective(HttpResponse resp, string directive)
        {
            var header = GetHeader(resp, "Cache-Control");
            if (header == null) return false;
            return header.IndexOf(directive, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static int ExtractMaxAge(HttpResponse resp)
        {
            var header = GetHeader(resp, "Cache-Control");
            if (header == null) return 0;
            foreach (var part in header.Split(','))
            {
                var kv = part.Trim().Split('=');
                if (kv.Length == 2 &&
                    string.Equals(kv[0].Trim(), "max-age", StringComparison.OrdinalIgnoreCase) &&
                    int.TryParse(kv[1].Trim(), out int seconds))
                    return seconds;
            }
            return 0;
        }

        private static string GetHeader(HttpResponse resp, string name)
        {
            if (resp?.Headers == null) return null;
            foreach (var kv in resp.Headers)
                if (string.Equals(kv.Key, name, StringComparison.OrdinalIgnoreCase) && kv.Value?.Count > 0)
                    return kv.Value[0];
            return null;
        }

        // Case-insensitive lookup of a request header value (null when absent).
        private static string FindHeader(Dictionary<string, string> headers, string name)
        {
            if (headers == null) return null;
            foreach (var kv in headers)
                if (string.Equals(kv.Key, name, StringComparison.OrdinalIgnoreCase)) return kv.Value;
            return null;
        }

        private string BuildURL()
        {
            if (queryParams.Count == 0) return url;
            var sb = new StringBuilder(url);
            sb.Append(url.Contains("?") ? "&" : "?");
            for (int i = 0; i < queryParams.Count; i++)
            {
                if (i > 0) sb.Append("&");
                sb.Append(Uri.EscapeDataString(queryParams[i].Key));
                sb.Append("=");
                sb.Append(Uri.EscapeDataString(queryParams[i].Value));
            }
            return sb.ToString();
        }
    }
}
