// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// PURPOSE: Bridge between generated IAM OAuth2 services and ICredentialManager.
//
// Generated services own the HTTP contract. This class owns credential lifecycle:
// JWT validation, token storage, SetRefreshFn, and login queue orchestration.
//
// Queue-capable endpoints (GrantToken v4, GrantByPlatform v4) are the canonical generated ops;
// they return a result holding either the token (200) or the login-queue ticket (202).
// Queue poll and cancel use the generated Loginqueue QueueService, which
// authenticates with the queue ticket (ticketAuth). All other endpoints delegate to the
// generated Oauth2Service.
using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using AccelByte.SDK;
using AccelByte.SDK.Auth;
using Iam = AccelByte.SDK.Services.Iam;
using IamModels = AccelByte.SDK.Services.Iam.Models;
using LoginQueue = AccelByte.SDK.Services.LoginQueue;
using LoginQueueModels = AccelByte.SDK.Services.LoginQueue.Models;

namespace AccelByte.SDK.Services.IAM
{
    /// <summary>Internal request for the password grant.</summary>
    internal class TokenGrantRequest
    {
        /// <summary>OAuth2 grant type sent to IAM.</summary>
        public string GrantType  { get; set; }
        /// <summary>Account user name (the email for <c>LoginWithEmailAsync</c>).</summary>
        public string Username   { get; set; }
        /// <summary>Account password.</summary>
        public string Password   { get; set; }
        /// <summary>Namespace of the request.</summary>
        public string Namespace  { get; set; }
    }

    /// <summary>Internal request for the platform grant (also used for device login).</summary>
    internal class PlatformTokenGrantRequest
    {
        /// <summary>Platform id, for example <c>device</c> for device login.</summary>
        public string PlatformId    { get; set; }
        /// <summary>Token issued by the platform.</summary>
        public string PlatformToken { get; set; }
        /// <summary>Device id, used for device login.</summary>
        public string DeviceId      { get; set; }
        /// <summary>Namespace of the request.</summary>
        public string Namespace     { get; set; }
    }

    /// <summary>Input for <see cref="OAuth2Service.GenerateTokenForHeadlessAccountAsync"/>.</summary>
    public class HeadlessTokenGrantRequest
    {
        /// <summary>Linking token of the headless account.</summary>
        public string LinkingToken  { get; set; }
        /// <summary>Namespace; when null the instance's configured namespace is used.</summary>
        public string Namespace     { get; set; }
    }

    /// <summary>Input for <see cref="OAuth2Service.VerifyMfaCodeAsync"/>.</summary>
    public class Verify2FARequest
    {
        /// <summary>Verification code.</summary>
        public string Code           { get; set; }
        /// <summary>Second factor used to produce the code.</summary>
        public string Factor         { get; set; }
        /// <summary>MFA token returned by the login that required the second factor.</summary>
        public string MfaToken       { get; set; }
        /// <summary>Whether IAM should remember this device for MFA.</summary>
        public bool   RememberDevice { get; set; }
        /// <summary>Namespace; when null the instance's configured namespace is used.</summary>
        public string Namespace      { get; set; }
    }

    /// <summary>Input for <see cref="OAuth2Service.AuthenticateWithLinkAsync"/>.</summary>
    public class AuthenticateWithLinkRequest
    {
        /// <summary>Linking token of the account being linked.</summary>
        public string LinkingToken   { get; set; }
        /// <summary>User name of the account to link to.</summary>
        public string Username       { get; set; }
        /// <summary>Password of the account to link to.</summary>
        public string Password       { get; set; }
        /// <summary>Namespace; when null the instance's configured namespace is used.</summary>
        public string Namespace      { get; set; }
    }

    /// <summary>Input for <see cref="OAuth2Service.LoginSimultaneousAsync"/>.</summary>
    public class SimultaneousLoginRequest
    {
        /// <summary>Id of the native platform.</summary>
        public string NativePlatform        { get; set; }
        /// <summary>Ticket issued by the native platform.</summary>
        public string NativePlatformTicket  { get; set; }
        /// <summary>Id of the second (simultaneous) platform.</summary>
        public string SimultaneousPlatform  { get; set; }
        /// <summary>Ticket issued by the second platform.</summary>
        public string SimultaneousTicket    { get; set; }
        /// <summary>Namespace; when null the instance's configured namespace is used.</summary>
        public string Namespace             { get; set; }
    }

    /// <summary>Input for <see cref="OAuth2Service.ExchangeTokenAsync"/>.</summary>
    public class TokenExchangeRequest
    {
        /// <summary>Exchange code.</summary>
        public string Code      { get; set; }
        /// <summary>Namespace; when null the instance's configured namespace is used.</summary>
        public string Namespace { get; set; }
    }

    /// <summary>Login-queue state passed to the <c>onQueueUpdate</c> callback of the login methods.</summary>
    public class LoginQueueTicket
    {
        /// <summary>Id of the queue ticket.</summary>
        public string TicketId                      { get; set; }
        /// <summary>Position in the queue; the login claims its token once this reaches 0.</summary>
        public int    Position                      { get; set; }
        /// <summary>Seconds the queue asks the client to wait between polls.</summary>
        public int    PlayerPollingTimeInSeconds    { get; set; }
        /// <summary>Estimated wait in seconds, as reported by the queue.</summary>
        public int    EstimatedWaitingTimeInSeconds { get; set; }
        /// <summary>Always null in tickets built by this wrapper.</summary>
        public string Namespace                     { get; set; }
        /// <summary>Reconnect expiry reported by the queue (<c>ReconnectExpiredAt</c> field of the queue response; unit not stated in the wrapper code).</summary>
        public long   ReconnectExpiredAt            { get; set; }
    }

