using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet;

public enum DisputeReason
{
    [XmlEnum("103")]
    DeliveryIssue = 103,

    [XmlEnum("104")]
    Quality = 104,

    [XmlEnum("105")]
    PaymentIssue = 105,

    [XmlEnum("106")]
    Other = 106,

    [XmlEnum("107")]
    NonDelivery = 107,

    [XmlEnum("108")]
    WrongDelivery = 108,

    [XmlEnum("109")]
    LateDelivery = 109,

    [XmlEnum("110")]
    OtherDeliveryReason = 110,

    [XmlEnum("111")]
    PoorQuality = 111,

    [XmlEnum("112")]
    WrongProduct = 112,

    [XmlEnum("113")]
    NotToSpec = 113,

    [XmlEnum("114")]
    OtherQualityIssue = 114,
}
