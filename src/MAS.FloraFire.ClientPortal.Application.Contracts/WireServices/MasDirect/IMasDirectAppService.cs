using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.WireServices.MasDirect;

public interface IMasDirectAppService : IApplicationService
{
    Task<bool> IsMasDirectAvailableAsync(SecurityRequestDto securityRequestDto);
    Task<ResponseMessage> SetAcknowledgementAsync(
        AcknowledgementMessage message,
        SecurityRequestDto securityRequestDto
    );
    Task<ResponseMessage> PostOfflineOrder(
        OfflineOrderMessage message,
        SecurityRequestDto securityRequestDto
    );
    Task<ResponseMessage> PostOrderMessageAsync(
        OrderMessage message,
        SecurityRequestDto securityRequestDto
    );
    Task<List<OrderMessage>> GetNewOrdersAsync(SecurityRequestDto securityRequestDto);
    Task<ConfirmationResponse> GetConfirmOrderAsync(
        string messageNumber,
        SecurityRequestDto securityRequestDto
    );
    Task<MasShopResponse> GetShopListsAsync(
        string state,
        string city,
        string zip,
        string country,
        SecurityRequestDto securityRequestDto
    );
}
