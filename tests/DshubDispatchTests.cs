// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System.Collections.Generic;
using NUnit.Framework;
using AccelByte.SDK;
using AccelByte.SDK.Services.Dshub;
using AccelByte.SDK.WsUtil;

namespace AccelByte.SDK.Tests.EditMode
{
    public class DshubDispatchTests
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

        [Test]
        public void Dispatch_DeserializesFromPayload_NotTopLevel()
        {
            var sock = new StubWebSocketConnection();
            var svc = new DshubWsService(sdk, sock);
            ConnectedNotif? got = null;
            svc.OnConnectedNotif.Subscribe(e => got = e.Value);
            sock.Push("{\"MessageID\":\"\",\"Code\":200,\"topic\":\"DSHUB_CONNECTED\",\"payload\":{\"connectionId\":\"conn-1\"}}");
            Assert.IsNotNull(got);
            Assert.AreEqual("conn-1", got!.ConnectionId);
        }

        [Test]
        public void Dispatch_ServerClaimed_ReadsSessionIdFromPayload()
        {
            var sock = new StubWebSocketConnection();
            var svc = new DshubWsService(sdk, sock);
            ServerClaimedNotif? got = null;
            svc.OnServerClaimedNotif.Subscribe(e => got = e.Value);
            sock.Push("{\"topic\":\"serverClaimed\",\"payload\":{\"session_id\":\"s-9\"}}");
            Assert.AreEqual("s-9", got!.SessionId);
        }
    }
}
