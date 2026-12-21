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





    // AdminTiersListRequest — Lists all tiers for a season
    // GET /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/tiers
    public class AdminTiersListRequest
    {
        // Required
        public string SeasonId { get; }

        // Optional
        public string Namespace { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }

        public AdminTiersListRequest(string seasonId)
        {
            SeasonId = seasonId;
        }
    }

    // AdminTiersCreateRequest — Creates tiers for a season
    // POST /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/tiers
    public class AdminTiersCreateRequest
    {
        // Required
        public string SeasonId { get; }
        public SeasonPassModels.TierCreate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTiersCreateRequest(string seasonId, SeasonPassModels.TierCreate body)
        {
            SeasonId = seasonId;
            Body = body;
        }
    }

    // AdminTiersUpdateRequest — Updates a tier
    // PUT /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/tiers/{id}
    public class AdminTiersUpdateRequest
    {
        // Required
        public string Id { get; }
        public string SeasonId { get; }
        public SeasonPassModels.TierInput Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTiersUpdateRequest(string id, string seasonId, SeasonPassModels.TierInput body)
        {
            Id = id;
            SeasonId = seasonId;
            Body = body;
        }
    }

    // AdminTiersDeleteRequest — Deletes a tier permanently
    // DELETE /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/tiers/{id}
    public class AdminTiersDeleteRequest
    {
        // Required
        public string Id { get; }
        public string SeasonId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTiersDeleteRequest(string id, string seasonId)
        {
            Id = id;
            SeasonId = seasonId;
        }
    }

    // AdminTiersReorderRequest — Moves a tier to a new position
    // PUT /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/tiers/{id}/reorder
    public class AdminTiersReorderRequest
    {
        // Required
        public string Id { get; }
        public string SeasonId { get; }
        public SeasonPassModels.TierReorder Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTiersReorderRequest(string id, string seasonId, SeasonPassModels.TierReorder body)
        {
            Id = id;
            SeasonId = seasonId;
            Body = body;
        }
    }

    // AdminTiersGrantRequest — Grants a tier to a user
    // POST /seasonpass/admin/namespaces/{namespace}/users/{userId}/seasons/current/tiers
    public class AdminTiersGrantRequest
    {
        // Required
        public string UserId { get; }
        public SeasonPassModels.UserTierGrant Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTiersGrantRequest(string userId, SeasonPassModels.UserTierGrant body)
        {
            UserId = userId;
            Body = body;
        }
    }


    // AdminTiersResource — admin-scoped tiers operations.
    public class AdminTiersResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminTiersResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists all tiers for a season</summary>
        /// <remarks>
        /// <para>Lists tiers for a season. Supports offset/limit pagination.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SEASONPASS [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>seasonId: Unique identifier of the season.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // List — Lists all tiers for a season
        // GET /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/tiers
        public async Task<SeasonPassModels.TierPagingSlicedResult> ListAsync(
            AdminTiersListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/tiers")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("seasonId", req.SeasonId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SeasonPassModels.TierPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates tiers for a season</summary>
        /// <remarks>
        /// <para>Creates one or more tiers for a draft season.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SEASONPASS [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>seasonId: Unique identifier of the season.</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates tiers for a season
        // POST /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/tiers
        public async Task<List<SeasonPassModels.Tier>> CreateAsync(
            AdminTiersCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/tiers")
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

            return JsonConvert.DeserializeObject<List<SeasonPassModels.Tier>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a tier</summary>
        /// <remarks>
        /// <para>Updates a tier. Requires the season to be in DRAFT status.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SEASONPASS [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>id: Unique identifier of the tier to update.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>seasonId: Unique identifier of the season.</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a tier
        // PUT /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/tiers/{id}
        public async Task<SeasonPassModels.Tier> UpdateAsync(
            AdminTiersUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/tiers/{id}")
                .WithPathParam("id", req.Id)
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

            return JsonConvert.DeserializeObject<SeasonPassModels.Tier>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a tier permanently</summary>
        /// <remarks>
        /// <para>Permanently deletes a tier. Requires the season to be in DRAFT status.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SEASONPASS [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>id: Unique identifier of the tier to delete.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>seasonId: Unique identifier of the season.</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a tier permanently
        // DELETE /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/tiers/{id}
        public async Task DeleteAsync(
            AdminTiersDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/tiers/{id}")
                .WithPathParam("id", req.Id)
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

        /// <summary>Moves a tier to a new position</summary>
        /// <remarks>
        /// <para>Reorders a tier within a draft season.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SEASONPASS [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>id: Unique identifier of the tier to reorder.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>seasonId: Unique identifier of the season.</description></item>
        /// </list>
        /// </remarks>
        // Reorder — Moves a tier to a new position
        // PUT /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/tiers/{id}/reorder
        public async Task<SeasonPassModels.Tier> ReorderAsync(
            AdminTiersReorderRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/tiers/{id}/reorder")
                .WithPathParam("id", req.Id)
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

            return JsonConvert.DeserializeObject<SeasonPassModels.Tier>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Grants a tier to a user</summary>
        /// <remarks>
        /// <para>Grants a tier to a user in the current season. Auto-enrolls the user if no active user season exists but a published season is active.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:SEASONPASS [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Grant — Grants a tier to a user
        // POST /seasonpass/admin/namespaces/{namespace}/users/{userId}/seasons/current/tiers
        public async Task<SeasonPassModels.UserSeasonSummary> GrantAsync(
            AdminTiersGrantRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/seasonpass/admin/namespaces/{namespace}/users/{userId}/seasons/current/tiers")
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

            return JsonConvert.DeserializeObject<SeasonPassModels.UserSeasonSummary>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}