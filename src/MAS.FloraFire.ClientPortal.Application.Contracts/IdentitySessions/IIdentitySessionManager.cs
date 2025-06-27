using System;
using System.Threading.Tasks;

namespace MAS.FloraFire.ClientPortal.IdentitySessions;

public interface IIdentitySessionManager
{
    public Task<IdentitySessionDto?> GetIdentitySessionAsync(Guid userId);
    public Task<int> GetActiveSessionsCountAsync();
    public Task<string> CreateSessionAsync(Guid userId, Guid? tenantId = null);
    public Task ResetAllUserSessions();
    public Task ResetUserSessionAsync(Guid userId);
}
