namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.RequestDto;

public class MessageReject : MessageBase
{
    // The parameterless constructor is for XML serialization
    protected MessageReject() { }

    public MessageReject(
        string sendingShopCode,
        string receivingShopCode,
        string fulfillingShopCode,
        Identifiers identifiers,
        string messageCreateTimestamp,
        string messageText
    )
        : base(
            messageType: MessageType.Reject,
            sendingShopCode: sendingShopCode,
            receivingShopCode: receivingShopCode,
            fulfillingShopCode: fulfillingShopCode,
            identifiers: identifiers,
            messageCreateTimestamp: messageCreateTimestamp,
            messageText: messageText
        ) { }
}
