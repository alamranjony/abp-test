using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Services;
using MAS.FloraFire.ClientPortal.Settings.StoreSpecificSettings;
using MAS.FloraFire.ClientPortal.Stores;
using MAS.FloraFire.ClientPortal.StoreSpecificSettings.CardDesignSettings;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.StoreSpecificSettings;

public class CardDesignSettingAppService(
    IRepository<CardDesignSetting> cardDesignSettingRepository,
    IStoreContextService storeContextService,
    IRepository<Store> storeRepository
) : ClientPortalAppService, ICardDesignSettingAppService
{
    public async Task<CardDesignSettingDto> GetCardDesignSettingAsync()
    {
        var currentStore =
            await storeContextService.GetCurrentStoreAsync()
            ?? throw new UserFriendlyException(L["Store:StoreNotFoundException"]);

        var cardDesignSetting = await cardDesignSettingRepository.FirstOrDefaultAsync(c =>
            c.StoreId == currentStore.Id
        );

        if (cardDesignSetting is null)
            return GetDefaultCardDesignSetting();

        return MapCardDesignSetting(cardDesignSetting);
    }

    public async Task<CardDesignSettingDto> SaveCardDesignSettingAsync(
        CreateUpdateCardDesignSettingDto input
    )
    {
        var currentStore = await storeContextService.GetCurrentStoreAsync();
        if (currentStore is null)
            throw new UserFriendlyException(L["Store:StoreNotFoundException"]);

        if (input.IsApplyToAllStore)
        {
            var storeIds = (await storeRepository.GetListAsync()).Select(e => e.Id).ToList();
            var existingSettings = await cardDesignSettingRepository.GetListAsync(e =>
                storeIds.Contains(e.StoreId)
            );
            var settingsDict = existingSettings.ToDictionary(e => e.StoreId);

            var settingsInsertList = new List<CardDesignSetting>();
            var settingUpdateList = new List<CardDesignSetting>();

            foreach (var storeId in storeIds)
            {
                if (settingsDict.TryGetValue(storeId, out var existingSetting))
                {
                    ObjectMapper.Map(input, existingSetting);
                    settingUpdateList.Add(existingSetting);
                }
                else
                {
                    var newSetting = ObjectMapper.Map<
                        CreateUpdateCardDesignSettingDto,
                        CardDesignSetting
                    >(input);
                    newSetting.StoreId = storeId;
                    settingsInsertList.Add(newSetting);
                }
            }

            if (settingsInsertList.Any())
                await cardDesignSettingRepository.InsertManyAsync(settingsInsertList);

            if (settingUpdateList.Any())
                await cardDesignSettingRepository.UpdateManyAsync(settingUpdateList);

            var matchingSetup = settingsDict.ContainsKey(currentStore.Id)
                ? settingsDict[currentStore.Id]
                : settingsInsertList.FirstOrDefault(e => e.StoreId == currentStore.Id);

            return MapCardDesignSetting(matchingSetup!);
        }
        else
        {
            var cardDesignSetting = await GetOrCreateCardDesignSettingAsync(input, currentStore.Id);
            return MapCardDesignSetting(cardDesignSetting);
        }
    }

    private async Task<CardDesignSetting> GetOrCreateCardDesignSettingAsync(
        CreateUpdateCardDesignSettingDto input,
        Guid storeId
    )
    {
        var cardDesignSetting = await cardDesignSettingRepository.FirstOrDefaultAsync(e =>
            e.StoreId == storeId
        );

        if (cardDesignSetting is null)
        {
            cardDesignSetting = ObjectMapper.Map<
                CreateUpdateCardDesignSettingDto,
                CardDesignSetting
            >(input);
            cardDesignSetting.StoreId = storeId;
            return await cardDesignSettingRepository.InsertAsync(cardDesignSetting);
        }

        ObjectMapper.Map(input, cardDesignSetting);
        return await cardDesignSettingRepository.UpdateAsync(cardDesignSetting);
    }

    private CardDesignSettingDto MapCardDesignSetting(CardDesignSetting cardDesignSetting)
    {
        var cardDesignSettingDto = ObjectMapper.Map<CardDesignSetting, CardDesignSettingDto>(
            cardDesignSetting
        );
        return cardDesignSettingDto;
    }

    private CardDesignSettingDto GetDefaultCardDesignSetting()
    {
        return new CardDesignSettingDto
        {
            TemplateWidth = 127,
            TemplateHeight = 178,
            PreviewCardMessage = "Hey,this is a dummy test message",
            IsCardMessage = true,
            CardFontFamily = FontFamilyType.Helvetica,
            CardFontStyle = FontStyleType.Normal,
            CardMessageLeftMargin = 5,
            CardMessageTopMargin = 5,
            CardMessageWidth = 80,
            CardFontSize = 12,
            CardLineHeight = 1.2,
        };
    }
}
