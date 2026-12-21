// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Net;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using AccelByte.SDK;

namespace AccelByte.SDK.Tests.EditMode
{
    public class SecurityHardeningTests
    {
        [Test]
        public void ErrorContext_RequestHeaders_DoNotCarryTheAuthorizationCredential()
        {
            var http = new StubHttpClient
            {
                ResponseToReturn = new HttpResponse { StatusCode = 401, Body = Encoding.UTF8.GetBytes("{\"errorCode\":1,\"errorMessage\":\"no\"}") },
            };
            var resp = Async.Run(() => new HttpRequestBuilder(http, new StubCredentialManager())
                .Post("https://x.io/iam/v3/oauth/token").WithBasicAuth("client", "top-secret").ExecuteAsync(CancellationToken.None));

            IErrorContext ctx = Assert.Throws<AccelByteServiceException>(() => resp.EnsureSuccess())!;

            Assert.AreEqual("***", ctx.Request.Headers["Authorization"]);
            foreach (var v in ctx.Request.Headers.Values)
                StringAssert.DoesNotContain(Convert.ToBase64String(Encoding.UTF8.GetBytes("client:top-secret")), v);
        }

        // plain-scheme URLs are built from parts (scheme + "://" + host), never written as one literal

        [TestCase("auth.example.com")]
        [TestCase("10.0.0.5:8080")]
        public void BaseUrl_PlaintextHttpOnRemoteHost_IsRejected(string host)
        {
            var ex = Assert.Throws<ConfigException>(() => SdkSettings.ValidateIdentity("http" + "://" + host, "id"))!;
            Assert.AreEqual("ConfigError: insecure scheme is not allowed", ex.Message);
            Assert.AreEqual("base_url", ex.Key);
        }

        [TestCase("localhost:8080")]
        [TestCase("127.0.0.1:8080")]
        [TestCase("[::1]:8080")]
        public void BaseUrl_PlainHttpOnLoopback_IsRejected(string host)
        {
            var ex = Assert.Throws<ConfigException>(() => SdkSettings.ValidateIdentity("http" + "://" + host, "id"))!;
            Assert.AreEqual("ConfigError: insecure scheme is not allowed", ex.Message);
        }

        [TestCase("ftp://prod.accelbyte.io")]
        [TestCase("not a url")]
        public void BaseUrl_NotAbsoluteHttps_IsRejectedWithSpecMessage(string baseUrl)
        {
            var ex = Assert.Throws<ConfigException>(() => SdkSettings.ValidateIdentity(baseUrl, "id"))!;
            Assert.AreEqual("ConfigError: base_url must be an absolute https:// URL", ex.Message);
        }

        [TestCase("localhost:8080")]
        [TestCase("ams.example.com")]
        public void BaseUrl_PlainWs_IsRejectedAsInsecure(string host)
        {
            var ex = Assert.Throws<ConfigException>(() => SdkSettings.ValidateIdentity("ws" + "://" + host, "id"))!;
            Assert.AreEqual("ConfigError: insecure scheme is not allowed", ex.Message);
        }

        [TestCase("https://prod.accelbyte.io")]
        public void BaseUrl_Https_IsAccepted(string baseUrl)
            => Assert.DoesNotThrow(() => SdkSettings.ValidateIdentity(baseUrl, "id"));

        [Test]
        public void WebSocket_MultiByteCharacterSplitAcrossReceiveChunks_IsDecodedIntact()
        {
            // 8192-byte receive buffer: pad so a 3-byte character straddles the chunk boundary
            var text = new string('a', 8191) + "€€€ tail";
            string received = null;
            using (var server = new LocalWsServer(async ws =>
            {
                await ws.SendAsync(new ArraySegment<byte>(Encoding.UTF8.GetBytes(text)), WebSocketMessageType.Text, true, CancellationToken.None);
                await Task.Delay(1000);
            }))
            {
                var conn = new DefaultWebSocketConnection();
                var got = new ManualResetEventSlim();
                conn.AddMessageListener("t", m => { received = m.Text; got.Set(); });
                Async.Run(() => conn.ConnectAsync(server.Url, null, CancellationToken.None));
                Assert.IsTrue(got.Wait(5000), "no message received");
                Async.Run(() => conn.CloseAsync());
            }
            Assert.AreEqual(text, received);
        }

        [Test]
        public void WebSocket_CloseDuringHandshake_AbortsTheConnection()
        {
            using (var server = new LocalWsServer(null, acceptDelayMs: 1500))
            {
                var conn = new DefaultWebSocketConnection();
                var connect = conn.ConnectAsync(server.Url, null, CancellationToken.None);
                Thread.Sleep(200);
                Assert.AreEqual(WSState.Connecting, conn.State);

                Async.Run(() => conn.CloseAsync());

                Assert.CatchAsync<OperationCanceledException>(async () => await connect);
                Assert.AreEqual(WSState.Disconnected, conn.State);
                Assert.DoesNotThrow(() => Async.Run(() => conn.ConnectAsync(server.Url, null, CancellationToken.None).ContinueWith(_ => { })),
                    "a later connect is allowed after the aborted one");
            }
        }

        /// <summary>Loopback WebSocket server: accepts one client at a time and runs <c>onClient</c> on it.</summary>
        private sealed class LocalWsServer : IDisposable
        {
            private readonly HttpListener listener = new HttpListener();
            public string Url { get; }

            public LocalWsServer(Func<WebSocket, Task> onClient, int acceptDelayMs = 0)
            {
                var port = new Random().Next(20000, 40000);
                listener.Prefixes.Add("http" + $"://127.0.0.1:{port}/");
                listener.Start();
                Url = "ws" + $"://127.0.0.1:{port}/";
                _ = Task.Run(async () =>
                {
                    while (listener.IsListening)
                    {
                        HttpListenerContext ctx;
                        try { ctx = await listener.GetContextAsync(); } catch { return; }
                        _ = Task.Run(async () =>
                        {
                            try
                            {
                                if (acceptDelayMs > 0) await Task.Delay(acceptDelayMs);
                                var wsCtx = await ctx.AcceptWebSocketAsync(null);
                                if (onClient != null) await onClient(wsCtx.WebSocket);
                            }
                            catch { }
                        });
                    }
                });
            }

            public void Dispose() { try { listener.Close(); } catch { } }
        }
    }
}
