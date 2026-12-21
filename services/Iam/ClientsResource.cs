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





    // AdminClientsListRequest — Lists OAuth 2.0 clients in a namespace
    // GET /iam/v3/admin/namespaces/{namespace}/clients
    public class AdminClientsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string ClientId { get; set; }
        public string ClientName { get; set; }
        public string ClientType { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public bool? SkipLoginQueue { get; set; }

        public AdminClientsListRequest()
        {
        }
    }

    // AdminClientsBulkUpdateRequest — Updates a set of OAuth 2.0 clients
    // PUT /iam/v3/admin/namespaces/{namespace}/clients
    public class AdminClientsBulkUpdateRequest
    {
        // Required
        public IamModels.ClientmodelClientsUpdateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminClientsBulkUpdateRequest(IamModels.ClientmodelClientsUpdateRequest body)
        {
            Body = body;
        }
    }

    // AdminClientsCreateRequest — Creates a new OAuth 2.0 client
    // POST /iam/v3/admin/namespaces/{namespace}/clients
    public class AdminClientsCreateRequest
    {
        // Required
        public IamModels.ClientmodelClientCreationV3Request Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminClientsCreateRequest(IamModels.ClientmodelClientCreationV3Request body)
        {
            Body = body;
        }
    }

    // AdminClientsGetRequest — Retrieves an OAuth 2.0 client by ID
    // GET /iam/v3/admin/namespaces/{namespace}/clients/{clientId}
    public class AdminClientsGetRequest
    {
        // Required
        public string ClientId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminClientsGetRequest(string clientId)
        {
            ClientId = clientId;
        }
    }

    // AdminClientsDeleteRequest — Deletes an OAuth 2.0 client
    // DELETE /iam/v3/admin/namespaces/{namespace}/clients/{clientId}
    public class AdminClientsDeleteRequest
    {
        // Required
        public string ClientId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminClientsDeleteRequest(string clientId)
        {
            ClientId = clientId;
        }
    }

    // AdminClientsUpdateRequest — Updates an OAuth 2.0 client
    // PATCH /iam/v3/admin/namespaces/{namespace}/clients/{clientId}
    public class AdminClientsUpdateRequest
    {
        // Required
        public string ClientId { get; }
        public IamModels.ClientmodelClientUpdateV3Request Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminClientsUpdateRequest(string clientId, IamModels.ClientmodelClientUpdateV3Request body)
        {
            ClientId = clientId;
            Body = body;
        }
    }

    // AdminClientsUpdatePermissionsRequest — Replaces all permissions for an OAuth 2.0 client
    // PUT /iam/v3/admin/namespaces/{namespace}/clients/{clientId}/permissions
    public class AdminClientsUpdatePermissionsRequest
    {
        // Required
        public string ClientId { get; }
        public IamModels.AccountcommonClientPermissions Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminClientsUpdatePermissionsRequest(string clientId, IamModels.AccountcommonClientPermissions body)
        {
            ClientId = clientId;
            Body = body;
        }
    }

    // AdminClientsAddPermissionsRequest — Adds permissions to an OAuth 2.0 client
    // POST /iam/v3/admin/namespaces/{namespace}/clients/{clientId}/permissions
    public class AdminClientsAddPermissionsRequest
    {
        // Required
        public string ClientId { get; }
        public IamModels.AccountcommonClientPermissions Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminClientsAddPermissionsRequest(string clientId, IamModels.AccountcommonClientPermissions body)
        {
            ClientId = clientId;
            Body = body;
        }
    }

    // AdminClientsDeletePermissionRequest — Deletes a specific permission from an OAuth 2.0 client
    // DELETE /iam/v3/admin/namespaces/{namespace}/clients/{clientId}/permissions/{resource}/{action}
    public class AdminClientsDeletePermissionRequest
    {
        // Required
        public long Action { get; }
        public string ClientId { get; }
        public string Resource { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminClientsDeletePermissionRequest(long action, string clientId, string resource)
        {
            Action = action;
            ClientId = clientId;
            Resource = resource;
        }
    }

    // AdminClientsUpdateSecretRequest — Updates the secret for an OAuth client
    // PUT /iam/v3/admin/namespaces/{namespace}/{clientId}/secret
    public class AdminClientsUpdateSecretRequest
    {
        // Required
        public string ClientId { get; }
        public IamModels.ClientmodelV3ClientUpdateSecretRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminClientsUpdateSecretRequest(string clientId, IamModels.ClientmodelV3ClientUpdateSecretRequest body)
        {
            ClientId = clientId;
            Body = body;
        }
    }


    // AdminClientsResource — admin-scoped clients operations.
    public class AdminClientsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminClientsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists OAuth 2.0 clients in a namespace</summary>
        /// <remarks>
        /// <para>Lists OAuth 2.0 clients in a namespace with optional filters. Supports offset-based pagination using the limit and offset parameters.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLIENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>clientId: OAuth client ID</description></item>
        /// <item><description>clientName: Client name, support fuzzy query</description></item>
        /// <item><description>clientType: OAuth 2.0 client type to filter by. Valid values: 'Public' for browser or mobile clients, 'Confidential' for server-side clients.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>skipLoginQueue: Filters results to clients exempted from the login queue. When not specified, results include both exempted and non-exempted clients.</description></item>
        /// </list>
        /// </remarks>
        // List — Lists OAuth 2.0 clients in a namespace
        // GET /iam/v3/admin/namespaces/{namespace}/clients
        public async Task<IamModels.ClientmodelClientsV3Response> ListAsync(
            AdminClientsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/clients")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("clientId", req.ClientId)
                .WithQueryParamOptional("clientName", req.ClientName)
                .WithQueryParamOptional("clientType", req.ClientType)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("skipLoginQueue", req.SkipLoginQueue?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ClientmodelClientsV3Response>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a set of OAuth 2.0 clients</summary>
        /// <remarks>
        /// <para>Updates a set of OAuth 2.0 clients. Specify only the fields to update, e.g. {"ClientName":"E-commerce", "BaseUri":"https://example.net"}</para>
        /// <para>**Note for Multi Tenant Mode (Confidential Client):**</para>
        /// <para>Only Super admin can set permission with resource &amp; action.</para>
        /// <para>Studio admin &amp; game admin need set permission with permission module.</para>
        /// <para>**Fields Description:**</para>
        /// <para>- **clientName** : The client name. Must not be empty if included. e.g E-commerce</para>
        /// <para>- **namespace** : The namespace where the client lives. e.g sample-game</para>
        /// <para>- **redirectUri** : Contains the redirect URI used in OAuth callback. Must not be empty if included. e.g https://example.net/platform</para>
        /// <para>- **audiences** : List of target client IDs intended to receive the token. e.g ["eaaa65618fe24293b00a61454182b435", "40073ee9bc3446d3a051a71b48509a5d"]</para>
        /// <para>- **baseUri** : A base URI of the application, used to verify the token targets the correct resource server. Required for server-type applications. e.g https://example.net/platform</para>
        /// <para>- **clientPermissions** : Contains the client permissions.</para>
        /// <para>- **`deletable`** : Whether the client can be deleted (optional). e.g. true</para>
        /// <para>- **clientPlatform** : Available client platform (optional). Default value: "".</para>
        /// <para>- Playstation</para>
        /// <para>- Xbox</para>
        /// <para>- Steam</para>
        /// <para>- Epic</para>
        /// <para>- IOS</para>
        /// <para>- GooglePlay</para>
        /// <para>- Nintendo</para>
        /// <para>- Oculus</para>
        /// <para>- **twoFactorEnabled**: Whether 2FA validation is enabled for this client. Default value: false.</para>
        /// <para>- **oauthAccessTokenExpiration**: Configurable expiration time for access_token. Default value: 0 (uses environment variable).</para>
        /// <para>- **oauthRefreshTokenExpiration**: Configurable expiration time for refresh_token. Default value: 0 (uses environment variable).</para>
        /// <para>- **oauthAccessTokenExpirationTimeUnit**: Configurable expiration time unit for access_token; uses previous value if not specified.</para>
        /// <para>- **oauthRefreshTokenExpirationTimeUnit**: Configurable expiration time unit for refresh_token; uses previous value if not specified.</para>
        /// <para>- **skipLoginQueue**: Whether this client is exempted from the login queue.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLIENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // BulkUpdate — Updates a set of OAuth 2.0 clients
        // PUT /iam/v3/admin/namespaces/{namespace}/clients
        public async Task BulkUpdateAsync(
            AdminClientsBulkUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/clients")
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

        /// <summary>Creates a new OAuth 2.0 client</summary>
        /// <remarks>
        /// <para>Creates a new OAuth 2.0 client. New clients automatically receive these scopes: commerce, account, analytics, publishing, social.</para>
        /// <para>**Note for Multi Tenant Mode (Confidential Client):**</para>
        /// <para>Only Super admin can set permission with resource &amp; action.</para>
        /// <para>Studio admin &amp; game admin need set permission with permission module.</para>
        /// <para>**Fields Description:**</para>
        /// <para>- **`clientId`** : The client ID. e.g f815e5c44f364993961be3b3f26a7bf4</para>
        /// <para>- **clientName** : The client name. e.g E-commerce</para>
        /// <para>- **secret** : The client secret. Empty for public clients; required for confidential clients.</para>
        /// <para>- **namespace** : The namespace where the client lives. e.g sample-game</para>
        /// <para>- **redirectUri** : Contains the redirect URI used in OAuth callback. e.g https://example.net/platform</para>
        /// <para>- **oauthClientType** : The OAuth 2.0 client type. Determines whether authorization requires Proof of Key Exchange (PKCE).</para>
        /// <para>A public client type does not have a client secret and should use PKCE flow.</para>
        /// <para>A confidential client type has a client secret and does not use PKCE flow.</para>
        /// <para>Supported oAuthClientType :</para>
        /// <para>- **Public**</para>
        /// <para>- **Confidential**</para>
        /// <para>- **audiences** : List of target client IDs intended to receive the token. e.g ["eaaa65618fe24293b00a61454182b435", "40073ee9bc3446d3a051a71b48509a5d"]</para>
        /// <para>- **baseUri** : A base URI of the application, used to verify the token targets this client. e.g https://example.net/platform</para>
        /// <para>- **clientPermissions** : Contains the client permissions.</para>
        /// <para>- **deletable** : Whether the client is deletable (optional). Default value: true.</para>
        /// <para>- **clientPlatform**: Available client platform (optional). Default value: "".</para>
        /// <para>- Playstation</para>
        /// <para>- Xbox</para>
        /// <para>- Steam</para>
        /// <para>- Epic</para>
        /// <para>- IOS</para>
        /// <para>- GooglePlay</para>
        /// <para>- Nintendo</para>
        /// <para>- Oculus</para>
        /// <para>- **twoFactorEnabled**: Whether 2FA validation is enabled for this client. Default value: false.</para>
        /// <para>- **oauthAccessTokenExpiration**: Configurable expiration time for access_token. Default value: 0 (uses environment variable).</para>
        /// <para>- **oauthRefreshTokenExpiration**: Configurable expiration time for refresh_token. Default value: 0 (uses environment variable).</para>
        /// <para>- **oauthAccessTokenExpirationTimeUnit**: Configurable expiration time unit for access_token. Default value: SECONDS.</para>
        /// <para>- **oauthRefreshTokenExpirationTimeUnit**: Configurable expiration time unit for refresh_token. Default value: SECONDS.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLIENT [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a new OAuth 2.0 client
        // POST /iam/v3/admin/namespaces/{namespace}/clients
        public async Task<IamModels.ClientmodelClientV3Response> CreateAsync(
            AdminClientsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/clients")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ClientmodelClientV3Response>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves an OAuth 2.0 client by ID</summary>
        /// <remarks>
        /// <para>Returns the configuration details for a specific OAuth 2.0 client.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLIENT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>clientId: OAuth client ID</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves an OAuth 2.0 client by ID
        // GET /iam/v3/admin/namespaces/{namespace}/clients/{clientId}
        public async Task<IamModels.ClientmodelClientV3Response> GetAsync(
            AdminClientsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/clients/{clientId}")
                .WithPathParam("clientId", req.ClientId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ClientmodelClientV3Response>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes an OAuth 2.0 client</summary>
        /// <remarks>
        /// <para>Deletes a specific OAuth 2.0 client from the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLIENT [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>clientId: OAuth client ID</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes an OAuth 2.0 client
        // DELETE /iam/v3/admin/namespaces/{namespace}/clients/{clientId}
        public async Task DeleteAsync(
            AdminClientsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/clients/{clientId}")
                .WithPathParam("clientId", req.ClientId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Updates an OAuth 2.0 client</summary>
        /// <remarks>
        /// <para>Updates an OAuth 2.0 client. Specify only the fields to update, e.g. {"ClientName":"E-commerce", "BaseUri":"https://example.net"}</para>
        /// <para>**Note for Multi Tenant Mode (Confidential Client):**</para>
        /// <para>Only Super admin can set permission with resource &amp; action.</para>
        /// <para>Studio admin &amp; game admin need set permission with permission module.</para>
        /// <para>**Fields Description:**</para>
        /// <para>- **clientName** : The client name. Must not be empty if included. e.g E-commerce</para>
        /// <para>- **namespace** : The namespace where the client lives. e.g sample-game</para>
        /// <para>- **redirectUri** : Contains the redirect URI used in OAuth callback. Must not be empty if included. e.g https://example.net/platform</para>
        /// <para>- **audiences** : List of target client IDs intended to receive the token. e.g ["eaaa65618fe24293b00a61454182b435", "40073ee9bc3446d3a051a71b48509a5d"]</para>
        /// <para>- **baseUri** : A base URI of the application, used to verify the token targets the correct resource server. Required for server-type applications. e.g https://example.net/platform</para>
        /// <para>- **clientPermissions** : Contains the client permissions.</para>
        /// <para>- **`deletable`** : Whether the client can be deleted (optional). e.g. true</para>
        /// <para>- **clientPlatform** : Available client platform (optional). Default value: "".</para>
        /// <para>- Playstation</para>
        /// <para>- Xbox</para>
        /// <para>- Steam</para>
        /// <para>- Epic</para>
        /// <para>- IOS</para>
        /// <para>- GooglePlay</para>
        /// <para>- Nintendo</para>
        /// <para>- Oculus</para>
        /// <para>- **twoFactorEnabled**: Whether 2FA validation is enabled for this client. Default value: false.</para>
        /// <para>- **oauthAccessTokenExpiration**: Configurable expiration time for access_token. Default value: 0 (uses environment variable).</para>
        /// <para>- **oauthRefreshTokenExpiration**: Configurable expiration time for refresh_token. Default value: 0 (uses environment variable).</para>
        /// <para>- **oauthAccessTokenExpirationTimeUnit**: Configurable expiration time unit for access_token; uses previous value if not specified.</para>
        /// <para>- **oauthRefreshTokenExpirationTimeUnit**: Configurable expiration time unit for refresh_token; uses previous value if not specified.</para>
        /// <para>- **skipLoginQueue**: Whether this client is exempted from the login queue.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLIENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>clientId: OAuth client ID</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates an OAuth 2.0 client
        // PATCH /iam/v3/admin/namespaces/{namespace}/clients/{clientId}
        public async Task<IamModels.ClientmodelClientV3Response> UpdateAsync(
            AdminClientsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/clients/{clientId}")
                .WithPathParam("clientId", req.ClientId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ClientmodelClientV3Response>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Replaces all permissions for an OAuth 2.0 client</summary>
        /// <remarks>
        /// <para>**Note for Multi Tenant Mode:**</para>
        /// <para>This is for super admin only.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLIENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>clientId: OAuth client ID</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdatePermissions — Replaces all permissions for an OAuth 2.0 client
        // PUT /iam/v3/admin/namespaces/{namespace}/clients/{clientId}/permissions
        public async Task UpdatePermissionsAsync(
            AdminClientsUpdatePermissionsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/clients/{clientId}/permissions")
                .WithPathParam("clientId", req.ClientId)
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

        /// <summary>Adds permissions to an OAuth 2.0 client</summary>
        /// <remarks>
        /// <para>**Note for Multi Tenant Mode:**</para>
        /// <para>This is for super admin only.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLIENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>clientId: OAuth client ID</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // AddPermissions — Adds permissions to an OAuth 2.0 client
        // POST /iam/v3/admin/namespaces/{namespace}/clients/{clientId}/permissions
        public async Task AddPermissionsAsync(
            AdminClientsAddPermissionsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/clients/{clientId}/permissions")
                .WithPathParam("clientId", req.ClientId)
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

        /// <summary>Deletes a specific permission from an OAuth 2.0 client</summary>
        /// <remarks>
        /// <para>**Note for Multi Tenant Mode:**</para>
        /// <para>This is for super admin only.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLIENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>action: Action, value must be in range 1-15</description></item>
        /// <item><description>clientId: OAuth client ID</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>resource: Resource Name</description></item>
        /// </list>
        /// </remarks>
        // DeletePermission — Deletes a specific permission from an OAuth 2.0 client
        // DELETE /iam/v3/admin/namespaces/{namespace}/clients/{clientId}/permissions/{resource}/{action}
        public async Task DeletePermissionAsync(
            AdminClientsDeletePermissionRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/clients/{clientId}/permissions/{resource}/{action}")
                .WithPathParam("action", req.Action.ToString())
                .WithPathParam("clientId", req.ClientId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("resource", req.Resource)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Updates the secret for an OAuth client</summary>
        /// <remarks>
        /// <para>Update Client Secret</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:CLIENT [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>clientId: OAuth client ID</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateSecret — Updates the secret for an OAuth client
        // PUT /iam/v3/admin/namespaces/{namespace}/{clientId}/secret
        public async Task UpdateSecretAsync(
            AdminClientsUpdateSecretRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/{clientId}/secret")
                .WithPathParam("clientId", req.ClientId)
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

    }
}