// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace AccelByte.SDK
{
    public delegate Task<TokenData> RefreshFunc(string refreshToken, CancellationToken ct);
    public delegate void TokenUpdateListener(TokenData token);

    public interface ICredentialManager
    {
        Task<string> GetValidTokenAsync(CancellationToken ct);
        TokenData GetCurrentToken();
        void StoreToken(TokenData token);
        void ClearToken();
        void SetRefreshFn(RefreshFunc fn);
        void AddTokenListener(string id, TokenUpdateListener fn);
        void RemoveTokenListener(string id);

        /// <summary>
        /// Called by HttpRequestBuilder when a bearer-auth request receives a 401.
        /// Triggers an immediate token refresh (serialized — only one refresh fires even
        /// if multiple callers hit 401 simultaneously) and returns the new token.
        /// </summary>
        Task<string> BearerAuthRejectedAsync(CancellationToken ct);

        Task<string> LoadStoredRefreshTokenAsync();

        /// <summary>
        /// Returns auth headers for a WebSocket connection attempt.
        /// Fetches a valid token (refreshing if needed) and returns
        /// { "Authorization": "Bearer {token}" }.
        /// </summary>
        Task<Dictionary<string, string>> GetAuthHeadersAsync(CancellationToken ct = default);
    }
}
