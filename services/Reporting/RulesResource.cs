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
using ReportingModels = AccelByte.SDK.Services.Reporting.Models;

namespace AccelByte.SDK.Services.Reporting
{





    // AdminRulesCreateRequest — Creates an auto moderation rule
    // POST /reporting/v1/admin/namespaces/{namespace}/rule
    public class AdminRulesCreateRequest
    {
        // Required
        public ReportingModels.RestapiModerationRuleRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRulesCreateRequest(ReportingModels.RestapiModerationRuleRequest body)
        {
            Body = body;
        }
    }

    // AdminRulesUpdateRequest — Updates an auto moderation rule
    // PUT /reporting/v1/admin/namespaces/{namespace}/rule/{ruleId}
    public class AdminRulesUpdateRequest
    {
        // Required
        public string RuleId { get; }
        public ReportingModels.RestapiModerationRuleRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRulesUpdateRequest(string ruleId, ReportingModels.RestapiModerationRuleRequest body)
        {
            RuleId = ruleId;
            Body = body;
        }
    }

    // AdminRulesDeleteRequest — Deletes an auto moderation rule
    // DELETE /reporting/v1/admin/namespaces/{namespace}/rule/{ruleId}
    public class AdminRulesDeleteRequest
    {
        // Required
        public string RuleId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRulesDeleteRequest(string ruleId)
        {
            RuleId = ruleId;
        }
    }

    // AdminRulesUpdateStatusRequest — Enables or disables an auto moderation rule
    // PUT /reporting/v1/admin/namespaces/{namespace}/rule/{ruleId}/status
    public class AdminRulesUpdateStatusRequest
    {
        // Required
        public string RuleId { get; }
        public ReportingModels.RestapiModerationRuleActiveRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRulesUpdateStatusRequest(string ruleId, ReportingModels.RestapiModerationRuleActiveRequest body)
        {
            RuleId = ruleId;
            Body = body;
        }
    }

    // AdminRulesListRequest — Lists auto moderation rules for a namespace
    // GET /reporting/v1/admin/namespaces/{namespace}/rules
    public class AdminRulesListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string Category { get; set; }
        public string ExtensionCategory { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminRulesListRequest()
        {
        }
    }

    // AdminRulesGetRequest — Retrieves an auto moderation rule
    // GET /reporting/v1/admin/namespaces/{namespace}/rules/{ruleId}
    public class AdminRulesGetRequest
    {
        // Required
        public string RuleId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRulesGetRequest(string ruleId)
        {
            RuleId = ruleId;
        }
    }


    // AdminRulesResource — admin-scoped rules operations.
    public class AdminRulesResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminRulesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Creates an auto moderation rule</summary>
        /// <remarks>
        /// <para>Creates an auto moderation rule for the namespace. Supported categories: UGC, USER, CHAT, EXTENSION. Supported actions: `hideContent` (hides the content), banAccount (bans the user account), deleteChat (deletes the chat). The action field (deprecated) — use the actions field instead.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:RULE [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates an auto moderation rule
        // POST /reporting/v1/admin/namespaces/{namespace}/rule
        public async Task CreateAsync(
            AdminRulesCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/reporting/v1/admin/namespaces/{namespace}/rule")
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

        /// <summary>Updates an auto moderation rule</summary>
        /// <remarks>
        /// <para>Updates an auto moderation rule for the namespace. Supported categories: UGC, USER, CHAT, EXTENSION. Supported actions: `hideContent` (hides the content), banAccount (bans the user account), deleteChat (deletes the chat). The action field (deprecated) — use the actions field instead.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:RULE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>ruleId: Auto moderation rule ID.</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates an auto moderation rule
        // PUT /reporting/v1/admin/namespaces/{namespace}/rule/{ruleId}
        public async Task<ReportingModels.RestapiModerationRuleResponse> UpdateAsync(
            AdminRulesUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/reporting/v1/admin/namespaces/{namespace}/rule/{ruleId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("ruleId", req.RuleId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ReportingModels.RestapiModerationRuleResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes an auto moderation rule</summary>
        /// <remarks>
        /// <para>Deletes the auto moderation rule with the specified ID.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:RULE [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>ruleId: Auto moderation rule ID.</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes an auto moderation rule
        // DELETE /reporting/v1/admin/namespaces/{namespace}/rule/{ruleId}
        public async Task DeleteAsync(
            AdminRulesDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/reporting/v1/admin/namespaces/{namespace}/rule/{ruleId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("ruleId", req.RuleId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Enables or disables an auto moderation rule</summary>
        /// <remarks>
        /// <para>Enables or disables the auto moderation rule with the specified ID.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:RULE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>ruleId: Auto moderation rule ID.</description></item>
        /// </list>
        /// </remarks>
        // UpdateStatus — Enables or disables an auto moderation rule
        // PUT /reporting/v1/admin/namespaces/{namespace}/rule/{ruleId}/status
        public async Task UpdateStatusAsync(
            AdminRulesUpdateStatusRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/reporting/v1/admin/namespaces/{namespace}/rule/{ruleId}/status")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("ruleId", req.RuleId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Lists auto moderation rules for a namespace</summary>
        /// <remarks>
        /// <para>Lists auto moderation rules for a namespace with offset/limit pagination.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:RULE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>category: Filter rules by category</description></item>
        /// <item><description>extensionCategory: Filter rules by extension category</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // List — Lists auto moderation rules for a namespace
        // GET /reporting/v1/admin/namespaces/{namespace}/rules
        public async Task<ReportingModels.RestapiModerationRulesList> ListAsync(
            AdminRulesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/reporting/v1/admin/namespaces/{namespace}/rules")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("category", req.Category)
                .WithQueryParamOptional("extensionCategory", req.ExtensionCategory)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ReportingModels.RestapiModerationRulesList>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves an auto moderation rule</summary>
        /// <remarks>
        /// <para>Retrieves the auto moderation rule with the specified ID.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:RULE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>ruleId: Auto moderation rule ID.</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves an auto moderation rule
        // GET /reporting/v1/admin/namespaces/{namespace}/rules/{ruleId}
        public async Task<ReportingModels.RestapiModerationRuleResponse> GetAsync(
            AdminRulesGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/reporting/v1/admin/namespaces/{namespace}/rules/{ruleId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("ruleId", req.RuleId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<ReportingModels.RestapiModerationRuleResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}