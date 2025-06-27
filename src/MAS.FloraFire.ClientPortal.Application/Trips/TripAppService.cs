using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Common;
using MAS.FloraFire.ClientPortal.Countries;
using MAS.FloraFire.ClientPortal.Deliveries;
using MAS.FloraFire.ClientPortal.DeliveryManagement;
using MAS.FloraFire.ClientPortal.Employees;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Orders;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.PhoneDirectories;
using MAS.FloraFire.ClientPortal.Products;
using MAS.FloraFire.ClientPortal.Recipients;
using MAS.FloraFire.ClientPortal.Services;
using MAS.FloraFire.ClientPortal.Shared;
using MAS.FloraFire.ClientPortal.StateProvinces;
using MAS.FloraFire.ClientPortal.Stores;
using MAS.FloraFire.ClientPortal.Vehicles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;
using Volo.Abp.Timing;

namespace MAS.FloraFire.ClientPortal.Trips;

public class TripAppService
    : CrudAppService<
        Trip,
        TripDto,
        Guid,
        FilterPagedAndSortedResultRequestDto,
        CreateUpdateTripDto
    >,
        ITripAppService
{
    private readonly IRepository<TripSubOrderMap, Guid> _tripSubOrderMapRepository;
    private readonly IRepository<Employee, Guid> _employeeRepository;
    private readonly IRepository<Vehicle, Guid> _vehicleRepository;
    private readonly IRepository<SubOrder, Guid> _subOrderRepository;
    private readonly IRepository<Order, Guid> _orderRepository;
    private readonly IRepository<Recipient, Guid> _recipientRepository;
    private readonly IRepository<DeliveryZone, Guid> _deliveryZoneRepository;
    private readonly IRepository<DeliverySlotSubOrderMap, Guid> _deliverySlotSubOrderMapRepository;
    private readonly IRepository<DeliveryDetail, Guid> _deliveryDetailRepository;
    private readonly IRepository<StateProvince, Guid> _stateProvinceRepository;
    private readonly IRepository<Product, Guid> _productRepository;
    private readonly IRepository<Store, Guid> _storeRepository;
    private readonly IStoreContextService _storeContextService;
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;
    private readonly IClock _clock;
    private readonly ISubOrderAppService _subOrderAppService;
    private readonly IRepository<IdentityRole, Guid> _roleRepository;
    private readonly IRepository<PhoneDirectory, Guid> _phoneDirectoryRepository;
    private readonly IIdentityUserRepository _userRepository;
    private readonly IRepository<Country, Guid> _countryRepository;

    public TripAppService(
        IRepository<Trip, Guid> repository,
        IRepository<TripSubOrderMap, Guid> tripSubOrderMapRepository,
        IRepository<Employee, Guid> employeeRepository,
        IRepository<SubOrder, Guid> subOrderRepository,
        IRepository<Recipient, Guid> recipientRepository,
        IStoreAppService storeAppService,
        IRepository<DeliverySlotSubOrderMap, Guid> deliverySlotSubOrderMapRepository,
        IRepository<DeliveryDetail, Guid> deliveryDetailRepository,
        IRepository<DeliveryZone, Guid> deliveryZoneRepository,
        IStringLocalizer<ClientPortalResource> stringLocalizer,
        IClock clock,
        ISubOrderAppService subOrderAppService,
        IRepository<IdentityRole, Guid> roleRepository,
        IRepository<Vehicle, Guid> vehicleRepository,
        IRepository<PhoneDirectory, Guid> phoneDirectoryRepository,
        IRepository<Store, Guid> storeRepository,
        IIdentityUserRepository userRepository,
        IRepository<Order, Guid> orderRepository,
        IRepository<StateProvince, Guid> stateProvinceRepository,
        IRepository<Product, Guid> productRepository,
        IStoreContextService storeContextService,
        IRepository<Country, Guid> countryRepository
    )
        : base(repository)
    {
        _tripSubOrderMapRepository = tripSubOrderMapRepository;
        _employeeRepository = employeeRepository;
        _subOrderRepository = subOrderRepository;
        _recipientRepository = recipientRepository;
        _deliverySlotSubOrderMapRepository = deliverySlotSubOrderMapRepository;
        _deliveryDetailRepository = deliveryDetailRepository;
        _deliveryZoneRepository = deliveryZoneRepository;
        _stringLocalizer = stringLocalizer;
        _clock = clock;
        _subOrderAppService = subOrderAppService;
        _roleRepository = roleRepository;
        _vehicleRepository = vehicleRepository;
        _phoneDirectoryRepository = phoneDirectoryRepository;
        _storeRepository = storeRepository;
        _userRepository = userRepository;

        GetPolicyName = ClientPortalPermissions.DeliveryRoutes.Default;
        GetListPolicyName = ClientPortalPermissions.DeliveryRoutes.Default;
        CreatePolicyName = ClientPortalPermissions.DeliveryRoutes.CreateAndEdit;
        UpdatePolicyName = ClientPortalPermissions.DeliveryRoutes.CreateAndEdit;
        DeletePolicyName = ClientPortalPermissions.DeliveryRoutes.Delete;
        _orderRepository = orderRepository;
        _stateProvinceRepository = stateProvinceRepository;
        _productRepository = productRepository;
        _storeContextService = storeContextService;
        _countryRepository = countryRepository;
    }

    [Authorize(ClientPortalPermissions.DeliveryRoutes.CreateAndEdit)]
    public override async Task<TripDto> CreateAsync(CreateUpdateTripDto input)
    {
        var currentStore = await _storeContextService.GetCurrentStoreOrThrowAsync();

        var trip = ObjectMapper.Map<CreateUpdateTripDto, Trip>(input);
        trip.TenantId = CurrentTenant.Id;
        trip.CustomTripId = await GenerateCustomTripId(
            input.DriverId,
            DateOnly.FromDateTime(input.TripDate)
        );
        trip.ETA = CalculateETA();
        trip.StoreId = currentStore.Id;

        trip = await Repository.InsertAsync(trip);

        var tripSubOrderMaps = ObjectMapper.Map<
            List<CreateUpdateTripSubOrderMapDto>,
            List<TripSubOrderMap>
        >(input.CreateUpdateTripSubOrderMapDtos);

        foreach (var item in tripSubOrderMaps.Select((value, index) => new { value, index }))
        {
            item.value.TripId = trip.Id;
            item.value.DisplayCharacter = GetDisplayCharacter(item.index + 1);
            item.value.TenantId = CurrentTenant.Id;
        }

        var subOrderIds = tripSubOrderMaps.Select(x => x.SubOrderId).ToList();

        await _tripSubOrderMapRepository.InsertManyAsync(tripSubOrderMaps);
        await _subOrderAppService.SetSubOrdersOnRouteAsync(subOrderIds);
        return await MapToGetOutputDtoAsync(trip);
    }

    public override async Task<TripDto> UpdateAsync(Guid id, CreateUpdateTripDto input)
    {
        await CheckUpdatePolicyAsync();

        var trip =
            await Repository.FindAsync(id) ?? throw new UserFriendlyException(L["TripNotFound"]);

        if (trip.DriverId != input.DriverId)
        {
            trip.CustomTripId = await GenerateCustomTripId(
                input.DriverId,
                DateOnly.FromDateTime(input.TripDate)
            );
        }

        ObjectMapper.Map(input, trip);

        var existingSubOrders = await _tripSubOrderMapRepository.GetListAsync(x => x.TripId == id);
        var inputSubOrders = input.CreateUpdateTripSubOrderMapDtos.ToDictionary(x => x.SubOrderId);

        var subOrdersToAdd = inputSubOrders
            .Where(x => existingSubOrders.All(y => y.SubOrderId != x.Key))
            .Select(x => ObjectMapper.Map<CreateUpdateTripSubOrderMapDto, TripSubOrderMap>(x.Value))
            .ToList();

        var subOrdersToUpdate = existingSubOrders
            .Where(x => inputSubOrders.ContainsKey(x.SubOrderId))
            .ToList();

        subOrdersToUpdate.ForEach(existing =>
            ObjectMapper.Map(inputSubOrders[existing.SubOrderId], existing)
        );

        var subOrdersToDelete = existingSubOrders
            .Where(x => !inputSubOrders.ContainsKey(x.SubOrderId))
            .ToList();

        await Repository.UpdateAsync(trip);
        if (subOrdersToAdd.Any())
            await _tripSubOrderMapRepository.InsertManyAsync(subOrdersToAdd);
        if (subOrdersToUpdate.Any())
            await _tripSubOrderMapRepository.UpdateManyAsync(subOrdersToUpdate);
        if (subOrdersToDelete.Any())
            await _tripSubOrderMapRepository.DeleteManyAsync(subOrdersToDelete);

        return await MapToGetOutputDtoAsync(trip);
    }

    public override async Task DeleteAsync(Guid id)
    {
        await CheckDeletePolicyAsync();

        var trip = await Repository.FindAsync(id);
        if (trip is null)
            throw new UserFriendlyException(_stringLocalizer["TripNotFound"]);

        var tripSubOrderMaps = await _tripSubOrderMapRepository.GetListAsync(x => x.TripId == id);
        var tripOrderIds = tripSubOrderMaps.Select(x => x.SubOrderId).ToList();
        await _tripSubOrderMapRepository.DeleteManyAsync(tripSubOrderMaps);
        await _subOrderAppService.SetSubOrdersToBeDeliveredAsync(tripOrderIds);
        await Repository.DeleteAsync(trip);
    }

    public async Task<List<TripDto>> GetTripsAsync(
        FilterTripsRequestDto filterTripsRequestDto,
        CancellationToken cancellationToken = default
    )
    {
        var tripQuery = await Repository.GetQueryableAsync();
        var vehicleQuery = await _vehicleRepository.GetQueryableAsync();
        var employeeQuery = await _employeeRepository.GetQueryableAsync();

        if (filterTripsRequestDto.DriverId.HasValue)
            tripQuery = tripQuery.Where(x => x.DriverId == filterTripsRequestDto.DriverId);

        if (filterTripsRequestDto.DeliveryDate.HasValue)
        {
            tripQuery = tripQuery.Where(x =>
                x.TripDate == DateOnly.FromDateTime(filterTripsRequestDto.DeliveryDate.Value)
            );
        }

        if (filterTripsRequestDto.TripStatus.HasValue)
            tripQuery = tripQuery.Where(x => x.TripStatusType == filterTripsRequestDto.TripStatus);

        var query =
            from trip in tripQuery.Where(x => filterTripsRequestDto.StoreIds.Contains(x.StoreId))
            join employee in employeeQuery on trip.DriverId equals employee.Id
            join vehicle in vehicleQuery on trip.VehicleId equals vehicle.Id into vehicleGroup
            from vehicle in vehicleGroup.DefaultIfEmpty()
            select new TripDto
            {
                Id = trip.Id,
                CustomTripId = trip.CustomTripId,
                DriverId = employee.Id,
                DriverName = employee.DisplayName,
                VehicleNo = vehicle.VehicleNo,
                VehicleId = vehicle.Id,
                TripStatusType = trip.TripStatusType,
                NoOfDeliveries = trip.NoOfDeliveries,
                CheckedOutAt = trip.CheckedOutAt,
                CheckedInAt = trip.CheckedInAt,
                TripDate = trip.TripDate,
                ETA = trip.ETA,
                StoreId = trip.StoreId,
            };

        var tripDtos = await query.AsNoTracking().ToListAsync(cancellationToken);

        return tripDtos;
    }

    public async Task<List<DriverSummaryListItemDto>> GetTripWithDriverInfoAsync(
        FilterTripsRequestDto filterTripsRequestDto,
        CancellationToken cancellationToken = default
    )
    {
        var role = await _roleRepository.FindAsync(x =>
            x.Name == DeliveryManagementConst.DeliveryRoleName
        );

        if (role == null)
            throw new UserFriendlyException("Something went wrong");

        var employeeQuery = await _employeeRepository.GetQueryableAsync();
        var tripQuery = await Repository.GetQueryableAsync();
        var vehicleQuery = await _vehicleRepository.GetQueryableAsync();
        var tripSubOrderMapQuery = await _tripSubOrderMapRepository.GetQueryableAsync();
        var phoneDirectoryQuery = await _phoneDirectoryRepository.GetQueryableAsync();

        if (filterTripsRequestDto.DriverId.HasValue)
            tripQuery = tripQuery.Where(x => x.DriverId == filterTripsRequestDto.DriverId);

        if (filterTripsRequestDto.DeliveryDate.HasValue)
        {
            tripQuery = tripQuery.Where(x =>
                x.TripDate == DateOnly.FromDateTime(filterTripsRequestDto.DeliveryDate.Value)
            );
        }

        if (filterTripsRequestDto.TripStatus.HasValue)
            tripQuery = tripQuery.Where(x => x.TripStatusType == filterTripsRequestDto.TripStatus);

        var query =
            from trip in tripQuery.Where(x => filterTripsRequestDto.StoreIds.Contains(x.StoreId))
            join employee in employeeQuery on trip.DriverId equals employee.Id
            join vehicle in vehicleQuery on trip.VehicleId equals vehicle.Id into vehicleGroup
            from vehicle in vehicleGroup.DefaultIfEmpty()
            join phoneDirectory in phoneDirectoryQuery
                on employee.Id equals phoneDirectory.EntityId
                into phoneDirectoryGroup
            from phoneDirectory in phoneDirectoryGroup.DefaultIfEmpty()
            where phoneDirectory.EntityName == nameof(Employee) && phoneDirectory.IsPrimary
            select new DriverSummaryListItemDto
            {
                DriverName = employee.DisplayName,
                PhoneNumber = phoneDirectory.PhoneNumber,
                VehicleModel = vehicle.Model,
                VehicleNo = vehicle.VehicleNo,
                CustomTripId = trip.CustomTripId,
                DriverId = employee.Id,
                VehicleId = trip.VehicleId,
                TripStatusType = trip.TripStatusType,
                NoOfDeliveries = tripSubOrderMapQuery.Count(x => x.TripId == trip.Id),
                CheckedOutAt = trip.CheckedOutAt,
                CheckedInAt = trip.CheckedInAt,
                TripDate = trip.TripDate,
                ETA = trip.ETA,
            };

        var listDto = await query.AsNoTracking().ToListAsync();
        return listDto;
    }

    public async Task<List<TripDto>> GetTripsByDateAndEmployeeIdAsync(
        DateTime tripDate,
        string employeeId
    )
    {
        var employee = await _employeeRepository.FindAsync(x => x.EmployeeId == employeeId);
        if (employee is null)
            return Enumerable.Empty<TripDto>().ToList();

        var tripQuery = await Repository.GetQueryableAsync();
        var query = tripQuery.Where(x =>
            x.TripDate == DateOnly.FromDateTime(tripDate)
            && x.TripStatusType == TripStatusType.Routed
        );

        var roleNames = await _userRepository.GetRoleNamesAsync(employee.UserId);
        if (roleNames.Contains(DeliveryManagementConst.DeliveryRoleName))
            query = query.Where(x => x.DriverId == employee.Id);

        var trips = await query.AsNoTracking().ToListAsync();
        return ObjectMapper.Map<List<Trip>, List<TripDto>>(trips);
    }

    public async Task<TripWithSubOrderDeliveryDetailsDto> GetTripWithSubOrderDetailsIdByTripIdAsync(
        Guid tripId
    )
    {
        var trip = await Repository.FindAsync(tripId);
        if (trip is null)
            throw new UserFriendlyException(_stringLocalizer["TripNotFound"]);

        var tripSubOrderMapQuery = await _tripSubOrderMapRepository.GetQueryableAsync();
        var subOrderQuery = await _subOrderRepository.GetQueryableAsync();
        var recipientQuery = await _recipientRepository.GetQueryableAsync();
        var deliveryZoneQuery = await _deliveryZoneRepository.GetQueryableAsync();
        var deliveryDetailQuery = await _deliveryDetailRepository.GetQueryableAsync();
        var deliverySlotSubOrderMapQuery =
            await _deliverySlotSubOrderMapRepository.GetQueryableAsync();
        var storeQuery = await _storeRepository.GetQueryableAsync();

        var query =
            from tripSubOrderMap in tripSubOrderMapQuery
            join subOrder in subOrderQuery on tripSubOrderMap.SubOrderId equals subOrder.Id
            join recipient in recipientQuery on subOrder.RecipientId equals recipient.Id
            join store in storeQuery on subOrder.StoreId equals store.Id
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
            where tripSubOrderMap.TripId == tripId
            select new DeliverySlotSubOrderMapDto
            {
                Id = deliverySlotSubOrderMap.Id,
                SubOrderId = subOrder.Id,
                SubOrderNumber = subOrder.SubOrderNumber,
                SlotId = deliverySlotSubOrderMap.SlotId,
                SlotName = deliverySlotSubOrderMap.SlotName!,
                StoreName = store.StoreName,
                TripId = deliverySlotSubOrderMap.TripId,
                DeliveryDate = deliverySlotSubOrderMap.DeliveryDate,
                Address = recipient.Address1,
                City = recipient.City,
                Latitude = recipient.Latitude,
                Longitude = recipient.Longitude,
                ZoneName = deliveryZone.Name,
                Type = Enum.GetName(deliveryZone.ZoneType),
                DateRange =
                    $"{deliveryDetail.DeliveryFromDate:yyyy-MM-dd} - {deliveryDetail.DeliveryToDate:yyyy-MM-dd}",
                DisplayCharacter = tripSubOrderMap.DisplayCharacter,
            };

        var deliverySlotSubOrderMapDtos = await query.AsNoTracking().ToListAsync();

        return new TripWithSubOrderDeliveryDetailsDto
        {
            DriverId = trip.DriverId,
            VehicleId = trip.VehicleId,
            TripStatusType = trip.TripStatusType,
            TripDate = trip.TripDate,
            DeliverySlotSubOrderMapDtos = deliverySlotSubOrderMapDtos,
        };
    }

    public async Task CheckOutTripAsync(Guid tripId)
    {
        await SetTripStatusAsync(tripId, TripStatusType.CheckedOut);
        var subOrderIds = await GetTripSubOrderIdsByTripIdAsync(tripId);
        await _subOrderAppService.SetSubOrdersOutOnDeliveryAsync(subOrderIds);
    }

    public async Task CompleteTripAsync(Guid tripId)
    {
        await SetTripStatusAsync(tripId, TripStatusType.Completed);
        var subOrderIds = await GetTripSubOrderIdsByTripIdAsync(tripId);
        await _subOrderAppService.SetSubOrdersAlreadyDeliveredAsync(subOrderIds);
    }

    private async Task SetTripStatusAsync(Guid tripId, TripStatusType tripStatusType)
    {
        var trip = await Repository.FindAsync(tripId);
        if (trip is null)
            throw new UserFriendlyException(_stringLocalizer["TripNotFound"]);

        switch (tripStatusType)
        {
            case TripStatusType.CheckedOut:
                trip.CheckedOutAt = _clock.Now;
                break;
            case TripStatusType.Completed:
                trip.CheckedInAt = _clock.Now;
                break;
        }

        trip.TripStatusType = tripStatusType;

        await Repository.UpdateAsync(trip);
    }

    public async Task<List<Guid>> GetTripSubOrderIdsByTripIdAsync(Guid tripId)
    {
        var tripSuborderMaps = await _tripSubOrderMapRepository.GetListAsync(x =>
            x.TripId == tripId
        );

        return tripSuborderMaps.Select(x => x.SubOrderId).ToList();
    }

    public async Task<List<TripDeliveryInfoPrintDto>> GetTripDetailsForPrintingAsync(
        Guid employeeId,
        DateTime deliveryDate,
        TripStatusType? tripStatusType = null
    )
    {
        var deliveryDateOnly = DateOnly.FromDateTime(deliveryDate);

        var tripQuery = await Repository.GetQueryableAsync();
        var orderQuery = await _orderRepository.GetQueryableAsync();
        var subOrderQuery = await _subOrderRepository.GetQueryableAsync();
        var recipientQuery = await _recipientRepository.GetQueryableAsync();
        var deliveryZoneQuery = await _deliveryZoneRepository.GetQueryableAsync();
        var deliveryDetailQuery = await _deliveryDetailRepository.GetQueryableAsync();
        var deliverySlotSubOrderMapQuery =
            await _deliverySlotSubOrderMapRepository.GetQueryableAsync();

        var employeeQuery = await _employeeRepository.GetQueryableAsync();
        var phoneDirectoryQuery = await _phoneDirectoryRepository.GetQueryableAsync();
        var tripSubOrderMapQuery = await _tripSubOrderMapRepository.GetQueryableAsync();
        var stateProvinceQuery = await _stateProvinceRepository.GetQueryableAsync();
        var productQuery = await _productRepository.GetQueryableAsync();

        var query =
            from trip in tripQuery
            join employee in employeeQuery on trip.DriverId equals employee.Id
            join tripSubOrderMap in tripSubOrderMapQuery on trip.Id equals tripSubOrderMap.TripId
            join subOrder in subOrderQuery on tripSubOrderMap.SubOrderId equals subOrder.Id
            join product in productQuery on subOrder.ProductId equals product.Id
            join order in orderQuery on subOrder.OrderId equals order.Id
            join recipient in recipientQuery on subOrder.RecipientId equals recipient.Id
            join state in stateProvinceQuery on recipient.StateProvinceId equals state.Id
            join deliveryDetail in deliveryDetailQuery
                on subOrder.DeliveryDetailId equals deliveryDetail.Id
            join deliveryZone in deliveryZoneQuery
                on deliveryDetail.DeliveryZoneId equals deliveryZone.Id
            join deliverySlotSubOrderMap in deliverySlotSubOrderMapQuery
                on subOrder.Id equals deliverySlotSubOrderMap.SubOrderId
            where trip.TripDate == deliveryDateOnly && trip.DriverId == employeeId
            select new
            {
                TripId = trip.CustomTripId,
                DriverName = employee.DisplayName,
                DeliveryDate = trip.TripDate.ToDateTime(TimeOnly.MinValue),
                trip.ETA,
                trip.TripStatusType,
                TripPin = tripSubOrderMap.DisplayCharacter!,
                SubOrderNumber = subOrder.SubOrderNumber.ToString("D8"),
                subOrder.OccasionCode,
                TimeRequirement = $"{deliveryDetail.DeliveryTimeHour}:{deliveryDetail.DeliveryTimeMinute}",
                DeliveryInstruction = deliveryDetail.SpecialInstruction,
                ZoneCode = deliveryZone.Name,
                RecipientName = $"{recipient.FirstName} {recipient.LastName}",
                recipient.LocationType,
                recipient.Address1,
                recipient.City,
                State = state.Name,
                recipient.ZipCode,
                FullAddress = $"{recipient.Address1},{recipient.Address2},{recipient.City},{recipient.StateProvinceId},{recipient.ZipCode}",
                Phone = recipient.PhoneNumber!,
                TotalAmount = order.OrderTotal,
                SlotName = deliverySlotSubOrderMap.SlotName!,
                IsCODOrder = new Random().Next(0, 2) == 1,
                ProductName = product.Name,
                ProductDescription = product.Description,
                Quantity = subOrder.Qty,
            };

        if (tripStatusType != null)
            query = query.Where(x => x.TripStatusType == tripStatusType);

        var result = await query.AsNoTracking().ToListAsync();

        var responses = new List<TripDeliveryInfoPrintDto>();
        var tripGroups = result.GroupBy(group => group.TripId).ToList();
        tripGroups.ForEach(group =>
        {
            var firstItem = group.First();
            var deliveryAddressGroups = group.GroupBy(x => x.FullAddress);
            var tripDetails = new TripDeliveryInfoPrintDto
            {
                TripId = firstItem.TripId,
                DriverName = firstItem.DriverName,
                DeliveryDate = firstItem.DeliveryDate,
                ETA = firstItem.ETA,
                DeliveryAddresses = deliveryAddressGroups
                    .Select(deliveryAddressGroup =>
                    {
                        var firstItemOfDeliveryAddressGroup = deliveryAddressGroup.First();
                        var deliveryAddressPrintDto = new DeliveryAddressPrintDto
                        {
                            TripPin = firstItemOfDeliveryAddressGroup.TripPin,
                            SubOrderNumber = firstItemOfDeliveryAddressGroup.SubOrderNumber,
                            OccasionCode = firstItemOfDeliveryAddressGroup.OccasionCode,
                            LocationType = firstItemOfDeliveryAddressGroup.LocationType,
                            TimeRequirement = firstItemOfDeliveryAddressGroup.TimeRequirement,
                            DeliveryInstruction =
                                firstItemOfDeliveryAddressGroup.DeliveryInstruction,
                            ZoneCode = firstItemOfDeliveryAddressGroup.ZoneCode,
                            RecipientName = firstItemOfDeliveryAddressGroup.RecipientName,
                            Address1 = firstItemOfDeliveryAddressGroup.Address1,
                            City = firstItemOfDeliveryAddressGroup.City,
                            State = firstItemOfDeliveryAddressGroup.State,
                            ZipCode = firstItemOfDeliveryAddressGroup.ZipCode,
                            Phone = firstItemOfDeliveryAddressGroup.Phone,
                            TotalAmount = firstItemOfDeliveryAddressGroup.TotalAmount,
                            SlotName = firstItemOfDeliveryAddressGroup.SlotName,
                            IsCODOrder = firstItemOfDeliveryAddressGroup.IsCODOrder,
                            TripProductDetails = deliveryAddressGroup
                                .GroupBy(y => new { y.ProductName })
                                .Select(g => new TripProductDetailsDto
                                {
                                    ProductName = g.Key.ProductName,
                                    ProductDescription = g.Select(z => z.ProductDescription)
                                        .First(),
                                    Quantity = g.Sum(y => y.Quantity),
                                })
                                .ToList(),
                        };

                        return deliveryAddressPrintDto;
                    })
                    .ToList(),
            };
            responses.Add(tripDetails);
        });
        return responses;
    }

    private async Task<string> GenerateCustomTripId(Guid employeeId, DateOnly tripDate)
    {
        var employee = await _employeeRepository.FindAsync(employeeId);
        if (employee is null)
            throw new UserFriendlyException(_stringLocalizer["DriverNotFound"]);

        var tripQuery = await Repository.GetQueryableAsync();

        var tripIdsForDate = await tripQuery
            .AsNoTracking()
            .Where(x => x.DriverId == employeeId && x.TripDate == tripDate)
            .Select(x => x.CustomTripId)
            .ToListAsync();

        int maxTripNo = tripIdsForDate
            .Select(tripId =>
            {
                var parts = tripId.Split('-');
                int.TryParse(parts.Last(), out var tripNo);
                return tripNo;
            })
            .DefaultIfEmpty()
            .Max();

        int newTripNo = maxTripNo + 1;

        string formattedTripNo = newTripNo.ToString("D3");

        return $"{employee.EmployeeId}-{formattedTripNo}";
    }

    private static string CalculateETA()
    {
        return DateTime.UtcNow.AddHours(2).ToString("HH:mm");
    }

    private string GetDisplayCharacter(int index)
    {
        const string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        if (index < 0)
        {
            throw new ArgumentException("Index must be a non-negative integer.", nameof(index));
        }

        if (index < alphabet.Length)
        {
            return alphabet[index - 1].ToString();
        }
        else
        {
            int repeatCount = (index / alphabet.Length) + 1;
            char character = alphabet[index % alphabet.Length];
            return new string(character, repeatCount);
        }
    }

    public async Task<PagedResultDto<DriverTripDto>> GetDriverTripsAsync(
        FilterDriverTripsRequestDto filterDriverTripsRequestDto,
        CancellationToken cancellationToken = default
    )
    {
        var query = await BuildDriverTripsQueryAsync(filterDriverTripsRequestDto);

        var totalCount = await query.CountAsync(cancellationToken);
        var driverTrips = await query
            .OrderBy(NormalizeSorting(filterDriverTripsRequestDto.Sorting))
            .PageBy(
                filterDriverTripsRequestDto.SkipCount,
                filterDriverTripsRequestDto.MaxResultCount
            )
            .ToListAsync(cancellationToken);

        return new PagedResultDto<DriverTripDto>(totalCount, driverTrips);
    }

    private async Task<IQueryable<DriverTripDto>> BuildDriverTripsQueryAsync(
        FilterDriverTripsRequestDto filterDriverTripsRequestDto
    )
    {
        var tripQuery = await Repository.GetQueryableAsync();
        var vehicleQuery = await _vehicleRepository.GetQueryableAsync();
        var employeeQuery = await _employeeRepository.GetQueryableAsync();
        var tripSubOrderMapQuery = await _tripSubOrderMapRepository.GetQueryableAsync();
        var subOrderQuery = await _subOrderRepository.GetQueryableAsync();
        var recipientQuery = await _recipientRepository.GetQueryableAsync();
        var countryQueryable = await _countryRepository.GetQueryableAsync();
        var stateProvinceQueryable = await _stateProvinceRepository.GetQueryableAsync();

        if (filterDriverTripsRequestDto.DriverId.HasValue)
            tripQuery = tripQuery.Where(x => x.DriverId == filterDriverTripsRequestDto.DriverId);

        if (filterDriverTripsRequestDto.StartDate.HasValue)
        {
            tripQuery = tripQuery.Where(o =>
                o.TripDate >= DateOnly.FromDateTime(filterDriverTripsRequestDto.StartDate.Value)
            );
        }

        if (filterDriverTripsRequestDto.EndDate.HasValue)
        {
            tripQuery = tripQuery.Where(o =>
                o.TripDate <= DateOnly.FromDateTime(filterDriverTripsRequestDto.EndDate.Value)
            );
        }

        if (filterDriverTripsRequestDto.TripStatus.HasValue)
            tripQuery = tripQuery.Where(x =>
                x.TripStatusType == filterDriverTripsRequestDto.TripStatus
            );

        var query =
            from trip in tripQuery
            join employee in employeeQuery on trip.DriverId equals employee.Id
            join tripSubOrderMap in tripSubOrderMapQuery on trip.Id equals tripSubOrderMap.TripId
            join subOrder in subOrderQuery on tripSubOrderMap.SubOrderId equals subOrder.Id
            join recipient in recipientQuery
                on subOrder.RecipientId equals recipient.Id
                into recipientGroup
            from recipient in recipientGroup.DefaultIfEmpty()
            join vehicle in vehicleQuery on trip.VehicleId equals vehicle.Id into vehicleGroup
            from vehicle in vehicleGroup.DefaultIfEmpty()
            join recipientCountry in countryQueryable
                on recipient.CountryId equals recipientCountry.Id
                into recipientCountryGroup
            from recipientCountry in recipientCountryGroup.DefaultIfEmpty()
            join recipientState in stateProvinceQueryable
                on recipient.StateProvinceId equals recipientState.Id
                into recipientStateGroup
            from recipientState in recipientStateGroup.DefaultIfEmpty()
            select new DriverTripDto
            {
                Id = trip.Id,
                CustomTripId = trip.CustomTripId,
                DriverId = employee.Id,
                DriverName = employee.DisplayName,
                VehicleNo = vehicle.VehicleNo,
                VehicleId = vehicle.Id,
                VIN = vehicle.VIN,
                VehicleModel = vehicle.Model,
                VehicleName = vehicle.Name,
                TripStatusType = trip.TripStatusType,
                NoOfDeliveries = trip.NoOfDeliveries,
                CheckedOutAt = trip.CheckedOutAt,
                CheckedInAt = trip.CheckedInAt,
                TripDate = trip.TripDate,
                ETA = trip.ETA,
                Destination =
                    recipient != null
                        ? CommonHelper.GetFullAddress(
                            recipient.Address1,
                            recipient.Address2,
                            recipient.City,
                            recipientState.Name,
                            recipientCountry.Name,
                            recipient.ZipCode
                        )
                        : string.Empty,
            };
        return query;
    }

    private static string NormalizeSorting(string? sorting)
    {
        if (sorting.IsNullOrEmpty())
            return $"{nameof(TripDto.CustomTripId)} desc";

        return sorting.ToLower() switch
        {
            var s when s.Contains("drivername") => sorting.Replace(
                "drivername",
                nameof(TripDto.DriverName),
                StringComparison.OrdinalIgnoreCase
            ),
            var s when s.Contains("vehicleno") => sorting.Replace(
                "vehicleno",
                nameof(TripDto.VehicleNo),
                StringComparison.OrdinalIgnoreCase
            ),
            var s when s.Contains("tripstatustype") => sorting.Replace(
                "tripstatustype",
                nameof(TripDto.TripStatusType),
                StringComparison.OrdinalIgnoreCase
            ),
            var s when s.Contains("noofdeliveries") => sorting.Replace(
                "noofdeliveries",
                nameof(TripDto.NoOfDeliveries),
                StringComparison.OrdinalIgnoreCase
            ),
            var s when s.Contains("checkedoutat") => sorting.Replace(
                "checkedoutat",
                nameof(TripDto.CheckedOutAt),
                StringComparison.OrdinalIgnoreCase
            ),
            var s when s.Contains("checkedinat") => sorting.Replace(
                "checkedinat",
                nameof(TripDto.CheckedInAt),
                StringComparison.OrdinalIgnoreCase
            ),
            var s when s.Contains("eta") => sorting.Replace(
                "eta",
                nameof(TripDto.ETA),
                StringComparison.OrdinalIgnoreCase
            ),
            _ => sorting,
        };
    }

    public async Task<DriverTripDto> GetDriverTripDetailsAsync(Guid tripId)
    {
        var query = await BuildDriverTripsQueryAsync(new FilterDriverTripsRequestDto());

        var existingTrip = await query.Where(x => x.Id == tripId).FirstOrDefaultAsync();
        if (existingTrip is null)
            throw new UserFriendlyException(_stringLocalizer["TripNotFound"]);

        return existingTrip;
    }
}
