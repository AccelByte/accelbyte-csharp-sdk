// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace AccelByte.SDK.Services.Legal.Models
{
    /// <summary>Policy version acceptance request submitted when accepting or revoking agreement terms.</summary>
    public class AcceptAgreementRequest
    {
        /// <summary>Whether the user accepts the policy version.</summary>
        [JsonProperty("isAccepted")]
        public bool IsAccepted { get; set; }
        /// <summary>Whether to send a marketing event on acceptance.</summary>
        [JsonProperty("isNeedToSendEventMarketing")]
        public bool? IsNeedToSendEventMarketing { get; set; }
        /// <summary>ID of the localized policy version the user is accepting.</summary>
        [JsonProperty("localizedPolicyVersionId")]
        public string LocalizedPolicyVersionId { get; set; }
        /// <summary>ID of the policy associated with the accepted version.</summary>
        [JsonProperty("policyId")]
        public string PolicyId { get; set; }
        /// <summary>ID of the policy version the user is accepting.</summary>
        [JsonProperty("policyVersionId")]
        public string PolicyVersionId { get; set; }
    }

    /// <summary>Result of an agreement acceptance, indicating whether the user is now compliant with all required policies.</summary>
    public class AcceptAgreementResponse
    {
        /// <summary>Eligibility Status after Accept Agreement</summary>
        [JsonProperty("comply")]
        public bool Comply { get; set; }
        /// <summary>DEPRECATED the name is not clear, changed with comply</summary>
        [JsonProperty("proceed")]
        public bool Proceed { get; set; }
    }

    /// <summary>Request body for creating a new base policy (v2).</summary>
    public class CreateBasePolicyRequest
    {
        /// <summary>List of OAuth client IDs this policy applies to.</summary>
        [JsonProperty("affectedClientIds")]
        public List<string>? AffectedClientIds { get; set; }
        /// <summary>List of country codes this policy applies to.</summary>
        [JsonProperty("affectedCountries")]
        public List<string>? AffectedCountries { get; set; }
        /// <summary>The name used to identify this base policy.</summary>
        [JsonProperty("basePolicyName")]
        public string? BasePolicyName { get; set; }
        /// <summary>Name of the country group, applicable when country type is COUNTRY_GROUP.</summary>
        [JsonProperty("countryGroupName")]
        public string? CountryGroupName { get; set; }
        /// <summary>Country type, only accept COUNTRY or COUNTRY_GROUP</summary>
        [JsonProperty("countryType")]
        public CreateBasePolicyRequestCountryType? CountryType { get; set; }
        /// <summary>Human-readable description of the policy.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Active status of this policy, it will affect user's eligibility status check</summary>
        [JsonProperty("isHidden")]
        public bool? IsHidden { get; set; }
        /// <summary>Hide the policy from public(e.g. legal website), it will NOT affect user's eligibility status check</summary>
        [JsonProperty("isHiddenPublic")]
        public bool? IsHiddenPublic { get; set; }
        /// <summary>List of tags used to filter or categorize the policy.</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>ID of the policy type.</summary>
        [JsonProperty("typeId")]
        public string? TypeId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum CreateBasePolicyRequestCountryType
    {
        [EnumMember(Value = "COUNTRY")]
        COUNTRY,
        [EnumMember(Value = "COUNTRY_GROUP")]
        COUNTRYGROUP
    }

    /// <summary>Newly created base policy details.</summary>
    public class CreateBasePolicyResponse
    {
        /// <summary>List of OAuth client IDs this policy applies to.</summary>
        [JsonProperty("affectedClientIds")]
        public List<string>? AffectedClientIds { get; set; }
        /// <summary>List of country codes this policy applies to.</summary>
        [JsonProperty("affectedCountries")]
        public List<string>? AffectedCountries { get; set; }
        /// <summary>Name of the country group, when the policy targets a country group.</summary>
        [JsonProperty("countryGroupName")]
        public string? CountryGroupName { get; set; }
        /// <summary>Whether the policy applies to an individual country or a country group. Valid values: COUNTRY, COUNTRY_GROUP.</summary>
        [JsonProperty("countryType")]
        public CreateBasePolicyResponseCountryType? CountryType { get; set; }
        /// <summary>Creation timestamp for the policy. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        /// <summary>Human-readable description of the policy.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Global name of the base policy.</summary>
        [JsonProperty("globalPolicyName")]
        public string? GlobalPolicyName { get; set; }
        /// <summary>Unique identifier for the base policy.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Active status of this policy, it will affect user's eligibility status check</summary>
        [JsonProperty("isHidden")]
        public bool? IsHidden { get; set; }
        /// <summary>Hide the policy from public(e.g. legal website), it will NOT affect user's eligibility status check</summary>
        [JsonProperty("isHiddenPublic")]
        public bool? IsHiddenPublic { get; set; }
        /// <summary>Namespace the policy belongs to.</summary>
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        /// <summary>Unique identifier for the policy.</summary>
        [JsonProperty("policyId")]
        public string? PolicyId { get; set; }
        /// <summary>List of tags associated with the policy.</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>ID of the policy type.</summary>
        [JsonProperty("typeId")]
        public string? TypeId { get; set; }
        /// <summary>Timestamp when the policy was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum CreateBasePolicyResponseCountryType
    {
        [EnumMember(Value = "COUNTRY")]
        COUNTRY,
        [EnumMember(Value = "COUNTRY_GROUP")]
        COUNTRYGROUP
    }

    /// <summary>Request body for creating a localized version of a policy.</summary>
    public class CreateLocalizedPolicyVersionRequest
    {
        /// <summary>MIME content type for the policy.</summary>
        [JsonProperty("contentType")]
        public string? ContentType { get; set; }
        /// <summary>Human-readable description of the localized version.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Locale code identifying the language and region of this version (e.g. en-US, id-ID).</summary>
        [JsonProperty("localeCode")]
        public string? LocaleCode { get; set; }
    }

    /// <summary>Newly created localized policy version details.</summary>
    public class CreateLocalizedPolicyVersionResponse
    {
        /// <summary>Creation timestamp for the localized version. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        /// <summary>Human-readable description of the localized version.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Unique identifier for the localized policy version.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Locale code identifying the language and region of this version (e.g. en-US, id-ID).</summary>
        [JsonProperty("localeCode")]
        public string? LocaleCode { get; set; }
        /// <summary>Timestamp when the localized version was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
    }

    /// <summary>Request body for creating a country-specific policy under a base policy.</summary>
    public class CreatePolicyRequest
    {
        /// <summary>List of country codes included in this policy.</summary>
        [JsonProperty("countries")]
        public List<string>? Countries { get; set; }
        /// <summary>ISO 3166-1 alpha-2 country code this policy applies to.</summary>
        [JsonProperty("countryCode")]
        public string? CountryCode { get; set; }
        /// <summary>Name of the country group, applicable when country type is COUNTRY_GROUP.</summary>
        [JsonProperty("countryGroupName")]
        public string? CountryGroupName { get; set; }
        /// <summary>Country type, only accept COUNTRY or COUNTRY_GROUP</summary>
        [JsonProperty("countryType")]
        public CreatePolicyRequestCountryType? CountryType { get; set; }
        /// <summary>Human-readable description of the policy.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Whether this policy defaults to selected when no country-specific policy matches.</summary>
        [JsonProperty("isDefaultSelection")]
        public bool? IsDefaultSelection { get; set; }
        /// <summary>Whether acceptance of this policy is mandatory for users.</summary>
        [JsonProperty("isMandatory")]
        public bool? IsMandatory { get; set; }
        /// <summary>The name used to identify this policy.</summary>
        [JsonProperty("policyName")]
        public string? PolicyName { get; set; }
        /// <summary>Whether users receive notifications on policy updates.</summary>
        [JsonProperty("shouldNotifyOnUpdate")]
        public bool? ShouldNotifyOnUpdate { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum CreatePolicyRequestCountryType
    {
        [EnumMember(Value = "COUNTRY")]
        COUNTRY,
        [EnumMember(Value = "COUNTRY_GROUP")]
        COUNTRYGROUP
    }

    /// <summary>Newly created country-specific policy details.</summary>
    public class CreatePolicyResponse
    {
        /// <summary>List of country codes included in this policy.</summary>
        [JsonProperty("countries")]
        public List<string>? Countries { get; set; }
        /// <summary>ISO 3166-1 alpha-2 country code this policy applies to.</summary>
        [JsonProperty("countryCode")]
        public string CountryCode { get; set; }
        /// <summary>Name of the country group, when the policy targets a country group.</summary>
        [JsonProperty("countryGroupName")]
        public string? CountryGroupName { get; set; }
        /// <summary>Whether the policy applies to an individual country or a country group. Valid values: COUNTRY, COUNTRY_GROUP.</summary>
        [JsonProperty("countryType")]
        public CreatePolicyResponseCountryType? CountryType { get; set; }
        /// <summary>Creation timestamp for the policy. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        /// <summary>Human-readable description of the policy.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Unique identifier for the policy.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Whether this policy defaults to selected when no country-specific policy matches.</summary>
        [JsonProperty("isDefaultSelection")]
        public bool IsDefaultSelection { get; set; }
        /// <summary>Whether acceptance of this policy is mandatory for users.</summary>
        [JsonProperty("isMandatory")]
        public bool IsMandatory { get; set; }
        /// <summary>The name used to identify this policy.</summary>
        [JsonProperty("policyName")]
        public string PolicyName { get; set; }
        /// <summary>List of policy versions associated with this policy.</summary>
        [JsonProperty("policyVersions")]
        public List<PolicyVersionObject>? PolicyVersions { get; set; }
        /// <summary>Human-readable unique identifier for the policy.</summary>
        [JsonProperty("readableId")]
        public string? ReadableId { get; set; }
        /// <summary>Whether users receive notifications on policy updates.</summary>
        [JsonProperty("shouldNotifyOnUpdate")]
        public bool ShouldNotifyOnUpdate { get; set; }
        /// <summary>Timestamp when the policy was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum CreatePolicyResponseCountryType
    {
        [EnumMember(Value = "COUNTRY")]
        COUNTRY,
        [EnumMember(Value = "COUNTRY_GROUP")]
        COUNTRYGROUP
    }

    /// <summary>Request body for creating a new version of a policy.</summary>
    public class CreatePolicyVersionRequest
    {
        /// <summary>Human-readable description of this policy version.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Display label for this version shown to users (e.g. 1.0, 2024-Q1).</summary>
        [JsonProperty("displayVersion")]
        public string? DisplayVersion { get; set; }
        /// <summary>Whether this version is in the committed state and no longer accepts edits.</summary>
        [JsonProperty("isCommitted")]
        public bool? IsCommitted { get; set; }
    }

    /// <summary>Newly created policy version details.</summary>
    public class CreatePolicyVersionResponse
    {
        /// <summary>ID of the base policy this version belongs to.</summary>
        [JsonProperty("basePolicyId")]
        public string? BasePolicyId { get; set; }
        /// <summary>Creation timestamp for the policy version. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        /// <summary>Human-readable description of this policy version.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Display label for this version shown to users.</summary>
        [JsonProperty("displayVersion")]
        public string? DisplayVersion { get; set; }
        /// <summary>Unique identifier for the policy version.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Whether this version is in the committed state and no longer accepts edits.</summary>
        [JsonProperty("isCommitted")]
        public bool? IsCommitted { get; set; }
        /// <summary>Timestamp when the policy version was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
    }

    /// <summary>Status and download URL for an exported agreements CSV file.</summary>
    public class DownloadExportedAgreementsInCSVResponse
    {
        /// <summary>Whether the export process has completed.</summary>
        [JsonProperty("done")]
        public bool Done { get; set; }
        /// <summary>Download URL for the CSV file. Available only after the export process has completed.</summary>
        [JsonProperty("downloadUrl")]
        public string? DownloadUrl { get; set; }
    }

    /// <summary>Standard error response returned by the API.</summary>
    public class ErrorEntity
    {
        /// <summary>Internal server error stack trace in configured environment</summary>
        [JsonProperty("devStackTrace")]
        public string? DevStackTrace { get; set; }
        /// <summary>Numeric error code</summary>
        [JsonProperty("errorCode")]
        public int ErrorCode { get; set; }
        /// <summary>Human-readable message describing the error.</summary>
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
        /// <summary>Map of template variable substitutions used in the error message.</summary>
        [JsonProperty("messageVariables")]
        public Dictionary<string, string>? MessageVariables { get; set; }
        [JsonProperty("requiredPermission")]
        public Permission? RequiredPermission { get; set; }
    }

    /// <summary>Validation failure details for a named request field, including the field path and error code.</summary>
    public class FieldValidationError
    {
        /// <summary>Error code identifying the validation failure.</summary>
        [JsonProperty("errorCode")]
        public string? ErrorCode { get; set; }
        /// <summary>Name of the field that failed validation.</summary>
        [JsonProperty("errorField")]
        public string? ErrorField { get; set; }
        /// <summary>Human-readable message describing the validation error.</summary>
        [JsonProperty("errorMessage")]
        public string? ErrorMessage { get; set; }
        /// <summary>Value submitted for the field that failed validation.</summary>
        [JsonProperty("errorValue")]
        public string? ErrorValue { get; set; }
        /// <summary>Map of template variable substitutions used in the error message.</summary>
        [JsonProperty("messageVariables")]
        public Dictionary<string, string>? MessageVariables { get; set; }
    }

    /// <summary>Response returned when initiating an export of user agreements to CSV.</summary>
    public class InitiateExportAgreementsToCSVResponse
    {
        /// <summary>Export Id is a combination of request timestamp, start time and end time.</summary>
        [JsonProperty("exportId")]
        public string ExportId { get; set; }
        /// <summary>Processing the export</summary>
        [JsonProperty("processing")]
        public bool Processing { get; set; }
    }

    /// <summary>Indicates whether the legal service data is ready to serve requests.</summary>
    public class LegalReadinessStatusResponse
    {
        /// <summary>Whether the legal service data is fully loaded and ready.</summary>
        [JsonProperty("isReady")]
        public bool? IsReady { get; set; }
    }

    /// <summary>Localized version of a policy containing locale-specific content and metadata.</summary>
    public class LocalizedPolicyVersionObject
    {
        /// <summary>Checksum of the attached policy document for integrity verification.</summary>
        [JsonProperty("attachmentChecksum")]
        public string? AttachmentChecksum { get; set; }
        /// <summary>URL or path to the attached policy document.</summary>
        [JsonProperty("attachmentLocation")]
        public string? AttachmentLocation { get; set; }
        /// <summary>Version identifier for the policy document attachment.</summary>
        [JsonProperty("attachmentVersionIdentifier")]
        public string? AttachmentVersionIdentifier { get; set; }
        /// <summary>MIME content type for the policy.</summary>
        [JsonProperty("contentType")]
        public string? ContentType { get; set; }
        /// <summary>Creation timestamp for this localized version. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        /// <summary>Human-readable description of the localized version.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Unique identifier for the localized policy version.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Whether this is the default localized version for its locale.</summary>
        [JsonProperty("isDefaultSelection")]
        public bool IsDefaultSelection { get; set; }
        /// <summary>Locale code identifying the language and region of this version (e.g. en-US, id-ID).</summary>
        [JsonProperty("localeCode")]
        public string LocaleCode { get; set; }
        /// <summary>Publication date for this localized version. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("publishedDate")]
        public string? PublishedDate { get; set; }
        /// <summary>Publication status of this localized version.</summary>
        [JsonProperty("status")]
        public LocalizedPolicyVersionObjectStatus? Status { get; set; }
        /// <summary>Timestamp when this localized version was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum LocalizedPolicyVersionObjectStatus
    {
        [EnumMember(Value = "DRAFT")]
        DRAFT,
        [EnumMember(Value = "PUBLISHED")]
        PUBLISHED
    }

    /// <summary>Paginated list of user-accepted agreement records.</summary>
    public class PagedRetrieveUserAcceptedAgreementResponse
    {
        /// <summary>List of accepted agreement records for the current page.</summary>
        [JsonProperty("data")]
        public List<RetrieveUserAcceptedAgreementResponse>? Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
    }

    /// <summary>Cursor-based pagination links for navigating result sets.</summary>
    public class Paging
    {
        /// <summary>Cursor for forward pagination. Pass as the after parameter to retrieve the next page.</summary>
        [JsonProperty("next")]
        public string? Next { get; set; }
        /// <summary>Cursor for backward pagination. Pass as the before parameter to retrieve the previous page.</summary>
        [JsonProperty("previous")]
        public string? Previous { get; set; }
    }

    /// <summary>IAM permission required to perform an action on a resource.</summary>
    public class Permission
    {
        /// <summary>Bitmask representing the allowed actions (e.g. CREATE, READ, UPDATE, DELETE).</summary>
        [JsonProperty("action")]
        public int? Action { get; set; }
        /// <summary>Resource identifier the permission applies to (e.g. NAMESPACE:{namespace}:LEGAL).</summary>
        [JsonProperty("resource")]
        public string? Resource { get; set; }
    }

    /// <summary>Country-specific policy with acceptance settings and version information.</summary>
    public class PolicyObject
    {
        /// <summary>List of country codes included in this policy.</summary>
        [JsonProperty("countries")]
        public List<string>? Countries { get; set; }
        /// <summary>ISO 3166-1 alpha-2 country code this policy applies to.</summary>
        [JsonProperty("countryCode")]
        public string CountryCode { get; set; }
        /// <summary>Code identifying the country group this policy belongs to.</summary>
        [JsonProperty("countryGroupCode")]
        public string? CountryGroupCode { get; set; }
        /// <summary>Name of the country group, when the policy targets a country group.</summary>
        [JsonProperty("countryGroupName")]
        public string? CountryGroupName { get; set; }
        /// <summary>Whether the policy applies to an individual country or a country group. Valid values: COUNTRY, COUNTRY_GROUP.</summary>
        [JsonProperty("countryType")]
        public PolicyObjectCountryType? CountryType { get; set; }
        /// <summary>Creation timestamp for the policy. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        /// <summary>Human-readable description of the policy.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Unique identifier for the policy.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Whether the user has opted into this policy by default.</summary>
        [JsonProperty("isDefaultOpted")]
        public bool IsDefaultOpted { get; set; }
        /// <summary>Whether this policy defaults to selected when no country-specific policy matches.</summary>
        [JsonProperty("isDefaultSelection")]
        public bool IsDefaultSelection { get; set; }
        /// <summary>Whether acceptance of this policy is mandatory for users.</summary>
        [JsonProperty("isMandatory")]
        public bool IsMandatory { get; set; }
        /// <summary>The name used to identify this policy.</summary>
        [JsonProperty("policyName")]
        public string PolicyName { get; set; }
        /// <summary>Human-readable unique identifier for the policy.</summary>
        [JsonProperty("readableId")]
        public string? ReadableId { get; set; }
        /// <summary>Whether users receive notifications on policy updates.</summary>
        [JsonProperty("shouldNotifyOnUpdate")]
        public bool ShouldNotifyOnUpdate { get; set; }
        /// <summary>Timestamp when the policy was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PolicyObjectCountryType
    {
        [EnumMember(Value = "COUNTRY")]
        COUNTRY,
        [EnumMember(Value = "COUNTRY_GROUP")]
        COUNTRYGROUP
    }

    /// <summary>A specific version of a policy, tracking commit status and publication state.</summary>
    public class PolicyVersionObject
    {
        /// <summary>Creation timestamp for the policy version. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        /// <summary>Human-readable description of this policy version.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Display label for this version shown to users.</summary>
        [JsonProperty("displayVersion")]
        public string DisplayVersion { get; set; }
        /// <summary>Unique identifier for the policy version.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Whether this version is in the committed state and no longer accepts edits.</summary>
        [JsonProperty("isCommitted")]
        public bool IsCommitted { get; set; }
        /// <summary>Whether this version is currently in effect and presented to users.</summary>
        [JsonProperty("isInEffect")]
        public bool IsInEffect { get; set; }
        /// <summary>Publication date for this version. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("publishedDate")]
        public string? PublishedDate { get; set; }
        /// <summary>Publication status of this policy version.</summary>
        [JsonProperty("status")]
        public PolicyVersionObjectStatus? Status { get; set; }
        /// <summary>Timestamp when the policy version was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PolicyVersionObjectStatus
    {
        [EnumMember(Value = "DRAFT")]
        DRAFT,
        [EnumMember(Value = "PUBLISHED")]
        PUBLISHED
    }

    /// <summary>Policy version with its associated localized versions.</summary>
    public class PolicyVersionWithLocalizedVersionObject
    {
        /// <summary>Creation timestamp for the policy version. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        /// <summary>Human-readable description of this policy version.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Display label for this version shown to users.</summary>
        [JsonProperty("displayVersion")]
        public string DisplayVersion { get; set; }
        /// <summary>Unique identifier for the policy version.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Whether this version is in the committed state and no longer accepts edits.</summary>
        [JsonProperty("isCommitted")]
        public bool IsCommitted { get; set; }
        /// <summary>Whether this version is currently in effect and presented to users.</summary>
        [JsonProperty("isInEffect")]
        public bool IsInEffect { get; set; }
        /// <summary>List of localized versions of this policy version.</summary>
        [JsonProperty("localizedPolicyVersions")]
        public List<LocalizedPolicyVersionObject>? LocalizedPolicyVersions { get; set; }
        /// <summary>Publication date for this version. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("publishedDate")]
        public string? PublishedDate { get; set; }
        /// <summary>Publication status of this policy version.</summary>
        [JsonProperty("status")]
        public PolicyVersionWithLocalizedVersionObjectStatus? Status { get; set; }
        /// <summary>Timestamp when the policy version was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PolicyVersionWithLocalizedVersionObjectStatus
    {
        [EnumMember(Value = "DRAFT")]
        DRAFT,
        [EnumMember(Value = "PUBLISHED")]
        PUBLISHED
    }

    /// <summary>Record of a user's accepted agreement, including the policy version and acceptance metadata.</summary>
    public class RetrieveAcceptedAgreementResponse
    {
        /// <summary>ISO 3166-1 alpha-2 country code associated with the accepted policy.</summary>
        [JsonProperty("countryCode")]
        public string? CountryCode { get; set; }
        /// <summary>Name of the country group associated with the accepted policy.</summary>
        [JsonProperty("countryGroupName")]
        public string? CountryGroupName { get; set; }
        /// <summary>Whether the policy applies to an individual country or a country group. Valid values: COUNTRY, COUNTRY_GROUP.</summary>
        [JsonProperty("countryType")]
        public RetrieveAcceptedAgreementResponseCountryType? CountryType { get; set; }
        /// <summary>Creation timestamp for this acceptance record. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        /// <summary>Human-readable description of the accepted policy.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Display label of the accepted policy version.</summary>
        [JsonProperty("displayVersion")]
        public string? DisplayVersion { get; set; }
        /// <summary>Unique identifier for this acceptance record.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Whether the user has accepted the policy version.</summary>
        [JsonProperty("isAccepted")]
        public bool? IsAccepted { get; set; }
        [JsonProperty("localizedPolicyVersion")]
        public LocalizedPolicyVersionObject? LocalizedPolicyVersion { get; set; }
        /// <summary>Namespace where the user accepted the policy.</summary>
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        /// <summary>ID of the accepted policy.</summary>
        [JsonProperty("policyId")]
        public string? PolicyId { get; set; }
        /// <summary>Name of the accepted policy.</summary>
        [JsonProperty("policyName")]
        public string? PolicyName { get; set; }
        /// <summary>Category for the accepted policy.</summary>
        [JsonProperty("policyType")]
        public string? PolicyType { get; set; }
        /// <summary>Date when the user signed or accepted the policy. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("signingDate")]
        public string? SigningDate { get; set; }
        /// <summary>Tags associated with the accepted policy.</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>Timestamp when this acceptance record was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
        /// <summary>AccelByte user ID of the user who accepted the policy.</summary>
        [JsonProperty("userId")]
        public string? UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum RetrieveAcceptedAgreementResponseCountryType
    {
        [EnumMember(Value = "COUNTRY")]
        COUNTRY,
        [EnumMember(Value = "COUNTRY_GROUP")]
        COUNTRYGROUP
    }

    /// <summary>Base policy details including its country-specific policies and type information.</summary>
    public class RetrieveBasePolicyResponse
    {
        /// <summary>List of OAuth client IDs this policy applies to.</summary>
        [JsonProperty("affectedClientIds")]
        public List<string>? AffectedClientIds { get; set; }
        /// <summary>The name used to identify this base policy.</summary>
        [JsonProperty("basePolicyName")]
        public string BasePolicyName { get; set; }
        /// <summary>Creation timestamp for the base policy. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        /// <summary>Human-readable description of the base policy.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Unique identifier for the base policy.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Active status of this policy, it will affect user's eligibility status check</summary>
        [JsonProperty("isHidden")]
        public bool? IsHidden { get; set; }
        /// <summary>Hide the policy from public(e.g. legal website), it will NOT affect user's eligibility status check</summary>
        [JsonProperty("isHiddenPublic")]
        public bool? IsHiddenPublic { get; set; }
        /// <summary>Namespace the base policy belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>List of country-specific policies under this base policy.</summary>
        [JsonProperty("policies")]
        public List<PolicyObject>? Policies { get; set; }
        /// <summary>Unique identifier for the policy type.</summary>
        [JsonProperty("policyTypeId")]
        public string? PolicyTypeId { get; set; }
        /// <summary>The name used to identify the policy type.</summary>
        [JsonProperty("policyTypeName")]
        public string? PolicyTypeName { get; set; }
        /// <summary>List of tags associated with the base policy.</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>Timestamp when the base policy was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
    }

    /// <summary>Publicly accessible localized policy version with content and attachment details.</summary>
    public class RetrieveLocalizedPolicyVersionPublicResponse
    {
        /// <summary>Checksum of the attached policy document for integrity verification.</summary>
        [JsonProperty("attachmentChecksum")]
        public string? AttachmentChecksum { get; set; }
        /// <summary>URL or path to the attached policy document.</summary>
        [JsonProperty("attachmentLocation")]
        public string? AttachmentLocation { get; set; }
        /// <summary>Version identifier for the policy document attachment.</summary>
        [JsonProperty("attachmentVersionIdentifier")]
        public string? AttachmentVersionIdentifier { get; set; }
        /// <summary>ID of the base policy this localized version belongs to.</summary>
        [JsonProperty("basePolicyId")]
        public string? BasePolicyId { get; set; }
        /// <summary>List of base URLs for content delivery.</summary>
        [JsonProperty("baseUrls")]
        public List<string>? BaseUrls { get; set; }
        /// <summary>MIME content type for the policy.</summary>
        [JsonProperty("contentType")]
        public string? ContentType { get; set; }
        /// <summary>Creation timestamp for this localized version. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        /// <summary>Human-readable description of the localized version.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Unique identifier for the localized policy version.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Whether to hide this localized version from public display.</summary>
        [JsonProperty("isHidden")]
        public bool? IsHidden { get; set; }
        /// <summary>Locale code identifying the language and region of this version (e.g. en-US, id-ID).</summary>
        [JsonProperty("localeCode")]
        public string LocaleCode { get; set; }
        /// <summary>Namespace the localized policy version belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        [JsonProperty("policy")]
        public PolicyObject Policy { get; set; }
        [JsonProperty("policyVersion")]
        public PolicyVersionObject PolicyVersion { get; set; }
        /// <summary>Tags associated with this localized version.</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>Timestamp when this localized version was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
    }

    /// <summary>Localized policy version details including content type and attachment information.</summary>
    public class RetrieveLocalizedPolicyVersionResponse
    {
        /// <summary>Checksum of the attached policy document for integrity verification.</summary>
        [JsonProperty("attachmentChecksum")]
        public string? AttachmentChecksum { get; set; }
        /// <summary>URL or path to the attached policy document.</summary>
        [JsonProperty("attachmentLocation")]
        public string? AttachmentLocation { get; set; }
        /// <summary>Version identifier for the policy document attachment.</summary>
        [JsonProperty("attachmentVersionIdentifier")]
        public string? AttachmentVersionIdentifier { get; set; }
        /// <summary>List of base URLs for content delivery.</summary>
        [JsonProperty("baseUrls")]
        public List<string>? BaseUrls { get; set; }
        /// <summary>MIME content type for the policy.</summary>
        [JsonProperty("contentType")]
        public string? ContentType { get; set; }
        /// <summary>Creation timestamp for this localized version. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        /// <summary>Human-readable description of the localized version.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Unique identifier for the localized policy version.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Locale code identifying the language and region of this version (e.g. en-US, id-ID).</summary>
        [JsonProperty("localeCode")]
        public string LocaleCode { get; set; }
        [JsonProperty("policy")]
        public PolicyObject? Policy { get; set; }
        [JsonProperty("policyVersion")]
        public PolicyVersionObject PolicyVersion { get; set; }
        /// <summary>Timestamp when this localized version was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
    }

    /// <summary>Country-specific policy derived from a base policy, with version and publication status.</summary>
    public class RetrievePoliciesFromBasePolicyResponse
    {
        /// <summary>The currently active version of this policy.</summary>
        [JsonProperty("activeVersion")]
        public string? ActiveVersion { get; set; }
        /// <summary>List of country codes included in this policy.</summary>
        [JsonProperty("countries")]
        public List<string>? Countries { get; set; }
        /// <summary>ISO 3166-1 alpha-2 country code this policy applies to.</summary>
        [JsonProperty("countryCode")]
        public string CountryCode { get; set; }
        /// <summary>Name of the country group, when the policy targets a country group.</summary>
        [JsonProperty("countryGroupName")]
        public string? CountryGroupName { get; set; }
        /// <summary>Whether the policy applies to an individual country or a country group. Valid values: COUNTRY, COUNTRY_GROUP.</summary>
        [JsonProperty("countryType")]
        public RetrievePoliciesFromBasePolicyResponseCountryType? CountryType { get; set; }
        /// <summary>Creation timestamp for the policy. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        /// <summary>Human-readable description of the policy.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Unique identifier for the policy.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Whether this policy is currently active.</summary>
        [JsonProperty("isActive")]
        public List<string>? IsActive { get; set; }
        /// <summary>Timestamp of the most recent version publication. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("lastPublished")]
        public string? LastPublished { get; set; }
        /// <summary>The name used to identify this policy.</summary>
        [JsonProperty("policyName")]
        public string PolicyName { get; set; }
        /// <summary>List of policy versions associated with this policy.</summary>
        [JsonProperty("policyVersions")]
        public List<PolicyVersionObject>? PolicyVersions { get; set; }
        /// <summary>Timestamp when the policy was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum RetrievePoliciesFromBasePolicyResponseCountryType
    {
        [EnumMember(Value = "COUNTRY")]
        COUNTRY,
        [EnumMember(Value = "COUNTRY_GROUP")]
        COUNTRYGROUP
    }

    /// <summary>Publicly accessible policy details including compliance settings and version information.</summary>
    public class RetrievePolicyPublicResponse
    {
        /// <summary>Unique identifier for the base policy from which this policy derives.</summary>
        [JsonProperty("basePolicyId")]
        public string BasePolicyId { get; set; }
        /// <summary>List of base URLs used for content delivery for this policy.</summary>
        [JsonProperty("baseUrls")]
        public List<string>? BaseUrls { get; set; }
        /// <summary>ISO 3166-1 alpha-2 country code this policy applies to.</summary>
        [JsonProperty("countryCode")]
        public string CountryCode { get; set; }
        /// <summary>Code identifying the country group this policy belongs to.</summary>
        [JsonProperty("countryGroupCode")]
        public string? CountryGroupCode { get; set; }
        /// <summary>Creation timestamp for the policy. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        /// <summary>Human-readable description of the policy.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Unique identifier for the policy.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Whether the user opts in to this policy by default.</summary>
        [JsonProperty("isDefaultOpted")]
        public bool IsDefaultOpted { get; set; }
        /// <summary>Whether this policy defaults to selected when many policies are available.</summary>
        [JsonProperty("isDefaultSelection")]
        public bool IsDefaultSelection { get; set; }
        /// <summary>Whether acceptance of this policy is mandatory.</summary>
        [JsonProperty("isMandatory")]
        public bool IsMandatory { get; set; }
        /// <summary>Namespace the policy belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>The name used to identify this policy.</summary>
        [JsonProperty("policyName")]
        public string PolicyName { get; set; }
        /// <summary>Type classification of the policy.</summary>
        [JsonProperty("policyType")]
        public string PolicyType { get; set; }
        /// <summary>List of policy versions associated with this policy.</summary>
        [JsonProperty("policyVersions")]
        public List<PolicyVersionWithLocalizedVersionObject>? PolicyVersions { get; set; }
        /// <summary>Human-readable unique identifier for the policy.</summary>
        [JsonProperty("readableId")]
        public string? ReadableId { get; set; }
        /// <summary>Whether users receive notifications on policy updates.</summary>
        [JsonProperty("shouldNotifyOnUpdate")]
        public bool ShouldNotifyOnUpdate { get; set; }
        /// <summary>Tags associated with this policy.</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>Timestamp when the policy was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
    }

    /// <summary>Policy details including country assignments, versions, and compliance settings.</summary>
    public class RetrievePolicyResponse
    {
        /// <summary>List of country codes included in this policy.</summary>
        [JsonProperty("countries")]
        public List<string>? Countries { get; set; }
        /// <summary>ISO 3166-1 alpha-2 country code this policy applies to.</summary>
        [JsonProperty("countryCode")]
        public string CountryCode { get; set; }
        /// <summary>Code identifying the country group this policy belongs to.</summary>
        [JsonProperty("countryGroupCode")]
        public string? CountryGroupCode { get; set; }
        /// <summary>Name of the country group, when the policy targets a country group.</summary>
        [JsonProperty("countryGroupName")]
        public string? CountryGroupName { get; set; }
        /// <summary>Whether the policy applies to an individual country or a country group. Valid values: COUNTRY, COUNTRY_GROUP.</summary>
        [JsonProperty("countryType")]
        public RetrievePolicyResponseCountryType? CountryType { get; set; }
        /// <summary>Creation timestamp for the policy. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Unique identifier for the policy.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Whether the user opts in to this policy by default.</summary>
        [JsonProperty("isDefaultOpted")]
        public bool IsDefaultOpted { get; set; }
        /// <summary>Whether this policy defaults to selected when many policies are available.</summary>
        [JsonProperty("isDefaultSelection")]
        public bool IsDefaultSelection { get; set; }
        /// <summary>Whether acceptance of this policy is mandatory.</summary>
        [JsonProperty("isMandatory")]
        public bool IsMandatory { get; set; }
        /// <summary>The name used to identify this policy.</summary>
        [JsonProperty("policyName")]
        public string PolicyName { get; set; }
        /// <summary>List of policy versions associated with this policy.</summary>
        [JsonProperty("policyVersions")]
        public List<PolicyVersionObject>? PolicyVersions { get; set; }
        /// <summary>Human-readable unique identifier for the policy.</summary>
        [JsonProperty("readableId")]
        public string? ReadableId { get; set; }
        /// <summary>Whether users receive notifications on policy updates.</summary>
        [JsonProperty("shouldNotifyOnUpdate")]
        public bool ShouldNotifyOnUpdate { get; set; }
        /// <summary>Timestamp when the policy was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum RetrievePolicyResponseCountryType
    {
        [EnumMember(Value = "COUNTRY")]
        COUNTRY,
        [EnumMember(Value = "COUNTRY_GROUP")]
        COUNTRYGROUP
    }

    /// <summary>Policy type configuration defining whether a supporting document is mandatory.</summary>
    public class RetrievePolicyTypeResponse
    {
        /// <summary>Creation timestamp for the policy type. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Unique identifier for the policy type.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Whether this policy type requires a supporting document.</summary>
        [JsonProperty("isNeedDocument")]
        public bool IsNeedDocument { get; set; }
        /// <summary>The name used to identify this policy type.</summary>
        [JsonProperty("policyTypeName")]
        public string PolicyTypeName { get; set; }
        /// <summary>Timestamp when the policy type was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
    }

    /// <summary>A specific version of a policy, including its publication status, localized content, and effect dates.</summary>
    public class RetrievePolicyVersionResponse
    {
        /// <summary>Unique identifier for the base policy this version belongs to.</summary>
        [JsonProperty("basePolicyId")]
        public string? BasePolicyId { get; set; }
        /// <summary>Creation timestamp for the policy version. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Human-readable version label displayed to users.</summary>
        [JsonProperty("displayVersion")]
        public string DisplayVersion { get; set; }
        /// <summary>Unique identifier for the policy version.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Whether this policy version is in the committed state and no longer accepts edits.</summary>
        [JsonProperty("isCommitted")]
        public bool IsCommitted { get; set; }
        /// <summary>Whether this policy version is currently in effect.</summary>
        [JsonProperty("isInEffect")]
        public bool IsInEffect { get; set; }
        /// <summary>List of localized versions of this policy version.</summary>
        [JsonProperty("localizedPolicyVersions")]
        public List<LocalizedPolicyVersionObject>? LocalizedPolicyVersions { get; set; }
        /// <summary>Unique identifier for the policy this version belongs to.</summary>
        [JsonProperty("policyId")]
        public string? PolicyId { get; set; }
        /// <summary>Publication date for this version. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("publishedDate")]
        public string? PublishedDate { get; set; }
        /// <summary>Publication status of this policy version.</summary>
        [JsonProperty("status")]
        public RetrievePolicyVersionResponseStatus? Status { get; set; }
        /// <summary>Timestamp when the policy version was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum RetrievePolicyVersionResponseStatus
    {
        [EnumMember(Value = "DRAFT")]
        DRAFT,
        [EnumMember(Value = "PUBLISHED")]
        PUBLISHED
    }

    /// <summary>Simplified publicly accessible policy details including compliance settings and version information.</summary>
    public class RetrieveSimplePolicyPublicResponse
    {
        /// <summary>Unique identifier for the base policy from which this policy derives.</summary>
        [JsonProperty("basePolicyId")]
        public string BasePolicyId { get; set; }
        /// <summary>ISO 3166-1 alpha-2 country code this policy applies to.</summary>
        [JsonProperty("countryCode")]
        public string CountryCode { get; set; }
        /// <summary>Code identifying the country group this policy belongs to.</summary>
        [JsonProperty("countryGroupCode")]
        public string? CountryGroupCode { get; set; }
        /// <summary>Creation timestamp for the policy. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Unique identifier for the policy.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Whether this policy defaults to selected when many policies are available.</summary>
        [JsonProperty("isDefaultSelection")]
        public bool IsDefaultSelection { get; set; }
        /// <summary>Whether acceptance of this policy is mandatory.</summary>
        [JsonProperty("isMandatory")]
        public bool IsMandatory { get; set; }
        /// <summary>Namespace the policy belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>The name used to identify this policy.</summary>
        [JsonProperty("policyName")]
        public string PolicyName { get; set; }
        /// <summary>Type classification of the policy.</summary>
        [JsonProperty("policyType")]
        public string PolicyType { get; set; }
        /// <summary>List of policy versions associated with this policy.</summary>
        [JsonProperty("policyVersions")]
        public List<SimplePolicyVersionWithLocalizedVersionObject>? PolicyVersions { get; set; }
        /// <summary>Tags associated with this policy.</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>Timestamp when the policy was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
    }

    /// <summary>A record of a user's acceptance of a specific policy, including user details and acceptance metadata.</summary>
    public class RetrieveUserAcceptedAgreementResponse
    {
        /// <summary>Creation timestamp for the acceptance record. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        /// <summary>Display name of the user who accepted the policy.</summary>
        [JsonProperty("displayName")]
        public string? DisplayName { get; set; }
        /// <summary>Email address of the user who accepted the policy.</summary>
        [JsonProperty("email")]
        public string? Email { get; set; }
        /// <summary>Unique identifier for the acceptance record.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Whether the user has accepted this policy.</summary>
        [JsonProperty("isAccepted")]
        public bool? IsAccepted { get; set; }
        [JsonProperty("localizedPolicyVersion")]
        public LocalizedPolicyVersionObject? LocalizedPolicyVersion { get; set; }
        /// <summary>Namespace the policy belongs to.</summary>
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        /// <summary>Name of the accepted policy.</summary>
        [JsonProperty("policyName")]
        public string? PolicyName { get; set; }
        /// <summary>Type classification of the accepted policy.</summary>
        [JsonProperty("policyType")]
        public string? PolicyType { get; set; }
        /// <summary>User ID of the user in the publisher namespace.</summary>
        [JsonProperty("publisherUserId")]
        public string? PublisherUserId { get; set; }
        /// <summary>Timestamp when the user accepted the policy. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("signingDate")]
        public string? SigningDate { get; set; }
        /// <summary>Timestamp when the acceptance record was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
        /// <summary>AccelByte user ID.</summary>
        [JsonProperty("userId")]
        public string? UserId { get; set; }
        /// <summary>Username of the user who accepted the policy.</summary>
        [JsonProperty("username")]
        public string? Username { get; set; }
    }

    /// <summary>Compliance status for a user checked indirectly via a third-party platform.</summary>
    public class RetrieveUserEligibilitiesIndirectResponse
    {
        /// <summary>Whether the user has complied with all required policies.</summary>
        [JsonProperty("isComply")]
        public bool IsComply { get; set; }
    }

    /// <summary>User eligibility status for a policy, including acceptance state and available policy versions.</summary>
    public class RetrieveUserEligibilitiesResponse
    {
        /// <summary>List of base URLs used for content delivery for this policy.</summary>
        [JsonProperty("baseUrls")]
        public List<string>? BaseUrls { get; set; }
        /// <summary>ISO 3166-1 alpha-2 country code this policy applies to.</summary>
        [JsonProperty("countryCode")]
        public string CountryCode { get; set; }
        /// <summary>Code identifying the country group this policy belongs to.</summary>
        [JsonProperty("countryGroupCode")]
        public string? CountryGroupCode { get; set; }
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Whether the user has accepted this policy.</summary>
        [JsonProperty("isAccepted")]
        public bool IsAccepted { get; set; }
        /// <summary>Hide the policy from public(e.g. legal website), it will NOT affect user's eligibility status check</summary>
        [JsonProperty("isHiddenPublic")]
        public bool? IsHiddenPublic { get; set; }
        /// <summary>Whether acceptance of this policy is mandatory.</summary>
        [JsonProperty("isMandatory")]
        public bool IsMandatory { get; set; }
        /// <summary>Namespace the policy belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Unique identifier for the policy.</summary>
        [JsonProperty("policyId")]
        public string PolicyId { get; set; }
        /// <summary>The name used to identify this policy.</summary>
        [JsonProperty("policyName")]
        public string PolicyName { get; set; }
        /// <summary>Type classification of the policy.</summary>
        [JsonProperty("policyType")]
        public string PolicyType { get; set; }
        /// <summary>List of policy versions associated with this policy.</summary>
        [JsonProperty("policyVersions")]
        public List<PolicyVersionWithLocalizedVersionObject>? PolicyVersions { get; set; }
        /// <summary>Human-readable unique identifier for the policy.</summary>
        [JsonProperty("readableId")]
        public string? ReadableId { get; set; }
    }

    /// <summary>Simplified localized version of a policy, scoped to a specific locale.</summary>
    public class SimpleLocalizedPolicyVersionObject
    {
        /// <summary>Creation timestamp for the localized policy version. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Unique identifier for the localized policy version.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Whether this localized version is the default selection for its locale.</summary>
        [JsonProperty("isDefaultSelection")]
        public bool IsDefaultSelection { get; set; }
        /// <summary>IETF BCP 47 locale code for this version.</summary>
        [JsonProperty("localeCode")]
        public string LocaleCode { get; set; }
        /// <summary>Publication date for this localized version. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("publishedDate")]
        public string? PublishedDate { get; set; }
        /// <summary>Publication status of this localized policy version.</summary>
        [JsonProperty("status")]
        public SimpleLocalizedPolicyVersionObjectStatus? Status { get; set; }
        /// <summary>Timestamp when the localized policy version was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum SimpleLocalizedPolicyVersionObjectStatus
    {
        [EnumMember(Value = "DRAFT")]
        DRAFT,
        [EnumMember(Value = "PUBLISHED")]
        PUBLISHED
    }

    /// <summary>Simplified policy version with its associated localized versions.</summary>
    public class SimplePolicyVersionWithLocalizedVersionObject
    {
        /// <summary>Creation timestamp for the policy version. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Unique identifier for the policy version.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>List of localized versions of this policy version.</summary>
        [JsonProperty("localizedPolicyVersions")]
        public List<SimpleLocalizedPolicyVersionObject>? LocalizedPolicyVersions { get; set; }
        /// <summary>Publication date for this version. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("publishedDate")]
        public string? PublishedDate { get; set; }
        /// <summary>Publication status of this policy version.</summary>
        [JsonProperty("status")]
        public SimplePolicyVersionWithLocalizedVersionObjectStatus? Status { get; set; }
        /// <summary>Timestamp when the policy version was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum SimplePolicyVersionWithLocalizedVersionObjectStatus
    {
        [EnumMember(Value = "DRAFT")]
        DRAFT,
        [EnumMember(Value = "PUBLISHED")]
        PUBLISHED
    }

    /// <summary>Fields to update on a base policy, including its name, affected countries, and visibility settings.</summary>
    public class UpdateBasePolicyRequest
    {
        /// <summary>List of OAuth client IDs affected by this policy.</summary>
        [JsonProperty("affectedClientIds")]
        public List<string>? AffectedClientIds { get; set; }
        /// <summary>List of country codes this policy applies to.</summary>
        [JsonProperty("affectedCountries")]
        public List<string>? AffectedCountries { get; set; }
        /// <summary>Updated name for the base policy.</summary>
        [JsonProperty("basePolicyName")]
        public string? BasePolicyName { get; set; }
        /// <summary>Updated name of the country group for this policy.</summary>
        [JsonProperty("countryGroupName")]
        public string? CountryGroupName { get; set; }
        /// <summary>Country type, only accept COUNTRY or COUNTRY_GROUP</summary>
        [JsonProperty("countryType")]
        public UpdateBasePolicyRequestCountryType? CountryType { get; set; }
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Active status of this policy, it will affect user's eligibility status check</summary>
        [JsonProperty("isHidden")]
        public bool? IsHidden { get; set; }
        /// <summary>Hide the policy from public(e.g. legal website), it will NOT affect user's eligibility status check</summary>
        [JsonProperty("isHiddenPublic")]
        public bool? IsHiddenPublic { get; set; }
        /// <summary>Updated tags for the base policy.</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum UpdateBasePolicyRequestCountryType
    {
        [EnumMember(Value = "COUNTRY")]
        COUNTRY,
        [EnumMember(Value = "COUNTRY_GROUP")]
        COUNTRYGROUP
    }

    /// <summary>Updated base policy details, including affected countries and policy type information.</summary>
    public class UpdateBasePolicyResponse
    {
        /// <summary>List of OAuth client IDs affected by this policy.</summary>
        [JsonProperty("affectedClientIds")]
        public List<string>? AffectedClientIds { get; set; }
        /// <summary>List of country codes this policy applies to.</summary>
        [JsonProperty("affectedCountries")]
        public List<string>? AffectedCountries { get; set; }
        /// <summary>Creation timestamp for the base policy. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Global name of the base policy.</summary>
        [JsonProperty("globalPolicyName")]
        public string? GlobalPolicyName { get; set; }
        /// <summary>Unique identifier for the base policy.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Active status of this policy, it will affect user's eligibility status check</summary>
        [JsonProperty("isHidden")]
        public bool? IsHidden { get; set; }
        /// <summary>Hide the policy from public(e.g. legal website), it will NOT affect user's eligibility status check</summary>
        [JsonProperty("isHiddenPublic")]
        public bool? IsHiddenPublic { get; set; }
        /// <summary>Namespace the base policy belongs to.</summary>
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        /// <summary>Unique identifier for the associated country-specific policy.</summary>
        [JsonProperty("policyId")]
        public string? PolicyId { get; set; }
        /// <summary>Tags associated with this base policy.</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>Unique identifier for the policy type.</summary>
        [JsonProperty("typeId")]
        public string? TypeId { get; set; }
        /// <summary>Timestamp when the base policy was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
    }

    /// <summary>Fields to update on a localized policy version, including its content and attachment details.</summary>
    public class UpdateLocalizedPolicyVersionRequest
    {
        /// <summary>Checksum of the policy attachment for integrity verification.</summary>
        [JsonProperty("attachmentChecksum")]
        public string? AttachmentChecksum { get; set; }
        /// <summary>Storage location URL of the policy attachment.</summary>
        [JsonProperty("attachmentLocation")]
        public string? AttachmentLocation { get; set; }
        /// <summary>Version identifier for the attachment, used to track specific attachment revisions.</summary>
        [JsonProperty("attachmentVersionIdentifier")]
        public string? AttachmentVersionIdentifier { get; set; }
        /// <summary>MIME content type for the policy.</summary>
        [JsonProperty("contentType")]
        public string? ContentType { get; set; }
        [JsonProperty("description")]
        public string? Description { get; set; }
    }

    /// <summary>Updated localized policy version details, including content type, attachment information, and locale.</summary>
    public class UpdateLocalizedPolicyVersionResponse
    {
        /// <summary>Checksum of the policy attachment for integrity verification.</summary>
        [JsonProperty("attachmentChecksum")]
        public string? AttachmentChecksum { get; set; }
        /// <summary>Storage location URL of the policy attachment.</summary>
        [JsonProperty("attachmentLocation")]
        public string? AttachmentLocation { get; set; }
        /// <summary>Version identifier for the attachment, used to track specific attachment revisions.</summary>
        [JsonProperty("attachmentVersionIdentifier")]
        public string? AttachmentVersionIdentifier { get; set; }
        /// <summary>MIME content type for the policy.</summary>
        [JsonProperty("contentType")]
        public string? ContentType { get; set; }
        /// <summary>Creation timestamp for the localized policy version. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Unique identifier for the localized policy version.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>IETF BCP 47 locale code for this version.</summary>
        [JsonProperty("localeCode")]
        public string? LocaleCode { get; set; }
        /// <summary>Timestamp when the localized policy version was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
    }

    /// <summary>Fields to update on a country-specific policy, including name, compliance settings, and country assignments.</summary>
    public class UpdatePolicyRequest
    {
        /// <summary>List of country codes this policy applies to.</summary>
        [JsonProperty("countries")]
        public List<string>? Countries { get; set; }
        /// <summary>Updated name of the country group for this policy.</summary>
        [JsonProperty("countryGroupName")]
        public string? CountryGroupName { get; set; }
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Whether the user opts in to this policy by default.</summary>
        [JsonProperty("isDefaultOpted")]
        public bool IsDefaultOpted { get; set; }
        /// <summary>Whether acceptance of this policy is mandatory.</summary>
        [JsonProperty("isMandatory")]
        public bool IsMandatory { get; set; }
        /// <summary>Updated name of the policy.</summary>
        [JsonProperty("policyName")]
        public string PolicyName { get; set; }
        /// <summary>Updated human-readable unique identifier for the policy.</summary>
        [JsonProperty("readableId")]
        public string? ReadableId { get; set; }
        /// <summary>Whether users receive notifications on policy updates.</summary>
        [JsonProperty("shouldNotifyOnUpdate")]
        public bool ShouldNotifyOnUpdate { get; set; }
    }

    /// <summary>Fields to update on a policy version, including its description, display label, and commit status.</summary>
    public class UpdatePolicyVersionRequest
    {
        [JsonProperty("description")]
        public string Description { get; set; }
        /// <summary>Updated human-readable version label displayed to users.</summary>
        [JsonProperty("displayVersion")]
        public string DisplayVersion { get; set; }
        /// <summary>Whether to commit this policy version and prevent further edits.</summary>
        [JsonProperty("isCommitted")]
        public bool IsCommitted { get; set; }
    }

    /// <summary>Updated policy version details including its commit and publication status.</summary>
    public class UpdatePolicyVersionResponse
    {
        /// <summary>Unique identifier for the base policy this version belongs to.</summary>
        [JsonProperty("basePolicyId")]
        public string? BasePolicyId { get; set; }
        /// <summary>Creation timestamp for the policy version. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Human-readable version label displayed to users.</summary>
        [JsonProperty("displayVersion")]
        public string? DisplayVersion { get; set; }
        /// <summary>Unique identifier for the policy version.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Whether this policy version is in the committed state and no longer accepts edits.</summary>
        [JsonProperty("isCommitted")]
        public bool? IsCommitted { get; set; }
        /// <summary>Publication date for this version. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("publishedDate")]
        public string? PublishedDate { get; set; }
        /// <summary>Publication status of this policy version.</summary>
        [JsonProperty("status")]
        public UpdatePolicyVersionResponseStatus? Status { get; set; }
        /// <summary>Timestamp when the policy version was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum UpdatePolicyVersionResponseStatus
    {
        [EnumMember(Value = "DRAFT")]
        DRAFT,
        [EnumMember(Value = "PUBLISHED")]
        PUBLISHED
    }

    /// <summary>Result of uploading a policy attachment, including the upload URL and storage location.</summary>
    public class UploadLocalizedPolicyVersionAttachmentResponse
    {
        /// <summary>Checksum of the uploaded attachment for integrity verification.</summary>
        [JsonProperty("attachmentChecksum")]
        public string? AttachmentChecksum { get; set; }
        /// <summary>Storage location URL of the uploaded attachment.</summary>
        [JsonProperty("attachmentLocation")]
        public string? AttachmentLocation { get; set; }
        /// <summary>Pre-signed URL to upload the attachment directly to storage.</summary>
        [JsonProperty("attachmentUploadUrl")]
        public string? AttachmentUploadUrl { get; set; }
    }

    /// <summary>Request to start a policy version attachment upload, specifying the content type and checksum.</summary>
    public class UploadPolicyVersionAttachmentRequest
    {
        /// <summary>Base64-encoded MD5 checksum of the attachment content for integrity verification.</summary>
        [JsonProperty("contentMD5")]
        public string? ContentMD5 { get; set; }
        /// <summary>MIME content type for the attachment.</summary>
        [JsonProperty("contentType")]
        public string? ContentType { get; set; }
    }

    /// <summary>A DTO object for user agreements response</summary>
    public class UserAgreementsResponse
    {
        /// <summary>Agreement records</summary>
        [JsonProperty("agreements")]
        public List<RetrieveAcceptedAgreementResponse>? Agreements { get; set; }
        /// <summary>AccelByte user ID.</summary>
        [JsonProperty("userId")]
        public string? UserId { get; set; }
    }

    /// <summary>A DTO object for retrieving agreements of multi users</summary>
    public class UsersAgreementsRequest
    {
        /// <summary>If true, the result will only include the status of current published policies, default: false</summary>
        [JsonProperty("currentPublishedOnly")]
        public bool? CurrentPublishedOnly { get; set; }
        /// <summary>User ids, min size: 1, max size: 100</summary>
        [JsonProperty("userIds")]
        public List<string> UserIds { get; set; }
    }

    /// <summary>Error response returned when request validation fails, including field-level validation errors.</summary>
    public class ValidationErrorEntity
    {
        /// <summary>Numeric error code</summary>
        [JsonProperty("errorCode")]
        public int ErrorCode { get; set; }
        /// <summary>Human-readable description of the validation error.</summary>
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
        /// <summary>List of field-level validation errors with details about which fields failed and why.</summary>
        [JsonProperty("errors")]
        public List<FieldValidationError>? Errors { get; set; }
    }

}