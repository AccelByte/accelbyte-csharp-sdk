// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace AccelByte.SDK.Services.Ams.Models
{
    /// <summary>Request body for creating an AMS account.</summary>
    public class ApiAccountCreateRequest
    {
        /// <summary>Display name for the new AMS account.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
    }

    /// <summary>AMS account details returned after account creation.</summary>
    public class ApiAccountCreateResponse
    {
        [JsonProperty("Limits")]
        public ApiAccountLimits Limits { get; set; }
        /// <summary>Unique identifier for the AMS account.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Display name for the AMS account.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Namespaces associated with the AMS account.</summary>
        [JsonProperty("namespaces")]
        public List<string> Namespaces { get; set; }
    }

    /// <summary>Limits and quotas configured for an AMS account.</summary>
    public class ApiAccountLimits
    {
        /// <summary>Node classes the account can use for fleets.</summary>
        [JsonProperty("allowedNodeClasses")]
        public List<string>? AllowedNodeClasses { get; set; }
        /// <summary>Regions the account can use for fleets and services.</summary>
        [JsonProperty("allowedRegions")]
        public List<string>? AllowedRegions { get; set; }
        /// <summary>Fleet limit for the account.</summary>
        [JsonProperty("fleetCount")]
        public int? FleetCount { get; set; }
        /// <summary>Fleet virtual machine limit for the account.</summary>
        [JsonProperty("fleetVmCount")]
        public int? FleetVmCount { get; set; }
        /// <summary>Image storage quota for the account, in bytes.</summary>
        [JsonProperty("imageStorageQuotaBytes")]
        public long? ImageStorageQuotaBytes { get; set; }
    }

    /// <summary>Request body for linking an AMS account to a namespace.</summary>
    public class ApiAccountLinkRequest
    {
        /// <summary>Link token used to associate the account with the namespace.</summary>
        [JsonProperty("token")]
        public string Token { get; set; }
    }

    /// <summary>AMS account details returned after linking an account to a namespace.</summary>
    public class ApiAccountLinkResponse
    {
        [JsonProperty("Limits")]
        public ApiAccountLimits Limits { get; set; }
        /// <summary>Unique identifier for the AMS account.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Display name for the AMS account.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Namespaces associated with the AMS account.</summary>
        [JsonProperty("namespaces")]
        public List<string> Namespaces { get; set; }
    }

    /// <summary>Link token returned for associating an AMS account with a namespace.</summary>
    public class ApiAccountLinkTokenResponse
    {
        /// <summary>Link token used to associate the account with the namespace.</summary>
        [JsonProperty("token")]
        public string Token { get; set; }
    }

    /// <summary>AMS account details associated with the namespace.</summary>
    public class ApiAccountResponse
    {
        [JsonProperty("Limits")]
        public ApiAccountLimits Limits { get; set; }
        /// <summary>Unique identifier for the AMS account.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Display name for the AMS account.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Namespaces associated with the AMS account.</summary>
        [JsonProperty("namespaces")]
        public List<string> Namespaces { get; set; }
    }

    /// <summary>Available AMS regions returned by the service.</summary>
    public class ApiAMSRegionsResponse
    {
        /// <summary>List of region identifiers available for AMS fleets and services.</summary>
        [JsonProperty("regions")]
        public List<string>? Regions { get; set; }
    }

    /// <summary>List of artifacts returned by the artifact query.</summary>
    public class ApiArtifactListResponse
    {
        /// <summary>Artifacts that match the requested filters.</summary>
        [JsonProperty("data")]
        public List<ApiArtifactResponse> Data { get; set; }
        /// <summary>Total number of matching artifacts.</summary>
        [JsonProperty("totalData")]
        public int TotalData { get; set; }
    }

    /// <summary>Artifact details returned by the artifact APIs.</summary>
    public class ApiArtifactResponse
    {
        /// <summary>Artifact type collected for the dedicated server.</summary>
        [JsonProperty("artifactType")]
        public string ArtifactType { get; set; }
        [JsonProperty("createdOn")]
        public string CreatedOn { get; set; }
        /// <summary>Unique identifier for the dedicated server associated with the artifact.</summary>
        [JsonProperty("dsId")]
        public string DsId { get; set; }
        [JsonProperty("expiresOn")]
        public string ExpiresOn { get; set; }
        /// <summary>Filename of the stored artifact.</summary>
        [JsonProperty("filename")]
        public string Filename { get; set; }
        /// <summary>Unique identifier for the fleet associated with the artifact.</summary>
        [JsonProperty("fleetId")]
        public string FleetId { get; set; }
        /// <summary>Unique identifier for the artifact.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Unique identifier for the image associated with the artifact.</summary>
        [JsonProperty("imageId")]
        public string ImageId { get; set; }
        /// <summary>Namespace that owns the artifact.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Reason the system collected or generated the artifact.</summary>
        [JsonProperty("reason")]
        public string? Reason { get; set; }
        /// <summary>Region where the system collected the artifact.</summary>
        [JsonProperty("region")]
        public string Region { get; set; }
        /// <summary>Artifact size in bytes.</summary>
        [JsonProperty("sizeBytes")]
        public long SizeBytes { get; set; }
        /// <summary>Current status of the artifact.</summary>
        [JsonProperty("status")]
        public string Status { get; set; }
    }

    /// <summary>Sampling rule that controls whether the system collects an artifact type and at what rate.</summary>
    public class ApiArtifactSamplingRule
    {
        /// <summary>Whether the system should collect artifacts of this type.</summary>
        [JsonProperty("collect")]
        public bool Collect { get; set; }
        /// <summary>Percentage of matching artifacts to collect.</summary>
        [JsonProperty("percentage")]
        public long Percentage { get; set; }
    }

    /// <summary>Sampling rules grouped by artifact outcome type.</summary>
    public class ApiArtifactTypeSamplingRules
    {
        [JsonProperty("crashed")]
        public ApiArtifactSamplingRule Crashed { get; set; }
        [JsonProperty("success")]
        public ApiArtifactSamplingRule Success { get; set; }
        [JsonProperty("unclaimed")]
        public ApiArtifactSamplingRule? Unclaimed { get; set; }
    }

    /// <summary>Signed URL returned for downloading an artifact.</summary>
    public class ApiArtifactURLResponse
    {
        /// <summary>Signed URL clients can use to access the artifact.</summary>
        [JsonProperty("url")]
        public string Url { get; set; }
    }

    /// <summary>Artifact storage usage and quota information for a namespace.</summary>
    public class ApiArtifactUsageResponse
    {
        /// <summary>Total artifact storage quota for the namespace, in bytes.</summary>
        [JsonProperty("quotaBytes")]
        public long QuotaBytes { get; set; }
        /// <summary>Remaining artifact storage available for the namespace, in bytes.</summary>
        [JsonProperty("remainingBytes")]
        public long RemainingBytes { get; set; }
        /// <summary>Artifact storage currently used by the namespace, in bytes.</summary>
        [JsonProperty("usedBytes")]
        public long UsedBytes { get; set; }
    }

    /// <summary>Available capacity information for an instance type in a region.</summary>
    public class ApiCapacity
    {
        /// <summary>Region where the instance type capacity is available.</summary>
        [JsonProperty("region")]
        public string Region { get; set; }
        /// <summary>Number of virtual machines available for the instance type in the region.</summary>
        [JsonProperty("vmCount")]
        public int VmCount { get; set; }
    }

    /// <summary>Sampling rules for coredump artifact collection.</summary>
    public class ApiCoredumpSamplingRules
    {
        [JsonProperty("crashed")]
        public ApiArtifactSamplingRule Crashed { get; set; }
    }

    /// <summary>Request body for creating a development server configuration.</summary>
    public class ApiDevelopmentServerConfigurationCreateRequest
    {
        /// <summary>Command-line arguments passed to the development server process.</summary>
        [JsonProperty("commandLineArguments")]
        public string CommandLineArguments { get; set; }
        [JsonProperty("expiresAt")]
        public string? ExpiresAt { get; set; }
        /// <summary>Unique identifier for the image used by the development server configuration.</summary>
        [JsonProperty("imageId")]
        public string ImageId { get; set; }
        /// <summary>Name of the development server configuration.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
    }

    /// <summary>Response returned after creating a development server configuration.</summary>
    public class ApiDevelopmentServerConfigurationCreateResponse
    {
        /// <summary>Name of the created development server configuration.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
    }

    /// <summary>Development server configuration returned by the API.</summary>
    public class ApiDevelopmentServerConfigurationGetResponse
    {
        /// <summary>Command-line arguments passed to the development server process.</summary>
        [JsonProperty("commandLineArguments")]
        public string CommandLineArguments { get; set; }
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        [JsonProperty("expiresAt")]
        public string? ExpiresAt { get; set; }
        /// <summary>Unique identifier for the image used by the development server configuration.</summary>
        [JsonProperty("imageId")]
        public string ImageId { get; set; }
        /// <summary>Name of the development server configuration.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
    }

    /// <summary>Paginated list of development server configurations.</summary>
    public class ApiDevelopmentServerConfigurationListResponse
    {
        /// <summary>Development server configurations returned for the current page.</summary>
        [JsonProperty("data")]
        public List<ApiDevelopmentServerConfigurationGetResponse> Data { get; set; }
        [JsonProperty("paging")]
        public PaginationPaginationInfo Paging { get; set; }
        /// <summary>Total number of development server configurations matching the request.</summary>
        [JsonProperty("totalData")]
        public int TotalData { get; set; }
    }

    /// <summary>Request body for updating a development server configuration.</summary>
    public class ApiDevelopmentServerConfigurationUpdateRequest
    {
        /// <summary>Command-line arguments passed to the development server process.</summary>
        [JsonProperty("commandLineArguments")]
        public string? CommandLineArguments { get; set; }
        [JsonProperty("expiresAt")]
        public string? ExpiresAt { get; set; }
    }

    /// <summary>History event recorded for a dedicated server.</summary>
    public class ApiDSHistoryEvent
    {
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Process exit code recorded for the server event.</summary>
        [JsonProperty("exitCode")]
        public int ExitCode { get; set; }
        /// <summary>IP address assigned to the dedicated server during the event.</summary>
        [JsonProperty("ipAddress")]
        public string IpAddress { get; set; }
        /// <summary>Reason associated with the server history event.</summary>
        [JsonProperty("reason")]
        public string Reason { get; set; }
        /// <summary>Region where the dedicated server was running for the event.</summary>
        [JsonProperty("region")]
        public string Region { get; set; }
        /// <summary>Unique identifier for the dedicated server.</summary>
        [JsonProperty("serverId")]
        public string ServerId { get; set; }
        /// <summary>Unique identifier for the session associated with the server event.</summary>
        [JsonProperty("sessionId")]
        public string SessionId { get; set; }
        /// <summary>Status of the dedicated server during the event.</summary>
        [JsonProperty("status")]
        public string Status { get; set; }
    }

    /// <summary>Paged list of dedicated server history events.</summary>
    public class ApiDSHistoryList
    {
        /// <summary>History events included in the current page of results.</summary>
        [JsonProperty("events")]
        public List<ApiDSHistoryEvent> Events { get; set; }
        [JsonProperty("paging")]
        public ApiPagingInfo Paging { get; set; }
    }

    /// <summary>Dedicated server host configuration details.</summary>
    public class ApiDSHostConfiguration
    {
        /// <summary>Unique identifier for the host instance.</summary>
        [JsonProperty("instanceId")]
        public string InstanceId { get; set; }
        /// <summary>Infrastructure provider that hosts the instance.</summary>
        [JsonProperty("instanceProvider")]
        public string InstanceProvider { get; set; }
        /// <summary>Instance type used for the host machine.</summary>
        [JsonProperty("instanceType")]
        public string InstanceType { get; set; }
        /// <summary>Number of dedicated servers that can run on each virtual machine.</summary>
        [JsonProperty("serversPerVm")]
        public int ServersPerVm { get; set; }
    }

    /// <summary>Parameters that identify a host instance and its server density.</summary>
    public class ApiDSHostConfigurationParameters
    {
        /// <summary>Unique identifier for the host instance.</summary>
        [JsonProperty("instanceId")]
        public string InstanceId { get; set; }
        /// <summary>Number of dedicated servers that can run on the host instance.</summary>
        [JsonProperty("serversPerVm")]
        public int ServersPerVm { get; set; }
    }

    /// <summary>Artifact sampling rules applied to a fleet.</summary>
    public class ApiFleetArtifactsSampleRules
    {
        [JsonProperty("coredumps")]
        public ApiCoredumpSamplingRules Coredumps { get; set; }
        [JsonProperty("logs")]
        public ApiArtifactTypeSamplingRules Logs { get; set; }
    }

    /// <summary>Error details for a fleet item in a bulk action response.</summary>
    public class ApiFleetBulkActionErrorItemResponse
    {
        /// <summary>Human-readable error message for the bulk action failure.</summary>
        [JsonProperty("errorMessage")]
        public string? ErrorMessage { get; set; }
        /// <summary>Category of error returned for the bulk action failure.</summary>
        [JsonProperty("errorType")]
        public string? ErrorType { get; set; }
        /// <summary>Unique identifier for the fleet associated with the error.</summary>
        [JsonProperty("fleetId")]
        public string FleetId { get; set; }
    }

    /// <summary>Fleet IDs to delete in one bulk request.</summary>
    public class ApiFleetBulkDeleteRequest
    {
        /// <summary>Fleet identifiers to delete in the bulk request.</summary>
        [JsonProperty("fleetIds")]
        public List<string> FleetIds { get; set; }
    }

    /// <summary>Result summary for a bulk fleet delete request.</summary>
    public class ApiFleetBulkDeleteResponse
    {
        /// <summary>Fleet delete failures encountered while processing the bulk request.</summary>
        [JsonProperty("errors")]
        public List<ApiFleetBulkActionErrorItemResponse> Errors { get; set; }
        /// <summary>Number of fleets deleted successfully.</summary>
        [JsonProperty("successCount")]
        public int SuccessCount { get; set; }
        /// <summary>Total number of fleets included in the bulk delete request.</summary>
        [JsonProperty("totalCount")]
        public int TotalCount { get; set; }
    }

    /// <summary>Request body for claiming a fleet by claim keys.</summary>
    public class ApiFleetClaimByKeysReq
    {
        /// <summary>Claim keys used to identify an available fleet.</summary>
        [JsonProperty("claimKeys")]
        public List<string> ClaimKeys { get; set; }
        /// <summary>Regions to search when claiming a fleet.</summary>
        [JsonProperty("regions")]
        public List<string> Regions { get; set; }
        /// <summary>Unique identifier for the session requesting the fleet claim.</summary>
        [JsonProperty("sessionId")]
        public string SessionId { get; set; }
    }

    /// <summary>Request body for claiming a fleet in a specific region.</summary>
    public class ApiFleetClaimReq
    {
        /// <summary>Region where the client should claim the fleet.</summary>
        [JsonProperty("region")]
        public string Region { get; set; }
        /// <summary>Unique identifier for the session requesting the fleet claim.</summary>
        [JsonProperty("sessionId")]
        public string SessionId { get; set; }
    }

    /// <summary>Connection details for a successfully claimed fleet.</summary>
    public class ApiFleetClaimResponse
    {
        /// <summary>Unique identifier for the claimed fleet.</summary>
        [JsonProperty("fleetId")]
        public string FleetId { get; set; }
        /// <summary>IP address used to connect to the claimed fleet.</summary>
        [JsonProperty("ip")]
        public string Ip { get; set; }
        /// <summary>Named ports exposed by the claimed fleet.</summary>
        [JsonProperty("ports")]
        public Dictionary<string, long> Ports { get; set; }
        /// <summary>Region where the client claimed the fleet.</summary>
        [JsonProperty("region")]
        public string Region { get; set; }
        /// <summary>Unique identifier for the server assigned to the claimed fleet.</summary>
        [JsonProperty("serverId")]
        public string ServerId { get; set; }
    }

    /// <summary>Response returned after creating a fleet.</summary>
    public class ApiFleetCreateResponse
    {
        /// <summary>Unique identifier for the created fleet.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
    }

    /// <summary>Detailed fleet configuration and status information.</summary>
    public class ApiFleetGetResponse
    {
        /// <summary>Whether the fleet is active.</summary>
        [JsonProperty("active")]
        public bool Active { get; set; }
        /// <summary>Claim keys clients can use to claim the fleet.</summary>
        [JsonProperty("claimKeys")]
        public List<string> ClaimKeys { get; set; }
        [JsonProperty("dsHostConfiguration")]
        public ApiDSHostConfiguration DsHostConfiguration { get; set; }
        /// <summary>Name of the fallback fleet used when this fleet is unavailable.</summary>
        [JsonProperty("fallbackFleet")]
        public string FallbackFleet { get; set; }
        /// <summary>Time before the system hibernates an unused on-demand fleet, for example `1h`.</summary>
        [JsonProperty("hibernateAfterPeriod")]
        public string? HibernateAfterPeriod { get; set; }
        /// <summary>Unique identifier for the fleet.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        [JsonProperty("imageDeploymentProfile")]
        public ApiImageDeploymentProfile ImageDeploymentProfile { get; set; }
        /// <summary>Whether the fleet is a local fleet.</summary>
        [JsonProperty("isLocal")]
        public bool IsLocal { get; set; }
        /// <summary>Name of the fleet.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Whether the fleet uses on-demand capacity.</summary>
        [JsonProperty("onDemand")]
        public bool OnDemand { get; set; }
        /// <summary>Name of the primary fleet associated with this fleet.</summary>
        [JsonProperty("primaryFleet")]
        public string PrimaryFleet { get; set; }
        /// <summary>Region-specific configuration for the fleet.</summary>
        [JsonProperty("regions")]
        public List<ApiRegionConfig> Regions { get; set; }
        [JsonProperty("samplingRules")]
        public ApiFleetArtifactsSampleRules SamplingRules { get; set; }
    }

    /// <summary>Fleet summary returned in fleet list responses.</summary>
    public class ApiFleetListItemResponse
    {
        /// <summary>Whether the fleet is active.</summary>
        [JsonProperty("active")]
        public bool Active { get; set; }
        /// <summary>Regional server counts for the fleet.</summary>
        [JsonProperty("counts")]
        public List<ApiFleetRegionalServerCounts> Counts { get; set; }
        /// <summary>Name of the fallback fleet used when this fleet is unavailable.</summary>
        [JsonProperty("fallbackFleet")]
        public string FallbackFleet { get; set; }
        /// <summary>Unique identifier for the fleet.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Image name associated with the fleet.</summary>
        [JsonProperty("image")]
        public string Image { get; set; }
        /// <summary>Infrastructure provider used by the fleet.</summary>
        [JsonProperty("instanceProvider")]
        public string InstanceProvider { get; set; }
        /// <summary>Whether the fleet is a local fleet.</summary>
        [JsonProperty("isLocal")]
        public bool IsLocal { get; set; }
        /// <summary>Name of the fleet.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Whether the fleet uses on-demand capacity.</summary>
        [JsonProperty("onDemand")]
        public bool OnDemand { get; set; }
        /// <summary>Name of the primary fleet associated with this fleet.</summary>
        [JsonProperty("primaryFleet")]
        public string PrimaryFleet { get; set; }
        /// <summary>Regions where the fleet is available.</summary>
        [JsonProperty("regions")]
        public List<string> Regions { get; set; }
    }

    /// <summary>Paginated list of fleets.</summary>
    public class ApiFleetListResponse
    {
        /// <summary>Fleet summaries returned for the current page.</summary>
        [JsonProperty("fleets")]
        public List<ApiFleetListItemResponse> Fleets { get; set; }
        [JsonProperty("paging")]
        public PaginationPaginationInfo Paging { get; set; }
    }

    /// <summary>Parameters used to create or update a fleet.</summary>
    public class ApiFleetParameters
    {
        /// <summary>Whether the fleet is active.</summary>
        [JsonProperty("active")]
        public bool Active { get; set; }
        /// <summary>Claim keys clients can use to claim the fleet.</summary>
        [JsonProperty("claimKeys")]
        public List<string>? ClaimKeys { get; set; }
        [JsonProperty("dsHostConfiguration")]
        public ApiDSHostConfigurationParameters DsHostConfiguration { get; set; }
        /// <summary>Name of the fallback fleet used when this fleet is unavailable.</summary>
        [JsonProperty("fallbackFleet")]
        public string? FallbackFleet { get; set; }
        /// <summary>Time before an unused on-demand fleet hibernates, for example '1h'.</summary>
        [JsonProperty("hibernateAfterPeriod")]
        public string? HibernateAfterPeriod { get; set; }
        [JsonProperty("imageDeploymentProfile")]
        public ApiImageDeploymentProfile ImageDeploymentProfile { get; set; }
        /// <summary>Name of the fleet.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Whether the fleet uses on-demand capacity.</summary>
        [JsonProperty("onDemand")]
        public bool OnDemand { get; set; }
        /// <summary>Region-specific configuration for the fleet.</summary>
        [JsonProperty("regions")]
        public List<ApiRegionConfig> Regions { get; set; }
        [JsonProperty("samplingRules")]
        public ApiFleetArtifactsSampleRules? SamplingRules { get; set; }
    }

    /// <summary>Server and VM counts for a fleet in a specific region.</summary>
    public class ApiFleetRegionalServerCounts
    {
        /// <summary>Number of claimed servers in the region.</summary>
        [JsonProperty("claimedServerCount")]
        public int ClaimedServerCount { get; set; }
        /// <summary>Number of ready servers in the region.</summary>
        [JsonProperty("readyServerCount")]
        public int ReadyServerCount { get; set; }
        /// <summary>Region these counts apply to.</summary>
        [JsonProperty("region")]
        public string Region { get; set; }
        /// <summary>Number of virtual machines currently running in the region.</summary>
        [JsonProperty("runningVmCount")]
        public int RunningVmCount { get; set; }
        /// <summary>Target number of dedicated servers in the region.</summary>
        [JsonProperty("targetDsCount")]
        public int TargetDsCount { get; set; }
        /// <summary>Target number of virtual machines in the region.</summary>
        [JsonProperty("targetVmCount")]
        public int TargetVmCount { get; set; }
    }

    /// <summary>Connection details clients need to connect to a fleet server.</summary>
    public class ApiFleetServerConnectionInfoResponse
    {
        [JsonProperty("expiresAt")]
        public string ExpiresAt { get; set; }
        /// <summary>Host name or address for connecting to the fleet server.</summary>
        [JsonProperty("host")]
        public string Host { get; set; }
        /// <summary>Port used to connect to the fleet server log stream.</summary>
        [JsonProperty("logstreamPort")]
        public int LogstreamPort { get; set; }
        /// <summary>Secret token required to authenticate the connection.</summary>
        [JsonProperty("secret")]
        public string Secret { get; set; }
    }

    /// <summary>State transition event for a fleet server.</summary>
    public class ApiFleetServerHistoryEventResponse
    {
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Exit code reported for the server event.</summary>
        [JsonProperty("exitCode")]
        public int ExitCode { get; set; }
        /// <summary>Unique identifier for the fleet associated with the event.</summary>
        [JsonProperty("fleetId")]
        public string FleetId { get; set; }
        /// <summary>Server state after the event occurred.</summary>
        [JsonProperty("newState")]
        public string NewState { get; set; }
        /// <summary>Server state before the event occurred.</summary>
        [JsonProperty("oldState")]
        public string OldState { get; set; }
        /// <summary>Reason associated with the server state change.</summary>
        [JsonProperty("reason")]
        public string Reason { get; set; }
        /// <summary>Unique identifier for the server associated with the event.</summary>
        [JsonProperty("serverId")]
        public string ServerId { get; set; }
    }

    /// <summary>History of state changes for a fleet server.</summary>
    public class ApiFleetServerHistoryResponse
    {
        /// <summary>Server history events returned for the request.</summary>
        [JsonProperty("events")]
        public List<ApiFleetServerHistoryEventResponse> Events { get; set; }
    }

    /// <summary>Detailed information about a fleet server.</summary>
    public class ApiFleetServerInfoResponse
    {
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Unique identifier for the fleet associated with the server.</summary>
        [JsonProperty("fleetId")]
        public string FleetId { get; set; }
        /// <summary>Name of the fleet associated with the server.</summary>
        [JsonProperty("fleetName")]
        public string FleetName { get; set; }
        /// <summary>Command used to launch the server image.</summary>
        [JsonProperty("imageCmd")]
        public string ImageCmd { get; set; }
        /// <summary>Unique identifier for the image running on the server.</summary>
        [JsonProperty("imageId")]
        public string ImageId { get; set; }
        /// <summary>Instance type used to host the server.</summary>
        [JsonProperty("instanceType")]
        public string InstanceType { get; set; }
        /// <summary>IP address assigned to the server.</summary>
        [JsonProperty("ipAddress")]
        public string IpAddress { get; set; }
        /// <summary>Configured port mappings for the server.</summary>
        [JsonProperty("portConfiguration")]
        public List<ApiPortConfiguration> PortConfiguration { get; set; }
        /// <summary>Named ports exposed by the server.</summary>
        [JsonProperty("ports")]
        public Dictionary<string, long> Ports { get; set; }
        /// <summary>Region where the server is running.</summary>
        [JsonProperty("region")]
        public string Region { get; set; }
        /// <summary>Server configuration name associated with the server.</summary>
        [JsonProperty("serverConfiguration")]
        public string ServerConfiguration { get; set; }
        /// <summary>Unique identifier for the server.</summary>
        [JsonProperty("serverId")]
        public string ServerId { get; set; }
        /// <summary>Unique identifier for the session using the server.</summary>
        [JsonProperty("sessionId")]
        public string SessionId { get; set; }
        /// <summary>Current status of the server.</summary>
        [JsonProperty("status")]
        public string Status { get; set; }
    }

    /// <summary>Paginated fleet server listing with regional counts.</summary>
    public class ApiFleetServersResponse
    {
        [JsonProperty("paging")]
        public ApiPagingInfo Paging { get; set; }
        /// <summary>Regional server counts included with the response.</summary>
        [JsonProperty("regions")]
        public List<ApiFleetRegionalServerCounts> Regions { get; set; }
        /// <summary>Fleet servers returned for the current page.</summary>
        [JsonProperty("servers")]
        public List<ApiFleetServerInfoResponse> Servers { get; set; }
    }

    /// <summary>Deployment settings used to run an image.</summary>
    public class ApiImageDeploymentProfile
    {
        /// <summary>Command line used when launching the image.</summary>
        [JsonProperty("commandLine")]
        public string CommandLine { get; set; }
        /// <summary>Unique identifier for the image to deploy.</summary>
        [JsonProperty("imageId")]
        public string ImageId { get; set; }
        /// <summary>Port configurations exposed by the deployed image.</summary>
        [JsonProperty("portConfigurations")]
        public List<ApiPortConfiguration> PortConfigurations { get; set; }
        [JsonProperty("timeout")]
        public ApiTimeout? Timeout { get; set; }
    }

    /// <summary>Detailed metadata for an image.</summary>
    public class ApiImageDetails
    {
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Time when the system will delete the image.</summary>
        [JsonProperty("deleteAt")]
        public string? DeleteAt { get; set; }
        /// <summary>Executable file or entrypoint used by the image.</summary>
        [JsonProperty("executable")]
        public string Executable { get; set; }
        /// <summary>Unique identifier for the image.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Whether the system protects the image from deletion.</summary>
        [JsonProperty("isProtected")]
        public bool IsProtected { get; set; }
        /// <summary>Name of the image.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Fleets that currently reference the image.</summary>
        [JsonProperty("referencingFleets")]
        public List<ApiReferencingFleet> ReferencingFleets { get; set; }
        /// <summary>Size of the image in bytes.</summary>
        [JsonProperty("sizeInByte")]
        public long SizeInByte { get; set; }
        /// <summary>Current lifecycle status of the image.</summary>
        [JsonProperty("status")]
        public string Status { get; set; }
        /// <summary>Tags associated with the image.</summary>
        [JsonProperty("tags")]
        public List<string> Tags { get; set; }
        /// <summary>Target architecture supported by the image.</summary>
        [JsonProperty("targetArchitecture")]
        public string TargetArchitecture { get; set; }
        [JsonProperty("uploadedAt")]
        public string UploadedAt { get; set; }
        /// <summary>Identity of the user or system that uploaded the image.</summary>
        [JsonProperty("uploadedBy")]
        public string UploadedBy { get; set; }
    }

    /// <summary>Paginated list of images.</summary>
    public class ApiImageList
    {
        /// <summary>Images returned for the current page.</summary>
        [JsonProperty("images")]
        public List<ApiImageListItem> Images { get; set; }
        [JsonProperty("paging")]
        public ApiPagingInfo Paging { get; set; }
    }

    /// <summary>Summary metadata for an image in list responses.</summary>
    public class ApiImageListItem
    {
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Time when the system will delete the image.</summary>
        [JsonProperty("deleteAt")]
        public string? DeleteAt { get; set; }
        /// <summary>Executable file or entrypoint used by the image.</summary>
        [JsonProperty("executable")]
        public string Executable { get; set; }
        /// <summary>Unique identifier for the image.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Whether the system protects the image from deletion.</summary>
        [JsonProperty("isProtected")]
        public bool IsProtected { get; set; }
        /// <summary>Name of the image.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Number of development server configurations that reference the image.</summary>
        [JsonProperty("referencingConfigs")]
        public int ReferencingConfigs { get; set; }
        /// <summary>Number of fleets that reference the image.</summary>
        [JsonProperty("referencingFleets")]
        public int ReferencingFleets { get; set; }
        /// <summary>Size of the image in bytes.</summary>
        [JsonProperty("sizeInByte")]
        public long SizeInByte { get; set; }
        /// <summary>Current lifecycle status of the image.</summary>
        [JsonProperty("status")]
        public string Status { get; set; }
        /// <summary>Tags associated with the image.</summary>
        [JsonProperty("tags")]
        public List<string> Tags { get; set; }
        /// <summary>Target architecture supported by the image.</summary>
        [JsonProperty("targetArchitecture")]
        public string TargetArchitecture { get; set; }
        [JsonProperty("uploadedAt")]
        public string UploadedAt { get; set; }
        /// <summary>Identity of the user or system that uploaded the image.</summary>
        [JsonProperty("uploadedBy")]
        public string UploadedBy { get; set; }
    }

    /// <summary>Image storage usage and quota information.</summary>
    public class ApiImageStorage
    {
        /// <summary>Bytes currently used by images marked for deletion.</summary>
        [JsonProperty("currentMarkedForDeletionBytes")]
        public long CurrentMarkedForDeletionBytes { get; set; }
        /// <summary>Bytes currently used by stored images.</summary>
        [JsonProperty("currentUsageBytes")]
        public long CurrentUsageBytes { get; set; }
        /// <summary>Image storage quota in bytes.</summary>
        [JsonProperty("quotaBytes")]
        public long QuotaBytes { get; set; }
    }

    /// <summary>Request body for updating image metadata.</summary>
    public class ApiImageUpdate
    {
        /// <summary>Tags to add to the image.</summary>
        [JsonProperty("addedTags")]
        public List<string> AddedTags { get; set; }
        /// <summary>Whether the system should protect the image from deletion.</summary>
        [JsonProperty("isProtected")]
        public bool? IsProtected { get; set; }
        /// <summary>Updated name for the image.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }
        /// <summary>Tags to remove from the image.</summary>
        [JsonProperty("removedTags")]
        public List<string> RemovedTags { get; set; }
    }

    /// <summary>Available compute instance type details.</summary>
    public class ApiInstanceType
    {
        /// <summary>Capacity information for the instance type across regions.</summary>
        [JsonProperty("capacity")]
        public List<ApiCapacity> Capacity { get; set; }
        /// <summary>Human-readable description of the instance type.</summary>
        [JsonProperty("description")]
        public string Description { get; set; }
        /// <summary>Unique identifier for the instance type.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Whether the instance type is bare metal.</summary>
        [JsonProperty("isBaremetal")]
        public bool IsBaremetal { get; set; }
        /// <summary>Memory available on the instance type in GiB.</summary>
        [JsonProperty("memoryGiB")]
        public double MemoryGiB { get; set; }
        /// <summary>Lowest network or disk speed associated with the instance type.</summary>
        [JsonProperty("minSpeed")]
        public string MinSpeed { get; set; }
        /// <summary>Display name of the instance type.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Unique identifier for the account that owns the instance type.</summary>
        [JsonProperty("ownerAccountId")]
        public string OwnerAccountId { get; set; }
        /// <summary>Processor architecture supported by the instance type.</summary>
        [JsonProperty("processorArchitecture")]
        public string ProcessorArchitecture { get; set; }
        /// <summary>Infrastructure provider that offers the instance type.</summary>
        [JsonProperty("provider")]
        public string Provider { get; set; }
        /// <summary>Number of virtual CPUs available on the instance type.</summary>
        [JsonProperty("virtualCpu")]
        public int VirtualCpu { get; set; }
    }

    /// <summary>List of available instance types.</summary>
    public class ApiInstanceTypesResponse
    {
        /// <summary>Available instance types returned by the request.</summary>
        [JsonProperty("availableInstanceTypes")]
        public List<ApiInstanceType> AvailableInstanceTypes { get; set; }
    }

    /// <summary>Pagination metadata for list responses.</summary>
    public class ApiPagingInfo
    {
        /// <summary>Current page number in the result set.</summary>
        [JsonProperty("currentPage")]
        public int CurrentPage { get; set; }
        /// <summary>Whether another page exists after the current page.</summary>
        [JsonProperty("hasNext")]
        public bool HasNext { get; set; }
        /// <summary>Whether the result set spans more than one page.</summary>
        [JsonProperty("hasPages")]
        public bool HasPages { get; set; }
        /// <summary>Whether a page exists before the current page.</summary>
        [JsonProperty("hasPrev")]
        public bool HasPrev { get; set; }
        /// <summary>Cursor or link used to fetch the next page.</summary>
        [JsonProperty("next")]
        public string Next { get; set; }
        /// <summary>Page numbers available for navigation.</summary>
        [JsonProperty("pageNums")]
        public List<int> PageNums { get; set; }
        /// <summary>Cursor or link used to fetch the previous page.</summary>
        [JsonProperty("previous")]
        public string Previous { get; set; }
        /// <summary>Total number of items available across all pages.</summary>
        [JsonProperty("total")]
        public int Total { get; set; }
    }

    /// <summary>Named port configuration exposed by a server or image.</summary>
    public class ApiPortConfiguration
    {
        /// <summary>Name of the configured port.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Network protocol used by the port.</summary>
        [JsonProperty("protocol")]
        public string Protocol { get; set; }
    }

    /// <summary>Quality-of-service connection details for a region.</summary>
    public class ApiQoSEndpointResponse
    {
        /// <summary>QoS servers returned for the region.</summary>
        [JsonProperty("servers")]
        public List<ApiQoSServer> Servers { get; set; }
    }

    /// <summary>Quality-of-service server details.</summary>
    public class ApiQoSServer
    {
        /// <summary>Alias used to identify the QoS server.</summary>
        [JsonProperty("alias")]
        public string Alias { get; set; }
        /// <summary>IP address of the QoS server.</summary>
        [JsonProperty("ip")]
        public string Ip { get; set; }
        [JsonProperty("last_update")]
        public string LastUpdate { get; set; }
        /// <summary>Port used to access the QoS server.</summary>
        [JsonProperty("port")]
        public int Port { get; set; }
        /// <summary>Region where the QoS server runs.</summary>
        [JsonProperty("region")]
        public string Region { get; set; }
        /// <summary>Current status of the QoS server.</summary>
        [JsonProperty("status")]
        public string Status { get; set; }
    }

    /// <summary>Fleet reference associated with an image.</summary>
    public class ApiReferencingFleet
    {
        /// <summary>Environment where the fleet reference exists.</summary>
        [JsonProperty("environment")]
        public string Environment { get; set; }
        /// <summary>Unique identifier for the referencing fleet.</summary>
        [JsonProperty("fleetId")]
        public string FleetId { get; set; }
        /// <summary>Namespace that owns the referencing fleet.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
    }

    /// <summary>Per-region fleet scaling configuration.</summary>
    public class ApiRegionConfig
    {
        /// <summary>Servers kept ready in the region buffer.</summary>
        [JsonProperty("bufferSize")]
        public int BufferSize { get; set; }
        /// <summary>Whether the region buffer size adjusts dynamically.</summary>
        [JsonProperty("dynamicBuffer")]
        public bool DynamicBuffer { get; set; }
        /// <summary>Server limit for the region.</summary>
        [JsonProperty("maxServerCount")]
        public int MaxServerCount { get; set; }
        /// <summary>Server floor for the region.</summary>
        [JsonProperty("minServerCount")]
        public int MinServerCount { get; set; }
        /// <summary>Region these scaling settings apply to.</summary>
        [JsonProperty("region")]
        public string Region { get; set; }
        [JsonProperty("state")]
        public string? State { get; set; }
    }

    /// <summary>Contains fleet timeout configuration.  Fields accept duration strings (e.g. '30s', '1h30m'), an integer number of seconds.</summary>
    public class ApiTimeout
    {
        /// <summary>Time clients have to claim the dedicated server after creation, for example `4h`.</summary>
        [JsonProperty("claim")]
        public long? Claim { get; set; }
        /// <summary>Time allowed for the DS to become ready, for example '30s'.</summary>
        [JsonProperty("creation")]
        public long? Creation { get; set; }
        /// <summary>Time allowed for the DS to drain gracefully after a drain signal before termination, for example '30s'.</summary>
        [JsonProperty("drain")]
        public long? Drain { get; set; }
        /// <summary>Time the game session can run, for example `1h30m`.</summary>
        [JsonProperty("session")]
        public long? Session { get; set; }
        /// <summary>Time allowed for the DS to remain unresponsive before termination, for example '1m'.</summary>
        [JsonProperty("unresponsive")]
        public long? Unresponsive { get; set; }
    }

    /// <summary>Request body for updating a server.</summary>
    public class ApiUpdateServerRequest
    {
        /// <summary>Updated status to apply to the server.</summary>
        [JsonProperty("status")]
        public string Status { get; set; }
    }

    /// <summary>Cursor-based pagination metadata for list responses.</summary>
    public class PaginationPaginationInfo
    {
        /// <summary>Cursor or link used to fetch the first page.</summary>
        [JsonProperty("first")]
        public string First { get; set; }
        /// <summary>Cursor or link used to fetch the last page.</summary>
        [JsonProperty("last")]
        public string Last { get; set; }
        /// <summary>Cursor or link used to fetch the next page.</summary>
        [JsonProperty("next")]
        public string Next { get; set; }
        /// <summary>Cursor or link used to fetch the previous page.</summary>
        [JsonProperty("previous")]
        public string Previous { get; set; }
        /// <summary>Total number of items available across all pages.</summary>
        [JsonProperty("total")]
        public int Total { get; set; }
    }

    /// <summary>Standard error response returned by the API.</summary>
    public class ResponseErrorResponse
    {
        /// <summary>Human-readable error message.</summary>
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
        /// <summary>Category of error returned by the API.</summary>
        [JsonProperty("errorType")]
        public string ErrorType { get; set; }
        /// <summary>Trace identifier clients can use to correlate logs for the error.</summary>
        [JsonProperty("traceId")]
        public string TraceId { get; set; }
    }

}