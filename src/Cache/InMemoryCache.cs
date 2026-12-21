// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Collections.Generic;

namespace AccelByte.SDK
{
    /// <summary>
    /// In-memory <see cref="ICacheManager"/>: bounded (least recently used entries are evicted first) and
    /// TTL-aware. The bound is the <c>http_cache_max_entries</c> setting (default 512).
    /// </summary>
    public class InMemoryCache : ICacheManager
    {
        public const int DefaultMaxEntries = 512;

        private readonly object syncLock = new object();
        private readonly int maxEntries;

        private class Entry
        {
            public string Key;
            public byte[] Value;
            public DateTime ExpiresAt; // DateTime.MaxValue means no expiry
        }

        private readonly Dictionary<string, LinkedListNode<Entry>> store = new Dictionary<string, LinkedListNode<Entry>>();
        // Most recently used first.
        private readonly LinkedList<Entry> recency = new LinkedList<Entry>();

        public InMemoryCache(int maxEntries = DefaultMaxEntries)
        {
            this.maxEntries = maxEntries > 0 ? maxEntries : DefaultMaxEntries;
        }

        public byte[] Get(string key)
        {
            lock (syncLock)
            {
                if (!store.TryGetValue(key, out var node)) return null;
                var entry = node.Value;
                if (entry.ExpiresAt != DateTime.MaxValue && DateTime.UtcNow >= entry.ExpiresAt)
                {
                    RemoveNode(node);
                    return null;
                }
                recency.Remove(node);
                recency.AddFirst(node);
                return entry.Value;
            }
        }

        public void Set(string key, byte[] value, TimeSpan ttl)
        {
            lock (syncLock)
            {
                if (store.TryGetValue(key, out var existing)) RemoveNode(existing);
                var node = new LinkedListNode<Entry>(new Entry
                {
                    Key = key,
                    Value = value,
                    ExpiresAt = ttl == TimeSpan.Zero ? DateTime.MaxValue : DateTime.UtcNow.Add(ttl)
                });
                recency.AddFirst(node);
                store[key] = node;
                while (store.Count > maxEntries && recency.Last != null) RemoveNode(recency.Last);
            }
        }

        public void Remove(string key)
        {
            lock (syncLock)
            {
                if (store.TryGetValue(key, out var node)) RemoveNode(node);
            }
        }

        public void Clear()
        {
            lock (syncLock)
            {
                store.Clear();
                recency.Clear();
            }
        }

        public bool Has(string key) => Get(key) != null;

        public int Size()
        {
            lock (syncLock)
            {
                var now = DateTime.UtcNow;
                var count = 0;
                foreach (var entry in recency)
                    if (entry.ExpiresAt == DateTime.MaxValue || now < entry.ExpiresAt)
                        count++;
                return count;
            }
        }

        private void RemoveNode(LinkedListNode<Entry> node)
        {
            recency.Remove(node);
            store.Remove(node.Value.Key);
        }
    }
}
