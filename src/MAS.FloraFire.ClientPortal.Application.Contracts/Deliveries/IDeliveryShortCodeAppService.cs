using System;
using MAS.FloraFire.ClientPortal.Shared;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.Deliveries;

public interface IDeliveryShortCodeAppService
    : ICrudAppService<
        DeliveryShortCodeDto,
        Guid,
        FilterPagedAndSortedResultRequestDto,
        CreateUpdateDeliveryShortCodeDto
    > { }
