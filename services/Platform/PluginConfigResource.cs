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





    // AdminPluginConfigGetLootBoxRequest — Retrieves the lootbox plugin configuration
    // GET /platform/admin/namespaces/{namespace}/catalog/plugins/lootbox
    public class AdminPluginConfigGetLootBoxRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminPluginConfigGetLootBoxRequest()
        {
        }
    }

    // AdminPluginConfigUpdateLootBoxRequest — Updates the lootbox plugin configuration
    // PUT /platform/admin/namespaces/{namespace}/catalog/plugins/lootbox
    public class AdminPluginConfigUpdateLootBoxRequest
    {
        // Required
        public PlatformModels.LootBoxPluginConfigUpdate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPluginConfigUpdateLootBoxRequest(PlatformModels.LootBoxPluginConfigUpdate body)
        {
            Body = body;
        }
    }

    // AdminPluginConfigDeleteLootBoxRequest — Deletes the lootbox plugin configuration
    // DELETE /platform/admin/namespaces/{namespace}/catalog/plugins/lootbox
    public class AdminPluginConfigDeleteLootBoxRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminPluginConfigDeleteLootBoxRequest()
        {
        }
    }

    // AdminPluginConfigUploadLootBoxCertificateRequest — Uploads the lootbox plugin TLS certificate
    // PUT /platform/admin/namespaces/{namespace}/catalog/plugins/lootbox/customConfig/cert
    public class AdminPluginConfigUploadLootBoxCertificateRequest
    {
        // Optional
        public string Namespace { get; set; }
        public System.IO.Stream File { get; set; }

        public AdminPluginConfigUploadLootBoxCertificateRequest()
        {
        }
    }

    // AdminPluginConfigGetLootBoxGrpcRequest — Retrieves lootbox plugin gRPC server information
    // GET /platform/admin/namespaces/{namespace}/catalog/plugins/lootbox/grpcInfo
    public class AdminPluginConfigGetLootBoxGrpcRequest
    {
        // Optional
        public string Namespace { get; set; }
        public bool? Force { get; set; }

        public AdminPluginConfigGetLootBoxGrpcRequest()
        {
        }
    }

    // AdminPluginConfigGetSectionRequest — Retrieves the section plugin configuration
    // GET /platform/admin/namespaces/{namespace}/catalog/plugins/section
    public class AdminPluginConfigGetSectionRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminPluginConfigGetSectionRequest()
        {
        }
    }

    // AdminPluginConfigUpdateSectionRequest — Updates the section plugin configuration
    // PUT /platform/admin/namespaces/{namespace}/catalog/plugins/section
    public class AdminPluginConfigUpdateSectionRequest
    {
        // Required
        public PlatformModels.SectionPluginConfigUpdate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPluginConfigUpdateSectionRequest(PlatformModels.SectionPluginConfigUpdate body)
        {
            Body = body;
        }
    }

    // AdminPluginConfigDeleteLootSectionRequest — Deletes the section plugin configuration
    // DELETE /platform/admin/namespaces/{namespace}/catalog/plugins/section
    public class AdminPluginConfigDeleteLootSectionRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminPluginConfigDeleteLootSectionRequest()
        {
        }
    }

    // AdminPluginConfigUploadSectionCertificateRequest — Uploads the section plugin TLS certificate
    // PUT /platform/admin/namespaces/{namespace}/catalog/plugins/section/customConfig/cert
    public class AdminPluginConfigUploadSectionCertificateRequest
    {
        // Optional
        public string Namespace { get; set; }
        public System.IO.Stream File { get; set; }

        public AdminPluginConfigUploadSectionCertificateRequest()
        {
        }
    }

    // AdminPluginConfigGetRevocationRequest — Retrieves the revocation plugin config
    // GET /platform/admin/namespaces/{namespace}/revocation/plugins/revocation
    public class AdminPluginConfigGetRevocationRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminPluginConfigGetRevocationRequest()
        {
        }
    }

    // AdminPluginConfigUpdateRevocationRequest — Updates the revocation plugin config
    // PUT /platform/admin/namespaces/{namespace}/revocation/plugins/revocation
    public class AdminPluginConfigUpdateRevocationRequest
    {
        // Required
        public PlatformModels.RevocationPluginConfigUpdate Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminPluginConfigUpdateRevocationRequest(PlatformModels.RevocationPluginConfigUpdate body)
        {
            Body = body;
        }
    }

    // AdminPluginConfigDeleteRevocationRequest — Deletes the revocation plugin config
    // DELETE /platform/admin/namespaces/{namespace}/revocation/plugins/revocation
    public class AdminPluginConfigDeleteRevocationRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminPluginConfigDeleteRevocationRequest()
        {
        }
    }

    // AdminPluginConfigUploadRevocationCertificateRequest — Upload revocation plugin custom config tls cert
    // PUT /platform/admin/namespaces/{namespace}/revocation/plugins/revocation/customConfig/cert
    public class AdminPluginConfigUploadRevocationCertificateRequest
    {
        // Optional
        public string Namespace { get; set; }
        public System.IO.Stream File { get; set; }

        public AdminPluginConfigUploadRevocationCertificateRequest()
        {
        }
    }


    // AdminPluginConfigResource — admin-scoped plugin-config operations.
    public class AdminPluginConfigResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminPluginConfigResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves the lootbox plugin configuration</summary>
        /// <remarks>
        /// <para>Get lootbox plugin config.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:PLUGIN:CATALOG[READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetLootBox — Retrieves the lootbox plugin configuration
        // GET /platform/admin/namespaces/{namespace}/catalog/plugins/lootbox
        public async Task<PlatformModels.LootBoxPluginConfigInfo> GetLootBoxAsync(
            AdminPluginConfigGetLootBoxRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/catalog/plugins/lootbox")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.LootBoxPluginConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the lootbox plugin configuration</summary>
        /// <remarks>
        /// <para>Update lootbox plugin config. Other detail info: Returns: updated service plugin config</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:PLUGIN:CATALOG [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateLootBox — Updates the lootbox plugin configuration
        // PUT /platform/admin/namespaces/{namespace}/catalog/plugins/lootbox
        public async Task<PlatformModels.LootBoxPluginConfigInfo> UpdateLootBoxAsync(
            AdminPluginConfigUpdateLootBoxRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/catalog/plugins/lootbox")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.LootBoxPluginConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes the lootbox plugin configuration</summary>
        /// <remarks>
        /// <para>Deletes the lootbox plugin configuration for the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:PLUGIN:CATALOG[DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // DeleteLootBox — Deletes the lootbox plugin configuration
        // DELETE /platform/admin/namespaces/{namespace}/catalog/plugins/lootbox
        public async Task DeleteLootBoxAsync(
            AdminPluginConfigDeleteLootBoxRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/catalog/plugins/lootbox")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Uploads the lootbox plugin TLS certificate</summary>
        /// <remarks>
        /// <para>Uploads a TLS certificate for the lootbox plugin custom configuration. Returns the updated plugin configuration.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:PLUGIN:CATALOG[UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>file: TLS certificate file (PEM format) for the lootbox plugin's custom gRPC connection.</description></item>
        /// </list>
        /// </remarks>
        // UploadLootBoxCertificate — Uploads the lootbox plugin TLS certificate
        // PUT /platform/admin/namespaces/{namespace}/catalog/plugins/lootbox/customConfig/cert
        public async Task<PlatformModels.LootBoxPluginConfigInfo> UploadLootBoxCertificateAsync(
            AdminPluginConfigUploadLootBoxCertificateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/catalog/plugins/lootbox/customConfig/cert")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithMultipartFile("file", req.File, "file")
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.LootBoxPluginConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves lootbox plugin gRPC server information</summary>
        /// <remarks>
        /// <para>Get lootbox plugin gRPC info.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:PLUGIN:CATALOG[READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>force: When true, forces a fresh connection check rather than returning cached information.</description></item>
        /// </list>
        /// </remarks>
        // GetLootBoxGrpc — Retrieves lootbox plugin gRPC server information
        // GET /platform/admin/namespaces/{namespace}/catalog/plugins/lootbox/grpcInfo
        public async Task<PlatformModels.GrpcServerInfo> GetLootBoxGrpcAsync(
            AdminPluginConfigGetLootBoxGrpcRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/catalog/plugins/lootbox/grpcInfo")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("force", req.Force?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.GrpcServerInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves the section plugin configuration</summary>
        /// <remarks>
        /// <para>Get section plugin config.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:PLUGIN:CATALOG[READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetSection — Retrieves the section plugin configuration
        // GET /platform/admin/namespaces/{namespace}/catalog/plugins/section
        public async Task<PlatformModels.SectionPluginConfigInfo> GetSectionAsync(
            AdminPluginConfigGetSectionRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/catalog/plugins/section")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.SectionPluginConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the section plugin configuration</summary>
        /// <remarks>
        /// <para>Update section config. Other detail info: Returns: updated service plugin config</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:PLUGIN:CATALOG[UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateSection — Updates the section plugin configuration
        // PUT /platform/admin/namespaces/{namespace}/catalog/plugins/section
        public async Task<PlatformModels.SectionPluginConfigInfo> UpdateSectionAsync(
            AdminPluginConfigUpdateSectionRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/catalog/plugins/section")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.SectionPluginConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes the section plugin configuration</summary>
        /// <remarks>
        /// <para>Delete section plugin config.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:PLUGIN:CATALOG[DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // DeleteLootSection — Deletes the section plugin configuration
        // DELETE /platform/admin/namespaces/{namespace}/catalog/plugins/section
        public async Task DeleteLootSectionAsync(
            AdminPluginConfigDeleteLootSectionRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/catalog/plugins/section")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Uploads the section plugin TLS certificate</summary>
        /// <remarks>
        /// <para>Uploads a TLS certificate for the section plugin custom configuration. Returns the updated plugin configuration.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:PLUGIN:CATALOG[UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>file: TLS certificate file (PEM format) for the section plugin's custom gRPC connection.</description></item>
        /// </list>
        /// </remarks>
        // UploadSectionCertificate — Uploads the section plugin TLS certificate
        // PUT /platform/admin/namespaces/{namespace}/catalog/plugins/section/customConfig/cert
        public async Task<PlatformModels.SectionPluginConfigInfo> UploadSectionCertificateAsync(
            AdminPluginConfigUploadSectionCertificateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/catalog/plugins/section/customConfig/cert")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithMultipartFile("file", req.File, "file")
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.SectionPluginConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves the revocation plugin config</summary>
        /// <remarks>
        /// <para>Get revocation plugin config.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:PLUGIN:REVOCATION[READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetRevocation — Retrieves the revocation plugin config
        // GET /platform/admin/namespaces/{namespace}/revocation/plugins/revocation
        public async Task<PlatformModels.RevocationPluginConfigInfo> GetRevocationAsync(
            AdminPluginConfigGetRevocationRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/revocation/plugins/revocation")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.RevocationPluginConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the revocation plugin config</summary>
        /// <remarks>
        /// <para>Update revocation plugin config. Other detail info: Returns: updated service plugin config</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:PLUGIN:REVOCATION[UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // UpdateRevocation — Updates the revocation plugin config
        // PUT /platform/admin/namespaces/{namespace}/revocation/plugins/revocation
        public async Task<PlatformModels.RevocationPluginConfigInfo> UpdateRevocationAsync(
            AdminPluginConfigUpdateRevocationRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/revocation/plugins/revocation")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.RevocationPluginConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes the revocation plugin config</summary>
        /// <remarks>
        /// <para>Deletes the revocation plugin configuration for the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:PLUGIN:REVOCATION[DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // DeleteRevocation — Deletes the revocation plugin config
        // DELETE /platform/admin/namespaces/{namespace}/revocation/plugins/revocation
        public async Task DeleteRevocationAsync(
            AdminPluginConfigDeleteRevocationRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/revocation/plugins/revocation")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Upload revocation plugin custom config tls cert</summary>
        /// <remarks>
        /// <para>Upload revocation plugin custom config tls cert.Other detail info: &amp;lt;ul&amp;gt;&amp;lt;li&amp;gt;&amp;lt;i&amp;gt;Returns&amp;lt;/i&amp;gt;: updated service plugin config&amp;lt;/li&amp;gt;&amp;lt;/ul&amp;gt;</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:PLUGIN:REVOCATION[UPDATE]</para>
        /// </remarks>
        // UploadRevocationCertificate — Upload revocation plugin custom config tls cert
        // PUT /platform/admin/namespaces/{namespace}/revocation/plugins/revocation/customConfig/cert
        public async Task<PlatformModels.RevocationPluginConfigInfo> UploadRevocationCertificateAsync(
            AdminPluginConfigUploadRevocationCertificateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/platform/admin/namespaces/{namespace}/revocation/plugins/revocation/customConfig/cert")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithMultipartFile("file", req.File, "file")
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<PlatformModels.RevocationPluginConfigInfo>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}