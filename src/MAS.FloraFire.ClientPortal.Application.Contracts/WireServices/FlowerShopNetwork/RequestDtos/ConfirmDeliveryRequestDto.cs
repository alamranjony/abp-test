using Newtonsoft.Json;

namespace MAS.FloraFire.ClientPortal.WireServices.FlowerShopNetwork.RequestDtos;

public class ConfirmDeliveryRequestDto
{
    [JsonProperty("__token")]
    public required string Token { get; set; }

    [JsonProperty("orderId")]
    public required string OrderId { get; set; }

    /// <summary>
    /// Name of person who accepted the delivery.
    /// Recommended for proof of delivery but not enforced by API.
    /// </summary>
    [JsonProperty("signature")]
    public string? Signature { get; set; }

    [JsonProperty("send_email")]
    public bool SendEmail { get; set; }

    /// <summary>
    /// Delivery date in "YYYYMMDD" format (e.g., "20250515").
    /// If null/empty, defaults to current date.
    /// </summary>
    [JsonProperty("deliveryDate")]
    public string? DeliveryDate { get; set; }

    /// <summary>
    /// Delivery start time in "HHMM" 24-hour format (e.g., "1430" for 2:30 PM).
    /// If null/empty, defaults to current time.
    /// </summary>
    [JsonProperty("startTime")]
    public string? StartTime { get; set; }

    /// <summary>
    /// Delivery end time in "HHMM" 24-hour format.
    /// Only use if confirming a time range (e.g., "1430-1530").
    /// </summary>

    [JsonProperty("endTime")]
    public string? EndTime { get; set; }

    /// <summary>
    /// Internal notes about delivery (e.g., "Left with receptionist").
    /// Important: Not visible to the sending florist/customer.
    /// </summary>
    [JsonProperty("comment")]
    public string? Comment { get; set; }

    /// <summary>
    /// Message to the sending florist (included in confirmation email).
    /// </summary>
    [JsonProperty("commentToFlorist")]
    public string? CommentToFlorist { get; set; }
}