    /// <summary>
    /// Handles token grants. The only wrapper that writes to <c>ICredentialManager</c>.
    /// </summary>
    /// <remarks>
    /// JWT validation flow (all login methods):
    /// <list type="number">
    /// <item><description>POST to IAM returns a token (200) or a login-queue ticket (202).</description></item>
    /// <item><description>On 202, the ticket is polled until its position is 0, then the token is claimed.</description></item>
    /// <item><description>The JWT's key id is read, the signing key is fetched from the JWKS cache, and the token is validated (RS256).</description></item>
    /// <item><description>The token is stored only if valid, and a refresh function is registered for auto-refresh.</description></item>
    /// </list>
    /// Token refresh bypasses JWT validation: IAM is trusted directly.
    /// <para>
    /// Every login method takes <c>force</c>: true skips the held-token shortcut and never joins an in-flight login
    /// (it runs after it). Without <c>force</c>, a login whose identity (grant type, client id/secret and credential
    /// parameters) matches a held token that is still valid for at least 30 more seconds returns without calling the server,
    /// and a login that matches one already in flight shares its result or error. A login with a different identity waits
    /// for the one in flight, then runs. These rules are shared by every <see cref="OAuth2Service"/> of one
    /// <see cref="AccelByteInstance"/>. A <see cref="LogoutAsync"/> during a login ends it with an
    /// <see cref="AccelByteServiceException"/> of kind <see cref="ErrorKind.Cancelled"/> and nothing is stored.
    /// </para>
    /// <para>
    /// Every login returns the token it stored (access, refresh, expiry, user id, bans). If the login finishes
    /// without a held token, it throws an <see cref="AccelByteServiceException"/> of kind <see cref="ErrorKind.AuthError"/>.
    /// Each stored token also moves the instance's namespace to the token's namespace.
    /// </para>
    /// <para>
    /// When IAM answers with a login-queue ticket, the login keeps polling until it is through the queue and calls
    /// <c>onQueueUpdate</c> with the ticket at the start and after each poll. If <c>ct</c> is cancelled while waiting,
    /// the queue ticket is cancelled (best effort) and <see cref="OperationCanceledException"/> is thrown.
    /// </para>
    /// </remarks>
    public class OAuth2Service
    {
        private readonly AccelByteInstance sdk;
        private readonly JwksCache         jwksCache;
        private readonly JwtValidator      jwtValidator;

        /// <summary>Creates the service over <paramref name="sdk"/>. Usually obtained through <c>sdk.IAM().OAuth2()</c> instead.</summary>
        /// <param name="sdk">The SDK instance whose credential manager receives the tokens.</param>
        public OAuth2Service(AccelByteInstance sdk)
        {
            this.sdk          = sdk;
            this.jwksCache    = new JwksCache(sdk.HttpClient, sdk.Config, sdk.Debugger);
            this.jwtValidator = new JwtValidator();
            // Every stored token (login of any grant, background or forced refresh) moves the Namespace header to the token's namespace.
            // Fixed id: re-registering from another OAuth2Service of the same instance replaces, never stacks.
            sdk.Credentials.AddTokenListener("ab-namespace-header", t => { if (!string.IsNullOrEmpty(t?.Namespace)) sdk.SetNamespace(t.Namespace); });
        }

        // ── Convenience methods ─────────────────────────────────────────────

        // The `force` and return-value contract of every login method is documented on the class.

        /// <summary>Logs in with email and password (password grant) and stores the token.</summary>
        /// <param name="email">Account email, sent as the user name.</param>
        /// <param name="password">Account password.</param>
        /// <param name="onQueueUpdate">Called with the queue state if IAM puts the login in the login queue.</param>
        /// <param name="ct">Cancels the login (and the queue wait).</param>
        /// <param name="force">True skips the held-token shortcut and never joins an in-flight login.</param>
        /// <returns>The token the login stored.</returns>
        /// <exception cref="AccelByteServiceException">The grant failed, or the received JWT failed validation (<see cref="ErrorKind.AuthError"/>).</exception>
        /// <exception cref="OperationCanceledException"><paramref name="ct"/> was cancelled.</exception>
        public Task<TokenData> LoginWithEmailAsync(
            string                   email,
            string                   password,
            Action<LoginQueueTicket> onQueueUpdate = null,
            CancellationToken        ct            = default,
            bool                     force         = false)
            => StoredToken(GrantTokenAsync(
                new TokenGrantRequest { GrantType = "password", Username = email, Password = password },
                onQueueUpdate, ct, force));

        /// <summary>Logs in with the device id (platform grant with platform id <c>device</c>) and stores the token.</summary>
        /// <remarks>
        /// The device id comes from the instance's <c>IDeviceIdProvider</c>. There is no random fallback, because it
        /// would create a new anonymous account on every login.
        /// </remarks>
        /// <param name="onQueueUpdate">Called with the queue state if IAM puts the login in the login queue.</param>
        /// <param name="ct">Cancels the login (and the queue wait).</param>
        /// <param name="force">True skips the held-token shortcut and never joins an in-flight login.</param>
        /// <returns>The token the login stored.</returns>
        /// <exception cref="AccelByteServiceException">
        /// No device id provider is configured or it returns an empty id (<see cref="ErrorKind.ConfigError"/>, returned as a faulted task, not thrown synchronously);
        /// or the grant failed or the JWT failed validation (<see cref="ErrorKind.AuthError"/>).
        /// </exception>
        public Task<TokenData> LoginWithDeviceIdAsync(
            Action<LoginQueueTicket> onQueueUpdate = null,
            CancellationToken        ct            = default,
            bool                     force         = false)
        {
            var deviceId = sdk.DeviceIdProvider?.GetDeviceId();
            if (string.IsNullOrEmpty(deviceId))
                return Task.FromException<TokenData>(new AccelByteServiceException(
                    "device id unavailable", ErrorKind.ConfigError, null, ErrorSource.Auth));
            return StoredToken(GrantByPlatformAsync(
                new PlatformTokenGrantRequest { PlatformId = "device", DeviceId = deviceId },
                onQueueUpdate, ct, force));
        }

        /// <summary>Logs in with a token issued by a platform (platform grant) and stores the token.</summary>
        /// <param name="platformId">Id of the platform that issued <paramref name="platformToken"/>.</param>
        /// <param name="platformToken">Platform-issued token.</param>
        /// <param name="onQueueUpdate">Called with the queue state if IAM puts the login in the login queue.</param>
        /// <param name="ct">Cancels the login (and the queue wait).</param>
        /// <param name="force">True skips the held-token shortcut and never joins an in-flight login.</param>
        /// <returns>The token the login stored.</returns>
        /// <exception cref="AccelByteServiceException">The grant failed, or the received JWT failed validation (<see cref="ErrorKind.AuthError"/>).</exception>
        public Task<TokenData> LoginWithPlatformAsync(
            string                   platformId,
            string                   platformToken,
            Action<LoginQueueTicket> onQueueUpdate = null,
            CancellationToken        ct            = default,
            bool                     force         = false)
            => StoredToken(GrantByPlatformAsync(
                new PlatformTokenGrantRequest { PlatformId = platformId, PlatformToken = platformToken },
                onQueueUpdate, ct, force));

