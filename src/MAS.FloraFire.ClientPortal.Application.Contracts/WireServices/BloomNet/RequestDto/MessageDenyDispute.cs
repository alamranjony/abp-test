namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.RequestDto;

public class MessageDenyDispute : MessageBase
{
    // The parameterless constructor is for XML serialization
    protected MessageDenyDispute() { }

    public MessageDenyDispute(
        string sendingShopCode,
        string receivingShopCode,
        string fulfillingShopCode,
        Identifiers identifiers,
        string messageCreateTimestamp,
        string messageText
    )
        : base(
            messageType: MessageType.DisputeDeny,
            sendingShopCode: sendingShopCode,
            receivingShopCode: receivingShopCode,
            fulfillingShopCode: fulfillingShopCode,
            identifiers: identifiers,
            messageCreateTimestamp: messageCreateTimestamp,
            messageText: messageText
        ) { }
}
