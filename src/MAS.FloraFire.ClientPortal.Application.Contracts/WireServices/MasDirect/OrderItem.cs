using Newtonsoft.Json;

namespace MAS.FloraFire.ClientPortal.WireServices.MasDirect;

public class OrderItem
{
    [JsonProperty("ItemCode")]
    public required string ItemCode { get; set; }

    [JsonProperty("ItemName")]
    public required string ItemName { get; set; }

    [JsonProperty("ItemDescription")]
    public required string ItemDescription { get; set; }

    [JsonProperty("ItemCost")]
    public required string ItemCost { get; set; }

    [JsonProperty("Quantity")]
    public required string Quantity { get; set; }

    [JsonProperty("DiscountCode")]
    public string? DiscountCode { get; set; }

    [JsonProperty("DiscountAmount")]
    public string DiscountAmount { get; set; } = string.Empty;

    [JsonProperty("ImageUrl")]
    public string? ImageUrl { get; set; }

    [JsonProperty("GiftCardNumber")]
    public string? GiftCardNumber { get; set; }

    [JsonProperty("ItemRecipient")]
    public string? ItemRecipient { get; set; }

    [JsonProperty("ItemCard")]
    public string? ItemCard { get; set; }
}
