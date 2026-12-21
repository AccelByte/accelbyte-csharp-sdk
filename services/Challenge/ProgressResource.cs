// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using AccelByte.SDK;
using ChallengeModels = AccelByte.SDK.Services.Challenge.Models;

namespace AccelByte.SDK.Services.Challenge
{




    // ProgressRestoreMyCycleRequest — Recovers a missed cycle of the current user
    // POST /challenge/v1/public/namespaces/{namespace}/users/me/challenges/{challengeCode}/cycles/{cycleStart}/recover
    public class ProgressRestoreMyCycleRequest
    {
        // Required
        public string ChallengeCode { get; }
        public string CycleStart { get; }

        // Optional
        public string Namespace { get; set; }

        public ProgressRestoreMyCycleRequest(string challengeCode, string cycleStart)
        {
            ChallengeCode = challengeCode;
            CycleStart = cycleStart;
        }
    }

    // ProgressClaimMyRewardsByChallengeCodeRequest — Claims the current user's rewards by goal code
    // POST /challenge/v1/public/namespaces/{namespace}/users/me/challenges/{challengeCode}/rewards/claim
    public class ProgressClaimMyRewardsByChallengeCodeRequest
    {
        // Required
        public string ChallengeCode { get; }
        public ChallengeModels.ModelClaimUserRewardsByGoalCodeRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public ProgressClaimMyRewardsByChallengeCodeRequest(string challengeCode, ChallengeModels.ModelClaimUserRewardsByGoalCodeRequest body)
        {
            ChallengeCode = challengeCode;
            Body = body;
        }
    }

    // ProgressResetMyStreakRequest — Starts the held streak of the current user over
    // POST /challenge/v1/public/namespaces/{namespace}/users/me/challenges/{challengeCode}/streak-restart
    public class ProgressResetMyStreakRequest
    {
        // Required
        public string ChallengeCode { get; }

        // Optional
        public string Namespace { get; set; }

        public ProgressResetMyStreakRequest(string challengeCode)
        {
            ChallengeCode = challengeCode;
        }
    }

    // ProgressEvaluateRequest — Triggers progression evaluation for the current user
    // POST /challenge/v1/public/namespaces/{namespace}/users/me/progress/evaluate
    public class ProgressEvaluateRequest
    {
        // Optional
        public string Namespace { get; set; }
        public List<string> ChallengeCode { get; set; }
        public bool? IncludeOneTimeEvent { get; set; }

        public ProgressEvaluateRequest()
        {
        }
    }

    // ProgressListMyRequest — Lists the current user's goal progressions
    // GET /challenge/v1/public/namespaces/{namespace}/users/me/progress/{challengeCode}
    public class ProgressListMyRequest
    {
        // Required
        public string ChallengeCode { get; }

        // Optional
        public string Namespace { get; set; }
        public DateTime? DateTime { get; set; }
        public string GoalCode { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public List<string> Tags { get; set; }

        public ProgressListMyRequest(string challengeCode)
        {
            ChallengeCode = challengeCode;
        }
    }

    // ProgressListPastRequest — Lists the current user's progressions in a previous rotation
    // GET /challenge/v1/public/namespaces/{namespace}/users/me/progress/{challengeCode}/index/{index}
    public class ProgressListPastRequest
    {
        // Required
        public string ChallengeCode { get; }
        public long Index { get; }

        // Optional
        public string Namespace { get; set; }
        public string GoalCode { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public List<string> Tags { get; set; }

        public ProgressListPastRequest(string challengeCode, long index)
        {
            ChallengeCode = challengeCode;
            Index = index;
        }
    }

    // ProgressListMyRewardsRequest — Lists the current user's earned rewards
    // GET /challenge/v1/public/namespaces/{namespace}/users/me/rewards
    public class ProgressListMyRewardsRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string ChallengeCode { get; set; }
        public string GoalProgressionId { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string SortBy { get; set; }
        public string Status { get; set; }

        public ProgressListMyRewardsRequest()
        {
        }
    }

