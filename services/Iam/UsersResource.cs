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
using IamModels = AccelByte.SDK.Services.Iam.Models;

namespace AccelByte.SDK.Services.Iam
{




    // UsersGetLinkingStatusRequest — Retrieves the async account linking progress status
    // GET /iam/v3/public/namespaces/{namespace}/requests/{requestId}/async/status
    public class UsersGetLinkingStatusRequest
    {
        // Required
        public string RequestId { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersGetLinkingStatusRequest(string requestId)
        {
            RequestId = requestId;
        }
    }

    // UsersSearchRequest — Searches for users by display name, username, or third-party display name
    // GET /iam/v3/public/namespaces/{namespace}/users
    public class UsersSearchRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string By { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string PlatformBy { get; set; }
        public string PlatformId { get; set; }
        public string Query { get; set; }

        public UsersSearchRequest()
        {
        }
    }

    // UsersCreateV3Request — Creates a new user account
    // POST /iam/v3/public/namespaces/{namespace}/users
    public class UsersCreateV3Request
    {
        // Required
        public IamModels.ModelUserCreateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersCreateV3Request(IamModels.ModelUserCreateRequest body)
        {
            Body = body;
        }
    }

    // UsersCheckAvailabilityRequest — Checks whether a user account field value is available
    // GET /iam/v3/public/namespaces/{namespace}/users/availability
    public class UsersCheckAvailabilityRequest
    {
        // Required
        public string Field { get; }
        public string Query { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersCheckAvailabilityRequest(string field, string query)
        {
            Field = field;
            Query = query;
        }
    }

    // UsersSendVerificationCodeRequest — Sends a verification code to a new account's email address
    // POST /iam/v3/public/namespaces/{namespace}/users/code/request
    public class UsersSendVerificationCodeRequest
    {
        // Required
        public IamModels.ModelSendRegisterVerificationCodeRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersSendVerificationCodeRequest(IamModels.ModelSendRegisterVerificationCodeRequest body)
        {
            Body = body;
        }
    }

    // UsersValidateRegistrationCodeRequest — Verifies the registration code
    // POST /iam/v3/public/namespaces/{namespace}/users/code/verify
    public class UsersValidateRegistrationCodeRequest
    {
        // Required
        public IamModels.ModelVerifyRegistrationCode Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersValidateRegistrationCodeRequest(IamModels.ModelVerifyRegistrationCode body)
        {
            Body = body;
        }
    }

    // UsersRequestPasswordResetRequest — Requests a password reset code
    // POST /iam/v3/public/namespaces/{namespace}/users/forgot
    public class UsersRequestPasswordResetRequest
    {
        // Required
        public IamModels.ModelForgotPasswordRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersRequestPasswordResetRequest(IamModels.ModelForgotPasswordRequest body)
        {
            Body = body;
        }
    }

    // UsersValidateInputRequest — Validates user input against configured validation rules
    // POST /iam/v3/public/namespaces/{namespace}/users/input/validation
    public class UsersValidateInputRequest
    {
        // Required
        public IamModels.ModelUserInputValidationRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersValidateInputRequest(IamModels.ModelUserInputValidationRequest body)
        {
            Body = body;
        }
    }

    // UsersGetInvitationRequest — Retrieves a user invitation
    // GET /iam/v3/public/namespaces/{namespace}/users/invite/{invitationId}
    public class UsersGetInvitationRequest
    {
        // Required
        public string InvitationId { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersGetInvitationRequest(string invitationId)
        {
            InvitationId = invitationId;
        }
    }

    // UsersCreateFromInvitationV3Request — Creates a user account from an invitation
    // POST /iam/v3/public/namespaces/{namespace}/users/invite/{invitationId}
    public class UsersCreateFromInvitationV3Request
    {
        // Required
        public string InvitationId { get; }
        public IamModels.ModelUserCreateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersCreateFromInvitationV3Request(string invitationId, IamModels.ModelUserCreateRequest body)
        {
            InvitationId = invitationId;
            Body = body;
        }
    }

    // UsersSetMyRequest — Updates the current user's profile
    // PUT /iam/v3/public/namespaces/{namespace}/users/me
    public class UsersSetMyRequest
    {
        // Required
        public IamModels.ModelPublicUserUpdateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersSetMyRequest(IamModels.ModelPublicUserUpdateRequest body)
        {
            Body = body;
        }
    }

    // UsersUpdateMyV3Request — Updates the current user's profile
    // PATCH /iam/v3/public/namespaces/{namespace}/users/me
    public class UsersUpdateMyV3Request
    {
        // Required
        public IamModels.ModelPublicUserUpdateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersUpdateMyV3Request(IamModels.ModelPublicUserUpdateRequest body)
        {
            Body = body;
        }
    }

    // UsersSendMyVerificationCodeRequest — Sends a verification code to the current user's email address
    // POST /iam/v3/public/namespaces/{namespace}/users/me/code/request
    public class UsersSendMyVerificationCodeRequest
    {
        // Required
        public IamModels.ModelSendVerificationCodeRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersSendMyVerificationCodeRequest(IamModels.ModelSendVerificationCodeRequest body)
        {
            Body = body;
        }
    }

    // UsersValidateCodeRequest — Validates or consumes a verification code for the current user
    // POST /iam/v3/public/namespaces/{namespace}/users/me/code/verify
    public class UsersValidateCodeRequest
    {
        // Required
        public IamModels.ModelUserVerificationRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersValidateCodeRequest(IamModels.ModelUserVerificationRequest body)
        {
            Body = body;
        }
    }

    // UsersUpgradeAndValidateMyRequest — Verifies or consumes a code to upgrade a headless account
    // POST /iam/v3/public/namespaces/{namespace}/users/me/headless/code/verify
    public class UsersUpgradeAndValidateMyRequest
    {
        // Required
        public IamModels.ModelUpgradeHeadlessAccountWithVerificationCodeRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersUpgradeAndValidateMyRequest(IamModels.ModelUpgradeHeadlessAccountWithVerificationCodeRequest body)
        {
            Body = body;
        }
    }

    // UsersStartUpgradeMyV3Request — Upgrades a headless account to a full account with email
    // POST /iam/v3/public/namespaces/{namespace}/users/me/headless/verify
    public class UsersStartUpgradeMyV3Request
    {
        // Required
        public IamModels.ModelUpgradeHeadlessAccountV3Request Body { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? NeedVerificationCode { get; set; }

        public UsersStartUpgradeMyV3Request(IamModels.ModelUpgradeHeadlessAccountV3Request body)
        {
            Body = body;
        }
    }

    // UsersUpdateMyPasswordRequest — Updates the current user's password
    // PUT /iam/v3/public/namespaces/{namespace}/users/me/password
    public class UsersUpdateMyPasswordRequest
    {
        // Required
        public IamModels.ModelUserPasswordUpdateV3Request Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersUpdateMyPasswordRequest(IamModels.ModelUserPasswordUpdateV3Request body)
        {
            Body = body;
        }
    }

    // UsersCreateFromPublisherRequest — Creates a game namespace user from a publisher account
    // POST /iam/v3/public/namespaces/{namespace}/users/me/platforms/justice/{targetNamespace}
    public class UsersCreateFromPublisherRequest
    {
        // Required
        public string TargetNamespace { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersCreateFromPublisherRequest(string targetNamespace)
        {
            TargetNamespace = targetNamespace;
        }
    }

    // UsersLinkPlatformAccountRequest — Links the current user's account to a third-party platform
    // POST /iam/v3/public/namespaces/{namespace}/users/me/platforms/{platformId}
    public class UsersLinkPlatformAccountRequest
    {
        // Required
        public string PlatformId { get; }
        public string Ticket { get; }

        // Optional
        public string Namespace { get; set; }
        public string AppId { get; set; }
        public string CodeVerifier { get; set; }
        public string RedirectUri { get; set; }

        public UsersLinkPlatformAccountRequest(string platformId, string ticket)
        {
            PlatformId = platformId;
            Ticket = ticket;
        }
    }

    // UsersUnlinkPlatformAllRequest — Unlinks the current user's account from a platform across all namespaces
    // DELETE /iam/v3/public/namespaces/{namespace}/users/me/platforms/{platformId}/all
    public class UsersUnlinkPlatformAllRequest
    {
        // Required
        public string PlatformId { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersUnlinkPlatformAllRequest(string platformId)
        {
            PlatformId = platformId;
        }
    }

    // UsersForceLinkPlatformRequest — Links the current user's account to a platform, overriding any existing link.
    // POST /iam/v3/public/namespaces/{namespace}/users/me/platforms/{platformId}/force
    public class UsersForceLinkPlatformRequest
    {
        // Required
        public string PlatformId { get; }
        public string Ticket { get; }

        // Optional
        public string Namespace { get; set; }
        public string AppId { get; set; }
        public string CodeVerifier { get; set; }
        public string RedirectUri { get; set; }

        public UsersForceLinkPlatformRequest(string platformId, string ticket)
        {
            PlatformId = platformId;
            Ticket = ticket;
        }
    }

    // UsersGetPlatformWebLinkRequest — Generates a third-party platform login URL for web account linking
    // GET /iam/v3/public/namespaces/{namespace}/users/me/platforms/{platformId}/web/link
    public class UsersGetPlatformWebLinkRequest
    {
        // Required
        public string PlatformId { get; }

        // Optional
        public string Namespace { get; set; }
        public string ClientId { get; set; }
        public string RedirectUri { get; set; }

        public UsersGetPlatformWebLinkRequest(string platformId)
        {
            PlatformId = platformId;
        }
    }

    // UsersHandleWebAuthCallbackRequest — Creates the third-party platform account link after the authorization redirect.
    // GET /iam/v3/public/namespaces/{namespace}/users/me/platforms/{platformId}/web/link/establish
    public class UsersHandleWebAuthCallbackRequest
    {
        // Required
        public string PlatformId { get; }
        public string State { get; }

        // Optional
        public string Namespace { get; set; }
        public string Code { get; set; }

        public UsersHandleWebAuthCallbackRequest(string platformId, string state)
        {
            PlatformId = platformId;
            State = state;
        }
    }

    // UsersResolveWebAuthRedirectRequest — Processes the third-party web link callback and returns link status
    // POST /iam/v3/public/namespaces/{namespace}/users/me/platforms/{platformId}/web/link/process
    public class UsersResolveWebAuthRedirectRequest
    {
        // Required
        public string PlatformId { get; }
        public string State { get; }

        // Optional
        public string Namespace { get; set; }
        public string Code { get; set; }

        public UsersResolveWebAuthRedirectRequest(string platformId, string state)
        {
            PlatformId = platformId;
            State = state;
        }
    }

    // UsersGetPlatformWebReauthRequest — Initiate Platform Web Re-authentication
    // GET /iam/v3/public/namespaces/{namespace}/users/me/platforms/{platformId}/web/reauth
    public class UsersGetPlatformWebReauthRequest
    {
        // Required
        public string PlatformId { get; }
        public string Operation { get; }

        // Optional
        public string Namespace { get; set; }
        public string ClientId { get; set; }
        public string RedirectUri { get; set; }

        public UsersGetPlatformWebReauthRequest(string platformId, string operation)
        {
            PlatformId = platformId;
            Operation = operation;
        }
    }

    // UsersProcessPlatformWebReauthCallbackRequest — Platform Web Re-auth Callback
    // GET /iam/v3/public/namespaces/{namespace}/users/me/platforms/{platformId}/web/reauth/establish
    public class UsersProcessPlatformWebReauthCallbackRequest
    {
        // Required
        public string PlatformId { get; }
        public string State { get; }

        // Optional
        public string Namespace { get; set; }
        public string Code { get; set; }

        public UsersProcessPlatformWebReauthCallbackRequest(string platformId, string state)
        {
            PlatformId = platformId;
            State = state;
        }
    }

    // UsersProcessPlatformWebReauthRedirectRequest — Complete Platform Web Re-auth
    // POST /iam/v3/public/namespaces/{namespace}/users/me/platforms/{platformId}/web/reauth/process
    public class UsersProcessPlatformWebReauthRedirectRequest
    {
        // Required
        public string PlatformId { get; }
        public string State { get; }

        // Optional
        public string Namespace { get; set; }
        public string Code { get; set; }

        public UsersProcessPlatformWebReauthRedirectRequest(string platformId, string state)
        {
            PlatformId = platformId;
            State = state;
        }
    }

    // UsersListLinkedPlatformsRequest — Retrieves users' basic info and linked third-party platform info
    // POST /iam/v3/public/namespaces/{namespace}/users/platforms
    public class UsersListLinkedPlatformsRequest
    {
        // Required
        public IamModels.ModelUsersPlatformInfosRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersListLinkedPlatformsRequest(IamModels.ModelUsersPlatformInfosRequest body)
        {
            Body = body;
        }
    }

    // UsersResetPasswordRequest — Resets a user's password
    // POST /iam/v3/public/namespaces/{namespace}/users/reset
    public class UsersResetPasswordRequest
    {
        // Required
        public IamModels.ModelResetPasswordRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersResetPasswordRequest(IamModels.ModelResetPasswordRequest body)
        {
            Body = body;
        }
    }

    // UsersListBansRequest — Retrieves ban records for a user
    // GET /iam/v3/public/namespaces/{namespace}/users/{userId}/bans
    public class UsersListBansRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? ActiveOnly { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public UsersListBansRequest(string userId)
        {
            UserId = userId;
        }
    }

    // UsersListDistinctActivePlatformAccountsRequest — Retrieves distinct platform accounts linked to a user
    // GET /iam/v3/public/namespaces/{namespace}/users/{userId}/distinctPlatforms
    public class UsersListDistinctActivePlatformAccountsRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersListDistinctActivePlatformAccountsRequest(string userId)
        {
            UserId = userId;
        }
    }

    // UsersGetInformationRequest — Retrieves a user's profile and linked platform accounts
    // GET /iam/v3/public/namespaces/{namespace}/users/{userId}/information
    public class UsersGetInformationRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersGetInformationRequest(string userId)
        {
            UserId = userId;
        }
    }

    // UsersGetLoginHistoryRequest — Retrieves login history for a user
    // GET /iam/v3/public/namespaces/{namespace}/users/{userId}/logins/histories
    public class UsersGetLoginHistoryRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public double? After { get; set; }
        public double? Before { get; set; }
        public long? Limit { get; set; }

        public UsersGetLoginHistoryRequest(string userId)
        {
            UserId = userId;
        }
    }

    // UsersListPlatformAccountsRequest — Retrieves platform accounts linked to a user
    // GET /iam/v3/public/namespaces/{namespace}/users/{userId}/platforms
    public class UsersListPlatformAccountsRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public string After { get; set; }
        public string Before { get; set; }
        public long? Limit { get; set; }
        public string PlatformId { get; set; }

        public UsersListPlatformAccountsRequest(string userId)
        {
            UserId = userId;
        }
    }

    // UsersListAccelbyteAccountsRequest — Retrieves Justice platform accounts for a user
    // GET /iam/v3/public/namespaces/{namespace}/users/{userId}/platforms/justice
    public class UsersListAccelbyteAccountsRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersListAccelbyteAccountsRequest(string userId)
        {
            UserId = userId;
        }
    }

    // UsersForceLinkPlatformWithProgressionRequest — Links a platform account and transfers game progression, overriding any existing link.
    // POST /iam/v3/public/namespaces/{namespace}/users/{userId}/platforms/linkWithProgression
    public class UsersForceLinkPlatformWithProgressionRequest
    {
        // Required
        public string UserId { get; }
        public IamModels.ModelLinkPlatformAccountWithProgressionRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersForceLinkPlatformWithProgressionRequest(string userId, IamModels.ModelLinkPlatformAccountWithProgressionRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // UsersGetPublisherRequest — Retrieves the publisher account for a user
    // GET /iam/v3/public/namespaces/{namespace}/users/{userId}/publisher
    public class UsersGetPublisherRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersGetPublisherRequest(string userId)
        {
            UserId = userId;
        }
    }

    // UsersValidatePasswordRequest — Validates a user's password
    // POST /iam/v3/public/namespaces/{namespace}/users/{userId}/validate
    public class UsersValidatePasswordRequest
    {
        // Required
        public string UserId { get; }
        public string Password { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersValidatePasswordRequest(string userId, string password)
        {
            UserId = userId;
            Password = password;
        }
    }

    // UsersRequestPasswordResetGlobalRequest — Requests a password reset code
    // POST /iam/v3/public/users/forgot
    public class UsersRequestPasswordResetGlobalRequest
    {
        // Required
        public IamModels.ModelForgotPasswordWithoutNamespaceRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersRequestPasswordResetGlobalRequest(IamModels.ModelForgotPasswordWithoutNamespaceRequest body)
        {
            Body = body;
        }
    }

    // UsersGetMyRequest — Retrieves the current user's profile
    // GET /iam/v3/public/users/me
    public class UsersGetMyRequest
    {
        // Optional
        public string Namespace { get; set; }
        public bool? IncludeAllPlatforms { get; set; }

        public UsersGetMyRequest()
        {
        }
    }

    // UsersSendVerificationCodeForwardRequest — Sends a verification code using an upgrade token
    // POST /iam/v3/public/users/me/code/request/forward
    public class UsersSendVerificationCodeForwardRequest
    {
        // Required
        public IamModels.ModelSendVerificationCodeRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersSendVerificationCodeForwardRequest(IamModels.ModelSendVerificationCodeRequest body)
        {
            Body = body;
        }
    }

    // UsersGetMyLinkingConflictRequest — Retrieves linking conflicts when linking a headless account to a full account
    // GET /iam/v3/public/users/me/headless/link/conflict
    public class UsersGetMyLinkingConflictRequest
    {
        // Required
        public string OneTimeLinkCode { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersGetMyLinkingConflictRequest(string oneTimeLinkCode)
        {
            OneTimeLinkCode = oneTimeLinkCode;
        }
    }

    // UsersLinkMyHeadlessAccountRequest — Links a headless account to the current full account
    // POST /iam/v3/public/users/me/headless/linkWithProgression
    public class UsersLinkMyHeadlessAccountRequest
    {
        // Required
        public IamModels.ModelLinkHeadlessAccountRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersLinkMyHeadlessAccountRequest(IamModels.ModelLinkHeadlessAccountRequest body)
        {
            Body = body;
        }
    }

    // UsersGetMyLinkRedirectionRequest — Retrieves the redirect URI after account linking
    // GET /iam/v3/public/users/me/link/redirection
    public class UsersGetMyLinkRedirectionRequest
    {
        // Required
        public string OneTimeLinkCode { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersGetMyLinkRedirectionRequest(string oneTimeLinkCode)
        {
            OneTimeLinkCode = oneTimeLinkCode;
        }
    }

    // UsersGetMyProfileUpdatePolicyRequest — Retrieves profile update status for the current user
    // GET /iam/v3/public/users/me/profileStatus
    public class UsersGetMyProfileUpdatePolicyRequest
    {
        // Optional
        public string Namespace { get; set; }

        public UsersGetMyProfileUpdatePolicyRequest()
        {
        }
    }

    // UsersSendVerificationLinkRequest — Sends a verification link to the current user's email address
    // POST /iam/v3/public/users/me/verify_link/request
    public class UsersSendVerificationLinkRequest
    {
        // Required
        public IamModels.ModelSendVerificationLinkRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersSendVerificationLinkRequest(IamModels.ModelSendVerificationLinkRequest body)
        {
            Body = body;
        }
    }

    // UsersGetOpenidInfoRequest — Retrieves the current user's OpenID Connect user info
    // GET /iam/v3/public/users/userinfo
    public class UsersGetOpenidInfoRequest
    {
        // Optional
        public string Namespace { get; set; }

        public UsersGetOpenidInfoRequest()
        {
        }
    }

    // UsersVerifyEmailRequest — Verifies a user's email using a verification link code
    // GET /iam/v3/public/users/verify_link/verify
    public class UsersVerifyEmailRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string Code { get; set; }

        public UsersVerifyEmailRequest()
        {
        }
    }

    // UsersListByPlatformIdRequest — Lists AccelByte user IDs by platform user IDs
    // POST /iam/v4/public/namespaces/{namespace}/platforms/{platformId}/users
    public class UsersListByPlatformIdRequest
    {
        // Required
        public string PlatformId { get; }
        public IamModels.ModelPlatformUserIDRequest Body { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? RawPUID { get; set; }

        public UsersListByPlatformIdRequest(string platformId, IamModels.ModelPlatformUserIDRequest body)
        {
            PlatformId = platformId;
            Body = body;
        }
    }

    // UsersGetByPlatformUserIdRequest — Retrieves a user by platform user ID
    // GET /iam/v4/public/namespaces/{namespace}/platforms/{platformId}/users/{platformUserId}
    public class UsersGetByPlatformUserIdRequest
    {
        // Required
        public string PlatformId { get; }
        public string PlatformUserId { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersGetByPlatformUserIdRequest(string platformId, string platformUserId)
        {
            PlatformId = platformId;
            PlatformUserId = platformUserId;
        }
    }

    // UsersCreateTestRequest — Creates a test user without sending a verification email
    // POST /iam/v4/public/namespaces/{namespace}/test_users
    public class UsersCreateTestRequest
    {
        // Required
        public IamModels.AccountCreateTestUserRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersCreateTestRequest(IamModels.AccountCreateTestUserRequest body)
        {
            Body = body;
        }
    }

    // UsersCreateRequest — Creates a new user account
    // POST /iam/v4/public/namespaces/{namespace}/users
    public class UsersCreateRequest
    {
        // Required
        public IamModels.AccountCreateUserRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersCreateRequest(IamModels.AccountCreateUserRequest body)
        {
            Body = body;
        }
    }

    // UsersCreateFromInvitationRequest — Creates a user account from an invitation
    // POST /iam/v4/public/namespaces/{namespace}/users/invite/{invitationId}
    public class UsersCreateFromInvitationRequest
    {
        // Required
        public string InvitationId { get; }
        public IamModels.AccountCreateUserRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersCreateFromInvitationRequest(string invitationId, IamModels.AccountCreateUserRequest body)
        {
            InvitationId = invitationId;
            Body = body;
        }
    }

    // UsersAcceptPlatformInviteRequest — Creates a user account from an invitation and links a platform account
    // POST /iam/v4/public/namespaces/{namespace}/users/invite/{invitationId}/platform
    public class UsersAcceptPlatformInviteRequest
    {
        // Required
        public string InvitationId { get; }
        public IamModels.ModelPlatformInviteAcceptRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersAcceptPlatformInviteRequest(string invitationId, IamModels.ModelPlatformInviteAcceptRequest body)
        {
            InvitationId = invitationId;
            Body = body;
        }
    }

    // UsersUpdateMyRequest — Updates the current user's profile
    // PATCH /iam/v4/public/namespaces/{namespace}/users/me
    public class UsersUpdateMyRequest
    {
        // Required
        public IamModels.ModelPublicUserUpdateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersUpdateMyRequest(IamModels.ModelPublicUserUpdateRequest body)
        {
            Body = body;
        }
    }

    // UsersUpdateMyEmailRequest — Updates the current user's email address
    // PUT /iam/v4/public/namespaces/{namespace}/users/me/email
    public class UsersUpdateMyEmailRequest
    {
        // Required
        public IamModels.ModelEmailUpdateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersUpdateMyEmailRequest(IamModels.ModelEmailUpdateRequest body)
        {
            Body = body;
        }
    }

    // UsersUpgradeAndValidateRequest — Upgrades a headless account and verifies the email address
    // POST /iam/v4/public/namespaces/{namespace}/users/me/headless/code/verify
    public class UsersUpgradeAndValidateRequest
    {
        // Required
        public IamModels.AccountUpgradeHeadlessAccountWithVerificationCodeRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersUpgradeAndValidateRequest(IamModels.AccountUpgradeHeadlessAccountWithVerificationCodeRequest body)
        {
            Body = body;
        }
    }

    // UsersStartUpgradeMyRequest — Upgrades a headless account to a full account
    // POST /iam/v4/public/namespaces/{namespace}/users/me/headless/verify
    public class UsersStartUpgradeMyRequest
    {
        // Required
        public IamModels.AccountUpgradeHeadlessAccountRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersStartUpgradeMyRequest(IamModels.AccountUpgradeHeadlessAccountRequest body)
        {
            Body = body;
        }
    }

