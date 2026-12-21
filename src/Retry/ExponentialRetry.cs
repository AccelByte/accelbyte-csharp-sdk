// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;

namespace AccelByte.SDK
{
    /// <summary>
    /// Reference retry policy. <c>maxAttempts</c> is the number of retries after the first try (3 = 4 attempts).
    /// Retries transport errors and HTTP 500/502/503/504 only. The method gate is the retry loop's, not the policy's: GET, HEAD, OPTIONS by default
    /// (AGS gives no idempotency guarantee for writes), PUT, DELETE, POST and PATCH only when <see cref="HttpRequest.RetryNonIdempotent"/> is set. Retry-After is not honored.
    /// Delay = base * multiplier^(n-1), jitter applied first, then capped (never exceeds the cap).
    /// </summary>
    public class ExponentialRetry : IHttpRetry
    {
        private readonly int maxAttempts;
        private readonly TimeSpan baseDelay;
        private readonly TimeSpan cap;
        private readonly double multiplier;
        private readonly double jitterFraction;
        private readonly Random rng = new Random();

        public ExponentialRetry(
            int maxAttempts = 3,
            double baseMs = 1000,
            double capMs = 30_000,
            double multiplier = 2.0,
            double jitterFraction = 0.25)
        {
            this.maxAttempts    = maxAttempts;
            this.baseDelay      = TimeSpan.FromMilliseconds(baseMs);
            this.cap            = TimeSpan.FromMilliseconds(capMs);
            this.multiplier     = multiplier;
            this.jitterFraction = jitterFraction;
        }

        /// <summary>Delay before retry number <paramref name="attempt"/> (1 = first retry): jitter first, then cap.</summary>
        public TimeSpan ComputeDelay(int attempt)
        {
            var ms = baseDelay.TotalMilliseconds * Math.Pow(multiplier, Math.Max(0, attempt - 1));
            double rndVal;
            lock (rng) { rndVal = rng.NextDouble(); }
            ms += ms * jitterFraction * (rndVal * 2 - 1);
            ms = Math.Min(Math.Max(ms, 0), cap.TotalMilliseconds);
            return TimeSpan.FromMilliseconds(ms);
        }

        public (bool retry, TimeSpan delay) ShouldRetry(HttpRequest req, int attempt, HttpResponse resp, Exception err)
        {
            if (attempt > maxAttempts) return (false, TimeSpan.Zero);
            // Only retry transport errors or 500/502/503/504 (never 4xx, never 501)
            if (err == null && (resp == null || !RetryClassifier.IsRetryableStatus(resp.StatusCode))) return (false, TimeSpan.Zero);
            return (true, ComputeDelay(attempt));
        }
    }
}
