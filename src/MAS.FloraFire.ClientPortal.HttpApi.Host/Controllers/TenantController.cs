using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Defaults;
using MAS.FloraFire.ClientPortal.Ecom;
using MAS.FloraFire.ClientPortal.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Data;
using Volo.Abp.Identity;

namespace MAS.FloraFire.ClientPortal.Controllers;

public class TenantController : AbpController
{
    private readonly IdentityUserManager _userManager;
    private readonly EcomLoginAppService _ecomLoginAppService;
    private readonly IOptions<IdentityOptions> _identityOptions;
    private readonly IdentityDynamicClaimsPrincipalContributorCache _identityDynamicClaimsPrincipalContributorCache;
    private readonly IStoreContextService _storeContextService;

    public SignInManager<Volo.Abp.Identity.IdentityUser>? SignInManager { get; set; }
    public IdentitySecurityLogManager? IdentitySecurityLogManager { get; set; }

    public TenantController(
        IdentityUserManager userManager,
        EcomLoginAppService ecomLoginAppService,
        IOptions<IdentityOptions> identityOptions,
        IdentityDynamicClaimsPrincipalContributorCache identityDynamicClaimsPrincipalContributorCache,
        IStoreContextService storeContextService
    )
    {
        _userManager = userManager;
        _ecomLoginAppService = ecomLoginAppService;
        _identityOptions = identityOptions;
        _identityDynamicClaimsPrincipalContributorCache =
            identityDynamicClaimsPrincipalContributorCache;
        _storeContextService = storeContextService;
    }

    public async Task<ActionResult> Login(string accessToken, string storeCode)
    {
        if (string.IsNullOrEmpty(accessToken))
            return BadRequest();

        var (isValid, returnUrl) = await _ecomLoginAppService.ValidateAccessTokenAsync(accessToken);
        if (!isValid || string.IsNullOrEmpty(returnUrl))
            return BadRequest();

        await _identityOptions.SetAsync();

        // Get primary admin user
        var user = (await _userManager.GetUsersInRoleAsync("admin")).FirstOrDefault(u =>
            u.GetProperty<bool>(IdentityExtensionDefaults.IsPrimaryUser)
        );

        if (user == null)
            return BadRequest();

        await SignInManager.SignInAsync(user, true);

        // Log security action
        await IdentitySecurityLogManager.SaveAsync(
            new IdentitySecurityLogContext
            {
                Identity = IdentitySecurityLogIdentityConsts.Identity,
                Action = "EcommmerceLogin",
                UserName = user.Email,
            }
        );

        await _storeContextService.SetStoreContextAsync(HttpContext.User, storeCode);

        // Clear user cache
        await _identityDynamicClaimsPrincipalContributorCache.ClearAsync(user.Id, user.TenantId);

        // Redirect to the return URL
        return await RedirectSafelyAsync(returnUrl, null);
    }
}