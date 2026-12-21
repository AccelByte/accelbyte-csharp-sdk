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
using LegalModels = AccelByte.SDK.Services.Legal.Models;

namespace AccelByte.SDK.Services.Legal
{




    // LocalizedVersionsGetGlobalRequest — Retrieves a localized policy version
    // GET /agreement/public/localized-policy-versions/{localizedPolicyVersionId}
    public class LocalizedVersionsGetGlobalRequest
    {
        // Required
        public string LocalizedPolicyVersionId { get; }

        // Optional
        public string Namespace { get; set; }

        public LocalizedVersionsGetGlobalRequest(string localizedPolicyVersionId)
        {
            LocalizedPolicyVersionId = localizedPolicyVersionId;
        }
    }

    // LocalizedVersionsGetRequest — Retrieves a localized policy version for a namespace
    // GET /agreement/public/namespaces/{namespace}/localized-policy-versions/{localizedPolicyVersionId}
    public class LocalizedVersionsGetRequest
    {
        // Required
        public string LocalizedPolicyVersionId { get; }

        // Optional
        public string Namespace { get; set; }

        public LocalizedVersionsGetRequest(string localizedPolicyVersionId)
        {
            LocalizedPolicyVersionId = localizedPolicyVersionId;
        }
    }


    // LocalizedVersionsResource — public-scoped localized-versions operations.
    public class LocalizedVersionsResource
    {
        private readonly IAccelByteInstance _sdk;

