using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.Identity
{
    public interface IMasRoleAppService : IApplicationService
    {
        Task<bool> GetIsMasRoleAsync(string roleName);
        Task CopyRoleAsync(IdentityRoleCopyDto input);
    }
}
