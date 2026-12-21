// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Handwritten entry point for IAM — NOT generated.
using AccelByte.SDK;
using AccelByte.SDK.Services.Iam;

namespace AccelByte.SDK.Services.IAM
{
    /// <summary>
    /// Entry point for all IAM service operations. Obtain via <c>sdk.IAM()</c>.
    /// </summary>
    /// <example>
    /// <code>
    /// await sdk.IAM().OAuth2().LoginWithEmailAsync(email, password, ct: ct);
    /// sdk.IAM().Users().SearchAsync(req, ct);
    /// sdk.IAM().Admin().Users().SearchUserAsync(req, ct);
    /// </code>
    /// </example>
    public class IamAccessor
    {
        private readonly AccelByteInstance sdk;

        /// <summary>Creates an accessor over <paramref name="sdk"/>. Usually obtained through <c>sdk.IAM()</c> instead.</summary>
        /// <param name="sdk">The SDK instance the accessor works on.</param>
        public IamAccessor(AccelByteInstance sdk)
        {
            this.sdk = sdk;
        }

        /// <summary>Returns the login/logout service that validates tokens and stores them in the credential manager.</summary>
        /// <returns>A new <see cref="OAuth2Service"/> over the same instance.</returns>
        public OAuth2Service OAuth2() => new OAuth2Service(sdk);

        /// <summary>Returns a token validator over the IAM and Basic services behind this instance. See <see cref="IamTokenValidator"/>.</summary>
        /// <param name="options">Validator options; null means the defaults.</param>
        public IamTokenValidator TokenValidator(AccelByte.SDK.Auth.TokenValidatorOptions options = null)
            => IamTokenValidator.Create(sdk, options);

        /// <summary>Returns the generated <c>UsersResource</c> (user-scoped IAM endpoints).</summary>
        public UsersResource Users() => new UsersResource(sdk);
        /// <summary>Returns the generated <c>CountriesResource</c> (non-admin countries endpoints).</summary>
        public CountriesResource Countries() => new CountriesResource(sdk);
        /// <summary>Returns the generated <c>RolesResource</c> (non-admin roles endpoints).</summary>
        public RolesResource Roles() => new RolesResource(sdk);
        /// <summary>
        /// Returns the generated <c>Oauth2Resource</c>, the raw OAuth2 endpoints.
        /// Calls through it do not validate or store tokens; use <see cref="OAuth2"/> to log in.
        /// </summary>
        public Oauth2Resource RawOauth2() => new Oauth2Resource(sdk);

        /// <summary>Returns the accessor for the admin IAM endpoints.</summary>
        public IamAdminAccessor Admin() => new IamAdminAccessor(sdk);
    }

    /// <summary>Accessor for the admin IAM endpoints. Obtain via <c>sdk.IAM().Admin()</c>.</summary>
    public class IamAdminAccessor
    {
        private readonly AccelByteInstance sdk;

        /// <summary>Creates an admin accessor over <paramref name="sdk"/>. Usually obtained through <c>sdk.IAM().Admin()</c> instead.</summary>
        /// <param name="sdk">The SDK instance the accessor works on.</param>
        public IamAdminAccessor(AccelByteInstance sdk)
        {
            this.sdk = sdk;
        }

        /// <summary>Returns the generated <c>AdminUsersResource</c>.</summary>
        public AdminUsersResource Users() => new AdminUsersResource(sdk);
        /// <summary>Returns the generated <c>AdminCountriesResource</c>.</summary>
        public AdminCountriesResource Countries() => new AdminCountriesResource(sdk);
        /// <summary>Returns the generated <c>AdminBansResource</c>.</summary>
        public AdminBansResource Bans() => new AdminBansResource(sdk);
        /// <summary>Returns the generated <c>AdminRolesResource</c>.</summary>
        public AdminRolesResource Roles() => new AdminRolesResource(sdk);
        /// <summary>Returns the generated <c>AdminAllowListResource</c>.</summary>
        public AdminAllowListResource Allowlist() => new AdminAllowListResource(sdk);
    }
}
