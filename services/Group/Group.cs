// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System.Collections.Generic;
using System.Threading.Tasks;
using AccelByte.SDK;
using GroupModels = AccelByte.SDK.Services.Group.Models;

namespace AccelByte.SDK.Services.Group
{




    public class Group : IAccelByteService
    {
        private readonly IAccelByteInstance _sdk;

        // Use the sdk.Group() extension method to obtain an instance.
        internal Group(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public GroupGroupDefinitionsAccessor GroupDefinitions
        {
            get { return new GroupGroupDefinitionsAccessor(_sdk); }
        }

        public GroupGroupsAccessor Groups
        {
            get { return new GroupGroupsAccessor(_sdk); }
        }

        public GroupMembershipAccessor Membership
        {
            get { return new GroupMembershipAccessor(_sdk); }
        }

        public GroupRolesAccessor Roles
        {
            get { return new GroupRolesAccessor(_sdk); }
        }

        public GroupRequestsAccessor Requests
        {
            get { return new GroupRequestsAccessor(_sdk); }
        }

    }


    public class GroupGroupDefinitionsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal GroupGroupDefinitionsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public GroupGroupDefinitionsAdminAccessor Admin
        {
            get { return new GroupGroupDefinitionsAdminAccessor(_sdk); }
        }

    }

    public class GroupGroupDefinitionsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal GroupGroupDefinitionsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<GroupModels.ModelsListConfigurationResponse> ListAsync(
            AdminGroupDefinitionsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGroupDefinitionsResource(_sdk).ListAsync(req, ct);
        }

        public Task<GroupModels.ModelsCreateGroupConfigurationResponse> CreateAsync(
            AdminGroupDefinitionsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGroupDefinitionsResource(_sdk).CreateAsync(req, ct);
        }

        public Task<GroupModels.ModelsCreateGroupConfigurationResponse> SetDefaultAsync(
            AdminGroupDefinitionsSetDefaultRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGroupDefinitionsResource(_sdk).SetDefaultAsync(req, ct);
        }

        public Task<GroupModels.ModelsGetGroupConfigurationResponse> GetAsync(
            AdminGroupDefinitionsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGroupDefinitionsResource(_sdk).GetAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminGroupDefinitionsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGroupDefinitionsResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<GroupModels.ModelsUpdateGroupConfigurationResponse> UpdateAsync(
            AdminGroupDefinitionsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGroupDefinitionsResource(_sdk).UpdateAsync(req, ct);
        }

        public Task<GroupModels.ModelsUpdateGroupConfigurationResponse> UpdateGlobalRuleAsync(
            AdminGroupDefinitionsUpdateGlobalRuleRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGroupDefinitionsResource(_sdk).UpdateGlobalRuleAsync(req, ct);
        }

        public Task<GroupModels.ModelsUpdateGroupConfigurationResponse> DeleteGlobalRuleAsync(
            AdminGroupDefinitionsDeleteGlobalRuleRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGroupDefinitionsResource(_sdk).DeleteGlobalRuleAsync(req, ct);
        }

    }


    public class GroupGroupsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal GroupGroupsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public GroupGroupsAdminAccessor Admin
        {
            get { return new GroupGroupsAdminAccessor(_sdk); }
        }

        public Task<GroupModels.ModelsGetGroupsListResponse> ListAsync(
            GroupsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GroupsResource(_sdk).ListAsync(req, ct);
        }

