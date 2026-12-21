// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;

namespace AccelByte.SDK
{
    /// <summary>
    /// Wraps any <see cref="IWebSocketConnection"/> with auto-reconnect and heartbeat.
    /// The wrapped services (Lobby, Chat, DSHub, Watchdog) are unaware of this wrapper.
    /// </summary>
    public class WsResilientConnection : IWebSocketConnection, IWsReconnectEvents
    {
        private readonly IWebSocketConnection inner;
        private readonly WsReconnectPolicy    policy;
        private readonly IScheduler           scheduler;
        // null = reuse captured headers unchanged on reconnect
        private readonly Func<CancellationToken, Task<Dictionary<string, string>>> headersFactory;
        private readonly IDebugger debugger;

        private string url;
        private Dictionary<string, string> lastHeaders;
        private volatile bool manualClose;
        private CancellationTokenSource reconnectCts;
        private int  attemptCount;
        private volatile int lastCloseCode;   // close code that started the current outage; 0 = unknown
        private volatile ISchedulerHandle heartbeatHandle;
        private volatile ISchedulerHandle reconnectHandle;

        private readonly Func<DateTime> utcNow;
        private readonly Func<double>   nextDouble;
        private readonly object outageLock = new object();
        private DateTime? outageStart;      // first unexpected close of the current outage
        private bool      massiveFired;     // OnMassiveOutage fires once per outage

        /// <summary>Raised before each scheduled reconnect with the attempt number and the delay until it runs.</summary>
        public EventBus<WsReconnectAttempt> OnReconnectAttempt { get; } = new EventBus<WsReconnectAttempt>();

        /// <summary>Raised once per outage when disconnected longer than the policy's massive-outage threshold.</summary>
        public EventBus<WsMassiveOutage> OnMassiveOutage { get; } = new EventBus<WsMassiveOutage>();

        /// <summary>
        /// Raised each time an automatic reconnect succeeded, after the connect listeners ran. Not raised for
        /// the first connect or for a connect after an explicit close.
        /// </summary>
        public EventBus<Unit> OnReconnected { get; } = new EventBus<Unit>();

        /// <summary>
        /// Raised once per outage when the policy stops retrying (max attempts, total timeout, or a close code the
        /// policy does not retry), after the close listeners ran. The state is then Disconnected and nothing
        /// reconnects until the next explicit connect.
        /// </summary>
        public EventBus<Unit> OnGaveUp { get; } = new EventBus<Unit>();

        private readonly ConcurrentDictionary<string, WsConnectListener> connectListeners
            = new ConcurrentDictionary<string, WsConnectListener>();
        private readonly ConcurrentDictionary<string, WsMessageListener> messageListeners
            = new ConcurrentDictionary<string, WsMessageListener>();
        private readonly ConcurrentDictionary<string, WsErrorListener>   errorListeners
            = new ConcurrentDictionary<string, WsErrorListener>();
        private readonly ConcurrentDictionary<string, WsCloseListener>   closeListeners
            = new ConcurrentDictionary<string, WsCloseListener>();

        public WSState State
        {
            get
            {
                var s = inner.State;
                if (s == WSState.Connected)   return WSState.Connected;
                if (reconnectHandle != null && reconnectHandle.IsActive) return WSState.Connecting;
                return s;
            }
        }

        public WsResilientConnection(
            IWebSocketConnection inner,
            WsReconnectPolicy policy,
            IScheduler scheduler,
            Func<CancellationToken, Task<Dictionary<string, string>>> headersFactory,
            IDebugger debugger = null,
            Func<DateTime> utcNow = null,
            Func<double> nextDouble = null)
        {
            this.utcNow         = utcNow ?? (() => DateTime.UtcNow);
            this.nextDouble     = nextDouble; // null = shared Random
            this.inner          = inner      ?? throw new ArgumentNullException(nameof(inner));
            this.policy         = policy     ?? throw new ArgumentNullException(nameof(policy));
            this.scheduler      = scheduler  ?? throw new ArgumentNullException(nameof(scheduler));
            this.headersFactory = headersFactory; // nullable — null means reuse lastHeaders unchanged
            this.debugger       = debugger   ?? new NoOpDebugger();

            // Unique key so multiple WsResilientConnections sharing one inner connection don't overwrite each other.
            var listenerId = "__resilient_" + Guid.NewGuid().ToString("N");

            // Intercept inner listeners — forward to our upstream listeners
            this.inner.AddMessageListener(listenerId, msg =>
            {
                // A listener that throws (typically a decode failure) must not vanish: report it to the error listeners.
                foreach (var fn in messageListeners.Values)
                {
                    try { fn(msg); }
                    catch (Exception ex)
                    {
                        WarnListener("message", ex);
                        foreach (var efn in errorListeners.Values)
                            try { efn(ex); } catch (Exception ex2) { WarnListener("error", ex2); }
                    }
                }
            });
            this.inner.AddErrorListener(listenerId, err =>
            {
                foreach (var fn in errorListeners.Values)
                    try { fn(err); } catch (Exception ex) { WarnListener("error", ex); }
            });
            this.inner.AddConnectListener(listenerId, () =>
            {
                // fired by inner after a successful connect; upstream notified from ConnectAsync/AttemptReconnect
            });
            this.inner.AddCloseListener(listenerId, OnInnerClose);
        }

