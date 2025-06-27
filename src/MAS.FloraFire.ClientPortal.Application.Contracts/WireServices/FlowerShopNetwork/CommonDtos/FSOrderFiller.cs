using Newtonsoft.Json;

namespace MAS.FloraFire.ClientPortal.WireServices.FlowerShopNetwork.CommonDtos;

public class FSOrderFiller
{
    [JsonProperty("local")]
    public string? Local { get; set; }

    [JsonProperty("contact")]
    public string? Contact { get; set; }
}
