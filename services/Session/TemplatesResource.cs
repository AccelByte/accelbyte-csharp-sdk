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





    // AdminTemplatesCreateRequest — Creates a configuration template for parties and game sessions
    // POST /session/v1/admin/namespaces/{namespace}/configuration
    public class AdminTemplatesCreateRequest
    {
        // Required
        public SessionModels.ApimodelsCreateConfigurationTemplateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTemplatesCreateRequest(SessionModels.ApimodelsCreateConfigurationTemplateRequest body)
        {
            Body = body;
        }
    }

    // AdminTemplatesListRequest — Retrieves configuration templates in the namespace
    // GET /session/v1/admin/namespaces/{namespace}/configurations
    public class AdminTemplatesListRequest
    {
        // Optional
        public string Namespace { get; set; }
        public long? Limit { get; set; }
        public string Name { get; set; }
        public long? Offset { get; set; }
        public string Order { get; set; }
        public string OrderBy { get; set; }

        public AdminTemplatesListRequest()
        {
        }
    }

    // AdminTemplatesGetRequest — Retrieves a configuration template by name
    // GET /session/v1/admin/namespaces/{namespace}/configurations/{name}
    public class AdminTemplatesGetRequest
    {
        // Required
        public string Name { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTemplatesGetRequest(string name)
        {
            Name = name;
        }
    }

    // AdminTemplatesUpdateRequest — Updates the named configuration template
    // PUT /session/v1/admin/namespaces/{namespace}/configurations/{name}
    public class AdminTemplatesUpdateRequest
    {
        // Required
        public string Name { get; }
        public SessionModels.ApimodelsUpdateConfigurationTemplateRequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTemplatesUpdateRequest(string name, SessionModels.ApimodelsUpdateConfigurationTemplateRequest body)
        {
            Name = name;
            Body = body;
        }
    }

    // AdminTemplatesDeleteRequest — Deletes the named configuration template
    // DELETE /session/v1/admin/namespaces/{namespace}/configurations/{name}
    public class AdminTemplatesDeleteRequest
    {
        // Required
        public string Name { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminTemplatesDeleteRequest(string name)
        {
            Name = name;
        }
    }


    // AdminTemplatesResource — admin-scoped templates operations.
    public class AdminTemplatesResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminTemplatesResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Creates a configuration template for parties and game sessions</summary>
        /// <remarks>
        /// <para>Create a configuration template for use across parties and game sessions.</para>
        /// <para>Session configuration mandatory :</para>
        /// <para>- name</para>
        /// <para>- joinability. supported values:</para>
        /// <para>- OPEN: user can join or rejoin the session without an invite</para>
        /// <para>- CLOSED: once the service creates a CLOSED session or updates joinability to CLOSED, member changes are not allowed and the service cancels remaining invites.</para>
        /// <para>- INVITE_ONLY: to join the session, the user must receive an invite or have a join code. When a user is kicked, leaves, or is rejected, they must receive a new invite to rejoin.</para>
        /// <para>- FRIENDS_OF_MEMBERS: only if a user is friend with at least one of the session members, they can join via code.</para>
        /// <para>- FRIENDS_OF_LEADER: only if a user is friend with the session leader, they can join via code.</para>
        /// <para>- FRIENDS_OF_FRIENDS: only friends of the leader OR friends of friends of the leader can join via code.</para>
        /// <para>- autoJoin: when enabled, players will automatically join the initial game session creation. Game session will not send any invite and players dont need to act upon it. default: false (disabled)</para>
        /// <para>- Type (example value : P2P, DS, NONE) if type empty, type defaults to NONE</para>
        /// <para>- MinPlayers (must greater or equal 0)</para>
        /// <para>- MaxPlayers (must greater than 0)</para>
        /// <para>- InviteTimeout (must greater or equal 0) if InviteTimeout equal 0 will be use default 60 seconds as the default</para>
        /// <para>- InactiveTimeout (must greater or equal 0) if InactiveTimeout equal 0 will be use default 60 seconds as the default</para>
        /// <para>- Persistent will only applies to session with type DS (example value true or false, default: false)</para>
        /// <para>- If Persistent True the session always active even DS removing or terminate and the session requests DS again until DS Ready or Busy.</para>
        /// <para>- To Stop Session Not request again to DS or want Delete Session can Delete Session using the Delete Game Session operation</para>
        /// <para>- If Persistent False the session will be inactive if all member left and DS terminate or removing</para>
        /// <para>- nativeSessionSetting:</para>
        /// <para>- XboxSessionTemplateName: the Xbox session template name used to define session join restrictions and max member count during native session sync.</para>
        /// <para>- XboxServiceConfigID: the XBox service configuration ID.</para>
        /// <para>- PSNServiceLabel: the PSN service label.</para>
        /// <para>- SessionTitle: the session title. In PSN, this will be used to define name of the session thats displayed on PlayStation system UI.</para>
        /// <para>- ShouldSync: to define whether the service needs to do session sync with native platform(s). Default: false (disabled).</para>
        /// <para>- PSNSupportedPlatforms: the PSN supported platforms. In PSN, if ShouldSync true and PSNSupportedPlatforms is empty, then PS5 will be set as default value.</para>
        /// <para>- PSNDisableSystemUIMenu: items whose operation from the PSN system software UI is to be disabled.</para>
        /// <para>- PSNBaseUrl this is for base URL PSN if not set will be default value https://s2s.sp-int.playstation.net. In a single namespace only 1 PSN Env that can be used. Multiple session template should refers to the same PSN Env as we have in IAM Service.</para>
        /// <para>- https://s2s.sp-int.playstation.net (DEV, need IP Whitelist)</para>
        /// <para>- https://s2s.prod-qa.playstation.net (QA Environment/PSN Certification)</para>
        /// <para>- https://s2s.np.playstation.net (Production)</para>
        /// <para>- localizedSessionName : for localized name and default language</para>
        /// <para>example value:</para>
        /// <para>"localizedSessionName":{</para>
        /// <para>"defaultLanguage" : "en-US"</para>
        /// <para>"localizedText" :{</para>
        /// <para>"en-US" : "title"</para>
        /// <para>}</para>
        /// <para>}</para>
        /// <para>- if the game client wants to enable push context to PSN, game client will need to store PSN_PUSH_CONTEXT_ID on the player attributes, otherwise Session service will try to populate from the session attributes or auto generate with random UUID if empty.</para>
        /// <para>- TieTeamsSessionLifetime (optional, default: false): If it is set to true, the lifetime of any partyId session inside teams attribute will be tied to the game session. Only applies when the teams partyId is game session.</para>
        /// <para>- DisableCodeGeneration (optional, default: false): If it is set to true, code will not be generated for party session automatically.</para>
        /// <para>- DSManualSetReady (optional, default: false): The DS need to call the specific operation to flag the DS for game session is ready to accept client connection.</para>
        /// <para>- EnableSecret (optional, default: false): if configuration template is created with TypeDS and EnableSecret is True, A secret will be created</para>
        /// <para>- LeaderElectionGracePeriod this is on second (optional, default:0) this is only use for party session, if value &gt; 0 if leader disconnect will be wait until value reach and leader will be change after reach</para>
        /// <para>- ManualRejoin (optional, default: false): indicates if game client will handle manual rejoin upon websocket reconnection when enabled.</para>
        /// <para>- DisableResendInvite (optional, default: false): by default, the service will be sending invites until the user reacts to it. enabling this flag will prohibit the service to send reminder invites'.</para>
        /// <para>- appName (optional, default: empty string). Extend application name that uploaded to AccelByte extends deployment. The application is for custom/external DS management.</para>
        /// <para>- customURLGRPC (optional: default: empty string). Url for grpc server that server custom/external DS management. This value will be ignore when appName is filled. Value formatted as host:port. Example: yourdomain.com:9989</para>
        /// <para>- grpcSessionConfig (optional, default: empty object). Setting for grpc session extends. Session service will calls the grpc when any activity for the game sessions.</para>
        /// <para>- appName (required when customURL is empty) The extends app name that created and uploaded to AccelByte extends deployment.</para>
        /// <para>- customURL (required when appName is empty) The url for grpc server. Format is host:port. Example: mycustomdomain.com:9889. This will be ignore when appName is filled.</para>
        /// <para>- functionFlag (optional, default: -1) Flag to enable which function to calls when any event on the game sessions. The value is bitwise integer.</para>
        /// <para>- 0x1 is for created event. Event is sync, anything returned from the create event overrides the final game session.</para>
        /// <para>- 0x2 is for updated event. Event is async. Called when any update on the game session.</para>
        /// <para>- 0x4 is for deleted event. Event is async. Called when a game session is deleted.</para>
        /// <para>Example:</para>
        /// <para>- value 3: enable for created and updated</para>
        /// <para>- value 7: enable for created, updated, and deleted, etc</para>
        /// <para>- partyCodeGeneratorString (optional, default: 0123456789ABCDEFGHJKMNPQRSTVWXYZ)</para>
        /// <para>The code is generated by randomly selecting characters from the allowed set, with at least 6 characters long. Allowed characters:</para>
        /// <para>0123456789ABCDEFGHJKMNPQRSTVWXYZ (All digits 0–9 and uppercase letters A–Z, excluding I, L, O, and U).</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:CONFIGURATION [CREATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Create — Creates a configuration template for parties and game sessions
        // POST /session/v1/admin/namespaces/{namespace}/configuration
        public async Task<SessionModels.ApimodelsConfigurationTemplateResponse> CreateAsync(
            AdminTemplatesCreateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/session/v1/admin/namespaces/{namespace}/configuration")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsConfigurationTemplateResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves configuration templates in the namespace</summary>
        /// <remarks>
        /// <para>Returns all configuration templates in the specified namespace. Use offset and limit parameters to paginate results.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:CONFIGURATION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>limit: Number of results to return</description></item>
        /// <item><description>name: Name of the configuration template to filter results by.</description></item>
        /// <item><description>offset: Number of results to skip for pagination</description></item>
        /// <item><description>order: Order of the result. Supported: desc (default), asc</description></item>
        /// <item><description>orderBy: Order result by specific attribute. Supported: createdAt (default), updatedAt</description></item>
        /// </list>
        /// </remarks>
        // List — Retrieves configuration templates in the namespace
        // GET /session/v1/admin/namespaces/{namespace}/configurations
        public async Task<SessionModels.ApimodelsConfigurationTemplatesResponse> ListAsync(
            AdminTemplatesListRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/session/v1/admin/namespaces/{namespace}/configurations")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("limit", req.Limit?.ToString())
                .WithQueryParamOptional("name", req.Name)
                .WithQueryParamOptional("offset", req.Offset?.ToString())
                .WithQueryParamOptional("order", req.Order)
                .WithQueryParamOptional("orderBy", req.OrderBy)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsConfigurationTemplatesResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Retrieves a configuration template by name</summary>
        /// <remarks>
        /// <para>Returns the configuration template with the specified name.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:CONFIGURATION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>name: Name of the configuration template to retrieve.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Get — Retrieves a configuration template by name
        // GET /session/v1/admin/namespaces/{namespace}/configurations/{name}
        public async Task<SessionModels.ApimodelsConfigurationTemplateResponse> GetAsync(
            AdminTemplatesGetRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/session/v1/admin/namespaces/{namespace}/configurations/{name}")
                .WithPathParam("name", req.Name)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsConfigurationTemplateResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Updates the named configuration template</summary>
        /// <remarks>
        /// <para>Update the configuration template</para>
        /// <para>Session configuration mandatory :</para>
        /// <para>- name</para>
        /// <para>- joinability. supported values:</para>
        /// <para>- OPEN: user can join or rejoin the session without an invite</para>
        /// <para>- CLOSED: once the service creates a CLOSED session or updates joinability to CLOSED, member changes are not allowed and the service cancels remaining invites.</para>
        /// <para>- INVITE_ONLY: to join the session, the user must receive an invite or have a join code. When a user is kicked, leaves, or is rejected, they must receive a new invite to rejoin.</para>
        /// <para>- FRIENDS_OF_MEMBERS: only if a user is friend with at least one of the session members, they can join via code.</para>
        /// <para>- FRIENDS_OF_LEADER: only if a user is friend with the session leader, they can join via code.</para>
        /// <para>- FRIENDS_OF_FRIENDS: only friends of the leader OR friends of friends of the leader can join via code.</para>
        /// <para>- autoJoin: when enabled, players will automatically join the initial game session creation. Game session will not send any invite and players dont need to act upon it. default: false (disabled)</para>
        /// <para>- Type (example value : P2P, DS, NONE) if type empty, type defaults to NONE</para>
        /// <para>- MinPlayers (must greater or equal 0)</para>
        /// <para>- MaxPlayers (must greater than 0)</para>
        /// <para>- InviteTimeout (must greater or equal 0) if InviteTimeout equal 0 will be use default 60 seconds as the default</para>
        /// <para>- InactiveTimeout (must greater or equal 0) if InactiveTimeout equal 0 will be use default 60 seconds as the default</para>
        /// <para>- Persistent Flag only can use with type DS (example value true or false)</para>
        /// <para>- If Persistent True the session always active even DS removing or terminate and the session requests DS again until DS Ready or Busy.</para>
        /// <para>- To Stop Session Not request again to DS or want Delete Session can Delete Session using the Delete Game Session operation</para>
        /// <para>- If Persistent False the session will be inactive if all member left and DS terminate or removing</para>
        /// <para>- nativeSessionSetting:</para>
        /// <para>- XboxSessionTemplateName: the Xbox session template name used to define session join restrictions and max member count during native session sync.</para>
        /// <para>- XboxServiceConfigID: the XBox service configuration ID.</para>
        /// <para>- PSNServiceLabel: the PSN service label.</para>
        /// <para>- SessionTitle: the session title. In PSN, this will be used to define name of the session thats displayed on PlayStation system UI.</para>
        /// <para>- ShouldSync: to define whether the service needs to do session sync with native platform(s). Default: false (disabled).</para>
        /// <para>- PSNSupportedPlatforms: the PSN supported platforms. In PSN, if ShouldSync true and PSNSupportedPlatforms is empty, then PS5 will be set as default value.</para>
        /// <para>- PSNDisableSystemUIMenu: items whose operation from the PSN system software UI is to be disabled.</para>
        /// <para>- PSNBaseUrl this is for base URL PSN if not set will be default value https://s2s.sp-int.playstation.net. In a single namespace only 1 PSN Env that can be used. Multiple session template should refers to the same PSN Env as we have in IAM Service.</para>
        /// <para>- https://s2s.sp-int.playstation.net (DEV, need IP Whitelist)</para>
        /// <para>- https://s2s.prod-qa.playstation.net (QA Environment/PSN Certification)</para>
        /// <para>- https://s2s.np.playstation.net (Production)</para>
        /// <para>- localizedSessionName : for localized name and default language</para>
        /// <para>example value:</para>
        /// <para>"localizedSessionName":{</para>
        /// <para>"defaultLanguage" : "en-US"</para>
        /// <para>"localizedText" :{</para>
        /// <para>"en-US" : "title"</para>
        /// <para>}</para>
        /// <para>}</para>
        /// <para>- if the game client wants to enable push context to PSN, game client will need to store PSN_PUSH_CONTEXT_ID on the player attributes, otherwise Session service will try to populate from the session attributes or auto generate with random UUID if empty.</para>
        /// <para>- TieTeamsSessionLifetime: If it is set to true, the lifetime of any partyId session inside teams attribute will be tied to the game session. Only applies when the teams partyId is game session.</para>
        /// <para>- DisableCodeGeneration (optional, default: false): If it is set to true, code will not be generated for party session automatically.</para>
        /// <para>- DSManualSetReady (optional, default: false): The DS need to call the specific operation to flag the DS for game session is ready to accept client connection.</para>
        /// <para>- EnableSecret (optional, default: false): if configuration template is created with TypeDS and EnableSecret is True, A secret will be created.</para>
        /// <para>- ManualRejoin (optional, default: false): indicates if game client will handle manual rejoin upon websocket reconnection when enabled.</para>
        /// <para>- DisableResendInvite (optional, default: false): by default, the service will be sending invites until the user reacts to it. enabling this flag will prohibit the service to send reminder invites'.</para>
        /// <para>- appName (optional, default: empty string). Extend application name that uploaded to AccelByte extends deployment. The application is for custom/external DS management.</para>
        /// <para>- customURLGRPC (optional: default: empty string). Url for grpc server that server custom/external DS management. This value will be ignore when appName is filled. Value formatted as host:port. Example: yourdomain.com:9989</para>
        /// <para>- grpcSessionConfig (optional, default: empty object). Setting for grpc session extends. Session service will calls the grpc when any activity for the game sessions.</para>
        /// <para>- appName (required when customURL is empty) The extends app name that created and uploaded to AccelByte extends deployment.</para>
        /// <para>- customURL (required when appName is empty) The url for grpc server. Format is host:port. Example: mycustomdomain.com:9889. This will be ignore when appName is filled.</para>
        /// <para>- functionFlag (optional, default: -1) Flag to enable which function to calls when any event on the game sessions. The value is bitwise integer.</para>
        /// <para>- 0x1 is for created event. Event is sync, anything returned from the create event overrides the final game session.</para>
        /// <para>- 0x2 is for updated event. Event is async. Called when any update on the game session.</para>
        /// <para>- 0x4 is for deleted event. Event is async. Called when a game session is deleted.</para>
        /// <para>Example:</para>
        /// <para>- value 3: enable for created and updated</para>
        /// <para>- value 7: enable for created, updated, and deleted, etc</para>
        /// <para>- partyCodeGeneratorString (optional, default: 0123456789ABCDEFGHJKMNPQRSTVWXYZ)</para>
        /// <para>The code is generated by randomly selecting characters from the allowed set, with at least 6 characters long. Allowed characters:</para>
        /// <para>0123456789ABCDEFGHJKMNPQRSTVWXYZ (All digits 0–9 and uppercase letters A–Z, excluding I, L, O, and U).</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:CONFIGURATION [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>name: Name of the configuration template to update.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Update — Updates the named configuration template
        // PUT /session/v1/admin/namespaces/{namespace}/configurations/{name}
        public async Task<SessionModels.ApimodelsConfigurationTemplateResponse> UpdateAsync(
            AdminTemplatesUpdateRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/session/v1/admin/namespaces/{namespace}/configurations/{name}")
                .WithPathParam("name", req.Name)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<SessionModels.ApimodelsConfigurationTemplateResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Deletes the named configuration template</summary>
        /// <remarks>
        /// <para>Permanently removes the named configuration template from the namespace.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:SESSION:CONFIGURATION [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>name: Name of the configuration template to delete.</description></item>
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // Delete — Deletes the named configuration template
        // DELETE /session/v1/admin/namespaces/{namespace}/configurations/{name}
        public async Task DeleteAsync(
            AdminTemplatesDeleteRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/session/v1/admin/namespaces/{namespace}/configurations/{name}")
                .WithPathParam("name", req.Name)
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