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
using SessionModels = AccelByte.SDK.Services.Session.Models;

namespace AccelByte.SDK.Services.Session
{





    // AdminPlatformCredentialsListRequest — Retrieves platform credentials for native session sync
    // GET /session/v1/admin/namespaces/{namespace}/platform-credentials
    public class AdminPlatformCredentialsListRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminPlatformCredentialsListRequest()
        {
        }
    }

    // AdminPlatformCredentialsUpdateRequest — Updates platform credentials for native session sync
    // PUT /session/v1/admin/namespaces/{namespace}/platform-credentials
    public class AdminPlatformCredentialsUpdateRequest
    {
        // Required
        public SessionModels.ApimodelsPutPlatformCredentialsRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPlatformCredentialsUpdateRequest(SessionModels.ApimodelsPutPlatformCredentialsRequest body)
        {
            Body = body;
        }
    }

    // AdminPlatformCredentialsDeleteAllRequest — Deletes all platform credentials for the namespace
    // DELETE /session/v1/admin/namespaces/{namespace}/platform-credentials
    public class AdminPlatformCredentialsDeleteAllRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminPlatformCredentialsDeleteAllRequest()
        {
        }
    }

    // AdminPlatformCredentialsDeleteRequest — Deletes platform credentials for the specified platform
    // DELETE /session/v1/admin/namespaces/{namespace}/platform-credentials/{platformId}
    public class AdminPlatformCredentialsDeleteRequest
    {
        // Required
        public string PlatformId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPlatformCredentialsDeleteRequest(string platformId)
        {
            PlatformId = platformId;
        }
    }

    // AdminPlatformCredentialsSyncRequest — Syncs platform credentials from the platform service
    // PUT /session/v1/admin/namespaces/{namespace}/platform-credentials/{platformId}/sync
    public class AdminPlatformCredentialsSyncRequest
    {
        // Required
        public string PlatformId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPlatformCredentialsSyncRequest(string platformId)
        {
            PlatformId = platformId;
        }
    }

    // AdminPlatformCredentialsUploadRequest — Uploads certificates for the Xbox platform
    // PUT /session/v1/admin/namespaces/{namespace}/platform-credentials/{platformId}/upload
    public class AdminPlatformCredentialsUploadRequest
    {
        // Required
        public string PlatformId { get; }
        public System.IO.Stream File { get; }
        public string Password { get; }

        // Optional
        public string Namespace { get; set; }
        public string Description { get; set; }

        public AdminPlatformCredentialsUploadRequest(string platformId, System.IO.Stream file, string password)
        {
            PlatformId = platformId;
            File = file;
            Password = password;
        }
    }


    // AdminPlatformCredentialsResource — admin-scoped platform-credentials operations.
    public class AdminPlatformCredentialsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminPlatformCredentialsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves platform credentials for native session sync</summary>
        /// <remarks>
        /// <para>Platform credentials for native session synchronization.</para>
        /// <para>PSN:</para>
        /// <para>- clientID: Auth Server (Client Credential) ClientID</para>
        /// <para>- clientSecret: Auth Server (Client Credential) Secret. For security, only the first few characters are visible.</para>
        /// <para>- scope: should be psn:s2s.service (For Sync non PSN member to PSN Session)</para>
        /// <para>XBOX:</para>
        /// <para>- namespace: namespace of the configuration</para>
        /// <para>- businessPartnerCertFileName: name of pfx xbox configuration file</para>
        /// <para>- businessPartnerCertFileBytes: the pfx configuration file</para>
        /// <para>- updatedAt: date time of the last record update</para>
        /// <para>- createdAt: creation date and time of the record</para>
        /// <para>- createdBy: the actor who trigger the xbox configuration sync</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:PLATFORMCREDENTIAL [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // List — Retrieves platform credentials for native session sync
        // GET /session/v1/admin/namespaces/{namespace}/platform-credentials
        public async Task<SessionModels.ModelsPlatformCredentials> ListAsync(
            AdminPlatformCredentialsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/session/v1/admin/namespaces/{namespace}/platform-credentials")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ModelsPlatformCredentials>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates platform credentials for native session sync</summary>
        /// <remarks>
        /// <para>Update platform credentials for Native Session sync. Currently supports PSN platform.</para>
        /// <para>Send an empty body to clear data.</para>
        /// <para>PSN:</para>
        /// <para>- clientID: Auth Server (Client Credential) ClientID</para>
        /// <para>- clientSecret: Auth Server (Client Credential) Secret</para>
        /// <para>- scope: psn:s2s.service (For Sync non PSN member to PSN Session)</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:PLATFORMCREDENTIAL [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates platform credentials for native session sync
        // PUT /session/v1/admin/namespaces/{namespace}/platform-credentials
        public async Task<SessionModels.ModelsPlatformCredentials> UpdateAsync(
            AdminPlatformCredentialsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/session/v1/admin/namespaces/{namespace}/platform-credentials")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ModelsPlatformCredentials>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes all platform credentials for the namespace</summary>
        /// <remarks>
        /// <para>Delete platform credentials used for Native Session sync.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:PLATFORMCREDENTIAL [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // DeleteAll — Deletes all platform credentials for the namespace
        // DELETE /session/v1/admin/namespaces/{namespace}/platform-credentials
        public async Task DeleteAllAsync(
            AdminPlatformCredentialsDeleteAllRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/session/v1/admin/namespaces/{namespace}/platform-credentials")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Deletes platform credentials for the specified platform</summary>
        /// <remarks>
        /// <para>Delete platform credentials for specific platform used for Native Session sync. Supported platforms: XBOX, PSN</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:PLATFORMCREDENTIAL [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes platform credentials for the specified platform
        // DELETE /session/v1/admin/namespaces/{namespace}/platform-credentials/{platformId}
        public async Task DeleteAsync(
            AdminPlatformCredentialsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/session/v1/admin/namespaces/{namespace}/platform-credentials/{platformId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("platformId", req.PlatformId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Syncs platform credentials from the platform service</summary>
        /// <remarks>
        /// <para>Sync Platform Credentials. </para>
        /// <para>Supported Platforms:</para>
        /// <para>1. XBOX</para>
        /// <para>With this method, the service syncs with the platform to retrieve the existing PFX certificate uploaded through the IAP service.</para>
        /// <para>If the API returns Not Found, either:</para>
        /// <para>a. upload PFX file to IAP. You can access it from Admin Portal Admin Portal.</para>
        /// <para>b. upload PFX file through Session API the Xbox certificate upload operation</para>
        /// <para>We recommend approach #a, since you need to only upload the file once, and the service will do the sync. </para>
        /// <para>If you set the PFX through Session service, when you call this operation, the service syncs and replaces the existing PFX file with the one from Platform (IAP).</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:PLATFORMCREDENTIAL [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// </list>
        /// </remarks>
        // Sync — Syncs platform credentials from the platform service
        // PUT /session/v1/admin/namespaces/{namespace}/platform-credentials/{platformId}/sync
        public async Task<SessionModels.ApimodelsXblCertificateResponseBody> SyncAsync(
            AdminPlatformCredentialsSyncRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/session/v1/admin/namespaces/{namespace}/platform-credentials/{platformId}/sync")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("platformId", req.PlatformId)
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsXblCertificateResponseBody>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Uploads certificates for the Xbox platform</summary>
        /// <remarks>
        /// <para>Upload certificates for XBox. Certificate must be in the valid form of PFX format.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:PLATFORMCREDENTIAL [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// <item><description>description: The description of the uploaded file</description></item>
        /// <item><description>file: The file to upload</description></item>
        /// <item><description>password: The uploaded file password</description></item>
        /// </list>
        /// </remarks>
        // Upload — Uploads certificates for the Xbox platform
        // PUT /session/v1/admin/namespaces/{namespace}/platform-credentials/{platformId}/upload
        public async Task UploadAsync(
            AdminPlatformCredentialsUploadRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/session/v1/admin/namespaces/{namespace}/platform-credentials/{platformId}/upload")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("platformId", req.PlatformId)
                .WithBearerToken(ct)
                .WithFormParamOptional("description", req.Description)
                .WithMultipartFile("file", req.File, "file")
                .WithFormParam("password", req.Password)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

    }
}