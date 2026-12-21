// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using AccelByte.SDK;
using NUnit.Framework;

namespace AccelByte.SDK.Tests.EditMode
{
    [TestFixture]
    public class ManagedServicePrimitivesTests
    {
        // ── Unit ─────────────────────────────────────────────────────────────

        [Test]
        public void Unit_Value_IsDefault()
        {
            var u1 = Unit.Value;
            var u2 = default(Unit);
            Assert.AreEqual(u1, u2);
        }

        // ── WsError ──────────────────────────────────────────────────────────

        [Test]
        public void WsError_Message_And_Code_Stored()
        {
            var err = new WsError("parse failed", 42);
            Assert.AreEqual("parse failed", err.Message);
            Assert.AreEqual(42, err.Code);
        }

        [Test]
        public void WsError_NullMessage_StoredAsEmpty()
        {
            var err = new WsError(null);
            Assert.AreEqual(string.Empty, err.Message);
        }

        [Test]
        public void WsError_DefaultCode_IsZero()
        {
            var err = new WsError("msg");
            Assert.AreEqual(0, err.Code);
        }

        [Test]
        public void WsError_ToString_IncludesCode_WhenNonZero()
        {
            var err = new WsError("oops", 1001);
            StringAssert.Contains("1001", err.ToString());
            StringAssert.Contains("oops", err.ToString());
        }

        // ── Expected<T> ──────────────────────────────────────────────────────────

        [Test]
        public void Expected_Ok_IsOk_True()
        {
            var e = Expected<int>.Ok(42);
            Assert.IsTrue(e.IsOk);
            Assert.AreEqual(42, e.Value);
        }

        [Test]
        public void Expected_Fail_IsOk_False()
        {
            var err = new WsError("bad parse", 5);
            var e   = Expected<int>.Fail(err);
            Assert.IsFalse(e.IsOk);
            Assert.AreEqual("bad parse", e.Error.Message);
            Assert.AreEqual(5,           e.Error.Code);
        }

        [Test]
        public void Expected_Ok_AccessingError_ReturnsDefault()
        {
            var e = Expected<string>.Ok("hello");
            Assert.AreEqual(default(WsError), e.Error);
        }

        [Test]
        public void Expected_Fail_AccessingValue_ReturnsDefault()
        {
            var e = Expected<string>.Fail(new WsError("err"));
            Assert.AreEqual(default(string), e.Value);
        }

        [Test]
        public void Expected_Struct_IsValueType()
        {
            Assert.IsTrue(typeof(Expected<int>).IsValueType);
        }

        // ── EventBus<T> + ScopedSub<T> ───────────────────────────────────────────

        [Test]
        public void EventBus_Subscribe_ReceivesPublishedValue()
        {
            var bus      = new EventBus<int>();
            int received = -1;

            using (bus.Subscribe(v => received = v))
            {
                bus.Publish(99);
            }

            Assert.AreEqual(99, received);
        }

        [Test]
        public void EventBus_AfterDispose_DoesNotReceive()
        {
            var bus      = new EventBus<string>();
            int callCount = 0;

            var sub = bus.Subscribe(_ => callCount++);
            sub.Dispose();
            bus.Publish("hello");

            Assert.AreEqual(0, callCount);
        }

        [Test]
        public void EventBus_MultipleSubscribers_AllReceive()
        {
            var bus = new EventBus<int>();
            int a = 0, b = 0;

            using (bus.Subscribe(v => a = v))
            using (bus.Subscribe(v => b = v))
            {
                bus.Publish(7);
            }

            Assert.AreEqual(7, a);
            Assert.AreEqual(7, b);
        }

        [Test]
        public void EventBus_DisposeOneSub_OtherStillReceives()
        {
            var bus = new EventBus<int>();
            int a = 0, b = 0;

            var sub1 = bus.Subscribe(v => a = v);
            using (bus.Subscribe(v => b = v))
            {
                sub1.Dispose();
                bus.Publish(3);
            }

            Assert.AreEqual(0, a);
            Assert.AreEqual(3, b);
        }

