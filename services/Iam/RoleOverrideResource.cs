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





    // AdminRoleOverrideGetRequest — Retrieves role override configuration
    // GET /iam/v3/admin/namespaces/{namespace}/roleoverride
    public class AdminRoleOverrideGetRequest
    {
        // Required
        public string Identity { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRoleOverrideGetRequest(string identity)
        {
            Identity = identity;
        }
    }

    // AdminRoleOverrideUpdateRequest — Updates role override configuration
    // PATCH /iam/v3/admin/namespaces/{namespace}/roleoverride
    public class AdminRoleOverrideUpdateRequest
    {
        // Required
        public string Identity { get; }
        public IamModels.ModelRoleOverrideUpdateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRoleOverrideUpdateRequest(string identity, IamModels.ModelRoleOverrideUpdateRequest body)
        {
            Identity = identity;
            Body = body;
        }
    }

    // AdminRoleOverrideGetSourceRequest — Retrieves the source permission set for role overrides
    // GET /iam/v3/admin/namespaces/{namespace}/roleoverride/source
    public class AdminRoleOverrideGetSourceRequest
    {
        // Required
        public string Identity { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRoleOverrideGetSourceRequest(string identity)
        {
            Identity = identity;
        }
    }

    // AdminRoleOverrideUpdateStatusRequest — Updates the active status of role override configuration
    // PATCH /iam/v3/admin/namespaces/{namespace}/roleoverride/status
    public class AdminRoleOverrideUpdateStatusRequest
    {
        // Required
        public string Identity { get; }
        public IamModels.ModelRoleOverrideStatsUpdateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRoleOverrideUpdateStatusRequest(string identity, IamModels.ModelRoleOverrideStatsUpdateRequest body)
        {
            Identity = identity;
            Body = body;
        }
    }

    // AdminRoleOverrideGetPermissionsRequest — Retrieves namespace permissions for a role override
    // GET /iam/v3/admin/namespaces/{namespace}/roleoverride/{roleId}/permissions
    public class AdminRoleOverrideGetPermissionsRequest
    {
        // Required
        public string RoleId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRoleOverrideGetPermissionsRequest(string roleId)
        {
            RoleId = roleId;
        }
    }


    // AdminRoleOverrideResource — admin-scoped role-override operations.
    public class AdminRoleOverrideResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminRoleOverrideResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves role override configuration</summary>
        /// <remarks>
        /// <para>Get role override config.</para>
        /// <para>This API has upsert behavior, if there is no config yet, it will create a new one with inactive status.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ROLE:OVERRIDE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>identity: Role identity</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves role override configuration
        // GET /iam/v3/admin/namespaces/{namespace}/roleoverride
        public async Task<IamModels.ModelRoleOverrideResponse> GetAsync(
            AdminRoleOverrideGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/roleoverride")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("identity", req.Identity)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelRoleOverrideResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates role override configuration</summary>
        /// <remarks>
        /// <para>Is for updating role override config.</para>
        /// <para>Note:</para>
        /// <para>This API has upsert behavior, if there is no config yet, it will create a new one first.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ROLE:OVERRIDE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>identity: Role identity</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates role override configuration
        // PATCH /iam/v3/admin/namespaces/{namespace}/roleoverride
        public async Task<IamModels.ModelRoleOverrideResponse> UpdateAsync(
            AdminRoleOverrideUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/roleoverride")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("identity", req.Identity)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelRoleOverrideResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves the source permission set for role overrides</summary>
        /// <remarks>
        /// <para>Get role source permission set.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ROLE:OVERRIDE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>identity: Role identity</description></item>
        /// </list>
        /// </remarks>
        // GetSource — Retrieves the source permission set for role overrides
        // GET /iam/v3/admin/namespaces/{namespace}/roleoverride/source
        public async Task<IamModels.ModelRoleOverrideSourceResponse> GetSourceAsync(
            AdminRoleOverrideGetSourceRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/roleoverride/source")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("identity", req.Identity)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelRoleOverrideSourceResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the active status of role override configuration</summary>
        /// <remarks>
        /// <para>Enable or disable the target role override feature in path namespace.</para>
        /// <para>Note:</para>
        /// <para>This API has upsert behavior, if there is no config yet, it will create a new one first.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ROLE:OVERRIDE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>identity: Role identity</description></item>
        /// </list>
        /// </remarks>
        // UpdateStatus — Updates the active status of role override configuration
        // PATCH /iam/v3/admin/namespaces/{namespace}/roleoverride/status
        public async Task<IamModels.ModelRoleOverrideResponse> UpdateStatusAsync(
            AdminRoleOverrideUpdateStatusRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/roleoverride/status")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("identity", req.Identity)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelRoleOverrideResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves namespace permissions for a role override</summary>
        /// <remarks>
        /// <para>Get role namespace permission set.</para>
        /// <para>Required permission: ADMIN:ROLE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>roleId: IAM role ID</description></item>
        /// </list>
        /// </remarks>
        // GetPermissions — Retrieves namespace permissions for a role override
        // GET /iam/v3/admin/namespaces/{namespace}/roleoverride/{roleId}/permissions
        public async Task<IamModels.ModelRolePermissionResponse> GetPermissionsAsync(
            AdminRoleOverrideGetPermissionsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/roleoverride/{roleId}/permissions")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("roleId", req.RoleId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelRolePermissionResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}