using System;
using MAS.FloraFire.ClientPortal.Shared;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.Discounts;

public interface IDiscountAppService
    : ICrudAppService<
        DiscountDto,
        Guid,
        FilterPagedAndSortedResultRequestDto,
        CreateUpdateDiscountDto
    > { }
