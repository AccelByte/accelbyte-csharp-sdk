// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;

namespace AccelByte.SDK
{
    public interface ICacheManager
    {
        byte[] Get(string key);
        void Set(string key, byte[] value, TimeSpan ttl);
        void Remove(string key);
        void Clear();
        bool Has(string key);
        int Size();
    }
}
