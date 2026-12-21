// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace AccelByte.SDK.Services.Gdpr.Models
{
    /// <summary>Configuration for an Extend app, including its name and namespace.</summary>
    public class DtoExtendConfigDTO
    {
        /// <summary>Extend app name</summary>
        [JsonProperty("appName")]
        public string AppName { get; set; }
        /// <summary>Extend app namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
    }

    /// <summary>Completed or failed account deletion request with its status and timestamps.</summary>
    public class DtoFinishedDataDeletion
    {
        /// <summary>Error message describing the cause of failure. Present only when the request has failed.</summary>
        [JsonProperty("failedMessage")]
        public string? FailedMessage { get; set; }
        /// <summary>Finished deletion date</summary>
        [JsonProperty("finishedDate")]
        public string FinishedDate { get; set; }
        /// <summary>Request deletion date</summary>
        [JsonProperty("requestDate")]
        public string RequestDate { get; set; }
        /// <summary>Current status of the deletion request. Valid values: Completed, Failed.</summary>
        [JsonProperty("status")]
        public DtoFinishedDataDeletionStatus Status { get; set; }
        /// <summary>AccelByte user ID of the deleted account. The system anonymizes this field automatically 7 days after successful deletion.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum DtoFinishedDataDeletionStatus
    {
        [EnumMember(Value = "Completed")]
        Completed,
        [EnumMember(Value = "Failed")]
        Failed
    }

    /// <summary>Completed or failed personal data request with request metadata and status.</summary>
    public class DtoFinishedDataRequest
    {
        /// <summary>Date when the generated data package expires, 28 days after the completion date. Present only when the request has completed. Format: ISO 8601.</summary>
        [JsonProperty("dataExpirationDate")]
        public string? DataExpirationDate { get; set; }
        /// <summary>Error message describing the cause of failure. Present only when the request has failed.</summary>
        [JsonProperty("failedMessage")]
        public string? FailedMessage { get; set; }
        /// <summary>Timestamp when the service completed processing the data request. Format: ISO 8601.</summary>
        [JsonProperty("finishedDate")]
        public string FinishedDate { get; set; }
        /// <summary>Timestamp of the data request submission. Format: ISO 8601.</summary>
        [JsonProperty("requestDate")]
        public string RequestDate { get; set; }
        /// <summary>Unique identifier of the personal data request.</summary>
        [JsonProperty("requestId")]
        public string RequestId { get; set; }
        /// <summary>Current status of the data request. Valid values: Completed, Failed.</summary>
        [JsonProperty("status")]
        public DtoFinishedDataRequestStatus Status { get; set; }
        /// <summary>AccelByte user ID of the requesting user.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum DtoFinishedDataRequestStatus
    {
        [EnumMember(Value = "Completed")]
        Completed,
        [EnumMember(Value = "Failed")]
        Failed
    }

    /// <summary>Paginated list of finished account deletion requests.</summary>
    public class DtoListFinishedDataDeletion
    {
        /// <summary>Array of finished account deletion records.</summary>
        [JsonProperty("data")]
        public List<DtoFinishedDataDeletion> Data { get; set; }
    }

    /// <summary>Paginated list of finished personal data requests.</summary>
    public class DtoListFinishedDataRequests
    {
        /// <summary>Array of finished personal data request records.</summary>
        [JsonProperty("data")]
        public List<DtoFinishedDataRequest> Data { get; set; }
    }

    /// <summary>Platform-specific credentials for configuring account closure. Required fields vary by platform.</summary>
    public class DtoPlatformAccountClosureClientRequest
    {
        /// <summary>Required for xbox</summary>
        [JsonProperty("bpCert")]
        public string? BpCert { get; set; }
        /// <summary>Required for xbox</summary>
        [JsonProperty("bpCertFileName")]
        public string? BpCertFileName { get; set; }
        /// <summary>Required for psn</summary>
        [JsonProperty("clientId")]
        public string? ClientId { get; set; }
        /// <summary>Required for xbox</summary>
        [JsonProperty("password")]
        public string? Password { get; set; }
        /// <summary>Required for steam</summary>
        [JsonProperty("publisherKey")]
        public string? PublisherKey { get; set; }
        /// <summary>Required for xbox</summary>
        [JsonProperty("sandboxId")]
        public string? SandboxId { get; set; }
        /// <summary>Required for psn</summary>
        [JsonProperty("secret")]
        public string? Secret { get; set; }
    }

    /// <summary>Platform account closure client configuration, including platform-specific credentials and metadata.</summary>
    public class DtoPlatformAccountClosureClientResponse
    {
        /// <summary>Xbox Business Partner certificate expiry timestamp, in Unix epoch milliseconds.</summary>
        [JsonProperty("bpCertExpireAt")]
        public long? BpCertExpireAt { get; set; }
        /// <summary>Name of the Xbox Business Partner certificate file.</summary>
        [JsonProperty("bpCertFileName")]
        public string? BpCertFileName { get; set; }
        /// <summary>PSN client ID used for account closure.</summary>
        [JsonProperty("clientId")]
        public string? ClientId { get; set; }
        /// <summary>Namespace the account closure configuration belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Platform identifier for this configuration, such as steamnetwork, xbox, or psn.</summary>
        [JsonProperty("platform")]
        public string Platform { get; set; }
        /// <summary>Steam publisher key used for account closure.</summary>
        [JsonProperty("publisherKey")]
        public string? PublisherKey { get; set; }
        /// <summary>Xbox sandbox ID used for account closure.</summary>
        [JsonProperty("sandboxId")]
        public string? SandboxId { get; set; }
        /// <summary>PSN client secret used for account closure.</summary>
        [JsonProperty("secret")]
        public string? Secret { get; set; }
        /// <summary>Timestamp when this configuration was last updated (Unix epoch milliseconds).</summary>
        [JsonProperty("updatedAt")]
        public long UpdatedAt { get; set; }
    }

    /// <summary>List of platform account closure client configurations.</summary>
    public class DtoPlatformAccountClosureClientsResponse
    {
        /// <summary>Array of platform account closure client configurations.</summary>
        [JsonProperty("data")]
        public List<DtoPlatformAccountClosureClientResponse> Data { get; set; }
    }

    /// <summary>Mock closure request for testing the platform account closure flow.</summary>
    public class DtoPlatformAccountClosureMockRequest
    {
        /// <summary>Platform user ID to simulate account closure for.</summary>
        [JsonProperty("platformUserId")]
        public string PlatformUserId { get; set; }
        /// <summary>Sandbox environment identifier for the platform.</summary>
        [JsonProperty("sandbox")]
        public string Sandbox { get; set; }
        /// <summary>Start the account closure process immediately</summary>
        [JsonProperty("startImmediately")]
        public bool StartImmediately { get; set; }
    }

    /// <summary>Summary of a personal data request status and download URL for server-to-server use.</summary>
    public class DtoS2SDataRequestSummary
    {
        /// <summary>Error message describing the cause of failure. Present only when the request has failed.</summary>
        [JsonProperty("failedMessage")]
        public string? FailedMessage { get; set; }
        /// <summary>Current status of the data request. Valid values: Canceled, Completed, Failed, In-Progress, Pending.</summary>
        [JsonProperty("status")]
        public DtoS2SDataRequestSummaryStatus Status { get; set; }
        /// <summary>Download URL for the data package. Present only when the request has completed.</summary>
        [JsonProperty("url")]
        public string? Url { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum DtoS2SDataRequestSummaryStatus
    {
        [EnumMember(Value = "Canceled")]
        Canceled,
        [EnumMember(Value = "Completed")]
        Completed,
        [EnumMember(Value = "Failed")]
        Failed,
        [EnumMember(Value = "In-Progress")]
        InProgress,
        [EnumMember(Value = "Pending")]
        Pending
    }

    /// <summary>Service configuration specifying the protocol and URL for GDPR data operations.</summary>
    public class DtoServiceConfigDTO
    {
        /// <summary>Communication protocol for the service. Valid values: EVENT, GRPC.</summary>
        [JsonProperty("protocol")]
        public DtoServiceConfigDTOProtocol Protocol { get; set; }
        /// <summary>Skip waiting for ack event from this service, used in "EVENT" protocol only.</summary>
        [JsonProperty("skipAck")]
        public bool? SkipAck { get; set; }
        /// <summary>Url of the service with port number, required in "GRPC" protocol</summary>
        [JsonProperty("url")]
        public string? Url { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum DtoServiceConfigDTOProtocol
    {
        [EnumMember(Value = "EVENT")]
        EVENT,
        [EnumMember(Value = "GRPC")]
        GRPC
    }

    /// <summary>Configuration for a registered service handling GDPR data retrieval or deletion operations.</summary>
    public class DtoServiceConfigurationDTO
    {
        /// <summary>Extend configuration detail, required when "type" is "EXTEND"</summary>
        [JsonProperty("extendConfig")]
        public DtoExtendConfigDTO? ExtendConfig { get; set; }
        /// <summary>Service id</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Associated AccelByte package (e.g., foundations, online, multiplayer)</summary>
        [JsonProperty("package")]
        public string? Package { get; set; }
        /// <summary>Service configuration detail, required when "type" is "SERVICE"</summary>
        [JsonProperty("serviceConfig")]
        public DtoServiceConfigDTO? ServiceConfig { get; set; }
        /// <summary>Service type</summary>
        [JsonProperty("type")]
        public DtoServiceConfigurationDTOType Type { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum DtoServiceConfigurationDTOType
    {
        [EnumMember(Value = "EXTEND")]
        EXTEND,
        [EnumMember(Value = "SERVICE")]
        SERVICE
    }

    /// <summary>Request body for updating registered service configurations.</summary>
    public class DtoServiceConfigurationUpdateRequest
    {
        /// <summary>List of service configurations to register or update.</summary>
        [JsonProperty("services")]
        public List<DtoServiceConfigurationDTO> Services { get; set; }
    }

    /// <summary>Registered service configurations for the namespace.</summary>
    public class DtoServicesConfigurationResponse
    {
        /// <summary>List of registered service configurations.</summary>
        [JsonProperty("services")]
        public List<DtoServiceConfigurationDTO> Services { get; set; }
    }

    /// <summary>Paginated list of platform account closure histories for a user.</summary>
    public class DtoUserPlatformAccountClosureHistoriesResponse
    {
        /// <summary>Array of platform account closure history records.</summary>
        [JsonProperty("data")]
        public List<DtoUserPlatformAccountClosureHistory> Data { get; set; }
        [JsonProperty("pagination")]
        public ModelsPagination Pagination { get; set; }
    }

    /// <summary>Record of a user's platform account closure event.</summary>
    public class DtoUserPlatformAccountClosureHistory
    {
        /// <summary>Timestamp when the platform closed the account, in Unix epoch milliseconds.</summary>
        [JsonProperty("closedDate")]
        public long ClosedDate { get; set; }
        /// <summary>AccelByte environment where the closure occurred.</summary>
        [JsonProperty("environment")]
        public string Environment { get; set; }
        /// <summary>Namespace the account closure belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Platform identifier of the closed account, such as steamnetwork, xbox, or psn.</summary>
        [JsonProperty("platform")]
        public string Platform { get; set; }
        /// <summary>User identifier on the third-party platform for the closed account.</summary>
        [JsonProperty("platformUserId")]
        public string PlatformUserId { get; set; }
        /// <summary>AccelByte user ID of the closed account.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Request body for validating an Xbox Business Partner certificate.</summary>
    public class DtoXboxBPCertValidationRequest
    {
        /// <summary>Xbox Business Partner certificate file contents.</summary>
        [JsonProperty("bpCert")]
        public string BpCert { get; set; }
        /// <summary>Password to decrypt the Xbox Business Partner certificate.</summary>
        [JsonProperty("password")]
        public string Password { get; set; }
    }

    /// <summary>Result of Xbox Business Partner certificate validation.</summary>
    public class DtoXboxBPCertValidationResponse
    {
        /// <summary>Certificate expiry timestamp, in Unix epoch milliseconds.</summary>
        [JsonProperty("expirationDate")]
        public long ExpirationDate { get; set; }
        /// <summary>Whether the certificate has expired.</summary>
        [JsonProperty("expired")]
        public bool Expired { get; set; }
    }

    /// <summary>Personal data retrieval request confirmation with namespace and user details.</summary>
    public class ModelsDataRetrievalResponse
    {
        /// <summary>Namespace the request belongs to.</summary>
        [JsonProperty("Namespace")]
        public string Namespace { get; set; }
        /// <summary>Timestamp of the personal data request. Format: ISO 8601.</summary>
        [JsonProperty("RequestDate")]
        public string RequestDate { get; set; }
        /// <summary>AccelByte user ID of the requesting user.</summary>
        [JsonProperty("UserID")]
        public string UserID { get; set; }
    }

    /// <summary>Account deletion request record with user identity and request status.</summary>
    public class ModelsDeletionData
    {
        /// <summary>User's display name at the time of the deletion request.</summary>
        [JsonProperty("DisplayName")]
        public string DisplayName { get; set; }
        /// <summary>Timestamp of the deletion request submission. Format: ISO 8601.</summary>
        [JsonProperty("RequestDate")]
        public string RequestDate { get; set; }
        /// <summary>Current status of the deletion request. Valid values: Completed, Failed, In-Progress, Pending, Request.</summary>
        [JsonProperty("Status")]
        public ModelsDeletionDataStatus Status { get; set; }
        /// <summary>User's unique display name at the time of the deletion request.</summary>
        [JsonProperty("UniqueDisplayName")]
        public string UniqueDisplayName { get; set; }
        /// <summary>AccelByte user ID of the account submitted for deletion.</summary>
        [JsonProperty("UserID")]
        public string UserID { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsDeletionDataStatus
    {
        [EnumMember(Value = "Completed")]
        Completed,
        [EnumMember(Value = "Failed")]
        Failed,
        [EnumMember(Value = "In-Progress")]
        InProgress,
        [EnumMember(Value = "Pending")]
        Pending,
        [EnumMember(Value = "Request")]
        Request
    }

    /// <summary>Current deletion status for a user's account, including scheduled and execution dates.</summary>
    public class ModelsDeletionStatus
    {
        /// <summary>Scheduled timestamp for account deletion. Format: ISO 8601.</summary>
        [JsonProperty("DeletionDate")]
        public string DeletionDate { get; set; }
        /// <summary>Whether the account is currently scheduled for deletion.</summary>
        [JsonProperty("DeletionStatus")]
        public bool DeletionStatus { get; set; }
        /// <summary>User's display name.</summary>
        [JsonProperty("DisplayName")]
        public string DisplayName { get; set; }
        /// <summary>Timestamp when the system executed the account deletion. Format: ISO 8601.</summary>
        [JsonProperty("ExecutionDate")]
        public string? ExecutionDate { get; set; }
        /// <summary>Current status of the deletion process. Valid values: Completed, Failed, In-Progress, Pending, Request.</summary>
        [JsonProperty("Status")]
        public ModelsDeletionStatusStatus Status { get; set; }
        /// <summary>AccelByte user ID of the account.</summary>
        [JsonProperty("UserID")]
        public string UserID { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsDeletionStatusStatus
    {
        [EnumMember(Value = "Completed")]
        Completed,
        [EnumMember(Value = "Failed")]
        Failed,
        [EnumMember(Value = "In-Progress")]
        InProgress,
        [EnumMember(Value = "Pending")]
        Pending,
        [EnumMember(Value = "Request")]
        Request
    }

    /// <summary>Paginated list of account deletion data records.</summary>
    public class ModelsListDeletionDataResponse
    {
        /// <summary>Deletion data records for the queried users.</summary>
        [JsonProperty("Data")]
        public List<ModelsDeletionData> Data { get; set; }
        [JsonProperty("Paging")]
        public ModelsPagination Paging { get; set; }
    }

    /// <summary>Paginated list of personal data records.</summary>
    public class ModelsListPersonalDataResponse
    {
        /// <summary>Personal data records for the queried users.</summary>
        [JsonProperty("Data")]
        public List<ModelsPersonalData> Data { get; set; }
        [JsonProperty("Paging")]
        public ModelsPagination Paging { get; set; }
    }

    /// <summary>Cursor links for navigating paginated result sets.</summary>
    public class ModelsPagination
    {
        /// <summary>URL to the first page of results.</summary>
        [JsonProperty("First")]
        public string First { get; set; }
        /// <summary>URL to the last page of results.</summary>
        [JsonProperty("Last")]
        public string Last { get; set; }
        /// <summary>URL to the next page of results.</summary>
        [JsonProperty("Next")]
        public string Next { get; set; }
        /// <summary>URL to the previous page of results.</summary>
        [JsonProperty("Previous")]
        public string Previous { get; set; }
    }

    /// <summary>Personal data request record for a user, including request status and per-service results.</summary>
    public class ModelsPersonalData
    {
        /// <summary>Timestamp when the personal data download URL expires. Format: ISO 8601.</summary>
        [JsonProperty("DataExpirationDate")]
        public string DataExpirationDate { get; set; }
        /// <summary>User's display name.</summary>
        [JsonProperty("DisplayName")]
        public string DisplayName { get; set; }
        /// <summary>Timestamp of the personal data request submission. Format: ISO 8601.</summary>
        [JsonProperty("RequestDate")]
        public string RequestDate { get; set; }
        /// <summary>Map of service names to error messages encountered during data retrieval.</summary>
        [JsonProperty("ServiceErrors")]
        public Dictionary<string, string> ServiceErrors { get; set; }
        /// <summary>Map of service names to their data retrieval status.</summary>
        [JsonProperty("ServiceStatuses")]
        public Dictionary<string, string> ServiceStatuses { get; set; }
        /// <summary>Status of the personal data request. Valid values: Canceled, Completed, Failed, In-Progress, Pending.</summary>
        [JsonProperty("Status")]
        public ModelsPersonalDataStatus Status { get; set; }
        /// <summary>AccelByte user ID of the account.</summary>
        [JsonProperty("UserID")]
        public string UserID { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsPersonalDataStatus
    {
        [EnumMember(Value = "Canceled")]
        Canceled,
        [EnumMember(Value = "Completed")]
        Completed,
        [EnumMember(Value = "Failed")]
        Failed,
        [EnumMember(Value = "In-Progress")]
        InProgress,
        [EnumMember(Value = "Pending")]
        Pending
    }

    /// <summary>Confirmation of a submitted account deletion request, identifying the affected user and namespace.</summary>
    public class ModelsRequestDeleteResponse
    {
        /// <summary>Namespace the deletion request belongs to.</summary>
        [JsonProperty("Namespace")]
        public string Namespace { get; set; }
        /// <summary>AccelByte user ID of the account scheduled for deletion.</summary>
        [JsonProperty("UserID")]
        public string UserID { get; set; }
    }

    /// <summary>Confirmation of a submitted S2S personal data retrieval request, including the assigned request ID.</summary>
    public class ModelsS2SDataRetrievalResponse
    {
        /// <summary>Namespace the data retrieval request belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Timestamp of the data retrieval request submission. Format: ISO 8601.</summary>
        [JsonProperty("requestDate")]
        public string RequestDate { get; set; }
        /// <summary>Unique identifier for the data retrieval request.</summary>
        [JsonProperty("requestId")]
        public string RequestId { get; set; }
        /// <summary>AccelByte user ID of the account.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Confirmation of a submitted S2S account deletion request, identifying the affected user and namespace.</summary>
    public class ModelsS2SRequestDeleteResponse
    {
        /// <summary>Namespace the deletion request belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>AccelByte user ID of the account scheduled for deletion.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Download URL for a user's personal data package, available once the retrieval request completes.</summary>
    public class ModelsS2SUserDataURL
    {
        /// <summary>Download URL for the user's personal data, available when the request has completed.</summary>
        [JsonProperty("url")]
        public string Url { get; set; }
    }

    /// <summary>Download URL for a user's personal data package.</summary>
    public class ModelsUserDataURL
    {
        /// <summary>Download URL for the user's personal data.</summary>
        [JsonProperty("URL")]
        public string URL { get; set; }
    }

    /// <summary>Personal data request record for the current user, including request status and download URL expiry date.</summary>
    public class ModelsUserPersonalData
    {
        /// <summary>Timestamp when the personal data download URL expires. Format: ISO 8601.</summary>
        [JsonProperty("DataExpirationDate")]
        public string DataExpirationDate { get; set; }
        /// <summary>Timestamp of the personal data request submission. Format: ISO 8601.</summary>
        [JsonProperty("RequestDate")]
        public string RequestDate { get; set; }
        /// <summary>Status of the personal data request. Valid values: Canceled, Completed, Failed, In-Progress, Pending.</summary>
        [JsonProperty("Status")]
        public ModelsUserPersonalDataStatus Status { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsUserPersonalDataStatus
    {
        [EnumMember(Value = "Canceled")]
        Canceled,
        [EnumMember(Value = "Completed")]
        Completed,
        [EnumMember(Value = "Failed")]
        Failed,
        [EnumMember(Value = "In-Progress")]
        InProgress,
        [EnumMember(Value = "Pending")]
        Pending
    }

    /// <summary>Paginated list of personal data request records for the current user.</summary>
    public class ModelsUserPersonalDataResponse
    {
        /// <summary>Personal data request records for the current user.</summary>
        [JsonProperty("Data")]
        public List<ModelsUserPersonalData> Data { get; set; }
        [JsonProperty("Paging")]
        public ModelsPagination Paging { get; set; }
    }

    /// <summary>Standard error response returned when an operation fails.</summary>
    public class ResponseError
    {
        /// <summary>AccelByte error code identifying the specific error condition.</summary>
        [JsonProperty("errorCode")]
        public int ErrorCode { get; set; }
        /// <summary>Human-readable description of the error.</summary>
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
        /// <summary>Key-value pairs providing context for the error message.</summary>
        [JsonProperty("messageVariables")]
        public Dictionary<string, string>? MessageVariables { get; set; }
    }

}