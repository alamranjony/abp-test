using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Permissions;
using Microsoft.AspNetCore.Authorization;
using Newtonsoft.Json;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.TomTom;

public class TomTomApiKeySettingsAppService : ApplicationService, ITomTomApiKeySettingsAddService
{
    private readonly HttpClient _httpClient;
    private readonly IRepository<TomTomApiKeySettings, Guid> _repository;
    private readonly ICurrentTenant _currentTenant;

    public TomTomApiKeySettingsAppService(
        IRepository<TomTomApiKeySettings, Guid> repository,
        IHttpClientFactory httpClientFactory,
        ICurrentTenant currentTenant
    )
    {
        _repository = repository;
        _httpClient = httpClientFactory.CreateClient();
        _currentTenant = currentTenant;
    }

    [Authorize(ClientPortalPermissions.DeliveryMapOptionsSettings.Default)]
    public async Task<TomTomApiKeySettingsDto> CreateAsync(
        CreateUpdateTomTomApiKeySettingsDto input
    )
    {
        var existing = await _repository.FirstOrDefaultAsync();

        if (existing != null)
        {
            if (CurrentTenant.IsAvailable)
            {
                existing.ApiKey = input.ApiKey;
            }
            else
            {
                existing.ApiKey = input.ApiKey;
                existing.AlternativeKeys = input.AlternativeKeys;
            }

            await _repository.UpdateAsync(existing, autoSave: true);
            return ObjectMapper.Map<TomTomApiKeySettings, TomTomApiKeySettingsDto>(existing);
        }
        var settings = await _repository.InsertAsync(
            ObjectMapper.Map<CreateUpdateTomTomApiKeySettingsDto, TomTomApiKeySettings>(input),
            autoSave: true
        );
        return ObjectMapper.Map<TomTomApiKeySettings, TomTomApiKeySettingsDto>(settings);
    }

    public async Task<TomTomApiKeySettingsDto> GetTomTomApiKeyAsync()
    {
        var tenantId = CurrentTenant.Id;

        if (!tenantId.HasValue)
        {
            var setting = await _repository.FirstOrDefaultAsync();
            return setting != null
                ? ObjectMapper.Map<TomTomApiKeySettings, TomTomApiKeySettingsDto>(setting)
                : new TomTomApiKeySettingsDto();
        }

        var validApiKey = await GetValidApiKeyAsync(tenantId);

        if (validApiKey == null)
        {
            return new TomTomApiKeySettingsDto();
        }

        var tenantSettings = await _repository.FirstOrDefaultAsync();
        return tenantSettings != null
            ? ObjectMapper.Map<TomTomApiKeySettings, TomTomApiKeySettingsDto>(tenantSettings)
            : new TomTomApiKeySettingsDto();
    }

    public async Task<TomTomApiKeySettingsDto> GetMapOptionsApiKeyAsync()
    {
        var setting = await _repository.FirstOrDefaultAsync();
        return setting != null
            ? ObjectMapper.Map<TomTomApiKeySettings, TomTomApiKeySettingsDto>(setting)
            : new TomTomApiKeySettingsDto();
    }

    private async Task<string?> GetValidApiKeyAsync(Guid? tenantId)
    {
        if (tenantId.HasValue)
        {
            var tenantSettings = await _repository.FirstOrDefaultAsync();
            if (
                tenantSettings != null
                && tenantSettings.ApiKey != null
                && await IsApiKeyValidAsync(tenantSettings.ApiKey)
            )
            {
                return tenantSettings.ApiKey;
            }

            var hostSettings = new TomTomApiKeySettings();
            using (_currentTenant.Change(null))
            {
                hostSettings = await _repository.FirstOrDefaultAsync();
            }
            if (hostSettings?.AlternativeKeys != null)
            {
                foreach (var hostKey in hostSettings.AlternativeKeys)
                {
                    if (await IsApiKeyValidAsync(hostKey))
                    {
                        using (_currentTenant.Change(tenantId.Value))
                        {
                            if (tenantSettings != null)
                            {
                                tenantSettings.ApiKey = hostKey;
                                await _repository.UpdateAsync(tenantSettings, autoSave: true);
                            }
                            else
                            {
                                tenantSettings = new TomTomApiKeySettings { ApiKey = hostKey };
                                await _repository.InsertAsync(tenantSettings, autoSave: true);
                            }
                        }
                        return hostKey;
                    }
                }
            }
        }
        return null;
    }

    private async Task<bool> IsApiKeyValidAsync(string apiKey)
    {
        if (string.IsNullOrWhiteSpace(apiKey))
            return false;

        var testUrl = $"{TomTomUrls.TestUrl}{apiKey}";
        try
        {
            var response = await _httpClient.GetAsync(testUrl);
            var content = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                return true;
            }

            var errorResponse = JsonConvert.DeserializeObject<dynamic>(content);
            return errorResponse?.error?.code != HttpStatusCode.Forbidden;
        }
        catch
        {
            return false;
        }
    }
}
