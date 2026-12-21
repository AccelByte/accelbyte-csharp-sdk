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
using LeaderboardModels = AccelByte.SDK.Services.Leaderboard.Models;

namespace AccelByte.SDK.Services.Leaderboard
{




    // LeaderboardsGetV1Request — Lists all leaderboard configurations in a namespace
    // GET /leaderboard/v1/public/namespaces/{namespace}/leaderboards
    public class LeaderboardsGetV1Request
    {
        // Optional
        public string Namespace { get; set; }
        public bool? IsArchived { get; set; }
        public bool? IsDeleted { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public LeaderboardsGetV1Request()
        {
        }
    }

    // LeaderboardsCreateRequest — Creates a new leaderboard configuration
    // POST /leaderboard/v1/public/namespaces/{namespace}/leaderboards
    public class LeaderboardsCreateRequest
    {
        // Required
        public LeaderboardModels.ModelsLeaderboardConfigReqV1 Body { get; }

        // Optional
        public string Namespace { get; set; }

        public LeaderboardsCreateRequest(LeaderboardModels.ModelsLeaderboardConfigReqV1 body)
        {
            Body = body;
        }
    }

    // LeaderboardsGetV2Request — Lists all leaderboard configurations in a namespace
    // GET /leaderboard/v2/public/namespaces/{namespace}/leaderboards
    public class LeaderboardsGetV2Request
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public LeaderboardsGetV2Request()
        {
        }
    }

    // LeaderboardsListRequest — Lists all leaderboard configurations in a namespace
    // GET /leaderboard/v3/public/namespaces/{namespace}/leaderboards
    public class LeaderboardsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public bool? IsDeleted { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public LeaderboardsListRequest()
        {
        }
    }

    // LeaderboardsGetRequest — Retrieves a leaderboard configuration by its code
    // GET /leaderboard/v3/public/namespaces/{namespace}/leaderboards/{leaderboardCode}
    public class LeaderboardsGetRequest
    {
        // Required
        public string LeaderboardCode { get; }

        // Optional
        public string Namespace { get; set; }

        public LeaderboardsGetRequest(string leaderboardCode)
        {
            LeaderboardCode = leaderboardCode;
        }
    }


    // LeaderboardsResource — public-scoped leaderboards operations.
    public class LeaderboardsResource
    {
        private readonly IAccelByteInstance _sdk;

