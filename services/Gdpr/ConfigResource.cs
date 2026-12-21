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





    // AdminConfigGetAdminEmailRequest — Retrieves admin email address configurations for the namespace
    // GET /gdpr/admin/namespaces/{namespace}/emails/configurations
    public class AdminConfigGetAdminEmailRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminConfigGetAdminEmailRequest()
        {
        }
    }

    // AdminConfigUpdateAdminEmailRequest — Updates admin email addresses in the personal data notification list
    // PUT /gdpr/admin/namespaces/{namespace}/emails/configurations
    public class AdminConfigUpdateAdminEmailRequest
    {
        // Required
        public List<string> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminConfigUpdateAdminEmailRequest(List<string> body)
        {
            Body = body;
        }
    }

    // AdminConfigAddAdminEmailRequest — Adds admin email addresses to the personal data notification list
    // POST /gdpr/admin/namespaces/{namespace}/emails/configurations
    public class AdminConfigAddAdminEmailRequest
    {
        // Required
        public List<string> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminConfigAddAdminEmailRequest(List<string> body)
        {
            Body = body;
        }
    }

    // AdminConfigRemoveAdminEmailRequest — Deletes admin email addresses from the personal data notification list
    // DELETE /gdpr/admin/namespaces/{namespace}/emails/configurations
    public class AdminConfigRemoveAdminEmailRequest
    {
        // Required
        public List<string> Emails { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminConfigRemoveAdminEmailRequest(List<string> emails)
        {
            Emails = emails;
        }
    }

    // AdminConfigListServicesRequest — Retrieves registered service configurations for the namespace
    // GET /gdpr/admin/namespaces/{namespace}/services/configurations
    public class AdminConfigListServicesRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminConfigListServicesRequest()
        {
        }
    }

    // AdminConfigUpdateServicesRequest — Updates registered service configurations for the namespace
    // PUT /gdpr/admin/namespaces/{namespace}/services/configurations
    public class AdminConfigUpdateServicesRequest
    {
        // Required
        public GdprModels.DtoServiceConfigurationUpdateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminConfigUpdateServicesRequest(GdprModels.DtoServiceConfigurationUpdateRequest body)
        {
            Body = body;
        }
    }

    // AdminConfigResetServicesRequest — Resets registered service configurations to defaults
    // DELETE /gdpr/admin/namespaces/{namespace}/services/configurations/reset
    public class AdminConfigResetServicesRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminConfigResetServicesRequest()
        {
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

        /// <summary>Retrieves admin email address configurations for the namespace</summary>
        /// <remarks>
        /// <para>Get list of admin email address configuration. </para>
        /// <para>Scope: account</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:EMAIL:CONFIGURATION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetAdminEmail — Retrieves admin email address configurations for the namespace
        // GET /gdpr/admin/namespaces/{namespace}/emails/configurations
        public async Task<List<string>> GetAdminEmailAsync(
            AdminConfigGetAdminEmailRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/gdpr/admin/namespaces/{namespace}/emails/configurations")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<string>>(Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates admin email addresses in the personal data notification list</summary>
        /// <remarks>
        /// <para>Update admin email address for receiving personal data request notification.</para>
        /// <para>Scope: account</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:EMAIL:CONFIGURATION [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateAdminEmail — Updates admin email addresses in the personal data notification list
        // PUT /gdpr/admin/namespaces/{namespace}/emails/configurations
        public async Task UpdateAdminEmailAsync(
            AdminConfigUpdateAdminEmailRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/gdpr/admin/namespaces/{namespace}/emails/configurations")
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

        /// <summary>Adds admin email addresses to the personal data notification list</summary>
        /// <remarks>
        /// <para>Add admin email address for receiving personal data request notification. </para>
        /// <para>Scope: account</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:EMAIL:CONFIGURATION [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // AddAdminEmail — Adds admin email addresses to the personal data notification list
        // POST /gdpr/admin/namespaces/{namespace}/emails/configurations
        public async Task AddAdminEmailAsync(
            AdminConfigAddAdminEmailRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/gdpr/admin/namespaces/{namespace}/emails/configurations")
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

        /// <summary>Deletes admin email addresses from the personal data notification list</summary>
        /// <remarks>
        /// <para>Delete a list of admin email addresses to stop receiving personal data request notification. </para>
        /// <para>Scope: account</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:EMAIL:CONFIGURATION [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>emails: List of admin email to delete</description></item>
        /// </list>
        /// </remarks>
        // RemoveAdminEmail — Deletes admin email addresses from the personal data notification list
        // DELETE /gdpr/admin/namespaces/{namespace}/emails/configurations
        public async Task RemoveAdminEmailAsync(
            AdminConfigRemoveAdminEmailRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/gdpr/admin/namespaces/{namespace}/emails/configurations")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("emails", req.Emails.ToString())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves registered service configurations for the namespace</summary>
        /// <remarks>
        /// <para>Get Registered Services Configuration.</para>
        /// <para>Scope: account</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:GDPR:CONFIGURATION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ListServices — Retrieves registered service configurations for the namespace
        // GET /gdpr/admin/namespaces/{namespace}/services/configurations
        public async Task<GdprModels.DtoServicesConfigurationResponse> ListServicesAsync(
            AdminConfigListServicesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/gdpr/admin/namespaces/{namespace}/services/configurations")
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

        /// <summary>Updates registered service configurations for the namespace</summary>
        /// <remarks>
        /// <para>Update Registered Services Configuration.</para>
        /// <para>Scope: account</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:GDPR:CONFIGURATION [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateServices — Updates registered service configurations for the namespace
        // PUT /gdpr/admin/namespaces/{namespace}/services/configurations
        public async Task<GdprModels.DtoServiceConfigurationUpdateRequest> UpdateServicesAsync(
            AdminConfigUpdateServicesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/gdpr/admin/namespaces/{namespace}/services/configurations")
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

        /// <summary>Resets registered service configurations to defaults</summary>
        /// <remarks>
        /// <para>**[TEST FACILITY ONLY]**</para>
        /// <para>Reset Registered Services Configuration to use the default configuration.</para>
        /// <para>Scope: account</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:GDPR:CONFIGURATION [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ResetServices — Resets registered service configurations to defaults
        // DELETE /gdpr/admin/namespaces/{namespace}/services/configurations/reset
        public async Task ResetServicesAsync(
            AdminConfigResetServicesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/gdpr/admin/namespaces/{namespace}/services/configurations/reset")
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