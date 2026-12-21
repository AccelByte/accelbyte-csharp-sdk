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





    // AdminImagesListRequest — Retrieves a list of existing images
    // GET /ams/v1/admin/namespaces/{namespace}/images
    public class AdminImagesListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Count { get; set; }
        public string InUse { get; set; }
        public bool? IsProtected { get; set; }
        public string Name { get; set; }
        public long? Offset { get; set; }
        public string SortBy { get; set; }
        public string SortDirection { get; set; }
        public string Status { get; set; }
        public string Tag { get; set; }
        public string TargetArchitecture { get; set; }

        public AdminImagesListRequest()
        {
        }
    }

    // AdminImagesGetStorageRequest — Retrieves current usage for image storage
    // GET /ams/v1/admin/namespaces/{namespace}/images-storage
    public class AdminImagesGetStorageRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminImagesGetStorageRequest()
        {
        }
    }

    // AdminImagesGetRequest — Retrieves image details
    // GET /ams/v1/admin/namespaces/{namespace}/images/{imageID}
    public class AdminImagesGetRequest
    {
        // Required
        public string ImageID { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminImagesGetRequest(string imageID)
        {
            ImageID = imageID;
        }
    }

    // AdminImagesMarkForDeletionRequest — Marks the image for deletion
    // DELETE /ams/v1/admin/namespaces/{namespace}/images/{imageID}
    public class AdminImagesMarkForDeletionRequest
    {
        // Required
        public string ImageID { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminImagesMarkForDeletionRequest(string imageID)
        {
            ImageID = imageID;
        }
    }

    // AdminImagesUpdateRequest — Updates an image
    // PATCH /ams/v1/admin/namespaces/{namespace}/images/{imageID}
    public class AdminImagesUpdateRequest
    {
        // Required
        public string ImageID { get; }
        public AmsModels.ApiImageUpdate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminImagesUpdateRequest(string imageID, AmsModels.ApiImageUpdate body)
        {
            ImageID = imageID;
            Body = body;
        }
    }

    // AdminImagesUnmarkForDeletionRequest — Returns an image to active use
    // POST /ams/v1/admin/namespaces/{namespace}/images/{imageID}/restore
    public class AdminImagesUnmarkForDeletionRequest
    {
        // Required
        public string ImageID { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminImagesUnmarkForDeletionRequest(string imageID)
        {
            ImageID = imageID;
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

        /// <summary>Retrieves a list of existing images</summary>
        /// <remarks>
        /// <para>Returns images that currently exist in the linked account, including uploaded, uploading, and building images. This operation fails if the namespace is not linked to an account.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:AMS:IMAGE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>count: The count of image list</description></item>
        /// <item><description>inUse: Whether to return only images that are currently in use.</description></item>
        /// <item><description>isProtected: The image protected</description></item>
        /// <item><description>name: The image name</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>sortBy: Field to sort the returned images by.</description></item>
        /// <item><description>sortDirection: Sort direction for the returned images.</description></item>
        /// <item><description>status: The image status</description></item>
        /// <item><description>tag: The image tag</description></item>
        /// <item><description>targetArchitecture: Target architecture to filter by. Supported values: `linux-x86_64`, `linux-arm_64`.</description></item>
        /// </list>
        /// </remarks>
        // List — Retrieves a list of existing images
        // GET /ams/v1/admin/namespaces/{namespace}/images
        public async Task<AmsModels.ApiImageList> ListAsync(
            AdminImagesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ams/v1/admin/namespaces/{namespace}/images")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("count", req.Count?.ToString())
                .WithQueryParamOptional("inUse", req.InUse)
                .WithQueryParamOptional("isProtected", req.IsProtected?.ToString().ToLower())
                .WithQueryParamOptional("name", req.Name)
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("sortBy", req.SortBy)
                .WithQueryParamOptional("sortDirection", req.SortDirection)
                .WithQueryParamOptional("status", req.Status)
                .WithQueryParamOptional("tag", req.Tag)
                .WithQueryParamOptional("targetArchitecture", req.TargetArchitecture)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AmsModels.ApiImageList>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves current usage for image storage</summary>
        /// <remarks>
        /// <para>Returns the account's image storage usage, including the free tier quota.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:AMS:IMAGE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetStorage — Retrieves current usage for image storage
        // GET /ams/v1/admin/namespaces/{namespace}/images-storage
        public async Task<AmsModels.ApiImageStorage> GetStorageAsync(
            AdminImagesGetStorageRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ams/v1/admin/namespaces/{namespace}/images-storage")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AmsModels.ApiImageStorage>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves image details</summary>
        /// <remarks>
        /// <para>Retrieves the specified image.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:AMS:IMAGE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>imageID: Unique identifier for the image to retrieve.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves image details
        // GET /ams/v1/admin/namespaces/{namespace}/images/{imageID}
        public async Task<AmsModels.ApiImageDetails> GetAsync(
            AdminImagesGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ams/v1/admin/namespaces/{namespace}/images/{imageID}")
                .WithPathParam("imageID", req.ImageID)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AmsModels.ApiImageDetails>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Marks the image for deletion</summary>
        /// <remarks>
        /// <para>Marks an image for deletion. The image stops being available to fleets, and the cleanup process deletes it later.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:AMS:IMAGE [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>imageID: Unique identifier for the image to delete.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // MarkForDeletion — Marks the image for deletion
        // DELETE /ams/v1/admin/namespaces/{namespace}/images/{imageID}
        public async Task MarkForDeletionAsync(
            AdminImagesMarkForDeletionRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/ams/v1/admin/namespaces/{namespace}/images/{imageID}")
                .WithPathParam("imageID", req.ImageID)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Updates an image</summary>
        /// <remarks>
        /// <para>Updates the image name, protection setting, and tags for the specified image.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:AMS:IMAGE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>imageID: Unique identifier for the image to update.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates an image
        // PATCH /ams/v1/admin/namespaces/{namespace}/images/{imageID}
        public async Task<AmsModels.ApiImageDetails> UpdateAsync(
            AdminImagesUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/ams/v1/admin/namespaces/{namespace}/images/{imageID}")
                .WithPathParam("imageID", req.ImageID)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AmsModels.ApiImageDetails>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Returns an image to active use</summary>
        /// <remarks>
        /// <para>Restores an image marked for deletion so fleets can use it again.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:AMS:IMAGE [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>imageID: Unique identifier for the image to restore.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UnmarkForDeletion — Returns an image to active use
        // POST /ams/v1/admin/namespaces/{namespace}/images/{imageID}/restore
        public async Task UnmarkForDeletionAsync(
            AdminImagesUnmarkForDeletionRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/ams/v1/admin/namespaces/{namespace}/images/{imageID}/restore")
                .WithPathParam("imageID", req.ImageID)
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

    }
}