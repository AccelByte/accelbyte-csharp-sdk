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
using CsmModels = AccelByte.SDK.Services.Csm.Models;

namespace AccelByte.SDK.Services.Csm
{





    // AdminConfigListSecretsRequest — Get list of environment secrets (v5)
    // GET /csm/v5/admin/namespaces/{namespace}/apps/{app}/secrets
    public class AdminConfigListSecretsRequest
    {
        // Required
        public string App { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminConfigListSecretsRequest(string app)
        {
            App = app;
        }
    }

    // AdminConfigCreateSecretRequest — Save an environment secret (v5)
    // POST /csm/v5/admin/namespaces/{namespace}/apps/{app}/secrets
    public class AdminConfigCreateSecretRequest
    {
        // Required
        public string App { get; }
        public CsmModels.ApimodelSaveSecretV5Request Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminConfigCreateSecretRequest(string app, CsmModels.ApimodelSaveSecretV5Request body)
        {
            App = app;
            Body = body;
        }
    }

    // AdminConfigUpdateSecretRequest — Update an environment secret (v5)
    // PUT /csm/v5/admin/namespaces/{namespace}/apps/{app}/secrets/{configId}
    public class AdminConfigUpdateSecretRequest
    {
        // Required
        public string App { get; }
        public string ConfigId { get; }
        public CsmModels.ApimodelUpdateSecretV5Request Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminConfigUpdateSecretRequest(string app, string configId, CsmModels.ApimodelUpdateSecretV5Request body)
        {
            App = app;
            ConfigId = configId;
            Body = body;
        }
    }

    // AdminConfigDeleteSecretRequest — Delete an environment secret (v5)
    // DELETE /csm/v5/admin/namespaces/{namespace}/apps/{app}/secrets/{configId}
    public class AdminConfigDeleteSecretRequest
    {
        // Required
        public string App { get; }
        public string ConfigId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminConfigDeleteSecretRequest(string app, string configId)
        {
            App = app;
            ConfigId = configId;
        }
    }

    // AdminConfigListVariablesRequest — Get list of environment variables (v5)
    // GET /csm/v5/admin/namespaces/{namespace}/apps/{app}/variables
    public class AdminConfigListVariablesRequest
    {
        // Required
        public string App { get; }

        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }

        public AdminConfigListVariablesRequest(string app)
        {
            App = app;
        }
    }

    // AdminConfigCreateVariableRequest — Save an environment variable (v5)
    // POST /csm/v5/admin/namespaces/{namespace}/apps/{app}/variables
    public class AdminConfigCreateVariableRequest
    {
        // Required
        public string App { get; }
        public CsmModels.ApimodelSaveAppConfigV5Request Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminConfigCreateVariableRequest(string app, CsmModels.ApimodelSaveAppConfigV5Request body)
        {
            App = app;
            Body = body;
        }
    }

    // AdminConfigUpdateVariableRequest — Update an environment variable (v5)
    // PUT /csm/v5/admin/namespaces/{namespace}/apps/{app}/variables/{configId}
    public class AdminConfigUpdateVariableRequest
    {
        // Required
        public string App { get; }
        public string ConfigId { get; }
        public CsmModels.ApimodelUpdateAppConfigV5Request Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminConfigUpdateVariableRequest(string app, string configId, CsmModels.ApimodelUpdateAppConfigV5Request body)
        {
            App = app;
            ConfigId = configId;
            Body = body;
        }
    }

    // AdminConfigDeleteVariableRequest — Delete an environment variable (v5)
    // DELETE /csm/v5/admin/namespaces/{namespace}/apps/{app}/variables/{configId}
    public class AdminConfigDeleteVariableRequest
    {
        // Required
        public string App { get; }
        public string ConfigId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminConfigDeleteVariableRequest(string app, string configId)
        {
            App = app;
            ConfigId = configId;
        }
    }


