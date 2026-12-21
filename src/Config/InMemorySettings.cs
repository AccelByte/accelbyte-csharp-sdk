// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System.Collections.Generic;

namespace AccelByte.SDK
{
    public class InMemorySettings : IConfigProvider
    {
        private string baseURL;
        private string clientID;
        private string clientSecret;
        private string sdkNamespace;
        private string publisherNamespace;
        private string redirectURI;
        private string gameClientVersion;
        private string sdkVersion;
        private SdkEnvironment env = SdkEnvironment.Default;
        private readonly Dictionary<string, ConfigUpdateListener> listeners = new Dictionary<string, ConfigUpdateListener>();

        public InMemorySettings(
            string baseURL = "",
            string clientID = "",
            string clientSecret = "",
            string ns = "",
            string publisherNamespace = "",
            string redirectURI = "",
            string gameClientVersion = "0.0.0",
            string sdkVersion = null)
        {
            this.baseURL = baseURL;
            this.clientID = clientID;
            this.clientSecret = clientSecret;
            sdkNamespace = ns;
            this.publisherNamespace = publisherNamespace;
            this.redirectURI = redirectURI;
            this.gameClientVersion = gameClientVersion;
            this.sdkVersion = sdkVersion;
        }

        public string BaseURL()            => baseURL;
        public string ClientID()           => clientID;
        public string ClientSecret()       => clientSecret;
        public string Namespace()          => sdkNamespace;
        /// <summary>Falls back to the namespace when no publisher namespace is set (Settings-Spec).</summary>
        public string PublisherNamespace() => string.IsNullOrEmpty(publisherNamespace) ? sdkNamespace : publisherNamespace;
        public string RedirectURI()        => redirectURI;
        public string GameClientVersion()  => gameClientVersion;
        public string SDKVersion()         => string.IsNullOrEmpty(sdkVersion) ? SdkVersionUtil.Version : sdkVersion;

        public void SetEnvironment(SdkEnvironment value)
        {
            env = value;
            ConfigUpdateListener[] snapshot;
            lock (listeners)
            {
                snapshot = new ConfigUpdateListener[listeners.Count];
                listeners.Values.CopyTo(snapshot, 0);
            }
            foreach (var fn in snapshot)
                fn?.Invoke(value);
        }

        public SdkEnvironment GetEnvironment() => env;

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
