// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;

namespace AccelByte.SDK
{
    public class AccelByteInstance : IAccelByteInstance, IDisposable, IAsyncDisposable
    {
        public IHttpClient        HttpClient       { get; }
        public ICredentialManager Credentials      { get; }
        public IConfigProvider    Config           { get; }
        public IDebugger          Debugger         { get; private set; }
        public ICacheManager      Cache            { get; }

        public IScheduler         Scheduler        { get; }
        public IServerTimeClock   ServerTime       { get; }
        /// <summary>
        /// Instance-wide WebSocket shared by every service created through <c>XxxWsService.Create(sdk)</c>.
        /// A known deviation from the spec (one connection per service). Use <c>sdk.GetLobby()</c> /
        /// <c>GetChat()</c> / <c>GetDshub()</c> / <c>GetWatchdog()</c> from AccelByte.SDK.Wrappers instead.
        /// </summary>
        [System.Obsolete("Shared by all WS services; use the managed per-service wrappers (sdk.GetLobby(), GetChat(), GetDshub(), GetWatchdog()).")]
        public IWebSocketConnection WebSocket      { get; }
        public IDeviceIdProvider  DeviceIdProvider { get; }

        private readonly SdkSettings fixedSettings;
        private readonly IHttpRetry defaultRetry;
        private volatile string flightId;

        /// <summary>Flight id sent as <c>x-flight-id</c> on every request: the <c>flight_id</c> setting, else a UUID v4 generated once per instance.</summary>
        public string FlightId => flightId;

        /// <summary>Change the flight id sent on subsequent requests. Null or empty stops sending it.</summary>
        public void SetFlightId(string value) { flightId = value ?? string.Empty; }

        private volatile string namespaceOverride;

        /// <summary>Value sent as the <c>Namespace</c> header: the namespace of the latest stored token, else the configured <c>namespace</c> setting.</summary>
        public string Namespace => namespaceOverride ?? Config.Namespace();

        /// <summary>Set the namespace sent on subsequent requests (the IAM login wrapper calls this with the token's namespace). Null or empty reverts to the configured namespace.</summary>
        public void SetNamespace(string value) { namespaceOverride = string.IsNullOrEmpty(value) ? null : value; }

        /// <summary>
        /// Resolved settings (Settings-Spec): from the settings-backed config provider when one is injected
        /// (follows environment switches), otherwise from <see cref="AccelByteConfig.WithSettings"/> or built-in defaults.
        /// </summary>
        /// <summary>This instance's SDK version (its own config; falls back to <see cref="SdkVersionUtil.Version"/>).</summary>
        public string SdkVersion
        {
            get
            {
                var v = Config?.SDKVersion();
                return string.IsNullOrEmpty(v) ? SdkVersionUtil.Version : v;
            }
        }

        public SdkSettings Settings => (Config as ISdkSettingsProvider)?.Settings ?? fixedSettings;

