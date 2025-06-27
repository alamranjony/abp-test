using System;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Shared;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.QueuedEmails;

public interface IQueuedEmailsAppService
    : ICrudAppService<
        QueuedEmailDto,
        Guid,
        FilterPagedAndSortedResultRequestDto,
        CreateUpdateQueuedEmailDto
    >
{
    Task<QueuedEmailDto?> GetQueuedEmailToBeSentFilteredByIdAsync(Guid queuedEmailId);
}
