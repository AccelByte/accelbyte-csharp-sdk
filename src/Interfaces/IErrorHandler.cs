// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

namespace AccelByte.SDK
{
    /// <summary>
    /// Global SDK error intercept point. Register via AccelByteConfig.WithErrorHandler().
    /// Called for every SDK error after retry exhaustion — HTTP failures, WS errors, auth errors.
    /// Return true to suppress the default SDK log entry; return false to let the SDK log it.
    /// </summary>
    public interface IErrorHandler
    {
        bool OnError(IErrorContext ctx);
    }
}
