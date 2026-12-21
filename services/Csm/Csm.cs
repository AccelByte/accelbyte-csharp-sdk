// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System.Collections.Generic;
using System.Threading.Tasks;
using AccelByte.SDK;
using CsmModels = AccelByte.SDK.Services.Csm.Models;

namespace AccelByte.SDK.Services.Csm
{




    public class Csm : IAccelByteService
    {
        private readonly IAccelByteInstance _sdk;

        // Use the sdk.Csm() extension method to obtain an instance.
        internal Csm(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public CsmAppUiAccessor AppUi
        {
            get { return new CsmAppUiAccessor(_sdk); }
        }

        public CsmAppsAccessor Apps
        {
            get { return new CsmAppsAccessor(_sdk); }
        }

        public CsmFilesAccessor Files
        {
            get { return new CsmFilesAccessor(_sdk); }
        }

        public CsmSecurityAssessmentAccessor SecurityAssessment
        {
            get { return new CsmSecurityAssessmentAccessor(_sdk); }
        }

        public CsmServiceMessagesAccessor ServiceMessages
        {
            get { return new CsmServiceMessagesAccessor(_sdk); }
        }

        public CsmTopicsAccessor Topics
        {
            get { return new CsmTopicsAccessor(_sdk); }
        }

        public CsmKeyValueAccessor KeyValue
        {
            get { return new CsmKeyValueAccessor(_sdk); }
        }

        public CsmNosqlAccessor Nosql
        {
            get { return new CsmNosqlAccessor(_sdk); }
        }

        public CsmSqlAccessor Sql
        {
            get { return new CsmSqlAccessor(_sdk); }
        }

        public CsmDebugAccessor Debug
        {
            get { return new CsmDebugAccessor(_sdk); }
        }

        public CsmAppLogsAccessor AppLogs
        {
            get { return new CsmAppLogsAccessor(_sdk); }
        }

        public CsmDeploymentsAccessor Deployments
        {
            get { return new CsmDeploymentsAccessor(_sdk); }
        }

        public CsmImagesAccessor Images
        {
            get { return new CsmImagesAccessor(_sdk); }
        }

        public CsmConfigAccessor Config
        {
            get { return new CsmConfigAccessor(_sdk); }
        }

        public CsmSubscriptionsAccessor Subscriptions
        {
            get { return new CsmSubscriptionsAccessor(_sdk); }
        }

        public CsmResourceLimitsAccessor ResourceLimits
        {
            get { return new CsmResourceLimitsAccessor(_sdk); }
        }

    }


    public class CsmAppUiAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CsmAppUiAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public CsmAppUiAdminAccessor Admin
        {
            get { return new CsmAppUiAdminAccessor(_sdk); }
        }

    }

    public class CsmAppUiAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CsmAppUiAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<CsmModels.ApimodelListAppUIResponse> ListAsync(
            AdminAppUiListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAppUiResource(_sdk).ListAsync(req, ct);
        }

        public Task<CsmModels.ApimodelAppUIResponse> CreateAsync(
            AdminAppUiCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAppUiResource(_sdk).CreateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminAppUiDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAppUiResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<CsmModels.ApimodelUploadFileResponse> UploadAssetsAsync(
            AdminAppUiUploadAssetsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAppUiResource(_sdk).UploadAssetsAsync(req, ct);
        }

    }


