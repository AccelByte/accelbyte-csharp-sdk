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
using SessionModels = AccelByte.SDK.Services.Session.Models;

namespace AccelByte.SDK.Services.Session
{




    // StorageGetPartyRequest — Retrieves the party session storage data
    // GET /session/v1/public/namespaces/{namespace}/parties/{partyId}/storage
    public class StorageGetPartyRequest
    {
        // Required
        public string PartyId { get; }

        // Optional
        public string Namespace { get; set; }

        public StorageGetPartyRequest(string partyId)
        {
            PartyId = partyId;
        }
    }

    // StorageUpsertPartyRequest — Updates or inserts party session storage data for the specified user
    // PATCH /session/v1/public/namespaces/{namespace}/parties/{partyId}/storage/users/{userId}
    public class StorageUpsertPartyRequest
    {
        // Required
        public string PartyId { get; }
        public string UserId { get; }
        public Dictionary<string, object> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public StorageUpsertPartyRequest(string partyId, string userId, Dictionary<string, object> body)
        {
            PartyId = partyId;
            UserId = userId;
            Body = body;
        }
    }

    // StorageUpsertPartyReservedRequest — Updates or inserts reserved party session storage data for the specified user
    // PATCH /session/v1/public/namespaces/{namespace}/parties/{partyId}/storage/users/{userId}/reserved
    public class StorageUpsertPartyReservedRequest
    {
        // Required
        public string PartyId { get; }
        public string UserId { get; }
        public Dictionary<string, object> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public StorageUpsertPartyReservedRequest(string partyId, string userId, Dictionary<string, object> body)
        {
            PartyId = partyId;
            UserId = userId;
            Body = body;
        }
    }

    // StorageUpsertLeaderV1Request — Updates or inserts session storage data for the session leader
    // PATCH /session/v1/public/namespaces/{namespace}/sessions/{sessionId}/storage/leader
    public class StorageUpsertLeaderV1Request
    {
        // Required
        public string SessionId { get; }
        public Dictionary<string, object> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public StorageUpsertLeaderV1Request(string sessionId, Dictionary<string, object> body)
        {
            SessionId = sessionId;
            Body = body;
        }
    }

    // StorageUpsertRequest — Updates or inserts session storage data for the specified user
    // PATCH /session/v1/public/namespaces/{namespace}/sessions/{sessionId}/storage/users/{userId}
    public class StorageUpsertRequest
    {
        // Required
        public string SessionId { get; }
        public string UserId { get; }
        public Dictionary<string, object> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public StorageUpsertRequest(string sessionId, string userId, Dictionary<string, object> body)
        {
            SessionId = sessionId;
            UserId = userId;
            Body = body;
        }
    }

    // StorageUpdateLeaderRequest — Replace entire Session Storage Leader.
    // PUT /session/v2/public/namespaces/{namespace}/sessions/{sessionId}/storage/leader
    public class StorageUpdateLeaderRequest
    {
        // Required
        public string SessionId { get; }
        public Dictionary<string, object> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public StorageUpdateLeaderRequest(string sessionId, Dictionary<string, object> body)
        {
            SessionId = sessionId;
            Body = body;
        }
    }

    // StorageUpsertLeaderRequest — Update partial Session Storage Leader.
    // PATCH /session/v2/public/namespaces/{namespace}/sessions/{sessionId}/storage/leader
    public class StorageUpsertLeaderRequest
    {
        // Required
        public string SessionId { get; }
        public Dictionary<string, object> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public StorageUpsertLeaderRequest(string sessionId, Dictionary<string, object> body)
        {
            SessionId = sessionId;
            Body = body;
        }
    }

    // StorageUpdateUserRequest — Replace entire Session Storage User.
    // PUT /session/v2/public/namespaces/{namespace}/sessions/{sessionId}/storage/users/{userId}
    public class StorageUpdateUserRequest
    {
        // Required
        public string SessionId { get; }
        public string UserId { get; }
        public Dictionary<string, object> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public StorageUpdateUserRequest(string sessionId, string userId, Dictionary<string, object> body)
        {
            SessionId = sessionId;
            UserId = userId;
            Body = body;
        }
    }

