// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace AccelByte.SDK.Services.Challenge.Models
{
    public class ApiPartialClaimErrorBody
    {
        /// <summary>Key-value attributes providing context about the error.</summary>
        [JsonProperty("attributes")]
        public Dictionary<string, string> Attributes { get; set; }
        /// <summary>Numeric error code identifying the error.</summary>
        [JsonProperty("errorCode")]
        public int ErrorCode { get; set; }
        /// <summary>Human-readable message describing the error.</summary>
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
        /// <summary>Rewards not granted, each with a stable reason code.</summary>
        [JsonProperty("failed")]
        public List<ModelFailedClaimReward> Failed { get; set; }
        /// <summary>Rewards granted by this call.</summary>
        [JsonProperty("granted")]
        public List<ModelUserReward> Granted { get; set; }
        /// <summary>Detailed error message providing further context.</summary>
        [JsonProperty("message")]
        public string Message { get; set; }
        /// <summary>Short name or code for the error type.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
    }

    /// <summary>Error response returned by IAM authentication and authorization operations.</summary>
    public class IamErrorResponse
    {
        /// <summary>Numeric error code identifying the error.</summary>
        [JsonProperty("errorCode")]
        public int ErrorCode { get; set; }
        /// <summary>Human-readable message describing the error.</summary>
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
        [JsonProperty("requiredPermission")]
        public IamPermission? RequiredPermission { get; set; }
    }

    /// <summary>IAM permission definition specifying a resource and the permitted action.</summary>
    public class IamPermission
    {
        /// <summary>Bitmask value representing the permitted action on the resource.</summary>
        [JsonProperty("action")]
        public int Action { get; set; }
        /// <summary>Resource identifier the permission applies to.</summary>
        [JsonProperty("resource")]
        public string Resource { get; set; }
    }

    /// <summary>Reference linking an ecommerce item to a specific challenge goal.</summary>
    public class ModelChallengeReference
    {
        /// <summary>Unique code identifying the challenge.</summary>
        [JsonProperty("challengeCode")]
        public string ChallengeCode { get; set; }
        /// <summary>Unique code identifying the goal within the challenge.</summary>
        [JsonProperty("goalCode")]
        public string GoalCode { get; set; }
    }

    /// <summary>Challenge configuration and metadata returned from challenge operations.</summary>
    public class ModelChallengeResponse
    {
        /// <summary>Number of goals active per rotation period. Used when the challenge uses the RANDOMIZED assignment rule.</summary>
        [JsonProperty("activeGoalsPerRotation")]
        public int ActiveGoalsPerRotation { get; set; }
        /// <summary>Rule controlling goal distribution among users. Valid values: FIXED, RANDOMIZED, UNSCHEDULED, CUSTOM.</summary>
        [JsonProperty("assignmentRule")]
        public ModelChallengeResponseAssignmentRule AssignmentRule { get; set; }
        /// <summary>Whether the rewards of a completed goal are granted without a claim call.</summary>
        [JsonProperty("autoClaim")]
        public bool AutoClaim { get; set; }
        /// <summary>When autoClaim was last turned on. Format: ISO 8601 (RFC 3339). Absent when never on.</summary>
        [JsonProperty("autoClaimEnabledAt")]
        public string? AutoClaimEnabledAt { get; set; }
        /// <summary>Unique code identifying the challenge. Uses only lowercase letters, numbers, and hyphens, starting and ending with a letter.</summary>
        [JsonProperty("code")]
        public string Code { get; set; }
        /// <summary>Challenge creation timestamp. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Optional text description of the challenge.</summary>
        [JsonProperty("description")]
        public string Description { get; set; }
        /// <summary>Number of rotation periods after which the challenge retires. Omit to use endDate or create a challenge that never ends.</summary>
        [JsonProperty("endAfter")]
        public int? EndAfter { get; set; }
        /// <summary>Timestamp when the challenge ends. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("endDate")]
        public string? EndDate { get; set; }
        /// <summary>Controls which goals are visible to users. SHOWALL shows all goals; PERIODONLY shows only active goals in the current rotation.</summary>
        [JsonProperty("goalsVisibility")]
        public ModelChallengeResponseGoalsVisibility GoalsVisibility { get; set; }
        /// <summary>How long a recoverable streak break is held. Valid values: endOfDay, endOfCycle. Present only for the streak model.</summary>
        [JsonProperty("holdWindow")]
        public ModelChallengeResponseHoldWindow? HoldWindow { get; set; }
        /// <summary>How progress through the cycles is counted. Valid values: fixedCalendar, cumulative, streak.</summary>
        [JsonProperty("model")]
        public ModelChallengeResponseModel Model { get; set; }
        /// <summary>Display name of the challenge.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>What happens after the last step of a track. Valid values: stop, restart.</summary>
        [JsonProperty("onTrackEnd")]
        public ModelChallengeResponseOnTrackEnd OnTrackEnd { get; set; }
        /// <summary>Whether goals randomize to a new period each rotation. When false, each goal stays in the same period.</summary>
        [JsonProperty("randomizedPerRotation")]
        public bool RandomizedPerRotation { get; set; }
        /// <summary>Missed-cycle recovery config in force. Absent when the challenge has none.</summary>
        [JsonProperty("recovery")]
        public ModelRecoveryConfig? Recovery { get; set; }
        /// <summary>Number of periods after which the challenge goals repeat.</summary>
        [JsonProperty("repeatAfter")]
        public int? RepeatAfter { get; set; }
        [JsonProperty("resetConfig")]
        public ModelResetConfig ResetConfig { get; set; }
        /// <summary>Duration of each goal rotation period. Valid values: DAILY, WEEKLY, MONTHLY, NONE.</summary>
        [JsonProperty("rotation")]
        public ModelChallengeResponseRotation Rotation { get; set; }
        /// <summary>Timestamp when the challenge starts. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("startDate")]
        public string StartDate { get; set; }
        /// <summary>How a player's days are counted. Valid values: calendar, player.</summary>
        [JsonProperty("startMode")]
        public ModelChallengeResponseStartMode StartMode { get; set; }
        /// <summary>Current status of the challenge. Valid values: INIT, TIED, RETIRED.</summary>
        [JsonProperty("status")]
        public ModelChallengeResponseStatus Status { get; set; }
        /// <summary>Labels attached to the challenge for filtering and categorisation.</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        [JsonProperty("templateSlots")]
        public List<ModelChallengeSlotResponse>? TemplateSlots { get; set; }
        /// <summary>Timestamp when the challenge was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelChallengeResponseAssignmentRule
    {
        [EnumMember(Value = "CUSTOM")]
        CUSTOM,
        [EnumMember(Value = "FIXED")]
        FIXED,
        [EnumMember(Value = "RANDOMIZED")]
        RANDOMIZED,
        [EnumMember(Value = "UNSCHEDULED")]
        UNSCHEDULED
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelChallengeResponseGoalsVisibility
    {
        [EnumMember(Value = "PERIODONLY")]
        PERIODONLY,
        [EnumMember(Value = "SHOWALL")]
        SHOWALL
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelChallengeResponseHoldWindow
    {
        [EnumMember(Value = "endOfCycle")]
        EndOfCycle,
        [EnumMember(Value = "endOfDay")]
        EndOfDay
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelChallengeResponseModel
    {
        [EnumMember(Value = "cumulative")]
        Cumulative,
        [EnumMember(Value = "fixedCalendar")]
        FixedCalendar,
        [EnumMember(Value = "streak")]
        Streak
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelChallengeResponseOnTrackEnd
    {
        [EnumMember(Value = "restart")]
        Restart,
        [EnumMember(Value = "stop")]
        Stop
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelChallengeResponseRotation
    {
        [EnumMember(Value = "DAILY")]
        DAILY,
        [EnumMember(Value = "MONTHLY")]
        MONTHLY,
        [EnumMember(Value = "NONE")]
        NONE,
        [EnumMember(Value = "WEEKLY")]
        WEEKLY
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelChallengeResponseStartMode
    {
        [EnumMember(Value = "calendar")]
        Calendar,
        [EnumMember(Value = "player")]
        Player
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelChallengeResponseStatus
    {
        [EnumMember(Value = "INIT")]
        INIT,
        [EnumMember(Value = "RETIRED")]
        RETIRED,
        [EnumMember(Value = "TIED")]
        TIED
    }

    public class ModelChallengeSlotResponse
    {
        [JsonProperty("goals")]
        public List<string> Goals { get; set; }
    }

    /// <summary>A reward that is available for a user to claim upon completing a goal.</summary>
    public class ModelClaimableUserReward
    {
        /// <summary>Unique identifier for the goal progression record associated with this reward.</summary>
        [JsonProperty("goalProgressionId")]
        public string GoalProgressionId { get; set; }
        /// <summary>Unique identifier for the claimable reward.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Identifier of the ecommerce item granted as the reward.</summary>
        [JsonProperty("itemId")]
        public string ItemId { get; set; }
        /// <summary>Display name of the reward item.</summary>
        [JsonProperty("itemName")]
        public string ItemName { get; set; }
        /// <summary>Quantity of the reward item granted.</summary>
        [JsonProperty("qty")]
        public float Qty { get; set; }
        /// <summary>Current claim status of the reward. Valid values: CLAIMED, UNCLAIMED.</summary>
        [JsonProperty("status")]
        public ModelClaimableUserRewardStatus Status { get; set; }
        /// <summary>Reward item type. Valid values: STATISTIC, EXTENSION, ENTITLEMENT.</summary>
        [JsonProperty("type")]
        public ModelClaimableUserRewardType Type { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelClaimableUserRewardStatus
    {
        [EnumMember(Value = "CLAIMED")]
        CLAIMED,
        [EnumMember(Value = "GRANT_FAILED")]
        GRANTFAILED,
        [EnumMember(Value = "UNCLAIMED")]
        UNCLAIMED,
        [EnumMember(Value = "VOIDED")]
        VOIDED
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelClaimableUserRewardType
    {
        [EnumMember(Value = "ENTITLEMENT")]
        ENTITLEMENT,
        [EnumMember(Value = "STATISTIC")]
        STATISTIC
    }

    /// <summary>Request to claim a user's rewards for a specific goal code within a challenge.</summary>
    public class ModelClaimUserRewardsByGoalCodeRequest
    {
        /// <summary>Unique code identifying the goal whose rewards to claim.</summary>
        [JsonProperty("goalCode")]
        public string GoalCode { get; set; }
    }

    /// <summary>Request to claim specific rewards by their IDs for the current user.</summary>
    public class ModelClaimUserRewardsReq
    {
        /// <summary>Max 100 items</summary>
        [JsonProperty("rewardIDs")]
        public List<string> RewardIDs { get; set; }
    }

    /// <summary>Request to claim rewards for a specific user.</summary>
    public class ModelClaimUsersRewardsRequest
    {
        /// <summary>List of reward IDs to claim for the user.</summary>
        [JsonProperty("rewardIds")]
        public List<string> RewardIds { get; set; }
        /// <summary>Unique identifier for the user whose rewards to claim.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Result of a reward claim operation for a specific user.</summary>
    public class ModelClaimUsersRewardsResponse
    {
        [JsonProperty("errorDetail")]
        public ResponseError? ErrorDetail { get; set; }
        /// <summary>Rewards not granted, each with a stable reason code. Present only when some rewards were not granted.</summary>
        [JsonProperty("failed")]
        public List<ModelFailedClaimReward>? Failed { get; set; }
        /// <summary>Whether the reward claim succeeded for this user.</summary>
        [JsonProperty("isSuccess")]
        public bool IsSuccess { get; set; }
        /// <summary>Rewards claimed by this operation.</summary>
        [JsonProperty("rewards")]
        public List<ModelUserReward> Rewards { get; set; }
        /// <summary>Unique identifier for the user.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Configuration for creating a new challenge.</summary>
    public class ModelCreateChallengeRequest
    {
        /// <summary>Number of goals to activate per rotation. Used when the challenge uses the RANDOMIZED assignment rule.</summary>
        [JsonProperty("activeGoalsPerRotation")]
        public int? ActiveGoalsPerRotation { get; set; }
        /// <summary>Rule controlling goal distribution among users. Valid values: FIXED, RANDOMIZED, UNSCHEDULED, CUSTOM.</summary>
        [JsonProperty("assignmentRule")]
        public ModelCreateChallengeRequestAssignmentRule AssignmentRule { get; set; }
        /// <summary>Grant the rewards of a completed goal without a claim call. Default false.</summary>
        [JsonProperty("autoClaim")]
        public bool AutoClaim { get; set; }
        /// <summary>Challenge code using only lowercase letters, numbers, and hyphens, starting and ending with a letter.</summary>
        [JsonProperty("code")]
        public string Code { get; set; }
        /// <summary>Optional text description of the challenge.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Number of rotation periods after which the challenge retires. Omit to use endDate or create a challenge that never ends.</summary>
        [JsonProperty("endAfter")]
        public int? EndAfter { get; set; }
        /// <summary>Timestamp when the challenge ends. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("endDate")]
        public string? EndDate { get; set; }
        /// <summary>Controls which goals are visible to users. SHOWALL shows all goals; PERIODONLY shows only active goals in the current rotation.</summary>
        [JsonProperty("goalsVisibility")]
        public ModelCreateChallengeRequestGoalsVisibility GoalsVisibility { get; set; }
        /// <summary>How long a recoverable streak break is held before it becomes a new run (streak with recovery only): endOfDay (default, the end of the UTC day of the return activity) or endOfCycle (the end of the return cycle). Cannot change once the challenge is live.</summary>
        [JsonProperty("holdWindow")]
        public ModelCreateChallengeRequestHoldWindow? HoldWindow { get; set; }
        /// <summary>How progress through the cycles is counted. fixedCalendar (default); cumulative (the Nth reward for the Nth active cycle) or streak (one step per cycle in a row; a missed cycle starts a new run). cumulative and streak always start on the player's first cycle. Cannot change once the challenge is live.</summary>
        [JsonProperty("model")]
        public ModelCreateChallengeRequestModel? Model { get; set; }
        /// <summary>Display name of the challenge.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>What happens after the last step of a cumulative or streak track. stop (default) or restart. Cannot change once the challenge is live.</summary>
        [JsonProperty("onTrackEnd")]
        public ModelCreateChallengeRequestOnTrackEnd? OnTrackEnd { get; set; }
        /// <summary>Whether goals randomize to a new period each rotation. When false, each goal stays in the same period.</summary>
        [JsonProperty("randomizedPerRotation")]
        public bool? RandomizedPerRotation { get; set; }
        /// <summary>Missed-cycle recovery config (startMode player only). A change of a live challenge applies from the next reset.</summary>
        [JsonProperty("recovery")]
        public ModelRecoveryConfig? Recovery { get; set; }
        /// <summary>Number of periods after which the challenge goals repeat.</summary>
        [JsonProperty("repeatAfter")]
        public int? RepeatAfter { get; set; }
        [JsonProperty("resetConfig")]
        public ModelResetConfig? ResetConfig { get; set; }
        /// <summary>Duration of each goal rotation period. Valid values: DAILY, WEEKLY, MONTHLY, NONE.</summary>
        [JsonProperty("rotation")]
        public ModelCreateChallengeRequestRotation Rotation { get; set; }
        /// <summary>Timestamp when the challenge starts. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("startDate")]
        public string StartDate { get; set; }
        /// <summary>How a player's days are counted. calendar (default): every player follows the challenge calendar. player: each player's Day 1 is their own first day (DAILY, FIXED assignment with repeatAfter only; cannot change once the challenge is live).</summary>
        [JsonProperty("startMode")]
        public ModelCreateChallengeRequestStartMode? StartMode { get; set; }
        /// <summary>Labels attached to the challenge for filtering and categorisation.</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelCreateChallengeRequestAssignmentRule
    {
        [EnumMember(Value = "CUSTOM")]
        CUSTOM,
        [EnumMember(Value = "FIXED")]
        FIXED,
        [EnumMember(Value = "RANDOMIZED")]
        RANDOMIZED,
        [EnumMember(Value = "UNSCHEDULED")]
        UNSCHEDULED
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelCreateChallengeRequestGoalsVisibility
    {
        [EnumMember(Value = "PERIODONLY")]
        PERIODONLY,
        [EnumMember(Value = "SHOWALL")]
        SHOWALL
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelCreateChallengeRequestHoldWindow
    {
        [EnumMember(Value = "endOfCycle")]
        EndOfCycle,
        [EnumMember(Value = "endOfDay")]
        EndOfDay
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelCreateChallengeRequestModel
    {
        [EnumMember(Value = "cumulative")]
        Cumulative,
        [EnumMember(Value = "fixedCalendar")]
        FixedCalendar,
        [EnumMember(Value = "streak")]
        Streak
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelCreateChallengeRequestOnTrackEnd
    {
        [EnumMember(Value = "restart")]
        Restart,
        [EnumMember(Value = "stop")]
        Stop
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelCreateChallengeRequestRotation
    {
        [EnumMember(Value = "DAILY")]
        DAILY,
        [EnumMember(Value = "MONTHLY")]
        MONTHLY,
        [EnumMember(Value = "NONE")]
        NONE,
        [EnumMember(Value = "WEEKLY")]
        WEEKLY
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelCreateChallengeRequestStartMode
    {
        [EnumMember(Value = "calendar")]
        Calendar,
        [EnumMember(Value = "player")]
        Player
    }

    /// <summary>Configuration for creating a new goal within a challenge.</summary>
    public class ModelCreateGoalRequest
    {
        /// <summary>Unique code identifying the goal within the challenge.</summary>
        [JsonProperty("code")]
        public string Code { get; set; }
        /// <summary>Optional text description of the goal.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Whether the goal is active for player progression when assigned to a schedule period.</summary>
        [JsonProperty("isActive")]
        public bool IsActive { get; set; }
        /// <summary>Display name of the goal.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Groups of requirements players must meet to complete this goal. Groups combine using OR logic.</summary>
        [JsonProperty("requirementGroups")]
        public List<ModelRequirement>? RequirementGroups { get; set; }
        /// <summary>Rewards granted to players upon goal completion.</summary>
        [JsonProperty("rewards")]
        public List<ModelReward>? Rewards { get; set; }
        [JsonProperty("schedule")]
        public ModelGoalScheduleRequest? Schedule { get; set; }
        /// <summary>Labels attached to the goal for filtering and categorisation.</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
    }

    public class ModelCurrentRoundSlotResponse
    {
        [JsonProperty("endTime")]
        public string? EndTime { get; set; }
        [JsonProperty("goals")]
        public List<ModelGoalInSchedulesResponse> Goals { get; set; }
        [JsonProperty("index")]
        public int Index { get; set; }
        [JsonProperty("startTime")]
        public string StartTime { get; set; }
    }

    public class ModelCycleCost
    {
        /// <summary>Cost in minor units, 0 is free.</summary>
        [JsonProperty("cost")]
        public long Cost { get; set; }
        /// <summary>Cycle number in the loop, starting at 1.</summary>
        [JsonProperty("cycle")]
        public int Cycle { get; set; }
    }

    public class ModelCycleStateResponse
    {
        /// <summary>Cost of recovering a MISSED cycle, in minor units of the recovery currency (0 is free).</summary>
        [JsonProperty("cost")]
        public long? Cost { get; set; }
        /// <summary>Cycle number in the loop, starting at 1.</summary>
        [JsonProperty("cycle")]
        public int Cycle { get; set; }
        /// <summary>Start of the cycle. Format: ISO 8601 (RFC 3339). It is the cycleStart of a recovery request.</summary>
        [JsonProperty("cycleStart")]
        public string CycleStart { get; set; }
        /// <summary>State of the cycle. Valid values: UPCOMING, IN_PROGRESS, READY_TO_CLAIM, CLAIMED, MISSED, RECOVERING, EXPIRED.</summary>
        [JsonProperty("state")]
        public ModelCycleStateResponseState State { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelCycleStateResponseState
    {
        [EnumMember(Value = "CLAIMED")]
        CLAIMED,
        [EnumMember(Value = "EXPIRED")]
        EXPIRED,
        [EnumMember(Value = "IN_PROGRESS")]
        INPROGRESS,
        [EnumMember(Value = "MISSED")]
        MISSED,
        [EnumMember(Value = "READY_TO_CLAIM")]
        READYTOCLAIM,
        [EnumMember(Value = "RECOVERING")]
        RECOVERING,
        [EnumMember(Value = "UPCOMING")]
        UPCOMING
    }

    /// <summary>Request to trigger progression evaluation for a set of users.</summary>
    public class ModelEvaluatePlayerProgressionRequest
    {
        /// <summary>List of user IDs whose progressions to assess, limited to 10 users per request.</summary>
        [JsonProperty("userIds")]
        public List<string>? UserIds { get; set; }
    }

    public class ModelFailedClaimReward
    {
        /// <summary>Unique identifier for the reward that was not granted.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Stable reason code. Valid values: ITEM_NOT_FOUND, INVALID_ITEM, PLATFORM_ERROR, STATISTIC_ERROR, GRANT_IN_PROGRESS (another grant of this reward is running; retry later).</summary>
        [JsonProperty("reason")]
        public string Reason { get; set; }
    }

    public class ModelFailedGrant
    {
        /// <summary>True for a statistic grant that was sent and whose outcome is unknown: a regrant needs confirmAmbiguous.</summary>
        [JsonProperty("ambiguous")]
        public bool Ambiguous { get; set; }
        /// <summary>Number of grant attempts.</summary>
        [JsonProperty("attempts")]
        public int Attempts { get; set; }
        /// <summary>Challenge of the reward.</summary>
        [JsonProperty("challengeCode")]
        public string ChallengeCode { get; set; }
        /// <summary>Stable reason code of the last failure: ITEM_NOT_FOUND, INVALID_ITEM, PLATFORM_ERROR, STATISTIC_ERROR.</summary>
        [JsonProperty("failureReason")]
        public string? FailureReason { get; set; }
        /// <summary>Goal of the reward.</summary>
        [JsonProperty("goalCode")]
        public string GoalCode { get; set; }
        /// <summary>Unique identifier of the reward.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Item SKU (entitlement) or stat code (statistic).</summary>
        [JsonProperty("itemId")]
        public string ItemId { get; set; }
        /// <summary>Last error text with URLs and credentials removed, size capped. Admin view only.</summary>
        [JsonProperty("lastError")]
        public string? LastError { get; set; }
        /// <summary>Next automatic retry (RFC 3339). Null for a permanent failure.</summary>
        [JsonProperty("nextRetryAt")]
        public string NextRetryAt { get; set; }
        /// <summary>Quantity of the reward item.</summary>
        [JsonProperty("qty")]
        public float Qty { get; set; }
        /// <summary>Always GRANT_FAILED in this list.</summary>
        [JsonProperty("status")]
        public string Status { get; set; }
        /// <summary>Reward item type. Valid values: STATISTIC, ENTITLEMENT.</summary>
        [JsonProperty("type")]
        public string Type { get; set; }
        /// <summary>User the reward belongs to.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    public class ModelFixStreakReq
    {
        /// <summary>First step to complete with grantRewards (default: the step above the current one). With step equal to the current step it re-runs the grant of an earlier fix (for example one that failed partway) without changing the streak.</summary>
        [JsonProperty("grantFromStep")]
        public int? GrantFromStep { get; set; }
        /// <summary>Complete the goals of the steps above the current step up to the new step and grant their rewards. A step paid before is never paid again. Default false: only the counter changes.</summary>
        [JsonProperty("grantRewards")]
        public bool GrantRewards { get; set; }
        /// <summary>Start of the cycle of the latest step after the fix. Format: ISO 8601 (RFC 3339), in UTC. Optional: defaults to the previous cycle (the current cycle when the player already has a step in it). It cannot be in the future, before the player's start, or before the current lastStepCycle.</summary>
        [JsonProperty("lastStepCycle")]
        public string? LastStepCycle { get; set; }
        /// <summary>Why the streak is fixed, for the audit log. Required, at most 500 characters, no control characters.</summary>
        [JsonProperty("reason")]
        public string Reason { get; set; }
        /// <summary>Steps of the current run after the fix (the streak), 1 to the number of goals; it must differ from the current step.</summary>
        [JsonProperty("step")]
        public int Step { get; set; }
    }

    public class ModelFixStreakResponse
    {
        /// <summary>The player's state after the fix.</summary>
        [JsonProperty("after")]
        public ModelStreakState After { get; set; }
        /// <summary>The player's state before the fix.</summary>
        [JsonProperty("before")]
        public ModelStreakState Before { get; set; }
        /// <summary>Rewards granted by the fix (grantRewards).</summary>
        [JsonProperty("grantedRewardIds")]
        public List<string> GrantedRewardIds { get; set; }
        /// <summary>Rewards of the granted steps that are still owed (their grant failed, or another grant of them was still running; the grant worker, a claim or the admin regrant finishes them).</summary>
        [JsonProperty("notGrantedRewardIds")]
        public List<string> NotGrantedRewardIds { get; set; }
    }

    /// <summary>Paginated list of goals for a challenge.</summary>
    public class ModelGetGoalsResponse
    {
        /// <summary>Goals on the current page.</summary>
        [JsonProperty("data")]
        public List<ModelGoalResponse> Data { get; set; }
        [JsonProperty("meta")]
        public ModelChallengeResponse Meta { get; set; }
        [JsonProperty("paging")]
        public ModelPagination Paging { get; set; }
    }

    public class ModelGetSlotsResponse
    {
        [JsonProperty("currentRound")]
        public List<ModelCurrentRoundSlotResponse> CurrentRound { get; set; }
        [JsonProperty("templateSlots")]
        public List<ModelTemplateSlotResponse>? TemplateSlots { get; set; }
    }

    /// <summary>Goal details as included in a schedule response.</summary>
    public class ModelGoalInSchedulesResponse
    {
        /// <summary>Unique code identifying the challenge this goal belongs to.</summary>
        [JsonProperty("challengeCode")]
        public string ChallengeCode { get; set; }
        /// <summary>Unique code identifying the goal.</summary>
        [JsonProperty("code")]
        public string Code { get; set; }
        /// <summary>Goal creation timestamp. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Optional text description of the goal.</summary>
        [JsonProperty("description")]
        public string Description { get; set; }
        /// <summary>Whether the goal is currently active for player progression.</summary>
        [JsonProperty("isActive")]
        public bool IsActive { get; set; }
        /// <summary>Display name of the goal.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Namespace the goal belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Groups of requirements players must meet to complete this goal.</summary>
        [JsonProperty("requirementGroups")]
        public List<ModelRequirement> RequirementGroups { get; set; }
        /// <summary>Rewards granted upon goal completion.</summary>
        [JsonProperty("rewards")]
        public List<ModelReward> Rewards { get; set; }
        /// <summary>Labels attached to the goal.</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>Timestamp when the goal was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    /// <summary>Metadata summary of a goal, including its code, name, and requirements.</summary>
    public class ModelGoalMeta
    {
        /// <summary>Unique code identifying the goal.</summary>
        [JsonProperty("code")]
        public string Code { get; set; }
        /// <summary>Optional text description of the goal.</summary>
        [JsonProperty("description")]
        public string Description { get; set; }
        /// <summary>Display name of the goal.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Groups of requirements players must meet to complete this goal.</summary>
        [JsonProperty("requirementGroups")]
        public List<ModelRequirement> RequirementGroups { get; set; }
        /// <summary>Rewards granted upon goal completion.</summary>
        [JsonProperty("rewards")]
        public List<ModelReward> Rewards { get; set; }
        /// <summary>Labels attached to the goal.</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
    }

    /// <summary>Pairing of a goal with its display order within a schedule.</summary>
    public class ModelGoalOrder
    {
        [JsonProperty("goal")]
        public ModelGoalResponse Goal { get; set; }
        /// <summary>Display order position of the goal within the schedule.</summary>
        [JsonProperty("order")]
        public int Order { get; set; }
    }

    /// <summary>A user's progression record for a specific goal within a challenge.</summary>
    public class ModelGoalProgressionResponse
    {
        /// <summary>Unique code identifying the challenge this progression belongs to.</summary>
        [JsonProperty("challengeCode")]
        public string ChallengeCode { get; set; }
        /// <summary>Timestamp when the user completed the goal. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("completedAt")]
        public string? CompletedAt { get; set; }
        [JsonProperty("goal")]
        public ModelGoalMeta Goal { get; set; }
        /// <summary>Unique code identifying the goal.</summary>
        [JsonProperty("goalCode")]
        public string GoalCode { get; set; }
        /// <summary>Unique identifier for the goal progression record.</summary>
        [JsonProperty("goalProgressionId")]
        public string GoalProgressionId { get; set; }
        /// <summary>Current progress values for each predicate in the goal.</summary>
        [JsonProperty("requirementProgressions")]
        public List<ModelRequirementProgressionResponse> RequirementProgressions { get; set; }
        /// <summary>Completion status of the goal for this user. Valid values: COMPLETED, IN_PROGRESS.</summary>
        [JsonProperty("status")]
        public ModelGoalProgressionResponseStatus Status { get; set; }
        /// <summary>Rewards available for the user to claim after completing this goal.</summary>
        [JsonProperty("toClaimRewards")]
        public List<ModelClaimableUserReward>? ToClaimRewards { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelGoalProgressionResponseStatus
    {
        [EnumMember(Value = "ACTIVE")]
        ACTIVE,
        [EnumMember(Value = "COMPLETED")]
        COMPLETED,
        [EnumMember(Value = "NOT_STARTED")]
        NOTSTARTED,
        [EnumMember(Value = "RETIRED")]
        RETIRED
    }

    /// <summary>Full goal configuration and metadata returned from goal operations.</summary>
    public class ModelGoalResponse
    {
        /// <summary>Unique code identifying the challenge this goal belongs to.</summary>
        [JsonProperty("challengeCode")]
        public string ChallengeCode { get; set; }
        /// <summary>Unique code identifying the goal.</summary>
        [JsonProperty("code")]
        public string Code { get; set; }
        /// <summary>Goal creation timestamp. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Optional text description of the goal.</summary>
        [JsonProperty("description")]
        public string Description { get; set; }
        /// <summary>Whether the goal is currently active for player progression.</summary>
        [JsonProperty("isActive")]
        public bool IsActive { get; set; }
        /// <summary>Display name of the goal.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Namespace the goal belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Groups of requirements players must meet to complete this goal.</summary>
        [JsonProperty("requirementGroups")]
        public List<ModelRequirement> RequirementGroups { get; set; }
        /// <summary>Rewards granted upon goal completion.</summary>
        [JsonProperty("rewards")]
        public List<ModelReward> Rewards { get; set; }
        /// <summary>Time range during which this goal is available to players. Used with the FIXED assignment rule.</summary>
        [JsonProperty("schedule")]
        public ModelGoalSchedule? Schedule { get; set; }
        /// <summary>Labels attached to the goal.</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>Timestamp when the goal was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    /// <summary>Time range defining when a goal is available within a challenge rotation.</summary>
    public class ModelGoalSchedule
    {
        /// <summary>End of the goal's availability window. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("endTime")]
        public string? EndTime { get; set; }
        /// <summary>Display order position of the goal within the schedule.</summary>
        [JsonProperty("order")]
        public int Order { get; set; }
        /// <summary>Start of the goal's availability window. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("startTime")]
        public string StartTime { get; set; }
    }

    /// <summary>Schedule time range for a goal within a challenge rotation.</summary>
    public class ModelGoalScheduleRequest
    {
        /// <summary>End of the goal's availability window. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("endTime")]
        public string? EndTime { get; set; }
        /// <summary>Display order position of the goal within the schedule.</summary>
        [JsonProperty("order")]
        public int Order { get; set; }
        /// <summary>Start of the goal's availability window. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("startTime")]
        public string StartTime { get; set; }
    }

    /// <summary>Ecommerce item and its associated challenge goal references.</summary>
    public class ModelItemReference
    {
        /// <summary>The module or service that owns the item reference.</summary>
        [JsonProperty("module")]
        public string Module { get; set; }
        /// <summary>Challenge goal references that use this item as a reward.</summary>
        [JsonProperty("references")]
        public List<ModelChallengeReference> References { get; set; }
    }

    /// <summary>Response containing the list of challenge goal references for an ecommerce item.</summary>
    public class ModelItemReferenceResponse
    {
        /// <summary>Challenge goal references that use the queried item.</summary>
        [JsonProperty("references")]
        public List<ModelItemReference> References { get; set; }
    }

    /// <summary>Paginated list of challenges.</summary>
    public class ModelListChallengeResponse
    {
        /// <summary>Challenges on the current page.</summary>
        [JsonProperty("data")]
        public List<ModelChallengeResponse> Data { get; set; }
        [JsonProperty("paging")]
        public ModelPagination Paging { get; set; }
    }

    public class ModelListFailedGrantsResponse
    {
        /// <summary>Failed grants on the current page.</summary>
        [JsonProperty("data")]
        public List<ModelFailedGrant> Data { get; set; }
        [JsonProperty("paging")]
        public ModelPagination Paging { get; set; }
    }

    /// <summary>Paginated list of challenge rotation periods.</summary>
    public class ModelListPeriodsResponse
    {
        /// <summary>Rotation periods on the current page.</summary>
        [JsonProperty("data")]
        public List<ModelsPeriod> Data { get; set; }
        [JsonProperty("paging")]
        public ModelPagination Paging { get; set; }
    }

    /// <summary>Paginated list of schedules for a specific goal.</summary>
    public class ModelListScheduleByGoalResponse
    {
        /// <summary>Schedule entries on the current page.</summary>
        [JsonProperty("data")]
        public List<ModelScheduleByGoalResponse> Data { get; set; }
        [JsonProperty("paging")]
        public ModelPagination Paging { get; set; }
    }

    /// <summary>Paginated list of challenge schedules.</summary>
    public class ModelListSchedulesResponse
    {
        /// <summary>Schedule entries on the current page.</summary>
        [JsonProperty("data")]
        public List<ModelScheduleResponse> Data { get; set; }
        [JsonProperty("paging")]
        public ModelPagination Paging { get; set; }
    }

    /// <summary>Paginated list of a user's rewards.</summary>
    public class ModelListUserRewardsResponse
    {
        /// <summary>Rewards on the current page.</summary>
        [JsonProperty("data")]
        public List<ModelUserReward> Data { get; set; }
        [JsonProperty("paging")]
        public ModelPagination Paging { get; set; }
    }

    public class ModelMoveGoalToSlotRequest
    {
        [JsonProperty("slotIndex")]
        public int SlotIndex { get; set; }
    }

    /// <summary>Cursor-based pagination links for navigating through paged result sets.</summary>
    public class ModelPagination
    {
        /// <summary>URL to the first page of results.</summary>
        [JsonProperty("first")]
        public string First { get; set; }
        /// <summary>URL to the last page of results.</summary>
        [JsonProperty("last")]
        public string Last { get; set; }
        /// <summary>URL to the next page of results.</summary>
        [JsonProperty("next")]
        public string Next { get; set; }
        /// <summary>URL to the previous page of results.</summary>
        [JsonProperty("previous")]
        public string Previous { get; set; }
    }

    public class ModelPendingBreakResponse
    {
        /// <summary>When the hold ends. Format: ISO 8601 (RFC 3339), in UTC.</summary>
        [JsonProperty("holdUntil")]
        public string HoldUntil { get; set; }
        /// <summary>Missed cycles still to recover, oldest first.</summary>
        [JsonProperty("recoverableCycles")]
        public List<ModelRecoverableCycleResponse> RecoverableCycles { get; set; }
    }

    /// <summary>Configuration for an AccelByte-hosted assignment plugin app.</summary>
    public class ModelPluginAsignmentAppConfig
    {
        /// <summary>Name of the hosted app implementing the assignment plugin.</summary>
        [JsonProperty("appName")]
        public string AppName { get; set; }
    }

    /// <summary>Configuration for a custom gRPC-based assignment plugin.</summary>
    public class ModelPluginAssignmentCustomConfig
    {
        /// <summary>gRPC server address for the custom assignment plugin.</summary>
        [JsonProperty("grpcServerAddress")]
        public string GrpcServerAddress { get; set; }
    }

    /// <summary>Request to create or update the assignment plugin configuration for a namespace.</summary>
    public class ModelPluginAssignmentRequest
    {
        /// <summary>Name of the AccelByte-hosted app implementing the assignment plugin. Required when extendType is APP.</summary>
        [JsonProperty("appName")]
        public string? AppName { get; set; }
        /// <summary>Plugin hosting type. Valid values: APP (AccelByte-hosted), CUSTOM (gRPC server).</summary>
        [JsonProperty("extendType")]
        public ModelPluginAssignmentRequestExtendType ExtendType { get; set; }
        /// <summary>gRPC server address for the custom assignment plugin. Required when extendType is CUSTOM.</summary>
        [JsonProperty("grpcServerAddress")]
        public string? GrpcServerAddress { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelPluginAssignmentRequestExtendType
    {
        [EnumMember(Value = "APP")]
        APP,
        [EnumMember(Value = "CUSTOM")]
        CUSTOM
    }

    /// <summary>Assignment plugin configuration for a namespace.</summary>
    public class ModelPluginAssignmentResponse
    {
        [JsonProperty("appConfig")]
        public ModelPluginAsignmentAppConfig? AppConfig { get; set; }
        [JsonProperty("customConfig")]
        public ModelPluginAssignmentCustomConfig? CustomConfig { get; set; }
        /// <summary>Plugin hosting type. Valid values: APP (AccelByte-hosted), CUSTOM (gRPC server).</summary>
        [JsonProperty("extendType")]
        public ModelPluginAssignmentResponseExtendType ExtendType { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelPluginAssignmentResponseExtendType
    {
        [EnumMember(Value = "APP")]
        APP,
        [EnumMember(Value = "CUSTOM")]
        CUSTOM
    }

    /// <summary>A single measurable criterion within a goal group, tracking a specific player attribute.</summary>
    public class ModelPredicate
    {
        /// <summary>Unique identifier for the predicate. Required when updating an existing predicate; ignored on creation.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }
        /// <summary>Comparison operator used to compare the predicate against the target value. Valid values: EQUAL, LESS_THAN, GREATER_THAN, LESS_THAN_EQUAL, GREATER_THAN_EQUAL.</summary>
        [JsonProperty("matcher")]
        public ModelPredicateMatcher Matcher { get; set; }
        /// <summary>The specific parameter to track, such as a stat code, achievement code, platform ID, or item SKU depending on the parameterType.</summary>
        [JsonProperty("parameterName")]
        public string ParameterName { get; set; }
        /// <summary>Player attribute to track. Valid values: STATISTIC, STATISTIC_CYCLE, ACHIEVEMENT, USERACCOUNT, ENTITLEMENT.</summary>
        [JsonProperty("parameterType")]
        public ModelPredicateParameterType ParameterType { get; set; }
        /// <summary>Statistic cycle ID to track. Required when parameterType is STATISTIC_CYCLE.</summary>
        [JsonProperty("statCycleId")]
        public string? StatCycleId { get; set; }
        /// <summary>Target value the tracked parameter must reach to pass this predicate.</summary>
        [JsonProperty("targetValue")]
        public double TargetValue { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelPredicateMatcher
    {
        [EnumMember(Value = "EQUAL")]
        EQUAL,
        [EnumMember(Value = "GREATER_THAN")]
        GREATERTHAN,
        [EnumMember(Value = "GREATER_THAN_EQUAL")]
        GREATERTHANEQUAL,
        [EnumMember(Value = "LESS_THAN")]
        LESSTHAN,
        [EnumMember(Value = "LESS_THAN_EQUAL")]
        LESSTHANEQUAL
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelPredicateParameterType
    {
        [EnumMember(Value = "ACHIEVEMENT")]
        ACHIEVEMENT,
        [EnumMember(Value = "ENTITLEMENT")]
        ENTITLEMENT,
        [EnumMember(Value = "STATISTIC")]
        STATISTIC,
        [EnumMember(Value = "STATISTIC_CYCLE")]
        STATISTICCYCLE,
        [EnumMember(Value = "USERACCOUNT")]
        USERACCOUNT
    }

    public class ModelPreviousRunResponse
    {
        /// <summary>The previous run.</summary>
        [JsonProperty("run")]
        public int Run { get; set; }
        /// <summary>State of the steps of the run, as ranges.</summary>
        [JsonProperty("states")]
        public List<ModelTrackStateRange> States { get; set; }
    }

    public class ModelRecoverableCycleResponse
    {
        /// <summary>Cost of recovering it, in minor units of the recovery currency (0 is free).</summary>
        [JsonProperty("cost")]
        public long Cost { get; set; }
        /// <summary>Start of the missed cycle; the cycleStart of a recover request. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("cycleStart")]
        public string CycleStart { get; set; }
        /// <summary>Valid values: MISSED, RECOVERING.</summary>
        [JsonProperty("state")]
        public ModelRecoverableCycleResponseState State { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelRecoverableCycleResponseState
    {
        [EnumMember(Value = "MISSED")]
        MISSED,
        [EnumMember(Value = "RECOVERING")]
        RECOVERING
    }

    public class ModelRecoverCycleResponse
    {
        /// <summary>Rewards of the recovered cycle that were granted at once.</summary>
        [JsonProperty("rewards")]
        public List<ModelUserReward> Rewards { get; set; }
    }

    public class ModelRecoveryConfig
    {
        /// <summary>Currency of the costs. Required when a cost is above 0.</summary>
        [JsonProperty("currencyCode")]
        public string? CurrencyCode { get; set; }
        /// <summary>Cost overrides of single cycles of the loop.</summary>
        [JsonProperty("cycleCosts")]
        public List<ModelCycleCost>? CycleCosts { get; set; }
        /// <summary>Cost of every cycle without an override, in minor units (0 is free). Without it and without an override a cycle cannot be recovered.</summary>
        [JsonProperty("defaultCost")]
        public long? DefaultCost { get; set; }
        /// <summary>Turn on recovery of missed cycles.</summary>
        [JsonProperty("enabled")]
        public bool Enabled { get; set; }
        /// <summary>Free recoveries a player can make per UTC month. Omit for unlimited.</summary>
        [JsonProperty("freePerMonth")]
        public int? FreePerMonth { get; set; }
        /// <summary>How many cycles back a player can recover: 1 is the last cycle only, N the last N cycles. Omit for the whole current loop.</summary>
        [JsonProperty("lookBack")]
        public int? LookBack { get; set; }
        /// <summary>Recoveries a player can make per UTC day. Omit for unlimited.</summary>
        [JsonProperty("maxPerDay")]
        public int? MaxPerDay { get; set; }
        /// <summary>Paid recoveries a player can make per UTC month. Omit for unlimited.</summary>
        [JsonProperty("paidPerMonth")]
        public int? PaidPerMonth { get; set; }
    }

    public class ModelRecoveryStatusResponse
    {
        /// <summary>Currency of the costs.</summary>
        [JsonProperty("currencyCode")]
        public string? CurrencyCode { get; set; }
        /// <summary>Whether recovery is on for the challenge.</summary>
        [JsonProperty("enabled")]
        public bool Enabled { get; set; }
        /// <summary>Free recoveries left this UTC month.</summary>
        [JsonProperty("freeRemaining")]
        public int? FreeRemaining { get; set; }
        /// <summary>Paid recoveries left this UTC month.</summary>
        [JsonProperty("paidRemaining")]
        public int? PaidRemaining { get; set; }
        /// <summary>Recoveries left today (UTC).</summary>
        [JsonProperty("perDayRemaining")]
        public int? PerDayRemaining { get; set; }
    }

    public class ModelRegrantRewardsReq
    {
        /// <summary>Must be true to send a statistic grant of unknown outcome again; the update may then be applied twice.</summary>
        [JsonProperty("confirmAmbiguous")]
        public bool ConfirmAmbiguous { get; set; }
        /// <summary>Rewards to grant again. Max 100 items.</summary>
        [JsonProperty("rewardIds")]
        public List<string> RewardIds { get; set; }
    }

    public class ModelRegrantRewardsResponse
    {
        /// <summary>Always empty on 200.</summary>
        [JsonProperty("failed")]
        public List<ModelFailedClaimReward> Failed { get; set; }
        /// <summary>Rewards granted by this call.</summary>
        [JsonProperty("granted")]
        public List<ModelUserReward> Granted { get; set; }
    }

    /// <summary>A group of predicates within a goal. The group's operator determines how predicates combine.</summary>
    public class ModelRequirement
    {
        /// <summary>Logical operator applied to the predicates. Valid values: AND, OR.</summary>
        [JsonProperty("operator")]
        public ModelRequirementOperator Operator { get; set; }
        /// <summary>List of measurable requirements tracked for this group.</summary>
        [JsonProperty("predicates")]
        public List<ModelPredicate> Predicates { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelRequirementOperator
    {
        [EnumMember(Value = "AND")]
        AND
    }

    /// <summary>A user's current progress toward passing a single predicate within a goal.</summary>
    public class ModelRequirementProgressionResponse
    {
        /// <summary>Predicate completion timestamp. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("completedAt")]
        public string? CompletedAt { get; set; }
        /// <summary>Current value of the tracked parameter for this user.</summary>
        [JsonProperty("currentValue")]
        public double CurrentValue { get; set; }
        /// <summary>Unique identifier for this progression record.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Comparison operator used to compare progress against the target value.</summary>
        [JsonProperty("matcher")]
        public string Matcher { get; set; }
        /// <summary>The specific parameter this predicate tracks.</summary>
        [JsonProperty("parameterName")]
        public string ParameterName { get; set; }
        /// <summary>Player attribute this predicate tracks.</summary>
        [JsonProperty("parameterType")]
        public ModelRequirementProgressionResponseParameterType ParameterType { get; set; }
        /// <summary>Statistic cycle ID this predicate tracks. Applies when the parameter type is STATISTIC_CYCLE.</summary>
        [JsonProperty("statCycleId")]
        public string? StatCycleId { get; set; }
        /// <summary>Target value the user must reach to pass this predicate.</summary>
        [JsonProperty("targetValue")]
        public double TargetValue { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelRequirementProgressionResponseParameterType
    {
        [EnumMember(Value = "STATISTIC")]
        STATISTIC,
        [EnumMember(Value = "STATISTIC_CYCLE")]
        STATISTICCYCLE,
        [EnumMember(Value = "ACHIEVEMENT")]
        ACHIEVEMENT,
        [EnumMember(Value = "USERACCOUNT")]
        USERACCOUNT,
        [EnumMember(Value = "ENTITLEMENT")]
        ENTITLEMENT
    }

    /// <summary>Configuration controlling when a challenge rotation resets.</summary>
    public class ModelResetConfig
    {
        /// <summary>Valid value are 1 to 31, default to 1 for MONTHLY rotation</summary>
        [JsonProperty("resetDate")]
        public int? ResetDate { get; set; }
        /// <summary>Valid value are 1 (Monday) to 7 (Sunday), default to 1 for WEEKLY rotation</summary>
        [JsonProperty("resetDay")]
        public int? ResetDay { get; set; }
        /// <summary>Format hh:mm, must be in UTC timezone, default '00:00' for all rotation</summary>
        [JsonProperty("resetTime")]
        public string? ResetTime { get; set; }
    }

    public class ModelResolveFailedGrantsReq
    {
        /// <summary>Why the rewards are not granted, for the audit log and the row. Required, at most 500 characters, no control characters.</summary>
        [JsonProperty("reason")]
        public string Reason { get; set; }
        /// <summary>GRANT_FAILED rewards of the user to resolve without a grant. Max 100 items.</summary>
        [JsonProperty("rewardIds")]
        public List<string> RewardIds { get; set; }
    }

    public class ModelResolveFailedGrantsResponse
    {
        /// <summary>Rewards left as they are, each with a stable reason: NOT_FOUND, NOT_GRANT_FAILED, ALREADY_VOIDED, GRANT_IN_PROGRESS (a grant holds the row; try again later).</summary>
        [JsonProperty("notResolved")]
        public List<ModelResolveSkippedReward> NotResolved { get; set; }
        /// <summary>Rewards set to VOIDED by this call.</summary>
        [JsonProperty("resolved")]
        public List<string> Resolved { get; set; }
    }

    public class ModelResolveSkippedReward
    {
        /// <summary>Unique identifier for the reward.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Stable reason code: NOT_FOUND, NOT_GRANT_FAILED, ALREADY_VOIDED, GRANT_IN_PROGRESS.</summary>
        [JsonProperty("reason")]
        public string Reason { get; set; }
    }

    public class ModelRetentionSettingsResponse
    {
        /// <summary>Effective cleanup mode. Valid values: off, report, delete.</summary>
        [JsonProperty("cleanupMode")]
        public ModelRetentionSettingsResponseCleanupMode CleanupMode { get; set; }
        /// <summary>When the cleanup job first deleted rows in the namespace. Absent until then.</summary>
        [JsonProperty("firstDeleteAt")]
        public string? FirstDeleteAt { get; set; }
        /// <summary>Game namespace.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Whether rows past their retention date are hidden from reads.</summary>
        [JsonProperty("readFilter")]
        public bool ReadFilter { get; set; }
        /// <summary>default when the namespace has no stored settings (the service default applies), stored when settings were saved.</summary>
        [JsonProperty("source")]
        public ModelRetentionSettingsResponseSource Source { get; set; }
        /// <summary>When the stored settings were last changed. Absent for default settings.</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
        /// <summary>User ID that last changed the stored settings. Absent for default settings.</summary>
        [JsonProperty("updatedBy")]
        public string? UpdatedBy { get; set; }
        /// <summary>Set when the request was applied with a caveat, for example readFilter kept on because rows were already deleted.</summary>
        [JsonProperty("warning")]
        public string? Warning { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelRetentionSettingsResponseCleanupMode
    {
        [EnumMember(Value = "delete")]
        Delete,
        [EnumMember(Value = "off")]
        Off,
        [EnumMember(Value = "report")]
        Report
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelRetentionSettingsResponseSource
    {
        [EnumMember(Value = "default")]
        Default,
        [EnumMember(Value = "stored")]
        Stored
    }

    /// <summary>A reward granted to a player upon goal completion.</summary>
    public class ModelReward
    {
        /// <summary>Identifier of the ecommerce item granted as the reward.</summary>
        [JsonProperty("itemId")]
        public string ItemId { get; set; }
        /// <summary>Display name of the reward item.</summary>
        [JsonProperty("itemName")]
        public string ItemName { get; set; }
        /// <summary>Quantity of the reward item granted.</summary>
        [JsonProperty("qty")]
        public float Qty { get; set; }
        /// <summary>Reward item type. Valid values: STATISTIC, EXTENSION, ENTITLEMENT.</summary>
        [JsonProperty("type")]
        public ModelRewardType Type { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelRewardType
    {
        [EnumMember(Value = "ENTITLEMENT")]
        ENTITLEMENT,
        [EnumMember(Value = "STATISTIC")]
        STATISTIC
    }

    /// <summary>A rotation schedule period for a challenge, including the active goals and time window.</summary>
    public class ModelSchedule
    {
        /// <summary>Unique code identifying the challenge this schedule belongs to.</summary>
        [JsonProperty("challengeCode")]
        public string ChallengeCode { get; set; }
        /// <summary>Schedule creation timestamp. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>End of the schedule period. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("endTime")]
        public string EndTime { get; set; }
        /// <summary>Goals that are active during this schedule period.</summary>
        [JsonProperty("goals")]
        public List<ModelGoalOrder> Goals { get; set; }
        /// <summary>Namespace the schedule belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Start of the schedule period. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("startTime")]
        public string StartTime { get; set; }
        /// <summary>Timestamp when the schedule was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    /// <summary>Time window for a goal's scheduled availability within a challenge rotation.</summary>
    public class ModelScheduleByGoalResponse
    {
        /// <summary>End of the goal's availability window. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("endTime")]
        public string EndTime { get; set; }
        /// <summary>Start of the goal's availability window. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("startTime")]
        public string StartTime { get; set; }
    }

    /// <summary>A challenge rotation period with its time window and active goals.</summary>
    public class ModelScheduleResponse
    {
        /// <summary>End of the rotation period. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("endTime")]
        public string EndTime { get; set; }
        /// <summary>Goals active during this rotation period.</summary>
        [JsonProperty("goals")]
        public List<ModelGoalInSchedulesResponse> Goals { get; set; }
        /// <summary>Start of the rotation period. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("startTime")]
        public string StartTime { get; set; }
    }

    public class ModelStreakRestartResponse
    {
        /// <summary>Start of the cycle of the latest step. Format: ISO 8601 (RFC 3339), in UTC.</summary>
        [JsonProperty("lastStepCycle")]
        public string LastStepCycle { get; set; }
        /// <summary>Run of the player after the restart.</summary>
        [JsonProperty("run")]
        public int Run { get; set; }
        /// <summary>Steps done in the run (1: the held cycle is Day 1 of the new run).</summary>
        [JsonProperty("step")]
        public int Step { get; set; }
    }

    public class ModelStreakState
    {
        /// <summary>Start of the cycle of the latest step, empty before the first. Format: RFC 3339, UTC.</summary>
        [JsonProperty("lastStepCycle")]
        public string LastStepCycle { get; set; }
        /// <summary>Run of the player.</summary>
        [JsonProperty("run")]
        public int Run { get; set; }
        /// <summary>Steps done in the run (the streak).</summary>
        [JsonProperty("step")]
        public int Step { get; set; }
    }

    public class ModelTemplateSlotResponse
    {
        [JsonProperty("goals")]
        public List<ModelGoalInSchedulesResponse> Goals { get; set; }
        [JsonProperty("index")]
        public int Index { get; set; }
    }

    public class ModelTrackResponse
    {
        /// <summary>Whether the player already took a step in the current cycle.</summary>
        [JsonProperty("advancedThisCycle")]
        public bool AdvancedThisCycle { get; set; }
        /// <summary>Challenge model. Valid values: cumulative, streak.</summary>
        [JsonProperty("model")]
        public string Model { get; set; }
        /// <summary>The step the next active cycle gives, 0 when the run is complete.</summary>
        [JsonProperty("nextStep")]
        public int NextStep { get; set; }
        /// <summary>A streak break held until the missed cycles are recovered, the player restarts, or holdUntil passes.</summary>
        [JsonProperty("pendingBreak")]
        public ModelPendingBreakResponse? PendingBreak { get; set; }
        /// <summary>The run before the current one, while one of its steps still has a reward to claim.</summary>
        [JsonProperty("previousRun")]
        public ModelPreviousRunResponse? PreviousRun { get; set; }
        /// <summary>Run of the player, starting at 1. A new run starts after the last step when onTrackEnd is restart.</summary>
        [JsonProperty("run")]
        public int Run { get; set; }
        /// <summary>Whether the run has no step left.</summary>
        [JsonProperty("runComplete")]
        public bool RunComplete { get; set; }
        /// <summary>State of the steps of the run, as ranges.</summary>
        [JsonProperty("states")]
        public List<ModelTrackStateRange> States { get; set; }
        /// <summary>Steps done in the run.</summary>
        [JsonProperty("step")]
        public int Step { get; set; }
        /// <summary>Consecutive cycles counted in the current streak; 0 once a cycle was missed (the next activity starts a new run).</summary>
        [JsonProperty("streak")]
        public int? Streak { get; set; }
        /// <summary>Whether the streak resets if the current cycle ends without a step: the previous cycle counted and this one not yet.</summary>
        [JsonProperty("streakAtRisk")]
        public bool? StreakAtRisk { get; set; }
        /// <summary>Steps of the track.</summary>
        [JsonProperty("totalSteps")]
        public int TotalSteps { get; set; }
    }

    public class ModelTrackStateRange
    {
        /// <summary>First step of the range.</summary>
        [JsonProperty("from")]
        public int From { get; set; }
        /// <summary>Valid values: CLAIMED, READY_TO_CLAIM, IN_PROGRESS, UPCOMING.</summary>
        [JsonProperty("state")]
        public ModelTrackStateRangeState State { get; set; }
        /// <summary>Last step of the range.</summary>
        [JsonProperty("to")]
        public int To { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelTrackStateRangeState
    {
        [EnumMember(Value = "CLAIMED")]
        CLAIMED,
        [EnumMember(Value = "IN_PROGRESS")]
        INPROGRESS,
        [EnumMember(Value = "READY_TO_CLAIM")]
        READYTOCLAIM,
        [EnumMember(Value = "UPCOMING")]
        UPCOMING
    }

    /// <summary>Configuration fields for updating an existing challenge.</summary>
    public class ModelUpdateChallengeRequest
    {
        /// <summary>Number of goals to activate per rotation. Used when the challenge uses the RANDOMIZED assignment rule.</summary>
        [JsonProperty("activeGoalsPerRotation")]
        public int? ActiveGoalsPerRotation { get; set; }
        /// <summary>Rule controlling goal distribution among users. Valid values: FIXED, RANDOMIZED, UNSCHEDULED, CUSTOM.</summary>
        [JsonProperty("assignmentRule")]
        public ModelUpdateChallengeRequestAssignmentRule? AssignmentRule { get; set; }
        /// <summary>Grant the rewards of a completed goal without a claim call. Omitted keeps the current value. Turning it on records autoClaimEnabledAt; only goals completed from then on are auto-claimed.</summary>
        [JsonProperty("autoClaim")]
        public bool? AutoClaim { get; set; }
        /// <summary>Optional text description of the challenge.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Number of rotation periods after which the challenge retires.</summary>
        [JsonProperty("endAfter")]
        public int? EndAfter { get; set; }
        /// <summary>Timestamp when the challenge ends. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("endDate")]
        public string? EndDate { get; set; }
        /// <summary>Controls which goals are visible to users. SHOWALL shows all goals; PERIODONLY shows only active goals in the current rotation.</summary>
        [JsonProperty("goalsVisibility")]
        public ModelUpdateChallengeRequestGoalsVisibility? GoalsVisibility { get; set; }
        /// <summary>How long a recoverable streak break is held before it becomes a new run (streak with recovery only): endOfDay (default, the end of the UTC day of the return activity) or endOfCycle (the end of the return cycle). Cannot change once the challenge is live.</summary>
        [JsonProperty("holdWindow")]
        public ModelUpdateChallengeRequestHoldWindow? HoldWindow { get; set; }
        /// <summary>How progress through the cycles is counted. fixedCalendar (default); cumulative (the Nth reward for the Nth active cycle) or streak (one step per cycle in a row; a missed cycle starts a new run). cumulative and streak always start on the player's first cycle. Cannot change once the challenge is live.</summary>
        [JsonProperty("model")]
        public ModelUpdateChallengeRequestModel? Model { get; set; }
        /// <summary>Display name of the challenge.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }
        /// <summary>What happens after the last step of a cumulative or streak track. stop (default) or restart. Cannot change once the challenge is live.</summary>
        [JsonProperty("onTrackEnd")]
        public ModelUpdateChallengeRequestOnTrackEnd? OnTrackEnd { get; set; }
        /// <summary>Whether each goal is randomly assigned to a new period each rotation.</summary>
        [JsonProperty("randomizedPerRotation")]
        public bool? RandomizedPerRotation { get; set; }
        /// <summary>Missed-cycle recovery config (startMode player only). A change of a live challenge applies from the next reset.</summary>
        [JsonProperty("recovery")]
        public ModelRecoveryConfig? Recovery { get; set; }
        /// <summary>Number of periods after which the challenge goals repeat.</summary>
        [JsonProperty("repeatAfter")]
        public int? RepeatAfter { get; set; }
        [JsonProperty("resetConfig")]
        public ModelResetConfig? ResetConfig { get; set; }
        /// <summary>Duration of each goal rotation period. Valid values: DAILY, WEEKLY, MONTHLY, NONE.</summary>
        [JsonProperty("rotation")]
        public ModelUpdateChallengeRequestRotation? Rotation { get; set; }
        /// <summary>Timestamp when the challenge starts. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("startDate")]
        public string? StartDate { get; set; }
        /// <summary>How a player's days are counted. calendar (default) or player. Cannot change once the challenge is live.</summary>
        [JsonProperty("startMode")]
        public ModelUpdateChallengeRequestStartMode? StartMode { get; set; }
        /// <summary>Labels attached to the challenge for filtering and categorisation.</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelUpdateChallengeRequestAssignmentRule
    {
        [EnumMember(Value = "CUSTOM")]
        CUSTOM,
        [EnumMember(Value = "FIXED")]
        FIXED,
        [EnumMember(Value = "RANDOMIZED")]
        RANDOMIZED,
        [EnumMember(Value = "UNSCHEDULED")]
        UNSCHEDULED
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelUpdateChallengeRequestGoalsVisibility
    {
        [EnumMember(Value = "PERIODONLY")]
        PERIODONLY,
        [EnumMember(Value = "SHOWALL")]
        SHOWALL
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelUpdateChallengeRequestHoldWindow
    {
        [EnumMember(Value = "endOfCycle")]
        EndOfCycle,
        [EnumMember(Value = "endOfDay")]
        EndOfDay
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelUpdateChallengeRequestModel
    {
        [EnumMember(Value = "cumulative")]
        Cumulative,
        [EnumMember(Value = "fixedCalendar")]
        FixedCalendar,
        [EnumMember(Value = "streak")]
        Streak
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelUpdateChallengeRequestOnTrackEnd
    {
        [EnumMember(Value = "restart")]
        Restart,
        [EnumMember(Value = "stop")]
        Stop
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelUpdateChallengeRequestRotation
    {
        [EnumMember(Value = "DAILY")]
        DAILY,
        [EnumMember(Value = "MONTHLY")]
        MONTHLY,
        [EnumMember(Value = "NONE")]
        NONE,
        [EnumMember(Value = "WEEKLY")]
        WEEKLY
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelUpdateChallengeRequestStartMode
    {
        [EnumMember(Value = "calendar")]
        Calendar,
        [EnumMember(Value = "player")]
        Player
    }

    /// <summary>Request to update the schedule of a TIED challenge.</summary>
    public class ModelUpdateChallengeScheduleRequest
    {
        /// <summary>Scheduled action to apply. Valid values: STOP (retires the challenge), `ACCELERATE` (advances the end time).</summary>
        [JsonProperty("action")]
        public ModelUpdateChallengeScheduleRequestAction Action { get; set; }
        /// <summary>New end timestamp for the challenge. Required when the action is `ACCELERATE`. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("endDate")]
        public string? EndDate { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelUpdateChallengeScheduleRequestAction
    {
        [EnumMember(Value = "ACCELERATE")]
        ACCELERATE,
        [EnumMember(Value = "STOP")]
        STOP
    }

    /// <summary>Configuration fields for updating an existing goal.</summary>
    public class ModelUpdateGoalRequest
    {
        /// <summary>Optional text description of the goal.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Whether the goal is active for player progression when assigned to a schedule period.</summary>
        [JsonProperty("isActive")]
        public bool? IsActive { get; set; }
        /// <summary>Display name of the goal.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Updated groups of requirements players must meet to complete this goal.</summary>
        [JsonProperty("requirementGroups")]
        public List<ModelRequirement>? RequirementGroups { get; set; }
        /// <summary>Updated rewards granted upon goal completion.</summary>
        [JsonProperty("rewards")]
        public List<ModelReward>? Rewards { get; set; }
        [JsonProperty("schedule")]
        public ModelGoalScheduleRequest? Schedule { get; set; }
        /// <summary>Labels attached to the goal for filtering and categorisation.</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
    }

    public class ModelUpdateRetentionSettingsRequest
    {
        /// <summary>What the retention cleanup job does in the namespace. Valid values: off (skip), report (count only), delete (delete expired rows).</summary>
        [JsonProperty("cleanupMode")]
        public ModelUpdateRetentionSettingsRequestCleanupMode CleanupMode { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelUpdateRetentionSettingsRequestCleanupMode
    {
        [EnumMember(Value = "delete")]
        Delete,
        [EnumMember(Value = "off")]
        Off,
        [EnumMember(Value = "report")]
        Report
    }

    /// <summary>Time window metadata for a user progression rotation period.</summary>
    public class ModelUserProgressionPeriodResponseMeta
    {
        /// <summary>End of the rotation period. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("endTime")]
        public string EndTime { get; set; }
        /// <summary>Start of the rotation period. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("startTime")]
        public string StartTime { get; set; }
    }

    /// <summary>Paginated list of a user's goal progressions for a challenge.</summary>
    public class ModelUserProgressionResponse
    {
        /// <summary>State of every cycle of the player's current loop (at most 366 entries).</summary>
        [JsonProperty("cycles")]
        public List<ModelCycleStateResponse>? Cycles { get; set; }
        /// <summary>Goal progressions on the current page.</summary>
        [JsonProperty("data")]
        public List<ModelGoalProgressionResponse> Data { get; set; }
        [JsonProperty("meta")]
        public ModelUserProgressionResponseMeta Meta { get; set; }
        [JsonProperty("paging")]
        public ModelPagination Paging { get; set; }
        /// <summary>What the player can recover now.</summary>
        [JsonProperty("recovery")]
        public ModelRecoveryStatusResponse? Recovery { get; set; }
        /// <summary>The player's place on the track of a cumulative or streak challenge.</summary>
        [JsonProperty("track")]
        public ModelTrackResponse? Track { get; set; }
    }

    /// <summary>Challenge and user metadata included in a progression response.</summary>
    public class ModelUserProgressionResponseMeta
    {
        /// <summary>Challenge code</summary>
        [JsonProperty("code")]
        public string Code { get; set; }
        /// <summary>Optional text description of the challenge.</summary>
        [JsonProperty("description")]
        public string Description { get; set; }
        /// <summary>Timestamp when the challenge ends. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("endDate")]
        public string? EndDate { get; set; }
        /// <summary>Display name of the challenge.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        [JsonProperty("period")]
        public ModelUserProgressionPeriodResponseMeta Period { get; set; }
        /// <summary>Timestamp when the challenge starts. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("startDate")]
        public string StartDate { get; set; }
        /// <summary>Unique identifier for the user.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>A reward record for a user from completing a challenge goal.</summary>
    public class ModelUserReward
    {
        /// <summary>Unique code identifying the challenge the reward came from.</summary>
        [JsonProperty("challengeCode")]
        public string ChallengeCode { get; set; }
        /// <summary>Reward record creation timestamp. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Unique code identifying the goal that granted this reward.</summary>
        [JsonProperty("goalCode")]
        public string GoalCode { get; set; }
        /// <summary>Unique identifier for the goal progression record that generated this reward.</summary>
        [JsonProperty("goalProgressionId")]
        public string GoalProgressionId { get; set; }
        /// <summary>Unique identifier for the reward record.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Identifier of the ecommerce item granted as the reward.</summary>
        [JsonProperty("itemId")]
        public string ItemId { get; set; }
        /// <summary>Display name of the reward item.</summary>
        [JsonProperty("itemName")]
        public string ItemName { get; set; }
        /// <summary>Quantity of the reward item granted.</summary>
        [JsonProperty("qty")]
        public float Qty { get; set; }
        /// <summary>Current claim status of the reward. Valid values: CLAIMED, UNCLAIMED.</summary>
        [JsonProperty("status")]
        public ModelUserRewardStatus Status { get; set; }
        /// <summary>Reward item type. Valid values: STATISTIC, EXTENSION, ENTITLEMENT.</summary>
        [JsonProperty("type")]
        public ModelUserRewardType Type { get; set; }
        /// <summary>Timestamp when the reward record was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>Unique identifier for the user who earned the reward.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelUserRewardStatus
    {
        [EnumMember(Value = "CLAIMED")]
        CLAIMED,
        [EnumMember(Value = "GRANT_FAILED")]
        GRANTFAILED,
        [EnumMember(Value = "UNCLAIMED")]
        UNCLAIMED,
        [EnumMember(Value = "VOIDED")]
        VOIDED
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelUserRewardType
    {
        [EnumMember(Value = "ENTITLEMENT")]
        ENTITLEMENT,
        [EnumMember(Value = "STATISTIC")]
        STATISTIC
    }

    /// <summary>A rotation period slot within a challenge schedule.</summary>
    public class ModelsPeriod
    {
        /// <summary>End of the rotation period. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("endTime")]
        public string EndTime { get; set; }
        /// <summary>Slot index of this period within the challenge's rotation sequence.</summary>
        [JsonProperty("slot")]
        public int Slot { get; set; }
        /// <summary>Start of the rotation period. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("startTime")]
        public string StartTime { get; set; }
    }

    /// <summary>Generic error response returned by challenge service operations.</summary>
    public class ResponseError
    {
        /// <summary>Key-value attributes providing context about the error.</summary>
        [JsonProperty("attributes")]
        public Dictionary<string, string> Attributes { get; set; }
        /// <summary>Numeric error code identifying the error.</summary>
        [JsonProperty("errorCode")]
        public int ErrorCode { get; set; }
        /// <summary>Human-readable message describing the error.</summary>
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
        /// <summary>Detailed error message providing further context.</summary>
        [JsonProperty("message")]
        public string Message { get; set; }
        /// <summary>Short name or code for the error type.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
    }

}