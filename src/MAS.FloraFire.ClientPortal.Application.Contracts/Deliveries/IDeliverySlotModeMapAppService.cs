using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.Deliveries
{
    public interface IDeliverySlotModeMapAppService
        : ICrudAppService<DeliverySlotModeMapDto, Guid, PagedAndSortedResultRequestDto> { }
}
