// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Collections.Generic;
using System.Globalization;

namespace AccelByte.SDK
{
    internal enum SettingType { String, Int, Double, Bool, StringList }

    internal struct SettingDef
    {
        public string Name;
        public SettingType Type;
        public string Default;
        public SettingDef(string name, SettingType type, string def) { Name = name; Type = type; Default = def; }
    }

    /// <summary>The Settings-Spec key schema: every scalar key, its type and built-in default.</summary>
    public static class SettingsSchema
    {
        public const string ConfigFileName = "accelbyte_sdk_config.json";
        public const string OAuthFileName  = "accelbyte_sdk_oauth.json";

        public static readonly string[] EnvironmentSlots =
            { "default", "development", "certification", "production", "sandbox", "integration", "qa" };

        public static readonly string[] OAuthPlatforms =
            { "steam", "epic", "ps4", "ps5", "xbox", "nintendo", "ios", "android", "apple" };

        public static readonly string[] LogLevels =
            { "Verbose", "Debug", "Info", "Warning", "Error", "Off" };

        /// <summary>Reserved SDK feature flags and their defaults.</summary>
        public static readonly IReadOnlyDictionary<string, bool> ReservedFlags = new Dictionary<string, bool>
        {
            ["auth.allow_global_role_fetch"]   = true,
            ["auth.suppress_get_role_error"]   = true,
            ["http.enable_retry_count_header"] = false,
            ["telemetry.game_standard_events"] = false,
        };

        internal static readonly SettingDef[] All =
        {
            // 1-3 identity / namespace / app
            new SettingDef("base_url", SettingType.String, ""),
            new SettingDef("client_id", SettingType.String, ""),
            new SettingDef("client_secret", SettingType.String, ""),
            new SettingDef("namespace", SettingType.String, ""),
            new SettingDef("publisher_namespace", SettingType.String, ""),
            new SettingDef("redirect_uri", SettingType.String, ""),
            new SettingDef("app_name", SettingType.String, "UnknownApp"),
            new SettingDef("app_version", SettingType.String, "0.0.0"),
            new SettingDef("game_client_version", SettingType.String, "0.0.0"),   // C# extra (IConfigProvider.GameClientVersion)
            // 5 HTTP
            new SettingDef("http_timeout_secs", SettingType.Int, "60"),
            new SettingDef("http_connect_timeout_secs", SettingType.Int, "10"),
            new SettingDef("http_retry_max", SettingType.Int, "3"),
            new SettingDef("http_retry_base_delay_ms", SettingType.Int, "1000"),
            new SettingDef("http_retry_max_delay_ms", SettingType.Int, "30000"),
            new SettingDef("http_retry_jitter_factor", SettingType.Double, "0.25"),
            new SettingDef("http_enable_cache", SettingType.Bool, "false"),
            new SettingDef("http_cache_max_entries", SettingType.Int, "512"),
            new SettingDef("http_enable_body_logging", SettingType.Bool, "false"),
            // 6 WebSocket
            new SettingDef("ws_ping_interval_ms", SettingType.Int, "4000"),
            new SettingDef("ws_reconnect_max_attempts", SettingType.Int, "10"),
            new SettingDef("ws_reconnect_total_timeout_secs", SettingType.Int, "60"),
            new SettingDef("ws_reconnect_base_delay_ms", SettingType.Int, "1000"),
            new SettingDef("ws_reconnect_max_delay_ms", SettingType.Int, "30000"),
            new SettingDef("ws_massive_outage_threshold_secs", SettingType.Int, "30"),
            // 7 token refresh
            new SettingDef("token_refresh_threshold", SettingType.Double, "0.8"),
            new SettingDef("token_refresh_max_retries", SettingType.Int, "10"),
            new SettingDef("token_refresh_base_delay_ms", SettingType.Int, "30000"),
            new SettingDef("token_refresh_max_delay_ms", SettingType.Int, "3600000"),
            // 8 telemetry
            new SettingDef("telemetry_flush_interval_secs", SettingType.Int, "5"),
            new SettingDef("telemetry_presence_interval_secs", SettingType.Int, "600"),
            new SettingDef("telemetry_client_analytics_interval_secs", SettingType.Int, "10"),
            new SettingDef("telemetry_enable_predefined_events", SettingType.Bool, "false"),
            new SettingDef("telemetry_enable_cache", SettingType.Bool, "true"),
            // 9 QoS
            new SettingDef("qos_latency_poll_interval_secs", SettingType.Int, "600"),
            new SettingDef("qos_ping_timeout_secs", SettingType.Double, "0.6"),
            new SettingDef("qos_auto_poll_disabled", SettingType.Bool, "false"),
            // 10 tracing
            new SettingDef("trace_id_enabled", SettingType.Bool, "true"),
            new SettingDef("trace_id_version", SettingType.String, "1"),
            new SettingDef("flight_id", SettingType.String, ""),            // empty = UUID generated at startup
            new SettingDef("user_agent_enabled", SettingType.Bool, "true"),
            // 11 logging
            new SettingDef("log_level", SettingType.String, "Warning"),
            new SettingDef("log_http_body", SettingType.Bool, "false"),
            new SettingDef("log_redact_keys", SettingType.StringList, ""),   // comma-separated (env/CLI) or JSON array (file)
            // 12 server / DS
            new SettingDef("server_mode", SettingType.Bool, "false"),
            new SettingDef("ds_id", SettingType.String, ""),
            new SettingDef("ams_heartbeat_interval_secs", SettingType.Int, "15"),
            new SettingDef("statsd_url", SettingType.String, ""),
            new SettingDef("statsd_port", SettingType.Int, "0"),
            new SettingDef("statsd_metric_interval_secs", SettingType.Int, "0"),
        };

