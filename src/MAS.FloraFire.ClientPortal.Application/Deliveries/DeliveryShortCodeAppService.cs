using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.CorporateSettings;
using MAS.FloraFire.ClientPortal.Countries;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Logs;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.Shared;
using MAS.FloraFire.ClientPortal.StateProvinces;
using MAS.FloraFire.ClientPortal.Stores;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.Deliveries;

public class DeliveryShortCodeAppService
    : CrudAppService<
        DeliveryShortCode,
        DeliveryShortCodeDto,
        Guid,
        FilterPagedAndSortedResultRequestDto,
        CreateUpdateDeliveryShortCodeDto
    >,
        IDeliveryShortCodeAppService
{
    private readonly ICountryAppService _countryAppService;
    private readonly IStateProvinceAppService _stateProvinceAppService;
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;
    private readonly IAuditLogAppService _auditLogAppService;
    private readonly IRepository<Store> _storeRepository;
    private readonly IDeliveryZoneAppService _deliveryZoneAppService;
    private readonly IStoreAppService _storeAppService;
    private readonly ICorporateSettingAppService _corporateSettingAppService;

    public DeliveryShortCodeAppService(
        IRepository<DeliveryShortCode, Guid> repository,
        ICountryAppService countryAppService,
        IStateProvinceAppService stateProvinceAppService,
        IStringLocalizer<ClientPortalResource> stringLocalizer,
        IAuditLogAppService auditLogAppService,
        IRepository<Store> storeRepository,
        IDeliveryZoneAppService deliveryZoneAppService,
        IStoreAppService storeAppService,
        ICorporateSettingAppService corporateSettingAppService
    )
        : base(repository)
    {
        _countryAppService = countryAppService;
        _stateProvinceAppService = stateProvinceAppService;
        _stringLocalizer = stringLocalizer;
        _auditLogAppService = auditLogAppService;
        _storeRepository = storeRepository;
        _deliveryZoneAppService = deliveryZoneAppService;
        _storeAppService = storeAppService;
        _corporateSettingAppService = corporateSettingAppService;
        GetPolicyName = ClientPortalPermissions.DeliveryShortCodes.Default;
        CreatePolicyName = ClientPortalPermissions.DeliveryShortCodes.CreateAndEdit;
        UpdatePolicyName = ClientPortalPermissions.DeliveryShortCodes.CreateAndEdit;
        DeletePolicyName = ClientPortalPermissions.DeliveryShortCodes.Delete;
    }

    [CustomAuthorize(
        ClientPortalPermissions.DeliveryShortCodes.Default,
        ClientPortalPermissions.DeliveryShortCodes.Export
    )]
    public override async Task<PagedResultDto<DeliveryShortCodeDto>> GetListAsync(
        FilterPagedAndSortedResultRequestDto input
    )
    {
        var query = await Repository.GetQueryableAsync();

        if (!string.IsNullOrEmpty(input.Filter))
        {
            query = query.Where(x =>
                x.Code.Contains(input.Filter) || x.Name.Contains(input.Filter)
            );
        }

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderBy(input.Sorting ?? nameof(DeliveryShortCode.Code))
            .PageBy(input.SkipCount, input.MaxResultCount)
            .ToListAsync();

        var countryIds = items.Select(e => e.CountryId).Distinct();
        var stateProvinceIds = items.Select(e => e.StateProvinceId).Distinct();
        var countries = (
            await _countryAppService.GetByIdsAsync(countryIds.ToArray())
        ).ToImmutableDictionary(keySelector: e => e.Id, elementSelector: e => e.Name);
        var stateProvinces = (
            await _stateProvinceAppService.GetByIdsAsync(stateProvinceIds.ToArray())
        ).ToImmutableDictionary(keySelector: e => e.Id, elementSelector: e => e.Name);

        var storeIds = items
            .Where(c => c.StoreId.HasValue)
            .Select(c => c.StoreId!.Value)
            .Distinct();
        var zoneIds = items.Where(c => c.ZoneId.HasValue).Select(c => c.ZoneId!.Value).Distinct();

        var storeDict = ImmutableDictionary<Guid, string>.Empty;
        var deliveryZoneDict = ImmutableDictionary<Guid, string>.Empty;

        if (storeIds.Any())
        {
            storeDict = (
                await _storeAppService.GetByIdsAsync(storeIds.ToArray())
            ).ToImmutableDictionary(keySelector: e => e.Id, elementSelector: e => e.StoreCode);
        }

        if (zoneIds.Any())
        {
            deliveryZoneDict = (
                await _deliveryZoneAppService.GetByIdsAsync(zoneIds.ToArray())
            ).ToImmutableDictionary(keySelector: e => e.Id, elementSelector: e => e.Name);
        }

        var deliveryShortCodeDtos = ObjectMapper.Map<
            List<DeliveryShortCode>,
            List<DeliveryShortCodeDto>
        >(items);
        deliveryShortCodeDtos.ForEach(e =>
        {
            e.Country = countries[e.CountryId];
            e.StateProvince = stateProvinces[e.StateProvinceId];
            e.StoreCode =
                e.StoreId.HasValue && storeDict.TryGetValue(e.StoreId.Value, out var storeCode)
                    ? storeCode
                    : string.Empty;
            e.DeliveryZone =
                e.ZoneId.HasValue && deliveryZoneDict.TryGetValue(e.ZoneId.Value, out var zoneName)
                    ? zoneName
                    : string.Empty;
        });

        return new PagedResultDto<DeliveryShortCodeDto>(totalCount, deliveryShortCodeDtos);
    }

    [Authorize(ClientPortalPermissions.DeliveryShortCodes.Import)]
    public async Task ImportAsync(List<ImportDeliveryShortCodeDto> shortCodeList)
    {
        var countryNames = shortCodeList
            .Select(x => x.Country)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        var stateNames = shortCodeList
            .Select(x => x.StateProvince)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        var defaultCorporateCountryId =
            await _corporateSettingAppService.GetCorporateCountrySettingAsync();
        var matchingCountries = await _countryAppService.GetByCountryNamesAsync(countryNames);
        var countryIds = matchingCountries.Select(x => x.Id).ToList();
        if (countryIds.Count == 0)
        {
            countryIds = [defaultCorporateCountryId];
        }

        var matchingStates = (await _stateProvinceAppService.GetByCountryIdsAsync(countryIds))
            .Where(s => stateNames.Contains(s.Name, StringComparer.OrdinalIgnoreCase))
            .ToList();

        if (matchingStates.Count == 0)
            throw new UserFriendlyException(
                _stringLocalizer["DeliveryShortCodeImport:InvalidStateFound"]
            );

        var shopCodes = shortCodeList.Select(x => x.StoreCode).Distinct().ToList();

        var shops = await (await _storeRepository.GetQueryableAsync())
            .Where(c => shopCodes.Contains(c.StoreCode))
            .ToListAsync();

        var invalidDeliveryTypes = shortCodeList
            .Where(item => !Enum.TryParse<DeliveryType>(item.TypeofDelivery, true, out _))
            .ToList();

        if (invalidDeliveryTypes.Count > 0)
            throw new UserFriendlyException("DeliveryShortCodeImport:InvalidDeliveryTypeFound");

        shortCodeList = shortCodeList
            .Select(item =>
            {
                Enum.TryParse<DeliveryType>(item.TypeofDelivery, true, out var deliveryType);
                item.DeliveryType = deliveryType;
                return item;
            })
            .ToList();

        var zoneNames = shortCodeList
            .Select(x => x.DeliveryZone)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        var matchingZones = await _deliveryZoneAppService.GetByZoneNamesAsync(zoneNames);

        if (matchingZones.Count == 0)
            throw new UserFriendlyException(
                _stringLocalizer["DeliveryShortCodeImport:InvalidZoneFound"]
            );

        if (
            shortCodeList.Exists(sc =>
                !sc.UseDefaultDeliveryCharge && sc.SpecialDeliveryCharge == 0
            )
        )
            throw new UserFriendlyException(
                _stringLocalizer["DeliveryShortCodeImport:SpecialDeliveryCharge"]
            );

        var countriesDictionary = matchingCountries.ToImmutableDictionary(c => c.Name, c => c.Id);
        var statesDictionary = matchingStates.ToImmutableDictionary(s => s.Name, s => s.Id);
        var shopsDictionary = shops.ToImmutableDictionary(s => s.StoreCode, s => s.Id);
        var zonesDictionary = matchingZones.ToImmutableDictionary(z => z.Name, z => z.Id);

        var deliveryShortCodes = shortCodeList
            .Select(x =>
            {
                var deliveryShortCode = new DeliveryShortCode
                {
                    Code = x.ShortCode,
                    Name = x.LocationName,
                    Address1 = x.Address1,
                    Address2 = x.Address2,
                    City = x.City,
                    ZipCode = x.ZipCode,
                    PhoneNumber = x.PhoneNumber,
                    SpecialInstruction = x.SpecialInstruction,
                    DeliveryType = x.DeliveryType,
                    UseDefaultDeliveryCharge = x.UseDefaultDeliveryCharge,
                    SpecialDeliveryCharge = x.SpecialDeliveryCharge,
                };

                deliveryShortCode.CountryId = string.IsNullOrEmpty(x.Country)
                    ? defaultCorporateCountryId
                    : countriesDictionary.GetValueOrDefault(x.Country, Guid.Empty);
                deliveryShortCode.StateProvinceId = statesDictionary.GetValueOrDefault(
                    x.StateProvince,
                    Guid.Empty
                );
                deliveryShortCode.StoreId = shopsDictionary.GetValueOrDefault(
                    x.StoreCode,
                    Guid.Empty
                );
                deliveryShortCode.ZoneId = zonesDictionary.GetValueOrDefault(
                    x.DeliveryZone,
                    Guid.Empty
                );

                return deliveryShortCode;
            })
            .ToList();

        await Repository.InsertManyAsync(deliveryShortCodes, autoSave: true);
    }

    public override async Task<DeliveryShortCodeDto> CreateAsync(
        CreateUpdateDeliveryShortCodeDto input
    )
    {
        var deliveryShortCodeDto = await base.CreateAsync(input);

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Delivery,
            "Delivery Short Code Created",
            "Delivery",
            deliveryShortCodeDto.Id
        );

        return deliveryShortCodeDto;
    }

    public override async Task<DeliveryShortCodeDto> UpdateAsync(
        Guid id,
        CreateUpdateDeliveryShortCodeDto input
    )
    {
        var deliveryShortCodeDto = await base.UpdateAsync(id, input);

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Delivery,
            "Delivery Short Code Updated",
            "Delivery",
            deliveryShortCodeDto.Id
        );

        return deliveryShortCodeDto;
    }

    public override async Task DeleteAsync(Guid id)
    {
        await CheckDeletePolicyAsync();

        var deliveryShortCode = await Repository.FirstOrDefaultAsync(e => e.Id == id);

        if (deliveryShortCode is null)
        {
            throw new UserFriendlyException(
                _stringLocalizer["DeliveryShortCode:DeliveryShortCodeNotFoundException"]
            );
        }

        await base.DeleteAsync(id);

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Delivery,
            "Delivery Short Code Deleted",
            "Delivery",
            deliveryShortCode.Id
        );
    }

    [CustomAuthorize(
        ClientPortalPermissions.Deliveries.Default,
        ClientPortalPermissions.Orders.CreateAndEdit
    )]
    public async Task<ListResultDto<DeliveryShortCodeDto>> GetAllListAsync()
    {
        var deliveryShortCodeQueryable = await Repository.GetQueryableAsync();
        var addressShortCodes = await AsyncExecuter.ToListAsync(
            deliveryShortCodeQueryable.AsNoTracking().OrderBy(c => c.Name)
        );

        return new ListResultDto<DeliveryShortCodeDto>(
            ObjectMapper.Map<List<DeliveryShortCode>, List<DeliveryShortCodeDto>>(addressShortCodes)
        );
    }
}
