using Volo.Abp.Settings;

namespace MAS.FloraFire.ClientPortal.Settings;

public class CreditCardSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        SettingDefinition[] definitions =
        [
            new(CreditCardSettings.PublicKey),
            new(CreditCardSettings.SecretKey),
            new(CreditCardSettings.DeveloperId),
            new(CreditCardSettings.VersionNumber),
            new(CreditCardSettings.ServiceUrl),
        ];

        context.Add(definitions);
    }
}
