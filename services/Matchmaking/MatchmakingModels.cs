// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace AccelByte.SDK.Services.Matchmaking.Models
{
    /// <summary>Request body for accepting a backfill proposal, specifying which tickets to accept.</summary>
    public class ApiBackFillAcceptRequest
    {
        /// <summary>List of ticket IDs within the proposal to accept. The matchmaker rejects and reactivates any unlisted tickets for future proposals. Omit or set to nil to accept all tickets.</summary>
        [JsonProperty("acceptedTicketIds")]
        public List<string>? AcceptedTicketIds { get; set; }
        /// <summary>Unique identifier of the backfill proposal to accept.</summary>
        [JsonProperty("proposalId")]
        public string ProposalId { get; set; }
        /// <summary>Whether to stop the backfill ticket after accepting the proposal.</summary>
        [JsonProperty("stop")]
        public bool Stop { get; set; }
    }

    /// <summary>Request body for creating a backfill ticket.</summary>
    public class ApiBackFillCreateRequest
    {
        /// <summary>Name of the match pool to create the backfill ticket for.</summary>
        [JsonProperty("matchPool")]
        public string MatchPool { get; set; }
        /// <summary>Unique identifier of the game session requesting backfill.</summary>
        [JsonProperty("sessionId")]
        public string SessionId { get; set; }
    }

    /// <summary>Response returned after successfully creating a backfill ticket.</summary>
    public class ApiBackfillCreateResponse
    {
        /// <summary>Unique identifier of the created backfill ticket.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
    }

    /// <summary>A backfill ticket representing an open slot in an existing game session, awaiting more players.</summary>
    public class ApiBackfillGetResponse
    {
        /// <summary>Timestamp of backfill ticket creation. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        /// <summary>Name of the match pool the backfill ticket belongs to.</summary>
        [JsonProperty("matchPool")]
        public string? MatchPool { get; set; }
        /// <summary>Unique identifier of the game session associated with this backfill ticket.</summary>
        [JsonProperty("matchSessionID")]
        public string? MatchSessionID { get; set; }
        [JsonProperty("partialMatch")]
        public ApiMatch? PartialMatch { get; set; }
        /// <summary>Unique identifier of the backfill ticket.</summary>
        [JsonProperty("ticketID")]
        public string? TicketID { get; set; }
    }

    /// <summary>Proposed backfill match for an active backfill ticket.</summary>
    public class ApiBackfillProposalResponse
    {
        /// <summary>Unique identifier of the backfill ticket this proposal belongs to.</summary>
        [JsonProperty("backfillTicketID")]
        public string? BackfillTicketID { get; set; }
        /// <summary>Timestamp of backfill proposal creation. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        /// <summary>Name of the match pool for this backfill proposal.</summary>
        [JsonProperty("matchPool")]
        public string? MatchPool { get; set; }
        /// <summary>Unique identifier of the game session associated with this proposal.</summary>
        [JsonProperty("matchSessionID")]
        public string? MatchSessionID { get; set; }
        /// <summary>Unique identifier of this backfill proposal.</summary>
        [JsonProperty("proposalID")]
        public string? ProposalID { get; set; }
        /// <summary>Proposed team assignments for the backfill match.</summary>
        [JsonProperty("proposedTeams")]
        public List<ApiTeam>? ProposedTeams { get; set; }
        /// <summary>Tickets included in this backfill proposal.</summary>
        [JsonProperty("tickets")]
        public List<ApiTicket>? Tickets { get; set; }
    }

    /// <summary>Request body for rejecting a backfill match proposal.</summary>
    public class ApiBackFillRejectRequest
    {
        /// <summary>Unique identifier for the backfill proposal to reject.</summary>
        [JsonProperty("proposalId")]
        public string ProposalId { get; set; }
        /// <summary>Whether to stop the backfill process entirely after rejecting this proposal.</summary>
        [JsonProperty("stop")]
        public bool Stop { get; set; }
    }

    /// <summary>Record of an external flow failure metric for a match pool.</summary>
    public class ApiExternalFailureMetricRecord
    {
        /// <summary>The external failure category. Valid values: connectDS, getExternalDS.</summary>
        [JsonProperty("type")]
        public ApiExternalFailureMetricRecordType Type { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApiExternalFailureMetricRecordType
    {
        [EnumMember(Value = "connectDS")]
        ConnectDS,
        [EnumMember(Value = "getExternalDS")]
        GetExternalDS
    }

    /// <summary>Paginated list of backfill tickets.</summary>
    public class ApiListBackfillQueryResponse
    {
        /// <summary>List of backfill ticket records.</summary>
        [JsonProperty("data")]
        public List<ApiBackfillGetResponse> Data { get; set; }
        [JsonProperty("pagination")]
        public ModelsPagination? Pagination { get; set; }
    }

    /// <summary>List of environment variables and their current values.</summary>
    public class ApiListEnvironmentVariablesResponse
    {
        /// <summary>List of environment variable definitions.</summary>
        [JsonProperty("data")]
        public List<ConfigEnvironmentVariable> Data { get; set; }
    }

    /// <summary>Paginated list of match functions.</summary>
    public class ApiListMatchFunctionsResponse
    {
        /// <summary>List of match function configurations.</summary>
        [JsonProperty("configs")]
        public List<ApiMatchFunctionConfig>? Configs { get; set; }
        /// <summary>List of registered match function names.</summary>
        [JsonProperty("functions")]
        public List<string> Functions { get; set; }
        [JsonProperty("pagination")]
        public ModelsPagination Pagination { get; set; }
    }

    /// <summary>Paginated list of match pools.</summary>
    public class ApiListMatchPoolsResponse
    {
        /// <summary>List of match pool records.</summary>
        [JsonProperty("data")]
        public List<ApiMatchPool>? Data { get; set; }
        [JsonProperty("pagination")]
        public ModelsPagination? Pagination { get; set; }
    }

    /// <summary>Paginated list of tickets in a match pool queue.</summary>
    public class ApiListMatchPoolTicketsResponse
    {
        /// <summary>List of match ticket records currently in the queue.</summary>
        [JsonProperty("data")]
        public List<MatchmakerMatchTicketRecord> Data { get; set; }
        [JsonProperty("pagination")]
        public ModelsPagination? Pagination { get; set; }
        /// <summary>Total number of tickets currently in the match pool queue.</summary>
        [JsonProperty("totalData")]
        public int TotalData { get; set; }
    }

    /// <summary>Paginated list of rule sets.</summary>
    public class ApiListRuleSetsResponse
    {
        /// <summary>List of rule set name records.</summary>
        [JsonProperty("data")]
        public List<ApiMatchRuleSetNameData>? Data { get; set; }
        [JsonProperty("pagination")]
        public ModelsPagination? Pagination { get; set; }
    }

    /// <summary>A completed or in-progress match, including teams, tickets, and server information.</summary>
    public class ApiMatch
    {
        /// <summary>Whether backfill created this match.</summary>
        [JsonProperty("backfill")]
        public bool? Backfill { get; set; }
        /// <summary>Client version required for this match.</summary>
        [JsonProperty("clientVersion")]
        public string? ClientVersion { get; set; }
        /// <summary>Arbitrary attributes associated with this match, used by the match function.</summary>
        [JsonProperty("matchAttributes")]
        public Dictionary<string, object>? MatchAttributes { get; set; }
        /// <summary>Ordered list of preferred regions for the match server.</summary>
        [JsonProperty("regionPreference")]
        public List<string>? RegionPreference { get; set; }
        /// <summary>Name of the dedicated server assigned to this match.</summary>
        [JsonProperty("serverName")]
        public string? ServerName { get; set; }
        /// <summary>Teams assigned in this match.</summary>
        [JsonProperty("teams")]
        public List<ApiTeam>? Teams { get; set; }
        /// <summary>Matchmaking tickets included in this match.</summary>
        [JsonProperty("tickets")]
        public List<ApiTicket>? Tickets { get; set; }
    }

    /// <summary>Configuration for a registered match function, including its name and service address.</summary>
    public class ApiMatchFunctionConfig
    {
        /// <summary>Name of the match function.</summary>
        [JsonProperty("match_function")]
        public string MatchFunction { get; set; }
        /// <summary>Name of the service application hosting this match function.</summary>
        [JsonProperty("serviceAppName")]
        public string? ServiceAppName { get; set; }
        /// <summary>URL of the gRPC service implementing this match function.</summary>
        [JsonProperty("url")]
        public string Url { get; set; }
    }

    /// <summary>Per-phase match function overrides, allowing custom logic for specific matchmaking stages.</summary>
    public class ApiMatchFunctionOverride
    {
        /// <summary>Match function to use for the backfill matches phase.</summary>
        [JsonProperty("backfill_matches")]
        public string? BackfillMatches { get; set; }
        /// <summary>Match functions to use for the enrichment phase.</summary>
        [JsonProperty("enrichment")]
        public List<string>? Enrichment { get; set; }
        /// <summary>Match function to use for the make matches phase.</summary>
        [JsonProperty("make_matches")]
        public string? MakeMatches { get; set; }
        /// <summary>Stat codes to fetch for enrichment during matchmaking.</summary>
        [JsonProperty("stat_codes")]
        public List<string>? StatCodes { get; set; }
        /// <summary>Match functions to use for the validation phase.</summary>
        [JsonProperty("validation")]
        public List<string>? Validation { get; set; }
    }

    /// <summary>Request body for creating or updating a match function registration.</summary>
    public class ApiMatchFunctionRequest
    {
        /// <summary>Name of the match function to register.</summary>
        [JsonProperty("match_function")]
        public string MatchFunction { get; set; }
        /// <summary>Name of the service application hosting this match function.</summary>
        [JsonProperty("serviceAppName")]
        public string? ServiceAppName { get; set; }
        /// <summary>URL of the gRPC service implementing this match function.</summary>
        [JsonProperty("url")]
        public string Url { get; set; }
    }

    /// <summary>Matchmaking pool configuration, defining rules, match functions, and ticket timeout settings.</summary>
    public class ApiMatchPool
    {
        /// <summary>Whether to automatically accept backfill proposals without requiring explicit player acceptance.</summary>
        [JsonProperty("auto_accept_backfill_proposal")]
        public bool AutoAcceptBackfillProposal { get; set; }
        /// <summary>Number of seconds before a backfill proposal expires if not accepted or rejected.</summary>
        [JsonProperty("backfill_proposal_expiration_seconds")]
        public int BackfillProposalExpirationSeconds { get; set; }
        /// <summary>Number of seconds before a backfill ticket expires. Defaults to 300.</summary>
        [JsonProperty("backfill_ticket_expiration_seconds")]
        public int BackfillTicketExpirationSeconds { get; set; }
        /// <summary>Method used to calculate the best latency when selecting a region for the match.</summary>
        [JsonProperty("best_latency_calculation_method")]
        public string? BestLatencyCalculationMethod { get; set; }
        /// <summary>Whether this pool disables cross-platform play. Defaults to false.</summary>
        [JsonProperty("crossplay_disabled")]
        public bool? CrossplayDisabled { get; set; }
        /// <summary>Name of the match function used for matchmaking in this pool.</summary>
        [JsonProperty("match_function")]
        public string MatchFunction { get; set; }
        [JsonProperty("match_function_override")]
        public ApiMatchFunctionOverride MatchFunctionOverride { get; set; }
        /// <summary>Name of the match pool.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Whether this pool enables platform grouping, restricting matches to players on the same platform group.</summary>
        [JsonProperty("platform_group_enabled")]
        public bool? PlatformGroupEnabled { get; set; }
        /// <summary>Name of the rule set applied to this match pool.</summary>
        [JsonProperty("rule_set")]
        public string RuleSet { get; set; }
        /// <summary>Name of the session template used to create game sessions for matches in this pool.</summary>
        [JsonProperty("session_template")]
        public string SessionTemplate { get; set; }
        /// <summary>Number of seconds before a matchmaking ticket expires. Defaults to 300.</summary>
        [JsonProperty("ticket_expiration_seconds")]
        public int TicketExpirationSeconds { get; set; }
    }

    /// <summary>Configuration fields for creating or updating a match pool.</summary>
    public class ApiMatchPoolConfig
    {
        /// <summary>Whether to automatically accept backfill proposals without requiring explicit player acceptance.</summary>
        [JsonProperty("auto_accept_backfill_proposal")]
        public bool AutoAcceptBackfillProposal { get; set; }
        /// <summary>Number of seconds before a backfill proposal expires if not accepted or rejected.</summary>
        [JsonProperty("backfill_proposal_expiration_seconds")]
        public int BackfillProposalExpirationSeconds { get; set; }
        /// <summary>Number of seconds before a backfill ticket expires. Defaults to 300.</summary>
        [JsonProperty("backfill_ticket_expiration_seconds")]
        public int BackfillTicketExpirationSeconds { get; set; }
        /// <summary>Method used to calculate the best latency when selecting a region for the match.</summary>
        [JsonProperty("best_latency_calculation_method")]
        public string? BestLatencyCalculationMethod { get; set; }
        /// <summary>Whether this pool disables cross-platform play. Defaults to false.</summary>
        [JsonProperty("crossplay_disabled")]
        public bool? CrossplayDisabled { get; set; }
        /// <summary>Name of the match function used for matchmaking in this pool.</summary>
        [JsonProperty("match_function")]
        public string MatchFunction { get; set; }
        [JsonProperty("match_function_override")]
        public ApiMatchFunctionOverride MatchFunctionOverride { get; set; }
        /// <summary>Whether this pool enables platform grouping.</summary>
        [JsonProperty("platform_group_enabled")]
        public bool? PlatformGroupEnabled { get; set; }
        /// <summary>Name of the rule set applied to this match pool.</summary>
        [JsonProperty("rule_set")]
        public string RuleSet { get; set; }
        /// <summary>Name of the session template used to create game sessions for matches in this pool.</summary>
        [JsonProperty("session_template")]
        public string SessionTemplate { get; set; }
        /// <summary>Number of seconds before a matchmaking ticket expires. Defaults to 300.</summary>
        [JsonProperty("ticket_expiration_seconds")]
        public int TicketExpirationSeconds { get; set; }
    }

    /// <summary>Name reference for a rule set.</summary>
    public class ApiMatchRuleSetNameData
    {
        /// <summary>Name of the rule set.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
    }

    /// <summary>Request body for creating a matchmaking ticket.</summary>
    public class ApiMatchTicketRequest
    {
        /// <summary>Custom attributes for the matchmaking ticket, passed to the match function.</summary>
        [JsonProperty("attributes")]
        public Dictionary<string, object> Attributes { get; set; }
        /// <summary>List of game session IDs to exclude from match results, such as sessions the player recently left.</summary>
        [JsonProperty("excludedSessions")]
        public List<string>? ExcludedSessions { get; set; }
        /// <summary>Map of region name to player latency in milliseconds, used for region selection.</summary>
        [JsonProperty("latencies")]
        public Dictionary<string, long> Latencies { get; set; }
        /// <summary>Name of the match pool to submit this ticket to.</summary>
        [JsonProperty("matchPool")]
        public string MatchPool { get; set; }
        /// <summary>Unique identifier of the game session associated with this ticket.</summary>
        [JsonProperty("sessionID")]
        public string? SessionID { get; set; }
        /// <summary>Leader session storage</summary>
        [JsonProperty("storage")]
        public Dictionary<string, object>? Storage { get; set; }
    }

    /// <summary>Response returned after successfully creating a matchmaking ticket.</summary>
    public class ApiMatchTicketResponse
    {
        /// <summary>Unique identifier of the created matchmaking ticket.</summary>
        [JsonProperty("matchTicketID")]
        public string MatchTicketID { get; set; }
        /// <summary>Estimated time in seconds the ticket may spend in the queue.</summary>
        [JsonProperty("queueTime")]
        public int QueueTime { get; set; }
    }

    /// <summary>Current status of a match ticket, including match pool assignment, match result, and session details.</summary>
    public class ApiMatchTicketStatus
    {
        /// <summary>Whether the match ticket is currently active in the matchmaking queue.</summary>
        [JsonProperty("isActive")]
        public bool? IsActive { get; set; }
        /// <summary>Whether the matchmaker has found a match for this ticket.</summary>
        [JsonProperty("matchFound")]
        public bool MatchFound { get; set; }
        /// <summary>Name of the match pool where this ticket queues.</summary>
        [JsonProperty("matchPool")]
        public string? MatchPool { get; set; }
        /// <summary>Unique identifier for the match ticket.</summary>
        [JsonProperty("matchTicketID")]
        public string? MatchTicketID { get; set; }
        /// <summary>The proposed match returned once the matchmaker finds a match.</summary>
        [JsonProperty("proposedProposal")]
        public ApiProposedProposal? ProposedProposal { get; set; }
        /// <summary>Unique identifier for the session associated with the matched proposal.</summary>
        [JsonProperty("sessionID")]
        public string SessionID { get; set; }
    }

    /// <summary>Paginated list of match ticket status records.</summary>
    public class ApiMatchTicketStatuses
    {
        /// <summary>List of match ticket status records.</summary>
        [JsonProperty("data")]
        public List<ApiMatchTicketStatus> Data { get; set; }
        [JsonProperty("pagination")]
        public ModelsPagination? Pagination { get; set; }
    }

    /// <summary>List of namespace-level matchmaking configuration records.</summary>
    public class ApiNamespaceConfigList
    {
        /// <summary>Namespace configuration entries.</summary>
        [JsonProperty("configs")]
        public List<ConfigmodelsNamespaceConfig> Configs { get; set; }
    }

    /// <summary>A group of players queuing together as a single matchmaking unit.</summary>
    public class ApiParty
    {
        /// <summary>Unique identifier for the party.</summary>
        [JsonProperty("partyID")]
        public string? PartyID { get; set; }
        /// <summary>List of user IDs belonging to the party.</summary>
        [JsonProperty("userIDs")]
        public List<string>? UserIDs { get; set; }
    }

    /// <summary>Partial update request for namespace-level matchmaking configuration.</summary>
    public class ApiPatchNamespaceConfigRequest
    {
        /// <summary>Whether to exclude the player's current platform from cross-platform matching.</summary>
        [JsonProperty("crossPlatformNoCurrentPlatform")]
        public bool? CrossPlatformNoCurrentPlatform { get; set; }
        /// <summary>Extra platforms included alongside the login method in the cross-platform attribute.</summary>
        [JsonProperty("extraPlatforms")]
        public List<string>? ExtraPlatforms { get; set; }
        /// <summary>Whether to match players that share any common platform, rather than requiring an exact platform match.</summary>
        [JsonProperty("matchAnyCommon")]
        public bool? MatchAnyCommon { get; set; }
        /// <summary>Mapping of platform group names to the list of platform identifiers in each group.</summary>
        [JsonProperty("platformGroup")]
        public Dictionary<string, object>? PlatformGroup { get; set; }
        /// <summary>Number of users whitelisted for X-Ray analytics in this namespace.</summary>
        [JsonProperty("xrayMaxWhitelistedUserCount")]
        public int? XrayMaxWhitelistedUserCount { get; set; }
    }

    /// <summary>Player-specific data attached to a match ticket, including identity and matchmaking attributes.</summary>
    public class ApiPlayerData
    {
        /// <summary>Arbitrary key-value matchmaking attributes for the player.</summary>
        [JsonProperty("attributes")]
        public Dictionary<string, object>? Attributes { get; set; }
        /// <summary>Unique identifier for the party this player belongs to.</summary>
        [JsonProperty("partyID")]
        public string? PartyID { get; set; }
        /// <summary>Unique identifier for the player.</summary>
        [JsonProperty("playerID")]
        public string? PlayerID { get; set; }
    }

    /// <summary>Metric record containing the count of players currently in the matchmaking queue.</summary>
    public class ApiPlayerMetricRecord
    {
        /// <summary>Number of players currently waiting in the matchmaking queue.</summary>
        [JsonProperty("playerInQueue")]
        public int PlayerInQueue { get; set; }
    }

    /// <summary>A proposed match returned to a player's ticket when the matchmaker finds a suitable match.</summary>
    public class ApiProposedProposal
    {
        /// <summary>Unique identifier for the backfill proposal, if this is a backfill match.</summary>
        [JsonProperty("backfillID")]
        public string? BackfillID { get; set; }
        /// <summary>Unique identifier for the match proposal.</summary>
        [JsonProperty("proposalID")]
        public string? ProposalID { get; set; }
        /// <summary>Current status of the match proposal.</summary>
        [JsonProperty("status")]
        public string? Status { get; set; }
    }

    /// <summary>Data for creating or updating a rule set used to configure matchmaking logic.</summary>
    public class ApiRuleSetPayload
    {
        /// <summary>Rule set configuration data defining the matchmaking rules and criteria.</summary>
        [JsonProperty("data")]
        public Dictionary<string, object> Data { get; set; }
        /// <summary>Whether to enable a custom match function for this rule set instead of the default matchmaking logic.</summary>
        [JsonProperty("enable_custom_match_function")]
        public bool EnableCustomMatchFunction { get; set; }
        /// <summary>Name of the rule set.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
    }

    /// <summary>A team formed by the matchmaker, consisting of parties and their member players.</summary>
    public class ApiTeam
    {
        /// <summary>Parties assigned to this team.</summary>
        [JsonProperty("parties")]
        public List<ApiParty>? Parties { get; set; }
        /// <summary>Unique identifier for the team.</summary>
        [JsonProperty("teamID")]
        public string? TeamID { get; set; }
        /// <summary>User IDs of all players on this team.</summary>
        [JsonProperty("userIDs")]
        public List<string>? UserIDs { get; set; }
    }

    /// <summary>A matchmaking ticket representing a player or party's request to join a game session through matchmaking.</summary>
    public class ApiTicket
    {
        /// <summary>Timestamp of ticket creation. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        /// <summary>Map of region names to the player's measured latency in milliseconds for each region.</summary>
        [JsonProperty("latencies")]
        public Dictionary<string, long>? Latencies { get; set; }
        /// <summary>Name of the match pool where this ticket queues.</summary>
        [JsonProperty("matchPool")]
        public string? MatchPool { get; set; }
        /// <summary>Namespace the ticket belongs to.</summary>
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        /// <summary>Unique identifier for the party session associated with this ticket.</summary>
        [JsonProperty("partySessionID")]
        public string? PartySessionID { get; set; }
        /// <summary>Players included in this ticket, each with their individual matchmaking attributes.</summary>
        [JsonProperty("players")]
        public List<ApiPlayerData>? Players { get; set; }
        /// <summary>Arbitrary key-value attributes attached to the ticket for matchmaking rule evaluation.</summary>
        [JsonProperty("ticketAttributes")]
        public Dictionary<string, object>? TicketAttributes { get; set; }
        /// <summary>Unique identifier for the match ticket.</summary>
        [JsonProperty("ticketID")]
        public string? TicketID { get; set; }
    }

    /// <summary>Metric record for a match ticket, containing queue time statistics.</summary>
    public class ApiTicketMetricResultRecord
    {
        /// <summary>Total time the ticket spent in the matchmaking queue, in seconds.</summary>
        [JsonProperty("queueTime")]
        public int QueueTime { get; set; }
    }

    /// <summary>An environment variable used to configure the service, including its name, default value, and current effective value.</summary>
    public class ConfigEnvironmentVariable
    {
        /// <summary>The effective value of the environment variable as resolved at runtime.</summary>
        [JsonProperty("actualValue")]
        public string? ActualValue { get; set; }
        /// <summary>The default value of the environment variable when not explicitly set.</summary>
        [JsonProperty("defaultValue")]
        public string? DefaultValue { get; set; }
        /// <summary>Human-readable description of what this environment variable controls.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Name of the environment variable.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
    }

    /// <summary>Namespace-level configuration for cross-platform matchmaking behavior.</summary>
    public class ConfigmodelsNamespaceConfig
    {
        /// <summary>Whether to exclude the player's current platform from cross-platform matching.</summary>
        [JsonProperty("crossPlatformNoCurrentPlatform")]
        public bool? CrossPlatformNoCurrentPlatform { get; set; }
        /// <summary>Extra platforms included alongside the login method in the cross-platform attribute.</summary>
        [JsonProperty("extraPlatforms")]
        public List<string>? ExtraPlatforms { get; set; }
        /// <summary>Whether to match players that share any common platform, rather than requiring an exact platform match.</summary>
        [JsonProperty("matchAnyCommon")]
        public bool? MatchAnyCommon { get; set; }
        /// <summary>Namespace the configuration belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Mapping of platform group names to the list of platform identifiers in each group.</summary>
        [JsonProperty("platformGroup")]
        public Dictionary<string, object>? PlatformGroup { get; set; }
        /// <summary>Number of users whitelisted for X-Ray analytics in this namespace.</summary>
        [JsonProperty("xrayMaxWhitelistedUserCount")]
        public int XrayMaxWhitelistedUserCount { get; set; }
    }

    /// <summary>Logging configuration for the service.</summary>
    public class LogconfigConfiguration
    {
        /// <summary>Severity level threshold for log messages. Valid values: trace, debug, info, warning, error, fatal, panic.</summary>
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

    /// <summary>Persistent record of a match ticket stored by the matchmaker, including its current state and associated session.</summary>
    public class MatchmakerMatchTicketRecord
    {
        /// <summary>Timestamp of ticket creation. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("CreatedAt")]
        public string CreatedAt { get; set; }
        /// <summary>Timestamp when the ticket expires. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("ExpiredAt")]
        public string ExpiredAt { get; set; }
        /// <summary>Whether the ticket is currently active in the matchmaking queue.</summary>
        [JsonProperty("IsActive")]
        public bool IsActive { get; set; }
        /// <summary>Unique identifier for the party session associated with this ticket.</summary>
        [JsonProperty("PartySessionID")]
        public string PartySessionID { get; set; }
        [JsonProperty("ProposedProposal")]
        public MatchmakerProposedProposal ProposedProposal { get; set; }
        /// <summary>Unique identifier for the game session assigned once the matchmaker finds a match.</summary>
        [JsonProperty("SessionID")]
        public string SessionID { get; set; }
        [JsonProperty("Ticket")]
        public MatchmakerTicket Ticket { get; set; }
        /// <summary>Unique identifier for the match ticket.</summary>
        [JsonProperty("TicketID")]
        public string TicketID { get; set; }
        /// <summary>System-generated globally unique identifier for the ticket, distinct from the user-facing ticket ID.</summary>
        [JsonProperty("UniqueTicketID")]
        public string UniqueTicketID { get; set; }
    }

    /// <summary>A group of players queuing together as a single matchmaking unit, as tracked by the matchmaker.</summary>
    public class MatchmakerParty
    {
        /// <summary>Unique identifier for the party.</summary>
        [JsonProperty("partyID")]
        public string? PartyID { get; set; }
        /// <summary>List of user IDs belonging to the party.</summary>
        [JsonProperty("userIDs")]
        public List<string>? UserIDs { get; set; }
    }

    /// <summary>A proposed match as tracked internally by the matchmaker, including backfill and proposal identifiers.</summary>
    public class MatchmakerProposedProposal
    {
        /// <summary>Unique identifier for the backfill proposal, if this is a backfill match.</summary>
        [JsonProperty("BackfillID")]
        public string BackfillID { get; set; }
        /// <summary>Unique identifier for the match proposal.</summary>
        [JsonProperty("ProposalID")]
        public string ProposalID { get; set; }
        /// <summary>Current status of the match proposal.</summary>
        [JsonProperty("Status")]
        public string Status { get; set; }
    }

    /// <summary>A team formed by the matchmaker, as tracked in the matchmaker's internal record.</summary>
    public class MatchmakerTeam
    {
        /// <summary>Parties assigned to this team.</summary>
        [JsonProperty("Parties")]
        public List<MatchmakerParty>? Parties { get; set; }
        /// <summary>Unique identifier for the team.</summary>
        [JsonProperty("TeamID")]
        public string? TeamID { get; set; }
        /// <summary>User IDs of all players on this team.</summary>
        [JsonProperty("UserIDs")]
        public List<string>? UserIDs { get; set; }
    }

    /// <summary>Internal matchmaker representation of a match ticket, containing full state used during the matching process.</summary>
    public class MatchmakerTicket
    {
        /// <summary>Timestamp of ticket creation. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("CreatedAt")]
        public string CreatedAt { get; set; }
        /// <summary>Session IDs the matchmaker must not place this ticket into.</summary>
        [JsonProperty("ExcludedSessions")]
        public List<string> ExcludedSessions { get; set; }
        /// <summary>Whether the ticket is currently active in the matchmaking queue.</summary>
        [JsonProperty("IsActive")]
        public bool IsActive { get; set; }
        /// <summary>Whether this ticket is the pivot ticket driving the current match attempt.</summary>
        [JsonProperty("IsPivot")]
        public bool IsPivot { get; set; }
        /// <summary>Whether this ticket is for a single-play session that does not allow rejoining.</summary>
        [JsonProperty("IsSinglePlay")]
        public bool IsSinglePlay { get; set; }
        /// <summary>Map of region names to the player's measured latency in milliseconds for each region.</summary>
        [JsonProperty("Latencies")]
        public Dictionary<string, long> Latencies { get; set; }
        /// <summary>Name of the match pool where this ticket queues.</summary>
        [JsonProperty("MatchPool")]
        public string MatchPool { get; set; }
        /// <summary>Timestamp of match completion. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("MatchedAt")]
        public string MatchedAt { get; set; }
        /// <summary>Namespace the ticket belongs to.</summary>
        [JsonProperty("Namespace")]
        public string Namespace { get; set; }
        /// <summary>Unique identifier for the party session associated with this ticket.</summary>
        [JsonProperty("PartySessionID")]
        public string PartySessionID { get; set; }
        /// <summary>Players included in this ticket, each with their individual matchmaking attributes.</summary>
        [JsonProperty("Players")]
        public List<PlayerPlayerData> Players { get; set; }
        [JsonProperty("ProposedProposal")]
        public MatchmakerProposedProposal ProposedProposal { get; set; }
        /// <summary>Arbitrary key-value attributes attached to the ticket for matchmaking rule evaluation.</summary>
        [JsonProperty("TicketAttributes")]
        public Dictionary<string, object> TicketAttributes { get; set; }
        /// <summary>Unique identifier for the match ticket.</summary>
        [JsonProperty("TicketID")]
        public string TicketID { get; set; }
        /// <summary>Supplemental metadata about the ticket used internally by the matchmaker.</summary>
        [JsonProperty("TicketInformation")]
        public Dictionary<string, object> TicketInformation { get; set; }
    }

    /// <summary>Game session configuration defining player limits, timeouts, joinability, and server deployment settings.</summary>
    public class ModelsConfiguration
    {
        /// <summary>Lowest client version that can join the session.</summary>
        [JsonProperty("clientVersion")]
        public string ClientVersion { get; set; }
        /// <summary>Deployment configuration name used to provision the dedicated server.</summary>
        [JsonProperty("deployment")]
        public string Deployment { get; set; }
        /// <summary>Duration in seconds before an inactive session is automatically terminated.</summary>
        [JsonProperty("inactiveTimeout")]
        public int InactiveTimeout { get; set; }
        /// <summary>Duration in seconds before an unanswered session invite expires.</summary>
        [JsonProperty("inviteTimeout")]
        public int InviteTimeout { get; set; }
        /// <summary>Joinability setting controlling who can join the session.</summary>
        [JsonProperty("joinability")]
        public string Joinability { get; set; }
        /// <summary>Player cap for the session.</summary>
        [JsonProperty("maxPlayers")]
        public int MaxPlayers { get; set; }
        /// <summary>Number of players required to start the session.</summary>
        [JsonProperty("minPlayers")]
        public int MinPlayers { get; set; }
        /// <summary>Name of the session configuration template.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Preferred regions for dedicated server allocation, in priority order.</summary>
        [JsonProperty("requestedRegions")]
        public List<string> RequestedRegions { get; set; }
        /// <summary>Session type determining the server provisioning model.</summary>
        [JsonProperty("type")]
        public string Type { get; set; }
    }

    /// <summary>Dedicated server allocation information for a game session, including server details and provisioning status.</summary>
    public class ModelsDSInformation
    {
        /// <summary>Number of players required before the system provisions the dedicated server.</summary>
        [JsonProperty("MinPlayers")]
        public int MinPlayers { get; set; }
        /// <summary>Timestamp of the dedicated server request. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("RequestedAt")]
        public string RequestedAt { get; set; }
        /// <summary>Preferred regions for dedicated server allocation, in priority order.</summary>
        [JsonProperty("RequestedRegions")]
        public List<string> RequestedRegions { get; set; }
        [JsonProperty("Server")]
        public ModelsServer Server { get; set; }
        /// <summary>Current provisioning status of the dedicated server.</summary>
        [JsonProperty("Status")]
        public string Status { get; set; }
    }

    /// <summary>A game session created after a successful match, containing team assignments, server details, and session state.</summary>
    public class ModelsGameSession
    {
        [JsonProperty("DSInformation")]
        public ModelsDSInformation DSInformation { get; set; }
        /// <summary>Game mode for this session.</summary>
        [JsonProperty("GameMode")]
        public string GameMode { get; set; }
        /// <summary>Whether the session has reached its player capacity.</summary>
        [JsonProperty("IsFull")]
        public bool IsFull { get; set; }
        /// <summary>Join type determining how players can enter the session.</summary>
        [JsonProperty("JoinType")]
        public string JoinType { get; set; }
        /// <summary>Current members in the game session.</summary>
        [JsonProperty("Members")]
        public List<ModelsUser> Members { get; set; }
        /// <summary>Arbitrary key-value attributes for the session, used to store custom game data.</summary>
        [JsonProperty("attributes")]
        public Dictionary<string, object> Attributes { get; set; }
        /// <summary>Unique identifier for the active backfill ticket, if backfill is in progress for this session.</summary>
        [JsonProperty("backfillTicketID")]
        public string BackfillTicketID { get; set; }
        [JsonProperty("configuration")]
        public ModelsConfiguration Configuration { get; set; }
        /// <summary>Timestamp of game session creation. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Unique identifier for the game session.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>User ID of the session leader.</summary>
        [JsonProperty("leaderID")]
        public string LeaderID { get; set; }
        /// <summary>Name of the match pool that created this session.</summary>
        [JsonProperty("matchPool")]
        public string MatchPool { get; set; }
        /// <summary>Namespace the game session belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Teams formed by the matchmaker for this session.</summary>
        [JsonProperty("teams")]
        public List<MatchmakerTeam> Teams { get; set; }
        /// <summary>Timestamp when the game session was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>Optimistic-lock version number, incremented on each update.</summary>
        [JsonProperty("version")]
        public int Version { get; set; }
    }

    /// <summary>Cursor-based pagination metadata for navigating large result sets.</summary>
    public class ModelsPagination
    {
        /// <summary>Cursor pointing to the first page of results.</summary>
        [JsonProperty("first")]
        public string First { get; set; }
        /// <summary>Cursor pointing to the last page of results.</summary>
        [JsonProperty("last")]
        public string Last { get; set; }
        /// <summary>Cursor for the next page of results. Empty when on the last page.</summary>
        [JsonProperty("next")]
        public string Next { get; set; }
        /// <summary>Cursor for the previous page of results. Empty when on the first page.</summary>
        [JsonProperty("previous")]
        public string Previous { get; set; }
    }

    /// <summary>Feature flags controlling automatic match cancellation behavior for a namespace.</summary>
    public class ModelsPlayFeatureFlag
    {
        /// <summary>Whether to automatically cancel a match when a player disconnects.</summary>
        [JsonProperty("ENABLE_AUTO_CANCEL_MATCH_USER_DISCONNECT")]
        public bool ENABLEAUTOCANCELMATCHUSERDISCONNECT { get; set; }
        /// <summary>Whether to automatically cancel a match when a player leaves the session.</summary>
        [JsonProperty("ENABLE_AUTO_CANCEL_MATCH_USER_LEAVE")]
        public bool ENABLEAUTOCANCELMATCHUSERLEAVE { get; set; }
    }

    /// <summary>Dedicated server instance details, including network address, deployment configuration, and current status.</summary>
    public class ModelsServer
    {
        /// <summary>Alternate IP addresses for the server.</summary>
        [JsonProperty("alternate_ips")]
        public List<string> AlternateIps { get; set; }
        /// <summary>Custom attribute string set on the server at provisioning time.</summary>
        [JsonProperty("custom_attribute")]
        public string CustomAttribute { get; set; }
        /// <summary>Deployment configuration name used to provision this server.</summary>
        [JsonProperty("deployment")]
        public string Deployment { get; set; }
        /// <summary>Game version running on the server.</summary>
        [JsonProperty("game_version")]
        public string GameVersion { get; set; }
        /// <summary>Container image version used to run the server.</summary>
        [JsonProperty("image_version")]
        public string ImageVersion { get; set; }
        /// <summary>Primary IP address of the server.</summary>
        [JsonProperty("ip")]
        public string Ip { get; set; }
        /// <summary>Whether the game version on this server overrides the default deployment version.</summary>
        [JsonProperty("is_override_game_version")]
        public bool IsOverrideGameVersion { get; set; }
        /// <summary>Timestamp when the server record was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("last_update")]
        public string LastUpdate { get; set; }
        /// <summary>Namespace the server belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Kubernetes pod name for the dedicated server instance.</summary>
        [JsonProperty("pod_name")]
        public string PodName { get; set; }
        /// <summary>Primary network port the server listens on.</summary>
        [JsonProperty("port")]
        public int Port { get; set; }
        /// <summary>Map of named port labels to port numbers exposed by the server.</summary>
        [JsonProperty("ports")]
        public Dictionary<string, long> Ports { get; set; }
        /// <summary>Network protocol used by the server.</summary>
        [JsonProperty("protocol")]
        public string Protocol { get; set; }
        /// <summary>Cloud or infrastructure provider hosting the server.</summary>
        [JsonProperty("provider")]
        public string Provider { get; set; }
        /// <summary>Deployment region hosting the server.</summary>
        [JsonProperty("region")]
        public string Region { get; set; }
        /// <summary>Unique identifier for the session this server is hosting.</summary>
        [JsonProperty("session_id")]
        public string SessionId { get; set; }
        /// <summary>Current operational status of the dedicated server.</summary>
        [JsonProperty("status")]
        public string Status { get; set; }
    }

    /// <summary>A user member within a game session, including their platform identity and session status.</summary>
    public class ModelsUser
    {
        /// <summary>Unique identifier for the user.</summary>
        [JsonProperty("ID")]
        public string ID { get; set; }
        /// <summary>Third-party platform identifier.</summary>
        [JsonProperty("PlatformID")]
        public string PlatformID { get; set; }
        /// <summary>User identifier on the third-party platform.</summary>
        [JsonProperty("PlatformUserID")]
        public string PlatformUserID { get; set; }
        /// <summary>The user's session status before the most recent status change.</summary>
        [JsonProperty("PreviousStatus")]
        public string? PreviousStatus { get; set; }
        /// <summary>Current session status of the user.</summary>
        [JsonProperty("Status")]
        public string Status { get; set; }
        /// <summary>Current session status of the user, using the v2 status schema.</summary>
        [JsonProperty("StatusV2")]
        public string StatusV2 { get; set; }
        /// <summary>Timestamp when the user's session record was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("UpdatedAt")]
        public string UpdatedAt { get; set; }
    }

    /// <summary>X-Ray analytics configuration response, including the list of whitelisted users.</summary>
    public class ModelsXRayConfigHttpResponse
    {
        /// <summary>User IDs whitelisted to receive X-Ray analytics data.</summary>
        [JsonProperty("whitelistedUsers")]
        public List<string> WhitelistedUsers { get; set; }
    }

    /// <summary>Request body for updating X-Ray analytics configuration.</summary>
    public class ModelsXRayConfigHttpUpdateRequest
    {
        /// <summary>User IDs to whitelist for X-Ray analytics data.</summary>
        [JsonProperty("whitelistedUsers")]
        public List<string> WhitelistedUsers { get; set; }
    }

    /// <summary>Player-specific data used by the matchmaker, including identity, party assignment, and matchmaking attributes.</summary>
    public class PlayerPlayerData
    {
        /// <summary>Arbitrary key-value matchmaking attributes for the player.</summary>
        [JsonProperty("Attributes")]
        public Dictionary<string, object> Attributes { get; set; }
        /// <summary>Unique identifier for the party this player belongs to.</summary>
        [JsonProperty("PartyID")]
        public string PartyID { get; set; }
        /// <summary>Third-party platform identifier.</summary>
        [JsonProperty("PlatformID")]
        public string PlatformID { get; set; }
        /// <summary>Unique identifier for the player.</summary>
        [JsonProperty("PlayerID")]
        public string PlayerID { get; set; }
    }

    /// <summary>Standard error returned when a request fails.</summary>
    public class ResponseError
    {
        /// <summary>Numeric error code identifying the specific failure condition.</summary>
        [JsonProperty("ErrorCode")]
        public int ErrorCode { get; set; }
        /// <summary>Human-readable description of the error.</summary>
        [JsonProperty("ErrorMessage")]
        public string ErrorMessage { get; set; }
    }

}