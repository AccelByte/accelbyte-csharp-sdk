// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.
using System;
using System.Collections.Generic;

namespace AccelByte.SDK
{
    public class AccelByteConfig
    {
        internal IHttpClient HttpClient { get; private set; }
        internal ICredentialManager CredentialManager { get; private set; }
        internal IConfigProvider ConfigProvider { get; private set; }
        internal IDebugger Debugger { get; private set; }
        internal ICacheManager CacheManager { get; private set; }
        internal IScheduler Scheduler { get; private set; }
        internal IServerTimeClock ServerTimeClock { get; private set; }
        internal IWebSocketConnection WebSocketConnection { get; private set; }
        internal ITokenStorage TokenStorage { get; private set; }
        internal IDeviceIdProvider DeviceIdProvider { get; private set; }
        internal IHttpRetry HttpRetry { get; private set; }
        internal List<(Type, Func<IAccelByteInstance, object>)> ServiceFactories { get; }
            = new List<(Type, Func<IAccelByteInstance, object>)>();
        private string baseURL = "";
        private string clientID = "";
        private string clientSecret = "";
        private string sdkNamespace = "";
        private string publisherNamespace = "";
        private string redirectURI = "";
        private string gameClientVersion = "0.0.0";
        private string sdkVersion;
        private bool httpBodyLogging;
        internal SdkSettings Settings { get; private set; }

        public AccelByteConfig WithBaseURL(string url)
        {
            baseURL = url;
            return this;
        }

        public AccelByteConfig WithClientID(string id)
        {
            clientID = id;
            return this;
        }

        public AccelByteConfig WithClientSecret(string secret)
        {
            clientSecret = secret;
            return this;
        }

        public AccelByteConfig WithNamespace(string ns)
        {
            sdkNamespace = ns;
            return this;
        }

        public AccelByteConfig WithPublisherNamespace(string ns)
        {
            publisherNamespace = ns;
            return this;
        }

        public AccelByteConfig WithRedirectURI(string uri)
        {
            redirectURI = uri;
            return this;
        }

        public AccelByteConfig WithGameClientVersion(string v)
        {
            gameClientVersion = v;
            return this;
        }

        /// <summary>Overrides the SDK version reported by <see cref="IConfigProvider.SDKVersion"/>.</summary>
        public AccelByteConfig WithSDKVersion(string v)
        {
            sdkVersion = v;
            return this;
        }

        /// <summary>
        /// Apply resolved <see cref="SdkSettings"/> (identity, namespaces, tuning). Later With* calls still win.
        /// </summary>
        public AccelByteConfig WithSettings(SdkSettings s)
        {
            if (s == null) throw new ArgumentNullException(nameof(s));
            Settings = s;
            baseURL = s.BaseUrl;
            clientID = s.ClientId;
            clientSecret = s.ClientSecret;
            sdkNamespace = s.Namespace;
            publisherNamespace = s.PublisherNamespace;
            redirectURI = s.RedirectUri;
            gameClientVersion = s.GameClientVersion;
            if (s.IsExplicit("http_enable_body_logging") || s.IsExplicit("log_http_body"))
                WithHttpBodyLogging(s.HttpEnableBodyLogging);
            return this;
        }

        /// <summary>
        /// Config from accelbyte_sdk_config.json / accelbyte_sdk_oauth.json, AB_* env vars and
        /// -AB* CLI args (Settings-Spec). Throws <see cref="ConfigException"/> when required values are missing.
        /// </summary>
        public static AccelByteConfig FromSettings(SettingsLoadOptions options = null)
        {
            var provider = SettingsLoader.CreateProvider(options);
            var cfg = new AccelByteConfig().WithSettings(provider.Settings);
            cfg.ConfigProvider = provider;
            return cfg;
        }

        /// <summary>
        /// Checks the Validation Rules of the Settings-Spec against the effective configuration.
        /// Throws <see cref="ConfigException"/> (message "ConfigError: ..."). Not run automatically by
        /// <c>new AccelByteInstance(...)</c>, which stays usable for partially configured tests and tools.
        /// </summary>
        public void Validate()
        {
            var provider = BuildConfigProvider();
            SdkSettings.ValidateIdentity(provider.BaseURL(), provider.ClientID());
            var s = (provider as ISdkSettingsProvider)?.Settings ?? Settings;
            if (s != null) s.Validate();
        }

