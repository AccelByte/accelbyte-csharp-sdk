// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Collections.Generic;

namespace AccelByte.SDK.Auth
{
    /// <summary>
    /// Permission matching: a port of Go SDK v0.87.1 validatePermissions / replaceResource with one deliberate change,
    /// the action must be fully granted (wanted != 0 and (granted and wanted) == wanted), also for a lone "*" resource.
    /// </summary>
    public static class PermissionMatcher
    {
        /// <summary>Substitutes {namespace} and {userId}; an empty value leaves the placeholder untouched.</summary>
        public static string ReplaceResource(string resource, string ns, string userId)
        {
            if (!string.IsNullOrEmpty(ns)) resource = resource.Replace("{namespace}", ns);
            if (!string.IsNullOrEmpty(userId)) resource = resource.Replace("{userId}", userId);
            return resource;
        }

        /// <summary>True when wanted is not 0 and every wanted bit is granted.</summary>
        public static bool ActionGranted(long granted, long wanted) => wanted != 0 && (granted & wanted) == wanted;

        /// <summary>Whether any granted permission covers <paramref name="resource"/> with <paramref name="action"/>.</summary>
        /// <param name="perms">Granted permissions, placeholders already filled.</param>
        /// <param name="resource">Requested resource, placeholders already filled.</param>
        /// <param name="action">Requested action bitmask.</param>
        /// <param name="ctxs">Namespace to context, for the studio- prefix rule (type compared case-insensitively).</param>
        public static bool Matches(IEnumerable<Permission> perms, string resource, long action,
            IReadOnlyDictionary<string, NamespaceContext> ctxs)
        {
            var required = resource.Split(':');
            foreach (var p in perms)
            {
                var has = p.Resource.Split(':');
                int hl = has.Length, rl = required.Length;
                int minLen = Math.Min(hl, rl);
                bool mismatch = false;
                for (int i = 0; i < minLen; i++)
                {
                    string s1 = has[i], s2 = required[i];
                    if (s1 == s2 || s1 == "*") continue;
                    if (s1.EndsWith("-", StringComparison.Ordinal) && i > 0 && has[i - 1] == "NAMESPACE")
                    {
                        if (s2.Contains("-"))
                        {
                            if (s2.Split('-').Length == 2 && s2.StartsWith(s1, StringComparison.Ordinal)) continue;
                        }
                        if (s1 == s2 + "-") continue;
                        if (ctxs != null && ctxs.TryGetValue(s2, out var c) && c != null
                            && string.Equals(c.Type, "game", StringComparison.OrdinalIgnoreCase)
                            && c.StudioNamespace.Length > 0
                            && s1.StartsWith(c.StudioNamespace, StringComparison.Ordinal)) continue;
                    }
                    mismatch = true;
                    break;
                }
                if (mismatch) continue;
                if (hl < rl)
                {
                    if (has[hl - 1] != "*") continue;
                    if (hl < 2)
                    {
                        if (ActionGranted(p.Action, action)) return true;
                        continue;
                    }
                    var seg = has[hl - 2];
                    if (seg == "NAMESPACE" || seg == "USER") continue;
                }
                else if (hl > rl)
                {
                    bool ok = true;
                    for (int i = rl; i < hl; i++)
                        if (has[i] != "*") { ok = false; break; }
                    if (!ok) continue;
                }
                if (ActionGranted(p.Action, action)) return true;
            }
            return false;
        }
    }
}
