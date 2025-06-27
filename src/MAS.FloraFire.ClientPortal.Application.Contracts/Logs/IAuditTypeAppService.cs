using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.Logs;

public interface IAuditTypeAppService
    : ICrudAppService<AuditTypeDto, Guid, PagedAndSortedResultRequestDto, CreateUpdateAuditTypeDto>
{
    public Task<AuditTypeDto?> GetBySystemKeyWordAsync(string systemKeyWord);
    Task<ListResultDto<AuditTypeLookupDto>> GetAuditTypeLookupAsync();
}
