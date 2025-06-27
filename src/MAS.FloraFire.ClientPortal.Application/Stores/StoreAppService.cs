using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Countries;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Logs;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.Services;
using MAS.FloraFire.ClientPortal.StateProvinces;
using MAS.FloraFire.ClientPortal.StoreWorkHours;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Content;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.FeatureManagement;
using Volo.Abp.MultiTenancy;
using Volo.Abp.SettingManagement;
using Volo.Abp.TenantManagement;
using IdentityUser = Volo.Abp.Identity.IdentityUser;

namespace MAS.FloraFire.ClientPortal.Stores;

public class StoreAppService
    : CrudAppService<Store, StoreDto, Guid, PagedAndSortedResultRequestDto, CreateUpdateStoreDto>,
        IStoreAppService
{
    private readonly IRepository<StoreWorkHour> _storeWorkHourRepository;
    private readonly ICountryAppService _countryAppService;
    private readonly ICurrentTenant _currentTenant;
    private readonly ITenantRepository _tenantRepository;
    private readonly IFeatureManager _featureManager;
    private readonly IAuditLogAppService _auditLogAppService;
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;
    private readonly IStoreContextService _storeContextService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly IRepository<StateProvince, Guid> _stateProvinceRepository;
    private readonly ISettingManager _settingManager;

    public StoreAppService(
        IRepository<Store, Guid> repository,
        IRepository<StoreWorkHour> storeWorkHourRepository,
        ICountryAppService countryAppService,
        ICurrentTenant currentTenant,
        ITenantRepository tenantRepository,
        IFeatureManager featureManager,
        IAuditLogAppService auditLogAppService,
        IStringLocalizer<ClientPortalResource> stringLocalizer,
        IStoreContextService storeContextService,
        IHttpContextAccessor httpContextAccessor,
        UserManager<IdentityUser> userManager,
        IRepository<StateProvince, Guid> stateProvinceRepository,
        ISettingManager settingManager
    )
        : base(repository)
    {
        GetPolicyName = ClientPortalPermissions.Stores.Default;
        GetListPolicyName = ClientPortalPermissions.Stores.Default;
        CreatePolicyName = ClientPortalPermissions.Stores.Default;
        UpdatePolicyName = ClientPortalPermissions.Stores.Default;
        DeletePolicyName = ClientPortalPermissions.Stores.Default;

        _storeWorkHourRepository = storeWorkHourRepository;
        _countryAppService = countryAppService;
        _currentTenant = currentTenant;
        _tenantRepository = tenantRepository;
        _featureManager = featureManager;
        _auditLogAppService = auditLogAppService;
        _stringLocalizer = stringLocalizer;
        _storeContextService = storeContextService;
        _httpContextAccessor = httpContextAccessor;
        _userManager = userManager;
        _stateProvinceRepository = stateProvinceRepository;
        _settingManager = settingManager;
    }

    #region Utilities

    private async Task<IList<StoreWorkHourLookupDto>> GetStoreWorkHourLookupAsync(Guid storeId)
    {
        var queryable = (await _storeWorkHourRepository.GetQueryableAsync()).Where(x =>
            x.StoreId == storeId
        );

        var queryResult = await AsyncExecuter.ToListAsync(queryable);

        if (queryResult.Count() == 0)
        {
            queryResult = new List<StoreWorkHour>
            {
                new StoreWorkHour { Day = DayOfWeek.Sunday },
                new StoreWorkHour { Day = DayOfWeek.Monday },
                new StoreWorkHour { Day = DayOfWeek.Tuesday },
                new StoreWorkHour { Day = DayOfWeek.Wednesday },
                new StoreWorkHour { Day = DayOfWeek.Thursday },
                new StoreWorkHour { Day = DayOfWeek.Friday },
                new StoreWorkHour { Day = DayOfWeek.Saturday },
            };
        }

        return new List<StoreWorkHourLookupDto>(
            queryResult
                .Select(x =>
                {
                    var storeWorkHourDto = ObjectMapper.Map<StoreWorkHour, StoreWorkHourLookupDto>(
                        x
                    );
                    storeWorkHourDto.DayName = Enum.GetName(typeof(DayOfWeek), x.Day) ?? "";
                    return storeWorkHourDto;
                })
                .ToList()
        );
    }
    #endregion

    public override async Task<StoreDto> GetAsync(Guid id)
    {
        var query = await Repository.GetQueryableAsync();

        var queryResult = await AsyncExecuter.FirstOrDefaultAsync(query.Where(x => x.Id == id));
        if (queryResult == null)
        {
            throw new EntityNotFoundException(typeof(Store), id);
        }

        var storeDto = ObjectMapper.Map<Store, StoreDto>(queryResult);

        storeDto.StoreWorkHours = await GetStoreWorkHourLookupAsync(id);

        return storeDto;
    }

    public override async Task<PagedResultDto<StoreDto>> GetListAsync(
        PagedAndSortedResultRequestDto input
    )
    {
        await CheckGetListPolicyAsync();

        var queryable = await Repository.GetQueryableAsync();

        var query = queryable
            .OrderByDescending(x => x.CreationTime)
            .Skip(input.SkipCount)
            .Take(input.MaxResultCount);

        var queryResult = await AsyncExecuter.ToListAsync(query);

        var storeDtos = queryResult
            .Select(x =>
            {
                var StoreDto = ObjectMapper.Map<Store, StoreDto>(x);
                return StoreDto;
            })
            .ToList();

        var totalCount = await Repository.GetCountAsync();

        return new PagedResultDto<StoreDto>(totalCount, storeDtos);
    }

    public override async Task<StoreDto> CreateAsync(CreateUpdateStoreDto input)
    {
        var storeDto = await base.CreateAsync(input);

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Store,
            "Store Created",
            "Store",
            storeDto.Id
        );

        return storeDto;
    }

    public override async Task<StoreDto> UpdateAsync(Guid id, CreateUpdateStoreDto input)
    {
        var storeDto = await base.UpdateAsync(id, input);

        if (input.StoreWorkHours.Count > 0)
        {
            foreach (var item in input.StoreWorkHours)
            {
                if (item != null)
                {
                    var workHour = ObjectMapper.Map<CreateUpdateStoreWorkHourDto, StoreWorkHour>(
                        item
                    );
                    workHour.StoreId = id;

                    var existingWorkHour = await _storeWorkHourRepository.FirstOrDefaultAsync(x =>
                        x.StoreId == id && x.Day == workHour.Day
                    );
                    if (existingWorkHour != null)
                    {
                        existingWorkHour.StartTime = workHour.StartTime;
                        existingWorkHour.EndTime = workHour.EndTime;
                        existingWorkHour.IsClose = workHour.IsClose;
                        await _storeWorkHourRepository.UpdateAsync(existingWorkHour);
                    }
                    else
                        await _storeWorkHourRepository.InsertAsync(workHour);
                }
            }
        }

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Store,
            "Store Updated",
            "Store",
            storeDto.Id
        );

        return storeDto;
    }

    public override async Task DeleteAsync(Guid id)
    {
        await CheckDeletePolicyAsync();

        var store = await Repository.FirstOrDefaultAsync(e => e.Id == id);

        if (store is null)
        {
            throw new UserFriendlyException(_stringLocalizer["Store:StoreNotFoundException"]);
        }

        await base.DeleteAsync(id);

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Store,
            "Store Deleted",
            "Store",
            store.Id
        );
    }

    public async Task UploadLogo(IRemoteStreamContent file, Guid id)
    {
        var query = await Repository.GetQueryableAsync();
        var queryResult = await AsyncExecuter.FirstOrDefaultAsync(query.Where(x => x.Id == id));

        if (queryResult == null)
            throw new EntityNotFoundException(typeof(Store), id);

        using (var memoryStream = new MemoryStream())
        {
            await file.GetStream().CopyToAsync(memoryStream);
            queryResult.Logo = memoryStream.ToArray();
            await Repository.UpdateAsync(queryResult);
        }
    }

    public async Task<IRemoteStreamContent> GetLogo(Guid id)
    {
        var query = await Repository.GetQueryableAsync();
        var queryResult = await AsyncExecuter.FirstOrDefaultAsync(query.Where(x => x.Id == id));

        if (queryResult == null)
            throw new EntityNotFoundException(typeof(Store), id);

        if (queryResult.Logo != null && queryResult.Logo.Length > 0)
        {
            var stream = new MemoryStream(queryResult.Logo);
            return new RemoteStreamContent(stream, "image/png");
        }
        return new RemoteStreamContent(new MemoryStream(), "application/octet-stream");
    }

    [AllowAnonymous]
    public async Task<ListResultDto<StoreLookupDto>> GetStoreLookupAsync()
    {
        var query = await Repository.GetQueryableAsync();

        return new ListResultDto<StoreLookupDto>(
            await query
                .Select(e => new StoreLookupDto
                {
                    Id = e.Id,
                    StoreCode = e.StoreCode,
                    StoreName = e.StoreName,
                })
                .OrderBy(c => c.StoreName)
                .ToListAsync()
        );
    }

    public async Task<List<StoreLookupDto>> GetStoresForSelection()
    {
        var stores = await Repository.ToListAsync();
        if (stores.Count == 0)
        {
            return [];
        }

        var currentStore = await _storeContextService.GetCurrentStoreAsync();
        currentStore ??= ObjectMapper.Map<Store, StoreDto>(stores.First());
        return stores
            .Select(e => new StoreLookupDto
            {
                Id = e.Id,
                StoreCode = e.StoreCode,
                StoreName = e.StoreName,
                IsSelected = e.Id == currentStore.Id,
            })
            .OrderBy(c => c.StoreName)
            .ThenBy(c => c.StoreCode)
            .ToList();
    }

    public async Task ChangeCurrentStoreAsync(Guid storeId)
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext?.User == null)
        {
            throw new UserFriendlyException("User not found");
        }

        var user = await _userManager.GetUserAsync(httpContext.User);
        if (user == null)
        {
            throw new UserFriendlyException("User not found");
        }

        await _storeContextService.ChangeCurrentStoreAsync(storeId);
    }

    public ListResultDto<SelectListItemDto> GetTimeZoneLookup()
    {
        var timeZones = TimeZoneInfo
            .GetSystemTimeZones()
            .Select(e => new SelectListItemDto { Text = e.DisplayName, Value = e.Id })
            .ToList();

        return new ListResultDto<SelectListItemDto>(timeZones);
    }

    [Authorize(ClientPortalPermissions.Stores.Default)]
    public async Task SyncStore(string tenantName, List<EcomStoreDto> ecomStoreDtos)
    {
        var tenant = await _tenantRepository.FindByNameAsync(tenantName);
        if (tenant == null)
        {
            throw new UserFriendlyException("Tenant not found");
        }

        using (_currentTenant.Change(tenant.Id))
        {
            var countryCodes = ecomStoreDtos
                .Select(dto => dto.TwoLetterISOCode)
                .Distinct()
                .ToArray();
            var abbreviations = ecomStoreDtos.Select(dto => dto.Abbreviation).Distinct().ToArray();

            var countries = await _countryAppService.GetByCountryCodesAsync(countryCodes);
            var countryIds = countries.Select(c => c.Id).ToList();
            var states = await _stateProvinceRepository.GetListAsync(c =>
                abbreviations.Contains(c.Abbreviation) && countryIds.Contains(c.CountryId)
            );

            var countryDictionary = countries.ToDictionary(c => c.TwoLetterIsoCode, c => c.Id);

            var storesToInsert = new List<Store>();
            var storesToUpdate = new List<Store>();

            foreach (var dto in ecomStoreDtos)
            {
                var countryId = countryDictionary.TryGetValue(
                    dto.TwoLetterISOCode,
                    out var countryIdValue
                )
                    ? countryIdValue
                    : Guid.Empty;
                var provinceId =
                    states
                        .FirstOrDefault(x =>
                            x.Abbreviation == dto.Abbreviation && x.CountryId == countryId
                        )
                        ?.Id ?? Guid.Empty;

                var existingStore = await Repository.FirstOrDefaultAsync(s =>
                    s.StoreCode == dto.StoreCode
                );

                if (existingStore != null)
                {
                    existingStore.StoreName = dto.StoreName;
                    existingStore.ContactName = dto.ContactName;
                    existingStore.Email = dto.Email;
                    existingStore.AddressLine1 = dto.Address;
                    existingStore.AddressLine2 = dto.AddressCont;
                    existingStore.City = dto.City;
                    existingStore.ZipCode = dto.Zip;
                    existingStore.ProvinceId = provinceId;
                    existingStore.CountryId = countryId;
                    existingStore.Phone = dto.PhoneNumber;
                    existingStore.TimeZone = dto.TimeZoneId;
                    existingStore.FaxNumber = dto.FaxNumber;
                    existingStore.IsPrimaryStore = dto.IsPrimaryStore;
                    existingStore.IsAddOnMasDirectory = dto.IsAddOnMasDirectory;
                    existingStore.IsActive = dto.IsActive;
                    existingStore.IsDeleted = dto.IsDeleted;
                    existingStore.Latitude = dto.Latitude;
                    existingStore.Longitude = dto.Longitude;

                    storesToUpdate.Add(existingStore);
                }
                else
                {
                    var newStore = new Store
                    {
                        TenantId = CurrentTenant.Id,
                        StoreCode = dto.StoreCode,
                        StoreName = dto.StoreName,
                        ContactName = dto.ContactName,
                        Email = dto.Email,
                        AddressLine1 = dto.Address,
                        AddressLine2 = dto.AddressCont,
                        City = dto.City,
                        ZipCode = dto.Zip,
                        ProvinceId = provinceId,
                        CountryId = countryId,
                        Phone = dto.PhoneNumber,
                        TimeZone = dto.TimeZoneId,
                        FaxNumber = dto.FaxNumber,
                        IsPrimaryStore = dto.IsPrimaryStore,
                        IsAddOnMasDirectory = dto.IsAddOnMasDirectory,
                        IsActive = dto.IsActive,
                        IsDeleted = dto.IsDeleted,
                        CreationTime = DateTime.UtcNow,
                        Latitude = dto.Latitude,
                        Longitude = dto.Longitude,
                    };

                    storesToInsert.Add(newStore);
                }
            }

            if (storesToInsert.Any())
            {
                await Repository.InsertManyAsync(storesToInsert);
            }

            if (storesToUpdate.Any())
            {
                await Repository.UpdateManyAsync(storesToUpdate);
            }

            if (CurrentUnitOfWork != null)
            {
                await CurrentUnitOfWork.SaveChangesAsync();
            }
        }
    }

    [Authorize(ClientPortalPermissions.Stores.Default)]
    public async Task SyncFeatureValuesAsync(
        string tenantName,
        int packageId,
        List<string> sourceFeatures
    )
    {
        var tenant = await _tenantRepository.FindByNameAsync(tenantName);
        if (tenant == null)
        {
            throw new UserFriendlyException("Tenant not found");
        }

        var existingFeatureValues = await _featureManager.GetAllAsync(
            providerName: "T",
            providerKey: tenant.Id.ToString()
        );

        var existingFeatureNames = existingFeatureValues.Select(fv => fv.Name).ToHashSet();

        if (packageId == 0)
        {
            var featuresToDisable = existingFeatureValues
                .Where(fv => fv.Value == "true")
                .Select(fv => fv.Name)
                .ToList();

            if (featuresToDisable.Any())
            {
                foreach (var feature in featuresToDisable)
                {
                    await _featureManager.SetForTenantAsync(tenant.Id, feature, false.ToString());
                }
            }
        }
        else
        {
            var featuresToEnable = existingFeatureValues
                .Where(fv => sourceFeatures.Contains(fv.Name) && fv.Value != "true")
                .Select(fv => fv.Name)
                .ToList();

            var featuresToDisable = existingFeatureValues
                .Where(fv => !sourceFeatures.Contains(fv.Name) && fv.Value != "false")
                .Select(fv => fv.Name)
                .ToList();

            if (featuresToEnable.Any())
            {
                foreach (var feature in featuresToEnable)
                {
                    await _featureManager.SetForTenantAsync(tenant.Id, feature, true.ToString());
                }
            }

            if (featuresToDisable.Any())
            {
                foreach (var feature in featuresToDisable)
                {
                    await _featureManager.SetForTenantAsync(tenant.Id, feature, false.ToString());
                }
            }

            var newFeaturesToInsert = sourceFeatures
                .Where(feature => !existingFeatureNames.Contains(feature))
                .ToList();

            if (newFeaturesToInsert.Any())
            {
                foreach (var feature in newFeaturesToInsert)
                {
                    await _featureManager.SetForTenantAsync(tenant.Id, feature, true.ToString());
                }
            }
        }
    }

    public async Task<List<StoreDto>> GetByIdsAsync(Guid[] ids)
    {
        if (ids.Length == 0)
            return [];

        var stores = await Repository.GetListAsync(c => ids.Contains(c.Id));
        var storeDtos = ObjectMapper.Map<List<Store>, List<StoreDto>>(stores);
        return storeDtos;
    }

    public async Task<List<StoreDto>> GetByCodesAsync(List<string> codes)
    {
        if (codes.Count == 0)
            return [];

        var stores = await Repository.GetListAsync(c => codes.Contains(c.StoreCode));

        var storeDtos = ObjectMapper.Map<List<Store>, List<StoreDto>>(stores);

        return storeDtos;
    }
}
