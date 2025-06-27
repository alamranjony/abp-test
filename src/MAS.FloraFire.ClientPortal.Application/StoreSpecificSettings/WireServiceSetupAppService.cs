using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Common;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.Services;
using MAS.FloraFire.ClientPortal.Settings.StoreSpecificSettings;
using MAS.FloraFire.ClientPortal.Stores;
using MAS.FloraFire.ClientPortal.StoreSpecificSettings.WireServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Localization;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.StoreSpecificSettings;

public class WireServiceSetupAppService : ApplicationService, IWireServiceSetupAppService
{
    private readonly IRepository<WireServiceSetup> _wireServiceSetupRepository;
    private readonly IStoreContextService _storeContextService;
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;
    private readonly IRepository<Store, Guid> _storeRepository;

    public WireServiceSetupAppService(
        IRepository<WireServiceSetup> wireServiceSetupRepository,
        IStoreContextService storeContextService,
        IStringLocalizer<ClientPortalResource> stringLocalizer,
        IRepository<Store, Guid> storeRepository
    )
    {
        _wireServiceSetupRepository = wireServiceSetupRepository;
        _storeContextService = storeContextService;
        _stringLocalizer = stringLocalizer;
        _storeRepository = storeRepository;
    }

    [Authorize(ClientPortalPermissions.WireServiceSetup.Default)]
    public async Task<WireServiceSetupDto> SaveWireServiceSetupDtoAsync(
        CreateUpdateWireServiceSetupDto input,
        bool applyForAllStore
    )
    {
        if (applyForAllStore)
        {
            var storeIds = (await _storeRepository.GetListAsync()).Select(e => e.Id);
            List<WireServiceSetup> wireServiceSetups = [];

            foreach (var storeId in storeIds)
            {
                var wireServiceSetup = await GetOrCreateWireServiceSetupAsync(input, storeId);
                wireServiceSetups.Add(wireServiceSetup);
            }
            var matchingSetup = wireServiceSetups.FirstOrDefault(e =>
                e.WireService == input.WireService
            );

            return ObjectMapper.Map<WireServiceSetup, WireServiceSetupDto>(matchingSetup!);
        }
        else
        {
            var currentStore = await _storeContextService.GetCurrentStoreAsync();
            if (currentStore is null)
                throw new UserFriendlyException(_stringLocalizer["Store:StoreNotFoundException"]);

            var wireServiceSetup = await GetOrCreateWireServiceSetupAsync(input, currentStore.Id);

            return ObjectMapper.Map<WireServiceSetup, WireServiceSetupDto>(wireServiceSetup);
        }
    }

    [Authorize(ClientPortalPermissions.WireServiceSetup.Default)]
    public async Task<WireServiceSetupDto> GetWireServiceSetupDtoAsync(WireService wireService)
    {
        var store = await _storeContextService.GetCurrentStoreAsync();

        if (store is null)
            throw new UserFriendlyException(_stringLocalizer["Store:StoreNotFoundException"]);

        var wireServiceSetup = await _wireServiceSetupRepository.FirstOrDefaultAsync(e =>
            e.StoreId == store.Id && e.WireService == wireService
        );

        if (wireServiceSetup is null)
            return new WireServiceSetupDto { WireService = wireService };

        return ObjectMapper.Map<WireServiceSetup, WireServiceSetupDto>(wireServiceSetup);
    }

    [AllowAnonymous]
    public async Task<List<WireServiceSetupDto>> GetWireServiceSetupDtosByWireServiceAsync(
        WireService wireService
    )
    {
        var wireServiceSetups = await _wireServiceSetupRepository.GetListAsync(e =>
            e.WireService == wireService
        );

        return ObjectMapper.Map<List<WireServiceSetup>, List<WireServiceSetupDto>>(
            wireServiceSetups
        );
    }

    private async Task<WireServiceSetup> GetOrCreateWireServiceSetupAsync(
        CreateUpdateWireServiceSetupDto input,
        Guid storeId
    )
    {
        var wireServiceSetup = await _wireServiceSetupRepository.FirstOrDefaultAsync(e =>
            e.StoreId == storeId && e.WireService == input.WireService
        );

        if (wireServiceSetup is null)
        {
            wireServiceSetup = ObjectMapper.Map<CreateUpdateWireServiceSetupDto, WireServiceSetup>(
                input
            );
            wireServiceSetup.StoreId = storeId;
            return await _wireServiceSetupRepository.InsertAsync(wireServiceSetup);
        }

        ObjectMapper.Map(input, wireServiceSetup);
        return await _wireServiceSetupRepository.UpdateAsync(wireServiceSetup);
    }
}
