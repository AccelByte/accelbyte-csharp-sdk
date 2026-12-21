// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System.Collections.Generic;
using System.Threading.Tasks;
using AccelByte.SDK;
using InventoryModels = AccelByte.SDK.Services.Inventory.Models;

namespace AccelByte.SDK.Services.Inventory
{




    public class Inventory : IAccelByteService
    {
        private readonly IAccelByteInstance _sdk;

        // Use the sdk.Inventory() extension method to obtain an instance.
        internal Inventory(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public InventoryIntegrationsAccessor Integrations
        {
            get { return new InventoryIntegrationsAccessor(_sdk); }
        }

        public InventoryInventoriesAccessor Inventories
        {
            get { return new InventoryInventoriesAccessor(_sdk); }
        }

        public InventoryItemsAccessor Items
        {
            get { return new InventoryItemsAccessor(_sdk); }
        }

        public InventoryInventoryDefinitionsAccessor InventoryDefinitions
        {
            get { return new InventoryInventoryDefinitionsAccessor(_sdk); }
        }

        public InventoryItemTypesAccessor ItemTypes
        {
            get { return new InventoryItemTypesAccessor(_sdk); }
        }

        public InventoryTagsAccessor Tags
        {
            get { return new InventoryTagsAccessor(_sdk); }
        }

    }


    public class InventoryIntegrationsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal InventoryIntegrationsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public InventoryIntegrationsAdminAccessor Admin
        {
            get { return new InventoryIntegrationsAdminAccessor(_sdk); }
        }

    }

    public class InventoryIntegrationsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal InventoryIntegrationsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<InventoryModels.ApimodelsListIntegrationConfigurationsResp> ListAsync(
            AdminIntegrationsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIntegrationsResource(_sdk).ListAsync(req, ct);
        }

        public Task<InventoryModels.ApimodelsIntegrationConfigurationResp> CreateAsync(
            AdminIntegrationsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIntegrationsResource(_sdk).CreateAsync(req, ct);
        }

        public Task<InventoryModels.ApimodelsIntegrationConfigurationResp> UpdateAsync(
            AdminIntegrationsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIntegrationsResource(_sdk).UpdateAsync(req, ct);
        }

