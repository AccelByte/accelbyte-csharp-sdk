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





    // AdminArtifactsGetRequest — Retrieves all artifacts that match the provided criteria
    // GET /ams/v1/admin/namespaces/{namespace}/artifacts
    public class AdminArtifactsGetRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string ArtifactType { get; set; }
        public long? Count { get; set; }
        public DateTime? EndDate { get; set; }
        public string FleetID { get; set; }
        public string ImageID { get; set; }
        public long? MaxSize { get; set; }
        public long? MinSize { get; set; }
        public long? Offset { get; set; }
        public string Region { get; set; }
        public string ServerId { get; set; }
        public string SortBy { get; set; }
        public string SortDirection { get; set; }
        public DateTime? StartDate { get; set; }
        public string Status { get; set; }

        public AdminArtifactsGetRequest()
        {
        }
    }

    // AdminArtifactsBulkDeleteRequest — Deletes artifacts in bulk that match any of the provided criteria
    // DELETE /ams/v1/admin/namespaces/{namespace}/artifacts
    public class AdminArtifactsBulkDeleteRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string ArtifactType { get; set; }
        public string FleetId { get; set; }
        public DateTime? UploadedBefore { get; set; }

        public AdminArtifactsBulkDeleteRequest()
        {
        }
    }

    // AdminArtifactsGetUsageRequest — Retrieves artifact storage usage for the namespace
    // GET /ams/v1/admin/namespaces/{namespace}/artifacts/usage
    public class AdminArtifactsGetUsageRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminArtifactsGetUsageRequest()
        {
        }
    }

    // AdminArtifactsDeleteRequest — Deletes a specified artifact
    // DELETE /ams/v1/admin/namespaces/{namespace}/artifacts/{artifactID}
    public class AdminArtifactsDeleteRequest
    {
        // Required
        public string ArtifactID { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminArtifactsDeleteRequest(string artifactID)
        {
            ArtifactID = artifactID;
        }
    }

    // AdminArtifactsGetDownloadUrlRequest — Retrieves a signed URL for a specific artifact
    // GET /ams/v1/admin/namespaces/{namespace}/artifacts/{artifactID}/url
    public class AdminArtifactsGetDownloadUrlRequest
    {
        // Required
        public string ArtifactID { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminArtifactsGetDownloadUrlRequest(string artifactID)
        {
            ArtifactID = artifactID;
        }
    }

    // AdminArtifactsGetFleetSamplingRulesRequest — Returns the sampling rules for a fleet
    // GET /ams/v1/admin/namespaces/{namespace}/fleets/{fleetID}/artifacts-sampling-rules
    public class AdminArtifactsGetFleetSamplingRulesRequest
    {
        // Required
        public string FleetID { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminArtifactsGetFleetSamplingRulesRequest(string fleetID)
        {
            FleetID = fleetID;
        }
    }

    // AdminArtifactsSetFleetSamplingRulesRequest — Sets sampling rules for a fleet
    // PUT /ams/v1/admin/namespaces/{namespace}/fleets/{fleetID}/artifacts-sampling-rules
    public class AdminArtifactsSetFleetSamplingRulesRequest
    {
        // Required
        public string FleetID { get; }
        public AmsModels.ApiFleetArtifactsSampleRules Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminArtifactsSetFleetSamplingRulesRequest(string fleetID, AmsModels.ApiFleetArtifactsSampleRules body)
        {
            FleetID = fleetID;
            Body = body;
        }
    }


    // AdminArtifactsResource — admin-scoped artifacts operations.
    public class AdminArtifactsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminArtifactsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves all artifacts that match the provided criteria</summary>
        /// <remarks>
        /// <para>Returns artifacts that match the provided search criteria. When you omit a filter, the operation does not filter results by that field.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:AMS:ARTIFACT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>artifactType: Artifact type to include. Valid values: log, coredump.</description></item>
        /// <item><description>count: Defines the largest number of records returned in one page.</description></item>
        /// <item><description>endDate: Omit artifacts with collection dates newer than</description></item>
        /// <item><description>fleetID: Fleet ID filter for the artifact query.</description></item>
        /// <item><description>imageID: Image ID filter for the artifact query.</description></item>
        /// <item><description>maxSize: Largest artifact size to include, in bytes.</description></item>
        /// <item><description>minSize: Smallest artifact size to include, in bytes.</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>region: Region filter for the artifact query.</description></item>
        /// <item><description>serverId: Server ID filter for the artifact query.</description></item>
        /// <item><description>sortBy: Field name to sort the artifact</description></item>
        /// <item><description>sortDirection: Sort order for the returned artifacts.</description></item>
        /// <item><description>startDate: Omit artifacts with collection dates older than</description></item>
        /// <item><description>status: Artifact processing status. Valid values: success, skipped_sample, skipped_usage, failed.</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves all artifacts that match the provided criteria
        // GET /ams/v1/admin/namespaces/{namespace}/artifacts
        public async Task<AmsModels.ApiArtifactListResponse> GetAsync(
            AdminArtifactsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ams/v1/admin/namespaces/{namespace}/artifacts")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("artifactType", req.ArtifactType)
                .WithQueryParamOptional("count", req.Count?.ToString())
                .WithQueryParamOptional("endDate", req.EndDate?.ToString())
                .WithQueryParamOptional("fleetID", req.FleetID)
                .WithQueryParamOptional("imageID", req.ImageID)
                .WithQueryParamOptional("maxSize", req.MaxSize?.ToString())
                .WithQueryParamOptional("minSize", req.MinSize?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("region", req.Region)
                .WithQueryParamOptional("serverId", req.ServerId)
                .WithQueryParamOptional("sortBy", req.SortBy)
                .WithQueryParamOptional("sortDirection", req.SortDirection)
                .WithQueryParamOptional("startDate", req.StartDate?.ToString())
                .WithQueryParamOptional("status", req.Status)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AmsModels.ApiArtifactListResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes artifacts in bulk that match any of the provided criteria</summary>
        /// <remarks>
        /// <para>Deletes artifacts in bulk that match the provided filters.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ARMADA [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>artifactType: Artifact type filter. Repeat this parameter to target more than one artifact type.</description></item>
        /// <item><description>fleetId: Fleet ID filter. Repeat this parameter to target artifacts from more than one fleet.</description></item>
        /// <item><description>uploadedBefore: Uploaded before date</description></item>
        /// </list>
        /// </remarks>
        // BulkDelete — Deletes artifacts in bulk that match any of the provided criteria
        // DELETE /ams/v1/admin/namespaces/{namespace}/artifacts
        public async Task BulkDeleteAsync(
            AdminArtifactsBulkDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/ams/v1/admin/namespaces/{namespace}/artifacts")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("artifactType", req.ArtifactType)
                .WithQueryParamOptional("fleetId", req.FleetId)
                .WithQueryParamOptional("uploadedBefore", req.UploadedBefore?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves artifact storage usage for the namespace</summary>
        /// <remarks>
        /// <para>Retrieves artifact storage usage for the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:AMS:ARTIFACT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetUsage — Retrieves artifact storage usage for the namespace
        // GET /ams/v1/admin/namespaces/{namespace}/artifacts/usage
        public async Task<AmsModels.ApiArtifactUsageResponse> GetUsageAsync(
            AdminArtifactsGetUsageRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ams/v1/admin/namespaces/{namespace}/artifacts/usage")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AmsModels.ApiArtifactUsageResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a specified artifact</summary>
        /// <remarks>
        /// <para>Deletes the specified artifact.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:AMS:ARTIFACT [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>artifactID: Unique identifier for the artifact to delete.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a specified artifact
        // DELETE /ams/v1/admin/namespaces/{namespace}/artifacts/{artifactID}
        public async Task DeleteAsync(
            AdminArtifactsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/ams/v1/admin/namespaces/{namespace}/artifacts/{artifactID}")
                .WithPathParam("artifactID", req.ArtifactID)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves a signed URL for a specific artifact</summary>
        /// <remarks>
        /// <para>Retrieves a signed URL for the specified artifact.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:AMS:ARTIFACT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>artifactID: Unique identifier for the artifact to download.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetDownloadUrl — Retrieves a signed URL for a specific artifact
        // GET /ams/v1/admin/namespaces/{namespace}/artifacts/{artifactID}/url
        public async Task<AmsModels.ApiArtifactURLResponse> GetDownloadUrlAsync(
            AdminArtifactsGetDownloadUrlRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ams/v1/admin/namespaces/{namespace}/artifacts/{artifactID}/url")
                .WithPathParam("artifactID", req.ArtifactID)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AmsModels.ApiArtifactURLResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Returns the sampling rules for a fleet</summary>
        /// <remarks>
        /// <para>Retrieves artifact sampling rules for the specified fleet.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:AMS:ARTIFACT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>fleetID: Unique identifier for the fleet.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetFleetSamplingRules — Returns the sampling rules for a fleet
        // GET /ams/v1/admin/namespaces/{namespace}/fleets/{fleetID}/artifacts-sampling-rules
        public async Task<AmsModels.ApiFleetArtifactsSampleRules> GetFleetSamplingRulesAsync(
            AdminArtifactsGetFleetSamplingRulesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ams/v1/admin/namespaces/{namespace}/fleets/{fleetID}/artifacts-sampling-rules")
                .WithPathParam("fleetID", req.FleetID)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AmsModels.ApiFleetArtifactsSampleRules>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Sets sampling rules for a fleet</summary>
        /// <remarks>
        /// <para>Sets artifact sampling rules for the specified fleet.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:AMS:ARTIFACT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>fleetID: Unique identifier for the fleet whose artifact sampling rules to update.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // SetFleetSamplingRules — Sets sampling rules for a fleet
        // PUT /ams/v1/admin/namespaces/{namespace}/fleets/{fleetID}/artifacts-sampling-rules
        public async Task<AmsModels.ApiFleetArtifactsSampleRules> SetFleetSamplingRulesAsync(
            AdminArtifactsSetFleetSamplingRulesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/ams/v1/admin/namespaces/{namespace}/fleets/{fleetID}/artifacts-sampling-rules")
                .WithPathParam("fleetID", req.FleetID)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AmsModels.ApiFleetArtifactsSampleRules>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}