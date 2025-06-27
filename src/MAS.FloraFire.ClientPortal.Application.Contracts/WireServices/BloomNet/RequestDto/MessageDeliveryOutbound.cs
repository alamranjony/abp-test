using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.RequestDto;

public class MessageDeliveryOutbound : MessageBase
{
    [XmlElement("loadedDate")]
    public string LoadedDate { get; set; }

    protected MessageDeliveryOutbound() { }

    public MessageDeliveryOutbound(
        string sendingShopCode,
        string receivingShopCode,
        string fulfillingShopCode,
        Identifiers identifiers,
        string messageCreateTimestamp,
        string loadedDate
    )
        : base(
            messageType: MessageType.OutOnDelivery,
            sendingShopCode: sendingShopCode,
            receivingShopCode: receivingShopCode,
            fulfillingShopCode: fulfillingShopCode,
            identifiers: identifiers,
            messageCreateTimestamp: messageCreateTimestamp,
            messageText: null
        )
    {
        LoadedDate = loadedDate;
    }
}
