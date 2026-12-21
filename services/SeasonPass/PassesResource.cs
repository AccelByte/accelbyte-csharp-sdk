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





    // AdminPassesListRequest — Lists all passes for a season
    // GET /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/passes
    public class AdminPassesListRequest
    {
        // Required
        public string SeasonId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPassesListRequest(string seasonId)
        {
            SeasonId = seasonId;
        }
    }

    // AdminPassesCreateRequest — Creates a pass for a season
    // POST /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/passes
    public class AdminPassesCreateRequest
    {
        // Required
        public string SeasonId { get; }
        public SeasonPassModels.PassCreate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPassesCreateRequest(string seasonId, SeasonPassModels.PassCreate body)
        {
            SeasonId = seasonId;
            Body = body;
        }
    }

    // AdminPassesGetRequest — Retrieves a pass by code
    // GET /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/passes/{code}
    public class AdminPassesGetRequest
    {
        // Required
        public string Code { get; }
        public string SeasonId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPassesGetRequest(string code, string seasonId)
        {
            Code = code;
            SeasonId = seasonId;
        }
    }

    // AdminPassesDeleteRequest — Deletes a pass permanently
    // DELETE /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/passes/{code}
    public class AdminPassesDeleteRequest
    {
        // Required
        public string Code { get; }
        public string SeasonId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPassesDeleteRequest(string code, string seasonId)
        {
            Code = code;
            SeasonId = seasonId;
        }
    }

    // AdminPassesUpdateRequest — Updates a pass
    // PATCH /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/passes/{code}
    public class AdminPassesUpdateRequest
    {
        // Required
        public string Code { get; }
        public string SeasonId { get; }
        public SeasonPassModels.PassUpdate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPassesUpdateRequest(string code, string seasonId, SeasonPassModels.PassUpdate body)
        {
            Code = code;
            SeasonId = seasonId;
            Body = body;
        }
    }

    // AdminPassesGrantRequest — Grants a pass to a user
    // POST /seasonpass/admin/namespaces/{namespace}/users/{userId}/seasons/current/passes
    public class AdminPassesGrantRequest
    {
        // Required
        public string UserId { get; }
        public SeasonPassModels.UserPassGrant Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPassesGrantRequest(string userId, SeasonPassModels.UserPassGrant body)
        {
            UserId = userId;
            Body = body;
        }
    }


    // AdminPassesResource — admin-scoped passes operations.
    public class AdminPassesResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminPassesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists all passes for a season</summary>
        /// <remarks>
        /// <para>Lists all passes for a season. Supports offset/limit pagination.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SEASONPASS [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>seasonId: Unique identifier of the season.</description></item>
        /// </list>
        /// </remarks>
        // List — Lists all passes for a season
        // GET /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/passes
        public async Task<List<SeasonPassModels.PassInfo>> ListAsync(
            AdminPassesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/passes")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("seasonId", req.SeasonId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<SeasonPassModels.PassInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a pass for a season</summary>
        /// <remarks>
        /// <para>Creates a pass for a draft season.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SEASONPASS [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>seasonId: Unique identifier of the season.</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a pass for a season
        // POST /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/passes
        public async Task<SeasonPassModels.PassInfo> CreateAsync(
            AdminPassesCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/passes")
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

            return JsonConvert.DeserializeObject<SeasonPassModels.PassInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a pass by code</summary>
        /// <remarks>
        /// <para>Retrieves a pass for the specified season.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SEASONPASS [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>code: Pass code identifying the pass to retrieve.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>seasonId: Unique identifier of the season.</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a pass by code
        // GET /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/passes/{code}
        public async Task<SeasonPassModels.PassInfo> GetAsync(
            AdminPassesGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/passes/{code}")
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

            return JsonConvert.DeserializeObject<SeasonPassModels.PassInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a pass permanently</summary>
        /// <remarks>
        /// <para>Permanently deletes a pass. Requires the season to be in DRAFT status.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SEASONPASS [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>code: Pass code identifying the pass to delete.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>seasonId: Unique identifier of the season.</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a pass permanently
        // DELETE /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/passes/{code}
        public async Task DeleteAsync(
            AdminPassesDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/passes/{code}")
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

        /// <summary>Updates a pass</summary>
        /// <remarks>
        /// <para>Updates a pass. Requires the season to be in DRAFT status.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SEASONPASS [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>code: Pass code identifying the pass to update.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>seasonId: Unique identifier of the season.</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a pass
        // PATCH /seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/passes/{code}
        public async Task<SeasonPassModels.PassInfo> UpdateAsync(
            AdminPassesUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/seasonpass/admin/namespaces/{namespace}/seasons/{seasonId}/passes/{code}")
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

            return JsonConvert.DeserializeObject<SeasonPassModels.PassInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Grants a pass to a user</summary>
        /// <remarks>
        /// <para>Grants a pass to a user in the current season. Auto-enrolls the user if no active user season exists but a published season is active.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:SEASONPASS [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Grant — Grants a pass to a user
        // POST /seasonpass/admin/namespaces/{namespace}/users/{userId}/seasons/current/passes
        public async Task<SeasonPassModels.UserSeasonSummary> GrantAsync(
            AdminPassesGrantRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/seasonpass/admin/namespaces/{namespace}/users/{userId}/seasons/current/passes")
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