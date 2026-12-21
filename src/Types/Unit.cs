// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

namespace AccelByte.SDK
{
    /// <summary>
    /// Empty value type — used as the payload of lifecycle event buses
    /// (OnConnect, OnDisconnect) where the event itself is the signal.
    /// </summary>
    public readonly struct Unit
    {
        public static readonly Unit Value = default;
    }
}
