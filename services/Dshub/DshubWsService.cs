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

namespace AccelByte.SDK.Services.Dshub
{
    /// <summary>
    /// Manages the WebSocket connection to AccelByte Dshub.
    /// Wire format: JSON envelope — dispatch on "topic" field.
    /// </summary>
    public class DshubWsService : IAccelByteManagedService
    {
        private readonly AccelByteInstance    sdk;
        private readonly IWebSocketConnection conn;

        private readonly object sessionLock = new object();
        private string sessionId;

        private static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(10);

        // ── Lifecycle buses ────────────────────────────────────────────────────
        public EventBus<Unit>     OnConnect    { get; } = new EventBus<Unit>();
        public EventBus<Unit>     OnDisconnect { get; } = new EventBus<Unit>();

        // ── Notification buses ─────────────────────────────────────────────────
        public EventBus<Expected<ConnectedNotif>> OnConnectedNotif { get; } = new EventBus<Expected<ConnectedNotif>>();
        public EventBus<Expected<DisconnectedNotif>> OnDisconnectedNotif { get; } = new EventBus<Expected<DisconnectedNotif>>();
        public EventBus<Expected<ServerClaimedNotif>> OnServerClaimedNotif { get; } = new EventBus<Expected<ServerClaimedNotif>>();
        public EventBus<Expected<BackfillProposalNotif>> OnBackfillProposalNotif { get; } = new EventBus<Expected<BackfillProposalNotif>>();
        public EventBus<Expected<SessionMemberChangedNotif>> OnSessionMemberChangedNotif { get; } = new EventBus<Expected<SessionMemberChangedNotif>>();
        public EventBus<Expected<SessionEndedNotif>> OnSessionEndedNotif { get; } = new EventBus<Expected<SessionEndedNotif>>();
        public EventBus<Expected<SessionServerSecretNotif>> OnSessionServerSecretNotif { get; } = new EventBus<Expected<SessionServerSecretNotif>>();
        public EventBus<Expected<BackfillTicketExpireNotif>> OnBackfillTicketExpireNotif { get; } = new EventBus<Expected<BackfillTicketExpireNotif>>();

        public DshubWsService(AccelByteInstance sdkInstance, IWebSocketConnection wsConn)
        {
            sdk  = sdkInstance;
            conn = wsConn;
            conn.AddMessageListener("dshub", msg =>
            {
                if (msg.IsBinary) return;
                Dispatch(msg.Text);
            });
        }

        /// <summary>Creates the service on its own connection (one connection per service). Does not touch the obsolete shared <c>sdk.WebSocket</c>.</summary>
        public static DshubWsService Create(AccelByteInstance sdkInstance)
            => new DshubWsService(sdkInstance, new DefaultWebSocketConnection());

        // ── Lifecycle ──────────────────────────────────────────────────────────