        public Task<InventoryModels.ApimodelsIntegrationConfigurationResp> UpdateStatusAsync(
            AdminIntegrationsUpdateStatusRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminIntegrationsResource(_sdk).UpdateStatusAsync(req, ct);
        }

    }


    public class InventoryInventoriesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal InventoryInventoriesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public InventoryInventoriesAdminAccessor Admin
        {
            get { return new InventoryInventoriesAdminAccessor(_sdk); }
        }

        public Task<InventoryModels.ApimodelsListInventoryResp> ListAsync(
            InventoriesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new InventoriesResource(_sdk).ListAsync(req, ct);
        }

    }

    public class InventoryInventoriesAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal InventoryInventoriesAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<InventoryModels.ApimodelsListInventoryResp> ListAsync(
            AdminInventoriesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminInventoriesResource(_sdk).ListAsync(req, ct);
        }

        public Task<InventoryModels.ApimodelsInventoryResp> CreateAsync(
            AdminInventoriesCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminInventoriesResource(_sdk).CreateAsync(req, ct);
        }

        public Task<InventoryModels.ApimodelsInventoryResp> GetAsync(
            AdminInventoriesGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminInventoriesResource(_sdk).GetAsync(req, ct);
        }

        public Task<InventoryModels.ApimodelsInventoryResp> UpdateAsync(
            AdminInventoriesUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminInventoriesResource(_sdk).UpdateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminInventoriesDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminInventoriesResource(_sdk).DeleteAsync(req, ct);
        }

        public Task<List<InventoryModels.ApimodelsInventoryResp>> UpdateUserAsync(
            AdminInventoriesUpdateUserRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminInventoriesResource(_sdk).UpdateUserAsync(req, ct);
        }

        public Task CheckPurchasableAsync(
            AdminInventoriesCheckPurchasableRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminInventoriesResource(_sdk).CheckPurchasableAsync(req, ct);
        }

    }


    public class InventoryItemsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal InventoryItemsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public InventoryItemsAdminAccessor Admin
        {
            get { return new InventoryItemsAdminAccessor(_sdk); }
        }

        public Task<InventoryModels.ApimodelsItemResp> ConsumeMyAsync(
            ItemsConsumeMyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ItemsResource(_sdk).ConsumeMyAsync(req, ct);
        }

        public Task<InventoryModels.ApimodelsListItemResp> ListAsync(
            ItemsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ItemsResource(_sdk).ListAsync(req, ct);
        }

        public Task<List<InventoryModels.ApimodelsUpdateItemResp>> BulkUpdateMyAsync(
            ItemsBulkUpdateMyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ItemsResource(_sdk).BulkUpdateMyAsync(req, ct);
        }

        public Task<List<InventoryModels.ApimodelsUpdateItemResp>> BulkRemoveMyAsync(
            ItemsBulkRemoveMyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ItemsResource(_sdk).BulkRemoveMyAsync(req, ct);
        }

        public Task<List<InventoryModels.ApimodelsBulkConsumeItemResp>> BulkConsumeMyAsync(
            ItemsBulkConsumeMyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ItemsResource(_sdk).BulkConsumeMyAsync(req, ct);
        }

        public Task<InventoryModels.ApimodelsMoveItemsResp> MoveMyAsync(
            ItemsMoveMyRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ItemsResource(_sdk).MoveMyAsync(req, ct);
        }

        public Task<InventoryModels.ApimodelsItemResp> GetAsync(
            ItemsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ItemsResource(_sdk).GetAsync(req, ct);
        }

    }

    public class InventoryItemsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal InventoryItemsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<InventoryModels.ApimodelsListItemResp> ListAsync(
            AdminItemsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).ListAsync(req, ct);
        }

        public Task<InventoryModels.ApimodelsItemResp> GetAsync(
            AdminItemsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).GetAsync(req, ct);
        }

        public Task<InventoryModels.ApimodelsItemResp> ConsumeUserAsync(
            AdminItemsConsumeUserRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).ConsumeUserAsync(req, ct);
        }

        public Task<List<InventoryModels.ApimodelsUpdateItemResp>> BulkUpdateAsync(
            AdminItemsBulkUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).BulkUpdateAsync(req, ct);
        }

        public Task<InventoryModels.ApimodelsItemResp> AddAsync(
            AdminItemsAddRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).AddAsync(req, ct);
        }

        public Task<List<InventoryModels.ApimodelsUpdateItemResp>> BulkRemoveAsync(
            AdminItemsBulkRemoveRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).BulkRemoveAsync(req, ct);
        }

        public Task<List<InventoryModels.ApimodelsBulkSaveItemResp>> BulkAddAsync(
            AdminItemsBulkAddRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).BulkAddAsync(req, ct);
        }

        public Task<List<InventoryModels.ApimodelsBulkConsumeItemResp>> BulkConsumeAsync(
            AdminItemsBulkConsumeRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).BulkConsumeAsync(req, ct);
        }

        public Task<InventoryModels.ApimodelsItemResp> AddUserAsync(
            AdminItemsAddUserRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).AddUserAsync(req, ct);
        }

        public Task<List<InventoryModels.ApimodelsBulkSaveItemResp>> BulkAddUserAsync(
            AdminItemsBulkAddUserRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).BulkAddUserAsync(req, ct);
        }

        public Task SyncEntitlementsAsync(
            AdminItemsSyncEntitlementsRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemsResource(_sdk).SyncEntitlementsAsync(req, ct);
        }

    }


    public class InventoryInventoryDefinitionsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal InventoryInventoryDefinitionsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public InventoryInventoryDefinitionsAdminAccessor Admin
        {
            get { return new InventoryInventoryDefinitionsAdminAccessor(_sdk); }
        }

        public Task<InventoryModels.ApimodelsListInventoryConfigurationsResp> ListAsync(
            InventoryDefinitionsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new InventoryDefinitionsResource(_sdk).ListAsync(req, ct);
        }

    }

    public class InventoryInventoryDefinitionsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal InventoryInventoryDefinitionsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<InventoryModels.ApimodelsListInventoryConfigurationsResp> ListAsync(
            AdminInventoryDefinitionsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminInventoryDefinitionsResource(_sdk).ListAsync(req, ct);
        }

        public Task<InventoryModels.ApimodelsInventoryConfigurationResp> CreateAsync(
            AdminInventoryDefinitionsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminInventoryDefinitionsResource(_sdk).CreateAsync(req, ct);
        }

        public Task<InventoryModels.ApimodelsInventoryConfigurationResp> GetAsync(
            AdminInventoryDefinitionsGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminInventoryDefinitionsResource(_sdk).GetAsync(req, ct);
        }

        public Task<InventoryModels.ApimodelsInventoryConfigurationResp> UpdateAsync(
            AdminInventoryDefinitionsUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminInventoryDefinitionsResource(_sdk).UpdateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminInventoryDefinitionsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminInventoryDefinitionsResource(_sdk).DeleteAsync(req, ct);
        }

    }


    public class InventoryItemTypesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal InventoryItemTypesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public InventoryItemTypesAdminAccessor Admin
        {
            get { return new InventoryItemTypesAdminAccessor(_sdk); }
        }

        public Task<InventoryModels.ApimodelsListItemTypesResp> ListAsync(
            ItemTypesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new ItemTypesResource(_sdk).ListAsync(req, ct);
        }

    }

    public class InventoryItemTypesAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal InventoryItemTypesAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<InventoryModels.ApimodelsListItemTypesResp> ListAsync(
            AdminItemTypesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemTypesResource(_sdk).ListAsync(req, ct);
        }

        public Task<InventoryModels.ApimodelsCreateItemTypeResp> CreateAsync(
            AdminItemTypesCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemTypesResource(_sdk).CreateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminItemTypesDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminItemTypesResource(_sdk).DeleteAsync(req, ct);
        }

    }


    public class InventoryTagsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal InventoryTagsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public InventoryTagsAdminAccessor Admin
        {
            get { return new InventoryTagsAdminAccessor(_sdk); }
        }

        public Task<InventoryModels.ApimodelsListTagsResp> ListAsync(
            TagsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new TagsResource(_sdk).ListAsync(req, ct);
        }

    }

    public class InventoryTagsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal InventoryTagsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<InventoryModels.ApimodelsListTagsResp> ListAsync(
            AdminTagsListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTagsResource(_sdk).ListAsync(req, ct);
        }

        public Task<InventoryModels.ApimodelsCreateTagResp> CreateAsync(
            AdminTagsCreateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTagsResource(_sdk).CreateAsync(req, ct);
        }

        public Task DeleteAsync(
            AdminTagsDeleteRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminTagsResource(_sdk).DeleteAsync(req, ct);
        }

    }


    public static class InventoryExtensions
    {
        public static Inventory Inventory(this IAccelByteInstance sdk)
        {
            sdk.RegisterService<Inventory>((s) => new Inventory(s));
            return sdk.Get<Inventory>();
        }
    }
}