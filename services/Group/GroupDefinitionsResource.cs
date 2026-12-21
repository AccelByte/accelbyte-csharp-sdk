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
using GroupModels = AccelByte.SDK.Services.Group.Models;

namespace AccelByte.SDK.Services.Group
{





    // AdminGroupDefinitionsListRequest — Lists group configurations
    // GET /group/v1/admin/namespaces/{namespace}/configuration
    public class AdminGroupDefinitionsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminGroupDefinitionsListRequest()
        {
        }
    }

    // AdminGroupDefinitionsCreateRequest — Creates a new group configuration
    // POST /group/v1/admin/namespaces/{namespace}/configuration
    public class AdminGroupDefinitionsCreateRequest
    {
        // Required
        public GroupModels.ModelsCreateGroupConfigurationRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGroupDefinitionsCreateRequest(GroupModels.ModelsCreateGroupConfigurationRequest body)
        {
            Body = body;
        }
    }

    // AdminGroupDefinitionsSetDefaultRequest — Initiates the default group service configuration for the namespace
    // POST /group/v1/admin/namespaces/{namespace}/configuration/initiate
    public class AdminGroupDefinitionsSetDefaultRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminGroupDefinitionsSetDefaultRequest()
        {
        }
    }

    // AdminGroupDefinitionsGetRequest — Retrieves a group configuration
    // GET /group/v1/admin/namespaces/{namespace}/configuration/{configurationCode}
    public class AdminGroupDefinitionsGetRequest
    {
        // Required
        public string ConfigurationCode { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGroupDefinitionsGetRequest(string configurationCode)
        {
            ConfigurationCode = configurationCode;
        }
    }

    // AdminGroupDefinitionsDeleteRequest — Deletes a group configuration
    // DELETE /group/v1/admin/namespaces/{namespace}/configuration/{configurationCode}
    public class AdminGroupDefinitionsDeleteRequest
    {
        // Required
        public string ConfigurationCode { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGroupDefinitionsDeleteRequest(string configurationCode)
        {
            ConfigurationCode = configurationCode;
        }
    }

    // AdminGroupDefinitionsUpdateRequest — Updates an existing group configuration
    // PATCH /group/v1/admin/namespaces/{namespace}/configuration/{configurationCode}
    public class AdminGroupDefinitionsUpdateRequest
    {
        // Required
        public string ConfigurationCode { get; }
        public GroupModels.ModelsUpdateGroupConfigurationRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGroupDefinitionsUpdateRequest(string configurationCode, GroupModels.ModelsUpdateGroupConfigurationRequest body)
        {
            ConfigurationCode = configurationCode;
            Body = body;
        }
    }

    // AdminGroupDefinitionsUpdateGlobalRuleRequest — Updates a global rule in a group configuration
    // PUT /group/v1/admin/namespaces/{namespace}/configuration/{configurationCode}/rules/{allowedAction}
    public class AdminGroupDefinitionsUpdateGlobalRuleRequest
    {
        // Required
        public string AllowedAction { get; }
        public string ConfigurationCode { get; }
        public GroupModels.ModelsUpdateGroupConfigurationGlobalRulesRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGroupDefinitionsUpdateGlobalRuleRequest(string allowedAction, string configurationCode, GroupModels.ModelsUpdateGroupConfigurationGlobalRulesRequest body)
        {
            AllowedAction = allowedAction;
            ConfigurationCode = configurationCode;
            Body = body;
        }
    }

    // AdminGroupDefinitionsDeleteGlobalRuleRequest — Deletes a global rule from a group configuration
    // DELETE /group/v1/admin/namespaces/{namespace}/configuration/{configurationCode}/rules/{allowedAction}
    public class AdminGroupDefinitionsDeleteGlobalRuleRequest
    {
        // Required
        public string AllowedAction { get; }
        public string ConfigurationCode { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminGroupDefinitionsDeleteGlobalRuleRequest(string allowedAction, string configurationCode)
        {
            AllowedAction = allowedAction;
            ConfigurationCode = configurationCode;
        }
    }


    // AdminGroupDefinitionsResource — admin-scoped group-definitions operations.
    public class AdminGroupDefinitionsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminGroupDefinitionsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists group configurations</summary>
        /// <remarks>
        /// <para>Retrieves the group service configuration for the namespace. This configuration defines the main rules of the service, and each namespace has its own configuration. Supports pagination via the limit and offset query parameters.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:GROUP:CONFIGURATION [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // List — Lists group configurations
        // GET /group/v1/admin/namespaces/{namespace}/configuration
        public async Task<GroupModels.ModelsListConfigurationResponse> ListAsync(
            AdminGroupDefinitionsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/group/v1/admin/namespaces/{namespace}/configuration")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GroupModels.ModelsListConfigurationResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a new group configuration</summary>
        /// <remarks>
        /// <para>Creates a new group service configuration for the namespace. Before creating the configuration, ensure that the member roles for admin and group member already exist.</para>
        /// <para>For each global rule, specify the rule detail with these fields:</para>
        /// <para>* **ruleAttribute**: attribute of the player to check</para>
        /// <para>* **ruleCriteria**: criteria for the value. Valid values: EQUAL, MINIMUM, MAXIMUM</para>
        /// <para>* **ruleValue**: value to check against</para>
        /// <para>Set allowedAction to any valid action in the Group Service. For this configuration, the only valid value is `createGroup`.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:GROUP:CONFIGURATION [CREATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a new group configuration
        // POST /group/v1/admin/namespaces/{namespace}/configuration
        public async Task<GroupModels.ModelsCreateGroupConfigurationResponse> CreateAsync(
            AdminGroupDefinitionsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/group/v1/admin/namespaces/{namespace}/configuration")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GroupModels.ModelsCreateGroupConfigurationResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Initiates the default group service configuration for the namespace</summary>
        /// <remarks>
        /// <para>Initiates a default group service configuration for the namespace. Automatically creates default configuration and member roles with default permissions.</para>
        /// <para>Default permissions for the admin role include:</para>
        /// <para>- Permission to invite users to a group</para>
        /// <para>- Permission to accept or reject join requests</para>
        /// <para>- Permission to kick group members</para>
        /// <para>The default maximum member count is 50 with no global rules configured.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:GROUP:CONFIGURATION [CREATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // SetDefault — Initiates the default group service configuration for the namespace
        // POST /group/v1/admin/namespaces/{namespace}/configuration/initiate
        public async Task<GroupModels.ModelsCreateGroupConfigurationResponse> SetDefaultAsync(
            AdminGroupDefinitionsSetDefaultRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/group/v1/admin/namespaces/{namespace}/configuration/initiate")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GroupModels.ModelsCreateGroupConfigurationResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a group configuration</summary>
        /// <remarks>
        /// <para>By its configuration code. This configuration defines the main rules of the service, and each namespace has its own configuration.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:GROUP:CONFIGURATION [READ]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>configurationCode: Group Configuration Code</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a group configuration
        // GET /group/v1/admin/namespaces/{namespace}/configuration/{configurationCode}
        public async Task<GroupModels.ModelsGetGroupConfigurationResponse> GetAsync(
            AdminGroupDefinitionsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/group/v1/admin/namespaces/{namespace}/configuration/{configurationCode}")
                .WithPathParam("configurationCode", req.ConfigurationCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GroupModels.ModelsGetGroupConfigurationResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a group configuration</summary>
        /// <remarks>
        /// <para>By its configuration code. This configuration defines the main rules of the service, and each namespace has its own configuration.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:GROUP:CONFIGURATION [DELETE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>configurationCode: Group Configuration Code</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a group configuration
        // DELETE /group/v1/admin/namespaces/{namespace}/configuration/{configurationCode}
        public async Task DeleteAsync(
            AdminGroupDefinitionsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/group/v1/admin/namespaces/{namespace}/configuration/{configurationCode}")
                .WithPathParam("configurationCode", req.ConfigurationCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Updates an existing group configuration</summary>
        /// <remarks>
        /// <para>By its configuration code. The groupAdminRoleId and groupMemberRoleId fields are read-only; update the member role to change permissions instead.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>configurationCode: Group Configuration Code</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates an existing group configuration
        // PATCH /group/v1/admin/namespaces/{namespace}/configuration/{configurationCode}
        public async Task<GroupModels.ModelsUpdateGroupConfigurationResponse> UpdateAsync(
            AdminGroupDefinitionsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/group/v1/admin/namespaces/{namespace}/configuration/{configurationCode}")
                .WithPathParam("configurationCode", req.ConfigurationCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GroupModels.ModelsUpdateGroupConfigurationResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a global rule in a group configuration</summary>
        /// <remarks>
        /// <para>Based on the allowed action. Replaces the existing rule permissions with those provided in the request.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:GROUP:CONFIGURATION [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>allowedAction: Allowed Action. The value should be any actions in the service</description></item>
        /// <item><description>configurationCode: Group Configuration Code</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateGlobalRule — Updates a global rule in a group configuration
        // PUT /group/v1/admin/namespaces/{namespace}/configuration/{configurationCode}/rules/{allowedAction}
        public async Task<GroupModels.ModelsUpdateGroupConfigurationResponse> UpdateGlobalRuleAsync(
            AdminGroupDefinitionsUpdateGlobalRuleRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/group/v1/admin/namespaces/{namespace}/configuration/{configurationCode}/rules/{allowedAction}")
                .WithPathParam("allowedAction", req.AllowedAction)
                .WithPathParam("configurationCode", req.ConfigurationCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GroupModels.ModelsUpdateGroupConfigurationResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a global rule from a group configuration</summary>
        /// <remarks>
        /// <para>Based on the allowed action. Returns success even if the specified allowed action does not exist in the global rules.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:GROUP:CONFIGURATION [UPDATE]</para>
        /// <para>Required client scope: social</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>allowedAction: Allowed Action. The value should be any actions in the service</description></item>
        /// <item><description>configurationCode: Group Configuration Code</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // DeleteGlobalRule — Deletes a global rule from a group configuration
        // DELETE /group/v1/admin/namespaces/{namespace}/configuration/{configurationCode}/rules/{allowedAction}
        public async Task<GroupModels.ModelsUpdateGroupConfigurationResponse> DeleteGlobalRuleAsync(
            AdminGroupDefinitionsDeleteGlobalRuleRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/group/v1/admin/namespaces/{namespace}/configuration/{configurationCode}/rules/{allowedAction}")
                .WithPathParam("allowedAction", req.AllowedAction)
                .WithPathParam("configurationCode", req.ConfigurationCode)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GroupModels.ModelsUpdateGroupConfigurationResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}