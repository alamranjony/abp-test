using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Volo.Abp;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.WireServices.MasDirect;

[RemoteService(false)]
public class MasDirectApiService : ApplicationService, IMasDirectAppService
{
    private readonly HttpClient _httpClient;
    private readonly IHttpClientService _httpClientService;
    private readonly string _baseUrl;

    public MasDirectApiService(IHttpClientService httpClientService, IConfiguration config)
    {
        _httpClient = new HttpClient();
        _httpClientService = httpClientService;

        _baseUrl = config.GetRequiredSection(MasDirectUrls.Key).Value!;
        _httpClient.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json")
        );
    }

    public async Task<bool> IsMasDirectAvailableAsync(SecurityRequestDto securityRequestDto)
    {
        var url = _baseUrl + MasDirectUrls.GetApiStatus;
        InitializeAuthHeader(securityRequestDto);
        var status = await _httpClientService.GetAsync<string>(url);

        return string.Equals(status, "UP", StringComparison.InvariantCultureIgnoreCase);
    }

    public async Task<ResponseMessage> PostOrderMessageAsync(
        OrderMessage message,
        SecurityRequestDto securityRequestDto
    )
    {
        var url = _baseUrl + MasDirectUrls.Messages;
        InitializeAuthHeader(securityRequestDto);

        return await SendRequestAsync<ResponseMessage>(url, HttpMethod.Post, message);
    }

    public async Task<ResponseMessage> SetAcknowledgementAsync(
        AcknowledgementMessage message,
        SecurityRequestDto securityRequestDto
    )
    {
        var url = _baseUrl + MasDirectUrls.SetAcknowledgement;
        InitializeAuthHeader(securityRequestDto);

        return await SendRequestAsync<ResponseMessage>(url, HttpMethod.Post, message);
    }

    public async Task<ResponseMessage> PostOfflineOrder(
        OfflineOrderMessage message,
        SecurityRequestDto securityRequestDto
    )
    {
        var url = _baseUrl + MasDirectUrls.OfflineOrderMessages;
        InitializeAuthHeader(securityRequestDto);

        return await SendRequestAsync<ResponseMessage>(url, HttpMethod.Post, message);
    }

    public async Task<List<OrderMessage>> GetNewOrdersAsync(SecurityRequestDto securityRequestDto)
    {
        var url = _baseUrl + MasDirectUrls.NewOrders;

        InitializeAuthHeader(securityRequestDto);

        using var response = await _httpClient.GetAsync(url);

        try
        {
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();

            var jObject = JObject.Parse(content);
            var messages = jObject["Messages"]?.ToObject<List<OrderMessage>>();

            return messages ?? [];
        }
        catch
        {
            return [];
        }
    }

    public async Task<ConfirmationResponse> GetConfirmOrderAsync(
        string messageNumber,
        SecurityRequestDto securityRequestDto
    )
    {
        var url = _baseUrl + MasDirectUrls.ConfirmOrder + messageNumber;
        InitializeAuthHeader(securityRequestDto);

        return await SendRequestAsync<ConfirmationResponse>(url, HttpMethod.Get);
    }

    public async Task<MasShopResponse> GetShopListsAsync(
        string state,
        string city,
        string zip,
        string country,
        SecurityRequestDto securityRequestDto
    )
    {
        var url = _baseUrl + MasDirectUrls.Florists;
        url +=
            $"/{Uri.EscapeDataString(state)}"
            + $"/{Uri.EscapeDataString(city)}"
            + $"/{Uri.EscapeDataString(zip)}"
            + $"/{Uri.EscapeDataString(country)}";

        InitializeAuthHeader(securityRequestDto);

        return await SendRequestAsync<MasShopResponse>(url, HttpMethod.Get);
    }

    private async Task<T> SendRequestAsync<T>(string url, HttpMethod method, object? body = null)
    {
        try
        {
            var request = new HttpRequestMessage(method, url);

            if (body != null)
            {
                var serialized = JsonConvert.SerializeObject(body);
                request.Content = new StringContent(serialized, Encoding.UTF8, "application/json");
            }

            using var response = await _httpClient.SendAsync(request);

            try
            {
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Logger.LogError(
                    $"MAS Direct: HTTP request to {url} failed with status code {response.StatusCode}. Reason: {response.ReasonPhrase}",
                    ex
                );
                throw;
            }

            var responseContent = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<T>(responseContent)
                ?? throw new InvalidOperationException(
                    "MAS Direct: Failed to deserialize the response."
                );
        }
        catch (Exception ex)
        {
            Logger.LogError($"An error occurred while processing the request to {url}.", ex);
            throw;
        }
    }

    private void InitializeAuthHeader(SecurityRequestDto securityRequestDto)
    {
        var authString =
            $"{securityRequestDto.Username}:{securityRequestDto.Password}:{securityRequestDto.MasDirectId}";
        var authHeaderBytes = Encoding.GetEncoding("iso-8859-1").GetBytes(authString);
        var authHeader = Convert.ToBase64String(authHeaderBytes);

        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Basic",
            authHeader
        );
    }
}
