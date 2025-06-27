using Volo.Abp.Settings;

namespace MAS.FloraFire.ClientPortal.Settings;

public class AccountSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        SettingDefinition[] definitions = [new(AccountSettings.NoteAndHistories)];

        context.Add(definitions);
    }
}
