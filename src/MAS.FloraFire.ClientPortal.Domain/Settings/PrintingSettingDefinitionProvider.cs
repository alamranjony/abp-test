using MAS.FloraFire.ClientPortal.Localization;
using Volo.Abp.Localization;
using Volo.Abp.Settings;

namespace MAS.FloraFire.ClientPortal.Settings;

public class PrintingSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        SettingDefinition[] settingDefinitions =
        [
            new(
                PrintingSettings.IsAutoPrintForReviewOrder,
                "false",
                L("DisplayName:ClientPortal.PrintingSettings.IsAutoPrintForReviewOrder"),
                L("Description:ClientPortal.PrintingSettings.IsAutoPrintForReviewOrder")
            ),
            new(
                PrintingSettings.IsPrintCardMessageWithOrderCopy,
                "false",
                L("DisplayName:ClientPortal.PrintingSettings.IsPrintCardMessageWithOrderCopy"),
                L("Description:ClientPortal.PrintingSettings.IsPrintCardMessageWithOrderCopy")
            ),
        ];

        context.Add(settingDefinitions);
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<ClientPortalResource>(name);
    }
}
