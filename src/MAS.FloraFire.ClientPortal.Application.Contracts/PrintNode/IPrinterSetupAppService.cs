using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Shared;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.PrintNode;

public interface IPrinterSetupAppService : IApplicationService
{
    Task<List<PrinterSetupDto>> GetPrinterSetupsForCurrentStoreAsync();
    Task<List<PrinterSetupDto>> SavePrinterSetupForCurrentStoreAsync(List<PrinterSetupDto> input);
    Task SyncComputersAndPrintersAsync();
    Task<PrintingSettingDto> GetPrintingSettingsAsync();
    Task<PrintingSettingDto> SavePrintingSettingsAsync(PrintingSettingDto input);
    Task<PagedResultDto<PrinterSetupDto>> GetOverridePrinterSetupsForCurrentStoreAsync(
        FilterPagedAndSortedResultRequestDto input
    );
    Task<PrinterSetupDto> GetOverridePrinterSetupAsync(Guid id);
    Task DeletePrinterSetupAsync(Guid id);
}
