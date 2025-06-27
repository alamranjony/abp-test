using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Logs;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.Shared;
using MAS.FloraFire.ClientPortal.Values;
using MAS.FloraFire.ClientPortal.ValueTypeSettings;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.ObjectMapping;

namespace MAS.FloraFire.ClientPortal.Vehicles;

public class VehicleAppService
    : CrudAppService<
        Vehicle,
        VehicleDto,
        Guid,
        FilterPagedAndSortedResultRequestDto,
        CreateUpdateVehicleDto
    >,
        IVehicleAppService
{
    private readonly IRepository<Value> _valueRepository;
    private readonly IValueTypeSettingAppService _valueTypeSettingAppService;
    private readonly IAuditLogAppService _auditLogAppService;
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;

    public VehicleAppService(
        IRepository<Vehicle, Guid> repository,
        IRepository<Value> valueRepository,
        IValueTypeSettingAppService valueTypeSettingAppService,
        IAuditLogAppService auditLogAppService,
        IStringLocalizer<ClientPortalResource> stringLocalizer
    )
        : base(repository)
    {
        GetListPolicyName = ClientPortalPermissions.Vehicles.Default;
        CreatePolicyName = ClientPortalPermissions.Vehicles.CreateAndEdit;
        UpdatePolicyName = ClientPortalPermissions.Vehicles.CreateAndEdit;
        DeletePolicyName = ClientPortalPermissions.Vehicles.Delete;
        _valueRepository = valueRepository;
        _valueTypeSettingAppService = valueTypeSettingAppService;
        _auditLogAppService = auditLogAppService;
        _stringLocalizer = stringLocalizer;
    }

    public async Task<VehicleDto> GetVehicleByLicenseNoAsync(string linceseNo)
    {
        var vehicle = await Repository.FindAsync(x => x.LicensePlate == linceseNo);
        return ObjectMapper.Map<Vehicle, VehicleDto>(vehicle!);
    }

    public async Task<bool> IsVehicleNoUniqueAsync(CheckVehicleNoDto checkVehicleNoDto)
    {
        var query = await Repository.GetQueryableAsync();
        if (checkVehicleNoDto.VehicleId is not null)
            query = query.Where(x => x.Id != checkVehicleNoDto.VehicleId);

        var vehicleExist = await query.AnyAsync(x => x.VehicleNo == checkVehicleNoDto.VehicleNo);
        return !vehicleExist;
    }

    [CustomAuthorize(
        ClientPortalPermissions.Vehicles.Default,
        ClientPortalPermissions.Vehicles.Export
    )]
    public override async Task<PagedResultDto<VehicleDto>> GetListAsync(
        FilterPagedAndSortedResultRequestDto input
    )
    {
        var vehicleQuery = await Repository.GetQueryableAsync();
        var valueQuery = await _valueRepository.GetQueryableAsync();
        var query =
            from vehicle in vehicleQuery
            join s in valueQuery on vehicle.StatusValueId equals s.Id into statusGroup
            from status in statusGroup.DefaultIfEmpty()
            select new { vehicle, status };

        if (!string.IsNullOrEmpty(input.Filter))
        {
            input.Filter = input.Filter.Trim().ToLower();
            query = query.Where(x =>
                x.vehicle.LicensePlate.Trim().ToLower().Contains(input.Filter)
                || x.vehicle.Name.Trim().ToLower().Contains(input.Filter)
                || x.vehicle.VIN.Trim().ToLower().Contains(input.Filter)
                || x.vehicle.Model.Trim().ToLower().Contains(input.Filter)
            );
        }

        var totalCount = await query.CountAsync();

        query = query
            .OrderBy(NormalizeSorting(input.Sorting))
            .Skip(input.SkipCount)
            .Take(input.MaxResultCount);

        var queryResult = await AsyncExecuter.ToListAsync(query);

        var vehicleDtos = queryResult
            .Select(x =>
            {
                var vehicleDto = ObjectMapper.Map<Vehicle, VehicleDto>(x.vehicle);
                vehicleDto.Status = x.status?.Name ?? string.Empty;
                return vehicleDto;
            })
            .ToList();

        return new PagedResultDto<VehicleDto>(totalCount, vehicleDtos);
    }

    public async Task<IList<VehicleDto>> GetVehicleListAsync()
    {
        var vehicles = await Repository.GetListAsync();
        return ObjectMapper.Map<List<Vehicle>, List<VehicleDto>>(vehicles);
    }

    private static string NormalizeSorting(string? sorting)
    {
        if (string.IsNullOrWhiteSpace(sorting))
        {
            return $"vehicle.{nameof(Vehicle.LicensePlate)}";
        }

        return sorting.ToLower() switch
        {
            var s when s.Contains("status") => sorting.Replace(
                "status",
                "status.Name",
                StringComparison.OrdinalIgnoreCase
            ),
            _ => $"vehicle.{sorting}",
        };
    }

    public async Task<VehicleValueTypeListDto> GetVehicleValueTypeListAsync()
    {
        var vehicleValueSettings =
            await _valueTypeSettingAppService.GetVehicleValueTypeSettingAsync();
        var valueQuery = await (await _valueRepository.GetQueryableAsync())
            .Where(v => v.ValueTypeId == vehicleValueSettings.Status)
            .ToListAsync();
        var statusList = valueQuery.Select(x => ObjectMapper.Map<Value, ValueDto>(x)).ToList();

        return new VehicleValueTypeListDto
        {
            StatusList = statusList,
            PreselectedStatusId = statusList.FirstOrDefault(s => s.IsPreSelect)?.Id,
        };
    }

    public override async Task<VehicleDto> CreateAsync(CreateUpdateVehicleDto input)
    {
        await CheckCreatePolicyAsync();

        var vehicle = await Repository.FindAsync(c => c.VehicleNo == input.VehicleNo);
        if (vehicle != null)
            throw new UserFriendlyException(_stringLocalizer["Vehicle.AlreadyExist"]);

        var vehicleDto = await base.CreateAsync(input);

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Vehicle,
            "Vehicle Created",
            "Vehicle",
            vehicleDto.Id
        );

        return vehicleDto;
    }

    public override async Task<VehicleDto> UpdateAsync(Guid id, CreateUpdateVehicleDto input)
    {
        await CheckUpdatePolicyAsync();

        var existingVehicle = await Repository.FindAsync(c =>
            c.VehicleNo == input.VehicleNo && c.Id != id
        );
        if (existingVehicle != null)
            throw new UserFriendlyException(_stringLocalizer["Vehicle.AlreadyExist"]);

        var vehicleDto = await base.UpdateAsync(id, input);

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Vehicle,
            "Vehicle Updated",
            "Vehicle",
            vehicleDto.Id
        );

        return vehicleDto;
    }

    public override async Task DeleteAsync(Guid id)
    {
        await CheckDeletePolicyAsync();

        var vehicle = await Repository.FirstOrDefaultAsync(e => e.Id == id);

        if (vehicle is null)
        {
            throw new UserFriendlyException(_stringLocalizer["Vehicle:VehicleNotFoundException"]);
        }

        await base.DeleteAsync(id);

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Vehicle,
            "Vehicle Deleted",
            "Vehicle",
            vehicle.Id
        );
    }
}
