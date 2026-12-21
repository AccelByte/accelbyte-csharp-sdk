// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Extension methods that add wrapper-level service accessors to AccelByteInstance.
// Scope: IAM + Foundations module (IAM, Basic, LoginQueue, GameTelemetry, Legal, GDPR, Reporting, CSM).
// Other modules to be added as their services are generated.
//
// Layer dependency: Wrappers → Core (src/). No reverse dependency.
using AccelByte.SDK.Services.IAM;

namespace AccelByte.SDK
{
    /// <summary>Extension methods that add wrapper-level service accessors to <see cref="AccelByteInstance"/>.</summary>
    public static class AccelByteInstanceExtensions
    {
        /// <summary>
        /// Returns the IAM service accessor for this instance. <c>OAuth2()</c> is the only accessor method that writes to <c>ICredentialManager</c>.
        /// </summary>
        /// <param name="sdk">The SDK instance the accessor works on.</param>
        /// <returns>A new <see cref="IamAccessor"/> over <paramref name="sdk"/>.</returns>
        /// <example>
        /// <code>await sdk.IAM().OAuth2().LoginWithEmailAsync(email, password);</code>
        /// </example>
        public static IamAccessor IAM(this AccelByteInstance sdk)
            => new IamAccessor(sdk);
    }
}
