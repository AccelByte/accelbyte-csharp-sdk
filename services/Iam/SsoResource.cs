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




    // SsoAuthenticateWithSamlRequest — Authenticates a user via a SAML platform
    // POST /iam/v3/sso/saml/platforms/{platformId}/authenticate
    public class SsoAuthenticateWithSamlRequest
    {
        // Required
        public string PlatformId { get; }
        public string State { get; }

        // Optional
        public string Namespace { get; set; }
        public string Code { get; set; }
        public string Error { get; set; }

        public SsoAuthenticateWithSamlRequest(string platformId, string state)
        {
            PlatformId = platformId;
            State = state;
        }
    }

    // SsoLoginClientRequest — Starts an SSO login for a platform client.
    // GET /iam/v3/sso/{platformId}
    public class SsoLoginClientRequest
    {
        // Required
        public string PlatformId { get; }

        // Optional
        public string Namespace { get; set; }
        public string Payload { get; set; }

        public SsoLoginClientRequest(string platformId)
        {
            PlatformId = platformId;
        }
    }

    // SsoLogoutClientRequest — Logs out from an SSO platform session
    // POST /iam/v3/sso/{platformId}/logout
    public class SsoLogoutClientRequest
    {
        // Required
        public string PlatformId { get; }

        // Optional
        public string Namespace { get; set; }

        public SsoLogoutClientRequest(string platformId)
        {
            PlatformId = platformId;
        }
    }


    // SsoResource — public-scoped sso operations.
    public class SsoResource
    {
        private readonly IAccelByteInstance _sdk;

        public SsoResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Authenticates a user via a SAML platform</summary>
        /// <remarks>
        /// <para>Authenticates a user via a SAML platform. Deactivated or login-banned users cannot log in.</para>
        /// <para>## Supported platforms:</para>
        /// <para>- **azure**</para>
        /// <para>	Microsoft login page will redirect to this operation after login success</para>
        /// <para>as defined in the SAML authentication request.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// <item><description>code: The authorization code from 3rd party OAuth server</description></item>
        /// <item><description>error: The error message from Identity Provider (IdP)</description></item>
        /// <item><description>state: State value containing the authorization request ID, used to match this callback to the original authorization request.</description></item>
        /// </list>
        /// </remarks>
        // AuthenticateWithSaml — Authenticates a user via a SAML platform
        // POST /iam/v3/sso/saml/platforms/{platformId}/authenticate
        public async Task<string> AuthenticateWithSamlAsync(
            SsoAuthenticateWithSamlRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/sso/saml/platforms/{platformId}/authenticate")
                .WithPathParam("platformId", req.PlatformId)
                .WithBearerToken(ct)
                .WithQueryParam("state", req.State)
                .WithQueryParamOptional("code", req.Code)
                .WithQueryParamOptional("error", req.Error)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            var locs = resp.Headers.ContainsKey("Location") ? resp.Headers["Location"] : null;
return locs != null && locs.Count > 0 ? locs[0] : "";
        }

        /// <summary>Starts an SSO login for a platform client.</summary>
        /// <remarks>
        /// <para>Starts the SSO login flow for the specified platform.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// <item><description>payload: Key-value data received from the SSO client, URL-escaped.</description></item>
        /// </list>
        /// </remarks>
        // LoginClient — Starts an SSO login for a platform client.
        // GET /iam/v3/sso/{platformId}
        public async Task LoginClientAsync(
            SsoLoginClientRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/sso/{platformId}")
                .WithPathParam("platformId", req.PlatformId)
                .WithBearerToken(ct)
                .WithQueryParamOptional("payload", req.Payload)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Logs out from an SSO platform session</summary>
        /// <remarks>
        /// <para>Logout user's session on platform that logged in using SSO.</para>
        /// <para>Supported platforms:</para>
        /// <para>- discourse</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>platformId: Third-party platform identifier</description></item>
        /// </list>
        /// </remarks>
        // LogoutClient — Logs out from an SSO platform session
        // POST /iam/v3/sso/{platformId}/logout
        public async Task LogoutClientAsync(
            SsoLogoutClientRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Post(_sdk.Config.BaseURL() + "/iam/v3/sso/{platformId}/logout")
                .WithPathParam("platformId", req.PlatformId)
                .WithBearerToken(ct)
                .WithJSONBody(new { })
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

    }

}