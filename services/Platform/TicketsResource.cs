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





    // AdminTicketsGetDynamicRequest — Retrieves ticket dynamic data
    // GET /platform/admin/namespaces/{namespace}/tickets/{boothName}
    public class AdminTicketsGetDynamicRequest
    {
        // Required
        public string BoothName { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTicketsGetDynamicRequest(string boothName)
        {
            BoothName = boothName;
        }
    }

    // AdminTicketsDecrementRequest — Decrements ticket sale count
    // PUT /platform/admin/namespaces/{namespace}/tickets/{boothName}/decrement
    public class AdminTicketsDecrementRequest
    {
        // Required
        public string BoothName { get; }
        public PlatformModels.TicketSaleDecrementRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTicketsDecrementRequest(string boothName, PlatformModels.TicketSaleDecrementRequest body)
        {
            BoothName = boothName;
            Body = body;
        }
    }

    // AdminTicketsGetBoothIdRequest — Retrieves the ticket booth ID
    // GET /platform/admin/namespaces/{namespace}/tickets/{boothName}/id
    public class AdminTicketsGetBoothIdRequest
    {
        // Required
        public string BoothName { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTicketsGetBoothIdRequest(string boothName)
        {
            BoothName = boothName;
        }
    }

    // AdminTicketsIncrementRequest — Increments ticket sale count
    // PUT /platform/admin/namespaces/{namespace}/tickets/{boothName}/increment
    public class AdminTicketsIncrementRequest
    {
        // Required
        public string BoothName { get; }
        public PlatformModels.TicketSaleIncrementRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTicketsIncrementRequest(string boothName, PlatformModels.TicketSaleIncrementRequest body)
        {
            BoothName = boothName;
            Body = body;
        }
    }

    // AdminTicketsAcquireRequest — Acquires a ticket from a booth for a user
    // POST /platform/admin/namespaces/{namespace}/users/{userId}/tickets/{boothName}
    public class AdminTicketsAcquireRequest
    {
        // Required
        public string BoothName { get; }
        public string UserId { get; }
        public PlatformModels.TicketAcquireRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTicketsAcquireRequest(string boothName, string userId, PlatformModels.TicketAcquireRequest body)
        {
            BoothName = boothName;
            UserId = userId;
            Body = body;
        }
    }


    // AdminTicketsResource — admin-scoped tickets operations.
    public class AdminTicketsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminTicketsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves ticket dynamic data</summary>
        /// <remarks>
        /// <para>[SERVICE COMMUNICATION ONLY] Get ticket(code/key) dynamic based on booth name. Other detail info: Returns: ticket dynamic</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:TICKET [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>boothName: Booth name to retrieve ticket dynamic data for.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetDynamic — Retrieves ticket dynamic data
        // GET /platform/admin/namespaces/{namespace}/tickets/{boothName}
        public async Task<PlatformModels.TicketDynamicInfo> GetDynamicAsync(
            AdminTicketsGetDynamicRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/tickets/{boothName}")
                .WithPathParam("boothName", req.BoothName)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.TicketDynamicInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Decrements ticket sale count</summary>
        /// <remarks>
        /// <para>&amp;lt;b&amp;gt;[SERVICE COMMUNICATION ONLY]&amp;lt;/b&amp;gt; Decrease ticket(code/key) sale if requested orderNo is already increased.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:TICKET [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>boothName: Booth name whose ticket sale to decrement.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Decrement — Decrements ticket sale count
        // PUT /platform/admin/namespaces/{namespace}/tickets/{boothName}/decrement
        public async Task DecrementAsync(
            AdminTicketsDecrementRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/tickets/{boothName}/decrement")
                .WithPathParam("boothName", req.BoothName)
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

        /// <summary>Retrieves the ticket booth ID</summary>
        /// <remarks>
        /// <para>Get ticket(code/key) booth ID. Other detail info: Returns: ticket booth id</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:TICKET [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>boothName: Booth name to retrieve the identifier for.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetBoothId — Retrieves the ticket booth ID
        // GET /platform/admin/namespaces/{namespace}/tickets/{boothName}/id
        public async Task<PlatformModels.TicketBoothID> GetBoothIdAsync(
            AdminTicketsGetBoothIdRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/tickets/{boothName}/id")
                .WithPathParam("boothName", req.BoothName)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.TicketBoothID>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Increments ticket sale count</summary>
        /// <remarks>
        /// <para>[SERVICE COMMUNICATION ONLY] increase ticket(code/key) sale. Other detail info: Returns: Ticket sale increment result</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:TICKET [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>boothName: Booth name whose ticket sale to increment.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Increment — Increments ticket sale count
        // PUT /platform/admin/namespaces/{namespace}/tickets/{boothName}/increment
        public async Task<PlatformModels.TicketSaleIncrementResult> IncrementAsync(
            AdminTicketsIncrementRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/tickets/{boothName}/increment")
                .WithPathParam("boothName", req.BoothName)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.TicketSaleIncrementResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Acquires a ticket from a booth for a user</summary>
        /// <remarks>
        /// <para>[SERVICE COMMUNICATION ONLY] Acquires a ticket (code or key) from the specified booth for a user.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId}:TICKET [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>boothName: Name of the ticket booth to acquire from.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Acquire — Acquires a ticket from a booth for a user
        // POST /platform/admin/namespaces/{namespace}/users/{userId}/tickets/{boothName}
        public async Task<PlatformModels.TicketAcquireResult> AcquireAsync(
            AdminTicketsAcquireRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/users/{userId}/tickets/{boothName}")
                .WithPathParam("boothName", req.BoothName)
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

            return JsonConvert.DeserializeObject<PlatformModels.TicketAcquireResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}