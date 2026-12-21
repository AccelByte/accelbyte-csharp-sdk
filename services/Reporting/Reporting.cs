// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System.Collections.Generic;
using System.Threading.Tasks;
using AccelByte.SDK;
using ReportingModels = AccelByte.SDK.Services.Reporting.Models;

namespace AccelByte.SDK.Services.Reporting
{




    public class Reporting : IAccelByteService
    {
        private readonly IAccelByteInstance _sdk;

        // Use the sdk.Reporting() extension method to obtain an instance.
        internal Reporting(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public ReportingExtensionsAccessor Extensions
        {
            get { return new ReportingExtensionsAccessor(_sdk); }
        }

        public ReportingConfigAccessor Config
        {
            get { return new ReportingConfigAccessor(_sdk); }
        }

        public ReportingReasonsAccessor Reasons
        {
            get { return new ReportingReasonsAccessor(_sdk); }
        }

        public ReportingReportsAccessor Reports
        {
            get { return new ReportingReportsAccessor(_sdk); }
        }

        public ReportingRulesAccessor Rules
        {
            get { return new ReportingRulesAccessor(_sdk); }
        }

        public ReportingTicketsAccessor Tickets
        {
            get { return new ReportingTicketsAccessor(_sdk); }
        }

    }


    public class ReportingExtensionsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal ReportingExtensionsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public ReportingExtensionsAdminAccessor Admin
        {
            get { return new ReportingExtensionsAdminAccessor(_sdk); }
        }

    }

    public class ReportingExtensionsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal ReportingExtensionsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<ReportingModels.RestapiActionListApiResponse> ListActionsAsync(
            AdminExtensionsListActionsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminExtensionsResource(_sdk).ListActionsAsync(req, ct);
        }

        public Task<ReportingModels.RestapiActionApiResponse> CreateActionAsync(
            AdminExtensionsCreateActionRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminExtensionsResource(_sdk).CreateActionAsync(req, ct);
        }

        public Task<ReportingModels.RestapiExtensionCategoryListApiResponse> ListCategoriesAsync(
            AdminExtensionsListCategoriesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminExtensionsResource(_sdk).ListCategoriesAsync(req, ct);
        }

