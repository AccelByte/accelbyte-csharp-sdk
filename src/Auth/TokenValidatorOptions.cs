// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Collections.Generic;

namespace AccelByte.SDK.Auth
{
    /// <summary>What happens when a provider fails and no cached value younger than TTL + stale grace exists.</summary>
    public enum FailurePolicy
    {
        /// <summary>The result is Unavailable (default).</summary>
        FailClosed,
        /// <summary>The revocation check is skipped; a failed role or namespace-context lookup still never grants.</summary>
        FailOpen,
    }

    /// <summary>Configuration of a <see cref="TokenValidator"/>. Non-positive durations select the defaults.</summary>
    public sealed class TokenValidatorOptions
    {
        public static readonly TimeSpan DefaultRevocationTtl = TimeSpan.FromSeconds(300);
        public static readonly TimeSpan DefaultRolePermissionTtl = TimeSpan.FromSeconds(3600);
        public static readonly TimeSpan DefaultNamespaceContextTtl = TimeSpan.FromSeconds(3600);
        public static readonly TimeSpan DefaultStaleGrace = TimeSpan.FromSeconds(600);
        public static readonly TimeSpan DefaultFetchTimeout = TimeSpan.FromSeconds(30);

        /// <summary>Exact match against iss when non-empty.</summary>
        public string ExpectedIssuer { get; set; } = "";
        /// <summary>Must equal or be contained in the aud claim when non-empty.</summary>
        public string ExpectedAudience { get; set; } = "";
        public TimeSpan RevocationTtl { get; set; } = DefaultRevocationTtl;
        public TimeSpan RolePermissionTtl { get; set; } = DefaultRolePermissionTtl;
        public TimeSpan NamespaceContextTtl { get; set; } = DefaultNamespaceContextTtl;
        /// <summary>How long past its TTL a cached value may still be served while its refresh fails (age since the last successful fetch below TTL + StaleGrace).</summary>
        public TimeSpan StaleGrace { get; set; } = DefaultStaleGrace;
        /// <summary>Bounds every provider fetch, independent of any caller.</summary>
        public TimeSpan FetchTimeout { get; set; } = DefaultFetchTimeout;
        public FailurePolicy FailurePolicy { get; set; } = FailurePolicy.FailClosed;
        /// <summary>
        /// Rejects a token whose payload has no <c>permissions</c> claim (a null value is allowed). IAM omits the claim on
        /// refresh and ID tokens and always includes it on access tokens, so enabling this keeps those tokens from being
        /// accepted as access tokens. Default false; backend-agnostic. The IAM wrapper (<c>IamTokenValidator.Create</c>)
        /// enables it.
        /// </summary>
        public bool RequirePermissionsClaim { get; set; } = false;
        /// <summary>Time source for cache TTL and stale grace only; null means system UTC.</summary>
        public Func<DateTimeOffset> Clock { get; set; }
    }

    /// <summary>Per-call options of <see cref="TokenValidator.ValidateAsync"/>.</summary>
    public sealed class ValidateOptions
    {
        /// <summary>When set with a non-empty resource, must be held by the token.</summary>
        public Permission Permission { get; set; }
        /// <summary>Namespace of the server doing the check: compared with extend_namespace and substituted for {namespace} in the requested resource; "" = unset.</summary>
        public string Namespace { get => ns; set => ns = value ?? ""; }
        private string ns = "";
        /// <summary>Only substituted for {userId} in the requested resource; "" = unset.</summary>
        public string UserId { get => userId; set => userId = value ?? ""; }
        private string userId = "";
        /// <summary>Handed to the providers in <see cref="ProviderContext.AdditionalHeaders"/>.</summary>
        public IReadOnlyDictionary<string, string> AdditionalHeaders { get; set; }
    }

    /// <summary>Context handed to every provider call.</summary>
    public sealed class ProviderContext
    {
        public static readonly ProviderContext Empty = new ProviderContext(null);

        /// <summary>Headers (for example trace propagation) a provider should add to its requests; never null.</summary>
        public IReadOnlyDictionary<string, string> AdditionalHeaders { get; }

        public ProviderContext(IReadOnlyDictionary<string, string> additionalHeaders)
        {
            var d = new Dictionary<string, string>();
            if (additionalHeaders != null)
                foreach (var kv in additionalHeaders) d[kv.Key] = kv.Value;
            AdditionalHeaders = d;
        }
    }

    /// <summary>The data sources of a <see cref="TokenValidator"/>. Revocation is always required; roles and namespace contexts only when a permission is requested.</summary>
    public sealed class Providers
    {
        public IRevocationListProvider Revocation { get; }
        public IRolePermissionProvider Roles { get; }
        public INamespaceContextProvider NamespaceContexts { get; }

        public Providers(IRevocationListProvider revocation, IRolePermissionProvider roles, INamespaceContextProvider namespaceContexts)
        {
            Revocation = revocation;
            Roles = roles;
            NamespaceContexts = namespaceContexts;
        }
    }
}
