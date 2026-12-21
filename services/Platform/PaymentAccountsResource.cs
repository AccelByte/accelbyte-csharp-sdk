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
using PlatformModels = AccelByte.SDK.Services.Platform.Models;

namespace AccelByte.SDK.Services.Platform
{




    // PaymentAccountsListRequest — Retrieves a user's saved payment accounts
    // GET /platform/public/namespaces/{namespace}/users/{userId}/payment/accounts
    public class PaymentAccountsListRequest
    {
        // Required
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public PaymentAccountsListRequest(string userId)
        {
            UserId = userId;
        }
    }

    // PaymentAccountsDeleteRequest — Deletes a saved payment account
    // DELETE /platform/public/namespaces/{namespace}/users/{userId}/payment/accounts/{type}/{id}
    public class PaymentAccountsDeleteRequest
    {
        // Required
        public string Id { get; }
        public string Type { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public PaymentAccountsDeleteRequest(string id, string type, string userId)
        {
            Id = id;
            Type = type;
            UserId = userId;
        }
    }


    // PaymentAccountsResource — public-scoped payment-accounts operations.
    public class PaymentAccountsResource
    {
        private readonly IAccelByteInstance _sdk;

        public PaymentAccountsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves a user's saved payment accounts</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Get payment accounts. Other detail info: Returns: Payment account list</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:PAYMENT:ACCOUNT [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // List — Retrieves a user's saved payment accounts
        // GET /platform/public/namespaces/{namespace}/users/{userId}/payment/accounts
        public async Task<List<PlatformModels.PaymentAccount>> ListAsync(
            PaymentAccountsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/payment/accounts")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<PlatformModels.PaymentAccount>>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a saved payment account</summary>
        /// <remarks>
        /// <para>[Not supported yet in AGS Shared Cloud] Deletes the specified saved payment account.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:USER:{userId}:PAYMENT:ACCOUNT [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>id: Payment account id</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>type: Payment account type</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a saved payment account
        // DELETE /platform/public/namespaces/{namespace}/users/{userId}/payment/accounts/{type}/{id}
        public async Task DeleteAsync(
            PaymentAccountsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/platform/public/namespaces/{namespace}/users/{userId}/payment/accounts/{type}/{id}")
                .WithPathParam("id", req.Id)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("type", req.Type)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

    }

}