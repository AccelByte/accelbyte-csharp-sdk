// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.
// Pure C# IWebSocketConnection backed by System.Net.WebSockets.ClientWebSocket.
// No UnityEngine dependency — lives in Runtime/Core/.
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AccelByte.SDK
{
    /// <summary>
    /// Default <see cref="IWebSocketConnection"/> for pure C# environments.
    /// Backed by <c>System.Net.WebSockets.ClientWebSocket</c>.
    ///
    /// In Unity, override via <c>AccelByteConfig.WithWebSocketConnection(new UnityWebSocketConnection())</c>.
    /// </summary>
    public class DefaultWebSocketConnection : IWebSocketConnection
    {
        private ClientWebSocket ws;
        private CancellationTokenSource readCts;
        private CancellationTokenSource connectCts;

        private readonly ConcurrentDictionary<string, WsConnectListener> connectListeners
            = new ConcurrentDictionary<string, WsConnectListener>();
        private readonly ConcurrentDictionary<string, WsMessageListener> messageListeners
            = new ConcurrentDictionary<string, WsMessageListener>();
        private readonly ConcurrentDictionary<string, WsErrorListener> errorListeners
            = new ConcurrentDictionary<string, WsErrorListener>();
        private readonly ConcurrentDictionary<string, WsCloseListener> closeListeners
            = new ConcurrentDictionary<string, WsCloseListener>();

        private volatile WSState state = WSState.Disconnected;

        public WSState State => state;

        private readonly TimeSpan keepAliveInterval;

        public DefaultWebSocketConnection() : this(TimeSpan.FromSeconds(15)) { }

        /// <param name="keepAliveInterval">
        /// RFC 6455 ping interval (Settings-Spec ws_ping_interval_ms); zero or less disables it.
        /// </param>
        public DefaultWebSocketConnection(TimeSpan keepAliveInterval)
        {
            this.keepAliveInterval = keepAliveInterval > TimeSpan.Zero ? keepAliveInterval : TimeSpan.Zero;
        }

        public async Task ConnectAsync(string url, Dictionary<string, string> headers, CancellationToken ct = default)
        {
            if (state != WSState.Disconnected)
                throw new InvalidOperationException("WebSocket already connected or connecting.");

            state = WSState.Connecting;
            ws    = new ClientWebSocket();

            // Send RFC 6455 PING control frames every 15s so AGS servers (Lobby, Chat, DSHub)
            // reset their 60s read deadline. ClientWebSocket handles PING/PONG internally —
            // there is no public API to send PINGs manually, and the browser WebGL adapter
            // similarly cannot expose ping. Keepalive belongs at the transport layer.
            ws.Options.KeepAliveInterval = keepAliveInterval;

            if (headers == null)
                headers = new Dictionary<string, string>();
            headers[SdkVersionUtil.HeaderName] = SdkVersionUtil.Version;

            foreach (var kv in headers)
                ws.Options.SetRequestHeader(kv.Key, kv.Value);

            // CloseAsync during the handshake cancels this token, so a disconnect is never lost.
            var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            connectCts = cts;
            var socket = ws;
            try
            {
                await socket.ConnectAsync(new Uri(url), cts.Token).ConfigureAwait(false);
                cts.Token.ThrowIfCancellationRequested();
            }
            catch (Exception ex)
            {
                state = WSState.Disconnected;
                socket.Dispose();
                if (ReferenceEquals(ws, socket)) ws = null;
                if (!cts.IsCancellationRequested) FireError(ex);
                if (cts.IsCancellationRequested && !(ex is OperationCanceledException))
                    throw new OperationCanceledException(cts.Token);
                throw;
            }
            finally
            {
                if (ReferenceEquals(connectCts, cts)) connectCts = null;
                cts.Dispose();
            }

            state   = WSState.Connected;
            readCts = new CancellationTokenSource();
            FireConnect();

            _ = ReadLoopAsync(readCts.Token);
        }

        public async Task SendAsync(string text, CancellationToken ct = default)
        {
            if (state != WSState.Connected)
                throw new InvalidOperationException("WebSocket is not connected.");

            byte[] bytes = Encoding.UTF8.GetBytes(text);
            await ws.SendAsync(
                new ArraySegment<byte>(bytes),
                WebSocketMessageType.Text,
                endOfMessage: true,
                ct).ConfigureAwait(false);
        }

        public async Task SendBinaryAsync(byte[] data, CancellationToken ct = default)
        {
            if (state != WSState.Connected)
                throw new InvalidOperationException("WebSocket is not connected.");

            await ws.SendAsync(
                new ArraySegment<byte>(data),
                WebSocketMessageType.Binary,
                endOfMessage: true,
                ct).ConfigureAwait(false);
        }

        public async Task CloseAsync(CancellationToken ct = default)
        {
            if (state == WSState.Connecting)
            {
                // abort the handshake in flight; ConnectAsync tears the socket down and throws OperationCanceledException
                try { connectCts?.Cancel(); } catch (ObjectDisposedException) { }
                return;
            }
            if (state != WSState.Connected) return;

            state = WSState.Disconnecting;
            readCts?.Cancel();

            try
            {
                await ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "normal", ct)
                    .ConfigureAwait(false);
            }
            catch { }
            finally
            {
                state = WSState.Disconnected;
                ws?.Dispose();
                ws = null;
            }
        }

        public void AddConnectListener (string id, WsConnectListener fn) => connectListeners[id] = fn;
        public void AddMessageListener (string id, WsMessageListener fn) => messageListeners[id] = fn;
        public void AddErrorListener   (string id, WsErrorListener   fn) => errorListeners[id]   = fn;
        public void AddCloseListener   (string id, WsCloseListener   fn) => closeListeners[id]   = fn;

        public void RemoveConnectListener (string id) => connectListeners.TryRemove(id, out _);
        public void RemoveMessageListener (string id) => messageListeners.TryRemove(id, out _);
        public void RemoveErrorListener   (string id) => errorListeners.TryRemove(id, out _);
        public void RemoveCloseListener   (string id) => closeListeners.TryRemove(id, out _);

        private async Task ReadLoopAsync(CancellationToken ct)
        {
            var buffer = new byte[8192];
            var sb     = new StringBuilder();
            // a multi-byte character can straddle two receive chunks, so decode statefully per message
            var decoder = Encoding.UTF8.GetDecoder();
            var chars   = new char[Encoding.UTF8.GetMaxCharCount(buffer.Length)];

            try
            {
                while (!ct.IsCancellationRequested && ws?.State == System.Net.WebSockets.WebSocketState.Open)
                {
                    sb.Clear();
                    decoder.Reset();
                    WebSocketReceiveResult result;

                    do
                    {
                        result = await ws.ReceiveAsync(new ArraySegment<byte>(buffer), ct)
                            .ConfigureAwait(false);

                        if (result.MessageType == WebSocketMessageType.Close)
                        {
                            state = WSState.Disconnected;
                            FireClose(new WsCloseInfo
                            {
                                Code     = (int)(result.CloseStatus ?? WebSocketCloseStatus.NormalClosure),
                                Reason   = result.CloseStatusDescription ?? "",
                                WasClean = true,
                            });
                            return;
                        }

                        if (result.MessageType == WebSocketMessageType.Binary)
                        {
                            byte[] bin = new byte[result.Count];
                            Array.Copy(buffer, bin, result.Count);
                            FireMessage(new WsMessage { Binary = bin, IsBinary = true });
                            break;
                        }

                        var n = decoder.GetChars(buffer, 0, result.Count, chars, 0, result.EndOfMessage);
                        sb.Append(chars, 0, n);

                    } while (!result.EndOfMessage);

                    if (result.MessageType == WebSocketMessageType.Text)
                        FireMessage(new WsMessage { Text = sb.ToString(), IsBinary = false });
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                FireError(ex);
            }
            finally
            {
                if (state == WSState.Connected)
                {
                    state = WSState.Disconnected;
                    FireClose(new WsCloseInfo { Code = 1006, Reason = "connection lost", WasClean = false });
                }
            }
        }

        private void FireConnect()
        {
            foreach (var fn in connectListeners.Values)
                try { fn(); } catch { }
        }

        private void FireMessage(WsMessage msg)
        {
            // A listener that throws (typically a decode failure) must not vanish: report it to the error listeners.
            foreach (var fn in messageListeners.Values)
                try { fn(msg); } catch (Exception ex) { FireError(ex); }
        }

        private void FireError(Exception err)
        {
            foreach (var fn in errorListeners.Values)
                try { fn(err); } catch { }
        }

        private void FireClose(WsCloseInfo info)
        {
            foreach (var fn in closeListeners.Values)
                try { fn(info); } catch { }
        }
    }
}
