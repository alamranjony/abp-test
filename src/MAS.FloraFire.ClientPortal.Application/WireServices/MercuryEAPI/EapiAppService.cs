using System;
using System.Net.Http;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Text;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.EAPIMessageService;
using MAS.FloraFire.ClientPortal.Utils;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Volo.Abp;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.WireServices.MercuryEAPI;

[RemoteService(false)]
public class EapiAppService : ApplicationService
{
    private readonly HttpClient _httpClient;
    private readonly string _url;

    public EapiAppService(IHttpClientFactory httpClientFactory, IConfiguration config)
    {
        _httpClient = httpClientFactory.CreateClient();
        _url = config.GetRequiredSection("WireServices:FtdBaseUrl").Value!;
    }

    public async Task<bool> IsServiceAvailableAsync(string url)
    {
        var response = await _httpClient.GetAsync(url);
        return response.IsSuccessStatusCode;
    }

    public async Task<confirmMessageByReferenceResponse> ConfirmMessageByReferenceAsync(
        string username,
        string password,
        string mainMemberCode,
        string[] referenceNumber
    )
    {
        return await ExecuteServiceCallAsync(
            username: username,
            password: password,
            serviceCall: async client =>
            {
                var response = await client.confirmMessageByReferenceAsync(
                    mainMemberCode: mainMemberCode,
                    referenceNumber: referenceNumber
                );

                return response;
            }
        );
    }

    public async Task<getMessageDetailByMessageIDResponse> GetMessageDetailsByIdAsync(
        string username,
        string password,
        string mainMemberCode,
        long messageId,
        string? memberCode = null,
        directionType direction = directionType.BOTH
    )
    {
        return await ExecuteServiceCallAsync(
            username: username,
            password: password,
            serviceCall: async client =>
            {
                var response = await client.getMessageDetailByMessageIDAsync(
                    mainMemberCode: mainMemberCode,
                    messageId: messageId,
                    memberCode: memberCode,
                    direction: direction
                );

                return response;
            }
        );
    }

    public async Task<getMessageDetailByReferenceResponse> GetMessageDetailsByReferenceAsync(
        string username,
        string password,
        string mainMemberCode,
        string memberCode,
        string referenceNumber,
        directionType direction = directionType.BOTH
    )
    {
        return await ExecuteServiceCallAsync(
            username: username,
            password: password,
            serviceCall: async client =>
            {
                var response = await client.getMessageDetailByReferenceAsync(
                    mainMemberCode: mainMemberCode,
                    memberCode: memberCode,
                    referenceNumber: referenceNumber,
                    direction: direction
                );

                return response;
            }
        );
    }

    public async Task<getMessageListResponse> GetMessageListAsync(
        string username,
        string password,
        string mainMemberCode,
        DateTime startDate,
        DateTime endDate,
        directionType direction = directionType.BOTH
    )
    {
        return await ExecuteServiceCallAsync(
            username: username,
            password: password,
            serviceCall: async client =>
            {
                var response = await client.getMessageListAsync(
                    mainMemberCode: mainMemberCode,
                    startDate: startDate,
                    endDate: endDate,
                    direction: direction
                );

                return response;
            }
        );
    }

    public async Task<multiMessageListByFilterResponse> GetMessageListByFilterAsync(
        string username,
        string password,
        string mainMemberCode,
        DateTime from,
        DateTime to,
        directionType direction,
        messageTypeCode messageType
    )
    {
        return await ExecuteServiceCallAsync(
            username: username,
            password: password,
            serviceCall: async client =>
            {
                var response = await client.getMessageListByFilterAsync(
                    mainMemberCode: mainMemberCode,
                    from: from,
                    to: to,
                    direction: direction,
                    messageType: messageType
                );

                return response;
            }
        );
    }

    public async Task<getNewMessageListResponse> GetNewMessageListAsync(
        string username,
        string password,
        string mainMemberCode,
        int maxResults
    )
    {
        return await ExecuteServiceCallAsync(
            username: username,
            password: password,
            serviceCall: async client =>
            {
                var response = await client.getNewMessageListAsync(
                    mainMemberCode: mainMemberCode,
                    maxResults: maxResults
                );

                return response;
            }
        );
    }

    public async Task<multiPendingMemberListResponse> GetPendingMemberListAsync(
        string username,
        string password,
        string mainMemberCode
    )
    {
        return await ExecuteServiceCallAsync(
            username: username,
            password: password,
            serviceCall: async client =>
            {
                var response = await client.getPendingMemberListAsync(
                    mainMemberCode: mainMemberCode
                );

                return response;
            }
        );
    }

    public async Task<singleMessageResponse> SendPostMessageAsync(
        string username,
        string password,
        string mainMemberCode,
        erosMessage erosMessage
    )
    {
        return await ExecuteServiceCallAsync(
            username: username,
            password: password,
            serviceCall: async client =>
            {
                var response = await client.postMessageAsync(
                    mainMemberCode: mainMemberCode,
                    erosMessage: erosMessage
                );

                return response;
            }
        );
    }

    public async Task<codeMessagePair> UpdateTypeCodeAsync(
        string username,
        string password,
        string mainMemberCode,
        string type
    )
    {
        return await ExecuteServiceCallAsync(
            username: username,
            password: password,
            serviceCall: async client =>
            {
                var response = await client.updateTypeCodeAsync(
                    mainMemberCode: mainMemberCode,
                    type: type
                );

                return response;
            }
        );
    }

    private async Task<TResponse> ExecuteServiceCallAsync<TResponse>(
        string username,
        string password,
        Func<EAPIMessageServiceClient, Task<TResponse>> serviceCall
    )
    {
        var binding = new CustomBinding();
        var security = SecurityBindingElement.CreateUserNameOverTransportBindingElement();
        security.IncludeTimestamp = false;
        binding.Elements.Add(security);

        var textEncoding = new TextMessageEncodingBindingElement
        {
            MessageVersion = MessageVersion.Soap11,
            WriteEncoding = Encoding.UTF8,
            ReaderQuotas = System.Xml.XmlDictionaryReaderQuotas.Max,
        };
        binding.Elements.Add(new CustomTextMessageEncodingBindingElement(textEncoding));

        var httpsTransport = new HttpsTransportBindingElement
        {
            MaxBufferSize = int.MaxValue,
            MaxReceivedMessageSize = int.MaxValue,
        };
        binding.Elements.Add(httpsTransport);

        var endpoint = new EndpointAddress(_url);

        EAPIMessageServiceClient? client = null;
        try
        {
            client = new EAPIMessageServiceClient(binding, endpoint);
            client.ClientCredentials.UserName.UserName = username;
            client.ClientCredentials.UserName.Password = password;

            return await serviceCall(client);
        }
        catch (FaultException<eapiMessageServiceFault> ex)
        {
            Logger.LogError(
                ex,
                $"EAPI: Service fault occurred. Reason Code: {ex.Detail.reasonCode}, Message: {ex.Detail.message}"
            );
            throw;
        }
        catch (Exception ex)
        {
            Logger.LogError(
                ex,
                $"EAPI: Error occurred. Message: {ex.Message}, Stack Trace: {ex.StackTrace}"
            );
            throw;
        }
        finally
        {
            if (client?.State == CommunicationState.Opened)
                await client.CloseAsync();
            else
                client?.Abort();
        }
    }
}
