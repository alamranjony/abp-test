using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.Deliveries
{
    public interface IDeliverySlotZoneMapAppService
        : ICrudAppService<DeliverySlotZoneMapDto, Guid, PagedAndSortedResultRequestDto> { }
}
