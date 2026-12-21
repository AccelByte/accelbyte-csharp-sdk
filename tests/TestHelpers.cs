// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// com.AccelByte.SDKv2/Tests/EditMode/TestHelpers.cs
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using AccelByte.SDK;
#pragma warning disable 67 // unused event warning — stubs intentionally no-op events

namespace AccelByte.SDK.Tests.EditMode
{
    internal static class Async
    {
        public static void Run(Func<Task> action) => action().GetAwaiter().GetResult();
        public static T Run<T>(Func<Task<T>> action) => action().GetAwaiter().GetResult();

        public static void RunOffContext(Func<Task> action)
            => Task.Run(action).GetAwaiter().GetResult();
        public static T RunOffContext<T>(Func<Task<T>> action)
            => Task.Run(action).GetAwaiter().GetResult();
    }

    internal class StubHttpClient : IHttpClient
    {
        public HttpRequest LastRequest { get; private set; }
        public HttpResponse ResponseToReturn { get; set; } = new HttpResponse { StatusCode = 200, Body = new byte[0] };
        public Exception ErrorToThrow { get; set; }

        public event Action<HttpRequest, Exception> OnNetworkError;
        public event Action<HttpRequest, HttpResponse> OnServerError;

        public Task<HttpResponse> SendAsync(HttpRequest req, CancellationToken ct)
        {
            LastRequest = req;
            if (ErrorToThrow != null) throw ErrorToThrow;
            return Task.FromResult(ResponseToReturn);
        }
    }

    internal class StubCredentialManager : ICredentialManager
    {
        public string Token { get; set; } = "stub-bearer-token";
        public Task<string> GetValidTokenAsync(CancellationToken ct) => Task.FromResult(Token);
        public TokenData GetCurrentToken() => null;
        public void StoreToken(TokenData t) { }
        public void ClearToken() { }
        public void SetRefreshFn(RefreshFunc fn) { }
        public void AddTokenListener(string id, TokenUpdateListener fn) { }
        public void RemoveTokenListener(string id) { }
        public Task<string> BearerAuthRejectedAsync(CancellationToken ct) => Task.FromResult(Token);
        public Task<string> LoadStoredRefreshTokenAsync() => Task.FromResult<string>(null);
        public Task<Dictionary<string, string>> GetAuthHeadersAsync(CancellationToken ct = default)
            => Task.FromResult(new Dictionary<string, string> { ["Authorization"] = "Bearer " + Token });
    }

    internal class CountingHttpClient : IHttpClient
    {
        private readonly IHttpClient _inner;
        private readonly Action _increment;

        public CountingHttpClient(IHttpClient inner, Action increment)
        {
            _inner = inner;
            _increment = increment;
        }

        public event Action<HttpRequest, Exception> OnNetworkError;
        public event Action<HttpRequest, HttpResponse> OnServerError;

        public Task<HttpResponse> SendAsync(HttpRequest req, CancellationToken ct)
        {
            _increment();
            return _inner.SendAsync(req, ct);
        }
    }
}
