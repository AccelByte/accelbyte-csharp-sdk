// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

namespace AccelByte.SDK
{
    public interface IAccelByteInstance
    {
        IHttpClient HttpClient { get; }
        ICredentialManager Credentials { get; }
        IConfigProvider Config { get; }
        IDebugger Debugger { get; }
        void SetDebugger(IDebugger debugger);
        ICacheManager Cache { get; }
        IScheduler Scheduler { get; }
        HttpRequestBuilder Raw();
        T Get<T>() where T : class, IAccelByteService;
        void RegisterService<T>(System.Func<IAccelByteInstance, T> factory) where T : class, IAccelByteService;
    }
}
