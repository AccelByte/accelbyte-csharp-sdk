// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

namespace AccelByte.SDK
{
    // Process-wide default only, for callers without an instance. AccelByteInstance does not write it:
    // each instance reports its own Config.SDKVersion() (one instance = one config).
    // Unity's UnityVersionLoader may still set the default via SetVersion().
    public static class SdkVersionUtil
    {
        public const string HeaderName = "AccelByte-SDK-Version";

        /// <summary>Reported when no version was configured.</summary>
        public const string DefaultVersion = "1.0.0";

        private static string version = DefaultVersion;
        public static string Version => version;

        public static void SetVersion(string v)
        {
            if (!string.IsNullOrEmpty(v))
                version = v;
        }
    }
}
