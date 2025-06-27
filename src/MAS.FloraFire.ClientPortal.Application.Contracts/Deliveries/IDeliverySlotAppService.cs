using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.Deliveries
{
    public interface IDeliverySlotAppService
        : ICrudAppService<
            DeliverySlotDto,
            Guid,
            PagedAndSortedResultRequestDto,
            CreateUpdateDeliverySlotDto
        >
    {
        Task<DeliverySlotDto> SetDeliveryCutOffAsync(
            Guid deliverySlotId,
            CreateUpdateDeliverySlotDto createUpdateDeliverySlotDto
        );
        Task<IList<DeliverySlotCutOffDto>> GetDeliverySlotCutOffListAsync(Guid deliverySlotId);
        Task DeleteDeliverySlotCutOffAsync(Guid cutoffId);
        Task<Guid?> GetDeliverySlotIdByDeliveryDateAndZoneIdAsync(DateTime deliveryDate, Guid? zoneId);
        Task<Guid> FindDeliverySlotByZoneIdAndModeIdAsync(
            DateTime deliveryDate,
            Guid? zoneId,
            DeliveryType deliveryType
        );

        Task MapDeliverySlotToSubOrderAsync(Guid slotId, Guid subOrderId, DateTime deliveryDate);
    }
}
