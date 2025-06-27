using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.Recipients;

public interface IRecipientPersonalizationAppService
    : ICrudAppService<
        RecipientPersonalizationDto,
        Guid,
        PagedAndSortedResultRequestDto,
        CreateUpdateRecipientPersonalizationDto
    >
{
    public Task<List<RecipientPersonalizationDto>> UpdateRecipientPersonalizationsBySubOrderIdAsync(
        Guid subOrderId,
        List<CreateUpdateRecipientPersonalizationDto> createUpdateRecipientPersonalizationDtos
    );
    public Task<List<RecipientPersonalizationDto>> GetPersonalizationsBySubOrderIdAsync(
        Guid subOrderId
    );
    public Task DeleteBySubOrderIdAsync(Guid subOrderId);
}
