namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.RequestDto;

public class MessageRescindDispute : MessageBase
{
    // The parameterless constructor is for XML serialization
    protected MessageRescindDispute() { }

    public MessageRescindDispute(
        string sendingShopCode,
        string receivingShopCode,
        string fulfillingShopCode,
        Identifiers identifiers,
        string messageCreateTimestamp,
        string messageText
    )
        : base(
            messageType: MessageType.RescindDispute,
            sendingShopCode: sendingShopCode,
            receivingShopCode: receivingShopCode,
            fulfillingShopCode: fulfillingShopCode,
            identifiers: identifiers,
            messageCreateTimestamp: messageCreateTimestamp,
            messageText: messageText
        ) { }
}
