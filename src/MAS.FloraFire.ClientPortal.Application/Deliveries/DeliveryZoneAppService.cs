using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Logs;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.Stores;
using MAS.FloraFire.ClientPortal.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Content;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.Deliveries;

public class DeliveryZoneAppService
    : CrudAppService<
        DeliveryZone,
        DeliveryZoneDto,
        Guid,
        PagedAndSortedResultRequestDto,
        CreateUpdateDeliveryZoneDto
    >,
        IDeliveryZoneAppService
{
    #region Fields

    private readonly IRepository<DeliveryZoneCoordinate, Guid> _deliveryZoneCoordinateRepository;
    private readonly IAuditLogAppService _auditLogAppService;
    private readonly IRepository<DeliveryZone, Guid> _deliveryZoneRepository;
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;
    private readonly IStoreAppService _storeAppService;
    private readonly IRepository<DeliverySlotZoneMap, Guid> _deliverySlotZoneMapRepository;
    private readonly IRepository<DeliverySlot, Guid> _deliverySlotRepository;

    #endregion

    #region Ctor

    public DeliveryZoneAppService(
        IRepository<DeliveryZone, Guid> repository,
        IRepository<DeliveryZoneCoordinate, Guid> deliveryZoneCoordinateRepository,
        IAuditLogAppService auditLogAppService,
        IRepository<DeliveryZone, Guid> deliveryZoneRepository,
        IStringLocalizer<ClientPortalResource> stringLocalizer,
        IStoreAppService storeAppService,
        IRepository<DeliverySlotZoneMap, Guid> deliverySlotZoneMapRepository,
        IRepository<DeliverySlot, Guid> deliverySlotRepository
    )
        : base(repository)
    {
        GetPolicyName = ClientPortalPermissions.DeliveryZones.Default;
        GetListPolicyName = ClientPortalPermissions.DeliveryZones.Default;
        CreatePolicyName = ClientPortalPermissions.DeliveryZones.CreateAndEdit;
        UpdatePolicyName = ClientPortalPermissions.DeliveryZones.CreateAndEdit;
        DeletePolicyName = ClientPortalPermissions.DeliveryZones.Delete;
        _deliveryZoneCoordinateRepository = deliveryZoneCoordinateRepository;
        _auditLogAppService = auditLogAppService;
        _deliveryZoneRepository = deliveryZoneRepository;
        _stringLocalizer = stringLocalizer;
        _storeAppService = storeAppService;
        _deliverySlotZoneMapRepository = deliverySlotZoneMapRepository;
        _deliverySlotRepository = deliverySlotRepository;
    }

    #endregion

    #region Methods

    [CustomAuthorize(
        ClientPortalPermissions.DeliveryZones.Default,
        ClientPortalPermissions.Orders.CreateAndEdit
    )]
    public async Task<IList<DeliveryZoneDto>> GetDeliveryZoneListAsync()
    {
        var deliveryZoneQuery = await Repository.GetQueryableAsync();
        var coordinateQuery = await _deliveryZoneCoordinateRepository.GetQueryableAsync();

        var query =
            from zone in deliveryZoneQuery
            join coord in coordinateQuery on zone.Id equals coord.DeliveryZoneId into coordinates
            orderby zone.Name
            select new
            {
                Zone = zone,
                Coordinates = coordinates.OrderBy(c => c.DisplayOrder).ToList(),
            };

        var queryResult = await AsyncExecuter.ToListAsync(query);

        var deliveryZoneDtos = queryResult
            .Select(x =>
            {
                var deliveryZoneDto = ObjectMapper.Map<DeliveryZone, DeliveryZoneDto>(x.Zone);

                deliveryZoneDto.DeliveryZoneCoordinates =
                    x.Coordinates != null
                        ? ObjectMapper.Map<
                            List<DeliveryZoneCoordinate>,
                            List<DeliveryZoneCoordinateDto>
                        >(x.Coordinates)
                        : deliveryZoneDto.DeliveryZoneCoordinates;

                return deliveryZoneDto;
            })
            .ToList();

        return deliveryZoneDtos;
    }

    public override async Task<DeliveryZoneDto> CreateAsync(CreateUpdateDeliveryZoneDto input)
    {
        var deliveryZoneDto = await base.CreateAsync(input);

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Delivery,
            "Delivery Zone Created",
            "Delivery",
            deliveryZoneDto.Id
        );

        var deliveryZoneCoordinatesList = input
            .Coordinates.Select(dzc =>
            {
                var deliveryZoneCoordinate = ObjectMapper.Map<
                    DeliveryZoneCoordinateDto,
                    DeliveryZoneCoordinate
                >(dzc);
                deliveryZoneCoordinate.DeliveryZoneId = deliveryZoneDto.Id;
                return deliveryZoneCoordinate;
            })
            .ToList();

        await _deliveryZoneCoordinateRepository.InsertManyAsync(deliveryZoneCoordinatesList);

        deliveryZoneDto.DeliveryZoneCoordinates = ObjectMapper.Map<
            List<DeliveryZoneCoordinate>,
            List<DeliveryZoneCoordinateDto>
        >(deliveryZoneCoordinatesList);

        return deliveryZoneDto;
    }

    public override async Task<DeliveryZoneDto> UpdateAsync(
        Guid id,
        CreateUpdateDeliveryZoneDto input
    )
    {
        await CheckUpdatePolicyAsync();

        var existingCoordinates = await _deliveryZoneCoordinateRepository.GetQueryableAsync();
        var zoneCoordinates = existingCoordinates.Where(x => x.DeliveryZoneId == id).ToList();

        var inputCoordinates = new HashSet<(decimal Latitude, decimal Longitude, int DisplayOrder)>(
            input.Coordinates.Select(c => (c.Latitude, c.Longitude, c.DisplayOrder))
        );

        var coordinatesToKeep = zoneCoordinates
            .Where(x => inputCoordinates.Contains((x.Latitude, x.Longitude, x.DisplayOrder)))
            .ToList();

        var newCoordinates = input
            .Coordinates.Where(c =>
                !zoneCoordinates.Exists(x =>
                    x.Latitude == c.Latitude
                    && x.Longitude == c.Longitude
                    && x.DisplayOrder == c.DisplayOrder
                )
            )
            .Select(c => new DeliveryZoneCoordinate
            {
                DeliveryZoneId = id,
                Latitude = c.Latitude,
                Longitude = c.Longitude,
                DisplayOrder = c.DisplayOrder,
                TenantId = c.TenantId,
            })
            .ToList();

        var coordinatesToDelete = zoneCoordinates
            .Where(x => !coordinatesToKeep.Contains(x))
            .ToList();

        if (newCoordinates.Count != 0)
        {
            await _deliveryZoneCoordinateRepository.InsertManyAsync(newCoordinates);
        }

        if (coordinatesToDelete.Count != 0)
        {
            await _deliveryZoneCoordinateRepository.DeleteManyAsync(coordinatesToDelete);
        }

        var dto = await base.UpdateAsync(id, input);

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Delivery,
            "Delivery Zone Updated",
            "Delivery",
            dto.Id
        );

        return dto;
    }

    public override async Task DeleteAsync(Guid id)
    {
        await CheckDeletePolicyAsync();

        var coordinates = await _deliveryZoneCoordinateRepository.GetQueryableAsync();
        var zoneCoordinates = coordinates.Where(x => x.DeliveryZoneId == id).ToList();

        if (zoneCoordinates.Count != 0)
        {
            await _deliveryZoneCoordinateRepository.DeleteManyAsync(zoneCoordinates);
        }

        await base.DeleteAsync(id);

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Delivery,
            "Delivery Zone Deleted",
            "Delivery",
            id
        );

        var coordinatesQuery = await _deliveryZoneCoordinateRepository.GetQueryableAsync();
        var coordinatesToDelete = await coordinatesQuery
            .Where(c => c.DeliveryZoneId == id)
            .ToListAsync();

        await _deliveryZoneCoordinateRepository.DeleteManyAsync(coordinatesToDelete);
    }

    public override async Task<DeliveryZoneDto> GetAsync(Guid id)
    {
        var deliveryZone = await Repository.GetAsync(id);

        return ObjectMapper.Map<DeliveryZone, DeliveryZoneDto>(deliveryZone);
    }

    public async Task<List<DeliveryZoneDto>> GetByZoneNamesAsync(List<string?> deliveryZoneNames)
    {
        if (deliveryZoneNames.Count == 0)
            return [];

        var deliveryZones = await _deliveryZoneRepository.GetListAsync(c =>
            deliveryZoneNames.Contains(c.Name)
        );
        var deliveryZonesDtos = ObjectMapper.Map<List<DeliveryZone>, List<DeliveryZoneDto>>(
            deliveryZones
        );

        return deliveryZonesDtos;
    }

    public async Task<List<DeliveryZoneDto>> GetByIdsAsync(Guid[] ids)
    {
        if (ids.Length == 0)
            return [];

        var zones = await Repository.GetListAsync(c => ids.Contains(c.Id));
        var zoneDtos = ObjectMapper.Map<List<DeliveryZone>, List<DeliveryZoneDto>>(zones);
        return zoneDtos;
    }

    [Authorize(ClientPortalPermissions.DeliveryZones.CreateAndEdit)]
    public async Task<ImportDeliveryZoneResponseDto> ImportDeliveryZoneAsync(
        IRemoteStreamContent file
    )
    {
        var (importResult, validDeliveryZones) = GetDeliveryZoneImportResult(file);
        if (validDeliveryZones.Count == 0)
            return importResult;

        var newDeliveryZones = await GetNewDeliveryZonesAsync(validDeliveryZones);
        var duplicateDeliveryZones = GetDuplicateDeliveryZones(
            validDeliveryZones,
            newDeliveryZones
        );

        await AssignStoreIdsAsync(newDeliveryZones);
        var deliveryZones = ObjectMapper.Map<List<ImportDeliveryZoneDto>, List<DeliveryZone>>(
            newDeliveryZones
        );
        await Repository.InsertManyAsync(deliveryZones, autoSave: true);
        await InsertDeliveryZoneCoordinatesAsync(deliveryZones, validDeliveryZones);

        if (duplicateDeliveryZones.Count > 0)
        {
            duplicateDeliveryZones.ForEach(deliveryZone =>
                deliveryZone.ErrorMessage = _stringLocalizer[
                    "Import:DeliveryZone:DuplicateDeliveryZone"
                ]
            );
            importResult.FailedDeliveryZones.AddRange(duplicateDeliveryZones);
        }

        importResult.ProcessedCount = newDeliveryZones.Count;
        return importResult;
    }

    private async Task<List<ImportDeliveryZoneDto>> GetNewDeliveryZonesAsync(
        List<ImportDeliveryZoneDto> validDeliveryZones
    )
    {
        var validDeliveryZoneNames = validDeliveryZones.Select(c => c.Name).ToHashSet();
        var existingDeliveryZones = await Repository.GetListAsync(c =>
            validDeliveryZoneNames.Contains(c.Name)
        );
        var existingDeliveryZoneNames = existingDeliveryZones.Select(c => c.Name).ToHashSet();

        return validDeliveryZones.Where(c => !existingDeliveryZoneNames.Contains(c.Name)).ToList();
    }

    private List<ImportDeliveryZoneDto> GetDuplicateDeliveryZones(
        List<ImportDeliveryZoneDto> validDeliveryZones,
        List<ImportDeliveryZoneDto> newDeliveryZones
    )
    {
        var newDeliveryZoneNames = newDeliveryZones.Select(d => d.Name).ToHashSet();
        return validDeliveryZones.Where(c => !newDeliveryZoneNames.Contains(c.Name)).ToList();
    }

    private async Task AssignStoreIdsAsync(List<ImportDeliveryZoneDto> newDeliveryZones)
    {
        var storeCodes = newDeliveryZones.Select(c => c.StoreCode).ToList();
        var stores = (await _storeAppService.GetByCodesAsync(storeCodes)).ToImmutableDictionary(
            keySelector: e => e.StoreCode,
            elementSelector: e => e.Id
        );

        newDeliveryZones.ForEach(deliveryZone =>
        {
            if (
                !string.IsNullOrEmpty(deliveryZone.StoreCode)
                && stores.TryGetValue(deliveryZone.StoreCode, out var storeId)
            )
            {
                deliveryZone.StoreId = storeId;
            }
        });
    }

    private async Task InsertDeliveryZoneCoordinatesAsync(
        List<DeliveryZone> deliveryZones,
        List<ImportDeliveryZoneDto> validDeliveryZones
    )
    {
        var validDeliveryZoneMap = validDeliveryZones.ToDictionary(c => (c.Name, c.ZoneType));

        var coordinates = deliveryZones
            .Where(deliveryZone =>
                validDeliveryZoneMap.ContainsKey((deliveryZone.Name, deliveryZone.ZoneType))
            )
            .SelectMany(deliveryZone =>
                validDeliveryZoneMap[(deliveryZone.Name, deliveryZone.ZoneType)]
                    .Coordinates.Select(coordinate =>
                    {
                        var deliveryZoneCoordinate = ObjectMapper.Map<
                            DeliveryZoneCoordinateDto,
                            DeliveryZoneCoordinate
                        >(coordinate);

                        deliveryZoneCoordinate.DeliveryZoneId = deliveryZone.Id;
                        return deliveryZoneCoordinate;
                    })
            )
            .ToList();

        if (coordinates.Count > 0)
        {
            await _deliveryZoneCoordinateRepository.InsertManyAsync(coordinates);
        }
    }

    private (
        ImportDeliveryZoneResponseDto,
        List<ImportDeliveryZoneDto>
    ) GetDeliveryZoneImportResult(IRemoteStreamContent file)
    {
        var validFileExtensions = new HashSet<string> { ".xlsx", ".xls" };
        var importResponse = new ImportDeliveryZoneResponseDto();
        var validDeliveryZones = new List<ImportDeliveryZoneDto>();

        var fileExtension = Path.GetExtension(file?.FileName ?? string.Empty).ToLower();
        if (!validFileExtensions.Contains(fileExtension))
        {
            importResponse.ErrorMessage = _stringLocalizer["ImportFileFormatError"];
            return (importResponse, []);
        }

        try
        {
            using var fileStream = file!.GetStream();
            using var workbook = new XSSFWorkbook(fileStream);
            var sheet = workbook.GetSheetAt(0);

            if (!IsValidColumnCount(sheet))
            {
                importResponse.ErrorMessage = _stringLocalizer["Import:InvalidFileColumnSize"];
                return (importResponse, []);
            }

            var deliveryZoneMap = new Dictionary<string, ImportDeliveryZoneDto>();
            ProcessSheetRows(sheet, validDeliveryZones, importResponse, deliveryZoneMap);
        }
        catch (Exception e)
        {
            importResponse.ErrorMessage = $"{_stringLocalizer["Import:InvalidFile"]} {e.Message}";
            return (importResponse, []);
        }

        return (importResponse, validDeliveryZones);
    }

    private bool IsValidColumnCount(ISheet sheet)
    {
        var header = sheet.GetRow(0);
        return header?.LastCellNum == 18;
    }

    private void ProcessSheetRows(
        ISheet sheet,
        List<ImportDeliveryZoneDto> validDeliveryZones,
        ImportDeliveryZoneResponseDto importResponse,
        Dictionary<string, ImportDeliveryZoneDto> deliveryZoneMap
    )
    {
        string zoneName = string.Empty;
        for (int i = 1; i <= sheet.LastRowNum; i++)
        {
            var row = sheet.GetRow(i);
            if (row is null)
                continue;

            if (row.IsEmptyRow())
                continue;

            var data = ParseRow(row, i);
            zoneName = i > 1 && !string.IsNullOrEmpty(data!.Name) ? string.Empty : zoneName;

            var invalidDeliveryZone = GetInvalidDeliveryZone(data!, validDeliveryZones, zoneName);
            if (invalidDeliveryZone != null)
            {
                importResponse.FailedDeliveryZones.Add(invalidDeliveryZone);
                zoneName = string.Empty;
                continue;
            }

            AddOrUpdateDeliveryZone(data!, validDeliveryZones, deliveryZoneMap, zoneName);
            zoneName = !string.IsNullOrEmpty(data!.Name) ? data.Name : zoneName;
        }
    }

    private ImportDeliveryZoneDto ParseRow(IRow row, int rowIndex)
    {
        var data = new ImportDeliveryZoneDto
        {
            RowNo = rowIndex + 1,
            ZoneAreaSelector = ZoneAreaSelector.Coordinates,
        };

        foreach (ICell cell in row.Cells)
        {
            if (cell is null)
                continue;

            switch (cell.ColumnIndex)
            {
                case 0:
                    data.Name = cell.GetStringCellValue();
                    break;
                case 1:
                    data.Description = cell.GetStringCellValue();
                    break;
                case 2:
                    data.ZoneTypeName = cell.GetStringCellValue();
                    break;
                case 3:
                    data.Latitude = cell.GetNumericCellValue<decimal>();
                    break;
                case 4:
                    data.Longitude = cell.GetNumericCellValue<decimal>();
                    break;
                case 5:
                    data.IsAutoTransfer = cell.GetBooleanCellValue();
                    break;
                case 6:
                    data.StoreCode = cell.GetStringCellValue();
                    break;
                case 7:
                    data.DeliveryFee = cell.GetNumericCellValue<decimal>() ?? 0;
                    break;
                case 8:
                    data.Within2HrDeliveryFee = cell.GetNumericCellValue<decimal>() ?? 0;
                    break;
                case 9:
                    data.Within3HrDeliveryFee = cell.GetNumericCellValue<decimal>() ?? 0;
                    break;
                case 10:
                    data.Within4HrDeliveryFee = cell.GetNumericCellValue<decimal>() ?? 0;
                    break;
                case 11:
                    data.ExpressDeliveryFee = cell.GetNumericCellValue<decimal>() ?? 0;
                    break;
                case 12:
                    data.WeddingDayDeliveryFee = cell.GetNumericCellValue<decimal>() ?? 0;
                    break;
                case 13:
                    data.FutureWithin2HrDeliveryFee = cell.GetNumericCellValue<decimal>() ?? 0;
                    break;
                case 14:
                    data.FutureWithin3HrDeliveryFee = cell.GetNumericCellValue<decimal>() ?? 0;
                    break;
                case 15:
                    data.FutureWithin4HrDeliveryFee = cell.GetNumericCellValue<decimal>() ?? 0;
                    break;
                case 16:
                    data.SalesTax = cell.GetNumericCellValue<decimal>() ?? 0;
                    break;
                case 17:
                    data.SundayDeliveryFee = cell.GetNumericCellValue<decimal>() ?? 0;
                    break;
            }
        }

        data.ZoneType = Enum.TryParse(data.ZoneTypeName, out ZoneType zoneType)
            ? zoneType
            : default;
        return data;
    }

    private void AddOrUpdateDeliveryZone(
        ImportDeliveryZoneDto data,
        List<ImportDeliveryZoneDto> validDeliveryZones,
        Dictionary<string, ImportDeliveryZoneDto> deliveryZoneMap,
        string zoneName
    )
    {
        var coordinate = new DeliveryZoneCoordinateDto
        {
            Latitude = data.Latitude ?? 0,
            Longitude = data.Longitude ?? 0,
            DisplayOrder = 1,
        };

        if (!string.IsNullOrEmpty(data.Name))
        {
            validDeliveryZones.Add(data);
            deliveryZoneMap[data.Name] = data;
            data.Coordinates.Add(coordinate);
        }
        else if (deliveryZoneMap.TryGetValue(zoneName, out var existingZone))
        {
            coordinate.DisplayOrder = existingZone.Coordinates.Count + 1;
            existingZone.Coordinates.Add(coordinate);
        }
    }

    private ImportDeliveryZoneDto? GetInvalidDeliveryZone(
        ImportDeliveryZoneDto data,
        List<ImportDeliveryZoneDto> deliveryZones,
        string previousZoneName
    )
    {
        int rowNo = data.RowNo;
        bool isValid = true;
        var errorMessage = string.Empty;
        ImportDeliveryZoneDto invalidDeliveryZone = new();

        if (string.IsNullOrEmpty(previousZoneName) && string.IsNullOrEmpty(data.Name))
        {
            isValid = false;
            errorMessage += $"{_stringLocalizer["Import:DeliveryZone:ZoneNameRequired"]}, ";
        }

        if (deliveryZones.Any(c => c.Name == data.Name && c.RowNo != rowNo))
        {
            isValid = false;
            errorMessage += $"{_stringLocalizer["Import:DeliveryZone:DuplicateDeliveryZone"]}, ";
        }

        if (string.IsNullOrEmpty(previousZoneName) && string.IsNullOrEmpty(data.ZoneTypeName))
        {
            isValid = false;
            errorMessage += $"{_stringLocalizer["Import:DeliveryZone:ZoneTypeRequired"]}, ";
        }

        if (data.Latitude is null)
        {
            isValid = false;
            errorMessage += $"{_stringLocalizer["Import:DeliveryZone:LatitudeRequired"]}, ";
        }

        if (data.Longitude is null)
        {
            isValid = false;
            errorMessage += $"{_stringLocalizer["Import:DeliveryZone:LongitudeRequired"]}, ";
        }

        if (!isValid)
        {
            invalidDeliveryZone.RowNo = rowNo;
            invalidDeliveryZone.ErrorMessage = $"{errorMessage.Trim().TrimEnd(',')}.";
            return invalidDeliveryZone;
        }

        return null;
    }

    public async Task<List<DeliveryZoneDto>> GetDeliveryZonesNotAssignedToSlotsAsync(
        Guid deliveryModeId
    )
    {
        var deliveryZoneQuery = await _deliveryZoneRepository.GetQueryableAsync();
        var deliverySlotZoneMapQuery = await _deliverySlotZoneMapRepository.GetQueryableAsync();
        var deliverySlotQuery = await _deliverySlotRepository.GetQueryableAsync();

        var query =
            from deliveryZone in deliveryZoneQuery
            where
                !(
                    from deliverySlot in deliverySlotQuery
                    join deliverySlotZoneMap in deliverySlotZoneMapQuery
                        on deliverySlot.Id equals deliverySlotZoneMap.SlotId
                    where deliverySlot.DeliveryModeId == deliveryModeId
                    select deliverySlotZoneMap.ZoneId
                ).Contains(deliveryZone.Id)
            select deliveryZone;

        var availableDeliveryZones = await query.ToListAsync();

        var zoneDtos = ObjectMapper.Map<List<DeliveryZone>, List<DeliveryZoneDto>>(
            availableDeliveryZones
        );
        return zoneDtos;
    }

    public async Task<List<DeliveryZoneDto>> GetDeliveryZonesBySlotIdAsync(Guid slotId)
    {
        var deliveryZoneQuery = await _deliveryZoneRepository.GetQueryableAsync();
        var deliverySlotZoneMapQuery = await _deliverySlotZoneMapRepository.GetQueryableAsync();

        var query =
            from deliverySlotZoneMap in deliverySlotZoneMapQuery
            join deliveryZone in deliveryZoneQuery
                on deliverySlotZoneMap.ZoneId equals deliveryZone.Id
            where deliverySlotZoneMap.SlotId == slotId
            select ObjectMapper.Map<DeliveryZone, DeliveryZoneDto>(deliveryZone);

        var deliveryZoneDtos = await query.ToListAsync();

        return deliveryZoneDtos;
    }

    #endregion
}
