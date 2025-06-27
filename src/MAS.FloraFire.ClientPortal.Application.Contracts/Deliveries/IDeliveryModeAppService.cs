using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.Deliveries;

public interface IDeliveryModeAppService
    : ICrudAppService<
        DeliveryModeDto,
        Guid,
        PagedAndSortedResultRequestDto,
        CreateUpdateDeliveryModeDto
    >
{
    public Task<DeliveryModeDto?> GetDeliveryModeWithSlotsByDeliveryDateAsync(DateTime deliveryDate);
}
