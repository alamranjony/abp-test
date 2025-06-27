using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.CorporateSettings;
using MAS.FloraFire.ClientPortal.Deliveries;
using MAS.FloraFire.ClientPortal.Employees;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Orders;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.Recipients;
using MAS.FloraFire.ClientPortal.Roles;
using MAS.FloraFire.ClientPortal.Services;
using MAS.FloraFire.ClientPortal.Stores;
using MAS.FloraFire.ClientPortal.Trips;
using MAS.FloraFire.ClientPortal.Vehicles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;
using Volo.Abp.Security.Encryption;

namespace MAS.FloraFire.ClientPortal.DeliveryManagement;

public class DeliveryControlAppService : ApplicationService, IDeliveryControlAppService
{
    #region Fields
    private readonly IRepository<SubOrder, Guid> _subOrderRepository;
    private readonly IRepository<Recipient, Guid> _recipientRepository;
    private readonly IRepository<DeliveryZone, Guid> _deliveryZoneRepository;
    private readonly IRepository<DeliverySlotCutOff, Guid> _deliverySlotCutOffRepository;
    private readonly IRepository<DeliverySlotSubOrderMap, Guid> _deliverySlotSubOrderMapRepository;
    private readonly IRepository<DeliverySlot, Guid> _deliverySlotRepository;
    private readonly IRepository<DeliveryDetail, Guid> _deliveryDetailRepository;
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;
    private readonly IRepository<Trip, Guid> _tripRepository;
    private readonly IRepository<Vehicle, Guid> _vehicleRepository;
    private readonly IRepository<IdentityRole, Guid> _roleRepository;
    private readonly IRepository<Employee, Guid> _employeeRepository;
    private readonly IStringEncryptionService _encryptionService;
    private readonly ISubOrderAppService _subOrderAppService;
    private readonly IDeliveryModeAppService _deliveryModeAppService;
    private readonly ITripAppService _tripAppService;
    private readonly IRepository<Store, Guid> _storeRepository;
    private readonly IStoreContextService _storeContextService;
    private readonly IIdentityUserRepository _userRepository;
    private readonly IVehicleAppService _vehicleAppService;
    private readonly ICorporateSettingAppService _corporateSettingAppService;

    #endregion


    public DeliveryControlAppService(
        IRepository<SubOrder, Guid> subOrderRepository,
        IRepository<DeliverySlotCutOff, Guid> deliverySlotCutOffRepository,
        IRepository<DeliverySlotSubOrderMap, Guid> deliverySlotSubOrderMapRepository,
        IRepository<DeliverySlot, Guid> deliverySlotRepository,
        IRepository<DeliveryDetail, Guid> deliveryDetailRepository,
        IStringLocalizer<ClientPortalResource> stringLocalizer,
        IRepository<Trip, Guid> tripRepository,
        IRepository<Employee, Guid> employeeRepository,
        IStringEncryptionService encryptionService,
        ISubOrderAppService subOrderAppService,
        IDeliveryModeAppService deliveryModeAppService,
        IRepository<Recipient, Guid> recipientRepository,
        IRepository<DeliveryZone, Guid> deliveryZoneRepository,
        IRepository<IdentityRole, Guid> roleRepository,
        ITripAppService tripAppService,
        IRepository<Store, Guid> storeRepository,
        IIdentityUserRepository userRepository,
        IVehicleAppService vehicleAppService,
        IRepository<Vehicle, Guid> vehicleRepository,
        ICorporateSettingAppService corporateSettingAppService,
        IStoreContextService storeContextService
    )
    {
        _subOrderRepository = subOrderRepository;
        _deliverySlotCutOffRepository = deliverySlotCutOffRepository;
        _deliverySlotSubOrderMapRepository = deliverySlotSubOrderMapRepository;
        _deliverySlotRepository = deliverySlotRepository;
        _deliveryDetailRepository = deliveryDetailRepository;
        _stringLocalizer = stringLocalizer;
        _tripRepository = tripRepository;
        _employeeRepository = employeeRepository;
        _encryptionService = encryptionService;
        _subOrderAppService = subOrderAppService;
        _deliveryModeAppService = deliveryModeAppService;
        _recipientRepository = recipientRepository;
        _deliveryZoneRepository = deliveryZoneRepository;
        _roleRepository = roleRepository;
        _tripAppService = tripAppService;
        _storeRepository = storeRepository;
        _userRepository = userRepository;
        _vehicleAppService = vehicleAppService;
        _vehicleRepository = vehicleRepository;
        _corporateSettingAppService = corporateSettingAppService;
        _storeContextService = storeContextService;
    }

