using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Logs;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.ValueTypeSettings.Customers;
using MAS.FloraFire.ClientPortal.ValueTypeSettings.Employees;
using MAS.FloraFire.ClientPortal.ValueTypeSettings.GiftCards;
using MAS.FloraFire.ClientPortal.ValueTypeSettings.Orders;
using MAS.FloraFire.ClientPortal.ValueTypeSettings.Products;
using MAS.FloraFire.ClientPortal.ValueTypeSettings.Vehicles;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.SettingManagement;
using Volo.Abp.Settings;

namespace MAS.FloraFire.ClientPortal.ValueTypeSettings;

public class ValueTypeSettingAppService : ClientPortalAppService, IValueTypeSettingAppService
{
    #region Fields

    private readonly ISettingManager _settingManager;
    private readonly IAuditLogAppService _auditLogAppService;

    #endregion

    #region Ctor

    public ValueTypeSettingAppService(
        ISettingManager settingManager,
        IAuditLogAppService auditLogAppService
    )
    {
        _settingManager = settingManager;
        _auditLogAppService = auditLogAppService;
    }

    #endregion

    #region Utilities

    private async Task SaveValueTypeSettingsFromDtoAsync(Type settingsConstType, object dtoInstance)
    {
        foreach (var property in dtoInstance.GetType().GetProperties())
        {
            var fieldName = property.Name;
            var settingName = settingsConstType.GetField(fieldName)?.GetValue(null) as string;

            if (settingName == null)
                continue;

            var propertyValue = property.GetValue(dtoInstance)?.ToString();
            await _settingManager.SetForCurrentTenantAsync(settingName, propertyValue);
        }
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

    #endregion

    #region Methods

    [Authorize(ClientPortalPermissions.Values.Default)]
    public async Task SaveValueTypeSettingAsync(CreateUpdateValueTypeSettingDto input)
    {
        // Save settings for Customers
        await SaveValueTypeSettingsFromDtoAsync(
            typeof(Settings.ValueTypeSettings.Customers),
            input.CustomerSettings
        );

        // Save settings for Products
        await SaveValueTypeSettingsFromDtoAsync(
            typeof(Settings.ValueTypeSettings.Products),
            input.ProductSettings
        );

        // Save settings for Employees
        await SaveValueTypeSettingsFromDtoAsync(
            typeof(Settings.ValueTypeSettings.Employees),
            input.EmployeeSettings
        );

        // Save settings for Vehicles
        await SaveValueTypeSettingsFromDtoAsync(
            typeof(Settings.ValueTypeSettings.Vehicles),
            input.VehicleSettings
        );

        // Save settings for GiftCards
        await SaveValueTypeSettingsFromDtoAsync(
            typeof(Settings.ValueTypeSettings.GiftCards),
            input.GiftCardSettings
        );

        // Save settings for Orders
        await SaveValueTypeSettingsFromDtoAsync(
            typeof(Settings.ValueTypeSettings.Orders),
            input.OrderSettings
        );

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Settings,
            "Value Type Settings Updated"
        );
    }

    public async Task<ValueTypeSettingDto> GetValueTypeSettingAsync()
    {
        var tenantSettings = await _settingManager.GetAllForCurrentTenantAsync();
        var valueTypeSettings = new ValueTypeSettingDto();

        // Retrieve and map settings for Customers
        MapValueTypeSettingsToDto(
            typeof(Settings.ValueTypeSettings.Customers),
            valueTypeSettings.CustomerSettings,
            tenantSettings
        );

        // Retrieve and map settings for Products
        MapValueTypeSettingsToDto(
            typeof(Settings.ValueTypeSettings.Products),
            valueTypeSettings.ProductSettings,
            tenantSettings
        );

        // Retrieve and map settings for Employees
        MapValueTypeSettingsToDto(
            typeof(Settings.ValueTypeSettings.Employees),
            valueTypeSettings.EmployeeSettings,
            tenantSettings
        );

        // Retrieve and map settings for Vehicles
        MapValueTypeSettingsToDto(
            typeof(Settings.ValueTypeSettings.Vehicles),
            valueTypeSettings.VehicleSettings,
            tenantSettings
        );

        // Retrieve and map settings for GiftCards
        MapValueTypeSettingsToDto(
            typeof(Settings.ValueTypeSettings.GiftCards),
            valueTypeSettings.GiftCardSettings,
            tenantSettings
        );

        MapValueTypeSettingsToDto(
            typeof(Settings.ValueTypeSettings.Orders),
            valueTypeSettings.OrderSettings,
            tenantSettings
        );

        return valueTypeSettings;
    }

    public async Task<CustomerSettingsDto> GetCustomerValueTypeSettingAsync()
    {
        var tenantSettings = await _settingManager.GetAllForCurrentTenantAsync();
        var customerValueTypeDto = new CustomerSettingsDto();

        // Retrieve and map settings for Customers
        MapValueTypeSettingsToDto(
            typeof(Settings.ValueTypeSettings.Customers),
            customerValueTypeDto,
            tenantSettings
        );

        return customerValueTypeDto;
    }

    public async Task<ProductSettingsDto> GetProductValueTypeSettingAsync()
    {
        var tenantSettings = await _settingManager.GetAllForCurrentTenantAsync();
        var productValueTypeDto = new ProductSettingsDto();

        // Retrieve and map settings for Products
        MapValueTypeSettingsToDto(
            typeof(Settings.ValueTypeSettings.Products),
            productValueTypeDto,
            tenantSettings
        );

        return productValueTypeDto;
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

    public async Task<VehicleSettingsDto> GetVehicleValueTypeSettingAsync()
    {
        var tenantSettings = await _settingManager.GetAllForCurrentTenantAsync();
        var vehicleValueTypeDto = new VehicleSettingsDto();

        // Retrieve and map settings for Vehicles
        MapValueTypeSettingsToDto(
            typeof(Settings.ValueTypeSettings.Vehicles),
            vehicleValueTypeDto,
            tenantSettings
        );

        return vehicleValueTypeDto;
    }

    public async Task<GiftCardSettingsDto> GetGiftCardValueTypeSettingAsync()
    {
        var tenantSettings = await _settingManager.GetAllForCurrentTenantAsync();
        var giftCardValueTypeDto = new GiftCardSettingsDto();

        // Retrieve and map settings for GiftCards
        MapValueTypeSettingsToDto(
            typeof(Settings.ValueTypeSettings.GiftCards),
            giftCardValueTypeDto,
            tenantSettings
        );

        return giftCardValueTypeDto;
    }

    public async Task<OrderSettingsDto> GetOrderValueTypeSettingAsync()
    {
        var tenantSettings = await _settingManager.GetAllForCurrentTenantAsync();
        var orderValueTypeDto = new OrderSettingsDto();

        // Retrieve and map settings for Orders
        MapValueTypeSettingsToDto(
            typeof(Settings.ValueTypeSettings.Orders),
            orderValueTypeDto,
            tenantSettings
        );

        return orderValueTypeDto;
    }

    #endregion
}
