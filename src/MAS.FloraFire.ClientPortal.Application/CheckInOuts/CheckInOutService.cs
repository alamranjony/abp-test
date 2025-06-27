using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Employees;
using MAS.FloraFire.ClientPortal.Stores;
using MAS.FloraFire.ClientPortal.Values;
using MAS.FloraFire.ClientPortal.ValueTypeSettings;
using MAS.FloraFire.ClientPortal.ValueTypeSettings.Employees;
using Microsoft.EntityFrameworkCore;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Security.Encryption;
using Volo.Abp.SettingManagement;
using Volo.Abp.Settings;

namespace MAS.FloraFire.ClientPortal.CheckInOuts;

public class CheckInOutService : ClientPortalAppService, ICheckInOutService
{
    private readonly IRepository<Employee> _employeeRepository;
    private readonly IRepository<CheckInOut> _checkInOutRepository;
    private readonly IRepository<Value> _valueRepository;
    private readonly IRepository<Store> _storeRepository;
    private readonly IValueTypeSettingAppService _valueTypeSettingAppService;
    private readonly ISettingManager _settingManager;
    private readonly IEmployeeSettingAppService _employeeSettingAppService;
    private readonly IStringEncryptionService _encryptionService;

    public CheckInOutService(
        IRepository<Employee> employeeRepository,
        IRepository<CheckInOut> checkInOutRepository,
        IRepository<Value> valueRepository,
        IRepository<Store> storeRepository,
        IValueTypeSettingAppService valueTypeSettingAppService,
        ISettingManager settingManager,
        IEmployeeSettingAppService employeeSettingAppService,
        IStringEncryptionService encryptionService
    )
    {
        _employeeRepository = employeeRepository;
        _checkInOutRepository = checkInOutRepository;
        _valueTypeSettingAppService = valueTypeSettingAppService;
        _valueRepository = valueRepository;
        _storeRepository = storeRepository;
        _settingManager = settingManager;
        _employeeSettingAppService = employeeSettingAppService;
        _encryptionService = encryptionService;
    }

    public async Task<bool> CreateUpdateCheckInOutAsync(
        CreateUpdateCheckInOutDto input,
        string employeeId,
        string pin
    )
    {
        if (input == null)
        {
            throw new ArgumentNullException(nameof(CreateUpdateCheckInOutDto));
        }

        var queryableEmployee = await _employeeRepository.GetQueryableAsync();
        var encryptedPin = _encryptionService.Encrypt(pin) ?? string.Empty;
        var employee = await queryableEmployee
            .Where(c => c.EmployeeId == employeeId && c.Pin == encryptedPin)
            .FirstOrDefaultAsync();
        if (employee == null)
            return false;

        var queryable = await _checkInOutRepository.GetQueryableAsync();
        var checkInOut = await queryable
            .Where(c => c.EmployeeId == input.EmployeeId && !c.IsClosed)
            .FirstOrDefaultAsync();
        if (checkInOut == null)
        {
            input.CurrentTime = DateTime.UtcNow;
            await _checkInOutRepository.InsertAsync(
                ObjectMapper.Map<CreateUpdateCheckInOutDto, CheckInOut>(input)
            );
        }
        else
        {
            checkInOut.IsCheckOut = true;
            checkInOut.Comment = input.Comment;
            checkInOut.IsClosed = true;
            checkInOut.CheckoutTime = DateTime.UtcNow;

            await _checkInOutRepository.UpdateAsync(checkInOut);
        }
        return true;
    }

    public async Task<CheckInOutDto> GetVerifiedCheckInOutAsync(string employeeId, string pin)
    {
        var queryable = await _employeeRepository.GetQueryableAsync();

        var checkInOut = new CheckInOutDto();
        var encryptedPin = _encryptionService.Encrypt(pin) ?? string.Empty;
        var employee = await queryable
            .Where(c => c.EmployeeId == employeeId && c.Pin == encryptedPin)
            .FirstOrDefaultAsync();

        if (employee is null)
            return checkInOut;

        checkInOut.EmployeeId = employee.EmployeeId;
        checkInOut.ShopId = employee.LocationId;
        checkInOut.DepartmentId = employee.DepartmentValueId;
        checkInOut.DisplayName = employee.DisplayName;

        var queryableCheckInOut = await _checkInOutRepository.GetQueryableAsync();
        var existingCheckInOut = await queryableCheckInOut
            .Where(c => c.EmployeeId == employeeId && !c.IsClosed)
            .AsNoTracking()
            .FirstOrDefaultAsync();
        if (existingCheckInOut is not null)
        {
            checkInOut.CurrentTime = existingCheckInOut.CurrentTime;
            checkInOut.IsCheckIn = existingCheckInOut.IsCheckIn;
            checkInOut.IsCheckOut = existingCheckInOut.IsCheckOut;
            checkInOut.ShopId = existingCheckInOut.ShopId;
            checkInOut.DepartmentId = existingCheckInOut.DepartmentId;
            checkInOut.Comment = existingCheckInOut.Comment;
            checkInOut.IsClosed = existingCheckInOut.IsClosed;
        }
        else
        {
            checkInOut.IsCheckIn = false;
        }

        return checkInOut;
    }