        public LocalizedVersionsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves a localized policy version</summary>
        /// <remarks>
        /// <para>Retrieves a specific localized policy version, including the parent policy version and base policy version.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>localizedPolicyVersionId: ID of the localized policy version to retrieve.</description></item>
        /// </list>
        /// </remarks>
        // GetGlobal — Retrieves a localized policy version
        // GET /agreement/public/localized-policy-versions/{localizedPolicyVersionId}
        public async Task<LegalModels.RetrieveLocalizedPolicyVersionPublicResponse> GetGlobalAsync(
            LocalizedVersionsGetGlobalRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/agreement/public/localized-policy-versions/{localizedPolicyVersionId}")
                .WithPathParam("localizedPolicyVersionId", req.LocalizedPolicyVersionId)
                
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LegalModels.RetrieveLocalizedPolicyVersionPublicResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a localized policy version for a namespace</summary>
        /// <remarks>
        /// <para>Retrieves a specific localized policy version within the namespace, including the parent policy version and base policy version.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>localizedPolicyVersionId: ID of the localized policy version to retrieve.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a localized policy version for a namespace
        // GET /agreement/public/namespaces/{namespace}/localized-policy-versions/{localizedPolicyVersionId}
        public async Task<LegalModels.RetrieveLocalizedPolicyVersionPublicResponse> GetAsync(
            LocalizedVersionsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/agreement/public/namespaces/{namespace}/localized-policy-versions/{localizedPolicyVersionId}")
                .WithPathParam("localizedPolicyVersionId", req.LocalizedPolicyVersionId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LegalModels.RetrieveLocalizedPolicyVersionPublicResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminLocalizedVersionsDeleteRequest — Deletes a localized policy version
    // DELETE /agreement/admin/namespaces/{namespace}/localized-policy-versions/versions/{localizedPolicyVersionId}
    public class AdminLocalizedVersionsDeleteRequest
    {
        // Required
        public string LocalizedPolicyVersionId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminLocalizedVersionsDeleteRequest(string localizedPolicyVersionId)
        {
            LocalizedPolicyVersionId = localizedPolicyVersionId;
        }
    }

    // AdminLocalizedVersionsListRequest — Retrieves localized versions of a country-specific policy
    // GET /agreement/admin/namespaces/{namespace}/localized-policy-versions/versions/{policyVersionId}
    public class AdminLocalizedVersionsListRequest
    {
        // Required
        public string PolicyVersionId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminLocalizedVersionsListRequest(string policyVersionId)
        {
            PolicyVersionId = policyVersionId;
        }
    }

    // AdminLocalizedVersionsCreateRequest — Creates a localized version of a country-specific policy
    // POST /agreement/admin/namespaces/{namespace}/localized-policy-versions/versions/{policyVersionId}
    public class AdminLocalizedVersionsCreateRequest
    {
        // Required
        public string PolicyVersionId { get; }
        public LegalModels.CreateLocalizedPolicyVersionRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminLocalizedVersionsCreateRequest(string policyVersionId, LegalModels.CreateLocalizedPolicyVersionRequest body)
        {
            PolicyVersionId = policyVersionId;
            Body = body;
        }
    }

    // AdminLocalizedVersionsGetRequest — Retrieves a localized version of a country-specific policy
    // GET /agreement/admin/namespaces/{namespace}/localized-policy-versions/{localizedPolicyVersionId}
    public class AdminLocalizedVersionsGetRequest
    {
        // Required
        public string LocalizedPolicyVersionId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminLocalizedVersionsGetRequest(string localizedPolicyVersionId)
        {
            LocalizedPolicyVersionId = localizedPolicyVersionId;
        }
    }

    // AdminLocalizedVersionsUpdateRequest — Updates a localized version of a country-specific policy
    // PUT /agreement/admin/namespaces/{namespace}/localized-policy-versions/{localizedPolicyVersionId}
    public class AdminLocalizedVersionsUpdateRequest
    {
        // Required
        public string LocalizedPolicyVersionId { get; }
        public LegalModels.UpdateLocalizedPolicyVersionRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminLocalizedVersionsUpdateRequest(string localizedPolicyVersionId, LegalModels.UpdateLocalizedPolicyVersionRequest body)
        {
            LocalizedPolicyVersionId = localizedPolicyVersionId;
            Body = body;
        }
    }

    // AdminLocalizedVersionsGenerateUploadUrlRequest — Requests a pre-signed URL for uploading a policy attachment
    // POST /agreement/admin/namespaces/{namespace}/localized-policy-versions/{localizedPolicyVersionId}/attachments
    public class AdminLocalizedVersionsGenerateUploadUrlRequest
    {
        // Required
        public string LocalizedPolicyVersionId { get; }
        public LegalModels.UploadPolicyVersionAttachmentRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminLocalizedVersionsGenerateUploadUrlRequest(string localizedPolicyVersionId, LegalModels.UploadPolicyVersionAttachmentRequest body)
        {
            LocalizedPolicyVersionId = localizedPolicyVersionId;
            Body = body;
        }
    }

    // AdminLocalizedVersionsSetDefaultRequest — Sets a localized policy version as the default
    // PATCH /agreement/admin/namespaces/{namespace}/localized-policy-versions/{localizedPolicyVersionId}/default
    public class AdminLocalizedVersionsSetDefaultRequest
    {
        // Required
        public string LocalizedPolicyVersionId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminLocalizedVersionsSetDefaultRequest(string localizedPolicyVersionId)
        {
            LocalizedPolicyVersionId = localizedPolicyVersionId;
        }
    }


    // AdminLocalizedVersionsResource — admin-scoped localized-versions operations.
    public class AdminLocalizedVersionsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminLocalizedVersionsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Deletes a localized policy version</summary>
        /// <remarks>
        /// <para>Deletes a localized policy version. Deletion succeeds only if the parent policy version is not active and no user has accepted the localized version.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEGAL [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>localizedPolicyVersionId: ID of the localized policy version to delete.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a localized policy version
        // DELETE /agreement/admin/namespaces/{namespace}/localized-policy-versions/versions/{localizedPolicyVersionId}
        public async Task DeleteAsync(
            AdminLocalizedVersionsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/agreement/admin/namespaces/{namespace}/localized-policy-versions/versions/{localizedPolicyVersionId}")
                .WithPathParam("localizedPolicyVersionId", req.LocalizedPolicyVersionId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves localized versions of a country-specific policy</summary>
        /// <remarks>
        /// <para>Retrieve versions of a particular country-specific policy.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEGAL [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>policyVersionId: ID of the policy version to retrieve localized versions for.</description></item>
        /// </list>
        /// </remarks>
        // List — Retrieves localized versions of a country-specific policy
        // GET /agreement/admin/namespaces/{namespace}/localized-policy-versions/versions/{policyVersionId}
        public async Task<List<LegalModels.RetrieveLocalizedPolicyVersionResponse>> ListAsync(
            AdminLocalizedVersionsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/agreement/admin/namespaces/{namespace}/localized-policy-versions/versions/{policyVersionId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("policyVersionId", req.PolicyVersionId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<LegalModels.RetrieveLocalizedPolicyVersionResponse>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a localized version of a country-specific policy</summary>
        /// <remarks>
        /// <para>Create a version of a particular country-specific policy.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEGAL [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>policyVersionId: ID of the policy version to create a localized version under.</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a localized version of a country-specific policy
        // POST /agreement/admin/namespaces/{namespace}/localized-policy-versions/versions/{policyVersionId}
        public async Task<LegalModels.CreateLocalizedPolicyVersionResponse> CreateAsync(
            AdminLocalizedVersionsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/agreement/admin/namespaces/{namespace}/localized-policy-versions/versions/{policyVersionId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("policyVersionId", req.PolicyVersionId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LegalModels.CreateLocalizedPolicyVersionResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a localized version of a country-specific policy</summary>
        /// <remarks>
        /// <para>Retrieve a version of a particular country-specific policy.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEGAL [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>localizedPolicyVersionId: ID of the localized policy version to retrieve.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a localized version of a country-specific policy
        // GET /agreement/admin/namespaces/{namespace}/localized-policy-versions/{localizedPolicyVersionId}
        public async Task<LegalModels.RetrieveLocalizedPolicyVersionResponse> GetAsync(
            AdminLocalizedVersionsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/agreement/admin/namespaces/{namespace}/localized-policy-versions/{localizedPolicyVersionId}")
                .WithPathParam("localizedPolicyVersionId", req.LocalizedPolicyVersionId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LegalModels.RetrieveLocalizedPolicyVersionResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a localized version of a country-specific policy</summary>
        /// <remarks>
        /// <para>Update a version of a particular country-specific policy.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEGAL [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>localizedPolicyVersionId: ID of the localized policy version to update.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a localized version of a country-specific policy
        // PUT /agreement/admin/namespaces/{namespace}/localized-policy-versions/{localizedPolicyVersionId}
        public async Task<LegalModels.UpdateLocalizedPolicyVersionResponse> UpdateAsync(
            AdminLocalizedVersionsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/agreement/admin/namespaces/{namespace}/localized-policy-versions/{localizedPolicyVersionId}")
                .WithPathParam("localizedPolicyVersionId", req.LocalizedPolicyVersionId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LegalModels.UpdateLocalizedPolicyVersionResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Requests a pre-signed URL for uploading a policy attachment</summary>
        /// <remarks>
        /// <para>Requests a pre-signed URL for uploading an attachment for a particular localized version of a base policy.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEGAL [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>localizedPolicyVersionId: ID of the localized policy version to attach a document to.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GenerateUploadUrl — Requests a pre-signed URL for uploading a policy attachment
        // POST /agreement/admin/namespaces/{namespace}/localized-policy-versions/{localizedPolicyVersionId}/attachments
        public async Task<LegalModels.UploadLocalizedPolicyVersionAttachmentResponse> GenerateUploadUrlAsync(
            AdminLocalizedVersionsGenerateUploadUrlRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/agreement/admin/namespaces/{namespace}/localized-policy-versions/{localizedPolicyVersionId}/attachments")
                .WithPathParam("localizedPolicyVersionId", req.LocalizedPolicyVersionId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LegalModels.UploadLocalizedPolicyVersionAttachmentResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Sets a localized policy version as the default</summary>
        /// <remarks>
        /// <para>Update a localized version policy to be the default.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEGAL [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>localizedPolicyVersionId: ID of the localized policy version to set as default.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // SetDefault — Sets a localized policy version as the default
        // PATCH /agreement/admin/namespaces/{namespace}/localized-policy-versions/{localizedPolicyVersionId}/default
        public async Task SetDefaultAsync(
            AdminLocalizedVersionsSetDefaultRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/agreement/admin/namespaces/{namespace}/localized-policy-versions/{localizedPolicyVersionId}/default")
                .WithPathParam("localizedPolicyVersionId", req.LocalizedPolicyVersionId)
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