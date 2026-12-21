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
using PlatformModels = AccelByte.SDK.Services.Platform.Models;

namespace AccelByte.SDK.Services.Platform
{





    // AdminRevocationsGetConfigRequest — Retrieves the revocation configuration for a namespace
    // GET /platform/admin/namespaces/{namespace}/revocation/config
    public class AdminRevocationsGetConfigRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminRevocationsGetConfigRequest()
        {
        }
    }

    // AdminRevocationsUpdateConfigRequest — Updates the revocation configuration for a namespace
    // PUT /platform/admin/namespaces/{namespace}/revocation/config
    public class AdminRevocationsUpdateConfigRequest
    {
        // Required
        public PlatformModels.RevocationConfigUpdate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRevocationsUpdateConfigRequest(PlatformModels.RevocationConfigUpdate body)
        {
            Body = body;
        }
    }

    // AdminRevocationsDeleteConfigRequest — Deletes the revocation config for a namespace
    // DELETE /platform/admin/namespaces/{namespace}/revocation/config
    public class AdminRevocationsDeleteConfigRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminRevocationsDeleteConfigRequest()
        {
        }
    }

    // AdminRevocationsGetHistoryRequest — Queries revocation histories in a namespace
    // GET /platform/admin/namespaces/{namespace}/revocation/history
    public class AdminRevocationsGetHistoryRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string EndTime { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public string Source { get; set; }
        public string StartTime { get; set; }
        public string Status { get; set; }
        public string TransactionId { get; set; }
        public string UserId { get; set; }

        public AdminRevocationsGetHistoryRequest()
        {
        }
    }

    // AdminRevocationsExecuteRequest — Performs a revocation for a user
    // PUT /platform/admin/namespaces/{namespace}/users/{userId}/revocation
    public class AdminRevocationsExecuteRequest
    {
        // Required
        public string UserId { get; }
        public PlatformModels.RevocationRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRevocationsExecuteRequest(string userId, PlatformModels.RevocationRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }


    // AdminRevocationsResource — admin-scoped revocations operations.
    public class AdminRevocationsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminRevocationsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves the revocation configuration for a namespace</summary>
        /// <remarks>
        /// <para>Get revocation configuration. Other detail info: Returns: Revocation config</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:REVOCATION[READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetConfig — Retrieves the revocation configuration for a namespace
        // GET /platform/admin/namespaces/{namespace}/revocation/config
        public async Task<PlatformModels.RevocationConfigInfo> GetConfigAsync(
            AdminRevocationsGetConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/revocation/config")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.RevocationConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the revocation configuration for a namespace</summary>
        /// <remarks>
        /// <para>Update revocation configuration. Other detail info: Returns: Revocation config</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:REVOCATION[UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateConfig — Updates the revocation configuration for a namespace
        // PUT /platform/admin/namespaces/{namespace}/revocation/config
        public async Task<PlatformModels.RevocationConfigInfo> UpdateConfigAsync(
            AdminRevocationsUpdateConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/revocation/config")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.RevocationConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes the revocation config for a namespace</summary>
        /// <remarks>
        /// <para>Delete revocation config.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:REVOCATION[DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // DeleteConfig — Deletes the revocation config for a namespace
        // DELETE /platform/admin/namespaces/{namespace}/revocation/config
        public async Task DeleteConfigAsync(
            AdminRevocationsDeleteConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/revocation/config")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Queries revocation histories in a namespace</summary>
        /// <remarks>
        /// <para>Queries revocation histories in the namespace. Returns paginated results using offset and limit.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:REVOCATION[READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>endTime: End time is exclusive, using ISO 8601 format e.g. yyyy-MM-dd'T'HH:mm:ssZ</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>source: Revocation source filter.</description></item>
        /// <item><description>startTime: Start time is inclusive, using ISO 8601 format e.g. yyyy-MM-dd'T'HH:mm:ssZ</description></item>
        /// <item><description>status: Revocation status filter.</description></item>
        /// <item><description>transactionId: Transaction ID to filter by.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GetHistory — Queries revocation histories in a namespace
        // GET /platform/admin/namespaces/{namespace}/revocation/history
        public async Task<PlatformModels.RevocationHistoryPagingSlicedResult> GetHistoryAsync(
            AdminRevocationsGetHistoryRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/revocation/history")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("endTime", req.EndTime)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("source", req.Source)
                .WithQueryParamOptional("startTime", req.StartTime)
                .WithQueryParamOptional("status", req.Status)
                .WithQueryParamOptional("transactionId", req.TransactionId)
                .WithQueryParamOptional("userId", req.UserId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.RevocationHistoryPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Performs a revocation for a user</summary>
        /// <remarks>
        /// <para>Performs a revocation for a user.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:REVOCATION[UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Execute — Performs a revocation for a user
        // PUT /platform/admin/namespaces/{namespace}/users/{userId}/revocation
        public async Task<PlatformModels.RevocationResult> ExecuteAsync(
            AdminRevocationsExecuteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/revocation")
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

            return JsonConvert.DeserializeObject<PlatformModels.RevocationResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}