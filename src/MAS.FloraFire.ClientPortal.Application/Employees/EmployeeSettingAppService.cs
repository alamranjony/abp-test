using System;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Logs;
using MAS.FloraFire.ClientPortal.Permissions;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.Application.Services;
using Volo.Abp.SettingManagement;

namespace MAS.FloraFire.ClientPortal.Employees;

public class EmployeeSettingAppService : ApplicationService, IEmployeeSettingAppService
{
    #region Fields

    private readonly ISettingManager _settingManager;
    private readonly IAuditLogAppService _auditLogAppService;

    #endregion

    #region Ctor

    public EmployeeSettingAppService(
        ISettingManager settingManager,
        IAuditLogAppService auditLogAppService
    )
    {
        _settingManager = settingManager;
        _auditLogAppService = auditLogAppService;
    }

    #endregion

    #region Methods

    [CustomAuthorize(
        ClientPortalPermissions.EmployeeSettings.Default,
        ClientPortalPermissions.Payrolls.Default
    )]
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

    [Authorize(ClientPortalPermissions.EmployeeSettings.Default)]
    public async Task SaveEmployeeSettingAsync(EmployeeSettingDto input)
    {
        var dtoType = typeof(EmployeeSettingDto);
        var settingType = typeof(Settings.EmployeeSettings);
        foreach (var property in dtoType.GetProperties())
        {
            var propertyName = property.Name;

            if (settingType.GetField(propertyName)?.GetValue(null) is not string settingName)
            {
                continue;
            }

            var propertyValue = property.GetValue(input);
            if (property.PropertyType.IsEnum)
            {
                propertyValue = Convert.ToInt32(propertyValue);
            }
            await _settingManager.SetForCurrentTenantAsync(settingName, propertyValue?.ToString());
        }

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Settings,
            "Employee Settings Updated"
        );
    }

    #endregion
}