        /// <summary>Opens the WebSocket connection with auth and session headers.</summary>
        /// <param name="ct">Cancellation token.</param>
        /// <param name="extraHeaders">
        /// Optional additional headers merged into the WS handshake (e.g. "Entitlement" token).
        /// Caller-supplied values override SDK-built headers with the same key.
        /// </param>
        public async Task ConnectAsync(CancellationToken ct = default, Dictionary<string, string> extraHeaders = null)
        {
            string token = await sdk.Credentials.GetValidTokenAsync(ct).ConfigureAwait(false);
            var headers = new Dictionary<string, string>
            {
                ["Authorization"] = "Bearer " + token,
            };
            string sid;
            lock (sessionLock) sid = sessionId;
            if (!string.IsNullOrEmpty(sid))
                headers["X-Ab-ServerID"] = sid;
            if (extraHeaders != null)
                foreach (var kv in extraHeaders)
                    headers[kv.Key] = kv.Value;
            string wsUrl = BuildWsUrl("/dshub");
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
        public DshubWsService WithServerID(string id)
        {
            lock (sessionLock) sessionId = id;
            return this;
        }
        // ── Dispatcher ─────────────────────────────────────────────────────────

        private void Dispatch(string raw)
        {
            // json-envelope: {"topic":"<wire-key>","payload":{...fields...}} (Porting App. A Rule 4)
            JObject jobj;
            try { jobj = JObject.Parse(raw); }
            catch (System.Exception ex)
            {
                OnConnectedNotif.Publish(Expected<ConnectedNotif>.Fail(new WsError(ex.Message)));
                OnDisconnectedNotif.Publish(Expected<DisconnectedNotif>.Fail(new WsError(ex.Message)));
                OnServerClaimedNotif.Publish(Expected<ServerClaimedNotif>.Fail(new WsError(ex.Message)));
                OnBackfillProposalNotif.Publish(Expected<BackfillProposalNotif>.Fail(new WsError(ex.Message)));
                OnSessionMemberChangedNotif.Publish(Expected<SessionMemberChangedNotif>.Fail(new WsError(ex.Message)));
                OnSessionEndedNotif.Publish(Expected<SessionEndedNotif>.Fail(new WsError(ex.Message)));
                OnSessionServerSecretNotif.Publish(Expected<SessionServerSecretNotif>.Fail(new WsError(ex.Message)));
                OnBackfillTicketExpireNotif.Publish(Expected<BackfillTicketExpireNotif>.Fail(new WsError(ex.Message)));
                return;
            }
            string topic = (string)jobj["topic"] ?? "";
            // Fields live in "payload"; fall back to the top-level object only when payload is absent.
            JObject body = jobj["payload"] as JObject ?? jobj;

            switch (topic)
            {
                case "DSHUB_CONNECTED":
                    OnConnectedNotif.Publish(Expected<ConnectedNotif>.Ok(body.ToObject<ConnectedNotif>() ?? new ConnectedNotif()));
                    break;
                case "DSHUB_DISCONNECTED":
                    OnDisconnectedNotif.Publish(Expected<DisconnectedNotif>.Ok(body.ToObject<DisconnectedNotif>() ?? new DisconnectedNotif()));
                    break;
                case "serverClaimed":
                    OnServerClaimedNotif.Publish(Expected<ServerClaimedNotif>.Ok(body.ToObject<ServerClaimedNotif>() ?? new ServerClaimedNotif()));
                    break;
                case "BACKFILL_PROPOSAL":
                    OnBackfillProposalNotif.Publish(Expected<BackfillProposalNotif>.Ok(body.ToObject<BackfillProposalNotif>() ?? new BackfillProposalNotif()));
                    break;
                case "SESSION_MEMBER_CHANGED":
                    OnSessionMemberChangedNotif.Publish(Expected<SessionMemberChangedNotif>.Ok(body.ToObject<SessionMemberChangedNotif>() ?? new SessionMemberChangedNotif()));
                    break;
                case "SESSION_ENDED_NOTIF":
                    OnSessionEndedNotif.Publish(Expected<SessionEndedNotif>.Ok(body.ToObject<SessionEndedNotif>() ?? new SessionEndedNotif()));
                    break;
                case "SESSION_SERVER_SECRET":
                    OnSessionServerSecretNotif.Publish(Expected<SessionServerSecretNotif>.Ok(body.ToObject<SessionServerSecretNotif>() ?? new SessionServerSecretNotif()));
                    break;
                case "BACKFILL_TICKET_EXPIRE":
                    OnBackfillTicketExpireNotif.Publish(Expected<BackfillTicketExpireNotif>.Ok(body.ToObject<BackfillTicketExpireNotif>() ?? new BackfillTicketExpireNotif()));
                    break;
                default:
                    sdk.Debugger.Warn($"[DshubWs] unknown topic: {topic}");
                    break;
            }
        }

        // ── Request methods ────────────────────────────────────────────────────


        // ── Helpers ────────────────────────────────────────────────────────────

        private string BuildWsUrl(string path)
        {
            // service_urls override (Settings-Spec section 4), http(s) mapped to ws(s).
            return sdk.Config.ResolveServiceUrl(sdk.Config.BaseURL().TrimEnd('/') + path, webSocket: true);
        }
    }