    public async Task<EmployeeSettingsDto> GetEmployeeValueTypeSettingAsync()
    {
        var tenantSettings = await _settingManager.GetAllForCurrentTenantAsync();
        var employeeValueTypeDto = new EmployeeSettingsDto();

        // Retrieve and map settings for Employees
        MapValueTypeSettingsToDto(
            typeof(Settings.ValueTypeSettings.Employees),
            employeeValueTypeDto,
            tenantSettings
        );

        return employeeValueTypeDto;
    }

    public async Task<List<ValueDto>> GetAllDepartmentAsync(string department)
    {
        var queryable = await _valueRepository.GetQueryableAsync();
        queryable = queryable.Where(c => c.ValueTypeId.ToString() == department && !c.IsDeleted);
        return await queryable.Select(x => ObjectMapper.Map<Value, ValueDto>(x)).ToListAsync();
    }

    public async Task<ListResultDto<StoreLookupDto>> GetStoreLookupAsync()
    {
        var stores = await _storeRepository.GetListAsync();

        return new ListResultDto<StoreLookupDto>(
            ObjectMapper.Map<List<Store>, List<StoreLookupDto>>(stores)
        );
    }

    private void MapValueTypeSettingsToDto(
        Type settingsConstType,
        object dtoInstance,
        List<SettingValue> tenantSettings
    )
    {
        foreach (var property in dtoInstance.GetType().GetProperties())
        {
            var fieldName = property.Name;
            var settingName = settingsConstType.GetField(fieldName)?.GetValue(null) as string;
            var setting = tenantSettings.FirstOrDefault(ts => ts.Name == settingName);

            if (setting != null && setting.Value != null)
            {
                var convertedValue =
                    (property.PropertyType == typeof(Guid?))
                        ? Guid.Parse(setting.Value)
                        : Convert.ChangeType(setting.Value, property.PropertyType);

                property.SetValue(dtoInstance, convertedValue);
            }
        }
    }

    [RemoteService(IsEnabled = false)]
    public async Task AutoCheckoutEmployee()
    {
        var queryableCheckInOut = await _checkInOutRepository.GetQueryableAsync();
        var existingCheckInOuts = await queryableCheckInOut
            .Where(c => !c.IsClosed && !c.IsCheckOut)
            .ToListAsync();
        if (existingCheckInOuts is null)
            return;
        var employeeSettings = await GetEmployeeSettingAsync();
        var checkoutsToUpdate = new List<CheckInOut>();
        foreach (var checkout in existingCheckInOuts)
        {
            if (checkout.CurrentTime.AddHours(employeeSettings.AutoCheckOut) <= DateTime.UtcNow)
            {
                continue;
            }
            checkout.IsCheckOut = true;
            checkout.IsClosed = true;
            checkout.CheckoutTime = checkout.CurrentTime.AddHours(employeeSettings.AutoCheckOut);
            checkoutsToUpdate.Add(checkout);
        }

        await _checkInOutRepository.UpdateManyAsync(checkoutsToUpdate);
    }

    public async Task<EmployeeSettingDto> GetEmployeeSettingAsync()
    {
        var settings = await _settingManager.GetAllForCurrentTenantAsync();
        var setting = new EmployeeSettingDto();
        var dtoType = typeof(EmployeeSettingDto);
        var settingType = typeof(Settings.EmployeeSettings);

        foreach (var property in dtoType.GetProperties())
        {
            var propertyName = property.Name;
            var settingName = settingType.GetField(propertyName)?.GetValue(null) as string;
            var settingValue = settings.Find(e => e.Name == settingName);

            if (settingValue is null)
            {
                continue;
            }

            if (property.PropertyType.IsEnum)
            {
                property.SetValue(setting, Enum.Parse(property.PropertyType, settingValue.Value!));
                continue;
            }

            property.SetValue(
                setting,
                Convert.ChangeType(settingValue.Value, property.PropertyType)
            );
        }

        return setting;
    }
}
