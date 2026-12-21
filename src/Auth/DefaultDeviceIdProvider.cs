// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.IO;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Text;

namespace AccelByte.SDK
{
    /// <summary>
    /// Device ID provider (Swappable-Interfaces section 10). Fallback chain, first non-empty wins:
    ///   1. (engine device ID: not applicable in pure C#)
    ///   2. Previously persisted ID read from <paramref name="persistencePath"/>
    ///   3. HMAC-SHA1 (key = UTF-8 of the publisher namespace, falling back to the namespace, then one zero byte)
    ///      of the lowest hardware address among the non-loopback interfaces that are up, lower-case hex without
    ///      separators. The result is persisted at the level 2 path.
    ///   4. New random GUID, persisted at the level 2 path.
    /// The raw MAC address is never persisted, logged or returned.
    /// </summary>
    public class DefaultDeviceIdProvider : IDeviceIdProvider
    {
        private readonly string persistencePath;
        private readonly string hmacKey;
        private readonly object gate = new object();
        private string cached;

        /// <param name="persistencePath">
        /// File path where the device ID is persisted.
        /// Default: &lt;user profile&gt;/.accelbyte/device_id (falls back to %LocalApplicationData%/AccelByte/device_id
        /// only when the user profile folder is empty).
        /// </param>
        /// <param name="publisherNamespace">HMAC key for the MAC-derived ID. Empty falls back to <paramref name="fallbackNamespace"/>.</param>
        /// <param name="fallbackNamespace">Used as the HMAC key when <paramref name="publisherNamespace"/> is empty.</param>
        public DefaultDeviceIdProvider(string persistencePath = null, string publisherNamespace = null, string fallbackNamespace = null)
        {
            this.persistencePath = persistencePath ?? DefaultPersistencePath();
            this.hmacKey = !string.IsNullOrEmpty(publisherNamespace) ? publisherNamespace : (fallbackNamespace ?? "");
        }

        /// <summary>Default persistence path: &lt;user profile&gt;/.accelbyte/device_id (Swappable-Interfaces section 10).</summary>
        internal static string DefaultPersistencePath()
        {
            var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            if (!string.IsNullOrEmpty(home))
                return Path.Combine(home, ".accelbyte", "device_id");
            return Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "AccelByte", "device_id");
        }

        public string GetDeviceId()
        {
            lock (gate)
            {
                if (cached != null) return cached;
                cached = Resolve();
                return cached;
            }
        }

        private string Resolve()
        {
            // Level 2: previously persisted ID
            var stored = ReadPersisted();
            if (!string.IsNullOrEmpty(stored)) return stored;

            // Level 3: HMAC of the lowest MAC. Level 4: new GUID. Either result is persisted for next time.
            var mac = GetLowestMacAddress();
            var id = mac != null ? HmacSha1Hex(mac, hmacKey) : Guid.NewGuid().ToString("N");
            Persist(id);
            return id;
        }

        private string ReadPersisted()
        {
            try
            {
                if (File.Exists(persistencePath))
                {
                    var s = File.ReadAllText(persistencePath).Trim();
                    if (s.Length > 0) return s;
                }
            }
            catch { /* file unreadable: fall through */ }
            return null;
        }

        private void Persist(string id)
        {
            try
            {
                var dir = Path.GetDirectoryName(persistencePath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                    Directory.CreateDirectory(dir);
                File.WriteAllText(persistencePath, id);
            }
            catch { /* can't persist: ID stable only for this process */ }
        }

        /// <summary>HMAC-SHA1 of <paramref name="message"/> keyed with <paramref name="key"/>, lower-case hex.</summary>
        internal static string HmacSha1Hex(string message, string key)
        {
            // An unset key falls back to one zero byte (same as the other SDKs).
            var keyBytes = string.IsNullOrEmpty(key) ? new byte[] { 0 } : Encoding.UTF8.GetBytes(key);
            using (var hmac = new HMACSHA1(keyBytes))
            {
                var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(message));
                var sb = new StringBuilder(hash.Length * 2);
                foreach (var b in hash) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        /// <summary>Lowest hardware address (lower-case hex, no separators) among non-loopback interfaces that are up.</summary>
        private static string GetLowestMacAddress()
        {
            try
            {
                string lowest = null;
                foreach (var nic in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (nic.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;
                    if (nic.OperationalStatus != OperationalStatus.Up) continue;
                    // PhysicalAddress.ToString() is upper-case hex without separators.
                    var raw = nic.GetPhysicalAddress()?.ToString();
                    if (string.IsNullOrEmpty(raw) || raw.Trim('0').Length == 0) continue;
                    var mac = raw.ToLowerInvariant();
                    if (lowest == null || string.CompareOrdinal(mac, lowest) < 0) lowest = mac;
                }
                return lowest;
            }
            catch { /* NetworkInterface unavailable on this platform */ }
            return null;
        }
    }
}
