using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Logs;
using MAS.FloraFire.ClientPortal.Permissions;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.FeatureManagement;
using Volo.Abp.Security.Encryption;
using Volo.Abp.SettingManagement;

namespace MAS.FloraFire.ClientPortal.CorporateSettings;

public class CorporateSettingAppService : ClientPortalAppService, ICorporateSettingAppService
{
    #region Fields

    private readonly ISettingManager _settingManager;
    private readonly IAuditLogAppService _auditLogAppService;
    private readonly IStringEncryptionService _stringEncryptionService;
    private readonly IFeatureManager _featureManager;

    #endregion

    #region Ctor

    public CorporateSettingAppService(
        ISettingManager settingManager,
        IAuditLogAppService auditLogAppService,
        IStringEncryptionService stringEncryptionService,
        IFeatureManager featureManager
    )
    {
        _settingManager = settingManager;
        _auditLogAppService = auditLogAppService;
        _stringEncryptionService = stringEncryptionService;
        _featureManager = featureManager;
    }

    #endregion

    #region Methods

    [Authorize(ClientPortalPermissions.CorporateSettings.Default)]
    public async Task SaveCorporateSettingAsync(CreateUpdateCorporateSettingDto input)
    {
        var corporateSettingDtoType = typeof(CreateUpdateCorporateSettingDto);
        var corporateSettingsType = typeof(Settings.CorporateSettings);

        foreach (var property in corporateSettingDtoType.GetProperties())
        {
            var fieldName = property.Name;
            var settingName = corporateSettingsType.GetField(fieldName)?.GetValue(null) as string;
            if (settingName == null)
            {
                continue;
            }

            string? propertyValue = string.Empty;
            if (
                property.PropertyType.IsGenericType
                && typeof(IEnumerable<Guid>).IsAssignableFrom(
                    property.PropertyType.GetGenericTypeDefinition().MakeGenericType(typeof(Guid))
                )
            )
            {
                var collectionValue = property.GetValue(input) as IEnumerable<Guid>;
                propertyValue =
                    collectionValue != null ? string.Join(",", collectionValue) : string.Empty;
            }
            else
            {
                propertyValue = property.GetValue(input)?.ToString();

                if (
                    fieldName == nameof(CreateUpdateCorporateSettingDto.PrintNodeApiKey)
                    && propertyValue != null
                )
                {
                    propertyValue = _stringEncryptionService.Encrypt(propertyValue);
                }
            }
            await _settingManager.SetForCurrentTenantAsync(settingName, propertyValue);
        }

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Settings,
            "Corporate Settings Updated"
        );
    }

    public async Task<CorporateSettingDto> GetCorporateSettingAsync()
    {
        var tenantSettings = await _settingManager.GetAllForCurrentTenantAsync();
        var corporateSettings = new CorporateSettingDto();
        var corporateSettingsType = typeof(CorporateSettingDto);
        var corporateSettingsFieldType = typeof(Settings.CorporateSettings);

        foreach (var property in corporateSettingsType.GetProperties())
        {
            var fieldName = property.Name;
            var settingName =
                corporateSettingsFieldType.GetField(fieldName)?.GetValue(null) as string;
            var setting = tenantSettings.FirstOrDefault(ts => ts.Name == settingName);
            if (setting is null)
                continue;

            object? convertedValue;

            if (
                property.PropertyType.IsGenericType
                && typeof(IEnumerable<Guid>).IsAssignableFrom(
                    property.PropertyType.GetGenericTypeDefinition().MakeGenericType(typeof(Guid))
                )
            )
            {
                var listType = property.PropertyType.GetGenericArguments()[0];
                var values =
                    setting
                        .Value?.ToString()
                        ?.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    ?? Array.Empty<string>();

                var list = (IList?)
                    Activator.CreateInstance(typeof(List<>).MakeGenericType(listType));

                foreach (var value in values)
                {
                    var convertedItem = listType switch
                    {
                        Type t when t == typeof(Guid) => Guid.TryParse(value, out var guidValue)
                            ? guidValue
                            : Guid.Empty,
                        Type t when t.IsEnum => Enum.IsDefined(t, value)
                            ? Enum.Parse(t, value)
                            : null,
                        _ => Convert.ChangeType(value, listType),
                    };

                    if (convertedItem != null)
                    {
                        list?.Add(convertedItem);
                    }
                }

                convertedValue = list;
            }
            else
            {
                if (
                    fieldName == nameof(CorporateSettingDto.PrintNodeApiKey)
                    && !string.IsNullOrEmpty(setting.Value)
                )
                {
                    setting.Value = _stringEncryptionService.Decrypt(setting.Value);
                }

                convertedValue = property.PropertyType switch
                {
                    Type t when t == typeof(Guid) || t == typeof(Guid?) => Guid.TryParse(
                        setting.Value?.ToString(),
                        out var guidValue
                    )
                        ? guidValue
                        : Guid.Empty,

                    Type t when t.IsEnum => !string.IsNullOrEmpty(setting.Value)
                    && Enum.IsDefined(t, setting.Value)
                        ? Enum.Parse(t, setting.Value.ToString())
                        : Enum.GetValues(t).GetValue(0),

                    _ => Convert.ChangeType(setting.Value, property.PropertyType),
                };
            }

            property.SetValue(corporateSettings, convertedValue);
        }

        return corporateSettings;
    }

    public async Task<Guid> GetCorporateCountrySettingAsync()
    {
        var settingValue = await _settingManager.GetOrNullForCurrentTenantAsync(
            Settings.CorporateSettings.CountryId
        );

        return Guid.TryParse(settingValue, out Guid countryId) ? countryId : Guid.Empty;
    }

    public async Task<InventoryTrackingType> GetInventoryTrackingLevelSettingAsync()
    {
        var settingValue = await _settingManager.GetOrNullForCurrentTenantAsync(
            Settings.CorporateSettings.InventoryTrackingType
        );

        if (!Enum.TryParse<InventoryTrackingType>(settingValue, out var inventoryTrackingType))
            throw new ArgumentException(
                $"Invalid value '{settingValue}' for InventoryTrackingType setting."
            );

        return inventoryTrackingType;
    }

    public async Task<int> GetOrderCutOffTimeAsync()
    {
        var settingValue = await _settingManager.GetOrNullForCurrentTenantAsync(
            Settings.CorporateSettings.CutOffTime
        );

        return Convert.ToInt32(settingValue);
    }

    public async Task<bool> IsDesignModuleActiveAsync()
    {
        if (CurrentTenant.Id == null)
            return true;

        var feature = await _featureManager.GetOrNullForTenantAsync(
            "FF.DesignerWorkFlow",
            CurrentTenant.Id.Value
        );

        return feature == "True";
    }

    public async Task<int> GetHotOrderThresholdValueAsync()
    {
        var settingValue = await _settingManager.GetOrNullForCurrentTenantAsync(
            Settings.CorporateSettings.HotOrderThresholdInHour
        );

        return Convert.ToInt32(settingValue);
    }

    #endregion
}
