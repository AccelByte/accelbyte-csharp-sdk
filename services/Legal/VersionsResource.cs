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





    // AdminVersionsDeleteRequest — Deletes a version of a policy
    // DELETE /agreement/admin/namespaces/{namespace}/policies/versions/{policyVersionId}
    public class AdminVersionsDeleteRequest
    {
        // Required
        public string PolicyVersionId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminVersionsDeleteRequest(string policyVersionId)
        {
            PolicyVersionId = policyVersionId;
        }
    }

    // AdminVersionsUpdateRequest — Updates a version of a policy
    // PATCH /agreement/admin/namespaces/{namespace}/policies/versions/{policyVersionId}
    public class AdminVersionsUpdateRequest
    {
        // Required
        public string PolicyVersionId { get; }
        public LegalModels.UpdatePolicyVersionRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminVersionsUpdateRequest(string policyVersionId, LegalModels.UpdatePolicyVersionRequest body)
        {
            PolicyVersionId = policyVersionId;
            Body = body;
        }
    }

    // AdminVersionsPublishRequest — Publishes a country-specific policy version
    // PATCH /agreement/admin/namespaces/{namespace}/policies/versions/{policyVersionId}/latest
    public class AdminVersionsPublishRequest
    {
        // Required
        public string PolicyVersionId { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? ShouldNotify { get; set; }

        public AdminVersionsPublishRequest(string policyVersionId)
        {
            PolicyVersionId = policyVersionId;
        }
    }

    // AdminVersionsUnpublishRequest — Revokes the published status of a policy version
    // PATCH /agreement/admin/namespaces/{namespace}/policies/versions/{policyVersionId}/unpublish
    public class AdminVersionsUnpublishRequest
    {
        // Required
        public string PolicyVersionId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminVersionsUnpublishRequest(string policyVersionId)
        {
            PolicyVersionId = policyVersionId;
        }
    }

    // AdminVersionsListRequest — Retrieves versions of a country-specific policy
    // GET /agreement/admin/namespaces/{namespace}/policies/{policyId}/versions
    public class AdminVersionsListRequest
    {
        // Required
        public string PolicyId { get; }

        // Optional
        public string Namespace { get; set; }
        public string VersionId { get; set; }

        public AdminVersionsListRequest(string policyId)
        {
            PolicyId = policyId;
        }
    }

    // AdminVersionsCreateRequest — Creates a version of a country-specific policy
    // POST /agreement/admin/namespaces/{namespace}/policies/{policyId}/versions
    public class AdminVersionsCreateRequest
    {
        // Required
        public string PolicyId { get; }
        public LegalModels.CreatePolicyVersionRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminVersionsCreateRequest(string policyId, LegalModels.CreatePolicyVersionRequest body)
        {
            PolicyId = policyId;
            Body = body;
        }
    }


    // AdminVersionsResource — admin-scoped versions operations.
    public class AdminVersionsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminVersionsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Deletes a version of a policy</summary>
        /// <remarks>
        /// <para>Deletes a policy version. Deletion succeeds only if the version has no publication record and no user has accepted it.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEGAL [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>policyVersionId: ID of the policy version to delete.</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a version of a policy
        // DELETE /agreement/admin/namespaces/{namespace}/policies/versions/{policyVersionId}
        public async Task DeleteAsync(
            AdminVersionsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/agreement/admin/namespaces/{namespace}/policies/versions/{policyVersionId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("policyVersionId", req.PolicyVersionId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Updates a version of a policy</summary>
        /// <remarks>
        /// <para>Update a particular policy version.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:*:LEGAL [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>policyVersionId: ID of the policy version to update.</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a version of a policy
        // PATCH /agreement/admin/namespaces/{namespace}/policies/versions/{policyVersionId}
        public async Task<LegalModels.UpdatePolicyVersionResponse> UpdateAsync(
            AdminVersionsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/agreement/admin/namespaces/{namespace}/policies/versions/{policyVersionId}")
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

            return JsonConvert.DeserializeObject<LegalModels.UpdatePolicyVersionResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Publishes a country-specific policy version</summary>
        /// <remarks>
        /// <para>Manually publish a version of a particular country-specific policy.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:*:LEGAL [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>policyVersionId: ID of the policy version to publish.</description></item>
        /// <item><description>shouldNotify: Whether to notify users when this version goes live.</description></item>
        /// </list>
        /// </remarks>
        // Publish — Publishes a country-specific policy version
        // PATCH /agreement/admin/namespaces/{namespace}/policies/versions/{policyVersionId}/latest
        public async Task PublishAsync(
            AdminVersionsPublishRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/agreement/admin/namespaces/{namespace}/policies/versions/{policyVersionId}/latest")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("policyVersionId", req.PolicyVersionId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("shouldNotify", req.ShouldNotify?.ToString().ToLower())
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Revokes the published status of a policy version</summary>
        /// <remarks>
        /// <para>Removes the published status from a policy version. The revert succeeds only if no user has accepted it.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:LEGAL [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>policyVersionId: ID of the policy version to revert to draft status.</description></item>
        /// </list>
        /// </remarks>
        // Unpublish — Revokes the published status of a policy version
        // PATCH /agreement/admin/namespaces/{namespace}/policies/versions/{policyVersionId}/unpublish
        public async Task UnpublishAsync(
            AdminVersionsUnpublishRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/agreement/admin/namespaces/{namespace}/policies/versions/{policyVersionId}/unpublish")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("policyVersionId", req.PolicyVersionId)
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves versions of a country-specific policy</summary>
        /// <remarks>
        /// <para>Retrieve a version of a particular country specific policy. If version is not provided, the Legal Service will assume caller requesting all versions from country-specific policy.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:*:LEGAL [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>policyId: ID of the policy to retrieve versions for.</description></item>
        /// <item><description>versionId: ID of a specific version to retrieve. Omit to retrieve all versions.</description></item>
        /// </list>
        /// </remarks>
        // List — Retrieves versions of a country-specific policy
        // GET /agreement/admin/namespaces/{namespace}/policies/{policyId}/versions
        public async Task<List<LegalModels.RetrievePolicyVersionResponse>> ListAsync(
            AdminVersionsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/agreement/admin/namespaces/{namespace}/policies/{policyId}/versions")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("policyId", req.PolicyId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("versionId", req.VersionId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<LegalModels.RetrievePolicyVersionResponse>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a version of a country-specific policy</summary>
        /// <remarks>
        /// <para>Create a version of a particular country-specific policy.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:*:LEGAL [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>policyId: ID of the policy to create a version under.</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a version of a country-specific policy
        // POST /agreement/admin/namespaces/{namespace}/policies/{policyId}/versions
        public async Task<LegalModels.CreatePolicyVersionResponse> CreateAsync(
            AdminVersionsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/agreement/admin/namespaces/{namespace}/policies/{policyId}/versions")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("policyId", req.PolicyId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LegalModels.CreatePolicyVersionResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}