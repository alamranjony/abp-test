using Newtonsoft.Json;

namespace MAS.FloraFire.ClientPortal.WireServices.FlowerShopNetwork.ResponseDtos;

public class InvalidTokenResponse
{
    [JsonProperty("message")]
    public string? Message { get; set; }
}
