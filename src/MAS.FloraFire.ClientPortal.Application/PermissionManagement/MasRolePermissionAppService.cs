using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.PermissionManagement;

namespace MAS.FloraFire.ClientPortal.PermissionManagement;

public class MasRolePermissionAppService : ClientPortalAppService, IMasRolePermissionAppService
{
    private readonly IPermissionAppService _permissionAppService;

    public MasRolePermissionAppService(IPermissionAppService permissionAppService)
    {
        _permissionAppService = permissionAppService;
    }

    public async Task<List<UpdatePermissionDto>> GetGrantedPermissionsForRoleAsync(string roleName)
    {
        var permissionGroups = (
            await _permissionAppService.GetAsync(RolePermissionValueProvider.ProviderName, roleName)
        ).Groups;

        return permissionGroups
            .SelectMany(pg => pg.Permissions.Where(p => p.IsGranted))
            .Select(p => new UpdatePermissionDto { Name = p.Name, IsGranted = p.IsGranted })
            .ToList();
    }
}
