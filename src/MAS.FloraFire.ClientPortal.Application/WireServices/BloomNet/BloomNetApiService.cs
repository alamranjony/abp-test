using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Exceptions;
using MAS.FloraFire.ClientPortal.WireServices.BloomNet.RequestDto;
using MAS.FloraFire.ClientPortal.WireServices.BloomNet.ResponseDto;
using Microsoft.Extensions.Configuration;
using Volo.Abp.DependencyInjection;
using XmlSerializer = MAS.FloraFire.ClientPortal.Utils.XmlSerializer;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet;

public class BloomNetApiService : IBloomNetApiService, ITransientDependency
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;

    public BloomNetApiService(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;
        _baseUrl = config.GetRequiredSection(BloomNetUrl.Key).Value!;
    }

    public async Task<bool> IsBloomNetAvailableAsync()
    {
        try
        {
            using var response = await _httpClient.GetAsync(_baseUrl);
            return response.IsSuccessStatusCode;
        }
        catch (Exception e)
        {
            throw new BloomnetException("Failed to get BloomNet status.", e);
        }
    }

    public async Task<ForeignSystemInterfaceResponse> SendRequestAsync(ForeignSystemInterface data)
    {
        var serializedData = await XmlSerializer.SerializeAsync(data);

        try
        {
            var url =
                $"{_baseUrl}{BloomNetUrl.Processor}?"
                + $"{BloomNetDefaults.MethodKey}={BloomNetDefaults.PostMessages}&"
                + $"{BloomNetDefaults.Data}={Uri.EscapeDataString(serializedData)}";

            using var response = await _httpClient.GetAsync(url);
            var content = await response.Content.ReadAsStringAsync();
            var obj = await XmlSerializer.DeserializeAsync<ForeignSystemInterfaceResponse>(content);

            if (obj is null)
            {
                throw new BloomnetException(
                    $"Failed to deserialize BloomNet wire service response for '{BloomNetDefaults.PostMessages}'. Response content was null or invalid."
                );
            }

            return obj;
        }
        catch (Exception e)
        {
            throw new BloomnetException("Failed to send request to BloomNet wire service. ", e);
        }
    }

    public async Task<ForeignSystemInterfaceResponse> ReceiveOrderAndMessageAsync(
        ForeignSystemInterfaceOutboundRequest data
    )
    {
        var serializedData = await XmlSerializer.SerializeAsync(data);

        try
        {
            var url =
                $"{_baseUrl}{BloomNetUrl.Processor}?"
                + $"{BloomNetDefaults.MethodKey}={BloomNetDefaults.GetMessages}&"
                + $"{BloomNetDefaults.Data}={Uri.EscapeDataString(serializedData)}&"
                + $"{BloomNetDefaults.AcknowledgeUse}=true";

            using var response = await _httpClient.GetAsync(url);
            var content = await response.Content.ReadAsStringAsync();

            var obj = await XmlSerializer.DeserializeAsync<ForeignSystemInterfaceResponse>(content);

            if (obj is null)
            {
                throw new BloomnetException(
                    $"Failed to deserialize BloomNet wire service response for '{BloomNetDefaults.GetMessages}'. Response content was null or invalid."
                );
            }

            return obj;
        }
        catch (Exception e)
        {
            throw new BloomnetException(
                "Failed to receive order and message from BloomNet wire service.",
                e
            );
        }
    }

    public async Task<MemberDirectoryInterfaceResponse> GetShopsByAvailabilityDateAsync(
        string userName,
        string password,
        string shopCode,
        string availabilityDate,
        string zipCode,
        string city = "",
        string state = ""
    )
    {
        var security = new Security(userName, password, shopCode);

        var searchByAvailabilityDate = new SearchByOptions(availabilityDate, zipCode, city, state);
        var searchOptions = new MemberDirectorySearchOptions(null, searchByAvailabilityDate);

        var searchRequest = new SearchShopRequest(security, searchOptions);
        var requestData = new MemberDirectoryInterface(searchRequest);

        var serializedData = await XmlSerializer.SerializeAsync(requestData);

        try
        {
            var url = _baseUrl + BloomNetUrl.Processor;
            var body = new FormUrlEncodedContent(
                [
                    new KeyValuePair<string, string>(
                        BloomNetDefaults.MethodKey,
                        BloomNetDefaults.DirectoryType
                    ),
                    new KeyValuePair<string, string>(BloomNetDefaults.Data, serializedData),
                ]
            );

            using var response = await _httpClient.PostAsync(url, body);
            var content = await response.Content.ReadAsStringAsync();

            var obj = await XmlSerializer.DeserializeAsync<MemberDirectoryInterfaceResponse>(
                content
            );

            if (obj is null)
            {
                throw new BloomnetException(
                    $"Failed to deserialize BloomNet wire service response for '{BloomNetDefaults.DirectoryType}'. Response content was null or invalid."
                );
            }

            return obj;
        }
        catch (Exception e)
        {
            throw new BloomnetException(
                "Failed to receive shop directory data from BloomNet wire service.",
                e
            );
        }
    }

    public async Task<MemberDirectoryInterfaceResponse> GetAllShopsListAsync(
        string userName,
        string password,
        string shopCode
    )
    {
        var security = new Security(userName, password, shopCode);

        var searchOptions = new MemberDirectorySearchOptions("", null);
        var searchShopRequest = new SearchShopRequest(security, searchOptions);
        var request = new MemberDirectoryInterface(searchShopRequest);
        var serializedData = await XmlSerializer.SerializeAsync(request);

        try
        {
            var url = _baseUrl + BloomNetUrl.Processor;
            var body = new FormUrlEncodedContent(
                [
                    new KeyValuePair<string, string>(
                        BloomNetDefaults.MethodKey,
                        BloomNetDefaults.DirectoryType
                    ),
                    new KeyValuePair<string, string>(BloomNetDefaults.Data, serializedData),
                ]
            );

            _httpClient.Timeout = TimeSpan.FromMinutes(5);

            using var response = await _httpClient.PostAsync(url, body);
            var content = await response.Content.ReadAsStringAsync();
            content = FixMalformedXml(content);

            var obj = await XmlSerializer.DeserializeAsync<MemberDirectoryInterfaceResponse>(
                content
            );

            if (obj is null)
            {
                throw new BloomnetException(
                    $"Failed to deserialize BloomNet wire service response for '{BloomNetDefaults.DirectoryType}'. Response content was null or invalid."
                );
            }

            return obj;
        }
        catch (Exception e)
        {
            throw new BloomnetException(
                "Failed to receive order and message from BloomNet wire service.",
                e
            );
        }
    }

    public async Task<ForeignSystemInterfaceResponse> RejectOrderMessageAsync(
        Security security,
        MessageReject messageReject
    )
    {
        var messageOnOrder = new MessagesOnOrder { MessageRejects = [messageReject] };
        var data = new ForeignSystemInterface(security: security, messagesOnOrder: messageOnOrder);
        var response = await SendRequestAsync(data);
        return response;
    }

    private static string FixMalformedXml(string xml)
    {
        return Regex.Replace(xml, @"&(?!amp;|lt;|gt;|quot;|apos;)", "&amp;");
    }
}
