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
using SeasonPassModels = AccelByte.SDK.Services.SeasonPass.Models;

namespace AccelByte.SDK.Services.SeasonPass
{





    // AdminRewardsListRequest — Lists all rewards for a season
    // GET /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/rewards
    public class AdminRewardsListRequest
    {
        // Required
        public string SeasonId { get; }

        // Optional
        public string Namespace { get; set; }
        public string Q { get; set; }

        public AdminRewardsListRequest(string seasonId)
        {
            SeasonId = seasonId;
        }
    }

    // AdminRewardsCreateRequest — Creates a reward for a season
    // POST /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/rewards
    public class AdminRewardsCreateRequest
    {
        // Required
        public string SeasonId { get; }
        public SeasonPassModels.RewardCreate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRewardsCreateRequest(string seasonId, SeasonPassModels.RewardCreate body)
        {
            SeasonId = seasonId;
            Body = body;
        }
    }

    // AdminRewardsGetRequest — Retrieves a reward by code
    // GET /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/rewards/{code}
    public class AdminRewardsGetRequest
    {
        // Required
        public string Code { get; }
        public string SeasonId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRewardsGetRequest(string code, string seasonId)
        {
            Code = code;
            SeasonId = seasonId;
        }
    }

    // AdminRewardsDeleteRequest — Deletes a reward permanently
    // DELETE /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/rewards/{code}
    public class AdminRewardsDeleteRequest
    {
        // Required
        public string Code { get; }
        public string SeasonId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRewardsDeleteRequest(string code, string seasonId)
        {
            Code = code;
            SeasonId = seasonId;
        }
    }

    // AdminRewardsUpdateRequest — Updates a reward
    // PATCH /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/rewards/{code}
    public class AdminRewardsUpdateRequest
    {
        // Required
        public string Code { get; }
        public string SeasonId { get; }
        public SeasonPassModels.RewardUpdate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRewardsUpdateRequest(string code, string seasonId, SeasonPassModels.RewardUpdate body)
        {
            Code = code;
            SeasonId = seasonId;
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

        /// <summary>Lists all rewards for a season</summary>
        /// <remarks>
        /// <para>Lists all rewards for a season. Supports offset/limit pagination.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SEASONPASS [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>seasonId: Unique identifier of the season.</description></item>
        /// <item><description>q: Filters rewards by name. Performs a partial match on the reward name.</description></item>
        /// </list>
        /// </remarks>
        // List — Lists all rewards for a season
        // GET /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/rewards
        public async Task<List<SeasonPassModels.RewardInfo>> ListAsync(
            AdminRewardsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/rewards")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("seasonId", req.SeasonId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("q", req.Q)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<SeasonPassModels.RewardInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a reward for a season</summary>
        /// <remarks>
        /// <para>Creates a reward for a draft season.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SEASONPASS [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>seasonId: Unique identifier of the season.</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a reward for a season
        // POST /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/rewards
        public async Task<SeasonPassModels.RewardInfo> CreateAsync(
            AdminRewardsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/rewards")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("seasonId", req.SeasonId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SeasonPassModels.RewardInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a reward by code</summary>
        /// <remarks>
        /// <para>Retrieves a reward for the specified season.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SEASONPASS [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>code: Reward code identifying the reward to retrieve.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>seasonId: Unique identifier of the season.</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a reward by code
        // GET /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/rewards/{code}
        public async Task<SeasonPassModels.RewardInfo> GetAsync(
            AdminRewardsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/rewards/{code}")
                .WithPathParam("code", req.Code)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("seasonId", req.SeasonId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SeasonPassModels.RewardInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a reward permanently</summary>
        /// <remarks>
        /// <para>Permanently deletes a reward. Requires the season to be in DRAFT status.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SEASONPASS [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>code: Reward code identifying the reward to delete.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>seasonId: Unique identifier of the season.</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a reward permanently
        // DELETE /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/rewards/{code}
        public async Task DeleteAsync(
            AdminRewardsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/rewards/{code}")
                .WithPathParam("code", req.Code)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("seasonId", req.SeasonId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Updates a reward</summary>
        /// <remarks>
        /// <para>Updates a reward. Requires the season to be in DRAFT status.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SEASONPASS [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>code: Reward code identifying the reward to update.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>seasonId: Unique identifier of the season.</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a reward
        // PATCH /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/rewards/{code}
        public async Task<SeasonPassModels.RewardInfo> UpdateAsync(
            AdminRewardsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/rewards/{code}")
                .WithPathParam("code", req.Code)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("seasonId", req.SeasonId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SeasonPassModels.RewardInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}