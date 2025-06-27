using System.Collections.Generic;
using Newtonsoft.Json;

namespace MAS.FloraFire.ClientPortal.WireServices.FlowerShopNetwork.ResponseDtos;

public class FlowerShopGetOrdersResponseDto
{
    [JsonProperty("orders")]
    public List<SingleOrderResponseDto> Orders { get; set; } = [];

    [JsonProperty("exception")]
    public InvalidTokenResponse? Exception { get; set; }
}
