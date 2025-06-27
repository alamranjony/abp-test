using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Defaults;
using MAS.FloraFire.ClientPortal.Ecom;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Volo.Abp;
using Volo.Abp.Account;
using Volo.Abp.Data;
using Volo.Abp.Identity;
using Volo.Abp.Users;

namespace MAS.FloraFire.ClientPortal.Account
{
    [Authorize]
    public class ExtendedProfileAppService : ProfileAppService
    {
        private readonly EcomAppService _ecomAppService;

        public ExtendedProfileAppService(
            IdentityUserManager userManager,
            IOptions<IdentityOptions> identityOptions,
            EcomAppService ecomAppService
        )
            : base(userManager, identityOptions)
        {
            _ecomAppService = ecomAppService;
        }

        public override async Task ChangePasswordAsync(ChangePasswordInput input)
        {
            await IdentityOptions.SetAsync();

            var currentUser = await UserManager.GetByIdAsync(CurrentUser.GetId());

            if (currentUser.IsExternal)
            {
                throw new BusinessException(code: IdentityErrorCodes.ExternalUserPasswordChange);
            }

            if (currentUser.PasswordHash == null)
            {
                (await UserManager.AddPasswordAsync(currentUser, input.NewPassword)).CheckErrors();

                return;
            }

            (
                await UserManager.ChangePasswordAsync(
                    currentUser,
                    input.CurrentPassword,
                    input.NewPassword
                )
            ).CheckErrors();

            if (currentUser.GetProperty<bool>(IdentityExtensionDefaults.IsPrimaryUser))
            {
                await _ecomAppService.PasswordSyncAsync(
                    new EcomPasswordDto()
                    {
                        ClientEmail = currentUser.Email,
                        Password = input.NewPassword
                    }
                );
            }
        }
    }
}
