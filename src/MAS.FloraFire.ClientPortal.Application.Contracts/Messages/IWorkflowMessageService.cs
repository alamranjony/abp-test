using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MAS.FloraFire.ClientPortal.Messages;

public partial interface IWorkflowMessageService
{
    Task<Guid> SendTestEmailAsync(Guid messageTemplateId, string sendToEmail, List<Token> tokens);
    Task<Guid> SendNotificationAsync(
        MessageTemplateDto messageTemplateDto,
        IList<Token> tokens,
        string toEmailAddress,
        string? toName,
        string? fromEmail = null,
        string? fromName = null
    );
}
