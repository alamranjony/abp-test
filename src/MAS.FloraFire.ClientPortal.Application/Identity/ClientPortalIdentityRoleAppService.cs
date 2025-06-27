using System;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Defaults;
using MAS.FloraFire.ClientPortal.Logs;
using Volo.Abp;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;
using Volo.Abp.MultiTenancy;
using Volo.Abp.TenantManagement;

namespace MAS.FloraFire.ClientPortal.Identity;

[Dependency(ReplaceServices = true)]
[ExposeServices(
    typeof(IIdentityRoleAppService),
    typeof(IdentityRoleAppService),
    typeof(ClientPortalIdentityRoleAppService)
)]
[RemoteService(IsEnabled = false)]
public class ClientPortalIdentityRoleAppService : IdentityRoleAppService
{
    #region Ctor

    private readonly IdentityRoleManager _roleManager;
    private readonly IIdentityRoleRepository _roleRepository;
    private readonly ICurrentTenant _currentTenant;
    private readonly IDataFilter _dataFilter;
    private readonly IRepository<Tenant> _tenantRepository;
    private readonly Guid? hostTenantId = null;
    private readonly IAuditLogAppService _auditLogAppService;

    public ClientPortalIdentityRoleAppService(
        IdentityRoleManager roleManager,
        IIdentityRoleRepository roleRepository,
        ICurrentTenant currentTenant,
        IDataFilter dataFilter,
        IRepository<Tenant> tenantRepository,
        IAuditLogAppService auditLogAppService
    )
        : base(roleManager, roleRepository)
    {
        _roleManager = roleManager;
        _roleRepository = roleRepository;
        _currentTenant = currentTenant;
        _dataFilter = dataFilter;
        _tenantRepository = tenantRepository;
        _auditLogAppService = auditLogAppService;
    }

    #endregion

    #region Utilities

    private async Task CreateTenantMASRoleAsync(Guid roleId, IdentityRoleCreateDto input)
    {
        var tenants = await _tenantRepository.GetListAsync();

        foreach (var tenant in tenants)
        {
            using (_currentTenant.Change(tenant.Id))
            {
                input.SetProperty(IdentityExtensionDefaults.HostMASRoleId, roleId);
                await base.CreateAsync(input);
            }
        }
    }

    private async Task UpdateTenantMASRoleAsync(Guid hostRoleId, IdentityRoleUpdateDto input)
    {
        var tenants = await _tenantRepository.GetListAsync();

        foreach (var tenant in tenants)
        {
            using (_currentTenant.Change(tenant.Id))
            {
                var roles = await _roleRepository.GetListAsync();
                roles = roles.Where(r => r.GetMASRole()).ToList();

                var role = roles.FirstOrDefault(x => x.GetHostMASRoleId() == hostRoleId);

                if (role == null)
                    continue;

                var dto = new IdentityRoleUpdateDto
                {
                    IsDefault = input.IsDefault,
                    IsPublic = input.IsPublic,
                    Name = input.Name,
                };

                dto.SetProperty(IdentityExtensionDefaults.IsMASRole, true);
                dto.SetProperty(IdentityExtensionDefaults.HostMASRoleId, hostRoleId);

                await base.UpdateAsync(role.Id, dto);
            }
        }
    }

    private async Task DeleteTenantMASRoleAsync(Guid id)
    {
        var tenants = await _tenantRepository.GetListAsync();

        foreach (var tenant in tenants)
        {
            using (_currentTenant.Change(tenant.Id))
            {
                var roles = await _roleRepository.GetListAsync();
                roles = roles.Where(r => r.GetMASRole()).ToList();
                var role = roles.FirstOrDefault(x => x.GetHostMASRoleId() == id);

                if (role == null)
                    continue;

                await base.DeleteAsync(role.Id);
            }
        }
    }

    private static bool IsMASRole(IdentityRoleDto createdDto)
    {
        return createdDto.GetProperty<bool>(IdentityExtensionDefaults.IsMASRole);
    }

    #endregion

    #region Methods

    public override async Task<IdentityRoleDto> CreateAsync(IdentityRoleCreateDto input)
    {
        var currentTenantId = _currentTenant.Id;
        var createdDto = await base.CreateAsync(input);

        if (currentTenantId != hostTenantId)
            return createdDto;

        if (IsMASRole(createdDto))
            await CreateTenantMASRoleAsync(createdDto.Id, input);

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.UserPermission,
            "Role Created",
            "Role",
            createdDto.Id
        );

        return createdDto;
    }

    public override async Task<IdentityRoleDto> UpdateAsync(Guid id, IdentityRoleUpdateDto input)
    {
        var currentTenantId = _currentTenant.Id;
        var updatedDto = await base.UpdateAsync(id, input);

        if (currentTenantId != hostTenantId)
            return updatedDto;

        if (IsMASRole(updatedDto))
            await UpdateTenantMASRoleAsync(updatedDto.Id, input);

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.UserPermission,
            "Role Updated",
            "Role",
            updatedDto.Id
        );

        return updatedDto;
    }

    public override async Task DeleteAsync(Guid id)
    {
        var currentTenantId = _currentTenant.Id;
        var role = await GetAsync(id);

        await base.DeleteAsync(id);

        if (currentTenantId != hostTenantId)
            return;

        if (IsMASRole(role))
            await DeleteTenantMASRoleAsync(id);

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.UserPermission,
            "Role Deleted",
            "Role",
            role.Id
        );
    }

    #endregion
}
