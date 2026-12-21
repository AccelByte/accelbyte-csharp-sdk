// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System.Collections.Generic;
using System.Threading.Tasks;
using AccelByte.SDK;
using MatchmakingModels = AccelByte.SDK.Services.Matchmaking.Models;

namespace AccelByte.SDK.Services.Matchmaking
{




    public class Matchmaking : IAccelByteService
    {
        private readonly IAccelByteInstance _sdk;

        // Use the sdk.Matchmaking() extension method to obtain an instance.
        internal Matchmaking(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public MatchmakingConfigAccessor Config
        {
            get { return new MatchmakingConfigAccessor(_sdk); }
        }

        public MatchmakingFeatureFlagsAccessor FeatureFlags
        {
            get { return new MatchmakingFeatureFlagsAccessor(_sdk); }
        }

        public MatchmakingXrayConfigAccessor XrayConfig
        {
            get { return new MatchmakingXrayConfigAccessor(_sdk); }
        }

        public MatchmakingBackfillAccessor Backfill
        {
            get { return new MatchmakingBackfillAccessor(_sdk); }
        }

        public MatchmakingMatchFunctionsAccessor MatchFunctions
        {
            get { return new MatchmakingMatchFunctionsAccessor(_sdk); }
        }

        public MatchmakingMatchPoolsAccessor MatchPools
        {
            get { return new MatchmakingMatchPoolsAccessor(_sdk); }
        }

        public MatchmakingMatchTicketsAccessor MatchTickets
        {
            get { return new MatchmakingMatchTicketsAccessor(_sdk); }
        }

        public MatchmakingRuleSetsAccessor RuleSets
        {
            get { return new MatchmakingRuleSetsAccessor(_sdk); }
        }

    }


    public class MatchmakingConfigAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal MatchmakingConfigAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public MatchmakingConfigAdminAccessor Admin
        {
            get { return new MatchmakingConfigAdminAccessor(_sdk); }
        }

        public Task GetVersionAsync(
            ConfigGetVersionRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ConfigResource(_sdk).GetVersionAsync(req, ct);
        }

    }

