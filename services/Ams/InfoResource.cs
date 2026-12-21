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
using AmsModels = AccelByte.SDK.Services.Ams.Models;

namespace AccelByte.SDK.Services.Ams
{




    // InfoGetUploadUrlRequest — Retrieves an upload URL for an image
    // GET /ams/v1/upload-url
    public class InfoGetUploadUrlRequest
    {
        // Optional
        public string Namespace { get; set; }

        public InfoGetUploadUrlRequest()
        {
        }
    }


    // InfoResource — public-scoped info operations.
    public class InfoResource
    {
        private readonly IAccelByteInstance _sdk;

        public InfoResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves an upload URL for an image</summary>
        /// <remarks>
        /// <para>Returns a temporary URL that clients can use to upload an image.</para>
        /// </remarks>
        // GetUploadUrl — Retrieves an upload URL for an image
        // GET /ams/v1/upload-url
        public async Task GetUploadUrlAsync(
            InfoGetUploadUrlRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ams/v1/upload-url")
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

    }

    // AdminInfoListRegionsRequest — Retrieves available AMS regions
    // GET /ams/v1/admin/namespaces/{namespace}/regions
    public class AdminInfoListRegionsRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminInfoListRegionsRequest()
        {
        }
    }

    // AdminInfoListSupportedInstancesRequest — Retrieves available instance types for the current account
    // GET /ams/v1/admin/namespaces/{namespace}/supported-instances
    public class AdminInfoListSupportedInstancesRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminInfoListSupportedInstancesRequest()
        {
        }
    }


    // AdminInfoResource — admin-scoped info operations.
    public class AdminInfoResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminInfoResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves available AMS regions</summary>
        /// <remarks>
        /// <para>Retrieves the AMS regions available to the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ARMADA [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ListRegions — Retrieves available AMS regions
        // GET /ams/v1/admin/namespaces/{namespace}/regions
        public async Task<AmsModels.ApiAMSRegionsResponse> ListRegionsAsync(
            AdminInfoListRegionsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ams/v1/admin/namespaces/{namespace}/regions")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AmsModels.ApiAMSRegionsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves available instance types for the current account</summary>
        /// <remarks>
        /// <para>Retrieves the supported instance types for the current account in the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ARMADA [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ListSupportedInstances — Retrieves available instance types for the current account
        // GET /ams/v1/admin/namespaces/{namespace}/supported-instances
        public async Task<AmsModels.ApiInstanceTypesResponse> ListSupportedInstancesAsync(
            AdminInfoListSupportedInstancesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ams/v1/admin/namespaces/{namespace}/supported-instances")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AmsModels.ApiInstanceTypesResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}