    // ── Nested helper types ────────────────────────────────────────────────────

    public class MatchingAlly
    {
        [JsonProperty("matching_parties")]
        public List<MatchingParty>? MatchingParties { get; set; }
    }

    public class BackfillTicket
    {
        [JsonProperty("TicketID")]
        public string? TicketID { get; set; }
        [JsonProperty("MatchPool")]
        public string? MatchPool { get; set; }
        [JsonProperty("CreatedAt")]
        public DateTime? CreatedAt { get; set; }
        [JsonProperty("Latencies")]
        public Dictionary<string, long>? Latencies { get; set; }
        [JsonProperty("Players")]
        public List<BackfillTicketPlayer>? Players { get; set; }
    }

    public class ProposedTeam
    {
        [JsonProperty("TeamID")]
        public string? TeamID { get; set; }
        [JsonProperty("UserIDs")]
        public List<string>? UserIDs { get; set; }
        [JsonProperty("Parties")]
        public List<string>? Parties { get; set; }
    }

    public class SessionConfiguration
    {
        [JsonProperty("Type")]
        public string? Type { get; set; }
        [JsonProperty("MinPlayers")]
        public long? MinPlayers { get; set; }
        [JsonProperty("MaxPlayers")]
        public long? MaxPlayers { get; set; }
        [JsonProperty("Joinability")]
        public string? Joinability { get; set; }
        [JsonProperty("RequestedRegions")]
        public List<string>? RequestedRegions { get; set; }
        [JsonProperty("InactiveTimeout")]
        public long? InactiveTimeout { get; set; }
        [JsonProperty("InviteTimeout")]
        public long? InviteTimeout { get; set; }
    }

    public class SessionDSInformation
    {
        [JsonProperty("Server")]
        public SessionServer? Server { get; set; }
        [JsonProperty("StatusV2")]
        public string? StatusV2 { get; set; }
        [JsonProperty("RequestedAt")]
        public DateTime? RequestedAt { get; set; }
    }

    public class SessionMember
    {
        [JsonProperty("ID")]
        public string? ID { get; set; }
        [JsonProperty("Status")]
        public string? Status { get; set; }
        [JsonProperty("StatusV2")]
        public string? StatusV2 { get; set; }
        [JsonProperty("PreviousStatus")]
        public string? PreviousStatus { get; set; }
        [JsonProperty("PlatformID")]
        public string? PlatformID { get; set; }
        [JsonProperty("UpdatedAt")]
        public DateTime? UpdatedAt { get; set; }
    }

    public class SessionTeam
    {
        [JsonProperty("TeamID")]
        public string? TeamID { get; set; }
        [JsonProperty("UserIDs")]
        public List<string>? UserIDs { get; set; }
    }

    public class MatchingParty
    {
        [JsonProperty("party_id")]
        public string? PartyId { get; set; }
        [JsonProperty("party_attributes")]
        public Dictionary<string, object>? PartyAttributes { get; set; }
        [JsonProperty("party_members")]
        public List<MatchingPartyMember>? PartyMembers { get; set; }
    }

    public class BackfillTicketPlayer
    {
        [JsonProperty("PlayerID")]
        public string? PlayerID { get; set; }
        [JsonProperty("Attributes")]
        public Dictionary<string, object>? Attributes { get; set; }
    }

