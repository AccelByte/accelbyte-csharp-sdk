// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Crypto-ready key derived from JwkKey. kid preserved for cache lookup.
using System;
using System.Security.Cryptography;

namespace AccelByte.SDK.Auth.Models
{
    public class RsaPublicKey
    {
        public string Kid      { get; }
        public string Modulus  { get; }   // n — Base64URL
        public string Exponent { get; }   // e — Base64URL

        public RsaPublicKey(string kid, string n, string e)
        {
            Kid      = kid ?? throw new ArgumentNullException(nameof(kid));
            Modulus  = n   ?? throw new ArgumentNullException(nameof(n));
            Exponent = e   ?? throw new ArgumentNullException(nameof(e));
        }

        /// <summary>Converts Base64URL-encoded n and e to RSAParameters for System.Security.Cryptography.</summary>
        public RSAParameters ToRsaParameters() => new RSAParameters
        {
            Modulus  = Base64UrlDecode(Modulus),
            Exponent = Base64UrlDecode(Exponent),
        };

        public static RsaPublicKey FromJwkKey(JwkKey key)
            => new RsaPublicKey(key.Kid, key.N, key.E);

        private static byte[] Base64UrlDecode(string s)
        {
            string padded = s.Replace('-', '+').Replace('_', '/');
            switch (padded.Length % 4)
            {
                case 0: break;
                case 2: padded += "=="; break;
                case 3: padded += "=";  break;
                default: throw new ArgumentException($"Invalid Base64URL string length (mod 4 = {padded.Length % 4}): '{s}'");
            }
            return Convert.FromBase64String(padded);
        }
    }
}
