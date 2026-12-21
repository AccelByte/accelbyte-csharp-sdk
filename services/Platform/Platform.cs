// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System.Collections.Generic;
using System.Threading.Tasks;
using AccelByte.SDK;
using PlatformModels = AccelByte.SDK.Services.Platform.Models;

namespace AccelByte.SDK.Services.Platform
{




    public class Platform : IAccelByteService
    {
        private readonly IAccelByteInstance _sdk;

        // Use the sdk.Platform() extension method to obtain an instance.
        internal Platform(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public PlatformFulfillmentScriptAccessor FulfillmentScript
        {
            get { return new PlatformFulfillmentScriptAccessor(_sdk); }
        }

        public PlatformItemsAccessor Items
        {
            get { return new PlatformItemsAccessor(_sdk); }
        }

        public PlatformCampaignsAccessor Campaigns
        {
            get { return new PlatformCampaignsAccessor(_sdk); }
        }

        public PlatformStoresAccessor Stores
        {
            get { return new PlatformStoresAccessor(_sdk); }
        }

        public PlatformPluginConfigAccessor PluginConfig
        {
            get { return new PlatformPluginConfigAccessor(_sdk); }
        }

        public PlatformCategoriesAccessor Categories
        {
            get { return new PlatformCategoriesAccessor(_sdk); }
        }

        public PlatformCampaignCodesAccessor CampaignCodes
        {
            get { return new PlatformCampaignCodesAccessor(_sdk); }
        }

        public PlatformCurrenciesAccessor Currencies
        {
            get { return new PlatformCurrenciesAccessor(_sdk); }
        }

        public PlatformDlcConfigAccessor DlcConfig
        {
            get { return new PlatformDlcConfigAccessor(_sdk); }
        }

        public PlatformEntitlementsAccessor Entitlements
        {
            get { return new PlatformEntitlementsAccessor(_sdk); }
        }

        public PlatformFulfillmentsAccessor Fulfillments
        {
            get { return new PlatformFulfillmentsAccessor(_sdk); }
        }

        public PlatformClawbackAccessor Clawback
        {
            get { return new PlatformClawbackAccessor(_sdk); }
        }

        public PlatformIapAppleAccessor IapApple
        {
            get { return new PlatformIapAppleAccessor(_sdk); }
        }

        public PlatformIapEpicgamesAccessor IapEpicgames
        {
            get { return new PlatformIapEpicgamesAccessor(_sdk); }
        }

        public PlatformIapGoogleAccessor IapGoogle
        {
            get { return new PlatformIapGoogleAccessor(_sdk); }
        }

        public PlatformIapAccessor Iap
        {
            get { return new PlatformIapAccessor(_sdk); }
        }

        public PlatformIapOculusAccessor IapOculus
        {
            get { return new PlatformIapOculusAccessor(_sdk); }
        }

        public PlatformIapSubscriptionsAccessor IapSubscriptions
        {
            get { return new PlatformIapSubscriptionsAccessor(_sdk); }
        }

        public PlatformIapPlaystationAccessor IapPlaystation
        {
            get { return new PlatformIapPlaystationAccessor(_sdk); }
        }

        public PlatformIapSteamAccessor IapSteam
        {
            get { return new PlatformIapSteamAccessor(_sdk); }
        }

        public PlatformIapTwitchAccessor IapTwitch
        {
            get { return new PlatformIapTwitchAccessor(_sdk); }
        }

        public PlatformIapXboxAccessor IapXbox
        {
            get { return new PlatformIapXboxAccessor(_sdk); }
        }

        public PlatformIapNotificationsAccessor IapNotifications
        {
            get { return new PlatformIapNotificationsAccessor(_sdk); }
        }

        public PlatformInvoicesAccessor Invoices
        {
            get { return new PlatformInvoicesAccessor(_sdk); }
        }

        public PlatformKeyGroupsAccessor KeyGroups
        {
            get { return new PlatformKeyGroupsAccessor(_sdk); }
        }

        public PlatformOrdersAccessor Orders
        {
            get { return new PlatformOrdersAccessor(_sdk); }
        }

        public PlatformPaymentConfigAccessor PaymentConfig
        {
            get { return new PlatformPaymentConfigAccessor(_sdk); }
        }

        public PlatformPaymentAccessor Payment
        {
            get { return new PlatformPaymentAccessor(_sdk); }
        }

        public PlatformPaymentsAccessor Payments
        {
            get { return new PlatformPaymentsAccessor(_sdk); }
        }

        public PlatformWalletsAccessor Wallets
        {
            get { return new PlatformWalletsAccessor(_sdk); }
        }

        public PlatformRevocationsAccessor Revocations
        {
            get { return new PlatformRevocationsAccessor(_sdk); }
        }

        public PlatformRewardsAccessor Rewards
        {
            get { return new PlatformRewardsAccessor(_sdk); }
        }

        public PlatformSectionsAccessor Sections
        {
            get { return new PlatformSectionsAccessor(_sdk); }
        }

        public PlatformCatalogChangesAccessor CatalogChanges
        {
            get { return new PlatformCatalogChangesAccessor(_sdk); }
        }

        public PlatformSubscriptionsAccessor Subscriptions
        {
            get { return new PlatformSubscriptionsAccessor(_sdk); }
        }

        public PlatformTicketsAccessor Tickets
        {
            get { return new PlatformTicketsAccessor(_sdk); }
        }

        public PlatformTradesAccessor Trades
        {
            get { return new PlatformTradesAccessor(_sdk); }
        }

        public PlatformPlatformAchievementsAccessor PlatformAchievements
        {
            get { return new PlatformPlatformAchievementsAccessor(_sdk); }
        }

        public PlatformDlcRecordsAccessor DlcRecords
        {
            get { return new PlatformDlcRecordsAccessor(_sdk); }
        }

        public PlatformPlatformClosureAccessor PlatformClosure
        {
            get { return new PlatformPlatformClosureAccessor(_sdk); }
        }

        public PlatformPlatformSessionsAccessor PlatformSessions
        {
            get { return new PlatformPlatformSessionsAccessor(_sdk); }
        }

        public PlatformViewsAccessor Views
        {
            get { return new PlatformViewsAccessor(_sdk); }
        }

        public PlatformPaymentStationAccessor PaymentStation
        {
            get { return new PlatformPaymentStationAccessor(_sdk); }
        }

        public PlatformPaymentAccountsAccessor PaymentAccounts
        {
            get { return new PlatformPaymentAccountsAccessor(_sdk); }
        }

    }


    public class PlatformFulfillmentScriptAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformFulfillmentScriptAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public PlatformFulfillmentScriptAdminAccessor Admin
        {
            get { return new PlatformFulfillmentScriptAdminAccessor(_sdk); }
        }

    }

    public class PlatformFulfillmentScriptAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformFulfillmentScriptAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<List<PlatformModels.FulfillmentScriptInfo>> ListAsync(
            AdminFulfillmentScriptListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminFulfillmentScriptResource(_sdk).ListAsync(req, ct);
        }

        public Task<PlatformModels.FulfillmentScriptInfo> GetAsync(
            AdminFulfillmentScriptGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminFulfillmentScriptResource(_sdk).GetAsync(req, ct);
        }

        public Task<PlatformModels.FulfillmentScriptInfo> CreateAsync(
            AdminFulfillmentScriptCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminFulfillmentScriptResource(_sdk).CreateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminFulfillmentScriptDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminFulfillmentScriptResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<PlatformModels.FulfillmentScriptInfo> UpdateAsync(
            AdminFulfillmentScriptUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminFulfillmentScriptResource(_sdk).UpdateAsync(req, ct);
        }

    }


    public class PlatformItemsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformItemsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public PlatformItemsAdminAccessor Admin
        {
            get { return new PlatformItemsAdminAccessor(_sdk); }
        }

        public Task<PlatformModels.ItemInfo> GetByAppIdAsync(
            ItemsGetByAppIdRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ItemsResource(_sdk).GetByAppIdAsync(req, ct);
        }

        public Task<PlatformModels.ItemPagingSlicedResult> ListAsync(
            ItemsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ItemsResource(_sdk).ListAsync(req, ct);
        }

        public Task<PlatformModels.ItemInfo> GetBySkuAsync(
            ItemsGetBySkuRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ItemsResource(_sdk).GetBySkuAsync(req, ct);
        }

        public Task<List<PlatformModels.EstimatedPriceInfo>> GetEstimatedPriceAsync(
            ItemsGetEstimatedPriceRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ItemsResource(_sdk).GetEstimatedPriceAsync(req, ct);
        }

        public Task<List<PlatformModels.ItemInfo>> ListLocaleAsync(
            ItemsListLocaleRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ItemsResource(_sdk).ListLocaleAsync(req, ct);
        }

        public Task<List<PlatformModels.ItemPurchaseConditionValidateResult>> ValidatePurchaseConditionAsync(
            ItemsValidatePurchaseConditionRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ItemsResource(_sdk).ValidatePurchaseConditionAsync(req, ct);
        }

        public Task<PlatformModels.ItemPagingSlicedResult> SearchAsync(
            ItemsSearchRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ItemsResource(_sdk).SearchAsync(req, ct);
        }

        public Task<PlatformModels.AppInfo> GetAppAsync(
            ItemsGetAppRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ItemsResource(_sdk).GetAppAsync(req, ct);
        }

        public Task<PlatformModels.ItemDynamicDataInfo> GetDynamicDataAsync(
            ItemsGetDynamicDataRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ItemsResource(_sdk).GetDynamicDataAsync(req, ct);
        }

