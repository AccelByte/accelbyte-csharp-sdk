// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

namespace AccelByte.SDK
{
    /// <summary>
    /// Default token storage — does nothing. Token persistence is opt-in.
    /// Replace via AccelByteConfig.WithTokenStorage().
    /// </summary>
    public class NoOpTokenStorage : ITokenStorage
    {
        public void Save(string key, StoredTokenData data) { }
        public StoredTokenData Load(string key) => null;
        public void Delete(string key) { }
    }
}
