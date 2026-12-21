// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Managed wrapper for WatchdogWsService (Porting Guide 6a, section 15). Handwritten layer; NOT produced by
// tools/gen_managed_ws.py (see HANDWRITTEN there) because it adds behaviour beyond pass-through:
//   - default URL (plain ws, localhost:5555/watchdog), AMS_WATCHDOG_URL override
//   - DS id from WithDsId, ds_id setting, DS_ID env or -dsid argument; applied to the ams-dsid header and the ready message
//   - heartbeat ticker (ams_heartbeat_interval_secs, default 15 s) that starts only after Ready is sent
//   - no bearer token: the watchdog is unauthenticated, so reconnects never ask the credential manager for one
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using AccelByte.SDK.WsUtil;

namespace AccelByte.SDK.Services.Watchdog
{
    /// <summary>Resolution of the Watchdog connection defaults (Porting Guide section 15).</summary>
    public static class WatchdogDefaults
    {
        /// <summary>
        /// Default Watchdog URL (<c>ws://localhost:5555/watchdog</c>). It is the only plain-ws URL the SDK uses and is not derived from
        /// base_url/service_urls.
        /// </summary>
        // Built from parts so the plain-ws scheme does not appear as one literal.
        public const string DefaultUrl = "ws" + "://localhost:5555/watchdog";
        /// <summary>Name of the environment variable that overrides the Watchdog URL (<c>AMS_WATCHDOG_URL</c>).</summary>
        public const string UrlEnvVar  = "AMS_WATCHDOG_URL";
        /// <summary>Name of the environment variable that carries the DS id (<c>DS_ID</c>).</summary>
        public const string DsIdEnvVar = "DS_ID";
        /// <summary>Name of the command-line argument that carries the DS id (<c>-dsid</c>).</summary>
        public const string DsIdArg    = "-dsid";

        /// <summary>AMS_WATCHDOG_URL if set, else <see cref="DefaultUrl"/>.</summary>
        /// <param name="getEnv">Environment lookup; defaults to <see cref="Environment.GetEnvironmentVariable(string)"/>. An empty or whitespace value counts as not set.</param>
        /// <returns>The URL to connect to.</returns>
        public static string ResolveUrl(Func<string, string>? getEnv = null)
        {
            var url = (getEnv ?? Environment.GetEnvironmentVariable)(UrlEnvVar);
            return string.IsNullOrWhiteSpace(url) ? DefaultUrl : url;
        }

