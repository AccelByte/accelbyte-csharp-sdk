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




    // PlatformCredentialsListActiveOidcRequest — Retrieves active third-party platform credentials for public use
    // GET /iam/v3/public/namespaces/{namespace}/platforms/clients/active
    public class PlatformCredentialsListActiveOidcRequest
    {
        // Optional
        public string Namespace { get; set; }

        public PlatformCredentialsListActiveOidcRequest()
        {
        }
    }

    // PlatformCredentialsListOidcRequest — Retrieves the active OIDC platform credential for a client
    // GET /iam/v3/public/namespaces/{namespace}/platforms/clients/oidc
    public class PlatformCredentialsListOidcRequest
    {
        // Required
        public string ClientId { get; }

        // Optional
        public string Namespace { get; set; }

        public PlatformCredentialsListOidcRequest(string clientId)
        {
            ClientId = clientId;
        }
    }


    // PlatformCredentialsResource — public-scoped platform-credentials operations.
    public class PlatformCredentialsResource
    {
        private readonly IAccelByteInstance _sdk;

        public PlatformCredentialsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves active third-party platform credentials for public use</summary>
        /// <remarks>
        /// <para>This is the Public API to Get All Active 3rd Platform Credential.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ListActiveOidc — Retrieves active third-party platform credentials for public use
        // GET /iam/v3/public/namespaces/{namespace}/platforms/clients/active
        public async Task<List<IamModels.ModelPublicThirdPartyPlatformInfo>> ListActiveOidcAsync(
            PlatformCredentialsListActiveOidcRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/platforms/clients/active")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<IamModels.ModelPublicThirdPartyPlatformInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves the active OIDC platform credential for a client</summary>
        /// <remarks>
        /// <para>This is the Public API to Get All Active OIDC Platform Credential By Client ID</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>clientId: OAuth client ID</description></item>
        /// </list>
        /// </remarks>
        // ListOidc — Retrieves the active OIDC platform credential for a client
        // GET /iam/v3/public/namespaces/{namespace}/platforms/clients/oidc
        public async Task<List<IamModels.ModelPublicThirdPartyPlatformInfo>> ListOidcAsync(
            PlatformCredentialsListOidcRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/platforms/clients/oidc")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("clientId", req.ClientId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<IamModels.ModelPublicThirdPartyPlatformInfo>>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminPlatformCredentialsListRequest — Lists all third-party platform credentials
    // GET /iam/v3/admin/namespaces/{namespace}/platforms/all/clients
    public class AdminPlatformCredentialsListRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminPlatformCredentialsListRequest()
        {
        }
    }

    // AdminPlatformCredentialsListActiveRequest — Lists all active third-party platform credentials
    // GET /iam/v3/admin/namespaces/{namespace}/platforms/all/clients/active
    public class AdminPlatformCredentialsListActiveRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminPlatformCredentialsListActiveRequest()
        {
        }
    }

    // AdminPlatformCredentialsGetRequest — Retrieves third-party platform credentials
    // GET /iam/v3/admin/namespaces/{namespace}/platforms/{platformId}/clients
    public class AdminPlatformCredentialsGetRequest
    {
        // Required
        public string PlatformId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPlatformCredentialsGetRequest(string platformId)
        {
            PlatformId = platformId;
        }
    }

    // AdminPlatformCredentialsCreateRequest — Adds third-party platform credentials
    // POST /iam/v3/admin/namespaces/{namespace}/platforms/{platformId}/clients
    public class AdminPlatformCredentialsCreateRequest
    {
        // Required
        public string PlatformId { get; }
        public IamModels.ModelThirdPartyLoginPlatformCredentialRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPlatformCredentialsCreateRequest(string platformId, IamModels.ModelThirdPartyLoginPlatformCredentialRequest body)
        {
            PlatformId = platformId;
            Body = body;
        }
    }

    // AdminPlatformCredentialsDeleteRequest — Deletes third-party platform credentials
    // DELETE /iam/v3/admin/namespaces/{namespace}/platforms/{platformId}/clients
    public class AdminPlatformCredentialsDeleteRequest
    {
        // Required
        public string PlatformId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPlatformCredentialsDeleteRequest(string platformId)
        {
            PlatformId = platformId;
        }
    }

    // AdminPlatformCredentialsUpdateRequest — Updates third-party platform credentials
    // PATCH /iam/v3/admin/namespaces/{namespace}/platforms/{platformId}/clients
    public class AdminPlatformCredentialsUpdateRequest
    {
        // Required
        public string PlatformId { get; }
        public IamModels.ModelThirdPartyLoginPlatformCredentialRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPlatformCredentialsUpdateRequest(string platformId, IamModels.ModelThirdPartyLoginPlatformCredentialRequest body)
        {
            PlatformId = platformId;
            Body = body;
        }
    }

    // AdminPlatformCredentialsSetDomainRequest — Sets third-party platform domain configuration
    // PUT /iam/v3/admin/namespaces/{namespace}/platforms/{platformId}/clients/domain
    public class AdminPlatformCredentialsSetDomainRequest
    {
        // Required
        public string PlatformId { get; }
        public IamModels.ModelPlatformDomainUpdateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPlatformCredentialsSetDomainRequest(string platformId, IamModels.ModelPlatformDomainUpdateRequest body)
        {
            PlatformId = platformId;
            Body = body;
        }
    }

    // AdminPlatformCredentialsDeleteDomainRequest — Removes a third-party platform domain
    // DELETE /iam/v3/admin/namespaces/{namespace}/platforms/{platformId}/clients/domain
    public class AdminPlatformCredentialsDeleteDomainRequest
    {
        // Required
        public string PlatformId { get; }
        public IamModels.ModelPlatformDomainDeleteRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPlatformCredentialsDeleteDomainRequest(string platformId, IamModels.ModelPlatformDomainDeleteRequest body)
        {
            PlatformId = platformId;
            Body = body;
        }
    }

    // AdminPlatformCredentialsUpdateDomainRequest — Updates third-party platform domain configuration
    // PATCH /iam/v3/admin/namespaces/{namespace}/platforms/{platformId}/clients/domain
    public class AdminPlatformCredentialsUpdateDomainRequest
    {
        // Required
        public string PlatformId { get; }
        public IamModels.ModelPlatformDomainPatchRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPlatformCredentialsUpdateDomainRequest(string platformId, IamModels.ModelPlatformDomainPatchRequest body)
        {
            PlatformId = platformId;
            Body = body;
        }
    }

    // AdminPlatformCredentialsCheckAvailabilityRequest — Checks the availability of a third-party platform
    // GET /iam/v3/admin/platforms/{platformId}/availability
    public class AdminPlatformCredentialsCheckAvailabilityRequest
    {
        // Required
        public string PlatformId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPlatformCredentialsCheckAvailabilityRequest(string platformId)
        {
            PlatformId = platformId;
        }
    }

    // AdminPlatformCredentialsGetDefaultsRequest — Get Third Party Platform Defaults
    // GET /iam/v3/admin/platforms/{platformId}/defaults
    public class AdminPlatformCredentialsGetDefaultsRequest
    {
        // Required
        public string PlatformId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPlatformCredentialsGetDefaultsRequest(string platformId)
        {
            PlatformId = platformId;
        }
    }


    // AdminPlatformCredentialsResource — admin-scoped platform-credentials operations.
    public class AdminPlatformCredentialsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminPlatformCredentialsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists all third-party platform credentials</summary>
        /// <remarks>
        /// <para>This is the API to Get All Active 3rd Platform Credential.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:PLATFORM:*:CLIENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // List — Lists all third-party platform credentials
        // GET /iam/v3/admin/namespaces/{namespace}/platforms/all/clients
        public async Task<List<IamModels.ModelThirdPartyLoginPlatformCredentialResponse>> ListAsync(
            AdminPlatformCredentialsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/platforms/all/clients")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<IamModels.ModelThirdPartyLoginPlatformCredentialResponse>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Lists all active third-party platform credentials</summary>
        /// <remarks>
        /// <para>This is the API to Get All Active 3rd Platform Credential.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:PLATFORM:*:CLIENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ListActive — Lists all active third-party platform credentials
        // GET /iam/v3/admin/namespaces/{namespace}/platforms/all/clients/active
        public async Task<List<IamModels.ModelThirdPartyLoginPlatformCredentialResponse>> ListActiveAsync(
            AdminPlatformCredentialsListActiveRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/platforms/all/clients/active")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<IamModels.ModelThirdPartyLoginPlatformCredentialResponse>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves third-party platform credentials</summary>
        /// <remarks>
        /// <para>This is the API to Get 3rd Platform Credential.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:PLATFORM:{platformId}:CLIENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves third-party platform credentials
        // GET /iam/v3/admin/namespaces/{namespace}/platforms/{platformId}/clients
        public async Task<IamModels.ModelThirdPartyLoginPlatformCredentialResponse> GetAsync(
            AdminPlatformCredentialsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/platforms/{platformId}/clients")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("platformId", req.PlatformId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelThirdPartyLoginPlatformCredentialResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Adds third-party platform credentials</summary>
        /// <remarks>
        /// <para>Adds a third-party platform credential. Configuration varies by platform:</para>
        /// <para>- The secret for **apple** is a base64-encoded private key.</para>
        /// <para>- No secret for **awscognito**; configure AWS Cognito Region and User Pool.</para>
        /// <para>- The secret for **discord** is the client secret of the twitch client ID.</para>
        /// <para>- The secret for **epicgames** is the client secret of the epicgames client ID.</para>
        /// <para>- The secret for **facebook** is the client secret of the facebook client ID.</para>
        /// <para>- The secret for **google** is the client secret of the google OAuth client.</para>
        /// <para>- No secret for **nintendo**; configure the app ID of the game.</para>
        /// <para>- No secret for **netflix**; configure the Root, Public, Private Key certificate PEM file and target environment. Values: [sandbox, production].</para>
        /// <para>- The secret for **oculus** is the app secret of the oculus app.</para>
        /// <para>- The secret for **ps4, ps5, and ps4web** is the client secret of the PSN web server.</para>
        /// <para>- The secret for **steam** is the Steam Web API Key.</para>
        /// <para>- The secret for **steamopenid** is the Steam Web API Key.</para>
        /// <para>- The secret for **twitch** is the client secret of the twitch client.</para>
        /// <para>- The secret for **live** is the Relying Party Private Key in base64-encoded PEM format.</para>
        /// <para>- The secret for **xblwebapi** is the client secret of the XBL client.</para>
        /// <para>When generic OAuth flow is enabled:</para>
        /// <para>- Supported values for TokenAuthenticationType: **code, idToken and bearerToken**</para>
        /// <para>- `TokenClaimsMapping` extracts user info from idToken claims or user info accessed using bearerToken.</para>
        /// <para>It is a JSON format where keys must be `name`, `email` and `avatarUrl`,</para>
        /// <para>since the service looks up these keys when extracting user info. Default claims keys: userIdentity/sub, name, email and avatarUrl/picture.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:PLATFORM:{platformId}:CLIENT [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// </list>
        /// </remarks>
        // Create — Adds third-party platform credentials
        // POST /iam/v3/admin/namespaces/{namespace}/platforms/{platformId}/clients
        public async Task<IamModels.ModelThirdPartyLoginPlatformCredentialResponse> CreateAsync(
            AdminPlatformCredentialsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/platforms/{platformId}/clients")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("platformId", req.PlatformId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelThirdPartyLoginPlatformCredentialResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes third-party platform credentials</summary>
        /// <remarks>
        /// <para>This is the API to Delete 3rd Platform Credential.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:PLATFORM:{platformId}:CLIENT [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes third-party platform credentials
        // DELETE /iam/v3/admin/namespaces/{namespace}/platforms/{platformId}/clients
        public async Task DeleteAsync(
            AdminPlatformCredentialsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/platforms/{platformId}/clients")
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

        /// <summary>Updates third-party platform credentials</summary>
        /// <remarks>
        /// <para>Updates a third-party platform credential. Configuration varies by platform:</para>
        /// <para>- The secret for **apple** is a base64-encoded private key.</para>
        /// <para>- No secret for **awscognito**; configure AWS Cognito Region and User Pool.</para>
        /// <para>- The secret for **discord** is the client secret of the twitch client ID.</para>
        /// <para>- The secret for **epicgames** is the client secret of the epicgames client ID.</para>
        /// <para>- The secret for **facebook** is the client secret of the facebook client ID.</para>
        /// <para>- The secret for **google** is the client secret of the google OAuth client.</para>
        /// <para>- No secret for **nintendo**; configure the app ID of the game.</para>
        /// <para>- No secret for **netflix**; configure the Root, Public, Private Key certificate PEM file and target environment. Values: [sandbox, production].</para>
        /// <para>- The secret for **oculus** is the app secret of the oculus app.</para>
        /// <para>- The secret for **ps4, ps5, and ps4web** is the client secret of the PSN web server.</para>
        /// <para>- The secret for **steam** is the Steam Web API Key.</para>
        /// <para>- The secret for **steamopenid** is the Steam Web API Key.</para>
        /// <para>- The secret for **twitch** is the client secret of the twitch client.</para>
        /// <para>- The secret for **live** is the Relying Party Private Key in base64-encoded PEM format.</para>
        /// <para>- The secret for **xblwebapi** is the client secret of the XBL client.</para>
        /// <para>When generic OAuth flow is enabled:</para>
        /// <para>- Supported values for TokenAuthenticationType: **code, idToken and bearerToken**</para>
        /// <para>- `TokenClaimsMapping` extracts user info from idToken claims or user info accessed using bearerToken.</para>
        /// <para>It is a JSON format where keys must be `name`, `email` and `avatarUrl`,</para>
        /// <para>since the service looks up these keys when extracting user info. Default claims keys: userIdentity/sub, name, email and avatarUrl/picture.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:PLATFORM:{platformId}:CLIENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates third-party platform credentials
        // PATCH /iam/v3/admin/namespaces/{namespace}/platforms/{platformId}/clients
        public async Task<IamModels.ModelThirdPartyLoginPlatformCredentialResponse> UpdateAsync(
            AdminPlatformCredentialsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/platforms/{platformId}/clients")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("platformId", req.PlatformId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelThirdPartyLoginPlatformCredentialResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Sets third-party platform domain configuration</summary>
        /// <remarks>
        /// <para>Creates or replaces a third-party platform domain. When updating an existing domain, replaces the entire configuration.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLIENTDOMAIN [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// </list>
        /// </remarks>
        // SetDomain — Sets third-party platform domain configuration
        // PUT /iam/v3/admin/namespaces/{namespace}/platforms/{platformId}/clients/domain
        public async Task<IamModels.ModelPlatformDomainResponse> SetDomainAsync(
            AdminPlatformCredentialsSetDomainRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/platforms/{platformId}/clients/domain")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("platformId", req.PlatformId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelPlatformDomainResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Removes a third-party platform domain</summary>
        /// <remarks>
        /// <para>Removes a third-party platform domain. When `ssoGroups` is specified, the service removes only the SSO group from the domain without deleting the domain itself.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLIENTDOMAIN [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// </list>
        /// </remarks>
        // DeleteDomain — Removes a third-party platform domain
        // DELETE /iam/v3/admin/namespaces/{namespace}/platforms/{platformId}/clients/domain
        public async Task DeleteDomainAsync(
            AdminPlatformCredentialsDeleteDomainRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/platforms/{platformId}/clients/domain")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("platformId", req.PlatformId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Updates third-party platform domain configuration</summary>
        /// <remarks>
        /// <para>Creates or partially updates a third-party platform domain. When updating an existing domain, applies a partial update.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLIENTDOMAIN [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// </list>
        /// </remarks>
        // UpdateDomain — Updates third-party platform domain configuration
        // PATCH /iam/v3/admin/namespaces/{namespace}/platforms/{platformId}/clients/domain
        public async Task<IamModels.ModelPlatformDomainResponse> UpdateDomainAsync(
            AdminPlatformCredentialsUpdateDomainRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/platforms/{platformId}/clients/domain")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("platformId", req.PlatformId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelPlatformDomainResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Checks the availability of a third-party platform</summary>
        /// <remarks>
        /// <para>This is the API to check specific 3rd party platform availability.</para>
        /// <para>Passing platform group name or it's member will return same platform availability data</para>
        /// <para>Supported third party platform and platform group:</para>
        /// <para>- PSN group(psn)</para>
        /// <para>- ps4web</para>
        /// <para>- ps4</para>
        /// <para>- ps5</para>
        /// <para>Required permission: ADMIN:PLATFORM [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// </list>
        /// </remarks>
        // CheckAvailability — Checks the availability of a third-party platform
        // GET /iam/v3/admin/platforms/{platformId}/availability
        public async Task<IamModels.ModelCheckAvailabilityResponse> CheckAvailabilityAsync(
            AdminPlatformCredentialsCheckAvailabilityRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/platforms/{platformId}/availability")
                .WithPathParam("platformId", req.PlatformId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelCheckAvailabilityResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Get Third Party Platform Defaults</summary>
        /// <remarks>
        /// <para>Returns the built-in default configuration values for a given platform.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>platformId: Platform ID</description></item>
        /// </list>
        /// </remarks>
        // GetDefaults — Get Third Party Platform Defaults
        // GET /iam/v3/admin/platforms/{platformId}/defaults
        public async Task<IamModels.ModelPlatformDefaultsResponse> GetDefaultsAsync(
            AdminPlatformCredentialsGetDefaultsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/platforms/{platformId}/defaults")
                .WithPathParam("platformId", req.PlatformId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelPlatformDefaultsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}