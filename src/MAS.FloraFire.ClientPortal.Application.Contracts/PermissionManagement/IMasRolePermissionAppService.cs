using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using Volo.Abp.PermissionManagement;

namespace MAS.FloraFire.ClientPortal.PermissionManagement
{
    public interface IMasRolePermissionAppService : IApplicationService
    {
        Task<List<UpdatePermissionDto>> GetGrantedPermissionsForRoleAsync(string roleName);
    }
}
