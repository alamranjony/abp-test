using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Defaults;
using MAS.FloraFire.ClientPortal.PermissionManagement;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Data;
using Volo.Abp.Identity;
using Volo.Abp.PermissionManagement;

namespace MAS.FloraFire.ClientPortal.Identity;

public class MasRoleAppService : ClientPortalAppService, IMasRoleAppService
{
    private readonly IdentityRoleManager _roleManager;
    private readonly IIdentityRoleAppService _identityRoleAppService;
    private readonly IMasRolePermissionAppService _masRolePermissionAppService;
    private readonly IPermissionAppService _permissionAppService;

    public MasRoleAppService(
        IdentityRoleManager roleManager,
        IIdentityRoleAppService identityRoleAppService,
        IMasRolePermissionAppService masRolePermissionAppService,
        IPermissionAppService permissionAppService
    )
    {
        _roleManager = roleManager;
        _identityRoleAppService = identityRoleAppService;
        _masRolePermissionAppService = masRolePermissionAppService;
        _permissionAppService = permissionAppService;
    }

    public async Task CopyRoleAsync(IdentityRoleCopyDto input)
    {
        var roleCreateDto = new IdentityRoleCreateDto
        {
            Name = input.Name,
            IsDefault = input.IsDefault,
            IsPublic = input.IsPublic,
        };

        roleCreateDto.SetProperty(IdentityExtensionDefaults.IsMASRole, false);
        roleCreateDto.SetProperty(IdentityExtensionDefaults.HostMASRoleId, "");

        var roleDto = await _identityRoleAppService.CreateAsync(roleCreateDto);

        var permissionGroups = await _masRolePermissionAppService.GetGrantedPermissionsForRoleAsync(
            input.ProviderKey
        );

        if (permissionGroups.Count == 0)
            return;

        var updatePermissionsDto = new UpdatePermissionsDto
        {
            Permissions = permissionGroups.ToArray(),
        };

        await _permissionAppService.UpdateAsync(
            RolePermissionValueProvider.ProviderName,
            roleDto.Name,
            updatePermissionsDto
        );
    }

    public async Task<bool> GetIsMasRoleAsync(string roleName)
    {
        var role = await _roleManager.FindByNameAsync(roleName);

        if (role == null)
            return false;

        return role.GetMASRole();
    }
}
