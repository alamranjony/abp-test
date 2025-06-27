using System;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Defaults;
using MAS.FloraFire.ClientPortal.Ecom;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Permissions;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using Volo.Abp;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Identity;
using Volo.Abp.ObjectExtending;

namespace MAS.FloraFire.ClientPortal.Identity
{
    [RemoteService(IsEnabled = false)]
    [Dependency(ReplaceServices = true)]
    [ExposeServices(typeof(IIdentityUserAppService), typeof(IdentityUserAppService))]
    public class ExtendedUserAppService : IdentityUserAppService
    {
        private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;
        private readonly EcomAppService _ecomAppService;

        public ExtendedUserAppService(
            IdentityUserManager userManager,
            IIdentityUserRepository userRepository,
            IIdentityRoleRepository roleRepository,
            IOptions<IdentityOptions> identityOptions,
            IPermissionChecker permissionChecker,
            IStringLocalizer<ClientPortalResource> stringLocalizer,
            EcomAppService ecomAppService
        )
            : base(userManager, userRepository, roleRepository, identityOptions, permissionChecker)
        {
            _stringLocalizer = stringLocalizer;
            _ecomAppService = ecomAppService;
        }

        [CustomAuthorize(
            IdentityPermissions.Users.Delete,
            ClientPortalPermissions.Employees.CreateAndEdit
        )]
        public override async Task DeleteAsync(Guid id)
        {
            if (base.CurrentUser.Id == id)
            {
                throw new BusinessException("Volo.Abp.Identity:010001");
            }

            IdentityUser identityUser = await UserManager.FindByIdAsync(id.ToString());

            if (identityUser != null)
            {
                if (identityUser.GetProperty<bool>(IdentityExtensionDefaults.IsPrimaryUser))
                {
                    throw new UserFriendlyException(_stringLocalizer["UserCannotBeDeleted"]);
                }
                (await UserManager.DeleteAsync(identityUser)).CheckErrors();
            }
        }

        [CustomAuthorize(
            IdentityPermissions.Users.Update,
            ClientPortalPermissions.Employees.CreateAndEdit
        )]
        public override async Task<IdentityUserDto> UpdateAsync(
            Guid id,
            IdentityUserUpdateDto input
        )
        {
            await IdentityOptions.SetAsync();

            var user = await UserManager.GetByIdAsync(id);
            if (
                user != null
                && user.GetProperty<bool>(IdentityExtensionDefaults.IsPrimaryUser)
                && user.Email != input.Email
            )
            {
                throw new UserFriendlyException(_stringLocalizer["UserEmailCannotBeChanged"]);
            }

            if (
                !input.Email.IsNullOrEmpty()
                && input.Email.Equals(IdentityConstant.DefaultEmailPlaceholder)
            )
            {
                input.Email = string.Empty;
            }

            user.SetConcurrencyStampIfNotNull(input.ConcurrencyStamp);

            (await UserManager.SetUserNameAsync(user, input.UserName)).CheckErrors();

            await UpdateUserByInput(user, input);
            input.MapExtraPropertiesTo(user);

            (await UserManager.UpdateAsync(user)).CheckErrors();

            if (!input.Password.IsNullOrEmpty())
            {
                (await UserManager.RemovePasswordAsync(user)).CheckErrors();
                (await UserManager.AddPasswordAsync(user, input.Password)).CheckErrors();

                if (user.GetProperty<bool>(IdentityExtensionDefaults.IsPrimaryUser))
                {
                    // need to sync in  ecom as well
                    await _ecomAppService.PasswordSyncAsync(
                        new EcomPasswordDto()
                        {
                            ClientEmail = user.Email,
                            Password = input.Password,
                        }
                    );
                }
            }

            await CurrentUnitOfWork.SaveChangesAsync();

            return ObjectMapper.Map<IdentityUser, IdentityUserDto>(user);
        }

        [CustomAuthorize(
            IdentityPermissions.Users.Create,
            ClientPortalPermissions.Employees.CreateAndEdit
        )]
        public override async Task<IdentityUserDto> CreateAsync(IdentityUserCreateDto input)
        {
            await IdentityOptions.SetAsync();

            if (
                !input.Email.IsNullOrEmpty()
                && input.Email.Equals(IdentityConstant.DefaultEmailPlaceholder)
            )
            {
                input.Email = string.Empty;
            }

            var user = new IdentityUser(
                GuidGenerator.Create(),
                input.UserName,
                input.Email,
                CurrentTenant.Id
            );

            input.MapExtraPropertiesTo(user);

            (await UserManager.CreateAsync(user, input.Password)).CheckErrors();
            await UpdateUserByInput(user, input);
            (await UserManager.UpdateAsync(user)).CheckErrors();

            await CurrentUnitOfWork.SaveChangesAsync();

            return ObjectMapper.Map<IdentityUser, IdentityUserDto>(user);
        }
    }
}
