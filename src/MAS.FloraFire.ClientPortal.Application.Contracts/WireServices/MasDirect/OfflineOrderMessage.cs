using System;
using Newtonsoft.Json;

namespace MAS.FloraFire.ClientPortal.WireServices.MasDirect;

public class OfflineOrderMessage
{
    [JsonProperty("ExtensionData")]
    public object? ExtensionData { get; set; }

    [JsonProperty("MessageType")]
    public MessageType MessageType => MessageType.OfflineOrder;

    [JsonProperty("SenderID")]
    public required string SenderId { get; set; }

    [JsonProperty("FulfillerID")]
    public required string FulfillerId { get; set; }

    [JsonProperty("FulfillerOrderNumber")]
    public string? FulfillerOrderNumber { get; set; }

    [JsonProperty("RecipientName")]
    public string? RecipientName { get; set; }

    [JsonProperty("OrderDate")]
    public required DateTime OrderDate { get; set; }

    [JsonProperty("DeliveryDate")]
    public required DateTime DeliveryDate { get; set; }

    [JsonProperty("Amount")]
    public string Amount { get; set; } = string.Empty;
}