        /// <summary>Logs in with an OAuth2 authorization code and stores the token.</summary>
        /// <remarks>The configured <c>redirect_uri</c> is sent with the grant only when it is set.</remarks>
        /// <param name="code">Authorization code.</param>
        /// <param name="onQueueUpdate">Called with the queue state if IAM puts the login in the login queue.</param>
        /// <param name="ct">Cancels the login (and the queue wait).</param>
        /// <param name="force">True skips the held-token shortcut and never joins an in-flight login.</param>
        /// <param name="codeVerifier">PKCE code verifier, sent with the grant (null when not used).</param>
        /// <returns>The token the login stored.</returns>
        /// <exception cref="AccelByteServiceException">The grant failed, or the received JWT failed validation (<see cref="ErrorKind.AuthError"/>).</exception>
        public Task<TokenData> LoginWithAuthorizationCodeAsync(
            string                   code,
            Action<LoginQueueTicket> onQueueUpdate = null,
            CancellationToken        ct            = default,
            bool                     force         = false,
            string                   codeVerifier  = null)
            => StoredToken(RunLoginAsync(IdentityKey("authorization_code", code, RedirectUriOrNull(), codeVerifier), force, ct, async attempt =>
            {
                var res = await new Iam.Oauth2Resource(sdk).GrantTokenAsync(
                    new Iam.Oauth2GrantTokenRequest("authorization_code") { Code = code, CodeVerifier = codeVerifier, RedirectUri = RedirectUriOrNull() }, ct);
                await HandleGrantResultAsync(res.Ok, res.Accepted, onQueueUpdate, attempt, ct);
                _ = FireAndForgetSyncAsync();
            }));

        /// <summary>Logs in with the client-credentials grant and stores the token.</summary>
        /// <remarks>
        /// The instance acts as the OAuth client (client id and secret from config). The grant carries no refresh token,
        /// so a refresh repeats the grant. Logout skips the server logout call for such a token (it has no user id).
        /// </remarks>
        /// <param name="onQueueUpdate">Called with the queue state if IAM puts the login in the login queue.</param>
        /// <param name="ct">Cancels the login (and the queue wait).</param>
        /// <param name="force">True skips the held-token shortcut and never joins an in-flight login.</param>
        /// <returns>The token the login stored.</returns>
        /// <exception cref="AccelByteServiceException">The grant failed, or the received JWT failed validation (<see cref="ErrorKind.AuthError"/>).</exception>
        public Task<TokenData> LoginClientAsync(
            Action<LoginQueueTicket> onQueueUpdate = null,
            CancellationToken        ct            = default,
            bool                     force         = false)
            => StoredToken(RunLoginAsync(IdentityKey("client_credentials"), force, ct, async attempt =>
            {
                attempt.ClientCredentials = true;
                var res = await new Iam.Oauth2Resource(sdk).GrantTokenAsync(
                    new Iam.Oauth2GrantTokenRequest("client_credentials"), ct);
                await HandleGrantResultAsync(res.Ok, res.Accepted, onQueueUpdate, attempt, ct);
                _ = FireAndForgetSyncAsync();
            }));

        /// <summary>Logs in with a refresh token (refresh-token grant) and stores the resulting token.</summary>
        /// <param name="refreshToken">The refresh token to exchange.</param>
        /// <param name="ct">Cancels the login (and the queue wait).</param>
        /// <param name="force">True skips the held-token shortcut and never joins an in-flight login.</param>
        /// <param name="onQueueUpdate">Called with the queue state if IAM puts the login in the login queue.</param>
        /// <returns>The token the login stored.</returns>
        /// <exception cref="AccelByteServiceException">The grant failed, or the received JWT failed validation (<see cref="ErrorKind.AuthError"/>).</exception>
        public Task<TokenData> LoginWithRefreshTokenAsync(
            string                   refreshToken,
            CancellationToken        ct            = default,
            bool                     force         = false,
            Action<LoginQueueTicket> onQueueUpdate = null)
            => StoredToken(RunLoginAsync(IdentityKey("refresh_token", refreshToken), force, ct, async attempt =>
            {
                var res = await new Iam.Oauth2Resource(sdk).GrantTokenAsync(
                    new Iam.Oauth2GrantTokenRequest("refresh_token") { RefreshToken = refreshToken }, ct);
                await HandleGrantResultAsync(res.Ok, res.Accepted, onQueueUpdate, attempt, ct);
            }));

        // The token the login just stored. A login that ends without one is a failure, never a null result.
        private async Task<TokenData> StoredToken(Task login)
        {
            await login.ConfigureAwait(false);
            return sdk.Credentials.GetCurrentToken()
                ?? throw new AccelByteServiceException("Login finished but no token is held.", ErrorKind.AuthError, null, ErrorSource.Auth);
        }

        // redirect_uri setting, sent with the authorization_code grant only when configured.
        private string RedirectUriOrNull()
        {
            var uri = sdk.Config.RedirectURI();
            return string.IsNullOrEmpty(uri) ? null : uri;
        }

        // ── Low-level grant methods ─────────────────────────────────────────

        private Task GrantTokenAsync(
            TokenGrantRequest        req,
            Action<LoginQueueTicket> onQueueUpdate = null,
            CancellationToken        ct            = default,
            bool                     force         = false)
            => RunLoginAsync(IdentityKey(req.GrantType, req.Username, req.Password), force, ct, async attempt =>
            {
                var res = await new Iam.Oauth2Resource(sdk).GrantTokenAsync(
                    new Iam.Oauth2GrantTokenRequest(req.GrantType)
                    {
                        Username = req.Username,
                        Password = req.Password,
                    }, ct);
                await HandleGrantResultAsync(res.Ok, res.Accepted, onQueueUpdate, attempt, ct);
                _ = FireAndForgetSyncAsync();
            });

        private Task GrantByPlatformAsync(
            PlatformTokenGrantRequest req,
            Action<LoginQueueTicket>  onQueueUpdate = null,
            CancellationToken         ct            = default,
            bool                      force         = false)
            => RunLoginAsync(IdentityKey("platform", req.PlatformId, req.PlatformToken, req.DeviceId), force, ct, async attempt =>
            {
                var res = await new Iam.Oauth2Resource(sdk).GrantByPlatformAsync(
                    new Iam.Oauth2GrantByPlatformRequest(req.PlatformId)
                    {
                        DeviceId      = req.DeviceId,
                        PlatformToken = req.PlatformToken,
                    }, ct);
                await HandleTokenV3ResultAsync(res.Ok, res.Accepted, onQueueUpdate, attempt, ct);
                _ = FireAndForgetSyncAsync();
            });

