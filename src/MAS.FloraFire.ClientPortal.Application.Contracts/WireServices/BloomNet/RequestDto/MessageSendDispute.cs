using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.RequestDto;

public class MessageSendDispute : MessageBase
{
    [XmlElement("reasonForDispute")]
    public DisputeReason ReasonForDispute { get; set; }

    [XmlElement("additionalReasonForDispute")]
    public int? AdditionalReasonForDispute { get; set; }

    protected MessageSendDispute() { }

    public MessageSendDispute(
        string sendingShopCode,
        string receivingShopCode,
        string fulfillingShopCode,
        Identifiers identifiers,
        string messageCreateTimestamp,
        string messageText,
        DisputeReason reasonForDispute,
        int? additionalReasonForDispute = null
    )
        : base(
            messageType: MessageType.Dispute,
            sendingShopCode: sendingShopCode,
            receivingShopCode: receivingShopCode,
            fulfillingShopCode: fulfillingShopCode,
            identifiers: identifiers,
            messageCreateTimestamp: messageCreateTimestamp,
            messageText: messageText
        )
    {
        ReasonForDispute = reasonForDispute;
        AdditionalReasonForDispute = additionalReasonForDispute;
    }
}
