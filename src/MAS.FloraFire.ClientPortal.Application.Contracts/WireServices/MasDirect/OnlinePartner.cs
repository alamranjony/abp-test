using Newtonsoft.Json;

namespace MAS.FloraFire.ClientPortal.WireServices.MasDirect;

public class OnlinePartner
{
    [JsonProperty]
    public string? SoldName { get; set; }

    [JsonProperty]
    public string? SoldAddress { get; set; }

    [JsonProperty]
    public string? SoldAddress2 { get; set; }

    [JsonProperty]
    public string? SoldCity { get; set; }

    [JsonProperty]
    public string? SoldState { get; set; }

    [JsonProperty]
    public string? SoldZip { get; set; }

    [JsonProperty]
    public string? SoldPhoneHome { get; set; }

    [JsonProperty]
    public string? SoldPhoneWork { get; set; }

    [JsonProperty]
    public string? SoldPhoneMobile { get; set; }

    [JsonProperty]
    public string? SoldEmail { get; set; }

    [JsonProperty]
    public string? SalesRep { get; set; }

    [JsonProperty]
    public string? ShippingVia { get; set; }

    [JsonProperty]
    public string? ShippingPriority { get; set; }

    [JsonProperty]
    public string? SoldAttention { get; set; }

    [JsonProperty]
    public string? MarketCode { get; set; }

    [JsonProperty]
    public string? CustomerId { get; set; }
}
