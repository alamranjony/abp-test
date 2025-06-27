using MAS.FloraFire.ClientPortal.Localization;
using Volo.Abp.Localization;
using Volo.Abp.Settings;

namespace MAS.FloraFire.ClientPortal.Settings;

public class EmployeeSettingDefinitionProvider : ClientPortalSettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        SettingDefinition[] definitions =
        [
            new SettingDefinition(
                EmployeeSettings.AutoCheckOut,
                displayName: L("DisplayName:ClientPortal.EmployeeSettings.AuthCheckOut")
            ),
            new SettingDefinition(
                EmployeeSettings.AutoLogOff,
                displayName: L("DisplayName:ClientPortal.EmployeeSettings.AutoLogOff")
            ),
            new SettingDefinition(
                EmployeeSettings.ClockType,
                displayName: L("DisplayName:ClientPortal.EmployeeSettings.ClockType")
            ),
            new SettingDefinition(
                EmployeeSettings.DailyOvertimeThreshold,
                displayName: L("DisplayName:ClientPortal.EmployeeSettings.DailyOvertimeThreshold")
            ),
            new SettingDefinition(
                EmployeeSettings.WeeklyOvertimeThreshold,
                displayName: L("DisplayName:ClientPortal.EmployeeSettings.WeeklyOvertimeThreshold")
            ),
            new SettingDefinition(
                EmployeeSettings.FirstPayrollOfYear,
                displayName: L("DisplayName:ClientPortal.EmployeeSettings.FirstPayrollOfYear")
            ),
            new SettingDefinition(
                EmployeeSettings.PayrollFrequency,
                displayName: L("DisplayName:ClientPortal.EmployeeSettings.PayrollFrequency")
            ),
            new SettingDefinition(EmployeeSettings.TenantId),
        ];

        context.Add(definitions);
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<ClientPortalResource>(name);
    }
}
