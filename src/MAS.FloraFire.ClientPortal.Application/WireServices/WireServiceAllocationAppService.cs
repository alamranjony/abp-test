using System;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Common;
using MAS.FloraFire.ClientPortal.Services;
using MAS.FloraFire.ClientPortal.Settings.StoreSpecificSettings;
using MAS.FloraFire.ClientPortal.Shops;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.WireServices;

public class WireServiceAllocationAppService : ApplicationService
{
    private readonly IStoreContextService _storeContextService;
    private readonly IRepository<WireServiceAllocationSetting> _repository;
    private readonly IRepository<Shop> _shopRepository;

    public WireServiceAllocationAppService(
        IRepository<WireServiceAllocationSetting> repository,
        IStoreContextService storeContextService,
        IRepository<Shop> shopRepository
    )
    {
        _repository = repository;
        _storeContextService = storeContextService;
        _shopRepository = shopRepository;
    }

    public async Task<WireService> GetWireServiceForNextOrderAsync(
        int wireServiceId = default,
        bool isModifyOrderCount = false
    )
    {
        var currentStore =
            await _storeContextService.GetCurrentStoreAsync()
            ?? throw new Exception("No store found");

        var query = await _repository.GetQueryableAsync();
        var wireServiceAllocations = await query
            .AsNoTracking()
            .Where(e => e.StoreId == currentStore.Id && e.Quota > 0)
            .OrderBy(e => e.WireServiceType)
            .ToListAsync();

        if (!wireServiceAllocations.Any())
        {
            throw new Exception("No available wire services with quota.");
        }

        var allocationMap = wireServiceAllocations.ToDictionary(e => (int)e.WireServiceType);

        if (allocationMap.TryGetValue(wireServiceId, out var specifiedAllocation))
        {
            if (!isModifyOrderCount)
            {
                return (WireService)wireServiceId;
            }

            specifiedAllocation.OrderCount++;
            await _repository.UpdateAsync(specifiedAllocation);

            return (WireService)wireServiceId;
        }

        var minDivision = allocationMap.Values.Min(e => e.OrderCount / (uint)e.Quota);

        foreach (var allocation in allocationMap.Values)
        {
            var division = allocation.OrderCount / (uint)allocation.Quota;
            var remainder = allocation.OrderCount % (uint)allocation.Quota;

            if (division == minDivision && remainder < allocation.Quota)
            {
                if (!isModifyOrderCount)
                {
                    return allocation.WireServiceType;
                }

                allocation.OrderCount++;
                await _repository.UpdateAsync(allocation);

                return allocation.WireServiceType;
            }
        }

        throw new Exception("No eligible wire service found for allocation.");
    }

    public async Task<ShopDto?> GetFilteredShopDtoForWireOutOrderAsync(
        WireService wireService,
        string zipCode,
        decimal orderAmount,
        DateTime deliveryFromDate,
        DateTime deliveryToDate
    )
    {
        var days = Enumerable
            .Range(0, (deliveryToDate - deliveryFromDate).Days + 1)
            .Select(i => deliveryFromDate.AddDays(i).DayOfWeek)
            .ToList();

        var query = (await _shopRepository.GetQueryableAsync())
            .AsNoTracking()
            .Include(e => e.ShopDeliveryDetails)
            .Where(e =>
                e.WireServiceId == wireService
                && e.MinOrderAmount <= orderAmount
                && e.ZipCode.Contains(zipCode)
                && e.ShopDeliveryDetails.Any(f => days.Contains(f.WorkingDaySchedule))
            )
            .OrderBy(e => e.IsPreferred);

        var shop = await query.FirstOrDefaultAsync();

        return ObjectMapper.Map<Shop?, ShopDto?>(shop);
    }
}
