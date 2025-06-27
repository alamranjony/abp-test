using Newtonsoft.Json;

namespace MAS.FloraFire.ClientPortal.WireServices.FlowerShopNetwork.ResponseDtos;

public class FSFloristSearchResult
{
    [JsonProperty("id")]
    public int Id { get; set; }

    [JsonProperty("phoneNumber")]
    public required string PhoneNumber { get; set; }

    [JsonProperty("name")]
    public required string Name { get; set; }

    [JsonProperty("contact")]
    public required string Contact { get; set; }

    [JsonProperty("address")]
    public required string Address { get; set; }

    [JsonProperty("city")]
    public required string City { get; set; }

    [JsonProperty("state")]
    public required string State { get; set; }

    [JsonProperty("zip")]
    public required string Zip { get; set; }

    [JsonProperty("preferred")]
    public bool Preferred { get; set; }

    [JsonProperty("blocked")]
    public bool Blocked { get; set; }
}