        public async Task ConnectAsync(string url, Dictionary<string, string> headers, CancellationToken ct = default)
        {
            this.url = url;
            lastHeaders = headers != null ? new Dictionary<string, string>(headers) : new Dictionary<string, string>();
            manualClose = false;
            Interlocked.Exchange(ref attemptCount, 0);
            ResetOutage();
            await inner.ConnectAsync(url, headers, ct).ConfigureAwait(false);
            StartHeartbeat();
            FireConnect();
            debugger.Info($"[WS] Connected to {SafeUrl(url)}");
        }

        /// <summary>Scheme, host, port and path only: no query string (tokens travel there), no user info.</summary>
        internal static string SafeUrl(string url)
        {
            if (string.IsNullOrEmpty(url)) return "";
            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri)) return "<unparsed url>";
            return uri.GetComponents(UriComponents.SchemeAndServer | UriComponents.Path, UriFormat.SafeUnescaped);
        }

        public Task SendAsync(string text, CancellationToken ct = default)
            => inner.SendAsync(text, ct);

        public Task SendBinaryAsync(byte[] data, CancellationToken ct = default)
            => inner.SendBinaryAsync(data, ct);

        public async Task CloseAsync(CancellationToken ct = default)
        {
            manualClose = true;
            ResetOutage();
            StopHeartbeat();
            StopReconnect();
            try { Volatile.Read(ref reconnectCts)?.Cancel(); } catch (ObjectDisposedException) { }
            await inner.CloseAsync(ct).ConfigureAwait(false);
            debugger.Info("[WS] Connection closed (manual)");
        }

        public void AddConnectListener (string id, WsConnectListener fn) => connectListeners[id] = fn;
        public void AddMessageListener (string id, WsMessageListener fn) => messageListeners[id] = fn;
        public void AddErrorListener   (string id, WsErrorListener   fn) => errorListeners[id]   = fn;
        public void AddCloseListener   (string id, WsCloseListener   fn) => closeListeners[id]   = fn;

        public void RemoveConnectListener (string id) => connectListeners.TryRemove(id, out _);
        public void RemoveMessageListener (string id) => messageListeners.TryRemove(id, out _);
        public void RemoveErrorListener   (string id) => errorListeners.TryRemove(id, out _);
        public void RemoveCloseListener   (string id) => closeListeners.TryRemove(id, out _);

        private void OnInnerClose(WsCloseInfo info)
        {
            StopHeartbeat();

            if (manualClose)
            {
                FireClose(info);
                return;
            }

            lastCloseCode = info.Code;

            if (policy.ShouldStop(info.Code))
            {
                GiveUp(info, "close code " + info.Code + " is not retried");
                return;
            }

            int attempts = Interlocked.CompareExchange(ref attemptCount, 0, 0);
            if (attempts >= policy.MaxAttempts)
            {
                GiveUp(info, "max reconnect attempts reached");
                return;
            }

            lock (outageLock)
            {
                if (outageStart == null) { outageStart = utcNow(); massiveFired = false; }
            }
            ScheduleReconnect(info);
        }

        // Schedules the next reconnect attempt, or gives up when the total reconnect timeout has elapsed.
        // The delay is clamped so a wake-up lands no later than the total-timeout and massive-outage deadlines.
        private void ScheduleReconnect(WsCloseInfo closeInfo)
        {
            TimeSpan elapsed;
            lock (outageLock) elapsed = outageStart.HasValue ? utcNow() - outageStart.Value : TimeSpan.Zero;

            CheckMassiveOutage(elapsed);

            var total = policy.TotalTimeout;
            if (elapsed >= total)
            {
                GiveUp(closeInfo ?? new WsCloseInfo { Code = 1006, Reason = "reconnect total timeout reached", WasClean = false },
                    "total reconnect time (" + total.TotalSeconds.ToString("F0", CultureInfo.InvariantCulture) + "s) reached");
                return;
            }

            var delay = policy.JitteredBackoffDelay(attemptCount, nextDouble);
            if (total - elapsed < delay) delay = total - elapsed;
            var threshold = policy.MassiveOutageThreshold;
            bool fired; lock (outageLock) fired = massiveFired;
            if (threshold > TimeSpan.Zero && !fired && threshold - elapsed < delay) delay = threshold - elapsed;
            if (delay < TimeSpan.Zero) delay = TimeSpan.Zero;

            int attempt = attemptCount + 1;
            int code = closeInfo != null ? closeInfo.Code : lastCloseCode;
            debugger.Warn("[WS] Reconnect attempt " + attempt + " of " + policy.MaxAttempts
                + " in " + delay.TotalSeconds.ToString("F1", CultureInfo.InvariantCulture) + "s (close code " + (code > 0 ? code.ToString() : "unknown") + ")");
            OnReconnectAttempt.Publish(new WsReconnectAttempt { Attempt = attempt, NextDelay = delay });
            reconnectHandle = scheduler.ScheduleOnce(delay, () =>
            {
                _ = AttemptReconnectAsync();
            });
        }

        private void CheckMassiveOutage(TimeSpan elapsed)
        {
            var threshold = policy.MassiveOutageThreshold;
            if (threshold <= TimeSpan.Zero || elapsed < threshold) return;
            lock (outageLock)
            {
                if (massiveFired || outageStart == null) return;
                massiveFired = true;
            }
            debugger.Warn("[WS] Massive outage: disconnected " + elapsed.TotalSeconds.ToString("F0", CultureInfo.InvariantCulture) + "s after "
                + attemptCount + " reconnect attempt(s)");
            OnMassiveOutage.Publish(new WsMassiveOutage { Disconnected = elapsed, Attempts = attemptCount });
        }

        // The policy stopped retrying: log it, tell the close listeners, then the give-up subscribers.
        private void GiveUp(WsCloseInfo info, string reason)
        {
            debugger.Warn("[WS] Giving up reconnect after " + attemptCount + " attempt(s): " + reason);
            ResetOutage();
            FireClose(info);
            OnGaveUp.Publish(default);
        }

        private void ResetOutage()
        {
            lock (outageLock) { outageStart = null; massiveFired = false; }
        }

        private async Task AttemptReconnectAsync()
        {
            if (manualClose) return;
            var cts = new CancellationTokenSource();
            var prev = Interlocked.Exchange(ref reconnectCts, cts);
            prev?.Dispose();
            if (manualClose) { cts.Cancel(); return; }
            try
            {
                // Start from the headers that worked on the last successful connect.
                var headers = new Dictionary<string, string>(lastHeaders ?? new Dictionary<string, string>());
                // If a factory is provided, merge its output (e.g. fresh Authorization token).
                // Factory entries overwrite matching keys; non-overlapping keys (e.g. X-Ab-ServerID) are kept.
                if (headersFactory != null)
                {
                    var overlay = await headersFactory(cts.Token).ConfigureAwait(false);
                    if (overlay != null)
                        foreach (var kv in overlay)
                            headers[kv.Key] = kv.Value;
                }
                await inner.ConnectAsync(url, headers, cts.Token).ConfigureAwait(false);
                if (manualClose)
                {
                    // CloseAsync ran while the connect was in flight: do not stay connected.
                    try { await inner.CloseAsync(CancellationToken.None).ConfigureAwait(false); } catch { }
                    return;
                }
                var attemptsNeeded = Interlocked.Exchange(ref attemptCount, 0);
                reconnectHandle = null;
                ResetOutage();
                StartHeartbeat();
                FireConnect();
                OnReconnected.Publish(default);
                debugger.Debug($"[WS] Reconnect succeeded after {attemptsNeeded} attempt(s)");
            }
            catch
            {
                if (manualClose) return;
                int failed = Interlocked.Increment(ref attemptCount);
                debugger.Warn("[WS] Reconnect attempt " + failed + " of " + policy.MaxAttempts + " failed");
                if (failed >= policy.MaxAttempts)
                {
                    GiveUp(new WsCloseInfo { Code = 1006, Reason = "max reconnect attempts reached", WasClean = false }, "max reconnect attempts reached");
                    return;
                }
                ScheduleReconnect(null);
            }
        }

        // Application-level heartbeat is intentionally not implemented here.
        // Keepalive is the transport's responsibility (ClientWebSocket.Options.KeepAliveInterval
        // sends RFC 6455 ping frames automatically). Empty text frames are invalid in both
        // AwesomeFormat (Lobby/DSHub) and JSON-RPC (Chat) and do not reset Chat's read deadline.
        // WsReconnectPolicy.HeartbeatInterval is reserved for future per-service overrides.

        private void StartHeartbeat() { }

        private void StopHeartbeat()
        {
            var h = heartbeatHandle;
            if (h != null)
            {
                heartbeatHandle = null;
                scheduler.Cancel(h);
            }
        }

        private void StopReconnect()
        {
            var h = reconnectHandle;
            if (h != null)
            {
                reconnectHandle = null;
                scheduler.Cancel(h);
            }
        }

        // A throwing listener is logged (redacted) and never breaks the reconnect chain or the other listeners.
        private void WarnListener(string kind, Exception ex)
        {
            try { debugger.Warn("[WS] " + kind + " listener threw " + ex.GetType().Name + ": " + LogRedactor.RedactText(ex.Message)); }
            catch { }
        }

        private void FireConnect()
        {
            foreach (var fn in connectListeners.Values)
                try { fn(); } catch (Exception ex) { WarnListener("connect", ex); }
        }

        private void FireClose(WsCloseInfo info)
        {
            foreach (var fn in closeListeners.Values)
                try { fn(info); } catch (Exception ex) { WarnListener("close", ex); }
        }
    }
}
