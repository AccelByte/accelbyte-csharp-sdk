// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace AccelByte.SDK.Services.SessionHistory.Models
{
    public class ApimodelsAcquiringDS
    {
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        [JsonProperty("matchPool")]
        public string? MatchPool { get; set; }
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        [JsonProperty("region")]
        public string? Region { get; set; }
        [JsonProperty("success")]
        public bool? Success { get; set; }
        [JsonProperty("value")]
        public long? Value { get; set; }
    }

    public class ApimodelsAcquiringDsWaitTime
    {
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        [JsonProperty("matchPool")]
        public string? MatchPool { get; set; }
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        [JsonProperty("value")]
        public double? Value { get; set; }
    }

    public class ApimodelsCanceledMatchmakingTicket
    {
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        [JsonProperty("matchPool")]
        public string? MatchPool { get; set; }
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        [JsonProperty("value")]
        public long? Value { get; set; }
    }

    public class ApimodelsCreatedMatchmakingTicket
    {
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        [JsonProperty("matchPool")]
        public string? MatchPool { get; set; }
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        [JsonProperty("value")]
        public long? Value { get; set; }
    }

    public class ApimodelsEventMatchHistory
    {
        [JsonProperty("action")]
        public string Action { get; set; }
        [JsonProperty("match")]
        public ModelsMatch? Match { get; set; }
        [JsonProperty("matchID")]
        public string MatchID { get; set; }
        [JsonProperty("matchpool")]
        public string Matchpool { get; set; }
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        [JsonProperty("podName")]
        public string PodName { get; set; }
        [JsonProperty("ruleSet")]
        public string? RuleSet { get; set; }
        [JsonProperty("tickID")]
        public string? TickID { get; set; }
        [JsonProperty("timestamp")]
        public string Timestamp { get; set; }
    }

    public class ApimodelsExpiredMatchmakingTicket
    {
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        [JsonProperty("matchPool")]
        public string? MatchPool { get; set; }
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        [JsonProperty("value")]
        public long? Value { get; set; }
    }

    public class ApimodelsGameSessionDetail
    {
        [JsonProperty("active")]
        public bool Active { get; set; }
        [JsonProperty("created_at")]
        public string CreatedAt { get; set; }
        [JsonProperty("ds_status_v2")]
        public string DsStatusV2 { get; set; }
        [JsonProperty("ended")]
        public bool Ended { get; set; }
        [JsonProperty("histories")]
        public List<ApimodelsHistory> Histories { get; set; }
        [JsonProperty("joinability")]
        public string Joinability { get; set; }
        [JsonProperty("last_data")]
        public ModelsGameSession LastData { get; set; }
        [JsonProperty("match_pool")]
        public string MatchPool { get; set; }
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        [JsonProperty("persistent")]
        public bool Persistent { get; set; }
        [JsonProperty("pod_name")]
        public string PodName { get; set; }
        [JsonProperty("sessionID")]
        public string SessionID { get; set; }
        [JsonProperty("session_template")]
        public string SessionTemplate { get; set; }
        [JsonProperty("updated_at")]
        public string UpdatedAt { get; set; }
    }

    public class ApimodelsGameSessionDetailQueryResponse
    {
        [JsonProperty("data")]
        public List<ApimodelsGameSessionDetail> Data { get; set; }
        [JsonProperty("paging")]
        public ApimodelsPagination Paging { get; set; }
    }

    public class ApimodelsHistory
    {
        [JsonProperty("eventName")]
        public string EventName { get; set; }
        [JsonProperty("payload")]
        public ModelsGameSession Payload { get; set; }
        [JsonProperty("requesterClientID")]
        public string? RequesterClientID { get; set; }
        [JsonProperty("requesterUserID")]
        public string? RequesterUserID { get; set; }
        [JsonProperty("timestamp")]
        public string Timestamp { get; set; }
    }

    public class ApimodelsMatchLengthDuration
    {
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        [JsonProperty("matchPool")]
        public string? MatchPool { get; set; }
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        [JsonProperty("value")]
        public double? Value { get; set; }
    }

    public class ApimodelsMatchmakingDetail
    {
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        [JsonProperty("expiredAt")]
        public string? ExpiredAt { get; set; }
        [JsonProperty("gameSessionID")]
        public string? GameSessionID { get; set; }
        [JsonProperty("histories")]
        public List<ApimodelsMatchmakingHistory>? Histories { get; set; }
        [JsonProperty("matchPool")]
        public string? MatchPool { get; set; }
        [JsonProperty("matchRule")]
        public string? MatchRule { get; set; }
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        [JsonProperty("partySessionID")]
        public string? PartySessionID { get; set; }
        [JsonProperty("ruleSet")]
        public Dictionary<string, object>? RuleSet { get; set; }
        [JsonProperty("ticketID")]
        public string? TicketID { get; set; }
    }

    public class ApimodelsMatchmakingDetailQueryResponse
    {
        [JsonProperty("data")]
        public List<ApimodelsMatchmakingDetail> Data { get; set; }
        [JsonProperty("paging")]
        public ApimodelsPagination Paging { get; set; }
    }

    public class ApimodelsMatchmakingHistory
    {
        [JsonProperty("backfillProposal")]
        public ModelsBackfillProposal? BackfillProposal { get; set; }
        [JsonProperty("backfillTicket")]
        public ModelsBackfillTicket? BackfillTicket { get; set; }
        [JsonProperty("eventName")]
        public string? EventName { get; set; }
        [JsonProperty("requestedUserID")]
        public string? RequestedUserID { get; set; }
        [JsonProperty("ticket")]
        public ModelsTicket? Ticket { get; set; }
        [JsonProperty("timestamp")]
        public string? Timestamp { get; set; }
        [JsonProperty("unbackfillReason")]
        public string? UnbackfillReason { get; set; }
    }

    public class ApimodelsMatchMatchmaking
    {
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        [JsonProperty("matchPool")]
        public string? MatchPool { get; set; }
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        [JsonProperty("value")]
        public long? Value { get; set; }
    }

    public class ApimodelsMatchMatchmakingTicket
    {
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        [JsonProperty("matchPool")]
        public string? MatchPool { get; set; }
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        [JsonProperty("value")]
        public long? Value { get; set; }
    }

    public class ApimodelsPagination
    {
        [JsonProperty("first")]
        public string First { get; set; }
        [JsonProperty("last")]
        public string Last { get; set; }
        [JsonProperty("next")]
        public string Next { get; set; }
        [JsonProperty("previous")]
        public string Previous { get; set; }
    }

    public class ApimodelsPartyDetail
    {
        [JsonProperty("created_at")]
        public string CreatedAt { get; set; }
        [JsonProperty("histories")]
        public List<ApimodelsPartyHistory> Histories { get; set; }
        [JsonProperty("joinability")]
        public string Joinability { get; set; }
        [JsonProperty("last_data")]
        public ModelsParty LastData { get; set; }
        [JsonProperty("leader_id")]
        public string LeaderId { get; set; }
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        [JsonProperty("partySessionID")]
        public string PartySessionID { get; set; }
        [JsonProperty("session_template")]
        public string SessionTemplate { get; set; }
        [JsonProperty("updated_at")]
        public string UpdatedAt { get; set; }
    }

    public class ApimodelsPartyDetailQueryResponse
    {
        [JsonProperty("data")]
        public List<ApimodelsPartyDetail> Data { get; set; }
        [JsonProperty("paging")]
        public ApimodelsPagination Paging { get; set; }
    }

    public class ApimodelsPartyHistory
    {
        [JsonProperty("eventName")]
        public string EventName { get; set; }
        [JsonProperty("payload")]
        public ModelsParty Payload { get; set; }
        [JsonProperty("requesterClientID")]
        public string? RequesterClientID { get; set; }
        [JsonProperty("requesterUserID")]
        public string? RequesterUserID { get; set; }
        [JsonProperty("timestamp")]
        public string Timestamp { get; set; }
    }

    public class ApimodelsTicketDetailQueryResponse
    {
        [JsonProperty("data")]
        public List<ApimodelsTicketObservabilityDetail> Data { get; set; }
        [JsonProperty("paging")]
        public ApimodelsPagination Paging { get; set; }
    }

    public class ApimodelsTicketObservabilityDetail
    {
        [JsonProperty("action")]
        public string Action { get; set; }
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        [JsonProperty("expiredAt")]
        public string ExpiredAt { get; set; }
        [JsonProperty("game_mode")]
        public string GameMode { get; set; }
        [JsonProperty("history")]
        public List<ApimodelsTicketObservabilityHistory>? History { get; set; }
        [JsonProperty("lastData")]
        public ModelsTicketObservability? LastData { get; set; }
        [JsonProperty("matchId")]
        public string MatchId { get; set; }
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        [JsonProperty("party_id")]
        public string PartyId { get; set; }
        [JsonProperty("regions")]
        public string Regions { get; set; }
        [JsonProperty("remainingPlayersPerTicket")]
        public List<int>? RemainingPlayersPerTicket { get; set; }
        [JsonProperty("remainingTickets")]
        public int RemainingTickets { get; set; }
        [JsonProperty("requestedRegion")]
        public List<string>? RequestedRegion { get; set; }
        [JsonProperty("ruleSet")]
        public Dictionary<string, object>? RuleSet { get; set; }
        [JsonProperty("ticket")]
        public ModelsTicket? Ticket { get; set; }
        [JsonProperty("ticket_id")]
        public string TicketId { get; set; }
        [JsonProperty("timeToMatchSec")]
        public double? TimeToMatchSec { get; set; }
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        [JsonProperty("userIDs")]
        public List<string>? UserIDs { get; set; }
    }

    public class ApimodelsTicketObservabilityHistory
    {
        [JsonProperty("Action")]
        public string Action { get; set; }
        [JsonProperty("ExpiredAt")]
        public string ExpiredAt { get; set; }
        [JsonProperty("ID")]
        public string ID { get; set; }
        [JsonProperty("Payload")]
        public Dictionary<string, object> Payload { get; set; }
        [JsonProperty("PodName")]
        public string PodName { get; set; }
        [JsonProperty("TickID")]
        public long TickID { get; set; }
        [JsonProperty("Timestamp")]
        public string Timestamp { get; set; }
        [JsonProperty("party_id")]
        public string PartyId { get; set; }
        [JsonProperty("ticket_id")]
        public string TicketId { get; set; }
    }

    public class ApimodelsTotalActiveSession
    {
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        [JsonProperty("matchPool")]
        public string? MatchPool { get; set; }
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        [JsonProperty("region")]
        public string? Region { get; set; }
        [JsonProperty("value")]
        public long? Value { get; set; }
    }

    public class ApimodelsTotalPlayerPersession
    {
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        [JsonProperty("matchPool")]
        public string? MatchPool { get; set; }
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        [JsonProperty("region")]
        public string? Region { get; set; }
        [JsonProperty("value")]
        public double? Value { get; set; }
    }

    public class ApimodelsXRayAcquiringDsQueryResponse
    {
        [JsonProperty("data")]
        public List<ApimodelsAcquiringDS> Data { get; set; }
    }

    public class ApimodelsXRayAcquiringDsWaitTimeQueryResponse
    {
        [JsonProperty("data")]
        public List<ApimodelsAcquiringDsWaitTime> Data { get; set; }
    }

    /// <summary>Bulk request for submitting matchmaking observability records for a batch of tickets in a single call.</summary>
    public class ApimodelsXRayBulkTicketObservabilityRequest
    {
        /// <summary>List of individual ticket observability records to submit.</summary>
        [JsonProperty("ticketObservabilities")]
        public List<ApimodelsXRayTicketObservabilityRequest> TicketObservabilities { get; set; }
    }

    /// <summary>Response returned after submitting a bulk ticket observability request, containing the IDs of the created records.</summary>
    public class ApimodelsXRayBulkTicketObservabilityResponse
    {
        /// <summary>Ticket IDs of the observability records the server created.</summary>
        [JsonProperty("ticketIDs")]
        public List<string> TicketIDs { get; set; }
    }

    public class ApimodelsXRayCanceledMatchmakingTicketQueryResponse
    {
        [JsonProperty("data")]
        public List<ApimodelsCanceledMatchmakingTicket> Data { get; set; }
    }

    public class ApimodelsXRayCreatedMatchmakingTicketQueryResponse
    {
        [JsonProperty("data")]
        public List<ApimodelsCreatedMatchmakingTicket> Data { get; set; }
    }

    public class ApimodelsXRayExpiredMatchmakingTicketQueryResponse
    {
        [JsonProperty("data")]
        public List<ApimodelsExpiredMatchmakingTicket> Data { get; set; }
    }

    public class ApimodelsXRayMatchesQueryResponse
    {
        [JsonProperty("data")]
        public List<ApimodelsXRayTicketMatchesResult> Data { get; set; }
    }

    public class ApimodelsXRayMatchHistorQueryResponse
    {
        [JsonProperty("data")]
        public List<ApimodelsEventMatchHistory> Data { get; set; }
        [JsonProperty("paging")]
        public ApimodelsPagination Paging { get; set; }
    }

    public class ApimodelsXRayMatchLengthDurationQueryResponse
    {
        [JsonProperty("data")]
        public List<ApimodelsMatchLengthDuration> Data { get; set; }
    }

    public class ApimodelsXRayMatchMatchmakingQueryResponse
    {
        [JsonProperty("data")]
        public List<ApimodelsMatchMatchmaking> Data { get; set; }
    }

    public class ApimodelsXRayMatchMatchmakingTicketQueryResponse
    {
        [JsonProperty("data")]
        public List<ApimodelsMatchMatchmakingTicket> Data { get; set; }
    }

    public class ApimodelsXRayMatchPoolPodTickMatchResponse
    {
        [JsonProperty("data")]
        public List<ApimodelsEventMatchHistory> Data { get; set; }
    }

    public class ApimodelsXRayMatchPoolPodTickQueryResponse
    {
        [JsonProperty("data")]
        public List<ApimodelsXRayMatchPoolPodTickResult> Data { get; set; }
        [JsonProperty("paging")]
        public ApimodelsPagination Paging { get; set; }
    }

    public class ApimodelsXRayMatchPoolPodTickResult
    {
        [JsonProperty("podName")]
        public string PodName { get; set; }
        [JsonProperty("tickId")]
        public string TickId { get; set; }
        [JsonProperty("timestamp")]
        public string Timestamp { get; set; }
        [JsonProperty("totalMatchBackfilled")]
        public int TotalMatchBackfilled { get; set; }
        [JsonProperty("totalMatchCreated")]
        public int TotalMatchCreated { get; set; }
        [JsonProperty("totalMatchToBackfill")]
        public int TotalMatchToBackfill { get; set; }
        [JsonProperty("totalTicketBackfilled")]
        public int TotalTicketBackfilled { get; set; }
        [JsonProperty("totalTicketForBackfill")]
        public int TotalTicketForBackfill { get; set; }
        [JsonProperty("totalTicketForMatch")]
        public int TotalTicketForMatch { get; set; }
        [JsonProperty("totalTicketInQueue")]
        public int TotalTicketInQueue { get; set; }
        [JsonProperty("totalTicketMatched")]
        public int TotalTicketMatched { get; set; }
    }

    public class ApimodelsXRayMatchPoolPodTickTicketResponse
    {
        [JsonProperty("data")]
        public List<ModelsTicketStatus> Data { get; set; }
    }

    public class ApimodelsXRayMatchPoolQueryResponse
    {
        [JsonProperty("data")]
        public List<ApimodelsXRayMatchPoolResult> Data { get; set; }
    }

    public class ApimodelsXRayMatchPoolResult
    {
        [JsonProperty("podName")]
        public string PodName { get; set; }
    }

    public class ApimodelsXRayMatchTicketHistory
    {
        [JsonProperty("action")]
        public string Action { get; set; }
        [JsonProperty("match")]
        public ApimodelsEventMatchHistory? Match { get; set; }
        [JsonProperty("ticket")]
        public ModelsTicket? Ticket { get; set; }
        [JsonProperty("timestamp")]
        public string Timestamp { get; set; }
    }

    public class ApimodelsXRayMatchTicketHistoryQueryResponse
    {
        [JsonProperty("data")]
        public List<ApimodelsXRayMatchTicketHistory> Data { get; set; }
    }

    public class ApimodelsXRayTicketMatchesResult
    {
        [JsonProperty("ActualTimeToMatch")]
        public string? ActualTimeToMatch { get; set; }
        [JsonProperty("CreatedAt")]
        public string? CreatedAt { get; set; }
        [JsonProperty("IsPivot")]
        public bool? IsPivot { get; set; }
        [JsonProperty("Latencies")]
        public Dictionary<string, long>? Latencies { get; set; }
        [JsonProperty("MatchPool")]
        public string? MatchPool { get; set; }
        [JsonProperty("MatchedAt")]
        public string? MatchedAt { get; set; }
        [JsonProperty("Namespace")]
        public string? Namespace { get; set; }
        [JsonProperty("PartySessionID")]
        public string? PartySessionID { get; set; }
        [JsonProperty("Players")]
        public List<ModelsPlayerData>? Players { get; set; }
        [JsonProperty("ProposedProposal")]
        public ModelsProposedProposal? ProposedProposal { get; set; }
        [JsonProperty("RegionPreference")]
        public List<string>? RegionPreference { get; set; }
        [JsonProperty("TicketAttributes")]
        public Dictionary<string, object>? TicketAttributes { get; set; }
        [JsonProperty("TicketID")]
        public string? TicketID { get; set; }
        [JsonProperty("TimeToMatch")]
        public double? TimeToMatch { get; set; }
    }

    /// <summary>Matchmaking observability record for a single ticket, capturing state at a specific point in the matchmaking process.</summary>
    public class ApimodelsXRayTicketObservabilityRequest
    {
        /// <summary>Matchmaking result at the time of this record. Valid values: `matchFound`, `matchNotFound`, `flexed`.</summary>
        [JsonProperty("action")]
        public string Action { get; set; }
        [JsonProperty("activeAllianceRule")]
        public ModelsAllianceRule? ActiveAllianceRule { get; set; }
        /// <summary>List of matching rules that were active during this matchmaking tick.</summary>
        [JsonProperty("activeMatchingRule")]
        public List<ModelsMatchingRule>? ActiveMatchingRule { get; set; }
        /// <summary>Name of the matchmaking function that generated this record.</summary>
        [JsonProperty("function")]
        public string? Function { get; set; }
        /// <summary>Name of the match pool this ticket targets.</summary>
        [JsonProperty("gameMode")]
        public string GameMode { get; set; }
        /// <summary>Whether matchmaking processes this ticket as a backfill rather than a new match.</summary>
        [JsonProperty("isBackfillMatch")]
        public bool IsBackfillMatch { get; set; }
        /// <summary>Whether matchmaking flexed the rule set during this tick.</summary>
        [JsonProperty("isRuleSetFlexed")]
        public bool IsRuleSetFlexed { get; set; }
        /// <summary>Total matchmaking iterations run before finding a match.</summary>
        [JsonProperty("iteration")]
        public int? Iteration { get; set; }
        /// <summary>Unique identifier of the match created for this ticket. Populated only when the action is `matchFound`.</summary>
        [JsonProperty("matchID")]
        public string? MatchID { get; set; }
        /// <summary>Namespace the ticket belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Number of remaining players per ticket when matchmaking fails to find a match.</summary>
        [JsonProperty("remainingPlayersPerTicket")]
        public List<int>? RemainingPlayersPerTicket { get; set; }
        /// <summary>Number of remaining tickets in the pool when matchmaking fails to find a match.</summary>
        [JsonProperty("remainingTickets")]
        public int? RemainingTickets { get; set; }
        /// <summary>Unique identifier for the matchmaking session tick, used to distinguish concurrent matching sessions.</summary>
        [JsonProperty("sessionTickID")]
        public string SessionTickID { get; set; }
        /// <summary>Sequential tick counter identifying the matchmaking tick this record belongs to.</summary>
        [JsonProperty("tickID")]
        public long TickID { get; set; }
        /// <summary>Unique identifier of the matchmaking ticket.</summary>
        [JsonProperty("ticketID")]
        public string TicketID { get; set; }
        /// <summary>Time elapsed in seconds from ticket creation to match found. Populated only when the action is `matchFound`.</summary>
        [JsonProperty("timeToMatchSec")]
        public double? TimeToMatchSec { get; set; }
        /// <summary>Submission timestamp for this observability record. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("timestamp")]
        public string Timestamp { get; set; }
        /// <summary>Reason why the backfill attempt could not complete.</summary>
        [JsonProperty("unbackfillReason")]
        public string? UnbackfillReason { get; set; }
        /// <summary>Reason why matchmaking failed to find a match for this ticket.</summary>
        [JsonProperty("unmatchReason")]
        public string? UnmatchReason { get; set; }
    }

    /// <summary>Response returned after submitting a single ticket observability record.</summary>
    public class ApimodelsXRayTicketObservabilityResponse
    {
        /// <summary>Unique identifier for the newly created ticket observability record.</summary>
        [JsonProperty("ticketID")]
        public string TicketID { get; set; }
    }

    public class ApimodelsXRayTicketQueryResponse
    {
        [JsonProperty("data")]
        public List<ApimodelsXRayTicketResult> Data { get; set; }
        [JsonProperty("paging")]
        public ApimodelsPagination Paging { get; set; }
    }

    public class ApimodelsXRayTicketResult
    {
        [JsonProperty("elapsedTime")]
        public double ElapsedTime { get; set; }
        [JsonProperty("id")]
        public string Id { get; set; }
        [JsonProperty("isBackfill")]
        public bool? IsBackfill { get; set; }
        [JsonProperty("isPivot")]
        public bool? IsPivot { get; set; }
        [JsonProperty("matchpool")]
        public string Matchpool { get; set; }
        [JsonProperty("memberAttributes")]
        public Dictionary<string, object>? MemberAttributes { get; set; }
        [JsonProperty("podName")]
        public string PodName { get; set; }
        [JsonProperty("reason")]
        public string Reason { get; set; }
        [JsonProperty("region")]
        public string Region { get; set; }
        [JsonProperty("tickId")]
        public string TickId { get; set; }
        [JsonProperty("ticketId")]
        public string TicketId { get; set; }
        [JsonProperty("ticketStatus")]
        public string TicketStatus { get; set; }
        [JsonProperty("timestamp")]
        public string Timestamp { get; set; }
        [JsonProperty("totalPlayers")]
        public int? TotalPlayers { get; set; }
    }

    public class ApimodelsXRayTotalActiveSessionQueryResponse
    {
        [JsonProperty("currentActiveSession")]
        public int CurrentActiveSession { get; set; }
        [JsonProperty("data")]
        public List<ApimodelsTotalActiveSession> Data { get; set; }
    }

    public class ApimodelsXRayTotalPlayerPersessionAVGQueryResponse
    {
        [JsonProperty("data")]
        public List<ApimodelsTotalPlayerPersession> Data { get; set; }
    }

    public class EnvconfigConfiguration
    {
        /// <summary>in nano seconds</summary>
        [JsonProperty("SESSION_DELETION_GRACE_PERIOD")]
        public long? SESSIONDELETIONGRACEPERIOD { get; set; }
    }

    public class LogconfigConfiguration
    {
        [JsonProperty("logLevel")]
        public LogconfigConfigurationLogLevel? LogLevel { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum LogconfigConfigurationLogLevel
    {
        [EnumMember(Value = "debug")]
        Debug,
        [EnumMember(Value = "error")]
        Error,
        [EnumMember(Value = "fatal")]
        Fatal,
        [EnumMember(Value = "info")]
        Info,
        [EnumMember(Value = "panic")]
        Panic,
        [EnumMember(Value = "trace")]
        Trace,
        [EnumMember(Value = "warning")]
        Warning
    }

    /// <summary>Alliance size constraints used during matchmaking, specifying team count and players per team for a valid match.</summary>
    public class ModelsAllianceRule
    {
        /// <summary>Upper limit on the number of alliances (teams) in the match.</summary>
        [JsonProperty("max_number")]
        public int MaxNumber { get; set; }
        /// <summary>Lower limit on the number of alliances (teams) needed to form a match.</summary>
        [JsonProperty("min_number")]
        public int MinNumber { get; set; }
        /// <summary>Upper limit on players per alliance in the match.</summary>
        [JsonProperty("player_max_number")]
        public int PlayerMaxNumber { get; set; }
        /// <summary>Lower limit on players per alliance needed to form a match.</summary>
        [JsonProperty("player_min_number")]
        public int PlayerMinNumber { get; set; }
    }

    public class ModelsBackfillProposal
    {
        [JsonProperty("AddedTickets")]
        public List<ModelsTicket>? AddedTickets { get; set; }
        [JsonProperty("BackfillTicketID")]
        public string? BackfillTicketID { get; set; }
        [JsonProperty("CreatedAt")]
        public string? CreatedAt { get; set; }
        [JsonProperty("MatchPool")]
        public string? MatchPool { get; set; }
        [JsonProperty("MatchSessionID")]
        public string? MatchSessionID { get; set; }
        [JsonProperty("ProposalID")]
        public string? ProposalID { get; set; }
        [JsonProperty("ProposedTeams")]
        public List<ModelsTeam>? ProposedTeams { get; set; }
    }

    public class ModelsBackfillTicket
    {
        [JsonProperty("CreatedAt")]
        public string? CreatedAt { get; set; }
        [JsonProperty("MatchPool")]
        public string? MatchPool { get; set; }
        [JsonProperty("MatchSessionID")]
        public string? MatchSessionID { get; set; }
        [JsonProperty("MatchSessionVersion")]
        public int? MatchSessionVersion { get; set; }
        [JsonProperty("PartialMatch")]
        public ModelsMatch? PartialMatch { get; set; }
        [JsonProperty("TicketID")]
        public string? TicketID { get; set; }
    }

    public class ModelsDSInformation
    {
        [JsonProperty("RequestedAt")]
        public string? RequestedAt { get; set; }
        [JsonProperty("Server")]
        public ModelsGameServer? Server { get; set; }
        [JsonProperty("Status")]
        public string? Status { get; set; }
        [JsonProperty("StatusV2")]
        public string? StatusV2 { get; set; }
    }

    public class ModelsGameServer
    {
        [JsonProperty("alternate_ips")]
        public List<string>? AlternateIps { get; set; }
        [JsonProperty("custom_attribute")]
        public string? CustomAttribute { get; set; }
        [JsonProperty("deployment")]
        public string? Deployment { get; set; }
        [JsonProperty("game_version")]
        public string? GameVersion { get; set; }
        [JsonProperty("image_version")]
        public string? ImageVersion { get; set; }
        [JsonProperty("ip")]
        public string? Ip { get; set; }
        [JsonProperty("is_override_game_version")]
        public bool? IsOverrideGameVersion { get; set; }
        [JsonProperty("last_update")]
        public string? LastUpdate { get; set; }
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        [JsonProperty("pod_name")]
        public string? PodName { get; set; }
        [JsonProperty("port")]
        public int? Port { get; set; }
        [JsonProperty("ports")]
        public Dictionary<string, long>? Ports { get; set; }
        [JsonProperty("protocol")]
        public string? Protocol { get; set; }
        [JsonProperty("provider")]
        public string? Provider { get; set; }
        [JsonProperty("region")]
        public string? Region { get; set; }
        [JsonProperty("session_id")]
        public string? SessionId { get; set; }
        [JsonProperty("status")]
        public string? Status { get; set; }
    }

    public class ModelsGameSession
    {
        [JsonProperty("Attributes")]
        public Dictionary<string, object>? Attributes { get; set; }
        [JsonProperty("BackfillTicketID")]
        public string? BackfillTicketID { get; set; }
        [JsonProperty("Code")]
        public string? Code { get; set; }
        [JsonProperty("Configuration")]
        public ModelsSessionConfig? Configuration { get; set; }
        [JsonProperty("ConfigurationName")]
        public string? ConfigurationName { get; set; }
        [JsonProperty("CreatedAt")]
        public string? CreatedAt { get; set; }
        [JsonProperty("CreatedBy")]
        public string? CreatedBy { get; set; }
        [JsonProperty("DSInformation")]
        public ModelsDSInformation? DSInformation { get; set; }
        [JsonProperty("GameMode")]
        public string? GameMode { get; set; }
        [JsonProperty("ID")]
        public string? ID { get; set; }
        [JsonProperty("IsFull")]
        public bool? IsFull { get; set; }
        [JsonProperty("LeaderID")]
        public string? LeaderID { get; set; }
        [JsonProperty("MatchPool")]
        public string? MatchPool { get; set; }
        [JsonProperty("Members")]
        public List<ModelsUser>? Members { get; set; }
        [JsonProperty("Namespace")]
        public string? Namespace { get; set; }
        [JsonProperty("ProcessingTime")]
        public long? ProcessingTime { get; set; }
        [JsonProperty("Teams")]
        public List<ModelsGameSessionTeam>? Teams { get; set; }
        [JsonProperty("TicketIDs")]
        public List<string>? TicketIDs { get; set; }
        [JsonProperty("UpdatedAt")]
        public string? UpdatedAt { get; set; }
        [JsonProperty("Version")]
        public int? Version { get; set; }
        [JsonProperty("isActive")]
        public bool? IsActive { get; set; }
    }

    public class ModelsGameSessionTeam
    {
        [JsonProperty("parties")]
        public List<ModelsPartyMembers>? Parties { get; set; }
        [JsonProperty("teamID")]
        public string? TeamID { get; set; }
        [JsonProperty("userIDs")]
        public List<string>? UserIDs { get; set; }
    }

    public class ModelsMatch
    {
        [JsonProperty("Backfill")]
        public bool? Backfill { get; set; }
        [JsonProperty("ClientVersion")]
        public string? ClientVersion { get; set; }
        [JsonProperty("MatchAttributes")]
        public Dictionary<string, object>? MatchAttributes { get; set; }
        [JsonProperty("PivotID")]
        public string? PivotID { get; set; }
        [JsonProperty("RegionPreference")]
        public List<string>? RegionPreference { get; set; }
        [JsonProperty("ServerName")]
        public string? ServerName { get; set; }
        [JsonProperty("Teams")]
        public List<ModelsTeam>? Teams { get; set; }
        [JsonProperty("Tickets")]
        public List<ModelsMatchTicket>? Tickets { get; set; }
        [JsonProperty("Timestamp")]
        public string? Timestamp { get; set; }
    }

    public class ModelsMatchingAlly
    {
        [JsonProperty("matching_parties")]
        public List<ModelsMatchingParty> MatchingParties { get; set; }
    }

    public class ModelsMatchingParty
    {
        [JsonProperty("first_ticket_created_at")]
        public long FirstTicketCreatedAt { get; set; }
        [JsonProperty("party_attributes")]
        public Dictionary<string, object>? PartyAttributes { get; set; }
        [JsonProperty("party_id")]
        public string PartyId { get; set; }
        [JsonProperty("party_members")]
        public List<ModelsPartyMember> PartyMembers { get; set; }
        [JsonProperty("ticket_id")]
        public string TicketId { get; set; }
    }

    /// <summary>A single matching rule that defines how the matchmaker compares player attributes to find compatible opponents.</summary>
    public class ModelsMatchingRule
    {
        /// <summary>Player attribute name used in this rule, such as a skill rating or region.</summary>
        [JsonProperty("attribute")]
        public string Attribute { get; set; }
        /// <summary>Comparison operator applied to the attribute, such as "distance" or "equal".</summary>
        [JsonProperty("criteria")]
        public string Criteria { get; set; }
        /// <summary>Reference value used as the threshold or target for the comparison.</summary>
        [JsonProperty("reference")]
        public double Reference { get; set; }
    }

    public class ModelsMatchmakingResult
    {
        [JsonProperty("channel")]
        public string? Channel { get; set; }
        [JsonProperty("client_version")]
        public string? ClientVersion { get; set; }
        [JsonProperty("deployment")]
        public string? Deployment { get; set; }
        [JsonProperty("error_code")]
        public int? ErrorCode { get; set; }
        [JsonProperty("error_message")]
        public string? ErrorMessage { get; set; }
        [JsonProperty("game_mode")]
        public string? GameMode { get; set; }
        [JsonProperty("joinable")]
        public bool? Joinable { get; set; }
        [JsonProperty("match_id")]
        public string MatchId { get; set; }
        [JsonProperty("match_session_id")]
        public string? MatchSessionId { get; set; }
        [JsonProperty("matching_allies")]
        public List<ModelsMatchingAlly> MatchingAllies { get; set; }
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        [JsonProperty("party_attributes")]
        public Dictionary<string, object>? PartyAttributes { get; set; }
        [JsonProperty("party_id")]
        public string? PartyId { get; set; }
        [JsonProperty("queued_at")]
        public long QueuedAt { get; set; }
        [JsonProperty("region")]
        public string? Region { get; set; }
        [JsonProperty("server_name")]
        public string? ServerName { get; set; }
        [JsonProperty("status")]
        public string? Status { get; set; }
        [JsonProperty("ticket_id")]
        public string TicketId { get; set; }
        [JsonProperty("updated_at")]
        public string UpdatedAt { get; set; }
    }

    public class ModelsMatchTicket
    {
        [JsonProperty("ActualTimeToMatch")]
        public string? ActualTimeToMatch { get; set; }
        [JsonProperty("CreatedAt")]
        public string? CreatedAt { get; set; }
        [JsonProperty("IsPivot")]
        public bool? IsPivot { get; set; }
        [JsonProperty("Latencies")]
        public Dictionary<string, long>? Latencies { get; set; }
        [JsonProperty("MatchPool")]
        public string? MatchPool { get; set; }
        [JsonProperty("MatchedAt")]
        public string? MatchedAt { get; set; }
        [JsonProperty("Namespace")]
        public string? Namespace { get; set; }
        [JsonProperty("PartySessionID")]
        public string? PartySessionID { get; set; }
        [JsonProperty("Players")]
        public List<ModelsPlayerData>? Players { get; set; }
        [JsonProperty("ProposedProposal")]
        public ModelsProposedProposal? ProposedProposal { get; set; }
        [JsonProperty("RegionPreference")]
        public List<string>? RegionPreference { get; set; }
        [JsonProperty("TicketAttributes")]
        public Dictionary<string, object>? TicketAttributes { get; set; }
        [JsonProperty("TicketID")]
        public string? TicketID { get; set; }
        [JsonProperty("TimeToMatch")]
        public double? TimeToMatch { get; set; }
    }

    public class ModelsParty
    {
        [JsonProperty("Attributes")]
        public Dictionary<string, object>? Attributes { get; set; }
        [JsonProperty("Code")]
        public string? Code { get; set; }
        [JsonProperty("Configuration")]
        public ModelsSessionConfiguration? Configuration { get; set; }
        [JsonProperty("ConfigurationName")]
        public string? ConfigurationName { get; set; }
        [JsonProperty("CreatedAt")]
        public string? CreatedAt { get; set; }
        [JsonProperty("CreatedBy")]
        public string? CreatedBy { get; set; }
        [JsonProperty("ExpiredAt")]
        public string? ExpiredAt { get; set; }
        [JsonProperty("ID")]
        public string? ID { get; set; }
        [JsonProperty("IsActive")]
        public bool? IsActive { get; set; }
        [JsonProperty("IsFull")]
        public bool? IsFull { get; set; }
        [JsonProperty("LeaderID")]
        public string? LeaderID { get; set; }
        [JsonProperty("Members")]
        public List<ModelsUser>? Members { get; set; }
        [JsonProperty("Namespace")]
        public string? Namespace { get; set; }
        [JsonProperty("UpdatedAt")]
        public string? UpdatedAt { get; set; }
        [JsonProperty("Version")]
        public int? Version { get; set; }
    }

    public class ModelsPartyMember
    {
        [JsonProperty("extra_attributes")]
        public Dictionary<string, object>? ExtraAttributes { get; set; }
        [JsonProperty("user_id")]
        public string UserId { get; set; }
    }

    public class ModelsPartyMembers
    {
        [JsonProperty("partyID")]
        public string? PartyID { get; set; }
        [JsonProperty("userIDs")]
        public List<string>? UserIDs { get; set; }
    }

    public class ModelsPartyTeam
    {
        [JsonProperty("PartyID")]
        public string? PartyID { get; set; }
        [JsonProperty("UserIDs")]
        public List<string>? UserIDs { get; set; }
    }

    public class ModelsPlayerData
    {
        [JsonProperty("Attributes")]
        public Dictionary<string, object>? Attributes { get; set; }
        [JsonProperty("PartyID")]
        public string? PartyID { get; set; }
        [JsonProperty("PlatformID")]
        public string? PlatformID { get; set; }
        [JsonProperty("PlayerID")]
        public string? PlayerID { get; set; }
    }

    public class ModelsProposedProposal
    {
        [JsonProperty("BackfillID")]
        public string? BackfillID { get; set; }
        [JsonProperty("ProposalID")]
        public string? ProposalID { get; set; }
        [JsonProperty("Status")]
        public string? Status { get; set; }
    }

    public class ModelsSessionConfig
    {
        [JsonProperty("ClientVersion")]
        public string? ClientVersion { get; set; }
        [JsonProperty("Deployment")]
        public string? Deployment { get; set; }
        [JsonProperty("InactiveTimeout")]
        public int? InactiveTimeout { get; set; }
        [JsonProperty("InviteTimeout")]
        public int? InviteTimeout { get; set; }
        [JsonProperty("Joinability")]
        public string? Joinability { get; set; }
        [JsonProperty("MaxPlayers")]
        public int? MaxPlayers { get; set; }
        [JsonProperty("MinPlayers")]
        public int? MinPlayers { get; set; }
        [JsonProperty("Name")]
        public string? Name { get; set; }
        [JsonProperty("Persistent")]
        public bool? Persistent { get; set; }
        [JsonProperty("RequestedRegions")]
        public List<string>? RequestedRegions { get; set; }
        [JsonProperty("Type")]
        public string? Type { get; set; }
    }

    public class ModelsSessionConfiguration
    {
        [JsonProperty("ClientVersion")]
        public string? ClientVersion { get; set; }
        [JsonProperty("Deployment")]
        public string? Deployment { get; set; }
        [JsonProperty("InactiveTimeout")]
        public int? InactiveTimeout { get; set; }
        [JsonProperty("InviteTimeout")]
        public int? InviteTimeout { get; set; }
        [JsonProperty("Joinability")]
        public string? Joinability { get; set; }
        [JsonProperty("MaxPlayers")]
        public int? MaxPlayers { get; set; }
        [JsonProperty("MinPlayers")]
        public int? MinPlayers { get; set; }
        [JsonProperty("Persistent")]
        public bool? Persistent { get; set; }
        [JsonProperty("RequestedRegions")]
        public List<string>? RequestedRegions { get; set; }
        [JsonProperty("TextChat")]
        public bool? TextChat { get; set; }
        [JsonProperty("Type")]
        public string? Type { get; set; }
    }

    public class ModelsTeam
    {
        [JsonProperty("Parties")]
        public List<ModelsPartyTeam>? Parties { get; set; }
        [JsonProperty("TeamID")]
        public string? TeamID { get; set; }
        [JsonProperty("UserIDs")]
        public List<string>? UserIDs { get; set; }
    }

    public class ModelsTicket
    {
        [JsonProperty("CreatedAt")]
        public string? CreatedAt { get; set; }
        [JsonProperty("Latencies")]
        public Dictionary<string, long>? Latencies { get; set; }
        [JsonProperty("MatchPool")]
        public string? MatchPool { get; set; }
        [JsonProperty("MatchedAt")]
        public string? MatchedAt { get; set; }
        [JsonProperty("Namespace")]
        public string? Namespace { get; set; }
        [JsonProperty("PartySessionID")]
        public string? PartySessionID { get; set; }
        [JsonProperty("Players")]
        public List<ModelsPlayerData>? Players { get; set; }
        [JsonProperty("ProposedProposal")]
        public ModelsProposedProposal? ProposedProposal { get; set; }
        [JsonProperty("TicketAttributes")]
        public Dictionary<string, object>? TicketAttributes { get; set; }
        [JsonProperty("TicketID")]
        public string? TicketID { get; set; }
    }

    public class ModelsTicketData
    {
        [JsonProperty("action")]
        public string Action { get; set; }
        [JsonProperty("activeAllianceRule")]
        public ModelsAllianceRule? ActiveAllianceRule { get; set; }
        [JsonProperty("activeMatchingRule")]
        public List<ModelsMatchingRule>? ActiveMatchingRule { get; set; }
        [JsonProperty("elapsedTime")]
        public double? ElapsedTime { get; set; }
        [JsonProperty("function")]
        public string? Function { get; set; }
        [JsonProperty("gameMode")]
        public string GameMode { get; set; }
        [JsonProperty("isBackfillMatch")]
        public bool IsBackfillMatch { get; set; }
        [JsonProperty("isPivot")]
        public bool IsPivot { get; set; }
        [JsonProperty("isRuleSetFlexed")]
        public bool IsRuleSetFlexed { get; set; }
        [JsonProperty("iteration")]
        public int? Iteration { get; set; }
        [JsonProperty("matchID")]
        public string? MatchID { get; set; }
        [JsonProperty("matchedRegion")]
        public string MatchedRegion { get; set; }
        [JsonProperty("memberAttributes")]
        public Dictionary<string, object> MemberAttributes { get; set; }
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        [JsonProperty("partyID")]
        public string PartyID { get; set; }
        [JsonProperty("podName")]
        public string PodName { get; set; }
        [JsonProperty("remainingPlayersPerTicket")]
        public List<int>? RemainingPlayersPerTicket { get; set; }
        [JsonProperty("remainingTickets")]
        public int? RemainingTickets { get; set; }
        [JsonProperty("session")]
        public ModelsMatchmakingResult? Session { get; set; }
        [JsonProperty("sessionTickID")]
        public string SessionTickID { get; set; }
        [JsonProperty("tickID")]
        public long TickID { get; set; }
        [JsonProperty("timeToMatchSec")]
        public double? TimeToMatchSec { get; set; }
        [JsonProperty("timestamp")]
        public string Timestamp { get; set; }
        [JsonProperty("totalPlayers")]
        public int TotalPlayers { get; set; }
        [JsonProperty("unbackfillReason")]
        public string? UnbackfillReason { get; set; }
        [JsonProperty("unmatchReason")]
        public string? UnmatchReason { get; set; }
    }

    public class ModelsTicketObservability
    {
        [JsonProperty("ticket")]
        public ModelsTicketData Ticket { get; set; }
    }

    public class ModelsTicketStatus
    {
        [JsonProperty("matched")]
        public bool Matched { get; set; }
        [JsonProperty("ticket")]
        public ModelsTicket Ticket { get; set; }
    }

    public class ModelsUser
    {
        [JsonProperty("ID")]
        public string? ID { get; set; }
        [JsonProperty("PlatformID")]
        public string? PlatformID { get; set; }
        [JsonProperty("PlatformUserID")]
        public string? PlatformUserID { get; set; }
        [JsonProperty("Status")]
        public string? Status { get; set; }
        [JsonProperty("StatusV2")]
        public string? StatusV2 { get; set; }
        [JsonProperty("UpdatedAt")]
        public string? UpdatedAt { get; set; }
    }

    /// <summary>Standard error detail returned when an operation fails.</summary>
    public class ResponseError
    {
        /// <summary>Key-value metadata associated with the error.</summary>
        [JsonProperty("attributes")]
        public Dictionary<string, string> Attributes { get; set; }
        /// <summary>AccelByte error code identifying the specific failure condition.</summary>
        [JsonProperty("errorCode")]
        public int ErrorCode { get; set; }
        /// <summary>Detailed description of the error condition.</summary>
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
        /// <summary>Short human-readable summary of the error.</summary>
        [JsonProperty("message")]
        public string Message { get; set; }
        /// <summary>Error type name.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
    }

}