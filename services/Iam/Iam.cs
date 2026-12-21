// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System.Collections.Generic;
using System.Threading.Tasks;
using AccelByte.SDK;
using IamModels = AccelByte.SDK.Services.Iam.Models;

namespace AccelByte.SDK.Services.Iam
{




    public class Iam : IAccelByteService
    {
        private readonly IAccelByteInstance _sdk;

        // Use the sdk.Iam() extension method to obtain an instance.
        internal Iam(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public IamOauth2Accessor Oauth2
        {
            get { return new IamOauth2Accessor(_sdk); }
        }

        public IamBansAccessor Bans
        {
            get { return new IamBansAccessor(_sdk); }
        }

        public IamClientConfigAccessor ClientConfig
        {
            get { return new IamClientConfigAccessor(_sdk); }
        }

        public IamUsersAccessor Users
        {
            get { return new IamUsersAccessor(_sdk); }
        }

        public IamAgeRestrictionsAccessor AgeRestrictions
        {
            get { return new IamAgeRestrictionsAccessor(_sdk); }
        }

        public IamClientsAccessor Clients
        {
            get { return new IamClientsAccessor(_sdk); }
        }

        public IamConfigAccessor Config
        {
            get { return new IamConfigAccessor(_sdk); }
        }

        public IamCountriesAccessor Countries
        {
            get { return new IamCountriesAccessor(_sdk); }
        }

        public IamStudioDomainsAccessor StudioDomains
        {
            get { return new IamStudioDomainsAccessor(_sdk); }
        }

        public IamInputValidationsAccessor InputValidations
        {
            get { return new IamInputValidationsAccessor(_sdk); }
        }

        public IamAllowListAccessor AllowList
        {
            get { return new IamAllowListAccessor(_sdk); }
        }

        public IamPlatformCredentialsAccessor PlatformCredentials
        {
            get { return new IamPlatformCredentialsAccessor(_sdk); }
        }

        public IamSsoCredentialsAccessor SsoCredentials
        {
            get { return new IamSsoCredentialsAccessor(_sdk); }
        }

        public IamProfileUpdateStrategiesAccessor ProfileUpdateStrategies
        {
            get { return new IamProfileUpdateStrategiesAccessor(_sdk); }
        }

        public IamRoleOverrideAccessor RoleOverride
        {
            get { return new IamRoleOverrideAccessor(_sdk); }
        }

        public IamRolesAccessor Roles
        {
            get { return new IamRolesAccessor(_sdk); }
        }

        public IamStudioSsoDomainsAccessor StudioSsoDomains
        {
            get { return new IamStudioSsoDomainsAccessor(_sdk); }
        }

        public IamTagsAccessor Tags
        {
            get { return new IamTagsAccessor(_sdk); }
        }

        public IamSsoAccessor Sso
        {
            get { return new IamSsoAccessor(_sdk); }
        }

        public IamDevicesAccessor Devices
        {
            get { return new IamDevicesAccessor(_sdk); }
        }

        public IamUserMfaAccessor UserMfa
        {
            get { return new IamUserMfaAccessor(_sdk); }
        }

    }


    public class IamOauth2Accessor
    {
        private readonly IAccelByteInstance _sdk;

        internal IamOauth2Accessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public IamOauth2AdminAccessor Admin
        {
            get { return new IamOauth2AdminAccessor(_sdk); }
        }

        public Task<IamModels.OauthcommonASMetadataResponse> GetAuthorizationServerMetadataByNamespaceAsync(
            Oauth2GetAuthorizationServerMetadataByNamespaceRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new Oauth2Resource(_sdk).GetAuthorizationServerMetadataByNamespaceAsync(req, ct);
        }

        public Task<string> AuthenticateAsync(
            Oauth2AuthenticateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new Oauth2Resource(_sdk).AuthenticateAsync(req, ct);
        }

        [System.Obsolete("Deprecated: use AuthenticateWithLinkAsync() instead. This is API v3, an older version kept for compatibility.")]
        public Task<IamModels.OauthmodelTokenResponse> AuthenticateWithLinkV3Async(
            Oauth2AuthenticateWithLinkV3Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new Oauth2Resource(_sdk).AuthenticateWithLinkV3Async(req, ct);
        }

        public Task<string> AuthenticateWithLinkForwardAsync(
            Oauth2AuthenticateWithLinkForwardRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new Oauth2Resource(_sdk).AuthenticateWithLinkForwardAsync(req, ct);
        }

        [System.Obsolete("Deprecated: use GenerateTokenForHeadlessAccountAsync() instead. This is API v3, an older version kept for compatibility.")]
        public Task<IamModels.OauthmodelTokenResponse> GenerateTokenForHeadlessAccountV3Async(
            Oauth2GenerateTokenForHeadlessAccountV3Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new Oauth2Resource(_sdk).GenerateTokenForHeadlessAccountV3Async(req, ct);
        }

        public Task<IamModels.OauthmodelOneTimeLinkingCodeResponse> RequestOneTimeLinkingCodeAsync(
            Oauth2RequestOneTimeLinkingCodeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new Oauth2Resource(_sdk).RequestOneTimeLinkingCodeAsync(req, ct);
        }

        public Task<IamModels.OauthmodelOneTimeLinkingCodeValidationResponse> ValidateOneTimeLinkingCodeAsync(
            Oauth2ValidateOneTimeLinkingCodeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new Oauth2Resource(_sdk).ValidateOneTimeLinkingCodeAsync(req, ct);
        }

        public Task<IamModels.OauthmodelTokenResponse> ExchangeTokenWithLinkingCodeAsync(
            Oauth2ExchangeTokenWithLinkingCodeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new Oauth2Resource(_sdk).ExchangeTokenWithLinkingCodeAsync(req, ct);
        }

        public Task<IamModels.OauthmodelCountryLocationResponse> GetCountryLocationAsync(
            Oauth2GetCountryLocationRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new Oauth2Resource(_sdk).GetCountryLocationAsync(req, ct);
        }

        public Task LogoutAsync(
            Oauth2LogoutRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new Oauth2Resource(_sdk).LogoutAsync(req, ct);
        }

        public Task<IamModels.OauthmodelTargetTokenCodeResponse> RequestTokenExchangeCodeAsync(
            Oauth2RequestTokenExchangeCodeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new Oauth2Resource(_sdk).RequestTokenExchangeCodeAsync(req, ct);
        }

        public Task<string> AuthorizeAsync(
            Oauth2AuthorizeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new Oauth2Resource(_sdk).AuthorizeAsync(req, ct);
        }

        public Task<IamModels.OauthmodelConsentDetailsResponse> GetConsentDetailsAsync(
            Oauth2GetConsentDetailsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new Oauth2Resource(_sdk).GetConsentDetailsAsync(req, ct);
        }

        public Task<string> SubmitConsentAsync(
            Oauth2SubmitConsentRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new Oauth2Resource(_sdk).SubmitConsentAsync(req, ct);
        }

        public Task<IamModels.OauthmodelTokenIntrospectResponse> CheckTokenAsync(
            Oauth2CheckTokenRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new Oauth2Resource(_sdk).CheckTokenAsync(req, ct);
        }

        public Task<IamModels.OauthcommonJWKSet> GetJwksAsync(
            Oauth2GetJwksRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new Oauth2Resource(_sdk).GetJwksAsync(req, ct);
        }

        public Task SendMfaCodeAsync(
            Oauth2SendMfaCodeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new Oauth2Resource(_sdk).SendMfaCodeAsync(req, ct);
        }

        public Task ChangeMfaMethodAsync(
            Oauth2ChangeMfaMethodRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new Oauth2Resource(_sdk).ChangeMfaMethodAsync(req, ct);
        }

        [System.Obsolete("Deprecated: use VerifyMfaCodeAsync() instead. This is API v3, an older version kept for compatibility.")]
        public Task<IamModels.OauthmodelTokenResponse> VerifyMfaCodeV3Async(
            Oauth2VerifyMfaCodeV3Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new Oauth2Resource(_sdk).VerifyMfaCodeV3Async(req, ct);
        }

        public Task<string> VerifyMfaCodeForwardAsync(
            Oauth2VerifyMfaCodeForwardRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new Oauth2Resource(_sdk).VerifyMfaCodeForwardAsync(req, ct);
        }

        public Task<IamModels.OauthmodelClientRegisterResponse> RegisterDynamicClientByNamespaceAsync(
            Oauth2RegisterDynamicClientByNamespaceRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new Oauth2Resource(_sdk).RegisterDynamicClientByNamespaceAsync(req, ct);
        }

        public Task<IamModels.OauthmodelTokenThirdPartyResponse> GetPlatformTokenAsync(
            Oauth2GetPlatformTokenRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new Oauth2Resource(_sdk).GetPlatformTokenAsync(req, ct);
        }

