// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Models IAM spec oauthcommon.JWKSet
using System.Collections.Generic;
using Newtonsoft.Json;

namespace AccelByte.SDK.Auth.Models
{
    public class JwkSet
    {
        [JsonProperty("keys")] public List<JwkKey> Keys { get; set; }
    }
}
