// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using AccelByte.SDK;
using AccelByte.SDK.Services.Chat;
using AccelByte.SDK.Services.Dshub;
using AccelByte.SDK.Services.Lobby;
using AccelByte.SDK.Services.Watchdog;

namespace AccelByte.SDK.Tests.EditMode
{
    internal class StubWebSocketConnection : IWebSocketConnection
    {
        public WSState State { get; set; } = WSState.Disconnected;
        public int ConnectCount;
        public string? LastUrl;
        public Dictionary<string, string>? LastHeaders;
        public bool FailConnects;
        private readonly Dictionary<string, WsCloseListener> close = new Dictionary<string, WsCloseListener>();

        public Task ConnectAsync(string url, Dictionary<string, string> headers, CancellationToken ct = default)
        {
            if (State == WSState.Connected) throw new InvalidOperationException("WebSocket already connected or connecting.");
            if (FailConnects) throw new InvalidOperationException("boom");
            ConnectCount++;
            LastUrl = url;
            LastHeaders = new Dictionary<string, string>(headers);
            State = WSState.Connected;
            return Task.CompletedTask;
        }
        public Task SendAsync(string text, CancellationToken ct = default) { lock (Sent) Sent.Add(text); return Task.CompletedTask; }
        public Task SendBinaryAsync(byte[] data, CancellationToken ct = default) => Task.CompletedTask;
        public Task CloseAsync(CancellationToken ct = default) { State = WSState.Disconnected; return Task.CompletedTask; }
        public void AddConnectListener(string id, WsConnectListener fn) { }
        public readonly List<string> Sent = new List<string>();
        private readonly Dictionary<string, WsMessageListener> msgs = new Dictionary<string, WsMessageListener>();
        public void AddMessageListener(string id, WsMessageListener fn) { msgs[id] = fn; }
        /// <summary>Simulates an inbound text frame.</summary>
        public void Push(string text) { foreach (var fn in new List<WsMessageListener>(msgs.Values)) fn(new WsMessage { Text = text }); }
        public void AddErrorListener(string id, WsErrorListener fn) { }
        public void AddCloseListener(string id, WsCloseListener fn) { close[id] = fn; }
        public void RemoveConnectListener(string id) { }
        public void RemoveMessageListener(string id) { }
        public void RemoveErrorListener(string id) { }
        public void RemoveCloseListener(string id) { close.Remove(id); }

        /// <summary>Simulates the server dropping the socket.</summary>
        public void ServerClose(int code)
        {
            State = WSState.Disconnected;
            foreach (var fn in new List<WsCloseListener>(close.Values))
                fn(new WsCloseInfo { Code = code, Reason = "x", WasClean = false });
        }
    }

    internal class ManualScheduler : IScheduler
    {
        public readonly List<Action> Once = new List<Action>();
        private class H : ISchedulerHandle { public bool IsActive { get; set; } = true; public void Cancel() { IsActive = false; } }
        public readonly List<KeyValuePair<TimeSpan, Action>> Periodic = new List<KeyValuePair<TimeSpan, Action>>();
        public ISchedulerHandle Schedule(TimeSpan interval, Action tick) { Periodic.Add(new KeyValuePair<TimeSpan, Action>(interval, tick)); return new H(); }
        public ISchedulerHandle ScheduleOnce(TimeSpan delay, Action tick) { Once.Add(tick); return new H(); }
        public void Cancel(ISchedulerHandle handle) { handle.Cancel(); }
        public void Dispose() { }

        /// <summary>Pops and runs the oldest pending one-shot, waiting for the follow-up to be scheduled.</summary>
        public void FireOldest(int expectedPendingAfter)
        {
            var tick = Once[0];
            Once.RemoveAt(0);
            tick();
            SpinWait.SpinUntil(() => Once.Count >= expectedPendingAfter, 2000);
        }
    }

    public class ManagedWsServiceTests
    {
        private StubCredentialManager creds = null!;
        private ManualScheduler sched = null!;
        private AccelByteInstance sdk = null!;

        [SetUp]
        public void Setup()
        {
            creds = new StubCredentialManager { Token = "tok-1" };
            sched = new ManualScheduler();
            sdk = new AccelByteInstance(new AccelByteConfig()
                .WithBaseURL("https://test.accelbyte.io")
                .WithNamespace("ns")
                .WithCredentialManager(creds)
                .WithScheduler(sched));
        }

        [Test]
        public void GetXxx_IsIdempotentAndCachedPerService()
        {
            var a = sdk.GetLobby(new StubWebSocketConnection());
            var b = sdk.GetLobby(new StubWebSocketConnection());   // second socket ignored
            Assert.AreSame(a, b);
            Assert.AreSame(sdk.GetChat(), sdk.GetChat());
            Assert.AreSame(sdk.GetDshub(), sdk.GetDshub());
            Assert.AreSame(sdk.GetWatchdog(), sdk.GetWatchdog());
        }

        [Test]
        public void GetXxx_DoesNotConnectAutomatically()
        {
            var sock = new StubWebSocketConnection();
            var lobby = sdk.GetLobby(sock);
            Assert.IsFalse(lobby.IsConnected);
            Assert.AreEqual(0, sock.ConnectCount);
        }

        [Test]
        public void State_FollowsTheConnection_ForEveryManagedService()
        {
            var sock = new StubWebSocketConnection();
            var lobby = sdk.GetLobby(sock);
            Assert.AreEqual(WSState.Disconnected, lobby.State);
            Async.Run(() => lobby.ConnectAsync());
            Assert.AreEqual(WSState.Connected, lobby.State);
            Assert.IsTrue(lobby.IsConnected);
            Async.Run(() => lobby.DisconnectAsync());
            Assert.AreEqual(WSState.Disconnected, lobby.State);

            Assert.AreEqual(WSState.Disconnected, sdk.GetChat(new StubWebSocketConnection()).State);
            Assert.AreEqual(WSState.Disconnected, sdk.GetDshub(new StubWebSocketConnection()).State);
            Assert.AreEqual(WSState.Disconnected, sdk.GetWatchdog(new StubWebSocketConnection()).State);
        }

