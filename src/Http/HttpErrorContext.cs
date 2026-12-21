// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;

namespace AccelByte.SDK
{
    /// <summary>Builds the <see cref="ErrorResponse"/> handed to <see cref="IErrorHandler"/> for HTTP failures.</summary>
    internal static class HttpErrorContext
    {
        public static ErrorResponse ForNetworkError(
            HttpRequest req, Exception ex, TimeSpan duration, bool? callerCancelled = null)
            => ErrorResponse.FromException(req, ex, duration, callerCancelled);

        public static ErrorResponse ForServerError(
            HttpRequest req, HttpResponse resp, TimeSpan duration)
            => ErrorResponse.FromResponse(req, resp, duration);
    }
}
