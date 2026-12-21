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




    // Oauth2GetAuthorizationServerMetadataByNamespaceRequest — OAuth Authorization Server Metadata
    // GET /iam/.well-known/oauth-authorization-server/{namespace}
    public class Oauth2GetAuthorizationServerMetadataByNamespaceRequest
    {
        // Optional
        public string Namespace { get; set; }

        public Oauth2GetAuthorizationServerMetadataByNamespaceRequest()
        {
        }
    }

    // Oauth2AuthenticateRequest — Authenticates a user account
    // POST /iam/v3/authenticate
    public class Oauth2AuthenticateRequest
    {
        // Required
        public string Password { get; }
        public string RequestId { get; }
        public string UserName { get; }

        // Optional
        public string Namespace { get; set; }
        public string ClientId { get; set; }
        public bool? ExtendExp { get; set; }
        public string RedirectUri { get; set; }

        public Oauth2AuthenticateRequest(string password, string requestId, string userName)
        {
            Password = password;
            RequestId = requestId;
            UserName = userName;
        }
    }

    // Oauth2AuthenticateWithLinkV3Request — Authenticates a user and links a platform account
    // POST /iam/v3/authenticateWithLink
    public class Oauth2AuthenticateWithLinkV3Request
    {
        // Required
        public string ClientId { get; }
        public string LinkingToken { get; }
        public string Password { get; }
        public string Username { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? ExtendExp { get; set; }

        public Oauth2AuthenticateWithLinkV3Request(string clientId, string linkingToken, string password, string username)
        {
            ClientId = clientId;
            LinkingToken = linkingToken;
            Password = password;
            Username = username;
        }
    }

    // Oauth2AuthenticateWithLinkForwardRequest — Authenticates a user and links a platform account with a redirect response
    // POST /iam/v3/authenticateWithLink/forward
    public class Oauth2AuthenticateWithLinkForwardRequest
    {
        // Required
        public string ClientId { get; }
        public string LinkingToken { get; }
        public string Password { get; }
        public string Username { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? ExtendExp { get; set; }

        public Oauth2AuthenticateWithLinkForwardRequest(string clientId, string linkingToken, string password, string username)
        {
            ClientId = clientId;
            LinkingToken = linkingToken;
            Password = password;
            Username = username;
        }
    }

    // Oauth2GenerateTokenForHeadlessAccountV3Request — Creates a headless account and returns a token
    // POST /iam/v3/headless/token
    public class Oauth2GenerateTokenForHeadlessAccountV3Request
    {
        // Required
        public string LinkingToken { get; }

        // Optional
        public string Namespace { get; set; }
        public string AdditionalData { get; set; }
        public bool? ExtendExp { get; set; }

        public Oauth2GenerateTokenForHeadlessAccountV3Request(string linkingToken)
        {
            LinkingToken = linkingToken;
        }
    }

    // Oauth2RequestOneTimeLinkingCodeRequest — Generates a one-time account linking code
    // POST /iam/v3/link/code/request
    public class Oauth2RequestOneTimeLinkingCodeRequest
    {
        // Required
        public string PlatformId { get; }

        // Optional
        public string Namespace { get; set; }
        public string RedirectUri { get; set; }
        public string State { get; set; }

        public Oauth2RequestOneTimeLinkingCodeRequest(string platformId)
        {
            PlatformId = platformId;
        }
    }

    // Oauth2ValidateOneTimeLinkingCodeRequest — Validates a one-time account linking code
    // POST /iam/v3/link/code/validate
    public class Oauth2ValidateOneTimeLinkingCodeRequest
    {
        // Required
        public string OneTimeLinkCode { get; }

        // Optional
        public string Namespace { get; set; }

        public Oauth2ValidateOneTimeLinkingCodeRequest(string oneTimeLinkCode)
        {
            OneTimeLinkCode = oneTimeLinkCode;
        }
    }

    // Oauth2ExchangeTokenWithLinkingCodeRequest — Issues a user token for a one-time linking code
    // POST /iam/v3/link/token/exchange
    public class Oauth2ExchangeTokenWithLinkingCodeRequest
    {
        // Required
        public string ClientId { get; }
        public string OneTimeLinkCode { get; }

        // Optional
        public string Namespace { get; set; }
        public string AdditionalData { get; set; }
        public bool? IsTransient { get; set; }

        public Oauth2ExchangeTokenWithLinkingCodeRequest(string clientId, string oneTimeLinkCode)
        {
            ClientId = clientId;
            OneTimeLinkCode = oneTimeLinkCode;
        }
    }

    // Oauth2GetCountryLocationRequest — Retrieves the country based on request location
    // GET /iam/v3/location/country
    public class Oauth2GetCountryLocationRequest
    {
        // Optional
        public string Namespace { get; set; }

        public Oauth2GetCountryLocationRequest()
        {
        }
    }

    // Oauth2LogoutRequest — Logs out the current user
    // POST /iam/v3/logout
    public class Oauth2LogoutRequest
    {
        // Optional
        public string Namespace { get; set; }

        public Oauth2LogoutRequest()
        {
        }
    }

    // Oauth2RequestTokenExchangeCodeRequest — Requests a code for cross-namespace token exchange
    // POST /iam/v3/namespace/{namespace}/token/request
    public class Oauth2RequestTokenExchangeCodeRequest
    {
        // Required
        public string ClientId { get; }

        // Optional
        public string Namespace { get; set; }
        public string CodeChallenge { get; set; }
        public string CodeChallengeMethod { get; set; }

        public Oauth2RequestTokenExchangeCodeRequest(string clientId)
        {
            ClientId = clientId;
        }
    }

    // Oauth2AuthorizeRequest — Starts the OAuth 2.0 authorization flow
    // GET /iam/v3/oauth/authorize
    public class Oauth2AuthorizeRequest
    {
        // Required
        public string ClientId { get; }
        public string ResponseType { get; }

        // Optional
        public string Namespace { get; set; }
        public string BlockedPlatformId { get; set; }
        public string CodeChallenge { get; set; }
        public string CodeChallengeMethod { get; set; }
        public bool? CreateHeadless { get; set; }
        public string IssuerNamespace { get; set; }
        public bool? LoginWebBased { get; set; }
        public string Nonce { get; set; }
        public string OneTimeLinkCode { get; set; }
        public string RedirectUri { get; set; }
        public string Scope { get; set; }
        public string State { get; set; }
        public string TargetAuthPage { get; set; }
        public bool? UseRedirectUriAsLoginUrlWhenLocked { get; set; }

        public Oauth2AuthorizeRequest(string clientId, string responseType)
        {
            ClientId = clientId;
            ResponseType = responseType;
        }
    }

    // Oauth2GetConsentDetailsRequest — OAuth2 consent details API
    // GET /iam/v3/oauth/consent
    public class Oauth2GetConsentDetailsRequest
    {
        // Required
        public string RequestId { get; }

        // Optional
        public string Namespace { get; set; }

        public Oauth2GetConsentDetailsRequest(string requestId)
        {
            RequestId = requestId;
        }
    }

    // Oauth2SubmitConsentRequest — OAuth2 consent decision API
    // POST /iam/v3/oauth/consent
    public class Oauth2SubmitConsentRequest
    {
        // Required
        public string Decision { get; }
        public string RequestId { get; }

        // Optional
        public string Namespace { get; set; }

        public Oauth2SubmitConsentRequest(string decision, string requestId)
        {
            Decision = decision;
            RequestId = requestId;
        }
    }

    // Oauth2CheckTokenRequest — Returns information about an access token
    // POST /iam/v3/oauth/introspect
    public class Oauth2CheckTokenRequest
    {
        // Required
        public string Token { get; }

        // Optional
        public string Namespace { get; set; }

        public Oauth2CheckTokenRequest(string token)
        {
            Token = token;
        }
    }

    // Oauth2GetJwksRequest — Retrieves the JSON Web Key Set for JWT verification
    // GET /iam/v3/oauth/jwks
    public class Oauth2GetJwksRequest
    {
        // Optional
        public string Namespace { get; set; }

        public Oauth2GetJwksRequest()
        {
        }
    }

    // Oauth2SendMfaCodeRequest — Sends a two-factor authentication code
    // POST /iam/v3/oauth/mfa/code
    public class Oauth2SendMfaCodeRequest
    {
        // Required
        public string ClientId { get; }
        public string Factor { get; }
        public string MfaToken { get; }

        // Optional
        public string Namespace { get; set; }

        public Oauth2SendMfaCodeRequest(string clientId, string factor, string mfaToken)
        {
            ClientId = clientId;
            Factor = factor;
            MfaToken = mfaToken;
        }
    }

    // Oauth2ChangeMfaMethodRequest — Updates the active 2FA method
    // POST /iam/v3/oauth/mfa/factor/change
    public class Oauth2ChangeMfaMethodRequest
    {
        // Required
        public string Factor { get; }
        public string MfaToken { get; }

        // Optional
        public string Namespace { get; set; }

        public Oauth2ChangeMfaMethodRequest(string factor, string mfaToken)
        {
            Factor = factor;
            MfaToken = mfaToken;
        }
    }

    // Oauth2VerifyMfaCodeV3Request — Verifies a 2FA code
    // POST /iam/v3/oauth/mfa/verify
    public class Oauth2VerifyMfaCodeV3Request
    {
        // Required
        public string Code { get; }
        public string Factor { get; }
        public string MfaToken { get; }
        public bool RememberDevice { get; }

        // Optional
        public string Namespace { get; set; }

        public Oauth2VerifyMfaCodeV3Request(string code, string factor, string mfaToken, bool rememberDevice)
        {
            Code = code;
            Factor = factor;
            MfaToken = mfaToken;
            RememberDevice = rememberDevice;
        }
    }

    // Oauth2VerifyMfaCodeForwardRequest — Verifies a 2FA code with redirect on result
    // POST /iam/v3/oauth/mfa/verify/forward
    public class Oauth2VerifyMfaCodeForwardRequest
    {
        // Required
        public string ClientId { get; }
        public string Code { get; }
        public string Factor { get; }
        public string MfaToken { get; }

        // Optional
        public string Namespace { get; set; }
        public string DefaultFactor { get; set; }
        public string Factors { get; set; }
        public bool? RememberDevice { get; set; }

        public Oauth2VerifyMfaCodeForwardRequest(string clientId, string code, string factor, string mfaToken)
        {
            ClientId = clientId;
            Code = code;
            Factor = factor;
            MfaToken = mfaToken;
        }
    }

    // Oauth2RegisterDynamicClientByNamespaceRequest — [Dynamic client register] Register Client
    // POST /iam/v3/oauth/namespace/{namespace}/register
    public class Oauth2RegisterDynamicClientByNamespaceRequest
    {
        // Required
        public IamModels.OauthmodelClientRegistrationRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public Oauth2RegisterDynamicClientByNamespaceRequest(IamModels.OauthmodelClientRegistrationRequest body)
        {
            Body = body;
        }
    }

    // Oauth2GetPlatformTokenRequest — Retrieves a third-party platform token for a user
    // GET /iam/v3/oauth/namespaces/{namespace}/users/{userId}/platforms/{platformId}/platformToken
    public class Oauth2GetPlatformTokenRequest
    {
        // Required
        public string PlatformId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public Oauth2GetPlatformTokenRequest(string platformId, string userId)
        {
            PlatformId = platformId;
            UserId = userId;
        }
    }

    // Oauth2AuthorizePlatformRequest — Generates a URL to request an auth code from a third-party platform
    // GET /iam/v3/oauth/platforms/{platformId}/authorize
    public class Oauth2AuthorizePlatformRequest
    {
        // Required
        public string PlatformId { get; }
        public string RequestId { get; }

        // Optional
        public string Namespace { get; set; }
        public string ClientId { get; set; }
        public string RedirectUri { get; set; }

        public Oauth2AuthorizePlatformRequest(string platformId, string requestId)
        {
            PlatformId = platformId;
            RequestId = requestId;
        }
    }

    // Oauth2GrantByPlatformV3Request — Grants an access token using a third-party platform token
    // POST /iam/v3/oauth/platforms/{platformId}/token
    public class Oauth2GrantByPlatformV3Request
    {
        // Required
        public string PlatformId { get; }

        // Optional
        public string Namespace { get; set; }
        public string AdditionalData { get; set; }
        public string AppId { get; set; }
        public string ClientId { get; set; }
        public string CodeVerifier { get; set; }
        public bool? CreateHeadless { get; set; }
        public string DeviceId { get; set; }
        public string MacAddress { get; set; }
        public string PlatformToken { get; set; }
        public string RedirectUri { get; set; }
        public double? ServiceLabel { get; set; }
        public bool? SkipSetCookie { get; set; }

        public Oauth2GrantByPlatformV3Request(string platformId)
        {
            PlatformId = platformId;
        }
    }

    // Oauth2ListRevocationsRequest — Retrieves the token and user revocation list
    // GET /iam/v3/oauth/revocationlist
    public class Oauth2ListRevocationsRequest
    {
        // Optional
        public string Namespace { get; set; }

        public Oauth2ListRevocationsRequest()
        {
        }
    }

    // Oauth2RevokeTokenRequest — Revokes an access or refresh token
    // POST /iam/v3/oauth/revoke
    public class Oauth2RevokeTokenRequest
    {
        // Required
        public string Token { get; }

        // Optional
        public string Namespace { get; set; }

        public Oauth2RevokeTokenRequest(string token)
        {
            Token = token;
        }
    }

    // Oauth2LoginSimultaneousV3Request — Authenticates on two platforms simultaneously
    // POST /iam/v3/oauth/simultaneousLogin
    public class Oauth2LoginSimultaneousV3Request
    {
        // Required
        public string NativePlatform { get; }
        public string NativePlatformTicket { get; }

        // Optional
        public string Namespace { get; set; }
        public string AppId { get; set; }
        public string SimultaneousPlatform { get; set; }
        public string SimultaneousTicket { get; set; }

        public Oauth2LoginSimultaneousV3Request(string nativePlatform, string nativePlatformTicket)
        {
            NativePlatform = nativePlatform;
            NativePlatformTicket = nativePlatformTicket;
        }
    }

    // Oauth2GrantTokenV3Request — Generates an OAuth2 access token
    // POST /iam/v3/oauth/token
    public class Oauth2GrantTokenV3Request
    {
        // Required
        public string GrantType { get; }

        // Optional
        public string Namespace { get; set; }
        public string AdditionalData { get; set; }
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
        public string Code { get; set; }
        public string CodeVerifier { get; set; }
        public string ExtendNamespace { get; set; }
        public bool? ExtendExp { get; set; }
        public string Password { get; set; }
        public string RedirectUri { get; set; }
        public string RefreshToken { get; set; }
        public string Scope { get; set; }
        public string Username { get; set; }

        public Oauth2GrantTokenV3Request(string grantType)
        {
            GrantType = grantType;
        }
    }

    // Oauth2VerifyTokenRequest — Verifies an OAuth2 token
    // POST /iam/v3/oauth/verify
    public class Oauth2VerifyTokenRequest
    {
        // Required
        public string Token { get; }

        // Optional
        public string Namespace { get; set; }

        public Oauth2VerifyTokenRequest(string token)
        {
            Token = token;
        }
    }

    // Oauth2AuthenticatePlatformRequest — Authenticates a user via a third-party platform
    // GET /iam/v3/platforms/{platformId}/authenticate
    public class Oauth2AuthenticatePlatformRequest
    {
        // Required
        public string PlatformId { get; }
        public string State { get; }

        // Optional
        public string Namespace { get; set; }
        public string Code { get; set; }
        public string Error { get; set; }
        public string OpenidAssocHandle { get; set; }
        public string OpenidClaimedId { get; set; }
        public string OpenidIdentity { get; set; }
        public string OpenidMode { get; set; }
        public string OpenidNs { get; set; }
        public string OpenidOpEndpoint { get; set; }
        public string OpenidResponseNonce { get; set; }
        public string OpenidReturnTo { get; set; }
        public string OpenidSig { get; set; }
        public string OpenidSigned { get; set; }

        public Oauth2AuthenticatePlatformRequest(string platformId, string state)
        {
            PlatformId = platformId;
            State = state;
        }
    }

    // Oauth2VerifyPlatformTokenRequest — Verifies a third-party platform token
    // POST /iam/v3/platforms/{platformId}/token/verify
    public class Oauth2VerifyPlatformTokenRequest
    {
        // Required
        public string PlatformId { get; }
        public string PlatformToken { get; }

        // Optional
        public string Namespace { get; set; }
        public string AppId { get; set; }

        public Oauth2VerifyPlatformTokenRequest(string platformId, string platformToken)
        {
            PlatformId = platformId;
            PlatformToken = platformToken;
        }
    }

    // Oauth2ExchangeTokenV3Request — Generates a target token by exchanging a code
    // POST /iam/v3/token/exchange
    public class Oauth2ExchangeTokenV3Request
    {
        // Required
        public string Code { get; }

        // Optional
        public string Namespace { get; set; }
        public string AdditionalData { get; set; }

        public Oauth2ExchangeTokenV3Request(string code)
        {
            Code = code;
        }
    }

    // Oauth2HandleWebUpgradeForwardRequest — Handles the forward redirect for account upgrade
    // POST /iam/v3/upgrade/forward
    public class Oauth2HandleWebUpgradeForwardRequest
    {
        // Required
        public string UpgradeSuccessToken { get; }

        // Optional
        public string Namespace { get; set; }
        public string ClientId { get; set; }

        public Oauth2HandleWebUpgradeForwardRequest(string upgradeSuccessToken)
        {
            UpgradeSuccessToken = upgradeSuccessToken;
        }
    }

    // Oauth2AuthenticateWithLinkRequest — Authenticates a user and links a platform account
    // POST /iam/v4/oauth/authenticateWithLink
    public class Oauth2AuthenticateWithLinkRequest
    {
        // Required
        public string ClientId { get; }
        public string LinkingToken { get; }
        public string Password { get; }
        public string Username { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? ExtendExp { get; set; }

        public Oauth2AuthenticateWithLinkRequest(string clientId, string linkingToken, string password, string username)
        {
            ClientId = clientId;
            LinkingToken = linkingToken;
            Password = password;
            Username = username;
        }
    }

    // Oauth2AuthenticateWithLinkResult — Ok on a 200, Accepted (the login-queue ticket) on a 202.
    public class Oauth2AuthenticateWithLinkResult
    {
        public IamModels.OauthmodelTokenResponse Ok { get; set; }
        public IamModels.OauthmodelLoginQueueTicketResponse Accepted { get; set; }
    }

    // Oauth2GenerateTokenForHeadlessAccountRequest — Creates a headless account after platform authentication and returns a token
    // POST /iam/v4/oauth/headless/token
    public class Oauth2GenerateTokenForHeadlessAccountRequest
    {
        // Required
        public string LinkingToken { get; }

        // Optional
        public string Namespace { get; set; }
        public string AdditionalData { get; set; }
        public bool? ExtendExp { get; set; }

        public Oauth2GenerateTokenForHeadlessAccountRequest(string linkingToken)
        {
            LinkingToken = linkingToken;
        }
    }

    // Oauth2GenerateTokenForHeadlessAccountResult — Ok on a 200, Accepted (the login-queue ticket) on a 202.
    public class Oauth2GenerateTokenForHeadlessAccountResult
    {
        public IamModels.OauthmodelTokenResponse Ok { get; set; }
        public IamModels.OauthmodelLoginQueueTicketResponse Accepted { get; set; }
    }

    // Oauth2VerifyMfaCodeRequest — Verifies a 2FA code during login
    // POST /iam/v4/oauth/mfa/verify
    public class Oauth2VerifyMfaCodeRequest
    {
        // Required
        public string Code { get; }
        public string Factor { get; }
        public string MfaToken { get; }
        public bool RememberDevice { get; }

        // Optional
        public string Namespace { get; set; }

        public Oauth2VerifyMfaCodeRequest(string code, string factor, string mfaToken, bool rememberDevice)
        {
            Code = code;
            Factor = factor;
            MfaToken = mfaToken;
            RememberDevice = rememberDevice;
        }
    }

    // Oauth2VerifyMfaCodeResult — Ok on a 200, Accepted (the login-queue ticket) on a 202.
    public class Oauth2VerifyMfaCodeResult
    {
        public IamModels.OauthmodelTokenResponse Ok { get; set; }
        public IamModels.OauthmodelLoginQueueTicketResponse Accepted { get; set; }
    }

    // Oauth2GrantByPlatformRequest — Generates an OAuth2 access token using a third-party platform credential
    // POST /iam/v4/oauth/platforms/{platformId}/token
    public class Oauth2GrantByPlatformRequest
    {
        // Required
        public string PlatformId { get; }

        // Optional
        public string Namespace { get; set; }
        public string CodeChallenge { get; set; }
        public string CodeChallengeMethod { get; set; }
        public string AdditionalData { get; set; }
        public string AppId { get; set; }
        public string ClientId { get; set; }
        public string CodeVerifier { get; set; }
        public bool? CreateHeadless { get; set; }
        public string DeviceId { get; set; }
        public string MacAddress { get; set; }
        public string PlatformToken { get; set; }
        public string RedirectUri { get; set; }
        public double? ServiceLabel { get; set; }
        public bool? SkipSetCookie { get; set; }

        public Oauth2GrantByPlatformRequest(string platformId)
        {
            PlatformId = platformId;
        }
    }

    // Oauth2GrantByPlatformResult — Ok on a 200, Accepted (the login-queue ticket) on a 202.
    public class Oauth2GrantByPlatformResult
    {
        public IamModels.OauthmodelTokenResponse Ok { get; set; }
        public IamModels.OauthmodelLoginQueueTicketResponse Accepted { get; set; }
    }

    // Oauth2LoginSimultaneousRequest — Authenticates using simultaneous platform credentials
    // POST /iam/v4/oauth/simultaneousLogin
    public class Oauth2LoginSimultaneousRequest
    {
        // Required
        public string NativePlatform { get; }
        public string NativePlatformTicket { get; }

        // Optional
        public string Namespace { get; set; }
        public string CodeChallenge { get; set; }
        public string CodeChallengeMethod { get; set; }
        public string AppId { get; set; }
        public string SimultaneousPlatform { get; set; }
        public string SimultaneousTicket { get; set; }

        public Oauth2LoginSimultaneousRequest(string nativePlatform, string nativePlatformTicket)
        {
            NativePlatform = nativePlatform;
            NativePlatformTicket = nativePlatformTicket;
        }
    }

    // Oauth2LoginSimultaneousResult — Ok on a 200, Accepted (the login-queue ticket) on a 202.
    public class Oauth2LoginSimultaneousResult
    {
        public IamModels.OauthmodelTokenResponse Ok { get; set; }
        public IamModels.OauthmodelLoginQueueTicketResponse Accepted { get; set; }
    }

    // Oauth2GrantTokenRequest — Generates an OAuth2 access token
    // POST /iam/v4/oauth/token
    public class Oauth2GrantTokenRequest
    {
        // Required
        public string GrantType { get; }

        // Optional
        public string Namespace { get; set; }
        public string CodeChallenge { get; set; }
        public string CodeChallengeMethod { get; set; }
        public string AdditionalData { get; set; }
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
        public string Code { get; set; }
        public string CodeVerifier { get; set; }
        public string ExtendNamespace { get; set; }
        public bool? ExtendExp { get; set; }
        public string LoginQueueTicket { get; set; }
        public string Password { get; set; }
        public string RedirectUri { get; set; }
        public string RefreshToken { get; set; }
        public string Scope { get; set; }
        public string Username { get; set; }

        public Oauth2GrantTokenRequest(string grantType)
        {
            GrantType = grantType;
        }
    }

    // Oauth2GrantTokenResult — Ok on a 200, Accepted (the login-queue ticket) on a 202.
    public class Oauth2GrantTokenResult
    {
        public IamModels.OauthmodelTokenWithDeviceCookieResponse Ok { get; set; }
        public IamModels.OauthmodelLoginQueueTicketResponse Accepted { get; set; }
    }

    // Oauth2ExchangeTokenRequest — Generates a target token by exchanging a one-time code
    // POST /iam/v4/oauth/token/exchange
    public class Oauth2ExchangeTokenRequest
    {
        // Required
        public string Code { get; }

        // Optional
        public string Namespace { get; set; }
        public string AdditionalData { get; set; }

        public Oauth2ExchangeTokenRequest(string code)
        {
            Code = code;
        }
    }

    // Oauth2ExchangeTokenResult — Ok on a 200, Accepted (the login-queue ticket) on a 202.
    public class Oauth2ExchangeTokenResult
    {
        public IamModels.OauthmodelTokenResponse Ok { get; set; }
        public IamModels.OauthmodelLoginQueueTicketResponse Accepted { get; set; }
    }


    // Oauth2Resource — public-scoped oauth2 operations.
    public class Oauth2Resource
    {
        private readonly IAccelByteInstance _sdk;

        public Oauth2Resource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>OAuth Authorization Server Metadata</summary>
        /// <remarks>
        /// <para>Implements RFC 8414((https://datatracker.ietf.org/doc/html/rfc8414)), providing a standardized mechanism for OAuth 2.0 clients to discover authorization server metadata. Clients can retrieve detailed information about server capabilities, supported grant types, cryptographic algorithms, and API locations without manual configuration.</para>
        /// <para>### Key Features:</para>
        /// <para>	Dynamic Discovery: Clients automatically discover server capabilities</para>
        /// <para>	Standard Compliance: Implements RFC 8414 OAuth 2.0 Authorization Server Metadata</para>
        /// <para>	Security Information: Provides details about supported security features</para>
        /// <para>	API Discovery: Returns URLs for all OAuth APIs (authorization, token, revocation, etc.)</para>
        /// <para>### Request:</para>
        /// <para>	Method: GET</para>
        /// <para>	Path: &amp;#39;/.well-known/oauth-authorization-server/{namespace}&amp;#39;</para>
        /// <para>	Headers: Accept: application/json</para>
        /// <para>### Response:</para>
        /// <para>Returns a JSON object containing comprehensive metadata about the OAuth authorization server configuration.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Accepts alphanumeric, with hyphens allowed between segments</description></item>
        /// </list>
        /// </remarks>
        // GetAuthorizationServerMetadataByNamespace — OAuth Authorization Server Metadata
        // GET /iam/.well-known/oauth-authorization-server/{namespace}
        public async Task<IamModels.OauthcommonASMetadataResponse> GetAuthorizationServerMetadataByNamespaceAsync(
            Oauth2GetAuthorizationServerMetadataByNamespaceRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/.well-known/oauth-authorization-server/{namespace}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.OauthcommonASMetadataResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Authenticates a user account</summary>
        /// <remarks>
        /// <para>Authenticates a user account by validating email or username and password.</para>
        /// <para>Deactivated or login-banned users cannot log in.</para>
        /// <para>Specify Redirect URI and Client ID as a pair; the service uses them to redirect to the specified URI only when the `requestId` expires.</para>
        /// <para>## Device Cookie Validation</para>
        /// <para>Device Cookie protects the user account from brute force login attacks, [more detail from OWASP](https://owasp.org/www-community/Slow_Down_Online_Guessing_Attacks_with_Device_Cookies).</para>
        /// <para>Reads device cookie from cookie **auth-trust-id**. When no device cookie is present, generates a new one and sets it as a cookie on successful authentication.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>client_id: OAuth client ID of the application.</description></item>
        /// <item><description>extend_exp: Whether to extend the refresh token lifetime.</description></item>
        /// <item><description>redirect_uri: URI to redirect to after successful authentication.</description></item>
        /// <item><description>password: Account password</description></item>
        /// <item><description>request_id: OAuth authorization request ID from the login flow.</description></item>
        /// <item><description>user_name: Account username</description></item>
        /// </list>
        /// </remarks>
        // Authenticate — Authenticates a user account
        // POST /iam/v3/authenticate
        public async Task<string> AuthenticateAsync(
            Oauth2AuthenticateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/authenticate")
                .WithBasicAuth(_sdk.Config.ClientID(), _sdk.Config.ClientSecret())
                .WithFormParamOptional("client_id", req.ClientId)
                .WithFormParamOptional("extend_exp", req.ExtendExp?.ToString().ToLower())
                .WithFormParamOptional("redirect_uri", req.RedirectUri)
                .WithFormParam("password", req.Password)
                .WithFormParam("request_id", req.RequestId)
                .WithFormParam("user_name", req.UserName)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            var locs = resp.Headers.ContainsKey("Location") ? resp.Headers["Location"] : null;
return locs != null && locs.Count > 0 ? locs[0] : "";
        }

        /// <summary>Authenticates a user and links a platform account</summary>
        /// <remarks>
        /// <para>Authenticates a user account and links a platform account.</para>
        /// <para>It validates user's email / username and password.</para>
        /// <para>When 2FA is enabled, invoke `/mfa/verify` using the **mfa_token** from this operation's response.</para>
        /// <para>## Device Cookie Validation</para>
        /// <para>Device Cookie protects the user account from brute force login attacks, [more detail from OWASP](https://owasp.org/www-community/Slow_Down_Online_Guessing_Attacks_with_Device_Cookies).</para>
        /// <para>Reads device cookie from cookie **auth-trust-id**. When no device cookie exists, the service generates a new one and sets it as a cookie on successful authentication.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>extend_exp: Whether to extend the refresh token lifetime.</description></item>
        /// <item><description>client_id: OAuth client ID of the application.</description></item>
        /// <item><description>linkingToken: Platform linking Token</description></item>
        /// <item><description>password: Account password</description></item>
        /// <item><description>username: Account username</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use AuthenticateWithLinkAsync() instead. This is API v3, an older version kept for compatibility.")]
        // AuthenticateWithLinkV3 — Authenticates a user and links a platform account
        // POST /iam/v3/authenticateWithLink
        public async Task<IamModels.OauthmodelTokenResponse> AuthenticateWithLinkV3Async(
            Oauth2AuthenticateWithLinkV3Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/authenticateWithLink")
                .WithBearerToken(ct)
                .WithFormParamOptional("extend_exp", req.ExtendExp?.ToString().ToLower())
                .WithFormParam("client_id", req.ClientId)
                .WithFormParam("linkingToken", req.LinkingToken)
                .WithFormParam("password", req.Password)
                .WithFormParam("username", req.Username)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.OauthmodelTokenResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Authenticates a user and links a platform account with a redirect response</summary>
        /// <remarks>
        /// <para>Authenticates a user account and links a platform account, returning a forward redirect response.</para>
        /// <para>It validates user's email / username and password.</para>
        /// <para>When 2FA is enabled, invoke `/mfa/verify` using the **mfa_token** from this operation's response.</para>
        /// <para>## Device Cookie Validation</para>
        /// <para>Device Cookie protects the user account from brute force login attacks, [more detail from OWASP](https://owasp.org/www-community/Slow_Down_Online_Guessing_Attacks_with_Device_Cookies).</para>
        /// <para>Reads device cookie from cookie **auth-trust-id**. When no device cookie exists, the service generates a new one and sets it as a cookie on successful authentication.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>extend_exp: Whether to extend the refresh token lifetime.</description></item>
        /// <item><description>client_id: OAuth client ID of the application.</description></item>
        /// <item><description>linkingToken: Platform linking Token</description></item>
        /// <item><description>password: Account password</description></item>
        /// <item><description>username: Account username</description></item>
        /// </list>
        /// </remarks>
        // AuthenticateWithLinkForward — Authenticates a user and links a platform account with a redirect response
        // POST /iam/v3/authenticateWithLink/forward
        public async Task<string> AuthenticateWithLinkForwardAsync(
            Oauth2AuthenticateWithLinkForwardRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/authenticateWithLink/forward")
                .WithBearerToken(ct)
                .WithFormParamOptional("extend_exp", req.ExtendExp?.ToString().ToLower())
                .WithFormParam("client_id", req.ClientId)
                .WithFormParam("linkingToken", req.LinkingToken)
                .WithFormParam("password", req.Password)
                .WithFormParam("username", req.Username)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            var locs = resp.Headers.ContainsKey("Location") ? resp.Headers["Location"] : null;
return locs != null && locs.Count > 0 ? locs[0] : "";
        }

        /// <summary>Creates a headless account and returns a token</summary>
        /// <remarks>
        /// <para>Creates a headless account after third-party platform authentication, and returns a token.</para>
        /// <para>The `linkingToken` comes from "/platforms/{platformId}/token" when the third-party platform account is not yet linked to a Justice account.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>additionalData: Supplemental metadata sent with the login success event.</description></item>
        /// <item><description>extend_exp: Whether to extend the refresh token lifetime.</description></item>
        /// <item><description>linkingToken: Platform linking Token</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use GenerateTokenForHeadlessAccountAsync() instead. This is API v3, an older version kept for compatibility.")]
        // GenerateTokenForHeadlessAccountV3 — Creates a headless account and returns a token
        // POST /iam/v3/headless/token
        public async Task<IamModels.OauthmodelTokenResponse> GenerateTokenForHeadlessAccountV3Async(
            Oauth2GenerateTokenForHeadlessAccountV3Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/headless/token")
                .WithBasicAuth(_sdk.Config.ClientID(), _sdk.Config.ClientSecret())
                .WithFormParamOptional("additionalData", req.AdditionalData)
                .WithFormParamOptional("extend_exp", req.ExtendExp?.ToString().ToLower())
                .WithFormParam("linkingToken", req.LinkingToken)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.OauthmodelTokenResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Generates a one-time account linking code</summary>
        /// <remarks>
        /// <para>Generates an 8-character one-time code for a headless account to link or upgrade to a full account.</para>
        /// <para>Should specify the target platform id and current user should already linked to this platform.</para>
        /// <para>Current user should be a headless account.</para>
        /// <para>## Supported platforms:</para>
        /// <para>- **steam**</para>
        /// <para>- **steamopenid**</para>
        /// <para>- **facebook**</para>
        /// <para>- **google**</para>
        /// <para>- **googleplaygames**</para>
        /// <para>- **oculus**</para>
        /// <para>- **twitch**</para>
        /// <para>- **discord**</para>
        /// <para>- **android**</para>
        /// <para>- **ios**</para>
        /// <para>- **apple**</para>
        /// <para>- **device**</para>
        /// <para>- **justice**</para>
        /// <para>- **epicgames**</para>
        /// <para>- **ps4**</para>
        /// <para>- **ps5**</para>
        /// <para>- **nintendo**</para>
        /// <para>- **awscognito**</para>
        /// <para>- **live**</para>
        /// <para>- **xblweb**</para>
        /// <para>- **netflix**</para>
        /// <para>- **snapchat**</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>redirectUri: URI to redirect to after the linking flow completes.</description></item>
        /// <item><description>state: Opaque value to maintain state between the request and the callback.</description></item>
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// </list>
        /// </remarks>
        // RequestOneTimeLinkingCode — Generates a one-time account linking code
        // POST /iam/v3/link/code/request
        public async Task<IamModels.OauthmodelOneTimeLinkingCodeResponse> RequestOneTimeLinkingCodeAsync(
            Oauth2RequestOneTimeLinkingCodeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/link/code/request")
                .WithBearerToken(ct)
                .WithFormParamOptional("redirectUri", req.RedirectUri)
                .WithFormParamOptional("state", req.State)
                .WithFormParam("platformId", req.PlatformId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.OauthmodelOneTimeLinkingCodeResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Validates a one-time account linking code</summary>
        /// <remarks>
        /// <para>Validates a one-time account linking code.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>oneTimeLinkCode: One time linking code</description></item>
        /// </list>
        /// </remarks>
        // ValidateOneTimeLinkingCode — Validates a one-time account linking code
        // POST /iam/v3/link/code/validate
        public async Task<IamModels.OauthmodelOneTimeLinkingCodeValidationResponse> ValidateOneTimeLinkingCodeAsync(
            Oauth2ValidateOneTimeLinkingCodeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/link/code/validate")
                
                .WithFormParam("oneTimeLinkCode", req.OneTimeLinkCode)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.OauthmodelOneTimeLinkingCodeValidationResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Issues a user token for a one-time linking code</summary>
        /// <remarks>
        /// <para>Generates a user token by exchanging a one-time account linking code.</para>
        /// <para>It requires a code generated by `/iam/v3/link/code/request` or `/iam/v3/public/users/me/link/forward`.</para>
        /// <para>Supports creating a transient token using the **isTransient** parameter:</para>
        /// <para>**isTransient=true** generates a transient token with a short lifetime and no refresh token.</para>
        /// <para>**isTransient=false** consumes the one-time code and generates the access token with a refresh token.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>additionalData: Supplemental metadata sent with the login success event.</description></item>
        /// <item><description>isTransient: Will produce transient token</description></item>
        /// <item><description>client_id: OAuth client ID of the application.</description></item>
        /// <item><description>oneTimeLinkCode: One time linking code</description></item>
        /// </list>
        /// </remarks>
        // ExchangeTokenWithLinkingCode — Issues a user token for a one-time linking code
        // POST /iam/v3/link/token/exchange
        public async Task<IamModels.OauthmodelTokenResponse> ExchangeTokenWithLinkingCodeAsync(
            Oauth2ExchangeTokenWithLinkingCodeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/link/token/exchange")
                
                .WithFormParamOptional("additionalData", req.AdditionalData)
                .WithFormParamOptional("isTransient", req.IsTransient?.ToString().ToLower())
                .WithFormParam("client_id", req.ClientId)
                .WithFormParam("oneTimeLinkCode", req.OneTimeLinkCode)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.OauthmodelTokenResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves the country based on request location</summary>
        /// <remarks>
        /// <para>Retrieves the country location based on the request IP address.</para>
        /// </remarks>
        // GetCountryLocation — Retrieves the country based on request location
        // GET /iam/v3/location/country
        public async Task<IamModels.OauthmodelCountryLocationResponse> GetCountryLocationAsync(
            Oauth2GetCountryLocationRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/location/country")
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.OauthmodelCountryLocationResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Logs out the current user</summary>
        /// <remarks>
        /// <para>Removes the **access_token** and **refresh_token** from cookies.</para>
        /// </remarks>
        // Logout — Logs out the current user
        // POST /iam/v3/logout
        public async Task LogoutAsync(
            Oauth2LogoutRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/logout")
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Requests a code for cross-namespace token exchange</summary>
        /// <remarks>
        /// <para>Requests a code to exchange for a new token in a different namespace.</para>
        /// <para>The target new token's `clientId` must differ from the current one.</para>
        /// <para>Set the path namespace to the target namespace.</para>
        /// <para>Client ID should match the target namespace.</para>
        /// <para>The code in the response can be exchanged at `/iam/v3/token/exchange`.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>code_challenge: Value generated by transforming code verifier using code challenge method.</description></item>
        /// <item><description>code_challenge_method: Method used to transform the code verifier into the code challenge. Valid values: plain, S256.</description></item>
        /// <item><description>client_id: Client ID for target namespace</description></item>
        /// </list>
        /// </remarks>
        // RequestTokenExchangeCode — Requests a code for cross-namespace token exchange
        // POST /iam/v3/namespace/{namespace}/token/request
        public async Task<IamModels.OauthmodelTargetTokenCodeResponse> RequestTokenExchangeCodeAsync(
            Oauth2RequestTokenExchangeCodeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/namespace/{namespace}/token/request")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("code_challenge", req.CodeChallenge)
                .WithQueryParamOptional("code_challenge_method", req.CodeChallengeMethod)
                .WithFormParam("client_id", req.ClientId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.OauthmodelTargetTokenCodeResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Starts the OAuth 2.0 authorization flow</summary>
        /// <remarks>
        /// <para>Initializes the OAuth 2.0 authorization code flow.</para>
        /// <para>Stores the authorization request and redirects to the login page with the authorization request ID.</para>
        /// <para>The user authenticates on the login page; on success, the authorization server redirects them back to the requesting client with an authorization code on success.</para>
        /// <para>Only the authorization code flow is supported; the implicit flow is not supported.</para>
        /// <para>- **Authorize success**:</para>
        /// <para>redirects to login page with the following information: ?request_id={authorization_request_id}</para>
        /// <para>- **Authorize failure**:</para>
        /// <para>redirects to the given redirect URI with the following information:</para>
        /// <para>?error={error_code}&amp;error_description={error description}</para>
        /// <para>For public clients, fill **code_challenge** to prevent authorization code interception attacks.</para>
        /// <para>See the RFC for Proof Key for Code Exchange (PKCE): https://datatracker.ietf.org/doc/html/rfc7636</para>
        /// <para>Error codes based on the specification:</para>
        /// <para>- invalid_request: The request is missing a required parameter,</para>
        /// <para>includes an invalid parameter value, includes a parameter more than once, or is otherwise malformed.</para>
        /// <para>- server_error:</para>
        /// <para>The authorization server encountered an unexpected condition that prevented it from fulfilling the request.</para>
        /// <para>- unauthorized_client: The client is not authorized to request a token using this method.</para>
        /// <para>- access_denied: The resource owner or authorization server denied the request.</para>
        /// <para>- invalid_scope: The requested scope is invalid, unknown, or malformed.</para>
        /// <para>- unsupported_response_type: The authorization server does not support obtaining a token using this method.</para>
        /// <para>- temporarily_unavailable: The authorization server is currently unable to handle the request</para>
        /// <para>due to a temporary overloading or maintenance of the server.</para>
        /// <para>See the RFC for more information about the authorization code flow: https://tools.ietf.org/html/rfc6749#section-4.1</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>blockedPlatformId: Platform ID to block from the login page, such as the platform used to generate a one-time link.</description></item>
        /// <item><description>code_challenge: Value generated by transforming code verifier using code challenge method. Mandatory for public client.</description></item>
        /// <item><description>code_challenge_method: Method used to transform the code verifier into the code challenge. Valid values: plain, S256.</description></item>
        /// <item><description>createHeadless: If create new headless account when login by new third platform user</description></item>
        /// <item><description>issuerNamespace: Opt-in to the per-namespace issuer. Must equal the client's namespace. When set, the RFC 9207 'iss' parameter on the authorization response and the 'iss' claim of every token in the grant chain carry the namespaced issuer ({baseUri}/{namespace}) instead of the base URI. Embedded in the authorization_endpoint advertised by the namespaced OAuth AS metadata; not intended to be set manually.</description></item>
        /// <item><description>loginWebBased: If need use new login web based OAuth flow</description></item>
        /// <item><description>nonce: The nonce parameter complies with the OIDC standard documentation: https://openid.net/specs/openid-connect-core-1_0.html#AuthRequest</description></item>
        /// <item><description>oneTimeLinkCode: One-time link code for a headless account to link. Obtained from /iam/v3/link/code/request.</description></item>
        /// <item><description>redirect_uri: URI to redirect to after authentication. Required when the client has more than one registered redirect URI.</description></item>
        /// <item><description>scope: Requested access scopes, separated by whitespace.</description></item>
        /// <item><description>state: Random value for preventing cross-site request forgery used by client.</description></item>
        /// <item><description>target_auth_page: Custom query to tell authorization web which page to present to user</description></item>
        /// <item><description>useRedirectUriAsLoginUrlWhenLocked: Use Redirect URI as the Login URL after resetting password when got locked</description></item>
        /// <item><description>client_id: Registered client ID</description></item>
        /// <item><description>response_type: Supported response type : 'code'</description></item>
        /// </list>
        /// </remarks>
        // Authorize — Starts the OAuth 2.0 authorization flow
        // GET /iam/v3/oauth/authorize
        public async Task<string> AuthorizeAsync(
            Oauth2AuthorizeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/oauth/authorize")
                .WithBasicAuth(_sdk.Config.ClientID(), _sdk.Config.ClientSecret())
                .WithQueryParam("client_id", req.ClientId)
                .WithQueryParam("response_type", req.ResponseType)
                .WithQueryParamOptional("blockedPlatformId", req.BlockedPlatformId)
                .WithQueryParamOptional("code_challenge", req.CodeChallenge)
                .WithQueryParamOptional("code_challenge_method", req.CodeChallengeMethod)
                .WithQueryParamOptional("createHeadless", req.CreateHeadless?.ToString().ToLower())
                .WithQueryParamOptional("issuerNamespace", req.IssuerNamespace)
                .WithQueryParamOptional("loginWebBased", req.LoginWebBased?.ToString().ToLower())
                .WithQueryParamOptional("nonce", req.Nonce)
                .WithQueryParamOptional("oneTimeLinkCode", req.OneTimeLinkCode)
                .WithQueryParamOptional("redirect_uri", req.RedirectUri)
                .WithQueryParamOptional("scope", req.Scope)
                .WithQueryParamOptional("state", req.State)
                .WithQueryParamOptional("target_auth_page", req.TargetAuthPage)
                .WithQueryParamOptional("useRedirectUriAsLoginUrlWhenLocked", req.UseRedirectUriAsLoginUrlWhenLocked?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            var locs = resp.Headers.ContainsKey("Location") ? resp.Headers["Location"] : null;
return locs != null && locs.Count > 0 ? locs[0] : "";
        }

        /// <summary>OAuth2 consent details API</summary>
        /// <remarks>
        /// <para>Returns the details the consent page renders for an authorization awaiting user consent:</para>
        /// <para>the client&amp;#39;s hostname (primary identity), display name (untrusted), and requested scopes.</para>
        /// <para>The request_id is the one issued by the authorize endpoint; the authorization must have been</para>
        /// <para>parked for consent by a completed login.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>request_id: Authorization request id awaiting consent</description></item>
        /// </list>
        /// </remarks>
        // GetConsentDetails — OAuth2 consent details API
        // GET /iam/v3/oauth/consent
        public async Task<IamModels.OauthmodelConsentDetailsResponse> GetConsentDetailsAsync(
            Oauth2GetConsentDetailsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/oauth/consent")
                .WithBearerToken(ct)
                .WithQueryParam("request_id", req.RequestId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.OauthmodelConsentDetailsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>OAuth2 consent decision API</summary>
        /// <remarks>
        /// <para>Records the user&amp;#39;s approve/deny decision for an authorization awaiting consent.</para>
        /// <para>On accept: the grant is persisted for future authorizations (per user and client, covering the</para>
        /// <para>requested scopes) and the flow resumes — the response redirects to the client&amp;#39;s redirect_uri</para>
        /// <para>carrying the authorization code. On deny: the response redirects to the client&amp;#39;s redirect_uri</para>
        /// <para>with error=access_denied (RFC 6749 section 4.1.2.1).</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>decision: accept or deny</description></item>
        /// <item><description>request_id: Authorization request id awaiting consent</description></item>
        /// </list>
        /// </remarks>
        // SubmitConsent — OAuth2 consent decision API
        // POST /iam/v3/oauth/consent
        public async Task<string> SubmitConsentAsync(
            Oauth2SubmitConsentRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/oauth/consent")
                .WithBearerToken(ct)
                .WithFormParam("decision", req.Decision)
                .WithFormParam("request_id", req.RequestId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            var locs = resp.Headers.ContainsKey("Location") ? resp.Headers["Location"] : null;
return locs != null && locs.Count > 0 ? locs[0] : "";
        }

        /// <summary>Returns information about an access token</summary>
        /// <remarks>
        /// <para>Returns information about an access token for validation by resource servers.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>token: Access Token / Refresh Token</description></item>
        /// </list>
        /// </remarks>
        // CheckToken — Returns information about an access token
        // POST /iam/v3/oauth/introspect
        public async Task<IamModels.OauthmodelTokenIntrospectResponse> CheckTokenAsync(
            Oauth2CheckTokenRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/oauth/introspect")
                .WithBasicAuth(_sdk.Config.ClientID(), _sdk.Config.ClientSecret())
                .WithFormParam("token", req.Token)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.OauthmodelTokenIntrospectResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves the JSON Web Key Set for JWT verification</summary>
        /// <remarks>
        /// <para>Serves the public key set for verifying JWT access tokens.</para>
        /// <para>When a client application wants to verify a JWT token, it needs to get the 'kid' value found in the JWT token header and use it</para>
        /// <para>to look up the corresponding public key from a set returned by this operation. The client application can then use that public key to verify the JWT.</para>
        /// <para>A client application might cache the keys so it doesn't need to make a request each time it verifies a JWT token. When the cache does not contain a key with the matching 'kid', the application should refresh the keys by calling this operation again.</para>
        /// <para>See the RFC for more information about JWK (JSON Web Key): https://tools.ietf.org/html/rfc7517</para>
        /// </remarks>
        // GetJwks — Retrieves the JSON Web Key Set for JWT verification
        // GET /iam/v3/oauth/jwks
        public async Task<IamModels.OauthcommonJWKSet> GetJwksAsync(
            Oauth2GetJwksRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/oauth/jwks")
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.OauthcommonJWKSet>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Sends a two-factor authentication code</summary>
        /// <remarks>
        /// <para>Sends a two-factor authentication code to the user.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>clientId: OAuth client ID</description></item>
        /// <item><description>factor: 2FA method to use for sending the code. Valid values: authenticator, backupCode, email.</description></item>
        /// <item><description>mfaToken: MFA token from the authentication step.</description></item>
        /// </list>
        /// </remarks>
        // SendMfaCode — Sends a two-factor authentication code
        // POST /iam/v3/oauth/mfa/code
        public async Task SendMfaCodeAsync(
            Oauth2SendMfaCodeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/oauth/mfa/code")
                .WithBearerToken(ct)
                .WithFormParam("clientId", req.ClientId)
                .WithFormParam("factor", req.Factor)
                .WithFormParam("mfaToken", req.MfaToken)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Updates the active 2FA method</summary>
        /// <remarks>
        /// <para>Changes the active 2FA method for the user. Only enabled methods are valid.</para>
        /// <para>Supported methods:</para>
        /// <para>- authenticator</para>
        /// <para>- `backupCode`</para>
        /// <para>- email</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>factor: 2FA method to set as active. Valid values: authenticator, backupCode, email.</description></item>
        /// <item><description>mfaToken: MFA token from the authentication step.</description></item>
        /// </list>
        /// </remarks>
        // ChangeMfaMethod — Updates the active 2FA method
        // POST /iam/v3/oauth/mfa/factor/change
        public async Task ChangeMfaMethodAsync(
            Oauth2ChangeMfaMethodRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/oauth/mfa/factor/change")
                .WithBearerToken(ct)
                .WithFormParam("factor", req.Factor)
                .WithFormParam("mfaToken", req.MfaToken)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Verifies a 2FA code</summary>
        /// <remarks>
        /// <para>Verifies a 2FA code.</para>
        /// <para>## 2FA remember device</para>
        /// <para>To remember device for 2FA, should provide cookie: device_token or header: Device-Token</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>code: 2FA verification code.</description></item>
        /// <item><description>factor: 2FA method used to generate the code. Valid values: authenticator, backupCode, email.</description></item>
        /// <item><description>mfaToken: MFA token from the authentication step.</description></item>
        /// <item><description>rememberDevice: Whether to remember this device for future 2FA logins.</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use VerifyMfaCodeAsync() instead. This is API v3, an older version kept for compatibility.")]
        // VerifyMfaCodeV3 — Verifies a 2FA code
        // POST /iam/v3/oauth/mfa/verify
        public async Task<IamModels.OauthmodelTokenResponse> VerifyMfaCodeV3Async(
            Oauth2VerifyMfaCodeV3Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/oauth/mfa/verify")
                .WithBearerToken(ct)
                .WithFormParam("code", req.Code)
                .WithFormParam("factor", req.Factor)
                .WithFormParam("mfaToken", req.MfaToken)
                .WithFormParam("rememberDevice", req.RememberDevice.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.OauthmodelTokenResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Verifies a 2FA code with redirect on result</summary>
        /// <remarks>
        /// <para>Forward version of /mfa/verify that redirects on error or forwards on success.</para>
        /// <para>If there is any error, redirects to the login page with error details. If successful, forwards to the auth redirect URL.</para>
        /// <para>Verifies a 2FA code.</para>
        /// <para>## 2FA remember device</para>
        /// <para>To remember device for 2FA, provide cookie: device_token or header: Device-Token</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>defaultFactor: Default 2FA method for the user.</description></item>
        /// <item><description>factors: Enabled 2FA methods available to the user.</description></item>
        /// <item><description>rememberDevice: Whether to remember this device for future 2FA logins.</description></item>
        /// <item><description>clientId: OAuth client ID</description></item>
        /// <item><description>code: 2FA verification code.</description></item>
        /// <item><description>factor: 2FA method used to generate the code. Valid values: authenticator, backupCode, email.</description></item>
        /// <item><description>mfaToken: MFA token from the authentication step.</description></item>
        /// </list>
        /// </remarks>
        // VerifyMfaCodeForward — Verifies a 2FA code with redirect on result
        // POST /iam/v3/oauth/mfa/verify/forward
        public async Task<string> VerifyMfaCodeForwardAsync(
            Oauth2VerifyMfaCodeForwardRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/oauth/mfa/verify/forward")
                .WithBearerToken(ct)
                .WithFormParamOptional("defaultFactor", req.DefaultFactor)
                .WithFormParamOptional("factors", req.Factors)
                .WithFormParamOptional("rememberDevice", req.RememberDevice?.ToString().ToLower())
                .WithFormParam("clientId", req.ClientId)
                .WithFormParam("code", req.Code)
                .WithFormParam("factor", req.Factor)
                .WithFormParam("mfaToken", req.MfaToken)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            var locs = resp.Headers.ContainsKey("Location") ? resp.Headers["Location"] : null;
return locs != null && locs.Count > 0 ? locs[0] : "";
        }

        /// <summary>[Dynamic client register] Register Client</summary>
        /// <remarks>
        /// <para>Implements OAuth 2.0 Dynamic Client Registration Management Protocol as defined in RFC 7591. </para>
        /// <para>Enables public users to register with an authorization server, obtaining an OAuth client dynamically without manual intervention.</para>
        /// <para>📋 Standards Compliance: This API fully conforms to RFC 7591 specifications for OAuth 2.0 Dynamic Client Registration.</para>
        /// <para>⚠️ Security Notice: Protected by IP-based rate limiting to prevent abuse while maintaining RFC 7591 compliance.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Accepts alphanumeric, with hyphens allowed between segments</description></item>
        /// </list>
        /// </remarks>
        // RegisterDynamicClientByNamespace — [Dynamic client register] Register Client
        // POST /iam/v3/oauth/namespace/{namespace}/register
        public async Task<IamModels.OauthmodelClientRegisterResponse> RegisterDynamicClientByNamespaceAsync(
            Oauth2RegisterDynamicClientByNamespaceRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/oauth/namespace/{namespace}/register")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.OauthmodelClientRegisterResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a third-party platform token for a user</summary>
        /// <remarks>
        /// <para>Retrieves the third-party platform token for a user authenticated via that platform.</para>
        /// <para>If the user has not linked the requested platform in the game namespace, retrieves the token from the publisher namespace instead.</para>
        /// <para>Passing a platform group name or any of its members returns the same access token, usable across all platform members.</para>
        /// <para>The third-party platforms and platform groups covered:</para>
        /// <para>- (psn) ps4web</para>
        /// <para>- (psn) ps4</para>
        /// <para>- (psn) ps5</para>
        /// <para>- epicgames</para>
        /// <para>- twitch</para>
        /// <para>- awscognito</para>
        /// <para>- amazon</para>
        /// <para>- `eaorigin`</para>
        /// <para>- snapchat</para>
        /// <para>- twitch</para>
        /// <para>- live</para>
        /// <para>**Authentication:**</para>
        /// <para>The _**userId**_ parameter must match the one in the access token.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GetPlatformToken — Retrieves a third-party platform token for a user
        // GET /iam/v3/oauth/namespaces/{namespace}/users/{userId}/platforms/{platformId}/platformToken
        public async Task<IamModels.OauthmodelTokenThirdPartyResponse> GetPlatformTokenAsync(
            Oauth2GetPlatformTokenRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/oauth/namespaces/{namespace}/users/{userId}/platforms/{platformId}/platformToken")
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

            return JsonConvert.DeserializeObject<IamModels.OauthmodelTokenThirdPartyResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Generates a URL to request an auth code from a third-party platform</summary>
        /// <remarks>
        /// <para>Generates a URL to request an authorization code from a third-party platform.</para>
        /// <para>## Supported platforms:</para>
        /// <para>- **`steamopenid`** Redirects to the Steam login page, then redirects back to the platform authentication callback after successfully authenticating the Steam user.</para>
        /// <para>- **xblweb** Redirects to the Xbox login page, then redirects back to the platform authentication callback after successfully authenticating the Xbox user.</para>
        /// <para>- **ps4web** Redirects to the PSN login page, then redirects back to the platform authentication callback after successfully authenticating the PSN user.</para>
        /// <para>- **epicgames** Redirects to the Epic Games OAuth login page, then redirects to the platform authentication callback after successfully authenticating the Epic Games credential.</para>
        /// <para>- **twitch** Redirects to the Twitch login page, then redirects back to the platform authentication callback after successfully authenticating the Twitch user.</para>
        /// <para>- **azure** Redirects to the Azure login page, then redirects back to the platform authentication (SAML) callback after successfully authenticating the Azure user.</para>
        /// <para>- **facebook** Redirects to the Facebook login page, then redirects back to the platform authentication callback after successfully authenticating the Facebook user.</para>
        /// <para>- **google** Redirects to the Google login page, then redirects back to the platform authentication callback after successfully authenticating the Google user.</para>
        /// <para>- **snapchat** Redirects to the Snapchat login page, then redirects back to the platform authentication callback after successfully authenticating the Snapchat user.</para>
        /// <para>- **discord** Redirects to the Discord login page, then redirects back to the platform authentication callback after successfully authenticating the Discord user.</para>
        /// <para>- **amazon** Redirects to the Amazon login page, then redirects back to the platform authentication callback after successfully authenticating the Amazon user.</para>
        /// <para>- **oculusweb** Redirects to the Oculus login page, then redirects to the Login Website after successfully authenticating the Oculus user.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// <item><description>client_id: OAuth client ID of the application.</description></item>
        /// <item><description>redirect_uri: URI to redirect to after authorization.</description></item>
        /// <item><description>request_id: Authorization request ID returned by the OAuth authorization flow.</description></item>
        /// </list>
        /// </remarks>
        // AuthorizePlatform — Generates a URL to request an auth code from a third-party platform
        // GET /iam/v3/oauth/platforms/{platformId}/authorize
        public async Task<string> AuthorizePlatformAsync(
            Oauth2AuthorizePlatformRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/oauth/platforms/{platformId}/authorize")
                .WithPathParam("platformId", req.PlatformId)
                .WithBearerToken(ct)
                .WithQueryParam("request_id", req.RequestId)
                .WithQueryParamOptional("client_id", req.ClientId)
                .WithQueryParamOptional("redirect_uri", req.RedirectUri)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            var locs = resp.Headers.ContainsKey("Location") ? resp.Headers["Location"] : null;
return locs != null && locs.Count > 0 ? locs[0] : "";
        }

        /// <summary>Grants an access token using a third-party platform token</summary>
        /// <remarks>
        /// <para>Grants an access token using a third-party platform token, such as Steam or Justice. Automatically creates an account if none exists for the given platform.</para>
        /// <para>All requests require an Authorization header with Basic access authentication</para>
        /// <para>constructed from the client ID and client secret. For publisher-game namespace schema : Specify only either platform_token or device_id. Request a device token grant with the `device_id` parameter against the game namespace. Request a third-party platform token grant with the `platform_token` parameter against the publisher namespace.</para>
        /// <para>## 2FA remember device</para>
        /// <para>To remember device for 2FA, should provide cookie: device_token or header: Device-Token</para>
        /// <para>## Supported platforms:</para>
        /// <para>- **steam**: The platform_token's value is the binary ticket returned by Steam.</para>
        /// <para>If this ticket was generated by Steam `GetAuthTicketForWebApi` with version &gt;= 1.57, then platform token should use this style: `{identity}:{ticket}`, the `{identity}` was the parameter to call `GetAuthTicketForWebApi` when the ticket was created. Note: Do not contain `:` in this `{identity}`.</para>
        /// <para>- **steamopenid**: Steam's user authentication method using OpenID 2.0. The platform_token's value is URL generated by Steam on web authentication</para>
        /// <para>- **facebook**: The platform_token's value is the authorization code returned by Facebook OAuth</para>
        /// <para>- **google**: The platform_token's value is the authorization code or idToken returned by Google OAuth</para>
        /// <para>- **googleplaygames**: The platform_token's value is the authorization code or idToken returned by Google play games OAuth</para>
        /// <para>- **oculus**: The platform_token's value is a string composed of Oculus's user ID and the nonce separated by a colon (:).</para>
        /// <para>- **twitch**: The platform_token's value is the authorization code returned by Twitch OAuth.</para>
        /// <para>- **discord**: The platform_token's value is the authorization code returned by Discord OAuth</para>
        /// <para>- **android**: The device_id is the Android's device ID</para>
        /// <para>- **ios**: The device_id is the iOS's device ID.</para>
        /// <para>- **apple**: The platform_token's value is the authorization code or idToken returned by Apple OAuth.(We will use this code to generate APP token)</para>
        /// <para>- **device**: Every device that does'nt run Android and iOS is categorized as a device. The device_id is the device's ID.</para>
        /// <para>- **justice**: The platform_token's value is the designated user's access token.</para>
        /// <para>- **epicgames**: The platform_token's value is an access-token or authorization code obtained from Epicgames EOS Account Service.</para>
        /// <para>- **ps4**: The platform_token's value is the authorization code returned by Sony OAuth.</para>
        /// <para>- **ps5**: The platform_token's value is the authorization code returned by Sony OAuth.</para>
        /// <para>- **nintendo**: The platform_token's value is the id_token returned by Nintendo OAuth.</para>
        /// <para>- **awscognito**: The platform_token's value is the aws cognito access token or id token (JWT).</para>
        /// <para>- **live**: The platform_token's value is xbox XSTS token</para>
        /// <para>- **xblweb**: The platform_token's value is code returned by xbox after login</para>
        /// <para>- **netflix**: The platform_token's value is GAT (Gamer Access Token) returned by Netflix backend</para>
        /// <para>- **snapchat**: The platform_token's value is the authorization code returned by Snapchat OAuth.</para>
        /// <para>- **for specific generic oauth (OIDC)**: The platform_token's value should be the same type as created OIDC auth type whether it is auth code, idToken or bearerToken.</para>
        /// <para>## Account Group</para>
        /// <para>Several platforms are grouped under account groups. The accounts on these platforms have the same platform user id.</para>
        /// <para>Login using one of these platform will returns the same IAM user.</para>
        /// <para>Following is the current registered account grouping:</para>
        /// <para>- Steam group(steamnetwork):</para>
        /// <para>- steam</para>
        /// <para>- steamopenid</para>
        /// <para>- PSN group(psn)</para>
        /// <para>- ps4web</para>
        /// <para>- ps4</para>
        /// <para>- ps5</para>
        /// <para>- XBOX group(xbox)</para>
        /// <para>- live</para>
        /// <para>- xblweb</para>
        /// <para>- Oculus group(oculusgroup)</para>
        /// <para>- oculus</para>
        /// <para>- oculusweb</para>
        /// <para>## Access Token Content</para>
        /// <para>Following is the access token's content:</para>
        /// <para>- **namespace**. The namespace from which the service generated the token.</para>
        /// <para>- **display_name**. The display name of the sub. It is empty if the token is generated from the client credential</para>
        /// <para>- **roles**. The sub's roles. It is empty if the token is generated from the client credential</para>
        /// <para>- **namespace_roles**. The sub's roles scoped to namespace. Improvement from roles, which make the role scoped to specific namespace instead of global to publisher namespace</para>
        /// <para>- **permissions**. The sub or aud' permissions</para>
        /// <para>- **bans**. The sub's list of bans. It is used by the IAM client for validating the token.</para>
        /// <para>- **jflgs**. It stands for Justice Flags. It is a special flag used for storing additional status information regarding the sub. It is implemented as a bit mask. Following explains what each bit represents:</para>
        /// <para>- 1: Email Address Verified</para>
        /// <para>- 2: Phone Number Verified</para>
        /// <para>- 4: Anonymous</para>
        /// <para>- 8: Suspicious Login</para>
        /// <para>- **aud**. The aud is the client ID.</para>
        /// <para>- **iat**. The time the token issues at. It is in Epoch time format</para>
        /// <para>- **exp**. The time the token expires. It is in Epoch time format</para>
        /// <para>- **sub**. The UserID. The sub is omitted if the token is generated from client credential</para>
        /// <para>## Bans</para>
        /// <para>The JWT contains user's active bans with its expiry date. List of ban types can be obtained from /bans.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// <item><description>additionalData: Metadata passed to the login success event.</description></item>
        /// <item><description>appId: The application ID on the third-party platform that issued the ticket. Accepted only by platforms that authenticate their ticket against an application ID, which today means `steam` alone. Optional while the namespace is configured with a single App ID; mandatory once EnableMultipleAppIds is turned on for that platform's credential, where it must be one of the configured AppIds.</description></item>
        /// <item><description>client_id: Client ID, only accept UUID version 4 without hyphen</description></item>
        /// <item><description>code_verifier: RFC 7636 PKCE code verifier. Required when the platform authorization code was requested with a code_challenge, as the Discord Social SDK does by default on Android and Meta Quest. Must be 43 to 128 unreserved characters.</description></item>
        /// <item><description>createHeadless: If directly create new account when not linked yet</description></item>
        /// <item><description>device_id: Device/hardware identifier</description></item>
        /// <item><description>macAddress: Mac address of device</description></item>
        /// <item><description>platform_token: Token from platform auth</description></item>
        /// <item><description>redirect_uri: The same redirect URI the client used when it requested the platform authorization code. Only read together with code_verifier, and required by platforms that verify the redirect URI at token exchange. Defaults to the redirect URI configured on the platform client when omitted.</description></item>
        /// <item><description>serviceLabel: PSN service label used to verify the app ID on PS5 and PS4.</description></item>
        /// <item><description>skipSetCookie: If need skip set cookie. Default is false</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use GrantByPlatformAsync() instead. This is API v3, an older version kept for compatibility.")]
        // GrantByPlatformV3 — Grants an access token using a third-party platform token
        // POST /iam/v3/oauth/platforms/{platformId}/token
        public async Task<IamModels.OauthmodelTokenResponseV1> GrantByPlatformV3Async(
            Oauth2GrantByPlatformV3Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/oauth/platforms/{platformId}/token")
                .WithPathParam("platformId", req.PlatformId)
                .WithBasicAuth(_sdk.Config.ClientID(), _sdk.Config.ClientSecret())
                .WithFormParamOptional("additionalData", req.AdditionalData)
                .WithFormParamOptional("appId", req.AppId)
                .WithFormParamOptional("client_id", req.ClientId)
                .WithFormParamOptional("code_verifier", req.CodeVerifier)
                .WithFormParamOptional("createHeadless", req.CreateHeadless?.ToString().ToLower())
                .WithFormParamOptional("device_id", req.DeviceId)
                .WithFormParamOptional("macAddress", req.MacAddress)
                .WithFormParamOptional("platform_token", req.PlatformToken)
                .WithFormParamOptional("redirect_uri", req.RedirectUri)
                .WithFormParamOptional("serviceLabel", req.ServiceLabel?.ToString())
                .WithFormParamOptional("skipSetCookie", req.SkipSetCookie?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.OauthmodelTokenResponseV1>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves the token and user revocation list</summary>
        /// <remarks>
        /// <para>Returns a list of revoked users and revoked tokens, with revoked tokens in Bloom filter format.</para>
        /// </remarks>
        // ListRevocations — Retrieves the token and user revocation list
        // GET /iam/v3/oauth/revocationlist
        public async Task<IamModels.OauthapiRevocationList> ListRevocationsAsync(
            Oauth2ListRevocationsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/oauth/revocationlist")
                .WithBasicAuth(_sdk.Config.ClientID(), _sdk.Config.ClientSecret())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.OauthapiRevocationList>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Revokes an access or refresh token</summary>
        /// <remarks>
        /// <para>Revokes a token, invalidating further use of the access or refresh token.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>token: Access token / Refresh token</description></item>
        /// </list>
        /// </remarks>
        // RevokeToken — Revokes an access or refresh token
        // POST /iam/v3/oauth/revoke
        public async Task RevokeTokenAsync(
            Oauth2RevokeTokenRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/oauth/revoke")
                .WithBasicAuth(_sdk.Config.ClientID(), _sdk.Config.ClientSecret())
                .WithFormParam("token", req.Token)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Authenticates on two platforms simultaneously</summary>
        /// <remarks>
        /// <para># ALPHA: Avoid using this operation for now. Contact AccelByte support for inquiries.</para>
        /// <para>Simultaneous login flow.</para>
        /// <para>The primary goals of this project are to entitle players to authenticate on a native PC platform(Steam/Epic) and the PlayStation platform,</para>
        /// <para>link their accounts, and provide support for platform sync with a valid third-party platform access token.</para>
        /// <para>## Given a valid native ticket and empty simultaneous ticket, these cases fail</para>
        /// <para>- Native ticket's account is not linked AGS account yet</para>
        /// <para>- Native ticket's account is linked AGS account, but AGS account is not linked simultaneous platform yet</para>
        /// <para>- Native ticket's account is linked AGS account, AGS account is linked simultaneous platform but there is no available simultaneous token.(only if this platform is expected to store the platform token)</para>
        /// <para>## Given a valid native ticket and empty simultaneous ticket, this case succeeds</para>
        /// <para>- Native ticket's account already linked AGS account, this AGS account already linked simultaneous platform. There is valid simultaneous token.(this is required only when this simultaneous is expected to cache platform token)</para>
        /// <para>## Given a valid native ticket token and valid simultaneous ticket, these cases fail</para>
        /// <para>#### Native ticket's account is already linked with AGS account</para>
        /// <para>- Native linked AGS account is linked this simultaneous platform but is different with simultaneous ticket's account</para>
        /// <para>- Native linked AGS account is not linked with simultaneous but has a linking history with simultaneous platform and it is different with simultaneous ticket's account</para>
        /// <para>#### Native ticket's account is not linked with AGS account and Simultaneous ticket's account is already linked wth AGS account</para>
        /// <para>- Simultaneous linked AGS account is linked this native platform but is different with native ticket's account</para>
        /// <para>- Simultaneous linked AGS account is not linked with native but has a linking history with native platform and it is different with native ticket's account</para>
        /// <para>## Given a valid native ticket and valid simultaneous ticket, these cases succeed</para>
        /// <para>- Native ticket's account &amp; Simultaneous ticket's account are both not linked to AGS account yet</para>
        /// <para>- Native ticket's account &amp; Simultaneous ticket's account are already linked to same AGS account</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>appId: The application ID on the third-party platform that issued the ticket. Accepted only by platforms that authenticate their ticket against an application ID, which today means `steam` alone. Optional while the namespace is configured with a single App ID; mandatory once EnableMultipleAppIds is turned on for that platform's credential, where it must be one of the configured AppIds.</description></item>
        /// <item><description>simultaneousPlatform: Platform to authenticate on simultaneously (e.g., psn).</description></item>
        /// <item><description>simultaneousTicket: Simultaneous ticket, can be authCode,authTicket,authToken</description></item>
        /// <item><description>nativePlatform: Native PC platform ID (e.g., steam, epicgames).</description></item>
        /// <item><description>nativePlatformTicket: Authentication ticket from the native platform.</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use LoginSimultaneousAsync() instead. This is API v3, an older version kept for compatibility.")]
        // LoginSimultaneousV3 — Authenticates on two platforms simultaneously
        // POST /iam/v3/oauth/simultaneousLogin
        public async Task<IamModels.OauthmodelTokenResponse> LoginSimultaneousV3Async(
            Oauth2LoginSimultaneousV3Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/oauth/simultaneousLogin")
                .WithBearerToken(ct)
                .WithFormParamOptional("appId", req.AppId)
                .WithFormParamOptional("simultaneousPlatform", req.SimultaneousPlatform)
                .WithFormParamOptional("simultaneousTicket", req.SimultaneousTicket)
                .WithFormParam("nativePlatform", req.NativePlatform)
                .WithFormParam("nativePlatformTicket", req.NativePlatformTicket)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.OauthmodelTokenResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Generates an OAuth2 access token</summary>
        /// <remarks>
        /// <para>Generates access tokens using one of these OAuth 2.0 grant types:</para>
        /// <para>1. Grant Type == `authorization_code`:</para>
        /// <para>It generates the user token by given the authorization</para>
        /// <para>code generated by the `/iam/v3/authenticate` operation. It should also pass</para>
        /// <para>in the `redirect_uri`, which should be the same as generating the</para>
        /// <para>authorization code request.</para>
        /// <para>2. Grant Type == `password`:</para>
        /// <para>The grant type to use for authenticating a user, whether it's by email / username and password combination</para>
        /// <para>or through platform.</para>
        /// <para>3. Grant Type == `refresh_token`:</para>
        /// <para>Used to get a new access token for a valid refresh token.</para>
        /// <para>4. Grant Type == `client_credentials`:</para>
        /// <para>It generates a token by checking the client credentials provided through Authorization header.</para>
        /// <para>5. Grant Type == `urn:ietf:params:oauth:grant-type:extend_client_credentials`:</para>
        /// <para>It generates a token by checking the client credentials provided through Authorization header.</para>
        /// <para>It only allows publisher/studio namespace client.</para>
        /// <para>In generated token:</para>
        /// <para>1. There wil be no roles, namespace_roles &amp; permission.</para>
        /// <para>2. The scope defaults to 'extend'.</para>
        /// <para>3. There will have a new field 'extend_namespace', the value comes from the `extendNamespace` field in the request.</para>
        /// <para>## Access Token Content</para>
        /// <para>Following is the access token's content:</para>
        /// <para>- **namespace**. It is the namespace the token was generated from.</para>
        /// <para>- **display_name**. The display name of the sub. It is empty if the token is generated from the client credential</para>
        /// <para>- **roles**. The sub's roles. It is empty if the token is generated from the client credential</para>
        /// <para>- **namespace_roles**. The sub's roles scoped to namespace. Improvement from roles, which make the role scoped to specific namespace instead of global to publisher namespace</para>
        /// <para>- **permissions**. The sub or aud' permissions</para>
        /// <para>- **bans**. The sub's list of bans. It is used by the IAM client for validating the token.</para>
        /// <para>- **jflgs**. It stands for Justice Flags. It is a special flag used for storing additional status information regarding the sub. It is implemented as a bit mask. Following explains what each bit represents:</para>
        /// <para>- 1: Email Address Verified</para>
        /// <para>- 2: Phone Number Verified</para>
        /// <para>- 4: Anonymous</para>
        /// <para>- 8: Suspicious Login</para>
        /// <para>- **aud**. The aud is the targeted resource server.</para>
        /// <para>- **iat**. The time the token issues at. It is in Epoch time format</para>
        /// <para>- **exp**. The time the token expires. It is in Epoch time format</para>
        /// <para>- **client_id**. The UserID. The sub is omitted if the token is generated from client credential</para>
        /// <para>- **scope**. The scope of the access request, expressed as a list of space-delimited, case-sensitive strings</para>
        /// <para>## Bans</para>
        /// <para>The JWT contains user's active bans with its expiry date. List of ban types can be obtained from /bans.</para>
        /// <para>## Device Cookie Validation</para>
        /// <para>_**For grant type "password" only**_</para>
        /// <para>Device Cookie is used to protect the user account from brute force login attack, more detail from OWASP.</para>
        /// <para>The operation reads the device cookie from the **Auth-Trust-Id** header. If not found, a new cookie is generated and returned as **auth_trust_id** in the response on successful login.</para>
        /// <para>## Track Login History</para>
        /// <para>The operation tracks login history to detect suspicious login activity. Provide **Device-Id** (alphanumeric) in the request header; if absent, it defaults to "unknown".</para>
        /// <para>Align with General Data Protection Regulation in Europe, user login history will be kept within 28 days by default"</para>
        /// <para>## 2FA remember device</para>
        /// <para>To remember device for 2FA, should provide cookie: device_token or header: Device-Token</para>
        /// <para>## Response note</para>
        /// <para>If it is a user token request and user hasn't accepted required legal policy, the field `is_comply` will be false in response and responsed token will have no permission.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>additionalData: Metadata passed to the login success event.</description></item>
        /// <item><description>client_id: Client Id (used with grant type 'authorization_code')</description></item>
        /// <item><description>client_secret: Confidential Client Secret (used with grant type 'authorization_code' when using confidential client with client_secret_post authentication method, i.e. not using HTTP Basic authentication)</description></item>
        /// <item><description>code: The authorization code received from the authorization server (used with grant type 'authorization_code')</description></item>
        /// <item><description>code_verifier: Code verifier received from the authorization server</description></item>
        /// <item><description>extendNamespace: Extend namespace, Used on grant type 'urn:ietf:params:oauth:grant-type:extend_client_credentials'.</description></item>
        /// <item><description>extend_exp: Whether to extend the refresh token lifetime. Only available for grant type 'password'.</description></item>
        /// <item><description>password: Password (used with grant type 'password')</description></item>
        /// <item><description>redirect_uri: Redirect URI (used with grant type 'authorization_code')</description></item>
        /// <item><description>refresh_token: Refresh Token (used with grant type 'refresh_token'). This field is optional if the request header provides the "refresh_token" cookie</description></item>
        /// <item><description>scope: Access token scopes to request. Separate values with whitespace. Used with grant types `password` and `client_credentials`.</description></item>
        /// <item><description>username: User Name (used with grant type 'password')</description></item>
        /// <item><description>grant_type: OAuth 2.0 grant type. Supported values: authorization_code, password, refresh_token, client_credentials.</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use GrantTokenAsync() instead. This is API v3, an older version kept for compatibility.")]
        // GrantTokenV3 — Generates an OAuth2 access token
        // POST /iam/v3/oauth/token
        public async Task<IamModels.OauthmodelTokenWithDeviceCookieResponse> GrantTokenV3Async(
            Oauth2GrantTokenV3Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/oauth/token")
                .WithBasicAuth(_sdk.Config.ClientID(), _sdk.Config.ClientSecret())
                .WithFormParamOptional("additionalData", req.AdditionalData)
                .WithFormParamOptional("client_id", req.ClientId)
                .WithFormParamOptional("client_secret", req.ClientSecret)
                .WithFormParamOptional("code", req.Code)
                .WithFormParamOptional("code_verifier", req.CodeVerifier)
                .WithFormParamOptional("extendNamespace", req.ExtendNamespace)
                .WithFormParamOptional("extend_exp", req.ExtendExp?.ToString().ToLower())
                .WithFormParamOptional("password", req.Password)
                .WithFormParamOptional("redirect_uri", req.RedirectUri)
                .WithFormParamOptional("refresh_token", req.RefreshToken)
                .WithFormParamOptional("scope", req.Scope)
                .WithFormParamOptional("username", req.Username)
                .WithFormParam("grant_type", req.GrantType)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.OauthmodelTokenWithDeviceCookieResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Verifies an OAuth2 token</summary>
        /// <remarks>
        /// <para>Verifies a token and returns its claims if valid.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>token: Access or refresh token to verify.</description></item>
        /// </list>
        /// </remarks>
        // VerifyToken — Verifies an OAuth2 token
        // POST /iam/v3/oauth/verify
        public async Task<IamModels.OauthmodelTokenResponse> VerifyTokenAsync(
            Oauth2VerifyTokenRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/oauth/verify")
                .WithBasicAuth(_sdk.Config.ClientID(), _sdk.Config.ClientSecret())
                .WithFormParam("token", req.Token)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.OauthmodelTokenResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Authenticates a user via a third-party platform</summary>
        /// <remarks>
        /// <para>Authenticates a user via a third-party platform. Deactivated or login-banned users cannot log in.</para>
        /// <para>If already linked with justice account or match SSO condition, will redirect to client's redirect URL with code. then invoke '/iam/v3/oauth/token' with grant_type=authorization_code</para>
        /// <para>If already not linked with justice account and not match SSO condition, will redirect to client's account linking page</para>
        /// <para>## Supported platforms:</para>
        /// <para>- **steamopenid**Steam login page redirects to this operation after login success</para>
        /// <para>as defined in the openID request parameter `openid.return_to` when request login to steam</para>
        /// <para>https://openid.net/specs/openid-authentication-2_0.html#anchor27</para>
        /// <para>- **ps4web**PS4 login page redirects to this operation after login success</para>
        /// <para>as defined in the authorization request parameter `redirect_uri`</para>
        /// <para>https://ps4.siedev.net/resources/documents/WebAPI/1/Auth_WebAPI-Reference/0002.html#0GetAccessTokenUsingAuthorizationCode</para>
        /// <para>- **xblweb**XBL login page redirects to this operation after login success</para>
        /// <para>as defined in the authorization request parameter `redirect_uri`</para>
        /// <para>- **epicgames**Epicgames login page redirects to this operation after login success</para>
        /// <para>or an error occurred. If error, it redirects to the login page.</para>
        /// <para>- **twitch**Twitch login page redirects to this operation after login success</para>
        /// <para>as defined in the authorization request parameter `redirect_uri`</para>
        /// <para>- **facebook**Facebook login page redirects to this operation after login success</para>
        /// <para>as defined in the authorization request parameter `redirect_uri`</para>
        /// <para>- **google**Google login page redirects to this operation after login success</para>
        /// <para>as defined in the authorization request parameter `redirect_uri`</para>
        /// <para>- **snapchat**Snapchat login page redirects to this operation after login success</para>
        /// <para>as defined in the authorization request parameter `redirect_uri`</para>
        /// <para>- **discord**Discord login page redirects to this operation after login success</para>
        /// <para>as defined in the authorization request parameter `redirect_uri`</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// <item><description>code: The authorization code from 3rd party OAuth server</description></item>
        /// <item><description>error: The error message from 3rd party OAuth server</description></item>
        /// <item><description>openid_assoc_handle: [steamopenid] Steam OpenID response parameters https://openid.net/specs/openid-authentication-2_0.html#positive_assertions</description></item>
        /// <item><description>openid_claimed_id: [steamopenid] Steam OpenID response parameters https://openid.net/specs/openid-authentication-2_0.html#positive_assertions</description></item>
        /// <item><description>openid_identity: [steamopenid] Steam OpenID response parameters https://openid.net/specs/openid-authentication-2_0.html#positive_assertions</description></item>
        /// <item><description>openid_mode: [steamopenid] Steam OpenID response parameters https://openid.net/specs/openid-authentication-2_0.html#positive_assertions</description></item>
        /// <item><description>openid_ns: [steamopenid] Steam OpenID response parameters https://openid.net/specs/openid-authentication-2_0.html#positive_assertions</description></item>
        /// <item><description>openid_op_endpoint: [steamopenid] Steam OpenID response parameters https://openid.net/specs/openid-authentication-2_0.html#positive_assertions</description></item>
        /// <item><description>openid_response_nonce: [steamopenid] Steam OpenID response parameters https://openid.net/specs/openid-authentication-2_0.html#positive_assertions</description></item>
        /// <item><description>openid_return_to: [steamopenid] Steam OpenID response parameters https://openid.net/specs/openid-authentication-2_0.html#positive_assertions</description></item>
        /// <item><description>openid_sig: [steamopenid] Steam OpenID response parameters https://openid.net/specs/openid-authentication-2_0.html#positive_assertions</description></item>
        /// <item><description>openid_signed: [steamopenid] Steam OpenID response parameters https://openid.net/specs/openid-authentication-2_0.html#positive_assertions</description></item>
        /// <item><description>state: State value containing the authorization request ID, used to match this callback to the original authorization request.</description></item>
        /// </list>
        /// </remarks>
        // AuthenticatePlatform — Authenticates a user via a third-party platform
        // GET /iam/v3/platforms/{platformId}/authenticate
        public async Task<string> AuthenticatePlatformAsync(
            Oauth2AuthenticatePlatformRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/platforms/{platformId}/authenticate")
                .WithPathParam("platformId", req.PlatformId)
                .WithBearerToken(ct)
                .WithQueryParam("state", req.State)
                .WithQueryParamOptional("code", req.Code)
                .WithQueryParamOptional("error", req.Error)
                .WithQueryParamOptional("openid.assoc_handle", req.OpenidAssocHandle)
                .WithQueryParamOptional("openid.claimed_id", req.OpenidClaimedId)
                .WithQueryParamOptional("openid.identity", req.OpenidIdentity)
                .WithQueryParamOptional("openid.mode", req.OpenidMode)
                .WithQueryParamOptional("openid.ns", req.OpenidNs)
                .WithQueryParamOptional("openid.op_endpoint", req.OpenidOpEndpoint)
                .WithQueryParamOptional("openid.response_nonce", req.OpenidResponseNonce)
                .WithQueryParamOptional("openid.return_to", req.OpenidReturnTo)
                .WithQueryParamOptional("openid.sig", req.OpenidSig)
                .WithQueryParamOptional("openid.signed", req.OpenidSigned)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            var locs = resp.Headers.ContainsKey("Location") ? resp.Headers["Location"] : null;
return locs != null && locs.Count > 0 ? locs[0] : "";
        }

        /// <summary>Verifies a third-party platform token</summary>
        /// <remarks>
        /// <para>Verifies the third-party platform token. For some platforms, also refreshes the token stored in IAM. Does not generate any event or AccelByte access/refresh token.</para>
        /// <para>Game clients can use this to refresh a third-party token when a platform token not found error occurs (for example, a 404 from IAP/DLC).</para>
        /// <para>## Platforms will refresh stored token:</para>
        /// <para>- **twitch**: The `platform_token`'s value is the authorization code returned by Twitch OAuth.</para>
        /// <para>- **epicgames**: The `platform_token`'s value is an access-token or authorization code obtained from Epicgames EOS Account Service.</para>
        /// <para>- **ps4**: The `platform_token`'s value is the authorization code returned by Sony OAuth.</para>
        /// <para>- **ps5**: The `platform_token`'s value is the authorization code returned by Sony OAuth.</para>
        /// <para>- **amazon**: The `platform_token`'s value is authorization code.</para>
        /// <para>- **awscognito**: The `platform_token`'s value is the aws cognito access token or id token (JWT).</para>
        /// <para>- **live**: The `platform_token`'s value is xbox XSTS token</para>
        /// <para>- **snapchat**: The `platform_token`'s value is the authorization code returned by Snapchat OAuth.</para>
        /// <para>- **for specific generic oauth (OIDC)**: The `platform_token`'s value should be the same type as created OIDC auth type whether auth code, idToken, or bearerToken.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// <item><description>appId: The application ID on the third-party platform that issued the ticket. Accepted only by platforms that authenticate their ticket against an application ID, which today means `steam` alone. Optional while the namespace is configured with a single App ID; mandatory once EnableMultipleAppIds is turned on for that platform's credential, where it must be one of the configured AppIds.</description></item>
        /// <item><description>platform_token: The token obtained from the third-party platform. Accepted format varies by platform; see the operation description for details.</description></item>
        /// </list>
        /// </remarks>
        // VerifyPlatformToken — Verifies a third-party platform token
        // POST /iam/v3/platforms/{platformId}/token/verify
        public async Task<IamModels.OauthmodelPlatformTokenRefreshResponse> VerifyPlatformTokenAsync(
            Oauth2VerifyPlatformTokenRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/platforms/{platformId}/token/verify")
                .WithPathParam("platformId", req.PlatformId)
                .WithBearerToken(ct)
                .WithFormParamOptional("appId", req.AppId)
                .WithFormParam("platform_token", req.PlatformToken)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.OauthmodelPlatformTokenRefreshResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Generates a target token by exchanging a code</summary>
        /// <remarks>
        /// <para>Generates a target token by exchanging a code from a previous token request. Requires a basic header with ClientID and Secret matching the ClientID used in `/iam/v3/namespace/{namespace}/token/request`. Generate the code using `/iam/v3/namespace/{namespace}/token/request`.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>additionalData: Info passed to the login success event.</description></item>
        /// <item><description>code: Code from request target token response</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use ExchangeTokenAsync() instead. This is API v3, an older version kept for compatibility.")]
        // ExchangeTokenV3 — Generates a target token by exchanging a code
        // POST /iam/v3/token/exchange
        public async Task<IamModels.OauthmodelTokenResponse> ExchangeTokenV3Async(
            Oauth2ExchangeTokenV3Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/token/exchange")
                .WithBasicAuth(_sdk.Config.ClientID(), _sdk.Config.ClientSecret())
                .WithFormParamOptional("additionalData", req.AdditionalData)
                .WithFormParam("code", req.Code)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.OauthmodelTokenResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Handles the forward redirect for account upgrade</summary>
        /// <remarks>
        /// <para>In login website based flow, after account upgraded, we need this API to handle the forward</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>client_id: OAuth client ID for the upgrade flow.</description></item>
        /// <item><description>upgrade_success_token: Token returned on successful account upgrade.</description></item>
        /// </list>
        /// </remarks>
        // HandleWebUpgradeForward — Handles the forward redirect for account upgrade
        // POST /iam/v3/upgrade/forward
        public async Task<string> HandleWebUpgradeForwardAsync(
            Oauth2HandleWebUpgradeForwardRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/upgrade/forward")
                .WithBearerToken(ct)
                .WithFormParamOptional("client_id", req.ClientId)
                .WithFormParam("upgrade_success_token", req.UpgradeSuccessToken)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            var locs = resp.Headers.ContainsKey("Location") ? resp.Headers["Location"] : null;
return locs != null && locs.Count > 0 ? locs[0] : "";
        }

        /// <summary>Authenticates a user and links a platform account</summary>
        /// <remarks>
        /// <para>Authenticates a user account and links a platform account. Validates the user's email or username and password.</para>
        /// <para>If the user has 2FA enabled, verify the returned `mfa_token` using the MFA verify operation.</para>
        /// <para>## Device Cookie Validation</para>
        /// <para>Device Cookie protects the user account from brute force login attacks, [more detail from OWASP](https://owasp.org/www-community/Slow_Down_Online_Guessing_Attacks_with_Device_Cookies).</para>
        /// <para>Reads the device cookie from cookie **auth-trust-id**. If no device cookie exists, generates a new one and sets it into the cookie on successful authentication.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>extend_exp: Whether to extend the refresh token's lifetime.</description></item>
        /// <item><description>client_id: OAuth client ID.</description></item>
        /// <item><description>linkingToken: Platform linking Token</description></item>
        /// <item><description>password: Account password</description></item>
        /// <item><description>username: Account username</description></item>
        /// </list>
        /// </remarks>
        // AuthenticateWithLink — Authenticates a user and links a platform account
        // POST /iam/v4/oauth/authenticateWithLink
        public async Task<Oauth2AuthenticateWithLinkResult> AuthenticateWithLinkAsync(
            Oauth2AuthenticateWithLinkRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/oauth/authenticateWithLink")
                .WithBearerToken(ct)
                .WithFormParamOptional("extend_exp", req.ExtendExp?.ToString().ToLower())
                .WithFormParam("client_id", req.ClientId)
                .WithFormParam("linkingToken", req.LinkingToken)
                .WithFormParam("password", req.Password)
                .WithFormParam("username", req.Username)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            var result = new Oauth2AuthenticateWithLinkResult();
            if (resp.StatusCode == 202)
            {
                result.Accepted = JsonConvert.DeserializeObject<IamModels.OauthmodelLoginQueueTicketResponse>(
                    Encoding.UTF8.GetString(resp.Body));
                return result;
            }
            result.Ok = JsonConvert.DeserializeObject<IamModels.OauthmodelTokenResponse>(
                Encoding.UTF8.GetString(resp.Body));
            return result;
        }

        /// <summary>Creates a headless account after platform authentication and returns a token</summary>
        /// <remarks>
        /// <para>Creates a headless account after authenticating with a third-party platform, and returns an access token. The `linkingToken` comes from the platform token operation when the platform account has no linked AccelByte account.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>additionalData: Supplemental information passed to the login success event.</description></item>
        /// <item><description>extend_exp: Whether to extend the refresh token's lifetime.</description></item>
        /// <item><description>linkingToken: Platform linking Token</description></item>
        /// </list>
        /// </remarks>
        // GenerateTokenForHeadlessAccount — Creates a headless account after platform authentication and returns a token
        // POST /iam/v4/oauth/headless/token
        public async Task<Oauth2GenerateTokenForHeadlessAccountResult> GenerateTokenForHeadlessAccountAsync(
            Oauth2GenerateTokenForHeadlessAccountRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/oauth/headless/token")
                .WithBearerToken(ct)
                .WithFormParamOptional("additionalData", req.AdditionalData)
                .WithFormParamOptional("extend_exp", req.ExtendExp?.ToString().ToLower())
                .WithFormParam("linkingToken", req.LinkingToken)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            var result = new Oauth2GenerateTokenForHeadlessAccountResult();
            if (resp.StatusCode == 202)
            {
                result.Accepted = JsonConvert.DeserializeObject<IamModels.OauthmodelLoginQueueTicketResponse>(
                    Encoding.UTF8.GetString(resp.Body));
                return result;
            }
            result.Ok = JsonConvert.DeserializeObject<IamModels.OauthmodelTokenResponse>(
                Encoding.UTF8.GetString(resp.Body));
            return result;
        }

        /// <summary>Verifies a 2FA code during login</summary>
        /// <remarks>
        /// <para>Verifies the 2FA code during the login flow.</para>
        /// <para>## 2FA remember device</para>
        /// <para>To persist device trust for 2FA, provide cookie: device_token or header: Device-Token.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>code: The 2FA verification code.</description></item>
        /// <item><description>factor: The 2FA method used.</description></item>
        /// <item><description>mfaToken: The MFA token received from the login operation.</description></item>
        /// <item><description>rememberDevice: Whether to remember this device and skip 2FA on future logins.</description></item>
        /// </list>
        /// </remarks>
        // VerifyMfaCode — Verifies a 2FA code during login
        // POST /iam/v4/oauth/mfa/verify
        public async Task<Oauth2VerifyMfaCodeResult> VerifyMfaCodeAsync(
            Oauth2VerifyMfaCodeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/oauth/mfa/verify")
                .WithBearerToken(ct)
                .WithFormParam("code", req.Code)
                .WithFormParam("factor", req.Factor)
                .WithFormParam("mfaToken", req.MfaToken)
                .WithFormParam("rememberDevice", req.RememberDevice.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            var result = new Oauth2VerifyMfaCodeResult();
            if (resp.StatusCode == 202)
            {
                result.Accepted = JsonConvert.DeserializeObject<IamModels.OauthmodelLoginQueueTicketResponse>(
                    Encoding.UTF8.GetString(resp.Body));
                return result;
            }
            result.Ok = JsonConvert.DeserializeObject<IamModels.OauthmodelTokenResponse>(
                Encoding.UTF8.GetString(resp.Body));
            return result;
        }

        /// <summary>Generates an OAuth2 access token using a third-party platform credential</summary>
        /// <remarks>
        /// <para>Performs a token grant using a third-party platform credential, e.g. Steam, Justice. Automatically creates an account if the platform has no existing account.</para>
        /// <para>Requires Basic access authentication using client ID and client secret in the Authorization header. For publisher-game namespace schema: specify either platform_token or device_id. Device token grants use the device_id parameter against the game namespace. Other third-party platform token grants use platform_token against the publisher namespace.</para>
        /// <para>## 2FA remember device</para>
        /// <para>To remember device for 2FA, provide cookie: device_token or header: Device-Token</para>
        /// <para>## Supported platforms:</para>
        /// <para>- **steam**: The platform_token's value is the binary ticket returned by Steam.</para>
        /// <para>If this ticket was generated by Steam GetAuthTicketForWebApi with version &gt;= 1.57, then platform token should use this style: `{identity}:{ticket}`, the `{identity}` was the parameter to call GetAuthTicketForWebApi when the ticket was created. Note: Do not contain `:` in this `{identity}`.</para>
        /// <para>- **steamopenid**: Steam's user authentication method using OpenID 2.0. The platform_token's value is URL generated by Steam on web authentication</para>
        /// <para>- **facebook**: The platform_token's value is the authorization code returned by Facebook OAuth</para>
        /// <para>- **google**: The platform_token's value is the authorization code or `idToken` returned by Google OAuth</para>
        /// <para>- **googleplaygames**: The platform_token's value is the authorization code or `idToken` returned by Google play games OAuth</para>
        /// <para>- **oculus**: The platform_token's value is a string composed of Oculus's user ID and the nonce separated by a colon (:).</para>
        /// <para>- **twitch**: The platform_token's value is the authorization code returned by Twitch OAuth.</para>
        /// <para>- **discord**: The platform_token's value is the authorization code returned by Discord OAuth</para>
        /// <para>- **android**: The device_id is the Android's device ID</para>
        /// <para>- **ios**: The device_id is the iOS's device ID.</para>
        /// <para>- **apple**: The platform_token's value is the authorization code or `idToken` returned by Apple OAuth.(We will use this code to generate APP token)</para>
        /// <para>- **device**: Every device that does'nt run Android and iOS is categorized as a device. The device_id is the device's ID.</para>
        /// <para>- **justice**: The platform_token's value is the designated user's access token.</para>
        /// <para>- **epicgames**: The platform_token's value is an access-token or authorization code obtained from Epicgames EOS Account Service.</para>
        /// <para>- **ps4**: The platform_token's value is the authorization code returned by Sony OAuth.</para>
        /// <para>- **ps5**: The platform_token's value is the authorization code returned by Sony OAuth.</para>
        /// <para>- **nintendo**: The platform_token's value is the id_token returned by Nintendo OAuth.</para>
        /// <para>- **awscognito**: The platform_token's value is the aws cognito access token or id token (JWT).</para>
        /// <para>- **live**: The platform_token's value is xbox XSTS token</para>
        /// <para>- **xblweb**: The platform_token's value is code returned by xbox after login</para>
        /// <para>- **netflix**: The platform_token's value is GAT (Gamer Access Token) returned by Netflix backend</para>
        /// <para>- **snapchat**: The platform_token's value is the authorization code returned by Snapchat OAuth.</para>
        /// <para>- **for specific generic oauth (OIDC)**: The platform_token's value should be the same type as created OIDC auth type whether it is auth code, `idToken`, or `bearerToken`.</para>
        /// <para>## Account Group</para>
        /// <para>Platforms are grouped into account groups. The accounts on these platforms have the same platform user id.</para>
        /// <para>Login using one of these platform will returns the same IAM user.</para>
        /// <para>Following is the current registered account grouping:</para>
        /// <para>- Steam group(steamnetwork):</para>
        /// <para>- steam</para>
        /// <para>- steamopenid</para>
        /// <para>- PSN group(psn)</para>
        /// <para>- ps4web</para>
        /// <para>- ps4</para>
        /// <para>- ps5</para>
        /// <para>- XBOX group(xbox)</para>
        /// <para>- live</para>
        /// <para>- xblweb</para>
        /// <para>- Oculus group(oculusgroup)</para>
        /// <para>- oculus</para>
        /// <para>- oculusweb</para>
        /// <para>## Access Token Content</para>
        /// <para>Following is the access token's content:</para>
        /// <para>- **namespace**. It is the namespace the token was generated from.</para>
        /// <para>- **display_name**. The display name of the sub. It is empty if the token is generated from the client credential</para>
        /// <para>- **roles**. The sub's roles. It is empty if the token is generated from the client credential</para>
        /// <para>- **namespace_roles**. The sub's roles scoped to namespace. Improvement from roles, which make the role scoped to specific namespace instead of global to publisher namespace</para>
        /// <para>- **permissions**. The sub or aud' permissions</para>
        /// <para>- **bans**. The sub's list of bans. The IAM client uses it to validate the token.</para>
        /// <para>- **jflgs**. It stands for Justice Flags. It is a special flag used for storing additional status information regarding the sub. It is implemented as a bit mask. Following explains what each bit represents:</para>
        /// <para>- 1: Email Address Verified</para>
        /// <para>- 2: Phone Number Verified</para>
        /// <para>- 4: Anonymous</para>
        /// <para>- 8: Suspicious Login</para>
        /// <para>- **aud**. The aud is the client ID.</para>
        /// <para>- **iat**. The time the token issues at. It is in Epoch time format</para>
        /// <para>- **exp**. The time the token expires. It is in Epoch time format</para>
        /// <para>- **sub**. The UserID. The sub is omitted if the token is generated from client credential</para>
        /// <para>## Bans</para>
        /// <para>The JWT contains user's active bans with its expiry date. List of ban types can be obtained from /bans.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// <item><description>code_challenge: Value generated by transforming code verifier using code challenge method.</description></item>
        /// <item><description>code_challenge_method: The method used to transform the code verifier into a code challenge.</description></item>
        /// <item><description>additionalData: Supplemental information passed to the login success event.</description></item>
        /// <item><description>appId: The application ID on the third-party platform that issued the ticket. Accepted only by platforms that authenticate their ticket against an application ID, which today means `steam` alone. Optional while the namespace is configured with a single App ID; mandatory once EnableMultipleAppIds is turned on for that platform's credential, where it must be one of the configured AppIds.</description></item>
        /// <item><description>client_id: Client ID, only accept UUID version 4 without hyphen</description></item>
        /// <item><description>code_verifier: RFC 7636 PKCE code verifier. Required when the platform authorization code was requested with a code_challenge, as the Discord Social SDK does by default on Android and Meta Quest. Must be 43 to 128 unreserved characters.</description></item>
        /// <item><description>createHeadless: If directly create new account when not linked yet</description></item>
        /// <item><description>device_id: Device/hardware identifier</description></item>
        /// <item><description>macAddress: Mac address of device</description></item>
        /// <item><description>platform_token: Token from platform auth</description></item>
        /// <item><description>redirect_uri: The same redirect URI the client used when it requested the platform authorization code. Only read together with code_verifier, and required by platforms that verify the redirect URI at token exchange. Defaults to the redirect URI configured on the platform client when omitted.</description></item>
        /// <item><description>serviceLabel: Service label used to verify the PSN app when AppId applies to ps5 or ps4.</description></item>
        /// <item><description>skipSetCookie: If need skip set cookie. Default is false</description></item>
        /// </list>
        /// </remarks>
        // GrantByPlatform — Generates an OAuth2 access token using a third-party platform credential
        // POST /iam/v4/oauth/platforms/{platformId}/token
        public async Task<Oauth2GrantByPlatformResult> GrantByPlatformAsync(
            Oauth2GrantByPlatformRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/oauth/platforms/{platformId}/token")
                .WithPathParam("platformId", req.PlatformId)
                .WithBasicAuth(_sdk.Config.ClientID(), _sdk.Config.ClientSecret())
                .WithQueryParamOptional("code_challenge", req.CodeChallenge)
                .WithQueryParamOptional("code_challenge_method", req.CodeChallengeMethod)
                .WithFormParamOptional("additionalData", req.AdditionalData)
                .WithFormParamOptional("appId", req.AppId)
                .WithFormParamOptional("client_id", req.ClientId)
                .WithFormParamOptional("code_verifier", req.CodeVerifier)
                .WithFormParamOptional("createHeadless", req.CreateHeadless?.ToString().ToLower())
                .WithFormParamOptional("device_id", req.DeviceId)
                .WithFormParamOptional("macAddress", req.MacAddress)
                .WithFormParamOptional("platform_token", req.PlatformToken)
                .WithFormParamOptional("redirect_uri", req.RedirectUri)
                .WithFormParamOptional("serviceLabel", req.ServiceLabel?.ToString())
                .WithFormParamOptional("skipSetCookie", req.SkipSetCookie?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            var result = new Oauth2GrantByPlatformResult();
            if (resp.StatusCode == 202)
            {
                result.Accepted = JsonConvert.DeserializeObject<IamModels.OauthmodelLoginQueueTicketResponse>(
                    Encoding.UTF8.GetString(resp.Body));
                return result;
            }
            result.Ok = JsonConvert.DeserializeObject<IamModels.OauthmodelTokenResponse>(
                Encoding.UTF8.GetString(resp.Body));
            return result;
        }

        /// <summary>Authenticates using simultaneous platform credentials</summary>
        /// <remarks>
        /// <para>**This operation is in ALPHA. Do not use it in production; contact AccelByte support for inquiries.**</para>
        /// <para>Simultaneous login flow.</para>
        /// <para>The primary goals of this project are to entitle players to authenticate on a native PC platform (Steam/Epic) and the PlayStation platform,</para>
        /// <para>link their accounts, and provide support for platform sync with a valid 3rd platform access token.</para>
        /// <para>## Given a valid native ticket and empty simultaneous ticket, these cases will fail</para>
        /// <para>- Native ticket's account is not linked to an AGS account yet</para>
        /// <para>- Native ticket's account is linked to an AGS account, but the AGS account is not linked to the simultaneous platform yet</para>
        /// <para>- Native ticket's account is linked to an AGS account, the AGS account is linked to the simultaneous platform, but there is no available simultaneous token (only when this platform is configured to store the platform token)</para>
        /// <para>## Given a valid native ticket and empty simultaneous ticket, this case will succeed</para>
        /// <para>- Native ticket's account is already linked to an AGS account, this AGS account is already linked to the simultaneous platform, and there is a valid simultaneous token (required only when this platform is configured to cache the platform token)</para>
        /// <para>## Given a valid native ticket token and valid simultaneous ticket, these cases will fail</para>
        /// <para>#### Native ticket's account is already linked with AGS account</para>
        /// <para>- Native linked AGS account is linked to this simultaneous platform but is different from the simultaneous ticket's account</para>
        /// <para>- Native linked AGS account is not linked with simultaneous but has a linking history with the simultaneous platform and it is different from the simultaneous ticket's account</para>
        /// <para>#### Native ticket's account is not linked with AGS account and Simultaneous ticket's account is already linked with AGS account</para>
        /// <para>- Simultaneous linked AGS account is linked to this native platform but is different from the native ticket's account</para>
        /// <para>- Simultaneous linked AGS account is not linked with native but has a linking history with the native platform and it is different from the native ticket's account</para>
        /// <para>## Given a valid native ticket and valid simultaneous ticket, these cases will succeed</para>
        /// <para>- Native ticket's account &amp; Simultaneous ticket's account are both not linked to an AGS account yet</para>
        /// <para>- Native ticket's account &amp; Simultaneous ticket's account are already linked to the same AGS account</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>code_challenge: Value generated by transforming code verifier using code challenge method.</description></item>
        /// <item><description>code_challenge_method: The method used to transform the code verifier into a code challenge.</description></item>
        /// <item><description>appId: The application ID on the third-party platform that issued the ticket. Accepted only by platforms that authenticate their ticket against an application ID, which today means `steam` alone. Optional while the namespace is configured with a single App ID; mandatory once EnableMultipleAppIds is turned on for that platform's credential, where it must be one of the configured AppIds.</description></item>
        /// <item><description>simultaneousPlatform: Identifier of the simultaneous platform.</description></item>
        /// <item><description>simultaneousTicket: Simultaneous ticket, can be authCode,authTicket,authToken</description></item>
        /// <item><description>nativePlatform: Identifier of the native PC platform.</description></item>
        /// <item><description>nativePlatformTicket: Authentication ticket from the native PC platform.</description></item>
        /// </list>
        /// </remarks>
        // LoginSimultaneous — Authenticates using simultaneous platform credentials
        // POST /iam/v4/oauth/simultaneousLogin
        public async Task<Oauth2LoginSimultaneousResult> LoginSimultaneousAsync(
            Oauth2LoginSimultaneousRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/oauth/simultaneousLogin")
                .WithBearerToken(ct)
                .WithQueryParamOptional("code_challenge", req.CodeChallenge)
                .WithQueryParamOptional("code_challenge_method", req.CodeChallengeMethod)
                .WithFormParamOptional("appId", req.AppId)
                .WithFormParamOptional("simultaneousPlatform", req.SimultaneousPlatform)
                .WithFormParamOptional("simultaneousTicket", req.SimultaneousTicket)
                .WithFormParam("nativePlatform", req.NativePlatform)
                .WithFormParam("nativePlatformTicket", req.NativePlatformTicket)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            var result = new Oauth2LoginSimultaneousResult();
            if (resp.StatusCode == 202)
            {
                result.Accepted = JsonConvert.DeserializeObject<IamModels.OauthmodelLoginQueueTicketResponse>(
                    Encoding.UTF8.GetString(resp.Body));
                return result;
            }
            result.Ok = JsonConvert.DeserializeObject<IamModels.OauthmodelTokenResponse>(
                Encoding.UTF8.GetString(resp.Body));
            return result;
        }

        /// <summary>Generates an OAuth2 access token</summary>
        /// <remarks>
        /// <para>Supports grant type:</para>
        /// <para>1. Grant Type == `authorization_code`:</para>
        /// <para>It generates the user token by given the authorization</para>
        /// <para>code generated by the authentication flow. It should also pass</para>
        /// <para>in the redirect_uri, which should be the same as generating the</para>
        /// <para>authorization code request.</para>
        /// <para>2. Grant Type == `password`:</para>
        /// <para>The grant type to use for authenticating a user, whether it's by email / username and password combination</para>
        /// <para>or through platform.</para>
        /// <para>3. Grant Type == `refresh_token`:</para>
        /// <para>Used to get a new access token for a valid refresh token.</para>
        /// <para>4. Grant Type == `client_credentials`:</para>
        /// <para>It generates a token by checking the client credentials provided through Authorization header.</para>
        /// <para>5. Grant Type == `urn:ietf:params:oauth:grant-type:extend_client_credentials`:</para>
        /// <para>It generates a token by checking the client credentials provided through Authorization header.</para>
        /// <para>It only allows publisher/studio namespace client.</para>
        /// <para>In generated token:</para>
        /// <para>1. There will be no roles, namespace_roles &amp; permission.</para>
        /// <para>2. The scope defaults to 'extend'.</para>
        /// <para>3. There will have a new field 'extend_namespace', the value is from the token request.</para>
        /// <para>6. Grant Type == `urn:ietf:params:oauth:grant-type:login_queue_ticket`:</para>
        /// <para>It generates a token by validating the login queue ticket against login queue service.</para>
        /// <para>## Access Token Content</para>
        /// <para>Following is the access token's content:</para>
        /// <para>- **namespace**. It is the namespace the token was generated from.</para>
        /// <para>- **display_name**. The display name of the sub. It is empty if the token is generated from the client credential</para>
        /// <para>- **roles**. The sub's roles. It is empty if the token is generated from the client credential</para>
        /// <para>- **namespace_roles**. The sub's roles scoped to namespace. Improvement from roles, which make the role scoped to specific namespace instead of global to publisher namespace</para>
        /// <para>- **permissions**. The sub or aud' permissions</para>
        /// <para>- **bans**. The sub's list of bans. It is used by the IAM client for validating the token.</para>
        /// <para>- **jflgs**. It stands for Justice Flags. It is a special flag used for storing additional status information regarding the sub. It is implemented as a bit mask. Following explains what each bit represents:</para>
        /// <para>- 1: Email Address Verified</para>
        /// <para>- 2: Phone Number Verified</para>
        /// <para>- 4: Anonymous</para>
        /// <para>- 8: Suspicious Login</para>
        /// <para>- **aud**. The aud is the targeted resource server.</para>
        /// <para>- **iat**. The time the token issues at. It is in Epoch time format</para>
        /// <para>- **exp**. The time the token expires. It is in Epoch time format</para>
        /// <para>- **client_id**. The UserID. The sub is omitted if the token is generated from client credential</para>
        /// <para>- **scope**. The scope of the access request, expressed as a list of space-delimited, case-sensitive strings</para>
        /// <para>## Bans</para>
        /// <para>The JWT contains user's active bans with its expiry date. List of ban types can be obtained from /bans.</para>
        /// <para>## Device Cookie Validation</para>
        /// <para>_**For grant type "password" only**_</para>
        /// <para>Device Cookie protects the user account from brute force login attacks, more detail from OWASP.</para>
        /// <para>Reads the device cookie from request header **Auth-Trust-Id**. If no device cookie exists, it generates a new one and sets it into response body **auth_trust_id** when login succeeds.</para>
        /// <para>## Track Login History</para>
        /// <para>Tracks login history to detect suspicious login activity, please provide **Device-Id** (alphanumeric) in request header parameter otherwise it will set to "unknown".</para>
        /// <para>Align with General Data Protection Regulation in Europe, user login history is retained for up to 28 days by default"</para>
        /// <para>## 2FA remember device</para>
        /// <para>To remember device for 2FA, should provide cookie: device_token or header: Device-Token</para>
        /// <para>## Response note</para>
        /// <para>If it is a user token request and user hasn't accepted required legal policy, the field `is_comply` will be false in response and returned token will have no permission.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>code_challenge: Value generated by transforming code verifier using code challenge method.</description></item>
        /// <item><description>code_challenge_method: The method used to transform the code verifier into a code challenge.</description></item>
        /// <item><description>additionalData: Supplemental information passed to the login success event.</description></item>
        /// <item><description>client_id: Client Id (used with grant type 'authorization_code')</description></item>
        /// <item><description>client_secret: Confidential Client Secret (used with grant type 'authorization_code' when using confidential client with client_secret_post authentication method, i.e. not using HTTP Basic authentication)</description></item>
        /// <item><description>code: The authorization code received from the authorization server (used with grant type 'authorization_code')</description></item>
        /// <item><description>code_verifier: Code verifier received from the authorization server</description></item>
        /// <item><description>extendNamespace: Extend namespace, Used on grant type 'urn:ietf:params:oauth:grant-type:extend_client_credentials'.</description></item>
        /// <item><description>extend_exp: Whether to extend the refresh token's lifetime. Only applies to the password grant type.</description></item>
        /// <item><description>login_queue_ticket: Login queue ticket(used with grant type `urn:ietf:params:oauth:grant-type:login_queue_ticket`)</description></item>
        /// <item><description>password: Password (used with grant type 'password')</description></item>
        /// <item><description>redirect_uri: Redirect URI (used with grant type 'authorization_code')</description></item>
        /// <item><description>refresh_token: Refresh Token (used with grant type 'refresh_token'). This field is optional if the request header provides the "refresh_token" cookie</description></item>
        /// <item><description>scope: Scope of the access token when using the `password` or `client_credentials` grant type. Values are space-delimited.</description></item>
        /// <item><description>username: User Name (used with grant type 'password')</description></item>
        /// <item><description>grant_type: The OAuth2 grant type.</description></item>
        /// </list>
        /// </remarks>
        // GrantToken — Generates an OAuth2 access token
        // POST /iam/v4/oauth/token
        public async Task<Oauth2GrantTokenResult> GrantTokenAsync(
            Oauth2GrantTokenRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/oauth/token")
                .WithBasicAuth(_sdk.Config.ClientID(), _sdk.Config.ClientSecret())
                .WithQueryParamOptional("code_challenge", req.CodeChallenge)
                .WithQueryParamOptional("code_challenge_method", req.CodeChallengeMethod)
                .WithFormParamOptional("additionalData", req.AdditionalData)
                .WithFormParamOptional("client_id", req.ClientId)
                .WithFormParamOptional("client_secret", req.ClientSecret)
                .WithFormParamOptional("code", req.Code)
                .WithFormParamOptional("code_verifier", req.CodeVerifier)
                .WithFormParamOptional("extendNamespace", req.ExtendNamespace)
                .WithFormParamOptional("extend_exp", req.ExtendExp?.ToString().ToLower())
                .WithFormParamOptional("login_queue_ticket", req.LoginQueueTicket)
                .WithFormParamOptional("password", req.Password)
                .WithFormParamOptional("redirect_uri", req.RedirectUri)
                .WithFormParamOptional("refresh_token", req.RefreshToken)
                .WithFormParamOptional("scope", req.Scope)
                .WithFormParamOptional("username", req.Username)
                .WithFormParam("grant_type", req.GrantType)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            var result = new Oauth2GrantTokenResult();
            if (resp.StatusCode == 202)
            {
                result.Accepted = JsonConvert.DeserializeObject<IamModels.OauthmodelLoginQueueTicketResponse>(
                    Encoding.UTF8.GetString(resp.Body));
                return result;
            }
            result.Ok = JsonConvert.DeserializeObject<IamModels.OauthmodelTokenWithDeviceCookieResponse>(
                Encoding.UTF8.GetString(resp.Body));
            return result;
        }

        /// <summary>Generates a target token by exchanging a one-time code</summary>
        /// <remarks>
        /// <para>Generates a target token by exchanging a one-time code. Requires Basic access authentication using a client ID and secret that matches the one used to request the code.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>additionalData: Supplemental information passed to the login success event.</description></item>
        /// <item><description>code: Code from request target token response</description></item>
        /// </list>
        /// </remarks>
        // ExchangeToken — Generates a target token by exchanging a one-time code
        // POST /iam/v4/oauth/token/exchange
        public async Task<Oauth2ExchangeTokenResult> ExchangeTokenAsync(
            Oauth2ExchangeTokenRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/oauth/token/exchange")
                .WithBearerToken(ct)
                .WithFormParamOptional("additionalData", req.AdditionalData)
                .WithFormParam("code", req.Code)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            var result = new Oauth2ExchangeTokenResult();
            if (resp.StatusCode == 202)
            {
                result.Accepted = JsonConvert.DeserializeObject<IamModels.OauthmodelLoginQueueTicketResponse>(
                    Encoding.UTF8.GetString(resp.Body));
                return result;
            }
            result.Ok = JsonConvert.DeserializeObject<IamModels.OauthmodelTokenResponse>(
                Encoding.UTF8.GetString(resp.Body));
            return result;
        }

    }

    // AdminOauth2GetPlatformTokenRequest — Retrieves a third-party platform token for a user
    // GET /iam/v3/oauth/admin/namespaces/{namespace}/users/{userId}/platforms/{platformId}/platformToken
    public class AdminOauth2GetPlatformTokenRequest
    {
        // Required
        public string PlatformId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public string PlatformUserId { get; set; }

        public AdminOauth2GetPlatformTokenRequest(string platformId, string userId)
        {
            PlatformId = platformId;
            UserId = userId;
        }
    }

    // AdminOauth2RevokeUserRequest — Revokes user's tokens
    // POST /iam/v3/oauth/admin/namespaces/{namespace}/users/{userId}/revoke
    public class AdminOauth2RevokeUserRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? IncludeGameNamespace { get; set; }

        public AdminOauth2RevokeUserRequest(string userId)
        {
            UserId = userId;
        }
    }


    // AdminOauth2Resource — admin-scoped oauth2 operations.
    public class AdminOauth2Resource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminOauth2Resource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves a third-party platform token for a user</summary>
        /// <remarks>
        /// <para>Retrieves the third-party platform token for a user authenticated via that platform.</para>
        /// <para>When the user has not linked the requested platform in the game namespace, the service retrieves the token from the publisher namespace.</para>
        /// <para>Passing a platform group name or its member returns the same access token, usable across all platform members.</para>
        /// <para>When `platformUserId` is included, the service uses the platform user ID to retrieve the token.</para>
        /// <para>Notes:</para>
        /// <para>The third-party platform and platform group covered for this operation:</para>
        /// <para>- (psn) ps4web</para>
        /// <para>- (psn) ps4</para>
        /// <para>- (psn) ps5</para>
        /// <para>- epicgames</para>
        /// <para>- twitch</para>
        /// <para>- awscognito</para>
        /// <para>- amazon</para>
        /// <para>- eaorigin</para>
        /// <para>- snapchat</para>
        /// <para>- twitch</para>
        /// <para>- live</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId} [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>platformUserId: User identifier on the third-party platform</description></item>
        /// </list>
        /// </remarks>
        // GetPlatformToken — Retrieves a third-party platform token for a user
        // GET /iam/v3/oauth/admin/namespaces/{namespace}/users/{userId}/platforms/{platformId}/platformToken
        public async Task<IamModels.OauthmodelTokenThirdPartyResponse> GetPlatformTokenAsync(
            AdminOauth2GetPlatformTokenRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/oauth/admin/namespaces/{namespace}/users/{userId}/platforms/{platformId}/platformToken")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("platformId", req.PlatformId)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("platformUserId", req.PlatformUserId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.OauthmodelTokenThirdPartyResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Revokes user's tokens</summary>
        /// <remarks>
        /// <para>Revokes all access tokens and refresh tokens for a user, issued before the revocation time.</para>
        /// <para>Use this to invalidate all tokens generated before a specific point in time.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId} [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// <item><description>includeGameNamespace: This queryParameter only works when utilizing userID and namespace publisher. If true, the system will revoke all game account under the publisher account.</description></item>
        /// </list>
        /// </remarks>
        // RevokeUser — Revokes user's tokens
        // POST /iam/v3/oauth/admin/namespaces/{namespace}/users/{userId}/revoke
        public async Task RevokeUserAsync(
            AdminOauth2RevokeUserRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/oauth/admin/namespaces/{namespace}/users/{userId}/revoke")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("includeGameNamespace", req.IncludeGameNamespace?.ToString().ToLower())
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

    }
}