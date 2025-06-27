using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Defaults;
using MAS.FloraFire.ClientPortal.Identity;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Entities.Events.Distributed;
using Volo.Abp.EventBus.Distributed;
using Volo.Abp.Identity;
using Volo.Abp.MultiTenancy;
using Volo.Abp.PermissionManagement;
using Volo.Abp.TenantManagement;

namespace MAS.FloraFire.ClientPortal.MultiTenancy
{
    public class TenantCreatedHandler
        : IDistributedEventHandler<EntityCreatedEto<TenantEto>>,
            ITransientDependency
    {
        private readonly IIdentityRoleAppService _roleAppService;
        private readonly ICurrentTenant _currentTenant;
        private readonly IIdentityRoleRepository _roleRepository;
        private readonly IPermissionAppService _permissionAppService;

        public TenantCreatedHandler(
            ICurrentTenant currentTenant,
            IIdentityRoleRepository roleRepository,
            IIdentityRoleAppService roleAppService,
            IPermissionAppService permissionAppService
        )
        {
            _currentTenant = currentTenant;
            _roleRepository = roleRepository;
            _roleAppService = roleAppService;
            _permissionAppService = permissionAppService;
        }

        public async Task HandleEventAsync(EntityCreatedEto<TenantEto> eventData)
        {
            TenantEto tenant = eventData.Entity;

            var roles = await _roleRepository.GetListAsync();
            roles = roles.Where(r => r.GetMASRole()).ToList();

            await CreateTenantMASRolesAsync(tenant.Id, roles);
        }

        private async Task CreateTenantMASRolesAsync(Guid tenantId, List<IdentityRole> roles)
        {
            foreach (var role in roles)
            {
                var updatePermissionDtosList = await GetGrantedPermissionsForRoleAsync(role.Name);

                await CreateMASRoleAsync(tenantId, role);

                await UpdatePermissionsAsync(tenantId, role.Name, updatePermissionDtosList);
            }
        }

        private async Task UpdatePermissionsAsync(
            Guid tenantId,
            string roleName,
            List<UpdatePermissionDto> updatePermissionDtosList
        )
        {
            using (_currentTenant.Change(tenantId))
            {
                var updatePermissionsDto = new UpdatePermissionsDto
                {
                    Permissions = updatePermissionDtosList.ToArray(),
                };

                await _permissionAppService.UpdateAsync(
                    RolePermissionValueProvider.ProviderName,
                    roleName,
                    updatePermissionsDto
                );
            }
        }

        private async Task CreateMASRoleAsync(Guid tenantId, IdentityRole masRole)
        {
            using (_currentTenant.Change(tenantId))
            {
                var createRoleDto = new IdentityRoleCreateDto()
                {
                    Name = masRole.Name,
                    IsDefault = masRole.IsDefault,
                    IsPublic = masRole.IsPublic,
                };

                createRoleDto.SetProperty(IdentityExtensionDefaults.IsMASRole, true);
                createRoleDto.SetProperty(IdentityExtensionDefaults.HostMASRoleId, masRole.Id);

                await _roleAppService.CreateAsync(createRoleDto);
            }
        }

        private async Task<List<UpdatePermissionDto>> GetGrantedPermissionsForRoleAsync(
            string roleName
        )
        {
            var permissionGroups = (
                await _permissionAppService.GetAsync(
                    RolePermissionValueProvider.ProviderName,
                    roleName
                )
            ).Groups;

            return permissionGroups
                .SelectMany(pg => pg.Permissions.Where(p => p.IsGranted))
                .Select(p => new UpdatePermissionDto { Name = p.Name, IsGranted = p.IsGranted })
                .ToList();
        }
    }
}
