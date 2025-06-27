using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Defaults;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;
using Volo.Abp.Timing;
using Volo.Abp.Uow;

namespace MAS.FloraFire.ClientPortal.IdentitySessions;

[ExposeServices(typeof(IIdentitySessionManager))]
public class IdentitySessionManager : IIdentitySessionManager, ITransientDependency
{
    private readonly IRepository<IdentitySession, Guid> _repository;
    private readonly IClock _clock;

    public IdentitySessionManager(IRepository<IdentitySession, Guid> repository, IClock clock)
    {
        _repository = repository;
        _clock = clock;
    }

    public async Task<string> CreateSessionAsync(Guid userId, Guid? tenantId = null)
    {
        var identitySession = await _repository.FindAsync(x => x.UserId == userId);
        if (identitySession != null)
        {
            await _repository.DeleteAsync(identitySession);
        }

        identitySession = new IdentitySession(
            id: Guid.NewGuid(),
            sessionId: Guid.NewGuid().ToString(),
            device: IdentitySessionDefaults.DefaultDevice,
            deviceInfo: string.Empty,
            userId: userId,
            tenantId: tenantId,
            clientId: string.Empty,
            ipAddresses: string.Empty,
            signedIn: _clock.Now,
            lastAccessed: _clock.Now
        );

        await _repository.InsertAsync(identitySession);

        return identitySession.SessionId;
    }

    [UnitOfWork]
    public virtual async Task<IdentitySessionDto?> GetIdentitySessionAsync(Guid userId)
    {
        var query = await _repository.GetQueryableAsync();
        return await query
            .Select(x => new IdentitySessionDto
            {
                SessionId = x.SessionId,
                TenantId = x.TenantId,
                UserId = x.UserId,
                SignedIn = x.SignedIn,
                LastAccessed = x.LastAccessed,
            })
            .FirstOrDefaultAsync(x => x.UserId == userId);
    }

    public async Task<int> GetActiveSessionsCountAsync()
    {
        var activeSessionsCount = await _repository.CountAsync();
        return activeSessionsCount;
    }

    public async Task ResetUserSessionAsync(Guid userId)
    {
        var session = await _repository.FindAsync(x => x.UserId == userId);
        if (session is not null)
            await _repository.DeleteAsync(session);
    }

    public async Task ResetAllUserSessions()
    {
        var sessions = await _repository.GetListAsync();
        if (sessions.Any())
            await _repository.DeleteManyAsync(sessions);
    }
}
