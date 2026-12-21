// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// com.AccelByte.SDKv2/Tests/EditMode/DefaultSchedulerTests.cs
using System;
using System.Threading;
using NUnit.Framework;
using AccelByte.SDK;

namespace AccelByte.SDK.Tests.EditMode
{
    public class DefaultSchedulerTests
    {
        private DefaultScheduler _scheduler;

        [SetUp]
        public void SetUp() { _scheduler = new DefaultScheduler(); }

        [TearDown]
        public void TearDown() { _scheduler.Dispose(); }

        [Test]
        public void Schedule_FiresAfterInterval()
        {
            int callCount = 0;
            var done = new ManualResetEventSlim(false);

            _scheduler.Schedule(TimeSpan.FromMilliseconds(50), () =>
            {
                callCount++;
                done.Set();
            });

            bool fired = done.Wait(2000);
            Assert.IsTrue(fired, "Tick did not fire within 2s");
            Assert.GreaterOrEqual(callCount, 1);
        }

        [Test]
        public void Cancel_StopsHandle_NoMoreFires()
        {
            int callCount = 0;
            var firstFired = new ManualResetEventSlim(false);

            var handle = _scheduler.Schedule(TimeSpan.FromMilliseconds(50), () =>
            {
                callCount++;
                firstFired.Set();
            });

            firstFired.Wait(2000);
            handle.Cancel();
            Assert.IsFalse(handle.IsActive);

            int countAfterCancel = callCount;
            Thread.Sleep(200);
            Assert.AreEqual(countAfterCancel, callCount, "Ticks fired after Cancel");
        }

        [Test]
        public void ScheduleOnce_FiresExactlyOnce()
        {
            int callCount = 0;
            var done = new ManualResetEventSlim(false);

            var handle = _scheduler.ScheduleOnce(TimeSpan.FromMilliseconds(50), () =>
            {
                callCount++;
                done.Set();
            });

            done.Wait(2000);
            Thread.Sleep(200);
            Assert.AreEqual(1, callCount, "Expected exactly one fire");
            Assert.IsFalse(handle.IsActive, "Handle should be inactive after ScheduleOnce fires");
        }

        [Test]
        public void Dispose_CancelsAllHandles()
        {
            int callCount = 0;
            var firstFired = new ManualResetEventSlim(false);

            _scheduler.Schedule(TimeSpan.FromMilliseconds(50), () =>
            {
                callCount++;
                firstFired.Set();
            });

            firstFired.Wait(2000);
            _scheduler.Dispose();

            int countAfterDispose = callCount;
            Thread.Sleep(200);
            Assert.AreEqual(countAfterDispose, callCount, "Ticks fired after Dispose");
        }

        [Test]
        public void Cancel_IsIdempotent()
        {
            var handle = _scheduler.Schedule(TimeSpan.FromSeconds(10), () => { });
            Assert.DoesNotThrow(() =>
            {
                handle.Cancel();
                handle.Cancel();
                handle.Cancel();
            });
        }
    }
}
