// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using AccelByte.SDK;
using AccelByte.SDK.Services.Chat;
using AccelByte.SDK.Services.Lobby;
using AccelByte.SDK.WsUtil;

namespace AccelByte.SDK.Tests.EditMode
{
    /// <summary>
    /// Dispatch and request tests for the generated Lobby and Chat WebSocket services: the hand-mapped
    /// notification field blocks, the new ban events, and one request round trip each.
    /// </summary>
    [TestFixture]
    public class LobbyChatDispatchTests
    {
        private AccelByteInstance sdk = null!;

        [SetUp]
        public void Setup()
        {
            sdk = new AccelByteInstance(new AccelByteConfig()
                .WithBaseURL("https://test.accelbyte.io")
                .WithNamespace("ns")
                .WithCredentialManager(new StubCredentialManager()));
        }

        private static string Awesome(string type, params string[] fields)
            => "type: " + type + "\n" + string.Concat(fields.Select(f => f + "\n"));

        // ── Lobby notifications ────────────────────────────────────────────────

        [Test]
        public void Lobby_DsNotif_MapsScalarsBooleansAndLists()
        {
            var sock = new StubWebSocketConnection();
            var svc = new LobbyWsService(sdk, sock);
            DsNotif? got = null;
            svc.OnDsNotif.Subscribe(e => got = e.Value);

            sock.Push(Awesome("dsNotif", "ip: 1.2.3.4", "port: 7777", "isOK: true", "isOverrideGameVersion: false",
                "matchId: m1", "sessionId: s1", "serverVersion: 1.2", "podName: pod-1", "region: us-east",
                "alternateIPs: [5.6.7.8, 9.9.9.9]"));

            Assert.IsNotNull(got);
            Assert.AreEqual("1.2.3.4", got!.Ip);
            Assert.AreEqual(7777L, got.Port);
            Assert.AreEqual(true, got.IsOK);
            Assert.AreEqual(false, got.IsOverrideGameVersion);
            Assert.AreEqual("m1", got.MatchId);
            Assert.AreEqual("s1", got.SessionId);
            Assert.AreEqual("1.2", got.ServerVersion);
            Assert.AreEqual("pod-1", got.PodName);
            Assert.AreEqual("us-east", got.Region);
            CollectionAssert.AreEqual(new[] { "5.6.7.8", "9.9.9.9" }, got.AlternateIPs);
        }

        [Test]
        public void Lobby_DsNotif_UnparsableNumbersAndBooleansStayNull()
        {
            var sock = new StubWebSocketConnection();
            var svc = new LobbyWsService(sdk, sock);
            DsNotif? got = null;
            svc.OnDsNotif.Subscribe(e => got = e.Value);

            sock.Push(Awesome("dsNotif", "port: not-a-number", "isOK: maybe"));

            Assert.IsNotNull(got);
            Assert.IsNull(got!.Port);
            Assert.IsNull(got.IsOK);
        }

        [Test]
        public void Lobby_MatchmakingNotif_MapsDurationErrorCodeJoinableAndMembers()
        {
            var sock = new StubWebSocketConnection();
            var svc = new LobbyWsService(sdk, sock);
            MatchmakingNotif? got = null;
            svc.OnMatchmakingNotif.Subscribe(e => got = e.Value);

            sock.Push(Awesome("matchmakingNotif", "matchId: m1", "status: done", "duration: 30", "errorCode: 11",
                "joinable: true", "ticketId: t1", "gameMode: ranked", "partyMember: [u1,u2,]", "counterPartyMember: [u3,]"));

            Assert.IsNotNull(got);
            Assert.AreEqual("m1", got!.MatchId);
            Assert.AreEqual("done", got.Status);
            Assert.AreEqual(30L, got.Duration);
            Assert.AreEqual(11L, got.ErrorCode);
            Assert.AreEqual(true, got.Joinable);
            Assert.AreEqual("t1", got.TicketId);
            Assert.AreEqual("ranked", got.GameMode);
            CollectionAssert.AreEqual(new[] { "u1", "u2" }, got.PartyMember);
            CollectionAssert.AreEqual(new[] { "u3" }, got.CounterPartyMember);
        }

        [Test]
        public void Lobby_PartyDataUpdateNotif_MapsLeaderMembersAndUpdatedAt()
        {
            var sock = new StubWebSocketConnection();
            var svc = new LobbyWsService(sdk, sock);
            PartyDataUpdateNotif? got = null;
            svc.OnPartyDataUpdateNotif.Subscribe(e => got = e.Value);

            sock.Push(Awesome("partyDataUpdateNotif", "partyId: p1", "leader: u1", "namespace: ns",
                "members: [u1, u2]", "invitees: [u3,]", "updatedAt: 1700000000"));

            Assert.IsNotNull(got);
            Assert.AreEqual("p1", got!.PartyId);
            Assert.AreEqual("u1", got.Leader);
            Assert.AreEqual("ns", got.Namespace);
            Assert.AreEqual(1700000000L, got.UpdatedAt);
            CollectionAssert.AreEqual(new[] { "u1", "u2" }, got.Members);
            CollectionAssert.AreEqual(new[] { "u3" }, got.Invitees);
        }

