using System.Collections.Generic;
using MAS.FloraFire.ClientPortal.WireServices.FlowerShopNetwork.CommonDtos;
using Newtonsoft.Json;

namespace MAS.FloraFire.ClientPortal.WireServices.FlowerShopNetwork.RequestDtos;

public class SendOrderRequestDto
{
    [JsonProperty("__token")]
    public string? Token { get; set; }

    [JsonProperty("sendingFloristContact")]
    public string? SendingFloristContact { get; set; }

    [JsonProperty("deliveryDate")]
    public string? DeliveryDate { get; set; }

    [JsonProperty("recipientFirstName")]
    public string? RecipientFirstName { get; set; }

    [JsonProperty("recipientLastName")]
    public string? RecipientLastName { get; set; }

    [JsonProperty("deliveryAddress1")]
    public string? DeliveryAddress1 { get; set; }

    [JsonProperty("deliveryCity")]
    public string? DeliveryCity { get; set; }

    [JsonProperty("deliveryState")]
    public string? DeliveryState { get; set; }

    [JsonProperty("deliveryCountry")]
    public string? DeliveryCountry { get; set; }

    [JsonProperty("deliveryZipCode")]
    public string? DeliveryZipCode { get; set; }

    [JsonProperty("recipientPhone")]
    public string? RecipientPhone { get; set; }

    [JsonProperty("deliverySpecialInstruction")]
    public string? DeliverySpecialInstruction { get; set; }

    [JsonProperty("attention")]
    public string? Attention { get; set; }

    [JsonProperty("cardMessage")]
    public string? CardMessage { get; set; }

    [JsonProperty("totalOrderValue")]
    public string? TotalOrderValue { get; set; }

    [JsonProperty("priority")]
    public string? Priority { get; set; }

    [JsonProperty("occasionCode")]
    public OccasionCode OccasionCode { get; set; }

    [JsonProperty("receivingFloristId")]
    public string? ReceivingFloristId { get; set; }

    [JsonProperty("taxes")]
    public List<FSOrderTax> Taxes { get; set; } = new();

    [JsonProperty("products")]
    public List<FSOrderProduct> Products { get; set; } = new();
}