    // AdminConfigResource — admin-scoped config operations.
    public class AdminConfigResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminConfigResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Get list of environment secrets (v5)</summary>
        /// <remarks>
        /// <para>Required permission : &amp;lt;code&amp;gt;ADMIN:NAMESPACE:{namespace}:EXTEND:SECRET [READ]&amp;lt;/code&amp;gt;</para>
        /// <para>Get list of environment secrets per app.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Limit</description></item>
        /// <item><description>offset: Offset</description></item>
        /// </list>
        /// </remarks>
        // ListSecrets — Get list of environment secrets (v5)
        // GET /csm/v5/admin/namespaces/{namespace}/apps/{app}/secrets
        public async Task<CsmModels.ApimodelGetListOfAppConfigsV5Response> ListSecretsAsync(
            AdminConfigListSecretsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/csm/v5/admin/namespaces/{namespace}/apps/{app}/secrets")
                .WithPathParam("app", req.App)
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

            return JsonConvert.DeserializeObject<CsmModels.ApimodelGetListOfAppConfigsV5Response>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Save an environment secret (v5)</summary>
        /// <remarks>
        /// <para>Required permission : &amp;lt;code&amp;gt;ADMIN:NAMESPACE:{namespace}:EXTEND:SECRET [CREATE]&amp;lt;/code&amp;gt;</para>
        /// <para>Save an environment secret. Secret will always be masked.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // CreateSecret — Save an environment secret (v5)
        // POST /csm/v5/admin/namespaces/{namespace}/apps/{app}/secrets
        public async Task<CsmModels.ApimodelSaveAppConfigV5Response> CreateSecretAsync(
            AdminConfigCreateSecretRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/csm/v5/admin/namespaces/{namespace}/apps/{app}/secrets")
                .WithPathParam("app", req.App)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelSaveAppConfigV5Response>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Update an environment secret (v5)</summary>
        /// <remarks>
        /// <para>Required permission : &amp;lt;code&amp;gt;ADMIN:NAMESPACE:{namespace}:EXTEND:SECRET [UPDATE]&amp;lt;/code&amp;gt;</para>
        /// <para>Update an environment secret. Secret will always be masked.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name</description></item>
        /// <item><description>configId: Config ID</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateSecret — Update an environment secret (v5)
        // PUT /csm/v5/admin/namespaces/{namespace}/apps/{app}/secrets/{configId}
        public async Task<CsmModels.ApimodelUpdateAppConfigV5Response> UpdateSecretAsync(
            AdminConfigUpdateSecretRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/csm/v5/admin/namespaces/{namespace}/apps/{app}/secrets/{configId}")
                .WithPathParam("app", req.App)
                .WithPathParam("configId", req.ConfigId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelUpdateAppConfigV5Response>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Delete an environment secret (v5)</summary>
        /// <remarks>
        /// <para>Required permission : &amp;lt;code&amp;gt;ADMIN:NAMESPACE:{namespace}:EXTEND:SECRET [DELETE]&amp;lt;/code&amp;gt;</para>
        /// <para>Delete an environment secret by its config id.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name</description></item>
        /// <item><description>configId: Config ID</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // DeleteSecret — Delete an environment secret (v5)
        // DELETE /csm/v5/admin/namespaces/{namespace}/apps/{app}/secrets/{configId}
        public async Task DeleteSecretAsync(
            AdminConfigDeleteSecretRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/csm/v5/admin/namespaces/{namespace}/apps/{app}/secrets/{configId}")
                .WithPathParam("app", req.App)
                .WithPathParam("configId", req.ConfigId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Get list of environment variables (v5)</summary>
        /// <remarks>
        /// <para>Required permission : &amp;lt;code&amp;gt;ADMIN:NAMESPACE:{namespace}:EXTEND:VARIABLE [READ]&amp;lt;/code&amp;gt;</para>
        /// <para>Get list of environment variables per app.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Limit</description></item>
        /// <item><description>offset: Offset</description></item>
        /// </list>
        /// </remarks>
        // ListVariables — Get list of environment variables (v5)
        // GET /csm/v5/admin/namespaces/{namespace}/apps/{app}/variables
        public async Task<CsmModels.ApimodelGetListOfAppConfigsV5Response> ListVariablesAsync(
            AdminConfigListVariablesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/csm/v5/admin/namespaces/{namespace}/apps/{app}/variables")
                .WithPathParam("app", req.App)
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

            return JsonConvert.DeserializeObject<CsmModels.ApimodelGetListOfAppConfigsV5Response>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Save an environment variable (v5)</summary>
        /// <remarks>
        /// <para>Required permission : &amp;lt;code&amp;gt;ADMIN:NAMESPACE:{namespace}:EXTEND:VARIABLE [CREATE]&amp;lt;/code&amp;gt;</para>
        /// <para>Save an environment variable.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // CreateVariable — Save an environment variable (v5)
        // POST /csm/v5/admin/namespaces/{namespace}/apps/{app}/variables
        public async Task<CsmModels.ApimodelSaveAppConfigV5Response> CreateVariableAsync(
            AdminConfigCreateVariableRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/csm/v5/admin/namespaces/{namespace}/apps/{app}/variables")
                .WithPathParam("app", req.App)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelSaveAppConfigV5Response>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Update an environment variable (v5)</summary>
        /// <remarks>
        /// <para>Required permission : &amp;lt;code&amp;gt;ADMIN:NAMESPACE:{namespace}:EXTEND:VARIABLE [UPDATE]&amp;lt;/code&amp;gt;</para>
        /// <para>Update an environment variable.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name</description></item>
        /// <item><description>configId: Config ID</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateVariable — Update an environment variable (v5)
        // PUT /csm/v5/admin/namespaces/{namespace}/apps/{app}/variables/{configId}
        public async Task<CsmModels.ApimodelUpdateAppConfigV5Response> UpdateVariableAsync(
            AdminConfigUpdateVariableRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/csm/v5/admin/namespaces/{namespace}/apps/{app}/variables/{configId}")
                .WithPathParam("app", req.App)
                .WithPathParam("configId", req.ConfigId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<CsmModels.ApimodelUpdateAppConfigV5Response>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Delete an environment variable (v5)</summary>
        /// <remarks>
        /// <para>Required permission : &amp;lt;code&amp;gt;ADMIN:NAMESPACE:{namespace}:EXTEND:VARIABLE [DELETE]&amp;lt;/code&amp;gt;</para>
        /// <para>Delete an environment variable by its config id.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>app: App Name</description></item>
        /// <item><description>configId: Config ID</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // DeleteVariable — Delete an environment variable (v5)
        // DELETE /csm/v5/admin/namespaces/{namespace}/apps/{app}/variables/{configId}
        public async Task DeleteVariableAsync(
            AdminConfigDeleteVariableRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/csm/v5/admin/namespaces/{namespace}/apps/{app}/variables/{configId}")
                .WithPathParam("app", req.App)
                .WithPathParam("configId", req.ConfigId)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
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