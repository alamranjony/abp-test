using System.Collections.Generic;

namespace MAS.FloraFire.ClientPortal.Messages;

public interface IMessageTokenProvider
{
    IEnumerable<string> GetListOfAllowedTokensAsync(IEnumerable<string>? tokenGroups = null);
    IEnumerable<string> GetTokenGroups(MessageTemplateDto messageTemplateDto);
}
