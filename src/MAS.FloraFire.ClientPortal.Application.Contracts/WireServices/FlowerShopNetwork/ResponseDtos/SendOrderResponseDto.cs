using Newtonsoft.Json;

namespace MAS.FloraFire.ClientPortal.WireServices.FlowerShopNetwork.ResponseDtos;

public class SendOrderResponseDto
{
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("order")]
    public SingleOrderResponseDto? Order { get; set; }

    [JsonProperty("exception")]
    public ExceptionDetails? Exception { get; set; }
}
