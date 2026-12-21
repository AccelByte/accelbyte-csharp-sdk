// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

namespace AccelByte.SDK
{
    public interface ITokenStorage
    {
        /// <summary>
        /// Persist an encoded refresh token. Key is caller-defined (e.g. userId or "LastLoginUser").
        /// </summary>
        void Save(string key, StoredTokenData data);

        /// <summary>
        /// Retrieve a previously saved token. Returns null if key not found.
        /// </summary>
        StoredTokenData Load(string key);

        /// <summary>
        /// Remove a stored token entry.
        /// </summary>
        void Delete(string key);
    }
}
