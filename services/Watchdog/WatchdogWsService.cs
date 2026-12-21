// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.



using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using AccelByte.SDK.WsUtil;

namespace AccelByte.SDK.Services.Watchdog
{
    /// <summary>
    /// Manages the WebSocket connection to AccelByte Watchdog.
    /// Wire format: keyed JSON — {"&lt;wire-key&gt;": &lt;payload&gt;}.
    /// </summary>
    public class WatchdogWsService : IAccelByteManagedService
    {
        private readonly AccelByteInstance    sdk;
        private readonly IWebSocketConnection conn;

        private readonly object sessionLock = new object();
        private string sessionId;
        private string overrideUrl;

        private static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(10);

        // ── Lifecycle buses ────────────────────────────────────────────────────
        public EventBus<Unit>     OnConnect    { get; } = new EventBus<Unit>();
        public EventBus<Unit>     OnDisconnect { get; } = new EventBus<Unit>();

        // ── Notification buses ─────────────────────────────────────────────────
        public EventBus<Expected<DrainNotif>> OnDrainNotif { get; } = new EventBus<Expected<DrainNotif>>();

        public WatchdogWsService(AccelByteInstance sdkInstance, IWebSocketConnection wsConn)
        {
            sdk  = sdkInstance;
            conn = wsConn;
            conn.AddMessageListener("watchdog", msg =>
            {
                if (msg.IsBinary) return;
                Dispatch(msg.Text);
            });
        }

        /// <summary>Creates the service on its own connection (one connection per service). Does not touch the obsolete shared <c>sdk.WebSocket</c>.</summary>
        public static WatchdogWsService Create(AccelByteInstance sdkInstance)
            => new WatchdogWsService(sdkInstance, new DefaultWebSocketConnection());

        // ── Lifecycle ──────────────────────────────────────────────────────────

        /// <summary>Opens the WebSocket connection with auth and session headers.</summary>
        /// <param name="ct">Cancellation token.</param>
        /// <param name="extraHeaders">
        /// Optional additional headers merged into the WS handshake (e.g. "Entitlement" token).
        /// Caller-supplied values override SDK-built headers with the same key.
        /// </param>
        public async Task ConnectAsync(CancellationToken ct = default, Dictionary<string, string> extraHeaders = null)
        {
            var headers = new Dictionary<string, string>();
            string sid;
            lock (sessionLock) sid = sessionId;
            if (!string.IsNullOrEmpty(sid))
                headers["ams-dsid"] = sid;
            if (extraHeaders != null)
                foreach (var kv in extraHeaders)
                    headers[kv.Key] = kv.Value;
            string wsUrl = overrideUrl ?? BuildWsUrl("/watchdog");
            await conn.ConnectAsync(wsUrl, headers, ct).ConfigureAwait(false);
            OnConnect.Publish(Unit.Value);
        }

        /// <summary>Performs a graceful WebSocket close.</summary>
        public async Task DisconnectAsync()
        {
            await conn.CloseAsync(default).ConfigureAwait(false);
            OnDisconnect.Publish(Unit.Value);
        }

        /// <summary>Session ID received from the server after connect (if any).</summary>
        public string SessionId { get { lock (sessionLock) return sessionId; } }

        /// <summary>Pre-sets the session/server ID used in the connect header.</summary>
        public WatchdogWsService WithDsId(string id)
        {
            lock (sessionLock) sessionId = id;
            return this;
        }
        /// <summary>Overrides the WebSocket URL used on connect.</summary>
        public WatchdogWsService WithUrl(string url)
        {
            overrideUrl = url;
            return this;
        }
        // ── Dispatcher ─────────────────────────────────────────────────────────

        private void Dispatch(string raw)
        {
            // keyed-json: {"<wire-key>": <payload>}
            JObject jobj;
            try { jobj = JObject.Parse(raw); }
            catch (System.Exception ex)
            {
                OnDrainNotif.Publish(Expected<DrainNotif>.Fail(new WsError(ex.Message)));
                return;
            }
            foreach (var prop in jobj.Properties())
            {
                switch (prop.Name)
                {
                    case "drain":
                        OnDrainNotif.Publish(Expected<DrainNotif>.Ok(prop.Value?.ToObject<DrainNotif>() ?? new DrainNotif()));
                        break;
                    default:
                        break;
                }
                break; // only first key
            }
        }

        // ── Send helper (keyed JSON) ───────────────────────────────────────────

        private async Task SendKeyedAsync(string wireKey, object payload, CancellationToken ct = default)
        {
            var wrapper = new JObject { [wireKey] = payload == null ? new JObject() : JToken.FromObject(payload) };
            string raw = wrapper.ToString(Formatting.None);
            await conn.SendAsync(raw, ct).ConfigureAwait(false);
        }

        // ── Request methods ────────────────────────────────────────────────────


        // ---- Lifecycle ----

        public Task ReadyAsync(WsReadyRequest req, CancellationToken ct = default)
            => SendKeyedAsync("ready", req, ct);


        // ---- Lifecycle ----

        public Task HeartbeatAsync(CancellationToken ct = default)
            => SendKeyedAsync("heartbeat", null, ct);


        // ---- Session ----

        public Task ClaimAsync(WsClaimRequest req, CancellationToken ct = default)
            => SendKeyedAsync("claim", req, ct);


        // ---- Session ----

        public Task ResetSessionTimeoutAsync(WsResetSessionTimeoutRequest req, CancellationToken ct = default)
            => SendKeyedAsync("reset_session_timeout", req, ct);


        // ── Helpers ────────────────────────────────────────────────────────────

        private string BuildWsUrl(string path)
        {
            // service_urls override (Settings-Spec section 4), http(s) mapped to ws(s).
            return sdk.Config.ResolveServiceUrl(sdk.Config.BaseURL().TrimEnd('/') + path, webSocket: true);
        }
    }

    // ── Request types ──────────────────────────────────────────────────────────

    public class WsReadyRequest
    {
        [JsonProperty("dsid")]
        public string Dsid { get; set; }
    }

    public class WsClaimRequest
    {
        [JsonProperty("sessionId")]
        public string SessionId { get; set; }
    }

    public class WsResetSessionTimeoutRequest
    {
        [JsonProperty("new_timeout")]
        public int? NewTimeout { get; set; }
    }

    // ── Response types ─────────────────────────────────────────────────────────

    // ── Notification types ─────────────────────────────────────────────────────


    public class DrainNotif
    {
        [JsonProperty("currentState")]
        public string? CurrentState { get; set; }
    }

}