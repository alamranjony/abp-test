using MAS.FloraFire.ClientPortal.Defaults;
using MAS.FloraFire.ClientPortal.Ecom;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System.Threading.Tasks;
using Volo.Abp.Account;
using Volo.Abp.Account.Emailing;
using Volo.Abp.Data;
using Volo.Abp.Identity;

namespace MAS.FloraFire.ClientPortal.Account
{
    public class ExtendedAccountAppService : AccountAppService
    {
        private readonly EcomAppService _ecomAppService;
        public ExtendedAccountAppService(
            IdentityUserManager userManager,
            IIdentityRoleRepository roleRepository,
            IAccountEmailer accountEmailer,
            IdentitySecurityLogManager identitySecurityLogManager,
            IOptions<IdentityOptions> identityOptions,
            EcomAppService ecomAppService)
            : base(
                userManager,
                roleRepository,
                accountEmailer,
                identitySecurityLogManager,
                identityOptions
            )
        {
            _ecomAppService = ecomAppService;
        }

        public override async Task ResetPasswordAsync(ResetPasswordDto input)
        {
            await IdentityOptions.SetAsync();

            var user = await UserManager.GetByIdAsync(input.UserId);
            (
                await UserManager.ResetPasswordAsync(user, input.ResetToken, input.Password)
            ).CheckErrors();

            await IdentitySecurityLogManager.SaveAsync(
                new IdentitySecurityLogContext
                {
                    Identity = IdentitySecurityLogIdentityConsts.Identity,
                    Action = IdentitySecurityLogActionConsts.ChangePassword
                }
            );

            if (user.GetProperty<bool>(IdentityExtensionDefaults.IsPrimaryUser))
            {
                // need to sync in eCommerce as well.
                await _ecomAppService.PasswordSyncAsync(
                    new EcomPasswordDto()
                    {
                        ClientEmail = user.Email,
                        Password = input.Password
                    }
                );
            }
        }
    }
}
