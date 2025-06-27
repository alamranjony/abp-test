using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.Deliveries;

public interface IDeliveryZoneAppService
    : ICrudAppService<
        DeliveryZoneDto,
        Guid,
        PagedAndSortedResultRequestDto,
        CreateUpdateDeliveryZoneDto
    >
{
    Task<IList<DeliveryZoneDto>> GetDeliveryZoneListAsync();
    Task<List<DeliveryZoneDto>> GetByZoneNamesAsync(List<string?> deliveryZoneNames);
    Task<List<DeliveryZoneDto>> GetByIdsAsync(Guid[] ids);
}
