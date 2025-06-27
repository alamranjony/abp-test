using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Shared;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.Messages;

public interface IMessageTemplateAppService
    : ICrudAppService<
        MessageTemplateDto,
        Guid,
        FilterPagedAndSortedResultRequestDto,
        CreateOrUpdateMessageTemplateDto
    >
{
    Task<List<MessageTemplateDto>> GetMessageTemplatesByNameAsync(string messageTemplateName);
    List<string> GetMessageTemplateSystemNames();
}
