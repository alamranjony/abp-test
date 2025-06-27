using System;
using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.RequestDto;

public class MessageOrder : MessageBase
{
    [XmlElement("orderDetails")]
    public OrderDetails OrderDetails { get; set; }

    [XmlElement("orderCaptureDate")]
    public string OrderCaptureDateString { get; set; }

    [XmlElement("deliveryDetails")]
    public DeliveryDetails DeliveryDetails { get; set; }

    [XmlElement("recipient")]
    public Recipient Recipient { get; set; }

    [XmlElement("wireServiceCode")]
    public string WireServiceCode { get; set; }

    [XmlElement("shippingDetails")]
    public ShippingDetails ShippingDetails { get; set; }

    // The parameterless constructor is for XML serialization
    protected MessageOrder() { }

    public MessageOrder(
        string sendingShopCode,
        string receivingShopCode,
        string fulfillingShopCode,
        Identifiers identifiers,
        string messageCreateTimestamp
    )
        : base(
            messageType: MessageType.Order,
            sendingShopCode: sendingShopCode,
            receivingShopCode: receivingShopCode,
            fulfillingShopCode: fulfillingShopCode,
            identifiers: identifiers,
            messageCreateTimestamp: messageCreateTimestamp,
            messageText: null
        ) { }
}
