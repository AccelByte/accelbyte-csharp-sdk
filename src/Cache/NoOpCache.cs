// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;

namespace AccelByte.SDK
{
    public class NoOpCache : ICacheManager
    {
        public byte[] Get(string key) => null;
        public void Set(string key, byte[] value, TimeSpan ttl) { }
        public void Remove(string key) { }
        public void Clear() { }
        public bool Has(string key) => false;
        public int Size() => 0;
    }
}
