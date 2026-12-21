// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;

namespace AccelByte.SDK
{
    /// <summary>
    /// RAII subscription handle. Call Dispose() (or use `using`) to unsubscribe.
    /// Implementing as a struct avoids a heap allocation per subscription.
    /// </summary>
    /// <remarks>
    /// Do not copy this struct — only the copy that has Dispose() called will
    /// unsubscribe. Use `using var sub = bus.Subscribe(...)` or
    /// `using (bus.Subscribe(...)) { ... }` for safe automatic cleanup.
    /// </remarks>
    public struct ScopedSub<T> : IDisposable
    {
        private Action unsubscribe;

        internal ScopedSub(Action unsubscribeAction)
        {
            unsubscribe = unsubscribeAction;
        }

        public void Dispose()
        {
            unsubscribe?.Invoke();
            unsubscribe = null;
        }
    }
}
