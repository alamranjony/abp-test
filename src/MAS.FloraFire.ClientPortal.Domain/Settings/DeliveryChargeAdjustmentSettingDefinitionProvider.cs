using MAS.FloraFire.ClientPortal.Localization;
using Volo.Abp.Localization;
using Volo.Abp.Settings;

namespace MAS.FloraFire.ClientPortal.Settings;

public class DeliveryChargeAdjustmentSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        SettingDefinition[] definitions =
        [
            new SettingDefinition(
                DeliveryChargeAdjustmentSettings.PriceAdjustment,
                defaultValue: "0",
                displayName: L(
                    "DisplayName:ClientPortal.DeliveryChargeAdjustmentSettings.PriceAdjustment"
                ),
                description: L(
                    "Description:ClientPortal.DeliveryChargeAdjustmentSettings.PriceAdjustment"
                )
            ),
            new SettingDefinition(
                DeliveryChargeAdjustmentSettings.IsEnabled,
                defaultValue: "false",
                displayName: L("DisplayName:ClientPortal.DeliveryChargeAdjustmentSettings.IsEnabled"),
                description: L("Description:ClientPortal.DeliveryChargeAdjustmentSettings.IsEnabled")
            ),
            new SettingDefinition(
                DeliveryChargeAdjustmentSettings.StartDate,
                defaultValue: null,
                displayName: L("DisplayName:ClientPortal.DeliveryChargeAdjustmentSettings.StartDate"),
                description: L("Description:ClientPortal.DeliveryChargeAdjustmentSettings.StartDate")
            ),
            new SettingDefinition(
                DeliveryChargeAdjustmentSettings.EndDate,
                defaultValue: null,
                displayName: L("DisplayName:ClientPortal.DeliveryChargeAdjustmentSettings.EndDate"),
                description: L("Description:ClientPortal.DeliveryChargeAdjustmentSettings.EndDate")
            ),
            new SettingDefinition(
                DeliveryChargeAdjustmentSettings.IsIncreaseNow,
                defaultValue: "false",
                displayName: L(
                    "DisplayName:ClientPortal.DeliveryChargeAdjustmentSettings.IsIncreaseNow"
                ),
                description: L(
                    "Description:ClientPortal.DeliveryChargeAdjustmentSettings.IsIncreaseNow"
                )
            ),
        ];

        context.Add(definitions);
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<ClientPortalResource>(name);
    }
}
