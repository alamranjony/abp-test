namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.RequestDto;

public class MessageInquiry : MessageBase
{
    // The parameterless constructor is for XML serialization
    protected MessageInquiry() { }

    public MessageInquiry(
        string sendingShopCode,
        string receivingShopCode,
        string fulfillingShopCode,
        Identifiers identifiers,
        string messageCreateTimestamp,
        string messageText
    )
        : base(
            messageType: MessageType.Inquiry,
            sendingShopCode: sendingShopCode,
            receivingShopCode: receivingShopCode,
            fulfillingShopCode: fulfillingShopCode,
            identifiers: identifiers,
            messageCreateTimestamp: messageCreateTimestamp,
            messageText: messageText
        ) { }
}
