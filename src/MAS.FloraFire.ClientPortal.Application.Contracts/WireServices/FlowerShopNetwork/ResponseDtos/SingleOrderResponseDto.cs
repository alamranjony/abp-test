using System.Collections.Generic;
using MAS.FloraFire.ClientPortal.WireServices.FlowerShopNetwork.CommonDtos;
using Newtonsoft.Json;

namespace MAS.FloraFire.ClientPortal.WireServices.FlowerShopNetwork.ResponseDtos;

public class SingleOrderResponseDto
{
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("orderValue")]
    public string? OrderValue { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("charge")]
    public string? Charge { get; set; }

    [JsonProperty("payOut")]
    public string? PayOut { get; set; }

    [JsonProperty("orderSplit")]
    public string? OrderSplit { get; set; }

    [JsonProperty("sender")]
    public FSOrderSender? Sender { get; set; }

    [JsonProperty("consumer")]
    public FSOrderConsumer? Consumer { get; set; }

    [JsonProperty("recipient")]
    public FSOrderRecipient? Recipient { get; set; }

    [JsonProperty("products")]
    public List<FSOrderProduct>? Products { get; set; }

    [JsonProperty("cardMessage")]
    public string? CardMessage { get; set; }

    [JsonProperty("deliveryCharge")]
    public string? DeliveryCharge { get; set; }

    [JsonProperty("taxes")]
    public List<FSOrderTax>? Taxes { get; set; }

    [JsonProperty("discount")]
    public FSOrderDiscount? Discount { get; set; }

    [JsonProperty("addInfo")]
    public string? AddInfo { get; set; }

    [JsonProperty("occasion")]
    public string? Occasion { get; set; }

    [JsonProperty("datePlaced")]
    public string? DatePlaced { get; set; }

    [JsonProperty("dateCompleted")]
    public string? DateCompleted { get; set; }

    [JsonProperty("dateDelivery")]
    public string? DateDelivery { get; set; }

    [JsonProperty("filler")]
    public FSOrderFiller? Filler { get; set; }

    [JsonProperty("creditCard")]
    public FSOrderCreditCard? CreditCard { get; set; }

    [JsonProperty("resendMessage")]
    public string? ResendMessage { get; set; }

    [JsonProperty("contactMessage")]
    public string? ContactMessage { get; set; }
}