        internal static readonly Dictionary<string, SettingDef> ByName = BuildIndex();

        private static Dictionary<string, SettingDef> BuildIndex()
        {
            var d = new Dictionary<string, SettingDef>(StringComparer.Ordinal);
            foreach (var def in All) d[def.Name] = def;
            return d;
        }

        /// <summary>Spec slot name for an environment ("default", "development", ...).</summary>
        public static string SlotName(SdkEnvironment env)
        {
            switch (env)
            {
                case SdkEnvironment.Development:   return "development";
                case SdkEnvironment.Certification: return "certification";
                case SdkEnvironment.Production:    return "production";
                case SdkEnvironment.Sandbox:       return "sandbox";
                case SdkEnvironment.Integration:   return "integration";
                case SdkEnvironment.QA:            return "qa";
                default:                           return "default";
            }
        }

        public static bool TryParseSlot(string name, out SdkEnvironment env)
        {
            env = SdkEnvironment.Default;
            if (string.IsNullOrWhiteSpace(name)) return false;
            switch (name.Trim().ToLowerInvariant())
            {
                case "default":       env = SdkEnvironment.Default; return true;
                case "development":   env = SdkEnvironment.Development; return true;
                case "certification": env = SdkEnvironment.Certification; return true;
                case "production":    env = SdkEnvironment.Production; return true;
                case "sandbox":       env = SdkEnvironment.Sandbox; return true;
                case "integration":   env = SdkEnvironment.Integration; return true;
                case "qa":            env = SdkEnvironment.QA; return true;
                default:              return false;
            }
        }
    }

    /// <summary>Something that exposes the resolved <see cref="SdkSettings"/> (a config provider backed by them).</summary>
    public interface ISdkSettingsProvider
    {
        SdkSettings Settings { get; }
    }

    /// <summary>
    /// Fully resolved settings (defaults, then JSON file, then env vars, then CLI), per Settings-Spec.
    /// Immutable. Build with <see cref="SettingsLoader"/> or take <see cref="Defaults"/> for code-only setups.
    /// </summary>
    public sealed class SdkSettings
    {
        private readonly Dictionary<string, object> values;
        private readonly HashSet<string> explicitKeys;
        private readonly Dictionary<string, string> serviceUrls;
        private readonly Dictionary<string, bool> flags;

        public SdkEnvironment Environment { get; }

        internal SdkSettings(
            Dictionary<string, object> values,
            HashSet<string> explicitKeys,
            Dictionary<string, string> serviceUrls,
            Dictionary<string, bool> flags,
            SdkEnvironment environment)
        {
            this.values = values;
            this.explicitKeys = explicitKeys;
            this.serviceUrls = serviceUrls;
            this.flags = flags;
            Environment = environment;
        }

        /// <summary>Built-in defaults only (nothing explicit). Not validated: required keys are empty.</summary>
        public static SdkSettings Defaults()
        {
            var v = new Dictionary<string, object>(StringComparer.Ordinal);
            foreach (var def in SettingsSchema.All)
                v[def.Name] = SettingsParser.Parse(def, def.Default);
            v["flight_id"] = Guid.NewGuid().ToString();
            return new SdkSettings(v, new HashSet<string>(), new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase),
                new Dictionary<string, bool>(SettingsSchema.ReservedFlags), SdkEnvironment.Default);
        }

        /// <summary>True when the key was set by a file, env var or CLI arg (not the built-in default).</summary>
        public bool IsExplicit(string key) => explicitKeys.Contains(key);

        private string S(string k) => (string)values[k];
        private int I(string k) => (int)values[k];
        private double D(string k) => (double)values[k];
        private bool B(string k) => (bool)values[k];

