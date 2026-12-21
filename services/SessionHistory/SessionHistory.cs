// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System.Collections.Generic;
using System.Threading.Tasks;
using AccelByte.SDK;
using SessionHistoryModels = AccelByte.SDK.Services.SessionHistory.Models;

namespace AccelByte.SDK.Services.SessionHistory
{




    public class SessionHistory : IAccelByteService
    {
        private readonly IAccelByteInstance _sdk;

        // Use the sdk.SessionHistory() extension method to obtain an instance.
        internal SessionHistory(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public SessionHistoryConfigAccessor Config
        {
            get { return new SessionHistoryConfigAccessor(_sdk); }
        }

        public SessionHistoryGameSessionsAccessor GameSessions
        {
            get { return new SessionHistoryGameSessionsAccessor(_sdk); }
        }

        public SessionHistoryMatchmakingHistoriesAccessor MatchmakingHistories
        {
            get { return new SessionHistoryMatchmakingHistoriesAccessor(_sdk); }
        }

        public SessionHistoryPartiesAccessor Parties
        {
            get { return new SessionHistoryPartiesAccessor(_sdk); }
        }

        public SessionHistoryTicketsAccessor Tickets
        {
            get { return new SessionHistoryTicketsAccessor(_sdk); }
        }

        public SessionHistoryXrayMatchPoolsAccessor XrayMatchPools
        {
            get { return new SessionHistoryXrayMatchPoolsAccessor(_sdk); }
        }

        public SessionHistoryXrayMatchesAccessor XrayMatches
        {
            get { return new SessionHistoryXrayMatchesAccessor(_sdk); }
        }

        public SessionHistoryXrayMetricsAccessor XrayMetrics
        {
            get { return new SessionHistoryXrayMetricsAccessor(_sdk); }
        }

        public SessionHistoryXrayTicketsAccessor XrayTickets
        {
            get { return new SessionHistoryXrayTicketsAccessor(_sdk); }
        }

    }


    public class SessionHistoryConfigAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SessionHistoryConfigAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public SessionHistoryConfigAdminAccessor Admin
        {
            get { return new SessionHistoryConfigAdminAccessor(_sdk); }
        }

    }