        /// <summary>Logs in with the refresh token that the credential manager's token storage holds.</summary>
        /// <remarks>
        /// Uses the same identity as <see cref="LoginWithRefreshTokenAsync"/> with that token. Nothing stored is an
        /// error, like the other SDKs (they return an auth error, never a silent "false").
        /// </remarks>
        /// <param name="ct">Cancels the login (and the queue wait).</param>
        /// <param name="force">True skips the held-token shortcut and never joins an in-flight login.</param>
        /// <param name="onQueueUpdate">Called with the queue state if IAM puts the login in the login queue.</param>
        /// <returns>The token the login stored.</returns>
        /// <exception cref="AccelByteServiceException">
        /// No refresh token is stored (<see cref="ErrorKind.AuthError"/>), or the grant or JWT validation failed.
        /// </exception>
        public async Task<TokenData> LoginWithStoredRefreshTokenAsync(
            CancellationToken ct = default, bool force = false, Action<LoginQueueTicket> onQueueUpdate = null)
        {
            var refreshToken = await sdk.Credentials.LoadStoredRefreshTokenAsync().ConfigureAwait(false);
            if (string.IsNullOrEmpty(refreshToken))
                throw new AccelByteServiceException("no stored refresh token", ErrorKind.AuthError, null, ErrorSource.Auth);

            // Same identity key as LoginWithRefreshTokenAsync(refreshToken).
            await RunLoginAsync(IdentityKey("refresh_token", refreshToken), force, ct, async attempt =>
            {
                var res = await new Iam.Oauth2Resource(sdk).GrantTokenAsync(
                    new Iam.Oauth2GrantTokenRequest("refresh_token") { RefreshToken = refreshToken },
                    ct).ConfigureAwait(false);

                await HandleGrantResultAsync(res.Ok, res.Accepted, onQueueUpdate, attempt, ct).ConfigureAwait(false);
            }).ConfigureAwait(false);
            return await StoredToken(Task.CompletedTask).ConfigureAwait(false);
        }

        /// <summary>Generates a token for a headless account from its linking token and stores it.</summary>
        /// <param name="req">Linking token and optional namespace.</param>
        /// <param name="onQueueUpdate">Called with the queue state if IAM puts the login in the login queue.</param>
        /// <param name="ct">Cancels the login (and the queue wait).</param>
        /// <param name="force">True skips the held-token shortcut and never joins an in-flight login.</param>
        /// <returns>The token the login stored.</returns>
        /// <exception cref="AccelByteServiceException">The request failed, or the received JWT failed validation (<see cref="ErrorKind.AuthError"/>).</exception>
        public Task<TokenData> GenerateTokenForHeadlessAccountAsync(
            HeadlessTokenGrantRequest req,
            Action<LoginQueueTicket>  onQueueUpdate = null,
            CancellationToken         ct            = default,
            bool                      force         = false)
            => StoredToken(RunLoginAsync(IdentityKey("headless", req.LinkingToken, req.Namespace), force, ct, async attempt =>
            {
                var res = await new Iam.Oauth2Resource(sdk).GenerateTokenForHeadlessAccountAsync(
                    new Iam.Oauth2GenerateTokenForHeadlessAccountRequest(req.LinkingToken)
                    {
                        Namespace = req.Namespace ?? sdk.Config.Namespace(),
                    }, ct);
                await HandleTokenV3ResultAsync(res.Ok, res.Accepted, onQueueUpdate, attempt, ct);
                _ = FireAndForgetSyncAsync();
            }));

        /// <summary>Completes a login that needs a second factor by verifying the MFA code, and stores the token.</summary>
        /// <param name="req">Code, factor, MFA token, remember-device flag and optional namespace.</param>
        /// <param name="onQueueUpdate">Called with the queue state if IAM puts the login in the login queue.</param>
        /// <param name="ct">Cancels the login (and the queue wait).</param>
        /// <param name="force">True skips the held-token shortcut and never joins an in-flight login.</param>
        /// <returns>The token the login stored.</returns>
        /// <exception cref="AccelByteServiceException">The verification failed, or the received JWT failed validation (<see cref="ErrorKind.AuthError"/>).</exception>
        public Task<TokenData> VerifyMfaCodeAsync(
            Verify2FARequest         req,
            Action<LoginQueueTicket> onQueueUpdate = null,
            CancellationToken        ct            = default,
            bool                     force         = false)
            => StoredToken(RunLoginAsync(
                IdentityKey("mfa", req.Code, req.Factor, req.MfaToken, req.RememberDevice ? "1" : "0", req.Namespace),
                force, ct, async attempt =>
                {
                    var res = await new Iam.Oauth2Resource(sdk).VerifyMfaCodeAsync(
                        new Iam.Oauth2VerifyMfaCodeRequest(req.Code, req.Factor, req.MfaToken, req.RememberDevice)
                        {
                            Namespace = req.Namespace ?? sdk.Config.Namespace(),
                        }, ct);
                    await HandleTokenV3ResultAsync(res.Ok, res.Accepted, onQueueUpdate, attempt, ct);
                    _ = FireAndForgetSyncAsync();
                }));

        /// <summary>Authenticates an account with a linking token plus user name and password, and stores the token.</summary>
        /// <remarks>The OAuth client id comes from the instance configuration.</remarks>
        /// <param name="req">Linking token, user name, password and optional namespace.</param>
        /// <param name="onQueueUpdate">Called with the queue state if IAM puts the login in the login queue.</param>
        /// <param name="ct">Cancels the login (and the queue wait).</param>
        /// <param name="force">True skips the held-token shortcut and never joins an in-flight login.</param>
        /// <returns>The token the login stored.</returns>
        /// <exception cref="AccelByteServiceException">The request failed, or the received JWT failed validation (<see cref="ErrorKind.AuthError"/>).</exception>
        public Task<TokenData> AuthenticateWithLinkAsync(
            AuthenticateWithLinkRequest req,
            Action<LoginQueueTicket>    onQueueUpdate = null,
            CancellationToken           ct            = default,
            bool                        force         = false)
            => StoredToken(RunLoginAsync(IdentityKey("authenticate_with_link", req.LinkingToken, req.Username, req.Password, req.Namespace), force, ct, async attempt =>
            {
                var res = await new Iam.Oauth2Resource(sdk).AuthenticateWithLinkAsync(
                    new Iam.Oauth2AuthenticateWithLinkRequest(
                        sdk.Config.ClientID(), req.LinkingToken, req.Password, req.Username)
                    {
                        Namespace = req.Namespace ?? sdk.Config.Namespace(),
                    }, ct);
                await HandleTokenV3ResultAsync(res.Ok, res.Accepted, onQueueUpdate, attempt, ct);
                _ = FireAndForgetSyncAsync();
            }));

