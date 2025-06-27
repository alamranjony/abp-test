using Newtonsoft.Json;

namespace MAS.FloraFire.ClientPortal.WireServices.FlowerShopNetwork.CommonDtos;

public class FSOrderProduct
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("price")]
    public string? Price { get; set; }

    [JsonProperty("fsnProductData")]
    public object? FsnProductData { get; set; }
}
