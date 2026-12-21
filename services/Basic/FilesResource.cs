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
using BasicModels = AccelByte.SDK.Services.Basic.Models;

namespace AccelByte.SDK.Services.Basic
{




    // FilesGenerateUploadUrlRequest — Generates an upload URL
    // POST /basic/v1/public/namespaces/{namespace}/folders/{folder}/files
    public class FilesGenerateUploadUrlRequest
    {
        // Required
        public string Folder { get; }
        public string FileType { get; }

        // Optional
        public string Namespace { get; set; }

        public FilesGenerateUploadUrlRequest(string folder, string fileType)
        {
            Folder = folder;
            FileType = fileType;
        }
    }

    // FilesGenerateUserUploadUrlRequest — Generates an upload URL for user content
    // POST /basic/v1/public/namespaces/{namespace}/users/{userId}/files
    public class FilesGenerateUserUploadUrlRequest
    {
        // Required
        public string UserId { get; }
        public string FileType { get; }

        // Optional
        public string Namespace { get; set; }
        public string Category { get; set; }

        public FilesGenerateUserUploadUrlRequest(string userId, string fileType)
        {
            UserId = userId;
            FileType = fileType;
        }
    }


    // FilesResource — public-scoped files operations.
    public class FilesResource
    {
        private readonly IAccelByteInstance _sdk;

        public FilesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Generates an upload URL</summary>
        /// <remarks>
        /// <para>Generates a pre-signed upload URL for the specified folder. The URL is valid for 10 minutes.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:FILEUPLOAD [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>folder: Destination folder for the uploaded file. Must be 1–6 characters; `\` and `&lt;&gt;` are not allowed.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>fileType: One of the these types: jpeg, jpg, png, bmp, gif, mp3, bin, webp</description></item>
        /// </list>
        /// </remarks>
        // GenerateUploadUrl — Generates an upload URL
        // POST /basic/v1/public/namespaces/{namespace}/folders/{folder}/files
        public async Task<BasicModels.FileUploadUrlInfo> GenerateUploadUrlAsync(
            FilesGenerateUploadUrlRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/basic/v1/public/namespaces/{namespace}/folders/{folder}/files")
                .WithPathParam("folder", req.Folder)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("fileType", req.FileType)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<BasicModels.FileUploadUrlInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Generates an upload URL for user content</summary>
        /// <remarks>
        /// <para>Generates a pre-signed upload URL for user content. The URL is valid for 10 minutes. Storage limits vary by upload category:</para>
        /// <para>- **Default**: 10 files and 100 MB per user.</para>
        /// <para>- **Reporting**: 3 files and 30 MB per user per hour.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:FILEUPLOAD [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>category: Upload category. Supported categories: default, reporting</description></item>
        /// <item><description>fileType: One of the these types: jpeg, jpg, png, bmp, gif, mp3, bin, webp</description></item>
        /// </list>
        /// </remarks>
        // GenerateUserUploadUrl — Generates an upload URL for user content
        // POST /basic/v1/public/namespaces/{namespace}/users/{userId}/files
        public async Task<BasicModels.FileUploadUrlInfo> GenerateUserUploadUrlAsync(
            FilesGenerateUserUploadUrlRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/basic/v1/public/namespaces/{namespace}/users/{userId}/files")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParam("fileType", req.FileType)
                .WithQueryParamOptional("category", req.Category)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<BasicModels.FileUploadUrlInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminFilesGenerateUploadUrlRequest — Generates an upload URL
    // POST /basic/v1/admin/namespaces/{namespace}/folders/{folder}/files
    public class AdminFilesGenerateUploadUrlRequest
    {
        // Required
        public string Folder { get; }
        public string FileType { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminFilesGenerateUploadUrlRequest(string folder, string fileType)
        {
            Folder = folder;
            FileType = fileType;
        }
    }

    // AdminFilesGenerateUserUploadUrlRequest — Generates an upload URL for user content
    // POST /basic/v1/admin/namespaces/{namespace}/users/{userId}/files
    public class AdminFilesGenerateUserUploadUrlRequest
    {
        // Required
        public string UserId { get; }
        public string FileType { get; }

        // Optional
        public string Namespace { get; set; }
        public string Category { get; set; }

        public AdminFilesGenerateUserUploadUrlRequest(string userId, string fileType)
        {
            UserId = userId;
            FileType = fileType;
        }
    }


    // AdminFilesResource — admin-scoped files operations.
    public class AdminFilesResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminFilesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Generates an upload URL</summary>
        /// <remarks>
        /// <para>Generates a pre-signed upload URL for the specified folder. The URL is valid for 10 minutes.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:FILEUPLOAD [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>folder: Destination folder for the uploaded file. Must be 1–6 characters; `\` and `&lt;&gt;` are not allowed.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>fileType: One of the these types: jpeg, jpg, png, bmp, gif, mp3, bin, webp, mp4, webm</description></item>
        /// </list>
        /// </remarks>
        // GenerateUploadUrl — Generates an upload URL
        // POST /basic/v1/admin/namespaces/{namespace}/folders/{folder}/files
        public async Task<BasicModels.FileUploadUrlInfo> GenerateUploadUrlAsync(
            AdminFilesGenerateUploadUrlRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/basic/v1/admin/namespaces/{namespace}/folders/{folder}/files")
                .WithPathParam("folder", req.Folder)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("fileType", req.FileType)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<BasicModels.FileUploadUrlInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Generates an upload URL for user content</summary>
        /// <remarks>
        /// <para>Generates a pre-signed upload URL for user content. The URL is valid for 10 minutes.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:FILEUPLOAD [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>category: Upload category. Supported categories: default, reporting</description></item>
        /// <item><description>fileType: One of the these types: jpeg, jpg, png, bmp, gif, mp3, bin, webp, mp4, webm</description></item>
        /// </list>
        /// </remarks>
        // GenerateUserUploadUrl — Generates an upload URL for user content
        // POST /basic/v1/admin/namespaces/{namespace}/users/{userId}/files
        public async Task<BasicModels.FileUploadUrlInfo> GenerateUserUploadUrlAsync(
            AdminFilesGenerateUserUploadUrlRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/basic/v1/admin/namespaces/{namespace}/users/{userId}/files")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParam("fileType", req.FileType)
                .WithQueryParamOptional("category", req.Category)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<BasicModels.FileUploadUrlInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}