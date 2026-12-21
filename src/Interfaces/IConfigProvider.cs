// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

namespace AccelByte.SDK
{
    public delegate void ConfigUpdateListener(SdkEnvironment env);

    public interface IConfigProvider
    {
        string BaseURL();
        string ClientID();
        string ClientSecret();
        string Namespace();
        string PublisherNamespace();
        string RedirectURI();
        string GameClientVersion();
        /// <summary>SDK version string (sent in the AccelByte-SDK-Version header).</summary>
        string SDKVersion();

        void SetEnvironment(SdkEnvironment env);
        SdkEnvironment GetEnvironment();
        void AddConfigListener(string id, ConfigUpdateListener fn);
        void RemoveConfigListener(string id);
    }
}
