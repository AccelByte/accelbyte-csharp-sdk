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
using IamModels = AccelByte.SDK.Services.Iam.Models;

namespace AccelByte.SDK.Services.Iam
{





    // AdminBansListRequest — Lists all available ban types
    // GET /iam/v3/admin/bans
    public class AdminBansListRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminBansListRequest()
        {
        }
    }

    // AdminBansListReasonsRequest — Lists all available ban reasons
    // GET /iam/v3/admin/bans/reasons
    public class AdminBansListReasonsRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminBansListReasonsRequest()
        {
        }
    }

    // AdminBansListBannedUsersRequest — Lists users filtered by ban type
    // GET /iam/v3/admin/namespaces/{namespace}/bans/users
    public class AdminBansListBannedUsersRequest
    {
        // Optional
        public string Namespace { get; set; }
        public bool? ActiveOnly { get; set; }
        public string BanType { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminBansListBannedUsersRequest()
        {
        }
    }

    // AdminBansBulkBanUsersRequest — Applies a ban to the specified users
    // POST /iam/v3/admin/namespaces/{namespace}/bans/users
    public class AdminBansBulkBanUsersRequest
    {
        // Required
        public IamModels.ModelBulkBanCreateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminBansBulkBanUsersRequest(IamModels.ModelBulkBanCreateRequest body)
        {
            Body = body;
        }
    }

    // AdminBansBulkUnbanUsersRequest — Removes bans from users in bulk
    // PATCH /iam/v3/admin/namespaces/{namespace}/bans/users/disabled
    public class AdminBansBulkUnbanUsersRequest
    {
        // Required
        public IamModels.ModelBulkUnbanCreateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminBansBulkUnbanUsersRequest(IamModels.ModelBulkUnbanCreateRequest body)
        {
            Body = body;
        }
    }

    // AdminBansListTypesRequest — Lists ban types available in a namespace
    // GET /iam/v3/admin/namespaces/{namespace}/bantypes
    public class AdminBansListTypesRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminBansListTypesRequest()
        {
        }
    }


    // AdminBansResource — admin-scoped bans operations.
    public class AdminBansResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminBansResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists all available ban types</summary>
        /// <remarks>
        /// <para>Ban type is the code available for ban assignment, applicable globally for any namespace.</para>
        /// <para>Required permission: ADMIN:BAN [READ]</para>
        /// </remarks>
        // List — Lists all available ban types
        // GET /iam/v3/admin/bans
        public async Task<IamModels.AccountcommonBans> ListAsync(
            AdminBansListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/bans")
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.AccountcommonBans>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists all available ban reasons</summary>
        /// <remarks>
        /// <para>Ban reasons is the code available to justify ban assignment, applicable globally for any namespace.</para>
        /// <para>Required permission: ADMIN:BAN [READ]</para>
        /// </remarks>
        // ListReasons — Lists all available ban reasons
        // GET /iam/v3/admin/bans/reasons
        public async Task<IamModels.AccountcommonBanReasons> ListReasonsAsync(
            AdminBansListReasonsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/bans/reasons")
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.AccountcommonBanReasons>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists users filtered by ban type</summary>
        /// <remarks>
        /// <para>Lists users with active bans within a namespace, filtered by ban type and status. Supports offset-based pagination using the limit and offset parameters.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:BAN [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>activeOnly: Filter ban based on the ban status. If you set this, only active ban returned</description></item>
        /// <item><description>banType: Filters results by ban type code.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListBannedUsers — Lists users filtered by ban type
        // GET /iam/v3/admin/namespaces/{namespace}/bans/users
        public async Task<IamModels.ModelGetUserBanV3Response> ListBannedUsersAsync(
            AdminBansListBannedUsersRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/bans/users")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("activeOnly", req.ActiveOnly?.ToString().ToLower())
                .WithQueryParamOptional("banType", req.BanType)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelGetUserBanV3Response>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Applies a ban to the specified users</summary>
        /// <remarks>
        /// <para>Bans up to 100 users with a specified ban type. Retrieve available ban types and reasons from the bans list.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:BAN [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkBanUsers — Applies a ban to the specified users
        // POST /iam/v3/admin/namespaces/{namespace}/bans/users
        public async Task<IamModels.ModelListBulkUserBanResponse> BulkBanUsersAsync(
            AdminBansBulkBanUsersRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/bans/users")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelListBulkUserBanResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Removes bans from users in bulk</summary>
        /// <remarks>
        /// <para>Removes bans from users in bulk. The limit is 100 users per request.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:BAN [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkUnbanUsers — Removes bans from users in bulk
        // PATCH /iam/v3/admin/namespaces/{namespace}/bans/users/disabled
        public async Task<IamModels.ModelListBulkUserBanResponse> BulkUnbanUsersAsync(
            AdminBansBulkUnbanUsersRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/bans/users/disabled")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelListBulkUserBanResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists ban types available in a namespace</summary>
        /// <remarks>
        /// <para>Ban type is the code available for ban assignment, applicable globally for any namespace.</para>
        /// <para>Required permission: ADMIN:BAN [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ListTypes — Lists ban types available in a namespace
        // GET /iam/v3/admin/namespaces/{namespace}/bantypes
        public async Task<IamModels.AccountcommonBans> ListTypesAsync(
            AdminBansListTypesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/bantypes")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.AccountcommonBans>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}