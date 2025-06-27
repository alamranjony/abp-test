using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Volo.Abp.DependencyInjection;

namespace MAS.FloraFire.ClientPortal.Services;

public class HttpClientService : IHttpClientService, ITransientDependency
{
    private readonly HttpClient _httpClient;

    public HttpClientService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<T?> GetAsync<T>(string requestUri)
    {
        using var response = await _httpClient.GetAsync(
            requestUri,
            HttpCompletionOption.ResponseHeadersRead
        );

        if ((int)response.StatusCode >= 500)
        {
            return default;
        }

        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException(
                $"Request failed with status code {response.StatusCode}: {errorContent}"
            );
        }

        var content = await response.Content.ReadAsStringAsync();
        try
        {
            return JsonConvert.DeserializeObject<T>(content);
        }
        catch (Exception e)
        {
            throw new InvalidOperationException("Failed to deserialize the response content", e);
        }
    }

    public async Task<T?> PostAsync<T>(string requestUri, string jsonBody)
    {
        var content = new StringContent(
            jsonBody,
            Encoding.UTF8,
            new MediaTypeHeaderValue("application/json")
        );
        using var response = await _httpClient.PostAsync(requestUri, content);

        if ((int)response.StatusCode >= 500)
        {
            return default;
        }

        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException(
                $"Request failed with status code {response.StatusCode}: {errorContent}"
            );
        }

        var responseContent = await response.Content.ReadAsStringAsync();
        try
        {
            return JsonConvert.DeserializeObject<T>(responseContent);
        }
        catch (Exception e)
        {
            throw new InvalidOperationException("Failed to deserialize the response content", e);
        }
    }
}