        /// <summary>Logs in on a native platform and a second platform at once (simultaneous login) and stores the token.</summary>
        /// <param name="req">Native and simultaneous platform ids and tickets, and optional namespace.</param>
        /// <param name="onQueueUpdate">Called with the queue state if IAM puts the login in the login queue.</param>
        /// <param name="ct">Cancels the login (and the queue wait).</param>
        /// <param name="force">True skips the held-token shortcut and never joins an in-flight login.</param>
        /// <returns>The token the login stored.</returns>
        /// <exception cref="AccelByteServiceException">The request failed, or the received JWT failed validation (<see cref="ErrorKind.AuthError"/>).</exception>
        public Task<TokenData> LoginSimultaneousAsync(
            SimultaneousLoginRequest req,
            Action<LoginQueueTicket> onQueueUpdate = null,
            CancellationToken        ct            = default,
            bool                     force         = false)
            => StoredToken(RunLoginAsync(
                IdentityKey("simultaneous", req.NativePlatform, req.NativePlatformTicket, req.SimultaneousPlatform, req.SimultaneousTicket, req.Namespace),
                force, ct, async attempt =>
                {
                    var res = await new Iam.Oauth2Resource(sdk).LoginSimultaneousAsync(
                        new Iam.Oauth2LoginSimultaneousRequest(req.NativePlatform, req.NativePlatformTicket)
                        {
                            Namespace            = req.Namespace ?? sdk.Config.Namespace(),
                            SimultaneousPlatform = req.SimultaneousPlatform,
                            SimultaneousTicket   = req.SimultaneousTicket,
                        }, ct);
                    await HandleTokenV3ResultAsync(res.Ok, res.Accepted, onQueueUpdate, attempt, ct);
                    _ = FireAndForgetSyncAsync();
                }));

        /// <summary>Exchanges a code for a token and stores it.</summary>
        /// <param name="req">Exchange code and optional namespace.</param>
        /// <param name="onQueueUpdate">Called with the queue state if IAM puts the login in the login queue.</param>
        /// <param name="ct">Cancels the login (and the queue wait).</param>
        /// <param name="force">True skips the held-token shortcut and never joins an in-flight login.</param>
        /// <returns>The token the login stored.</returns>
        /// <exception cref="AccelByteServiceException">The exchange failed, or the received JWT failed validation (<see cref="ErrorKind.AuthError"/>).</exception>
        public Task<TokenData> ExchangeTokenAsync(
            TokenExchangeRequest     req,
            Action<LoginQueueTicket> onQueueUpdate = null,
            CancellationToken        ct            = default,
            bool                     force         = false)
            => StoredToken(RunLoginAsync(IdentityKey("token_exchange", req.Code, req.Namespace), force, ct, async attempt =>
            {
                var res = await new Iam.Oauth2Resource(sdk).ExchangeTokenAsync(
                    new Iam.Oauth2ExchangeTokenRequest(req.Code)
                    {
                        Namespace = req.Namespace ?? sdk.Config.Namespace(),
                    }, ct);
                await HandleTokenV3ResultAsync(res.Ok, res.Accepted, onQueueUpdate, attempt, ct);
                _ = FireAndForgetSyncAsync();
            }));

        // ── Shared login entry (idempotency contract) ───────────────────────

        // Valid for at least this much longer for the held-token shortcut.
        private static readonly TimeSpan ExpirySkew = TimeSpan.FromSeconds(30);

        private const string SessionEndedMessage = "session ended by logout";

        // State shared by every OAuth2Service of one AccelByteInstance (sdk.IAM().OAuth2() builds a new service per call).
        private sealed class LoginCoordinator
        {
            public readonly object Gate = new object();
            public Flight InFlight;                 // guarded by Gate
            public volatile string HeldKey;         // identity key of the login that produced the held token
            public long Generation;                 // bumped by logout (Interlocked)
        }

        private sealed class Flight
        {
            public Flight(string key, Task task) { Key = key; Task = task; }
            public string Key  { get; }
            public Task   Task { get; }
        }

        // What a running login needs when it stores its token.
        private sealed class LoginAttempt
        {
            public LoginAttempt(string key, long generation) { Key = key; Generation = generation; }
            public string Key        { get; }
            public long   Generation { get; }
            // A client-credentials session has no refresh token: its refresh function repeats the grant.
            public bool   ClientCredentials { get; set; }
        }

        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<AccelByteInstance, LoginCoordinator> Coordinators
            = new System.Runtime.CompilerServices.ConditionalWeakTable<AccelByteInstance, LoginCoordinator>();

        private LoginCoordinator Coordinator => Coordinators.GetValue(sdk, _ => new LoginCoordinator());

        // SHA-256 hex of the grant type, client id/secret from config and every credential-bearing parameter.
        // Length-prefixed parts: no two parameter lists collide by concatenation. Only the digest is kept.
        private string IdentityKey(string grant, params string[] credentials)
        {
            using (var sha = System.Security.Cryptography.SHA256.Create())
            {
                var sb = new StringBuilder();
                void Part(string p) => sb.Append(p == null ? "-1:" : Encoding.UTF8.GetByteCount(p) + ":").Append(p);
                Part(grant);
                Part(sdk.Config.ClientID());
                Part(sdk.Config.ClientSecret());
                foreach (var c in credentials) Part(c);
                var hash = sha.ComputeHash(Encoding.UTF8.GetBytes(sb.ToString()));
                var hex = new StringBuilder(hash.Length * 2);
                foreach (var b in hash) hex.Append(b.ToString("x2"));
                return hex.ToString();
            }
        }

        private static AccelByteServiceException SessionEnded()
            => new AccelByteServiceException(SessionEndedMessage, ErrorKind.Cancelled, null, ErrorSource.Auth);

