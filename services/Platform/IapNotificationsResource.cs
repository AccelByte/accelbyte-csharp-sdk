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





    // AdminIapNotificationsListRequest — Queries third-party IAP notifications
    // GET /platform/admin/namespaces/{namespace}/iap/notifications
    public class AdminIapNotificationsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string EndDate { get; set; }
        public string ExternalId { get; set; }
        public int? Limit { get; set; }
        public int? Offset { get; set; }
        public string Source { get; set; }
        public string StartDate { get; set; }
        public string Status { get; set; }
        public string Type { get; set; }

        public AdminIapNotificationsListRequest()
        {
        }
    }


    // AdminIapNotificationsResource — admin-scoped iap-notifications operations.
    public class AdminIapNotificationsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminIapNotificationsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Queries third-party IAP notifications</summary>
        /// <remarks>
        /// <para>Lists third-party IAP platform notifications for the namespace. Returns paginated results using offset and limit.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:INTEGRATION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>endDate: Allowed format: \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}Z</description></item>
        /// <item><description>externalId: External transaction identifier to filter notifications by.</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>source: Platform source to filter notifications by.</description></item>
        /// <item><description>startDate: Allowed format: \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}Z</description></item>
        /// <item><description>status: Notification status to filter results by.</description></item>
        /// <item><description>type: Notification type to filter results by.</description></item>
        /// </list>
        /// </remarks>
        // List — Queries third-party IAP notifications
        // GET /platform/admin/namespaces/{namespace}/iap/notifications
        public async Task<PlatformModels.NotificationPagingSlicedResult> ListAsync(
            AdminIapNotificationsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/iap/notifications")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("endDate", req.EndDate)
                .WithQueryParamOptional("externalId", req.ExternalId)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("source", req.Source)
                .WithQueryParamOptional("startDate", req.StartDate)
                .WithQueryParamOptional("status", req.Status)
                .WithQueryParamOptional("type", req.Type)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.NotificationPagingSlicedResult>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}