// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using Newtonsoft.Json;

namespace AccelByte.SDK
{
    public class OAuthConfigSlot
    {
        [JsonProperty("ClientId")]
        public string ClientId { get; set; } = "";

        [JsonProperty("ClientSecret")]
        public string ClientSecret { get; set; } = "";
    }

    public class MultiOAuthConfig
    {
        [JsonProperty("Default")]
        public OAuthConfigSlot Default { get; set; } = new OAuthConfigSlot();

        [JsonProperty("Development")]
        public OAuthConfigSlot Development { get; set; }

        [JsonProperty("Certification")]
        public OAuthConfigSlot Certification { get; set; }

        [JsonProperty("Production")]
        public OAuthConfigSlot Production { get; set; }

        [JsonProperty("Sandbox")]
        public OAuthConfigSlot Sandbox { get; set; }

        [JsonProperty("Integration")]
        public OAuthConfigSlot Integration { get; set; }

        [JsonProperty("QA")]
        public OAuthConfigSlot QA { get; set; }

        public OAuthConfigSlot GetSlot(SdkEnvironment env)
        {
            OAuthConfigSlot slot = env switch
            {
                SdkEnvironment.Development   => Development,
                SdkEnvironment.Certification => Certification,
                SdkEnvironment.Production    => Production,
                SdkEnvironment.Sandbox       => Sandbox,
                SdkEnvironment.Integration   => Integration,
                SdkEnvironment.QA            => QA,
                _                            => Default
            };
            return slot ?? Default ?? new OAuthConfigSlot();
        }
    }
}
