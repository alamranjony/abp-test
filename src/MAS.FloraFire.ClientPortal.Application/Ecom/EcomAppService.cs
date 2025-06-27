using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.AccountSettings;
using MAS.FloraFire.ClientPortal.Countries;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Services;
using MAS.FloraFire.ClientPortal.StateProvinces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;
using Newtonsoft.Json;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.MultiTenancy;
using HttpClient = System.Net.Http.HttpClient;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace MAS.FloraFire.ClientPortal.Ecom;

[RemoteService(false)]
public class EcomAppService : ApplicationService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;
    private readonly ICurrentTenant _currentTenant;
    private readonly ICountryAppService _countryAppService;
    private readonly IStoreContextService _storeContextService;
    private readonly IRepository<StateProvince> _stateProvinceRepository;
    private readonly ITenantResolver _tenantResolver;

    public EcomAppService(
        IConfiguration configuration,
        IStringLocalizer<ClientPortalResource> stringLocalizer,
        ICurrentTenant currentTenant,
        ICountryAppService countryAppService,
        IStoreContextService storeContextService,
        IRepository<StateProvince> stateProvinceRepository,
        ITenantResolver tenantResolver,
        IHttpClientFactory httpClientFactory
    )
    {
        _httpClient = httpClientFactory.CreateClient();
        _configuration = configuration;
        _stringLocalizer = stringLocalizer;
        _currentTenant = currentTenant;
        _countryAppService = countryAppService;
        _storeContextService = storeContextService;
        _stateProvinceRepository = stateProvinceRepository;
        _tenantResolver = tenantResolver;
    }

    private async Task<string> GetTokenAsync()
    {
        var apiUrl = $"{_configuration["App:EcomApiUrl"]}/api/customer/login";

        LoginDto loginDto = new LoginDto()
        {
            ClientId = $"{_configuration["App:EcomClientId"]}",
            ClientSecret = $"{_configuration["App:EcomClientSecret"]}",
        };

        var content = new StringContent(
            Newtonsoft.Json.JsonConvert.SerializeObject(loginDto),
            Encoding.UTF8,
            "application/json"
        );

        var response = await _httpClient.PostAsync(apiUrl, content);

        if (!response.IsSuccessStatusCode)
        {
            throw new UserFriendlyException(_stringLocalizer["Ecom:LoginFailed"]);
        }

        var responseBody = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<LoginResponse>(responseBody);

        if (result?.Token == null)
        {
            throw new UserFriendlyException(_stringLocalizer["Ecom:InvalidToken"]);
        }

        return result.Token;
    }

    public async Task PasswordSyncAsync(EcomPasswordDto ecomPasswordDto)
    {
        var token = await GetTokenAsync();

        var apiUrl = $"{_configuration["App:EcomApiUrl"]}/api/customer/password-sync";

        _httpClient.DefaultRequestHeaders.Add("token", token);

        var content = new StringContent(
            JsonSerializer.Serialize(ecomPasswordDto),
            Encoding.UTF8,
            "application/json"
        );

        var response = await _httpClient.PostAsync(apiUrl, content);

        if (!response.IsSuccessStatusCode)
        {
            throw new UserFriendlyException(_stringLocalizer["Ecom:PasswordSyncFailed"]);
        }
    }

    public async Task<AccountSettingDto> GetCurrentTenantAccountSettingsAsync()
    {
        var token = await GetTokenAsync();
        var resolveTenant = await _tenantResolver.ResolveTenantIdOrNameAsync();
        var tenantName = _currentTenant.Name ?? resolveTenant.TenantIdOrName;
        var apiUrl = $"{_configuration["App:EcomApiUrl"]}/api/account-settings/{tenantName}";
        if (!_httpClient.DefaultRequestHeaders.Contains("token"))
            _httpClient.DefaultRequestHeaders.Add("token", token);

        var response = await _httpClient.GetAsync(apiUrl);

        if (!response.IsSuccessStatusCode)
        {
            throw new UserFriendlyException("Something went wrong!");
        }

        var responseContent = await response.Content.ReadAsStringAsync();

        var accountSettingResponseDto = JsonConvert.DeserializeObject<AccountSettingResponseDto>(
            responseContent
        );

        if (accountSettingResponseDto is null)
        {
            throw new UserFriendlyException("Something went wrong!");
        }

        var country = await _countryAppService.FromCountryCode(
            accountSettingResponseDto.TwoLetterCountryCode
        );
        var stateProvince = await (
            await _stateProvinceRepository.GetQueryableAsync()
        ).FirstOrDefaultAsync(e =>
            e.CountryId == country.Id
            && e.Abbreviation == accountSettingResponseDto.StateProvinceAbbreviation
        );
        var currentStore = await _storeContextService.GetCurrentStoreAsync();

        var accountSettingDto = ObjectMapper.Map<AccountSettingResponseDto, AccountSettingDto>(
            accountSettingResponseDto
        );
        accountSettingDto.AccountHolder = accountSettingResponseDto.ClientName;
        accountSettingDto.CountryId = country.Id;
        accountSettingDto.StateProvinceId = stateProvince?.Id ?? Guid.NewGuid();
        accountSettingDto.StoreName = currentStore?.StoreName ?? string.Empty;

        return accountSettingDto;
    }
}
