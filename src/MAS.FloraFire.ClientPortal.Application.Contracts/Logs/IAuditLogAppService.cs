using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.Logs;

public interface IAuditLogAppService
    : ICrudAppService<
        AuditLogDto,
        Guid,
        FilterPagedAndSortedAuditLogResultRequestDto,
        CreateUpdateAuditLogDto
    >
{
    Task InsertAuditLogAsync(
        string systemKeyword,
        string comment,
        string? entityName = null,
        Guid? entityId = null
    );
    Task<List<AuditLogWorkerDto>> GetLastSevenDaysAuditLogs();
}