        public Task<ReportingModels.RestapiExtensionCategoryApiResponse> CreateCategoryAsync(
            AdminExtensionsCreateCategoryRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminExtensionsResource(_sdk).CreateCategoryAsync(req, ct);
        }

    }


    public class ReportingConfigAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal ReportingConfigAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public ReportingConfigAdminAccessor Admin
        {
            get { return new ReportingConfigAdminAccessor(_sdk); }
        }

    }

    public class ReportingConfigAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal ReportingConfigAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<ReportingModels.RestapiConfigResponse> GetAsync(
            AdminConfigGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).GetAsync(req, ct);
        }

        public Task<ReportingModels.RestapiConfigResponse> UpsertAsync(
            AdminConfigUpsertRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).UpsertAsync(req, ct);
        }

    }


    public class ReportingReasonsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal ReportingReasonsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public ReportingReasonsAdminAccessor Admin
        {
            get { return new ReportingReasonsAdminAccessor(_sdk); }
        }

        public Task<ReportingModels.RestapiReasonGroupListResponse> ListGroupsAsync(
            ReasonsListGroupsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ReasonsResource(_sdk).ListGroupsAsync(req, ct);
        }

        public Task<ReportingModels.RestapiPublicReasonListResponse> ListAsync(
            ReasonsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ReasonsResource(_sdk).ListAsync(req, ct);
        }

    }

    public class ReportingReasonsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal ReportingReasonsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<ReportingModels.RestapiReasonGroupListResponse> ListGroupsAsync(
            AdminReasonsListGroupsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminReasonsResource(_sdk).ListGroupsAsync(req, ct);
        }

        public Task<ReportingModels.RestapiReasonGroupResponse> CreateGroupAsync(
            AdminReasonsCreateGroupRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminReasonsResource(_sdk).CreateGroupAsync(req, ct);
        }

        public Task<ReportingModels.RestapiReasonGroupResponse> GetGroupAsync(
            AdminReasonsGetGroupRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminReasonsResource(_sdk).GetGroupAsync(req, ct);
        }

        public Task DeleteGroupAsync(
            AdminReasonsDeleteGroupRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminReasonsResource(_sdk).DeleteGroupAsync(req, ct);
        }

        public Task<ReportingModels.RestapiReasonGroupResponse> UpdateGroupAsync(
            AdminReasonsUpdateGroupRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminReasonsResource(_sdk).UpdateGroupAsync(req, ct);
        }

        public Task<ReportingModels.RestapiAdminReasonListResponse> ListAsync(
            AdminReasonsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminReasonsResource(_sdk).ListAsync(req, ct);
        }

        public Task<ReportingModels.RestapiAdminReasonResponse> CreateAsync(
            AdminReasonsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminReasonsResource(_sdk).CreateAsync(req, ct);
        }

        public Task<ReportingModels.RestapiAdminAllReasonsResponse> ListAllAsync(
            AdminReasonsListAllRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminReasonsResource(_sdk).ListAllAsync(req, ct);
        }

        public Task<ReportingModels.RestapiUnusedReasonListResponse> ListUnusedAsync(
            AdminReasonsListUnusedRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminReasonsResource(_sdk).ListUnusedAsync(req, ct);
        }

        public Task<ReportingModels.RestapiAdminReasonResponse> GetAsync(
            AdminReasonsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminReasonsResource(_sdk).GetAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminReasonsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminReasonsResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<ReportingModels.RestapiAdminReasonResponse> UpdateAsync(
            AdminReasonsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminReasonsResource(_sdk).UpdateAsync(req, ct);
        }

    }


    public class ReportingReportsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal ReportingReportsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public ReportingReportsAdminAccessor Admin
        {
            get { return new ReportingReportsAdminAccessor(_sdk); }
        }

        public Task<ReportingModels.RestapiSubmitReportResponse> CreateAsync(
            ReportsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ReportsResource(_sdk).CreateAsync(req, ct);
        }

    }

    public class ReportingReportsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal ReportingReportsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<ReportingModels.RestapiReportListResponse> ListAsync(
            AdminReportsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminReportsResource(_sdk).ListAsync(req, ct);
        }

        public Task<ReportingModels.RestapiSubmitReportResponse> CreateAsync(
            AdminReportsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminReportsResource(_sdk).CreateAsync(req, ct);
        }

    }


    public class ReportingRulesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal ReportingRulesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public ReportingRulesAdminAccessor Admin
        {
            get { return new ReportingRulesAdminAccessor(_sdk); }
        }

    }

    public class ReportingRulesAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal ReportingRulesAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task CreateAsync(
            AdminRulesCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRulesResource(_sdk).CreateAsync(req, ct);
        }

        public Task<ReportingModels.RestapiModerationRuleResponse> UpdateAsync(
            AdminRulesUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRulesResource(_sdk).UpdateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminRulesDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRulesResource(_sdk).DeleteAsync(req, ct);
        }

        public Task UpdateStatusAsync(
            AdminRulesUpdateStatusRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRulesResource(_sdk).UpdateStatusAsync(req, ct);
        }

        public Task<ReportingModels.RestapiModerationRulesList> ListAsync(
            AdminRulesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRulesResource(_sdk).ListAsync(req, ct);
        }

        public Task<ReportingModels.RestapiModerationRuleResponse> GetAsync(
            AdminRulesGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRulesResource(_sdk).GetAsync(req, ct);
        }

    }


    public class ReportingTicketsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal ReportingTicketsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public ReportingTicketsAdminAccessor Admin
        {
            get { return new ReportingTicketsAdminAccessor(_sdk); }
        }

    }

    public class ReportingTicketsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal ReportingTicketsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<ReportingModels.RestapiTicketListResponse> ListAsync(
            AdminTicketsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTicketsResource(_sdk).ListAsync(req, ct);
        }

        public Task<ReportingModels.RestapiTicketStatisticResponse> GetStatisticsAsync(
            AdminTicketsGetStatisticsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTicketsResource(_sdk).GetStatisticsAsync(req, ct);
        }

        public Task<ReportingModels.RestapiTicketResponse> GetAsync(
            AdminTicketsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTicketsResource(_sdk).GetAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminTicketsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTicketsResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<ReportingModels.RestapiReportListResponse> ListReportsAsync(
            AdminTicketsListReportsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTicketsResource(_sdk).ListReportsAsync(req, ct);
        }

        public Task<ReportingModels.RestapiTicketResponse> UpdateResolutionAsync(
            AdminTicketsUpdateResolutionRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTicketsResource(_sdk).UpdateResolutionAsync(req, ct);
        }

    }


    public static class ReportingExtensions
    {
        public static Reporting Reporting(this IAccelByteInstance sdk)
        {
            sdk.RegisterService<Reporting>((s) => new Reporting(s));
            return sdk.Get<Reporting>();
        }
    }
}