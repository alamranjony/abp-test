using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Shared;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.Orders;

public interface ISubOrderAppService
    : ICrudAppService<
        SubOrderDto,
        Guid,
        FilterPagedAndSortedResultRequestDto,
        CreateUpdateSubOrderDto
    >
{
    Task<List<SubOrderDto>> GetSubOrdersByDeliveryDateAsync(DateTime deliveryDate, List<Guid> storeIds);
    Task SetSubOrdersToBeDeliveredAsync(List<Guid> subOrderIds);
    Task SetSubOrdersOnRouteAsync(List<Guid> subOrderIds);
    Task SetSubOrdersOutOnDeliveryAsync(List<Guid> subOrderIds);
    Task SetSubOrdersAlreadyDeliveredAsync(List<Guid> subOrderIds);
}