        // 1-3
        public string BaseUrl => S("base_url");
        public string ClientId => S("client_id");
        public string ClientSecret => S("client_secret");
        public string Namespace => S("namespace");
        /// <summary>Falls back to <see cref="Namespace"/> when unset.</summary>
        public string PublisherNamespace => string.IsNullOrEmpty(S("publisher_namespace")) ? S("namespace") : S("publisher_namespace");
        public string RedirectUri => S("redirect_uri");
        public string AppName => S("app_name");
        public string AppVersion => S("app_version");
        public string GameClientVersion => S("game_client_version");
        // 4
        public IReadOnlyDictionary<string, string> ServiceUrls => serviceUrls;
        /// <summary>Override URL for a service key (e.g. "iam", "lobby"), or null when not overridden.</summary>
        public string ServiceUrl(string service)
            => service != null && serviceUrls.TryGetValue(service, out var u) ? u : null;
        // 5
        public int HttpTimeoutSecs => I("http_timeout_secs");
        public int HttpConnectTimeoutSecs => I("http_connect_timeout_secs");
        public int HttpRetryMax => I("http_retry_max");
        public int HttpRetryBaseDelayMs => I("http_retry_base_delay_ms");
        public int HttpRetryMaxDelayMs => I("http_retry_max_delay_ms");
        public double HttpRetryJitterFactor => D("http_retry_jitter_factor");
        public bool HttpEnableCache => B("http_enable_cache");
        public int HttpCacheMaxEntries => I("http_cache_max_entries");
        public bool HttpEnableBodyLogging => B("http_enable_body_logging") || B("log_http_body");
        // 6
        public int WsPingIntervalMs => I("ws_ping_interval_ms");
        public int WsReconnectMaxAttempts => I("ws_reconnect_max_attempts");
        public int WsReconnectTotalTimeoutSecs => I("ws_reconnect_total_timeout_secs");
        public int WsReconnectBaseDelayMs => I("ws_reconnect_base_delay_ms");
        public int WsReconnectMaxDelayMs => I("ws_reconnect_max_delay_ms");
        public int WsMassiveOutageThresholdSecs => I("ws_massive_outage_threshold_secs");
        // 7
        public double TokenRefreshThreshold => D("token_refresh_threshold");
        public int TokenRefreshMaxRetries => I("token_refresh_max_retries");
        public int TokenRefreshBaseDelayMs => I("token_refresh_base_delay_ms");
        public int TokenRefreshMaxDelayMs => I("token_refresh_max_delay_ms");
        // 8
        public int TelemetryFlushIntervalSecs => I("telemetry_flush_interval_secs");
        public int TelemetryPresenceIntervalSecs => I("telemetry_presence_interval_secs");
        public int TelemetryClientAnalyticsIntervalSecs => I("telemetry_client_analytics_interval_secs");
        public bool TelemetryEnablePredefinedEvents => B("telemetry_enable_predefined_events");
        public bool TelemetryEnableCache => B("telemetry_enable_cache");
        // 9
        public int QosLatencyPollIntervalSecs => I("qos_latency_poll_interval_secs");
        public double QosPingTimeoutSecs => D("qos_ping_timeout_secs");
        public bool QosAutoPollDisabled => B("qos_auto_poll_disabled");
        // 10
        public bool TraceIdEnabled => B("trace_id_enabled");
        public string TraceIdVersion => S("trace_id_version");
        public string FlightId => S("flight_id");
        public bool UserAgentEnabled => B("user_agent_enabled");
        // 11
        /// <summary>Spelling as configured: Verbose, Debug, Info, Warning, Error or Off.</summary>
        public string LogLevelName => S("log_level");
        public LogLevel LogLevel => SettingsParser.ToLogLevel(S("log_level"));
        /// <summary>Extra body keys masked in trace logs, added to the built-in list (trimmed, empty items dropped).</summary>
        public IReadOnlyList<string> LogRedactKeys
        {
            get
            {
                var keys = new List<string>();
                foreach (var part in S("log_redact_keys").Split(','))
                {
                    var k = part.Trim();
                    if (k.Length > 0) keys.Add(k);
                }
                return keys;
            }
        }
        // 12
        public bool ServerMode => B("server_mode");
        public string DsId => S("ds_id");
        public int AmsHeartbeatIntervalSecs => I("ams_heartbeat_interval_secs");
        public string StatsdUrl => S("statsd_url");
        public int StatsdPort => I("statsd_port");
        public int StatsdMetricIntervalSecs => I("statsd_metric_interval_secs");
        // 13
        public IReadOnlyDictionary<string, bool> Flags => flags;
        public bool Flag(string name) => flags.TryGetValue(name, out var v) && v;

