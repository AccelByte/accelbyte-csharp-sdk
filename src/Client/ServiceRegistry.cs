// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Collections.Generic;

namespace AccelByte.SDK
{
    internal class ServiceRegistry
    {
        private readonly Dictionary<Type, Func<IAccelByteInstance, object>> factories
            = new Dictionary<Type, Func<IAccelByteInstance, object>>();

        private readonly Dictionary<Type, object> instances
            = new Dictionary<Type, object>();

        private readonly object registryLock = new object();

        internal void RegisterByType(Type type, Func<IAccelByteInstance, object> factory)
        {
            lock (registryLock)
            {
                if (!instances.ContainsKey(type))
                    factories[type] = factory;
            }
        }

        internal void Register<T>(Func<IAccelByteInstance, T> factory) where T : class, IAccelByteService
        {
            var type = typeof(T);
            lock (registryLock)
            {
                if (instances.ContainsKey(type))
                {
                    return;
                }
                factories[type] = (sdk) => factory(sdk);
            }
        }

        internal T Get<T>(IAccelByteInstance sdk) where T : class, IAccelByteService
        {
            var type = typeof(T);
            Func<IAccelByteInstance, object> factory;

            lock (registryLock)
            {
                if (instances.TryGetValue(type, out var existing))
                {
                    return (T)existing;
                }
                if (!factories.TryGetValue(type, out factory))
                {
                    // No factory registered — fall back to reflection (pure .NET path).
                    // IL2CPP consumers (Unity adapter) must pre-register via WithService<T>()
                    // or RegisterService<T>() to avoid reaching this branch.
                    factory = (s) => Activator.CreateInstance(type, s);
                    factories[type] = factory;
                }
            }

            var instance = (T)factory(sdk);

            lock (registryLock)
            {
                if (!instances.ContainsKey(type))
                {
                    instances[type] = instance;
                }
                return (T)instances[type];
            }
        }
    }
}
