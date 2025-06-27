using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.RequestDto;

public class MessageDeliveryConfirmation : MessageBase
{
    [XmlElement("dateOrderDelivered")]
    public string DateOrderDelivered { get; set; }

    [XmlElement("signature")]
    public string Signature { get; set; }

    // The parameterless constructor is for XML serialization
    protected MessageDeliveryConfirmation() { }

    public MessageDeliveryConfirmation(
        string sendingShopCode,
        string receivingShopCode,
        string fulfillingShopCode,
        Identifiers identifiers,
        string messageCreateTimestamp,
        string dateOrderDelivered,
        string signature
    )
        : base(
            messageType: MessageType.DeliveryConfirmation,
            sendingShopCode: sendingShopCode,
            receivingShopCode: receivingShopCode,
            fulfillingShopCode: fulfillingShopCode,
            identifiers: identifiers,
            messageCreateTimestamp: messageCreateTimestamp,
            messageText: null
        )
    {
        DateOrderDelivered = dateOrderDelivered;
        Signature = signature;
    }
}
