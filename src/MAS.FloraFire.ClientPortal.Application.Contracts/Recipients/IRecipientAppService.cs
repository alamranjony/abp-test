using MAS.FloraFire.ClientPortal.Shared;
using System;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.Recipients
{
    public interface IRecipientAppService
        : ICrudAppService<RecipientDto, Guid, FilterPagedAndSortedResultRequestDto, CreateUpdateRecipientDto> { }
}
