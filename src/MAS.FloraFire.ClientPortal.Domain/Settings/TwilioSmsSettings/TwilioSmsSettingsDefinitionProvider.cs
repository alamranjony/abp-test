using MAS.FloraFire.ClientPortal.Localization;
using Volo.Abp.Localization;
using Volo.Abp.Settings;

namespace MAS.FloraFire.ClientPortal.Settings
{
    public class TwilioSmsSettingsDefinitionProvider : SettingDefinitionProvider
    {
        public override void Define(ISettingDefinitionContext context)
        {
            SettingDefinition[] definitions =
            [
                new(
                    TwilioSmsSettings.AccountSID,
                    defaultValue: null,
                    displayName: L("DisplayName:ClientPortal.TwilioSmsSettings.AccountSID"),
                    description: L("Description:ClientPortal.TwilioSmsSettings.AccountSID")
                ),
                new(
                    TwilioSmsSettings.AuthToken,
                    defaultValue: null,
                    displayName: L("DisplayName:ClientPortal.TwilioSmsSettings.AuthToken"),
                    description: L("Description:ClientPortal.TwilioSmsSettings.AuthToken")
                ),
                new(
                    TwilioSmsSettings.FromPhoneNumber,
                    defaultValue: null,
                    displayName: L("DisplayName:ClientPortal.TwilioSmsSettings.FromPhoneNumber"),
                    description: L("Description:ClientPortal.TwilioSmsSettings.FromPhoneNumber")
                ),
            ];

            context.Add(definitions);
        }

        private static LocalizableString L(string name)
        {
            return LocalizableString.Create<ClientPortalResource>(name);
        }
    }
}
