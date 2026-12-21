// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;

namespace AccelByte.SDK.Auth
{
    public abstract class JwtValidationResult
    {
        private JwtValidationResult() { }   // sealed hierarchy

        /// <summary>Signature + claims all valid.</summary>
        public sealed class Ok : JwtValidationResult
        {
            public JwtClaims Claims { get; }
            public Ok(JwtClaims claims) { Claims = claims; }
        }

        /// <summary>JWT format invalid, missing required field, or Base64 decode failure.</summary>
        public sealed class MalformedJwt : JwtValidationResult
        {
            public string Reason { get; }
            public MalformedJwt(string reason) { Reason = reason; }
        }

        /// <summary>JWT header alg != RS256.</summary>
        public sealed class AlgorithmMismatch : JwtValidationResult
        {
            public string Actual { get; }
            public AlgorithmMismatch(string actual) { Actual = actual; }
        }

        /// <summary>RSA signature did not verify against the public key.</summary>
        public sealed class SignatureMismatch : JwtValidationResult { }

        /// <summary>exp claim is in the past.</summary>
        public sealed class TokenExpired : JwtValidationResult
        {
            public DateTime ExpiredAt { get; }
            public TokenExpired(DateTime expiredAt) { ExpiredAt = expiredAt; }
        }

        /// <summary>iat claim is more than 10 seconds in the future (clock skew).</summary>
        public sealed class ClockSkewViolation : JwtValidationResult
        {
            public DateTime IssuedAt { get; }
            public ClockSkewViolation(DateTime issuedAt) { IssuedAt = issuedAt; }
        }
    }
}
