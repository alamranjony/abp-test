using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.RequestDto;

public class MessageDeliveryAttempted : MessageBase
{
    [XmlElement("deliveryAttemptedDate")]
    public string DeliveryAttemptedDate { get; set; }

    [XmlElement("reasonForNonDelivery")]
    public int ReasonForNonDelivery { get; set; }

    [XmlElement("additionalReasonForNonDelivery")]
    public int AdditionalReasonForNonDelivery { get; set; }

    [XmlElement("redeliveryDetails")]
    public RedeliveryDetails RedeliveryDetails { get; set; }

    // The parameterless constructor is for XML serialization
    protected MessageDeliveryAttempted() { }

    public MessageDeliveryAttempted(
        string sendingShopCode,
        string receivingShopCode,
        string fulfillingShopCode,
        Identifiers identifiers,
        string messageCreateTimestamp,
        string deliveryAttemptedDate,
        int reasonForNonDelivery,
        int additionalReasonForNonDelivery,
        RedeliveryDetails redeliveryDetails
    )
        : base(
            messageType: MessageType.DeliveryAttempted,
            sendingShopCode: sendingShopCode,
            receivingShopCode: receivingShopCode,
            fulfillingShopCode: fulfillingShopCode,
            identifiers: identifiers,
            messageCreateTimestamp: messageCreateTimestamp,
            messageText: null
        )
    {
        DeliveryAttemptedDate = deliveryAttemptedDate;
        ReasonForNonDelivery = reasonForNonDelivery;
        AdditionalReasonForNonDelivery = additionalReasonForNonDelivery;
        RedeliveryDetails = redeliveryDetails;
    }
}
