// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;

namespace AccelByte.SDK
{
    /// <summary>
    /// Thrown when settings fail validation at startup (Settings-Spec "Validation Rules").
    /// <see cref="Exception.Message"/> is exactly the spec string, e.g. <c>ConfigError: base_url is required</c>.
    /// </summary>
    public class ConfigException : Exception
    {
        /// <summary>The offending settings key (snake_case), when known.</summary>
        public string Key { get; }

        public ConfigException(string message, string key = null, Exception inner = null)
            : base(message, inner)
        {
            Key = key;
        }

        internal static ConfigException For(string key, string detail)
            => new ConfigException("ConfigError: " + detail, key);
    }
}
