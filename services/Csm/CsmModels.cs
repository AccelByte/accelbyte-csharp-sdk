// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace AccelByte.SDK.Services.Csm.Models
{
    public class ApimodelAppConfigV5DataItem
    {
        [JsonProperty("applyMask")]
        public bool? ApplyMask { get; set; }
        [JsonProperty("configId")]
        public string ConfigId { get; set; }
        [JsonProperty("configName")]
        public string ConfigName { get; set; }
        [JsonProperty("configType")]
        public string ConfigType { get; set; }
        [JsonProperty("deploymentStatus")]
        public string DeploymentStatus { get; set; }
        [JsonProperty("description")]
        public string? Description { get; set; }
        [JsonProperty("editable")]
        public bool Editable { get; set; }
        [JsonProperty("isHidden")]
        public bool IsHidden { get; set; }
        [JsonProperty("source")]
        public string? Source { get; set; }
        [JsonProperty("value")]
        public string Value { get; set; }
    }

    public class ApimodelAppDebugInfoResponse
    {
        [JsonProperty("allowedInterceptedPorts")]
        public List<DomainAllowedInterceptedPort> AllowedInterceptedPorts { get; set; }
        [JsonProperty("appStatus")]
        public string AppStatus { get; set; }
        [JsonProperty("debugPods")]
        public List<DomainDebugPod> DebugPods { get; set; }
        [JsonProperty("exposedServices")]
        public List<DomainExposedService> ExposedServices { get; set; }
        [JsonProperty("isDebugModeEnabled")]
        public bool IsDebugModeEnabled { get; set; }
        [JsonProperty("isDebugSessionConnected")]
        public bool IsDebugSessionConnected { get; set; }
    }

    /// <summary>Extend app details, including deployment status, service URLs, and resource configuration.</summary>
    public class ApimodelAppItem
    {
        /// <summary>Unique identifier for the app.</summary>
        [JsonProperty("appId")]
        public string AppId { get; set; }
        /// <summary>Name of the extend app.</summary>
        [JsonProperty("appName")]
        public string AppName { get; set; }
        /// <summary>ARN of the app's container image repository.</summary>
        [JsonProperty("appRepoArn")]
        public string? AppRepoArn { get; set; }
        /// <summary>URL of the app's container image repository.</summary>
        [JsonProperty("appRepoUrl")]
        public string? AppRepoUrl { get; set; }
        /// <summary>Current deployment status of the app.</summary>
        [JsonProperty("appStatus")]
        public ApimodelAppItemAppStatus AppStatus { get; set; }
        [JsonProperty("autoscaling")]
        public ApimodelAutoscalingResponse? Autoscaling { get; set; }
        /// <summary>Base URL path for the app's service endpoints.</summary>
        [JsonProperty("basePath")]
        public string? BasePath { get; set; }
        [JsonProperty("cpu")]
        public ApimodelCPUResponse? Cpu { get; set; }
        /// <summary>Timestamp of app creation. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Timestamp of app deletion, if applicable. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("deletedAt")]
        public string? DeletedAt { get; set; }
        /// <summary>Timestamp of the most recent deployment. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("deploymentCreatedAt")]
        public string? DeploymentCreatedAt { get; set; }
        /// <summary>Unique identifier of the most recent deployment.</summary>
        [JsonProperty("deploymentId")]
        public string? DeploymentId { get; set; }
        /// <summary>Image tag used in the most recent deployment.</summary>
        [JsonProperty("deploymentImageTag")]
        public string? DeploymentImageTag { get; set; }
        /// <summary>Optional description of the app.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        [JsonProperty("enableDebugMode")]
        public bool EnableDebugMode { get; set; }
        /// <summary>Name of the game namespace the app belongs to.</summary>
        [JsonProperty("gameName")]
        public string GameName { get; set; }
        /// <summary>Whether the running deployment reflects the latest resource configuration.</summary>
        [JsonProperty("isResourceApplied")]
        public bool IsResourceApplied { get; set; }
        [JsonProperty("memory")]
        public ApimodelMemoryResponse? Memory { get; set; }
        /// <summary>Status message with details about the current app state.</summary>
        [JsonProperty("message")]
        public string? Message { get; set; }
        [JsonProperty("redeploymentInfo")]
        public DomainAppRedeploymentInfo? RedeploymentInfo { get; set; }
        [JsonProperty("replica")]
        public ApimodelReplicaResponse? Replica { get; set; }
        /// <summary>Extension scenario type for the app. Valid values: `function-override`, `service-extension`, `event-handler`.</summary>
        [JsonProperty("scenario")]
        public ApimodelAppItemScenario Scenario { get; set; }
        /// <summary>Publicly accessible URL of the app's service.</summary>
        [JsonProperty("servicePublicURL")]
        public string? ServicePublicURL { get; set; }
        /// <summary>Internal service URL for the app.</summary>
        [JsonProperty("serviceURL")]
        public string? ServiceURL { get; set; }
        /// <summary>Timestamp when the app was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>VM sharing configuration applied to the app.</summary>
        [JsonProperty("vmSharingConfiguration")]
        public string VmSharingConfiguration { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelAppItemAppStatus
    {
        [EnumMember(Value = "app-creating")]
        Appcreating,
        [EnumMember(Value = "app-creation-failed")]
        Appcreationfailed,
        [EnumMember(Value = "app-creation-timeout")]
        Appcreationtimeout,
        [EnumMember(Value = "app-undeployed")]
        Appundeployed,
        [EnumMember(Value = "deployment-in-progress")]
        Deploymentinprogress,
        [EnumMember(Value = "deployment-failed")]
        Deploymentfailed,
        [EnumMember(Value = "deployment-timeout")]
        Deploymenttimeout,
        [EnumMember(Value = "deployment-running")]
        Deploymentrunning,
        [EnumMember(Value = "deployment-down")]
        Deploymentdown,
        [EnumMember(Value = "app-stopping")]
        Appstopping,
        [EnumMember(Value = "app-stop-failed")]
        Appstopfailed,
        [EnumMember(Value = "app-stop-timeout")]
        Appstoptimeout,
        [EnumMember(Value = "app-stopped")]
        Appstopped,
        [EnumMember(Value = "app-removing")]
        Appremoving,
        [EnumMember(Value = "app-removed")]
        Appremoved,
        [EnumMember(Value = "app-remove-timeout")]
        Appremovetimeout
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelAppItemScenario
    {
        [EnumMember(Value = "event-handler")]
        Eventhandler,
        [EnumMember(Value = "function-override")]
        Functionoverride,
        [EnumMember(Value = "service-extension")]
        Serviceextension
    }

    public class ApimodelAppLogExportListItem
    {
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        [JsonProperty("downloadedAt")]
        public string? DownloadedAt { get; set; }
        [JsonProperty("endTime")]
        public string EndTime { get; set; }
        [JsonProperty("expiresAt")]
        public string? ExpiresAt { get; set; }
        [JsonProperty("exportId")]
        public string ExportId { get; set; }
        [JsonProperty("message")]
        public string? Message { get; set; }
        [JsonProperty("startTime")]
        public string StartTime { get; set; }
        [JsonProperty("status")]
        public string Status { get; set; }
    }

    public class ApimodelApplyAppConfigV5Request
    {
        [JsonProperty("autoscaling")]
        public CreateappparamsAutoscalingRequest? Autoscaling { get; set; }
        [JsonProperty("cpu")]
        public CreateappparamsCPURequest? Cpu { get; set; }
        [JsonProperty("description")]
        public string? Description { get; set; }
        [JsonProperty("memory")]
        public CreateappparamsMemoryRequest? Memory { get; set; }
        [JsonProperty("permissions")]
        public List<ApimodelApplyPermissionItem>? Permissions { get; set; }
        [JsonProperty("replica")]
        public CreateappparamsReplicaRequest? Replica { get; set; }
        [JsonProperty("scenario")]
        public string Scenario { get; set; }
        [JsonProperty("secrets")]
        public List<ApimodelApplyConfigItem>? Secrets { get; set; }
        [JsonProperty("variables")]
        public List<ApimodelApplyConfigItem>? Variables { get; set; }
        [JsonProperty("vmSharingConfiguration")]
        public string? VmSharingConfiguration { get; set; }
    }

    public class ApimodelApplyConfigItem
    {
        [JsonProperty("name")]
        public string Name { get; set; }
        [JsonProperty("value")]
        public string Value { get; set; }
    }

    public class ApimodelApplyPermissionItem
    {
        [JsonProperty("action")]
        public int Action { get; set; }
        [JsonProperty("resource")]
        public string Resource { get; set; }
    }

    public class ApimodelAppResourceRecommendationV5Response
    {
        /// <summary>Confidence tier of the recommendation.</summary>
        [JsonProperty("confidence")]
        public ApimodelAppResourceRecommendationV5ResponseConfidence Confidence { get; set; }
        /// <summary>The app's current, deployed resource configuration.</summary>
        [JsonProperty("current")]
        public ApimodelRecommendationCurrentState Current { get; set; }
        /// <summary>Single-app cost/footprint impact of adopting the recommendation.</summary>
        [JsonProperty("impact")]
        public ApimodelRecommendationImpact Impact { get; set; }
        /// <summary>Human-readable explanation of how the recommendation was derived.</summary>
        [JsonProperty("reasoning")]
        public List<string> Reasoning { get; set; }
        /// <summary>The recommended CPU/memory sizing.</summary>
        [JsonProperty("recommendation")]
        public ApimodelRecommendationValues Recommendation { get; set; }
        /// <summary>Observed CPU/memory usage this recommendation is based on.</summary>
        [JsonProperty("usage")]
        public ApimodelRecommendationUsage Usage { get; set; }
        /// <summary>Human-readable warnings about data quality or clamped values, if any.</summary>
        [JsonProperty("warnings")]
        public List<string> Warnings { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelAppResourceRecommendationV5ResponseConfidence
    {
        [EnumMember(Value = "High")]
        High,
        [EnumMember(Value = "Low")]
        Low,
        [EnumMember(Value = "Medium")]
        Medium
    }

    public class ApimodelAppStatusProgressStep
    {
        [JsonProperty("finished_at")]
        public string? FinishedAt { get; set; }
        [JsonProperty("started_at")]
        public string? StartedAt { get; set; }
        [JsonProperty("status")]
        public string Status { get; set; }
        [JsonProperty("status_message")]
        public string? StatusMessage { get; set; }
        [JsonProperty("step")]
        public string Step { get; set; }
        [JsonProperty("step_order")]
        public long StepOrder { get; set; }
    }

    public class ApimodelAppUIResponse
    {
        /// <summary>Unique identifier for the App UI instance.</summary>
        [JsonProperty("appUiId")]
        public string AppUiId { get; set; }
        /// <summary>Base path under which the App UI assets are served.</summary>
        [JsonProperty("assetBasePath")]
        public string AssetBasePath { get; set; }
        /// <summary>Timestamp when the App UI instance was created. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Version label of the currently served App UI assets.</summary>
        [JsonProperty("currentFileVersion")]
        public string CurrentFileVersion { get; set; }
        /// <summary>Game namespace the App UI instance belongs to.</summary>
        [JsonProperty("gameNamespace")]
        public string GameNamespace { get; set; }
        /// <summary>Name of the App UI instance.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        [JsonProperty("publicIamClient")]
        public ApimodelPublicIAMClientResponse? PublicIamClient { get; set; }
        /// <summary>Timestamp when the App UI instance was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    /// <summary>Auto-scaling configuration specifying the target CPU usage threshold.</summary>
    public class ApimodelAutoscalingRequest
    {
        /// <summary>Target CPU usage percentage at which the app scales up.</summary>
        [JsonProperty("targetCPUUtilizationPercent")]
        public int TargetCPUUtilizationPercent { get; set; }
    }

    /// <summary>Autoscaling configuration for the extend app.</summary>
    public class ApimodelAutoscalingResponse
    {
        /// <summary>Target CPU usage percentage at which the app scales up.</summary>
        [JsonProperty("targetCPUUtilizationPercent")]
        public int TargetCPUUtilizationPercent { get; set; }
    }

    public class ApimodelBulkSaveNotificationSubscriberV5Item
    {
        [JsonProperty("displayName")]
        public string? DisplayName { get; set; }
        [JsonProperty("emailAddress")]
        public string? EmailAddress { get; set; }
        [JsonProperty("notificationType")]
        public Dictionary<string, bool> NotificationType { get; set; }
        [JsonProperty("subscriptionId")]
        public string SubscriptionId { get; set; }
        [JsonProperty("userId")]
        public string? UserId { get; set; }
    }

    public class ApimodelBulkSaveNotificationSubscriptionV5Response
    {
        [JsonProperty("maxSubscriptions")]
        public int MaxSubscriptions { get; set; }
        [JsonProperty("subscriptions")]
        public List<ApimodelBulkSaveNotificationSubscriberV5Item> Subscriptions { get; set; }
    }

    public class ApimodelBulkSubscribeV5Item
    {
        [JsonProperty("emailAddress")]
        public string? EmailAddress { get; set; }
        [JsonProperty("notificationType")]
        public Dictionary<string, bool> NotificationType { get; set; }
        [JsonProperty("userId")]
        public string? UserId { get; set; }
    }

    public class ApimodelBulkSubscribeV5Request
    {
        [JsonProperty("subscribers")]
        public List<ApimodelBulkSubscribeV5Item> Subscribers { get; set; }
    }

    /// <summary>CPU resource request for the extend app.</summary>
    public class ApimodelCPURequest
    {
        /// <summary>Requested CPU allocation in millicores.</summary>
        [JsonProperty("requestCPU")]
        public int RequestCPU { get; set; }
    }

    /// <summary>CPU resource configuration for the extend app.</summary>
    public class ApimodelCPUResponse
    {
        /// <summary>CPU allocation limit in millicores.</summary>
        [JsonProperty("cpuLimit")]
        public int? CpuLimit { get; set; }
        /// <summary>Requested CPU allocation in millicores.</summary>
        [JsonProperty("requestCPU")]
        public int RequestCPU { get; set; }
    }

    public class ApimodelCreateAppUIRequest
    {
        /// <summary>Name for the new App UI instance.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
    }

    public class ApimodelCreateAppV5Request
    {
        [JsonProperty("autoscaling")]
        public CreateappparamsAutoscalingRequest? Autoscaling { get; set; }
        [JsonProperty("cpu")]
        public CreateappparamsCPURequest? Cpu { get; set; }
        [JsonProperty("description")]
        public string? Description { get; set; }
        [JsonProperty("memory")]
        public CreateappparamsMemoryRequest? Memory { get; set; }
        [JsonProperty("replica")]
        public CreateappparamsReplicaRequest? Replica { get; set; }
        [JsonProperty("scenario")]
        public string Scenario { get; set; }
        [JsonProperty("vmSharingConfiguration")]
        public string? VmSharingConfiguration { get; set; }
    }

    public class ApimodelCreateDeploymentV5Request
    {
        [JsonProperty("imageTag")]
        public string ImageTag { get; set; }
    }

    public class ApimodelCreateDeploymentV5Response
    {
        [JsonProperty("deploymentId")]
        public string DeploymentId { get; set; }
    }

    public class ApimodelCreateKeyValueCredentialRequest
    {
        /// <summary>Password for the new credential.</summary>
        [JsonProperty("password")]
        public string Password { get; set; }
        /// <summary>Username for the new credential.</summary>
        [JsonProperty("username")]
        public string Username { get; set; }
    }

    public class ApimodelCreateKeyValueCredentialResponse
    {
        /// <summary>Timestamp when the credential was created. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Owner of the credential.</summary>
        [JsonProperty("owner")]
        public string Owner { get; set; }
        /// <summary>Recommended maximum age of the credential, in days, before rotation.</summary>
        [JsonProperty("recommendedMaxAgeDays")]
        public int RecommendedMaxAgeDays { get; set; }
        /// <summary>Username for the credential.</summary>
        [JsonProperty("username")]
        public string Username { get; set; }
    }

    /// <summary>Request to create a NoSQL database for an extend app.</summary>
    public class ApimodelCreateNoSQLAppDatabaseRequest
    {
        [JsonProperty("acknowledgements")]
        public ApimodelNoSQLDatabaseAcknowledgements Acknowledgements { get; set; }
        /// <summary>Name for the new database.</summary>
        [JsonProperty("dbName")]
        public string DbName { get; set; }
        /// <summary>Password for the database user.</summary>
        [JsonProperty("password")]
        public string Password { get; set; }
        /// <summary>Username for the database user.</summary>
        [JsonProperty("username")]
        public string Username { get; set; }
    }

    /// <summary>Request to create credentials for a NoSQL database.</summary>
    public class ApimodelCreateNoSQLDatabaseCredentialRequest
    {
        [JsonProperty("acknowledgements")]
        public ApimodelNoSQLDatabaseAcknowledgements Acknowledgements { get; set; }
        /// <summary>Password for the database user.</summary>
        [JsonProperty("password")]
        public string Password { get; set; }
        /// <summary>Username for the database user.</summary>
        [JsonProperty("username")]
        public string Username { get; set; }
    }

    public class ApimodelCreatePentestRequestBody
    {
        [JsonProperty("appName")]
        public string AppName { get; set; }
        [JsonProperty("endpoints")]
        public List<ApimodelEndpoint> Endpoints { get; set; }
    }

    public class ApimodelCreateSQLAppDatabaseRequest
    {
        [JsonProperty("acknowledgements")]
        public ApimodelSQLDatabaseAcknowledgements Acknowledgements { get; set; }
        /// <summary>Name for the new SQL database.</summary>
        [JsonProperty("dbName")]
        public string DbName { get; set; }
        /// <summary>Password for the database credential.</summary>
        [JsonProperty("password")]
        public string Password { get; set; }
        /// <summary>Username for the database credential.</summary>
        [JsonProperty("username")]
        public string Username { get; set; }
    }

    public class ApimodelCreateSQLDatabaseCredentialRequest
    {
        /// <summary>Password for the new credential.</summary>
        [JsonProperty("password")]
        public string Password { get; set; }
        /// <summary>Username for the new credential.</summary>
        [JsonProperty("username")]
        public string Username { get; set; }
    }

    /// <summary>Request to subscribe an app to async messaging topics.</summary>
    public class ApimodelCreateSubscriptionRequest
    {
        /// <summary>List of topic names to subscribe to.</summary>
        [JsonProperty("topicNames")]
        public List<string> TopicNames { get; set; }
    }

    /// <summary>Response containing the created topic subscriptions.</summary>
    public class ApimodelCreateSubscriptionResponse
    {
        /// <summary>List of created topic subscription records.</summary>
        [JsonProperty("data")]
        public List<ApimodelTopicSubscription>? Data { get; set; }
    }

    /// <summary>Request to create a new async messaging topic.</summary>
    public class ApimodelCreateTopicRequest
    {
        /// <summary>Human-readable description of the topic.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Name of the topic to create.</summary>
        [JsonProperty("topicName")]
        public string TopicName { get; set; }
    }

    public class ApimodelCSMAppLimitsV5Response
    {
        [JsonProperty("autoscaling")]
        public ModelCSMAutoscalingDefaults Autoscaling { get; set; }
        [JsonProperty("extendAppCPULimit")]
        public int ExtendAppCPULimit { get; set; }
        [JsonProperty("extendAppEventHandlerCPULimit")]
        public int ExtendAppEventHandlerCPULimit { get; set; }
        [JsonProperty("extendAppEventHandlerMemoryLimit")]
        public int ExtendAppEventHandlerMemoryLimit { get; set; }
        [JsonProperty("extendAppMemoryLimit")]
        public int ExtendAppMemoryLimit { get; set; }
        [JsonProperty("extendAppReplicaLimit")]
        public int ExtendAppReplicaLimit { get; set; }
        [JsonProperty("extendAppServiceExtensionCPULimit")]
        public int ExtendAppServiceExtensionCPULimit { get; set; }
        [JsonProperty("extendAppServiceExtensionMemoryLimit")]
        public int ExtendAppServiceExtensionMemoryLimit { get; set; }
        [JsonProperty("extendAppeEventHandlerMemoryLimit")]
        public int ExtendAppeEventHandlerMemoryLimit { get; set; }
        [JsonProperty("maxSubscriberCount")]
        public int MaxSubscriberCount { get; set; }
    }

    public class ApimodelDeleteAppImagesV5Request
    {
        [JsonProperty("imageTags")]
        public List<string> ImageTags { get; set; }
    }

    /// <summary>Response returned after deleting a NoSQL resource.</summary>
    public class ApimodelDeleteNoSQLResourceResponse
    {
        /// <summary>Name of the cloud platform hosting the resource.</summary>
        [JsonProperty("platformName")]
        public string PlatformName { get; set; }
        /// <summary>Unique identifier of the deleted resource.</summary>
        [JsonProperty("resourceId")]
        public string ResourceId { get; set; }
        /// <summary>Name of the deleted resource.</summary>
        [JsonProperty("resourceName")]
        public string ResourceName { get; set; }
        /// <summary>Type of the deleted resource.</summary>
        [JsonProperty("resourceType")]
        public string ResourceType { get; set; }
        /// <summary>Studio namespace the resource belonged to.</summary>
        [JsonProperty("studioName")]
        public string StudioName { get; set; }
    }

    public class ApimodelDeleteSQLResourceResponse
    {
        /// <summary>Cloud platform hosting the resource, such as AWS.</summary>
        [JsonProperty("platformName")]
        public string PlatformName { get; set; }
        /// <summary>Unique identifier for the deleted SQL resource.</summary>
        [JsonProperty("resourceId")]
        public string ResourceId { get; set; }
        /// <summary>Name of the deleted SQL resource.</summary>
        [JsonProperty("resourceName")]
        public string ResourceName { get; set; }
        /// <summary>Type of the deleted managed resource.</summary>
        [JsonProperty("resourceType")]
        public string ResourceType { get; set; }
        /// <summary>Studio namespace the resource belonged to.</summary>
        [JsonProperty("studioName")]
        public string StudioName { get; set; }
    }

    public class ApimodelDeploymentV5DataItem
    {
        [JsonProperty("deletedAt")]
        public string? DeletedAt { get; set; }
        [JsonProperty("deploymentId")]
        public string DeploymentId { get; set; }
        [JsonProperty("imageTag")]
        public string ImageTag { get; set; }
        [JsonProperty("message")]
        public string? Message { get; set; }
        [JsonProperty("status")]
        public string Status { get; set; }
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
    }

    public class ApimodelEndpoint
    {
        [JsonProperty("operationId")]
        public string OperationId { get; set; }
        [JsonProperty("permission")]
        public ApimodelPermission? Permission { get; set; }
    }

    public class ApimodelGetAppImageListV5DataItem
    {
        [JsonProperty("IsActive")]
        public bool IsActive { get; set; }
        [JsonProperty("imageDigest")]
        public string ImageDigest { get; set; }
        [JsonProperty("imageScanResult")]
        public ApimodelGetAppImageListV5DataItemImageScanResult? ImageScanResult { get; set; }
        [JsonProperty("imageScanStatus")]
        public ApimodelGetAppImageListV5DataItemImageScanStatus? ImageScanStatus { get; set; }
        [JsonProperty("imageTag")]
        public string ImageTag { get; set; }
        [JsonProperty("size")]
        public long Size { get; set; }
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
    }

    public class ApimodelGetAppImageListV5DataItemImageScanResult
    {
        [JsonProperty("findingSeverityCounts")]
        public Dictionary<string, long> FindingSeverityCounts { get; set; }
        [JsonProperty("findings")]
        public List<DomainImageScanFinding> Findings { get; set; }
    }

    public class ApimodelGetAppImageListV5DataItemImageScanStatus
    {
        [JsonProperty("description")]
        public string? Description { get; set; }
        [JsonProperty("status")]
        public string Status { get; set; }
    }

    public class ApimodelGetAppImageListV5Response
    {
        [JsonProperty("data")]
        public List<ApimodelGetAppImageListV5DataItem> Data { get; set; }
        [JsonProperty("paging")]
        public GeneratedPagination? Paging { get; set; }
        [JsonProperty("vulnerabilityStatus")]
        public string VulnerabilityStatus { get; set; }
    }

    public class ApimodelGetAppLogExportResponse
    {
        [JsonProperty("downloadUrl")]
        public string? DownloadUrl { get; set; }
        [JsonProperty("downloadedAt")]
        public string? DownloadedAt { get; set; }
        [JsonProperty("endTime")]
        public string EndTime { get; set; }
        [JsonProperty("expiresAt")]
        public string? ExpiresAt { get; set; }
        [JsonProperty("exportId")]
        public string ExportId { get; set; }
        [JsonProperty("message")]
        public string? Message { get; set; }
        [JsonProperty("startTime")]
        public string StartTime { get; set; }
        [JsonProperty("status")]
        public string Status { get; set; }
    }

    public class ApimodelGetAppStatusProgressResponse
    {
        [JsonProperty("app_id")]
        public string AppId { get; set; }
        [JsonProperty("app_name")]
        public string AppName { get; set; }
        [JsonProperty("operation_id")]
        public string OperationId { get; set; }
        [JsonProperty("steps")]
        public List<ApimodelAppStatusProgressStep> Steps { get; set; }
    }

    public class ApimodelGetIntegrationAppKeyValueResponse
    {
        /// <summary>Whether the app accepts secure credential handling for the Key-Value integration.</summary>
        [JsonProperty("acceptKeyValueSecureCredentialHandling")]
        public bool AcceptKeyValueSecureCredentialHandling { get; set; }
        /// <summary>Unique identifier for the Extend app.</summary>
        [JsonProperty("appId")]
        public string AppId { get; set; }
        [JsonProperty("credentials")]
        public ApimodelIntegrationCredentialInfo Credentials { get; set; }
        /// <summary>Game namespace the integration belongs to.</summary>
        [JsonProperty("gameNamespace")]
        public string GameNamespace { get; set; }
        /// <summary>Connection hostnames for the Key-Value cluster.</summary>
        [JsonProperty("hostnames")]
        public string Hostnames { get; set; }
        /// <summary>Unique identifier for the integration.</summary>
        [JsonProperty("integrationId")]
        public string IntegrationId { get; set; }
        /// <summary>Cloud platform hosting the cluster, such as AWS.</summary>
        [JsonProperty("platformName")]
        public string PlatformName { get; set; }
        /// <summary>Unique identifier for the Key-Value cluster.</summary>
        [JsonProperty("resourceId")]
        public string ResourceId { get; set; }
        /// <summary>Current provisioning status of the Key-Value cluster.</summary>
        [JsonProperty("resourceStatus")]
        public string ResourceStatus { get; set; }
        /// <summary>Current status of the integration.</summary>
        [JsonProperty("status")]
        public string Status { get; set; }
        /// <summary>Human-readable message describing the current status.</summary>
        [JsonProperty("statusMessage")]
        public string StatusMessage { get; set; }
    }

    public class ApimodelGetListOfAppConfigsV5Response
    {
        [JsonProperty("data")]
        public List<ApimodelAppConfigV5DataItem> Data { get; set; }
        [JsonProperty("paging")]
        public GeneratedPagination? Paging { get; set; }
    }

    public class ApimodelGetNotificationSubscriberListV5Response
    {
        [JsonProperty("maxSubscriptions")]
        public int MaxSubscriptions { get; set; }
        [JsonProperty("subscriptions")]
        public List<ApimodelGetNotificationSubscriberV5Item> Subscriptions { get; set; }
    }

    public class ApimodelGetNotificationSubscriberStatusV5Response
    {
        [JsonProperty("displayName")]
        public string? DisplayName { get; set; }
        [JsonProperty("emailAddress")]
        public string? EmailAddress { get; set; }
        [JsonProperty("maxSubscription")]
        public int MaxSubscription { get; set; }
        [JsonProperty("notificationType")]
        public string NotificationType { get; set; }
        [JsonProperty("subscribed")]
        public bool Subscribed { get; set; }
        [JsonProperty("subscriptionsCount")]
        public int SubscriptionsCount { get; set; }
        [JsonProperty("userId")]
        public string? UserId { get; set; }
    }

    public class ApimodelGetNotificationSubscriberV5Item
    {
        [JsonProperty("displayName")]
        public string? DisplayName { get; set; }
        [JsonProperty("emailAddress")]
        public string? EmailAddress { get; set; }
        [JsonProperty("notificationTypes")]
        public List<ApimodelNotificationType> NotificationTypes { get; set; }
        [JsonProperty("userId")]
        public string? UserId { get; set; }
    }

    public class ApimodelIncreaseLimitFormV5Request
    {
        [JsonProperty("clientEmail")]
        public string ClientEmail { get; set; }
        [JsonProperty("preferredLimitReplica")]
        public int? PreferredLimitReplica { get; set; }
        [JsonProperty("requestReason")]
        public string RequestReason { get; set; }
    }

    public class ApimodelIntegrateAppKeyValueRequest
    {
        [JsonProperty("acknowledgements")]
        public ApimodelKeyValueCredentialAcknowledgements Acknowledgements { get; set; }
        /// <summary>Password for the integration credential.</summary>
        [JsonProperty("password")]
        public string Password { get; set; }
        /// <summary>Unique identifier for the Key-Value cluster to integrate with.</summary>
        [JsonProperty("resourceId")]
        public string ResourceId { get; set; }
        /// <summary>Username for the integration credential.</summary>
        [JsonProperty("username")]
        public string Username { get; set; }
    }

    public class ApimodelIntegrateAppKeyValueResponse
    {
        /// <summary>Whether the app accepts secure credential handling for the Key-Value integration.</summary>
        [JsonProperty("acceptKeyValueSecureCredentialHandling")]
        public bool AcceptKeyValueSecureCredentialHandling { get; set; }
        /// <summary>Unique identifier for the Extend app.</summary>
        [JsonProperty("appId")]
        public string AppId { get; set; }
        [JsonProperty("credentials")]
        public ApimodelIntegrationCredentialInfo Credentials { get; set; }
        /// <summary>Game namespace the integration belongs to.</summary>
        [JsonProperty("gameNamespace")]
        public string GameNamespace { get; set; }
        /// <summary>Connection hostnames for the Key-Value cluster.</summary>
        [JsonProperty("hostnames")]
        public string Hostnames { get; set; }
        /// <summary>Unique identifier for the integration.</summary>
        [JsonProperty("integrationId")]
        public string IntegrationId { get; set; }
        /// <summary>Cloud platform hosting the cluster, such as AWS.</summary>
        [JsonProperty("platformName")]
        public string PlatformName { get; set; }
        /// <summary>Unique identifier for the Key-Value cluster.</summary>
        [JsonProperty("resourceId")]
        public string ResourceId { get; set; }
        /// <summary>Current provisioning status of the Key-Value cluster.</summary>
        [JsonProperty("resourceStatus")]
        public string ResourceStatus { get; set; }
        /// <summary>Integration scenario for the app.</summary>
        [JsonProperty("scenario")]
        public string Scenario { get; set; }
        /// <summary>Current status of the integration.</summary>
        [JsonProperty("status")]
        public string Status { get; set; }
        /// <summary>Human-readable message describing the current status.</summary>
        [JsonProperty("statusMessage")]
        public string StatusMessage { get; set; }
    }

    public class ApimodelIntegrationCredentialInfo
    {
        /// <summary>Timestamp when the credential was created. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Owner of the credential.</summary>
        [JsonProperty("owner")]
        public string Owner { get; set; }
        /// <summary>Recommended maximum age of the credential, in days, before rotation.</summary>
        [JsonProperty("recommendedMaxAgeDays")]
        public int RecommendedMaxAgeDays { get; set; }
        /// <summary>Username for the credential.</summary>
        [JsonProperty("username")]
        public string Username { get; set; }
    }

    public class ApimodelIntegrationListItem
    {
        /// <summary>Unique identifier for the Extend app.</summary>
        [JsonProperty("appId")]
        public string AppId { get; set; }
        /// <summary>Name of the Extend app.</summary>
        [JsonProperty("appName")]
        public string AppName { get; set; }
        /// <summary>Timestamp when the integration was created. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Game namespace the integration belongs to.</summary>
        [JsonProperty("gameNamespace")]
        public string GameNamespace { get; set; }
        /// <summary>Unique identifier for the integration.</summary>
        [JsonProperty("integrationId")]
        public string IntegrationId { get; set; }
        /// <summary>Unique identifier for the integrated cluster.</summary>
        [JsonProperty("resourceId")]
        public string ResourceId { get; set; }
        /// <summary>Integration scenario for the app.</summary>
        [JsonProperty("scenario")]
        public string Scenario { get; set; }
        /// <summary>Current status of the integration.</summary>
        [JsonProperty("status")]
        public string Status { get; set; }
        /// <summary>Human-readable message describing the current status.</summary>
        [JsonProperty("statusMessage")]
        public string StatusMessage { get; set; }
        /// <summary>Studio namespace the integration belongs to.</summary>
        [JsonProperty("studioName")]
        public string StudioName { get; set; }
    }

    public class ApimodelKeyValueCredentialAcknowledgements
    {
        /// <summary>Whether the app accepts secure credential handling for the Key-Value integration.</summary>
        [JsonProperty("acceptKeyValueSecureCredentialHandling")]
        public bool AcceptKeyValueSecureCredentialHandling { get; set; }
    }

    public class ApimodelKeyValueResourceListResponse
    {
        /// <summary>List of Key-Value clusters.</summary>
        [JsonProperty("data")]
        public List<ApimodelKeyValueResourceResponse> Data { get; set; }
    }

    public class ApimodelKeyValueResourceResponse
    {
        /// <summary>Name of the Key-Value cluster.</summary>
        [JsonProperty("clusterName")]
        public string ClusterName { get; set; }
        [JsonProperty("configuration")]
        public DomainKeyValueResourceConfiguration Configuration { get; set; }
        /// <summary>Key-Value engine backing the cluster, such as Valkey.</summary>
        [JsonProperty("engine")]
        public string Engine { get; set; }
        /// <summary>Connection hostnames for the cluster.</summary>
        [JsonProperty("hostnames")]
        public string Hostnames { get; set; }
        /// <summary>Timestamp when the cluster credentials were last rotated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("lastRotatedAt")]
        public string LastRotatedAt { get; set; }
        /// <summary>Cloud platform hosting the cluster, such as AWS.</summary>
        [JsonProperty("platformName")]
        public string PlatformName { get; set; }
        /// <summary>Cloud region where the cluster is provisioned.</summary>
        [JsonProperty("region")]
        public string Region { get; set; }
        /// <summary>Unique identifier for the Key-Value cluster.</summary>
        [JsonProperty("resourceId")]
        public string ResourceId { get; set; }
        /// <summary>Name of the provisioned resource.</summary>
        [JsonProperty("resourceName")]
        public string ResourceName { get; set; }
        /// <summary>Type of managed resource.</summary>
        [JsonProperty("resourceType")]
        public string ResourceType { get; set; }
        /// <summary>Current provisioning status of the cluster.</summary>
        [JsonProperty("status")]
        public string Status { get; set; }
        /// <summary>Human-readable message describing the current status.</summary>
        [JsonProperty("statusMessage")]
        public string StatusMessage { get; set; }
        /// <summary>Studio namespace the cluster belongs to.</summary>
        [JsonProperty("studioName")]
        public string StudioName { get; set; }
    }

    public class ApimodelListAppLogExportResponse
    {
        [JsonProperty("exports")]
        public List<ApimodelAppLogExportListItem> Exports { get; set; }
        [JsonProperty("paging")]
        public GeneratedPagination? Paging { get; set; }
    }

    public class ApimodelListAppsV5Request
    {
        [JsonProperty("appNames")]
        public List<string>? AppNames { get; set; }
        [JsonProperty("appStatuses")]
        public List<string>? AppStatuses { get; set; }
        [JsonProperty("fuzzyAppName")]
        public string? FuzzyAppName { get; set; }
        [JsonProperty("scenario")]
        public string? Scenario { get; set; }
    }

    public class ApimodelListAppsV5Response
    {
        [JsonProperty("data")]
        public List<ApimodelAppItem> Data { get; set; }
        [JsonProperty("paging")]
        public GeneratedPagination? Paging { get; set; }
    }

    public class ApimodelListAppUIResponse
    {
        /// <summary>List of App UI instances.</summary>
        [JsonProperty("data")]
        public List<ApimodelAppUIResponse> Data { get; set; }
        [JsonProperty("pagination")]
        public ApimodelPaginationResponse Pagination { get; set; }
    }

    public class ApimodelListDeploymentsV5Request
    {
        [JsonProperty("appIds")]
        public List<string>? AppIds { get; set; }
        [JsonProperty("deploymentIds")]
        public List<string>? DeploymentIds { get; set; }
        [JsonProperty("statuses")]
        public List<string>? Statuses { get; set; }
    }

    public class ApimodelListDeploymentsV5Response
    {
        [JsonProperty("data")]
        public List<ApimodelDeploymentV5DataItem> Data { get; set; }
        [JsonProperty("paging")]
        public GeneratedPagination? Paging { get; set; }
    }

    public class ApimodelListIntegratedAppsKeyValueResponse
    {
        /// <summary>List of integrated Extend apps.</summary>
        [JsonProperty("data")]
        public List<ApimodelIntegrationListItem> Data { get; set; }
    }

    /// <summary>Paginated list of async messaging topics.</summary>
    public class ApimodelListTopicsResponse
    {
        /// <summary>List of topic detail items.</summary>
        [JsonProperty("data")]
        public List<ApimodelTopicDetailResponse> Data { get; set; }
        [JsonProperty("pagination")]
        public ApimodelPaginationResponse? Pagination { get; set; }
    }

    /// <summary>Memory resource request for the extend app.</summary>
    public class ApimodelMemoryRequest
    {
        /// <summary>Requested memory allocation in MiB.</summary>
        [JsonProperty("requestMemory")]
        public int? RequestMemory { get; set; }
    }

    /// <summary>Memory resource configuration for the extend app.</summary>
    public class ApimodelMemoryResponse
    {
        /// <summary>Memory allocation limit in MiB.</summary>
        [JsonProperty("memoryLimit")]
        public int? MemoryLimit { get; set; }
        /// <summary>Requested memory allocation in MiB.</summary>
        [JsonProperty("requestMemory")]
        public int? RequestMemory { get; set; }
    }

    /// <summary>Paginated list of extend apps using a NoSQL resource.</summary>
    public class ApimodelNoSQLAppListResponse
    {
        /// <summary>List of NoSQL app items.</summary>
        [JsonProperty("data")]
        public List<ApimodelNoSQLAppResponse> Data { get; set; }
        [JsonProperty("pagination")]
        public ApimodelPaginationResponse? Pagination { get; set; }
    }

    /// <summary>Extend app associated with a NoSQL resource.</summary>
    public class ApimodelNoSQLAppResponse
    {
        /// <summary>Unique identifier of the extend app.</summary>
        [JsonProperty("appId")]
        public string AppId { get; set; }
        /// <summary>Name of the extend app.</summary>
        [JsonProperty("appName")]
        public string AppName { get; set; }
        /// <summary>Game namespace the app belongs to.</summary>
        [JsonProperty("gameName")]
        public string GameName { get; set; }
        /// <summary>Scenario type of the extend app.</summary>
        [JsonProperty("scenario")]
        public string Scenario { get; set; }
    }

    public class ApimodelNoSQLDatabaseAcknowledgements
    {
        /// <summary>Whether the app accepts secure credential handling for the NoSQL database.</summary>
        [JsonProperty("acceptNosqlSecureCredentialHandling")]
        public bool AcceptNosqlSecureCredentialHandling { get; set; }
    }

    /// <summary>Database credential record for a NoSQL database.</summary>
    public class ApimodelNoSQLDatabaseCredentialResponse
    {
        /// <summary>Timestamp of credential creation. Format: ISO 8601.</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Identifier of the credential owner.</summary>
        [JsonProperty("owner")]
        public string Owner { get; set; }
        [JsonProperty("recommendedMaxAgeDays")]
        public int RecommendedMaxAgeDays { get; set; }
        /// <summary>Username for the database connection.</summary>
        [JsonProperty("username")]
        public string Username { get; set; }
    }

    /// <summary>Response returned after deleting a NoSQL database.</summary>
    public class ApimodelNoSQLDatabaseDeleteResponse
    {
        /// <summary>Unique identifier of the deleted database.</summary>
        [JsonProperty("dbId")]
        public string DbId { get; set; }
        /// <summary>Name of the deleted database.</summary>
        [JsonProperty("dbName")]
        public string DbName { get; set; }
    }

    /// <summary>NoSQL database details for an extend app.</summary>
    public class ApimodelNoSQLDatabaseResponse
    {
        [JsonProperty("acceptNosqlSecureCredentialHandling")]
        public bool AcceptNosqlSecureCredentialHandling { get; set; }
        /// <summary>Unique identifier of the extend app.</summary>
        [JsonProperty("appId")]
        public string AppId { get; set; }
        [JsonProperty("credentials")]
        public ApimodelNoSQLDatabaseCredentialResponse Credentials { get; set; }
        /// <summary>Unique identifier of the database.</summary>
        [JsonProperty("dbId")]
        public string DbId { get; set; }
        /// <summary>Name of the database.</summary>
        [JsonProperty("dbName")]
        public string DbName { get; set; }
        /// <summary>Game namespace the database belongs to.</summary>
        [JsonProperty("gameNamespace")]
        public string GameNamespace { get; set; }
        /// <summary>List of hostnames for connecting to the database.</summary>
        [JsonProperty("hostnames")]
        public string Hostnames { get; set; }
        /// <summary>Name of the cloud platform hosting the database.</summary>
        [JsonProperty("platformName")]
        public string PlatformName { get; set; }
        /// <summary>Unique identifier of the NoSQL cluster resource.</summary>
        [JsonProperty("resourceId")]
        public string ResourceId { get; set; }
        /// <summary>Current state of the NoSQL cluster. Valid values: `available`, `creating`, `updating`, `starting`, `stopping`, `stopped`, `deleting`, `maintenance`, `failed`, `unknown`.</summary>
        [JsonProperty("resourceStatus")]
        public ApimodelNoSQLDatabaseResponseResourceStatus ResourceStatus { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelNoSQLDatabaseResponseResourceStatus
    {
        [EnumMember(Value = "available")]
        Available,
        [EnumMember(Value = "creating")]
        Creating,
        [EnumMember(Value = "deleting")]
        Deleting,
        [EnumMember(Value = "failed")]
        Failed,
        [EnumMember(Value = "maintenance")]
        Maintenance,
        [EnumMember(Value = "starting")]
        Starting,
        [EnumMember(Value = "stopped")]
        Stopped,
        [EnumMember(Value = "stopping")]
        Stopping,
        [EnumMember(Value = "unknown")]
        Unknown,
        [EnumMember(Value = "updating")]
        Updating
    }

    /// <summary>Details of a NoSQL cluster resource.</summary>
    public class ApimodelNoSQLResourceResponse
    {
        [JsonProperty("configuration")]
        public NosqlresourceNoSQLResourceConfiguration? Configuration { get; set; }
        [JsonProperty("engineVersion")]
        public string? EngineVersion { get; set; }
        /// <summary>List of hostnames for connecting to the cluster.</summary>
        [JsonProperty("hostnames")]
        public string? Hostnames { get; set; }
        /// <summary>Timestamp of the last credential rotation. Format: ISO 8601.</summary>
        [JsonProperty("lastRotatedAt")]
        public string? LastRotatedAt { get; set; }
        /// <summary>Name of the cloud platform hosting the cluster.</summary>
        [JsonProperty("platformName")]
        public string PlatformName { get; set; }
        /// <summary>Cloud region where the cluster is deployed.</summary>
        [JsonProperty("region")]
        public string? Region { get; set; }
        /// <summary>Unique identifier of the cluster resource.</summary>
        [JsonProperty("resourceId")]
        public string ResourceId { get; set; }
        /// <summary>Name of the cluster resource.</summary>
        [JsonProperty("resourceName")]
        public string ResourceName { get; set; }
        /// <summary>Type of NoSQL resource.</summary>
        [JsonProperty("resourceType")]
        public string ResourceType { get; set; }
        /// <summary>Current state of the cluster. Valid values: `available`, `creating`, `updating`, `starting`, `stopping`, `stopped`, `deleting`, `maintenance`, `failed`, `unknown`.</summary>
        [JsonProperty("status")]
        public ApimodelNoSQLResourceResponseStatus Status { get; set; }
        /// <summary>Studio namespace that owns the cluster.</summary>
        [JsonProperty("studioName")]
        public string StudioName { get; set; }
        [JsonProperty("tlsEnabled")]
        public bool? TlsEnabled { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ApimodelNoSQLResourceResponseStatus
    {
        [EnumMember(Value = "available")]
        Available,
        [EnumMember(Value = "creating")]
        Creating,
        [EnumMember(Value = "deleting")]
        Deleting,
        [EnumMember(Value = "failed")]
        Failed,
        [EnumMember(Value = "maintenance")]
        Maintenance,
        [EnumMember(Value = "starting")]
        Starting,
        [EnumMember(Value = "stopped")]
        Stopped,
        [EnumMember(Value = "stopping")]
        Stopping,
        [EnumMember(Value = "unknown")]
        Unknown,
        [EnumMember(Value = "updating")]
        Updating
    }

    public class ApimodelNotificationType
    {
        [JsonProperty("subcriptionID")]
        public string SubcriptionID { get; set; }
        [JsonProperty("type")]
        public string Type { get; set; }
    }

    /// <summary>Pagination cursor links for navigating result pages.</summary>
    public class ApimodelPaginationResponse
    {
        /// <summary>Cursor for the first page.</summary>
        [JsonProperty("first")]
        public string? First { get; set; }
        /// <summary>Cursor for the last page.</summary>
        [JsonProperty("last")]
        public string? Last { get; set; }
        /// <summary>Cursor for the next page.</summary>
        [JsonProperty("next")]
        public string? Next { get; set; }
        /// <summary>Cursor for the previous page.</summary>
        [JsonProperty("previous")]
        public string? Previous { get; set; }
        /// <summary>Total number of items across all pages.</summary>
        [JsonProperty("totalData")]
        public long TotalData { get; set; }
    }

    public class ApimodelPentestingListResponse
    {
        [JsonProperty("pentestings")]
        public List<DomainEngagement> Pentestings { get; set; }
    }

    public class ApimodelPermission
    {
        [JsonProperty("action")]
        public string Action { get; set; }
        [JsonProperty("resource")]
        public string Resource { get; set; }
    }

    public class ApimodelPublicIAMClientResponse
    {
        /// <summary>OAuth client ID.</summary>
        [JsonProperty("clientId")]
        public string ClientId { get; set; }
        /// <summary>Display name of the OAuth client.</summary>
        [JsonProperty("clientName")]
        public string ClientName { get; set; }
        /// <summary>Allowed OAuth redirect URIs for the client.</summary>
        [JsonProperty("redirectUriList")]
        public List<string> RedirectUriList { get; set; }
    }

    public class ApimodelRecommendationCurrentState
    {
        /// <summary>Currently configured CPU limit in millicores.</summary>
        [JsonProperty("cpuLimit")]
        public int? CpuLimit { get; set; }
        /// <summary>Currently configured memory limit in MiB.</summary>
        [JsonProperty("memoryLimit")]
        public int? MemoryLimit { get; set; }
        /// <summary>Currently running replica count.</summary>
        [JsonProperty("replicas")]
        public int? Replicas { get; set; }
        /// <summary>Currently requested CPU allocation in millicores.</summary>
        [JsonProperty("requestCPU")]
        public int RequestCPU { get; set; }
        /// <summary>Currently requested memory allocation in MiB.</summary>
        [JsonProperty("requestMemory")]
        public int RequestMemory { get; set; }
        /// <summary>Currently deployed HPA target CPU utilization percent.</summary>
        [JsonProperty("targetHPACPUUtilizationPercent")]
        public int? TargetHPACPUUtilizationPercent { get; set; }
    }

    public class ApimodelRecommendationFootprint
    {
        /// <summary>Estimated monthly USD cost.</summary>
        [JsonProperty("estimatedMonthlyCostUsd")]
        public double EstimatedMonthlyCostUsd { get; set; }
        /// <summary>Estimated number of nodes needed (max of CPU-bound and memory-bound).</summary>
        [JsonProperty("estimatedNodeCount")]
        public int EstimatedNodeCount { get; set; }
        /// <summary>Per-replica CPU footprint including sidecar overhead, in millicores.</summary>
        [JsonProperty("perReplicaCPUMillicores")]
        public int PerReplicaCPUMillicores { get; set; }
        /// <summary>Per-replica memory footprint including sidecar overhead, in MiB.</summary>
        [JsonProperty("perReplicaMemoryMiB")]
        public int PerReplicaMemoryMiB { get; set; }
        /// <summary>Replica count used for this estimate (unchanged between current and recommended).</summary>
        [JsonProperty("replicas")]
        public int Replicas { get; set; }
    }

    public class ApimodelRecommendationImpact
    {
        /// <summary>Estimated footprint/cost of the app's current resource configuration.</summary>
        [JsonProperty("current")]
        public ApimodelRecommendationFootprint Current { get; set; }
        /// <summary>Estimated monthly USD savings from adopting the recommendation (current cost minus recommended cost).</summary>
        [JsonProperty("estimatedMonthlySavingsUsd")]
        public double EstimatedMonthlySavingsUsd { get; set; }
        /// <summary>Estimated footprint/cost of the app's recommended resource configuration.</summary>
        [JsonProperty("recommended")]
        public ApimodelRecommendationFootprint Recommended { get; set; }
    }

    public class ApimodelRecommendationUsage
    {
        /// <summary>Windowed average observed CPU usage, in millicores.</summary>
        [JsonProperty("cpuUsageMillicores")]
        public double CpuUsageMillicores { get; set; }
        /// <summary>HPA target CPU utilization percent as reported live by the metrics backend, when available.</summary>
        [JsonProperty("deployedHPACPUTargetPercent")]
        public int? DeployedHPACPUTargetPercent { get; set; }
        /// <summary>Observed working-set memory usage, in MiB.</summary>
        [JsonProperty("memoryUsageMiB")]
        public double MemoryUsageMiB { get; set; }
    }

    public class ApimodelRecommendationValues
    {
        /// <summary>Recommended memory limit, in MiB (always equal to the recommended memory request).</summary>
        [JsonProperty("memoryLimitMiB")]
        public int MemoryLimitMiB { get; set; }
        /// <summary>Recommended CPU request, in millicores.</summary>
        [JsonProperty("requestCPUMillicores")]
        public int RequestCPUMillicores { get; set; }
        /// <summary>Recommended memory request, in MiB.</summary>
        [JsonProperty("requestMemoryMiB")]
        public int RequestMemoryMiB { get; set; }
        /// <summary>Target HPA CPU utilization percent the CPU recommendation was computed against.</summary>
        [JsonProperty("targetHPACPUUtilizationPercent")]
        public int TargetHPACPUUtilizationPercent { get; set; }
    }

    /// <summary>Replica count request for the extend app.</summary>
    public class ApimodelReplicaRequest
    {
        /// <summary>Maximum number of replicas for the app.</summary>
        [JsonProperty("maxReplica")]
        public int? MaxReplica { get; set; }
        /// <summary>Minimum number of replicas for the app.</summary>
        [JsonProperty("minReplica")]
        public int? MinReplica { get; set; }
    }

    /// <summary>Replica count configuration for the extend app.</summary>
    public class ApimodelReplicaResponse
    {
        /// <summary>Current number of running replicas.</summary>
        [JsonProperty("currentReplica")]
        public int? CurrentReplica { get; set; }
        /// <summary>Maximum number of replicas for the app.</summary>
        [JsonProperty("maxReplica")]
        public int? MaxReplica { get; set; }
        /// <summary>Minimum number of replicas for the app.</summary>
        [JsonProperty("minReplica")]
        public int? MinReplica { get; set; }
        /// <summary>Replica count limit for the app.</summary>
        [JsonProperty("replicaLimit")]
        public int? ReplicaLimit { get; set; }
        [JsonProperty("rolloutReadyReplicas")]
        public int? RolloutReadyReplicas { get; set; }
    }

    public class ApimodelReportResponse
    {
        [JsonProperty("url")]
        public string Url { get; set; }
    }

    public class ApimodelSaveAppConfigV5Request
    {
        [JsonProperty("applyMask")]
        public bool? ApplyMask { get; set; }
        [JsonProperty("configName")]
        public string ConfigName { get; set; }
        [JsonProperty("description")]
        public string? Description { get; set; }
        [JsonProperty("source")]
        public string Source { get; set; }
        [JsonProperty("value")]
        public string Value { get; set; }
    }

    public class ApimodelSaveAppConfigV5Response
    {
        [JsonProperty("configId")]
        public string ConfigId { get; set; }
        [JsonProperty("configName")]
        public string ConfigName { get; set; }
    }

    public class ApimodelSaveSecretV5Request
    {
        [JsonProperty("configName")]
        public string ConfigName { get; set; }
        [JsonProperty("description")]
        public string? Description { get; set; }
        [JsonProperty("source")]
        public string Source { get; set; }
        [JsonProperty("value")]
        public string Value { get; set; }
    }

    public class ApimodelSelfSubscribeNotificationV5Request
    {
        [JsonProperty("notificationType")]
        public string NotificationType { get; set; }
    }

    public class ApimodelSQLAppListResponse
    {
        /// <summary>List of Extend apps using the SQL cluster.</summary>
        [JsonProperty("data")]
        public List<ApimodelSQLAppResponse> Data { get; set; }
        [JsonProperty("pagination")]
        public ApimodelPaginationResponse? Pagination { get; set; }
    }

    public class ApimodelSQLAppResponse
    {
        /// <summary>Unique identifier for the Extend app.</summary>
        [JsonProperty("appId")]
        public string AppId { get; set; }
        /// <summary>Name of the Extend app.</summary>
        [JsonProperty("appName")]
        public string AppName { get; set; }
        /// <summary>Game the app belongs to.</summary>
        [JsonProperty("gameName")]
        public string GameName { get; set; }
        /// <summary>Integration scenario for the app.</summary>
        [JsonProperty("scenario")]
        public string Scenario { get; set; }
    }

    public class ApimodelSQLDatabaseAcknowledgements
    {
        /// <summary>Whether the app accepts secure credential handling for the SQL database.</summary>
        [JsonProperty("acceptSQLSecureCredentialHandling")]
        public bool AcceptSQLSecureCredentialHandling { get; set; }
    }

    public class ApimodelSQLDatabaseCredentialResponse
    {
        /// <summary>Timestamp when the credential was created. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Owner of the credential.</summary>
        [JsonProperty("owner")]
        public string Owner { get; set; }
        /// <summary>Recommended maximum age of the credential, in days, before rotation.</summary>
        [JsonProperty("recommendedMaxAge")]
        public int RecommendedMaxAge { get; set; }
        /// <summary>Username for the credential.</summary>
        [JsonProperty("username")]
        public string Username { get; set; }
    }

    public class ApimodelSQLDatabaseDeleteResponse
    {
        /// <summary>Unique identifier for the deleted SQL database.</summary>
        [JsonProperty("dbId")]
        public string DbId { get; set; }
        /// <summary>Name of the deleted SQL database.</summary>
        [JsonProperty("dbName")]
        public string DbName { get; set; }
    }

    public class ApimodelSQLDatabaseResponse
    {
        /// <summary>Whether the app accepts secure credential handling for the SQL database.</summary>
        [JsonProperty("acceptSQLSecureCredentialHandling")]
        public bool AcceptSQLSecureCredentialHandling { get; set; }
        /// <summary>Unique identifier for the Extend app.</summary>
        [JsonProperty("appId")]
        public string AppId { get; set; }
        [JsonProperty("credentials")]
        public ApimodelSQLDatabaseCredentialResponse Credentials { get; set; }
        /// <summary>Unique identifier for the SQL database.</summary>
        [JsonProperty("dbId")]
        public string DbId { get; set; }
        /// <summary>Name of the SQL database.</summary>
        [JsonProperty("dbName")]
        public string DbName { get; set; }
        /// <summary>Game namespace the database belongs to.</summary>
        [JsonProperty("gameNamespace")]
        public string GameNamespace { get; set; }
        /// <summary>Connection hostnames for the database.</summary>
        [JsonProperty("hostnames")]
        public string Hostnames { get; set; }
        /// <summary>Cloud platform hosting the database, such as AWS.</summary>
        [JsonProperty("platformName")]
        public string PlatformName { get; set; }
        /// <summary>Unique identifier for the SQL cluster hosting the database.</summary>
        [JsonProperty("resourceId")]
        public string ResourceId { get; set; }
        /// <summary>Current provisioning status of the SQL cluster.</summary>
        [JsonProperty("resourceStatus")]
        public string ResourceStatus { get; set; }
    }

    public class ApimodelSQLResourceResponse
    {
        [JsonProperty("configuration")]
        public SqlresourceSQLResourceConfiguration? Configuration { get; set; }
        /// <summary>Database engine version used by the cluster.</summary>
        [JsonProperty("engineVersion")]
        public string? EngineVersion { get; set; }
        /// <summary>Connection hostnames for the cluster.</summary>
        [JsonProperty("hostnames")]
        public string? Hostnames { get; set; }
        /// <summary>Timestamp when the cluster credentials were last rotated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("lastRotatedAt")]
        public string? LastRotatedAt { get; set; }
        /// <summary>Cloud platform hosting the cluster, such as AWS.</summary>
        [JsonProperty("platformName")]
        public string PlatformName { get; set; }
        /// <summary>Cloud region where the cluster is provisioned.</summary>
        [JsonProperty("region")]
        public string? Region { get; set; }
        /// <summary>Unique identifier for the SQL cluster.</summary>
        [JsonProperty("resourceId")]
        public string ResourceId { get; set; }
        /// <summary>Name of the provisioned resource.</summary>
        [JsonProperty("resourceName")]
        public string ResourceName { get; set; }
        /// <summary>Type of managed resource.</summary>
        [JsonProperty("resourceType")]
        public string ResourceType { get; set; }
        /// <summary>Current provisioning status of the cluster.</summary>
        [JsonProperty("status")]
        public string Status { get; set; }
        /// <summary>Studio namespace the cluster belongs to.</summary>
        [JsonProperty("studioName")]
        public string StudioName { get; set; }
    }

    public class ApimodelStartAppLogExportRequest
    {
        [JsonProperty("endTime")]
        public string EndTime { get; set; }
        [JsonProperty("startTime")]
        public string StartTime { get; set; }
    }

    public class ApimodelStartAppLogExportResponse
    {
        [JsonProperty("exportId")]
        public string ExportId { get; set; }
        [JsonProperty("status")]
        public string Status { get; set; }
    }

    public class ApimodelSubscribeNotificationV5Request
    {
        [JsonProperty("notificationType")]
        public string NotificationType { get; set; }
        [JsonProperty("subscribers")]
        public List<ApimodelSubscriberItemV5Request> Subscribers { get; set; }
    }

    public class ApimodelSubscribeNotificationV5Response
    {
        [JsonProperty("notificationType")]
        public string NotificationType { get; set; }
        [JsonProperty("subscriptions")]
        public List<ApimodelSubscriberItemV5Response> Subscriptions { get; set; }
    }

    public class ApimodelSubscriberItemV5Request
    {
        [JsonProperty("emailAddress")]
        public string? EmailAddress { get; set; }
        [JsonProperty("userId")]
        public string? UserId { get; set; }
    }

    public class ApimodelSubscriberItemV5Response
    {
        [JsonProperty("displayName")]
        public string? DisplayName { get; set; }
        [JsonProperty("emailAddress")]
        public string? EmailAddress { get; set; }
        [JsonProperty("id")]
        public string Id { get; set; }
        [JsonProperty("notificationType")]
        public string? NotificationType { get; set; }
        [JsonProperty("userId")]
        public string? UserId { get; set; }
    }

    /// <summary>Detailed information about an async messaging topic.</summary>
    public class ApimodelTopicDetailResponse
    {
        /// <summary>Human-readable description of the topic.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Game namespace the topic belongs to.</summary>
        [JsonProperty("gameName")]
        public string GameName { get; set; }
        /// <summary>Unique identifier of the topic.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Cloud region where the topic is hosted.</summary>
        [JsonProperty("region")]
        public string Region { get; set; }
        /// <summary>Studio namespace the topic belongs to.</summary>
        [JsonProperty("studioName")]
        public string StudioName { get; set; }
        /// <summary>List of app queues subscribed to this topic.</summary>
        [JsonProperty("subscribers")]
        public List<ApimodelTopicSubscription>? Subscribers { get; set; }
        /// <summary>Amazon Resource Name (ARN) of the topic.</summary>
        [JsonProperty("topicArn")]
        public string TopicArn { get; set; }
        /// <summary>Fully qualified name of the messaging topic.</summary>
        [JsonProperty("topicName")]
        public string TopicName { get; set; }
    }

    /// <summary>Async messaging topic details.</summary>
    public class ApimodelTopicResponse
    {
        /// <summary>Human-readable description of the topic.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Game namespace the topic belongs to.</summary>
        [JsonProperty("gameName")]
        public string GameName { get; set; }
        /// <summary>Unique identifier of the topic.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Cloud region where the topic is hosted.</summary>
        [JsonProperty("region")]
        public string Region { get; set; }
        /// <summary>Studio namespace the topic belongs to.</summary>
        [JsonProperty("studioName")]
        public string StudioName { get; set; }
        /// <summary>Amazon Resource Name (ARN) of the topic.</summary>
        [JsonProperty("topicArn")]
        public string TopicArn { get; set; }
        /// <summary>Fully qualified name of the messaging topic.</summary>
        [JsonProperty("topicName")]
        public string TopicName { get; set; }
    }

    /// <summary>App queue subscription to an async messaging topic.</summary>
    public class ApimodelTopicSubscription
    {
        /// <summary>Unique identifier of the extend app.</summary>
        [JsonProperty("appId")]
        public string AppId { get; set; }
        /// <summary>Name of the extend app.</summary>
        [JsonProperty("appName")]
        public string AppName { get; set; }
        /// <summary>Unique identifier of the app queue.</summary>
        [JsonProperty("queueId")]
        public string QueueId { get; set; }
        /// <summary>Amazon Resource Name (ARN) of the subscription.</summary>
        [JsonProperty("subscriptionArn")]
        public string SubscriptionArn { get; set; }
        /// <summary>Unique identifier of the subscription.</summary>
        [JsonProperty("subscriptionId")]
        public string SubscriptionId { get; set; }
        /// <summary>Timestamp when the subscription was created. Format: ISO 8601.</summary>
        [JsonProperty("subscriptionTime")]
        public string SubscriptionTime { get; set; }
    }

    /// <summary>Response containing tunnel connection details for a NoSQL resource.</summary>
    public class ApimodelTunnelInfoResponse
    {
        [JsonProperty("tunnel")]
        public ResourceaccesstunnelTunnelInfo Tunnel { get; set; }
    }

    public class ApimodelUpdateAppConfigV5Request
    {
        [JsonProperty("applyMask")]
        public bool? ApplyMask { get; set; }
        [JsonProperty("description")]
        public string? Description { get; set; }
        [JsonProperty("value")]
        public string Value { get; set; }
    }

    public class ApimodelUpdateAppConfigV5Response
    {
        [JsonProperty("applyMask")]
        public bool? ApplyMask { get; set; }
        [JsonProperty("configId")]
        public string ConfigId { get; set; }
        [JsonProperty("configName")]
        public string ConfigName { get; set; }
        [JsonProperty("description")]
        public string? Description { get; set; }
        [JsonProperty("source")]
        public string? Source { get; set; }
        [JsonProperty("value")]
        public string Value { get; set; }
    }

    public class ApimodelUpdateAppResourcesV5Request
    {
        [JsonProperty("autoscaling")]
        public ApimodelAutoscalingRequest Autoscaling { get; set; }
        [JsonProperty("cpu")]
        public ApimodelCPURequest? Cpu { get; set; }
        [JsonProperty("memory")]
        public ApimodelMemoryRequest? Memory { get; set; }
        [JsonProperty("replica")]
        public ApimodelReplicaRequest? Replica { get; set; }
        [JsonProperty("vmSharingConfiguration")]
        public string? VmSharingConfiguration { get; set; }
    }

    public class ApimodelUpdateAppV5Request
    {
        [JsonProperty("description")]
        public string? Description { get; set; }
        [JsonProperty("enableDebugMode")]
        public bool? EnableDebugMode { get; set; }
    }

    public class ApimodelUpdateDebugModeRequest
    {
        [JsonProperty("enableDebugMode")]
        public bool EnableDebugMode { get; set; }
    }

    public class ApimodelUpdateSecretV5Request
    {
        [JsonProperty("description")]
        public string? Description { get; set; }
        [JsonProperty("value")]
        public string Value { get; set; }
    }

    public class ApimodelUploadFileResponse
    {
        [JsonProperty("appUI")]
        public ApimodelAppUIResponse AppUI { get; set; }
    }

    public class CreateappparamsAutoscalingRequest
    {
        [JsonProperty("targetCPUUtilizationPercent")]
        public int TargetCPUUtilizationPercent { get; set; }
    }

    public class CreateappparamsCPURequest
    {
        [JsonProperty("requestCPU")]
        public int RequestCPU { get; set; }
    }

    public class CreateappparamsMemoryRequest
    {
        [JsonProperty("requestMemory")]
        public int? RequestMemory { get; set; }
    }

    public class CreateappparamsReplicaRequest
    {
        [JsonProperty("maxReplica")]
        public int? MaxReplica { get; set; }
        [JsonProperty("minReplica")]
        public int? MinReplica { get; set; }
    }

    public class DomainAllowedInterceptedPort
    {
        [JsonProperty("port")]
        public int Port { get; set; }
    }

    public class DomainAppRedeploymentDetail
    {
        [JsonProperty("message")]
        public string? Message { get; set; }
        [JsonProperty("reasonId")]
        public string ReasonId { get; set; }
    }

    public class DomainAppRedeploymentInfo
    {
        [JsonProperty("details")]
        public List<DomainAppRedeploymentDetail>? Details { get; set; }
        [JsonProperty("shouldRedeploy")]
        public bool ShouldRedeploy { get; set; }
    }

    public class DomainDebugPod
    {
        [JsonProperty("podName")]
        public string PodName { get; set; }
        [JsonProperty("port")]
        public int Port { get; set; }
    }

    public class DomainEndpoint
    {
        [JsonProperty("method")]
        public string Method { get; set; }
        [JsonProperty("operationId")]
        public string OperationId { get; set; }
        [JsonProperty("path")]
        public string Path { get; set; }
        [JsonProperty("permission")]
        public DomainPermission? Permission { get; set; }
        [JsonProperty("requireAuthentication")]
        public bool? RequireAuthentication { get; set; }
    }

    public class DomainEndpointInfoResult
    {
        [JsonProperty("endpoints")]
        public List<DomainEndpoint> Endpoints { get; set; }
        [JsonProperty("hasAPISpec")]
        public bool HasAPISpec { get; set; }
        [JsonProperty("hasGRPCReflection")]
        public bool HasGRPCReflection { get; set; }
        [JsonProperty("isAppRunning")]
        public bool IsAppRunning { get; set; }
        [JsonProperty("maximumSelectableEndpoints")]
        public int MaximumSelectableEndpoints { get; set; }
    }

    public class DomainEngagement
    {
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        [JsonProperty("endpoints")]
        public List<DomainEndpoint>? Endpoints { get; set; }
        [JsonProperty("engagementId")]
        public long EngagementId { get; set; }
        [JsonProperty("errors")]
        public List<string>? Errors { get; set; }
        [JsonProperty("findings")]
        public List<DomainFinding>? Findings { get; set; }
        [JsonProperty("originalStatus")]
        public string OriginalStatus { get; set; }
        [JsonProperty("status")]
        public string Status { get; set; }
        [JsonProperty("targetApp")]
        public string TargetApp { get; set; }
        [JsonProperty("targetAppVersion")]
        public string TargetAppVersion { get; set; }
        [JsonProperty("targetNamespace")]
        public string TargetNamespace { get; set; }
        [JsonProperty("testCaseCount")]
        public int? TestCaseCount { get; set; }
    }

    public class DomainExposedService
    {
        [JsonProperty("host")]
        public string Host { get; set; }
        [JsonProperty("name")]
        public string Name { get; set; }
        [JsonProperty("port")]
        public int Port { get; set; }
    }

    public class DomainFinding
    {
        [JsonProperty("affected_endpoint")]
        public string AffectedEndpoint { get; set; }
        [JsonProperty("cvss_score")]
        public double CvssScore { get; set; }
        [JsonProperty("id")]
        public string Id { get; set; }
        [JsonProperty("severity")]
        public string Severity { get; set; }
        [JsonProperty("title")]
        public string Title { get; set; }
    }

    public class DomainImageScanFinding
    {
        [JsonProperty("description")]
        public string? Description { get; set; }
        [JsonProperty("name")]
        public string Name { get; set; }
        [JsonProperty("severity")]
        public string Severity { get; set; }
        [JsonProperty("uri")]
        public string Uri { get; set; }
    }

    public class DomainKeyValueClusterConfig
    {
        /// <summary>Maximum number of clusters allowed per studio on private cloud.</summary>
        [JsonProperty("max_cluster_per_studio_private_cloud")]
        public int MaxClusterPerStudioPrivateCloud { get; set; }
        /// <summary>Maximum number of clusters allowed per studio on shared cloud.</summary>
        [JsonProperty("max_cluster_per_studio_shared_cloud")]
        public int MaxClusterPerStudioSharedCloud { get; set; }
        /// <summary>Maximum number of app integrations allowed per cluster.</summary>
        [JsonProperty("max_integration_per_cluster")]
        public int MaxIntegrationPerCluster { get; set; }
    }

    public class DomainKeyValueResourceConfiguration
    {
        /// <summary>Name for the Key-Value cluster.</summary>
        [JsonProperty("clusterName")]
        public string ClusterName { get; set; }
        /// <summary>Maximum data storage for the cluster, in gigabytes.</summary>
        [JsonProperty("maxDataStorageGB")]
        public int MaxDataStorageGB { get; set; }
        /// <summary>Maximum elastic compute units (ECPU) per second for the cluster.</summary>
        [JsonProperty("maxECPUPerSecond")]
        public int MaxECPUPerSecond { get; set; }
        /// <summary>Name of the configuration profile applied to the cluster.</summary>
        [JsonProperty("profileName")]
        public string ProfileName { get; set; }
    }

    public class DomainKeyValueUpdateConfiguration
    {
        /// <summary>Maximum data storage for the cluster, in gigabytes.</summary>
        [JsonProperty("maxDataStorageGB")]
        public int MaxDataStorageGB { get; set; }
        /// <summary>Maximum elastic compute units (ECPU) per second for the cluster.</summary>
        [JsonProperty("maxECPUPerSecond")]
        public int MaxECPUPerSecond { get; set; }
        /// <summary>Name of the configuration profile applied to the cluster.</summary>
        [JsonProperty("profileName")]
        public string ProfileName { get; set; }
    }

    public class DomainPermission
    {
        [JsonProperty("action")]
        public string Action { get; set; }
        [JsonProperty("definedIn")]
        public string? DefinedIn { get; set; }
        [JsonProperty("resource")]
        public string Resource { get; set; }
    }

    /// <summary>Details of an app's current release.</summary>
    public class GeneratedGetAppReleaseV1Response
    {
        /// <summary>Unique identifier of the deployment associated with this release.</summary>
        [JsonProperty("deploymentId")]
        public string? DeploymentId { get; set; }
        /// <summary>Container image tag for this release.</summary>
        [JsonProperty("imageTag")]
        public string? ImageTag { get; set; }
        /// <summary>Timestamp when this release was created. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("releaseDate")]
        public string? ReleaseDate { get; set; }
    }

    /// <summary>Pagination cursor links for navigating result sets.</summary>
    public class GeneratedPagination
    {
        /// <summary>URL to the first page of results.</summary>
        [JsonProperty("first")]
        public string? First { get; set; }
        /// <summary>URL to the last page of results.</summary>
        [JsonProperty("last")]
        public string? Last { get; set; }
        /// <summary>URL to the next page of results.</summary>
        [JsonProperty("next")]
        public string? Next { get; set; }
        /// <summary>URL to the previous page of results.</summary>
        [JsonProperty("previous")]
        public string? Previous { get; set; }
    }

    /// <summary>A service message declaration including its code, code name, section, service, and attribute placeholders.</summary>
    public class LogAppMessageDeclaration
    {
        /// <summary>List of attribute placeholder names used in the message text.</summary>
        [JsonProperty("Attributes")]
        public List<string> Attributes { get; set; }
        /// <summary>Numeric code identifying the message.</summary>
        [JsonProperty("Code")]
        public string Code { get; set; }
        /// <summary>Human-readable name for the message code.</summary>
        [JsonProperty("CodeName")]
        public string CodeName { get; set; }
        /// <summary>Section or category the message belongs to.</summary>
        [JsonProperty("Section")]
        public string Section { get; set; }
        /// <summary>Name of the service that issued the message.</summary>
        [JsonProperty("Service")]
        public string Service { get; set; }
        /// <summary>Message text template, with placeholders for attributes.</summary>
        [JsonProperty("Text")]
        public string Text { get; set; }
    }

    /// <summary>Default CPU utilization thresholds used by the autoscaling policy.</summary>
    public class ModelCSMAutoscalingDefaults
    {
        /// <summary>Default CPU utilization target percentage for autoscaling.</summary>
        [JsonProperty("cpuUtilizationDefaultPercent")]
        public int CpuUtilizationDefaultPercent { get; set; }
        /// <summary>Maximum CPU utilization percentage before scaling up.</summary>
        [JsonProperty("cpuUtilizationMaxPercent")]
        public int CpuUtilizationMaxPercent { get; set; }
        /// <summary>Minimum CPU utilization percentage before scaling down.</summary>
        [JsonProperty("cpuUtilizationMinPercent")]
        public int CpuUtilizationMinPercent { get; set; }
    }

    /// <summary>Capacity configuration for a NoSQL cluster, specifying minimum and maximum DCU limits and the scaling profile.</summary>
    public class NosqlresourceNoSQLResourceConfiguration
    {
        /// <summary>Maximum database capacity units (DCU) allowed for the cluster.</summary>
        [JsonProperty("maxDCU")]
        public double MaxDCU { get; set; }
        /// <summary>Minimum database capacity units (DCU) reserved for the cluster.</summary>
        [JsonProperty("minDCU")]
        public double MinDCU { get; set; }
        /// <summary>Name of the capacity profile used to configure the cluster.</summary>
        [JsonProperty("profileName")]
        public string? ProfileName { get; set; }
    }

    /// <summary>Connection details for accessing a NoSQL resource through an access tunnel.</summary>
    public class ResourceaccesstunnelTunnelInfo
    {
        /// <summary>Endpoint address for the tunnel connection.</summary>
        [JsonProperty("endpoint")]
        public string Endpoint { get; set; }
        /// <summary>Name identifying the tunnel.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Authentication token for establishing the tunnel connection.</summary>
        [JsonProperty("token")]
        public string Token { get; set; }
    }

    /// <summary>Standard error response returned when a request fails.</summary>
    public class ResponseErrorResponse
    {
        /// <summary>Short error code or type.</summary>
        [JsonProperty("error")]
        public string Error { get; set; }
        /// <summary>Numeric AccelByte error code.</summary>
        [JsonProperty("errorCode")]
        public int ErrorCode { get; set; }
        /// <summary>Human-readable description of the error.</summary>
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
        /// <summary>Additional error details or nested error information.</summary>
        [JsonProperty("errors")]
        public string Errors { get; set; }
        /// <summary>Key-value pairs used to interpolate dynamic values into the error message.</summary>
        [JsonProperty("messageVariables")]
        public Dictionary<string, string> MessageVariables { get; set; }
        /// <summary>Name of the error.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Short phrase describing the reason for the error.</summary>
        [JsonProperty("reason")]
        public string Reason { get; set; }
    }

    public class SqlresourceSQLResourceConfiguration
    {
        /// <summary>Maximum Aurora Capacity Units (ACU) for the cluster.</summary>
        [JsonProperty("maxACU")]
        public double MaxACU { get; set; }
        /// <summary>Minimum Aurora Capacity Units (ACU) for the cluster.</summary>
        [JsonProperty("minACU")]
        public double MinACU { get; set; }
        /// <summary>Whether the cluster is deployed across multiple availability zones.</summary>
        [JsonProperty("multiAZ")]
        public bool MultiAZ { get; set; }
        /// <summary>Name of the configuration profile applied to the cluster.</summary>
        [JsonProperty("profileName")]
        public string? ProfileName { get; set; }
    }

}