        // Waits for t; cancelling ct abandons only this wait, never t itself.
        private static async Task WaitAsync(Task t, CancellationToken ct)
        {
            if (!ct.CanBeCanceled || t.IsCompleted) { await t.ConfigureAwait(false); return; }
            var cancelled = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            using (ct.Register(s => ((TaskCompletionSource<bool>)s).TrySetResult(true), cancelled))
            {
                if (await Task.WhenAny(t, cancelled.Task).ConfigureAwait(false) != t)
                    throw new OperationCanceledException(ct);
            }
            await t.ConfigureAwait(false);
        }

        // Rule 3: held token of the same identity, valid for another ExpirySkew.
        private bool HeldTokenSatisfies(LoginCoordinator c, string key)
        {
            var held = sdk.Credentials.GetCurrentToken();
            return held != null
                && key == c.HeldKey
                && held.ExpiresIn > 0
                && DateTime.UtcNow.Add(ExpirySkew) < held.IssuedAt.AddSeconds(held.ExpiresIn);
        }

        // The single entry every explicit login goes through.
        //  - not force + held token of the same identity still valid with skew: return, no grant.
        //  - same-key login in flight (and not force): join it, share its result or error.
        //  - other-key (or forced) login while one is in flight: wait for it (async), then re-evaluate.
        //  - otherwise run `body` as the flight; the slot is released on success or failure.
        // A logout (generation bump) during the wait or the run ends the login with the session-ended error.
        private async Task RunLoginAsync(string key, bool force, CancellationToken ct, Func<LoginAttempt, Task> body)
        {
            var c   = Coordinator;
            var gen = Interlocked.Read(ref c.Generation);
            while (true)
            {
                ct.ThrowIfCancellationRequested();
                if (Interlocked.Read(ref c.Generation) != gen) throw SessionEnded();
                if (!force && HeldTokenSatisfies(c, key)) return;

                Flight running;
                TaskCompletionSource<bool> mine = null;
                lock (c.Gate)
                {
                    running = c.InFlight;
                    if (running == null)
                    {
                        mine = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                        c.InFlight = new Flight(key, mine.Task);
                    }
                }

                if (running != null)
                {
                    if (!force && running.Key == key)
                    {
                        await WaitAsync(running.Task, ct).ConfigureAwait(false);
                        return;
                    }
                    try { await WaitAsync(running.Task, ct).ConfigureAwait(false); }
                    catch when (!ct.IsCancellationRequested) { /* its error belongs to its callers */ }
                    continue;
                }

                Exception failure = null;
                try { await body(new LoginAttempt(key, gen)).ConfigureAwait(false); }
                catch (Exception e) { failure = e; }

                // Release the slot before waking waiters, so they find it free.
                lock (c.Gate) { if (c.InFlight != null && c.InFlight.Task == mine.Task) c.InFlight = null; }
                if (failure == null) { mine.SetResult(true); return; }
                mine.SetException(failure);
                _ = mine.Task.Exception;   // observed here: joiners are optional
                System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(failure).Throw();
            }
        }

        /// <summary>Ends the session: discards any login in flight, revokes the tokens on the server, and clears local state.</summary>
        /// <remarks>
        /// The session ends first: a login in flight discards its result instead of storing a token (it fails with
        /// <see cref="ErrorKind.Cancelled"/>), and a pending refresh neither calls the server nor yields a token.
        /// The server logout call runs only for a token with a user id (a client-credentials token would get 401).
        /// The refresh token is revoked when present, and the access token is always revoked too (client-credentials
        /// tokens are only revoked this way; for user sessions logout revokes it only when
        /// <c>REVOKE_TOKEN_ON_LOGOUT_ENABLED</c>). Errors from these server calls are swallowed.
        /// Afterwards the stored token is cleared, the namespace is set to null and the instance cache is cleared.
        /// </remarks>
        /// <param name="ct">Cancels the server calls.</param>
        public async Task LogoutAsync(CancellationToken ct = default)
        {
            // End the session first: a login in flight discards its result instead of storing a token.
            var coordinator = Coordinator;
            lock (coordinator.Gate)
            {
                Interlocked.Increment(ref coordinator.Generation);
                coordinator.HeldKey = null;
            }

            string token = null;
            try { token = await sdk.Credentials.GetValidTokenAsync(ct); }
            catch { }

            if (token != null)
            {
                var svc = new Iam.Oauth2Resource(sdk);
                var current = sdk.Credentials.GetCurrentToken();
                // The server logout needs a user token; a client-credentials token (no user id) gets 401.
                if (!string.IsNullOrEmpty(current?.UserId))
                {
                    try { await svc.LogoutAsync(new Iam.Oauth2LogoutRequest(), ct); }
                    catch { }
                }
                if (!string.IsNullOrWhiteSpace(current?.RefreshToken))
                {
                    try { await svc.RevokeTokenAsync(new Iam.Oauth2RevokeTokenRequest(current.RefreshToken), ct); }
                    catch { }
                }
                // Always revoke the access token too: client-credentials tokens are only revoked this way,
                // and for user sessions logout revokes it only when REVOKE_TOKEN_ON_LOGOUT_ENABLED.
                try { await svc.RevokeTokenAsync(new Iam.Oauth2RevokeTokenRequest(token), ct); }
                catch { }
            }

            sdk.Credentials.ClearToken();
            sdk.SetNamespace(null);
            sdk.Cache.Clear();
        }

        // ── Response handling ────────────────────────────────────────────────

        // The canonical grant answers a token (200) or a login-queue ticket (202).
        private async Task HandleGrantResultAsync(
            IamModels.OauthmodelTokenWithDeviceCookieResponse ok,
            IamModels.OauthmodelLoginQueueTicketResponse         accepted,
            Action<LoginQueueTicket>                             onQueueUpdate,
            LoginAttempt                                         attempt,
            CancellationToken                                    ct)
        {
            if (ok == null && accepted != null)
            {
                await RunQueueLoopAsync(accepted, onQueueUpdate, attempt, ct);
                return;
            }

            if (ok == null)
                throw new AccelByteServiceException("Grant response carried no token.", ErrorKind.AuthError, null, ErrorSource.Auth);

            await ValidateAndStoreTokenCookieAsync(ok, attempt, ct);
        }

        // Same for the ops answering OauthmodelTokenResponse (platform grant, MFA, headless, ...).
        private async Task HandleTokenV3ResultAsync(
            IamModels.OauthmodelTokenResponse          ok,
            IamModels.OauthmodelLoginQueueTicketResponse accepted,
            Action<LoginQueueTicket>                     onQueueUpdate,
            LoginAttempt                                 attempt,
            CancellationToken                            ct)
        {
            if (ok != null)
            {
                await ValidateAndStoreTokenV3Async(ok, attempt, ct);
                return;
            }

            await HandleGrantResultAsync(null, accepted, onQueueUpdate, attempt, ct);
        }

