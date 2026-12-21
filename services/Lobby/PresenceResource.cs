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




    // PresenceListRequest — Queries presence status for a list of users
    // GET /lobby/v1/public/presence/namespaces/{namespace}/users/presence
    public class PresenceListRequest
    {
        // Required
        public string UserIds { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? CountOnly { get; set; }

        public PresenceListRequest(string userIds)
        {
            UserIds = userIds;
        }
    }

    // PresenceBulkGetRequest — Queries presence status for a list of users
    // POST /lobby/v1/public/presence/namespaces/{namespace}/users/presence
    public class PresenceBulkGetRequest
    {
        // Required
        public LobbyModels.ModelRequestUserPresence Body { get; }

        // Optional
        public string Namespace { get; set; }
        public bool? CountOnly { get; set; }

        public PresenceBulkGetRequest(LobbyModels.ModelRequestUserPresence body)
        {
            Body = body;
        }
    }


    // PresenceResource — public-scoped presence operations.
    public class PresenceResource
    {
        private readonly IAccelByteInstance _sdk;

        public PresenceResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Queries presence status for a list of users</summary>
        /// <remarks>
        /// <para>Query users presence with given namespace and userIds.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>countOnly: Return only number of players for each availability status</description></item>
        /// <item><description>userIds: Comma separated value of userIds</description></item>
        /// </list>
        /// </remarks>
        // List — Queries presence status for a list of users
        // GET /lobby/v1/public/presence/namespaces/{namespace}/users/presence
        public async Task<LobbyModels.HandlersGetUsersPresenceResponse> ListAsync(
            PresenceListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/lobby/v1/public/presence/namespaces/{namespace}/users/presence")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParam("userIds", req.UserIds)
                .WithQueryParamOptional("countOnly", req.CountOnly?.ToString().ToLower())
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LobbyModels.HandlersGetUsersPresenceResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Queries presence status for a list of users</summary>
        /// <remarks>
        /// <para>Query users presence with given namespace and userIds.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>countOnly: Return only number of players for each availability status</description></item>
        /// </list>
        /// </remarks>
        // BulkGet — Queries presence status for a list of users
        // POST /lobby/v1/public/presence/namespaces/{namespace}/users/presence
        public async Task<LobbyModels.HandlersGetUsersPresenceResponse> BulkGetAsync(
            PresenceBulkGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/lobby/v1/public/presence/namespaces/{namespace}/users/presence")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("countOnly", req.CountOnly?.ToString().ToLower())
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<LobbyModels.HandlersGetUsersPresenceResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

}