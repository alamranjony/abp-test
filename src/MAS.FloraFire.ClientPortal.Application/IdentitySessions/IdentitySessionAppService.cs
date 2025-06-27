using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;

namespace MAS.FloraFire.ClientPortal.IdentitySessions;

public class IdentitySessionAppService
    : CrudAppService<IdentitySession, IdentitySessionDto, Guid, PagedAndSortedResultRequestDto>,
        IIdentitySessionAppService
{
    private readonly IIdentitySessionManager _identitySessionManager;

    public IdentitySessionAppService(
        IRepository<IdentitySession, Guid> repository,
        IIdentitySessionManager identitySessionManager
    )
        : base(repository)
    {
        _identitySessionManager = identitySessionManager;
    }

    public async Task ResetUserSessionAsync(Guid userId)
    {
        await _identitySessionManager.ResetUserSessionAsync(userId);
    }
}
