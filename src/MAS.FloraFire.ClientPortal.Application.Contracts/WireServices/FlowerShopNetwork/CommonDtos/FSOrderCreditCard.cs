using Newtonsoft.Json;

namespace MAS.FloraFire.ClientPortal.WireServices.FlowerShopNetwork.CommonDtos;

public class FSOrderCreditCard
{
    [JsonProperty("ccType")]
    public string? CcType { get; set; }

    [JsonProperty("ccNumber")]
    public string? CcNumber { get; set; }

    [JsonProperty("ccExpDate")]
    public string? CcExpDate { get; set; }

    [JsonProperty("billingName")]
    public string? BillingName { get; set; }

    [JsonProperty("billingAddress")]
    public string? BillingAddress { get; set; }

    [JsonProperty("billingCity")]
    public string? BillingCity { get; set; }

    [JsonProperty("billingState")]
    public string? BillingState { get; set; }

    [JsonProperty("billingZip")]
    public string? BillingZip { get; set; }

    [JsonProperty("billingPhone")]
    public string? BillingPhone { get; set; }

    [JsonProperty("vCode")]
    public string? VCode { get; set; }
}
