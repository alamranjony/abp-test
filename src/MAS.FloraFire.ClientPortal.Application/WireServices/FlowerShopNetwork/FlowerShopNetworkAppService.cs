using System;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Common;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Services;
using MAS.FloraFire.ClientPortal.StoreSpecificSettings.WireServices;
using MAS.FloraFire.ClientPortal.WireServices.FlowerShopNetwork.RequestDtos;
using MAS.FloraFire.ClientPortal.WireServices.FlowerShopNetwork.ResponseDtos;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;
using Newtonsoft.Json;
using Volo.Abp;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.WireServices.FlowerShopNetwork;

public class FlowerShopNetworkAppService : ApplicationService, IFlowerShopNetworkAppService
{
    private readonly IHttpClientService _httpClientService;
    private readonly IWireServiceSetupAppService _wireServiceSetupAppService;
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;
    private readonly string _baseUrl;

    public FlowerShopNetworkAppService(
        IHttpClientService httpClientService,
        IWireServiceSetupAppService wireServiceSetupAppService,
        IStringLocalizer<ClientPortalResource> stringLocalizer,
        IConfiguration config
    )
    {
        _httpClientService = httpClientService;
        _wireServiceSetupAppService = wireServiceSetupAppService;
        _stringLocalizer = stringLocalizer;
        _baseUrl = config.GetRequiredSection(FlowerShopNetworkUrls.Key).Value!;
    }

    public async Task<FlowerShopGetTokenResponseDto> GenerateTokenAsync(
        string username,
        string password
    )
    {
        var url = _baseUrl + string.Format(FlowerShopNetworkUrls.GetTokenUrl, username, password);
        var responseDto =
            await _httpClientService.GetAsync<FlowerShopGetTokenResponseDto>(url)
            ?? throw new Exception("The response from the GetToken API is null.");
        if (string.IsNullOrEmpty(responseDto.Token))
        {
            throw new UserFriendlyException(
                _stringLocalizer["WireService:FSN:InvalidUserNamePassword"]
            );
        }

        await SetFlowerShopApiTokenIntoSettingsAsync(responseDto.Token);

        return responseDto;
    }

    [RemoteService(false)]
    public async Task<SendOrderResponseDto> SendOrderAsync(SendOrderRequestDto orderData)
    {
        var url = $"{_baseUrl}{FlowerShopNetworkUrls.SendOrderUrl}";
        var jsonBody = JsonConvert.SerializeObject(orderData);
        var responseDto = await _httpClientService.PostAsync<SendOrderResponseDto>(url, jsonBody);

        if (responseDto?.Exception?.Message == "Invalid API token")
        {
            var wireServiceSetup = await _wireServiceSetupAppService.GetWireServiceSetupDtoAsync(
                WireService.FSN
            );
            if (
                wireServiceSetup == null
                || string.IsNullOrEmpty(wireServiceSetup.Username)
                || string.IsNullOrEmpty(wireServiceSetup.Password)
            )
            {
                throw new Exception("WireService setup details are missing or invalid.");
            }

            var newTokenResponse = await GenerateTokenAsync(
                wireServiceSetup.Username,
                wireServiceSetup.Password
            );
            if (newTokenResponse == null || string.IsNullOrEmpty(newTokenResponse.Token))
            {
                throw new Exception("Failed to generate a valid token.");
            }

            orderData.Token = newTokenResponse.Token;

            await SetFlowerShopApiTokenIntoSettingsAsync(newTokenResponse.Token);

            jsonBody = JsonConvert.SerializeObject(orderData);
            responseDto = await _httpClientService.PostAsync<SendOrderResponseDto>(url, jsonBody);
        }

        return responseDto ?? throw new Exception("The response from the Send Order API is null.");
    }

    [RemoteService(false)]
    public async Task<FlowerShopGetOrdersResponseDto> GetOrdersAsync(string token)
    {
        var url = _baseUrl + string.Format(FlowerShopNetworkUrls.ReceiveOrdersUrl, token);
        var responseDto = await _httpClientService.GetAsync<FlowerShopGetOrdersResponseDto>(url);
        return responseDto ?? throw new Exception("The response from the Get Order API is null.");
    }

    public async Task<SearchFloristsResponseDto?> GetShopListAsync(
        string city,
        string state,
        string zip
    )
    {
        var token = await GetFlowerShopApiTokenFromSettingsAsync();
        var url = _baseUrl + string.Format(FlowerShopNetworkUrls.SearchFloristUrl, token);

        url +=
            $"&city={Uri.EscapeDataString(city)}"
            + $"&state={Uri.EscapeDataString(state)}"
            + $"&zip={Uri.EscapeDataString(zip)}";

        var responseDto = await _httpClientService.GetAsync<SearchFloristsResponseDto>(url);
        return responseDto;
    }

    public async Task<RefuseOrderResponseDto> RefuseOrderAsync(RefuseOrderRequestDto requestDto)
    {
        var url = _baseUrl + FlowerShopNetworkUrls.RefuseOrderUrl;
        var jsonBody = JsonConvert.SerializeObject(requestDto);
        var responseDto = await _httpClientService.PostAsync<RefuseOrderResponseDto>(url, jsonBody);

        if (responseDto is null)
        {
            throw new Exception("Failed to deserialize response object");
        }

        return responseDto;
    }

    public async Task<AcceptOrderResponseDto> AcceptOrderAsync(AcceptOrderRequestDto requestDto)
    {
        var url = _baseUrl + FlowerShopNetworkUrls.AcceptOrderUrl;
        var jsonBody = JsonConvert.SerializeObject(requestDto);
        var responseDto = await _httpClientService.PostAsync<AcceptOrderResponseDto>(url, jsonBody);

        if (responseDto is null)
        {
            throw new Exception("Failed to deserialize response object");
        }

        return responseDto;
    }

    public async Task<DeliveryConfirmationResponseDto> ConfirmDeliveryAsync(
        ConfirmDeliveryRequestDto requestDto
    )
    {
        var url = _baseUrl + FlowerShopNetworkUrls.ConfirmDeliveryUrl;
        var jsonBody = JsonConvert.SerializeObject(requestDto);
        var responseDto = await _httpClientService.PostAsync<DeliveryConfirmationResponseDto>(
            url,
            jsonBody
        );

        if (responseDto is null)
        {
            throw new Exception("Failed to deserialize response object");
        }

        return responseDto;
    }

    private async Task<string?> GetFlowerShopApiTokenFromSettingsAsync()
    {
        var wireServiceSetup = await _wireServiceSetupAppService.GetWireServiceSetupDtoAsync(
            WireService.FSN
        );
        var apiToken = wireServiceSetup.AccountToken;
        return apiToken;
    }

    private async Task SetFlowerShopApiTokenIntoSettingsAsync(string token)
    {
        var wireServiceSetup = await _wireServiceSetupAppService.GetWireServiceSetupDtoAsync(
            WireService.FSN
        );
        wireServiceSetup.AccountToken = token;
        var createUpdateDto = ObjectMapper.Map<
            WireServiceSetupDto,
            CreateUpdateWireServiceSetupDto
        >(wireServiceSetup);
        await _wireServiceSetupAppService.SaveWireServiceSetupDtoAsync(createUpdateDto, false);
    }
}
