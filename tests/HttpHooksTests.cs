// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System.Collections.Generic;
using System.Threading;
using NUnit.Framework;
using AccelByte.SDK;

namespace AccelByte.SDK.Tests.EditMode
{
    public class HttpHooksTests
    {
        private class RecordingDebugger : IDebugger
        {
            public readonly List<string> Traces = new List<string>();
            public LogLevel Level() => LogLevel.Trace;
            public void SetLevel(LogLevel level) { }
            public void EnableBodyLogging(bool enable) { }
            public bool IsBodyLoggingEnabled() => false;
            public void Trace(string msg, params LogField[] fields) => Traces.Add(msg);
            public void Debug(string msg, params LogField[] fields) { }
            public void Info(string msg, params LogField[] fields) { }
            public void Warn(string msg, params LogField[] fields) { }
            public void Error(string msg, params LogField[] fields) { }
        }

        private static HttpRequestBuilder Builder(StubHttpClient http, RecordingDebugger debugger = null, HttpHooks hooks = null)
            => new HttpRequestBuilder(http, null, null, debugger).WithHooks(hooks);

        [Test]
        public void Hooks_RunInOrder_AndMayReplaceTheResponse()
        {
            var http = new StubHttpClient();
            var order = new List<string>();
            var hooks = new HttpHooks()
                .AddPreSend(r => { order.Add("pre1"); r.Headers["X-Hook"] = "1"; })
                .AddPreSend(r => throw new System.InvalidOperationException("faulty hook"))
                .AddPreSend(r => { order.Add("pre2"); r.Headers["X-Hook"] += "2"; })
                .AddPostSend((r, resp) => { order.Add("post"); return new HttpResponse { StatusCode = 201, Body = new byte[0] }; });

            var resp = Builder(http, hooks: hooks).Get("https://x.io/a").ExecuteAsync(CancellationToken.None).GetAwaiter().GetResult();

            Assert.AreEqual("12", http.LastRequest.Headers["X-Hook"]);
            Assert.AreEqual(201, resp.StatusCode);
            CollectionAssert.AreEqual(new[] { "pre1", "pre2", "post" }, order);
        }

        [Test]
        public void LogSquelch_SuppressesLogging_AndIsNeverSent()
        {
            var http = new StubHttpClient();
            var debugger = new RecordingDebugger();

            Builder(http, debugger).Get("https://x.io/noisy").WithHeader("x-ab-logsquelch", "true")
                .ExecuteAsync(CancellationToken.None).GetAwaiter().GetResult();
            Assert.IsEmpty(debugger.Traces);
            Assert.IsFalse(http.LastRequest.Headers.ContainsKey("x-ab-logsquelch"));

            Builder(http, debugger).Get("https://x.io/normal").ExecuteAsync(CancellationToken.None).GetAwaiter().GetResult();
            Assert.IsNotEmpty(debugger.Traces);

            debugger.Traces.Clear();
            Builder(http, debugger).Get("https://x.io/x").WithHeader("X-AB-LogSquelch", "false")
                .ExecuteAsync(CancellationToken.None).GetAwaiter().GetResult();
            Assert.IsNotEmpty(debugger.Traces);
            Assert.IsFalse(http.LastRequest.Headers.ContainsKey("X-AB-LogSquelch"));
        }
    }
}