        public LeaderboardsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists all leaderboard configurations in a namespace</summary>
        /// <remarks>
        /// <para>Lists all leaderboard configurations in the specified namespace. Use the `limit` and `offset` parameters to paginate results.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>isArchived: Filter for archived leaderboard</description></item>
        /// <item><description>isDeleted: Filter for deleted leaderboard config</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use GetAsync() instead. This is API v1, an older version kept for compatibility.")]
        // GetV1 — Lists all leaderboard configurations in a namespace
        // GET /leaderboard/v1/public/namespaces/{namespace}/leaderboards
        public async Task<LeaderboardModels.ModelsGetAllLeaderboardConfigsPublicRespV1> GetV1Async(
            LeaderboardsGetV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/leaderboard/v1/public/namespaces/{namespace}/leaderboards")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("isArchived", req.IsArchived?.ToString().ToLower())
                .WithQueryParamOptional("isDeleted", req.IsDeleted?.ToString().ToLower())
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LeaderboardModels.ModelsGetAllLeaderboardConfigsPublicRespV1>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a new leaderboard configuration</summary>
        /// <remarks>
        /// <para>Creates a new leaderboard configuration in the specified namespace. The leaderboard code must be lowercase, up to 48 characters, and the name must not exceed 128 characters. Start time must follow RFC 3339 format (for example, `2020-10-02T15:00:00.05Z`). The stat code must reference a valid statistic in the Statistics service. To enable seasonal tracking, set a season period greater than 31 days and configure the reset date (1–31), reset day (0 = Sunday through 6 = Saturday), and reset time in 24-hour HH:MM format (for example, `00:00`).</para>
        /// <para>Required permission: NAMESPACE:{namespace}:LEADERBOARD [CREATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a new leaderboard configuration
        // POST /leaderboard/v1/public/namespaces/{namespace}/leaderboards
        public async Task<LeaderboardModels.ModelsLeaderboardConfigReqV1> CreateAsync(
            LeaderboardsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/leaderboard/v1/public/namespaces/{namespace}/leaderboards")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LeaderboardModels.ModelsLeaderboardConfigReqV1>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists all leaderboard configurations in a namespace</summary>
        /// <remarks>
        /// <para>Lists all leaderboard configurations in the specified namespace. Use the `limit` and `offset` parameters to paginate results.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use GetAsync() instead. This is API v2, an older version kept for compatibility.")]
        // GetV2 — Lists all leaderboard configurations in a namespace
        // GET /leaderboard/v2/public/namespaces/{namespace}/leaderboards
        public async Task<LeaderboardModels.V2GetAllLeaderboardConfigsPublicResp> GetV2Async(
            LeaderboardsGetV2Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/leaderboard/v2/public/namespaces/{namespace}/leaderboards")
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

            return JsonConvert.DeserializeObject<LeaderboardModels.V2GetAllLeaderboardConfigsPublicResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists all leaderboard configurations in a namespace</summary>
        /// <remarks>
        /// <para>Lists all leaderboard configurations in the specified namespace. Use the `limit` and `offset` parameters to paginate results.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>isDeleted: Filter for deleted leaderboard config</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // List — Lists all leaderboard configurations in a namespace
        // GET /leaderboard/v3/public/namespaces/{namespace}/leaderboards
        public async Task<LeaderboardModels.ModelsGetAllLeaderboardConfigsPublicResp> ListAsync(
            LeaderboardsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/leaderboard/v3/public/namespaces/{namespace}/leaderboards")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("isDeleted", req.IsDeleted?.ToString().ToLower())
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LeaderboardModels.ModelsGetAllLeaderboardConfigsPublicResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a leaderboard configuration by its code</summary>
        /// <remarks>
        /// <para>Retrieves the leaderboard configuration identified by the specified code.</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a leaderboard configuration by its code
        // GET /leaderboard/v3/public/namespaces/{namespace}/leaderboards/{leaderboardCode}
        public async Task<LeaderboardModels.ModelsGetLeaderboardConfigPublicResp> GetAsync(
            LeaderboardsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/leaderboard/v3/public/namespaces/{namespace}/leaderboards/{leaderboardCode}")
                .WithPathParam("leaderboardCode", req.LeaderboardCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LeaderboardModels.ModelsGetLeaderboardConfigPublicResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminLeaderboardsListV1Request — Lists all leaderboard configurations in a namespace
    // GET /leaderboard/v1/admin/namespaces/{namespace}/leaderboards
    public class AdminLeaderboardsListV1Request
    {
        // Optional
        public string Namespace { get; set; }
        public bool? IsArchived { get; set; }
        public bool? IsDeleted { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminLeaderboardsListV1Request()
        {
        }
    }

    // AdminLeaderboardsCreateV1Request — Creates a new leaderboard configuration
    // POST /leaderboard/v1/admin/namespaces/{namespace}/leaderboards
    public class AdminLeaderboardsCreateV1Request
    {
        // Required
        public LeaderboardModels.ModelsLeaderboardConfigReqV1 Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminLeaderboardsCreateV1Request(LeaderboardModels.ModelsLeaderboardConfigReqV1 body)
        {
            Body = body;
        }
    }

    // AdminLeaderboardsBulkDeleteV1Request — Deletes leaderboard configurations in bulk
    // POST /leaderboard/v1/admin/namespaces/{namespace}/leaderboards/delete
    public class AdminLeaderboardsBulkDeleteV1Request
    {
        // Required
        public LeaderboardModels.ModelsDeleteBulkLeaderboardsReq Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminLeaderboardsBulkDeleteV1Request(LeaderboardModels.ModelsDeleteBulkLeaderboardsReq body)
        {
            Body = body;
        }
    }

    // AdminLeaderboardsGetV1Request — Retrieves a leaderboard configuration by its code
    // GET /leaderboard/v1/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}
    public class AdminLeaderboardsGetV1Request
    {
        // Required
        public string LeaderboardCode { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminLeaderboardsGetV1Request(string leaderboardCode)
        {
            LeaderboardCode = leaderboardCode;
        }
    }

    // AdminLeaderboardsUpdateV1Request — Updates a leaderboard configuration by its code
    // PUT /leaderboard/v1/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}
    public class AdminLeaderboardsUpdateV1Request
    {
        // Required
        public string LeaderboardCode { get; }
        public LeaderboardModels.ModelsUpdateLeaderboardConfigReqV1 Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminLeaderboardsUpdateV1Request(string leaderboardCode, LeaderboardModels.ModelsUpdateLeaderboardConfigReqV1 body)
        {
            LeaderboardCode = leaderboardCode;
            Body = body;
        }
    }

    // AdminLeaderboardsDeleteV1Request — Deletes a leaderboard configuration by its code
    // DELETE /leaderboard/v1/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}
    public class AdminLeaderboardsDeleteV1Request
    {
        // Required
        public string LeaderboardCode { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminLeaderboardsDeleteV1Request(string leaderboardCode)
        {
            LeaderboardCode = leaderboardCode;
        }
    }

    // AdminLeaderboardsDeletePermanentV1Request — Deletes a leaderboard configuration and all its data permanently
    // DELETE /leaderboard/v1/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/hard
    public class AdminLeaderboardsDeletePermanentV1Request
    {
        // Required
        public string LeaderboardCode { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminLeaderboardsDeletePermanentV1Request(string leaderboardCode)
        {
            LeaderboardCode = leaderboardCode;
        }
    }

    // AdminLeaderboardsListRequest — Lists all leaderboard configurations in a namespace
    // GET /leaderboard/v3/admin/namespaces/{namespace}/leaderboards
    public class AdminLeaderboardsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public bool? IsDeleted { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminLeaderboardsListRequest()
        {
        }
    }

    // AdminLeaderboardsCreateRequest — Creates a new leaderboard configuration
    // POST /leaderboard/v3/admin/namespaces/{namespace}/leaderboards
    public class AdminLeaderboardsCreateRequest
    {
        // Required
        public LeaderboardModels.ModelsLeaderboardConfigReq Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminLeaderboardsCreateRequest(LeaderboardModels.ModelsLeaderboardConfigReq body)
        {
            Body = body;
        }
    }

    // AdminLeaderboardsBulkDeleteRequest — Deletes leaderboard configurations in bulk
    // POST /leaderboard/v3/admin/namespaces/{namespace}/leaderboards/delete
    public class AdminLeaderboardsBulkDeleteRequest
    {
        // Required
        public LeaderboardModels.ModelsDeleteBulkLeaderboardsReq Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminLeaderboardsBulkDeleteRequest(LeaderboardModels.ModelsDeleteBulkLeaderboardsReq body)
        {
            Body = body;
        }
    }

    // AdminLeaderboardsGetRequest — Retrieves a leaderboard configuration by its code
    // GET /leaderboard/v3/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}
    public class AdminLeaderboardsGetRequest
    {
        // Required
        public string LeaderboardCode { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminLeaderboardsGetRequest(string leaderboardCode)
        {
            LeaderboardCode = leaderboardCode;
        }
    }

    // AdminLeaderboardsUpdateRequest — Updates a leaderboard configuration by its code
    // PUT /leaderboard/v3/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}
    public class AdminLeaderboardsUpdateRequest
    {
        // Required
        public string LeaderboardCode { get; }
        public LeaderboardModels.ModelsUpdateLeaderboardConfigReq Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminLeaderboardsUpdateRequest(string leaderboardCode, LeaderboardModels.ModelsUpdateLeaderboardConfigReq body)
        {
            LeaderboardCode = leaderboardCode;
            Body = body;
        }
    }

    // AdminLeaderboardsDeleteRequest — Deletes a leaderboard configuration by its code
    // DELETE /leaderboard/v3/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}
    public class AdminLeaderboardsDeleteRequest
    {
        // Required
        public string LeaderboardCode { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminLeaderboardsDeleteRequest(string leaderboardCode)
        {
            LeaderboardCode = leaderboardCode;
        }
    }

    // AdminLeaderboardsDeletePermanentRequest — Deletes a leaderboard configuration and all its data permanently
    // DELETE /leaderboard/v3/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/hard
    public class AdminLeaderboardsDeletePermanentRequest
    {
        // Required
        public string LeaderboardCode { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminLeaderboardsDeletePermanentRequest(string leaderboardCode)
        {
            LeaderboardCode = leaderboardCode;
        }
    }


    // AdminLeaderboardsResource — admin-scoped leaderboards operations.
    public class AdminLeaderboardsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminLeaderboardsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists all leaderboard configurations in a namespace</summary>
        /// <remarks>
        /// <para>Lists all leaderboard configurations in the specified namespace. Use the `limit` and `offset` parameters to paginate results.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEADERBOARD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>isArchived: Filter for archived leaderboard</description></item>
        /// <item><description>isDeleted: Filter for deleted leaderboard config</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use ListAsync() instead. This is API v1, an older version kept for compatibility.")]
        // ListV1 — Lists all leaderboard configurations in a namespace
        // GET /leaderboard/v1/admin/namespaces/{namespace}/leaderboards
        public async Task<LeaderboardModels.ModelsGetAllLeaderboardConfigsRespV1> ListV1Async(
            AdminLeaderboardsListV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/leaderboard/v1/admin/namespaces/{namespace}/leaderboards")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("isArchived", req.IsArchived?.ToString().ToLower())
                .WithQueryParamOptional("isDeleted", req.IsDeleted?.ToString().ToLower())
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LeaderboardModels.ModelsGetAllLeaderboardConfigsRespV1>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a new leaderboard configuration</summary>
        /// <remarks>
        /// <para>Creates a new leaderboard configuration in the specified namespace. The leaderboard code must be lowercase, up to 48 characters, and the name must not exceed 128 characters. Start time must follow RFC 3339 format (for example, `2020-10-02T15:00:00.05Z`). The stat code must reference a valid statistic in the Statistics service. To enable seasonal tracking, set a season period greater than 31 days and configure the reset date (1–31), reset day (0 = Sunday through 6 = Saturday), and reset time in 24-hour HH:MM format (for example, `00:00`).</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEADERBOARD [CREATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use CreateAsync() instead. This is API v1, an older version kept for compatibility.")]
        // CreateV1 — Creates a new leaderboard configuration
        // POST /leaderboard/v1/admin/namespaces/{namespace}/leaderboards
        public async Task<LeaderboardModels.ModelsLeaderboardConfigReqV1> CreateV1Async(
            AdminLeaderboardsCreateV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/leaderboard/v1/admin/namespaces/{namespace}/leaderboards")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LeaderboardModels.ModelsLeaderboardConfigReqV1>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes leaderboard configurations in bulk</summary>
        /// <remarks>
        /// <para>Deletes leaderboard configurations in a single request. The response lists any configurations that failed to delete along with the reason for each failure.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEADERBOARD [DELETE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use BulkDeleteAsync() instead. This is API v1, an older version kept for compatibility.")]
        // BulkDeleteV1 — Deletes leaderboard configurations in bulk
        // POST /leaderboard/v1/admin/namespaces/{namespace}/leaderboards/delete
        public async Task<LeaderboardModels.ModelsDeleteBulkLeaderboardsResp> BulkDeleteV1Async(
            AdminLeaderboardsBulkDeleteV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/leaderboard/v1/admin/namespaces/{namespace}/leaderboards/delete")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LeaderboardModels.ModelsDeleteBulkLeaderboardsResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a leaderboard configuration by its code</summary>
        /// <remarks>
        /// <para>Retrieves the leaderboard configuration identified by the specified code.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEADERBOARD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use GetAsync() instead. This is API v1, an older version kept for compatibility.")]
        // GetV1 — Retrieves a leaderboard configuration by its code
        // GET /leaderboard/v1/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}
        public async Task<LeaderboardModels.ModelsGetLeaderboardConfigRespV1> GetV1Async(
            AdminLeaderboardsGetV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/leaderboard/v1/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}")
                .WithPathParam("leaderboardCode", req.LeaderboardCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LeaderboardModels.ModelsGetLeaderboardConfigRespV1>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a leaderboard configuration by its code</summary>
        /// <remarks>
        /// <para>Updates the leaderboard configuration identified by the specified code. The name must not exceed 128 characters. Start time must follow RFC 3339 format (for example, `2020-10-02T15:00:00.05Z`). To enable seasonal tracking, set a season period greater than 31 days and configure the reset date (1–31), reset day (0 = Sunday through 6 = Saturday), and reset time in 24-hour HH:MM format (for example, `00:00`).</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEADERBOARD [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use UpdateAsync() instead. This is API v1, an older version kept for compatibility.")]
        // UpdateV1 — Updates a leaderboard configuration by its code
        // PUT /leaderboard/v1/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}
        public async Task<LeaderboardModels.ModelsGetLeaderboardConfigRespV1> UpdateV1Async(
            AdminLeaderboardsUpdateV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/leaderboard/v1/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}")
                .WithPathParam("leaderboardCode", req.LeaderboardCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LeaderboardModels.ModelsGetLeaderboardConfigRespV1>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a leaderboard configuration by its code</summary>
        /// <remarks>
        /// <para>Deletes the leaderboard configuration identified by the specified code.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEADERBOARD [DELETE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use DeleteAsync() instead. This is API v1, an older version kept for compatibility.")]
        // DeleteV1 — Deletes a leaderboard configuration by its code
        // DELETE /leaderboard/v1/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}
        public async Task DeleteV1Async(
            AdminLeaderboardsDeleteV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/leaderboard/v1/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}")
                .WithPathParam("leaderboardCode", req.LeaderboardCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Deletes a leaderboard configuration and all its data permanently</summary>
        /// <remarks>
        /// <para>[Test Facility Only] Permanently deletes the leaderboard configuration and all associated data. Only available in development environments; use the archive operation instead for production use.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEADERBOARD:HARDDELETE [DELETE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use DeletePermanentAsync() instead. This is API v1, an older version kept for compatibility.")]
        // DeletePermanentV1 — Deletes a leaderboard configuration and all its data permanently
        // DELETE /leaderboard/v1/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/hard
        public async Task DeletePermanentV1Async(
            AdminLeaderboardsDeletePermanentV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/leaderboard/v1/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/hard")
                .WithPathParam("leaderboardCode", req.LeaderboardCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Lists all leaderboard configurations in a namespace</summary>
        /// <remarks>
        /// <para>Lists all leaderboard configurations in the specified namespace. Use the `limit` and `offset` parameters to paginate results.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEADERBOARD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>isDeleted: Filter for deleted leaderboard config</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // List — Lists all leaderboard configurations in a namespace
        // GET /leaderboard/v3/admin/namespaces/{namespace}/leaderboards
        public async Task<LeaderboardModels.ModelsGetAllLeaderboardConfigsResp> ListAsync(
            AdminLeaderboardsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/leaderboard/v3/admin/namespaces/{namespace}/leaderboards")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("isDeleted", req.IsDeleted?.ToString().ToLower())
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LeaderboardModels.ModelsGetAllLeaderboardConfigsResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a new leaderboard configuration</summary>
        /// <remarks>
        /// <para>Creates a new leaderboard configuration in the specified namespace. The leaderboard code must be lowercase, up to 48 characters. Requires a name (up to 128 characters); description is optional (up to 2048 characters). Set `allTime` to true to enable all-time rankings, and `descending` to control sort order. The `statCode` must reference a valid statistic in the Statistics service, and `cycleIds` specifies the statistic cycle IDs to track.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEADERBOARD [CREATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a new leaderboard configuration
        // POST /leaderboard/v3/admin/namespaces/{namespace}/leaderboards
        public async Task<LeaderboardModels.ModelsGetLeaderboardConfigResp> CreateAsync(
            AdminLeaderboardsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/leaderboard/v3/admin/namespaces/{namespace}/leaderboards")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LeaderboardModels.ModelsGetLeaderboardConfigResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes leaderboard configurations in bulk</summary>
        /// <remarks>
        /// <para>Deletes leaderboard configurations in a single request. The response lists any configurations that failed to delete along with the reason for each failure.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEADERBOARD [DELETE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkDelete — Deletes leaderboard configurations in bulk
        // POST /leaderboard/v3/admin/namespaces/{namespace}/leaderboards/delete
        public async Task<LeaderboardModels.ModelsDeleteBulkLeaderboardsResp> BulkDeleteAsync(
            AdminLeaderboardsBulkDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/leaderboard/v3/admin/namespaces/{namespace}/leaderboards/delete")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LeaderboardModels.ModelsDeleteBulkLeaderboardsResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a leaderboard configuration by its code</summary>
        /// <remarks>
        /// <para>Retrieves the leaderboard configuration identified by the specified code.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEADERBOARD [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a leaderboard configuration by its code
        // GET /leaderboard/v3/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}
        public async Task<LeaderboardModels.ModelsGetLeaderboardConfigResp> GetAsync(
            AdminLeaderboardsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/leaderboard/v3/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}")
                .WithPathParam("leaderboardCode", req.LeaderboardCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LeaderboardModels.ModelsGetLeaderboardConfigResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a leaderboard configuration by its code</summary>
        /// <remarks>
        /// <para>Updates the leaderboard configuration identified by the specified code. Requires a name (up to 128 characters); description is optional (up to 2048 characters). Set `allTime` to true to enable all-time rankings, and `descending` to control sort order. The `statCode` must reference a valid statistic in the Statistics service, and `cycleIds` specifies the statistic cycle IDs to track.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEADERBOARD [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a leaderboard configuration by its code
        // PUT /leaderboard/v3/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}
        public async Task<LeaderboardModels.ModelsGetLeaderboardConfigResp> UpdateAsync(
            AdminLeaderboardsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/leaderboard/v3/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}")
                .WithPathParam("leaderboardCode", req.LeaderboardCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LeaderboardModels.ModelsGetLeaderboardConfigResp>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a leaderboard configuration by its code</summary>
        /// <remarks>
        /// <para>Deletes the leaderboard configuration identified by the specified code.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEADERBOARD [DELETE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a leaderboard configuration by its code
        // DELETE /leaderboard/v3/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}
        public async Task DeleteAsync(
            AdminLeaderboardsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/leaderboard/v3/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}")
                .WithPathParam("leaderboardCode", req.LeaderboardCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Deletes a leaderboard configuration and all its data permanently</summary>
        /// <remarks>
        /// <para>[Test Facility Only] Permanently deletes the leaderboard configuration and all associated data. Only available in development environments; use the archive operation instead for production use.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEADERBOARD [DELETE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>leaderboardCode: Human-readable unique code identifying the leaderboard. Must be lowercase, up to 48 characters.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // DeletePermanent — Deletes a leaderboard configuration and all its data permanently
        // DELETE /leaderboard/v3/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/hard
        public async Task DeletePermanentAsync(
            AdminLeaderboardsDeletePermanentRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/leaderboard/v3/admin/namespaces/{namespace}/leaderboards/{leaderboardCode}/hard")
                .WithPathParam("leaderboardCode", req.LeaderboardCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

    }
}