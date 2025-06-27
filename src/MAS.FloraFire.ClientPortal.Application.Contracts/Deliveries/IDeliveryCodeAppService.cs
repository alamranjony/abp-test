using System;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.Deliveries;

public interface IDeliveryCodeAppService
    : ICrudAppService<
        DeliveryCodeDto,
        Guid,
        FilterPagedAndSortedDeliveryCodeResultRequestDto,
        CreateOrUpdateDeliveryCodeDto
    > { }
