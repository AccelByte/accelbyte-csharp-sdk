// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;

namespace AccelByte.SDK
{
    /// <summary>
    /// Opaque handle returned by IScheduler.Schedule / ScheduleOnce.
    /// Hold it to cancel the periodic task later.
    /// </summary>
    public interface ISchedulerHandle
    {
        /// <summary>True while the scheduled task is still running.</summary>
        bool IsActive { get; }

        /// <summary>Stop this scheduled task. Idempotent — safe to call multiple times.</summary>
        void Cancel();
    }

    /// <summary>
    /// Self-driving periodic timer. The 6th executor on AccelByteInstance.
    ///
    /// Developers can attach their own work:
    ///   var handle = sdk.Scheduler.Schedule(TimeSpan.FromSeconds(30), () => MyWork());
    ///   sdk.Scheduler.Cancel(handle); // stop later
    ///
    /// There is NO minimum interval floor on IScheduler itself.
    /// Managed services enforce their own minimum intervals.
    ///
    /// Default impl: DefaultScheduler (Task.Delay loop, pure C#).
    /// Unity impl:   UnityScheduler   (MonoBehaviour.Update / WaitForSeconds coroutine).
    /// </summary>
    public interface IScheduler : IDisposable
    {
        /// <summary>
        /// Schedule a recurring action. Fires every <paramref name="interval"/> until cancelled
        /// or Dispose() is called.
        /// </summary>
        ISchedulerHandle Schedule(TimeSpan interval, Action tick);

        /// <summary>
        /// Schedule a one-shot action. Fires once after <paramref name="delay"/>, then self-cancels.
        /// </summary>
        ISchedulerHandle ScheduleOnce(TimeSpan delay, Action tick);

        /// <summary>Cancel a handle. Idempotent.</summary>
        void Cancel(ISchedulerHandle handle);
    }
}