    [Authorize(ClientPortalPermissions.DeliveryControl.Default)]
    public async Task<DeliveryControlDto> GetDeliverySlotListAsync(
        FilterPagedAndSortedDeliveryControlResultRequestDto input
    )
    {
        var deliveryDateTimeOffset = input.DeliveryDate;

        var deliveryModeDto =
            await _deliveryModeAppService.GetDeliveryModeWithSlotsByDeliveryDateAsync(
                deliveryDateTimeOffset.LocalDateTime
            );

        if (deliveryModeDto is null)
        {
            return new DeliveryControlDto
            {
                ModeName = string.Empty,
                AvailableDriver = default,
                OutDriver = default,
                InDriver = default,
                DeliveryControlSlotDetailsDto = [],
            };
        }

        var slots = deliveryModeDto.DeliverySlots;

        var subOrdersDto = await _subOrderAppService.GetSubOrdersByDeliveryDateAsync(
            deliveryDateTimeOffset.LocalDateTime,
            input.StoreIds
        );

        var subOrdersBySlot = subOrdersDto
            .GroupBy(o => o.DeliveryDetail?.DeliverySlotId ?? Guid.Empty)
            .ToDictionary(g => g.Key, g => g.ToList());

        var deliveryControlSlotDetails = new List<DeliveryControlSlotDetailsDto>();

        var slotIds = slots.Select(x => x.Id).ToList();
        var deliverySlotCutOffs = await GetDeliverySlotCutOffsBySlotIds(slotIds);
        var userCurrentTimeLocally = DateTimeOffset.UtcNow.ToOffset(deliveryDateTimeOffset.Offset);

        var hotOrderThresholdDurationInHour =
            await _corporateSettingAppService.GetHotOrderThresholdValueAsync();

        foreach (var slot in slots)
        {
            var slotOrders = subOrdersBySlot.ContainsKey(slot.Id)
                ? subOrdersBySlot[slot.Id]
                : new List<SubOrderDto>();

            string? nextCutOffTime = FindNextCutOffTimeOfASlot(
                slot.Id,
                deliverySlotCutOffs,
                deliveryDateTimeOffset.LocalDateTime
            );

            int hotOrderCount = slotOrders.Count(x =>
            {
                if (
                    x.DeliveryDetail == null
                    || !x.DeliveryDetail.IsTimeRequired
                    || x.DeliveryDetail.DeliveryTimeType == DeliveryTimeType.After
                )
                    return false;

                var deliveryTime = new DateTime(
                    DateOnly.FromDateTime(deliveryDateTimeOffset.LocalDateTime),
                    new TimeOnly(
                        x.DeliveryDetail.DeliveryTimeHour!.Value,
                        x.DeliveryDetail.DeliveryTimeMinute!.Value,
                        0
                    ),
                    DateTimeKind.Local
                );

                if (deliveryTime < userCurrentTimeLocally)
                    return false;

                bool isHortOrder =
                    (deliveryTime - userCurrentTimeLocally).TotalMinutes
                    <= hotOrderThresholdDurationInHour * 60;

                return isHortOrder;
            });

            deliveryControlSlotDetails.Add(
                new DeliveryControlSlotDetailsDto
                {
                    SlotId = slot.Id,
                    SlotName = slot.Name,
                    HotOrders = hotOrderCount,
                    NextCutOff = nextCutOffTime,
                    NotFilled = slotOrders.Count(o =>
                        o.DeliveryStatus == SubOrderDeliveryStatus.NotFilled
                    ),
                    PackageReady = slotOrders.Count(o =>
                        o.DeliveryStatus == SubOrderDeliveryStatus.PackageReady
                    ),
                    ToBeDelivered = slotOrders.Count(o =>
                        o.DeliveryStatus == SubOrderDeliveryStatus.ToBeDelivered
                    ),
                    Routed = slotOrders.Count(o =>
                        o.DeliveryStatus == SubOrderDeliveryStatus.Route
                    ),
                    OutOnDelivery = slotOrders.Count(o =>
                        o.DeliveryStatus == SubOrderDeliveryStatus.OutOnDelivery
                    ),
                    AlreadyDelivered = slotOrders.Count(o =>
                        o.DeliveryStatus == SubOrderDeliveryStatus.Delivered
                    ),
                }
            );
        }

        var deliveryControl = new DeliveryControlDto
        {
            DeliverModeId = deliveryModeDto.Id,
            ModeName = deliveryModeDto.Name,
            DeliveryControlSlotDetailsDto = deliveryControlSlotDetails,
        };

        return deliveryControl;
    }

