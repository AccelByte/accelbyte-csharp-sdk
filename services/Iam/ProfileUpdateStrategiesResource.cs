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
using IamModels = AccelByte.SDK.Services.Iam.Models;

namespace AccelByte.SDK.Services.Iam
{




    // ProfileUpdateStrategiesListRequest — Retrieves profile update strategies for a namespace
    // GET /iam/v3/public/namespaces/{namespace}/profileUpdateStrategies
    public class ProfileUpdateStrategiesListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string Field { get; set; }

        public ProfileUpdateStrategiesListRequest()
        {
        }
    }


    // ProfileUpdateStrategiesResource — public-scoped profile-update-strategies operations.
    public class ProfileUpdateStrategiesResource
    {
        private readonly IAccelByteInstance _sdk;

        public ProfileUpdateStrategiesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves profile update strategies for a namespace</summary>
        /// <remarks>
        /// <para>Is for public user to get profile update strategy by namespace and field.</para>
        /// <para>Note: If the config is not found, this API will return a config with unlimited.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>field: Target field</description></item>
        /// </list>
        /// </remarks>
        // List — Retrieves profile update strategies for a namespace
        // GET /iam/v3/public/namespaces/{namespace}/profileUpdateStrategies
        public async Task<IamModels.ModelGetProfileUpdateStrategyConfigResponse> ListAsync(
            ProfileUpdateStrategiesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/profileUpdateStrategies")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("field", req.Field)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelGetProfileUpdateStrategyConfigResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminProfileUpdateStrategiesListRequest — Retrieves profile update strategies for a namespace
    // GET /iam/v3/admin/namespaces/{namespace}/profileUpdateStrategies
    public class AdminProfileUpdateStrategiesListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string Field { get; set; }

        public AdminProfileUpdateStrategiesListRequest()
        {
        }
    }

    // AdminProfileUpdateStrategiesUpdateRequest — Updates profile update strategies for a namespace
    // PUT /iam/v3/admin/namespaces/{namespace}/profileUpdateStrategies
    public class AdminProfileUpdateStrategiesUpdateRequest
    {
        // Required
        public string Field { get; }
        public IamModels.ModelUpdateProfileUpdateStrategyConfigRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminProfileUpdateStrategiesUpdateRequest(string field, IamModels.ModelUpdateProfileUpdateStrategyConfigRequest body)
        {
            Field = field;
            Body = body;
        }
    }


    // AdminProfileUpdateStrategiesResource — admin-scoped profile-update-strategies operations.
    public class AdminProfileUpdateStrategiesResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminProfileUpdateStrategiesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves profile update strategies for a namespace</summary>
        /// <remarks>
        /// <para>Is for admin to get profile update strategy by namespace and field.</para>
        /// <para>Note: If the config is not found, this API will return a config with unlimited.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:PROFILESTRATEGY [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>field: Target field</description></item>
        /// </list>
        /// </remarks>
        // List — Retrieves profile update strategies for a namespace
        // GET /iam/v3/admin/namespaces/{namespace}/profileUpdateStrategies
        public async Task<IamModels.ModelGetProfileUpdateStrategyConfigResponse> ListAsync(
            AdminProfileUpdateStrategiesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/profileUpdateStrategies")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("field", req.Field)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelGetProfileUpdateStrategyConfigResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates profile update strategies for a namespace</summary>
        /// <remarks>
        /// <para>Updates profile update strategies for the namespace with upsert behavior.</para>
        /// <para>Note: The 'config' field only applies when type is 'limited'.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:PROFILESTRATEGY [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>field: Target field</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates profile update strategies for a namespace
        // PUT /iam/v3/admin/namespaces/{namespace}/profileUpdateStrategies
        public async Task<IamModels.ModelSimpleProfileUpdateStrategyConfigs> UpdateAsync(
            AdminProfileUpdateStrategiesUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/profileUpdateStrategies")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("field", req.Field)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelSimpleProfileUpdateStrategyConfigs>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}