using System;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Logs;
using MAS.FloraFire.ClientPortal.Permissions;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.Security.Encryption;
using Volo.Abp.SettingManagement;
using Volo.Abp.Settings;

namespace MAS.FloraFire.ClientPortal.TwilioSmsSettings;

public class TwilioSmsSettingAppService : ClientPortalAppService, ITwilioSmsSettingAppService
{
    #region Fields

    private readonly ISettingManager _settingManager;
    private readonly IStringEncryptionService _encryptionService;
    private readonly IAuditLogAppService _auditLogAppService;

    #endregion

    #region Ctor

    public TwilioSmsSettingAppService(
        ISettingManager settingManager,
        IStringEncryptionService encryptionService,
        IAuditLogAppService auditLogAppService
    )
    {
        _settingManager = settingManager;
        _encryptionService = encryptionService;
        _auditLogAppService = auditLogAppService;
    }

    #endregion

    #region Utilities

    private async Task<TwilioSmsSettingDto> PopulateTwilioSmsSettingsAsync(bool fetchGlobal)
    {
        var twilioSmsSettings = new TwilioSmsSettingDto();
        var dtoProperties = typeof(TwilioSmsSettingDto).GetProperties();
        var settingFields = typeof(Settings.TwilioSmsSettings).GetFields();

        var settingsDictionary = settingFields
            .Where(field => field.FieldType == typeof(string))
            .ToDictionary(field => field.Name, field => field.GetValue(null) as string);

        var settings = fetchGlobal ? await _settingManager.GetAllForCurrentTenantAsync() : null;

        foreach (var property in dtoProperties)
        {
            if (!settingsDictionary.TryGetValue(property.Name, out var settingName))
                continue;

            var setting = fetchGlobal
                ? settings?.Find(e => e.Name == settingName)?.Value
                : await _settingManager.GetOrNullAsync(
                    settingName,
                    TenantSettingValueProvider.ProviderName,
                    null
                );

            if (setting == null)
                continue;

            var propertyValue =
                property.Name != nameof(TwilioSmsSettingDto.FromPhoneNumber)
                    ? _encryptionService.Decrypt(setting)
                    : setting;

            property.SetValue(
                twilioSmsSettings,
                Convert.ChangeType(propertyValue, property.PropertyType)
            );
        }

        return twilioSmsSettings;
    }

    #endregion

    #region Methods

    [Authorize(ClientPortalPermissions.CreditCardSettings.Default)]
    public async Task<TwilioSmsSettingDto> GetTwilioSmsSettingsAsync()
    {
        return await PopulateTwilioSmsSettingsAsync(fetchGlobal: false);
    }

    [Authorize(ClientPortalPermissions.CreditCardSettings.Default)]
    public async Task SaveTwilioSmsSettingsAsync(CreateUpdateTwilioSmsSettingDto input)
    {
        var dtoProperties = typeof(CreateUpdateTwilioSmsSettingDto).GetProperties();
        var settingFields = typeof(Settings.TwilioSmsSettings).GetFields();
        var settingsDictionary = settingFields
            .Where(field => field.FieldType == typeof(string))
            .ToDictionary(field => field.Name, field => field.GetValue(null) as string);

        foreach (var property in dtoProperties)
        {
            if (!settingsDictionary.TryGetValue(property.Name, out var settingName))
                continue;

            var propertyValue = property.GetValue(input)?.ToString();
            if (propertyValue == null)
                continue;

            if (property.Name != nameof(CreateUpdateTwilioSmsSettingDto.FromPhoneNumber))
                propertyValue = _encryptionService.Encrypt(propertyValue);

            await _settingManager.SetForCurrentTenantAsync(settingName, propertyValue);
        }

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Settings,
            "Sms Settings Updated"
        );
    }

    public async Task<TwilioSmsSettingDto> GetGlobalTwilioSmsSettingsAsync()
    {
        var twilioSmsSettings = await GetTwilioSmsSettingsAsync();

        if (
            twilioSmsSettings.AccountSID == null
            || twilioSmsSettings.AuthToken == null
            || twilioSmsSettings.FromPhoneNumber == null
        )
            return await PopulateTwilioSmsSettingsAsync(fetchGlobal: true);

        return twilioSmsSettings;
    }

    #endregion
}
