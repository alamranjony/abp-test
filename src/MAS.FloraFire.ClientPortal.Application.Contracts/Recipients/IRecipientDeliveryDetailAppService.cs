using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.Recipients;

public interface IRecipientDeliveryDetailAppService
    : ICrudAppService<
        RecipientDeliveryDetailDto,
        Guid,
        PagedAndSortedResultRequestDto,
        CreateUpdateRecipientDeliveryDetailDto
    > { }
