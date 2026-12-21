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
using CsmModels = AccelByte.SDK.Services.Csm.Models;

namespace AccelByte.SDK.Services.Csm
{





    // AdminImagesListRequest — Get a list of container images (v5)
    // GET /csm/v5/admin/namespaces/{namespace}/apps/{app}/images
    public class AdminImagesListRequest
    {
        // Required
        public string App { get; }

        // Optional
        public string Namespace { get; set; }
        public string Cached { get; set; }

        public AdminImagesListRequest(string app)
        {
            App = app;
        }
    }

    // AdminImagesDeleteRequest — Delete app images (v5)
    // DELETE /csm/v5/admin/namespaces/{namespace}/apps/{app}/images
    public class AdminImagesDeleteRequest
    {
        // Required
        public string App { get; }
        public CsmModels.ApimodelDeleteAppImagesV5Request Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminImagesDeleteRequest(string app, CsmModels.ApimodelDeleteAppImagesV5Request body)
        {
            App = app;
            Body = body;
        }
    }


    // AdminImagesResource — admin-scoped images operations.
    public class AdminImagesResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminImagesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Get a list of container images (v5)</summary>
        /// <remarks>
        /// <para>Required permission : &amp;lt;code&amp;gt;ADMIN:NAMESPACE:{namespace}:EXTEND:IMAGE [READ]&amp;lt;/code&amp;gt;</para>
        /// <para>Get a list of container images. Default &amp;#39;cached&amp;#39; parameter is &amp;#39;true&amp;#39;.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>cached: Get Cached Images</description></item>
        /// </list>
        /// </remarks>
        // List — Get a list of container images (v5)
        // GET /csm/v5/admin/namespaces/{namespace}/apps/{app}/images
        public async Task<CsmModels.ApimodelGetAppImageListV5Response> ListAsync(
            AdminImagesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/csm/v5/admin/namespaces/{namespace}/apps/{app}/images")
                .WithPathParam("app", req.App)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("cached", req.Cached)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelGetAppImageListV5Response>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Delete app images (v5)</summary>
        /// <remarks>
        /// <para>Required permission : &amp;lt;code&amp;gt;ADMIN:NAMESPACE:{namespace}:EXTEND:IMAGE [DELETE]&amp;lt;/code&amp;gt;</para>
        /// <para>Deletes the provided image tags from the app image repository.</para>
        /// <para>Returns 409 if any requested tag is currently referenced by the</para>
        /// <para>app&amp;#39;s latest deployment.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Delete — Delete app images (v5)
        // DELETE /csm/v5/admin/namespaces/{namespace}/apps/{app}/images
        public async Task DeleteAsync(
            AdminImagesDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/csm/v5/admin/namespaces/{namespace}/apps/{app}/images")
                .WithPathParam("app", req.App)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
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