        [System.Obsolete("Deprecated: use CreateAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<GroupModels.ModelsGroupResponse> CreateV1Async(
            GroupsCreateV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new GroupsResource(_sdk).CreateV1Async(req, ct);
        }

        public Task<GroupModels.ModelsGroupResponse> GetAsync(
            GroupsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GroupsResource(_sdk).GetAsync(req, ct);
        }

        [System.Obsolete("Deprecated: use SetAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<GroupModels.ModelsGroupResponse> SetV1Async(
            GroupsSetV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new GroupsResource(_sdk).SetV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use DeleteAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task DeleteV1Async(
            GroupsDeleteV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new GroupsResource(_sdk).DeleteV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use UpdateAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<GroupModels.ModelsGroupResponse> UpdateV1Async(
            GroupsUpdateV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new GroupsResource(_sdk).UpdateV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use UpdateCustomAttributesAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<GroupModels.ModelsGroupResponse> UpdateCustomAttributesV1Async(
            GroupsUpdateCustomAttributesV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new GroupsResource(_sdk).UpdateCustomAttributesV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use UpdateCustomRuleAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<GroupModels.ModelsGroupResponse> UpdateCustomRuleV1Async(
            GroupsUpdateCustomRuleV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new GroupsResource(_sdk).UpdateCustomRuleV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use UpdatePredefinedRuleAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<GroupModels.ModelsGroupResponse> UpdatePredefinedRuleV1Async(
            GroupsUpdatePredefinedRuleV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new GroupsResource(_sdk).UpdatePredefinedRuleV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use DeletePredefinedRuleAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task DeletePredefinedRuleV1Async(
            GroupsDeletePredefinedRuleV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new GroupsResource(_sdk).DeletePredefinedRuleV1Async(req, ct);
        }

        public Task<GroupModels.ModelsGroupResponse> CreateAsync(
            GroupsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GroupsResource(_sdk).CreateAsync(req, ct);
        }

        public Task<GroupModels.ModelsGetGroupsResponse> BulkGetAsync(
            GroupsBulkGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GroupsResource(_sdk).BulkGetAsync(req, ct);
        }

        public Task<GroupModels.ModelsGroupResponse> SetAsync(
            GroupsSetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GroupsResource(_sdk).SetAsync(req, ct);
        }

        public Task DeleteAsync(
            GroupsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GroupsResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<GroupModels.ModelsGroupResponse> UpdateAsync(
            GroupsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GroupsResource(_sdk).UpdateAsync(req, ct);
        }

        public Task<GroupModels.ModelsGroupResponse> UpdateCustomAttributesAsync(
            GroupsUpdateCustomAttributesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GroupsResource(_sdk).UpdateCustomAttributesAsync(req, ct);
        }

        public Task<GroupModels.ModelsGroupResponse> UpdateCustomRuleAsync(
            GroupsUpdateCustomRuleRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GroupsResource(_sdk).UpdateCustomRuleAsync(req, ct);
        }

        public Task<GroupModels.ModelsGroupResponse> UpdatePredefinedRuleAsync(
            GroupsUpdatePredefinedRuleRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GroupsResource(_sdk).UpdatePredefinedRuleAsync(req, ct);
        }

        public Task DeletePredefinedRuleAsync(
            GroupsDeletePredefinedRuleRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GroupsResource(_sdk).DeletePredefinedRuleAsync(req, ct);
        }

    }

    public class GroupGroupsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal GroupGroupsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<GroupModels.ModelsGetGroupsListResponse> ListAsync(
            AdminGroupsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGroupsResource(_sdk).ListAsync(req, ct);
        }

        public Task<GroupModels.ModelsGroupResponse> GetAsync(
            AdminGroupsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGroupsResource(_sdk).GetAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminGroupsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGroupsResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<GroupModels.ModelsGetGroupsResponse> BulkGetAsync(
            AdminGroupsBulkGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGroupsResource(_sdk).BulkGetAsync(req, ct);
        }

    }


    public class GroupMembershipAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal GroupMembershipAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public GroupMembershipAdminAccessor Admin
        {
            get { return new GroupMembershipAdminAccessor(_sdk); }
        }

        public Task<GroupModels.ModelsGetGroupMemberListResponse> ListAsync(
            MembershipListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new MembershipResource(_sdk).ListAsync(req, ct);
        }

        [System.Obsolete("Deprecated: use LeaveAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<GroupModels.ModelsLeaveGroupResponse> LeaveV1Async(
            MembershipLeaveV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new MembershipResource(_sdk).LeaveV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use GetAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<GroupModels.ModelsGetUserGroupInformationResponse> GetV1Async(
            MembershipGetV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new MembershipResource(_sdk).GetV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use KickAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<GroupModels.ModelsKickGroupMemberResponse> KickV1Async(
            MembershipKickV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new MembershipResource(_sdk).KickV1Async(req, ct);
        }

        public Task<GroupModels.ModelsLeaveGroupResponse> LeaveAsync(
            MembershipLeaveRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new MembershipResource(_sdk).LeaveAsync(req, ct);
        }

        public Task<GroupModels.ModelsGetGroupMemberListResponse> ListMyJoinedAsync(
            MembershipListMyJoinedRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new MembershipResource(_sdk).ListMyJoinedAsync(req, ct);
        }

        public Task<GroupModels.ModelsKickGroupMemberResponse> KickAsync(
            MembershipKickRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new MembershipResource(_sdk).KickAsync(req, ct);
        }

        public Task<GroupModels.ModelsGetUserGroupInformationResponse> GetAsync(
            MembershipGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new MembershipResource(_sdk).GetAsync(req, ct);
        }

    }

    public class GroupMembershipAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal GroupMembershipAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<GroupModels.ModelsGetGroupMemberListResponse> ListAsync(
            AdminMembershipListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminMembershipResource(_sdk).ListAsync(req, ct);
        }

        public Task<GroupModels.ModelsGetGroupMemberListResponse> ListJoinedAsync(
            AdminMembershipListJoinedRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminMembershipResource(_sdk).ListJoinedAsync(req, ct);
        }

        public Task<GroupModels.ModelsGetUserGroupInformationResponse> GetAsync(
            AdminMembershipGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminMembershipResource(_sdk).GetAsync(req, ct);
        }

    }


    public class GroupRolesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal GroupRolesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public GroupRolesAdminAccessor Admin
        {
            get { return new GroupRolesAdminAccessor(_sdk); }
        }

        [System.Obsolete("Deprecated: use ListAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<GroupModels.ModelsGetMemberRolesListResponse> ListV1Async(
            RolesListV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new RolesResource(_sdk).ListV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use UpdateAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<GroupModels.ModelsGetUserGroupInformationResponse> UpdateV1Async(
            RolesUpdateV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new RolesResource(_sdk).UpdateV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use DeleteAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task DeleteV1Async(
            RolesDeleteV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new RolesResource(_sdk).DeleteV1Async(req, ct);
        }

        public Task<GroupModels.ModelsGetMemberRolesListResponse> ListAsync(
            RolesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new RolesResource(_sdk).ListAsync(req, ct);
        }

        public Task<GroupModels.ModelsGetUserGroupInformationResponse> UpdateAsync(
            RolesUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new RolesResource(_sdk).UpdateAsync(req, ct);
        }

        public Task DeleteAsync(
            RolesDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new RolesResource(_sdk).DeleteAsync(req, ct);
        }

    }

    public class GroupRolesAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal GroupRolesAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<GroupModels.ModelsGetMemberRolesListResponse> ListAsync(
            AdminRolesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRolesResource(_sdk).ListAsync(req, ct);
        }

        public Task<GroupModels.ModelsMemberRoleResponse> CreateAsync(
            AdminRolesCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRolesResource(_sdk).CreateAsync(req, ct);
        }

        public Task<GroupModels.ModelsMemberRoleResponse> GetAsync(
            AdminRolesGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRolesResource(_sdk).GetAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminRolesDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRolesResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<GroupModels.ModelsMemberRoleResponse> UpdateAsync(
            AdminRolesUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRolesResource(_sdk).UpdateAsync(req, ct);
        }

        public Task<GroupModels.ModelsMemberRoleResponse> UpdatePermissionsAsync(
            AdminRolesUpdatePermissionsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRolesResource(_sdk).UpdatePermissionsAsync(req, ct);
        }

    }


    public class GroupRequestsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal GroupRequestsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        [System.Obsolete("Deprecated: use AcceptInvitationAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<GroupModels.ModelsMemberRequestGroupResponse> AcceptInvitationV1Async(
            RequestsAcceptInvitationV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new RequestsResource(_sdk).AcceptInvitationV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use RejectInvitationAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<GroupModels.ModelsMemberRequestGroupResponse> RejectInvitationV1Async(
            RequestsRejectInvitationV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new RequestsResource(_sdk).RejectInvitationV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use JoinAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<GroupModels.ModelsJoinGroupResponse> JoinV1Async(
            RequestsJoinV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new RequestsResource(_sdk).JoinV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use CancelInvitationAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<GroupModels.ModelsMemberRequestGroupResponse> CancelInvitationV1Async(
            RequestsCancelInvitationV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new RequestsResource(_sdk).CancelInvitationV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use ListJoinsAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<GroupModels.ModelsGetMemberRequestsListResponse> ListJoinsV1Async(
            RequestsListJoinsV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new RequestsResource(_sdk).ListJoinsV1Async(req, ct);
        }

        public Task<GroupModels.ModelsGetMemberRequestsListResponse> ListInvitationAsync(
            RequestsListInvitationRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new RequestsResource(_sdk).ListInvitationAsync(req, ct);
        }

        [System.Obsolete("Deprecated: use InviteAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<GroupModels.ModelsUserInvitationResponse> InviteV1Async(
            RequestsInviteV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new RequestsResource(_sdk).InviteV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use AcceptJoinAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<GroupModels.ModelsMemberRequestGroupResponse> AcceptJoinV1Async(
            RequestsAcceptJoinV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new RequestsResource(_sdk).AcceptJoinV1Async(req, ct);
        }

        [System.Obsolete("Deprecated: use RejectJoinAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<GroupModels.ModelsMemberRequestGroupResponse> RejectJoinV1Async(
            RequestsRejectJoinV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new RequestsResource(_sdk).RejectJoinV1Async(req, ct);
        }

        public Task<GroupModels.ModelsMemberRequestGroupResponse> AcceptInvitationAsync(
            RequestsAcceptInvitationRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new RequestsResource(_sdk).AcceptInvitationAsync(req, ct);
        }

        public Task<GroupModels.ModelsMemberRequestGroupResponse> RejectInvitationAsync(
            RequestsRejectInvitationRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new RequestsResource(_sdk).RejectInvitationAsync(req, ct);
        }

        public Task<GroupModels.ModelsGetMemberRequestsListResponse> ListInvitationsAsync(
            RequestsListInvitationsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new RequestsResource(_sdk).ListInvitationsAsync(req, ct);
        }

        public Task<GroupModels.ModelsJoinGroupResponse> JoinAsync(
            RequestsJoinRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new RequestsResource(_sdk).JoinAsync(req, ct);
        }

        public Task<GroupModels.ModelsGetMemberRequestsListResponse> ListJoinsAsync(
            RequestsListJoinsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new RequestsResource(_sdk).ListJoinsAsync(req, ct);
        }

        public Task<GroupModels.ModelsGetMemberRequestsListResponse> ListMyJoinRequestsAsync(
            RequestsListMyJoinRequestsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new RequestsResource(_sdk).ListMyJoinRequestsAsync(req, ct);
        }

        public Task<GroupModels.ModelsUserInvitationResponse> InviteAsync(
            RequestsInviteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new RequestsResource(_sdk).InviteAsync(req, ct);
        }

        public Task<GroupModels.ModelsCancelInvitationGroupResponse> CancelInvitationAsync(
            RequestsCancelInvitationRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new RequestsResource(_sdk).CancelInvitationAsync(req, ct);
        }

        public Task<GroupModels.ModelsMemberRequestGroupResponse> AcceptJoinAsync(
            RequestsAcceptJoinRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new RequestsResource(_sdk).AcceptJoinAsync(req, ct);
        }

        public Task<GroupModels.ModelsMemberRequestGroupResponse> RejectJoinAsync(
            RequestsRejectJoinRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new RequestsResource(_sdk).RejectJoinAsync(req, ct);
        }

    }


    public static class GroupExtensions
    {
        public static Group Group(this IAccelByteInstance sdk)
        {
            sdk.RegisterService<Group>((s) => new Group(s));
            return sdk.Get<Group>();
        }
    }
}