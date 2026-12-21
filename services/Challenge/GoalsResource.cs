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




    // GoalsListRequest — Lists goals of a challenge
    // GET /challenge/v1/public/namespaces/{namespace}/challenges/{challengeCode}/goals
    public class GoalsListRequest
    {
        // Required
        public string ChallengeCode { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string SortBy { get; set; }
        public List<string> Tags { get; set; }

        public GoalsListRequest(string challengeCode)
        {
            ChallengeCode = challengeCode;
        }
    }


    // GoalsResource — public-scoped goals operations.
    public class GoalsResource
    {
        private readonly IAccelByteInstance _sdk;

        public GoalsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists goals of a challenge</summary>
        /// <remarks>
        /// <para>Lists the goals defined within the specified challenge. Supports offset/limit pagination.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:CHALLENGE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>challengeCode: Unique code identifying the challenge.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Sort list by attributes. 				default value: updatedAt:desc.</description></item>
        /// <item><description>tags: Filter list by tags</description></item>
        /// </list>
        /// </remarks>
        // List — Lists goals of a challenge
        // GET /challenge/v1/public/namespaces/{namespace}/challenges/{challengeCode}/goals
        public async Task<ChallengeModels.ModelGetGoalsResponse> ListAsync(
            GoalsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/challenge/v1/public/namespaces/{namespace}/challenges/{challengeCode}/goals")
                .WithPathParam("challengeCode", req.ChallengeCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .WithQueryParamOptional("tags", req.Tags)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChallengeModels.ModelGetGoalsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminGoalsListRequest — Lists goals of a challenge
    // GET /challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}/goals
    public class AdminGoalsListRequest
    {
        // Required
        public string ChallengeCode { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string SortBy { get; set; }
        public List<string> Tags { get; set; }

        public AdminGoalsListRequest(string challengeCode)
        {
            ChallengeCode = challengeCode;
        }
    }

    // AdminGoalsCreateRequest — Creates a new goal
    // POST /challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}/goals
    public class AdminGoalsCreateRequest
    {
        // Required
        public string ChallengeCode { get; }
        public ChallengeModels.ModelCreateGoalRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGoalsCreateRequest(string challengeCode, ChallengeModels.ModelCreateGoalRequest body)
        {
            ChallengeCode = challengeCode;
            Body = body;
        }
    }

    // AdminGoalsGetRequest — Retrieves a goal
    // GET /challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}/goals/{code}
    public class AdminGoalsGetRequest
    {
        // Required
        public string ChallengeCode { get; }
        public string Code { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGoalsGetRequest(string challengeCode, string code)
        {
            ChallengeCode = challengeCode;
            Code = code;
        }
    }

    // AdminGoalsUpdateRequest — Updates a goal
    // PUT /challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}/goals/{code}
    public class AdminGoalsUpdateRequest
    {
        // Required
        public string ChallengeCode { get; }
        public string Code { get; }
        public ChallengeModels.ModelUpdateGoalRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGoalsUpdateRequest(string challengeCode, string code, ChallengeModels.ModelUpdateGoalRequest body)
        {
            ChallengeCode = challengeCode;
            Code = code;
            Body = body;
        }
    }

    // AdminGoalsDeleteRequest — Deletes a goal
    // DELETE /challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}/goals/{code}
    public class AdminGoalsDeleteRequest
    {
        // Required
        public string ChallengeCode { get; }
        public string Code { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGoalsDeleteRequest(string challengeCode, string code)
        {
            ChallengeCode = challengeCode;
            Code = code;
        }
    }

    // AdminGoalsMoveToSlotRequest — Move Goal to Another Slot
    // PUT /challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}/goals/{code}/slots
    public class AdminGoalsMoveToSlotRequest
    {
        // Required
        public string ChallengeCode { get; }
        public string Code { get; }
        public ChallengeModels.ModelMoveGoalToSlotRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGoalsMoveToSlotRequest(string challengeCode, string code, ChallengeModels.ModelMoveGoalToSlotRequest body)
        {
            ChallengeCode = challengeCode;
            Code = code;
            Body = body;
        }
    }


    // AdminGoalsResource — admin-scoped goals operations.
    public class AdminGoalsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminGoalsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists goals of a challenge</summary>
        /// <remarks>
        /// <para>Lists the goals defined within the specified challenge. Supports offset/limit pagination.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHALLENGE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>challengeCode: Unique code identifying the challenge.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Sort list by attributes. 			default value: updatedAt:desc.</description></item>
        /// <item><description>tags: Filter list by tags</description></item>
        /// </list>
        /// </remarks>
        // List — Lists goals of a challenge
        // GET /challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}/goals
        public async Task<ChallengeModels.ModelGetGoalsResponse> ListAsync(
            AdminGoalsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}/goals")
                .WithPathParam("challengeCode", req.ChallengeCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .WithQueryParamOptional("tags", req.Tags)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChallengeModels.ModelGetGoalsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a new goal</summary>
        /// <remarks>
        /// <para>Creates a new goal within the specified challenge. Goals define a set of completion criteria players must meet to earn rewards. Each group contains predicates that track player progression by statistic, achievement, account event, or entitlement; groups within a goal use OR logic. A challenge supports up to 100 goals. Adding a goal to a TIED challenge may affect existing user progress.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHALLENGE [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>challengeCode: Unique code identifying the challenge to add the goal to.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a new goal
        // POST /challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}/goals
        public async Task<ChallengeModels.ModelGoalResponse> CreateAsync(
            AdminGoalsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}/goals")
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

            return JsonConvert.DeserializeObject<ChallengeModels.ModelGoalResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a goal</summary>
        /// <remarks>
        /// <para>Retrieves the details of a specific goal within a challenge.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHALLENGE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>challengeCode: Unique code identifying the challenge.</description></item>
        /// <item><description>code: Goal code</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a goal
        // GET /challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}/goals/{code}
        public async Task<ChallengeModels.ModelGoalResponse> GetAsync(
            AdminGoalsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}/goals/{code}")
                .WithPathParam("challengeCode", req.ChallengeCode)
                .WithPathParam("code", req.Code)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChallengeModels.ModelGoalResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a goal</summary>
        /// <remarks>
        /// <para>Updates the configuration of an existing goal within a challenge. Modifiable fields include name, description, schedule, criteria groups, rewards, tags, and active status.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHALLENGE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>challengeCode: Unique code identifying the challenge.</description></item>
        /// <item><description>code: Goal code</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a goal
        // PUT /challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}/goals/{code}
        public async Task<ChallengeModels.ModelGoalResponse> UpdateAsync(
            AdminGoalsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}/goals/{code}")
                .WithPathParam("challengeCode", req.ChallengeCode)
                .WithPathParam("code", req.Code)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChallengeModels.ModelGoalResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a goal</summary>
        /// <remarks>
        /// <para>Deletes the specified goal from the challenge. Deleting a goal from a TIED challenge may affect or delete existing user progress data, which takes effect at the next evaluation cycle.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHALLENGE [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>challengeCode: Unique code identifying the challenge.</description></item>
        /// <item><description>code: Goal code</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a goal
        // DELETE /challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}/goals/{code}
        public async Task DeleteAsync(
            AdminGoalsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}/goals/{code}")
                .WithPathParam("challengeCode", req.ChallengeCode)
                .WithPathParam("code", req.Code)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Move Goal to Another Slot</summary>
        /// <remarks>
        /// <para>- Required permission: ADMIN:NAMESPACE:{namespace}:CHALLENGE [UPDATE]</para>
        /// <para>Moves a goal to a target slot in a FIXED or non-per-rotation RANDOMIZED challenge with repeatAfter set.</para>
        /// <para>slotIndex is 0-based and must be in [0, repeatAfter-1].</para>
        /// <para>Pass slotIndex = -1 to remove the goal from all slots; it will no longer appear in future rounds.</para>
        /// <para>TemplateSlots and all non-finished schedule documents are updated immediately.</para>
        /// <para>The currently active schedule document for the affected slot is skipped to avoid</para>
        /// <para>disrupting in-progress user progressions; the change takes effect from the next round.</para>
        /// <para>Finished (past) schedule documents are never modified.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>challengeCode: challenge code</description></item>
        /// <item><description>code: goal code</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // MoveToSlot — Move Goal to Another Slot
        // PUT /challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}/goals/{code}/slots
        public async Task MoveToSlotAsync(
            AdminGoalsMoveToSlotRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}/goals/{code}/slots")
                .WithPathParam("challengeCode", req.ChallengeCode)
                .WithPathParam("code", req.Code)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

    }
}