        /// <summary>The required-identity rules of the Validation Rules table: base_url and client_id. client_secret is optional (public client).</summary>
        public static void ValidateIdentity(string baseUrl, string clientId)
        {
            if (string.IsNullOrWhiteSpace(baseUrl))
                throw ConfigException.For("base_url", "base_url is required");
            if (string.IsNullOrWhiteSpace(clientId))
                throw ConfigException.For("client_id", "client_id is required");
            ValidateBaseUrl(baseUrl);
        }

        // base_url: https only. A plain scheme (http/ws), on any host, is insecure.
        internal static void ValidateBaseUrl(string baseUrl)
        {
            if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var uri))
                throw ConfigException.For("base_url", "base_url must be an absolute https:// URL");
            if (uri.Scheme == Uri.UriSchemeHttps) return;
            if (IsPlainScheme(uri.Scheme))
                throw ConfigException.For("base_url", InsecureSchemeMessage);
            throw ConfigException.For("base_url", "base_url must be an absolute https:// URL");
        }

        /// <summary>
        /// service_urls override: https or wss. A plain scheme (http/ws), on any host, is
        /// <c>ConfigError: insecure scheme is not allowed</c>.
        /// </summary>
        internal static void ValidateServiceUrl(string key, string url)
        {
            var field = "service_urls." + key;
            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
                throw ConfigException.For(field, field + " must be an absolute https:// URL");
            if (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == WsScheme.Wss) return;
            if (IsPlainScheme(uri.Scheme))
                throw ConfigException.For(field, InsecureSchemeMessage);
            throw ConfigException.For(field, field + " must be an absolute https:// URL");
        }

        internal const string InsecureSchemeMessage = "insecure scheme is not allowed";

        /// <summary>Plain (unencrypted) scheme: http or ws. Compared on the parsed scheme token only.</summary>
        internal static bool IsPlainScheme(string scheme)
            => scheme == Uri.UriSchemeHttp || scheme == WsScheme.Ws;

        /// <summary>
        /// Settings-Spec "Validation Rules", in table order. Throws <see cref="ConfigException"/>
        /// whose message is the exact spec string.
        /// </summary>
        public void Validate()
        {
            ValidateIdentity(BaseUrl, ClientId);
            foreach (var kv in serviceUrls)
                if (!string.IsNullOrEmpty(kv.Value)) ValidateServiceUrl(kv.Key, kv.Value);
            var t = TokenRefreshThreshold;
            if (!(t > 0.0 && t < 1.0))
                throw ConfigException.For("token_refresh_threshold", "token_refresh_threshold must be between 0 and 1");
            // NaN fails the comparison and is rejected too.
            if (!(WsReconnectMaxAttempts >= 1))
                throw ConfigException.For("ws_reconnect_max_attempts", "ws_reconnect_max_attempts must be at least 1");
            if (!(WsReconnectTotalTimeoutSecs >= 1))
                throw ConfigException.For("ws_reconnect_total_timeout_secs", "ws_reconnect_total_timeout_secs must be at least 1");
            if (!(HttpRetryBaseDelayMs > 0))
                throw ConfigException.For("http_retry_base_delay_ms", "http_retry_base_delay_ms must be greater than 0");
            if (!(WsReconnectBaseDelayMs > 0))
                throw ConfigException.For("ws_reconnect_base_delay_ms", "ws_reconnect_base_delay_ms must be greater than 0");
            if (!(TokenRefreshBaseDelayMs > 0))
                throw ConfigException.For("token_refresh_base_delay_ms", "token_refresh_base_delay_ms must be greater than 0");
            if (Array.IndexOf(SettingsSchema.LogLevels, LogLevelName) < 0)
                throw ConfigException.For("log_level", "log_level must be one of: " + string.Join(", ", SettingsSchema.LogLevels));
        }
    }

    internal static class SettingsParser
    {
        internal static object Parse(SettingDef def, string raw)
        {
            raw = raw ?? "";
            switch (def.Type)
            {
                case SettingType.Int:
                    if (int.TryParse(raw.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var i)) return i;
                    throw ConfigException.For(def.Name, def.Name + " must be an integer");
                case SettingType.Double:
                    if (double.TryParse(raw.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var d)) return d;
                    throw ConfigException.For(def.Name, def.Name + " must be a number");
                case SettingType.Bool:
                    switch (raw.Trim().ToLowerInvariant())
                    {
                        case "true": case "1": case "yes": return true;
                        case "false": case "0": case "no": case "": return false;
                    }
                    throw ConfigException.For(def.Name, def.Name + " must be true or false");
                default:
                    return raw;
            }
        }

        internal static LogLevel ToLogLevel(string name)
        {
            switch (name)
            {
                case "Verbose": return LogLevel.Trace;
                case "Debug":   return LogLevel.Debug;
                case "Info":    return LogLevel.Info;
                case "Error":   return LogLevel.Error;
                case "Off":     return LogLevel.Off;
                default:        return LogLevel.Warn;
            }
        }
    }
}
