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





    // AdminInvoicesDownloadRequest — Downloads invoice details as a CSV file
    // GET /platform/admin/namespaces/{namespace}/invoice/details.csv
    public class AdminInvoicesDownloadRequest
    {
        // Required
        public string EndTime { get; }
        public string Feature { get; }
        public string ItemId { get; }
        public string ItemType { get; }
        public string StartTime { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminInvoicesDownloadRequest(string endTime, string feature, string itemId, string itemType, string startTime)
        {
            EndTime = endTime;
            Feature = feature;
            ItemId = itemId;
            ItemType = itemType;
            StartTime = startTime;
        }
    }

    // AdminInvoicesGenerateSummaryRequest — Generates an invoice summary
    // GET /platform/admin/namespaces/{namespace}/invoice/summary
    public class AdminInvoicesGenerateSummaryRequest
    {
        // Required
        public string EndTime { get; }
        public string Feature { get; }
        public string ItemId { get; }
        public string ItemType { get; }
        public string StartTime { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminInvoicesGenerateSummaryRequest(string endTime, string feature, string itemId, string itemType, string startTime)
        {
            EndTime = endTime;
            Feature = feature;
            ItemId = itemId;
            ItemType = itemType;
            StartTime = startTime;
        }
    }


    // AdminInvoicesResource — admin-scoped invoices operations.
    public class AdminInvoicesResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminInvoicesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Downloads invoice details as a CSV file</summary>
        /// <remarks>
        /// <para>Download invoice details as a csv file. Other detail info: Returns: invoice details csv file</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ORDER [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>endTime: End time is exclusive, using ISO 8601 format e.g. yyyy-MM-dd'T'HH:mm:ssZZ</description></item>
        /// <item><description>feature: Feature to filter invoice details by.</description></item>
        /// <item><description>itemId: Item identifier to filter invoice details by.</description></item>
        /// <item><description>itemType: Item type to filter invoice details by.</description></item>
        /// <item><description>startTime: Start time is inclusive, using ISO 8601 format e.g. yyyy-MM-dd'T'HH:mm:ssZZ</description></item>
        /// </list>
        /// </remarks>
        // Download — Downloads invoice details as a CSV file
        // GET /platform/admin/namespaces/{namespace}/invoice/details.csv
        public async Task<System.IO.Stream> DownloadAsync(
            AdminInvoicesDownloadRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/invoice/details.csv")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("endTime", req.EndTime)
                .WithQueryParam("feature", req.Feature)
                .WithQueryParam("itemId", req.ItemId)
                .WithQueryParam("itemType", req.ItemType)
                .WithQueryParam("startTime", req.StartTime)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return new System.IO.MemoryStream(resp.Body);
        }

        /// <summary>Generates an invoice summary</summary>
        /// <remarks>
        /// <para>Generate invoice summary. Other detail info: Returns: query orders</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:ORDER [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>endTime: End time is exclusive, using ISO 8601 format e.g. yyyy-MM-dd'T'HH:mm:ssZZ</description></item>
        /// <item><description>feature: Feature to include in the summary.</description></item>
        /// <item><description>itemId: Item identifier to filter the summary by.</description></item>
        /// <item><description>itemType: Item type to filter the summary by.</description></item>
        /// <item><description>startTime: Start time is inclusive, using ISO 8601 format e.g. yyyy-MM-dd'T'HH:mm:ssZZ</description></item>
        /// </list>
        /// </remarks>
        // GenerateSummary — Generates an invoice summary
        // GET /platform/admin/namespaces/{namespace}/invoice/summary
        public async Task<PlatformModels.InvoiceSummary> GenerateSummaryAsync(
            AdminInvoicesGenerateSummaryRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/invoice/summary")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("endTime", req.EndTime)
                .WithQueryParam("feature", req.Feature)
                .WithQueryParam("itemId", req.ItemId)
                .WithQueryParam("itemType", req.ItemType)
                .WithQueryParam("startTime", req.StartTime)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.InvoiceSummary>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}