    public class MatchmakingConfigAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal MatchmakingConfigAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<MatchmakingModels.LogconfigConfiguration> GetLogAsync(
            AdminConfigGetLogRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).GetLogAsync(req, ct);
        }

        public Task<MatchmakingModels.LogconfigConfiguration> UpdateLogAsync(
            AdminConfigUpdateLogRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).UpdateLogAsync(req, ct);
        }

        public Task<MatchmakingModels.ApiNamespaceConfigList> ListAsync(
            AdminConfigListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).ListAsync(req, ct);
        }

        public Task<MatchmakingModels.ConfigmodelsNamespaceConfig> GetAsync(
            AdminConfigGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).GetAsync(req, ct);
        }

        public Task<MatchmakingModels.ConfigmodelsNamespaceConfig> UpdateAsync(
            AdminConfigUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).UpdateAsync(req, ct);
        }

        public Task<MatchmakingModels.ApiListEnvironmentVariablesResponse> ListEnvironmentVariablesAsync(
            AdminConfigListEnvironmentVariablesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).ListEnvironmentVariablesAsync(req, ct);
        }

    }


    public class MatchmakingFeatureFlagsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal MatchmakingFeatureFlagsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public MatchmakingFeatureFlagsAdminAccessor Admin
        {
            get { return new MatchmakingFeatureFlagsAdminAccessor(_sdk); }
        }

    }

    public class MatchmakingFeatureFlagsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal MatchmakingFeatureFlagsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<MatchmakingModels.ModelsPlayFeatureFlag> GetAsync(
            AdminFeatureFlagsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminFeatureFlagsResource(_sdk).GetAsync(req, ct);
        }

        public Task<MatchmakingModels.ModelsPlayFeatureFlag> UpdateAsync(
            AdminFeatureFlagsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminFeatureFlagsResource(_sdk).UpdateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminFeatureFlagsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminFeatureFlagsResource(_sdk).DeleteAsync(req, ct);
        }

    }


    public class MatchmakingXrayConfigAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal MatchmakingXrayConfigAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public MatchmakingXrayConfigAdminAccessor Admin
        {
            get { return new MatchmakingXrayConfigAdminAccessor(_sdk); }
        }

    }

    public class MatchmakingXrayConfigAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal MatchmakingXrayConfigAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<MatchmakingModels.ModelsXRayConfigHttpResponse> GetAsync(
            AdminXrayConfigGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminXrayConfigResource(_sdk).GetAsync(req, ct);
        }

        public Task UpdateAsync(
            AdminXrayConfigUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminXrayConfigResource(_sdk).UpdateAsync(req, ct);
        }

    }


    public class MatchmakingBackfillAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal MatchmakingBackfillAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public MatchmakingBackfillAdminAccessor Admin
        {
            get { return new MatchmakingBackfillAdminAccessor(_sdk); }
        }

        public Task<MatchmakingModels.ApiBackfillCreateResponse> CreateAsync(
            BackfillCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new BackfillResource(_sdk).CreateAsync(req, ct);
        }

        public Task<MatchmakingModels.ApiBackfillProposalResponse> GetProposalAsync(
            BackfillGetProposalRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new BackfillResource(_sdk).GetProposalAsync(req, ct);
        }

        public Task<MatchmakingModels.ApiBackfillGetResponse> GetAsync(
            BackfillGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new BackfillResource(_sdk).GetAsync(req, ct);
        }

        public Task DeleteAsync(
            BackfillDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new BackfillResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<MatchmakingModels.ModelsGameSession> AcceptAsync(
            BackfillAcceptRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new BackfillResource(_sdk).AcceptAsync(req, ct);
        }

        public Task RejectAsync(
            BackfillRejectRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new BackfillResource(_sdk).RejectAsync(req, ct);
        }

    }

    public class MatchmakingBackfillAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal MatchmakingBackfillAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<MatchmakingModels.ApiListBackfillQueryResponse> SearchAsync(
            AdminBackfillSearchRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminBackfillResource(_sdk).SearchAsync(req, ct);
        }

    }


    public class MatchmakingMatchFunctionsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal MatchmakingMatchFunctionsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public MatchmakingMatchFunctionsAdminAccessor Admin
        {
            get { return new MatchmakingMatchFunctionsAdminAccessor(_sdk); }
        }

    }

    public class MatchmakingMatchFunctionsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal MatchmakingMatchFunctionsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<MatchmakingModels.ApiListMatchFunctionsResponse> ListAsync(
            AdminMatchFunctionsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminMatchFunctionsResource(_sdk).ListAsync(req, ct);
        }

        public Task CreateAsync(
            AdminMatchFunctionsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminMatchFunctionsResource(_sdk).CreateAsync(req, ct);
        }

        public Task<MatchmakingModels.ApiMatchFunctionConfig> GetAsync(
            AdminMatchFunctionsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminMatchFunctionsResource(_sdk).GetAsync(req, ct);
        }

        public Task<MatchmakingModels.ApiMatchFunctionConfig> UpdateAsync(
            AdminMatchFunctionsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminMatchFunctionsResource(_sdk).UpdateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminMatchFunctionsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminMatchFunctionsResource(_sdk).DeleteAsync(req, ct);
        }

    }


    public class MatchmakingMatchPoolsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal MatchmakingMatchPoolsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public MatchmakingMatchPoolsAdminAccessor Admin
        {
            get { return new MatchmakingMatchPoolsAdminAccessor(_sdk); }
        }

        public Task<MatchmakingModels.ApiTicketMetricResultRecord> GetMetricAsync(
            MatchPoolsGetMetricRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new MatchPoolsResource(_sdk).GetMetricAsync(req, ct);
        }

        public Task<MatchmakingModels.ApiPlayerMetricRecord> GetUserMetricAsync(
            MatchPoolsGetUserMetricRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new MatchPoolsResource(_sdk).GetUserMetricAsync(req, ct);
        }

    }

    public class MatchmakingMatchPoolsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal MatchmakingMatchPoolsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<MatchmakingModels.ApiListMatchPoolsResponse> ListAsync(
            AdminMatchPoolsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminMatchPoolsResource(_sdk).ListAsync(req, ct);
        }

        public Task CreateAsync(
            AdminMatchPoolsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminMatchPoolsResource(_sdk).CreateAsync(req, ct);
        }

        public Task<MatchmakingModels.ApiMatchPool> GetAsync(
            AdminMatchPoolsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminMatchPoolsResource(_sdk).GetAsync(req, ct);
        }

        public Task<MatchmakingModels.ApiMatchPool> UpdateAsync(
            AdminMatchPoolsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminMatchPoolsResource(_sdk).UpdateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminMatchPoolsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminMatchPoolsResource(_sdk).DeleteAsync(req, ct);
        }

        public Task CreateErrorMetricAsync(
            AdminMatchPoolsCreateErrorMetricRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminMatchPoolsResource(_sdk).CreateErrorMetricAsync(req, ct);
        }

        public Task<MatchmakingModels.ApiPlayerMetricRecord> GetUserMetricAsync(
            AdminMatchPoolsGetUserMetricRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminMatchPoolsResource(_sdk).GetUserMetricAsync(req, ct);
        }

        public Task<MatchmakingModels.ApiListMatchPoolTicketsResponse> ListTicketsAsync(
            AdminMatchPoolsListTicketsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminMatchPoolsResource(_sdk).ListTicketsAsync(req, ct);
        }

    }


    public class MatchmakingMatchTicketsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal MatchmakingMatchTicketsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<MatchmakingModels.ApiMatchTicketResponse> CreateAsync(
            MatchTicketsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new MatchTicketsResource(_sdk).CreateAsync(req, ct);
        }

        public Task<MatchmakingModels.ApiMatchTicketStatuses> GetMyAsync(
            MatchTicketsGetMyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new MatchTicketsResource(_sdk).GetMyAsync(req, ct);
        }

        public Task<MatchmakingModels.ApiMatchTicketStatus> GetAsync(
            MatchTicketsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new MatchTicketsResource(_sdk).GetAsync(req, ct);
        }

        public Task DeleteAsync(
            MatchTicketsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new MatchTicketsResource(_sdk).DeleteAsync(req, ct);
        }

    }


    public class MatchmakingRuleSetsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal MatchmakingRuleSetsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public MatchmakingRuleSetsAdminAccessor Admin
        {
            get { return new MatchmakingRuleSetsAdminAccessor(_sdk); }
        }

    }

    public class MatchmakingRuleSetsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal MatchmakingRuleSetsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<MatchmakingModels.ApiListRuleSetsResponse> ListAsync(
            AdminRuleSetsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRuleSetsResource(_sdk).ListAsync(req, ct);
        }

        public Task CreateAsync(
            AdminRuleSetsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRuleSetsResource(_sdk).CreateAsync(req, ct);
        }

        public Task<MatchmakingModels.ApiRuleSetPayload> GetAsync(
            AdminRuleSetsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRuleSetsResource(_sdk).GetAsync(req, ct);
        }

        public Task<MatchmakingModels.ApiRuleSetPayload> UpdateAsync(
            AdminRuleSetsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRuleSetsResource(_sdk).UpdateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminRuleSetsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRuleSetsResource(_sdk).DeleteAsync(req, ct);
        }

    }


    public static class MatchmakingExtensions
    {
        public static Matchmaking Matchmaking(this IAccelByteInstance sdk)
        {
            sdk.RegisterService<Matchmaking>((s) => new Matchmaking(s));
            return sdk.Get<Matchmaking>();
        }
    }
}