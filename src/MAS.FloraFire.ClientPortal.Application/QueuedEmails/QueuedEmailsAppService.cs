using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Defaults;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Data;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Emailing;

namespace MAS.FloraFire.ClientPortal.QueuedEmails;

public class QueuedEmailsAppService
    : CrudAppService<
        QueuedEmail,
        QueuedEmailDto,
        Guid,
        FilterPagedAndSortedResultRequestDto,
        CreateUpdateQueuedEmailDto
    >,
        IQueuedEmailsAppService
{
    private readonly IRepository<QueuedEmail, Guid> _repository;
    private readonly IEmailSender _emailSender;
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;

    public QueuedEmailsAppService(
        IRepository<QueuedEmail, Guid> repository,
        IEmailSender emailSender,
        IStringLocalizer<ClientPortalResource> stringLocalizer
    )
        : base(repository)
    {
        _repository = repository;
        _emailSender = emailSender;
        _stringLocalizer = stringLocalizer;

        GetPolicyName = ClientPortalPermissions.QueuedEmails.Default;
        GetListPolicyName = ClientPortalPermissions.QueuedEmails.Default;
    }

    public async Task<QueuedEmailDto?> GetQueuedEmailToBeSentFilteredByIdAsync(Guid queuedEmailId)
    {
        var query = await _repository.GetQueryableAsync();
        var filteredQueuedEmailDto = await query
            .Where(x =>
                x.Id == queuedEmailId
                && !x.SentOnUtc.HasValue
                && (!x.DontSendBeforeDateUtc.HasValue || x.DontSendBeforeDateUtc.Value <= Clock.Now)
                && x.SentTries < QueuedEmailsDefaults.MaxTryCount
            )
            .OrderByDescending(x => x.CreationTime)
            .Select(x => ObjectMapper.Map<QueuedEmail, QueuedEmailDto>(x))
            .FirstOrDefaultAsync();

        return filteredQueuedEmailDto;
    }

    public override async Task<PagedResultDto<QueuedEmailDto>> GetListAsync(
        FilterPagedAndSortedResultRequestDto input
    )
    {
        await CheckGetListPolicyAsync();

        var query = await _repository.GetQueryableAsync();

        if (!string.IsNullOrEmpty(input.Filter))
        {
            query = query.Where(x => x.From.Contains(input.Filter) || x.To.Contains(input.Filter));
        }

        var totalCount = await query.CountAsync();
        query =
            input.Sorting != null
                ? query.OrderBy(input.Sorting)
                : query.OrderByDescending(x => x.CreationTime);

        var items = await query.PageBy(input.SkipCount, input.MaxResultCount).ToListAsync();

        return new PagedResultDto<QueuedEmailDto>(
            totalCount,
            ObjectMapper.Map<List<QueuedEmail>, List<QueuedEmailDto>>(items)
        );
    }

    public async Task ResendQueuedEmail(Guid queuedEmailId)
    {
        var queuedEmail =
            await GetEntityByIdAsync(queuedEmailId)
            ?? throw new EntityNotFoundException(
                _stringLocalizer["QueuedEmails:EmailNotFoundException"]
            );

        queuedEmail.SentTries = 0;
        queuedEmail.SentOnUtc = null;
        await _repository.UpdateAsync(queuedEmail);

        var additionalEmailSendingArgs = new AdditionalEmailSendingArgs();
        additionalEmailSendingArgs.ExtraProperties = new ExtraPropertyDictionary
        {
            { QueuedEmailsDefaults.QueuedEmailIdKeyName, queuedEmail.Id },
        };

        await _emailSender.QueueAsync(
            queuedEmail.To,
            queuedEmail.Subject,
            queuedEmail.Body,
            additionalEmailSendingArgs: additionalEmailSendingArgs
        );
    }
}
