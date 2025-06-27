using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.DeliveryManagement;

public interface IDriverStatusTrackerAppService
    : ICrudAppService<
        DriverStatusTrackerDto,
        Guid,
        PagedAndSortedResultRequestDto,
        CreateUpdateDriverStatusTrackerDto
    > { }
