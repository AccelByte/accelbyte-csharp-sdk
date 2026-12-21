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
using IamModels = AccelByte.SDK.Services.Iam.Models;

namespace AccelByte.SDK.Services.Iam
{




    // UserMfaDisableMyAuthenticatorRequest — Disables 2FA authenticator for the current user
    // DELETE /iam/v4/public/namespaces/{namespace}/users/me/mfa/authenticator/disable
    public class UserMfaDisableMyAuthenticatorRequest
    {
        // Required
        public IamModels.ModelDisableMFARequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UserMfaDisableMyAuthenticatorRequest(IamModels.ModelDisableMFARequest body)
        {
            Body = body;
        }
    }

    // UserMfaEnableMyAuthenticatorRequest — Enables 2FA authenticator for the current user
    // POST /iam/v4/public/namespaces/{namespace}/users/me/mfa/authenticator/enable
    public class UserMfaEnableMyAuthenticatorRequest
    {
        // Required
        public string Code { get; }

        // Optional
        public string Namespace { get; set; }

        public UserMfaEnableMyAuthenticatorRequest(string code)
        {
            Code = code;
        }
    }

    // UserMfaGenerateMyAuthenticatorKeyRequest — Generates a secret key for a 3rd-party authenticator app
    // POST /iam/v4/public/namespaces/{namespace}/users/me/mfa/authenticator/key
    public class UserMfaGenerateMyAuthenticatorKeyRequest
    {
        // Optional
        public string Namespace { get; set; }

        public UserMfaGenerateMyAuthenticatorKeyRequest()
        {
        }
    }

    // UserMfaDisableMyBackupCodesRequest — Disables 2FA backup codes for the current user
    // DELETE /iam/v4/public/namespaces/{namespace}/users/me/mfa/backupCode/disable
    public class UserMfaDisableMyBackupCodesRequest
    {
        // Required
        public IamModels.ModelDisableMFARequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UserMfaDisableMyBackupCodesRequest(IamModels.ModelDisableMFARequest body)
        {
            Body = body;
        }
    }

    // UserMfaListMyBackupCodesRequest — Retrieves existing backup codes and sends them to the registered email
    // GET /iam/v4/public/namespaces/{namespace}/users/me/mfa/backupCodes
    public class UserMfaListMyBackupCodesRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string LanguageTag { get; set; }

