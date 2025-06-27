using Newtonsoft.Json;

namespace MAS.FloraFire.ClientPortal.WireServices.FlowerShopNetwork.RequestDtos;

public class AcceptOrderRequestDto
{
    [JsonProperty("__token")]
    public required string Token { get; set; }

    [JsonProperty("orderId")]
    public required string OrderId { get; set; }

    [JsonProperty("acceptName")]
    public required string AcceptName { get; set; }
}
