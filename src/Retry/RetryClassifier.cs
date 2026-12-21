// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;

namespace AccelByte.SDK
{
    /// <summary>Shared replay-safety and status classification for the reference retry policies.</summary>
    internal static class RetryClassifier
    {
        internal static bool IsRetryableMethod(HttpRequest req)
        {
            if (req == null) return true;
            if (req.RetryNonIdempotent) return true;
            var m = req.Method;
            return string.Equals(m, "GET", StringComparison.OrdinalIgnoreCase)
                || string.Equals(m, "HEAD", StringComparison.OrdinalIgnoreCase)
                || string.Equals(m, "OPTIONS", StringComparison.OrdinalIgnoreCase);
        }

        internal static bool IsRetryableStatus(int s) => s == 500 || s == 502 || s == 503 || s == 504;
    }
}
