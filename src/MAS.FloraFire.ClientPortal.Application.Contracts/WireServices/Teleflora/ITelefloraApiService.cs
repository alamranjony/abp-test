using System.Collections.Generic;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.WireServices.Teleflora.Requests;
using MAS.FloraFire.ClientPortal.WireServices.Teleflora.Responses;

namespace MAS.FloraFire.ClientPortal.WireServices.Teleflora;

public interface ITelefloraApiService
{
    Task<SoapResponseEnvelope?> SendAcknowledgeTransactionAsync(RequestEnvelope envelope);
    Task<SoapResponseEnvelope?> SendReceiveTransactionAsync(RequestEnvelope envelope);

    Task<SoapResponseEnvelope?> SendTransactionRequestAsync<T>(
        RequestEnvelope envelope,
        List<TFETransactionHeader> transactionHeaders,
        List<T> transactionBodies
    )
        where T : class;
}
