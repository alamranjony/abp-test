using Newtonsoft.Json;

namespace MAS.FloraFire.ClientPortal.WireServices.FlowerShopNetwork.RequestDtos;

public class ShopRequestDto
{
    [JsonProperty("__token")]
    public required string Token { get; set; }

    [JsonProperty("city")]
    public required string City { get; set; }

    [JsonProperty("state")]
    public required string State { get; set; }

    [JsonProperty("zip")]
    public required string Zip { get; set; }

    [JsonProperty("orderAmount")]
    public string? OrderAmount { get; set; }
}
