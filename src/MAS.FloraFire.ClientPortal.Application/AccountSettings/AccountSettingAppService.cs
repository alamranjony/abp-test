using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Ecom;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Logs;
using MAS.FloraFire.ClientPortal.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Localization;
using Volo.Abp;
using Volo.Abp.MultiTenancy;
using Volo.Abp.SettingManagement;

namespace MAS.FloraFire.ClientPortal.AccountSettings;

[Authorize(ClientPortalPermissions.AccountSettings.Default)]
public class AccountSettingAppService : ClientPortalAppService, IAccountSettingAppService
{
    #region Fields

    private readonly ISettingManager _settingManager;
    private readonly IAuditLogAppService _auditLogAppService;
    private readonly EcomAppService _ecomAppService;
    private readonly ICurrentTenant _currentTenant;
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;

    #endregion

    #region Ctor

    public AccountSettingAppService(
        ISettingManager settingManager,
        IAuditLogAppService auditLogAppService,
        EcomAppService ecomAppService,
        ICurrentTenant currentTenant,
        IStringLocalizer<ClientPortalResource> stringLocalizer
    )
    {
        _settingManager = settingManager;
        _auditLogAppService = auditLogAppService;
        _ecomAppService = ecomAppService;
        _currentTenant = currentTenant;
        _stringLocalizer = stringLocalizer;
    }

    #endregion

    #region Methods

    public async Task SaveAccountSettingAsync(CreateUpdateAccountSettingDto input)
    {
        input.NoteAndHistories +=
            DateTime.UtcNow.ToString(CultureInfo.InvariantCulture)
            + " "
            + input.AccountHolder
            + " "
            + input.NoteAndHistory
            + "\n";
        input.NoteAndHistory = "";
        var accountSettingDtoType = typeof(CreateUpdateAccountSettingDto);
        var accountSettingsType = typeof(Settings.AccountSettings);

        foreach (var property in accountSettingDtoType.GetProperties())
        {
            var fieldName = property.Name;
            var settingName = accountSettingsType.GetField(fieldName)?.GetValue(null) as string;
            if (settingName == null)
            {
                continue;
            }

            var propertyValue = property.GetValue(input)?.ToString();
            await _settingManager.SetForCurrentTenantAsync(settingName, propertyValue);
        }

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Settings,
            "Account Settings Updated"
        );
    }

    public async Task<AccountSettingDto> GetAccountSettingAsync()
    {
        if (_currentTenant.Id is null)
        {
            throw new UserFriendlyException(
                _stringLocalizer.GetString("AccountSettings:CannotNavigate").Value
            );
        }

        var accountSettingDto = await _ecomAppService.GetCurrentTenantAccountSettingsAsync();

        var tenantSettings = await _settingManager.GetAllForCurrentTenantAsync();
        var accountSettingsType = typeof(AccountSettingDto);
        var accountSettingsFieldType = typeof(Settings.AccountSettings);

        foreach (var property in accountSettingsType.GetProperties())
        {
            var fieldName = property.Name;
            var settingName =
                accountSettingsFieldType.GetField(fieldName)?.GetValue(null) as string;
            var setting = tenantSettings.FirstOrDefault(ts => ts.Name == settingName);
            if (setting == null)
            {
                continue;
            }

            var convertedValue = Convert.ChangeType(setting.Value, property.PropertyType);
            property.SetValue(accountSettingDto, convertedValue);
        }

        return accountSettingDto;
    }

    #endregion
}
