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
using MatchmakingModels = AccelByte.SDK.Services.Matchmaking.Models;

namespace AccelByte.SDK.Services.Matchmaking
{




    // MatchPoolsGetMetricRequest — Retrieves metrics for a match pool
    // GET /match2/v1/namespaces/{namespace}/match-pools/{pool}/metrics
    public class MatchPoolsGetMetricRequest
    {
        // Required
        public string Pool { get; }

        // Optional
        public string Namespace { get; set; }

        public MatchPoolsGetMetricRequest(string pool)
        {
            Pool = pool;
        }
    }

    // MatchPoolsGetUserMetricRequest — Retrieves player metrics for a match pool
    // GET /match2/v1/public/namespaces/{namespace}/match-pools/{pool}/metrics/player
    public class MatchPoolsGetUserMetricRequest
    {
        // Required
        public string Pool { get; }

        // Optional
        public string Namespace { get; set; }

        public MatchPoolsGetUserMetricRequest(string pool)
        {
            Pool = pool;
        }
    }


    // MatchPoolsResource — public-scoped match-pools operations.
    public class MatchPoolsResource
    {
        private readonly IAccelByteInstance _sdk;

        public MatchPoolsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves metrics for a match pool</summary>
        /// <remarks>
        /// <para>Returns metrics for the specified match pool. The result includes queueTime in seconds.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:MATCHMAKING:POOL:METRICS [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>pool: Name of the match pool</description></item>
        /// </list>
        /// </remarks>
        // GetMetric — Retrieves metrics for a match pool
        // GET /match2/v1/namespaces/{namespace}/match-pools/{pool}/metrics
        public async Task<MatchmakingModels.ApiTicketMetricResultRecord> GetMetricAsync(
            MatchPoolsGetMetricRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/match2/v1/namespaces/{namespace}/match-pools/{pool}/metrics")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("pool", req.Pool)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<MatchmakingModels.ApiTicketMetricResultRecord>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves player metrics for a match pool</summary>
        /// <remarks>
        /// <para>Returns player metrics for the specified match pool.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:MATCHMAKING:POOL:METRICS [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>pool: Name of the match pool</description></item>
        /// </list>
        /// </remarks>
        // GetUserMetric — Retrieves player metrics for a match pool
        // GET /match2/v1/public/namespaces/{namespace}/match-pools/{pool}/metrics/player
        public async Task<MatchmakingModels.ApiPlayerMetricRecord> GetUserMetricAsync(
            MatchPoolsGetUserMetricRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/match2/v1/public/namespaces/{namespace}/match-pools/{pool}/metrics/player")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("pool", req.Pool)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<MatchmakingModels.ApiPlayerMetricRecord>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminMatchPoolsListRequest — Lists match pools in the namespace
    // GET /match2/v1/namespaces/{namespace}/match-pools
    public class AdminMatchPoolsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public string Name { get; set; }
        public long? Offset { get; set; }

        public AdminMatchPoolsListRequest()
        {
        }
    }

    // AdminMatchPoolsCreateRequest — Creates a match pool
    // POST /match2/v1/namespaces/{namespace}/match-pools
    public class AdminMatchPoolsCreateRequest
    {
        // Required
        public MatchmakingModels.ApiMatchPool Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminMatchPoolsCreateRequest(MatchmakingModels.ApiMatchPool body)
        {
            Body = body;
        }
    }

    // AdminMatchPoolsGetRequest — Retrieves details for a match pool
    // GET /match2/v1/namespaces/{namespace}/match-pools/{pool}
    public class AdminMatchPoolsGetRequest
    {
        // Required
        public string Pool { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminMatchPoolsGetRequest(string pool)
        {
            Pool = pool;
        }
    }

    // AdminMatchPoolsUpdateRequest — Updates a match pool
    // PUT /match2/v1/namespaces/{namespace}/match-pools/{pool}
    public class AdminMatchPoolsUpdateRequest
    {
        // Required
        public string Pool { get; }
        public MatchmakingModels.ApiMatchPoolConfig Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminMatchPoolsUpdateRequest(string pool, MatchmakingModels.ApiMatchPoolConfig body)
        {
            Pool = pool;
            Body = body;
        }
    }

    // AdminMatchPoolsDeleteRequest — Deletes a match pool
    // DELETE /match2/v1/namespaces/{namespace}/match-pools/{pool}
    public class AdminMatchPoolsDeleteRequest
    {
        // Required
        public string Pool { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminMatchPoolsDeleteRequest(string pool)
        {
            Pool = pool;
        }
    }

    // AdminMatchPoolsCreateErrorMetricRequest — Records an external flow failure metric for a match pool
    // POST /match2/v1/namespaces/{namespace}/match-pools/{pool}/metrics/external-failure
    public class AdminMatchPoolsCreateErrorMetricRequest
    {
        // Required
        public string Pool { get; }
        public MatchmakingModels.ApiExternalFailureMetricRecord Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminMatchPoolsCreateErrorMetricRequest(string pool, MatchmakingModels.ApiExternalFailureMetricRecord body)
        {
            Pool = pool;
            Body = body;
        }
    }

    // AdminMatchPoolsGetUserMetricRequest — Retrieves player metrics for a match pool
    // GET /match2/v1/namespaces/{namespace}/match-pools/{pool}/metrics/player
    public class AdminMatchPoolsGetUserMetricRequest
    {
        // Required
        public string Pool { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminMatchPoolsGetUserMetricRequest(string pool)
        {
            Pool = pool;
        }
    }

    // AdminMatchPoolsListTicketsRequest — Retrieves tickets in the queue for a match pool
    // GET /match2/v1/namespaces/{namespace}/match-pools/{pool}/tickets
    public class AdminMatchPoolsListTicketsRequest
    {
        // Required
        public string Pool { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminMatchPoolsListTicketsRequest(string pool)
        {
            Pool = pool;
        }
    }


    // AdminMatchPoolsResource — admin-scoped match-pools operations.
    public class AdminMatchPoolsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminMatchPoolsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists match pools in the namespace</summary>
        /// <remarks>
        /// <para>Lists matchmaking pools in the namespace. Pagination is offset-based using the limit and offset query parameters.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:MATCHMAKING:POOL [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>name: Match Pool name</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // List — Lists match pools in the namespace
        // GET /match2/v1/namespaces/{namespace}/match-pools
        public async Task<MatchmakingModels.ApiListMatchPoolsResponse> ListAsync(
            AdminMatchPoolsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/match2/v1/namespaces/{namespace}/match-pools")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("name", req.Name)
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<MatchmakingModels.ApiListMatchPoolsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a match pool</summary>
        /// <remarks>
        /// <para>Creates a new matchmaking pool.</para>
        /// <para>A pool operates independently of other pools — tickets only match with other tickets in the same pool. Each pool has its own matchmaking rules and logic.</para>
        /// <para>`ticket_expiration_seconds` and `backfill_ticket_expiration_seconds` default to 300 seconds (5 minutes) if not provided.</para>
        /// <para>Match Function specifies the name of the match logic server that matchmaking refers to. By default, "default" and "basic" are available. Match Function serves as the reference value for Match Function Overrides when not explicitly set.</para>
        /// <para>To use the matchmaking service default match logic, specify it in match_function_overrides. Example:</para>
        /// <para>{</para>
        /// <para>"match_function": "custom",</para>
        /// <para>"match_function_overrides": {</para>
        /// <para>"validation": ["default","custom"],</para>
        /// <para>"make_matches": "default"</para>
        /// <para>}</para>
        /// <para>}</para>
        /// <para>Required permission: NAMESPACE:{namespace}:MATCHMAKING:POOL [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a match pool
        // POST /match2/v1/namespaces/{namespace}/match-pools
        public async Task CreateAsync(
            AdminMatchPoolsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/match2/v1/namespaces/{namespace}/match-pools")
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

        /// <summary>Retrieves details for a match pool</summary>
        /// <remarks>
        /// <para>Returns configuration and details for the specified match pool.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:MATCHMAKING:POOL [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>pool: Name of the match pool</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves details for a match pool
        // GET /match2/v1/namespaces/{namespace}/match-pools/{pool}
        public async Task<MatchmakingModels.ApiMatchPool> GetAsync(
            AdminMatchPoolsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/match2/v1/namespaces/{namespace}/match-pools/{pool}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("pool", req.Pool)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<MatchmakingModels.ApiMatchPool>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a match pool</summary>
        /// <remarks>
        /// <para>Updates an existing matchmaking pool.</para>
        /// <para>ticket_expiration_seconds and backfill_ticket_expiration_seconds default to 300 seconds (5 minutes) if not provided.</para>
        /// <para>Match Function specifies the name of the match logic server that matchmaking refers to. By default, "default" and "basic" are available. Match Function serves as the reference value for Match Function Overrides when not explicitly set.</para>
        /// <para>To use the matchmaking service default match logic, specify it in match_function_overrides. Example:</para>
        /// <para>{</para>
        /// <para>"match_function": "custom",</para>
        /// <para>"match_function_overrides": {</para>
        /// <para>"validation": ["default","custom"],</para>
        /// <para>"make_matches": "default"</para>
        /// <para>}</para>
        /// <para>}</para>
        /// <para>Required permission: NAMESPACE:{namespace}:MATCHMAKING:POOL [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>pool: Name of the match pool</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a match pool
        // PUT /match2/v1/namespaces/{namespace}/match-pools/{pool}
        public async Task<MatchmakingModels.ApiMatchPool> UpdateAsync(
            AdminMatchPoolsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/match2/v1/namespaces/{namespace}/match-pools/{pool}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("pool", req.Pool)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<MatchmakingModels.ApiMatchPool>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a match pool</summary>
        /// <remarks>
        /// <para>Deletes an existing matchmaking pool.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:MATCHMAKING:POOL [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>pool: Name of the match pool</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a match pool
        // DELETE /match2/v1/namespaces/{namespace}/match-pools/{pool}
        public async Task DeleteAsync(
            AdminMatchPoolsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/match2/v1/namespaces/{namespace}/match-pools/{pool}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("pool", req.Pool)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Records an external flow failure metric for a match pool</summary>
        /// <remarks>
        /// <para>Records metrics for an external flow failure in the specified match pool.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:MATCHMAKING:POOL:METRICS [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>pool: Name of the match pool</description></item>
        /// </list>
        /// </remarks>
        // CreateErrorMetric — Records an external flow failure metric for a match pool
        // POST /match2/v1/namespaces/{namespace}/match-pools/{pool}/metrics/external-failure
        public async Task CreateErrorMetricAsync(
            AdminMatchPoolsCreateErrorMetricRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/match2/v1/namespaces/{namespace}/match-pools/{pool}/metrics/external-failure")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("pool", req.Pool)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves player metrics for a match pool</summary>
        /// <remarks>
        /// <para>Returns player metrics for the specified match pool.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:MATCHMAKING:POOL:METRICS [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>pool: Name of the match pool</description></item>
        /// </list>
        /// </remarks>
        // GetUserMetric — Retrieves player metrics for a match pool
        // GET /match2/v1/namespaces/{namespace}/match-pools/{pool}/metrics/player
        public async Task<MatchmakingModels.ApiPlayerMetricRecord> GetUserMetricAsync(
            AdminMatchPoolsGetUserMetricRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/match2/v1/namespaces/{namespace}/match-pools/{pool}/metrics/player")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("pool", req.Pool)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<MatchmakingModels.ApiPlayerMetricRecord>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves tickets in the queue for a match pool</summary>
        /// <remarks>
        /// <para>Retrieves the current tickets in the matchmaking queue for a match pool. Returns the count and details for each queued ticket. Pagination is offset-based using the limit and offset query parameters.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:MATCHMAKING:POOL:TICKETS [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>pool: Name of the match pool</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListTickets — Retrieves tickets in the queue for a match pool
        // GET /match2/v1/namespaces/{namespace}/match-pools/{pool}/tickets
        public async Task<MatchmakingModels.ApiListMatchPoolTicketsResponse> ListTicketsAsync(
            AdminMatchPoolsListTicketsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/match2/v1/namespaces/{namespace}/match-pools/{pool}/tickets")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("pool", req.Pool)
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<MatchmakingModels.ApiListMatchPoolTicketsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}