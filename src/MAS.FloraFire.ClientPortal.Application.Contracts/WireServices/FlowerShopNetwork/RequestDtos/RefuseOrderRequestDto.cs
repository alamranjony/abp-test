using Newtonsoft.Json;

namespace MAS.FloraFire.ClientPortal.WireServices.FlowerShopNetwork.RequestDtos;

public class RefuseOrderRequestDto
{
    [JsonProperty("__token")]
    public required string Token { get; set; }

    [JsonProperty("orderId")]
    public required string OrderId { get; set; }

    [JsonProperty("refuseName")]
    public required string RefuseName { get; set; }

    [JsonProperty("refuseReason")]
    public required string RefuseReason { get; set; }
}