        // ── Login queue loop ─────────────────────────────────────────────────

        private async Task RunQueueLoopAsync(
            IamModels.OauthmodelLoginQueueTicketResponse initialTicket,
            Action<LoginQueueTicket>                     onQueueUpdate,
            LoginAttempt                                 attempt,
            CancellationToken                            ct)
        {
            var rawTicket = initialTicket;
            onQueueUpdate?.Invoke(ToPublicTicket(rawTicket));

            while (rawTicket.Position > 0)
            {
                var delaySec = rawTicket.PlayerPollingTimeInSeconds > 0
                    ? rawTicket.PlayerPollingTimeInSeconds
                    : 5;

                try
                {
                    ct.ThrowIfCancellationRequested();
                    if (delaySec > 0)
                        await Task.Delay(delaySec * 1000, ct);
                }
                catch (OperationCanceledException)
                {
                    await TryCancelQueueTicketAsync(rawTicket);
                    throw;
                }

                try
                {
                    rawTicket = await PollQueueTicketAsync(rawTicket, ct);
                }
                catch (OperationCanceledException) when (ct.IsCancellationRequested)
                {
                    // Cancelled while the poll was in flight: still release the queue slot.
                    await TryCancelQueueTicketAsync(rawTicket);
                    throw;
                }
                onQueueUpdate?.Invoke(ToPublicTicket(rawTicket));
            }

            await ClaimQueueTicketAsync(rawTicket.Ticket, onQueueUpdate, attempt, ct);
        }

        private async Task<IamModels.OauthmodelLoginQueueTicketResponse> PollQueueTicketAsync(
            IamModels.OauthmodelLoginQueueTicketResponse ticket,
            CancellationToken                            ct)
        {
            // Generated QueueService sends `Authorization: Bearer <TicketId>` (ticketAuth, Porting Guide 7):
            // the queue ticket is the credential here, not an OAuth token.
            var polled = await new LoginQueue.QueueResource(sdk).RefreshTicketAsync(
                new LoginQueue.QueueRefreshTicketRequest(ticket.Ticket), ct);

            return new IamModels.OauthmodelLoginQueueTicketResponse
            {
                Ticket                        = ticket.Ticket,  // refresh response has no ticket field — reuse original
                Position                      = polled.Position,
                PlayerPollingTimeInSeconds    = polled.PlayerPollingTimeInSeconds,
                EstimatedWaitingTimeInSeconds = polled.EstimatedWaitingTimeInSeconds,
                ReconnectExpiredAt            = polled.ReconnectExpiredAt,
            };
        }

        private async Task TryCancelQueueTicketAsync(IamModels.OauthmodelLoginQueueTicketResponse ticket)
        {
            try
            {
                await new LoginQueue.QueueResource(sdk).CancelTicketAsync(
                    new LoginQueue.QueueCancelTicketRequest(ticket.Ticket), CancellationToken.None);
            }
            catch { }
        }

        private async Task ClaimQueueTicketAsync(
            string                   ticketId,
            Action<LoginQueueTicket> onQueueUpdate,
            LoginAttempt             attempt,
            CancellationToken        ct)
        {
            var res = await new Iam.Oauth2Resource(sdk).GrantTokenAsync(
                new Iam.Oauth2GrantTokenRequest("urn:ietf:params:oauth:grant-type:login_queue_ticket")
                {
                    LoginQueueTicket = ticketId,
                }, ct);

            // The claim may queue again: keep waiting on the reissued ticket.
            await HandleGrantResultAsync(res.Ok, res.Accepted, onQueueUpdate, attempt, ct);
        }

        private static LoginQueueTicket ToPublicTicket(IamModels.OauthmodelLoginQueueTicketResponse t) =>
            new LoginQueueTicket
            {
                TicketId                      = t.Ticket,
                Position                      = t.Position,
                PlayerPollingTimeInSeconds    = t.PlayerPollingTimeInSeconds,
                EstimatedWaitingTimeInSeconds = t.EstimatedWaitingTimeInSeconds,
                Namespace                     = null,
                ReconnectExpiredAt            = t.ReconnectExpiredAt,
            };

        // ── Token storage ────────────────────────────────────────────────────

        // For endpoints returning OauthmodelTokenWithDeviceCookieResponse (the canonical grant).
        private Task ValidateAndStoreTokenCookieAsync(
            IamModels.OauthmodelTokenWithDeviceCookieResponse token,
            LoginAttempt                                         attempt,
            CancellationToken                                    ct)
        {
            var proxy = new TokenProxy
            {
                AccessToken      = token.AccessToken,
                RefreshToken     = token.RefreshToken,
                ExpiresIn        = token.ExpiresIn,
                RefreshExpiresIn = token.RefreshExpiresIn ?? 0,
                TokenType        = token.TokenType.ToString(),
                Bans             = ToTokenBans(token.Bans),
                UserId           = token.UserId,
                Namespace        = token.Namespace,
            };
            return ValidateAndStoreAsync(proxy, attempt, ct);
        }

        // For endpoints returning OauthmodelTokenResponse (AuthenticateWithLink, VerifyMfa, etc.).
        private Task ValidateAndStoreTokenV3Async(
            IamModels.OauthmodelTokenResponse token,
            LoginAttempt                        attempt,
            CancellationToken                   ct)
        {
            var proxy = new TokenProxy
            {
                AccessToken      = token.AccessToken,
                RefreshToken     = token.RefreshToken,
                ExpiresIn        = token.ExpiresIn,
                RefreshExpiresIn = token.RefreshExpiresIn ?? 0,
                TokenType        = token.TokenType.ToString(),
                Bans             = ToTokenBans(token.Bans),
                UserId           = token.UserId,
                Namespace        = token.Namespace,
            };
            return ValidateAndStoreAsync(proxy, attempt, ct);
        }

