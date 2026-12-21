// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System.Collections.Generic;
using System.Threading.Tasks;
using AccelByte.SDK;
using LoginQueueModels = AccelByte.SDK.Services.LoginQueue.Models;

namespace AccelByte.SDK.Services.LoginQueue
{




    public class LoginQueue : IAccelByteService
    {
        private readonly IAccelByteInstance _sdk;

        // Use the sdk.LoginQueue() extension method to obtain an instance.
        internal LoginQueue(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public LoginQueueQueueAccessor Queue
        {
            get { return new LoginQueueQueueAccessor(_sdk); }
        }

    }


    public class LoginQueueQueueAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal LoginQueueQueueAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public LoginQueueQueueAdminAccessor Admin
        {
            get { return new LoginQueueQueueAdminAccessor(_sdk); }
        }

        public Task<LoginQueueModels.ApimodelsRefreshTicketResponse> RefreshTicketAsync(
            QueueRefreshTicketRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new QueueResource(_sdk).RefreshTicketAsync(req, ct);
        }

        public Task CancelTicketAsync(
            QueueCancelTicketRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new QueueResource(_sdk).CancelTicketAsync(req, ct);
        }

    }

    public class LoginQueueQueueAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal LoginQueueQueueAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<LoginQueueModels.ApimodelsConfigurationResponse> GetConfigAsync(
            AdminQueueGetConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminQueueResource(_sdk).GetConfigAsync(req, ct);
        }

        public Task<LoginQueueModels.ApimodelsConfigurationResponse> UpdateConfigAsync(
            AdminQueueUpdateConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminQueueResource(_sdk).UpdateConfigAsync(req, ct);
        }

        public Task<LoginQueueModels.ApimodelsQueueStatusResponse> GetStatusAsync(
            AdminQueueGetStatusRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminQueueResource(_sdk).GetStatusAsync(req, ct);
        }

    }


    public static class LoginQueueExtensions
    {
        public static LoginQueue LoginQueue(this IAccelByteInstance sdk)
        {
            sdk.RegisterService<LoginQueue>((s) => new LoginQueue(s));
            return sdk.Get<LoginQueue>();
        }
    }
}