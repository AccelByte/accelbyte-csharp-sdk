// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Collections.Generic;

namespace AccelByte.SDK
{
    /// <summary>
    /// Typed pub-sub bus. Subscribe returns a ScopedSub&lt;T&gt; — dispose it to unsubscribe.
    /// Thread-safe: concurrent Subscribe/Dispose and Publish are safe.
    /// </summary>
    public class EventBus<T>
    {
        private readonly object busLock = new object();
        private readonly Dictionary<int, Action<T>> subs = new Dictionary<int, Action<T>>();
        private int nextId;

        public ScopedSub<T> Subscribe(Action<T> handler)
        {
            if (handler == null) throw new ArgumentNullException(nameof(handler));
            int id;
            lock (busLock)
            {
                id = nextId++;
                subs[id] = handler;
            }
            return new ScopedSub<T>(() =>
            {
                lock (busLock)
                {
                    subs.Remove(id);
                }
            });
        }

        // Public so generated service assemblies (separate from Core) can raise events.
        public void Publish(T value)
        {
            Action<T>[] snapshot;
            lock (busLock)
            {
                if (subs.Count == 0) return;
                snapshot = new Action<T>[subs.Count];
                subs.Values.CopyTo(snapshot, 0);
            }
            foreach (var handler in snapshot)
            {
                try
                {
                    handler(value);
                }
                catch (System.Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[EventBus] subscriber threw: {AccelByte.SDK.LogRedactor.RedactText(ex.Message)}");
                }
            }
        }
    }
}
