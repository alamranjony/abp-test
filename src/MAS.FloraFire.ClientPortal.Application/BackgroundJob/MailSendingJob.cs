using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Defaults;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.QueuedEmails;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Volo.Abp.BackgroundJobs;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Emailing;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Timing;

namespace MAS.FloraFire.ClientPortal.BackgroundJob;

public class MailSendingJob : AsyncBackgroundJob<MailSendingJobArgs>, ITransientDependency
{
    private readonly IQueuedEmailsAppService _queuedEmailsAppService;
    private readonly ILogger<MailSendingJob> _logger;
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;
    private readonly ICurrentTenant _currentTenant;
    private readonly IClock _clock;
    private readonly IEmailSender _emailSender;

    public MailSendingJob(
        IEmailSender emailSender,
        IQueuedEmailsAppService queuedEmailsAppService,
        ILogger<MailSendingJob> logger,
        IStringLocalizer<ClientPortalResource> stringLocalizer,
        ICurrentTenant currentTenant,
        IClock clock
    )
    {
        _emailSender = emailSender;
        _queuedEmailsAppService = queuedEmailsAppService;
        _logger = logger;
        _stringLocalizer = stringLocalizer;
        _currentTenant = currentTenant;
        _clock = clock;
    }

    public override async Task ExecuteAsync(MailSendingJobArgs args)
    {
        ArgumentNullException.ThrowIfNull(args.AdditionalEmailSendingArgs?.ExtraProperties);

        var queuedEmailIdObj = args.AdditionalEmailSendingArgs.ExtraProperties.GetValueOrDefault(
            QueuedEmailsDefaults.QueuedEmailIdKeyName
        );

        if (!Guid.TryParse(queuedEmailIdObj?.ToString(), out Guid queuedEmailId))
            throw new ArgumentNullException(
                _stringLocalizer["MailSendingBackgroundJob:InvalidEmailId"]
            );

        var queuedEmailDto =
            await GetQueuedEmailsToBeSentFilteredByIdAsync(queuedEmailId, args.TenantId)
            ?? throw new EntityNotFoundException(typeof(QueuedEmailDto), queuedEmailId);

        try
        {
            await _emailSender.SendAsync(
                queuedEmailDto.To,
                queuedEmailDto.Subject,
                queuedEmailDto.Body,
                additionalEmailSendingArgs: args.AdditionalEmailSendingArgs
            );

            queuedEmailDto.SentOnUtc = _clock.Now;
        }
        catch (Exception exc)
        {
            _logger.LogError(_stringLocalizer["EmailFailureMessage"], exc);
            throw new Exception();
        }
        finally
        {
            queuedEmailDto.SentTries += 1;
            var queuedEmail = new CreateUpdateQueuedEmailDto
            {
                From = queuedEmailDto.From,
                FromName = queuedEmailDto.FromName,
                To = queuedEmailDto.To,
                ToName = queuedEmailDto.ToName,
                Subject = queuedEmailDto.Subject,
                Body = queuedEmailDto.Body,
                DontSendBeforeDateUtc = queuedEmailDto.DontSendBeforeDateUtc,
                SentTries = queuedEmailDto.SentTries,
                SentOnUtc = queuedEmailDto.SentOnUtc,
            };
            using (_currentTenant.Change(args.TenantId))
            {
                await _queuedEmailsAppService.UpdateAsync(queuedEmailDto.Id, queuedEmail);
            }
        }
    }

    private async Task<QueuedEmailDto?> GetQueuedEmailsToBeSentFilteredByIdAsync(
        Guid queuedEmailId,
        Guid? tenantId
    )
    {
        using (_currentTenant.Change(tenantId))
        {
            return await _queuedEmailsAppService.GetQueuedEmailToBeSentFilteredByIdAsync(
                queuedEmailId
            );
        }
    }
}
