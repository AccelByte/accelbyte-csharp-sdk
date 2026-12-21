// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Collections.Generic;

namespace AccelByte.SDK
{
    public class CommandLineConfigProvider : IConfigProvider
    {
        private readonly IConfigProvider baseProvider;
        private readonly Dictionary<string, string> overrideMap;

        public CommandLineConfigProvider(IConfigProvider baseProvider)
            : this(baseProvider, System.Environment.GetCommandLineArgs()) { }

        internal CommandLineConfigProvider(IConfigProvider baseProvider, string[] args)
        {
            this.baseProvider = baseProvider;
            overrideMap = ParseArgs(args);
        }

        public string BaseURL()            => overrideMap.TryGetValue("baseurl", out var v) ? v : baseProvider.BaseURL();
        public string ClientID()           => overrideMap.TryGetValue("clientid", out var v) ? v : baseProvider.ClientID();
        public string ClientSecret()       => overrideMap.TryGetValue("clientsecret", out var v) ? v : baseProvider.ClientSecret();
        public string Namespace()          => overrideMap.TryGetValue("namespace", out var v) ? v : baseProvider.Namespace();
        public string PublisherNamespace() => overrideMap.TryGetValue("publishernamespace", out var v) ? v : baseProvider.PublisherNamespace();
        public string RedirectURI()        => overrideMap.TryGetValue("redirecturi", out var v) ? v : baseProvider.RedirectURI();

        public string GameClientVersion() => baseProvider.GameClientVersion();
        public string SDKVersion()        => baseProvider.SDKVersion();

        public void          SetEnvironment(SdkEnvironment env) => baseProvider.SetEnvironment(env);
        public SdkEnvironment GetEnvironment()                  => baseProvider.GetEnvironment();
        public void          AddConfigListener(string id, ConfigUpdateListener fn) => baseProvider.AddConfigListener(id, fn);
        public void          RemoveConfigListener(string id)                       => baseProvider.RemoveConfigListener(id);

        /// <summary>
        /// Parses <c>-AB&lt;camelCase&gt;</c> args into a map keyed by the lower-cased name without underscores
        /// (so <c>-ABbaseUrl</c> and <c>-ABbase_url</c> both land on <c>baseurl</c>).
        /// </summary>
        internal static Dictionary<string, string> ParseArgsForSettings(string[] args)
        {
            var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var kv in ParseArgs(args ?? new string[0]))
                result[kv.Key.Replace("_", "")] = kv.Value;
            return result;
        }

        private static Dictionary<string, string> ParseArgs(string[] args)
        {
            var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < args.Length; i++)
            {
                var arg = args[i];
                if (!arg.StartsWith("-AB", StringComparison.OrdinalIgnoreCase)) continue;

                var suffix = arg.Substring(3);

                var eq = suffix.IndexOf('=');
                if (eq >= 0)
                {
                    result[suffix.Substring(0, eq)] = suffix.Substring(eq + 1);
                    continue;
                }

                if (i + 1 < args.Length && !args[i + 1].StartsWith("-"))
                {
                    result[suffix] = args[i + 1];
                    i++;
                }
            }
            return result;
        }
    }
}