        public AccelByteInstance(AccelByteConfig cfg)
        {
            Config           = cfg.BuildConfigProvider();
            fixedSettings    = cfg.Settings          ?? SdkSettings.Defaults();
            var settings     = Settings;
            Debugger         = cfg.Debugger          ?? new ConsoleDebugger();
            // Defaults stay as they are; an explicitly configured log_level / body-logging switch is applied.
            if (settings.IsExplicit("log_level"))
                Debugger.SetLevel(settings.LogLevel);
            if (settings.IsExplicit("http_enable_body_logging") || settings.IsExplicit("log_http_body"))
                Debugger.EnableBodyLogging(settings.HttpEnableBodyLogging);
            var innerHttp    = cfg.HttpClient        ?? new DefaultHttpClient(TimeSpan.FromSeconds(settings.HttpTimeoutSecs), TimeSpan.FromSeconds(settings.HttpConnectTimeoutSecs));
            HttpClient       = new EventFiringHttpClient(innerHttp, Debugger, cfg.ErrorHandler);
            // Spec default: DefaultDeviceIdProvider (persisted ID, then HMAC of the MAC, then new GUID; no engine ID in pure C#).
            // It does no I/O until GetDeviceId() is first called. The credential manager calls it when it stores
            // a refresh token (the default in-memory storage included), so the first login persists the device ID file.
            DeviceIdProvider = cfg.DeviceIdProvider  ?? new DefaultDeviceIdProvider(null, Config.PublisherNamespace(), Config.Namespace());
            Credentials      = cfg.CredentialManager
                ?? new DefaultCredentialManager(
                    cfg.TokenStorage     ?? new InMemoryTokenStorage(),
                    DeviceIdProvider,
                    "LastLoginUser",
                    Debugger,
                    TokenRefreshOptions.From(settings));
            Cache            = cfg.CacheManager      ?? (settings.HttpEnableCache ? (ICacheManager)new InMemoryCache(settings.HttpCacheMaxEntries) : new NoOpCache());
            flightId         = string.IsNullOrEmpty(settings.FlightId) ? Guid.NewGuid().ToString() : settings.FlightId;
            // Retry is on by default (http_retry_max = 3); http_retry_max = 0 disables it. POST/PATCH stay opt-in per request.
            if (cfg.HttpRetry != null)
                defaultRetry = cfg.HttpRetry;
            else if (settings.HttpRetryMax > 0)
                defaultRetry = new ExponentialRetry(settings.HttpRetryMax, settings.HttpRetryBaseDelayMs, settings.HttpRetryMaxDelayMs, 2.0, settings.HttpRetryJitterFactor);
            ownsScheduler    = cfg.Scheduler == null;
            Scheduler        = cfg.Scheduler         ?? new DefaultScheduler(Debugger);
            ServerTime       = cfg.ServerTimeClock      ?? new DefaultServerTimeClock(HttpClient, Config, Debugger);
#pragma warning disable CS0618
            WebSocket        = cfg.WebSocketConnection  ?? new DefaultWebSocketConnection();
#pragma warning restore CS0618
            foreach (var (type, factory) in cfg.ServiceFactories)
                registry.RegisterByType(type, factory);
            Debugger.Info($"AccelByte SDK v{SdkVersion} initialized");
        }

        private int disposed;
        private readonly bool ownsScheduler;

        /// <summary>
        /// Stops background token refresh and scheduling and releases the instance-wide WebSocket.
        /// Managed WebSocket services are disposed separately. Idempotent.
        /// </summary>
        public void Dispose()
        {
            if (System.Threading.Interlocked.Exchange(ref disposed, 1) != 0) return;
            try { (Credentials as IDisposable)?.Dispose(); } catch { }
            if (ownsScheduler) { try { Scheduler?.Dispose(); } catch { } }
#pragma warning disable CS0618
            try { (WebSocket as IDisposable)?.Dispose(); } catch { }
#pragma warning restore CS0618
        }

        /// <summary>Closes the instance-wide WebSocket, then <see cref="Dispose"/>. Idempotent.</summary>
        public async System.Threading.Tasks.ValueTask DisposeAsync()
        {
            if (System.Threading.Volatile.Read(ref disposed) != 0) return;
#pragma warning disable CS0618
            try { if (WebSocket != null) await WebSocket.CloseAsync().ConfigureAwait(false); } catch { }
#pragma warning restore CS0618
            Dispose();
        }

        public void SetDebugger(IDebugger debugger)
        {
            Debugger = debugger;
        }

        private readonly ServiceRegistry registry = new ServiceRegistry();

        /// <summary>Pre-send and post-send hooks applied to every request built by <see cref="Raw"/>.</summary>
        public HttpHooks Hooks { get; } = new HttpHooks();

        public HttpRequestBuilder Raw()
        {
            var settings = Settings;
            var version = SdkVersion;
            var userAgent = settings.UserAgentEnabled
                ? "accelbyte-csharp-sdk/" + version
                : null;
            var builder = new HttpRequestBuilder(HttpClient, Credentials, Cache, Debugger).WithDefaultUserAgent(userAgent).WithSdkVersion(version).WithHooks(Hooks)
                .WithTraceId(settings.TraceIdEnabled, settings.TraceIdVersion).WithFlightId(flightId).WithNamespace(Namespace).WithServiceUrls(Config)
                .WithLogRedactKeys(settings.LogRedactKeys);
            if (defaultRetry != null) builder.WithRetry(defaultRetry);
            return builder;
        }

        public T Get<T>() where T : class, IAccelByteService
        {
            return registry.Get<T>(this);
        }

        public void RegisterService<T>(System.Func<IAccelByteInstance, T> factory)
            where T : class, IAccelByteService
        {
            registry.Register<T>(factory);
        }
    }
}
