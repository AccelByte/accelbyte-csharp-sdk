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




    // ServiceMessagesListRequest — Retrieves service messages
    // GET /csm/v1/messages
    public class ServiceMessagesListRequest
    {
        // Optional
        public string Namespace { get; set; }

        public ServiceMessagesListRequest()
        {
        }
    }


    // ServiceMessagesResource — public-scoped service-messages operations.
    public class ServiceMessagesResource
    {
        private readonly IAccelByteInstance _sdk;

        public ServiceMessagesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves service messages</summary>
        /// <remarks>
        /// <para>Get the list of messages.</para>
        /// </remarks>
        // List — Retrieves service messages
        // GET /csm/v1/messages
        public async Task<List<CsmModels.LogAppMessageDeclaration>> ListAsync(
            ServiceMessagesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/csm/v1/messages")
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<CsmModels.LogAppMessageDeclaration>>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

}