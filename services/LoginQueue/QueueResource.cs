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
using LoginQueueModels = AccelByte.SDK.Services.LoginQueue.Models;

namespace AccelByte.SDK.Services.LoginQueue
{




    // QueueRefreshTicketRequest — Refreshes a login queue ticket
    // GET /login-queue/v1/namespaces/{namespace}/ticket
    public class QueueRefreshTicketRequest
    {
        // Required
        // Queue ticket ID — sent as Authorization: Bearer <TicketId> (not an OAuth token)
        public string TicketId { get; }

        // Optional
        public string Namespace { get; set; }

        public QueueRefreshTicketRequest(string ticketId)
        {
            TicketId = ticketId;
        }
    }

    // QueueCancelTicketRequest — Cancels a login queue ticket
    // DELETE /login-queue/v1/namespaces/{namespace}/ticket
    public class QueueCancelTicketRequest
    {
        // Required
        // Queue ticket ID — sent as Authorization: Bearer <TicketId> (not an OAuth token)
        public string TicketId { get; }

        // Optional
        public string Namespace { get; set; }

        public QueueCancelTicketRequest(string ticketId)
        {
            TicketId = ticketId;
        }
    }


    // QueueResource — public-scoped queue operations.
    public class QueueResource
    {
        private readonly IAccelByteInstance _sdk;

        public QueueResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Refreshes a login queue ticket</summary>
        /// <remarks>
        /// <para>Refreshes the current login queue ticket for the specified namespace. Supply the ticket in the `Authorization` header using the format `Bearer ticketID`. The operation returns `401 Unauthorized` when the ticket is empty or the service cannot find it.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // RefreshTicket — Refreshes a login queue ticket
        // GET /login-queue/v1/namespaces/{namespace}/ticket
        public async Task<LoginQueueModels.ApimodelsRefreshTicketResponse> RefreshTicketAsync(
            QueueRefreshTicketRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/login-queue/v1/namespaces/{namespace}/ticket")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithHeader("Authorization", "Bearer " + req.TicketId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LoginQueueModels.ApimodelsRefreshTicketResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Cancels a login queue ticket</summary>
        /// <remarks>
        /// <para>Cancels the current login queue ticket for the specified namespace. Supply the ticket in the `Authorization` header using the format `Bearer ticketID`.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // CancelTicket — Cancels a login queue ticket
        // DELETE /login-queue/v1/namespaces/{namespace}/ticket
        public async Task CancelTicketAsync(
            QueueCancelTicketRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/login-queue/v1/namespaces/{namespace}/ticket")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithHeader("Authorization", "Bearer " + req.TicketId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

    }

    // AdminQueueGetConfigRequest — Retrieves login queue configuration
    // GET /login-queue/v1/admin/namespaces/{namespace}/config
    public class AdminQueueGetConfigRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminQueueGetConfigRequest()
        {
        }
    }

    // AdminQueueUpdateConfigRequest — Updates login queue configuration
    // PUT /login-queue/v1/admin/namespaces/{namespace}/config
    public class AdminQueueUpdateConfigRequest
    {
        // Required
        public LoginQueueModels.ApimodelsConfigurationRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminQueueUpdateConfigRequest(LoginQueueModels.ApimodelsConfigurationRequest body)
        {
            Body = body;
        }
    }

    // AdminQueueGetStatusRequest — Retrieves login queue status
    // GET /login-queue/v1/admin/namespaces/{namespace}/status
    public class AdminQueueGetStatusRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminQueueGetStatusRequest()
        {
        }
    }


    // AdminQueueResource — admin-scoped queue operations.
    public class AdminQueueResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminQueueResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves login queue configuration</summary>
        /// <remarks>
        /// <para>Gets the login queue configuration for the specified namespace. If the namespace does not have a saved configuration, the operation returns the default configuration values.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:QUEUE:CONFIG [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetConfig — Retrieves login queue configuration
        // GET /login-queue/v1/admin/namespaces/{namespace}/config
        public async Task<LoginQueueModels.ApimodelsConfigurationResponse> GetConfigAsync(
            AdminQueueGetConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/login-queue/v1/admin/namespaces/{namespace}/config")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LoginQueueModels.ApimodelsConfigurationResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates login queue configuration</summary>
        /// <remarks>
        /// <para>Creates or updates the login queue configuration for the specified namespace. When the namespace does not already have a configuration, the operation creates one and applies default values to omitted fields. When a configuration already exists, the operation replaces it and enforces the documented numeric limits for concurrency, rate, grace periods, polling time, and safety margin percentage.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:QUEUE:CONFIG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateConfig — Updates login queue configuration
        // PUT /login-queue/v1/admin/namespaces/{namespace}/config
        public async Task<LoginQueueModels.ApimodelsConfigurationResponse> UpdateConfigAsync(
            AdminQueueUpdateConfigRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/login-queue/v1/admin/namespaces/{namespace}/config")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LoginQueueModels.ApimodelsConfigurationResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves login queue status</summary>
        /// <remarks>
        /// <para>Returns the current status of the login queue for the specified namespace, including queue depth and processing metrics.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:QUEUE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetStatus — Retrieves login queue status
        // GET /login-queue/v1/admin/namespaces/{namespace}/status
        public async Task<LoginQueueModels.ApimodelsQueueStatusResponse> GetStatusAsync(
            AdminQueueGetStatusRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/login-queue/v1/admin/namespaces/{namespace}/status")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LoginQueueModels.ApimodelsQueueStatusResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}