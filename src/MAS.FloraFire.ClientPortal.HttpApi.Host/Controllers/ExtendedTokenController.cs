using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.AccountSettings;
using MAS.FloraFire.ClientPortal.Ecom;
using MAS.FloraFire.ClientPortal.IdentitySessions;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;
using Volo.Abp;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Identity;
using Volo.Abp.OpenIddict;
using Volo.Abp.OpenIddict.Controllers;
using Volo.Abp.Security.Claims;
using ClientStatus = MAS.FloraFire.ClientPortal.Settings.ClientStatus;
using IdentityUser = Volo.Abp.Identity.IdentityUser;

namespace MAS.FloraFire.ClientPortal.Controllers;

[Dependency(ReplaceServices = true)]
[ExposeServices(typeof(TokenController), typeof(ExtendedTokenController))]
public class ExtendedTokenController : TokenController
{
    private readonly IStoreContextService _storeContextService;
    private readonly IIdentitySessionManager _identitySessionManager;
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;
    private readonly Lazy<Task<AccountSettingDto>> _lazyAccountSetting;

    public ExtendedTokenController(
        IStoreContextService storeContextService,
        EcomAppService ecomAppService,
        IIdentitySessionManager identitySessionManager,
        IStringLocalizer<ClientPortalResource> stringLocalizer
    )
    {
        _storeContextService = storeContextService;
        _identitySessionManager = identitySessionManager;
        _stringLocalizer = stringLocalizer;

        _lazyAccountSetting = new Lazy<Task<AccountSettingDto>>(
            ecomAppService.GetCurrentTenantAccountSettingsAsync
        );
    }

    private IStringLocalizer<ClientPortalResource> StringLocalizer =>
        LazyServiceProvider.LazyGetRequiredService<IStringLocalizer<ClientPortalResource>>();

    private Task<AccountSettingDto> GetAccountSettingsAsync() => _lazyAccountSetting.Value;

    protected override async Task<IActionResult> SetSuccessResultAsync(
        OpenIddictRequest request,
        IdentityUser user
    )
    {
        //Added this as an additional check for suspension
        if (user.TenantId != null)
        {
            var clientStatus = (await GetAccountSettingsAsync()).ClientStatus;

            if (clientStatus == ClientStatus.Suspended)
            {
                var errorDescription = StringLocalizer["CustomLogin:ContactAdmin"];

                var properties = new AuthenticationProperties(
                    new Dictionary<string, string>
                    {
                        [OpenIddictServerAspNetCoreConstants.Properties.Error] = OpenIddictConstants
                            .Errors
                            .InvalidGrant,
                        [OpenIddictServerAspNetCoreConstants.Properties.ErrorDescription] =
                            errorDescription,
                    }
                );

                Logger.LogInformation(StringLocalizer["ClientSuspendedLoginLog"], request.Username);

                return Forbid(properties, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
            }
        }
        // End of addition

        // Clear the dynamic claims cache.
        await IdentityDynamicClaimsPrincipalContributorCache.ClearAsync(user.Id, user.TenantId);

        // Create a new ClaimsPrincipal containing the claims that
        // will be used to create an id_token, a token or a code.
        var principal = await SignInManager.CreateUserPrincipalAsync(user);

        var rememberMe = request.GetParameter("RememberMe").ToString();
        if (
            !rememberMe.IsNullOrWhiteSpace()
            && bool.TryParse(rememberMe, out var rememberMeValue)
            && rememberMeValue
        )
        {
            var claim = new Claim(AbpClaimTypes.RememberMe, true.ToString()).SetDestinations(
                OpenIddictConstants.Destinations.AccessToken
            );
            principal.Identities.FirstOrDefault()?.AddClaim(claim);
        }

        var sessionId = await _identitySessionManager.CreateSessionAsync(user.Id, user.TenantId);
        principal
            .Identities.FirstOrDefault()
            ?.AddClaim(
                new Claim(AbpClaimTypes.SessionId, sessionId).SetDestinations(
                    OpenIddictConstants.Destinations.AccessToken
                )
            );

        //Store the store context in the claims
        await _storeContextService.SetStoreContextAsync(principal);

        principal.SetScopes(request.GetScopes());
        principal.SetResources(await GetResourcesAsync(request.GetScopes()));

        await OpenIddictClaimsPrincipalManager.HandleAsync(request, principal);

        await IdentitySecurityLogManager.SaveAsync(
            new IdentitySecurityLogContext
            {
                Identity = OpenIddictSecurityLogIdentityConsts.OpenIddict,
                Action = OpenIddictSecurityLogActionConsts.LoginSucceeded,
                UserName = request.Username,
                ClientId = request.ClientId,
            }
        );

        return SignIn(principal, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
    }

    protected override async Task<IActionResult> HandlePasswordAsync(OpenIddictRequest request)
    {
        var tenant = await TenantConfigurationProvider.GetAsync(saveResolveResult: false);
        if (tenant is null)
            return await base.HandlePasswordAsync(request);

        var accountSettings = await GetAccountSettingsAsync();
        if (accountSettings is null)
            throw new UserFriendlyException(_stringLocalizer["ClientPortal:LoginFailed"]);

        var activeSessionsCount = await _identitySessionManager.GetActiveSessionsCountAsync();
        if (activeSessionsCount >= accountSettings.TotalLicenseCount)
            throw new UserFriendlyException(_stringLocalizer["Token:UserLimitExceeded"]);

        return await base.HandlePasswordAsync(request);
    }
}