        public Task<PlatformModels.PopulatedItemInfo> GetAsync(
            ItemsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ItemsResource(_sdk).GetAsync(req, ct);
        }

    }

    public class PlatformItemsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformItemsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<List<PlatformModels.ItemTypeConfigInfo>> ListTypeConfigAsync(
            AdminItemsListTypeConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).ListTypeConfigAsync(req, ct);
        }

        public Task CreateTypeConfigAsync(
            AdminItemsCreateTypeConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).CreateTypeConfigAsync(req, ct);
        }

        public Task<PlatformModels.ItemTypeConfigInfo> SearchTypeConfigAsync(
            AdminItemsSearchTypeConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).SearchTypeConfigAsync(req, ct);
        }

        public Task<PlatformModels.ItemTypeConfigInfo> GetTypeConfigAsync(
            AdminItemsGetTypeConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).GetTypeConfigAsync(req, ct);
        }

        public Task<PlatformModels.ItemTypeConfigInfo> UpdateTypeConfigAsync(
            AdminItemsUpdateTypeConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).UpdateTypeConfigAsync(req, ct);
        }

        public Task DeleteTypeConfigAsync(
            AdminItemsDeleteTypeConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).DeleteTypeConfigAsync(req, ct);
        }

        public Task<PlatformModels.FullItemInfo> SyncInGameAsync(
            AdminItemsSyncInGameRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).SyncInGameAsync(req, ct);
        }

        public Task<PlatformModels.FullItemInfo> CreateAsync(
            AdminItemsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).CreateAsync(req, ct);
        }

        public Task<PlatformModels.FullItemInfo> GetByAppIdAsync(
            AdminItemsGetByAppIdRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).GetByAppIdAsync(req, ct);
        }

        [System.Obsolete("Deprecated: use ListAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task<PlatformModels.FullItemPagingSlicedResult> ListV1Async(
            AdminItemsListV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).ListV1Async(req, ct);
        }

        public Task<List<PlatformModels.BasicItem>> ListBasicByFeaturesAsync(
            AdminItemsListBasicByFeaturesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).ListBasicByFeaturesAsync(req, ct);
        }

        public Task<List<PlatformModels.FullItemInfo>> ListByUserIdAsync(
            AdminItemsListByUserIdRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).ListByUserIdAsync(req, ct);
        }

        public Task<PlatformModels.FullItemInfo> GetBySkuAsync(
            AdminItemsGetBySkuRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).GetBySkuAsync(req, ct);
        }

        public Task<PlatformModels.PopulatedItemInfo> GetLocaleBySkuAsync(
            AdminItemsGetLocaleBySkuRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).GetLocaleBySkuAsync(req, ct);
        }

        public Task<List<PlatformModels.EstimatedPriceInfo>> GetEstimatedPriceAsync(
            AdminItemsGetEstimatedPriceRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).GetEstimatedPriceAsync(req, ct);
        }

        public Task<PlatformModels.ItemId> GetIdBySkuAsync(
            AdminItemsGetIdBySkuRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).GetIdBySkuAsync(req, ct);
        }

        public Task<List<PlatformModels.ItemId>> ListIdBySkusAsync(
            AdminItemsListIdBySkusRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).ListIdBySkusAsync(req, ct);
        }

        public Task<List<PlatformModels.ItemInfo>> ListLocaleAsync(
            AdminItemsListLocaleRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).ListLocaleAsync(req, ct);
        }

        public Task<List<PlatformModels.AvailablePredicate>> ListPredicateTypesAsync(
            AdminItemsListPredicateTypesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).ListPredicateTypesAsync(req, ct);
        }

        public Task<List<PlatformModels.ItemPurchaseConditionValidateResult>> ValidatePurchaseConditionAsync(
            AdminItemsValidatePurchaseConditionRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).ValidatePurchaseConditionAsync(req, ct);
        }

        public Task BulkUpdateRegionDataAsync(
            AdminItemsBulkUpdateRegionDataRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).BulkUpdateRegionDataAsync(req, ct);
        }

        public Task<PlatformModels.FullItemPagingSlicedResult> SearchAsync(
            AdminItemsSearchRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).SearchAsync(req, ct);
        }

        public Task<PlatformModels.FullItemPagingSlicedResult> ListUncategorizedAsync(
            AdminItemsListUncategorizedRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).ListUncategorizedAsync(req, ct);
        }

        public Task<PlatformModels.FullItemInfo> GetAsync(
            AdminItemsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).GetAsync(req, ct);
        }

        public Task<PlatformModels.FullItemInfo> UpdateAsync(
            AdminItemsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).UpdateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminItemsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<PlatformModels.ItemAcquireResult> AcquireAsync(
            AdminItemsAcquireRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).AcquireAsync(req, ct);
        }

        public Task<PlatformModels.FullAppInfo> GetAppAsync(
            AdminItemsGetAppRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).GetAppAsync(req, ct);
        }

        public Task<PlatformModels.FullAppInfo> UpdateAppAsync(
            AdminItemsUpdateAppRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).UpdateAppAsync(req, ct);
        }

        public Task<PlatformModels.FullItemInfo> DisableAsync(
            AdminItemsDisableRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).DisableAsync(req, ct);
        }

        public Task<PlatformModels.ItemDynamicDataInfo> GetDynamicDataAsync(
            AdminItemsGetDynamicDataRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).GetDynamicDataAsync(req, ct);
        }

        public Task<PlatformModels.FullItemInfo> EnableAsync(
            AdminItemsEnableRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).EnableAsync(req, ct);
        }

        public Task<PlatformModels.FullItemInfo> AddFeatureAsync(
            AdminItemsAddFeatureRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).AddFeatureAsync(req, ct);
        }

        public Task<PlatformModels.FullItemInfo> RemoveFeatureAsync(
            AdminItemsRemoveFeatureRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).RemoveFeatureAsync(req, ct);
        }

        public Task<PlatformModels.PopulatedItemInfo> GetLocaleAsync(
            AdminItemsGetLocaleRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).GetLocaleAsync(req, ct);
        }

        public Task<PlatformModels.FullItemInfo> UpdatePurchaseConditionAsync(
            AdminItemsUpdatePurchaseConditionRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).UpdatePurchaseConditionAsync(req, ct);
        }

        public Task<PlatformModels.ItemDependency> ListReferencesAsync(
            AdminItemsListReferencesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).ListReferencesAsync(req, ct);
        }

        public Task ReturnAsync(
            AdminItemsReturnRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).ReturnAsync(req, ct);
        }

        public Task<PlatformModels.FullItemPagingResult> ListAsync(
            AdminItemsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).ListAsync(req, ct);
        }

    }


    public class PlatformCampaignsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformCampaignsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public PlatformCampaignsAdminAccessor Admin
        {
            get { return new PlatformCampaignsAdminAccessor(_sdk); }
        }

    }

    public class PlatformCampaignsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformCampaignsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<PlatformModels.CampaignPagingSlicedResult> ListAsync(
            AdminCampaignsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCampaignsResource(_sdk).ListAsync(req, ct);
        }

        public Task<PlatformModels.CampaignInfo> CreateAsync(
            AdminCampaignsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCampaignsResource(_sdk).CreateAsync(req, ct);
        }

        public Task<PlatformModels.CampaignInfo> GetAsync(
            AdminCampaignsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCampaignsResource(_sdk).GetAsync(req, ct);
        }

        public Task<PlatformModels.CampaignInfo> UpdateAsync(
            AdminCampaignsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCampaignsResource(_sdk).UpdateAsync(req, ct);
        }

        public Task RenameBatchAsync(
            AdminCampaignsRenameBatchRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCampaignsResource(_sdk).RenameBatchAsync(req, ct);
        }

        public Task<List<PlatformModels.CampaignBatchNameInfo>> ListBatchNamesAsync(
            AdminCampaignsListBatchNamesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCampaignsResource(_sdk).ListBatchNamesAsync(req, ct);
        }

        public Task<PlatformModels.CampaignDynamicInfo> GetStatisticsAsync(
            AdminCampaignsGetStatisticsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCampaignsResource(_sdk).GetStatisticsAsync(req, ct);
        }

    }


    public class PlatformStoresAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformStoresAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public PlatformStoresAdminAccessor Admin
        {
            get { return new PlatformStoresAdminAccessor(_sdk); }
        }

        public Task<List<PlatformModels.StoreInfo>> ListAsync(
            StoresListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new StoresResource(_sdk).ListAsync(req, ct);
        }

    }

    public class PlatformStoresAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformStoresAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<PlatformModels.CatalogConfigInfo> GetCatalogConfigAsync(
            AdminStoresGetCatalogConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStoresResource(_sdk).GetCatalogConfigAsync(req, ct);
        }

        public Task<PlatformModels.CatalogConfigInfo> UpdateCatalogConfigAsync(
            AdminStoresUpdateCatalogConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStoresResource(_sdk).UpdateCatalogConfigAsync(req, ct);
        }

        public Task<List<PlatformModels.StoreInfo>> ListAsync(
            AdminStoresListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStoresResource(_sdk).ListAsync(req, ct);
        }

        public Task<PlatformModels.StoreInfo> CreateAsync(
            AdminStoresCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStoresResource(_sdk).CreateAsync(req, ct);
        }

        public Task<List<PlatformModels.CatalogDefinitionInfo>> GetCatalogDefinitionAsync(
            AdminStoresGetCatalogDefinitionRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStoresResource(_sdk).GetCatalogDefinitionAsync(req, ct);
        }

        public Task<System.IO.Stream> DownloadTemplateAsync(
            AdminStoresDownloadTemplateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStoresResource(_sdk).DownloadTemplateAsync(req, ct);
        }

        public Task<System.IO.Stream> ExportCsvAsync(
            AdminStoresExportCsvRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStoresResource(_sdk).ExportCsvAsync(req, ct);
        }

        public Task<PlatformModels.StoreInfo> GetPublishedAsync(
            AdminStoresGetPublishedRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStoresResource(_sdk).GetPublishedAsync(req, ct);
        }

        public Task<PlatformModels.StoreInfo> DeletePublishedAsync(
            AdminStoresDeletePublishedRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStoresResource(_sdk).DeletePublishedAsync(req, ct);
        }

        public Task<PlatformModels.StoreBackupInfo> GetBackupAsync(
            AdminStoresGetBackupRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStoresResource(_sdk).GetBackupAsync(req, ct);
        }

        public Task<PlatformModels.StoreInfo> RollbackAsync(
            AdminStoresRollbackRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStoresResource(_sdk).RollbackAsync(req, ct);
        }

        public Task<PlatformModels.StoreInfo> GetAsync(
            AdminStoresGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStoresResource(_sdk).GetAsync(req, ct);
        }

        public Task<PlatformModels.StoreInfo> UpdateAsync(
            AdminStoresUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStoresResource(_sdk).UpdateAsync(req, ct);
        }

        public Task<PlatformModels.StoreInfo> DeleteAsync(
            AdminStoresDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStoresResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<PlatformModels.StoreInfo> CloneAsync(
            AdminStoresCloneRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStoresResource(_sdk).CloneAsync(req, ct);
        }

        public Task<PlatformModels.ImportStoreHistoryPagingResult> GetImportHistoryAsync(
            AdminStoresGetImportHistoryRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStoresResource(_sdk).GetImportHistoryAsync(req, ct);
        }

        public Task<PlatformModels.ImportStoreResult> ImportCsvAsync(
            AdminStoresImportCsvRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStoresResource(_sdk).ImportCsvAsync(req, ct);
        }

        public Task<PlatformModels.ImportStoreResult> ImportAsync(
            AdminStoresImportRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStoresResource(_sdk).ImportAsync(req, ct);
        }

        public Task<System.IO.Stream> ExportAsync(
            AdminStoresExportRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminStoresResource(_sdk).ExportAsync(req, ct);
        }

    }


    public class PlatformPluginConfigAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformPluginConfigAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public PlatformPluginConfigAdminAccessor Admin
        {
            get { return new PlatformPluginConfigAdminAccessor(_sdk); }
        }

    }

    public class PlatformPluginConfigAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformPluginConfigAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<PlatformModels.LootBoxPluginConfigInfo> GetLootBoxAsync(
            AdminPluginConfigGetLootBoxRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPluginConfigResource(_sdk).GetLootBoxAsync(req, ct);
        }

        public Task<PlatformModels.LootBoxPluginConfigInfo> UpdateLootBoxAsync(
            AdminPluginConfigUpdateLootBoxRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPluginConfigResource(_sdk).UpdateLootBoxAsync(req, ct);
        }

        public Task DeleteLootBoxAsync(
            AdminPluginConfigDeleteLootBoxRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPluginConfigResource(_sdk).DeleteLootBoxAsync(req, ct);
        }

        public Task<PlatformModels.LootBoxPluginConfigInfo> UploadLootBoxCertificateAsync(
            AdminPluginConfigUploadLootBoxCertificateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPluginConfigResource(_sdk).UploadLootBoxCertificateAsync(req, ct);
        }

        public Task<PlatformModels.GrpcServerInfo> GetLootBoxGrpcAsync(
            AdminPluginConfigGetLootBoxGrpcRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPluginConfigResource(_sdk).GetLootBoxGrpcAsync(req, ct);
        }

        public Task<PlatformModels.SectionPluginConfigInfo> GetSectionAsync(
            AdminPluginConfigGetSectionRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPluginConfigResource(_sdk).GetSectionAsync(req, ct);
        }

        public Task<PlatformModels.SectionPluginConfigInfo> UpdateSectionAsync(
            AdminPluginConfigUpdateSectionRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPluginConfigResource(_sdk).UpdateSectionAsync(req, ct);
        }

        public Task DeleteLootSectionAsync(
            AdminPluginConfigDeleteLootSectionRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPluginConfigResource(_sdk).DeleteLootSectionAsync(req, ct);
        }

        public Task<PlatformModels.SectionPluginConfigInfo> UploadSectionCertificateAsync(
            AdminPluginConfigUploadSectionCertificateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPluginConfigResource(_sdk).UploadSectionCertificateAsync(req, ct);
        }

        public Task<PlatformModels.RevocationPluginConfigInfo> GetRevocationAsync(
            AdminPluginConfigGetRevocationRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPluginConfigResource(_sdk).GetRevocationAsync(req, ct);
        }

        public Task<PlatformModels.RevocationPluginConfigInfo> UpdateRevocationAsync(
            AdminPluginConfigUpdateRevocationRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPluginConfigResource(_sdk).UpdateRevocationAsync(req, ct);
        }

        public Task DeleteRevocationAsync(
            AdminPluginConfigDeleteRevocationRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPluginConfigResource(_sdk).DeleteRevocationAsync(req, ct);
        }

        public Task<PlatformModels.RevocationPluginConfigInfo> UploadRevocationCertificateAsync(
            AdminPluginConfigUploadRevocationCertificateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPluginConfigResource(_sdk).UploadRevocationCertificateAsync(req, ct);
        }

    }


    public class PlatformCategoriesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformCategoriesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public PlatformCategoriesAdminAccessor Admin
        {
            get { return new PlatformCategoriesAdminAccessor(_sdk); }
        }

        public Task<List<PlatformModels.CategoryInfo>> ListAsync(
            CategoriesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new CategoriesResource(_sdk).ListAsync(req, ct);
        }

        public Task<List<PlatformModels.HierarchicalCategoryInfo>> DownloadAsync(
            CategoriesDownloadRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new CategoriesResource(_sdk).DownloadAsync(req, ct);
        }

        public Task<PlatformModels.CategoryInfo> GetAsync(
            CategoriesGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new CategoriesResource(_sdk).GetAsync(req, ct);
        }

        public Task<List<PlatformModels.CategoryInfo>> ListChildrenAsync(
            CategoriesListChildrenRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new CategoriesResource(_sdk).ListChildrenAsync(req, ct);
        }

        public Task<List<PlatformModels.CategoryInfo>> ListDescendantsAsync(
            CategoriesListDescendantsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new CategoriesResource(_sdk).ListDescendantsAsync(req, ct);
        }

    }

    public class PlatformCategoriesAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformCategoriesAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<List<PlatformModels.FullCategoryInfo>> ListAsync(
            AdminCategoriesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCategoriesResource(_sdk).ListAsync(req, ct);
        }

        public Task<PlatformModels.FullCategoryInfo> CreateAsync(
            AdminCategoriesCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCategoriesResource(_sdk).CreateAsync(req, ct);
        }

        public Task<List<PlatformModels.BasicCategoryInfo>> ListBasicAsync(
            AdminCategoriesListBasicRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCategoriesResource(_sdk).ListBasicAsync(req, ct);
        }

        public Task<PlatformModels.FullCategoryInfo> GetAsync(
            AdminCategoriesGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCategoriesResource(_sdk).GetAsync(req, ct);
        }

        public Task<PlatformModels.FullCategoryInfo> UpdateAsync(
            AdminCategoriesUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCategoriesResource(_sdk).UpdateAsync(req, ct);
        }

        public Task<PlatformModels.FullCategoryInfo> DeleteAsync(
            AdminCategoriesDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCategoriesResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<List<PlatformModels.FullCategoryInfo>> ListChildrenAsync(
            AdminCategoriesListChildrenRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCategoriesResource(_sdk).ListChildrenAsync(req, ct);
        }

        public Task<List<PlatformModels.FullCategoryInfo>> ListDescendantsAsync(
            AdminCategoriesListDescendantsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCategoriesResource(_sdk).ListDescendantsAsync(req, ct);
        }

    }


    public class PlatformCampaignCodesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformCampaignCodesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public PlatformCampaignCodesAdminAccessor Admin
        {
            get { return new PlatformCampaignCodesAdminAccessor(_sdk); }
        }

    }

    public class PlatformCampaignCodesAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformCampaignCodesAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<PlatformModels.CodeInfoPagingSlicedResult> ListAsync(
            AdminCampaignCodesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCampaignCodesResource(_sdk).ListAsync(req, ct);
        }

        public Task<PlatformModels.CodeCreateResult> CreateAsync(
            AdminCampaignCodesCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCampaignCodesResource(_sdk).CreateAsync(req, ct);
        }

        public Task<System.IO.Stream> ExportAsync(
            AdminCampaignCodesExportRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCampaignCodesResource(_sdk).ExportAsync(req, ct);
        }

        public Task<PlatformModels.BulkOperationResult> BulkDisableAsync(
            AdminCampaignCodesBulkDisableRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCampaignCodesResource(_sdk).BulkDisableAsync(req, ct);
        }

        public Task<PlatformModels.BulkOperationResult> BulkEnableAsync(
            AdminCampaignCodesBulkEnableRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCampaignCodesResource(_sdk).BulkEnableAsync(req, ct);
        }

        public Task<PlatformModels.RedeemHistoryPagingSlicedResult> ListRedemptionsAsync(
            AdminCampaignCodesListRedemptionsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCampaignCodesResource(_sdk).ListRedemptionsAsync(req, ct);
        }

        public Task<PlatformModels.CodeInfo> GetAsync(
            AdminCampaignCodesGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCampaignCodesResource(_sdk).GetAsync(req, ct);
        }

        public Task<PlatformModels.CodeInfo> DisableAsync(
            AdminCampaignCodesDisableRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCampaignCodesResource(_sdk).DisableAsync(req, ct);
        }

        public Task<PlatformModels.CodeInfo> EnableAsync(
            AdminCampaignCodesEnableRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCampaignCodesResource(_sdk).EnableAsync(req, ct);
        }

        public Task<PlatformModels.RedeemResult> RedeemAsync(
            AdminCampaignCodesRedeemRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCampaignCodesResource(_sdk).RedeemAsync(req, ct);
        }

    }


    public class PlatformCurrenciesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformCurrenciesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public PlatformCurrenciesAdminAccessor Admin
        {
            get { return new PlatformCurrenciesAdminAccessor(_sdk); }
        }

        public Task<List<PlatformModels.CurrencyInfo>> ListAsync(
            CurrenciesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new CurrenciesResource(_sdk).ListAsync(req, ct);
        }

    }

    public class PlatformCurrenciesAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformCurrenciesAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<List<PlatformModels.CurrencyInfo>> ListAsync(
            AdminCurrenciesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCurrenciesResource(_sdk).ListAsync(req, ct);
        }

        public Task<PlatformModels.CurrencyInfo> CreateAsync(
            AdminCurrenciesCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCurrenciesResource(_sdk).CreateAsync(req, ct);
        }

        public Task<PlatformModels.CurrencyInfo> UpdateAsync(
            AdminCurrenciesUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCurrenciesResource(_sdk).UpdateAsync(req, ct);
        }

        public Task<PlatformModels.CurrencyInfo> DeleteAsync(
            AdminCurrenciesDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCurrenciesResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<PlatformModels.CurrencyConfig> GetConfigAsync(
            AdminCurrenciesGetConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCurrenciesResource(_sdk).GetConfigAsync(req, ct);
        }

        public Task<PlatformModels.CurrencySummary> GetSummaryAsync(
            AdminCurrenciesGetSummaryRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCurrenciesResource(_sdk).GetSummaryAsync(req, ct);
        }

    }


    public class PlatformDlcConfigAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformDlcConfigAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public PlatformDlcConfigAdminAccessor Admin
        {
            get { return new PlatformDlcConfigAdminAccessor(_sdk); }
        }

        public Task<PlatformModels.DLCConfigRewardShortInfo> GetDurableRewardMapAsync(
            DlcConfigGetDurableRewardMapRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new DlcConfigResource(_sdk).GetDurableRewardMapAsync(req, ct);
        }

    }

    public class PlatformDlcConfigAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformDlcConfigAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<PlatformModels.DLCItemConfigHistoryResult> GetItemHistoryAsync(
            AdminDlcConfigGetItemHistoryRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminDlcConfigResource(_sdk).GetItemHistoryAsync(req, ct);
        }

        public Task RestoreItemAsync(
            AdminDlcConfigRestoreItemRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminDlcConfigResource(_sdk).RestoreItemAsync(req, ct);
        }

        public Task<PlatformModels.DLCItemConfigInfo> ListItemsAsync(
            AdminDlcConfigListItemsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminDlcConfigResource(_sdk).ListItemsAsync(req, ct);
        }

        public Task<PlatformModels.DLCItemConfigInfo> UpdateItemAsync(
            AdminDlcConfigUpdateItemRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminDlcConfigResource(_sdk).UpdateItemAsync(req, ct);
        }

        public Task DeleteItemAsync(
            AdminDlcConfigDeleteItemRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminDlcConfigResource(_sdk).DeleteItemAsync(req, ct);
        }

        public Task<PlatformModels.PlatformDLCConfigInfo> ListAsync(
            AdminDlcConfigListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminDlcConfigResource(_sdk).ListAsync(req, ct);
        }

        public Task<PlatformModels.PlatformDLCConfigInfo> UpdateAsync(
            AdminDlcConfigUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminDlcConfigResource(_sdk).UpdateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminDlcConfigDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminDlcConfigResource(_sdk).DeleteAsync(req, ct);
        }

    }


    public class PlatformEntitlementsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformEntitlementsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public PlatformEntitlementsAdminAccessor Admin
        {
            get { return new PlatformEntitlementsAdminAccessor(_sdk); }
        }

        public Task<PlatformModels.Ownership> CheckMyOwnershipAnyAsync(
            EntitlementsCheckMyOwnershipAnyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new EntitlementsResource(_sdk).CheckMyOwnershipAnyAsync(req, ct);
        }

        public Task<PlatformModels.Ownership> CheckMyOwnershipByAppIdAsync(
            EntitlementsCheckMyOwnershipByAppIdRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new EntitlementsResource(_sdk).CheckMyOwnershipByAppIdAsync(req, ct);
        }

        public Task<PlatformModels.TimedOwnership> CheckMyOwnershipByItemIdAsync(
            EntitlementsCheckMyOwnershipByItemIdRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new EntitlementsResource(_sdk).CheckMyOwnershipByItemIdAsync(req, ct);
        }

        public Task<PlatformModels.TimedOwnership> CheckMyOwnershipBySkuAsync(
            EntitlementsCheckMyOwnershipBySkuRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new EntitlementsResource(_sdk).CheckMyOwnershipBySkuAsync(req, ct);
        }

        public Task<PlatformModels.OwnershipToken> GetMyOwnershipTokenAsync(
            EntitlementsGetMyOwnershipTokenRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new EntitlementsResource(_sdk).GetMyOwnershipTokenAsync(req, ct);
        }

        public Task<PlatformModels.EntitlementPagingSlicedResult> ListAsync(
            EntitlementsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new EntitlementsResource(_sdk).ListAsync(req, ct);
        }

        public Task<PlatformModels.AppEntitlementInfo> GetAppAsync(
            EntitlementsGetAppRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new EntitlementsResource(_sdk).GetAppAsync(req, ct);
        }

        public Task<PlatformModels.AppEntitlementPagingSlicedResult> ListByAppTypeAsync(
            EntitlementsListByAppTypeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new EntitlementsResource(_sdk).ListByAppTypeAsync(req, ct);
        }

        public Task<List<PlatformModels.EntitlementInfo>> BulkGetAsync(
            EntitlementsBulkGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new EntitlementsResource(_sdk).BulkGetAsync(req, ct);
        }

        public Task<List<PlatformModels.UserEntitlementHistoryPagingSlicedResult>> GetHistoryAsync(
            EntitlementsGetHistoryRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new EntitlementsResource(_sdk).GetHistoryAsync(req, ct);
        }

        public Task<PlatformModels.Ownership> CheckOwnershipAnyAsync(
            EntitlementsCheckOwnershipAnyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new EntitlementsResource(_sdk).CheckOwnershipAnyAsync(req, ct);
        }

        public Task<PlatformModels.Ownership> CheckOwnershipByAppIdAsync(
            EntitlementsCheckOwnershipByAppIdRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new EntitlementsResource(_sdk).CheckOwnershipByAppIdAsync(req, ct);
        }

        public Task<PlatformModels.TimedOwnership> CheckOwnershipByItemIdAsync(
            EntitlementsCheckOwnershipByItemIdRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new EntitlementsResource(_sdk).CheckOwnershipByItemIdAsync(req, ct);
        }

        public Task<List<PlatformModels.EntitlementOwnership>> CheckOwnershipByItemIdsAsync(
            EntitlementsCheckOwnershipByItemIdsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new EntitlementsResource(_sdk).CheckOwnershipByItemIdsAsync(req, ct);
        }

        public Task<PlatformModels.TimedOwnership> CheckOwnershipBySkuAsync(
            EntitlementsCheckOwnershipBySkuRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new EntitlementsResource(_sdk).CheckOwnershipBySkuAsync(req, ct);
        }

        public Task<PlatformModels.EntitlementInfo> GetAsync(
            EntitlementsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new EntitlementsResource(_sdk).GetAsync(req, ct);
        }

        public Task<PlatformModels.EntitlementDecrementResult> ConsumeAsync(
            EntitlementsConsumeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new EntitlementsResource(_sdk).ConsumeAsync(req, ct);
        }

        public Task<PlatformModels.EntitlementSoldResult> SellAsync(
            EntitlementsSellRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new EntitlementsResource(_sdk).SellAsync(req, ct);
        }

        public Task<PlatformModels.EntitlementSplitResult> SplitAsync(
            EntitlementsSplitRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new EntitlementsResource(_sdk).SplitAsync(req, ct);
        }

        public Task<PlatformModels.EntitlementTransferResult> TransferAsync(
            EntitlementsTransferRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new EntitlementsResource(_sdk).TransferAsync(req, ct);
        }

    }

    public class PlatformEntitlementsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformEntitlementsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<PlatformModels.EntitlementPagingSlicedResult> ListAllAsync(
            AdminEntitlementsListAllRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminEntitlementsResource(_sdk).ListAllAsync(req, ct);
        }

        public Task<PlatformModels.EntitlementPagingSlicedResult> ListAllByItemIdsAsync(
            AdminEntitlementsListAllByItemIdsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminEntitlementsResource(_sdk).ListAllByItemIdsAsync(req, ct);
        }

        public Task<PlatformModels.EntitlementConfigInfo> EnableOriginAsync(
            AdminEntitlementsEnableOriginRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminEntitlementsResource(_sdk).EnableOriginAsync(req, ct);
        }

        public Task<PlatformModels.EntitlementConfigInfo> GetConfigInfoAsync(
            AdminEntitlementsGetConfigInfoRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminEntitlementsResource(_sdk).GetConfigInfoAsync(req, ct);
        }

        public Task<PlatformModels.BulkEntitlementGrantResult> BulkGrantAsync(
            AdminEntitlementsBulkGrantRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminEntitlementsResource(_sdk).BulkGrantAsync(req, ct);
        }

        public Task<PlatformModels.BulkEntitlementRevokeResult> BulkRevokeAsync(
            AdminEntitlementsBulkRevokeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminEntitlementsResource(_sdk).BulkRevokeAsync(req, ct);
        }

        public Task<PlatformModels.EntitlementInfo> GetByIdAsync(
            AdminEntitlementsGetByIdRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminEntitlementsResource(_sdk).GetByIdAsync(req, ct);
        }

        public Task<PlatformModels.Ownership> CheckPlaystationOwnershipAsync(
            AdminEntitlementsCheckPlaystationOwnershipRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminEntitlementsResource(_sdk).CheckPlaystationOwnershipAsync(req, ct);
        }

        public Task<PlatformModels.PlatformOwnership> CheckXboxOwnershipAsync(
            AdminEntitlementsCheckXboxOwnershipRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminEntitlementsResource(_sdk).CheckXboxOwnershipAsync(req, ct);
        }

        public Task<PlatformModels.EntitlementPlatformConfigInfo> GetConfigAsync(
            AdminEntitlementsGetConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminEntitlementsResource(_sdk).GetConfigAsync(req, ct);
        }

        public Task<PlatformModels.EntitlementPlatformConfigInfo> UpdateConfigAsync(
            AdminEntitlementsUpdateConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminEntitlementsResource(_sdk).UpdateConfigAsync(req, ct);
        }

        public Task<PlatformModels.EntitlementPagingSlicedResult> ListAsync(
            AdminEntitlementsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminEntitlementsResource(_sdk).ListAsync(req, ct);
        }

        public Task<List<PlatformModels.StackableEntitlementInfo>> GrantAsync(
            AdminEntitlementsGrantRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminEntitlementsResource(_sdk).GrantAsync(req, ct);
        }

        public Task<PlatformModels.AppEntitlementInfo> GetAppAsync(
            AdminEntitlementsGetAppRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminEntitlementsResource(_sdk).GetAppAsync(req, ct);
        }

        public Task<PlatformModels.AppEntitlementPagingSlicedResult> ListByAppTypeAsync(
            AdminEntitlementsListByAppTypeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminEntitlementsResource(_sdk).ListByAppTypeAsync(req, ct);
        }

        public Task<List<PlatformModels.EntitlementInfo>> BulkGetAsync(
            AdminEntitlementsBulkGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminEntitlementsResource(_sdk).BulkGetAsync(req, ct);
        }

        public Task<PlatformModels.EntitlementInfo> GetItemAsync(
            AdminEntitlementsGetItemRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminEntitlementsResource(_sdk).GetItemAsync(req, ct);
        }

        public Task<List<PlatformModels.EntitlementInfo>> ListItemsAsync(
            AdminEntitlementsListItemsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminEntitlementsResource(_sdk).ListItemsAsync(req, ct);
        }

        public Task<PlatformModels.EntitlementInfo> GetSkuAsync(
            AdminEntitlementsGetSkuRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminEntitlementsResource(_sdk).GetSkuAsync(req, ct);
        }

        public Task<PlatformModels.Ownership> CheckOwnershipAnyAsync(
            AdminEntitlementsCheckOwnershipAnyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminEntitlementsResource(_sdk).CheckOwnershipAnyAsync(req, ct);
        }

        public Task<PlatformModels.Ownership> CheckOwnershipAnyItemAsync(
            AdminEntitlementsCheckOwnershipAnyItemRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminEntitlementsResource(_sdk).CheckOwnershipAnyItemAsync(req, ct);
        }

        public Task<PlatformModels.Ownership> CheckOwnershipByAppIdAsync(
            AdminEntitlementsCheckOwnershipByAppIdRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminEntitlementsResource(_sdk).CheckOwnershipByAppIdAsync(req, ct);
        }

        public Task<PlatformModels.TimedOwnership> CheckOwnershipByItemIdAsync(
            AdminEntitlementsCheckOwnershipByItemIdRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminEntitlementsResource(_sdk).CheckOwnershipByItemIdAsync(req, ct);
        }

        public Task<List<PlatformModels.EntitlementOwnership>> CheckOwnershipByItemIdsAsync(
            AdminEntitlementsCheckOwnershipByItemIdsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminEntitlementsResource(_sdk).CheckOwnershipByItemIdsAsync(req, ct);
        }

        public Task<PlatformModels.TimedOwnership> CheckOwnershipBySkuAsync(
            AdminEntitlementsCheckOwnershipBySkuRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminEntitlementsResource(_sdk).CheckOwnershipBySkuAsync(req, ct);
        }

        public Task<PlatformModels.BulkOperationResult> RevokeAllAsync(
            AdminEntitlementsRevokeAllRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminEntitlementsResource(_sdk).RevokeAllAsync(req, ct);
        }

        public Task<PlatformModels.BulkOperationResult> RevokeByIdsAsync(
            AdminEntitlementsRevokeByIdsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminEntitlementsResource(_sdk).RevokeByIdsAsync(req, ct);
        }

        public Task<PlatformModels.EntitlementInfo> GetAsync(
            AdminEntitlementsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminEntitlementsResource(_sdk).GetAsync(req, ct);
        }

        public Task<PlatformModels.EntitlementInfo> UpdateAsync(
            AdminEntitlementsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminEntitlementsResource(_sdk).UpdateAsync(req, ct);
        }

        public Task<PlatformModels.EntitlementDecrementResult> ConsumeAsync(
            AdminEntitlementsConsumeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminEntitlementsResource(_sdk).ConsumeAsync(req, ct);
        }

        public Task<PlatformModels.EntitlementInfo> DisableAsync(
            AdminEntitlementsDisableRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminEntitlementsResource(_sdk).DisableAsync(req, ct);
        }

        public Task<PlatformModels.EntitlementInfo> EnableAsync(
            AdminEntitlementsEnableRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminEntitlementsResource(_sdk).EnableAsync(req, ct);
        }

        public Task<List<PlatformModels.EntitlementHistoryInfo>> GetHistoryAsync(
            AdminEntitlementsGetHistoryRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminEntitlementsResource(_sdk).GetHistoryAsync(req, ct);
        }

        public Task<PlatformModels.EntitlementInfo> RevokeAsync(
            AdminEntitlementsRevokeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminEntitlementsResource(_sdk).RevokeAsync(req, ct);
        }

        public Task<PlatformModels.EntitlementIfc> RevokeByUseCountAsync(
            AdminEntitlementsRevokeByUseCountRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminEntitlementsResource(_sdk).RevokeByUseCountAsync(req, ct);
        }

        public Task<PlatformModels.EntitlementPrechekResult> CheckRevocationAsync(
            AdminEntitlementsCheckRevocationRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminEntitlementsResource(_sdk).CheckRevocationAsync(req, ct);
        }

        public Task<PlatformModels.EntitlementSoldResult> SellAsync(
            AdminEntitlementsSellRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminEntitlementsResource(_sdk).SellAsync(req, ct);
        }

    }


    public class PlatformFulfillmentsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformFulfillmentsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public PlatformFulfillmentsAdminAccessor Admin
        {
            get { return new PlatformFulfillmentsAdminAccessor(_sdk); }
        }

        public Task<PlatformModels.FulfillmentResult> RedeemCodeAsync(
            FulfillmentsRedeemCodeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new FulfillmentsResource(_sdk).RedeemCodeAsync(req, ct);
        }

    }

    public class PlatformFulfillmentsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformFulfillmentsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<PlatformModels.FulfillmentHistoryPagingSlicedResult> GetHistoryAsync(
            AdminFulfillmentsGetHistoryRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminFulfillmentsResource(_sdk).GetHistoryAsync(req, ct);
        }

        public Task<PlatformModels.FulfillmentResult> RedeemCodeAsync(
            AdminFulfillmentsRedeemCodeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminFulfillmentsResource(_sdk).RedeemCodeAsync(req, ct);
        }

        public Task<List<PlatformModels.FulfillmentItem>> CheckAsync(
            AdminFulfillmentsCheckRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminFulfillmentsResource(_sdk).CheckAsync(req, ct);
        }

        public Task<PlatformModels.FulfillmentPagingSlicedResult> ListAsync(
            AdminFulfillmentsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminFulfillmentsResource(_sdk).ListAsync(req, ct);
        }

        public Task<List<PlatformModels.FulfillmentV2Result>> BulkGrantAsync(
            AdminFulfillmentsBulkGrantRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminFulfillmentsResource(_sdk).BulkGrantAsync(req, ct);
        }

        public Task<PlatformModels.FulfillmentV2Result> GrantTransactionAsync(
            AdminFulfillmentsGrantTransactionRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminFulfillmentsResource(_sdk).GrantTransactionAsync(req, ct);
        }

        public Task<PlatformModels.FulfillmentHistoryInfo> GetLatestHistoryAsync(
            AdminFulfillmentsGetLatestHistoryRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminFulfillmentsResource(_sdk).GetLatestHistoryAsync(req, ct);
        }

        public Task<PlatformModels.FulfillmentV2Result> RetryAsync(
            AdminFulfillmentsRetryRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminFulfillmentsResource(_sdk).RetryAsync(req, ct);
        }

        public Task<PlatformModels.RevokeFulfillmentV2Result> RevokeAsync(
            AdminFulfillmentsRevokeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminFulfillmentsResource(_sdk).RevokeAsync(req, ct);
        }

    }


    public class PlatformClawbackAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformClawbackAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public PlatformClawbackAdminAccessor Admin
        {
            get { return new PlatformClawbackAdminAccessor(_sdk); }
        }

    }

    public class PlatformClawbackAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformClawbackAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<PlatformModels.IAPClawbackPagingSlicedResult> GetHistoryAsync(
            AdminClawbackGetHistoryRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminClawbackResource(_sdk).GetHistoryAsync(req, ct);
        }

        public Task<PlatformModels.ClawbackInfo> MockPlaystationEventAsync(
            AdminClawbackMockPlaystationEventRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminClawbackResource(_sdk).MockPlaystationEventAsync(req, ct);
        }

        public Task<PlatformModels.ClawbackInfo> MockXboxEventAsync(
            AdminClawbackMockXboxEventRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminClawbackResource(_sdk).MockXboxEventAsync(req, ct);
        }

    }


    public class PlatformIapAppleAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformIapAppleAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public PlatformIapAppleAdminAccessor Admin
        {
            get { return new PlatformIapAppleAdminAccessor(_sdk); }
        }

        public Task<PlatformModels.AppleIAPConfigVersionInfo> GetConfigVersionAsync(
            IapAppleGetConfigVersionRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new IapAppleResource(_sdk).GetConfigVersionAsync(req, ct);
        }

        [System.Obsolete("Deprecated: use GrantAsync() instead. This is API v1, an older version kept for compatibility.")]
        public Task GrantV1Async(
            IapAppleGrantV1Request req,
            System.Threading.CancellationToken ct = default)
        {
            return new IapAppleResource(_sdk).GrantV1Async(req, ct);
        }

        public Task GrantAsync(
            IapAppleGrantRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new IapAppleResource(_sdk).GrantAsync(req, ct);
        }

    }

    public class PlatformIapAppleAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformIapAppleAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<PlatformModels.AppleIAPConfigInfo> GetConfigAsync(
            AdminIapAppleGetConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapAppleResource(_sdk).GetConfigAsync(req, ct);
        }

        public Task<PlatformModels.AppleIAPConfigInfo> UpdateConfigAsync(
            AdminIapAppleUpdateConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapAppleResource(_sdk).UpdateConfigAsync(req, ct);
        }

        public Task DeleteConfigAsync(
            AdminIapAppleDeleteConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapAppleResource(_sdk).DeleteConfigAsync(req, ct);
        }

        public Task<PlatformModels.AppleIAPConfigInfo> UploadCertificateAsync(
            AdminIapAppleUploadCertificateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapAppleResource(_sdk).UploadCertificateAsync(req, ct);
        }

    }


    public class PlatformIapEpicgamesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformIapEpicgamesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public PlatformIapEpicgamesAdminAccessor Admin
        {
            get { return new PlatformIapEpicgamesAdminAccessor(_sdk); }
        }

        public Task<List<PlatformModels.EpicGamesReconcileResult>> SyncInventoryAsync(
            IapEpicgamesSyncInventoryRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new IapEpicgamesResource(_sdk).SyncInventoryAsync(req, ct);
        }

    }

    public class PlatformIapEpicgamesAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformIapEpicgamesAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<PlatformModels.EpicGamesIAPConfigInfo> GetConfigAsync(
            AdminIapEpicgamesGetConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapEpicgamesResource(_sdk).GetConfigAsync(req, ct);
        }

        public Task<PlatformModels.EpicGamesIAPConfigInfo> UpdateConfigAsync(
            AdminIapEpicgamesUpdateConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapEpicgamesResource(_sdk).UpdateConfigAsync(req, ct);
        }

        public Task DeleteConfigAsync(
            AdminIapEpicgamesDeleteConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapEpicgamesResource(_sdk).DeleteConfigAsync(req, ct);
        }

    }


    public class PlatformIapGoogleAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformIapGoogleAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public PlatformIapGoogleAdminAccessor Admin
        {
            get { return new PlatformIapGoogleAdminAccessor(_sdk); }
        }

        public Task<PlatformModels.GoogleReceiptResolveResult> GrantAsync(
            IapGoogleGrantRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new IapGoogleResource(_sdk).GrantAsync(req, ct);
        }

    }

    public class PlatformIapGoogleAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformIapGoogleAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<PlatformModels.GoogleIAPConfigInfo> GetConfigAsync(
            AdminIapGoogleGetConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapGoogleResource(_sdk).GetConfigAsync(req, ct);
        }

        public Task<PlatformModels.GoogleIAPConfigInfo> UpdateConfigAsync(
            AdminIapGoogleUpdateConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapGoogleResource(_sdk).UpdateConfigAsync(req, ct);
        }

        public Task DeleteConfigAsync(
            AdminIapGoogleDeleteConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapGoogleResource(_sdk).DeleteConfigAsync(req, ct);
        }

        public Task<PlatformModels.GoogleIAPConfigInfo> UploadCertificateAsync(
            AdminIapGoogleUploadCertificateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapGoogleResource(_sdk).UploadCertificateAsync(req, ct);
        }

    }


    public class PlatformIapAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformIapAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public PlatformIapAdminAccessor Admin
        {
            get { return new PlatformIapAdminAccessor(_sdk); }
        }

        public Task<PlatformModels.IAPItemMappingInfo> GetItemMappingAsync(
            IapGetItemMappingRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new IapResource(_sdk).GetItemMappingAsync(req, ct);
        }

    }

    public class PlatformIapAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformIapAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<PlatformModels.IAPItemConfigInfo> GetItemConfigAsync(
            AdminIapGetItemConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapResource(_sdk).GetItemConfigAsync(req, ct);
        }

        public Task<PlatformModels.IAPItemConfigInfo> UpdateItemConfigAsync(
            AdminIapUpdateItemConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapResource(_sdk).UpdateItemConfigAsync(req, ct);
        }

        public Task DeleteItemAsync(
            AdminIapDeleteItemRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapResource(_sdk).DeleteItemAsync(req, ct);
        }

        public Task<PlatformModels.IAPOrderInfo> RefundAsync(
            AdminIapRefundRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapResource(_sdk).RefundAsync(req, ct);
        }

        public Task<List<PlatformModels.IAPOrderConsumeDetailInfo>> GetOrderDetailsAsync(
            AdminIapGetOrderDetailsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapResource(_sdk).GetOrderDetailsAsync(req, ct);
        }

        public Task<PlatformModels.IAPOrderPagingSlicedResult> ListAsync(
            AdminIapListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapResource(_sdk).ListAsync(req, ct);
        }

        public Task<PlatformModels.IAPOrderPagingSlicedResult> ListAllAsync(
            AdminIapListAllRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapResource(_sdk).ListAllAsync(req, ct);
        }

        public Task<PlatformModels.IAPConsumeHistoryPagingSlicedResult> GetConsumeHistoryAsync(
            AdminIapGetConsumeHistoryRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapResource(_sdk).GetConsumeHistoryAsync(req, ct);
        }

        public Task MockGrantAsync(
            AdminIapMockGrantRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapResource(_sdk).MockGrantAsync(req, ct);
        }

        public Task<List<PlatformModels.IAPOrderLineItemInfo>> ListOrderLineItemsAsync(
            AdminIapListOrderLineItemsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapResource(_sdk).ListOrderLineItemsAsync(req, ct);
        }

    }


    public class PlatformIapOculusAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformIapOculusAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public PlatformIapOculusAdminAccessor Admin
        {
            get { return new PlatformIapOculusAdminAccessor(_sdk); }
        }

        public Task<List<PlatformModels.ThirdPartySubscriptionTransactionInfo>> SyncSubscriptionsAsync(
            IapOculusSyncSubscriptionsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new IapOculusResource(_sdk).SyncSubscriptionsAsync(req, ct);
        }

        public Task<List<PlatformModels.OculusReconcileResult>> SyncConsumableAsync(
            IapOculusSyncConsumableRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new IapOculusResource(_sdk).SyncConsumableAsync(req, ct);
        }

    }

    public class PlatformIapOculusAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformIapOculusAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<PlatformModels.OculusIAPConfigInfo> GetConfigAsync(
            AdminIapOculusGetConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapOculusResource(_sdk).GetConfigAsync(req, ct);
        }

        public Task<PlatformModels.OculusIAPConfigInfo> UpdateConfigAsync(
            AdminIapOculusUpdateConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapOculusResource(_sdk).UpdateConfigAsync(req, ct);
        }

        public Task DeleteConfigAsync(
            AdminIapOculusDeleteConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapOculusResource(_sdk).DeleteConfigAsync(req, ct);
        }

        public Task<List<PlatformModels.ThirdPartySubscriptionTransactionInfo>> SyncSubscriptionsAsync(
            AdminIapOculusSyncSubscriptionsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapOculusResource(_sdk).SyncSubscriptionsAsync(req, ct);
        }

    }


    public class PlatformIapSubscriptionsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformIapSubscriptionsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public PlatformIapSubscriptionsAdminAccessor Admin
        {
            get { return new PlatformIapSubscriptionsAdminAccessor(_sdk); }
        }

        public Task<PlatformModels.ThirdPartyUserSubscriptionPagingSlicedResult> ListPlatformAsync(
            IapSubscriptionsListPlatformRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new IapSubscriptionsResource(_sdk).ListPlatformAsync(req, ct);
        }

    }

    public class PlatformIapSubscriptionsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformIapSubscriptionsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<List<PlatformModels.ThirdPartySubscriptionGroupInfo>> ListOculusGroupsAsync(
            AdminIapSubscriptionsListOculusGroupsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapSubscriptionsResource(_sdk).ListOculusGroupsAsync(req, ct);
        }

        public Task<PlatformModels.ThirdPartySubscriptionGroupInfo> CreateOculusGroupAsync(
            AdminIapSubscriptionsCreateOculusGroupRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapSubscriptionsResource(_sdk).CreateOculusGroupAsync(req, ct);
        }

        public Task DeleteOculusGroupAsync(
            AdminIapSubscriptionsDeleteOculusGroupRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapSubscriptionsResource(_sdk).DeleteOculusGroupAsync(req, ct);
        }

        public Task<List<PlatformModels.ThirdPartySubscriptionTierInfo>> ListOculusTiersAsync(
            AdminIapSubscriptionsListOculusTiersRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapSubscriptionsResource(_sdk).ListOculusTiersAsync(req, ct);
        }

        public Task<PlatformModels.ThirdPartySubscriptionTierInfo> CreateOculusTierAsync(
            AdminIapSubscriptionsCreateOculusTierRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapSubscriptionsResource(_sdk).CreateOculusTierAsync(req, ct);
        }

        public Task DeleteOculusTierAsync(
            AdminIapSubscriptionsDeleteOculusTierRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapSubscriptionsResource(_sdk).DeleteOculusTierAsync(req, ct);
        }

        public Task<PlatformModels.ThirdPartyUserSubscriptionPagingSlicedResult> ListAllAsync(
            AdminIapSubscriptionsListAllRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapSubscriptionsResource(_sdk).ListAllAsync(req, ct);
        }

        public Task<PlatformModels.ThirdPartyUserSubscriptionPagingSlicedResult> ListAsync(
            AdminIapSubscriptionsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapSubscriptionsResource(_sdk).ListAsync(req, ct);
        }

        public Task<PlatformModels.ThirdPartySubscriptionOwnership> CheckOwnershipByGroupIdAsync(
            AdminIapSubscriptionsCheckOwnershipByGroupIdRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapSubscriptionsResource(_sdk).CheckOwnershipByGroupIdAsync(req, ct);
        }

        public Task<PlatformModels.ThirdPartySubscriptionOwnership> CheckOwnershipByProductIdAsync(
            AdminIapSubscriptionsCheckOwnershipByProductIdRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapSubscriptionsResource(_sdk).CheckOwnershipByProductIdAsync(req, ct);
        }

        public Task<PlatformModels.ThirdPartySubscriptionTransactionPagingSlicedResult> ListStransactionsAsync(
            AdminIapSubscriptionsListStransactionsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapSubscriptionsResource(_sdk).ListStransactionsAsync(req, ct);
        }

        public Task<PlatformModels.ThirdPartySubscriptionTransactionInfo> GetTransactionAsync(
            AdminIapSubscriptionsGetTransactionRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapSubscriptionsResource(_sdk).GetTransactionAsync(req, ct);
        }

        public Task<PlatformModels.ThirdPartySubscriptionTransactionHistoryPagingSlicedResult> GetTransactionHistoryAsync(
            AdminIapSubscriptionsGetTransactionHistoryRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapSubscriptionsResource(_sdk).GetTransactionHistoryAsync(req, ct);
        }

        public Task<PlatformModels.ThirdPartySubscriptionTransactionInfo> SyncTransactionAsync(
            AdminIapSubscriptionsSyncTransactionRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapSubscriptionsResource(_sdk).SyncTransactionAsync(req, ct);
        }

        public Task<PlatformModels.ThirdPartyUserSubscriptionInfo> GetAsync(
            AdminIapSubscriptionsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapSubscriptionsResource(_sdk).GetAsync(req, ct);
        }

        public Task<PlatformModels.ThirdPartyUserSubscriptionInfo> SyncAsync(
            AdminIapSubscriptionsSyncRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapSubscriptionsResource(_sdk).SyncAsync(req, ct);
        }

    }


    public class PlatformIapPlaystationAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformIapPlaystationAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public PlatformIapPlaystationAdminAccessor Admin
        {
            get { return new PlatformIapPlaystationAdminAccessor(_sdk); }
        }

        public Task<List<PlatformModels.PlayStationReconcileResult>> SyncStoreEntitlementsAsync(
            IapPlaystationSyncStoreEntitlementsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new IapPlaystationResource(_sdk).SyncStoreEntitlementsAsync(req, ct);
        }

        public Task<List<PlatformModels.PlayStationReconcileResult>> SyncStoreEntitlementsMultiAsync(
            IapPlaystationSyncStoreEntitlementsMultiRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new IapPlaystationResource(_sdk).SyncStoreEntitlementsMultiAsync(req, ct);
        }

    }

    public class PlatformIapPlaystationAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformIapPlaystationAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<PlatformModels.PlayStationIAPConfigInfo> GetConfigAsync(
            AdminIapPlaystationGetConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapPlaystationResource(_sdk).GetConfigAsync(req, ct);
        }

        public Task<PlatformModels.PlayStationIAPConfigInfo> UpdateConfigAsync(
            AdminIapPlaystationUpdateConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapPlaystationResource(_sdk).UpdateConfigAsync(req, ct);
        }

        public Task DeleteConfigAsync(
            AdminIapPlaystationDeleteConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapPlaystationResource(_sdk).DeleteConfigAsync(req, ct);
        }

        public Task<PlatformModels.TestResult> ValidateExistingConfigAsync(
            AdminIapPlaystationValidateExistingConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapPlaystationResource(_sdk).ValidateExistingConfigAsync(req, ct);
        }

        public Task<PlatformModels.TestResult> ValidateConfigAsync(
            AdminIapPlaystationValidateConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapPlaystationResource(_sdk).ValidateConfigAsync(req, ct);
        }

    }


    public class PlatformIapSteamAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformIapSteamAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public PlatformIapSteamAdminAccessor Admin
        {
            get { return new PlatformIapSteamAdminAccessor(_sdk); }
        }

        public Task SyncInventoryAsync(
            IapSteamSyncInventoryRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new IapSteamResource(_sdk).SyncInventoryAsync(req, ct);
        }

        public Task<PlatformModels.IAPOrderShortInfo> SyncAbnormalTransactionsAsync(
            IapSteamSyncAbnormalTransactionsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new IapSteamResource(_sdk).SyncAbnormalTransactionsAsync(req, ct);
        }

        public Task<PlatformModels.IAPOrderShortInfo> SyncTransactionAsync(
            IapSteamSyncTransactionRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new IapSteamResource(_sdk).SyncTransactionAsync(req, ct);
        }

    }

    public class PlatformIapSteamAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformIapSteamAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<PlatformModels.SteamIAPConfig> GetConfigAsync(
            AdminIapSteamGetConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapSteamResource(_sdk).GetConfigAsync(req, ct);
        }

        public Task<PlatformModels.SteamIAPConfigInfo> UpdateConfigAsync(
            AdminIapSteamUpdateConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapSteamResource(_sdk).UpdateConfigAsync(req, ct);
        }

        public Task DeleteConfigAsync(
            AdminIapSteamDeleteConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapSteamResource(_sdk).DeleteConfigAsync(req, ct);
        }

        public Task<PlatformModels.SteamAbnormalTransactionPagingSlicedResult> ListAbnormalTransactionsAsync(
            AdminIapSteamListAbnormalTransactionsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapSteamResource(_sdk).ListAbnormalTransactionsAsync(req, ct);
        }

        public Task<List<PlatformModels.SteamReportJobInfo>> GetJobAsync(
            AdminIapSteamGetJobRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapSteamResource(_sdk).GetJobAsync(req, ct);
        }

        public Task<PlatformModels.SteamReportJobInfo> ResetJobAsync(
            AdminIapSteamResetJobRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapSteamResource(_sdk).ResetJobAsync(req, ct);
        }

        public Task<PlatformModels.SteamReportInfoPagingSlicedResult> GetHistoryAsync(
            AdminIapSteamGetHistoryRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapSteamResource(_sdk).GetHistoryAsync(req, ct);
        }

        public Task<PlatformModels.IAPOrderShortInfo> SyncAbnormalTransactionsAsync(
            AdminIapSteamSyncAbnormalTransactionsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapSteamResource(_sdk).SyncAbnormalTransactionsAsync(req, ct);
        }

        public Task<PlatformModels.IAPOrderShortInfo> SyncTransactionAsync(
            AdminIapSteamSyncTransactionRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapSteamResource(_sdk).SyncTransactionAsync(req, ct);
        }

    }


    public class PlatformIapTwitchAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformIapTwitchAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public PlatformIapTwitchAdminAccessor Admin
        {
            get { return new PlatformIapTwitchAdminAccessor(_sdk); }
        }

        public Task<List<PlatformModels.TwitchSyncResult>> SyncMyDropsAsync(
            IapTwitchSyncMyDropsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new IapTwitchResource(_sdk).SyncMyDropsAsync(req, ct);
        }

        public Task SyncDropsAsync(
            IapTwitchSyncDropsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new IapTwitchResource(_sdk).SyncDropsAsync(req, ct);
        }

    }

    public class PlatformIapTwitchAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformIapTwitchAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<PlatformModels.TwitchIAPConfigInfo> GetConfigAsync(
            AdminIapTwitchGetConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapTwitchResource(_sdk).GetConfigAsync(req, ct);
        }

        public Task<PlatformModels.TwitchIAPConfigInfo> UpdateConfigAsync(
            AdminIapTwitchUpdateConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapTwitchResource(_sdk).UpdateConfigAsync(req, ct);
        }

        public Task DeleteConfigAsync(
            AdminIapTwitchDeleteConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapTwitchResource(_sdk).DeleteConfigAsync(req, ct);
        }

        public Task SyncDropsAsync(
            AdminIapTwitchSyncDropsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapTwitchResource(_sdk).SyncDropsAsync(req, ct);
        }

    }


    public class PlatformIapXboxAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformIapXboxAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public PlatformIapXboxAdminAccessor Admin
        {
            get { return new PlatformIapXboxAdminAccessor(_sdk); }
        }

        public Task<List<PlatformModels.XblReconcileResult>> SyncInventoryAsync(
            IapXboxSyncInventoryRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new IapXboxResource(_sdk).SyncInventoryAsync(req, ct);
        }

    }

    public class PlatformIapXboxAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformIapXboxAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<PlatformModels.XblIAPConfigInfo> GetConfigAsync(
            AdminIapXboxGetConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapXboxResource(_sdk).GetConfigAsync(req, ct);
        }

        public Task<PlatformModels.XblIAPConfigInfo> UpdateConfigAsync(
            AdminIapXboxUpdateConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapXboxResource(_sdk).UpdateConfigAsync(req, ct);
        }

        public Task DeleteConfigAsync(
            AdminIapXboxDeleteConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapXboxResource(_sdk).DeleteConfigAsync(req, ct);
        }

        public Task<PlatformModels.XblIAPConfigInfo> UploadCertificateAsync(
            AdminIapXboxUploadCertificateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapXboxResource(_sdk).UploadCertificateAsync(req, ct);
        }

    }


    public class PlatformIapNotificationsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformIapNotificationsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public PlatformIapNotificationsAdminAccessor Admin
        {
            get { return new PlatformIapNotificationsAdminAccessor(_sdk); }
        }

    }

    public class PlatformIapNotificationsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformIapNotificationsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<PlatformModels.NotificationPagingSlicedResult> ListAsync(
            AdminIapNotificationsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIapNotificationsResource(_sdk).ListAsync(req, ct);
        }

    }


    public class PlatformInvoicesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformInvoicesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public PlatformInvoicesAdminAccessor Admin
        {
            get { return new PlatformInvoicesAdminAccessor(_sdk); }
        }

    }

    public class PlatformInvoicesAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformInvoicesAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<System.IO.Stream> DownloadAsync(
            AdminInvoicesDownloadRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminInvoicesResource(_sdk).DownloadAsync(req, ct);
        }

        public Task<PlatformModels.InvoiceSummary> GenerateSummaryAsync(
            AdminInvoicesGenerateSummaryRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminInvoicesResource(_sdk).GenerateSummaryAsync(req, ct);
        }

    }


    public class PlatformKeyGroupsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformKeyGroupsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public PlatformKeyGroupsAdminAccessor Admin
        {
            get { return new PlatformKeyGroupsAdminAccessor(_sdk); }
        }

    }

    public class PlatformKeyGroupsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformKeyGroupsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<PlatformModels.KeyGroupPagingSlicedResult> ListAsync(
            AdminKeyGroupsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminKeyGroupsResource(_sdk).ListAsync(req, ct);
        }

        public Task<PlatformModels.KeyGroupInfo> CreateAsync(
            AdminKeyGroupsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminKeyGroupsResource(_sdk).CreateAsync(req, ct);
        }

        public Task<PlatformModels.KeyGroupInfo> GetAsync(
            AdminKeyGroupsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminKeyGroupsResource(_sdk).GetAsync(req, ct);
        }

        public Task<PlatformModels.KeyGroupInfo> UpdateAsync(
            AdminKeyGroupsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminKeyGroupsResource(_sdk).UpdateAsync(req, ct);
        }

        public Task<PlatformModels.KeyGroupDynamicInfo> GetDynamicAsync(
            AdminKeyGroupsGetDynamicRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminKeyGroupsResource(_sdk).GetDynamicAsync(req, ct);
        }

        public Task<PlatformModels.KeyPagingSliceResult> ListKeysAsync(
            AdminKeyGroupsListKeysRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminKeyGroupsResource(_sdk).ListKeysAsync(req, ct);
        }

        public Task<PlatformModels.BulkOperationResult> UploadKeysAsync(
            AdminKeyGroupsUploadKeysRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminKeyGroupsResource(_sdk).UploadKeysAsync(req, ct);
        }

    }


    public class PlatformOrdersAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformOrdersAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public PlatformOrdersAdminAccessor Admin
        {
            get { return new PlatformOrdersAdminAccessor(_sdk); }
        }

        public Task<PlatformModels.OrderPagingSlicedResult> ListUserAsync(
            OrdersListUserRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new OrdersResource(_sdk).ListUserAsync(req, ct);
        }

        public Task<PlatformModels.OrderInfo> CreateAsync(
            OrdersCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new OrdersResource(_sdk).CreateAsync(req, ct);
        }

        public Task<PlatformModels.OrderDiscountPreviewResponse> PreviewPriceAsync(
            OrdersPreviewPriceRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new OrdersResource(_sdk).PreviewPriceAsync(req, ct);
        }

        public Task<PlatformModels.OrderInfo> GetUserAsync(
            OrdersGetUserRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new OrdersResource(_sdk).GetUserAsync(req, ct);
        }

        public Task<PlatformModels.OrderInfo> CancelAsync(
            OrdersCancelRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new OrdersResource(_sdk).CancelAsync(req, ct);
        }

        public Task<List<PlatformModels.OrderHistoryInfo>> GetHistoryAsync(
            OrdersGetHistoryRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new OrdersResource(_sdk).GetHistoryAsync(req, ct);
        }

        public Task<System.IO.Stream> DownloadReceiptAsync(
            OrdersDownloadReceiptRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new OrdersResource(_sdk).DownloadReceiptAsync(req, ct);
        }

    }

    public class PlatformOrdersAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformOrdersAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<PlatformModels.OrderPagingResult> ListAsync(
            AdminOrdersListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminOrdersResource(_sdk).ListAsync(req, ct);
        }

        public Task<PlatformModels.OrderStatistics> GetStatisticsAsync(
            AdminOrdersGetStatisticsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminOrdersResource(_sdk).GetStatisticsAsync(req, ct);
        }

        public Task<PlatformModels.OrderInfo> GetAsync(
            AdminOrdersGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminOrdersResource(_sdk).GetAsync(req, ct);
        }

        public Task<PlatformModels.OrderInfo> RefundAsync(
            AdminOrdersRefundRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminOrdersResource(_sdk).RefundAsync(req, ct);
        }

        public Task<PlatformModels.OrderPagingSlicedResult> ListUserAsync(
            AdminOrdersListUserRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminOrdersResource(_sdk).ListUserAsync(req, ct);
        }

        public Task<PlatformModels.OrderInfo> CreateAsync(
            AdminOrdersCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminOrdersResource(_sdk).CreateAsync(req, ct);
        }

        public Task<PlatformModels.PurchasedItemCount> GetItemCountAsync(
            AdminOrdersGetItemCountRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminOrdersResource(_sdk).GetItemCountAsync(req, ct);
        }

        public Task<PlatformModels.OrderInfo> GetUserAsync(
            AdminOrdersGetUserRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminOrdersResource(_sdk).GetUserAsync(req, ct);
        }

        public Task<PlatformModels.OrderInfo> UpdateStatusAsync(
            AdminOrdersUpdateStatusRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminOrdersResource(_sdk).UpdateStatusAsync(req, ct);
        }

        public Task<PlatformModels.OrderInfo> GrantAsync(
            AdminOrdersGrantRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminOrdersResource(_sdk).GrantAsync(req, ct);
        }

        public Task<List<PlatformModels.OrderHistoryInfo>> GetHistoryAsync(
            AdminOrdersGetHistoryRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminOrdersResource(_sdk).GetHistoryAsync(req, ct);
        }

        public Task ProcessNotificationAsync(
            AdminOrdersProcessNotificationRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminOrdersResource(_sdk).ProcessNotificationAsync(req, ct);
        }

        public Task<System.IO.Stream> DownloadReceiptAsync(
            AdminOrdersDownloadReceiptRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminOrdersResource(_sdk).DownloadReceiptAsync(req, ct);
        }

        public Task<PlatformModels.OrderSyncResult> SyncAsync(
            AdminOrdersSyncRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminOrdersResource(_sdk).SyncAsync(req, ct);
        }

    }


    public class PlatformPaymentConfigAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformPaymentConfigAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public PlatformPaymentConfigAdminAccessor Admin
        {
            get { return new PlatformPaymentConfigAdminAccessor(_sdk); }
        }

    }

    public class PlatformPaymentConfigAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformPaymentConfigAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<PlatformModels.PaymentDomainWhitelistConfigInfo> GetDomainAllowListAsync(
            AdminPaymentConfigGetDomainAllowListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentConfigResource(_sdk).GetDomainAllowListAsync(req, ct);
        }

        public Task<PlatformModels.PaymentDomainWhitelistConfigInfo> UpdateDomainAllowListAsync(
            AdminPaymentConfigUpdateDomainAllowListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentConfigResource(_sdk).UpdateDomainAllowListAsync(req, ct);
        }

        public Task<PlatformModels.TestResult> CheckAdyenAsync(
            AdminPaymentConfigCheckAdyenRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentConfigResource(_sdk).CheckAdyenAsync(req, ct);
        }

        public Task<PlatformModels.TestResult> CheckAlipayAsync(
            AdminPaymentConfigCheckAlipayRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentConfigResource(_sdk).CheckAlipayAsync(req, ct);
        }

        public Task<PlatformModels.TestResult> CheckCheckoutAsync(
            AdminPaymentConfigCheckCheckoutRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentConfigResource(_sdk).CheckCheckoutAsync(req, ct);
        }

        public Task<PlatformModels.PaymentMerchantConfigInfo> GetMatchedMerchantAsync(
            AdminPaymentConfigGetMatchedMerchantRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentConfigResource(_sdk).GetMatchedMerchantAsync(req, ct);
        }

        public Task<PlatformModels.TestResult> CheckNeonpayAsync(
            AdminPaymentConfigCheckNeonpayRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentConfigResource(_sdk).CheckNeonpayAsync(req, ct);
        }

        public Task<PlatformModels.TestResult> CheckPaypalAsync(
            AdminPaymentConfigCheckPaypalRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentConfigResource(_sdk).CheckPaypalAsync(req, ct);
        }

        public Task<PlatformModels.TestResult> CheckStripeAsync(
            AdminPaymentConfigCheckStripeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentConfigResource(_sdk).CheckStripeAsync(req, ct);
        }

        public Task<PlatformModels.TestResult> CheckWxpayAsync(
            AdminPaymentConfigCheckWxpayRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentConfigResource(_sdk).CheckWxpayAsync(req, ct);
        }

        public Task<PlatformModels.TestResult> CheckXsollaAsync(
            AdminPaymentConfigCheckXsollaRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentConfigResource(_sdk).CheckXsollaAsync(req, ct);
        }

        public Task<PlatformModels.PaymentMerchantConfigInfo> GetMerchantAsync(
            AdminPaymentConfigGetMerchantRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentConfigResource(_sdk).GetMerchantAsync(req, ct);
        }

        public Task<PlatformModels.PaymentMerchantConfigInfo> UpdateAdyenAsync(
            AdminPaymentConfigUpdateAdyenRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentConfigResource(_sdk).UpdateAdyenAsync(req, ct);
        }

        public Task<PlatformModels.TestResult> CheckAdyenByIdAsync(
            AdminPaymentConfigCheckAdyenByIdRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentConfigResource(_sdk).CheckAdyenByIdAsync(req, ct);
        }

        public Task<PlatformModels.PaymentMerchantConfigInfo> UpdateAlipayAsync(
            AdminPaymentConfigUpdateAlipayRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentConfigResource(_sdk).UpdateAlipayAsync(req, ct);
        }

        public Task<PlatformModels.TestResult> CheckAlipayByIdAsync(
            AdminPaymentConfigCheckAlipayByIdRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentConfigResource(_sdk).CheckAlipayByIdAsync(req, ct);
        }

        public Task<PlatformModels.PaymentMerchantConfigInfo> UpdateCheckoutAsync(
            AdminPaymentConfigUpdateCheckoutRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentConfigResource(_sdk).UpdateCheckoutAsync(req, ct);
        }

        public Task<PlatformModels.TestResult> CheckCheckoutByIdAsync(
            AdminPaymentConfigCheckCheckoutByIdRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentConfigResource(_sdk).CheckCheckoutByIdAsync(req, ct);
        }

        public Task<PlatformModels.PaymentMerchantConfigInfo> UpdateNeonpayAsync(
            AdminPaymentConfigUpdateNeonpayRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentConfigResource(_sdk).UpdateNeonpayAsync(req, ct);
        }

        public Task<PlatformModels.TestResult> CheckNeonpayByIdAsync(
            AdminPaymentConfigCheckNeonpayByIdRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentConfigResource(_sdk).CheckNeonpayByIdAsync(req, ct);
        }

        public Task<PlatformModels.PaymentMerchantConfigInfo> UpdatePaypalAsync(
            AdminPaymentConfigUpdatePaypalRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentConfigResource(_sdk).UpdatePaypalAsync(req, ct);
        }

        public Task<PlatformModels.TestResult> CheckPaypalByIdAsync(
            AdminPaymentConfigCheckPaypalByIdRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentConfigResource(_sdk).CheckPaypalByIdAsync(req, ct);
        }

        public Task<PlatformModels.PaymentMerchantConfigInfo> UpdateStripeAsync(
            AdminPaymentConfigUpdateStripeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentConfigResource(_sdk).UpdateStripeAsync(req, ct);
        }

        public Task<PlatformModels.TestResult> CheckStripeByIdAsync(
            AdminPaymentConfigCheckStripeByIdRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentConfigResource(_sdk).CheckStripeByIdAsync(req, ct);
        }

        public Task<PlatformModels.PaymentMerchantConfigInfo> UpdateWxpayAsync(
            AdminPaymentConfigUpdateWxpayRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentConfigResource(_sdk).UpdateWxpayAsync(req, ct);
        }

        public Task<PlatformModels.PaymentMerchantConfigInfo> UpdateWxpayCertificateAsync(
            AdminPaymentConfigUpdateWxpayCertificateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentConfigResource(_sdk).UpdateWxpayCertificateAsync(req, ct);
        }

        public Task<PlatformModels.TestResult> CheckWxpayByIdAsync(
            AdminPaymentConfigCheckWxpayByIdRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentConfigResource(_sdk).CheckWxpayByIdAsync(req, ct);
        }

        public Task<PlatformModels.PaymentMerchantConfigInfo> UpdateXsollaAsync(
            AdminPaymentConfigUpdateXsollaRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentConfigResource(_sdk).UpdateXsollaAsync(req, ct);
        }

        public Task<PlatformModels.TestResult> CheckXsollaByIdAsync(
            AdminPaymentConfigCheckXsollaByIdRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentConfigResource(_sdk).CheckXsollaByIdAsync(req, ct);
        }

        public Task<PlatformModels.PaymentMerchantConfigInfo> UpdateXsollaUiAsync(
            AdminPaymentConfigUpdateXsollaUiRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentConfigResource(_sdk).UpdateXsollaUiAsync(req, ct);
        }

        public Task<PlatformModels.PaymentProviderConfigPagingSlicedResult> ListProvidersAsync(
            AdminPaymentConfigListProvidersRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentConfigResource(_sdk).ListProvidersAsync(req, ct);
        }

        public Task<PlatformModels.PaymentProviderConfigInfo> CreateProviderAsync(
            AdminPaymentConfigCreateProviderRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentConfigResource(_sdk).CreateProviderAsync(req, ct);
        }

        public Task<List<string>> ListAggregateProvidersAsync(
            AdminPaymentConfigListAggregateProvidersRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentConfigResource(_sdk).ListAggregateProvidersAsync(req, ct);
        }

        public Task<PlatformModels.PaymentProviderConfigInfo> GetMatchedProviderAsync(
            AdminPaymentConfigGetMatchedProviderRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentConfigResource(_sdk).GetMatchedProviderAsync(req, ct);
        }

        public Task<List<string>> ListSpecialProvidersAsync(
            AdminPaymentConfigListSpecialProvidersRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentConfigResource(_sdk).ListSpecialProvidersAsync(req, ct);
        }

        public Task<PlatformModels.PaymentProviderConfigInfo> UpdateProviderAsync(
            AdminPaymentConfigUpdateProviderRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentConfigResource(_sdk).UpdateProviderAsync(req, ct);
        }

        public Task DeleteProviderAsync(
            AdminPaymentConfigDeleteProviderRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentConfigResource(_sdk).DeleteProviderAsync(req, ct);
        }

        public Task<PlatformModels.PaymentTaxConfigInfo> GetTaxAsync(
            AdminPaymentConfigGetTaxRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentConfigResource(_sdk).GetTaxAsync(req, ct);
        }

        public Task<PlatformModels.PaymentTaxConfigInfo> UpdateTaxAsync(
            AdminPaymentConfigUpdateTaxRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentConfigResource(_sdk).UpdateTaxAsync(req, ct);
        }

    }


    public class PlatformPaymentAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformPaymentAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public PlatformPaymentAdminAccessor Admin
        {
            get { return new PlatformPaymentAdminAccessor(_sdk); }
        }

    }

    public class PlatformPaymentAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformPaymentAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<PlatformModels.PaymentNotificationPagingSlicedResult> ListNotificationsAsync(
            AdminPaymentListNotificationsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentResource(_sdk).ListNotificationsAsync(req, ct);
        }

        public Task<PlatformModels.PaymentOrderPagingSlicedResult> ListOrdersAsync(
            AdminPaymentListOrdersRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentResource(_sdk).ListOrdersAsync(req, ct);
        }

        public Task<List<string>> ListOrdersByExternalTransactionIdAsync(
            AdminPaymentListOrdersByExternalTransactionIdRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentResource(_sdk).ListOrdersByExternalTransactionIdAsync(req, ct);
        }

        public Task<PlatformModels.PaymentOrderInfo> GetOrderAsync(
            AdminPaymentGetOrderRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentResource(_sdk).GetOrderAsync(req, ct);
        }

        public Task<PlatformModels.PaymentOrderInfo> ChargeAsync(
            AdminPaymentChargeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentResource(_sdk).ChargeAsync(req, ct);
        }

        public Task<PlatformModels.NotificationProcessResult> MockNotificationAsync(
            AdminPaymentMockNotificationRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentResource(_sdk).MockNotificationAsync(req, ct);
        }

        public Task<PlatformModels.PaymentOrderChargeStatus> GetStatusAsync(
            AdminPaymentGetStatusRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentResource(_sdk).GetStatusAsync(req, ct);
        }

        public Task<PlatformModels.PaymentOrderInfo> CreateAsync(
            AdminPaymentCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentResource(_sdk).CreateAsync(req, ct);
        }

        public Task<PlatformModels.PaymentOrderInfo> RefundOrderAsync(
            AdminPaymentRefundOrderRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentResource(_sdk).RefundOrderAsync(req, ct);
        }

    }


    public class PlatformPaymentsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformPaymentsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public PlatformPaymentsAdminAccessor Admin
        {
            get { return new PlatformPaymentsAdminAccessor(_sdk); }
        }

    }

    public class PlatformPaymentsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformPaymentsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<PlatformModels.PaymentOrderCreateResult> CreatePlatformOrderAsync(
            AdminPaymentsCreatePlatformOrderRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentsResource(_sdk).CreatePlatformOrderAsync(req, ct);
        }

        public Task<PlatformModels.PaymentOrderRefundResult> RefundPlatformOrderAsync(
            AdminPaymentsRefundPlatformOrderRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentsResource(_sdk).RefundPlatformOrderAsync(req, ct);
        }

        public Task<PlatformModels.PaymentOrderSyncResult> SyncPlatformOrdersAsync(
            AdminPaymentsSyncPlatformOrdersRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPaymentsResource(_sdk).SyncPlatformOrdersAsync(req, ct);
        }

    }


    public class PlatformWalletsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformWalletsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public PlatformWalletsAdminAccessor Admin
        {
            get { return new PlatformWalletsAdminAccessor(_sdk); }
        }

        public Task<PlatformModels.PlatformWallet> GetMyByCurrencyAsync(
            WalletsGetMyByCurrencyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new WalletsResource(_sdk).GetMyByCurrencyAsync(req, ct);
        }

        public Task<PlatformModels.PlatformWallet> GetAsync(
            WalletsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new WalletsResource(_sdk).GetAsync(req, ct);
        }

        public Task<PlatformModels.WalletTransactionPagingSlicedResult> ListTransactionsAsync(
            WalletsListTransactionsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new WalletsResource(_sdk).ListTransactionsAsync(req, ct);
        }

    }

    public class PlatformWalletsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformWalletsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<PlatformModels.PlatformWalletConfigInfo> GetPlatformConfigAsync(
            AdminWalletsGetPlatformConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminWalletsResource(_sdk).GetPlatformConfigAsync(req, ct);
        }

        public Task<PlatformModels.PlatformWalletConfigInfo> UpdatePlatformConfigAsync(
            AdminWalletsUpdatePlatformConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminWalletsResource(_sdk).UpdatePlatformConfigAsync(req, ct);
        }

        public Task<PlatformModels.PlatformWalletConfigInfo> ResetPlatformConfigAsync(
            AdminWalletsResetPlatformConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminWalletsResource(_sdk).ResetPlatformConfigAsync(req, ct);
        }

        public Task<List<PlatformModels.CurrencyWallet>> GetCurrencySummaryAsync(
            AdminWalletsGetCurrencySummaryRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminWalletsResource(_sdk).GetCurrencySummaryAsync(req, ct);
        }

        public Task<PlatformModels.WalletInfo> DebitCurrencyAsync(
            AdminWalletsDebitCurrencyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminWalletsResource(_sdk).DebitCurrencyAsync(req, ct);
        }

        public Task<PlatformModels.WalletTransactionPagingSlicedResult> ListTransactionsByCurrencyAsync(
            AdminWalletsListTransactionsByCurrencyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminWalletsResource(_sdk).ListTransactionsByCurrencyAsync(req, ct);
        }

        public Task<PlatformModels.CheckBalanceResponse> GetBalanceAsync(
            AdminWalletsGetBalanceRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminWalletsResource(_sdk).GetBalanceAsync(req, ct);
        }

        public Task<PlatformModels.WalletInfo> CreditAsync(
            AdminWalletsCreditRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminWalletsResource(_sdk).CreditAsync(req, ct);
        }

        public Task<PlatformModels.PlatformWallet> DebitPlatformAsync(
            AdminWalletsDebitPlatformRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminWalletsResource(_sdk).DebitPlatformAsync(req, ct);
        }

        public Task<PlatformModels.PlatformWallet> PayAsync(
            AdminWalletsPayRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminWalletsResource(_sdk).PayAsync(req, ct);
        }

        public Task<PlatformModels.WalletConfigInfo> GetConfigAsync(
            AdminWalletsGetConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminWalletsResource(_sdk).GetConfigAsync(req, ct);
        }

        public Task<PlatformModels.WalletConfigInfo> UpdateConfigAsync(
            AdminWalletsUpdateConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminWalletsResource(_sdk).UpdateConfigAsync(req, ct);
        }

        public Task<PlatformModels.BulkCreditResult> BulkCreditAsync(
            AdminWalletsBulkCreditRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminWalletsResource(_sdk).BulkCreditAsync(req, ct);
        }

        public Task<PlatformModels.BulkDebitResult> BulkDebitAsync(
            AdminWalletsBulkDebitRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminWalletsResource(_sdk).BulkDebitAsync(req, ct);
        }

    }


    public class PlatformRevocationsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformRevocationsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public PlatformRevocationsAdminAccessor Admin
        {
            get { return new PlatformRevocationsAdminAccessor(_sdk); }
        }

    }

    public class PlatformRevocationsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformRevocationsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<PlatformModels.RevocationConfigInfo> GetConfigAsync(
            AdminRevocationsGetConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRevocationsResource(_sdk).GetConfigAsync(req, ct);
        }

        public Task<PlatformModels.RevocationConfigInfo> UpdateConfigAsync(
            AdminRevocationsUpdateConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRevocationsResource(_sdk).UpdateConfigAsync(req, ct);
        }

        public Task DeleteConfigAsync(
            AdminRevocationsDeleteConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRevocationsResource(_sdk).DeleteConfigAsync(req, ct);
        }

        public Task<PlatformModels.RevocationHistoryPagingSlicedResult> GetHistoryAsync(
            AdminRevocationsGetHistoryRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRevocationsResource(_sdk).GetHistoryAsync(req, ct);
        }

        public Task<PlatformModels.RevocationResult> ExecuteAsync(
            AdminRevocationsExecuteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRevocationsResource(_sdk).ExecuteAsync(req, ct);
        }

    }


    public class PlatformRewardsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformRewardsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public PlatformRewardsAdminAccessor Admin
        {
            get { return new PlatformRewardsAdminAccessor(_sdk); }
        }

        public Task<PlatformModels.RewardInfo> GetByCodeAsync(
            RewardsGetByCodeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new RewardsResource(_sdk).GetByCodeAsync(req, ct);
        }

        public Task<PlatformModels.RewardPagingSlicedResult> ListAsync(
            RewardsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new RewardsResource(_sdk).ListAsync(req, ct);
        }

        public Task<PlatformModels.RewardInfo> GetAsync(
            RewardsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new RewardsResource(_sdk).GetAsync(req, ct);
        }

    }

    public class PlatformRewardsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformRewardsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<PlatformModels.RewardInfo> CreateAsync(
            AdminRewardsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRewardsResource(_sdk).CreateAsync(req, ct);
        }

        public Task<PlatformModels.RewardPagingSlicedResult> ListAsync(
            AdminRewardsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRewardsResource(_sdk).ListAsync(req, ct);
        }

        public Task<System.IO.Stream> ExportAsync(
            AdminRewardsExportRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRewardsResource(_sdk).ExportAsync(req, ct);
        }

        public Task ImportAsync(
            AdminRewardsImportRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRewardsResource(_sdk).ImportAsync(req, ct);
        }

        public Task<PlatformModels.RewardInfo> GetAsync(
            AdminRewardsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRewardsResource(_sdk).GetAsync(req, ct);
        }

        public Task<PlatformModels.RewardInfo> UpdateAsync(
            AdminRewardsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRewardsResource(_sdk).UpdateAsync(req, ct);
        }

        public Task<PlatformModels.RewardInfo> DeleteAsync(
            AdminRewardsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRewardsResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<PlatformModels.ConditionMatchResult> MatchEventAsync(
            AdminRewardsMatchEventRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRewardsResource(_sdk).MatchEventAsync(req, ct);
        }

        public Task DeleteConditionAsync(
            AdminRewardsDeleteConditionRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminRewardsResource(_sdk).DeleteConditionAsync(req, ct);
        }

    }


    public class PlatformSectionsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformSectionsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public PlatformSectionsAdminAccessor Admin
        {
            get { return new PlatformSectionsAdminAccessor(_sdk); }
        }

        public Task<List<PlatformModels.SectionInfo>> ListActiveAsync(
            SectionsListActiveRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new SectionsResource(_sdk).ListActiveAsync(req, ct);
        }

    }

    public class PlatformSectionsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformSectionsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<PlatformModels.SectionPagingSlicedResult> ListAsync(
            AdminSectionsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSectionsResource(_sdk).ListAsync(req, ct);
        }

        public Task<PlatformModels.FullSectionInfo> CreateAsync(
            AdminSectionsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSectionsResource(_sdk).CreateAsync(req, ct);
        }

        public Task DeleteExpiredAsync(
            AdminSectionsDeleteExpiredRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSectionsResource(_sdk).DeleteExpiredAsync(req, ct);
        }

        public Task<PlatformModels.FullSectionInfo> GetAsync(
            AdminSectionsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSectionsResource(_sdk).GetAsync(req, ct);
        }

        public Task<PlatformModels.FullSectionInfo> UpdateAsync(
            AdminSectionsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSectionsResource(_sdk).UpdateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminSectionsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSectionsResource(_sdk).DeleteAsync(req, ct);
        }

    }


    public class PlatformCatalogChangesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformCatalogChangesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public PlatformCatalogChangesAdminAccessor Admin
        {
            get { return new PlatformCatalogChangesAdminAccessor(_sdk); }
        }

    }

    public class PlatformCatalogChangesAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformCatalogChangesAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<PlatformModels.CatalogChangePagingResult> ListAsync(
            AdminCatalogChangesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCatalogChangesResource(_sdk).ListAsync(req, ct);
        }

        public Task<PlatformModels.StoreInfo> PublishAllAsync(
            AdminCatalogChangesPublishAllRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCatalogChangesResource(_sdk).PublishAllAsync(req, ct);
        }

        public Task<PlatformModels.StoreInfo> PublishSelectedAsync(
            AdminCatalogChangesPublishSelectedRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCatalogChangesResource(_sdk).PublishSelectedAsync(req, ct);
        }

        public Task SelectAllAsync(
            AdminCatalogChangesSelectAllRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCatalogChangesResource(_sdk).SelectAllAsync(req, ct);
        }

        public Task SelectAllByCriteriaAsync(
            AdminCatalogChangesSelectAllByCriteriaRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCatalogChangesResource(_sdk).SelectAllByCriteriaAsync(req, ct);
        }

        public Task<PlatformModels.CatalogChangeStatistics> GetStatisticsAsync(
            AdminCatalogChangesGetStatisticsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCatalogChangesResource(_sdk).GetStatisticsAsync(req, ct);
        }

        public Task UnselectAllAsync(
            AdminCatalogChangesUnselectAllRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCatalogChangesResource(_sdk).UnselectAllAsync(req, ct);
        }

        public Task SelectAsync(
            AdminCatalogChangesSelectRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCatalogChangesResource(_sdk).SelectAsync(req, ct);
        }

        public Task UnselectAsync(
            AdminCatalogChangesUnselectRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminCatalogChangesResource(_sdk).UnselectAsync(req, ct);
        }

    }


    public class PlatformSubscriptionsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformSubscriptionsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public PlatformSubscriptionsAdminAccessor Admin
        {
            get { return new PlatformSubscriptionsAdminAccessor(_sdk); }
        }

        public Task<PlatformModels.SubscriptionPagingSlicedResult> ListAsync(
            SubscriptionsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new SubscriptionsResource(_sdk).ListAsync(req, ct);
        }

        public Task CreateAsync(
            SubscriptionsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new SubscriptionsResource(_sdk).CreateAsync(req, ct);
        }

        public Task<PlatformModels.Subscribable> CheckSubscribableItemAsync(
            SubscriptionsCheckSubscribableItemRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new SubscriptionsResource(_sdk).CheckSubscribableItemAsync(req, ct);
        }

        public Task<PlatformModels.SubscriptionInfo> GetAsync(
            SubscriptionsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new SubscriptionsResource(_sdk).GetAsync(req, ct);
        }

        public Task<PlatformModels.SubscriptionInfo> UpdateBillingAccountAsync(
            SubscriptionsUpdateBillingAccountRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new SubscriptionsResource(_sdk).UpdateBillingAccountAsync(req, ct);
        }

        public Task<PlatformModels.SubscriptionInfo> CancelAsync(
            SubscriptionsCancelRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new SubscriptionsResource(_sdk).CancelAsync(req, ct);
        }

        public Task<PlatformModels.BillingHistoryPagingSlicedResult> GetBillingHistoryAsync(
            SubscriptionsGetBillingHistoryRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new SubscriptionsResource(_sdk).GetBillingHistoryAsync(req, ct);
        }

    }

    public class PlatformSubscriptionsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformSubscriptionsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<PlatformModels.SubscriptionPagingSlicedResult> ListAllAsync(
            AdminSubscriptionsListAllRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSubscriptionsResource(_sdk).ListAllAsync(req, ct);
        }

        public Task<PlatformModels.RecurringChargeResult> ChargeRecurringAsync(
            AdminSubscriptionsChargeRecurringRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSubscriptionsResource(_sdk).ChargeRecurringAsync(req, ct);
        }

        public Task<PlatformModels.SubscriptionPagingSlicedResult> ListAsync(
            AdminSubscriptionsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSubscriptionsResource(_sdk).ListAsync(req, ct);
        }

        public Task<PlatformModels.SubscriptionActivityPagingSlicedResult> ListActivitiesAsync(
            AdminSubscriptionsListActivitiesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSubscriptionsResource(_sdk).ListActivitiesAsync(req, ct);
        }

        public Task<PlatformModels.SubscriptionInfo> CreateAsync(
            AdminSubscriptionsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSubscriptionsResource(_sdk).CreateAsync(req, ct);
        }

        public Task<PlatformModels.Subscribable> CheckSubscribableItemAsync(
            AdminSubscriptionsCheckSubscribableItemRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSubscriptionsResource(_sdk).CheckSubscribableItemAsync(req, ct);
        }

        public Task<PlatformModels.SubscriptionInfo> GetAsync(
            AdminSubscriptionsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSubscriptionsResource(_sdk).GetAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminSubscriptionsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSubscriptionsResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<PlatformModels.SubscriptionInfo> CancelAsync(
            AdminSubscriptionsCancelRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSubscriptionsResource(_sdk).CancelAsync(req, ct);
        }

        public Task<PlatformModels.SubscriptionInfo> GrantDaysAsync(
            AdminSubscriptionsGrantDaysRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSubscriptionsResource(_sdk).GrantDaysAsync(req, ct);
        }

        public Task<PlatformModels.BillingHistoryPagingSlicedResult> GetBillingHistoryAsync(
            AdminSubscriptionsGetBillingHistoryRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSubscriptionsResource(_sdk).GetBillingHistoryAsync(req, ct);
        }

        public Task ProcessNotificationAsync(
            AdminSubscriptionsProcessNotificationRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminSubscriptionsResource(_sdk).ProcessNotificationAsync(req, ct);
        }

    }


    public class PlatformTicketsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformTicketsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public PlatformTicketsAdminAccessor Admin
        {
            get { return new PlatformTicketsAdminAccessor(_sdk); }
        }

    }

    public class PlatformTicketsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformTicketsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<PlatformModels.TicketDynamicInfo> GetDynamicAsync(
            AdminTicketsGetDynamicRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTicketsResource(_sdk).GetDynamicAsync(req, ct);
        }

        public Task DecrementAsync(
            AdminTicketsDecrementRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTicketsResource(_sdk).DecrementAsync(req, ct);
        }

        public Task<PlatformModels.TicketBoothID> GetBoothIdAsync(
            AdminTicketsGetBoothIdRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTicketsResource(_sdk).GetBoothIdAsync(req, ct);
        }

        public Task<PlatformModels.TicketSaleIncrementResult> IncrementAsync(
            AdminTicketsIncrementRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTicketsResource(_sdk).IncrementAsync(req, ct);
        }

        public Task<PlatformModels.TicketAcquireResult> AcquireAsync(
            AdminTicketsAcquireRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTicketsResource(_sdk).AcquireAsync(req, ct);
        }

    }


    public class PlatformTradesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformTradesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public PlatformTradesAdminAccessor Admin
        {
            get { return new PlatformTradesAdminAccessor(_sdk); }
        }

    }

    public class PlatformTradesAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformTradesAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<PlatformModels.TradeChainActionHistoryInfo> CommitAsync(
            AdminTradesCommitRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTradesResource(_sdk).CommitAsync(req, ct);
        }

        public Task<PlatformModels.TradeActionPagingSlicedResult> GetHistoryByCriteriaAsync(
            AdminTradesGetHistoryByCriteriaRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTradesResource(_sdk).GetHistoryByCriteriaAsync(req, ct);
        }

        public Task<PlatformModels.TradeChainActionHistoryInfo> GetHistoryByTransactionIdAsync(
            AdminTradesGetHistoryByTransactionIdRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTradesResource(_sdk).GetHistoryByTransactionIdAsync(req, ct);
        }

    }


    public class PlatformPlatformAchievementsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformPlatformAchievementsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public PlatformPlatformAchievementsAdminAccessor Admin
        {
            get { return new PlatformPlatformAchievementsAdminAccessor(_sdk); }
        }

    }

    public class PlatformPlatformAchievementsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformPlatformAchievementsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task GetSteamAsync(
            AdminPlatformAchievementsGetSteamRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPlatformAchievementsResource(_sdk).GetSteamAsync(req, ct);
        }

        public Task<PlatformModels.XblUserAchievements> GetXboxAsync(
            AdminPlatformAchievementsGetXboxRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPlatformAchievementsResource(_sdk).GetXboxAsync(req, ct);
        }

        public Task UpdateXboxAsync(
            AdminPlatformAchievementsUpdateXboxRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPlatformAchievementsResource(_sdk).UpdateXboxAsync(req, ct);
        }

    }


    public class PlatformDlcRecordsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformDlcRecordsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public PlatformDlcRecordsAdminAccessor Admin
        {
            get { return new PlatformDlcRecordsAdminAccessor(_sdk); }
        }

        public Task SyncEpicgamesAsync(
            DlcRecordsSyncEpicgamesRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new DlcRecordsResource(_sdk).SyncEpicgamesAsync(req, ct);
        }

        public Task SyncDlcAsync(
            DlcRecordsSyncDlcRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new DlcRecordsResource(_sdk).SyncDlcAsync(req, ct);
        }

        public Task SyncPlaystationAsync(
            DlcRecordsSyncPlaystationRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new DlcRecordsResource(_sdk).SyncPlaystationAsync(req, ct);
        }

        public Task SyncPlaystationMultiLabelAsync(
            DlcRecordsSyncPlaystationMultiLabelRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new DlcRecordsResource(_sdk).SyncPlaystationMultiLabelAsync(req, ct);
        }

        public Task SyncSteamAsync(
            DlcRecordsSyncSteamRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new DlcRecordsResource(_sdk).SyncSteamAsync(req, ct);
        }

        public Task SyncXboxAsync(
            DlcRecordsSyncXboxRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new DlcRecordsResource(_sdk).SyncXboxAsync(req, ct);
        }

        public Task<PlatformModels.SimpleUserDLCRewardContentsResponse> ListContentAsync(
            DlcRecordsListContentRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new DlcRecordsResource(_sdk).ListContentAsync(req, ct);
        }

    }

    public class PlatformDlcRecordsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformDlcRecordsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<PlatformModels.UserDLC> ListByPlatformAsync(
            AdminDlcRecordsListByPlatformRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminDlcRecordsResource(_sdk).ListByPlatformAsync(req, ct);
        }

        public Task<List<PlatformModels.UserDLCRecord>> ListAsync(
            AdminDlcRecordsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminDlcRecordsResource(_sdk).ListAsync(req, ct);
        }

    }


    public class PlatformPlatformClosureAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformPlatformClosureAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public PlatformPlatformClosureAdminAccessor Admin
        {
            get { return new PlatformPlatformClosureAdminAccessor(_sdk); }
        }

    }

    public class PlatformPlatformClosureAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformPlatformClosureAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<List<PlatformModels.PlatformAccountClosureHistoryInfo>> GetUserHistoryAsync(
            AdminPlatformClosureGetUserHistoryRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPlatformClosureResource(_sdk).GetUserHistoryAsync(req, ct);
        }

    }


    public class PlatformPlatformSessionsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformPlatformSessionsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public PlatformPlatformSessionsAdminAccessor Admin
        {
            get { return new PlatformPlatformSessionsAdminAccessor(_sdk); }
        }

    }

    public class PlatformPlatformSessionsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformPlatformSessionsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<Dictionary<string, object>> RegisterBoxAsync(
            AdminPlatformSessionsRegisterBoxRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminPlatformSessionsResource(_sdk).RegisterBoxAsync(req, ct);
        }

    }


    public class PlatformViewsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformViewsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public PlatformViewsAdminAccessor Admin
        {
            get { return new PlatformViewsAdminAccessor(_sdk); }
        }

        public Task<List<PlatformModels.ViewInfo>> ListAsync(
            ViewsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ViewsResource(_sdk).ListAsync(req, ct);
        }

    }

    public class PlatformViewsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformViewsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<List<PlatformModels.ListViewInfo>> ListAsync(
            AdminViewsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminViewsResource(_sdk).ListAsync(req, ct);
        }

        public Task<PlatformModels.FullViewInfo> CreateAsync(
            AdminViewsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminViewsResource(_sdk).CreateAsync(req, ct);
        }

        public Task<PlatformModels.FullViewInfo> GetAsync(
            AdminViewsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminViewsResource(_sdk).GetAsync(req, ct);
        }

        public Task<PlatformModels.FullViewInfo> UpdateAsync(
            AdminViewsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminViewsResource(_sdk).UpdateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminViewsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminViewsResource(_sdk).DeleteAsync(req, ct);
        }

    }


    public class PlatformPaymentStationAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformPaymentStationAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<PlatformModels.PaymentUrl> GetUrlAsync(
            PaymentStationGetUrlRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new PaymentStationResource(_sdk).GetUrlAsync(req, ct);
        }

        public Task<List<PlatformModels.PaymentMethod>> GetMethodsAsync(
            PaymentStationGetMethodsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new PaymentStationResource(_sdk).GetMethodsAsync(req, ct);
        }

        public Task<PlatformModels.PaymentOrderDetails> GetUnpaidAsync(
            PaymentStationGetUnpaidRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new PaymentStationResource(_sdk).GetUnpaidAsync(req, ct);
        }

        public Task<PlatformModels.PaymentProcessResult> PayAsync(
            PaymentStationPayRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new PaymentStationResource(_sdk).PayAsync(req, ct);
        }

        public Task<PlatformModels.PaymentOrderPaidResult> CheckPaidAsync(
            PaymentStationCheckPaidRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new PaymentStationResource(_sdk).CheckPaidAsync(req, ct);
        }

        public Task<Dictionary<string, object>> GetPublicConfigAsync(
            PaymentStationGetPublicConfigRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new PaymentStationResource(_sdk).GetPublicConfigAsync(req, ct);
        }

        public Task<byte[]> GetQrCodeAsync(
            PaymentStationGetQrCodeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new PaymentStationResource(_sdk).GetQrCodeAsync(req, ct);
        }

        public Task NormalizedReturnUrlAsync(
            PaymentStationNormalizedReturnUrlRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new PaymentStationResource(_sdk).NormalizedReturnUrlAsync(req, ct);
        }

        public Task<PlatformModels.TaxResult> GetTaxAsync(
            PaymentStationGetTaxRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new PaymentStationResource(_sdk).GetTaxAsync(req, ct);
        }

    }


    public class PlatformPaymentAccountsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal PlatformPaymentAccountsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<List<PlatformModels.PaymentAccount>> ListAsync(
            PaymentAccountsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new PaymentAccountsResource(_sdk).ListAsync(req, ct);
        }

        public Task DeleteAsync(
            PaymentAccountsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new PaymentAccountsResource(_sdk).DeleteAsync(req, ct);
        }

    }


    public static class PlatformExtensions
    {
        public static Platform Platform(this IAccelByteInstance sdk)
        {
            sdk.RegisterService<Platform>((s) => new Platform(s));
            return sdk.Get<Platform>();
        }
    }
}