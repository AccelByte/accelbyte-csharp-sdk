// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

namespace AccelByte.SDK
{
    /// <summary>
    /// WebSocket URI scheme names. <c>Uri.UriSchemeWs</c> / <c>Uri.UriSchemeWss</c> exist only from .NET 6,
    /// so they cannot be used here: the SDK also targets netstandard2.1.
    /// </summary>
    internal static class WsScheme
    {
        public const string Ws = "ws";
        public const string Wss = "wss";
    }
}
