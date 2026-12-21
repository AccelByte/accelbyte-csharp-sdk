// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Minimal claims extracted during validation. Full token fields live in TokenData.
using System;

namespace AccelByte.SDK.Auth
{
    public class JwtClaims
    {
        public DateTime  Exp { get; }
        public DateTime? Iat { get; }   // nullable — absent in some token types; skip clock skew if null

        /// <summary>
        /// The full decoded (and signature-verified) payload as JSON text; null when the claims were built without
        /// one. Feed it to <see cref="Claims.FromJson"/> for the typed view.
        /// </summary>
        public string PayloadJson { get; }

        public JwtClaims(DateTime exp, DateTime? iat) : this(exp, iat, null) { }

        public JwtClaims(DateTime exp, DateTime? iat, string payloadJson)
        {
            Exp = exp;
            Iat = iat;
            PayloadJson = payloadJson;
        }
    }
}
