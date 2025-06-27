using Newtonsoft.Json;

namespace MAS.FloraFire.ClientPortal.WireServices.MasDirect;

public class Payment
{
    [JsonProperty]
    public string? BillingAccount { get; set; }

    [JsonProperty]
    public string? BillingExpiration { get; set; }

    [JsonProperty]
    public string? BillingCv2 { get; set; }

    [JsonProperty]
    public PaymentType PaymentType { get; set; }

    [JsonProperty]
    public string? PNRefToken { get; set; }

    [JsonProperty]
    public string? AuthCode { get; set; }

    [JsonProperty]
    public string? BillingZip { get; set; }

    [JsonProperty]
    public CreditCardType CreditCardType { get; set; }

    [JsonProperty]
    public string? CheckNumber { get; set; }

    [JsonProperty]
    public string? RoutingNumber { get; set; }

    [JsonProperty]
    public string? GiftCardNumber { get; set; }

    [JsonProperty]
    public string? PaymentAmount { get; set; }

    [JsonProperty]
    public string? TransactionId { get; set; }
}
