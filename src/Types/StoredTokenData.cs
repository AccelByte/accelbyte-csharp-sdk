// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.
using System;

namespace AccelByte.SDK
{
    public class StoredTokenData
    {
        /// <summary>XOR-encoded, Base64-encoded refresh token.</summary>
        public string EncodedRefreshToken { get; set; }

        /// <summary>UTC timestamp when the refresh token expires.</summary>
        public DateTime ExpiresAt { get; set; }
    }
}
