// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Threading;
using System.Threading.Tasks;

namespace AccelByte.SDK
{
    public interface IHttpClient
    {
        Task<HttpResponse> SendAsync(HttpRequest req, CancellationToken ct);

        // Fires after final retry exhaustion when a network-level exception occurred.
        event Action<HttpRequest, Exception> OnNetworkError;

        // Fires after final retry exhaustion when the server returned a 5xx response.
        event Action<HttpRequest, HttpResponse> OnServerError;
    }
}
