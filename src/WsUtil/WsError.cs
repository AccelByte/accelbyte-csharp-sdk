// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

namespace AccelByte.SDK
{
    /// <summary>
    /// Error payload for WebSocket notification buses.
    /// Published via Expected.Fail(wsError) on the same EventBus as the value.
    /// </summary>
    public readonly struct WsError
    {
        public string Message { get; }
        public int    Code    { get; }

        public WsError(string message, int code = 0)
        {
            Message = message ?? string.Empty;
            Code    = code;
        }

        public override string ToString()
            => Code != 0 ? $"WsError({Code}): {Message}" : $"WsError: {Message}";
    }
}