    private async Task<Dictionary<Guid, List<DeliverySlotCutOff>>> GetDeliverySlotCutOffsBySlotIds(
        List<Guid> slotIds
    )
    {
        var deliverySlotCutOffQuery = await _deliverySlotCutOffRepository.GetQueryableAsync();
        var deliverySlotCutOffs = await deliverySlotCutOffQuery
            .Where(x => slotIds.Contains(x.DeliverySlotId))
            .GroupBy(x => x.DeliverySlotId)
            .Select(g => new { SlotId = g.Key, CutOffs = g.ToList() })
            .ToDictionaryAsync(g => g.SlotId, g => g.CutOffs);
        return deliverySlotCutOffs;
    }

    private static string? FindNextCutOffTimeOfASlot(
        Guid slotId,
        Dictionary<Guid, List<DeliverySlotCutOff>> deliverySlotCutOffs,
        DateTime deliveryDate
    )
    {
        var slotCutOffMaps = deliverySlotCutOffs.TryGetValue(slotId, out var cutOffList)
            ? cutOffList
            : new List<DeliverySlotCutOff>();

        var validCutOffTimes = slotCutOffMaps
            .Select(map =>
            {
                return new DateTime(
                    deliveryDate.Year,
                    deliveryDate.Month,
                    deliveryDate.Day,
                    map.Time.Hours,
                    map.Time.Minutes,
                    map.Time.Seconds,
                    DateTimeKind.Unspecified
                );
            })
            .Where(slotCutOffTime => slotCutOffTime > deliveryDate)
            .OrderBy(cutOffTime => cutOffTime)
            .ToList();

        string? nextCutOffTime =
            validCutOffTimes.Count > 0 ? validCutOffTimes[0].ToString("hh:mm tt") : null;

        return nextCutOffTime;
    }

