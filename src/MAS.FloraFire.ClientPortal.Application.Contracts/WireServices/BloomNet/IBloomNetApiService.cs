using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.WireServices.BloomNet.RequestDto;
using MAS.FloraFire.ClientPortal.WireServices.BloomNet.ResponseDto;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet;

public interface IBloomNetApiService
{
    Task<bool> IsBloomNetAvailableAsync();
    Task<ForeignSystemInterfaceResponse> SendRequestAsync(ForeignSystemInterface data);
    Task<ForeignSystemInterfaceResponse> ReceiveOrderAndMessageAsync(
        ForeignSystemInterfaceOutboundRequest data
    );
    Task<MemberDirectoryInterfaceResponse> GetShopsByAvailabilityDateAsync(
        string userName,
        string password,
        string shopCode,
        string availabilityDate,
        string zipCode,
        string city = "",
        string state = ""
    );

    Task<MemberDirectoryInterfaceResponse> GetAllShopsListAsync(
        string userName,
        string password,
        string shopCode
    );
    Task<ForeignSystemInterfaceResponse> RejectOrderMessageAsync(
        Security security,
        MessageReject messageReject
    );
}
