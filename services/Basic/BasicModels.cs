// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace AccelByte.SDK.Services.Basic.Models
{
    /// <summary>Request to add a new country group.</summary>
    public class AddCountryGroupRequest
    {
        /// <summary>List of countries to include in the group.</summary>
        [JsonProperty("countries")]
        public List<CountryObject>? Countries { get; set; }
        /// <summary>Unique code identifying the country group.</summary>
        [JsonProperty("countryGroupCode")]
        public string? CountryGroupCode { get; set; }
        /// <summary>Display name of the country group.</summary>
        [JsonProperty("countryGroupName")]
        public string? CountryGroupName { get; set; }
    }

    /// <summary>Newly created country group.</summary>
    public class AddCountryGroupResponse
    {
        /// <summary>List of countries in the group.</summary>
        [JsonProperty("countries")]
        public List<CountryObject>? Countries { get; set; }
        /// <summary>Unique code identifying the country group.</summary>
        [JsonProperty("countryGroupCode")]
        public string? CountryGroupCode { get; set; }
        /// <summary>Display name of the country group.</summary>
        [JsonProperty("countryGroupName")]
        public string? CountryGroupName { get; set; }
    }

    /// <summary>Configuration entry for creation, with a key-value pair.</summary>
    public class ConfigCreate
    {
        /// <summary>Key, only accept alphabet and numeric</summary>
        [JsonProperty("key")]
        public string Key { get; set; }
        /// <summary>Configuration value to assign to the key.</summary>
        [JsonProperty("value")]
        public string Value { get; set; }
    }

    /// <summary>Configuration entry details, including the key, value, namespace, and timestamps.</summary>
    public class ConfigInfo
    {
        /// <summary>Creation timestamp for the configuration entry. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        /// <summary>Configuration key. Only alphanumeric characters allowed.</summary>
        [JsonProperty("key")]
        public string? Key { get; set; }
        /// <summary>Namespace the configuration belongs to.</summary>
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        /// <summary>Timestamp when the configuration entry was last updated. Format: ISO 8601.</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
        /// <summary>Configuration value assigned to the key.</summary>
        [JsonProperty("value")]
        public string? Value { get; set; }
    }

    /// <summary>Configuration update with a new value.</summary>
    public class ConfigUpdate
    {
        /// <summary>New configuration value to assign to the key.</summary>
        [JsonProperty("value")]
        public string Value { get; set; }
    }

    /// <summary>Country group with a code, name, and list of member countries.</summary>
    public class CountryGroupObject
    {
        /// <summary>List of countries in the group.</summary>
        [JsonProperty("countries")]
        public List<CountryObject>? Countries { get; set; }
        /// <summary>Unique code identifying the country group.</summary>
        [JsonProperty("countryGroupCode")]
        public string? CountryGroupCode { get; set; }
        /// <summary>Display name of the country group.</summary>
        [JsonProperty("countryGroupName")]
        public string? CountryGroupName { get; set; }
    }

    /// <summary>Country entry with an ISO 3166-1 alpha-2 code and display name.</summary>
    public class CountryObject
    {
        /// <summary>ISO 3166-1 alpha-2 country code.</summary>
        [JsonProperty("code")]
        public string? Code { get; set; }
        /// <summary>Full display name of the country.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }
    }

    /// <summary>Error response with an error code, message, and optional template variables.</summary>
    public class ErrorEntity
    {
        /// <summary>Internal server error stack trace in configured environment</summary>
        [JsonProperty("devStackTrace")]
        public string? DevStackTrace { get; set; }
        /// <summary>Numeric error code</summary>
        [JsonProperty("errorCode")]
        public int ErrorCode { get; set; }
        /// <summary>Human-readable error description.</summary>
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
        /// <summary>Template variables substituted into the error message.</summary>
        [JsonProperty("messageVariables")]
        public Dictionary<string, string>? MessageVariables { get; set; }
        [JsonProperty("requiredPermission")]
        public Permission? RequiredPermission { get; set; }
    }

    /// <summary>Validation error for a specific field, including the field name, rejected value, and error details.</summary>
    public class FieldValidationError
    {
        /// <summary>Error code identifying the validation rule that failed.</summary>
        [JsonProperty("errorCode")]
        public string? ErrorCode { get; set; }
        /// <summary>Name of the field that failed validation.</summary>
        [JsonProperty("errorField")]
        public string? ErrorField { get; set; }
        /// <summary>Human-readable description of the validation error.</summary>
        [JsonProperty("errorMessage")]
        public string? ErrorMessage { get; set; }
        /// <summary>The value that caused the validation failure.</summary>
        [JsonProperty("errorValue")]
        public string? ErrorValue { get; set; }
        /// <summary>Template variables substituted into the error message.</summary>
        [JsonProperty("messageVariables")]
        public Dictionary<string, string>? MessageVariables { get; set; }
    }

    /// <summary>Pre-signed upload URL with content type and HTTP method for uploading a file.</summary>
    public class FileUploadUrlInfo
    {
        /// <summary>URL for accessing file</summary>
        [JsonProperty("accessUrl")]
        public string? AccessUrl { get; set; }
        /// <summary>File content-type</summary>
        [JsonProperty("contentType")]
        public string? ContentType { get; set; }
        /// <summary>HTTP method for uploading file</summary>
        [JsonProperty("method")]
        public string? Method { get; set; }
        /// <summary>URL for uploading file (S3 presigned URL)</summary>
        [JsonProperty("url")]
        public string? Url { get; set; }
    }

    /// <summary>Contextual metadata for a namespace, including its associated publisher and studio namespaces.</summary>
    public class NamespaceContext
    {
        /// <summary>Target namespace which need to get its context</summary>
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        /// <summary>Publisher namespace associated with this namespace.</summary>
        [JsonProperty("publisherNamespace")]
        public string? PublisherNamespace { get; set; }
        /// <summary>Studio namespace, it will be empty when input namespace is publisher namespace</summary>
        [JsonProperty("studioNamespace")]
        public string? StudioNamespace { get; set; }
        /// <summary>Input namespace type</summary>
        [JsonProperty("type")]
        public NamespaceContextType? Type { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum NamespaceContextType
    {
        [EnumMember(Value = "Game")]
        Game,
        [EnumMember(Value = "Publisher")]
        Publisher,
        [EnumMember(Value = "Studio")]
        Studio
    }

    /// <summary>Namespace creation details, including the namespace identifier and display name.</summary>
    public class NamespaceCreate
    {
        /// <summary>User-facing name displayed in the console and documentation.</summary>
        [JsonProperty("displayName")]
        public string DisplayName { get; set; }
        /// <summary>flag to indicate whether the namespace is for testing purposes. In multi-tenant mode, only applicable for studio namespaces</summary>
        [JsonProperty("isTesting")]
        public bool? IsTesting { get; set; }
        /// <summary>Namespace identifier. Only alphanumeric characters allowed. Converted to lowercase on creation.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
    }

    /// <summary>Namespace details including display name, status, timestamps, and multi-tenant context.</summary>
    public class NamespaceInfo
    {
        /// <summary>ClientId is only present on multi tenant mode with namespace is not publisher namespace</summary>
        [JsonProperty("clientId")]
        public string? ClientId { get; set; }
        /// <summary>Creation timestamp for the namespace. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        /// <summary>Namespace display name</summary>
        [JsonProperty("displayName")]
        public string DisplayName { get; set; }
        /// <summary>isTesting flag to indicate whether the namespace is for testing purposes. In multi-tenant mode, only applicable for studio namespaces</summary>
        [JsonProperty("isTesting")]
        public bool? IsTesting { get; set; }
        /// <summary>Namespace identifier.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>ParentNamespace is only present in multi tenant mode</summary>
        [JsonProperty("parentNamespace")]
        public string? ParentNamespace { get; set; }
        /// <summary>Current status of the namespace. Valid values: `ACTIVE`, `INACTIVE`, `DELETED`.</summary>
        [JsonProperty("status")]
        public NamespaceInfoStatus? Status { get; set; }
        /// <summary>Timestamp when the namespace was last updated. Format: ISO 8601.</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum NamespaceInfoStatus
    {
        [EnumMember(Value = "ACTIVE")]
        ACTIVE,
        [EnumMember(Value = "DELETED")]
        DELETED,
        [EnumMember(Value = "INACTIVE")]
        INACTIVE
    }

    /// <summary>Publisher namespace association info for a namespace.</summary>
    public class NamespacePublisherInfo
    {
        /// <summary>Inform whether the specified namespace is publisher namespace or not</summary>
        [JsonProperty("publisher")]
        public bool? Publisher { get; set; }
        /// <summary>Name of publisher namespace</summary>
        [JsonProperty("publisherNamespace")]
        public string? PublisherNamespace { get; set; }
    }

    /// <summary>Minimal namespace information containing only the display name.</summary>
    public class NamespaceSimpleInfo
    {
        /// <summary>Namespace display name</summary>
        [JsonProperty("displayName")]
        public string DisplayName { get; set; }
    }

    /// <summary>A DTO object for updating namespace status API call.</summary>
    public class NamespaceStatusUpdate
    {
        /// <summary>Namespace status</summary>
        [JsonProperty("status")]
        public NamespaceStatusUpdateStatus Status { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum NamespaceStatusUpdateStatus
    {
        [EnumMember(Value = "ACTIVE")]
        ACTIVE,
        [EnumMember(Value = "INACTIVE")]
        INACTIVE
    }

    /// <summary>A DTO object for updating namespace testing flag API call.</summary>
    public class NamespaceTestingFlagUpdate
    {
        /// <summary>testing flag to indicate whether the namespace is for testing purposes</summary>
        [JsonProperty("isTesting")]
        public bool IsTesting { get; set; }
    }

    /// <summary>Namespace update with a new display name.</summary>
    public class NamespaceUpdate
    {
        /// <summary>New user-facing name for the namespace.</summary>
        [JsonProperty("displayName")]
        public string DisplayName { get; set; }
    }

    /// <summary>Permission entry with a resource identifier and the allowed action bitmask.</summary>
    public class Permission
    {
        /// <summary>Bitmask of allowed actions (1=CREATE, 2=READ, 4=UPDATE, 8=DELETE).</summary>
        [JsonProperty("action")]
        public int? Action { get; set; }
        /// <summary>Resource identifier string for the permission.</summary>
        [JsonProperty("resource")]
        public string? Resource { get; set; }
    }

    /// <summary>Country group details returned from a retrieval operation.</summary>
    public class RetrieveCountryGroupResponse
    {
        /// <summary>List of countries in the group.</summary>
        [JsonProperty("countries")]
        public List<CountryObject>? Countries { get; set; }
        /// <summary>Unique code identifying the country group.</summary>
        [JsonProperty("countryGroupCode")]
        public string? CountryGroupCode { get; set; }
        /// <summary>Display name of the country group.</summary>
        [JsonProperty("countryGroupName")]
        public string? CountryGroupName { get; set; }
    }

    /// <summary>Server time response.</summary>
    public class RetrieveTimeResponse
    {
        /// <summary>Current server time. Format: ISO 8601.</summary>
        [JsonProperty("currentTime")]
        public string? CurrentTime { get; set; }
    }

    /// <summary>Request to update an existing country group's name or member countries.</summary>
    public class UpdateCountryGroupRequest
    {
        /// <summary>Updated list of member countries. Omit or pass an empty array to leave unchanged.</summary>
        [JsonProperty("countries")]
        public List<CountryObject>? Countries { get; set; }
        /// <summary>New display name for the country group. Omit or pass a blank value to leave unchanged.</summary>
        [JsonProperty("countryGroupName")]
        public string? CountryGroupName { get; set; }
    }

    /// <summary>A DTO object for updating user profile API call.</summary>
    public class UserProfileAdmin
    {
        /// <summary>URL of the user's large avatar image. Must be a valid OWASP-compliant URL.</summary>
        [JsonProperty("avatarLargeUrl")]
        public string? AvatarLargeUrl { get; set; }
        /// <summary>URL of the user's small avatar image. Must be a valid OWASP-compliant URL.</summary>
        [JsonProperty("avatarSmallUrl")]
        public string? AvatarSmallUrl { get; set; }
        /// <summary>URL of the user's avatar image. Must be a valid OWASP-compliant URL.</summary>
        [JsonProperty("avatarUrl")]
        public string? AvatarUrl { get; set; }
        /// <summary>Freeform custom attributes for the user profile as a JSON object.</summary>
        [JsonProperty("customAttributes")]
        public Dictionary<string, object>? CustomAttributes { get; set; }
        /// <summary>Date of birth, allowed format: yyyy-MM-dd, valid date range from 1905-01-01 until present</summary>
        [JsonProperty("dateOfBirth")]
        public string? DateOfBirth { get; set; }
        /// <summary>Deprecated</summary>
        [JsonProperty("firstName")]
        public string? FirstName { get; set; }
        /// <summary>Preferred language in BCP 47 format, e.g. `en` or `en-US`. Supports RFC 5646 and IETF language tags.</summary>
        [JsonProperty("language")]
        public string? Language { get; set; }
        /// <summary>Deprecated</summary>
        [JsonProperty("lastName")]
        public string? LastName { get; set; }
        /// <summary>Private custom attributes visible only to the user and admins, as a JSON object.</summary>
        [JsonProperty("privateCustomAttributes")]
        public Dictionary<string, object>? PrivateCustomAttributes { get; set; }
        /// <summary>Profile status. Valid values: `ACTIVE`, `INACTIVE`.</summary>
        [JsonProperty("status")]
        public UserProfileAdminStatus? Status { get; set; }
        /// <summary>Time zone, allowed IANA time zone, e.g.Asia/Shanghai</summary>
        [JsonProperty("timeZone")]
        public string? TimeZone { get; set; }
        /// <summary>User's postal zip code.</summary>
        [JsonProperty("zipCode")]
        public string? ZipCode { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum UserProfileAdminStatus
    {
        [EnumMember(Value = "ACTIVE")]
        ACTIVE,
        [EnumMember(Value = "INACTIVE")]
        INACTIVE
    }

    /// <summary>Bulk request containing a list of user IDs for profile retrieval.</summary>
    public class UserProfileBulkRequest
    {
        /// <summary>User IDs, list of User ID with limit max to 100 User ID</summary>
        [JsonProperty("userIds")]
        public List<string>? UserIds { get; set; }
    }

    /// <summary>A DTO object for creating user profile API call.</summary>
    public class UserProfileCreate
    {
        /// <summary>URL of the user's large avatar image. Must be a valid OWASP-compliant URL.</summary>
        [JsonProperty("avatarLargeUrl")]
        public string? AvatarLargeUrl { get; set; }
        /// <summary>URL of the user's small avatar image. Must be a valid OWASP-compliant URL.</summary>
        [JsonProperty("avatarSmallUrl")]
        public string? AvatarSmallUrl { get; set; }
        /// <summary>URL of the user's avatar image. Must be a valid OWASP-compliant URL.</summary>
        [JsonProperty("avatarUrl")]
        public string? AvatarUrl { get; set; }
        /// <summary>Freeform custom attributes for the user profile as a JSON object.</summary>
        [JsonProperty("customAttributes")]
        public Dictionary<string, object>? CustomAttributes { get; set; }
        /// <summary>Date of birth, allowed format: yyyy-MM-dd, valid date range from 1905-01-01 until present</summary>
        [JsonProperty("dateOfBirth")]
        public string? DateOfBirth { get; set; }
        /// <summary>Deprecated</summary>
        [JsonProperty("firstName")]
        public string? FirstName { get; set; }
        /// <summary>Preferred language in BCP 47 format, e.g. `en` or `en-US`. Supports RFC 5646 and IETF language tags.</summary>
        [JsonProperty("language")]
        public string? Language { get; set; }
        /// <summary>Deprecated</summary>
        [JsonProperty("lastName")]
        public string? LastName { get; set; }
        /// <summary>Time zone, allowed IANA time zone, e.g.Asia/Shanghai</summary>
        [JsonProperty("timeZone")]
        public string? TimeZone { get; set; }
    }

    /// <summary>User profile information including avatar URLs, personal details, custom attributes, and status.</summary>
    public class UserProfileInfo
    {
        /// <summary>URL of the user's large avatar image.</summary>
        [JsonProperty("avatarLargeUrl")]
        public string? AvatarLargeUrl { get; set; }
        /// <summary>URL of the user's small avatar image.</summary>
        [JsonProperty("avatarSmallUrl")]
        public string? AvatarSmallUrl { get; set; }
        /// <summary>URL of the user's avatar image.</summary>
        [JsonProperty("avatarUrl")]
        public string? AvatarUrl { get; set; }
        /// <summary>Freeform custom attributes for the user profile as a JSON object.</summary>
        [JsonProperty("customAttributes")]
        public Dictionary<string, object>? CustomAttributes { get; set; }
        /// <summary>User's date of birth in `YYYY-MM-DD` format.</summary>
        [JsonProperty("dateOfBirth")]
        public string? DateOfBirth { get; set; }
        /// <summary>Deprecated</summary>
        [JsonProperty("firstName")]
        public string? FirstName { get; set; }
        /// <summary>User's preferred language in BCP 47 format, e.g. `en` or `en-US`.</summary>
        [JsonProperty("language")]
        public string? Language { get; set; }
        /// <summary>Deprecated</summary>
        [JsonProperty("lastName")]
        public string? LastName { get; set; }
        /// <summary>Namespace the user profile belongs to.</summary>
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        /// <summary>Publicly shareable identifier for the user profile.</summary>
        [JsonProperty("publicId")]
        public string? PublicId { get; set; }
        /// <summary>Profile status. Valid values: `ACTIVE`, `INACTIVE`.</summary>
        [JsonProperty("status")]
        public UserProfileInfoStatus? Status { get; set; }
        /// <summary>User's preferred time zone in IANA format, e.g. `Asia/Shanghai`.</summary>
        [JsonProperty("timeZone")]
        public string? TimeZone { get; set; }
        /// <summary>AccelByte user ID.</summary>
        [JsonProperty("userId")]
        public string? UserId { get; set; }
        /// <summary>User's postal zip code.</summary>
        [JsonProperty("zipCode")]
        public string? ZipCode { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum UserProfileInfoStatus
    {
        [EnumMember(Value = "ACTIVE")]
        ACTIVE,
        [EnumMember(Value = "INACTIVE")]
        INACTIVE
    }

    /// <summary>A DTO object for creating user profile API call.</summary>
    public class UserProfilePrivateCreate
    {
        /// <summary>Must conform to the OWASP URL format.</summary>
        [JsonProperty("avatarLargeUrl")]
        public string? AvatarLargeUrl { get; set; }
        /// <summary>Must conform to the OWASP URL format.</summary>
        [JsonProperty("avatarSmallUrl")]
        public string? AvatarSmallUrl { get; set; }
        /// <summary>Must conform to the OWASP URL format.</summary>
        [JsonProperty("avatarUrl")]
        public string? AvatarUrl { get; set; }
        /// <summary>Custom attributes for the user profile, stored as key-value pairs.</summary>
        [JsonProperty("customAttributes")]
        public Dictionary<string, object>? CustomAttributes { get; set; }
        /// <summary>Date of birth, allowed format: yyyy-MM-dd, valid date range from 1905-01-01 until present</summary>
        [JsonProperty("dateOfBirth")]
        public string? DateOfBirth { get; set; }
        /// <summary>Deprecated</summary>
        [JsonProperty("firstName")]
        public string? FirstName { get; set; }
        /// <summary>Language value from language tag. Allowed format: en, en-US. Must conform to RFC 5646 and IETF language tag conventions.</summary>
        [JsonProperty("language")]
        public string? Language { get; set; }
        /// <summary>Deprecated</summary>
        [JsonProperty("lastName")]
        public string? LastName { get; set; }
        /// <summary>Private custom attributes visible only to the user, stored as key-value pairs.</summary>
        [JsonProperty("privateCustomAttributes")]
        public Dictionary<string, object>? PrivateCustomAttributes { get; set; }
        /// <summary>Time zone, allowed IANA time zone, e.g.Asia/Shanghai</summary>
        [JsonProperty("timeZone")]
        public string? TimeZone { get; set; }
    }

    /// <summary>Private user profile data including personal details, custom attributes, and account status.</summary>
    public class UserProfilePrivateInfo
    {
        /// <summary>URL of the user's large avatar image. Must conform to the OWASP URL format.</summary>
        [JsonProperty("avatarLargeUrl")]
        public string? AvatarLargeUrl { get; set; }
        /// <summary>URL of the user's small avatar image. Must conform to the OWASP URL format.</summary>
        [JsonProperty("avatarSmallUrl")]
        public string? AvatarSmallUrl { get; set; }
        /// <summary>URL of the user's avatar image. Must conform to the OWASP URL format.</summary>
        [JsonProperty("avatarUrl")]
        public string? AvatarUrl { get; set; }
        /// <summary>Custom attributes for the user profile, stored as key-value pairs.</summary>
        [JsonProperty("customAttributes")]
        public Dictionary<string, object>? CustomAttributes { get; set; }
        /// <summary>User's date of birth. Format: yyyy-MM-dd. Valid range: 1905-01-01 to the current date.</summary>
        [JsonProperty("dateOfBirth")]
        public string? DateOfBirth { get; set; }
        /// <summary>Deprecated</summary>
        [JsonProperty("firstName")]
        public string? FirstName { get; set; }
        /// <summary>User's preferred language. Allowed format: en, en-US. Must conform to RFC 5646 and IETF language tag conventions.</summary>
        [JsonProperty("language")]
        public string? Language { get; set; }
        /// <summary>Deprecated</summary>
        [JsonProperty("lastName")]
        public string? LastName { get; set; }
        /// <summary>Namespace the user profile belongs to.</summary>
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        /// <summary>Private custom attributes visible only to the user, stored as key-value pairs.</summary>
        [JsonProperty("privateCustomAttributes")]
        public Dictionary<string, object>? PrivateCustomAttributes { get; set; }
        /// <summary>Public identifier for the user profile.</summary>
        [JsonProperty("publicId")]
        public string? PublicId { get; set; }
        /// <summary>Account status of the user profile. Valid values: ACTIVE, INACTIVE.</summary>
        [JsonProperty("status")]
        public UserProfilePrivateInfoStatus? Status { get; set; }
        /// <summary>User's time zone in IANA format, e.g. Asia/Shanghai.</summary>
        [JsonProperty("timeZone")]
        public string? TimeZone { get; set; }
        /// <summary>AccelByte user ID.</summary>
        [JsonProperty("userId")]
        public string? UserId { get; set; }
        /// <summary>User's postal ZIP code.</summary>
        [JsonProperty("zipCode")]
        public string? ZipCode { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum UserProfilePrivateInfoStatus
    {
        [EnumMember(Value = "ACTIVE")]
        ACTIVE,
        [EnumMember(Value = "INACTIVE")]
        INACTIVE
    }

    /// <summary>Publicly visible user profile data including avatar URLs and custom attributes.</summary>
    public class UserProfilePublicInfo
    {
        /// <summary>URL of the user's large avatar image. Must conform to the OWASP URL format.</summary>
        [JsonProperty("avatarLargeUrl")]
        public string? AvatarLargeUrl { get; set; }
        /// <summary>URL of the user's small avatar image. Must conform to the OWASP URL format.</summary>
        [JsonProperty("avatarSmallUrl")]
        public string? AvatarSmallUrl { get; set; }
        /// <summary>URL of the user's avatar image. Must conform to the OWASP URL format.</summary>
        [JsonProperty("avatarUrl")]
        public string? AvatarUrl { get; set; }
        /// <summary>Custom attributes for the user profile, stored as key-value pairs.</summary>
        [JsonProperty("customAttributes")]
        public Dictionary<string, object>? CustomAttributes { get; set; }
        /// <summary>Namespace the user profile belongs to.</summary>
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        /// <summary>Public identifier for the user profile.</summary>
        [JsonProperty("publicId")]
        public string? PublicId { get; set; }
        /// <summary>User's time zone in IANA format, e.g. Asia/Shanghai.</summary>
        [JsonProperty("timeZone")]
        public string? TimeZone { get; set; }
        /// <summary>AccelByte user ID.</summary>
        [JsonProperty("userId")]
        public string? UserId { get; set; }
    }

    /// <summary>A DTO object for updating user profile status API call.</summary>
    public class UserProfileStatusUpdate
    {
        /// <summary>Status, ACTIVE or INACTIVE</summary>
        [JsonProperty("status")]
        public UserProfileStatusUpdateStatus Status { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum UserProfileStatusUpdateStatus
    {
        [EnumMember(Value = "ACTIVE")]
        ACTIVE,
        [EnumMember(Value = "INACTIVE")]
        INACTIVE
    }

    /// <summary>A DTO object for updating user profile API call.</summary>
    public class UserProfileUpdate
    {
        /// <summary>Must conform to the OWASP URL format.</summary>
        [JsonProperty("avatarLargeUrl")]
        public string? AvatarLargeUrl { get; set; }
        /// <summary>Must conform to the OWASP URL format.</summary>
        [JsonProperty("avatarSmallUrl")]
        public string? AvatarSmallUrl { get; set; }
        /// <summary>Must conform to the OWASP URL format.</summary>
        [JsonProperty("avatarUrl")]
        public string? AvatarUrl { get; set; }
        /// <summary>Custom attributes for the user profile, stored as key-value pairs.</summary>
        [JsonProperty("customAttributes")]
        public Dictionary<string, object>? CustomAttributes { get; set; }
        /// <summary>Date of birth, allowed format: yyyy-MM-dd, valid date range from 1905-01-01 until present</summary>
        [JsonProperty("dateOfBirth")]
        public string? DateOfBirth { get; set; }
        /// <summary>Deprecated</summary>
        [JsonProperty("firstName")]
        public string? FirstName { get; set; }
        /// <summary>Language value from language tag. Allowed format: en, en-US. Must conform to RFC 5646 and IETF language tag conventions.</summary>
        [JsonProperty("language")]
        public string? Language { get; set; }
        /// <summary>Deprecated</summary>
        [JsonProperty("lastName")]
        public string? LastName { get; set; }
        /// <summary>Private custom attributes visible only to the user, stored as key-value pairs.</summary>
        [JsonProperty("privateCustomAttributes")]
        public Dictionary<string, object>? PrivateCustomAttributes { get; set; }
        /// <summary>Time zone, allowed IANA time zone, e.g.Asia/Shanghai</summary>
        [JsonProperty("timeZone")]
        public string? TimeZone { get; set; }
        /// <summary>User's postal ZIP code.</summary>
        [JsonProperty("zipCode")]
        public string? ZipCode { get; set; }
    }

    /// <summary>User's postal ZIP code.</summary>
    public class UserZipCode
    {
        /// <summary>User's postal ZIP code.</summary>
        [JsonProperty("zipCode")]
        public string? ZipCode { get; set; }
    }

    /// <summary>Request body for updating a user's postal ZIP code.</summary>
    public class UserZipCodeUpdate
    {
        /// <summary>Zip code, accept alphabet and numeric string default</summary>
        [JsonProperty("zipCode")]
        public string ZipCode { get; set; }
    }

    /// <summary>Error response containing a numeric error code, a human-readable message, and field-level validation errors.</summary>
    public class ValidationErrorEntity
    {
        /// <summary>Numeric error code</summary>
        [JsonProperty("errorCode")]
        public int ErrorCode { get; set; }
        /// <summary>Human-readable description of the error.</summary>
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
        /// <summary>List of field-level validation errors, each identifying the field and the reason it failed validation.</summary>
        [JsonProperty("errors")]
        public List<FieldValidationError>? Errors { get; set; }
    }

}