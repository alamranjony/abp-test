using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.QueuedEmails;
using Microsoft.Extensions.Localization;
using Volo.Abp;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.SettingManagement;

namespace MAS.FloraFire.ClientPortal.Messages;

public class WorkflowMessageService : IWorkflowMessageService, ITransientDependency
{
    private readonly IRepository<QueuedEmail, Guid> _queuedEmailRepository;
    private readonly IMessageTemplateAppService _messageTemplateService;
    private readonly ITokenizer _tokenizer;
    private readonly ISettingManager _settingManager;
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;

    public WorkflowMessageService(
        IRepository<QueuedEmail, Guid> queuedEmailRepository,
        IMessageTemplateAppService messageTemplateService,
        ITokenizer tokenizer,
        ISettingManager settingManager,
        IStringLocalizer<ClientPortalResource> stringLocalizer
    )
    {
        _queuedEmailRepository = queuedEmailRepository;
        _messageTemplateService = messageTemplateService;
        _tokenizer = tokenizer;
        _settingManager = settingManager;
        _stringLocalizer = stringLocalizer;
    }

    public virtual async Task<Guid> SendTestEmailAsync(
        Guid messageTemplateId,
        string sendToEmail,
        List<Token> tokens
    )
    {
        var messageTemplate =
            await _messageTemplateService.GetAsync(messageTemplateId)
            ?? throw new UserFriendlyException(_stringLocalizer["MessageTemplate:NotFoundException"]);

        messageTemplate.DelayBeforeSend = null;

        return await SendNotificationAsync(messageTemplate, tokens, sendToEmail, null);
    }

    public virtual async Task<Guid> SendNotificationAsync(
        MessageTemplateDto messageTemplateDto,
        IList<Token> tokens,
        string toEmailAddress,
        string? toName,
        string? fromEmail = null,
        string? fromName = null
    )
    {
        ArgumentNullException.ThrowIfNull(messageTemplateDto);

        var subject = messageTemplateDto.Subject;
        var body = messageTemplateDto.Body;

        var subjectReplaced = _tokenizer.Replace(subject, tokens, false);
        var bodyReplaced = _tokenizer.Replace(body, tokens, true);

        var queuedEmail = new QueuedEmail
        {
            From =
                await _settingManager.GetOrNullForCurrentTenantAsync(
                    Settings.TenantEmailSettings.DefaultFromAddress
                )
                ?? throw new UserFriendlyException(_stringLocalizer["QueuedEmails:EmailNotValid"]),
            FromName = await _settingManager.GetOrNullForCurrentTenantAsync(
                Settings.TenantEmailSettings.DefaultFromDisplayName
            ),
            To = toEmailAddress,
            Subject = subjectReplaced,
            Body = bodyReplaced,
        };

        await _queuedEmailRepository.InsertAsync(queuedEmail, true);

        return queuedEmail.Id;
    }
}