    public class CsmAppsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CsmAppsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public CsmAppsAdminAccessor Admin
        {
            get { return new CsmAppsAdminAccessor(_sdk); }
        }

    }

    public class CsmAppsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CsmAppsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<CsmModels.GeneratedGetAppReleaseV1Response> GetReleaseInfoAsync(
            AdminAppsGetReleaseInfoRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAppsResource(_sdk).GetReleaseInfoAsync(req, ct);
        }

        [System.Obsolete("Deprecated: use GetStatusProgressAsync() instead. This is API v4, an older version kept for compatibility.")]
        public Task<CsmModels.ApimodelGetAppStatusProgressResponse> GetStatusProgressV4Async(
            AdminAppsGetStatusProgressV4Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAppsResource(_sdk).GetStatusProgressV4Async(req, ct);
        }

        public Task<CsmModels.ApimodelListAppsV5Response> ListAsync(
            AdminAppsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAppsResource(_sdk).ListAsync(req, ct);
        }

        public Task<CsmModels.ApimodelAppItem> GetAsync(
            AdminAppsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAppsResource(_sdk).GetAsync(req, ct);
        }

        public Task<CsmModels.ApimodelAppItem> CreateAsync(
            AdminAppsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAppsResource(_sdk).CreateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminAppsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAppsResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<CsmModels.ApimodelAppItem> UpdateAsync(
            AdminAppsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAppsResource(_sdk).UpdateAsync(req, ct);
        }

        public Task<CsmModels.ApimodelAppItem> ApplyAsync(
            AdminAppsApplyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAppsResource(_sdk).ApplyAsync(req, ct);
        }

        public Task<CsmModels.ApimodelAppItem> UpdateResourceAsync(
            AdminAppsUpdateResourceRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAppsResource(_sdk).UpdateResourceAsync(req, ct);
        }

        public Task RequestResourceLimitIncreaseAsync(
            AdminAppsRequestResourceLimitIncreaseRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAppsResource(_sdk).RequestResourceLimitIncreaseAsync(req, ct);
        }

        public Task<CsmModels.ApimodelAppResourceRecommendationV5Response> GetResourceRecommendationAsync(
            AdminAppsGetResourceRecommendationRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAppsResource(_sdk).GetResourceRecommendationAsync(req, ct);
        }

        public Task StartAsync(
            AdminAppsStartRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAppsResource(_sdk).StartAsync(req, ct);
        }

        public Task<CsmModels.ApimodelGetAppStatusProgressResponse> GetStatusProgressAsync(
            AdminAppsGetStatusProgressRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAppsResource(_sdk).GetStatusProgressAsync(req, ct);
        }

        public Task StopAsync(
            AdminAppsStopRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAppsResource(_sdk).StopAsync(req, ct);
        }

    }


    public class CsmFilesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CsmFilesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public CsmFilesAdminAccessor Admin
        {
            get { return new CsmFilesAdminAccessor(_sdk); }
        }

    }

    public class CsmFilesAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CsmFilesAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task GetAsync(
            AdminFilesGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminFilesResource(_sdk).GetAsync(req, ct);
        }

    }


    public class CsmSecurityAssessmentAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CsmSecurityAssessmentAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public CsmSecurityAssessmentAdminAccessor Admin
        {
            get { return new CsmSecurityAssessmentAdminAccessor(_sdk); }
        }

    }

    public class CsmSecurityAssessmentAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CsmSecurityAssessmentAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<CsmModels.ApimodelPentestingListResponse> ListAsync(
            AdminSecurityAssessmentListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSecurityAssessmentResource(_sdk).ListAsync(req, ct);
        }

        public Task<CsmModels.DomainEngagement> CreateAsync(
            AdminSecurityAssessmentCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSecurityAssessmentResource(_sdk).CreateAsync(req, ct);
        }

        public Task<CsmModels.DomainEndpointInfoResult> GetAppEndpointsAsync(
            AdminSecurityAssessmentGetAppEndpointsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSecurityAssessmentResource(_sdk).GetAppEndpointsAsync(req, ct);
        }

        public Task<CsmModels.ApimodelReportResponse> GetReportAsync(
            AdminSecurityAssessmentGetReportRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSecurityAssessmentResource(_sdk).GetReportAsync(req, ct);
        }

    }


    public class CsmServiceMessagesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CsmServiceMessagesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<List<CsmModels.LogAppMessageDeclaration>> ListAsync(
            ServiceMessagesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ServiceMessagesResource(_sdk).ListAsync(req, ct);
        }

    }


    public class CsmTopicsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CsmTopicsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public CsmTopicsAdminAccessor Admin
        {
            get { return new CsmTopicsAdminAccessor(_sdk); }
        }

    }

    public class CsmTopicsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CsmTopicsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<CsmModels.ApimodelCreateSubscriptionResponse> SubscribeAsync(
            AdminTopicsSubscribeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTopicsResource(_sdk).SubscribeAsync(req, ct);
        }

        public Task<CsmModels.ApimodelTopicSubscription> UnsubscribeAsync(
            AdminTopicsUnsubscribeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTopicsResource(_sdk).UnsubscribeAsync(req, ct);
        }

        public Task<CsmModels.ApimodelListTopicsResponse> ListAsync(
            AdminTopicsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTopicsResource(_sdk).ListAsync(req, ct);
        }

        public Task<CsmModels.ApimodelTopicResponse> CreateAsync(
            AdminTopicsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTopicsResource(_sdk).CreateAsync(req, ct);
        }

        public Task<CsmModels.ApimodelTopicResponse> DeleteAsync(
            AdminTopicsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTopicsResource(_sdk).DeleteAsync(req, ct);
        }

    }


    public class CsmKeyValueAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CsmKeyValueAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public CsmKeyValueAdminAccessor Admin
        {
            get { return new CsmKeyValueAdminAccessor(_sdk); }
        }

    }

    public class CsmKeyValueAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CsmKeyValueAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<CsmModels.ApimodelCreateKeyValueCredentialResponse> CreateCredentialsAsync(
            AdminKeyValueCreateCredentialsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminKeyValueResource(_sdk).CreateCredentialsAsync(req, ct);
        }

        public Task<CsmModels.ApimodelGetIntegrationAppKeyValueResponse> GetIntegrationAsync(
            AdminKeyValueGetIntegrationRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminKeyValueResource(_sdk).GetIntegrationAsync(req, ct);
        }

        public Task<CsmModels.ApimodelIntegrateAppKeyValueResponse> CreateIntegrationAsync(
            AdminKeyValueCreateIntegrationRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminKeyValueResource(_sdk).CreateIntegrationAsync(req, ct);
        }

        public Task DeleteIntegrationAsync(
            AdminKeyValueDeleteIntegrationRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminKeyValueResource(_sdk).DeleteIntegrationAsync(req, ct);
        }

        public Task<CsmModels.ApimodelKeyValueResourceResponse> GetClusterAsync(
            AdminKeyValueGetClusterRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminKeyValueResource(_sdk).GetClusterAsync(req, ct);
        }

        public Task<CsmModels.ApimodelKeyValueResourceListResponse> ListClustersAsync(
            AdminKeyValueListClustersRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminKeyValueResource(_sdk).ListClustersAsync(req, ct);
        }

        public Task<CsmModels.ApimodelKeyValueResourceResponse> CreateClusterAsync(
            AdminKeyValueCreateClusterRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminKeyValueResource(_sdk).CreateClusterAsync(req, ct);
        }

        public Task<CsmModels.DomainKeyValueClusterConfig> GetLimitConfigAsync(
            AdminKeyValueGetLimitConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminKeyValueResource(_sdk).GetLimitConfigAsync(req, ct);
        }

        public Task<CsmModels.ApimodelKeyValueResourceResponse> UpdateClusterAsync(
            AdminKeyValueUpdateClusterRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminKeyValueResource(_sdk).UpdateClusterAsync(req, ct);
        }

        public Task<CsmModels.ApimodelKeyValueResourceResponse> DeleteClusterAsync(
            AdminKeyValueDeleteClusterRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminKeyValueResource(_sdk).DeleteClusterAsync(req, ct);
        }

        public Task<CsmModels.ApimodelListIntegratedAppsKeyValueResponse> ListIntegrationsAsync(
            AdminKeyValueListIntegrationsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminKeyValueResource(_sdk).ListIntegrationsAsync(req, ct);
        }

    }


    public class CsmNosqlAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CsmNosqlAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public CsmNosqlAdminAccessor Admin
        {
            get { return new CsmNosqlAdminAccessor(_sdk); }
        }

    }

    public class CsmNosqlAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CsmNosqlAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<CsmModels.ApimodelNoSQLDatabaseCredentialResponse> CreateCredentialsAsync(
            AdminNosqlCreateCredentialsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNosqlResource(_sdk).CreateCredentialsAsync(req, ct);
        }

        public Task<CsmModels.ApimodelNoSQLDatabaseResponse> GetAsync(
            AdminNosqlGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNosqlResource(_sdk).GetAsync(req, ct);
        }

        public Task<CsmModels.ApimodelNoSQLDatabaseResponse> CreateAsync(
            AdminNosqlCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNosqlResource(_sdk).CreateAsync(req, ct);
        }

        public Task<CsmModels.ApimodelNoSQLDatabaseDeleteResponse> DeleteAsync(
            AdminNosqlDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNosqlResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<CsmModels.ApimodelNoSQLResourceResponse> GetClusterAsync(
            AdminNosqlGetClusterRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNosqlResource(_sdk).GetClusterAsync(req, ct);
        }

        public Task<CsmModels.ApimodelNoSQLResourceResponse> UpdateClusterAsync(
            AdminNosqlUpdateClusterRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNosqlResource(_sdk).UpdateClusterAsync(req, ct);
        }

        public Task<CsmModels.ApimodelNoSQLResourceResponse> CreateClusterAsync(
            AdminNosqlCreateClusterRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNosqlResource(_sdk).CreateClusterAsync(req, ct);
        }

        public Task<CsmModels.ApimodelDeleteNoSQLResourceResponse> DeleteClusterAsync(
            AdminNosqlDeleteClusterRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNosqlResource(_sdk).DeleteClusterAsync(req, ct);
        }

        public Task StartClusterAsync(
            AdminNosqlStartClusterRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNosqlResource(_sdk).StartClusterAsync(req, ct);
        }

        public Task StopClusterAsync(
            AdminNosqlStopClusterRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNosqlResource(_sdk).StopClusterAsync(req, ct);
        }

        public Task<CsmModels.ApimodelTunnelInfoResponse> GetAccessTunnelAsync(
            AdminNosqlGetAccessTunnelRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNosqlResource(_sdk).GetAccessTunnelAsync(req, ct);
        }

        public Task<CsmModels.ApimodelNoSQLAppListResponse> ListAppsAsync(
            AdminNosqlListAppsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNosqlResource(_sdk).ListAppsAsync(req, ct);
        }

    }


    public class CsmSqlAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CsmSqlAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public CsmSqlAdminAccessor Admin
        {
            get { return new CsmSqlAdminAccessor(_sdk); }
        }

    }

    public class CsmSqlAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CsmSqlAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<CsmModels.ApimodelSQLDatabaseCredentialResponse> CreateCredentialsAsync(
            AdminSqlCreateCredentialsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSqlResource(_sdk).CreateCredentialsAsync(req, ct);
        }

        public Task<CsmModels.ApimodelSQLDatabaseResponse> GetAsync(
            AdminSqlGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSqlResource(_sdk).GetAsync(req, ct);
        }

        public Task<CsmModels.ApimodelSQLDatabaseResponse> CreateAsync(
            AdminSqlCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSqlResource(_sdk).CreateAsync(req, ct);
        }

        public Task<CsmModels.ApimodelSQLDatabaseDeleteResponse> DeleteAsync(
            AdminSqlDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSqlResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<CsmModels.ApimodelSQLResourceResponse> GetClusterAsync(
            AdminSqlGetClusterRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSqlResource(_sdk).GetClusterAsync(req, ct);
        }

        public Task<CsmModels.ApimodelSQLResourceResponse> UpdateClusterAsync(
            AdminSqlUpdateClusterRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSqlResource(_sdk).UpdateClusterAsync(req, ct);
        }

        public Task<CsmModels.ApimodelSQLResourceResponse> CreateClusterAsync(
            AdminSqlCreateClusterRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSqlResource(_sdk).CreateClusterAsync(req, ct);
        }

        public Task<CsmModels.ApimodelDeleteSQLResourceResponse> DeleteClusterAsync(
            AdminSqlDeleteClusterRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSqlResource(_sdk).DeleteClusterAsync(req, ct);
        }

        public Task StartClusterAsync(
            AdminSqlStartClusterRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSqlResource(_sdk).StartClusterAsync(req, ct);
        }

        public Task StopClusterAsync(
            AdminSqlStopClusterRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSqlResource(_sdk).StopClusterAsync(req, ct);
        }

        public Task<CsmModels.ApimodelSQLAppListResponse> ListAppsAsync(
            AdminSqlListAppsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSqlResource(_sdk).ListAppsAsync(req, ct);
        }

    }


    public class CsmDebugAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CsmDebugAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public CsmDebugAdminAccessor Admin
        {
            get { return new CsmDebugAdminAccessor(_sdk); }
        }

    }

    public class CsmDebugAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CsmDebugAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<CsmModels.ApimodelAppDebugInfoResponse> GetAsync(
            AdminDebugGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminDebugResource(_sdk).GetAsync(req, ct);
        }

        public Task<CsmModels.ApimodelAppItem> UpdateAsync(
            AdminDebugUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminDebugResource(_sdk).UpdateAsync(req, ct);
        }

    }


    public class CsmAppLogsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CsmAppLogsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public CsmAppLogsAdminAccessor Admin
        {
            get { return new CsmAppLogsAdminAccessor(_sdk); }
        }

    }

    public class CsmAppLogsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CsmAppLogsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task GetLiveStreamAsync(
            AdminAppLogsGetLiveStreamRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAppLogsResource(_sdk).GetLiveStreamAsync(req, ct);
        }

        public Task<CsmModels.ApimodelStartAppLogExportResponse> StartExportAsync(
            AdminAppLogsStartExportRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAppLogsResource(_sdk).StartExportAsync(req, ct);
        }

        public Task<CsmModels.ApimodelGetAppLogExportResponse> GetExportAsync(
            AdminAppLogsGetExportRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAppLogsResource(_sdk).GetExportAsync(req, ct);
        }

        public Task<CsmModels.ApimodelListAppLogExportResponse> ListExportsAsync(
            AdminAppLogsListExportsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminAppLogsResource(_sdk).ListExportsAsync(req, ct);
        }

    }


    public class CsmDeploymentsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CsmDeploymentsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public CsmDeploymentsAdminAccessor Admin
        {
            get { return new CsmDeploymentsAdminAccessor(_sdk); }
        }

    }

    public class CsmDeploymentsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CsmDeploymentsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<CsmModels.ApimodelCreateDeploymentV5Response> CreateAsync(
            AdminDeploymentsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminDeploymentsResource(_sdk).CreateAsync(req, ct);
        }

        public Task<CsmModels.ApimodelListDeploymentsV5Response> ListAsync(
            AdminDeploymentsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminDeploymentsResource(_sdk).ListAsync(req, ct);
        }

        public Task<CsmModels.ApimodelDeploymentV5DataItem> GetAsync(
            AdminDeploymentsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminDeploymentsResource(_sdk).GetAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminDeploymentsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminDeploymentsResource(_sdk).DeleteAsync(req, ct);
        }

    }


    public class CsmImagesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CsmImagesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public CsmImagesAdminAccessor Admin
        {
            get { return new CsmImagesAdminAccessor(_sdk); }
        }

    }

    public class CsmImagesAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CsmImagesAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<CsmModels.ApimodelGetAppImageListV5Response> ListAsync(
            AdminImagesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminImagesResource(_sdk).ListAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminImagesDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminImagesResource(_sdk).DeleteAsync(req, ct);
        }

    }


    public class CsmConfigAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CsmConfigAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public CsmConfigAdminAccessor Admin
        {
            get { return new CsmConfigAdminAccessor(_sdk); }
        }

    }

    public class CsmConfigAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CsmConfigAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<CsmModels.ApimodelGetListOfAppConfigsV5Response> ListSecretsAsync(
            AdminConfigListSecretsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).ListSecretsAsync(req, ct);
        }

        public Task<CsmModels.ApimodelSaveAppConfigV5Response> CreateSecretAsync(
            AdminConfigCreateSecretRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).CreateSecretAsync(req, ct);
        }

        public Task<CsmModels.ApimodelUpdateAppConfigV5Response> UpdateSecretAsync(
            AdminConfigUpdateSecretRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).UpdateSecretAsync(req, ct);
        }

        public Task DeleteSecretAsync(
            AdminConfigDeleteSecretRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).DeleteSecretAsync(req, ct);
        }

        public Task<CsmModels.ApimodelGetListOfAppConfigsV5Response> ListVariablesAsync(
            AdminConfigListVariablesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).ListVariablesAsync(req, ct);
        }

        public Task<CsmModels.ApimodelSaveAppConfigV5Response> CreateVariableAsync(
            AdminConfigCreateVariableRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).CreateVariableAsync(req, ct);
        }

        public Task<CsmModels.ApimodelUpdateAppConfigV5Response> UpdateVariableAsync(
            AdminConfigUpdateVariableRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).UpdateVariableAsync(req, ct);
        }

        public Task DeleteVariableAsync(
            AdminConfigDeleteVariableRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminConfigResource(_sdk).DeleteVariableAsync(req, ct);
        }

    }


    public class CsmSubscriptionsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CsmSubscriptionsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public CsmSubscriptionsAdminAccessor Admin
        {
            get { return new CsmSubscriptionsAdminAccessor(_sdk); }
        }

    }

    public class CsmSubscriptionsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CsmSubscriptionsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<CsmModels.ApimodelGetNotificationSubscriberListV5Response> ListSubscribersAsync(
            AdminSubscriptionsListSubscribersRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSubscriptionsResource(_sdk).ListSubscribersAsync(req, ct);
        }

        public Task<CsmModels.ApimodelBulkSaveNotificationSubscriptionV5Response> UpdateAsync(
            AdminSubscriptionsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSubscriptionsResource(_sdk).UpdateAsync(req, ct);
        }

        public Task<CsmModels.ApimodelSubscribeNotificationV5Response> AddAsync(
            AdminSubscriptionsAddRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSubscriptionsResource(_sdk).AddAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminSubscriptionsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSubscriptionsResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<CsmModels.ApimodelGetNotificationSubscriberStatusV5Response> GetMyAsync(
            AdminSubscriptionsGetMyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSubscriptionsResource(_sdk).GetMyAsync(req, ct);
        }

        public Task AddMyAsync(
            AdminSubscriptionsAddMyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSubscriptionsResource(_sdk).AddMyAsync(req, ct);
        }

        public Task RemoveMyAsync(
            AdminSubscriptionsRemoveMyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSubscriptionsResource(_sdk).RemoveMyAsync(req, ct);
        }

    }


    public class CsmResourceLimitsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CsmResourceLimitsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public CsmResourceLimitsAdminAccessor Admin
        {
            get { return new CsmResourceLimitsAdminAccessor(_sdk); }
        }

    }

    public class CsmResourceLimitsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal CsmResourceLimitsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<CsmModels.ApimodelCSMAppLimitsV5Response> ListAsync(
            AdminResourceLimitsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminResourceLimitsResource(_sdk).ListAsync(req, ct);
        }

    }


    public static class CsmExtensions
    {
        public static Csm Csm(this IAccelByteInstance sdk)
        {
            sdk.RegisterService<Csm>((s) => new Csm(s));
            return sdk.Get<Csm>();
        }
    }
}