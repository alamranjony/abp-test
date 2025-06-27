using System;
using System.Security.Cryptography;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.TenantManagement;

namespace MAS.FloraFire.ClientPortal.Ecom;

public class EcomLoginAppService : ApplicationService, ITransientDependency
{
    private readonly IConfiguration _configuration;
    private readonly ITenantRepository _tenantRepository;
    private readonly IRepository<EcomLogin> _repository;
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;

    public EcomLoginAppService(
        IConfiguration configuration,
        ITenantRepository tenantRepository,
        IRepository<EcomLogin> repository,
        IStringLocalizer<ClientPortalResource> stringLocalizer
    )
    {
        _configuration = configuration;
        _tenantRepository = tenantRepository;
        _repository = repository;
        _stringLocalizer = stringLocalizer;
    }

    private static string GenerateNewAccessToken()
    {
        var randomBytes = new byte[16];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(randomBytes);
        }

        var randomPart = Convert.ToBase64String(randomBytes);
        var guidPart = Guid.NewGuid().ToString("N");

        return $"{guidPart}{randomPart}".Replace("=", "").Replace("/", "").Replace("+", "");
    }

    private string GetReturnUrl(string tenantName)
    {
        var wildcardDomainsFormat = _configuration["SubDomainFormats:WildcardDomainsFormat"];

        if (string.IsNullOrEmpty(wildcardDomainsFormat))
        {
            throw new InvalidOperationException(
                _stringLocalizer["Ecom:WildcardDomainsFormatMissing"]
            );
        }

        return string.Format(wildcardDomainsFormat, tenantName) + "/account/login";
    }

    [Authorize(ClientPortalPermissions.Ecommerce.Login)]
    public async Task<string> GetAccessTokenAsync(string tenantName)
    {
        var expireOnUtc = DateTime.UtcNow.AddMinutes(2);

        var tenant = await _tenantRepository.FindByNameAsync(tenantName);
        if (tenant == null)
        {
            throw new UserFriendlyException(_stringLocalizer["Ecom:TenantNotFound"]);
        }

        var ecomLogin = await _repository.FirstOrDefaultAsync(x =>
            x.TenantId == tenant.Id && x.ExpireOnUtc > DateTime.UtcNow
        );

        if (ecomLogin == null)
        {
            ecomLogin = new EcomLogin
            {
                TenantId = tenant.Id,
                AccessToken = GenerateNewAccessToken(),
                ExpireOnUtc = expireOnUtc
            };
            await _repository.InsertAsync(ecomLogin);
        }
        else if (ecomLogin.ExpireOnUtc < expireOnUtc)
        {
            ecomLogin.ExpireOnUtc = expireOnUtc;
            await _repository.UpdateAsync(ecomLogin);
        }

        return ecomLogin.AccessToken;
    }

    public async Task<(bool isValid, string? returnUrl)> ValidateAccessTokenAsync(
        string accessToken
    )
    {
        var ecomLogin = await _repository.FirstOrDefaultAsync(x => x.AccessToken == accessToken);

        if (ecomLogin == null || ecomLogin.ExpireOnUtc < DateTime.UtcNow)
        {
            return (false, null);
        }

        var tenant = await _tenantRepository.FindAsync(ecomLogin.TenantId);
        if (tenant == null)
        {
            throw new UserFriendlyException(_stringLocalizer["Ecom:TenantNotFound"]);
        }

        var returnUrl = GetReturnUrl(tenant.Name);
        return (true, returnUrl);
    }
}
