using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.WireServices.FlowerShopNetwork.RequestDtos;
using MAS.FloraFire.ClientPortal.WireServices.FlowerShopNetwork.ResponseDtos;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.WireServices.FlowerShopNetwork;

public interface IFlowerShopNetworkAppService : IApplicationService
{
    Task<FlowerShopGetTokenResponseDto> GenerateTokenAsync(string username, string password);
    Task<SendOrderResponseDto> SendOrderAsync(SendOrderRequestDto orderData);
    Task<FlowerShopGetOrdersResponseDto> GetOrdersAsync(string token);
    Task<SearchFloristsResponseDto?> GetShopListAsync(string city, string state, string zip);
    Task<RefuseOrderResponseDto> RefuseOrderAsync(RefuseOrderRequestDto requestDto);
    Task<AcceptOrderResponseDto> AcceptOrderAsync(AcceptOrderRequestDto requestDto);
    Task<DeliveryConfirmationResponseDto> ConfirmDeliveryAsync(
        ConfirmDeliveryRequestDto requestDto
    );
}
