// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace AccelByte.SDK.Services.Iam.Models
{
    /// <summary>Input validation rules for a user field, including character restrictions and length limits.</summary>
    public class Validation
    {
        /// <summary>Allow all special Characters non words.</summary>
        [JsonProperty("allowAllSpecialCharacters")]
        public bool AllowAllSpecialCharacters { get; set; }
        /// <summary>Permits digit characters (0-9).</summary>
        [JsonProperty("allowDigit")]
        public bool AllowDigit { get; set; }
        /// <summary>Permits letter characters.</summary>
        [JsonProperty("allowLetter")]
        public bool AllowLetter { get; set; }
        /// <summary>Permits space characters.</summary>
        [JsonProperty("allowSpace")]
        public bool AllowSpace { get; set; }
        /// <summary>Permits Unicode characters.</summary>
        [JsonProperty("allowUnicode")]
        public bool AllowUnicode { get; set; }
        /// <summary>Avatar URL validation configuration. When provided, overrides all other validation rules.</summary>
        [JsonProperty("avatarConfig")]
        public AccountcommonAvatarConfig? AvatarConfig { get; set; }
        /// <summary>List of blocked words not allowed in the field value.</summary>
        [JsonProperty("blockedWord")]
        public List<string> BlockedWord { get; set; }
        /// <summary>Localized validation error messages.</summary>
        [JsonProperty("description")]
        public List<ValidationDescription> Description { get; set; }
        /// <summary>Uses a custom regular expression for validation.</summary>
        [JsonProperty("isCustomRegex")]
        public bool IsCustomRegex { get; set; }
        /// <summary>Required letter case for the field value.</summary>
        [JsonProperty("letterCase")]
        public string LetterCase { get; set; }
        /// <summary>Upper limit on character count.</summary>
        [JsonProperty("maxLength")]
        public int MaxLength { get; set; }
        /// <summary>Upper limit on consecutive alphanumeric characters.</summary>
        [JsonProperty("maxRepeatingAlphaNum")]
        public int MaxRepeatingAlphaNum { get; set; }
        /// <summary>Upper limit on consecutive special characters.</summary>
        [JsonProperty("maxRepeatingSpecialCharacter")]
        public int MaxRepeatingSpecialCharacter { get; set; }
        /// <summary>Required count of distinct character types.</summary>
        [JsonProperty("minCharType")]
        public int MinCharType { get; set; }
        /// <summary>Required character count.</summary>
        [JsonProperty("minLength")]
        public int MinLength { get; set; }
        /// <summary>Profanity filter level applied to the field value.</summary>
        [JsonProperty("profanityFilter")]
        public string ProfanityFilter { get; set; }
        /// <summary>Custom regular expression pattern for validation.</summary>
        [JsonProperty("regex")]
        public string Regex { get; set; }
        /// <summary>Allowed positions for special characters in the field value.</summary>
        [JsonProperty("specialCharacterLocation")]
        public string SpecialCharacterLocation { get; set; }
        /// <summary>List of allowed special characters.</summary>
        [JsonProperty("specialCharacters")]
        public List<string> SpecialCharacters { get; set; }
    }

    /// <summary>Localized validation rule description.</summary>
    public class ValidationDescription
    {
        /// <summary>BCP 47 language tag for the localized message.</summary>
        [JsonProperty("language")]
        public string Language { get; set; }
        /// <summary>Localized validation error message strings.</summary>
        [JsonProperty("message")]
        public List<string> Message { get; set; }
    }

    /// <summary>Request body for creating a test user account.</summary>
    public class AccountCreateTestUserRequest
    {
        /// <summary>List of policies the user has agreed to.</summary>
        [JsonProperty("acceptedPolicies")]
        public List<LegalAcceptedPoliciesRequest>? AcceptedPolicies { get; set; }
        /// <summary>Authentication method for the account. Valid values: EMAILPASSWD.</summary>
        [JsonProperty("authType")]
        public AccountCreateTestUserRequestAuthType AuthType { get; set; }
        /// <summary>Country code. Format: ISO 3166-1 alpha-2.</summary>
        [JsonProperty("country")]
        public string Country { get; set; }
        /// <summary>Date of birth. Format: YYYY-MM-DD.</summary>
        [JsonProperty("dateOfBirth")]
        public string DateOfBirth { get; set; }
        /// <summary>Display name shown to other users.</summary>
        [JsonProperty("displayName")]
        public string DisplayName { get; set; }
        /// <summary>Email address for the account.</summary>
        [JsonProperty("emailAddress")]
        public string EmailAddress { get; set; }
        /// <summary>Account password in plaintext.</summary>
        [JsonProperty("password")]
        public string Password { get; set; }
        /// <summary>MD5 hash of the account password.</summary>
        [JsonProperty("passwordMD5Sum")]
        public string PasswordMD5Sum { get; set; }
        /// <summary>Unique display name distinct across the namespace.</summary>
        [JsonProperty("uniqueDisplayName")]
        public string? UniqueDisplayName { get; set; }
        /// <summary>Login username for the account.</summary>
        [JsonProperty("username")]
        public string Username { get; set; }
        /// <summary>Whether the test account should start in a verified state.</summary>
        [JsonProperty("verified")]
        public bool Verified { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum AccountCreateTestUserRequestAuthType
    {
        [EnumMember(Value = "EMAILPASSWD")]
        EMAILPASSWD
    }

    /// <summary>Response body for a newly created test user account.</summary>
    public class AccountCreateTestUserResponse
    {
        /// <summary>Authentication method for the account.</summary>
        [JsonProperty("authType")]
        public AccountCreateTestUserResponseAuthType AuthType { get; set; }
        /// <summary>Country code. Format: ISO 3166-1 alpha-2.</summary>
        [JsonProperty("country")]
        public string Country { get; set; }
        /// <summary>Date of birth. Format: YYYY-MM-DD.</summary>
        [JsonProperty("dateOfBirth")]
        public string DateOfBirth { get; set; }
        /// <summary>Display name shown to other users.</summary>
        [JsonProperty("displayName")]
        public string DisplayName { get; set; }
        /// <summary>Email address for the account.</summary>
        [JsonProperty("emailAddress")]
        public string EmailAddress { get; set; }
        /// <summary>Namespace the account belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Account password in plaintext.</summary>
        [JsonProperty("password")]
        public string Password { get; set; }
        /// <summary>Unique display name distinct across the namespace.</summary>
        [JsonProperty("uniqueDisplayName")]
        public string? UniqueDisplayName { get; set; }
        /// <summary>Unique identifier for the user.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
        /// <summary>Login username for the account.</summary>
        [JsonProperty("username")]
        public string Username { get; set; }
        /// <summary>Whether the account started in a verified state.</summary>
        [JsonProperty("verified")]
        public bool Verified { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum AccountCreateTestUserResponseAuthType
    {
        [EnumMember(Value = "EMAILPASSWD")]
        EMAILPASSWD
    }

    /// <summary>Request body for bulk creating test user accounts.</summary>
    public class AccountCreateTestUsersRequest
    {
        /// <summary>List of policies the users have agreed to.</summary>
        [JsonProperty("acceptedPolicies")]
        public List<LegalAcceptedPoliciesRequest>? AcceptedPolicies { get; set; }
        /// <summary>Number of test users to create.</summary>
        [JsonProperty("count")]
        public int Count { get; set; }
        [JsonProperty("userInfo")]
        public AccountUserInfo UserInfo { get; set; }
    }

    /// <summary>Response body for a bulk test user creation request.</summary>
    public class AccountCreateTestUsersResponse
    {
        /// <summary>List of newly created test user accounts.</summary>
        [JsonProperty("data")]
        public List<AccountCreateTestUserResponse> Data { get; set; }
    }

    /// <summary>Request body for creating a new user account.</summary>
    public class AccountCreateUserRequest
    {
        /// <summary>List of policies the user has agreed to.</summary>
        [JsonProperty("acceptedPolicies")]
        public List<LegalAcceptedPoliciesRequest>? AcceptedPolicies { get; set; }
        /// <summary>Authentication method for the account. Valid values: EMAILPASSWD.</summary>
        [JsonProperty("authType")]
        public AccountCreateUserRequestAuthType AuthType { get; set; }
        /// <summary>Email verification code, required when mandatoryEmailVerificationEnabled is true.</summary>
        [JsonProperty("code")]
        public string? Code { get; set; }
        /// <summary>Country code. Format: ISO 3166-1 alpha-2.</summary>
        [JsonProperty("country")]
        public string Country { get; set; }
        /// <summary>Date of birth. Format: YYYY-MM-DD.</summary>
        [JsonProperty("dateOfBirth")]
        public string? DateOfBirth { get; set; }
        /// <summary>Display name shown to other users.</summary>
        [JsonProperty("displayName")]
        public string? DisplayName { get; set; }
        /// <summary>Email address for the account.</summary>
        [JsonProperty("emailAddress")]
        public string EmailAddress { get; set; }
        /// <summary>Account password.</summary>
        [JsonProperty("password")]
        public string? Password { get; set; }
        /// <summary>MD5 hash of the account password.</summary>
        [JsonProperty("passwordMD5Sum")]
        public string? PasswordMD5Sum { get; set; }
        /// <summary>Whether the user has confirmed they meet the age requirement.</summary>
        [JsonProperty("reachMinimumAge")]
        public bool? ReachMinimumAge { get; set; }
        /// <summary>Unique display name distinct across the namespace.</summary>
        [JsonProperty("uniqueDisplayName")]
        public string? UniqueDisplayName { get; set; }
        /// <summary>Login username for the account.</summary>
        [JsonProperty("username")]
        public string Username { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum AccountCreateUserRequestAuthType
    {
        [EnumMember(Value = "EMAILPASSWD")]
        EMAILPASSWD
    }

    /// <summary>Response body for a newly created user account.</summary>
    public class AccountCreateUserResponse
    {
        /// <summary>Authentication method for the account.</summary>
        [JsonProperty("authType")]
        public AccountCreateUserResponseAuthType AuthType { get; set; }
        /// <summary>Country code. Format: ISO 3166-1 alpha-2.</summary>
        [JsonProperty("country")]
        public string Country { get; set; }
        /// <summary>Date of birth. Format: YYYY-MM-DD.</summary>
        [JsonProperty("dateOfBirth")]
        public string DateOfBirth { get; set; }
        /// <summary>Display name shown to other users.</summary>
        [JsonProperty("displayName")]
        public string DisplayName { get; set; }
        /// <summary>Email address for the account.</summary>
        [JsonProperty("emailAddress")]
        public string EmailAddress { get; set; }
        /// <summary>Namespace the account belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Unique display name distinct across the namespace.</summary>
        [JsonProperty("uniqueDisplayName")]
        public string? UniqueDisplayName { get; set; }
        /// <summary>Unique identifier for the user.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
        /// <summary>Login username for the account.</summary>
        [JsonProperty("username")]
        public string Username { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum AccountCreateUserResponseAuthType
    {
        [EnumMember(Value = "EMAILPASSWD")]
        EMAILPASSWD
    }

    /// <summary>Request body for upgrading a headless account to a full account.</summary>
    public class AccountUpgradeHeadlessAccountRequest
    {
        /// <summary>Date of birth. Format: YYYY-MM-DD.</summary>
        [JsonProperty("dateOfBirth")]
        public string? DateOfBirth { get; set; }
        /// <summary>Display name shown to other users.</summary>
        [JsonProperty("displayName")]
        public string? DisplayName { get; set; }
        /// <summary>Email address to link to the account.</summary>
        [JsonProperty("emailAddress")]
        public string EmailAddress { get; set; }
        /// <summary>Password for the upgraded account.</summary>
        [JsonProperty("password")]
        public string Password { get; set; }
        /// <summary>Unique display name distinct across the namespace.</summary>
        [JsonProperty("uniqueDisplayName")]
        public string? UniqueDisplayName { get; set; }
        /// <summary>Login username for the upgraded account.</summary>
        [JsonProperty("username")]
        public string Username { get; set; }
    }

    /// <summary>Request body for upgrading a headless account with email verification using a forward redirect.</summary>
    public class AccountUpgradeHeadlessAccountWithVerificationCodeForwardRequest
    {
        /// <summary>List of policies the user has agreed to.</summary>
        [JsonProperty("acceptedPolicies")]
        public List<LegalAcceptedPoliciesRequest>? AcceptedPolicies { get; set; }
        /// <summary>OAuth client ID of the login website. Optional, only used to redirect to the login website of the client's studio when the upgrade code is not found or expired.</summary>
        [JsonProperty("clientId")]
        public string? ClientId { get; set; }
        /// <summary>Email verification code.</summary>
        [JsonProperty("code")]
        public string Code { get; set; }
        /// <summary>Country code. Format: ISO 3166-1 alpha-2.</summary>
        [JsonProperty("country")]
        public string? Country { get; set; }
        /// <summary>Date of birth. Format: YYYY-MM-DD.</summary>
        [JsonProperty("dateOfBirth")]
        public string? DateOfBirth { get; set; }
        /// <summary>Display name shown to other users.</summary>
        [JsonProperty("displayName")]
        public string? DisplayName { get; set; }
        /// <summary>Email address to link to the account.</summary>
        [JsonProperty("emailAddress")]
        public string EmailAddress { get; set; }
        /// <summary>Password for the upgraded account.</summary>
        [JsonProperty("password")]
        public string Password { get; set; }
        /// <summary>Whether the user has confirmed they meet the age requirement.</summary>
        [JsonProperty("reachMinimumAge")]
        public bool? ReachMinimumAge { get; set; }
        /// <summary>Unique display name distinct across the namespace.</summary>
        [JsonProperty("uniqueDisplayName")]
        public string? UniqueDisplayName { get; set; }
        /// <summary>Login username for the upgraded account.</summary>
        [JsonProperty("username")]
        public string Username { get; set; }
        /// <summary>When true, validates the request without performing the upgrade.</summary>
        [JsonProperty("validateOnly")]
        public bool? ValidateOnly { get; set; }
    }

    /// <summary>Request body for upgrading a headless account with email verification.</summary>
    public class AccountUpgradeHeadlessAccountWithVerificationCodeRequest
    {
        /// <summary>Email verification code.</summary>
        [JsonProperty("code")]
        public string Code { get; set; }
        /// <summary>Country code. Format: ISO 3166-1 alpha-2.</summary>
        [JsonProperty("country")]
        public string? Country { get; set; }
        /// <summary>Date of birth. Format: YYYY-MM-DD.</summary>
        [JsonProperty("dateOfBirth")]
        public string? DateOfBirth { get; set; }
        /// <summary>Display name shown to other users.</summary>
        [JsonProperty("displayName")]
        public string? DisplayName { get; set; }
        /// <summary>Email address to link to the account.</summary>
        [JsonProperty("emailAddress")]
        public string EmailAddress { get; set; }
        /// <summary>Password for the upgraded account.</summary>
        [JsonProperty("password")]
        public string Password { get; set; }
        /// <summary>Whether the user has confirmed they meet the age requirement.</summary>
        [JsonProperty("reachMinimumAge")]
        public bool? ReachMinimumAge { get; set; }
        /// <summary>Unique display name distinct across the namespace.</summary>
        [JsonProperty("uniqueDisplayName")]
        public string? UniqueDisplayName { get; set; }
        /// <summary>Login username for the upgraded account.</summary>
        [JsonProperty("username")]
        public string Username { get; set; }
        /// <summary>When true, validates the request without performing the upgrade.</summary>
        [JsonProperty("validateOnly")]
        public bool? ValidateOnly { get; set; }
    }

    /// <summary>Active ban record for a user account, including the ban type and duration.</summary>
    public class AccountUserActiveBanResponse
    {
        /// <summary>Active ban type for the user.</summary>
        [JsonProperty("ban")]
        public string Ban { get; set; }
        /// <summary>Unique identifier for the ban record.</summary>
        [JsonProperty("banId")]
        public string BanId { get; set; }
        /// <summary>Timestamp when the ban expires. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("endDate")]
        public string EndDate { get; set; }
    }

    /// <summary>User identity information.</summary>
    public class AccountUserInfo
    {
        /// <summary>Country code. Format: ISO 3166-1 alpha-2.</summary>
        [JsonProperty("country")]
        public string? Country { get; set; }
    }

    /// <summary>Permission assigned to a user.</summary>
    public class AccountUserPermissionsResponse
    {
        /// <summary>Permission action bitmask (1=Create, 2=Read, 4=Update, 8=Delete).</summary>
        [JsonProperty("action")]
        public int Action { get; set; }
        /// <summary>Resource the permission applies to.</summary>
        [JsonProperty("resource")]
        public string Resource { get; set; }
        /// <summary>Action bitmask for the scheduled permission period.</summary>
        [JsonProperty("schedAction")]
        public int? SchedAction { get; set; }
        /// <summary>Cron expression defining when the scheduled permission is active.</summary>
        [JsonProperty("schedCron")]
        public string? SchedCron { get; set; }
        /// <summary>Date range [start, end] in UTC defining when the scheduled permission is active.</summary>
        [JsonProperty("schedRange")]
        public List<string>? SchedRange { get; set; }
    }

    /// <summary>User account details.</summary>
    public class AccountUserResponse
    {
        /// <summary>Authentication method used for this account.</summary>
        [JsonProperty("authType")]
        public AccountUserResponseAuthType AuthType { get; set; }
        /// <summary>List of active bans on this account.</summary>
        [JsonProperty("bans")]
        public List<AccountUserActiveBanResponse> Bans { get; set; }
        /// <summary>Country code for the user. Format: ISO 3166-1 alpha-2.</summary>
        [JsonProperty("country")]
        public string Country { get; set; }
        /// <summary>Account creation timestamp, in ISO 8601 (RFC 3339) format.</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Date of birth. Format: YYYY-MM-DD.</summary>
        [JsonProperty("dateOfBirth")]
        public string DateOfBirth { get; set; }
        /// <summary>Whether the account is pending deletion.</summary>
        [JsonProperty("deletionStatus")]
        public bool DeletionStatus { get; set; }
        /// <summary>Display name shown to other users.</summary>
        [JsonProperty("displayName")]
        public string DisplayName { get; set; }
        /// <summary>Email address associated with the account.</summary>
        [JsonProperty("emailAddress")]
        public string EmailAddress { get; set; }
        /// <summary>Whether the user has verified their email address.</summary>
        [JsonProperty("emailVerified")]
        public bool EmailVerified { get; set; }
        /// <summary>Whether the account is active.</summary>
        [JsonProperty("enabled")]
        public bool Enabled { get; set; }
        /// <summary>Timestamp when the date of birth was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("lastDateOfBirthChangedTime")]
        public string LastDateOfBirthChangedTime { get; set; }
        /// <summary>Timestamp when the account enabled status was last changed. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("lastEnabledChangedTime")]
        public string LastEnabledChangedTime { get; set; }
        /// <summary>Namespace the account belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>New email address pending verification.</summary>
        [JsonProperty("newEmailAddress")]
        public string? NewEmailAddress { get; set; }
        /// <summary>Previous email address before the update.</summary>
        [JsonProperty("oldEmailAddress")]
        public string OldEmailAddress { get; set; }
        /// <summary>List of permissions assigned to the user.</summary>
        [JsonProperty("permissions")]
        public List<AccountUserPermissionsResponse> Permissions { get; set; }
        /// <summary>Phone number associated with the account.</summary>
        [JsonProperty("phoneNumber")]
        public string? PhoneNumber { get; set; }
        /// <summary>Whether the user has verified their phone number.</summary>
        [JsonProperty("phoneVerified")]
        public bool PhoneVerified { get; set; }
        /// <summary>Third-party platform identifier.</summary>
        [JsonProperty("platformId")]
        public string? PlatformId { get; set; }
        /// <summary>User identifier on the third-party platform.</summary>
        [JsonProperty("platformUserId")]
        public string? PlatformUserId { get; set; }
        /// <summary>List of roles assigned to the user.</summary>
        [JsonProperty("roles")]
        public List<string> Roles { get; set; }
        /// <summary>Unique display name that is distinct across the namespace.</summary>
        [JsonProperty("uniqueDisplayName")]
        public string? UniqueDisplayName { get; set; }
        /// <summary>Unique identifier for the user.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
        /// <summary>Login username for the account.</summary>
        [JsonProperty("username")]
        public string? Username { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum AccountUserResponseAuthType
    {
        [EnumMember(Value = "EMAILPASSWD")]
        EMAILPASSWD
    }

    /// <summary>Permission entry defining the resource and allowed actions.</summary>
    public class AccountcommonAllowedPermission
    {
        /// <summary>List of allowed action bitmasks for the resource.</summary>
        [JsonProperty("allowedActions")]
        public List<int> AllowedActions { get; set; }
        /// <summary>Resource path this permission applies to.</summary>
        [JsonProperty("resource")]
        public string Resource { get; set; }
    }

    /// <summary>Configuration for avatar URL validation.</summary>
    public class AccountcommonAvatarConfig
    {
        /// <summary>List of allowed URL prefixes for avatar images.</summary>
        [JsonProperty("allowedPrefixes")]
        public List<string> AllowedPrefixes { get; set; }
        /// <summary>Whether to use the regex pattern instead of the prefix list for validation.</summary>
        [JsonProperty("preferRegex")]
        public bool PreferRegex { get; set; }
        /// <summary>Regular expression pattern for validating avatar URLs.</summary>
        [JsonProperty("regex")]
        public string Regex { get; set; }
    }

    /// <summary>Ban type and reason details.</summary>
    public class AccountcommonBan
    {
        /// <summary>Ban type code.</summary>
        [JsonProperty("ban")]
        public string Ban { get; set; }
        /// <summary>Human-readable explanation of the ban.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        [JsonProperty("descriptions")]
        public AccountcommonDescription? Descriptions { get; set; }
        /// <summary>Ban category code.</summary>
        [JsonProperty("type")]
        public string Type { get; set; }
    }

    /// <summary>Identity of the administrator who issued the ban.</summary>
    public class AccountcommonBannedBy
    {
        /// <summary>Display name of the administrator.</summary>
        [JsonProperty("displayName")]
        public string DisplayName { get; set; }
        /// <summary>AccelByte user ID of the administrator.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Ban reason entry with code and human-readable text.</summary>
    public class AccountcommonBanReason
    {
        /// <summary>Human-readable explanation of the ban reason.</summary>
        [JsonProperty("description")]
        public string Description { get; set; }
        /// <summary>Ban reason code.</summary>
        [JsonProperty("reason")]
        public string Reason { get; set; }
    }

    /// <summary>Collection of available ban reasons.</summary>
    public class AccountcommonBanReasons
    {
        /// <summary>List of available ban reason entries.</summary>
        [JsonProperty("reasons")]
        public List<AccountcommonBanReason> Reasons { get; set; }
    }

    /// <summary>Collection of ban entries.</summary>
    public class AccountcommonBans
    {
        /// <summary>List of ban entries.</summary>
        [JsonProperty("bans")]
        public List<AccountcommonBan> Bans { get; set; }
    }

    /// <summary>Permission settings for a client module, including the resource and action scope.</summary>
    public class AccountcommonClientModulePermission
    {
        /// <summary>Unique identifier for the module.</summary>
        [JsonProperty("moduleId")]
        public string ModuleId { get; set; }
        /// <summary>Permission groups selected for this module.</summary>
        [JsonProperty("selectedGroups")]
        public List<AccountcommonClientSelectedGroup> SelectedGroups { get; set; }
    }

    /// <summary>Permission entry with resource path and action bitmask.</summary>
    public class AccountcommonClientPermission
    {
        /// <summary>Bitmask value representing the allowed actions.</summary>
        [JsonProperty("action")]
        public int Action { get; set; }
        /// <summary>Resource path this permission applies to.</summary>
        [JsonProperty("resource")]
        public string Resource { get; set; }
    }

    /// <summary>Collection of client permissions.</summary>
    public class AccountcommonClientPermissions
    {
        /// <summary>List of permission entries.</summary>
        [JsonProperty("permissions")]
        public List<AccountcommonClientPermission> Permissions { get; set; }
    }

    /// <summary>Permission set grouping module permissions with documentation.</summary>
    public class AccountcommonClientPermissionSet
    {
        /// <summary>URL linking to the module permission documentation.</summary>
        [JsonProperty("docLink")]
        public string DocLink { get; set; }
        /// <summary>Permission groups in this set.</summary>
        [JsonProperty("groups")]
        public List<AccountcommonPermissionGroup> Groups { get; set; }
        /// <summary>Module name for this permission set.</summary>
        [JsonProperty("module")]
        public string Module { get; set; }
        /// <summary>Unique identifier for the module.</summary>
        [JsonProperty("moduleId")]
        public string ModuleId { get; set; }
        [JsonProperty("package")]
        public string? Package { get; set; }
    }

    /// <summary>Selected permission group with chosen actions.</summary>
    public class AccountcommonClientSelectedGroup
    {
        /// <summary>Unique identifier for the permission group.</summary>
        [JsonProperty("groupId")]
        public string GroupId { get; set; }
        /// <summary>Action bitmasks selected for this group.</summary>
        [JsonProperty("selectedActions")]
        public List<int> SelectedActions { get; set; }
    }

    /// <summary>Platform account entries that conflict with an existing user identity.</summary>
    public class AccountcommonConflictedUserPlatformAccounts
    {
        /// <summary>User identifier on the third-party platform.</summary>
        [JsonProperty("platformUserID")]
        public string PlatformUserID { get; set; }
        /// <summary>Publisher accounts linked to this platform identity.</summary>
        [JsonProperty("publisherAccounts")]
        public List<AccountcommonUserWithLinkedPlatformAccounts> PublisherAccounts { get; set; }
    }

    /// <summary>Localized description text in several languages.</summary>
    public class AccountcommonDescription
    {
        /// <summary>English (US) description text.</summary>
        [JsonProperty("en-US")]
        public string EnUS { get; set; }
        /// <summary>Simplified Chinese description text.</summary>
        [JsonProperty("zh-CN")]
        public string ZhCN { get; set; }
    }

    /// <summary>Linked platform details for a user, including link status and identity.</summary>
    public class AccountcommonDistinctLinkedPlatform
    {
        /// <summary>List of linked platform user details.</summary>
        [JsonProperty("details")]
        public List<AccountcommonSimpleUserPlatformInfo>? Details { get; set; }
        /// <summary>Platform linking timestamp, in ISO 8601 (RFC 3339) format.</summary>
        [JsonProperty("linkedAt")]
        public string LinkedAt { get; set; }
        /// <summary>URL of the platform logo image.</summary>
        [JsonProperty("logoURL")]
        public string? LogoURL { get; set; }
        /// <summary>Human-readable name of the platform.</summary>
        [JsonProperty("platformDisplayName")]
        public string? PlatformDisplayName { get; set; }
        /// <summary>Group identifier for the platform.</summary>
        [JsonProperty("platformGroup")]
        public string PlatformGroup { get; set; }
        /// <summary>Internal identifier of the platform.</summary>
        [JsonProperty("platformName")]
        public string PlatformName { get; set; }
        /// <summary>User identifier on the third-party platform.</summary>
        [JsonProperty("platformUserId")]
        public string? PlatformUserId { get; set; }
        /// <summary>Link status of the platform account. Valid values: LINKED, RESTRICTIVELY_UNLINKED, UNLINKED, ALL.</summary>
        [JsonProperty("status")]
        public AccountcommonDistinctLinkedPlatformStatus Status { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum AccountcommonDistinctLinkedPlatformStatus
    {
        [EnumMember(Value = "LINKED")]
        LINKED,
        [EnumMember(Value = "RESTRICTIVELY_UNLINKED")]
        RESTRICTIVELYUNLINKED,
        [EnumMember(Value = "UNLINKED")]
        UNLINKED,
        [EnumMember(Value = "ALL")]
        ALL
    }

    /// <summary>List of distinct linked platform entries for a user.</summary>
    public class AccountcommonDistinctPlatformResponse
    {
        /// <summary>List of distinct platform entries.</summary>
        [JsonProperty("platforms")]
        public List<AccountcommonDistinctLinkedPlatform> Platforms { get; set; }
    }

    /// <summary>Role and group mapping for a partial role update.</summary>
    public class AccountcommonGroupAndRoleMappingForPatch
    {
        /// <summary>Role assign namespaces, if empty, then the role must a global and will assign with * as namespace</summary>
        [JsonProperty("assignNamespaces")]
        public List<string>? AssignNamespaces { get; set; }
        /// <summary>Gmail account group, for now, we only accept email as the group name</summary>
        [JsonProperty("group")]
        public string Group { get; set; }
        /// <summary>Role that will assign to if match this group</summary>
        [JsonProperty("roleId")]
        public string? RoleId { get; set; }
    }

    /// <summary>Role and group mapping for a full role update.</summary>
    public class AccountcommonGroupAndRoleMappingForUpdate
    {
        /// <summary>Role assign namespaces, if empty, then the role must a global and will assign with * as namespace</summary>
        [JsonProperty("assignNamespaces")]
        public List<string>? AssignNamespaces { get; set; }
        /// <summary>Gmail account group, for now, we only accept email as the group name</summary>
        [JsonProperty("group")]
        public string Group { get; set; }
        /// <summary>Role that will assign to if match this group</summary>
        [JsonProperty("roleId")]
        public string RoleId { get; set; }
    }

    /// <summary>Localized validation description for an input field.</summary>
    public class AccountcommonInputValidationDescription
    {
        /// <summary>Language code for this description entry.</summary>
        [JsonProperty("language")]
        public string Language { get; set; }
        /// <summary>Localized text describing the validation rule.</summary>
        [JsonProperty("message")]
        public List<string> Message { get; set; }
    }

    /// <summary>Ban information embedded in a JWT token.</summary>
    public class AccountcommonJWTBan
    {
        /// <summary>Ban type code.</summary>
        [JsonProperty("ban")]
        public string Ban { get; set; }
        /// <summary>Ban disable timestamp, in ISO 8601 (RFC 3339) format.</summary>
        [JsonProperty("disabledDate")]
        public string? DisabledDate { get; set; }
        /// <summary>Whether the ban is currently active.</summary>
        [JsonProperty("enabled")]
        public bool Enabled { get; set; }
        /// <summary>Timestamp when the ban expires. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("endDate")]
        public string EndDate { get; set; }
        /// <summary>Namespace the ban applies to.</summary>
        [JsonProperty("targetedNamespace")]
        public string TargetedNamespace { get; set; }
    }

    /// <summary>Paginated list of users with linked platform accounts.</summary>
    public class AccountcommonListUsersWithPlatformAccountsResponse
    {
        /// <summary>List of user entries with platform account details.</summary>
        [JsonProperty("data")]
        public List<AccountcommonUserWithPlatformAccounts> Data { get; set; }
        [JsonProperty("paging")]
        public AccountcommonPagination Paging { get; set; }
        /// <summary>Total number of users matching the query.</summary>
        [JsonProperty("totalData")]
        public long TotalData { get; set; }
    }

    /// <summary>Role assignment scoped to a namespace.</summary>
    public class AccountcommonNamespaceRole
    {
        /// <summary>Namespace where this role applies.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>IAM role ID.</summary>
        [JsonProperty("roleId")]
        public string RoleId { get; set; }
    }

    /// <summary>Netflix platform certificate configuration.</summary>
    public class AccountcommonNetflixCertificates
    {
        /// <summary>Encrypted private key used for Netflix platform authentication.</summary>
        [JsonProperty("encryptedPrivateKey")]
        public string EncryptedPrivateKey { get; set; }
        /// <summary>Name of the encrypted private key file.</summary>
        [JsonProperty("encryptedPrivateKeyName")]
        public string EncryptedPrivateKeyName { get; set; }
        /// <summary>Public certificate for Netflix platform authentication.</summary>
        [JsonProperty("publicCertificate")]
        public string PublicCertificate { get; set; }
        /// <summary>Name of the public certificate file.</summary>
        [JsonProperty("publicCertificateName")]
        public string PublicCertificateName { get; set; }
        /// <summary>Root certificate authority for Netflix platform authentication.</summary>
        [JsonProperty("rootCertificate")]
        public string RootCertificate { get; set; }
        /// <summary>Name of the root certificate file.</summary>
        [JsonProperty("rootCertificateName")]
        public string RootCertificateName { get; set; }
    }

    /// <summary>Permission override for a role, replacing the default resource access.</summary>
    public class AccountcommonOverrideRolePermission
    {
        /// <summary>List of action bitmasks that override the default permissions.</summary>
        [JsonProperty("actions")]
        public List<int> Actions { get; set; }
        /// <summary>Resource path the override applies to.</summary>
        [JsonProperty("resource")]
        public string Resource { get; set; }
    }

    /// <summary>Pagination cursor URLs for navigating result pages.</summary>
    public class AccountcommonPagination
    {
        /// <summary>URL for the first page of results.</summary>
        [JsonProperty("first")]
        public string First { get; set; }
        /// <summary>URL for the last page of results.</summary>
        [JsonProperty("last")]
        public string Last { get; set; }
        /// <summary>URL for the next page of results.</summary>
        [JsonProperty("next")]
        public string Next { get; set; }
        /// <summary>URL for the previous page of results.</summary>
        [JsonProperty("previous")]
        public string Previous { get; set; }
    }

    /// <summary>Pagination cursor URLs for navigating result pages.</summary>
    public class AccountcommonPaginationV1
    {
        /// <summary>URL for the first page of results.</summary>
        [JsonProperty("First")]
        public string First { get; set; }
        /// <summary>URL for the last page of results.</summary>
        [JsonProperty("Last")]
        public string Last { get; set; }
        /// <summary>URL for the next page of results.</summary>
        [JsonProperty("Next")]
        public string Next { get; set; }
        /// <summary>URL for the previous page of results.</summary>
        [JsonProperty("Previous")]
        public string Previous { get; set; }
    }

    /// <summary>Permission entry with resource path, action bitmask, and optional schedule constraints.</summary>
    public class AccountcommonPermission
    {
        /// <summary>Bitmask value representing the allowed actions.</summary>
        [JsonProperty("action")]
        public int Action { get; set; }
        /// <summary>Resource path this permission applies to.</summary>
        [JsonProperty("resource")]
        public string Resource { get; set; }
        /// <summary>Action bitmask applied only during the scheduled time range.</summary>
        [JsonProperty("schedAction")]
        public int? SchedAction { get; set; }
        /// <summary>Cron expression defining when the scheduled action is active.</summary>
        [JsonProperty("schedCron")]
        public string? SchedCron { get; set; }
        /// <summary>Time range during which the scheduled action is active.</summary>
        [JsonProperty("schedRange")]
        public List<string>? SchedRange { get; set; }
    }

    /// <summary>Permission group with selectable actions.</summary>
    public class AccountcommonPermissionGroup
    {
        /// <summary>Group display name.</summary>
        [JsonProperty("group")]
        public string Group { get; set; }
        /// <summary>Unique identifier for the permission group.</summary>
        [JsonProperty("groupId")]
        public string GroupId { get; set; }
        /// <summary>List of permissions in this group.</summary>
        [JsonProperty("permissions")]
        public List<AccountcommonAllowedPermission> Permissions { get; set; }
    }

    /// <summary>Collection of permissions.</summary>
    public class AccountcommonPermissions
    {
        /// <summary>List of permission entries.</summary>
        [JsonProperty("permissions")]
        public List<AccountcommonPermission> Permissions { get; set; }
    }

    /// <summary>Collection of permissions.</summary>
    public class AccountcommonPermissionsV1
    {
        /// <summary>List of permission entries.</summary>
        [JsonProperty("Permissions")]
        public List<AccountcommonPermissionV1> Permissions { get; set; }
    }

    /// <summary>Permission entry with resource path, action bitmask, and optional schedule constraints.</summary>
    public class AccountcommonPermissionV1
    {
        /// <summary>Bitmask value representing the allowed actions.</summary>
        [JsonProperty("Action")]
        public int Action { get; set; }
        /// <summary>Resource path this permission applies to.</summary>
        [JsonProperty("Resource")]
        public string Resource { get; set; }
        /// <summary>Action bitmask applied only during the scheduled time range.</summary>
        [JsonProperty("SchedAction")]
        public int? SchedAction { get; set; }
        /// <summary>Cron expression defining when the scheduled action is active.</summary>
        [JsonProperty("SchedCron")]
        public string? SchedCron { get; set; }
        /// <summary>Time range during which the scheduled action is active.</summary>
        [JsonProperty("SchedRange")]
        public List<string>? SchedRange { get; set; }
    }

    /// <summary>Platform account linked to a user identity.</summary>
    public class AccountcommonPlatformAccount
    {
        /// <summary>Namespace the platform account belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Third-party platform identifier.</summary>
        [JsonProperty("platformId")]
        public string? PlatformId { get; set; }
        /// <summary>User identifier on the third-party platform.</summary>
        [JsonProperty("platformUserId")]
        public string PlatformUserId { get; set; }
    }

    /// <summary>Historical record of a platform account link or unlink event.</summary>
    public class AccountcommonPlatformLinkingHistory
    {
        /// <summary>Human-readable name of the platform.</summary>
        [JsonProperty("platformDisplayName")]
        public string PlatformDisplayName { get; set; }
        /// <summary>Third-party platform identifier.</summary>
        [JsonProperty("platformID")]
        public string PlatformID { get; set; }
        /// <summary>User identifier on the third-party platform.</summary>
        [JsonProperty("platformUserID")]
        public string PlatformUserID { get; set; }
    }

    /// <summary>User information for a linked third-party platform account.</summary>
    public class AccountcommonPlatformUserInformation
    {
        /// <summary>Display name on the linked platform.</summary>
        [JsonProperty("displayName")]
        public string? DisplayName { get; set; }
        /// <summary>Email address associated with the platform account.</summary>
        [JsonProperty("emailAddress")]
        public string? EmailAddress { get; set; }
        /// <summary>Platform linking timestamp, in ISO 8601 (RFC 3339) format.</summary>
        [JsonProperty("linkedAt")]
        public string LinkedAt { get; set; }
        /// <summary>Namespace the linked platform account belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Third-party platform identifier.</summary>
        [JsonProperty("platformId")]
        public string PlatformId { get; set; }
        /// <summary>User identifier on the third-party platform.</summary>
        [JsonProperty("platformUserId")]
        public string PlatformUserId { get; set; }
        /// <summary>Xbox user identifier on the linked platform.</summary>
        [JsonProperty("xboxUserId")]
        public string? XboxUserId { get; set; }
    }

    /// <summary>Configuration controlling how often users can update their profile.</summary>
    public class AccountcommonProfileUpdateConfig
    {
        /// <summary>Max value is 366*24=8784 hours</summary>
        [JsonProperty("minimumAllowedInterval")]
        public long? MinimumAllowedInterval { get; set; }
    }

    /// <summary>Cursor used for keyset-based pagination.</summary>
    public class AccountcommonQueryCursor
    {
        /// <summary>Format is RFC3339Nano, example: 2006-01-02T15:04:05.999999999Z07:00</summary>
        [JsonProperty("cursorTime")]
        public string CursorTime { get; set; }
        /// <summary>AccelByte user ID of the last result in the previous page.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Registered email domain configuration for a role.</summary>
    public class AccountcommonRegisteredDomain
    {
        /// <summary>Client IDs affected by this domain registration.</summary>
        [JsonProperty("affectedClientIDs")]
        public List<string> AffectedClientIDs { get; set; }
        /// <summary>Registered email domain.</summary>
        [JsonProperty("domain")]
        public string Domain { get; set; }
        /// <summary>Namespaces this domain registration applies to.</summary>
        [JsonProperty("namespaces")]
        public List<string> Namespaces { get; set; }
        /// <summary>IAM role ID assigned to users with this email domain.</summary>
        [JsonProperty("roleId")]
        public string RoleId { get; set; }
        [JsonProperty("ssoCfg")]
        public AccountcommonSsoConfig? SsoCfg { get; set; }
    }

    /// <summary>Replacement permission set for a role.</summary>
    public class AccountcommonReplaceRolePermission
    {
        [JsonProperty("replacement")]
        public AccountcommonOverrideRolePermission Replacement { get; set; }
        /// <summary>List of permissions that replace the role's current permission set.</summary>
        [JsonProperty("target")]
        public string Target { get; set; }
    }

    /// <summary>Role definition with permissions, members, and managers.</summary>
    public class AccountcommonRole
    {
        /// <summary>Whether this is an admin role with elevated privileges.</summary>
        [JsonProperty("adminRole")]
        public bool AdminRole { get; set; }
        /// <summary>Whether this role grants access to all resources in the namespace.</summary>
        [JsonProperty("isWildcard")]
        public bool IsWildcard { get; set; }
        /// <summary>List of users who can manage this role.</summary>
        [JsonProperty("managers")]
        public List<AccountcommonRoleManager> Managers { get; set; }
        /// <summary>List of users assigned this role.</summary>
        [JsonProperty("members")]
        public List<AccountcommonRoleMember> Members { get; set; }
        /// <summary>Permissions granted by this role.</summary>
        [JsonProperty("permissions")]
        public List<AccountcommonPermission> Permissions { get; set; }
        /// <summary>IAM role ID.</summary>
        [JsonProperty("roleId")]
        public string RoleId { get; set; }
        /// <summary>Display name of the role.</summary>
        [JsonProperty("roleName")]
        public string RoleName { get; set; }
    }

    /// <summary>User designated as a manager of a role.</summary>
    public class AccountcommonRoleManager
    {
        /// <summary>Display name of the manager.</summary>
        [JsonProperty("displayName")]
        public string DisplayName { get; set; }
        /// <summary>Namespace this manager belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>AccelByte user ID of the manager.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>User assigned to a role.</summary>
    public class AccountcommonRoleMember
    {
        /// <summary>Display name of the member.</summary>
        [JsonProperty("displayName")]
        public string DisplayName { get; set; }
        /// <summary>Namespace this member belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>AccelByte user ID of the member.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Platform user details for a linked third-party account.</summary>
    public class AccountcommonSimpleUserPlatformInfo
    {
        /// <summary>Display name on the linked platform.</summary>
        [JsonProperty("displayName")]
        public string? DisplayName { get; set; }
        /// <summary>Platform linking timestamp, in ISO 8601 (RFC 3339) format.</summary>
        [JsonProperty("linkedAt")]
        public string LinkedAt { get; set; }
        /// <summary>Namespace the linked account belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Original namespace of the account.</summary>
        [JsonProperty("originNamespace")]
        public string OriginNamespace { get; set; }
        /// <summary>Third-party platform identifier.</summary>
        [JsonProperty("platformId")]
        public string? PlatformId { get; set; }
    }

    /// <summary>SSO configuration with Google key and group-to-role mappings.</summary>
    public class AccountcommonSsoConfig
    {
        /// <summary>Can't be null, If empty, need set it as {}'</summary>
        [JsonProperty("googleKey")]
        public Dictionary<string, object> GoogleKey { get; set; }
        /// <summary>Group-to-role mapping configurations for SSO login.</summary>
        [JsonProperty("groupConfigs")]
        public List<AccountcommonGroupAndRoleMappingForUpdate> GroupConfigs { get; set; }
    }

    /// <summary>Partial update for SSO configuration.</summary>
    public class AccountcommonSsoConfigPatchReq
    {
        /// <summary>This is optional</summary>
        [JsonProperty("googleKey")]
        public Dictionary<string, object>? GoogleKey { get; set; }
        /// <summary>Updated group-to-role mapping configurations.</summary>
        [JsonProperty("groupConfigs")]
        public List<AccountcommonGroupAndRoleMappingForPatch>? GroupConfigs { get; set; }
    }

    public class AccountcommonStudioDomainResponse
    {
        /// <summary>Verification code. Only set while the domain is pending and the code has not expired.</summary>
        [JsonProperty("code")]
        public string? Code { get; set; }
        /// <summary>Time the domain was added.</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Domain in lower-case ASCII (punycode) form.</summary>
        [JsonProperty("domain")]
        public string Domain { get; set; }
        /// <summary>Time the verification code expires.</summary>
        [JsonProperty("expiresAt")]
        public string? ExpiresAt { get; set; }
        /// <summary>Time of the last DNS check.</summary>
        [JsonProperty("lastCheckAt")]
        public string? LastCheckAt { get; set; }
        /// <summary>Result of the last DNS check.</summary>
        [JsonProperty("lastCheckResult")]
        public AccountcommonStudioDomainResponseLastCheckResult? LastCheckResult { get; set; }
        /// <summary>Result of the verification attempt.</summary>
        [JsonProperty("message")]
        public string? Message { get; set; }
        /// <summary>SSO settings of the domain.</summary>
        [JsonProperty("ssoDomains")]
        public List<AccountcommonStudioDomainSSOResponse> SsoDomains { get; set; }
        /// <summary>Verification status of the domain.</summary>
        [JsonProperty("status")]
        public AccountcommonStudioDomainResponseStatus Status { get; set; }
        /// <summary>Namespace of the studio that claims the domain. Only set in the list of all studios.</summary>
        [JsonProperty("studioNamespace")]
        public string? StudioNamespace { get; set; }
        /// <summary>Name of the DNS TXT record to add. Only set while the domain is pending and the code has not expired.</summary>
        [JsonProperty("txtRecordName")]
        public string? TxtRecordName { get; set; }
        /// <summary>Value of the DNS TXT record to add. Only set while the domain is pending and the code has not expired.</summary>
        [JsonProperty("txtRecordValue")]
        public string? TxtRecordValue { get; set; }
        /// <summary>Time the domain was last updated.</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>Time the domain was verified.</summary>
        [JsonProperty("verifiedAt")]
        public string? VerifiedAt { get; set; }
        /// <summary>User ID that verified the domain, or system when the periodic check verified it.</summary>
        [JsonProperty("verifiedBy")]
        public string? VerifiedBy { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum AccountcommonStudioDomainResponseLastCheckResult
    {
        [EnumMember(Value = "found")]
        Found,
        [EnumMember(Value = "lookup_error")]
        Lookuperror,
        [EnumMember(Value = "not_found")]
        Notfound
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum AccountcommonStudioDomainResponseStatus
    {
        [EnumMember(Value = "expired")]
        Expired,
        [EnumMember(Value = "pending")]
        Pending,
        [EnumMember(Value = "verified")]
        Verified
    }

    public class AccountcommonStudioDomainsResponse
    {
        /// <summary>List of studio domains.</summary>
        [JsonProperty("data")]
        public List<AccountcommonStudioDomainResponse> Data { get; set; }
        /// <summary>Pagination links.</summary>
        [JsonProperty("paging")]
        public AccountcommonPagination? Paging { get; set; }
    }

    public class AccountcommonStudioDomainSSOResponse
    {
        /// <summary>Platform ID of the SSO setting.</summary>
        [JsonProperty("platformId")]
        public string PlatformId { get; set; }
        /// <summary>Default role ID given to a person who joins the studio through SSO. Empty means no role.</summary>
        [JsonProperty("roleId")]
        public string RoleId { get; set; }
        /// <summary>Namespaces the default role applies to.</summary>
        [JsonProperty("roleNamespaces")]
        public List<string> RoleNamespaces { get; set; }
    }

    public class AccountcommonStudioSSODomainResponse
    {
        /// <summary>Time the setting was created.</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Verified domain of the studio.</summary>
        [JsonProperty("domain")]
        public string Domain { get; set; }
        /// <summary>Platform ID of the SSO setting.</summary>
        [JsonProperty("platformId")]
        public string PlatformId { get; set; }
        /// <summary>Default role ID given to a person who joins the studio through SSO. Empty means no role.</summary>
        [JsonProperty("roleId")]
        public string RoleId { get; set; }
        /// <summary>Namespaces the default role applies to.</summary>
        [JsonProperty("roleNamespaces")]
        public List<string> RoleNamespaces { get; set; }
        /// <summary>Time the setting was last updated.</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    public class AccountcommonStudioSSODomainsResponse
    {
        /// <summary>List of SSO settings.</summary>
        [JsonProperty("data")]
        public List<AccountcommonStudioSSODomainResponse> Data { get; set; }
    }

    /// <summary>Tag associated with a namespace.</summary>
    public class AccountcommonTagResponse
    {
        /// <summary>Tag creation timestamp, in ISO 8601 (RFC 3339) format.</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Unique identifier for the tag.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Namespace the tag belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Display name of the tag.</summary>
        [JsonProperty("tagName")]
        public string TagName { get; set; }
        /// <summary>Timestamp when the tag was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    /// <summary>Paginated list of tags.</summary>
    public class AccountcommonTagsGetResponse
    {
        /// <summary>List of tag entries.</summary>
        [JsonProperty("data")]
        public List<AccountcommonTagResponse> Data { get; set; }
        [JsonProperty("paging")]
        public AccountcommonPagination Paging { get; set; }
    }

    /// <summary>User profile and platform account information.</summary>
    public class AccountcommonUserInformation
    {
        /// <summary>Country code. Format: ISO 3166-1 alpha-2.</summary>
        [JsonProperty("country")]
        public string? Country { get; set; }
        /// <summary>Display name shown to other users.</summary>
        [JsonProperty("displayName")]
        public string? DisplayName { get; set; }
        /// <summary>List of email addresses associated with the account.</summary>
        [JsonProperty("emailAddresses")]
        public List<string> EmailAddresses { get; set; }
        /// <summary>Phone number associated with the account.</summary>
        [JsonProperty("phoneNumber")]
        public string? PhoneNumber { get; set; }
        /// <summary>List of linked third-party platform accounts.</summary>
        [JsonProperty("platformUsers")]
        public List<AccountcommonPlatformUserInformation> PlatformUsers { get; set; }
        /// <summary>Unique display name distinct across the namespace.</summary>
        [JsonProperty("uniqueDisplayName")]
        public string? UniqueDisplayName { get; set; }
        /// <summary>Login username for the account.</summary>
        [JsonProperty("username")]
        public string? Username { get; set; }
        /// <summary>Xbox user identifier for the linked Xbox account.</summary>
        [JsonProperty("xboxUserId")]
        public string? XboxUserId { get; set; }
    }

    /// <summary>Linked platform account details for a user.</summary>
    public class AccountcommonUserLinkedPlatform
    {
        /// <summary>Account group the linked platform belongs to.</summary>
        [JsonProperty("accountGroup")]
        public string AccountGroup { get; set; }
        /// <summary>Display name on the linked platform.</summary>
        [JsonProperty("displayName")]
        public string? DisplayName { get; set; }
        /// <summary>Email address on the linked platform.</summary>
        [JsonProperty("emailAddress")]
        public string? EmailAddress { get; set; }
        /// <summary>Platform linking timestamp, in ISO 8601 (RFC 3339) format.</summary>
        [JsonProperty("linkedAt")]
        public string LinkedAt { get; set; }
        /// <summary>Namespace the linked account belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Original namespace of the account.</summary>
        [JsonProperty("originNamespace")]
        public string OriginNamespace { get; set; }
        /// <summary>Third-party platform identifier.</summary>
        [JsonProperty("platformId")]
        public string? PlatformId { get; set; }
        /// <summary>User identifier on the third-party platform.</summary>
        [JsonProperty("platformUserId")]
        public string? PlatformUserId { get; set; }
        /// <summary>AccelByte user ID.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
        /// <summary>Xbox user identifier for the linked Xbox account.</summary>
        [JsonProperty("xuid")]
        public string? Xuid { get; set; }
    }

    /// <summary>List of linked platform accounts for a user.</summary>
    public class AccountcommonUserLinkedPlatformsResponse
    {
        /// <summary>List of linked platform account entries.</summary>
        [JsonProperty("data")]
        public List<AccountcommonUserLinkedPlatform> Data { get; set; }
        [JsonProperty("paging")]
        public AccountcommonPagination Paging { get; set; }
    }

    /// <summary>Platform and user identity information for a linked account.</summary>
    public class AccountcommonUserPlatformInfo
    {
        /// <summary>Third-party platform identifier.</summary>
        [JsonProperty("platformId")]
        public string PlatformId { get; set; }
        /// <summary>User identifier on the third-party platform.</summary>
        [JsonProperty("platformUserId")]
        public string PlatformUserId { get; set; }
        /// <summary>AccelByte user ID.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Map of user IDs to their linked platform accounts.</summary>
    public class AccountcommonUserPlatforms
    {
        /// <summary>Mapping of user IDs to platform account lists.</summary>
        [JsonProperty("userIdPlatforms")]
        public List<AccountcommonUserPlatformInfo> UserIdPlatforms { get; set; }
    }

    /// <summary>User with their linked platform account details.</summary>
    public class AccountcommonUserWithLinkedPlatformAccounts
    {
        /// <summary>Display name of the user.</summary>
        [JsonProperty("displayName")]
        public string DisplayName { get; set; }
        /// <summary>Email address of the user.</summary>
        [JsonProperty("emailAddress")]
        public string EmailAddress { get; set; }
        /// <summary>List of linked platform accounts.</summary>
        [JsonProperty("linkedPlatforms")]
        public List<AccountcommonPlatformAccount> LinkedPlatforms { get; set; }
        /// <summary>Namespace the user belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Unique display name distinct across the namespace.</summary>
        [JsonProperty("uniqueDisplayName")]
        public string UniqueDisplayName { get; set; }
        /// <summary>AccelByte user ID.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>User with their linked platform account details.</summary>
    public class AccountcommonUserWithPlatformAccounts
    {
        /// <summary>List of linked platform accounts.</summary>
        [JsonProperty("linkedPlatforms")]
        public List<AccountcommonPlatformAccount> LinkedPlatforms { get; set; }
        /// <summary>Namespace the user belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>AccelByte user ID.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Bloom filter parameters for probabilistic set membership testing.</summary>
    public class BloomFilterJSON
    {
        /// <summary>Bit array encoding the Bloom filter state.</summary>
        [JsonProperty("bits")]
        public List<ulong> Bits { get; set; }
        /// <summary>Number of hash functions used by the filter.</summary>
        [JsonProperty("k")]
        public long K { get; set; }
        /// <summary>Total number of bits in the filter.</summary>
        [JsonProperty("m")]
        public long M { get; set; }
    }

    /// <summary>OAuth 2.0 client creation request.</summary>
    public class ClientmodelClientCreationV3Request
    {
        /// <summary>Allowed audiences for tokens issued to this client.</summary>
        [JsonProperty("audiences")]
        public List<string> Audiences { get; set; }
        /// <summary>Base URI of the client application.</summary>
        [JsonProperty("baseUri")]
        public string BaseUri { get; set; }
        /// <summary>OAuth client ID.</summary>
        [JsonProperty("clientId")]
        public string ClientId { get; set; }
        /// <summary>Human-readable name for the client.</summary>
        [JsonProperty("clientName")]
        public string ClientName { get; set; }
        /// <summary>Permissions granted to this client.</summary>
        [JsonProperty("clientPermissions")]
        public List<AccountcommonPermission>? ClientPermissions { get; set; }
        /// <summary>Target platform for this client.</summary>
        [JsonProperty("clientPlatform")]
        public string ClientPlatform { get; set; }
        /// <summary>Whether this client is deletable.</summary>
        [JsonProperty("deletable")]
        public bool? Deletable { get; set; }
        /// <summary>Length 0~1024</summary>
        [JsonProperty("description")]
        public string Description { get; set; }
        /// <summary>Module-level permissions for this client.</summary>
        [JsonProperty("modulePermissions")]
        public List<AccountcommonClientModulePermission>? ModulePermissions { get; set; }
        /// <summary>Namespace the client belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Min value 1 second, max value 86400 seconds</summary>
        [JsonProperty("oauthAccessTokenExpiration")]
        public int? OauthAccessTokenExpiration { get; set; }
        /// <summary>Valid time unit: SECONDS, MINUTES, or HOURS</summary>
        [JsonProperty("oauthAccessTokenExpirationTimeUnit")]
        public string? OauthAccessTokenExpirationTimeUnit { get; set; }
        /// <summary>OAuth client type. Valid values: Confidential, Public.</summary>
        [JsonProperty("oauthClientType")]
        public ClientmodelClientCreationV3RequestOauthClientType OauthClientType { get; set; }
        /// <summary>Min value 1 seconds, max value 2592000 seconds</summary>
        [JsonProperty("oauthRefreshTokenExpiration")]
        public int? OauthRefreshTokenExpiration { get; set; }
        /// <summary>Valid time unit: SECONDS, MINUTES, HOURS or DAYS</summary>
        [JsonProperty("oauthRefreshTokenExpirationTimeUnit")]
        public string? OauthRefreshTokenExpirationTimeUnit { get; set; }
        /// <summary>Allowed redirect URI for OAuth callbacks.</summary>
        [JsonProperty("redirectUri")]
        public string RedirectUri { get; set; }
        /// <summary>OAuth scopes this client can request.</summary>
        [JsonProperty("scopes")]
        public List<string>? Scopes { get; set; }
        /// <summary>Client secret for confidential clients.</summary>
        [JsonProperty("secret")]
        public string Secret { get; set; }
        /// <summary>Exempt this client from login queue</summary>
        [JsonProperty("skipLoginQueue")]
        public bool SkipLoginQueue { get; set; }
        /// <summary>Whether two-factor authentication is required for this client.</summary>
        [JsonProperty("twoFactorEnabled")]
        public bool? TwoFactorEnabled { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ClientmodelClientCreationV3RequestOauthClientType
    {
        [EnumMember(Value = "Confidential")]
        Confidential,
        [EnumMember(Value = "Public")]
        Public
    }

    /// <summary>Batch update request for OAuth clients.</summary>
    public class ClientmodelClientsUpdateRequest
    {
        /// <summary>Required and max count is 50</summary>
        [JsonProperty("clientIds")]
        public List<string> ClientIds { get; set; }
        [JsonProperty("clientUpdateRequest")]
        public ClientmodelClientUpdateV3Request ClientUpdateRequest { get; set; }
    }

    /// <summary>List of OAuth client entries.</summary>
    public class ClientmodelClientsV3Response
    {
        /// <summary>List of OAuth client details.</summary>
        [JsonProperty("data")]
        public List<ClientmodelClientV3Response> Data { get; set; }
        [JsonProperty("paging")]
        public AccountcommonPagination Paging { get; set; }
    }

    /// <summary>Template defining default values and required fields for OAuth client creation.</summary>
    public class ClientmodelClientTemplate
    {
        /// <summary>Permissions required for the client template.</summary>
        [JsonProperty("basicRequiredPermissions")]
        public List<AccountcommonClientModulePermission> BasicRequiredPermissions { get; set; }
        /// <summary>Default field values applied when creating a client from this template.</summary>
        [JsonProperty("defaultValues")]
        public List<ClientmodelDefaultFieldValue> DefaultValues { get; set; }
        /// <summary>Human-readable description of the client template.</summary>
        [JsonProperty("description")]
        public string Description { get; set; }
        /// <summary>Unique identifier for the template.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        [JsonProperty("package")]
        public string Package { get; set; }
        /// <summary>Fields required when creating a client from this template.</summary>
        [JsonProperty("requiredFields")]
        public List<string> RequiredFields { get; set; }
        /// <summary>Template type category.</summary>
        [JsonProperty("type")]
        public string Type { get; set; }
    }

    /// <summary>OAuth 2.0 client update request.</summary>
    public class ClientmodelClientUpdateV3Request
    {
        /// <summary>Allowed audiences for tokens issued to this client.</summary>
        [JsonProperty("audiences")]
        public List<string>? Audiences { get; set; }
        /// <summary>Base URI of the client application.</summary>
        [JsonProperty("baseUri")]
        public string? BaseUri { get; set; }
        /// <summary>Updated human-readable name for the client.</summary>
        [JsonProperty("clientName")]
        public string? ClientName { get; set; }
        /// <summary>Updated permissions granted to this client.</summary>
        [JsonProperty("clientPermissions")]
        public List<AccountcommonPermission>? ClientPermissions { get; set; }
        /// <summary>Target platform for this client.</summary>
        [JsonProperty("clientPlatform")]
        public string ClientPlatform { get; set; }
        /// <summary>Whether this client is deletable.</summary>
        [JsonProperty("deletable")]
        public bool? Deletable { get; set; }
        /// <summary>Length 0~1024</summary>
        [JsonProperty("description")]
        public string Description { get; set; }
        /// <summary>Updated module-level permissions for this client.</summary>
        [JsonProperty("modulePermissions")]
        public List<AccountcommonClientModulePermission>? ModulePermissions { get; set; }
        /// <summary>DEPRECATED, this field is no longer used</summary>
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        /// <summary>Min value 1 second, max value 86400 seconds</summary>
        [JsonProperty("oauthAccessTokenExpiration")]
        public int? OauthAccessTokenExpiration { get; set; }
        /// <summary>Valid time unit: SECONDS, MINUTES, or HOURS. Default is SECONDS</summary>
        [JsonProperty("oauthAccessTokenExpirationTimeUnit")]
        public string? OauthAccessTokenExpirationTimeUnit { get; set; }
        /// <summary>Min value 1 seconds, max value 2592000 seconds</summary>
        [JsonProperty("oauthRefreshTokenExpiration")]
        public int? OauthRefreshTokenExpiration { get; set; }
        /// <summary>Valid time unit: SECONDS, MINUTES, HOURS or DAYS. Default is MINUTES</summary>
        [JsonProperty("oauthRefreshTokenExpirationTimeUnit")]
        public string? OauthRefreshTokenExpirationTimeUnit { get; set; }
        /// <summary>Updated redirect URI for OAuth callbacks.</summary>
        [JsonProperty("redirectUri")]
        public string? RedirectUri { get; set; }
        /// <summary>OAuth scopes this client can request.</summary>
        [JsonProperty("scopes")]
        public List<string>? Scopes { get; set; }
        /// <summary>Exempt this client from login queue</summary>
        [JsonProperty("skipLoginQueue")]
        public bool? SkipLoginQueue { get; set; }
        /// <summary>Whether two-factor authentication is required for this client.</summary>
        [JsonProperty("twoFactorEnabled")]
        public bool? TwoFactorEnabled { get; set; }
    }

    /// <summary>OAuth 2.0 client details.</summary>
    public class ClientmodelClientV3Response
    {
        /// <summary>Allowed audiences for tokens issued to this client.</summary>
        [JsonProperty("audiences")]
        public List<string> Audiences { get; set; }
        /// <summary>Base URI of the client application.</summary>
        [JsonProperty("baseUri")]
        public string BaseUri { get; set; }
        [JsonProperty("cimdUrl")]
        public string? CimdUrl { get; set; }
        /// <summary>OAuth client ID.</summary>
        [JsonProperty("clientId")]
        public string ClientId { get; set; }
        /// <summary>Human-readable name of the client.</summary>
        [JsonProperty("clientName")]
        public string ClientName { get; set; }
        /// <summary>Permissions granted to this client.</summary>
        [JsonProperty("clientPermissions")]
        public List<AccountcommonPermission> ClientPermissions { get; set; }
        /// <summary>Target platform for this client.</summary>
        [JsonProperty("clientPlatform")]
        public string ClientPlatform { get; set; }
        /// <summary>Client creation timestamp, in ISO 8601 (RFC 3339) format.</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Human-readable description of the client.</summary>
        [JsonProperty("description")]
        public string Description { get; set; }
        /// <summary>Timestamp when the client was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("modifiedAt")]
        public string ModifiedAt { get; set; }
        /// <summary>Module-level permissions for this client.</summary>
        [JsonProperty("modulePermissions")]
        public List<AccountcommonClientModulePermission>? ModulePermissions { get; set; }
        /// <summary>Namespace the client belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Access token lifetime in the configured time unit.</summary>
        [JsonProperty("oauthAccessTokenExpiration")]
        public int? OauthAccessTokenExpiration { get; set; }
        /// <summary>Time unit for the access token lifetime value.</summary>
        [JsonProperty("oauthAccessTokenExpirationTimeUnit")]
        public string? OauthAccessTokenExpirationTimeUnit { get; set; }
        /// <summary>OAuth client type. Valid values: Confidential, Public.</summary>
        [JsonProperty("oauthClientType")]
        public ClientmodelClientV3ResponseOauthClientType OauthClientType { get; set; }
        /// <summary>Refresh token lifetime in the configured time unit.</summary>
        [JsonProperty("oauthRefreshTokenExpiration")]
        public int? OauthRefreshTokenExpiration { get; set; }
        /// <summary>Time unit for the refresh token lifetime value.</summary>
        [JsonProperty("oauthRefreshTokenExpirationTimeUnit")]
        public string? OauthRefreshTokenExpirationTimeUnit { get; set; }
        /// <summary>Parent namespace for the client.</summary>
        [JsonProperty("parentNamespace")]
        public string? ParentNamespace { get; set; }
        /// <summary>Allowed redirect URI for OAuth callbacks.</summary>
        [JsonProperty("redirectUri")]
        public string RedirectUri { get; set; }
        [JsonProperty("registrationType")]
        public string? RegistrationType { get; set; }
        /// <summary>Roles assigned to this client.</summary>
        [JsonProperty("roles")]
        public List<string>? Roles { get; set; }
        /// <summary>OAuth scopes this client can request.</summary>
        [JsonProperty("scopes")]
        public List<string> Scopes { get; set; }
        /// <summary>Whether this client bypasses the login queue.</summary>
        [JsonProperty("skipLoginQueue")]
        public bool SkipLoginQueue { get; set; }
        /// <summary>Whether two-factor authentication is required for this client.</summary>
        [JsonProperty("twoFactorEnabled")]
        public bool TwoFactorEnabled { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ClientmodelClientV3ResponseOauthClientType
    {
        [EnumMember(Value = "Confidential")]
        Confidential,
        [EnumMember(Value = "Public")]
        Public
    }

    /// <summary>Default value for a named field in a client template.</summary>
    public class ClientmodelDefaultFieldValue
    {
        /// <summary>Name of the field this default value applies to.</summary>
        [JsonProperty("field")]
        public string Field { get; set; }
        [JsonProperty("value")]
        public object Value { get; set; }
    }

    public class ClientmodelDefaultFieldValueValue { }

    /// <summary>List of client permission sets.</summary>
    public class ClientmodelListClientPermissionSet
    {
        /// <summary>List of permission set entries.</summary>
        [JsonProperty("clientPermissions")]
        public List<AccountcommonClientPermissionSet> ClientPermissions { get; set; }
    }

    /// <summary>List of available client templates.</summary>
    public class ClientmodelListTemplatesResponse
    {
        /// <summary>List of client template entries.</summary>
        [JsonProperty("clientTemplates")]
        public List<ClientmodelClientTemplate> ClientTemplates { get; set; }
    }

    /// <summary>Request to upsert a list of permission modules.</summary>
    public class ClientmodelListUpsertModulesRequest
    {
        /// <summary>Permission modules to upsert.</summary>
        [JsonProperty("modules")]
        public List<ClientmodelPermissionSetUpsertRequest> Modules { get; set; }
    }

    public class ClientmodelModulePackage
    {
        [JsonProperty("moduleId")]
        public string ModuleId { get; set; }
        [JsonProperty("package")]
        public string Package { get; set; }
    }

    /// <summary>Request to delete a permission group from a module.</summary>
    public class ClientmodelPermissionSetDeleteGroupRequest
    {
        /// <summary>Unique identifier for the permission group to delete.</summary>
        [JsonProperty("groupId")]
        public string? GroupId { get; set; }
        /// <summary>Unique identifier for the module containing the group.</summary>
        [JsonProperty("moduleId")]
        public string ModuleId { get; set; }
    }

    /// <summary>Request to create or update a permission set.</summary>
    public class ClientmodelPermissionSetUpsertRequest
    {
        /// <summary>URL linking to the module permission documentation.</summary>
        [JsonProperty("docLink")]
        public string DocLink { get; set; }
        /// <summary>Permission groups in this set.</summary>
        [JsonProperty("groups")]
        public List<AccountcommonPermissionGroup> Groups { get; set; }
        /// <summary>Module name for this permission set.</summary>
        [JsonProperty("module")]
        public string Module { get; set; }
        /// <summary>Unique identifier for the module.</summary>
        [JsonProperty("moduleId")]
        public string ModuleId { get; set; }
        [JsonProperty("package")]
        public string Package { get; set; }
    }

    public class ClientmodelUpsertPermissionModulePackageRequest
    {
        [JsonProperty("data")]
        public List<ClientmodelModulePackage> Data { get; set; }
    }

    /// <summary>Request to update an OAuth client secret.</summary>
    public class ClientmodelV3ClientUpdateSecretRequest
    {
        /// <summary>New secret to replace the current client secret.</summary>
        [JsonProperty("newSecret")]
        public string NewSecret { get; set; }
    }

    /// <summary>Policy acceptance entries for a user consent submission.</summary>
    public class LegalAcceptedPoliciesRequest
    {
        /// <summary>Whether the user accepted the policy version.</summary>
        [JsonProperty("isAccepted")]
        public bool IsAccepted { get; set; }
        /// <summary>Unique identifier for the localized policy version.</summary>
        [JsonProperty("localizedPolicyVersionId")]
        public string LocalizedPolicyVersionId { get; set; }
        /// <summary>Unique identifier for the policy.</summary>
        [JsonProperty("policyId")]
        public string PolicyId { get; set; }
        /// <summary>Unique identifier for the policy version.</summary>
        [JsonProperty("policyVersionId")]
        public string PolicyVersionId { get; set; }
    }

    /// <summary>Account progression details showing identity and platform status.</summary>
    public class ModelAccountProgressionInfo
    {
        /// <summary>Display name of the account.</summary>
        [JsonProperty("displayName")]
        public string? DisplayName { get; set; }
        /// <summary>Email address of the account.</summary>
        [JsonProperty("email")]
        public string? Email { get; set; }
        /// <summary>For headlessAccount: list of all namespaces from this headless account. For currentAccount: list of all namespaces that conflict with headlessAccount</summary>
        [JsonProperty("linkedGames")]
        public List<string> LinkedGames { get; set; }
        /// <summary>Third-party platform identifier.</summary>
        [JsonProperty("platformId")]
        public string? PlatformId { get; set; }
        /// <summary>Progression data of each game account</summary>
        [JsonProperty("progressions")]
        public List<ModelProgressionInfo>? Progressions { get; set; }
        /// <summary>Unique display name distinct across the namespace.</summary>
        [JsonProperty("uniqueDisplayName")]
        public string? UniqueDisplayName { get; set; }
        /// <summary>Login username of the account.</summary>
        [JsonProperty("userName")]
        public string? UserName { get; set; }
    }

    /// <summary>Request to assign a role to a user.</summary>
    public class ModelAddUserRoleV4Request
    {
        /// <summary>Namespaces in which the role assignment is active.</summary>
        [JsonProperty("assignedNamespaces")]
        public List<string> AssignedNamespaces { get; set; }
        /// <summary>IAM role ID to assign.</summary>
        [JsonProperty("roleId")]
        public string RoleId { get; set; }
    }

    /// <summary>Batch user lookup request for admin operations.</summary>
    public class ModelAdminBulkUserRequest
    {
        /// <summary>Whether to search by publisher namespace instead of game namespace.</summary>
        [JsonProperty("findByPublisherNamespace")]
        public bool? FindByPublisherNamespace { get; set; }
        /// <summary>List of user IDs to look up.</summary>
        [JsonProperty("userIds")]
        public List<string> UserIds { get; set; }
    }

    /// <summary>Age restriction configuration update request.</summary>
    public class ModelAgeRestrictionRequest
    {
        /// <summary>Required registration age.</summary>
        [JsonProperty("ageRestriction")]
        public int AgeRestriction { get; set; }
        /// <summary>Whether age restriction is active.</summary>
        [JsonProperty("enable")]
        public bool Enable { get; set; }
    }

    /// <summary>Current age restriction configuration for the namespace.</summary>
    public class ModelAgeRestrictionResponse
    {
        /// <summary>Required registration age.</summary>
        [JsonProperty("ageRestriction")]
        public int AgeRestriction { get; set; }
        /// <summary>Whether age restriction is active.</summary>
        [JsonProperty("enable")]
        public bool Enable { get; set; }
    }

    /// <summary>Role assignment details for an assigned user.</summary>
    public class ModelAssignedUserV4Response
    {
        /// <summary>Namespaces in which the role assignment is active.</summary>
        [JsonProperty("assignedNamespaces")]
        public List<string> AssignedNamespaces { get; set; }
        /// <summary>Display name of the user.</summary>
        [JsonProperty("displayName")]
        public string DisplayName { get; set; }
        /// <summary>Email address of the user.</summary>
        [JsonProperty("email")]
        public string Email { get; set; }
        /// <summary>IAM role ID.</summary>
        [JsonProperty("roleId")]
        public string RoleId { get; set; }
        /// <summary>AccelByte user ID.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Request to assign a user to a role.</summary>
    public class ModelAssignUserV4Request
    {
        /// <summary>Namespaces in which this role assignment is active.</summary>
        [JsonProperty("assignedNamespaces")]
        public List<string> AssignedNamespaces { get; set; }
        /// <summary>User's namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>AccelByte user ID.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>TOTP authenticator setup response with secret key and provisioning URI.</summary>
    public class ModelAuthenticatorKeyResponse
    {
        /// <summary>Base32-encoded TOTP secret key.</summary>
        [JsonProperty("secretKey")]
        public string SecretKey { get; set; }
        /// <summary>OTP provisioning URI for QR code generation.</summary>
        [JsonProperty("uri")]
        public string Uri { get; set; }
    }

    /// <summary>Request to create a ban on a user.</summary>
    public class ModelBanCreateRequest
    {
        /// <summary>Ban type code.</summary>
        [JsonProperty("ban")]
        public string Ban { get; set; }
        /// <summary>Admin comment explaining the reason for the ban.</summary>
        [JsonProperty("comment")]
        public string Comment { get; set; }
        /// <summary>Timestamp when the ban expires. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("endDate")]
        public string EndDate { get; set; }
        /// <summary>Ban reason code.</summary>
        [JsonProperty("reason")]
        public string Reason { get; set; }
        /// <summary>Whether to suppress ban notification to the user.</summary>
        [JsonProperty("skipNotif")]
        public bool SkipNotif { get; set; }
    }

    /// <summary>Request to enable or disable an existing ban.</summary>
    public class ModelBanUpdateRequest
    {
        /// <summary>Whether the ban is active.</summary>
        [JsonProperty("enabled")]
        public bool Enabled { get; set; }
        /// <summary>Whether to suppress the status change notification to the user.</summary>
        [JsonProperty("skipNotif")]
        public bool SkipNotif { get; set; }
    }

    /// <summary>Request to update the account type for the specified users.</summary>
    public class ModelBulkAccountTypeUpdateRequest
    {
        /// <summary>Whether to mark the accounts as test accounts.</summary>
        [JsonProperty("testAccount")]
        public bool TestAccount { get; set; }
        /// <summary>Max userId is 100</summary>
        [JsonProperty("userIds")]
        public List<string> UserIds { get; set; }
    }

    /// <summary>Request to ban the specified users at once.</summary>
    public class ModelBulkBanCreateRequest
    {
        /// <summary>Ban type code.</summary>
        [JsonProperty("ban")]
        public string Ban { get; set; }
        /// <summary>Admin comment explaining the reason for the ban.</summary>
        [JsonProperty("comment")]
        public string Comment { get; set; }
        /// <summary>Timestamp when the ban expires. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("endDate")]
        public string EndDate { get; set; }
        /// <summary>Ban reason code.</summary>
        [JsonProperty("reason")]
        public string Reason { get; set; }
        /// <summary>Whether to suppress ban notification to the users.</summary>
        [JsonProperty("skipNotif")]
        public bool SkipNotif { get; set; }
        /// <summary>List of user IDs to ban.</summary>
        [JsonProperty("userIds")]
        public List<string> UserIds { get; set; }
    }

    /// <summary>Request to unban the specified users at once.</summary>
    public class ModelBulkUnbanCreateRequest
    {
        /// <summary>List of ban record IDs to remove.</summary>
        [JsonProperty("bans")]
        public List<ModelUserUnbanCreateRequest>? Bans { get; set; }
    }

    /// <summary>Result of an availability check for a user attribute.</summary>
    public class ModelCheckAvailabilityResponse
    {
        /// <summary>Whether the requested value is available for use.</summary>
        [JsonProperty("Accessible")]
        public bool Accessible { get; set; }
        /// <summary>Error message from the platform if the check failed.</summary>
        [JsonProperty("PlatformErrorMessage")]
        public Dictionary<string, string> PlatformErrorMessage { get; set; }
    }

    /// <summary>Request to verify whether a list of user IDs exist and are active in the namespace.</summary>
    public class ModelCheckValidUserIDRequest
    {
        /// <summary>List of user IDs to check.</summary>
        [JsonProperty("userIds")]
        public List<string> UserIds { get; set; }
    }

    /// <summary>Configuration value for a namespace setting.</summary>
    public class ModelConfigValueResponse
    {
        /// <summary>Current value of the configuration setting.</summary>
        [JsonProperty("result")]
        public Dictionary<string, object> Result { get; set; }
    }

    /// <summary>Request to update the age restriction for a country.</summary>
    public class ModelCountryAgeRestrictionV3Request
    {
        /// <summary>Required registration age.</summary>
        [JsonProperty("ageRestriction")]
        public int AgeRestriction { get; set; }
    }

    /// <summary>Request to update the country blacklist.</summary>
    public class ModelCountryBlacklistRequest
    {
        /// <summary>List of country codes to blacklist.</summary>
        [JsonProperty("blacklist")]
        public List<string> Blacklist { get; set; }
    }

    /// <summary>Current list of blocked countries for the namespace.</summary>
    public class ModelCountryBlacklistResponse
    {
        /// <summary>List of blacklisted country codes.</summary>
        [JsonProperty("blacklist")]
        public List<string> Blacklist { get; set; }
    }

    /// <summary>Country entry with code and display name.</summary>
    public class ModelCountryResponse
    {
        /// <summary>Country code. Format: ISO 3166-1 alpha-2.</summary>
        [JsonProperty("code")]
        public string Code { get; set; }
        /// <summary>Full display name of the country.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
    }

    /// <summary>Country configuration with age restriction and registration status.</summary>
    public class ModelCountryV3Response
    {
        /// <summary>Required registration age for this country.</summary>
        [JsonProperty("ageRestriction")]
        public int AgeRestriction { get; set; }
        /// <summary>Country code. Format: ISO 3166-1 alpha-2.</summary>
        [JsonProperty("countryCode")]
        public string CountryCode { get; set; }
        /// <summary>Full display name of the country.</summary>
        [JsonProperty("countryName")]
        public string CountryName { get; set; }
        /// <summary>Whether registration is active for this country.</summary>
        [JsonProperty("enable")]
        public bool Enable { get; set; }
    }

    /// <summary>Response from creating a Justice user account.</summary>
    public class ModelCreateJusticeUserResponse
    {
        /// <summary>Namespace of the newly created Justice user.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>AccelByte user ID of the created Justice user.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Cursor-based request for retrieving a page of users.</summary>
    public class ModelCursorGetUserRequest
    {
        [JsonProperty("cursor")]
        public AccountcommonQueryCursor? Cursor { get; set; }
        /// <summary>Selected field</summary>
        [JsonProperty("fields")]
        public List<string>? Fields { get; set; }
        /// <summary>Limit, 1~2000</summary>
        [JsonProperty("limit")]
        public int Limit { get; set; }
    }

    /// <summary>Paginated user list with cursor for continued retrieval.</summary>
    public class ModelCursorGetUserResponse
    {
        [JsonProperty("cursor")]
        public AccountcommonQueryCursor Cursor { get; set; }
        /// <summary>List of user entries in this page.</summary>
        [JsonProperty("data")]
        public List<object> Data { get; set; }
    }

    public class ModelCursorGetUserResponseData { }

    /// <summary>List of banned devices.</summary>
    public class ModelDeviceBannedResponse
    {
        /// <summary>List of device ban entries.</summary>
        [JsonProperty("data")]
        public List<ModelDeviceBanResponse> Data { get; set; }
        [JsonProperty("paging")]
        public AccountcommonPaginationV1 Paging { get; set; }
    }

    /// <summary>Request to apply a ban to a specific device.</summary>
    public class ModelDeviceBanRequest
    {
        /// <summary>Admin comment explaining the reason for the device ban.</summary>
        [JsonProperty("comment")]
        public string Comment { get; set; }
        /// <summary>Unique identifier for the device.</summary>
        [JsonProperty("deviceId")]
        public string DeviceId { get; set; }
        /// <summary>Device type category.</summary>
        [JsonProperty("deviceType")]
        public string DeviceType { get; set; }
        /// <summary>Whether the ban is active.</summary>
        [JsonProperty("enabled")]
        public bool Enabled { get; set; }
        /// <summary>Timestamp when the ban expires. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("endDate")]
        public string EndDate { get; set; }
        /// <summary>Supplemental metadata for the device ban.</summary>
        [JsonProperty("ext")]
        public Dictionary<string, object> Ext { get; set; }
        /// <summary>Ban reason code.</summary>
        [JsonProperty("reason")]
        public string Reason { get; set; }
    }

    /// <summary>Device ban record, including the ban type, device ID, and timestamps.</summary>
    public class ModelDeviceBanResponse
    {
        /// <summary>Unix timestamp of when the ban started.</summary>
        [JsonProperty("bannedAt")]
        public long BannedAt { get; set; }
        /// <summary>User ID of the administrator who created the ban.</summary>
        [JsonProperty("bannedBy")]
        public string BannedBy { get; set; }
        /// <summary>Admin comment explaining the reason for the device ban.</summary>
        [JsonProperty("comment")]
        public string Comment { get; set; }
        /// <summary>Unique identifier for the device.</summary>
        [JsonProperty("deviceId")]
        public string DeviceId { get; set; }
        /// <summary>Device type category.</summary>
        [JsonProperty("deviceType")]
        public string DeviceType { get; set; }
        /// <summary>Unix timestamp of when the ban ended.</summary>
        [JsonProperty("disabledAt")]
        public long DisabledAt { get; set; }
        /// <summary>Whether the ban is currently active.</summary>
        [JsonProperty("enabled")]
        public bool Enabled { get; set; }
        /// <summary>Unix timestamp when the ban expires.</summary>
        [JsonProperty("endDate")]
        public long EndDate { get; set; }
        /// <summary>Unique identifier for the ban record.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Namespace the ban applies to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Ban reason code.</summary>
        [JsonProperty("reason")]
        public string Reason { get; set; }
        /// <summary>Namespace targeted by the ban.</summary>
        [JsonProperty("targetNamespace")]
        public string TargetNamespace { get; set; }
    }

    /// <summary>List of device ban records.</summary>
    public class ModelDeviceBansResponse
    {
        /// <summary>List of device ban entries.</summary>
        [JsonProperty("data")]
        public List<ModelDeviceBanResponse> Data { get; set; }
    }

    /// <summary>Request to enable or disable a device ban.</summary>
    public class ModelDeviceBanUpdateRequest
    {
        /// <summary>Whether the ban should be active.</summary>
        [JsonProperty("enabled")]
        public bool Enabled { get; set; }
    }

    /// <summary>Device details including type, IP address, and last login.</summary>
    public class ModelDeviceResponse
    {
        [JsonProperty("ban")]
        public ModelDeviceBanResponse? Ban { get; set; }
        /// <summary>Unique identifier for the device.</summary>
        [JsonProperty("deviceId")]
        public string DeviceId { get; set; }
        /// <summary>Device type category.</summary>
        [JsonProperty("deviceType")]
        public string DeviceType { get; set; }
        /// <summary>Supplemental device metadata.</summary>
        [JsonProperty("ext")]
        public Dictionary<string, object>? Ext { get; set; }
        /// <summary>IP address of the device.</summary>
        [JsonProperty("ip")]
        public string Ip { get; set; }
        /// <summary>Unix timestamp of the last login from this device.</summary>
        [JsonProperty("lastLoginTime")]
        public long LastLoginTime { get; set; }
    }

    /// <summary>List of devices associated with a user.</summary>
    public class ModelDevicesResponse
    {
        /// <summary>List of device entries.</summary>
        [JsonProperty("devices")]
        public List<ModelDeviceResponse> Devices { get; set; }
    }

    /// <summary>Device type entry, including the type name and ban count.</summary>
    public class ModelDeviceTypeResponse
    {
        /// <summary>Device type category.</summary>
        [JsonProperty("deviceType")]
        public string DeviceType { get; set; }
    }

    /// <summary>List of device types with associated ban counts.</summary>
    public class ModelDeviceTypesResponse
    {
        /// <summary>List of device type entries.</summary>
        [JsonProperty("data")]
        public List<ModelDeviceTypeResponse> Data { get; set; }
    }

    /// <summary>User session details for a device login.</summary>
    public class ModelDeviceUserResponse
    {
        /// <summary>Supplemental session metadata.</summary>
        [JsonProperty("ext")]
        public Dictionary<string, object>? Ext { get; set; }
        /// <summary>IP address used during the login.</summary>
        [JsonProperty("ip")]
        public string Ip { get; set; }
        /// <summary>Unix timestamp of the last login from this device.</summary>
        [JsonProperty("lastLoginTime")]
        public long LastLoginTime { get; set; }
        /// <summary>Namespace the login occurred in.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>AccelByte user ID.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>List of user sessions for a device.</summary>
    public class ModelDeviceUsersResponse
    {
        /// <summary>List of user session entries.</summary>
        [JsonProperty("users")]
        public List<ModelDeviceUserResponse> Users { get; set; }
    }

    /// <summary>Request to disable a two-factor authentication factor.</summary>
    public class ModelDisableMFARequest
    {
        /// <summary>MFA factor type to disable.</summary>
        [JsonProperty("factor")]
        public string? Factor { get; set; }
        /// <summary>Current MFA token to confirm the disable operation.</summary>
        [JsonProperty("mfaToken")]
        public string? MfaToken { get; set; }
    }

    /// <summary>Request to update the email address on a user account.</summary>
    public class ModelEmailUpdateRequest
    {
        /// <summary>Email verification code sent to confirm the change.</summary>
        [JsonProperty("code")]
        public string Code { get; set; }
        /// <summary>New email address to set on the account.</summary>
        [JsonProperty("emailAddress")]
        public string EmailAddress { get; set; }
    }

    /// <summary>Two-factor authentication configuration for a user.</summary>
    public class ModelEnabledFactorsResponse
    {
        /// <summary>Default MFA factor to use when the user has not selected a factor.</summary>
        [JsonProperty("default")]
        public string Default { get; set; }
        /// <summary>List of MFA factors currently enabled for the user.</summary>
        [JsonProperty("enabled")]
        public List<string> Enabled { get; set; }
        /// <summary>Number of unused backup codes remaining.</summary>
        [JsonProperty("remainingBackupCodeCount")]
        public int? RemainingBackupCodeCount { get; set; }
    }

    /// <summary>Failed ban or unban operation entry.</summary>
    public class ModelFailedBanUnbanUser
    {
        /// <summary>Reason the ban or unban operation failed.</summary>
        [JsonProperty("reason")]
        public string Reason { get; set; }
        /// <summary>AccelByte user ID of the failed operation.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Update allowance status for a user profile field.</summary>
    public class ModelFieldUpdateAllowStatus
    {
        /// <summary>Allow value [dob, username, display_name, country]</summary>
        [JsonProperty("field")]
        public string Field { get; set; }
        /// <summary>Unix timestamp in milliseconds when editing next becomes available. Present only when the type is `limited`.</summary>
        [JsonProperty("nextAvailableEditTime")]
        public long? NextAvailableEditTime { get; set; }
        /// <summary>Seconds remaining until the user can edit this field. Present only when the type is `limited`. A value of 0 means editing is currently allowed.</summary>
        [JsonProperty("remainingTimeInSeconds")]
        public long? RemainingTimeInSeconds { get; set; }
        /// <summary>Allow value [initial_only, limited, unlimited]</summary>
        [JsonProperty("type")]
        public ModelFieldUpdateAllowStatusType Type { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelFieldUpdateAllowStatusType
    {
        [EnumMember(Value = "initial_only")]
        Initialonly,
        [EnumMember(Value = "limited")]
        Limited,
        [EnumMember(Value = "unlimited")]
        Unlimited
    }

    /// <summary>Request to send a password reset email.</summary>
    public class ModelForgotPasswordRequest
    {
        /// <summary>Email address to send the password reset link to.</summary>
        [JsonProperty("emailAddress")]
        public string EmailAddress { get; set; }
        /// <summary>Language tag for the reset email content.</summary>
        [JsonProperty("languageTag")]
        public string? LanguageTag { get; set; }
    }

    /// <summary>Response to a password reset request.</summary>
    public class ModelForgotPasswordResponse
    {
        /// <summary>Namespace of the password reset request.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
    }

    /// <summary>Request to send a password reset email without specifying a namespace.</summary>
    public class ModelForgotPasswordWithoutNamespaceRequest
    {
        /// <summary>OAuth client ID identifying the application making the request.</summary>
        [JsonProperty("clientId")]
        public string? ClientId { get; set; }
        /// <summary>Email address to send the password reset link to.</summary>
        [JsonProperty("emailAddress")]
        public string EmailAddress { get; set; }
        /// <summary>Language tag for the reset email content.</summary>
        [JsonProperty("languageTag")]
        public string? LanguageTag { get; set; }
    }

    /// <summary>Request to retrieve ban records for the specified users.</summary>
    public class ModelGetBulkUserBansRequest
    {
        /// <summary>List of user IDs to retrieve ban records for.</summary>
        [JsonProperty("bulkUserId")]
        public List<string> BulkUserId { get; set; }
    }

    /// <summary>Platform link conflict details for a headless account.</summary>
    public class ModelGetLinkHeadlessAccountConflictResponse
    {
        /// <summary>Linked account details for the current user. Present when there is no platform link conflict and the platform is not already linked.</summary>
        [JsonProperty("currentAccount")]
        public ModelAccountProgressionInfo? CurrentAccount { get; set; }
        /// <summary>Headless account details involved in the link attempt. Present when there is no platform link conflict and the platform is not already linked.</summary>
        [JsonProperty("headlessAccount")]
        public ModelAccountProgressionInfo? HeadlessAccount { get; set; }
        /// <summary>If full account already linked to this platform</summary>
        [JsonProperty("platformAlreadyLinked")]
        public bool PlatformAlreadyLinked { get; set; }
        /// <summary>Third-party platform identifier.</summary>
        [JsonProperty("platformId")]
        public string PlatformId { get; set; }
        /// <summary>If linked to this platform's other account</summary>
        [JsonProperty("platformLinkConflict")]
        public bool PlatformLinkConflict { get; set; }
    }

    /// <summary>Profile update strategy configuration for the namespace.</summary>
    public class ModelGetProfileUpdateStrategyConfigResponse
    {
        /// <summary>Map of field names to their update strategy configurations.</summary>
        [JsonProperty("data")]
        public List<ModelSimpleProfileUpdateStrategyConfigs> Data { get; set; }
    }

    /// <summary>Publisher namespace user mapping.</summary>
    public class ModelGetPublisherUserResponse
    {
        /// <summary>Publisher namespace.</summary>
        [JsonProperty("Namespace")]
        public string Namespace { get; set; }
        /// <summary>AccelByte user ID in the publisher namespace.</summary>
        [JsonProperty("UserId")]
        public string UserId { get; set; }
    }

    /// <summary>Summary of active and inactive bans for a user.</summary>
    public class ModelGetUserBanSummary
    {
        /// <summary>Number of active bans.</summary>
        [JsonProperty("activeCount")]
        public int ActiveCount { get; set; }
        /// <summary>List of ban records.</summary>
        [JsonProperty("data")]
        public List<ModelUserBanWithStatus> Data { get; set; }
        /// <summary>Number of inactive bans.</summary>
        [JsonProperty("inactiveCount")]
        public int InactiveCount { get; set; }
        /// <summary>Total number of bans.</summary>
        [JsonProperty("totalCount")]
        public int TotalCount { get; set; }
    }

    /// <summary>Paginated list of user bans.</summary>
    public class ModelGetUserBanV3Response
    {
        /// <summary>List of ban records.</summary>
        [JsonProperty("data")]
        public List<ModelUserBanResponse> Data { get; set; }
        [JsonProperty("paging")]
        public AccountcommonPagination Paging { get; set; }
    }

    /// <summary>User ID mapping across namespaces.</summary>
    public class ModelGetUserMapping
    {
        /// <summary>Target namespace for the user mapping.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>AccelByte user ID in the target namespace.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>User ID mapping across namespaces.</summary>
    public class ModelGetUserMappingV1
    {
        /// <summary>Target namespace for the user mapping.</summary>
        [JsonProperty("Namespace")]
        public string Namespace { get; set; }
        /// <summary>AccelByte user ID in the target namespace.</summary>
        [JsonProperty("UserId")]
        public string UserId { get; set; }
    }

    /// <summary>Paginated list of users.</summary>
    public class ModelGetUsersResponseWithPagination
    {
        /// <summary>List of user entries.</summary>
        [JsonProperty("data")]
        public List<ModelUserResponse> Data { get; set; }
        [JsonProperty("paging")]
        public AccountcommonPagination Paging { get; set; }
    }

    /// <summary>Validation rules for an input field, including character restrictions and length limits.</summary>
    public class ModelInputValidationConfigVersion
    {
        /// <summary>Permits all special characters.</summary>
        [JsonProperty("allowAllSpecialCharacters")]
        public bool AllowAllSpecialCharacters { get; set; }
        /// <summary>Permits digits.</summary>
        [JsonProperty("allowDigit")]
        public bool AllowDigit { get; set; }
        /// <summary>Permits letters.</summary>
        [JsonProperty("allowLetter")]
        public bool AllowLetter { get; set; }
        /// <summary>Permits spaces.</summary>
        [JsonProperty("allowSpace")]
        public bool AllowSpace { get; set; }
        /// <summary>Permits Unicode characters.</summary>
        [JsonProperty("allowUnicode")]
        public bool AllowUnicode { get; set; }
        /// <summary>Avatar URL validation configuration. When present, overrides all other validation settings.</summary>
        [JsonProperty("avatarConfig")]
        public AccountcommonAvatarConfig? AvatarConfig { get; set; }
        /// <summary>List of disallowed words.</summary>
        [JsonProperty("blockedWord")]
        public List<string> BlockedWord { get; set; }
        /// <summary>Uses a custom regex pattern instead of the standard rules.</summary>
        [JsonProperty("isCustomRegex")]
        public bool IsCustomRegex { get; set; }
        /// <summary>Letter case rule for input.</summary>
        [JsonProperty("letterCase")]
        public ModelInputValidationConfigVersionLetterCase LetterCase { get; set; }
        /// <summary>Upper limit on character length.</summary>
        [JsonProperty("maxLength")]
        public int MaxLength { get; set; }
        /// <summary>Upper limit on consecutive repeating alphanumeric characters.</summary>
        [JsonProperty("maxRepeatingAlphaNum")]
        public int MaxRepeatingAlphaNum { get; set; }
        /// <summary>Upper limit on consecutive repeating special characters.</summary>
        [JsonProperty("maxRepeatingSpecialCharacter")]
        public int MaxRepeatingSpecialCharacter { get; set; }
        /// <summary>Required count of distinct character types.</summary>
        [JsonProperty("minCharType")]
        public int MinCharType { get; set; }
        /// <summary>Required character length.</summary>
        [JsonProperty("minLength")]
        public int MinLength { get; set; }
        /// <summary>Profanity filter mode applied to input.</summary>
        [JsonProperty("profanityFilter")]
        public string? ProfanityFilter { get; set; }
        /// <summary>Regular expression pattern for custom validation.</summary>
        [JsonProperty("regex")]
        public string Regex { get; set; }
        /// <summary>Allowed positions for special characters in input.</summary>
        [JsonProperty("specialCharacterLocation")]
        public string SpecialCharacterLocation { get; set; }
        /// <summary>List of allowed special characters.</summary>
        [JsonProperty("specialCharacters")]
        public List<string> SpecialCharacters { get; set; }
        /// <summary>Configuration version number.</summary>
        [JsonProperty("version")]
        public int Version { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelInputValidationConfigVersionLetterCase
    {
        [EnumMember(Value = "any")]
        Any,
        [EnumMember(Value = "lowercase")]
        Lowercase,
        [EnumMember(Value = "mixed")]
        Mixed,
        [EnumMember(Value = "uppercase")]
        Uppercase
    }

    /// <summary>Input validation rules for a specific field, including length limits, allowed characters, and regex settings.</summary>
    public class ModelInputValidationData
    {
        /// <summary>Field name this validation applies to.</summary>
        [JsonProperty("field")]
        public string Field { get; set; }
        [JsonProperty("validation")]
        public ModelValidationDetail Validation { get; set; }
    }

    /// <summary>Public input validation configuration for a specific field.</summary>
    public class ModelInputValidationDataPublic
    {
        /// <summary>Field name this validation applies to.</summary>
        [JsonProperty("field")]
        public string Field { get; set; }
        [JsonProperty("validation")]
        public ModelValidationDetailPublic Validation { get; set; }
    }

    /// <summary>Public input validation rules and version.</summary>
    public class ModelInputValidationsPublicResponse
    {
        /// <summary>List of input validation configurations.</summary>
        [JsonProperty("data")]
        public List<ModelInputValidationDataPublic> Data { get; set; }
        /// <summary>Validation rule set version.</summary>
        [JsonProperty("version")]
        public int Version { get; set; }
    }

    /// <summary>Input validation rules and version.</summary>
    public class ModelInputValidationsResponse
    {
        /// <summary>List of input validation configurations.</summary>
        [JsonProperty("data")]
        public List<ModelInputValidationData> Data { get; set; }
        [JsonProperty("fromDefault")]
        public bool FromDefault { get; set; }
        /// <summary>Validation rule set version.</summary>
        [JsonProperty("version")]
        public int Version { get; set; }
    }

    /// <summary>Payload for updating input validation configuration.</summary>
    public class ModelInputValidationUpdatePayload
    {
        /// <summary>Field name to update validation for.</summary>
        [JsonProperty("field")]
        public string Field { get; set; }
        /// <summary>Input validation rules for a user field, including character restrictions and length limits.</summary>
        [JsonProperty("validation")]
        public Validation Validation { get; set; }
    }

    /// <summary>Internal namespace configuration for user search settings.</summary>
    public class ModelInternalConfigResponse
    {
        /// <summary>Upper limit on search query length. Queries longer than this return empty results.</summary>
        [JsonProperty("searchQueryMaxLength")]
        public int SearchQueryMaxLength { get; set; }
        /// <summary>Upper limit on search query length for email queries. Email queries longer than this return empty results.</summary>
        [JsonProperty("searchQueryMaxLengthForEmail")]
        public int SearchQueryMaxLengthForEmail { get; set; }
        /// <summary>Required search query length. Queries shorter than this return empty results.</summary>
        [JsonProperty("searchQueryMinLength")]
        public int SearchQueryMinLength { get; set; }
    }

    /// <summary>Invitation history entry for a user.</summary>
    public class ModelInvitationHistoryResponse
    {
        /// <summary>Whether the invitation has been accepted.</summary>
        [JsonProperty("accepted")]
        public bool Accepted { get; set; }
        /// <summary>Invitation creation timestamp, in ISO 8601 (RFC 3339) format.</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>User ID of the person who sent the invitation.</summary>
        [JsonProperty("inviter")]
        public string Inviter { get; set; }
        /// <summary>Namespace of the invitation.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Timestamp when the invitation was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    /// <summary>Request to invite users with role assignment.</summary>
    public class ModelInviteUserRequest
    {
        /// <summary>Namespaces in which the role assignment is active.</summary>
        [JsonProperty("assignedNamespaces")]
        public List<string> AssignedNamespaces { get; set; }
        /// <summary>List of email addresses to invite.</summary>
        [JsonProperty("emailAddresses")]
        public List<string> EmailAddresses { get; set; }
        /// <summary>Whether the invited users receive admin access.</summary>
        [JsonProperty("isAdmin")]
        public bool IsAdmin { get; set; }
        /// <summary>Whether this invitation creates a new studio namespace.</summary>
        [JsonProperty("isNewStudio")]
        public bool? IsNewStudio { get; set; }
        /// <summary>Language tag for the invitation email content.</summary>
        [JsonProperty("languageTag")]
        public string? LanguageTag { get; set; }
        /// <summary>Multi tenant studio namespace</summary>
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        /// <summary>IAM role ID to assign to the invited users.</summary>
        [JsonProperty("roleId")]
        public string? RoleId { get; set; }
    }

    /// <summary>Request to invite users by email address.</summary>
    public class ModelInviteUserRequestV3
    {
        /// <summary>List of email addresses to invite.</summary>
        [JsonProperty("emailAddresses")]
        public List<string> EmailAddresses { get; set; }
        /// <summary>Whether the invited users receive admin access.</summary>
        [JsonProperty("isAdmin")]
        public bool IsAdmin { get; set; }
        /// <summary>Language tag for the invitation email content.</summary>
        [JsonProperty("languageTag")]
        public string? LanguageTag { get; set; }
        /// <summary>DEPRECATED. multi tenant studio namespace</summary>
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        /// <summary>Roles to assign to the invited users.</summary>
        [JsonProperty("roles")]
        public List<string> Roles { get; set; }
    }

    /// <summary>Response to a user invitation request.</summary>
    public class ModelInviteUserResponse
    {
        /// <summary>List of invited user details.</summary>
        [JsonProperty("data")]
        public List<ModelUserInvitation> Data { get; set; }
    }

    /// <summary>Request to link a headless account using a one-time link code.</summary>
    public class ModelLinkHeadlessAccountRequest
    {
        /// <summary>Namespaces selected to merge from the headless account.</summary>
        [JsonProperty("chosenNamespaces")]
        public List<string> ChosenNamespaces { get; set; }
        /// <summary>One-time code to confirm the headless account link.</summary>
        [JsonProperty("oneTimeLinkCode")]
        public string OneTimeLinkCode { get; set; }
    }

    /// <summary>Paginated platform linking history.</summary>
    public class ModelLinkingHistoryResponseWithPagination
    {
        /// <summary>Publisher user id which linked to this platform account</summary>
        [JsonProperty("data")]
        public List<string> Data { get; set; }
        [JsonProperty("paging")]
        public AccountcommonPagination Paging { get; set; }
        /// <summary>Total number of linking history entries.</summary>
        [JsonProperty("totalData")]
        public int TotalData { get; set; }
    }

    /// <summary>Request to link a platform account to a user.</summary>
    public class ModelLinkPlatformAccountRequest
    {
        /// <summary>Third-party platform identifier.</summary>
        [JsonProperty("platformId")]
        public string PlatformId { get; set; }
        /// <summary>User identifier on the third-party platform.</summary>
        [JsonProperty("platformUserId")]
        public string PlatformUserId { get; set; }
    }

    /// <summary>Request to link a platform account and merge game progression.</summary>
    public class ModelLinkPlatformAccountWithProgressionRequest
    {
        /// <summary>Namespaces to merge game progression from.</summary>
        [JsonProperty("chosenNamespaces")]
        public List<string> ChosenNamespaces { get; set; }
        /// <summary>Unique identifier for the link progression request.</summary>
        [JsonProperty("requestId")]
        public string RequestId { get; set; }
    }

    public class ModelLinkRequestResponse
    {
        [JsonProperty("clientId")]
        public string ClientId { get; set; }
        [JsonProperty("conflictPublisherUserId")]
        public string? ConflictPublisherUserId { get; set; }
        [JsonProperty("conflictUserLinkedGames")]
        public List<string>? ConflictUserLinkedGames { get; set; }
        [JsonProperty("currentUserLinkedGames")]
        public List<string>? CurrentUserLinkedGames { get; set; }
        [JsonProperty("error")]
        public RestErrorResponseWithConflictedUserPlatformAccounts? Error { get; set; }
        [JsonProperty("expiration")]
        public int? Expiration { get; set; }
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        [JsonProperty("payload")]
        public Dictionary<string, object> Payload { get; set; }
        [JsonProperty("platformDisplayName")]
        public string? PlatformDisplayName { get; set; }
        [JsonProperty("platformId")]
        public string? PlatformId { get; set; }
        [JsonProperty("platformUserId")]
        public string? PlatformUserId { get; set; }
        [JsonProperty("redirectUri")]
        public string RedirectUri { get; set; }
        [JsonProperty("requestId")]
        public string RequestId { get; set; }
        /// <summary>Enum: SUCCESS, PENDING, FAILED</summary>
        [JsonProperty("status")]
        public string Status { get; set; }
        [JsonProperty("userId")]
        public string? UserId { get; set; }
    }

    /// <summary>Paginated list of users assigned to a role.</summary>
    public class ModelListAssignedUsersV4Response
    {
        /// <summary>List of assigned user entries.</summary>
        [JsonProperty("data")]
        public List<ModelAssignedUserV4Response> Data { get; set; }
        [JsonProperty("paging")]
        public AccountcommonPagination Paging { get; set; }
    }

    /// <summary>Results of a bulk ban operation.</summary>
    public class ModelListBulkUserBanResponse
    {
        /// <summary>List of ban operations that failed.</summary>
        [JsonProperty("failedBans")]
        public List<ModelFailedBanUnbanUser> FailedBans { get; set; }
        /// <summary>List of ban records successfully created.</summary>
        [JsonProperty("successBans")]
        public List<ModelUserBanResponse> SuccessBans { get; set; }
    }

    /// <summary>Bulk lookup results for user platform accounts.</summary>
    public class ModelListBulkUserPlatformsResponse
    {
        /// <summary>List of user platform account entries.</summary>
        [JsonProperty("data")]
        public List<ModelUserWithPlatformInfo> Data { get; set; }
    }

    /// <summary>Request containing a list of email addresses.</summary>
    public class ModelListEmailAddressRequest
    {
        /// <summary>List of email addresses.</summary>
        [JsonProperty("listEmailAddressRequest")]
        public List<string> ListEmailAddressRequest { get; set; }
    }

    /// <summary>Paginated list of invitation history entries.</summary>
    public class ModelListInvitationHistoriesV4Response
    {
        /// <summary>List of invitation history entries.</summary>
        [JsonProperty("data")]
        public List<ModelInvitationHistoryResponse> Data { get; set; }
        [JsonProperty("paging")]
        public AccountcommonPagination Paging { get; set; }
    }

    /// <summary>Paginated list of roles.</summary>
    public class ModelListRoleV4Response
    {
        /// <summary>List of role entries.</summary>
        [JsonProperty("data")]
        public List<ModelRoleV4Response> Data { get; set; }
        [JsonProperty("paging")]
        public AccountcommonPagination Paging { get; set; }
    }

    /// <summary>List of user profile information entries.</summary>
    public class ModelListUserInformationResult
    {
        /// <summary>List of user information entries.</summary>
        [JsonProperty("data")]
        public List<ModelUserInfoResponse> Data { get; set; }
    }

    /// <summary>Paginated list of user entries.</summary>
    public class ModelListUserResponse
    {
        /// <summary>List of user records.</summary>
        [JsonProperty("data")]
        public List<ModelUserResponse> Data { get; set; }
    }

    /// <summary>Paginated list of roles assigned to a user.</summary>
    public class ModelListUserRolesV4Response
    {
        /// <summary>List of user role records.</summary>
        [JsonProperty("data")]
        public List<ModelUserRolesV4Response> Data { get; set; }
        [JsonProperty("paging")]
        public AccountcommonPagination Paging { get; set; }
    }

    /// <summary>List of valid user IDs matching the query.</summary>
    public class ModelListValidUserIDResponse
    {
        /// <summary>Validated user ID entries.</summary>
        [JsonProperty("data")]
        public List<ModelValidUserIDResponse> Data { get; set; }
    }

    /// <summary>Request to update the login allowlist configuration.</summary>
    public class ModelLoginAllowlistRequest
    {
        /// <summary>Whether the login allowlist is active. When true, only users with the specified roles can log in.</summary>
        [JsonProperty("active")]
        public bool Active { get; set; }
        /// <summary>Role IDs permitted to log in when the allowlist is active.</summary>
        [JsonProperty("roleIds")]
        public List<string> RoleIds { get; set; }
    }

    /// <summary>Current login allowlist configuration for the namespace.</summary>
    public class ModelLoginAllowlistResponse
    {
        /// <summary>Whether the login allowlist is currently enabled.</summary>
        [JsonProperty("active")]
        public bool Active { get; set; }
        /// <summary>Namespace the allowlist configuration belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Role IDs permitted to log in when the allowlist is active.</summary>
        [JsonProperty("roleIds")]
        public List<string> RoleIds { get; set; }
    }

    /// <summary>Paginated list of login history records.</summary>
    public class ModelLoginHistoriesResponse
    {
        /// <summary>Login history entries.</summary>
        [JsonProperty("Data")]
        public List<ModelUserLoginHistoryResponse> Data { get; set; }
        [JsonProperty("Paging")]
        public AccountcommonPaginationV1 Paging { get; set; }
    }

    /// <summary>Paginated list of namespace invitation history records.</summary>
    public class ModelNamespaceInvitationHistoryUserV4Response
    {
        /// <summary>Invitation history entries.</summary>
        [JsonProperty("data")]
        public List<ModelUserInvitationHistory> Data { get; set; }
        [JsonProperty("paging")]
        public AccountcommonPagination Paging { get; set; }
    }

    /// <summary>Request to assign a role scoped to a specific namespace.</summary>
    public class ModelNamespaceRoleRequest
    {
        /// <summary>Required</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>IAM role ID.</summary>
        [JsonProperty("roleId")]
        public string RoleId { get; set; }
    }

    /// <summary>Redirect URI returned after consuming a one-time code link.</summary>
    public class ModelOneTimeCodeLinkRedirectionResponse
    {
        /// <summary>Redirect URI to navigate to after the one-time code link completes.</summary>
        [JsonProperty("redirectUri")]
        public string RedirectUri { get; set; }
    }

    /// <summary>Request to remove a specific permission from a role.</summary>
    public class ModelPermissionDeleteRequest
    {
        /// <summary>Bitmask of actions to remove (1=Create, 2=Read, 4=Update, 8=Delete).</summary>
        [JsonProperty("Action")]
        public int Action { get; set; }
        /// <summary>Permission resource string identifying the protected resource.</summary>
        [JsonProperty("Resource")]
        public string Resource { get; set; }
    }

    public class ModelPlatformDefaultsResponse
    {
        /// <summary>default OAuth scopes when no custom scopes are configured for the platform. The scopes is used for server-side token exchange or authorization url construction</summary>
        [JsonProperty("defaultScopes")]
        public List<string> DefaultScopes { get; set; }
        /// <summary>platform identifier</summary>
        [JsonProperty("platformId")]
        public string PlatformId { get; set; }
    }

    /// <summary>Request to remove a domain from a platform SSO configuration.</summary>
    public class ModelPlatformDomainDeleteRequest
    {
        /// <summary>Domain name to remove.</summary>
        [JsonProperty("domain")]
        public string Domain { get; set; }
        /// <summary>SSO groups associated with the domain to remove.</summary>
        [JsonProperty("ssoGroups")]
        public List<string> SsoGroups { get; set; }
    }

    /// <summary>Request to partially update a platform SSO domain configuration.</summary>
    public class ModelPlatformDomainPatchRequest
    {
        /// <summary>OAuth client IDs affected by this domain configuration.</summary>
        [JsonProperty("affectedClientIDs")]
        public List<string>? AffectedClientIDs { get; set; }
        /// <summary>Namespaces assigned to this domain.</summary>
        [JsonProperty("assignedNamespaces")]
        public List<string>? AssignedNamespaces { get; set; }
        /// <summary>Domain name to update.</summary>
        [JsonProperty("domain")]
        public string Domain { get; set; }
        /// <summary>IAM role ID.</summary>
        [JsonProperty("roleId")]
        public string? RoleId { get; set; }
        [JsonProperty("ssoCfg")]
        public AccountcommonSsoConfigPatchReq? SsoCfg { get; set; }
    }

    /// <summary>List of registered platform SSO domains.</summary>
    public class ModelPlatformDomainResponse
    {
        /// <summary>Registered SSO domain entries.</summary>
        [JsonProperty("registeredDomains")]
        public List<AccountcommonRegisteredDomain> RegisteredDomains { get; set; }
    }

    /// <summary>Request to replace a platform SSO domain configuration.</summary>
    public class ModelPlatformDomainUpdateRequest
    {
        /// <summary>OAuth client IDs affected by this domain configuration.</summary>
        [JsonProperty("affectedClientIDs")]
        public List<string> AffectedClientIDs { get; set; }
        /// <summary>Namespaces assigned to this domain.</summary>
        [JsonProperty("assignedNamespaces")]
        public List<string> AssignedNamespaces { get; set; }
        /// <summary>Domain name to update.</summary>
        [JsonProperty("domain")]
        public string Domain { get; set; }
        /// <summary>IAM role ID.</summary>
        [JsonProperty("roleId")]
        public string RoleId { get; set; }
        [JsonProperty("ssoCfg")]
        public AccountcommonSsoConfig? SsoCfg { get; set; }
    }

    public class ModelPlatformInviteAcceptRequest
    {
        /// <summary>List of policies the user has agreed to.</summary>
        [JsonProperty("acceptedPolicies")]
        public List<LegalAcceptedPoliciesRequest>? AcceptedPolicies { get; set; }
        /// <summary>Country code. Format: ISO 3166-1 alpha-2.</summary>
        [JsonProperty("country")]
        public string Country { get; set; }
        /// <summary>Linking token returned when the platform account is not linked to any account.</summary>
        [JsonProperty("linkingToken")]
        public string LinkingToken { get; set; }
        /// <summary>Whether the user has confirmed they meet the age requirement.</summary>
        [JsonProperty("reachMinimumAge")]
        public bool ReachMinimumAge { get; set; }
    }

    public class ModelPlatformInviteAcceptResponse
    {
        /// <summary>Redirect URI of the client that carries the authorization code and state.</summary>
        [JsonProperty("redirectUri")]
        public string RedirectUri { get; set; }
    }

    public class ModelPlatformInviteCheckRequest
    {
        /// <summary>Linking token returned when the platform account is not linked to any account.</summary>
        [JsonProperty("linkingToken")]
        public string LinkingToken { get; set; }
    }

    public class ModelPlatformInviteCheckResponse
    {
        /// <summary>Email address of the platform account. Not returned when the status is taken.</summary>
        [JsonProperty("emailAddress")]
        public string? EmailAddress { get; set; }
        /// <summary>Display name of the platform account. Not returned when the status is taken or the platform has no display name.</summary>
        [JsonProperty("platformDisplayName")]
        public string? PlatformDisplayName { get; set; }
        /// <summary>Result of the account check. Possible values: new (no account uses this email), link (an admin account uses this email and can be linked), taken (a non-admin account uses this email).</summary>
        [JsonProperty("status")]
        public string Status { get; set; }
    }

    public class ModelPlatformInviteUserRequest
    {
        /// <summary>Optional extra data attached to the invitation, as a JSON object string.</summary>
        [JsonProperty("additionalData")]
        public string? AdditionalData { get; set; }
        /// <summary>Display name of the user. When empty, the name of the platform account is used.</summary>
        [JsonProperty("displayName")]
        public string? DisplayName { get; set; }
        /// <summary>Linking token returned when the platform account is not linked to any account.</summary>
        [JsonProperty("linkingToken")]
        public string LinkingToken { get; set; }
        /// <summary>Namespace to invite the user into.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Human-readable name of the namespace.</summary>
        [JsonProperty("namespaceDisplayName")]
        public string NamespaceDisplayName { get; set; }
    }

    public class ModelPlatformInviteUserResponse
    {
        /// <summary>Email address of the invited user, taken from the platform account.</summary>
        [JsonProperty("emailAddress")]
        public string EmailAddress { get; set; }
        /// <summary>ID of the created invitation.</summary>
        [JsonProperty("invitationId")]
        public string InvitationId { get; set; }
    }

    /// <summary>Request containing platform user IDs to look up, with optional ID type qualifier.</summary>
    public class ModelPlatformUserIDRequest
    {
        /// <summary>Type qualifier for the platform user IDs. Valid values: OCULUS_APP_USER_ID.</summary>
        [JsonProperty("pidType")]
        public ModelPlatformUserIDRequestPidType? PidType { get; set; }
        /// <summary>Max length is 100, min length is 1</summary>
        [JsonProperty("platformUserIds")]
        public List<string> PlatformUserIds { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelPlatformUserIDRequestPidType
    {
        [EnumMember(Value = "OCULUS_APP_USER_ID")]
        OCULUSAPPUSERID
    }

    /// <summary>Request containing platform user IDs to look up.</summary>
    public class ModelPlatformUserIDRequestV1
    {
        /// <summary>Platform user IDs to resolve.</summary>
        [JsonProperty("platformUserIds")]
        public List<string> PlatformUserIds { get; set; }
    }

    /// <summary>Account progression summary including wallets and login history.</summary>
    public class ModelProgressionInfo
    {
        /// <summary>Unix timestamp of account creation.</summary>
        [JsonProperty("createdAt")]
        public long CreatedAt { get; set; }
        [JsonProperty("dlcs")]
        public PlatformDLCAggResponse? Dlcs { get; set; }
        /// <summary>Unix timestamp of the most recent login.</summary>
        [JsonProperty("lastLoginTime")]
        public long? LastLoginTime { get; set; }
        /// <summary>Namespace the user belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        [JsonProperty("userBan")]
        public ModelSimpleUserBan? UserBan { get; set; }
        /// <summary>Wallet balances associated with the user.</summary>
        [JsonProperty("wallets")]
        public List<PlatformWalletAggResponse>? Wallets { get; set; }
    }

    /// <summary>Request to invite a user to a namespace by email.</summary>
    public class ModelPublicInviteUserRequest
    {
        /// <summary>Optional extra data attached to the invitation.</summary>
        [JsonProperty("additionalData")]
        public string? AdditionalData { get; set; }
        /// <summary>Email address of the user to invite.</summary>
        [JsonProperty("emailAddress")]
        public string EmailAddress { get; set; }
        /// <summary>BCP 47 language tag for the invitation email locale.</summary>
        [JsonProperty("languageTag")]
        public string? LanguageTag { get; set; }
        /// <summary>Namespace to invite the user into.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Human-readable namespace name shown in the invitation email.</summary>
        [JsonProperty("namespaceDisplayName")]
        public string NamespaceDisplayName { get; set; }
        /// <summary>How the invitee proves the email address. link (default): the invitation email carries an acceptance link. code: a registration verification code is emailed instead, to be verified with PublicVerifyRegistrationCode.</summary>
        [JsonProperty("verificationMethod")]
        public ModelPublicInviteUserRequestVerificationMethod? VerificationMethod { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelPublicInviteUserRequestVerificationMethod
    {
        [EnumMember(Value = "code")]
        Code,
        [EnumMember(Value = "link")]
        Link
    }

    /// <summary>OpenID Connect UserInfo claims for the authenticated user.</summary>
    public class ModelPublicOpenIDUserInfoResponse
    {
        /// <summary>Email address of the user.</summary>
        [JsonProperty("email")]
        public string Email { get; set; }
        /// <summary>Whether the user has verified their email address.</summary>
        [JsonProperty("email_verified")]
        public bool EmailVerified { get; set; }
        /// <summary>Full name of the user.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>URL of the user profile picture.</summary>
        [JsonProperty("picture")]
        public string Picture { get; set; }
        /// <summary>Subject identifier uniquely identifying the user.</summary>
        [JsonProperty("sub")]
        public string Sub { get; set; }
    }

    /// <summary>Public configuration details for a third-party platform integration.</summary>
    public class ModelPublicThirdPartyPlatformInfo
    {
        /// <summary>Unique identifier for the platform application.</summary>
        [JsonProperty("AppId")]
        public string AppId { get; set; }
        /// <summary>OAuth client ID for the platform integration.</summary>
        [JsonProperty("ClientId")]
        public string ClientId { get; set; }
        /// <summary>Deployment environment for the platform integration.</summary>
        [JsonProperty("Environment")]
        public string Environment { get; set; }
        /// <summary>Whether this platform integration is currently active.</summary>
        [JsonProperty("IsActive")]
        public bool IsActive { get; set; }
        /// <summary>URL of the platform logo image.</summary>
        [JsonProperty("LogoURL")]
        public string? LogoURL { get; set; }
        /// <summary>Third-party platform identifier.</summary>
        [JsonProperty("PlatformId")]
        public string PlatformId { get; set; }
        /// <summary>Display name of the third-party platform.</summary>
        [JsonProperty("PlatformName")]
        public string PlatformName { get; set; }
        /// <summary>Token authentication method used by the platform.</summary>
        [JsonProperty("TokenAuthenticationType")]
        public string TokenAuthenticationType { get; set; }
    }

    /// <summary>Public profile information for a user.</summary>
    public class ModelPublicUserInformation
    {
        /// <summary>Account creation timestamp, in ISO 8601 (RFC 3339) format.</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Display name shown in the UI and friend lists.</summary>
        [JsonProperty("displayName")]
        public string DisplayName { get; set; }
        /// <summary>Namespace the user belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Unique display name that distinguishes the user from others with the same display name.</summary>
        [JsonProperty("uniqueDisplayName")]
        public string? UniqueDisplayName { get; set; }
        /// <summary>AccelByte user ID.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
        /// <summary>Login username for the user.</summary>
        [JsonProperty("userName")]
        public string UserName { get; set; }
        /// <summary>Platform accounts linked to this user.</summary>
        [JsonProperty("userPlatformInfos")]
        public List<ModelUserPlatformInfo>? UserPlatformInfos { get; set; }
    }

    /// <summary>Paginated list of public user profiles.</summary>
    public class ModelPublicUserInformationResponse
    {
        /// <summary>Public user profile entries.</summary>
        [JsonProperty("data")]
        public List<ModelPublicUserInformation> Data { get; set; }
        [JsonProperty("paging")]
        public AccountcommonPagination Paging { get; set; }
    }

    /// <summary>Request to update public profile fields for the authenticated user.</summary>
    public class ModelPublicUserUpdateRequest
    {
        /// <summary>URL of the user profile avatar image.</summary>
        [JsonProperty("avatarUrl")]
        public string? AvatarUrl { get; set; }
        /// <summary>ISO 3166-1 alpha-2 country code.</summary>
        [JsonProperty("country")]
        public string? Country { get; set; }
        /// <summary>User date of birth. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("dateOfBirth")]
        public string? DateOfBirth { get; set; }
        /// <summary>Display name shown in the UI and friend lists.</summary>
        [JsonProperty("displayName")]
        public string? DisplayName { get; set; }
        /// <summary>BCP 47 language tag for the user preferred locale.</summary>
        [JsonProperty("languageTag")]
        public string? LanguageTag { get; set; }
        /// <summary>Unique display name that distinguishes the user from others with the same display name.</summary>
        [JsonProperty("uniqueDisplayName")]
        public string? UniqueDisplayName { get; set; }
        /// <summary>Login username for the user.</summary>
        [JsonProperty("userName")]
        public string? UserName { get; set; }
    }

    public class ModelReAuthRequest
    {
        /// <summary>OAuth client ID associated with the link request.</summary>
        [JsonProperty("client_id")]
        public string ClientId { get; set; }
        /// <summary>User ID of the conflicting publisher account.</summary>
        [JsonProperty("conflict_publisher_user_id")]
        public string? ConflictPublisherUserId { get; set; }
        /// <summary>Games linked to the conflicting user account.</summary>
        [JsonProperty("conflict_user_linked_games")]
        public List<string>? ConflictUserLinkedGames { get; set; }
        /// <summary>Games linked to the current user account.</summary>
        [JsonProperty("current_user_linked_games")]
        public List<string>? CurrentUserLinkedGames { get; set; }
        [JsonProperty("error")]
        public RestErrorResponseWithConflictedUserPlatformAccounts? Error { get; set; }
        /// <summary>Link request lifetime in seconds.</summary>
        [JsonProperty("expiration")]
        public int? Expiration { get; set; }
        /// <summary>Namespace the link request belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Name of the linking operation.</summary>
        [JsonProperty("operation_name")]
        public string OperationName { get; set; }
        /// <summary>Supplemental data for the link request.</summary>
        [JsonProperty("payload")]
        public Dictionary<string, object> Payload { get; set; }
        /// <summary>User display name on the third-party platform.</summary>
        [JsonProperty("platformDisplayName")]
        public string? PlatformDisplayName { get; set; }
        /// <summary>Third-party platform identifier.</summary>
        [JsonProperty("platformID")]
        public string? PlatformID { get; set; }
        /// <summary>User identifier on the third-party platform.</summary>
        [JsonProperty("platform_user_id")]
        public string? PlatformUserId { get; set; }
        /// <summary>Redirect URI used after the linking flow completes.</summary>
        [JsonProperty("redirect_uri")]
        public string RedirectUri { get; set; }
        /// <summary>OAuth refresh token for the linked session.</summary>
        [JsonProperty("refreshToken")]
        public string? RefreshToken { get; set; }
        /// <summary>Unique identifier for this link request.</summary>
        [JsonProperty("request_id")]
        public string RequestId { get; set; }
        /// <summary>Current status of the link request.</summary>
        [JsonProperty("status")]
        public string Status { get; set; }
        /// <summary>AccelByte user ID initiating the link.</summary>
        [JsonProperty("userID")]
        public string? UserID { get; set; }
    }

    /// <summary>Request to remove a role from a user in specified namespaces.</summary>
    public class ModelRemoveUserRoleV4Request
    {
        /// <summary>Namespaces to remove the role from.</summary>
        [JsonProperty("assignedNamespaces")]
        public List<string> AssignedNamespaces { get; set; }
        /// <summary>IAM role ID.</summary>
        [JsonProperty("roleId")]
        public string RoleId { get; set; }
    }

    /// <summary>Request to set a new password using a verification code.</summary>
    public class ModelResetPasswordRequest
    {
        /// <summary>For tracking which client this request comes from</summary>
        [JsonProperty("clientId")]
        public string? ClientId { get; set; }
        /// <summary>Verification code sent to the user for password reset.</summary>
        [JsonProperty("code")]
        public string Code { get; set; }
        /// <summary>Email address of the account to reset.</summary>
        [JsonProperty("emailAddress")]
        public string EmailAddress { get; set; }
        /// <summary>BCP 47 language tag for the response locale.</summary>
        [JsonProperty("languageTag")]
        public string? LanguageTag { get; set; }
        /// <summary>New password to set for the account.</summary>
        [JsonProperty("newPassword")]
        public string NewPassword { get; set; }
    }

    /// <summary>Request to revoke all active sessions for a user.</summary>
    public class ModelRevokeUserV4Request
    {
        /// <summary>Namespace the user belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>AccelByte user ID.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Indicates whether a role has admin privileges.</summary>
    public class ModelRoleAdminStatusResponse
    {
        /// <summary>Whether the role grants admin privileges.</summary>
        [JsonProperty("adminRole")]
        public bool AdminRole { get; set; }
    }

    /// <summary>Request to create a new role with permissions, managers, and members.</summary>
    public class ModelRoleCreateV3Request
    {
        /// <summary>Whether this role grants admin privileges.</summary>
        [JsonProperty("adminRole")]
        public bool AdminRole { get; set; }
        /// <summary>Whether the role is deletable. Defaults to true when not specified.</summary>
        [JsonProperty("deletable")]
        public bool? Deletable { get; set; }
        /// <summary>Whether this is a wildcard role that grants access to all resources.</summary>
        [JsonProperty("isWildcard")]
        public bool IsWildcard { get; set; }
        /// <summary>Users allowed to manage this role.</summary>
        [JsonProperty("managers")]
        public List<AccountcommonRoleManager> Managers { get; set; }
        /// <summary>Users assigned to this role.</summary>
        [JsonProperty("members")]
        public List<AccountcommonRoleMember> Members { get; set; }
        /// <summary>Permissions granted by this role.</summary>
        [JsonProperty("permissions")]
        public List<AccountcommonPermission> Permissions { get; set; }
        /// <summary>Display name for the role.</summary>
        [JsonProperty("roleName")]
        public string RoleName { get; set; }
    }

    /// <summary>Paginated list of managers assigned to a role.</summary>
    public class ModelRoleManagersResponses
    {
        /// <summary>Role manager entries.</summary>
        [JsonProperty("data")]
        public List<AccountcommonRoleManager> Data { get; set; }
        [JsonProperty("paging")]
        public AccountcommonPagination Paging { get; set; }
    }

    /// <summary>Paginated list of members assigned to a role.</summary>
    public class ModelRoleMembersResponse
    {
        /// <summary>Role member entries.</summary>
        [JsonProperty("data")]
        public List<AccountcommonRoleMember> Data { get; set; }
        [JsonProperty("paging")]
        public AccountcommonPagination Paging { get; set; }
    }

    /// <summary>Paginated list of role names.</summary>
    public class ModelRoleNamesResponse
    {
        /// <summary>Role name entries.</summary>
        [JsonProperty("data")]
        public List<string> Data { get; set; }
        [JsonProperty("paging")]
        public AccountcommonPagination Paging { get; set; }
    }

    /// <summary>Role permission override configuration for a namespace or identity.</summary>
    public class ModelRoleOverrideResponse
    {
        /// <summary>Whether the override is currently in effect.</summary>
        [JsonProperty("active")]
        public bool Active { get; set; }
        /// <summary>Permissions added on top of the base role.</summary>
        [JsonProperty("additions")]
        public List<AccountcommonOverrideRolePermission> Additions { get; set; }
        /// <summary>Override creation timestamp, in ISO 8601 (RFC 3339) format.</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        /// <summary>Permissions removed from the base role.</summary>
        [JsonProperty("exclusions")]
        public List<AccountcommonOverrideRolePermission> Exclusions { get; set; }
        /// <summary>Identity the override applies to.</summary>
        [JsonProperty("identity")]
        public string Identity { get; set; }
        /// <summary>Namespace the override belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Permissions that replace specific base role permissions.</summary>
        [JsonProperty("overrides")]
        public List<AccountcommonOverrideRolePermission> Overrides { get; set; }
        /// <summary>Permissions that fully replace base role permissions.</summary>
        [JsonProperty("replacements")]
        public List<AccountcommonReplaceRolePermission> Replacements { get; set; }
        /// <summary>Timestamp when the override was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
    }

    /// <summary>Original permissions before any role overrides.</summary>
    public class ModelRoleOverrideSourceResponse
    {
        /// <summary>Base role permissions.</summary>
        [JsonProperty("permissions")]
        public List<AccountcommonOverrideRolePermission> Permissions { get; set; }
    }

    /// <summary>Request to toggle a role override on or off.</summary>
    public class ModelRoleOverrideStatsUpdateRequest
    {
        /// <summary>Whether the override should be active.</summary>
        [JsonProperty("active")]
        public bool Active { get; set; }
    }

    /// <summary>Request to update role permission overrides.</summary>
    public class ModelRoleOverrideUpdateRequest
    {
        /// <summary>Permissions to add on top of the base role.</summary>
        [JsonProperty("additions")]
        public List<AccountcommonOverrideRolePermission> Additions { get; set; }
        /// <summary>Permissions to remove from the base role.</summary>
        [JsonProperty("exclusions")]
        public List<AccountcommonOverrideRolePermission> Exclusions { get; set; }
        /// <summary>Permissions that replace specific base role permissions.</summary>
        [JsonProperty("overrides")]
        public List<AccountcommonOverrideRolePermission> Overrides { get; set; }
        /// <summary>Permissions that fully replace base role permissions.</summary>
        [JsonProperty("replacements")]
        public List<AccountcommonReplaceRolePermission> Replacements { get; set; }
    }

    /// <summary>Permissions granted by a role.</summary>
    public class ModelRolePermissionResponse
    {
        /// <summary>Permission entries assigned to the role.</summary>
        [JsonProperty("permissions")]
        public List<AccountcommonPermissionV1> Permissions { get; set; }
    }

    /// <summary>Role details including permissions and configuration flags.</summary>
    public class ModelRoleResponse
    {
        /// <summary>Whether this role grants admin privileges.</summary>
        [JsonProperty("adminRole")]
        public bool AdminRole { get; set; }
        /// <summary>Whether this is a wildcard role that grants access to all resources.</summary>
        [JsonProperty("isWildcard")]
        public bool IsWildcard { get; set; }
        /// <summary>Permissions granted by this role.</summary>
        [JsonProperty("permissions")]
        public List<AccountcommonPermission> Permissions { get; set; }
        /// <summary>IAM role ID.</summary>
        [JsonProperty("roleId")]
        public string RoleId { get; set; }
        /// <summary>Display name of the role.</summary>
        [JsonProperty("roleName")]
        public string RoleName { get; set; }
    }

    /// <summary>Role details including permissions and configuration flags.</summary>
    public class ModelRoleResponseV1
    {
        /// <summary>Whether this is a wildcard role that grants access to all resources.</summary>
        [JsonProperty("IsWildcard")]
        public bool IsWildcard { get; set; }
        /// <summary>Permissions granted by this role.</summary>
        [JsonProperty("Permissions")]
        public List<AccountcommonPermissionV1> Permissions { get; set; }
        /// <summary>IAM role ID.</summary>
        [JsonProperty("RoleId")]
        public string RoleId { get; set; }
        /// <summary>Display name of the role.</summary>
        [JsonProperty("RoleName")]
        public string RoleName { get; set; }
    }

    /// <summary>Role details including permissions and the list of managers.</summary>
    public class ModelRoleResponseWithManagers
    {
        /// <summary>Whether this role grants admin privileges.</summary>
        [JsonProperty("adminRole")]
        public bool AdminRole { get; set; }
        /// <summary>Whether this is a wildcard role that grants access to all resources.</summary>
        [JsonProperty("isWildcard")]
        public bool IsWildcard { get; set; }
        /// <summary>Users who manage this role.</summary>
        [JsonProperty("managers")]
        public List<AccountcommonRoleManager> Managers { get; set; }
        /// <summary>Permissions granted by this role.</summary>
        [JsonProperty("permissions")]
        public List<AccountcommonPermission> Permissions { get; set; }
        /// <summary>IAM role ID.</summary>
        [JsonProperty("roleId")]
        public string RoleId { get; set; }
        /// <summary>Display name of the role.</summary>
        [JsonProperty("roleName")]
        public string RoleName { get; set; }
    }

    /// <summary>Paginated list of roles with their managers.</summary>
    public class ModelRoleResponseWithManagersAndPagination
    {
        /// <summary>Role entries including manager information.</summary>
        [JsonProperty("data")]
        public List<ModelRoleResponseWithManagers> Data { get; set; }
        [JsonProperty("paging")]
        public AccountcommonPagination Paging { get; set; }
    }

    /// <summary>Request to update a role name and configuration flags.</summary>
    public class ModelRoleUpdateRequest
    {
        /// <summary>Whether the role is deletable.</summary>
        [JsonProperty("deletable")]
        public bool? Deletable { get; set; }
        /// <summary>Whether this is a wildcard role that grants access to all resources.</summary>
        [JsonProperty("isWildcard")]
        public bool IsWildcard { get; set; }
        /// <summary>Display name for the role.</summary>
        [JsonProperty("roleName")]
        public string RoleName { get; set; }
    }

    /// <summary>Request to create or update a role.</summary>
    public class ModelRoleV4Request
    {
        /// <summary>Whether this role grants admin privileges. Defaults to false when not specified.</summary>
        [JsonProperty("adminRole")]
        public bool AdminRole { get; set; }
        /// <summary>Whether the role is deletable.</summary>
        [JsonProperty("deletable")]
        public bool? Deletable { get; set; }
        /// <summary>Whether this is a wildcard role that grants access to all resources. Defaults to false when not specified.</summary>
        [JsonProperty("isWildcard")]
        public bool IsWildcard { get; set; }
        /// <summary>Display name for the role.</summary>
        [JsonProperty("roleName")]
        public string RoleName { get; set; }
    }

    /// <summary>Role details including permissions and configuration flags.</summary>
    public class ModelRoleV4Response
    {
        /// <summary>Whether this role grants admin privileges.</summary>
        [JsonProperty("adminRole")]
        public bool AdminRole { get; set; }
        /// <summary>Whether this is a wildcard role that grants access to all resources.</summary>
        [JsonProperty("isWildcard")]
        public bool IsWildcard { get; set; }
        /// <summary>Permissions granted by this role.</summary>
        [JsonProperty("permissions")]
        public List<AccountcommonPermission> Permissions { get; set; }
        /// <summary>IAM role ID.</summary>
        [JsonProperty("roleId")]
        public string RoleId { get; set; }
        /// <summary>Display name of the role.</summary>
        [JsonProperty("roleName")]
        public string RoleName { get; set; }
    }

    /// <summary>Paginated user search results.</summary>
    public class ModelSearchUsersResponseWithPagination
    {
        /// <summary>Matching user records.</summary>
        [JsonProperty("data")]
        public List<ModelUserResponse> Data { get; set; }
        [JsonProperty("paging")]
        public AccountcommonPagination Paging { get; set; }
        /// <summary>Total number of matching users across all pages.</summary>
        [JsonProperty("totalData")]
        public int TotalData { get; set; }
    }

    /// <summary>Request to send a verification code to confirm a new user registration.</summary>
    public class ModelSendRegisterVerificationCodeRequest
    {
        /// <summary>Email address to send the verification code to.</summary>
        [JsonProperty("emailAddress")]
        public string EmailAddress { get; set; }
        /// <summary>BCP 47 language tag for the verification email locale.</summary>
        [JsonProperty("languageTag")]
        public string? LanguageTag { get; set; }
    }

    /// <summary>Request to send a verification code to the user email address.</summary>
    public class ModelSendVerificationCodeRequest
    {
        /// <summary>OAuth client ID of the login website. Optional. When forwarding the code request: the login website of the client's studio is used when the upgrade token is not found or expired. For a forgot password code: the client tells the login website of the link only when it is of the publisher or of the user's own studio, otherwise the website of the user's namespace is used.</summary>
        [JsonProperty("clientId")]
        public string? ClientId { get; set; }
        /// <summary>Purpose of the verification code, used to select the email template.</summary>
        [JsonProperty("context")]
        public string? Context { get; set; }
        /// <summary>Email address to send the verification code to.</summary>
        [JsonProperty("emailAddress")]
        public string EmailAddress { get; set; }
        /// <summary>BCP 47 language tag for the verification email locale.</summary>
        [JsonProperty("languageTag")]
        public string? LanguageTag { get; set; }
        /// <summary>Required when forwarding the code request.</summary>
        [JsonProperty("upgradeToken")]
        public string? UpgradeToken { get; set; }
    }

    /// <summary>Request to send a verification link to the user email address.</summary>
    public class ModelSendVerificationLinkRequest
    {
        /// <summary>BCP 47 language tag for the verification email locale.</summary>
        [JsonProperty("languageTag")]
        public string? LanguageTag { get; set; }
    }

    /// <summary>Profile field update strategy with allowed frequency and timing constraints.</summary>
    public class ModelSimpleProfileUpdateStrategyConfigs
    {
        /// <summary>Applies only when type is `limited`.</summary>
        [JsonProperty("config")]
        public AccountcommonProfileUpdateConfig? Config { get; set; }
        /// <summary>Strategy creation timestamp, in ISO 8601 (RFC 3339) format.</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Allow value [dob, username, display_name, country]</summary>
        [JsonProperty("field")]
        public string Field { get; set; }
        /// <summary>Update frequency strategy. Valid values: initial_only, limited, unlimited.</summary>
        [JsonProperty("type")]
        public ModelSimpleProfileUpdateStrategyConfigsType Type { get; set; }
        /// <summary>Timestamp when the strategy was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelSimpleProfileUpdateStrategyConfigsType
    {
        [EnumMember(Value = "initial_only")]
        Initialonly,
        [EnumMember(Value = "limited")]
        Limited,
        [EnumMember(Value = "unlimited")]
        Unlimited
    }

    /// <summary>Summary of a ban applied to a user.</summary>
    public class ModelSimpleUserBan
    {
        /// <summary>Ban type identifier.</summary>
        [JsonProperty("ban")]
        public string Ban { get; set; }
        /// <summary>Unix timestamp when the ban expires.</summary>
        [JsonProperty("endDate")]
        public long EndDate { get; set; }
    }

    /// <summary>Credentials and connection configuration for an SSO platform integration.</summary>
    public class ModelSSOPlatformCredentialRequest
    {
        /// <summary>Assertion Consumer Service URL that receives SAML responses.</summary>
        [JsonProperty("acsUrl")]
        public string AcsUrl { get; set; }
        /// <summary>API key for authenticating with the SSO provider.</summary>
        [JsonProperty("apiKey")]
        public string ApiKey { get; set; }
        /// <summary>Application ID registered with the SSO provider.</summary>
        [JsonProperty("appId")]
        public string AppId { get; set; }
        /// <summary>URL of the identity provider federation metadata document.</summary>
        [JsonProperty("federationMetadataUrl")]
        public string FederationMetadataUrl { get; set; }
        /// <summary>Whether this SSO integration is currently active.</summary>
        [JsonProperty("isActive")]
        public bool? IsActive { get; set; }
        /// <summary>URI to redirect the user to after SSO authentication.</summary>
        [JsonProperty("redirectUri")]
        public string RedirectUri { get; set; }
        /// <summary>Client secret for authenticating with the SSO provider.</summary>
        [JsonProperty("secret")]
        public string Secret { get; set; }
        /// <summary>SSO sign-on URL for initiating authentication.</summary>
        [JsonProperty("ssoUrl")]
        public string SsoUrl { get; set; }
    }

    /// <summary>SSO platform integration credentials and configuration.</summary>
    public class ModelSSOPlatformCredentialResponse
    {
        /// <summary>Assertion Consumer Service URL that receives SAML responses.</summary>
        [JsonProperty("acsUrl")]
        public string AcsUrl { get; set; }
        /// <summary>Application ID registered with the SSO provider.</summary>
        [JsonProperty("appId")]
        public string AppId { get; set; }
        /// <summary>URL of the identity provider federation metadata document.</summary>
        [JsonProperty("federationMetadataUrl")]
        public string FederationMetadataUrl { get; set; }
        /// <summary>Whether this SSO integration is currently active.</summary>
        [JsonProperty("isActive")]
        public bool IsActive { get; set; }
        /// <summary>Namespace the integration belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Third-party platform identifier.</summary>
        [JsonProperty("platformId")]
        public string PlatformId { get; set; }
        /// <summary>URI to redirect the user to after SSO authentication.</summary>
        [JsonProperty("redirectUri")]
        public string RedirectUri { get; set; }
        /// <summary>Client secret for authenticating with the SSO provider.</summary>
        [JsonProperty("secret")]
        public string Secret { get; set; }
        /// <summary>SSO sign-on URL for initiating authentication.</summary>
        [JsonProperty("ssoUrl")]
        public string SsoUrl { get; set; }
        /// <summary>First few characters of key</summary>
        [JsonProperty("truncatedApiKey")]
        public string TruncatedApiKey { get; set; }
    }

    public class ModelStudioDomainCreateRequest
    {
        /// <summary>Domain to claim, e.g. example.com. An internationalized domain is accepted in Unicode or punycode form.</summary>
        [JsonProperty("domain")]
        public string Domain { get; set; }
    }

    public class ModelStudioSSODomainCreateRequest
    {
        /// <summary>Verified domain of the studio, e.g. example.com.</summary>
        [JsonProperty("domain")]
        public string Domain { get; set; }
        /// <summary>Platform ID to set up SSO for.</summary>
        [JsonProperty("platformId")]
        public string PlatformId { get; set; }
        /// <summary>Default role ID given to a person who joins the studio through SSO: Studio Admin, Game Admin or View Only. Empty means no role.</summary>
        [JsonProperty("roleId")]
        public string RoleId { get; set; }
        /// <summary>Game namespaces of the studio the default role applies to, required for Game Admin and View Only. Studio Admin always applies to the studio namespace and {studio}-, so the field can be empty or hold only those. Must be empty when roleId is empty.</summary>
        [JsonProperty("roleNamespaces")]
        public List<string> RoleNamespaces { get; set; }
    }

    public class ModelStudioSSODomainUpdateRequest
    {
        /// <summary>Default role ID given to a person who joins the studio through SSO: Studio Admin, Game Admin or View Only. Empty means no role.</summary>
        [JsonProperty("roleId")]
        public string RoleId { get; set; }
        /// <summary>Game namespaces of the studio the default role applies to, required for Game Admin and View Only. Studio Admin always applies to the studio namespace and {studio}-, so the field can be empty or hold only those. Must be empty when roleId is empty.</summary>
        [JsonProperty("roleNamespaces")]
        public List<string> RoleNamespaces { get; set; }
    }

    /// <summary>Request to create a new user tag.</summary>
    public class ModelTagCreateRequest
    {
        /// <summary>Name of the tag to create.</summary>
        [JsonProperty("tagName")]
        public string TagName { get; set; }
    }

    /// <summary>Details of a user tag.</summary>
    public class ModelTagDetail
    {
        /// <summary>Unique identifier for the tag.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Name of the tag.</summary>
        [JsonProperty("tagName")]
        public string? TagName { get; set; }
    }

    /// <summary>Request to rename a user tag.</summary>
    public class ModelTagUpdateRequest
    {
        /// <summary>New name for the tag.</summary>
        [JsonProperty("tagName")]
        public string TagName { get; set; }
    }

    /// <summary>Platform credentials and endpoints for a third-party login integration.</summary>
    public class ModelThirdPartyLoginPlatformCredentialRequest
    {
        /// <summary>Assertion Consumer Service URL where the identity provider redirects with its authentication response.</summary>
        [JsonProperty("ACSURL")]
        public string ACSURL { get; set; }
        /// <summary>AWS region where the Cognito user pool resides.</summary>
        [JsonProperty("AWSCognitoRegion")]
        public string AWSCognitoRegion { get; set; }
        /// <summary>AWSCognitoUserPool is aws cognito user pool id</summary>
        [JsonProperty("AWSCognitoUserPool")]
        public string AWSCognitoUserPool { get; set; }
        /// <summary>Allowed clients that can show this login method</summary>
        [JsonProperty("AllowedClients")]
        public List<string>? AllowedClients { get; set; }
        /// <summary>Application ID registered with the third-party platform.</summary>
        [JsonProperty("AppId")]
        public string AppId { get; set; }
        /// <summary>Allowlist of platform application IDs permitted to authenticate into this namespace. Accepted only for a platform that authenticates its ticket against an application ID, which today means steam alone, and only while EnableMultipleAppIds is true - where it must be non-empty and must contain AppId.</summary>
        [JsonProperty("AppIds")]
        public List<string>? AppIds { get; set; }
        /// <summary>Authorization URL for obtaining an authorization code from the third-party platform.</summary>
        [JsonProperty("AuthorizationEndpoint")]
        public string AuthorizationEndpoint { get; set; }
        /// <summary>OAuth client ID for the third-party platform.</summary>
        [JsonProperty("ClientId")]
        public string ClientId { get; set; }
        /// <summary>Specify which string fields need set empty value.</summary>
        [JsonProperty("EmptyStrFieldList")]
        public List<string>? EmptyStrFieldList { get; set; }
        /// <summary>Whether this credential accepts more than one platform application ID. Can be enabled only for a platform that authenticates its ticket against one, which today means steam alone. While false the namespace authenticates against AppId alone.</summary>
        [JsonProperty("EnableMultipleAppIds")]
        public bool? EnableMultipleAppIds { get; set; }
        /// <summary>A flag indicates whether enable server license validation</summary>
        [JsonProperty("EnableServerLicenseValidation")]
        public bool? EnableServerLicenseValidation { get; set; }
        /// <summary>Deployment environment for the platform integration.</summary>
        [JsonProperty("Environment")]
        public string Environment { get; set; }
        /// <summary>Arbitrary JSON metadata. Not interpreted by IAM and has no schema; max 5120 bytes once serialized, otherwise 400. Replaces the stored object entirely: omit to leave it unchanged, send {} to clear it. To change one key, read the credential first and send the merged object back, otherwise keys written by another client are dropped. Example: {'appIdNames':{'480':'Main','730':'Demo'}}</summary>
        [JsonProperty("Ext")]
        public Dictionary<string, object>? Ext { get; set; }
        /// <summary>URL of the identity provider federation metadata used to establish a trust relationship.</summary>
        [JsonProperty("FederationMetadataURL")]
        public string FederationMetadataURL { get; set; }
        /// <summary>Whether this integration uses the generic OAuth/OpenID Connect flow.</summary>
        [JsonProperty("GenericOauthFlow")]
        public bool GenericOauthFlow { get; set; }
        /// <summary>A flag indicates whether need to include puid in access token claim</summary>
        [JsonProperty("IncludePUID")]
        public bool? IncludePUID { get; set; }
        /// <summary>Whether this platform integration is currently active.</summary>
        [JsonProperty("IsActive")]
        public bool? IsActive { get; set; }
        /// <summary>Issuer of 3rd party identity provider. Used for generic oauth flow.</summary>
        [JsonProperty("Issuer")]
        public string Issuer { get; set; }
        /// <summary>JWKS URL for validating the third-party user ID token.</summary>
        [JsonProperty("JWKSEndpoint")]
        public string JWKSEndpoint { get; set; }
        /// <summary>Apple key id</summary>
        [JsonProperty("KeyID")]
        public string KeyID { get; set; }
        /// <summary>Login method logo url</summary>
        [JsonProperty("LogoURL")]
        public string? LogoURL { get; set; }
        /// <summary>JSON object containing credentials for Netflix platform integration.</summary>
        [JsonProperty("NetflixCertificates")]
        public AccountcommonNetflixCertificates NetflixCertificates { get; set; }
        /// <summary>Organization ID for the third-party platform account.</summary>
        [JsonProperty("OrganizationId")]
        public string OrganizationId { get; set; }
        /// <summary>Display name of the third-party platform.</summary>
        [JsonProperty("PlatformName")]
        public string PlatformName { get; set; }
        /// <summary>Private key used to decrypt JWT token</summary>
        [JsonProperty("PrivateKey")]
        public string? PrivateKey { get; set; }
        /// <summary>URI to redirect the user to after third-party authentication.</summary>
        [JsonProperty("RedirectUri")]
        public string RedirectUri { get; set; }
        /// <summary>Domains allowed to create users and grant roles.</summary>
        [JsonProperty("RegisteredDomains")]
        public List<AccountcommonRegisteredDomain> RegisteredDomains { get; set; }
        /// <summary>Xbox relying party</summary>
        [JsonProperty("RelyingParty")]
        public string? RelyingParty { get; set; }
        /// <summary>Sandbox environment identifier for the platform integration.</summary>
        [JsonProperty("SandboxId")]
        public string? SandboxId { get; set; }
        /// <summary>Client secret for authenticating with the third-party platform.</summary>
        [JsonProperty("Secret")]
        public string Secret { get; set; }
        /// <summary>Apple team id</summary>
        [JsonProperty("TeamID")]
        public string TeamID { get; set; }
        /// <summary>Token type used to authenticate the third-party user in the generic OAuth flow. Valid values: idToken, code, bearerToken.</summary>
        [JsonProperty("TokenAuthenticationType")]
        public ModelThirdPartyLoginPlatformCredentialRequestTokenAuthenticationType TokenAuthenticationType { get; set; }
        /// <summary>JSON object mapping how to retrieve values from ID token claims or userinfo responses. Allowed fields: userIdentity, name, email, avatarUrl.</summary>
        [JsonProperty("TokenClaimsMapping")]
        public Dictionary<string, string>? TokenClaimsMapping { get; set; }
        /// <summary>URL used to exchange an authorization code for a token.</summary>
        [JsonProperty("TokenEndpoint")]
        public string TokenEndpoint { get; set; }
        /// <summary>URL used to retrieve the third-party user profile using their access token.</summary>
        [JsonProperty("UserInfoEndpoint")]
        public string UserInfoEndpoint { get; set; }
        /// <summary>HTTP method used to call the user info URL.</summary>
        [JsonProperty("UserInfoHTTPMethod")]
        public string UserInfoHTTPMethod { get; set; }
        /// <summary>Google Admin Console service account key for Google Workspace integration.</summary>
        [JsonProperty("googleAdminConsoleKey")]
        public string? GoogleAdminConsoleKey { get; set; }
        /// <summary>Scopes for generic OAuth Authorization code flow. Default is [openid, profile, email]</summary>
        [JsonProperty("scopes")]
        public List<string>? Scopes { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelThirdPartyLoginPlatformCredentialRequestTokenAuthenticationType
    {
        [EnumMember(Value = "idToken")]
        IdToken,
        [EnumMember(Value = "code")]
        Code,
        [EnumMember(Value = "bearerToken")]
        BearerToken
    }

    /// <summary>Platform credentials and endpoints for a third-party login integration.</summary>
    public class ModelThirdPartyLoginPlatformCredentialResponse
    {
        /// <summary>Assertion Consumer Service URL where the identity provider redirects with its authentication response.</summary>
        [JsonProperty("ACSURL")]
        public string ACSURL { get; set; }
        /// <summary>AWS region where the Cognito user pool resides.</summary>
        [JsonProperty("AWSCognitoRegion")]
        public string AWSCognitoRegion { get; set; }
        /// <summary>AWSCognitoUserPool is aws cognito user pool id</summary>
        [JsonProperty("AWSCognitoUserPool")]
        public string AWSCognitoUserPool { get; set; }
        /// <summary>Allowed clients that can show this login method</summary>
        [JsonProperty("AllowedClients")]
        public List<string>? AllowedClients { get; set; }
        /// <summary>Application ID registered with the third-party platform.</summary>
        [JsonProperty("AppId")]
        public string AppId { get; set; }
        /// <summary>Allowlist of platform application IDs permitted to authenticate into this namespace, honoured only while EnableMultipleAppIds is true. Set only for a platform that authenticates its ticket against an application ID, which today means steam alone.</summary>
        [JsonProperty("AppIds")]
        public List<string>? AppIds { get; set; }
        /// <summary>Authorization URL for obtaining an authorization code from the third-party platform.</summary>
        [JsonProperty("AuthorizationEndpoint")]
        public string? AuthorizationEndpoint { get; set; }
        /// <summary>OAuth client ID for the third-party platform.</summary>
        [JsonProperty("ClientId")]
        public string ClientId { get; set; }
        /// <summary>Whether this credential accepts more than one platform application ID. Only a platform that authenticates its ticket against one can enable it, which today means steam alone.</summary>
        [JsonProperty("EnableMultipleAppIds")]
        public bool EnableMultipleAppIds { get; set; }
        /// <summary>A flag indicates whether enable server license validation, only available on ps5, ps4, xbl</summary>
        [JsonProperty("EnableServerLicenseValidation")]
        public bool EnableServerLicenseValidation { get; set; }
        /// <summary>Deployment environment for the platform integration.</summary>
        [JsonProperty("Environment")]
        public string Environment { get; set; }
        /// <summary>Arbitrary JSON metadata, returned as stored and omitted when never set. Not interpreted by IAM and has no schema; may contain keys written by other clients, so check presence and type before reading. Example: {'appIdNames':{'480':'Main','730':'Demo'}}</summary>
        [JsonProperty("Ext")]
        public Dictionary<string, object>? Ext { get; set; }
        /// <summary>URL of the identity provider federation metadata used to establish a trust relationship.</summary>
        [JsonProperty("FederationMetadataURL")]
        public string FederationMetadataURL { get; set; }
        /// <summary>Whether this integration uses the generic OAuth/OpenID Connect flow.</summary>
        [JsonProperty("GenericOauthFlow")]
        public bool GenericOauthFlow { get; set; }
        /// <summary>A flag indicates whether need to include puid in access token claim</summary>
        [JsonProperty("IncludePUID")]
        public bool? IncludePUID { get; set; }
        /// <summary>Whether this platform integration is currently active.</summary>
        [JsonProperty("IsActive")]
        public bool IsActive { get; set; }
        /// <summary>Issuer of 3rd party identity provider. Used for generic oauth flow.</summary>
        [JsonProperty("Issuer")]
        public string Issuer { get; set; }
        /// <summary>JWKS URL for validating the third-party user ID token.</summary>
        [JsonProperty("JWKSEndpoint")]
        public string JWKSEndpoint { get; set; }
        /// <summary>Key identifier used for token signing.</summary>
        [JsonProperty("KeyID")]
        public string KeyID { get; set; }
        /// <summary>Login method logo url</summary>
        [JsonProperty("LogoURL")]
        public string? LogoURL { get; set; }
        /// <summary>Namespace the integration belongs to.</summary>
        [JsonProperty("Namespace")]
        public string Namespace { get; set; }
        /// <summary>JSON object containing credentials for Netflix platform integration.</summary>
        [JsonProperty("NetflixCertificates")]
        public AccountcommonNetflixCertificates? NetflixCertificates { get; set; }
        /// <summary>Organization ID for the third-party platform account.</summary>
        [JsonProperty("OrganizationId")]
        public string OrganizationId { get; set; }
        /// <summary>Third-party platform identifier.</summary>
        [JsonProperty("PlatformId")]
        public string PlatformId { get; set; }
        /// <summary>Display name of the third-party platform.</summary>
        [JsonProperty("PlatformName")]
        public string PlatformName { get; set; }
        /// <summary>Private key used to decrypt JWT token</summary>
        [JsonProperty("PrivateKey")]
        public string? PrivateKey { get; set; }
        /// <summary>URI to redirect the user to after third-party authentication.</summary>
        [JsonProperty("RedirectUri")]
        public string RedirectUri { get; set; }
        /// <summary>Xbox relying party</summary>
        [JsonProperty("RelyingParty")]
        public string? RelyingParty { get; set; }
        /// <summary>Sandbox environment identifier for the platform integration.</summary>
        [JsonProperty("SandboxId")]
        public string? SandboxId { get; set; }
        /// <summary>Client secret for authenticating with the third-party platform.</summary>
        [JsonProperty("Secret")]
        public string Secret { get; set; }
        /// <summary>Team ID for Apple developer account integration.</summary>
        [JsonProperty("TeamID")]
        public string TeamID { get; set; }
        /// <summary>Token type used to authenticate the third-party user in the generic OAuth flow. Valid values: idToken, code, bearerToken.</summary>
        [JsonProperty("TokenAuthenticationType")]
        public ModelThirdPartyLoginPlatformCredentialResponseTokenAuthenticationType TokenAuthenticationType { get; set; }
        /// <summary>JSON object mapping how to retrieve values from ID token claims or userinfo responses for the generic OAuth flow.</summary>
        [JsonProperty("TokenClaimsMapping")]
        public Dictionary<string, string>? TokenClaimsMapping { get; set; }
        /// <summary>URL used to exchange an authorization code for a token.</summary>
        [JsonProperty("TokenEndpoint")]
        public string? TokenEndpoint { get; set; }
        /// <summary>URL used to retrieve the third-party user profile using their access token.</summary>
        [JsonProperty("UserInfoEndpoint")]
        public string? UserInfoEndpoint { get; set; }
        /// <summary>HTTP method used to call the user info URL.</summary>
        [JsonProperty("UserInfoHTTPMethod")]
        public string? UserInfoHTTPMethod { get; set; }
        /// <summary>Domains allowed to create users and grant roles.</summary>
        [JsonProperty("registeredDomains")]
        public List<AccountcommonRegisteredDomain>? RegisteredDomains { get; set; }
        /// <summary>Scopes for generic OAuth Authorization code flow</summary>
        [JsonProperty("scopes")]
        public List<string>? Scopes { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelThirdPartyLoginPlatformCredentialResponseTokenAuthenticationType
    {
        [EnumMember(Value = "idToken")]
        IdToken,
        [EnumMember(Value = "code")]
        Code,
        [EnumMember(Value = "bearerToken")]
        BearerToken
    }

    /// <summary>Status of a third-party platform account link for a token.</summary>
    public class ModelTokenThirdPartyLinkStatusResponse
    {
        /// <summary>Whether the third-party account is currently linked.</summary>
        [JsonProperty("linked")]
        public bool Linked { get; set; }
        /// <summary>Access token from the third-party platform.</summary>
        [JsonProperty("platformToken")]
        public string? PlatformToken { get; set; }
        /// <summary>Sandbox environment identifier for the platform integration.</summary>
        [JsonProperty("sandboxId")]
        public string? SandboxId { get; set; }
    }

    /// <summary>Request to update the profile field update strategy configuration.</summary>
    public class ModelUpdateProfileUpdateStrategyConfigRequest
    {
        /// <summary>Applies only when type is `limited`.</summary>
        [JsonProperty("config")]
        public AccountcommonProfileUpdateConfig? Config { get; set; }
        /// <summary>Update frequency strategy. Valid values: initial_only, limited, unlimited.</summary>
        [JsonProperty("type")]
        public ModelUpdateProfileUpdateStrategyConfigRequestType? Type { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelUpdateProfileUpdateStrategyConfigRequestType
    {
        [EnumMember(Value = "initial_only")]
        Initialonly,
        [EnumMember(Value = "limited")]
        Limited,
        [EnumMember(Value = "unlimited")]
        Unlimited
    }

    /// <summary>Request to update the deletion status of a user account.</summary>
    public class ModelUpdateUserDeletionStatusRequest
    {
        /// <summary>Unix timestamp for the scheduled account deletion.</summary>
        [JsonProperty("deletionDate")]
        public long? DeletionDate { get; set; }
        /// <summary>Whether account deletion has been scheduled.</summary>
        [JsonProperty("enabled")]
        public bool Enabled { get; set; }
    }

    /// <summary>Request to enable or disable a user account.</summary>
    public class ModelUpdateUserStatusRequest
    {
        /// <summary>Whether the account should be active and able to log in.</summary>
        [JsonProperty("enabled")]
        public bool Enabled { get; set; }
        /// <summary>Reason for changing the account status.</summary>
        [JsonProperty("reason")]
        public string? Reason { get; set; }
    }

    /// <summary>Request to upgrade a headless account by adding an email and password.</summary>
    public class ModelUpgradeHeadlessAccountV3Request
    {
        /// <summary>New email address</summary>
        [JsonProperty("emailAddress")]
        public string EmailAddress { get; set; }
        /// <summary>New password</summary>
        [JsonProperty("password")]
        public string Password { get; set; }
    }

    /// <summary>Request to upgrade a headless account with full profile information and a verification code.</summary>
    public class ModelUpgradeHeadlessAccountWithVerificationCodeRequest
    {
        /// <summary>Verification code sent to the email address.</summary>
        [JsonProperty("code")]
        public string Code { get; set; }
        /// <summary>ISO 3166-1 alpha-2 country code.</summary>
        [JsonProperty("country")]
        public string? Country { get; set; }
        /// <summary>User date of birth. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("dateOfBirth")]
        public string? DateOfBirth { get; set; }
        /// <summary>Display name shown in the UI and friend lists.</summary>
        [JsonProperty("displayName")]
        public string? DisplayName { get; set; }
        /// <summary>Email address to associate with the upgraded account.</summary>
        [JsonProperty("emailAddress")]
        public string EmailAddress { get; set; }
        /// <summary>Password to set for the upgraded account.</summary>
        [JsonProperty("password")]
        public string Password { get; set; }
        /// <summary>Unique display name that distinguishes the user from others with the same display name.</summary>
        [JsonProperty("uniqueDisplayName")]
        public string? UniqueDisplayName { get; set; }
        /// <summary>When true, validates the request without making changes.</summary>
        [JsonProperty("validateOnly")]
        public bool? ValidateOnly { get; set; }
    }

    /// <summary>Active ban record for a user account, including the ban type and duration.</summary>
    public class ModelUserActiveBanResponse
    {
        /// <summary>Ban type identifier.</summary>
        [JsonProperty("ban")]
        public string Ban { get; set; }
        /// <summary>Ban record ID.</summary>
        [JsonProperty("banId")]
        public string BanId { get; set; }
        /// <summary>Timestamp when the ban expires. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("endDate")]
        public string EndDate { get; set; }
        /// <summary>Namespace the ban applies to.</summary>
        [JsonProperty("targetedNamespace")]
        public string TargetedNamespace { get; set; }
    }

    /// <summary>Ban record for a user including status and duration.</summary>
    public class ModelUserBanResponse
    {
        /// <summary>Ban type identifier.</summary>
        [JsonProperty("ban")]
        public string Ban { get; set; }
        /// <summary>Ban record ID.</summary>
        [JsonProperty("banId")]
        public string BanId { get; set; }
        [JsonProperty("bannedBy")]
        public AccountcommonBannedBy BannedBy { get; set; }
        /// <summary>Internal note explaining the reason for the ban.</summary>
        [JsonProperty("comment")]
        public string Comment { get; set; }
        /// <summary>Ban creation timestamp, in ISO 8601 (RFC 3339) format.</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Ban disable timestamp, in ISO 8601 (RFC 3339) format.</summary>
        [JsonProperty("disabledDate")]
        public string DisabledDate { get; set; }
        /// <summary>Whether the ban is currently active.</summary>
        [JsonProperty("enabled")]
        public bool Enabled { get; set; }
        /// <summary>Timestamp when the ban expires. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("endDate")]
        public string EndDate { get; set; }
        /// <summary>Namespace the ban applies to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Ban reason shown to the user.</summary>
        [JsonProperty("reason")]
        public string Reason { get; set; }
        /// <summary>AccelByte user ID.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Ban record for a user with current active status.</summary>
    public class ModelUserBanWithStatus
    {
        /// <summary>Whether the ban is currently in effect.</summary>
        [JsonProperty("active")]
        public bool Active { get; set; }
        /// <summary>Ban type identifier.</summary>
        [JsonProperty("ban")]
        public string Ban { get; set; }
        /// <summary>Ban record ID.</summary>
        [JsonProperty("banId")]
        public string BanId { get; set; }
        [JsonProperty("bannedBy")]
        public AccountcommonBannedBy BannedBy { get; set; }
        /// <summary>Internal note explaining the reason for the ban.</summary>
        [JsonProperty("comment")]
        public string Comment { get; set; }
        /// <summary>Ban creation timestamp, in ISO 8601 (RFC 3339) format.</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Ban disable timestamp, in ISO 8601 (RFC 3339) format.</summary>
        [JsonProperty("disabledDate")]
        public string DisabledDate { get; set; }
        /// <summary>Whether the ban record is active.</summary>
        [JsonProperty("enabled")]
        public bool Enabled { get; set; }
        /// <summary>Timestamp when the ban expires. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("endDate")]
        public string EndDate { get; set; }
        /// <summary>Namespace the ban applies to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Ban reason shown to the user.</summary>
        [JsonProperty("reason")]
        public string Reason { get; set; }
        /// <summary>AccelByte user ID.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Request to bulk-update a setting for the specified users.</summary>
    public class ModelUserBulkUpdateRequest
    {
        /// <summary>Whether to bypass the login queue for these users.</summary>
        [JsonProperty("skipLoginQueue")]
        public bool SkipLoginQueue { get; set; }
    }

    /// <summary>Request to register a new user account.</summary>
    public class ModelUserCreateRequest
    {
        /// <summary>MD5 hash of the password as an alternative to the plaintext password field.</summary>
        [JsonProperty("PasswordMD5Sum")]
        public string? PasswordMD5Sum { get; set; }
        /// <summary>Legal policies accepted by the user during registration.</summary>
        [JsonProperty("acceptedPolicies")]
        public List<LegalAcceptedPoliciesRequest>? AcceptedPolicies { get; set; }
        /// <summary>Authentication method for the new account.</summary>
        [JsonProperty("authType")]
        public string AuthType { get; set; }
        /// <summary>Invitation or referral code, if applicable.</summary>
        [JsonProperty("code")]
        public string Code { get; set; }
        /// <summary>ISO 3166-1 alpha-2 country code.</summary>
        [JsonProperty("country")]
        public string Country { get; set; }
        /// <summary>User date of birth. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("dateOfBirth")]
        public string? DateOfBirth { get; set; }
        /// <summary>Display name shown in the UI and friend lists.</summary>
        [JsonProperty("displayName")]
        public string DisplayName { get; set; }
        /// <summary>Email address for the new account.</summary>
        [JsonProperty("emailAddress")]
        public string EmailAddress { get; set; }
        /// <summary>Password for the new account.</summary>
        [JsonProperty("password")]
        public string Password { get; set; }
        /// <summary>Whether the user has confirmed they meet the age requirement.</summary>
        [JsonProperty("reachMinimumAge")]
        public bool ReachMinimumAge { get; set; }
        /// <summary>Unique display name that distinguishes the user from others with the same display name.</summary>
        [JsonProperty("uniqueDisplayName")]
        public string? UniqueDisplayName { get; set; }
    }

    /// <summary>Newly created user account details.</summary>
    public class ModelUserCreateResponse
    {
        /// <summary>Authentication method for the account.</summary>
        [JsonProperty("authType")]
        public string AuthType { get; set; }
        /// <summary>ISO 3166-1 alpha-2 country code.</summary>
        [JsonProperty("country")]
        public string Country { get; set; }
        /// <summary>User date of birth. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("dateOfBirth")]
        public string DateOfBirth { get; set; }
        /// <summary>Display name shown in the UI and friend lists.</summary>
        [JsonProperty("displayName")]
        public string DisplayName { get; set; }
        /// <summary>Email address of the new account.</summary>
        [JsonProperty("emailAddress")]
        public string EmailAddress { get; set; }
        /// <summary>Namespace of the newly created user.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Unique display name that distinguishes the user from others with the same display name.</summary>
        [JsonProperty("uniqueDisplayName")]
        public string? UniqueDisplayName { get; set; }
        /// <summary>AccelByte user ID.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Deletion scheduling status for a user account.</summary>
    public class ModelUserDeletionStatusResponse
    {
        /// <summary>Whether the account is pending deletion.</summary>
        [JsonProperty("deletionStatus")]
        public bool DeletionStatus { get; set; }
    }

    /// <summary>Request to update user login credentials.</summary>
    public class ModelUserIdentityUpdateRequest
    {
        /// <summary>New email address for the account.</summary>
        [JsonProperty("emailAddress")]
        public string? EmailAddress { get; set; }
        /// <summary>Current password to confirm the identity change.</summary>
        [JsonProperty("password")]
        public string? Password { get; set; }
    }

    /// <summary>Request containing a list of user IDs.</summary>
    public class ModelUserIDsRequest
    {
        /// <summary>User IDs to process.</summary>
        [JsonProperty("userIds")]
        public List<string> UserIds { get; set; }
    }

    /// <summary>Basic user profile information.</summary>
    public class ModelUserInfoResponse
    {
        /// <summary>Display name shown in the UI and friend lists.</summary>
        [JsonProperty("displayName")]
        public string DisplayName { get; set; }
        /// <summary>Email address of the user.</summary>
        [JsonProperty("emailAddress")]
        public string EmailAddress { get; set; }
        /// <summary>Namespace the user belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Unique display name that distinguishes the user from others with the same display name.</summary>
        [JsonProperty("uniqueDisplayName")]
        public string? UniqueDisplayName { get; set; }
        /// <summary>AccelByte user ID.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Request to check user input fields before submission.</summary>
    public class ModelUserInputValidationRequest
    {
        /// <summary>Display name value to check.</summary>
        [JsonProperty("displayName")]
        public string? DisplayName { get; set; }
        /// <summary>Password value to check.</summary>
        [JsonProperty("password")]
        public string? Password { get; set; }
        /// <summary>Unique display name value to check.</summary>
        [JsonProperty("uniqueDisplayName")]
        public string? UniqueDisplayName { get; set; }
        /// <summary>Username value to check.</summary>
        [JsonProperty("username")]
        public string? Username { get; set; }
    }

    /// <summary>Result of a user input field validation check.</summary>
    public class ModelUserInputValidationResponse
    {
        /// <summary>Validation error message, if the input is invalid.</summary>
        [JsonProperty("message")]
        public string? Message { get; set; }
        /// <summary>Whether the input passes all validation rules.</summary>
        [JsonProperty("valid")]
        public bool Valid { get; set; }
    }

    /// <summary>Namespace invitation details sent to a user.</summary>
    public class ModelUserInvitation
    {
        /// <summary>URL the invitee follows to accept the invitation.</summary>
        [JsonProperty("acceptanceLink")]
        public string? AcceptanceLink { get; set; }
        /// <summary>Optional extra data attached to the invitation.</summary>
        [JsonProperty("additionalData")]
        public string? AdditionalData { get; set; }
        /// <summary>Invitation creation timestamp, in ISO 8601 (RFC 3339) format.</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Email address of the invited user.</summary>
        [JsonProperty("email")]
        public string Email { get; set; }
        /// <summary>Timestamp when the invitation expires. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("expiredAt")]
        public string ExpiredAt { get; set; }
        /// <summary>Unique identifier for the invitation.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }
        /// <summary>Whether this invitation creates a new studio namespace.</summary>
        [JsonProperty("isNewStudio")]
        public bool? IsNewStudio { get; set; }
        /// <summary>BCP 47 language tag for the invitation email locale.</summary>
        [JsonProperty("languageTag")]
        public string? LanguageTag { get; set; }
        /// <summary>Namespace of the invitation.</summary>
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        /// <summary>Human-readable namespace name shown in the invitation email.</summary>
        [JsonProperty("namespaceDisplayName")]
        public string? NamespaceDisplayName { get; set; }
        /// <summary>Platform of the account that created the invitation through platform sign up. Such an invitation can only be accepted with that platform account.</summary>
        [JsonProperty("platformId")]
        public string? PlatformId { get; set; }
        /// <summary>User ID on the platform of the account that created the invitation through platform sign up.</summary>
        [JsonProperty("platformUserId")]
        public string? PlatformUserId { get; set; }
        /// <summary>Roles to assign to the user upon accepting the invitation.</summary>
        [JsonProperty("roles")]
        public List<AccountcommonNamespaceRole> Roles { get; set; }
        /// <summary>Studio namespace associated with the invitation.</summary>
        [JsonProperty("studioNamespace")]
        public string? StudioNamespace { get; set; }
        /// <summary>How the invitee proves the email address: code, or empty for the acceptance link.</summary>
        [JsonProperty("verificationMethod")]
        public string? VerificationMethod { get; set; }
    }

    /// <summary>Record of a namespace invitation sent to a user.</summary>
    public class ModelUserInvitationHistory
    {
        /// <summary>Whether the invitation has been accepted.</summary>
        [JsonProperty("accepted")]
        public bool Accepted { get; set; }
        /// <summary>Email address or identifier of the invited user.</summary>
        [JsonProperty("invitee")]
        public string Invitee { get; set; }
        /// <summary>Timestamp when the invitation status was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    /// <summary>Single login event record for a user.</summary>
    public class ModelUserLoginHistoryResponse
    {
        /// <summary>Name of the application used to log in.</summary>
        [JsonProperty("ApplicationName")]
        public string ApplicationName { get; set; }
        /// <summary>City derived from the login IP address.</summary>
        [JsonProperty("City")]
        public string City { get; set; }
        /// <summary>Country derived from the login IP address.</summary>
        [JsonProperty("Country")]
        public string Country { get; set; }
        /// <summary>Unique identifier for the device used to log in.</summary>
        [JsonProperty("DeviceId")]
        public string DeviceId { get; set; }
        /// <summary>State or region derived from the login IP address.</summary>
        [JsonProperty("State")]
        public string State { get; set; }
        /// <summary>Unix timestamp of the login event.</summary>
        [JsonProperty("Timestamp")]
        public long Timestamp { get; set; }
        /// <summary>Name of the device used to log in.</summary>
        [JsonProperty("deviceName")]
        public string DeviceName { get; set; }
    }

    /// <summary>Multi-factor authentication status for a user.</summary>
    public class ModelUserMFAStatusResponse
    {
        /// <summary>The default MFA method the user authenticates with.</summary>
        [JsonProperty("defaultFactor")]
        public string? DefaultFactor { get; set; }
        /// <summary>Whether MFA is active for the user.</summary>
        [JsonProperty("enabled")]
        public bool Enabled { get; set; }
        /// <summary>MFA methods the user has enabled.</summary>
        [JsonProperty("enabledFactors")]
        public List<string>? EnabledFactors { get; set; }
    }

    /// <summary>MFA challenge token issued during a login requiring multi-factor verification.</summary>
    public class ModelUserMFATokenResponse
    {
        /// <summary>Token used to complete the MFA challenge step.</summary>
        [JsonProperty("mfaToken")]
        public string MfaToken { get; set; }
    }

    /// <summary>Request to change the user account password, with optional MFA verification.</summary>
    public class ModelUserPasswordUpdateV3Request
    {
        /// <summary>BCP 47 language tag for the notification email locale.</summary>
        [JsonProperty("languageTag")]
        public string LanguageTag { get; set; }
        /// <summary>MFA token to verify the identity change. Required when MFA is active.</summary>
        [JsonProperty("mfaToken")]
        public string? MfaToken { get; set; }
        /// <summary>New password to set.</summary>
        [JsonProperty("newPassword")]
        public string NewPassword { get; set; }
        /// <summary>Current password to confirm the identity.</summary>
        [JsonProperty("oldPassword")]
        public string OldPassword { get; set; }
    }

    /// <summary>Permission entry assigned to a user, with optional schedule.</summary>
    public class ModelUserPermissionsResponse
    {
        /// <summary>Bitmask of permitted actions (1=Create, 2=Read, 4=Update, 8=Delete).</summary>
        [JsonProperty("action")]
        public int Action { get; set; }
        /// <summary>Permission resource string identifying the protected resource.</summary>
        [JsonProperty("resource")]
        public string Resource { get; set; }
        /// <summary>Bitmask of actions granted during the scheduled window.</summary>
        [JsonProperty("schedAction")]
        public int? SchedAction { get; set; }
        /// <summary>Cron expression defining when the scheduled action applies.</summary>
        [JsonProperty("schedCron")]
        public string? SchedCron { get; set; }
        /// <summary>Date range during which the schedule is valid.</summary>
        [JsonProperty("schedRange")]
        public List<string>? SchedRange { get; set; }
    }

    /// <summary>Platform account information linked to an AccelByte user, including display name and avatar from the third-party platform.</summary>
    public class ModelUserPlatformInfo
    {
        /// <summary>Avatar URL from the linked platform account.</summary>
        [JsonProperty("platformAvatarUrl")]
        public string? PlatformAvatarUrl { get; set; }
        /// <summary>Display name from the linked platform account.</summary>
        [JsonProperty("platformDisplayName")]
        public string? PlatformDisplayName { get; set; }
        /// <summary>Platform group the linked account belongs to.</summary>
        [JsonProperty("platformGroup")]
        public string? PlatformGroup { get; set; }
        /// <summary>Third-party platform identifier.</summary>
        [JsonProperty("platformId")]
        public string PlatformId { get; set; }
        /// <summary>User identifier on the third-party platform.</summary>
        [JsonProperty("platformUserId")]
        public string? PlatformUserId { get; set; }
    }

    /// <summary>User profile and linked platform account information, including display name, avatar, and per-platform details.</summary>
    public class ModelUserPlatformInfos
    {
        /// <summary>User's avatar URL.</summary>
        [JsonProperty("avatarUrl")]
        public string? AvatarUrl { get; set; }
        /// <summary>User account creation timestamp, in ISO 8601 (RFC 3339) format.</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>User's display name.</summary>
        [JsonProperty("displayName")]
        public string? DisplayName { get; set; }
        /// <summary>List of linked platform account details.</summary>
        [JsonProperty("platformInfos")]
        public List<ModelUserPlatformInfo> PlatformInfos { get; set; }
        /// <summary>User's unique display name.</summary>
        [JsonProperty("uniqueDisplayName")]
        public string? UniqueDisplayName { get; set; }
        /// <summary>Unique identifier for the user.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Paginated list of platform account link history records for a user.</summary>
    public class ModelUserPlatformLinkHistories
    {
        /// <summary>List of platform link history entries.</summary>
        [JsonProperty("data")]
        public List<ModelUserPlatformLinkHistory> Data { get; set; }
    }

    /// <summary>Record of a platform account link or unlink action performed on a user account.</summary>
    public class ModelUserPlatformLinkHistory
    {
        /// <summary>Action performed on the platform link. Valid values: LINK, UNLINK.</summary>
        [JsonProperty("action")]
        public string Action { get; set; }
        /// <summary>Identifier of the actor who performed the action.</summary>
        [JsonProperty("actor")]
        public string Actor { get; set; }
        /// <summary>Actor who performed the action.</summary>
        [JsonProperty("actorType")]
        public string ActorType { get; set; }
        /// <summary>Unix timestamp of the link action.</summary>
        [JsonProperty("createdAt")]
        public long CreatedAt { get; set; }
        /// <summary>Namespace the link history record belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Name of the third-party platform.</summary>
        [JsonProperty("platform")]
        public string Platform { get; set; }
        /// <summary>Display name of the platform account at the time of the action.</summary>
        [JsonProperty("platformDisplayName")]
        public string PlatformDisplayName { get; set; }
        /// <summary>Third-party platform identifier.</summary>
        [JsonProperty("platformId")]
        public string PlatformId { get; set; }
        /// <summary>User identifier on the third-party platform.</summary>
        [JsonProperty("platformUserId")]
        public string PlatformUserId { get; set; }
        /// <summary>Unique identifier for the publisher-namespace user account.</summary>
        [JsonProperty("publisherUserId")]
        public string PublisherUserId { get; set; }
    }

    /// <summary>Platform-specific metadata associated with a user account.</summary>
    public class ModelUserPlatformMetadata
    {
        /// <summary>Key-value metadata for the platform account.</summary>
        [JsonProperty("metadata")]
        public Dictionary<string, object> Metadata { get; set; }
        /// <summary>The namespace of this metadata query from</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>User identifier on the third-party platform.</summary>
        [JsonProperty("platformUserId")]
        public string PlatformUserId { get; set; }
        /// <summary>Publisher user ID for the account. Deprecated; will be retired in a future release.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Update-allow status for each field in the user profile.</summary>
    public class ModelUserProfileUpdateAllowStatus
    {
        /// <summary>List of per-field update-allow status entries.</summary>
        [JsonProperty("status")]
        public List<ModelFieldUpdateAllowStatus> Status { get; set; }
    }

    /// <summary>Public profile information for a user, including display name, avatar, and creation timestamp.</summary>
    public class ModelUserPublicInfoResponse
    {
        /// <summary>URL of the user's avatar image.</summary>
        [JsonProperty("avatarUrl")]
        public string? AvatarUrl { get; set; }
        /// <summary>User account creation timestamp, in ISO 8601 (RFC 3339) format.</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>User's display name.</summary>
        [JsonProperty("displayName")]
        public string DisplayName { get; set; }
        /// <summary>User's unique display name.</summary>
        [JsonProperty("uniqueDisplayName")]
        public string? UniqueDisplayName { get; set; }
        /// <summary>Unique identifier for the user.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>User account details including identity, profile, contact info, linked platforms, and role assignments (v3).</summary>
    public class ModelUserResponse
    {
        /// <summary>Authentication type used for the account.</summary>
        [JsonProperty("authType")]
        public string AuthType { get; set; }
        /// <summary>URL of the user's avatar image.</summary>
        [JsonProperty("avatarUrl")]
        public string? AvatarUrl { get; set; }
        /// <summary>List of active ban records for the user.</summary>
        [JsonProperty("bans")]
        public List<ModelUserActiveBanResponse> Bans { get; set; }
        /// <summary>ISO 3166-1 alpha-2 country code for the user's account.</summary>
        [JsonProperty("country")]
        public string Country { get; set; }
        /// <summary>User account creation timestamp, in ISO 8601 (RFC 3339) format.</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>User's date of birth. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("dateOfBirth")]
        public string? DateOfBirth { get; set; }
        /// <summary>Scheduled deletion date if the account has a pending deletion request. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("deletionDate")]
        public string? DeletionDate { get; set; }
        /// <summary>Whether the account is pending deletion.</summary>
        [JsonProperty("deletionStatus")]
        public bool DeletionStatus { get; set; }
        /// <summary>User's display name.</summary>
        [JsonProperty("displayName")]
        public string DisplayName { get; set; }
        /// <summary>User's primary email address.</summary>
        [JsonProperty("emailAddress")]
        public string EmailAddress { get; set; }
        /// <summary>Whether the user has verified their email address.</summary>
        [JsonProperty("emailVerified")]
        public bool EmailVerified { get; set; }
        /// <summary>Whether the account is active and able to log in.</summary>
        [JsonProperty("enabled")]
        public bool Enabled { get; set; }
        /// <summary>Timestamp when the date of birth was last changed. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("lastDateOfBirthChangedTime")]
        public string LastDateOfBirthChangedTime { get; set; }
        /// <summary>Timestamp when the account enabled status was last changed. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("lastEnabledChangedTime")]
        public string LastEnabledChangedTime { get; set; }
        /// <summary>Namespace the user account belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>List of namespace-scoped roles assigned to the user.</summary>
        [JsonProperty("namespaceRoles")]
        public List<AccountcommonNamespaceRole> NamespaceRoles { get; set; }
        /// <summary>Pending new email address awaiting verification.</summary>
        [JsonProperty("newEmailAddress")]
        public string? NewEmailAddress { get; set; }
        /// <summary>Previous email address before the most recent change.</summary>
        [JsonProperty("oldEmailAddress")]
        public string? OldEmailAddress { get; set; }
        /// <summary>List of explicit permissions granted to the user.</summary>
        [JsonProperty("permissions")]
        public List<ModelUserPermissionsResponse> Permissions { get; set; }
        /// <summary>User's phone number.</summary>
        [JsonProperty("phoneNumber")]
        public string? PhoneNumber { get; set; }
        /// <summary>Whether the user has verified their phone number.</summary>
        [JsonProperty("phoneVerified")]
        public bool PhoneVerified { get; set; }
        /// <summary>Avatar URL from the linked platform account.</summary>
        [JsonProperty("platformAvatarUrl")]
        public string? PlatformAvatarUrl { get; set; }
        /// <summary>Display name from the linked platform account.</summary>
        [JsonProperty("platformDisplayName")]
        public string? PlatformDisplayName { get; set; }
        /// <summary>Third-party platform identifier.</summary>
        [JsonProperty("platformId")]
        public string? PlatformId { get; set; }
        /// <summary>List of linked platform account details.</summary>
        [JsonProperty("platformInfos")]
        public List<ModelUserPlatformInfo>? PlatformInfos { get; set; }
        /// <summary>User identifier on the third-party platform.</summary>
        [JsonProperty("platformUserId")]
        public string? PlatformUserId { get; set; }
        /// <summary>List of IAM role IDs assigned to the user.</summary>
        [JsonProperty("roles")]
        public List<string> Roles { get; set; }
        /// <summary>Whether the user bypasses the login queue.</summary>
        [JsonProperty("skipLoginQueue")]
        public bool? SkipLoginQueue { get; set; }
        /// <summary>List of tags associated with the user account.</summary>
        [JsonProperty("tags")]
        public List<ModelTagDetail>? Tags { get; set; }
        /// <summary>Whether the account is marked as a test account.</summary>
        [JsonProperty("testAccount")]
        public bool? TestAccount { get; set; }
        /// <summary>User's unique display name.</summary>
        [JsonProperty("uniqueDisplayName")]
        public string? UniqueDisplayName { get; set; }
        /// <summary>Unique identifier for the user.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
        /// <summary>User's login username.</summary>
        [JsonProperty("userName")]
        public string? UserName { get; set; }
    }

    /// <summary>IAM role assignment for a user, including the role name and the namespaces it applies to.</summary>
    public class ModelUserRolesV4Response
    {
        /// <summary>Namespaces where the role applies.</summary>
        [JsonProperty("assignedNamespaces")]
        public List<string> AssignedNamespaces { get; set; }
        /// <summary>IAM role ID.</summary>
        [JsonProperty("roleId")]
        public string RoleId { get; set; }
        /// <summary>Human-readable name of the role.</summary>
        [JsonProperty("roleName")]
        public string RoleName { get; set; }
    }

    /// <summary>Request to retrieve platform account information for the specified users.</summary>
    public class ModelUsersPlatformInfosRequest
    {
        /// <summary>Third-party platform identifier.</summary>
        [JsonProperty("platformId")]
        public string? PlatformId { get; set; }
        /// <summary>Max count 100</summary>
        [JsonProperty("userIds")]
        public List<string> UserIds { get; set; }
    }

    /// <summary>Response containing platform account information for the specified users.</summary>
    public class ModelUsersPlatformInfosResponse
    {
        /// <summary>List of user platform account info records.</summary>
        [JsonProperty("data")]
        public List<ModelUserPlatformInfos> Data { get; set; }
    }

    /// <summary>Account state flags for a user, including verification and deletion status.</summary>
    public class ModelUserStateResponse
    {
        /// <summary>Whether the user has verified their email address.</summary>
        [JsonProperty("emailVerified")]
        public bool EmailVerified { get; set; }
        /// <summary>Whether the account is active and able to log in.</summary>
        [JsonProperty("enabled")]
        public bool Enabled { get; set; }
        /// <summary>Whether the account has a verified email address, making it a full account.</summary>
        [JsonProperty("fullAccount")]
        public bool FullAccount { get; set; }
        /// <summary>Whether the account is marked as a test account.</summary>
        [JsonProperty("testAccount")]
        public bool TestAccount { get; set; }
    }

    /// <summary>Batch update request containing a list of user IDs to update.</summary>
    public class ModelUsersUpdateRequest
    {
        [JsonProperty("updateRequest")]
        public ModelUserBulkUpdateRequest UpdateRequest { get; set; }
        /// <summary>List of user IDs to include in the batch update.</summary>
        [JsonProperty("userIds")]
        public List<string> UserIds { get; set; }
    }

    /// <summary>Request to remove an active ban from a user account.</summary>
    public class ModelUserUnbanCreateRequest
    {
        /// <summary>Ban record ID.</summary>
        [JsonProperty("banId")]
        public string BanId { get; set; }
        /// <summary>AccelByte user ID.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Fields available for updating a user profile (v3).</summary>
    public class ModelUserUpdateRequest
    {
        /// <summary>URL of the user's avatar image.</summary>
        [JsonProperty("avatarUrl")]
        public string? AvatarUrl { get; set; }
        /// <summary>ISO 3166-1 alpha-2 country code for the user's account.</summary>
        [JsonProperty("country")]
        public string? Country { get; set; }
        /// <summary>User's date of birth. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("dateOfBirth")]
        public string? DateOfBirth { get; set; }
        /// <summary>User's display name.</summary>
        [JsonProperty("displayName")]
        public string? DisplayName { get; set; }
        /// <summary>BCP 47 language tag representing the preferred language.</summary>
        [JsonProperty("languageTag")]
        public string? LanguageTag { get; set; }
        /// <summary>Whether the user bypasses the login queue.</summary>
        [JsonProperty("skipLoginQueue")]
        public bool? SkipLoginQueue { get; set; }
        /// <summary>List of tags for the account. Between 0 and 5 tags.</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>User's unique display name.</summary>
        [JsonProperty("uniqueDisplayName")]
        public string? UniqueDisplayName { get; set; }
        /// <summary>User's login username.</summary>
        [JsonProperty("userName")]
        public string? UserName { get; set; }
    }

    /// <summary>Verification code submission for confirming a user contact method (v3).</summary>
    public class ModelUserVerificationRequest
    {
        /// <summary>Verification code sent to the contact method.</summary>
        [JsonProperty("code")]
        public string Code { get; set; }
        /// <summary>Contact method to verify. Valid values: email, phone.</summary>
        [JsonProperty("contactType")]
        public ModelUserVerificationRequestContactType ContactType { get; set; }
        /// <summary>BCP 47 language tag for localizing the verification message.</summary>
        [JsonProperty("languageTag")]
        public string? LanguageTag { get; set; }
        /// <summary>Whether to check the code without applying the verification.</summary>
        [JsonProperty("validateOnly")]
        public bool? ValidateOnly { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelUserVerificationRequestContactType
    {
        [EnumMember(Value = "email")]
        Email,
        [EnumMember(Value = "phone")]
        Phone
    }

    /// <summary>Verification code submission for confirming a user contact method.</summary>
    public class ModelUserVerificationRequestV1
    {
        /// <summary>Verification code sent to the contact method.</summary>
        [JsonProperty("Code")]
        public string Code { get; set; }
        /// <summary>Contact method to verify. Valid values: email, phone.</summary>
        [JsonProperty("ContactType")]
        public ModelUserVerificationRequestV1ContactType ContactType { get; set; }
        /// <summary>BCP 47 language tag for localizing the verification message.</summary>
        [JsonProperty("LanguageTag")]
        public string LanguageTag { get; set; }
        /// <summary>Whether to check the code without applying the verification.</summary>
        [JsonProperty("validateOnly")]
        public bool ValidateOnly { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelUserVerificationRequestV1ContactType
    {
        [EnumMember(Value = "email")]
        Email,
        [EnumMember(Value = "phone")]
        Phone
    }

    /// <summary>User profile with linked platform account details.</summary>
    public class ModelUserWithPlatformInfo
    {
        /// <summary>URL of the user's avatar image.</summary>
        [JsonProperty("avatarUrl")]
        public string? AvatarUrl { get; set; }
        /// <summary>User's display name.</summary>
        [JsonProperty("displayName")]
        public string? DisplayName { get; set; }
        /// <summary>List of linked platform account details.</summary>
        [JsonProperty("platformInfos")]
        public List<ModelUserPlatformInfo> PlatformInfos { get; set; }
        /// <summary>User's unique display name.</summary>
        [JsonProperty("uniqueDisplayName")]
        public string? UniqueDisplayName { get; set; }
        /// <summary>Unique identifier for the user.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
        /// <summary>User's login username.</summary>
        [JsonProperty("username")]
        public string? Username { get; set; }
        /// <summary>Xbox user identifier (XUID) for linked Xbox accounts.</summary>
        [JsonProperty("xuid")]
        public string? Xuid { get; set; }
    }

    /// <summary>Validation rules for an input string, including character restrictions, length limits, and regex patterns.</summary>
    public class ModelValidationDetail
    {
        /// <summary>Permits all special characters.</summary>
        [JsonProperty("allowAllSpecialCharacters")]
        public bool AllowAllSpecialCharacters { get; set; }
        /// <summary>Permits digit characters (0–9).</summary>
        [JsonProperty("allowDigit")]
        public bool AllowDigit { get; set; }
        /// <summary>Permits letter characters (a–z, A–Z).</summary>
        [JsonProperty("allowLetter")]
        public bool AllowLetter { get; set; }
        /// <summary>Permits space characters.</summary>
        [JsonProperty("allowSpace")]
        public bool AllowSpace { get; set; }
        /// <summary>Permits Unicode characters beyond ASCII.</summary>
        [JsonProperty("allowUnicode")]
        public bool AllowUnicode { get; set; }
        /// <summary>Optional avatar validation config override. When present, this configuration takes precedence over global validation settings.</summary>
        [JsonProperty("avatarConfig")]
        public AccountcommonAvatarConfig? AvatarConfig { get; set; }
        /// <summary>List of words blocked from use in this input field.</summary>
        [JsonProperty("blockedWord")]
        public List<string> BlockedWord { get; set; }
        /// <summary>List of human-readable validation rule descriptions.</summary>
        [JsonProperty("description")]
        public List<AccountcommonInputValidationDescription> Description { get; set; }
        /// <summary>Uses a custom regex pattern instead of the built-in rules.</summary>
        [JsonProperty("isCustomRegex")]
        public bool IsCustomRegex { get; set; }
        /// <summary>Letter case restriction. Valid values: lowercase, uppercase, mixed.</summary>
        [JsonProperty("letterCase")]
        public ModelValidationDetailLetterCase LetterCase { get; set; }
        /// <summary>Upper limit on character count.</summary>
        [JsonProperty("maxLength")]
        public int MaxLength { get; set; }
        /// <summary>Upper limit on consecutive repeating alphanumeric characters.</summary>
        [JsonProperty("maxRepeatingAlphaNum")]
        public int MaxRepeatingAlphaNum { get; set; }
        /// <summary>Upper limit on consecutive repeating special characters.</summary>
        [JsonProperty("maxRepeatingSpecialCharacter")]
        public int MaxRepeatingSpecialCharacter { get; set; }
        /// <summary>Required count of distinct character types.</summary>
        [JsonProperty("minCharType")]
        public int MinCharType { get; set; }
        /// <summary>Required character count.</summary>
        [JsonProperty("minLength")]
        public int MinLength { get; set; }
        /// <summary>Profanity filtering level applied to the input.</summary>
        [JsonProperty("profanityFilter")]
        public string? ProfanityFilter { get; set; }
        /// <summary>Custom regular expression pattern the input must match.</summary>
        [JsonProperty("regex")]
        public string Regex { get; set; }
        /// <summary>Allowed position(s) for special characters within the input.</summary>
        [JsonProperty("specialCharacterLocation")]
        public string SpecialCharacterLocation { get; set; }
        /// <summary>List of permitted special characters.</summary>
        [JsonProperty("specialCharacters")]
        public List<string> SpecialCharacters { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelValidationDetailLetterCase
    {
        [EnumMember(Value = "any")]
        Any,
        [EnumMember(Value = "lowercase")]
        Lowercase,
        [EnumMember(Value = "mixed")]
        Mixed,
        [EnumMember(Value = "uppercase")]
        Uppercase
    }

    /// <summary>Public validation rules for an input string, including character restrictions and length limits.</summary>
    public class ModelValidationDetailPublic
    {
        /// <summary>Permits all special characters.</summary>
        [JsonProperty("allowAllSpecialCharacters")]
        public bool AllowAllSpecialCharacters { get; set; }
        /// <summary>Permits digit characters (0-9).</summary>
        [JsonProperty("allowDigit")]
        public bool AllowDigit { get; set; }
        /// <summary>Permits letter characters (a-z, A-Z).</summary>
        [JsonProperty("allowLetter")]
        public bool AllowLetter { get; set; }
        /// <summary>Permits space characters.</summary>
        [JsonProperty("allowSpace")]
        public bool AllowSpace { get; set; }
        /// <summary>Permits Unicode characters beyond ASCII.</summary>
        [JsonProperty("allowUnicode")]
        public bool AllowUnicode { get; set; }
        /// <summary>Optional avatar validation config override. When present, this configuration takes precedence over global validation settings.</summary>
        [JsonProperty("avatarConfig")]
        public AccountcommonAvatarConfig? AvatarConfig { get; set; }
        /// <summary>List of words blocked from use in this input field.</summary>
        [JsonProperty("blockedWord")]
        public List<string> BlockedWord { get; set; }
        [JsonProperty("description")]
        public AccountcommonInputValidationDescription Description { get; set; }
        /// <summary>Uses a custom regex pattern instead of the built-in rules.</summary>
        [JsonProperty("isCustomRegex")]
        public bool IsCustomRegex { get; set; }
        /// <summary>Letter case restriction. Valid values: lowercase, uppercase, mixed.</summary>
        [JsonProperty("letterCase")]
        public ModelValidationDetailPublicLetterCase LetterCase { get; set; }
        /// <summary>Upper limit on character count.</summary>
        [JsonProperty("maxLength")]
        public int MaxLength { get; set; }
        /// <summary>Upper limit on consecutive repeating alphanumeric characters.</summary>
        [JsonProperty("maxRepeatingAlphaNum")]
        public int MaxRepeatingAlphaNum { get; set; }
        /// <summary>Upper limit on consecutive repeating special characters.</summary>
        [JsonProperty("maxRepeatingSpecialCharacter")]
        public int MaxRepeatingSpecialCharacter { get; set; }
        /// <summary>Required count of distinct character types.</summary>
        [JsonProperty("minCharType")]
        public int MinCharType { get; set; }
        /// <summary>Required character count.</summary>
        [JsonProperty("minLength")]
        public int MinLength { get; set; }
        /// <summary>Profanity filtering level applied to the input.</summary>
        [JsonProperty("profanityFilter")]
        public string? ProfanityFilter { get; set; }
        /// <summary>Custom regular expression pattern the input must match.</summary>
        [JsonProperty("regex")]
        public string Regex { get; set; }
        /// <summary>Allowed position(s) for special characters within the input.</summary>
        [JsonProperty("specialCharacterLocation")]
        public string SpecialCharacterLocation { get; set; }
        /// <summary>List of permitted special characters.</summary>
        [JsonProperty("specialCharacters")]
        public List<string> SpecialCharacters { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelValidationDetailPublicLetterCase
    {
        [EnumMember(Value = "any")]
        Any,
        [EnumMember(Value = "lowercase")]
        Lowercase,
        [EnumMember(Value = "mixed")]
        Mixed,
        [EnumMember(Value = "uppercase")]
        Uppercase
    }

    /// <summary>Result of a user ID validation check.</summary>
    public class ModelValidUserIDResponse
    {
        /// <summary>Whether the user exists.</summary>
        [JsonProperty("exists")]
        public bool Exists { get; set; }
        /// <summary>Unique identifier for the user.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Verification codes for specific account actions, such as registration, upgrade, password reset, and email change.</summary>
    public class ModelVerificationCodeResponse
    {
        /// <summary>Verification code for account registration.</summary>
        [JsonProperty("accountRegistration")]
        public string AccountRegistration { get; set; }
        /// <summary>Verification code for account upgrade.</summary>
        [JsonProperty("accountUpgrade")]
        public string AccountUpgrade { get; set; }
        /// <summary>Verification code for password reset.</summary>
        [JsonProperty("passwordReset")]
        public string PasswordReset { get; set; }
        /// <summary>Timestamp of the last email update verification. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updateEmail")]
        public string UpdateEmail { get; set; }
    }

    /// <summary>Registration verification code and the associated email address.</summary>
    public class ModelVerifyRegistrationCode
    {
        /// <summary>Verification code to confirm registration.</summary>
        [JsonProperty("code")]
        public string Code { get; set; }
        /// <summary>Email address associated with the registration request.</summary>
        [JsonProperty("emailAddress")]
        public string EmailAddress { get; set; }
        /// <summary>Studio namespace of a pending invitation created with verificationMethod code. When set, a valid code returns that invitation's ID.</summary>
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
    }

    public class ModelVerifyRegistrationCodeResponse
    {
        /// <summary>ID of the pending invitation for the studio namespace in the request.</summary>
        [JsonProperty("invitationId")]
        public string InvitationId { get; set; }
    }

    /// <summary>Response containing a web linking URL and state token for third-party platform linking.</summary>
    public class ModelWebLinkingResponse
    {
        /// <summary>State token for verifying the linking callback.</summary>
        [JsonProperty("state")]
        public string State { get; set; }
        /// <summary>URL to redirect the user to for linking the third-party platform account.</summary>
        [JsonProperty("third_party_url")]
        public string ThirdPartyUrl { get; set; }
    }

    public class ModelWebReauthProcessResponse
    {
        /// <summary>Populated only for operation=GDPR, when it succeeded and the service returns the token too (GDPR_TOKEN_RESPONSE_ENABLED). The short-lived gdpr_token, to send in the GDPR-Token header of the headless GDPR requests when the browser does not send the gdpr_token cookie.</summary>
        [JsonProperty("gdprToken")]
        public string? GdprToken { get; set; }
        /// <summary>Populated only for operation=LINK. Contains platform linking details.</summary>
        [JsonProperty("linkResponse")]
        public ModelLinkRequestResponse? LinkResponse { get; set; }
        /// <summary>Operation type for this re-auth request. Enum: LINK, GDPR</summary>
        [JsonProperty("operation")]
        public string Operation { get; set; }
        /// <summary>Enum: SUCCESS, PENDING, FAILED</summary>
        [JsonProperty("status")]
        public string Status { get; set; }
    }

    /// <summary>List of revoked users and their revocation timestamps.</summary>
    public class OauthapiRevocationList
    {
        [JsonProperty("revoked_tokens")]
        public BloomFilterJSON RevokedTokens { get; set; }
        /// <summary>List of revoked user records.</summary>
        [JsonProperty("revoked_users")]
        public List<OauthcommonUserRevocationListRecord> RevokedUsers { get; set; }
    }

    public class OauthcommonASMetadataResponse
    {
        [JsonProperty("authorization_endpoint")]
        public string AuthorizationEndpoint { get; set; }
        [JsonProperty("authorization_response_iss_parameter_supported")]
        public bool? AuthorizationResponseIssParameterSupported { get; set; }
        [JsonProperty("client_id_metadata_document_supported")]
        public bool? ClientIdMetadataDocumentSupported { get; set; }
        [JsonProperty("code_challenge_methods_supported")]
        public List<string> CodeChallengeMethodsSupported { get; set; }
        [JsonProperty("grant_types_supported")]
        public List<string> GrantTypesSupported { get; set; }
        [JsonProperty("issuer")]
        public string Issuer { get; set; }
        [JsonProperty("jwks_uri")]
        public string JwksUri { get; set; }
        [JsonProperty("registration_endpoint")]
        public string? RegistrationEndpoint { get; set; }
        [JsonProperty("response_types_supported")]
        public List<string> ResponseTypesSupported { get; set; }
        [JsonProperty("scopes_supported")]
        public List<string> ScopesSupported { get; set; }
        [JsonProperty("token_endpoint")]
        public string TokenEndpoint { get; set; }
        [JsonProperty("token_endpoint_auth_methods_supported")]
        public List<string> TokenEndpointAuthMethodsSupported { get; set; }
    }

    /// <summary>JSON Web Key (JWK) containing the public key parameters for token verification.</summary>
    public class OauthcommonJWKKey
    {
        /// <summary>Algorithm intended for use with the key (e.g., RS256).</summary>
        [JsonProperty("alg")]
        public string? Alg { get; set; }
        /// <summary>RSA public key exponent, base64url-encoded.</summary>
        [JsonProperty("e")]
        public string? E { get; set; }
        /// <summary>Key ID used to identify this key.</summary>
        [JsonProperty("kid")]
        public string? Kid { get; set; }
        /// <summary>Key type (e.g., RSA).</summary>
        [JsonProperty("kty")]
        public string Kty { get; set; }
        /// <summary>RSA public key modulus, base64url-encoded.</summary>
        [JsonProperty("n")]
        public string? N { get; set; }
        /// <summary>Intended use of the key. Valid values: sig (signature verification), enc (encryption).</summary>
        [JsonProperty("use")]
        public string? Use { get; set; }
    }

    /// <summary>JSON Web Key Set (JWKS) containing the public keys used for token verification.</summary>
    public class OauthcommonJWKSet
    {
        /// <summary>List of JSON Web Keys.</summary>
        [JsonProperty("keys")]
        public List<OauthcommonJWKKey> Keys { get; set; }
    }

    /// <summary>Record of a revoked user, including the revocation timestamp.</summary>
    public class OauthcommonUserRevocationListRecord
    {
        /// <summary>Unique identifier for the revoked user.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>User revocation timestamp, in ISO 8601 (RFC 3339) format.</summary>
        [JsonProperty("revoked_at")]
        public string RevokedAt { get; set; }
    }

    public class OauthmodelClientRegisterResponse
    {
        [JsonProperty("application_type")]
        public string? ApplicationType { get; set; }
        [JsonProperty("client_id")]
        public string ClientId { get; set; }
        [JsonProperty("client_id_issued_at")]
        public long ClientIdIssuedAt { get; set; }
        [JsonProperty("client_name")]
        public string ClientName { get; set; }
        [JsonProperty("client_uri")]
        public string? ClientUri { get; set; }
        [JsonProperty("grant_types")]
        public List<string>? GrantTypes { get; set; }
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        [JsonProperty("redirect_uris")]
        public List<string> RedirectUris { get; set; }
        [JsonProperty("response_types")]
        public List<string>? ResponseTypes { get; set; }
        [JsonProperty("scopes")]
        public List<string>? Scopes { get; set; }
        [JsonProperty("token_endpoint_auth_method")]
        public string? TokenEndpointAuthMethod { get; set; }
    }

    public class OauthmodelClientRegistrationRequest
    {
        /// <summary>OIDC application type: 'web' or 'native'. When omitted, redirect URIs are validated against the configured allowlist (legacy behavior; note this differs from OIDC's 'web' default). 'native' accepts loopback redirect URIs (e.g. http://127.0.0.1:{port}, http://localhost:{port}) without allowlisting per RFC 8252; 'web' rejects loopback redirect URIs.</summary>
        [JsonProperty("application_type")]
        public string? ApplicationType { get; set; }
        [JsonProperty("client_name")]
        public string ClientName { get; set; }
        [JsonProperty("client_uri")]
        public string? ClientUri { get; set; }
        /// <summary>valid: authorization_code, refresh_token, default is:['authorization_code', 'refresh_token']</summary>
        [JsonProperty("grant_types")]
        public List<string>? GrantTypes { get; set; }
        [JsonProperty("redirect_uris")]
        public List<string> RedirectUris { get; set; }
        /// <summary>valid: code, default is 'code'</summary>
        [JsonProperty("response_types")]
        public List<string>? ResponseTypes { get; set; }
        /// <summary>valid value: [openid|email|offline_access|account|commerce|social|publishing|analytics]. offline_access is accepted for OIDC-style refresh token requests and requires no additional grant: refresh tokens are issued for authorization code grants regardless.</summary>
        [JsonProperty("scopes")]
        public List<string>? Scopes { get; set; }
        /// <summary>Currently, it only supports 'none', which is the default value. Any other valid values will always be substituted with 'none'.</summary>
        [JsonProperty("token_endpoint_auth_method")]
        public string? TokenEndpointAuthMethod { get; set; }
    }

    public class OauthmodelConsentDetailsResponse
    {
        [JsonProperty("clientHost")]
        public string ClientHost { get; set; }
        [JsonProperty("clientId")]
        public string ClientId { get; set; }
        [JsonProperty("clientName")]
        public string ClientName { get; set; }
        [JsonProperty("redirectUri")]
        public string RedirectUri { get; set; }
        [JsonProperty("redirectUriHost")]
        public string RedirectUriHost { get; set; }
        [JsonProperty("redirectUriIsLoopback")]
        public bool RedirectUriIsLoopback { get; set; }
        [JsonProperty("registrationType")]
        public string RegistrationType { get; set; }
        [JsonProperty("requestId")]
        public string RequestId { get; set; }
        [JsonProperty("requestedScopes")]
        public List<string> RequestedScopes { get; set; }
    }

    /// <summary>Country and region location detected from the request.</summary>
    public class OauthmodelCountryLocationResponse
    {
        /// <summary>City name detected from the request origin.</summary>
        [JsonProperty("city")]
        public string City { get; set; }
        /// <summary>ISO 3166-1 alpha-2 country code detected from the request origin.</summary>
        [JsonProperty("countryCode")]
        public string CountryCode { get; set; }
        /// <summary>Full country name detected from the request origin.</summary>
        [JsonProperty("countryName")]
        public string CountryName { get; set; }
        /// <summary>State or province detected from the request origin.</summary>
        [JsonProperty("state")]
        public string State { get; set; }
    }

    /// <summary>OAuth error response containing error details, MFA state, and platform linking information.</summary>
    public class OauthmodelErrorResponse
    {
        /// <summary>OAuth client ID.</summary>
        [JsonProperty("clientId")]
        public string? ClientId { get; set; }
        /// <summary>Default MFA factor configured for the user.</summary>
        [JsonProperty("default_factor")]
        public string? DefaultFactor { get; set; }
        /// <summary>Email address associated with the account, used for MFA or linking flows.</summary>
        [JsonProperty("email")]
        public string? Email { get; set; }
        /// <summary>OAuth error code (e.g., invalid_grant, access_denied).</summary>
        [JsonProperty("error")]
        public string Error { get; set; }
        /// <summary>Human-readable description of the error.</summary>
        [JsonProperty("error_description")]
        public string? ErrorDescription { get; set; }
        /// <summary>URI identifying a page with more information about the error.</summary>
        [JsonProperty("error_uri")]
        public string? ErrorUri { get; set; }
        /// <summary>List of available MFA factors for the user.</summary>
        [JsonProperty("factors")]
        public List<string>? Factors { get; set; }
        /// <summary>Token used to complete a platform account linking flow.</summary>
        [JsonProperty("linkingToken")]
        public string? LinkingToken { get; set; }
        [JsonProperty("login_queue_ticket")]
        public OauthmodelLoginQueueTicketResponse? LoginQueueTicket { get; set; }
        /// <summary>Key-value variables for constructing the error message.</summary>
        [JsonProperty("messageVariables")]
        public Dictionary<string, string>? MessageVariables { get; set; }
        /// <summary>MFA session token required to complete multi-factor authentication.</summary>
        [JsonProperty("mfa_token")]
        public string? MfaToken { get; set; }
        /// <summary>Third-party platform identifier.</summary>
        [JsonProperty("platformId")]
        public string? PlatformId { get; set; }
        /// <summary>Number of backup codes remaining for MFA recovery.</summary>
        [JsonProperty("remainingBackupCodeCount")]
        public int? RemainingBackupCodeCount { get; set; }
        [JsonProperty("userBan")]
        public OauthmodelUserBan? UserBan { get; set; }
    }

    /// <summary>Login queue ticket with position information and polling intervals.</summary>
    public class OauthmodelLoginQueueTicketResponse
    {
        [JsonProperty("cancel")]
        public OauthmodelTicketEndpointAction Cancel { get; set; }
        /// <summary>Estimated waiting time in the queue, in seconds.</summary>
        [JsonProperty("estimatedWaitingTimeInSeconds")]
        public int EstimatedWaitingTimeInSeconds { get; set; }
        /// <summary>Interval in seconds at which the client should poll for queue status updates.</summary>
        [JsonProperty("playerPollingTimeInSeconds")]
        public int PlayerPollingTimeInSeconds { get; set; }
        /// <summary>Current position in the login queue.</summary>
        [JsonProperty("position")]
        public int Position { get; set; }
        /// <summary>Unix timestamp after which the reconnect window expires.</summary>
        [JsonProperty("reconnectExpiredAt")]
        public long ReconnectExpiredAt { get; set; }
        [JsonProperty("refresh")]
        public OauthmodelTicketEndpointAction Refresh { get; set; }
        /// <summary>Queue ticket identifier for the current login session.</summary>
        [JsonProperty("ticket")]
        public string Ticket { get; set; }
    }

    /// <summary>One-time linking code and URL for initiating a third-party platform account link.</summary>
    public class OauthmodelOneTimeLinkingCodeResponse
    {
        /// <summary>Number of seconds until the code expires.</summary>
        [JsonProperty("exp")]
        public long Exp { get; set; }
        /// <summary>One-time code used to complete the platform account linking.</summary>
        [JsonProperty("oneTimeLinkCode")]
        public string OneTimeLinkCode { get; set; }
        /// <summary>URL to redirect the user to for completing the platform account linking.</summary>
        [JsonProperty("oneTimeLinkUrl")]
        public string OneTimeLinkUrl { get; set; }
    }

    /// <summary>Validation result for a one-time platform linking code.</summary>
    public class OauthmodelOneTimeLinkingCodeValidationResponse
    {
        /// <summary>Whether the one-time linking code has expired.</summary>
        [JsonProperty("expired")]
        public bool Expired { get; set; }
        /// <summary>Third-party platform identifier.</summary>
        [JsonProperty("platformId")]
        public string? PlatformId { get; set; }
        /// <summary>Whether the one-time linking code is valid.</summary>
        [JsonProperty("valid")]
        public bool Valid { get; set; }
    }

    /// <summary>Refreshed platform token data including user profile details from the third-party platform.</summary>
    public class OauthmodelPlatformTokenRefreshResponse
    {
        /// <summary>Avatar URL from the linked platform account.</summary>
        [JsonProperty("avatarUrl")]
        public string? AvatarUrl { get; set; }
        /// <summary>ISO 3166-1 alpha-2 country code from the platform account.</summary>
        [JsonProperty("country")]
        public string? Country { get; set; }
        /// <summary>Display name from the linked platform account.</summary>
        [JsonProperty("displayName")]
        public string? DisplayName { get; set; }
        /// <summary>Unix timestamp when the platform token expires.</summary>
        [JsonProperty("platformTokenExpiresAt")]
        public long? PlatformTokenExpiresAt { get; set; }
        /// <summary>User identifier on the third-party platform.</summary>
        [JsonProperty("platformUserId")]
        public string? PlatformUserId { get; set; }
    }

    /// <summary>Short-lived authorization code for obtaining a target namespace token.</summary>
    public class OauthmodelTargetTokenCodeResponse
    {
        /// <summary>Authorization code for exchanging a target namespace token.</summary>
        [JsonProperty("code")]
        public string Code { get; set; }
    }

    /// <summary>HATEOAS link describing an action available on a login queue ticket.</summary>
    public class OauthmodelTicketEndpointAction
    {
        /// <summary>Name of the action (e.g., cancel, refresh).</summary>
        [JsonProperty("action")]
        public string Action { get; set; }
        /// <summary>URL for invoking the action.</summary>
        [JsonProperty("href")]
        public string Href { get; set; }
    }

    /// <summary>Token introspection result containing claims about the token subject and validity.</summary>
    public class OauthmodelTokenIntrospectResponse
    {
        /// <summary>Whether the token is currently active and valid.</summary>
        [JsonProperty("active")]
        public bool Active { get; set; }
        /// <summary>Intended audience of the token.</summary>
        [JsonProperty("aud")]
        public string? Aud { get; set; }
        /// <summary>OAuth client ID that issued the token.</summary>
        [JsonProperty("client_id")]
        public string? ClientId { get; set; }
        /// <summary>Unix timestamp when the token expires.</summary>
        [JsonProperty("exp")]
        public long? Exp { get; set; }
        /// <summary>Unix timestamp of token issuance.</summary>
        [JsonProperty("iat")]
        public long? Iat { get; set; }
        /// <summary>Space-separated list of OAuth scopes granted to the token.</summary>
        [JsonProperty("scope")]
        public string? Scope { get; set; }
        /// <summary>Subject identifier (user ID) for the token.</summary>
        [JsonProperty("sub")]
        public string? Sub { get; set; }
    }

    /// <summary>OAuth token response (v3) containing the access token, refresh token, and associated user claims.</summary>
    public class OauthmodelTokenResponse
    {
        /// <summary>JWT access token for authenticating requests.</summary>
        [JsonProperty("access_token")]
        public string AccessToken { get; set; }
        /// <summary>List of active ban records for the user. Only present for user tokens.</summary>
        [JsonProperty("bans")]
        public List<AccountcommonJWTBan>? Bans { get; set; }
        /// <summary>User's display name. Only present for user tokens.</summary>
        [JsonProperty("display_name")]
        public string? DisplayName { get; set; }
        /// <summary>Number of seconds until the access token expires.</summary>
        [JsonProperty("expires_in")]
        public int ExpiresIn { get; set; }
        /// <summary>Whether the user has complied with required legal agreements.</summary>
        [JsonProperty("is_comply")]
        public bool? IsComply { get; set; }
        /// <summary>JWT flags bitmask encoding supplemental token properties.</summary>
        [JsonProperty("jflgs")]
        public int? Jflgs { get; set; }
        /// <summary>Namespace of the token.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>List of namespace-scoped roles assigned to the user. Only present for user tokens.</summary>
        [JsonProperty("namespace_roles")]
        public List<AccountcommonNamespaceRole>? NamespaceRoles { get; set; }
        /// <summary>List of explicit permissions granted to the user.</summary>
        [JsonProperty("permissions")]
        public List<AccountcommonPermission> Permissions { get; set; }
        /// <summary>Third-party platform identifier for the linked platform account.</summary>
        [JsonProperty("platform_id")]
        public string? PlatformId { get; set; }
        /// <summary>User identifier on the third-party platform.</summary>
        [JsonProperty("platform_user_id")]
        public string? PlatformUserId { get; set; }
        /// <summary>Number of seconds until the refresh token expires. Only present for user tokens.</summary>
        [JsonProperty("refresh_expires_in")]
        public int? RefreshExpiresIn { get; set; }
        /// <summary>JWT refresh token for obtaining a new access token. Only present for user tokens.</summary>
        [JsonProperty("refresh_token")]
        public string? RefreshToken { get; set; }
        /// <summary>List of IAM role IDs assigned to the user. Deprecated; use namespace_roles instead.</summary>
        [JsonProperty("roles")]
        public List<string>? Roles { get; set; }
        /// <summary>Space-separated list of OAuth scopes granted to the token.</summary>
        [JsonProperty("scope")]
        public string Scope { get; set; }
        /// <summary>Third-party platform identifier for a simultaneously logged-in platform account.</summary>
        [JsonProperty("simultaneous_platform_id")]
        public string? SimultaneousPlatformId { get; set; }
        /// <summary>User identifier on the simultaneously logged-in third-party platform.</summary>
        [JsonProperty("simultaneous_platform_user_id")]
        public string? SimultaneousPlatformUserId { get; set; }
        /// <summary>Token type. Valid values: Bearer.</summary>
        [JsonProperty("token_type")]
        public OauthmodelTokenResponseTokenType TokenType { get; set; }
        /// <summary>User's unique display name.</summary>
        [JsonProperty("unique_display_name")]
        public string? UniqueDisplayName { get; set; }
        /// <summary>Unique identifier for the user. Only present for user tokens.</summary>
        [JsonProperty("user_id")]
        public string? UserId { get; set; }
        /// <summary>Xbox user identifier (XUID) for linked Xbox accounts.</summary>
        [JsonProperty("xuid")]
        public string? Xuid { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum OauthmodelTokenResponseTokenType
    {
        [EnumMember(Value = "Bearer")]
        Bearer
    }

    /// <summary>OAuth token response containing the access token, refresh token, and associated user claims.</summary>
    public class OauthmodelTokenResponseV1
    {
        /// <summary>JWT access token for authenticating requests.</summary>
        [JsonProperty("access_token")]
        public string AccessToken { get; set; }
        /// <summary>List of active ban records for the user. Only present for user tokens.</summary>
        [JsonProperty("bans")]
        public List<AccountcommonJWTBan> Bans { get; set; }
        /// <summary>Will get from xbox dpi if it exists</summary>
        [JsonProperty("device_id")]
        public string? DeviceId { get; set; }
        /// <summary>User's display name. Only present for user tokens.</summary>
        [JsonProperty("display_name")]
        public string DisplayName { get; set; }
        /// <summary>Number of seconds until the access token expires.</summary>
        [JsonProperty("expires_in")]
        public int ExpiresIn { get; set; }
        /// <summary>Whether the user has complied with required legal agreements.</summary>
        [JsonProperty("is_comply")]
        public bool? IsComply { get; set; }
        /// <summary>JWT flags bitmask encoding supplemental token properties.</summary>
        [JsonProperty("jflgs")]
        public int? Jflgs { get; set; }
        /// <summary>Namespace of the token.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>List of namespace-scoped roles assigned to the user. Only present for user tokens.</summary>
        [JsonProperty("namespace_roles")]
        public List<AccountcommonNamespaceRole> NamespaceRoles { get; set; }
        /// <summary>List of explicit permissions granted to the user.</summary>
        [JsonProperty("permissions")]
        public List<AccountcommonPermissionV1> Permissions { get; set; }
        /// <summary>Third-party platform identifier for the linked platform account.</summary>
        [JsonProperty("platform_id")]
        public string? PlatformId { get; set; }
        /// <summary>User identifier on the third-party platform.</summary>
        [JsonProperty("platform_user_id")]
        public string? PlatformUserId { get; set; }
        /// <summary>Number of seconds until the refresh token expires. Only present for user tokens.</summary>
        [JsonProperty("refresh_expires_in")]
        public int? RefreshExpiresIn { get; set; }
        /// <summary>JWT refresh token for obtaining a new access token. Only present for user tokens.</summary>
        [JsonProperty("refresh_token")]
        public string RefreshToken { get; set; }
        /// <summary>List of IAM role IDs assigned to the user.</summary>
        [JsonProperty("roles")]
        public List<string> Roles { get; set; }
        /// <summary>Token type. Valid values: Bearer.</summary>
        [JsonProperty("token_type")]
        public OauthmodelTokenResponseV1TokenType TokenType { get; set; }
        /// <summary>Unique identifier for the user. Only present for user tokens.</summary>
        [JsonProperty("user_id")]
        public string UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum OauthmodelTokenResponseV1TokenType
    {
        [EnumMember(Value = "Bearer")]
        Bearer
    }

    /// <summary>Third-party platform token information associated with the authenticated user.</summary>
    public class OauthmodelTokenThirdPartyResponse
    {
        /// <summary>User identifier on the third-party platform.</summary>
        [JsonProperty("platformUserId")]
        public string? PlatformUserId { get; set; }
        /// <summary>Access token issued by the third-party platform.</summary>
        [JsonProperty("platform_token")]
        public string PlatformToken { get; set; }
        /// <summary>Unix timestamp when the platform token expires.</summary>
        [JsonProperty("platform_token_expires_at")]
        public long? PlatformTokenExpiresAt { get; set; }
        /// <summary>Sandbox identifier for the platform account, if applicable.</summary>
        [JsonProperty("sand_box_id")]
        public string? SandBoxId { get; set; }
    }

    /// <summary>OAuth token response with device cookie, containing the access token, refresh token, and user claims.</summary>
    public class OauthmodelTokenWithDeviceCookieResponse
    {
        /// <summary>JWT access token for authenticating requests.</summary>
        [JsonProperty("access_token")]
        public string AccessToken { get; set; }
        /// <summary>Authentication Trust Id for device cookie validation. Only exist when login using grant_type=password and no existing Auth-Trust-Id given from request header</summary>
        [JsonProperty("auth_trust_id")]
        public string? AuthTrustId { get; set; }
        /// <summary>List of active ban records for the user. Only present for user tokens.</summary>
        [JsonProperty("bans")]
        public List<AccountcommonJWTBan>? Bans { get; set; }
        /// <summary>User's display name. Only present for user tokens.</summary>
        [JsonProperty("display_name")]
        public string? DisplayName { get; set; }
        /// <summary>Number of seconds until the access token expires.</summary>
        [JsonProperty("expires_in")]
        public int ExpiresIn { get; set; }
        /// <summary>Whether the user has complied with required legal agreements.</summary>
        [JsonProperty("is_comply")]
        public bool? IsComply { get; set; }
        /// <summary>JWT flags bitmask encoding supplemental token properties.</summary>
        [JsonProperty("jflgs")]
        public int? Jflgs { get; set; }
        /// <summary>Namespace of the token.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>List of namespace-scoped roles assigned to the user. Only present for user tokens.</summary>
        [JsonProperty("namespace_roles")]
        public List<AccountcommonNamespaceRole>? NamespaceRoles { get; set; }
        /// <summary>List of explicit permissions granted to the user.</summary>
        [JsonProperty("permissions")]
        public List<AccountcommonPermission> Permissions { get; set; }
        /// <summary>Third-party platform identifier for the linked platform account.</summary>
        [JsonProperty("platform_id")]
        public string? PlatformId { get; set; }
        /// <summary>User identifier on the third-party platform.</summary>
        [JsonProperty("platform_user_id")]
        public string? PlatformUserId { get; set; }
        /// <summary>Number of seconds until the refresh token expires. Only present for user tokens.</summary>
        [JsonProperty("refresh_expires_in")]
        public int? RefreshExpiresIn { get; set; }
        /// <summary>JWT refresh token for obtaining a new access token. Only present for user tokens.</summary>
        [JsonProperty("refresh_token")]
        public string? RefreshToken { get; set; }
        /// <summary>List of IAM role IDs assigned to the user. Deprecated; use namespace_roles instead.</summary>
        [JsonProperty("roles")]
        public List<string>? Roles { get; set; }
        /// <summary>Space-separated list of OAuth scopes granted to the token.</summary>
        [JsonProperty("scope")]
        public string Scope { get; set; }
        /// <summary>Third-party platform identifier for a simultaneously logged-in platform account.</summary>
        [JsonProperty("simultaneous_platform_id")]
        public string? SimultaneousPlatformId { get; set; }
        /// <summary>User identifier on the simultaneously logged-in third-party platform.</summary>
        [JsonProperty("simultaneous_platform_user_id")]
        public string? SimultaneousPlatformUserId { get; set; }
        /// <summary>Token type. Valid values: Bearer.</summary>
        [JsonProperty("token_type")]
        public OauthmodelTokenWithDeviceCookieResponseTokenType TokenType { get; set; }
        /// <summary>User's unique display name.</summary>
        [JsonProperty("unique_display_name")]
        public string? UniqueDisplayName { get; set; }
        /// <summary>Unique identifier for the user. Only present for user tokens.</summary>
        [JsonProperty("user_id")]
        public string? UserId { get; set; }
        /// <summary>Xbox user identifier (XUID) for linked Xbox accounts.</summary>
        [JsonProperty("xuid")]
        public string? Xuid { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum OauthmodelTokenWithDeviceCookieResponseTokenType
    {
        [EnumMember(Value = "Bearer")]
        Bearer
    }

    /// <summary>Active ban record embedded in a token response.</summary>
    public class OauthmodelUserBan
    {
        /// <summary>Administrative comment explaining the reason for the ban.</summary>
        [JsonProperty("comment")]
        public string Comment { get; set; }
        /// <summary>Unix timestamp when the ban expires.</summary>
        [JsonProperty("endDate")]
        public long EndDate { get; set; }
        /// <summary>Reason code for the ban.</summary>
        [JsonProperty("reason")]
        public string Reason { get; set; }
    }

    /// <summary>Total DLC entitlement count for a user.</summary>
    public class PlatformDLCAggResponse
    {
        /// <summary>Total number of DLC entitlements owned by the user.</summary>
        [JsonProperty("totalCount")]
        public int TotalCount { get; set; }
    }

    /// <summary>Wallet balance summary for a user in a specific currency.</summary>
    public class PlatformWalletAggResponse
    {
        /// <summary>User's wallet balance in the smallest currency unit.</summary>
        [JsonProperty("balance")]
        public long Balance { get; set; }
        /// <summary>ISO 4217 currency code for the wallet.</summary>
        [JsonProperty("currencyCode")]
        public string CurrencyCode { get; set; }
        /// <summary>Currency symbol for the wallet currency.</summary>
        [JsonProperty("currencySymbol")]
        public string CurrencySymbol { get; set; }
    }

    /// <summary>Standard error response returned when an operation fails.</summary>
    public class RestErrorResponse
    {
        /// <summary>AccelByte numeric error code identifying the error type.</summary>
        [JsonProperty("errorCode")]
        public int ErrorCode { get; set; }
        /// <summary>Human-readable description of the error.</summary>
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
        /// <summary>Key-value variables for constructing the error message.</summary>
        [JsonProperty("messageVariables")]
        public Dictionary<string, string>? MessageVariables { get; set; }
        [JsonProperty("requiredPermission")]
        public RestPermission? RequiredPermission { get; set; }
    }

    /// <summary>Error response for conflicts caused by a prior platform account link conflict.</summary>
    public class RestErrorResponseWithConflictedUserPlatformAccounts
    {
        /// <summary>AccelByte numeric error code identifying the error type.</summary>
        [JsonProperty("errorCode")]
        public int ErrorCode { get; set; }
        /// <summary>Human-readable description of the error.</summary>
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
        [JsonProperty("messageVariables")]
        public AccountcommonConflictedUserPlatformAccounts? MessageVariables { get; set; }
        /// <summary>Previously linked platform account. Present when error code 10200 occurs and the user attempted to link a different account on the same platform.</summary>
        [JsonProperty("previousLinkedPlatformAccount")]
        public AccountcommonPlatformLinkingHistory? PreviousLinkedPlatformAccount { get; set; }
    }

    /// <summary>Permission entry defining a resource and the allowed actions.</summary>
    public class RestPermission
    {
        /// <summary>Bitmask of permitted actions (1=Create, 2=Read, 4=Update, 8=Delete).</summary>
        [JsonProperty("action")]
        public int Action { get; set; }
        /// <summary>Permission resource string identifying the protected resource.</summary>
        [JsonProperty("resource")]
        public string Resource { get; set; }
    }

}