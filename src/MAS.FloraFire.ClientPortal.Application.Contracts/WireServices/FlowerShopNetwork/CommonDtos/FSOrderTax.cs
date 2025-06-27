using Newtonsoft.Json;

namespace MAS.FloraFire.ClientPortal.WireServices.FlowerShopNetwork.CommonDtos;

public class FSOrderTax
{
    [JsonProperty("label")]
    public string? Label { get; set; }

    [JsonProperty("amount")]
    public string? Amount { get; set; }
}