    public async Task<List<DeliverySlotSubOrderMapDto>> GetSubOrdersBySlotIdsAndDateAsync(
        List<Guid> slotIds,
        DateTime deliveryDate,
        SubOrderDeliveryStatus? subOrderDeliveryStatus = null
    )
    {
        DateTime dateOnly = DateTime.SpecifyKind(deliveryDate.Date, DateTimeKind.Unspecified);

        var subOrderQuery = await _subOrderRepository.GetQueryableAsync();
        var storeQuery = await _storeRepository.GetQueryableAsync();
        var recipientQuery = await _recipientRepository.GetQueryableAsync();
        var deliveryZoneQuery = await _deliveryZoneRepository.GetQueryableAsync();
        var deliveryDetailQuery = await _deliveryDetailRepository.GetQueryableAsync();
        var deliverySlotSubOrderMapQuery =
            await _deliverySlotSubOrderMapRepository.GetQueryableAsync();

        var currentStore = await _storeContextService.GetCurrentStoreOrThrowAsync();

        var query =
            from subOrder in subOrderQuery
            join recipient in recipientQuery on subOrder.RecipientId equals recipient.Id
            join store in storeQuery.Where(x => x.Id == currentStore.Id)
                on subOrder.StoreId equals store.Id
            join deliveryDetail in deliveryDetailQuery
                on subOrder.DeliveryDetailId equals deliveryDetail.Id
            join deliveryZone in deliveryZoneQuery
                on deliveryDetail.DeliveryZoneId equals deliveryZone.Id
                into deliveryZoneGroup
            from deliveryZone in deliveryZoneGroup.DefaultIfEmpty()
            join deliverySlotSubOrderMap in deliverySlotSubOrderMapQuery
                on subOrder.Id equals deliverySlotSubOrderMap.SubOrderId
                into deliverySlotSubOrderMapGroup
            from deliverySlotSubOrderMap in deliverySlotSubOrderMapGroup.DefaultIfEmpty()
            where deliverySlotSubOrderMap.DeliveryDate.Date == dateOnly
            select new
            {
                SubOrder = subOrder,
                DeliverySlotSubOrderMap = deliverySlotSubOrderMap,
                Recipient = recipient,
                DeliveryZone = deliveryZone,
                DeliveryDetail = deliveryDetail,
                Store = store,
            };

        if (subOrderDeliveryStatus is not null)
            query = query.Where(x => x.SubOrder.DeliveryStatus == subOrderDeliveryStatus);

        var results = await query.AsNoTracking().ToListAsync();

        var deliverySlotSubOrderMapDtos = new List<DeliverySlotSubOrderMapDto>();
        foreach (var item in results)
        {
            if (!slotIds.Contains(item.DeliverySlotSubOrderMap.SlotId))
                continue;

            var deliverySlotSubOrderMapDto = new DeliverySlotSubOrderMapDto
            {
                Id = item.DeliverySlotSubOrderMap.Id,
                SubOrderId = item.SubOrder.Id,
                SubOrderNumber = item.SubOrder.SubOrderNumber,
                SlotId = item.DeliverySlotSubOrderMap.SlotId,
                SlotName = item.DeliverySlotSubOrderMap.SlotName!,
                StoreName = item.Store.StoreName,
                TripId = item.DeliverySlotSubOrderMap.TripId,
                DeliveryDate = item.DeliverySlotSubOrderMap.DeliveryDate,
                Address = item.Recipient.Address1,
                City = item.Recipient.City,
                Latitude = item.Recipient.Latitude,
                Longitude = item.Recipient.Longitude,
                ZoneName = item.DeliveryZone.Name,
                Type = Enum.GetName(item.DeliveryZone.ZoneType),
                DateRange =
                    $"{item.DeliveryDetail.DeliveryFromDate:d} - {item.DeliveryDetail.DeliveryToDate:d}",
            };

            deliverySlotSubOrderMapDtos.Add(deliverySlotSubOrderMapDto);
        }

        return deliverySlotSubOrderMapDtos;
    }

    [Authorize(ClientPortalPermissions.DeliveryControl.Edit)]
    public async Task UpdateDeliverySlotAsync(Guid subOrderId, Guid newSlotId)
    {
        var slotSubOrderMap = await _deliverySlotSubOrderMapRepository.FindAsync(x =>
            x.SubOrderId == subOrderId
        );
        var newSlot = await _deliverySlotRepository.FindAsync(x => x.Id == newSlotId);
        if (slotSubOrderMap != null && newSlot != null)
        {
            slotSubOrderMap.SlotId = newSlotId;
            slotSubOrderMap.SlotName = newSlot.Name;
            await _deliverySlotSubOrderMapRepository.UpdateAsync(slotSubOrderMap);
        }
    }

    [Authorize(ClientPortalPermissions.DeliveryControl.BulkChangeOrders)]
    public async Task BulkUpdateDeliveryDateAsync(
        DateTime currentDate,
        DateTime newDeliveryDate,
        List<Guid> slotIds
    )
    {
        var slotSubOrderMaps = await _deliverySlotSubOrderMapRepository.GetListAsync(x =>
            x.DeliveryDate.Date == currentDate.Date && slotIds.Contains(x.SlotId)
        );

        foreach (var slotSubOrder in slotSubOrderMaps)
        {
            slotSubOrder.DeliveryDate = newDeliveryDate;
        }

        await _deliverySlotSubOrderMapRepository.UpdateManyAsync(slotSubOrderMaps);

        var subOrderIds = slotSubOrderMaps.Select(x => x.SubOrderId).Distinct().ToList();

        var currentStore = await _storeContextService.GetCurrentStoreOrThrowAsync();
        var subOrders = await (await _subOrderRepository.GetQueryableAsync())
            .Where(x =>
                subOrderIds.Contains(x.Id)
                && x.DeliveryStatus == SubOrderDeliveryStatus.ToBeDelivered
                && x.StoreId == currentStore.Id
            )
            .Include(x => x.DeliveryDetail)
            .ToListAsync();

        foreach (var subOrder in subOrders)
        {
            if (subOrder.DeliveryDetail != null)
                subOrder.DeliveryDetail.DeliveryFromDate = newDeliveryDate;
        }

        await _subOrderRepository.UpdateManyAsync(subOrders);
    }

