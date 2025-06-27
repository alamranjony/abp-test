using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet;

public enum MessageType
{
    [XmlEnum("0")]
    Order = 0,

    [XmlEnum("1")]
    Inquiry = 1,

    [XmlEnum("2")]
    Response = 2,

    [XmlEnum("3")]
    Cancel = 3,

    [XmlEnum("4")]
    Reject = 4,

    [XmlEnum("6")]
    Denial = 6,

    [XmlEnum("7")]
    DeliveryConfirmation = 7,

    [XmlEnum("8")]
    OutOnDelivery = 8,

    [XmlEnum("9")]
    Dispute = 9,

    [XmlEnum("11")]
    CancelConfirmation = 11,

    [XmlEnum("12")]
    Info = 12,

    [XmlEnum("14")]
    DisputeConfirm = 14,

    [XmlEnum("15")]
    DisputeDeny = 15,

    [XmlEnum("16")]
    RescindDispute = 16,

    [XmlEnum("18")]
    PriceChange = 18,

    [XmlEnum("23")]
    AcknowledgementResponse = 23,

    [XmlEnum("24")]
    Acknowledgement = 24,

    [XmlEnum("26")]
    DeliveryAttempted = 26,
}
