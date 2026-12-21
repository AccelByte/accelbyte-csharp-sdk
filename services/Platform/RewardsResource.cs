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




    // RewardsGetByCodeRequest — Retrieves a reward by its code
    // GET /platform/public/namespaces/{namespace}/rewards/byCode
    public class RewardsGetByCodeRequest
    {
        // Required
        public string RewardCode { get; }

        // Optional
        public string Namespace { get; set; }

        public RewardsGetByCodeRequest(string rewardCode)
        {
            RewardCode = rewardCode;
        }
    }

    // RewardsListRequest — Queries rewards by criteria
    // GET /platform/public/namespaces/{namespace}/rewards/byCriteria
    public class RewardsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string EventTopic { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public List<string> SortBy { get; set; }

        public RewardsListRequest()
        {
        }
    }

    // RewardsGetRequest — Retrieves a reward by its identifier
    // GET /platform/public/namespaces/{namespace}/rewards/{rewardId}
    public class RewardsGetRequest
    {
        // Required
        public string RewardId { get; }

        // Optional
        public string Namespace { get; set; }

        public RewardsGetRequest(string rewardId)
        {
            RewardId = rewardId;
        }
    }


    // RewardsResource — public-scoped rewards operations.
    public class RewardsResource
    {
        private readonly IAccelByteInstance _sdk;

        public RewardsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves a reward by its code</summary>
        /// <remarks>
        /// <para>Retrieves a reward by its reward code.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:REWARD [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>rewardCode: Reward code to look up.</description></item>
        /// </list>
        /// </remarks>
        // GetByCode — Retrieves a reward by its code
        // GET /platform/public/namespaces/{namespace}/rewards/byCode
        public async Task<PlatformModels.RewardInfo> GetByCodeAsync(
            RewardsGetByCodeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/rewards/byCode")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("rewardCode", req.RewardCode)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.RewardInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Queries rewards by criteria</summary>
        /// <remarks>
        /// <para>Queries rewards by criteria. Returns paginated results using offset and limit.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:REWARD [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>eventTopic: Filters rewards by event topic.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Sort order for results (e.g., createdAt:asc, rewardCode:desc).</description></item>
        /// </list>
        /// </remarks>
        // List — Queries rewards by criteria
        // GET /platform/public/namespaces/{namespace}/rewards/byCriteria
        public async Task<PlatformModels.RewardPagingSlicedResult> ListAsync(
            RewardsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/rewards/byCriteria")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("eventTopic", req.EventTopic)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.RewardPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a reward by its identifier</summary>
        /// <remarks>
        /// <para>Retrieves a reward by its identifier.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:REWARD [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>rewardId: Reward identifier.</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a reward by its identifier
        // GET /platform/public/namespaces/{namespace}/rewards/{rewardId}
        public async Task<PlatformModels.RewardInfo> GetAsync(
            RewardsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/rewards/{rewardId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("rewardId", req.RewardId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.RewardInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminRewardsCreateRequest — Creates a reward
    // POST /platform/admin/namespaces/{namespace}/rewards
    public class AdminRewardsCreateRequest
    {
        // Required
        public PlatformModels.RewardCreate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRewardsCreateRequest(PlatformModels.RewardCreate body)
        {
            Body = body;
        }
    }

    // AdminRewardsListRequest — Queries rewards by criteria
    // GET /platform/admin/namespaces/{namespace}/rewards/byCriteria
    public class AdminRewardsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string EventTopic { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public List<string> SortBy { get; set; }

        public AdminRewardsListRequest()
        {
        }
    }

    // AdminRewardsExportRequest — Exports all reward configurations for a namespace
    // GET /platform/admin/namespaces/{namespace}/rewards/export
    public class AdminRewardsExportRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminRewardsExportRequest()
        {
        }
    }

    // AdminRewardsImportRequest — Imports reward configurations for a namespace
    // POST /platform/admin/namespaces/{namespace}/rewards/import
    public class AdminRewardsImportRequest
    {
        // Required
        public bool ReplaceExisting { get; }

        // Optional
        public string Namespace { get; set; }
        public System.IO.Stream File { get; set; }

        public AdminRewardsImportRequest(bool replaceExisting)
        {
            ReplaceExisting = replaceExisting;
        }
    }

    // AdminRewardsGetRequest — Retrieves a reward by identifier
    // GET /platform/admin/namespaces/{namespace}/rewards/{rewardId}
    public class AdminRewardsGetRequest
    {
        // Required
        public string RewardId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRewardsGetRequest(string rewardId)
        {
            RewardId = rewardId;
        }
    }

    // AdminRewardsUpdateRequest — Updates a reward
    // PUT /platform/admin/namespaces/{namespace}/rewards/{rewardId}
    public class AdminRewardsUpdateRequest
    {
        // Required
        public string RewardId { get; }
        public PlatformModels.RewardUpdate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRewardsUpdateRequest(string rewardId, PlatformModels.RewardUpdate body)
        {
            RewardId = rewardId;
            Body = body;
        }
    }

    // AdminRewardsDeleteRequest — Deletes a reward permanently
    // DELETE /platform/admin/namespaces/{namespace}/rewards/{rewardId}
    public class AdminRewardsDeleteRequest
    {
        // Required
        public string RewardId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRewardsDeleteRequest(string rewardId)
        {
            RewardId = rewardId;
        }
    }

    // AdminRewardsMatchEventRequest — Checks if an event matches a reward condition
    // PUT /platform/admin/namespaces/{namespace}/rewards/{rewardId}/match
    public class AdminRewardsMatchEventRequest
    {
        // Required
        public string RewardId { get; }
        public PlatformModels.EventPayload Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRewardsMatchEventRequest(string rewardId, PlatformModels.EventPayload body)
        {
            RewardId = rewardId;
            Body = body;
        }
    }

    // AdminRewardsDeleteConditionRequest — Deletes a reward condition record
    // DELETE /platform/admin/namespaces/{namespace}/rewards/{rewardId}/record
    public class AdminRewardsDeleteConditionRequest
    {
        // Required
        public string RewardId { get; }
        public PlatformModels.DeleteRewardConditionRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRewardsDeleteConditionRequest(string rewardId, PlatformModels.DeleteRewardConditionRequest body)
        {
            RewardId = rewardId;
            Body = body;
        }
    }


    // AdminRewardsResource — admin-scoped rewards operations.
    public class AdminRewardsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminRewardsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Creates a reward</summary>
        /// <remarks>
        /// <para>Creates a reward with the specified code, conditions, and reward items. Acceptable values for rewardItem identityType are ITEM_ID and ITEM_SKU.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:REWARD [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a reward
        // POST /platform/admin/namespaces/{namespace}/rewards
        public async Task<PlatformModels.RewardInfo> CreateAsync(
            AdminRewardsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/rewards")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.RewardInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Queries rewards by criteria</summary>
        /// <remarks>
        /// <para>Queries rewards in the namespace by event topic. Returns paginated results using offset and limit.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:REWARD [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>eventTopic: Event topic to filter rewards by.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Default is namespace:asc,rewardCode:asc, allow values: [namespace, namespace:asc, namespace:desc, rewardCode, rewardCode:asc, rewardCode:desc, createdAt:asc, createdAt:desc],and support sort group, eg: sortBy=namespace:asc,rewardCode:asc</description></item>
        /// </list>
        /// </remarks>
        // List — Queries rewards by criteria
        // GET /platform/admin/namespaces/{namespace}/rewards/byCriteria
        public async Task<PlatformModels.RewardPagingSlicedResult> ListAsync(
            AdminRewardsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/rewards/byCriteria")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("eventTopic", req.EventTopic)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.RewardPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Exports all reward configurations for a namespace</summary>
        /// <remarks>
        /// <para>Exports reward configurations for the namespace into a JSON file.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:REWARD [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Export — Exports all reward configurations for a namespace
        // GET /platform/admin/namespaces/{namespace}/rewards/export
        public async Task<System.IO.Stream> ExportAsync(
            AdminRewardsExportRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/rewards/export")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return new System.IO.MemoryStream(resp.Body);
        }

        /// <summary>Imports reward configurations for a namespace</summary>
        /// <remarks>
        /// <para>Imports reward configurations for the namespace from a JSON file. Set replaceExisting to true to overwrite rewards with matching codes.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:REWARD [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>replaceExisting: Whether to overwrite existing rewards with matching codes.</description></item>
        /// <item><description>file: JSON file containing reward configurations to import.</description></item>
        /// </list>
        /// </remarks>
        // Import — Imports reward configurations for a namespace
        // POST /platform/admin/namespaces/{namespace}/rewards/import
        public async Task ImportAsync(
            AdminRewardsImportRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/rewards/import")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("replaceExisting", req.ReplaceExisting.ToString().ToLower())
                .WithMultipartFile("file", req.File, "file")
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves a reward by identifier</summary>
        /// <remarks>
        /// <para>Retrieves a reward by its identifier.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:REWARD [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>rewardId: Reward identifier to retrieve.</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a reward by identifier
        // GET /platform/admin/namespaces/{namespace}/rewards/{rewardId}
        public async Task<PlatformModels.RewardInfo> GetAsync(
            AdminRewardsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/rewards/{rewardId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("rewardId", req.RewardId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.RewardInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a reward</summary>
        /// <remarks>
        /// <para>Updates reward properties including conditions and reward items. Acceptable values for rewardItem identityType are ITEM_ID and ITEM_SKU.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:REWARD [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>rewardId: Reward identifier to update.</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a reward
        // PUT /platform/admin/namespaces/{namespace}/rewards/{rewardId}
        public async Task<PlatformModels.RewardInfo> UpdateAsync(
            AdminRewardsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/rewards/{rewardId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("rewardId", req.RewardId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.RewardInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a reward permanently</summary>
        /// <remarks>
        /// <para>Deletes the specified reward permanently.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:REWARD [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>rewardId: Reward identifier to delete.</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a reward permanently
        // DELETE /platform/admin/namespaces/{namespace}/rewards/{rewardId}
        public async Task<PlatformModels.RewardInfo> DeleteAsync(
            AdminRewardsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/rewards/{rewardId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("rewardId", req.RewardId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.RewardInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Checks if an event matches a reward condition</summary>
        /// <remarks>
        /// <para>[TEST FACILITY ONLY] Forbidden in live environment. Other detail info: Returns: match result</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:REWARD [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>rewardId: Reward identifier to check the condition for.</description></item>
        /// </list>
        /// </remarks>
        // MatchEvent — Checks if an event matches a reward condition
        // PUT /platform/admin/namespaces/{namespace}/rewards/{rewardId}/match
        public async Task<PlatformModels.ConditionMatchResult> MatchEventAsync(
            AdminRewardsMatchEventRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/rewards/{rewardId}/match")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("rewardId", req.RewardId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.ConditionMatchResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a reward condition record</summary>
        /// <remarks>
        /// <para>Deletes a reward condition record by reward ID and optional condition name. For test use only; forbidden in live environments.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:REWARD [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>rewardId: Reward identifier.</description></item>
        /// </list>
        /// </remarks>
        // DeleteCondition — Deletes a reward condition record
        // DELETE /platform/admin/namespaces/{namespace}/rewards/{rewardId}/record
        public async Task DeleteConditionAsync(
            AdminRewardsDeleteConditionRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/rewards/{rewardId}/record")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("rewardId", req.RewardId)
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