        [Test]
        public void CustomSocket_HonouredOnFirstCallOnly()
        {
            var first = new StubWebSocketConnection();
            var second = new StubWebSocketConnection();
            var lobby = sdk.GetLobby(first);
            sdk.GetLobby(second);
            Async.Run(() => lobby.ConnectAsync());
            Assert.AreEqual(1, first.ConnectCount);
            Assert.AreEqual(0, second.ConnectCount);
        }

        [Test]
        public void EachService_OwnsItsConnection_LobbyAndChatConnectTogether()
        {
            var lobbySock = new StubWebSocketConnection();
            var chatSock = new StubWebSocketConnection();
            var lobby = sdk.GetLobby(lobbySock);
            var chat = sdk.GetChat(chatSock);

            Async.Run(() => lobby.ConnectAsync());
            Async.Run(() => chat.ConnectAsync());   // used to throw "already connected" on the shared socket

            Assert.IsTrue(lobby.IsConnected);
            Assert.IsTrue(chat.IsConnected);
            StringAssert.Contains("/lobby/", lobbySock.LastUrl);
            StringAssert.Contains("/chat/", chatSock.LastUrl);
            Assert.AreEqual("Bearer tok-1", lobbySock.LastHeaders!["Authorization"]);
        }

        [Test]
        public void Disconnect_ClosesAndDoesNotReconnect()
        {
            var sock = new StubWebSocketConnection();
            var lobby = sdk.GetLobby(sock);
            Async.Run(() => lobby.ConnectAsync());
            Async.Run(() => lobby.DisconnectAsync());
            Assert.IsFalse(lobby.IsConnected);
            Assert.AreEqual(0, sched.Once.Count);
        }

        [Test]
        public void Lobby_ReconnectsWithFreshToken_AfterDrop()
        {
            var sock = new StubWebSocketConnection();
            var lobby = sdk.GetLobby(sock);
            Async.Run(() => lobby.ConnectAsync());

            creds.Token = "tok-2";
            sock.ServerClose(1006);
            Assert.AreEqual(1, sched.Once.Count, "reconnect scheduled via scheduler");

            sched.FireOldest(0);
            SpinWait.SpinUntil(() => sock.ConnectCount == 2, 2000);
            Assert.AreEqual(2, sock.ConnectCount);
            Assert.AreEqual("Bearer tok-2", sock.LastHeaders!["Authorization"]);
            Assert.IsTrue(lobby.IsConnected);
        }

        [Test]
        public void Lobby_ClientDefault_StopsOnAuthCloseCode()
        {
            var sock = new StubWebSocketConnection();
            var lobby = sdk.GetLobby(sock);
            Async.Run(() => lobby.ConnectAsync());
            sock.ServerClose(4001);
            Assert.AreEqual(0, sched.Once.Count);
        }

        [Test]
        public void Dshub_ServerDefault_ReconnectsOnAnyCloseCode()
        {
            var sock = new StubWebSocketConnection();
            var dshub = sdk.GetDshub(sock);
            Async.Run(() => dshub.ConnectAsync());
            sock.ServerClose(4001);
            Assert.AreEqual(1, sched.Once.Count);
        }

        [Test]
        public void Watchdog_ServerDefault_GivesUpAfterTenAttempts()
        {
            var sock = new StubWebSocketConnection();
            var wd = sdk.GetWatchdog(sock);
            Async.Run(() => wd.ConnectAsync());
            sock.ServerClose(1006);
            sock.FailConnects = true;
            for (int i = 0; i < 9; i++)     // attempts 1..9 fail, each schedules the next
            {
                Assert.AreEqual(1, sched.Once.Count, "attempt " + (i + 1) + " scheduled");
                sched.FireOldest(1);
            }
            Assert.AreEqual(1, sched.Once.Count, "attempt 10 scheduled");
            sched.FireOldest(0);            // attempt 10 fails: the watchdog gives up
            Assert.AreEqual(0, sched.Once.Count, "nothing scheduled after the 10th attempt");
        }

        [Test]
        public void Chat_ClientDefault_GivesUpAfterMaxAttempts()
        {
            var sock = new StubWebSocketConnection();
            var chat = sdk.GetChat(sock);
            Async.Run(() => chat.ConnectAsync());
            sock.ServerClose(1006);
            sock.FailConnects = true;
            for (int i = 0; i < 9; i++)
                sched.FireOldest(1);
            Assert.AreEqual(1, sched.Once.Count, "still retrying before attempt 10");
            sched.FireOldest(0);
            Thread.Sleep(100);
            Assert.AreEqual(0, sched.Once.Count, "gave up after 10 failed attempts");
        }

        [Test]
        public void Interfaces_ExposeInnerBuses_PassThrough()
        {
            var lobby = sdk.GetLobby(new StubWebSocketConnection());
            Assert.IsNotNull(lobby.OnPartyInviteNotif);
            Assert.AreSame(lobby.OnPartyInviteNotif, lobby.OnPartyInviteNotif);
        }

        [Test]
        public void ObsoleteInstanceWebSocket_StillWorksForSourceCompat()
        {
#pragma warning disable CS0618
            Assert.IsNotNull(sdk.WebSocket);
#pragma warning restore CS0618
        }
    }
}
