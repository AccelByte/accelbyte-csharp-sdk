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
using LobbyModels = AccelByte.SDK.Services.Lobby.Models;

namespace AccelByte.SDK.Services.Lobby
{




    // BlocksSyncRequest — Syncs the current user's blocked list with linked native first-party platform accounts
    // PATCH /lobby/sync/namespaces/{namespace}/me/block
    public class BlocksSyncRequest
    {
        // Required
        public List<LobbyModels.ModelNativeUserBlockRequest> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public BlocksSyncRequest(List<LobbyModels.ModelNativeUserBlockRequest> body)
        {
            Body = body;
        }
    }


    // BlocksResource — public-scoped blocks operations.
    public class BlocksResource
    {
        private readonly IAccelByteInstance _sdk;

        public BlocksResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Syncs the current user's blocked list with linked native first-party platform accounts</summary>
        /// <remarks>
        /// <para>Sync blocked user using server to server call to native first party server.</para>
        /// <para>				Supported platforms:</para>
        /// <para>				ps5, ps4 and pspc : the default environment would be sp-int, can be override using psnEnv. </para>
        /// <para>				psnEnv consist of sp-int (default), prod-qa, np</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Sync — Syncs the current user's blocked list with linked native first-party platform accounts
        // PATCH /lobby/sync/namespaces/{namespace}/me/block
        public async Task<List<LobbyModels.ModelNativeUserBlockResponse>> SyncAsync(
            BlocksSyncRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/lobby/sync/namespaces/{namespace}/me/block")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<List<LobbyModels.ModelNativeUserBlockResponse>>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

}