    // ProgressClaimMyRewardsRequest — Claims the current user's rewards
    // POST /challenge/v1/public/namespaces/{namespace}/users/me/rewards/claim
    public class ProgressClaimMyRewardsRequest
    {
        // Required
        public ChallengeModels.ModelClaimUserRewardsReq Body { get; }

        // Optional
        public string Namespace { get; set; }

        public ProgressClaimMyRewardsRequest(ChallengeModels.ModelClaimUserRewardsReq body)
        {
            Body = body;
        }
    }


    // ProgressResource — public-scoped progress operations.
    public class ProgressResource
    {
        private readonly IAccelByteInstance _sdk;

        public ProgressResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Recovers a missed cycle of the current user</summary>
        /// <remarks>
        /// <para>- Required permission: NAMESPACE:{namespace}:CHALLENGE:REWARD [UPDATE]</para>
        /// <para>The cost is read from the challenge config; the request has no body. Every reason a cycle cannot be recovered returns the same 422.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>challengeCode: Unique code identifying the challenge.</description></item>
        /// <item><description>cycleStart: Start of the missed cycle (RFC 3339, UTC), as listed in the cycles of the progress response.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // RestoreMyCycle — Recovers a missed cycle of the current user
        // POST /challenge/v1/public/namespaces/{namespace}/users/me/challenges/{challengeCode}/cycles/{cycleStart}/recover
        public async Task<ChallengeModels.ModelRecoverCycleResponse> RestoreMyCycleAsync(
            ProgressRestoreMyCycleRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/challenge/v1/public/namespaces/{namespace}/users/me/challenges/{challengeCode}/cycles/{cycleStart}/recover")
                .WithPathParam("challengeCode", req.ChallengeCode)
                .WithPathParam("cycleStart", req.CycleStart)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChallengeModels.ModelRecoverCycleResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Claims the current user's rewards by goal code</summary>
        /// <remarks>
        /// <para>Claims the current user's rewards from completed goals within a specific challenge.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:CHALLENGE:REWARD [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>challengeCode: Unique code identifying the challenge.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ClaimMyRewardsByChallengeCode — Claims the current user's rewards by goal code
        // POST /challenge/v1/public/namespaces/{namespace}/users/me/challenges/{challengeCode}/rewards/claim
        public async Task<List<ChallengeModels.ModelUserReward>> ClaimMyRewardsByChallengeCodeAsync(
            ProgressClaimMyRewardsByChallengeCodeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/challenge/v1/public/namespaces/{namespace}/users/me/challenges/{challengeCode}/rewards/claim")
                .WithPathParam("challengeCode", req.ChallengeCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<ChallengeModels.ModelUserReward>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Starts the held streak of the current user over</summary>
        /// <remarks>
        /// <para>- Required permission: NAMESPACE:{namespace}:CHALLENGE:REWARD [UPDATE]</para>
        /// <para>The request has no body. A streak break that can still be recovered is held; this ends the hold as a new run whose Day 1 is the held cycle (recoveries already applied keep their rewards). Without a hold it returns 422.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>challengeCode: Unique code identifying the challenge.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ResetMyStreak — Starts the held streak of the current user over
        // POST /challenge/v1/public/namespaces/{namespace}/users/me/challenges/{challengeCode}/streak-restart
        public async Task<ChallengeModels.ModelStreakRestartResponse> ResetMyStreakAsync(
            ProgressResetMyStreakRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/challenge/v1/public/namespaces/{namespace}/users/me/challenges/{challengeCode}/streak-restart")
                .WithPathParam("challengeCode", req.ChallengeCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChallengeModels.ModelStreakRestartResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Triggers progression evaluation for the current user</summary>
        /// <remarks>
        /// <para>Evaluates the current user's progressions for the specified challenges.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:CHALLENGE:PROGRESSION [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>challengeCode: Challenge codes to assess, supplied as a comma-separated list.</description></item>
        /// <item><description>includeOneTimeEvent: Include one-time events (e.g. user achievement unlocks, platform linking). Normally this flag should be disabled and is only used to recover from failed one-time event processing.</description></item>
        /// </list>
        /// </remarks>
        // Evaluate — Triggers progression evaluation for the current user
        // POST /challenge/v1/public/namespaces/{namespace}/users/me/progress/evaluate
        public async Task EvaluateAsync(
            ProgressEvaluateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/challenge/v1/public/namespaces/{namespace}/users/me/progress/evaluate")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("challengeCode", req.ChallengeCode)
                .WithQueryParamOptional("includeOneTimeEvent", req.IncludeOneTimeEvent?.ToString().ToLower())
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Lists the current user's goal progressions</summary>
        /// <remarks>
        /// <para>Lists the current user's goal progressions within a challenge. Supports filtering by goal code, date, and tags. Supports offset/limit pagination.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:CHALLENGE:PROGRESSION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>challengeCode: Unique code identifying the challenge.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>dateTime: Specific schedule date time. use RFC3339 format(2006-01-02T15:04:05Z).</description></item>
        /// <item><description>goalCode: Unique code of the goal to filter progressions by.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>tags: Filter goals by tags, comma separated value</description></item>
        /// </list>
        /// </remarks>
        // ListMy — Lists the current user's goal progressions
        // GET /challenge/v1/public/namespaces/{namespace}/users/me/progress/{challengeCode}
        public async Task<ChallengeModels.ModelUserProgressionResponse> ListMyAsync(
            ProgressListMyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/challenge/v1/public/namespaces/{namespace}/users/me/progress/{challengeCode}")
                .WithPathParam("challengeCode", req.ChallengeCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("dateTime", req.DateTime?.ToString())
                .WithQueryParamOptional("goalCode", req.GoalCode)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("tags", req.Tags)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChallengeModels.ModelUserProgressionResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists the current user's progressions in a previous rotation</summary>
        /// <remarks>
        /// <para>Lists the current user's goal progressions from a previous rotation of the challenge. Supports offset/limit pagination.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:CHALLENGE:PROGRESSION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>challengeCode: Unique code identifying the challenge.</description></item>
        /// <item><description>index: Rotation index. Treat rotation as an array sorted by the start time of a rotation in descending manner. positive integer. 0 indicates current or latest active rotation. increment the value to refer to specific past rotation.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>goalCode: Unique code of the goal to filter progressions by.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>tags: Filter goals by tags, comma separated value</description></item>
        /// </list>
        /// </remarks>
        // ListPast — Lists the current user's progressions in a previous rotation
        // GET /challenge/v1/public/namespaces/{namespace}/users/me/progress/{challengeCode}/index/{index}
        public async Task<ChallengeModels.ModelUserProgressionResponse> ListPastAsync(
            ProgressListPastRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/challenge/v1/public/namespaces/{namespace}/users/me/progress/{challengeCode}/index/{index}")
                .WithPathParam("challengeCode", req.ChallengeCode)
                .WithPathParam("index", req.Index.ToString())
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("goalCode", req.GoalCode)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("tags", req.Tags)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChallengeModels.ModelUserProgressionResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists the current user's earned rewards</summary>
        /// <remarks>
        /// <para>Lists rewards earned by the current user, optionally filtered by challenge, goal progression, or status. Supports offset/limit pagination.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:CHALLENGE:REWARD [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>challengeCode: Reward's challenge code</description></item>
        /// <item><description>goalProgressionId: Reward's goal progression id</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Sort list by attributes. 			default value: updatedAt:desc.</description></item>
        /// <item><description>status: User reward status</description></item>
        /// </list>
        /// </remarks>
        // ListMyRewards — Lists the current user's earned rewards
        // GET /challenge/v1/public/namespaces/{namespace}/users/me/rewards
        public async Task<ChallengeModels.ModelListUserRewardsResponse> ListMyRewardsAsync(
            ProgressListMyRewardsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/challenge/v1/public/namespaces/{namespace}/users/me/rewards")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("challengeCode", req.ChallengeCode)
                .WithQueryParamOptional("goalProgressionId", req.GoalProgressionId)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .WithQueryParamOptional("status", req.Status)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChallengeModels.ModelListUserRewardsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Claims the current user's rewards</summary>
        /// <remarks>
        /// <para>Claims pending rewards for the current user from completed challenge goals.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:CHALLENGE:REWARD [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ClaimMyRewards — Claims the current user's rewards
        // POST /challenge/v1/public/namespaces/{namespace}/users/me/rewards/claim
        public async Task<List<ChallengeModels.ModelUserReward>> ClaimMyRewardsAsync(
            ProgressClaimMyRewardsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/challenge/v1/public/namespaces/{namespace}/users/me/rewards/claim")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<ChallengeModels.ModelUserReward>>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminProgressEvaluateRequest — Triggers progression evaluation for users
    // POST /challenge/v1/admin/namespaces/{namespace}/progress/evaluate
    public class AdminProgressEvaluateRequest
    {
        // Required
        public ChallengeModels.ModelEvaluatePlayerProgressionRequest Body { get; }

        // Optional
        public string Namespace { get; set; }
        public List<string> ChallengeCode { get; set; }
        public bool? IncludeOneTimeEvent { get; set; }

        public AdminProgressEvaluateRequest(ChallengeModels.ModelEvaluatePlayerProgressionRequest body)
        {
            Body = body;
        }
    }

    // AdminProgressListFailedGrantsRequest — Lists the rewards whose grant failed
    // GET /challenge/v1/admin/namespaces/{namespace}/rewards/failed-grants
    public class AdminProgressListFailedGrantsRequest
    {
        // Optional
        public string Namespace { get; set; }
        public bool? Ambiguous { get; set; }
        public string ChallengeCode { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string UserId { get; set; }

        public AdminProgressListFailedGrantsRequest()
        {
        }
    }

    // AdminProgressClaimRewardsByUserIdsRequest — Claims rewards for a group of users
    // POST /challenge/v1/admin/namespaces/{namespace}/users/rewards/claim
    public class AdminProgressClaimRewardsByUserIdsRequest
    {
        // Required
        public List<ChallengeModels.ModelClaimUsersRewardsRequest> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminProgressClaimRewardsByUserIdsRequest(List<ChallengeModels.ModelClaimUsersRewardsRequest> body)
        {
            Body = body;
        }
    }

    // AdminProgressClaimRewardsByChallengeCodeRequest — Claims rewards for a user by goal code
    // POST /challenge/v1/admin/namespaces/{namespace}/users/{userId}/challenges/{challengeCode}/rewards/claim
    public class AdminProgressClaimRewardsByChallengeCodeRequest
    {
        // Required
        public string ChallengeCode { get; }
        public string UserId { get; }
        public ChallengeModels.ModelClaimUserRewardsByGoalCodeRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminProgressClaimRewardsByChallengeCodeRequest(string challengeCode, string userId, ChallengeModels.ModelClaimUserRewardsByGoalCodeRequest body)
        {
            ChallengeCode = challengeCode;
            UserId = userId;
            Body = body;
        }
    }

    // AdminProgressUpdateStreakRequest — Fixes the streak of a player
    // PUT /challenge/v1/admin/namespaces/{namespace}/users/{userId}/challenges/{challengeCode}/streak
    public class AdminProgressUpdateStreakRequest
    {
        // Required
        public string ChallengeCode { get; }
        public string UserId { get; }
        public ChallengeModels.ModelFixStreakReq Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminProgressUpdateStreakRequest(string challengeCode, string userId, ChallengeModels.ModelFixStreakReq body)
        {
            ChallengeCode = challengeCode;
            UserId = userId;
            Body = body;
        }
    }

    // AdminProgressListRequest — Lists a user's goal progressions
    // GET /challenge/v1/admin/namespaces/{namespace}/users/{userId}/progress/{challengeCode}
    public class AdminProgressListRequest
    {
        // Required
        public string ChallengeCode { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public DateTime? DateTime { get; set; }
        public string GoalCode { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public List<string> Tags { get; set; }

        public AdminProgressListRequest(string challengeCode, string userId)
        {
            ChallengeCode = challengeCode;
            UserId = userId;
        }
    }

    // AdminProgressListUserRewardsRequest — Lists a user's earned rewards
    // GET /challenge/v1/admin/namespaces/{namespace}/users/{userId}/rewards
    public class AdminProgressListUserRewardsRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public string ChallengeCode { get; set; }
        public string GoalProgressionId { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string SortBy { get; set; }
        public string Status { get; set; }

        public AdminProgressListUserRewardsRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminProgressClaimRewardsRequest — Claims rewards for a user
    // POST /challenge/v1/admin/namespaces/{namespace}/users/{userId}/rewards/claim
    public class AdminProgressClaimRewardsRequest
    {
        // Required
        public string UserId { get; }
        public ChallengeModels.ModelClaimUserRewardsReq Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminProgressClaimRewardsRequest(string userId, ChallengeModels.ModelClaimUserRewardsReq body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminProgressGrantFailedRewardsRequest — Grants the failed rewards of a user again
    // POST /challenge/v1/admin/namespaces/{namespace}/users/{userId}/rewards/regrant
    public class AdminProgressGrantFailedRewardsRequest
    {
        // Required
        public string UserId { get; }
        public ChallengeModels.ModelRegrantRewardsReq Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminProgressGrantFailedRewardsRequest(string userId, ChallengeModels.ModelRegrantRewardsReq body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminProgressCancelFailedRewardsRequest — Resolves failed rewards of a user without granting them
    // POST /challenge/v1/admin/namespaces/{namespace}/users/{userId}/rewards/resolve
    public class AdminProgressCancelFailedRewardsRequest
    {
        // Required
        public string UserId { get; }
        public ChallengeModels.ModelResolveFailedGrantsReq Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminProgressCancelFailedRewardsRequest(string userId, ChallengeModels.ModelResolveFailedGrantsReq body)
        {
            UserId = userId;
            Body = body;
        }
    }


    // AdminProgressResource — admin-scoped progress operations.
    public class AdminProgressResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminProgressResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Triggers progression evaluation for users</summary>
        /// <remarks>
        /// <para>Evaluates progressions for up to 10 users in the specified challenges. Recalculates goal completion status based on current user statistics and activity.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHALLENGE:PROGRESSION [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>challengeCode: Challenge codes to assess, supplied as a comma-separated list.</description></item>
        /// <item><description>includeOneTimeEvent: Include one-time events (e.g. user achievement unlocks, platform linking). Normally this flag should be disabled and is only used to recover from failed one-time event processing.</description></item>
        /// </list>
        /// </remarks>
        // Evaluate — Triggers progression evaluation for users
        // POST /challenge/v1/admin/namespaces/{namespace}/progress/evaluate
        public async Task EvaluateAsync(
            AdminProgressEvaluateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/challenge/v1/admin/namespaces/{namespace}/progress/evaluate")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("challengeCode", req.ChallengeCode)
                .WithQueryParamOptional("includeOneTimeEvent", req.IncludeOneTimeEvent?.ToString().ToLower())
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Lists the rewards whose grant failed</summary>
        /// <remarks>
        /// <para>- Required permission: ADMIN:NAMESPACE:{namespace}:CHALLENGE:REWARD [READ]</para>
        /// <para>Lists the GRANT_FAILED rows of the namespace, oldest update first. A statistic grant that was sent and whose outcome is unknown is flagged ambiguous.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>ambiguous: true: only ambiguous statistic grants, false: only the others</description></item>
        /// <item><description>challengeCode: Only the rewards of this challenge</description></item>
        /// <item><description>limit: Number of results to return, 1 to 100 (a larger value returns 100); 0 is rejected</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>userId: Only the rewards of this user</description></item>
        /// </list>
        /// </remarks>
        // ListFailedGrants — Lists the rewards whose grant failed
        // GET /challenge/v1/admin/namespaces/{namespace}/rewards/failed-grants
        public async Task<ChallengeModels.ModelListFailedGrantsResponse> ListFailedGrantsAsync(
            AdminProgressListFailedGrantsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/challenge/v1/admin/namespaces/{namespace}/rewards/failed-grants")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("ambiguous", req.Ambiguous?.ToString().ToLower())
                .WithQueryParamOptional("challengeCode", req.ChallengeCode)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("userId", req.UserId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChallengeModels.ModelListFailedGrantsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Claims rewards for a group of users</summary>
        /// <remarks>
        /// <para>Claims rewards for a group of users from their completed challenge goals.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHALLENGE:REWARD [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ClaimRewardsByUserIds — Claims rewards for a group of users
        // POST /challenge/v1/admin/namespaces/{namespace}/users/rewards/claim
        public async Task<List<ChallengeModels.ModelClaimUsersRewardsResponse>> ClaimRewardsByUserIdsAsync(
            AdminProgressClaimRewardsByUserIdsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/challenge/v1/admin/namespaces/{namespace}/users/rewards/claim")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<ChallengeModels.ModelClaimUsersRewardsResponse>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Claims rewards for a user by goal code</summary>
        /// <remarks>
        /// <para>Claims rewards for a single user from completed goals within a specific challenge.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHALLENGE:REWARD [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>challengeCode: Unique code identifying the challenge.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // ClaimRewardsByChallengeCode — Claims rewards for a user by goal code
        // POST /challenge/v1/admin/namespaces/{namespace}/users/{userId}/challenges/{challengeCode}/rewards/claim
        public async Task<List<ChallengeModels.ModelUserReward>> ClaimRewardsByChallengeCodeAsync(
            AdminProgressClaimRewardsByChallengeCodeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/challenge/v1/admin/namespaces/{namespace}/users/{userId}/challenges/{challengeCode}/rewards/claim")
                .WithPathParam("challengeCode", req.ChallengeCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<ChallengeModels.ModelUserReward>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Fixes the streak of a player</summary>
        /// <remarks>
        /// <para>- Required permission: ADMIN:NAMESPACE:{namespace}:CHALLENGE:PROGRESSION [UPDATE]</para>
        /// <para>Support tool for a streak challenge: sets the player&amp;#39;s streak (step) in the current run and the cycle of its latest step, and clears a held break. With grantRewards the corrected steps complete and pay (a step paid before is never paid again). Refused with 409 while a recovery of the player is in flight. Every call is audit logged with the admin, the states and the reason.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>challengeCode: Unique code identifying the challenge.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // UpdateStreak — Fixes the streak of a player
        // PUT /challenge/v1/admin/namespaces/{namespace}/users/{userId}/challenges/{challengeCode}/streak
        public async Task<ChallengeModels.ModelFixStreakResponse> UpdateStreakAsync(
            AdminProgressUpdateStreakRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/challenge/v1/admin/namespaces/{namespace}/users/{userId}/challenges/{challengeCode}/streak")
                .WithPathParam("challengeCode", req.ChallengeCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChallengeModels.ModelFixStreakResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists a user's goal progressions</summary>
        /// <remarks>
        /// <para>Lists goal progressions for the specified user within a challenge. Supports filtering by goal code, date, and tags. Supports offset/limit pagination.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHALLENGE:PROGRESSION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>challengeCode: Unique code identifying the challenge.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>dateTime: Specific schedule date time. use RFC3339 format(2006-01-02T15:04:05Z).</description></item>
        /// <item><description>goalCode: Unique code of the goal to filter progressions by.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>tags: Filter goals by tags, comma separated value</description></item>
        /// </list>
        /// </remarks>
        // List — Lists a user's goal progressions
        // GET /challenge/v1/admin/namespaces/{namespace}/users/{userId}/progress/{challengeCode}
        public async Task<ChallengeModels.ModelUserProgressionResponse> ListAsync(
            AdminProgressListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/challenge/v1/admin/namespaces/{namespace}/users/{userId}/progress/{challengeCode}")
                .WithPathParam("challengeCode", req.ChallengeCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("dateTime", req.DateTime?.ToString())
                .WithQueryParamOptional("goalCode", req.GoalCode)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("tags", req.Tags)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChallengeModels.ModelUserProgressionResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists a user's earned rewards</summary>
        /// <remarks>
        /// <para>Lists rewards earned by the specified user, optionally filtered by challenge, goal progression, or status. Supports offset/limit pagination.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHALLENGE:REWARD [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>challengeCode: Reward's challenge code</description></item>
        /// <item><description>goalProgressionId: Reward's goal progression id</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Sort list by attributes. 			default value: updatedAt:desc.</description></item>
        /// <item><description>status: User reward status</description></item>
        /// </list>
        /// </remarks>
        // ListUserRewards — Lists a user's earned rewards
        // GET /challenge/v1/admin/namespaces/{namespace}/users/{userId}/rewards
        public async Task<ChallengeModels.ModelListUserRewardsResponse> ListUserRewardsAsync(
            AdminProgressListUserRewardsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/challenge/v1/admin/namespaces/{namespace}/users/{userId}/rewards")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("challengeCode", req.ChallengeCode)
                .WithQueryParamOptional("goalProgressionId", req.GoalProgressionId)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .WithQueryParamOptional("status", req.Status)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChallengeModels.ModelListUserRewardsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Claims rewards for a user</summary>
        /// <remarks>
        /// <para>Claims pending rewards for the specified user from completed challenge goals.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHALLENGE:REWARD [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // ClaimRewards — Claims rewards for a user
        // POST /challenge/v1/admin/namespaces/{namespace}/users/{userId}/rewards/claim
        public async Task<List<ChallengeModels.ModelUserReward>> ClaimRewardsAsync(
            AdminProgressClaimRewardsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/challenge/v1/admin/namespaces/{namespace}/users/{userId}/rewards/claim")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<ChallengeModels.ModelUserReward>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Grants the failed rewards of a user again</summary>
        /// <remarks>
        /// <para>- Required permission: ADMIN:NAMESPACE:{namespace}:CHALLENGE:REWARD [UPDATE]</para>
        /// <para>Takes the row lease of each reward and runs the claim path. A statistic grant of unknown outcome needs confirmAmbiguous=true. Audit logged.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GrantFailedRewards — Grants the failed rewards of a user again
        // POST /challenge/v1/admin/namespaces/{namespace}/users/{userId}/rewards/regrant
        public async Task<ChallengeModels.ModelRegrantRewardsResponse> GrantFailedRewardsAsync(
            AdminProgressGrantFailedRewardsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/challenge/v1/admin/namespaces/{namespace}/users/{userId}/rewards/regrant")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChallengeModels.ModelRegrantRewardsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Resolves failed rewards of a user without granting them</summary>
        /// <remarks>
        /// <para>- Required permission: ADMIN:NAMESPACE:{namespace}:CHALLENGE:REWARD [UPDATE]</para>
        /// <para>Sets each GRANT_FAILED reward to VOIDED: it is no longer owed, claimed, retried by the grant worker or listed, and is kept by its retention date. Nothing is granted. A reward whose grant is in flight is left as it is (GRANT_IN_PROGRESS); while a claim of the user runs the call is 409 and changes nothing. A grant that was already in flight and succeeds afterwards turns the reward into CLAIMED. In the progress cycle states the cycle of a voided reward counts as claimed. VOIDED is a new value of the reward status. Audit logged with the reason.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // CancelFailedRewards — Resolves failed rewards of a user without granting them
        // POST /challenge/v1/admin/namespaces/{namespace}/users/{userId}/rewards/resolve
        public async Task<ChallengeModels.ModelResolveFailedGrantsResponse> CancelFailedRewardsAsync(
            AdminProgressCancelFailedRewardsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/challenge/v1/admin/namespaces/{namespace}/users/{userId}/rewards/resolve")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChallengeModels.ModelResolveFailedGrantsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}