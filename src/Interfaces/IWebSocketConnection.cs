// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace AccelByte.SDK
{
    /// <summary>An inbound message from the peer.</summary>
    public class WsMessage
    {
        public string Text     { get; set; }
        public byte[] Binary   { get; set; }
        public bool   IsBinary { get; set; }
    }

    /// <summary>Close reason from the peer (or local close).</summary>
    public class WsCloseInfo
    {
        public int    Code     { get; set; }
        public string Reason   { get; set; }
        public bool   WasClean { get; set; }
    }

    // Listener delegate types
    public delegate void WsConnectListener();
    public delegate void WsMessageListener(WsMessage msg);
    public delegate void WsErrorListener(Exception err);
    public delegate void WsCloseListener(WsCloseInfo info);

    /// <summary>
    /// Abstraction over a single WebSocket connection.
    /// Implement this to plug in Unity's <c>ClientWebSocket</c>, NativeWebSocket,
    /// or any other engine-specific transport.
    /// </summary>
    public interface IWebSocketConnection
    {
        /// <summary>
        /// Opens the connection to <paramref name="url"/> with optional <paramref name="headers"/>.
        /// Async in pure C#; Unity adapters may fire connect/error listeners instead.
        /// </summary>
        Task ConnectAsync(string url, Dictionary<string, string> headers, CancellationToken ct = default);

        /// <summary>Sends a text frame. Throws / returns error if not connected.</summary>
        Task SendAsync(string text, CancellationToken ct = default);

        /// <summary>Sends a binary frame.</summary>
        Task SendBinaryAsync(byte[] data, CancellationToken ct = default);

        /// <summary>Performs a graceful close.</summary>
        Task CloseAsync(CancellationToken ct = default);

        /// <summary>Current connection state.</summary>
        WSState State { get; }

        // ── Listener registration ──────────────────────────────────────────────
        void AddConnectListener (string id, WsConnectListener fn);
        void AddMessageListener (string id, WsMessageListener fn);
        void AddErrorListener   (string id, WsErrorListener   fn);
        void AddCloseListener   (string id, WsCloseListener   fn);

        void RemoveConnectListener (string id);
        void RemoveMessageListener (string id);
        void RemoveErrorListener   (string id);
        void RemoveCloseListener   (string id);
    }
}
