using Newtonsoft.Json;

namespace MAS.FloraFire.ClientPortal.WireServices.MasDirect;

public class AcknowledgementMessage
{
    [JsonProperty("MessageType")]
    public MessageType MessageType => MessageType.SystemAcknowledgement;

    [JsonProperty("MessageText")]
    public required string MessageText { get; set; }

    [JsonProperty("SenderMdNumber")]
    public required string SenderMdNumber { get; set; }

    [JsonProperty("FulfillerMDNumber")]
    public required string FulfillerMdNumber { get; set; }

    [JsonProperty("PriorityType")]
    public string PriorityType => MasDirectDefaults.MasDirectPriorityType;

    [JsonProperty("OrderId")]
    public required string OrderId { get; set; }

    [JsonProperty("FulfillerOrderId")]
    public required string FulfillerOrderId { get; set; }
}