        public Task<string> AuthorizePlatformAsync(
            Oauth2AuthorizePlatformRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new Oauth2Resource(_sdk).AuthorizePlatformAsync(req, ct);
        }

        [System.Obsolete("Deprecated: use GrantByPlatformAsync() instead. This is API v3, an older version kept for compatibility.")]
        public Task<IamModels.OauthmodelTokenResponseV1> GrantByPlatformV3Async(
            Oauth2GrantByPlatformV3Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new Oauth2Resource(_sdk).GrantByPlatformV3Async(req, ct);
        }

        public Task<IamModels.OauthapiRevocationList> ListRevocationsAsync(
            Oauth2ListRevocationsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new Oauth2Resource(_sdk).ListRevocationsAsync(req, ct);
        }

        public Task RevokeTokenAsync(
            Oauth2RevokeTokenRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new Oauth2Resource(_sdk).RevokeTokenAsync(req, ct);
        }

        [System.Obsolete("Deprecated: use LoginSimultaneousAsync() instead. This is API v3, an older version kept for compatibility.")]
        public Task<IamModels.OauthmodelTokenResponse> LoginSimultaneousV3Async(
            Oauth2LoginSimultaneousV3Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new Oauth2Resource(_sdk).LoginSimultaneousV3Async(req, ct);
        }

        [System.Obsolete("Deprecated: use GrantTokenAsync() instead. This is API v3, an older version kept for compatibility.")]
        public Task<IamModels.OauthmodelTokenWithDeviceCookieResponse> GrantTokenV3Async(
            Oauth2GrantTokenV3Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new Oauth2Resource(_sdk).GrantTokenV3Async(req, ct);
        }

        public Task<IamModels.OauthmodelTokenResponse> VerifyTokenAsync(
            Oauth2VerifyTokenRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new Oauth2Resource(_sdk).VerifyTokenAsync(req, ct);
        }

        public Task<string> AuthenticatePlatformAsync(
            Oauth2AuthenticatePlatformRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new Oauth2Resource(_sdk).AuthenticatePlatformAsync(req, ct);
        }

        public Task<IamModels.OauthmodelPlatformTokenRefreshResponse> VerifyPlatformTokenAsync(
            Oauth2VerifyPlatformTokenRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new Oauth2Resource(_sdk).VerifyPlatformTokenAsync(req, ct);
        }

        [System.Obsolete("Deprecated: use ExchangeTokenAsync() instead. This is API v3, an older version kept for compatibility.")]
        public Task<IamModels.OauthmodelTokenResponse> ExchangeTokenV3Async(
            Oauth2ExchangeTokenV3Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new Oauth2Resource(_sdk).ExchangeTokenV3Async(req, ct);
        }

        public Task<string> HandleWebUpgradeForwardAsync(
            Oauth2HandleWebUpgradeForwardRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new Oauth2Resource(_sdk).HandleWebUpgradeForwardAsync(req, ct);
        }

        public Task<Oauth2AuthenticateWithLinkResult> AuthenticateWithLinkAsync(
            Oauth2AuthenticateWithLinkRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new Oauth2Resource(_sdk).AuthenticateWithLinkAsync(req, ct);
        }

        public Task<Oauth2GenerateTokenForHeadlessAccountResult> GenerateTokenForHeadlessAccountAsync(
            Oauth2GenerateTokenForHeadlessAccountRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new Oauth2Resource(_sdk).GenerateTokenForHeadlessAccountAsync(req, ct);
        }

        public Task<Oauth2VerifyMfaCodeResult> VerifyMfaCodeAsync(
            Oauth2VerifyMfaCodeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new Oauth2Resource(_sdk).VerifyMfaCodeAsync(req, ct);
        }

        public Task<Oauth2GrantByPlatformResult> GrantByPlatformAsync(
            Oauth2GrantByPlatformRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new Oauth2Resource(_sdk).GrantByPlatformAsync(req, ct);
        }

        public Task<Oauth2LoginSimultaneousResult> LoginSimultaneousAsync(
            Oauth2LoginSimultaneousRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new Oauth2Resource(_sdk).LoginSimultaneousAsync(req, ct);
        }

        public Task<Oauth2GrantTokenResult> GrantTokenAsync(
            Oauth2GrantTokenRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new Oauth2Resource(_sdk).GrantTokenAsync(req, ct);
        }

        public Task<Oauth2ExchangeTokenResult> ExchangeTokenAsync(
            Oauth2ExchangeTokenRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new Oauth2Resource(_sdk).ExchangeTokenAsync(req, ct);
        }

    }

    public class IamOauth2AdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal IamOauth2AdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<IamModels.OauthmodelTokenThirdPartyResponse> GetPlatformTokenAsync(
            AdminOauth2GetPlatformTokenRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminOauth2Resource(_sdk).GetPlatformTokenAsync(req, ct);
        }

        public Task RevokeUserAsync(
            AdminOauth2RevokeUserRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminOauth2Resource(_sdk).RevokeUserAsync(req, ct);
        }

    }


