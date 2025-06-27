using Newtonsoft.Json;

namespace MAS.FloraFire.ClientPortal.WireServices.FlowerShopNetwork.ResponseDtos;

public class DeliveryConfirmationResponseDto
{
    [JsonProperty("exception")]
    public ExceptionResponse? Exception { get; set; }
}
