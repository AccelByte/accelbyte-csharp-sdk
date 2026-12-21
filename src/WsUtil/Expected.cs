// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

namespace AccelByte.SDK
{
    /// <summary>
    /// Carries either a success value or a WsError on the same EventBus.
    /// Mirrors C++ sdk-v2's std::expected pattern — prevents silent errors by
    /// making the error impossible to miss: it arrives on the channel the
    /// developer already subscribed.
    /// </summary>
    public readonly struct Expected<T>
    {
        public bool    IsOk  { get; }
        public T       Value { get; }
        public WsError Error { get; }

        private Expected(bool isOk, T value, WsError error)
        {
            IsOk  = isOk;
            Value = value;
            Error = error;
        }

        public static Expected<T> Ok(T value)
            => new Expected<T>(true, value, default);

        public static Expected<T> Fail(WsError error)
            => new Expected<T>(false, default, error);
    }
}
