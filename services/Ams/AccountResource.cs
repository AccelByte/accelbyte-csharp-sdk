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
using AmsModels = AccelByte.SDK.Services.Ams.Models;

namespace AccelByte.SDK.Services.Ams
{




    // AccountGetRequest — Retrieves the account associated with the namespace
    // GET /ams/v1/namespaces/{namespace}/account
    public class AccountGetRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AccountGetRequest()
        {
        }
    }


    // AccountResource — public-scoped account operations.
    public class AccountResource
    {
        private readonly IAccelByteInstance _sdk;

        public AccountResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves the account associated with the namespace</summary>
        /// <remarks>
        /// <para>Retrieves the AMS account associated with the namespace.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:AMS:ACCOUNT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves the account associated with the namespace
        // GET /ams/v1/namespaces/{namespace}/account
        public async Task<AmsModels.ApiAccountResponse> GetAsync(
            AccountGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ams/v1/namespaces/{namespace}/account")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AmsModels.ApiAccountResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminAccountGetRequest — Retrieves the account associated with the namespace
    // GET /ams/v1/admin/namespaces/{namespace}/account
    public class AdminAccountGetRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminAccountGetRequest()
        {
        }
    }

    // AdminAccountCreateRequest — Creates a new AMS account
    // POST /ams/v1/admin/namespaces/{namespace}/account
    public class AdminAccountCreateRequest
    {
        // Required
        public AmsModels.ApiAccountCreateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminAccountCreateRequest(AmsModels.ApiAccountCreateRequest body)
        {
            Body = body;
        }
    }

    // AdminAccountGetLinkTokenRequest — Retrieves an account link token
    // GET /ams/v1/admin/namespaces/{namespace}/account/link
    public class AdminAccountGetLinkTokenRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminAccountGetLinkTokenRequest()
        {
        }
    }

    // AdminAccountLinkRequest — Links an account to a namespace
    // POST /ams/v1/admin/namespaces/{namespace}/account/link
    public class AdminAccountLinkRequest
    {
        // Required
        public AmsModels.ApiAccountLinkRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminAccountLinkRequest(AmsModels.ApiAccountLinkRequest body)
        {
            Body = body;
        }
    }


    // AdminAccountResource — admin-scoped account operations.
    public class AdminAccountResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminAccountResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves the account associated with the namespace</summary>
        /// <remarks>
        /// <para>Retrieves the AMS account associated with the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ARMADA:ACCOUNT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves the account associated with the namespace
        // GET /ams/v1/admin/namespaces/{namespace}/account
        public async Task<AmsModels.ApiAccountResponse> GetAsync(
            AdminAccountGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ams/v1/admin/namespaces/{namespace}/account")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AmsModels.ApiAccountResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a new AMS account</summary>
        /// <remarks>
        /// <para>Creates an AMS account for the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ARMADA:ACCOUNT [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a new AMS account
        // POST /ams/v1/admin/namespaces/{namespace}/account
        public async Task<AmsModels.ApiAccountCreateResponse> CreateAsync(
            AdminAccountCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/ams/v1/admin/namespaces/{namespace}/account")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AmsModels.ApiAccountCreateResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves an account link token</summary>
        /// <remarks>
        /// <para>Returns a link token that lets you connect another namespace to the account associated with the provided namespace. This operation fails if the specified namespace is not linked to an account.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ARMADA:ACCOUNT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetLinkToken — Retrieves an account link token
        // GET /ams/v1/admin/namespaces/{namespace}/account/link
        public async Task<AmsModels.ApiAccountLinkTokenResponse> GetLinkTokenAsync(
            AdminAccountGetLinkTokenRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/ams/v1/admin/namespaces/{namespace}/account/link")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AmsModels.ApiAccountLinkTokenResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Links an account to a namespace</summary>
        /// <remarks>
        /// <para>Links an existing AMS account to the namespace by using a valid account link token. The request fails if the namespace is already linked to an account.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ARMADA:ACCOUNT [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Link — Links an account to a namespace
        // POST /ams/v1/admin/namespaces/{namespace}/account/link
        public async Task<AmsModels.ApiAccountLinkResponse> LinkAsync(
            AdminAccountLinkRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/ams/v1/admin/namespaces/{namespace}/account/link")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<AmsModels.ApiAccountLinkResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}