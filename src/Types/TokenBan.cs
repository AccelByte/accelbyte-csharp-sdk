// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.
using System;

namespace AccelByte.SDK
{
    /// <summary>
    /// Represents a single active ban on a user's token.
    /// When a ban ends before the token expires, the credential manager
    /// shortens the effective token lifetime to force re-validation at ban expiry.
    /// </summary>
    public class TokenBan
    {
        /// <summary>The ban type identifier (e.g. "CHAT_SEND", "MATCHMAKING").</summary>
        public string Ban { get; set; }

        /// <summary>When this ban expires. Null means permanent.</summary>
        public DateTime? EndDate { get; set; }

        /// <summary>Whether this ban is currently enabled.</summary>
        public bool Enabled { get; set; }
    }
}
