// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.
using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;

namespace AccelByte.SDK
{
    /// <summary>
    /// Pure C# scheduler using Task.Delay loops — no UnityEngine dependency.
    /// Each scheduled task runs on the thread pool.
    /// </summary>
    public class DefaultScheduler : IScheduler
    {
        private readonly ConcurrentDictionary<DefaultSchedulerHandle, byte> handles
            = new ConcurrentDictionary<DefaultSchedulerHandle, byte>();
        private bool disposed;
        private readonly IDebugger debugger;

        public DefaultScheduler() { }

        /// <summary>Scheduler that logs (warn) a tick that throws instead of dropping it silently.</summary>
        public DefaultScheduler(IDebugger debugger) { this.debugger = debugger; }

        // A throwing tick is logged and swallowed: it must not kill the Schedule loop or leave an unobserved task exception.
        private void SafeTick(Action tick)
        {
            try { tick(); }
            catch (Exception ex)
            {
                try { debugger?.Warn("[Scheduler] tick threw " + ex.GetType().Name + ": " + LogRedactor.RedactText(ex.Message)); }
                catch { }
            }
        }

        public ISchedulerHandle Schedule(TimeSpan interval, Action tick)
        {
            var cts    = new CancellationTokenSource();
            var handle = new DefaultSchedulerHandle(cts, this);
            handles[handle] = 0;
            _ = RunLoopAsync(interval, tick, cts.Token, handle);
            return handle;
        }

        public ISchedulerHandle ScheduleOnce(TimeSpan delay, Action tick)
        {
            var cts    = new CancellationTokenSource();
            var handle = new DefaultSchedulerHandle(cts, this);
            handles[handle] = 0;
            _ = RunOnceAsync(delay, tick, cts.Token, handle);
            return handle;
        }

        public void Cancel(ISchedulerHandle handle)
        {
            if (handle is DefaultSchedulerHandle h)
            {
                h.Cancel();
                handles.TryRemove(h, out _);
            }
        }

        private async Task RunLoopAsync(TimeSpan interval, Action tick,
            CancellationToken ct, DefaultSchedulerHandle handle)
        {
            try
            {
                while (!ct.IsCancellationRequested)
                {
                    await Task.Delay(interval, ct).ConfigureAwait(false);
                    if (!ct.IsCancellationRequested)
                        SafeTick(tick);
                }
            }
            catch (OperationCanceledException) { }
            finally { handles.TryRemove(handle, out _); }
        }

        private async Task RunOnceAsync(TimeSpan delay, Action tick,
            CancellationToken ct, DefaultSchedulerHandle handle)
        {
            try
            {
                await Task.Delay(delay, ct).ConfigureAwait(false);
                if (!ct.IsCancellationRequested)
                    SafeTick(tick);
            }
            catch (OperationCanceledException) { }
            finally
            {
                handle.MarkInactive();
                handles.TryRemove(handle, out _);
            }
        }

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            foreach (var h in handles.Keys) h.Cancel();
            handles.Clear();
        }
    }

    internal class DefaultSchedulerHandle : ISchedulerHandle
    {
        private readonly CancellationTokenSource cts;
        private readonly DefaultScheduler owner;
        private bool active = true;

        public bool IsActive => active && !cts.IsCancellationRequested;

        internal DefaultSchedulerHandle(CancellationTokenSource cts, DefaultScheduler owner)
        {
            this.cts   = cts;
            this.owner = owner;
        }

        public void Cancel()
        {
            active = false;
            if (!cts.IsCancellationRequested)
            {
                cts.Cancel();
                cts.Dispose();
            }
        }

        internal void MarkInactive() { active = false; }
    }
}