    public async Task<ListResultDto<EmployeeDto>> GetAllDriverListAsync()
    {
        var role = await _roleRepository.FindAsync(x =>
            x.Name == DeliveryManagementConst.DeliveryRoleName
        );

        if (role == null)
            return new ListResultDto<EmployeeDto>();

        var employee = await _employeeRepository.GetListAsync(x => x.RoleValueId == role.Id);

        var employeeDtos = ObjectMapper.Map<List<Employee>, List<EmployeeDto>>(employee);

        return new ListResultDto<EmployeeDto>(employeeDtos);
    }

    [Authorize(ClientPortalPermissions.DriversActivity.CheckOut)]
    public async Task DriverCheckOutAsync(DriverCheckOutDto driverCheckOutDto)
    {
        var employee = await ValidateDriverAsync(
            driverCheckOutDto.EmployeeId,
            driverCheckOutDto.Pin
        );

        var trip = await _tripRepository.FindAsync(x => x.Id == driverCheckOutDto.TripId);
        if (trip is null)
            throw new UserFriendlyException(_stringLocalizer["TripNotFound"]);

        var vehicle = await _vehicleAppService.GetAsync(driverCheckOutDto.VehicleId);

        if (trip.DriverId != employee.Id)
            await CheckEmployeeEligibilityAsync(employee);

        if (trip.TripStatusType == TripStatusType.CheckedOut)
            throw new UserFriendlyException(_stringLocalizer["DriverHasNotCheckedIn"]);

        var deliveryDateOnly = DateOnly.FromDateTime(driverCheckOutDto.DeliveryDate);
        var anyCurrentlyCheckedInTrip = await _tripRepository.AnyAsync(x =>
            x.TripDate == deliveryDateOnly && x.CheckedOutAt != null && x.CheckedInAt == null
        );
        if (anyCurrentlyCheckedInTrip)
            throw new UserFriendlyException(_stringLocalizer["DriverAlreadyCheckedOut"]);

        trip.VehicleId = vehicle.Id;
        await _tripRepository.UpdateAsync(trip);
        await _tripAppService.CheckOutTripAsync(driverCheckOutDto.TripId);
    }

    [Authorize(ClientPortalPermissions.DriversActivity.CheckIn)]
    public async Task DriverCheckInAsync(DriverCheckInDto driverCheckInDto)
    {
        var employee = await ValidateDriverAsync(driverCheckInDto.EmployeeId, driverCheckInDto.Pin);
        var vehicle = await _vehicleRepository.FindAsync(x => x.Id == driverCheckInDto.VehicleId);
        if (vehicle is null)
            throw new UserFriendlyException(_stringLocalizer["VehicleNotFound"]);

        vehicle.Mileage = driverCheckInDto.Mileage;

        var deliveryDate = DateOnly.FromDateTime(driverCheckInDto.DeliveryDate);
        var tripQuery = await _tripRepository.GetQueryableAsync();
        var checkedOutTrip = await tripQuery.FirstOrDefaultAsync(x =>
            x.TripDate == deliveryDate
            && x.VehicleId == vehicle.Id
            && x.TripStatusType == TripStatusType.CheckedOut
        );

        if (checkedOutTrip is null)
            throw new UserFriendlyException(_stringLocalizer["DriverHasNotCheckedOut"]);

        if (checkedOutTrip.DriverId != employee.Id)
            await CheckEmployeeEligibilityAsync(employee);

        await _vehicleRepository.UpdateAsync(vehicle);
        await _tripAppService.CompleteTripAsync(checkedOutTrip.Id);
    }

