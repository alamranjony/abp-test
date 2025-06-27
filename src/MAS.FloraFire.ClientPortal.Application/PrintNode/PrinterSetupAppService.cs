using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.Services;
using MAS.FloraFire.ClientPortal.Settings;
using MAS.FloraFire.ClientPortal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.SettingManagement;
using Volo.Abp.Settings;
using Volo.Abp.Uow;

namespace MAS.FloraFire.ClientPortal.PrintNode;

[Authorize(ClientPortalPermissions.Printing.Default)]
public class PrinterSetupAppService : ClientPortalAppService, IPrinterSetupAppService
{
    private readonly IRepository<PrinterSetup> _printerSetupRepository;
    private readonly IStoreContextService _storeContextService;
    private readonly IRepository<Computer> _computerRepository;
    private readonly IRepository<Printer> _printerRepository;
    private readonly HttpClient _httpClient;
    private readonly IUnitOfWorkManager _uowManager;
    private readonly IPrintNodeAppService _printNodeAppService;
    private readonly ISettingRepository _settingRepository;
    private readonly ISettingManager _settingManager;

    public PrinterSetupAppService(
        IRepository<PrinterSetup> printerSetupRepository,
        IStoreContextService storeContextService,
        IRepository<Computer> computerRepository,
        IRepository<Printer> printerRepository,
        HttpClient httpClient,
        IUnitOfWorkManager uowManager,
        IPrintNodeAppService printNodeAppService,
        ISettingRepository settingRepository,
        ISettingManager settingManager
    )
    {
        _printerSetupRepository = printerSetupRepository;
        _storeContextService = storeContextService;
        _computerRepository = computerRepository;
        _printerRepository = printerRepository;
        _httpClient = httpClient;
        _uowManager = uowManager;
        _printNodeAppService = printNodeAppService;
        _settingRepository = settingRepository;
        _settingManager = settingManager;
    }

    public async Task<List<PrinterSetupDto>> GetPrinterSetupsForCurrentStoreAsync()
    {
        var currentStore = await _storeContextService.GetCurrentStoreOrThrowAsync();

        var items = await (await _printerSetupRepository.GetQueryableAsync())
            .AsNoTracking()
            .Where(e =>
                e.StoreId == currentStore.Id && e.PrinterOverrideType == PrinterOverrideType.None
            )
            .ToListAsync();

        return ObjectMapper.Map<List<PrinterSetup>, List<PrinterSetupDto>>(items);
    }

    public async Task<List<PrinterSetupDto>> SavePrinterSetupForCurrentStoreAsync(
        List<PrinterSetupDto> input
    )
    {
        var currentStore = await _storeContextService.GetCurrentStoreOrThrowAsync();

        input.ForEach(e =>
        {
            e.StoreId = currentStore.Id;
        });

        var insertDtos = input.Where(e => e.Id == Guid.Empty).ToList();
        var updateDtos = input.Where(e => e.Id != Guid.Empty).ToList();

        var insertEntities = ObjectMapper.Map<List<PrinterSetupDto>, List<PrinterSetup>>(
            insertDtos
        );
        var updateEntities = await _printerSetupRepository.GetListAsync(e =>
            updateDtos.Select(dto => dto.Id).Contains(e.Id)
        );

        foreach (var updateDto in updateDtos)
        {
            var entity = updateEntities.FirstOrDefault(e => e.Id == updateDto.Id);
            if (entity is not null)
            {
                ObjectMapper.Map(updateDto, entity);
            }
        }

        if (insertEntities.Any())
        {
            await _printerSetupRepository.InsertManyAsync(insertEntities);
        }

        if (updateEntities.Any())
        {
            await _printerSetupRepository.UpdateManyAsync(updateEntities);
        }

        await UnitOfWorkManager.Current!.SaveChangesAsync();

        return ObjectMapper.Map<List<PrinterSetup>, List<PrinterSetupDto>>(
            insertEntities.Concat(updateEntities).ToList()
        );
    }

    public async Task SyncComputersAndPrintersAsync()
    {
        using var uow = _uowManager.Begin();

        try
        {
            var apiKey = await _printNodeAppService.GetPrintNodeApiKeyForTenantAsync(
                CurrentTenant.Id
            );
            SetupAuthorizationHeader(apiKey);

            var (computerDtos, printerDtos) = await FetchPrintNodeDataAsync();

            await SyncComputersAsync(computerDtos);
            await SyncPrintersAsync(printerDtos);

            await uow.CompleteAsync();
        }
        catch (Exception e)
        {
            await uow.RollbackAsync();
            throw new UserFriendlyException(L["SomethingWentWrong"]);
        }
    }

