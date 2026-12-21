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




    // SchedulesListByGoalRequest — Lists schedules for a goal
    // GET /challenge/v1/public/namespaces/{namespace}/challenges/{challengeCode}/goals/{code}/schedules
    public class SchedulesListByGoalRequest
    {
        // Required
        public string ChallengeCode { get; }
        public string Code { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public SchedulesListByGoalRequest(string challengeCode, string code)
        {
            ChallengeCode = challengeCode;
            Code = code;
        }
    }

    // SchedulesListRequest — Lists schedules for a challenge
    // GET /challenge/v1/public/namespaces/{namespace}/challenges/{challengeCode}/schedules
    public class SchedulesListRequest
    {
        // Required
        public string ChallengeCode { get; }

        // Optional
        public string Namespace { get; set; }
        public DateTime? DateTime { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public SchedulesListRequest(string challengeCode)
        {
            ChallengeCode = challengeCode;
        }
    }


    // SchedulesResource — public-scoped schedules operations.
    public class SchedulesResource
    {
        private readonly IAccelByteInstance _sdk;

        public SchedulesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists schedules for a goal</summary>
        /// <remarks>
        /// <para>Lists the schedules for a specific goal within a challenge for the current user. Supports offset/limit pagination.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>challengeCode: Unique code identifying the challenge.</description></item>
        /// <item><description>code: Goal code</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListByGoal — Lists schedules for a goal
        // GET /challenge/v1/public/namespaces/{namespace}/challenges/{challengeCode}/goals/{code}/schedules
        public async Task<ChallengeModels.ModelListScheduleByGoalResponse> ListByGoalAsync(
            SchedulesListByGoalRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/challenge/v1/public/namespaces/{namespace}/challenges/{challengeCode}/goals/{code}/schedules")
                .WithPathParam("challengeCode", req.ChallengeCode)
                .WithPathParam("code", req.Code)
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

            return JsonConvert.DeserializeObject<ChallengeModels.ModelListScheduleByGoalResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists schedules for a challenge</summary>
        /// <remarks>
        /// <para>Lists the schedules for a challenge for the current user. Use the `dateTime` parameter to retrieve schedules before a given time. Supports offset/limit pagination.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>challengeCode: Unique code identifying the challenge.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>dateTime: Use RFC3339 format(2006-01-02T15:04:05Z).</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // List — Lists schedules for a challenge
        // GET /challenge/v1/public/namespaces/{namespace}/challenges/{challengeCode}/schedules
        public async Task<ChallengeModels.ModelListSchedulesResponse> ListAsync(
            SchedulesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/challenge/v1/public/namespaces/{namespace}/challenges/{challengeCode}/schedules")
                .WithPathParam("challengeCode", req.ChallengeCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("dateTime", req.DateTime?.ToString())
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChallengeModels.ModelListSchedulesResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminSchedulesListByGoalRequest — Lists schedules for a goal
    // GET /challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}/goals/{code}/schedules
    public class AdminSchedulesListByGoalRequest
    {
        // Required
        public string ChallengeCode { get; }
        public string Code { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string UserId { get; set; }

        public AdminSchedulesListByGoalRequest(string challengeCode, string code)
        {
            ChallengeCode = challengeCode;
            Code = code;
        }
    }

    // AdminSchedulesListRequest — Lists schedules for a challenge
    // GET /challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}/schedules
    public class AdminSchedulesListRequest
    {
        // Required
        public string ChallengeCode { get; }

        // Optional
        public string Namespace { get; set; }
        public DateTime? DateTime { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string UserId { get; set; }

        public AdminSchedulesListRequest(string challengeCode)
        {
            ChallengeCode = challengeCode;
        }
    }


    // AdminSchedulesResource — admin-scoped schedules operations.
    public class AdminSchedulesResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminSchedulesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists schedules for a goal</summary>
        /// <remarks>
        /// <para>Lists the schedules for a specific goal within a challenge, optionally filtered by user. Supports offset/limit pagination.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>challengeCode: Unique code identifying the challenge.</description></item>
        /// <item><description>code: Goal code</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // ListByGoal — Lists schedules for a goal
        // GET /challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}/goals/{code}/schedules
        public async Task<ChallengeModels.ModelListScheduleByGoalResponse> ListByGoalAsync(
            AdminSchedulesListByGoalRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}/goals/{code}/schedules")
                .WithPathParam("challengeCode", req.ChallengeCode)
                .WithPathParam("code", req.Code)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("userId", req.UserId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChallengeModels.ModelListScheduleByGoalResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists schedules for a challenge</summary>
        /// <remarks>
        /// <para>Lists the schedules for a challenge, optionally filtered by user and by a date cutoff. Use the `dateTime` parameter to retrieve schedules before a given time. Supports offset/limit pagination.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>challengeCode: Unique code identifying the challenge.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>dateTime: Use RFC3339 format(2006-01-02T15:04:05Z).</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // List — Lists schedules for a challenge
        // GET /challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}/schedules
        public async Task<ChallengeModels.ModelListSchedulesResponse> ListAsync(
            AdminSchedulesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/challenge/v1/admin/namespaces/{namespace}/challenges/{challengeCode}/schedules")
                .WithPathParam("challengeCode", req.ChallengeCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("dateTime", req.DateTime?.ToString())
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("userId", req.UserId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ChallengeModels.ModelListSchedulesResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}