    // UsersRevokeTrustedDeviceRequest — Removes the trusted device for the current user
    // DELETE /iam/v4/public/namespaces/{namespace}/users/me/mfa/device
    public class UsersRevokeTrustedDeviceRequest
    {
        // Optional
        public string Namespace { get; set; }

        public UsersRevokeTrustedDeviceRequest()
        {
        }
    }

    // UsersGetRequest — Retrieves public information for a user
    // GET /iam/v4/public/namespaces/{namespace}/users/{userId}
    public class UsersGetRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersGetRequest(string userId)
        {
            UserId = userId;
        }
    }

    // UsersInviteAdminRequest — Invites a game studio admin user to a new namespace
    // POST /iam/v4/public/users/invite
    public class UsersInviteAdminRequest
    {
        // Required
        public IamModels.ModelPublicInviteUserRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersInviteAdminRequest(IamModels.ModelPublicInviteUserRequest body)
        {
            Body = body;
        }
    }

    // UsersCreatePlatformInviteRequest — Creates a game studio invitation from a platform account
    // POST /iam/v4/public/users/invite/platform
    public class UsersCreatePlatformInviteRequest
    {
        // Required
        public IamModels.ModelPlatformInviteUserRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersCreatePlatformInviteRequest(IamModels.ModelPlatformInviteUserRequest body)
        {
            Body = body;
        }
    }

    // UsersCheckPlatformInviteRequest — Checks the account state of a platform account before studio sign up
    // POST /iam/v4/public/users/invite/platform/check
    public class UsersCheckPlatformInviteRequest
    {
        // Required
        public IamModels.ModelPlatformInviteCheckRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersCheckPlatformInviteRequest(IamModels.ModelPlatformInviteCheckRequest body)
        {
            Body = body;
        }
    }

    // UsersUpgradeAndValidateForwardRequest — Upgrades a headless account and verifies the email address with redirect
    // POST /iam/v4/public/users/me/headless/code/verify/forward
    public class UsersUpgradeAndValidateForwardRequest
    {
        // Required
        public IamModels.AccountUpgradeHeadlessAccountWithVerificationCodeForwardRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UsersUpgradeAndValidateForwardRequest(IamModels.AccountUpgradeHeadlessAccountWithVerificationCodeForwardRequest body)
        {
            Body = body;
        }
    }


    // UsersResource — public-scoped users operations.
    public class UsersResource
    {
        private readonly IAccelByteInstance _sdk;

