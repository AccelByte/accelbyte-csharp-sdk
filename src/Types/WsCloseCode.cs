// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

namespace AccelByte.SDK
{
    // RFC 6455 close codes + AccelByte-specific codes (4001-4004)
    public enum WsCloseCode
    {
        NormalClosure       = 1000,
        GoingAway           = 1001,
        ProtocolError       = 1002,
        UnsupportedData     = 1003,
        NoStatus            = 1005,
        AbnormalClosure     = 1006,
        InvalidPayload      = 1007,
        PolicyViolation     = 1008,
        MessageTooBig       = 1009,
        InternalError       = 1011,
        // AccelByte-specific
        AbAuthError         = 4001,
        AbShutdown          = 4002,
        AbRestart           = 4003,
        AbGoingAway         = 4004,
    }
}
