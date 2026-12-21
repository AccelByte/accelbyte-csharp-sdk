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





    // AdminFulfillmentScriptListRequest — Lists all fulfillment scripts
    // GET /platform/admin/fulfillment/scripts
    public class AdminFulfillmentScriptListRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminFulfillmentScriptListRequest()
        {
        }
    }

    // AdminFulfillmentScriptGetRequest — Retrieves a fulfillment script by ID
    // GET /platform/admin/fulfillment/scripts/{id}
    public class AdminFulfillmentScriptGetRequest
    {
        // Required
        public string Id { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminFulfillmentScriptGetRequest(string id)
        {
            Id = id;
        }
    }

    // AdminFulfillmentScriptCreateRequest — Creates a fulfillment script
    // POST /platform/admin/fulfillment/scripts/{id}
    public class AdminFulfillmentScriptCreateRequest
    {
        // Required
        public string Id { get; }
        public PlatformModels.FulfillmentScriptCreate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminFulfillmentScriptCreateRequest(string id, PlatformModels.FulfillmentScriptCreate body)
        {
            Id = id;
            Body = body;
        }
    }

    // AdminFulfillmentScriptDeleteRequest — Deletes a fulfillment script
    // DELETE /platform/admin/fulfillment/scripts/{id}
    public class AdminFulfillmentScriptDeleteRequest
    {
        // Required
        public string Id { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminFulfillmentScriptDeleteRequest(string id)
        {
            Id = id;
        }
    }

    // AdminFulfillmentScriptUpdateRequest — Updates a fulfillment script
    // PATCH /platform/admin/fulfillment/scripts/{id}
    public class AdminFulfillmentScriptUpdateRequest
    {
        // Required
        public string Id { get; }
        public PlatformModels.FulfillmentScriptUpdate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminFulfillmentScriptUpdateRequest(string id, PlatformModels.FulfillmentScriptUpdate body)
        {
            Id = id;
            Body = body;
        }
    }


    // AdminFulfillmentScriptResource — admin-scoped fulfillment-script operations.
    public class AdminFulfillmentScriptResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminFulfillmentScriptResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists all fulfillment scripts</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] List all fulfillment scripts.</para>
        /// <para>Required permission: ADMIN:FULFILLMENT [READ]</para>
        /// </remarks>
        // List — Lists all fulfillment scripts
        // GET /platform/admin/fulfillment/scripts
        public async Task<List<PlatformModels.FulfillmentScriptInfo>> ListAsync(
            AdminFulfillmentScriptListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/fulfillment/scripts")
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.FulfillmentScriptInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a fulfillment script by ID</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Get fulfillment script by id. Other detail info: Returns: get fulfillment script</para>
        /// <para>Required permission: ADMIN:FULFILLMENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>id: Fulfillment script ID.</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a fulfillment script by ID
        // GET /platform/admin/fulfillment/scripts/{id}
        public async Task<PlatformModels.FulfillmentScriptInfo> GetAsync(
            AdminFulfillmentScriptGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/fulfillment/scripts/{id}")
                .WithPathParam("id", req.Id)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.FulfillmentScriptInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a fulfillment script</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Create fulfillment script. Other detail info: Fulfillment scripts add custom fulfillment logic based on ITEM_TYPE: [MEDIA,INGAMEITEM] for now, and the custom scripts only cover `grantDays`. Example for `grantDays`: `order &amp;&amp; ((order.currency &amp;&amp; order.currency.currencyCode) == 'LP' || order.isFree) ? 30 : -1`</para>
        /// <para>Required permission: ADMIN:FULFILLMENT [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>id: Fulfillment script ID.</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a fulfillment script
        // POST /platform/admin/fulfillment/scripts/{id}
        public async Task<PlatformModels.FulfillmentScriptInfo> CreateAsync(
            AdminFulfillmentScriptCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/fulfillment/scripts/{id}")
                .WithPathParam("id", req.Id)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.FulfillmentScriptInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a fulfillment script</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Delete fulfillment script.</para>
        /// <para>Required permission: ADMIN:FULFILLMENT [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>id: Fulfillment script ID.</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a fulfillment script
        // DELETE /platform/admin/fulfillment/scripts/{id}
        public async Task DeleteAsync(
            AdminFulfillmentScriptDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/platform/admin/fulfillment/scripts/{id}")
                .WithPathParam("id", req.Id)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Updates a fulfillment script</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Update fulfillment script.</para>
        /// <para>Required permission: ADMIN:FULFILLMENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>id: Fulfillment script ID.</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a fulfillment script
        // PATCH /platform/admin/fulfillment/scripts/{id}
        public async Task<PlatformModels.FulfillmentScriptInfo> UpdateAsync(
            AdminFulfillmentScriptUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/platform/admin/fulfillment/scripts/{id}")
                .WithPathParam("id", req.Id)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.FulfillmentScriptInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}