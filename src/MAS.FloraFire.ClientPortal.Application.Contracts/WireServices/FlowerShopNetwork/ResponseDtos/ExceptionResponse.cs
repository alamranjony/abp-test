using Newtonsoft.Json;

namespace MAS.FloraFire.ClientPortal.WireServices.FlowerShopNetwork.ResponseDtos;

public class ExceptionResponse
{
    [JsonProperty("message")]
    public string Message { get; set; } = null!;
}
