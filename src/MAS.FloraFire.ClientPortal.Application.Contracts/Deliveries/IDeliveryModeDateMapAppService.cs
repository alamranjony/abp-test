using System;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Shared;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.Deliveries;

public interface IDeliveryModeDateMapAppService
    : ICrudAppService<
        DeliveryModeDateMapDto,
        Guid,
        FilterPagedAndSortedResultRequestDto,
        CreateUpdateDeliveryModeDateDto
    >
{
    public Task<DeliveryModeDateMapDto> GetDeliveryModeDateMapByDeliveryDateAsync(
        DateTime deliveryDate
    );
}