    public class SessionServer
    {
        [JsonProperty("Namespace")]
        public string? Namespace { get; set; }
        [JsonProperty("PodName")]
        public string? PodName { get; set; }
        [JsonProperty("ImageVersion")]
        public string? ImageVersion { get; set; }
        [JsonProperty("IP")]
        public string? IP { get; set; }
        [JsonProperty("AlternateIPs")]
        public List<string>? AlternateIPs { get; set; }
        [JsonProperty("Port")]
        public long? Port { get; set; }
        [JsonProperty("Ports")]
        public Dictionary<string, long>? Ports { get; set; }
        [JsonProperty("Protocol")]
        public string? Protocol { get; set; }
        [JsonProperty("Provider")]
        public string? Provider { get; set; }
        [JsonProperty("Region")]
        public string? Region { get; set; }
        [JsonProperty("Status")]
        public string? Status { get; set; }
        [JsonProperty("SessionID")]
        public string? SessionID { get; set; }
        [JsonProperty("Deployment")]
        public string? Deployment { get; set; }
        [JsonProperty("GameVersion")]
        public string? GameVersion { get; set; }
        [JsonProperty("IsOK")]
        public bool? IsOK { get; set; }
        [JsonProperty("LastUpdate")]
        public DateTime? LastUpdate { get; set; }
    }

    public class MatchingPartyMember
    {
        [JsonProperty("user_id")]
        public string? UserId { get; set; }
    }

    // ── Request types ──────────────────────────────────────────────────────────

    // ── Response types ─────────────────────────────────────────────────────────

    // ── Notification types ─────────────────────────────────────────────────────


    public class ConnectedNotif
    {
        [JsonProperty("connectionId")]
        public string? ConnectionId { get; set; }
    }


    public class DisconnectedNotif
    {
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        [JsonProperty("code")]
        public long? Code { get; set; }
        [JsonProperty("message")]
        public string? Message { get; set; }
    }


    public class ServerClaimedNotif
    {
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        [JsonProperty("session_id")]
        public string? SessionId { get; set; }
        [JsonProperty("game_mode")]
        public string? GameMode { get; set; }
        [JsonProperty("matching_allies")]
        public List<MatchingAlly>? MatchingAllies { get; set; }
    }


    public class BackfillProposalNotif
    {
        [JsonProperty("BackfillTicketID")]
        public string? BackfillTicketID { get; set; }
        [JsonProperty("ProposalID")]
        public string? ProposalID { get; set; }
        [JsonProperty("MatchPool")]
        public string? MatchPool { get; set; }
        [JsonProperty("MatchSessionID")]
        public string? MatchSessionID { get; set; }
        [JsonProperty("ProposedTeams")]
        public List<ProposedTeam>? ProposedTeams { get; set; }
        [JsonProperty("AddedTickets")]
        public List<BackfillTicket>? AddedTickets { get; set; }
    }


    public class SessionMemberChangedNotif
    {
        [JsonProperty("ID")]
        public string? ID { get; set; }
        [JsonProperty("Namespace")]
        public string? Namespace { get; set; }
        [JsonProperty("IsActive")]
        public bool? IsActive { get; set; }
        [JsonProperty("Members")]
        public List<SessionMember>? Members { get; set; }
        [JsonProperty("Teams")]
        public List<SessionTeam>? Teams { get; set; }
        [JsonProperty("DSInformation")]
        public SessionDSInformation? DSInformation { get; set; }
        [JsonProperty("BackfillTicketID")]
        public string? BackfillTicketID { get; set; }
        [JsonProperty("MatchPool")]
        public string? MatchPool { get; set; }
        [JsonProperty("Configuration")]
        public SessionConfiguration? Configuration { get; set; }
        [JsonProperty("CreatedAt")]
        public DateTime? CreatedAt { get; set; }
        [JsonProperty("UpdatedAt")]
        public DateTime? UpdatedAt { get; set; }
    }


    public class SessionEndedNotif
    {
        [JsonProperty("session_id")]
        public string? SessionId { get; set; }
        [JsonProperty("is_active")]
        public bool? IsActive { get; set; }
    }


    public class SessionServerSecretNotif
    {
        [JsonProperty("secret")]
        public string? Secret { get; set; }
    }


    public class BackfillTicketExpireNotif
    {
        [JsonProperty("ticket_id")]
        public string? TicketId { get; set; }
    }

}