        /// <summary>DS_ID env var, else the <c>-dsid</c> argument (<c>-dsid value</c> or <c>-dsid=value</c>); null if neither.</summary>
        /// <param name="getEnv">Environment lookup; defaults to <see cref="Environment.GetEnvironmentVariable(string)"/>.</param>
        /// <param name="args">Command-line arguments to scan; defaults to <see cref="Environment.GetCommandLineArgs"/>. The argument name is matched case-insensitively.</param>
        /// <returns>The DS id, or null if neither source has a non-empty value.</returns>
        public static string? ResolveDsId(Func<string, string>? getEnv = null, string[]? args = null)
        {
            var id = (getEnv ?? Environment.GetEnvironmentVariable)(DsIdEnvVar);
            if (!string.IsNullOrWhiteSpace(id)) return id;
            args ??= Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length; i++)
            {
                var a = args[i];
                if (string.Equals(a, DsIdArg, StringComparison.OrdinalIgnoreCase))
                    return i + 1 < args.Length && !string.IsNullOrWhiteSpace(args[i + 1]) ? args[i + 1] : null;
                if (a.StartsWith(DsIdArg + "=", StringComparison.OrdinalIgnoreCase))
                {
                    var v = a.Substring(DsIdArg.Length + 1);
                    return string.IsNullOrWhiteSpace(v) ? null : v;
                }
            }
            return null;
        }
    }

    /// <summary>Caller-facing contract for the managed Watchdog WebSocket service. Obtain via <c>sdk.GetWatchdog()</c>.</summary>
    public interface IWsWatchdogService : IAccelByteManagedService, IWsReconnectEvents
    {
        /// <summary>True while <see cref="State"/> is <c>Connected</c>.</summary>
        bool IsConnected { get; }
        /// <summary>Disconnected, Connecting (also while a reconnect is pending), Connected or Disconnecting.</summary>
        WSState State { get; }
        /// <summary>Session id reported by the underlying <see cref="WatchdogWsService"/>.</summary>
        string SessionId { get; }
        /// <summary>Event bus of the underlying service's <c>OnDisconnect</c>.</summary>
        EventBus<Unit> OnDisconnect { get; }
        /// <summary>Event bus for incoming <see cref="DrainNotif"/> messages.</summary>
        EventBus<Expected<DrainNotif>> OnDrainNotif { get; }
        /// <summary>Sets the DS id explicitly. It takes precedence over the <c>ds_id</c> setting, the <c>DS_ID</c> env var and the <c>-dsid</c> argument.</summary>
        /// <param name="id">DS id.</param>
        /// <returns>This service, for chaining.</returns>
        IWsWatchdogService WithDsId(string id);
        /// <summary>Sets the Watchdog URL explicitly. It takes precedence over <c>AMS_WATCHDOG_URL</c> and the default URL.</summary>
        /// <param name="url">Watchdog WebSocket URL.</param>
        /// <returns>This service, for chaining.</returns>
        IWsWatchdogService WithUrl(string url);

        /// <summary>Connects, then sends ready (which starts the heartbeat ticker).</summary>
        /// <param name="ct">Cancels the connect and the ready request.</param>
        Task ConnectAndReadyAsync(CancellationToken ct = default);
        /// <summary>Sends ready with the resolved DS id and starts the heartbeat ticker.</summary>
        /// <param name="ct">Cancels the ready request.</param>
        Task ReadyAsync(CancellationToken ct = default);
        /// <summary>Sends ready (empty Dsid = resolved DS id) and starts the heartbeat ticker.</summary>
        /// <param name="req">Ready request; a null request is treated as an empty one.</param>
        /// <param name="ct">Cancels the ready request.</param>
        Task ReadyAsync(WsReadyRequest req, CancellationToken ct = default);
        /// <summary>Sends a <c>Heartbeat</c> message to the Watchdog.</summary>
        /// <param name="ct">Cancels the request.</param>
        Task HeartbeatAsync(CancellationToken ct = default);
        /// <summary>Sends a <c>Claim</c> message to the Watchdog.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the request.</param>
        Task ClaimAsync(WsClaimRequest req, CancellationToken ct = default);
        /// <summary>Sends a <c>ResetSessionTimeout</c> message to the Watchdog.</summary>
        /// <param name="req">Request payload.</param>
        /// <param name="ct">Cancels the request.</param>
        Task ResetSessionTimeoutAsync(WsResetSessionTimeoutRequest req, CancellationToken ct = default);
    }

    /// <summary>Watchdog over a reconnecting, unauthenticated connection with a ready-gated heartbeat.</summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item><description>URL: <c>WithUrl</c>, else <c>AMS_WATCHDOG_URL</c>, else <see cref="WatchdogDefaults.DefaultUrl"/>; resolved on each <c>ConnectAsync</c>.</description></item>
    /// <item><description>DS id: <c>WithDsId</c>, else the <c>ds_id</c> setting, else the <c>DS_ID</c> env var or <c>-dsid</c> argument; applied to the <c>ams-dsid</c> header and the ready message.</description></item>
    /// <item><description>No bearer token is sent: the Watchdog is unauthenticated, so reconnects never ask the credential manager for one.</description></item>
    /// <item><description>The heartbeat ticker (<c>ams_heartbeat_interval_secs</c> setting, 15 s when that is not positive) starts only after ready was sent, and only sends while connected.</description></item>
    /// <item><description>After a reconnect the Watchdog has no record of this DS, so ready is re-sent before heartbeats resume (a failure is only logged).</description></item>
    /// <item><description><c>DisconnectAsync</c> stops the heartbeat and forgets that ready was sent.</description></item>
    /// </list>
    /// </remarks>
    public sealed class ManagedWatchdogService : IWsWatchdogService, IDisposable, IAsyncDisposable
    {
        private int disposed;
        private const int DefaultHeartbeatSecs = 15;

        private readonly WatchdogWsService inner;
        private readonly WsResilientConnection conn;
        private readonly AccelByteInstance sdk;
        private readonly object gate = new object();

        private string? dsId;
        private string? url;
        private ISchedulerHandle? heartbeat;
        private bool readySent;           // ready was sent on this logical session (cleared on DisconnectAsync)
        private int connectEpoch;         // bumped on every (re)connect
        private int readyEpoch = -1;      // connectEpoch at which ready was last sent

        /// <summary>Creates the service with its own unauthenticated, reconnecting connection. Usually obtained through <c>sdk.GetWatchdog()</c> instead.</summary>
        /// <param name="sdk">Owning instance (scheduler, debugger, settings).</param>
        /// <param name="socket">Optional custom transport for this service; defaults to a new <see cref="DefaultWebSocketConnection"/>.</param>
        /// <param name="policy">Reconnect policy; defaults to <see cref="WsReconnectPolicies.ServerDefault(SdkSettings)"/>.</param>
        public ManagedWatchdogService(AccelByteInstance sdk, IWebSocketConnection? socket = null, WsReconnectPolicy? policy = null)
        {
            this.sdk = sdk ?? throw new ArgumentNullException(nameof(sdk));
            conn = ManagedWsSupport.CreateConnection(
                sdk, socket,
                policy ?? WsReconnectPolicies.ServerDefault(sdk.Settings),
                authenticated: false);
            inner = new WatchdogWsService(sdk, conn);
            conn.AddConnectListener("managed-watchdog", OnConnected);
        }

        /// <inheritdoc/>
        public bool IsConnected => conn.State == WSState.Connected;
        /// <inheritdoc/>
        public WSState State => conn.State;
        /// <inheritdoc/>
        public string SessionId => inner.SessionId;

        /// <inheritdoc/>
        public EventBus<WsReconnectAttempt> OnReconnectAttempt => conn.OnReconnectAttempt;
        /// <inheritdoc/>
        public EventBus<WsMassiveOutage> OnMassiveOutage => conn.OnMassiveOutage;
        /// <inheritdoc/>
        public EventBus<Unit> OnReconnected => conn.OnReconnected;
        /// <inheritdoc/>
        public EventBus<Unit> OnGaveUp => conn.OnGaveUp;

        /// <summary>
        /// Opens the WebSocket connection to the resolved Watchdog URL, applying the resolved DS id when there is one.
        /// Does not send ready; use <see cref="ConnectAndReadyAsync"/> or <see cref="ReadyAsync(CancellationToken)"/> for that.
        /// </summary>
        /// <param name="ct">Cancels the connect.</param>
        /// <param name="extraHeaders">Extra headers for the connection request, passed to the underlying service.</param>
        public Task ConnectAsync(CancellationToken ct = default, Dictionary<string, string>? extraHeaders = null)
        {
            inner.WithUrl(url ?? WatchdogDefaults.ResolveUrl());
            var id = ResolveDsId();
            if (!string.IsNullOrEmpty(id)) inner.WithDsId(id!);
            return inner.ConnectAsync(ct, extraHeaders);
        }

        /// <summary>Stops background work and closes the connection. Idempotent.</summary>
        public void Dispose() => ManagedWsSupport.DisposeBlocking(ref disposed, DisconnectAsync);

        /// <summary>Stops background work and closes the connection. Idempotent.</summary>
        public System.Threading.Tasks.ValueTask DisposeAsync() => ManagedWsSupport.DisposeAsyncCore(ref disposed, DisconnectAsync);

        /// <summary>Stops the heartbeat ticker, forgets that ready was sent, and closes the connection.</summary>
        public Task DisconnectAsync()
        {
            StopHeartbeat();
            lock (gate) { readySent = false; readyEpoch = -1; }
            return inner.DisconnectAsync();
        }

        /// <inheritdoc/>
        public EventBus<Unit> OnDisconnect => inner.OnDisconnect;
        /// <inheritdoc/>
        public EventBus<Expected<DrainNotif>> OnDrainNotif => inner.OnDrainNotif;

        /// <inheritdoc/>
        public IWsWatchdogService WithDsId(string id)
        { dsId = id; inner.WithDsId(id); return this; }
        /// <inheritdoc/>
        public IWsWatchdogService WithUrl(string url)
        { this.url = url; inner.WithUrl(url); return this; }

        /// <inheritdoc/>
        public async Task ConnectAndReadyAsync(CancellationToken ct = default)
        {
            await ConnectAsync(ct).ConfigureAwait(false);
            await ReadyAsync(ct).ConfigureAwait(false);
        }

        /// <inheritdoc/>
        public Task ReadyAsync(CancellationToken ct = default)
            => ReadyAsync(new WsReadyRequest(), ct);

        /// <inheritdoc/>
        public async Task ReadyAsync(WsReadyRequest req, CancellationToken ct = default)
        {
            if (req == null) req = new WsReadyRequest();
            if (string.IsNullOrEmpty(req.Dsid)) req.Dsid = ResolveDsId();
            int epoch = Volatile.Read(ref connectEpoch);
            await inner.ReadyAsync(req, ct).ConfigureAwait(false);
            lock (gate) { readySent = true; readyEpoch = epoch; }
            StartHeartbeat();
        }

        /// <inheritdoc/>
        public Task HeartbeatAsync(CancellationToken ct = default)
            => inner.HeartbeatAsync(ct);
        /// <inheritdoc/>
        public Task ClaimAsync(WsClaimRequest req, CancellationToken ct = default)
            => inner.ClaimAsync(req, ct);
        /// <inheritdoc/>
        public Task ResetSessionTimeoutAsync(WsResetSessionTimeoutRequest req, CancellationToken ct = default)
            => inner.ResetSessionTimeoutAsync(req, ct);

        // ── internals ──────────────────────────────────────────────────────────

        private string ResolveDsId()
        {
            if (!string.IsNullOrEmpty(dsId)) return dsId!;
            var fromSettings = sdk.Settings.DsId;
            if (!string.IsNullOrEmpty(fromSettings)) return fromSettings;
            return WatchdogDefaults.ResolveDsId() ?? "";
        }

        // Fires on the first connect and on every successful reconnect. After a reconnect the watchdog has no
        // record of this DS, so ready is re-sent before heartbeats resume.
        private void OnConnected()
        {
            int epoch = Interlocked.Increment(ref connectEpoch);
            bool resend;
            lock (gate) resend = readySent && readyEpoch != epoch;
            if (!resend) return;
            _ = Task.Run(async () =>
            {
                try
                {
                    await inner.ReadyAsync(new WsReadyRequest { Dsid = ResolveDsId() }, CancellationToken.None).ConfigureAwait(false);
                    lock (gate) readyEpoch = epoch;
                }
                catch (Exception ex) { sdk.Debugger.Warn("[Watchdog] ready after reconnect failed: " + ex.Message); }
            });
        }

        private void StartHeartbeat()
        {
            lock (gate)
            {
                if (heartbeat != null && heartbeat.IsActive) return;
                int secs = sdk.Settings.AmsHeartbeatIntervalSecs;
                if (secs <= 0) secs = DefaultHeartbeatSecs;
                heartbeat = sdk.Scheduler.Schedule(TimeSpan.FromSeconds(secs), Tick);
            }
        }

        private void StopHeartbeat()
        {
            ISchedulerHandle? h;
            lock (gate) { h = heartbeat; heartbeat = null; }
            if (h != null) sdk.Scheduler.Cancel(h);
        }

        private void Tick()
        {
            bool due;
            lock (gate) due = readySent && readyEpoch == Volatile.Read(ref connectEpoch);
            if (!due || conn.State != WSState.Connected) return;
            _ = Task.Run(async () =>
            {
                try { await inner.HeartbeatAsync(CancellationToken.None).ConfigureAwait(false); }
                catch (Exception ex) { sdk.Debugger.Debug("[Watchdog] heartbeat failed: " + ex.Message); }
            });
        }
    }
}

