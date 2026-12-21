// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;

namespace AccelByte.SDK
{
    /// <summary>
    /// Per-service URL overrides (Settings-Spec group 4, <c>service_urls</c>), applied centrally: by
    /// <see cref="HttpRequestBuilder"/> to every REST request and by the WebSocket services to their
    /// connection URL. Generated services keep concatenating <c>Config.BaseURL()</c> and the path.
    /// </summary>
    public static class ConfigProviderExtensions
    {
        private static readonly string[][] Aliases =
        {
            new[] { "game-telemetry", "gametelemetry" },
            new[] { "agreement", "legal" },
            new[] { "login-queue", "loginqueue" },
        };

        /// <summary>
        /// Resolution rule of Settings-Spec section 4. A URL outside <paramref name="baseUrl"/>, or with no
        /// non-empty override for its service, is returned unchanged. For a WebSocket, https becomes wss and wss is kept;
        /// a plain http/ws scheme on any host throws <see cref="ConfigException"/>.
        /// <paramref name="lookup"/> returns the <c>service_urls</c> value for an exact key, or null.
        /// </summary>
        public static string ResolveServiceUrl(string url, string baseUrl, Func<string, string> lookup, bool webSocket = false)
        {
            var result = Rewrite(url, baseUrl, lookup);
            return webSocket ? ToWebSocketScheme(result) : result;
        }

        /// <summary>Same as the pure overload, with base URL and <c>service_urls</c> read from <paramref name="config"/>.</summary>
        public static string ResolveServiceUrl(this IConfigProvider config, string url, bool webSocket = false)
        {
            if (config == null) throw new ArgumentNullException(nameof(config));
            var settings = (config as ISdkSettingsProvider)?.Settings;
            return ResolveServiceUrl(url, config.BaseURL(), settings == null ? (Func<string, string>)null : settings.ServiceUrl, webSocket);
        }

        private static string Rewrite(string url, string baseUrl, Func<string, string> lookup)
        {
            if (lookup == null || string.IsNullOrEmpty(url) || string.IsNullOrEmpty(baseUrl)) return url;
            var prefix = baseUrl.TrimEnd('/') + "/";
            if (!url.StartsWith(prefix, StringComparison.Ordinal)) return url;
            // Generated services concatenate BaseURL() as configured, so a base with a trailing slash gives "//service".
            var rest = url.Substring(prefix.Length).TrimStart('/');
            var end = rest.IndexOfAny(new[] { '/', '?' });
            var service = end < 0 ? rest : rest.Substring(0, end);
            var tail = end < 0 ? "" : rest.Substring(end);
            if (service.Length == 0) return url;

            // Candidates in order: the segment itself, then its canonical key, then the other spelling.
            var over = Lookup(lookup, service);
            foreach (var pair in Aliases)
            {
                if (over != null || (service != pair[0] && service != pair[1])) continue;
                over = Lookup(lookup, pair[1]) ?? Lookup(lookup, pair[0]);
            }
            if (over == null) return url;
            EnsureSecureOverride(over);
            return over.TrimEnd('/') + (tail.StartsWith("/") ? tail : "/" + tail);
        }

        // Plain http/ws overrides are rejected on every host (Settings-Spec section 4, rule 6).
        private static void EnsureSecureOverride(string over)
        {
            if (!Uri.TryCreate(over, UriKind.Absolute, out var uri)) return;
            if (SdkSettings.IsPlainScheme(uri.Scheme))
                throw ConfigException.For("service_urls", SdkSettings.InsecureSchemeMessage);
            if (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != WsScheme.Wss)
                throw ConfigException.For("service_urls", "service_urls must be an absolute https:// URL");
        }

        private static string Lookup(Func<string, string> lookup, string key)
        {
            var v = lookup(key);
            return string.IsNullOrEmpty(v) ? null : v;
        }

        // https -> wss and wss kept. A plain http/ws scheme is rejected on every host. The scheme is taken from the parsed URL, never matched as a prefix.
        private static string ToWebSocketScheme(string url)
        {
            if (url == null) return null;
            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri)) return url;
            var rest = url.Substring(url.IndexOf("://", StringComparison.Ordinal) + 3);
            if (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == WsScheme.Wss)
                return WsScheme.Wss + "://" + rest;
            if (SdkSettings.IsPlainScheme(uri.Scheme))
                throw ConfigException.For("service_urls", SdkSettings.InsecureSchemeMessage);
            throw ConfigException.For("service_urls", "service_urls must be an absolute https:// URL");
        }
    }
}
