// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;

namespace AccelByte.SDK
{
    /// <summary>
    /// Constant-delay retry policy. <c>maxAttempts</c> is the number of retries after the first try (3 = 4 attempts).
    /// Same classification as <see cref="ExponentialRetry"/>: transport errors and HTTP 500/502/503/504 only. The method gate is the retry loop's (see HttpRequestBuilder.WithRetryNonIdempotent). Retry-After is not honored.
    /// </summary>
    public class LinearRetry : IHttpRetry
    {
        private readonly int maxAttempts;
        private readonly TimeSpan delay;

        public LinearRetry(int maxAttempts = 3, double delayMs = 1_000)
        {
            this.maxAttempts = maxAttempts;
            this.delay       = TimeSpan.FromMilliseconds(delayMs);
        }

        public (bool retry, TimeSpan delay) ShouldRetry(HttpRequest req, int attempt, HttpResponse resp, Exception err)
        {
            if (attempt > maxAttempts) return (false, TimeSpan.Zero);
            if (err == null && (resp == null || !RetryClassifier.IsRetryableStatus(resp.StatusCode))) return (false, TimeSpan.Zero);
            return (true, this.delay);
        }
    }
}
