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





    // AdminClientConfigListPermissionsRequest — Lists available client configuration permissions
    // GET /iam/v3/admin/clientConfig/permissions
    public class AdminClientConfigListPermissionsRequest
    {
        // Optional
        public string Namespace { get; set; }
        public bool? ExcludePermissions { get; set; }

        public AdminClientConfigListPermissionsRequest()
        {
        }
    }

    // AdminClientConfigUpsertPermissionsRequest — Updates or creates client permission modules
    // PUT /iam/v3/admin/clientConfig/permissions
    public class AdminClientConfigUpsertPermissionsRequest
    {
        // Required
        public IamModels.ClientmodelListUpsertModulesRequest Body { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? ForceDelete { get; set; }

        public AdminClientConfigUpsertPermissionsRequest(IamModels.ClientmodelListUpsertModulesRequest body)
        {
            Body = body;
        }
    }

    // AdminClientConfigDeletePermissionRequest — Deletes client configuration permissions by module and group
    // DELETE /iam/v3/admin/clientConfig/permissions
    public class AdminClientConfigDeletePermissionRequest
    {
        // Required
        public IamModels.ClientmodelPermissionSetDeleteGroupRequest Body { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? ForceDelete { get; set; }

        public AdminClientConfigDeletePermissionRequest(IamModels.ClientmodelPermissionSetDeleteGroupRequest body)
        {
            Body = body;
        }
    }

    // AdminClientConfigUpdateModulePackageRequest — Set permission module package info
    // PATCH /iam/v3/admin/clientConfig/permissions/package
    public class AdminClientConfigUpdateModulePackageRequest
    {
        // Required
        public IamModels.ClientmodelUpsertPermissionModulePackageRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminClientConfigUpdateModulePackageRequest(IamModels.ClientmodelUpsertPermissionModulePackageRequest body)
        {
            Body = body;
        }
    }

    // AdminClientConfigListTemplatesRequest — Lists available client configuration templates
    // GET /iam/v3/admin/clientConfig/templates
    public class AdminClientConfigListTemplatesRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminClientConfigListTemplatesRequest()
        {
        }
    }


    // AdminClientConfigResource — admin-scoped client-config operations.
    public class AdminClientConfigResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminClientConfigResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists available client configuration permissions</summary>
        /// <remarks>
        /// <para>List Client available permissions</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>excludePermissions: If exclude permissions</description></item>
        /// </list>
        /// </remarks>
        // ListPermissions — Lists available client configuration permissions
        // GET /iam/v3/admin/clientConfig/permissions
        public async Task<IamModels.ClientmodelListClientPermissionSet> ListPermissionsAsync(
            AdminClientConfigListPermissionsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/clientConfig/permissions")
                .WithBearerToken(ct)
                .WithQueryParamOptional("excludePermissions", req.ExcludePermissions?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ClientmodelListClientPermissionSet>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates or creates client permission modules</summary>
        /// <remarks>
        /// <para>Update Client available permissions, if module or group not exists, it will auto create.</para>
        /// <para>Required permission: ADMIN:CLIENTCONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>forceDelete: Forces update even when deletions affect groups or modules currently assigned to a client. When false, the request fails if any deletion target is in use.</description></item>
        /// </list>
        /// </remarks>
        // UpsertPermissions — Updates or creates client permission modules
        // PUT /iam/v3/admin/clientConfig/permissions
        public async Task UpsertPermissionsAsync(
            AdminClientConfigUpsertPermissionsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/iam/v3/admin/clientConfig/permissions")
                .WithBearerToken(ct)
                .WithQueryParamOptional("forceDelete", req.ForceDelete?.ToString().ToLower())
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Deletes client configuration permissions by module and group</summary>
        /// <remarks>
        /// <para>Delete Client config permissions by module and group.</para>
        /// <para>Required permission: ADMIN:CLIENTCONFIG [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>forceDelete: Forces deletion even if the target group or module is currently assigned to a client. When false, the request fails if the group or module is in use.</description></item>
        /// </list>
        /// </remarks>
        // DeletePermission — Deletes client configuration permissions by module and group
        // DELETE /iam/v3/admin/clientConfig/permissions
        public async Task DeletePermissionAsync(
            AdminClientConfigDeletePermissionRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/iam/v3/admin/clientConfig/permissions")
                .WithBearerToken(ct)
                .WithQueryParamOptional("forceDelete", req.ForceDelete?.ToString().ToLower())
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Set permission module package info</summary>
        /// <remarks>
        /// <para>Sets the package info for a permission module. Ignores the module if it is not found.</para>
        /// <para>Required permission: ADMIN:CLIENTCONFIG [UPDATE]</para>
        /// </remarks>
        // UpdateModulePackage — Set permission module package info
        // PATCH /iam/v3/admin/clientConfig/permissions/package
        public async Task UpdateModulePackageAsync(
            AdminClientConfigUpdateModulePackageRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/iam/v3/admin/clientConfig/permissions/package")
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Lists available client configuration templates</summary>
        /// <remarks>
        /// <para>List client templates</para>
        /// </remarks>
        // ListTemplates — Lists available client configuration templates
        // GET /iam/v3/admin/clientConfig/templates
        public async Task<IamModels.ClientmodelListTemplatesResponse> ListTemplatesAsync(
            AdminClientConfigListTemplatesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/clientConfig/templates")
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ClientmodelListTemplatesResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}