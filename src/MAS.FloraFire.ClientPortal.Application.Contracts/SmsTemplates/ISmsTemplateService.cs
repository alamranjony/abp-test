using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Shared;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.SmsTemplates;

public interface ISmsTemplateService
    : ICrudAppService<
        SmsTemplateDto,
        Guid,
        FilterPagedAndSortedResultRequestDto,
        CreateUpdateSmsTemplateDto
    >
{
    Task<bool> IsSystemNameExist(string systemName);
    Task<SmsTemplateDto?> GetSmsTemplateBySystemName(string systemName);
    Task<List<SmsTemplateDto>> GetTemplateLookupAsync();
}
