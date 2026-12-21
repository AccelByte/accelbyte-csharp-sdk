// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace AccelByte.SDK
{
    /// <summary>
    /// Redaction of HTTP headers, URLs and bodies before they reach the logger (Settings-Spec section 5,
    /// "Body logging and redaction"). The core calls this before the IDebugger sees anything.
    /// </summary>
    internal sealed class LogRedactor
    {
        /// <summary>At most this many bytes of a body are logged; the rest is replaced by a truncation marker.</summary>
        public const int MaxBodyLogBytes = 4096;

        /// <summary>Built-in body keys (Settings-Spec minimum list). Compared with <see cref="NormalizeKey"/>.</summary>
        private static readonly string[] BuiltInBodyKeys =
        {
            "password", "newPassword", "clientSecret", "accessToken", "refreshToken", "idToken", "token", "code",
            "codeVerifier", "secret", "apiKey", "privateKey", "otp", "mfaCode",
            "email", "emailAddress", "phoneNumber", "dateOfBirth", "birthDate", "address", "userName",
            "displayName", "uniqueDisplayName", "ip", "ipAddress", "deviceId",
            "ticket", "loginQueueTicket", "linkingToken", "mfaToken",
            "signature",   // SDK addition (allowed by the spec): a URL secret name, masked in bodies too
        };

        /// <summary>Query parameters whose value is logged as <c>***</c>.</summary>
        private static readonly HashSet<string> SecretUrlParams = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "access_token", "refresh_token", "id_token", "token", "code", "code_verifier",
            "client_secret", "password", "api_key", "signature",
        };

        /// <summary>Headers whose whole value is logged as <c>***</c>.</summary>
        private static readonly HashSet<string> SecretHeaders = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Proxy-Authorization", "Cookie", "Set-Cookie", "X-Api-Key", "X-Auth-Token",
        };

        /// <summary>The redactor with only the built-in body keys.</summary>
        public static readonly LogRedactor Default = new LogRedactor(null);

        private readonly HashSet<string> bodyKeys = new HashSet<string>(StringComparer.Ordinal);

        /// <param name="extraBodyKeys">Consumer keys (<c>log_redact_keys</c>), added to the built-in list.</param>
        public LogRedactor(IEnumerable<string> extraBodyKeys)
        {
            foreach (var k in BuiltInBodyKeys) bodyKeys.Add(NormalizeKey(k));
            if (extraBodyKeys != null)
                foreach (var k in extraBodyKeys)
                    if (!string.IsNullOrWhiteSpace(k)) bodyKeys.Add(NormalizeKey(k.Trim()));
        }

        /// <summary>Key comparison form: case-insensitive, ignoring '_' and '-'.</summary>
        private static string NormalizeKey(string key) => key.Replace("_", "").Replace("-", "").ToLowerInvariant();

        /// <summary>Logged form of one header value: <c>Bearer ***</c> / <c>Basic ***</c> for Authorization, <c>***</c> for the secret headers.</summary>
        public static string RedactHeaderValue(string name, string value)
        {
            if (string.Equals(name, "Authorization", StringComparison.OrdinalIgnoreCase))
            {
                var v = value ?? "";
                int sp = v.IndexOf(' ');
                if (sp <= 0) return "***";
                var scheme = v.Substring(0, sp);
                if (string.Equals(scheme, "Bearer", StringComparison.OrdinalIgnoreCase)) return "Bearer ***";
                if (string.Equals(scheme, "Basic", StringComparison.OrdinalIgnoreCase)) return "Basic ***";
                return "***";
            }
            if (SecretHeaders.Contains(name)) return "***";
            return value;
        }

        /// <summary>Logged form of a header set: <c>Name=value, Name=value</c>, values redacted.</summary>
        public static string RedactHeaders(IEnumerable<KeyValuePair<string, string>> headers)
        {
            var sb = new StringBuilder();
            foreach (var kv in headers)
            {
                if (sb.Length > 0) sb.Append(", ");
                sb.Append(kv.Key).Append('=').Append(RedactHeaderValue(kv.Key, kv.Value));
            }
            return sb.ToString();
        }

        /// <summary>URL with the secret query values replaced by <c>***</c> and the fragment dropped.</summary>
        public static string RedactUrl(string url)
        {
            if (string.IsNullOrEmpty(url)) return url;
            int hash = url.IndexOf('#');
            if (hash >= 0) url = url.Substring(0, hash);
            int q = url.IndexOf('?');
            if (q < 0) return url;

            var sb = new StringBuilder(url.Length);
            sb.Append(url, 0, q + 1);
            var pairs = url.Substring(q + 1).Split('&');
            for (int i = 0; i < pairs.Length; i++)
            {
                if (i > 0) sb.Append('&');
                var pair = pairs[i];
                int eq = pair.IndexOf('=');
                var rawKey = eq >= 0 ? pair.Substring(0, eq) : pair;
                if (SecretUrlParams.Contains(DecodeFormComponent(rawKey)))
                    sb.Append(rawKey).Append("=***");
                else
                    sb.Append(pair);
            }
            return sb.ToString();
        }

        // A URL inside free text: any scheme ("<scheme>://" then non-space, non-quote characters). The scheme is
        // checked against the web schemes below, so non-web URLs in text are left as they are.
        private static readonly Regex UrlInText = new Regex(
            @"(?<![A-Za-z0-9+.\-])([A-Za-z][A-Za-z0-9+.\-]*)://[^\s""'<>]*",
            RegexOptions.CultureInvariant);

        private static readonly HashSet<string> WebSchemes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "http", "https", "ws", "wss",
        };

        // Punctuation that usually ends a sentence rather than a URL; kept out of the redacted URL.
        private const string TrailingPunctuation = ".,;:!?)]}";

        /// <summary>
        /// Free text (an exception message, a reason) with every http/https/ws/wss URL in it redacted as
        /// <see cref="RedactUrl"/> does: secret query values become <c>***</c>, the fragment is dropped.
        /// Null or empty text is returned unchanged.
        /// </summary>
        public static string RedactText(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            return UrlInText.Replace(text, m =>
            {
                if (!WebSchemes.Contains(m.Groups[1].Value)) return m.Value;
                var url = m.Value;
                int end = url.Length;
                while (end > 0 && TrailingPunctuation.IndexOf(url[end - 1]) >= 0) end--;
                return RedactUrl(url.Substring(0, end)) + url.Substring(end);
            });
        }

        /// <summary>
        /// True when the URL path contains <c>/oauth/</c> or <c>/logout</c>: those bodies are never logged,
        /// only their byte count.
        /// </summary>
        public static bool IsBodyNeverLoggedUrl(string url)
        {
            var path = UrlPath(url);
            return path.IndexOf("/oauth/", StringComparison.OrdinalIgnoreCase) >= 0
                || path.IndexOf("/logout", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static string UrlPath(string url)
        {
            if (string.IsNullOrEmpty(url)) return "";
            int end = url.IndexOfAny(new[] { '?', '#' });
            if (end >= 0) url = url.Substring(0, end);
            int scheme = url.IndexOf("://", StringComparison.Ordinal);
            if (scheme >= 0)
            {
                int slash = url.IndexOf('/', scheme + 3);
                url = slash >= 0 ? url.Substring(slash) : "";
            }
            return url;
        }

        /// <summary>Lower-case media type without parameters ("application/json"), or "" when absent.</summary>
        public static string MediaType(string contentType)
        {
            if (string.IsNullOrEmpty(contentType)) return "";
            int semi = contentType.IndexOf(';');
            var mt = semi >= 0 ? contentType.Substring(0, semi) : contentType;
            return mt.Trim().ToLowerInvariant();
        }

        /// <summary>
        /// Logged form of a body. Returns "" for an empty body. Never returns raw bytes: a body is logged only as
        /// redacted JSON or form text (capped at <see cref="MaxBodyLogBytes"/>), or as a byte-count placeholder.
        /// </summary>
        /// <param name="body">The body bytes (request or response).</param>
        /// <param name="contentType">The Content-Type header value, or null.</param>
        /// <param name="url">The request URL (its path decides the never-logged rule).</param>
        public string BodyForLog(byte[] body, string contentType, string url)
        {
            if (body == null || body.Length == 0) return "";
            int total = body.Length;
            if (IsBodyNeverLoggedUrl(url)) return "<" + total + " bytes>";

            var mt = MediaType(contentType);
            bool isJson = mt == "application/json" || mt.EndsWith("+json", StringComparison.Ordinal);
            bool isForm = mt == "application/x-www-form-urlencoded";
            if (!isJson && !isForm)
                return "<" + total + " bytes, " + (mt.Length == 0 ? "no content-type" : mt) + ">";

            string text;
            try
            {
                text = isJson ? RedactJson(body) : RedactForm(body);
            }
            catch (Exception)
            {
                // Fail safe: anything that cannot be parsed to be redacted is never logged raw.
                return "<" + total + " bytes, unparsed>";
            }
            return Cap(text, total);
        }

        private static string Decode(byte[] body)
        {
            var text = Encoding.UTF8.GetString(body);
            return text.Length > 0 && text[0] == '﻿' ? text.Substring(1) : text;
        }

        private string RedactJson(byte[] body)
        {
            var text = Decode(body);
            using (var reader = new JsonTextReader(new StringReader(text)) { DateParseHandling = DateParseHandling.None })
            {
                var token = JToken.ReadFrom(reader);
                if (reader.Read() && reader.TokenType != JsonToken.Comment && reader.TokenType != JsonToken.None)
                    throw new JsonReaderException("trailing content");
                MaskJson(token);
                return token.ToString(Formatting.None);
            }
        }

        private void MaskJson(JToken token)
        {
            if (token is JObject obj)
            {
                foreach (var prop in new List<JProperty>(obj.Properties()))
                {
                    if (bodyKeys.Contains(NormalizeKey(prop.Name))) prop.Value = new JValue("***");
                    else MaskJson(prop.Value);
                }
            }
            else if (token is JArray arr)
            {
                foreach (var item in arr) MaskJson(item);
            }
        }

        private string RedactForm(byte[] body)
        {
            var text = Decode(body);
            var pairs = text.Split('&');
            var sb = new StringBuilder(text.Length);
            for (int i = 0; i < pairs.Length; i++)
            {
                if (i > 0) sb.Append('&');
                var pair = pairs[i];
                int eq = pair.IndexOf('=');
                if (eq < 0)
                {
                    sb.Append(pair);
                    continue;
                }
                var key = DecodeFormComponent(pair.Substring(0, eq));
                if (bodyKeys.Contains(NormalizeKey(key))) sb.Append(pair, 0, eq + 1).Append("***");
                else sb.Append(pair);
            }
            return sb.ToString();
        }

        private static string DecodeFormComponent(string s) => Uri.UnescapeDataString(s.Replace('+', ' '));

        /// <summary>Caps the logged text at <see cref="MaxBodyLogBytes"/> bytes, cutting on a UTF-8 character boundary.</summary>
        private static string Cap(string text, int total)
        {
            var bytes = Encoding.UTF8.GetBytes(text);
            if (bytes.Length <= MaxBodyLogBytes) return text;
            int cut = MaxBodyLogBytes;
            while (cut > 0 && (bytes[cut] & 0xC0) == 0x80) cut--;
            return Encoding.UTF8.GetString(bytes, 0, cut) + "...(truncated, " + total + " bytes)";
        }
    }
}
