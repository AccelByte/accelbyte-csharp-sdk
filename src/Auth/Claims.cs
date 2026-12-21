// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace AccelByte.SDK.Auth
{
    /// <summary>Result of <see cref="Claims.ParseAccessToken"/>.</summary>
    public abstract class ClaimsParseResult
    {
        private ClaimsParseResult() { }

        public sealed class Ok : ClaimsParseResult
        {
            public Claims Claims { get; }
            public Ok(Claims claims) { Claims = claims; }
        }

        /// <summary>Empty, not three parts, bad base64, non-JSON or non-object payload, or a wrongly typed claim.</summary>
        public sealed class Failed : ClaimsParseResult
        {
            public string Reason { get; }
            public Failed(string reason) { Reason = reason; }
        }
    }

    /// <summary>Decoded access token payload. Absent or null claims are empty strings, zero or empty lists.</summary>
    public sealed class Claims
    {
        public string Namespace { get; }
        public string ParentNamespace { get; }
        /// <summary><c>sub</c>: user id; empty for client-credentials tokens.</summary>
        public string Subject { get; }
        public string Jti { get; }
        /// <summary><c>iat</c>, epoch seconds.</summary>
        public long IssuedAt { get; }
        /// <summary><c>exp</c>, epoch seconds.</summary>
        public long ExpiresAt { get; }
        public IReadOnlyList<string> Roles { get; }
        public IReadOnlyList<Permission> Permissions { get; }
        /// <summary>
        /// True when the payload object has the key <c>permissions</c> at all; a null value counts as present. IAM omits
        /// the claim on refresh and ID tokens, and always includes it on access tokens (null for delegated tokens).
        /// </summary>
        public bool HasPermissionsClaim { get; }
        public IReadOnlyList<NamespaceRole> NamespaceRoles { get; }
        public string ExtendNamespace { get; }
        public string Scope { get; }
        public string ClientId { get; }
        public string Issuer { get; }
        /// <summary><c>aud</c>, a string or a list on the wire.</summary>
        public IReadOnlyList<string> Audience { get; }

        private Claims(string ns, string parent, string sub, string jti, long iat, long exp,
            IReadOnlyList<string> roles, IReadOnlyList<Permission> perms, bool hasPerms, IReadOnlyList<NamespaceRole> nsRoles,
            string extend, string scope, string clientId, string iss, IReadOnlyList<string> aud)
        {
            Namespace = ns; ParentNamespace = parent; Subject = sub; Jti = jti; IssuedAt = iat; ExpiresAt = exp;
            Roles = roles; Permissions = perms; HasPermissionsClaim = hasPerms; NamespaceRoles = nsRoles; ExtendNamespace = extend; Scope = scope;
            ClientId = clientId; Issuer = iss; Audience = aud;
        }

        /// <summary>Decodes the payload of a JWT without verifying the signature. Never throws.</summary>
        public static ClaimsParseResult ParseAccessToken(string token)
        {
            try
            {
                if (token == null) return new ClaimsParseResult.Failed("access token: null");
                var parts = token.Split('.');
                if (parts.Length != 3) return new ClaimsParseResult.Failed("access token: expected 3 dot-separated parts");
                var json = new UTF8Encoding(false, true).GetString(Base64UrlDecode(parts[1]));
                return new ClaimsParseResult.Ok(FromJson(json));
            }
            catch (Exception e)
            {
                return new ClaimsParseResult.Failed("access token: " + e.Message);
            }
        }

        private static byte[] Base64UrlDecode(string s)
        {
            string p = s.TrimEnd('=').Replace('-', '+').Replace('_', '/');
            switch (p.Length % 4)
            {
                case 0: break;
                case 2: p += "=="; break;
                case 3: p += "="; break;
                default: throw new FormatException("invalid base64url length");
            }
            return Convert.FromBase64String(p);
        }

        /// <summary>
        /// Builds claims from a decoded JSON payload (for example <see cref="JwtClaims.PayloadJson"/>). Field lookup is
        /// exact-case, as in <see cref="JwtValidator"/>.
        /// </summary>
        /// <exception cref="FormatException">The payload is not a JSON object or a claim has the wrong type.</exception>
        public static Claims FromJson(string json)
        {
            JToken root;
            try
            {
                using (var sr = new StringReader(json))
                using (var reader = new JsonTextReader(sr) { DateParseHandling = DateParseHandling.None })
                {
                    root = JToken.ReadFrom(reader);
                    while (reader.Read())
                    {
                        if (reader.TokenType != JsonToken.Comment)
                            throw new FormatException("trailing content after JSON value");
                    }
                }
            }
            catch (JsonException e)
            {
                throw new FormatException("payload is not valid JSON: " + e.Message);
            }
            if (!(root is JObject m)) throw new FormatException("payload is not a JSON object");

            var aud = Get(m, "aud");
            var audience = new List<string>();
            if (aud == null || aud.Type == JTokenType.Null) { }
            else if (aud.Type == JTokenType.String) audience.Add((string)aud);
            else if (aud is JArray ja)
            {
                foreach (var a in ja)
                {
                    if (a.Type != JTokenType.String) throw new FormatException("claim 'aud' is neither a string nor an array of strings");
                    audience.Add((string)a);
                }
            }
            else throw new FormatException("claim 'aud' is neither a string nor an array of strings");

            // Key presence, exact case (like every other claim lookup here); a null value is present.
            bool hasPerms = m.TryGetValue("permissions", StringComparison.Ordinal, out _);
            var perms = new List<Permission>();
            foreach (var p in ObjList(m, "permissions")) perms.Add(new Permission(Str(p, "Resource"), Integer(p, "Action", false)));
            var nsRoles = new List<NamespaceRole>();
            foreach (var r in ObjList(m, "namespace_roles")) nsRoles.Add(new NamespaceRole(Str(r, "roleId"), Str(r, "namespace")));

            return new Claims(
                Str(m, "namespace"), Str(m, "parent_namespace"), Str(m, "sub"), Str(m, "jti"),
                Integer(m, "iat", true), Integer(m, "exp", true),
                StrList(m, "roles"), perms.AsReadOnly(), hasPerms, nsRoles.AsReadOnly(),
                Str(m, "extend_namespace"), Str(m, "scope"), Str(m, "client_id"), Str(m, "iss"), audience.AsReadOnly());
        }

        private static JToken Get(JObject obj, string name)
        {
            // Exact case only, like JwtValidator (exp/iat): the verified times and these claims must be the same keys.
            return obj.TryGetValue(name, StringComparison.Ordinal, out var exact) ? exact : null;
        }

        private static string Str(JObject obj, string name)
        {
            var v = Get(obj, name);
            if (v == null || v.Type == JTokenType.Null) return "";
            if (v.Type != JTokenType.String) throw new FormatException("claim '" + name + "' is not a string");
            return (string)v;
        }

        private static long Integer(JObject obj, string name, bool allowFloat)
        {
            var v = Get(obj, name);
            if (v == null || v.Type == JTokenType.Null) return 0;
            if (v.Type == JTokenType.Integer)
            {
                var val = ((JValue)v).Value;
                if (val is BigInteger b)
                {
                    if (b > long.MaxValue || b < long.MinValue) throw new FormatException("claim '" + name + "' is out of range");
                    return (long)b;
                }
                return Convert.ToInt64(val);
            }
            if (allowFloat && v.Type == JTokenType.Float)
            {
                double d = Convert.ToDouble(((JValue)v).Value);
                if (double.IsNaN(d) || double.IsInfinity(d) || d >= 9.223372036854775807E18 || d <= -9.223372036854775808E18)
                    throw new FormatException("claim '" + name + "' is out of range");
                return (long)d;
            }
            throw new FormatException("claim '" + name + "' is not a number");
        }

        private static JArray List(JObject obj, string name)
        {
            var v = Get(obj, name);
            if (v == null || v.Type == JTokenType.Null) return new JArray();
            if (!(v is JArray a)) throw new FormatException("claim '" + name + "' is not an array");
            return a;
        }

        private static IReadOnlyList<string> StrList(JObject obj, string name)
        {
            var o = new List<string>();
            foreach (var e in List(obj, name))
            {
                if (e.Type != JTokenType.String) throw new FormatException("claim '" + name + "' is not an array of strings");
                o.Add((string)e);
            }
            return o.AsReadOnly();
        }

        private static List<JObject> ObjList(JObject obj, string name)
        {
            var o = new List<JObject>();
            foreach (var e in List(obj, name))
            {
                if (e.Type == JTokenType.Null) o.Add(new JObject());
                else if (e is JObject jo) o.Add(jo);
                else throw new FormatException("claim '" + name + "' has a non-object entry");
            }
            return o;
        }
    }
}
