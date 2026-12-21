// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;

namespace AccelByte.SDK
{
    public class NoRetry : IHttpRetry
    {
        public (bool retry, TimeSpan delay) ShouldRetry(HttpRequest req, int attempt, HttpResponse resp, Exception err)
            => (false, TimeSpan.Zero);
    }
}
