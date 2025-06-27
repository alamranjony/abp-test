using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.RequestDto;

public class MessagePriceChange : MessageBase
{
    [XmlElement("price")]
    public decimal Price { get; set; }

    protected MessagePriceChange() { }

    public MessagePriceChange(
        string sendingShopCode,
        string receivingShopCode,
        string fulfillingShopCode,
        Identifiers identifiers,
        string messageCreateTimestamp,
        string messageText,
        decimal price
    )
        : base(
            messageType: MessageType.PriceChange,
            sendingShopCode: sendingShopCode,
            receivingShopCode: receivingShopCode,
            fulfillingShopCode: fulfillingShopCode,
            identifiers: identifiers,
            messageCreateTimestamp: messageCreateTimestamp,
            messageText: messageText
        )
    {
        Price = price;
    }
}
