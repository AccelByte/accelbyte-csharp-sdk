// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;

namespace AccelByte.SDK.Auth
{
    /// <summary>Outcome of <see cref="TokenValidator.ValidateAsync"/>. One sealed class per outcome.</summary>
    public abstract class TokenValidationResult
    {
        private TokenValidationResult() { }

        /// <summary>The outcome name: Ok, Unauthenticated, NamespaceMismatch, InsufficientPermissions, TokenRevoked, UserRevoked or Unavailable.</summary>
        public string Outcome => GetType().Name;

        public bool IsOk => this is Ok;

        /// <summary>The token is valid and holds the requested permission.</summary>
        public sealed class Ok : TokenValidationResult
        {
            public Claims Claims { get; }
            public Ok(Claims claims) { Claims = claims; }
        }

        /// <summary>Malformed, bad signature, expired, wrong issuer or audience.</summary>
        public sealed class Unauthenticated : TokenValidationResult
        {
            public string Reason { get; }
            public Unauthenticated(string reason) { Reason = reason; }
        }

        /// <summary>The extend_namespace claim differs from the server namespace.</summary>
        public sealed class NamespaceMismatch : TokenValidationResult
        {
            public string Reason { get; }
            public NamespaceMismatch(string reason) { Reason = reason; }
        }

        /// <summary>The requested permission is not held.</summary>
        public sealed class InsufficientPermissions : TokenValidationResult
        {
            public string Reason { get; }
            public InsufficientPermissions(string reason) { Reason = reason; }
        }

        /// <summary>The token itself is revoked.</summary>
        public sealed class TokenRevoked : TokenValidationResult { }

        /// <summary>The user is revoked (revokedAt at or after the token iat).</summary>
        public sealed class UserRevoked : TokenValidationResult { }

        /// <summary>A required provider failed and the policy says fail closed.</summary>
        public sealed class Unavailable : TokenValidationResult
        {
            public string Reason { get; }
            public Exception Cause { get; }
            public Unavailable(string reason, Exception cause = null) { Reason = reason; Cause = cause; }
        }

        public override string ToString()
        {
            switch (this)
            {
                case Unauthenticated u: return Outcome + ": " + u.Reason;
                case NamespaceMismatch n: return Outcome + ": " + n.Reason;
                case InsufficientPermissions i: return Outcome + ": " + i.Reason;
                case Unavailable a: return Outcome + ": " + a.Reason;
                default: return Outcome;
            }
        }
    }
}