        public AccelByteConfig WithHttpClient(IHttpClient hc)
        {
            HttpClient = hc;
            return this;
        }

        /// <summary>
        /// Replaces the default retry policy (the one built from the http_retry_* settings) for every request of the instance.
        /// A policy given here is used even when http_retry_max is 0; pass <see cref="NoRetry"/> to switch retry off.
        /// null keeps the settings default. A per-request WithRetry replaces this policy for that request.
        /// </summary>
        public AccelByteConfig WithHttpRetry(IHttpRetry retry)
        {
            HttpRetry = retry;
            return this;
        }

        public AccelByteConfig WithCredentialManager(ICredentialManager cm)
        {
            CredentialManager = cm;
            return this;
        }

        public AccelByteConfig WithConfigProvider(IConfigProvider cp)
        {
            ConfigProvider = cp;
            return this;
        }
        public AccelByteConfig WithDebugger(IDebugger d)
        {
            Debugger = d;
            if (httpBodyLogging) Debugger?.EnableBodyLogging(true);
            return this;
        }

        /// <summary>
        /// Opt-in to logging full HTTP request/response bodies at Trace level.
        /// Has no effect in production builds — body logging is compile-gated to
        /// DEBUG/UNITY_EDITOR only. Use during local development or QA debugging.
        /// Call before or after WithDebugger — order does not matter.
        /// </summary>
        public AccelByteConfig WithHttpBodyLogging(bool enable = true)
        {
            httpBodyLogging = enable;
            Debugger?.EnableBodyLogging(enable);
            return this;
        }

        public AccelByteConfig WithCacheManager(ICacheManager cm)
        {
            CacheManager = cm;
            return this;
        }

        public AccelByteConfig WithScheduler(IScheduler s)
        {
            Scheduler = s;
            return this;
        }

        public AccelByteConfig WithServerTimeClock(IServerTimeClock clock)
        {
            ServerTimeClock = clock;
            return this;
        }

        [System.Obsolete("Sets the instance-wide connection shared by all WS services; pass a socket to sdk.GetLobby()/GetChat()/GetDshub()/GetWatchdog() instead.")]
        public AccelByteConfig WithWebSocketConnection(IWebSocketConnection ws)
        {
            WebSocketConnection = ws;
            return this;
        }

        public AccelByteConfig WithTokenStorage(ITokenStorage storage)
        {
            TokenStorage = storage;
            return this;
        }

        public AccelByteConfig WithDeviceIdProvider(IDeviceIdProvider provider)
        {
            DeviceIdProvider = provider;
            return this;
        }

        internal IErrorHandler ErrorHandler { get; private set; }

        public AccelByteConfig WithErrorHandler(IErrorHandler handler)
        {
            ErrorHandler = handler;
            return this;
        }

        public AccelByteConfig WithService<T>(Func<IAccelByteInstance, T> factory)
            where T : class, IAccelByteService
        {
            ServiceFactories.Add((typeof(T), sdk => factory(sdk)));
            return this;
        }

        /// <summary>
        /// Subscribes global network error handlers to an EventFiringHttpClient.
        /// Call after constructing the client; pass null for either handler to skip it.
        /// </summary>
        public AccelByteConfig WithNetworkErrorHandler(
            Action<HttpRequest, Exception> onNetworkError,
            Action<HttpRequest, HttpResponse> onServerError,
            EventFiringHttpClient httpClient)
        {
            if (httpClient == null) throw new ArgumentNullException(nameof(httpClient));
            if (onNetworkError != null) httpClient.OnNetworkError += onNetworkError;
            if (onServerError  != null) httpClient.OnServerError  += onServerError;
            return this;
        }

        internal IConfigProvider BuildConfigProvider()
        {
            // An injected provider is used verbatim (Porting Guide 9): With* values and CLI args do not apply to it.
            if (ConfigProvider != null) return ConfigProvider;
            return new CommandLineConfigProvider(new InMemorySettings(
                baseURL, clientID, clientSecret, sdkNamespace,
                publisherNamespace, redirectURI, gameClientVersion, sdkVersion));
        }
    }
}
