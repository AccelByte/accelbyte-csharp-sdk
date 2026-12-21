// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Models IAM spec oauthcommon.JWKKey — single source of truth: iam.json
// NOTE: "alg" is NOT in the JWKS response (confirmed BE AI, jwtkeychain.go:91-112).
//       Algorithm is in the JWT header only.
using Newtonsoft.Json;

namespace AccelByte.SDK.Auth.Models
{
    public class JwkKey
    {
        [JsonProperty("kty")] public string Kty { get; set; }   // always "RSA"
        [JsonProperty("use")] public string Use { get; set; }   // always "sig"
        [JsonProperty("kid")] public string Kid { get; set; }   // key ID for rotation matching
        [JsonProperty("n")]   public string N   { get; set; }   // modulus, Base64URL
        [JsonProperty("e")]   public string E   { get; set; }   // exponent, Base64URL
    }
}
