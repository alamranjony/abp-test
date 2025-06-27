using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Utils;
using MAS.FloraFire.ClientPortal.WireServices.Teleflora.Requests;
using MAS.FloraFire.ClientPortal.WireServices.Teleflora.Responses;
using Microsoft.Extensions.Configuration;
using Volo.Abp.DependencyInjection;

namespace MAS.FloraFire.ClientPortal.WireServices.Teleflora;

public class TelefloraApiService : ITelefloraApiService, ITransientDependency
{
    private const string ContentType = "text/xml";
    private readonly HttpClient _httpClient;
    private readonly string _url;

    public TelefloraApiService(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;
        _url = config.GetRequiredSection(TelefloraUrl.Key).Value!;
    }

    public async Task<SoapResponseEnvelope?> SendAcknowledgeTransactionAsync(
        RequestEnvelope envelope
    )
    {
        if (envelope.RequestHeader.Action != TelefloraUrl.AcknowledgeTransaction)
        {
            throw new ArgumentException("Teleflora: Action and request URL do not match.");
        }

        return await SendSoapRequestAsync(envelope, TelefloraUrl.AcknowledgeTransaction);
    }

    public async Task<SoapResponseEnvelope?> SendReceiveTransactionAsync(RequestEnvelope envelope)
    {
        if (envelope.RequestHeader.Action != TelefloraUrl.ReceiveTransaction)
        {
            throw new ArgumentException(
                $"Teleflora: Action and request URL do not match. Expected: {TelefloraUrl.ReceiveTransaction}, Actual: {envelope.RequestHeader.Action}"
            );
        }

        return await SendSoapRequestAsync(envelope, TelefloraUrl.ReceiveTransaction);
    }

    public async Task<SoapResponseEnvelope?> SendTransactionRequestAsync<T>(
        RequestEnvelope envelope,
        List<TFETransactionHeader> transactionHeaders,
        List<T> transactionBases
    )
        where T : class
    {
        var transactions = envelope.RequestBody.SendTransaction?.IncomingEnvelope.Transactions;
        if (transactions == null)
        {
            throw new ArgumentException(
                "Teleflora: The envelope does not contain any transactions."
            );
        }

        if (
            transactions.Count != transactionHeaders.Count
            || transactions.Count != transactionBases.Count
        )
        {
            throw new ArgumentException(
                "Teleflora: The number of transactions, headers, and bodies must match."
            );
        }

        for (var i = 0; i < transactions.Count; i++)
        {
            var tfeXmlContent = await XmlSerializer.SerializeAsync(transactionHeaders[i], false);
            var bodyXmlContent = await XmlSerializer.SerializeAsync(transactionBases[i], false);
            transactions[i].Header = new CDataContent { Content = tfeXmlContent };
            transactions[i].Body = new CDataContent { Content = bodyXmlContent };
        }

        return await SendSoapRequestAsync(envelope, TelefloraUrl.SendTransaction);
    }

    private async Task<SoapResponseEnvelope?> SendSoapRequestAsync(
        RequestEnvelope envelope,
        string soapAction
    )
    {
        try
        {
            var serializedContent = await XmlSerializer.SerializeAsync(envelope);
            var content = new StringContent(serializedContent, Encoding.UTF8, ContentType);

            content.Headers.ContentType = new MediaTypeHeaderValue(ContentType);
            _httpClient.DefaultRequestHeaders.Add(TelefloraDefaults.ActionHeader, soapAction);

            using var response = await _httpClient.PostAsync(_url, content);
            try
            {
                response.EnsureSuccessStatusCode();
            }
            catch (HttpRequestException ex)
            {
                throw new HttpRequestException(
                    "Teleflora: An error occurred while sending the SOAP request.",
                    ex
                );
            }

            var responseContent = await response.Content.ReadAsStringAsync();
            return await XmlSerializer.DeserializeAsync<SoapResponseEnvelope>(responseContent);
        }
        catch (Exception ex)
        {
            throw new Exception(
                "Teleflora: An unexpected error occurred while sending the SOAP request.",
                ex
            );
        }
    }
}