    public class IamBansAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal IamBansAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public IamBansAdminAccessor Admin
        {
            get { return new IamBansAdminAccessor(_sdk); }
        }

    }

    public class IamBansAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal IamBansAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<IamModels.AccountcommonBans> ListAsync(
            AdminBansListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminBansResource(_sdk).ListAsync(req, ct);
        }

        public Task<IamModels.AccountcommonBanReasons> ListReasonsAsync(
            AdminBansListReasonsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminBansResource(_sdk).ListReasonsAsync(req, ct);
        }

        public Task<IamModels.ModelGetUserBanV3Response> ListBannedUsersAsync(
            AdminBansListBannedUsersRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminBansResource(_sdk).ListBannedUsersAsync(req, ct);
        }

        public Task<IamModels.ModelListBulkUserBanResponse> BulkBanUsersAsync(
            AdminBansBulkBanUsersRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminBansResource(_sdk).BulkBanUsersAsync(req, ct);
        }

        public Task<IamModels.ModelListBulkUserBanResponse> BulkUnbanUsersAsync(
            AdminBansBulkUnbanUsersRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminBansResource(_sdk).BulkUnbanUsersAsync(req, ct);
        }

        public Task<IamModels.AccountcommonBans> ListTypesAsync(
            AdminBansListTypesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminBansResource(_sdk).ListTypesAsync(req, ct);
        }

    }


    public class IamClientConfigAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal IamClientConfigAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public IamClientConfigAdminAccessor Admin
        {
            get { return new IamClientConfigAdminAccessor(_sdk); }
        }

    }

    public class IamClientConfigAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal IamClientConfigAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<IamModels.ClientmodelListClientPermissionSet> ListPermissionsAsync(
            AdminClientConfigListPermissionsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminClientConfigResource(_sdk).ListPermissionsAsync(req, ct);
        }

        public Task UpsertPermissionsAsync(
            AdminClientConfigUpsertPermissionsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminClientConfigResource(_sdk).UpsertPermissionsAsync(req, ct);
        }

        public Task DeletePermissionAsync(
            AdminClientConfigDeletePermissionRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminClientConfigResource(_sdk).DeletePermissionAsync(req, ct);
        }

        public Task UpdateModulePackageAsync(
            AdminClientConfigUpdateModulePackageRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminClientConfigResource(_sdk).UpdateModulePackageAsync(req, ct);
        }

        public Task<IamModels.ClientmodelListTemplatesResponse> ListTemplatesAsync(
            AdminClientConfigListTemplatesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminClientConfigResource(_sdk).ListTemplatesAsync(req, ct);
        }

    }


    public class IamUsersAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal IamUsersAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public IamUsersAdminAccessor Admin
        {
            get { return new IamUsersAdminAccessor(_sdk); }
        }

        public Task<IamModels.ModelReAuthRequest> GetLinkingStatusAsync(
            UsersGetLinkingStatusRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).GetLinkingStatusAsync(req, ct);
        }

        public Task<IamModels.ModelPublicUserInformationResponse> SearchAsync(
            UsersSearchRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).SearchAsync(req, ct);
        }

        [System.Obsolete("Deprecated: use CreateAsync() instead. This is API v3, an older version kept for compatibility.")]
        public Task<IamModels.ModelUserCreateResponse> CreateV3Async(
            UsersCreateV3Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).CreateV3Async(req, ct);
        }

        public Task CheckAvailabilityAsync(
            UsersCheckAvailabilityRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).CheckAvailabilityAsync(req, ct);
        }

        public Task SendVerificationCodeAsync(
            UsersSendVerificationCodeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).SendVerificationCodeAsync(req, ct);
        }

        public Task<IamModels.ModelVerifyRegistrationCodeResponse> ValidateRegistrationCodeAsync(
            UsersValidateRegistrationCodeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).ValidateRegistrationCodeAsync(req, ct);
        }

        public Task RequestPasswordResetAsync(
            UsersRequestPasswordResetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).RequestPasswordResetAsync(req, ct);
        }

        public Task<IamModels.ModelUserInputValidationResponse> ValidateInputAsync(
            UsersValidateInputRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).ValidateInputAsync(req, ct);
        }

        public Task<IamModels.ModelUserInvitation> GetInvitationAsync(
            UsersGetInvitationRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).GetInvitationAsync(req, ct);
        }

        [System.Obsolete("Deprecated: use CreateFromInvitationAsync() instead. This is API v3, an older version kept for compatibility.")]
        public Task<IamModels.ModelUserCreateResponse> CreateFromInvitationV3Async(
            UsersCreateFromInvitationV3Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).CreateFromInvitationV3Async(req, ct);
        }

        public Task<IamModels.ModelUserResponse> SetMyAsync(
            UsersSetMyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).SetMyAsync(req, ct);
        }

        [System.Obsolete("Deprecated: use UpdateMyAsync() instead. This is API v3, an older version kept for compatibility.")]
        public Task<IamModels.ModelUserResponse> UpdateMyV3Async(
            UsersUpdateMyV3Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).UpdateMyV3Async(req, ct);
        }

        public Task SendMyVerificationCodeAsync(
            UsersSendMyVerificationCodeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).SendMyVerificationCodeAsync(req, ct);
        }

        public Task ValidateCodeAsync(
            UsersValidateCodeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).ValidateCodeAsync(req, ct);
        }

        public Task<IamModels.ModelUserResponse> UpgradeAndValidateMyAsync(
            UsersUpgradeAndValidateMyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).UpgradeAndValidateMyAsync(req, ct);
        }

        [System.Obsolete("Deprecated: use StartUpgradeMyAsync() instead. This is API v3, an older version kept for compatibility.")]
        public Task<IamModels.ModelUserResponse> StartUpgradeMyV3Async(
            UsersStartUpgradeMyV3Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).StartUpgradeMyV3Async(req, ct);
        }

        public Task UpdateMyPasswordAsync(
            UsersUpdateMyPasswordRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).UpdateMyPasswordAsync(req, ct);
        }

        public Task<IamModels.ModelCreateJusticeUserResponse> CreateFromPublisherAsync(
            UsersCreateFromPublisherRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).CreateFromPublisherAsync(req, ct);
        }

        public Task LinkPlatformAccountAsync(
            UsersLinkPlatformAccountRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).LinkPlatformAccountAsync(req, ct);
        }

        public Task UnlinkPlatformAllAsync(
            UsersUnlinkPlatformAllRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).UnlinkPlatformAllAsync(req, ct);
        }

        public Task ForceLinkPlatformAsync(
            UsersForceLinkPlatformRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).ForceLinkPlatformAsync(req, ct);
        }

        public Task<IamModels.ModelWebLinkingResponse> GetPlatformWebLinkAsync(
            UsersGetPlatformWebLinkRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).GetPlatformWebLinkAsync(req, ct);
        }

        public Task<string> HandleWebAuthCallbackAsync(
            UsersHandleWebAuthCallbackRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).HandleWebAuthCallbackAsync(req, ct);
        }

        public Task<IamModels.ModelReAuthRequest> ResolveWebAuthRedirectAsync(
            UsersResolveWebAuthRedirectRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).ResolveWebAuthRedirectAsync(req, ct);
        }

        public Task<IamModels.ModelWebLinkingResponse> GetPlatformWebReauthAsync(
            UsersGetPlatformWebReauthRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).GetPlatformWebReauthAsync(req, ct);
        }

        public Task<string> ProcessPlatformWebReauthCallbackAsync(
            UsersProcessPlatformWebReauthCallbackRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).ProcessPlatformWebReauthCallbackAsync(req, ct);
        }

        public Task<IamModels.ModelWebReauthProcessResponse> ProcessPlatformWebReauthRedirectAsync(
            UsersProcessPlatformWebReauthRedirectRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).ProcessPlatformWebReauthRedirectAsync(req, ct);
        }

        public Task<IamModels.ModelUsersPlatformInfosResponse> ListLinkedPlatformsAsync(
            UsersListLinkedPlatformsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).ListLinkedPlatformsAsync(req, ct);
        }

        public Task ResetPasswordAsync(
            UsersResetPasswordRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).ResetPasswordAsync(req, ct);
        }

        public Task<IamModels.ModelGetUserBanV3Response> ListBansAsync(
            UsersListBansRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).ListBansAsync(req, ct);
        }

        public Task<IamModels.AccountcommonDistinctPlatformResponse> ListDistinctActivePlatformAccountsAsync(
            UsersListDistinctActivePlatformAccountsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).ListDistinctActivePlatformAccountsAsync(req, ct);
        }

        public Task<IamModels.AccountcommonUserInformation> GetInformationAsync(
            UsersGetInformationRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).GetInformationAsync(req, ct);
        }

        public Task<IamModels.ModelLoginHistoriesResponse> GetLoginHistoryAsync(
            UsersGetLoginHistoryRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).GetLoginHistoryAsync(req, ct);
        }

        public Task<IamModels.AccountcommonUserLinkedPlatformsResponse> ListPlatformAccountsAsync(
            UsersListPlatformAccountsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).ListPlatformAccountsAsync(req, ct);
        }

        public Task<List<IamModels.ModelGetUserMapping>> ListAccelbyteAccountsAsync(
            UsersListAccelbyteAccountsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).ListAccelbyteAccountsAsync(req, ct);
        }

        public Task ForceLinkPlatformWithProgressionAsync(
            UsersForceLinkPlatformWithProgressionRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).ForceLinkPlatformWithProgressionAsync(req, ct);
        }

        public Task<IamModels.ModelGetPublisherUserResponse> GetPublisherAsync(
            UsersGetPublisherRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).GetPublisherAsync(req, ct);
        }

        public Task ValidatePasswordAsync(
            UsersValidatePasswordRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).ValidatePasswordAsync(req, ct);
        }

        public Task<IamModels.ModelForgotPasswordResponse> RequestPasswordResetGlobalAsync(
            UsersRequestPasswordResetGlobalRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).RequestPasswordResetGlobalAsync(req, ct);
        }

        public Task<IamModels.ModelUserResponse> GetMyAsync(
            UsersGetMyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).GetMyAsync(req, ct);
        }

        public Task<string> SendVerificationCodeForwardAsync(
            UsersSendVerificationCodeForwardRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).SendVerificationCodeForwardAsync(req, ct);
        }

        public Task<IamModels.ModelGetLinkHeadlessAccountConflictResponse> GetMyLinkingConflictAsync(
            UsersGetMyLinkingConflictRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).GetMyLinkingConflictAsync(req, ct);
        }

        public Task LinkMyHeadlessAccountAsync(
            UsersLinkMyHeadlessAccountRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).LinkMyHeadlessAccountAsync(req, ct);
        }

        public Task<IamModels.ModelOneTimeCodeLinkRedirectionResponse> GetMyLinkRedirectionAsync(
            UsersGetMyLinkRedirectionRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).GetMyLinkRedirectionAsync(req, ct);
        }

        public Task<IamModels.ModelUserProfileUpdateAllowStatus> GetMyProfileUpdatePolicyAsync(
            UsersGetMyProfileUpdatePolicyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).GetMyProfileUpdatePolicyAsync(req, ct);
        }

        public Task SendVerificationLinkAsync(
            UsersSendVerificationLinkRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).SendVerificationLinkAsync(req, ct);
        }

        public Task<IamModels.ModelPublicOpenIDUserInfoResponse> GetOpenidInfoAsync(
            UsersGetOpenidInfoRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).GetOpenidInfoAsync(req, ct);
        }

        public Task<string> VerifyEmailAsync(
            UsersVerifyEmailRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).VerifyEmailAsync(req, ct);
        }

        public Task<IamModels.AccountcommonUserPlatforms> ListByPlatformIdAsync(
            UsersListByPlatformIdRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).ListByPlatformIdAsync(req, ct);
        }

        public Task<IamModels.ModelUserResponse> GetByPlatformUserIdAsync(
            UsersGetByPlatformUserIdRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).GetByPlatformUserIdAsync(req, ct);
        }

        public Task<IamModels.AccountCreateUserResponse> CreateTestAsync(
            UsersCreateTestRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).CreateTestAsync(req, ct);
        }

        public Task<IamModels.AccountCreateUserResponse> CreateAsync(
            UsersCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).CreateAsync(req, ct);
        }

        public Task<IamModels.AccountCreateUserResponse> CreateFromInvitationAsync(
            UsersCreateFromInvitationRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).CreateFromInvitationAsync(req, ct);
        }

        public Task<IamModels.ModelPlatformInviteAcceptResponse> AcceptPlatformInviteAsync(
            UsersAcceptPlatformInviteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).AcceptPlatformInviteAsync(req, ct);
        }

        public Task<IamModels.ModelUserResponse> UpdateMyAsync(
            UsersUpdateMyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).UpdateMyAsync(req, ct);
        }

        public Task UpdateMyEmailAsync(
            UsersUpdateMyEmailRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).UpdateMyEmailAsync(req, ct);
        }

        public Task<IamModels.AccountUserResponse> UpgradeAndValidateAsync(
            UsersUpgradeAndValidateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).UpgradeAndValidateAsync(req, ct);
        }

        public Task<IamModels.AccountUserResponse> StartUpgradeMyAsync(
            UsersStartUpgradeMyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).StartUpgradeMyAsync(req, ct);
        }

        public Task RevokeTrustedDeviceAsync(
            UsersRevokeTrustedDeviceRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).RevokeTrustedDeviceAsync(req, ct);
        }

        public Task<IamModels.ModelUserPublicInfoResponse> GetAsync(
            UsersGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).GetAsync(req, ct);
        }

        public Task<IamModels.ModelInviteUserResponse> InviteAdminAsync(
            UsersInviteAdminRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).InviteAdminAsync(req, ct);
        }

        public Task<IamModels.ModelPlatformInviteUserResponse> CreatePlatformInviteAsync(
            UsersCreatePlatformInviteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).CreatePlatformInviteAsync(req, ct);
        }

        public Task<IamModels.ModelPlatformInviteCheckResponse> CheckPlatformInviteAsync(
            UsersCheckPlatformInviteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).CheckPlatformInviteAsync(req, ct);
        }

        public Task<string> UpgradeAndValidateForwardAsync(
            UsersUpgradeAndValidateForwardRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UsersResource(_sdk).UpgradeAndValidateForwardAsync(req, ct);
        }

    }

    public class IamUsersAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal IamUsersAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<IamModels.ModelGetUsersResponseWithPagination> ListAdminsAsync(
            AdminUsersListAdminsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).ListAdminsAsync(req, ct);
        }

        public Task<IamModels.AccountcommonUserPlatforms> ListByPlatformIdAsync(
            AdminUsersListByPlatformIdRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).ListByPlatformIdAsync(req, ct);
        }

        public Task<IamModels.ModelUserResponse> GetByPlatformUserIdAsync(
            AdminUsersGetByPlatformUserIdRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).GetByPlatformUserIdAsync(req, ct);
        }

        public Task<IamModels.ModelUserResponse> GetByEmailAsync(
            AdminUsersGetByEmailRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).GetByEmailAsync(req, ct);
        }

        public Task BulkUpdateAsync(
            AdminUsersBulkUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).BulkUpdateAsync(req, ct);
        }

        public Task<IamModels.ModelGetUserBanV3Response> BulkGetBansAsync(
            AdminUsersBulkGetBansRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).BulkGetBansAsync(req, ct);
        }

        public Task<IamModels.ModelListUserInformationResult> BulkGetAsync(
            AdminUsersBulkGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).BulkGetAsync(req, ct);
        }

        public Task<IamModels.ModelListBulkUserPlatformsResponse> BulkGetPlatformsAsync(
            AdminUsersBulkGetPlatformsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).BulkGetPlatformsAsync(req, ct);
        }

        public Task<IamModels.ModelCursorGetUserResponse> ListByCursorAsync(
            AdminUsersListByCursorRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).ListByCursorAsync(req, ct);
        }

        [System.Obsolete("Deprecated: use InviteAsync() instead. This is API v3, an older version kept for compatibility.")]
        public Task<IamModels.ModelInviteUserResponse> InviteV3Async(
            AdminUsersInviteV3Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).InviteV3Async(req, ct);
        }

        public Task<IamModels.ModelLinkingHistoryResponseWithPagination> SearchPlatformLinkingHistoryAsync(
            AdminUsersSearchPlatformLinkingHistoryRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).SearchPlatformLinkingHistoryAsync(req, ct);
        }

        public Task<IamModels.AccountcommonListUsersWithPlatformAccountsResponse> ListUsersWithAccelbyteAccountAsync(
            AdminUsersListUsersWithAccelbyteAccountRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).ListUsersWithAccelbyteAccountAsync(req, ct);
        }

        public Task<IamModels.ModelSearchUsersResponseWithPagination> SearchAsync(
            AdminUsersSearchRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).SearchAsync(req, ct);
        }

        public Task<IamModels.ModelListUserResponse> BulkGetByEmailAsync(
            AdminUsersBulkGetByEmailRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).BulkGetByEmailAsync(req, ct);
        }

        public Task<IamModels.ModelUserResponse> GetAsync(
            AdminUsersGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).GetAsync(req, ct);
        }

        [System.Obsolete("Deprecated: use UpdateAsync() instead. This is API v3, an older version kept for compatibility.")]
        public Task<IamModels.ModelUserResponse> UpdateV3Async(
            AdminUsersUpdateV3Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).UpdateV3Async(req, ct);
        }

        public Task<IamModels.ModelGetUserBanV3Response> ListBansAsync(
            AdminUsersListBansRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).ListBansAsync(req, ct);
        }

        public Task<IamModels.ModelUserBanResponse> BanAsync(
            AdminUsersBanRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).BanAsync(req, ct);
        }

        public Task<IamModels.ModelGetUserBanSummary> GetBanSummaryAsync(
            AdminUsersGetBanSummaryRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).GetBanSummaryAsync(req, ct);
        }

        public Task<IamModels.ModelUserBanResponse> UpdateBanAsync(
            AdminUsersUpdateBanRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).UpdateBanAsync(req, ct);
        }

        public Task SendVerificationCodeAsync(
            AdminUsersSendVerificationCodeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).SendVerificationCodeAsync(req, ct);
        }

        public Task ValidateCodeAsync(
            AdminUsersValidateCodeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).ValidateCodeAsync(req, ct);
        }

        public Task<IamModels.ModelVerificationCodeResponse> ListVerificationCodesAsync(
            AdminUsersListVerificationCodesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).ListVerificationCodesAsync(req, ct);
        }

        public Task<IamModels.ModelUserDeletionStatusResponse> GetDeletionStatusAsync(
            AdminUsersGetDeletionStatusRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).GetDeletionStatusAsync(req, ct);
        }

        public Task UpdateDeletionStatusAsync(
            AdminUsersUpdateDeletionStatusRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).UpdateDeletionStatusAsync(req, ct);
        }

        public Task<IamModels.AccountcommonDistinctPlatformResponse> ListDistinctActivePlatformAccountsAsync(
            AdminUsersListDistinctActivePlatformAccountsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).ListDistinctActivePlatformAccountsAsync(req, ct);
        }

        public Task<IamModels.ModelUserResponse> UpgradeAndValidateAsync(
            AdminUsersUpgradeAndValidateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).UpgradeAndValidateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminUsersDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<IamModels.ModelLoginHistoriesResponse> GetLoginHistoryAsync(
            AdminUsersGetLoginHistoryRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).GetLoginHistoryAsync(req, ct);
        }

        public Task UpdatePasswordAsync(
            AdminUsersUpdatePasswordRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).UpdatePasswordAsync(req, ct);
        }

        public Task SetPermissionsAsync(
            AdminUsersSetPermissionsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).SetPermissionsAsync(req, ct);
        }

        public Task AddPermissionAsync(
            AdminUsersAddPermissionRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).AddPermissionAsync(req, ct);
        }

        public Task BulkRemovePermissionsAsync(
            AdminUsersBulkRemovePermissionsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).BulkRemovePermissionsAsync(req, ct);
        }

        public Task RemovePermissionAsync(
            AdminUsersRemovePermissionRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).RemovePermissionAsync(req, ct);
        }

        public Task<IamModels.AccountcommonUserLinkedPlatformsResponse> ListPlatformAccountsAsync(
            AdminUsersListPlatformAccountsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).ListPlatformAccountsAsync(req, ct);
        }

        public Task<IamModels.AccountcommonDistinctPlatformResponse> ListDistinctPlatformAccountsAsync(
            AdminUsersListDistinctPlatformAccountsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).ListDistinctPlatformAccountsAsync(req, ct);
        }

        public Task<List<IamModels.ModelGetUserMappingV1>> ListAccelbyteAccountsAsync(
            AdminUsersListAccelbyteAccountsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).ListAccelbyteAccountsAsync(req, ct);
        }

        public Task<IamModels.ModelGetUserMapping> GetMappingAsync(
            AdminUsersGetMappingRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).GetMappingAsync(req, ct);
        }

        public Task<IamModels.ModelCreateJusticeUserResponse> CreateFromPublisherAsync(
            AdminUsersCreateFromPublisherRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).CreateFromPublisherAsync(req, ct);
        }

        public Task LinkPlatformAccountForcedAsync(
            AdminUsersLinkPlatformAccountForcedRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).LinkPlatformAccountForcedAsync(req, ct);
        }

        public Task<IamModels.ModelUserPlatformLinkHistories> GetPlatformLinkingHistoryAsync(
            AdminUsersGetPlatformLinkingHistoryRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).GetPlatformLinkingHistoryAsync(req, ct);
        }

        public Task UnlinkPlatformAllAsync(
            AdminUsersUnlinkPlatformAllRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).UnlinkPlatformAllAsync(req, ct);
        }

        public Task LinkPlatformAccountAsync(
            AdminUsersLinkPlatformAccountRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).LinkPlatformAccountAsync(req, ct);
        }

        public Task DeletePlatformLinkingRestrictionAsync(
            AdminUsersDeletePlatformLinkingRestrictionRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).DeletePlatformLinkingRestrictionAsync(req, ct);
        }

        public Task<IamModels.ModelTokenThirdPartyLinkStatusResponse> GetPlatformLinkStatusAsync(
            AdminUsersGetPlatformLinkStatusRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).GetPlatformLinkStatusAsync(req, ct);
        }

        public Task<IamModels.ModelUserPlatformMetadata> GetPlatformAccountMetadataAsync(
            AdminUsersGetPlatformAccountMetadataRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).GetPlatformAccountMetadataAsync(req, ct);
        }

        [System.Obsolete("Deprecated: use SetRolesAsync() instead. This is API v3, an older version kept for compatibility.")]
        public Task SetRolesV3Async(
            AdminUsersSetRolesV3Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).SetRolesV3Async(req, ct);
        }

        public Task<IamModels.ModelUserStateResponse> GetStateAsync(
            AdminUsersGetStateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).GetStateAsync(req, ct);
        }

        public Task UpdateStatusAsync(
            AdminUsersUpdateStatusRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).UpdateStatusAsync(req, ct);
        }

        public Task UpdateTrustedIdentityAsync(
            AdminUsersUpdateTrustedIdentityRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).UpdateTrustedIdentityAsync(req, ct);
        }

        public Task ForceVerifyAsync(
            AdminUsersForceVerifyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).ForceVerifyAsync(req, ct);
        }

        public Task<IamModels.ModelUserResponse> GetMyAsync(
            AdminUsersGetMyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).GetMyAsync(req, ct);
        }

        public Task<IamModels.ModelListInvitationHistoriesV4Response> ListInvitationHistoriesAsync(
            AdminUsersListInvitationHistoriesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).ListInvitationHistoriesAsync(req, ct);
        }

        public Task<IamModels.ModelInvitationHistoryResponse> GetInvitationHistoryAsync(
            AdminUsersGetInvitationHistoryRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).GetInvitationHistoryAsync(req, ct);
        }

        public Task<IamModels.ModelNamespaceInvitationHistoryUserV4Response> GetUserInvitationHistoryAsync(
            AdminUsersGetUserInvitationHistoryRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).GetUserInvitationHistoryAsync(req, ct);
        }

        public Task<IamModels.AccountCreateTestUsersResponse> CreateTestAsync(
            AdminUsersCreateTestRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).CreateTestAsync(req, ct);
        }

        public Task<IamModels.AccountCreateUserResponse> CreateAsync(
            AdminUsersCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).CreateAsync(req, ct);
        }

        public Task BulkUpdateAccountTypeAsync(
            AdminUsersBulkUpdateAccountTypeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).BulkUpdateAccountTypeAsync(req, ct);
        }

        public Task<IamModels.ModelListValidUserIDResponse> BulkCheckValidAsync(
            AdminUsersBulkCheckValidRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).BulkCheckValidAsync(req, ct);
        }

        public Task<IamModels.ModelUserResponse> UpdateAsync(
            AdminUsersUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).UpdateAsync(req, ct);
        }

        public Task UpdateEmailAsync(
            AdminUsersUpdateEmailRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).UpdateEmailAsync(req, ct);
        }

        public Task<IamModels.ModelUserMFAStatusResponse> GetMfaStatusAsync(
            AdminUsersGetMfaStatusRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).GetMfaStatusAsync(req, ct);
        }

        public Task<IamModels.ModelListUserRolesV4Response> ListRolesAsync(
            AdminUsersListRolesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).ListRolesAsync(req, ct);
        }

        public Task<IamModels.ModelListUserRolesV4Response> SetRolesAsync(
            AdminUsersSetRolesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).SetRolesAsync(req, ct);
        }

        public Task<IamModels.ModelListUserRolesV4Response> AssignRoleAsync(
            AdminUsersAssignRoleRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).AssignRoleAsync(req, ct);
        }

        public Task RevokeRoleAsync(
            AdminUsersRevokeRoleRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).RevokeRoleAsync(req, ct);
        }

        public Task<IamModels.ModelInviteUserResponse> InviteAsync(
            AdminUsersInviteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).InviteAsync(req, ct);
        }

        public Task<IamModels.ModelUserResponse> UpdateMyAsync(
            AdminUsersUpdateMyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUsersResource(_sdk).UpdateMyAsync(req, ct);
        }

    }


    public class IamAgeRestrictionsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal IamAgeRestrictionsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public IamAgeRestrictionsAdminAccessor Admin
        {
            get { return new IamAgeRestrictionsAdminAccessor(_sdk); }
        }

        public Task<IamModels.ModelCountryV3Response> GetAsync(
            AgeRestrictionsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AgeRestrictionsResource(_sdk).GetAsync(req, ct);
        }

    }

    public class IamAgeRestrictionsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal IamAgeRestrictionsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<IamModels.ModelAgeRestrictionResponse> ListAsync(
            AdminAgeRestrictionsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAgeRestrictionsResource(_sdk).ListAsync(req, ct);
        }

        public Task<IamModels.ModelAgeRestrictionResponse> UpdateAsync(
            AdminAgeRestrictionsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAgeRestrictionsResource(_sdk).UpdateAsync(req, ct);
        }

        public Task<List<IamModels.ModelCountryV3Response>> ListCountriesAsync(
            AdminAgeRestrictionsListCountriesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAgeRestrictionsResource(_sdk).ListCountriesAsync(req, ct);
        }

        public Task<IamModels.ModelCountryV3Response> UpdateCountryAsync(
            AdminAgeRestrictionsUpdateCountryRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAgeRestrictionsResource(_sdk).UpdateCountryAsync(req, ct);
        }

    }


    public class IamClientsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal IamClientsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public IamClientsAdminAccessor Admin
        {
            get { return new IamClientsAdminAccessor(_sdk); }
        }

    }

    public class IamClientsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal IamClientsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<IamModels.ClientmodelClientsV3Response> ListAsync(
            AdminClientsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminClientsResource(_sdk).ListAsync(req, ct);
        }

        public Task BulkUpdateAsync(
            AdminClientsBulkUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminClientsResource(_sdk).BulkUpdateAsync(req, ct);
        }

        public Task<IamModels.ClientmodelClientV3Response> CreateAsync(
            AdminClientsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminClientsResource(_sdk).CreateAsync(req, ct);
        }

        public Task<IamModels.ClientmodelClientV3Response> GetAsync(
            AdminClientsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminClientsResource(_sdk).GetAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminClientsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminClientsResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<IamModels.ClientmodelClientV3Response> UpdateAsync(
            AdminClientsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminClientsResource(_sdk).UpdateAsync(req, ct);
        }

        public Task UpdatePermissionsAsync(
            AdminClientsUpdatePermissionsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminClientsResource(_sdk).UpdatePermissionsAsync(req, ct);
        }

        public Task AddPermissionsAsync(
            AdminClientsAddPermissionsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminClientsResource(_sdk).AddPermissionsAsync(req, ct);
        }

        public Task DeletePermissionAsync(
            AdminClientsDeletePermissionRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminClientsResource(_sdk).DeletePermissionAsync(req, ct);
        }

        public Task UpdateSecretAsync(
            AdminClientsUpdateSecretRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminClientsResource(_sdk).UpdateSecretAsync(req, ct);
        }

    }


    public class IamConfigAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal IamConfigAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public IamConfigAdminAccessor Admin
        {
            get { return new IamConfigAdminAccessor(_sdk); }
        }

        public Task<IamModels.ModelInternalConfigResponse> GetPublicAsync(
            ConfigGetPublicRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ConfigResource(_sdk).GetPublicAsync(req, ct);
        }

        public Task<IamModels.ModelConfigValueResponse> GetAsync(
            ConfigGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ConfigResource(_sdk).GetAsync(req, ct);
        }

    }

    public class IamConfigAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal IamConfigAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<IamModels.ModelConfigValueResponse> GetAsync(
            AdminConfigGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).GetAsync(req, ct);
        }

    }


    public class IamCountriesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal IamCountriesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public IamCountriesAdminAccessor Admin
        {
            get { return new IamCountriesAdminAccessor(_sdk); }
        }

        public Task<List<IamModels.ModelCountryResponse>> ListAsync(
            CountriesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new CountriesResource(_sdk).ListAsync(req, ct);
        }

    }

    public class IamCountriesAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal IamCountriesAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<List<IamModels.ModelCountryResponse>> ListAsync(
            AdminCountriesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCountriesResource(_sdk).ListAsync(req, ct);
        }

        public Task<IamModels.ModelCountryBlacklistResponse> GetDenyListAsync(
            AdminCountriesGetDenyListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCountriesResource(_sdk).GetDenyListAsync(req, ct);
        }

        public Task UpdateDenyListAsync(
            AdminCountriesUpdateDenyListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCountriesResource(_sdk).UpdateDenyListAsync(req, ct);
        }

    }


    public class IamStudioDomainsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal IamStudioDomainsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public IamStudioDomainsAdminAccessor Admin
        {
            get { return new IamStudioDomainsAdminAccessor(_sdk); }
        }

    }

    public class IamStudioDomainsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal IamStudioDomainsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<IamModels.AccountcommonStudioDomainsResponse> ListAsync(
            AdminStudioDomainsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStudioDomainsResource(_sdk).ListAsync(req, ct);
        }

        public Task<IamModels.AccountcommonStudioDomainResponse> CreateAsync(
            AdminStudioDomainsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStudioDomainsResource(_sdk).CreateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminStudioDomainsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStudioDomainsResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<IamModels.AccountcommonStudioDomainResponse> VerifyAsync(
            AdminStudioDomainsVerifyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStudioDomainsResource(_sdk).VerifyAsync(req, ct);
        }

    }


    public class IamInputValidationsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal IamInputValidationsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public IamInputValidationsAdminAccessor Admin
        {
            get { return new IamInputValidationsAdminAccessor(_sdk); }
        }

        public Task<IamModels.ModelInputValidationsPublicResponse> ListByNamespaceAsync(
            InputValidationsListByNamespaceRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new InputValidationsResource(_sdk).ListByNamespaceAsync(req, ct);
        }

        public Task<IamModels.ModelInputValidationConfigVersion> GetByFieldAsync(
            InputValidationsGetByFieldRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new InputValidationsResource(_sdk).GetByFieldAsync(req, ct);
        }

    }

    public class IamInputValidationsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal IamInputValidationsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<IamModels.ModelInputValidationsResponse> ListByNamespaceAsync(
            AdminInputValidationsListByNamespaceRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminInputValidationsResource(_sdk).ListByNamespaceAsync(req, ct);
        }

        public Task UpdateByNamespaceAsync(
            AdminInputValidationsUpdateByNamespaceRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminInputValidationsResource(_sdk).UpdateByNamespaceAsync(req, ct);
        }

        public Task ResetByNamespaceAsync(
            AdminInputValidationsResetByNamespaceRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminInputValidationsResource(_sdk).ResetByNamespaceAsync(req, ct);
        }

    }


    public class IamAllowListAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal IamAllowListAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public IamAllowListAdminAccessor Admin
        {
            get { return new IamAllowListAdminAccessor(_sdk); }
        }

    }

    public class IamAllowListAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal IamAllowListAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<IamModels.ModelLoginAllowlistResponse> GetAsync(
            AdminAllowListGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAllowListResource(_sdk).GetAsync(req, ct);
        }

        public Task UpdateAsync(
            AdminAllowListUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAllowListResource(_sdk).UpdateAsync(req, ct);
        }

    }


    public class IamPlatformCredentialsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal IamPlatformCredentialsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public IamPlatformCredentialsAdminAccessor Admin
        {
            get { return new IamPlatformCredentialsAdminAccessor(_sdk); }
        }

        public Task<List<IamModels.ModelPublicThirdPartyPlatformInfo>> ListActiveOidcAsync(
            PlatformCredentialsListActiveOidcRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new PlatformCredentialsResource(_sdk).ListActiveOidcAsync(req, ct);
        }

        public Task<List<IamModels.ModelPublicThirdPartyPlatformInfo>> ListOidcAsync(
            PlatformCredentialsListOidcRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new PlatformCredentialsResource(_sdk).ListOidcAsync(req, ct);
        }

    }

    public class IamPlatformCredentialsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal IamPlatformCredentialsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<List<IamModels.ModelThirdPartyLoginPlatformCredentialResponse>> ListAsync(
            AdminPlatformCredentialsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPlatformCredentialsResource(_sdk).ListAsync(req, ct);
        }

        public Task<List<IamModels.ModelThirdPartyLoginPlatformCredentialResponse>> ListActiveAsync(
            AdminPlatformCredentialsListActiveRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPlatformCredentialsResource(_sdk).ListActiveAsync(req, ct);
        }

        public Task<IamModels.ModelThirdPartyLoginPlatformCredentialResponse> GetAsync(
            AdminPlatformCredentialsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPlatformCredentialsResource(_sdk).GetAsync(req, ct);
        }

        public Task<IamModels.ModelThirdPartyLoginPlatformCredentialResponse> CreateAsync(
            AdminPlatformCredentialsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPlatformCredentialsResource(_sdk).CreateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminPlatformCredentialsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPlatformCredentialsResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<IamModels.ModelThirdPartyLoginPlatformCredentialResponse> UpdateAsync(
            AdminPlatformCredentialsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPlatformCredentialsResource(_sdk).UpdateAsync(req, ct);
        }

        public Task<IamModels.ModelPlatformDomainResponse> SetDomainAsync(
            AdminPlatformCredentialsSetDomainRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPlatformCredentialsResource(_sdk).SetDomainAsync(req, ct);
        }

        public Task DeleteDomainAsync(
            AdminPlatformCredentialsDeleteDomainRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPlatformCredentialsResource(_sdk).DeleteDomainAsync(req, ct);
        }

        public Task<IamModels.ModelPlatformDomainResponse> UpdateDomainAsync(
            AdminPlatformCredentialsUpdateDomainRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPlatformCredentialsResource(_sdk).UpdateDomainAsync(req, ct);
        }

        public Task<IamModels.ModelCheckAvailabilityResponse> CheckAvailabilityAsync(
            AdminPlatformCredentialsCheckAvailabilityRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPlatformCredentialsResource(_sdk).CheckAvailabilityAsync(req, ct);
        }

        public Task<IamModels.ModelPlatformDefaultsResponse> GetDefaultsAsync(
            AdminPlatformCredentialsGetDefaultsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPlatformCredentialsResource(_sdk).GetDefaultsAsync(req, ct);
        }

    }


    public class IamSsoCredentialsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal IamSsoCredentialsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public IamSsoCredentialsAdminAccessor Admin
        {
            get { return new IamSsoCredentialsAdminAccessor(_sdk); }
        }

    }

    public class IamSsoCredentialsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal IamSsoCredentialsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<List<IamModels.ModelSSOPlatformCredentialResponse>> ListAsync(
            AdminSsoCredentialsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSsoCredentialsResource(_sdk).ListAsync(req, ct);
        }

        public Task<IamModels.ModelSSOPlatformCredentialResponse> GetAsync(
            AdminSsoCredentialsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSsoCredentialsResource(_sdk).GetAsync(req, ct);
        }

        public Task<IamModels.ModelSSOPlatformCredentialResponse> CreateAsync(
            AdminSsoCredentialsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSsoCredentialsResource(_sdk).CreateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminSsoCredentialsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSsoCredentialsResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<IamModels.ModelSSOPlatformCredentialResponse> UpdateAsync(
            AdminSsoCredentialsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSsoCredentialsResource(_sdk).UpdateAsync(req, ct);
        }

    }


    public class IamProfileUpdateStrategiesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal IamProfileUpdateStrategiesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public IamProfileUpdateStrategiesAdminAccessor Admin
        {
            get { return new IamProfileUpdateStrategiesAdminAccessor(_sdk); }
        }

        public Task<IamModels.ModelGetProfileUpdateStrategyConfigResponse> ListAsync(
            ProfileUpdateStrategiesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ProfileUpdateStrategiesResource(_sdk).ListAsync(req, ct);
        }

    }

    public class IamProfileUpdateStrategiesAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal IamProfileUpdateStrategiesAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<IamModels.ModelGetProfileUpdateStrategyConfigResponse> ListAsync(
            AdminProfileUpdateStrategiesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminProfileUpdateStrategiesResource(_sdk).ListAsync(req, ct);
        }

        public Task<IamModels.ModelSimpleProfileUpdateStrategyConfigs> UpdateAsync(
            AdminProfileUpdateStrategiesUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminProfileUpdateStrategiesResource(_sdk).UpdateAsync(req, ct);
        }

    }


    public class IamRoleOverrideAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal IamRoleOverrideAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public IamRoleOverrideAdminAccessor Admin
        {
            get { return new IamRoleOverrideAdminAccessor(_sdk); }
        }

    }

    public class IamRoleOverrideAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal IamRoleOverrideAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<IamModels.ModelRoleOverrideResponse> GetAsync(
            AdminRoleOverrideGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRoleOverrideResource(_sdk).GetAsync(req, ct);
        }

        public Task<IamModels.ModelRoleOverrideResponse> UpdateAsync(
            AdminRoleOverrideUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRoleOverrideResource(_sdk).UpdateAsync(req, ct);
        }

        public Task<IamModels.ModelRoleOverrideSourceResponse> GetSourceAsync(
            AdminRoleOverrideGetSourceRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRoleOverrideResource(_sdk).GetSourceAsync(req, ct);
        }

        public Task<IamModels.ModelRoleOverrideResponse> UpdateStatusAsync(
            AdminRoleOverrideUpdateStatusRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRoleOverrideResource(_sdk).UpdateStatusAsync(req, ct);
        }

        public Task<IamModels.ModelRolePermissionResponse> GetPermissionsAsync(
            AdminRoleOverrideGetPermissionsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRoleOverrideResource(_sdk).GetPermissionsAsync(req, ct);
        }

    }


    public class IamRolesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal IamRolesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public IamRolesAdminAccessor Admin
        {
            get { return new IamRolesAdminAccessor(_sdk); }
        }

        public Task<IamModels.ModelRoleNamesResponse> ListAsync(
            RolesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new RolesResource(_sdk).ListAsync(req, ct);
        }

        public Task<IamModels.ModelRoleResponseV1> GetAsync(
            RolesGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new RolesResource(_sdk).GetAsync(req, ct);
        }

    }

    public class IamRolesAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal IamRolesAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        [System.Obsolete("Deprecated: use ListAssignedUsersAsync() instead. This is API v3, an older version kept for compatibility.")]
        public Task<IamModels.ModelGetUsersResponseWithPagination> ListAssignedUsersV3Async(
            AdminRolesListAssignedUsersV3Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRolesResource(_sdk).ListAssignedUsersV3Async(req, ct);
        }

        [System.Obsolete("Deprecated: use ListAsync() instead. This is API v3, an older version kept for compatibility.")]
        public Task<IamModels.ModelRoleResponseWithManagersAndPagination> ListV3Async(
            AdminRolesListV3Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRolesResource(_sdk).ListV3Async(req, ct);
        }

        [System.Obsolete("Deprecated: use CreateAsync() instead. This is API v3, an older version kept for compatibility.")]
        public Task<IamModels.AccountcommonRole> CreateV3Async(
            AdminRolesCreateV3Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRolesResource(_sdk).CreateV3Async(req, ct);
        }

        [System.Obsolete("Deprecated: use GetAsync() instead. This is API v3, an older version kept for compatibility.")]
        public Task<IamModels.ModelRoleResponse> GetV3Async(
            AdminRolesGetV3Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRolesResource(_sdk).GetV3Async(req, ct);
        }

        [System.Obsolete("Deprecated: use DeleteAsync() instead. This is API v3, an older version kept for compatibility.")]
        public Task DeleteV3Async(
            AdminRolesDeleteV3Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRolesResource(_sdk).DeleteV3Async(req, ct);
        }

        [System.Obsolete("Deprecated: use UpdateAsync() instead. This is API v3, an older version kept for compatibility.")]
        public Task<IamModels.ModelRoleResponse> UpdateV3Async(
            AdminRolesUpdateV3Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRolesResource(_sdk).UpdateV3Async(req, ct);
        }

        public Task<IamModels.ModelRoleAdminStatusResponse> GetAdminStatusAsync(
            AdminRolesGetAdminStatusRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRolesResource(_sdk).GetAdminStatusAsync(req, ct);
        }

        public Task UpdateAdminStatusAsync(
            AdminRolesUpdateAdminStatusRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRolesResource(_sdk).UpdateAdminStatusAsync(req, ct);
        }

        public Task RemoveAdminStatusAsync(
            AdminRolesRemoveAdminStatusRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRolesResource(_sdk).RemoveAdminStatusAsync(req, ct);
        }

        public Task<IamModels.ModelRoleManagersResponses> ListManagersAsync(
            AdminRolesListManagersRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRolesResource(_sdk).ListManagersAsync(req, ct);
        }

        public Task<IamModels.ModelRoleMembersResponse> ListMembersAsync(
            AdminRolesListMembersRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRolesResource(_sdk).ListMembersAsync(req, ct);
        }

        [System.Obsolete("Deprecated: use UpdatePermissionsAsync() instead. This is API v3, an older version kept for compatibility.")]
        public Task UpdatePermissionsV3Async(
            AdminRolesUpdatePermissionsV3Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRolesResource(_sdk).UpdatePermissionsV3Async(req, ct);
        }

        [System.Obsolete("Deprecated: use AddPermissionsAsync() instead. This is API v3, an older version kept for compatibility.")]
        public Task AddPermissionsV3Async(
            AdminRolesAddPermissionsV3Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRolesResource(_sdk).AddPermissionsV3Async(req, ct);
        }

        [System.Obsolete("Deprecated: use RemovePermissionsAsync() instead. This is API v3, an older version kept for compatibility.")]
        public Task RemovePermissionsV3Async(
            AdminRolesRemovePermissionsV3Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRolesResource(_sdk).RemovePermissionsV3Async(req, ct);
        }

        public Task RemovePermissionAsync(
            AdminRolesRemovePermissionRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRolesResource(_sdk).RemovePermissionAsync(req, ct);
        }

        public Task<IamModels.ModelListRoleV4Response> ListAsync(
            AdminRolesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRolesResource(_sdk).ListAsync(req, ct);
        }

        public Task<IamModels.ModelRoleV4Response> CreateAsync(
            AdminRolesCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRolesResource(_sdk).CreateAsync(req, ct);
        }

        public Task<IamModels.ModelRoleV4Response> GetAsync(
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

        public Task<IamModels.ModelRoleV4Response> UpdateAsync(
            AdminRolesUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRolesResource(_sdk).UpdateAsync(req, ct);
        }

        public Task<IamModels.ModelRoleV4Response> UpdatePermissionsAsync(
            AdminRolesUpdatePermissionsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRolesResource(_sdk).UpdatePermissionsAsync(req, ct);
        }

        public Task<IamModels.ModelRoleV4Response> AddPermissionsAsync(
            AdminRolesAddPermissionsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRolesResource(_sdk).AddPermissionsAsync(req, ct);
        }

        public Task RemovePermissionsAsync(
            AdminRolesRemovePermissionsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRolesResource(_sdk).RemovePermissionsAsync(req, ct);
        }

        public Task<IamModels.ModelListAssignedUsersV4Response> ListAssignedUsersAsync(
            AdminRolesListAssignedUsersRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRolesResource(_sdk).ListAssignedUsersAsync(req, ct);
        }

        public Task<IamModels.ModelAssignedUserV4Response> AssignUserAsync(
            AdminRolesAssignUserRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRolesResource(_sdk).AssignUserAsync(req, ct);
        }

        public Task RevokeUsersAsync(
            AdminRolesRevokeUsersRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRolesResource(_sdk).RevokeUsersAsync(req, ct);
        }

    }


    public class IamStudioSsoDomainsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal IamStudioSsoDomainsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public IamStudioSsoDomainsAdminAccessor Admin
        {
            get { return new IamStudioSsoDomainsAdminAccessor(_sdk); }
        }

    }

    public class IamStudioSsoDomainsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal IamStudioSsoDomainsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<IamModels.AccountcommonStudioSSODomainsResponse> ListAsync(
            AdminStudioSsoDomainsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStudioSsoDomainsResource(_sdk).ListAsync(req, ct);
        }

        public Task<IamModels.AccountcommonStudioSSODomainResponse> CreateAsync(
            AdminStudioSsoDomainsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStudioSsoDomainsResource(_sdk).CreateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminStudioSsoDomainsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStudioSsoDomainsResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<IamModels.AccountcommonStudioSSODomainResponse> UpdateAsync(
            AdminStudioSsoDomainsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStudioSsoDomainsResource(_sdk).UpdateAsync(req, ct);
        }

    }


    public class IamTagsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal IamTagsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public IamTagsAdminAccessor Admin
        {
            get { return new IamTagsAdminAccessor(_sdk); }
        }

    }

    public class IamTagsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal IamTagsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<IamModels.AccountcommonTagsGetResponse> ListAsync(
            AdminTagsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTagsResource(_sdk).ListAsync(req, ct);
        }

        public Task<IamModels.AccountcommonTagResponse> CreateAsync(
            AdminTagsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTagsResource(_sdk).CreateAsync(req, ct);
        }

        public Task<IamModels.AccountcommonTagResponse> UpdateAsync(
            AdminTagsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTagsResource(_sdk).UpdateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminTagsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTagsResource(_sdk).DeleteAsync(req, ct);
        }

    }


    public class IamSsoAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal IamSsoAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<string> AuthenticateWithSamlAsync(
            SsoAuthenticateWithSamlRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new SsoResource(_sdk).AuthenticateWithSamlAsync(req, ct);
        }

        public Task LoginClientAsync(
            SsoLoginClientRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new SsoResource(_sdk).LoginClientAsync(req, ct);
        }

        public Task LogoutClientAsync(
            SsoLogoutClientRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new SsoResource(_sdk).LogoutClientAsync(req, ct);
        }

    }


    public class IamDevicesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal IamDevicesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public IamDevicesAdminAccessor Admin
        {
            get { return new IamDevicesAdminAccessor(_sdk); }
        }

    }

    public class IamDevicesAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal IamDevicesAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<IamModels.ModelDevicesResponse> ListAsync(
            AdminDevicesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminDevicesResource(_sdk).ListAsync(req, ct);
        }

        public Task<IamModels.ModelDeviceBannedResponse> ListBannedAllAsync(
            AdminDevicesListBannedAllRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminDevicesResource(_sdk).ListBannedAllAsync(req, ct);
        }

        public Task<IamModels.ModelDeviceBansResponse> ListBannedUserAsync(
            AdminDevicesListBannedUserRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminDevicesResource(_sdk).ListBannedUserAsync(req, ct);
        }

        public Task BanAsync(
            AdminDevicesBanRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminDevicesResource(_sdk).BanAsync(req, ct);
        }

        public Task<IamModels.ModelDeviceBanResponse> GetBannedAsync(
            AdminDevicesGetBannedRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminDevicesResource(_sdk).GetBannedAsync(req, ct);
        }

        public Task UpdateBannedAsync(
            AdminDevicesUpdateBannedRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminDevicesResource(_sdk).UpdateBannedAsync(req, ct);
        }

        public Task GenerateReportAsync(
            AdminDevicesGenerateReportRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminDevicesResource(_sdk).GenerateReportAsync(req, ct);
        }

        public Task<IamModels.ModelDeviceTypesResponse> ListTypesAsync(
            AdminDevicesListTypesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminDevicesResource(_sdk).ListTypesAsync(req, ct);
        }

        public Task<IamModels.ModelDeviceBansResponse> ListBannedAsync(
            AdminDevicesListBannedRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminDevicesResource(_sdk).ListBannedAsync(req, ct);
        }

        public Task UnbanAsync(
            AdminDevicesUnbanRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminDevicesResource(_sdk).UnbanAsync(req, ct);
        }

        public Task<IamModels.ModelDeviceUsersResponse> ListUsersAsync(
            AdminDevicesListUsersRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminDevicesResource(_sdk).ListUsersAsync(req, ct);
        }

    }


    public class IamUserMfaAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal IamUserMfaAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public IamUserMfaAdminAccessor Admin
        {
            get { return new IamUserMfaAdminAccessor(_sdk); }
        }

        public Task DisableMyAuthenticatorAsync(
            UserMfaDisableMyAuthenticatorRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserMfaResource(_sdk).DisableMyAuthenticatorAsync(req, ct);
        }

        public Task EnableMyAuthenticatorAsync(
            UserMfaEnableMyAuthenticatorRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserMfaResource(_sdk).EnableMyAuthenticatorAsync(req, ct);
        }

        public Task<IamModels.ModelAuthenticatorKeyResponse> GenerateMyAuthenticatorKeyAsync(
            UserMfaGenerateMyAuthenticatorKeyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserMfaResource(_sdk).GenerateMyAuthenticatorKeyAsync(req, ct);
        }

        public Task DisableMyBackupCodesAsync(
            UserMfaDisableMyBackupCodesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserMfaResource(_sdk).DisableMyBackupCodesAsync(req, ct);
        }

        public Task ListMyBackupCodesAsync(
            UserMfaListMyBackupCodesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserMfaResource(_sdk).ListMyBackupCodesAsync(req, ct);
        }

        public Task GenerateMyBackupCodesAsync(
            UserMfaGenerateMyBackupCodesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserMfaResource(_sdk).GenerateMyBackupCodesAsync(req, ct);
        }

        public Task EnableMyBackupCodesAsync(
            UserMfaEnableMyBackupCodesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserMfaResource(_sdk).EnableMyBackupCodesAsync(req, ct);
        }

        public Task<IamModels.ModelUserMFATokenResponse> VerifyMyChallengeAsync(
            UserMfaVerifyMyChallengeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserMfaResource(_sdk).VerifyMyChallengeAsync(req, ct);
        }

        public Task SendMyMfaEmailAsync(
            UserMfaSendMyMfaEmailRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserMfaResource(_sdk).SendMyMfaEmailAsync(req, ct);
        }

        public Task DisableMyEmailAsync(
            UserMfaDisableMyEmailRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserMfaResource(_sdk).DisableMyEmailAsync(req, ct);
        }

        public Task EnableMyEmailAsync(
            UserMfaEnableMyEmailRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserMfaResource(_sdk).EnableMyEmailAsync(req, ct);
        }

        public Task<IamModels.ModelEnabledFactorsResponse> ListMyEnabledAsync(
            UserMfaListMyEnabledRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserMfaResource(_sdk).ListMyEnabledAsync(req, ct);
        }

        public Task SetMyDefaultAsync(
            UserMfaSetMyDefaultRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserMfaResource(_sdk).SetMyDefaultAsync(req, ct);
        }

        public Task<IamModels.ModelUserMFAStatusResponse> GetMyStatusAsync(
            UserMfaGetMyStatusRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new UserMfaResource(_sdk).GetMyStatusAsync(req, ct);
        }

    }

    public class IamUserMfaAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal IamUserMfaAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task DisableAsync(
            AdminUserMfaDisableRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserMfaResource(_sdk).DisableAsync(req, ct);
        }

        public Task DisableMyAuthenticatorAsync(
            AdminUserMfaDisableMyAuthenticatorRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserMfaResource(_sdk).DisableMyAuthenticatorAsync(req, ct);
        }

        public Task EnableMyAuthenticatorAsync(
            AdminUserMfaEnableMyAuthenticatorRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserMfaResource(_sdk).EnableMyAuthenticatorAsync(req, ct);
        }

        public Task<IamModels.ModelAuthenticatorKeyResponse> GenerateMyAuthenticatorKeyAsync(
            AdminUserMfaGenerateMyAuthenticatorKeyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserMfaResource(_sdk).GenerateMyAuthenticatorKeyAsync(req, ct);
        }

        public Task DisableMyBackupCodesAsync(
            AdminUserMfaDisableMyBackupCodesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserMfaResource(_sdk).DisableMyBackupCodesAsync(req, ct);
        }

        public Task ListMyBackupCodesAsync(
            AdminUserMfaListMyBackupCodesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserMfaResource(_sdk).ListMyBackupCodesAsync(req, ct);
        }

        public Task GenerateMyBackupCodesAsync(
            AdminUserMfaGenerateMyBackupCodesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserMfaResource(_sdk).GenerateMyBackupCodesAsync(req, ct);
        }

        public Task EnableMyBackupCodesAsync(
            AdminUserMfaEnableMyBackupCodesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserMfaResource(_sdk).EnableMyBackupCodesAsync(req, ct);
        }

        public Task<IamModels.ModelUserMFATokenResponse> VerifyMyChallengeAsync(
            AdminUserMfaVerifyMyChallengeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserMfaResource(_sdk).VerifyMyChallengeAsync(req, ct);
        }

        public Task SendMyMfaEmailAsync(
            AdminUserMfaSendMyMfaEmailRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserMfaResource(_sdk).SendMyMfaEmailAsync(req, ct);
        }

        public Task DisableMyEmailAsync(
            AdminUserMfaDisableMyEmailRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserMfaResource(_sdk).DisableMyEmailAsync(req, ct);
        }

        public Task EnableMyEmailAsync(
            AdminUserMfaEnableMyEmailRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserMfaResource(_sdk).EnableMyEmailAsync(req, ct);
        }

        public Task<IamModels.ModelEnabledFactorsResponse> ListMyEnabledAsync(
            AdminUserMfaListMyEnabledRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserMfaResource(_sdk).ListMyEnabledAsync(req, ct);
        }

        public Task SetDefaultAsync(
            AdminUserMfaSetDefaultRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserMfaResource(_sdk).SetDefaultAsync(req, ct);
        }

        public Task<IamModels.ModelUserMFAStatusResponse> GetMyStatusAsync(
            AdminUserMfaGetMyStatusRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminUserMfaResource(_sdk).GetMyStatusAsync(req, ct);
        }

    }


    public static class IamExtensions
    {
        public static Iam Iam(this IAccelByteInstance sdk)
        {
            sdk.RegisterService<Iam>((s) => new Iam(s));
            return sdk.Get<Iam>();
        }
    }
}