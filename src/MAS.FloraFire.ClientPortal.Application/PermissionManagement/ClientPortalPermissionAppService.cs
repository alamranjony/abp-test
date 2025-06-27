using System;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Logs;
using Microsoft.Extensions.Options;
using Volo.Abp;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.MultiTenancy;
using Volo.Abp.PermissionManagement;
using Volo.Abp.SimpleStateChecking;
using Volo.Abp.TenantManagement;

namespace MAS.FloraFire.ClientPortal.PermissionManagement;

[Dependency(ReplaceServices = true)]
[ExposeServices(
    typeof(IPermissionAppService),
    typeof(PermissionAppService),
    typeof(ClientPortalPermissionAppService)
)]
[RemoteService(IsEnabled = false)]
public class ClientPortalPermissionAppService : PermissionAppService
{
    #region Fields

    private readonly IPermissionManager _permissionManager;
    private readonly IOptions<PermissionManagementOptions> _options;
    private readonly ISimpleStateCheckerManager<PermissionDefinition> _simpleStateCheckerManager;
    private readonly ICurrentTenant _currentTenant;
    private readonly IRepository<Tenant> _tenantRepository;
    private readonly IPermissionDefinitionManager _permissionDefinitionManager;
    private readonly Guid? hostTenantId = null;
    private readonly IAuditLogAppService _auditLogAppService;

    #endregion

    #region Ctor

    public ClientPortalPermissionAppService(
        IPermissionManager permissionManager,
        IPermissionDefinitionManager permissionDefinitionManager,
        IOptions<PermissionManagementOptions> options,
        ISimpleStateCheckerManager<PermissionDefinition> simpleStateCheckerManager,
        ICurrentTenant currentTenant,
        IRepository<Tenant> tenantRepository,
        IAuditLogAppService auditLogAppService
    )
        : base(permissionManager, permissionDefinitionManager, options, simpleStateCheckerManager)
    {
        _permissionManager = permissionManager;
        _options = options;
        _simpleStateCheckerManager = simpleStateCheckerManager;
        _currentTenant = currentTenant;
        _tenantRepository = tenantRepository;
        _permissionDefinitionManager = permissionDefinitionManager;
        _auditLogAppService = auditLogAppService;
    }

    #endregion

    #region Utilities

    private async Task UpdateTenantPermissionsAsync(
        string providerName,
        string providerKey,
        UpdatePermissionsDto input
    )
    {
        var tenants = await _tenantRepository.GetListAsync();

        foreach (var tenant in tenants)
        {
            using (_currentTenant.Change(tenant.Id))
            {
                await base.UpdateAsync(providerName, providerKey, input);
            }
        }
    }

    #endregion

    #region Methods

    public override async Task UpdateAsync(
        string providerName,
        string providerKey,
        UpdatePermissionsDto input
    )
    {
        var currentTenantId = _currentTenant.Id;

        await base.UpdateAsync(providerName, providerKey, input);

        if (currentTenantId == hostTenantId)
            await UpdateTenantPermissionsAsync(providerName, providerKey, input);

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.UserPermission,
            "User Permission Updated"
        );
    }

    #endregion
}
