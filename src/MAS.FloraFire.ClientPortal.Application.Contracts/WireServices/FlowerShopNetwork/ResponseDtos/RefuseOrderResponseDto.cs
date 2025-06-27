using Newtonsoft.Json;

namespace MAS.FloraFire.ClientPortal.WireServices.FlowerShopNetwork.ResponseDtos;

public class RefuseOrderResponseDto
{
    [JsonProperty("orderId")]
    public string? OrderId { get; set; }

    [JsonProperty("exception")]
    public ExceptionResponse? Exception { get; set; }
}
