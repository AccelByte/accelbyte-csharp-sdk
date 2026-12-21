// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

namespace AccelByte.SDK
{
    public struct LogField
    {
        public string Key { get; }
        public object Value { get; }

        public LogField(string key, object value)
        {
            Key = key;
            Value = value;
        }

        public static LogField F(string key, object value) => new LogField(key, value);
    }
}
