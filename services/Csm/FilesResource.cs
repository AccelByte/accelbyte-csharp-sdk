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





    // AdminFilesGetRequest — Retrieves a hosted static file
    // GET /csm/v1/admin/namespaces/{namespace}/files/{filePath}
    public class AdminFilesGetRequest
    {
        // Required
        public string FilePath { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminFilesGetRequest(string filePath)
        {
            FilePath = filePath;
        }
    }


    // AdminFilesResource — admin-scoped files operations.
    public class AdminFilesResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminFilesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves a hosted static file</summary>
        /// <remarks>
        /// <para>Serves static files used by Extend features, such as App UI files. Files are served with immutable caching headers.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:EXTEND:FILES [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>filePath: Path to file under namespace assets</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a hosted static file
        // GET /csm/v1/admin/namespaces/{namespace}/files/{filePath}
        public async Task GetAsync(
            AdminFilesGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/csm/v1/admin/namespaces/{namespace}/files/{filePath}")
                .WithPathParam("filePath", req.FilePath)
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