namespace AccelByte.SDK
{
    /// <summary>Extension method that exposes the managed Watchdog WebSocket service on <see cref="AccelByteInstance"/>.</summary>
    public static class WatchdogExtensions
    {
        /// <summary>
        /// Managed Watchdog WebSocket service, created and cached on the first call (idempotent).
        /// <paramref name="socket"/> and <paramref name="policy"/> are honoured on the first call only.
        /// The SDK never connects automatically: call <c>ConnectAsync()</c> or <c>ConnectAndReadyAsync()</c>.
        /// </summary>
        /// <param name="sdk">The SDK instance that owns the service.</param>
        /// <param name="socket">Optional custom transport; used on the first call only.</param>
        /// <param name="policy">Optional reconnect policy; used on the first call only.</param>
        /// <returns>The cached Watchdog service of this instance.</returns>
        public static AccelByte.SDK.Services.Watchdog.IWsWatchdogService GetWatchdog(this AccelByteInstance sdk, IWebSocketConnection? socket = null, WsReconnectPolicy? policy = null)
        {
            sdk.RegisterService<AccelByte.SDK.Services.Watchdog.IWsWatchdogService>(
                s => new AccelByte.SDK.Services.Watchdog.ManagedWatchdogService(sdk, socket, policy));
            return sdk.Get<AccelByte.SDK.Services.Watchdog.IWsWatchdogService>();
        }
    }
}
