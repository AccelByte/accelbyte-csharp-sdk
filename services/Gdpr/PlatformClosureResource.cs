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
using GdprModels = AccelByte.SDK.Services.Gdpr.Models;

namespace AccelByte.SDK.Services.Gdpr
{





    // AdminPlatformClosureListClientsRequest — Retrieves platform account closure client configurations
    // GET /gdpr/admin/namespaces/{namespace}/platforms/closure/clients
    public class AdminPlatformClosureListClientsRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminPlatformClosureListClientsRequest()
        {
        }
    }

    // AdminPlatformClosureValidateXboxBusinessPartnerCertificateRequest — Validates the Xbox Business Partner certificate file for account closure
    // POST /gdpr/admin/namespaces/{namespace}/platforms/xbox/closure/cert/validation
    public class AdminPlatformClosureValidateXboxBusinessPartnerCertificateRequest
    {
        // Required
        public GdprModels.DtoXboxBPCertValidationRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPlatformClosureValidateXboxBusinessPartnerCertificateRequest(GdprModels.DtoXboxBPCertValidationRequest body)
        {
            Body = body;
        }
    }

    // AdminPlatformClosureGetClientRequest — Retrieves the account closure client configuration for the specified platform
    // GET /gdpr/admin/namespaces/{namespace}/platforms/{platform}/closure/client
    public class AdminPlatformClosureGetClientRequest
    {
        // Required
        public string Platform { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPlatformClosureGetClientRequest(string platform)
        {
            Platform = platform;
        }
    }

    // AdminPlatformClosureUpdateClientRequest — Updates the account closure client configuration for the specified platform
    // POST /gdpr/admin/namespaces/{namespace}/platforms/{platform}/closure/client
    public class AdminPlatformClosureUpdateClientRequest
    {
        // Required
        public string Platform { get; }
        public GdprModels.DtoPlatformAccountClosureClientRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPlatformClosureUpdateClientRequest(string platform, GdprModels.DtoPlatformAccountClosureClientRequest body)
        {
            Platform = platform;
            Body = body;
        }
    }

    // AdminPlatformClosureDeleteClientRequest — Deletes the account closure client configuration for the specified platform
    // DELETE /gdpr/admin/namespaces/{namespace}/platforms/{platform}/closure/client
    public class AdminPlatformClosureDeleteClientRequest
    {
        // Required
        public string Platform { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPlatformClosureDeleteClientRequest(string platform)
        {
            Platform = platform;
        }
    }

    // AdminPlatformClosureMockClosureEventRequest — Creates a mock account closure event for the specified platform
    // POST /gdpr/admin/namespaces/{namespace}/platforms/{platform}/closure/mock
    public class AdminPlatformClosureMockClosureEventRequest
    {
        // Required
        public string Platform { get; }
        public GdprModels.DtoPlatformAccountClosureMockRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPlatformClosureMockClosureEventRequest(string platform, GdprModels.DtoPlatformAccountClosureMockRequest body)
        {
            Platform = platform;
            Body = body;
        }
    }

    // AdminPlatformClosureGetServicesRequest — Retrieves platform account closure service configurations for the namespace
    // GET /gdpr/admin/namespaces/{namespace}/services/platforms/closure/config
    public class AdminPlatformClosureGetServicesRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminPlatformClosureGetServicesRequest()
        {
        }
    }

    // AdminPlatformClosureUpdateServicesRequest — Updates platform account closure service configurations for the namespace
    // PUT /gdpr/admin/namespaces/{namespace}/services/platforms/closure/config
    public class AdminPlatformClosureUpdateServicesRequest
    {
        // Required
        public GdprModels.DtoServiceConfigurationUpdateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPlatformClosureUpdateServicesRequest(GdprModels.DtoServiceConfigurationUpdateRequest body)
        {
            Body = body;
        }
    }

    // AdminPlatformClosureResetServicesRequest — Resets platform account closure service configurations to defaults
    // DELETE /gdpr/admin/namespaces/{namespace}/services/platforms/closure/config
    public class AdminPlatformClosureResetServicesRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminPlatformClosureResetServicesRequest()
        {
        }
    }

    // AdminPlatformClosureGetHistoryRequest — Retrieves platform account closure histories across users in the namespace
    // GET /gdpr/admin/namespaces/{namespace}/users/platforms/closure/histories
    public class AdminPlatformClosureGetHistoryRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public long? Offset { get; set; }
        public string Platform { get; set; }
        public string UserId { get; set; }

        public AdminPlatformClosureGetHistoryRequest()
        {
        }
    }


    // AdminPlatformClosureResource — admin-scoped platform-closure operations.
    public class AdminPlatformClosureResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminPlatformClosureResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves platform account closure client configurations</summary>
        /// <remarks>
        /// <para>Get platform account closure configs.</para>
        /// <para>------</para>
        /// <para>Platform:</para>
        /// <para>	- steamnetwork</para>
        /// <para>	- xbox</para>
        /// <para>	- psn</para>
        /// <para>Scope: account</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:GDPR:CONFIGURATION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ListClients — Retrieves platform account closure client configurations
        // GET /gdpr/admin/namespaces/{namespace}/platforms/closure/clients
        public async Task<GdprModels.DtoPlatformAccountClosureClientsResponse> ListClientsAsync(
            AdminPlatformClosureListClientsRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/gdpr/admin/namespaces/{namespace}/platforms/closure/clients")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GdprModels.DtoPlatformAccountClosureClientsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Validates the Xbox Business Partner certificate file for account closure</summary>
        /// <remarks>
        /// <para>Checks whether the Xbox Business Partner certificate file has expired and returns its expiry date.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:GDPR:CONFIGURATION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ValidateXboxBusinessPartnerCertificate — Validates the Xbox Business Partner certificate file for account closure
        // POST /gdpr/admin/namespaces/{namespace}/platforms/xbox/closure/cert/validation
        public async Task<GdprModels.DtoXboxBPCertValidationResponse> ValidateXboxBusinessPartnerCertificateAsync(
            AdminPlatformClosureValidateXboxBusinessPartnerCertificateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/gdpr/admin/namespaces/{namespace}/platforms/xbox/closure/cert/validation")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GdprModels.DtoXboxBPCertValidationResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves the account closure client configuration for the specified platform</summary>
        /// <remarks>
        /// <para>Get platform account closure config.</para>
        /// <para>The namespace should be **publisher or studio namespace**</para>
        /// <para>---</para>
        /// <para>Platform:</para>
        /// <para>	- steamnetwork</para>
        /// <para>	- xbox</para>
        /// <para>	- psn</para>
        /// <para>Scope: account</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:GDPR:CONFIGURATION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platform: 3rd party platform</description></item>
        /// </list>
        /// </remarks>
        // GetClient — Retrieves the account closure client configuration for the specified platform
        // GET /gdpr/admin/namespaces/{namespace}/platforms/{platform}/closure/client
        public async Task<GdprModels.DtoPlatformAccountClosureClientResponse> GetClientAsync(
            AdminPlatformClosureGetClientRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/gdpr/admin/namespaces/{namespace}/platforms/{platform}/closure/client")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("platform", req.Platform)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GdprModels.DtoPlatformAccountClosureClientResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the account closure client configuration for the specified platform</summary>
        /// <remarks>
        /// <para>Update platform account closure client.</para>
        /// <para>The namespace should be the **publisher or studio namespace**.</para>
        /// <para>---</para>
        /// <para>Platform:</para>
        /// <para>	- steamnetwork</para>
        /// <para>	- xbox</para>
        /// <para>	- psn</para>
        /// <para>Scope: account</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:GDPR:CONFIGURATION [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platform: 3rd party platform</description></item>
        /// </list>
        /// </remarks>
        // UpdateClient — Updates the account closure client configuration for the specified platform
        // POST /gdpr/admin/namespaces/{namespace}/platforms/{platform}/closure/client
        public async Task UpdateClientAsync(
            AdminPlatformClosureUpdateClientRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/gdpr/admin/namespaces/{namespace}/platforms/{platform}/closure/client")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("platform", req.Platform)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Deletes the account closure client configuration for the specified platform</summary>
        /// <remarks>
        /// <para>Delete platform account closure client.</para>
        /// <para>The namespace should be **publisher or studio namespace**</para>
        /// <para>---</para>
        /// <para>Platform:</para>
        /// <para>	- steamnetwork</para>
        /// <para>	- xbox</para>
        /// <para>	- psn</para>
        /// <para>Scope: account</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:GDPR:CONFIGURATION [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platform: 3rd party platform</description></item>
        /// </list>
        /// </remarks>
        // DeleteClient — Deletes the account closure client configuration for the specified platform
        // DELETE /gdpr/admin/namespaces/{namespace}/platforms/{platform}/closure/client
        public async Task DeleteClientAsync(
            AdminPlatformClosureDeleteClientRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/gdpr/admin/namespaces/{namespace}/platforms/{platform}/closure/client")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("platform", req.Platform)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Creates a mock account closure event for the specified platform</summary>
        /// <remarks>
        /// <para>Mock platform account closure data.</para>
        /// <para>-----</para>
        /// <para>**This is only for testing**</para>
        /// <para>Platform:</para>
        /// <para>- steamnetwork</para>
        /// <para>- xbox</para>
        /// <para>- psn</para>
        /// <para>Scope: account</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:GDPR:CONFIGURATION [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>platform: 3rd party platform</description></item>
        /// </list>
        /// </remarks>
        // MockClosureEvent — Creates a mock account closure event for the specified platform
        // POST /gdpr/admin/namespaces/{namespace}/platforms/{platform}/closure/mock
        public async Task MockClosureEventAsync(
            AdminPlatformClosureMockClosureEventRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/gdpr/admin/namespaces/{namespace}/platforms/{platform}/closure/mock")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("platform", req.Platform)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves platform account closure service configurations for the namespace</summary>
        /// <remarks>
        /// <para>Get registered platform account closure services configuration.</para>
        /// <para>Scope: account</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:GDPR:CONFIGURATION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetServices — Retrieves platform account closure service configurations for the namespace
        // GET /gdpr/admin/namespaces/{namespace}/services/platforms/closure/config
        public async Task<GdprModels.DtoServicesConfigurationResponse> GetServicesAsync(
            AdminPlatformClosureGetServicesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/gdpr/admin/namespaces/{namespace}/services/platforms/closure/config")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GdprModels.DtoServicesConfigurationResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates platform account closure service configurations for the namespace</summary>
        /// <remarks>
        /// <para>Update registered platform account closure services configuration.</para>
        /// <para>Scope: account</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:GDPR:CONFIGURATION [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateServices — Updates platform account closure service configurations for the namespace
        // PUT /gdpr/admin/namespaces/{namespace}/services/platforms/closure/config
        public async Task<GdprModels.DtoServiceConfigurationUpdateRequest> UpdateServicesAsync(
            AdminPlatformClosureUpdateServicesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/gdpr/admin/namespaces/{namespace}/services/platforms/closure/config")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GdprModels.DtoServiceConfigurationUpdateRequest>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Resets platform account closure service configurations to defaults</summary>
        /// <remarks>
        /// <para>**[TEST FACILITY ONLY]**</para>
        /// <para>Reset registered platform account closure services configuration to use the default configuration.</para>
        /// <para>Scope: account</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:GDPR:CONFIGURATION [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ResetServices — Resets platform account closure service configurations to defaults
        // DELETE /gdpr/admin/namespaces/{namespace}/services/platforms/closure/config
        public async Task ResetServicesAsync(
            AdminPlatformClosureResetServicesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/gdpr/admin/namespaces/{namespace}/services/platforms/closure/config")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves platform account closure histories across users in the namespace</summary>
        /// <remarks>
        /// <para>Lists platform account closure histories across users in the namespace. Supported platforms: psn, steamnetwork, xbox. Supports offset-based pagination using the `limit` and `offset` parameters.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>platform: 3rd party platform</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GetHistory — Retrieves platform account closure histories across users in the namespace
        // GET /gdpr/admin/namespaces/{namespace}/users/platforms/closure/histories
        public async Task<GdprModels.DtoUserPlatformAccountClosureHistoriesResponse> GetHistoryAsync(
            AdminPlatformClosureGetHistoryRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/gdpr/admin/namespaces/{namespace}/users/platforms/closure/histories")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("platform", req.Platform)
                .WithQueryParamOptional("userId", req.UserId)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<GdprModels.DtoUserPlatformAccountClosureHistoriesResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}