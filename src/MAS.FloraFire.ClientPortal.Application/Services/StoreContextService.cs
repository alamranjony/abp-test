using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using AutoMapper;
using MAS.FloraFire.ClientPortal.Employees;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Stores;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Volo.Abp;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Uow;
using Volo.Abp.Users;

namespace MAS.FloraFire.ClientPortal.Services;

public class StoreContextService : IStoreContextService, IScopedDependency
{
    private const string StoreKey = "CurrentStore";
    private readonly IRepository<Store, Guid> _storeRepository;
    private readonly IRepository<Employee, Guid> _employeeRepository;
    private readonly IMapper _mapper;
    private readonly IRepository<UserCurrentStoreMap, Guid> _userCurrentStoreMapRepository;
    private readonly IUnitOfWorkManager _uowManager;
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;
    private readonly Lazy<ICurrentUser> _lazyCurrentUser;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public StoreContextService(
        IRepository<Store, Guid> storeRepository,
        IRepository<Employee, Guid> employeeRepository,
        IMapper mapper,
        IRepository<UserCurrentStoreMap, Guid> userCurrentStoreMapRepository,
        IUnitOfWorkManager uowManager,
        IStringLocalizer<ClientPortalResource> stringLocalizer,
        ICurrentUser currentUser,
        IHttpContextAccessor httpContextAccessor
    )
    {
        _storeRepository = storeRepository;
        _employeeRepository = employeeRepository;
        _mapper = mapper;
        _userCurrentStoreMapRepository = userCurrentStoreMapRepository;
        _uowManager = uowManager;
        _stringLocalizer = stringLocalizer;
        _httpContextAccessor = httpContextAccessor;
        _lazyCurrentUser = new Lazy<ICurrentUser>(() => currentUser);
    }

    private ICurrentUser CurrentUser => _lazyCurrentUser.Value;

    public async Task SetStoreContextAsync(ClaimsPrincipal principal, string? storeCode = null)
    {
        var sub = principal.FindFirst("sub")?.Value;
        Guid? storeId;

        if (sub == null || !Guid.TryParse(sub, out var userId))
        {
            throw new Exception("Invalid user ID.");
        }

        var employee = await _employeeRepository.FirstOrDefaultAsync(e => e.UserId == userId);

        if (employee == null)
        {
            Store? store;
            if (storeCode is not null)
            {
                store = await _storeRepository.FirstOrDefaultAsync(e => e.StoreCode == storeCode);
            }
            else
            {
                store =
                    await _storeRepository.FirstOrDefaultAsync(s => s.IsPrimaryStore)
                    ?? await _storeRepository.FirstOrDefaultAsync();
            }
            storeId = store?.Id;
        }
        else
        {
            storeId = employee.LocationId;
        }

        var userCurrentStoreMap = await _userCurrentStoreMapRepository.FirstOrDefaultAsync(e =>
            e.UserId == userId
        );

        if (userCurrentStoreMap == null)
        {
            await _userCurrentStoreMapRepository.InsertAsync(
                new UserCurrentStoreMap { UserId = userId, StoreId = storeId }
            );
        }
        else
        {
            userCurrentStoreMap.StoreId = storeId;
            await _userCurrentStoreMapRepository.UpdateAsync(userCurrentStoreMap);
        }

        _httpContextAccessor.HttpContext?.Items.Remove(StoreKey);
    }

    public async Task<StoreDto?> GetCurrentStoreAsync()
    {
        if (!CurrentUser.IsAuthenticated)
        {
            return null;
        }

        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext?.Items.TryGetValue(StoreKey, out var cached) ?? false)
        {
            return cached as StoreDto;
        }

        Store? store;
        using (var uow = _uowManager.Begin())
        {
            var storeQuery = await _storeRepository.GetQueryableAsync();
            var storeMapQuery = await _userCurrentStoreMapRepository.GetQueryableAsync();

            store = await (
                from s in storeQuery
                join storeMap in storeMapQuery on s.Id equals storeMap.StoreId
                where storeMap.UserId == CurrentUser.Id
                select s
            )
                .AsNoTracking()
                .FirstOrDefaultAsync();

            await uow.CompleteAsync();
        }

        var storeDto = _mapper.Map<Store?, StoreDto?>(store);
        httpContext?.Items.TryAdd(StoreKey, storeDto);

        return storeDto;
    }

    public async Task ChangeCurrentStoreAsync(Guid storeId)
    {
        var userCurrentStoreMap = await _userCurrentStoreMapRepository.FirstOrDefaultAsync(e =>
            e.UserId == CurrentUser.Id
        );

        if (userCurrentStoreMap == null)
        {
            throw new Exception("User current store map not found.");
        }

        userCurrentStoreMap.StoreId = storeId;
        await _userCurrentStoreMapRepository.UpdateAsync(userCurrentStoreMap);

        _httpContextAccessor.HttpContext?.Items.Remove(StoreKey);
    }

    public async Task<StoreDto> GetCurrentStoreOrThrowAsync()
    {
        var currentStore = await GetCurrentStoreAsync();
        if (currentStore is null)
        {
            throw new UserFriendlyException(_stringLocalizer["Store:StoreNotFoundException"]);
        }

        return currentStore;
    }
}
