using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace MAS.FloraFire.ClientPortal.WireServices.MasDirect;

public class OrderMessage
{
    [JsonProperty]
    public object? ExtensionData { get; set; }

    [JsonProperty]
    public MessageType MessageType { get; set; }

    [JsonProperty]
    public required string MessageText { get; set; }

    [JsonProperty]
    public required string SenderMdNumber { get; set; }

    [JsonProperty("FulfillerMDNumber")]
    public required string FulfillerMdNumber { get; set; }

    [JsonProperty]
    public string PriorityType => MasDirectDefaults.MasDirectPriorityType;

    [JsonProperty]
    public string ReceivingWireServiceId { get; set; } = string.Empty;

    [JsonProperty]
    public string? OrderNumber { get; set; }

    [JsonProperty]
    public DateTime OrderDate { get; set; }

    [JsonProperty]
    public string MessageId { get; set; } = string.Empty;

    [JsonProperty]
    public string FloristMessageId { get; set; } = string.Empty;

    [JsonProperty]
    public string? BillingShopCode { get; set; }

    [JsonProperty]
    public string Location { get; set; } = string.Empty;

    [JsonProperty]
    public string? OrderId { get; set; }

    [JsonProperty]
    public string? TaxAmount { get; set; }

    [JsonProperty]
    public string? TotalAmount { get; set; }

    [JsonProperty]
    public string? MdseAmount { get; set; }

    [JsonProperty]
    public string? DeliveryCharge { get; set; }

    [JsonProperty("MiscAmt")]
    public string? MiscAmount { get; set; }

    [JsonProperty("MiscAmt1")]
    public string? MiscAmount1 { get; set; }

    [JsonProperty]
    public OnlinePartner? OnlinePartner { get; set; }

    [JsonProperty]
    public List<OrderItem>? OrderItems { get; set; }

    [JsonProperty]
    public RecipientDetail? RecipientDetail { get; set; }

    [JsonProperty]
    public List<Payment>? Payments { get; set; }

    [JsonProperty]
    public string? FulfillerOrderId { get; set; }

    [JsonProperty]
    public string? PartnerOrderId { get; set; }

    [JsonProperty]
    public AdjustmentType? AdjustmentType { get; set; }

    [JsonProperty]
    public string? AdjustmentAmount { get; set; }

    [JsonProperty]
    public DateTime? DeliveryOutTime { get; set; }

    [JsonProperty]
    public string? DriveId { get; set; }

    [JsonProperty]
    public string? DriverName { get; set; }

    [JsonProperty]
    public DateTime? DeliveryUpdateTime { get; set; }

    [JsonProperty]
    public string? DeliveryStatus { get; set; }

    [JsonProperty]
    public string? Signature { get; set; }
}
