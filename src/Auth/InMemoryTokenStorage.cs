// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Collections.Generic;

namespace AccelByte.SDK
{
    /// <summary>
    /// Default token storage: a process-local, thread-safe map. Tokens live for the process only
    /// and are never written to disk. Each instance has its own map (instances do not share data).
    /// Persistence to disk is opt-in via AccelByteConfig.WithTokenStorage().
    /// </summary>
    public class InMemoryTokenStorage : ITokenStorage
    {
        private readonly object gate = new object();
        private readonly Dictionary<string, StoredTokenData> entries = new Dictionary<string, StoredTokenData>(StringComparer.Ordinal);

        public void Save(string key, StoredTokenData data)
        {
            if (key == null || data == null) return;
            var copy = Copy(data);
            lock (gate) entries[key] = copy;
        }

        public StoredTokenData Load(string key)
        {
            if (key == null) return null;
            StoredTokenData found;
            lock (gate)
            {
                if (!entries.TryGetValue(key, out found)) return null;
            }
            return Copy(found);
        }

        public void Delete(string key)
        {
            if (key == null) return;
            lock (gate) entries.Remove(key);
        }

        // Copies on the way in and out so a caller cannot mutate the stored entry.
        private static StoredTokenData Copy(StoredTokenData d) =>
            new StoredTokenData { EncodedRefreshToken = d.EncodedRefreshToken, ExpiresAt = d.ExpiresAt };
    }
}