    public class SessionHistoryConfigAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SessionHistoryConfigAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<SessionHistoryModels.EnvconfigConfiguration> GetEnvAsync(
            AdminConfigGetEnvRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).GetEnvAsync(req, ct);
        }

        public Task<SessionHistoryModels.EnvconfigConfiguration> UpdateEnvAsync(
            AdminConfigUpdateEnvRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).UpdateEnvAsync(req, ct);
        }

        public Task<SessionHistoryModels.LogconfigConfiguration> GetLogAsync(
            AdminConfigGetLogRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).GetLogAsync(req, ct);
        }

        public Task<SessionHistoryModels.LogconfigConfiguration> UpdateLogAsync(
            AdminConfigUpdateLogRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).UpdateLogAsync(req, ct);
        }

    }


    public class SessionHistoryGameSessionsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SessionHistoryGameSessionsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public SessionHistoryGameSessionsAdminAccessor Admin
        {
            get { return new SessionHistoryGameSessionsAdminAccessor(_sdk); }
        }

        public Task<SessionHistoryModels.ApimodelsGameSessionDetailQueryResponse> ListMyAsync(
            GameSessionsListMyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new GameSessionsResource(_sdk).ListMyAsync(req, ct);
        }

    }

    public class SessionHistoryGameSessionsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SessionHistoryGameSessionsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<SessionHistoryModels.ApimodelsGameSessionDetailQueryResponse> ListAsync(
            AdminGameSessionsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGameSessionsResource(_sdk).ListAsync(req, ct);
        }

        public Task<SessionHistoryModels.ApimodelsGameSessionDetail> GetAsync(
            AdminGameSessionsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminGameSessionsResource(_sdk).GetAsync(req, ct);
        }

    }


    public class SessionHistoryMatchmakingHistoriesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SessionHistoryMatchmakingHistoriesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public SessionHistoryMatchmakingHistoriesAdminAccessor Admin
        {
            get { return new SessionHistoryMatchmakingHistoriesAdminAccessor(_sdk); }
        }

    }

    public class SessionHistoryMatchmakingHistoriesAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SessionHistoryMatchmakingHistoriesAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<SessionHistoryModels.ApimodelsMatchmakingDetailQueryResponse> ListAsync(
            AdminMatchmakingHistoriesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminMatchmakingHistoriesResource(_sdk).ListAsync(req, ct);
        }

        public Task<SessionHistoryModels.ApimodelsMatchmakingDetail> GetBySessionIdAsync(
            AdminMatchmakingHistoriesGetBySessionIdRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminMatchmakingHistoriesResource(_sdk).GetBySessionIdAsync(req, ct);
        }

        public Task<SessionHistoryModels.ApimodelsMatchmakingDetail> GetByTicketIdAsync(
            AdminMatchmakingHistoriesGetByTicketIdRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminMatchmakingHistoriesResource(_sdk).GetByTicketIdAsync(req, ct);
        }

    }


    public class SessionHistoryPartiesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SessionHistoryPartiesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public SessionHistoryPartiesAdminAccessor Admin
        {
            get { return new SessionHistoryPartiesAdminAccessor(_sdk); }
        }

    }

    public class SessionHistoryPartiesAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SessionHistoryPartiesAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<SessionHistoryModels.ApimodelsPartyDetailQueryResponse> ListAsync(
            AdminPartiesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPartiesResource(_sdk).ListAsync(req, ct);
        }

        public Task<SessionHistoryModels.ApimodelsPartyDetail> GetAsync(
            AdminPartiesGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPartiesResource(_sdk).GetAsync(req, ct);
        }

    }


    public class SessionHistoryTicketsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SessionHistoryTicketsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public SessionHistoryTicketsAdminAccessor Admin
        {
            get { return new SessionHistoryTicketsAdminAccessor(_sdk); }
        }

    }

    public class SessionHistoryTicketsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SessionHistoryTicketsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<SessionHistoryModels.ApimodelsTicketDetailQueryResponse> ListAsync(
            AdminTicketsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTicketsResource(_sdk).ListAsync(req, ct);
        }

        public Task<SessionHistoryModels.ApimodelsTicketObservabilityDetail> GetAsync(
            AdminTicketsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTicketsResource(_sdk).GetAsync(req, ct);
        }

    }


    public class SessionHistoryXrayMatchPoolsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SessionHistoryXrayMatchPoolsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public SessionHistoryXrayMatchPoolsAdminAccessor Admin
        {
            get { return new SessionHistoryXrayMatchPoolsAdminAccessor(_sdk); }
        }

    }

    public class SessionHistoryXrayMatchPoolsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SessionHistoryXrayMatchPoolsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<SessionHistoryModels.ApimodelsXRayMatchPoolQueryResponse> GetAsync(
            AdminXrayMatchPoolsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminXrayMatchPoolsResource(_sdk).GetAsync(req, ct);
        }

        public Task<SessionHistoryModels.ApimodelsXRayMatchPoolPodTickQueryResponse> ListTicksAsync(
            AdminXrayMatchPoolsListTicksRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminXrayMatchPoolsResource(_sdk).ListTicksAsync(req, ct);
        }

        public Task<SessionHistoryModels.ApimodelsXRayMatchPoolPodTickMatchResponse> ListTickMatchesAsync(
            AdminXrayMatchPoolsListTickMatchesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminXrayMatchPoolsResource(_sdk).ListTickMatchesAsync(req, ct);
        }

        public Task<SessionHistoryModels.ApimodelsXRayMatchPoolPodTickTicketResponse> ListTickTicketsAsync(
            AdminXrayMatchPoolsListTickTicketsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminXrayMatchPoolsResource(_sdk).ListTickTicketsAsync(req, ct);
        }

    }


    public class SessionHistoryXrayMatchesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SessionHistoryXrayMatchesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public SessionHistoryXrayMatchesAdminAccessor Admin
        {
            get { return new SessionHistoryXrayMatchesAdminAccessor(_sdk); }
        }

    }

    public class SessionHistoryXrayMatchesAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SessionHistoryXrayMatchesAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<SessionHistoryModels.ApimodelsXRayMatchHistorQueryResponse> ListHistoriesAsync(
            AdminXrayMatchesListHistoriesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminXrayMatchesResource(_sdk).ListHistoriesAsync(req, ct);
        }

        public Task<SessionHistoryModels.ApimodelsXRayMatchTicketHistoryQueryResponse> ListTicketHistoriesAsync(
            AdminXrayMatchesListTicketHistoriesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminXrayMatchesResource(_sdk).ListTicketHistoriesAsync(req, ct);
        }

        public Task<SessionHistoryModels.ApimodelsXRayMatchesQueryResponse> ListTicketsAsync(
            AdminXrayMatchesListTicketsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminXrayMatchesResource(_sdk).ListTicketsAsync(req, ct);
        }

    }


    public class SessionHistoryXrayMetricsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SessionHistoryXrayMetricsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public SessionHistoryXrayMetricsAdminAccessor Admin
        {
            get { return new SessionHistoryXrayMetricsAdminAccessor(_sdk); }
        }

    }

    public class SessionHistoryXrayMetricsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SessionHistoryXrayMetricsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<SessionHistoryModels.ApimodelsXRayAcquiringDsQueryResponse> GetAcquiringDsAsync(
            AdminXrayMetricsGetAcquiringDsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminXrayMetricsResource(_sdk).GetAcquiringDsAsync(req, ct);
        }

        public Task<SessionHistoryModels.ApimodelsXRayAcquiringDsWaitTimeQueryResponse> GetAcquiringDsWaitTimeAvgAsync(
            AdminXrayMetricsGetAcquiringDsWaitTimeAvgRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminXrayMetricsResource(_sdk).GetAcquiringDsWaitTimeAvgAsync(req, ct);
        }

        public Task<SessionHistoryModels.ApimodelsXRayMatchLengthDurationQueryResponse> GetMatchLengthDurationAvgAsync(
            AdminXrayMetricsGetMatchLengthDurationAvgRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminXrayMetricsResource(_sdk).GetMatchLengthDurationAvgAsync(req, ct);
        }

        public Task<SessionHistoryModels.ApimodelsXRayMatchLengthDurationQueryResponse> GetMatchLengthDurationP99Async(
            AdminXrayMetricsGetMatchLengthDurationP99Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminXrayMetricsResource(_sdk).GetMatchLengthDurationP99Async(req, ct);
        }

        public Task<SessionHistoryModels.ApimodelsXRayTotalActiveSessionQueryResponse> GetTotalActiveSessionsAsync(
            AdminXrayMetricsGetTotalActiveSessionsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminXrayMetricsResource(_sdk).GetTotalActiveSessionsAsync(req, ct);
        }

        public Task<SessionHistoryModels.ApimodelsXRayMatchMatchmakingQueryResponse> GetTotalMatchesAsync(
            AdminXrayMetricsGetTotalMatchesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminXrayMetricsResource(_sdk).GetTotalMatchesAsync(req, ct);
        }

        public Task<SessionHistoryModels.ApimodelsXRayTotalPlayerPersessionAVGQueryResponse> GetTotalPlayersPerSessionAvgAsync(
            AdminXrayMetricsGetTotalPlayersPerSessionAvgRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminXrayMetricsResource(_sdk).GetTotalPlayersPerSessionAvgAsync(req, ct);
        }

        public Task<SessionHistoryModels.ApimodelsXRayCanceledMatchmakingTicketQueryResponse> GetTotalTicketsCanceledAsync(
            AdminXrayMetricsGetTotalTicketsCanceledRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminXrayMetricsResource(_sdk).GetTotalTicketsCanceledAsync(req, ct);
        }

        public Task<SessionHistoryModels.ApimodelsXRayCreatedMatchmakingTicketQueryResponse> GetTotalTicketsCreatedAsync(
            AdminXrayMetricsGetTotalTicketsCreatedRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminXrayMetricsResource(_sdk).GetTotalTicketsCreatedAsync(req, ct);
        }

        public Task<SessionHistoryModels.ApimodelsXRayExpiredMatchmakingTicketQueryResponse> GetTotalTicketsExpiredAsync(
            AdminXrayMetricsGetTotalTicketsExpiredRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminXrayMetricsResource(_sdk).GetTotalTicketsExpiredAsync(req, ct);
        }

        public Task<SessionHistoryModels.ApimodelsXRayMatchMatchmakingTicketQueryResponse> GetTotalTicketsMatchedAsync(
            AdminXrayMetricsGetTotalTicketsMatchedRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminXrayMetricsResource(_sdk).GetTotalTicketsMatchedAsync(req, ct);
        }

    }


    public class SessionHistoryXrayTicketsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SessionHistoryXrayTicketsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public SessionHistoryXrayTicketsAdminAccessor Admin
        {
            get { return new SessionHistoryXrayTicketsAdminAccessor(_sdk); }
        }

    }

    public class SessionHistoryXrayTicketsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal SessionHistoryXrayTicketsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<SessionHistoryModels.ApimodelsXRayTicketObservabilityResponse> CreateAsync(
            AdminXrayTicketsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminXrayTicketsResource(_sdk).CreateAsync(req, ct);
        }

        public Task<SessionHistoryModels.ApimodelsXRayBulkTicketObservabilityResponse> BulkCreateAsync(
            AdminXrayTicketsBulkCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminXrayTicketsResource(_sdk).BulkCreateAsync(req, ct);
        }

        public Task<SessionHistoryModels.ApimodelsXRayTicketQueryResponse> GetAsync(
            AdminXrayTicketsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminXrayTicketsResource(_sdk).GetAsync(req, ct);
        }

        public Task<SessionHistoryModels.ApimodelsXRayTicketQueryResponse> ListByUserIdAsync(
            AdminXrayTicketsListByUserIdRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminXrayTicketsResource(_sdk).ListByUserIdAsync(req, ct);
        }

    }


    public static class SessionHistoryExtensions
    {
        public static SessionHistory SessionHistory(this IAccelByteInstance sdk)
        {
            sdk.RegisterService<SessionHistory>((s) => new SessionHistory(s));
            return sdk.Get<SessionHistory>();
        }
    }
}