    public async Task<PrintingSettingDto> GetPrintingSettingsAsync()
    {
        var names = typeof(PrintingSettings)
            .GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy)
            .Where(e =>
                e is { IsLiteral: true, IsInitOnly: false } && e.FieldType == typeof(string)
            )
            .Select(e => e.GetRawConstantValue()?.ToString())
            .ToArray();

        var settings = await _settingRepository.GetListAsync(
            names: names,
            providerName: SettingProviderConst.Tenant,
            providerKey: CurrentTenant.Id?.ToString()
        );

        var settingsDict = settings.ToDictionary(e => e.Name, e => e.Value);
        var printingSettings = new PrintingSettingDto
        {
            IsAutoPrintForReviewOrder =
                settingsDict.TryGetValue(
                    PrintingSettings.IsAutoPrintForReviewOrder,
                    out var autoPrintValue
                ) && autoPrintValue.To<bool>(),
            IsPrintCardMessageWithOrderCopy =
                settingsDict.TryGetValue(
                    PrintingSettings.IsPrintCardMessageWithOrderCopy,
                    out var printCardMessageValue
                ) && printCardMessageValue.To<bool>(),
        };

        return printingSettings;
    }

    public async Task<PrintingSettingDto> SavePrintingSettingsAsync(PrintingSettingDto input)
    {
        var settingsToUpdate = new List<SettingValue>
        {
            new(
                PrintingSettings.IsAutoPrintForReviewOrder,
                input.IsAutoPrintForReviewOrder.ToString().ToLowerInvariant()
            ),
            new(
                PrintingSettings.IsPrintCardMessageWithOrderCopy,
                input.IsPrintCardMessageWithOrderCopy.ToString().ToLowerInvariant()
            ),
        };

        foreach (var setting in settingsToUpdate)
        {
            await _settingManager.SetForCurrentTenantAsync(
                name: setting.Name,
                value: setting.Value
            );
        }

        return input;
    }

    public async Task<PagedResultDto<PrinterSetupDto>> GetOverridePrinterSetupsForCurrentStoreAsync(
        FilterPagedAndSortedResultRequestDto input
    )
    {
        var currentStore = await _storeContextService.GetCurrentStoreOrThrowAsync();

        var query = await _printerSetupRepository.GetQueryableAsync();

        query = query
            .AsNoTracking()
            .Include(e => e.Value)
            .Where(e =>
                e.StoreId == currentStore.Id && e.PrinterOverrideType != PrinterOverrideType.None
            )
            .OrderBy(BuildSortingExpression(input.Sorting));

        var totalCount = await query.CountAsync();
        var items = await query.Skip(input.SkipCount).Take(input.MaxResultCount).ToListAsync();

        var printerSetupDtos = ObjectMapper.Map<List<PrinterSetup>, List<PrinterSetupDto>>(items);

        return new PagedResultDto<PrinterSetupDto>(totalCount, printerSetupDtos);
    }

    public async Task<PrinterSetupDto> GetOverridePrinterSetupAsync(Guid id)
    {
        var printerSetup = await (await _printerSetupRepository.GetQueryableAsync())
            .AsNoTracking()
            .FirstOrDefaultAsync(e =>
                e.Id == id && e.PrinterOverrideType != PrinterOverrideType.None
            );

        if (printerSetup is null)
        {
            throw new UserFriendlyException(L["PrinterSetup:NotFound"]);
        }

        return ObjectMapper.Map<PrinterSetup, PrinterSetupDto>(printerSetup);
    }

    public async Task DeletePrinterSetupAsync(Guid id)
    {
        var printerSetup = await _printerSetupRepository.GetAsync(e => e.Id == id);

        if (printerSetup is null)
        {
            throw new UserFriendlyException(L["PrinterSetup:NotFound"]);
        }

        await _printerSetupRepository.DeleteAsync(printerSetup);
    }

    private async Task SyncComputersAsync(List<ComputerDto> computerDtos)
    {
        var existingComputers = await _computerRepository.GetListAsync();
        var existingComputerDict = existingComputers.ToDictionary(c => c.PrintNodeId);
        var incomingComputerIds = computerDtos.Select(c => c.PrintNodeId).ToHashSet();

        var computersToAdd = new List<Computer>();
        var computersToDelete = existingComputers
            .Where(c => !incomingComputerIds.Contains(c.PrintNodeId))
            .ToList();

        foreach (var computerDto in computerDtos)
        {
            if (existingComputerDict.TryGetValue(computerDto.PrintNodeId, out var existingComputer))
            {
                existingComputer.Name = computerDto.Name;
                existingComputer.Inet = computerDto.Inet;
                existingComputer.Inet6 = computerDto.Inet6;
                existingComputer.HostName = computerDto.HostName;
                existingComputer.Jre = computerDto.Jre;
                existingComputer.State = computerDto.State;
                existingComputer.Version = computerDto.Version;
            }
            else
            {
                computersToAdd.Add(ObjectMapper.Map<ComputerDto, Computer>(computerDto));
            }
        }

        if (computersToAdd.Any())
            await _computerRepository.InsertManyAsync(computersToAdd, autoSave: true);
        if (computersToDelete.Any())
            await _computerRepository.DeleteManyAsync(computersToDelete);
    }

    private async Task SyncPrintersAsync(List<PrinterDto> printerDtos)
    {
        var existingPrinters = await _printerRepository.GetListAsync(includeDetails: true);
        var existingPrinterDict = existingPrinters.ToDictionary(p => p.PrintNodeId);
        var incomingPrinterIds = printerDtos.Select(p => p.PrintNodeId).ToHashSet();

        var printersToAdd = new List<Printer>();
        var printersToDelete = existingPrinters
            .Where(p => !incomingPrinterIds.Contains(p.PrintNodeId))
            .ToList();

        var allComputers = await _computerRepository.GetListAsync(e =>
            printerDtos.Select(f => f.Computer.PrintNodeId).Contains(e.PrintNodeId)
        );

        foreach (var printerDto in printerDtos)
        {
            if (existingPrinterDict.TryGetValue(printerDto.PrintNodeId, out var existingPrinter))
            {
                existingPrinter.Name = printerDto.Name;
                existingPrinter.Description = printerDto.Description;
                existingPrinter.Default = printerDto.Default;
                existingPrinter.State = printerDto.State;
                existingPrinter.Capabilities = ObjectMapper.Map<CapabilitiesDto?, Capabilities?>(
                    printerDto.Capabilities
                );
            }
            else
            {
                var newPrinter = ObjectMapper.Map<PrinterDto, Printer>(printerDto);
                var computer = allComputers.FirstOrDefault(c =>
                    c.PrintNodeId == printerDto.Computer.PrintNodeId
                );

                newPrinter.ComputerId = computer!.Id;
                newPrinter.Computer = computer;

                printersToAdd.Add(newPrinter);
            }
        }

        if (printersToAdd.Any())
            await _printerRepository.InsertManyAsync(printersToAdd);
        if (printersToDelete.Any())
            await _printerRepository.DeleteManyAsync(printersToDelete);
    }

    private async Task<(
        List<ComputerDto> computers,
        List<PrinterDto> printers
    )> FetchPrintNodeDataAsync()
    {
        var computerTask = _httpClient.GetAsync(PrintNodeDefaults.ComputersUrl);
        var printerTask = _httpClient.GetAsync(PrintNodeDefaults.PrintersUrl);

        await Task.WhenAll(computerTask, printerTask);

        var computerResponse = await computerTask;
        var printerResponse = await printerTask;

        computerResponse.EnsureSuccessStatusCode();
        printerResponse.EnsureSuccessStatusCode();

        var computerContentTask = computerResponse.Content.ReadAsStringAsync();
        var printerContentTask = printerResponse.Content.ReadAsStringAsync();

        await Task.WhenAll(computerContentTask, printerContentTask);

        var computerDtos = JsonConvert.DeserializeObject<List<ComputerDto>>(
            await computerContentTask
        );
        var printerDtos = JsonConvert.DeserializeObject<List<PrinterDto>>(await printerContentTask);

        if (computerDtos is null || printerDtos is null)
        {
            throw new UserFriendlyException(L["PrintNodeSetup:SerializationFailure"]);
        }

        return (computerDtos, printerDtos);
    }

    private void SetupAuthorizationHeader(string apiKey)
    {
        var authValue = Convert.ToBase64String(Encoding.UTF8.GetBytes(apiKey));
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            PrintNodeDefaults.AuthHeaderScheme,
            authValue
        );
    }

    private static string BuildSortingExpression(string? sorting)
    {
        if (string.IsNullOrEmpty(sorting))
        {
            return nameof(PrinterSetup.CreationTime) + " desc";
        }

        var parts = sorting.Split(' ');

        var propertyName = parts[0] switch
        {
            "overrideType" => nameof(PrinterSetup.PrinterOverrideType),
            "overrideValue" => "value.name",
            _ => parts[0],
        };

        var direction =
            parts.Length > 1 && parts[1].Equals("desc", StringComparison.OrdinalIgnoreCase)
                ? "desc"
                : "asc";

        return $"{propertyName} {direction}";
    }
}