    public async Task<DriverAvailabilitySummaryDto> GetDriverAvailabilitySummaryAsync(
        DateTime tripDate
    )
    {
        var summary = new DriverAvailabilitySummaryDto();

        var role = await _roleRepository.FindAsync(x =>
            x.Name == DeliveryManagementConst.DeliveryRoleName
        );

        if (role == null)
            return summary;

        var employeeQuery = await _employeeRepository.GetQueryableAsync();
        var tripQuery = await _tripRepository.GetQueryableAsync();
        var tripDateOnly = DateOnly.FromDateTime(tripDate);
        var query =
            from employee in employeeQuery
            join trip in tripQuery on employee.Id equals trip.DriverId into tripGroup
            from trip in tripGroup
                .DefaultIfEmpty()
                .Where(x => x != null && x.TripDate == tripDateOnly)
            where employee.RoleValueId == role.Id
            group trip by employee.Id into tripGroup
            select new
            {
                HasNoTrip = !tripGroup.Any(x => x != null),
                HasCheckedOut = tripGroup.Any(t => t.TripStatusType == TripStatusType.CheckedOut),
                HasCompletedTrips = tripGroup.Any(t =>
                    t.TripStatusType == TripStatusType.Completed
                ),
                HasPendingTrips = tripGroup.Any(t => t.TripStatusType == TripStatusType.Routed),
            };

        var result = await query.AsNoTracking().ToListAsync();

        int driverAvailable = result.Count(item =>
            item.HasNoTrip
            || (item.HasPendingTrips && !item.HasCheckedOut)
            || (item.HasPendingTrips && item.HasCompletedTrips)
        );

        int driverOut = result.Count(item => item.HasCheckedOut);
        int driverIn = result.Count(item =>
            !item.HasPendingTrips && !item.HasCheckedOut && item.HasCompletedTrips
        );

        summary.DriverOutCount = driverOut;
        summary.DriverInCount = driverIn;
        summary.DriverAvailableCount = driverAvailable;

        return summary;
    }

    private async Task CheckEmployeeEligibilityAsync(Employee employee)
    {
        var roleNames = await _userRepository.GetRoleNamesAsync(employee.UserId);
        if (
            !roleNames.Any(role =>
                role.ToLower() == DeliveryManagementConst.AdminRoleName.ToLower()
                || role.ToLower() == ClientPortalRoles.Manager.ToLower()
                || role.ToLower() == ClientPortalRoles.Delivery.ToLower()
            )
        )
            throw new UserFriendlyException(_stringLocalizer["NotPermittedForTheOperation"]);
    }

    private async Task<Employee> ValidateDriverAsync(string employeeId, string pin)
    {
        var driver = await _employeeRepository.FindAsync(x => x.EmployeeId == employeeId);

        if (driver == null)
            throw new UserFriendlyException(_stringLocalizer["DriverNotFound"]);

        var driverPin = _encryptionService.Decrypt(driver.Pin) ?? string.Empty;
        if (driverPin != pin.Trim())
            throw new UserFriendlyException(_stringLocalizer["InvalidPin"]);

        return driver;
    }

    public async Task<List<VehicleDto>> GetCheckedInVehiclesByEmployeeId(
        string employeeId,
        DateTime tripDate
    )
    {
        var employeeQuery = await _employeeRepository.GetQueryableAsync();
        var tripQuery = await _tripRepository.GetQueryableAsync();
        var vehicleQuery = await _vehicleRepository.GetQueryableAsync();

        var tripDateOnly = DateOnly.FromDateTime(tripDate);

        var query =
            from employee in employeeQuery
            join trip in tripQuery on employee.Id equals trip.DriverId
            join vehicle in vehicleQuery on trip.VehicleId equals vehicle.Id
            where
                employee.EmployeeId == employeeId
                && trip.TripDate == tripDateOnly
                && trip.CheckedOutAt != null
                && trip.CheckedInAt == null
            select ObjectMapper.Map<Vehicle, VehicleDto>(vehicle);

        var vehicles = await query.AsNoTracking().ToListAsync();
        return vehicles;
    }
}
