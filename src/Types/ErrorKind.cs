// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

namespace AccelByte.SDK
{
    public enum ErrorKind
    {
        Cancelled,
        Timeout,
        NetworkUnreachable,
        AuthError,
        RateLimited,
        ClientError,
        ServerError,
        ParseError,
        ConfigError,
        Unknown
    }
}