        public UserMfaListMyBackupCodesRequest()
        {
        }
    }

    // UserMfaGenerateMyBackupCodesRequest — Generates new backup codes for the current user
    // POST /iam/v4/public/namespaces/{namespace}/users/me/mfa/backupCodes
    public class UserMfaGenerateMyBackupCodesRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string LanguageTag { get; set; }

        public UserMfaGenerateMyBackupCodesRequest()
        {
        }
    }

    // UserMfaEnableMyBackupCodesRequest — Enables 2FA backup codes for the current user
    // POST /iam/v4/public/namespaces/{namespace}/users/me/mfa/backupCodes/enable
    public class UserMfaEnableMyBackupCodesRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string LanguageTag { get; set; }

        public UserMfaEnableMyBackupCodesRequest()
        {
        }
    }

    // UserMfaVerifyMyChallengeRequest — Verifies a user MFA code and issues an MFA token
    // POST /iam/v4/public/namespaces/{namespace}/users/me/mfa/challenge/verify
    public class UserMfaVerifyMyChallengeRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string Code { get; set; }
        public string Factor { get; set; }

        public UserMfaVerifyMyChallengeRequest()
        {
        }
    }

    // UserMfaSendMyMfaEmailRequest — Sends a one-time code to the registered email for MFA
    // POST /iam/v4/public/namespaces/{namespace}/users/me/mfa/email/code
    public class UserMfaSendMyMfaEmailRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string Action { get; set; }
        public string LanguageTag { get; set; }

        public UserMfaSendMyMfaEmailRequest()
        {
        }
    }

    // UserMfaDisableMyEmailRequest — Disables 2FA email for the current user
    // POST /iam/v4/public/namespaces/{namespace}/users/me/mfa/email/disable
    public class UserMfaDisableMyEmailRequest
    {
        // Required
        public IamModels.ModelDisableMFARequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public UserMfaDisableMyEmailRequest(IamModels.ModelDisableMFARequest body)
        {
            Body = body;
        }
    }

    // UserMfaEnableMyEmailRequest — Enables 2FA email for the current user
    // POST /iam/v4/public/namespaces/{namespace}/users/me/mfa/email/enable
    public class UserMfaEnableMyEmailRequest
    {
        // Required
        public string Code { get; }

        // Optional
        public string Namespace { get; set; }

        public UserMfaEnableMyEmailRequest(string code)
        {
            Code = code;
        }
    }

    // UserMfaListMyEnabledRequest — Lists 2FA factors enabled for the current user
    // GET /iam/v4/public/namespaces/{namespace}/users/me/mfa/factor
    public class UserMfaListMyEnabledRequest
    {
        // Optional
        public string Namespace { get; set; }

        public UserMfaListMyEnabledRequest()
        {
        }
    }

    // UserMfaSetMyDefaultRequest — Sets the default 2FA factor for the current user
    // POST /iam/v4/public/namespaces/{namespace}/users/me/mfa/factor
    public class UserMfaSetMyDefaultRequest
    {
        // Required
        public string Factor { get; }

        // Optional
        public string Namespace { get; set; }

        public UserMfaSetMyDefaultRequest(string factor)
        {
            Factor = factor;
        }
    }

    // UserMfaGetMyStatusRequest — Retrieves the current user's 2FA status
    // GET /iam/v4/public/namespaces/{namespace}/users/me/mfa/status
    public class UserMfaGetMyStatusRequest
    {
        // Optional
        public string Namespace { get; set; }

        public UserMfaGetMyStatusRequest()
        {
        }
    }


    // UserMfaResource — public-scoped user-mfa operations.
    public class UserMfaResource
    {
        private readonly IAccelByteInstance _sdk;

        public UserMfaResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Disables 2FA authenticator for the current user</summary>
        /// <remarks>
        /// <para>Disables the 2FA authenticator for the current user.</para>
        /// <para>**Note**: `mfaToken` is required when all of the following are true:</para>
        /// <para>- The **SENSITIVE_MFA_AUTH_ENABLED** environment variable is enabled</para>
        /// <para>- **Two-Factor Authentication** is enabled in the client</para>
        /// <para>- The user has already enabled MFA</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // DisableMyAuthenticator — Disables 2FA authenticator for the current user
        // DELETE /iam/v4/public/namespaces/{namespace}/users/me/mfa/authenticator/disable
        public async Task DisableMyAuthenticatorAsync(
            UserMfaDisableMyAuthenticatorRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/iam/v4/public/namespaces/{namespace}/users/me/mfa/authenticator/disable")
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

        /// <summary>Enables 2FA authenticator for the current user</summary>
        /// <remarks>
        /// <para>Enables the 2FA authenticator for the current user.</para>
        /// <para>Prerequisites:</para>
        /// <para>- Generate a secret key or QR code URI using the authenticator key operation</para>
        /// <para>- Scan the QR code or enter the secret key in an authenticator app</para>
        /// <para>- Enter the code shown in the authenticator app</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>code: The time-based one-time password (TOTP) from the authenticator app.</description></item>
        /// </list>
        /// </remarks>
        // EnableMyAuthenticator — Enables 2FA authenticator for the current user
        // POST /iam/v4/public/namespaces/{namespace}/users/me/mfa/authenticator/enable
        public async Task EnableMyAuthenticatorAsync(
            UserMfaEnableMyAuthenticatorRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/public/namespaces/{namespace}/users/me/mfa/authenticator/enable")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithFormParam("code", req.Code)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Generates a secret key for a 3rd-party authenticator app</summary>
        /// <remarks>
        /// <para>Generates a secret key for a 3rd-party authenticator app. A QR code URI is also returned so that clients can generate a QR code image.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GenerateMyAuthenticatorKey — Generates a secret key for a 3rd-party authenticator app
        // POST /iam/v4/public/namespaces/{namespace}/users/me/mfa/authenticator/key
        public async Task<IamModels.ModelAuthenticatorKeyResponse> GenerateMyAuthenticatorKeyAsync(
            UserMfaGenerateMyAuthenticatorKeyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/public/namespaces/{namespace}/users/me/mfa/authenticator/key")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelAuthenticatorKeyResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Disables 2FA backup codes for the current user</summary>
        /// <remarks>
        /// <para>Disables 2FA backup codes for the current user.</para>
        /// <para>**Note**: `mfaToken` is required when all of the following are true:</para>
        /// <para>- The **SENSITIVE_MFA_AUTH_ENABLED** environment variable is enabled</para>
        /// <para>- **Two-Factor Authentication** is enabled in the client</para>
        /// <para>- The user has already enabled MFA</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // DisableMyBackupCodes — Disables 2FA backup codes for the current user
        // DELETE /iam/v4/public/namespaces/{namespace}/users/me/mfa/backupCode/disable
        public async Task DisableMyBackupCodesAsync(
            UserMfaDisableMyBackupCodesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/iam/v4/public/namespaces/{namespace}/users/me/mfa/backupCode/disable")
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

        /// <summary>Retrieves existing backup codes and sends them to the registered email</summary>
        /// <remarks>
        /// <para>Retrieves existing 8-digit backup codes for the current user. Each code is a one-time code and expires after use. The service sends the codes to the linked email address.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>languageTag: Language tag for email notification</description></item>
        /// </list>
        /// </remarks>
        // ListMyBackupCodes — Retrieves existing backup codes and sends them to the registered email
        // GET /iam/v4/public/namespaces/{namespace}/users/me/mfa/backupCodes
        public async Task ListMyBackupCodesAsync(
            UserMfaListMyBackupCodesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v4/public/namespaces/{namespace}/users/me/mfa/backupCodes")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("languageTag", req.LanguageTag)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Generates new backup codes for the current user</summary>
        /// <remarks>
        /// <para>Generates 8-digit backup codes for the current user. Each code is a one-time code and expires after use. The service sends the codes to the linked email address.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>languageTag: Language tag for email notification</description></item>
        /// </list>
        /// </remarks>
        // GenerateMyBackupCodes — Generates new backup codes for the current user
        // POST /iam/v4/public/namespaces/{namespace}/users/me/mfa/backupCodes
        public async Task GenerateMyBackupCodesAsync(
            UserMfaGenerateMyBackupCodesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/public/namespaces/{namespace}/users/me/mfa/backupCodes")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("languageTag", req.LanguageTag)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Enables 2FA backup codes for the current user</summary>
        /// <remarks>
        /// <para>Enables 2FA backup codes for the current user.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>languageTag: Language tag for email notification</description></item>
        /// </list>
        /// </remarks>
        // EnableMyBackupCodes — Enables 2FA backup codes for the current user
        // POST /iam/v4/public/namespaces/{namespace}/users/me/mfa/backupCodes/enable
        public async Task EnableMyBackupCodesAsync(
            UserMfaEnableMyBackupCodesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/public/namespaces/{namespace}/users/me/mfa/backupCodes/enable")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("languageTag", req.LanguageTag)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Verifies a user MFA code and issues an MFA token</summary>
        /// <remarks>
        /// <para>Verifies the user's MFA code and generates an MFA token for the action.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>code: MFA code</description></item>
        /// <item><description>factor: MFA factor</description></item>
        /// </list>
        /// </remarks>
        // VerifyMyChallenge — Verifies a user MFA code and issues an MFA token
        // POST /iam/v4/public/namespaces/{namespace}/users/me/mfa/challenge/verify
        public async Task<IamModels.ModelUserMFATokenResponse> VerifyMyChallengeAsync(
            UserMfaVerifyMyChallengeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/public/namespaces/{namespace}/users/me/mfa/challenge/verify")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithFormParamOptional("code", req.Code)
                .WithFormParamOptional("factor", req.Factor)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelUserMFATokenResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Sends a one-time code to the registered email for MFA</summary>
        /// <remarks>
        /// <para>Sends a one-time code to the registered email address. Supported actions:</para>
        /// <para>- ChangePassword</para>
        /// <para>- DisableMFAEmail</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>action: Sensitive Action</description></item>
        /// <item><description>languageTag: BCP 47 language tag used to localize the email content.</description></item>
        /// </list>
        /// </remarks>
        // SendMyMfaEmail — Sends a one-time code to the registered email for MFA
        // POST /iam/v4/public/namespaces/{namespace}/users/me/mfa/email/code
        public async Task SendMyMfaEmailAsync(
            UserMfaSendMyMfaEmailRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/public/namespaces/{namespace}/users/me/mfa/email/code")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithFormParamOptional("action", req.Action)
                .WithFormParamOptional("languageTag", req.LanguageTag)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Disables 2FA email for the current user</summary>
        /// <remarks>
        /// <para>Disables 2FA email for the current user.</para>
        /// <para>**Note**: `mfaToken` is required when all of the following are true:</para>
        /// <para>- The **SENSITIVE_MFA_AUTH_ENABLED** environment variable is enabled</para>
        /// <para>- **Two-Factor Authentication** is enabled in the client</para>
        /// <para>- The user has already enabled MFA</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // DisableMyEmail — Disables 2FA email for the current user
        // POST /iam/v4/public/namespaces/{namespace}/users/me/mfa/email/disable
        public async Task DisableMyEmailAsync(
            UserMfaDisableMyEmailRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/public/namespaces/{namespace}/users/me/mfa/email/disable")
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

        /// <summary>Enables 2FA email for the current user</summary>
        /// <remarks>
        /// <para>Enables 2FA email for the current user.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>code: The one-time code sent to the registered email address.</description></item>
        /// </list>
        /// </remarks>
        // EnableMyEmail — Enables 2FA email for the current user
        // POST /iam/v4/public/namespaces/{namespace}/users/me/mfa/email/enable
        public async Task EnableMyEmailAsync(
            UserMfaEnableMyEmailRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/public/namespaces/{namespace}/users/me/mfa/email/enable")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithFormParam("code", req.Code)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Lists 2FA factors enabled for the current user</summary>
        /// <remarks>
        /// <para>Returns the 2FA factors currently enabled for the current user.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // ListMyEnabled — Lists 2FA factors enabled for the current user
        // GET /iam/v4/public/namespaces/{namespace}/users/me/mfa/factor
        public async Task<IamModels.ModelEnabledFactorsResponse> ListMyEnabledAsync(
            UserMfaListMyEnabledRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v4/public/namespaces/{namespace}/users/me/mfa/factor")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelEnabledFactorsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Sets the default 2FA factor for the current user</summary>
        /// <remarks>
        /// <para>Sets the specified 2FA factor as the default for the current user.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>factor: The 2FA method to set as default.</description></item>
        /// </list>
        /// </remarks>
        // SetMyDefault — Sets the default 2FA factor for the current user
        // POST /iam/v4/public/namespaces/{namespace}/users/me/mfa/factor
        public async Task SetMyDefaultAsync(
            UserMfaSetMyDefaultRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/public/namespaces/{namespace}/users/me/mfa/factor")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithFormParam("factor", req.Factor)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves the current user's 2FA status</summary>
        /// <remarks>
        /// <para>Returns the 2FA status of the current user.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// </list>
        /// </remarks>
        // GetMyStatus — Retrieves the current user's 2FA status
        // GET /iam/v4/public/namespaces/{namespace}/users/me/mfa/status
        public async Task<IamModels.ModelUserMFAStatusResponse> GetMyStatusAsync(
            UserMfaGetMyStatusRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v4/public/namespaces/{namespace}/users/me/mfa/status")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelUserMFAStatusResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminUserMfaDisableRequest — Disables 2FA for a user
    // DELETE /iam/v4/admin/namespaces/{namespace}/users/{userId}/mfa/disable
    public class AdminUserMfaDisableRequest
    {
        // Required
        public string UserId { get; }
        public IamModels.ModelDisableMFARequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserMfaDisableRequest(string userId, IamModels.ModelDisableMFARequest body)
        {
            UserId = userId;
            Body = body;
        }
    }

    // AdminUserMfaDisableMyAuthenticatorRequest — Disables 2FA authenticator for the current user
    // DELETE /iam/v4/admin/users/me/mfa/authenticator/disable
    public class AdminUserMfaDisableMyAuthenticatorRequest
    {
        // Required
        public IamModels.ModelDisableMFARequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserMfaDisableMyAuthenticatorRequest(IamModels.ModelDisableMFARequest body)
        {
            Body = body;
        }
    }

    // AdminUserMfaEnableMyAuthenticatorRequest — Enables 2FA authenticator for the current user
    // POST /iam/v4/admin/users/me/mfa/authenticator/enable
    public class AdminUserMfaEnableMyAuthenticatorRequest
    {
        // Required
        public string Code { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserMfaEnableMyAuthenticatorRequest(string code)
        {
            Code = code;
        }
    }

    // AdminUserMfaGenerateMyAuthenticatorKeyRequest — Generates a secret key for a 3rd-party authenticator app
    // POST /iam/v4/admin/users/me/mfa/authenticator/key
    public class AdminUserMfaGenerateMyAuthenticatorKeyRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminUserMfaGenerateMyAuthenticatorKeyRequest()
        {
        }
    }

    // AdminUserMfaDisableMyBackupCodesRequest — Disables 2FA backup codes for the current user
    // DELETE /iam/v4/admin/users/me/mfa/backupCode/disable
    public class AdminUserMfaDisableMyBackupCodesRequest
    {
        // Required
        public IamModels.ModelDisableMFARequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserMfaDisableMyBackupCodesRequest(IamModels.ModelDisableMFARequest body)
        {
            Body = body;
        }
    }

    // AdminUserMfaListMyBackupCodesRequest — Retrieves backup codes and sends them to the registered email
    // GET /iam/v4/admin/users/me/mfa/backupCodes
    public class AdminUserMfaListMyBackupCodesRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string LanguageTag { get; set; }

        public AdminUserMfaListMyBackupCodesRequest()
        {
        }
    }

    // AdminUserMfaGenerateMyBackupCodesRequest — Generates backup codes for the current user
    // POST /iam/v4/admin/users/me/mfa/backupCodes
    public class AdminUserMfaGenerateMyBackupCodesRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string LanguageTag { get; set; }

        public AdminUserMfaGenerateMyBackupCodesRequest()
        {
        }
    }

    // AdminUserMfaEnableMyBackupCodesRequest — Enables 2FA backup codes for the current user
    // POST /iam/v4/admin/users/me/mfa/backupCodes/enable
    public class AdminUserMfaEnableMyBackupCodesRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string LanguageTag { get; set; }

        public AdminUserMfaEnableMyBackupCodesRequest()
        {
        }
    }

    // AdminUserMfaVerifyMyChallengeRequest — Verifies a user MFA code and issues an MFA token
    // POST /iam/v4/admin/users/me/mfa/challenge/verify
    public class AdminUserMfaVerifyMyChallengeRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string Code { get; set; }
        public string Factor { get; set; }

        public AdminUserMfaVerifyMyChallengeRequest()
        {
        }
    }

    // AdminUserMfaSendMyMfaEmailRequest — Sends a one-time code to the registered email for MFA
    // POST /iam/v4/admin/users/me/mfa/email/code
    public class AdminUserMfaSendMyMfaEmailRequest
    {
        // Optional
        public string Namespace { get; set; }
        public string Action { get; set; }
        public string LanguageTag { get; set; }

        public AdminUserMfaSendMyMfaEmailRequest()
        {
        }
    }

    // AdminUserMfaDisableMyEmailRequest — Disables 2FA email for the current user
    // POST /iam/v4/admin/users/me/mfa/email/disable
    public class AdminUserMfaDisableMyEmailRequest
    {
        // Required
        public IamModels.ModelDisableMFARequest Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserMfaDisableMyEmailRequest(IamModels.ModelDisableMFARequest body)
        {
            Body = body;
        }
    }

    // AdminUserMfaEnableMyEmailRequest — Enables 2FA email for the current user
    // POST /iam/v4/admin/users/me/mfa/email/enable
    public class AdminUserMfaEnableMyEmailRequest
    {
        // Required
        public string Code { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserMfaEnableMyEmailRequest(string code)
        {
            Code = code;
        }
    }

    // AdminUserMfaListMyEnabledRequest — Lists 2FA factors enabled for the current user
    // GET /iam/v4/admin/users/me/mfa/factor
    public class AdminUserMfaListMyEnabledRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminUserMfaListMyEnabledRequest()
        {
        }
    }

    // AdminUserMfaSetDefaultRequest — Sets the default 2FA factor for the current user
    // POST /iam/v4/admin/users/me/mfa/factor
    public class AdminUserMfaSetDefaultRequest
    {
        // Required
        public string Factor { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminUserMfaSetDefaultRequest(string factor)
        {
            Factor = factor;
        }
    }

    // AdminUserMfaGetMyStatusRequest — Retrieves the current admin user's 2FA status
    // GET /iam/v4/admin/users/me/mfa/status
    public class AdminUserMfaGetMyStatusRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminUserMfaGetMyStatusRequest()
        {
        }
    }


    // AdminUserMfaResource — admin-scoped user-mfa operations.
    public class AdminUserMfaResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminUserMfaResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Disables 2FA for a user</summary>
        /// <remarks>
        /// <para>Disables 2FA for a user. When no factor is given, the operation disables all 2FA methods.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:USER:{userId} [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Game namespace</description></item>
        /// <item><description>userId: AccelByte user ID</description></item>
        /// </list>
        /// </remarks>
        // Disable — Disables 2FA for a user
        // DELETE /iam/v4/admin/namespaces/{namespace}/users/{userId}/mfa/disable
        public async Task DisableAsync(
            AdminUserMfaDisableRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/iam/v4/admin/namespaces/{namespace}/users/{userId}/mfa/disable")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithPathParam("userId", req.UserId)
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Disables 2FA authenticator for the current user</summary>
        /// <remarks>
        /// <para>Disables the 2FA authenticator for the current user.</para>
        /// <para>**Note**: `mfaToken` is required when all of the following are true:</para>
        /// <para>- The **SENSITIVE_MFA_AUTH_ENABLED** environment variable is enabled</para>
        /// <para>- **Two-Factor Authentication** is enabled in the client</para>
        /// <para>- The user has already enabled MFA</para>
        /// </remarks>
        // DisableMyAuthenticator — Disables 2FA authenticator for the current user
        // DELETE /iam/v4/admin/users/me/mfa/authenticator/disable
        public async Task DisableMyAuthenticatorAsync(
            AdminUserMfaDisableMyAuthenticatorRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/iam/v4/admin/users/me/mfa/authenticator/disable")
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Enables 2FA authenticator for the current user</summary>
        /// <remarks>
        /// <para>Enables the 2FA authenticator for the current user.</para>
        /// <para>Prerequisites:</para>
        /// <para>- Generate a secret key or QR code URI using the authenticator key operation</para>
        /// <para>- Scan the QR code or enter the secret key in an authenticator app</para>
        /// <para>- Enter the code shown in the authenticator app</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>code: The time-based one-time password (TOTP) from the authenticator app.</description></item>
        /// </list>
        /// </remarks>
        // EnableMyAuthenticator — Enables 2FA authenticator for the current user
        // POST /iam/v4/admin/users/me/mfa/authenticator/enable
        public async Task EnableMyAuthenticatorAsync(
            AdminUserMfaEnableMyAuthenticatorRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/admin/users/me/mfa/authenticator/enable")
                .WithBearerToken(ct)
                .WithFormParam("code", req.Code)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Generates a secret key for a 3rd-party authenticator app</summary>
        /// <remarks>
        /// <para>Generates a secret key for a 3rd-party authenticator app. A QR code URI is also returned so that clients can generate a QR code image.</para>
        /// </remarks>
        // GenerateMyAuthenticatorKey — Generates a secret key for a 3rd-party authenticator app
        // POST /iam/v4/admin/users/me/mfa/authenticator/key
        public async Task<IamModels.ModelAuthenticatorKeyResponse> GenerateMyAuthenticatorKeyAsync(
            AdminUserMfaGenerateMyAuthenticatorKeyRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/admin/users/me/mfa/authenticator/key")
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelAuthenticatorKeyResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Disables 2FA backup codes for the current user</summary>
        /// <remarks>
        /// <para>Disables 2FA backup codes for the current user.</para>
        /// <para>**Note**: `mfaToken` is required when all of the following are true:</para>
        /// <para>- The **SENSITIVE_MFA_AUTH_ENABLED** environment variable is enabled</para>
        /// <para>- **Two-Factor Authentication** is enabled in the client</para>
        /// <para>- The user has already enabled MFA</para>
        /// </remarks>
        // DisableMyBackupCodes — Disables 2FA backup codes for the current user
        // DELETE /iam/v4/admin/users/me/mfa/backupCode/disable
        public async Task DisableMyBackupCodesAsync(
            AdminUserMfaDisableMyBackupCodesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/iam/v4/admin/users/me/mfa/backupCode/disable")
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves backup codes and sends them to the registered email</summary>
        /// <remarks>
        /// <para>Retrieves 8-digit backup codes for the current user. Each code is a one-time code and expires after use.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>languageTag: Language tag for email notification</description></item>
        /// </list>
        /// </remarks>
        // ListMyBackupCodes — Retrieves backup codes and sends them to the registered email
        // GET /iam/v4/admin/users/me/mfa/backupCodes
        public async Task ListMyBackupCodesAsync(
            AdminUserMfaListMyBackupCodesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v4/admin/users/me/mfa/backupCodes")
                .WithBearerToken(ct)
                .WithQueryParamOptional("languageTag", req.LanguageTag)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Generates backup codes for the current user</summary>
        /// <remarks>
        /// <para>Generates 8-digit backup codes for the current user. Each code is a one-time code and expires after use.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>languageTag: Language tag for email notification</description></item>
        /// </list>
        /// </remarks>
        // GenerateMyBackupCodes — Generates backup codes for the current user
        // POST /iam/v4/admin/users/me/mfa/backupCodes
        public async Task GenerateMyBackupCodesAsync(
            AdminUserMfaGenerateMyBackupCodesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/admin/users/me/mfa/backupCodes")
                .WithBearerToken(ct)
                .WithQueryParamOptional("languageTag", req.LanguageTag)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Enables 2FA backup codes for the current user</summary>
        /// <remarks>
        /// <para>Enables 2FA backup codes for the current user.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>languageTag: Language tag for email notification</description></item>
        /// </list>
        /// </remarks>
        // EnableMyBackupCodes — Enables 2FA backup codes for the current user
        // POST /iam/v4/admin/users/me/mfa/backupCodes/enable
        public async Task EnableMyBackupCodesAsync(
            AdminUserMfaEnableMyBackupCodesRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/admin/users/me/mfa/backupCodes/enable")
                .WithBearerToken(ct)
                .WithQueryParamOptional("languageTag", req.LanguageTag)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Verifies a user MFA code and issues an MFA token</summary>
        /// <remarks>
        /// <para>Verifies the user's MFA code and generates an MFA token.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>code: MFA code</description></item>
        /// <item><description>factor: MFA factor</description></item>
        /// </list>
        /// </remarks>
        // VerifyMyChallenge — Verifies a user MFA code and issues an MFA token
        // POST /iam/v4/admin/users/me/mfa/challenge/verify
        public async Task<IamModels.ModelUserMFATokenResponse> VerifyMyChallengeAsync(
            AdminUserMfaVerifyMyChallengeRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/admin/users/me/mfa/challenge/verify")
                .WithBearerToken(ct)
                .WithFormParamOptional("code", req.Code)
                .WithFormParamOptional("factor", req.Factor)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelUserMFATokenResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Sends a one-time code to the registered email for MFA</summary>
        /// <remarks>
        /// <para>Sends a one-time code to the registered email address. Supported actions:</para>
        /// <para>- ChangePassword</para>
        /// <para>- DisableMFAEmail</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>action: Sensitive Action</description></item>
        /// <item><description>languageTag: BCP 47 language tag used to localize the email content.</description></item>
        /// </list>
        /// </remarks>
        // SendMyMfaEmail — Sends a one-time code to the registered email for MFA
        // POST /iam/v4/admin/users/me/mfa/email/code
        public async Task SendMyMfaEmailAsync(
            AdminUserMfaSendMyMfaEmailRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/admin/users/me/mfa/email/code")
                .WithBearerToken(ct)
                .WithFormParamOptional("action", req.Action)
                .WithFormParamOptional("languageTag", req.LanguageTag)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Disables 2FA email for the current user</summary>
        /// <remarks>
        /// <para>Disables 2FA email for the current user.</para>
        /// <para>**Note**: `mfaToken` is required when all of the following are true:</para>
        /// <para>- The **SENSITIVE_MFA_AUTH_ENABLED** environment variable is enabled</para>
        /// <para>- **Two-Factor Authentication** is enabled in the client</para>
        /// <para>- The user has already enabled MFA</para>
        /// </remarks>
        // DisableMyEmail — Disables 2FA email for the current user
        // POST /iam/v4/admin/users/me/mfa/email/disable
        public async Task DisableMyEmailAsync(
            AdminUserMfaDisableMyEmailRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/admin/users/me/mfa/email/disable")
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Enables 2FA email for the current user</summary>
        /// <remarks>
        /// <para>Enables 2FA email for the current user.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>code: The one-time code sent to the registered email address.</description></item>
        /// </list>
        /// </remarks>
        // EnableMyEmail — Enables 2FA email for the current user
        // POST /iam/v4/admin/users/me/mfa/email/enable
        public async Task EnableMyEmailAsync(
            AdminUserMfaEnableMyEmailRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/admin/users/me/mfa/email/enable")
                .WithBearerToken(ct)
                .WithFormParam("code", req.Code)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Lists 2FA factors enabled for the current user</summary>
        /// <remarks>
        /// <para>Returns the 2FA factors currently enabled for the current user.</para>
        /// </remarks>
        // ListMyEnabled — Lists 2FA factors enabled for the current user
        // GET /iam/v4/admin/users/me/mfa/factor
        public async Task<IamModels.ModelEnabledFactorsResponse> ListMyEnabledAsync(
            AdminUserMfaListMyEnabledRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v4/admin/users/me/mfa/factor")
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelEnabledFactorsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Sets the default 2FA factor for the current user</summary>
        /// <remarks>
        /// <para>Sets the specified 2FA factor as the default for the current user.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>factor: Method</description></item>
        /// </list>
        /// </remarks>
        // SetDefault — Sets the default 2FA factor for the current user
        // POST /iam/v4/admin/users/me/mfa/factor
        public async Task SetDefaultAsync(
            AdminUserMfaSetDefaultRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v4/admin/users/me/mfa/factor")
                .WithBearerToken(ct)
                .WithFormParam("factor", req.Factor)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Retrieves the current admin user's 2FA status</summary>
        /// <remarks>
        /// <para>Returns the 2FA status of the current user.</para>
        /// </remarks>
        // GetMyStatus — Retrieves the current admin user's 2FA status
        // GET /iam/v4/admin/users/me/mfa/status
        public async Task<IamModels.ModelUserMFAStatusResponse> GetMyStatusAsync(
            AdminUserMfaGetMyStatusRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v4/admin/users/me/mfa/status")
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelUserMFAStatusResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }
}