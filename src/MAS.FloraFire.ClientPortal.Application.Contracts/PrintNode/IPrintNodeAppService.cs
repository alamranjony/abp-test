using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.PrintNode;

public interface IPrintNodeAppService : IApplicationService
{
    Task<CreateAccountResponseDto> CreatePrintNodeChildAccountForTenantAsync(Guid tenantId);
    Task<List<PrinterLookupDto>> GetPrintersForCurrentTenantAsync();
    Task CreateOrUpdatePrintNodeApiKeyForTenantAsync(Guid tenantId);
    Task<string> GetPrintNodeApiKeyForTenantAsync(Guid? tenantId);
    Task<CreatePrintJobResultDto> CreatePrintJobAsync(CreatePrintJobDto createPrintJobDto);
}
