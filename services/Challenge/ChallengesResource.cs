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




    // ChallengesListRequest — Lists challenges in the namespace
    // GET /challenge/v1/public/namespaces/{namespace}/challenges
    public class ChallengesListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string Keyword { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string SortBy { get; set; }
        public string Status { get; set; }
        public List<string> Tags { get; set; }

        public ChallengesListRequest()
        {
        }
    }


    // ChallengesResource — public-scoped challenges operations.
    public class ChallengesResource
    {
        private readonly IAccelByteInstance _sdk;

        public ChallengesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists challenges in the namespace</summary>
        /// <remarks>
        /// <para>Lists challenges available in the namespace. Supports filtering by code keyword, status, and tags. Supports offset/limit pagination.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:CHALLENGE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>keyword: Filter challenges by code with likes behavior</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Sort list by attributes. 			default value: updatedAt:desc.</description></item>
        /// <item><description>status: Challenge status</description></item>
        /// <item><description>tags: Filter challenges by tags, comma separated value</description></item>
        /// </list>
        /// </remarks>
        // List — Lists challenges in the namespace
        // GET /challenge/v1/public/namespaces/{namespace}/challenges
        public async Task<ChallengeModels.ModelListChallengeResponse> ListAsync(
            ChallengesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/challenge/v1/public/namespaces/{namespace}/challenges")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("keyword", req.Keyword)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .WithQueryParamOptional("status", req.Status)
                .WithQueryParamOptional("tags", req.Tags)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChallengeModels.ModelListChallengeResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminChallengesListRequest — Lists challenges in the namespace
    // GET /challenge/v1/admin/namespaces/{namespace}/challenges
    public class AdminChallengesListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string Keyword { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string SortBy { get; set; }
        public string Status { get; set; }
        public List<string> Tags { get; set; }

        public AdminChallengesListRequest()
        {
        }
    }

    // AdminChallengesCreateRequest — Creates a new challenge
    // POST /challenge/v1/admin/namespaces/{namespace}/challenges
    public class AdminChallengesCreateRequest
    {
        // Required
        public ChallengeModels.ModelCreateChallengeRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminChallengesCreateRequest(ChallengeModels.ModelCreateChallengeRequest body)
        {
            Body = body;
        }
    }

    // AdminChallengesListActiveRequest — Lists a user's active challenges
    // GET /challenge/v1/admin/namespaces/{namespace}/challenges/users/{userId}
    public class AdminChallengesListActiveRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminChallengesListActiveRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminChallengesGetRequest — Retrieves a challenge by code
    // GET /challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}
    public class AdminChallengesGetRequest
    {
        // Required
        public string ChallengeCode { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminChallengesGetRequest(string challengeCode)
        {
            ChallengeCode = challengeCode;
        }
    }

    // AdminChallengesUpdateRequest — Updates a challenge
    // PUT /challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}
    public class AdminChallengesUpdateRequest
    {
        // Required
        public string ChallengeCode { get; }
        public ChallengeModels.ModelUpdateChallengeRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminChallengesUpdateRequest(string challengeCode, ChallengeModels.ModelUpdateChallengeRequest body)
        {
            ChallengeCode = challengeCode;
            Body = body;
        }
    }

    // AdminChallengesDeleteRequest — Deletes a challenge
    // DELETE /challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}
    public class AdminChallengesDeleteRequest
    {
        // Required
        public string ChallengeCode { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminChallengesDeleteRequest(string challengeCode)
        {
            ChallengeCode = challengeCode;
        }
    }

    // AdminChallengesListPeriodsRequest — Lists rotation periods of a challenge
    // GET /challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}/periods
    public class AdminChallengesListPeriodsRequest
    {
        // Required
        public string ChallengeCode { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminChallengesListPeriodsRequest(string challengeCode)
        {
            ChallengeCode = challengeCode;
        }
    }

    // AdminChallengesRandomizeRequest — Triggers goal randomization for a challenge
    // POST /challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}/randomize
    public class AdminChallengesRandomizeRequest
    {
        // Required
        public string ChallengeCode { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminChallengesRandomizeRequest(string challengeCode)
        {
            ChallengeCode = challengeCode;
        }
    }

    // AdminChallengesGetSlotsRequest — Get Challenge Slots
    // GET /challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}/slots
    public class AdminChallengesGetSlotsRequest
    {
        // Required
        public string ChallengeCode { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminChallengesGetSlotsRequest(string challengeCode)
        {
            ChallengeCode = challengeCode;
        }
    }

    // AdminChallengesDeleteTiedRequest — Deletes a tied challenge and all related data
    // DELETE /challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}/tied
    public class AdminChallengesDeleteTiedRequest
    {
        // Required
        public string ChallengeCode { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? SafeDelete { get; set; }

        public AdminChallengesDeleteTiedRequest(string challengeCode)
        {
            ChallengeCode = challengeCode;
        }
    }

    // AdminChallengesUpdateTiedScheduleRequest — Updates the schedule of a tied challenge
    // PUT /challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}/tied/schedule
    public class AdminChallengesUpdateTiedScheduleRequest
    {
        // Required
        public string ChallengeCode { get; }
        public ChallengeModels.ModelUpdateChallengeScheduleRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminChallengesUpdateTiedScheduleRequest(string challengeCode, ChallengeModels.ModelUpdateChallengeScheduleRequest body)
        {
            ChallengeCode = challengeCode;
            Body = body;
        }
    }


    // AdminChallengesResource — admin-scoped challenges operations.
    public class AdminChallengesResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminChallengesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists challenges in the namespace</summary>
        /// <remarks>
        /// <para>Lists available challenges in the namespace, optionally filtered by code keyword, status, or tags. Supports cursor-based pagination via the `paging` field.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHALLENGE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>keyword: Filter challenges by code with likes behavior</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Sort list by attributes. 			default value: updatedAt:desc.</description></item>
        /// <item><description>status: Challenge status</description></item>
        /// <item><description>tags: Filter challenges by tags, comma separated value</description></item>
        /// </list>
        /// </remarks>
        // List — Lists challenges in the namespace
        // GET /challenge/v1/admin/namespaces/{namespace}/challenges
        public async Task<ChallengeModels.ModelListChallengeResponse> ListAsync(
            AdminChallengesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/challenge/v1/admin/namespaces/{namespace}/challenges")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("keyword", req.Keyword)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .WithQueryParamOptional("status", req.Status)
                .WithQueryParamOptional("tags", req.Tags)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChallengeModels.ModelListChallengeResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a new challenge</summary>
        /// <remarks>
        /// <para>Creates a new challenge in the namespace. A challenge is a collection of goals that players can complete on a configurable schedule.</para>
        /// <para>The code must use only lowercase letters, numbers, and hyphens, starting and ending with a letter. Rotation (DAILY, WEEKLY, MONTHLY, NONE) controls how often the active goal set changes. Assignment rule (FIXED, RANDOMIZED, UNSCHEDULED, CUSTOM) controls how the challenge distributes goals to users. To configure a challenge that never ends, omit both `endDate` and `endAfter`.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHALLENGE [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a new challenge
        // POST /challenge/v1/admin/namespaces/{namespace}/challenges
        public async Task<ChallengeModels.ModelChallengeResponse> CreateAsync(
            AdminChallengesCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/challenge/v1/admin/namespaces/{namespace}/challenges")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChallengeModels.ModelChallengeResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists a user's active challenges</summary>
        /// <remarks>
        /// <para>Lists the active challenges in which the specified user is currently participating. Supports offset/limit pagination.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHALLENGE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListActive — Lists a user's active challenges
        // GET /challenge/v1/admin/namespaces/{namespace}/challenges/users/{userId}
        public async Task<ChallengeModels.ModelListChallengeResponse> ListActiveAsync(
            AdminChallengesListActiveRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/challenge/v1/admin/namespaces/{namespace}/challenges/users/{userId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChallengeModels.ModelListChallengeResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a challenge by code</summary>
        /// <remarks>
        /// <para>Retrieves the details of the specified challenge by its code.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHALLENGE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>challengeCode: The code of the challenge data to get</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a challenge by code
        // GET /challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}
        public async Task<ChallengeModels.ModelChallengeResponse> GetAsync(
            AdminChallengesGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}")
                .WithPathParam("challengeCode", req.ChallengeCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChallengeModels.ModelChallengeResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a challenge</summary>
        /// <remarks>
        /// <para>Updates the configuration of an existing challenge. Modifiable fields include name, description, schedule dates, rotation, assignment rule, goal visibility, reset configuration, and tags. The challenge code is immutable.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHALLENGE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>challengeCode: The code of the challenge data to update</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a challenge
        // PUT /challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}
        public async Task<ChallengeModels.ModelChallengeResponse> UpdateAsync(
            AdminChallengesUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}")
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

            return JsonConvert.DeserializeObject<ChallengeModels.ModelChallengeResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a challenge</summary>
        /// <remarks>
        /// <para>Deletes the specified challenge and all its associated goals and schedules.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHALLENGE [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>challengeCode: Unique code identifying the challenge to delete.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a challenge
        // DELETE /challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}
        public async Task DeleteAsync(
            AdminChallengesDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}")
                .WithPathParam("challengeCode", req.ChallengeCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Lists rotation periods of a challenge</summary>
        /// <remarks>
        /// <para>Lists the rotation periods for the specified challenge. Supports offset/limit pagination.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHALLENGE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>challengeCode: Unique code identifying the challenge.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListPeriods — Lists rotation periods of a challenge
        // GET /challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}/periods
        public async Task<ChallengeModels.ModelListPeriodsResponse> ListPeriodsAsync(
            AdminChallengesListPeriodsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}/periods")
                .WithPathParam("challengeCode", req.ChallengeCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChallengeModels.ModelListPeriodsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Triggers goal randomization for a challenge</summary>
        /// <remarks>
        /// <para>Executes a randomized goal schedule assignment for a challenge that uses the RANDOMIZED assignment rule with `randomizedPerRotation` set to true.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHALLENGE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>challengeCode: Unique code identifying the challenge to randomize.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Randomize — Triggers goal randomization for a challenge
        // POST /challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}/randomize
        public async Task<List<ChallengeModels.ModelSchedule>> RandomizeAsync(
            AdminChallengesRandomizeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}/randomize")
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

            return JsonConvert.DeserializeObject<List<ChallengeModels.ModelSchedule>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Get Challenge Slots</summary>
        /// <remarks>
        /// <para>- Required permission: ADMIN:NAMESPACE:{namespace}:CHALLENGE [READ]</para>
        /// <para>Returns the slot configuration for a FIXED or RANDOMIZED (non-per-rotation) assignment challenge.</para>
        /// <para>For repeating challenges (repeatAfter set), the response contains two separate fields:</para>
        /// <para>  - templateSlots: the authoritative future configuration from TemplateSlots (goals only, no timing).</para>
        /// <para>  - currentRound: the actual running state of the current (or nearest) round (goals + startTime/endTime from schedule documents).</para>
        /// <para>These two may differ when a slot move was deferred because the target slot was active.</para>
        /// <para>For non-repeating challenges, only currentRound is returned (templateSlots is absent).</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>challengeCode: challenge code</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetSlots — Get Challenge Slots
        // GET /challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}/slots
        public async Task<ChallengeModels.ModelGetSlotsResponse> GetSlotsAsync(
            AdminChallengesGetSlotsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}/slots")
                .WithPathParam("challengeCode", req.ChallengeCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChallengeModels.ModelGetSlotsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a tied challenge and all related data</summary>
        /// <remarks>
        /// <para>Deletes a TIED challenge along with all related data, including goals, schedules, and player progressions.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHALLENGE [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>challengeCode: Unique code identifying the tied challenge to delete.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>safeDelete: Since the early goal progress data does not include the namespace, it may lead to accidental deletion. If you want to safely delete this data, please set it to true, and it will check whether have conflict data.</description></item>
        /// </list>
        /// </remarks>
        // DeleteTied — Deletes a tied challenge and all related data
        // DELETE /challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}/tied
        public async Task DeleteTiedAsync(
            AdminChallengesDeleteTiedRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}/tied")
                .WithPathParam("challengeCode", req.ChallengeCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("safeDelete", req.SafeDelete?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Updates the schedule of a tied challenge</summary>
        /// <remarks>
        /// <para>Updates the schedule for a TIED challenge. Supported actions are STOP (retires the challenge) and `ACCELERATE` (advances the end time; not applicable to challenges with `endAfter` set).</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CHALLENGE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>challengeCode: Unique code identifying the tied challenge to update.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateTiedSchedule — Updates the schedule of a tied challenge
        // PUT /challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}/tied/schedule
        public async Task<ChallengeModels.ModelChallengeResponse> UpdateTiedScheduleAsync(
            AdminChallengesUpdateTiedScheduleRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}/tied/schedule")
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

            return JsonConvert.DeserializeObject<ChallengeModels.ModelChallengeResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}