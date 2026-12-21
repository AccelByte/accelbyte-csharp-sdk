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
using ChatModels = AccelByte.SDK.Services.Chat.Models;

namespace AccelByte.SDK.Services.Chat
{




    // ServiceMessagesGetRequest — Retrieves service-level messages
    // GET /chat/v1/messages
    public class ServiceMessagesGetRequest
    {
        // Optional
        public string Namespace { get; set; }

        public ServiceMessagesGetRequest()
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

        /// <summary>Retrieves service-level messages</summary>
        /// <remarks>
        /// <para>Get the list of messages.</para>
        /// </remarks>
        // Get — Retrieves service-level messages
        // GET /chat/v1/messages
        public async Task<List<ChatModels.LogAppMessageDeclaration>> GetAsync(
            ServiceMessagesGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/chat/v1/messages")
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<ChatModels.LogAppMessageDeclaration>>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

}