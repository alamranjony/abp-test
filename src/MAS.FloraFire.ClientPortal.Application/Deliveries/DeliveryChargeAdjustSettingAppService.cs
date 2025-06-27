using System;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Logs;
using MAS.FloraFire.ClientPortal.Permissions;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.Application.Services;
using Volo.Abp.SettingManagement;

namespace MAS.FloraFire.ClientPortal.Deliveries;

public class DeliveryChargeAdjustmentSettingAppService
    : ApplicationService,
        IDeliveryChargeAdjustmentSettingAppService
{
    #region Fields

    private readonly ISettingManager _settingManager;
    private readonly IAuditLogAppService _auditLogAppService;

    #endregion

    #region Ctor

    public DeliveryChargeAdjustmentSettingAppService(
        ISettingManager settingManager,
        IAuditLogAppService auditLogAppService
    )
    {
        _settingManager = settingManager;
        _auditLogAppService = auditLogAppService;
    }

    #endregion

    #region Methods

    [Authorize(ClientPortalPermissions.DeliveryChargeAdjustmentSettings.Default)]
    public async Task SaveDeliveryChargeAdjustmentSettingAsync(
        DeliveryChargeAdjustmentSettingDto input
    )
    {
        var dtoProperties = typeof(DeliveryChargeAdjustmentSettingDto).GetProperties();
        var settingsDictionary = typeof(Settings.DeliveryChargeAdjustmentSettings)
            .GetFields()
            .Where(field => field.FieldType == typeof(string))
            .ToDictionary(field => field.Name, field => field.GetValue(null) as string);

        foreach (var property in dtoProperties)
        {
            if (settingsDictionary.TryGetValue(property.Name, out var settingName))
            {
                await _settingManager.SetForCurrentTenantAsync(
                    settingName,
                    property.GetValue(input)?.ToString()
                );
            }
        }

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Delivery,
            "Delivery Charge Settings Updated"
        );
    }

    [CustomAuthorize(
        ClientPortalPermissions.DeliveryChargeAdjustmentSettings.Default,
        ClientPortalPermissions.Orders.CreateAndEdit
    )]
    public async Task<DeliveryChargeAdjustmentSettingDto> GetDeliveryChargeAdjustmentSettingAsync()
    {
        var settings = (await _settingManager.GetAllForCurrentTenantAsync()).ToDictionary(e =>
            e.Name
        );
        var setting = new DeliveryChargeAdjustmentSettingDto();
        var dtoProperties = typeof(DeliveryChargeAdjustmentSettingDto).GetProperties();
        var settingFieldsDictionary = typeof(Settings.DeliveryChargeAdjustmentSettings)
            .GetFields()
            .Where(field => field.FieldType == typeof(string))
            .ToDictionary(field => field.Name, field => field.GetValue(null) as string);

        foreach (var property in dtoProperties)
        {
            if (
                settingFieldsDictionary.TryGetValue(property.Name, out var settingName)
                && settings.TryGetValue(settingName!, out var settingValue)
            )
            {
                var convertedValue = Convert.ChangeType(settingValue.Value, property.PropertyType);
                property.SetValue(setting, convertedValue);
            }
        }

        return setting;
    }

    #endregion
}