        public UsersResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves the async account linking progress status</summary>
        /// <remarks>
        /// <para>Returns the status of an async account linking request. Users can only request their own linking status.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>requestId: Request ID of the link status</description></item>
        /// </list>
        /// </remarks>
        // GetLinkingStatus — Retrieves the async account linking progress status
        // GET /iam/v3/public/namespaces/{namespace}/requests/{requestId}/async/status
        public async Task<IamModels.ModelReAuthRequest> GetLinkingStatusAsync(
            UsersGetLinkingStatusRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/requests/{requestId}/async/status")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("requestId", req.RequestId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelReAuthRequest>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Searches for users by display name, username, or third-party display name</summary>
        /// <remarks>
        /// <para>Search all users on the specified namespace that match the query on these fields: display name, unique display name, username or by 3rd party display name.</para>
        /// <para>The query length must be between 3 and 30 characters. For email address queries (i.e. contains '@'), the allowed length is 3 to 40 characters. Otherwise, the query returns no results.</para>
        /// <para>The default limit value is 20.</para>
        /// <para>## Searching by 3rd party platform</para>
        /// <para>**Note: searching by 3rd party platform display name will use exact query, not fuzzy query.**</para>
        /// <para>Step when searching by 3rd party platform display name:</para>
        /// <para>  1. set **by** to **thirdPartyPlatform**</para>
        /// <para>  2. set **platformId** to the the supported platform ID</para>
        /// <para>  3. set **platformBy** to __platformDisplayName__</para>
        /// <para>**Supported Platforms:**</para>
        /// <para>- Steam group (steamnetwork):</para>
        /// <para>	- steam</para>
        /// <para>	- steamopenid</para>
        /// <para>- PSN group (psn):</para>
        /// <para>	- ps4web</para>
        /// <para>	- ps4</para>
        /// <para>	- ps5</para>
        /// <para>- XBOX group(xbox):</para>
        /// <para>	- live</para>
        /// <para>	- xblweb</para>
        /// <para>- Oculus group (oculusgroup):</para>
        /// <para>	- oculus</para>
        /// <para>	- oculusweb</para>
        /// <para>- Google group (google):</para>
        /// <para>	- google</para>
        /// <para>	- googleplaygames:</para>
        /// <para>- epicgames</para>
        /// <para>- facebook</para>
        /// <para>- twitch</para>
        /// <para>- discord</para>
        /// <para>- android</para>
        /// <para>- ios</para>
        /// <para>- apple</para>
        /// <para>- device</para>
        /// <para>- nintendo</para>
        /// <para>- awscognito</para>
        /// <para>- amazon</para>
        /// <para>- netflix</para>
        /// <para>- snapchat</para>
        /// <para>- oidc platform id</para>
        /// <para>Note:</para>
        /// <para>- You can use either platform id or platform group as **platformId** parameter.</para>
        /// <para>- **Nintendo platform user id**: Append the Environment ID to the NSA ID using a colon separator. e.g kmzwa8awaa:dd1</para>
        /// <para>## IP Rate Limit validation</para>
        /// <para>This operation has IP rate limit validation, which activates when triggered excessively from the same IP address (returns 429).</para>
        /// <para>The default rule: 10 max requests per 30 seconds (per unique IP address).</para>
        /// <para>To mitigate unexpected issues in your implementation, consider these best practices:</para>
        /// <para>* Delay searching if the player continues typing in the search box, and only use the latest input provided.</para>
        /// <para>* Prevent players from double-clicking or making repeated clicks within a short time frame.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>by: Search by given attribute, possible values are displayName, uniqueDisplayName, username, and thirdPartyPlatform</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>platformBy: Search platformBy given attribute, possible value is platformDisplayName</description></item>
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// <item><description>query: Query, can be either display name or username. Max character is 50</description></item>
        /// </list>
        /// </remarks>
        // Search — Searches for users by display name, username, or third-party display name
        // GET /iam/v3/public/namespaces/{namespace}/users
        public async Task<IamModels.ModelPublicUserInformationResponse> SearchAsync(
            UsersSearchRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/users")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("by", req.By)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("platformBy", req.PlatformBy)
                .WithQueryParamOptional("platformId", req.PlatformId)
                .WithQueryParamOptional("query", req.Query)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelPublicUserInformationResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a new user account</summary>
        /// <remarks>
        /// <para>Available Authentication Types:</para>
        /// <para>1. **EMAILPASSWD**: an authentication type used for new user registration through email.</para>
        /// <para>**Note**:</para>
        /// <para>  * **uniqueDisplayName**: required when uniqueDisplayNameEnabled/UNIQUE_DISPLAY_NAME_ENABLED is true.</para>
        /// <para>  * **code**: required when mandatoryEmailVerificationEnabled config is true. Refer to the configuration from /iam/v3/public/namespaces/{namespace}/config/{configKey}.</para>
        /// <para>Country uses ISO3166-1 alpha-2 two letter, e.g. US.</para>
        /// <para>Date of Birth format: YYYY-MM-DD, e.g. 2019-04-29.</para>
        /// <para>Supports accepting agreements for the created user; supply the accepted agreements in acceptedPolicies.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use CreateAsync() instead. This is API v3, an older version kept for compatibility.")]
        // CreateV3 — Creates a new user account
        // POST /iam/v3/public/namespaces/{namespace}/users
        public async Task<IamModels.ModelUserCreateResponse> CreateV3Async(
            UsersCreateV3Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/users")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelUserCreateResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Checks whether a user account field value is available</summary>
        /// <remarks>
        /// <para>Checks whether a user account field value is available.</para>
        /// <para>Supported fields:</para>
        /// <para>- displayName</para>
        /// <para>- uniqueDisplayName</para>
        /// <para>- username</para>
        /// <para>If the request includes an access token, the check excludes that user's own value, so a user can reuse their existing value when updating their account.</para>
        /// <para>Response codes:</para>
        /// <para>- Available: 404 (not found)</para>
        /// <para>- Not available: 204 (no content)</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>field: The field to check availability for.</description></item>
        /// <item><description>query: The value to check availability for.</description></item>
        /// </list>
        /// </remarks>
        // CheckAvailability — Checks whether a user account field value is available
        // GET /iam/v3/public/namespaces/{namespace}/users/availability
        public async Task CheckAvailabilityAsync(
            UsersCheckAvailabilityRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/users/availability")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("field", req.Field)
                .WithQueryParam("query", req.Query)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Sends a verification code to a new account's email address</summary>
        /// <remarks>
        /// <para>Validates the email address in the request. If the address is already in use, returns 409. If available, sends a verification code to the email address.</para>
        /// <para>Verify the code using the  operation.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // SendVerificationCode — Sends a verification code to a new account's email address
        // POST /iam/v3/public/namespaces/{namespace}/users/code/request
        public async Task SendVerificationCodeAsync(
            UsersSendVerificationCodeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/users/code/request")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Verifies the registration code</summary>
        /// <remarks>
        /// <para>Verify the registration code</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ValidateRegistrationCode — Verifies the registration code
        // POST /iam/v3/public/namespaces/{namespace}/users/code/verify
        public async Task<IamModels.ModelVerifyRegistrationCodeResponse> ValidateRegistrationCodeAsync(
            UsersValidateRegistrationCodeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/users/code/verify")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelVerifyRegistrationCodeResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Requests a password reset code</summary>
        /// <remarks>
        /// <para>**Special note for publisher-game scenario:**</para>
        /// <para>Game clients should pass the game namespace path parameter; publisher clients should pass the publisher namespace path parameter.</para>
        /// <para>The password reset code is sent to the publisher account's email address.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // RequestPasswordReset — Requests a password reset code
        // POST /iam/v3/public/namespaces/{namespace}/users/forgot
        public async Task RequestPasswordResetAsync(
            UsersRequestPasswordResetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/users/forgot")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Validates user input against configured validation rules</summary>
        /// <remarks>
        /// <para>Validates user input fields against the configured validation rules and profanity filter (if enabled). The namespace must be a publisher namespace.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ValidateInput — Validates user input against configured validation rules
        // POST /iam/v3/public/namespaces/{namespace}/users/input/validation
        public async Task<IamModels.ModelUserInputValidationResponse> ValidateInputAsync(
            UsersValidateInputRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/users/input/validation")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelUserInputValidationResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a user invitation</summary>
        /// <remarks>
        /// <para>Validates a user invitation. Returns 404 when not found or when the invitation has expired.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>invitationId: Invitation ID, should follow UUID version 4 without hyphen</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetInvitation — Retrieves a user invitation
        // GET /iam/v3/public/namespaces/{namespace}/users/invite/{invitationId}
        public async Task<IamModels.ModelUserInvitation> GetInvitationAsync(
            UsersGetInvitationRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/users/invite/{invitationId}")
                .WithPathParam("invitationId", req.InvitationId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelUserInvitation>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a user account from an invitation</summary>
        /// <remarks>
        /// <para>Creates a user with the roles specified in the invitation, using the submitted data.</para>
        /// <para>Users can log in after the submission is complete.</para>
        /// <para>Available Authentication Types:</para>
        /// <para>EMAILPASSWD: an authentication type used for new user registration through email.</para>
        /// <para>**Note**:</para>
        /// <para>  * **uniqueDisplayName**: required when uniqueDisplayNameEnabled/UNIQUE_DISPLAY_NAME_ENABLED is true.</para>
        /// <para>Country uses ISO3166-1 alpha-2 two letter, e.g. US.</para>
        /// <para>Date of Birth format: YYYY-MM-DD, e.g. 2019-04-29.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>invitationId: Invitation ID, should follow UUID version 4 without hyphen</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use CreateFromInvitationAsync() instead. This is API v3, an older version kept for compatibility.")]
        // CreateFromInvitationV3 — Creates a user account from an invitation
        // POST /iam/v3/public/namespaces/{namespace}/users/invite/{invitationId}
        public async Task<IamModels.ModelUserCreateResponse> CreateFromInvitationV3Async(
            UsersCreateFromInvitationV3Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/users/invite/{invitationId}")
                .WithPathParam("invitationId", req.InvitationId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelUserCreateResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the current user's profile</summary>
        /// <remarks>
        /// <para>Updates the current user profile based on the provided fields. A single request can update one or more fields.</para>
        /// <para>Supported fields: `country`, `displayName`, `languageTag`, `dateOfBirth`, `avatarUrl`, `userName`.</para>
        /// <para>Country uses ISO3166-1 alpha-2 two letter, e.g. US.</para>
        /// <para>Date of Birth format: YYYY-MM-DD, e.g. 2019-04-29.</para>
        /// <para>**Response logic when updating email address:**</para>
        /// <para>- When updating a verified email address, `newEmailAddress` receives the new email address.</para>
        /// <para>- When updating an unverified email address, `oldEmailAddress` and `emailAddress` hold the new email address.</para>
        /// <para>- When updating an email address that was previously verified and updated, `oldEmailAddress` and `emailAddress` show the previously verified address; `newEmailAddress` shows the newest address.</para>
        /// <para>**Important notes:**</para>
        /// <para>Provided for clients without PATCH support.</para>
        /// <para>If the client supports PATCH, use [PATCH] /iam/v3/public/namespaces/{namespace}/users/me instead.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // SetMy — Updates the current user's profile
        // PUT /iam/v3/public/namespaces/{namespace}/users/me
        public async Task<IamModels.ModelUserResponse> SetMyAsync(
            UsersSetMyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/users/me")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelUserResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the current user's profile</summary>
        /// <remarks>
        /// <para>Updates the current user profile based on the provided fields. A single request can update one or more fields.</para>
        /// <para>Supported fields: `country`, `displayName`, `languageTag`, `dateOfBirth`, `avatarUrl`, `userName`.</para>
        /// <para>Country uses ISO3166-1 alpha-2 two letter, e.g. US.</para>
        /// <para>Date of Birth format: YYYY-MM-DD, e.g. 2019-04-29.</para>
        /// <para>**Response logic when updating email address:**</para>
        /// <para>- When updating a verified email address, `newEmailAddress` receives the new email address.</para>
        /// <para>- When updating an unverified email address, `oldEmailAddress` and `emailAddress` hold the new email address.</para>
        /// <para>- When updating an email address that was previously verified and updated, `oldEmailAddress` and `emailAddress` show the previously verified address; `newEmailAddress` shows the newest address.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use UpdateMyAsync() instead. This is API v3, an older version kept for compatibility.")]
        // UpdateMyV3 — Updates the current user's profile
        // PATCH /iam/v3/public/namespaces/{namespace}/users/me
        public async Task<IamModels.ModelUserResponse> UpdateMyV3Async(
            UsersUpdateMyV3Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/users/me")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelUserResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Sends a verification code to the current user's email address</summary>
        /// <remarks>
        /// <para>Sends a verification code to the current user's email address.</para>
        /// <para>Available contexts:</para>
        /// <para>1. **`UserAccountRegistration`**</para>
        /// <para>	Used for verifying an email address during user account registration. Returns 409 if the email address is already verified. </para>
        /// <para>	**_This is the default context if the Context field is empty._**</para>
        /// <para>2. **`UpdateEmailAddress`**</para>
        /// <para>	Used to verify the user before updating their email address (without checking whether the email address is already verified).</para>
        /// <para>3. **`upgradeHeadlessAccount`**</para>
        /// <para>	Used when the email address should be automatically verified on upgrading a headless account. </para>
        /// <para>	The operation returns 409 if the email address is already in use by another account (returns 409).</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // SendMyVerificationCode — Sends a verification code to the current user's email address
        // POST /iam/v3/public/namespaces/{namespace}/users/me/code/request
        public async Task SendMyVerificationCodeAsync(
            UsersSendMyVerificationCodeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/users/me/code/request")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Validates or consumes a verification code for the current user</summary>
        /// <remarks>
        /// <para>Redeems a verification code to verify the user's contact address. Consumes the code when `validateOnly` is false.</para>
        /// <para>Available contact type: **email**.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ValidateCode — Validates or consumes a verification code for the current user
        // POST /iam/v3/public/namespaces/{namespace}/users/me/code/verify
        public async Task ValidateCodeAsync(
            UsersValidateCodeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/users/me/code/verify")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Verifies or consumes a code to upgrade a headless account</summary>
        /// <remarks>
        /// <para>Upgrades a headless account by linking it with an email address and password. If validateOnly is false, also consumes the code and verifies the email address.</para>
        /// <para>This is a shortcut for upgrading a headless account and verifying the email address in a single call. After upgrade, the user can log in using the email address and password.</para>
        /// <para>Optionally updates user data fields immediately after the upgrade. Supported user data fields:</para>
        /// <para>- displayName</para>
        /// <para>- dateOfBirth: format YYYY-MM-DD, e.g. 2019-04-29</para>
        /// <para>- country: format ISO3166-1 alpha-2 two letter, e.g. US</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpgradeAndValidateMy — Verifies or consumes a code to upgrade a headless account
        // POST /iam/v3/public/namespaces/{namespace}/users/me/headless/code/verify
        public async Task<IamModels.ModelUserResponse> UpgradeAndValidateMyAsync(
            UsersUpgradeAndValidateMyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/users/me/headless/code/verify")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelUserResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Upgrades a headless account to a full account with email</summary>
        /// <remarks>
        /// <para>When `NeedVerificationCode` is true, the operation sends a verification code to the email address. Verify the code using the /iam/v3/public/namespaces/{namespace}/users/me/code/verify operation.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>needVerificationCode: Default false, will send verification code to email if true</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use StartUpgradeMyAsync() instead. This is API v3, an older version kept for compatibility.")]
        // StartUpgradeMyV3 — Upgrades a headless account to a full account with email
        // POST /iam/v3/public/namespaces/{namespace}/users/me/headless/verify
        public async Task<IamModels.ModelUserResponse> StartUpgradeMyV3Async(
            UsersStartUpgradeMyV3Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/users/me/headless/verify")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("needVerificationCode", req.NeedVerificationCode?.ToString().ToLower())
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelUserResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the current user's password</summary>
        /// <remarks>
        /// <para>Changes the current user's account password.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateMyPassword — Updates the current user's password
        // PUT /iam/v3/public/namespaces/{namespace}/users/me/password
        public async Task UpdateMyPasswordAsync(
            UsersUpdateMyPasswordRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/users/me/password")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Creates a game namespace user from a publisher account</summary>
        /// <remarks>
        /// <para>Create Justice User from Publisher User information. It will check first if Justice User on target namespace already exist.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>targetNamespace: The game namespace to create the user in.</description></item>
        /// </list>
        /// </remarks>
        // CreateFromPublisher — Creates a game namespace user from a publisher account
        // POST /iam/v3/public/namespaces/{namespace}/users/me/platforms/justice/{targetNamespace}
        public async Task<IamModels.ModelCreateJusticeUserResponse> CreateFromPublisherAsync(
            UsersCreateFromPublisherRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/users/me/platforms/justice/{targetNamespace}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("targetNamespace", req.TargetNamespace)
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelCreateJusticeUserResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Links the current user's account to a third-party platform</summary>
        /// <remarks>
        /// <para>**Prerequisite:**</para>
        /// <para>Set up platform client configuration for the specific `platformId`. Configure the namespace service URL.</para>
        /// <para>## Supported platforms:</para>
        /// <para>- **steam**: The ticket's value is the binary ticket returned by Steam.</para>
        /// <para>- **steamopenid**: Steam's user authentication method using OpenID 2.0. The ticket's value is URL generated by Steam on web authentication</para>
        /// <para>- **facebook**: The ticket's value is the authorization code returned by Facebook OAuth</para>
        /// <para>- **google**: The ticket's value is the authorization code returned by Google OAuth</para>
        /// <para>- **googleplaygames**: The ticket's value is the authorization code returned by Google play games OAuth</para>
        /// <para>- **oculus**: The ticket's value is a string composed of Oculus's user ID and the nonce separated by a colon (:).</para>
        /// <para>- **twitch**: The ticket's value is the authorization code returned by Twitch OAuth.</para>
        /// <para>- **android**: The ticket's value is the Android's device ID</para>
        /// <para>- **ios**: The ticket's value is the iOS's device ID.</para>
        /// <para>- **apple**: The ticket's value is the authorization code returned by Apple OAuth.</para>
        /// <para>- **device**: Every device that doesn't run Android or iOS falls into the device platform category. The ticket's value is the device's ID.</para>
        /// <para>- **discord**: The ticket's value is the authorization code returned by Discord OAuth.</para>
        /// <para>- **ps4web**: The ticket's value is the authorization code returned by PSN OAuth.</para>
        /// <para>- **ps4**: The ticket's value is the authorization code returned by PSN OAuth.</para>
        /// <para>- **ps5**: The ticket's value is the authorization code returned by PSN OAuth.</para>
        /// <para>- **xblweb**: The ticket's value is the authorization code returned by XBox Live OAuth.</para>
        /// <para>- **live**: The ticket's value is the XSTS token.</para>
        /// <para>- **awscognito**: The ticket's value is the aws cognito access token (JWT).</para>
        /// <para>- **epicgames**: The ticket's value is an access-token or authorization code obtained from Epicgames EOS Account Service.</para>
        /// <para>- **nintendo**: The ticket's value is the id_token returned by Nintendo OAuth.</para>
        /// <para>- **netflix**: The ticket's value is GAT (Gamer Access Token) returned by Netflix backend.</para>
        /// <para>- **snapchat**: The ticket's value is authorization code returned by Snapchat OAuth.</para>
        /// <para>- **for specific generic oauth (OIDC)**: The platform_token's value should be the same type as created OIDC auth type whether it is auth code, idToken or bearerToken.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// <item><description>appId: The application ID on the third-party platform that issued the ticket. Accepted only by platforms that authenticate their ticket against an application ID, which today means `steam` alone. Optional while the namespace is configured with a single App ID; mandatory once EnableMultipleAppIds is turned on for that platform's credential, where it must be one of the configured AppIds.</description></item>
        /// <item><description>codeVerifier: RFC 7636 PKCE code verifier. Required when the platform authorization code was requested with a code_challenge, as the Discord Social SDK does by default on Android and Meta Quest. Must be 43 to 128 unreserved characters. Also accepted as code_verifier.</description></item>
        /// <item><description>redirectUri: [Special case for ps4web and xblweb platform] The same redirectUri as when the client request authorization code. The redirectUri when client request auth code need to be exactly same with redirectUri when IAM requesting exchange token to the Platform (ps4web, xblweb)</description></item>
        /// <item><description>ticket: Ticket from platform, not contain whitespace</description></item>
        /// </list>
        /// </remarks>
        // LinkPlatformAccount — Links the current user's account to a third-party platform
        // POST /iam/v3/public/namespaces/{namespace}/users/me/platforms/{platformId}
        public async Task LinkPlatformAccountAsync(
            UsersLinkPlatformAccountRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/users/me/platforms/{platformId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("platformId", req.PlatformId)
                .WithBearerToken(ct)
                .WithFormParamOptional("appId", req.AppId)
                .WithFormParamOptional("codeVerifier", req.CodeVerifier)
                .WithFormParamOptional("redirectUri", req.RedirectUri)
                .WithFormParam("ticket", req.Ticket)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Unlinks the current user's account from a platform across all namespaces</summary>
        /// <remarks>
        /// <para>Unlinks the current user's account from a third-party platform across all namespaces.</para>
        /// <para>Platforms form account groups; you can use either a platform ID or platform group as the platformId path parameter.</para>
        /// <para>Example: to unlink a Steam account, you can use steamnetwork, steam, or steamopenid as the platformId.</para>
        /// <para>**Supported Platforms:**</para>
        /// <para>- Steam group (steamnetwork):</para>
        /// <para>- steam</para>
        /// <para>- steamopenid</para>
        /// <para>- PSN group (psn):</para>
        /// <para>- ps4web</para>
        /// <para>- ps4</para>
        /// <para>- ps5</para>
        /// <para>- XBOX group(xbox):</para>
        /// <para>- live</para>
        /// <para>- xblweb</para>
        /// <para>- Oculus group (oculusgroup):</para>
        /// <para>- oculus</para>
        /// <para>- oculusweb</para>
        /// <para>- Google group (google):</para>
        /// <para>- google</para>
        /// <para>- googleplaygames:</para>
        /// <para>- epicgames</para>
        /// <para>- facebook</para>
        /// <para>- twitch</para>
        /// <para>- discord</para>
        /// <para>- android</para>
        /// <para>- ios</para>
        /// <para>- apple</para>
        /// <para>- device</para>
        /// <para>- nintendo</para>
        /// <para>- awscognito</para>
        /// <para>- amazon</para>
        /// <para>- netflix</para>
        /// <para>- snapchat</para>
        /// <para>- oidc platform id</para>
        /// <para>Note:</para>
        /// <para>- You can use either platform id or platform group as **platformId** parameter.</para>
        /// <para>- **Nintendo platform user id**: NSA ID must be appended with the Environment ID using a colon separator. e.g kmzwa8awaa:dd1</para>
        /// <para>Unlinking a platform account associated with a group:</para>
        /// <para>Unlinking a platform account in a group will also unlink all other accounts in that group.</para>
        /// <para>Example: unlinking from ps4 will also unlink ps5 and ps4web.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// </list>
        /// </remarks>
        // UnlinkPlatformAll — Unlinks the current user's account from a platform across all namespaces
        // DELETE /iam/v3/public/namespaces/{namespace}/users/me/platforms/{platformId}/all
        public async Task UnlinkPlatformAllAsync(
            UsersUnlinkPlatformAllRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/users/me/platforms/{platformId}/all")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("platformId", req.PlatformId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Links the current user's account to a platform, overriding any existing link.</summary>
        /// <remarks>
        /// <para>Force-links the current user's account to a platform.</para>
        /// <para>If this platform account is already linked to another user account, the operation force-links it and removes the platform from the conflicting user across all enrolled namespaces.</para>
        /// <para>If the current user has already linked (or linked and unlinked) to this platform with a different platform account, linking is not allowed.</para>
        /// <para>## Supported platforms:</para>
        /// <para>- **steam**: The platform_token's value is the binary ticket returned by Steam.</para>
        /// <para>- **steamopenid**: Steam's user authentication method using OpenID 2.0. The platform_token's value is URL generated by Steam on web authentication</para>
        /// <para>- **facebook**: The platform_token's value is the authorization code returned by Facebook OAuth</para>
        /// <para>- **google**: The platform_token's value is the authorization code returned by Google OAuth</para>
        /// <para>- **googleplaygames**: The platform_token's value is the authorization code returned by Google play games OAuth</para>
        /// <para>- **oculus**: The platform_token's value is a string composed of Oculus's user ID and the nonce separated by a colon (:).</para>
        /// <para>- **twitch**: The platform_token's value is the authorization code returned by Twitch OAuth.</para>
        /// <para>- **discord**: The platform_token's value is the authorization code returned by Discord OAuth</para>
        /// <para>- **android**: The device_id is the Android's device ID</para>
        /// <para>- **ios**: The device_id is the iOS's device ID.</para>
        /// <para>- **apple**: The platform_token's value is the authorization code returned by Apple OAuth.(We will use this code to generate APP token)</para>
        /// <para>- **device**: Every device that does'nt run Android and iOS is categorized as a device. The device_id is the device's ID.</para>
        /// <para>- **justice**: The platform_token's value is the designated user's access token.</para>
        /// <para>- **epicgames**: The platform_token's value is an access-token obtained from Epicgames EOS Account Service.</para>
        /// <para>- **ps4**: The platform_token's value is the authorization code returned by Sony OAuth.</para>
        /// <para>- **ps5**: The platform_token's value is the authorization code returned by Sony OAuth.</para>
        /// <para>- **nintendo**: The platform_token's value is the id_token returned by Nintendo OAuth.</para>
        /// <para>- **awscognito**: The platform_token's value is the aws cognito access token or id token (JWT).</para>
        /// <para>- **live**: The platform_token's value is xbox XSTS token</para>
        /// <para>- **xblweb**: The platform_token's value is code returned by xbox after login</para>
        /// <para>- **netflix**: The platform_token's value is GAT (Gamer Access Token) returned by Netflix backend</para>
        /// <para>- **snapchat**: The platform_token's value is the authorization code returned by Snapchat OAuth.</para>
        /// <para>- **for specific generic oauth (OIDC)**: The platform_token's value should be the same type as created OIDC auth type whether it is auth code, idToken or bearerToken.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// <item><description>appId: The application ID on the third-party platform that issued the ticket. Accepted only by platforms that authenticate their ticket against an application ID, which today means `steam` alone. Optional while the namespace is configured with a single App ID; mandatory once EnableMultipleAppIds is turned on for that platform's credential, where it must be one of the configured AppIds.</description></item>
        /// <item><description>codeVerifier: RFC 7636 PKCE code verifier. Required when the platform authorization code was requested with a code_challenge, as the Discord Social SDK does by default on Android and Meta Quest. Must be 43 to 128 unreserved characters. Also accepted as code_verifier.</description></item>
        /// <item><description>redirectUri: The same redirectUri as when the client requested the authorization code. Only read together with codeVerifier, and required by platforms that verify the redirect URI at token exchange. Defaults to the redirect URI configured on the platform client when omitted</description></item>
        /// <item><description>ticket: Token from platform auth</description></item>
        /// </list>
        /// </remarks>
        // ForceLinkPlatform — Links the current user's account to a platform, overriding any existing link.
        // POST /iam/v3/public/namespaces/{namespace}/users/me/platforms/{platformId}/force
        public async Task ForceLinkPlatformAsync(
            UsersForceLinkPlatformRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/users/me/platforms/{platformId}/force")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("platformId", req.PlatformId)
                .WithBearerToken(ct)
                .WithFormParamOptional("appId", req.AppId)
                .WithFormParamOptional("codeVerifier", req.CodeVerifier)
                .WithFormParamOptional("redirectUri", req.RedirectUri)
                .WithFormParam("ticket", req.Ticket)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Generates a third-party platform login URL for web account linking</summary>
        /// <remarks>
        /// <para>Generates a third-party platform login page URL, which redirects to the establish linking operation after login.</para>
        /// <para>Supported platforms:</para>
        /// <para>- ps4web</para>
        /// <para>- xblweb</para>
        /// <para>- steamopenid</para>
        /// <para>- epicgames</para>
        /// <para>- facebook</para>
        /// <para>- twitch</para>
        /// <para>- google</para>
        /// <para>- apple</para>
        /// <para>- snapchat</para>
        /// <para>- discord</para>
        /// <para>- amazon</para>
        /// <para>- oculusweb</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// <item><description>clientId: OAuth client ID</description></item>
        /// <item><description>redirectUri: The redirect URI for the client after authentication.</description></item>
        /// </list>
        /// </remarks>
        // GetPlatformWebLink — Generates a third-party platform login URL for web account linking
        // GET /iam/v3/public/namespaces/{namespace}/users/me/platforms/{platformId}/web/link
        public async Task<IamModels.ModelWebLinkingResponse> GetPlatformWebLinkAsync(
            UsersGetPlatformWebLinkRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/users/me/platforms/{platformId}/web/link")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("platformId", req.PlatformId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("clientId", req.ClientId)
                .WithQueryParamOptional("redirectUri", req.RedirectUri)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelWebLinkingResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates the third-party platform account link after the authorization redirect.</summary>
        /// <remarks>
        /// <para>Called by the third-party platform after redirect to complete the account linking process.</para>
        /// <para>Supported platforms:</para>
        /// <para>- ps4web</para>
        /// <para>- xblweb</para>
        /// <para>- steamopenid</para>
        /// <para>- epicgames</para>
        /// <para>- facebook</para>
        /// <para>- twitch</para>
        /// <para>- google</para>
        /// <para>- apple</para>
        /// <para>- snapchat</para>
        /// <para>- discord</para>
        /// <para>- amazon</para>
        /// <para>- oculusweb</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// <item><description>code: Authorization code from third party</description></item>
        /// <item><description>state: State from third party redirect</description></item>
        /// </list>
        /// </remarks>
        // HandleWebAuthCallback — Creates the third-party platform account link after the authorization redirect.
        // GET /iam/v3/public/namespaces/{namespace}/users/me/platforms/{platformId}/web/link/establish
        public async Task<string> HandleWebAuthCallbackAsync(
            UsersHandleWebAuthCallbackRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/users/me/platforms/{platformId}/web/link/establish")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("platformId", req.PlatformId)
                .WithBearerToken(ct)
                .WithQueryParam("state", req.State)
                .WithQueryParamOptional("code", req.Code)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            var locs = resp.Headers.ContainsKey("Location") ? resp.Headers["Location"] : null;
return locs != null && locs.Count > 0 ? locs[0] : "";
        }

        /// <summary>Processes the third-party web link callback and returns link status</summary>
        /// <remarks>
        /// <para>Processes a third-party account link and returns the link status directly rather than redirecting to the original page.</para>
        /// <para>The **state** parameter comes from the response of `/users/me/platforms/{platformId}/web/link`.</para>
        /// <para>Supported platforms:</para>
        /// <para>- ps4web</para>
        /// <para>- xblweb</para>
        /// <para>- steamopenid</para>
        /// <para>- epicgames</para>
        /// <para>- facebook</para>
        /// <para>- twitch</para>
        /// <para>- google</para>
        /// <para>- apple</para>
        /// <para>- snapchat</para>
        /// <para>- discord</para>
        /// <para>- amazon</para>
        /// <para>- oculusweb</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// <item><description>code: Authorization code from third party</description></item>
        /// <item><description>state: The state value returned by the web link generation operation.</description></item>
        /// </list>
        /// </remarks>
        // ResolveWebAuthRedirect — Processes the third-party web link callback and returns link status
        // POST /iam/v3/public/namespaces/{namespace}/users/me/platforms/{platformId}/web/link/process
        public async Task<IamModels.ModelReAuthRequest> ResolveWebAuthRedirectAsync(
            UsersResolveWebAuthRedirectRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/users/me/platforms/{platformId}/web/link/process")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("platformId", req.PlatformId)
                .WithBearerToken(ct)
                .WithFormParamOptional("code", req.Code)
                .WithFormParam("state", req.State)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelReAuthRequest>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Initiate Platform Web Re-authentication</summary>
        /// <remarks>
        /// <para>Generates a redirect to a third party login page for re-authentication purpose.</para>
        /// <para>Supported platforms:</para>
        /// <para>- ps4web</para>
        /// <para>- xblweb</para>
        /// <para>- steamopenid</para>
        /// <para>- epicgames</para>
        /// <para>- facebook</para>
        /// <para>- twitch</para>
        /// <para>- google</para>
        /// <para>- apple</para>
        /// <para>- snapchat</para>
        /// <para>- discord</para>
        /// <para>- amazon</para>
        /// <para>- oculusweb</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Accepts alphanumeric, with hyphens allowed between segments</description></item>
        /// <item><description>platformId: Platform ID</description></item>
        /// <item><description>clientId: Client ID</description></item>
        /// <item><description>redirectUri: Redirect URI</description></item>
        /// <item><description>operation: Re-auth operation. 			**GDPR**: obtain a **gdpr_token** cookie after re-authentication completes.  			**LINK**: perform a platform account link.</description></item>
        /// </list>
        /// </remarks>
        // GetPlatformWebReauth — Initiate Platform Web Re-authentication
        // GET /iam/v3/public/namespaces/{namespace}/users/me/platforms/{platformId}/web/reauth
        public async Task<IamModels.ModelWebLinkingResponse> GetPlatformWebReauthAsync(
            UsersGetPlatformWebReauthRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/users/me/platforms/{platformId}/web/reauth")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("platformId", req.PlatformId)
                .WithBearerToken(ct)
                .WithQueryParam("operation", req.Operation)
                .WithQueryParamOptional("clientId", req.ClientId)
                .WithQueryParamOptional("redirectUri", req.RedirectUri)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelWebLinkingResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Platform Web Re-auth Callback</summary>
        /// <remarks>
        /// <para>Callback endpoint for the third party to redirect to after authentication to complete the re-auth flow on the IAM side.</para>
        /// <para>The re-auth flow inside IAM depends on the **operation** parameter passed to &amp;lt;code&amp;gt;GET /users/me/platforms/{platformId}/web/reauth&amp;lt;/code&amp;gt; endpoint.</para>
        /// <para>For **operation=GDPR**, the **gdpr_token** cookie is set in the response headers on success.</para>
        /// <para>After completing the re-auth flow, it will redirect to the **redirectUri** defined when calling the &amp;lt;code&amp;gt;GET /users/me/platforms/{platformId}/web/reauth&amp;lt;/code&amp;gt; endpoint.</para>
        /// <para>Supported platforms:</para>
        /// <para>- ps4web</para>
        /// <para>- xblweb</para>
        /// <para>- steamopenid</para>
        /// <para>- epicgames</para>
        /// <para>- facebook</para>
        /// <para>- twitch</para>
        /// <para>- google</para>
        /// <para>- apple</para>
        /// <para>- snapchat</para>
        /// <para>- discord</para>
        /// <para>- amazon</para>
        /// <para>- oculusweb</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Accepts alphanumeric, with hyphens allowed between segments</description></item>
        /// <item><description>platformId: Platform ID</description></item>
        /// <item><description>code: Authorization code from third party</description></item>
        /// <item><description>state: State from third party redirect</description></item>
        /// </list>
        /// </remarks>
        // ProcessPlatformWebReauthCallback — Platform Web Re-auth Callback
        // GET /iam/v3/public/namespaces/{namespace}/users/me/platforms/{platformId}/web/reauth/establish
        public async Task<string> ProcessPlatformWebReauthCallbackAsync(
            UsersProcessPlatformWebReauthCallbackRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/users/me/platforms/{platformId}/web/reauth/establish")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("platformId", req.PlatformId)
                .WithBearerToken(ct)
                .WithQueryParam("state", req.State)
                .WithQueryParamOptional("code", req.Code)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            var locs = resp.Headers.ContainsKey("Location") ? resp.Headers["Location"] : null;
return locs != null && locs.Count > 0 ? locs[0] : "";
        }

        /// <summary>Complete Platform Web Re-auth</summary>
        /// <remarks>
        /// <para>Completes the re-auth flow on the IAM side and returns the result directly instead of redirecting to the **redirectUri** defined when calling the &amp;lt;code&amp;gt;GET /users/me/platforms/{platformId}/web/reauth&amp;lt;/code&amp;gt; endpoint.</para>
        /// <para>The re-auth flow inside IAM depends on the **operation** parameter passed to &amp;lt;code&amp;gt;GET /users/me/platforms/{platformId}/web/reauth&amp;lt;/code&amp;gt; endpoint.</para>
        /// <para>For **operation=GDPR**, the **gdpr_token** cookie is set in the response headers on success.</para>
        /// <para>Supported platforms:</para>
        /// <para>- ps4web</para>
        /// <para>- xblweb</para>
        /// <para>- steamopenid</para>
        /// <para>- epicgames</para>
        /// <para>- facebook</para>
        /// <para>- twitch</para>
        /// <para>- google</para>
        /// <para>- apple</para>
        /// <para>- snapchat</para>
        /// <para>- discord</para>
        /// <para>- amazon</para>
        /// <para>- oculusweb</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Accepts alphanumeric, with hyphens allowed between segments</description></item>
        /// <item><description>platformId: Platform ID</description></item>
        /// <item><description>code: Authorization code from third party</description></item>
        /// <item><description>state: State, comes from the response of &lt;code&gt;GET /users/me/platforms/{platformId}/web/reauth&lt;/code&gt; endpoint</description></item>
        /// </list>
        /// </remarks>
        // ProcessPlatformWebReauthRedirect — Complete Platform Web Re-auth
        // POST /iam/v3/public/namespaces/{namespace}/users/me/platforms/{platformId}/web/reauth/process
        public async Task<IamModels.ModelWebReauthProcessResponse> ProcessPlatformWebReauthRedirectAsync(
            UsersProcessPlatformWebReauthRedirectRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/users/me/platforms/{platformId}/web/reauth/process")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("platformId", req.PlatformId)
                .WithBearerToken(ct)
                .WithFormParamOptional("code", req.Code)
                .WithFormParam("state", req.State)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelWebReauthProcessResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves users' basic info and linked third-party platform info</summary>
        /// <remarks>
        /// <para>Note: </para>
        /// <para>	1. the max count of user ids in the request is 100</para>
        /// <para>	2. if platform id is not empty, the result will only contain the corresponding platform infos</para>
        /// <para>	3. if platform id is empty, the result will contain all the supported platform infos</para>
        /// <para>__Supported 3rd platforms:__</para>
        /// <para>* __PSN(ps4web, ps4, ps5)__</para>
        /// <para>  * account id</para>
        /// <para>  * display name</para>
        /// <para>  * avatar</para>
        /// <para>* __Xbox(live, xblweb)__</para>
        /// <para>  * xuid or pxuid</para>
        /// <para>  * display name</para>
        /// <para>* __Steam(steam, steamopenid)__</para>
        /// <para>  * steam id</para>
        /// <para>  * display name</para>
        /// <para>  * avatar</para>
        /// <para>* __EpicGames(epicgames)__</para>
        /// <para>  * epic account id</para>
        /// <para>  * display name</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ListLinkedPlatforms — Retrieves users' basic info and linked third-party platform info
        // POST /iam/v3/public/namespaces/{namespace}/users/platforms
        public async Task<IamModels.ModelUsersPlatformInfosResponse> ListLinkedPlatformsAsync(
            UsersListLinkedPlatformsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/users/platforms")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelUsersPlatformInfosResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Resets a user's password</summary>
        /// <remarks>
        /// <para>Resets a user's password using a verification code.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ResetPassword — Resets a user's password
        // POST /iam/v3/public/namespaces/{namespace}/users/reset
        public async Task ResetPasswordAsync(
            UsersResetPasswordRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/users/reset")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves ban records for a user</summary>
        /// <remarks>
        /// <para>Retrieves ban records for a user, with offset/limit pagination.</para>
        /// <para>**Authentication:**</para>
        /// <para>The _**userId**_ parameter should match the one in the access token.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>activeOnly: Filter ban based on the ban status. If you set this, only active ban returned</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListBans — Retrieves ban records for a user
        // GET /iam/v3/public/namespaces/{namespace}/users/{userId}/bans
        public async Task<IamModels.ModelGetUserBanV3Response> ListBansAsync(
            UsersListBansRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/users/{userId}/bans")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("activeOnly", req.ActiveOnly?.ToString().ToLower())
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelGetUserBanV3Response>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves distinct platform accounts linked to a user</summary>
        /// <remarks>
        /// <para>Retrieves distinct platform accounts linked to a user. The operation groups results by platform; for each platform, the service returns the oldest linked account.</para>
        /// <para>**Authentication:**</para>
        /// <para>The _**userId**_ parameter should match the one in the access token.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // ListDistinctActivePlatformAccounts — Retrieves distinct platform accounts linked to a user
        // GET /iam/v3/public/namespaces/{namespace}/users/{userId}/distinctPlatforms
        public async Task<IamModels.AccountcommonDistinctPlatformResponse> ListDistinctActivePlatformAccountsAsync(
            UsersListDistinctActivePlatformAccountsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/users/{userId}/distinctPlatforms")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.AccountcommonDistinctPlatformResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a user's profile and linked platform accounts</summary>
        /// <remarks>
        /// <para>Retrieves a user's profile and linked platform accounts.</para>
        /// <para>**Authentication:**</para>
        /// <para>The _**userId**_ parameter should match the one in the access token.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GetInformation — Retrieves a user's profile and linked platform accounts
        // GET /iam/v3/public/namespaces/{namespace}/users/{userId}/information
        public async Task<IamModels.AccountcommonUserInformation> GetInformationAsync(
            UsersGetInformationRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/users/{userId}/information")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.AccountcommonUserInformation>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves login history for a user</summary>
        /// <remarks>
        /// <para>Notes:</para>
        /// <para>- The limit range is 1 to 100.</para>
        /// <para>- Returns the first page when `after` and `before` parameters are empty.</para>
        /// <para>- Returns the next page when `after` contains a valid Unix timestamp.</para>
        /// <para>- Returns the previous page when `before` contains a valid Unix timestamp.</para>
        /// <para>**Authentication:**</para>
        /// <para>The _**userId**_ parameter should match the one in the access token.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>after: Cursor for forward pagination</description></item>
        /// <item><description>before: Cursor for backward pagination</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// </list>
        /// </remarks>
        // GetLoginHistory — Retrieves login history for a user
        // GET /iam/v3/public/namespaces/{namespace}/users/{userId}/logins/histories
        public async Task<IamModels.ModelLoginHistoriesResponse> GetLoginHistoryAsync(
            UsersGetLoginHistoryRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/users/{userId}/logins/histories")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("after", req.After?.ToString())
                .WithQueryParamOptional("before", req.Before?.ToString())
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelLoginHistoriesResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves platform accounts linked to a user</summary>
        /// <remarks>
        /// <para>Retrieves platform accounts linked to a user.</para>
        /// <para>**Supported Platforms:**</para>
        /// <para>- Steam group (steamnetwork):</para>
        /// <para>	- steam</para>
        /// <para>	- steamopenid</para>
        /// <para>- PSN group (psn):</para>
        /// <para>	- ps4web</para>
        /// <para>	- ps4</para>
        /// <para>	- ps5</para>
        /// <para>- XBOX group(xbox):</para>
        /// <para>	- live</para>
        /// <para>	- xblweb</para>
        /// <para>- Oculus group (oculusgroup):</para>
        /// <para>	- oculus</para>
        /// <para>	- oculusweb</para>
        /// <para>- Google group (google):</para>
        /// <para>	- google</para>
        /// <para>	- googleplaygames:</para>
        /// <para>- epicgames</para>
        /// <para>- facebook</para>
        /// <para>- twitch</para>
        /// <para>- discord</para>
        /// <para>- android</para>
        /// <para>- ios</para>
        /// <para>- apple</para>
        /// <para>- device</para>
        /// <para>- nintendo</para>
        /// <para>- awscognito</para>
        /// <para>- amazon</para>
        /// <para>- netflix</para>
        /// <para>- snapchat</para>
        /// <para>- oidc platform id</para>
        /// <para>Note:</para>
        /// <para>- You can use either platform id or platform group as **platformId** parameter.</para>
        /// <para>- **Nintendo platform user id**: Append the Environment ID to the NSA ID using a colon separator. e.g kmzwa8awaa:dd1</para>
        /// <para>**Authentication:**</para>
        /// <para>The _**userId**_ parameter should match the one in the access token.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>after: Cursor for forward pagination</description></item>
        /// <item><description>before: Cursor for backward pagination</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// </list>
        /// </remarks>
        // ListPlatformAccounts — Retrieves platform accounts linked to a user
        // GET /iam/v3/public/namespaces/{namespace}/users/{userId}/platforms
        public async Task<IamModels.AccountcommonUserLinkedPlatformsResponse> ListPlatformAccountsAsync(
            UsersListPlatformAccountsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/users/{userId}/platforms")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("after", req.After)
                .WithQueryParamOptional("before", req.Before)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("platformId", req.PlatformId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.AccountcommonUserLinkedPlatformsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves Justice platform accounts for a user</summary>
        /// <remarks>
        /// <para>Retrieves the list of Justice platform accounts for the specified publisher namespace and user.</para>
        /// <para>**Authentication:**</para>
        /// <para>The _**userId**_ parameter should match the one in the access token.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // ListAccelbyteAccounts — Retrieves Justice platform accounts for a user
        // GET /iam/v3/public/namespaces/{namespace}/users/{userId}/platforms/justice
        public async Task<List<IamModels.ModelGetUserMapping>> ListAccelbyteAccountsAsync(
            UsersListAccelbyteAccountsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/users/{userId}/platforms/justice")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<IamModels.ModelGetUserMapping>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Links a platform account and transfers game progression, overriding any existing link.</summary>
        /// <remarks>
        /// <para>Force-updates another account's platform account relationship to the current user account. Transfers progression from the third-party platform binding account to the current account.</para>
        /// <para>Requires the same requestID used to check the async status.</para>
        /// <para>**Authentication:**</para>
        /// <para>The _**userId**_ parameter should match the one in the access token.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // ForceLinkPlatformWithProgression — Links a platform account and transfers game progression, overriding any existing link.
        // POST /iam/v3/public/namespaces/{namespace}/users/{userId}/platforms/linkWithProgression
        public async Task ForceLinkPlatformWithProgressionAsync(
            UsersForceLinkPlatformWithProgressionRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/users/{userId}/platforms/linkWithProgression")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves the publisher account for a user</summary>
        /// <remarks>
        /// <para>**Restriction:**</para>
        /// <para>Path Parameter **namespace** must be a game namespace.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:PUBLISHER [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GetPublisher — Retrieves the publisher account for a user
        // GET /iam/v3/public/namespaces/{namespace}/users/{userId}/publisher
        public async Task<IamModels.ModelGetPublisherUserResponse> GetPublisherAsync(
            UsersGetPublisherRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/users/{userId}/publisher")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelGetPublisherUserResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Validates a user's password</summary>
        /// <remarks>
        /// <para>Validates the user's password.</para>
        /// <para>**Authentication:**</para>
        /// <para>The _**userId**_ parameter should match the one in the access token.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>password: User password</description></item>
        /// </list>
        /// </remarks>
        // ValidatePassword — Validates a user's password
        // POST /iam/v3/public/namespaces/{namespace}/users/{userId}/validate
        public async Task ValidatePasswordAsync(
            UsersValidatePasswordRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/users/{userId}/validate")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithFormParam("password", req.Password)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Requests a password reset code</summary>
        /// <remarks>
        /// <para>The namespace path parameter is not required; the system resolves the namespace automatically:</para>
        /// <para>- Premium environment: uses the publisher namespace.</para>
        /// <para>- Shared Cloud:</para>
        /// <para>  - Admin Portal: the system looks up the user by email.</para>
        /// <para>  - Other clients: the system resolves the namespace from the client ID.</para>
        /// <para>**Note**:</para>
        /// <para>- The **clientId** parameter is required in Shared Cloud.</para>
        /// <para>- The namespace in the response is the publisher/studio namespace.</para>
        /// </remarks>
        // RequestPasswordResetGlobal — Requests a password reset code
        // POST /iam/v3/public/users/forgot
        public async Task<IamModels.ModelForgotPasswordResponse> RequestPasswordResetGlobalAsync(
            UsersRequestPasswordResetGlobalRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/public/users/forgot")
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelForgotPasswordResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves the current user's profile</summary>
        /// <remarks>
        /// <para>Get my user data</para>
        /// <para>__Supported 3rd platforms:__</para>
        /// <para>* __PSN(ps4web, ps4, ps5)__</para>
        /// <para>  * account id</para>
        /// <para>  * display name</para>
        /// <para>  * avatar</para>
        /// <para>* __Xbox(live, xblweb)__</para>
        /// <para>  * xuid or pxuid</para>
        /// <para>  * display name</para>
        /// <para>* __Steam(steam, steamopenid)__</para>
        /// <para>  * steam id</para>
        /// <para>  * display name</para>
        /// <para>  * avatar</para>
        /// <para>* __EpicGames(epicgames)__</para>
        /// <para>  * epic account id</para>
        /// <para>  * display name</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>includeAllPlatforms: Include all linked platform infos</description></item>
        /// </list>
        /// </remarks>
        // GetMy — Retrieves the current user's profile
        // GET /iam/v3/public/users/me
        public async Task<IamModels.ModelUserResponse> GetMyAsync(
            UsersGetMyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/public/users/me")
                .WithBearerToken(ct)
                .WithQueryParamOptional("includeAllPlatforms", req.IncludeAllPlatforms?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelUserResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Sends a verification code using an upgrade token</summary>
        /// <remarks>
        /// <para>Requires the `upgradeToken` in the request.</para>
        /// <para>Available contexts:</para>
        /// <para>1. **upgradeHeadlessAccount**</para>
        /// <para>	Used when the email address should be automatically verified on upgrading a headless account. Returns 409 if the email address is already in use by another account.</para>
        /// </remarks>
        // SendVerificationCodeForward — Sends a verification code using an upgrade token
        // POST /iam/v3/public/users/me/code/request/forward
        public async Task<string> SendVerificationCodeForwardAsync(
            UsersSendVerificationCodeForwardRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/public/users/me/code/request/forward")
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            var locs = resp.Headers.ContainsKey("Location") ? resp.Headers["Location"] : null;
return locs != null && locs.Count > 0 ? locs[0] : "";
        }

        /// <summary>Retrieves linking conflicts when linking a headless account to a full account</summary>
        /// <remarks>
        /// <para>Note:</para>
        /// <para>1. The current account must be a full account.</para>
        /// <para>2. The current account must not link to the headless account's third-party platform.</para>
        /// <para>After resolving the conflict, call `/iam/v3/public/users/me/headless/linkWithProgression [POST]`.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>oneTimeLinkCode: One time linking code</description></item>
        /// </list>
        /// </remarks>
        // GetMyLinkingConflict — Retrieves linking conflicts when linking a headless account to a full account
        // GET /iam/v3/public/users/me/headless/link/conflict
        public async Task<IamModels.ModelGetLinkHeadlessAccountConflictResponse> GetMyLinkingConflictAsync(
            UsersGetMyLinkingConflictRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/public/users/me/headless/link/conflict")
                .WithBearerToken(ct)
                .WithQueryParam("oneTimeLinkCode", req.OneTimeLinkCode)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelGetLinkHeadlessAccountConflictResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Links a headless account to the current full account</summary>
        /// <remarks>
        /// <para>Note:</para>
        /// <para>1. My account should be full account</para>
        /// <para>2. My account not linked to headless account's third platform.</para>
        /// </remarks>
        // LinkMyHeadlessAccount — Links a headless account to the current full account
        // POST /iam/v3/public/users/me/headless/linkWithProgression
        public async Task LinkMyHeadlessAccountAsync(
            UsersLinkMyHeadlessAccountRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/public/users/me/headless/linkWithProgression")
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves the redirect URI after account linking</summary>
        /// <remarks>
        /// <para>Returns the redirect URI after account linking. Returns 404 if the redirect URI is not found.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>oneTimeLinkCode: One-time code used for the account linking redirect.</description></item>
        /// </list>
        /// </remarks>
        // GetMyLinkRedirection — Retrieves the redirect URI after account linking
        // GET /iam/v3/public/users/me/link/redirection
        public async Task<IamModels.ModelOneTimeCodeLinkRedirectionResponse> GetMyLinkRedirectionAsync(
            UsersGetMyLinkRedirectionRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/public/users/me/link/redirection")
                .WithBearerToken(ct)
                .WithQueryParam("oneTimeLinkCode", req.OneTimeLinkCode)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelOneTimeCodeLinkRedirectionResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves profile update status for the current user</summary>
        /// <remarks>
        /// <para>Is for user to get self profile update allow status.</para>
        /// <para>Note: If the config is not found, this API will return a config with unlimited.</para>
        /// </remarks>
        // GetMyProfileUpdatePolicy — Retrieves profile update status for the current user
        // GET /iam/v3/public/users/me/profileStatus
        public async Task<IamModels.ModelUserProfileUpdateAllowStatus> GetMyProfileUpdatePolicyAsync(
            UsersGetMyProfileUpdatePolicyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/public/users/me/profileStatus")
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelUserProfileUpdateAllowStatus>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Sends a verification link to the current user's email address</summary>
        /// <remarks>
        /// <para>Sends a verification link to the email address. Does not send if the email address is already verified.</para>
        /// </remarks>
        // SendVerificationLink — Sends a verification link to the current user's email address
        // POST /iam/v3/public/users/me/verify_link/request
        public async Task SendVerificationLinkAsync(
            UsersSendVerificationLinkRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/public/users/me/verify_link/request")
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves the current user's OpenID Connect user info</summary>
        /// <remarks>
        /// <para>Returns user info matching the OpenID Connect standard. See: https://openid.net/specs/openid-connect-core-1_0.html#UserInfo</para>
        /// </remarks>
        // GetOpenidInfo — Retrieves the current user's OpenID Connect user info
        // GET /iam/v3/public/users/userinfo
        public async Task<IamModels.ModelPublicOpenIDUserInfoResponse> GetOpenidInfoAsync(
            UsersGetOpenidInfoRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/public/users/userinfo")
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelPublicOpenIDUserInfoResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Verifies a user's email using a verification link code</summary>
        /// <remarks>
        /// <para>Verifies a user's email address using the verification code from `/users/me/verify_link/request`.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>code: Verification code from the `/users/me/verify_link/request` operation.</description></item>
        /// </list>
        /// </remarks>
        // VerifyEmail — Verifies a user's email using a verification link code
        // GET /iam/v3/public/users/verify_link/verify
        public async Task<string> VerifyEmailAsync(
            UsersVerifyEmailRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/public/users/verify_link/verify")
                .WithBearerToken(ct)
                .WithQueryParamOptional("code", req.Code)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            var locs = resp.Headers.ContainsKey("Location") ? resp.Headers["Location"] : null;
return locs != null && locs.Count > 0 ? locs[0] : "";
        }

        /// <summary>Lists AccelByte user IDs by platform user IDs</summary>
        /// <remarks>
        /// <para>Lists AccelByte user IDs matching the given platform user IDs in the namespace. Accepts 100 or fewer platform user IDs per request.</para>
        /// <para>Supported platform:</para>
        /// <para>- steam</para>
        /// <para>- steamopenid</para>
        /// <para>- ps4web</para>
        /// <para>- ps4</para>
        /// <para>- ps5</para>
        /// <para>- live</para>
        /// <para>- xblweb</para>
        /// <para>- oculus</para>
        /// <para>- if query by app user id, please set the param `pidType` to `OCULUS_APP_USER_ID`</para>
        /// <para>- oculusweb</para>
        /// <para>- facebook</para>
        /// <para>- google</para>
        /// <para>- googleplaygames</para>
        /// <para>- twitch</para>
        /// <para>- discord</para>
        /// <para>- apple</para>
        /// <para>- device</para>
        /// <para>- justice</para>
        /// <para>- epicgames</para>
        /// <para>- nintendo</para>
        /// <para>- awscognito</para>
        /// <para>- netflix</para>
        /// <para>- snapchat</para>
        /// <para>- oidc platform id</para>
        /// <para>Note:</para>
        /// <para>**nintendo platform user ID**: Append the Environment ID to the NSA ID using a colon separator. e.g kmzwa8awaa:dd1</para>
        /// <para>If the request exceeds the maximum size, the max count will be in response body's messageVariables: "messageVariables": {"maxCount": "100"}</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// <item><description>rawPUID: When true, returns raw platform user IDs. When false, the service returns some platform user IDs in encrypted form.</description></item>
        /// </list>
        /// </remarks>
        // ListByPlatformId — Lists AccelByte user IDs by platform user IDs
        // POST /iam/v4/public/namespaces/{namespace}/platforms/{platformId}/users
        public async Task<IamModels.AccountcommonUserPlatforms> ListByPlatformIdAsync(
            UsersListByPlatformIdRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/public/namespaces/{namespace}/platforms/{platformId}/users")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("platformId", req.PlatformId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("rawPUID", req.RawPUID?.ToString().ToLower())
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.AccountcommonUserPlatforms>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a user by platform user ID</summary>
        /// <remarks>
        /// <para>Returns user information for the given platform ID and platform user ID.</para>
        /// <para>Platforms form account groups; you can use either platform ID or platform group as platformId path parameter.</para>
        /// <para>For example, for the Steam network platform, you can use steamnetwork, steam, or steamopenid as the platformId path parameter.</para>
        /// <para>If the target platform is not linked to the current user, returns only public information.</para>
        /// <para>----------</para>
        /// <para>**Supported Platforms:**</para>
        /// <para>- Steam group (steamnetwork):</para>
        /// <para>	- steam</para>
        /// <para>	- steamopenid</para>
        /// <para>- PSN group (psn):</para>
        /// <para>	- ps4web</para>
        /// <para>	- ps4</para>
        /// <para>	- ps5</para>
        /// <para>- XBOX group(xbox):</para>
        /// <para>	- live</para>
        /// <para>	- xblweb</para>
        /// <para>- Oculus group (oculusgroup):</para>
        /// <para>	- oculus</para>
        /// <para>	- oculusweb</para>
        /// <para>- Google group (google):</para>
        /// <para>	- google</para>
        /// <para>	- googleplaygames:</para>
        /// <para>- epicgames</para>
        /// <para>- facebook</para>
        /// <para>- twitch</para>
        /// <para>- discord</para>
        /// <para>- android</para>
        /// <para>- ios</para>
        /// <para>- apple</para>
        /// <para>- device</para>
        /// <para>- nintendo</para>
        /// <para>- awscognito</para>
        /// <para>- amazon</para>
        /// <para>- netflix</para>
        /// <para>- snapchat</para>
        /// <para>- oidc platform id</para>
        /// <para>Note:</para>
        /// <para>- You can use either platform id or platform group as **platformId** parameter.</para>
        /// <para>- **Nintendo platform user id**: Append the Environment ID to the NSA ID using a colon separator. e.g kmzwa8awaa:dd1</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// <item><description>platformUserId: User identifier on the third-party platform</description></item>
        /// </list>
        /// </remarks>
        // GetByPlatformUserId — Retrieves a user by platform user ID
        // GET /iam/v4/public/namespaces/{namespace}/platforms/{platformId}/users/{platformUserId}
        public async Task<IamModels.ModelUserResponse> GetByPlatformUserIdAsync(
            UsersGetByPlatformUserIdRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v4/public/namespaces/{namespace}/platforms/{platformId}/users/{platformUserId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("platformId", req.PlatformId)
                .WithPathParam("platformUserId", req.PlatformUserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelUserResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a test user without sending a verification email</summary>
        /// <remarks>
        /// <para>Creates a test user without sending a verification email.</para>
        /// <para>**Required attributes:**</para>
        /// <para>- verified: whether this new user is verified</para>
        /// <para>- authType: possible value is EMAILPASSWD</para>
        /// <para>- emailAddress: must pass the configured input validation rules</para>
        /// <para>- username: must pass the configured input validation rules</para>
        /// <para>- password: must pass the configured input validation rules</para>
        /// <para>- country: ISO3166-1 alpha-2 two letter, e.g. US.</para>
        /// <para>- dateOfBirth: YYYY-MM-DD, e.g. 1990-01-01. Valid values are between 1905-01-01 and the current date.</para>
        /// <para>**Optional attributes:**</para>
        /// <para>- displayName: must pass the configured input validation rules</para>
        /// <para>Also accepts agreed policies for the created user via the acceptedPolicies attribute.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // CreateTest — Creates a test user without sending a verification email
        // POST /iam/v4/public/namespaces/{namespace}/test_users
        public async Task<IamModels.AccountCreateUserResponse> CreateTestAsync(
            UsersCreateTestRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/public/namespaces/{namespace}/test_users")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.AccountCreateUserResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a new user account</summary>
        /// <remarks>
        /// <para>Creates a new user with a unique email address and username.</para>
        /// <para>**Required attributes:**</para>
        /// <para>- authType: possible value is EMAILPASSWD</para>
        /// <para>- emailAddress: must pass the configured input validation rules</para>
        /// <para>- username: must pass the configured input validation rules</para>
        /// <para>- password: must pass the configured input validation rules</para>
        /// <para>- country: ISO3166-1 alpha-2 two letter, e.g. US.</para>
        /// <para>- dateOfBirth: YYYY-MM-DD, e.g. 1990-01-01. Valid values are between 1905-01-01 and the current date.</para>
        /// <para>- uniqueDisplayName: required when uniqueDisplayNameEnabled/UNIQUE_DISPLAY_NAME_ENABLED is true; must pass the configured input validation rules</para>
        /// <para>- code: required when mandatoryEmailVerificationEnabled is true</para>
        /// <para>**Optional attributes:**</para>
        /// <para>- displayName: must pass the configured input validation rules</para>
        /// <para>Also accepts agreed policies for the created user via the acceptedPolicies attribute.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a new user account
        // POST /iam/v4/public/namespaces/{namespace}/users
        public async Task<IamModels.AccountCreateUserResponse> CreateAsync(
            UsersCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/public/namespaces/{namespace}/users")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.AccountCreateUserResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a user account from an invitation</summary>
        /// <remarks>
        /// <para>Creates a user from the roles saved in the invitation and submits the provided data. The user can log in after completing this operation.</para>
        /// <para>Available authentication types:</para>
        /// <para>EMAILPASSWD: handles new user registration through email.</para>
        /// <para>**Note**: `uniqueDisplayName` applies when `uniqueDisplayNameEnabled`/`UNIQUE_DISPLAY_NAME_ENABLED` is true.</para>
        /// <para>Required attributes:</para>
        /// <para>- authType: possible value is EMAILPASSWD</para>
        /// <para>- country: ISO3166-1 alpha-2 two letter, e.g. US.</para>
        /// <para>- dateOfBirth: YYYY-MM-DD, e.g. 1990-01-01. Valid values are between 1905-01-01 and the current date.</para>
        /// <para>- displayName: must pass the configured input validation rules</para>
        /// <para>- password: must pass the configured input validation rules</para>
        /// <para>- username: must pass the configured input validation rules</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>invitationId: Invitation ID, should follow UUID version 4 without hyphen</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // CreateFromInvitation — Creates a user account from an invitation
        // POST /iam/v4/public/namespaces/{namespace}/users/invite/{invitationId}
        public async Task<IamModels.AccountCreateUserResponse> CreateFromInvitationAsync(
            UsersCreateFromInvitationRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/public/namespaces/{namespace}/users/invite/{invitationId}")
                .WithPathParam("invitationId", req.InvitationId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.AccountCreateUserResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a user account from an invitation and links a platform account</summary>
        /// <remarks>
        /// <para>Creates the admin account of an invitation created by [PublicCreatePlatformInviteV4], links the platform account of the linking token to it, and finishes the login. It is the platform version of [CreateUserFromInvitationV4]: the account has no password and the email address and display name come from the invitation. Only works in multi-tenant mode for the Admin Portal client, and when admin platform sign up is enabled.</para>
        /// <para>The linking token must come from the authorize flow. The user is logged in by redirecting to the **`redirectUri`** in the response, which carries the authorization code. The linking token is consumed.</para>
        /// <para>If the call fails after the account is created, calling it again with the same linking token and invitation finishes the sign up.</para>
        /// <para>Required attributes:</para>
        /// <para>- linkingToken: linking token returned by the platform login when the platform account is not linked</para>
        /// <para>- country: ISO3166-1 alpha-2 two letter, e.g. US.</para>
        /// <para>- reachMinimumAge: must be true</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>invitationId: Invitation ID, should follow UUID version 4 without hyphen</description></item>
        /// <item><description>namespace: Accepts alphanumeric, with hyphens allowed between segments</description></item>
        /// </list>
        /// </remarks>
        // AcceptPlatformInvite — Creates a user account from an invitation and links a platform account
        // POST /iam/v4/public/namespaces/{namespace}/users/invite/{invitationId}/platform
        public async Task<IamModels.ModelPlatformInviteAcceptResponse> AcceptPlatformInviteAsync(
            UsersAcceptPlatformInviteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/public/namespaces/{namespace}/users/invite/{invitationId}/platform")
                .WithPathParam("invitationId", req.InvitationId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelPlatformInviteAcceptResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the current user's profile</summary>
        /// <remarks>
        /// <para>Updates the current user's profile. A single request can update one or more fields.</para>
        /// <para>Supported fields: `country`, `displayName`, `languageTag`, `dateOfBirth`, `avatarUrl`, `userName`.</para>
        /// <para>- country: ISO3166-1 alpha-2 two letter, e.g. US.</para>
        /// <para>- dateOfBirth: YYYY-MM-DD, e.g. 2019-04-29.</para>
        /// <para>**Email address update response logic:**</para>
        /// <para>- If the current email has been confirmed, `newEmailAddress` contains the new email address.</para>
        /// <para>- If the current email is not verified, `emailAddress` and `oldEmailAddress` contain the new email address.</para>
        /// <para>- If the email was verified and later updated, `emailAddress` and `oldEmailAddress` contain the previously verified email; `newEmailAddress` contains the newest email address.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateMy — Updates the current user's profile
        // PATCH /iam/v4/public/namespaces/{namespace}/users/me
        public async Task<IamModels.ModelUserResponse> UpdateMyAsync(
            UsersUpdateMyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/iam/v4/public/namespaces/{namespace}/users/me")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelUserResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the current user's email address</summary>
        /// <remarks>
        /// <para>Updates the current user's email address. Requires a verification code obtained from the code request operation with the `UpdateEmailAddress` context.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateMyEmail — Updates the current user's email address
        // PUT /iam/v4/public/namespaces/{namespace}/users/me/email
        public async Task UpdateMyEmailAsync(
            UsersUpdateMyEmailRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/iam/v4/public/namespaces/{namespace}/users/me/email")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Upgrades a headless account and verifies the email address</summary>
        /// <remarks>
        /// <para>Upgrades a headless account by linking it with an email address, username, and password, and verifies the email address in a single call.</para>
        /// <para>To get a verification code, use the send verification code operation.</para>
        /// <para>Optionally updates user data immediately after the upgrade. Supported fields:</para>
        /// <para>- `displayName`</para>
        /// <para>- `dateOfBirth`: format YYYY-MM-DD, e.g. 2019-04-29</para>
        /// <para>- `country`: format ISO3166-1 alpha-2 two letter, e.g. US</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpgradeAndValidate — Upgrades a headless account and verifies the email address
        // POST /iam/v4/public/namespaces/{namespace}/users/me/headless/code/verify
        public async Task<IamModels.AccountUserResponse> UpgradeAndValidateAsync(
            UsersUpgradeAndValidateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/public/namespaces/{namespace}/users/me/headless/code/verify")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.AccountUserResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Upgrades a headless account to a full account</summary>
        /// <remarks>
        /// <para>Upgrade headless account to full account without verifying email address. Client does not need to provide verification code which sent to email address.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // StartUpgradeMy — Upgrades a headless account to a full account
        // POST /iam/v4/public/namespaces/{namespace}/users/me/headless/verify
        public async Task<IamModels.AccountUserResponse> StartUpgradeMyAsync(
            UsersStartUpgradeMyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/public/namespaces/{namespace}/users/me/headless/verify")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.AccountUserResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Removes the trusted device for the current user</summary>
        /// <remarks>
        /// <para>(For testing only) Removes the trusted device for the current user. Requires device_token in the cookie.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // RevokeTrustedDevice — Removes the trusted device for the current user
        // DELETE /iam/v4/public/namespaces/{namespace}/users/me/mfa/device
        public async Task RevokeTrustedDeviceAsync(
            UsersRevokeTrustedDeviceRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/iam/v4/public/namespaces/{namespace}/users/me/mfa/device")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves public information for a user</summary>
        /// <remarks>
        /// <para>Returns only the user's public profile information.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves public information for a user
        // GET /iam/v4/public/namespaces/{namespace}/users/{userId}
        public async Task<IamModels.ModelUserPublicInfoResponse> GetAsync(
            UsersGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v4/public/namespaces/{namespace}/users/{userId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelUserPublicInfoResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Invites a game studio admin user to a new namespace</summary>
        /// <remarks>
        /// <para>Invites a game studio admin user to a new namespace in multi-tenant mode. Returns an error when multi-tenant mode is not enabled.</para>
        /// <para>- **`emailAddress`**: email address of the user receiving the invitation</para>
        /// <para>- **`namespace`**: new namespace to create for the user</para>
        /// <para>- **`namespaceDisplayName`**: display name of the new namespace</para>
        /// <para>- **`additionalData`** (optional): UTM parameter data</para>
        /// <para>Invited users are also assigned the User role by default.</para>
        /// </remarks>
        // InviteAdmin — Invites a game studio admin user to a new namespace
        // POST /iam/v4/public/users/invite
        public async Task<IamModels.ModelInviteUserResponse> InviteAdminAsync(
            UsersInviteAdminRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/public/users/invite")
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelInviteUserResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a game studio invitation from a platform account</summary>
        /// <remarks>
        /// <para>Creates the invitation for a new game studio namespace from a verified platform account. It is the platform version of [PublicInviteUserV4]: the email address comes from the linking token and no invitation email is sent. Only works in multi-tenant mode for the Admin Portal client, and when admin platform sign up is enabled. The call does not consume the linking token.</para>
        /// <para>- **`linkingToken`**: linking token returned by the platform login when the platform account is not linked</para>
        /// <para>- **`namespace`**: new namespace to create for the user</para>
        /// <para>- **`namespaceDisplayName`**: display name of the new namespace</para>
        /// <para>- **`displayName`** (optional): display name of the user, the name of the platform account is used when empty</para>
        /// <para>- **`additionalData`** (optional): extra data as a JSON object string, such as UTM parameters</para>
        /// <para>The display name must pass the input validation rules, and be unique when unique display name is enabled. When it does not, the error carries the checked name in **`messageVariables.displayName`**, so the caller can ask for another one.</para>
        /// <para>Calling again with the same namespace and the same platform account returns the existing invitation. A platform account keeps one pending invitation: calling with another namespace replaces the earlier invitation and frees its namespace. The invitation can only be accepted with the platform account that created it.</para>
        /// </remarks>
        // CreatePlatformInvite — Creates a game studio invitation from a platform account
        // POST /iam/v4/public/users/invite/platform
        public async Task<IamModels.ModelPlatformInviteUserResponse> CreatePlatformInviteAsync(
            UsersCreatePlatformInviteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/public/users/invite/platform")
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelPlatformInviteUserResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Checks the account state of a platform account before studio sign up</summary>
        /// <remarks>
        /// <para>Checks what the Admin Portal login website should do with a platform account that is not linked to any account. Only works in multi-tenant mode for the Admin Portal client, and when admin platform sign up is enabled. The call has no side effect and does not consume the linking token.</para>
        /// <para>- **`linkingToken`**: linking token returned by the platform login when the platform account is not linked</para>
        /// <para>Result **`status`**:</para>
        /// <para>- **`new`**: no account uses the email address, the user can sign up a new studio</para>
        /// <para>- **`link`**: an admin account uses the email address, the user can link the platform account to it by logging in with the password</para>
        /// <para>- **`taken`**: a non-admin account (for example a player) uses the email address, so sign up is not possible. The email address is not returned.</para>
        /// </remarks>
        // CheckPlatformInvite — Checks the account state of a platform account before studio sign up
        // POST /iam/v4/public/users/invite/platform/check
        public async Task<IamModels.ModelPlatformInviteCheckResponse> CheckPlatformInviteAsync(
            UsersCheckPlatformInviteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/public/users/invite/platform/check")
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelPlatformInviteCheckResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Upgrades a headless account and verifies the email address with redirect</summary>
        /// <remarks>
        /// <para>Forward version of the headless account upgrade. Upgrades a headless account by linking it with an email address, username, and password, and verifies the email address in a single call.</para>
        /// <para>To get a verification code, use the send verification code operation.</para>
        /// <para>Optionally updates user data immediately after the upgrade when profile fields are included.</para>
        /// </remarks>
        // UpgradeAndValidateForward — Upgrades a headless account and verifies the email address with redirect
        // POST /iam/v4/public/users/me/headless/code/verify/forward
        public async Task<string> UpgradeAndValidateForwardAsync(
            UsersUpgradeAndValidateForwardRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/public/users/me/headless/code/verify/forward")
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            var locs = resp.Headers.ContainsKey("Location") ? resp.Headers["Location"] : null;
return locs != null && locs.Count > 0 ? locs[0] : "";
        }

    }

    // AdminUsersListAdminsRequest — Lists admin users in a namespace
    // GET /iam/v3/admin/namespaces/{namespace}/admins
    public class AdminUsersListAdminsRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string After { get; set; }
        public string Before { get; set; }
        public DateTime? EndDate { get; set; }
        public long? Limit { get; set; }
        public string Query { get; set; }
        public string RoleId { get; set; }
        public DateTime? StartDate { get; set; }

        public AdminUsersListAdminsRequest()
        {
        }
    }

    // AdminUsersListByPlatformIdRequest — Lists user IDs by platform user ID
    // POST /iam/v3/admin/namespaces/{namespace}/platforms/{platformId}/users
    public class AdminUsersListByPlatformIdRequest
    {
        // Required
        public string PlatformId { get; }
        public IamModels.ModelPlatformUserIDRequestV1 Body { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? RawPID { get; set; }
        public bool? RawPUID { get; set; }

        public AdminUsersListByPlatformIdRequest(string platformId, IamModels.ModelPlatformUserIDRequestV1 body)
        {
            PlatformId = platformId;
            Body = body;
        }
    }

    // AdminUsersGetByPlatformUserIdRequest — Retrieves a user by platform user ID
    // GET /iam/v3/admin/namespaces/{namespace}/platforms/{platformId}/users/{platformUserId}
    public class AdminUsersGetByPlatformUserIdRequest
    {
        // Required
        public string PlatformId { get; }
        public string PlatformUserId { get; }

        // Optional
        public string Namespace { get; set; }
        public string PidType { get; set; }

        public AdminUsersGetByPlatformUserIdRequest(string platformId, string platformUserId)
        {
            PlatformId = platformId;
            PlatformUserId = platformUserId;
        }
    }

    // AdminUsersGetByEmailRequest — Retrieves a user by email address
    // GET /iam/v3/admin/namespaces/{namespace}/users
    public class AdminUsersGetByEmailRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string EmailAddress { get; set; }

        public AdminUsersGetByEmailRequest()
        {
        }
    }

    // AdminUsersBulkUpdateRequest — Updates users in bulk
    // PUT /iam/v3/admin/namespaces/{namespace}/users
    public class AdminUsersBulkUpdateRequest
    {
        // Required
        public IamModels.ModelUsersUpdateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersBulkUpdateRequest(IamModels.ModelUsersUpdateRequest body)
        {
            Body = body;
        }
    }

    // AdminUsersBulkGetBansRequest — Retrieves bans for a list of users
    // POST /iam/v3/admin/namespaces/{namespace}/users/bans
    public class AdminUsersBulkGetBansRequest
    {
        // Required
        public IamModels.ModelGetBulkUserBansRequest Body { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? ActiveOnly { get; set; }
        public string BanType { get; set; }

        public AdminUsersBulkGetBansRequest(IamModels.ModelGetBulkUserBansRequest body)
        {
            Body = body;
        }
    }

    // AdminUsersBulkGetRequest — Retrieves users by user ID
    // POST /iam/v3/admin/namespaces/{namespace}/users/bulk
    public class AdminUsersBulkGetRequest
    {
        // Required
        public IamModels.ModelAdminBulkUserRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersBulkGetRequest(IamModels.ModelAdminBulkUserRequest body)
        {
            Body = body;
        }
    }

    // AdminUsersBulkGetPlatformsRequest — Retrieves platform information for a list of users
    // POST /iam/v3/admin/namespaces/{namespace}/users/bulk/platforms
    public class AdminUsersBulkGetPlatformsRequest
    {
        // Required
        public IamModels.ModelUserIDsRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersBulkGetPlatformsRequest(IamModels.ModelUserIDsRequest body)
        {
            Body = body;
        }
    }

    // AdminUsersListByCursorRequest — Retrieves users using cursor-based pagination
    // POST /iam/v3/admin/namespaces/{namespace}/users/cursor
    public class AdminUsersListByCursorRequest
    {
        // Required
        public IamModels.ModelCursorGetUserRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersListByCursorRequest(IamModels.ModelCursorGetUserRequest body)
        {
            Body = body;
        }
    }

    // AdminUsersInviteV3Request — Invites a user to the namespace
    // POST /iam/v3/admin/namespaces/{namespace}/users/invite
    public class AdminUsersInviteV3Request
    {
        // Required
        public IamModels.ModelInviteUserRequestV3 Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersInviteV3Request(IamModels.ModelInviteUserRequestV3 body)
        {
            Body = body;
        }
    }

    // AdminUsersSearchPlatformLinkingHistoryRequest — Searches link history for a platform user ID
    // GET /iam/v3/admin/namespaces/{namespace}/users/linkhistories
    public class AdminUsersSearchPlatformLinkingHistoryRequest
    {
        // Required
        public string PlatformId { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string PlatformUserId { get; set; }

        public AdminUsersSearchPlatformLinkingHistoryRequest(string platformId)
        {
            PlatformId = platformId;
        }
    }

    // AdminUsersListUsersWithAccelbyteAccountRequest — Lists users with Justice platform accounts
    // GET /iam/v3/admin/namespaces/{namespace}/users/platforms/justice
    public class AdminUsersListUsersWithAccelbyteAccountRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminUsersListUsersWithAccelbyteAccountRequest()
        {
        }
    }

    // AdminUsersSearchRequest — Searches users in the namespace
    // GET /iam/v3/admin/namespaces/{namespace}/users/search
    public class AdminUsersSearchRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string By { get; set; }
        public string EndDate { get; set; }
        public bool? IncludeTotal { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string PlatformBy { get; set; }
        public string PlatformId { get; set; }
        public string Query { get; set; }
        public string RoleIds { get; set; }
        public string SelectedFields { get; set; }
        public bool? SkipLoginQueue { get; set; }
        public string StartDate { get; set; }
        public string TagIds { get; set; }
        public bool? TestAccount { get; set; }

        public AdminUsersSearchRequest()
        {
        }
    }

    // AdminUsersBulkGetByEmailRequest — Retrieves users by email address in bulk
    // POST /iam/v3/admin/namespaces/{namespace}/users/search/bulk
    public class AdminUsersBulkGetByEmailRequest
    {
        // Required
        public IamModels.ModelListEmailAddressRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersBulkGetByEmailRequest(IamModels.ModelListEmailAddressRequest body)
        {
            Body = body;
        }
    }

    // AdminUsersGetRequest — Retrieves a user by user ID
    // GET /iam/v3/admin/namespaces/{namespace}/users/{userId}
    public class AdminUsersGetRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersGetRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminUsersUpdateV3Request — Updates a user
    // PATCH /iam/v3/admin/namespaces/{namespace}/users/{userId}
    public class AdminUsersUpdateV3Request
    {
        // Required
        public string UserId { get; }
        public IamModels.ModelUserUpdateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersUpdateV3Request(string userId, IamModels.ModelUserUpdateRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminUsersListBansRequest — Retrieves ban records for a user
    // GET /iam/v3/admin/namespaces/{namespace}/users/{userId}/bans
    public class AdminUsersListBansRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? ActiveOnly { get; set; }
        public string After { get; set; }
        public string Before { get; set; }
        public long? Limit { get; set; }

        public AdminUsersListBansRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminUsersBanRequest — Bans a user
    // POST /iam/v3/admin/namespaces/{namespace}/users/{userId}/bans
    public class AdminUsersBanRequest
    {
        // Required
        public string UserId { get; }
        public IamModels.ModelBanCreateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersBanRequest(string userId, IamModels.ModelBanCreateRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminUsersGetBanSummaryRequest — Retrieves a summary of ban records for a user
    // GET /iam/v3/admin/namespaces/{namespace}/users/{userId}/bans/summary
    public class AdminUsersGetBanSummaryRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersGetBanSummaryRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminUsersUpdateBanRequest — Enables or disables a ban for a user
    // PATCH /iam/v3/admin/namespaces/{namespace}/users/{userId}/bans/{banId}
    public class AdminUsersUpdateBanRequest
    {
        // Required
        public string BanId { get; }
        public string UserId { get; }
        public IamModels.ModelBanUpdateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersUpdateBanRequest(string banId, string userId, IamModels.ModelBanUpdateRequest body)
        {
            BanId = banId;
            UserId = userId;
            Body = body;
        }
    }

    // AdminUsersSendVerificationCodeRequest — Sends a verification code to a user
    // POST /iam/v3/admin/namespaces/{namespace}/users/{userId}/code/request
    public class AdminUsersSendVerificationCodeRequest
    {
        // Required
        public string UserId { get; }
        public IamModels.ModelSendVerificationCodeRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersSendVerificationCodeRequest(string userId, IamModels.ModelSendVerificationCodeRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminUsersValidateCodeRequest — Verifies or consumes a verification code for a user
    // POST /iam/v3/admin/namespaces/{namespace}/users/{userId}/code/verify
    public class AdminUsersValidateCodeRequest
    {
        // Required
        public string UserId { get; }
        public IamModels.ModelUserVerificationRequestV1 Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersValidateCodeRequest(string userId, IamModels.ModelUserVerificationRequestV1 body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminUsersListVerificationCodesRequest — Retrieves active verification codes for a user
    // GET /iam/v3/admin/namespaces/{namespace}/users/{userId}/codes
    public class AdminUsersListVerificationCodesRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersListVerificationCodesRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminUsersGetDeletionStatusRequest — Retrieves deletion status for a user
    // GET /iam/v3/admin/namespaces/{namespace}/users/{userId}/deletion/status
    public class AdminUsersGetDeletionStatusRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersGetDeletionStatusRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminUsersUpdateDeletionStatusRequest — Updates deletion status for a user
    // PATCH /iam/v3/admin/namespaces/{namespace}/users/{userId}/deletion/status
    public class AdminUsersUpdateDeletionStatusRequest
    {
        // Required
        public string UserId { get; }
        public IamModels.ModelUpdateUserDeletionStatusRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersUpdateDeletionStatusRequest(string userId, IamModels.ModelUpdateUserDeletionStatusRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminUsersListDistinctActivePlatformAccountsRequest — Retrieves distinct platform accounts linked to a user
    // GET /iam/v3/admin/namespaces/{namespace}/users/{userId}/distinctPlatforms
    public class AdminUsersListDistinctActivePlatformAccountsRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersListDistinctActivePlatformAccountsRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminUsersUpgradeAndValidateRequest — Verifies or consumes a verification code
    // POST /iam/v3/admin/namespaces/{namespace}/users/{userId}/headless/code/verify
    public class AdminUsersUpgradeAndValidateRequest
    {
        // Required
        public string UserId { get; }
        public IamModels.ModelUpgradeHeadlessAccountWithVerificationCodeRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersUpgradeAndValidateRequest(string userId, IamModels.ModelUpgradeHeadlessAccountWithVerificationCodeRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminUsersDeleteRequest — Deletes a user's information
    // DELETE /iam/v3/admin/namespaces/{namespace}/users/{userId}/information
    public class AdminUsersDeleteRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersDeleteRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminUsersGetLoginHistoryRequest — Retrieves login history for a user
    // GET /iam/v3/admin/namespaces/{namespace}/users/{userId}/logins/histories
    public class AdminUsersGetLoginHistoryRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public double? After { get; set; }
        public double? Before { get; set; }
        public long? Limit { get; set; }

        public AdminUsersGetLoginHistoryRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminUsersUpdatePasswordRequest — Updates a user's password
    // PUT /iam/v3/admin/namespaces/{namespace}/users/{userId}/password
    public class AdminUsersUpdatePasswordRequest
    {
        // Required
        public string UserId { get; }
        public IamModels.ModelUserPasswordUpdateV3Request Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersUpdatePasswordRequest(string userId, IamModels.ModelUserPasswordUpdateV3Request body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminUsersSetPermissionsRequest — Replaces a user's permissions
    // PUT /iam/v3/admin/namespaces/{namespace}/users/{userId}/permissions
    public class AdminUsersSetPermissionsRequest
    {
        // Required
        public string UserId { get; }
        public IamModels.AccountcommonPermissionsV1 Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersSetPermissionsRequest(string userId, IamModels.AccountcommonPermissionsV1 body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminUsersAddPermissionRequest — Adds permissions to the user
    // POST /iam/v3/admin/namespaces/{namespace}/users/{userId}/permissions
    public class AdminUsersAddPermissionRequest
    {
        // Required
        public string UserId { get; }
        public IamModels.AccountcommonPermissionsV1 Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersAddPermissionRequest(string userId, IamModels.AccountcommonPermissionsV1 body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminUsersBulkRemovePermissionsRequest — Deletes user permissions
    // DELETE /iam/v3/admin/namespaces/{namespace}/users/{userId}/permissions
    public class AdminUsersBulkRemovePermissionsRequest
    {
        // Required
        public string UserId { get; }
        public List<IamModels.ModelPermissionDeleteRequest> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersBulkRemovePermissionsRequest(string userId, List<IamModels.ModelPermissionDeleteRequest> body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminUsersRemovePermissionRequest — Deletes a permission from a user
    // DELETE /iam/v3/admin/namespaces/{namespace}/users/{userId}/permissions/{resource}/{action}
    public class AdminUsersRemovePermissionRequest
    {
        // Required
        public long Action { get; }
        public string Resource { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersRemovePermissionRequest(long action, string resource, string userId)
        {
            Action = action;
            Resource = resource;
            UserId = userId;
        }
    }

    // AdminUsersListPlatformAccountsRequest — Lists platform accounts linked to a user
    // GET /iam/v3/admin/namespaces/{namespace}/users/{userId}/platforms
    public class AdminUsersListPlatformAccountsRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public string After { get; set; }
        public string Before { get; set; }
        public long? Limit { get; set; }
        public string PlatformId { get; set; }
        public string TargetNamespace { get; set; }

        public AdminUsersListPlatformAccountsRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminUsersListDistinctPlatformAccountsRequest — Lists distinct third-party platforms linked to a user
    // GET /iam/v3/admin/namespaces/{namespace}/users/{userId}/platforms/distinct
    public class AdminUsersListDistinctPlatformAccountsRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public string Status { get; set; }

        public AdminUsersListDistinctPlatformAccountsRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminUsersListAccelbyteAccountsRequest — Lists Justice platform accounts for a user
    // GET /iam/v3/admin/namespaces/{namespace}/users/{userId}/platforms/justice
    public class AdminUsersListAccelbyteAccountsRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersListAccelbyteAccountsRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminUsersGetMappingRequest — Retrieves the namespace user ID mapping for a user
    // GET /iam/v3/admin/namespaces/{namespace}/users/{userId}/platforms/justice/{targetNamespace}
    public class AdminUsersGetMappingRequest
    {
        // Required
        public string TargetNamespace { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? CreateIfNotFound { get; set; }

        public AdminUsersGetMappingRequest(string targetNamespace, string userId)
        {
            TargetNamespace = targetNamespace;
            UserId = userId;
        }
    }

    // AdminUsersCreateFromPublisherRequest — Creates a Justice user from a publisher user
    // POST /iam/v3/admin/namespaces/{namespace}/users/{userId}/platforms/justice/{targetNamespace}
    public class AdminUsersCreateFromPublisherRequest
    {
        // Required
        public string TargetNamespace { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersCreateFromPublisherRequest(string targetNamespace, string userId)
        {
            TargetNamespace = targetNamespace;
            UserId = userId;
        }
    }

    // AdminUsersLinkPlatformAccountForcedRequest — Links a platform account to a user
    // POST /iam/v3/admin/namespaces/{namespace}/users/{userId}/platforms/link
    public class AdminUsersLinkPlatformAccountForcedRequest
    {
        // Required
        public string UserId { get; }
        public IamModels.ModelLinkPlatformAccountRequest Body { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? SkipConflict { get; set; }

        public AdminUsersLinkPlatformAccountForcedRequest(string userId, IamModels.ModelLinkPlatformAccountRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminUsersGetPlatformLinkingHistoryRequest — Lists platform link history for a user
    // GET /iam/v3/admin/namespaces/{namespace}/users/{userId}/platforms/link/histories
    public class AdminUsersGetPlatformLinkingHistoryRequest
    {
        // Required
        public string UserId { get; }
        public string PlatformId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersGetPlatformLinkingHistoryRequest(string userId, string platformId)
        {
            UserId = userId;
            PlatformId = platformId;
        }
    }

    // AdminUsersUnlinkPlatformAllRequest — Unlinks a user's account from a platform across all namespaces
    // DELETE /iam/v3/admin/namespaces/{namespace}/users/{userId}/platforms/{platformId}/all
    public class AdminUsersUnlinkPlatformAllRequest
    {
        // Required
        public string PlatformId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersUnlinkPlatformAllRequest(string platformId, string userId)
        {
            PlatformId = platformId;
            UserId = userId;
        }
    }

    // AdminUsersLinkPlatformAccountRequest — Links a user's account to a platform
    // POST /iam/v3/admin/namespaces/{namespace}/users/{userId}/platforms/{platformId}/link
    public class AdminUsersLinkPlatformAccountRequest
    {
        // Required
        public string PlatformId { get; }
        public string UserId { get; }
        public string Ticket { get; }

        // Optional
        public string Namespace { get; set; }
        public string AppId { get; set; }

        public AdminUsersLinkPlatformAccountRequest(string platformId, string userId, string ticket)
        {
            PlatformId = platformId;
            UserId = userId;
            Ticket = ticket;
        }
    }

    // AdminUsersDeletePlatformLinkingRestrictionRequest — Removes a user's platform linking restriction
    // DELETE /iam/v3/admin/namespaces/{namespace}/users/{userId}/platforms/{platformId}/link/restrictions
    public class AdminUsersDeletePlatformLinkingRestrictionRequest
    {
        // Required
        public string PlatformId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersDeletePlatformLinkingRestrictionRequest(string platformId, string userId)
        {
            PlatformId = platformId;
            UserId = userId;
        }
    }

    // AdminUsersGetPlatformLinkStatusRequest — Checks the link status of a third-party platform token
    // POST /iam/v3/admin/namespaces/{namespace}/users/{userId}/platforms/{platformId}/linkStatus
    public class AdminUsersGetPlatformLinkStatusRequest
    {
        // Required
        public string PlatformId { get; }
        public string UserId { get; }
        public string PlatformToken { get; }

        // Optional
        public string Namespace { get; set; }
        public string AppId { get; set; }

        public AdminUsersGetPlatformLinkStatusRequest(string platformId, string userId, string platformToken)
        {
            PlatformId = platformId;
            UserId = userId;
            PlatformToken = platformToken;
        }
    }

    // AdminUsersGetPlatformAccountMetadataRequest — Retrieves platform account metadata for a user
    // GET /iam/v3/admin/namespaces/{namespace}/users/{userId}/platforms/{platformId}/metadata
    public class AdminUsersGetPlatformAccountMetadataRequest
    {
        // Required
        public string PlatformId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? CrossNamespace { get; set; }

        public AdminUsersGetPlatformAccountMetadataRequest(string platformId, string userId)
        {
            PlatformId = platformId;
            UserId = userId;
        }
    }

    // AdminUsersSetRolesV3Request — Replaces the roles assigned to a user
    // PATCH /iam/v3/admin/namespaces/{namespace}/users/{userId}/roles
    public class AdminUsersSetRolesV3Request
    {
        // Required
        public string UserId { get; }
        public List<IamModels.ModelNamespaceRoleRequest> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersSetRolesV3Request(string userId, List<IamModels.ModelNamespaceRoleRequest> body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminUsersGetStateRequest — Retrieves the state of a user account
    // GET /iam/v3/admin/namespaces/{namespace}/users/{userId}/state
    public class AdminUsersGetStateRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersGetStateRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminUsersUpdateStatusRequest — Enables or disables a user account
    // PATCH /iam/v3/admin/namespaces/{namespace}/users/{userId}/status
    public class AdminUsersUpdateStatusRequest
    {
        // Required
        public string UserId { get; }
        public IamModels.ModelUpdateUserStatusRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersUpdateStatusRequest(string userId, IamModels.ModelUpdateUserStatusRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminUsersUpdateTrustedIdentityRequest — Updates a user's identity without email notification
    // PATCH /iam/v3/admin/namespaces/{namespace}/users/{userId}/trustly/identity
    public class AdminUsersUpdateTrustedIdentityRequest
    {
        // Required
        public string UserId { get; }
        public IamModels.ModelUserIdentityUpdateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersUpdateTrustedIdentityRequest(string userId, IamModels.ModelUserIdentityUpdateRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminUsersForceVerifyRequest — Verifies a user account
    // PUT /iam/v3/admin/namespaces/{namespace}/users/{userId}/verify
    public class AdminUsersForceVerifyRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersForceVerifyRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminUsersGetMyRequest — Retrieves the current user account
    // GET /iam/v3/admin/users/me
    public class AdminUsersGetMyRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminUsersGetMyRequest()
        {
        }
    }

    // AdminUsersListInvitationHistoriesRequest — Lists invitation histories for studio namespaces
    // GET /iam/v4/admin/invitationHistories
    public class AdminUsersListInvitationHistoriesRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminUsersListInvitationHistoriesRequest()
        {
        }
    }

    // AdminUsersGetInvitationHistoryRequest — Retrieves invitation history for a specific namespace
    // GET /iam/v4/admin/namespaces/{namespace}/invitationHistories
    public class AdminUsersGetInvitationHistoryRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminUsersGetInvitationHistoryRequest()
        {
        }
    }

    // AdminUsersGetUserInvitationHistoryRequest — Retrieves user invitation history for a specific namespace
    // GET /iam/v4/admin/namespaces/{namespace}/invitationHistories/users
    public class AdminUsersGetUserInvitationHistoryRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminUsersGetUserInvitationHistoryRequest()
        {
        }
    }

    // AdminUsersCreateTestRequest — Creates test users without sending verification emails
    // POST /iam/v4/admin/namespaces/{namespace}/test_users
    public class AdminUsersCreateTestRequest
    {
        // Required
        public IamModels.AccountCreateTestUsersRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersCreateTestRequest(IamModels.AccountCreateTestUsersRequest body)
        {
            Body = body;
        }
    }

    // AdminUsersCreateRequest — Creates a new user account
    // POST /iam/v4/admin/namespaces/{namespace}/users
    public class AdminUsersCreateRequest
    {
        // Required
        public IamModels.AccountCreateUserRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersCreateRequest(IamModels.AccountCreateUserRequest body)
        {
            Body = body;
        }
    }

    // AdminUsersBulkUpdateAccountTypeRequest — Updates user account types in bulk.
    // PATCH /iam/v4/admin/namespaces/{namespace}/users/bulk/accountType
    public class AdminUsersBulkUpdateAccountTypeRequest
    {
        // Required
        public IamModels.ModelBulkAccountTypeUpdateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersBulkUpdateAccountTypeRequest(IamModels.ModelBulkAccountTypeUpdateRequest body)
        {
            Body = body;
        }
    }

    // AdminUsersBulkCheckValidRequest — Checks whether user IDs are valid
    // POST /iam/v4/admin/namespaces/{namespace}/users/bulk/validate
    public class AdminUsersBulkCheckValidRequest
    {
        // Required
        public IamModels.ModelCheckValidUserIDRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersBulkCheckValidRequest(IamModels.ModelCheckValidUserIDRequest body)
        {
            Body = body;
        }
    }

    // AdminUsersUpdateRequest — Updates a user's profile
    // PUT /iam/v4/admin/namespaces/{namespace}/users/{userId}
    public class AdminUsersUpdateRequest
    {
        // Required
        public string UserId { get; }
        public IamModels.ModelUserUpdateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersUpdateRequest(string userId, IamModels.ModelUserUpdateRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminUsersUpdateEmailRequest — Updates a user's email address
    // PUT /iam/v4/admin/namespaces/{namespace}/users/{userId}/email
    public class AdminUsersUpdateEmailRequest
    {
        // Required
        public string UserId { get; }
        public IamModels.ModelEmailUpdateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersUpdateEmailRequest(string userId, IamModels.ModelEmailUpdateRequest body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminUsersGetMfaStatusRequest — Retrieves a user's 2FA status
    // GET /iam/v4/admin/namespaces/{namespace}/users/{userId}/mfa/status
    public class AdminUsersGetMfaStatusRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersGetMfaStatusRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminUsersListRolesRequest — Lists roles assigned to a user
    // GET /iam/v4/admin/namespaces/{namespace}/users/{userId}/roles
    public class AdminUsersListRolesRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersListRolesRequest(string userId)
        {
            UserId = userId;
        }
    }

    // AdminUsersSetRolesRequest — Replaces all roles assigned to a user
    // PUT /iam/v4/admin/namespaces/{namespace}/users/{userId}/roles
    public class AdminUsersSetRolesRequest
    {
        // Required
        public string UserId { get; }
        public IamModels.ModelAddUserRoleV4Request Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersSetRolesRequest(string userId, IamModels.ModelAddUserRoleV4Request body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminUsersAssignRoleRequest — Adds roles to a user's current role assignments.
    // POST /iam/v4/admin/namespaces/{namespace}/users/{userId}/roles
    public class AdminUsersAssignRoleRequest
    {
        // Required
        public string UserId { get; }
        public IamModels.ModelAddUserRoleV4Request Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersAssignRoleRequest(string userId, IamModels.ModelAddUserRoleV4Request body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminUsersRevokeRoleRequest — Removes roles from a user
    // DELETE /iam/v4/admin/namespaces/{namespace}/users/{userId}/roles
    public class AdminUsersRevokeRoleRequest
    {
        // Required
        public string UserId { get; }
        public IamModels.ModelRemoveUserRoleV4Request Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersRevokeRoleRequest(string userId, IamModels.ModelRemoveUserRoleV4Request body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminUsersInviteRequest — Invites a user and assigns a role
    // POST /iam/v4/admin/users/invite
    public class AdminUsersInviteRequest
    {
        // Required
        public IamModels.ModelInviteUserRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersInviteRequest(IamModels.ModelInviteUserRequest body)
        {
            Body = body;
        }
    }

    // AdminUsersUpdateMyRequest — Updates the current admin user's profile
    // PATCH /iam/v4/admin/users/me
    public class AdminUsersUpdateMyRequest
    {
        // Required
        public IamModels.ModelUserUpdateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUsersUpdateMyRequest(IamModels.ModelUserUpdateRequest body)
        {
            Body = body;
        }
    }


    // AdminUsersResource — admin-scoped users operations.
    public class AdminUsersResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminUsersResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists admin users in a namespace</summary>
        /// <remarks>
        /// <para>Lists all users with admin role (role with `admin_role` set to true).</para>
        /// <para>Behavior:</para>
        /// <para>- When query is set, searches users whose email address or display name matches the query.</para>
        /// <para>- When `roleId` is set, searches users with the specified role.</para>
        /// <para>- When `startDate` and `endDate` are set, searches users created within that date range.</para>
        /// <para>- When `startDate` is set, searches users created from that date onward.</para>
        /// <para>- When `endDate` is set, searches users created up to that date.</para>
        /// <para>In multi-tenant mode:</para>
        /// <para>- A super admin searching in the super admin namespace returns all admin users.</para>
        /// <para>- A super admin searching in a game studio namespace returns all admin users under that namespace.</para>
        /// <para>- A studio admin searching in their studio namespace returns all admin users in that namespace.</para>
        /// <para>Returns all admins from all namespaces for callers in the publisher namespace. Otherwise, returns all admins from the path namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>after: Cursor for forward pagination</description></item>
        /// <item><description>before: Cursor for backward pagination</description></item>
        /// <item><description>endDate: End Date, format YYYY-MM-DD</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>query: Query, can be either display name or email address</description></item>
        /// <item><description>roleId: IAM role ID</description></item>
        /// <item><description>startDate: Start Date, format YYYY-MM-DD</description></item>
        /// </list>
        /// </remarks>
        // ListAdmins — Lists admin users in a namespace
        // GET /iam/v3/admin/namespaces/{namespace}/admins
        public async Task<IamModels.ModelGetUsersResponseWithPagination> ListAdminsAsync(
            AdminUsersListAdminsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/admins")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("after", req.After)
                .WithQueryParamOptional("before", req.Before)
                .WithQueryParamOptional("endDate", req.EndDate?.ToString())
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("query", req.Query)
                .WithQueryParamOptional("roleId", req.RoleId)
                .WithQueryParamOptional("startDate", req.StartDate?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelGetUsersResponseWithPagination>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists user IDs by platform user ID</summary>
        /// <remarks>
        /// <para>Lists AccelByte user IDs matching the given platform user IDs in the namespace.</para>
        /// <para>Supported platforms:</para>
        /// <para>- steam</para>
        /// <para>- steamopenid</para>
        /// <para>- ps4web</para>
        /// <para>- ps4</para>
        /// <para>- ps5</para>
        /// <para>- live</para>
        /// <para>- xblweb</para>
        /// <para>- oculus</para>
        /// <para>- oculusweb</para>
        /// <para>- facebook</para>
        /// <para>- google</para>
        /// <para>- googleplaygames</para>
        /// <para>- twitch</para>
        /// <para>- discord</para>
        /// <para>- android</para>
        /// <para>- ios</para>
        /// <para>- apple</para>
        /// <para>- device</para>
        /// <para>- justice</para>
        /// <para>- epicgames</para>
        /// <para>- nintendo</para>
        /// <para>- awscognito</para>
        /// <para>- netflix</para>
        /// <para>- snapchat</para>
        /// <para>- oidc platform id</para>
        /// <para>Note:</para>
        /// <para>**nintendo platform user ID**: Append the Environment ID to the NSA ID using a colon separator. Example: kmzwa8awaa:dd1</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// <item><description>rawPID: Whether to return raw platform user IDs. When false, the service encrypts some platform user IDs. Deprecated; use `rawPUID` instead.</description></item>
        /// <item><description>rawPUID: Whether to return raw platform user IDs. When false, the service encrypts some platform user IDs.</description></item>
        /// </list>
        /// </remarks>
        // ListByPlatformId — Lists user IDs by platform user ID
        // POST /iam/v3/admin/namespaces/{namespace}/platforms/{platformId}/users
        public async Task<IamModels.AccountcommonUserPlatforms> ListByPlatformIdAsync(
            AdminUsersListByPlatformIdRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/platforms/{platformId}/users")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("platformId", req.PlatformId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("rawPID", req.RawPID?.ToString().ToLower())
                .WithQueryParamOptional("rawPUID", req.RawPUID?.ToString().ToLower())
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.AccountcommonUserPlatforms>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a user by platform user ID</summary>
        /// <remarks>
        /// <para>Retrieves user information by platform ID and platform user ID. Several platforms are grouped under account groups; specify either the platform ID or platform group as the `platformId`.</para>
        /// <para>Example: for the steam network platform, use steamnetwork, steam, or steamopenid as the `platformId`.</para>
        /// <para>**Supported platforms:**</para>
        /// <para>- Steam group (steamnetwork): steam, steamopenid</para>
        /// <para>- PSN group (psn): ps4web, ps4, ps5</para>
        /// <para>- XBOX group (xbox): live, xblweb</para>
        /// <para>- Oculus group (oculusgroup): oculus, oculusweb</para>
        /// <para>- Google group (google): google, googleplaygames</para>
        /// <para>- epicgames, facebook, twitch, discord, android, ios, apple, device, nintendo, awscognito, amazon, netflix, snapchat, oidc platform id</para>
        /// <para>Notes:</para>
        /// <para>- **Nintendo platform user ID**: Append the Environment ID to the NSA ID using a colon separator. Example: kmzwa8awaa:dd1</para>
        /// <para>- **Oculus**: to query by app user ID, set the `pidType` parameter to OCULUS_APP_USER_ID (game namespace only).</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// <item><description>platformUserId: User identifier on the third-party platform</description></item>
        /// <item><description>pidType: Platform User ID Type</description></item>
        /// </list>
        /// </remarks>
        // GetByPlatformUserId — Retrieves a user by platform user ID
        // GET /iam/v3/admin/namespaces/{namespace}/platforms/{platformId}/users/{platformUserId}
        public async Task<IamModels.ModelUserResponse> GetByPlatformUserIdAsync(
            AdminUsersGetByPlatformUserIdRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/platforms/{platformId}/users/{platformUserId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("platformId", req.PlatformId)
                .WithPathParam("platformUserId", req.PlatformUserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("pidType", req.PidType)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelUserResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a user by email address</summary>
        /// <remarks>
        /// <para>Retrieves the user who owns the given email address.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>emailAddress: Email Address, should follow OWASP email format</description></item>
        /// </list>
        /// </remarks>
        // GetByEmail — Retrieves a user by email address
        // GET /iam/v3/admin/namespaces/{namespace}/users
        public async Task<IamModels.ModelUserResponse> GetByEmailAsync(
            AdminUsersGetByEmailRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("emailAddress", req.EmailAddress)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelUserResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates users in bulk</summary>
        /// <remarks>
        /// <para>Updates users in bulk based on the provided data.</para>
        /// <para>Supported fields:</para>
        /// <para>- skipLoginQueue</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkUpdate — Updates users in bulk
        // PUT /iam/v3/admin/namespaces/{namespace}/users
        public async Task BulkUpdateAsync(
            AdminUsersBulkUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves bans for a list of users</summary>
        /// <remarks>
        /// <para>Returns ban records for the specified user IDs.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:BAN:USER [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>activeOnly: Filter ban based on the ban status. If you set this, only active ban returned</description></item>
        /// <item><description>banType: Ban type to filter results by.</description></item>
        /// </list>
        /// </remarks>
        // BulkGetBans — Retrieves bans for a list of users
        // POST /iam/v3/admin/namespaces/{namespace}/users/bans
        public async Task<IamModels.ModelGetUserBanV3Response> BulkGetBansAsync(
            AdminUsersBulkGetBansRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/bans")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("activeOnly", req.ActiveOnly?.ToString().ToLower())
                .WithQueryParamOptional("banType", req.BanType)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelGetUserBanV3Response>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves users by user ID</summary>
        /// <remarks>
        /// <para>Retrieves user information for the given list of user IDs within the namespace.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkGet — Retrieves users by user ID
        // POST /iam/v3/admin/namespaces/{namespace}/users/bulk
        public async Task<IamModels.ModelListUserInformationResult> BulkGetAsync(
            AdminUsersBulkGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/bulk")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelListUserInformationResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves platform information for a list of users</summary>
        /// <remarks>
        /// <para>Retrieves platform information for users by user ID.</para>
        /// <para>Notes:</para>
        /// <para>- The limit is 100 users per request.</para>
        /// <para>- For game namespaces, searches by game user ID; otherwise searches by publisher namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkGetPlatforms — Retrieves platform information for a list of users
        // POST /iam/v3/admin/namespaces/{namespace}/users/bulk/platforms
        public async Task<IamModels.ModelListBulkUserPlatformsResponse> BulkGetPlatformsAsync(
            AdminUsersBulkGetPlatformsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/bulk/platforms")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelListBulkUserPlatformsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves users using cursor-based pagination</summary>
        /// <remarks>
        /// <para>1. **Cursor-Based Retrieval**</para>
        /// <para>	Fetches user records ordered by `created_at` ASC, `user_id` ASC for stable pagination.</para>
        /// <para>	Pagination uses a cursor consisting of `created_at` and `user_id`.</para>
        /// <para>2. **Field Selection**</para>
        /// <para>	By default, only the user ID is returned.</para>
        /// <para>	To include additional fields, specify them under the fields parameter.</para>
        /// <para>	***Supported fields***: ['created_at', 'email_address']</para>
        /// <para>	***Note***: The service silently ignores unsupported fields.</para>
        /// <para>3. **Cursor Mechanics**</para>
        /// <para>	The cursor consists of `created_at` and `user_id` from the last retrieved record.</para>
        /// <para>	The next page fetches records strictly after the provided cursor.</para>
        /// <para>	Records sharing the same `created_at` value as the cursor are excluded to prevent duplication.</para>
        /// <para>4. **Usage**</para>
        /// <para>	For the first request, omit the cursor.</para>
        /// <para>	When the data array is empty, all available records have been retrieved.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ListByCursor — Retrieves users using cursor-based pagination
        // POST /iam/v3/admin/namespaces/{namespace}/users/cursor
        public async Task<IamModels.ModelCursorGetUserResponse> ListByCursorAsync(
            AdminUsersListByCursorRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/cursor")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelCursorGetUserResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Invites a user to the namespace</summary>
        /// <remarks>
        /// <para>Invites an admin or non-admin user to the namespace and optionally assigns a role. The role must apply to the specified namespace. An admin user can only assign roles to namespaces where they have the required permission. When no role is specified, the service assigns only the User role. The invited user also receives the User role by default.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:INVITE [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use InviteAsync() instead. This is API v3, an older version kept for compatibility.")]
        // InviteV3 — Invites a user to the namespace
        // POST /iam/v3/admin/namespaces/{namespace}/users/invite
        public async Task<IamModels.ModelInviteUserResponse> InviteV3Async(
            AdminUsersInviteV3Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/invite")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelInviteUserResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Searches link history for a platform user ID</summary>
        /// <remarks>
        /// <para>If limit is not defined, The default limit is 100</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>platformUserId: User identifier on the third-party platform</description></item>
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// </list>
        /// </remarks>
        // SearchPlatformLinkingHistory — Searches link history for a platform user ID
        // GET /iam/v3/admin/namespaces/{namespace}/users/linkhistories
        public async Task<IamModels.ModelLinkingHistoryResponseWithPagination> SearchPlatformLinkingHistoryAsync(
            AdminUsersSearchPlatformLinkingHistoryRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/linkhistories")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("platformId", req.PlatformId)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("platformUserId", req.PlatformUserId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelLinkingHistoryResponseWithPagination>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists users with Justice platform accounts</summary>
        /// <remarks>
        /// <para>**Requires publisher namespace.**</para>
        /// <para>Returns a list of user IDs and namespaces with their Justice platform accounts. If a user does not have a Justice platform account, the linkedPlatforms field is an empty array.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListUsersWithAccelbyteAccount — Lists users with Justice platform accounts
        // GET /iam/v3/admin/namespaces/{namespace}/users/platforms/justice
        public async Task<IamModels.AccountcommonListUsersWithPlatformAccountsResponse> ListUsersWithAccelbyteAccountAsync(
            AdminUsersListUsersWithAccelbyteAccountRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/platforms/justice")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.AccountcommonListUsersWithPlatformAccountsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Searches users in the namespace</summary>
        /// <remarks>
        /// <para>Searches users in the namespace based on the provided filters.</para>
        /// <para>- By default, searches all users in the specified namespace.</para>
        /// <para>- When query is set, searches users whose email address, display name, username, or third-party account partially matches.</para>
        /// <para>- The query must be 3-30 characters (or 3-40 for email addresses containing '@'); otherwise, the operation returns no results.</para>
        /// <para>- When startDate and endDate are set, searches users created within that range.</para>
        /// <para>- When platformId is set and by is 'thirdparty', searches users by the linked platform.</para>
        /// <para>- When platformBy is set and by is 'thirdparty', searches by platformUserId or platformDisplayName.</para>
        /// <para>- Default limit is 100.</para>
        /// <para>Field selection:</para>
        /// <para>- By default, returns: displayName, authType, createdAt, uniqueDisplayName, deletionStatus, enabled, emailAddress, skipLoginQueue, testAccount.</para>
        /// <para>- To include additional fields, specify them in the selectedFields parameter.</para>
        /// <para>- Supported extra fields: country, emailVerified, avatarUrl, enabled.</para>
        /// <para>In multi-tenant mode, results depend on the admin role and the target namespace type.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>by: Search by given attribute, possible values are emailAddress, displayName, uniqueDisplayName, username and thirdPartyPlatform</description></item>
        /// <item><description>endDate: End Date, format YYYY-MM-DD</description></item>
        /// <item><description>includeTotal: A flag whether this request should include total count, default false</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>platformBy: Search platformBy given attribute, possible values are platformDisplayName</description></item>
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// <item><description>query: Query, can be either email address or display name</description></item>
        /// <item><description>roleIds: Comma separated role ids</description></item>
        /// <item><description>selectedFields: Comma separated selected fields.</description></item>
        /// <item><description>skipLoginQueue: Whether to filter users exempted from the login queue. When not set, results include both exempted and non-exempted users.</description></item>
        /// <item><description>startDate: Start Date, format YYYY-MM-DD</description></item>
        /// <item><description>tagIds: Comma separated tag ids less than 4</description></item>
        /// <item><description>testAccount: A flag to filter test account. if testAccount parameter is not defined, search result will include both real and test accounts</description></item>
        /// </list>
        /// </remarks>
        // Search — Searches users in the namespace
        // GET /iam/v3/admin/namespaces/{namespace}/users/search
        public async Task<IamModels.ModelSearchUsersResponseWithPagination> SearchAsync(
            AdminUsersSearchRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/search")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("by", req.By)
                .WithQueryParamOptional("endDate", req.EndDate)
                .WithQueryParamOptional("includeTotal", req.IncludeTotal?.ToString().ToLower())
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("platformBy", req.PlatformBy)
                .WithQueryParamOptional("platformId", req.PlatformId)
                .WithQueryParamOptional("query", req.Query)
                .WithQueryParamOptional("roleIds", req.RoleIds)
                .WithQueryParamOptional("selectedFields", req.SelectedFields)
                .WithQueryParamOptional("skipLoginQueue", req.SkipLoginQueue?.ToString().ToLower())
                .WithQueryParamOptional("startDate", req.StartDate)
                .WithQueryParamOptional("tagIds", req.TagIds)
                .WithQueryParamOptional("testAccount", req.TestAccount?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelSearchUsersResponseWithPagination>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves users by email address in bulk</summary>
        /// <remarks>
        /// <para>Searches for users matching the provided list of email addresses.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkGetByEmail — Retrieves users by email address in bulk
        // POST /iam/v3/admin/namespaces/{namespace}/users/search/bulk
        public async Task<IamModels.ModelListUserResponse> BulkGetByEmailAsync(
            AdminUsersBulkGetByEmailRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/search/bulk")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelListUserResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a user by user ID</summary>
        /// <remarks>
        /// <para>Admin Get User By User Id</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId} [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a user by user ID
        // GET /iam/v3/admin/namespaces/{namespace}/users/{userId}
        public async Task<IamModels.ModelUserResponse> GetAsync(
            AdminUsersGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/{userId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelUserResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a user</summary>
        /// <remarks>
        /// <para>Updates the specified user with the provided data. A single request can update one or more fields.</para>
        /// <para>Supported fields: country, displayName, languageTag, dateOfBirth, avatarUrl, userName, tags.</para>
        /// <para>- Country: ISO 3166-1 alpha-2 format.</para>
        /// <para>- Date of birth: YYYY-MM-DD format.</para>
        /// <para>- Tags: array of strings, up to 5, no duplicates. Send an empty array to clear all tags.</para>
        /// <para>**Email address update behavior:**</para>
        /// <para>- When the current email is verified, the service sets NewEmailAddress to the new email.</para>
        /// <para>- When the current email is not verified, the service sets LoginId, OldEmailAddress, and EmailAddress to the new email.</para>
        /// <para>- When the email was previously verified then updated, LoginId, OldEmailAddress, and EmailAddress hold the verified email and NewEmailAddress holds the new email.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId} [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use UpdateAsync() instead. This is API v3, an older version kept for compatibility.")]
        // UpdateV3 — Updates a user
        // PATCH /iam/v3/admin/namespaces/{namespace}/users/{userId}
        public async Task<IamModels.ModelUserResponse> UpdateV3Async(
            AdminUsersUpdateV3Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/{userId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelUserResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves ban records for a user</summary>
        /// <remarks>
        /// <para>Returns ban records. Omit the cursor to start from the first page.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:BAN:USER:{userId} [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>activeOnly: Filter ban based on the ban status. If you set this, only active ban returned</description></item>
        /// <item><description>after: Cursor for forward pagination</description></item>
        /// <item><description>before: Cursor for backward pagination</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// </list>
        /// </remarks>
        // ListBans — Retrieves ban records for a user
        // GET /iam/v3/admin/namespaces/{namespace}/users/{userId}/bans
        public async Task<IamModels.ModelGetUserBanV3Response> ListBansAsync(
            AdminUsersListBansRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/{userId}/bans")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("activeOnly", req.ActiveOnly?.ToString().ToLower())
                .WithQueryParamOptional("after", req.After)
                .WithQueryParamOptional("before", req.Before)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelGetUserBanV3Response>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Bans a user</summary>
        /// <remarks>
        /// <para>Bans a user with a specific ban type. Retrieve available ban types and reasons from the ban types operation.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:BAN:USER:{userId} [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Ban — Bans a user
        // POST /iam/v3/admin/namespaces/{namespace}/users/{userId}/bans
        public async Task<IamModels.ModelUserBanResponse> BanAsync(
            AdminUsersBanRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/{userId}/bans")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelUserBanResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a summary of ban records for a user</summary>
        /// <remarks>
        /// <para>Retrieves a summary of ban records for the specified user.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:BAN:USER:{userId} [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GetBanSummary — Retrieves a summary of ban records for a user
        // GET /iam/v3/admin/namespaces/{namespace}/users/{userId}/bans/summary
        public async Task<IamModels.ModelGetUserBanSummary> GetBanSummaryAsync(
            AdminUsersGetBanSummaryRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/{userId}/bans/summary")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelGetUserBanSummary>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Enables or disables a ban for a user</summary>
        /// <remarks>
        /// <para>Set ban status for a single user for a specific ban. Retrieve</para>
        /// <para>user ban and choose the ban ID. Set the form parameter to true/false to enable</para>
        /// <para>or disable the ban.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:BAN:USER:{userId} [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>banId: Identifier of the ban record to update.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // UpdateBan — Enables or disables a ban for a user
        // PATCH /iam/v3/admin/namespaces/{namespace}/users/{userId}/bans/{banId}
        public async Task<IamModels.ModelUserBanResponse> UpdateBanAsync(
            AdminUsersUpdateBanRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/{userId}/bans/{banId}")
                .WithPathParam("banId", req.BanId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelUserBanResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Sends a verification code to a user</summary>
        /// <remarks>
        /// <para>Sends a verification code to the user's email address.</para>
        /// <para>Available contexts:</para>
        /// <para>- **UserAccountRegistration**: Verifies the email address during account registration. Returns 409 if the email address is already verified. This is the default context when the Context field is empty.</para>
        /// <para>- **UpdateEmailAddress**: Verifies the user before updating their email address (without checking if already verified).</para>
        /// <para>- **upgradeHeadlessAccount**: Automatically verifies the email address when upgrading a headless account. Returns 409 if the email address is already in use by another user.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId} [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // SendVerificationCode — Sends a verification code to a user
        // POST /iam/v3/admin/namespaces/{namespace}/users/{userId}/code/request
        public async Task SendVerificationCodeAsync(
            AdminUsersSendVerificationCodeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/{userId}/code/request")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Verifies or consumes a verification code for a user</summary>
        /// <remarks>
        /// <para>Verifies and consumes a verification code to confirm the user's contact address. When validateOnly is true, verifies the code without consuming it.</para>
        /// <para>Available contact types: email, phone.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId} [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // ValidateCode — Verifies or consumes a verification code for a user
        // POST /iam/v3/admin/namespaces/{namespace}/users/{userId}/code/verify
        public async Task ValidateCodeAsync(
            AdminUsersValidateCodeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/{userId}/code/verify")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves active verification codes for a user</summary>
        /// <remarks>
        /// <para>**[WARNING] For testing purposes only.**</para>
        /// <para>Retrieves active verification codes for the user. The service generates codes in the following scenarios:</para>
        /// <para>- After account registration</para>
        /// <para>- After reset password request</para>
        /// <para>- After headless account upgrade</para>
        /// <para>- After email address update request</para>
        /// <para>Only valid for publisher and studio namespaces.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:CODE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // ListVerificationCodes — Retrieves active verification codes for a user
        // GET /iam/v3/admin/namespaces/{namespace}/users/{userId}/codes
        public async Task<IamModels.ModelVerificationCodeResponse> ListVerificationCodesAsync(
            AdminUsersListVerificationCodesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/{userId}/codes")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelVerificationCodeResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves deletion status for a user</summary>
        /// <remarks>
        /// <para>Returns the account deletion status for the specified user.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:DELETIONSTATUS:USER:{userId} [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GetDeletionStatus — Retrieves deletion status for a user
        // GET /iam/v3/admin/namespaces/{namespace}/users/{userId}/deletion/status
        public async Task<IamModels.ModelUserDeletionStatusResponse> GetDeletionStatusAsync(
            AdminUsersGetDeletionStatusRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/{userId}/deletion/status")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelUserDeletionStatusResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates deletion status for a user</summary>
        /// <remarks>
        /// <para>Updates the account deletion status for the specified user.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:DELETIONSTATUS:USER:{userId} [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // UpdateDeletionStatus — Updates deletion status for a user
        // PATCH /iam/v3/admin/namespaces/{namespace}/users/{userId}/deletion/status
        public async Task UpdateDeletionStatusAsync(
            AdminUsersUpdateDeletionStatusRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/{userId}/deletion/status")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves distinct platform accounts linked to a user</summary>
        /// <remarks>
        /// <para>Retrieves all platform accounts linked to the user. The service groups results by platform with deduplication. When more than one account exists on the same platform, the service returns the oldest linked account.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId} [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // ListDistinctActivePlatformAccounts — Retrieves distinct platform accounts linked to a user
        // GET /iam/v3/admin/namespaces/{namespace}/users/{userId}/distinctPlatforms
        public async Task<IamModels.AccountcommonDistinctPlatformResponse> ListDistinctActivePlatformAccountsAsync(
            AdminUsersListDistinctActivePlatformAccountsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/{userId}/distinctPlatforms")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.AccountcommonDistinctPlatformResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Verifies or consumes a verification code</summary>
        /// <remarks>
        /// <para>When validateOnly is false, upgrades the headless account by linking it with the email address and password. After upgrading, the user can sign in using their email address and password. This operation also verifies the email address in the same call. Optionally updates user data fields after account upgrade.</para>
        /// <para>Supported user data fields:</para>
        /// <para>- displayName</para>
        /// <para>- dateOfBirth: format YYYY-MM-DD, e.g. 2019-04-29</para>
        /// <para>- country: format ISO 3166-1 alpha-2, e.g. US</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId} [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // UpgradeAndValidate — Verifies or consumes a verification code
        // POST /iam/v3/admin/namespaces/{namespace}/users/{userId}/headless/code/verify
        public async Task<IamModels.ModelUserResponse> UpgradeAndValidateAsync(
            AdminUsersUpgradeAndValidateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/{userId}/headless/code/verify")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelUserResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a user's information</summary>
        /// <remarks>
        /// <para>[WARNING] Deletes user data directly from the database, bypassing the GDPR deletion flow.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:INFORMATION:USER:{userId} [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a user's information
        // DELETE /iam/v3/admin/namespaces/{namespace}/users/{userId}/information
        public async Task DeleteAsync(
            AdminUsersDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/{userId}/information")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves login history for a user</summary>
        /// <remarks>
        /// <para>Retrieves login history for the user. Returns the first page when called without a cursor.</para>
        /// <para>- Limit: 1-100.</para>
        /// <para>- Use the after parameter with a Unix timestamp for forward pagination.</para>
        /// <para>- Use the before parameter with a Unix timestamp for backward pagination.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:HISTORY:LOGIN:USER:{userId} [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>after: Cursor for forward pagination</description></item>
        /// <item><description>before: Cursor for backward pagination</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// </list>
        /// </remarks>
        // GetLoginHistory — Retrieves login history for a user
        // GET /iam/v3/admin/namespaces/{namespace}/users/{userId}/logins/histories
        public async Task<IamModels.ModelLoginHistoriesResponse> GetLoginHistoryAsync(
            AdminUsersGetLoginHistoryRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/{userId}/logins/histories")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("after", req.After?.ToString())
                .WithQueryParamOptional("before", req.Before?.ToString())
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelLoginHistoriesResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a user's password</summary>
        /// <remarks>
        /// <para>Update User Password</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:PASSWORD:USER:{userId} [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // UpdatePassword — Updates a user's password
        // PUT /iam/v3/admin/namespaces/{namespace}/users/{userId}/password
        public async Task UpdatePasswordAsync(
            AdminUsersUpdatePasswordRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/{userId}/password")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Replaces a user's permissions</summary>
        /// <remarks>
        /// <para>Replaces the user's existing permissions with those specified.</para>
        /// <para>Schedule contains a cron string or date range (both are UTC, also in cron syntax) to indicate when a permission and action are in effect.</para>
        /// <para>Both schedule types accept quartz-compatible cron syntax, e.g. * * * * * * *.</para>
        /// <para>In a ranged schedule, the first element is the start date and the second is the end date.</para>
        /// <para>When a schedule is defined, the scheduled action must be valid, between 1 and 15, inclusive.</para>
        /// <para>Syntax reference</para>
        /// <para>Fields:</para>
        /// <para>1. Seconds: 0-59 * / , -</para>
        /// <para>2. Minutes: 0-59 * / , -</para>
        /// <para>3. Hours: 0-23 * / , -</para>
        /// <para>4. Day of month: 1-31 * / , - L W</para>
        /// <para>5. Month: 1-12 JAN-DEC * / , -</para>
        /// <para>6. Day of week: 0-6 SUN-SAT * / , - L #</para>
        /// <para>7. Year: 1970-2099 * / , -</para>
        /// <para>Special characters:</para>
        /// <para>1. *: all values in the fields, e.g. * in seconds fields indicates every second</para>
        /// <para>2. /: increments of ranges, e.g. 3-59/15 in the minute field indicate the third minute of the hour and every 15 minutes thereafter</para>
        /// <para>3. ,: separate items of a list, e.g. MON,WED,FRI in day of week</para>
        /// <para>4. -: range, e.g. 2010-2018 indicates every year between 2010 and 2018, inclusive</para>
        /// <para>5. L: last, e.g. When used in the day-of-week field, it allows you to specify constructs such as "the last Friday" (5L) of a given month. In the day-of-month field, it specifies the last day of the month.</para>
        /// <para>6. W: business day, e.g. if you were to specify 15W as the value for the day-of-month field, the meaning is: "the nearest business day to the 15th of the month."</para>
        /// <para>7. #: requires a number between one and five. It allows you to specify constructs such as "the second Friday" of a given month.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:PERMISSION:USER:{userId} [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // SetPermissions — Replaces a user's permissions
        // PUT /iam/v3/admin/namespaces/{namespace}/users/{userId}/permissions
        public async Task SetPermissionsAsync(
            AdminUsersSetPermissionsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/{userId}/permissions")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Adds permissions to the user</summary>
        /// <remarks>
        /// <para>Adds the specified permissions to the user's existing permissions.</para>
        /// <para>Schedule contains a cron string or date range (both are UTC, also in cron syntax) to indicate when a permission and action are in effect.</para>
        /// <para>Both schedule types accept quartz-compatible cron syntax, e.g. * * * * * * *.</para>
        /// <para>In a ranged schedule, the first element is the start date and the second is the end date.</para>
        /// <para>When a schedule is defined, the scheduled action must be valid, between 1 and 15, inclusive.</para>
        /// <para>Syntax reference</para>
        /// <para>Fields:</para>
        /// <para>1. Seconds: 0-59 * / , -</para>
        /// <para>1. Minutes: 0-59 * / , -</para>
        /// <para>1. Hours: 0-23 * / , -</para>
        /// <para>1. Day of month: 1-31 * / , - L W</para>
        /// <para>1. Month: 1-12 JAN-DEC * / , -</para>
        /// <para>1. Day of week: 0-6 SUN-SAT * / , - L #</para>
        /// <para>1. Year: 1970-2099 * / , -</para>
        /// <para>Special characters:</para>
        /// <para>1. *: all values in the fields, e.g. * in seconds fields indicates every second</para>
        /// <para>1. /: increments of ranges, e.g. 3-59/15 in the minute field indicate the third minute of the hour and every 15 minutes thereafter</para>
        /// <para>1. ,: separate items of a list, e.g. MON,WED,FRI in day of week</para>
        /// <para>1. -: range, e.g. 2010-2018 indicates every year between 2010 and 2018, inclusive</para>
        /// <para>1. L: last, e.g. When used in the day-of-week field, it allows you to specify constructs such as "the last Friday" (5L) of a given month. In the day-of-month field, it specifies the last day of the month.</para>
        /// <para>1. W: business day, e.g. if you were to specify 15W as the value for the day-of-month field, the meaning is: "the nearest business day to the 15th of the month."</para>
        /// <para>1. #: requires a number between one and five. It allows you to specify constructs such as "the second Friday" of a given month.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:PERMISSION:USER:{userId} [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // AddPermission — Adds permissions to the user
        // POST /iam/v3/admin/namespaces/{namespace}/users/{userId}/permissions
        public async Task AddPermissionAsync(
            AdminUsersAddPermissionRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/{userId}/permissions")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Deletes user permissions</summary>
        /// <remarks>
        /// <para>Delete User Permission</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:PERMISSION:USER:{userId} [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // BulkRemovePermissions — Deletes user permissions
        // DELETE /iam/v3/admin/namespaces/{namespace}/users/{userId}/permissions
        public async Task BulkRemovePermissionsAsync(
            AdminUsersBulkRemovePermissionsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/{userId}/permissions")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Deletes a permission from a user</summary>
        /// <remarks>
        /// <para>Delete User Permission</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:PERMISSION:USER:{userId} [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>action: Action (1..15)</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>resource: Resource Name</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // RemovePermission — Deletes a permission from a user
        // DELETE /iam/v3/admin/namespaces/{namespace}/users/{userId}/permissions/{resource}/{action}
        public async Task RemovePermissionAsync(
            AdminUsersRemovePermissionRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/{userId}/permissions/{resource}/{action}")
                .WithPathParam("action", req.Action.ToString())
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("resource", req.Resource)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Lists platform accounts linked to a user</summary>
        /// <remarks>
        /// <para>Lists platform accounts linked to the user account.</para>
        /// <para>**Supported Platforms:**</para>
        /// <para>- Steam group (steamnetwork):</para>
        /// <para>	- steam</para>
        /// <para>	- steamopenid</para>
        /// <para>- PSN group (psn):</para>
        /// <para>	- ps4web</para>
        /// <para>	- ps4</para>
        /// <para>	- ps5</para>
        /// <para>- XBOX group(xbox):</para>
        /// <para>	- live</para>
        /// <para>	- xblweb</para>
        /// <para>- Oculus group (oculusgroup):</para>
        /// <para>	- oculus</para>
        /// <para>	- oculusweb</para>
        /// <para>- Google group (google):</para>
        /// <para>	- google</para>
        /// <para>	- googleplaygames:</para>
        /// <para>- epicgames</para>
        /// <para>- facebook</para>
        /// <para>- twitch</para>
        /// <para>- discord</para>
        /// <para>- android</para>
        /// <para>- ios</para>
        /// <para>- apple</para>
        /// <para>- device</para>
        /// <para>- nintendo</para>
        /// <para>- awscognito</para>
        /// <para>- amazon</para>
        /// <para>- netflix</para>
        /// <para>- snapchat</para>
        /// <para>- _oidc platform id_</para>
        /// <para>Note:</para>
        /// <para>- Specify either the platform ID or platform group as the **platformId** parameter.</para>
        /// <para>- **Nintendo platform user ID**: Append the Environment ID to the NSA ID using a colon separator. Example: kmzwa8awaa:dd1</para>
        /// <para>## Justice Platform Account</para>
        /// <para>The permission 'ADMIN:NAMESPACE:{namespace}:JUSTICE:USER:{userId}' [READ] is required to read the linked UserID.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId} [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>after: Cursor for forward pagination</description></item>
        /// <item><description>before: Cursor for backward pagination</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// <item><description>targetNamespace: Target Namespace, query platform account on specific namespace</description></item>
        /// </list>
        /// </remarks>
        // ListPlatformAccounts — Lists platform accounts linked to a user
        // GET /iam/v3/admin/namespaces/{namespace}/users/{userId}/platforms
        public async Task<IamModels.AccountcommonUserLinkedPlatformsResponse> ListPlatformAccountsAsync(
            AdminUsersListPlatformAccountsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/{userId}/platforms")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("after", req.After)
                .WithQueryParamOptional("before", req.Before)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("platformId", req.PlatformId)
                .WithQueryParamOptional("targetNamespace", req.TargetNamespace)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.AccountcommonUserLinkedPlatformsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists distinct third-party platforms linked to a user</summary>
        /// <remarks>
        /// <para>Retrieves distinct third-party platform accounts linked to the user, grouped by platform. For duplicate platforms, the service returns the oldest linked account.</para>
        /// <para>------</para>
        /// <para>Supported status:</para>
        /// <para>- LINKED</para>
        /// <para>- RESTRICTIVELY_UNLINKED</para>
        /// <para>- UNLINKED</para>
        /// <para>- ALL</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId} [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>status: Link status to filter results by. Valid values: LINKED, RESTRICTIVELY_UNLINKED, UNLINKED, ALL.</description></item>
        /// </list>
        /// </remarks>
        // ListDistinctPlatformAccounts — Lists distinct third-party platforms linked to a user
        // GET /iam/v3/admin/namespaces/{namespace}/users/{userId}/platforms/distinct
        public async Task<IamModels.AccountcommonDistinctPlatformResponse> ListDistinctPlatformAccountsAsync(
            AdminUsersListDistinctPlatformAccountsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/{userId}/platforms/distinct")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("status", req.Status)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.AccountcommonDistinctPlatformResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists Justice platform accounts for a user</summary>
        /// <remarks>
        /// <para>Lists Justice platform accounts associated with the given publisher namespace and publisher user ID.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId} [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // ListAccelbyteAccounts — Lists Justice platform accounts for a user
        // GET /iam/v3/admin/namespaces/{namespace}/users/{userId}/platforms/justice
        public async Task<List<IamModels.ModelGetUserMappingV1>> ListAccelbyteAccountsAsync(
            AdminUsersListAccelbyteAccountsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/{userId}/platforms/justice")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<IamModels.ModelGetUserMappingV1>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves the namespace user ID mapping for a user</summary>
        /// <remarks>
        /// <para>Retrieves the user ID mapping between publisher and game namespaces.</para>
        /// <para>If targetNamespace is a publisher namespace, returns the publisher user ID and namespace.</para>
        /// <para>If targetNamespace is a game namespace, returns the game user ID and namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:JUSTICE:USER:{userId} [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>targetNamespace: Namespace to retrieve the corresponding user ID for.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>createIfNotFound: Create target namespace account if not found</description></item>
        /// </list>
        /// </remarks>
        // GetMapping — Retrieves the namespace user ID mapping for a user
        // GET /iam/v3/admin/namespaces/{namespace}/users/{userId}/platforms/justice/{targetNamespace}
        public async Task<IamModels.ModelGetUserMapping> GetMappingAsync(
            AdminUsersGetMappingRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/{userId}/platforms/justice/{targetNamespace}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("targetNamespace", req.TargetNamespace)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("createIfNotFound", req.CreateIfNotFound?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelGetUserMapping>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a Justice user from a publisher user</summary>
        /// <remarks>
        /// <para>Create Justice User from Publisher User information. It will check first if Justice User on target namespace already exist.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId} [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>targetNamespace: Namespace in which to create the Justice user.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // CreateFromPublisher — Creates a Justice user from a publisher user
        // POST /iam/v3/admin/namespaces/{namespace}/users/{userId}/platforms/justice/{targetNamespace}
        public async Task<IamModels.ModelCreateJusticeUserResponse> CreateFromPublisherAsync(
            AdminUsersCreateFromPublisherRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/{userId}/platforms/justice/{targetNamespace}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("targetNamespace", req.TargetNamespace)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelCreateJusticeUserResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Links a platform account to a user</summary>
        /// <remarks>
        /// <para>Force-links a third-party platform account to a user, bypassing default conflict restrictions.</para>
        /// <para>By default, the service disallows the following cases:</para>
        /// <para>- The platform account already links to another user account.</para>
        /// <para>- The target account previously linked a different account on this platform.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId} [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>skipConflict: Whether to unlink the platform account from its current account and force-link it to this user. Defaults to true.</description></item>
        /// </list>
        /// </remarks>
        // LinkPlatformAccountForced — Links a platform account to a user
        // POST /iam/v3/admin/namespaces/{namespace}/users/{userId}/platforms/link
        public async Task LinkPlatformAccountForcedAsync(
            AdminUsersLinkPlatformAccountForcedRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/{userId}/platforms/link")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("skipConflict", req.SkipConflict?.ToString().ToLower())
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Lists platform link history for a user</summary>
        /// <remarks>
        /// <para>Retrieves the platform link history for a user.</para>
        /// <para>**Supported Platforms:**</para>
        /// <para>- Steam group (steamnetwork):</para>
        /// <para>- steam</para>
        /// <para>- steamopenid</para>
        /// <para>- PSN group (psn):</para>
        /// <para>- ps4web</para>
        /// <para>- ps4</para>
        /// <para>- ps5</para>
        /// <para>- XBOX group(xbox):</para>
        /// <para>- live</para>
        /// <para>- xblweb</para>
        /// <para>- Oculus group (oculusgroup):</para>
        /// <para>- oculus</para>
        /// <para>- oculusweb</para>
        /// <para>- Google group (google):</para>
        /// <para>- google</para>
        /// <para>- googleplaygames:</para>
        /// <para>- epicgames</para>
        /// <para>- facebook</para>
        /// <para>- twitch</para>
        /// <para>- discord</para>
        /// <para>- android</para>
        /// <para>- ios</para>
        /// <para>- apple</para>
        /// <para>- device</para>
        /// <para>- nintendo</para>
        /// <para>- awscognito</para>
        /// <para>- amazon</para>
        /// <para>- netflix</para>
        /// <para>- snapchat</para>
        /// <para>- _oidc platform id_</para>
        /// <para>Note:</para>
        /// <para>- Specify either the platform ID or platform group as the **platformId** parameter.</para>
        /// <para>- **Nintendo platform user ID**: Append the Environment ID to the NSA ID using a colon separator. Example: kmzwa8awaa:dd1</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId} [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// </list>
        /// </remarks>
        // GetPlatformLinkingHistory — Lists platform link history for a user
        // GET /iam/v3/admin/namespaces/{namespace}/users/{userId}/platforms/link/histories
        public async Task<IamModels.ModelUserPlatformLinkHistories> GetPlatformLinkingHistoryAsync(
            AdminUsersGetPlatformLinkingHistoryRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/{userId}/platforms/link/histories")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParam("platformId", req.PlatformId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelUserPlatformLinkHistories>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Unlinks a user's account from a platform across all namespaces</summary>
        /// <remarks>
        /// <para>Unlinks the user's account from a third-party platform across all namespaces.</para>
        /// <para>Several platforms are grouped under account groups; specify either the platform ID or platform group as the `platformId` path parameter.</para>
        /// <para>Example: to unlink a steam account, use steamnetwork, steam, or steamopenid as the `platformId`.</para>
        /// <para>**Supported Platforms:**</para>
        /// <para>- Steam group (steamnetwork):</para>
        /// <para>- steam</para>
        /// <para>- steamopenid</para>
        /// <para>- PSN group (psn):</para>
        /// <para>- ps4web</para>
        /// <para>- ps4</para>
        /// <para>- ps5</para>
        /// <para>- XBOX group(xbox):</para>
        /// <para>- live</para>
        /// <para>- xblweb</para>
        /// <para>- Oculus group (oculusgroup):</para>
        /// <para>- oculus</para>
        /// <para>- oculusweb</para>
        /// <para>- Google group (google):</para>
        /// <para>- google</para>
        /// <para>- googleplaygames:</para>
        /// <para>- epicgames</para>
        /// <para>- facebook</para>
        /// <para>- twitch</para>
        /// <para>- discord</para>
        /// <para>- android</para>
        /// <para>- ios</para>
        /// <para>- apple</para>
        /// <para>- device</para>
        /// <para>- nintendo</para>
        /// <para>- awscognito</para>
        /// <para>- amazon</para>
        /// <para>- netflix</para>
        /// <para>- snapchat</para>
        /// <para>- _oidc platform id_</para>
        /// <para>Note:</para>
        /// <para>- Specify either the platform ID or platform group as the **platformId** parameter.</para>
        /// <para>- **Nintendo platform user ID**: Append the Environment ID to the NSA ID using a colon separator. Example: kmzwa8awaa:dd1</para>
        /// <para>Unlinking a platform account associated with a group also unlinks all other platform accounts in that group.</para>
        /// <para>Example: unlinking from ps4 also unlinks ps5 and ps4web.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId} [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // UnlinkPlatformAll — Unlinks a user's account from a platform across all namespaces
        // DELETE /iam/v3/admin/namespaces/{namespace}/users/{userId}/platforms/{platformId}/all
        public async Task UnlinkPlatformAllAsync(
            AdminUsersUnlinkPlatformAllRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/{userId}/platforms/{platformId}/all")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("platformId", req.PlatformId)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Links a user's account to a platform</summary>
        /// <remarks>
        /// <para>**Prerequisite:** Platform client configuration must be set up for the specified `platformId`. Specify the Namespace service URL.</para>
        /// <para>## Supported platforms:</para>
        /// <para>- **steam**: The ticket's value is the authentication code returned by Steam.</para>
        /// <para>- **steamopenid**: Steam's user authentication method using OpenID 2.0. The ticket's value is the URL generated by Steam on web authentication.</para>
        /// <para>- **facebook**: The ticket's value is the authorization code returned by Facebook OAuth.</para>
        /// <para>- **google**: The ticket's value is the authorization code returned by Google OAuth.</para>
        /// <para>- **googleplaygames**: The ticket's value is the authorization code returned by Google play games OAuth.</para>
        /// <para>- **oculus**: The ticket's value is a string composed of Oculus's user ID and the nonce separated by a colon (:).</para>
        /// <para>- **twitch**: The ticket's value is the authorization code returned by Twitch OAuth.</para>
        /// <para>- **android**: The ticket's value is the Android device ID.</para>
        /// <para>- **ios**: The ticket's value is the iOS device ID.</para>
        /// <para>- **apple**: The ticket's value is the authorization code returned by Apple OAuth.</para>
        /// <para>- **device**: Every device that doesn't run Android and iOS is categorized as a device platform. The ticket's value is the device's ID.</para>
        /// <para>- **discord**: The ticket's value is the authorization code returned by Discord OAuth.</para>
        /// <para>- **awscognito**: The ticket's value is the AWS Cognito access token (JWT).</para>
        /// <para>- **epicgames**: The ticket's value is an access token obtained from Epicgames EOS Account Service.</para>
        /// <para>- **nintendo**: The ticket's value is the authorization code (id_token) returned by Nintendo OAuth.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId} [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>appId: The application ID on the third-party platform that issued the ticket. Accepted only by platforms that authenticate their ticket against an application ID, which today means `steam` alone. Optional while the namespace is configured with a single App ID; mandatory once EnableMultipleAppIds is turned on for that platform's credential, where it must be one of the configured AppIds.</description></item>
        /// <item><description>ticket: Ticket from platform</description></item>
        /// </list>
        /// </remarks>
        // LinkPlatformAccount — Links a user's account to a platform
        // POST /iam/v3/admin/namespaces/{namespace}/users/{userId}/platforms/{platformId}/link
        public async Task LinkPlatformAccountAsync(
            AdminUsersLinkPlatformAccountRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/{userId}/platforms/{platformId}/link")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("platformId", req.PlatformId)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithFormParamOptional("appId", req.AppId)
                .WithFormParam("ticket", req.Ticket)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Removes a user's platform linking restriction</summary>
        /// <remarks>
        /// <para>Removes the linking restriction for the user on the specified platform.</para>
        /// <para>**Supported Platforms:**</para>
        /// <para>- Steam group (steamnetwork):</para>
        /// <para>- steam</para>
        /// <para>- steamopenid</para>
        /// <para>- PSN group (psn):</para>
        /// <para>- ps4web</para>
        /// <para>- ps4</para>
        /// <para>- ps5</para>
        /// <para>- XBOX group(xbox):</para>
        /// <para>- live</para>
        /// <para>- xblweb</para>
        /// <para>- Oculus group (oculusgroup):</para>
        /// <para>- oculus</para>
        /// <para>- oculusweb</para>
        /// <para>- Google group (google):</para>
        /// <para>- google</para>
        /// <para>- googleplaygames:</para>
        /// <para>- epicgames</para>
        /// <para>- facebook</para>
        /// <para>- twitch</para>
        /// <para>- discord</para>
        /// <para>- android</para>
        /// <para>- ios</para>
        /// <para>- apple</para>
        /// <para>- device</para>
        /// <para>- nintendo</para>
        /// <para>- awscognito</para>
        /// <para>- amazon</para>
        /// <para>- netflix</para>
        /// <para>- snapchat</para>
        /// <para>- _oidc platform id_</para>
        /// <para>Note:</para>
        /// <para>- Specify either the platform ID or platform group as the **platformId** parameter.</para>
        /// <para>- **Nintendo platform user ID**: Append the Environment ID to the NSA ID using a colon separator. Example: kmzwa8awaa:dd1</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId} [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // DeletePlatformLinkingRestriction — Removes a user's platform linking restriction
        // DELETE /iam/v3/admin/namespaces/{namespace}/users/{userId}/platforms/{platformId}/link/restrictions
        public async Task DeletePlatformLinkingRestrictionAsync(
            AdminUsersDeletePlatformLinkingRestrictionRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/{userId}/platforms/{platformId}/link/restrictions")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("platformId", req.PlatformId)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Checks the link status of a third-party platform token</summary>
        /// <remarks>
        /// <para>Checks whether the third-party user represented by the platform token is linked to the corresponding user ID.</para>
        /// <para>## Supported platforms:</para>
        /// <para>- **steam**: The platform_token's value is the authentication code returned by Steam.</para>
        /// <para>- **steamopenid**: Steam's user authentication method using OpenID 2.0. The platform_token's value is the URL generated by Steam on web authentication.</para>
        /// <para>- **facebook**: The platform_token's value is the authorization code returned by Facebook OAuth.</para>
        /// <para>- **google**: The platform_token's value is the authorization code returned by Google OAuth.</para>
        /// <para>- **googleplaygames**: The platform_token's value is the authorization code returned by Google play games OAuth.</para>
        /// <para>- **oculus**: The platform_token's value is a string composed of Oculus's user ID and the nonce separated by a colon (:).</para>
        /// <para>- **twitch**: The platform_token's value is the authorization code returned by Twitch OAuth.</para>
        /// <para>- **discord**: The platform_token's value is the authorization code returned by Discord OAuth.</para>
        /// <para>- **android**: The device_id is the Android device ID.</para>
        /// <para>- **ios**: The device_id is the iOS device ID.</para>
        /// <para>- **apple**: The platform_token's value is the authorization code returned by Apple OAuth.</para>
        /// <para>- **device**: Every device that doesn't run Android and iOS is categorized as a device. The device_id is the device's ID.</para>
        /// <para>- **justice**: The platform_token's value is the designated user's access token.</para>
        /// <para>- **epicgames**: The platform_token's value is an access token obtained from Epicgames EOS Account Service.</para>
        /// <para>- **ps4**: The platform_token's value is the authorization code returned by Sony OAuth.</para>
        /// <para>- **ps5**: The platform_token's value is the authorization code returned by Sony OAuth.</para>
        /// <para>- **nintendo**: The platform_token's value is the authorization code (id_token) returned by Nintendo OAuth.</para>
        /// <para>- **awscognito**: The platform_token's value is the AWS Cognito access token or ID token (JWT).</para>
        /// <para>- **live**: The platform_token's value is the Xbox XSTS token.</para>
        /// <para>- **xblweb**: The platform_token's value is the code returned by Xbox after login.</para>
        /// <para>- **netflix**: The platform_token's value is the GAT (Gamer Access Token) returned by Netflix.</para>
        /// <para>- **snapchat**: The platform_token's value is the authorization code returned by Snapchat OAuth.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId} [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>appId: The application ID on the third-party platform that issued the ticket. Accepted only by platforms that authenticate their ticket against an application ID, which today means `steam` alone. Optional while the namespace is configured with a single App ID; mandatory once EnableMultipleAppIds is turned on for that platform's credential, where it must be one of the configured AppIds.</description></item>
        /// <item><description>platformToken: Authentication token from the third-party platform.</description></item>
        /// </list>
        /// </remarks>
        // GetPlatformLinkStatus — Checks the link status of a third-party platform token
        // POST /iam/v3/admin/namespaces/{namespace}/users/{userId}/platforms/{platformId}/linkStatus
        public async Task<IamModels.ModelTokenThirdPartyLinkStatusResponse> GetPlatformLinkStatusAsync(
            AdminUsersGetPlatformLinkStatusRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/{userId}/platforms/{platformId}/linkStatus")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("platformId", req.PlatformId)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithFormParamOptional("appId", req.AppId)
                .WithFormParam("platformToken", req.PlatformToken)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelTokenThirdPartyLinkStatusResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves platform account metadata for a user</summary>
        /// <remarks>
        /// <para>Retrieves platform account metadata for a user.</para>
        /// <para>**Supported Platforms:**</para>
        /// <para>- Steam group (steamnetwork):</para>
        /// <para>	- steam</para>
        /// <para>	- steamopenid</para>
        /// <para>- PSN group (psn):</para>
        /// <para>	- ps4web</para>
        /// <para>	- ps4</para>
        /// <para>	- ps5</para>
        /// <para>- XBOX group(xbox):</para>
        /// <para>	- live</para>
        /// <para>	- xblweb</para>
        /// <para>- Oculus group (oculusgroup):</para>
        /// <para>	- oculus</para>
        /// <para>	- oculusweb</para>
        /// <para>- Google group (google):</para>
        /// <para>	- google</para>
        /// <para>	- googleplaygames:</para>
        /// <para>- epicgames</para>
        /// <para>- facebook</para>
        /// <para>- twitch</para>
        /// <para>- discord</para>
        /// <para>- android</para>
        /// <para>- ios</para>
        /// <para>- apple</para>
        /// <para>- device</para>
        /// <para>- nintendo</para>
        /// <para>- awscognito</para>
        /// <para>- amazon</para>
        /// <para>- netflix</para>
        /// <para>- snapchat</para>
        /// <para>- _oidc platform id_</para>
        /// <para>Note:</para>
        /// <para>- Specify either the platform ID or platform group as the **platformId** parameter.</para>
        /// <para>- **Nintendo platform user ID**: Append the Environment ID to the NSA ID using a colon separator. Example: kmzwa8awaa:dd1</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId} [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>crossNamespace: Whether to search across all namespaces. When true, searches all namespaces and returns the first match. Defaults to false.</description></item>
        /// </list>
        /// </remarks>
        // GetPlatformAccountMetadata — Retrieves platform account metadata for a user
        // GET /iam/v3/admin/namespaces/{namespace}/users/{userId}/platforms/{platformId}/metadata
        public async Task<IamModels.ModelUserPlatformMetadata> GetPlatformAccountMetadataAsync(
            AdminUsersGetPlatformAccountMetadataRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/{userId}/platforms/{platformId}/metadata")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("platformId", req.PlatformId)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("crossNamespace", req.CrossNamespace?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelUserPlatformMetadata>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Replaces the roles assigned to a user</summary>
        /// <remarks>
        /// <para>Replaces the user's roles with those specified.</para>
        /// <para>An admin user can only assign a role with a namespace if they have the same permission required by the AdminAddUserRoleV4 operation.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ROLE:USER:{userId} [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use SetRolesAsync() instead. This is API v3, an older version kept for compatibility.")]
        // SetRolesV3 — Replaces the roles assigned to a user
        // PATCH /iam/v3/admin/namespaces/{namespace}/users/{userId}/roles
        public async Task SetRolesV3Async(
            AdminUsersSetRolesV3Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/{userId}/roles")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves the state of a user account</summary>
        /// <remarks>
        /// <para>Admin Get User State By User Id</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId} [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GetState — Retrieves the state of a user account
        // GET /iam/v3/admin/namespaces/{namespace}/users/{userId}/state
        public async Task<IamModels.ModelUserStateResponse> GetStateAsync(
            AdminUsersGetStateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/{userId}/state")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelUserStateResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Enables or disables a user account</summary>
        /// <remarks>
        /// <para>Enables or disables a user account. Set enabled to true to enable the account or false to disable it.</para>
        /// <para>When disabling for **Account Disable** purpose, provide a reason:</para>
        /// <para>- **AdminDeactivateAccount**: when the disable request comes from an admin</para>
        /// <para>The service ignores the reason field when enabling an account.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USERSTATUS:USER:{userId} [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // UpdateStatus — Enables or disables a user account
        // PATCH /iam/v3/admin/namespaces/{namespace}/users/{userId}/status
        public async Task UpdateStatusAsync(
            AdminUsersUpdateStatusRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/{userId}/status")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Updates a user's identity without email notification</summary>
        /// <remarks>
        /// <para>Updates a user's identity (email or password) using a Client Token only, when email notifications are off.</para>
        /// <para>The service marks the user's email as verified.</para>
        /// <para>Note:</para>
        /// <para>- emailAddress and password fields are both optional.</para>
        /// <para>- At least one field is required.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:IDENTITY [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // UpdateTrustedIdentity — Updates a user's identity without email notification
        // PATCH /iam/v3/admin/namespaces/{namespace}/users/{userId}/trustly/identity
        public async Task UpdateTrustedIdentityAsync(
            AdminUsersUpdateTrustedIdentityRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/{userId}/trustly/identity")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Verifies a user account</summary>
        /// <remarks>
        /// <para>Force-verifies a user account without a verification code.</para>
        /// <para>Note:</para>
        /// <para>- namespace: only accepts publisher/studio namespace.</para>
        /// <para>- userId: only accepts publisher/studio user IDs.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId} [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // ForceVerify — Verifies a user account
        // PUT /iam/v3/admin/namespaces/{namespace}/users/{userId}/verify
        public async Task ForceVerifyAsync(
            AdminUsersForceVerifyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/users/{userId}/verify")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves the current user account</summary>
        /// <remarks>
        /// <para>Get my user data</para>
        /// </remarks>
        // GetMy — Retrieves the current user account
        // GET /iam/v3/admin/users/me
        public async Task<IamModels.ModelUserResponse> GetMyAsync(
            AdminUsersGetMyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/users/me")
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelUserResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists invitation histories for studio namespaces</summary>
        /// <remarks>
        /// <para>Lists all invitation histories for new studio namespaces in multi-tenant mode. Returns an error when multi-tenant mode is not enabled.</para>
        /// <para>Accepted query parameters: namespace, offset, limit.</para>
        /// <para>Required permission: ADMIN:USER:INVITE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // ListInvitationHistories — Lists invitation histories for studio namespaces
        // GET /iam/v4/admin/invitationHistories
        public async Task<IamModels.ModelListInvitationHistoriesV4Response> ListInvitationHistoriesAsync(
            AdminUsersListInvitationHistoriesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v4/admin/invitationHistories")
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("namespace", req.Namespace)
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelListInvitationHistoriesV4Response>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves invitation history for a specific namespace</summary>
        /// <remarks>
        /// <para>Returns invitation history for a specific new studio namespace in multi-tenant mode. Returns an error when multi-tenant mode is not enabled.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:INVITE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetInvitationHistory — Retrieves invitation history for a specific namespace
        // GET /iam/v4/admin/namespaces/{namespace}/invitationHistories
        public async Task<IamModels.ModelInvitationHistoryResponse> GetInvitationHistoryAsync(
            AdminUsersGetInvitationHistoryRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v4/admin/namespaces/{namespace}/invitationHistories")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelInvitationHistoryResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves user invitation history for a specific namespace</summary>
        /// <remarks>
        /// <para>Returns the list of users' invitation history for a specific new studio namespace in multi-tenant mode. Returns an error when multi-tenant mode is not enabled.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:INVITE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // GetUserInvitationHistory — Retrieves user invitation history for a specific namespace
        // GET /iam/v4/admin/namespaces/{namespace}/invitationHistories/users
        public async Task<IamModels.ModelNamespaceInvitationHistoryUserV4Response> GetUserInvitationHistoryAsync(
            AdminUsersGetUserInvitationHistoryRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v4/admin/namespaces/{namespace}/invitationHistories/users")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelNamespaceInvitationHistoryUserV4Response>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates test users without sending verification emails</summary>
        /// <remarks>
        /// <para>Creates test users without sending verification code emails.</para>
        /// <para>**Request Body Notes:**</para>
        /// <para>- **count**: Number of test users to create. Up to 100.</para>
        /// <para>- **userInfo** (optional):</para>
        /// <para>	- country: ISO3166-1 alpha-2 two letter, e.g. US</para>
        /// <para>- **`acceptedPolicies`** (optional): List of accepted agreements for the created users.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // CreateTest — Creates test users without sending verification emails
        // POST /iam/v4/admin/namespaces/{namespace}/test_users
        public async Task<IamModels.AccountCreateTestUsersResponse> CreateTestAsync(
            AdminUsersCreateTestRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/admin/namespaces/{namespace}/test_users")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.AccountCreateTestUsersResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a new user account</summary>
        /// <remarks>
        /// <para>Creates a new user with a unique email address and username.</para>
        /// <para>**Required attributes:**</para>
        /// <para>- authType: possible value is EMAILPASSWD</para>
        /// <para>- emailAddress: Refer to /v3/public/inputValidations for format rules.</para>
        /// <para>- username: Refer to /v3/public/inputValidations for format rules.</para>
        /// <para>- password: Refer to /v3/public/inputValidations for format rules.</para>
        /// <para>- country: ISO3166-1 alpha-2 two letter, e.g. US.</para>
        /// <para>- dateOfBirth: YYYY-MM-DD, e.g. 1990-01-01. Valid values are between 1905-01-01 and the current date.</para>
        /// <para>- uniqueDisplayName: Required when uniqueDisplayNameEnabled/UNIQUE_DISPLAY_NAME_ENABLED is true. Refer to /v3/public/inputValidations for format rules.</para>
        /// <para>**Optional attributes:**</para>
        /// <para>- displayName: Refer to /v3/public/inputValidations for format rules.</para>
        /// <para>Supports accepting agreements for the created user; supply the accepted agreements in acceptedPolicies.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a new user account
        // POST /iam/v4/admin/namespaces/{namespace}/users
        public async Task<IamModels.AccountCreateUserResponse> CreateAsync(
            AdminUsersCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/admin/namespaces/{namespace}/users")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.AccountCreateUserResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates user account types in bulk.</summary>
        /// <remarks>
        /// <para>Changes the account type for the specified users.</para>
        /// <para>- set **testAccount** to `true` to mark users as test accounts</para>
        /// <para>- set **testAccount** to `false` to mark users as default accounts</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:TYPE:USER [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkUpdateAccountType — Updates user account types in bulk.
        // PATCH /iam/v4/admin/namespaces/{namespace}/users/bulk/accountType
        public async Task BulkUpdateAccountTypeAsync(
            AdminUsersBulkUpdateAccountTypeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/iam/v4/admin/namespaces/{namespace}/users/bulk/accountType")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Checks whether user IDs are valid</summary>
        /// <remarks>
        /// <para>Checks whether user IDs exist. Up to 50 user IDs per request.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkCheckValid — Checks whether user IDs are valid
        // POST /iam/v4/admin/namespaces/{namespace}/users/bulk/validate
        public async Task<IamModels.ModelListValidUserIDResponse> BulkCheckValidAsync(
            AdminUsersBulkCheckValidRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/admin/namespaces/{namespace}/users/bulk/validate")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelListValidUserIDResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a user's profile</summary>
        /// <remarks>
        /// <para>Updates a user profile based on the provided fields. A single request can update one or more fields.</para>
        /// <para>Supported fields: `country`, `displayName`, `languageTag`, `dateOfBirth`, `avatarUrl`, `userName`.</para>
        /// <para>Country uses ISO3166-1 alpha-2 two letter, e.g. US.</para>
        /// <para>Date of Birth format: YYYY-MM-DD, e.g. 2019-04-29.</para>
        /// <para>**Response logic when updating email address:**</para>
        /// <para>- When updating a verified email address, `newEmailAddress` receives the new email address.</para>
        /// <para>- When updating an unverified email address, `oldEmailAddress` and `emailAddress` hold the new email address.</para>
        /// <para>- When updating an email address that was previously verified and updated, `oldEmailAddress` and `emailAddress` show the previously verified address; `newEmailAddress` shows the newest address.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId} [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a user's profile
        // PUT /iam/v4/admin/namespaces/{namespace}/users/{userId}
        public async Task<IamModels.ModelUserResponse> UpdateAsync(
            AdminUsersUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/iam/v4/admin/namespaces/{namespace}/users/{userId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelUserResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a user's email address</summary>
        /// <remarks>
        /// <para>Updates a user's email address. Requires a valid admin token to verify the admin's identity before updating.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId} [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // UpdateEmail — Updates a user's email address
        // PUT /iam/v4/admin/namespaces/{namespace}/users/{userId}/email
        public async Task UpdateEmailAsync(
            AdminUsersUpdateEmailRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/iam/v4/admin/namespaces/{namespace}/users/{userId}/email")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves a user's 2FA status</summary>
        /// <remarks>
        /// <para>Returns the 2FA status for a user.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId} [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GetMfaStatus — Retrieves a user's 2FA status
        // GET /iam/v4/admin/namespaces/{namespace}/users/{userId}/mfa/status
        public async Task<IamModels.ModelUserMFAStatusResponse> GetMfaStatusAsync(
            AdminUsersGetMfaStatusRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v4/admin/namespaces/{namespace}/users/{userId}/mfa/status")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelUserMFAStatusResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists roles assigned to a user</summary>
        /// <remarks>
        /// <para>List roles assigned to a user</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ROLE:USER:* [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // ListRoles — Lists roles assigned to a user
        // GET /iam/v4/admin/namespaces/{namespace}/users/{userId}/roles
        public async Task<IamModels.ModelListUserRolesV4Response> ListRolesAsync(
            AdminUsersListRolesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v4/admin/namespaces/{namespace}/users/{userId}/roles")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelListUserRolesV4Response>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Replaces all roles assigned to a user</summary>
        /// <remarks>
        /// <para>Replaces the user's current role assignments with the provided list. An admin user can only assign roles with **assignedNamespaces** if they have the required permission for that role.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ROLE:USER:* [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // SetRoles — Replaces all roles assigned to a user
        // PUT /iam/v4/admin/namespaces/{namespace}/users/{userId}/roles
        public async Task<IamModels.ModelListUserRolesV4Response> SetRolesAsync(
            AdminUsersSetRolesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/iam/v4/admin/namespaces/{namespace}/users/{userId}/roles")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelListUserRolesV4Response>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Adds roles to a user's current role assignments.</summary>
        /// <remarks>
        /// <para>Appends the specified roles to the user's current role assignments. An admin user can only assign roles with **assignedNamespaces** if they have the required permission for that role.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ROLE:USER:* [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // AssignRole — Adds roles to a user's current role assignments.
        // POST /iam/v4/admin/namespaces/{namespace}/users/{userId}/roles
        public async Task<IamModels.ModelListUserRolesV4Response> AssignRoleAsync(
            AdminUsersAssignRoleRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/admin/namespaces/{namespace}/users/{userId}/roles")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelListUserRolesV4Response>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Removes roles from a user</summary>
        /// <remarks>
        /// <para>Remove a role from user's roles.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ROLE:USER:* [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // RevokeRole — Removes roles from a user
        // DELETE /iam/v4/admin/namespaces/{namespace}/users/{userId}/roles
        public async Task RevokeRoleAsync(
            AdminUsersRevokeRoleRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/iam/v4/admin/namespaces/{namespace}/users/{userId}/roles")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Invites a user and assigns a role</summary>
        /// <remarks>
        /// <para>Invites users to the namespace and assigns a role to them. The role must target a specific namespace. An admin can only assign roles with **`assignedNamespaces`** if they have the required permission.</para>
        /// <para>- **`emailAddresses`** (required): email addresses to invite</para>
        /// <para>- **`isAdmin`** (required): whether the invitee should have admin privileges</para>
        /// <para>- **`namespace`** (optional): target namespace; defaults to the publisher namespace</para>
        /// <para>- **`roleId`** (optional): role to assign; defaults to the User role</para>
        /// <para>- **`assignedNamespaces`** (optional): namespaces to assign the role to; only applies when a role is given</para>
        /// <para>Invited admins are also assigned the User role by default.</para>
        /// <para>Required permission: ADMIN:USER:INVITE [CREATE]</para>
        /// </remarks>
        // Invite — Invites a user and assigns a role
        // POST /iam/v4/admin/users/invite
        public async Task<IamModels.ModelInviteUserResponse> InviteAsync(
            AdminUsersInviteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/admin/users/invite")
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelInviteUserResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the current admin user's profile</summary>
        /// <remarks>
        /// <para>This Endpoint support update user based on given data. **Single request can update single field or multi fields.** </para>
        /// <para>Supported field {country, displayName, languageTag, dateOfBirth, avatarUrl, userName}</para>
        /// <para>Country use ISO3166-1 alpha-2 two letter, e.g. US.</para>
        /// <para>Date of Birth format : YYYY-MM-DD, e.g. 2019-04-29.</para>
        /// </remarks>
        // UpdateMy — Updates the current admin user's profile
        // PATCH /iam/v4/admin/users/me
        public async Task<IamModels.ModelUserResponse> UpdateMyAsync(
            AdminUsersUpdateMyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/iam/v4/admin/users/me")
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelUserResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}