        [Test]
        public void EventBus_DoubleDispose_NoThrow()
        {
            var bus = new EventBus<int>();
            var sub = bus.Subscribe(_ => { });
            sub.Dispose();
            Assert.DoesNotThrow(() => sub.Dispose());
        }

        [Test]
        public void EventBus_SubscriberThrows_OtherSubscribersStillReceive()
        {
            var bus = new EventBus<int>();
            int secondReceived = -1;

            bus.Subscribe(_ => throw new System.InvalidOperationException("bad subscriber"));
            using (bus.Subscribe(v => secondReceived = v))
            {
                Assert.DoesNotThrow(() => bus.Publish(42));
            }

            Assert.AreEqual(42, secondReceived);
        }

        [Test]
        public void ScopedSub_IsValueType()
        {
            Assert.IsTrue(typeof(ScopedSub<int>).IsValueType);
        }

        // ── IAccelByteManagedService ──────────────────────────────────────────────

        [Test]
        public void IAccelByteManagedService_ExtendsIAccelByteService()
        {
            Assert.IsTrue(typeof(IAccelByteService).IsAssignableFrom(typeof(IAccelByteManagedService)));
        }

        [Test]
        public void IAccelByteManagedService_HasConnectAsync()
        {
            var method = typeof(IAccelByteManagedService).GetMethod("ConnectAsync");
            Assert.IsNotNull(method, "ConnectAsync must be on IAccelByteManagedService");
        }

        [Test]
        public void IAccelByteManagedService_HasDisconnectAsync()
        {
            var method = typeof(IAccelByteManagedService).GetMethod("DisconnectAsync");
            Assert.IsNotNull(method, "DisconnectAsync must be on IAccelByteManagedService");
        }

        [Test]
        public void StubManagedService_ImplementsInterface()
        {
            IAccelByteManagedService svc = new StubManagedService();
            Assert.IsNotNull(svc);
        }

        // ── Composition: EventBus<Expected<T>> — simulates generated WS service ──

        [Test]
        public void EventBus_Expected_Ok_ReceivedBySubscriber()
        {
            var bus = new EventBus<Expected<string>>();
            Expected<string> received = default;

            using (bus.Subscribe(e => received = e))
            {
                bus.Publish(Expected<string>.Ok("friend_online"));
            }

            Assert.IsTrue(received.IsOk);
            Assert.AreEqual("friend_online", received.Value);
        }

        [Test]
        public void EventBus_Expected_Fail_ReceivedBySubscriber()
        {
            var bus = new EventBus<Expected<string>>();
            Expected<string> received = default;

            using (bus.Subscribe(e => received = e))
            {
                bus.Publish(Expected<string>.Fail(new WsError("parse error", 99)));
            }

            Assert.IsFalse(received.IsOk);
            Assert.AreEqual("parse error", received.Error.Message);
            Assert.AreEqual(99,            received.Error.Code);
        }

        [Test]
        public void EventBus_Unit_LifecycleBus_Fires()
        {
            var onConnect = new EventBus<Unit>();
            bool fired = false;

            using (onConnect.Subscribe(_ => fired = true))
            {
                onConnect.Publish(Unit.Value);
            }

            Assert.IsTrue(fired);
        }

        [Test]
        public void EventBus_NoSubscriber_PublishDoesNotThrow()
        {
            var bus = new EventBus<Expected<int>>();
            Assert.DoesNotThrow(() => bus.Publish(Expected<int>.Ok(1)));
        }

        [Test]
        public void EventBus_SubscribeAfterPublish_DoesNotReceivePastEvents()
        {
            var bus = new EventBus<int>();
            int received = -1;

            bus.Publish(42);
            using (bus.Subscribe(v => received = v))
            {
                // no publish here — bus is not a replay bus
            }

            Assert.AreEqual(-1, received);
        }
    }

    internal class StubManagedService : IAccelByteManagedService
    {
        public System.Threading.Tasks.Task ConnectAsync(
            System.Threading.CancellationToken ct = default,
            System.Collections.Generic.Dictionary<string, string> extraHeaders = null)
            => System.Threading.Tasks.Task.CompletedTask;

        public System.Threading.Tasks.Task DisconnectAsync()
            => System.Threading.Tasks.Task.CompletedTask;
    }
}
