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




    // ConfigGetPublicRequest — Retrieves public system configuration values
    // GET /iam/v3/config/public
    public class ConfigGetPublicRequest
    {
        // Optional
        public string Namespace { get; set; }

        public ConfigGetPublicRequest()
        {
        }
    }

    // ConfigGetRequest — Retrieves a namespace configuration value
    // GET /iam/v3/public/namespaces/{namespace}/config/{configKey}
    public class ConfigGetRequest
    {
        // Required
        public string ConfigKey { get; }

        // Optional
        public string Namespace { get; set; }

        public ConfigGetRequest(string configKey)
        {
            ConfigKey = configKey;
        }
    }


    // ConfigResource — public-scoped config operations.
    public class ConfigResource
    {
        private readonly IAccelByteInstance _sdk;

        public ConfigResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves public system configuration values</summary>
        /// <remarks>
        /// <para>Retrieves publicly accessible system configuration values.</para>
        /// </remarks>
        // GetPublic — Retrieves public system configuration values
        // GET /iam/v3/config/public
        public async Task<IamModels.ModelInternalConfigResponse> GetPublicAsync(
            ConfigGetPublicRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/config/public")
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelInternalConfigResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a namespace configuration value</summary>
        /// <remarks>
        /// <para>Returns the value for the specified configuration key. The namespace must be a publisher or studio namespace.</para>
        /// <para>**Supported config keys:**</para>
        /// <para> * uniqueDisplayNameEnabled</para>
        /// <para> * usernameDisabled</para>
        /// <para> * mandatoryEmailVerificationEnabled</para>
        /// <para> * verificationCodeType</para>
        /// <para>If the key is verificationCodeType, the value format is '{collection}:{N}'; example: 'ABCDEFGHI:6', 'ABCDEFGHI1234:8', '01234567894:7'</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>configKey: The configuration key to retrieve.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a namespace configuration value
        // GET /iam/v3/public/namespaces/{namespace}/config/{configKey}
        public async Task<IamModels.ModelConfigValueResponse> GetAsync(
            ConfigGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/config/{configKey}")
                .WithPathParam("configKey", req.ConfigKey)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelConfigValueResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminConfigGetRequest — Retrieves a configuration value by key
    // GET /iam/v3/admin/namespaces/{namespace}/config/{configKey}
    public class AdminConfigGetRequest
    {
        // Required
        public string ConfigKey { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminConfigGetRequest(string configKey)
        {
            ConfigKey = configKey;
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

        /// <summary>Retrieves a configuration value by key</summary>
        /// <remarks>
        /// <para>Returns the value of a configuration key. The namespace must be a publisher or studio namespace.</para>
        /// <para>**Supported config keys:**</para>
        /// <para> * uniqueDisplayNameEnabled</para>
        /// <para> * usernameDisabled</para>
        /// <para> * mandatoryEmailVerificationEnabled</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>configKey: Configuration key to retrieve.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a configuration value by key
        // GET /iam/v3/admin/namespaces/{namespace}/config/{configKey}
        public async Task<IamModels.ModelConfigValueResponse> GetAsync(
            AdminConfigGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/config/{configKey}")
                .WithPathParam("configKey", req.ConfigKey)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelConfigValueResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}