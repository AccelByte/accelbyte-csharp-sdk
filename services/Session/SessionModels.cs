// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace AccelByte.SDK.Services.Session.Models
{
    /// <summary>Request to create a configuration alert for a namespace.</summary>
    public class ApimodelsConfigAlertRequestCreate
    {
        /// <summary>Number of days the alert remains active.</summary>
        [JsonProperty("durationDays")]
        public int DurationDays { get; set; }
    }

    /// <summary>Configuration alert settings for a namespace.</summary>
    public class ApimodelsConfigAlertResponse
    {
        /// <summary>Timestamp of alert creation. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Number of days the alert remains active.</summary>
        [JsonProperty("durationDays")]
        public int DurationDays { get; set; }
        /// <summary>Game namespace the alert applies to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Timestamp when the alert was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    /// <summary>Configuration template defining rules and settings for game sessions or parties.</summary>
    public class ApimodelsConfigurationTemplateResponse
    {
        /// <summary>PlayStation Network base URL used for session synchronization.</summary>
        [JsonProperty("PSNBaseUrl")]
        public string? PSNBaseUrl { get; set; }
        [JsonProperty("PSNEnvironment")]
        public string? PSNEnvironment { get; set; }
        /// <summary>Timeout in minutes for claiming a dedicated server from AMS.</summary>
        [JsonProperty("amsClaimTimeoutMinutes")]
        public int? AmsClaimTimeoutMinutes { get; set; }
        /// <summary>Name of the application associated with this configuration template.</summary>
        [JsonProperty("appName")]
        public string? AppName { get; set; }
        [JsonProperty("asyncProcessDSRequest")]
        public ModelsAsyncProcessDSRequest? AsyncProcessDSRequest { get; set; }
        /// <summary>Custom key-value attributes attached to sessions created from this template.</summary>
        [JsonProperty("attributes")]
        public Dictionary<string, object>? Attributes { get; set; }
        /// <summary>Whether invited players are automatically joined without requiring explicit acceptance. Defaults to false.</summary>
        [JsonProperty("autoJoin")]
        public bool? AutoJoin { get; set; }
        /// <summary>Whether players are automatically removed from the session when they disconnect. Defaults to false.</summary>
        [JsonProperty("autoLeaveSession")]
        public bool? AutoLeaveSession { get; set; }
        /// <summary>Required client version to join sessions using this template.</summary>
        [JsonProperty("clientVersion")]
        public string ClientVersion { get; set; }
        /// <summary>Timestamp of configuration template creation. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Custom gRPC URL for receiving session event callbacks.</summary>
        [JsonProperty("customURLGRPC")]
        public string? CustomURLGRPC { get; set; }
        /// <summary>DS deployment name used to provision dedicated servers for this template.</summary>
        [JsonProperty("deployment")]
        public string Deployment { get; set; }
        /// <summary>Whether the system disables join code generation for sessions using this template. Defaults to false.</summary>
        [JsonProperty("disableCodeGeneration")]
        public bool? DisableCodeGeneration { get; set; }
        /// <summary>Whether the system suppresses automatic invite reminder notifications. Defaults to false.</summary>
        [JsonProperty("disableResendInvite")]
        public bool? DisableResendInvite { get; set; }
        /// <summary>Whether the DS must manually signal readiness before the session becomes available. Defaults to false.</summary>
        [JsonProperty("dsManualSetReady")]
        public bool? DsManualSetReady { get; set; }
        /// <summary>DS provider used to spin up dedicated servers. Valid values: DSMC, AMS, custom.</summary>
        [JsonProperty("dsSource")]
        public string? DsSource { get; set; }
        /// <summary>Whether the service generates a shared secret for session authentication. Defaults to false.</summary>
        [JsonProperty("enableSecret")]
        public bool? EnableSecret { get; set; }
        /// <summary>List of fallback claim keys used when the preferred DS claim attempt fails.</summary>
        [JsonProperty("fallbackClaimKeys")]
        public List<string>? FallbackClaimKeys { get; set; }
        [JsonProperty("grpcSessionConfig")]
        public ModelsExtendConfiguration? GrpcSessionConfig { get; set; }
        /// <summary>Whether session storage becomes read-only after the initial write. Defaults to false.</summary>
        [JsonProperty("immutableStorage")]
        public bool? ImmutableStorage { get; set; }
        /// <summary>Seconds before the service drops a disconnected player from the session.</summary>
        [JsonProperty("inactiveTimeout")]
        public int InactiveTimeout { get; set; }
        /// <summary>Seconds a player has to respond to an invitation before it expires.</summary>
        [JsonProperty("inviteTimeout")]
        public int InviteTimeout { get; set; }
        /// <summary>Controls who can join sessions using this template. Valid values: OPEN, INVITE_ONLY, CLOSED.</summary>
        [JsonProperty("joinability")]
        public ApimodelsConfigurationTemplateResponseJoinability Joinability { get; set; }
        /// <summary>Cursor used to fetch the next page of results.</summary>
        [JsonProperty("last")]
        public string Last { get; set; }
        /// <summary>Seconds to wait before promoting a new leader after the current leader disconnects.</summary>
        [JsonProperty("leaderElectionGracePeriod")]
        public int? LeaderElectionGracePeriod { get; set; }
        /// <summary>Whether players must manually rejoin the session after a websocket reconnect. Defaults to false.</summary>
        [JsonProperty("manualRejoin")]
        public bool? ManualRejoin { get; set; }
        /// <summary>Concurrent active session cap per user under this template.</summary>
        [JsonProperty("maxActiveSessions")]
        public int? MaxActiveSessions { get; set; }
        /// <summary>Player count cap for a session.</summary>
        [JsonProperty("maxPlayers")]
        public int MaxPlayers { get; set; }
        /// <summary>Player count required before requesting a dedicated server.</summary>
        [JsonProperty("minPlayers")]
        public int MinPlayers { get; set; }
        /// <summary>Unique name of the configuration template.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Game namespace the configuration template belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        [JsonProperty("nativeSessionSetting")]
        public ModelsNativeSessionSetting? NativeSessionSetting { get; set; }
        /// <summary>Character set used when generating party join codes.</summary>
        [JsonProperty("partyCodeGeneratorString")]
        public string? PartyCodeGeneratorString { get; set; }
        /// <summary>Length of generated party join codes.</summary>
        [JsonProperty("partyCodeLength")]
        public int? PartyCodeLength { get; set; }
        /// <summary>Whether the session persists after all players leave. Defaults to false.</summary>
        [JsonProperty("persistent")]
        public bool Persistent { get; set; }
        /// <summary>List of preferred claim keys used when requesting a dedicated server.</summary>
        [JsonProperty("preferredClaimKeys")]
        public List<string>? PreferredClaimKeys { get; set; }
        /// <summary>List of preferred regions for dedicated server deployment.</summary>
        [JsonProperty("requestedRegions")]
        public List<string>? RequestedRegions { get; set; }
        /// <summary>Whether text chat is active for sessions using this template. Defaults to false.</summary>
        [JsonProperty("textChat")]
        public bool TextChat { get; set; }
        /// <summary>Text chat scope for sessions using this template. Valid values: GLOBAL, NAMESPACE, SESSION.</summary>
        [JsonProperty("textChatMode")]
        public ApimodelsConfigurationTemplateResponseTextChatMode? TextChatMode { get; set; }
        /// <summary>Whether the session ends automatically when team membership constraints are no longer satisfied. Defaults to false.</summary>
        [JsonProperty("tieTeamsSessionLifetime")]
        public bool? TieTeamsSessionLifetime { get; set; }
        /// <summary>Session lifetime in hours before expiry. Max: 168.</summary>
        [JsonProperty("ttlHours")]
        public int? TtlHours { get; set; }
        /// <summary>Session type that determines how players connect. Valid values: NONE, P2P, DS.</summary>
        [JsonProperty("type")]
        public ApimodelsConfigurationTemplateResponseType Type { get; set; }
        /// <summary>Timestamp when the configuration template was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelsConfigurationTemplateResponseJoinability
    {
        [EnumMember(Value = "CLOSED")]
        CLOSED,
        [EnumMember(Value = "FRIENDS_OF_FRIENDS")]
        FRIENDSOFFRIENDS,
        [EnumMember(Value = "FRIENDS_OF_LEADER")]
        FRIENDSOFLEADER,
        [EnumMember(Value = "FRIENDS_OF_MEMBERS")]
        FRIENDSOFMEMBERS,
        [EnumMember(Value = "INVITE_ONLY")]
        INVITEONLY,
        [EnumMember(Value = "OPEN")]
        OPEN
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelsConfigurationTemplateResponseTextChatMode
    {
        [EnumMember(Value = "GAME")]
        GAME,
        [EnumMember(Value = "GAME_AND_TEAM")]
        GAMEANDTEAM,
        [EnumMember(Value = "NONE")]
        NONE,
        [EnumMember(Value = "TEAM")]
        TEAM
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelsConfigurationTemplateResponseType
    {
        [EnumMember(Value = "DS")]
        DS,
        [EnumMember(Value = "NONE")]
        NONE,
        [EnumMember(Value = "P2P")]
        P2P
    }

    /// <summary>Paginated list of configuration templates.</summary>
    public class ApimodelsConfigurationTemplatesResponse
    {
        /// <summary>List of configuration templates.</summary>
        [JsonProperty("data")]
        public List<ApimodelsConfigurationTemplateResponse> Data { get; set; }
        [JsonProperty("paging")]
        public ApimodelsPagination Paging { get; set; }
    }

    /// <summary>Request to create a new session configuration template.</summary>
    public class ApimodelsCreateConfigurationTemplateRequest
    {
        [JsonProperty("NativeSessionSetting")]
        public ModelsNativeSessionSetting? NativeSessionSetting { get; set; }
        /// <summary>PlayStation Network base URL used for session synchronization.</summary>
        [JsonProperty("PSNBaseUrl")]
        public string? PSNBaseUrl { get; set; }
        [JsonProperty("PSNEnvironment")]
        public string? PSNEnvironment { get; set; }
        /// <summary>Timeout in minutes for claiming a dedicated server from AMS.</summary>
        [JsonProperty("amsClaimTimeoutMinutes")]
        public int? AmsClaimTimeoutMinutes { get; set; }
        /// <summary>Name of the application associated with this configuration template.</summary>
        [JsonProperty("appName")]
        public string? AppName { get; set; }
        [JsonProperty("asyncProcessDSRequest")]
        public ModelsAsyncProcessDSRequest? AsyncProcessDSRequest { get; set; }
        /// <summary>Custom key-value attributes attached to sessions created from this template.</summary>
        [JsonProperty("attributes")]
        public Dictionary<string, object>? Attributes { get; set; }
        /// <summary>Whether invited players are automatically joined without requiring explicit acceptance. Defaults to false.</summary>
        [JsonProperty("autoJoin")]
        public bool? AutoJoin { get; set; }
        /// <summary>Whether players are automatically removed when they disconnect. Defaults to false.</summary>
        [JsonProperty("autoLeaveSession")]
        public bool? AutoLeaveSession { get; set; }
        /// <summary>Required client version to join sessions using this template.</summary>
        [JsonProperty("clientVersion")]
        public string ClientVersion { get; set; }
        /// <summary>Custom gRPC URL for receiving session event callbacks.</summary>
        [JsonProperty("customURLGRPC")]
        public string? CustomURLGRPC { get; set; }
        /// <summary>DS deployment name used to provision dedicated servers for this template.</summary>
        [JsonProperty("deployment")]
        public string Deployment { get; set; }
        /// <summary>Whether the system disables join code generation for sessions using this template. Defaults to false.</summary>
        [JsonProperty("disableCodeGeneration")]
        public bool? DisableCodeGeneration { get; set; }
        /// <summary>Whether the system suppresses automatic invite reminder notifications. Defaults to false.</summary>
        [JsonProperty("disableResendInvite")]
        public bool? DisableResendInvite { get; set; }
        /// <summary>Whether the DS must manually signal readiness before the session is available. Defaults to false.</summary>
        [JsonProperty("dsManualSetReady")]
        public bool? DsManualSetReady { get; set; }
        /// <summary>DS provider used to spin up dedicated servers. Valid values: DSMC, AMS, custom.</summary>
        [JsonProperty("dsSource")]
        public string? DsSource { get; set; }
        /// <summary>Whether the service generates a shared secret for session authentication. Defaults to false.</summary>
        [JsonProperty("enableSecret")]
        public bool? EnableSecret { get; set; }
        /// <summary>List of fallback claim keys used when the preferred DS claim attempt fails.</summary>
        [JsonProperty("fallbackClaimKeys")]
        public List<string>? FallbackClaimKeys { get; set; }
        [JsonProperty("grpcSessionConfig")]
        public ModelsExtendConfiguration? GrpcSessionConfig { get; set; }
        /// <summary>Whether session storage becomes read-only after the initial write. Defaults to false.</summary>
        [JsonProperty("immutableStorage")]
        public bool? ImmutableStorage { get; set; }
        /// <summary>Seconds before the service drops a disconnected player from the session.</summary>
        [JsonProperty("inactiveTimeout")]
        public int InactiveTimeout { get; set; }
        /// <summary>Seconds a player has to respond to an invitation before it expires.</summary>
        [JsonProperty("inviteTimeout")]
        public int InviteTimeout { get; set; }
        /// <summary>Controls who can join sessions using this template. Valid values: OPEN, INVITE_ONLY, CLOSED.</summary>
        [JsonProperty("joinability")]
        public ApimodelsCreateConfigurationTemplateRequestJoinability Joinability { get; set; }
        /// <summary>Seconds to wait before promoting a new leader after the current leader disconnects.</summary>
        [JsonProperty("leaderElectionGracePeriod")]
        public int? LeaderElectionGracePeriod { get; set; }
        /// <summary>Whether players must manually rejoin after a websocket reconnect. Defaults to false.</summary>
        [JsonProperty("manualRejoin")]
        public bool? ManualRejoin { get; set; }
        /// <summary>Concurrent active session cap per user under this template.</summary>
        [JsonProperty("maxActiveSessions")]
        public int? MaxActiveSessions { get; set; }
        /// <summary>Player count cap for a session.</summary>
        [JsonProperty("maxPlayers")]
        public int MaxPlayers { get; set; }
        /// <summary>Player count required before requesting a dedicated server.</summary>
        [JsonProperty("minPlayers")]
        public int MinPlayers { get; set; }
        /// <summary>Unique name of the configuration template.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Character set used when generating party join codes.</summary>
        [JsonProperty("partyCodeGeneratorString")]
        public string? PartyCodeGeneratorString { get; set; }
        /// <summary>Length of generated party join codes.</summary>
        [JsonProperty("partyCodeLength")]
        public int? PartyCodeLength { get; set; }
        /// <summary>Whether the session persists after all players leave. Defaults to false.</summary>
        [JsonProperty("persistent")]
        public bool Persistent { get; set; }
        /// <summary>List of preferred claim keys used when requesting a dedicated server.</summary>
        [JsonProperty("preferredClaimKeys")]
        public List<string>? PreferredClaimKeys { get; set; }
        /// <summary>List of preferred regions for dedicated server deployment.</summary>
        [JsonProperty("requestedRegions")]
        public List<string> RequestedRegions { get; set; }
        /// <summary>Whether text chat is active for sessions using this template. Defaults to false.</summary>
        [JsonProperty("textChat")]
        public bool TextChat { get; set; }
        /// <summary>Text chat scope for sessions using this template. Valid values: GLOBAL, NAMESPACE, SESSION.</summary>
        [JsonProperty("textChatMode")]
        public ApimodelsCreateConfigurationTemplateRequestTextChatMode? TextChatMode { get; set; }
        /// <summary>Whether the session ends when team membership constraints are no longer met. Defaults to false.</summary>
        [JsonProperty("tieTeamsSessionLifetime")]
        public bool? TieTeamsSessionLifetime { get; set; }
        /// <summary>Session lifetime in hours before expiry. Max: 168.</summary>
        [JsonProperty("ttlHours")]
        public int? TtlHours { get; set; }
        /// <summary>Session type. Valid values: NONE, P2P, DS.</summary>
        [JsonProperty("type")]
        public ApimodelsCreateConfigurationTemplateRequestType Type { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelsCreateConfigurationTemplateRequestJoinability
    {
        [EnumMember(Value = "CLOSED")]
        CLOSED,
        [EnumMember(Value = "FRIENDS_OF_FRIENDS")]
        FRIENDSOFFRIENDS,
        [EnumMember(Value = "FRIENDS_OF_LEADER")]
        FRIENDSOFLEADER,
        [EnumMember(Value = "FRIENDS_OF_MEMBERS")]
        FRIENDSOFMEMBERS,
        [EnumMember(Value = "INVITE_ONLY")]
        INVITEONLY,
        [EnumMember(Value = "OPEN")]
        OPEN
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelsCreateConfigurationTemplateRequestTextChatMode
    {
        [EnumMember(Value = "GAME")]
        GAME,
        [EnumMember(Value = "GAME_AND_TEAM")]
        GAMEANDTEAM,
        [EnumMember(Value = "NONE")]
        NONE,
        [EnumMember(Value = "TEAM")]
        TEAM
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelsCreateConfigurationTemplateRequestType
    {
        [EnumMember(Value = "DS")]
        DS,
        [EnumMember(Value = "NONE")]
        NONE,
        [EnumMember(Value = "P2P")]
        P2P
    }

    /// <summary>Request to create a new game session.</summary>
    public class ApimodelsCreateGameSessionRequest
    {
        /// <summary>Name of the application for the game session.</summary>
        [JsonProperty("appName")]
        public string? AppName { get; set; }
        /// <summary>Custom key-value attributes for the game session.</summary>
        [JsonProperty("attributes")]
        public Dictionary<string, object> Attributes { get; set; }
        /// <summary>Whether invited players are automatically joined. Defaults to false.</summary>
        [JsonProperty("autoJoin")]
        public bool? AutoJoin { get; set; }
        /// <summary>Matchmaking backfill ticket ID used to fill vacancies in an existing match.</summary>
        [JsonProperty("backfillTicketID")]
        public string BackfillTicketID { get; set; }
        /// <summary>Required client version to join the session.</summary>
        [JsonProperty("clientVersion")]
        public string ClientVersion { get; set; }
        /// <summary>Name of the configuration template to apply to this session.</summary>
        [JsonProperty("configurationName")]
        public string ConfigurationName { get; set; }
        /// <summary>Custom gRPC URL for receiving session event callbacks.</summary>
        [JsonProperty("customURLGRPC")]
        public string? CustomURLGRPC { get; set; }
        /// <summary>DS deployment name used to provision a dedicated server.</summary>
        [JsonProperty("deployment")]
        public string Deployment { get; set; }
        /// <summary>DS provider to use. Valid values: DSMC, AMS, custom.</summary>
        [JsonProperty("dsSource")]
        public string? DsSource { get; set; }
        /// <summary>List of fallback claim keys used if the preferred DS claim fails.</summary>
        [JsonProperty("fallbackClaimKeys")]
        public List<string>? FallbackClaimKeys { get; set; }
        /// <summary>Seconds before the service removes a disconnected player from the session.</summary>
        [JsonProperty("inactiveTimeout")]
        public int InactiveTimeout { get; set; }
        /// <summary>Seconds a player has to respond to an invitation before it expires.</summary>
        [JsonProperty("inviteTimeout")]
        public int InviteTimeout { get; set; }
        /// <summary>Controls who can join the session. Valid values: OPEN, INVITE_ONLY, CLOSED.</summary>
        [JsonProperty("joinability")]
        public ApimodelsCreateGameSessionRequestJoinability Joinability { get; set; }
        /// <summary>Name of the matchmaking pool associated with this session.</summary>
        [JsonProperty("matchPool")]
        public string MatchPool { get; set; }
        /// <summary>Player count cap for the session.</summary>
        [JsonProperty("maxPlayers")]
        public int MaxPlayers { get; set; }
        /// <summary>Player count required before requesting a dedicated server.</summary>
        [JsonProperty("minPlayers")]
        public int MinPlayers { get; set; }
        [JsonProperty("password")]
        public string? Password { get; set; }
        /// <summary>List of preferred claim keys when requesting a dedicated server.</summary>
        [JsonProperty("preferredClaimKeys")]
        public List<string>? PreferredClaimKeys { get; set; }
        /// <summary>List of preferred regions for dedicated server deployment.</summary>
        [JsonProperty("requestedRegions")]
        public List<string> RequestedRegions { get; set; }
        /// <summary>Name of an existing server to claim for this session.</summary>
        [JsonProperty("serverName")]
        public string ServerName { get; set; }
        /// <summary>Initial storage data for the game session, organized by member user ID.</summary>
        [JsonProperty("storage")]
        public ApimodelsSessionStorageRequest? Storage { get; set; }
        /// <summary>List of initial team configurations for the session.</summary>
        [JsonProperty("teams")]
        public List<ModelsTeam> Teams { get; set; }
        /// <summary>Whether text chat is active for the session. Defaults to false.</summary>
        [JsonProperty("textChat")]
        public bool TextChat { get; set; }
        /// <summary>Text chat scope for the session. Valid values: GLOBAL, NAMESPACE, SESSION.</summary>
        [JsonProperty("textChatMode")]
        public ApimodelsCreateGameSessionRequestTextChatMode? TextChatMode { get; set; }
        /// <summary>List of matchmaking ticket IDs associated with this session.</summary>
        [JsonProperty("ticketIDs")]
        public List<string> TicketIDs { get; set; }
        /// <summary>Whether the session ends when team membership constraints are no longer met. Defaults to false.</summary>
        [JsonProperty("tieTeamsSessionLifetime")]
        public bool? TieTeamsSessionLifetime { get; set; }
        /// <summary>Session type. Valid values: NONE, P2P, DS.</summary>
        [JsonProperty("type")]
        public ApimodelsCreateGameSessionRequestType Type { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelsCreateGameSessionRequestJoinability
    {
        [EnumMember(Value = "CLOSED")]
        CLOSED,
        [EnumMember(Value = "FRIENDS_OF_FRIENDS")]
        FRIENDSOFFRIENDS,
        [EnumMember(Value = "FRIENDS_OF_LEADER")]
        FRIENDSOFLEADER,
        [EnumMember(Value = "FRIENDS_OF_MEMBERS")]
        FRIENDSOFMEMBERS,
        [EnumMember(Value = "INVITE_ONLY")]
        INVITEONLY,
        [EnumMember(Value = "OPEN")]
        OPEN
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelsCreateGameSessionRequestTextChatMode
    {
        [EnumMember(Value = "GAME")]
        GAME,
        [EnumMember(Value = "GAME_AND_TEAM")]
        GAMEANDTEAM,
        [EnumMember(Value = "NONE")]
        NONE,
        [EnumMember(Value = "TEAM")]
        TEAM
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelsCreateGameSessionRequestType
    {
        [EnumMember(Value = "DS")]
        DS,
        [EnumMember(Value = "NONE")]
        NONE,
        [EnumMember(Value = "P2P")]
        P2P
    }

    /// <summary>Request to create a new party session.</summary>
    public class ApimodelsCreatePartyRequest
    {
        /// <summary>Custom key-value attributes for the party.</summary>
        [JsonProperty("attributes")]
        public Dictionary<string, object> Attributes { get; set; }
        /// <summary>Name of the configuration template to apply to this party.</summary>
        [JsonProperty("configurationName")]
        public string ConfigurationName { get; set; }
        /// <summary>Seconds before the service removes a disconnected member from the party.</summary>
        [JsonProperty("inactiveTimeout")]
        public int InactiveTimeout { get; set; }
        /// <summary>Seconds a player has to respond to an invitation before it expires.</summary>
        [JsonProperty("inviteTimeout")]
        public int InviteTimeout { get; set; }
        /// <summary>Controls who can join the party. Valid values: OPEN, INVITE_ONLY, CLOSED.</summary>
        [JsonProperty("joinability")]
        public ApimodelsCreatePartyRequestJoinability Joinability { get; set; }
        /// <summary>Member count cap for the party.</summary>
        [JsonProperty("maxPlayers")]
        public int MaxPlayers { get; set; }
        /// <summary>List of initial members to add to the party.</summary>
        [JsonProperty("members")]
        public List<ApimodelsRequestMember> Members { get; set; }
        /// <summary>Member count required for the party.</summary>
        [JsonProperty("minPlayers")]
        public int MinPlayers { get; set; }
        [JsonProperty("password")]
        public string? Password { get; set; }
        /// <summary>Whether text chat is active for the party. Defaults to false.</summary>
        [JsonProperty("textChat")]
        public bool TextChat { get; set; }
        /// <summary>Party type. Valid values: NONE, P2P, DS.</summary>
        [JsonProperty("type")]
        public ApimodelsCreatePartyRequestType Type { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelsCreatePartyRequestJoinability
    {
        [EnumMember(Value = "CLOSED")]
        CLOSED,
        [EnumMember(Value = "FRIENDS_OF_FRIENDS")]
        FRIENDSOFFRIENDS,
        [EnumMember(Value = "FRIENDS_OF_LEADER")]
        FRIENDSOFLEADER,
        [EnumMember(Value = "FRIENDS_OF_MEMBERS")]
        FRIENDSOFMEMBERS,
        [EnumMember(Value = "INVITE_ONLY")]
        INVITEONLY,
        [EnumMember(Value = "OPEN")]
        OPEN
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelsCreatePartyRequestType
    {
        [EnumMember(Value = "DS")]
        DS,
        [EnumMember(Value = "NONE")]
        NONE,
        [EnumMember(Value = "P2P")]
        P2P
    }

    /// <summary>Request to delete game sessions in bulk.</summary>
    public class ApimodelsDeleteBulkGameSessionRequest
    {
        /// <summary>List of game session IDs to delete.</summary>
        [JsonProperty("ids")]
        public List<string> Ids { get; set; }
    }

    /// <summary>Outcome of a bulk game session deletion.</summary>
    public class ApimodelsDeleteBulkGameSessionsAPIResponse
    {
        /// <summary>List of game session IDs the service failed to delete.</summary>
        [JsonProperty("failed")]
        public List<ApimodelsResponseDeleteBulkGameSessions>? Failed { get; set; }
        /// <summary>List of game session IDs that were successfully deleted.</summary>
        [JsonProperty("success")]
        public List<string>? Success { get; set; }
    }

    /// <summary>Request to delete party sessions in bulk.</summary>
    public class ApimodelsDeleteBulkPartySessionRequest
    {
        /// <summary>List of party session IDs to delete.</summary>
        [JsonProperty("ids")]
        public List<string> Ids { get; set; }
    }

    /// <summary>Outcome of a bulk party session deletion.</summary>
    public class ApimodelsDeleteBulkPartySessionsAPIResponse
    {
        /// <summary>List of party session IDs the service failed to delete.</summary>
        [JsonProperty("failed")]
        public List<ApimodelsResponseDeleteBulkPartySessions>? Failed { get; set; }
        /// <summary>List of party session IDs that were successfully deleted.</summary>
        [JsonProperty("success")]
        public List<string>? Success { get; set; }
    }

    /// <summary>Dedicated server information for a game session.</summary>
    public class ApimodelsDSInformationResponse
    {
        /// <summary>Timestamp of server provisioning. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("CreatedAt")]
        public string CreatedAt { get; set; }
        /// <summary>Timestamp of the server request. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("RequestedAt")]
        public string RequestedAt { get; set; }
        [JsonProperty("Server")]
        public ModelsGameServer? Server { get; set; }
        /// <summary>Dedicated server status (backward-compatible field). Valid values: NEED_TO_REQUEST, REQUESTED, PREPARING, AVAILABLE, FAILED_TO_REQUEST, DS_ERROR, DS_CANCELLED, ENDED, UNKNOWN.</summary>
        [JsonProperty("Status")]
        public ApimodelsDSInformationResponseStatus? Status { get; set; }
        /// <summary>Current dedicated server status. Valid values: NEED_TO_REQUEST, REQUESTED, PREPARING, AVAILABLE, FAILED_TO_REQUEST, DS_ERROR, DS_CANCELLED, ENDED, UNKNOWN.</summary>
        [JsonProperty("StatusV2")]
        public ApimodelsDSInformationResponseStatusV2? StatusV2 { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelsDSInformationResponseStatus
    {
        [EnumMember(Value = "AVAILABLE")]
        AVAILABLE,
        [EnumMember(Value = "DS_ERROR")]
        DSERROR,
        [EnumMember(Value = "FAILED_TO_REQUEST")]
        FAILEDTOREQUEST,
        [EnumMember(Value = "NEED_TO_REQUEST")]
        NEEDTOREQUEST,
        [EnumMember(Value = "PREPARING")]
        PREPARING,
        [EnumMember(Value = "REQUESTED")]
        REQUESTED
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelsDSInformationResponseStatusV2
    {
        [EnumMember(Value = "AVAILABLE")]
        AVAILABLE,
        [EnumMember(Value = "DS_CANCELLED")]
        DSCANCELLED,
        [EnumMember(Value = "DS_ERROR")]
        DSERROR,
        [EnumMember(Value = "ENDED")]
        ENDED,
        [EnumMember(Value = "FAILED_TO_REQUEST")]
        FAILEDTOREQUEST,
        [EnumMember(Value = "NEED_TO_REQUEST")]
        NEEDTOREQUEST,
        [EnumMember(Value = "PREPARING")]
        PREPARING,
        [EnumMember(Value = "REQUESTED")]
        REQUESTED,
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN
    }

    /// <summary>Response containing a list of environment variable configurations.</summary>
    public class ApimodelsEnvironmentVariableListResponse
    {
        /// <summary>List of environment variable entries.</summary>
        [JsonProperty("data")]
        public List<ApimodelsEnvironmentVariableResponse> Data { get; set; }
    }

    /// <summary>Environment variable configuration with its current and default values.</summary>
    public class ApimodelsEnvironmentVariableResponse
    {
        /// <summary>Current active value of the environment variable.</summary>
        [JsonProperty("actualValue")]
        public string? ActualValue { get; set; }
        /// <summary>Default value of the environment variable when not explicitly configured.</summary>
        [JsonProperty("defaultValue")]
        public string? DefaultValue { get; set; }
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Name of the environment variable.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
    }

    /// <summary>Paginated query response containing game sessions.</summary>
    public class ApimodelsGameSessionQueryResponse
    {
        /// <summary>List of game sessions matching the query.</summary>
        [JsonProperty("data")]
        public List<ApimodelsGameSessionResponse> Data { get; set; }
        [JsonProperty("paging")]
        public ApimodelsPagination Paging { get; set; }
    }

    /// <summary>Game session details including members, teams, and dedicated server information.</summary>
    public class ApimodelsGameSessionResponse
    {
        [JsonProperty("DSInformation")]
        public ApimodelsDSInformationResponse DSInformation { get; set; }
        /// <summary>Custom key-value attributes for the game session.</summary>
        [JsonProperty("attributes")]
        public Dictionary<string, object>? Attributes { get; set; }
        /// <summary>Matchmaking backfill ticket ID associated with this session.</summary>
        [JsonProperty("backfillTicketID")]
        public string BackfillTicketID { get; set; }
        /// <summary>Join code that players can use to join this session directly.</summary>
        [JsonProperty("code")]
        public string? Code { get; set; }
        [JsonProperty("configuration")]
        public ApimodelsPublicConfiguration Configuration { get; set; }
        /// <summary>Timestamp of game session creation. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>AccelByte user ID of the player who created the session.</summary>
        [JsonProperty("createdBy")]
        public string CreatedBy { get; set; }
        /// <summary>Timestamp when the game session expires. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("expiredAt")]
        public string? ExpiredAt { get; set; }
        /// <summary>Unique identifier of the game session.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Whether the session currently has at least one active member. Defaults to false.</summary>
        [JsonProperty("isActive")]
        public bool IsActive { get; set; }
        /// <summary>Whether the session has reached its player capacity cap. Defaults to false.</summary>
        [JsonProperty("isFull")]
        public bool IsFull { get; set; }
        /// <summary>AccelByte user ID of the current session leader.</summary>
        [JsonProperty("leaderID")]
        public string LeaderID { get; set; }
        /// <summary>Name of the matchmaking pool that created this session.</summary>
        [JsonProperty("matchPool")]
        public string MatchPool { get; set; }
        /// <summary>List of current session members and their statuses.</summary>
        [JsonProperty("members")]
        public List<ApimodelsUserResponse> Members { get; set; }
        /// <summary>Game namespace the session belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Session storage data organized by member user ID.</summary>
        [JsonProperty("storage")]
        public Dictionary<string, object>? Storage { get; set; }
        /// <summary>List of team configurations in the session.</summary>
        [JsonProperty("teams")]
        public List<ModelsTeam>? Teams { get; set; }
        /// <summary>List of matchmaking ticket IDs associated with this session.</summary>
        [JsonProperty("ticketIDs")]
        public List<string>? TicketIDs { get; set; }
        /// <summary>Timestamp when the session was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>Current version of the session, used for optimistic concurrency control.</summary>
        [JsonProperty("version")]
        public int Version { get; set; }
    }

    public class ApimodelsGetPasswordResponse
    {
        [JsonProperty("password")]
        public string Password { get; set; }
    }

    /// <summary>Global configuration settings for the session service.</summary>
    public class ApimodelsGlobalConfigurationResponse
    {
        /// <summary>List of namespaces excluded from session service metrics collection.</summary>
        [JsonProperty("metricExcludedNamespaces")]
        public List<string>? MetricExcludedNamespaces { get; set; }
        /// <summary>Mapping of primary regions to their fallback region lists for DS failover.</summary>
        [JsonProperty("regionRetryMapping")]
        public Dictionary<string, object> RegionRetryMapping { get; set; }
        /// <summary>List of region-to-URL mappings for DS provider endpoints.</summary>
        [JsonProperty("regionURLMapping")]
        public List<string> RegionURLMapping { get; set; }
        /// <summary>Game mode identifier used in test environments.</summary>
        [JsonProperty("testGameMode")]
        public string TestGameMode { get; set; }
        /// <summary>List of region-to-URL mappings used in test environments.</summary>
        [JsonProperty("testRegionURLMapping")]
        public List<string> TestRegionURLMapping { get; set; }
        /// <summary>List of AccelByte user IDs targeted for testing.</summary>
        [JsonProperty("testTargetUserIDs")]
        public List<string> TestTargetUserIDs { get; set; }
        /// <summary>Timestamp when the global configuration was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    /// <summary>Request to join a session using a join code.</summary>
    public class ApimodelsJoinByCodeRequest
    {
        /// <summary>Join code for the session to join.</summary>
        [JsonProperty("code")]
        public string Code { get; set; }
    }

    public class ApimodelsJoinSessionRequest
    {
        [JsonProperty("password")]
        public string? Password { get; set; }
    }

    /// <summary>Response after kicking a member from a party.</summary>
    public class ApimodelsKickResponse
    {
        /// <summary>AccelByte user ID of the current party leader.</summary>
        [JsonProperty("leaderID")]
        public string LeaderID { get; set; }
        /// <summary>List of remaining party members after the kick.</summary>
        [JsonProperty("members")]
        public List<ApimodelsUserResponse> Members { get; set; }
        /// <summary>Unique identifier of the party.</summary>
        [JsonProperty("partyID")]
        public string PartyID { get; set; }
    }

    /// <summary>Paginated response containing native platform session data.</summary>
    public class ApimodelsNativeSessionPagingResponse
    {
        /// <summary>List of native platform session entries.</summary>
        [JsonProperty("data")]
        public List<ModelNativeSession> Data { get; set; }
        [JsonProperty("paging")]
        public ApimodelsPagination Paging { get; set; }
    }

    /// <summary>Cursor-based pagination metadata for navigating result sets.</summary>
    public class ApimodelsPagination
    {
        /// <summary>URL of the first page of results.</summary>
        [JsonProperty("first")]
        public string First { get; set; }
        /// <summary>URL of the last page of results.</summary>
        [JsonProperty("last")]
        public string Last { get; set; }
        /// <summary>URL of the next page of results, or empty if this is the last page.</summary>
        [JsonProperty("next")]
        public string Next { get; set; }
        /// <summary>URL of the previous page of results, or empty if this is the first page.</summary>
        [JsonProperty("previous")]
        public string Previous { get; set; }
    }

    /// <summary>Paginated query response containing party sessions.</summary>
    public class ApimodelsPartyQueryResponse
    {
        /// <summary>List of party sessions matching the query.</summary>
        [JsonProperty("data")]
        public List<ApimodelsPartySessionResponse> Data { get; set; }
        [JsonProperty("paging")]
        public ApimodelsPagination Paging { get; set; }
    }

    /// <summary>Party session details including members, storage, and join information.</summary>
    public class ApimodelsPartySessionResponse
    {
        /// <summary>Custom key-value attributes for the party session.</summary>
        [JsonProperty("attributes")]
        public Dictionary<string, object>? Attributes { get; set; }
        /// <summary>Join code that players can use to join this party directly.</summary>
        [JsonProperty("code")]
        public string Code { get; set; }
        [JsonProperty("configuration")]
        public ApimodelsPublicConfiguration Configuration { get; set; }
        /// <summary>Timestamp of party creation. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>AccelByte user ID of the player who created the party.</summary>
        [JsonProperty("createdBy")]
        public string CreatedBy { get; set; }
        /// <summary>Timestamp when the party session expires. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("expiredAt")]
        public string? ExpiredAt { get; set; }
        /// <summary>Unique identifier of the party session.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Whether the party currently has at least one active member. Defaults to false.</summary>
        [JsonProperty("isActive")]
        public bool IsActive { get; set; }
        /// <summary>Whether the party has reached its member capacity cap. Defaults to false.</summary>
        [JsonProperty("isFull")]
        public bool IsFull { get; set; }
        /// <summary>AccelByte user ID of the current party leader.</summary>
        [JsonProperty("leaderID")]
        public string LeaderID { get; set; }
        /// <summary>List of current party members and their statuses.</summary>
        [JsonProperty("members")]
        public List<ApimodelsUserResponse> Members { get; set; }
        /// <summary>Game namespace the party belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Party storage data organized by member user ID.</summary>
        [JsonProperty("storage")]
        public Dictionary<string, object>? Storage { get; set; }
        /// <summary>Timestamp when the party was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>Current version of the party, used for optimistic concurrency control.</summary>
        [JsonProperty("version")]
        public int Version { get; set; }
    }

    /// <summary>Request to store or update a player's session attributes.</summary>
    public class ApimodelsPlayerAttributesRequestBody
    {
        /// <summary>Whether cross-platform play is active for this player. Defaults to false.</summary>
        [JsonProperty("crossplayEnabled")]
        public bool CrossplayEnabled { get; set; }
        /// <summary>The player's current active platform.</summary>
        [JsonProperty("currentPlatform")]
        public string CurrentPlatform { get; set; }
        /// <summary>The parameter is optional</summary>
        [JsonProperty("data")]
        public Dictionary<string, object> Data { get; set; }
        /// <summary>The parameter is optional and the system populates it automatically. You can pass an empty array if needed.</summary>
        [JsonProperty("platforms")]
        public List<ModelsUserPlatformInfo> Platforms { get; set; }
        /// <summary>List of roles assigned to the player.</summary>
        [JsonProperty("roles")]
        public List<string>? Roles { get; set; }
        /// <summary>The parameter is optional and the system populates it automatically. You can pass an empty string if needed.</summary>
        [JsonProperty("simultaneousPlatform")]
        public string SimultaneousPlatform { get; set; }
    }

    /// <summary>Player session attributes including platform and cross-play settings.</summary>
    public class ApimodelsPlayerAttributesResponseBody
    {
        /// <summary>Whether cross-platform play is active for this player. Defaults to false.</summary>
        [JsonProperty("crossplayEnabled")]
        public bool CrossplayEnabled { get; set; }
        /// <summary>The player's current active platform.</summary>
        [JsonProperty("currentPlatform")]
        public string CurrentPlatform { get; set; }
        /// <summary>Extra player attribute data.</summary>
        [JsonProperty("data")]
        public Dictionary<string, object> Data { get; set; }
        /// <summary>List of platforms the player is active on.</summary>
        [JsonProperty("platforms")]
        public List<ModelsUserPlatformInfo> Platforms { get; set; }
        /// <summary>List of roles assigned to the player.</summary>
        [JsonProperty("roles")]
        public List<string> Roles { get; set; }
        /// <summary>AccelByte user ID of the player.</summary>
        [JsonProperty("userID")]
        public string UserID { get; set; }
    }

    /// <summary>Player platform information including their current platform and cross-play status.</summary>
    public class ApimodelsPlayerPlatform
    {
        /// <summary>Whether cross-platform play is active for this player. Defaults to false.</summary>
        [JsonProperty("crossplayEnabled")]
        public bool? CrossplayEnabled { get; set; }
        /// <summary>The player's current active platform.</summary>
        [JsonProperty("currentPlatform")]
        public string CurrentPlatform { get; set; }
        /// <summary>AccelByte user ID of the player.</summary>
        [JsonProperty("userID")]
        public string UserID { get; set; }
    }

    /// <summary>Request to retrieve the current platform for a list of players.</summary>
    public class ApimodelsPlayersCurrentPlatformRequest
    {
        /// <summary>List of AccelByte user IDs to query platform information for.</summary>
        [JsonProperty("userIDs")]
        public List<string> UserIDs { get; set; }
    }

    /// <summary>Response containing the current platform data for a list of players.</summary>
    public class ApimodelsPlayersCurrentPlatformResponse
    {
        /// <summary>List of player platform entries.</summary>
        [JsonProperty("data")]
        public List<ApimodelsPlayerPlatform> Data { get; set; }
    }

    /// <summary>Request to promote a party member to leader.</summary>
    public class ApimodelsPromoteLeaderRequest
    {
        /// <summary>AccelByte user ID of the member to promote as the new leader.</summary>
        [JsonProperty("leaderID")]
        public string LeaderID { get; set; }
    }

    /// <summary>PlayStation Network app server credentials for session synchronization.</summary>
    public class ApimodelsPSNAppServerCredentialRecord
    {
        /// <summary>PlayStation Network client ID for server-to-server authentication.</summary>
        [JsonProperty("clientId")]
        public string ClientId { get; set; }
        /// <summary>PlayStation Network client secret for server-to-server authentication.</summary>
        [JsonProperty("clientSecret")]
        public string ClientSecret { get; set; }
        /// <summary>OAuth scope required for PlayStation Network session access.</summary>
        [JsonProperty("scope")]
        public string Scope { get; set; }
    }

    /// <summary>Public session configuration for a namespace.</summary>
    public class ApimodelsPublicConfiguration
    {
        /// <summary>PlayStation Network base URL used for session synchronization.</summary>
        [JsonProperty("PSNBaseURL")]
        public string? PSNBaseURL { get; set; }
        [JsonProperty("PSNEnvironment")]
        public string? PSNEnvironment { get; set; }
        /// <summary>Timeout in minutes for claiming a dedicated server from AMS.</summary>
        [JsonProperty("amsClaimTimeoutMinutes")]
        public int? AmsClaimTimeoutMinutes { get; set; }
        /// <summary>Name of the application associated with this configuration.</summary>
        [JsonProperty("appName")]
        public string? AppName { get; set; }
        [JsonProperty("asyncProcessDSRequest")]
        public ModelsAsyncProcessDSRequest? AsyncProcessDSRequest { get; set; }
        /// <summary>Custom key-value attributes attached to sessions created from this configuration.</summary>
        [JsonProperty("attributes")]
        public Dictionary<string, object>? Attributes { get; set; }
        /// <summary>Whether invited players are automatically joined. Defaults to false.</summary>
        [JsonProperty("autoJoin")]
        public bool AutoJoin { get; set; }
        /// <summary>Required client version to join sessions using this configuration.</summary>
        [JsonProperty("clientVersion")]
        public string ClientVersion { get; set; }
        /// <summary>Custom gRPC URL for receiving session event callbacks.</summary>
        [JsonProperty("customURLGRPC")]
        public string? CustomURLGRPC { get; set; }
        /// <summary>DS deployment name used to provision dedicated servers.</summary>
        [JsonProperty("deployment")]
        public string Deployment { get; set; }
        /// <summary>Whether join code generation is off. Defaults to false.</summary>
        [JsonProperty("disableCodeGeneration")]
        public bool? DisableCodeGeneration { get; set; }
        /// <summary>Whether automatic invite reminders are off. Defaults to false.</summary>
        [JsonProperty("disableResendInvite")]
        public bool? DisableResendInvite { get; set; }
        /// <summary>Whether the DS must manually signal readiness before the session is available. Defaults to false.</summary>
        [JsonProperty("dsManualSetReady")]
        public bool? DsManualSetReady { get; set; }
        /// <summary>DS provider used to spin up dedicated servers. Valid values: DSMC, AMS, custom.</summary>
        [JsonProperty("dsSource")]
        public string? DsSource { get; set; }
        /// <summary>Whether the service generates a shared secret for session authentication. Defaults to false.</summary>
        [JsonProperty("enableSecret")]
        public bool? EnableSecret { get; set; }
        /// <summary>List of fallback claim keys used when the preferred DS claim fails.</summary>
        [JsonProperty("fallbackClaimKeys")]
        public List<string>? FallbackClaimKeys { get; set; }
        [JsonProperty("grpcSessionConfig")]
        public ModelsExtendConfiguration? GrpcSessionConfig { get; set; }
        /// <summary>Whether session storage becomes read-only after initial write. Defaults to false.</summary>
        [JsonProperty("immutableStorage")]
        public bool? ImmutableStorage { get; set; }
        /// <summary>Seconds before the service drops a disconnected player from the session.</summary>
        [JsonProperty("inactiveTimeout")]
        public int InactiveTimeout { get; set; }
        /// <summary>Seconds a player has to respond to an invitation before it expires.</summary>
        [JsonProperty("inviteTimeout")]
        public int InviteTimeout { get; set; }
        /// <summary>Controls who can join sessions. Valid values: OPEN, INVITE_ONLY, CLOSED.</summary>
        [JsonProperty("joinability")]
        public ApimodelsPublicConfigurationJoinability Joinability { get; set; }
        /// <summary>Seconds to wait before promoting a new leader after the current leader disconnects.</summary>
        [JsonProperty("leaderElectionGracePeriod")]
        public int? LeaderElectionGracePeriod { get; set; }
        /// <summary>Whether players must manually rejoin after a websocket reconnect. Defaults to false.</summary>
        [JsonProperty("manualRejoin")]
        public bool? ManualRejoin { get; set; }
        /// <summary>Concurrent active session cap per user.</summary>
        [JsonProperty("maxActiveSession")]
        public int? MaxActiveSession { get; set; }
        /// <summary>Player count cap for a session.</summary>
        [JsonProperty("maxPlayers")]
        public int MaxPlayers { get; set; }
        /// <summary>Player count required before requesting a dedicated server.</summary>
        [JsonProperty("minPlayers")]
        public int MinPlayers { get; set; }
        /// <summary>Unique name of this session configuration.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        [JsonProperty("nativeSessionSetting")]
        public ModelsNativeSessionSetting? NativeSessionSetting { get; set; }
        /// <summary>Character set used when generating party join codes.</summary>
        [JsonProperty("partyCodeGeneratorString")]
        public string? PartyCodeGeneratorString { get; set; }
        /// <summary>Length of generated party join codes.</summary>
        [JsonProperty("partyCodeLength")]
        public int? PartyCodeLength { get; set; }
        /// <summary>Whether the session persists after all players leave. Defaults to false.</summary>
        [JsonProperty("persistent")]
        public bool Persistent { get; set; }
        /// <summary>List of preferred claim keys when requesting a dedicated server.</summary>
        [JsonProperty("preferredClaimKeys")]
        public List<string>? PreferredClaimKeys { get; set; }
        /// <summary>List of preferred regions for dedicated server deployment.</summary>
        [JsonProperty("requestedRegions")]
        public List<string>? RequestedRegions { get; set; }
        /// <summary>Whether text chat is active. Defaults to false.</summary>
        [JsonProperty("textChat")]
        public bool TextChat { get; set; }
        /// <summary>Text chat scope. Valid values: GLOBAL, NAMESPACE, SESSION.</summary>
        [JsonProperty("textChatMode")]
        public ApimodelsPublicConfigurationTextChatMode? TextChatMode { get; set; }
        /// <summary>Whether the session ends when team membership constraints are no longer met. Defaults to false.</summary>
        [JsonProperty("tieTeamsSessionLifetime")]
        public bool? TieTeamsSessionLifetime { get; set; }
        /// <summary>Session lifetime in hours before expiry. Max: 168.</summary>
        [JsonProperty("ttlHours")]
        public int? TtlHours { get; set; }
        /// <summary>Session type. Valid values: NONE, P2P, DS.</summary>
        [JsonProperty("type")]
        public ApimodelsPublicConfigurationType Type { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelsPublicConfigurationJoinability
    {
        [EnumMember(Value = "CLOSED")]
        CLOSED,
        [EnumMember(Value = "FRIENDS_OF_FRIENDS")]
        FRIENDSOFFRIENDS,
        [EnumMember(Value = "FRIENDS_OF_LEADER")]
        FRIENDSOFLEADER,
        [EnumMember(Value = "FRIENDS_OF_MEMBERS")]
        FRIENDSOFMEMBERS,
        [EnumMember(Value = "INVITE_ONLY")]
        INVITEONLY,
        [EnumMember(Value = "OPEN")]
        OPEN
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelsPublicConfigurationTextChatMode
    {
        [EnumMember(Value = "GAME")]
        GAME,
        [EnumMember(Value = "GAME_AND_TEAM")]
        GAMEANDTEAM,
        [EnumMember(Value = "NONE")]
        NONE,
        [EnumMember(Value = "TEAM")]
        TEAM
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelsPublicConfigurationType
    {
        [EnumMember(Value = "DS")]
        DS,
        [EnumMember(Value = "NONE")]
        NONE,
        [EnumMember(Value = "P2P")]
        P2P
    }

    /// <summary>Request to update the global session service configuration.</summary>
    public class ApimodelsPutGlobalConfigurationRequest
    {
        /// <summary>List of namespaces excluded from session service metrics collection.</summary>
        [JsonProperty("metricExcludedNamespaces")]
        public List<string> MetricExcludedNamespaces { get; set; }
        /// <summary>Mapping of primary regions to their fallback region lists for DS failover.</summary>
        [JsonProperty("regionRetryMapping")]
        public Dictionary<string, object> RegionRetryMapping { get; set; }
        /// <summary>List of region-to-URL mappings for DS provider endpoints.</summary>
        [JsonProperty("regionURLMapping")]
        public List<string> RegionURLMapping { get; set; }
        /// <summary>Game mode identifier used in test environments.</summary>
        [JsonProperty("testGameMode")]
        public string TestGameMode { get; set; }
        /// <summary>List of region-to-URL mappings used in test environments.</summary>
        [JsonProperty("testRegionURLMapping")]
        public List<string> TestRegionURLMapping { get; set; }
        /// <summary>List of AccelByte user IDs targeted for testing.</summary>
        [JsonProperty("testTargetUserIDs")]
        public List<string> TestTargetUserIDs { get; set; }
    }

    /// <summary>Request to update platform credentials for native session synchronization.</summary>
    public class ApimodelsPutPlatformCredentialsRequest
    {
        [JsonProperty("psn")]
        public ApimodelsPSNAppServerCredentialRecord Psn { get; set; }
    }

    /// <summary>Member entry for a session or party creation request.</summary>
    public class ApimodelsRequestMember
    {
        /// <summary>AccelByte user ID of the member.</summary>
        [JsonProperty("ID")]
        public string ID { get; set; }
        /// <summary>Platform identifier for the member's gaming platform.</summary>
        [JsonProperty("PlatformID")]
        public string PlatformID { get; set; }
        /// <summary>Platform-specific user ID for the member.</summary>
        [JsonProperty("PlatformUserID")]
        public string PlatformUserID { get; set; }
    }

    /// <summary>Individual result entry from a bulk game session deletion.</summary>
    public class ApimodelsResponseDeleteBulkGameSessions
    {
        /// <summary>Error message if the service failed to delete the game session.</summary>
        [JsonProperty("error")]
        public string Error { get; set; }
        /// <summary>Unique identifier of the game session.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
    }

    /// <summary>Individual result entry from a bulk party session deletion.</summary>
    public class ApimodelsResponseDeleteBulkPartySessions
    {
        /// <summary>Error message if the service failed to delete the party session.</summary>
        [JsonProperty("error")]
        public string Error { get; set; }
        /// <summary>Unique identifier of the party session.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
    }

    /// <summary>Shared secret used for session authentication.</summary>
    public class ApimodelsServerSecret
    {
        /// <summary>Secret value used by the game server to authenticate session requests.</summary>
        [JsonProperty("secret")]
        public string Secret { get; set; }
    }

    /// <summary>Request to invite a player to a session.</summary>
    public class ApimodelsSessionInviteRequest
    {
        /// <summary>Optional metadata to attach to the invitation.</summary>
        [JsonProperty("metadata")]
        public Dictionary<string, string>? Metadata { get; set; }
        /// <summary>Platform identifier of the invited player's gaming platform.</summary>
        [JsonProperty("platformID")]
        public string PlatformID { get; set; }
        /// <summary>AccelByte user ID of the player to invite.</summary>
        [JsonProperty("userID")]
        public string UserID { get; set; }
    }

    /// <summary>Response after sending a session invitation.</summary>
    public class ApimodelsSessionInviteResponse
    {
        /// <summary>Platform-specific user ID of the invited player.</summary>
        [JsonProperty("platformUserID")]
        public string PlatformUserID { get; set; }
    }

    /// <summary>Request to update session storage data.</summary>
    public class ApimodelsSessionStorageRequest
    {
        /// <summary>Storage data associated with the session leader, as a JSON object.</summary>
        [JsonProperty("leader")]
        public Dictionary<string, object> Leader { get; set; }
    }

    /// <summary>Request to signal that a dedicated server is ready to accept players.</summary>
    public class ApimodelsSetDSReadyRequest
    {
        /// <summary>Whether the dedicated server is ready to accept players. Set to true to mark the DS as ready.</summary>
        [JsonProperty("ready")]
        public bool Ready { get; set; }
    }

    /// <summary>Request to update an existing session configuration template.</summary>
    public class ApimodelsUpdateConfigurationTemplateRequest
    {
        [JsonProperty("NativeSessionSetting")]
        public ModelsNativeSessionSetting? NativeSessionSetting { get; set; }
        /// <summary>PlayStation Network base URL used for session synchronization.</summary>
        [JsonProperty("PSNBaseUrl")]
        public string? PSNBaseUrl { get; set; }
        [JsonProperty("PSNEnvironment")]
        public string? PSNEnvironment { get; set; }
        /// <summary>Timeout in minutes for claiming a dedicated server from AMS.</summary>
        [JsonProperty("amsClaimTimeoutMinutes")]
        public int? AmsClaimTimeoutMinutes { get; set; }
        /// <summary>Name of the application associated with this configuration template.</summary>
        [JsonProperty("appName")]
        public string? AppName { get; set; }
        [JsonProperty("asyncProcessDSRequest")]
        public ModelsAsyncProcessDSRequest? AsyncProcessDSRequest { get; set; }
        /// <summary>Custom key-value attributes attached to sessions created from this template.</summary>
        [JsonProperty("attributes")]
        public Dictionary<string, object>? Attributes { get; set; }
        /// <summary>Whether invited players are automatically joined without requiring explicit acceptance. Defaults to false.</summary>
        [JsonProperty("autoJoin")]
        public bool? AutoJoin { get; set; }
        /// <summary>Whether players are automatically removed when they disconnect. Defaults to false.</summary>
        [JsonProperty("autoLeaveSession")]
        public bool? AutoLeaveSession { get; set; }
        /// <summary>Required client version to join sessions using this template.</summary>
        [JsonProperty("clientVersion")]
        public string ClientVersion { get; set; }
        /// <summary>Custom gRPC URL for receiving session event callbacks.</summary>
        [JsonProperty("customURLGRPC")]
        public string? CustomURLGRPC { get; set; }
        /// <summary>DS deployment name used to provision dedicated servers for this template.</summary>
        [JsonProperty("deployment")]
        public string Deployment { get; set; }
        /// <summary>Whether the system disables join code generation for sessions using this template. Defaults to false.</summary>
        [JsonProperty("disableCodeGeneration")]
        public bool? DisableCodeGeneration { get; set; }
        /// <summary>Whether the system suppresses automatic invite reminder notifications. Defaults to false.</summary>
        [JsonProperty("disableResendInvite")]
        public bool? DisableResendInvite { get; set; }
        /// <summary>Whether the DS must manually signal readiness before the session is available. Defaults to false.</summary>
        [JsonProperty("dsManualSetReady")]
        public bool? DsManualSetReady { get; set; }
        /// <summary>DS provider used to spin up dedicated servers. Valid values: DSMC, AMS, custom.</summary>
        [JsonProperty("dsSource")]
        public string? DsSource { get; set; }
        /// <summary>Whether the service generates a shared secret for session authentication. Defaults to false.</summary>
        [JsonProperty("enableSecret")]
        public bool? EnableSecret { get; set; }
        /// <summary>List of fallback claim keys used when the preferred DS claim attempt fails.</summary>
        [JsonProperty("fallbackClaimKeys")]
        public List<string>? FallbackClaimKeys { get; set; }
        [JsonProperty("grpcSessionConfig")]
        public ModelsExtendConfiguration? GrpcSessionConfig { get; set; }
        /// <summary>Whether session storage becomes read-only after the initial write. Defaults to false.</summary>
        [JsonProperty("immutableStorage")]
        public bool? ImmutableStorage { get; set; }
        /// <summary>Seconds before the service drops a disconnected player from the session.</summary>
        [JsonProperty("inactiveTimeout")]
        public int InactiveTimeout { get; set; }
        /// <summary>Seconds a player has to respond to an invitation before it expires.</summary>
        [JsonProperty("inviteTimeout")]
        public int InviteTimeout { get; set; }
        /// <summary>Controls who can join sessions using this template. Valid values: OPEN, INVITE_ONLY, CLOSED.</summary>
        [JsonProperty("joinability")]
        public ApimodelsUpdateConfigurationTemplateRequestJoinability Joinability { get; set; }
        /// <summary>Seconds to wait before promoting a new leader after the current leader disconnects.</summary>
        [JsonProperty("leaderElectionGracePeriod")]
        public int? LeaderElectionGracePeriod { get; set; }
        /// <summary>Whether players must manually rejoin after a websocket reconnect. Defaults to false.</summary>
        [JsonProperty("manualRejoin")]
        public bool? ManualRejoin { get; set; }
        /// <summary>Concurrent active session cap per user under this template.</summary>
        [JsonProperty("maxActiveSessions")]
        public int? MaxActiveSessions { get; set; }
        /// <summary>Player count cap for a session.</summary>
        [JsonProperty("maxPlayers")]
        public int MaxPlayers { get; set; }
        /// <summary>Player count required before requesting a dedicated server.</summary>
        [JsonProperty("minPlayers")]
        public int MinPlayers { get; set; }
        /// <summary>Unique name of the configuration template.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Character set used when generating party join codes.</summary>
        [JsonProperty("partyCodeGeneratorString")]
        public string? PartyCodeGeneratorString { get; set; }
        /// <summary>Length of generated party join codes.</summary>
        [JsonProperty("partyCodeLength")]
        public int? PartyCodeLength { get; set; }
        /// <summary>Whether the session persists after all players leave. Defaults to false.</summary>
        [JsonProperty("persistent")]
        public bool Persistent { get; set; }
        /// <summary>List of preferred claim keys used when requesting a dedicated server.</summary>
        [JsonProperty("preferredClaimKeys")]
        public List<string>? PreferredClaimKeys { get; set; }
        /// <summary>List of preferred regions for dedicated server deployment.</summary>
        [JsonProperty("requestedRegions")]
        public List<string> RequestedRegions { get; set; }
        /// <summary>Whether text chat is active for sessions using this template. Defaults to false.</summary>
        [JsonProperty("textChat")]
        public bool TextChat { get; set; }
        /// <summary>Text chat scope for sessions using this template. Valid values: GLOBAL, NAMESPACE, SESSION.</summary>
        [JsonProperty("textChatMode")]
        public ApimodelsUpdateConfigurationTemplateRequestTextChatMode? TextChatMode { get; set; }
        /// <summary>Whether the session ends when team membership constraints are no longer met. Defaults to false.</summary>
        [JsonProperty("tieTeamsSessionLifetime")]
        public bool? TieTeamsSessionLifetime { get; set; }
        /// <summary>Session lifetime in hours before expiry. Max: 168.</summary>
        [JsonProperty("ttlHours")]
        public int? TtlHours { get; set; }
        /// <summary>Session type. Valid values: NONE, P2P, DS.</summary>
        [JsonProperty("type")]
        public ApimodelsUpdateConfigurationTemplateRequestType Type { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelsUpdateConfigurationTemplateRequestJoinability
    {
        [EnumMember(Value = "CLOSED")]
        CLOSED,
        [EnumMember(Value = "FRIENDS_OF_FRIENDS")]
        FRIENDSOFFRIENDS,
        [EnumMember(Value = "FRIENDS_OF_LEADER")]
        FRIENDSOFLEADER,
        [EnumMember(Value = "FRIENDS_OF_MEMBERS")]
        FRIENDSOFMEMBERS,
        [EnumMember(Value = "INVITE_ONLY")]
        INVITEONLY,
        [EnumMember(Value = "OPEN")]
        OPEN
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelsUpdateConfigurationTemplateRequestTextChatMode
    {
        [EnumMember(Value = "GAME")]
        GAME,
        [EnumMember(Value = "GAME_AND_TEAM")]
        GAMEANDTEAM,
        [EnumMember(Value = "NONE")]
        NONE,
        [EnumMember(Value = "TEAM")]
        TEAM
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelsUpdateConfigurationTemplateRequestType
    {
        [EnumMember(Value = "DS")]
        DS,
        [EnumMember(Value = "NONE")]
        NONE,
        [EnumMember(Value = "P2P")]
        P2P
    }

    /// <summary>Request to update the backfill ticket ID for a game session.</summary>
    public class ApimodelsUpdateGameSessionBackfillRequest
    {
        /// <summary>New matchmaking backfill ticket ID to associate with the game session.</summary>
        [JsonProperty("backfillTicketID")]
        public string BackfillTicketID { get; set; }
    }

    /// <summary>Request to update dedicated server information for a game session.</summary>
    public class ApimodelsUpdateGamesessionDSInformationRequest
    {
        /// <summary>Region where the dedicated server runs.</summary>
        [JsonProperty("createdRegion")]
        public string CreatedRegion { get; set; }
        /// <summary>DS deployment name for the dedicated server.</summary>
        [JsonProperty("deployment")]
        public string Deployment { get; set; }
        [JsonProperty("description")]
        public string Description { get; set; }
        /// <summary>IP address of the dedicated server.</summary>
        [JsonProperty("ip")]
        public string Ip { get; set; }
        /// <summary>Port number on which the dedicated server is listening.</summary>
        [JsonProperty("port")]
        public int Port { get; set; }
        /// <summary>Region where the dedicated server is running.</summary>
        [JsonProperty("region")]
        public string Region { get; set; }
        /// <summary>Unique identifier of the dedicated server.</summary>
        [JsonProperty("serverId")]
        public string ServerId { get; set; }
        /// <summary>DS provider source. Valid values: DSMC, AMS, custom.</summary>
        [JsonProperty("source")]
        public string Source { get; set; }
        /// <summary>Dedicated server status. Valid values: NEED_TO_REQUEST,REQUESTED,PREPARING,AVAILABLE,FAILED_TO_REQUEST,DS_ERROR,DS_CANCELLED,ENDED,UNKNOWN.</summary>
        [JsonProperty("status")]
        public ApimodelsUpdateGamesessionDSInformationRequestStatus Status { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelsUpdateGamesessionDSInformationRequestStatus
    {
        [EnumMember(Value = "AVAILABLE")]
        AVAILABLE,
        [EnumMember(Value = "DS_ERROR")]
        DSERROR,
        [EnumMember(Value = "ENDED")]
        ENDED,
        [EnumMember(Value = "FAILED_TO_REQUEST")]
        FAILEDTOREQUEST
    }

    /// <summary>Response after updating a member's status in a game session.</summary>
    public class ApimodelsUpdateGameSessionMemberStatusResponse
    {
        /// <summary>Member's session status (backward-compatible). Valid values: INVITED,JOINED,CONNECTED,DISCONNECTED,DROPPED,REJECTED,KICKED,LEFT,TIMEOUT,TERMINATED,CANCELLED.</summary>
        [JsonProperty("status")]
        public ApimodelsUpdateGameSessionMemberStatusResponseStatus Status { get; set; }
        /// <summary>Member's current session status. Valid values: INVITED,JOINED,CONNECTED,DISCONNECTED,DROPPED,REJECTED,KICKED,LEFT,TIMEOUT,TERMINATED,CANCELLED.</summary>
        [JsonProperty("statusV2")]
        public ApimodelsUpdateGameSessionMemberStatusResponseStatusV2 StatusV2 { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelsUpdateGameSessionMemberStatusResponseStatus
    {
        [EnumMember(Value = "INVITED")]
        INVITED,
        [EnumMember(Value = "JOINED")]
        JOINED,
        [EnumMember(Value = "CONNECTED")]
        CONNECTED,
        [EnumMember(Value = "DISCONNECTED")]
        DISCONNECTED,
        [EnumMember(Value = "DROPPED")]
        DROPPED,
        [EnumMember(Value = "REJECTED")]
        REJECTED,
        [EnumMember(Value = "KICKED")]
        KICKED,
        [EnumMember(Value = "LEFT")]
        LEFT,
        [EnumMember(Value = "TIMEOUT")]
        TIMEOUT,
        [EnumMember(Value = "TERMINATED")]
        TERMINATED,
        [EnumMember(Value = "CANCELLED")]
        CANCELLED
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelsUpdateGameSessionMemberStatusResponseStatusV2
    {
        [EnumMember(Value = "INVITED")]
        INVITED,
        [EnumMember(Value = "JOINED")]
        JOINED,
        [EnumMember(Value = "CONNECTED")]
        CONNECTED,
        [EnumMember(Value = "DISCONNECTED")]
        DISCONNECTED,
        [EnumMember(Value = "DROPPED")]
        DROPPED,
        [EnumMember(Value = "REJECTED")]
        REJECTED,
        [EnumMember(Value = "KICKED")]
        KICKED,
        [EnumMember(Value = "LEFT")]
        LEFT,
        [EnumMember(Value = "TIMEOUT")]
        TIMEOUT,
        [EnumMember(Value = "TERMINATED")]
        TERMINATED,
        [EnumMember(Value = "CANCELLED")]
        CANCELLED
    }

    /// <summary>Request to update an existing game session.</summary>
    public class ApimodelsUpdateGameSessionRequest
    {
        /// <summary>Custom key-value attributes for the game session.</summary>
        [JsonProperty("attributes")]
        public Dictionary<string, object> Attributes { get; set; }
        /// <summary>Matchmaking backfill ticket ID to associate with the session.</summary>
        [JsonProperty("backfillTicketID")]
        public string BackfillTicketID { get; set; }
        /// <summary>Required client version to join the session.</summary>
        [JsonProperty("clientVersion")]
        public string ClientVersion { get; set; }
        /// <summary>DS deployment name used to provision a dedicated server.</summary>
        [JsonProperty("deployment")]
        public string Deployment { get; set; }
        /// <summary>List of fallback claim keys used if the preferred DS claim fails.</summary>
        [JsonProperty("fallbackClaimKeys")]
        public List<string>? FallbackClaimKeys { get; set; }
        /// <summary>Seconds before the service removes a disconnected player from the session.</summary>
        [JsonProperty("inactiveTimeout")]
        public int InactiveTimeout { get; set; }
        /// <summary>Seconds a player has to respond to an invitation before it expires.</summary>
        [JsonProperty("inviteTimeout")]
        public int InviteTimeout { get; set; }
        /// <summary>Controls who can join the session. Valid values: OPEN, INVITE_ONLY, CLOSED.</summary>
        [JsonProperty("joinability")]
        public ApimodelsUpdateGameSessionRequestJoinability Joinability { get; set; }
        /// <summary>Name of the matchmaking pool associated with this session.</summary>
        [JsonProperty("matchPool")]
        public string MatchPool { get; set; }
        /// <summary>Player count cap for the session.</summary>
        [JsonProperty("maxPlayers")]
        public int MaxPlayers { get; set; }
        /// <summary>Player count required before requesting a dedicated server.</summary>
        [JsonProperty("minPlayers")]
        public int MinPlayers { get; set; }
        [JsonProperty("password")]
        public string? Password { get; set; }
        /// <summary>List of preferred claim keys when requesting a dedicated server.</summary>
        [JsonProperty("preferredClaimKeys")]
        public List<string>? PreferredClaimKeys { get; set; }
        /// <summary>List of preferred regions for dedicated server deployment.</summary>
        [JsonProperty("requestedRegions")]
        public List<string> RequestedRegions { get; set; }
        /// <summary>Updated list of team configurations for the session.</summary>
        [JsonProperty("teams")]
        public List<ModelsTeam> Teams { get; set; }
        /// <summary>List of matchmaking ticket IDs associated with this session.</summary>
        [JsonProperty("ticketIDs")]
        public List<string> TicketIDs { get; set; }
        /// <summary>Whether the session ends when team membership constraints are no longer met. Defaults to false.</summary>
        [JsonProperty("tieTeamsSessionLifetime")]
        public bool? TieTeamsSessionLifetime { get; set; }
        /// <summary>Session type. Valid values: NONE, P2P, DS.</summary>
        [JsonProperty("type")]
        public ApimodelsUpdateGameSessionRequestType Type { get; set; }
        /// <summary>Current version of the session, used for optimistic concurrency control.</summary>
        [JsonProperty("version")]
        public int Version { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelsUpdateGameSessionRequestJoinability
    {
        [EnumMember(Value = "CLOSED")]
        CLOSED,
        [EnumMember(Value = "FRIENDS_OF_FRIENDS")]
        FRIENDSOFFRIENDS,
        [EnumMember(Value = "FRIENDS_OF_LEADER")]
        FRIENDSOFLEADER,
        [EnumMember(Value = "FRIENDS_OF_MEMBERS")]
        FRIENDSOFMEMBERS,
        [EnumMember(Value = "INVITE_ONLY")]
        INVITEONLY,
        [EnumMember(Value = "OPEN")]
        OPEN,
        [EnumMember(Value = "PASSWORD_PROTECTED")]
        PASSWORDPROTECTED
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelsUpdateGameSessionRequestType
    {
        [EnumMember(Value = "DS")]
        DS,
        [EnumMember(Value = "NONE")]
        NONE,
        [EnumMember(Value = "P2P")]
        P2P
    }

    /// <summary>Request to update an existing party session.</summary>
    public class ApimodelsUpdatePartyRequest
    {
        /// <summary>Custom key-value attributes for the party.</summary>
        [JsonProperty("attributes")]
        public Dictionary<string, object> Attributes { get; set; }
        /// <summary>Seconds before the service removes a disconnected member from the party.</summary>
        [JsonProperty("inactiveTimeout")]
        public int InactiveTimeout { get; set; }
        /// <summary>Seconds a player has to respond to an invitation before it expires.</summary>
        [JsonProperty("inviteTimeout")]
        public int InviteTimeout { get; set; }
        /// <summary>Controls who can join the party. Valid values: OPEN, INVITE_ONLY, CLOSED.</summary>
        [JsonProperty("joinability")]
        public ApimodelsUpdatePartyRequestJoinability Joinability { get; set; }
        /// <summary>Member count cap for the party.</summary>
        [JsonProperty("maxPlayers")]
        public int MaxPlayers { get; set; }
        /// <summary>Member count required for the party.</summary>
        [JsonProperty("minPlayers")]
        public int MinPlayers { get; set; }
        [JsonProperty("password")]
        public string? Password { get; set; }
        /// <summary>Party type. Valid values: NONE, P2P, DS.</summary>
        [JsonProperty("type")]
        public ApimodelsUpdatePartyRequestType Type { get; set; }
        /// <summary>Current version of the party, used for optimistic concurrency control.</summary>
        [JsonProperty("version")]
        public int Version { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelsUpdatePartyRequestJoinability
    {
        [EnumMember(Value = "CLOSED")]
        CLOSED,
        [EnumMember(Value = "FRIENDS_OF_FRIENDS")]
        FRIENDSOFFRIENDS,
        [EnumMember(Value = "FRIENDS_OF_LEADER")]
        FRIENDSOFLEADER,
        [EnumMember(Value = "FRIENDS_OF_MEMBERS")]
        FRIENDSOFMEMBERS,
        [EnumMember(Value = "INVITE_ONLY")]
        INVITEONLY,
        [EnumMember(Value = "OPEN")]
        OPEN,
        [EnumMember(Value = "PASSWORD_PROTECTED")]
        PASSWORDPROTECTED
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelsUpdatePartyRequestType
    {
        [EnumMember(Value = "DS")]
        DS,
        [EnumMember(Value = "NONE")]
        NONE,
        [EnumMember(Value = "P2P")]
        P2P
    }

    public class ApimodelsUpdatePasswordRequest
    {
        [JsonProperty("newPassword")]
        public string NewPassword { get; set; }
    }

    /// <summary>Session member details including status and platform information.</summary>
    public class ApimodelsUserResponse
    {
        /// <summary>AccelByte user ID of the session member.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Platform identifier for the member's gaming platform.</summary>
        [JsonProperty("platformID")]
        public string PlatformID { get; set; }
        /// <summary>Platform-specific user ID for the member.</summary>
        [JsonProperty("platformUserID")]
        public string PlatformUserID { get; set; }
        /// <summary>The member's status before their last websocket disconnect. Valid values: INVITED,JOINED,CONNECTED,DISCONNECTED,DROPPED,REJECTED,KICKED,LEFT,TIMEOUT,TERMINATED,CANCELLED.</summary>
        [JsonProperty("previousStatus")]
        public ApimodelsUserResponsePreviousStatus? PreviousStatus { get; set; }
        /// <summary>Member's session status (backward-compatible). Valid values: INVITED,JOINED,CONNECTED,DISCONNECTED,DROPPED,REJECTED,KICKED,LEFT,TIMEOUT,TERMINATED,CANCELLED.</summary>
        [JsonProperty("status")]
        public ApimodelsUserResponseStatus Status { get; set; }
        /// <summary>Member's current session status. Valid values: INVITED,JOINED,CONNECTED,DISCONNECTED,DROPPED,REJECTED,KICKED,LEFT,TIMEOUT,TERMINATED,CANCELLED.</summary>
        [JsonProperty("statusV2")]
        public ApimodelsUserResponseStatusV2 StatusV2 { get; set; }
        /// <summary>Timestamp when the member's status was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelsUserResponsePreviousStatus
    {
        [EnumMember(Value = "INVITED")]
        INVITED,
        [EnumMember(Value = "JOINED")]
        JOINED,
        [EnumMember(Value = "CONNECTED")]
        CONNECTED,
        [EnumMember(Value = "DISCONNECTED")]
        DISCONNECTED,
        [EnumMember(Value = "DROPPED")]
        DROPPED,
        [EnumMember(Value = "REJECTED")]
        REJECTED,
        [EnumMember(Value = "KICKED")]
        KICKED,
        [EnumMember(Value = "LEFT")]
        LEFT,
        [EnumMember(Value = "TIMEOUT")]
        TIMEOUT,
        [EnumMember(Value = "TERMINATED")]
        TERMINATED,
        [EnumMember(Value = "CANCELLED")]
        CANCELLED
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelsUserResponseStatus
    {
        [EnumMember(Value = "CONNECTED")]
        CONNECTED,
        [EnumMember(Value = "INVITED")]
        INVITED,
        [EnumMember(Value = "JOINED")]
        JOINED,
        [EnumMember(Value = "KICKED")]
        KICKED,
        [EnumMember(Value = "LEFT")]
        LEFT,
        [EnumMember(Value = "REJECTED")]
        REJECTED
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelsUserResponseStatusV2
    {
        [EnumMember(Value = "CANCELLED")]
        CANCELLED,
        [EnumMember(Value = "CONNECTED")]
        CONNECTED,
        [EnumMember(Value = "DISCONNECTED")]
        DISCONNECTED,
        [EnumMember(Value = "DROPPED")]
        DROPPED,
        [EnumMember(Value = "INVITED")]
        INVITED,
        [EnumMember(Value = "JOINED")]
        JOINED,
        [EnumMember(Value = "KICKED")]
        KICKED,
        [EnumMember(Value = "LEFT")]
        LEFT,
        [EnumMember(Value = "REJECTED")]
        REJECTED,
        [EnumMember(Value = "TERMINATED")]
        TERMINATED,
        [EnumMember(Value = "TIMEOUT")]
        TIMEOUT
    }

    /// <summary>Xbox Live business partner certificate details for native session synchronization.</summary>
    public class ApimodelsXblCertificateResponseBody
    {
        /// <summary>Base64-encoded bytes of the Xbox Live business partner certificate file.</summary>
        [JsonProperty("businessPartnerCertFileBytes")]
        public string BusinessPartnerCertFileBytes { get; set; }
        /// <summary>File name of the Xbox Live business partner certificate.</summary>
        [JsonProperty("businessPartnerCertFileName")]
        public string BusinessPartnerCertFileName { get; set; }
        /// <summary>AccelByte user ID of the administrator who uploaded the certificate.</summary>
        [JsonProperty("createdBy")]
        public string CreatedBy { get; set; }
        /// <summary>Game namespace for this certificate.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Timestamp when the certificate was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    /// <summary>Logging configuration for the session service.</summary>
    public class LogconfigConfiguration
    {
        /// <summary>Log verbosity level. Valid values: debug, info, warn, error, fatal, panic.</summary>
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

    /// <summary>Native platform session record for cross-platform session synchronization.</summary>
    public class ModelNativeSession
    {
        /// <summary>Timestamp of native session creation. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("CreatedAt")]
        public string CreatedAt { get; set; }
        /// <summary>Timestamp of native session deletion, or empty if still active. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("DeletedAt")]
        public string DeletedAt { get; set; }
        /// <summary>Push notification context ID for this native session.</summary>
        [JsonProperty("PushContextID")]
        public string PushContextID { get; set; }
        /// <summary>Unique identifier of the native session.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>List of members in the native platform session.</summary>
        [JsonProperty("members")]
        public List<ModelNativeSessionMember> Members { get; set; }
        /// <summary>Game namespace the native session belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Map of platform identifiers to their native session data.</summary>
        [JsonProperty("nativeSessionPlatforms")]
        public Dictionary<string, string> NativeSessionPlatforms { get; set; }
        /// <summary>Whether the native session persists after all members leave. Defaults to false.</summary>
        [JsonProperty("persistent")]
        public bool Persistent { get; set; }
    }

    /// <summary>Native platform session member information.</summary>
    public class ModelNativeSessionMember
    {
        /// <summary>Platform identifier for the member's gaming platform.</summary>
        [JsonProperty("platformID")]
        public string PlatformID { get; set; }
        /// <summary>Platform-specific user ID for the member.</summary>
        [JsonProperty("platformUserID")]
        public string PlatformUserID { get; set; }
        /// <summary>AccelByte user ID of the session member.</summary>
        [JsonProperty("userID")]
        public string UserID { get; set; }
    }

    /// <summary>Configuration for asynchronous dedicated server request processing.</summary>
    public class ModelsAsyncProcessDSRequest
    {
        /// <summary>Whether the service processes DS requests asynchronously. Defaults to false.</summary>
        [JsonProperty("async")]
        public bool? Async { get; set; }
        /// <summary>Timeout in seconds for asynchronous DS request processing.</summary>
        [JsonProperty("timeout")]
        public long? Timeout { get; set; }
    }

    /// <summary>Configuration for the Extend (custom gRPC) session integration.</summary>
    public class ModelsExtendConfiguration
    {
        /// <summary>Name of the Extend application handling session events.</summary>
        [JsonProperty("appName")]
        public string? AppName { get; set; }
        /// <summary>Custom gRPC URL for the Extend application.</summary>
        [JsonProperty("customURL")]
        public string? CustomURL { get; set; }
        /// <summary>Bitmask indicating which session lifecycle events the service forwards to the Extend application.</summary>
        [JsonProperty("functionFlag")]
        public int? FunctionFlag { get; set; }
    }

    /// <summary>Dedicated game server details including network information and status.</summary>
    public class ModelsGameServer
    {
        /// <summary>List of alternate IP addresses for the dedicated server.</summary>
        [JsonProperty("alternate_ips")]
        public List<string>? AlternateIps { get; set; }
        /// <summary>List of AMS protocol configurations for this server.</summary>
        [JsonProperty("ams_protocol")]
        public List<ModelsPortConfigurationAMS>? AmsProtocol { get; set; }
        /// <summary>Custom attribute string for the dedicated server.</summary>
        [JsonProperty("custom_attribute")]
        public string CustomAttribute { get; set; }
        /// <summary>DS deployment name associated with this server.</summary>
        [JsonProperty("deployment")]
        public string? Deployment { get; set; }
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Extend region hosting the dedicated server.</summary>
        [JsonProperty("extend_region")]
        public string? ExtendRegion { get; set; }
        /// <summary>Game version running on the dedicated server.</summary>
        [JsonProperty("game_version")]
        public string? GameVersion { get; set; }
        /// <summary>Container image version used for the dedicated server.</summary>
        [JsonProperty("image_version")]
        public string? ImageVersion { get; set; }
        /// <summary>IP address of the dedicated server.</summary>
        [JsonProperty("ip")]
        public string? Ip { get; set; }
        /// <summary>Whether the game version is overriding the deployment default. Defaults to false.</summary>
        [JsonProperty("is_override_game_version")]
        public bool IsOverrideGameVersion { get; set; }
        /// <summary>Timestamp when the server record was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("last_update")]
        public string LastUpdate { get; set; }
        /// <summary>Game namespace the dedicated server belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Kubernetes pod name of the dedicated server container.</summary>
        [JsonProperty("pod_name")]
        public string? PodName { get; set; }
        /// <summary>Primary port number on which the dedicated server is listening.</summary>
        [JsonProperty("port")]
        public int? Port { get; set; }
        /// <summary>Map of named ports available on the dedicated server.</summary>
        [JsonProperty("ports")]
        public Dictionary<string, long>? Ports { get; set; }
        /// <summary>Network protocol used by the dedicated server.</summary>
        [JsonProperty("protocol")]
        public string? Protocol { get; set; }
        /// <summary>DS provider hosting this server. Valid values: DSMC, AMS, custom.</summary>
        [JsonProperty("provider")]
        public string? Provider { get; set; }
        /// <summary>Region where the dedicated server runs.</summary>
        [JsonProperty("region")]
        public string Region { get; set; }
        /// <summary>Unique identifier of the game session this server serves.</summary>
        [JsonProperty("session_id")]
        public string SessionId { get; set; }
        /// <summary>DS source identifier.</summary>
        [JsonProperty("source")]
        public string Source { get; set; }
        /// <summary>Current status of the dedicated server. Valid values: READY, BUSY, UNREACHABLE, ACTIVE.</summary>
        [JsonProperty("status")]
        public ModelsGameServerStatus Status { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsGameServerStatus
    {
        [EnumMember(Value = "READY")]
        READY,
        [EnumMember(Value = "BUSY")]
        BUSY,
        [EnumMember(Value = "UNREACHABLE")]
        UNREACHABLE,
        [EnumMember(Value = "ACTIVE")]
        ACTIVE
    }

    /// <summary>Active session tracking record for a member.</summary>
    public class ModelsMemberActiveSession
    {
        /// <summary>Timestamp of record creation. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("CreatedAt")]
        public string CreatedAt { get; set; }
        /// <summary>Unique identifier of this active session record.</summary>
        [JsonProperty("ID")]
        public string ID { get; set; }
        /// <summary>AccelByte user ID of the member.</summary>
        [JsonProperty("MemberID")]
        public string MemberID { get; set; }
        /// <summary>Game namespace this record belongs to.</summary>
        [JsonProperty("Namespace")]
        public string Namespace { get; set; }
        /// <summary>List of session IDs the member is currently active in.</summary>
        [JsonProperty("SessionIDs")]
        public List<string> SessionIDs { get; set; }
        /// <summary>Name of the session configuration template used.</summary>
        [JsonProperty("SessionTemplate")]
        public string SessionTemplate { get; set; }
        /// <summary>Total number of active sessions for this member.</summary>
        [JsonProperty("Total")]
        public int Total { get; set; }
        /// <summary>Timestamp when the record was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("UpdatedAt")]
        public string UpdatedAt { get; set; }
    }

    /// <summary>Native platform session synchronization settings for a session configuration.</summary>
    public class ModelsNativeSessionSetting
    {
        /// <summary>List of PlayStation system UI menu items to disable for this session.</summary>
        [JsonProperty("PSNDisableSystemUIMenu")]
        public List<ModelsNativeSessionSettingPSNDisableSystemUIMenu>? PSNDisableSystemUIMenu { get; set; }
        /// <summary>PlayStation Network service label identifying the multiplayer service.</summary>
        [JsonProperty("PSNServiceLabel")]
        public int PSNServiceLabel { get; set; }
        /// <summary>List of PlayStation platforms that support this session type.</summary>
        [JsonProperty("PSNSupportedPlatforms")]
        public List<string>? PSNSupportedPlatforms { get; set; }
        /// <summary>Title displayed for this session in native platform interfaces.</summary>
        [JsonProperty("SessionTitle")]
        public string SessionTitle { get; set; }
        /// <summary>Whether the service synchronizes the session with native platform systems. Defaults to false.</summary>
        [JsonProperty("ShouldSync")]
        public bool? ShouldSync { get; set; }
        /// <summary>Whether cross-platform play applies to Xbox sessions. Defaults to false.</summary>
        [JsonProperty("XboxAllowCrossPlatform")]
        public bool XboxAllowCrossPlatform { get; set; }
        /// <summary>Xbox Live sandbox identifier for this session.</summary>
        [JsonProperty("XboxSandboxID")]
        public string XboxSandboxID { get; set; }
        /// <summary>Xbox Live service configuration ID for multiplayer sessions.</summary>
        [JsonProperty("XboxServiceConfigID")]
        public string XboxServiceConfigID { get; set; }
        /// <summary>Name of the Xbox Live session template used for this session.</summary>
        [JsonProperty("XboxSessionTemplateName")]
        public string XboxSessionTemplateName { get; set; }
        /// <summary>Xbox Live title ID for this game.</summary>
        [JsonProperty("XboxTitleID")]
        public string XboxTitleID { get; set; }
        /// <summary>Platforms to sync native sessions to. Allowed values: PSN, XBOX, STEAM. Empty means all platforms are active.</summary>
        [JsonProperty("activePlatforms")]
        public List<string>? ActivePlatforms { get; set; }
        /// <summary>Map of locale codes to localized session names for native platform display.</summary>
        [JsonProperty("localizedSessionName")]
        public Dictionary<string, object>? LocalizedSessionName { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsNativeSessionSettingPSNDisableSystemUIMenu
    {
        [EnumMember(Value = "KICK")]
        KICK,
        [EnumMember(Value = "PROMOTE_TO_LEADER")]
        PROMOTETOLEADER,
        [EnumMember(Value = "UPDATE_INVITABLE_USER_TYPE")]
        UPDATEINVITABLEUSERTYPE,
        [EnumMember(Value = "UPDATE_JOINABLE_USER_TYPE")]
        UPDATEJOINABLEUSERTYPE
    }

    /// <summary>Party membership record associating a party with its member user IDs.</summary>
    public class ModelsPartyMembers
    {
        /// <summary>Unique identifier of the party.</summary>
        [JsonProperty("partyID")]
        public string? PartyID { get; set; }
        /// <summary>List of AccelByte user IDs belonging to the party.</summary>
        [JsonProperty("userIDs")]
        public List<string>? UserIDs { get; set; }
    }

    /// <summary>Platform credentials for native session synchronization.</summary>
    public class ModelsPlatformCredentials
    {
        [JsonProperty("psn")]
        public ModelsPSNAppServerCredentials Psn { get; set; }
        /// <summary>Timestamp when the platform credentials were last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        [JsonProperty("xbox")]
        public ModelsXBLCertificateCredential? Xbox { get; set; }
    }

    /// <summary>Port configuration for a dedicated server managed by AMS.</summary>
    public class ModelsPortConfigurationAMS
    {
        /// <summary>Name of the port configuration entry.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Network protocol for this port.</summary>
        [JsonProperty("protocol")]
        public string Protocol { get; set; }
    }

    /// <summary>PlayStation Network app server credentials for native session synchronization.</summary>
    public class ModelsPSNAppServerCredentials
    {
        /// <summary>PlayStation Network client ID for server-to-server authentication.</summary>
        [JsonProperty("clientId")]
        public string ClientId { get; set; }
        /// <summary>PlayStation Network client secret for server-to-server authentication.</summary>
        [JsonProperty("clientSecret")]
        public string ClientSecret { get; set; }
        /// <summary>Timestamp of credential storage. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>AccelByte user ID of the administrator who stored the credentials.</summary>
        [JsonProperty("createdBy")]
        public string CreatedBy { get; set; }
        /// <summary>OAuth scope required for PlayStation Network session access.</summary>
        [JsonProperty("scope")]
        public string Scope { get; set; }
        /// <summary>Timestamp when the credentials were last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    /// <summary>Response containing a list of recently encountered players.</summary>
    public class ModelsRecentPlayerQueryResponse
    {
        /// <summary>List of recent player entries.</summary>
        [JsonProperty("data")]
        public List<ModelsUserInfoResponse> Data { get; set; }
    }

    /// <summary>Request to reconcile the active session count for a user.</summary>
    public class ModelsRequestReconcileMaxActiveSession
    {
        /// <summary>AccelByte user ID to reconcile active session limits for.</summary>
        [JsonProperty("userID")]
        public string UserID { get; set; }
    }

    /// <summary>Team configuration within a game session.</summary>
    public class ModelsTeam
    {
        /// <summary>List of party IDs assigned to this team.</summary>
        [JsonProperty("parties")]
        public List<ModelsPartyMembers>? Parties { get; set; }
        /// <summary>Unique identifier of the team.</summary>
        [JsonProperty("teamID")]
        public string? TeamID { get; set; }
        /// <summary>List of AccelByte user IDs on this team.</summary>
        [JsonProperty("userIDs")]
        public List<string>? UserIDs { get; set; }
    }

    /// <summary>Player session activity information including recent play history.</summary>
    public class ModelsUserInfoResponse
    {
        /// <summary>Timestamp when the player last participated in a session. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("lastPlayedTime")]
        public string? LastPlayedTime { get; set; }
        /// <summary>Name of the matchmaking pool last used by the player.</summary>
        [JsonProperty("matchPool")]
        public string? MatchPool { get; set; }
        /// <summary>Game namespace for the player's activity.</summary>
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        /// <summary>Name of the platform the player is playing on.</summary>
        [JsonProperty("platformName")]
        public string? PlatformName { get; set; }
        /// <summary>Name of the session configuration template last used.</summary>
        [JsonProperty("sessionTemplate")]
        public string? SessionTemplate { get; set; }
        /// <summary>AccelByte user ID of the player.</summary>
        [JsonProperty("userID")]
        public string? UserID { get; set; }
    }

    /// <summary>The user's active gaming platform and corresponding platform identity.</summary>
    public class ModelsUserPlatformInfo
    {
        /// <summary>Name of the platform.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>AccelByte user ID of the user.</summary>
        [JsonProperty("userID")]
        public string UserID { get; set; }
    }

    /// <summary>Xbox Live business partner certificate credential record.</summary>
    public class ModelsXBLCertificateCredential
    {
        /// <summary>Base64-encoded bytes of the Xbox Live business partner certificate file.</summary>
        [JsonProperty("businessPartnerCertFileBytes")]
        public string BusinessPartnerCertFileBytes { get; set; }
        /// <summary>File name of the Xbox Live business partner certificate.</summary>
        [JsonProperty("businessPartnerCertFileName")]
        public string BusinessPartnerCertFileName { get; set; }
        /// <summary>Timestamp of certificate upload. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>AccelByte user ID of the administrator who uploaded the certificate.</summary>
        [JsonProperty("createdBy")]
        public string CreatedBy { get; set; }
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Game namespace for this certificate.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Timestamp when the certificate was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    /// <summary>Standard error response returned by the session service.</summary>
    public class ResponseError
    {
        /// <summary>Extra error context attributes.</summary>
        [JsonProperty("attributes")]
        public Dictionary<string, string> Attributes { get; set; }
        /// <summary>AccelByte error code identifying the specific error condition.</summary>
        [JsonProperty("errorCode")]
        public int ErrorCode { get; set; }
        /// <summary>Human-readable description of the error.</summary>
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
        /// <summary>Short error message.</summary>
        [JsonProperty("message")]
        public string Message { get; set; }
        /// <summary>Error name or category.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
    }

}