using Newtonsoft.Json;

namespace MAS.FloraFire.ClientPortal.WireServices.FlowerShopNetwork.ResponseDtos;

public class FlowerShopGetTokenResponseDto
{
    [JsonProperty("token")]
    public string? Token { get; set; }

    [JsonProperty("exception")]
    public ExceptionDetails? Exception { get; set; }
}