    // StorageUpsertUserRequest — Update partial Session Storage User.
    // PATCH /session/v2/public/namespaces/{namespace}/sessions/{sessionId}/storage/users/{userId}
    public class StorageUpsertUserRequest
    {
        // Required
        public string SessionId { get; }
        public string UserId { get; }
        public Dictionary<string, object> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public StorageUpsertUserRequest(string sessionId, string userId, Dictionary<string, object> body)
        {
            SessionId = sessionId;
            UserId = userId;
            Body = body;
        }
    }


    // StorageResource — public-scoped storage operations.
    public class StorageResource
    {
        private readonly IAccelByteInstance _sdk;

        public StorageResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves the party session storage data</summary>
        /// <remarks>
        /// <para>Read Party Session Storage by partyID (with reserved and member).</para>
        /// <para>Contains "reserved" when Update Insert Party Session Reserved Storage User.</para>
        /// <para>Contains "member" when Update Insert Party Session Storage User.</para>
        /// <para>Party Storage example:</para>
        /// <para>```</para>
        /// <para>{</para>
        /// <para>"reserved": {</para>
        /// <para>"userID1": {"key": "value"},</para>
        /// <para>"userID2": {"key": "value"},</para>
        /// <para>...</para>
        /// <para>},</para>
        /// <para>"member": {</para>
        /// <para>"userID1": {"key": "value"},</para>
        /// <para>"userID2": {"key": "value"},</para>
        /// <para>...</para>
        /// <para>}</para>
        /// <para>}</para>
        /// <para>```</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:STORAGE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>partyId: Unique identifier of the party, in UUID format.</description></item>
        /// </list>
        /// </remarks>
        // GetParty — Retrieves the party session storage data
        // GET /session/v1/public/namespaces/{namespace}/parties/{partyId}/storage
        public async Task<Dictionary<string, object>> GetPartyAsync(
            StorageGetPartyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/parties/{partyId}/storage")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("partyId", req.PartyId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<Dictionary<string, object>>(Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates or inserts party session storage data for the specified user</summary>
        /// <remarks>
        /// <para>Update Insert Party Session Storage User. User can only update or insert their own party storage (non-immutable).</para>
        /// <para>can store generic json</para>
        /// <para>example json can store :</para>
        /// <para>```</para>
        /// <para>{</para>
        /// <para>"key": "value",</para>
        /// <para>"number": 123,</para>
        /// <para>}</para>
        /// <para>```</para>
        /// <para>The service stores the data in the "member" storage field</para>
        /// <para>example stored data :</para>
        /// <para>```</para>
        /// <para>{</para>
        /// <para>"member": {</para>
        /// <para>"userID1": {"key": "value"},</para>
        /// <para>"userID2": {"key": "value"},</para>
        /// <para>...</para>
        /// <para>}</para>
        /// <para>}</para>
        /// <para>```</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:STORAGE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>partyId: Unique identifier of the party, in UUID format.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // UpsertParty — Updates or inserts party session storage data for the specified user
        // PATCH /session/v1/public/namespaces/{namespace}/parties/{partyId}/storage/users/{userId}
        public async Task<Dictionary<string, object>> UpsertPartyAsync(
            StorageUpsertPartyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/parties/{partyId}/storage/users/{userId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("partyId", req.PartyId)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<Dictionary<string, object>>(Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates or inserts reserved party session storage data for the specified user</summary>
        /// <remarks>
        /// <para>**For Internal Use Only**</para>
        /// <para>Update Insert Party Session Reserved Storage User. User can only update or insert their own reserve storage (non-immutable).</para>
        /// <para>can store generic json</para>
        /// <para>example json can store :</para>
        /// <para>```</para>
        /// <para>{</para>
        /// <para>"key": "value",</para>
        /// <para>"number": 123,</para>
        /// <para>}</para>
        /// <para>```</para>
        /// <para>The service stores the data in the "reserved" storage field</para>
        /// <para>example stored data :</para>
        /// <para>```</para>
        /// <para>{</para>
        /// <para>"reserved": {</para>
        /// <para>"userID1": {"key": "value"},</para>
        /// <para>"userID2": {"key": "value"},</para>
        /// <para>...</para>
        /// <para>}</para>
        /// <para>}</para>
        /// <para>```</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:STORAGE [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>partyId: Unique identifier of the party, in UUID format.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // UpsertPartyReserved — Updates or inserts reserved party session storage data for the specified user
        // PATCH /session/v1/public/namespaces/{namespace}/parties/{partyId}/storage/users/{userId}/reserved
        public async Task<Dictionary<string, object>> UpsertPartyReservedAsync(
            StorageUpsertPartyReservedRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/parties/{partyId}/storage/users/{userId}/reserved")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("partyId", req.PartyId)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<Dictionary<string, object>>(Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates or inserts session storage data for the session leader</summary>
        /// <remarks>
        /// <para>Update Insert Session Storage Leader. only Leader can update or insert user session storage data Leader.</para>
        /// <para>can store generic json</para>
        /// <para>example json can store :</para>
        /// <para>{</para>
        /// <para>"leader": {</para>
        /// <para>"leader": 1</para>
        /// <para>},</para>
        /// <para>"data": 123</para>
        /// <para>}</para>
        /// <para>game Admin can update or insert session storage</para>
        /// <para>Session Storage feature only available for Gamesession</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:STORAGE [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>sessionId: Unique identifier of the game session, in UUID format.</description></item>
        /// </list>
        /// </remarks>
        [System.Obsolete("Deprecated: use UpsertLeaderAsync() instead. This is API v1, an older version kept for compatibility.")]
        // UpsertLeaderV1 — Updates or inserts session storage data for the session leader
        // PATCH /session/v1/public/namespaces/{namespace}/sessions/{sessionId}/storage/leader
        public async Task<Dictionary<string, object>> UpsertLeaderV1Async(
            StorageUpsertLeaderV1Request req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/sessions/{sessionId}/storage/leader")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("sessionId", req.SessionId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<Dictionary<string, object>>(Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates or inserts session storage data for the specified user</summary>
        /// <remarks>
        /// <para>Update Insert Session Storage User. user can only update or insert user session storage data itself.</para>
        /// <para>can store generic json</para>
        /// <para>example json can store :</para>
        /// <para>{</para>
        /// <para>"storage": {</para>
        /// <para>"storage": 1</para>
        /// <para>},</para>
        /// <para>"data": 123</para>
        /// <para>}</para>
        /// <para>game Admin can update or insert session storage</para>
        /// <para>Session Storage feature only available for Gamesession</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:STORAGE [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>sessionId: Unique identifier of the game session, in UUID format.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Upsert — Updates or inserts session storage data for the specified user
        // PATCH /session/v1/public/namespaces/{namespace}/sessions/{sessionId}/storage/users/{userId}
        public async Task<Dictionary<string, object>> UpsertAsync(
            StorageUpsertRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/session/v1/public/namespaces/{namespace}/sessions/{sessionId}/storage/users/{userId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("sessionId", req.SessionId)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<Dictionary<string, object>>(Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Replace entire Session Storage Leader.</summary>
        /// <remarks>
        /// <para>Replace entire Session Storage Leader with the request body. No merging is performed.</para>
        /// <para>			Leader (regular token): Only the session leader can replace leader storage. Complete replacement.</para>
        /// <para>			Game Admin (client token): Can replace leader storage. Complete replacement.</para>
        /// <para>			PUT semantics: The request body completely replaces the existing storage, no partial updates.</para>
        /// <para>			Leader storage is separate from per-user storage and identified by session context, not userID.</para>
        /// <para>			Example request:</para>
        /// <para>			{</para>
        /// <para>				&amp;#34;gameState&amp;#34;: {&amp;#34;round&amp;#34;: &amp;#34;2&amp;#34;},</para>
        /// <para>				&amp;#34;difficulty&amp;#34;: &amp;#34;hard&amp;#34;</para>
        /// <para>			}</para>
        /// <para>			Session Storage feature only available for Gamesession.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:STORAGE [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Namespace</description></item>
        /// <item><description>sessionId: sessionID</description></item>
        /// </list>
        /// </remarks>
        // UpdateLeader — Replace entire Session Storage Leader.
        // PUT /session/v2/public/namespaces/{namespace}/sessions/{sessionId}/storage/leader
        public async Task<Dictionary<string, object>> UpdateLeaderAsync(
            StorageUpdateLeaderRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/session/v2/public/namespaces/{namespace}/sessions/{sessionId}/storage/leader")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("sessionId", req.SessionId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<Dictionary<string, object>>(Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Update partial Session Storage Leader.</summary>
        /// <remarks>
        /// <para>Update partial Session Storage Leader. Performs selective merge with existing leader storage data.</para>
        /// <para>			Leader (regular token): Only the session leader can update leader storage. Merges patch with existing data, nil values delete keys.</para>
        /// <para>			Game Admin (client token): Can update leader storage. Merges patch with existing data, nil values delete keys.</para>
        /// <para>			Deep merge: Nested objects are recursively merged, not replaced. Absent keys in patch are preserved in storage.</para>
        /// <para>			Leader storage is separate from per-user storage and identified by session context, not userID.</para>
        /// <para>			Example patch:</para>
        /// <para>			{</para>
        /// <para>				&amp;#34;gameState&amp;#34;: {&amp;#34;round&amp;#34;: &amp;#34;2&amp;#34;},</para>
        /// <para>				&amp;#34;difficulty&amp;#34;: null</para>
        /// <para>			}</para>
        /// <para>			Session Storage feature only available for Gamesession.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:STORAGE [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Namespace</description></item>
        /// <item><description>sessionId: sessionID</description></item>
        /// </list>
        /// </remarks>
        // UpsertLeader — Update partial Session Storage Leader.
        // PATCH /session/v2/public/namespaces/{namespace}/sessions/{sessionId}/storage/leader
        public async Task<Dictionary<string, object>> UpsertLeaderAsync(
            StorageUpsertLeaderRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/session/v2/public/namespaces/{namespace}/sessions/{sessionId}/storage/leader")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("sessionId", req.SessionId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<Dictionary<string, object>>(Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Replace entire Session Storage User.</summary>
        /// <remarks>
        /// <para>Replace entire Session Storage User with the request body. No merging is performed.</para>
        /// <para>			User (regular token): Can only replace own user session storage. Complete replacement.</para>
        /// <para>			Game Admin (client token): Can replace any user&amp;#39;s session storage. Complete replacement.</para>
        /// <para>			PUT semantics: The request body completely replaces the existing storage, no partial updates.</para>
        /// <para>			Example request:</para>
        /// <para>			{</para>
        /// <para>				&amp;#34;weapon&amp;#34;: &amp;#34;sword&amp;#34;,</para>
        /// <para>				&amp;#34;armor&amp;#34;: &amp;#34;leather&amp;#34;</para>
        /// <para>			}</para>
        /// <para>			Session Storage feature only available for Gamesession.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:STORAGE [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Namespace</description></item>
        /// <item><description>sessionId: sessionID</description></item>
        /// <item><description>userId: userID</description></item>
        /// </list>
        /// </remarks>
        // UpdateUser — Replace entire Session Storage User.
        // PUT /session/v2/public/namespaces/{namespace}/sessions/{sessionId}/storage/users/{userId}
        public async Task<Dictionary<string, object>> UpdateUserAsync(
            StorageUpdateUserRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/session/v2/public/namespaces/{namespace}/sessions/{sessionId}/storage/users/{userId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("sessionId", req.SessionId)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<Dictionary<string, object>>(Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Update partial Session Storage User.</summary>
        /// <remarks>
        /// <para>Update partial Session Storage User. Performs selective merge with existing storage data.</para>
        /// <para>			User (regular token): Can only update own user session storage. Merges patch with existing data, nil values delete keys.</para>
        /// <para>			Game Admin (client token): Can update any user&amp;#39;s session storage. Merges patch with existing data, nil values delete keys.</para>
        /// <para>			Deep merge: Nested objects are recursively merged, not replaced. Absent keys in patch are preserved in storage.</para>
        /// <para>			Example patch:</para>
        /// <para>			{</para>
        /// <para>				&amp;#34;weapon&amp;#34;: &amp;#34;sword&amp;#34;,</para>
        /// <para>				&amp;#34;level&amp;#34;: null</para>
        /// <para>			}</para>
        /// <para>			Session Storage feature only available for Gamesession.</para>
        /// <para>Required permission: NAMESPACE:{namespace}:SESSION:STORAGE [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Namespace</description></item>
        /// <item><description>sessionId: sessionID</description></item>
        /// <item><description>userId: userID</description></item>
        /// </list>
        /// </remarks>
        // UpsertUser — Update partial Session Storage User.
        // PATCH /session/v2/public/namespaces/{namespace}/sessions/{sessionId}/storage/users/{userId}
        public async Task<Dictionary<string, object>> UpsertUserAsync(
            StorageUpsertUserRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Patch(_sdk.Config.BaseURL() + "/session/v2/public/namespaces/{namespace}/sessions/{sessionId}/storage/users/{userId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("sessionId", req.SessionId)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<Dictionary<string, object>>(Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminStorageGetPartyRequest — Retrieves party session storage
    // GET /session/v1/admin/namespaces/{namespace}/parties/{partyId}/storage
    public class AdminStorageGetPartyRequest
    {
        // Required
        public string PartyId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminStorageGetPartyRequest(string partyId)
        {
            PartyId = partyId;
        }
    }

    // AdminStorageGetRequest — Retrieves session storage for a game session
    // GET /session/v1/admin/namespaces/{namespace}/sessions/{sessionId}/storage
    public class AdminStorageGetRequest
    {
        // Required
        public string SessionId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminStorageGetRequest(string sessionId)
        {
            SessionId = sessionId;
        }
    }

    // AdminStorageDeleteRequest — Deletes session storage for a game session
    // DELETE /session/v1/admin/namespaces/{namespace}/sessions/{sessionId}/storage
    public class AdminStorageDeleteRequest
    {
        // Required
        public string SessionId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminStorageDeleteRequest(string sessionId)
        {
            SessionId = sessionId;
        }
    }

    // AdminStorageGetUserRequest — Retrieves session storage for a user
    // GET /session/v1/admin/namespaces/{namespace}/sessions/{sessionId}/storage/users/{userId}
    public class AdminStorageGetUserRequest
    {
        // Required
        public string SessionId { get; }
        public string UserId { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminStorageGetUserRequest(string sessionId, string userId)
        {
            SessionId = sessionId;
            UserId = userId;
        }
    }


    // AdminStorageResource — admin-scoped storage operations.
    public class AdminStorageResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminStorageResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Retrieves party session storage</summary>
        /// <remarks>
        /// <para>Read Party Session Storage by partyID</para>
        /// <para>Party Storage example:</para>
        /// <para>```</para>
        /// <para>{</para>
        /// <para>"reserved": {</para>
        /// <para>"userID1": {"key": "value"},</para>
        /// <para>"userID2": {"key": "value"},</para>
        /// <para>...</para>
        /// <para>}</para>
        /// <para>}</para>
        /// <para>```</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:STORAGE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>partyId: Party ID of the party to retrieve storage for.</description></item>
        /// </list>
        /// </remarks>
        // GetParty — Retrieves party session storage
        // GET /session/v1/admin/namespaces/{namespace}/parties/{partyId}/storage
        public async Task<Dictionary<string, object>> GetPartyAsync(
            AdminStorageGetPartyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/session/v1/admin/namespaces/{namespace}/parties/{partyId}/storage")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("partyId", req.PartyId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<Dictionary<string, object>>(Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves session storage for a game session</summary>
        /// <remarks>
        /// <para>Read Session Storage by sessionID</para>
        /// <para>			Session Storage feature only available for Gamesession</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:STORAGE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>sessionId: Game session ID.</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves session storage for a game session
        // GET /session/v1/admin/namespaces/{namespace}/sessions/{sessionId}/storage
        public async Task<Dictionary<string, object>> GetAsync(
            AdminStorageGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/session/v1/admin/namespaces/{namespace}/sessions/{sessionId}/storage")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("sessionId", req.SessionId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<Dictionary<string, object>>(Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes session storage for a game session</summary>
        /// <remarks>
        /// <para>Delete Session Storage By sessionID</para>
        /// <para>			Session Storage feature only available for Gamesession</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:STORAGE [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>sessionId: Game session ID.</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes session storage for a game session
        // DELETE /session/v1/admin/namespaces/{namespace}/sessions/{sessionId}/storage
        public async Task DeleteAsync(
            AdminStorageDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/session/v1/admin/namespaces/{namespace}/sessions/{sessionId}/storage")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("sessionId", req.SessionId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves session storage for a user</summary>
        /// <remarks>
        /// <para>Read Session Storage by sessionID and userID</para>
        /// <para>			Session Storage feature only available for Gamesession</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:STORAGE [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>sessionId: Game session ID.</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // GetUser — Retrieves session storage for a user
        // GET /session/v1/admin/namespaces/{namespace}/sessions/{sessionId}/storage/users/{userId}
        public async Task<Dictionary<string, object>> GetUserAsync(
            AdminStorageGetUserRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/session/v1/admin/namespaces/{namespace}/sessions/{sessionId}/storage/users/{userId}")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("sessionId", req.SessionId)
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<Dictionary<string, object>>(Encoding.UTF8.GetString(resp.Body));
        }

    }
}