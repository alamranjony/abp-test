using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.MessageShortCuts
{
    public interface IMessageShortCutAppService
        : ICrudAppService<
            MessageShortCutDto,
            Guid,
            PagedAndSortedResultRequestDto,
            CreateOrUpdateMessageShortCutDto
        > { }
}
