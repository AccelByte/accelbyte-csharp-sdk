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




    // DlcConfigGetDurableRewardMapRequest — Retrieves a DLC durable reward mapping
    // GET /platform/public/namespaces/{namespace}/dlc/rewards/durable/map
    public class DlcConfigGetDurableRewardMapRequest
    {
        // Required
        public string DlcType { get; }

        // Optional
        public string Namespace { get; set; }

        public DlcConfigGetDurableRewardMapRequest(string dlcType)
        {
            DlcType = dlcType;
        }
    }


    // DlcConfigResource — public-scoped dlc-config operations.
    public class DlcConfigResource
    {
        private readonly IAccelByteInstance _sdk;

        public DlcConfigResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves a DLC durable reward mapping</summary>
        /// <remarks>
        /// <para>Get dlc reward simple map, only return the sku of durable item reward.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>dlcType: DLC platform type to filter the reward map by.</description></item>
        /// </list>
        /// </remarks>
        // GetDurableRewardMap — Retrieves a DLC durable reward mapping
        // GET /platform/public/namespaces/{namespace}/dlc/rewards/durable/map
        public async Task<PlatformModels.DLCConfigRewardShortInfo> GetDurableRewardMapAsync(
            DlcConfigGetDurableRewardMapRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/dlc/rewards/durable/map")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("dlcType", req.DlcType)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.DLCConfigRewardShortInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminDlcConfigGetItemHistoryRequest — Retrieves the DLC item configuration history
    // GET /platform/admin/namespaces/{namespace}/dlc/config/history
    public class AdminDlcConfigGetItemHistoryRequest
    {
        // Required
        public string DlcId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminDlcConfigGetItemHistoryRequest(string dlcId)
        {
            DlcId = dlcId;
        }
    }

    // AdminDlcConfigRestoreItemRequest — Restores a DLC item configuration from a historical snapshot
    // POST /platform/admin/namespaces/{namespace}/dlc/config/history/{id}/restore
    public class AdminDlcConfigRestoreItemRequest
    {
        // Required
        public string Id { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminDlcConfigRestoreItemRequest(string id)
        {
            Id = id;
        }
    }

    // AdminDlcConfigListItemsRequest — Retrieves the DLC item configuration
    // GET /platform/admin/namespaces/{namespace}/dlc/config/item
    public class AdminDlcConfigListItemsRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminDlcConfigListItemsRequest()
        {
        }
    }

    // AdminDlcConfigUpdateItemRequest — Updates the DLC item configuration
    // PUT /platform/admin/namespaces/{namespace}/dlc/config/item
    public class AdminDlcConfigUpdateItemRequest
    {
        // Required
        public PlatformModels.DLCItemConfigUpdate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminDlcConfigUpdateItemRequest(PlatformModels.DLCItemConfigUpdate body)
        {
            Body = body;
        }
    }

    // AdminDlcConfigDeleteItemRequest — Deletes a DLC item configuration
    // DELETE /platform/admin/namespaces/{namespace}/dlc/config/item
    public class AdminDlcConfigDeleteItemRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminDlcConfigDeleteItemRequest()
        {
        }
    }

    // AdminDlcConfigListRequest — Retrieves the platform DLC configuration
    // GET /platform/admin/namespaces/{namespace}/dlc/config/platformMap
    public class AdminDlcConfigListRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminDlcConfigListRequest()
        {
        }
    }

    // AdminDlcConfigUpdateRequest — Updates the platform DLC configuration
    // PUT /platform/admin/namespaces/{namespace}/dlc/config/platformMap
    public class AdminDlcConfigUpdateRequest
    {
        // Required
        public PlatformModels.PlatformDLCConfigUpdate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminDlcConfigUpdateRequest(PlatformModels.PlatformDLCConfigUpdate body)
        {
            Body = body;
        }
    }

    // AdminDlcConfigDeleteRequest — Deletes a platform DLC configuration
    // DELETE /platform/admin/namespaces/{namespace}/dlc/config/platformMap
    public class AdminDlcConfigDeleteRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminDlcConfigDeleteRequest()
        {
        }
    }


    // AdminDlcConfigResource — admin-scoped dlc-config operations.
    public class AdminDlcConfigResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminDlcConfigResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves the DLC item configuration history</summary>
        /// <remarks>
        /// <para>Get DLC item config history.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:DLC:CONFIG [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>dlcId: DLC item identifier to filter the configuration history.</description></item>
        /// </list>
        /// </remarks>
        // GetItemHistory — Retrieves the DLC item configuration history
        // GET /platform/admin/namespaces/{namespace}/dlc/config/history
        public async Task<PlatformModels.DLCItemConfigHistoryResult> GetItemHistoryAsync(
            AdminDlcConfigGetItemHistoryRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/dlc/config/history")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("dlcId", req.DlcId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.DLCItemConfigHistoryResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Restores a DLC item configuration from a historical snapshot</summary>
        /// <remarks>
        /// <para>Restore DLC item config history.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:DLC:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>id: Identifier of the historical configuration record to restore.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // RestoreItem — Restores a DLC item configuration from a historical snapshot
        // POST /platform/admin/namespaces/{namespace}/dlc/config/history/{id}/restore
        public async Task RestoreItemAsync(
            AdminDlcConfigRestoreItemRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/dlc/config/history/{id}/restore")
                .WithPathParam("id", req.Id)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves the DLC item configuration</summary>
        /// <remarks>
        /// <para>Get DLC item config.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:DLC:CONFIG [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ListItems — Retrieves the DLC item configuration
        // GET /platform/admin/namespaces/{namespace}/dlc/config/item
        public async Task<PlatformModels.DLCItemConfigInfo> ListItemsAsync(
            AdminDlcConfigListItemsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/dlc/config/item")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.DLCItemConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the DLC item configuration</summary>
        /// <remarks>
        /// <para>Update DLC item config. Other detail info: Returns: updated DLC item config</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:DLC:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateItem — Updates the DLC item configuration
        // PUT /platform/admin/namespaces/{namespace}/dlc/config/item
        public async Task<PlatformModels.DLCItemConfigInfo> UpdateItemAsync(
            AdminDlcConfigUpdateItemRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/dlc/config/item")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.DLCItemConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a DLC item configuration</summary>
        /// <remarks>
        /// <para>Delete a DLC item config.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:DLC:CONFIG [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // DeleteItem — Deletes a DLC item configuration
        // DELETE /platform/admin/namespaces/{namespace}/dlc/config/item
        public async Task DeleteItemAsync(
            AdminDlcConfigDeleteItemRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/dlc/config/item")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves the platform DLC configuration</summary>
        /// <remarks>
        /// <para>Get Platform DLC config.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:DLC:CONFIG [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // List — Retrieves the platform DLC configuration
        // GET /platform/admin/namespaces/{namespace}/dlc/config/platformMap
        public async Task<PlatformModels.PlatformDLCConfigInfo> ListAsync(
            AdminDlcConfigListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/dlc/config/platformMap")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PlatformDLCConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the platform DLC configuration</summary>
        /// <remarks>
        /// <para>Updates the platform DLC configuration. Key names cannot contain "." (for example, data.2) or start with "$" (for example, $data).</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:DLC:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates the platform DLC configuration
        // PUT /platform/admin/namespaces/{namespace}/dlc/config/platformMap
        public async Task<PlatformModels.PlatformDLCConfigInfo> UpdateAsync(
            AdminDlcConfigUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/dlc/config/platformMap")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.PlatformDLCConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a platform DLC configuration</summary>
        /// <remarks>
        /// <para>Delete a Platform DLC config.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:DLC:CONFIG [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a platform DLC configuration
        // DELETE /platform/admin/namespaces/{namespace}/dlc/config/platformMap
        public async Task DeleteAsync(
            AdminDlcConfigDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/dlc/config/platformMap")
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