        private async Task ValidateAndStoreAsync(TokenProxy token, LoginAttempt attempt, CancellationToken ct)
        {
            var kid = jwtValidator.ExtractKid(token.AccessToken);
            if (string.IsNullOrEmpty(kid))
                throw new AccelByteServiceException("Received token with no kid in JWT header — cannot validate.", ErrorKind.AuthError, null, ErrorSource.Auth);

            var key    = await jwksCache.GetKeyAsync(kid, ct);
            var result = jwtValidator.Validate(token.AccessToken, key);

            switch (result)
            {
                case JwtValidationResult.Ok _:
                    break;
                case JwtValidationResult.TokenExpired e:
                    throw new AccelByteServiceException($"Received already-expired token (exp={e.ExpiredAt:O})", ErrorKind.AuthError, null, ErrorSource.Auth);
                case JwtValidationResult.SignatureMismatch _:
                    throw new AccelByteServiceException("JWT signature verification failed — token may be tampered.", ErrorKind.AuthError, null, ErrorSource.Auth);
                case JwtValidationResult.AlgorithmMismatch a:
                    throw new AccelByteServiceException($"Unexpected JWT algorithm: {a.Actual}, expected RS256.", ErrorKind.AuthError, null, ErrorSource.Auth);
                case JwtValidationResult.MalformedJwt m:
                    throw new AccelByteServiceException($"Malformed JWT received from IAM: {m.Reason}", ErrorKind.AuthError, null, ErrorSource.Auth);
                case JwtValidationResult.ClockSkewViolation c:
                    throw new AccelByteServiceException($"JWT clock skew violation — iat={c.IssuedAt:O} is too far in the future.", ErrorKind.AuthError, null, ErrorSource.Auth);
                default:
                    throw new AccelByteServiceException("JWT validation returned unknown result.", ErrorKind.AuthError, null, ErrorSource.Auth);
            }

            // Logout ran while this login was in flight: store nothing.
            var coordinator = Coordinator;
            // Check and store under the gate LogoutAsync bumps the generation under: no session survives a logout.
            lock (coordinator.Gate)
            {
                if (Interlocked.Read(ref coordinator.Generation) != attempt.Generation) throw SessionEnded();
                StoreCredentials(token, attempt, coordinator);
            }
        }

        private void StoreCredentials(TokenProxy token, LoginAttempt attempt, LoginCoordinator coordinator)
        {
            var clientCredentials = attempt.ClientCredentials;
            // Before StoreToken: its token listeners run synchronously and may read the identity.
            coordinator.HeldKey = attempt.Key;
            sdk.Credentials.StoreToken(ToTokenData(token));

            // Guarded by the generation of the login that stored this token: a logout bumps the
            // generation, after which this refresh neither calls the server nor yields a token.
            var generation = attempt.Generation;
            sdk.Credentials.SetRefreshFn(async (refreshToken, refreshCt) =>
            {
                if (Interlocked.Read(ref coordinator.Generation) != generation) throw SessionEnded();

                // A client-credentials session has no refresh token: refreshing repeats the grant.
                var refreshResult = await new Iam.Oauth2Resource(sdk).GrantTokenAsync(
                    clientCredentials
                        ? new Iam.Oauth2GrantTokenRequest("client_credentials")
                        : new Iam.Oauth2GrantTokenRequest("refresh_token") { RefreshToken = refreshToken },
                    refreshCt);
                var refreshed = refreshResult.Ok
                    ?? throw new AccelByteServiceException("Token refresh carried no token.", ErrorKind.AuthError, null, ErrorSource.Auth);

                if (Interlocked.Read(ref coordinator.Generation) != generation)
                {
                    // Logout ran while the grant was in flight: discard, revoke the late refresh token (best effort).
                    if (!string.IsNullOrEmpty(refreshed.RefreshToken))
                    {
                        try
                        {
                            using (var revokeCts = new CancellationTokenSource(TimeSpan.FromSeconds(10)))
                                await new Iam.Oauth2Resource(sdk).RevokeTokenAsync(
                                    new Iam.Oauth2RevokeTokenRequest(refreshed.RefreshToken), revokeCts.Token);
                        }
                        catch { }
                    }
                    throw SessionEnded();
                }

                return ToTokenData(new TokenProxy
                {
                    AccessToken      = refreshed.AccessToken,
                    RefreshToken     = refreshed.RefreshToken,
                    ExpiresIn        = refreshed.ExpiresIn,
                    RefreshExpiresIn = refreshed.RefreshExpiresIn ?? 0,
                    TokenType        = refreshed.TokenType.ToString(),
                    Bans             = ToTokenBans(refreshed.Bans),
                    UserId           = refreshed.UserId,
                    Namespace        = refreshed.Namespace,
                });
            });
        }

        // Full TokenData (Swappable-Interfaces 2): refresh-token lifetime, token type and bans are
        // kept so a persisted refresh token outlives the access token and ban expiry shortens it.
        private static TokenData ToTokenData(TokenProxy token) => new TokenData
        {
            AccessToken      = token.AccessToken,
            RefreshToken     = token.RefreshToken ?? "",
            ExpiresIn        = token.ExpiresIn,
            RefreshExpiresIn = token.RefreshExpiresIn,
            TokenType        = token.TokenType,
            Bans             = token.Bans,
            IssuedAt         = DateTime.UtcNow,
            UserId           = token.UserId,
            Namespace        = token.Namespace,
        };

        private static System.Collections.Generic.List<TokenBan> ToTokenBans(
            System.Collections.Generic.List<IamModels.AccountcommonJWTBan> bans)
        {
            if (bans == null) return null;
            var result = new System.Collections.Generic.List<TokenBan>(bans.Count);
            foreach (var b in bans)
            {
                DateTime? end = null;
                if (!string.IsNullOrEmpty(b.EndDate)
                    && DateTime.TryParse(b.EndDate, System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.AdjustToUniversal | System.Globalization.DateTimeStyles.AssumeUniversal,
                        out var parsed))
                    end = parsed;
                result.Add(new TokenBan { Ban = b.Ban, EndDate = end, Enabled = b.Enabled });
            }
            return result;
        }

        private async Task FireAndForgetSyncAsync()
        {
            try   { await sdk.ServerTime.SyncAsync(CancellationToken.None); }
            catch { }
        }

        // Unified view of token fields across the two IAM token response models.
        private class TokenProxy
        {
            public string AccessToken  { get; set; }
            public string RefreshToken { get; set; }
            public int    ExpiresIn    { get; set; }
            public int    RefreshExpiresIn { get; set; }
            public string TokenType    { get; set; }
            public System.Collections.Generic.List<TokenBan> Bans { get; set; }
            public string UserId       { get; set; }
            public string Namespace    { get; set; }
        }
    }
}
