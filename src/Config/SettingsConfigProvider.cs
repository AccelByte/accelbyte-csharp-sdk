// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System.Collections.Generic;

namespace AccelByte.SDK
{
    /// <summary>
    /// <see cref="IConfigProvider"/> over settings loaded by <see cref="SettingsLoader"/>.
    /// Env vars and CLI args are already part of the resolved settings, so do not wrap this in
    /// <see cref="CommandLineConfigProvider"/>. <see cref="SetEnvironment"/> re-resolves the slot.
    /// </summary>
    public sealed class SettingsConfigProvider : IConfigProvider, ISdkSettingsProvider
    {
        private readonly SdkSettingsSource source;
        private readonly bool validate;
        private readonly string sdkVersion;
        private readonly object gate = new object();
        private volatile SdkSettings settings;
        private readonly Dictionary<string, ConfigUpdateListener> listeners = new Dictionary<string, ConfigUpdateListener>();

        internal SettingsConfigProvider(SdkSettingsSource source, SdkEnvironment? initialCodeEnv, bool validate, string sdkVersion = null)
        {
            this.source = source;
            this.validate = validate;
            this.sdkVersion = sdkVersion;
            settings = source.Resolve(initialCodeEnv, validate);
        }

        public SdkSettings Settings => settings;

        public string BaseURL()            => settings.BaseUrl;
        public string ClientID()           => settings.ClientId;
        public string ClientSecret()       => settings.ClientSecret;
        public string Namespace()          => settings.Namespace;
        public string PublisherNamespace() => settings.PublisherNamespace;
        public string RedirectURI()        => settings.RedirectUri;
        public string GameClientVersion()  => settings.GameClientVersion;
        public string SDKVersion()         => sdkVersion ?? SdkVersionUtil.Version;

        public SdkEnvironment GetEnvironment() => settings.Environment;

        public void SetEnvironment(SdkEnvironment env)
        {
            ConfigUpdateListener[] snapshot;
            lock (gate)
            {
                // Resolve first: if the new slot fails validation the provider keeps its previous state.
                var next = source.Resolve(env, validate);
                settings = next;
                lock (listeners)
                {
                    snapshot = new ConfigUpdateListener[listeners.Count];
                    listeners.Values.CopyTo(snapshot, 0);
                }
            }
            foreach (var fn in snapshot) fn?.Invoke(env);
        }

        public void AddConfigListener(string id, ConfigUpdateListener fn)
        {
            lock (listeners) { listeners[id] = fn; }
        }

        public void RemoveConfigListener(string id)
        {
            lock (listeners) { listeners.Remove(id); }
        }
    }
}
