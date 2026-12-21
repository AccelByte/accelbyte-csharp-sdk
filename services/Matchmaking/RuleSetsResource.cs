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
using MatchmakingModels = AccelByte.SDK.Services.Matchmaking.Models;

namespace AccelByte.SDK.Services.Matchmaking
{





    // AdminRuleSetsListRequest — Lists rule sets in the namespace
    // GET /match2/v1/namespaces/{namespace}/rulesets
    public class AdminRuleSetsListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public string Name { get; set; }
        public long? Offset { get; set; }

        public AdminRuleSetsListRequest()
        {
        }
    }

    // AdminRuleSetsCreateRequest — Creates a match rule set
    // POST /match2/v1/namespaces/{namespace}/rulesets
    public class AdminRuleSetsCreateRequest
    {
        // Required
        public MatchmakingModels.ApiRuleSetPayload Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRuleSetsCreateRequest(MatchmakingModels.ApiRuleSetPayload body)
        {
            Body = body;
        }
    }

    // AdminRuleSetsGetRequest — Retrieves details for a rule set
    // GET /match2/v1/namespaces/{namespace}/rulesets/{ruleset}
    public class AdminRuleSetsGetRequest
    {
        // Required
        public string Ruleset { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRuleSetsGetRequest(string ruleset)
        {
            Ruleset = ruleset;
        }
    }

    // AdminRuleSetsUpdateRequest — Updates a match rule set
    // PUT /match2/v1/namespaces/{namespace}/rulesets/{ruleset}
    public class AdminRuleSetsUpdateRequest
    {
        // Required
        public string Ruleset { get; }
        public MatchmakingModels.ApiRuleSetPayload Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRuleSetsUpdateRequest(string ruleset, MatchmakingModels.ApiRuleSetPayload body)
        {
            Ruleset = ruleset;
            Body = body;
        }
    }

    // AdminRuleSetsDeleteRequest — Deletes a rule set
    // DELETE /match2/v1/namespaces/{namespace}/rulesets/{ruleset}
    public class AdminRuleSetsDeleteRequest
    {
        // Required
        public string Ruleset { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminRuleSetsDeleteRequest(string ruleset)
        {
            Ruleset = ruleset;
        }
    }


    // AdminRuleSetsResource — admin-scoped rule-sets operations.
    public class AdminRuleSetsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminRuleSetsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Lists rule sets in the namespace</summary>
        /// <remarks>
        /// <para>Lists rule sets registered in the namespace. Pagination is offset-based using the limit and offset query parameters.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:MATCHMAKING:RULES [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>name: Rule Set name</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// </list>
        /// </remarks>
        // List — Lists rule sets in the namespace
        // GET /match2/v1/namespaces/{namespace}/rulesets
        public async Task<MatchmakingModels.ApiListRuleSetsResponse> ListAsync(
            AdminRuleSetsListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/match2/v1/namespaces/{namespace}/rulesets")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("name", req.Name)
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<MatchmakingModels.ApiListRuleSetsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Creates a match rule set</summary>
        /// <remarks>
        /// <para>Creates a new rule set.</para>
        /// <para>A rule set has a name and contains arbitrary data meaningful to one or more match functions. A match pool uses the name to select the rule set data to send to the match function when matchmaking in that pool.</para>
        /// <para>To use a custom rule set, set enable_custom_match_function=true. Default: false.</para>
        /// <para>When enable_custom_match_function=true, the rule set only checks whether the rule is valid JSON.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:MATCHMAKING:RULES [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a match rule set
        // POST /match2/v1/namespaces/{namespace}/rulesets
        public async Task CreateAsync(
            AdminRuleSetsCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/match2/v1/namespaces/{namespace}/rulesets")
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

        /// <summary>Retrieves details for a rule set</summary>
        /// <remarks>
        /// <para>Returns the configuration and details for the specified rule set.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:MATCHMAKING:RULES [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>ruleset: Name of the rule set</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves details for a rule set
        // GET /match2/v1/namespaces/{namespace}/rulesets/{ruleset}
        public async Task<MatchmakingModels.ApiRuleSetPayload> GetAsync(
            AdminRuleSetsGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/match2/v1/namespaces/{namespace}/rulesets/{ruleset}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("ruleset", req.Ruleset)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<MatchmakingModels.ApiRuleSetPayload>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates a match rule set</summary>
        /// <remarks>
        /// <para>Updates an existing matchmaking rule set.</para>
        /// <para>To use a custom rule set, set enable_custom_match_function=true. Default: false.</para>
        /// <para>When enable_custom_match_function=true, the rule set only checks whether the rule is valid JSON.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:MATCHMAKING:RULES [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>ruleset: Name of the match rule set</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates a match rule set
        // PUT /match2/v1/namespaces/{namespace}/rulesets/{ruleset}
        public async Task<MatchmakingModels.ApiRuleSetPayload> UpdateAsync(
            AdminRuleSetsUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/match2/v1/namespaces/{namespace}/rulesets/{ruleset}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("ruleset", req.Ruleset)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<MatchmakingModels.ApiRuleSetPayload>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes a rule set</summary>
        /// <remarks>
        /// <para>Deletes an existing rule set.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:MATCHMAKING:RULES [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>ruleset: Name of the rule set</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes a rule set
        // DELETE /match2/v1/namespaces/{namespace}/rulesets/{ruleset}
        public async Task DeleteAsync(
            AdminRuleSetsDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/match2/v1/namespaces/{namespace}/rulesets/{ruleset}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("ruleset", req.Ruleset)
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