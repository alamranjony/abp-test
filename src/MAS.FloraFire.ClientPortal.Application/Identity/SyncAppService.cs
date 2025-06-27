using MAS.FloraFire.ClientPortal.Ecom;
using MAS.FloraFire.ClientPortal.Localization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using System;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Identity;
using Volo.Abp.MultiTenancy;
using Volo.Abp.TenantManagement;

namespace MAS.FloraFire.ClientPortal.Identity
{
    public class SyncAppService : ApplicationService, ITransientDependency
    {
        protected IdentityUserManager _userManager { get; }
        protected IOptions<IdentityOptions> _identityOptions { get; }
        protected readonly ITenantRepository _tenantRepository;
        protected readonly ICurrentTenant _currentTenant;
        protected readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;

        public SyncAppService(
            IdentityUserManager userManager,
            IOptions<IdentityOptions> identityOptions,
            IStringLocalizer<ClientPortalResource> stringLocalizer,
            ITenantRepository tenantRepository,
            ICurrentTenant currentTenant)
        {
            _tenantRepository = tenantRepository;
            _currentTenant = currentTenant;
            _identityOptions = identityOptions;
            _userManager = userManager;
            _stringLocalizer = stringLocalizer;
        }

        // consuming from ecommerce application
        [Authorize(IdentityPermissions.Users.Update)]
        public async Task PasswordSyncAsync(PasswordDto input)
        {
            if (input == null)
            {
                throw new UserFriendlyException(_stringLocalizer["Ecom:InputRequired"]);
            }
            var tenant = await _tenantRepository.FindByNameAsync(input.TenantName);
            if (tenant == null)
            {
                throw new UserFriendlyException(_stringLocalizer["Ecom:TenantNotFound"]);
            }

            using (_currentTenant.Change(tenant.Id))
            {
                await _identityOptions.SetAsync();

                var user = await _userManager.FindByEmailAsync(input.ClientEmail);
                if (user == null)
                {
                    throw new UserFriendlyException(_stringLocalizer["Ecom:UserNotFound"]);
                }
                if (!input.Password.IsNullOrEmpty())
                {
                    (await _userManager.RemovePasswordAsync(user)).CheckErrors();
                    (await _userManager.AddPasswordAsync(user, input.Password)).CheckErrors();
                }

                await CurrentUnitOfWork.SaveChangesAsync();
            }
        }
    }
}
