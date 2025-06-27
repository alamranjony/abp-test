using System;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Logs;
using MAS.FloraFire.ClientPortal.Permissions;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.Security.Encryption;
using Volo.Abp.SettingManagement;

namespace MAS.FloraFire.ClientPortal.CreditCardSettings;

public class CreditCardSettingAppService : ClientPortalAppService, ICreditCardSettingAppService
{
    #region Fields

    private readonly ISettingManager _settingManager;
    private readonly IStringEncryptionService _stringEncryptionService;
    private readonly IAuditLogAppService _auditLogAppService;

    #endregion

    #region Ctor

    public CreditCardSettingAppService(
        ISettingManager settingManager,
        IStringEncryptionService stringEncryptionService,
        IAuditLogAppService auditLogAppService
    )
    {
        _settingManager = settingManager;
        _stringEncryptionService = stringEncryptionService;
        _auditLogAppService = auditLogAppService;
    }

    #endregion

    #region Methods

    [Authorize(ClientPortalPermissions.CreditCardSettings.Default)]
    public async Task<CreditCardSettingDto> GetCreditCardSettingAsync()
    {
        var settings = await _settingManager.GetAllForCurrentTenantAsync();
        var creditCardSettings = new CreditCardSettingDto();
        var creditCardSettingDtoType = typeof(CreditCardSettingDto);
        var creditCardSettingType = typeof(Settings.CreditCardSettings);

        foreach (var property in creditCardSettingDtoType.GetProperties())
        {
            var propertyName = property.Name;
            var settingName =
                creditCardSettingType.GetField(propertyName)?.GetValue(null) as string;
            var setting = settings.Find(e => e.Name == settingName);

            if (setting == null)
                continue;

            if (
                propertyName == nameof(CreditCardSettingDto.SecretKey)
                || propertyName == nameof(CreditCardSettingDto.PublicKey)
            )
                setting.Value = _stringEncryptionService.Decrypt(setting.Value);

            var convertedValue = Convert.ChangeType(setting.Value, property.PropertyType);
            property.SetValue(creditCardSettings, convertedValue);
        }
        return creditCardSettings;
    }

    [Authorize(ClientPortalPermissions.CreditCardSettings.Default)]
    public async Task SaveCreditCardSettingAsync(CreateUpdateCreditCardSettingDto input)
    {
        var creditCardSettingDtoType = typeof(CreateUpdateCreditCardSettingDto);
        var creditCardSettingType = typeof(Settings.CreditCardSettings);

        foreach (var property in creditCardSettingDtoType.GetProperties())
        {
            var propertyName = property.Name;

            if (
                creditCardSettingType.GetField(propertyName)?.GetValue(null)
                is not string settingName
            )
                continue;

            var propertyValue = property.GetValue(input)?.ToString();

            if (
                propertyName == nameof(CreditCardSettingDto.SecretKey)
                || propertyName == nameof(CreditCardSettingDto.PublicKey)
            )
                propertyValue = _stringEncryptionService.Encrypt(propertyValue);

            await _settingManager.SetForCurrentTenantAsync(settingName, propertyValue);
        }

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Settings,
            "Credit Card Settings Updated"
        );
    }

    #endregion
}
