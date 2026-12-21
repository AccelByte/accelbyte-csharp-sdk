// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.
using System;
using System.Collections.Generic;

namespace AccelByte.SDK
{
    public class TokenData
    {
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
        public int ExpiresIn { get; set; }       // seconds
        public int RefreshExpiresIn { get; set; } // seconds
        public string TokenType { get; set; }
        public DateTime IssuedAt { get; set; } = DateTime.UtcNow;
        public string UserId { get; set; }
        /// <summary>Namespace carried in the token response. May be null or empty.</summary>
        public string Namespace { get; set; }

        /// <summary>
        /// Active bans on this token, carried as data only. The credential manager does not
        /// alter ExpiresIn based on bans.
        /// May be null if the token response did not include ban information.
        /// </summary>
        public List<TokenBan> Bans { get; set; }
    }
}