        [Test]
        public void Lobby_UnknownType_IsIgnored()
        {
            var sock = new StubWebSocketConnection();
            var svc = new LobbyWsService(sdk, sock);
            var seen = 0;
            svc.OnDsNotif.Subscribe(_ => seen++);

            Assert.DoesNotThrow(() => sock.Push(Awesome("noSuchNotif", "a: b")));
            Assert.AreEqual(0, seen);
        }

        // ── Lobby request round trip ───────────────────────────────────────────

        [Test]
        public async Task Lobby_ChangeRegion_SendsRegionAndReturnsCodeAndId()
        {
            var sock = new StubWebSocketConnection();
            var svc = new LobbyWsService(sdk, sock);

            var pending = svc.ChangeRegionAsync(new WsChangeRegionRequest { Region = "eu-west" });

            Assert.AreEqual(1, sock.Sent.Count);
            var sent = AwesomeFormat.Parse(sock.Sent[0]);
            Assert.AreEqual("changeRegionRequest", sent.Type);
            Assert.AreEqual("eu-west", sent.Fields["region"]);

            sock.Push(Awesome("changeRegionResponse", "id: " + sent.Id, "code: 0"));
            var resp = await pending;

            Assert.AreEqual(0, resp.Code);
            Assert.AreEqual(sent.Id.ToString(), resp.Id);
        }

        // ── Chat notifications ─────────────────────────────────────────────────

        private static string Notif(string method, string paramsJson)
            => "{\"jsonrpc\":\"2.0\",\"method\":\"" + method + "\",\"params\":" + paramsJson + "}";

        [Test]
        public void Chat_BanChatNotif_IsRoutedAndKeepsStringEndDate()
        {
            var sock = new StubWebSocketConnection();
            var svc = new ChatWsService(sdk, sock);
            BanChatNotif? got = null;
            svc.OnBanChatNotif.Subscribe(e => got = e.Value);

            sock.Push(Notif("eventBanChat",
                "{\"userId\":\"u1\",\"namespace\":\"ns\",\"ban\":\"CHAT_ALL\",\"endDate\":\"2026-12-01T00:00:00Z\",\"reason\":\"spam\",\"enable\":true}"));

            Assert.IsNotNull(got);
            Assert.AreEqual("u1", got!.UserId);
            Assert.AreEqual("CHAT_ALL", got.Ban);
            Assert.AreEqual("2026-12-01T00:00:00Z", got.EndDate);
            Assert.AreEqual("spam", got.Reason);
            Assert.AreEqual(true, got.Enable);
        }

        [Test]
        public void Chat_UnbanTopicBanTopicUnbanAndTopicUpdated_AreRoutedToTheirOwnBus()
        {
            var sock = new StubWebSocketConnection();
            var svc = new ChatWsService(sdk, sock);
            UnbanChatNotif? unban = null;
            TopicBanChatNotif? topicBan = null;
            TopicUnbanChatNotif? topicUnban = null;
            TopicUpdatedNotif? updated = null;
            BanChatNotif? ban = null;
            svc.OnUnbanChatNotif.Subscribe(e => unban = e.Value);
            svc.OnTopicBanChatNotif.Subscribe(e => topicBan = e.Value);
            svc.OnTopicUnbanChatNotif.Subscribe(e => topicUnban = e.Value);
            svc.OnTopicUpdatedNotif.Subscribe(e => updated = e.Value);
            svc.OnBanChatNotif.Subscribe(e => ban = e.Value);

            sock.Push(Notif("eventUnbanChat", "{\"userId\":\"u1\"}"));
            sock.Push(Notif("eventTopicBanChat", "{\"userId\":\"u2\",\"topicId\":\"t1\"}"));
            sock.Push(Notif("eventTopicUnbanChat", "{\"userId\":\"u3\",\"topicId\":\"t1\"}"));
            sock.Push(Notif("eventTopicUpdated", "{\"topicId\":\"t9\"}"));

            Assert.IsNotNull(unban);
            Assert.IsNotNull(topicBan);
            Assert.IsNotNull(topicUnban);
            Assert.IsNotNull(updated);
            Assert.IsNull(ban, "no eventBanChat was sent");
            Assert.AreEqual("u1", unban!.UserId);
            Assert.AreEqual("u2", topicBan!.UserId);
            Assert.AreEqual("u3", topicUnban!.UserId);
            Assert.AreEqual("t9", updated!.TopicId);
        }

        // ── Chat request round trip ────────────────────────────────────────────

        [Test]
        public async Task Chat_UpdateTopic_SendsActionAndReturnsProcessed()
        {
            var sock = new StubWebSocketConnection();
            var svc = new ChatWsService(sdk, sock);

            var pending = svc.UpdateTopicAsync(new WsUpdateTopicRequest());

            Assert.AreEqual(1, sock.Sent.Count);
            var sent = JObject.Parse(sock.Sent[0]);
            Assert.AreEqual("actionUpdateTopic", (string?)sent["method"]);
            var id = (string?)sent["id"];
            Assert.IsFalse(string.IsNullOrEmpty(id));

            sock.Push("{\"jsonrpc\":\"2.0\",\"id\":\"" + id + "\",\"result\":{\"processed\":1}}");
            var resp = await pending;

            Assert.IsNotNull(resp);
            Assert.AreEqual(1L, resp.Processed);
        }
    }
}
