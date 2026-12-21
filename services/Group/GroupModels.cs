// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace AccelByte.SDK.Services.Group.Models
{
    /// <summary>Request body for assigning a member role, containing the target user's ID.</summary>
    public class ModelsAssignRoleToMemberRequest
    {
        /// <summary>Unique identifier for the user to assign the role to.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Response returned after successfully cancelling a group invitation.</summary>
    public class ModelsCancelInvitationGroupResponse
    {
        /// <summary>Unique identifier for the group whose invitation the operation cancelled.</summary>
        [JsonProperty("groupId")]
        public string GroupId { get; set; }
        /// <summary>Unique identifier for the user whose invitation the operation cancelled.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Request body for creating a new group configuration template.</summary>
    public class ModelsCreateGroupConfigurationRequest
    {
        /// <summary>Whether users can join multiple groups using this configuration. Defaults to false when not specified.</summary>
        [JsonProperty("allowMultiple")]
        public bool AllowMultiple { get; set; }
        /// <summary>Short code that uniquely identifies this group configuration template.</summary>
        [JsonProperty("configurationCode")]
        public string ConfigurationCode { get; set; }
        /// <summary>Human-readable description of this group configuration.</summary>
        [JsonProperty("description")]
        public string Description { get; set; }
        /// <summary>List of global rules that apply to all groups using this configuration.</summary>
        [JsonProperty("globalRules")]
        public List<ModelsRule> GlobalRules { get; set; }
        /// <summary>Unique identifier for the member role assigned to group administrators.</summary>
        [JsonProperty("groupAdminRoleId")]
        public string GroupAdminRoleId { get; set; }
        /// <summary>Maximum number of members a group can have when using this configuration.</summary>
        [JsonProperty("groupMaxMember")]
        public int GroupMaxMember { get; set; }
        /// <summary>Unique identifier for the default role assigned to new group members.</summary>
        [JsonProperty("groupMemberRoleId")]
        public string GroupMemberRoleId { get; set; }
        /// <summary>Display name for this group configuration template.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
    }

    /// <summary>Group configuration details returned after creating or initiating a configuration.</summary>
    public class ModelsCreateGroupConfigurationResponse
    {
        /// <summary>Whether users can join multiple groups using this configuration.</summary>
        [JsonProperty("allowMultiple")]
        public bool AllowMultiple { get; set; }
        /// <summary>Short code that uniquely identifies this group configuration template.</summary>
        [JsonProperty("configurationCode")]
        public string ConfigurationCode { get; set; }
        /// <summary>Human-readable description of this group configuration.</summary>
        [JsonProperty("description")]
        public string Description { get; set; }
        /// <summary>List of global rules applied to all groups using this configuration.</summary>
        [JsonProperty("globalRules")]
        public List<ModelsRuleResponse> GlobalRules { get; set; }
        /// <summary>Unique identifier for the member role assigned to group administrators.</summary>
        [JsonProperty("groupAdminRoleId")]
        public string GroupAdminRoleId { get; set; }
        /// <summary>Maximum number of members a group can have when using this configuration.</summary>
        [JsonProperty("groupMaxMember")]
        public int GroupMaxMember { get; set; }
        /// <summary>Unique identifier for the default role assigned to new group members.</summary>
        [JsonProperty("groupMemberRoleId")]
        public string GroupMemberRoleId { get; set; }
        /// <summary>Display name for this group configuration template.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
    }

    /// <summary>Request body for creating a new custom member role within a group configuration.</summary>
    public class ModelsCreateMemberRoleRequest
    {
        /// <summary>Display name for the member role.</summary>
        [JsonProperty("memberRoleName")]
        public string MemberRoleName { get; set; }
        /// <summary>List of permissions granted to members assigned this role.</summary>
        [JsonProperty("memberRolePermissions")]
        public List<ModelsRolePermission> MemberRolePermissions { get; set; }
    }

    /// <summary>Group configuration details including rules, member roles, and membership settings.</summary>
    public class ModelsGetGroupConfigurationResponse
    {
        /// <summary>Whether users can join multiple groups using this configuration.</summary>
        [JsonProperty("allowMultiple")]
        public bool AllowMultiple { get; set; }
        /// <summary>Short code that uniquely identifies this group configuration template.</summary>
        [JsonProperty("configurationCode")]
        public string ConfigurationCode { get; set; }
        /// <summary>Human-readable description of this group configuration.</summary>
        [JsonProperty("description")]
        public string Description { get; set; }
        /// <summary>List of global rules applied to all groups using this configuration.</summary>
        [JsonProperty("globalRules")]
        public List<ModelsRuleResponse> GlobalRules { get; set; }
        /// <summary>Unique identifier for the member role assigned to group administrators.</summary>
        [JsonProperty("groupAdminRoleId")]
        public string GroupAdminRoleId { get; set; }
        /// <summary>Maximum number of members a group can have when using this configuration.</summary>
        [JsonProperty("groupMaxMember")]
        public int GroupMaxMember { get; set; }
        /// <summary>Unique identifier for the default role assigned to new group members.</summary>
        [JsonProperty("groupMemberRoleId")]
        public string GroupMemberRoleId { get; set; }
        /// <summary>Display name for this group configuration template.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Namespace the group configuration belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
    }

    /// <summary>Request body for retrieving a list of groups by their IDs.</summary>
    public class ModelsGetGroupListRequest
    {
        /// <summary>List of group IDs to retrieve.</summary>
        [JsonProperty("groupIDs")]
        public List<string> GroupIDs { get; set; }
    }

    /// <summary>Paginated list of group member details.</summary>
    public class ModelsGetGroupMemberListResponse
    {
        /// <summary>List of group member information objects for the current page.</summary>
        [JsonProperty("data")]
        public List<ModelsGetUserGroupInformationResponse> Data { get; set; }
        [JsonProperty("paging")]
        public ModelsPagination Paging { get; set; }
    }

    /// <summary>Paginated list of groups.</summary>
    public class ModelsGetGroupsListResponse
    {
        /// <summary>List of group details for the current page.</summary>
        [JsonProperty("data")]
        public List<ModelsGroupResponse> Data { get; set; }
        [JsonProperty("paging")]
        public ModelsPagination Paging { get; set; }
    }

    /// <summary>List of groups returned from a bulk fetch operation.</summary>
    public class ModelsGetGroupsResponse
    {
        /// <summary>List of group details.</summary>
        [JsonProperty("data")]
        public List<ModelsGroupResponse> Data { get; set; }
    }

    /// <summary>Paginated list of join requests for a group.</summary>
    public class ModelsGetMemberRequestsListResponse
    {
        /// <summary>List of join request details for the current page.</summary>
        [JsonProperty("data")]
        public List<ModelsMemberRequestResponse> Data { get; set; }
        [JsonProperty("paging")]
        public ModelsPagination Paging { get; set; }
    }

    /// <summary>Paginated list of member roles.</summary>
    public class ModelsGetMemberRolesListResponse
    {
        /// <summary>List of member role details for the current page.</summary>
        [JsonProperty("data")]
        public List<ModelsMemberRoleResponse> Data { get; set; }
        [JsonProperty("paging")]
        public ModelsPagination Paging { get; set; }
    }

    /// <summary>Group membership details for a specific user, including their roles and join timestamp.</summary>
    public class ModelsGetUserGroupInformationResponse
    {
        /// <summary>Unique identifier for the group.</summary>
        [JsonProperty("groupId")]
        public string GroupId { get; set; }
        /// <summary>Timestamp when the user joined the group. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("joinedAt")]
        public string JoinedAt { get; set; }
        /// <summary>List of role IDs assigned to the user within this group.</summary>
        [JsonProperty("memberRoleId")]
        public List<string> MemberRoleId { get; set; }
        /// <summary>Current membership status of the user in the group.</summary>
        [JsonProperty("status")]
        public ModelsGetUserGroupInformationResponseStatus? Status { get; set; }
        /// <summary>Unique identifier for the user.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsGetUserGroupInformationResponseStatus
    {
        [EnumMember(Value = "JOIN")]
        JOIN,
        [EnumMember(Value = "INVITE")]
        INVITE,
        [EnumMember(Value = "JOINED")]
        JOINED
    }

    /// <summary>Basic group member information including the user's ID and assigned roles.</summary>
    public class ModelsGroupMember
    {
        /// <summary>List of role IDs assigned to this member.</summary>
        [JsonProperty("memberRoleId")]
        public List<string> MemberRoleId { get; set; }
        /// <summary>Unique identifier for the group member.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Full group details including configuration, members, and rule settings.</summary>
    public class ModelsGroupResponse
    {
        /// <summary>Code identifying the configuration template used for this group.</summary>
        [JsonProperty("configurationCode")]
        public string ConfigurationCode { get; set; }
        /// <summary>Timestamp of group creation. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Custom key-value attributes the group admin defines to store additional group metadata.</summary>
        [JsonProperty("customAttributes")]
        public Dictionary<string, object> CustomAttributes { get; set; }
        /// <summary>Human-readable description of the group.</summary>
        [JsonProperty("groupDescription")]
        public string GroupDescription { get; set; }
        /// <summary>URL or path to the group's icon image.</summary>
        [JsonProperty("groupIcon")]
        public string GroupIcon { get; set; }
        /// <summary>Unique identifier for the group.</summary>
        [JsonProperty("groupId")]
        public string GroupId { get; set; }
        /// <summary>Maximum number of members the group can have.</summary>
        [JsonProperty("groupMaxMember")]
        public int GroupMaxMember { get; set; }
        /// <summary>List of users currently in the group.</summary>
        [JsonProperty("groupMembers")]
        public List<ModelsGroupMember> GroupMembers { get; set; }
        /// <summary>Display name of the group.</summary>
        [JsonProperty("groupName")]
        public string GroupName { get; set; }
        /// <summary>Region where the group operates.</summary>
        [JsonProperty("groupRegion")]
        public string GroupRegion { get; set; }
        [JsonProperty("groupRules")]
        public ModelsGroupRuleResponse GroupRules { get; set; }
        /// <summary>Access type of the group. Valid values: OPEN, PRIVATE, PUBLIC.</summary>
        [JsonProperty("groupType")]
        public ModelsGroupResponseGroupType GroupType { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsGroupResponseGroupType
    {
        [EnumMember(Value = "OPEN")]
        OPEN,
        [EnumMember(Value = "PRIVATE")]
        PRIVATE,
        [EnumMember(Value = "PUBLIC")]
        PUBLIC
    }

    /// <summary>Rule set for a group, combining custom rules and predefined configuration rules.</summary>
    public class ModelsGroupRule
    {
        [JsonProperty("groupCustomRule")]
        public object GroupCustomRule { get; set; }
        /// <summary>List of predefined rules inherited from the group configuration.</summary>
        [JsonProperty("groupPredefinedRules")]
        public List<ModelsRule> GroupPredefinedRules { get; set; }
    }

    public class ModelsGroupRuleGroupCustomRule { }

    /// <summary>Rule set returned in a group response, including custom and predefined rules.</summary>
    public class ModelsGroupRuleResponse
    {
        [JsonProperty("groupCustomRule")]
        public object GroupCustomRule { get; set; }
        /// <summary>List of predefined rules included in the group response.</summary>
        [JsonProperty("groupPredefinedRules")]
        public List<ModelsRuleResponse> GroupPredefinedRules { get; set; }
    }

    public class ModelsGroupRuleResponseV1GroupCustomRule { }

    /// <summary>Response returned after a user joins or requests to join a group.</summary>
    public class ModelsJoinGroupResponse
    {
        /// <summary>Unique identifier for the group.</summary>
        [JsonProperty("groupId")]
        public string GroupId { get; set; }
        /// <summary>Membership status of the user after the join operation.</summary>
        [JsonProperty("status")]
        public ModelsJoinGroupResponseStatus Status { get; set; }
        /// <summary>Unique identifier for the user.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsJoinGroupResponseStatus
    {
        [EnumMember(Value = "JOINED")]
        JOINED,
        [EnumMember(Value = "REQUESTED")]
        REQUESTED
    }

    /// <summary>Response after removing a member from the group.</summary>
    public class ModelsKickGroupMemberResponse
    {
        /// <summary>Unique identifier for the group.</summary>
        [JsonProperty("groupId")]
        public string GroupId { get; set; }
        /// <summary>Unique identifier for the user removed from the group.</summary>
        [JsonProperty("kickedUserId")]
        public string KickedUserId { get; set; }
    }

    /// <summary>Response returned after a user leaves a group.</summary>
    public class ModelsLeaveGroupResponse
    {
        /// <summary>Unique identifier for the group the user left.</summary>
        [JsonProperty("groupId")]
        public string GroupId { get; set; }
        /// <summary>Unique identifier for the user who left the group.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Paginated list of group configurations.</summary>
    public class ModelsListConfigurationResponse
    {
        /// <summary>List of group configuration details for the current page.</summary>
        [JsonProperty("data")]
        public List<ModelsGetGroupConfigurationResponse> Data { get; set; }
        [JsonProperty("paging")]
        public ModelsPagination Paging { get; set; }
    }

    /// <summary>Response returned after a user submits a join request or receives an invitation.</summary>
    public class ModelsMemberRequestGroupResponse
    {
        /// <summary>Unique identifier for the group.</summary>
        [JsonProperty("groupId")]
        public string GroupId { get; set; }
        /// <summary>Unique identifier for the requesting or invited user.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Details of a group membership request, including the user, group, and request type.</summary>
    public class ModelsMemberRequestResponse
    {
        /// <summary>Unique identifier for the group.</summary>
        [JsonProperty("groupId")]
        public string GroupId { get; set; }
        /// <summary>Type of membership request, indicating whether the user joined or received an invitation.</summary>
        [JsonProperty("requestType")]
        public ModelsMemberRequestResponseRequestType RequestType { get; set; }
        /// <summary>Unique identifier for the requesting or invited user.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsMemberRequestResponseRequestType
    {
        [EnumMember(Value = "JOIN")]
        JOIN,
        [EnumMember(Value = "INVITE")]
        INVITE
    }

    /// <summary>Member role details including its name and permissions.</summary>
    public class ModelsMemberRoleResponse
    {
        /// <summary>Unique identifier for the member role.</summary>
        [JsonProperty("memberRoleId")]
        public string MemberRoleId { get; set; }
        /// <summary>Display name of the member role.</summary>
        [JsonProperty("memberRoleName")]
        public string MemberRoleName { get; set; }
        /// <summary>List of permissions granted to members assigned this role.</summary>
        [JsonProperty("memberRolePermissions")]
        public List<ModelsRolePermission> MemberRolePermissions { get; set; }
    }

    /// <summary>Pagination cursors for navigating through result sets.</summary>
    public class ModelsPagination
    {
        /// <summary>Cursor pointing to the first page of results.</summary>
        [JsonProperty("first")]
        public string First { get; set; }
        /// <summary>Cursor pointing to the last page of results.</summary>
        [JsonProperty("last")]
        public string Last { get; set; }
        /// <summary>Cursor for retrieving the next page of results.</summary>
        [JsonProperty("next")]
        public string Next { get; set; }
        /// <summary>Cursor for retrieving the previous page of results.</summary>
        [JsonProperty("previous")]
        public string Previous { get; set; }
    }

    /// <summary>Request body for creating a new group.</summary>
    public class ModelsPublicCreateNewGroupRequest
    {
        /// <summary>Code identifying the configuration template to use for this group.</summary>
        [JsonProperty("configurationCode")]
        public string ConfigurationCode { get; set; }
        /// <summary>Custom key-value attributes to store additional group metadata.</summary>
        [JsonProperty("customAttributes")]
        public Dictionary<string, object> CustomAttributes { get; set; }
        /// <summary>Human-readable description of the group.</summary>
        [JsonProperty("groupDescription")]
        public string GroupDescription { get; set; }
        /// <summary>URL or path to the group's icon image.</summary>
        [JsonProperty("groupIcon")]
        public string GroupIcon { get; set; }
        /// <summary>Maximum number of members the group can have.</summary>
        [JsonProperty("groupMaxMember")]
        public int GroupMaxMember { get; set; }
        /// <summary>Display name of the group.</summary>
        [JsonProperty("groupName")]
        public string GroupName { get; set; }
        /// <summary>Region where the group will operate.</summary>
        [JsonProperty("groupRegion")]
        public string GroupRegion { get; set; }
        [JsonProperty("groupRules")]
        public ModelsGroupRule GroupRules { get; set; }
        /// <summary>Access type of the group. Valid values: OPEN, PRIVATE, PUBLIC.</summary>
        [JsonProperty("groupType")]
        public ModelsPublicCreateNewGroupRequestGroupType GroupType { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsPublicCreateNewGroupRequestGroupType
    {
        [EnumMember(Value = "OPEN")]
        OPEN,
        [EnumMember(Value = "PRIVATE")]
        PRIVATE,
        [EnumMember(Value = "PUBLIC")]
        PUBLIC
    }

    /// <summary>Request body for removing a member role from a user.</summary>
    public class ModelsRemoveRoleFromMemberRequest
    {
        /// <summary>Unique identifier for the user to remove the role from.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Permission entry for a member role, specifying a resource and the allowed actions.</summary>
    public class ModelsRolePermission
    {
        /// <summary>Bitmask integer representing the allowed actions on the resource.</summary>
        [JsonProperty("action")]
        public int Action { get; set; }
        /// <summary>Name of the resource this permission applies to.</summary>
        [JsonProperty("resourceName")]
        public string ResourceName { get; set; }
    }

    /// <summary>Rule for a group configuration, specifying which action it applies to and its evaluation criteria.</summary>
    public class ModelsRule
    {
        /// <summary>Action this rule applies to. Valid values: createGroup, joinGroup.</summary>
        [JsonProperty("allowedAction")]
        public ModelsRuleAllowedAction AllowedAction { get; set; }
        /// <summary>List of criteria that define this rule.</summary>
        [JsonProperty("ruleDetail")]
        public List<ModelsRuleInformation> RuleDetail { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsRuleAllowedAction
    {
        [EnumMember(Value = "createGroup")]
        CreateGroup,
        [EnumMember(Value = "joinGroup")]
        JoinGroup
    }

    /// <summary>Rule criterion specifying an attribute, comparison operator, and threshold value.</summary>
    public class ModelsRuleInformation
    {
        /// <summary>Name of the attribute to evaluate, such as a stat or progression field.</summary>
        [JsonProperty("ruleAttribute")]
        public string RuleAttribute { get; set; }
        /// <summary>Comparison operator for evaluating the attribute. Valid values: EQUAL, MAXIMUM, MINIMUM.</summary>
        [JsonProperty("ruleCriteria")]
        public ModelsRuleInformationRuleCriteria RuleCriteria { get; set; }
        /// <summary>Attribute comparison threshold.</summary>
        [JsonProperty("ruleValue")]
        public double RuleValue { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsRuleInformationRuleCriteria
    {
        [EnumMember(Value = "EQUAL")]
        EQUAL,
        [EnumMember(Value = "MAXIMUM")]
        MAXIMUM,
        [EnumMember(Value = "MINIMUM")]
        MINIMUM
    }

    /// <summary>Rule entry returned in a group configuration response.</summary>
    public class ModelsRuleResponse
    {
        /// <summary>Action this rule applies to. Valid values: createGroup, joinGroup.</summary>
        [JsonProperty("allowedAction")]
        public ModelsRuleResponseAllowedAction AllowedAction { get; set; }
        /// <summary>List of criteria that define this rule.</summary>
        [JsonProperty("ruleDetail")]
        public List<ModelsRuleInformation> RuleDetail { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsRuleResponseAllowedAction
    {
        [EnumMember(Value = "createGroup")]
        CreateGroup,
        [EnumMember(Value = "joinGroup")]
        JoinGroup
    }

    /// <summary>Request body for updating the global rules of a group configuration.</summary>
    public class ModelsUpdateGroupConfigurationGlobalRulesRequest
    {
        /// <summary>Updated list of rule criteria for the global rule.</summary>
        [JsonProperty("ruleDetail")]
        public List<ModelsRuleInformation> RuleDetail { get; set; }
    }

    /// <summary>Request body for updating an existing group configuration.</summary>
    public class ModelsUpdateGroupConfigurationRequest
    {
        /// <summary>Updated human-readable description of the group configuration.</summary>
        [JsonProperty("description")]
        public string Description { get; set; }
        /// <summary>Updated maximum number of members a group can have when using this configuration.</summary>
        [JsonProperty("groupMaxMember")]
        public int GroupMaxMember { get; set; }
        /// <summary>Updated display name for this group configuration template.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
    }

    /// <summary>Group configuration details returned after a successful update.</summary>
    public class ModelsUpdateGroupConfigurationResponse
    {
        /// <summary>Whether users can join multiple groups using this configuration.</summary>
        [JsonProperty("allowMultiple")]
        public bool AllowMultiple { get; set; }
        /// <summary>Short code that uniquely identifies this group configuration template.</summary>
        [JsonProperty("configurationCode")]
        public string ConfigurationCode { get; set; }
        /// <summary>Human-readable description of this group configuration.</summary>
        [JsonProperty("description")]
        public string Description { get; set; }
        /// <summary>List of global rules applied to all groups using this configuration.</summary>
        [JsonProperty("globalRules")]
        public List<ModelsRuleResponse> GlobalRules { get; set; }
        /// <summary>Unique identifier for the member role assigned to group administrators.</summary>
        [JsonProperty("groupAdminRoleId")]
        public string GroupAdminRoleId { get; set; }
        /// <summary>Maximum number of members a group can have when using this configuration.</summary>
        [JsonProperty("groupMaxMember")]
        public int GroupMaxMember { get; set; }
        /// <summary>Unique identifier for the default role assigned to new group members.</summary>
        [JsonProperty("groupMemberRoleId")]
        public string GroupMemberRoleId { get; set; }
        /// <summary>Display name for this group configuration template.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
    }

    /// <summary>Request body for updating the custom attributes of a group.</summary>
    public class ModelsUpdateGroupCustomAttributesRequest
    {
        /// <summary>Updated custom key-value attributes for the group.</summary>
        [JsonProperty("customAttributes")]
        public Dictionary<string, object> CustomAttributes { get; set; }
    }

    /// <summary>Request body for updating the custom rule of a group.</summary>
    public class ModelsUpdateGroupCustomRuleRequest
    {
        /// <summary>Updated custom rule data for the group, stored as a free-form JSON object.</summary>
        [JsonProperty("groupCustomRule")]
        public Dictionary<string, object> GroupCustomRule { get; set; }
    }

    /// <summary>Request body for updating a predefined rule for a group.</summary>
    public class ModelsUpdateGroupPredefinedRuleRequest
    {
        /// <summary>Updated list of rule criteria for the predefined rule.</summary>
        [JsonProperty("ruleDetail")]
        public List<ModelsRuleInformation> RuleDetail { get; set; }
    }

    /// <summary>Request body for updating group details.</summary>
    public class ModelsUpdateGroupRequest
    {
        [JsonProperty("customAttributes")]
        public object CustomAttributes { get; set; }
        /// <summary>Updated human-readable description of the group.</summary>
        [JsonProperty("groupDescription")]
        public string GroupDescription { get; set; }
        /// <summary>Updated URL or path to the group's icon image.</summary>
        [JsonProperty("groupIcon")]
        public string GroupIcon { get; set; }
        /// <summary>Updated display name of the group.</summary>
        [JsonProperty("groupName")]
        public string GroupName { get; set; }
        /// <summary>Updated region where the group operates.</summary>
        [JsonProperty("groupRegion")]
        public string GroupRegion { get; set; }
        /// <summary>Updated access type of the group. Valid values: OPEN, PRIVATE, PUBLIC.</summary>
        [JsonProperty("groupType")]
        public ModelsUpdateGroupRequestGroupType GroupType { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsUpdateGroupRequestGroupType
    {
        [EnumMember(Value = "OPEN")]
        OPEN,
        [EnumMember(Value = "PRIVATE")]
        PRIVATE,
        [EnumMember(Value = "PUBLIC")]
        PUBLIC
    }

    public class ModelsUpdateGroupRequestV1CustomAttributes { }

    /// <summary>Request body for updating the permissions of a member role.</summary>
    public class ModelsUpdateMemberRolePermissionsRequest
    {
        /// <summary>Updated list of permissions for the member role.</summary>
        [JsonProperty("memberRolePermissions")]
        public List<ModelsRolePermission> MemberRolePermissions { get; set; }
    }

    /// <summary>Request body for renaming a member role.</summary>
    public class ModelsUpdateMemberRoleRequest
    {
        /// <summary>Updated display name for the member role.</summary>
        [JsonProperty("memberRoleName")]
        public string MemberRoleName { get; set; }
    }

    /// <summary>Response returned after inviting a user to join a group.</summary>
    public class ModelsUserInvitationResponse
    {
        /// <summary>Unique identifier for the group that received the invitation.</summary>
        [JsonProperty("groupId")]
        public string GroupId { get; set; }
        /// <summary>Unique identifier for the invited user.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Standard error response returned when a request fails.</summary>
    public class ResponseErrorResponse
    {
        /// <summary>Numeric code identifying the type of error.</summary>
        [JsonProperty("errorCode")]
        public int ErrorCode { get; set; }
        /// <summary>Human-readable message describing the error.</summary>
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
    }

}