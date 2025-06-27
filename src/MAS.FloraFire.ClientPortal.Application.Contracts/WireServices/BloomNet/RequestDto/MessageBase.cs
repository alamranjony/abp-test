using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.RequestDto;

public class MessageBase
{
    [XmlElement("messageType")]
    public MessageType MessageType { get; set; }

    [XmlElement("sendingShopCode")]
    public string SendingShopCode { get; set; }

    [XmlElement("receivingShopCode")]
    public string ReceivingShopCode { get; set; }

    [XmlElement("fulfillingShopCode")]
    public string FulfillingShopCode { get; set; }

    [XmlElement("systemType")]
    public string SystemType { get; set; } = BloomNetDefaults.SystemType;

    [XmlElement("identifiers")]
    public Identifiers Identifiers { get; set; }

    [XmlElement("messageCreateTimestamp", IsNullable = true)]
    public string? MessageCreateTimestamp { get; set; }

    [XmlElement("messageText")]
    public string? MessageText { get; set; }

    protected MessageBase() { }

    public MessageBase(
        MessageType messageType,
        string sendingShopCode,
        string receivingShopCode,
        string fulfillingShopCode,
        Identifiers identifiers,
        string? messageCreateTimestamp,
        string? messageText
    )
    {
        MessageType = messageType;
        SendingShopCode = sendingShopCode;
        ReceivingShopCode = receivingShopCode;
        FulfillingShopCode = fulfillingShopCode;
        Identifiers = identifiers;
        MessageCreateTimestamp = messageCreateTimestamp;
        MessageText = messageText;
    }
}
