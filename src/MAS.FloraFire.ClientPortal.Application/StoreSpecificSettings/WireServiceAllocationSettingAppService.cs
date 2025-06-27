using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Common;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Logs;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.Services;
using MAS.FloraFire.ClientPortal.Settings.StoreSpecificSettings;
using MAS.FloraFire.ClientPortal.Stores;
using MAS.FloraFire.ClientPortal.StoreSpecificSettings.WireServiceAllocationSettings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Localization;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.StoreSpecificSettings;

public class WireServiceAllocationSettingAppService(
    IRepository<WireServiceAllocationSetting> wireServiceAllocationSettingRepository,
    IStringLocalizer<ClientPortalResource> stringLocalizer,
    IStoreContextService storeContextService,
    IAuditLogAppService auditLogAppService,
    IRepository<Store, Guid> storeRepository
) : ApplicationService
{
    [Authorize(ClientPortalPermissions.StoreSpecificWireServiceAllocationSettings.Default)]
    public async Task<WireServiceAllocationSettingDto> GetWireServiceAllocationSettingAsync(
        WireService wireService
    )
    {
        var currentStore =
            await storeContextService.GetCurrentStoreAsync()
            ?? throw new UserFriendlyException(stringLocalizer["Store:StoreNotFoundException"]);

        var wireServiceAllocationSetting =
            await wireServiceAllocationSettingRepository.FirstOrDefaultAsync(w =>
                w.StoreId == currentStore.Id && w.WireServiceType == wireService
            );

        if (wireServiceAllocationSetting is null)
            return new WireServiceAllocationSettingDto { WireServiceType = wireService };

        var wireServiceAllocationSettingDto = ObjectMapper.Map<
            WireServiceAllocationSetting,
            WireServiceAllocationSettingDto
        >(wireServiceAllocationSetting);

        return wireServiceAllocationSettingDto;
    }

    [Authorize(ClientPortalPermissions.StoreSpecificWireServiceAllocationSettings.Default)]
    public async Task<WireServiceAllocationSettingDto> SaveWireServiceAllocationSettingAsync(
        CreateUpdateWireServiceAllocationSettingDto input,
        bool applyForAllStore
    )
    {
        var currentStore =
            await storeContextService.GetCurrentStoreAsync()
            ?? throw new UserFriendlyException(stringLocalizer["Store:StoreNotFoundException"]);

        var auditLogMessage = string.Format(
            stringLocalizer["StoreSpecificWireServiceAllocation:AuditLog"],
            currentStore.StoreName
        );

        if (applyForAllStore)
            return await SaveAndUpdateServiceAllocationSettingDto(input);

        var wireServiceAllocationSetting =
            await wireServiceAllocationSettingRepository.FirstOrDefaultAsync(c =>
                c.StoreId == currentStore.Id && c.WireServiceType == input.WireServiceType
            );

        if (wireServiceAllocationSetting is null)
        {
            return await CreateAndInsertWireServiceAllocationSettingAsync(
                input,
                currentStore,
                auditLogMessage
            );
        }

        await UpdateExistingWireServiceAllocationSettingAsync(
            wireServiceAllocationSetting,
            input,
            auditLogMessage
        );

        return MapAndDecryptWireServiceAllocationSetting(wireServiceAllocationSetting);
    }

    public async Task<
        List<WireServiceAllocationSettingDto>
    > GetWireServiceAllocationSettingDtosByWireServiceAsync(WireService wireService)
    {
        var allocations = await wireServiceAllocationSettingRepository.GetListAsync(e =>
            e.WireServiceType == wireService
        );

        return ObjectMapper.Map<
            List<WireServiceAllocationSetting>,
            List<WireServiceAllocationSettingDto>
        >(allocations);
    }

    private async Task<WireServiceAllocationSettingDto> CreateAndInsertWireServiceAllocationSettingAsync(
        CreateUpdateWireServiceAllocationSettingDto input,
        StoreDto currentStore,
        string auditLogMessage
    )
    {
        var wireServiceAllocationEntity = ObjectMapper.Map<
            CreateUpdateWireServiceAllocationSettingDto,
            WireServiceAllocationSetting
        >(input);
        wireServiceAllocationEntity.StoreId = currentStore.Id;

        await wireServiceAllocationSettingRepository.InsertAsync(wireServiceAllocationEntity);
        await auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Settings,
            auditLogMessage
        );

        return MapAndDecryptWireServiceAllocationSetting(wireServiceAllocationEntity);
    }

    private async Task UpdateExistingWireServiceAllocationSettingAsync(
        WireServiceAllocationSetting wireServiceSetting,
        CreateUpdateWireServiceAllocationSettingDto input,
        string auditLogMessage
    )
    {
        ObjectMapper.Map(input, wireServiceSetting);

        await wireServiceAllocationSettingRepository.UpdateAsync(wireServiceSetting);
        await auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Settings,
            auditLogMessage
        );
    }

    private WireServiceAllocationSettingDto MapAndDecryptWireServiceAllocationSetting(
        WireServiceAllocationSetting wireServiceSetting
    )
    {
        var wireServiceAllocationSettingDto = ObjectMapper.Map<
            WireServiceAllocationSetting,
            WireServiceAllocationSettingDto
        >(wireServiceSetting);

        return wireServiceAllocationSettingDto;
    }

    private async Task InsertAuditLogListsAsync(
        List<WireServiceAllocationSetting> settings,
        List<Store> storeList
    )
    {
        foreach (var item in settings)
        {
            var storeName = storeList.FirstOrDefault(s => s.Id == item.StoreId)?.StoreName;

            var auditLogMessage = string.Format(
                stringLocalizer["StoreSpecificWireServiceAllocation:AuditLog"],
                storeName
            );

            await auditLogAppService.InsertAuditLogAsync(
                LogTypes.AuditLogType.Settings,
                auditLogMessage
            );
        }
    }

    private async Task<WireServiceAllocationSettingDto> SaveAndUpdateServiceAllocationSettingDto(
        CreateUpdateWireServiceAllocationSettingDto input
    )
    {
        var allStores = await storeRepository.GetListAsync();
        var wireServiceSettings = new List<WireServiceAllocationSetting>();
        var existingSettings = await wireServiceAllocationSettingRepository.GetListAsync(w =>
            w.WireServiceType == input.WireServiceType
        );

        var storeIds = allStores.Select(store => store.Id).ToList();

        var newSettings = new List<WireServiceAllocationSetting>();
        var updatedSettings = new List<WireServiceAllocationSetting>();

        foreach (var storeId in storeIds)
        {
            var existingSetting = existingSettings.FirstOrDefault(s => s.StoreId == storeId);

            if (existingSetting is null)
            {
                var newSetting = ObjectMapper.Map<
                    CreateUpdateWireServiceAllocationSettingDto,
                    WireServiceAllocationSetting
                >(input);
                newSetting.StoreId = storeId;

                newSettings.Add(newSetting);
            }
            else
            {
                ObjectMapper.Map(input, existingSetting);
                updatedSettings.Add(existingSetting);
            }
        }

        if (newSettings.Any())
        {
            await wireServiceAllocationSettingRepository.InsertManyAsync(newSettings);
            await InsertAuditLogListsAsync(newSettings, allStores);
        }

        if (updatedSettings.Any())
        {
            await wireServiceAllocationSettingRepository.UpdateManyAsync(updatedSettings);
            await InsertAuditLogListsAsync(updatedSettings, allStores);
        }

        wireServiceSettings.AddRange(newSettings);
        wireServiceSettings.AddRange(updatedSettings);

        var matchingSetup = wireServiceSettings.FirstOrDefault(e =>
            e.WireServiceType == input.WireServiceType
        );

        return ObjectMapper.Map<WireServiceAllocationSetting, WireServiceAllocationSettingDto>(
            matchingSetup!
        );
    }
}
